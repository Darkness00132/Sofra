using Sofra.Application.Common.Storage;

namespace Sofra.Api.Helper;

public static class FormFileExtensions
{
    public static FileDto ToFileDto(this IFormFile file) =>
        new(file.FileName, file.ContentType, file.Length, file.OpenReadStream());
}


