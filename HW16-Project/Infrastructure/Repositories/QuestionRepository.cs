

using HW16_Project.Domain.Entities;
using HW16_Project.Infrastructure.Persistence;
using HW16_Project.Interfaces.RepositoryContracts;
using Microsoft.EntityFrameworkCore;

namespace HW16_Project.Infrastructure.Repositories
{
    public class QuestionRepository : IQuestionRepository
    {
        private readonly AppDbContext _context;

        public QuestionRepository(AppDbContext context)
        {
            _context = context;
        }

        public void Create(Question question)
        {
            _context.Questions.Add(question);
        }

        public List<Question> GetQuestionsBySurveyId(int surveyId)
        {
            return _context.Questions
                .Where(q => q.SurveyId == surveyId)
                .Include(q => q.Options)
                .ToList();
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
