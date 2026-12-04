using System;
using System.Runtime.InteropServices;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Net.Http.Headers;
using PipelineLab.Data.Entities;

namespace PipelineLab.Data;

public static class DbSeeder
{

    public static async Task SeedAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();

        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();

        if(await db.Users.AnyAsync())
          return;

        
        var user = new User
        {
          Username = "user",
          Role = "User",
          CanApprove = false  
        };


         var admin = new User
        {
          Username = "admin",
          Role = "Admin",
          CanApprove = true  
        };

        user.PasswordHash = hasher.HashPassword(user, "user123");

         admin.PasswordHash = hasher.HashPassword(admin, "admin123");


        db.Users.AddRange(user,admin);

        await db.SaveChangesAsync();


    }
}
