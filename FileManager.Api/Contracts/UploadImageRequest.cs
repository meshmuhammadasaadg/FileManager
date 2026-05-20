using FileManager.Api.Contracts.Common;

namespace FileManager.Api.Contracts;

public record UploadImageRequest(
    IFormFile Image
);

public class UploadImageRequestValidator : AbstractValidator<UploadImageRequest>
{
    public UploadImageRequestValidator()
    {
        RuleFor(x => x.Image)
            .SetValidator(new FileSizeValidator())
            .SetValidator(new BlockedSignatureValidator());

        RuleFor(x => x.Image)
            .Must((request, context) =>
            {
                var extension = Path.GetExtension(request.Image.FileName.ToLower());
                return FileSettings.AllowedImagesExtensions.Contains(extension);
            })
            .WithMessage("File extension is not allowed, Allowed extension is (.jpg,.jpeg,.png)")
            .When(x => x.Image is not null);
    }
}
