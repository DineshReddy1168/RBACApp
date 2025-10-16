using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Role_Based_Access_Control_System.Data;
using Role_Based_Access_Control_System.Models;

namespace Role_Based_Access_Control_System.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IPasswordHasher<User> _passwordHasher;

        public UserRepository(ApplicationDbContext db, IPasswordHasher<User> passwordHasher)
        {
            _db = db;
            _passwordHasher = passwordHasher;
        }

        public async Task AssignRole(int userId, string roleName)
        {
            var user = await _db.Users
                .Include(u => u.UserRoles)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                throw new Exception("User not found");

            var role = await _db.Roles.FirstOrDefaultAsync(r => r.Name == roleName);
            if (role == null)
                throw new Exception("Role not found");

            user.UserRoles.Clear();

            user.UserRoles.Add(new UserRole
            {
                UserId = userId,
                RoleId = role.Id
            });

            await _db.SaveChangesAsync();
        }

        public async Task<User> Authenticate(string username, string password)
        {
            var user = await _db.Users
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.Username == username);

            if (user == null) return null;

            var verification = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
            if (verification == PasswordVerificationResult.Failed)
                return null;

            return user;
        }

        public async Task<IEnumerable<User>> GetAll()
        {
            return await _db.Users
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                .ToListAsync();
        }

        public async Task<User> GetById(int id)
        {
            return await _db.Users
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public IQueryable<User> Query()
        {
            return _db.Users.AsQueryable();
        }

        public async Task<User> Register(string username, string password, string roleName)
        {
            if (await _db.Users.AnyAsync(u => u.Username == username))
                throw new Exception("Username already taken");

            var user = new User { Username = username };
            user.PasswordHash = _passwordHasher.HashPassword(user, password);

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            // assign role
            await AssignRole(user.Id, roleName);
            return user;
        }
    }
}
