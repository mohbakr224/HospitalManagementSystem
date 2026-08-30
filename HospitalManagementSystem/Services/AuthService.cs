using HospitalManagementSystem.DTOS.Request;
using HospitalManagementSystem.Exceptions;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Repository.Interfaces;
using HospitalManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

public class AuthService : IAuthService
{
    private readonly IConfiguration _configuration;
    private readonly IUserRepo _userRepo;
    private readonly PasswordHasher<User> _passwordHasher = new();

    public AuthService(
        IConfiguration configuration,
        IUserRepo userRepo)
    {
        _configuration = configuration;
        _userRepo = userRepo;
    }

    public string GenerateToken(User user)
    {
        var claims = new[]
        {
            new Claim(
                ClaimTypes.NameIdentifier,
                user.Id.ToString()
            ),

            new Claim(
                ClaimTypes.Email,
                user.Email
            ),

            new Claim(
                ClaimTypes.Role,
                user.Role
            )
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(
                _configuration["Jwt:Key"]!
            )
        );

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256
        );

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(
                _configuration.GetValue<int>(
                    "Jwt:ExpiryMinutes"
                )
            ),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler()
            .WriteToken(token);
    }
    public async Task<string> Login(LoginRequestDTO loginRequestDTO)
    {
        User? user = await _userRepo.GetTaskAsyncByEmailAsync(loginRequestDTO.Email);

        if (user == null)
        {
            throw new NotFoundException("the user isn't found");
        }

        var result = _passwordHasher.VerifyHashedPassword(user, user.Password, loginRequestDTO.Password);
        if (result == PasswordVerificationResult.Failed) {

            throw new UnauthorizedException("the password or email is not correct");
        
        
        }
        return GenerateToken(user);
    
    }
}