namespace PcShop.Repositories.Stickers;

using Models.Components;

public interface IStickerRepository : IRepository<Sticker>
{
    Task<List<Sticker>> GetSellableAsync();
    Task<List<Sticker>> GetByDimensionsAsync(int maxWidthMm, int maxHeightMm);
}
