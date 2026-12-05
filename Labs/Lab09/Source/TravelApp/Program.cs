using TravelApp.Models;
using TravelApp.Services;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// Клієнти з різною повнотою необов'язкових контактних даних (Nullable Reference Types)
Client clientFull = new()
{
    Name = "Олександр Бондаренко",
    Email = "o.bondarenko@example.com",
    PhoneNumber = "+380671112233"
};

Client clientNoContacts = new()
{
    Name = "Ірина Мельник",
    Email = null,
    PhoneNumber = null
};

// Туристичні пропозиції на основі попередніх класів (частина з датою і трансфером, частина — без)
BeachTour antalyaTour = new(
    "Туреччина", "Анталія", 28500m, allInclusive: true,
    durationDays: 7, availableSeats: 6, offerCode: "TR-101",
    plannedDepartureDate: new DateOnly(2026, 7, 15),
    transferDetails: "Індивідуальний трансфер аеропорт – готель");

BeachTour kemerTour = new(
    "Туреччина", "Кемер", 24900m, allInclusive: false,
    durationDays: 6, availableSeats: 9, offerCode: "TR-102",
    plannedDepartureDate: null,
    transferDetails: "Груповий автобусний трансфер");

ExcursionTour romeTour = new(
    "Італія", "Рим", 42300m, excursionCount: 3,
    durationDays: 5, availableSeats: 10, offerCode: "EU-203",
    plannedDepartureDate: new DateOnly(2026, 9, 10),
    transferDetails: null);

AdventureTour yaremcheTour = new(
    "Україна", "Яремче", 9800m, difficultyLevel: 2,
    durationDays: 4, availableSeats: 8, offerCode: "UA-304",
    plannedDepartureDate: null,
    transferDetails: null);

AdventureTour bukovelTour = new(
    "Україна", "Буковель", 12500m, difficultyLevel: 3,
    durationDays: 6, availableSeats: 5, offerCode: "UA-305",
    plannedDepartureDate: new DateOnly(2026, 12, 20),
    transferDetails: "Трансфер від залізничного вокзалу");

// =========================================================================
// 1. Record TourSummary, readonly record struct (TourDuration, PriceRange) та with
// =========================================================================
Console.WriteLine("=== 1. Моделі record (TourSummary) і record struct (TourDuration, PriceRange) ===");

TourSummary antalyaSummary = TourSummary.FromTour(antalyaTour, clientFull);
TourSummary antalyaDuplicate = TourSummary.FromTour(antalyaTour, clientFull);
TourSummary antalyaPromo = TourDataModelingService.WithUpdatedOffer(
    antalyaSummary,
    newPrice: 33900m,
    transferDetails: "VIP-трансфер аеропорт – готель");

Console.WriteLine($"Оригінал: {antalyaSummary.OfferCode} | {antalyaSummary.Destination} | {antalyaSummary.Duration} | {antalyaSummary.FinalPrice:0.##} грн");
Console.WriteLine($"Копія (with): {antalyaPromo.OfferCode} | {antalyaPromo.Destination} | {antalyaPromo.Duration} | {antalyaPromo.FinalPrice:0.##} грн | {antalyaPromo.TransferDetails}");
Console.WriteLine($"Порівняння record за значенням (antalyaSummary == antalyaDuplicate): {antalyaSummary == antalyaDuplicate}");
Console.WriteLine($"Порівняння посилань (ReferenceEquals): {ReferenceEquals(antalyaSummary, antalyaDuplicate)}");
Console.WriteLine($"Після with оригінал не змінився (antalyaSummary == antalyaPromo): {antalyaSummary == antalyaPromo}");

TourDuration durationA = new(7);
TourDuration durationB = new(7);
PriceRange budgetRange = new(0m, 18000m);
PriceRange midRange = new(18000.01m, 35000m);

Console.WriteLine($"record struct TourDuration: {durationA} | durationA == durationB: {durationA == durationB}");
Console.WriteLine($"record struct PriceRange: Економ = {budgetRange}, Середній = {midRange}");

// Перетворення реального бронювання TravelBooking у зведення TourSummary
DateOnly bookingDeparture = DateOnly.FromDateTime(DateTime.Today).AddDays(21);
TravelBooking booking = new(clientNoContacts, bukovelTour, bookingDeparture);
TourSummary bookingSummary = TourSummary.FromBooking(booking);
Console.WriteLine($"Зведення з TravelBooking ({booking.BookingCode}): {bookingSummary.OfferCode} | {bookingSummary.Destination} | {bookingSummary.ContactInfo}");

// =========================================================================
// 2. Безпечне опрацювання необов'язкових даних (Nullable Reference Types)
// =========================================================================
Console.WriteLine("\n=== 2. Безпечне опрацювання необов'язкових даних (Nullable Reference Types) ===");

TourSummary[] summaries =
[
    antalyaSummary,
    TourSummary.FromTour(kemerTour),
    TourSummary.FromTour(romeTour, clientFull),
    TourSummary.FromTour(yaremcheTour, clientNoContacts),
    bookingSummary
];

foreach (TourSummary summary in summaries)
{
    Console.WriteLine(
        $"- [{summary.OfferCode}] {summary.Destination}: " +
        $"Виїзд: {TourDataModelingService.FormatDepartureDate(summary)} | " +
        $"Трансфер: {TourDataModelingService.FormatTransfer(summary)} | " +
        $"Контакт: {TourDataModelingService.FormatContact(summary)}");
}

// =========================================================================
// 3. Класифікація через switch-expression (pattern matching)
// =========================================================================
Console.WriteLine("\n=== 3. Класифікація турів через switch-expression (Pattern Matching) ===");

foreach (TourSummary summary in summaries)
{
    string category = TourDataModelingService.ClassifyTour(summary);
    string priceSegment = TourDataModelingService.GetPriceSegment(summary, budgetRange, midRange);
    Console.WriteLine(
        $"- [{summary.OfferCode}] {summary.Destination} ({summary.Duration.Days} дн., {summary.FinalPrice:0.##} грн) " +
        $"-> {category} | Сегмент: {priceSegment}");
}

// =========================================================================
// 4. Індекси (^) і діапазони (..) для кодів пропозицій і масивів + граничні випадки
// =========================================================================
Console.WriteLine("\n=== 4. Індекси (^) і діапазони (..) для коду пропозиції та масиву зведень ===");

string?[] testCodes = ["TR-101", "EU-203", "UA", "X", "", null];
foreach (string? code in testCodes)
{
    string displayCode = code is null ? "<null>" : $""{code}"";
    Console.WriteLine(
        $"- Код {displayCode,-8} -> префікс [..2]: {TourDataModelingService.GetOfferPrefix(code),-4} | " +
        $"номер [^3..]: {TourDataModelingService.GetOfferNumberPart(code),-4} | " +
        $"останній [^1]: {TourDataModelingService.GetLastOfferSymbol(code)}");
}

TourSummary[] firstTwo = TourDataModelingService.GetFirstSummaries(summaries, 2);
TourSummary[] lastTwo = TourDataModelingService.GetLastSummaries(summaries, 2);
TourSummary[] middleSlice = TourDataModelingService.GetMiddleSummaries(summaries);

Console.WriteLine($"\nПерші 2 зведення [..2]: {string.Join(", ", firstTwo.Select(s => s.OfferCode))}");
Console.WriteLine($"Останні 2 зведення [^2..]: {string.Join(", ", lastTwo.Select(s => s.OfferCode))}");
Console.WriteLine($"Серединний зріз [1..^1]: {string.Join(", ", middleSlice.Select(s => s.OfferCode))}");

// Граничні випадки для порожнього та одноелементного масивів
TourSummary[] emptyArray = [];
TourSummary[] singleItemArray = [antalyaSummary];

Console.WriteLine($"\nГраничні випадки для масивів:");
Console.WriteLine($"- Порожній масив [..2]: елементів = {TourDataModelingService.GetFirstSummaries(emptyArray, 2).Length}");
Console.WriteLine($"- Порожній масив [^2..]: елементів = {TourDataModelingService.GetLastSummaries(emptyArray, 2).Length}");
Console.WriteLine($"- Одноелементний масив [1..^1]: елементів = {TourDataModelingService.GetMiddleSummaries(singleItemArray).Length}");
Console.WriteLine($"- Одноелементний масив [^2..]: {string.Join(", ", TourDataModelingService.GetLastSummaries(singleItemArray, 2).Select(s => s.OfferCode))}");
