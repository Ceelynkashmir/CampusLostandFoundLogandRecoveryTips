
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CampusLostAndFoundLogandRecoveryTips
{
    internal static class Ui
    {
        internal static readonly Color Ink =
            Color.FromArgb(37, 39, 42);

        internal static readonly Color Muted =
            Color.FromArgb(115, 119, 123);

        internal static readonly Color Line =
            Color.FromArgb(217, 218, 220);

        internal static readonly Color Page =
            Color.FromArgb(245, 245, 245);

        internal static readonly Color White = Color.White;

        internal static void Setup(Form form)
        {
            form.Text = "Campus Lost & Found";
            form.StartPosition = FormStartPosition.CenterScreen;
            form.ClientSize = new Size(1200, 750);
            form.FormBorderStyle = FormBorderStyle.FixedSingle;
            form.MaximizeBox = false;
            form.BackColor = Page;
            form.Font = new Font("Arial", 9F);
        }

        internal static Label Label(
            Control parent, string text,
            int x, int y, int w, int h,
            float size = 9F, bool bold = false,
            Color? color = null)
        {
            Label l = new Label();
            l.Text = text;
            l.Location = new Point(x, y);
            l.Size = new Size(w, h);
            l.Font = new Font("Arial", size,
                bold ? FontStyle.Bold : FontStyle.Regular);
            l.ForeColor = color ?? Ink;
            l.BackColor = Color.Transparent;
            parent.Controls.Add(l);
            return l;
        }

        internal static Panel Panel(
            Control parent, int x, int y, int w, int h)
        {
            Panel p = new Panel();
            p.Location = new Point(x, y);
            p.Size = new Size(w, h);
            p.BackColor = White;
            p.BorderStyle = BorderStyle.FixedSingle;
            parent.Controls.Add(p);
            return p;
        }

        internal static TextBox TextBox(
            Control parent, string name, string initialText,
            int x, int y, int w, int h,
            bool password = false, bool multiline = false)
        {
            TextBox t = new TextBox();
            t.Name = name;
            t.Location = new Point(x, y);
            t.Size = new Size(w, h);
            t.Font = new Font("Arial", 9F);
            t.BorderStyle = BorderStyle.FixedSingle;
            t.Text = initialText;
            t.UseSystemPasswordChar = password;
            t.Multiline = multiline;

            parent.Controls.Add(t);
            return t;
        }

        internal static Button Button(
            Control parent, string text,
            int x, int y, int w, int h,
            bool primary, EventHandler click = null)
        {
            Button b = new Button();
            b.Text = text;
            b.Location = new Point(x, y);
            b.Size = new Size(w, h);
            b.Font = new Font("Arial", 8F);
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 1;
            b.FlatAppearance.BorderColor = primary ? Ink : Line;
            b.BackColor = primary ? Ink : White;
            b.ForeColor = primary ? White : Ink;
            b.Cursor = Cursors.Hand;

            if (click != null)
                b.Click += click;

            parent.Controls.Add(b);
            return b;
        }

        internal static void Base(Form form, string active)
        {
            Setup(form);

            Panel header = new Panel();
            header.Location = new Point(0, 0);
            header.Size = new Size(1200, 58);
            header.BackColor = White;
            header.BorderStyle = BorderStyle.FixedSingle;
            form.Controls.Add(header);

            Label(header, "Campus Lost & Found",
                55, 20, 260, 20, 10F, true);

            if (active == "login")
            {
                Label(header, "Campus services",
                    1030, 21, 120, 18, 8F, false, Muted);
            }
            else
            {
                AddNavigation(header, "Dashboard", 755,
                    "dashboard", active, form);

                AddNavigation(header, "Item log", 850,
                    "log", active, form);

                AddNavigation(header, "Recovery tips", 925,
                    "tips", active, form);

                Button(header, "Log out",
                    1055, 14, 78, 30, false,
                    delegate
                    {
                        using (LogoutConfirmationForm logout =
                            new LogoutConfirmationForm())
                        {
                            logout.ShowDialog(form);
                        }
                    });
            }

            Panel footer = new Panel();
            footer.Location = new Point(0, 702);
            footer.Size = new Size(1200, 48);
            footer.BackColor = White;
            footer.BorderStyle = BorderStyle.FixedSingle;
            form.Controls.Add(footer);

            Label(footer, "Campus Lost & Found",
                55, 17, 200, 16, 8F, false, Muted);

            Label(footer, "Campus services",
                1040, 17, 120, 16, 8F, false, Muted);
        }

        private static void AddNavigation(
            Control parent, string text, int x,
            string target, string active, Form current)
        {
            Button b = Button(parent, text,
                x, 14, text == "Recovery tips" ? 112 : 78,
                30, active == target);

            b.FlatAppearance.BorderSize = 0;

            b.Click += delegate
            {
                Form next = null;

                if (target == "dashboard")
                    next = new DashboardForm();

                if (target == "log")
                    next = new ItemLogForm();

                if (target == "tips")
                    next = new RecoveryTipsForm();

                if (next != null)
                {
                    next.Show();
                    current.Hide();
                }
            };
        }
    }
}
