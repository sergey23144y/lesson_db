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
    public partial class Exhibition_Halls : Form
    {
        public Exhibition_Halls()
        {
            InitializeComponent();
        }

        public static int n = 0;


        private void FieldForm_Fill()
        {
            id.Text = Main.ds.Tables["Залы"].Rows[n]["id"].ToString();
            name.Text = Main.ds.Tables["Залы"].Rows[n]["name"].ToString();
            Capacity.Text = Main.ds.Tables["Залы"].Rows[n]["Capacity"].ToString();
            if (Main.ds.Tables["Залы"].Rows[n]["Museum_ID"] != DBNull.Value)
            {
                string content = Main.ds.Tables["Залы"].Rows[n]["Museum_ID"].ToString();
                Museum_ID.SelectedValue = content;
            }
        }

        private void FieldForm_Clear()
        {
            id.Text = "";
            name.Text = "";
            Capacity.Text = "";
 


        }

        private void tabPage1_Enter(object sender, EventArgs e)
        {

            Main.Table_Fill("Залы", "SELECT * FROM Exhibition_Halls");
            Main.Table_Fill("Музеи", "SELECT * FROM Museums");
            Museum_ID.DataSource = Main.ds.Tables["Музеи"];
            Museum_ID.DisplayMember = "name";
            Museum_ID.ValueMember = "id";
            if (Main.ds.Tables["Музеи"].Rows.Count > n && Main.ds.Tables["Залы"].Rows.Count > n)
            {
                FieldForm_Fill();
            }
      
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (n < Main.ds.Tables["Залы"].Rows.Count) n++;
            if (Main.ds.Tables["Залы"].Rows.Count > n)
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
            n = Main.ds.Tables["Залы"].Rows.Count;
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
            if (Main.ds.Tables["Залы"].Rows.Count > 0)
            {
                n = 0; FieldForm_Fill();
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
  
            string sql;
            if (n < Main.ds.Tables["Залы"].Rows.Count)
            {
                sql = "Update Exhibition_Halls set"
                    + " name = '" + name.Text.ToString()
                    + "', Capacity = '" + Capacity.Text.ToString()
                    + "', Museum_ID = '" + Museum_ID.SelectedValue.ToString()
                    + "' where id= '" + id.Text+ "'";
                if (!Main.Modification_Execute(sql))
                    return;

                Main.Table_Fill("Залы", "SELECT * FROM Exhibition_Halls");
                if (Main.ds.Tables["Залы"].Rows.Count > n)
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
                sql = "Insert into Exhibition_Halls (name, Capacity, Museum_ID ) " +
                    "values('"  + name.Text.ToString() + "','"
                    + Capacity.Text.ToString() + "','"
                    + Museum_ID.SelectedValue.ToString()
                    + "');";
                if (!Main.Modification_Execute(sql))
                    return;
                id.Enabled = false;

                 Main.Table_Fill("Залы", "SELECT * FROM Exhibition_Halls");
                if (Main.ds.Tables["Залы"].Rows.Count > n)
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
            string caption = "Удаление Залы";
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            DialogResult result = MessageBox.Show(message, caption, buttons);
            if (result == DialogResult.No) { return; }

    
            string sql = "Delete from Exhibition_Halls where id= '" + id.Text + "';";
            Main.Modification_Execute(sql);

            Main.ds.Tables["Залы"].Rows.RemoveAt(n);

            if (Main.ds.Tables["Залы"].Rows.Count > n)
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
