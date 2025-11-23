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
    public partial class AdminForm : Form
    {
        private DataGridView dataGridViewSettings;
        private Guna2Button btnAddSetting, btnEditSetting, btnDeleteSetting, btnRefresh, btnExport, btnBackup;
        private Guna2TextBox txtSearch;
        private Guna2ComboBox cmbCategory;

        public AdminForm()
        {
            InitializeComponent();
            CreateInterface();
            LoadSettings();
        }

        private void CreateInterface()
        {
            this.Text = "Администрирование системы";
            this.BackColor = Color.LightGray;
            this.WindowState = FormWindowState.Maximized;

            // Панель управления
            var panelControls = new Guna2Panel();
            panelControls.Dock = DockStyle.Top;
            panelControls.Height = 90;
            panelControls.FillColor = Color.Crimson;
            panelControls.BorderColor = Color.DarkRed;
            panelControls.BorderThickness = 1;
            this.Controls.Add(panelControls);

            // Поле поиска
            var lblSearch = new Label { Text = "Поиск:", Location = new Point(10, 15), AutoSize = true, ForeColor = Color.White, Font = new Font("Arial", 9, FontStyle.Bold) };
            txtSearch = new Guna2TextBox();
            txtSearch.Location = new Point(60, 12);
            txtSearch.Size = new Size(150, 25);
            txtSearch.PlaceholderText = "Ключ, значение, описание...";
            txtSearch.FillColor = Color.White;
            txtSearch.BorderColor = Color.DarkRed;
            txtSearch.BorderThickness = 1;
            txtSearch.TextChanged += TxtSearch_TextChanged;

            // Фильтр по категориям
            var lblCategory = new Label { Text = "Категория:", Location = new Point(10, 55), AutoSize = true, ForeColor = Color.White, Font = new Font("Arial", 9, FontStyle.Bold) };
            cmbCategory = new Guna2ComboBox();
            cmbCategory.Location = new Point(80, 52);
            cmbCategory.Size = new Size(150, 25);
            cmbCategory.FillColor = Color.White;
            cmbCategory.BorderColor = Color.DarkRed;
            cmbCategory.BorderThickness = 1;
            cmbCategory.Items.AddRange(new string[] { "Все категории", "Системные", "Финансы", "Задачи", "Отчеты", "Безопасность" });
            cmbCategory.SelectedIndex = 0;
            cmbCategory.SelectedIndexChanged += CmbCategory_SelectedIndexChanged;

            // Кнопки
            btnAddSetting = new Guna2Button();
            btnAddSetting.Text = "➕ Добавить";
            btnAddSetting.Location = new Point(250, 10);
            btnAddSetting.Size = new Size(100, 30);
            btnAddSetting.FillColor = Color.SeaGreen;
            btnAddSetting.ForeColor = Color.White;
            btnAddSetting.BorderColor = Color.SeaGreen;
            btnAddSetting.BorderThickness = 1;
            btnAddSetting.Font = new Font("Arial", 9);
            btnAddSetting.Click += BtnAddSetting_Click;

            btnEditSetting = new Guna2Button();
            btnEditSetting.Text = "✏️ Редакт.";
            btnEditSetting.Location = new Point(250, 45);
            btnEditSetting.Size = new Size(100, 30);
            btnEditSetting.FillColor = Color.DarkOrange;
            btnEditSetting.ForeColor = Color.White;
            btnEditSetting.BorderColor = Color.DarkOrange;
            btnEditSetting.BorderThickness = 1;
            btnEditSetting.Font = new Font("Arial", 9);
            btnEditSetting.Click += BtnEditSetting_Click;

            btnDeleteSetting = new Guna2Button();
            btnDeleteSetting.Text = "❌ Удалить";
            btnDeleteSetting.Location = new Point(360, 10);
            btnDeleteSetting.Size = new Size(100, 30);
            btnDeleteSetting.FillColor = Color.Crimson;
            btnDeleteSetting.ForeColor = Color.White;
            btnDeleteSetting.BorderColor = Color.Crimson;
            btnDeleteSetting.BorderThickness = 1;
            btnDeleteSetting.Font = new Font("Arial", 9);
            btnDeleteSetting.Click += BtnDeleteSetting_Click;

            btnRefresh = new Guna2Button();
            btnRefresh.Text = "🔄 Обновить";
            btnRefresh.Location = new Point(360, 45);
            btnRefresh.Size = new Size(100, 30);
            btnRefresh.FillColor = Color.SteelBlue;
            btnRefresh.ForeColor = Color.White;
            btnRefresh.BorderColor = Color.SteelBlue;
            btnRefresh.BorderThickness = 1;
            btnRefresh.Font = new Font("Arial", 9);
            btnRefresh.Click += BtnRefresh_Click;

            btnExport = new Guna2Button();
            btnExport.Text = "📤 Экспорт";
            btnExport.Location = new Point(470, 10);
            btnExport.Size = new Size(100, 30);
            btnExport.FillColor = Color.Purple;
            btnExport.ForeColor = Color.White;
            btnExport.BorderColor = Color.Purple;
            btnExport.BorderThickness = 1;
            btnExport.Font = new Font("Arial", 9);
            btnExport.Click += BtnExport_Click;

            btnBackup = new Guna2Button();
            btnBackup.Text = "💾 Резервная копия";
            btnBackup.Location = new Point(470, 45);
            btnBackup.Size = new Size(120, 30);
            btnBackup.FillColor = Color.Teal;
            btnBackup.ForeColor = Color.White;
            btnBackup.BorderColor = Color.Teal;
            btnBackup.BorderThickness = 1;
            btnBackup.Font = new Font("Arial", 9);
            btnBackup.Click += BtnBackup_Click;

            // Добавляем элементы на панель
            panelControls.Controls.AddRange(new Control[]
            {
                lblSearch, txtSearch, lblCategory, cmbCategory,
                btnAddSetting, btnEditSetting, btnDeleteSetting,
                btnRefresh, btnExport, btnBackup
            });

            // Панель статистики
            var statsPanel = new Guna2Panel();
            statsPanel.Dock = DockStyle.Top;
            statsPanel.Height = 40;
            statsPanel.FillColor = Color.WhiteSmoke;
            statsPanel.BorderColor = Color.LightGray;
            statsPanel.BorderThickness = 1;
            this.Controls.Add(statsPanel);

            var lblStats = new Label();
            lblStats.Dock = DockStyle.Fill;
            lblStats.TextAlign = ContentAlignment.MiddleCenter;
            lblStats.Font = new Font("Arial", 10, FontStyle.Bold);
            lblStats.ForeColor = Color.DarkSlateGray;
            lblStats.Text = "Управление настройками системы";
            statsPanel.Controls.Add(lblStats);

            // Таблица настроек
            dataGridViewSettings = new DataGridView();
            dataGridViewSettings.Dock = DockStyle.Fill;
            dataGridViewSettings.AutoGenerateColumns = false;
            dataGridViewSettings.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewSettings.MultiSelect = false;
            dataGridViewSettings.ReadOnly = true;
            dataGridViewSettings.BackgroundColor = Color.White;
            dataGridViewSettings.BorderStyle = BorderStyle.None;
            dataGridViewSettings.EnableHeadersVisualStyles = false;

            dataGridViewSettings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewSettings.AllowUserToResizeColumns = true;
            dataGridViewSettings.AllowUserToResizeRows = false;
            dataGridViewSettings.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;

            // Стилизация
            dataGridViewSettings.ColumnHeadersDefaultCellStyle.BackColor = Color.Crimson;
            dataGridViewSettings.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridViewSettings.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 9, FontStyle.Bold);
            dataGridViewSettings.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewSettings.ColumnHeadersHeight = 35;

            // Высота строк
            dataGridViewSettings.RowTemplate.Height = 30;

            // Колонки таблицы
            dataGridViewSettings.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn() {
                    Name = "SettingId",
                    DataPropertyName = "SettingId",
                    HeaderText = "ID",
                    Width = 50,
                    MinimumWidth = 40,
                    ReadOnly = true
                },
                new DataGridViewTextBoxColumn() {
                    Name = "Key",
                    DataPropertyName = "Key",
                    HeaderText = "КЛЮЧ",
                    Width = 150,
                    MinimumWidth = 100
                },
                new DataGridViewTextBoxColumn() {
                    Name = "Value",
                    DataPropertyName = "Value",
                    HeaderText = "ЗНАЧЕНИЕ",
                    Width = 200,
                    MinimumWidth = 150
                },
                new DataGridViewTextBoxColumn() {
                    Name = "Description",
                    DataPropertyName = "Description",
                    HeaderText = "ОПИСАНИЕ",
                    MinimumWidth = 200,
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                },
                new DataGridViewTextBoxColumn() {
                    Name = "ModifiedDate",
                    DataPropertyName = "ModifiedDate",
                    HeaderText = "ДАТА ИЗМЕНЕНИЯ",
                    Width = 150,
                    MinimumWidth = 120
                }
            });

            // Чередование цветов строк
            dataGridViewSettings.AlternatingRowsDefaultCellStyle.BackColor = Color.LavenderBlush;

            // Стиль для обычных строк
            dataGridViewSettings.DefaultCellStyle.Font = new Font("Arial", 9);
            dataGridViewSettings.DefaultCellStyle.ForeColor = Color.DarkSlateGray;
            dataGridViewSettings.DefaultCellStyle.SelectionBackColor = Color.Crimson;
            dataGridViewSettings.DefaultCellStyle.SelectionForeColor = Color.White;
            dataGridViewSettings.DefaultCellStyle.Padding = new Padding(3);
            dataGridViewSettings.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            this.Controls.Add(dataGridViewSettings);

            // Включаем нумерацию строк
            dataGridViewSettings.RowHeadersVisible = true;
            dataGridViewSettings.RowHeadersWidth = 50;
            dataGridViewSettings.RowPostPaint += DataGridViewSettings_RowPostPaint;

            // Двойной клик для редактирования
            dataGridViewSettings.CellDoubleClick += DataGridViewSettings_CellDoubleClick;
        }

        private void DataGridViewSettings_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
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

        private void DataGridViewSettings_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                BtnEditSetting_Click(sender, e);
            }
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void CmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (dataGridViewSettings.DataSource is DataTable dataTable)
            {
                string searchText = txtSearch.Text.Trim();
                string categoryFilter = cmbCategory.SelectedIndex > 0 ? cmbCategory.SelectedItem.ToString() : "";

                string filter = "";

                if (!string.IsNullOrEmpty(searchText))
                {
                    filter += $@"[Key] LIKE '%{searchText}%' OR 
                                [Value] LIKE '%{searchText}%' OR 
                                [Description] LIKE '%{searchText}%'";
                }

                if (!string.IsNullOrEmpty(categoryFilter))
                {
                    if (!string.IsNullOrEmpty(filter))
                        filter += " AND ";
                    filter += $"[Description] LIKE '%{categoryFilter}%'";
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

        private void LoadSettings()
        {
            try
            {
                using (var connection = DatabaseHelper.CreateConnection())
                {
                    string query = @"SELECT 
                        [ИД_настройки] as SettingId,
                        [Ключ] as [Key],
                        [Значение] as [Value],
                        [Описание] as [Description],
                        FORMAT([ДатаИзменения], 'dd.MM.yyyy HH:mm') as ModifiedDate
                    FROM [Настройки]
                    ORDER BY [Ключ]";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataGridViewSettings.DataSource = dataTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке настроек: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAddSetting_Click(object sender, EventArgs e)
        {
            var addForm = new AddEditSettingForm();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                LoadSettings();
            }
        }

        private void BtnEditSetting_Click(object sender, EventArgs e)
        {
            if (dataGridViewSettings.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridViewSettings.SelectedRows[0];
                int settingId = Convert.ToInt32(selectedRow.Cells["SettingId"].Value);
                string key = selectedRow.Cells["Key"].Value.ToString();
                string value = selectedRow.Cells["Value"].Value?.ToString() ?? "";
                string description = selectedRow.Cells["Description"].Value?.ToString() ?? "";

                var editForm = new AddEditSettingForm(settingId, key, value, description);

                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadSettings();
                }
            }
            else
            {
                MessageBox.Show("Выберите настройку для редактирования", "Внимание",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnDeleteSetting_Click(object sender, EventArgs e)
        {
            if (dataGridViewSettings.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridViewSettings.SelectedRows[0];
                string key = selectedRow.Cells["Key"].Value.ToString();
                string description = selectedRow.Cells["Description"].Value?.ToString() ?? "";

                DialogResult result = MessageBox.Show(
                    $"Вы уверены, что хотите удалить настройку:\nКлюч: {key}\nОписание: {description}?",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        int settingId = Convert.ToInt32(selectedRow.Cells["SettingId"].Value);

                        using (var connection = DatabaseHelper.CreateConnection())
                        {
                            string query = "DELETE FROM [Настройки] WHERE [ИД_настройки] = @Id";
                            SqlCommand cmd = new SqlCommand(query, connection);
                            cmd.Parameters.AddWithValue("@Id", settingId);

                            connection.Open();
                            cmd.ExecuteNonQuery();
                        }

                        MessageBox.Show($"Настройка удалена", "Успех",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadSettings();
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
                MessageBox.Show("Выберите настройку для удаления", "Внимание",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadSettings();
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            if (dataGridViewSettings.Rows.Count > 0)
            {
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "CSV файлы (*.csv)|*.csv|Текстовые файлы (*.txt)|*.txt";
                saveDialog.Title = "Экспорт настроек";
                saveDialog.FileName = $"Настройки_системы_{DateTime.Now:yyyyMMdd_HHmmss}";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (StreamWriter sw = new StreamWriter(saveDialog.FileName, false, System.Text.Encoding.UTF8))
                        {
                            // Заголовки столбцов
                            string header = "";
                            foreach (DataGridViewColumn column in dataGridViewSettings.Columns)
                            {
                                header += column.HeaderText + ";";
                            }
                            sw.WriteLine(header.TrimEnd(';'));

                            // Данные
                            foreach (DataGridViewRow row in dataGridViewSettings.Rows)
                            {
                                if (!row.IsNewRow)
                                {
                                    string line = "";
                                    foreach (DataGridViewCell cell in row.Cells)
                                    {
                                        line += cell.Value?.ToString() + ";";
                                    }
                                    sw.WriteLine(line.TrimEnd(';'));
                                }
                            }
                        }

                        MessageBox.Show($"Настройки экспортированы в файл: {saveDialog.FileName}", "Экспорт завершен",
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

        private void BtnBackup_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "SQL файлы (*.sql)|*.sql";
                saveDialog.Title = "Создание резервной копии настроек";
                saveDialog.FileName = $"Backup_Settings_{DateTime.Now:yyyyMMdd_HHmmss}.sql";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    using (var connection = DatabaseHelper.CreateConnection())
                    {
                        connection.Open();

                        string query = "SELECT [Ключ], [Значение], [Описание] FROM [Настройки]";
                        SqlCommand cmd = new SqlCommand(query, connection);
                        SqlDataReader reader = cmd.ExecuteReader();

                        using (StreamWriter sw = new StreamWriter(saveDialog.FileName, false, System.Text.Encoding.UTF8))
                        {
                            sw.WriteLine("-- Резервная копия настроек системы");
                            sw.WriteLine($"-- Дата создания: {DateTime.Now:dd.MM.yyyy HH:mm}");
                            sw.WriteLine("-- База данных: OrganaizerBugalt");
                            sw.WriteLine();
                            sw.WriteLine("DELETE FROM [Настройки];");
                            sw.WriteLine();

                            while (reader.Read())
                            {
                                string key = reader["Ключ"].ToString();
                                string value = reader["Значение"]?.ToString() ?? "NULL";
                                string description = reader["Описание"]?.ToString() ?? "NULL";

                                string insertQuery = $@"INSERT INTO [Настройки] ([Ключ], [Значение], [Описание], [ДатаИзменения]) 
                                                     VALUES ('{key.Replace("'", "''")}', 
                                                             {(value != "NULL" ? $"'{value.Replace("'", "''")}'" : "NULL")}, 
                                                             {(description != "NULL" ? $"'{description.Replace("'", "''")}'" : "NULL")}, 
                                                             GETDATE());";
                                sw.WriteLine(insertQuery);
                            }
                        }
                        reader.Close();
                    }

                    MessageBox.Show($"Резервная копия настроек создана: {saveDialog.FileName}", "Резервное копирование",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);

                    Process.Start("explorer.exe", $"/select, \"{saveDialog.FileName}\"");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании резервной копии: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            // Дополнительная инициализация при необходимости
        }
    }
}