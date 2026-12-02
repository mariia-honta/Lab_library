using FluentValidation;

namespace Application.Books.Commands;

public class UpdateBookCommandValidator : AbstractValidator<UpdateBookCommand>
{
    public UpdateBookCommandValidator()
    {
        RuleFor(x => x.BookId).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().MinimumLength(3).MaximumLength(255);
        RuleFor(x => x.Description).NotEmpty().MinimumLength(3).MaximumLength(500);
        RuleFor(x => x.CopiesCount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.PublisherId).NotEmpty();
        RuleFor(x => x.GenreIds).NotEmpty();
        RuleForEach(x => x.GenreIds).NotEmpty();
        RuleFor(x => x.AuthorIds).NotEmpty();
        RuleForEach(x => x.AuthorIds).NotEmpty();
        When(x => x.PrintDetails is not null, () =>
        {
            RuleFor(x => x.PrintDetails!.PagesCount)
                .GreaterThan(0)
                .When(x => x.PrintDetails!.PagesCount.HasValue);
            RuleFor(x => x.PrintDetails!.Language).MaximumLength(50);
            RuleFor(x => x.PrintDetails!.Isbn).MaximumLength(20);
            RuleFor(x => x.PrintDetails!.PublishedYear)
                .InclusiveBetween(1450, DateTime.UtcNow.Year)
                .When(x => x.PrintDetails!.PublishedYear.HasValue);
        });
    }
}