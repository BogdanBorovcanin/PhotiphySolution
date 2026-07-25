using Photiphy.Application.Common.Exceptions;
using Photiphy.Application.Common.Interfaces;
using Photiphy.Application.Common.Messaging;
using Photiphy.Application.Features.UserManagement.Common;

namespace Photiphy.Application.Features.UserManagement.GetUserBrief;

internal sealed class GetUserBriefHandler(IUserDirectory directory)
    : IRequestHandler<GetUserBriefQuery, UserBriefResponse>
{
    public async Task<UserBriefResponse> Handle(
        GetUserBriefQuery request,
        CancellationToken cancellationToken)
    {
        var user = await directory.FindByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException("User", request.Id);

        return UserBriefResponse.From(user);
    }
}
