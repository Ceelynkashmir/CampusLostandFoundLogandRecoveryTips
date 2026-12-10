
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace CampusLostAndFoundLogandRecoveryTips
{
    public partial class ReportFoundForm : Form
    {
        private readonly Color navy = Color.FromArgb(0, 48, 100);
        private readonly Color darkBlue = Color.FromArgb(0, 45, 95);
        private readonly Color yellow = Color.FromArgb(255, 213, 35);

        private Image backgroundImage;

        public ReportFoundForm()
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
                Path.GetFullPath(Path.Combine(Application.StartupPath,
                    "..", "..", "Images", "CampusBG.jpg")),
                Path.GetFullPath(Path.Combine(Application.StartupPath,
                    "..", "..", "..", "Images", "CampusBG.jpg"))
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

        private void navDashboardForm_Click(object sender, EventArgs e)
        {
            Open(new DashboardForm());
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

        private void label4_Click(object sender, EventArgs e)
        {
            Back();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Back();
        }

        private void SaveReport(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtItemName.Text))
            {
                MessageBox.Show(
                    "Enter the item name.",
                    "Required Field",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtItemName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFoundAt.Text))
            {
                MessageBox.Show(
                    "Enter where you found the item.",
                    "Required Field",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtFoundAt.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPickup.Text))
            {
                MessageBox.Show(
                    "Enter the pickup location.",
                    "Required Field",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtPickup.Focus();
                return;
            }

            try
            {
                LostFoundItem item = new LostFoundItem();

                item.ItemName = txtItemName.Text.Trim();
                item.Type = "Found";
                item.Location = txtFoundAt.Text.Trim();
                item.ReportDate = date.Value;
                item.Status = "Ready for pickup";
                item.Description = txtDescription.Text.Trim();
                item.PickupLocation = txtPickup.Text.Trim();

                ItemStore.Add(item);

                MessageBox.Show(
                    "Found item successfully added!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                Open(new ItemLogForm());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to save the found item report.\n\n" + ex.Message,
                    "Save Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void Back()
        {
            Open(new DashboardForm());
        }

        private void Open(Form next)
        {
            next.StartPosition = FormStartPosition.CenterScreen;

            next.FormClosed += (s, e) =>
            {
                Show();
            };

            next.Show();
            Hide();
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
