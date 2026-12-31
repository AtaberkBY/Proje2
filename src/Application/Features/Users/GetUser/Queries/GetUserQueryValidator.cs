using FluentValidation;

namespace Application.Features.Users.GetUser.Queries;

public sealed class GetUserQueryValidator : AbstractValidator<GetUserQuery>
{
    public GetUserQueryValidator()
    {
        RuleFor(x => x.GetUserQueryDto)
            .Must(dto => dto.Id.GetValueOrDefault() != Guid.Empty || !string.IsNullOrWhiteSpace(dto.Email))
            .WithMessage("Kullanıcı ID'si veya Email adresi boş olamaz.");

        RuleFor(x => x.GetUserQueryDto.Email)
            .EmailAddress().WithMessage("Email formatı geçersiz")
            .When(x => !string.IsNullOrWhiteSpace(x.GetUserQueryDto.Email));


    }
}