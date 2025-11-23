using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using Guna.UI2.WinForms;
using AccountantOrganizer.Data;
using System.Collections.Generic;
using System.Linq;

namespace AccountantOrganizer
{
    public partial class AddEditTaskForm : Form
    {
        private Guna2TextBox txtTitle, txtDescription;
        private Guna2DateTimePicker dtpDueDate;
        private Guna2ComboBox cmbTaskType, cmbPriority, cmbStatus;
        private int? editingTaskId = null;

        // Разрешенные типы задач согласно CHECK ограничению
        private readonly List<string> allowedTaskTypes = new List<string> {
            "Напоминание", "Документ", "Встреча", "Отчет", "Оплата"
        };

        // Словарь для преобразования пользовательских типов в разрешенные
        private readonly Dictionary<string, string> taskTypeMapping = new Dictionary<string, string>
        {
            {"Рабочая", "Отчет"},
            {"Личная", "Напоминание"},
            {"Срочная", "Напоминание"},
            {"Плановая", "Отчет"},
            {"Встреча", "Встреча"},
            {"Звонок", "Встреча"},
            {"Другое", "Документ"},
            {"Финансовая", "Оплата"},
            {"Бухгалтерская", "Отчет"},
            {"Административная", "Документ"},
            {"Проектная", "Отчет"},
            {"Техническая", "Документ"}
        };

        public AddEditTaskForm()
        {
            InitializeComponent();
            CreateInterface();
        }

        public AddEditTaskForm(int taskId, string title, string description, string taskType,
            string priority, string status, string dueDate, string completionDate) : this()
        {
            this.editingTaskId = taskId;
            this.Text = "Редактирование задачи";

            // Заполняем поля данными
            txtTitle.Text = title;
            txtDescription.Text = description;

            // Преобразуем тип задачи обратно для отображения
            string displayTaskType = taskTypeMapping.ContainsValue(taskType)
                ? taskTypeMapping.FirstOrDefault(x => x.Value == taskType).Key
                : taskType;
            cmbTaskType.Text = displayTaskType;

            cmbPriority.Text = priority;
            cmbStatus.Text = status;

            if (DateTime.TryParse(dueDate, out DateTime dueDateValue))
                dtpDueDate.Value = dueDateValue;
        }

        private void CreateInterface()
        {
            this.Text = "Добавление задачи";
            this.Size = new Size(600, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.LightYellow;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Заголовок
            var lblTitle = new Label
            {
                Text = editingTaskId == null ? "📝 НОВАЯ ЗАДАЧА" : "✏️ РЕДАКТИРОВАНИЕ ЗАДАЧИ",
                AutoSize = true,
                Font = new Font("Arial", 14, FontStyle.Bold),
                ForeColor = Color.DarkSlateGray,
                Location = new Point(20, 20)
            };

            // Поля формы
            int yPos = 70;
            int labelWidth = 180;
            int controlWidth = 350;

            var lblTitleField = new Label { Text = "Заголовок:*", Location = new Point(20, yPos), AutoSize = true, Font = new Font("Arial", 9, FontStyle.Bold), ForeColor = Color.DarkSlateGray };
            txtTitle = new Guna2TextBox { Location = new Point(labelWidth, yPos), Size = new Size(controlWidth, 30), PlaceholderText = "Краткое описание задачи..." };
            StyleControl(txtTitle);
            yPos += 45;

            var lblDescription = new Label { Text = "Описание:", Location = new Point(20, yPos), AutoSize = true, Font = new Font("Arial", 9, FontStyle.Bold), ForeColor = Color.DarkSlateGray };
            txtDescription = new Guna2TextBox
            {
                Location = new Point(labelWidth, yPos),
                Size = new Size(controlWidth, 80),
                PlaceholderText = "Подробное описание задачи...",
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };
            StyleControl(txtDescription);
            yPos += 95;

            var lblTaskType = new Label { Text = "Тип задачи:*", Location = new Point(20, yPos), AutoSize = true, Font = new Font("Arial", 9, FontStyle.Bold), ForeColor = Color.DarkSlateGray };
            cmbTaskType = new Guna2ComboBox { Location = new Point(labelWidth, yPos), Size = new Size(controlWidth, 30) };

            // Заполняем комбобокс удобными для пользователя типами
            cmbTaskType.Items.AddRange(new string[] {
                "Рабочая", "Личная", "Срочная", "Плановая",
                "Встреча", "Звонок", "Финансовая", "Бухгалтерская",
                "Административная", "Проектная", "Техническая", "Другое"
            });

            // Добавляем подсказку о преобразовании типов
            var toolTip = new ToolTip();
            toolTip.SetToolTip(cmbTaskType, "Типы автоматически преобразуются в разрешенные системой:\n" +
                                          "• Рабочая/Плановая → Отчет\n" +
                                          "• Личная/Срочная → Напоминание\n" +
                                          "• Встреча/Звонок → Встреча\n" +
                                          "• Финансовая → Оплата\n" +
                                          "• Остальное → Документ");

            if (cmbTaskType.Items.Count > 0)
                cmbTaskType.SelectedIndex = 0;

            StyleControl(cmbTaskType);
            yPos += 45;

            var lblPriority = new Label { Text = "Приоритет:*", Location = new Point(20, yPos), AutoSize = true, Font = new Font("Arial", 9, FontStyle.Bold), ForeColor = Color.DarkSlateGray };
            cmbPriority = new Guna2ComboBox { Location = new Point(labelWidth, yPos), Size = new Size(controlWidth, 30) };
            cmbPriority.Items.AddRange(new string[] { "Высокий", "Средний", "Низкий" });
            cmbPriority.SelectedIndex = 1; // Средний по умолчанию
            StyleControl(cmbPriority);
            yPos += 45;

            var lblStatus = new Label { Text = "Статус:*", Location = new Point(20, yPos), AutoSize = true, Font = new Font("Arial", 9, FontStyle.Bold), ForeColor = Color.DarkSlateGray };
            cmbStatus = new Guna2ComboBox { Location = new Point(labelWidth, yPos), Size = new Size(controlWidth, 30) };
            cmbStatus.Items.AddRange(new string[] { "Новая", "В работе", "Выполнена", "Отложена", "Отменена" });
            cmbStatus.SelectedIndex = 0; // Новая по умолчанию
            StyleControl(cmbStatus);
            yPos += 45;

            var lblDueDate = new Label { Text = "Срок выполнения:*", Location = new Point(20, yPos), AutoSize = true, Font = new Font("Arial", 9, FontStyle.Bold), ForeColor = Color.DarkSlateGray };
            dtpDueDate = new Guna2DateTimePicker
            {
                Location = new Point(labelWidth, yPos),
                Size = new Size(controlWidth, 30),
                Value = DateTime.Now.AddDays(1),
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd.MM.yyyy HH:mm"
            };
            StyleControl(dtpDueDate);
            yPos += 50;

            // Информация о преобразовании типов
            var lblTypeInfo = new Label
            {
                Text = "💡 Типы задач автоматически преобразуются в системные",
                AutoSize = true,
                Font = new Font("Arial", 8),
                ForeColor = Color.Gray,
                Location = new Point(labelWidth, yPos)
            };
            yPos += 25;

            // Кнопки
            var btnSave = new Guna2Button
            {
                Text = "💾 СОХРАНИТЬ",
                Location = new Point(labelWidth, yPos),
                Size = new Size(120, 40),
                FillColor = Color.SeaGreen,
                ForeColor = Color.White,
                Font = new Font("Arial", 10, FontStyle.Bold),
                BorderColor = Color.SeaGreen
            };
            btnSave.Click += BtnSave_Click;

            var btnCancel = new Guna2Button
            {
                Text = "❌ ОТМЕНА",
                Location = new Point(labelWidth + 130, yPos),
                Size = new Size(120, 40),
                FillColor = Color.Crimson,
                ForeColor = Color.White,
                Font = new Font("Arial", 10, FontStyle.Bold),
                BorderColor = Color.Crimson
            };
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            // Добавляем элементы на форму
            this.Controls.AddRange(new Control[]
            {
                lblTitle, lblTitleField, txtTitle, lblDescription, txtDescription,
                lblTaskType, cmbTaskType, lblPriority, cmbPriority, lblStatus, cmbStatus,
                lblDueDate, dtpDueDate, lblTypeInfo, btnSave, btnCancel
            });
        }

        private void StyleControl(Control control)
        {
            if (control is Guna2TextBox txt)
            {
                txt.FillColor = Color.White;
                txt.BorderColor = Color.DarkKhaki;
            }
            else if (control is Guna2ComboBox cmb)
            {
                cmb.FillColor = Color.White;
                cmb.BorderColor = Color.DarkKhaki;
            }
            else if (control is Guna2DateTimePicker dtp)
            {
                dtp.FillColor = Color.White;
                dtp.BorderColor = Color.DarkKhaki;
            }
        }

        // Метод для преобразования пользовательского типа в системный
        private string MapTaskTypeToAllowed(string userTaskType)
        {
            if (taskTypeMapping.ContainsKey(userTaskType))
            {
                return taskTypeMapping[userTaskType];
            }

            // Если тип не найден в маппинге, используем "Документ" как значение по умолчанию
            return "Документ";
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Введите заголовок задачи!", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitle.Focus();
                return;
            }

            if (cmbTaskType.SelectedItem == null)
            {
                MessageBox.Show("Выберите тип задачи!", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbTaskType.Focus();
                return;
            }

            if (cmbPriority.SelectedItem == null)
            {
                MessageBox.Show("Выберите приоритет задачи!", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbPriority.Focus();
                return;
            }

            if (cmbStatus.SelectedItem == null)
            {
                MessageBox.Show("Выберите статус задачи!", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbStatus.Focus();
                return;
            }

            // Преобразуем тип задачи
            string userTaskType = cmbTaskType.SelectedItem.ToString();
            string systemTaskType = MapTaskTypeToAllowed(userTaskType);

            // Показываем информацию о преобразовании
            if (userTaskType != systemTaskType)
            {
                MessageBox.Show($"Тип задачи преобразован:\n\"{userTaskType}\" → \"{systemTaskType}\"",
                              "Информация",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            try
            {
                using (var connection = DatabaseHelper.CreateConnection())
                {
                    connection.Open();

                    if (editingTaskId == null)
                    {
                        // ДОБАВЛЕНИЕ НОВОЙ ЗАДАЧИ
                        string insertQuery = @"INSERT INTO [Задачи] 
                            ([Заголовок], [Описание], [ТипЗадачи], [Приоритет], [Статус], 
                             [СрокВыполнения], [ИД_пользователя], [ДатаСоздания])
                            VALUES (@Title, @Description, @TaskType, @Priority, @Status, 
                                    @DueDate, 1, GETDATE())";

                        SqlCommand cmd = new SqlCommand(insertQuery, connection);
                        cmd.Parameters.AddWithValue("@Title", txtTitle.Text.Trim());
                        cmd.Parameters.AddWithValue("@Description", string.IsNullOrWhiteSpace(txtDescription.Text) ? DBNull.Value : (object)txtDescription.Text.Trim());
                        cmd.Parameters.AddWithValue("@TaskType", systemTaskType);
                        cmd.Parameters.AddWithValue("@Priority", cmbPriority.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@Status", cmbStatus.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@DueDate", dtpDueDate.Value);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Задача успешно добавлена!", "Успех",
                                          MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.DialogResult = DialogResult.OK;
                        }
                    }
                    else
                    {
                        // РЕДАКТИРОВАНИЕ СУЩЕСТВУЮЩЕЙ ЗАДАЧИ
                        string updateQuery = @"UPDATE [Задачи] 
                            SET [Заголовок] = @Title,
                                [Описание] = @Description,
                                [ТипЗадачи] = @TaskType,
                                [Приоритет] = @Priority,
                                [Статус] = @Status,
                                [СрокВыполнения] = @DueDate
                            WHERE [ИД_задачи] = @Id";

                        SqlCommand cmd = new SqlCommand(updateQuery, connection);
                        cmd.Parameters.AddWithValue("@Id", editingTaskId.Value);
                        cmd.Parameters.AddWithValue("@Title", txtTitle.Text.Trim());
                        cmd.Parameters.AddWithValue("@Description", string.IsNullOrWhiteSpace(txtDescription.Text) ? DBNull.Value : (object)txtDescription.Text.Trim());
                        cmd.Parameters.AddWithValue("@TaskType", systemTaskType);
                        cmd.Parameters.AddWithValue("@Priority", cmbPriority.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@Status", cmbStatus.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@DueDate", dtpDueDate.Value);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Задача успешно обновлена!", "Успех",
                                          MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.DialogResult = DialogResult.OK;
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                // Обработка ошибки CHECK ограничения
                if (sqlEx.Message.Contains("CK__Задачи__ТипЗадач"))
                {
                    MessageBox.Show($"Ошибка: Недопустимый тип задачи!\n\n" +
                                  $"Разрешенные типы задач:\n{string.Join("\n", allowedTaskTypes)}",
                                  "Ошибка CHECK ограничения",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show($"Ошибка при сохранении: {sqlEx.Message}", "Ошибка",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}