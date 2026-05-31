using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace LibraryApp
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter username and password.");
                return;
            }

            try
            {
                HttpClient client = new HttpClient();

                var loginData = new
                {
                    Username = txtUsername.Text.Trim(),
                    Password = txtPassword.Text.Trim(),
                    Role = "Admin"
                };

                string json = JsonSerializer.Serialize(loginData);
                StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PostAsync(ApiConfig.BaseUrl + "Users/login", content);

                if (response.IsSuccessStatusCode)
                {
                    MainForm mainForm = new MainForm();
                    mainForm.Show();
                    this.Hide();
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show("Invalid username or password.\n\nBackend says:\n" + error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cannot connect to backend.\n\n" + ex.Message);
            }
        }
        private void LoginForm_Load(object sender, EventArgs e)
        {
            
        }
    }
}