using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using Guna.UI2.WinForms;
using AccountantOrganizer.Data;
using System.Data;

namespace AccountantOrganizer
{
    public partial class AddEditDocumentForm : Form
    {
        private Guna2TextBox txtDocumentNumber, txtAmount, txtComment;
        private Guna2DateTimePicker dtpDocumentDate, dtpDueDate;
        private Guna2ComboBox cmbDocumentType, cmbContract, cmbCurrency, cmbStatus;
        private int? editingDocumentId = null;

        public AddEditDocumentForm()
        {
            InitializeComponent();
            CreateInterface();
            LoadContracts();
        }

        public AddEditDocumentForm(int documentId, string documentNumber, string documentType,
            string documentDate, string contractNumber, string contractorName, string amount,
            string currency, string status, string dueDate) : this()
        {
            this.editingDocumentId = documentId;
            this.Text = "Редактирование документа";

            // Заполняем поля данными
            txtDocumentNumber.Text = documentNumber;
            cmbDocumentType.Text = documentType;

            if (DateTime.TryParse(documentDate, out DateTime docDateValue))
                dtpDocumentDate.Value = docDateValue;

            // Находим соответствующий договор в комбобоксе
            foreach (DataRowView item in cmbContract.Items)
            {
                string displayText = item["DisplayText"].ToString();
                if (displayText.Contains(contractNumber) && displayText.Contains(contractorName))
                {
                    cmbContract.SelectedItem = item;
                    break;
                }
            }

            txtAmount.Text = amount.Replace("₽", "").Replace("$", "").Replace("€", "").Trim();
            cmbCurrency.Text = currency;
            cmbStatus.Text = status;

            if (DateTime.TryParse(dueDate, out DateTime dueDateValue))
                dtpDueDate.Value = dueDateValue;
        }

        private void CreateInterface()
        {
            this.Text = "Добавление документа";
            this.Size = new Size(500, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.LightYellow;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Заголовок
            var lblTitle = new Label
            {
                Text = editingDocumentId == null ? "📄 НОВЫЙ ДОКУМЕНТ" : "✏️ РЕДАКТИРОВАНИЕ ДОКУМЕНТА",
                AutoSize = true,
                Font = new Font("Arial", 14, FontStyle.Bold),
                ForeColor = Color.DarkSlateGray,
                Location = new Point(20, 20)
            };

            // Поля формы
            int yPos = 70;
            int labelWidth = 150;
            int controlWidth = 300;

            var lblDocumentNumber = new Label { Text = "Номер документа:*", Location = new Point(20, yPos), AutoSize = true, Font = new Font("Arial", 9, FontStyle.Bold) };
            txtDocumentNumber = new Guna2TextBox { Location = new Point(labelWidth, yPos), Size = new Size(controlWidth, 30), PlaceholderText = "СЧ-2024-001" };
            StyleControl(txtDocumentNumber);
            yPos += 45;

            var lblDocumentType = new Label { Text = "Тип документа:*", Location = new Point(20, yPos), AutoSize = true, Font = new Font("Arial", 9, FontStyle.Bold) };
            cmbDocumentType = new Guna2ComboBox { Location = new Point(labelWidth, yPos), Size = new Size(controlWidth, 30) };
            cmbDocumentType.Items.AddRange(new string[] { "Счет", "Акт", "Накладная", "Договор", "Спецификация", "Счет-фактура" });
            StyleControl(cmbDocumentType);
            yPos += 45;

            var lblDocumentDate = new Label { Text = "Дата документа:*", Location = new Point(20, yPos), AutoSize = true, Font = new Font("Arial", 9, FontStyle.Bold) };
            dtpDocumentDate = new Guna2DateTimePicker { Location = new Point(labelWidth, yPos), Size = new Size(controlWidth, 30), Value = DateTime.Now };
            StyleControl(dtpDocumentDate);
            yPos += 45;

            var lblContract = new Label { Text = "Договор:", Location = new Point(20, yPos), AutoSize = true, Font = new Font("Arial", 9, FontStyle.Bold) };
            cmbContract = new Guna2ComboBox { Location = new Point(labelWidth, yPos), Size = new Size(controlWidth, 30) };
            StyleControl(cmbContract);
            yPos += 45;

            var lblAmount = new Label { Text = "Сумма:*", Location = new Point(20, yPos), AutoSize = true, Font = new Font("Arial", 9, FontStyle.Bold) };
            txtAmount = new Guna2TextBox { Location = new Point(labelWidth, yPos), Size = new Size(controlWidth, 30), PlaceholderText = "100000.00" };
            StyleControl(txtAmount);
            yPos += 45;

            var lblCurrency = new Label { Text = "Валюта:*", Location = new Point(20, yPos), AutoSize = true, Font = new Font("Arial", 9, FontStyle.Bold) };
            cmbCurrency = new Guna2ComboBox { Location = new Point(labelWidth, yPos), Size = new Size(controlWidth, 30) };
            cmbCurrency.Items.AddRange(new string[] { "RUB", "USD", "EUR", "KZT" });
            cmbCurrency.SelectedIndex = 0;
            StyleControl(cmbCurrency);
            yPos += 45;

            var lblStatus = new Label { Text = "Статус:*", Location = new Point(20, yPos), AutoSize = true, Font = new Font("Arial", 9, FontStyle.Bold) };
            cmbStatus = new Guna2ComboBox { Location = new Point(labelWidth, yPos), Size = new Size(controlWidth, 30) };
            cmbStatus.Items.AddRange(new string[] { "Черновик", "Ожидает оплаты", "Оплачен", "Отменен", "Просрочен" });
            cmbStatus.SelectedIndex = 1;
            StyleControl(cmbStatus);
            yPos += 45;

            var lblDueDate = new Label { Text = "Срок оплаты:", Location = new Point(20, yPos), AutoSize = true, Font = new Font("Arial", 9, FontStyle.Bold) };
            dtpDueDate = new Guna2DateTimePicker { Location = new Point(labelWidth, yPos), Size = new Size(controlWidth, 30), Value = DateTime.Now.AddDays(30) };
            StyleControl(dtpDueDate);
            yPos += 45;

            var lblComment = new Label { Text = "Комментарий:", Location = new Point(20, yPos), AutoSize = true, Font = new Font("Arial", 9, FontStyle.Bold) };
            txtComment = new Guna2TextBox
            {
                Location = new Point(labelWidth, yPos),
                Size = new Size(controlWidth, 60),
                PlaceholderText = "Дополнительная информация...",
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
                lblTitle, lblDocumentNumber, txtDocumentNumber,
                lblDocumentType, cmbDocumentType, lblDocumentDate, dtpDocumentDate,
                lblContract, cmbContract, lblAmount, txtAmount,
                lblCurrency, cmbCurrency, lblStatus, cmbStatus,
                lblDueDate, dtpDueDate, lblComment, txtComment,
                btnSave, btnCancel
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

        private void LoadContracts()
        {
            try
            {
                using (var connection = DatabaseHelper.CreateConnection())
                {
                    string query = @"SELECT 
                        cont.[ИД_договора],
                        cont.[НомерДоговора] + ' - ' + c.[Наименование] as DisplayText
                    FROM [Договоры] cont
                    INNER JOIN [Контрагенты] c ON cont.[ИД_контрагента] = c.[ИД_контрагента]
                    ORDER BY cont.[НомерДоговора]";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    cmbContract.DisplayMember = "DisplayText";
                    cmbContract.ValueMember = "ИД_договора";
                    cmbContract.DataSource = dataTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке договоров: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(txtDocumentNumber.Text))
            {
                MessageBox.Show("Введите номер документа!", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDocumentNumber.Focus();
                return;
            }

            if (cmbDocumentType.SelectedItem == null)
            {
                MessageBox.Show("Выберите тип документа!", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbDocumentType.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAmount.Text) || !decimal.TryParse(txtAmount.Text, out decimal amount))
            {
                MessageBox.Show("Введите корректную сумму!", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAmount.Focus();
                return;
            }

            try
            {
                using (var connection = DatabaseHelper.CreateConnection())
                {
                    connection.Open();

                    if (editingDocumentId == null)
                    {
                        // ДОБАВЛЕНИЕ НОВОГО ДОКУМЕНТА
                        string insertQuery = @"INSERT INTO [Документы] 
                            ([НомерДокумента], [ТипДокумента], [ДатаДокумента], [ИД_договора],
                             [Сумма], [Валюта], [Статус], [Комментарий], [СрокОплаты], 
                             [ИД_автора], [ДатаСоздания])
                            VALUES (@Number, @Type, @Date, @ContractId, @Amount, @Currency, 
                                    @Status, @Comment, @DueDate, 1, GETDATE())";

                        SqlCommand cmd = new SqlCommand(insertQuery, connection);
                        cmd.Parameters.AddWithValue("@Number", txtDocumentNumber.Text.Trim());
                        cmd.Parameters.AddWithValue("@Type", cmbDocumentType.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@Date", dtpDocumentDate.Value);
                        cmd.Parameters.AddWithValue("@ContractId", cmbContract.SelectedValue ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Amount", amount);
                        cmd.Parameters.AddWithValue("@Currency", cmbCurrency.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@Status", cmbStatus.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@Comment", string.IsNullOrWhiteSpace(txtComment.Text) ? DBNull.Value : (object)txtComment.Text.Trim());
                        cmd.Parameters.AddWithValue("@DueDate", dtpDueDate.Checked ? (object)dtpDueDate.Value : DBNull.Value);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Документ успешно добавлен!", "Успех",
                                          MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.DialogResult = DialogResult.OK;
                        }
                    }
                    else
                    {
                        // РЕДАКТИРОВАНИЕ СУЩЕСТВУЮЩЕГО ДОКУМЕНТА
                        string updateQuery = @"UPDATE [Документы] 
                            SET [НомерДокумента] = @Number,
                                [ТипДокумента] = @Type,
                                [ДатаДокумента] = @Date,
                                [ИД_договора] = @ContractId,
                                [Сумма] = @Amount,
                                [Валюта] = @Currency,
                                [Статус] = @Status,
                                [Комментарий] = @Comment,
                                [СрокОплаты] = @DueDate
                            WHERE [ИД_документа] = @Id";

                        SqlCommand cmd = new SqlCommand(updateQuery, connection);
                        cmd.Parameters.AddWithValue("@Id", editingDocumentId.Value);
                        cmd.Parameters.AddWithValue("@Number", txtDocumentNumber.Text.Trim());
                        cmd.Parameters.AddWithValue("@Type", cmbDocumentType.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@Date", dtpDocumentDate.Value);
                        cmd.Parameters.AddWithValue("@ContractId", cmbContract.SelectedValue ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Amount", amount);
                        cmd.Parameters.AddWithValue("@Currency", cmbCurrency.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@Status", cmbStatus.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@Comment", string.IsNullOrWhiteSpace(txtComment.Text) ? DBNull.Value : (object)txtComment.Text.Trim());
                        cmd.Parameters.AddWithValue("@DueDate", dtpDueDate.Checked ? (object)dtpDueDate.Value : DBNull.Value);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Документ успешно обновлен!", "Успех",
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