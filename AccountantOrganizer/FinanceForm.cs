using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using Guna.UI2.WinForms;
using AccountantOrganizer.Data;
using System.IO;
using System.Diagnostics;

namespace AccountantOrganizer
{
    public partial class FinanceForm : Form
    {
        private DataGridView dataGridView;
        private Guna2Button btnAdd, btnEdit, btnDelete, btnRefresh, btnPrint, btnExport;
        private Guna2TextBox txtSearch;
        private Guna2ComboBox cmbFilterType;

        public FinanceForm()
        {
            InitializeComponent();
            CreateInterface();
            LoadFinancialOperations();
        }

        private void CreateInterface()
        {
            this.Text = "Финансовые операции";
            this.BackColor = Color.LightYellow;
            this.WindowState = FormWindowState.Maximized;

            // Панель управления
            var panelControls = new Guna2Panel();
            panelControls.Dock = DockStyle.Top;
            panelControls.Height = 90;
            panelControls.FillColor = Color.DarkKhaki;
            panelControls.BorderColor = Color.Goldenrod;
            panelControls.BorderThickness = 1;
            this.Controls.Add(panelControls);

            // Поле поиска
            var lblSearch = new Label { Text = "Поиск:", Location = new Point(10, 15), AutoSize = true, ForeColor = Color.DarkSlateGray, Font = new Font("Arial", 9, FontStyle.Bold) };
            txtSearch = new Guna2TextBox();
            txtSearch.Location = new Point(60, 12);
            txtSearch.Size = new Size(200, 25);
            txtSearch.PlaceholderText = "Тип операции, статус...";
            txtSearch.FillColor = Color.LightYellow;
            txtSearch.BorderColor = Color.Goldenrod;
            txtSearch.BorderThickness = 1;
            txtSearch.TextChanged += TxtSearch_TextChanged;

            // Фильтр по типу операции
            var lblFilter = new Label { Text = "Тип:", Location = new Point(10, 55), AutoSize = true, ForeColor = Color.DarkSlateGray, Font = new Font("Arial", 9, FontStyle.Bold) };
            cmbFilterType = new Guna2ComboBox();
            cmbFilterType.Location = new Point(60, 52);
            cmbFilterType.Size = new Size(150, 25);
            cmbFilterType.FillColor = Color.LightYellow;
            cmbFilterType.BorderColor = Color.Goldenrod;
            cmbFilterType.BorderThickness = 1;
            cmbFilterType.Items.AddRange(new string[] { "Все операции", "Приход", "Расход" });
            cmbFilterType.SelectedIndex = 0;
            cmbFilterType.SelectedIndexChanged += CmbFilterType_SelectedIndexChanged;

            // Кнопки
            btnAdd = new Guna2Button();
            btnAdd.Text = "➕ Добавить";
            btnAdd.Location = new Point(270, 10);
            btnAdd.Size = new Size(100, 30);
            btnAdd.FillColor = Color.SteelBlue;
            btnAdd.ForeColor = Color.White;
            btnAdd.BorderColor = Color.SteelBlue;
            btnAdd.BorderThickness = 1;
            btnAdd.Font = new Font("Arial", 9);
            btnAdd.Click += BtnAdd_Click;

            btnEdit = new Guna2Button();
            btnEdit.Text = "✏️ Редакт.";
            btnEdit.Location = new Point(270, 45);
            btnEdit.Size = new Size(100, 30);
            btnEdit.FillColor = Color.DarkOrange;
            btnEdit.ForeColor = Color.White;
            btnEdit.BorderColor = Color.DarkOrange;
            btnEdit.BorderThickness = 1;
            btnEdit.Font = new Font("Arial", 9);
            btnEdit.Click += BtnEdit_Click;

            btnDelete = new Guna2Button();
            btnDelete.Text = "❌ Удалить";
            btnDelete.Location = new Point(380, 10);
            btnDelete.Size = new Size(100, 30);
            btnDelete.FillColor = Color.Crimson;
            btnDelete.ForeColor = Color.White;
            btnDelete.BorderColor = Color.Crimson;
            btnDelete.BorderThickness = 1;
            btnDelete.Font = new Font("Arial", 9);
            btnDelete.Click += BtnDelete_Click;

            btnRefresh = new Guna2Button();
            btnRefresh.Text = "🔄 Обновить";
            btnRefresh.Location = new Point(380, 45);
            btnRefresh.Size = new Size(100, 30);
            btnRefresh.FillColor = Color.SeaGreen;
            btnRefresh.ForeColor = Color.White;
            btnRefresh.BorderColor = Color.SeaGreen;
            btnRefresh.BorderThickness = 1;
            btnRefresh.Font = new Font("Arial", 9);
            btnRefresh.Click += BtnRefresh_Click;

            btnPrint = new Guna2Button();
            btnPrint.Text = "🖨️ Печать";
            btnPrint.Location = new Point(490, 10);
            btnPrint.Size = new Size(100, 30);
            btnPrint.FillColor = Color.Teal;
            btnPrint.ForeColor = Color.White;
            btnPrint.BorderColor = Color.Teal;
            btnPrint.BorderThickness = 1;
            btnPrint.Font = new Font("Arial", 9);
            btnPrint.Click += BtnPrint_Click;

            btnExport = new Guna2Button();
            btnExport.Text = "📤 Экспорт";
            btnExport.Location = new Point(490, 45);
            btnExport.Size = new Size(100, 30);
            btnExport.FillColor = Color.Purple;
            btnExport.ForeColor = Color.White;
            btnExport.BorderColor = Color.Purple;
            btnExport.BorderThickness = 1;
            btnExport.Font = new Font("Arial", 9);
            btnExport.Click += BtnExport_Click;

            // Добавляем элементы на панель
            panelControls.Controls.AddRange(new Control[]
            {
                lblSearch, txtSearch, lblFilter, cmbFilterType,
                btnAdd, btnEdit, btnDelete, btnRefresh, btnPrint, btnExport
            });

            // Таблица данных
            dataGridView = new DataGridView();
            dataGridView.Dock = DockStyle.Fill;
            dataGridView.AutoGenerateColumns = false;
            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView.MultiSelect = false;
            dataGridView.ReadOnly = true;
            dataGridView.BackgroundColor = Color.LightYellow;
            dataGridView.BorderStyle = BorderStyle.None;
            dataGridView.EnableHeadersVisualStyles = false;

            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.AllowUserToResizeColumns = true;
            dataGridView.AllowUserToResizeRows = false;
            dataGridView.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;

            // Стилизация
            dataGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkKhaki;
            dataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.DarkSlateGray;
            dataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 9, FontStyle.Bold);
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridView.ColumnHeadersHeight = 210;

            // Высота строк
            dataGridView.RowTemplate.Height = 30;

            // Колонки таблицы - АДАПТИРОВАНЫ ПОД ВАШУ БД
            dataGridView.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn() {
                    Name = "OperationId",
                    DataPropertyName = "OperationId",
                    HeaderText = "ID",
                    Width = 60,
                    MinimumWidth = 50,
                    ReadOnly = true,
                    Visible = false
                },
                new DataGridViewTextBoxColumn() {
                    Name = "OperationDate",
                    DataPropertyName = "OperationDate",
                    HeaderText = "ДАТА ОПЕРАЦИИ",
                    Width = 120,
                    MinimumWidth = 100
                },
                new DataGridViewTextBoxColumn() {
                    Name = "OperationType",
                    DataPropertyName = "OperationType",
                    HeaderText = "ТИП ОПЕРАЦИИ",
                    Width = 100,
                    MinimumWidth = 80
                },
                new DataGridViewTextBoxColumn() {
                    Name = "Amount",
                    DataPropertyName = "Amount",
                    HeaderText = "СУММА",
                    Width = 120,
                    MinimumWidth = 100,
                    DefaultCellStyle = new DataGridViewCellStyle()
                    {
                        Alignment = DataGridViewContentAlignment.MiddleRight,
                        Format = "N2"
                    }
                },
                new DataGridViewTextBoxColumn() {
                    Name = "PaymentMethod",
                    DataPropertyName = "PaymentMethod",
                    HeaderText = "СПОСОБ ОПЛАТЫ",
                    Width = 150,
                    MinimumWidth = 120
                },
                new DataGridViewTextBoxColumn() {
                    Name = "Status",
                    DataPropertyName = "Status",
                    HeaderText = "СТАТУС",
                    Width = 120,
                    MinimumWidth = 100
                },
                new DataGridViewTextBoxColumn() {
                    Name = "Comment",
                    DataPropertyName = "Comment",
                    HeaderText = "КОММЕНТАРИЙ",
                    MinimumWidth = 200,
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                }
            });

            // Чередование цветов строк
            dataGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.LemonChiffon;

            // Стиль для обычных строк
            dataGridView.DefaultCellStyle.Font = new Font("Arial", 9);
            dataGridView.DefaultCellStyle.ForeColor = Color.DarkSlateGray;
            dataGridView.DefaultCellStyle.SelectionBackColor = Color.SteelBlue;
            dataGridView.DefaultCellStyle.SelectionForeColor = Color.White;
            dataGridView.DefaultCellStyle.Padding = new Padding(3);
            dataGridView.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            this.Controls.Add(dataGridView);

            // Включаем нумерацию строк
            dataGridView.RowHeadersVisible = true;
            dataGridView.RowHeadersWidth = 50;
            dataGridView.RowPostPaint += DataGridView_RowPostPaint;
        }

        // Метод для нумерации строк
        private void DataGridView_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            var grid = sender as DataGridView;
            if (grid == null) return;

            string rowNumber = (e.RowIndex + 1).ToString();

            var centerFormat = new StringFormat()
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            var headerBounds = new Rectangle(
                e.RowBounds.Left,
                e.RowBounds.Top,
                grid.RowHeadersWidth,
                e.RowBounds.Height);

            using (var brush = new SolidBrush(grid.RowHeadersDefaultCellStyle.ForeColor))
            {
                e.Graphics.DrawString(
                    rowNumber,
                    grid.Font,
                    brush,
                    headerBounds,
                    centerFormat);
            }
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void CmbFilterType_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (dataGridView.DataSource is DataTable dataTable)
            {
                string searchText = txtSearch.Text.Trim();
                string typeFilter = cmbFilterType.SelectedIndex > 0 ? cmbFilterType.SelectedItem.ToString() : "";

                string filter = "";

                if (!string.IsNullOrEmpty(searchText))
                {
                    filter += $@"[OperationType] LIKE '%{searchText}%' OR 
                                [Status] LIKE '%{searchText}%' OR 
                                [PaymentMethod] LIKE '%{searchText}%' OR
                                [Comment] LIKE '%{searchText}%'";
                }

                if (!string.IsNullOrEmpty(typeFilter))
                {
                    if (!string.IsNullOrEmpty(filter))
                        filter += " AND ";
                    filter += $"[OperationType] = '{typeFilter}'";
                }

                try
                {
                    dataTable.DefaultView.RowFilter = filter;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка фильтрации: {ex.Message}", "Ошибка",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LoadFinancialOperations()
        {
            try
            {
                using (var connection = DatabaseHelper.CreateConnection())
                {
                    // ЗАПРОС АДАПТИРОВАН ПОД ВАШУ СТРУКТУРУ БД
                    string query = @"SELECT 
                        [ИД_операции] as OperationId,
                        FORMAT([ДатаОперации], 'dd.MM.yyyy') as OperationDate,
                        [ТипОперации] as OperationType,
                        FORMAT([Сумма], 'N2') as Amount,
                        [СпособОплаты] as PaymentMethod,
                        [Статус] as Status,
                        [Комментарий] as Comment
                    FROM [ФинансовыеОперации]
                    ORDER BY [ДатаОперации] DESC, [ИД_операции] DESC";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataGridView.DataSource = dataTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке операций: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            var addForm = new AddEditFinanceForm();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                LoadFinancialOperations();
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView.SelectedRows[0];
                int operationId = Convert.ToInt32(selectedRow.Cells["OperationId"].Value);
                string operationDate = selectedRow.Cells["OperationDate"].Value.ToString();
                string operationType = selectedRow.Cells["OperationType"].Value.ToString();
                string amount = selectedRow.Cells["Amount"].Value.ToString();
                string paymentMethod = selectedRow.Cells["PaymentMethod"].Value.ToString();
                string status = selectedRow.Cells["Status"].Value.ToString();
                string comment = selectedRow.Cells["Comment"].Value?.ToString() ?? "";

                var editForm = new AddEditFinanceForm(operationId, operationDate, operationType,
                    amount, paymentMethod, status, comment);

                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadFinancialOperations();
                }
            }
            else
            {
                MessageBox.Show("Выберите операцию для редактирования", "Внимание",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView.SelectedRows[0];
                string operationDate = selectedRow.Cells["OperationDate"].Value.ToString();
                string operationType = selectedRow.Cells["OperationType"].Value.ToString();
                string amount = selectedRow.Cells["Amount"].Value.ToString();

                DialogResult result = MessageBox.Show(
                    $"Вы уверены, что хотите удалить операцию:\n{operationType} от {operationDate}\nСумма: {amount}?",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        int operationId = Convert.ToInt32(selectedRow.Cells["OperationId"].Value);

                        using (var connection = DatabaseHelper.CreateConnection())
                        {
                            // ИСПРАВЛЕНО: правильное название таблицы
                            string query = "DELETE FROM [ФинансовыеОперации] WHERE [ИД_операции] = @Id";
                            SqlCommand cmd = new SqlCommand(query, connection);
                            cmd.Parameters.AddWithValue("@Id", operationId);

                            connection.Open();
                            cmd.ExecuteNonQuery();
                        }

                        MessageBox.Show($"Операция удалена", "Успех",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadFinancialOperations();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка",
                                      MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите операцию для удаления", "Внимание",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadFinancialOperations();
        }

        private void BtnPrint_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView.SelectedRows[0];
                string operationDate = selectedRow.Cells["OperationDate"].Value.ToString();
                string operationType = selectedRow.Cells["OperationType"].Value.ToString();
                string amount = selectedRow.Cells["Amount"].Value.ToString();

                // Создаем HTML для печати
                string htmlContent = $@"
                <html>
                <head>
                    <style>
                        body {{ font-family: Arial, sans-serif; margin: 20px; }}
                        .header {{ text-align: center; font-size: 18px; font-weight: bold; margin-bottom: 20px; }}
                        .info {{ margin-bottom: 15px; }}
                        .label {{ font-weight: bold; }}
                        .footer {{ margin-top: 30px; text-align: right; }}
                        .amount {{ font-size: 16px; font-weight: bold; color: {(operationType == "Приход" ? "green" : "red")}; }}
                    </style>
                </head>
                <body>
                    <div class='header'>Финансовая операция</div>
                    <div class='info'><span class='label'>Дата операции:</span> {operationDate}</div>
                    <div class='info'><span class='label'>Тип операции:</span> {operationType}</div>
                    <div class='info'><span class='label'>Сумма:</span> <span class='amount'>{amount}</span></div>
                    <div class='info'><span class='label'>Способ оплаты:</span> {selectedRow.Cells["PaymentMethod"].Value}</div>
                    <div class='info'><span class='label'>Статус:</span> {selectedRow.Cells["Status"].Value}</div>
                    <div class='info'><span class='label'>Комментарий:</span> {selectedRow.Cells["Comment"].Value}</div>
                    <div class='footer'>Дата печати: {DateTime.Now:dd.MM.yyyy HH:mm}</div>
                </body>
                </html>";

                // Сохраняем HTML во временный файл
                string tempFile = Path.GetTempFileName() + ".html";
                File.WriteAllText(tempFile, htmlContent);

                // Открываем в браузере для печати
                Process.Start(new ProcessStartInfo
                {
                    FileName = tempFile,
                    UseShellExecute = true
                });

                MessageBox.Show("Операция подготовлена для печати", "Печать",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Выберите операцию для печати", "Внимание",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            if (dataGridView.Rows.Count > 0)
            {
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "CSV файлы (*.csv)|*.csv|Текстовые файлы (*.txt)|*.txt";
                saveDialog.Title = "Экспорт финансовых операций";
                saveDialog.FileName = $"ФинансовыеОперации_{DateTime.Now:yyyyMMdd_HHmmss}";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (StreamWriter sw = new StreamWriter(saveDialog.FileName, false, System.Text.Encoding.UTF8))
                        {
                            // Заголовки столбцов
                            string header = "";
                            foreach (DataGridViewColumn column in dataGridView.Columns)
                            {
                                if (column.Visible && column.Name != "OperationId")
                                {
                                    header += column.HeaderText + ";";
                                }
                            }
                            sw.WriteLine(header.TrimEnd(';'));

                            // Данные
                            foreach (DataGridViewRow row in dataGridView.Rows)
                            {
                                if (!row.IsNewRow)
                                {
                                    string line = "";
                                    foreach (DataGridViewCell cell in row.Cells)
                                    {
                                        if (dataGridView.Columns[cell.ColumnIndex].Visible &&
                                            dataGridView.Columns[cell.ColumnIndex].Name != "OperationId")
                                        {
                                            line += cell.Value?.ToString() + ";";
                                        }
                                    }
                                    sw.WriteLine(line.TrimEnd(';'));
                                }
                            }
                        }

                        MessageBox.Show($"Данные экспортированы в файл: {saveDialog.FileName}", "Экспорт завершен",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Открываем папку с экспортированным файлом
                        Process.Start("explorer.exe", $"/select, \"{saveDialog.FileName}\"");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при экспорте: {ex.Message}", "Ошибка",
                                      MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Нет данных для экспорта", "Внимание",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void FinanceForm_Load(object sender, EventArgs e)
        {
            // Дополнительная инициализация при необходимости
        }
    }
}