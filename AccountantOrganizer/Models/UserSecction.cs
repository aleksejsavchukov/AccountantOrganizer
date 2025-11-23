using System;

namespace AccountantOrganizer
{
    public static class UserSession
    {
        public static int UserId { get; set; }
        public static string Login { get; set; }
        public static string FullName { get; set; }
        public static string Role { get; set; }
        public static string Email { get; set; }
        public static bool IsAuthenticated { get; set; }

        public static void Initialize(int userId, string login, string fullName, string role, string email)
        {
            UserId = userId;
            Login = login;
            FullName = fullName;
            Role = role;
            Email = email;
            IsAuthenticated = true;
        }

        public static void Clear()
        {
            UserId = 0;
            Login = string.Empty;
            FullName = string.Empty;
            Role = string.Empty;
            Email = string.Empty;
            IsAuthenticated = false;
        }

        // Методы проверки ролей
        public static bool IsAdmin => Role == "Администратор";
        public static bool IsChiefAccountant => Role == "Главный бухгалтер";
        public static bool IsAccountant => Role == "Бухгалтер";
    }
}