namespace TravelApp.Models;

/// <summary>
/// Базовий абстрактний клас туристичної пропозиції.
/// Містить спільні для всіх турів дані, перевірки й бронювання.
/// </summary>
public abstract class Tour
{
    private string _country = string.Empty;
    private string _city = string.Empty;
    private decimal _price;

    protected Tour(string country, string city, decimal price)
    {
        Country = country;
        City = city;
        Price = price;
    }

    public string Country
    {
        get => _country;
        set => _country = RequireText(value, "Країна");
    }

    public string City
    {
        get => _city;
        set => _city = RequireText(value, "Місто");
    }

    public decimal Price
    {
        get => _price;
        set
        {
            if (value <= 0)
            {
                throw new ArgumentException("Ціна туру повинна бути більшою за нуль.");
            }

            _price = value;
        }
    }

    public Client? BookedBy { get; private set; }

    public bool IsAvailable => BookedBy is null;

    public abstract string TourType { get; }

    public virtual decimal CalculatePrice()
    {
        return Price;
    }

    protected abstract string GetDetails();

    public string GetInfo()
    {
        string status = BookedBy is null ? "доступний" : $"заброньовано: {BookedBy.Name}";
        return $"{TourType}: {Country}, {City} ({GetDetails()}) – {CalculatePrice():0.##} грн [{status}]";
    }

    public void BookTour(Client client)
    {
        ArgumentNullException.ThrowIfNull(client);

        if (!IsAvailable)
        {
            throw new InvalidOperationException($"Тур «{Country}, {City}» уже заброньовано.");
        }

        BookedBy = client;
    }

    public void CancelBooking()
    {
        if (IsAvailable)
        {
            throw new InvalidOperationException($"Тур «{Country}, {City}» не заброньовано, скасовувати нічого.");
        }

        BookedBy = null;
    }

    private static string RequireText(string value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException($"Поле «{fieldName}» не може бути порожнім.");
        }

        return value.Trim();
    }
}
