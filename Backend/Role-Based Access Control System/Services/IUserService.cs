using Role_Based_Access_Control_System.Models;

namespace Role_Based_Access_Control_System.Services
{
    public interface IUserService
    {
        Task<User> Authenticate(string username, string password);
        Task<User> Register(string username, string password, string roleName);
        Task<IEnumerable<User>> GetAll();
        Task<User> GetById(int id);
        Task AssignRole(int userId, string roleName);

        IQueryable<User> Query();
    }
}
