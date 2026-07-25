using Photiphy.Application.Common.Interfaces;
using Photiphy.Application.Common.Messaging;
using Photiphy.Application.Common.Pagination;
using Photiphy.Application.Features.UserManagement.Common;

namespace Photiphy.Application.Features.UserManagement.ListUserBriefs;

internal sealed class ListUserBriefsHandler(IUserDirectory directory)
    : IRequestHandler<ListUserBriefsQuery, PagedResponse<UserBriefResponse>>
{
    public async Task<PagedResponse<UserBriefResponse>> Handle(
        ListUserBriefsQuery request,
        CancellationToken cancellationToken)
    {
        // No role lookup here: that is what makes the brief list cheap.
        var page = await directory.SearchAsync(request.Paging, cancellationToken);

        return page.Map(UserBriefResponse.From);
    }
}
