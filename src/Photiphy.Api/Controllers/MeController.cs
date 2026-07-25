using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Photiphy.Application.Common.Interfaces;
using Photiphy.Domain.Identity;

namespace Photiphy.Api.Controllers;

/// <summary>
/// Exposes the current user as seen through <see cref="IUserContext"/>, which is
/// also what Application-layer handlers consume.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class MeController(IUserContext userContext) : ControllerBase
{
    [HttpGet]
    public ActionResult Get() => Ok(new
    {
        userContext.UserId,
        userContext.UserName,
        userContext.Email,
        userContext.IsAuthenticated,
        Roles = userContext.Roles.Select(role => role.Name),
        IsAdmin = userContext.IsInRole(Role.Admin),
    });
}
