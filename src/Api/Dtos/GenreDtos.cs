using Domain.Genres;

namespace Api.Dtos;

public record GenreDto(Guid Id, string Name, DateTime CreatedAt, DateTime? UpdatedAt)
{
    public static GenreDto FromDomainModel(Genre genre)
        => new(genre.Id.Value, genre.Name, genre.CreatedAt, genre.UpdatedAt);
}

public record CreateGenreDto(string Name);

public record UpdateGenreDto(Guid Id, string Name);