namespace PcShop.Controllers.Catalog;

using Microsoft.AspNetCore.Mvc;
using Dtos.Base;
using Services.Catalog;

[ApiController]
[Route("api/components")]
public class ComponentsController : ControllerBase
{
    private readonly ICatalogService _catalog;

    public ComponentsController(ICatalogService catalog)
    {
        _catalog = catalog;
    }

    [HttpGet]
    public async Task<ActionResult<List<PcComponentDto>>> GetAll([FromQuery] string? type) =>
        Ok(await _catalog.GetAllAsync(type));

    [HttpGet("{id:Guid}")]
    public async Task<ActionResult<PcComponentDto>> GetById(Guid id)
    {
        var component = await _catalog.GetByIdAsync(id);
        return component is null ? NotFound() : Ok(component);
    }

    [HttpPatch("{id:Guid}/stock")]
    public async Task<IActionResult> UpdateStock(Guid id, [FromBody] int stockQuantity) =>
        await _catalog.UpdateStockAsync(id, stockQuantity) ? NoContent() : NotFound();

    [HttpPatch("{id:Guid}/sellable")]
    public async Task<IActionResult> SetSellable(Guid id, [FromBody] bool isSellable) =>
        await _catalog.SetSellableAsync(id, isSellable) ? NoContent() : NotFound();

    [HttpDelete("{id:Guid}")]
    public async Task<IActionResult> Delete(Guid id) =>
        await _catalog.DeleteAsync(id) ? NoContent() : NotFound();
}
