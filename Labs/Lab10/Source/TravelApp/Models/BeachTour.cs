namespace TravelApp.Models;

public class BeachTour : Tour
{
    private const decimal AllInclusiveMarkup = 0.30m;

    public BeachTour(
        string country,
        string city,
        decimal price,
        bool allInclusive,
        int durationDays = 7,
        int availableSeats = 10,
        string? offerCode = null,
        DateOnly? plannedDepartureDate = null,
        string? transferDetails = null)
        : base(country, city, price, durationDays, availableSeats, offerCode, plannedDepartureDate, transferDetails)
    {
        AllInclusive = allInclusive;
    }

    public bool AllInclusive { get; set; }

    public override string TourType => "Пляжний тур";

    public override decimal CalculatePrice()
    {
        decimal price = base.CalculatePrice();
        return AllInclusive ? price + price * AllInclusiveMarkup : price;
    }

    protected override string GetDetails() =>
        AllInclusive ? "все включено" : "лише проживання";
}
