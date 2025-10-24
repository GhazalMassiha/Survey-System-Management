

using ConsoleTables;
using HW16_Project.Domain.Entities;
using HW16_Project.Interfaces.RepositoryContracts;
using HW16_Project.Interfaces.ServiceContracts;
using Microsoft.EntityFrameworkCore;

namespace HW16_Project.ApplicationServices
{
    public class SurveyService : ISurveyService
    {
        private readonly ISurveyRepository _surveyRepo;
        private readonly IQuestionRepository _questionRepo;
        private readonly IVoteRepository _voteRepo;

        public SurveyService(ISurveyRepository surveyRepo,
                             IQuestionRepository questionRepo,
                             IVoteRepository voteRepo)
        {
            _surveyRepo = surveyRepo;
            _questionRepo = questionRepo;
            _voteRepo = voteRepo;
        }

        public Survey CreateSurvey(string title, List<(string questionText, List<string> optionTexts)> questionsWithOptions)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                throw new Exception("\nTitle Is Required.");
            }

            if (questionsWithOptions == null || questionsWithOptions.Count == 0)
            {
                throw new Exception("\nAt Least One Question Is Required.");
            }

            bool recurringTitle = _surveyRepo.SurveyTitleExists(title);
            if (recurringTitle)
            {
                throw new Exception("\nTitle Already Exists");
            }

            var survey = new Survey { Title = title };

            _surveyRepo.Add(survey);
            _surveyRepo.Save();

            foreach (var q in questionsWithOptions)
            {
                if (q.optionTexts == null || q.optionTexts.Count != 4)
                    throw new Exception("\nEach Question Must Have Exactly 4 Options.");

                var question = new Question
                {
                    Text = q.questionText,
                    SurveyId = survey.Id,      
                    Options = new List<Option>()
                };

                foreach (var opt in q.optionTexts)
                {
                    question.Options.Add(new Option { Text = opt });
                }

                _questionRepo.Create(question);
            }

            _questionRepo.Save();  
            return survey;
        }

        public void DeleteSurvey(int surveyId)
        {
            var survey = _surveyRepo.GetByIdDTO(surveyId);
            if (survey == null)
            {
                throw new Exception("\nSurvey Not Found.");
            }

            var votes = _voteRepo.GetVotesBySurveyId(surveyId);
            if (votes == null || votes.Count == 0)
            {
                throw new Exception($"\nCannot Delete Survey - No Votes Have Been Cast Yet.");
            }

            var surveyForRemoval = _surveyRepo.GetByIdFull(surveyId);
            _surveyRepo.Remove(surveyForRemoval);
            _surveyRepo.Save();
        }

        public Vote RegisterVote (int userId, int surveyId, int optionId)
        {
            var survey = _surveyRepo.GetByIdFull(surveyId);
            if (survey == null)
            {
                throw new Exception("\nSurvey Not Found");
            }

            bool optionBelongs = survey.Questions!
                .SelectMany(q => q.Options!)
                .Any(o => o.Id == optionId);
            if (!optionBelongs)
            {
                throw new Exception("\nOption ID Does Not Exist or Does Not Belong To This Survey.");
            }

            var existingVotes = _voteRepo.GetVotesBySurveyId(surveyId)
               .Where(v => v.UserId == userId).ToList();

            if (existingVotes != null && existingVotes.Count > 0)
            {
                throw new Exception("\nYou Have Already Participated In This Survey.");
            }


            var vote = new Vote
            {
                UserId = userId,
                OptionId = optionId,
                CreatedAt = DateTime.UtcNow
            };
            _voteRepo.Add(vote);
            _voteRepo.Save();

                return vote;    
        }

        public void PrintAllSurveys()
        {
            var surveys = _surveyRepo.GetAll();
            if (surveys == null)
            {
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.WriteLine("\nNo Surveys Found.");
                Console.ResetColor();
                return;
            }

            var table = new ConsoleTable("Survey Id", "Title", "Created At");
            foreach (var survey in surveys)
            {
                table.AddRow(survey.Id, survey.Title, survey.CreatedAt);
            }
            table.Write();
        }

        public void PrintOptionsForQuestion(int surveyId)
        {
            var questions = _questionRepo.GetQuestionsBySurveyId(surveyId);

            foreach (var q in questions)
            {
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"\nQuestion Id: {q.Id} - {q.Text}");
                Console.ResetColor();

                if (q.Options == null)
                {
                    Console.ForegroundColor = ConsoleColor.DarkCyan;
                    Console.WriteLine("\nNo Options Available.");
                    Console.ResetColor();
                    continue;
                }

                foreach (var option in q.Options)
                {
                    Console.ForegroundColor= ConsoleColor.DarkCyan;
                    Console.WriteLine($"\nOption Id: {option.Id} - {option.Text}");
                    Console.ResetColor();
                }
            }
        }



        public void DisplayResults(int surveyId)
        {
            var survey = _surveyRepo.GetByIdFull(surveyId);
            if (survey == null)
            {
                throw new Exception("\nSurvey Not Found.");
            }

            var votes = _voteRepo.GetVotesBySurveyId(surveyId);
            if (votes == null || votes.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("\nNo Votes Have Been Cast For This Survey Yet.");
                Console.ResetColor();
                return;
            }

            var table = new ConsoleTable("Question", "Option", "Votes", "Percentage");

            foreach (var question in survey.Questions!)
            {
                foreach (var option in question.Options!)
                {
                    var voteCount = votes.Count(v => v.OptionId == option.Id);

                    var percentage = (votes.Count == 0) ? 0 : (double)voteCount / votes.Count * 100;

                    table.AddRow(question.Text, option.Text, voteCount, $"{percentage:F2}%");
                }
            }
            table.Write();
        }
    }
}
