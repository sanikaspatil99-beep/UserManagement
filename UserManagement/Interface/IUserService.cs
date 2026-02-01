using UserManagement.Models;

namespace UserManagement.Interface
{
    public interface IUserService
    {
        List<User> GetAllUsers();
        User GetUserById(int id);
        void AddUser(User user);
        void DeleteUser(int id);
        void UpdateUser(User user);
        int GetUserCount();
        List<User> GetLastFiveUsers();
    }
}
