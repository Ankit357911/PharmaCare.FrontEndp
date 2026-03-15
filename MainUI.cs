using MySql.Data.MySqlClient;
using Newtonsoft.Json;
using PharmaCare.DTOs;
using PharmaCare.models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Runtime.Versioning;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace PharmaCare
{

    public partial class MainUI : Form
    {
        private Timer timer;
        private Color defaultColor;
        private Color hoverColor = Color.FromArgb(255, 165, 0);
        private AutoCompleteStringCollection autoCompleteSource;
        private string placeholderText = "Search for medicine...";
        private string loggedInAccountType, Full, Email, MblNum;

        private const int WM_LBUTTONDOWN = 0xA1;
        private const int HT_CAPTION = 0x2;

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool ReleaseCapture();


        public MainUI(string accountType, string fullName, string email, string mblNum)
        {
            InitializeComponent();
            InitializeCustomComponents();
            _ = InitializeAutoComplete();
            InitializeDataGridView();
            _ = LoadOngoingEvent();
            loggedInAccountType = accountType;
            Full = fullName;
            Email = email;
            MblNum = mblNum;
            ToggleAdminButtonAccess();
            greetUser.Text = $"Hi {fullName}!";
            timer = new Timer();
            timer.Interval = 1000;
            timer.Tick += Timer_Tick;
            timer.Start();
            label15.Font = new Font("Segoe UI", 18, FontStyle.Regular);
            label16.Font = new Font("Roboto", 16, FontStyle.Bold);

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            billQuant.KeyPress += new KeyPressEventHandler(billQuant_KeyPress);

            billSelecMed.ReadOnly = true;
            billStock.ReadOnly = true;
            billAmt.ReadOnly = true;
            mnufacDateDisplay.ReadOnly = true;
            expiryDateDisplay.ReadOnly = true;

           
            medSearchText.Text = placeholderText;
            medSearchText.ForeColor = Color.Gray;

           
            medSearchText.Enter += new EventHandler(medSearchText_Enter);
            medSearchText.Leave += new EventHandler(medSearchText_Leave);
            medSearchText.KeyDown += new KeyEventHandler(medSearchText_KeyDown);


    }

        private async Task LoadOngoingEvent()
        {
            using var client = new HttpClient();
            client.BaseAddress = new Uri("https://localhost:7028/");

            // Attaching JWT token
            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue(
                    "Bearer",
                    SessionManager.JwtToken
                );

            var response = await client.GetAsync("api/Events/ongoing");

            if (!response.IsSuccessStatusCode)
            {
                label13.Text = "Error loading event";
                label12.Text = "";
                label11.Text = "";
                return;
            }

            var json = await response.Content.ReadAsStringAsync();
            var obj = Newtonsoft.Json.JsonConvert.DeserializeObject<EventResponse>(json);

            if (obj.message != null)
            {
                label13.Text = obj.message;
                label12.Text = "";
                label11.Text = "";
            }
            else
            {
                label13.Text = obj.eventName;
                label12.Text = $"{obj.discountPercentage}% Off";
                label11.Text = $"Medicine Type: {obj.medicineOrCategory}";
            }
        }


        private void Timer_Tick(object sender, EventArgs e)
        {
           
            DateTime utcTime = DateTime.UtcNow;

           
            TimeSpan nepaliOffset = new TimeSpan(5, 45, 0);
            DateTime nepaliTime = utcTime.Add(nepaliOffset);

          
            label15.Text = nepaliTime.ToString("yyyy-MM-dd"); 
            label16.Text = nepaliTime.ToString("hh:mm:ss tt"); 
        }


        private void ToggleAdminButtonAccess()
        {
            if (loggedInAccountType != "Admin")
            {
               
                adminBtn.Enabled = false;
                adminBtn.Visible = false; 
            }
        }

        private void InitializeCustomComponents()
        {
            defaultColor = userButton.BackColor;

            userButton.MouseEnter += new EventHandler(userButton_MouseEnter);
            userButton.MouseLeave += new EventHandler(userButton_MouseLeave);
        }

        private async Task InitializeAutoComplete()
        {
            autoCompleteSource = new AutoCompleteStringCollection();

            using var client = new HttpClient();
            client.BaseAddress = new Uri("https://localhost:7028/");

            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue(
                    "Bearer",
                    SessionManager.JwtToken
                );

            var response = await client.GetAsync("api/Medicines/names");

            if (!response.IsSuccessStatusCode)
                return;

            var medicines = await response.Content.ReadFromJsonAsync<List<string>>();

            foreach (var name in medicines)
            {
                autoCompleteSource.Add(name);
            }

            medSearchText.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            medSearchText.AutoCompleteSource = AutoCompleteSource.CustomSource;
            medSearchText.AutoCompleteCustomSource = autoCompleteSource;
        }



        private void exitButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dashBoard_Load(object sender, EventArgs e)
        {

        }

        private void userButton_MouseEnter(object sender, EventArgs e)
        {
            userButton.BackColor = hoverColor;
        }

        private void userButton_MouseLeave(object sender, EventArgs e)
        {
            userButton.BackColor = defaultColor;
        }

        private void userButton_Click(object sender, EventArgs e)
        {
            LoadUserControl(new userProfile(loggedInAccountType,Full, Email, MblNum));
        }

        private void mngMedBtn_Click(object sender, EventArgs e)
        {
            LoadUserControl(new mngMedForm());
        }

        public void LoadUserControl(UserControl userControl)
        {
            
            newWindPanel.BringToFront();
            newWindPanel.Controls.Clear();

            
            userControl.Dock = DockStyle.Fill; 
            newWindPanel.Controls.Add(userControl);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void medSearchBtn_Click(object sender, EventArgs e)
        {
           
            string selectedMedicine = medSearchText.Text.ToLower(); 

           
            if (autoCompleteSource.Cast<string>().Any(med => med.ToLower() == selectedMedicine))
            {
                
                billSelecMed.Text = medSearchText.Text;
            }
            else
            {
                MessageBox.Show("Please select a valid medicine from the list.");
            }
        }


        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void medSearchText_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void medSearchText_Enter(object sender, EventArgs e)
        {
            if (medSearchText.Text == placeholderText)
            {
                medSearchText.Text = "";
                medSearchText.ForeColor = Color.Black;
            }
        }

        private void medSearchText_Leave(object sender, EventArgs e)
        {
           
            if (string.IsNullOrWhiteSpace(medSearchText.Text))
            {
                medSearchText.Text = placeholderText;
                medSearchText.ForeColor = Color.Gray;
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void billSelecMed_TextChanged(object sender, EventArgs e)
        {
          
            string selectedMedicine = billSelecMed.Text;

            _ = LoadMedicineDetails(selectedMedicine);
        }

        private async Task LoadMedicineDetails(string medicineName)
        {
            using var client = new HttpClient();
            client.BaseAddress = new Uri("https://localhost:7028/");

            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue(
                    "Bearer",
                    SessionManager.JwtToken
                );

            var response = await client.GetAsync($"api/Medicines/details/{medicineName}");

            if (!response.IsSuccessStatusCode)
                return;

            var data = await response.Content.ReadFromJsonAsync<MedicineDetailsDto>();

            billPrice.Text = data.FinalPrice.ToString("N2");
            billStock.Text = data.Stock.ToString();
            mnufacDateDisplay.Text = data.ManufacturingDate.ToShortDateString();
            expiryDateDisplay.Text = data.ExpiryDate.ToShortDateString();
            allowedDiscountTxt.Text = $"{data.DiscountPercentage}%";
        }

        private void ClearTextBoxes()
        {
            billPrice.Text = "";
            billStock.Text = "";
            mnufacDateDisplay.Text = "";
            expiryDateDisplay.Text = "";
            allowedDiscountTxt.Text = ""; 
        }




        private void billQuant_TextChanged(object sender, EventArgs e)
        {
            
            if (decimal.TryParse(billPrice.Text, NumberStyles.Currency, CultureInfo.CurrentCulture, out decimal price))
            {
                UpdateBillAmt(price);
            }
        }


        private void UpdateBillAmt(decimal price)
        {
            if (int.TryParse(billQuant.Text, out int quantity))
            {
                decimal amount = quantity * price;
                billAmt.Text = amount.ToString(); 
            }
            else
            {
                billAmt.Text = "0";
            }
        }


        private void billAmt_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void billStock_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void billAddBtn_Click(object sender, EventArgs e)
        {
           
            if (string.IsNullOrEmpty(billSelecMed.Text) || string.IsNullOrEmpty(billQuant.Text) || string.IsNullOrEmpty(billAmt.Text))
            {
                MessageBox.Show("Please fill in all required fields.");
                return;
            }

         
            DataGridViewRow row = new DataGridViewRow();
            row.CreateCells(dataGridView1);

          
            row.Cells[0].Value = billSelecMed.Text; 
            row.Cells[1].Value = billQuant.Text;
            row.Cells[2].Value = billAmt.Text; 

            dataGridView1.Rows.Add(row);

          
            UpdateTotalAmount();
        }


        private void InitializeDataGridView()
        {
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add("MedicineName", "Medicine Name");
            dataGridView1.Columns.Add("Quantity", "Quantity");
            dataGridView1.Columns.Add("Amount", "Amount");

            
            dataGridView1.Columns["Amount"].DefaultCellStyle.Format = "N2"; 
        }


        private void UpdateTotalAmount()
        {
            decimal totalAmount = 0;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[2].Value != null)
                {
                    decimal amount;
                    if (decimal.TryParse(row.Cells[2].Value.ToString(), out amount))
                    {
                        totalAmount += amount;
                    }
                }
            }

            totalAmountLabel.Text = $"Total Amount: {totalAmount:N2}";
        }


        private void billRstBtn_Click(object sender, EventArgs e)
        {
            billSelecMed.Clear();
            billQuant.Clear();
            billAmt.Clear();
            expiryDateDisplay.Clear();
            billStock.Clear();
            billCustNme.Clear();
            billCustMbl.Clear();
            mnufacDateDisplay.Clear();
            billPrice.Clear();
            medSearchText.Clear();
        }



        private void qtyup_Click(object sender, EventArgs e)
        {
          
            int qty;
            if (int.TryParse(billQuant.Text, out qty))
            {
                billQuant.Text = (qty + 1).ToString();
            }
            else
            {
                billQuant.Text = "1";
            }
        }

        private void qtydown_Click(object sender, EventArgs e)
        {
            
            int qty;
            if (int.TryParse(billQuant.Text, out qty) && qty > 1)
            {
                billQuant.Text = (qty - 1).ToString();
            }
            else
            {
                billQuant.Text = "1";
            }
        }

        private void billQuant_KeyPress(object sender, KeyPressEventArgs e)
        {
         
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void medSearchText_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
               
                string selectedMedicine = medSearchText.Text.ToLower(); 

               
                if (autoCompleteSource.Cast<string>().Any(med => med.ToLower() == selectedMedicine))
                {
                    
                    billSelecMed.Text = medSearchText.Text;
                }
                else
                {
                    MessageBox.Show("Please select a valid medicine from the list.");
                }

                e.Handled = true; 
                e.SuppressKeyPress = true;
            }
        }

        private void logOutBTN_Click(object sender, EventArgs e)
        {
            var confirmResult2 = MessageBox.Show(
                "Are you sure you want to log out?",
                "Confirm logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmResult2 == DialogResult.No)
            {
                return;
            }

            SessionManager.JwtToken = string.Empty;

            var login = new login_Interface();
            this.Hide();

            login.FormClosed += (_, __) => this.Close();
            login.Show();
        }

        private void newWindPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private async void billBtn_Click(object sender, EventArgs e)
        {
            await InitializeAutoComplete();
            await LoadOngoingEvent();
            MainUI d2 =  this;
            newWindPanel.Controls.Clear();
            if (d2 != null) {
                newWindPanel.SendToBack();
                return;
            } else
            {
                MainUI dash1 = new MainUI(loggedInAccountType, Full, Email, MblNum);
                dash1.Show();
                d2.Close();
            }
        }

        private void customProfileBtn_Click(object sender, EventArgs e)
        {
            LoadUserControl(new customProForm());
        }

        private void adminBtn_Click(object sender, EventArgs e)
        {
            try
            {
                LoadUserControl(new adminBtnForm(this));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to open admin section: " + ex.Message);
            }
           
        }

        private void earnBtn_Click(object sender, EventArgs e)
        {
            LoadUserControl(new earnBtnForm());
        }

        private void billCustMbl_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void mnufacDateDisplay_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void expiryDateDisplay_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void billCustNme_TextChanged(object sender, EventArgs e)
        {
           
        }

        private async void createBillBtn_Click(object sender, EventArgs e)
        {
            var confirmResult = MessageBox.Show(
                "Are you sure you want to create the bill?",
                "Confirm Bill Creation",
                MessageBoxButtons.YesNo);

            if (confirmResult == DialogResult.No)
                return;

            var items = new List<CreateTransactionItemDto>();

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow || row.Cells[0].Value == null)
                    continue;

                var medicineName = row.Cells[0].Value.ToString()?.Trim();
                if (string.IsNullOrWhiteSpace(medicineName))
                    continue;

                if (!int.TryParse(row.Cells[1].Value?.ToString(), out int quantity) || quantity <= 0)
                {
                    MessageBox.Show($"Invalid quantity for {medicineName}.");
                    return;
                }

                items.Add(new CreateTransactionItemDto
                {
                    MedicineName = medicineName,
                    Quantity = quantity
                });
            }

            if (items.Count == 0)
            {
                MessageBox.Show("No items to create a bill.");
                return;
            }

            var request = new CreateTransactionDto
            {
                CustomerName = string.IsNullOrWhiteSpace(billCustNme.Text) ? null : billCustNme.Text.Trim(),
                MobileNumber = string.IsNullOrWhiteSpace(billCustMbl.Text) ? null : billCustMbl.Text.Trim(),
                Items = items
            };

            try
            {
                using var client = new HttpClient();
                client.BaseAddress = new Uri("https://localhost:7028/");
                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);

                var response = await client.PostAsJsonAsync("api/Transactions", request);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Failed to create bill: {error}");
                    return;
                }

                var result = await response.Content.ReadFromJsonAsync<TransactionResponseDto>();

                MessageBox.Show($"Bill created successfully! Transaction: {result?.TransactionCode}");

                dataGridView1.Rows.Clear();
                billCustNme.Text = "";
                billCustMbl.Text = "";
                totalAmountLabel.Text = "Total Amount: Rs 0.00";
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while creating the bill: " + ex.Message);
            }
        }

        private void greetUser_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panel4_MouseDown_1(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {

                if (e.Clicks == 1 && e.Y <= this.Height && e.Y >= 0)
                {
                    ReleaseCapture();
                    SendMessage(this.Handle, WM_LBUTTONDOWN, HT_CAPTION, 0);
                }
            }
        }

        private decimal GetTotalAmount()
        {
            decimal totalAmount = 0;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue; 

                if (row.Cells[2].Value != null)
                {
                    string cellValue = row.Cells[2].Value.ToString().Trim();
                    decimal amount;

                    
                    string cleanValue = cellValue.Replace("$", "").Replace(",", "").Trim();

                 
                    if (decimal.TryParse(cleanValue, NumberStyles.Number, CultureInfo.InvariantCulture, out amount))
                    {
                        totalAmount += amount;
                    }
                    else
                    {
                        MessageBox.Show($"Invalid amount format in row {row.Index + 1}: {cellValue}");
                    }
                }
            }

            return totalAmount;
        }






        private void billPrice_TextChanged(object sender, EventArgs e)
        {

        }

        private void allowedDiscountTxt_TextChanged(object sender, EventArgs e)
        {
            
        }
    }
}
