namespace Role_Based_Access_Control_System.Models
{
    public class Role
    {
        public int Id { get; set; }
        public string Name { get; set; }   
        public ICollection<UserRole> UserRoles { get; set; }
    }
}
