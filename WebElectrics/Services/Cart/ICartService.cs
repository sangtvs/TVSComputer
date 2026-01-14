using WebElectrics.Models.Cart;

namespace WebElectrics.Services.Cart;

public interface ICartService
{
    Task<CartPageViewModel> GetCartAsync();
    Task<int> GetCartItemsCountAsync();
    Task AddToCartAsync(Guid productId, int quantity);
    Task UpdateQuantityAsync(Guid cartItemId, int quantity);
    Task RemoveItemAsync(Guid cartItemId);
    Task ClearCartAsync();
    Task<CartCouponResult> ApplyCouponAsync(string? couponCode);
}

