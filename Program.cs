using System;
using System.Windows.Forms;

namespace CampusLostAndFoundLogandRecoveryTips
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            string connectionError;

            bool connected = CampusLostAndFound.DatabaseConnection.TestConnection(
                out connectionError);

            if (connected)
            {
                MessageBox.Show(
                    "Successfully connected to SQL Server!\n\n" +
                    "Server: DESKTOP-FNT218V\\SQLEXPRESS\n" +
                    "Database: CampusLostAndFound",
                    "SQL Server Connected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(
                    "SQL Server connection failed.\n\n" +
                    "Please check your SQL Server service and App.config.\n\n" +
                    "Details: " + connectionError,
                    "SQL Server Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            Application.Run(new Form1());
        }
    }
}
