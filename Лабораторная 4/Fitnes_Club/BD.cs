using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace Museum
{
    public partial class BD : Form
    {
        public BD()
        {
            InitializeComponent();
        }

        
        private bool load = false;

        private void button1_Click(object sender, EventArgs e)
        {
            while (Main.tabControl1.TabCount > 0)
            Main.tabControl1.TabPages.RemoveAt(Main.tabControl1.TabCount - 1);
            LogIn login = new LogIn();
            Main.tabControl1.Controls.Add(login.tabControl1.TabPages[0]);
        }

        private void showPanel(string userRole)
        {
            if (userRole == "Moderator")
            {
                объектыToolStripMenuItem.Visible = true;
                статистикаToolStripMenuItem.Visible=true;
                label5.Visible=true;
                label5.Text += " " + Main.ds.Tables["Главная"].Rows[0]["Название музея"];
            }
            if (userRole == "Admin")
            {
                типыToolStripMenuItem1.Visible = true;
            }

        }


        private void menuStrip1_Paint(object sender, PaintEventArgs e)
        {

            if (load)
            {
                return;
            }

            string sql = "SELECT \r\n    Exhibitions.Name AS \"Название выставки\",\r\n" +
                         "    Exhibition_Themes.Name AS \"Тема выставки\",\r\n" +
                         "    Cities.Name AS \"Город\",\r\n" +
                         "    Exhibitions.Start_date AS \"Дата начала\",\r\n" +
                         "    Exhibitions.End_date AS \"Дата окончания\",\r\n" +
                         "    Exhibition_Halls.Name AS \"Название зала\",\r\n" +
                         "    Museums.Name AS \"Название музея\"\r\nFROM \r\n" +
                         "    Exhibitions\r\nJOIN \r\n    Exhibition_Themes ON Exhibitions.Theme_ID = Exhibition_Themes.ID" +
                         "\r\nJOIN \r\n  Cities ON Exhibitions.City_ID = Cities.ID\r\n" +
                         "JOIN \r\n    Exhibition_Halls ON Exhibitions.Hall_ID = Exhibition_Halls.ID\r\n" +
                         "JOIN \r\n    Museums ON Exhibition_Halls.Museum_ID = Museums.ID";

            if (Main.user["Museum_ID"] != null && !string.IsNullOrEmpty(Main.user["Museum_ID"].ToString()))
            {
                sql += " WHERE Museums.ID = " + Main.user["Museum_ID"].ToString();
            }


            Main.Table_Fill("Главная", sql);
            
            dataGridView1.DataSource = Main.ds.Tables["Главная"].DefaultView;
            dataGridView1.BackgroundColor = SystemColors.Control;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.CurrentCell = null;
            dataGridView1.ScrollBars = ScrollBars.Both;


            foreach (DataGridViewColumn column in dataGridView1.Columns)
            {
                if (column.Index != 0)
                {
                    column.ReadOnly = true;
                }
            }


            Main.Table_Fill("Музеи", "Select * from Museums;");
            Museum.DataSource = Main.ds.Tables["Музеи"];
            Museum.DisplayMember = "name";
            Museum.ValueMember = "id";
            DataRow emptyRow = Main.ds.Tables["Музеи"].NewRow();
            emptyRow["id"] = DBNull.Value;
            emptyRow["name"] = string.Empty;
            Main.ds.Tables["Музеи"].Rows.InsertAt(emptyRow, 0);

            // Обновление источника данных ComboBox
            Museum.DataSource = Main.ds.Tables["Музеи"];
            Museum.SelectedValue = 0;

            Main.Table_Fill("Темы", "Select * from Exhibition_Themes;");
            Exhibition_Themes.DataSource = Main.ds.Tables["Темы"];
            Exhibition_Themes.DisplayMember = "name";
            Exhibition_Themes.ValueMember = "id";
            emptyRow = Main.ds.Tables["Темы"].NewRow();
            emptyRow["id"] = DBNull.Value;
            emptyRow["name"] = string.Empty;
            Main.ds.Tables["Темы"].Rows.InsertAt(emptyRow, 0);

            // Обновление источника данных ComboBox
            Exhibition_Themes.DataSource = Main.ds.Tables["Темы"];
            Exhibition_Themes.SelectedValue = 0;

            Main.Table_Fill("Города", "Select * from Cities;");
            Cities.DataSource = Main.ds.Tables["Города"];
            Cities.DisplayMember = "name";
            Cities.ValueMember = "id";
            emptyRow = Main.ds.Tables["Города"].NewRow();
            emptyRow["id"] = DBNull.Value;
            emptyRow["name"] = string.Empty;
            Main.ds.Tables["Города"].Rows.InsertAt(emptyRow, 0);

            // Обновление источника данных ComboBox
            Cities.DataSource = Main.ds.Tables["Города"];
            Cities.SelectedValue = 0;

            label1.Text = "Здравствуй, " + Main.user["Username"].ToString();
            showPanel(Main.user["Role"].ToString());
            load = true;
        }


        private void типВыставиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Exhibition_Themes control = new Exhibition_Themes();
            Main.tabControl1.Controls.Add(control.tabControl1.TabPages[0]);
            Main.tabControl1.SelectedIndex = Main.tabControl1.TabCount - 1;
        }

        private void типЭкспанатаToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Exhibit_Types control = new Exhibit_Types();
            Main.tabControl1.Controls.Add(control.tabControl1.TabPages[0]);
            Main.tabControl1.SelectedIndex = Main.tabControl1.TabCount - 1;
        }

        private void выставкиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Exhibitions control = new Exhibitions();
            Main.tabControl1.Controls.Add(control.tabControl1.TabPages[0]);
            Main.tabControl1.SelectedIndex = Main.tabControl1.TabCount - 1;
        }

        private void экспанатыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Exhibits control = new Exhibits();
            Main.tabControl1.Controls.Add(control.tabControl1.TabPages[0]);
            Main.tabControl1.SelectedIndex = Main.tabControl1.TabCount - 1;
        }

        private void залыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Exhibition_Halls control = new Exhibition_Halls();
            Main.tabControl1.Controls.Add(control.tabControl1.TabPages[0]);
            Main.tabControl1.SelectedIndex = Main.tabControl1.TabCount - 1;
        }

        private void городаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cities control = new Cities();
            Main.tabControl1.Controls.Add(control.tabControl1.TabPages[0]);
            Main.tabControl1.SelectedIndex = Main.tabControl1.TabCount - 1;
        }

        private void страныToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Countries control = new Countries();
            Main.tabControl1.Controls.Add(control.tabControl1.TabPages[0]);
            Main.tabControl1.SelectedIndex = Main.tabControl1.TabCount - 1;
        }

        private void авторыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Authors control = new Authors();
            Main.tabControl1.Controls.Add(control.tabControl1.TabPages[0]);
            Main.tabControl1.SelectedIndex = Main.tabControl1.TabCount - 1;
        }
        

        private void button2_Click_1(object sender, EventArgs e)
        {
            object exhibition_themes = Exhibition_Themes.SelectedValue;
            object citi = Cities.SelectedValue;
            object museum = Museum.SelectedValue;


            string sql = "SELECT \r\n    Exhibitions.Name AS \"Название выставки\",\r\n" +
                         "    Exhibition_Themes.Name AS \"Тема выставки\",\r\n" +
                         "    Cities.Name AS \"Город\",\r\n" +
                         "    Exhibitions.Start_date AS \"Дата начала\",\r\n" +
                         "    Exhibitions.End_date AS \"Дата окончания\",\r\n" +
                         "    Exhibition_Halls.Name AS \"Название зала\",\r\n" +
                         "    Museums.Name AS \"Название музея\"\r\nFROM \r\n" +
                         "    Exhibitions\r\nJOIN \r\n    Exhibition_Themes ON Exhibitions.Theme_ID = Exhibition_Themes.ID" +
                         "\r\nJOIN \r\n  Cities ON Exhibitions.City_ID = Cities.ID\r\n" +
                         "JOIN \r\n    Exhibition_Halls ON Exhibitions.Hall_ID = Exhibition_Halls.ID\r\n" +
                         "JOIN \r\n    Museums ON Exhibition_Halls.Museum_ID = Museums.ID ";


            bool hasWhereClause = false;

            if (exhibition_themes != null && !string.IsNullOrEmpty(exhibition_themes.ToString()))
            {
                sql += " WHERE Exhibitions.Theme_ID = " + exhibition_themes.ToString();
                hasWhereClause = true;
            }

            if (citi != null && !string.IsNullOrEmpty(citi.ToString()))
            {
                sql += hasWhereClause ? " AND" : " WHERE";
                sql += " Exhibitions.City_ID = " + citi.ToString();
                hasWhereClause = true;
            }

            if (museum != null && !string.IsNullOrEmpty(museum.ToString()))
            {
                sql += hasWhereClause ? " AND" : " WHERE";
                sql += " Museums.ID =" + museum.ToString();
            }

            if (checkBox1.Checked)
            {
                sql += hasWhereClause ? " AND" : " WHERE";
                sql += " Exhibitions.Start_date > '" + DateTime.Now + "' ";
            }

            sql += ";";

            Main.Table_Fill("Главная", sql);
            dataGridView1.DataSource = Main.ds.Tables["Главная"].DefaultView;
            dataGridView1.BackgroundColor = SystemColors.Control;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.CurrentCell = null;
            foreach (DataGridViewColumn column in dataGridView1.Columns)
            {
                if (column.Index != 0)
                {
                    column.ReadOnly = true;
                }
            }

            foreach (DataGridViewColumn column in dataGridView1.Columns)
            {
                if (column.Index != 0)
                {
                    column.ReadOnly = true;
                }
            }
        }

        private void музеиToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Museums control = new Museums();
            Main.tabControl1.Controls.Add(control.tabControl1.TabPages[0]);
            Main.tabControl1.SelectedIndex = Main.tabControl1.TabCount - 1;
        }

        private void SohwQuery()
        {
            groupBox1.Visible = false;
            dataGridView1.Height = 318;
            dataGridView1.Location = groupBox1.Location;
            button3.Visible = true;
        }

        private void самыйСтарыйМузеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SohwQuery();

            string sql = "select * from GetOldestMuseum();";

            Main.Table_Fill("Запрос2", sql);
            dataGridView1.DataSource = Main.ds.Tables["Запрос2"].DefaultView;
            dataGridView1.BackgroundColor = SystemColors.Control;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.CurrentCell = null;
            foreach (DataGridViewColumn column in dataGridView1.Columns)
            {
                if (column.Index != 0)
                {
                    column.ReadOnly = true;
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            groupBox1.Visible = true;
            dataGridView1.Height -= groupBox1.Height;
            dataGridView1.Location = new Point(44, 164);
            button3.Visible = false;

            dataGridView1.DataSource = Main.ds.Tables["Главная"].DefaultView;
            dataGridView1.BackgroundColor = SystemColors.Control;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.CurrentCell = null;
            dataGridView1.ScrollBars = ScrollBars.Horizontal;


            foreach (DataGridViewColumn column in dataGridView1.Columns)
            {
                if (column.Index != 0)
                {
                    column.ReadOnly = true;
                }
            }

        }

        private void самыеСтарыеЭкспонатыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SohwQuery();


            string sql = "select * from GetOldestExhibit();";

            Main.Table_Fill("Запрос1", sql);
            dataGridView1.DataSource = Main.ds.Tables["Запрос1"].DefaultView;
            dataGridView1.BackgroundColor = SystemColors.Control;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.CurrentCell = null;
            foreach (DataGridViewColumn column in dataGridView1.Columns)
            {
                if (column.Index != 0)
                {
                    column.ReadOnly = true;
                }
            }
        }

        private void самыйДорогиеЭкспанатыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SohwQuery();

           

            string sql = "select* from GetMostExpensiveExhibits();";

            Main.Table_Fill("Запрос3", sql);
            dataGridView1.DataSource = Main.ds.Tables["Запрос3"].DefaultView;
            dataGridView1.BackgroundColor = SystemColors.Control;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.CurrentCell = null;
            foreach (DataGridViewColumn column in dataGridView1.Columns)
            {
                if (column.Index != 0)
                {
                    column.ReadOnly = true;
                }
            }

        }

        private void самыеПосещаемыеВыставкиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SohwQuery();

            

            string sql = "select* from GetMostVisitedExhibitions();";

            Main.Table_Fill("Запрос4", sql);
            dataGridView1.DataSource = Main.ds.Tables["Запрос4"].DefaultView;
            dataGridView1.BackgroundColor = SystemColors.Control;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.CurrentCell = null;
            foreach (DataGridViewColumn column in dataGridView1.Columns)
            {
                if (column.Index != 0)
                {
                    column.ReadOnly = true;
                }
            }
        }

        private void самыеПопулярныеТемыВыставокToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SohwQuery();

            string sql = "SELECT * FROM GetMostPopularExhibitionThemes();";

            Main.Table_Fill("Запрос5", sql);
            dataGridView1.DataSource = Main.ds.Tables["Запрос5"].DefaultView;
            dataGridView1.BackgroundColor = SystemColors.Control;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.CurrentCell = null;
            foreach (DataGridViewColumn column in dataGridView1.Columns)
            {
                if (column.Index != 0)
                {
                    column.ReadOnly = true;
                }
            }
        }

     
    }
}