using MeetingApp.Data;
using MeetingApp.Forms;

namespace MeetingApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Uygulama baþlarken DB'yi oluþtur/kontrol et
            DatabaseHelper.InitializeDatabase();

            Application.Run(new LoginForm());
        }
    }
}