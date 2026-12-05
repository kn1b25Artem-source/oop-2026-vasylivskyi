namespace TravelApp.Interfaces;

/// <summary>
/// Контракт для туристичних пропозицій, які підтримують бронювання та його скасування.
/// </summary>
public interface IBookable
{
    bool IsAvailable { get; }

    void Book();

    void CancelBooking();

    string GetInfo();
}
