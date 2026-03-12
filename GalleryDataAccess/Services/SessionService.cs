using GalleryBusiness.Entities;

namespace GalleryDataAccess.Services;

public class SessionService
{
    private User? _currentUser;

    public User? GetCurrentSession() => _currentUser;

    public void SetSession(User user)
    {
        _currentUser = user;
    }

    public void ClearSession()
    {
        _currentUser = null;
    }

    public bool IsAdmin() => _currentUser?.Role == "Admin";
    public bool IsStudent() => _currentUser?.Role == "Student";
    public bool IsLoggedIn() => _currentUser != null;
}
