namespace FileManager.Api.Contracts;

public record StreamResponse(
    Stream Stream,
    string ContentType,
    string FileName,
    bool Inline = true
);
