namespace PcShop.Repositories.Catalog;

using Data;
using Models.Base;
using Models.FormFactor;

public class CatalogRepository : Repository<PcComponent>, ICatalogRepository
{
    private readonly AppDbContext _context;
    public CatalogRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<List<PcComponent>> GetByTypeAsync(string componentType)
        => await _context.PcComponents
            .Where(c => c.ComponentType == componentType)
            .ToListAsync();

    public async Task<T?> GetByIdAsync<T>(Guid id) where T : PcComponent
        => await _context.Set<T>().FirstOrDefaultAsync(c => c.Id == id);

    public async Task<List<BoardFormFactor>> GetBoardFormFactorsAsync()
        => await _context.BoardFormFactors.ToListAsync();

    public async Task<List<StorageFormFactor>> GetStorageFormFactorsAsync()
        => await _context.StorageFormFactors.ToListAsync();
}
