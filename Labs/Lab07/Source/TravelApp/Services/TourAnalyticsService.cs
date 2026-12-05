using TravelApp.Models;

namespace TravelApp.Services;

/// <summary>
/// Сервіс аналітики туристичних пропозицій на базі LINQ to Objects.
/// </summary>
public class TourAnalyticsService
{
    public IEnumerable<Tour> FilterAndSortTours(
        IEnumerable<Tour> tours,
        string? country = null,
        decimal? maxPrice = null,
        int? minDurationDays = null)
    {
        ArgumentNullException.ThrowIfNull(tours);

        IEnumerable<Tour> query = tours;

        if (!string.IsNullOrWhiteSpace(country))
        {
            string trimmedCountry = country.Trim();
            query = query.Where(t =>
                t.Country.Equals(trimmedCountry, StringComparison.OrdinalIgnoreCase));
        }

        if (maxPrice.HasValue)
        {
            query = query.Where(t => t.CalculatePrice() <= maxPrice.Value);
        }

        if (minDurationDays.HasValue)
        {
            query = query.Where(t => t.DurationDays >= minDurationDays.Value);
        }

        return query
            .OrderBy(t => t.CalculatePrice())
            .ThenByDescending(t => t.DurationDays);
    }

    public IEnumerable<Tour> GetLongAvailableToursQuerySyntax(
        IEnumerable<Tour> tours,
        int minDays)
    {
        ArgumentNullException.ThrowIfNull(tours);

        return from tour in tours
               where tour.IsAvailable && tour.DurationDays >= minDays
               orderby tour.Country, tour.CalculatePrice() descending
               select tour;
    }

    public IEnumerable<TourSummary> ProjectTourSummaries(IEnumerable<Tour> tours)
    {
        ArgumentNullException.ThrowIfNull(tours);

        return tours.Select(t => new TourSummary(
            Destination: $"{t.Country}, {t.City}",
            TourType: t.TourType,
            FinalPrice: t.CalculatePrice(),
            DurationDays: t.DurationDays));
    }

    public IEnumerable<CountryTourStatistics> GetStatisticsByCountry(IEnumerable<Tour> tours)
    {
        ArgumentNullException.ThrowIfNull(tours);

        return tours
            .GroupBy(t => t.Country)
            .Select(group => new CountryTourStatistics(
                Country: group.Key,
                OffersCount: group.Count(),
                AveragePrice: Math.Round(group.Average(t => t.CalculatePrice()), 2),
                MinPrice: group.Min(t => t.CalculatePrice()),
                MaxPrice: group.Max(t => t.CalculatePrice())))
            .OrderByDescending(stat => stat.OffersCount)
            .ThenBy(stat => stat.AveragePrice);
    }
}
