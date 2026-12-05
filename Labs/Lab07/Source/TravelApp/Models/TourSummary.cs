namespace TravelApp.Models;

/// <summary>
/// Скорочена проєкція туристичної пропозиції для LINQ-запитів (Select).
/// </summary>
public sealed record TourSummary(
    string Destination,
    string TourType,
    decimal FinalPrice,
    int DurationDays);

/// <summary>
/// Агрегована статистика туристичних пропозицій за країною (GroupBy).
/// </summary>
public sealed record CountryTourStatistics(
    string Country,
    int OffersCount,
    decimal AveragePrice,
    decimal MinPrice,
    decimal MaxPrice);
