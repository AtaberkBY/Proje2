using System.Linq;
using Application.Features.Users.UpdateUserRole.Commands;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Users.UpdateUserRole.Commands;

public sealed class UpdateUserRoleCommandValidator
    : AbstractValidator<UpdateUserRoleCommand>
{
    public UpdateUserRoleCommandValidator()
    {
        RuleFor(x => x.Dto)
            .Must(dto => dto.UserId.GetValueOrDefault() != Guid.Empty || !string.IsNullOrWhiteSpace(dto.Email))
            .WithMessage("KullanıcıID veya Email adresi boş olamaz.");

        RuleFor(x => x.Dto.Email)
            .EmailAddress().WithMessage("Email formatı geçersiz")
            .When(x => !string.IsNullOrWhiteSpace(x.Dto.Email));

        RuleFor(x => x.Dto.Role)
            .NotEmpty()
            .WithMessage("Rol boş olamaz.")
            .Must(role => Enum.GetNames<RoleTypes>()
            .Contains(role, StringComparer.OrdinalIgnoreCase))
        .WithMessage($"Geçersiz rol. Geçerli roller: {string.Join(", ", Enum.GetNames<RoleTypes>())}");

        RuleFor(x => x.Dto)
            .Must(d => d.UserId.HasValue ^ !string.IsNullOrWhiteSpace(d.Email))
            .WithMessage("UserId veya Email alanlarından yalnızca biri belirtilmelidir.");


    }
}