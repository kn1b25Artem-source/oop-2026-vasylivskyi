using TravelApp.Models;

namespace TravelApp.Delegates;

/// <summary>
/// Власний делегат добору туристичних пропозицій за довільним критерієм
/// (країною, тривалістю, граничною ціною тощо).
/// </summary>
public delegate bool TourFilterDelegate(Tour tour);

/// <summary>
/// Сервіс добору турів і розрахунку цін зі знижкою за допомогою делегатів та лямбда-виразів.
/// </summary>
public static class TourSelectionService
{
    /// <summary>
    /// Підзадача 1: застосовує власний делегат TourFilterDelegate до колекції турів.
    /// </summary>
    public static List<Tour> FilterTours(IEnumerable<Tour> tours, TourFilterDelegate filter)
    {
        ArgumentNullException.ThrowIfNull(tours);
        ArgumentNullException.ThrowIfNull(filter);

        List<Tour> matched = [];
        foreach (Tour tour in tours)
        {
            if (filter(tour))
            {
                matched.Add(tour);
            }
        }

        return matched;
    }

    /// <summary>
    /// Альтернативний метод добору зі стандартним делегатом Predicate&lt;Tour&gt;.
    /// </summary>
    public static List<Tour> FilterWithPredicate(IEnumerable<Tour> tours, Predicate<Tour> predicate)
    {
        ArgumentNullException.ThrowIfNull(tours);
        ArgumentNullException.ThrowIfNull(predicate);

        return tours.Where(t => predicate(t)).ToList();
    }

    /// <summary>
    /// Фабрика замикання (closure): створює делегат добору за країною, тривалістю та граничною ціною.
    /// </summary>
    public static TourFilterDelegate CreateCriteriaFilter(
        string? country = null,
        int? minDurationDays = null,
        decimal? maxPrice = null)
    {
        return tour =>
            (string.IsNullOrWhiteSpace(country) ||
             tour.Country.Equals(country.Trim(), StringComparison.OrdinalIgnoreCase)) &&
            (!minDurationDays.HasValue || tour.DurationDays >= minDurationDays.Value) &&
            (!maxPrice.HasValue || tour.CalculatePrice() <= maxPrice.Value);
    }

    /// <summary>
    /// Підзадача 3: обчислення вартості одного туру з урахуванням знижки через Func&lt;Tour, decimal&gt;.
    /// </summary>
    public static decimal CalculateDiscountedPrice(Tour tour, Func<Tour, decimal> discountPricingStrategy)
    {
        ArgumentNullException.ThrowIfNull(tour);
        ArgumentNullException.ThrowIfNull(discountPricingStrategy);

        decimal discounted = discountPricingStrategy(tour);
        return discounted < 0 ? 0 : Math.Round(discounted, 2);
    }

    /// <summary>
    /// Підсумовує вартість колекції турів із застосуванням стратегії знижки Func&lt;Tour, decimal&gt;.
    /// </summary>
    public static decimal CalculateTotalWithDiscount(
        IEnumerable<Tour> tours,
        Func<Tour, decimal> discountPricingStrategy)
    {
        ArgumentNullException.ThrowIfNull(tours);
        ArgumentNullException.ThrowIfNull(discountPricingStrategy);

        return tours.Sum(tour => CalculateDiscountedPrice(tour, discountPricingStrategy));
    }
}
