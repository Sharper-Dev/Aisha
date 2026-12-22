using Microsoft.EntityFrameworkCore;
using BotCore.Models;

namespace BotCore.Database
{
    public class BotDatabase(DbContextOptions<BotDatabase> options) : DbContext(options)
    {
        public DbSet<UserInfo> UserInfos { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserInfo>(entity => {
                entity.HasKey(u => u.Id);
                entity.Property(u => u.Id)
                    .ValueGeneratedNever()
                    .HasConversion<long>();
                entity.Property(u => u.Currency).HasDefaultValue(0);
            });
        }
    }
}