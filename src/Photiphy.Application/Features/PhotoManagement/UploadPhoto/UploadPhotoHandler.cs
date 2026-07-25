using Photiphy.Application.Common.Interfaces;
using Photiphy.Application.Common.Messaging;
using Photiphy.Domain.Entities;

namespace Photiphy.Application.Features.PhotoManagement.UploadPhoto;

internal sealed class UploadPhotoHandler(
    IApplicationDbContext context,
    IFileStorage fileStorage,
    IUserContext userContext) : IRequestHandler<UploadPhotoCommand, Guid>
{
    public async Task<Guid> Handle(UploadPhotoCommand request, CancellationToken cancellationToken)
    {
        var userId = userContext.GetRequiredUserId();

        var photo = new Photo
        {
            FileName = request.FileName,
            ContentType = request.ContentType,
            SizeInBytes = request.SizeInBytes,
            UploadedByUserId = userId,
            // Partition by owner and use the generated id so the key is
            // collision-free and never derived from untrusted input.
            StorageKey = string.Empty,
        };

        photo.StorageKey = $"{userId}/{photo.Id}{GetExtension(request.FileName)}";

        await fileStorage.UploadAsync(
            photo.StorageKey, request.Content, request.ContentType, cancellationToken);

        context.Photos.Add(photo);
        await context.SaveChangesAsync(cancellationToken);

        return photo.Id;
    }

    private static string GetExtension(string fileName)
    {
        var extension = Path.GetExtension(fileName);
        return extension.Length is > 0 and <= 10 ? extension.ToLowerInvariant() : string.Empty;
    }
}
