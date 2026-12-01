using Application.Authors.Exceptions;
using Application.Common.Interfaces.Repositories;
using Domain.Authors;
using LanguageExt;
using MediatR;

namespace Application.Authors.Commands;

public record UpdateAuthorCommand : IRequest<Either<AuthorException, Author>>
{
    public required Guid AuthorId { get; init; }
    public required string FullName { get; init; }
    public string? Country { get; init; }
    public int? BirthYear { get; init; }
}

public class UpdateAuthorCommandHandler(IAuthorRepository authorRepository)
    : IRequestHandler<UpdateAuthorCommand, Either<AuthorException, Author>>
{
    public async Task<Either<AuthorException, Author>> Handle(
        UpdateAuthorCommand request,
        CancellationToken cancellationToken)
    {
        var authorId = new AuthorId(request.AuthorId);
        var author = await authorRepository.GetById(authorId, cancellationToken);

        return await author.MatchAsync(
            a => UpdateEntity(a, request, cancellationToken),
            () => new AuthorNotFoundException(authorId));
    }

    private async Task<Either<AuthorException, Author>> UpdateEntity(
        Author author,
        UpdateAuthorCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            author.UpdateDetails(request.FullName, request.Country, request.BirthYear);
            return await authorRepository.Update(author, cancellationToken);
        }
        catch (Exception exception)
        {
            return new AuthorUnhandledException(author.Id, exception);
        }
    }
}