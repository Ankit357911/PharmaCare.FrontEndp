using PharmaCare.DTOs;
using PharmaCare.models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PharmaCare
{
    public partial class mngAcc : UserControl
    {
        public mngAcc()
        {
            InitializeComponent();
            _ = LoadStaffAccounts();
            updtNDelSelecAccText.ReadOnly = true;
        }

        private int? _selectedStaffAccountId;
        private async Task LoadStaffAccounts()
        {
            try
            {
                using var client = new HttpClient { BaseAddress = new Uri("https://localhost:7028/") };
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);

                var response = await client.GetAsync("api/Users/staff");
                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Failed to load staff accounts.");
                    return;
                }

                var staffAccounts = await response.Content.ReadFromJsonAsync<List<StaffAccountDto>>() ?? new();
                dataGridView1.DataSource = staffAccounts;

                if (dataGridView1.Columns.Contains("AccountId"))
                    dataGridView1.Columns["AccountId"].Visible = false;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LoadStaffAccounts] {ex}");
                MessageBox.Show("Unexpected error while loading staff accounts.");
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dataGridView1.Rows[e.RowIndex];

            _selectedStaffAccountId = Convert.ToInt32(row.Cells["AccountId"].Value);
            updtNDelSelecAccText.Text = row.Cells["FullName"]?.Value?.ToString() ?? string.Empty;
            updtmblNum.Text = row.Cells["MobileNumber"]?.Value?.ToString() ?? string.Empty;
            updtEmail.Text = row.Cells["Email"]?.Value?.ToString() ?? string.Empty;
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        

        private void mngAcc_Load(object sender, EventArgs e)
        {
            _ = LoadStaffAccounts();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            // this is selected account text box in update and delete SECtion user should get account name after clicking in datagridview
        }

        private void mngAccFName_TextChanged(object sender, EventArgs e)
        {
            // this text box for person full name while creating account
        }

        private void mngAccMblNo_TextChanged(object sender, EventArgs e)
        {
            // this text box for person mobile number while creating account
        }

        private void mngAccPass_TextChanged(object sender, EventArgs e)
        {
            // this text box for person accounts password while creating account
        }

        private void mngAccEmail_TextChanged(object sender, EventArgs e)
        {
            // this text box for person email address while creating account
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }


        private async void addAccAddBtn_Click(object sender, EventArgs e)
        {
            try
            {
                string fullName = mngAccFName.Text.Trim();
                string mobileNumber = mngAccMblNo.Text.Trim();
                string email = mngAccEmail.Text.Trim();
                string password = mngAccPass.Text.Trim();

                if (string.IsNullOrWhiteSpace(fullName) ||
                    string.IsNullOrWhiteSpace(mobileNumber) ||
                    string.IsNullOrWhiteSpace(password))
                {
                    MessageBox.Show("Please fill in required fields.");
                    return;
                }

                using var client = new HttpClient { BaseAddress = new Uri("https://localhost:7028/") };
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);

                var payload = new CreateStaffAccountDto
                {
                    FullName = fullName,
                    MobileNumber = mobileNumber,
                    Email = string.IsNullOrWhiteSpace(email) ? null : email,
                    Password = password
                };

                var response = await client.PostAsJsonAsync("api/Users/staff", payload);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show(string.IsNullOrWhiteSpace(error) ? "Failed to add account." : error);
                    return;
                }

                MessageBox.Show("Account added successfully.");
                await LoadStaffAccounts();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[addAccAddBtn_Click] {ex}");
                MessageBox.Show("Unexpected error while adding account.");
            }
        }


        private async void updtAccUpdtBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedStaffAccountId == null)
                {
                    MessageBox.Show("Please select an account to update.");
                    return;
                }

                var fullName = updtNDelSelecAccText.Text.Trim();
                var mobile = updtmblNum.Text.Trim();
                var email = updtEmail.Text.Trim();
                var password = updtPass.Text.Trim();

                if (string.IsNullOrWhiteSpace(fullName) ||
                    string.IsNullOrWhiteSpace(mobile) ||
                    string.IsNullOrWhiteSpace(email) ||
                    string.IsNullOrWhiteSpace(password))
                {
                    MessageBox.Show("Please fill in all fields.");
                    return;
                }

                using var client = new HttpClient { BaseAddress = new Uri("https://localhost:7028/") };
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);

                var payload = new UpdateStaffAccountDto
                {
                    FullName = fullName,
                    MobileNumber = mobile,
                    Email = email,
                    Password = password
                };

                var response = await client.PutAsJsonAsync($"api/Users/staff/{_selectedStaffAccountId.Value}", payload);

                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    MessageBox.Show("Staff account not found.");
                    return;
                }

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show(string.IsNullOrWhiteSpace(error) ? "Failed to update account." : error);
                    return;
                }

                MessageBox.Show("Account updated successfully.");
                await LoadStaffAccounts();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[updtAccUpdtBtn_Click] {ex}");
                MessageBox.Show("Unexpected error while updating account.");
            }
        }

        private async void delAccDelBTN_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedStaffAccountId == null)
                {
                    MessageBox.Show("Please select an account to delete.");
                    return;
                }

                var confirm = MessageBox.Show(
                    "Are you sure you want to delete this account?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirm != DialogResult.Yes) return;

                using var client = new HttpClient { BaseAddress = new Uri("https://localhost:7028/") };
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);

                var response = await client.DeleteAsync($"api/Users/staff/{_selectedStaffAccountId.Value}");

                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    MessageBox.Show("Staff account not found.");
                    return;
                }

                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Failed to delete account.");
                    return;
                }

                MessageBox.Show("Account deleted successfully.");
                _selectedStaffAccountId = null;
                await LoadStaffAccounts();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[delAccDelBTN_Click] {ex}");
                MessageBox.Show("Unexpected error while deleting account.");
            }
        }
    }
}
