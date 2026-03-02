using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VideoGameCatalog.API.Data;
using VideoGameCatalog.API.Models;

namespace VideoGameCatalog.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VideoGamesController : ControllerBase
{
    private readonly VideoGameContext _context;
    private readonly ILogger<VideoGamesController> _logger;

    public VideoGamesController(VideoGameContext context, ILogger<VideoGamesController> logger)
    {
        _context = context;
        _logger = logger;
    }

    // GET: api/VideoGames
    [HttpGet]
    public async Task<ActionResult<IEnumerable<VideoGame>>> GetVideoGames()
    {
        _logger.LogInformation("Fetching all video games");
        return await _context.VideoGames.ToListAsync();
    }

    // GET: api/VideoGames/5
    [HttpGet("{id}")]
    public async Task<ActionResult<VideoGame>> GetVideoGame(int id)
    {
        _logger.LogInformation("Fetching video game with id {Id}", id);
        var videoGame = await _context.VideoGames.FindAsync(id);

        if (videoGame == null)
        {
            _logger.LogWarning("Video game with id {Id} not found", id);
            return NotFound();
        }

        return videoGame;
    }

    // PUT: api/VideoGames/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutVideoGame(int id, VideoGame videoGame)
    {
        if (id != videoGame.Id)
        {
            return BadRequest();
        }

        _context.Entry(videoGame).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
            _logger.LogInformation("Updated video game with id {Id}", id);
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!VideoGameExists(id))
            {
                _logger.LogWarning("Video game with id {Id} not found during update", id);
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // POST: api/VideoGames
    [HttpPost]
    public async Task<ActionResult<VideoGame>> PostVideoGame(VideoGame videoGame)
    {
        _context.VideoGames.Add(videoGame);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Created new video game with id {Id}", videoGame.Id);

        return CreatedAtAction(nameof(GetVideoGame), new { id = videoGame.Id }, videoGame);
    }

    // DELETE: api/VideoGames/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteVideoGame(int id)
    {
        var videoGame = await _context.VideoGames.FindAsync(id);
        if (videoGame == null)
        {
            _logger.LogWarning("Video game with id {Id} not found for deletion", id);
            return NotFound();
        }

        _context.VideoGames.Remove(videoGame);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Deleted video game with id {Id}", id);

        return NoContent();
    }

    private bool VideoGameExists(int id)
    {
        return _context.VideoGames.Any(e => e.Id == id);
    }
}
