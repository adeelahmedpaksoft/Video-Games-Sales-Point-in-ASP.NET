// =============================================
// Program.cs - Application Entry Point
// =============================================
using VideoGameSalesSystem.DAL;
using VideoGameSalesSystem.UI.Forms;

namespace VideoGameSalesSystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Test DB connection
            if (!DatabaseHelper.TestConnection())
            {
                MessageBox.Show(
                    "Cannot connect to SQL Server!\n\n" +
                    "Please check:\n" +
                    "1. SQL Server is running\n" +
                    "2. Database 'VideoGameSalesDB' exists (run Database_Setup.sql first)\n" +
                    "3. Connection string in App.config is correct\n\n" +
                    "Default: Server=localhost;Database=VideoGameSalesDB;Trusted_Connection=True",
                    "Database Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            Application.Run(new LoginForm());
        }
    }
}
