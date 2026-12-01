using Application.Authors.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class AuthorErrorFactory
{
    public static ObjectResult ToObjectResult(this AuthorException error)
    {
        return new ObjectResult(error.Message)
        {
            StatusCode = error switch
            {
                AuthorHasBooksException => StatusCodes.Status409Conflict,
                AuthorNotFoundException => StatusCodes.Status404NotFound,
                AuthorUnhandledException => StatusCodes.Status500InternalServerError,
                _ => throw new NotImplementedException("Author error handler is not implemented.")
            }
        };
    }
}