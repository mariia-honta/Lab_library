using Domain.Authors;

namespace Api.Dtos;

public record AuthorDto(Guid Id, string FullName, string? Country, int? BirthYear, DateTime CreatedAt, DateTime? UpdatedAt)
{
    public static AuthorDto FromDomainModel(Author author)
        => new(author.Id.Value, author.FullName, author.Country, author.BirthYear, author.CreatedAt, author.UpdatedAt);
}

public record CreateAuthorDto(string FullName, string? Country, int? BirthYear);

public record UpdateAuthorDto(Guid Id, string FullName, string? Country, int? BirthYear);