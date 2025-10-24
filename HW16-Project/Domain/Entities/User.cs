using HW16_Project.Domain.Enums;

namespace HW16_Project.Domain.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string? Username { get; set; }
        public string? Password { get; set; }
        public RoleEnum Role { get; set; }
        public DateTime CreatedAt { get; set; }

        public List<Vote> Votes { get; set; } = new List<Vote>();
    }
}
