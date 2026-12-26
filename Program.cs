using System;
using System.Windows.Forms;

namespace KayipAslan
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Db.Hazirla();
            Application.Run(new LoginForm());
        }
    }
}
