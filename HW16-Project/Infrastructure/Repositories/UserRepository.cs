using Microsoft.EntityFrameworkCore;
using HW16_Project.Domain.Entities;
using HW16_Project.DTOs;
using HW16_Project.Infrastructure.Persistence;
using HW16_Project.Interfaces.RepositoryContracts;

namespace HW16_Project.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;
        public UserRepository(AppDbContext context)
        {
            _context = context;
        }
        public void Create(User user)
        {
            _context.Add(user);
        }

        public bool CheckRecurringUsername(string username)
        {
            return _context.Users.Any(u => u.Username == username);
        }

        public bool CheckUserValidation(string username, string password)
        {
            return _context.Users.Any(u => u.Username == username && u.Password == password);
        }

        public UserDTO? GetByUsername(string username)
        {
            return _context.Users.Where(u => u.Username == username)
                .Select(u => new UserDTO()
                {
                    Id = u.Id,
                    Username = u.Username,
                    Role = u.Role
                }).FirstOrDefault();
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
