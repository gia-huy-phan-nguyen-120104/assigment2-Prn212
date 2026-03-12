using GalleryBusiness.Entities;

namespace GalleryRepositories.Interfaces;

public interface IUserRepository : IGenericRepository<User>
{
    Task<User?> GetByEmailAsync(string email);
}
