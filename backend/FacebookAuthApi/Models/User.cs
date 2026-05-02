namespace FacebookAuthApi.Models;

public class User
{
    public int Id { get; set; }
    public string FacebookId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? PictureUrl { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
