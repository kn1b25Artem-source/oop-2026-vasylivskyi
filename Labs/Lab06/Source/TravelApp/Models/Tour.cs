using TravelApp.Interfaces;

namespace TravelApp.Models;

/// <summary>
/// Базовий абстрактний клас туристичної пропозиції.
/// Реалізує контракт IBookable та підтримує тривалість і кількість вільних місць.
/// </summary>
public abstract class Tour : IBookable
{
    private string _country = string.Empty;
    private string _city = string.Empty;
    private decimal _price;
    private int _durationDays;
    private int _availableSeats;
    private bool _isAvailable = true;

    protected Tour(
        string country,
        string city,
        decimal price,
        int durationDays = 7,
        int availableSeats = 10)
    {
        Country = country;
        City = city;
        Price = price;
        DurationDays = durationDays;
        AvailableSeats = availableSeats;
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

    public int DurationDays
    {
        get => _durationDays;
        set
        {
            if (value < 1)
            {
                throw new ArgumentException("Тривалість туру повинна становити щонайменше 1 день.");
            }

            _durationDays = value;
        }
    }

    public int AvailableSeats
    {
        get => _availableSeats;
        private set
        {
            if (value < 0)
            {
                throw new ArgumentException("Кількість вільних місць не може бути від'ємною.");
            }

            _availableSeats = value;
        }
    }

    public Client? BookedBy { get; private set; }

    public bool IsAvailable => _isAvailable && _availableSeats > 0;

    public abstract string TourType { get; }

    public virtual decimal CalculatePrice()
    {
        return Price;
    }

    protected abstract string GetDetails();

    public string GetInfo()
    {
        string status = _isAvailable
            ? $"доступний, місць: {AvailableSeats}"
            : BookedBy is not null
                ? $"заброньовано: {BookedBy.Name}"
                : "заброньовано";

        return $"{TourType}: {Country}, {City} ({GetDetails()}, {DurationDays} дн.) – {CalculatePrice():0.##} грн [{status}]";
    }

    public bool TryReserveSeat()
    {
        if (_availableSeats <= 0)
        {
            return false;
        }

        _availableSeats--;
        return true;
    }

    public void ReleaseSeat()
    {
        _availableSeats++;
    }

    public virtual void Book()
    {
        if (!_isAvailable)
        {
            throw new InvalidOperationException($"Тур «{Country}, {City}» уже заброньовано.");
        }

        if (_availableSeats <= 0)
        {
            throw new InvalidOperationException($"У турі «{Country}, {City}» немає вільних місць.");
        }

        _availableSeats--;
        _isAvailable = false;
    }

    public void BookTour(Client client)
    {
        ArgumentNullException.ThrowIfNull(client);
        Book();
        BookedBy = client;
    }

    public virtual void CancelBooking()
    {
        if (_isAvailable)
        {
            throw new InvalidOperationException($"Тур «{Country}, {City}» не заброньовано, скасовувати нічого.");
        }

        _isAvailable = true;
        _availableSeats++;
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
