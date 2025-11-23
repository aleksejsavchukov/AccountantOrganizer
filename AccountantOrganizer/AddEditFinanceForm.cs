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
    public partial class AddEditFinanceForm : Form
    {
        private Guna2TextBox txtAmount, txtComment;
        private Guna2DateTimePicker dtpOperationDate;
        private Guna2ComboBox cmbOperationType, cmbPaymentMethod, cmbStatus;
        private int? editingOperationId = null;

        // ВРЕМЕННО: убираем статус "Ожидает" пока не выясним ограничения БД
        private Dictionary<string, List<string>> allowedStatusPaymentCombinations = new Dictionary<string, List<string>>
        {
            { "Наличные", new List<string> { "Проведена", "Отменена" } },
            { "Безналичные", new List<string> { "Проведена", "Отменена" } }, // Убрали "Ожидает"
            { "Перевод", new List<string> { "Проведена", "Отменена" } }      // Убрали "Ожидает"
        };

        public AddEditFinanceForm()
        {
            InitializeComponent();
            CreateInterface();
        }

        public AddEditFinanceForm(int operationId, string operationDate, string operationType,
            string amount, string paymentMethod, string status, string comment) : this()
        {
            this.editingOperationId = operationId;
            this.Text = "Редактирование операции";

            // Заполняем поля данными
            if (DateTime.TryParse(operationDate, out DateTime dateValue))
                dtpOperationDate.Value = dateValue;

            cmbOperationType.Text = operationType;
            txtAmount.Text = amount.Replace("₽", "").Replace("$", "").Replace("€", "").Trim();

            // Устанавливаем способ оплаты и обновляем статусы
            cmbPaymentMethod.Text = paymentMethod;
            UpdateAvailableStatuses();

            // Устанавливаем статус после обновления списка статусов
            cmbStatus.Text = status;
            txtComment.Text = comment;
        }

        private void CreateInterface()
        {
            this.Text = "Добавление финансовой операции";
            this.Size = new Size(500, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.LightYellow;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Заголовок
            var lblTitle = new Label
            {
                Text = editingOperationId == null ? "💰 НОВАЯ ОПЕРАЦИЯ" : "✏️ РЕДАКТИРОВАНИЕ ОПЕРАЦИИ",
                AutoSize = true,
                Font = new Font("Arial", 14, FontStyle.Bold),
                ForeColor = Color.DarkSlateGray,
                Location = new Point(20, 20)
            };

            // Поля формы
            int yPos = 70;
            int labelWidth = 150;
            int controlWidth = 300;

            var lblOperationDate = new Label { Text = "Дата операции:*", Location = new Point(20, yPos), AutoSize = true, Font = new Font("Arial", 9, FontStyle.Bold) };
            dtpOperationDate = new Guna2DateTimePicker { Location = new Point(labelWidth, yPos), Size = new Size(controlWidth, 30), Value = DateTime.Now };
            StyleControl(dtpOperationDate);
            yPos += 45;

            var lblOperationType = new Label { Text = "Тип операции:*", Location = new Point(20, yPos), AutoSize = true, Font = new Font("Arial", 9, FontStyle.Bold) };
            cmbOperationType = new Guna2ComboBox { Location = new Point(labelWidth, yPos), Size = new Size(controlWidth, 30) };
            cmbOperationType.Items.AddRange(new string[] { "Приход", "Расход" });
            StyleControl(cmbOperationType);
            yPos += 45;

            var lblAmount = new Label { Text = "Сумма:*", Location = new Point(20, yPos), AutoSize = true, Font = new Font("Arial", 9, FontStyle.Bold) };
            txtAmount = new Guna2TextBox { Location = new Point(labelWidth, yPos), Size = new Size(controlWidth, 30), PlaceholderText = "100000.00" };
            StyleControl(txtAmount);
            yPos += 45;

            var lblPaymentMethod = new Label { Text = "Способ оплаты:*", Location = new Point(20, yPos), AutoSize = true, Font = new Font("Arial", 9, FontStyle.Bold) };
            cmbPaymentMethod = new Guna2ComboBox { Location = new Point(labelWidth, yPos), Size = new Size(controlWidth, 30) };

            // Заполняем способами оплаты
            cmbPaymentMethod.Items.AddRange(new string[] {
                "Наличные",
                "Безналичные",
                "Перевод"
            });

            cmbPaymentMethod.SelectedIndexChanged += CmbPaymentMethod_SelectedIndexChanged;
            StyleControl(cmbPaymentMethod);
            yPos += 45;

            var lblStatus = new Label { Text = "Статус:*", Location = new Point(20, yPos), AutoSize = true, Font = new Font("Arial", 9, FontStyle.Bold) };
            cmbStatus = new Guna2ComboBox { Location = new Point(labelWidth, yPos), Size = new Size(controlWidth, 30) };
            StyleControl(cmbStatus);
            yPos += 45;

            var lblComment = new Label { Text = "Комментарий:", Location = new Point(20, yPos), AutoSize = true, Font = new Font("Arial", 9, FontStyle.Bold) };
            txtComment = new Guna2TextBox
            {
                Location = new Point(labelWidth, yPos),
                Size = new Size(controlWidth, 60),
                PlaceholderText = "Комментарий к операции...",
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };
            StyleControl(txtComment);
            yPos += 80;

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
                lblTitle, lblOperationDate, dtpOperationDate,
                lblOperationType, cmbOperationType, lblAmount, txtAmount,
                lblPaymentMethod, cmbPaymentMethod, lblStatus, cmbStatus,
                lblComment, txtComment, btnSave, btnCancel
            });

            // Устанавливаем начальный способ оплаты и обновляем статусы
            if (cmbPaymentMethod.Items.Count > 0)
                cmbPaymentMethod.SelectedIndex = 0;
            UpdateAvailableStatuses();
        }

        private void CmbPaymentMethod_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateAvailableStatuses();
        }

        private void UpdateAvailableStatuses()
        {
            if (cmbPaymentMethod.SelectedItem == null) return;

            string selectedPaymentMethod = cmbPaymentMethod.SelectedItem.ToString();
            string currentStatus = cmbStatus.SelectedItem?.ToString();

            // Очищаем и заполняем комбобокс статусов в зависимости от способа оплаты
            cmbStatus.Items.Clear();

            if (allowedStatusPaymentCombinations.ContainsKey(selectedPaymentMethod))
            {
                foreach (string status in allowedStatusPaymentCombinations[selectedPaymentMethod])
                {
                    cmbStatus.Items.Add(status);
                }

                // Восстанавливаем выбранный статус, если он допустим, иначе выбираем первый доступный
                if (!string.IsNullOrEmpty(currentStatus) && cmbStatus.Items.Contains(currentStatus))
                {
                    cmbStatus.SelectedItem = currentStatus;
                }
                else if (cmbStatus.Items.Count > 0)
                {
                    cmbStatus.SelectedIndex = 0;
                }
            }
        }

        // ... остальные методы без изменений (StyleControl, GetValidDocumentId, ValidateStatusPaymentCombination, BtnSave_Click)
        // Оставлю их без изменений чтобы не перегружать ответ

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

        private int GetValidDocumentId(SqlConnection connection)
        {
            try
            {
                // Получаем существующий ID документа из таблицы Документы
                string findQuery = "SELECT TOP 1 [ИД_документа] FROM [Документы] WHERE [ИД_документа] IS NOT NULL";
                SqlCommand findCmd = new SqlCommand(findQuery, connection);
                object result = findCmd.ExecuteScalar();

                if (result != null)
                {
                    return Convert.ToInt32(result);
                }

                // Если документов нет, создаем новый
                string insertQuery = @"INSERT INTO [Документы] 
                    ([Название], [ДатаСоздания], [ТипДокумента]) 
                    VALUES (@Name, GETDATE(), @Type);
                    SELECT SCOPE_IDENTITY();";

                SqlCommand insertCmd = new SqlCommand(insertQuery, connection);
                insertCmd.Parameters.AddWithValue("@Name", "Финансовая операция " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
                insertCmd.Parameters.AddWithValue("@Type", "ФинансоваяОперация");

                return Convert.ToInt32(insertCmd.ExecuteScalar());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при работе с документами: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 1;
            }
        }

        private bool ValidateStatusPaymentCombination(string paymentMethod, string status)
        {
            if (allowedStatusPaymentCombinations.ContainsKey(paymentMethod))
            {
                return allowedStatusPaymentCombinations[paymentMethod].Contains(status);
            }
            return false;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            // Валидация
            if (cmbOperationType.SelectedItem == null)
            {
                MessageBox.Show("Выберите тип операции!", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbOperationType.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAmount.Text) || !decimal.TryParse(txtAmount.Text, out decimal amount))
            {
                MessageBox.Show("Введите корректную сумму!", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAmount.Focus();
                return;
            }

            if (cmbPaymentMethod.SelectedItem == null)
            {
                MessageBox.Show("Выберите способ оплаты!", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbPaymentMethod.Focus();
                return;
            }

            if (cmbStatus.SelectedItem == null)
            {
                MessageBox.Show("Выберите статус операции!", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbStatus.Focus();
                return;
            }

            string paymentMethod = cmbPaymentMethod.SelectedItem.ToString();
            string status = cmbStatus.SelectedItem.ToString();

            // Дополнительная валидация комбинации способа оплаты и статуса
            if (!ValidateStatusPaymentCombination(paymentMethod, status))
            {
                string allowedStatuses = allowedStatusPaymentCombinations.ContainsKey(paymentMethod)
                    ? string.Join(", ", allowedStatusPaymentCombinations[paymentMethod])
                    : "не определены";

                MessageBox.Show($"Недопустимая комбинация: способ оплаты '{paymentMethod}' и статус '{status}'!\n\n" +
                              $"Для способа оплаты '{paymentMethod}' допустимы статусы: {allowedStatuses}",
                              "Ошибка валидации",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var connection = DatabaseHelper.CreateConnection())
                {
                    connection.Open();

                    if (editingOperationId == null)
                    {
                        // ДОБАВЛЕНИЕ НОВОЙ ОПЕРАЦИИ
                        int documentId = GetValidDocumentId(connection);

                        string insertQuery = @"INSERT INTO [ФинансовыеОперации] 
                            ([ДатаОперации], [ТипОперации], [Сумма], [СпособОплаты], 
                             [Статус], [Комментарий], [ИД_пользователя], [ДатаПроведения], [ИД_документа])
                            VALUES (@Date, @Type, @Amount, @PaymentMethod, 
                                    @Status, @Comment, 1, GETDATE(), @DocumentId)";

                        SqlCommand cmd = new SqlCommand(insertQuery, connection);
                        cmd.Parameters.AddWithValue("@Date", dtpOperationDate.Value);
                        cmd.Parameters.AddWithValue("@Type", cmbOperationType.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@Amount", amount);
                        cmd.Parameters.AddWithValue("@PaymentMethod", paymentMethod);
                        cmd.Parameters.AddWithValue("@Status", status);
                        cmd.Parameters.AddWithValue("@Comment", string.IsNullOrWhiteSpace(txtComment.Text) ? DBNull.Value : (object)txtComment.Text.Trim());
                        cmd.Parameters.AddWithValue("@DocumentId", documentId);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Операция успешно добавлена!", "Успех",
                                          MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.DialogResult = DialogResult.OK;
                        }
                    }
                    else
                    {
                        // РЕДАКТИРОВАНИЕ СУЩЕСТВУЮЩЕЙ ОПЕРАЦИИ
                        string updateQuery = @"UPDATE [ФинансовыеОперации] 
                            SET [ДатаОперации] = @Date,
                                [ТипОперации] = @Type,
                                [Сумма] = @Amount,
                                [СпособОплаты] = @PaymentMethod,
                                [Статус] = @Status,
                                [Комментарий] = @Comment
                            WHERE [ИД_операции] = @Id";

                        SqlCommand cmd = new SqlCommand(updateQuery, connection);
                        cmd.Parameters.AddWithValue("@Id", editingOperationId.Value);
                        cmd.Parameters.AddWithValue("@Date", dtpOperationDate.Value);
                        cmd.Parameters.AddWithValue("@Type", cmbOperationType.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@Amount", amount);
                        cmd.Parameters.AddWithValue("@PaymentMethod", paymentMethod);
                        cmd.Parameters.AddWithValue("@Status", status);
                        cmd.Parameters.AddWithValue("@Comment", string.IsNullOrWhiteSpace(txtComment.Text) ? DBNull.Value : (object)txtComment.Text.Trim());

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Операция успешно обновлена!", "Успех",
                                          MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.DialogResult = DialogResult.OK;
                        }
                    }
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