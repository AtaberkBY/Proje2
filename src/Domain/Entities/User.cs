using Domain.Common;
using Domain.Enums;
using Domain.Exceptions;

namespace Domain.Entities;

public class User : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public RoleTypes Role { get; private set; } = RoleTypes.User;
    public DateTime? UpdatedDate { get; private set; } //bunu sonra yapcaz
    public bool IsDeleted { get; private set; } = false;
    public DateTime? DeletedDate { get; private set; }

    private User() { } // EF Core için parametresiz private constructor

    public User(string name, string email, string passwordHash, RoleTypes role = RoleTypes.User)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Ad boş olamaz.");

        if (string.IsNullOrWhiteSpace(email))
            throw new DomainException("Email boş olamaz.");

        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new DomainException("Şifre boş olamaz.");

        if (!Enum.IsDefined(typeof(RoleTypes), role))
            throw new DomainException("Geçersiz rol.");

        Id = Guid.NewGuid();
        Name = name;
        Email = email;
        PasswordHash = passwordHash;
        Role = role;
    }

    public void SetRole(RoleTypes newRole)
    {
        Role = newRole;
    }

    public void SetUpdateDate()
    {
        UpdatedDate = DateTime.UtcNow;
    }

    public void ChangeRole(RoleTypes newRole)
    {
        if (Role == newRole) return;

        SetRole(newRole);
        SetUpdateDate();
    }
}