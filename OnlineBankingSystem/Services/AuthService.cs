
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OnlineBankingSystem.Data;
using OnlineBankingSystem.DTOs.Authentication;
using OnlineBankingSystem.Exceptions;
using OnlineBankingSystem.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace OnlineBankingSystem.Services
{
    public class AuthService
    {
        private readonly BankingDbContext _context;
        private readonly IPasswordHasher<ApplicationUser> _passwordHasher;
        private readonly JwtSettings _jwtSettings;

        private const int MaxFailedAttempts = 3;
        private const int LockoutMinutes = 15;

        public AuthService(
            BankingDbContext context,
            IPasswordHasher<ApplicationUser> passwordHasher,
            IConfiguration configuration)
        {
            _context = context;
            _passwordHasher = passwordHasher;

            _jwtSettings = configuration
                .GetSection("JwtSettings")
                .Get<JwtSettings>()
                ?? throw new InvalidOperationException(
                    "JwtSettings configuration is missing.");
        }

        // ==========================================
        // REGISTER USER
        // ==========================================
        public async Task<AuthResponseDto> Register(RegisterDto dto)
        {
            var existingUser = await _context.ApplicationUsers
                .FirstOrDefaultAsync(u => u.UserName == dto.UserName);

            if (existingUser != null)
            {
                throw new BadRequestException(
                    "Username already exists.");
            }

            var user = new ApplicationUser
            {
                UserName = dto.UserName,
                Role = "Customer",
                IsActive = true,
                FailedLoginAttempts = 0,
                CreatedAt = DateTime.UtcNow
            };

            // Store a password hash, never the plain-text password.
            user.PasswordHash = _passwordHasher.HashPassword(
                user, dto.Password);

            _context.ApplicationUsers.Add(user);
            await _context.SaveChangesAsync();

            return GenerateToken(user);
        }

        // ==========================================
        // LOGIN USER
        // ==========================================
        public async Task<AuthResponseDto> Login(LoginDto dto)
        {
            var user = await _context.ApplicationUsers
                .FirstOrDefaultAsync(u => u.UserName == dto.UserName);

            if (user == null)
            {
                throw new BadRequestException(
                    "Invalid username or password.");
            }

            // Reject inactive users.
            if (!user.IsActive)
            {
                throw new BadRequestException(
                    "This account is inactive.");
            }

            // Reject users whose lockout has not expired.
            if (user.LockoutEnd.HasValue &&
                user.LockoutEnd.Value > DateTime.UtcNow)
            {
                var remainingMinutes = (int)Math.Ceiling(
                    (user.LockoutEnd.Value - DateTime.UtcNow)
                    .TotalMinutes);

                throw new BadRequestException(
                    $"Account is locked. Try again in {remainingMinutes} minute(s).");
            }

            // Clear an expired lockout before checking the password.
            if (user.LockoutEnd.HasValue &&
                user.LockoutEnd.Value <= DateTime.UtcNow)
            {
                user.LockoutEnd = null;
                user.FailedLoginAttempts = 0;
            }

            // Verify the submitted password against its stored hash.
            var passwordResult = _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                dto.Password);

            // ==========================================
            // FAILED LOGIN
            // ==========================================
            if (passwordResult == PasswordVerificationResult.Failed)
            {
                user.FailedLoginAttempts++;

                if (user.FailedLoginAttempts >= MaxFailedAttempts)
                {
                    user.LockoutEnd = DateTime.UtcNow
                        .AddMinutes(LockoutMinutes);

                    user.FailedLoginAttempts = 0;

                    await _context.SaveChangesAsync();

                    throw new BadRequestException(
                        "Too many failed login attempts. Account locked for 15 minutes.");
                }

                var remainingAttempts =
                    MaxFailedAttempts - user.FailedLoginAttempts;

                await _context.SaveChangesAsync();

                throw new BadRequestException(
                    $"Invalid username or password. {remainingAttempts} attempt(s) remaining.");
            }

            // ==========================================
            // SUCCESSFUL LOGIN
            // ==========================================

            // Upgrade the password hash if the hasher requests it.
            if (passwordResult ==
                PasswordVerificationResult.SuccessRehashNeeded)
            {
                user.PasswordHash = _passwordHasher.HashPassword(
                    user,
                    dto.Password);
            }

            // Reset failed attempts and clear lockout.
            user.FailedLoginAttempts = 0;
            user.LockoutEnd = null;

            await _context.SaveChangesAsync();

            return GenerateToken(user);
        }

        // ==========================================
        // GENERATE JWT TOKEN
        // ==========================================
        private AuthResponseDto GenerateToken(ApplicationUser user)
        {
            var expiresAt = DateTime.UtcNow.AddMinutes(
                _jwtSettings.ExpirationMinutes);

            // JWT claims identify the logged-in user and their role.
            var claims = new List<Claim>
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    user.Id.ToString()),

                new Claim(
                    ClaimTypes.Name,
                    user.UserName),

                new Claim(
                    ClaimTypes.Role,
                    user.Role)
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: expiresAt,
                signingCredentials: credentials);

            var tokenString =
                new JwtSecurityTokenHandler().WriteToken(token);

            return new AuthResponseDto
            {
                Token = tokenString,
                UserName = user.UserName,
                Role = user.Role,
                ExpiresAt = expiresAt
            };
        }
    }
}
