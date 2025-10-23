
using HW16_Project.Domain.Entities;
using HW16_Project.Domain.Enums;
using HW16_Project.DTOs;

namespace HW16_Project.Interfaces.ServiceContracts
{
    public interface IUserService
    {
        public UserDTO Login(string username, string password);
        public User Register(string username, string password, RoleEnum role);
    }
}
