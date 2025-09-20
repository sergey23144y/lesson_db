using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Museum
{
    public partial class Exhibitions : Form
    {
        public Exhibitions()
        {
            InitializeComponent();
        }

        public static int n = 0;


        private void FieldForm_Fill()
        {
            id.Text = Main.ds.Tables["Выставки"].Rows[n]["id"].ToString();
            name.Text = Main.ds.Tables["Выставки"].Rows[n]["name"].ToString();
            start_date.Text = Main.ds.Tables["Выставки"].Rows[n]["Start_date"].ToString();
            end_date.Text = Main.ds.Tables["Выставки"].Rows[n]["End_date"].ToString();
            Number_of_visitors.Text = Main.ds.Tables["Выставки"].Rows[n]["Number_of_visitors"].ToString();
            if (Main.ds.Tables["Выставки"].Rows[n]["Theme_ID"] != DBNull.Value)
            {
                string content = Main.ds.Tables["Выставки"].Rows[n]["Theme_ID"].ToString();
                Theme_ID.SelectedValue = content;
            }
            if (Main.ds.Tables["Выставки"].Rows[n]["Hall_ID"] != DBNull.Value)
            {
                string content = Main.ds.Tables["Выставки"].Rows[n]["Hall_ID"].ToString();
                Hall_ID.SelectedValue = content;
            }
            if (Main.ds.Tables["Выставки"].Rows[n]["City_ID"] != DBNull.Value)
            {
                string content = Main.ds.Tables["Выставки"].Rows[n]["City_ID"].ToString();
                City_ID.SelectedValue = content;
            }
        }

        private void FieldForm_Clear()
        {
            id.Text = "0";
            name.Text = "";
            start_date.Text = "";
            end_date.Text = "";
            Number_of_visitors.Text = "";


        }

        private void tabPage1_Enter(object sender, EventArgs e)
        {

            string sql = "SELECT * FROM Exhibitions JOIN \r\n    Exhibition_Halls ON Exhibitions.Hall_ID = Exhibition_Halls.ID\r\nJOIN \r\n    Museums ON Exhibition_Halls.Museum_ID = Museums.ID\r\n";
           

            if (Main.user["Museum_ID"] != null && !string.IsNullOrEmpty(Main.user["Museum_ID"].ToString()))
            {
                sql += " WHERE Museum_ID = " + Main.user["Museum_ID"].ToString();
            }

            Main.Table_Fill("Выставки", sql);

            if (Main.ds.Tables["Выставки"].Rows.Count > n)
            {
                FieldForm_Fill();
            }

            Main.Table_Fill("ТемыВыставки", "Select * from Exhibition_Themes");

            if (Main.ds.Tables["ТемыВыставки"].Rows.Count > n)
            {
                FieldForm_Fill();
            }
            Theme_ID.DataSource = Main.ds.Tables["ТемыВыставки"];
            Theme_ID.DisplayMember = "name";
            Theme_ID.ValueMember = "id";


            sql = "Select * from Exhibition_Halls";
            

            if (Main.user["Museum_ID"] != null && !string.IsNullOrEmpty(Main.user["Museum_ID"].ToString()))
            {
                sql += " WHERE Museum_ID = " + Main.user["Museum_ID"].ToString();
            }

            Main.Table_Fill("Зал", sql);

            if (Main.ds.Tables["Зал"].Rows.Count > n)
            {
                FieldForm_Fill();
            }
            Hall_ID.DataSource = Main.ds.Tables["Зал"];
            Hall_ID.DisplayMember = "name";
            Hall_ID.ValueMember = "id";   
            

            Main.Table_Fill("Города", "Select * from Cities");

            if (Main.ds.Tables["Города"].Rows.Count > n)
            {
                FieldForm_Fill();
            }
            City_ID.DataSource = Main.ds.Tables["Города"];
            City_ID.DisplayMember = "name";
            City_ID.ValueMember = "id";  
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (n < Main.ds.Tables["Выставки"].Rows.Count) n++;
            if (Main.ds.Tables["Выставки"].Rows.Count > n)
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
            n = Main.ds.Tables["Выставки"].Rows.Count;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (n > 0)
            {
                n--; FieldForm_Fill();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (Main.ds.Tables["Выставки"].Rows.Count > 0)
            {
                n = 0; FieldForm_Fill();
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
  
            string sql;
            if (n < Main.ds.Tables["Выставки"].Rows.Count)
            {
                sql = "Update Exhibitions set name = '" + name.Text 
                    + "' , Start_date = '" + start_date.Value
                    + "' , End_date = '" + end_date.Value
                    + "' , Number_of_visitors = '" + Number_of_visitors.Text
                    + "' , Theme_ID = '" + Theme_ID.SelectedValue.ToString()
                    + "' , Hall_ID = '" + Hall_ID.SelectedValue.ToString()
                    + "' , City_ID = '" + City_ID.SelectedValue.ToString()
                    + "' where id= '" + id.Text+ "'";
                if (!Main.Modification_Execute(sql))
                    return;

                Main.Table_Fill("Выставки", "SELECT * FROM Exhibitions");
                if (Main.ds.Tables["Выставки"].Rows.Count > n)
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
                sql = "Insert into Exhibitions (name , Start_date, End_date, Number_of_visitors, Theme_ID, Hall_ID, City_ID) " +
                    "values('"  + name.Text 
                    + "' , '" + start_date.Value
                    + "' , '" + end_date.Value
                    + "' , '" + Number_of_visitors.Text  
                    + "' , '" + Theme_ID.SelectedValue.ToString() 
                    + "' , '" + Hall_ID.SelectedValue.ToString()
                    + "' , '" + City_ID.SelectedValue.ToString() + "')";
                if (!Main.Modification_Execute(sql))
                    return;
                id.Enabled = false;

                 Main.Table_Fill("Выставки", "SELECT * FROM Exhibitions");
                if (Main.ds.Tables["Выставки"].Rows.Count > n)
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
            string message = "Вы точно хотите удалить из справочника Выставку с кодом " + id.Text + "?";
            string caption = "Удаление Выставки";
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            DialogResult result = MessageBox.Show(message, caption, buttons);
            if (result == DialogResult.No) { return; }

    
            string sql = "Delete from Exhibitions where id= '" + id.Text + "';";
            Main.Modification_Execute(sql);

            Main.ds.Tables["Выставки"].Rows.RemoveAt(n);

            if (Main.ds.Tables["Выставки"].Rows.Count > n)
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
