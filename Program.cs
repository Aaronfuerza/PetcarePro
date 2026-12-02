using System;
using System.Windows.Forms;

namespace PetCarePro
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {


            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Db.EnsureCreated();
            Db.EnsureAdminUser();

            Application.Run(new LoginForm());
        }
    }
}

