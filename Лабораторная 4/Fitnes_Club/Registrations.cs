using System;
using System.Windows.Forms;

namespace Museum
{
    public partial class Registrations : Form
    {
        public Registrations()
        {
            InitializeComponent();
        }

        private void registrationsButton_Click(object sender, EventArgs e)
        {
            string username = Username.Text;
            string password = Password.Text;
            string repeatPassword = RepeatPassword.Text;
            string email = Email.Text;
            
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(repeatPassword) || string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Все поля обязательны для заполнения.");
                return;
            }

            if (password != repeatPassword)
            {
                MessageBox.Show("Пароли не совпадают.");
                return;
            }

            if (!IsValidEmail(email))
            {
                MessageBox.Show("Неверный формат электронной почты.");
                return;
            }
            
            string sql = "INSERT INTO Users (Username, Password, Email, RegistrationDate, Role) " +
                         "VALUES ('" +
                         username + "', '" +
                         password + "', '" +
                         email + "', '" +
                         DateTime.Now + "', '" +
                         "User" + "')";


            if (!Main.Modification_Execute(sql))
                return;
            
            MessageBox.Show("Регистрация прошла успешно.");
        
            
            
        }
        
        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}