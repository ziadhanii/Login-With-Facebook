using FacebookAuthApi.Models;
using System.Text.Json;

namespace FacebookAuthApi.Services;

public interface IFacebookService
{
    Task<FacebookUserInfo?> ValidateTokenAsync(string accessToken);
}

public class FacebookService : IFacebookService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<FacebookService> _logger;

    public FacebookService(HttpClient httpClient, ILogger<FacebookService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<FacebookUserInfo?> ValidateTokenAsync(string accessToken)
    {
        try
        {
            var url = $"https://graph.facebook.com/me?fields=id,name,email,picture&access_token={accessToken}";
            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Facebook token validation failed: {StatusCode}", response.StatusCode);
                return null;
            }

            var content = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var userInfo = JsonSerializer.Deserialize<FacebookUserInfo>(content, options);

            if (userInfo == null || string.IsNullOrEmpty(userInfo.Id))
            {
                _logger.LogWarning("Invalid Facebook user info returned");
                return null;
            }

            return userInfo;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating Facebook token");
            return null;
        }
    }
}
