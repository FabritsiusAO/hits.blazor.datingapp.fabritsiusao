using Microsoft.EntityFrameworkCore;
using hits.blazor.datingapp.fabritsiusao.Models;

namespace hits.blazor.datingapp.fabritsiusao.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Конструктор без параметров для миграций EF Core
        protected ApplicationDbContext()
        {
        }

        public DbSet<Profile> Profiles { get; set; }
        public DbSet<Interest> Interests { get; set; }
        public DbSet<Message> Messages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Конфигурация для Profile
            modelBuilder.Entity<Profile>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Name).IsRequired().HasMaxLength(100);
                entity.Property(p => p.Email).IsRequired().HasMaxLength(100);
                entity.Property(p => p.Gender).IsRequired().HasMaxLength(20);
                entity.Property(p => p.City).HasMaxLength(100);
                entity.Property(p => p.Bio).HasMaxLength(2000);
                entity.Property(p => p.PhotoUrl).HasMaxLength(1000);
                entity.Property(p => p.PhotoBase64).HasColumnType("TEXT");
                
                // Связь многие-ко-многим между Profile и Interest
                entity.HasMany(p => p.Interests)
                      .WithMany()
                      .UsingEntity<Dictionary<string, object>>(
                          "ProfileInterest",
                          j => j.HasOne<Interest>().WithMany().HasForeignKey("InterestId"),
                          j => j.HasOne<Profile>().WithMany().HasForeignKey("ProfileId")
                      );
                
                entity.Property(p => p.CreatedAt).HasDefaultValueSql("datetime('now')");
            });

            // Конфигурация для Interest
            modelBuilder.Entity<Interest>(entity =>
            {
                entity.HasKey(i => i.Id);
                entity.Property(i => i.Name).IsRequired().HasMaxLength(100);
                entity.Property(i => i.Category).HasMaxLength(100);
            });

            // Конфигурация для Message
            modelBuilder.Entity<Message>(entity =>
            {
                entity.HasKey(m => m.Id);
                entity.Property(m => m.Content).IsRequired().HasMaxLength(2000);
                entity.Property(m => m.SentAt).HasDefaultValueSql("datetime('now')");
                
                // Внешние ключи для Sender и Receiver
                entity.HasOne<Profile>()
                      .WithMany()
                      .HasForeignKey(m => m.SenderId)
                      .OnDelete(DeleteBehavior.Restrict);
                
                entity.HasOne<Profile>()
                      .WithMany()
                      .HasForeignKey(m => m.ReceiverId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}