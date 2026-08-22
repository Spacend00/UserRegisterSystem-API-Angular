

using MediatR;
using UserRegSystem.Application.Features.Auth.Login;
using UserRegSystem.Application.Features.Auth.Register;

namespace UserRegSystem.UI.Endpoints
{
    public static class AuthEndpoints
    {
        public static void MapAuthEndpoints(this WebApplication app)
        {
            var group = app.MapGroup("api/auth").WithTags("Auth");

            group.MapPost("/register", async (RegisterCommand command, IMediator mediator) =>
            {
                var result = await mediator.Send(command);
                return Results.Ok(result);
            });

            group.MapPost("/login", async (LoginCommand command, IMediator mediator) =>
            {
                var result = await mediator.Send(command);
                return Results.Ok(result);
            });
        }
    }
}
