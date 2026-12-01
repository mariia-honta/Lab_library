using FluentValidation;

namespace Application.Publishers.Commands;

public class CreatePublisherCommandValidator : AbstractValidator<CreatePublisherCommand>
{
    public CreatePublisherCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MinimumLength(2).MaximumLength(255);
        RuleFor(x => x.Country).MaximumLength(100);
    }
}