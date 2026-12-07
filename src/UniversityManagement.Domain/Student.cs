namespace UniversityManagement.Domain;

public class Student : Entity
{
    private readonly string _name = string.Empty;
    private readonly string _email = string.Empty;
    private readonly string? _middleName;

    public required string Name
    {
        get => _name;
        init
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value, nameof(Name));
            _name = value.Trim();
        }
    }

    public required string Email
    {
        get => _email;
        init
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value, nameof(Email));
            var email = value.Trim();
            if (!IsValidEmail(email))
                throw new ArgumentException($"Email '{value}' has invalid format.", nameof(Email));
            _email = email;
        }
    }

    public string? MiddleName
    {
        get => _middleName;
        init
        {
            if (value is not null && string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Middle name cannot be blank. Leave it null if there is none.", nameof(MiddleName));
            _middleName = value?.Trim();
        }
    }

    public string FullName => MiddleName is null ? Name : $"{Name} {MiddleName}";

    private static bool IsValidEmail(string email)
    {
        var at = email.IndexOf('@');
        return at > 0
               && at == email.LastIndexOf('@')
               && email.IndexOf('.', at) > at + 1
               && !email.EndsWith('.')
               && !email.Contains(' ');
    }

    public override string ToString() => FullName;
}
