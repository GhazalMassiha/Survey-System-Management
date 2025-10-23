
using HW16_Project.Domain.Entities;
using HW16_Project.DTOs;

namespace HW16_Project.Interfaces.RepositoryContracts
{
    public interface IUserRepository
    {
        void Create(User user);
        bool CheckRecurringUsername(string username);
        bool CheckUserValidation(string username, string password);
        UserDTO? GetByUsername(string username);
        void Save();
    }
}
