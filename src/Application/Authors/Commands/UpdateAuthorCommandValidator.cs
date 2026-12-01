using FluentValidation;

namespace Application.Authors.Commands;

public class UpdateAuthorCommandValidator : AbstractValidator<UpdateAuthorCommand>
{
    public UpdateAuthorCommandValidator()
    {
        RuleFor(x => x.AuthorId).NotEmpty();
        RuleFor(x => x.FullName).NotEmpty().MinimumLength(2).MaximumLength(255);
        RuleFor(x => x.Country).MaximumLength(100);
        RuleFor(x => x.BirthYear)
            .InclusiveBetween(1, DateTime.UtcNow.Year)
            .When(x => x.BirthYear.HasValue);
    }
}