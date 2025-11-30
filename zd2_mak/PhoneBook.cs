using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace zd2_NNA
{
    public class PhoneBook
    {
        private List<Contact> contacts = new List<Contact>(); //Контакты
        public void Add(Contact contact)
        {
            //добавления
            contacts.Add(contact);
        }
        public void Remove(string name)
        {
            //удаления
            contacts.RemoveAll(c => c.Name == name);
        }
        public List<Contact> FindByName(string name)
        {
            //поиск
            return contacts.Where(c => c.Name.Contains(name)).ToList();
        }
        public List<Contact> GetAll()
        {
            //все контактов
            new List<Contact>(contacts);
            return contacts;
        }
        public void Clear()
        {
            //очистка
            contacts.Clear();
        }
    }
}
