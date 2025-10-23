using HW16_Project.Domain.Enums;

namespace HW16_Project.DTOs
{
    public class UserDTO
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public RoleEnum Role { get; set; }
    }
}
