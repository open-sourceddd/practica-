using Backend_Practicando.CRM.Domain.Model.Aggregates;
using Backend_Practicando.Shared.Infrastructure.Persistence.EFC.Configuration.Extensions;
using EntityFrameworkCore.CreatedUpdatedDate.Extensions;
using Microsoft.EntityFrameworkCore;

namespace Backend_Practicando.Shared.Infrastructure.Persistence.EFC.Configuration;


public class AppDbContext(DbContextOptions options) : DbContext(options)
{

    protected override void OnConfiguring(DbContextOptionsBuilder builder)
    {
        // Add the created and updated interceptor
        builder.AddCreatedUpdatedInterceptor();
        base.OnConfiguring(builder);
    }


    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        
        // CRM Object-Relational Mapping Configurations
        builder.Entity<User>().HasKey(u => u.Id);
        builder.Entity<User>().Property(u => u.Id).IsRequired().ValueGeneratedOnAdd();
        builder.Entity<User>().Property(u => u.UserId).IsRequired();
        builder.Entity<User>().HasIndex(u => u.UserId).IsUnique();
        builder.Entity<User>().Property(u => u.FirstName).IsRequired().HasMaxLength(40);
        builder.Entity<User>().Property(u => u.LastName).IsRequired().HasMaxLength(40);
        builder.Entity<User>().Property(u => u.Status).IsRequired().HasConversion<int>();
        builder.Entity<User>().Property(u => u.SubscriptionChannelType).HasConversion<int>();
        builder.Entity<User>().HasIndex(u => new { u.FirstName, u.LastName }).IsUnique();
        
        builder.UseSnakeCaseNamingConvention();
    }
}

