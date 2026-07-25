using FluentValidation;

namespace Photiphy.Application.Features.PhotoManagement.UploadPhoto;

public sealed class UploadPhotoCommandValidator : AbstractValidator<UploadPhotoCommand>
{
    private const long MaxSizeInBytes = 20 * 1024 * 1024;

    private static readonly string[] AllowedContentTypes =
    [
        "image/jpeg",
        "image/png",
        "image/webp",
        "image/gif",
        "image/heic",
    ];

    public UploadPhotoCommandValidator()
    {
        RuleFor(command => command.FileName)
            .NotEmpty()
            .MaximumLength(260);

        RuleFor(command => command.ContentType)
            .NotEmpty()
            .Must(contentType => AllowedContentTypes.Contains(contentType, StringComparer.OrdinalIgnoreCase))
            .WithMessage($"Content type must be one of: {string.Join(", ", AllowedContentTypes)}.");

        RuleFor(command => command.SizeInBytes)
            .GreaterThan(0)
            .LessThanOrEqualTo(MaxSizeInBytes)
            .WithMessage($"File must not exceed {MaxSizeInBytes / (1024 * 1024)} MB.");

        RuleFor(command => command.Content)
            .NotNull();
    }
}
