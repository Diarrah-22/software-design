using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace lab6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // TASK 1: Asynchronous Update 
        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtUpdateBookId.Text.Trim(), out int bookId))
            {
                MessageBox.Show("Please enter a valid Book ID.", "Validation",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string newTitle = txtNewTitle.Text.Trim();
            string newAuthorName = txtNewAuthorName.Text.Trim();

            if (string.IsNullOrEmpty(newTitle) || string.IsNullOrEmpty(newAuthorName))
            {
                MessageBox.Show("Please fill in both New Title and New Author Name.", "Validation",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                btnUpdate.Enabled = false;
                await UpdateBookAsync(bookId, newTitle, newAuthorName);
                MessageBox.Show("Book updated successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Update failed: {ex.Message}", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnUpdate.Enabled = true;
            }
        }

        public async Task UpdateBookAsync(int bookId, string newTitle, string newAuthorName)
        {
            using (var context = new BookStoreContext())
            {
                var book = await context.Books
                                        .Include(b => b.Author)
                                        .FirstOrDefaultAsync(b => b.Id == bookId);
                if (book == null)
                    throw new Exception($"Book with ID {bookId} not found.");

                book.Title = newTitle;
                book.Author.Name = newAuthorName;
                await context.SaveChangesAsync();
            }
        }

        // TASK 2: Asynchronous Delete 
        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtDeleteBookId.Text.Trim(), out int bookId))
            {
                MessageBox.Show("Please enter a valid Book ID.", "Validation",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show($"Are you sure you want to delete Book ID {bookId}?",
                                          "Confirm Delete",
                                          MessageBoxButtons.YesNo,
                                          MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                btnDelete.Enabled = false;
                await DeleteBookAsync(bookId);
                MessageBox.Show("Book deleted successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Delete failed: {ex.Message}", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnDelete.Enabled = true;
            }
        }

        public async Task DeleteBookAsync(int bookId)
        {
            using (var context = new BookStoreContext())
            {
                var book = await context.Books.FindAsync(bookId);
                if (book == null)
                    throw new Exception($"Book with ID {bookId} not found.");

                context.Books.Remove(book);
                await context.SaveChangesAsync();
            }
        }

        // TASK 3: Fetch with ProgressBar + IProgress 
        private async void btnFetchBooks_Click(object sender, EventArgs e)
        {
            progressBar.Value = 0;
            lblStatus.Text = "Fetching...";
            btnFetchBooks.Enabled = false;

            var progress = new Progress<int>(value =>
            {
                progressBar.Value = value;
                lblStatus.Text = $"Progress: {value}%";
            });

            try
            {
                var books = await GetBooksWithProgressAsync(progress);
                listBoxBooks.DataSource = books;
                lblStatus.Text = "Done!";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Failed.";
            }
            finally
            {
                btnFetchBooks.Enabled = true;
            }
        }

        public async Task<List<string>> GetBooksWithProgressAsync(IProgress<int> progress)
        {
            progress?.Report(10);

            List<Book> books;
            using (var context = new BookStoreContext())
            {
                progress?.Report(30);
                books = await context.Books.Include(b => b.Author).ToListAsync();
                progress?.Report(70);
            }

            await Task.Delay(200);
            progress?.Report(90);

            var result = books.Select(b => $"[ID:{b.Id}] {b.Title} by {b.Author.Name}").ToList();
            progress?.Report(100);
            return result;
        }

     
        // TASK 4: Asynchronous Search 
        private async void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(keyword))
            {
                MessageBox.Show("Please enter a search term.", "Validation",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                btnSearch.Enabled = false;
                lblSearchStatus.Text = "Searching...";

                var results = await SearchBooksAsync(keyword);

                if (results.Count == 0)
                {
                    listBoxSearch.DataSource = new List<string> { "No books found." };
                    lblSearchStatus.Text = "No results.";
                }
                else
                {
                    listBoxSearch.DataSource = results;
                    lblSearchStatus.Text = $"{results.Count} result(s) found.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Search failed: {ex.Message}", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblSearchStatus.Text = "Search failed.";
            }
            finally
            {
                btnSearch.Enabled = true;
            }
        }

        public async Task<List<string>> SearchBooksAsync(string keyword)
        {
            using (var context = new BookStoreContext())
            {
                return await context.Books
                    .Include(b => b.Author)
                    .Where(b => b.Title.Contains(keyword))
                    .Select(b => $"[ID:{b.Id}] {b.Title} by {b.Author.Name}")
                    .ToListAsync();
            }
        }

 
        private async void btnAddBook_Click(object sender, EventArgs e)
        {
            string authorName = txtAuthorName.Text.Trim();
            string bookTitle = txtBookTitle.Text.Trim();

            if (string.IsNullOrEmpty(authorName) || string.IsNullOrEmpty(bookTitle))
            {
                MessageBox.Show("Please fill in both Author Name and Book Title.", "Validation",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                btnAddBook.Enabled = false;
                await AddBookAsync(authorName, bookTitle);
                MessageBox.Show("Book added successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtAuthorName.Clear();
                txtBookTitle.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Add failed: {ex.Message}", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnAddBook.Enabled = true;
            }
        }

        public async Task AddBookAsync(string authorName, string bookTitle)
        {
            using (var context = new BookStoreContext())
            {
                var author = await context.Authors
                                          .FirstOrDefaultAsync(a => a.Name == authorName);
                if (author == null)
                {
                    author = new Author { Name = authorName };
                    context.Authors.Add(author);
                    await context.SaveChangesAsync();
                }

                var book = new Book
                {
                    Title = bookTitle,
                    AuthorId = author.Id
                };

                context.Books.Add(book);
                await context.SaveChangesAsync();
            }
        }

        private void txtAuthorName_TextChanged(object sender, EventArgs e) { }

        private void progressBar_Click(object sender, EventArgs e)
        {

        }

       
    }
}