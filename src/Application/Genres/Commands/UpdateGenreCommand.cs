using Application.Common.Interfaces.Repositories;
using Application.Genres.Exceptions;
using Domain.Genres;
using LanguageExt;
using MediatR;
using Unit = LanguageExt.Unit;

namespace Application.Genres.Commands;

public record UpdateGenreCommand : IRequest<Either<GenreException, Genre>>
{
    public required Guid GenreId { get; init; }
    public required string Name { get; init; }
}

public class UpdateGenreCommandHandler(IGenreRepository genreRepository)
    : IRequestHandler<UpdateGenreCommand, Either<GenreException, Genre>>
{
    public async Task<Either<GenreException, Genre>> Handle(
        UpdateGenreCommand request,
        CancellationToken cancellationToken)
    {
        var genreId = new GenreId(request.GenreId);
        var genre = await genreRepository.GetById(genreId, cancellationToken);

        return await genre.MatchAsync(
            g => CheckDuplicates(g.Id, request.Name, cancellationToken)
                .BindAsync(_ => UpdateEntity(g, request, cancellationToken)),
            () => new GenreNotFoundException(genreId));
    }

    private async Task<Either<GenreException, Unit>> CheckDuplicates(
        GenreId currentGenreId,
        string name,
        CancellationToken cancellationToken)
    {
        var genre = await genreRepository.GetByName(name, cancellationToken);

        return genre.Match<Either<GenreException, Unit>>(
            g => g.Id == currentGenreId ? Unit.Default : new GenreAlreadyExistsException(g.Id),
            () => Unit.Default);
    }

    private async Task<Either<GenreException, Genre>> UpdateEntity(
        Genre genre,
        UpdateGenreCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            genre.UpdateDetails(request.Name);
            return await genreRepository.Update(genre, cancellationToken);
        }
        catch (Exception exception)
        {
            return new GenreUnhandledException(genre.Id, exception);
        }
    }
}