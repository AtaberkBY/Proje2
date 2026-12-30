using FluentValidation;

namespace Application.Features.Authentication.Register.Commands;

public sealed class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.RegisterRequestDto.Name)
            .NotEmpty().WithMessage("Ad boş olamaz.")
            .MaximumLength(200).WithMessage("Ad en fazla 200 karakter olabilir.");

        RuleFor(x => x.RegisterRequestDto.Email)
            .NotEmpty().EmailAddress().WithMessage("Email adresi geçerli formatta olmalıdır.");

        RuleFor(x => x.RegisterRequestDto.Password)
            .NotEmpty().WithMessage("Parola boş olamaz.")
            .MinimumLength(6).WithMessage("Parola en az 6 karakter olmalıdır.")
            .MaximumLength(100).WithMessage("Parola en fazla 100 karakter olabilir.");

        RuleFor(x => x.RegisterRequestDto.ConfirmPassword)
            .NotEmpty().WithMessage("Parola boş olamaz.");

        RuleFor(x => x.RegisterRequestDto.Password)
            .Equal(x => x.RegisterRequestDto.ConfirmPassword)
            .WithMessage("Parolalar uyuşmuyor.");

    }
}
