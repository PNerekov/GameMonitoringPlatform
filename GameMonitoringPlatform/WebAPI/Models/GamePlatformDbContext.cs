using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.Models;

public partial class GamePlatformDbContext : DbContext
{
    public GamePlatformDbContext()
    {
    }

    public GamePlatformDbContext(DbContextOptions<GamePlatformDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Game> Games { get; set; }

    public virtual DbSet<GameType> GameTypes { get; set; }

    public virtual DbSet<Gamer> Gamers { get; set; }

    public virtual DbSet<Genre> Genres { get; set; }

    public virtual DbSet<Log> Logs { get; set; }

    public virtual DbSet<Review> Reviews { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer("name=ConnectionStrings:gpdb");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Game>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Game__3214EC07FCD6D107");

            entity.ToTable("Game");

            entity.HasIndex(e => e.GameTypeId, "IX_Game_GameTypeId");

            entity.HasIndex(e => e.Name, "IX_Game_Name");

            entity.HasIndex(e => e.ReleaseYear, "IX_Game_ReleaseYear");

            entity.HasIndex(e => e.Name, "UQ__Game__737584F66E5E5334").IsUnique();

            entity.Property(e => e.CoverImageUrl).HasMaxLength(512);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Name).HasMaxLength(256);
            entity.Property(e => e.Studio).HasMaxLength(256);
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.GameType).WithMany(p => p.Games)
                .HasForeignKey(d => d.GameTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Game_GameType");

            entity.HasMany(d => d.Genres).WithMany(p => p.Games)
                .UsingEntity<Dictionary<string, object>>(
                    "GameGenre",
                    r => r.HasOne<Genre>().WithMany()
                        .HasForeignKey("GenreId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_GameGenre_Genre"),
                    l => l.HasOne<Game>().WithMany()
                        .HasForeignKey("GameId")
                        .HasConstraintName("FK_GameGenre_Game"),
                    j =>
                    {
                        j.HasKey("GameId", "GenreId");
                        j.ToTable("GameGenre");
                    });
        });

        modelBuilder.Entity<GameType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__GameType__3214EC07948F75C8");

            entity.ToTable("GameType");

            entity.HasIndex(e => e.Name, "UQ__GameType__737584F61E2D67EE").IsUnique();

            entity.Property(e => e.Description).HasMaxLength(512);
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Gamer>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Gamer__3214EC073A0F1512");

            entity.ToTable("Gamer");

            entity.HasIndex(e => e.Username, "UQ__Gamer__536C85E4261B6661").IsUnique();

            entity.HasIndex(e => e.Email, "UQ__Gamer__A9D10534CF788D74").IsUnique();

            entity.Property(e => e.Email).HasMaxLength(256);
            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.LastName).HasMaxLength(100);
            entity.Property(e => e.Phone).HasMaxLength(50);
            entity.Property(e => e.PwdHash).HasMaxLength(256);
            entity.Property(e => e.PwdSalt).HasMaxLength(256);
            entity.Property(e => e.ResetToken).HasMaxLength(200);
            entity.Property(e => e.Username).HasMaxLength(50);

            entity.HasOne(d => d.Role).WithMany(p => p.Gamers)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Gamer_Role");
        });

        modelBuilder.Entity<Genre>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Genre__3214EC076DFCB086");

            entity.ToTable("Genre");

            entity.HasIndex(e => e.Name, "UQ__Genre__737584F6A1B9DB6F").IsUnique();

            entity.Property(e => e.Description).HasMaxLength(512);
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Log>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Log__3214EC07615485F1");

            entity.ToTable("Log");

            entity.Property(e => e.Level).HasMaxLength(20);
            entity.Property(e => e.Message).HasMaxLength(1024);
            entity.Property(e => e.Timestamp).HasDefaultValueSql("(sysutcdatetime())");
        });

        modelBuilder.Entity<Review>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Review__3214EC07996386E6");

            entity.ToTable("Review");

            entity.HasIndex(e => e.Approved, "IX_Review_Approved");

            entity.HasIndex(e => e.GameId, "IX_Review_GameId");

            entity.HasIndex(e => e.GamerId, "IX_Review_GamerId");

            entity.HasIndex(e => new { e.GamerId, e.GameId }, "UX_Review_Gamer_Game").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Title).HasMaxLength(256);
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Game).WithMany(p => p.Reviews)
                .HasForeignKey(d => d.GameId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Review_Game");

            entity.HasOne(d => d.Gamer).WithMany(p => p.Reviews)
                .HasForeignKey(d => d.GamerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Review_Gamer");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Role__3214EC071B8F9941");

            entity.ToTable("Role");

            entity.HasIndex(e => e.Name, "UQ__Role__737584F602E1FD65").IsUnique();

            entity.Property(e => e.Name).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
