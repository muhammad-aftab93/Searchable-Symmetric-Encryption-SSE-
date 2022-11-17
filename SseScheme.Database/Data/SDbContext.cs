using System;
using Microsoft.EntityFrameworkCore;
using SseScheme.Database.Entities;

namespace SseScheme.Database.Data
{
    public class SDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=127.0.0.1;Database=SseScheme;User Id=sa;Password=Local@1234;TrustServerCertificate=true");
        }

        public DbSet<SseCspKeywords> SseCspKeywords { get; set; } = null!;
        public DbSet<SseKeywords> SseKeywords { get; set; } = null!;
    }
}

