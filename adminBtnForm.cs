using MySql.Data.MySqlClient;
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
using System.Windows.Forms.DataVisualization.Charting;

namespace PharmaCare
{
    public partial class adminBtnForm : UserControl
    {
        private MainUI mainDashboard;
        public adminBtnForm(MainUI dashboardForm)
        {
            InitializeComponent();
            mainDashboard = dashboardForm;
            InitializeChartAppearance();
            newWindPanel1.SendToBack();
        }

        private void InitializeChartAppearance()
        {
            chart1.ChartAreas.Clear();
            chart1.Legends.Clear();
            chart1.Series.Clear();

            var area = new ChartArea("profitChart");
            area.AxisX.LabelStyle.ForeColor = Color.White;
            area.AxisY.LabelStyle.ForeColor = Color.White;
            area.AxisX.LineColor = Color.White;
            area.AxisY.LineColor = Color.White;
            area.AxisX.MajorGrid.LineColor = Color.Gray;
            area.AxisY.MajorGrid.LineColor = Color.Gray;
            area.AxisX.IntervalAutoMode = IntervalAutoMode.VariableCount;
            area.AxisX.LabelStyle.Angle = -45;
            area.AxisY.LabelStyle.Format = "N2";
            chart1.ChartAreas.Add(area);

            var legend = new Legend("Legend1")
            {
                BackColor = Color.FromArgb(46, 51, 73),
                ForeColor = Color.Gainsboro
            };
            chart1.Legends.Add(legend);
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private async Task LoadMostSoldMedicine()
        {
            try
            {
                using var client = new HttpClient { BaseAddress = new Uri("https://localhost:7028/") };
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);

                var response = await client.GetAsync("api/Transactions/most-sold");

                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    label5.Text = "No data available";
                    label4.Text = "N/A";
                    return;
                }

                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Failed to load most sold medicine.");
                    return;
                }

                var result = await response.Content.ReadFromJsonAsync<MostSoldMedicineDto>();
                if (result == null)
                {
                    label5.Text = "No data available";
                    label4.Text = "N/A";
                    return;
                }

                label5.Text = result.MedicineName;
                label4.Text = result.TotalQuantity.ToString();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LoadMostSoldMedicine] {ex}");
                MessageBox.Show("Unexpected error while loading most sold medicine.");
            }
        }

        private async Task LoadWeeklyEarningsGraph()
        {
            try
            {
                using var client = new HttpClient { BaseAddress = new Uri("https://localhost:7028/") };
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);

                var response = await client.GetAsync("api/Transactions/weekly-earnings");
                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Failed to load weekly earnings graph.");
                    return;
                }

                var points = await response.Content.ReadFromJsonAsync<List<WeeklyEarningsPointDto>>() ?? new();
                var orderedPoints = points.OrderBy(x => x.Date).ToList();

                chart1.Series.Clear();
                chart1.Titles.Clear();

                if (orderedPoints.Count == 0)
                {
                    chart1.Titles.Add("No weekly earnings data available");
                    chart1.Invalidate();
                    return;
                }

                var earningsSeries = new Series("Weekly Earnings")
                {
                    ChartType = SeriesChartType.Line,
                    BorderWidth = 2,
                    ChartArea = "profitChart",
                    Legend = "Legend1",
                    XValueType = ChartValueType.String,
                    YValueType = ChartValueType.Double,
                    IsXValueIndexed = true,
                    IsValueShownAsLabel = false,
                    Color = Color.FromArgb(0, 126, 249),
                    MarkerStyle = MarkerStyle.Circle,
                    MarkerSize = 6
                };

                foreach (var p in orderedPoints)
                {
                    earningsSeries.Points.AddXY(p.Date.ToString("MM-dd"), Convert.ToDouble(p.Earnings));
                }

                chart1.Series.Add(earningsSeries);
                chart1.ChartAreas["profitChart"].AxisX.Interval = 1;
                chart1.Invalidate();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LoadWeeklyEarningsGraph] {ex}");
                MessageBox.Show("Unexpected error while loading weekly earnings graph.");
            }
        }


        private async void adminBtnForm_Load(object sender, EventArgs e)
        {
            await LoadOngoingEvent();
            await LoadMostSoldMedicine();
            await LoadWeeklyEarningsGraph();
        }

        private void LoadUserControl1(UserControl userControl)
        {
            
            newWindPanel1.Controls.Clear();

           
            newWindPanel1.Size = new System.Drawing.Size(722, 534);
            newWindPanel1.BringToFront();

         
            userControl.Size = newWindPanel1.ClientSize; 
            userControl.Dock = DockStyle.Fill;     

           
            newWindPanel1.Controls.Add(userControl);
        }



        private void panel31_Paint(object sender, PaintEventArgs e)
        {

        }


        private void adminMngAccbtn_Click_1(object sender, EventArgs e)
        {
           
            if (mainDashboard != null)
            {
                mainDashboard.LoadUserControl(new mngAcc());
            }
        }

        private void mngEventBtn_Click(object sender, EventArgs e)
        {
            // LoadUserControl1(new mngEvent());
            if (mainDashboard != null)
            {
                mainDashboard.LoadUserControl(new mngEvent());
            }
        }

        private void newWindPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void chart1_Click(object sender, EventArgs e)
        {
            
        }

        private void label5_Click(object sender, EventArgs e)
        {
            
        }

        private void label4_Click(object sender, EventArgs e)
        {
           
        }

        private void label8_Click(object sender, EventArgs e)
        {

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
                    var medicineOrCategory = root.GetProperty("medicineOrCategory").GetString();
                    var discount = root.GetProperty("discountPercentage").GetInt32();

                    label3.Text = eventName.GetString() ?? "";
                    label8.Text = $"{discount}% Off";
                    label1.Text = $"Medicine Type: {medicineOrCategory}";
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
                MessageBox.Show("Unexpected error while loading event.");
            }
        }
    }
}
