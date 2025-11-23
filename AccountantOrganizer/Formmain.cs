using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AccountantOrganizer
{
    public partial class Formmain : Form
    {
        private Form currentActiveForm;

        public Formmain()
        {
            InitializeComponent();

            // Проверяем, авторизован ли пользователь
            if (!UserSession.IsAuthenticated)
            {
                // Если не авторизован, показываем форму входа
                ShowLoginForm();
            }
            else
            {
                // Если авторизован, настраиваем интерфейс
                SetupAccessControls();
                SetupInterface();
            }
        }

        private void ShowLoginForm()
        {
            Form1 loginForm = new Form1();
            if (loginForm.ShowDialog() == DialogResult.OK)
            {
                // После успешного входа настраиваем интерфейс
                SetupAccessControls();
            }
            else
            {
                // Если вход отменен, закрываем приложение
                Application.Exit();
            }
        }

        private void SetupAccessControls()
        {
            // Настройка прав доступа в зависимости от роли
            if (UserSession.IsAdmin)
            {
                // Полный доступ - все кнопки видны
                btn_Admin.Visible = true;
                btn_Operation.Visible = true;
                btn_Task.Visible = true;
                btn_Otchet.Visible = true;
                // Остальные кнопки тоже доступны
                btn_Contragent.Visible = true;
                btn_Dogovor.Visible = true;
                btn_Document.Visible = true;
            }
            else if (UserSession.IsChiefAccountant)
            {
                // Ограниченный доступ - скрываем админку
                btn_Admin.Visible = false;
                btn_Operation.Visible = true;
                btn_Task.Visible = true;
                btn_Otchet.Visible = true;
                // Остальные кнопки доступны
                btn_Contragent.Visible = true;
                btn_Dogovor.Visible = true;
                btn_Document.Visible = true;
            }
            else if (UserSession.IsAccountant)
            {
                // Базовый доступ - скрываем админку и отчеты
                btn_Admin.Visible = false;
                btn_Operation.Visible = true;
                btn_Task.Visible = true;
                btn_Otchet.Visible = false;
                // Остальные кнопки доступны
                btn_Contragent.Visible = true;
                btn_Dogovor.Visible = true;
                btn_Document.Visible = true;
            }

            // Обновляем заголовок
            this.Text = $"Бухгалтерский органайзер - {UserSession.FullName} ({UserSession.Role})";
        }

        private void SetupInterface()
        {
            Text = "Органайзер бухгалтера";

            // Открываем форму контрагентов по умолчанию
            OpenFormInPanel(new Contragent());
        }

        private void OpenFormInPanel(Form form)
        {
            try
            {
                // Закрываем текущую форму
                currentActiveForm?.Close();
                currentActiveForm?.Dispose();

                // Очищаем панель контента
                panel_Content.Controls.Clear();

                // Настраиваем новую форму
                form.TopLevel = false;
                form.FormBorderStyle = FormBorderStyle.None;
                form.Dock = DockStyle.Fill;

                // Добавляем в панель
                panel_Content.Controls.Add(form);
                form.Show();

                currentActiveForm = form;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии: {ex.Message}");
            }
        }

        // Обработчики кнопок
        private void btn_Contragent_Click_1(object sender, EventArgs e)
        {
            OpenFormInPanel(new Contragent());
        }

        private void btn_Dogovor_Click_1(object sender, EventArgs e)
        {
            OpenFormInPanel(new ContractsForm());
        }

        private void btn_Document_Click_1(object sender, EventArgs e)
        {
            OpenFormInPanel(new DocumentsForm());
        }

        private void btn_Operation_Click_1(object sender, EventArgs e)
        {
            OpenFormInPanel(new FinanceForm());
        }

        private void btn_Task_Click_1(object sender, EventArgs e)
        {
            OpenFormInPanel(new TasksForm());
        }

        private void btn_Otchet_Click_1(object sender, EventArgs e)
        {
            OpenFormInPanel(new ReportsForm());
        }

        private void btn_Admin_Click_1(object sender, EventArgs e)
        {
            OpenFormInPanel(new AdminForm());
        }

        private void Formmain_Load(object sender, EventArgs e)
        {

        }


    }
}
