using HW16_Project.ApplicationServices;
using HW16_Project.Domain.Entities;
using HW16_Project.Domain.Enums;
using HW16_Project.DTOs;
using HW16_Project.Infrastructure.Persistence;
using HW16_Project.Infrastructure.Repositories;
using HW16_Project.Interfaces.RepositoryContracts;
using HW16_Project.Interfaces.ServiceContracts;
using Microsoft.EntityFrameworkCore;

namespace HW16_Project.ConsoleApp
{
    class Program
    {
        private static IUserService _userService;
        private static ISurveyService _surveyService;

        static void Main(string[] args)
        {

            var dbContext = new AppDbContext();

            IUserRepository userRepo = new UserRepository(dbContext);
            ISurveyRepository surveyRepo = new SurveyRepository(dbContext);
            IQuestionRepository questionRepo = new QuestionRepository(dbContext);
            IVoteRepository voteRepo = new VoteRepository(dbContext);

            _userService = new UserService(userRepo);
            _surveyService = new SurveyService(surveyRepo, questionRepo, voteRepo);

            ShowMainMenu();
        }

        static void ShowMainMenu()
        {
            while (true)
            {
                Console.Clear();
                string title = @"
  _                _         __  __                  
 | |    ___   __ _(_)_ __   |  \/  | ___ _ __  _   _ 
 | |   / _ \ / _` | | '_ \  | |\/| |/ _ \ '_ \| | | |
 | |__| (_) | (_| | | | | | | |  | |  __/ | | | |_| |
 |_____\___/ \__, |_|_| |_| |_|  |_|\___|_| |_|\__,_|
             |___/                                   
";
                Console.WriteLine(title);
                Console.WriteLine("________________________________________________");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("1. Login");
                Console.WriteLine("2. Register");
                Console.WriteLine("0. Exit");
                Console.ResetColor();
                Console.WriteLine("________________________________________________");
                Console.WriteLine();

                var choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        HandleLogin();
                        Console.ReadKey();
                        break;

                    case "2":
                        HandleRegister();
                        Console.ReadKey();
                        break;

                    case "0":
                        return;

                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nInvalid Choice. Press Any Key To Retry.");
                        Console.ResetColor();
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void HandleLogin()
        {
            Console.Write("\nUsername: ");
            string username = Console.ReadLine()!;
            Console.Write("\n\nPassword: ");
            string password = Console.ReadLine()!;

            try
            {
                var userDto = _userService.Login(username, password);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\n\nWelcome, {userDto.Username} !");
                Console.ResetColor();
                Console.ReadKey();

                switch (userDto.Role)
                {
                    case RoleEnum.Admin:
                        AdminMenu(userDto);
                        break;

                    case RoleEnum.User:
                        UserMenu(userDto);
                        break;

                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nUnknown Role. Press Any Key To Return.");
                        Console.ResetColor();
                        Console.ReadKey();
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nLogin Failed: " + ex.Message);
                Console.ResetColor();
                Console.ReadKey();
            }
        }

        static void HandleRegister()
        {
            Console.Write("\nUsername: ");
            string username = Console.ReadLine()!;
            Console.Write("\n\nPassword: ");
            string password = Console.ReadLine()!;

            Console.Write("\n\nRole (User = 1 / Admin = 2): ");
            string roleText = Console.ReadLine()!;
            if (!Enum.TryParse<RoleEnum>(roleText, out RoleEnum role))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nInvalid Role Selection. Registration Failed");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            try
            {
                _userService.Register(username, password, role);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\nRegistration Successful!");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nRegister Failed: " + ex.Message);
                Console.ResetColor();
            }

            Console.ReadKey();
        }

        static void AdminMenu(UserDTO user)
        {
            while (true)
            {
                Console.Clear();
                string title = @"
     _       _           _         __  __                  
    / \   __| |_ __ ___ (_)_ __   |  \/  | ___ _ __  _   _ 
   / _ \ / _` | '_ ` _ \| | '_ \  | |\/| |/ _ \ '_ \| | | |
  / ___ \ (_| | | | | | | | | | | | |  | |  __/ | | | |_| |
 /_/   \_\__,_|_| |_| |_|_|_| |_| |_|  |_|\___|_| |_|\__,_|
                                                           
                                           
";
                Console.WriteLine(title);
                Console.WriteLine("________________________________________________");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("1. Create New Survey");
                Console.WriteLine("2. Delete Survey");
                Console.WriteLine("3. View All Surveys");
                Console.WriteLine("4. View Survey Result");
                Console.WriteLine("0. Logout");
                Console.ResetColor();
                Console.WriteLine("________________________________________________");
                Console.WriteLine();

                var choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        CreateSurveyFlow();
                        Console.ReadKey();
                        break;

                    case "2":
                        DeleteSurveyFlow();
                        Console.ReadKey();
                        break;

                    case "3":
                        _surveyService.PrintAllSurveys();
                        Console.ReadKey();
                        break;

                    case "4":
                        ViewResultsFlow();
                        Console.ReadKey();
                        break;

                    case "0":
                        return;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nInvalid Choice.");
                        Console.ResetColor();
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void UserMenu(UserDTO user)
        {
            while (true)
            {
                Console.Clear();
                string title = @"
  _   _                 __  __                  
 | | | |___  ___ _ __  |  \/  | ___ _ __  _   _ 
 | | | / __|/ _ \ '__| | |\/| |/ _ \ '_ \| | | |
 | |_| \__ \  __/ |    | |  | |  __/ | | | |_| |
  \___/|___/\___|_|    |_|  |_|\___|_| |_|\__,_|
                                                
                                                  
";
                Console.WriteLine(title);
                Console.WriteLine("________________________________________________");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("1. View All Surveys");
                Console.WriteLine("2. Participate in Survey");
                Console.WriteLine("0. Logout");
                Console.ResetColor();
                Console.WriteLine("________________________________________________");
                Console.WriteLine();

                var choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        _surveyService.PrintAllSurveys();
                        Console.ReadKey();
                        break;

                    case "2":
                        ParticipateInSurveyFlow(user.Id);
                        Console.ReadKey();
                        break;

                    case "0":
                        return;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nInvalid Choice.");
                        Console.ResetColor();
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void CreateSurveyFlow()
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write("\nTitle: ");
            Console.ResetColor();

            string title = Console.ReadLine()!;

            var questionsWithOptions = new List<(string questionText, List<string> optionTexts)>();

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write("\nHow Many Questions Do You Want To Add? ");
            Console.ResetColor();

            if (!int.TryParse(Console.ReadLine(), out int qCount) || qCount <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nInvalid Input.");
                Console.ResetColor();
                return;
            }

            for (int i = 1; i <= qCount; i++)
            {
                Console.ForegroundColor= ConsoleColor.DarkCyan;
                Console.Write($"\n\nQuestion {i} text: ");
                Console.ResetColor();

                string qText = Console.ReadLine()!;

                var opts = new List<string>();
                for (int j = 1; j <= 4; j++)
                {
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.Write($"\nOption {j} text: ");
                    Console.ResetColor();
                    opts.Add(Console.ReadLine()!);
                }

                questionsWithOptions.Add((qText, opts));
            }

            try
            {
                _surveyService.CreateSurvey(title, questionsWithOptions);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\nSurvey Created Successfully.");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nError: " + ex.Message);
                Console.ResetColor();
            }
        }

        static void DeleteSurveyFlow()
        {
            _surveyService.PrintAllSurveys();
            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write("\nEnter Survey Id To Delete: ");
            Console.ResetColor();

            if (!int.TryParse(Console.ReadLine(), out int surveyId))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nInvalid Survey Id.");
                Console.ResetColor();
                return;
            }

            try
            {
                _surveyService.DeleteSurvey(surveyId);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\nSurvey Deleted Successfully.");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nError: " + ex.Message);
                Console.ResetColor();
            }
        }

        static void ParticipateInSurveyFlow(int userId)
        {
            _surveyService.PrintAllSurveys();
            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write("\nEnter Survey Id You Wish To Participate In: ");
            Console.ResetColor();

            if (!int.TryParse(Console.ReadLine(), out int surveyId))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nInvalid Survey Id.");
                Console.ResetColor();
                return;
            }

            Console.WriteLine();
            _surveyService.PrintOptionsForQuestion(surveyId);
            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write("\nEnter Option Id: ");
            Console.ResetColor();

            if (!int.TryParse(Console.ReadLine(), out int optionId))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nInvalid Option Id.");
                Console.ResetColor();
                return;
            }

            try
            {
                _surveyService.RegisterVote(userId, surveyId, optionId);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\nYour Vote Has Been Cast Successfully!.");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nError: " + ex.Message);
                Console.ResetColor();
            }
        }

        static void ViewResultsFlow()
        {
            _surveyService.PrintAllSurveys();
            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write("\nEnter Survey Id For Results: ");
            Console.ResetColor();

            if (!int.TryParse(Console.ReadLine(), out int surveyId))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nInvalid Survey Id.");
                Console.ResetColor();
                return;
            }

            try
            {
                _surveyService.DisplayResults(surveyId);
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nError: " + ex.Message);
                Console.ResetColor();
            }
        }
    }
}