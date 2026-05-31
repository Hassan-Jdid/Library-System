namespace LibraryApp
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblUsername = new Label();
            lblPassword = new Label();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            btnLogin = new Button();
            picLibrary = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)picLibrary).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.WhiteSmoke;
            lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(31, 52, 89);
            lblTitle.Location = new Point(802, 565);
            lblTitle.Margin = new Padding(9, 0, 9, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(1001, 128);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Library System Login";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.BackColor = Color.WhiteSmoke;
            lblUsername.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsername.ForeColor = Color.FromArgb(31, 52, 89);
            lblUsername.Location = new Point(2214, 673);
            lblUsername.Margin = new Padding(9, 0, 9, 0);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(309, 74);
            lblUsername.TabIndex = 1;
            lblUsername.Text = "Username:";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPassword.ForeColor = Color.FromArgb(31, 52, 89);
            lblPassword.Location = new Point(2214, 895);
            lblPassword.Margin = new Padding(9, 0, 9, 0);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(296, 74);
            lblPassword.TabIndex = 3;
            lblPassword.Text = "Password:";
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.White;
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUsername.ForeColor = Color.Black;
            txtUsername.Location = new Point(2214, 785);
            txtUsername.Margin = new Padding(9, 10, 9, 10);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(480, 82);
            txtUsername.TabIndex = 2;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.White;
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassword.ForeColor = Color.Black;
            txtPassword.Location = new Point(2214, 1002);
            txtPassword.Margin = new Padding(9, 10, 9, 10);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '●';
            txtPassword.Size = new Size(480, 82);
            txtPassword.TabIndex = 4;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(31, 52, 89);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(2214, 1167);
            btnLogin.Margin = new Padding(9, 10, 9, 10);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(480, 130);
            btnLogin.TabIndex = 5;
            btnLogin.Text = "LOGIN";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // picLibrary
            // 
            picLibrary.BackColor = Color.Transparent;
            picLibrary.Image = Properties.Resources.loginImg;
            picLibrary.Location = new Point(1025, 748);
            picLibrary.Name = "picLibrary";
            picLibrary.Size = new Size(484, 484);
            picLibrary.SizeMode = PictureBoxSizeMode.Zoom;
            picLibrary.TabIndex = 6;
            picLibrary.TabStop = false;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(20F, 48F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1185, 698);
            Controls.Add(picLibrary);
            Controls.Add(lblTitle);
            Controls.Add(lblUsername);
            Controls.Add(txtUsername);
            Controls.Add(lblPassword);
            Controls.Add(txtPassword);
            Controls.Add(btnLogin);
            ForeColor = Color.WhiteSmoke;
            Margin = new Padding(9, 10, 9, 10);
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Library App - Login";
            Load += LoginForm_Load;
            ((System.ComponentModel.ISupportInitialize)picLibrary).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLogin;
        private PictureBox picLibrary;
    }
}
