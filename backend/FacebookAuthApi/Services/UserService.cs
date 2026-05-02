using FacebookAuthApi.Models;
using FacebookAuthApi.Repositories;

namespace FacebookAuthApi.Services;

public interface IUserService
{
    Task<User> GetOrCreateUserAsync(FacebookUserInfo facebookUser);
    Task<User?> GetByIdAsync(int id);
}

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<User> GetOrCreateUserAsync(FacebookUserInfo facebookUser)
    {
        var existing = await _userRepository.GetByFacebookIdAsync(facebookUser.Id);

        if (existing != null)
        {
            existing.Name = facebookUser.Name;
            existing.Email = facebookUser.Email;
            existing.PictureUrl = facebookUser.Picture?.Data?.Url;
            await _userRepository.UpdateAsync(existing);
            return existing;
        }

        var newUser = new User
        {
            FacebookId = facebookUser.Id,
            Name = facebookUser.Name,
            Email = facebookUser.Email,
            PictureUrl = facebookUser.Picture?.Data?.Url,
            CreatedAt = DateTime.UtcNow
        };

        return await _userRepository.CreateAsync(newUser);
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        return await _userRepository.GetByIdAsync(id);
    }
}
