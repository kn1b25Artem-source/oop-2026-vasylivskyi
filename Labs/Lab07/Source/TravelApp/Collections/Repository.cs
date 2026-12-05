namespace TravelApp.Collections;

/// <summary>
/// Узагальнений контейнер для типобезпечного зберігання об'єктів предметної області.
/// </summary>
public class Repository<T>
{
    private readonly List<T> _items = [];

    public int Count => _items.Count;

    public void Add(T item)
    {
        ArgumentNullException.ThrowIfNull(item);
        _items.Add(item);
    }

    public bool Remove(T item) => _items.Remove(item);

    public IReadOnlyList<T> GetAll() => _items;

    /// <summary>
    /// Узагальнений пошук елементів за умовою з використанням ітератора yield return.
    /// </summary>
    public IEnumerable<T> Find(Func<T, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        foreach (T item in _items)
        {
            if (predicate(item))
            {
                yield return item;
            }
        }
    }
}
