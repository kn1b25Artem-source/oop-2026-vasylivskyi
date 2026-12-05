using TravelApp.Interfaces;

namespace TravelApp.Models;

/// <summary>
/// Базовий абстрактний клас туристичної пропозиції.
/// Реалізує контракт IBookable для єдиного механізму бронювання всіх типів турів.
/// </summary>
public abstract class Tour : IBookable
{
    private string _country = string.Empty;
    private string _city = string.Empty;
    private decimal _price;
    private bool _isAvailable = true;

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

    public bool IsAvailable => _isAvailable;

    public abstract string TourType { get; }

    public virtual decimal CalculatePrice()
    {
        return Price;
    }

    protected abstract string GetDetails();

    public string GetInfo()
    {
        string status = _isAvailable
            ? "доступний"
            : BookedBy is not null
                ? $"заброньовано: {BookedBy.Name}"
                : "заброньовано";

        return $"{TourType}: {Country}, {City} ({GetDetails()}) – {CalculatePrice():0.##} грн [{status}]";
    }

    /// <summary>
    /// Реалізація IBookable.Book(): переводить тур у стан «заброньовано».
    /// </summary>
    public virtual void Book()
    {
        if (!_isAvailable)
        {
            throw new InvalidOperationException($"Тур «{Country}, {City}» уже заброньовано.");
        }

        _isAvailable = false;
    }

    /// <summary>
    /// Бронювання туру за конкретним клієнтом (збережено сумісність із ЛР №02–03).
    /// </summary>
    public void BookTour(Client client)
    {
        ArgumentNullException.ThrowIfNull(client);
        Book();
        BookedBy = client;
    }

    /// <summary>
    /// Реалізація IBookable.CancelBooking(): скасовує бронювання та повертає тур у доступні.
    /// </summary>
    public virtual void CancelBooking()
    {
        if (_isAvailable)
        {
            throw new InvalidOperationException($"Тур «{Country}, {City}» не заброньовано, скасовувати нічого.");
        }

        _isAvailable = true;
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
