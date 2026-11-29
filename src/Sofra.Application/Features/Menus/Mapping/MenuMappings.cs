using Mapster;
using Sofra.Application.Features.Menus.Dtos;
using Sofra.Domain.Entities;
using Sofra.Domain.Enums;

namespace Sofra.Application.Features.Menus.Mapping;

public class MenuMappings : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config
            .NewConfig<FoodType, MenuTypeResponse>()
            .Map(d => d.Items, s => s.FoodItems.OrderBy(i => i.Name));

        config
            .NewConfig<FoodItem, MenuItemResponse>()
            .Map(d => d.Availability, s => s.Availability.ToString())
            .Map(d => d.IsAvailable, s => s.Availability == FoodAvailability.Available);
    }
}


