namespace FacebookAuthApi.Models;

public class AuthResponse
{
    public string Token { get; set; } = string.Empty;
    public UserDto User { get; set; } = new();
}

public class UserDto
{
    public int Id { get; set; }
    public string FacebookId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? PictureUrl { get; set; }
}

public class FacebookTokenRequest
{
    public string AccessToken { get; set; } = string.Empty;
}
