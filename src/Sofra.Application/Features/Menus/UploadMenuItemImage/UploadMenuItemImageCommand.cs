using MediatR;
using Sofra.Application.Common.Results;
using Sofra.Application.Common.Storage;
using Sofra.Application.Features.Menus.Dtos;

namespace Sofra.Application.Features.Menus.UploadMenuItemImage;

public record UploadMenuItemImageCommand(Guid FoodItemId, FileDto Image) : IRequest<Result<MenuItemResponse>>;


