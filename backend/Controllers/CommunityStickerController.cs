namespace PcShop.Controllers;

using Microsoft.AspNetCore.Mvc;
using Services.Stickers;
using Dtos.Components;

[ApiController]
[Route("api/community/stickers")]
public class CommunityStickerController : ControllerBase
{
    private readonly IStickerService _stickers;

    public CommunityStickerController(IStickerService stickers)
    {
        _stickers = stickers;
    }

    [HttpGet]
    public async Task<ActionResult<List<StickerDto>>> GetSellableStickers()
        => Ok(await _stickers.GetSellableAsync());

    //shows all the stickers even ones that are not sellable.
    [HttpGet("all")]
    public async Task<ActionResult<List<StickerDto>>> GetAllStickers()
        => Ok(await _stickers.GetAllAsync());

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<StickerDto>> GetStickerById(Guid id)
    {
        var sticker = await _stickers.GetByIdAsync(id);
        return sticker is null ? NotFound() : Ok(sticker);
    }
}
