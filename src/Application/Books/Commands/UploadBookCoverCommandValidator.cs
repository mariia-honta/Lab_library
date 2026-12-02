using FluentValidation;

namespace Application.Books.Commands;

public class UploadBookCoverCommandValidator : AbstractValidator<UploadBookCoverCommand>
{
    private const long MaxFileSize = 5 * 1024 * 1024;
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];

    public UploadBookCoverCommandValidator()
    {
        RuleFor(x => x.BookId).NotEmpty();
        RuleFor(x => x.FileName)
            .NotEmpty()
            .MaximumLength(255)
            .Must(HaveAllowedExtension)
            .WithMessage("Allowed file extensions: .jpg, .jpeg, .png, .webp");
        RuleFor(x => x.FileSize)
            .GreaterThan(0)
            .LessThanOrEqualTo(MaxFileSize)
            .WithMessage("File size must be greater than 0 and not exceed 5 MB");
    }
    
    private static bool HaveAllowedExtension(string fileName)
        => AllowedExtensions.Contains(Path.GetExtension(fileName)?.ToLowerInvariant());
}