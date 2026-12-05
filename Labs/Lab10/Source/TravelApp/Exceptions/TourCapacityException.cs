namespace TravelApp.Exceptions;

/// <summary>
/// Власний виняток предметної області, який сигналізує про спробу забронювати тур
/// без достатньої кількості вільних місць.
/// </summary>
public sealed class TourCapacityException : Exception
{
    public TourCapacityException(string offerCode, int requestedSeats, int availableSeats)
        : base(BuildMessage(offerCode, requestedSeats, availableSeats))
    {
        OfferCode = offerCode;
        RequestedSeats = requestedSeats;
        AvailableSeats = availableSeats;
    }

    public TourCapacityException(
        string offerCode,
        int requestedSeats,
        int availableSeats,
        Exception innerException)
        : base(BuildMessage(offerCode, requestedSeats, availableSeats), innerException)
    {
        OfferCode = offerCode;
        RequestedSeats = requestedSeats;
        AvailableSeats = availableSeats;
    }

    public string OfferCode { get; }

    public int RequestedSeats { get; }

    public int AvailableSeats { get; }

    private static string BuildMessage(string offerCode, int requestedSeats, int availableSeats) =>
        availableSeats == 0
            ? $"Для туру {offerCode} немає вільних місць (запитано: {requestedSeats}, доступно: 0)."
            : $"Для туру {offerCode} недостатньо вільних місць (запитано: {requestedSeats}, доступно: {availableSeats}).";
}
