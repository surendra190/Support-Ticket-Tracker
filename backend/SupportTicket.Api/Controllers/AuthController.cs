
using System.Security.Claims;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using SupportTicket.Api.DTOs;
using SupportTicket.Api.Services.Interfaces;
using Microsoft.AspNetCore.Hosting;
namespace SupportTicket.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase

{
    private readonly IAuthService _authService;
    private readonly IAntiforgery _antiforgery;
    private readonly IWebHostEnvironment _environment;

    public AuthController(
        IAuthService authService,
        IAntiforgery antiforgery,
        IWebHostEnvironment environment)
    {
        _authService = authService;
        _antiforgery = antiforgery;
        _environment = environment;
    }

    // GET: api/auth/csrf
    [HttpGet("csrf")]
    public IActionResult GetCsrfToken()
    {
        var tokens = _antiforgery.GetAndStoreTokens(HttpContext);

        return Ok(new
        {
            csrfToken = tokens.RequestToken
        });
    }

    // POST: api/auth/register
    [HttpPost("register")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(
        [FromBody] RegisterRequestDto request)
    {
        var result = await _authService.RegisterAsync(request);

        if (result == null)
        {
            return Conflict(new
            {
                message = "An account with this email already exists."
            });
        }

        SetAccessTokenCookie(result);

        return Ok(new AuthResponseDto
        {
            FullName = result.FullName,
            Email = result.Email,
            ExpiresAt = result.ExpiresAt
        });
    }

    // POST: api/auth/login
    [HttpPost("login")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequestDto request)
    {
        var result = await _authService.LoginAsync(request);

        if (result == null)
        {
            return Unauthorized(new
            {
                message = "Invalid email or password."
            });
        }

        SetAccessTokenCookie(result);

        return Ok(new AuthResponseDto
        {
            FullName = result.FullName,
            Email = result.Email,
            ExpiresAt = result.ExpiresAt
        });
    }

    // GET: api/auth/me
    [HttpGet("me")]
    [Authorize]
    public IActionResult Me()
    {
        return Ok(new
        {
            Id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value,
            FullName = User.Identity?.Name,
            Email = User.FindFirst(ClaimTypes.Email)?.Value
        });
    }

    // POST: api/auth/logout
    [HttpPost("logout")]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        ClearAccessTokenCookie();

        return Ok(new
        {
            message = "Logged out successfully."
        });
    }

    private void SetAccessTokenCookie(AuthResultDto result)
    {
        Response.Cookies.Append(
            "access_token",
            result.Token,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = !_environment.IsDevelopment() || Request.IsHttps,
                SameSite = SameSiteMode.Lax,
                Expires = result.ExpiresAt,
                Path = "/"
            });
    }

    private void ClearAccessTokenCookie()
    {
        Response.Cookies.Delete(
            "access_token",
            new CookieOptions
            {
                HttpOnly = true,
                Secure = !_environment.IsDevelopment() || Request.IsHttps,
                SameSite = SameSiteMode.Lax,
                Path = "/"
            });
    }
}
