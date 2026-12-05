namespace TravelApp.Models;

/// <summary>
/// Клієнт туристичної агенції.
/// Підтримує обов'язкове ім'я та необов'язкові контактні дані (Email, PhoneNumber).
/// </summary>
public class Client
{
    private string _name = string.Empty;
    private string? _email;
    private string? _phoneNumber;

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

    /// <summary>
    /// Необов'язковий номер телефону клієнта (nullable reference type).
    /// </summary>
    public string? PhoneNumber
    {
        get => _phoneNumber;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                _phoneNumber = null;
                return;
            }

            _phoneNumber = value.Trim();
        }
    }

    public string GetContactInfo()
    {
        string? details = (Email, PhoneNumber) switch
        {
            ({ Length: > 0 } email, { Length: > 0 } phone) => $"{email}, {phone}",
            ({ Length: > 0 } email, _) => email,
            (_, { Length: > 0 } phone) => phone,
            _ => null
        };

        return details is null ? Name : $"{Name} ({details})";
    }
}
