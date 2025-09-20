using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Museum
{
    public partial class LogIn : Form
    {
        public LogIn()
        {
            InitializeComponent();
            textBox2.UseSystemPasswordChar = true;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
                textBox2.UseSystemPasswordChar = false;
            else
                textBox2.UseSystemPasswordChar = true;
        }
        

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text;
            string password = textBox2.Text;
 

            if (IsValidUser(username, password))
            {
                // Успешная аутентификация
                BD bd = new BD();
                Main.tabControl1.TabPages.RemoveAt(0);
                Main.tabControl1.Controls.Add(bd.tabControl1.TabPages[0]);
            }
        }

        private bool IsValidUser(string username, string password)
        {
      

            string caption = "Авторизация";
            DataRow i;
            MessageBoxButtons buttons = MessageBoxButtons.OK;

            if (username == "" && password == "")
            {
                MessageBox.Show("Поля пусты", caption, buttons, MessageBoxIcon.Error);
                return false;
            }

            string sql = "SELECT * FROM Users WHERE username = '" + username + "' AND password = '" + password + "';";

            Main.Table_Fill("Пользователь", sql);


            if(Main.ds.Tables["Пользователь"].Rows.Count < 1 )
            {
              
                MessageBox.Show("Пользователь не найден", caption, buttons, MessageBoxIcon.Error);
                return false;
            }
            else
            {
                i = Main.ds.Tables["Пользователь"].Rows[0];
                Main.user = Main.ds.Tables["Пользователь"].Rows[0];
            }

            string message = "Авторизация прошла успешно";


          
            if (i["Role"].ToString() == "User")
            {
                DialogResult result = MessageBox.Show(message + "\nПриветствуем тебя пользователь", caption, buttons);
                return true;
            }
            else if (i["Role"].ToString() == "Admin")
            {
                DialogResult result = MessageBox.Show(message + "\nПривет адми", caption, buttons);
                return true;
            }
            else if (i["Role"].ToString() == "Moderator")
            {
                DialogResult result = MessageBox.Show(message + "\nЗдравствуйте модератор", caption, buttons);
                return true;
            }
            return false;
        }


        private void button2_Click(object sender, EventArgs e)
        {
            Registrations window = new Registrations();
            window.ShowDialog();
        }
    }
}
