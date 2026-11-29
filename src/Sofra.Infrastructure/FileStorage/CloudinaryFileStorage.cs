using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.Extensions.Options;
using Sofra.Application.Common.Interfaces;
using Sofra.Application.Common.Storage;

namespace Sofra.Infrastructure.FileStorage;

public class CloudinaryFileStorage(Cloudinary cloudinary, IOptions<CloudinarySettings> options) : IFileStorage
{
    public async Task<StoredFile> UploadAsync(
        FileDto file,
        CancellationToken cancellationToken = default)
    {
        var uploadParams = new ImageUploadParams
        {
            File = new FileDescription(file.FileName, file.Content),
            Folder = options.Value.Folder,
            UseFilename = false,
            UniqueFilename = true,
        };

        var result = await cloudinary.UploadAsync(uploadParams, cancellationToken);

        if (result.Error is not null)
            throw new InvalidOperationException(
                $"Cloudinary upload failed: {result.Error.Message}");

        return new StoredFile(result.SecureUrl.ToString(), result.PublicId);
    }

    public async Task DeleteAsync(
        string storageId,
        CancellationToken cancellationToken = default)
   => await cloudinary.DestroyAsync(new DeletionParams(storageId));
}


