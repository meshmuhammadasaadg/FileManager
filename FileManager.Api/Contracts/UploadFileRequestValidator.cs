namespace FileManager.Api.Contracts;

public class UploadFileRequestValidator : AbstractValidator<UploadFileRequest>
{
    public UploadFileRequestValidator()
    {
        RuleFor(x => x.File)
           .Must((request, context) => request.File.Length <= FileSettings.MaxFileSizeInBytes)
           .WithMessage($"Max file size is {FileSettings.MaxFileSizeInMB} MB.")
           .When(x => x.File is not null);

        RuleFor(x => x.File)
                .Must((request, context) => NotContainBlockedSignature(request.File))
                .WithMessage($"Not allowed file content")
                .When(x => x.File is not null);
    }

    private static bool NotContainBlockedSignature(IFormFile file)
    {
        var binary = new BinaryReader(file.OpenReadStream());
        var bytes = binary.ReadBytes(2);

        var fileSequenceHex = BitConverter.ToString(bytes);

        //foreach (var signature in FileSettings.BlockedSignatures)
        //    if (signature.Equals(fileSequenceHex, StringComparison.OrdinalIgnoreCase))
        //        return false;

        //return true;

        return !FileSettings.BlockedSignatures.Any(signature =>
            fileSequenceHex.StartsWith(signature, StringComparison.OrdinalIgnoreCase));
    }
}
