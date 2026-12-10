
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace CampusLostAndFoundLogandRecoveryTips
{
    public partial class LogoutConfirmationForm : Form
    {
        private readonly Color navy = Color.FromArgb(0, 48, 100);
        private readonly Color darkBlue = Color.FromArgb(0, 45, 95);
        private readonly Color yellow = Color.FromArgb(255, 213, 35);

        private Image backgroundImage;

        public LogoutConfirmationForm()
        {
            InitializeComponent();

            if (System.ComponentModel.LicenseManager.UsageMode !=
                System.ComponentModel.LicenseUsageMode.Designtime)
            {
                LoadCampusBackground();
            }
        }

        private void LoadCampusBackground()
        {
            string[] imagePaths =
            {
                Path.Combine(Application.StartupPath, "Images", "CampusBG.jpg"),
                Path.Combine(Application.StartupPath, "CampusBG.jpg"),
                Path.GetFullPath(Path.Combine(
                    Application.StartupPath, "..", "..", "Images", "CampusBG.jpg")),
                Path.GetFullPath(Path.Combine(
                    Application.StartupPath, "..", "..", "..", "Images", "CampusBG.jpg"))
            };

            foreach (string path in imagePaths)
            {
                if (File.Exists(path))
                {
                    using (Image source = Image.FromFile(path))
                    {
                        backgroundImage = CreateFoggyBackground(source);
                    }

                    mainPanel.BackgroundImage = backgroundImage;
                    mainPanel.BackgroundImageLayout = ImageLayout.Stretch;
                    break;
                }
            }
        }

        private Bitmap CreateFoggyBackground(Image source)
        {
            int width = source.Width;
            int height = source.Height;

            int smallWidth = Math.Max(1, width / 3);
            int smallHeight = Math.Max(1, height / 3);

            Bitmap smallImage = new Bitmap(smallWidth, smallHeight);

            using (Graphics g = Graphics.FromImage(smallImage))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(source, 0, 0, smallWidth, smallHeight);
            }

            Bitmap foggyImage = new Bitmap(width, height);

            using (Graphics g = Graphics.FromImage(foggyImage))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = SmoothingMode.HighQuality;

                g.DrawImage(smallImage, 0, 0, width, height);

                using (SolidBrush fog = new SolidBrush(
                    Color.FromArgb(115, 240, 247, 255)))
                {
                    g.FillRectangle(fog, 0, 0, width, height);
                }
            }

            smallImage.Dispose();
            return foggyImage;
        }

        private void CenterCard()
        {
            int x = (mainPanel.ClientSize.Width - card.Width) / 2;
            int y = (mainPanel.ClientSize.Height - card.Height) / 2;

            card.Location = new Point(
                Math.Max(0, x),
                Math.Max(0, y)
            );
        }

        private void mainPanel_Resize(object sender, EventArgs e)
        {
            if (!DesignMode)
                CenterCard();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Stay signed in
            Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Open the login form
            Form login = new Form1();
            login.StartPosition = FormStartPosition.CenterScreen;

            if (Owner != null)
                Owner.Hide();

            login.Show();
            Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (backgroundImage != null)
            {
                mainPanel.BackgroundImage = null;
                backgroundImage.Dispose();
                backgroundImage = null;
            }

            base.OnFormClosed(e);
        }
    }
}
