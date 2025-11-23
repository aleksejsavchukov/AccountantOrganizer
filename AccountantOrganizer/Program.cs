using System;
using System.Windows.Forms;

namespace AccountantOrganizer
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Запускаем форму входа
            Application.Run(new Formmain());
        }
    }
}