using Sofra.Application.Common.Storage;

namespace Sofra.Application.Common.Interfaces;

public interface IFileStorage
{
    Task<StoredFile> UploadAsync(FileDto file, CancellationToken cancellationToken = default);

    Task DeleteAsync(string storageId, CancellationToken cancellationToken = default);
}


