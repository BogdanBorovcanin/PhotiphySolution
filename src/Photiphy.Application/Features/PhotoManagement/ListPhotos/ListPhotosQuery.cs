using Photiphy.Application.Common.Messaging;

namespace Photiphy.Application.Features.PhotoManagement.ListPhotos;

/// <summary>Lists the photos owned by the caller.</summary>
public sealed record ListPhotosQuery : IRequest<IReadOnlyList<PhotoDto>>;

public sealed record PhotoDto(
    Guid Id,
    string FileName,
    string ContentType,
    long SizeInBytes,
    DateTime UploadedAtUtc);
