
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CampusLostAndFoundLogandRecoveryTips
{
    partial class ReportLostForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel headerPanel;
        private Panel mainPanel;
        private Panel footerPanel;
        private Panel yellowLine;
        private Panel headerSeparator;
        private Panel card;

        private Label lblLogo;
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

        private Button navDashboardForm;
        private Button navItemLogForm;
        private Button navRecoveryTipsForm;
        private Button navLogout;
        private Button button1;
        private Button button2;

        private TextBox txtItemName;
        private TextBox txtLocation;
        private TextBox txtContact;
        private TextBox txtDescription;

        private DateTimePicker date;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReportLostForm));
            this.headerPanel = new System.Windows.Forms.Panel();
            this.lblLogo = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.headerSeparator = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.navDashboardForm = new System.Windows.Forms.Button();
            this.navItemLogForm = new System.Windows.Forms.Button();
            this.navRecoveryTipsForm = new System.Windows.Forms.Button();
            this.navLogout = new System.Windows.Forms.Button();
            this.mainPanel = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.card = new System.Windows.Forms.Panel();
            this.label7 = new System.Windows.Forms.Label();
            this.txtItemName = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.date = new System.Windows.Forms.DateTimePicker();
            this.label9 = new System.Windows.Forms.Label();
            this.txtLocation = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtContact = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.footerPanel = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.yellowLine = new System.Windows.Forms.Panel();
            this.headerPanel.SuspendLayout();
            this.mainPanel.SuspendLayout();
            this.card.SuspendLayout();
            this.footerPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // headerPanel
            // 
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(48)))), ((int)(((byte)(100)))));
            this.headerPanel.Controls.Add(this.lblLogo);
            this.headerPanel.Controls.Add(this.label1);
            this.headerPanel.Controls.Add(this.headerSeparator);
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
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(88, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(75, 36);
            this.label1.TabIndex = 1;
            this.label1.Text = "STI College\nCaloocan";
            // 
            // headerSeparator
            // 
            this.headerSeparator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(150)))), ((int)(((byte)(195)))));
            this.headerSeparator.Location = new System.Drawing.Point(174, 12);
            this.headerSeparator.Name = "headerSeparator";
            this.headerSeparator.Size = new System.Drawing.Size(1, 34);
            this.headerSeparator.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(45)))), ((int)(((byte)(95)))));
            this.label2.Location = new System.Drawing.Point(22, 10);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(133, 15);
            this.label2.TabIndex = 3;
            this.label2.Text = "◆  Campus Lost & Found";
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
            this.navRecoveryTipsForm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(48)))), ((int)(((byte)(100)))));
            this.navRecoveryTipsForm.Cursor = System.Windows.Forms.Cursors.Hand;
            this.navRecoveryTipsForm.FlatAppearance.BorderSize = 0;
            this.navRecoveryTipsForm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.navRecoveryTipsForm.Font = new System.Drawing.Font("Segoe UI", 9F);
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
            this.mainPanel.Controls.Add(this.label4);
            this.mainPanel.Controls.Add(this.label5);
            this.mainPanel.Controls.Add(this.label6);
            this.mainPanel.Controls.Add(this.card);
            this.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainPanel.Location = new System.Drawing.Point(0, 58);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new System.Drawing.Size(1200, 649);
            this.mainPanel.TabIndex = 0;
            this.mainPanel.Resize += new System.EventHandler(this.mainPanel_Resize);
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(45)))), ((int)(((byte)(95)))));
            this.label4.Location = new System.Drawing.Point(35, 18);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(150, 20);
            this.label4.TabIndex = 0;
            this.label4.Text = "← Dashboard";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 25F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(45)))), ((int)(((byte)(95)))));
            this.label5.Location = new System.Drawing.Point(35, 43);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(700, 42);
            this.label5.TabIndex = 1;
            this.label5.Text = "Report a lost item";
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(85)))), ((int)(((byte)(120)))));
            this.label6.Location = new System.Drawing.Point(38, 88);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(850, 25);
            this.label6.TabIndex = 2;
            this.label6.Text = "Add details that will help someone recognize your item.";
            // 
            // card
            // 
            this.card.BackColor = System.Drawing.Color.White;
            this.card.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.card.Controls.Add(this.label7);
            this.card.Controls.Add(this.txtItemName);
            this.card.Controls.Add(this.label8);
            this.card.Controls.Add(this.date);
            this.card.Controls.Add(this.label9);
            this.card.Controls.Add(this.txtLocation);
            this.card.Controls.Add(this.label10);
            this.card.Controls.Add(this.txtContact);
            this.card.Controls.Add(this.label11);
            this.card.Controls.Add(this.txtDescription);
            this.card.Controls.Add(this.button1);
            this.card.Controls.Add(this.button2);
            this.card.Location = new System.Drawing.Point(165, 149);
            this.card.Name = "card";
            this.card.Size = new System.Drawing.Size(850, 365);
            this.card.TabIndex = 3;
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(45)))), ((int)(((byte)(95)))));
            this.label7.Location = new System.Drawing.Point(25, 22);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(350, 18);
            this.label7.TabIndex = 0;
            this.label7.Text = "Item name";
            // 
            // txtItemName
            // 
            this.txtItemName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtItemName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtItemName.Location = new System.Drawing.Point(25, 46);
            this.txtItemName.Name = "txtItemName";
            this.txtItemName.Size = new System.Drawing.Size(375, 23);
            this.txtItemName.TabIndex = 0;
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(45)))), ((int)(((byte)(95)))));
            this.label8.Location = new System.Drawing.Point(425, 22);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(350, 18);
            this.label8.TabIndex = 1;
            this.label8.Text = "Date lost";
            // 
            // date
            // 
            this.date.CustomFormat = "MM/dd/yyyy";
            this.date.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.date.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.date.Location = new System.Drawing.Point(425, 46);
            this.date.Name = "date";
            this.date.Size = new System.Drawing.Size(375, 23);
            this.date.TabIndex = 1;
            // 
            // label9
            // 
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(45)))), ((int)(((byte)(95)))));
            this.label9.Location = new System.Drawing.Point(25, 105);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(350, 18);
            this.label9.TabIndex = 2;
            this.label9.Text = "Last seen at";
            // 
            // txtLocation
            // 
            this.txtLocation.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLocation.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtLocation.Location = new System.Drawing.Point(25, 129);
            this.txtLocation.Name = "txtLocation";
            this.txtLocation.Size = new System.Drawing.Size(375, 23);
            this.txtLocation.TabIndex = 2;
            // 
            // label10
            // 
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(45)))), ((int)(((byte)(95)))));
            this.label10.Location = new System.Drawing.Point(425, 105);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(350, 18);
            this.label10.TabIndex = 3;
            this.label10.Text = "Contact email";
            // 
            // txtContact
            // 
            this.txtContact.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtContact.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtContact.Location = new System.Drawing.Point(425, 129);
            this.txtContact.Name = "txtContact";
            this.txtContact.Size = new System.Drawing.Size(375, 23);
            this.txtContact.TabIndex = 3;
            // 
            // label11
            // 
            this.label11.BackColor = System.Drawing.Color.Transparent;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(45)))), ((int)(((byte)(95)))));
            this.label11.Location = new System.Drawing.Point(25, 188);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(700, 18);
            this.label11.TabIndex = 4;
            this.label11.Text = "Description";
            // 
            // txtDescription
            // 
            this.txtDescription.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDescription.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtDescription.Location = new System.Drawing.Point(25, 212);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescription.Size = new System.Drawing.Size(775, 65);
            this.txtDescription.TabIndex = 4;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.White;
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(220)))), ((int)(((byte)(235)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.button1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(45)))), ((int)(((byte)(95)))));
            this.button1.Location = new System.Drawing.Point(570, 310);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(105, 36);
            this.button1.TabIndex = 5;
            this.button1.Text = "Cancel";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(48)))), ((int)(((byte)(100)))));
            this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.Location = new System.Drawing.Point(685, 310);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(115, 36);
            this.button2.TabIndex = 6;
            this.button2.Text = "Save lost report";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.SaveReport);
            // 
            // footerPanel
            // 
            this.footerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.footerPanel.Controls.Add(this.label2);
            this.footerPanel.Controls.Add(this.label3);
            this.footerPanel.Controls.Add(this.yellowLine);
            this.footerPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.footerPanel.Location = new System.Drawing.Point(0, 707);
            this.footerPanel.Name = "footerPanel";
            this.footerPanel.Size = new System.Drawing.Size(1200, 43);
            this.footerPanel.TabIndex = 1;
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(45)))), ((int)(((byte)(95)))));
            this.label3.Location = new System.Drawing.Point(2040, 10);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(120, 18);
            this.label3.TabIndex = 4;
            this.label3.Text = "Campus Services";
            // 
            // yellowLine
            // 
            this.yellowLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(213)))), ((int)(((byte)(35)))));
            this.yellowLine.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.yellowLine.Location = new System.Drawing.Point(0, 38);
            this.yellowLine.Name = "yellowLine";
            this.yellowLine.Size = new System.Drawing.Size(1200, 5);
            this.yellowLine.TabIndex = 5;
            // 
            // ReportLostForm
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
            this.Name = "ReportLostForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Campus Lost & Found";
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.mainPanel.ResumeLayout(false);
            this.card.ResumeLayout(false);
            this.card.PerformLayout();
            this.footerPanel.ResumeLayout(false);
            this.footerPanel.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}
