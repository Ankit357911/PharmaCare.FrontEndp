using MySql.Data.MySqlClient;
using PharmaCare.DTOs;
using PharmaCare.models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PharmaCare
{
    public partial class earnBtnForm : UserControl
    {
        public earnBtnForm()
        {
            InitializeComponent();
            LoadEarningsAndProfit(); 
            LoadRecentTransactions();
        }

        private async Task LoadEarningsAndProfit()
        {
            try
            {
                using var client = new HttpClient { BaseAddress = new Uri("https://localhost:7028/") };
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);

                var response = await client.GetAsync("api/Earnings/summary/current");
                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Failed to load earnings summary.");
                    return;
                }

                var summary = await response.Content.ReadFromJsonAsync<EarningsSummaryDto>();
                if (summary == null)
                {
                    MessageBox.Show("Invalid earnings response.");
                    return;
                }

                var nepaliCulture = new CultureInfo("ne-NP");
                nepaliCulture.NumberFormat.CurrencySymbol = "रू";

                label2.Text = summary.WeeklyEarnings.ToString("C", nepaliCulture);
                label3.Text = summary.WeeklyProfit.ToString("C", nepaliCulture);

                thisMonthErnLbl.Text = summary.MonthlyEarnings.ToString("C", nepaliCulture);
                thisMonthProfitLbl.Text = summary.MonthlyProfit.ToString("C", nepaliCulture);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LoadEarningsAndProfit] {ex}");
                MessageBox.Show("Unexpected error while loading earnings.");
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {
           
        }

        private void thisMonthErnLbl_Click(object sender, EventArgs e)
        {
           
        }

        private void label3_Click(object sender, EventArgs e)
        {
           
        }

        private void thisMonthProfitLbl_Click(object sender, EventArgs e)
        {
           
        }

        private async Task LoadRecentTransactions()
        {
            try
            {
                using var client = new HttpClient { BaseAddress = new Uri("https://localhost:7028/") };
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);

                var response = await client.GetAsync("api/Transactions/recent?take=8");
                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Failed to load recent transactions.");
                    return;
                }

                var transactions = await response.Content.ReadFromJsonAsync<List<RecentTransactionDto>>();
                if (transactions == null)
                {
                    MessageBox.Show("Invalid recent transactions response.");
                    return;
                }

                dataGridView1.DataSource = transactions;

                dataGridView1.Columns["TransactionDate"].HeaderText = "Date";
                dataGridView1.Columns["MedicineName"].HeaderText = "Medicine";
                dataGridView1.Columns["Quantity"].HeaderText = "Quantity";
                dataGridView1.Columns["TotalAmount"].HeaderText = "Total Amount (Rs)";
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LoadRecentTransactions] {ex}");
                MessageBox.Show("Unexpected error while loading recent transactions.");
            }
        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void earnBtnForm_Load(object sender, EventArgs e)
        {

        }
    }
}
