

namespace HW16_Project.Domain.Entities
{
    public class Vote
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }

        public int OptionId { get; set; }
        public Option? Option { get; set; }
    }
}
