using FacebookAuthApi.Models;
using FacebookAuthApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace FacebookAuthApi.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IFacebookService _facebookService;
    private readonly IUserService _userService;
    private readonly IJwtService _jwtService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        IFacebookService facebookService,
        IUserService userService,
        IJwtService jwtService,
        ILogger<AuthController> logger)
    {
        _facebookService = facebookService;
        _userService = userService;
        _jwtService = jwtService;
        _logger = logger;
    }

    [HttpPost("facebook")]
    public async Task<IActionResult> FacebookLogin([FromBody] FacebookTokenRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.AccessToken))
            return BadRequest(new { message = "Access token is required" });

        var facebookUser = await _facebookService.ValidateTokenAsync(request.AccessToken);
        if (facebookUser == null)
            return Unauthorized(new { message = "Invalid or expired Facebook token" });

        var user = await _userService.GetOrCreateUserAsync(facebookUser);
        var jwt = _jwtService.GenerateToken(user);

        return Ok(new AuthResponse
        {
            Token = jwt,
            User = new UserDto
            {
                Id = user.Id,
                FacebookId = user.FacebookId,
                Name = user.Name,
                Email = user.Email,
                PictureUrl = user.PictureUrl
            }
        });
    }
}
