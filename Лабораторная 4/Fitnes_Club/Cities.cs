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
    public partial class Cities : Form
    {
        public Cities()
        {
            InitializeComponent();
        }

        public static int n = 0;


        private void FieldForm_Fill()
        {
            id.Text = Main.ds.Tables["Города"].Rows[n]["id"].ToString();
            name.Text = Main.ds.Tables["Города"].Rows[n]["name"].ToString();
            if (Main.ds.Tables["Города"].Rows[n]["Country_ID"] != DBNull.Value)
            {
                string content = Main.ds.Tables["Города"].Rows[n]["Country_ID"].ToString();
                Country_ID.SelectedValue = content;
            }
        }

        private void FieldForm_Clear()
        {
            id.Text = "0";
            name.Text = "";
 


        }

        private void tabPage1_Enter(object sender, EventArgs e)
        {



            Main.Table_Fill("Города", "SELECT * FROM Cities");
            Main.Table_Fill("Страны", "SELECT * FROM Countries");
            Country_ID.DataSource = Main.ds.Tables["Страны"];
            Country_ID.DisplayMember = "name";
            Country_ID.ValueMember = "id";
            if (Main.ds.Tables["Города"].Rows.Count > n && Main.ds.Tables["Страны"].Rows.Count > n )
            {
                FieldForm_Fill();
            }
      
            
        }

        private void button2_Click(object sender, EventArgs e)
        {

            if (n < Main.ds.Tables["Города"].Rows.Count) n++;
            if (Main.ds.Tables["Города"].Rows.Count > n)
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
            n = Main.ds.Tables["Города"].Rows.Count;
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
            if (Main.ds.Tables["Города"].Rows.Count > 0)
            {
                n = 0; FieldForm_Fill();
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
  
            string sql;
            if (n < Main.ds.Tables["Города"].Rows.Count)
            {
                sql = "Update Cities set "
                    +  "name = '" + name.Text.ToString()
                    + "' , Country_ID = '" + Country_ID.SelectedValue.ToString()
        
                    + "' where id= '" + id.Text+ "'";
                if (!Main.Modification_Execute(sql))
                    return;

                Main.Table_Fill("Города", "SELECT * FROM Cities");
                if (Main.ds.Tables["Города"].Rows.Count > n)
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
                sql = "Insert into Cities (name, Country_ID) " +
                    "values('"  
                    + name.Text.ToString() + "','"
                    + Country_ID.SelectedValue.ToString() +
                    "');";
                if (!Main.Modification_Execute(sql))
                    return;
                id.Enabled = false;

                 Main.Table_Fill("Города", "SELECT * FROM Cities");
                if (Main.ds.Tables["Города"].Rows.Count > n)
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
            string caption = "Удаление Города";
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            DialogResult result = MessageBox.Show(message, caption, buttons);
            if (result == DialogResult.No) { return; }

    
            string sql = "Delete from Cities where id= '" + id.Text + "';";
            Main.Modification_Execute(sql);

            Main.ds.Tables["Города"].Rows.RemoveAt(n);

            if (Main.ds.Tables["Города"].Rows.Count > n)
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
