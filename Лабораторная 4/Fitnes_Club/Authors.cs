using System;
using System.Windows.Forms;
using Museum;

namespace Museum
{
    public partial class Authors : Form
    {
        public Authors()
        {
            InitializeComponent();
        }

        public static int n = 0;


        private void FieldForm_Fill()
        {
            id.Text = Main.ds.Tables["Авторы"].Rows[n]["id"].ToString();
            Full_name.Text = Main.ds.Tables["Авторы"].Rows[n]["Full_name"].ToString();
            Date_of_birth.Text = Main.ds.Tables["Авторы"].Rows[n]["Date_of_birth"].ToString();
            Year_of_death.Text = Main.ds.Tables["Авторы"].Rows[n]["Year_of_death"].ToString();
            if (Main.ds.Tables["Авторы"].Rows[n]["Country_ID"] != DBNull.Value)
            {
                string content = Main.ds.Tables["Авторы"].Rows[n]["Country_ID"].ToString();
                Country_ID.SelectedValue = content;
            }
        }

        private void FieldForm_Clear()
        {
            id.Text = "0";
            Full_name.Text = "";
            Date_of_birth.Text = "";
            Year_of_death.Text = "";
        }

        private void tabPage1_Enter(object sender, EventArgs e)
        {
            Year_of_death.Mask = "00/00/0000";
            Date_of_birth.Mask = "00/00/0000";
            Main.Table_Fill("Авторы", "SELECT * FROM Authors");
            Main.Table_Fill("Страны", "SELECT * FROM Countries");
            Country_ID.DataSource = Main.ds.Tables["Страны"];
            Country_ID.DisplayMember = "name";
            Country_ID.ValueMember = "id";
            if (Main.ds.Tables["Страны"].Rows.Count > n && Main.ds.Tables["Авторы"].Rows.Count > n)
            {
                FieldForm_Fill();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (n < Main.ds.Tables["Авторы"].Rows.Count) n++;
            if (Main.ds.Tables["Авторы"].Rows.Count > n)
            {
                FieldForm_Fill();
            }
            else
            {
                FieldForm_Clear();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FieldForm_Clear();
            n = Main.ds.Tables["Авторы"].Rows.Count;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (n > 0)
            {
                n--;
                FieldForm_Fill();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (Main.ds.Tables["Авторы"].Rows.Count > 0)
            {
                n = 0;
                FieldForm_Fill();
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string sql;
            if (n < Main.ds.Tables["Авторы"].Rows.Count)
            {
                sql = "Update Authors set"
                      + " Full_name = '" + Full_name.Text.ToString()
                      + "', Country_ID = '" + Country_ID.SelectedValue.ToString()
                      + "', Date_of_birth = '" + Date_of_birth.Text.ToString()
                      + "', Year_of_death = '" + Year_of_death.Text.ToString()
                      + "' where id= '" + id.Text + "'";
                if (!Main.Modification_Execute(sql))
                    return;

                Main.Table_Fill("Авторы", "SELECT * FROM Authors");
                if (Main.ds.Tables["Авторы"].Rows.Count > n)
                {
                    FieldForm_Fill();
                }

                string message = "Изменение прошло успешно";
                string caption = "Изменение";
                MessageBoxButtons buttons = MessageBoxButtons.OK;
                DialogResult result = MessageBox.Show(message, caption, buttons);
            }
            else
            {
                sql = "Insert into Authors (Full_name, Country_ID, Date_of_birth, Year_of_death ) " +
                      "values('" + Full_name.Text.ToString() + "','"
                      + Country_ID.SelectedValue.ToString() + "','"
                      + Date_of_birth.Text.ToString() + "','"
                      + Year_of_death.Text.ToString()
                      + "');";
                if (!Main.Modification_Execute(sql))
                    return;
                id.Enabled = false;

                Main.Table_Fill("Авторы", "SELECT * FROM Authors");
                if (Main.ds.Tables["Авторы"].Rows.Count > n)
                {
                    FieldForm_Fill();
                }

                string message = "Сохранение прошло успешно";
                string caption = "Сохранение";
                MessageBoxButtons buttons = MessageBoxButtons.OK;
                DialogResult result = MessageBox.Show(message, caption, buttons);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string message = "Вы точно хотите удалить из справочника Экспаната с кодом " + id.Text + "?";
            string caption = "Удаление Авторы";
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            DialogResult result = MessageBox.Show(message, caption, buttons);
            if (result == DialogResult.No)
            {
                return;
            }


            string sql = "Delete from Authors where id= '" + id.Text + "';";
            Main.Modification_Execute(sql);

            Main.ds.Tables["Авторы"].Rows.RemoveAt(n);

            if (Main.ds.Tables["Авторы"].Rows.Count > n)
                FieldForm_Fill();
            else
                FieldForm_Clear();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Main.tabControl1.Controls.Remove(Main.tabControl1.SelectedTab);
        }
    }
}