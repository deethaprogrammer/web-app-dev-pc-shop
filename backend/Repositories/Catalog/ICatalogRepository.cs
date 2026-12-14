namespace PcShop.Repositories.Catalog;

using Models.Base;
using Models.FormFactor;

public interface ICatalogRepository : IRepository<PcComponent>
{
    Task<List<PcComponent>> GetByTypeAsync(string componentType);
    Task<T?> GetByIdAsync<T>(Guid id) where T : PcComponent;

    Task<List<BoardFormFactor>> GetBoardFormFactorsAsync();
    Task<List<StorageFormFactor>> GetStorageFormFactorsAsync();
}