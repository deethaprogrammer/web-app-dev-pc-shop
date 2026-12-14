
namespace PcShop.Services.Stickers;

using Dtos.Components;

public interface IStickerService
{
    Task<List<StickerDto>> GetAllAsync();
    Task<List<StickerDto>> GetSellableAsync();
    Task<StickerDto?> GetByIdAsync(Guid id);
    Task<StickerDto> CreateAsync(CreateStickerDto dto);
    Task<StickerDto?> UpdateAsync(Guid id, UpdateStickerDto dto);
    Task<bool> DeleteAsync(Guid id);
}
