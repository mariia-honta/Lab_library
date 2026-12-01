using Application.Publishers.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class PublisherErrorFactory
{
    public static ObjectResult ToObjectResult(this PublisherException error)
    {
        return new ObjectResult(error.Message)
        {
            StatusCode = error switch
            {
                PublisherAlreadyExistsException => StatusCodes.Status409Conflict,
                PublisherHasBooksException => StatusCodes.Status409Conflict,
                PublisherNotFoundException => StatusCodes.Status404NotFound,
                PublisherUnhandledException => StatusCodes.Status500InternalServerError,
                _ => throw new NotImplementedException("Publisher error handler is not implemented.")
            }
        };
    }
}