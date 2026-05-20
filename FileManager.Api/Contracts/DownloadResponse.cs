namespace FileManager.Api.Contracts;

public record DownloadResponse(
    byte[] FileContent,
    string ContentType,
    string FileName
);
