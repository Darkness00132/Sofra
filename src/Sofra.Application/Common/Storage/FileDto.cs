namespace Sofra.Application.Common.Storage;

public record FileDto(string FileName, string ContentType, long Length, Stream Content);


