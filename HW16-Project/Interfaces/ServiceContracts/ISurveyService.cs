

using ConsoleTables;
using HW16_Project.Domain.Entities;
using HW16_Project.Interfaces.RepositoryContracts;

namespace HW16_Project.Interfaces.ServiceContracts
{
    public interface ISurveyService
    {
        public Survey CreateSurvey(string title, List<(string questionText, List<string> optionTexts)> questionsWithOptions);
        public void DeleteSurvey(int surveyId);
        public Vote RegisterVote(int userId, int surveyId, int optionId);
        public void PrintAllSurveys();
        public void PrintOptionsForQuestion(int surveyId);
        public void DisplayResults(int surveyId);

    }
}
