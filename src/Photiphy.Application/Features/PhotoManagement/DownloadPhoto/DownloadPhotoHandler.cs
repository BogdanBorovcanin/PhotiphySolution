using Microsoft.EntityFrameworkCore;
using Photiphy.Application.Common.Exceptions;
using Photiphy.Application.Common.Interfaces;
using Photiphy.Application.Common.Messaging;
using Photiphy.Domain.Entities;

namespace Photiphy.Application.Features.PhotoManagement.DownloadPhoto;

internal sealed class DownloadPhotoHandler(
    IApplicationDbContext context,
    IFileStorage fileStorage,
    IUserContext userContext) : IRequestHandler<DownloadPhotoQuery, DownloadedPhoto>
{
    public async Task<DownloadedPhoto> Handle(
        DownloadPhotoQuery request,
        CancellationToken cancellationToken)
    {
        var userId = userContext.GetRequiredUserId();

        var photo = await context.Photos
            .AsNoTracking()
            .FirstOrDefaultAsync(photo => photo.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Photo), request.Id);

        if (photo.UploadedByUserId != userId)
        {
            throw new ForbiddenAccessException("You can only access photos you uploaded.");
        }

        var content = await fileStorage.DownloadAsync(photo.StorageKey, cancellationToken)
            ?? throw new NotFoundException(
                $"The stored file for photo {photo.Id} is missing.");

        return new DownloadedPhoto(content, photo.FileName);
    }
}
