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
    public partial class Exhibit_Types : Form
    {
        public Exhibit_Types()
        {
            InitializeComponent();
        }

        public static int n = 0;


        private void FieldForm_Fill()
        {
            id.Text = Main.ds.Tables["ТипЭкспаната"].Rows[n]["id"].ToString();
            name.Text = Main.ds.Tables["ТипЭкспаната"].Rows[n]["name"].ToString();
            Description.Text = Main.ds.Tables["ТипЭкспаната"].Rows[n]["Description"].ToString();
            
        }

        private void FieldForm_Clear()
        {
            id.Text = "";
            name.Text = "";
            Description.Text = "";
 


        }

        private void tabPage1_Enter(object sender, EventArgs e)
        {



            Main.Table_Fill("ТипЭкспаната", "SELECT * FROM Exhibit_Types");

            if (Main.ds.Tables["ТипЭкспаната"].Rows.Count > n)
            {
                FieldForm_Fill();
            }
      
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (n < Main.ds.Tables["ТипЭкспаната"].Rows.Count) n++;
            if (Main.ds.Tables["ТипЭкспаната"].Rows.Count > n)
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
            n = Main.ds.Tables["ТипЭкспаната"].Rows.Count;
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
            if (Main.ds.Tables["ТипЭкспаната"].Rows.Count > 0)
            {
                n = 0; FieldForm_Fill();
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
  
            string sql;
            if (n < Main.ds.Tables["ТипЭкспаната"].Rows.Count)
            {
                sql = "Update Exhibit_Types set " +
                    "name = '" + name.Text.ToString() +
                    "', Description = '" + Description.Text.ToString()  
                    + "' where id= '" + id.Text+ "';";
                if (!Main.Modification_Execute(sql))
                    return;

                Main.Table_Fill("ТипЭкспаната", "SELECT * FROM Exhibit_Types");
                if (Main.ds.Tables["ТипЭкспаната"].Rows.Count > n)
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
                sql = "Insert into Exhibit_Types (name , Description) " +
                    "values('"  + name.Text.ToString()+ 
                    "', '"+ Description.Text.ToString() + "');";
                if (!Main.Modification_Execute(sql))
                    return;
                id.Enabled = false;

                 Main.Table_Fill("ТипЭкспаната", "SELECT * FROM Exhibit_Types");
                if (Main.ds.Tables["ТипЭкспаната"].Rows.Count > n)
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
            string caption = "Удаление ТипЭкспаната";
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            DialogResult result = MessageBox.Show(message, caption, buttons);
            if (result == DialogResult.No) { return; }

    
            string sql = "Delete from Exhibit_Types where id= '" + id.Text + "';";
            Main.Modification_Execute(sql);

            Main.ds.Tables["ТипЭкспаната"].Rows.RemoveAt(n);

            if (Main.ds.Tables["ТипЭкспаната"].Rows.Count > n)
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
