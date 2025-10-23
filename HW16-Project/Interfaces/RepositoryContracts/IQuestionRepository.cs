

using HW16_Project.Domain.Entities;

namespace HW16_Project.Interfaces.RepositoryContracts
{
    public interface IQuestionRepository
    {
        void Create(Question question);
        List<Question> GetQuestionsBySurveyId(int surveyId);
        void Save();
    }
}
