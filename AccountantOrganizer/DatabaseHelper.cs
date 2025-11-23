using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace AccountantOrganizer.Data
{
    public static class DatabaseHelper
    {
        // Прямо укажите строку подключения
        public static string GetConnectionString()
        {
            return @"Data Source=DESKTOP-PFJGG69;Initial Catalog=OrganaizerBugalt;Integrated Security=True";
        }

        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(GetConnectionString());
        }

        public static void TestConnection()
        {
            try
            {
                using (var connection = CreateConnection())
                {
                    connection.Open();
                    MessageBox.Show("Подключение к базе данных успешно!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения: {ex.Message}");
            }
        }
    }
}