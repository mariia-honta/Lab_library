using Application.Common.Interfaces.Repositories;
using Application.Genres.Exceptions;
using Domain.Genres;
using LanguageExt;
using MediatR;
using Unit = LanguageExt.Unit;

namespace Application.Genres.Commands;

public record DeleteGenreCommand : IRequest<Either<GenreException, Unit>>
{
    public required Guid GenreId { get; init; }
}

public class DeleteGenreCommandHandler(IGenreRepository genreRepository)
    : IRequestHandler<DeleteGenreCommand, Either<GenreException, Unit>>
{
    public async Task<Either<GenreException, Unit>> Handle(
        DeleteGenreCommand request,
        CancellationToken cancellationToken)
    {
        var genreId = new GenreId(request.GenreId);
        var genre = await genreRepository.GetById(genreId, cancellationToken);

        return await genre.MatchAsync(
            g => CheckHasNoBooks(g.Id, cancellationToken)
                .BindAsync(_ => DeleteEntity(g, cancellationToken)),
            () => new GenreNotFoundException(genreId));
    }

    private async Task<Either<GenreException, Unit>> CheckHasNoBooks(
        GenreId genreId,
        CancellationToken cancellationToken)
    {
        var hasBooks = await genreRepository.HasBooks(genreId, cancellationToken);

        if (hasBooks)
        {
            return new GenreHasBooksException(genreId);
        }

        return Unit.Default;
    }

    private async Task<Either<GenreException, Unit>> DeleteEntity(
        Genre genre,
        CancellationToken cancellationToken)
    {
        try
        {
            await genreRepository.Delete(genre, cancellationToken);
            return Unit.Default;
        }
        catch (Exception exception)
        {
            return new GenreUnhandledException(genre.Id, exception);
        }
    }
}