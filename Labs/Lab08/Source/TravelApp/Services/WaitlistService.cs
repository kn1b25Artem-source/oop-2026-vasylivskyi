using TravelApp.Events;
using TravelApp.Models;

namespace TravelApp.Services;

/// <summary>
/// Підписник на подію Tour.AvailabilityChanged, який керує списком очікування клієнтів.
/// Підтримує явну підписку та відписку для контролю життєвого циклу.
/// </summary>
public sealed class WaitlistService
{
    private readonly Dictionary<string, Queue<Client>> _waitlists = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<string> _notifications = [];

    public IReadOnlyList<string> Notifications => _notifications;

    /// <summary>
    /// Підписує сервіс на подію зміни доступності конкретного туру.
    /// </summary>
    public void Subscribe(Tour tour)
    {
        ArgumentNullException.ThrowIfNull(tour);
        tour.AvailabilityChanged += HandleTourAvailabilityChanged;
    }

    /// <summary>
    /// Відписує сервіс від події туру, запобігаючи витокам пам'яті.
    /// </summary>
    public void Unsubscribe(Tour tour)
    {
        ArgumentNullException.ThrowIfNull(tour);
        tour.AvailabilityChanged -= HandleTourAvailabilityChanged;
    }

    /// <summary>
    /// Додає клієнта до списку очікування за кодом пропозиції.
    /// </summary>
    public void AddToWaitlist(Tour tour, Client client)
    {
        ArgumentNullException.ThrowIfNull(tour);
        ArgumentNullException.ThrowIfNull(client);

        if (!_waitlists.TryGetValue(tour.OfferCode, out Queue<Client>? queue))
        {
            queue = new Queue<Client>();
            _waitlists[tour.OfferCode] = queue;
        }

        queue.Enqueue(client);
        Console.WriteLine(
            $"[Список очікування] Клієнта {client.Name} додано у чергу на тур {tour.OfferCode} " +
            $"({tour.Country}, {tour.City}). Позиція в черзі: {queue.Count}.");
    }

    public int GetWaitingCount(string offerCode) =>
        _waitlists.TryGetValue(offerCode, out Queue<Client>? queue) ? queue.Count : 0;

    /// <summary>
    /// Обробник події AvailabilityChanged: оновлює список очікування, коли з'являються вільні місця.
    /// </summary>
    public void HandleTourAvailabilityChanged(object? sender, TourAvailabilityChangedEventArgs e)
    {
        string availabilityText = e.IsAvailable ? "доступний" : "недоступний";
        string logEntry =
            $"[Подія {e.ChangedAt:HH:mm:ss}] Пропозиція {e.OfferCode} ({e.Destination}): " +
            $"місць {e.PreviousSeats} -> {e.NewSeats} ({availabilityText}).";

        _notifications.Add(logEntry);
        Console.WriteLine(logEntry);

        if (e.NewSeats > 0 &&
            _waitlists.TryGetValue(e.OfferCode, out Queue<Client>? queue) &&
            queue.Count > 0)
        {
            Client nextClient = queue.Dequeue();
            string alert =
                $"  -> [Сповіщення] Місце звільнилося! Запропоновано клієнту {nextClient.GetContactInfo()} " +
                $"на тур {e.OfferCode}. Залишилось у списку очікування: {queue.Count}.";

            _notifications.Add(alert);
            Console.WriteLine(alert);
        }
    }
}
