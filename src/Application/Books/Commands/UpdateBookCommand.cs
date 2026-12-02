using Application.Books.Exceptions;
using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Domain.Authors;
using Domain.Books;
using Domain.Genres;
using Domain.Publishers;
using LanguageExt;
using MediatR;
using Unit = LanguageExt.Unit;

namespace Application.Books.Commands;

public record UpdateBookCommand : IRequest<Either<BookException, Book>>
{
    public required Guid BookId { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required int CopiesCount { get; init; }
    public required Guid PublisherId { get; init; }
    public required IReadOnlyList<Guid> GenreIds { get; init; }
    public required IReadOnlyList<Guid> AuthorIds { get; init; }
    public PrintDetails? PrintDetails { get; init; }
}

public class UpdateBookCommandHandler(
    IBookRepository bookRepository,
    IPublisherRepository publisherRepository,
    IGenreRepository genreRepository,
    IAuthorRepository authorRepository,
    ITransactionService transactionService)
    : IRequestHandler<UpdateBookCommand, Either<BookException, Book>>
{
    public async Task<Either<BookException, Book>> Handle(
        UpdateBookCommand request,
        CancellationToken cancellationToken)
    {
        return await transactionService.ExecuteAsync(
            () => UpdateInTransaction(request, cancellationToken),
            cancellationToken);
    }

    private async Task<Either<BookException, Book>> UpdateInTransaction(
        UpdateBookCommand request,
        CancellationToken cancellationToken)
    {
        var bookId = new BookId(request.BookId);
        var publisherId = new PublisherId(request.PublisherId);
        var genreIds = request.GenreIds.Select(x => new GenreId(x)).Distinct().ToList();
        var authorIds = request.AuthorIds.Select(x => new AuthorId(x)).Distinct().ToList();

        var book = await bookRepository.GetById(bookId, cancellationToken);

        return await book.MatchAsync(
            b => CheckDuplicates(b.Id, request.Title, cancellationToken)
                .BindAsync(_ => CheckPublisher(b.Id, publisherId, cancellationToken))
                .BindAsync(_ => CheckGenres(b.Id, genreIds, cancellationToken))
                .BindAsync(_ => CheckAuthors(b.Id, authorIds, cancellationToken))
                .BindAsync(_ => UpdateEntity(b, request, publisherId, genreIds, authorIds, cancellationToken)),
            () => new BookNotFoundException(bookId));
    }

    private async Task<Either<BookException, Unit>> CheckDuplicates(
        BookId currentBookId,
        string title,
        CancellationToken cancellationToken)
    {
        var book = await bookRepository.GetByTitle(title, cancellationToken);

        return book.Match<Either<BookException, Unit>>(
            b => b.Id == currentBookId ? Unit.Default : new BookAlreadyExistsException(b.Id),
            () => Unit.Default);
    }

    private async Task<Either<BookException, Unit>> CheckPublisher(
        BookId bookId,
        PublisherId publisherId,
        CancellationToken cancellationToken)
    {
        var publisher = await publisherRepository.GetById(publisherId, cancellationToken);

        return publisher.Match<Either<BookException, Unit>>(
            _ => Unit.Default,
            () => new BookPublisherNotFoundException(bookId, publisherId));
    }

    private async Task<Either<BookException, Unit>> CheckGenres(
        BookId bookId,
        IReadOnlyList<GenreId> genreIds,
        CancellationToken cancellationToken)
    {
        var genres = await genreRepository.GetByIds(genreIds, cancellationToken);
        var missingIds = genreIds.Except(genres.Select(x => x.Id)).ToList();

        if (missingIds.Count > 0)
        {
            return new BookGenresNotFoundException(bookId, missingIds);
        }

        return Unit.Default;
    }

    private async Task<Either<BookException, Unit>> CheckAuthors(
        BookId bookId,
        IReadOnlyList<AuthorId> authorIds,
        CancellationToken cancellationToken)
    {
        var authors = await authorRepository.GetByIds(authorIds, cancellationToken);
        var missingIds = authorIds.Except(authors.Select(x => x.Id)).ToList();

        if (missingIds.Count > 0)
        {
            return new BookAuthorsNotFoundException(bookId, missingIds);
        }

        return Unit.Default;
    }

    private async Task<Either<BookException, Book>> UpdateEntity(
        Book book,
        UpdateBookCommand request,
        PublisherId publisherId,
        IReadOnlyList<GenreId> genreIds,
        IReadOnlyList<AuthorId> authorIds,
        CancellationToken cancellationToken)
    {
        try
        {
            book.UpdateDetails(
                request.Title,
                request.Description,
                request.CopiesCount,
                publisherId,
                request.PrintDetails);

            book.SetGenres(genreIds);
            book.SetAuthors(authorIds);

            return await bookRepository.Update(book, cancellationToken);
        }
        catch (Exception exception)
        {
            return new BookUnhandledException(book.Id, exception);
        }
    }
}