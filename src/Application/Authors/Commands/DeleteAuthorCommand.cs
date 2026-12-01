using Application.Authors.Exceptions;
using Application.Common.Interfaces.Repositories;
using Domain.Authors;
using LanguageExt;
using MediatR;
using Unit = LanguageExt.Unit;

namespace Application.Authors.Commands;

public record DeleteAuthorCommand : IRequest<Either<AuthorException, Unit>>
{
    public required Guid AuthorId { get; init; }
}

public class DeleteAuthorCommandHandler(IAuthorRepository authorRepository)
    : IRequestHandler<DeleteAuthorCommand, Either<AuthorException, Unit>>
{
    public async Task<Either<AuthorException, Unit>> Handle(
        DeleteAuthorCommand request,
        CancellationToken cancellationToken)
    {
        var authorId = new AuthorId(request.AuthorId);
        var author = await authorRepository.GetById(authorId, cancellationToken);

        return await author.MatchAsync(
            a => CheckHasNoBooks(a.Id, cancellationToken)
                .BindAsync(_ => DeleteEntity(a, cancellationToken)),
            () => new AuthorNotFoundException(authorId));
    }

    private async Task<Either<AuthorException, Unit>> CheckHasNoBooks(
        AuthorId authorId,
        CancellationToken cancellationToken)
    {
        var hasBooks = await authorRepository.HasBooks(authorId, cancellationToken);

        if (hasBooks)
        {
            return new AuthorHasBooksException(authorId);
        }

        return Unit.Default;
    }

    private async Task<Either<AuthorException, Unit>> DeleteEntity(
        Author author,
        CancellationToken cancellationToken)
    {
        try
        {
            await authorRepository.Delete(author, cancellationToken);
            return Unit.Default;
        }
        catch (Exception exception)
        {
            return new AuthorUnhandledException(author.Id, exception);
        }
    }
}