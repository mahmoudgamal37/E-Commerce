using ECommerce.Shared.DTOs.BasketDTOs;


namespace ECommerce.Services.Abstraction
{
     public interface IBasketService
    {
        Task<BasketDTO> GetBasketAsync(string id);
        Task<BasketDTO> CreateOrUpdateBasketAsync(BasketDTO basket);
        Task<bool> DeleteBasketAsync(string id);
    }
}
