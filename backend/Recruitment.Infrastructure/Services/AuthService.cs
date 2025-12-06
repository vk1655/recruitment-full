using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Recruitment.Core.Entities;
using Recruitment.Infrastructure.Data;

namespace Recruitment.Infrastructure.Services;

public interface IAuthService
{
    Task<AuthResult> RegisterAsync(string email, string password);
    Task<AuthResult> LoginAsync(string email, string password);
    Task<CandidateAuthResult> ValidateCandidateCredentialsAsync(string username, string password);
}

public class AuthResult
{
    public bool Success { get; set; }
    public string? Token { get; set; }
    public int? UserId { get; set; }
    public string? Email { get; set; }
    public string? ErrorMessage { get; set; }
}

public class CandidateAuthResult
{
    public bool Success { get; set; }
    public int? JobCredentialId { get; set; }
    public int? JobId { get; set; }
    public string? ErrorMessage { get; set; }
}

public class AuthService : IAuthService
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthService(ApplicationDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public async Task<AuthResult> RegisterAsync(string email, string password)
    {
        // Check if user already exists
        if (await _context.Users.AnyAsync(u => u.Email == email))
        {
            return new AuthResult
            {
                Success = false,
                ErrorMessage = "User with this email already exists"
            };
        }

        // Hash password
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(password);

        // Create user
        var user = new User
        {
            Email = email,
            PasswordHash = passwordHash,
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // Generate token
        var token = GenerateJwtToken(user);

        return new AuthResult
        {
            Success = true,
            Token = token,
            UserId = user.Id,
            Email = user.Email
        };
    }

    public async Task<AuthResult> LoginAsync(string email, string password)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        
        if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
        {
            return new AuthResult
            {
                Success = false,
                ErrorMessage = "Invalid email or password"
            };
        }

        var token = GenerateJwtToken(user);

        return new AuthResult
        {
            Success = true,
            Token = token,
            UserId = user.Id,
            Email = user.Email
        };
    }

    public async Task<CandidateAuthResult> ValidateCandidateCredentialsAsync(string username, string password)
    {
        var credential = await _context.JobCredentials
            .Include(jc => jc.Job)
            .FirstOrDefaultAsync(jc => jc.Username == username && jc.Password == password);

        if (credential == null)
        {
            return new CandidateAuthResult
            {
                Success = false,
                ErrorMessage = "Invalid credentials"
            };
        }

        if (credential.IsUsed)
        {
            return new CandidateAuthResult
            {
                Success = false,
                ErrorMessage = "These credentials have already been used"
            };
        }

        return new CandidateAuthResult
        {
            Success = true,
            JobCredentialId = credential.Id,
            JobId = credential.JobId
        };
    }

    private string GenerateJwtToken(User user)
    {
        var jwtSecret = _configuration["Jwt:Secret"] ?? "YourSuperSecretKeyThatShouldBeAtLeast32CharactersLong!";
        var jwtIssuer = _configuration["Jwt:Issuer"] ?? "RecruitmentAPI";
        var jwtAudience = _configuration["Jwt:Audience"] ?? "RecruitmentClient";
        var expirationMinutes = int.Parse(_configuration["Jwt:ExpirationMinutes"] ?? "1440");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: jwtIssuer,
            audience: jwtAudience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expirationMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

