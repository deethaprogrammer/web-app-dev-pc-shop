using System.Net.Http.Headers;
using Microsoft.AspNetCore.Mvc;
using PcShop.Dtos.Identity;
using PcShop.Services.Users;

namespace PcShop.Controllers;

[ApiController]
[Route("api/users")]
public class UserController : ControllerBase
{
    private readonly IUserService _user;

    public UserController(IUserService user) => _user = user;

    [HttpGet]
    public async Task<ActionResult<List<UserDto>>> GetAll() =>
        Ok(await _user.GetAllAsync());

    [HttpGet("{id:Guid}")]
    public async Task<ActionResult<UserDto>> GetById(Guid id)
    {
        var user = await _user.GetByIdAsync(id);
        return user is null ? NotFound() : Ok(user);
    }

    [HttpPost]
    public async Task<ActionResult> Create(CreateUserDto dto)
    {
        var created = await _user.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.UserId }, created);
    }

    [HttpPut("{id:Guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateUserDto dto) =>
        await _user.UpdateAsync(id, dto) is null ? NotFound() : NoContent();

    [HttpDelete("{id:Guid}")]
    public async Task<IActionResult> Delete(Guid id) =>
        await _user.DeleteAsync(id) ? NoContent() : NotFound();
}
