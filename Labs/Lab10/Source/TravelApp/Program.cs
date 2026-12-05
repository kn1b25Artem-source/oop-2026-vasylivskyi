using TravelApp.Generics;
using TravelApp.Models;
using TravelApp.Services;

Console.OutputEncoding = System.Text.Encoding.UTF8;

DateOnly today = DateOnly.FromDateTime(DateTime.Today);

Client client1 = new()
{
    Name = "Олександр Бондаренко",
    Email = "o.bondarenko@example.com",
    PhoneNumber = "+380671112233"
};

Client client2 = new()
{
    Name = "Катерина Литвин",
    Email = "k.lytvyn@example.com"
};

Client client3 = new()
{
    Name = "Дмитро Савченко",
    Email = "d.savchenko@example.com"
};

BeachTour antalyaTour = new(
    "Туреччина", "Анталія", 28500m, allInclusive: true,
    durationDays: 7, availableSeats: 2, offerCode: "TR-101",
    plannedDepartureDate: today.AddDays(14),
    transferDetails: "Індивідуальний трансфер аеропорт – готель");

ExcursionTour romeTour = new(
    "Італія", "Рим", 42300m, excursionCount: 3,
    durationDays: 5, availableSeats: 2, offerCode: "EU-203",
    plannedDepartureDate: today.AddDays(30));

TourBookingService bookingService = new();

// =========================================================================
// 1. Валідація вхідних даних моделі (ціна, кількість місць, тривалість, дати)
// =========================================================================
Console.WriteLine("=== 1. Валідація вхідних даних туру (стандартні винятки) ===");

TryValidate("Створення туру з від'ємною ціною (-5000)", () =>
    _ = new BeachTour("Єгипет", "Шарм", -5000m, allInclusive: true));

TryValidate("Створення туру з від'ємною кількістю місць (-2)", () =>
    _ = new BeachTour("Єгипет", "Хургада", 22000m, allInclusive: false, availableSeats: -2));

TryValidate("Створення туру з датою виїзду в минулому", () =>
    _ = new ExcursionTour("Польща", "Краків", 12000m, excursionCount: 2, plannedDepartureDate: today.AddDays(-3)));

TryValidate("Спроба встановити нульову ціну наявному туру TR-101", () =>
    antalyaTour.Price = 0m);

Console.WriteLine($"Стан TR-101 після невдалої зміни ціни: базова ціна = {antalyaTour.Price:0.##} грн, вільних місць = {antalyaTour.AvailableSeats}");

// =========================================================================
// 2. Коректне бронювання та граничне значення (останнє місце + виїзд сьогодні)
// =========================================================================
Console.WriteLine("\n=== 2. Коректний сценарій і граничне значення ===");

OperationResult<TravelBooking> okResult = bookingService.CreateBooking(
    client1, antalyaTour, departureDate: today.AddDays(14), seatsCount: 1);
Console.WriteLine($"{okResult} | Залишок місць у TR-101: {antalyaTour.AvailableSeats}");

// Граничний випадок: дата виїзду = сьогодні (мінімально допустима) та останнє 1 місце
OperationResult<TravelBooking> boundaryResult = bookingService.CreateBooking(
    client2, antalyaTour, departureDate: today, seatsCount: 1);
Console.WriteLine($"{boundaryResult} | Залишок місць у TR-101: {antalyaTour.AvailableSeats} | Доступний: {antalyaTour.IsAvailable}");
Console.WriteLine($"Усього підтверджених бронювань: {bookingService.Bookings.Count}, IsProcessing = {bookingService.IsProcessing}");

// =========================================================================
// 3. Власний виняток TourCapacityException та збереження узгодженого стану
// =========================================================================
Console.WriteLine("\n=== 3. Власний виняток TourCapacityException (вичерпана місткість) ===");

// Спроба забронювати тур без вільних місць (0 доступно)
OperationResult<TravelBooking> noSeatsResult = bookingService.CreateBooking(
    client3, antalyaTour, departureDate: today.AddDays(14), seatsCount: 1);
Console.WriteLine(noSeatsResult);
Console.WriteLine($"Перевірка стану TR-101: місць = {antalyaTour.AvailableSeats}, бронювань у сервісі = {bookingService.Bookings.Count}, IsProcessing = {bookingService.IsProcessing}");

// Спроба забронювати більше місць, ніж є в турі EU-203 (запитано 3 при 2 вільних)
int romeSeatsBefore = romeTour.AvailableSeats;
OperationResult<TravelBooking> overCapacityResult = bookingService.CreateBooking(
    client3, romeTour, departureDate: today.AddDays(30), seatsCount: 3);
Console.WriteLine(overCapacityResult);
Console.WriteLine($"Перевірка стану EU-203: було місць = {romeSeatsBefore}, залишилось = {romeTour.AvailableSeats} (незмінно), бронювань = {bookingService.Bookings.Count}");

// =========================================================================
// 4. Помилкове введення в сервісі бронювання (межа оброблення помилок)
// =========================================================================
Console.WriteLine("\n=== 4. Помилкове введення при бронюванні (окремі повідомлення) ===");

OperationResult<TravelBooking> pastDateResult = bookingService.CreateBooking(
    client3, romeTour, departureDate: today.AddDays(-1), seatsCount: 1);
Console.WriteLine(pastDateResult);

OperationResult<TravelBooking> badReturnDateResult = bookingService.CreateBooking(
    client3, romeTour, departureDate: today.AddDays(10), seatsCount: 1, returnDate: today.AddDays(10));
Console.WriteLine(badReturnDateResult);

OperationResult<TravelBooking> zeroSeatsResult = bookingService.CreateBooking(
    client3, romeTour, departureDate: today.AddDays(10), seatsCount: 0);
Console.WriteLine(zeroSeatsResult);

OperationResult<TravelBooking> nullClientResult = bookingService.CreateBooking(
    client: null, romeTour, departureDate: today.AddDays(10), seatsCount: 1);
Console.WriteLine(nullClientResult);

Console.WriteLine($"Стан після серії помилок: EU-203 місць = {romeTour.AvailableSeats}, бронювань = {bookingService.Bookings.Count}, IsProcessing = {bookingService.IsProcessing}");

// =========================================================================
// 5. Скасування, повторне скасування та відновлення працездатності
// =========================================================================
Console.WriteLine("\n=== 5. Скасування бронювання та відновлення після помилки ===");

TravelBooking firstBooking = okResult.Value!;
Console.WriteLine(bookingService.CancelBooking(firstBooking));
Console.WriteLine($"Після скасування TB-0001 у TR-101 місць: {antalyaTour.AvailableSeats}, доступний: {antalyaTour.IsAvailable}");

// Повторне скасування має завершитися контрольованою помилкою без повторного додавання місця
Console.WriteLine(bookingService.CancelBooking(firstBooking));
Console.WriteLine($"Після повторного скасування у TR-101 місць: {antalyaTour.AvailableSeats} (стан узгоджений)");

// Повторна спроба бронювання звільненого місця проходить успішно
OperationResult<TravelBooking> recoveredBooking = bookingService.CreateBooking(
    client3, antalyaTour, departureDate: today.AddDays(14), seatsCount: 1);
Console.WriteLine($"{recoveredBooking} | Залишок місць у TR-101: {antalyaTour.AvailableSeats}");

static void TryValidate(string scenario, Action action)
{
    try
    {
        action();
        Console.WriteLine($"- {scenario}: помилку не зафіксовано.");
    }
    catch (ArgumentOutOfRangeException ex)
    {
        Console.WriteLine($"- {scenario} -> [{ex.GetType().Name}] параметр '{ex.ParamName}': {ex.Message.Split(Environment.NewLine)[0]}");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"- {scenario} -> [{ex.GetType().Name}] параметр '{ex.ParamName}': {ex.Message.Split(Environment.NewLine)[0]}");
    }
}
