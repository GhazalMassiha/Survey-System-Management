
using Microsoft.EntityFrameworkCore;
using HW16_Project.Domain.Entities;
using HW16_Project.Infrastructure.Persistence;
using HW16_Project.Interfaces.RepositoryContracts;

namespace HW16_Project.Infrastructure.Repositories
{
    public class VoteRepository : IVoteRepository
    {
        private readonly AppDbContext _context;
        public VoteRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Vote> GetVotesBySurveyId(int surveyId)
        {
            return _context.Votes
                .Include(v => v.Option)
                .ThenInclude(o => o.Question)
                .Include(v => v.User)
                .Where(v => v.Option.Question.SurveyId == surveyId)
                .ToList();
        }

        public void Add(Vote vote)
        {
            _context.Votes.Add(vote);
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
