namespace LibraryApp
{
    partial class MainForm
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
            lblSubtitle = new Label();
            btnManageBooks = new Button();
            btnExit = new Button();
            panel1 = new Panel();
            picMainBook = new PictureBox();
            lblTitle = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picMainBook).BeginInit();
            SuspendLayout();
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.BackColor = Color.Transparent;
            lblSubtitle.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.Black;
            lblSubtitle.Location = new Point(118, 138);
            lblSubtitle.Margin = new Padding(4, 0, 4, 0);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(226, 54);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Main Menu";
            lblSubtitle.Click += lblSubtitle_Click;
            // 
            // btnManageBooks
            // 
            btnManageBooks.BackColor = Color.FromArgb(31, 52, 89);
            btnManageBooks.Cursor = Cursors.Hand;
            btnManageBooks.FlatAppearance.BorderSize = 0;
            btnManageBooks.FlatStyle = FlatStyle.Flat;
            btnManageBooks.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnManageBooks.ForeColor = Color.White;
            btnManageBooks.Location = new Point(610, 449);
            btnManageBooks.Margin = new Padding(4, 5, 4, 5);
            btnManageBooks.Name = "btnManageBooks";
            btnManageBooks.Size = new Size(562, 134);
            btnManageBooks.TabIndex = 1;
            btnManageBooks.Text = "📖  Manage Book Collection";
            btnManageBooks.UseVisualStyleBackColor = false;
            btnManageBooks.Click += btnManageBooks_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.FromArgb(31, 52, 89);
            btnExit.Cursor = Cursors.Hand;
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnExit.ForeColor = Color.White;
            btnExit.Location = new Point(610, 707);
            btnExit.Margin = new Padding(4, 5, 4, 5);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(562, 134);
            btnExit.TabIndex = 2;
            btnExit.Text = "🚪  EXIT";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // panel1
            // 
            panel1.AutoSize = true;
            panel1.BackColor = Color.White;
            panel1.Controls.Add(picMainBook);
            panel1.Controls.Add(lblTitle);
            panel1.Controls.Add(lblSubtitle);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(4, 5, 4, 5);
            panel1.Name = "panel1";
            panel1.Size = new Size(962, 206);
            panel1.TabIndex = 0;
            // 
            // picMainBook
            // 
            picMainBook.BackColor = Color.Transparent;
            picMainBook.Image = Properties.Resources.loginImg;
            picMainBook.Location = new Point(1487, -4);
            picMainBook.Margin = new Padding(2, 2, 2, 2);
            picMainBook.Name = "picMainBook";
            picMainBook.Size = new Size(242, 208);
            picMainBook.SizeMode = PictureBoxSizeMode.Zoom;
            picMainBook.TabIndex = 3;
            picMainBook.TabStop = false;
            // 
            // lblTitle
            // 
            lblTitle.AllowDrop = true;
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.White;
            lblTitle.Font = new Font("Segoe UI", 34F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(31, 52, 89);
            lblTitle.Location = new Point(88, 23);
            lblTitle.Margin = new Padding(2, 0, 2, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(513, 91);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "Library System";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(962, 547);
            Controls.Add(panel1);
            Controls.Add(btnManageBooks);
            Controls.Add(btnExit);
            ForeColor = Color.Transparent;
            Margin = new Padding(4, 5, 4, 5);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Library App - Main Menu";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picMainBook).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Button btnManageBooks;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Panel panel1;
        private Label lblTitle;
        private PictureBox picMainBook;
    }
}
