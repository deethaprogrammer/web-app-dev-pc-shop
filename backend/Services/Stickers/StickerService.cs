
namespace PcShop.Services.Stickers;

using Dtos.Components;
using Models.Components;
using Repositories.Stickers;

public class StickerService : IStickerService
{
    private readonly IStickerRepository _stickers;

    public StickerService(IStickerRepository stickers)
    {
        _stickers = stickers;
    }

    public async Task<List<StickerDto>> GetAllAsync()
    {
        var builds = await _stickers.GetAllAsync();
        return builds.Select(ToDto).ToList();
    }

    public async Task<List<StickerDto>> GetSellableAsync()
    {
        var stickers = await _stickers.GetSellableAsync();
        return stickers.Select(ToDto).ToList();
    }

    public async Task<StickerDto?> GetByIdAsync(Guid id)
    {
        var sticker = await _stickers.GetByIdAsync(id);
        return sticker is null ? null : ToDto(sticker);
    }

    public async Task<StickerDto> CreateAsync(CreateStickerDto dto)
    {
        var sticker = new Sticker
        {
            Brand = dto.Brand,
            Model = dto.Model,
            CurrentPrice = dto.CurrentPrice,
            IsSellable = dto.IsSellable,
            StockQuantity = dto.StockQuantity,
            ImageUrl = dto.ImageUrl,
            Description = dto.Description ?? "",
            ReleaseYear = dto.ReleaseYear,
            WidthMm = dto.WidthMm,
            HeightMm = dto.HeightMm
        };

        _stickers.Add(sticker);
        await _stickers.SaveChangesAsync();

        return ToDto(sticker);
    }

    public async Task<StickerDto?> UpdateAsync(Guid id, UpdateStickerDto dto)
    {
        var sticker = await _stickers.GetByIdAsync(id);
        if (sticker is null) return null;

        sticker.Brand = dto.Brand;
        sticker.Model = dto.Model;
        sticker.CurrentPrice = dto.CurrentPrice;
        sticker.IsSellable = dto.IsSellable;
        sticker.StockQuantity = dto.StockQuantity;
        sticker.ImageUrl = dto.ImageUrl;
        sticker.Description = dto.Description ?? "";
        sticker.ReleaseYear = dto.ReleaseYear;
        sticker.WidthMm = dto.WidthMm;
        sticker.HeightMm = dto.HeightMm;

        await _stickers.SaveChangesAsync();
        return ToDto(sticker);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var sticker = await _stickers.GetByIdAsync(id);
        if (sticker is null) return false;

        _stickers.Delete(sticker);
        await _stickers.SaveChangesAsync();

        return true;
    }

    private static StickerDto ToDto(Sticker sticker) => new()
    {
        ComponentId = sticker.Id,
        ComponentType = sticker.ComponentType,
        Brand = sticker.Brand,
        Model = sticker.Model,
        CurrentPrice = sticker.CurrentPrice,
        IsSellable = sticker.IsSellable,
        StockQuantity = sticker.StockQuantity,
        ImageUrl = sticker.ImageUrl,
        Description = sticker.Description,
        ReleaseYear = sticker.ReleaseYear,
        WidthMm = sticker.WidthMm,
        HeightMm = sticker.HeightMm
    };
}
