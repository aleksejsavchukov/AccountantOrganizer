using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using Guna.UI2.WinForms;
using AccountantOrganizer.Data;
using System.Data;

namespace AccountantOrganizer
{
    public partial class AddEditContractForm : Form
    {
        private Guna2TextBox txtContractNumber, txtAmount, txtDescription;
        private Guna2DateTimePicker dtpStartDate, dtpEndDate;
        private Guna2ComboBox cmbContractor, cmbCurrency, cmbStatus;
        private int? editingContractId = null;

        public AddEditContractForm()
        {
            InitializeComponent();
            CreateInterface();
            LoadContractors();
        }

        public AddEditContractForm(int contractId, string contractNumber, string startDate, string contractorName, string amount, string currency, string status, string endDate) : this()
        {
            this.editingContractId = contractId;
            this.Text = "Редактирование договора";

            // Заполняем поля данными
            txtContractNumber.Text = contractNumber;

            if (DateTime.TryParse(startDate, out DateTime startDateValue))
                dtpStartDate.Value = startDateValue;

            cmbContractor.Text = contractorName;
            txtAmount.Text = amount.Replace("₽", "").Replace("$", "").Replace("€", "").Trim();
            cmbCurrency.Text = currency;
            cmbStatus.Text = status;

            if (DateTime.TryParse(endDate, out DateTime endDateValue))
                dtpEndDate.Value = endDateValue;
        }

        private void CreateInterface()
        {
            this.Text = "Добавление договора";
            this.Size = new Size(500, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.LightBlue;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Заголовок
            var lblTitle = new Label
            {
                Text = editingContractId == null ? "📄 НОВЫЙ ДОГОВОР" : "✏️ РЕДАКТИРОВАНИЕ ДОГОВОРА",
                AutoSize = true,
                Font = new Font("Arial", 14, FontStyle.Bold),
                ForeColor = Color.DarkSlateGray,
                Location = new Point(20, 20)
            };

            // Поля формы
            int yPos = 70;
            int labelWidth = 150;
            int controlWidth = 300;

            var lblContractNumber = new Label { Text = "Номер договора:*", Location = new Point(20, yPos), AutoSize = true, Font = new Font("Arial", 9, FontStyle.Bold) };
            txtContractNumber = new Guna2TextBox { Location = new Point(labelWidth, yPos), Size = new Size(controlWidth, 30), PlaceholderText = "ДГ-2024-001" };
            yPos += 45;

            var lblStartDate = new Label { Text = "Дата начала:*", Location = new Point(20, yPos), AutoSize = true, Font = new Font("Arial", 9, FontStyle.Bold) };
            dtpStartDate = new Guna2DateTimePicker { Location = new Point(labelWidth, yPos), Size = new Size(controlWidth, 30), Value = DateTime.Now };
            yPos += 45;

            var lblEndDate = new Label { Text = "Дата окончания:", Location = new Point(20, yPos), AutoSize = true, Font = new Font("Arial", 9, FontStyle.Bold) };
            dtpEndDate = new Guna2DateTimePicker { Location = new Point(labelWidth, yPos), Size = new Size(controlWidth, 30), Value = DateTime.Now.AddYears(1) };
            yPos += 45;

            var lblContractor = new Label { Text = "Контрагент:*", Location = new Point(20, yPos), AutoSize = true, Font = new Font("Arial", 9, FontStyle.Bold) };
            cmbContractor = new Guna2ComboBox { Location = new Point(labelWidth, yPos), Size = new Size(controlWidth, 30) };
            yPos += 45;

            var lblAmount = new Label { Text = "Сумма договора:*", Location = new Point(20, yPos), AutoSize = true, Font = new Font("Arial", 9, FontStyle.Bold) };
            txtAmount = new Guna2TextBox { Location = new Point(labelWidth, yPos), Size = new Size(controlWidth, 30), PlaceholderText = "100000.00" };
            yPos += 45;

            var lblCurrency = new Label { Text = "Валюта:*", Location = new Point(20, yPos), AutoSize = true, Font = new Font("Arial", 9, FontStyle.Bold) };
            cmbCurrency = new Guna2ComboBox { Location = new Point(labelWidth, yPos), Size = new Size(controlWidth, 30) };
            cmbCurrency.Items.AddRange(new string[] { "RUB", "USD", "EUR", "KZT" });
            cmbCurrency.SelectedIndex = 0;
            yPos += 45;

            var lblStatus = new Label { Text = "Статус:*", Location = new Point(20, yPos), AutoSize = true, Font = new Font("Arial", 9, FontStyle.Bold) };
            cmbStatus = new Guna2ComboBox { Location = new Point(labelWidth, yPos), Size = new Size(controlWidth, 30) };
            cmbStatus.Items.AddRange(new string[] { "Черновик", "Активен", "Исполнен", "Расторгнут", "Приостановлен" });
            cmbStatus.SelectedIndex = 1;
            yPos += 45;

            var lblDescription = new Label { Text = "Описание:", Location = new Point(20, yPos), AutoSize = true, Font = new Font("Arial", 9, FontStyle.Bold) };
            txtDescription = new Guna2TextBox
            {
                Location = new Point(labelWidth, yPos),
                Size = new Size(controlWidth, 60),
                PlaceholderText = "Описание договора...",
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };
            yPos += 70;

            // Стилизация контролов
            var controls = new Control[] { txtContractNumber, txtAmount, txtDescription, cmbContractor, cmbCurrency, cmbStatus };
            foreach (var control in controls)
            {
                if (control is Guna2TextBox txt)
                {
                    txt.FillColor = Color.White;
                    txt.BorderColor = Color.SteelBlue;
                }
                else if (control is Guna2ComboBox cmb)
                {
                    cmb.FillColor = Color.White;
                    cmb.BorderColor = Color.SteelBlue;
                }
            }

            dtpStartDate.FillColor = Color.White;
            dtpStartDate.BorderColor = Color.SteelBlue;
            dtpEndDate.FillColor = Color.White;
            dtpEndDate.BorderColor = Color.SteelBlue;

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
                lblTitle, lblContractNumber, txtContractNumber,
                lblStartDate, dtpStartDate, lblEndDate, dtpEndDate,
                lblContractor, cmbContractor, lblAmount, txtAmount,
                lblCurrency, cmbCurrency, lblStatus, cmbStatus,
                lblDescription, txtDescription, btnSave, btnCancel
            });
        }

        private void LoadContractors()
        {
            try
            {
                using (var connection = DatabaseHelper.CreateConnection())
                {
                    string query = @"SELECT [ИД_контрагента], [Наименование] 
                                   FROM [Контрагенты] 
                                   WHERE [Активен] = 1 
                                   ORDER BY [Наименование]";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    cmbContractor.DataSource = dataTable;
                    cmbContractor.DisplayMember = "Наименование";
                    cmbContractor.ValueMember = "ИД_контрагента";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке контрагентов: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(txtContractNumber.Text))
            {
                MessageBox.Show("Введите номер договора!", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtContractNumber.Focus();
                return;
            }

            if (cmbContractor.SelectedValue == null)
            {
                MessageBox.Show("Выберите контрагента!", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbContractor.Focus();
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

                    if (editingContractId == null)
                    {
                        // ДОБАВЛЕНИЕ НОВОГО ДОГОВОРА - АДАПТИРОВАНО ПОД ВАШУ БД
                        string insertQuery = @"INSERT INTO [Договоры] 
                            ([НомерДоговора], [ДатаНачала], [ДатаОкончания], [ИД_контрагента], 
                             [СуммаДоговора], [Валюта], [Описание], [Статус], [ДатаСоздания], [ИД_автора])
                            VALUES (@Number, @StartDate, @EndDate, @ContractorId, @Amount, @Currency, @Description, @Status, GETDATE(), 1)";

                        SqlCommand cmd = new SqlCommand(insertQuery, connection);
                        cmd.Parameters.AddWithValue("@Number", txtContractNumber.Text.Trim());
                        cmd.Parameters.AddWithValue("@StartDate", dtpStartDate.Value);
                        cmd.Parameters.AddWithValue("@EndDate", dtpEndDate.Checked ? (object)dtpEndDate.Value : DBNull.Value);
                        cmd.Parameters.AddWithValue("@ContractorId", cmbContractor.SelectedValue);
                        cmd.Parameters.AddWithValue("@Amount", amount);
                        cmd.Parameters.AddWithValue("@Currency", cmbCurrency.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@Description", string.IsNullOrWhiteSpace(txtDescription.Text) ? DBNull.Value : (object)txtDescription.Text.Trim());
                        cmd.Parameters.AddWithValue("@Status", cmbStatus.SelectedItem.ToString());

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Договор успешно добавлен!", "Успех",
                                          MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.DialogResult = DialogResult.OK;
                        }
                    }
                    else
                    {
                        // РЕДАКТИРОВАНИЕ СУЩЕСТВУЮЩЕГО ДОГОВОРА - АДАПТИРОВАНО ПОД ВАШУ БД
                        string updateQuery = @"UPDATE [Договоры] 
                            SET [НомерДоговора] = @Number,
                                [ДатаНачала] = @StartDate,
                                [ДатаОкончания] = @EndDate,
                                [ИД_контрагента] = @ContractorId,
                                [СуммаДоговора] = @Amount,
                                [Валюта] = @Currency,
                                [Описание] = @Description,
                                [Статус] = @Status
                            WHERE [ИД_договора] = @Id";

                        SqlCommand cmd = new SqlCommand(updateQuery, connection);
                        cmd.Parameters.AddWithValue("@Id", editingContractId.Value);
                        cmd.Parameters.AddWithValue("@Number", txtContractNumber.Text.Trim());
                        cmd.Parameters.AddWithValue("@StartDate", dtpStartDate.Value);
                        cmd.Parameters.AddWithValue("@EndDate", dtpEndDate.Checked ? (object)dtpEndDate.Value : DBNull.Value);
                        cmd.Parameters.AddWithValue("@ContractorId", cmbContractor.SelectedValue);
                        cmd.Parameters.AddWithValue("@Amount", amount);
                        cmd.Parameters.AddWithValue("@Currency", cmbCurrency.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@Description", string.IsNullOrWhiteSpace(txtDescription.Text) ? DBNull.Value : (object)txtDescription.Text.Trim());
                        cmd.Parameters.AddWithValue("@Status", cmbStatus.SelectedItem.ToString());

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Договор успешно обновлен!", "Успех",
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