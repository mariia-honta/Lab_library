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

public record CreateBookCommand : IRequest<Either<BookException, Book>>
{
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required int CopiesCount { get; init; }
    public required Guid PublisherId { get; init; }
    public required IReadOnlyList<Guid> GenreIds { get; init; }
    public required IReadOnlyList<Guid> AuthorIds { get; init; }
    public PrintDetails? PrintDetails { get; init; }
}

public class CreateBookCommandHandler(
    IBookRepository bookRepository,
    IPublisherRepository publisherRepository,
    IGenreRepository genreRepository,
    IAuthorRepository authorRepository,
    INotificationService notificationService)
    : IRequestHandler<CreateBookCommand, Either<BookException, Book>>
{
    public async Task<Either<BookException, Book>> Handle(CreateBookCommand request, CancellationToken cancellationToken)
    {
        var publisherId = new PublisherId(request.PublisherId);
        var genreIds = request.GenreIds.Select(x => new GenreId(x)).Distinct().ToList();
        var authorIds = request.AuthorIds.Select(x => new AuthorId(x)).Distinct().ToList();

        var existingBook = await bookRepository.GetByTitle(request.Title, cancellationToken);

        return await existingBook.MatchAsync(
            b => new BookAlreadyExistsException(b.Id),
            () => CheckPublisher(publisherId, cancellationToken)
                .BindAsync(_ => CheckGenres(genreIds, cancellationToken))
                .BindAsync(_ => CheckAuthors(authorIds, cancellationToken))
                .BindAsync(_ => CreateEntity(request, publisherId, genreIds, authorIds, cancellationToken)));
    }

    private async Task<Either<BookException, Unit>> CheckPublisher(
        PublisherId publisherId,
        CancellationToken cancellationToken)
    {
        var publisher = await publisherRepository.GetById(publisherId, cancellationToken);

        return publisher.Match<Either<BookException, Unit>>(
            _ => Unit.Default,
            () => new BookPublisherNotFoundException(BookId.Empty(), publisherId));
    }

    private async Task<Either<BookException, Unit>> CheckGenres(
        IReadOnlyList<GenreId> genreIds,
        CancellationToken cancellationToken)
    {
        var genres = await genreRepository.GetByIds(genreIds, cancellationToken);
        var missingIds = genreIds.Except(genres.Select(x => x.Id)).ToList();

        if (missingIds.Count > 0)
        {
            return new BookGenresNotFoundException(BookId.Empty(), missingIds);
        }

        return Unit.Default;
    }

    private async Task<Either<BookException, Unit>> CheckAuthors(
        IReadOnlyList<AuthorId> authorIds,
        CancellationToken cancellationToken)
    {
        var authors = await authorRepository.GetByIds(authorIds, cancellationToken);
        var missingIds = authorIds.Except(authors.Select(x => x.Id)).ToList();

        if (missingIds.Count > 0)
        {
            return new BookAuthorsNotFoundException(BookId.Empty(), missingIds);
        }

        return Unit.Default;
    }

    private async Task<Either<BookException, Book>> CreateEntity(
        CreateBookCommand request,
        PublisherId publisherId,
        IReadOnlyList<GenreId> genreIds,
        IReadOnlyList<AuthorId> authorIds,
        CancellationToken cancellationToken)
    {
        try
        {
            var book = Book.New(
                BookId.New(),
                request.Title,
                request.Description,
                request.CopiesCount,
                publisherId,
                request.PrintDetails);

            book.SetGenres(genreIds);
            book.SetAuthors(authorIds);

            await bookRepository.Add(book, cancellationToken);
            await notificationService.SendBookCreatedNotification(book, cancellationToken);

            return book;
        }
        catch (Exception exception)
        {
            return new BookUnhandledException(BookId.Empty(), exception);
        }
    }
}