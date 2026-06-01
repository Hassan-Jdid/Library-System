using System;
using System.Data;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;
using System.Xml.Linq;

namespace LibraryApp
{
    public partial class Borrow : Form
    {
        public Borrow()
        {
            InitializeComponent();
            Load += Borrow_Load;
        }

        private async void Borrow_Load(object sender, EventArgs e)
        {
            await LoadBorrowRecords();
        }

        private async Task LoadBorrowRecords()
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    HttpResponseMessage response = await client.GetAsync(ApiConfig.BaseUrl + "BorrowRecords");

                    if (response.IsSuccessStatusCode)
                    {
                        string json = await response.Content.ReadAsStringAsync();

                        DataTable table = new DataTable();
                        table.Columns.Add("Book Title");
                        table.Columns.Add("Name");
                        table.Columns.Add("Borrow Date");
                        table.Columns.Add("Return Date");
                        table.Columns.Add("Status");

                        JsonDocument document = JsonDocument.Parse(json);

                        foreach (JsonElement record in document.RootElement.EnumerateArray())
                        {
                            table.Rows.Add(
                                record.GetProperty("bookTitle").GetString(),
                                record.GetProperty("name").GetString(),
                                record.GetProperty("borrowDate").GetDateTime().ToShortDateString(),
                                record.GetProperty("returnDate").GetDateTime().ToShortDateString(),
                                record.GetProperty("status").GetString()
                            );
                        }

                        dataGridView1.DataSource = table;
                    }
                    else
                    {
                        MessageBox.Show("Could not load borrow records.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void btnBorrow_Click(object sender, EventArgs e)
        {
            if (txt_Title.Text == "" || txt_Name.Text == "" || txt_Phone.Text == "")
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    var borrowRecord = new
                    {
                        bookTitle = txt_Title.Text,
                        name = txt_Name.Text,
                        phone = txt_Phone.Text
                    };

                    string json = JsonSerializer.Serialize(borrowRecord);
                    StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(ApiConfig.BaseUrl + "BorrowRecords", content);

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Book borrowed successfully.");
                        await LoadBorrowRecords();
                        ClearFields();
                    }
                    else
                    {
                        string error = await response.Content.ReadAsStringAsync();
                        MessageBox.Show(error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btn_clear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txt_Title.Clear();
            txt_Name.Clear();
            txt_Phone.Clear();
        }
    }
}