using System.Security.Claims;
using DotNetAuthAPI.DTOs;
using DotNetAuthAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DotNetAuthAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ITokenService _tokenService;

    public AuthController(IUserService userService, ITokenService tokenService)
    {
        _userService = userService;
        _tokenService = tokenService;
    }

    /// <summary>Yeni kullanıcı kaydı</summary>
    [HttpPost("register")]
    public IActionResult Register([FromBody] RegisterRequest request)
    {
        if (_userService.EmailExists(request.Email))
            return Conflict(new { message = "Bu e-posta adresi zaten kullanılıyor." });

        if (_userService.UsernameExists(request.Username))
            return Conflict(new { message = "Bu kullanıcı adı zaten alınmış." });

        var hash = BCrypt.Net.BCrypt.HashPassword(request.Password);
        var user = _userService.Create(request.Username, request.Email, hash);

        var token = _tokenService.GenerateToken(user);

        return CreatedAtAction(nameof(GetProfile), new { }, new AuthResponse
        {
            Token = token,
            Username = user.Username,
            Email = user.Email,
            Role = user.Role,
            ExpiresAt = _tokenService.GetExpiration()
        });
    }

    /// <summary>Giriş yap – JWT döner</summary>
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        var user = _userService.FindByEmail(request.Email);

        if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            return Unauthorized(new { message = "E-posta veya şifre hatalı." });

        var token = _tokenService.GenerateToken(user);

        return Ok(new AuthResponse
        {
            Token = token,
            Username = user.Username,
            Email = user.Email,
            Role = user.Role,
            ExpiresAt = _tokenService.GetExpiration()
        });
    }

    /// <summary>Oturum açmış kullanıcının profili [Authorize]</summary>
    [Authorize]
    [HttpGet("profile")]
    public IActionResult GetProfile()
    {
        var email = User.FindFirstValue(ClaimTypes.Email)!;
        var user = _userService.FindByEmail(email);

        if (user is null) return NotFound();

        return Ok(new UserProfileResponse
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            Role = user.Role,
            CreatedAt = user.CreatedAt
        });
    }

    /// <summary>Sadece Admin rolü erişebilir</summary>
    [Authorize(Roles = "Admin")]
    [HttpGet("admin/users")]
    public IActionResult GetAllUsers()
    {
        var users = _userService.GetAll().Select(u => new UserProfileResponse
        {
            Id = u.Id,
            Username = u.Username,
            Email = u.Email,
            Role = u.Role,
            CreatedAt = u.CreatedAt
        });
        return Ok(users);
    }
}
