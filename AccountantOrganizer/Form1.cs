using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using AccountantOrganizer.Data;
using AccountantOrganizer.Models;


namespace AccountantOrganizer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }



        private void StyleControl(Control control)
        {
            if (control is Guna2TextBox txt)
            {
                txt.FillColor = Color.White;
                txt.BorderColor = Color.Crimson;
                txt.BorderThickness = 1;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            DatabaseHelper.TestConnection();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;


            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                User user = AuthenticateUser(login, password);



                if (user != null && user.IsActive)
                {
                    UserSession.Initialize(
                        user.UserId,
                        user.Login,
                        user.FullName,
                        user.Role,
                        user.Email
                    );

                    MessageBox.Show($"Добро пожаловать, {user.FullName}!\nРоль: {user.Role}",
                                  "Успешный вход",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Устанавливаем результат и закрываем форму
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else if (user != null && !user.IsActive)
                {
                    MessageBox.Show("Ваша учетная запись деактивирована", "Доступ запрещен",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль", "Ошибка входа",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Focus();
                    txtPassword.SelectAll();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при входе: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private User AuthenticateUser(string login, string password)
        {
            using (var connection = DatabaseHelper.CreateConnection())
            {
                string query = @"
            SELECT 
                [ИД_пользователя],
                [Логин],
                [ХешПароля],
                [Роль],
                [ФИО],
                [Email],
                [Активен],
                [ДатаСоздания]
            FROM [Пользователи] 
            WHERE [Логин] = @Login";

                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@Login", login);

                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    // Создаем объект пользователя
                    var user = new User
                    {
                        UserId = reader.GetInt32(reader.GetOrdinal("ИД_пользователя")),
                        Login = reader.GetString(reader.GetOrdinal("Логин")),
                        PasswordHash = reader.GetString(reader.GetOrdinal("ХешПароля")),
                        Role = reader.GetString(reader.GetOrdinal("Роль")),
                        FullName = reader.GetString(reader.GetOrdinal("ФИО")),
                        Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? "" : reader.GetString(reader.GetOrdinal("Email")),
                        IsActive = reader.GetBoolean(reader.GetOrdinal("Активен")),
                        CreatedDate = reader.GetDateTime(reader.GetOrdinal("ДатаСоздания"))
                    };

                    reader.Close();

                    // ВРЕМЕННО: Простая проверка пароля (без хеширования)
                    if (password == user.PasswordHash)
                    {
                        return user;
                    }
                }
                else
                {
                    reader.Close();
                }

                return null;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Временно добавьте эту кнопку в Form1
        private void btnCreateTestUser_Click_1(object sender, EventArgs e)
        {
            try
            {
                using (var connection = DatabaseHelper.CreateConnection())
                {
                    string query = @"
                IF NOT EXISTS (SELECT 1 FROM [Пользователи] WHERE [Логин] = 'admin')
                BEGIN
                    INSERT INTO [Пользователи] (
                        [Логин], [ХешПароля], [Роль], [ФИО], [Email], [Активен], [ДатаСоздания]
                    ) VALUES (
                        'admin', 'admin123', 'Администратор', 'Тест Админ', 'admin@test.com', 1, GETDATE()
                    )
                END";

                    SqlCommand cmd = new SqlCommand(query, connection);
                    connection.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Тестовый пользователь создан!\nЛогин: admin\nПароль: admin123",
                                  "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании пользователя: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}