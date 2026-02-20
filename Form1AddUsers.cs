using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Aleksandrov_Lab_10.NewFolder1;

namespace Aleksandrov_Lab_10
{
    public partial class Form1AddUsers : Form
    {
        ModelEF model = new ModelEF();
        void StartLoad()
        {
            dataGridView1.DataSource = model.UsersHash.ToList();
        }
        
        public Form1AddUsers()
        {
            InitializeComponent();

        }

        private void Form1AddUsers_Load(object sender, EventArgs e)
        {
            StartLoad();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            //Проверка на пустые поля
            if (loginTextBox.Text == "" ||
                passwordTextBox.Text == "" ||
                firstNameTextBox.Text == "")
            {
                MessageBox.Show("Заполните все поля");
                return;
            }

            //Создаём объект класса и заносим в него данные
            UsersHash usersHash = new UsersHash();
            usersHash.Login = loginTextBox.Text;
            usersHash.Password = SHA256Builder.ConvertToHash(passwordTextBox.Text);
            usersHash.FirstName = firstNameTextBox.Text;

            try
            {
                //добавляем объект в список и сохраняем
                model.UsersHash.Add(usersHash);
                model.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
            finally
            {
                StartLoad();
            }

            loginTextBox.Text = "";
            passwordTextBox.Text = "";
            firstNameTextBox.Text = "";
            MessageBox.Show("Данные добавлены");
        }

        private void buttonAuthorization_Click(object sender, EventArgs e)
        {
            Form2Authorization form2 = new Form2Authorization();
            form2.ShowDialog();
        }
    }
}
