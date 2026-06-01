using System;
using System.Data;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace LibraryApp
{
    public partial class BooksForm : Form
    {
        public BooksForm()
        {
            InitializeComponent();
            Load += BooksForm_Load;
        }

        private async void BooksForm_Load(object sender, EventArgs e)
        {
            cb_Category.Items.Clear();

            cb_Category.Items.Add("Romance");
            cb_Category.Items.Add("Horror");
            cb_Category.Items.Add("Science Fiction");
            cb_Category.Items.Add("Mystery");
            cb_Category.Items.Add("Drama");
            cb_Category.Items.Add("Educational");
            cb_Category.Items.Add("Kids");
            cb_Category.Items.Add("Psychology");

            await LoadBooks();
        }

        private async Task LoadBooks()
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    HttpResponseMessage response = await client.GetAsync(ApiConfig.BaseUrl + "Books");

                    if (response.IsSuccessStatusCode)
                    {
                        string json = await response.Content.ReadAsStringAsync();

                        DataTable table = new DataTable();
                        table.Columns.Add("Id");
                        table.Columns.Add("Title");
                        table.Columns.Add("Author");
                        table.Columns.Add("Category");
                        table.Columns.Add("Quantity");

                        JsonDocument document = JsonDocument.Parse(json);

                        foreach (JsonElement book in document.RootElement.EnumerateArray())
                        {
                            table.Rows.Add(
                                book.GetProperty("id").GetInt32(),
                                book.GetProperty("title").GetString(),
                                book.GetProperty("author").GetString(),
                                book.GetProperty("category").GetString(),
                                book.GetProperty("quantity").GetInt32()
                            );
                        }

                        dataGridView1.DataSource = table;
                    }
                    else
                    {
                        MessageBox.Show("Could not load books from backend.");
                    }
                }
            }
            catch
            {
                MessageBox.Show("Could not connect to the backend. Make sure the backend is running.");
            }
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtTitle.Text == "" || txtAuthor.Text == "" || txt_Quantity.Text == "" || cb_Category.Text == "")
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    var book = new
                    {
                        title = txtTitle.Text,
                        author = txtAuthor.Text,
                        category = cb_Category.Text,
                        quantity = int.Parse(txt_Quantity.Text)
                    };

                    string json = JsonSerializer.Serialize(book);
                    StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(ApiConfig.BaseUrl + "Books", content);

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Book added successfully.");
                        await LoadBooks();
                        ClearFields();
                    }
                    else
                    {
                        MessageBox.Show("Book was not added.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtId.Text == "")
            {
                MessageBox.Show("Please select a book first.");
                return;
            }

            if (txtTitle.Text == "" || txtAuthor.Text == "" || txt_Quantity.Text == "" || cb_Category.Text == "")
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    var book = new
                    {
                        id = int.Parse(txtId.Text),
                        title = txtTitle.Text,
                        author = txtAuthor.Text,
                        category = cb_Category.Text,
                        quantity = int.Parse(txt_Quantity.Text)
                    };

                    string json = JsonSerializer.Serialize(book);
                    StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PutAsync(ApiConfig.BaseUrl + "Books/" + txtId.Text, content);

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Book updated successfully.");
                        await LoadBooks();
                        ClearFields();
                    }
                    else
                    {
                        string error = await response.Content.ReadAsStringAsync();
                        MessageBox.Show("Book was not updated.\n" + error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtId.Text.Trim() == "")
            {
                MessageBox.Show("Please select a book first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this book?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (HttpClient client = new HttpClient())
                    {
                        HttpResponseMessage response = await client.DeleteAsync(ApiConfig.BaseUrl + "Books/" + txtId.Text.Trim());

                        if (response.IsSuccessStatusCode)
                        {
                            MessageBox.Show("Book deleted successfully.");
                            await LoadBooks();
                            ClearFields();
                        }
                        else
                        {
                            MessageBox.Show("Book was not deleted.");
                        }
                    }
                }
                catch
                {
                    MessageBox.Show("Could not connect to the backend. Make sure the backend is running.");
                }
            }
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTitle.Text))
            {
                MessageBox.Show("Enter a title, author, or category to search.");
                return;
            }

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string searchText = Uri.EscapeDataString(txtTitle.Text);

                    HttpResponseMessage response = await client.GetAsync(ApiConfig.BaseUrl + "Books/search/" + searchText);

                    if (response.IsSuccessStatusCode)
                    {
                        string json = await response.Content.ReadAsStringAsync();

                        DataTable table = new DataTable();
                        table.Columns.Add("Id");
                        table.Columns.Add("Title");
                        table.Columns.Add("Author");
                        table.Columns.Add("Category");
                        table.Columns.Add("Quantity");

                        JsonDocument document = JsonDocument.Parse(json);

                        foreach (JsonElement book in document.RootElement.EnumerateArray())
                        {
                            table.Rows.Add(
                                book.GetProperty("id").GetInt32(),
                                book.GetProperty("title").GetString(),
                                book.GetProperty("author").GetString(),
                                book.GetProperty("category").GetString(),
                                book.GetProperty("quantity").GetInt32()
                            );
                        }

                        dataGridView1.DataSource = table;
                    }
                    else
                    {
                        MessageBox.Show("Could not search books.");
                    }
                }
            }
            catch
            {
                MessageBox.Show("Could not connect to the backend. Make sure the backend is running.");
            }
        }

        private async void btnLoadAll_Click(object sender, EventArgs e)
        {
            await LoadBooks();
        }

        private void ClearFields()
        {
            txtId.Clear();
            txtTitle.Clear();
            txtAuthor.Clear();
            txt_Quantity.Clear();
            cb_Category.SelectedIndex = -1;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                txtId.Text = row.Cells["Id"].Value?.ToString();
                txtTitle.Text = row.Cells["Title"].Value?.ToString();
                txtAuthor.Text = row.Cells["Author"].Value?.ToString();
                cb_Category.Text = row.Cells["Category"].Value?.ToString();
                txt_Quantity.Text = row.Cells["Quantity"].Value?.ToString();
            }
        }
    }
}