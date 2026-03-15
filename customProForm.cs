using PharmaCare.DTOs;
using PharmaCare.models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PharmaCare
{
    public partial class customProForm : UserControl
    {
        private const string BaseUrl = "https://localhost:7028/";

        public customProForm()
        {
            InitializeComponent();
        }

        private async Task LoadRecentTransactions()
        {
            try
            {
                using var client = new HttpClient();
                client.BaseAddress = new Uri(BaseUrl);
                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);

                var response = await client.GetAsync("api/Transactions/recent?take=10");

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Failed to load recent transactions: {error}");
                    return;
                }

                var data = await response.Content.ReadFromJsonAsync<List<RecentTransactionDto>>();
                if (data == null)
                    return;

                BindTransactionsToGrid(data);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading recent transactions: " + ex.Message);
            }
        }

        private async Task SearchTransactions(string customerName)
        {
            if (string.IsNullOrWhiteSpace(customerName))
            {
                MessageBox.Show("Please enter customer name.");
                return;
            }

            try
            {
                using var client = new HttpClient();
                client.BaseAddress = new Uri(BaseUrl);
                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);

                var url = $"api/Transactions/search?customerName={Uri.EscapeDataString(customerName)}&take=50";
                var response = await client.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Failed to search transactions: {error}");
                    return;
                }

                var results = await response.Content.ReadFromJsonAsync<List<RecentTransactionDto>>();
                if (results == null)
                    return;

                BindTransactionsToGrid(results);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while searching transactions: " + ex.Message);
            }
        }

        private void BindTransactionsToGrid(List<RecentTransactionDto> data)
        {
            cutomHisDGV.DataSource = null;
            cutomHisDGV.DataSource = data;

            cutomHisDGV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            cutomHisDGV.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            if (cutomHisDGV.Columns["TransactionDate"] != null)
                cutomHisDGV.Columns["TransactionDate"].HeaderText = "Date";
            if (cutomHisDGV.Columns["CustomerName"] != null)
                cutomHisDGV.Columns["CustomerName"].HeaderText = "Customer Name";
            if (cutomHisDGV.Columns["MedicineName"] != null)
                cutomHisDGV.Columns["MedicineName"].HeaderText = "Medicine";
            if (cutomHisDGV.Columns["Quantity"] != null)
                cutomHisDGV.Columns["Quantity"].HeaderText = "Quantity";
            if (cutomHisDGV.Columns["TotalAmount"] != null)
                cutomHisDGV.Columns["TotalAmount"].HeaderText = "Total Amount (Rs)";
        }

        private async void customProForm_Load(object sender, EventArgs e)
        {
            await LoadRecentTransactions();
        }

        private async void customSerarchText_TextChangedAsync(object sender, EventArgs e)
        {
            string customerName = customSerarchText.Text.Trim();

            if (string.IsNullOrEmpty(customerName))
                await LoadRecentTransactions();
            else
                await SearchTransactions(customerName);
        }

        private async void customSearchBtn_ClickAsync(object sender, EventArgs e)
        {
            string customerName = customSerarchText.Text.Trim();

            if (string.IsNullOrEmpty(customerName))
                await LoadRecentTransactions();
            else
                await SearchTransactions(customerName);
        }

        private void cutomHisDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}