using FacebookAuthApi.Data;
using FacebookAuthApi.Models;
using Microsoft.EntityFrameworkCore;

namespace FacebookAuthApi.Repositories;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id);
    Task<User?> GetByFacebookIdAsync(string facebookId);
    Task<User> CreateAsync(User user);
    Task<User> UpdateAsync(User user);
}

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        return await _context.Users.FindAsync(id);
    }

    public async Task<User?> GetByFacebookIdAsync(string facebookId)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.FacebookId == facebookId);
    }

    public async Task<User> CreateAsync(User user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<User> UpdateAsync(User user)
    {
        _context.Users.Update(user);
        await _context.SaveChangesAsync();
        return user;
    }
}
