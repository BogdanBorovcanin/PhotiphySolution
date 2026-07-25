using Photiphy.Application.Common.Messaging;

namespace Photiphy.Application.Features.PhotoManagement.UploadPhoto;

/// <summary>
/// Carries the incoming file as a stream so the bytes are never buffered into
/// memory by the pipeline; the handler streams them straight to object storage.
/// </summary>
public sealed record UploadPhotoCommand(
    Stream Content,
    string FileName,
    string ContentType,
    long SizeInBytes) : IRequest<Guid>;
