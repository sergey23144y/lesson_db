using System.ComponentModel;

namespace Museum
{
    partial class Registrations
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private IContainer components = null;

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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.registrationsButton = new System.Windows.Forms.Button();
            this.Username = new System.Windows.Forms.TextBox();
            this.Email = new System.Windows.Forms.TextBox();
            this.Password = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.RepeatPassword = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(90, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(200, 49);
            this.label1.TabIndex = 0;
            this.label1.Text = "Регистрация";
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(90, 21);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(200, 49);
            this.label2.TabIndex = 0;
            this.label2.Text = "Регистрация";
            // 
            // registrationsButton
            // 
            this.registrationsButton.Location = new System.Drawing.Point(148, 305);
            this.registrationsButton.Name = "registrationsButton";
            this.registrationsButton.Size = new System.Drawing.Size(83, 27);
            this.registrationsButton.TabIndex = 1;
            this.registrationsButton.Text = "Регистрация";
            this.registrationsButton.UseVisualStyleBackColor = true;
            this.registrationsButton.Click += new System.EventHandler(this.registrationsButton_Click);
            // 
            // Username
            // 
            this.Username.Location = new System.Drawing.Point(90, 109);
            this.Username.Name = "Username";
            this.Username.Size = new System.Drawing.Size(195, 20);
            this.Username.TabIndex = 2;
            // 
            // Email
            // 
            this.Email.Location = new System.Drawing.Point(90, 157);
            this.Email.Name = "Email";
            this.Email.Size = new System.Drawing.Size(195, 20);
            this.Email.TabIndex = 3;
            // 
            // Password
            // 
            this.Password.Location = new System.Drawing.Point(90, 206);
            this.Password.Name = "Password";
            this.Password.Size = new System.Drawing.Size(195, 20);
            this.Password.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(90, 92);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 14);
            this.label3.TabIndex = 5;
            this.label3.Text = "Логин";
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(90, 140);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(100, 14);
            this.label4.TabIndex = 6;
            this.label4.Text = "Почта";
            // 
            // label5
            // 
            this.label5.Location = new System.Drawing.Point(90, 189);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(100, 14);
            this.label5.TabIndex = 7;
            this.label5.Text = "Пароль";
            // 
            // RepeatPassword
            // 
            this.RepeatPassword.Location = new System.Drawing.Point(90, 257);
            this.RepeatPassword.Name = "RepeatPassword";
            this.RepeatPassword.Size = new System.Drawing.Size(195, 20);
            this.RepeatPassword.TabIndex = 8;
            // 
            // label6
            // 
            this.label6.Location = new System.Drawing.Point(90, 240);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(100, 14);
            this.label6.TabIndex = 9;
            this.label6.Text = "Повторите пароль";
            // 
            // Registrations
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(387, 344);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.RepeatPassword);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.Password);
            this.Controls.Add(this.Email);
            this.Controls.Add(this.Username);
            this.Controls.Add(this.registrationsButton);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Registrations";
            this.Text = "Registrations";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TextBox RepeatPassword;
        private System.Windows.Forms.Label label6;

        private System.Windows.Forms.TextBox Username;
        private System.Windows.Forms.TextBox Email;
        private System.Windows.Forms.TextBox Password;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button registrationsButton;

        private System.Windows.Forms.Label label1;

        #endregion
    }
}