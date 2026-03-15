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
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PharmaCare
{
    public partial class mngEvent : UserControl
    {
        public mngEvent()
        {
            InitializeComponent();
            InitializeAutoCompleteForMedicineOrCategory();
            LoadOngoingEvent();
            eventDisBox.KeyPress += eventDisBox_KeyPress;
            eventExpDateBox.Leave += eventExpDateBox_Leave;
        }

        private async Task InitializeAutoCompleteForMedicineOrCategory()
        {
            try
            {
                using var client = new HttpClient { BaseAddress = new Uri("https://localhost:7028/") };
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);

                var response = await client.GetAsync("api/Events/options");
                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Failed to load medicine/category suggestions.");
                    return;
                }

                var options = await response.Content.ReadFromJsonAsync<List<string>>() ?? new List<string>();
                var autoCompleteData = new AutoCompleteStringCollection();
                autoCompleteData.AddRange(options.ToArray());

                eventSelecMedBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                eventSelecMedBox.AutoCompleteSource = AutoCompleteSource.CustomSource;
                eventSelecMedBox.AutoCompleteCustomSource = autoCompleteData;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[InitializeAutoCompleteForMedicineOrCategory] {ex}");
                MessageBox.Show("Unexpected error while loading autocomplete data.");
            }
        }


        private async Task LoadOngoingEvent()
        {
            try
            {
                using var client = new HttpClient { BaseAddress = new Uri("https://localhost:7028/") };
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);

                var response = await client.GetAsync("api/Events/ongoing");
                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Failed to load ongoing event.");
                    return;
                }

                using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
                var root = doc.RootElement;

                if (root.TryGetProperty("eventName", out var eventName))
                {
                    var target = root.GetProperty("medicineOrCategory").GetString();
                    var discount = root.GetProperty("discountPercentage").GetInt32();

                    label3.Text = eventName.GetString() ?? "";
                    label8.Text = $"{discount}% Off";
                    label1.Text = $"Medicine Type: {target}";
                }
                else
                {
                    label3.Text = "No event for now";
                    label8.Text = "";
                    label1.Text = "";
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LoadOngoingEvent] {ex}");
                MessageBox.Show("Unexpected error while loading ongoing event.");
            }
        }

        private void eventDisBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }


        private void eventDisBox_TextChanged(object sender, EventArgs e)
        {
           
            if (!string.IsNullOrEmpty(eventDisBox.Text))
            {
                if (!int.TryParse(eventDisBox.Text, out int discount) || discount < 0 || discount > 100)
                {
                    MessageBox.Show("Please enter a valid discount percentage between 0 and 100.");
                    eventDisBox.Clear();
                }
            }
        }



        private void eventExpDateBox_Leave(object sender, EventArgs e)
        {
           
            if (!DateTime.TryParse(eventExpDateBox.Text, out _))
            {
                MessageBox.Show("Invalid expiry date format.");
                eventExpDateBox.Focus();
            }
        }

        private void Earnings_Click(object sender, EventArgs e)
        {
           
        }

        private void label5_Click(object sender, EventArgs e)
        {
           
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
           
        }

        private void mngEvent_Load(object sender, EventArgs e)
        {

            _ = LoadOngoingEvent();
        }

        private void eventNmeBtn_TextChanged(object sender, EventArgs e)
        {
            // this is text box where event name should be written
        }

        private void eventSelecMedBox_TextChanged(object sender, EventArgs e)
        {

        }

       

        private void eventExpDateBox_TextChanged(object sender, EventArgs e)
        {
            

        }

        private void label3_Click(object sender, EventArgs e)
        {
            
        }

        private void label1_Click(object sender, EventArgs e)
        {
            
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private async void addEventBtn_Click(object sender, EventArgs e)
        {
            try
            {
                string eventName = eventNmeBtn.Text.Trim();
                string medicineOrCategory = eventSelecMedBox.Text.Trim();
                string discountText = eventDisBox.Text.Trim();
                string expiryDateText = eventExpDateBox.Text.Trim();

                if (string.IsNullOrWhiteSpace(eventName) ||
                    string.IsNullOrWhiteSpace(medicineOrCategory) ||
                    string.IsNullOrWhiteSpace(discountText) ||
                    string.IsNullOrWhiteSpace(expiryDateText))
                {
                    MessageBox.Show("All fields are required.");
                    return;
                }

                if (!int.TryParse(discountText, out int discount) || discount < 0 || discount > 100)
                {
                    MessageBox.Show("Discount percentage must be between 0 and 100.");
                    return;
                }

                if (!DateTime.TryParse(expiryDateText, out DateTime expiryDate))
                {
                    MessageBox.Show("Invalid expiry date.");
                    return;
                }

                using var client = new HttpClient { BaseAddress = new Uri("https://localhost:7028/") };
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);

                var payload = new CreateEventDto
                {
                    EventName = eventName,
                    MedicineOrCategory = medicineOrCategory,
                    DiscountPercentage = discount,
                    ExpiryDate = expiryDate
                };

                var response = await client.PostAsJsonAsync("api/Events", payload);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show(string.IsNullOrWhiteSpace(error) ? "Failed to add event." : error);
                    return;
                }

                MessageBox.Show("Event added successfully.");
                await LoadOngoingEvent();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[addEventBtn_Click] {ex}");
                MessageBox.Show("Unexpected error while adding event.");
            }
        }

        private async void delEventBtn_Click(object sender, EventArgs e)
        {
            try
            {
                using var client = new HttpClient { BaseAddress = new Uri("https://localhost:7028/") };
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);

                var response = await client.DeleteAsync("api/Events/ongoing");

                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    MessageBox.Show("No ongoing event found.");
                    await LoadOngoingEvent();
                    return;
                }

                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Failed to delete ongoing event.");
                    return;
                }

                MessageBox.Show("Ongoing event deleted successfully.");
                await LoadOngoingEvent();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[delEventBtn_Click] {ex}");
                MessageBox.Show("Unexpected error while deleting event.");
            }
        }
    }
}
