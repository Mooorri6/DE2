using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ShoeStore
{
    public partial class LoginForm: Form
    {
        private ShoeStoreEntities db = new ShoeStoreEntities();

        public LoginForm()
        {
            InitializeComponent();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            // Ищем пользователя в БД
            var user = db.Users.FirstOrDefault(u => u.Login == txtLogin.Text && u.Password == txtPassword.Text);

            if (user != null)
            {
                string roleName = db.Roles.FirstOrDefault(r => r.Id == user.RoleId)?.Name ?? "client";
                var mainForm = new Form1(user.FullName, roleName, user.Id);
                mainForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
