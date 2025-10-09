using Role_Based_Access_Control_System.Models;

namespace Role_Based_Access_Control_System.Services
{
    public interface ITokenService
    {
        string GenerateToken(User user);
    }
}
