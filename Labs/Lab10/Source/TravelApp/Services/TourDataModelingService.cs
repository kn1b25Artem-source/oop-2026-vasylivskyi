using TravelApp.Models;

namespace TravelApp.Services;

/// <summary>
/// Сервіс сучасного моделювання даних для TravelApp:
/// безпечна обробка nullable-полів, класифікація через pattern matching,
/// неруйнівне оновлення record (with) та робота з індексами (^) і діапазонами (..).
/// </summary>
public static class TourDataModelingService
{
    /// <summary>
    /// Підзадача 1: неруйнівне створення оновленого зведення через вираз with.
    /// </summary>
    public static TourSummary WithUpdatedOffer(
        TourSummary summary,
        decimal? newPrice = null,
        string? transferDetails = null,
        DateOnly? departureDate = null)
    {
        ArgumentNullException.ThrowIfNull(summary);

        return summary with
        {
            FinalPrice = newPrice ?? summary.FinalPrice,
            TransferDetails = transferDetails ?? summary.TransferDetails,
            DepartureDate = departureDate ?? summary.DepartureDate
        };
    }

    /// <summary>
    /// Підзадача 2: безпечне форматування необов'язкової дати виїзду.
    /// </summary>
    public static string FormatDepartureDate(TourSummary summary)
    {
        ArgumentNullException.ThrowIfNull(summary);

        return summary.DepartureDate is DateOnly date
            ? date.ToString("dd.MM.yyyy")
            : "Дата виїзду не визначена";
    }

    /// <summary>
    /// Підзадача 2: безпечне форматування необов'язкових даних трансферу (property pattern).
    /// </summary>
    public static string FormatTransfer(TourSummary summary)
    {
        ArgumentNullException.ThrowIfNull(summary);

        return summary.TransferDetails is { Length: > 0 } transfer
            ? transfer
            : "Трансфер не включено";
    }

    /// <summary>
    /// Підзадача 2: безпечне форматування необов'язкових контактних даних клієнта.
    /// </summary>
    public static string FormatContact(TourSummary summary)
    {
        ArgumentNullException.ThrowIfNull(summary);

        return summary.ContactInfo is { Length: > 0 } contact
            ? contact
            : "Контактні дані не вказано";
    }

    /// <summary>
    /// Підзадача 3: класифікація туру за ціною та тривалістю через switch-expression
    /// із property, relational та logical patterns.
    /// </summary>
    public static string ClassifyTour(TourSummary summary)
    {
        ArgumentNullException.ThrowIfNull(summary);

        return summary switch
        {
            { FinalPrice: >= 35000m, Duration.Days: >= 7 } => "Преміальний тривалий тур",
            { FinalPrice: >= 35000m, Duration.Days: < 7 } => "Преміальний короткий тур",
            { FinalPrice: >= 18000m and < 35000m, Duration.Days: >= 6 } => "Оптимальний тур для відпустки",
            { FinalPrice: < 18000m, Duration.Days: >= 6 } => "Бюджетний тривалий тур",
            { Duration.Days: <= 4 } => "Короткий вікенд-тур",
            _ => "Стандартна туристична пропозиція"
        };
    }

    /// <summary>
    /// Класифікація туру відносно цінових діапазонів (record struct PriceRange).
    /// </summary>
    public static string GetPriceSegment(TourSummary summary, PriceRange budgetRange, PriceRange midRange)
    {
        ArgumentNullException.ThrowIfNull(summary);

        return summary.FinalPrice switch
        {
            var p when budgetRange.Contains(p) => $"Економ ({budgetRange})",
            var p when midRange.Contains(p) => $"Середній ({midRange})",
            _ => $"Преміум (понад {midRange.MaxPrice:0.##} грн)"
        };
    }

    /// <summary>
    /// Підзадача 3: виділення префікса коду пропозиції за допомогою діапазону [..2].
    /// Безпечно обробляє null, порожні та короткі рядки.
    /// </summary>
    public static string GetOfferPrefix(string? offerCode)
    {
        if (string.IsNullOrWhiteSpace(offerCode))
        {
            return "Н/Д";
        }

        string normalized = offerCode.Trim();
        return normalized.Length >= 2 ? normalized[..2] : normalized;
    }

    /// <summary>
    /// Підзадача 3: виділення останніх 3 символів коду пропозиції за допомогою діапазону [^3..].
    /// Безпечно обробляє null, порожні та короткі рядки.
    /// </summary>
    public static string GetOfferNumberPart(string? offerCode)
    {
        if (string.IsNullOrWhiteSpace(offerCode))
        {
            return "Н/Д";
        }

        string normalized = offerCode.Trim();
        return normalized.Length >= 3 ? normalized[^3..] : normalized;
    }

    /// <summary>
    /// Підзадача 3: отримання останнього символу коду пропозиції через індекс із кінця [^1].
    /// </summary>
    public static string GetLastOfferSymbol(string? offerCode)
    {
        if (string.IsNullOrWhiteSpace(offerCode))
        {
            return "Н/Д";
        }

        string normalized = offerCode.Trim();
        return normalized[^1].ToString();
    }

    /// <summary>
    /// Безпечний зріз перших N зведень масиву через діапазон [..take].
    /// </summary>
    public static TourSummary[] GetFirstSummaries(TourSummary[]? summaries, int count)
    {
        if (summaries is null || summaries.Length == 0 || count <= 0)
        {
            return [];
        }

        int take = Math.Min(count, summaries.Length);
        return summaries[..take];
    }

    /// <summary>
    /// Безпечний зріз останніх N зведень масиву через індекс із кінця [^take..].
    /// </summary>
    public static TourSummary[] GetLastSummaries(TourSummary[]? summaries, int count)
    {
        if (summaries is null || summaries.Length == 0 || count <= 0)
        {
            return [];
        }

        int take = Math.Min(count, summaries.Length);
        return summaries[^take..];
    }

    /// <summary>
    /// Безпечний зріз «внутрішніх» елементів масиву [1..^1] (без першого та останнього).
    /// </summary>
    public static TourSummary[] GetMiddleSummaries(TourSummary[]? summaries)
    {
        if (summaries is null || summaries.Length < 3)
        {
            return [];
        }

        return summaries[1..^1];
    }
}
