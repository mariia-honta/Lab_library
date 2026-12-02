using Application.Common.Interfaces.Services;
using Infrastructure.Persistence;
using LanguageExt;

namespace Infrastructure.Services;

public class TransactionService(ApplicationDbContext context) : ITransactionService
{
    public async Task<Either<TLeft, TRight>> ExecuteAsync<TLeft, TRight>(
        Func<Task<Either<TLeft, TRight>>> operation,
        CancellationToken cancellationToken)
    {
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var result = await operation();

            if (result.IsRight)
            {
                await transaction.CommitAsync(cancellationToken);
            }
            else
            {
                await transaction.RollbackAsync(cancellationToken);
            }

            return result;
        }
        catch
        {
            await transaction.RollbackAsync(CancellationToken.None);
            throw;
        }
    }
}