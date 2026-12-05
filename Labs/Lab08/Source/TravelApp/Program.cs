using TravelApp.Delegates;
using TravelApp.Models;
using TravelApp.Services;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Client client1 = new() { Name = "Олександр Бондаренко", Email = "o.bondarenko@example.com" };
Client client2 = new() { Name = "Катерина Литвин", Email = "k.lytvyn@example.com" };
Client client3 = new() { Name = "Дмитро Савченко", Email = "d.savchenko@example.com" };

BeachTour antalyaTour = new("Туреччина", "Анталія", 28500, allInclusive: true, durationDays: 7, availableSeats: 1, offerCode: "TR-101");
BeachTour kemerTour = new("Туреччина", "Кемер", 24900, allInclusive: false, durationDays: 6, availableSeats: 5, offerCode: "TR-102");
ExcursionTour romeTour = new("Італія", "Рим", 42300, excursionCount: 3, durationDays: 5, availableSeats: 3, offerCode: "TR-103");
AdventureTour yaremcheTour = new("Україна", "Яремче", 9800, difficultyLevel: 2, durationDays: 4, availableSeats: 4, offerCode: "TR-104");
BeachTour creteTour = new("Греція", "Крит", 34000, allInclusive: false, durationDays: 9, availableSeats: 2, offerCode: "TR-105");

List<Tour> tours = [antalyaTour, kemerTour, romeTour, yaremcheTour, creteTour];

// =========================================================================
// 1. Власний делегат TourFilterDelegate, Predicate<Tour> та замикання
// =========================================================================
Console.WriteLine("=== 1. Добір турів через делегат TourFilterDelegate та лямбда-вирази ===");

// Власний делегат із фабрикою замикання (країна, тривалість, гранична ціна)
TourFilterDelegate turkeyFilter = TourSelectionService.CreateCriteriaFilter(
    country: "Туреччина",
    minDurationDays: 6,
    maxPrice: 38000m);

List<Tour> turkeyTours = TourSelectionService.FilterTours(tours, turkeyFilter);
Console.WriteLine("Тури до Туреччини (>= 6 дн., до 38000 грн):");
foreach (Tour tour in turkeyTours)
{
    Console.WriteLine($"- {tour.GetInfo()}");
}

// Стандартний делегат Predicate<Tour> із лямбда-виразом
decimal maxBudget = 35000m;
Predicate<Tour> budgetPredicate = t => t.IsAvailable && t.CalculatePrice() <= maxBudget;
List<Tour> budgetTours = TourSelectionService.FilterWithPredicate(tours, budgetPredicate);

Console.WriteLine($"\nДоступні бюджетні тури (Predicate<Tour>, до {maxBudget:0.##} грн):");
foreach (Tour tour in budgetTours)
{
    Console.WriteLine($"- {tour.GetInfo()}");
}

// =========================================================================
// 2. Подія Tour.AvailabilityChanged та підписник WaitlistService
// =========================================================================
Console.WriteLine("\n=== 2. Подія зміни доступності туру та оновлення списку очікування ===");

WaitlistService waitlistService = new();
waitlistService.Subscribe(antalyaTour);
waitlistService.Subscribe(romeTour);

// Останнє вільне місце в турі TR-101 займає Олександр Бондаренко -> спрацьовує подія
DateOnly today = DateOnly.FromDateTime(DateTime.Today);
TravelBooking booking1 = new(client1, antalyaTour, today.AddDays(14));
Console.WriteLine($"Оформлено: {booking1.GetSummary()}");

// Місць немає — додаємо клієнтів у список очікування на TR-101
waitlistService.AddToWaitlist(antalyaTour, client2);
waitlistService.AddToWaitlist(antalyaTour, client3);

// Скасування путівки звільняє місце -> подія автоматично сповіщає першого клієнта зі списку очікування
Console.WriteLine("\nСкасування путівки TB-0001:");
booking1.Cancel();

// Додавання додаткової квоти місць викликає подію і сповіщає наступного клієнта
Console.WriteLine("\nОновлення квоти місць для TR-101:");
antalyaTour.UpdateAvailableSeats(3);

// Демонстрація відписки від події (керування життєвим циклом підписника)
Console.WriteLine("\nВідписка WaitlistService від TR-101 та подальша зміна місць:");
waitlistService.Unsubscribe(antalyaTour);
antalyaTour.UpdateAvailableSeats(5);
Console.WriteLine($"Після відписки кількість записів у журналі підписника не зросла (усього: {waitlistService.Notifications.Count}).");

// =========================================================================
// 3. Розрахунок вартості туру зі знижкою через Func<Tour, decimal>
// =========================================================================
Console.WriteLine("\n=== 3. Розрахунок вартості зі знижкою через Func<Tour, decimal> ===");

// Замикання: лямбда захоплює ставку сезонної знижки 10 %
decimal seasonalDiscountRate = 0.10m;
Func<Tour, decimal> seasonalDiscount = t => t.CalculatePrice() * (1m - seasonalDiscountRate);

// Гнучка стратегія: 15 % на тривалі тури (>= 7 днів), інакше 5 %
Func<Tour, decimal> longTripDiscount = t =>
    t.DurationDays >= 7
        ? t.CalculatePrice() * 0.85m
        : t.CalculatePrice() * 0.95m;

foreach (Tour tour in tours)
{
    decimal baseTotal = tour.CalculatePrice();
    decimal withSeasonal = TourSelectionService.CalculateDiscountedPrice(tour, seasonalDiscount);
    decimal withLongTrip = TourSelectionService.CalculateDiscountedPrice(tour, longTripDiscount);

    Console.WriteLine(
        $"- [{tour.OfferCode}] {tour.Country}, {tour.City} ({tour.DurationDays} дн.): " +
        $"базова {baseTotal:0.##} грн | сезонна (-10%): {withSeasonal:0.##} грн | за тривалістю: {withLongTrip:0.##} грн");
}

decimal totalBase = tours.Sum(t => t.CalculatePrice());
decimal totalLongTrip = TourSelectionService.CalculateTotalWithDiscount(tours, longTripDiscount);
Console.WriteLine(
    $"\nРазом за всіма турами: без знижки — {totalBase:0.##} грн, " +
    $"зі знижкою за тривалістю — {totalLongTrip:0.##} грн (економія: {totalBase - totalLongTrip:0.##} грн).");
