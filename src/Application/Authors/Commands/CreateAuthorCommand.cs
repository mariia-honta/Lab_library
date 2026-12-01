using Application.Authors.Exceptions;
using Application.Common.Interfaces.Repositories;
using Domain.Authors;
using LanguageExt;
using MediatR;

namespace Application.Authors.Commands;

public record CreateAuthorCommand : IRequest<Either<AuthorException, Author>>
{
    public required string FullName { get; init; }
    public string? Country { get; init; }
    public int? BirthYear { get; init; }
}

public class CreateAuthorCommandHandler(IAuthorRepository authorRepository)
    : IRequestHandler<CreateAuthorCommand, Either<AuthorException, Author>>
{
    public async Task<Either<AuthorException, Author>> Handle(
        CreateAuthorCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var author = Author.New(AuthorId.New(), request.FullName, request.Country, request.BirthYear);
            return await authorRepository.Add(author, cancellationToken);
        }
        catch (Exception exception)
        {
            return new AuthorUnhandledException(AuthorId.Empty(), exception);
        }
    }
}