namespace lab5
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

        private void InitializeComponent()
        {
            txtAuthorName = new TextBox();
            txtBookTitle = new TextBox();
            txtBookID = new TextBox();
            ListBoxBooks = new ListBox();
            btnAddBook = new Button();
            btnShowBooks = new Button();
            btnUpdateBook = new Button();
            btnDeleteBook = new Button();
            btnSearchAuthor = new Button();
            btnReset = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // txtAuthorName
            // 
            txtAuthorName.Location = new Point(30, 45);
            txtAuthorName.Name = "txtAuthorName";
            txtAuthorName.Size = new Size(290, 23);
            txtAuthorName.TabIndex = 1;
            // 
            // txtBookTitle
            // 
            txtBookTitle.Location = new Point(418, 45);
            txtBookTitle.Name = "txtBookTitle";
            txtBookTitle.Size = new Size(290, 23);
            txtBookTitle.TabIndex = 3;
            // 
            // txtBookID
            // 
            txtBookID.Location = new Point(30, 95);
            txtBookID.Name = "txtBookID";
            txtBookID.Size = new Size(290, 23);
            txtBookID.TabIndex = 5;
            // 
            // ListBoxBooks
            // 
            ListBoxBooks.ItemHeight = 15;
            ListBoxBooks.Location = new Point(31, 142);
            ListBoxBooks.Name = "ListBoxBooks";
            ListBoxBooks.Size = new Size(723, 184);
            ListBoxBooks.TabIndex = 11;
            ListBoxBooks.SelectedIndexChanged += ListBoxBooks_SelectedIndexChanged;
            // 
            // btnAddBook
            // 
            btnAddBook.BackColor = SystemColors.ButtonFace;
            btnAddBook.Location = new Point(125, 350);
            btnAddBook.Name = "btnAddBook";
            btnAddBook.Size = new Size(90, 30);
            btnAddBook.TabIndex = 6;
            btnAddBook.Text = "Add Book";
            btnAddBook.UseVisualStyleBackColor = false;
            btnAddBook.Click += btnAddBook_Click;
            // 
            // btnShowBooks
            // 
            btnShowBooks.BackColor = SystemColors.ButtonFace;
            btnShowBooks.Location = new Point(317, 350);
            btnShowBooks.Name = "btnShowBooks";
            btnShowBooks.Size = new Size(90, 30);
            btnShowBooks.TabIndex = 7;
            btnShowBooks.Text = "Show Books";
            btnShowBooks.UseVisualStyleBackColor = false;
            btnShowBooks.Click += btnShowBooks_Click;
            // 
            // btnUpdateBook
            // 
            btnUpdateBook.BackColor = SystemColors.ButtonFace;
            btnUpdateBook.Location = new Point(504, 350);
            btnUpdateBook.Name = "btnUpdateBook";
            btnUpdateBook.Size = new Size(90, 30);
            btnUpdateBook.TabIndex = 8;
            btnUpdateBook.Text = "Update Book";
            btnUpdateBook.UseVisualStyleBackColor = false;
            btnUpdateBook.Click += btnUpdateBook_Click;
            // 
            // btnDeleteBook
            // 
            btnDeleteBook.BackColor = SystemColors.ButtonFace;
            btnDeleteBook.Location = new Point(317, 386);
            btnDeleteBook.Name = "btnDeleteBook";
            btnDeleteBook.Size = new Size(90, 30);
            btnDeleteBook.TabIndex = 9;
            btnDeleteBook.Text = "Delete Book";
            btnDeleteBook.UseVisualStyleBackColor = false;
            btnDeleteBook.Click += btnDeleteBook_Click;
            // 
            // btnSearchAuthor
            // 
            btnSearchAuthor.BackColor = SystemColors.ButtonFace;
            btnSearchAuthor.Location = new Point(125, 386);
            btnSearchAuthor.Name = "btnSearchAuthor";
            btnSearchAuthor.Size = new Size(90, 30);
            btnSearchAuthor.TabIndex = 10;
            btnSearchAuthor.Text = "Search Author";
            btnSearchAuthor.UseVisualStyleBackColor = false;
            btnSearchAuthor.Click += btnSearchAuthor_Click;
            // 
            // btnReset
            // 
            btnReset.BackColor = SystemColors.ButtonFace;
            btnReset.ForeColor = Color.Black;
            btnReset.Location = new Point(504, 386);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(90, 30);
            btnReset.TabIndex = 12;
            btnReset.Text = "Reset All";
            btnReset.UseVisualStyleBackColor = false;
            btnReset.Click += btnReset_Click;
            // 
            // label1
            // 
            label1.Location = new Point(31, 25);
            label1.Name = "label1";
            label1.Size = new Size(100, 20);
            label1.TabIndex = 0;
            label1.Text = "Authors Name";
            // 
            // label2
            // 
            label2.Location = new Point(418, 25);
            label2.Name = "label2";
            label2.Size = new Size(100, 20);
            label2.TabIndex = 2;
            label2.Text = "Book Title";
            // 
            // label3
            // 
            label3.Location = new Point(30, 77);
            label3.Name = "label3";
            label3.Size = new Size(100, 20);
            label3.TabIndex = 4;
            label3.Text = "Book ID";
            // 
            // Form1
            // 
            BackColor = Color.FromArgb(255, 192, 192);
            ClientSize = new Size(782, 451);
            Controls.Add(label1);
            Controls.Add(txtAuthorName);
            Controls.Add(label2);
            Controls.Add(txtBookTitle);
            Controls.Add(label3);
            Controls.Add(txtBookID);
            Controls.Add(btnAddBook);
            Controls.Add(btnShowBooks);
            Controls.Add(btnUpdateBook);
            Controls.Add(btnDeleteBook);
            Controls.Add(btnSearchAuthor);
            Controls.Add(btnReset);
            Controls.Add(ListBoxBooks);
            Name = "Form1";
            Text = "Bookstore Manager";
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.TextBox txtAuthorName;
        private System.Windows.Forms.TextBox txtBookTitle;
        private System.Windows.Forms.TextBox txtBookID;
        private System.Windows.Forms.ListBox ListBoxBooks;
        private System.Windows.Forms.Button btnAddBook;
        private System.Windows.Forms.Button btnShowBooks;
        private System.Windows.Forms.Button btnUpdateBook;
        private System.Windows.Forms.Button btnDeleteBook;
        private System.Windows.Forms.Button btnSearchAuthor;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
    }
}