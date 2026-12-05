namespace TravelApp.Models;

/// <summary>
/// Клієнт туристичної агенції.
/// </summary>
public class Client
{
    private string _name = string.Empty;
    private string? _email;

    /// <summary>
    /// Ім'я клієнта. Задається обов'язково під час створення та не змінюється надалі.
    /// </summary>
    public required string Name
    {
        get => _name;
        init
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Ім'я клієнта не може бути порожнім.");
            }

            _name = value.Trim();
        }
    }

    /// <summary>
    /// Контактний email клієнта (необов'язковий, але перевіряється при заданні).
    /// </summary>
    public string? Email
    {
        get => _email;
        set
        {
            if (value is null)
            {
                _email = null;
                return;
            }

            if (string.IsNullOrWhiteSpace(value) || !value.Contains('@'))
            {
                throw new ArgumentException("Вкажіть коректну електронну пошту клієнта.");
            }

            _email = value.Trim();
        }
    }

    public string GetContactInfo()
    {
        return Email is null ? Name : $"{Name} ({Email})";
    }
}
