using TravelApp.Generics;
using TravelApp.Models;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Client client1 = new()
{
    Name = "Олександр Бондаренко",
    Email = "o.bondarenko@example.com"
};

Client client2 = new()
{
    Name = "Катерина Литвин",
    Email = "k.lytvyn@example.com"
};

// Створюємо окремі об'єкти без використання колекцій (вимога ЛР №05)
BeachTour antalyaTour = new("Туреччина", "Анталія", 28500, allInclusive: true, durationDays: 7, availableSeats: 4);
BeachTour creteTour = new("Греція", "Крит", 34000, allInclusive: false, durationDays: 10, availableSeats: 0);
ExcursionTour romeTour = new("Італія", "Рим", 42300, excursionCount: 3, durationDays: 5, availableSeats: 6);
AdventureTour yaremcheTour = new("Україна", "Яремче", 9800, difficultyLevel: 2, durationDays: 4, availableSeats: 8);

// 1. OperationResult<T> для оформлення туру та бронювання
Console.WriteLine("=== 1. Узагальнений результат OperationResult<T> ===");
OperationResult<BeachTour> okSeat = TourGenericOperations.TryReserveSeat(antalyaTour);
OperationResult<BeachTour> failSeat = TourGenericOperations.TryReserveSeat(creteTour);

Console.WriteLine(okSeat);
if (okSeat.IsSuccess && okSeat.Value is not null)
{
    Console.WriteLine($"Залишилось місць у {okSeat.Value.City}: {okSeat.Value.AvailableSeats}");
}

Console.WriteLine(failSeat);

DateOnly today = DateOnly.FromDateTime(DateTime.Today);
OperationResult<TravelBooking> okBooking = TourGenericOperations.TryCreateBooking(client1, romeTour, today.AddDays(15));
OperationResult<TravelBooking> failBooking = TourGenericOperations.TryCreateBooking(client2, romeTour, today.AddDays(20));

Console.WriteLine(okBooking);
if (okBooking.IsSuccess && okBooking.Value is not null)
{
    Console.WriteLine(okBooking.Value.GetSummary());
}

Console.WriteLine(failBooking);

// 2. ChooseBy<T, TKey> з автоматичним виведенням типів (type inference)
Console.WriteLine("\n=== 2. Узагальнений метод ChooseBy<T, TKey> ===");
BeachTour moreExpensiveBeach = TourGenericOperations.ChooseBy(antalyaTour, creteTour, t => t.CalculatePrice());
BeachTour longerBeach = TourGenericOperations.ChooseBy(antalyaTour, creteTour, t => t.DurationDays);
Tour moreSeatsTour = TourGenericOperations.ChooseBy<Tour, int>(antalyaTour, yaremcheTour, t => t.AvailableSeats);

Console.WriteLine("Дорожчий пляжний тур:  " + TourGenericOperations.DescribeTour(moreExpensiveBeach));
Console.WriteLine("Довший пляжний тур:    " + TourGenericOperations.DescribeTour(longerBeach));
Console.WriteLine("Більше вільних місць:  " + TourGenericOperations.DescribeTour(moreSeatsTour));

// 3. DescribeTour<T> з обмеженням where T : Tour
Console.WriteLine("\n=== 3. Узагальнений метод DescribeTour<T> (where T : Tour) ===");
Console.WriteLine(TourGenericOperations.DescribeTour(antalyaTour));
Console.WriteLine(TourGenericOperations.DescribeTour(romeTour));
Console.WriteLine(TourGenericOperations.DescribeTour(yaremcheTour));

// Такий код не скомпілюється через обмеження where T : Tour:
// TourGenericOperations.DescribeTour(client1); // CS0311: Client не успадковує Tour
