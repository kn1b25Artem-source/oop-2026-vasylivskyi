using TravelApp.Interfaces;
using TravelApp.Models;
using TravelApp.Services;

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

// 1. Ієрархія турів (ЛР №03) із підтримкою інтерфейсу IBookable (ЛР №04)
Tour antalyaTour = new BeachTour("Туреччина", "Анталія", 28500, allInclusive: true);
Tour creteTour = new BeachTour("Греція", "Крит", 34000, allInclusive: false);
Tour romeTour = new ExcursionTour("Італія", "Рим", 42300, excursionCount: 3);
Tour yaremcheTour = new AdventureTour("Україна", "Яремче", 9800, difficultyLevel: 2);

// 2. Поліморфна система бронювання через List<IBookable>
BookingManager bookingManager = new();
List<IBookable> bookableOffers = new()
{
    antalyaTour,
    creteTour,
    romeTour,
    yaremcheTour
};

foreach (IBookable offer in bookableOffers)
{
    bookingManager.AddItem(offer);
}

bookingManager.PrintAll("=== Каталог туристичних пропозицій (IBookable) ===");

int bookedCount = bookingManager.BookAllAvailable();
Console.WriteLine($"\nМасове бронювання через інтерфейс IBookable: заброньовано {bookedCount} пропозицій.");
bookingManager.PrintAll("Стан після масового бронювання:");

int cancelledCount = bookingManager.CancelAllBooked();
Console.WriteLine($"\nМасове скасування через інтерфейс IBookable: звільнено {cancelledCount} пропозицій.");

// 3. Композиція об'єктів: оформлення туристичних путівок (TravelBooking)
Console.WriteLine("\n=== Оформлення путівок (композиція TravelBooking) ===");
DateOnly today = DateOnly.FromDateTime(DateTime.Today);

TravelBooking booking1 = new(client1, antalyaTour, today.AddDays(14));
TravelBooking booking2 = new(client2, romeTour, today.AddDays(30));

List<TravelBooking> bookings = new() { booking1, booking2 };
foreach (TravelBooking booking in bookings)
{
    Console.WriteLine(booking.GetSummary());
}

bookingManager.PrintAll("\nСтан каталогу після оформлення путівок:");

// Скасування однієї путівки автоматично робить тур знову доступним
booking1.Cancel();
Console.WriteLine("\nПісля скасування путівки TB-0001:");
Console.WriteLine(booking1.GetSummary());
Console.WriteLine($"Статус туру в каталозі: {antalyaTour.GetInfo()}");

// 4. Перевірка валідації та захисту від некоректного стану
Console.WriteLine("\n=== Перевірка некоректних операцій ===");

try
{
    _ = new TravelBooking(client1, romeTour, today.AddDays(20));
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Захист від повторного бронювання: {ex.Message}");
}

try
{
    booking1.Cancel();
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Захист від повторного скасування: {ex.Message}");
}

try
{
    _ = new TravelBooking(client1, creteTour, today.AddDays(-5));
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Валідація дати виїзду: {ex.Message}");
}
