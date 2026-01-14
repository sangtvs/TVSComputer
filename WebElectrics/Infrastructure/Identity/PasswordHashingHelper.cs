using System;
using Microsoft.AspNetCore.Identity;
using WebElectrics.Domain.Entities;

namespace WebElectrics.Infrastructure.Identity;

public static class PasswordHashingHelper
{
    public static string HashPassword(string plainTextPassword)
    {
        if (string.IsNullOrWhiteSpace(plainTextPassword))
        {
            throw new ArgumentException("Password cannot be empty.", nameof(plainTextPassword));
        }

        var hasher = new PasswordHasher<ApplicationUser>();
        var tempUser = new ApplicationUser();
        return hasher.HashPassword(tempUser, plainTextPassword);
    }

    public static bool VerifyPassword(string hashedPassword, string plainTextPassword)
    {
        if (string.IsNullOrWhiteSpace(hashedPassword))
        {
            throw new ArgumentException("Hashed password cannot be empty.", nameof(hashedPassword));
        }

        if (string.IsNullOrWhiteSpace(plainTextPassword))
        {
            throw new ArgumentException("Password cannot be empty.", nameof(plainTextPassword));
        }

        var hasher = new PasswordHasher<ApplicationUser>();
        var tempUser = new ApplicationUser();
        var result = hasher.VerifyHashedPassword(tempUser, hashedPassword, plainTextPassword);
        return result != PasswordVerificationResult.Failed;
    }
}
