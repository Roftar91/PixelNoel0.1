using PixelNoel;
using PixelNoel.AppForms;
using System;
using System.Windows.Forms;

namespace PixelNoel
{
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            using (var loginForm = new LoginForm())
            {
                var result = loginForm.ShowDialog();

                if (result == DialogResult.OK)
                {
                    var mainForm = new MainForm(
                       loginForm.CurrentUserId, 
                       loginForm.CurrentUserName
                    );
                    Application.Run(mainForm);
                }
            }
        }
    }
}