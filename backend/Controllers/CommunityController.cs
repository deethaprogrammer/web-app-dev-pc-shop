using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PcShop.Controllers;

using Microsoft.AspNetCore.Mvc;
using Services.Builds;
using Dtos.Builds;

[ApiController]
[Route("api/[controller]")]
public class CommunityController : ControllerBase
{
    private readonly IBuildService _builds;

    public CommunityController(IBuildService builds)
    {
        _builds = builds;
    }

    [HttpGet("pc-builds")]
    public async Task<ActionResult<List<BuildDto>>> GetAllPcBuilds()
        => Ok(await _builds.GetAllByRoleAsync(1));
}
