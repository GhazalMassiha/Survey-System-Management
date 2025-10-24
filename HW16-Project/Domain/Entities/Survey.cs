
namespace HW16_Project.Domain.Entities
{
    public class Survey
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public DateTime CreatedAt { get; set; }

        public List<Question> Questions { get; set; } = new List<Question>();
    }

}
