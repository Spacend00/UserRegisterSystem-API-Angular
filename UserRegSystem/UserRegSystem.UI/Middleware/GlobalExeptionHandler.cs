using Microsoft.AspNetCore.Diagnostics;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace UserRegSystem.UI.Middleware
{
    public class GlobalExeptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExeptionHandler> _logger;

        public GlobalExeptionHandler(ILogger<GlobalExeptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            _logger.LogError(exception, "Beklenmeyen bir hata oluştu.");

            var (statusCode, title, detail) = MapException(exception);

            var problemDetails = new ProblemDetails 
            {
                Status = statusCode,
                Title = title,
                Detail = detail
            };

            httpContext.Response.StatusCode = statusCode;

            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

            return true;
        }

        private static (int StatusCode, string Title, string Detail) MapException(Exception exception)
        {
            return exception switch
            {
                ValidationException validationEx => (StatusCodes.Status400BadRequest, "Doğrulama hatası.", string.Join(" | ", validationEx.Errors.Select(e => e.ErrorMessage))),

                InvalidOperationException => (StatusCodes.Status409Conflict, "İşlem gerçekleştirilemedi.", exception.Message),

                UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "Yetkisiz erişim", exception.Message),

                _ => (StatusCodes.Status500InternalServerError, "Beklenmeyen bir hata oluştu.", "Lütfen daha sonra tekrar deneyin.")
            };


        }
    }
}
