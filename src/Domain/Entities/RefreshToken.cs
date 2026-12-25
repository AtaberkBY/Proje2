using Domain.Common;
using Domain.Exceptions;

namespace Domain.Entities;

public class RefreshToken : BaseEntity
{
    public Guid UserId { get; private set; }
    public string Token { get; private set; } = null!;
    public DateTime ExpirationDate { get; private set; }
    public bool IsRevoked { get; private set; }
    public DateTime? RevokedDate { get; private set; }

    private RefreshToken() { }

    public RefreshToken(Guid userId, string token, DateTime expirationDate, bool isRevoked, DateTime? revokedDate)
    { //çıtırdan kontrol yap
        if (string.IsNullOrWhiteSpace(token))
            throw new DomainException("Token boş olamaz.");

        UserId = userId;
        Token = token;
        ExpirationDate = expirationDate;
        IsRevoked = isRevoked;
        RevokedDate = revokedDate;
    }

    public void Revoke()
    {
        if (IsRevoked)
            throw new DomainException("Token zaten iptal edilmiş.");

        IsRevoked = true;
        RevokedDate = DateTime.UtcNow;
    }
}