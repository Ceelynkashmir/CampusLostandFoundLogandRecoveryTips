
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CampusLostAndFoundLogandRecoveryTips
{
    partial class DashboardForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel headerPanel;
        private Panel mainPanel;
        private Panel footerPanel;
        private Panel yellowLine;
        private Panel headerSeparator;

        private Label lblLogo;
        private Label lblCollege;
        private Label lblSystemName;

        private Button navDashboardForm;
        private Button navItemLogForm;
        private Button navRecoveryTipsForm;
        private Button navLogout;

        private Label lblHeading;
        private Label lblSubtitle;
        private Label lblChooseAction;

        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private Panel panel4;

        private Panel iconPanel1;
        private Panel iconPanel2;
        private Panel iconPanel3;
        private Panel iconPanel4;

        private Label lblIcon1;
        private Label lblIcon2;
        private Label lblIcon3;
        private Label lblIcon4;

        private Label lblCardTitle1;
        private Label lblCardTitle2;
        private Label lblCardTitle3;
        private Label lblCardTitle4;

        private Label lblCardDescription1;
        private Label lblCardDescription2;
        private Label lblCardDescription3;
        private Label lblCardDescription4;

        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;

        private Label lblFooterLeft;
        private Label lblFooterRight;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DashboardForm));
            this.headerPanel = new System.Windows.Forms.Panel();
            this.lblLogo = new System.Windows.Forms.Label();
            this.lblCollege = new System.Windows.Forms.Label();
            this.headerSeparator = new System.Windows.Forms.Panel();
            this.lblSystemName = new System.Windows.Forms.Label();
            this.navDashboardForm = new System.Windows.Forms.Button();
            this.navItemLogForm = new System.Windows.Forms.Button();
            this.navRecoveryTipsForm = new System.Windows.Forms.Button();
            this.navLogout = new System.Windows.Forms.Button();
            this.mainPanel = new System.Windows.Forms.Panel();
            this.lblHeading = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblChooseAction = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.iconPanel1 = new System.Windows.Forms.Panel();
            this.lblIcon1 = new System.Windows.Forms.Label();
            this.lblCardTitle1 = new System.Windows.Forms.Label();
            this.lblCardDescription1 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.iconPanel2 = new System.Windows.Forms.Panel();
            this.lblIcon2 = new System.Windows.Forms.Label();
            this.lblCardTitle2 = new System.Windows.Forms.Label();
            this.lblCardDescription2 = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.iconPanel3 = new System.Windows.Forms.Panel();
            this.lblIcon3 = new System.Windows.Forms.Label();
            this.lblCardTitle3 = new System.Windows.Forms.Label();
            this.lblCardDescription3 = new System.Windows.Forms.Label();
            this.button3 = new System.Windows.Forms.Button();
            this.panel4 = new System.Windows.Forms.Panel();
            this.iconPanel4 = new System.Windows.Forms.Panel();
            this.lblIcon4 = new System.Windows.Forms.Label();
            this.lblCardTitle4 = new System.Windows.Forms.Label();
            this.lblCardDescription4 = new System.Windows.Forms.Label();
            this.button4 = new System.Windows.Forms.Button();
            this.footerPanel = new System.Windows.Forms.Panel();
            this.lblFooterLeft = new System.Windows.Forms.Label();
            this.lblFooterRight = new System.Windows.Forms.Label();
            this.yellowLine = new System.Windows.Forms.Panel();
            this.headerPanel.SuspendLayout();
            this.mainPanel.SuspendLayout();
            this.panel1.SuspendLayout();
            this.iconPanel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.iconPanel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.iconPanel3.SuspendLayout();
            this.panel4.SuspendLayout();
            this.iconPanel4.SuspendLayout();
            this.footerPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // headerPanel
            // 
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(48)))), ((int)(((byte)(100)))));
            this.headerPanel.Controls.Add(this.lblLogo);
            this.headerPanel.Controls.Add(this.lblCollege);
            this.headerPanel.Controls.Add(this.headerSeparator);
            this.headerPanel.Controls.Add(this.lblSystemName);
            this.headerPanel.Controls.Add(this.navDashboardForm);
            this.headerPanel.Controls.Add(this.navItemLogForm);
            this.headerPanel.Controls.Add(this.navRecoveryTipsForm);
            this.headerPanel.Controls.Add(this.navLogout);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(1200, 58);
            this.headerPanel.TabIndex = 2;
            this.headerPanel.Resize += new System.EventHandler(this.headerPanel_Resize);
            // 
            // lblLogo
            // 
            this.lblLogo.AutoSize = true;
            this.lblLogo.BackColor = System.Drawing.Color.Transparent;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 25F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(213)))), ((int)(((byte)(35)))));
            this.lblLogo.Location = new System.Drawing.Point(22, 5);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(70, 46);
            this.lblLogo.TabIndex = 0;
            this.lblLogo.Text = "STI";
            // 
            // lblCollege
            // 
            this.lblCollege.BackColor = System.Drawing.Color.Transparent;
            this.lblCollege.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblCollege.ForeColor = System.Drawing.Color.White;
            this.lblCollege.Location = new System.Drawing.Point(88, 11);
            this.lblCollege.Name = "lblCollege";
            this.lblCollege.Size = new System.Drawing.Size(75, 36);
            this.lblCollege.TabIndex = 1;
            this.lblCollege.Text = "STI College\nCaloocan";
            // 
            // headerSeparator
            // 
            this.headerSeparator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(150)))), ((int)(((byte)(195)))));
            this.headerSeparator.Location = new System.Drawing.Point(174, 12);
            this.headerSeparator.Name = "headerSeparator";
            this.headerSeparator.Size = new System.Drawing.Size(1, 34);
            this.headerSeparator.TabIndex = 2;
            // 
            // lblSystemName
            // 
            this.lblSystemName.AutoSize = true;
            this.lblSystemName.BackColor = System.Drawing.Color.Transparent;
            this.lblSystemName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSystemName.ForeColor = System.Drawing.Color.White;
            this.lblSystemName.Location = new System.Drawing.Point(188, 19);
            this.lblSystemName.Name = "lblSystemName";
            this.lblSystemName.Size = new System.Drawing.Size(142, 19);
            this.lblSystemName.TabIndex = 3;
            this.lblSystemName.Text = "Campus Lost & Found";
            // 
            // navDashboardForm
            // 
            this.navDashboardForm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(35)))), ((int)(((byte)(78)))));
            this.navDashboardForm.Cursor = System.Windows.Forms.Cursors.Hand;
            this.navDashboardForm.FlatAppearance.BorderSize = 0;
            this.navDashboardForm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.navDashboardForm.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.navDashboardForm.ForeColor = System.Drawing.Color.White;
            this.navDashboardForm.Location = new System.Drawing.Point(755, 14);
            this.navDashboardForm.Name = "navDashboardForm";
            this.navDashboardForm.Size = new System.Drawing.Size(95, 32);
            this.navDashboardForm.TabIndex = 4;
            this.navDashboardForm.Text = "Dashboard";
            this.navDashboardForm.UseVisualStyleBackColor = false;
            this.navDashboardForm.Click += new System.EventHandler(this.navDashboardForm_Click);
            // 
            // navItemLogForm
            // 
            this.navItemLogForm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(48)))), ((int)(((byte)(100)))));
            this.navItemLogForm.Cursor = System.Windows.Forms.Cursors.Hand;
            this.navItemLogForm.FlatAppearance.BorderSize = 0;
            this.navItemLogForm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.navItemLogForm.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.navItemLogForm.ForeColor = System.Drawing.Color.White;
            this.navItemLogForm.Location = new System.Drawing.Point(850, 14);
            this.navItemLogForm.Name = "navItemLogForm";
            this.navItemLogForm.Size = new System.Drawing.Size(78, 32);
            this.navItemLogForm.TabIndex = 5;
            this.navItemLogForm.Text = "Item log";
            this.navItemLogForm.UseVisualStyleBackColor = false;
            this.navItemLogForm.Click += new System.EventHandler(this.navItemLogForm_Click);
            // 
            // navRecoveryTipsForm
            // 
            this.navRecoveryTipsForm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(48)))), ((int)(((byte)(100)))));
            this.navRecoveryTipsForm.Cursor = System.Windows.Forms.Cursors.Hand;
            this.navRecoveryTipsForm.FlatAppearance.BorderSize = 0;
            this.navRecoveryTipsForm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.navRecoveryTipsForm.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.navRecoveryTipsForm.ForeColor = System.Drawing.Color.White;
            this.navRecoveryTipsForm.Location = new System.Drawing.Point(933, 14);
            this.navRecoveryTipsForm.Name = "navRecoveryTipsForm";
            this.navRecoveryTipsForm.Size = new System.Drawing.Size(100, 32);
            this.navRecoveryTipsForm.TabIndex = 6;
            this.navRecoveryTipsForm.Text = "Recovery tips";
            this.navRecoveryTipsForm.UseVisualStyleBackColor = false;
            this.navRecoveryTipsForm.Click += new System.EventHandler(this.navRecoveryTipsForm_Click);
            // 
            // navLogout
            // 
            this.navLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(48)))), ((int)(((byte)(100)))));
            this.navLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.navLogout.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.navLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.navLogout.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.navLogout.ForeColor = System.Drawing.Color.White;
            this.navLogout.Location = new System.Drawing.Point(1040, 13);
            this.navLogout.Name = "navLogout";
            this.navLogout.Size = new System.Drawing.Size(90, 33);
            this.navLogout.TabIndex = 7;
            this.navLogout.Text = "Log out";
            this.navLogout.UseVisualStyleBackColor = false;
            this.navLogout.Click += new System.EventHandler(this.navLogout_Click);
            // 
            // mainPanel
            // 
            this.mainPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(239)))), ((int)(((byte)(255)))));
            this.mainPanel.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("mainPanel.BackgroundImage")));
            this.mainPanel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.mainPanel.Controls.Add(this.lblHeading);
            this.mainPanel.Controls.Add(this.lblSubtitle);
            this.mainPanel.Controls.Add(this.lblChooseAction);
            this.mainPanel.Controls.Add(this.panel1);
            this.mainPanel.Controls.Add(this.panel2);
            this.mainPanel.Controls.Add(this.panel3);
            this.mainPanel.Controls.Add(this.panel4);
            this.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainPanel.Location = new System.Drawing.Point(0, 58);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new System.Drawing.Size(1200, 649);
            this.mainPanel.TabIndex = 0;
            // 
            // lblHeading
            // 
            this.lblHeading.BackColor = System.Drawing.Color.Transparent;
            this.lblHeading.Font = new System.Drawing.Font("Segoe UI", 27F, System.Drawing.FontStyle.Bold);
            this.lblHeading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(45)))), ((int)(((byte)(95)))));
            this.lblHeading.Location = new System.Drawing.Point(38, 28);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Size = new System.Drawing.Size(650, 43);
            this.lblHeading.TabIndex = 0;
            this.lblHeading.Text = "Dashboard";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(78)))), ((int)(((byte)(112)))));
            this.lblSubtitle.Location = new System.Drawing.Point(40, 78);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(850, 24);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Report an item, check the log for a match, or get help recovering something you l" +
    "ost.";
            // 
            // lblChooseAction
            // 
            this.lblChooseAction.BackColor = System.Drawing.Color.Transparent;
            this.lblChooseAction.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblChooseAction.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(45)))), ((int)(((byte)(95)))));
            this.lblChooseAction.Location = new System.Drawing.Point(40, 125);
            this.lblChooseAction.Name = "lblChooseAction";
            this.lblChooseAction.Size = new System.Drawing.Size(300, 22);
            this.lblChooseAction.TabIndex = 2;
            this.lblChooseAction.Text = "Choose an action";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.iconPanel1);
            this.panel1.Controls.Add(this.lblCardTitle1);
            this.panel1.Controls.Add(this.lblCardDescription1);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Location = new System.Drawing.Point(28, 155);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(548, 160);
            this.panel1.TabIndex = 3;
            // 
            // iconPanel1
            // 
            this.iconPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.iconPanel1.Controls.Add(this.lblIcon1);
            this.iconPanel1.Location = new System.Drawing.Point(12, 22);
            this.iconPanel1.Name = "iconPanel1";
            this.iconPanel1.Size = new System.Drawing.Size(65, 65);
            this.iconPanel1.TabIndex = 0;
            // 
            // lblIcon1
            // 
            this.lblIcon1.BackColor = System.Drawing.Color.Transparent;
            this.lblIcon1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblIcon1.Font = new System.Drawing.Font("Segoe UI Emoji", 27F);
            this.lblIcon1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(48)))), ((int)(((byte)(100)))));
            this.lblIcon1.Location = new System.Drawing.Point(0, 0);
            this.lblIcon1.Name = "lblIcon1";
            this.lblIcon1.Size = new System.Drawing.Size(65, 65);
            this.lblIcon1.TabIndex = 0;
            this.lblIcon1.Text = "🔍";
            this.lblIcon1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCardTitle1
            // 
            this.lblCardTitle1.BackColor = System.Drawing.Color.Transparent;
            this.lblCardTitle1.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblCardTitle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(45)))), ((int)(((byte)(95)))));
            this.lblCardTitle1.Location = new System.Drawing.Point(95, 20);
            this.lblCardTitle1.Name = "lblCardTitle1";
            this.lblCardTitle1.Size = new System.Drawing.Size(420, 25);
            this.lblCardTitle1.TabIndex = 1;
            this.lblCardTitle1.Text = "Report a lost item";
            // 
            // lblCardDescription1
            // 
            this.lblCardDescription1.BackColor = System.Drawing.Color.Transparent;
            this.lblCardDescription1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCardDescription1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(110)))), ((int)(((byte)(140)))));
            this.lblCardDescription1.Location = new System.Drawing.Point(95, 51);
            this.lblCardDescription1.Name = "lblCardDescription1";
            this.lblCardDescription1.Size = new System.Drawing.Size(420, 25);
            this.lblCardDescription1.TabIndex = 2;
            this.lblCardDescription1.Text = "Tell us what you lost and where you last saw it.";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(48)))), ((int)(((byte)(100)))));
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(95, 90);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(155, 34);
            this.button1.TabIndex = 3;
            this.button1.Text = "Report lost item";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.iconPanel2);
            this.panel2.Controls.Add(this.lblCardTitle2);
            this.panel2.Controls.Add(this.lblCardDescription2);
            this.panel2.Controls.Add(this.button2);
            this.panel2.Location = new System.Drawing.Point(584, 155);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(548, 160);
            this.panel2.TabIndex = 4;
            // 
            // iconPanel2
            // 
            this.iconPanel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.iconPanel2.Controls.Add(this.lblIcon2);
            this.iconPanel2.Location = new System.Drawing.Point(12, 22);
            this.iconPanel2.Name = "iconPanel2";
            this.iconPanel2.Size = new System.Drawing.Size(65, 65);
            this.iconPanel2.TabIndex = 0;
            // 
            // lblIcon2
            // 
            this.lblIcon2.BackColor = System.Drawing.Color.Transparent;
            this.lblIcon2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblIcon2.Font = new System.Drawing.Font("Segoe UI Emoji", 27F);
            this.lblIcon2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(48)))), ((int)(((byte)(100)))));
            this.lblIcon2.Location = new System.Drawing.Point(0, 0);
            this.lblIcon2.Name = "lblIcon2";
            this.lblIcon2.Size = new System.Drawing.Size(65, 65);
            this.lblIcon2.TabIndex = 0;
            this.lblIcon2.Text = "🎁";
            this.lblIcon2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCardTitle2
            // 
            this.lblCardTitle2.BackColor = System.Drawing.Color.Transparent;
            this.lblCardTitle2.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblCardTitle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(45)))), ((int)(((byte)(95)))));
            this.lblCardTitle2.Location = new System.Drawing.Point(95, 20);
            this.lblCardTitle2.Name = "lblCardTitle2";
            this.lblCardTitle2.Size = new System.Drawing.Size(420, 25);
            this.lblCardTitle2.TabIndex = 1;
            this.lblCardTitle2.Text = "Report a found item";
            // 
            // lblCardDescription2
            // 
            this.lblCardDescription2.BackColor = System.Drawing.Color.Transparent;
            this.lblCardDescription2.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCardDescription2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(110)))), ((int)(((byte)(140)))));
            this.lblCardDescription2.Location = new System.Drawing.Point(95, 51);
            this.lblCardDescription2.Name = "lblCardDescription2";
            this.lblCardDescription2.Size = new System.Drawing.Size(420, 25);
            this.lblCardDescription2.TabIndex = 2;
            this.lblCardDescription2.Text = "Record what you found and where it can be collected.";
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.White;
            this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(220)))), ((int)(((byte)(230)))));
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.button2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(45)))), ((int)(((byte)(95)))));
            this.button2.Location = new System.Drawing.Point(95, 90);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(155, 34);
            this.button2.TabIndex = 3;
            this.button2.Text = "Report found item";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.White;
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.iconPanel3);
            this.panel3.Controls.Add(this.lblCardTitle3);
            this.panel3.Controls.Add(this.lblCardDescription3);
            this.panel3.Controls.Add(this.button3);
            this.panel3.Location = new System.Drawing.Point(28, 325);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(548, 160);
            this.panel3.TabIndex = 5;
            // 
            // iconPanel3
            // 
            this.iconPanel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.iconPanel3.Controls.Add(this.lblIcon3);
            this.iconPanel3.Location = new System.Drawing.Point(12, 22);
            this.iconPanel3.Name = "iconPanel3";
            this.iconPanel3.Size = new System.Drawing.Size(65, 65);
            this.iconPanel3.TabIndex = 0;
            // 
            // lblIcon3
            // 
            this.lblIcon3.BackColor = System.Drawing.Color.Transparent;
            this.lblIcon3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblIcon3.Font = new System.Drawing.Font("Segoe UI Emoji", 27F);
            this.lblIcon3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(48)))), ((int)(((byte)(100)))));
            this.lblIcon3.Location = new System.Drawing.Point(0, 0);
            this.lblIcon3.Name = "lblIcon3";
            this.lblIcon3.Size = new System.Drawing.Size(65, 65);
            this.lblIcon3.TabIndex = 0;
            this.lblIcon3.Text = "📋";
            this.lblIcon3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCardTitle3
            // 
            this.lblCardTitle3.BackColor = System.Drawing.Color.Transparent;
            this.lblCardTitle3.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblCardTitle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(45)))), ((int)(((byte)(95)))));
            this.lblCardTitle3.Location = new System.Drawing.Point(95, 20);
            this.lblCardTitle3.Name = "lblCardTitle3";
            this.lblCardTitle3.Size = new System.Drawing.Size(420, 25);
            this.lblCardTitle3.TabIndex = 1;
            this.lblCardTitle3.Text = "Lost and found log";
            // 
            // lblCardDescription3
            // 
            this.lblCardDescription3.BackColor = System.Drawing.Color.Transparent;
            this.lblCardDescription3.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCardDescription3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(110)))), ((int)(((byte)(140)))));
            this.lblCardDescription3.Location = new System.Drawing.Point(95, 51);
            this.lblCardDescription3.Name = "lblCardDescription3";
            this.lblCardDescription3.Size = new System.Drawing.Size(420, 25);
            this.lblCardDescription3.TabIndex = 2;
            this.lblCardDescription3.Text = "Browse lost and found reports in one place.";
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.White;
            this.button3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button3.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(220)))), ((int)(((byte)(230)))));
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.button3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(45)))), ((int)(((byte)(95)))));
            this.button3.Location = new System.Drawing.Point(95, 90);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(155, 34);
            this.button3.TabIndex = 3;
            this.button3.Text = "View item log";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.White;
            this.panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel4.Controls.Add(this.iconPanel4);
            this.panel4.Controls.Add(this.lblCardTitle4);
            this.panel4.Controls.Add(this.lblCardDescription4);
            this.panel4.Controls.Add(this.button4);
            this.panel4.Location = new System.Drawing.Point(584, 325);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(548, 160);
            this.panel4.TabIndex = 6;
            // 
            // iconPanel4
            // 
            this.iconPanel4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.iconPanel4.Controls.Add(this.lblIcon4);
            this.iconPanel4.Location = new System.Drawing.Point(12, 22);
            this.iconPanel4.Name = "iconPanel4";
            this.iconPanel4.Size = new System.Drawing.Size(65, 65);
            this.iconPanel4.TabIndex = 0;
            // 
            // lblIcon4
            // 
            this.lblIcon4.BackColor = System.Drawing.Color.Transparent;
            this.lblIcon4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblIcon4.Font = new System.Drawing.Font("Segoe UI Emoji", 27F);
            this.lblIcon4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(48)))), ((int)(((byte)(100)))));
            this.lblIcon4.Location = new System.Drawing.Point(0, 0);
            this.lblIcon4.Name = "lblIcon4";
            this.lblIcon4.Size = new System.Drawing.Size(65, 65);
            this.lblIcon4.TabIndex = 0;
            this.lblIcon4.Text = "💡";
            this.lblIcon4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCardTitle4
            // 
            this.lblCardTitle4.BackColor = System.Drawing.Color.Transparent;
            this.lblCardTitle4.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblCardTitle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(45)))), ((int)(((byte)(95)))));
            this.lblCardTitle4.Location = new System.Drawing.Point(95, 20);
            this.lblCardTitle4.Name = "lblCardTitle4";
            this.lblCardTitle4.Size = new System.Drawing.Size(420, 25);
            this.lblCardTitle4.TabIndex = 1;
            this.lblCardTitle4.Text = "Recovery tips";
            // 
            // lblCardDescription4
            // 
            this.lblCardDescription4.BackColor = System.Drawing.Color.Transparent;
            this.lblCardDescription4.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCardDescription4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(110)))), ((int)(((byte)(140)))));
            this.lblCardDescription4.Location = new System.Drawing.Point(95, 51);
            this.lblCardDescription4.Name = "lblCardDescription4";
            this.lblCardDescription4.Size = new System.Drawing.Size(420, 25);
            this.lblCardDescription4.TabIndex = 2;
            this.lblCardDescription4.Text = "Find out what to do next and how to claim an item.";
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.White;
            this.button4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button4.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(220)))), ((int)(((byte)(230)))));
            this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button4.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.button4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(45)))), ((int)(((byte)(95)))));
            this.button4.Location = new System.Drawing.Point(95, 90);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(155, 34);
            this.button4.TabIndex = 3;
            this.button4.Text = "View recovery tips";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // footerPanel
            // 
            this.footerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.footerPanel.Controls.Add(this.lblFooterLeft);
            this.footerPanel.Controls.Add(this.lblFooterRight);
            this.footerPanel.Controls.Add(this.yellowLine);
            this.footerPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.footerPanel.Location = new System.Drawing.Point(0, 707);
            this.footerPanel.Name = "footerPanel";
            this.footerPanel.Size = new System.Drawing.Size(1200, 43);
            this.footerPanel.TabIndex = 1;
            // 
            // lblFooterLeft
            // 
            this.lblFooterLeft.BackColor = System.Drawing.Color.Transparent;
            this.lblFooterLeft.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFooterLeft.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(45)))), ((int)(((byte)(95)))));
            this.lblFooterLeft.Location = new System.Drawing.Point(22, 10);
            this.lblFooterLeft.Name = "lblFooterLeft";
            this.lblFooterLeft.Size = new System.Drawing.Size(260, 18);
            this.lblFooterLeft.TabIndex = 0;
            this.lblFooterLeft.Text = "◆  Campus Lost & Found";
            // 
            // lblFooterRight
            // 
            this.lblFooterRight.AutoSize = true;
            this.lblFooterRight.BackColor = System.Drawing.Color.Transparent;
            this.lblFooterRight.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFooterRight.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(45)))), ((int)(((byte)(95)))));
            this.lblFooterRight.Location = new System.Drawing.Point(1040, 10);
            this.lblFooterRight.Name = "lblFooterRight";
            this.lblFooterRight.Size = new System.Drawing.Size(119, 15);
            this.lblFooterRight.TabIndex = 1;
            this.lblFooterRight.Text = "♟  Campus Services";
            // 
            // yellowLine
            // 
            this.yellowLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(213)))), ((int)(((byte)(35)))));
            this.yellowLine.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.yellowLine.Location = new System.Drawing.Point(0, 38);
            this.yellowLine.Name = "yellowLine";
            this.yellowLine.Size = new System.Drawing.Size(1200, 5);
            this.yellowLine.TabIndex = 2;
            // 
            // DashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(239)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(1200, 750);
            this.Controls.Add(this.mainPanel);
            this.Controls.Add(this.footerPanel);
            this.Controls.Add(this.headerPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(950, 650);
            this.Name = "DashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Campus Lost & Found";
            this.Shown += new System.EventHandler(this.DashboardForm_Shown);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.mainPanel.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.iconPanel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.iconPanel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.iconPanel3.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.iconPanel4.ResumeLayout(false);
            this.footerPanel.ResumeLayout(false);
            this.footerPanel.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}
