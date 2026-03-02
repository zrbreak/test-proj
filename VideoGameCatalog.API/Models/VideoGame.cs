namespace VideoGameCatalog.API.Models;

public class VideoGame
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Publisher { get; set; }
    public required string Genre { get; set; }
    public int ReleaseYear { get; set; }
    public decimal Price { get; set; }
}
