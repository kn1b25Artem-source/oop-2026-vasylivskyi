namespace TravelApp.Models;

public class ExcursionTour : Tour
{
    private const decimal ExcursionFee = 800m;
    private int _excursionCount;

    public ExcursionTour(
        string country,
        string city,
        decimal price,
        int excursionCount,
        int durationDays = 5,
        int availableSeats = 12,
        string? offerCode = null,
        DateOnly? plannedDepartureDate = null,
        string? transferDetails = null)
        : base(country, city, price, durationDays, availableSeats, offerCode, plannedDepartureDate, transferDetails)
    {
        ExcursionCount = excursionCount;
    }

    public int ExcursionCount
    {
        get => _excursionCount;
        set
        {
            if (value < 1)
            {
                throw new ArgumentException("Екскурсійний тур повинен містити хоча б одну екскурсію.");
            }

            _excursionCount = value;
        }
    }

    public override string TourType => "Екскурсійний тур";

    public override decimal CalculatePrice() =>
        base.CalculatePrice() + ExcursionCount * ExcursionFee;

    protected override string GetDetails() =>
        $"екскурсій: {ExcursionCount}";
}
