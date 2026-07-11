using GarageManagementSystem.Models;
using GarageManagementSystem.Repositories;

namespace GarageManagementSystem.Services
{
    public class ContactService
    {
        ContactRepository repository = new ContactRepository();

        public List<Contact> GetAllMessages()
        {
            return repository.GetAllMessages();
        }

        public Contact GetMessageById(int id)
        {
            return repository.GetMessageById(id);
        }

        public Contact AddMessage(Contact contact)
        {
            return repository.AddMessage(contact);
        }

        public Contact DeleteMessage(int id)
        {
            return repository.DeleteMessage(id);
        }
    }
}