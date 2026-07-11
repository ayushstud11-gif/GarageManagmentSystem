using GarageManagementSystem.Interfaces;
using GarageManagementSystem.Models;

namespace GarageManagementSystem.Repositories
{
    public class UserRepository : IUserRepository
    {
        public List<User> GetAllUsers()
        {
            return new List<User>();
        }

        public User GetUserById(int id)
        {
            return new User();
        }

        public User AddUser(User user)
        {
            return user;
        }

        public User UpdateUser(User user)
        {
            return user;
        }

        public User DeleteUser(int id)
        {
            return new User();
        }
    }
}