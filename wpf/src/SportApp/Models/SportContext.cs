using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System.IO;

namespace SportApp.Models;

public class SportContext : DbContext
{
    public DbSet<Team> Teams => Set<Team>();

    public DbSet<Player> Players => Set<Player>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (optionsBuilder.IsConfigured)
        {
            return;
        }

        if (App.IsDemoMode)
        {
            var dataDirectory = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "SportApp.Belaya", "Demo");
            Directory.CreateDirectory(dataDirectory);

            var connectionString = new SqliteConnectionStringBuilder
            {
                DataSource = Path.Combine(dataDirectory, "Sport.demo.ages.db"),
                ForeignKeys = true
            };
            optionsBuilder.UseSqlite(connectionString.ToString());
            return;
        }

        optionsBuilder.UseSqlServer(
            @"Server=.;Initial Catalog=Sport;Integrated Security=True;TrustServerCertificate=True");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Team>(entity =>
        {
            entity.ToTable("Team");
            entity.HasKey(team => team.Id);
            entity.Property(team => team.Name)
                .HasMaxLength(50)
                .IsRequired();
            entity.Property(team => team.Coach)
                .HasMaxLength(50)
                .IsRequired();
        });

        modelBuilder.Entity<Player>(entity =>
        {
            entity.ToTable("Player");
            entity.HasKey(player => player.Id);
            entity.Property(player => player.Name)
                .HasMaxLength(50)
                .IsRequired();
            entity.Property(player => player.Position)
                .HasMaxLength(50)
                .IsRequired();
            entity.Property(player => player.Photo)
                .HasMaxLength(260);
            entity.HasOne(player => player.Team)
                .WithMany(team => team.Players)
                .HasForeignKey(player => player.TeamId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    public static void InitializeDatabase()
    {
        using var context = new SportContext();
        context.Database.EnsureCreated();

        // Add demonstration rows only when the tables are empty.
        if (!context.Teams.Any())
        {
            context.Teams.AddRange(
                new Team { Name = "Аврора", Coach = "Ольга Морозова" },
                new Team { Name = "Волна", Coach = "Вера Соколова" });
            context.SaveChanges();
        }

        if (context.Players.Any())
        {
            return;
        }

        var teams = context.Teams
            .OrderBy(team => team.Id)
            .Take(2)
            .ToList();

        if (teams.Count == 0)
        {
            return;
        }

        context.Players.AddRange(
            new Player { Name = "Алина Крылова", Position = "Вратарь", Age = 17, TeamId = teams[0].Id },
            new Player { Name = "Диана Карпова", Position = "Защитник", Age = 18, TeamId = teams[0].Id },
            new Player { Name = "Виктория Орлова", Position = "Нападающий", Age = 24, TeamId = teams[0].Id });

        if (teams.Count > 1)
        {
            context.Players.AddRange(
                new Player { Name = "Мария Тихонова", Position = "Вратарь", Age = 25, TeamId = teams[1].Id },
                new Player { Name = "София Громова", Position = "Полузащитник", Age = 32, TeamId = teams[1].Id });
        }

        context.SaveChanges();
    }
}
