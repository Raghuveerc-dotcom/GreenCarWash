using GreenCarWash.Models.DTOs.Request;
using GreenCarWash.Models.DTOs.Response;
using GreenCarWash.Exceptions;
using GreenCarWash.Services.Interfaces;
using GreenCarWash.Models.Entities;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace GreenCarWash.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IJwtTokenGenerator _jwtGenerator;
    private readonly IEmailService _emailService;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IJwtTokenGenerator jwtGenerator,
        IEmailService emailService)
    {
        _userManager   = userManager;
        _signInManager = signInManager;
        _jwtGenerator  = jwtGenerator;
        _emailService  = emailService;
    }

    // ─── Register ────────────────────────────────────────────────────────
    public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto)
    {
        if (await _userManager.FindByEmailAsync(dto.Email) != null)
            throw new DuplicateException(
                $"An account with email '{dto.Email}' already exists.");

        var user = new ApplicationUser
        {
            FirstName   = dto.FirstName,
            LastName    = dto.LastName,
            Email       = dto.Email,
            UserName    = dto.Email,
            PhoneNumber = dto.PhoneNumber
        };

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
            throw new ValidationException(
                string.Join(", ", result.Errors.Select(e => e.Description)));

        await _userManager.AddToRoleAsync(user, "Customer");
        _ = Task.Run(async () =>
        {
            try { await _emailService.SendWelcomeAsync(user); }
            catch {  }
        });

        return BuildTokenResponse(user, await _userManager.GetRolesAsync(user));
    }

    // ─── Washer Register ─────────────────────────────────────────────────
    public async Task<AuthResponseDto> RegisterWasherAsync(WasherRegisterDto dto)
    {
        if (await _userManager.FindByEmailAsync(dto.Email) != null)
            throw new DuplicateException(
                $"An account with email '{dto.Email}' already exists.");

        var user = new ApplicationUser
        {
            FirstName   = dto.FirstName,
            LastName    = dto.LastName,
            Email       = dto.Email,
            UserName    = dto.Email,
            PhoneNumber = dto.PhoneNumber
        };

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
            throw new ValidationException(
                string.Join(", ", result.Errors.Select(e => e.Description)));

        await _userManager.AddToRoleAsync(user, "Washer");
        _ = Task.Run(async () =>
        {
            try { await _emailService.SendWelcomeAsync(user); }
            catch { }
        });

        return BuildTokenResponse(user, await _userManager.GetRolesAsync(user));
    }

    // ─── Customer Login ──────────────────────────────────────────────────
    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email)
            ?? throw new NotFoundException("No account found with that email.");

        if (!user.IsActive)
            throw new UnauthorizedException("This account has been deactivated.");

        var result = await _signInManager.CheckPasswordSignInAsync(
            user, dto.Password, lockoutOnFailure: true);

        if (result.IsLockedOut)
            throw new UnauthorizedException(
                "Account locked after too many failed attempts. Try again in 15 minutes.");

        if (!result.Succeeded)
            throw new UnauthorizedException("Invalid email or password.");

        return BuildTokenResponse(user, await _userManager.GetRolesAsync(user));
    }

    // ─── Washer Login ────────────────────────────────────────────────────
    public async Task<AuthResponseDto> WasherLoginAsync(LoginRequestDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email)
            ?? throw new NotFoundException("Washer not found.");

        var roles = await _userManager.GetRolesAsync(user);
        if (!roles.Contains("Washer"))
            throw new UnauthorizedException("This account is not a Washer account.");

        if (!user.IsActive)
            throw new UnauthorizedException("This washer account has been deactivated.");

        var result = await _signInManager.CheckPasswordSignInAsync(
            user, dto.Password, lockoutOnFailure: true);

        if (!result.Succeeded)
            throw new UnauthorizedException("Invalid email or password.");

        return BuildTokenResponse(user, roles);
    }

    // ─── Admin Login ─────────────────────────────────────────────────────
    public async Task<AuthResponseDto> AdminLoginAsync(LoginRequestDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email)
            ?? throw new NotFoundException("Admin not found.");

        var roles = await _userManager.GetRolesAsync(user);
        if (!roles.Contains("Admin"))
            throw new UnauthorizedException("This account is not an Admin account.");

        var result = await _signInManager.CheckPasswordSignInAsync(
            user, dto.Password, lockoutOnFailure: false);

        if (!result.Succeeded)
            throw new UnauthorizedException("Invalid email or password.");

        return BuildTokenResponse(user, roles);
    }


    public async Task ForgotPasswordAsync(string email)
    {
        var user = await _userManager.FindByEmailAsync(email)
            ?? throw new NotFoundException("No account found with that email.");

        var token      = await _userManager.GeneratePasswordResetTokenAsync(user);
        var encoded    = Uri.EscapeDataString(token);
        var resetLink  = $"https://greencarwash.com/reset-password?token={encoded}&email={email}";

        _ = Task.Run(() => _emailService.SendPasswordResetAsync(user, resetLink));
    }

    // ─── Refresh Token ───────────────────────────────────────────────────
    public async Task<AuthResponseDto> RefreshTokenAsync(string expiredToken)
    {
        var tokenHandler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
        var jwtToken = tokenHandler.ReadJwtToken(expiredToken);

        var userId = jwtToken.Claims
            .FirstOrDefault(c =>
                c.Type == ClaimTypes.NameIdentifier ||
                c.Type == "nameid" ||
                c.Type == "sub")
            ?.Value ?? throw new UnauthorizedException("Invalid token.");

        var user = await _userManager.FindByIdAsync(userId)
            ?? throw new NotFoundException("User not found.");

        if (!user.IsActive)
            throw new UnauthorizedException("Account is inactive.");

        var roles = await _userManager.GetRolesAsync(user);
        return BuildTokenResponse(user, roles);
    }

    // ─── Change Password ─────────────────────────────────────────────────
    public async Task ChangePasswordAsync(
        string userId, string currentPassword, string newPassword)
    {
        var user = await _userManager.FindByIdAsync(userId)
            ?? throw new NotFoundException("User", userId);

        var result = await _userManager.ChangePasswordAsync(
            user, currentPassword, newPassword);

        if (!result.Succeeded)
            throw new ValidationException(
                string.Join(", ", result.Errors.Select(e => e.Description)));
    }

    // ─── Private helper ──────────────────────────────────────────────────
    private AuthResponseDto BuildTokenResponse(
        ApplicationUser user, IList<string> roles)
    {
        var token = _jwtGenerator.GenerateToken(user, roles);

        return new AuthResponseDto
        {
            Token    = token,
            Role     = roles.FirstOrDefault() ?? "",
            UserId   = user.Id,
            FullName = $"{user.FirstName} {user.LastName}",
            Email    = user.Email!,
            Expires  = DateTime.UtcNow.AddHours(24)
        };
    }
}
