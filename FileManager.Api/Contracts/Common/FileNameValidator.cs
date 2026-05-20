using FileManager.Api.Abstractions;

namespace FileManager.Api.Contracts.Common;

public class FileNameValidator : AbstractValidator<IFormFile>
{
    public FileNameValidator()
    {
        RuleFor(x => x.FileName)
            .Matches(RegexPattern.FileName)
            .WithMessage("Invalid file name")
            .When(x => x is not null);
    }
}
