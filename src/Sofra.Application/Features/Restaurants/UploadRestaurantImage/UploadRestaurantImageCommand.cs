using MediatR;
using Sofra.Application.Common.Results;
using Sofra.Application.Common.Storage;
using Sofra.Application.Features.Restaurants.Dtos;

namespace Sofra.Application.Features.Restaurants.UploadRestaurantImage;

public record UploadRestaurantImageCommand(FileDto Image) : IRequest<Result<MyRestaurantResponse>>;


