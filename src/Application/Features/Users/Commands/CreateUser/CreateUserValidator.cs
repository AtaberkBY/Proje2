using FluentValidation;

namespace Application.Features.Users.Commands.CreateUser;

public sealed class CreateUserValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Ad boş olamaz.")
            .MaximumLength(200).WithMessage("Ad en fazla 200 karakter olabilir.");

        RuleFor(x => x.Email)
            .NotEmpty().EmailAddress().WithMessage("Email adresi geçerli formatta olmalıdır.");

        RuleFor(x => x.PasswordHash)
            .NotEmpty().WithMessage("Parola boş olamaz.");

        RuleFor(x => x.Role)
            .NotEmpty().WithMessage("Rol boş olamaz.");
    }
}
