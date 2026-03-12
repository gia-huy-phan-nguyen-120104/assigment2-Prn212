using GalleryBusiness.Entities;
using GalleryRepositories.Interfaces;

namespace GalleryDataAccess.Services;

public class UserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<User?> LoginAsync(string email, string password)
    {
        var user = await _userRepository.GetByEmailAsync(email);
        // Note: Password should be hashed in a real application.
        if (user != null && user.Password == password) 
        {
            return user;
        }
        return null;
    }

    public async Task<User?> RegisterAsync(User user)
    {
        var existing = await _userRepository.GetByEmailAsync(user.Email);
        if (existing != null) return null;

        await _userRepository.AddAsync(user);
        if (await _userRepository.SaveChangesAsync())
        {
            return user;
        }
        return null;
    }
}
