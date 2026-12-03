using Application.Games.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class GameErrorFactory
{
    public static ObjectResult ToObjectResult(this GameException error)
    {
        return new ObjectResult(error.Message)
        {
            StatusCode = error switch
            {
                GameAlreadyExistsException => StatusCodes.Status409Conflict,
                GameNotFoundException => StatusCodes.Status404NotFound,
                GameGenresNotFoundException => StatusCodes.Status404NotFound,
                GameUnhandledException => StatusCodes.Status500InternalServerError,
                _ => throw new NotImplementedException("Game error handler is not implemented.")
            }
        };
    }
}