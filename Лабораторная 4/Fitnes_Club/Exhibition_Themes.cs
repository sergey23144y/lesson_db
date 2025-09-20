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
    public partial class Exhibition_Themes : Form
    {
        public Exhibition_Themes()
        {
            InitializeComponent();
        }

        public static int n = 0;


        private void FieldForm_Fill()
        {
            id.Text = Main.ds.Tables["ТипВыставки"].Rows[n]["id"].ToString();
            name.Text = Main.ds.Tables["ТипВыставки"].Rows[n]["name"].ToString();
            
        }

        private void FieldForm_Clear()
        {
            id.Text = "0";
            name.Text = "";
 


        }

        private void tabPage1_Enter(object sender, EventArgs e)
        {



            Main.Table_Fill("ТипВыставки", "SELECT * FROM Exhibition_Themes");

            if (Main.ds.Tables["ТипВыставки"].Rows.Count > n)
            {
                FieldForm_Fill();
            }
      
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (n < Main.ds.Tables["ТипВыставки"].Rows.Count) n++;
            if (Main.ds.Tables["ТипВыставки"].Rows.Count > n)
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
            n = Main.ds.Tables["ТипВыставки"].Rows.Count;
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
            if (Main.ds.Tables["ТипВыставки"].Rows.Count > 0)
            {
                n = 0; FieldForm_Fill();
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
  
            string sql;
            if (n < Main.ds.Tables["ТипВыставки"].Rows.Count)
            {
                sql = "Update Exhibition_Themes set name = '" + name.Text.ToString()
                    + "' where id= '" + id.Text+ "'";
                if (!Main.Modification_Execute(sql))
                    return;

                Main.Table_Fill("ТипВыставки", "SELECT * FROM Exhibition_Themes");
                if (Main.ds.Tables["ТипВыставки"].Rows.Count > n)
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
                sql = "Insert into Exhibition_Themes (name) " +
                    "values('"  + name.Text.ToString() + "');";
                if (!Main.Modification_Execute(sql))
                    return;
                id.Enabled = false;

                 Main.Table_Fill("ТипВыставки", "SELECT * FROM Exhibition_Themes");
                if (Main.ds.Tables["ТипВыставки"].Rows.Count > n)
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
            string message = "Вы точно хотите удалить из справочника Тип Выставки с кодом " + id.Text + "?";
            string caption = "Удаление ТипВыставки";
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            DialogResult result = MessageBox.Show(message, caption, buttons);
            if (result == DialogResult.No) { return; }

    
            string sql = "Delete from Exhibition_Themes where id= '" + id.Text + "';";
            Main.Modification_Execute(sql);

            Main.ds.Tables["ТипВыставки"].Rows.RemoveAt(n);

            if (Main.ds.Tables["ТипВыставки"].Rows.Count > n)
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
