using System.Security.Cryptography;
using EmployeeManagementAPI.DTOs;
using EmployeeManagementAPI.Interfaces;
using EmployeeManagementAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementAPI.Services;

public class AuthService : IAuthService
{
    private static readonly string[] AllowedRoles =
    {
            "Admin",
            "User"
    };
    private readonly IUserRepository _userRepository;
    private readonly IJwtService _jwtService;

    public AuthService(IUserRepository userRepository, IJwtService jwtService)
    {
        _userRepository = userRepository;
        _jwtService = jwtService;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        ValidateRegisterRequest(request);

        var normalizedUsername = request.Username.Trim();

        var normalizedEmail =
            request.Email.Trim().ToLowerInvariant();

        var userExists = await _userRepository
            .GetQueryable()
            .AnyAsync(user =>
                user.Username == normalizedUsername ||
                user.Email == normalizedEmail);

        if (userExists)
        {
            throw new InvalidOperationException(
                "A user with this username or email already exists.");
        }

        var allowedRoles = new[] { "Admin", "User" };

        if (!allowedRoles.Contains(
                request.Role,
                StringComparer.OrdinalIgnoreCase))
        {
            throw new ArgumentException("Invalid role.");
        }

        var user = new User
        {
            Username = normalizedUsername,
            Email = normalizedEmail,
            PasswordHash =
                GeneratePasswordHash(request.Password),

            Role = request.Role
        };

        await _userRepository.AddAsync(user);

        await _userRepository.SaveAsync();

        return CreateAuthResponse(user);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        ValidateLoginRequest(request);

        var login = request.UsernameOrEmail.Trim().ToLowerInvariant();

        var user = await _userRepository.GetQueryable()
            .FirstOrDefaultAsync(user =>
                user.Username.ToLower() == login || user.Email.ToLower() == login);

        if (user is null || !VerifyPassword(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException("Invalid username, email, or password.");
        }

        return CreateAuthResponse(user);
    }

    public string GeneratePasswordHash(string password)
    {
        using var hmac = new HMACSHA512();
        var passwordHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));

        return $"{Convert.ToBase64String(hmac.Key)}:{Convert.ToBase64String(passwordHash)}";
    }

    public bool VerifyPassword(string password, string passwordHash)
    {
        var passwordHashParts = passwordHash.Split(':', 2);

        if (passwordHashParts.Length != 2)
        {
            return false;
        }

        var salt = Convert.FromBase64String(passwordHashParts[0]);
        var storedHash = Convert.FromBase64String(passwordHashParts[1]);

        using var hmac = new HMACSHA512(salt);
        var computedHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));

        return CryptographicOperations.FixedTimeEquals(computedHash, storedHash);
    }

    private AuthResponse CreateAuthResponse(User user)
    {
        return new AuthResponse
        {
            UserId = user.Id,
            Username = user.Username,
            Email = user.Email,
            Role = user.Role,
            Token = _jwtService.GenerateToken(user),
            ExpiresAt = _jwtService.GetTokenExpiration()
        };
    }

    private static void ValidateRegisterRequest(RegisterRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (string.IsNullOrWhiteSpace(request.Username))
        {
            throw new ArgumentException(
                "Username is required.",
                nameof(request));
        }

        if (string.IsNullOrWhiteSpace(request.Email))
        {
            throw new ArgumentException(
                "Email is required.",
                nameof(request));
        }

        if (string.IsNullOrWhiteSpace(request.Password)
            || request.Password.Length < 8)
        {
            throw new ArgumentException(
                "Password must be at least 8 characters long.",
                nameof(request));
        }

        // ADD THIS
        if (string.IsNullOrWhiteSpace(request.Role))
        {
            throw new ArgumentException(
                "Role is required.",
                nameof(request));
        }
    }

    private static void ValidateLoginRequest(LoginRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (string.IsNullOrWhiteSpace(request.UsernameOrEmail))
        {
            throw new ArgumentException("Username or email is required.", nameof(request));
        }

        if (string.IsNullOrWhiteSpace(request.Password))
        {
            throw new ArgumentException("Password is required.", nameof(request));
        }
    }
}
