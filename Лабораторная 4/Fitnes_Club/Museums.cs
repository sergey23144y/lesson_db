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
    public partial class Museums : Form
    {
        public Museums()
        {
            InitializeComponent();
        }

        public static int n = 0;

   
        private void FieldForm_Fill()
        {
            id.Text = Main.ds.Tables["Музеи"].Rows[n]["id"].ToString();
            title.Text = Main.ds.Tables["Музеи"].Rows[n]["name"].ToString();
            year_of_establishment.Text = Main.ds.Tables["Музеи"].Rows[n]["Year_of_establishment"].ToString();
            phone.Text = Main.ds.Tables["Музеи"].Rows[n]["Phone"].ToString();
            if (Main.ds.Tables["Музеи"].Rows[n]["City_ID"] != DBNull.Value)
            {
                string сityId = Main.ds.Tables["Музеи"].Rows[n]["City_ID"].ToString();
                сity.SelectedValue = сityId;
            }

            id.Enabled = false;
        }

        private void FieldForm_Clear()
        {
            id.Text = "0";
            title.Text = "";
            year_of_establishment.Text = "";
            phone.Text = "";
            

            id.Enabled = false;
            id.Focus();
        }

        private void tabPage1_Enter(object sender, EventArgs e)
        {
            Main.Table_Fill("Музеи", "Select * from museums");

      

            if (Main.ds.Tables["Музеи"].Rows.Count > n)
            {
                FieldForm_Fill();
            }


            Main.Table_Fill("Города", "Select * from Cities");

            сity.DataSource = Main.ds.Tables["Города"];
            сity.DisplayMember = "name";
            сity.ValueMember = "id";

            if (Main.ds.Tables["Города"].Rows.Count > n)
            {
                FieldForm_Fill();
            }

       


        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (n < Main.ds.Tables["Музеи"].Rows.Count) n++;
            if (Main.ds.Tables["Музеи"].Rows.Count > n)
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
            n = Main.ds.Tables["Музеи"].Rows.Count;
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
            if (Main.ds.Tables["Музеи"].Rows.Count > 0)
            {
                n = 0; FieldForm_Fill();
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string sql;
            if (n < Main.ds.Tables["Музеи"].Rows.Count)
            {
                sql = "Update Museums set \"name\" = '" + title.Text + 
                    "' ,\"year_of_establishment\" = '" + year_of_establishment.Text +
                    "' ,\"city_id\" = '" + сity.SelectedValue.ToString() +
                    "' ,\"phone\" = '" + phone.Text + 
                    "' where id= '" + id.Text + "';";
                if (!Main.Modification_Execute(sql))
                    return;

                Main.ds.Tables["Музеи"].Rows[n].ItemArray = new object[] { id.Text, title.Text, сity.SelectedValue.ToString(), year_of_establishment.Text, phone.Text };
                string message = "Изменение прошло успешно";
                string caption = "Изменение";
                MessageBoxButtons buttons = MessageBoxButtons.OK;
                DialogResult result = MessageBox.Show(message, caption, buttons);
            }
            else
            {
                sql = "Insert into Museums (\"name\", \"year_of_establishment\", \"city_id\", \"phone\") " +
                    "values('" + title.Text + "' , '" + year_of_establishment.Text + "' , '"  + сity.SelectedValue.ToString() + "' , '" + phone.Text + "')";
                if (!Main.Modification_Execute(sql))
                    return;
                id.Enabled = false;

                Main.ds.Tables["Музеи"].Rows.Add(new object[] { id.Text, title.Text });
                string message = "Сохранение прошло успешно";
                string caption = "Сохранение";
                MessageBoxButtons buttons = MessageBoxButtons.OK;
                DialogResult result = MessageBox.Show(message, caption, buttons);
                Main.Table_Fill("Музеи", "Select * from Museums order by id");


                if (Main.ds.Tables["Музеи"].Rows.Count > n)
                {
                    FieldForm_Fill();
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string message = "Вы точно хотите удалить из справочника квалификацию с кодом " + id.Text + "?";
            string caption = "Удаление абонемента";
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            DialogResult result = MessageBox.Show(message, caption, buttons);
            if (result == DialogResult.No) { return; }


            string sql = "Delete from museums where id='" + id.Text + "'";
            Main.Modification_Execute(sql);

            Main.ds.Tables["Музеи"].Rows.RemoveAt(n);

            if (Main.ds.Tables["Музеи"].Rows.Count > n)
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
