
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Net.Mail;
using System.Windows.Forms;

namespace CampusLostAndFoundLogandRecoveryTips
{
    public partial class Form1 : Form
    {
        private Image loginBackground;

        private readonly Color navy = Color.FromArgb(0, 48, 100);
        private readonly Color darkBlue = Color.FromArgb(0, 45, 95);

        public Form1()
        {
            InitializeComponent();

            LoadCampusBackground();

            CenterLoginCard();

            mainPanel.Resize += (s, e) =>
            {
                CenterLoginCard();
            };

            AcceptButton = btnSignIn;

            FormClosed += (s, e) =>
            {
                if (loginBackground != null)
                {
                    loginBackground.Dispose();
                    loginBackground = null;
                }
            };
        }

        // ==========================================
        // LOAD CAMPUS BACKGROUND
        // ==========================================

        private void LoadCampusBackground()
        {
            string[] imagePaths =
            {
                Path.Combine(
                    Application.StartupPath,
                    "Images",
                    "CampusBG.jpg"),

                Path.Combine(
                    Application.StartupPath,
                    "CampusBG.jpg"),

                Path.GetFullPath(Path.Combine(
                    Application.StartupPath,
                    "..", "..",
                    "Images",
                    "CampusBG.jpg")),

                Path.GetFullPath(Path.Combine(
                    Application.StartupPath,
                    "..", "..", "..",
                    "Images",
                    "CampusBG.jpg"))
            };

            string backgroundPath = null;

            foreach (string path in imagePaths)
            {
                if (File.Exists(path))
                {
                    backgroundPath = path;
                    break;
                }
            }

            if (backgroundPath == null)
            {
                MessageBox.Show(
                    "CampusBG.jpg was not found.\n\n" +
                    string.Join("\n", imagePaths),
                    "Background Image",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                using (Image source = Image.FromFile(backgroundPath))
                {
                    loginBackground = CreateFoggyBackground(source);
                }

                mainPanel.BackgroundImage = loginBackground;
                mainPanel.BackgroundImageLayout = ImageLayout.Stretch;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load campus background.\n" +
                    ex.Message,
                    "Background Image",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // FOGGY BACKGROUND EFFECT
        // SAME SETTINGS AS DASHBOARD
        // ==========================================

        private Bitmap CreateFoggyBackground(Image source)
        {
            int width = source.Width;
            int height = source.Height;

            int smallWidth = Math.Max(1, width / 3);
            int smallHeight = Math.Max(1, height / 3);

            Bitmap smallImage = new Bitmap(
                smallWidth,
                smallHeight);

            using (Graphics g = Graphics.FromImage(smallImage))
            {
                g.InterpolationMode =
                    InterpolationMode.HighQualityBicubic;

                g.DrawImage(
                    source,
                    0,
                    0,
                    smallWidth,
                    smallHeight);
            }

            Bitmap foggyImage = new Bitmap(width, height);

            using (Graphics g = Graphics.FromImage(foggyImage))
            {
                g.InterpolationMode =
                    InterpolationMode.HighQualityBicubic;

                g.SmoothingMode =
                    SmoothingMode.HighQuality;

                g.DrawImage(
                    smallImage,
                    0,
                    0,
                    width,
                    height);

                using (SolidBrush fog = new SolidBrush(
                    Color.FromArgb(115, 240, 247, 255)))
                {
                    g.FillRectangle(
                        fog,
                        0,
                        0,
                        width,
                        height);
                }
            }

            smallImage.Dispose();

            return foggyImage;
        }

        // ==========================================
        // CENTER LOGIN CARD
        // ==========================================

        private void CenterLoginCard()
        {
            if (mainPanel == null || loginCard == null)
                return;

            loginCard.Location = new Point(
                (mainPanel.ClientSize.Width -
                 loginCard.Width) / 2,

                (mainPanel.ClientSize.Height -
                 loginCard.Height) / 2
            );
        }

        // ==========================================
        // PASSWORD ENTER KEY
        // ==========================================

        private void password_KeyDown(
            object sender,
            KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SignIn(sender, EventArgs.Empty);
                e.SuppressKeyPress = true;
            }
        }

        // ==========================================
        // SIGN IN VALIDATION
        // ==========================================

        private void SignIn(object sender, EventArgs e)
        {
            string emailValue = txtEmail.Text.Trim();
            string passwordValue = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(emailValue))
            {
                MessageBox.Show(
                    "Please enter your campus email.",
                    "Sign in",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtEmail.Focus();
                return;
            }

            try
            {
                MailAddress address =
                    new MailAddress(emailValue);

                if (address.Address != emailValue)
                    throw new FormatException();
            }
            catch
            {
                MessageBox.Show(
                    "Please enter a valid email address.",
                    "Sign in",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtEmail.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(passwordValue))
            {
                MessageBox.Show(
                    "Please enter your password.",
                    "Sign in",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtPassword.Focus();
                return;
            }

            if (passwordValue.Length < 6)
            {
                MessageBox.Show(
                    "Password must contain at least 6 characters.",
                    "Sign in",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtPassword.Focus();
                return;
            }

            MessageBox.Show(
                "Login successful!",
                "Sign in",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DashboardForm dashboard =
                new DashboardForm();

            dashboard.StartPosition =
                FormStartPosition.CenterScreen;

            dashboard.FormClosed += (s, args) =>
            {
                this.Close();
            };

            dashboard.Show();
            this.Hide();
        }
    }
}
