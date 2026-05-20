namespace FileManager.Api.Settings;

public static class FileSettings
{
    public const int MaxFileSizeInMB = 30;
    public const int MaxFileSizeInBytes = MaxFileSizeInMB * 1024 * 1024;
    public static readonly string[] BlockedSignatures = ["3C-3F", "63-6F"];
    public static readonly string[] AllowedImagesExtensions = [".jpg", ".png", ".jpeg"];
}
