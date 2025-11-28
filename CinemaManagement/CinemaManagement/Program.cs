using CinemaManagement;
using System;
using System.Windows.Forms;

namespace CinemaBookingSystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Сначала показываем форму входа
            LoginForm loginForm = new LoginForm();
            if (loginForm.ShowDialog() == DialogResult.OK)
            {
                // После успешного входа показываем главную форму
                Application.Run(new Form1(loginForm.Username, loginForm.IsAdmin));
            }
        }
    }
}