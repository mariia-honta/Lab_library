using Application.Books.Exceptions;
using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Domain.Books;
using LanguageExt;
using MediatR;

namespace Application.Books.Commands;

public record UploadBookCoverCommand : IRequest<Either<BookException, BookCover>>
{
    public required Guid BookId { get; init; }
    public required string FileName { get; init; }
    public required long FileSize { get; init; }
    public required Stream Content { get; init; }
}

public class UploadBookCoverCommandHandler(
    IBookRepository bookRepository,
    IBookCoverRepository bookCoverRepository,
    IFileStorage fileStorage,
    ITransactionService transactionService)
    : IRequestHandler<UploadBookCoverCommand, Either<BookException, BookCover>>
{
    public async Task<Either<BookException, BookCover>> Handle(
        UploadBookCoverCommand request,
        CancellationToken cancellationToken)
    {
        return await transactionService.ExecuteAsync(
            () => UploadInTransaction(request, cancellationToken),
            cancellationToken);
    }

    private async Task<Either<BookException, BookCover>> UploadInTransaction(
        UploadBookCoverCommand request,
        CancellationToken cancellationToken)
    {
        var bookId = new BookId(request.BookId);
        var book = await bookRepository.GetById(bookId, cancellationToken);

        return await book.MatchAsync(
            b => CreateCover(b.Id, request, cancellationToken),
            () => new BookNotFoundException(bookId));
    }

    private async Task<Either<BookException, BookCover>> CreateCover(
        BookId bookId,
        UploadBookCoverCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var cover = BookCover.New(BookCoverId.New(), request.FileName, bookId);

            await bookCoverRepository.Add(cover, cancellationToken);
            await fileStorage.UploadAsync(cover.GetStoragePath(), request.Content, cancellationToken);

            return cover;
        }
        catch (Exception exception)
        {
            return new BookUnhandledException(bookId, exception);
        }
    }
}