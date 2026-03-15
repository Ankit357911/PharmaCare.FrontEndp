using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace PharmaCare
{
    public partial class loader : Form
    {
        private int dotCount = 2;
        private Timer exitTimer;

        public loader()
        {
            
            InitializeComponent();
            InitializeCustomComponents();
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            title.Parent = pictureBox1;
            title.BackColor = Color.Transparent;
            loadingTitle.Parent = pictureBox1;
            loadingTitle.BackColor = Color.Transparent;

            timer1.Interval = 500;
            timer1.Tick += new EventHandler(timer1_Tick);
            timer1.Start();

            exitTimer = new Timer();
            exitTimer.Interval = 5000;
            exitTimer.Tick += new EventHandler(exitTimer_Tick);
            exitTimer.Start();
        }

        private void InitializeCustomComponents()
        {
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            dotCount = (dotCount + 1) % 3; 
            string dots = new string('.', dotCount + 1);
            loadingTitle.Text = "Loading" + dots;
        }

        private void exitTimer_Tick(object sender, EventArgs e)
        {
            timer1.Stop();
            exitTimer.Stop();

            login_Interface login = new login_Interface();
            login.Show();

            this.Hide();
        }

        private void title_Click(object sender, EventArgs e)
        {
        }

        private void loadingTitle_Click(object sender, EventArgs e)
        {
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
