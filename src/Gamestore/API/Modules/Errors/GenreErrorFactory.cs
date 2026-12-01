using Application.Genres.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace API.Modules.Errors;

public static class GenreErrorFactory
{
    public static ObjectResult ToObjectResult(this GenreException error)
    {
        return new ObjectResult(error.Message)
        {
            StatusCode = error switch
            {
                GenreAlreadyExistsException => StatusCodes.Status409Conflict,
                GenreNotFoundException => StatusCodes.Status404NotFound,
                UnhandledGenreException => StatusCodes.Status500InternalServerError,
                _ => throw new NotImplementedException("Genre error handler is not implemented."),
            },
        };
    }
}
