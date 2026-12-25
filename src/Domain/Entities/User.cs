using Domain.Common;
using Domain.Exceptions;

namespace Domain.Entities;

public class User : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public string Role { get; private set; } = string.Empty;
    public DateTime? UpdatedDate { get; private set; } //bunu sonra yapcaz
    public bool IsDeleted { get; private set; } = false;
    public DateTime? DeletedDate { get; private set; }

    private User() { } // EF Core için parametresiz private constructor

    public User(string name, string email, string passwordHash, string role)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Ad boş olamaz.");

        if (string.IsNullOrWhiteSpace(email))
            throw new DomainException("Email boş olamaz.");

        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new DomainException("Şifre boş olamaz.");

        if (string.IsNullOrWhiteSpace(role))
            throw new DomainException("Rol boş olamaz.");

        Id = Guid.NewGuid();
        Name = name;
        Email = email;
        PasswordHash = passwordHash;
        Role = role;
    }

    public void UpdateEmail(string newEmail)
    {
        if (string.IsNullOrWhiteSpace(newEmail))
            throw new DomainException("Yeni email boş olamaz.");

        Email = newEmail;
    }
}