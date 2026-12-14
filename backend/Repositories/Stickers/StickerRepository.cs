using PcShop.Services.Stickers;

namespace PcShop.Repositories.Stickers;

using Data;
using Models.Components;
using Microsoft.EntityFrameworkCore;

public class StickerRepository : Repository<Sticker>, IStickerRepository
{
    private readonly AppDbContext _context;
    public StickerRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<List<Sticker>> GetSellableAsync()
        => await _context.Stickers
            .Where(s => s.IsSellable)
            .ToListAsync();

    public async Task<List<Sticker>> GetByDimensionsAsync(int maxWidthMm, int maxHeightMm)
        => await _context.Stickers
            .Where(s => s.IsSellable
                        && s.WidthMm <= maxWidthMm
                        && s.HeightMm <= maxHeightMm)
            .ToListAsync();
}
