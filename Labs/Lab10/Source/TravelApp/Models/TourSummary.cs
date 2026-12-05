namespace TravelApp.Models;

/// <summary>
/// Незмінна модель зведення туристичної пропозиції (sealed record).
/// Поєднує обов'язкові характеристики туру, значення TourDuration
/// та необов'язкові nullable-поля (дата виїзду, трансфер, контакти).
/// </summary>
public sealed record TourSummary(
    string OfferCode,
    string Destination,
    string TourType,
    decimal FinalPrice,
    TourDuration Duration,
    DateOnly? DepartureDate = null,
    string? TransferDetails = null,
    string? ContactInfo = null)
{
    public int DurationDays => Duration.Days;

    /// <summary>
    /// Перетворює наявну сутність Tour (та за потреби Client) у незмінне зведення TourSummary.
    /// </summary>
    public static TourSummary FromTour(Tour tour, Client? client = null)
    {
        ArgumentNullException.ThrowIfNull(tour);

        Client? effectiveClient = client ?? tour.BookedBy;

        return new TourSummary(
            OfferCode: tour.OfferCode,
            Destination: $"{tour.Country}, {tour.City}",
            TourType: tour.TourType,
            FinalPrice: tour.CalculatePrice(),
            Duration: new TourDuration(tour.DurationDays),
            DepartureDate: tour.PlannedDepartureDate,
            TransferDetails: tour.TransferDetails,
            ContactInfo: effectiveClient?.GetContactInfo());
    }

    /// <summary>
    /// Формує зведення безпосередньо з оформленого бронювання TravelBooking.
    /// </summary>
    public static TourSummary FromBooking(TravelBooking booking)
    {
        ArgumentNullException.ThrowIfNull(booking);

        return new TourSummary(
            OfferCode: booking.Tour.OfferCode,
            Destination: $"{booking.Tour.Country}, {booking.Tour.City}",
            TourType: booking.Tour.TourType,
            FinalPrice: booking.TotalPrice,
            Duration: new TourDuration(booking.Tour.DurationDays),
            DepartureDate: booking.DepartureDate,
            TransferDetails: booking.Tour.TransferDetails,
            ContactInfo: booking.Client.GetContactInfo());
    }
}

/// <summary>
/// Агрегована статистика туристичних пропозицій за країною (GroupBy).
/// </summary>
public sealed record CountryTourStatistics(
    string Country,
    int OffersCount,
    decimal AveragePrice,
    decimal MinPrice,
    decimal MaxPrice);
