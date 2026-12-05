namespace TravelApp.Models;

/// <summary>
/// Незмінний тип значення (readonly record struct) для представлення тривалості туру.
/// </summary>
public readonly record struct TourDuration
{
    public TourDuration(int days)
    {
        if (days < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(days), "Тривалість туру має становити щонайменше 1 день.");
        }

        Days = days;
    }

    public int Days { get; }

    public int Nights => Math.Max(0, Days - 1);

    public override string ToString() => $"{Days} дн. / {Nights} ноч.";
}

/// <summary>
/// Незмінний тип значення (readonly record struct) для цінового діапазону туру.
/// </summary>
public readonly record struct PriceRange
{
    public PriceRange(decimal minPrice, decimal maxPrice)
    {
        if (minPrice < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(minPrice), "Мінімальна ціна не може бути від'ємною.");
        }

        if (maxPrice < minPrice)
        {
            throw new ArgumentException("Максимальна ціна не може бути меншою за мінімальну.");
        }

        MinPrice = minPrice;
        MaxPrice = maxPrice;
    }

    public decimal MinPrice { get; }

    public decimal MaxPrice { get; }

    public bool Contains(decimal price) => price >= MinPrice && price <= MaxPrice;

    public override string ToString() => $"{MinPrice:0.##}–{MaxPrice:0.##} грн";
}
