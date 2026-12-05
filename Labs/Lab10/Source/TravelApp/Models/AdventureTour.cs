namespace TravelApp.Models;

public class AdventureTour : Tour
{
    private const decimal DifficultyMarkup = 0.10m;
    private const decimal InsuranceFee = 1500m;
    private int _difficultyLevel;

    public AdventureTour(
        string country,
        string city,
        decimal price,
        int difficultyLevel,
        int durationDays = 4,
        int availableSeats = 8,
        string? offerCode = null,
        DateOnly? plannedDepartureDate = null,
        string? transferDetails = null)
        : base(country, city, price, durationDays, availableSeats, offerCode, plannedDepartureDate, transferDetails)
    {
        DifficultyLevel = difficultyLevel;
    }

    public int DifficultyLevel
    {
        get => _difficultyLevel;
        set
        {
            if (value < 1 || value > 3)
            {
                throw new ArgumentException("Рівень складності повинен бути від 1 до 3.");
            }

            _difficultyLevel = value;
        }
    }

    public override string TourType => "Пригодницький тур";

    public override decimal CalculatePrice()
    {
        decimal price = base.CalculatePrice();
        return price + price * DifficultyMarkup * DifficultyLevel + InsuranceFee;
    }

    protected override string GetDetails() =>
        $"складність {DifficultyLevel} з 3, зі страховкою";
}
