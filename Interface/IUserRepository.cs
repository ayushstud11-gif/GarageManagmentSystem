using GarageManagementSystem.Models;

namespace GarageManagementSystem.Interfaces
{
    public interface IUserRepository
    {
        List<User> GetAllUsers();
        User GetUserById(int id);
        User AddUser(User user);
        User UpdateUser(User user);
        User DeleteUser(int id);
    }
}