
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace CampusLostAndFoundLogandRecoveryTips
{
    public partial class DashboardForm : Form
    {
        private Image dashboardBackground;

        public DashboardForm()
        {
            InitializeComponent();

            if (System.ComponentModel.LicenseManager.UsageMode !=
                System.ComponentModel.LicenseUsageMode.Designtime)
            {
                LoadDashboardBackground();
            }
        }

        private void LoadDashboardBackground()
        {
            string[] paths =
            {
                Path.Combine(Application.StartupPath, "Images", "CampusBG.jpg"),
                Path.Combine(Application.StartupPath, "CampusBG.jpg"),
                Path.GetFullPath(Path.Combine(
                    Application.StartupPath, "..", "..", "Images", "CampusBG.jpg")),
                Path.GetFullPath(Path.Combine(
                    Application.StartupPath, "..", "..", "..", "Images", "CampusBG.jpg"))
            };

            foreach (string path in paths)
            {
                try
                {
                    if (!File.Exists(path))
                        continue;

                    using (Image source = Image.FromFile(path))
                    {
                        dashboardBackground = CreateFoggyBackground(source);
                    }

                    mainPanel.BackgroundImage = dashboardBackground;
                    mainPanel.BackgroundImageLayout = ImageLayout.Stretch;
                    break;
                }
                catch
                {
                    // Try the next image location.
                }
            }
        }

        private Bitmap CreateFoggyBackground(Image source)
        {
            Bitmap result = new Bitmap(source.Width, source.Height);

            using (Graphics g = Graphics.FromImage(result))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = SmoothingMode.HighQuality;

                g.DrawImage(
                    source,
                    0,
                    0,
                    result.Width,
                    result.Height
                );

                using (SolidBrush fog = new SolidBrush(
                    Color.FromArgb(115, 240, 247, 255)))
                {
                    g.FillRectangle(
                        fog,
                        0,
                        0,
                        result.Width,
                        result.Height
                    );
                }
            }

            return result;
        }

        private void navDashboardForm_Click(object sender, EventArgs e)
        {
            // Already on Dashboard.
        }

        private void navItemLogForm_Click(object sender, EventArgs e)
        {
            Open(new ItemLogForm());
        }

        private void navRecoveryTipsForm_Click(object sender, EventArgs e)
        {
            Open(new RecoveryTipsForm());
        }

        private void navLogout_Click(object sender, EventArgs e)
        {
            using (LogoutConfirmationForm logout =
                new LogoutConfirmationForm())
            {
                logout.ShowDialog(this);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Open(new ReportLostForm());
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Open(new ReportFoundForm());
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Open(new ItemLogForm());
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Open(new RecoveryTipsForm());
        }

        private void Open(Form next)
        {
            next.StartPosition = FormStartPosition.CenterScreen;

            next.FormClosed += (s, e) =>
            {
                Show();
                Activate();
            };

            next.Show();
            Hide();
        }

        private void PositionHeaderButtons()
        {
            int right = headerPanel.ClientSize.Width - 15;

            navLogout.Location =
                new Point(right - navLogout.Width, 13);

            navRecoveryTipsForm.Location =
                new Point(navLogout.Left - 100, 14);

            navItemLogForm.Location =
                new Point(navRecoveryTipsForm.Left - 80, 14);

            navDashboardForm.Location =
                new Point(navItemLogForm.Left - 105, 14);
        }

        private void headerPanel_Resize(object sender, EventArgs e)
        {
            PositionHeaderButtons();
        }

        private void DashboardForm_Shown(object sender, EventArgs e)
        {
            PositionHeaderButtons();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (dashboardBackground != null)
            {
                mainPanel.BackgroundImage = null;
                dashboardBackground.Dispose();
                dashboardBackground = null;
            }

            base.OnFormClosed(e);
        }
    }
}
