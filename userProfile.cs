using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PharmaCare
{
    public partial class userProfile : UserControl
    {
        private string loggedInAccountType, Full, Email, MblNum;
        public userProfile(string accountType, string fullName, string email, string mblNum)
        {
            InitializeComponent();
            MakePictureBoxRound();
            loggedInAccountType = accountType;
            Full = fullName;
            Email = email;
            MblNum = mblNum;
            UserNameLabel.Text = $"User Name : {fullName}";
            contactLabel.Text = $"Contact : {mblNum}";
            roleLabel.Text = $"Role : {accountType}";
            emailLabel.Text = $"Email : {email}";
            Earnings.Text = $"Hey {fullName} !, Welcome to your profile";

        }



        private void MakePictureBoxRound()
        {
            // Set the Paint event handler for pictureBox1
            pictureBox1.Paint += PictureBox1_Paint;

            // To ensure the PictureBox maintains a circular region,
            // call the method in the resize event to handle changes in size
            pictureBox1.Resize += (s, e) => MakeCircularPictureBox();
        }

        private void PictureBox1_Paint(object sender, PaintEventArgs e)
        {
            // Enable anti-aliasing for smoother edges
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            // Draw the image in a circular clipping region
            Rectangle bounds = new Rectangle(0, 0, pictureBox1.Width, pictureBox1.Height);
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddEllipse(bounds);
                pictureBox1.Region = new Region(path);
                e.Graphics.SetClip(path);
                e.Graphics.DrawImage(pictureBox1.Image, bounds);
            }
        }

        private void MakeCircularPictureBox()
        {
            if (pictureBox1.Image == null) return;

            // Get the smallest dimension to make a perfect circle
            int minDimension = Math.Min(pictureBox1.Width, pictureBox1.Height);
            Rectangle bounds = new Rectangle(0, 0, minDimension, minDimension);

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddEllipse(bounds);
                pictureBox1.Region = new Region(path);
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            // Click event logic
        }

        private void userProfile_Load(object sender, EventArgs e)
        {

        }

        private void emailLabel_Click(object sender, EventArgs e)
        {

        }

        private void roleLabel_Click(object sender, EventArgs e)
        {

        }

        private void contactLabel_Click(object sender, EventArgs e)
        {

        }

        private void UserNameLabel_Click(object sender, EventArgs e)
        {

        }
    }
}
