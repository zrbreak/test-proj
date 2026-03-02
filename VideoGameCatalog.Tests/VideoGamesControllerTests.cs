using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using VideoGameCatalog.API.Controllers;
using VideoGameCatalog.API.Data;
using VideoGameCatalog.API.Models;
using Xunit;

namespace VideoGameCatalog.Tests;

public class VideoGamesControllerTests
{
    private readonly DbContextOptions<VideoGameContext> _contextOptions;

    public VideoGamesControllerTests()
    {
        _contextOptions = new DbContextOptionsBuilder<VideoGameContext>()
            .UseInMemoryDatabase("TestDatabase_" + Guid.NewGuid())
            .Options;
    }

    private VideoGameContext CreateContext() => new VideoGameContext(_contextOptions);

    [Fact]
    public async Task GetVideoGames_ReturnsAllGames()
    {
        // Arrange
        using var context = CreateContext();
        context.VideoGames.AddRange(
            new VideoGame { Id = 1, Title = "Game 1", Publisher = "Publisher 1", Genre = "Action", ReleaseYear = 2020, Price = 59.99m },
            new VideoGame { Id = 2, Title = "Game 2", Publisher = "Publisher 2", Genre = "RPG", ReleaseYear = 2021, Price = 49.99m }
        );
        await context.SaveChangesAsync();

        var logger = LoggerFactory.Create(builder => builder.AddConsole()).CreateLogger<VideoGamesController>();
        var controller = new VideoGamesController(context, logger);

        // Act
        var result = await controller.GetVideoGames();

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<VideoGame>>>(result);
        var games = Assert.IsAssignableFrom<IEnumerable<VideoGame>>(actionResult.Value);
        Assert.Equal(2, games.Count());
    }

    [Fact]
    public async Task GetVideoGame_ReturnsGame_WhenGameExists()
    {
        // Arrange
        using var context = CreateContext();
        var game = new VideoGame { Id = 1, Title = "Test Game", Publisher = "Test Publisher", Genre = "Action", ReleaseYear = 2022, Price = 39.99m };
        context.VideoGames.Add(game);
        await context.SaveChangesAsync();

        var logger = LoggerFactory.Create(builder => builder.AddConsole()).CreateLogger<VideoGamesController>();
        var controller = new VideoGamesController(context, logger);

        // Act
        var result = await controller.GetVideoGame(1);

        // Assert
        var actionResult = Assert.IsType<ActionResult<VideoGame>>(result);
        var returnedGame = Assert.IsType<VideoGame>(actionResult.Value);
        Assert.Equal("Test Game", returnedGame.Title);
    }

    [Fact]
    public async Task GetVideoGame_ReturnsNotFound_WhenGameDoesNotExist()
    {
        // Arrange
        using var context = CreateContext();
        var logger = LoggerFactory.Create(builder => builder.AddConsole()).CreateLogger<VideoGamesController>();
        var controller = new VideoGamesController(context, logger);

        // Act
        var result = await controller.GetVideoGame(999);

        // Assert
        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task PostVideoGame_AddsGame()
    {
        // Arrange
        using var context = CreateContext();
        var logger = LoggerFactory.Create(builder => builder.AddConsole()).CreateLogger<VideoGamesController>();
        var controller = new VideoGamesController(context, logger);
        var newGame = new VideoGame { Title = "New Game", Publisher = "New Publisher", Genre = "Adventure", ReleaseYear = 2023, Price = 69.99m };

        // Act
        var result = await controller.PostVideoGame(newGame);

        // Assert
        var actionResult = Assert.IsType<ActionResult<VideoGame>>(result);
        var createdResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
        var game = Assert.IsType<VideoGame>(createdResult.Value);
        Assert.Equal("New Game", game.Title);
        Assert.True(game.Id > 0);
    }

    [Fact]
    public async Task PutVideoGame_UpdatesGame()
    {
        // Arrange
        using var context = CreateContext();
        var game = new VideoGame { Id = 1, Title = "Original Title", Publisher = "Publisher", Genre = "Action", ReleaseYear = 2020, Price = 59.99m };
        context.VideoGames.Add(game);
        await context.SaveChangesAsync();

        var logger = LoggerFactory.Create(builder => builder.AddConsole()).CreateLogger<VideoGamesController>();
        var controller = new VideoGamesController(context, logger);

        // Act
        game.Title = "Updated Title";
        var result = await controller.PutVideoGame(1, game);

        // Assert
        Assert.IsType<NoContentResult>(result);
        var updatedGame = await context.VideoGames.FindAsync(1);
        Assert.Equal("Updated Title", updatedGame.Title);
    }

    [Fact]
    public async Task DeleteVideoGame_RemovesGame()
    {
        // Arrange
        using var context = CreateContext();
        var game = new VideoGame { Id = 1, Title = "Game to Delete", Publisher = "Publisher", Genre = "Action", ReleaseYear = 2020, Price = 59.99m };
        context.VideoGames.Add(game);
        await context.SaveChangesAsync();

        var logger = LoggerFactory.Create(builder => builder.AddConsole()).CreateLogger<VideoGamesController>();
        var controller = new VideoGamesController(context, logger);

        // Act
        var result = await controller.DeleteVideoGame(1);

        // Assert
        Assert.IsType<NoContentResult>(result);
        var deletedGame = await context.VideoGames.FindAsync(1);
        Assert.Null(deletedGame);
    }
}
