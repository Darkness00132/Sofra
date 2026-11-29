using Mapster;
using Sofra.Application.Features.Carts.Dtos;
using Sofra.Domain.Entities;
using Sofra.Domain.Enums;

namespace Sofra.Application.Features.Carts.Mapping;

public class CartMapping : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config
            .NewConfig<FoodItem, FoodItemForCartResponse>()
            .Map(d => d.RestaurantId, s => s.FoodType.RestaurantId)
            .Map(
                d => d.RestaurantAcceptingOrders,
                s => s.FoodType.Restaurant.IsAcceptingOrders
                     && s.FoodType.Restaurant.Status == RestaurantStatus.Approved);

        config
            .NewConfig<CartItem, CartItemResponse>()
            .Map(d => d.FoodItemName, s => s.FoodItem.Name)
            .Map(d => d.UnitPrice, s => s.FoodItem.Price)
            .Map(d => d.LineTotal, s => s.Quantity * s.FoodItem.Price);

        config
            .NewConfig<Cart, CartResponse>()
            .Map(d => d.RestaurantName, s => s.Restaurant != null ? s.Restaurant.Name : null)
            .Map(d => d.Items, s => s.CartItems)
            .Map(d => d.Subtotal, s => s.CartItems.Sum(i => i.Quantity * i.FoodItem.Price));
    }
}


