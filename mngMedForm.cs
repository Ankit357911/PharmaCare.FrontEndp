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
    public partial class mngMedForm : UserControl
    {
        private string placeholderText = "Search for medicine...";
        public mngMedForm()
        {
            InitializeComponent();
            mngUpdtSelecMed.ReadOnly = true;
            mngUpdtStock.ReadOnly = true;
            mngRmvSelecMed.ReadOnly = true;
            mngRmvStock.ReadOnly = true;
            mngMedSearchText.Text = placeholderText;
        

            mngMedSearchText.Enter += new EventHandler(mngMedSearchText_Enter);

        }

        private void mngMedForm_Load(object sender, EventArgs e)
        {
            LoadCategories();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private async Task LoadCategories()
        {
            using var client = new HttpClient { BaseAddress = new Uri("https://localhost:7028/") };
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);

            var response = await client.GetAsync("api/Medicines/categories");

            if (!response.IsSuccessStatusCode)
            {
                MessageBox.Show("Failed to load categories.");
                return;
            }

            var categoryData = await response.Content.ReadFromJsonAsync<List<MedicineCategoryItem>>();

            if (categoryData == null || categoryData.Count == 0)
            {
                MessageBox.Show("No categories found. Please add categories first.");
                return;
            }

            mngAddCtgCmbo.DataSource = categoryData;
            mngAddCtgCmbo.DisplayMember = "CategoryName";
            mngAddCtgCmbo.ValueMember = "CategoryId";

            mngAddCtgCmbo.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            mngAddCtgCmbo.AutoCompleteSource = AutoCompleteSource.ListItems;
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void mngMedStk_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void mngUpdtSelecMed_TextChanged(object sender, EventArgs e)
        {

        }

        private void mngRate_TextChanged(object sender, EventArgs e)
        {

        }

        private void mngUpdtStock_TextChanged(object sender, EventArgs e)
        {

        }

        private void mngUpdtAdStock_TextChanged(object sender, EventArgs e)
        {

        }

        private async void mngUpdtAddBtn_Click(object sender, EventArgs e)
        {
            string medicineName = mngUpdtSelecMed.Text?.Trim();

            if (string.IsNullOrWhiteSpace(medicineName))
            {
                MessageBox.Show("Please select a medicine.");
                return;
            }

            if (!decimal.TryParse(mngRate.Text, out var newRate) ||
                !int.TryParse(mngUpdtAdStock.Text, out var addToStock))
            {
                MessageBox.Show("Invalid input for rate or stock.");
                return;
            }

            using var client = new HttpClient { BaseAddress = new Uri("https://localhost:7028/") };
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);

            var payload = new
            {
                MedicineName = medicineName,
                NewSellingRate = newRate,
                AddToStock = addToStock
            };

            var response = await client.PutAsJsonAsync("api/Medicines/update-rate-stock", payload);

            if (response.IsSuccessStatusCode)
                MessageBox.Show("Medicine updated successfully!");
            else
                MessageBox.Show($"Failed to update medicine. ({(int)response.StatusCode})");
        }

        private void mngRmvSelecMed_TextChanged(object sender, EventArgs e)
        {

        }

        private void mngRmvRmvStock_TextChanged(object sender, EventArgs e)
        {

        }

        private async void rmvAllChkbox_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (!rmvAllChkbox.Checked)
                {
                    mngRmvRmvStock.Clear();
                    return;
                }

                string medicineName = mngRmvSelecMed.Text.Trim();
                if (string.IsNullOrWhiteSpace(medicineName))
                {
                    MessageBox.Show("Please enter a medicine name.");
                    rmvAllChkbox.Checked = false;
                    return;
                }

                using var client = new HttpClient { BaseAddress = new Uri("https://localhost:7028/") };
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);

                var response = await client.GetAsync($"api/Medicines/stock/{Uri.EscapeDataString(medicineName)}");

                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    MessageBox.Show("Medicine not found.");
                    rmvAllChkbox.Checked = false;
                    return;
                }

                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Failed to load medicine stock.");
                    rmvAllChkbox.Checked = false;
                    return;
                }

                var stockResult = await response.Content.ReadFromJsonAsync<MedicineStockDto>();
                if (stockResult == null)
                {
                    MessageBox.Show("Invalid stock response from server.");
                    rmvAllChkbox.Checked = false;
                    return;
                }

                mngRmvRmvStock.Text = stockResult.Stock.ToString();
            }
            catch (HttpRequestException ex)
            {
                Debug.WriteLine($"[rmvAllChkbox_CheckedChanged] Network/API error: {ex}");
                MessageBox.Show("Network error while loading stock.");
                rmvAllChkbox.Checked = false;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[rmvAllChkbox_CheckedChanged] Unexpected error: {ex}");
                MessageBox.Show("Unexpected error while loading stock.");
                rmvAllChkbox.Checked = false;
            }
        }


        private async void mngRmvBtn_Click(object sender, EventArgs e)
        {
            try
            {
                string medicineName = mngRmvSelecMed.Text.Trim();
                if (string.IsNullOrWhiteSpace(medicineName))
                {
                    MessageBox.Show("Please enter a medicine name.");
                    return;
                }

                if (!int.TryParse(mngRmvRmvStock.Text, out int removeFromStock))
                {
                    MessageBox.Show("Invalid input for stock quantity.");
                    return;
                }

                if (removeFromStock < 0)
                {
                    MessageBox.Show("Invalid input: Stock to remove cannot be negative.");
                    return;
                }

                var payload = new RemoveMedicineStockDto
                {
                    MedicineName = medicineName,
                    RemoveFromStock = removeFromStock,
                    RemoveAll = rmvAllChkbox.Checked
                };

                using var client = new HttpClient { BaseAddress = new Uri("https://localhost:7028/") };
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);

                var response = await client.PostAsJsonAsync("api/Medicines/remove-stock", payload);

                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    MessageBox.Show("Medicine not found.");
                    return;
                }

                if (response.StatusCode == HttpStatusCode.BadRequest)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show(string.IsNullOrWhiteSpace(error) ? "Invalid request." : error);
                    return;
                }

                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show($"Failed to update stock. ({(int)response.StatusCode})");
                    return;
                }

                var result = await response.Content.ReadFromJsonAsync<RemoveMedicineStockResultDto>();
                if (result == null)
                {
                    MessageBox.Show("Operation completed, but response parsing failed.");
                    return;
                }

                if (result.Deleted)
                    MessageBox.Show("Medicine removed completely.");
                else
                    MessageBox.Show($"Medicine stock updated. Remaining stock: {result.RemainingStock}");

                mngRmvRmvStock.Clear();
                rmvAllChkbox.Checked = false;
            }
            catch (HttpRequestException ex)
            {
                Debug.WriteLine($"[mngRmvBtn_Click] Network/API error: {ex}");
                MessageBox.Show("Network error while removing stock.");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[mngRmvBtn_Click] Unexpected error: {ex}");
                MessageBox.Show("Unexpected error while removing stock.");
            }
        }


        private void mngAddMed_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void mngAddCtgCmbo_SelectedIndexChanged(object sender, EventArgs e)
        {
         
        }

        private void mngAddPurchMed_TextChanged(object sender, EventArgs e)
        {

        }

        private async void mngAddBtn_Click(object sender, EventArgs e)
        {
            try
            {
                string medicineName = mngAddMed.Text.Trim();
                string category = mngAddCtgCmbo.Text.Trim();

                if (string.IsNullOrWhiteSpace(medicineName) || string.IsNullOrWhiteSpace(category))
                {
                    MessageBox.Show("Medicine name and category are required.");
                    return;
                }

                if (!decimal.TryParse(mngAddPurchMed.Text, out var purchaseRate) ||
                    !decimal.TryParse(mngAddSellMed.Text, out var sellingRate) ||
                    !int.TryParse(mngAddStkMed.Text, out var stock) ||
                    !DateTime.TryParse(manufacDateTextBx.Text, out var manufacturingDate) ||
                    !DateTime.TryParse(expDateTxtBox.Text, out var expiryDate))
                {
                    MessageBox.Show("Invalid input for rates, stock, or dates.");
                    return;
                }

                using var client = new HttpClient { BaseAddress = new Uri("https://localhost:7028/") };
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);

                var payload = new UpsertMedicineDto
                {
                    MedicineName = medicineName,
                    CategoryName = category,
                    PurchaseRate = purchaseRate,
                    SellingRate = sellingRate,
                    Stock = stock,
                    ManufacturingDate = manufacturingDate,
                    ExpiryDate = expiryDate
                };

                var response = await client.PostAsJsonAsync("api/Medicines/upsert", payload);

                if (response.StatusCode == HttpStatusCode.BadRequest)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show(string.IsNullOrWhiteSpace(error) ? "Invalid request." : error);
                    return;
                }

                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show($"Failed to add/update medicine. ({(int)response.StatusCode})");
                    return;
                }

                var result = await response.Content.ReadFromJsonAsync<UpsertMedicineResultDto>();
                if (result == null)
                {
                    MessageBox.Show("Operation succeeded, but response parsing failed.");
                    return;
                }

                MessageBox.Show(result.MedicineCreated
                    ? "Medicine added successfully."
                    : "Medicine already exists. Updated the existing entry.");
            }
            catch (HttpRequestException ex)
            {
                Debug.WriteLine($"[mngAddBtn_Click] Network/API error: {ex}");
                MessageBox.Show("Network error while adding/updating medicine.");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[mngAddBtn_Click] Unexpected error: {ex}");
                MessageBox.Show("Unexpected error while adding/updating medicine.");
            }
        }

        private async void mngMedSearchText_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string searchQuery = mngMedSearchText.Text.Trim();

                if (string.IsNullOrWhiteSpace(searchQuery))
                {
                    mngUpdtSelecMed.Clear();
                    mngRmvSelecMed.Clear();
                    mngRate.Clear();
                    mngUpdtStock.Clear();
                    mngRmvStock.Clear();
                    return;
                }

                using var client = new HttpClient { BaseAddress = new Uri("https://localhost:7028/") };
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);

                var response = await client.GetAsync($"api/Medicines/search?query={Uri.EscapeDataString(searchQuery)}&take=1");

                if (!response.IsSuccessStatusCode)
                {
                    return;
                }

                var medicines = await response.Content.ReadFromJsonAsync<List<MedicineSearchResultDto>>();
                var med = medicines?.FirstOrDefault();

                if (med != null)
                {
                    mngUpdtSelecMed.Text = med.Name;
                    mngRmvSelecMed.Text = med.Name;
                    mngRate.Text = med.SellingRate.ToString();
                    mngUpdtStock.Text = med.Stock.ToString();
                    mngRmvStock.Text = med.Stock.ToString();
                }
                else
                {
                    mngUpdtSelecMed.Clear();
                    mngRmvSelecMed.Clear();
                    mngRate.Clear();
                    mngUpdtStock.Clear();
                    mngRmvStock.Clear();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[mngMedSearchText_TextChanged] Unexpected error: {ex}");
            }
        }

        private void mngMedSearchText_Enter(object sender, EventArgs e)
        {
           
            if (mngMedSearchText.Text == placeholderText)
            {
                mngMedSearchText.Text = "";
                mngMedSearchText.ForeColor = Color.Black;
            }
        }
        private void manufacDateTextBx_TextChanged(object sender, EventArgs e)
        {
            // this is text box for manufacturing date 
        }

        private void expDateTxtBox_TextChanged(object sender, EventArgs e)
        {
            // this is text box for expiry date 
        }
    }
}
