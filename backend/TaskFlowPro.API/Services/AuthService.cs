using Microsoft.EntityFrameworkCore;
using TaskFlowPro.API.Data;
using TaskFlowPro.API.DTOs;
using TaskFlowPro.API.Helpers;
using TaskFlowPro.API.Models;

namespace TaskFlowPro.API.Services;

public interface IAuthService
{
    Task<AuthResponse?> LoginAsync(LoginRequest request);
    Task<AuthResponse?> RegisterAsync(RegisterRequest request);
}

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly JwtHelper    _jwt;

    public AuthService(AppDbContext db, JwtHelper jwt) { _db = db; _jwt = jwt; }

    public async Task<AuthResponse?> LoginAsync(LoginRequest request)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == request.Email && u.IsActive);
        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            return null;
        return new AuthResponse(_jwt.GenerateToken(user), user.FullName, user.Email, user.Role, user.Id);
    }

    public async Task<AuthResponse?> RegisterAsync(RegisterRequest request)
    {
        if (await _db.Users.AnyAsync(u => u.Email == request.Email)) return null;
        var user = new User
        {
            FullName     = request.FullName,
            Email        = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role         = request.Role
        };
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return new AuthResponse(_jwt.GenerateToken(user), user.FullName, user.Email, user.Role, user.Id);
    }
}
