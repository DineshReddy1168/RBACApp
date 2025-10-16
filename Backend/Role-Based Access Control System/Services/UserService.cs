using Role_Based_Access_Control_System.Models;
using Role_Based_Access_Control_System.Repositories;

namespace Role_Based_Access_Control_System.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<User> Authenticate(string username, string password)
        {
            return await _userRepository.Authenticate(username,password);
        }

        public async Task<User> Register(string username, string password, string roleName)
        {
            return await _userRepository.Register(username, password, roleName);
        }

        public async Task<IEnumerable<User>> GetAll()
        {
            return await _userRepository.GetAll();
        }

        public async Task<User> GetById(int id)
        {
            return await _userRepository.GetById(id);
        }

        public async Task AssignRole(int userId, string roleName)
        {
            await _userRepository.AssignRole(userId, roleName);
        }

        public IQueryable<User> Query()
        {
            return _userRepository.Query();
        }


    }
}
