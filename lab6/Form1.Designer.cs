namespace lab6
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            btnFetchBooks = new Button();
            listBoxBooks = new ListBox();
            txtAuthorName = new TextBox();
            label1 = new Label();
            label2 = new Label();
            txtBookTitle = new TextBox();
            btnAddBook = new Button();
            progressBar = new ProgressBar();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            txtUpdateBookId = new TextBox();
            lblBookID = new Label();
            txtNewTitle = new TextBox();
            txtNewAuthorName = new TextBox();
            txtDeleteBookId = new TextBox();
            txtSearch = new TextBox();
            lblStatus = new Label();
            lblSearchStatus = new Label();
            listBoxSearch = new ListBox();
            lblNewTitle = new Label();
            lblNewAuthorName = new Label();
            lblDeleteBookId = new Label();
            lblSearchLabel = new Label();
            SuspendLayout();
            // 
            // btnFetchBooks
            // 
            btnFetchBooks.Location = new Point(561, 591);
            btnFetchBooks.Name = "btnFetchBooks";
            btnFetchBooks.Size = new Size(121, 31);
            btnFetchBooks.TabIndex = 12;
            btnFetchBooks.Text = "Fetch Books";
            btnFetchBooks.UseVisualStyleBackColor = true;
            btnFetchBooks.Click += btnFetchBooks_Click;
            // 
            // listBoxBooks
            // 
            listBoxBooks.FormattingEnabled = true;
            listBoxBooks.ItemHeight = 15;
            listBoxBooks.Location = new Point(37, 188);
            listBoxBooks.Name = "listBoxBooks";
            listBoxBooks.Size = new Size(748, 319);
            listBoxBooks.TabIndex = 11;
            // 
            // txtAuthorName
            // 
            txtAuthorName.Location = new Point(37, 34);
            txtAuthorName.Multiline = true;
            txtAuthorName.Name = "txtAuthorName";
            txtAuthorName.Size = new Size(296, 37);
            txtAuthorName.TabIndex = 10;
            txtAuthorName.TextChanged += txtAuthorName_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(37, 16);
            label1.Name = "label1";
            label1.Size = new Size(79, 15);
            label1.TabIndex = 9;
            label1.Text = "Author Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(475, 16);
            label2.Name = "label2";
            label2.Size = new Size(60, 15);
            label2.TabIndex = 8;
            label2.Text = "Book Title";
            // 
            // txtBookTitle
            // 
            txtBookTitle.Location = new Point(475, 34);
            txtBookTitle.Multiline = true;
            txtBookTitle.Name = "txtBookTitle";
            txtBookTitle.Size = new Size(296, 37);
            txtBookTitle.TabIndex = 7;
            // 
            // btnAddBook
            // 
            btnAddBook.Location = new Point(125, 533);
            btnAddBook.Name = "btnAddBook";
            btnAddBook.Size = new Size(121, 31);
            btnAddBook.TabIndex = 6;
            btnAddBook.Text = "Add Book";
            btnAddBook.UseVisualStyleBackColor = true;
            btnAddBook.Click += btnAddBook_Click;
            // 
            // progressBar
            // 
            progressBar.BackColor = Color.White;
            progressBar.ForeColor = Color.FromArgb(255, 128, 128);
            progressBar.Location = new Point(346, 591);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(121, 31);
            progressBar.TabIndex = 5;
            progressBar.Click += progressBar_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(561, 533);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(121, 31);
            btnUpdate.TabIndex = 4;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(346, 533);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(121, 31);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Delete Book";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(125, 591);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(121, 31);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Search Book";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtUpdateBookId
            // 
            txtUpdateBookId.Location = new Point(37, 111);
            txtUpdateBookId.Multiline = true;
            txtUpdateBookId.Name = "txtUpdateBookId";
            txtUpdateBookId.Size = new Size(296, 37);
            txtUpdateBookId.TabIndex = 1;
            // 
            // lblBookID
            // 
            lblBookID.AutoSize = true;
            lblBookID.Location = new Point(37, 93);
            lblBookID.Name = "lblBookID";
            lblBookID.Size = new Size(111, 15);
            lblBookID.TabIndex = 0;
            lblBookID.Text = "Book ID (to Update)";
            // 
            // txtNewTitle
            // 
            txtNewTitle.Location = new Point(819, 194);
            txtNewTitle.Name = "txtNewTitle";
            txtNewTitle.Size = new Size(296, 23);
            txtNewTitle.TabIndex = 14;
            // 
            // txtNewAuthorName
            // 
            txtNewAuthorName.Location = new Point(819, 249);
            txtNewAuthorName.Name = "txtNewAuthorName";
            txtNewAuthorName.Size = new Size(296, 23);
            txtNewAuthorName.TabIndex = 16;
            // 
            // txtDeleteBookId
            // 
            txtDeleteBookId.Location = new Point(819, 304);
            txtDeleteBookId.Name = "txtDeleteBookId";
            txtDeleteBookId.Size = new Size(296, 23);
            txtDeleteBookId.TabIndex = 18;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(819, 359);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(296, 23);
            txtSearch.TabIndex = 21;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.ForeColor = Color.DimGray;
            lblStatus.Location = new Point(496, 599);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(39, 15);
            lblStatus.TabIndex = 19;
            lblStatus.Text = "Ready";
            // 
            // lblSearchStatus
            // 
            lblSearchStatus.AutoSize = true;
            lblSearchStatus.ForeColor = Color.DimGray;
            lblSearchStatus.Location = new Point(37, 630);
            lblSearchStatus.Name = "lblSearchStatus";
            lblSearchStatus.Size = new Size(0, 15);
            lblSearchStatus.TabIndex = 22;
            // 
            // listBoxSearch
            // 
            listBoxSearch.FormattingEnabled = true;
            listBoxSearch.ItemHeight = 15;
            listBoxSearch.Location = new Point(819, 398);
            listBoxSearch.Name = "listBoxSearch";
            listBoxSearch.Size = new Size(296, 109);
            listBoxSearch.TabIndex = 23;
            // 
            // lblNewTitle
            // 
            lblNewTitle.AutoSize = true;
            lblNewTitle.Location = new Point(819, 176);
            lblNewTitle.Name = "lblNewTitle";
            lblNewTitle.Size = new Size(60, 15);
            lblNewTitle.TabIndex = 13;
            lblNewTitle.Text = "New Title:";
            // 
            // lblNewAuthorName
            // 
            lblNewAuthorName.AutoSize = true;
            lblNewAuthorName.Location = new Point(819, 231);
            lblNewAuthorName.Name = "lblNewAuthorName";
            lblNewAuthorName.Size = new Size(109, 15);
            lblNewAuthorName.TabIndex = 15;
            lblNewAuthorName.Text = "New Author Name:";
            // 
            // lblDeleteBookId
            // 
            lblDeleteBookId.AutoSize = true;
            lblDeleteBookId.Location = new Point(820, 286);
            lblDeleteBookId.Name = "lblDeleteBookId";
            lblDeleteBookId.Size = new Size(109, 15);
            lblDeleteBookId.TabIndex = 17;
            lblDeleteBookId.Text = "Book ID (to Delete):";
            // 
            // lblSearchLabel
            // 
            lblSearchLabel.AutoSize = true;
            lblSearchLabel.Location = new Point(819, 341);
            lblSearchLabel.Name = "lblSearchLabel";
            lblSearchLabel.Size = new Size(87, 15);
            lblSearchLabel.TabIndex = 20;
            lblSearchLabel.Text = "Search by Title:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 192);
            ClientSize = new Size(1155, 663);
            Controls.Add(lblBookID);
            Controls.Add(txtUpdateBookId);
            Controls.Add(btnSearch);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(progressBar);
            Controls.Add(btnAddBook);
            Controls.Add(txtBookTitle);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtAuthorName);
            Controls.Add(listBoxBooks);
            Controls.Add(btnFetchBooks);
            Controls.Add(lblNewTitle);
            Controls.Add(txtNewTitle);
            Controls.Add(lblNewAuthorName);
            Controls.Add(txtNewAuthorName);
            Controls.Add(lblDeleteBookId);
            Controls.Add(txtDeleteBookId);
            Controls.Add(lblStatus);
            Controls.Add(lblSearchLabel);
            Controls.Add(txtSearch);
            Controls.Add(lblSearchStatus);
            Controls.Add(listBoxSearch);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterParent;
            Text = "BookStore Manager - Lab 6";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        private void Form1_Load(object sender, EventArgs e) { }

        #endregion

        private Button btnFetchBooks;
        private ListBox listBoxBooks;
        private TextBox txtAuthorName;
        private Label label1;
        private Label label2;
        private TextBox txtBookTitle;
        private Button btnAddBook;
        private ProgressBar progressBar;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
        private TextBox txtUpdateBookId;
        private Label lblBookID;

        private TextBox txtNewTitle;
        private TextBox txtNewAuthorName;
        private TextBox txtDeleteBookId;
        private TextBox txtSearch;
        private Label lblStatus;
        private Label lblSearchStatus;
        private ListBox listBoxSearch;
        private Label lblNewTitle;
        private Label lblNewAuthorName;
        private Label lblDeleteBookId;
        private Label lblSearchLabel;
    }
}