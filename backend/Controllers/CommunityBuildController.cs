namespace PcShop.Controllers;

using Microsoft.AspNetCore.Mvc;
using Services.Builds;
using Dtos.Builds;

[ApiController]
[Route("api/community/pc-builds")]
public class CommunityBuildController : ControllerBase
{
    private readonly IBuildService _builds;

    public CommunityBuildController(IBuildService builds)
    {
        _builds = builds;
    }

    [HttpGet]
    public async Task<ActionResult<List<BuildDto>>> GetAllPcBuilds()
        => Ok(await _builds.GetAllByRoleAsync(1));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<List<BuildDto>>> GetPcBuildById(Guid id)
    {
        var build = await _builds.GetByIdAsync(id);
        return build is null ? NotFound() : Ok(build);
    }
}
