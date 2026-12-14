namespace PcShop.Services.Catalog;

using Dtos.Base;
using Models.Base;
using Repositories.Catalog;

public class CatalogService : ICatalogService
{
    private readonly ICatalogRepository _catalog;

    public CatalogService(ICatalogRepository catalog)
    {
        _catalog = catalog;
    }

    public async Task<List<PcComponentDto>> GetAllAsync(string? componentType = null)
    {
        var components = string.IsNullOrWhiteSpace(componentType)
            ? await _catalog.GetAllAsync()
            : await _catalog.GetByTypeAsync(componentType);

        return components.Select(ToDto).ToList();
    }

    public async Task<PcComponentDto?> GetByIdAsync(Guid id)
    {
        var component = await _catalog.GetByIdAsync(id);
        return component is null ? null : ToDto(component);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var component = await _catalog.GetByIdAsync(id);
        if (component is null) return false;

        _catalog.Delete(component);
        await _catalog.SaveChangesAsync();

        return true;
    }

    public async Task<bool> UpdateStockAsync(Guid id, int stockQuantity)
    {
        var component = await _catalog.GetByIdAsync(id);
        if (component is null) return false;

        component.StockQuantity = stockQuantity;
        await _catalog.SaveChangesAsync();

        return true;
    }

    public async Task<bool> SetSellableAsync(Guid id, bool isSellable)
    {
        var component = await _catalog.GetByIdAsync(id);
        if (component is null) return false;

        component.IsSellable = isSellable;
        await _catalog.SaveChangesAsync();

        return true;
    }

    private static PcComponentDto ToDto(PcComponent component) => new()
    {
        ComponentId = component.Id,
        ComponentType = component.ComponentType,
        Brand = component.Brand,
        Model = component.Model,
        CurrentPrice = component.CurrentPrice,
        IsSellable = component.IsSellable,
        StockQuantity = component.StockQuantity,
        ImageUrl = component.ImageUrl,
        Description = component.Description,
        ReleaseYear = component.ReleaseYear,
    };
}
