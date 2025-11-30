using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace zd2_NNA
{
    public partial class Form1 : Form
    {
        private PhoneBook phoneBook = new PhoneBook(); //Экземпляр класса PhoneBook
        private string fileName = "contacts (1).csv"; //файл
        private string filePath = "file.txt"; //файл сохранения
        public Form1()
        {
            InitializeComponent();
            RefreshList();
        }

        private void Form1_MouseClick(object sender, MouseEventArgs e)
        {
            //контекстное меню
            if (e.Button == MouseButtons.Right)
            {
                contextMenuStrip1.Show(this, e.Location);
            }
        }
        private void RefreshList()
        {
            //обновления списка
            List<Contact> contacts = phoneBook.GetAll();
            listBox1.Items.Clear();
            //добавляет
            foreach (var contact in contacts)
            {
                listBox1.Items.Add(contact);
            }
        }

        private void добавитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //проверка на пустоту
            if (!string.IsNullOrEmpty(textBox1.Text) && !string.IsNullOrEmpty(textBox2.Text))
            {
                phoneBook.Add(new Contact { Name = textBox1.Text, Phone = textBox2.Text });
                RefreshList();
            }
            else
            {
                MessageBox.Show("Поле имени или телефона являются пустыми", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void удалитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //проверка на выбранли контакт
            if (listBox1.SelectedItem is Contact selected)
            {
                phoneBook.Remove(selected.Name);
                RefreshList();
            }
            else
            {
                MessageBox.Show("Выберите контакт для удаления", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void найтиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //проверка на пустоту
            if (listBox1.Items.Count > 0)
            {
                //Проверка на пустоту
                if (textBox1.Text != "")
                {
                    listBox1.Items.Clear();
                    //добавляет найденные контакты
                    foreach (var contact in phoneBook.FindByName(textBox1.Text))
                    {
                        listBox1.Items.Add(contact);
                    }
                }
                else
                {
                    MessageBox.Show("Поле поиска является пустым", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Контакты не найдены", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void загрузитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PhoneBookLoader.Load(phoneBook, fileName);
            RefreshList();
        }

        private void сохранитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PhoneBookLoader.Save(phoneBook, filePath);
            MessageBox.Show("Контакты сохранены", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void обновитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RefreshList();
        }

        private void выйтиИзПрограммыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
