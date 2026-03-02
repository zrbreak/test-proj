using Microsoft.EntityFrameworkCore;
using VideoGameCatalog.API.Models;

namespace VideoGameCatalog.API.Data;

public class VideoGameContext : DbContext
{
    public VideoGameContext(DbContextOptions<VideoGameContext> options)
        : base(options)
    {
    }

    public DbSet<VideoGame> VideoGames { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed initial data
        modelBuilder.Entity<VideoGame>().HasData(
            new VideoGame
            {
                Id = 1,
                Title = "The Legend of Zelda: Breath of the Wild",
                Publisher = "Nintendo",
                Genre = "Action-Adventure",
                ReleaseYear = 2017,
                Price = 59.99m
            },
            new VideoGame
            {
                Id = 2,
                Title = "Red Dead Redemption 2",
                Publisher = "Rockstar Games",
                Genre = "Action-Adventure",
                ReleaseYear = 2018,
                Price = 59.99m
            },
            new VideoGame
            {
                Id = 3,
                Title = "The Witcher 3: Wild Hunt",
                Publisher = "CD Projekt",
                Genre = "RPG",
                ReleaseYear = 2015,
                Price = 39.99m
            },
            new VideoGame
            {
                Id = 4,
                Title = "Dark Souls III",
                Publisher = "FromSoftware",
                Genre = "Action RPG",
                ReleaseYear = 2016,
                Price = 59.99m
            },
            new VideoGame
            {
                Id = 5,
                Title = "Minecraft",
                Publisher = "Mojang",
                Genre = "Sandbox",
                ReleaseYear = 2011,
                Price = 26.95m
            }
        );
    }
}
