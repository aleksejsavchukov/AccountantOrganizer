using System;
using System.Windows.Forms;

namespace AccountantOrganizer
{
    public static class PermissionHelper
    {
        public static bool CheckAccess(string requiredRole, bool showMessage = true)
        {
            bool hasAccess = UserSession.Role == requiredRole;

            if (!hasAccess && showMessage)
            {
                MessageBox.Show($"Недостаточно прав для выполнения этой операции.\nТребуемая роль: {requiredRole}",
                              "Доступ запрещен",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            return hasAccess;
        }

        public static bool CheckAdminAccess(bool showMessage = true)
        {
            return CheckAccess("Администратор", showMessage);
        }

        public static bool CheckChiefAccountantAccess(bool showMessage = true)
        {
            bool hasAccess = UserSession.IsAdmin || UserSession.IsChiefAccountant;

            if (!hasAccess && showMessage)
            {
                MessageBox.Show("Недостаточно прав для выполнения этой операции.\nТребуемая роль: Главный бухгалтер или Администратор",
                              "Доступ запрещен",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            return hasAccess;
        }

        public static bool CheckAccountantAccess(bool showMessage = true)
        {
            bool hasAccess = UserSession.IsAdmin || UserSession.IsChiefAccountant || UserSession.IsAccountant;

            if (!hasAccess && showMessage)
            {
                MessageBox.Show("Недостаточно прав для выполнения этой операции.\nТребуемая роль: Бухгалтер или выше",
                              "Доступ запрещен",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            return hasAccess;
        }
    }
}