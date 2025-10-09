namespace Role_Based_Access_Control_System.DTOS
{
    public class UserDto
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public List<string> Roles { get; set; }
    }
}
