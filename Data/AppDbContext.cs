using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Microsoft.Net.Http.Headers;
using PipelineLab.Data.Entities;

namespace PipelineLab.Data;

public class AppDbContext: DbContext
{

    private readonly DbContextOptions<AppDbContext> _options;

    public AppDbContext (DbContextOptions<AppDbContext> options) : base(options)
    {
        _options = options;
    }

    
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.Property( u => u.Username)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasIndex(u => u.Username)
                .IsUnique();

            
            entity.Property(u => u.Role)
                .IsRequired()
                .HasMaxLength(20);
        });
    }
}
