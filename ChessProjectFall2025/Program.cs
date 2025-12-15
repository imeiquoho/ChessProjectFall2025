using System;
using System.Windows.Forms;

namespace ChessProjectFall2025
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Start the app with the Main Menu
            Application.Run(new MainMenu());
        }
    }
}
