using Photiphy.Application.Common.Interfaces;
using Photiphy.Application.Common.Messaging;

namespace Photiphy.Application.Features.PhotoManagement.DownloadPhoto;

public sealed record DownloadPhotoQuery(Guid Id) : IRequest<DownloadedPhoto>;

public sealed record DownloadedPhoto(FileContent Content, string FileName);
