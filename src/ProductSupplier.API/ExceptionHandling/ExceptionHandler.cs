namespace ProductSupplier.API.Controllers.ExceptionHandling
{
    public static class ExceptionHandler
    {
        public static IResult HandleException(Exception ex, HttpContext context, IHostEnvironment env)
        {
            if (ex is KeyNotFoundException)
            {
                context.Response.StatusCode = StatusCodes.Status404NotFound;
                return Results.NotFound(new
                {
                    type = "https://tools.ietf.org/html/rfc7231#section-6.5.4",
                    title = "Not Found",
                    status = 404,
                    detail = ex.Message
                });
            }

            // Return standard response
            return Results.Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                title: "Internal Server Error",
                detail: env.IsDevelopment() ? ex?.Message : null);
        }
    }
}