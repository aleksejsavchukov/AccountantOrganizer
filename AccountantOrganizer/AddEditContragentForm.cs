using AccountantOrganizer.Data;
using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AccountantOrganizer
{
    public partial class AddEditContragentForm : Form
    {
        private Guna2TextBox txtName, txtTaxId, txtPhone, txtEmail;
        private Guna2ComboBox cmbType;
        private int? editingContractorId = null; // null для добавления, число для редактирования

        public AddEditContragentForm()
        {
            InitializeComponent();
            CreateInterface();
        }

        // Конструктор для редактирования
        public AddEditContragentForm(int contractorId, string name, string type, string taxId, string phone, string email) : this()
        {
            this.editingContractorId = contractorId;
            this.Text = "Редактирование контрагента";

            // Заполняем поля данными
            txtName.Text = name;
            cmbType.Text = type;
            txtTaxId.Text = taxId ?? "";
            txtPhone.Text = phone ?? "";
            txtEmail.Text = email ?? "";
        }

        private void CreateInterface()
        {
            this.Text = "Добавление контрагента";
            this.Size = new Size(450, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.LightYellow;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Заголовок
            var lblTitle = new Label
            {
                Text = editingContractorId == null ? "📋 НОВЫЙ КОНТРАГЕНТ" : "✏️ РЕДАКТИРОВАНИЕ КОНТРАГЕНТА",
                AutoSize = true,
                Font = new Font("Arial", 14, FontStyle.Bold),
                ForeColor = Color.DarkSlateGray,
                Location = new Point(20, 20)
            };

            // Поля формы
            var lblName = new Label { Text = "Наименование:*", Location = new Point(20, 70), AutoSize = true, Font = new Font("Arial", 9, FontStyle.Bold) };
            txtName = new Guna2TextBox { Location = new Point(150, 70), Size = new Size(250, 30), PlaceholderText = "ООО 'Ромашка'" };
            txtName.FillColor = Color.White;
            txtName.BorderColor = Color.DarkKhaki;

            var lblType = new Label { Text = "Тип:*", Location = new Point(20, 120), AutoSize = true, Font = new Font("Arial", 9, FontStyle.Bold) };
            cmbType = new Guna2ComboBox { Location = new Point(150, 120), Size = new Size(250, 30) };
            cmbType.Items.AddRange(new string[] { "Поставщик", "Клиент", "Партнер" });
            cmbType.FillColor = Color.White;
            cmbType.BorderColor = Color.DarkKhaki;

            var lblTaxId = new Label { Text = "ИНН:", Location = new Point(20, 170), AutoSize = true, Font = new Font("Arial", 9, FontStyle.Bold) };
            txtTaxId = new Guna2TextBox { Location = new Point(150, 170), Size = new Size(250, 30), PlaceholderText = "1234567890" };
            txtTaxId.FillColor = Color.White;
            txtTaxId.BorderColor = Color.DarkKhaki;

            var lblPhone = new Label { Text = "Телефон:", Location = new Point(20, 220), AutoSize = true, Font = new Font("Arial", 9, FontStyle.Bold) };
            txtPhone = new Guna2TextBox { Location = new Point(150, 220), Size = new Size(250, 30), PlaceholderText = "+7(999)123-45-67" };
            txtPhone.FillColor = Color.White;
            txtPhone.BorderColor = Color.DarkKhaki;

            var lblEmail = new Label { Text = "Email:", Location = new Point(20, 270), AutoSize = true, Font = new Font("Arial", 9, FontStyle.Bold) };
            txtEmail = new Guna2TextBox { Location = new Point(150, 270), Size = new Size(250, 30), PlaceholderText = "example@mail.ru" };
            txtEmail.FillColor = Color.White;
            txtEmail.BorderColor = Color.DarkKhaki;

            // Кнопки
            var btnSave = new Guna2Button
            {
                Text = "💾 СОХРАНИТЬ",
                Location = new Point(150, 330),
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
                Location = new Point(280, 330),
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
                lblTitle, lblName, txtName, lblType, cmbType,
                lblTaxId, txtTaxId, lblPhone, txtPhone,
                lblEmail, txtEmail, btnSave, btnCancel
            });
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            // ВАЛИДАЦИЯ ДАННЫХ
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Поле 'Наименование' обязательно для заполнения!", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            if (cmbType.SelectedItem == null)
            {
                MessageBox.Show("Выберите тип контрагента!", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbType.Focus();
                return;
            }

            // Валидация ИНН (если заполнен)
            if (!string.IsNullOrWhiteSpace(txtTaxId.Text) && txtTaxId.Text.Length != 10 && txtTaxId.Text.Length != 12)
            {
                MessageBox.Show("ИНН должен содержать 10 или 12 цифр!", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTaxId.Focus();
                return;
            }

            // Валидация email (если заполнен)
            if (!string.IsNullOrWhiteSpace(txtEmail.Text) && !IsValidEmail(txtEmail.Text))
            {
                MessageBox.Show("Введите корректный email адрес!", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            try
            {
                using (var connection = DatabaseHelper.CreateConnection())
                {
                    connection.Open();

                    if (editingContractorId == null)
                    {
                        // ДОБАВЛЕНИЕ НОВОГО КОНТРАГЕНТА
                        string insertQuery = @"INSERT INTO [Контрагенты] 
                    ([Наименование], [Тип], [ИНН], [Телефон], [Email], [Активен])
                    VALUES (@Name, @Type, @TaxId, @Phone, @Email, 1)";

                        SqlCommand cmd = new SqlCommand(insertQuery, connection);
                        cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Type", cmbType.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@TaxId", string.IsNullOrWhiteSpace(txtTaxId.Text) ? DBNull.Value : (object)txtTaxId.Text.Trim());
                        cmd.Parameters.AddWithValue("@Phone", string.IsNullOrWhiteSpace(txtPhone.Text) ? DBNull.Value : (object)txtPhone.Text.Trim());
                        cmd.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(txtEmail.Text) ? DBNull.Value : (object)txtEmail.Text.Trim());

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Контрагент успешно добавлен!", "Успех",
                                          MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.DialogResult = DialogResult.OK;
                        }
                    }
                    else
                    {
                        // РЕДАКТИРОВАНИЕ СУЩЕСТВУЮЩЕГО КОНТРАГЕНТА
                        string updateQuery = @"UPDATE [Контрагенты] 
                            SET [Наименование] = @Name,
                                [Тип] = @Type,
                                [ИНН] = @TaxId,
                                [Телефон] = @Phone,
                                [Email] = @Email
                            WHERE [ИД_контрагента] = @Id";

                        SqlCommand cmd = new SqlCommand(updateQuery, connection);
                        cmd.Parameters.AddWithValue("@Id", editingContractorId.Value);
                        cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Type", cmbType.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@TaxId", string.IsNullOrWhiteSpace(txtTaxId.Text) ? DBNull.Value : (object)txtTaxId.Text.Trim());
                        cmd.Parameters.AddWithValue("@Phone", string.IsNullOrWhiteSpace(txtPhone.Text) ? DBNull.Value : (object)txtPhone.Text.Trim());
                        cmd.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(txtEmail.Text) ? DBNull.Value : (object)txtEmail.Text.Trim());

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Данные контрагента успешно обновлены!", "Успех",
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

        // Метод для проверки email
        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}
