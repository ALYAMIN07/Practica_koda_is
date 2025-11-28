using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Windows.Forms;

namespace CinemaManagement
{
    public class DatabaseHelper
    {
        private string connectionString;
        private string databasePath;

        public DatabaseHelper()
        {
            databasePath = Path.Combine(Application.StartupPath, "Cinema.accdb");
            connectionString = $@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={databasePath}";

            if (!File.Exists(databasePath))
            {
                CreateDatabase();
            }
            else
            {
                CheckAndFixDatabase();
            }
        }

        public void CreateDatabase()
        {
            try
            {
                using (var connection = new OleDbConnection(connectionString))
                {
                    connection.Open();

                    // Таблица Users
                    string createUsersTable = @"
                        CREATE TABLE Users (
                            UserID AUTOINCREMENT PRIMARY KEY,
                            Username TEXT NOT NULL UNIQUE,
                            [Password] TEXT NOT NULL,
                            Role TEXT DEFAULT 'user'
                        )";

                    using (var command = new OleDbCommand(createUsersTable, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    // Таблица Movies
                    string createMoviesTable = @"
                        CREATE TABLE Movies (
                            MovieID AUTOINCREMENT PRIMARY KEY,
                            Title TEXT NOT NULL,
                            Description MEMO,
                            ImagePath TEXT,
                            Duration TEXT,
                            Genre TEXT
                        )";

                    using (var command = new OleDbCommand(createMoviesTable, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    // Таблица Sessions
                    string createSessionsTable = @"
                        CREATE TABLE Sessions (
                            SessionID AUTOINCREMENT PRIMARY KEY,
                            MovieID INTEGER,
                             SessionDate DATETIME,
                             SessionTime TEXT,
                             Price CURRENCY,
                             AvailableSeats INTEGER
                        )";

                    using (var command = new OleDbCommand(createSessionsTable, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    // Таблица Bookings для бронирований
                    string createBookingsTable = @"
                        CREATE TABLE Bookings (
                            BookingID AUTOINCREMENT PRIMARY KEY,
                            SessionID INTEGER,
                            UserID INTEGER,
                            BookingDate DATETIME,
                            FOREIGN KEY (SessionID) REFERENCES Sessions(SessionID),
                            FOREIGN KEY (UserID) REFERENCES Users(UserID)
                        )";

                    using (var command = new OleDbCommand(createBookingsTable, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    AddTestUsers(connection);
                }

                MessageBox.Show("База данных создана успешно!\n\nТестовые пользователи:\nadmin / admin123 (администратор)\nuser / user123 (пользователь)",
                    "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка создания базы данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddTestUsers(OleDbConnection connection)
        {
            string[] testUsers = {
                "INSERT INTO Users (Username, [Password], Role) VALUES ('admin', 'admin123', 'admin')",
                "INSERT INTO Users (Username, [Password], Role) VALUES ('user', 'user123', 'user')"
            };

            foreach (string query in testUsers)
            {
                using (var command = new OleDbCommand(query, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        private void CheckAndFixDatabase()
        {
            try
            {
                using (var connection = new OleDbConnection(connectionString))
                {
                    connection.Open();
                    using (var command = new OleDbCommand("SELECT TOP 1 * FROM Users", connection))
                    {
                        using (var reader = command.ExecuteReader()) { }
                    }
                }
            }
            catch
            {
                MessageBox.Show("Обнаружена проблема с базой данных. Пересоздаем...", "Информация");
                if (File.Exists(databasePath))
                {
                    File.Delete(databasePath);
                }
                CreateDatabase();
            }
        }

        // МЕТОД ДЛЯ РЕГИСТРАЦИИ ПОЛЬЗОВАТЕЛЯ
        public bool RegisterUser(string username, string password)
        {
            try
            {
                // Проверяем, нет ли уже такого пользователя
                string checkQuery = "SELECT COUNT(*) FROM Users WHERE Username = ?";
                var checkParameters = new OleDbParameter[]
                {
                    new OleDbParameter("@Username", username)
                };

                DataTable result = ExecuteQuery(checkQuery, checkParameters);
                int userCount = Convert.ToInt32(result.Rows[0][0]);

                if (userCount > 0)
                {
                    MessageBox.Show("Пользователь с таким именем уже существует!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                // Регистрируем нового пользователя
                string insertQuery = "INSERT INTO Users (Username, [Password], Role) VALUES (?, ?, 'user')";
                var insertParameters = new OleDbParameter[]
                {
                    new OleDbParameter("@Username", username),
                    new OleDbParameter("@Password", password)
                };

                bool success = ExecuteNonQuery(insertQuery, insertParameters);
                if (success)
                {
                    MessageBox.Show("Регистрация прошла успешно!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                return success;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка регистрации: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // МЕТОД ДЛЯ АВТОРИЗАЦИИ ПОЛЬЗОВАТЕЛЯ
        public DataTable AuthenticateUser(string username, string password)
        {
            string query = "SELECT UserID, Username, Role FROM Users WHERE Username = ? AND [Password] = ?";
            var parameters = new OleDbParameter[]
            {
                new OleDbParameter("@Username", username),
                new OleDbParameter("@Password", password)
            };

            return ExecuteQuery(query, parameters);
        }

        // УНИВЕРСАЛЬНЫЕ МЕТОДЫ ДЛЯ РАБОТЫ С БАЗОЙ
        public bool ExecuteNonQuery(string query, OleDbParameter[] parameters = null)
        {
            try
            {
                using (var connection = new OleDbConnection(connectionString))
                {
                    connection.Open();
                    using (var command = new OleDbCommand(query, connection))
                    {
                        if (parameters != null)
                        {
                            command.Parameters.AddRange(parameters);
                        }
                        command.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка выполнения запроса: {ex.Message}\n\nЗапрос: {query}", "Ошибка БД");
                return false;
            }
        }

        public DataTable ExecuteQuery(string query, OleDbParameter[] parameters = null)
        {
            DataTable dataTable = new DataTable();
            try
            {
                using (var connection = new OleDbConnection(connectionString))
                {
                    connection.Open();
                    using (var command = new OleDbCommand(query, connection))
                    {
                        if (parameters != null)
                        {
                            command.Parameters.AddRange(parameters);
                        }
                        using (var adapter = new OleDbDataAdapter(command))
                        {
                            adapter.Fill(dataTable);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка выполнения запроса: {ex.Message}\n\nЗапрос: {query}", "Ошибка БД");
            }
            return dataTable;
        }
        private bool CheckTableExists(OleDbConnection connection, string tableName)
        {
            try
            {
                DataTable schema = connection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables,
                    new object[] { null, null, tableName, "TABLE" });
                return schema.Rows.Count > 0;
            }
            catch
            {
                return false;
            }
        }
        public void AddTestMoviesAndSessions()
        {
            try
            {
                using (var connection = new OleDbConnection(connectionString))
                {
                    connection.Open();

                    // Очищаем существующие данные
                    if (CheckTableExists(connection, "Bookings"))
                        ExecuteNonQuery("DELETE FROM Bookings");

                    if (CheckTableExists(connection, "Sessions"))
                        ExecuteNonQuery("DELETE FROM Sessions");

                    if (CheckTableExists(connection, "Movies"))
                        ExecuteNonQuery("DELETE FROM Movies");

                    // Добавляем тестовые фильмы и сохраняем их ID
                    var movieIds = new Dictionary<string, int>();
                    var movies = new[]
                    {
                new { Title = "Аватар: Путь воды", Description = "Продолжение эпической саги Джеймса Кэмерона о планете Пандора.", Duration = "3ч 12м", Genre = "Фантастика" },
                new { Title = "Оппенгеймер", Description = "История создания атомной бомбы Робертом Оппенгеймером.", Duration = "3ч 00м", Genre = "Драма" },
                new { Title = "Гарри Поттер и Дары Смерти", Description = "Финальная часть истории о юном волшебнике.", Duration = "2ч 30м", Genre = "Фэнтези" },
                new { Title = "Крепкий орешек", Description = "Классический боевик о полицейском Джоне Макклейне.", Duration = "2ч 12м", Genre = "Боевик" },
                new { Title = "Король Лев", Description = "История взросления львенка Симбы в африканской саванне.", Duration = "1ч 28м", Genre = "Мультфильм" }
            };

                    string insertMovieQuery = "INSERT INTO Movies (Title, Description, Duration, Genre) VALUES (?, ?, ?, ?)";

                    foreach (var movie in movies)
                    {
                        using (var command = new OleDbCommand(insertMovieQuery, connection))
                        {
                            command.Parameters.AddWithValue("@Title", movie.Title);
                            command.Parameters.AddWithValue("@Description", movie.Description);
                            command.Parameters.AddWithValue("@Duration", movie.Duration);
                            command.Parameters.AddWithValue("@Genre", movie.Genre);

                            command.ExecuteNonQuery();
                        }

                        // Получаем ID только что добавленного фильма
                        using (var command = new OleDbCommand("SELECT @@IDENTITY", connection))
                        {
                            int movieId = Convert.ToInt32(command.ExecuteScalar());
                            movieIds[movie.Title] = movieId;
                        }
                    }

                    // Добавляем тестовые сеансы с правильными MovieID
                    string insertSessionQuery = @"
                INSERT INTO Sessions (MovieID, SessionDate, SessionTime, Price, AvailableSeats) 
                VALUES (?, ?, ?, ?, ?)";

                    DateTime today = DateTime.Today;
                    var sessions = new[]
                    {
                new { MovieTitle = "Аватар: Путь воды", Date = today.AddDays(1), Time = "10:00", Price = 350, Seats = 50 },
                new { MovieTitle = "Аватар: Путь воды", Date = today.AddDays(1), Time = "14:30", Price = 400, Seats = 45 },
                new { MovieTitle = "Оппенгеймер", Date = today, Time = "16:00", Price = 450, Seats = 30 },
                new { MovieTitle = "Оппенгеймер", Date = today.AddDays(1), Time = "19:00", Price = 500, Seats = 25 },
                new { MovieTitle = "Гарри Поттер и Дары Смерти", Date = today, Time = "12:00", Price = 300, Seats = 60 },
                new { MovieTitle = "Крепкий орешек", Date = today.AddDays(2), Time = "21:00", Price = 350, Seats = 40 },
                new { MovieTitle = "Король Лев", Date = today, Time = "11:00", Price = 250, Seats = 70 }
            };

                    foreach (var session in sessions)
                    {
                        int movieId = movieIds[session.MovieTitle];

                        using (var command = new OleDbCommand(insertSessionQuery, connection))
                        {
                            command.Parameters.AddWithValue("@MovieID", movieId);
                            command.Parameters.AddWithValue("@SessionDate", session.Date);
                            command.Parameters.AddWithValue("@SessionTime", session.Time);
                            command.Parameters.AddWithValue("@Price", session.Price);
                            command.Parameters.AddWithValue("@AvailableSeats", session.Seats);

                            command.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Тестовые фильмы и сеансы добавлены!\n\nДобавлено фильмов: " + movies.Length + "\nДобавлено сеансов: " + sessions.Length,
                        "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления тестовых данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ДОПОЛНИТЕЛЬНЫЕ МЕТОДЫ
        public void ShowDatabaseStructure()
        {
            try
            {
                using (var connection = new OleDbConnection(connectionString))
                {
                    connection.Open();

                    DataTable tables = connection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables,
                        new object[] { null, null, null, "TABLE" });

                    string structure = "Структура базы данных:\n\n";

                    foreach (DataRow table in tables.Rows)
                    {
                        string tableName = table["TABLE_NAME"].ToString();
                        structure += $"Таблица: {tableName}\n";

                        DataTable columns = connection.GetOleDbSchemaTable(OleDbSchemaGuid.Columns,
                            new object[] { null, null, tableName, null });

                        foreach (DataRow column in columns.Rows)
                        {
                            string columnName = column["COLUMN_NAME"].ToString();
                            string dataType = column["DATA_TYPE"].ToString();
                            structure += $"  - {columnName} (тип: {dataType})\n";
                        }
                        structure += "\n";
                    }

                    MessageBox.Show(structure, "Структура базы данных");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка получения структуры: {ex.Message}");
            }
        }

        public void RecreateDatabase()
        {
            if (File.Exists(databasePath))
            {
                File.Delete(databasePath);
            }
            CreateDatabase();
        }
    }
}