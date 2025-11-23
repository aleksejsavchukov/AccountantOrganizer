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
    public partial class DocumentsForm : Form
    {
        private DataGridView dataGridView;
        private Guna2Button btnAdd, btnEdit, btnDelete, btnRefresh, btnPrint, btnExport;
        private Guna2TextBox txtSearch;

        public DocumentsForm()
        {
            InitializeComponent();
            CreateInterface();
            LoadDocuments();
        }

        private void CreateInterface()
        {
            this.Text = "Документы";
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
            txtSearch.PlaceholderText = "Введите номер документа...";
            txtSearch.FillColor = Color.LightYellow;
            txtSearch.BorderColor = Color.Goldenrod;
            txtSearch.BorderThickness = 1;
            txtSearch.TextChanged += TxtSearch_TextChanged;

            // Кнопка Добавить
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

            // Кнопка Редактировать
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

            // Кнопка Удалить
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

            // Кнопка Обновить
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

            // Кнопка Печать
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

            // Кнопка Экспорт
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
                lblSearch, txtSearch, btnAdd, btnEdit, btnDelete, btnRefresh, btnPrint, btnExport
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

            // Настройки для правильного отображения
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.AllowUserToResizeColumns = true;
            dataGridView.AllowUserToResizeRows = false;
            dataGridView.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;

            // Стилизация
            dataGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkKhaki;
            dataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.DarkSlateGray;
            dataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 9, FontStyle.Bold);
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView.ColumnHeadersHeight = 265;

            // Высота строк
            dataGridView.RowTemplate.Height = 30;

            // Колонки таблицы для документов
            dataGridView.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn() {
                    Name = "DocumentId",
                    DataPropertyName = "DocumentId",
                    HeaderText = "ID",
                    Width = 60,
                    MinimumWidth = 50,
                    ReadOnly = true,
                    Visible = false
                },
                new DataGridViewTextBoxColumn() {
                    Name = "DocumentNumber",
                    DataPropertyName = "DocumentNumber",
                    HeaderText = "НОМЕР ДОКУМЕНТА",
                    MinimumWidth = 150
                },
                new DataGridViewTextBoxColumn() {
                    Name = "DocumentType",
                    DataPropertyName = "DocumentType",
                    HeaderText = "ТИП ДОКУМЕНТА",
                    Width = 120,
                    MinimumWidth = 100
                },
                new DataGridViewTextBoxColumn() {
                    Name = "DocumentDate",
                    DataPropertyName = "DocumentDate",
                    HeaderText = "ДАТА ДОКУМЕНТА",
                    Width = 120,
                    MinimumWidth = 100
                },
                new DataGridViewTextBoxColumn() {
                    Name = "ContractNumber",
                    DataPropertyName = "ContractNumber",
                    HeaderText = "НОМЕР ДОГОВОРА",
                    Width = 140,
                    MinimumWidth = 120
                },
                new DataGridViewTextBoxColumn() {
                    Name = "ContractorName",
                    DataPropertyName = "ContractorName",
                    HeaderText = "КОНТРАГЕНТ",
                    Width = 200,
                    MinimumWidth = 180
                },
                new DataGridViewTextBoxColumn() {
                    Name = "Amount",
                    DataPropertyName = "Amount",
                    HeaderText = "СУММА",
                    Width = 120,
                    MinimumWidth = 100
                },
                new DataGridViewTextBoxColumn() {
                    Name = "Currency",
                    DataPropertyName = "Currency",
                    HeaderText = "ВАЛЮТА",
                    Width = 80,
                    MinimumWidth = 80
                },
                new DataGridViewTextBoxColumn() {
                    Name = "Status",
                    DataPropertyName = "Status",
                    HeaderText = "СТАТУС",
                    Width = 120,
                    MinimumWidth = 100
                },
                new DataGridViewTextBoxColumn() {
                    Name = "DueDate",
                    DataPropertyName = "DueDate",
                    HeaderText = "СРОК ОПЛАТЫ",
                    Width = 120,
                    MinimumWidth = 100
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
            if (dataGridView.DataSource is DataTable dataTable)
            {
                string searchText = txtSearch.Text.Trim();

                if (string.IsNullOrEmpty(searchText))
                {
                    dataTable.DefaultView.RowFilter = "";
                }
                else
                {
                    string filter = $@"[DocumentNumber] LIKE '%{searchText}%' OR 
                                      [ContractorName] LIKE '%{searchText}%' OR 
                                      [ContractNumber] LIKE '%{searchText}%' OR
                                      [DocumentType] LIKE '%{searchText}%'";

                    try
                    {
                        dataTable.DefaultView.RowFilter = filter;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка поиска: {ex.Message}", "Ошибка",
                                      MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void LoadDocuments()
        {
            try
            {
                using (var connection = DatabaseHelper.CreateConnection())
                {
                    string query = @"SELECT 
                        doc.[ИД_документа] as DocumentId,
                        doc.[НомерДокумента] as DocumentNumber,
                        doc.[ТипДокумента] as DocumentType,
                        FORMAT(doc.[ДатаДокумента], 'dd.MM.yyyy') as DocumentDate,
                        doc.[Сумма] as Amount,
                        doc.[Валюта] as Currency,
                        doc.[Статус] as Status,
                        FORMAT(doc.[СрокОплаты], 'dd.MM.yyyy') as DueDate,
                        cont.[НомерДоговора] as ContractNumber,
                        c.[Наименование] as ContractorName
                    FROM [Документы] doc
                    LEFT JOIN [Договоры] cont ON doc.[ИД_договора] = cont.[ИД_договора]
                    LEFT JOIN [Контрагенты] c ON cont.[ИД_контрагента] = c.[ИД_контрагента]
                    ORDER BY doc.[ДатаДокумента] DESC";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataGridView.DataSource = dataTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке документов: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            var addForm = new AddEditDocumentForm();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                LoadDocuments();
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView.SelectedRows[0];
                int documentId = Convert.ToInt32(selectedRow.Cells["DocumentId"].Value);
                string documentNumber = selectedRow.Cells["DocumentNumber"].Value.ToString();
                string documentType = selectedRow.Cells["DocumentType"].Value.ToString();
                string documentDate = selectedRow.Cells["DocumentDate"].Value.ToString();
                string contractNumber = selectedRow.Cells["ContractNumber"].Value?.ToString() ?? "";
                string contractorName = selectedRow.Cells["ContractorName"].Value?.ToString() ?? "";
                string amount = selectedRow.Cells["Amount"].Value.ToString();
                string currency = selectedRow.Cells["Currency"].Value.ToString();
                string status = selectedRow.Cells["Status"].Value.ToString();
                string dueDate = selectedRow.Cells["DueDate"].Value?.ToString() ?? "";

                var editForm = new AddEditDocumentForm(documentId, documentNumber, documentType,
                    documentDate, contractNumber, contractorName, amount, currency, status, dueDate);

                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadDocuments();
                }
            }
            else
            {
                MessageBox.Show("Выберите документ для редактирования", "Внимание",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView.SelectedRows[0];
                string documentNumber = selectedRow.Cells["DocumentNumber"].Value.ToString();
                string documentType = selectedRow.Cells["DocumentType"].Value.ToString();

                DialogResult result = MessageBox.Show(
                    $"Вы уверены, что хотите удалить документ:\n{documentType} №{documentNumber}?",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        int documentId = Convert.ToInt32(selectedRow.Cells["DocumentId"].Value);

                        using (var connection = DatabaseHelper.CreateConnection())
                        {
                            string query = "DELETE FROM [Документы] WHERE [ИД_документа] = @Id";
                            SqlCommand cmd = new SqlCommand(query, connection);
                            cmd.Parameters.AddWithValue("@Id", documentId);

                            connection.Open();
                            cmd.ExecuteNonQuery();
                        }

                        MessageBox.Show($"Документ {documentNumber} удален", "Успех",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDocuments();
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
                MessageBox.Show("Выберите документ для удаления", "Внимание",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadDocuments();
        }

        private void BtnPrint_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView.SelectedRows[0];
                string documentNumber = selectedRow.Cells["DocumentNumber"].Value.ToString();
                string documentType = selectedRow.Cells["DocumentType"].Value.ToString();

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
                    </style>
                </head>
                <body>
                    <div class='header'>{documentType} №{documentNumber}</div>
                    <div class='info'><span class='label'>Дата документа:</span> {selectedRow.Cells["DocumentDate"].Value}</div>
                    <div class='info'><span class='label'>Контрагент:</span> {selectedRow.Cells["ContractorName"].Value}</div>
                    <div class='info'><span class='label'>Договор:</span> {selectedRow.Cells["ContractNumber"].Value}</div>
                    <div class='info'><span class='label'>Сумма:</span> {selectedRow.Cells["Amount"].Value} {selectedRow.Cells["Currency"].Value}</div>
                    <div class='info'><span class='label'>Статус:</span> {selectedRow.Cells["Status"].Value}</div>
                    <div class='info'><span class='label'>Срок оплаты:</span> {selectedRow.Cells["DueDate"].Value}</div>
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

                MessageBox.Show("Документ подготовлен для печати", "Печать",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Выберите документ для печати", "Внимание",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            if (dataGridView.Rows.Count > 0)
            {
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "CSV файлы (*.csv)|*.csv|Текстовые файлы (*.txt)|*.txt";
                saveDialog.Title = "Экспорт документов";
                saveDialog.FileName = $"Документы_{DateTime.Now:yyyyMMdd_HHmmss}";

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
                                if (column.Visible && column.Name != "DocumentId")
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
                                            dataGridView.Columns[cell.ColumnIndex].Name != "DocumentId")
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

        private void DocumentsForm_Load(object sender, EventArgs e)
        {
            // Дополнительная инициализация при необходимости
        }
    }
}