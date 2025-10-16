using Role_Based_Access_Control_System.Models;

namespace Role_Based_Access_Control_System.Repositories
{
    public interface IUserRepository
    {
        public Task<User> Authenticate(string username, string password);
        public Task<User> Register(string username, string password, string roleName);
        public Task<IEnumerable<User>> GetAll();
        public Task<User> GetById(int id);
        public Task AssignRole(int userId, string roleName);

        public IQueryable<User> Query();
    }
}
