using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using Guna.UI2.WinForms;
using AccountantOrganizer.Data;

namespace AccountantOrganizer
{
    public partial class AddEditSettingForm : Form
    {
        private Guna2TextBox txtKey, txtValue, txtDescription;
        private int? editingSettingId = null;

        public AddEditSettingForm()
        {
            InitializeComponent();
            CreateInterface();
        }

        public AddEditSettingForm(int settingId, string key, string value, string description) : this()
        {
            this.editingSettingId = settingId;
            this.Text = "Редактирование настройки";

            // Заполняем поля данными
            txtKey.Text = key;
            txtValue.Text = value;
            txtDescription.Text = description;
        }

        private void CreateInterface()
        {
            this.Text = "Добавление настройки";
            this.Size = new Size(500, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.LightGray;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Заголовок
            var lblTitle = new Label
            {
                Text = editingSettingId == null ? "⚙️ НОВАЯ НАСТРОЙКА" : "✏️ РЕДАКТИРОВАНИЕ НАСТРОЙКИ",
                AutoSize = true,
                Font = new Font("Arial", 14, FontStyle.Bold),
                ForeColor = Color.DarkSlateGray,
                Location = new Point(20, 20)
            };

            // Поля формы
            int yPos = 70;
            int labelWidth = 120;
            int controlWidth = 320;

            var lblKey = new Label { Text = "Ключ:*", Location = new Point(20, yPos), AutoSize = true, Font = new Font("Arial", 9, FontStyle.Bold), ForeColor = Color.DarkSlateGray };
            txtKey = new Guna2TextBox { Location = new Point(labelWidth, yPos), Size = new Size(controlWidth, 30), PlaceholderText = "system.currency.default" };
            StyleControl(txtKey);
            yPos += 45;

            var lblValue = new Label { Text = "Значение:*", Location = new Point(20, yPos), AutoSize = true, Font = new Font("Arial", 9, FontStyle.Bold), ForeColor = Color.DarkSlateGray };
            txtValue = new Guna2TextBox { Location = new Point(labelWidth, yPos), Size = new Size(controlWidth, 30), PlaceholderText = "RUB" };
            StyleControl(txtValue);
            yPos += 45;

            var lblDescription = new Label { Text = "Описание:", Location = new Point(20, yPos), AutoSize = true, Font = new Font("Arial", 9, FontStyle.Bold), ForeColor = Color.DarkSlateGray };
            txtDescription = new Guna2TextBox
            {
                Location = new Point(labelWidth, yPos),
                Size = new Size(controlWidth, 80),
                PlaceholderText = "Описание назначения настройки...",
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };
            StyleControl(txtDescription);
            yPos += 100;

            // Примеры настроек
            var lblExamples = new Label
            {
                Text = "Примеры ключей:\n• system.currency.default - Валюта по умолчанию\n• tasks.auto_assign - Автоназначение задач\n• reports.default_period - Период отчетов по умолчанию",
                AutoSize = true,
                Font = new Font("Arial", 8),
                ForeColor = Color.Gray,
                Location = new Point(labelWidth, yPos)
            };
            yPos += 60;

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
                lblTitle, lblKey, txtKey, lblValue, txtValue,
                lblDescription, txtDescription, lblExamples,
                btnSave, btnCancel
            });
        }

        private void StyleControl(Control control)
        {
            if (control is Guna2TextBox txt)
            {
                txt.FillColor = Color.White;
                txt.BorderColor = Color.Crimson;
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(txtKey.Text))
            {
                MessageBox.Show("Введите ключ настройки!", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtKey.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtValue.Text))
            {
                MessageBox.Show("Введите значение настройки!", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtValue.Focus();
                return;
            }

            try
            {
                using (var connection = DatabaseHelper.CreateConnection())
                {
                    connection.Open();

                    if (editingSettingId == null)
                    {
                        // ДОБАВЛЕНИЕ НОВОЙ НАСТРОЙКИ - УБИРАЕМ РУЧНОЕ УКАЗАНИЕ ID
                        string insertQuery = @"INSERT INTO [Настройки] 
                    ([Ключ], [Значение], [Описание], [ДатаИзменения])
                    VALUES (@Key, @Value, @Description, GETDATE())";

                        SqlCommand cmd = new SqlCommand(insertQuery, connection);
                        cmd.Parameters.AddWithValue("@Key", txtKey.Text.Trim());
                        cmd.Parameters.AddWithValue("@Value", txtValue.Text.Trim());
                        cmd.Parameters.AddWithValue("@Description", string.IsNullOrWhiteSpace(txtDescription.Text) ? DBNull.Value : (object)txtDescription.Text.Trim());

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Настройка успешно добавлена!", "Успех",
                                          MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.DialogResult = DialogResult.OK;
                        }
                    }
                    else
                    {
                        // РЕДАКТИРОВАНИЕ СУЩЕСТВУЮЩЕЙ НАСТРОЙКИ (остается без изменений)
                        string updateQuery = @"UPDATE [Настройки] 
                    SET [Ключ] = @Key,
                        [Значение] = @Value,
                        [Описание] = @Description,
                        [ДатаИзменения] = GETDATE()
                    WHERE [ИД_настройки] = @Id";

                        SqlCommand cmd = new SqlCommand(updateQuery, connection);
                        cmd.Parameters.AddWithValue("@Id", editingSettingId.Value);
                        cmd.Parameters.AddWithValue("@Key", txtKey.Text.Trim());
                        cmd.Parameters.AddWithValue("@Value", txtValue.Text.Trim());
                        cmd.Parameters.AddWithValue("@Description", string.IsNullOrWhiteSpace(txtDescription.Text) ? DBNull.Value : (object)txtDescription.Text.Trim());

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Настройка успешно обновлена!", "Успех",
                                          MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.DialogResult = DialogResult.OK;
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                if (sqlEx.Number == 2627) // Ошибка уникальности
                {
                    MessageBox.Show("Настройка с таким ключом уже существует!", "Ошибка",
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