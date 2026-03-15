using MySql.Data.MySqlClient;
using PharmaCare.models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace PharmaCare
{
    public partial class login_Interface : Form
    {
        public login_Interface()
        {
            InitializeComponent();
        }
        private const int WM_LBUTTONDOWN = 0xA1;
        private const int HT_CAPTION = 0x2;

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        private void login_Interface_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private async void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(userName.Text) || string.IsNullOrWhiteSpace(userPass.Text))
            {
                MessageBox.Show("Please enter both Mobile Number and Password.");
                return;
            }

            try
            {
                var client = new HttpClient();
                client.Timeout = TimeSpan.FromSeconds(30);

                var loginData = new
                {
                    mobileNumber = userName.Text.Trim(),
                    password = userPass.Text.Trim()
                };

                var response = await client.PostAsJsonAsync(
                    "https://localhost:7028/api/Users/login",
                    loginData);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<TokenResponse>();

                    if (result == null || string.IsNullOrWhiteSpace(result.token))
                    {
                        MessageBox.Show("Invalid response from server.");
                        return;
                    }

                    string token = result.token;

                    MessageBox.Show("Login successful!");

                    SessionManager.JwtToken = token;  // Save token

                    var handler = new JwtSecurityTokenHandler();
                    var jwtToken = handler.ReadJwtToken(token);

                    string fullName = jwtToken.Claims.First(c => c.Type == "FullName").Value;
                    string email = jwtToken.Claims.First(c => c.Type == "Email").Value;
                    string mobile = jwtToken.Claims.First(c => c.Type == "MobileNumber").Value;
                    string role = jwtToken.Claims
                        .FirstOrDefault(c => c.Type == "role" || c.Type == ClaimTypes.Role)
                        ?.Value;

                    if (string.IsNullOrWhiteSpace(role))
                    {
                        MessageBox.Show("Something went wrong.");
                        return;
                    }

                    MainUI dash = new MainUI(role, fullName, email, mobile);
                    this.Close();
                    dash.Show();
                }
                else
                {
                    MessageBox.Show("Invalid login");
                }
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show($"Network error: Unable to connect to the server.\n{ex.Message}", "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (TaskCanceledException)
            {
                MessageBox.Show("The request timed out. Please try again.", "Timeout Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred during login:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void button1_Click_1(object sender, EventArgs e)
        {
            Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_MouseDown(object sender, MouseEventArgs e)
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

        private void login1_Click(object sender, EventArgs e)
        {

        }

        private void forgetPass_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("Please contact to admin!");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (userPass.PasswordChar == '\0')
            {
                button1.BringToFront();
                userPass.PasswordChar = '*';
            }
        }

        private void button1_Click_2(object sender, EventArgs e)
        {
            if (userPass.PasswordChar == '*')
            {
                button3.BringToFront();
                userPass.PasswordChar = '\0';
            }
        }

        private void userName_TextChanged(object sender, EventArgs e)
        {
            // this is text box for login id 
        }

        private void userPass_TextChanged(object sender, EventArgs e)
        {
            // this is text box for password
        }
    }
}
