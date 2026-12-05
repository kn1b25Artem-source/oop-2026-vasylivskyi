using TravelApp.Interfaces;

namespace TravelApp.Services;

/// <summary>
/// Єдиний механізм керування бронюванням будь-яких об'єктів,
/// які реалізують інтерфейс IBookable.
/// </summary>
public class BookingManager
{
    private readonly List<IBookable> _bookableItems = new();

    public IReadOnlyList<IBookable> Items => _bookableItems;

    public void AddItem(IBookable item)
    {
        ArgumentNullException.ThrowIfNull(item);
        _bookableItems.Add(item);
    }

    public void BookItem(IBookable item)
    {
        ArgumentNullException.ThrowIfNull(item);
        item.Book();
    }

    public void CancelItem(IBookable item)
    {
        ArgumentNullException.ThrowIfNull(item);
        item.CancelBooking();
    }

    public int BookAllAvailable()
    {
        int bookedCount = 0;
        foreach (IBookable item in _bookableItems)
        {
            if (item.IsAvailable)
            {
                item.Book();
                bookedCount++;
            }
        }

        return bookedCount;
    }

    public int CancelAllBooked()
    {
        int cancelledCount = 0;
        foreach (IBookable item in _bookableItems)
        {
            if (!item.IsAvailable)
            {
                item.CancelBooking();
                cancelledCount++;
            }
        }

        return cancelledCount;
    }

    public void PrintAll(string title)
    {
        Console.WriteLine(title);
        foreach (IBookable item in _bookableItems)
        {
            Console.WriteLine($"- {item.GetInfo()}");
        }
    }
}
