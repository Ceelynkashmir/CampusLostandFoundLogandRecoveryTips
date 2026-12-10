
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CampusLostAndFoundLogandRecoveryTips
{
    partial class RecoveryTipsForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel headerPanel;
        private Panel mainPanel;
        private Panel footerPanel;
        private Panel yellowLine;
        private Panel headerSeparator;
        private Panel tipsContainer;
        private Panel illustrationPanel;

        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private Panel panel4;

        private Panel numberCircle1;
        private Panel numberCircle2;
        private Panel numberCircle3;
        private Panel numberCircle4;

        private Label lblLogo;
        private Label lblCollege;
        private Label lblSystemName;
        private Label lblHeading;
        private Label lblSubtitle;
        private Label lblBulb;
        private Label lblIllustrationTitle;
        private Label lblIllustrationText;
        private Label lblFooterLeft;
        private Label lblFooterRight;

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
        private Label label12;
        private Label label13;
        private Label label14;
        private Label label15;
        private Label label16;
        private Label label17;

        private Button navDashboardForm;
        private Button navItemLogForm;
        private Button navRecoveryTipsForm;
        private Button navLogout;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RecoveryTipsForm));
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
            this.tipsContainer = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.numberCircle1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.numberCircle2 = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.numberCircle3 = new System.Windows.Forms.Panel();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.numberCircle4 = new System.Windows.Forms.Panel();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.illustrationPanel = new System.Windows.Forms.Panel();
            this.lblBulb = new System.Windows.Forms.Label();
            this.lblIllustrationTitle = new System.Windows.Forms.Label();
            this.lblIllustrationText = new System.Windows.Forms.Label();
            this.footerPanel = new System.Windows.Forms.Panel();
            this.lblFooterLeft = new System.Windows.Forms.Label();
            this.lblFooterRight = new System.Windows.Forms.Label();
            this.yellowLine = new System.Windows.Forms.Panel();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.headerPanel.SuspendLayout();
            this.mainPanel.SuspendLayout();
            this.tipsContainer.SuspendLayout();
            this.panel1.SuspendLayout();
            this.numberCircle1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.numberCircle2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.numberCircle3.SuspendLayout();
            this.panel4.SuspendLayout();
            this.numberCircle4.SuspendLayout();
            this.illustrationPanel.SuspendLayout();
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
            // 
            // lblLogo
            // 
            this.lblLogo.AutoSize = true;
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
            this.navDashboardForm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(48)))), ((int)(((byte)(100)))));
            this.navDashboardForm.Cursor = System.Windows.Forms.Cursors.Hand;
            this.navDashboardForm.FlatAppearance.BorderSize = 0;
            this.navDashboardForm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.navDashboardForm.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.navDashboardForm.ForeColor = System.Drawing.Color.White;
            this.navDashboardForm.Location = new System.Drawing.Point(790, 14);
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
            this.navItemLogForm.Location = new System.Drawing.Point(890, 14);
            this.navItemLogForm.Name = "navItemLogForm";
            this.navItemLogForm.Size = new System.Drawing.Size(78, 32);
            this.navItemLogForm.TabIndex = 5;
            this.navItemLogForm.Text = "Item log";
            this.navItemLogForm.UseVisualStyleBackColor = false;
            this.navItemLogForm.Click += new System.EventHandler(this.navItemLogForm_Click);
            // 
            // navRecoveryTipsForm
            // 
            this.navRecoveryTipsForm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(35)))), ((int)(((byte)(78)))));
            this.navRecoveryTipsForm.Cursor = System.Windows.Forms.Cursors.Hand;
            this.navRecoveryTipsForm.FlatAppearance.BorderSize = 0;
            this.navRecoveryTipsForm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.navRecoveryTipsForm.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.navRecoveryTipsForm.ForeColor = System.Drawing.Color.White;
            this.navRecoveryTipsForm.Location = new System.Drawing.Point(973, 14);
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
            this.navLogout.FlatAppearance.BorderSize = 0;
            this.navLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.navLogout.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.navLogout.ForeColor = System.Drawing.Color.White;
            this.navLogout.Location = new System.Drawing.Point(1078, 14);
            this.navLogout.Name = "navLogout";
            this.navLogout.Size = new System.Drawing.Size(78, 32);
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
            this.mainPanel.Controls.Add(this.tipsContainer);
            this.mainPanel.Controls.Add(this.illustrationPanel);
            this.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainPanel.Location = new System.Drawing.Point(0, 58);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new System.Drawing.Size(1200, 649);
            this.mainPanel.TabIndex = 0;
            // 
            // lblHeading
            // 
            this.lblHeading.AutoSize = true;
            this.lblHeading.Font = new System.Drawing.Font("Segoe UI", 27F, System.Drawing.FontStyle.Bold);
            this.lblHeading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(45)))), ((int)(((byte)(95)))));
            this.lblHeading.Location = new System.Drawing.Point(32, 25);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Size = new System.Drawing.Size(246, 48);
            this.lblHeading.TabIndex = 0;
            this.lblHeading.Text = "Recovery tips";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(85)))), ((int)(((byte)(120)))));
            this.lblSubtitle.Location = new System.Drawing.Point(35, 76);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(405, 19);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "What to do if you lose, find, or need to claim an item on campus.";
            // 
            // tipsContainer
            // 
            this.tipsContainer.BackColor = System.Drawing.Color.Transparent;
            this.tipsContainer.Controls.Add(this.panel1);
            this.tipsContainer.Controls.Add(this.panel2);
            this.tipsContainer.Controls.Add(this.panel3);
            this.tipsContainer.Controls.Add(this.panel4);
            this.tipsContainer.Location = new System.Drawing.Point(28, 125);
            this.tipsContainer.Name = "tipsContainer";
            this.tipsContainer.Size = new System.Drawing.Size(850, 300);
            this.tipsContainer.TabIndex = 2;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.numberCircle1);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(850, 65);
            this.panel1.TabIndex = 0;
            // 
            // numberCircle1
            // 
            this.numberCircle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(213)))), ((int)(((byte)(35)))));
            this.numberCircle1.Controls.Add(this.label1);
            this.numberCircle1.Location = new System.Drawing.Point(12, 12);
            this.numberCircle1.Name = "numberCircle1";
            this.numberCircle1.Size = new System.Drawing.Size(38, 38);
            this.numberCircle1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(45)))), ((int)(((byte)(95)))));
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(38, 38);
            this.label1.TabIndex = 0;
            this.label1.Text = "1";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(45)))), ((int)(((byte)(95)))));
            this.label2.Location = new System.Drawing.Point(62, 7);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(760, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Retrace your steps";
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(105)))), ((int)(((byte)(135)))));
            this.label3.Location = new System.Drawing.Point(62, 30);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(770, 25);
            this.label3.TabIndex = 2;
            this.label3.Text = "Check the last place you remember having the item. Ask at nearby front desks, cla" +
    "ssrooms, or study spaces.";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.numberCircle2);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Location = new System.Drawing.Point(0, 75);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(850, 65);
            this.panel2.TabIndex = 1;
            // 
            // numberCircle2
            // 
            this.numberCircle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(213)))), ((int)(((byte)(35)))));
            this.numberCircle2.Controls.Add(this.label4);
            this.numberCircle2.Location = new System.Drawing.Point(12, 12);
            this.numberCircle2.Name = "numberCircle2";
            this.numberCircle2.Size = new System.Drawing.Size(38, 38);
            this.numberCircle2.TabIndex = 0;
            // 
            // label4
            // 
            this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(45)))), ((int)(((byte)(95)))));
            this.label4.Location = new System.Drawing.Point(0, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(38, 38);
            this.label4.TabIndex = 0;
            this.label4.Text = "2";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(45)))), ((int)(((byte)(95)))));
            this.label5.Location = new System.Drawing.Point(62, 7);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(760, 20);
            this.label5.TabIndex = 1;
            this.label5.Text = "Check the log and file a report";
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(105)))), ((int)(((byte)(135)))));
            this.label6.Location = new System.Drawing.Point(62, 30);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(770, 25);
            this.label6.TabIndex = 2;
            this.label6.Text = "Look through found items first. If there\'s no match, submit a lost report with th" +
    "e location, date, and a brief description.";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.White;
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.numberCircle3);
            this.panel3.Controls.Add(this.label8);
            this.panel3.Controls.Add(this.label9);
            this.panel3.Location = new System.Drawing.Point(0, 150);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(850, 65);
            this.panel3.TabIndex = 2;
            // 
            // numberCircle3
            // 
            this.numberCircle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(213)))), ((int)(((byte)(35)))));
            this.numberCircle3.Controls.Add(this.label7);
            this.numberCircle3.Location = new System.Drawing.Point(12, 12);
            this.numberCircle3.Name = "numberCircle3";
            this.numberCircle3.Size = new System.Drawing.Size(38, 38);
            this.numberCircle3.TabIndex = 0;
            // 
            // label7
            // 
            this.label7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(45)))), ((int)(((byte)(95)))));
            this.label7.Location = new System.Drawing.Point(0, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(38, 38);
            this.label7.TabIndex = 0;
            this.label7.Text = "3";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(45)))), ((int)(((byte)(95)))));
            this.label8.Location = new System.Drawing.Point(62, 7);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(760, 20);
            this.label8.TabIndex = 1;
            this.label8.Text = "Hand in items you find";
            // 
            // label9
            // 
            this.label9.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(105)))), ((int)(((byte)(135)))));
            this.label9.Location = new System.Drawing.Point(62, 30);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(770, 25);
            this.label9.TabIndex = 2;
            this.label9.Text = "Take the item to a staffed desk or Campus Security. Add a found report with the p" +
    "ickup location.";
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.White;
            this.panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel4.Controls.Add(this.numberCircle4);
            this.panel4.Controls.Add(this.label11);
            this.panel4.Controls.Add(this.label12);
            this.panel4.Location = new System.Drawing.Point(0, 225);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(850, 65);
            this.panel4.TabIndex = 3;
            // 
            // numberCircle4
            // 
            this.numberCircle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(213)))), ((int)(((byte)(35)))));
            this.numberCircle4.Controls.Add(this.label10);
            this.numberCircle4.Location = new System.Drawing.Point(12, 12);
            this.numberCircle4.Name = "numberCircle4";
            this.numberCircle4.Size = new System.Drawing.Size(38, 38);
            this.numberCircle4.TabIndex = 0;
            // 
            // label10
            // 
            this.label10.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.label10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(45)))), ((int)(((byte)(95)))));
            this.label10.Location = new System.Drawing.Point(0, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(38, 38);
            this.label10.TabIndex = 0;
            this.label10.Text = "4";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label11
            // 
            this.label11.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(45)))), ((int)(((byte)(95)))));
            this.label11.Location = new System.Drawing.Point(62, 7);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(760, 20);
            this.label11.TabIndex = 1;
            this.label11.Text = "Verify ownership before pickup";
            // 
            // label12
            // 
            this.label12.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.label12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(105)))), ((int)(((byte)(135)))));
            this.label12.Location = new System.Drawing.Point(62, 30);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(770, 25);
            this.label12.TabIndex = 2;
            this.label12.Text = "Bring your campus ID and describe a detail that isn\'t in the public log. Never sh" +
    "are passwords or ID numbers.";
            // 
            // illustrationPanel
            // 
            this.illustrationPanel.BackColor = System.Drawing.Color.White;
            this.illustrationPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.illustrationPanel.Controls.Add(this.lblBulb);
            this.illustrationPanel.Controls.Add(this.lblIllustrationTitle);
            this.illustrationPanel.Controls.Add(this.lblIllustrationText);
            this.illustrationPanel.Location = new System.Drawing.Point(920, 170);
            this.illustrationPanel.Name = "illustrationPanel";
            this.illustrationPanel.Size = new System.Drawing.Size(220, 230);
            this.illustrationPanel.TabIndex = 3;
            // 
            // lblBulb
            // 
            this.lblBulb.Font = new System.Drawing.Font("Segoe UI Emoji", 75F);
            this.lblBulb.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(100)))), ((int)(((byte)(160)))));
            this.lblBulb.Location = new System.Drawing.Point(20, 15);
            this.lblBulb.Name = "lblBulb";
            this.lblBulb.Size = new System.Drawing.Size(178, 115);
            this.lblBulb.TabIndex = 0;
            this.lblBulb.Text = "💡";
            this.lblBulb.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblIllustrationTitle
            // 
            this.lblIllustrationTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblIllustrationTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(45)))), ((int)(((byte)(95)))));
            this.lblIllustrationTitle.Location = new System.Drawing.Point(15, 140);
            this.lblIllustrationTitle.Name = "lblIllustrationTitle";
            this.lblIllustrationTitle.Size = new System.Drawing.Size(188, 25);
            this.lblIllustrationTitle.TabIndex = 1;
            this.lblIllustrationTitle.Text = "Keep your items safe";
            this.lblIllustrationTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblIllustrationText
            // 
            this.lblIllustrationText.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblIllustrationText.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(105)))), ((int)(((byte)(135)))));
            this.lblIllustrationText.Location = new System.Drawing.Point(15, 170);
            this.lblIllustrationText.Name = "lblIllustrationText";
            this.lblIllustrationText.Size = new System.Drawing.Size(188, 45);
            this.lblIllustrationText.TabIndex = 2;
            this.lblIllustrationText.Text = "Follow these simple steps to help recover lost items and protect found belongings" +
    ".";
            this.lblIllustrationText.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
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
            this.lblFooterRight.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblFooterRight.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFooterRight.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(45)))), ((int)(((byte)(95)))));
            this.lblFooterRight.Location = new System.Drawing.Point(2040, 10);
            this.lblFooterRight.Name = "lblFooterRight";
            this.lblFooterRight.Size = new System.Drawing.Size(120, 18);
            this.lblFooterRight.TabIndex = 1;
            this.lblFooterRight.Text = "Campus Services";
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
            // label13
            // 
            this.label13.Location = new System.Drawing.Point(0, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(100, 23);
            this.label13.TabIndex = 0;
            // 
            // label14
            // 
            this.label14.Location = new System.Drawing.Point(0, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(100, 23);
            this.label14.TabIndex = 0;
            // 
            // label15
            // 
            this.label15.Location = new System.Drawing.Point(0, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(100, 23);
            this.label15.TabIndex = 0;
            // 
            // label16
            // 
            this.label16.Location = new System.Drawing.Point(0, 0);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(100, 23);
            this.label16.TabIndex = 0;
            // 
            // label17
            // 
            this.label17.Location = new System.Drawing.Point(0, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(100, 23);
            this.label17.TabIndex = 0;
            // 
            // RecoveryTipsForm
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
            this.MinimumSize = new System.Drawing.Size(1200, 750);
            this.Name = "RecoveryTipsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Campus Lost & Found - Recovery Tips";
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.mainPanel.ResumeLayout(false);
            this.mainPanel.PerformLayout();
            this.tipsContainer.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.numberCircle1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.numberCircle2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.numberCircle3.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.numberCircle4.ResumeLayout(false);
            this.illustrationPanel.ResumeLayout(false);
            this.footerPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}
