using TravelApp.Exceptions;
using TravelApp.Generics;
using TravelApp.Models;

namespace TravelApp.Services;

/// <summary>
/// Сервіс бронювання туристичних пропозицій із чіткою межею оброблення помилок.
/// Відокремлює бізнес-помилку вичерпаної місткості (TourCapacityException)
/// від помилок некоректних вхідних даних і гарантує збереження узгодженого стану.
/// </summary>
public sealed class TourBookingService
{
    private readonly List<TravelBooking> _bookings = [];
    private readonly List<string> _operationLog = [];

    public IReadOnlyList<TravelBooking> Bookings => _bookings;

    public IReadOnlyList<string> OperationLog => _operationLog;

    /// <summary>
    /// Ознака активного виконання операції; гарантовано скидається у блоці finally.
    /// </summary>
    public bool IsProcessing { get; private set; }

    /// <summary>
    /// Оформлює бронювання туру з окремою обробкою очікуваних винятків.
    /// Неочікувані системні винятки не перехоплюються і не приховуються.
    /// </summary>
    public OperationResult<TravelBooking> CreateBooking(
        Client? client,
        Tour? tour,
        DateOnly departureDate,
        int seatsCount = 1,
        DateOnly? returnDate = null)
    {
        IsProcessing = true;
        try
        {
            TravelBooking booking = new(client!, tour!, departureDate, seatsCount, returnDate);
            _bookings.Add(booking);

            string successMsg = $"Оформлено {booking.BookingCode} на тур {booking.Tour.OfferCode} ({booking.SeatsCount} місц.).";
            _operationLog.Add($"[УСПІХ] {successMsg}");
            return OperationResult<TravelBooking>.Success(booking, successMsg);
        }
        catch (TourCapacityException ex)
        {
            string message =
                $"Недостатньо місць у турі {ex.OfferCode}: запитано {ex.RequestedSeats}, доступно {ex.AvailableSeats}. " +
                "Оберіть іншу дату або зменште кількість місць.";
            _operationLog.Add($"[МІСТКІСТЬ] {message}");
            return OperationResult<TravelBooking>.Failure(message);
        }
        catch (ArgumentNullException ex)
        {
            string message = $"Не передано обов'язковий об'єкт (параметр «{ex.ParamName}»).";
            _operationLog.Add($"[НЕКОРЕКТНІ ДАНІ] {message}");
            return OperationResult<TravelBooking>.Failure(message);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            string reason = ex.Message.Split(Environment.NewLine)[0];
            string message = $"Значення параметра «{ex.ParamName}» ({ex.ActualValue}) виходить за допустимі межі: {reason}";
            _operationLog.Add($"[НЕКОРЕКТНІ ДАНІ] {message}");
            return OperationResult<TravelBooking>.Failure(message);
        }
        catch (ArgumentException ex)
        {
            string reason = ex.Message.Split(Environment.NewLine)[0];
            string message = $"Некоректні вхідні дані (параметр «{ex.ParamName}»): {reason}";
            _operationLog.Add($"[НЕКОРЕКТНІ ДАНІ] {message}");
            return OperationResult<TravelBooking>.Failure(message);
        }
        catch (InvalidOperationException ex)
        {
            string message = $"Операція недопустима в поточному стані: {ex.Message}";
            _operationLog.Add($"[СТАН] {message}");
            return OperationResult<TravelBooking>.Failure(message);
        }
        finally
        {
            IsProcessing = false;
        }
    }

    /// <summary>
    /// Скасовує наявне бронювання та повертає зайняті місця до туру.
    /// </summary>
    public OperationResult<TravelBooking> CancelBooking(TravelBooking? booking)
    {
        IsProcessing = true;
        try
        {
            ArgumentNullException.ThrowIfNull(booking);

            booking.Cancel();
            string successMsg = $"Бронювання {booking.BookingCode} скасовано, повернено місць: {booking.SeatsCount}.";
            _operationLog.Add($"[СКАСУВАННЯ] {successMsg}");
            return OperationResult<TravelBooking>.Success(booking, successMsg);
        }
        catch (ArgumentNullException ex)
        {
            string message = $"Не передано бронювання для скасування (параметр «{ex.ParamName}»).";
            _operationLog.Add($"[НЕКОРЕКТНІ ДАНІ] {message}");
            return OperationResult<TravelBooking>.Failure(message);
        }
        catch (InvalidOperationException ex)
        {
            string message = $"Не вдалося скасувати бронювання: {ex.Message}";
            _operationLog.Add($"[СТАН] {message}");
            return OperationResult<TravelBooking>.Failure(message);
        }
        finally
        {
            IsProcessing = false;
        }
    }
}
