using LanguageExt;

namespace Application.Common.Interfaces.Services;

public interface ITransactionService
{
    Task<Either<TLeft, TRight>> ExecuteAsync<TLeft, TRight>(
        Func<Task<Either<TLeft, TRight>>> operation,
        CancellationToken cancellationToken);
}