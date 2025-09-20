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
    public partial class Exhibits : Form
    {
        public Exhibits()
        {
            InitializeComponent();
        }

        public static int n = 0;


        private void FieldForm_Fill()
        {
            id.Text = Main.ds.Tables["Экспонат"].Rows[n]["id"].ToString();
            name.Text = Main.ds.Tables["Экспонат"].Rows[n]["name"].ToString();
            Century_of_creation.Text = Main.ds.Tables["Экспонат"].Rows[n]["Century_of_creation"].ToString();
            Year_of_acquisition.Text = Main.ds.Tables["Экспонат"].Rows[n]["Year_of_acquisition"].ToString();
            Insurance_price.Text = Main.ds.Tables["Экспонат"].Rows[n]["Insurance_price"].ToString();
            if (Main.ds.Tables["Экспонат"].Rows[n]["Type_ID"] != DBNull.Value)
            {
                string content = Main.ds.Tables["Экспонат"].Rows[n]["Type_ID"].ToString();
                Type_ID.SelectedValue = content;
            }
            if (Main.ds.Tables["Экспонат"].Rows[n]["Author_ID"] != DBNull.Value)
            {
                string content = Main.ds.Tables["Экспонат"].Rows[n]["Author_ID"].ToString();
                Author_ID.SelectedValue = content;
            }
        }

        private void FieldForm_Clear()
        {
            id.Text = "0";
            name.Text = "";
            Century_of_creation.Text = "";
            Year_of_acquisition.Text = "";
            Insurance_price.Text = "";
        }

        private void tabPage1_Enter(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Exhibits";
            if (Main.user["Museum_ID"] != null && !string.IsNullOrEmpty(Main.user["Museum_ID"].ToString()))
            {
                sql += " WHERE Museum_ID = " + Main.user["Museum_ID"].ToString();
            }

            Main.Table_Fill("Экспонат", sql);



            Main.Table_Fill("ТипыЭкспонатов", "Select * from Exhibit_Types");
            Type_ID.DataSource = Main.ds.Tables["ТипыЭкспонатов"];
            Type_ID.DisplayMember = "name";
            Type_ID.ValueMember = "id";

            
            Main.Table_Fill("Авторы", "Select * from Authors");

            Author_ID.DataSource = Main.ds.Tables["Авторы"];
            Author_ID.DisplayMember = "Full_name";
            Author_ID.ValueMember = "id";


            if (Main.ds.Tables["Экспонат"].Rows.Count > n && Main.ds.Tables["Авторы"].Rows.Count > n && Main.ds.Tables["ТипыЭкспонатов"].Rows.Count > n)
            {
                FieldForm_Fill();
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (n < Main.ds.Tables["Экспонат"].Rows.Count) n++;
            if (Main.ds.Tables["Экспонат"].Rows.Count > n)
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
            n = Main.ds.Tables["Экспонат"].Rows.Count;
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
            if (Main.ds.Tables["Экспонат"].Rows.Count > 0)
            {
                n = 0; FieldForm_Fill();
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
  
            string sql;
            if (n < Main.ds.Tables["Экспонат"].Rows.Count)
            {
                sql = "Update Exhibits set name = '" + name.Text.ToString()
                    + "' , Century_of_creation = '" + Century_of_creation.Text.ToString()
                    + "' , Year_of_acquisition = '" + Year_of_acquisition.Text.ToString()
                    + "' , Insurance_price = '" + Insurance_price.Text.ToString()
                    + "' , Type_ID = '" + Type_ID.SelectedValue.ToString()
                    + "' , Museum_ID = '" + Main.user["Museum_ID"]
                    + "' , Author_ID = '" + Author_ID.SelectedValue.ToString()
                    + "' where id= '" + id.Text+ "'";
                if (!Main.Modification_Execute(sql))
                    return;

                Main.Table_Fill("Экспонат", "SELECT * FROM Exhibits");
                if (Main.ds.Tables["Экспонат"].Rows.Count > n)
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
                sql = "Insert into Exhibits (name , Century_of_creation, Year_of_acquisition, Insurance_price, Type_ID, Museum_ID, Author_ID) " +
                    "values('"  + name.Text.ToString()
                    + "' , '" + Century_of_creation.Text.ToString()
                    + "' , '" + Year_of_acquisition.Text.ToString()
                    + "' , '" + Insurance_price.Text.ToString()
                    + "' , '" + Type_ID.SelectedValue.ToString() 
                    + "' , '" + Main.user["Museum_ID"]
                    + "' , '" + Author_ID.SelectedValue.ToString() + "')";
                if (!Main.Modification_Execute(sql))
                    return;
                id.Enabled = false;

                 Main.Table_Fill("Экспонат", "SELECT * FROM Exhibits");
                if (Main.ds.Tables["Экспонат"].Rows.Count > n)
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
            string caption = "Удаление Экспонат";
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            DialogResult result = MessageBox.Show(message, caption, buttons);
            if (result == DialogResult.No) { return; }

    
            string sql = "Delete from Exhibits where id= '" + id.Text + "';";
            Main.Modification_Execute(sql);

            Main.ds.Tables["Экспонат"].Rows.RemoveAt(n);

            if (Main.ds.Tables["Экспонат"].Rows.Count > n)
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
