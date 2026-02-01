using System;
using UserManagement.Data;
using UserManagement.Interface;
using UserManagement.Models;

namespace UserManagement.Services
{
    public class UserService:IUserService
    {
        private readonly ApplicationDbContext _context;

        public UserService(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<User> GetAllUsers()
        {
            return _context.Users
                .OrderByDescending(x => x.CreatedDate)
                .ToList();
        }

        public User GetUserById(int id)
        {
            return _context.Users.Find(id);
        }

        public void AddUser(User user)
        {
            user.CreatedDate = DateTime.Now;
            _context.Users.Add(user);
            _context.SaveChanges();
        }

        public void DeleteUser(int id)
        {
            var user = _context.Users.Find(id);
            _context.Users.Remove(user);
            _context.SaveChanges();
        }

        public int GetUserCount()
        {
            return _context.Users.Count();
        }

        public void UpdateUser(User user)
        {
            var existingUser = _context.Users.Find(user.Id);

            if (existingUser != null)
            {
                existingUser.UserName = user.UserName;
                existingUser.Email = user.Email;
                existingUser.Mobile = user.Mobile;
                existingUser.Country = user.Country;

                // image navi asel tarach update
                if (!string.IsNullOrEmpty(user.ImagePath))
                    existingUser.ImagePath = user.ImagePath;

                _context.SaveChanges();
            }
        }

        public List<User> GetLastFiveUsers()
        {
            return _context.Users
                .OrderByDescending(x => x.CreatedDate)
                .Take(5)
                .ToList();
        }
    }
}
