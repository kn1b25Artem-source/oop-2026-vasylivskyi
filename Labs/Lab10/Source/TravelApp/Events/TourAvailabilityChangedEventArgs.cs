namespace TravelApp.Events;

/// <summary>
/// Аргументи події зміни доступності туру.
/// Передають код пропозиції, напрям, попередню та нову кількість місць і статус доступності.
/// </summary>
public sealed class TourAvailabilityChangedEventArgs : EventArgs
{
    public TourAvailabilityChangedEventArgs(
        string offerCode,
        string destination,
        int previousSeats,
        int newSeats,
        bool isAvailable)
    {
        OfferCode = offerCode;
        Destination = destination;
        PreviousSeats = previousSeats;
        NewSeats = newSeats;
        IsAvailable = isAvailable;
        ChangedAt = DateTime.Now;
    }

    public string OfferCode { get; }

    public string Destination { get; }

    public int PreviousSeats { get; }

    public int NewSeats { get; }

    public bool IsAvailable { get; }

    public DateTime ChangedAt { get; }
}
