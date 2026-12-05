using TravelApp.Models;

namespace TravelApp.Services;

/// <summary>
/// Каталог турів на основі Dictionary&lt;int, Tour&gt; та черга обробки заявок Queue&lt;TravelBooking&gt;.
/// </summary>
public class TravelAgencyCatalog
{
    private readonly Dictionary<int, Tour> _catalog = new();
    private readonly Queue<TravelBooking> _bookingQueue = new();

    public int TourCount => _catalog.Count;

    public int PendingBookingsCount => _bookingQueue.Count;

    public IReadOnlyCollection<Tour> AllTours => _catalog.Values;

    public void AddTour(int id, Tour tour)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Ідентифікатор туру повинен бути більшим за нуль.");
        }

        ArgumentNullException.ThrowIfNull(tour);

        if (!_catalog.TryAdd(id, tour))
        {
            throw new InvalidOperationException($"Тур з ідентифікатором {id} уже існує в каталозі.");
        }
    }

    public Tour? GetTourById(int id) =>
        _catalog.TryGetValue(id, out Tour? tour) ? tour : null;

    public void EnqueueBooking(TravelBooking booking)
    {
        ArgumentNullException.ThrowIfNull(booking);
        _bookingQueue.Enqueue(booking);
    }

    public TravelBooking? ProcessNextBooking() =>
        _bookingQueue.Count > 0 ? _bookingQueue.Dequeue() : null;

    /// <summary>
    /// Ітератор для лінивого перебору турів заданого напряму (країни або міста).
    /// </summary>
    public IEnumerable<Tour> GetToursByDestination(string destination)
    {
        if (string.IsNullOrWhiteSpace(destination))
        {
            yield break;
        }

        string query = destination.Trim();

        foreach (Tour tour in _catalog.Values)
        {
            if (tour.Country.Equals(query, StringComparison.OrdinalIgnoreCase) ||
                tour.City.Equals(query, StringComparison.OrdinalIgnoreCase))
            {
                yield return tour;
            }
        }
    }

    /// <summary>
    /// Узагальнений метод пошуку турів конкретного типу з обмеженням where T : Tour.
    /// </summary>
    public static IEnumerable<T> FilterTours<T>(IEnumerable<Tour> tours, Func<T, bool> predicate)
        where T : Tour
    {
        ArgumentNullException.ThrowIfNull(tours);
        ArgumentNullException.ThrowIfNull(predicate);

        foreach (Tour tour in tours)
        {
            if (tour is T typedTour && predicate(typedTour))
            {
                yield return typedTour;
            }
        }
    }
}
