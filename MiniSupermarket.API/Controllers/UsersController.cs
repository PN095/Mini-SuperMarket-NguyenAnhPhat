using System.Security.Cryptography;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class UsersController : ControllerBase
{
    private const int Iterations = 120000;
    private readonly SupermarketDbContext _context;

    public UsersController(SupermarketDbContext context) => _context = context;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _context.Users.AsNoTracking()
        .OrderBy(user => user.Username)
        .Select(user => new UserResponse(user.UserId, user.Username, user.FullName, user.Role, user.IsActive))
        .ToListAsync());

    [HttpPost]
    public async Task<IActionResult> Create(CreateUserRequest request)
    {
        if (!ModelState.IsValid || string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password)
            || !IsValidRole(request.Role))
        {
            return BadRequest(new { message = "Vui lòng nhập tài khoản, mật khẩu và vai trò Admin/Cashier/Warehouse hợp lệ." });
        }
        var username = request.Username.Trim();
        if (await _context.Users.AnyAsync(user => user.Username == username))
        {
            return Conflict(new { message = "Tên đăng nhập đã tồn tại." });
        }

        var user = new SupermarketUser
        {
            Username = username,
            FullName = request.FullName.Trim(),
            Role = request.Role,
            PasswordHash = HashPassword(request.Password)
        };
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetAll), new { id = user.UserId },
            new UserResponse(user.UserId, user.Username, user.FullName, user.Role, user.IsActive));
    }

    [HttpPut("{id:int}/password")]
    public async Task<IActionResult> ResetPassword(int id, ResetPasswordRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new { message = "Mật khẩu mới không được để trống." });
        }
        var user = await _context.Users.FindAsync(id);
        if (user is null)
        {
            return NotFound();
        }
        user.PasswordHash = HashPassword(request.Password);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpPut("{id:int}/active")]
    public async Task<IActionResult> SetActive(int id, SetUserActiveRequest request)
    {
        var user = await _context.Users.FindAsync(id);
        if (user is null)
        {
            return NotFound();
        }
        if (user.Username == User.Identity?.Name && !request.IsActive)
        {
            return BadRequest(new { message = "Không thể tự khóa tài khoản đang đăng nhập." });
        }
        user.IsActive = request.IsActive;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    internal static string HashPassword(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, 32);
        return $"PBKDF2-SHA256${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }

    private static bool IsValidRole(string role) => role is "Admin" or "Cashier" or "Warehouse";
}

public sealed record UserResponse(int UserId, string Username, string FullName, string Role, bool IsActive);
public sealed class CreateUserRequest
{
    public string Username { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Role { get; set; } = "Cashier";
}
public sealed class ResetPasswordRequest { public string Password { get; set; } = string.Empty; }
public sealed class SetUserActiveRequest { public bool IsActive { get; set; } }
