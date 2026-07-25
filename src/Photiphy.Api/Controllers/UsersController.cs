using Microsoft.AspNetCore.Mvc;
using Photiphy.Application.Common.Messaging;
using Photiphy.Application.Features.UserManagement.ListUsers;

namespace Photiphy.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class UsersController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<UserDto>>> List(CancellationToken cancellationToken)
    {
        var users = await sender.Send(new ListUsersQuery(), cancellationToken);
        return Ok(users);
    }
}
