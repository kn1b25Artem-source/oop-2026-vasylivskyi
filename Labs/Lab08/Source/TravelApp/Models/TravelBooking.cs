namespace TravelApp.Models;

/// <summary>
/// Клас туристичної путівки, побудований на основі композиції:
/// об'єднує клієнта, обраний тур та метадані бронювання.
/// </summary>
public class TravelBooking
{
    private static int _nextNumber = 1;

    public TravelBooking(Client client, Tour tour, DateOnly departureDate)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentNullException.ThrowIfNull(tour);

        DateOnly today = DateOnly.FromDateTime(DateTime.Today);
        if (departureDate < today)
        {
            throw new ArgumentException("Дата виїзду не може бути в минулому.");
        }

        tour.BookTour(client);

        BookingCode = $"TB-{_nextNumber++:D4}";
        Client = client;
        Tour = tour;
        BookingDate = DateTime.Now;
        DepartureDate = departureDate;
        TotalPrice = tour.CalculatePrice();
        Status = BookingStatus.Confirmed;
    }

    public string BookingCode { get; }

    public Client Client { get; }

    public Tour Tour { get; }

    public DateTime BookingDate { get; }

    public DateOnly DepartureDate { get; }

    public decimal TotalPrice { get; }

    public BookingStatus Status { get; private set; }

    public void Cancel()
    {
        if (Status == BookingStatus.Cancelled)
        {
            throw new InvalidOperationException($"Бронювання {BookingCode} уже скасовано.");
        }

        Tour.CancelBooking();
        Status = BookingStatus.Cancelled;
    }

    public string GetSummary()
    {
        string statusText = Status == BookingStatus.Confirmed ? "підтверджено" : "скасовано";
        return $"Путівка {BookingCode} [{statusText}] | Клієнт: {Client.GetContactInfo()} | " +
               $"Тур: {Tour.TourType} ({Tour.Country}, {Tour.City}) | " +
               $"Виїзд: {DepartureDate:dd.MM.yyyy} | Сума: {TotalPrice:0.##} грн";
    }
}
