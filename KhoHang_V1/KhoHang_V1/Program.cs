using System;
using System.Windows.Forms;

namespace KhoHang_V1
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            while (true)
            {
                using (var login = new LoginForm())
                {
                    if (login.ShowDialog() != DialogResult.OK || login.AuthenticatedSession == null)
                    {
                        break;
                    }

                    using (var main = new Form1(login.AuthenticatedSession))
                    {
                        Application.Run(main);
                        if (!main.LogoutRequested)
                        {
                            break;
                        }
                    }
                }
            }
        }
    }
}
