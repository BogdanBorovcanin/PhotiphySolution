using Photiphy.Application.Common.Authorization;
using Photiphy.Application.Common.Messaging;
using Photiphy.Application.Features.UserManagement.Common;
using Photiphy.Domain.Identity;

namespace Photiphy.Application.Features.UserManagement.GetUserBrief;

public sealed record GetUserBriefQuery(Guid Id) : IRequest<UserBriefResponse>, IRequireRole
{
    public Role RequiredRole => Role.Admin;
}
