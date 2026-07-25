using Microsoft.EntityFrameworkCore;
using Photiphy.Application.Common.Interfaces;
using Photiphy.Application.Common.Messaging;

namespace Photiphy.Application.Features.PhotoManagement.ListPhotos;

internal sealed class ListPhotosHandler(
    IApplicationDbContext context,
    IUserContext userContext) : IRequestHandler<ListPhotosQuery, IReadOnlyList<PhotoDto>>
{
    public async Task<IReadOnlyList<PhotoDto>> Handle(
        ListPhotosQuery request,
        CancellationToken cancellationToken)
    {
        var userId = userContext.GetRequiredUserId();

        return await context.Photos
            .AsNoTracking()
            .Where(photo => photo.UploadedByUserId == userId)
            .OrderByDescending(photo => photo.UploadedAtUtc)
            .Select(photo => new PhotoDto(
                photo.Id,
                photo.FileName,
                photo.ContentType,
                photo.SizeInBytes,
                photo.UploadedAtUtc))
            .ToListAsync(cancellationToken);
    }
}
