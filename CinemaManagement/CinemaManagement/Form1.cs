using CinemaManagement;
using System;
using System.Windows.Forms;

namespace CinemaBookingSystem
{
    public partial class Form1 : Form
    {
        private bool isAdmin = false;
        private string currentUsername;

        public Form1()
        {
            InitializeComponent();
            CheckUserRole();
        }

        public Form1(string username, bool admin) : this()
        {
            currentUsername = username;
            isAdmin = admin;
            CheckUserRole();
            this.Text = $"Кинотеатр - Вход выполнен: {username}";
        }

        private void CheckUserRole()
        {
            btnAddTestData.Visible = isAdmin;
        }

        private void btnViewSessions_Click(object sender, EventArgs e)
        {
            SessionsForm sessionsForm = new SessionsForm(currentUsername, isAdmin);
            sessionsForm.Show();
            this.Hide();

            sessionsForm.FormClosed += (s, args) => this.Show();
        }

        private void btnAddTestData_Click(object sender, EventArgs e)
        {
            try
            {
                DatabaseHelper db = new DatabaseHelper();
                db.AddTestMoviesAndSessions();
                MessageBox.Show("Тестовые данные успешно добавлены!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении тестовых данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}