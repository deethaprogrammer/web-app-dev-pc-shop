namespace PcShop.Services.Catalog;

using Dtos.Base;
using Dtos.Components;

public interface ICatalogService
{
    Task<List<PcComponentDto>> GetAllAsync(string? componentType = null);
    Task<PcComponentDto?> GetByIdAsync(Guid id);
    Task<bool> DeleteAsync(Guid id);
    Task<bool> UpdateStockAsync(Guid id, int stockQuantity);
    Task<bool> SetSellableAsync(Guid id, bool isSellable);
}
