using Application.Books.Exceptions;
using Application.Common.Interfaces.Repositories;
using Domain.Books;
using LanguageExt;
using MediatR;
using Unit = LanguageExt.Unit;

namespace Application.Books.Commands;

public record DeleteBookCommand : IRequest<Either<BookException, Unit>>
{
    public required Guid BookId { get; init; }
}

public class DeleteBookCommandHandler(IBookRepository bookRepository)
    : IRequestHandler<DeleteBookCommand, Either<BookException, Unit>>
{
    public async Task<Either<BookException, Unit>> Handle(
        DeleteBookCommand request,
        CancellationToken cancellationToken)
    {
        var bookId = new BookId(request.BookId);
        var book = await bookRepository.GetById(bookId, cancellationToken);

        return await book.MatchAsync(
            b => DeleteEntity(b, cancellationToken),
            () => new BookNotFoundException(bookId));
    }

    private async Task<Either<BookException, Unit>> DeleteEntity(
        Book book,
        CancellationToken cancellationToken)
    {
        try
        {
            await bookRepository.Delete(book, cancellationToken);
            return Unit.Default;
        }
        catch (Exception exception)
        {
            return new BookUnhandledException(book.Id, exception);
        }
    }
}