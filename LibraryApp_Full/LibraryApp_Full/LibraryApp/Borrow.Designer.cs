namespace LibraryApp
{
    partial class Borrow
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
            panelHeader = new Panel();
            lblTitle = new Label();
            pnlContent = new Panel();
            label1 = new Label();
            txt_Phone = new TextBox();
            lblId = new Label();
            txt_Title = new TextBox();
            lblAuthor = new Label();
            txt_Name = new TextBox();
            btnBorrow = new Button();
            btn_clear = new Button();
            dataGridView1 = new DataGridView();
            Title = new DataGridViewTextBoxColumn();
            Name = new DataGridViewTextBoxColumn();
            DateofBorrow = new DataGridViewTextBoxColumn();
            DateofReturn = new DataGridViewTextBoxColumn();
            Status = new DataGridViewButtonColumn();
            panelHeader.SuspendLayout();
            pnlContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(0, 36, 92);
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Margin = new Padding(4, 5, 4, 5);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1401, 164);
            panelHeader.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 30F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(70, 8);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(595, 81);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "📖 Book Borrowing";
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.White;
            pnlContent.BorderStyle = BorderStyle.FixedSingle;
            pnlContent.Controls.Add(label1);
            pnlContent.Controls.Add(txt_Phone);
            pnlContent.Controls.Add(lblId);
            pnlContent.Controls.Add(txt_Title);
            pnlContent.Controls.Add(lblAuthor);
            pnlContent.Controls.Add(txt_Name);
            pnlContent.Location = new Point(224, 184);
            pnlContent.Margin = new Padding(4, 5, 4, 5);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(940, 130);
            pnlContent.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(605, 50);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(71, 25);
            label1.TabIndex = 6;
            label1.Text = "Phone:";
            // 
            // txt_Phone
            // 
            txt_Phone.Font = new Font("Segoe UI", 10F);
            txt_Phone.Location = new Point(677, 43);
            txt_Phone.Margin = new Padding(4, 5, 4, 5);
            txt_Phone.Name = "txt_Phone";
            txt_Phone.Size = new Size(244, 34);
            txt_Phone.TabIndex = 7;
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblId.Location = new Point(18, 48);
            lblId.Margin = new Padding(4, 0, 4, 0);
            lblId.Name = "lblId";
            lblId.Size = new Size(104, 25);
            lblId.TabIndex = 0;
            lblId.Text = "Book Title:";
            // 
            // txt_Title
            // 
            txt_Title.Font = new Font("Segoe UI", 10F);
            txt_Title.Location = new Point(142, 42);
            txt_Title.Margin = new Padding(4, 5, 4, 5);
            txt_Title.Name = "txt_Title";
            txt_Title.Size = new Size(98, 34);
            txt_Title.TabIndex = 1;
            // 
            // lblAuthor
            // 
            lblAuthor.AutoSize = true;
            lblAuthor.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAuthor.Location = new Point(262, 50);
            lblAuthor.Margin = new Padding(4, 0, 4, 0);
            lblAuthor.Name = "lblAuthor";
            lblAuthor.Size = new Size(67, 25);
            lblAuthor.TabIndex = 4;
            lblAuthor.Text = "Name:";
            // 
            // txt_Name
            // 
            txt_Name.Font = new Font("Segoe UI", 10F);
            txt_Name.Location = new Point(334, 43);
            txt_Name.Margin = new Padding(4, 5, 4, 5);
            txt_Name.Name = "txt_Name";
            txt_Name.Size = new Size(244, 34);
            txt_Name.TabIndex = 5;
            // 
            // btnBorrow
            // 
            btnBorrow.BackColor = Color.FromArgb(0, 36, 92);
            btnBorrow.Cursor = Cursors.Hand;
            btnBorrow.FlatAppearance.BorderSize = 0;
            btnBorrow.FlatStyle = FlatStyle.Flat;
            btnBorrow.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnBorrow.ForeColor = Color.White;
            btnBorrow.Location = new Point(378, 324);
            btnBorrow.Margin = new Padding(4, 5, 4, 5);
            btnBorrow.Name = "btnBorrow";
            btnBorrow.Size = new Size(176, 75);
            btnBorrow.TabIndex = 8;
            btnBorrow.Text = "Borrow";
            btnBorrow.UseVisualStyleBackColor = false;
            // 
            // btn_clear
            // 
            btn_clear.BackColor = Color.FromArgb(0, 36, 92);
            btn_clear.Cursor = Cursors.Hand;
            btn_clear.FlatAppearance.BorderSize = 0;
            btn_clear.FlatStyle = FlatStyle.Flat;
            btn_clear.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btn_clear.ForeColor = Color.White;
            btn_clear.Location = new Point(800, 324);
            btn_clear.Margin = new Padding(4, 5, 4, 5);
            btn_clear.Name = "btn_clear";
            btn_clear.Size = new Size(176, 75);
            btn_clear.TabIndex = 12;
            btn_clear.Text = "Clear";
            btn_clear.UseVisualStyleBackColor = false;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Title, Name, DateofBorrow, DateofReturn, Status });
            dataGridView1.Location = new Point(210, 407);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(964, 496);
            dataGridView1.TabIndex = 13;
            // 
            // Title
            // 
            Title.HeaderText = "Book Title";
            Title.MinimumWidth = 8;
            Title.Name = "Title";
            Title.Width = 180;
            // 
            // Name
            // 
            Name.HeaderText = "Name";
            Name.MinimumWidth = 8;
            Name.Name = "Name";
            Name.Width = 180;
            // 
            // DateofBorrow
            // 
            DateofBorrow.HeaderText = "Borrow Date";
            DateofBorrow.MinimumWidth = 8;
            DateofBorrow.Name = "DateofBorrow";
            DateofBorrow.Width = 180;
            // 
            // DateofReturn
            // 
            DateofReturn.HeaderText = "Return Date";
            DateofReturn.MinimumWidth = 8;
            DateofReturn.Name = "DateofReturn";
            DateofReturn.Width = 180;
            // 
            // Status
            // 
            Status.HeaderText = "Status";
            Status.MinimumWidth = 8;
            Status.Name = "Status";
            Status.Width = 180;
            // 
            // Borrow
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1401, 927);
            Controls.Add(dataGridView1);
            Controls.Add(btn_clear);
            Controls.Add(btnBorrow);
            Controls.Add(pnlContent);
            Controls.Add(panelHeader);
            base.Name = "Borrow";
            Text = "Library App -Borrow Form";
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            pnlContent.ResumeLayout(false);
            pnlContent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label lblTitle;
        private Panel pnlContent;
        private Label lblId;
        private TextBox txt_Title;
        private Label lblAuthor;
        private TextBox txt_Name;
        private Label label1;
        private TextBox txt_Phone;
        private Button btnBorrow;
        private Button btn_clear;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn Title;
        private DataGridViewTextBoxColumn Name;
        private DataGridViewTextBoxColumn DateofBorrow;
        private DataGridViewTextBoxColumn DateofReturn;
        private DataGridViewButtonColumn Status;
    }
}