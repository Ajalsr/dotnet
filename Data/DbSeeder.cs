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

        if(!await db.Users.AnyAsync())
        {
            var user  = new User { Username = "user",  Role = "User",  CanApprove = false };
    var admin = new User { Username = "admin", Role = "Admin", CanApprove = true  };

    user.PasswordHash  = hasher.HashPassword(user,  "user123");
    admin.PasswordHash = hasher.HashPassword(admin, "admin123");

    db.Users.AddRange(user, admin);
    await db.SaveChangesAsync();
        }

        
       

        if (!await db.Orders.AnyAsync())
        {

            var seedHash = hasher.HashPassword(new User(), "user123");

            for(int i = 1; i <= 100 ;i++)
            {

                var u = new User
                {
                  Username = $"user{i:D3}",
                  Role = "User",
                  PasswordHash = seedHash,
                };

                for (int j = 0; j < 20; j++)
                {
                    u.Orders.Add(new Order
                  {
                    Amount = Random.Shared.Next(10, 1000),
                    CreatedAt = DateTime.UtcNow.AddDays(-Random.Shared.Next(0, 365))
                  });
                }

                db.Users.Add(u);
            }



        await db.SaveChangesAsync();


    }

    }
}
