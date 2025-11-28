using CinemaManagement;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace CinemaBookingSystem
{
    public partial class SessionsForm : Form
    {
        private string currentUsername;
        private bool isAdmin;

        public SessionsForm(string username, bool admin)
        {
            currentUsername = username;
            isAdmin = admin;
            InitializeComponent();
            LoadSessions();
        }

        private void LoadSessions()
        {
            sessionsPanel.Controls.Clear();
            int yPosition = 10;

            try
            {
                DatabaseHelper db = new DatabaseHelper();

                // ИСПРАВЛЕННЫЙ ЗАПРОС ДЛЯ ВАШЕЙ СТРУКТУРЫ БАЗЫ:
                string query = @"
            SELECT s.SessionID, s.MovieID, s.SessionDate, s.SessionTime, s.Price, s.AvailableSeats,
                   m.Title, m.Genre, m.Description, m.Duration, m.ImagePath
            FROM Sessions s 
            INNER JOIN Movies m ON s.MovieID = m.MovieID 
            WHERE s.SessionDate >= Date() 
            ORDER BY s.SessionDate, s.SessionTime";

                DataTable sessions = db.ExecuteQuery(query);

                foreach (DataRow row in sessions.Rows)
                {
                    Panel sessionPanel = CreateSessionPanel(row, yPosition);
                    sessionsPanel.Controls.Add(sessionPanel);
                    yPosition += 160;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке сеансов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private Panel CreateSessionPanel(DataRow session, int yPosition)
        {
            Panel panel = new Panel();
            panel.Location = new Point(10, yPosition);
            panel.Size = new Size(700, 150);
            panel.BorderStyle = BorderStyle.FixedSingle;

            // Название фильма
            Label titleLabel = new Label();
            titleLabel.Location = new Point(10, 10);
            titleLabel.Size = new Size(500, 20);
            titleLabel.Text = session["Title"].ToString();
            titleLabel.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);

            // Жанр и время
            Label genreLabel = new Label();
            genreLabel.Location = new Point(10, 35);
            genreLabel.Size = new Size(500, 20);
            genreLabel.Text = $"Жанр: {session["Genre"]} | Продолжительность: {session["Duration"]}";

            // Описание
            Label descriptionLabel = new Label();
            descriptionLabel.Location = new Point(10, 55);
            descriptionLabel.Size = new Size(400, 40);
            descriptionLabel.Text = session["Description"].ToString();

            // Дата
            Label dateLabel = new Label();
            dateLabel.Location = new Point(10, 95);
            dateLabel.Size = new Size(120, 20);
            DateTime date = DateTime.Parse(session["SessionDate"].ToString());
            dateLabel.Text = $"Дата: {date:dd.MM.yyyy}";

            // Время
            Label timeLabel = new Label();
            timeLabel.Location = new Point(150, 95);
            timeLabel.Size = new Size(80, 20);
            timeLabel.Text = $"Время: {session["SessionTime"]}";

            // Цена
            Label priceLabel = new Label();
            priceLabel.Location = new Point(250, 95);
            priceLabel.Size = new Size(80, 20);
            priceLabel.Text = $"Цена: {session["Price"]}₽";

            // Свободные места
            Label seatsLabel = new Label();
            seatsLabel.Location = new Point(350, 95);
            seatsLabel.Size = new Size(120, 20);
            int freeSeats = Convert.ToInt32(session["AvailableSeats"]);
            seatsLabel.Text = $"Свободных мест: {freeSeats}";

            // Кнопка выбора
            Button selectButton = new Button();
            selectButton.Location = new Point(550, 100);
            selectButton.Size = new Size(120, 30);
            selectButton.Text = "Выбрать сеанс";
            selectButton.Tag = session["SessionID"];
            selectButton.Click += new EventHandler(selectButton_Click);

            panel.Controls.AddRange(new Control[] {
        titleLabel, genreLabel, descriptionLabel,
        dateLabel, timeLabel, priceLabel, seatsLabel,
        selectButton
    });

            return panel;
        }

        private int GetBookedSeatsCount(int sessionId)
        {
            try
            {
                DatabaseHelper db = new DatabaseHelper();
                string query = $"SELECT COUNT(*) FROM Bookings WHERE SessionId = {sessionId}";
                DataTable result = db.ExecuteQuery(query);
                return Convert.ToInt32(result.Rows[0][0]);
            }
            catch
            {
                return 0;
            }
        }

        private void selectButton_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            int sessionId = (int)button.Tag;

            BookingForm bookingForm = new BookingForm(sessionId, currentUsername);
            if (bookingForm.ShowDialog() == DialogResult.OK)
            {
                LoadSessions(); // Обновляем список после бронирования
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadSessions();
        }

        private void btnAddTestData_Click(object sender, EventArgs e)
        {
            try
            {
                DatabaseHelper db = new DatabaseHelper();
                db.AddTestMoviesAndSessions();
                MessageBox.Show("Тестовые данные добавлены!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadSessions();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}