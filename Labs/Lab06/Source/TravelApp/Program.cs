using TravelApp.Collections;
using TravelApp.Generics;
using TravelApp.Models;
using TravelApp.Services;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Client client1 = new() { Name = "Олександр Бондаренко", Email = "o.bondarenko@example.com" };
Client client2 = new() { Name = "Катерина Литвин", Email = "k.lytvyn@example.com" };

Tour antalyaTour = new BeachTour("Туреччина", "Анталія", 28500, allInclusive: true, durationDays: 7, availableSeats: 6);
Tour kemerTour = new BeachTour("Туреччина", "Кемер", 24900, allInclusive: false, durationDays: 6, availableSeats: 9);
Tour romeTour = new ExcursionTour("Італія", "Рим", 42300, excursionCount: 3, durationDays: 5, availableSeats: 10);
Tour yaremcheTour = new AdventureTour("Україна", "Яремче", 9800, difficultyLevel: 2, durationDays: 4, availableSeats: 8);

// 1. Узагальнений контейнер Repository<Tour>
Repository<Tour> tourRepository = new();
tourRepository.Add(antalyaTour);
tourRepository.Add(kemerTour);
tourRepository.Add(romeTour);
tourRepository.Add(yaremcheTour);

Console.WriteLine($"=== 1. Узагальнений контейнер Repository<Tour> (усього: {tourRepository.Count}) ===");
foreach (Tour tour in tourRepository.Find(t => t.CalculatePrice() <= 35000))
{
    Console.WriteLine($"- {tour.GetInfo()}");
}

// 2. Каталог Dictionary<int, Tour> та ітератор з yield return
TravelAgencyCatalog catalog = new();
catalog.AddTour(101, antalyaTour);
catalog.AddTour(102, kemerTour);
catalog.AddTour(103, romeTour);
catalog.AddTour(104, yaremcheTour);

Console.WriteLine("\n=== 2. Пошук у Dictionary<int, Tour> за ідентифікатором ===");
Tour? foundById = catalog.GetTourById(103);
Console.WriteLine(foundById is not null ? foundById.GetInfo() : "Тур не знайдено.");

Console.WriteLine("\n=== 3. Ітератор IEnumerable<Tour> (yield return): напрям «Туреччина» ===");
foreach (Tour tour in catalog.GetToursByDestination("Туреччина"))
{
    Console.WriteLine($"- {tour.GetInfo()}");
}

Console.WriteLine("\n=== 4. Узагальнений метод FilterTours<BeachTour> (where T : Tour) ===");
foreach (BeachTour beach in TravelAgencyCatalog.FilterTours<BeachTour>(tourRepository.GetAll(), b => b.AllInclusive))
{
    Console.WriteLine($"- {TourGenericOperations.DescribeTour(beach)}");
}

// 3. Черга обробки заявок Queue<TravelBooking> (FIFO)
DateOnly today = DateOnly.FromDateTime(DateTime.Today);
catalog.EnqueueBooking(new TravelBooking(client1, antalyaTour, today.AddDays(14)));
catalog.EnqueueBooking(new TravelBooking(client2, romeTour, today.AddDays(30)));

Console.WriteLine($"\n=== 5. Обробка черги заявок Queue<TravelBooking> (у черзі: {catalog.PendingBookingsCount}) ===");
while (catalog.ProcessNextBooking() is TravelBooking nextBooking)
{
    Console.WriteLine($"Оброблено: {nextBooking.GetSummary()}");
}

Console.WriteLine($"Залишилось заявок у черзі: {catalog.PendingBookingsCount}");
