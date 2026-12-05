using TravelApp.Events;
using TravelApp.Exceptions;
using TravelApp.Interfaces;

namespace TravelApp.Models;

/// <summary>
/// Базовий абстрактний клас туристичної пропозиції.
/// Забезпечує перевірку інваріантів (ціна, тривалість, кількість місць, дати),
/// підтримує подію AvailabilityChanged та атомарне бронювання місць із винятком TourCapacityException.
/// </summary>
public abstract class Tour : IBookable
{
    public const int MaxDurationDays = 90;

    private static int _nextOfferNumber = 1;

    private string _country = string.Empty;
    private string _city = string.Empty;
    private decimal _price;
    private int _durationDays;
    private int _availableSeats;
    private bool _isAvailable = true;
    private DateOnly? _plannedDepartureDate;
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
        if (price <= 0m)
        {
            throw new ArgumentOutOfRangeException(
                nameof(price),
                price,
                "Ціна туру повинна бути більшою за нуль.");
        }

        if (durationDays < 1 || durationDays > MaxDurationDays)
        {
            throw new ArgumentOutOfRangeException(
                nameof(durationDays),
                durationDays,
                $"Тривалість туру повинна становити від 1 до {MaxDurationDays} днів.");
        }

        if (availableSeats < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(availableSeats),
                availableSeats,
                "Кількість вільних місць не може бути від'ємною.");
        }

        if (plannedDepartureDate is DateOnly plannedDate &&
            plannedDate < DateOnly.FromDateTime(DateTime.Today))
        {
            throw new ArgumentOutOfRangeException(
                nameof(plannedDepartureDate),
                plannedDate,
                "Запланована дата виїзду не може бути в минулому.");
        }

        OfferCode = string.IsNullOrWhiteSpace(offerCode)
            ? $"TR-{_nextOfferNumber++:D3}"
            : offerCode.Trim().ToUpperInvariant();

        Country = country;
        City = city;
        _price = price;
        _durationDays = durationDays;
        _availableSeats = availableSeats;
        _plannedDepartureDate = plannedDepartureDate;
        TransferDetails = transferDetails;
        _isAvailable = availableSeats > 0;
    }

    public string OfferCode { get; }

    public string Country
    {
        get => _country;
        set => _country = RequireText(value, nameof(value), "Країна");
    }

    public string City
    {
        get => _city;
        set => _city = RequireText(value, nameof(value), "Місто");
    }

    public decimal Price
    {
        get => _price;
        set
        {
            if (value <= 0m)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value),
                    value,
                    "Ціна туру повинна бути більшою за нуль.");
            }

            _price = value;
        }
    }

    public int DurationDays
    {
        get => _durationDays;
        set
        {
            if (value < 1 || value > MaxDurationDays)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value),
                    value,
                    $"Тривалість туру повинна становити від 1 до {MaxDurationDays} днів.");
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
                throw new ArgumentOutOfRangeException(
                    nameof(value),
                    value,
                    "Кількість вільних місць не може бути від'ємною.");
            }

            _availableSeats = value;
        }
    }

    public DateOnly? PlannedDepartureDate
    {
        get => _plannedDepartureDate;
        set
        {
            if (value is DateOnly date && date < DateOnly.FromDateTime(DateTime.Today))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value),
                    date,
                    "Запланована дата виїзду не може бути в минулому.");
            }

            _plannedDepartureDate = value;
        }
    }

    public string? TransferDetails
    {
        get => _transferDetails;
        set => _transferDetails = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    public Client? BookedBy { get; private set; }

    public bool IsAvailable => _isAvailable && _availableSeats > 0;

    public abstract string TourType { get; }

    public event EventHandler<TourAvailabilityChangedEventArgs>? AvailabilityChanged;

    public virtual decimal CalculatePrice() => Price;

    protected abstract string GetDetails();

    public string GetInfo()
    {
        string status = IsAvailable
            ? $"доступний, місць: {AvailableSeats}"
            : BookedBy is not null
                ? $"місць немає (останнє бронювання: {BookedBy.Name})"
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
        _isAvailable = _availableSeats > 0;

        OnAvailabilityChanged(previousSeats);
        return true;
    }

    public void ReleaseSeat() => ReleaseSeats(1);

    /// <summary>
    /// Повертає зазначену кількість місць до доступної квоти туру.
    /// </summary>
    public void ReleaseSeats(int seatsCount)
    {
        if (seatsCount < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(seatsCount),
                seatsCount,
                "Кількість місць для звільнення повинна становити щонайменше 1.");
        }

        int previousSeats = _availableSeats;
        _availableSeats += seatsCount;
        _isAvailable = true;
        BookedBy = null;

        OnAvailabilityChanged(previousSeats);
    }

    public void UpdateAvailableSeats(int newSeats)
    {
        if (newSeats < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(newSeats),
                newSeats,
                "Кількість місць не може бути від'ємною.");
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
        BookInternal(client: null, seatsCount: 1);
    }

    public void BookTour(Client client, int seatsCount = 1)
    {
        ArgumentNullException.ThrowIfNull(client);
        BookInternal(client, seatsCount);
    }

    private void BookInternal(Client? client, int seatsCount)
    {
        // Усі перевірки виконуються ДО зміни стану об'єкта (атомарність)
        if (seatsCount < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(seatsCount),
                seatsCount,
                "Кількість місць для бронювання повинна становити щонайменше 1.");
        }

        if (!_isAvailable || _availableSeats < seatsCount)
        {
            throw new TourCapacityException(OfferCode, seatsCount, _availableSeats);
        }

        int previousSeats = _availableSeats;
        _availableSeats -= seatsCount;
        _isAvailable = _availableSeats > 0;
        if (client is not null)
        {
            BookedBy = client;
        }

        OnAvailabilityChanged(previousSeats);
    }

    public virtual void CancelBooking()
    {
        if (_isAvailable && BookedBy is null)
        {
            throw new InvalidOperationException($"Тур «{Country}, {City}» ({OfferCode}) не заброньовано, скасовувати нічого.");
        }

        ReleaseSeats(1);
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

    private static string RequireText(string value, string paramName, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException($"Поле «{fieldName}» не може бути порожнім.", paramName);
        }

        return value.Trim();
    }
}
