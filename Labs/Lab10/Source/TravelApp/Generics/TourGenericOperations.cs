using TravelApp.Exceptions;
using TravelApp.Models;

namespace TravelApp.Generics;

/// <summary>
/// Узагальнені методи для роботи з туристичними пропозиціями та бронюваннями.
/// </summary>
public static class TourGenericOperations
{
    public static T ChooseBy<T, TKey>(T first, T second, Func<T, TKey> selector)
        where TKey : IComparable<TKey>
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        ArgumentNullException.ThrowIfNull(selector);

        return selector(first).CompareTo(selector(second)) >= 0
            ? first
            : second;
    }

    public static string DescribeTour<T>(T tour)
        where T : Tour
    {
        ArgumentNullException.ThrowIfNull(tour);

        return $"[{typeof(T).Name}] {tour.TourType}: {tour.Country}, {tour.City} — " +
               $"тривалість: {tour.DurationDays} дн., підсумкова ціна: {tour.CalculatePrice():0.##} грн, " +
               $"вільних місць: {tour.AvailableSeats}";
    }

    public static OperationResult<T> TryReserveSeat<T>(T tour)
        where T : Tour
    {
        if (tour is null)
        {
            return OperationResult<T>.Failure("Туристичну пропозицію не передано.");
        }

        if (!tour.TryReserveSeat())
        {
            return OperationResult<T>.Failure($"У турі «{tour.Country}, {tour.City}» немає вільних місць.");
        }

        return OperationResult<T>.Success(
            tour,
            $"Місце у турі «{tour.Country}, {tour.City}» успішно зарезервовано.");
    }

    public static OperationResult<TravelBooking> TryCreateBooking<T>(
        Client client,
        T tour,
        DateOnly departureDate)
        where T : Tour
    {
        try
        {
            TravelBooking booking = new(client, tour, departureDate);
            return OperationResult<TravelBooking>.Success(
                booking,
                $"Путівку {booking.BookingCode} успішно оформлено.");
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or TourCapacityException)
        {
            return OperationResult<TravelBooking>.Failure(ex.Message);
        }
    }
}
