using Microsoft.EntityFrameworkCore;
using ProjectAPI.Models;
using System;

namespace ProjectAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Team> Teams { get; set; }
        public DbSet<Player> Players { get; set; }
        public DbSet<Match> Matches { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // One-to-Many: Team -> Players
            modelBuilder.Entity<Player>()
                .HasOne(p => p.Team)
                .WithMany(t => t.Players)
                .HasForeignKey(p => p.TeamId)
                .OnDelete(DeleteBehavior.Cascade);

            // Many-to-Many (via Match) : TeamA / TeamB
            /*modelBuilder.Entity<Match>()
                .HasOne(m => m.TeamA)
                .WithMany(t => t.MatchesAsTeamA)
                .HasForeignKey(m => m.TeamAId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Match>()
                .HasOne(m => m.TeamB)
                .WithMany(t => t.MatchesAsTeamB)
                .HasForeignKey(m => m.TeamBId)
                .OnDelete(DeleteBehavior.Restrict);*/

            
            // 🔹 Seed Data
            // ---------------------------

            // Users
            modelBuilder.Entity<User>().HasData(
                new User { UserId = 1, Username = "Jagadish", PasswordHash = "hashed123", Email = "jaga@gmail.com", Role = "Admin" },
                new User { UserId = 2, Username = "Jack", PasswordHash = "hashed456", Email = "jack@gmail.com", Role = "Coach" }
            );

            // Teams
            modelBuilder.Entity<Team>().HasData(
                new Team { TeamId = 1, TeamName = "CSK" },
                new Team { TeamId = 2, TeamName = "RCB" }
            );

            // Players
            modelBuilder.Entity<Player>().HasData(
                new Player { PlayerId = 1, PlayerName = "Dhoni", PlayerAge = 25, TeamId = 1 },
                new Player { PlayerId = 2, PlayerName = "Rahul", PlayerAge = 28, TeamId = 1 },
                new Player { PlayerId = 3, PlayerName = "Iyer", PlayerAge = 30, TeamId = 2 }
            );

            // Matches
            modelBuilder.Entity<Match>().HasData(
                new Match
                {
                    MatchId = 1,
                    MatchDate = new DateTime(2025, 8, 25),
                    Location = "National Stadium",
                    Result = "Pending",
                    TeamAId = 1,
                    TeamBId = 2
                }
            );
        }
    }
}
