namespace Sofra.Application.Common.Validation;

public static class ImageUploadRules
{
    public static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];

    public static readonly string[] AllowedContentTypes = ["image/jpeg", "image/png", "image/webp"];

    public const long MaxSizeBytes = 5 * 1024 * 1024;

    public static bool IsExtensionAllowed(string fileName)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();

        return AllowedExtensions.Contains(extension);
    }
}


