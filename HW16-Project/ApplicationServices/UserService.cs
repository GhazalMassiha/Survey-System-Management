
using HW16_Project.DTOs;
using HW16_Project.Domain.Entities;
using HW16_Project.Domain.Enums;
using HW16_Project.Interfaces.RepositoryContracts;
using HW16_Project.Interfaces.ServiceContracts;

namespace HW16_Project.ApplicationServices
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepo;

        public UserService(IUserRepository userRepo)
        {
            _userRepo = userRepo;
        }


        public UserDTO Login(string username, string password)
        {
            bool isUserValid = _userRepo.CheckUserValidation(username, password);
            if (isUserValid == false)
            {
                throw new Exception("\nInvalid Credentials");
            }

            UserDTO user = _userRepo.GetByUsername(username)!;
            return user;
        }


        public User Register(string username, string password, RoleEnum role)
        {
            bool UsernameAlreadyExists = _userRepo.CheckRecurringUsername(username);
            if (UsernameAlreadyExists == true)
            {
                throw new Exception("\nUsername Already Exists");
            }

            var user = new User
            {
                Username = username,
                Password = password,
                Role = role,
                CreatedAt = DateTime.UtcNow
            };

            _userRepo.Create(user);
            _userRepo.Save();

            return user;
        }
    }
}
