using TravelApp.Collections;
using TravelApp.Models;
using TravelApp.Services;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Repository<Tour> repository = new();
repository.Add(new BeachTour("Туреччина", "Анталія", 28500, allInclusive: true, durationDays: 7, availableSeats: 6));
repository.Add(new BeachTour("Туреччина", "Кемер", 24900, allInclusive: false, durationDays: 6, availableSeats: 9));
repository.Add(new BeachTour("Туреччина", "Бодрум", 31000, allInclusive: true, durationDays: 10, availableSeats: 4));
repository.Add(new ExcursionTour("Італія", "Рим", 42300, excursionCount: 3, durationDays: 5, availableSeats: 10));
repository.Add(new ExcursionTour("Італія", "Венеція", 36000, excursionCount: 2, durationDays: 4, availableSeats: 7));
repository.Add(new AdventureTour("Україна", "Яремче", 9800, difficultyLevel: 2, durationDays: 4, availableSeats: 8));
repository.Add(new AdventureTour("Україна", "Буковель", 12500, difficultyLevel: 3, durationDays: 6, availableSeats: 5));
repository.Add(new BeachTour("Греція", "Крит", 34000, allInclusive: false, durationDays: 9, availableSeats: 12));

TourAnalyticsService analytics = new();
List<Tour> allTours = [.. repository.GetAll()];

// 1. Фільтрація та сортування (синтаксис методів розширення)
Console.WriteLine("=== 1. Фільтрація (ціна <= 40000 грн, тривалість >= 5 дн.) та сортування ===");
IEnumerable<Tour> filteredTours = analytics.FilterAndSortTours(
    allTours,
    maxPrice: 40000m,
    minDurationDays: 5);

foreach (Tour tour in filteredTours)
{
    Console.WriteLine($"- {tour.GetInfo()}");
}

// 1б. Запитний синтаксис LINQ
Console.WriteLine("\n=== 1б. Запитний синтаксис LINQ: доступні тури від 7 днів ===");
foreach (Tour tour in analytics.GetLongAvailableToursQuerySyntax(allTours, minDays: 7))
{
    Console.WriteLine($"- {tour.GetInfo()}");
}

// 2. Проєктування даних через Select
Console.WriteLine("\n=== 2. Проєкція турів через Select (напрям, ціна, тривалість) ===");
foreach (TourSummary summary in analytics.ProjectTourSummaries(filteredTours))
{
    Console.WriteLine(
        $"- {summary.Destination} ({summary.TourType}) | {summary.DurationDays} дн. | {summary.FinalPrice:0.##} грн");
}

// 3. Групування за країною та агрегування
Console.WriteLine("\n=== 3. Групування турів за країною (GroupBy + агрегація) ===");
List<CountryTourStatistics> statsByCountry = analytics.GetStatisticsByCountry(allTours).ToList();
foreach (CountryTourStatistics stat in statsByCountry)
{
    Console.WriteLine(
        $"- {stat.Country}: пропозицій — {stat.OffersCount}, середня ціна — {stat.AveragePrice:0.##} грн " +
        $"(від {stat.MinPrice:0.##} до {stat.MaxPrice:0.##} грн)");
}

// 4. Відкладене виконання vs негайна матеріалізація ToList()
Console.WriteLine("\n=== 4. Відкладене виконання vs негайна матеріалізація (ToList) ===");

IEnumerable<Tour> deferredUkraineQuery = allTours
    .Where(t => t.Country.Equals("Україна", StringComparison.OrdinalIgnoreCase))
    .OrderBy(t => t.CalculatePrice());

List<Tour> materializedUkraineSnapshot = deferredUkraineQuery.ToList();

allTours.Add(new ExcursionTour("Україна", "Львів", 7500, excursionCount: 2, durationDays: 3, availableSeats: 15));

Console.WriteLine($"Негайна матеріалізація ToList() (до додавання Львова): {materializedUkraineSnapshot.Count} тур(ів):");
foreach (Tour tour in materializedUkraineSnapshot)
{
    Console.WriteLine($"  * {tour.City} — {tour.CalculatePrice():0.##} грн");
}

Console.WriteLine($"Відкладений запит IEnumerable<Tour> (перерахований після додавання Львова): {deferredUkraineQuery.Count()} тур(ів):");
foreach (Tour tour in deferredUkraineQuery)
{
    Console.WriteLine($"  * {tour.City} — {tour.CalculatePrice():0.##} грн");
}
