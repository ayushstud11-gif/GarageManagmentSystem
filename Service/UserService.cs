using GarageManagementSystem.Models;
using GarageManagementSystem.Repositories;

namespace GarageManagementSystem.Services
{
    public class UserService
    {
        UserRepository repository = new UserRepository();

        public List<User> GetAllUsers()
        {
            return repository.GetAllUsers();
        }

        public User GetUserById(int id)
        {
            return repository.GetUserById(id);
        }

        public User AddUser(User user)
        {
            return repository.AddUser(user);
        }

        public User UpdateUser(User user)
        {
            return repository.UpdateUser(user);
        }

        public User DeleteUser(int id)
        {
            return repository.DeleteUser(id);
        }
    }
}