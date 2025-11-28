using System;
using System.Data;
using System.Windows.Forms;

namespace CinemaManagement
{
    public partial class LoginForm : Form
    {
        private DatabaseHelper dbHelper;

        public string Username { get; private set; }
        public string Role { get; private set; }
        public bool IsAuthenticated { get; private set; }
        public bool IsAdmin { get; private set; } // Добавлено свойство IsAdmin

        public LoginForm()
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper();
            IsAuthenticated = false;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // Валидация
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Пожалуйста, заполните все поля", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Проверка учетных данных
            if (AuthenticateUser(username, password))
            {
                IsAuthenticated = true;

                // Устанавливаем свойства для доступа из Program.cs
                this.Username = username;
                this.IsAdmin = (Role == "Admin"); // Предполагаем, что роль "Admin" дает права администратора

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Неверное имя пользователя или пароль", "Ошибка входа",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private bool AuthenticateUser(string username, string password)
        {
            // Используем квадратные скобки для Password
            string query = "SELECT Username, Role FROM Users WHERE Username = ? AND [Password] = ?";

            System.Data.OleDb.OleDbParameter[] parameters = {
                new System.Data.OleDb.OleDbParameter("@Username", username),
                new System.Data.OleDb.OleDbParameter("@Password", password)
            };

            DataTable result = dbHelper.ExecuteQuery(query, parameters);

            if (result.Rows.Count > 0)
            {
                Username = result.Rows[0]["Username"].ToString();
                Role = result.Rows[0]["Role"].ToString();
                IsAdmin = (Role == "Admin"); // Устанавливаем IsAdmin на основе роли
                return true;
            }

            return false;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            RegistrationForm regForm = new RegistrationForm();
            if (regForm.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show("Регистрация прошла успешно! Теперь вы можете войти.", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnLogin_Click(sender, e);
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            txtUsername.Focus();
        }
    }
}