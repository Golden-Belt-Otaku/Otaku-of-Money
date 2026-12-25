using System;
using System.Windows.Forms;

namespace OtakuOfMoney
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // The program ends when the last window is closed (see GameForm).
            new WelcomeForm().Show();
            Application.Run();
        }
    }
}
