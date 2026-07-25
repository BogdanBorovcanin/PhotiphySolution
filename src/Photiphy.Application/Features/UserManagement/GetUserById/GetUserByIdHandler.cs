using Photiphy.Application.Common.Exceptions;
using Photiphy.Application.Common.Interfaces;
using Photiphy.Application.Common.Messaging;
using Photiphy.Application.Features.UserManagement.Common;

namespace Photiphy.Application.Features.UserManagement.GetUserById;

internal sealed class GetUserByIdHandler(IUserDirectory directory)
    : IRequestHandler<GetUserByIdQuery, UserResponse>
{
    public async Task<UserResponse> Handle(
        GetUserByIdQuery request,
        CancellationToken cancellationToken)
    {
        var user = await directory.FindByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException("User", request.Id);

        var roles = await directory.GetRoleNamesAsync(user.Id, cancellationToken);

        return UserResponse.From(user, roles);
    }
}
