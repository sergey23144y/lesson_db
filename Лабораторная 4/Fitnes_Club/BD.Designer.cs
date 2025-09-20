using System.Windows.Forms;

namespace Museum
{
    partial class BD
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.label5 = new System.Windows.Forms.Label();
            this.button3 = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.Museum = new System.Windows.Forms.ComboBox();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.Cities = new System.Windows.Forms.ComboBox();
            this.Exhibition_Themes = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.топыToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.самыйСтарыйМузеToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.самыеСтарыеЭкспонатыToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.объектыToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.выставкиToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.экспанатыToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.типыToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.типВыставиToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.типЭкспанатаToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.авторыToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.страныToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.городаToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.залыToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.музеиToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.статистикаToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.самыйДорогиеЭкспанатыToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.самыеПосещаемыеВыставкиToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.самыеПопулярныеТемыВыставокToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.типыToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.типЭкспанатаToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Location = new System.Drawing.Point(1, 2);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(938, 433);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.label5);
            this.tabPage1.Controls.Add(this.button3);
            this.tabPage1.Controls.Add(this.groupBox1);
            this.tabPage1.Controls.Add(this.dataGridView1);
            this.tabPage1.Controls.Add(this.button1);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Controls.Add(this.menuStrip1);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(930, 407);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Работа с базой данных";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.DodgerBlue;
            this.label5.Location = new System.Drawing.Point(439, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(45, 13);
            this.label5.TabIndex = 6;
            this.label5.Text = "Музей: ";
            this.label5.Visible = false;
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(770, 29);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(75, 23);
            this.button3.TabIndex = 5;
            this.button3.Text = "Вернуть назад";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Visible = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.Museum);
            this.groupBox1.Controls.Add(this.checkBox1);
            this.groupBox1.Controls.Add(this.Cities);
            this.groupBox1.Controls.Add(this.Exhibition_Themes);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.button2);
            this.groupBox1.Location = new System.Drawing.Point(44, 58);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(656, 85);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Фильтрация ";
            // 
            // Museum
            // 
            this.Museum.FormattingEnabled = true;
            this.Museum.Location = new System.Drawing.Point(20, 43);
            this.Museum.Name = "Museum";
            this.Museum.Size = new System.Drawing.Size(94, 21);
            this.Museum.TabIndex = 60;
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.checkBox1.Location = new System.Drawing.Point(414, 41);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(137, 21);
            this.checkBox1.TabIndex = 59;
            this.checkBox1.Text = "Не состоявшиеся";
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // Cities
            // 
            this.Cities.FormattingEnabled = true;
            this.Cities.Location = new System.Drawing.Point(301, 43);
            this.Cities.Name = "Cities";
            this.Cities.Size = new System.Drawing.Size(94, 21);
            this.Cities.TabIndex = 58;
            // 
            // Exhibition_Themes
            // 
            this.Exhibition_Themes.FormattingEnabled = true;
            this.Exhibition_Themes.Location = new System.Drawing.Point(158, 43);
            this.Exhibition_Themes.Name = "Exhibition_Themes";
            this.Exhibition_Themes.Size = new System.Drawing.Size(94, 21);
            this.Exhibition_Themes.TabIndex = 57;
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label4.Location = new System.Drawing.Point(301, 20);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(94, 17);
            this.label4.TabIndex = 5;
            this.label4.Text = "Город";
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(158, 20);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(94, 17);
            this.label3.TabIndex = 3;
            this.label3.Text = "Тема выставки";
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(20, 20);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(94, 17);
            this.label2.TabIndex = 1;
            this.label2.Text = "Название музея";
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(577, 35);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(58, 29);
            this.button2.TabIndex = 0;
            this.button2.Text = "Поиск";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click_1);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToResizeColumns = false;
            this.dataGridView1.AllowUserToResizeRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(44, 164);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(858, 212);
            this.dataGridView1.TabIndex = 3;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(851, 29);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 2;
            this.button1.Text = "Выйти";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(695, 3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(83, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Здравствуйте, ";
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.топыToolStripMenuItem,
            this.объектыToolStripMenuItem,
            this.типыToolStripMenuItem1,
            this.статистикаToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(3, 3);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(4, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(924, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            this.menuStrip1.Paint += new System.Windows.Forms.PaintEventHandler(this.menuStrip1_Paint);
            // 
            // топыToolStripMenuItem
            // 
            this.топыToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.самыйСтарыйМузеToolStripMenuItem,
            this.самыеСтарыеЭкспонатыToolStripMenuItem});
            this.топыToolStripMenuItem.Name = "топыToolStripMenuItem";
            this.топыToolStripMenuItem.Size = new System.Drawing.Size(48, 20);
            this.топыToolStripMenuItem.Text = "Топы";
            // 
            // самыйСтарыйМузеToolStripMenuItem
            // 
            this.самыйСтарыйМузеToolStripMenuItem.Name = "самыйСтарыйМузеToolStripMenuItem";
            this.самыйСтарыйМузеToolStripMenuItem.Size = new System.Drawing.Size(216, 22);
            this.самыйСтарыйМузеToolStripMenuItem.Text = "Самые старые музеи";
            this.самыйСтарыйМузеToolStripMenuItem.Click += new System.EventHandler(this.самыйСтарыйМузеToolStripMenuItem_Click);
            // 
            // самыеСтарыеЭкспонатыToolStripMenuItem
            // 
            this.самыеСтарыеЭкспонатыToolStripMenuItem.Name = "самыеСтарыеЭкспонатыToolStripMenuItem";
            this.самыеСтарыеЭкспонатыToolStripMenuItem.Size = new System.Drawing.Size(216, 22);
            this.самыеСтарыеЭкспонатыToolStripMenuItem.Text = "Самые старые экспонаты";
            this.самыеСтарыеЭкспонатыToolStripMenuItem.Click += new System.EventHandler(this.самыеСтарыеЭкспонатыToolStripMenuItem_Click);
            // 
            // объектыToolStripMenuItem
            // 
            this.объектыToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.выставкиToolStripMenuItem,
            this.экспанатыToolStripMenuItem});
            this.объектыToolStripMenuItem.Name = "объектыToolStripMenuItem";
            this.объектыToolStripMenuItem.Size = new System.Drawing.Size(68, 20);
            this.объектыToolStripMenuItem.Text = "Объекты";
            this.объектыToolStripMenuItem.Visible = false;
            // 
            // выставкиToolStripMenuItem
            // 
            this.выставкиToolStripMenuItem.Name = "выставкиToolStripMenuItem";
            this.выставкиToolStripMenuItem.Size = new System.Drawing.Size(133, 22);
            this.выставкиToolStripMenuItem.Text = "Выставки";
            this.выставкиToolStripMenuItem.Click += new System.EventHandler(this.выставкиToolStripMenuItem_Click);
            // 
            // экспанатыToolStripMenuItem
            // 
            this.экспанатыToolStripMenuItem.Name = "экспанатыToolStripMenuItem";
            this.экспанатыToolStripMenuItem.Size = new System.Drawing.Size(133, 22);
            this.экспанатыToolStripMenuItem.Text = "Экспанаты";
            this.экспанатыToolStripMenuItem.Click += new System.EventHandler(this.экспанатыToolStripMenuItem_Click);
            // 
            // типыToolStripMenuItem1
            // 
            this.типыToolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.типВыставиToolStripMenuItem,
            this.типЭкспанатаToolStripMenuItem1,
            this.авторыToolStripMenuItem,
            this.страныToolStripMenuItem,
            this.городаToolStripMenuItem,
            this.залыToolStripMenuItem,
            this.музеиToolStripMenuItem});
            this.типыToolStripMenuItem1.Name = "типыToolStripMenuItem1";
            this.типыToolStripMenuItem1.Size = new System.Drawing.Size(94, 20);
            this.типыToolStripMenuItem1.Text = "Справочники";
            this.типыToolStripMenuItem1.Visible = false;
            // 
            // типВыставиToolStripMenuItem
            // 
            this.типВыставиToolStripMenuItem.Name = "типВыставиToolStripMenuItem";
            this.типВыставиToolStripMenuItem.Size = new System.Drawing.Size(153, 22);
            this.типВыставиToolStripMenuItem.Text = "Тип Выставки";
            this.типВыставиToolStripMenuItem.Click += new System.EventHandler(this.типВыставиToolStripMenuItem_Click);
            // 
            // типЭкспанатаToolStripMenuItem1
            // 
            this.типЭкспанатаToolStripMenuItem1.Name = "типЭкспанатаToolStripMenuItem1";
            this.типЭкспанатаToolStripMenuItem1.Size = new System.Drawing.Size(153, 22);
            this.типЭкспанатаToolStripMenuItem1.Text = "Тип Экспаната";
            this.типЭкспанатаToolStripMenuItem1.Click += new System.EventHandler(this.типЭкспанатаToolStripMenuItem1_Click);
            // 
            // авторыToolStripMenuItem
            // 
            this.авторыToolStripMenuItem.Name = "авторыToolStripMenuItem";
            this.авторыToolStripMenuItem.Size = new System.Drawing.Size(153, 22);
            this.авторыToolStripMenuItem.Text = "Авторы";
            this.авторыToolStripMenuItem.Click += new System.EventHandler(this.авторыToolStripMenuItem_Click);
            // 
            // страныToolStripMenuItem
            // 
            this.страныToolStripMenuItem.Name = "страныToolStripMenuItem";
            this.страныToolStripMenuItem.Size = new System.Drawing.Size(153, 22);
            this.страныToolStripMenuItem.Text = "Страны";
            this.страныToolStripMenuItem.Click += new System.EventHandler(this.страныToolStripMenuItem_Click);
            // 
            // городаToolStripMenuItem
            // 
            this.городаToolStripMenuItem.Name = "городаToolStripMenuItem";
            this.городаToolStripMenuItem.Size = new System.Drawing.Size(153, 22);
            this.городаToolStripMenuItem.Text = "Города";
            this.городаToolStripMenuItem.Click += new System.EventHandler(this.городаToolStripMenuItem_Click);
            // 
            // залыToolStripMenuItem
            // 
            this.залыToolStripMenuItem.Name = "залыToolStripMenuItem";
            this.залыToolStripMenuItem.Size = new System.Drawing.Size(153, 22);
            this.залыToolStripMenuItem.Text = "Залы";
            this.залыToolStripMenuItem.Click += new System.EventHandler(this.залыToolStripMenuItem_Click);
            // 
            // музеиToolStripMenuItem
            // 
            this.музеиToolStripMenuItem.Name = "музеиToolStripMenuItem";
            this.музеиToolStripMenuItem.Size = new System.Drawing.Size(153, 22);
            this.музеиToolStripMenuItem.Text = "Музеи";
            this.музеиToolStripMenuItem.Click += new System.EventHandler(this.музеиToolStripMenuItem_Click_1);
            // 
            // статистикаToolStripMenuItem
            // 
            this.статистикаToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.самыйДорогиеЭкспанатыToolStripMenuItem,
            this.самыеПосещаемыеВыставкиToolStripMenuItem,
            this.самыеПопулярныеТемыВыставокToolStripMenuItem});
            this.статистикаToolStripMenuItem.Name = "статистикаToolStripMenuItem";
            this.статистикаToolStripMenuItem.Size = new System.Drawing.Size(80, 20);
            this.статистикаToolStripMenuItem.Text = "Статистика";
            this.статистикаToolStripMenuItem.Visible = false;
            // 
            // самыйДорогиеЭкспанатыToolStripMenuItem
            // 
            this.самыйДорогиеЭкспанатыToolStripMenuItem.Name = "самыйДорогиеЭкспанатыToolStripMenuItem";
            this.самыйДорогиеЭкспанатыToolStripMenuItem.Size = new System.Drawing.Size(270, 22);
            this.самыйДорогиеЭкспанатыToolStripMenuItem.Text = "Стоимость экспанатов";
            this.самыйДорогиеЭкспанатыToolStripMenuItem.Click += new System.EventHandler(this.самыйДорогиеЭкспанатыToolStripMenuItem_Click);
            // 
            // самыеПосещаемыеВыставкиToolStripMenuItem
            // 
            this.самыеПосещаемыеВыставкиToolStripMenuItem.Name = "самыеПосещаемыеВыставкиToolStripMenuItem";
            this.самыеПосещаемыеВыставкиToolStripMenuItem.Size = new System.Drawing.Size(270, 22);
            this.самыеПосещаемыеВыставкиToolStripMenuItem.Text = "Посещаемость выставок";
            this.самыеПосещаемыеВыставкиToolStripMenuItem.Click += new System.EventHandler(this.самыеПосещаемыеВыставкиToolStripMenuItem_Click);
            // 
            // самыеПопулярныеТемыВыставокToolStripMenuItem
            // 
            this.самыеПопулярныеТемыВыставокToolStripMenuItem.Name = "самыеПопулярныеТемыВыставокToolStripMenuItem";
            this.самыеПопулярныеТемыВыставокToolStripMenuItem.Size = new System.Drawing.Size(270, 22);
            this.самыеПопулярныеТемыВыставокToolStripMenuItem.Text = "Самые популярные темы выставок";
            this.самыеПопулярныеТемыВыставокToolStripMenuItem.Click += new System.EventHandler(this.самыеПопулярныеТемыВыставокToolStripMenuItem_Click);
            // 
            // типыToolStripMenuItem
            // 
            this.типыToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.типЭкспанатаToolStripMenuItem});
            this.типыToolStripMenuItem.Name = "типыToolStripMenuItem";
            this.типыToolStripMenuItem.Size = new System.Drawing.Size(32, 19);
            this.типыToolStripMenuItem.Text = "Типы";
            // 
            // типЭкспанатаToolStripMenuItem
            // 
            this.типЭкспанатаToolStripMenuItem.Name = "типЭкспанатаToolStripMenuItem";
            this.типЭкспанатаToolStripMenuItem.Size = new System.Drawing.Size(153, 22);
            this.типЭкспанатаToolStripMenuItem.Text = "Тип Экспаната";
            // 
            // BD
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(954, 453);
            this.Controls.Add(this.tabControl1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "BD";
            this.Text = "Искусство";
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.ComboBox Museum;

        private System.Windows.Forms.CheckBox checkBox1;

        private System.Windows.Forms.ComboBox Exhibition_Themes;
        private System.Windows.Forms.ComboBox Cities;

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
   
        private System.Windows.Forms.Label label4;

        #endregion
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ToolStripMenuItem объектыToolStripMenuItem;
        private System.Windows.Forms.Button button1;
        public System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.ToolStripMenuItem выставкиToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem экспанатыToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem типыToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem типВыставиToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem типыToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem типЭкспанатаToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem типЭкспанатаToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem авторыToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem страныToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem городаToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem залыToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem топыToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem музеиToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem статистикаToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem самыйСтарыйМузеToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem самыеСтарыеЭкспонатыToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem самыйДорогиеЭкспанатыToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem самыеПосещаемыеВыставкиToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem самыеПопулярныеТемыВыставокToolStripMenuItem;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Label label5;
    }
}