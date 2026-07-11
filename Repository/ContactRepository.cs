using GarageManagementSystem.Models;
using GarageManagementSystem.Interfaces;


namespace GarageManagementSystem.Repositories
{
    public class ContactRepository
    {
        public List<Contact> GetAllMessages()
        {
            return new List<Contact>();
        }

        public Contact GetMessageById(int id)
        {
            return new Contact();
        }

        public Contact AddMessage(Contact contact)
        {
            return contact;
        }

        public Contact DeleteMessage(int id)
        {
            return new Contact();
        }
    }
}