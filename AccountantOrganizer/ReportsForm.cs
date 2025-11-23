using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using Guna.UI2.WinForms;
using AccountantOrganizer.Data;
using System.IO;
using System.Diagnostics;
using System.Collections.Generic;

namespace AccountantOrganizer
{
    public partial class ReportsForm : Form
    {
        private DataGridView dataGridView;
        private Guna2Button btnGenerate, btnExport, btnPrint, btnRefresh;
        private Guna2ComboBox cmbReportType, cmbPeriod;
        private Guna2DateTimePicker dtpStartDate, dtpEndDate;
        private Label lblSummary;

        public ReportsForm()
        {
            InitializeComponent();
            CreateInterface();
        }

        private void CreateInterface()
        {
            this.Text = "Отчеты и аналитика";
            this.BackColor = Color.Lavender;
            this.WindowState = FormWindowState.Maximized;

            // Панель управления
            var panelControls = new Guna2Panel();
            panelControls.Dock = DockStyle.Top;
            panelControls.Height = 120;
            panelControls.FillColor = Color.MediumPurple;
            panelControls.BorderColor = Color.DarkOrchid;
            panelControls.BorderThickness = 1;
            this.Controls.Add(panelControls);

            // Выбор типа отчета
            var lblReportType = new Label { Text = "Тип отчета:", Location = new Point(10, 15), AutoSize = true, ForeColor = Color.White, Font = new Font("Arial", 9, FontStyle.Bold) };
            cmbReportType = new Guna2ComboBox();
            cmbReportType.Location = new Point(100, 12);
            cmbReportType.Size = new Size(200, 25);
            cmbReportType.FillColor = Color.White;
            cmbReportType.BorderColor = Color.DarkOrchid;
            cmbReportType.BorderThickness = 1;
            cmbReportType.Items.AddRange(new string[] {
                "Финансовые операции",
                "Оборотно-сальдовая ведомость",
                "Движение денежных средств",
                "Анализ по типам операций",
                "Отчет по задачам",
                "Статистика выполнения задач"
            });
            cmbReportType.SelectedIndex = 0;

            // Период
            var lblPeriod = new Label { Text = "Период:", Location = new Point(10, 55), AutoSize = true, ForeColor = Color.White, Font = new Font("Arial", 9, FontStyle.Bold) };
            cmbPeriod = new Guna2ComboBox();
            cmbPeriod.Location = new Point(100, 52);
            cmbPeriod.Size = new Size(120, 25);
            cmbPeriod.FillColor = Color.White;
            cmbPeriod.BorderColor = Color.DarkOrchid;
            cmbPeriod.BorderThickness = 1;
            cmbPeriod.Items.AddRange(new string[] { "За сегодня", "За неделю", "За месяц", "За квартал", "За год", "Произвольный" });
            cmbPeriod.SelectedIndex = 2;
            cmbPeriod.SelectedIndexChanged += CmbPeriod_SelectedIndexChanged;

            // Дата начала
            var lblStartDate = new Label { Text = "С:", Location = new Point(230, 55), AutoSize = true, ForeColor = Color.White, Font = new Font("Arial", 9, FontStyle.Bold) };
            dtpStartDate = new Guna2DateTimePicker();
            dtpStartDate.Location = new Point(250, 52);
            dtpStartDate.Size = new Size(120, 25);
            dtpStartDate.Value = DateTime.Now.AddMonths(-1);
            dtpStartDate.FillColor = Color.White;
            dtpStartDate.BorderColor = Color.DarkOrchid;

            // Дата окончания
            var lblEndDate = new Label { Text = "По:", Location = new Point(380, 55), AutoSize = true, ForeColor = Color.White, Font = new Font("Arial", 9, FontStyle.Bold) };
            dtpEndDate = new Guna2DateTimePicker();
            dtpEndDate.Location = new Point(410, 52);
            dtpEndDate.Size = new Size(120, 25);
            dtpEndDate.Value = DateTime.Now;
            dtpEndDate.FillColor = Color.White;
            dtpEndDate.BorderColor = Color.DarkOrchid;

            // Кнопки
            btnGenerate = new Guna2Button();
            btnGenerate.Text = "📊 Сгенерировать";
            btnGenerate.Location = new Point(550, 10);
            btnGenerate.Size = new Size(120, 30);
            btnGenerate.FillColor = Color.MediumSeaGreen;
            btnGenerate.ForeColor = Color.White;
            btnGenerate.BorderColor = Color.MediumSeaGreen;
            btnGenerate.BorderThickness = 1;
            btnGenerate.Font = new Font("Arial", 9);
            btnGenerate.Click += BtnGenerate_Click;

            btnExport = new Guna2Button();
            btnExport.Text = "📤 Экспорт";
            btnExport.Location = new Point(550, 45);
            btnExport.Size = new Size(120, 30);
            btnExport.FillColor = Color.SteelBlue;
            btnExport.ForeColor = Color.White;
            btnExport.BorderColor = Color.SteelBlue;
            btnExport.BorderThickness = 1;
            btnExport.Font = new Font("Arial", 9);
            btnExport.Click += BtnExport_Click;

            btnPrint = new Guna2Button();
            btnPrint.Text = "🖨️ Печать";
            btnPrint.Location = new Point(680, 10);
            btnPrint.Size = new Size(120, 30);
            btnPrint.FillColor = Color.DarkOrange;
            btnPrint.ForeColor = Color.White;
            btnPrint.BorderColor = Color.DarkOrange;
            btnPrint.BorderThickness = 1;
            btnPrint.Font = new Font("Arial", 9);
            btnPrint.Click += BtnPrint_Click;

            btnRefresh = new Guna2Button();
            btnRefresh.Text = "🔄 Обновить";
            btnRefresh.Location = new Point(680, 45);
            btnRefresh.Size = new Size(120, 30);
            btnRefresh.FillColor = Color.Purple;
            btnRefresh.ForeColor = Color.White;
            btnRefresh.BorderColor = Color.Purple;
            btnRefresh.BorderThickness = 1;
            btnRefresh.Font = new Font("Arial", 9);
            btnRefresh.Click += BtnRefresh_Click;

            // Добавляем элементы на панель
            panelControls.Controls.AddRange(new Control[]
            {
                lblReportType, cmbReportType, lblPeriod, cmbPeriod,
                lblStartDate, dtpStartDate, lblEndDate, dtpEndDate,
                btnGenerate, btnExport, btnPrint, btnRefresh
            });

            // Панель сводки
            var summaryPanel = new Guna2Panel();
            summaryPanel.Dock = DockStyle.Top;
            summaryPanel.Height = 60;
            summaryPanel.FillColor = Color.White;
            summaryPanel.BorderColor = Color.Lavender;
            summaryPanel.BorderThickness = 1;
            this.Controls.Add(summaryPanel);

            lblSummary = new Label();
            lblSummary.Dock = DockStyle.Fill;
            lblSummary.TextAlign = ContentAlignment.MiddleCenter;
            lblSummary.Font = new Font("Arial", 10, FontStyle.Bold);
            lblSummary.ForeColor = Color.DarkSlateGray;
            lblSummary.Text = "Выберите тип отчета и нажмите 'Сгенерировать'";
            summaryPanel.Controls.Add(lblSummary);

            // Таблица данных
            dataGridView = new DataGridView();
            dataGridView.Dock = DockStyle.Fill;
            dataGridView.AutoGenerateColumns = false;
            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView.MultiSelect = false;
            dataGridView.ReadOnly = true;
            dataGridView.BackgroundColor = Color.White;
            dataGridView.BorderStyle = BorderStyle.None;
            dataGridView.EnableHeadersVisualStyles = false;

            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.AllowUserToResizeColumns = true;
            dataGridView.AllowUserToResizeRows = false;
            dataGridView.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;

            // Стилизация
            dataGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.MediumPurple;
            dataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 9, FontStyle.Bold);
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridView.ColumnHeadersHeight = 200;

            // Высота строк
            dataGridView.RowTemplate.Height = 35;

            // Чередование цветов строк
            dataGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;

            // Стиль для обычных строк
            dataGridView.DefaultCellStyle.Font = new Font("Arial", 9);
            dataGridView.DefaultCellStyle.ForeColor = Color.DarkSlateGray;
            dataGridView.DefaultCellStyle.SelectionBackColor = Color.MediumPurple;
            dataGridView.DefaultCellStyle.SelectionForeColor = Color.White;
            dataGridView.DefaultCellStyle.Padding = new Padding(3);
            dataGridView.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            this.Controls.Add(dataGridView);

            // Включаем нумерацию строк
            dataGridView.RowHeadersVisible = true;
            dataGridView.RowHeadersWidth = 50;
            dataGridView.RowPostPaint += DataGridView_RowPostPaint;
        }

        private void CmbPeriod_SelectedIndexChanged(object sender, EventArgs e)
        {
            DateTime now = DateTime.Now;
            switch (cmbPeriod.SelectedIndex)
            {
                case 0: // За сегодня
                    dtpStartDate.Value = now.Date;
                    dtpEndDate.Value = now;
                    break;
                case 1: // За неделю
                    dtpStartDate.Value = now.AddDays(-7);
                    dtpEndDate.Value = now;
                    break;
                case 2: // За месяц
                    dtpStartDate.Value = now.AddMonths(-1);
                    dtpEndDate.Value = now;
                    break;
                case 3: // За квартал
                    dtpStartDate.Value = now.AddMonths(-3);
                    dtpEndDate.Value = now;
                    break;
                case 4: // За год
                    dtpStartDate.Value = now.AddYears(-1);
                    dtpEndDate.Value = now;
                    break;
                    // case 5: // Произвольный - оставляем как есть
            }
        }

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

        private void BtnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                string reportType = cmbReportType.SelectedItem.ToString();
                DateTime startDate = dtpStartDate.Value.Date;
                DateTime endDate = dtpEndDate.Value.Date.AddDays(1).AddSeconds(-1);

                DataTable reportData = null;
                string summaryText = "";

                switch (reportType)
                {
                    case "Финансовые операции":
                        reportData = GenerateFinancialOperationsReport(startDate, endDate);
                        summaryText = $"Отчет по финансовым операциям за период с {startDate:dd.MM.yyyy} по {endDate:dd.MM.yyyy}";
                        break;
                    case "Оборотно-сальдовая ведомость":
                        reportData = GenerateBalanceReport(startDate, endDate);
                        summaryText = $"Оборотно-сальдовая ведомость за период с {startDate:dd.MM.yyyy} по {endDate:dd.MM.yyyy}";
                        break;
                    case "Движение денежных средств":
                        reportData = GenerateCashFlowReport(startDate, endDate);
                        summaryText = $"Отчет о движении денежных средств за период с {startDate:dd.MM.yyyy} по {endDate:dd.MM.yyyy}";
                        break;
                    case "Анализ по типам операций":
                        reportData = GenerateOperationTypeAnalysis(startDate, endDate);
                        summaryText = $"Анализ по типам операций за период с {startDate:dd.MM.yyyy} по {endDate:dd.MM.yyyy}";
                        break;
                    case "Отчет по задачам":
                        reportData = GenerateTasksReport(startDate, endDate);
                        summaryText = $"Отчет по задачам за период с {startDate:dd.MM.yyyy} по {endDate:dd.MM.yyyy}";
                        break;
                    case "Статистика выполнения задач":
                        reportData = GenerateTasksStatistics(startDate, endDate);
                        summaryText = $"Статистика выполнения задач за период с {startDate:dd.MM.yyyy} по {endDate:dd.MM.yyyy}";
                        break;
                }

                if (reportData != null)
                {
                    dataGridView.DataSource = reportData;
                    lblSummary.Text = summaryText + $" | Всего записей: {reportData.Rows.Count}";

                    // Автоматическая настройка столбцов
                    foreach (DataGridViewColumn column in dataGridView.Columns)
                    {
                        if (column.ValueType == typeof(decimal) || column.ValueType == typeof(double))
                        {
                            column.DefaultCellStyle.Format = "N2";
                            column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при генерации отчета: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private DataTable GenerateFinancialOperationsReport(DateTime startDate, DateTime endDate)
        {
            using (var connection = DatabaseHelper.CreateConnection())
            {
                string query = @"
                    SELECT 
                        FORMAT([ДатаОперации], 'dd.MM.yyyy') as [Дата],
                        [ТипОперации] as [Тип операции],
                        [Сумма] as [Сумма],
                        [СпособОплаты] as [Способ оплаты],
                        [Статус] as [Статус],
                        [Комментарий] as [Комментарий]
                    FROM [ФинансовыеОперации] 
                    WHERE [ДатаОперации] BETWEEN @StartDate AND @EndDate
                    ORDER BY [ДатаОперации] DESC";

                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                adapter.SelectCommand.Parameters.AddWithValue("@StartDate", startDate);
                adapter.SelectCommand.Parameters.AddWithValue("@EndDate", endDate);

                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                return dataTable;
            }
        }

        private DataTable GenerateBalanceReport(DateTime startDate, DateTime endDate)
        {
            using (var connection = DatabaseHelper.CreateConnection())
            {
                string query = @"
                    SELECT 
                        [ТипОперации] as [Тип операции],
                        COUNT(*) as [Количество операций],
                        SUM([Сумма]) as [Общая сумма],
                        AVG([Сумма]) as [Средняя сумма]
                    FROM [ФинансовыеОперации] 
                    WHERE [ДатаОперации] BETWEEN @StartDate AND @EndDate
                    GROUP BY [ТипОперации]
                    ORDER BY SUM([Сумма]) DESC";

                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                adapter.SelectCommand.Parameters.AddWithValue("@StartDate", startDate);
                adapter.SelectCommand.Parameters.AddWithValue("@EndDate", endDate);

                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                return dataTable;
            }
        }

        private DataTable GenerateCashFlowReport(DateTime startDate, DateTime endDate)
        {
            using (var connection = DatabaseHelper.CreateConnection())
            {
                string query = @"
                    SELECT 
                        FORMAT([ДатаОперации], 'yyyy-MM') as [Период],
                        [ТипОперации] as [Тип операции],
                        [СпособОплаты] as [Способ оплаты],
                        COUNT(*) as [Количество],
                        SUM([Сумма]) as [Сумма]
                    FROM [ФинансовыеОперации] 
                    WHERE [ДатаОперации] BETWEEN @StartDate AND @EndDate
                    GROUP BY FORMAT([ДатаОперации], 'yyyy-MM'), [ТипОперации], [СпособОплаты]
                    ORDER BY [Период] DESC, SUM([Сумма]) DESC";

                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                adapter.SelectCommand.Parameters.AddWithValue("@StartDate", startDate);
                adapter.SelectCommand.Parameters.AddWithValue("@EndDate", endDate);

                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                return dataTable;
            }
        }

        private DataTable GenerateOperationTypeAnalysis(DateTime startDate, DateTime endDate)
        {
            using (var connection = DatabaseHelper.CreateConnection())
            {
                string query = @"
                    SELECT 
                        [ТипОперации] as [Тип операции],
                        [СпособОплаты] as [Способ оплаты],
                        [Статус] as [Статус],
                        COUNT(*) as [Количество],
                        SUM([Сумма]) as [Общая сумма],
                        MIN([Сумма]) as [Минимальная сумма],
                        MAX([Сумма]) as [Максимальная сумма]
                    FROM [ФинансовыеОперации] 
                    WHERE [ДатаОперации] BETWEEN @StartDate AND @EndDate
                    GROUP BY [ТипОперации], [СпособОплаты], [Статус]
                    ORDER BY [ТипОперации], SUM([Сумма]) DESC";

                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                adapter.SelectCommand.Parameters.AddWithValue("@StartDate", startDate);
                adapter.SelectCommand.Parameters.AddWithValue("@EndDate", endDate);

                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                return dataTable;
            }
        }

        private DataTable GenerateTasksReport(DateTime startDate, DateTime endDate)
        {
            using (var connection = DatabaseHelper.CreateConnection())
            {
                string query = @"
                    SELECT 
                        [Заголовок] as [Заголовок],
                        [ТипЗадачи] as [Тип задачи],
                        [Приоритет] as [Приоритет],
                        [Статус] as [Статус],
                        FORMAT([СрокВыполнения], 'dd.MM.yyyy HH:mm') as [Срок выполнения],
                        FORMAT([ДатаЗавершения], 'dd.MM.yyyy HH:mm') as [Дата завершения],
                        FORMAT([ДатаСоздания], 'dd.MM.yyyy HH:mm') as [Дата создания]
                    FROM [Задачи] 
                    WHERE [ДатаСоздания] BETWEEN @StartDate AND @EndDate
                    ORDER BY [СрокВыполнения] ASC";

                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                adapter.SelectCommand.Parameters.AddWithValue("@StartDate", startDate);
                adapter.SelectCommand.Parameters.AddWithValue("@EndDate", endDate);

                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                return dataTable;
            }
        }

        private DataTable GenerateTasksStatistics(DateTime startDate, DateTime endDate)
        {
            using (var connection = DatabaseHelper.CreateConnection())
            {
                string query = @"
                    SELECT 
                        [ТипЗадачи] as [Тип задачи],
                        [Приоритет] as [Приоритет],
                        [Статус] as [Статус],
                        COUNT(*) as [Количество задач],
                        SUM(CASE WHEN [Статус] = 'Выполнена' THEN 1 ELSE 0 END) as [Выполнено],
                        SUM(CASE WHEN [Статус] = 'В работе' THEN 1 ELSE 0 END) as [В работе],
                        SUM(CASE WHEN [Статус] = 'Просрочено' THEN 1 ELSE 0 END) as [Просрочено]
                    FROM [Задачи] 
                    WHERE [ДатаСоздания] BETWEEN @StartDate AND @EndDate
                    GROUP BY [ТипЗадачи], [Приоритет], [Статус]
                    ORDER BY [ТипЗадачи], [Приоритет]";

                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                adapter.SelectCommand.Parameters.AddWithValue("@StartDate", startDate);
                adapter.SelectCommand.Parameters.AddWithValue("@EndDate", endDate);

                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                return dataTable;
            }
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            if (dataGridView.Rows.Count > 0)
            {
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "CSV файлы (*.csv)|*.csv|Excel файлы (*.xlsx)|*.xlsx|PDF файлы (*.pdf)|*.pdf";
                saveDialog.Title = "Экспорт отчета";
                saveDialog.FileName = $"Отчет_{cmbReportType.SelectedItem}_{DateTime.Now:yyyyMMdd_HHmmss}";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string extension = Path.GetExtension(saveDialog.FileName).ToLower();

                        if (extension == ".csv")
                        {
                            ExportToCsv(saveDialog.FileName);
                        }
                        else
                        {
                            // Для Excel и PDF можно использовать сторонние библиотеки
                            // Покажем сообщение о возможности экспорта в CSV
                            MessageBox.Show("Для экспорта в Excel или PDF требуется установка дополнительных библиотек.\nПока доступен только экспорт в CSV.",
                                          "Информация",
                                          MessageBoxButtons.OK,
                                          MessageBoxIcon.Information);
                            return;
                        }

                        MessageBox.Show($"Отчет экспортирован в файл: {saveDialog.FileName}", "Экспорт завершен",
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

        private void ExportToCsv(string fileName)
        {
            using (StreamWriter sw = new StreamWriter(fileName, false, System.Text.Encoding.UTF8))
            {
                // Заголовок отчета
                sw.WriteLine($"Отчет: {cmbReportType.SelectedItem}");
                sw.WriteLine($"Период: с {dtpStartDate.Value:dd.MM.yyyy} по {dtpEndDate.Value:dd.MM.yyyy}");
                sw.WriteLine($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}");
                sw.WriteLine();

                // Заголовки столбцов
                string header = "";
                foreach (DataGridViewColumn column in dataGridView.Columns)
                {
                    header += column.HeaderText + ";";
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
                            string value = cell.Value?.ToString() ?? "";
                            // Экранируем точку с запятой и кавычки
                            if (value.Contains(";") || value.Contains("\"") || value.Contains(","))
                            {
                                value = "\"" + value.Replace("\"", "\"\"") + "\"";
                            }
                            line += value + ";";
                        }
                        sw.WriteLine(line.TrimEnd(';'));
                    }
                }
            }
        }

        private void BtnPrint_Click(object sender, EventArgs e)
        {
            if (dataGridView.Rows.Count > 0)
            {
                try
                {
                    // Создаем HTML для печати
                    string htmlContent = $@"
                    <html>
                    <head>
                        <style>
                            body {{ font-family: Arial, sans-serif; margin: 20px; }}
                            .header {{ text-align: center; font-size: 18px; font-weight: bold; margin-bottom: 20px; }}
                            .info {{ margin-bottom: 15px; font-size: 14px; }}
                            .table {{ width: 100%; border-collapse: collapse; margin-top: 20px; }}
                            .table th {{ background-color: #9370DB; color: white; padding: 10px; text-align: left; }}
                            .table td {{ padding: 8px; border: 1px solid #ddd; }}
                            .table tr:nth-child(even) {{ background-color: #f2f2f2; }}
                            .footer {{ margin-top: 30px; text-align: right; font-size: 12px; }}
                        </style>
                    </head>
                    <body>
                        <div class='header'>{cmbReportType.SelectedItem}</div>
                        <div class='info'>Период: с {dtpStartDate.Value:dd.MM.yyyy} по {dtpEndDate.Value:dd.MM.yyyy}</div>
                        <div class='info'>Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}</div>
                        
                        <table class='table'>
                            <thead>
                                <tr>";

                    // Заголовки таблицы
                    foreach (DataGridViewColumn column in dataGridView.Columns)
                    {
                        htmlContent += $"<th>{column.HeaderText}</th>";
                    }

                    htmlContent += @"</tr>
                            </thead>
                            <tbody>";

                    // Данные таблицы
                    foreach (DataGridViewRow row in dataGridView.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            htmlContent += "<tr>";
                            foreach (DataGridViewCell cell in row.Cells)
                            {
                                htmlContent += $"<td>{cell.Value?.ToString() ?? ""}</td>";
                            }
                            htmlContent += "</tr>";
                        }
                    }

                    htmlContent += $@"
                            </tbody>
                        </table>
                        <div class='footer'>Всего записей: {dataGridView.Rows.Count}</div>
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

                    MessageBox.Show("Отчет подготовлен для печати", "Печать",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при подготовке к печати: {ex.Message}", "Ошибка",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Нет данных для печати", "Внимание",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            BtnGenerate_Click(sender, e);
        }

        private void ReportsForm_Load(object sender, EventArgs e)
        {
            // Автоматически генерируем отчет при загрузке формы
            BtnGenerate_Click(sender, e);
        }
    }
}