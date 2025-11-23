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
    public partial class TasksForm : Form
    {
        private DataGridView dataGridView;
        private Guna2Button btnAdd, btnEdit, btnDelete, btnRefresh, btnComplete, btnExport;
        private Guna2TextBox txtSearch;
        private Guna2ComboBox cmbFilterStatus, cmbFilterPriority;

        public TasksForm()
        {
            InitializeComponent();
            CreateInterface();
            LoadTasks();
        }

        private void CreateInterface()
        {
            this.Text = "Управление задачами";
            this.BackColor = Color.LightYellow;
            this.WindowState = FormWindowState.Maximized;

            // Панель управления - ТОЧНО КАК В ФИНАНСОВЫХ ОПЕРАЦИЯХ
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
            txtSearch.PlaceholderText = "Заголовок, описание...";
            txtSearch.FillColor = Color.LightYellow;
            txtSearch.BorderColor = Color.Goldenrod;
            txtSearch.BorderThickness = 1;
            txtSearch.TextChanged += TxtSearch_TextChanged;

            // Фильтр по статусу
            var lblFilterStatus = new Label { Text = "Статус:", Location = new Point(10, 55), AutoSize = true, ForeColor = Color.DarkSlateGray, Font = new Font("Arial", 9, FontStyle.Bold) };
            cmbFilterStatus = new Guna2ComboBox();
            cmbFilterStatus.Location = new Point(60, 52);
            cmbFilterStatus.Size = new Size(120, 25);
            cmbFilterStatus.FillColor = Color.LightYellow;
            cmbFilterStatus.BorderColor = Color.Goldenrod;
            cmbFilterStatus.BorderThickness = 1;
            cmbFilterStatus.Items.AddRange(new string[] { "Все статусы", "Новая", "В работе", "Выполнена", "Отложена", "Отменена" });
            cmbFilterStatus.SelectedIndex = 0;
            cmbFilterStatus.SelectedIndexChanged += CmbFilterStatus_SelectedIndexChanged;

            // Фильтр по приоритету
            var lblFilterPriority = new Label { Text = "Приоритет:", Location = new Point(190, 55), AutoSize = true, ForeColor = Color.DarkSlateGray, Font = new Font("Arial", 9, FontStyle.Bold) };
            cmbFilterPriority = new Guna2ComboBox();
            cmbFilterPriority.Location = new Point(260, 52);
            cmbFilterPriority.Size = new Size(120, 25);
            cmbFilterPriority.FillColor = Color.LightYellow;
            cmbFilterPriority.BorderColor = Color.Goldenrod;
            cmbFilterPriority.BorderThickness = 1;
            cmbFilterPriority.Items.AddRange(new string[] { "Все приоритеты", "Высокий", "Средний", "Низкий" });
            cmbFilterPriority.SelectedIndex = 0;
            cmbFilterPriority.SelectedIndexChanged += CmbFilterPriority_SelectedIndexChanged;

            // Кнопки - ТОЧНО КАК В ФИНАНСОВЫХ ОПЕРАЦИЯХ
            btnAdd = new Guna2Button();
            btnAdd.Text = "➕ Добавить";
            btnAdd.Location = new Point(380, 10);
            btnAdd.Size = new Size(100, 30);
            btnAdd.FillColor = Color.SteelBlue;
            btnAdd.ForeColor = Color.White;
            btnAdd.BorderColor = Color.SteelBlue;
            btnAdd.BorderThickness = 1;
            btnAdd.Font = new Font("Arial", 9);
            btnAdd.Click += BtnAdd_Click;

            btnEdit = new Guna2Button();
            btnEdit.Text = "✏️ Редакт.";
            btnEdit.Location = new Point(380, 45);
            btnEdit.Size = new Size(100, 30);
            btnEdit.FillColor = Color.DarkOrange;
            btnEdit.ForeColor = Color.White;
            btnEdit.BorderColor = Color.DarkOrange;
            btnEdit.BorderThickness = 1;
            btnEdit.Font = new Font("Arial", 9);
            btnEdit.Click += BtnEdit_Click;

            btnDelete = new Guna2Button();
            btnDelete.Text = "❌ Удалить";
            btnDelete.Location = new Point(490, 10);
            btnDelete.Size = new Size(100, 30);
            btnDelete.FillColor = Color.Crimson;
            btnDelete.ForeColor = Color.White;
            btnDelete.BorderColor = Color.Crimson;
            btnDelete.BorderThickness = 1;
            btnDelete.Font = new Font("Arial", 9);
            btnDelete.Click += BtnDelete_Click;

            btnComplete = new Guna2Button();
            btnComplete.Text = "✅ Выполнить";
            btnComplete.Location = new Point(490, 45);
            btnComplete.Size = new Size(100, 30);
            btnComplete.FillColor = Color.SeaGreen;
            btnComplete.ForeColor = Color.White;
            btnComplete.BorderColor = Color.SeaGreen;
            btnComplete.BorderThickness = 1;
            btnComplete.Font = new Font("Arial", 9);
            btnComplete.Click += BtnComplete_Click;

            btnRefresh = new Guna2Button();
            btnRefresh.Text = "🔄 Обновить";
            btnRefresh.Location = new Point(600, 10);
            btnRefresh.Size = new Size(100, 30);
            btnRefresh.FillColor = Color.SeaGreen;
            btnRefresh.ForeColor = Color.White;
            btnRefresh.BorderColor = Color.SeaGreen;
            btnRefresh.BorderThickness = 1;
            btnRefresh.Font = new Font("Arial", 9);
            btnRefresh.Click += BtnRefresh_Click;

            btnExport = new Guna2Button();
            btnExport.Text = "📤 Экспорт";
            btnExport.Location = new Point(600, 45);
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
                lblSearch, txtSearch, lblFilterStatus, cmbFilterStatus,
                lblFilterPriority, cmbFilterPriority, btnAdd, btnEdit,
                btnDelete, btnComplete, btnRefresh, btnExport
            });

            // Таблица данных - ТОЧНО КАК В ФИНАНСОВЫХ ОПЕРАЦИЯХ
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

            // Стилизация - ТОЧНО КАК В ФИНАНСОВЫХ ОПЕРАЦИЯХ
            dataGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkKhaki;
            dataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.DarkSlateGray;
            dataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 9, FontStyle.Bold);
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridView.ColumnHeadersHeight = 230;

            // Высота строк
            dataGridView.RowTemplate.Height = 30;

            // Колонки таблицы
            dataGridView.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn() {
                    Name = "TaskId",
                    DataPropertyName = "TaskId",
                    HeaderText = "ID",
                    Width = 50,
                    MinimumWidth = 40,
                    ReadOnly = true,
                    Visible = false
                },
                new DataGridViewTextBoxColumn() {
                    Name = "Title",
                    DataPropertyName = "Title",
                    HeaderText = "ЗАГОЛОВОК",
                    Width = 200,
                    MinimumWidth = 150
                },
                new DataGridViewTextBoxColumn() {
                    Name = "Description",
                    DataPropertyName = "Description",
                    HeaderText = "ОПИСАНИЕ",
                    MinimumWidth = 250,
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                },
                new DataGridViewTextBoxColumn() {
                    Name = "TaskType",
                    DataPropertyName = "TaskType",
                    HeaderText = "ТИП ЗАДАЧИ",
                    Width = 120,
                    MinimumWidth = 100
                },
                new DataGridViewTextBoxColumn() {
                    Name = "Priority",
                    DataPropertyName = "Priority",
                    HeaderText = "ПРИОРИТЕТ",
                    Width = 100,
                    MinimumWidth = 80
                },
                new DataGridViewTextBoxColumn() {
                    Name = "Status",
                    DataPropertyName = "Status",
                    HeaderText = "СТАТУС",
                    Width = 100,
                    MinimumWidth = 80
                },
                new DataGridViewTextBoxColumn() {
                    Name = "DueDate",
                    DataPropertyName = "DueDate",
                    HeaderText = "СРОК ВЫПОЛНЕНИЯ",
                    Width = 150,
                    MinimumWidth = 120
                },
                new DataGridViewTextBoxColumn() {
                    Name = "CompletionDate",
                    DataPropertyName = "CompletionDate",
                    HeaderText = "ДАТА ЗАВЕРШЕНИЯ",
                    Width = 150,
                    MinimumWidth = 120
                },
                new DataGridViewTextBoxColumn() {
                    Name = "CreatedDate",
                    DataPropertyName = "CreatedDate",
                    HeaderText = "ДАТА СОЗДАНИЯ",
                    Width = 150,
                    MinimumWidth = 120
                }
            });

            // Чередование цветов строк - ТОЧНО КАК В ФИНАНСОВЫХ ОПЕРАЦИЯХ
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

            // Подсветка просроченных задач
            dataGridView.CellFormatting += DataGridView_CellFormatting;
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

        private void DataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            DataGridView grid = (DataGridView)sender;
            DataGridViewRow row = grid.Rows[e.RowIndex];

            if (row.Cells["Status"].Value?.ToString() == "Выполнена")
            {
                row.DefaultCellStyle.BackColor = Color.LightGreen;
                row.DefaultCellStyle.ForeColor = Color.DarkGreen;
            }
            else if (row.Cells["DueDate"].Value != null && row.Cells["DueDate"].Value != DBNull.Value)
            {
                DateTime dueDate = Convert.ToDateTime(row.Cells["DueDate"].Value);
                if (dueDate < DateTime.Now && row.Cells["Status"].Value?.ToString() != "Выполнена")
                {
                    row.DefaultCellStyle.BackColor = Color.LightCoral;
                    row.DefaultCellStyle.ForeColor = Color.DarkRed;
                }
            }
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void CmbFilterStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void CmbFilterPriority_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (dataGridView.DataSource is DataTable dataTable)
            {
                string searchText = txtSearch.Text.Trim();
                string statusFilter = cmbFilterStatus.SelectedIndex > 0 ? cmbFilterStatus.SelectedItem.ToString() : "";
                string priorityFilter = cmbFilterPriority.SelectedIndex > 0 ? cmbFilterPriority.SelectedItem.ToString() : "";

                string filter = "";

                if (!string.IsNullOrEmpty(searchText))
                {
                    filter += $@"[Title] LIKE '%{searchText}%' OR 
                                [Description] LIKE '%{searchText}%' OR 
                                [TaskType] LIKE '%{searchText}%'";
                }

                if (!string.IsNullOrEmpty(statusFilter))
                {
                    if (!string.IsNullOrEmpty(filter))
                        filter += " AND ";
                    filter += $"[Status] = '{statusFilter}'";
                }

                if (!string.IsNullOrEmpty(priorityFilter))
                {
                    if (!string.IsNullOrEmpty(filter))
                        filter += " AND ";
                    filter += $"[Priority] = '{priorityFilter}'";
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

        private void LoadTasks()
        {
            try
            {
                using (var connection = DatabaseHelper.CreateConnection())
                {
                    string query = @"SELECT 
                [ИД_задачи] as TaskId,
                [Заголовок] as Title,
                [Описание] as Description,
                [ТипЗадачи] as TaskType,
                [Приоритет] as Priority,
                [Статус] as Status,
                FORMAT([СрокВыполнения], 'dd.MM.yyyy HH:mm') as DueDate,
                FORMAT([ДатаЗавершения], 'dd.MM.yyyy HH:mm') as CompletionDate,
                FORMAT([ДатаСоздания], 'dd.MM.yyyy HH:mm') as CreatedDate
            FROM [Задачи]
            ORDER BY 
                CASE [Приоритет]
                    WHEN 'Высокий' THEN 1
                    WHEN 'Средний' THEN 2
                    WHEN 'Низкий' THEN 3
                    ELSE 4
                END,
                [СрокВыполнения] ASC";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataGridView.DataSource = dataTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке задач: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            var addForm = new AddEditTaskForm();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                LoadTasks();
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView.SelectedRows[0];
                int taskId = Convert.ToInt32(selectedRow.Cells["TaskId"].Value);
                string title = selectedRow.Cells["Title"].Value.ToString();
                string description = selectedRow.Cells["Description"].Value?.ToString() ?? "";
                string taskType = selectedRow.Cells["TaskType"].Value.ToString();
                string priority = selectedRow.Cells["Priority"].Value.ToString();
                string status = selectedRow.Cells["Status"].Value.ToString();
                string dueDate = selectedRow.Cells["DueDate"].Value?.ToString() ?? "";
                string completionDate = selectedRow.Cells["CompletionDate"].Value?.ToString() ?? "";

                var editForm = new AddEditTaskForm(taskId, title, description, taskType, priority, status, dueDate, completionDate);

                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadTasks();
                }
            }
            else
            {
                MessageBox.Show("Выберите задачу для редактирования", "Внимание",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView.SelectedRows[0];
                string title = selectedRow.Cells["Title"].Value.ToString();
                string status = selectedRow.Cells["Status"].Value.ToString();

                DialogResult result = MessageBox.Show(
                    $"Вы уверены, что хотите удалить задачу:\n\"{title}\"\nСтатус: {status}?",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        int taskId = Convert.ToInt32(selectedRow.Cells["TaskId"].Value);

                        using (var connection = DatabaseHelper.CreateConnection())
                        {
                            string query = "DELETE FROM [Задачи] WHERE [ИД_задачи] = @Id";
                            SqlCommand cmd = new SqlCommand(query, connection);
                            cmd.Parameters.AddWithValue("@Id", taskId);

                            connection.Open();
                            cmd.ExecuteNonQuery();
                        }

                        MessageBox.Show($"Задача удалена", "Успех",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadTasks();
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
                MessageBox.Show("Выберите задачу для удаления", "Внимание",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnComplete_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView.SelectedRows[0];
                string currentStatus = selectedRow.Cells["Status"].Value.ToString();

                if (currentStatus == "Выполнена")
                {
                    MessageBox.Show("Задача уже выполнена", "Информация",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string title = selectedRow.Cells["Title"].Value.ToString();

                DialogResult result = MessageBox.Show(
                    $"Отметить задачу как выполненную?\n\"{title}\"",
                    "Подтверждение выполнения",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        int taskId = Convert.ToInt32(selectedRow.Cells["TaskId"].Value);

                        using (var connection = DatabaseHelper.CreateConnection())
                        {
                            string query = @"UPDATE [Задачи] 
                                          SET [Статус] = 'Выполнена', 
                                              [ДатаЗавершения] = GETDATE()
                                          WHERE [ИД_задачи] = @Id";
                            SqlCommand cmd = new SqlCommand(query, connection);
                            cmd.Parameters.AddWithValue("@Id", taskId);

                            connection.Open();
                            cmd.ExecuteNonQuery();
                        }

                        MessageBox.Show($"Задача отмечена как выполненная", "Успех",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadTasks();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при обновлении статуса: {ex.Message}", "Ошибка",
                                      MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите задачу для отметки о выполнении", "Внимание",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadTasks();
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            if (dataGridView.Rows.Count > 0)
            {
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "CSV файлы (*.csv)|*.csv|Текстовые файлы (*.txt)|*.txt";
                saveDialog.Title = "Экспорт задач";
                saveDialog.FileName = $"Задачи_{DateTime.Now:yyyyMMdd_HHmmss}";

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
                                if (column.Visible && column.Name != "TaskId")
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
                                            dataGridView.Columns[cell.ColumnIndex].Name != "TaskId")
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

        private void TasksForm_Load(object sender, EventArgs e)
        {
            // Дополнительная инициализация при необходимости
        }
    }
}