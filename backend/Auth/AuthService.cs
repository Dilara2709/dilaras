using backend.Data;
using backend.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace backend.Auth;

public class AuthService
{
    private readonly AppDbContext _db;
    private readonly IPasswordHasher<User> _hasher;

    public AuthService(
        AppDbContext db,
        IPasswordHasher<User> hasher)
    {
        _db = db;
        _hasher = hasher;
    }

    public async Task<User?> AuthenticateAsync(
        string login,
        string password)
    {
        var user = await _db.Users
            .FirstOrDefaultAsync(u => u.Login == login.Trim());

        if (user is null ||
            string.IsNullOrWhiteSpace(user.PasswordHash))
        {
            return null;
        }

        var result = _hasher.VerifyHashedPassword(
            user,
            user.PasswordHash,
            password);

        if (result == PasswordVerificationResult.Failed)
        {
            return null;
        }

        if (result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = _hasher.HashPassword(
                user, password);

            await _db.SaveChangesAsync();
        }

        return user;
    }
}