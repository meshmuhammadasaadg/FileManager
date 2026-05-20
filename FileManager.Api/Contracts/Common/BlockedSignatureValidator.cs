namespace FileManager.Api.Contracts.Common;

public class BlockedSignatureValidator : AbstractValidator<IFormFile>
{
    public BlockedSignatureValidator()
    {
        RuleFor(x => x)
            .Must((request, context) => NotContainBlockedSignature(request))
                .WithMessage($"Not allowed file content")
                .When(x => x is not null);
    }

    private static bool NotContainBlockedSignature(IFormFile file)
    {
        var binary = new BinaryReader(file.OpenReadStream());
        var bytes = binary.ReadBytes(2);

        var fileSequenceHex = BitConverter.ToString(bytes);

        return !FileSettings.BlockedSignatures.Any(signature =>
            fileSequenceHex.StartsWith(signature, StringComparison.OrdinalIgnoreCase));
    }
}
