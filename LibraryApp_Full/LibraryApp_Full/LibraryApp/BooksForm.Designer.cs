namespace LibraryApp
{
    partial class BooksForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            panelHeader = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            pnlContent = new Panel();
            lblId = new Label();
            txtId = new TextBox();
            lblBookTitle = new Label();
            txtTitle = new TextBox();
            lblAuthor = new Label();
            txtAuthor = new TextBox();
            panelButtons = new Panel();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            btnLoadAll = new Button();
            dataGridView1 = new DataGridView();
            panelHeader.SuspendLayout();
            pnlContent.SuspendLayout();
            panelButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(0, 36, 92);
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Controls.Add(lblSubtitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Margin = new Padding(9, 10, 9, 10);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(3653, 315);
            panelHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 30F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(140, 15);
            lblTitle.Margin = new Padding(9, 0, 9, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(1338, 159);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "📖 Book Management";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.BackColor = Color.Transparent;
            lblSubtitle.Font = new Font("Segoe UI", 16F);
            lblSubtitle.ForeColor = Color.WhiteSmoke;
            lblSubtitle.Location = new Point(336, 200);
            lblSubtitle.Margin = new Padding(9, 0, 9, 0);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(1108, 86);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Add, update, delete and search books";
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.White;
            pnlContent.BorderStyle = BorderStyle.FixedSingle;
            pnlContent.Controls.Add(lblId);
            pnlContent.Controls.Add(txtId);
            pnlContent.Controls.Add(lblBookTitle);
            pnlContent.Controls.Add(txtTitle);
            pnlContent.Controls.Add(lblAuthor);
            pnlContent.Controls.Add(txtAuthor);
            pnlContent.Location = new Point(753, 344);
            pnlContent.Margin = new Padding(9, 10, 9, 10);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(2156, 252);
            pnlContent.TabIndex = 1;
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblId.Location = new Point(29, 90);
            lblId.Margin = new Padding(9, 0, 9, 0);
            lblId.Name = "lblId";
            lblId.Size = new Size(68, 48);
            lblId.TabIndex = 0;
            lblId.Text = "ID:";
            // 
            // txtId
            // 
            txtId.Font = new Font("Segoe UI", 10F);
            txtId.Location = new Point(100, 77);
            txtId.Margin = new Padding(9, 10, 9, 10);
            txtId.Name = "txtId";
            txtId.Size = new Size(193, 61);
            txtId.TabIndex = 1;
            // 
            // lblBookTitle
            // 
            lblBookTitle.AutoSize = true;
            lblBookTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBookTitle.Location = new Point(343, 90);
            lblBookTitle.Margin = new Padding(9, 0, 9, 0);
            lblBookTitle.Name = "lblBookTitle";
            lblBookTitle.Size = new Size(104, 48);
            lblBookTitle.TabIndex = 2;
            lblBookTitle.Text = "Title:";
            // 
            // txtTitle
            // 
            txtTitle.Font = new Font("Segoe UI", 10F);
            txtTitle.Location = new Point(451, 77);
            txtTitle.Margin = new Padding(9, 10, 9, 10);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(650, 61);
            txtTitle.TabIndex = 3;
            // 
            // lblAuthor
            // 
            lblAuthor.AutoSize = true;
            lblAuthor.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAuthor.Location = new Point(1157, 90);
            lblAuthor.Margin = new Padding(9, 0, 9, 0);
            lblAuthor.Name = "lblAuthor";
            lblAuthor.Size = new Size(150, 48);
            lblAuthor.TabIndex = 4;
            lblAuthor.Text = "Author:";
            // 
            // txtAuthor
            // 
            txtAuthor.Font = new Font("Segoe UI", 10F);
            txtAuthor.Location = new Point(1300, 77);
            txtAuthor.Margin = new Padding(9, 10, 9, 10);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(793, 61);
            txtAuthor.TabIndex = 5;
            // 
            // panelButtons
            // 
            panelButtons.Controls.Add(btnAdd);
            panelButtons.Controls.Add(btnUpdate);
            panelButtons.Controls.Add(btnDelete);
            panelButtons.Controls.Add(btnSearch);
            panelButtons.Controls.Add(btnLoadAll);
            panelButtons.Location = new Point(753, 632);
            panelButtons.Margin = new Padding(9, 10, 9, 10);
            panelButtons.Name = "panelButtons";
            panelButtons.Size = new Size(2160, 144);
            panelButtons.TabIndex = 2;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(0, 36, 92);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(0, 0);
            btnAdd.Margin = new Padding(9, 10, 9, 10);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(353, 144);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "➕  Add Book";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(0, 36, 92);
            btnUpdate.Cursor = Cursors.Hand;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(452, 0);
            btnUpdate.Margin = new Padding(9, 10, 9, 10);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(343, 144);
            btnUpdate.TabIndex = 1;
            btnUpdate.Text = "✏️  Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(0, 36, 92);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(908, -4);
            btnDelete.Margin = new Padding(9, 10, 9, 10);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(343, 152);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "🗑️  Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(0, 36, 92);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(1364, 0);
            btnSearch.Margin = new Padding(9, 10, 9, 10);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(343, 144);
            btnSearch.TabIndex = 3;
            btnSearch.Text = "🔍  Search Title";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnLoadAll
            // 
            btnLoadAll.BackColor = Color.FromArgb(0, 36, 92);
            btnLoadAll.Cursor = Cursors.Hand;
            btnLoadAll.FlatAppearance.BorderSize = 0;
            btnLoadAll.FlatStyle = FlatStyle.Flat;
            btnLoadAll.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnLoadAll.ForeColor = Color.White;
            btnLoadAll.Location = new Point(1813, 0);
            btnLoadAll.Margin = new Padding(9, 10, 9, 10);
            btnLoadAll.Name = "btnLoadAll";
            btnLoadAll.Size = new Size(343, 144);
            btnLoadAll.TabIndex = 4;
            btnLoadAll.Text = "🔄  Load All";
            btnLoadAll.UseVisualStyleBackColor = false;
            btnLoadAll.Click += btnLoadAll_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(30, 80, 160);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.Location = new Point(753, 804);
            dataGridView1.Margin = new Padding(9, 10, 9, 10);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 30;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(2160, 1024);
            dataGridView1.TabIndex = 10;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // BooksForm
            // 
            AutoScaleDimensions = new SizeF(20F, 48F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(3653, 1279);
            Controls.Add(panelHeader);
            Controls.Add(pnlContent);
            Controls.Add(panelButtons);
            Controls.Add(dataGridView1);
            Margin = new Padding(9, 10, 9, 10);
            MinimizeBox = false;
            Name = "BooksForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Library App - Manage Books";
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            pnlContent.ResumeLayout(false);
            pnlContent.PerformLayout();
            panelButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.Label lblBookTitle;
        private System.Windows.Forms.Label lblAuthor;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.TextBox txtAuthor;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnLoadAll;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}
