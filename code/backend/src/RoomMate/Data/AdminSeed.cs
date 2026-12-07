using Microsoft.AspNetCore.Identity;
using RoomMate.Models;

namespace RoomMate.Data;

// Creates the housing administrator account (FR-10)
public static class AdminSeed
{
    public const string AdminEmail = "admin@wsu.edu";
    public const string AdminPassword = "Admin123!";

    public static void AddAdmin(RoomMateDbContext db)
    {
        // seed once
        if (db.Users.Any(u => u.Email == AdminEmail))
        {
            return;
        }

        var admin = new User
        {
            Name = "Housing Admin",
            Email = AdminEmail
        };

        // hash the password the same way registration does so login works
        admin.Password = new PasswordHasher<User>().HashPassword(admin, AdminPassword);

        db.Users.Add(admin);
        db.SaveChanges();
    }
}
