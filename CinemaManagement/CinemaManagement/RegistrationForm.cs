using System;
using System.Data;
using System.Windows.Forms;

namespace CinemaManagement
{
    public partial class RegistrationForm : Form
    {
        private DatabaseHelper dbHelper;

        public RegistrationForm()
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            // Валидация
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Пожалуйста, заполните все поля");
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Пароли не совпадают");
                return;
            }

            if (password.Length < 4)
            {
                MessageBox.Show("Пароль должен содержать минимум 4 символа");
                return;
            }

            // Проверка существующего пользователя
            string checkUserQuery = "SELECT COUNT(*) FROM Users WHERE Username = ?";
            System.Data.OleDb.OleDbParameter[] checkParams = {
        new System.Data.OleDb.OleDbParameter("@Username", username)
    };

            DataTable result = dbHelper.ExecuteQuery(checkUserQuery, checkParams);

            int userCount = 0;
            if (result.Rows.Count > 0 && result.Rows[0][0] != DBNull.Value)
            {
                userCount = Convert.ToInt32(result.Rows[0][0]);
            }

            if (userCount > 0)
            {
                MessageBox.Show("Пользователь с таким именем уже существует");
                return;
            }

            // ИСПРАВЛЕННЫЙ ЗАПРОС - используем квадратные скобки для Password
            string insertQuery = "INSERT INTO Users (Username, [Password], Role) VALUES (?, ?, ?)";
            System.Data.OleDb.OleDbParameter[] insertParams = {
        new System.Data.OleDb.OleDbParameter("@Username", username),
        new System.Data.OleDb.OleDbParameter("@Password", password),
        new System.Data.OleDb.OleDbParameter("@Role", "user")
    };

            if (dbHelper.ExecuteNonQuery(insertQuery, insertParams))
            {
                MessageBox.Show("Регистрация успешна! Теперь вы можете войти в систему.");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Ошибка при регистрации");
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}