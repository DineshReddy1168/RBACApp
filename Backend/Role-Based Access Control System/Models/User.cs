namespace Role_Based_Access_Control_System.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }  
        public string PasswordHash { get; set; }
        public ICollection<UserRole> UserRoles { get; set; }
    }
}
