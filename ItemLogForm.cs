
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace CampusLostAndFoundLogandRecoveryTips
{
    public partial class ItemLogForm : Form
    {
        private string currentFilter = "All";

        private readonly Color navy = Color.FromArgb(0, 48, 100);
        private readonly Color darkBlue = Color.FromArgb(0, 45, 95);
        private readonly Color yellow = Color.FromArgb(255, 213, 35);

        private Image backgroundImage;

        public ItemLogForm()
        {
            InitializeComponent();

            if (System.ComponentModel.LicenseManager.UsageMode !=
                System.ComponentModel.LicenseUsageMode.Designtime)
            {
                LoadCampusBackground();
                UpdateFilterButtons();
                LoadItems();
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
                if (!File.Exists(path))
                    continue;

                using (Image source = Image.FromFile(path))
                {
                    backgroundImage = CreateFoggyBackground(source);
                }

                mainPanel.BackgroundImage = backgroundImage;
                mainPanel.BackgroundImageLayout = ImageLayout.Stretch;
                break;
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

        private void PositionHeaderButtons()
        {
            int right = headerPanel.ClientSize.Width - 20;

            navLogout.Location = new Point(right - navLogout.Width, 13);
            navRecoveryTipsForm.Location =
                new Point(navLogout.Left - 100, 14);
            navItemLogForm.Location =
                new Point(navRecoveryTipsForm.Left - 80, 14);
            navDashboardForm.Location =
                new Point(navItemLogForm.Left - 105, 14);
        }

        private void PositionFilterButtons()
        {
            int right = mainPanel.ClientSize.Width - 32;

            button4.Location = new Point(right - 75, 112);
            button3.Location = new Point(right - 150, 112);
            button2.Location = new Point(right - 240, 112);
        }

        private void PositionFooterLabel()
        {
            lblFooterRight.Location = new Point(
                footerPanel.ClientSize.Width - lblFooterRight.Width - 22,
                8
            );
        }

        private void ItemLogForm_Shown(object sender, EventArgs e)
        {
            PositionHeaderButtons();
            PositionFilterButtons();
            PositionFooterLabel();
        }

        private void headerPanel_Resize(object sender, EventArgs e)
        {
            PositionHeaderButtons();
        }

        private void mainPanel_Resize(object sender, EventArgs e)
        {
            PositionFilterButtons();
        }

        private void footerPanel_Resize(object sender, EventArgs e)
        {
            PositionFooterLabel();
        }

        private void UpdateFilterButtons()
        {
            SetFilterStyle(button2, currentFilter == "All");
            SetFilterStyle(button3, currentFilter == "Lost");
            SetFilterStyle(button4, currentFilter == "Found");
        }

        private void SetFilterStyle(Button button, bool selected)
        {
            if (button == null)
                return;

            button.BackColor = selected ? navy : Color.White;
            button.ForeColor = selected ? Color.White : darkBlue;

            button.FlatAppearance.BorderColor = selected
                ? navy
                : Color.FromArgb(210, 220, 230);
        }

        private void LoadItems()
        {
            if (grid == null || txtSearch == null || DesignMode)
                return;

            try
            {
                grid.Rows.Clear();

                string search = txtSearch.Text.Trim();

                foreach (LostFoundItem item in ItemStore.GetAll())
                {
                    if (item == null)
                        continue;

                    string itemName = item.ItemName ?? "";
                    string location = item.Location ?? "";
                    string type = item.Type ?? "";
                    string status = item.Status ?? "";

                    bool filterMatch =
                        currentFilter == "All" ||
                        string.Equals(
                            type,
                            currentFilter,
                            StringComparison.OrdinalIgnoreCase
                        );

                    bool searchMatch =
                        string.IsNullOrWhiteSpace(search) ||
                        itemName.IndexOf(
                            search,
                            StringComparison.OrdinalIgnoreCase
                        ) >= 0 ||
                        location.IndexOf(
                            search,
                            StringComparison.OrdinalIgnoreCase
                        ) >= 0;

                    if (filterMatch && searchMatch)
                    {
                        grid.Rows.Add(
                            itemName,
                            type,
                            location,
                            item.ReportDate.ToString("MMM dd, yyyy"),
                            status
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load item records.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void searchBox_TextChanged(object sender, EventArgs e)
        {
            LoadItems();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoadItems();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            currentFilter = "All";
            UpdateFilterButtons();
            LoadItems();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            currentFilter = "Lost";
            UpdateFilterButtons();
            LoadItems();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            currentFilter = "Found";
            UpdateFilterButtons();
            LoadItems();
        }

        private void grid_CellFormatting(
            object sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (grid.Columns[e.ColumnIndex].Name != "Status" ||
                e.Value == null)
                return;

            string status = e.Value.ToString();

            if (status.Equals(
                "Ready for pickup",
                StringComparison.OrdinalIgnoreCase) ||
                status.Equals(
                "Returned",
                StringComparison.OrdinalIgnoreCase))
            {
                e.CellStyle.ForeColor = Color.FromArgb(20, 110, 65);
                e.CellStyle.BackColor = Color.FromArgb(218, 245, 226);
            }
            else if (status.Equals(
                "Looking for item",
                StringComparison.OrdinalIgnoreCase))
            {
                e.CellStyle.ForeColor = Color.FromArgb(20, 85, 155);
                e.CellStyle.BackColor = Color.FromArgb(220, 238, 255);
            }
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            LoadItems();
        }

        private void navDashboardForm_Click(object sender, EventArgs e)
        {
            Open(new DashboardForm());
        }

        private void navItemLogForm_Click(object sender, EventArgs e)
        {
            LoadItems();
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

        private void Open(Form next)
        {
            next.StartPosition = FormStartPosition.CenterScreen;

            next.FormClosed += (s, e) =>
            {
                Show();
                LoadItems();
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
