using Microsoft.EntityFrameworkCore;
using HW16_Project.Domain.Entities;
using HW16_Project.DTOs;
using HW16_Project.Infrastructure.Persistence;
using HW16_Project.Interfaces.RepositoryContracts;

namespace HW16_Project.Infrastructure.Repositories
{
    public class SurveyRepository : ISurveyRepository
    {
        private readonly AppDbContext _context;
        public SurveyRepository(AppDbContext context)
        {
            _context = context;
        }

        public bool SurveyTitleExists (string title)
        {
            return _context.Surveys.Any(s => s.Title == title);
        }

        public SurveyDTO GetByIdDTO(int id)
        {
            return _context.Surveys.Where(u => u.Id == id)
                .Select(u => new SurveyDTO()
                {
                    Id = u.Id,
                    Title = u.Title,
                }).FirstOrDefault()!;
        }

        public IEnumerable<Survey> GetAll()
        {
            return _context.Surveys.ToList();
        }

        public void Add(Survey survey)
        {
            _context.Surveys.Add(survey);
        }

        public Survey GetByIdFull (int id)
        {
            return _context.Surveys
                    .Include(s => s.Questions!)
                    .ThenInclude(q => q.Options!)
                    .FirstOrDefault(u => u.Id == id)!;
        }

        public void Remove(Survey survey)
        {
            _context.Surveys.Remove(survey);
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
