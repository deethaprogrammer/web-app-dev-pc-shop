using Microsoft.AspNetCore.Identity;
using PcShop.Dtos.Identity;
using PcShop.Models.Identity;
using PcShop.Repositories;

namespace PcShop.Services.Users;

public class UserService : IUserService
{
    private readonly IRepository<User> _users;
    private PasswordHasher<User> _hasher = new();

    public UserService(IRepository<User> users)
    {
        _users = users;
    }

    public async Task<List<UserDto>> GetAllAsync()
    {
        var users = await _users.GetAllAsync();
        return users.Select(ToDto).ToList();
    }

    public async Task<UserDto?> GetByIdAsync(Guid id)
    {
        var user = await _users.GetByIdAsync(id);
        return user is null ? null : ToDto(user);
    }

    public async Task<UserDto> CreateAsync(CreateUserDto dto)
    {
        var user = new User
        {
            Name = dto.Name,
            Username = dto.Username,
            EmailAddress = dto.EmailAddress,
            RoleLevel = 1
        };
        user.PasswordHash = _hasher.HashPassword(user, dto.Password);
        user.CreatedAt = DateTime.UtcNow;

        _users.Add(user);
        await _users.SaveChangesAsync();
        return ToDto(user);
    }

    public async Task<UserDto?> UpdateAsync(Guid id, UpdateUserDto dto)
    {
        var user = await _users.GetByIdAsync(id);
        if (user is null) return null;

        user.Name = dto.Name;
        user.Username = dto.Username;
        user.EmailAddress = dto.EmailAddress;
        user.RoleLevel = dto.RoleLevel;

        await _users.SaveChangesAsync();
        return ToDto(user);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var user = await _users.GetByIdAsync(id);
        if (user is null) return false;

        _users.Delete(user);
        await _users.SaveChangesAsync();

        return true;
    }

    private static UserDto ToDto(User user) => new()
    {
        UserId = user.Id,
        Name = user.Name,
        Username = user.Username,
        EmailAddress = user.EmailAddress,
        RoleLevel = user.RoleLevel,
        CreatedAt = user.CreatedAt,
    };
}
