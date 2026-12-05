using TravelApp.Events;
using TravelApp.Interfaces;

namespace TravelApp.Models;

/// <summary>
/// Базовий абстрактний клас туристичної пропозиції.
/// Виступає видавцем події AvailabilityChanged та підтримує необов'язкові дані
/// (орієнтовну дату виїзду та умови трансферу).
/// </summary>
public abstract class Tour : IBookable
{
    private static int _nextOfferNumber = 1;

    private string _country = string.Empty;
    private string _city = string.Empty;
    private decimal _price;
    private int _durationDays;
    private int _availableSeats;
    private bool _isAvailable = true;
    private string? _transferDetails;

    protected Tour(
        string country,
        string city,
        decimal price,
        int durationDays = 7,
        int availableSeats = 10,
        string? offerCode = null,
        DateOnly? plannedDepartureDate = null,
        string? transferDetails = null)
    {
        OfferCode = string.IsNullOrWhiteSpace(offerCode)
            ? $"TR-{_nextOfferNumber++:D3}"
            : offerCode.Trim().ToUpperInvariant();

        Country = country;
        City = city;
        Price = price;
        DurationDays = durationDays;
        AvailableSeats = availableSeats;
        PlannedDepartureDate = plannedDepartureDate;
        TransferDetails = transferDetails;
        _isAvailable = availableSeats > 0;
    }

    /// <summary>
    /// Унікальний код туристичної пропозиції (наприклад, TR-101).
    /// </summary>
    public string OfferCode { get; }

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

    /// <summary>
    /// Необов'язкова орієнтовна дата виїзду для туру з відкритою датою.
    /// </summary>
    public DateOnly? PlannedDepartureDate { get; set; }

    /// <summary>
    /// Необов'язковий опис трансферу (наприклад, «Аеропорт – готель»).
    /// </summary>
    public string? TransferDetails
    {
        get => _transferDetails;
        set => _transferDetails = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    public Client? BookedBy { get; private set; }

    public bool IsAvailable => _isAvailable && _availableSeats > 0;

    public abstract string TourType { get; }

    /// <summary>
    /// Подія, що сповіщає підписників про зміну доступності або кількості місць туру.
    /// </summary>
    public event EventHandler<TourAvailabilityChangedEventArgs>? AvailabilityChanged;

    public virtual decimal CalculatePrice() => Price;

    protected abstract string GetDetails();

    public string GetInfo()
    {
        string status = IsAvailable
            ? $"доступний, місць: {AvailableSeats}"
            : BookedBy is not null
                ? $"заброньовано: {BookedBy.Name}"
                : $"недоступний, місць: {AvailableSeats}";

        return $"[{OfferCode}] {TourType}: {Country}, {City} ({GetDetails()}, {DurationDays} дн.) – {CalculatePrice():0.##} грн [{status}]";
    }

    public bool TryReserveSeat()
    {
        if (_availableSeats <= 0)
        {
            return false;
        }

        int previousSeats = _availableSeats;
        _availableSeats--;
        if (_availableSeats == 0)
        {
            _isAvailable = false;
        }

        OnAvailabilityChanged(previousSeats);
        return true;
    }

    public void ReleaseSeat()
    {
        int previousSeats = _availableSeats;
        _availableSeats++;
        _isAvailable = true;
        OnAvailabilityChanged(previousSeats);
    }

    public void UpdateAvailableSeats(int newSeats)
    {
        if (newSeats < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(newSeats), "Кількість місць не може бути від'ємною.");
        }

        if (newSeats == _availableSeats)
        {
            return;
        }

        int previousSeats = _availableSeats;
        _availableSeats = newSeats;
        _isAvailable = newSeats > 0;
        if (_isAvailable)
        {
            BookedBy = null;
        }

        OnAvailabilityChanged(previousSeats);
    }

    public virtual void Book()
    {
        BookInternal(client: null);
    }

    public void BookTour(Client client)
    {
        ArgumentNullException.ThrowIfNull(client);
        BookInternal(client);
    }

    private void BookInternal(Client? client)
    {
        if (!_isAvailable)
        {
            throw new InvalidOperationException($"Тур «{Country}, {City}» ({OfferCode}) уже заброньовано.");
        }

        if (_availableSeats <= 0)
        {
            throw new InvalidOperationException($"У турі «{Country}, {City}» ({OfferCode}) немає вільних місць.");
        }

        int previousSeats = _availableSeats;
        _availableSeats--;
        _isAvailable = false;
        BookedBy = client;

        OnAvailabilityChanged(previousSeats);
    }

    public virtual void CancelBooking()
    {
        if (_isAvailable && BookedBy is null)
        {
            throw new InvalidOperationException($"Тур «{Country}, {City}» ({OfferCode}) не заброньовано, скасовувати нічого.");
        }

        int previousSeats = _availableSeats;
        _isAvailable = true;
        _availableSeats++;
        BookedBy = null;

        OnAvailabilityChanged(previousSeats);
    }

    protected virtual void OnAvailabilityChanged(int previousSeats)
    {
        AvailabilityChanged?.Invoke(
            this,
            new TourAvailabilityChangedEventArgs(
                OfferCode,
                $"{Country}, {City}",
                previousSeats,
                _availableSeats,
                IsAvailable));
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
