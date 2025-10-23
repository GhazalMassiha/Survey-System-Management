

using HW16_Project.Domain.Entities;

namespace HW16_Project.Interfaces.RepositoryContracts
{
    public interface IVoteRepository
    {
        List<Vote> GetVotesBySurveyId(int surveyId);
        void Add(Vote vote);
        void Save();
    }
}
