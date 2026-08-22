using MediatR;
using UserRegSystem.Application.Features.User.Queries.GetAllActiveUsers;
using UserRegSystem.Application.Features.User.Queries.GetAllUsers;
using UserRegSystem.Application.Features.User.Queries.GetUserById;
using UserRegSystem.Application.Features.User.UserSoftDelete;
using UserRegSystem.Application.Features.User.UserUpdate;

namespace UserRegSystem.UI.Endpoints
{
    public static class UserEndpoints
    {
        public static void MapUserEndpoints(this WebApplication app)
        {
            var group = app.MapGroup("/api/users").WithTags("Users");

            group.MapGet("/all", async (IMediator mediator) =>
            {
                var result = await mediator.Send(new GetAllUsersQuery());
                return Results.Ok(result);
            });

            group.MapGet("/all-active", async (IMediator mediator) =>
            {
                var result = await mediator.Send(new GetAllActiveUsersQuery());
                return Results.Ok(result);
            });

            group.MapGet("/by-id/{id:guid}", async (Guid id, IMediator mediator) =>
            {
                var result = await mediator.Send(new GetUserByIdQuery(id));
                return Results.Ok(result);
            });

            group.MapPut("/update", async (UserUpdateCommand command, IMediator mediator) =>
            {
                await mediator.Send(command);
                return Results.NoContent();
            });

            group.MapDelete("/soft-delete/{id:guid}", async (Guid id, IMediator mediator) =>
            {
                await mediator.Send(new UserSoftDeleteCommand(id));
                return Results.NoContent();
            });
        }
    }
}
