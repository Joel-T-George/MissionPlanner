using System.Drawing;

namespace MissionPlanner
{
    partial class Splash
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Splash));
            this.label1 = new System.Windows.Forms.Label();
            this.TXT_version = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.OliveDrab;
            this.label1.Location = new System.Drawing.Point(447, 132);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(113, 13);
            this.label1.TabIndex = 0;
            this.label1.Tag = "custom";
            this.label1.Text = "";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // TXT_version
            // 
            this.TXT_version.BackColor = System.Drawing.Color.Transparent;
            this.TXT_version.ForeColor = System.Drawing.Color.White;
            this.TXT_version.Location = new System.Drawing.Point(403, 107);
            this.TXT_version.Name = "TXT_version";
            this.TXT_version.Size = new System.Drawing.Size(155, 25);
            this.TXT_version.TabIndex = 1;
            this.TXT_version.Text = "Version: ";
            this.TXT_version.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(207, 25);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(351, 89);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Visible = false;
            // 
            // Splash
            // 

            this.txtUsername = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.chkShowPassword = new System.Windows.Forms.CheckBox();
            this.btnLogin = new System.Windows.Forms.Button();

            // txtUsername
            this.txtUsername.Location = new System.Drawing.Point(150, 220);
            this.txtUsername.Size = new System.Drawing.Size(200, 25);
            this.txtUsername.Text = "Enter Username";
            this.txtUsername.ForeColor = System.Drawing.Color.Gray;
            this.txtUsername.GotFocus += (s, e) =>
            {
                if (txtUsername.Text == "Enter Username") { txtUsername.Text = ""; txtUsername.ForeColor = System.Drawing.Color.Black; }
            };
            this.txtUsername.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtUsername.Text)) { txtUsername.Text = "Enter Username"; txtUsername.ForeColor = System.Drawing.Color.Gray; }
            };


            // txtPassword
            this.txtPassword.Location = new System.Drawing.Point(150, 260);
            this.txtPassword.Size = new System.Drawing.Size(200, 25);
            this.txtPassword.Text = "Enter Password";
            this.txtPassword.ForeColor = System.Drawing.Color.Gray;
            this.txtPassword.GotFocus += (s, e) =>
            {
                if (txtPassword.Text == "Enter Password") { txtPassword.Text = ""; txtPassword.ForeColor = System.Drawing.Color.Black; txtPassword.PasswordChar = '*'; }
            };
            this.txtPassword.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtPassword.Text)) { txtPassword.Text = "Enter Password"; txtPassword.ForeColor = System.Drawing.Color.Gray; txtPassword.PasswordChar = '\0'; }
            };

            // chkShowPassword
            this.chkShowPassword.Location = new System.Drawing.Point(150, 290);
            this.chkShowPassword.Text = "Show Password";
            this.chkShowPassword.CheckedChanged += (s, e) =>
            {
                if (txtPassword.Text != "Enter Password")
                    txtPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '*';
            };

            // btnLogin
            this.btnLogin.Location = new System.Drawing.Point(150, 320);
            this.btnLogin.Size = new System.Drawing.Size(200, 30);
            this.btnLogin.Text = "Login";
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(40, 120, 200);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Click += new System.EventHandler(this.BtnLogin_Click);


            this.BackgroundImage = global::MissionPlanner.Properties.Resources.splashdark;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.ClientSize = new System.Drawing.Size(584, 336);
            this.ControlBox = false;
            this.Controls.Add(this.pictureBox1);
            // this.Controls.Add(this.TXT_version);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.chkShowPassword);
            this.Controls.Add(this.btnLogin);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(600, 375);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(600, 375);
            this.Name = "Splash";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Xagrotor Planner";
            this.TopMost = true;

            // Center login controls horizontally
            int centerX = (this.ClientSize.Width - 250) / 2; // 250 = textbox width
            int startY = 140;
            int spacing = 45;

            // txtUsername
            this.txtUsername.Location = new System.Drawing.Point(centerX, startY);
            this.txtUsername.Size = new System.Drawing.Size(250, 30);
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 12F);

            // txtPassword
            this.txtPassword.Location = new System.Drawing.Point(centerX, startY + spacing);
            this.txtPassword.Size = new System.Drawing.Size(250, 30);
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 12F);

            // chkShowPassword
            this.chkShowPassword.Location = new System.Drawing.Point(centerX, startY + spacing * 2 - 10);
            this.chkShowPassword.ForeColor = Color.White;
            this.chkShowPassword.BackColor = Color.Transparent;

            // btnLogin
            this.btnLogin.Location = new System.Drawing.Point(50+centerX, startY + spacing * 3 - 10);
            this.btnLogin.Size = new System.Drawing.Size(150, 35);
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            //this.btnLogin.FlatStyle = FlatStyle.Flat;
            this.btnLogin.FlatAppearance.BorderSize = 0; // removes outline




            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label TXT_version;
        public System.Windows.Forms.PictureBox pictureBox1;

        // Login controls
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.CheckBox chkShowPassword;
        private System.Windows.Forms.Button btnLogin;
    }
}