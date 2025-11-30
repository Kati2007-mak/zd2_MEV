using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace zd2_NNA
{
    public class PhoneBookLoader
    {
        public static void Load(PhoneBook phoneBook, string fileName)
        {
            //загрузки контактов
            phoneBook.Clear();
            //прочитка файла
            foreach (var line in File.ReadAllLines(fileName))
            {
                var parts = line.Split(' ');
                //проверка на заполнение
                if (parts.Length == 2)
                {
                    phoneBook.Add(new Contact { Name = parts[0].Trim(), Phone = parts[1].Trim() });
                }
            }
        }
        public static void Save(PhoneBook phoneBook, string fileName)
        {
            //сохранение
            var lines = phoneBook.GetAll().Select(c => $"{c.Name}, {c.Phone}");
            File.WriteAllLines(fileName, lines);
        }
    }
}
