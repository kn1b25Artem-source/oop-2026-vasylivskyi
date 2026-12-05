namespace TravelApp.Models;

/// <summary>
/// Клас туристичної путівки, побудований на основі композиції.
/// Перевіряє клієнта, тур, кількість місць і коректність дат подорожі
/// ДО резервування місць у турі, зберігаючи узгоджений стан при помилці.
/// </summary>
public class TravelBooking
{
    private static int _nextNumber = 1;

    public TravelBooking(
        Client client,
        Tour tour,
        DateOnly departureDate,
        int seatsCount = 1,
        DateOnly? returnDate = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentNullException.ThrowIfNull(tour);

        if (seatsCount < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(seatsCount),
                seatsCount,
                "Кількість місць у бронюванні повинна становити щонайменше 1.");
        }

        DateOnly today = DateOnly.FromDateTime(DateTime.Today);
        if (departureDate < today)
        {
            throw new ArgumentOutOfRangeException(
                nameof(departureDate),
                departureDate,
                "Дата виїзду не може бути в минулому.");
        }

        DateOnly effectiveReturnDate = returnDate ?? departureDate.AddDays(tour.DurationDays);
        if (effectiveReturnDate <= departureDate)
        {
            throw new ArgumentException(
                "Дата повернення повинна бути пізнішою за дату виїзду.",
                nameof(returnDate));
        }

        // Резервування виконується лише після успішної валідації всіх параметрів.
        // У разі нестачі місць Tour.BookTour викине TourCapacityException без зміни стану.
        tour.BookTour(client, seatsCount);

        BookingCode = $"TB-{_nextNumber++:D4}";
        Client = client;
        Tour = tour;
        SeatsCount = seatsCount;
        BookingDate = DateTime.Now;
        DepartureDate = departureDate;
        ReturnDate = effectiveReturnDate;
        TotalPrice = tour.CalculatePrice() * seatsCount;
        Status = BookingStatus.Confirmed;
    }

    public string BookingCode { get; }

    public Client Client { get; }

    public Tour Tour { get; }

    public int SeatsCount { get; }

    public DateTime BookingDate { get; }

    public DateOnly DepartureDate { get; }

    public DateOnly ReturnDate { get; }

    public decimal TotalPrice { get; }

    public BookingStatus Status { get; private set; }

    public void Cancel()
    {
        if (Status == BookingStatus.Cancelled)
        {
            throw new InvalidOperationException($"Бронювання {BookingCode} уже скасовано.");
        }

        Tour.ReleaseSeats(SeatsCount);
        Status = BookingStatus.Cancelled;
    }

    public string GetSummary()
    {
        string statusText = Status == BookingStatus.Confirmed ? "підтверджено" : "скасовано";
        return $"Путівка {BookingCode} [{statusText}] | Клієнт: {Client.GetContactInfo()} | " +
               $"Тур: {Tour.OfferCode} ({Tour.Country}, {Tour.City}) | Місць: {SeatsCount} | " +
               $"Дати: {DepartureDate:dd.MM.yyyy}–{ReturnDate:dd.MM.yyyy} | Сума: {TotalPrice:0.##} грн";
    }
}
