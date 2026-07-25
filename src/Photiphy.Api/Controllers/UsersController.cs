using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Photiphy.Application.Common.Messaging;
using Photiphy.Application.Common.Pagination;
using Photiphy.Application.Features.UserManagement.Common;
using Photiphy.Application.Features.UserManagement.GetUserBrief;
using Photiphy.Application.Features.UserManagement.GetUserById;
using Photiphy.Application.Features.UserManagement.ListUserBriefs;
using Photiphy.Application.Features.UserManagement.ListUsers;

namespace Photiphy.Api.Controllers;

/// <summary>
/// Administration of the identity provider's users. Every action additionally
/// requires the admin role, enforced by the authorization pipeline behavior.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class UsersController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResponse<UserResponse>>> List(
        [FromQuery] PagedRequest request,
        CancellationToken cancellationToken)
    {
        var users = await sender.Send(new ListUsersQuery(request), cancellationToken);
        return Ok(users);
    }

    [HttpGet("briefs")]
    public async Task<ActionResult<PagedResponse<UserBriefResponse>>> ListBriefs(
        [FromQuery] PagedRequest request,
        CancellationToken cancellationToken)
    {
        var users = await sender.Send(new ListUserBriefsQuery(request), cancellationToken);
        return Ok(users);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<UserResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var user = await sender.Send(new GetUserByIdQuery(id), cancellationToken);
        return Ok(user);
    }

    [HttpGet("{id:guid}/brief")]
    public async Task<ActionResult<UserBriefResponse>> GetBrief(Guid id, CancellationToken cancellationToken)
    {
        var user = await sender.Send(new GetUserBriefQuery(id), cancellationToken);
        return Ok(user);
    }
}
