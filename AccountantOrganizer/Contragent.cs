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
    public partial class Contragent : Form
    {
        private DataGridView dataGridView;
        private Guna2Button btnAdd, btnEdit, btnDelete, btnRefresh;
        private Guna2TextBox txtSearch;

        public Contragent()
        {
            InitializeComponent();
            CreateInterface();
            LoadContractors();
        }

        private void CreateInterface()
        {
            this.Text = "Контрагенты";
            this.BackColor = Color.LightYellow;
            this.WindowState = FormWindowState.Maximized; // Развернем на весь экран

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
            txtSearch.PlaceholderText = "Введите название...";
            txtSearch.FillColor = Color.LightYellow;
            txtSearch.BorderColor = Color.Goldenrod;
            txtSearch.BorderThickness = 1;
            txtSearch.TextChanged += TxtSearch_TextChanged;

            // Кнопки (оставляем как было)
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

            // Добавляем элементы на панель
            panelControls.Controls.AddRange(new Control[]
            {
        lblSearch, txtSearch, btnAdd, btnEdit, btnDelete, btnRefresh
            });

            // Таблица данных с правильными настройками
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
            dataGridView.RowHeadersVisible = false;

            // Стилизация
            dataGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkKhaki;
            dataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.DarkSlateGray;
            dataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 9, FontStyle.Bold);
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView.ColumnHeadersHeight = 200;

            // Высота строк
            dataGridView.RowTemplate.Height = 100;

            // Колонки таблицы - ТОЧНО КАК В БАЗЕ ДАННЫХ
            // Колонки таблицы - как в базе данных
            // Колонки таблицы - как в базе данных
            dataGridView.Columns.AddRange(new DataGridViewColumn[]
            {
    new DataGridViewTextBoxColumn() {
        Name = "ContractorId",
        DataPropertyName = "ContractorId",
        HeaderText = "ИД_контрагента",
        Width = 80,
        MinimumWidth = 70,
        ReadOnly = true,
        Visible = false // Скрываем, но оставляем для работы
    },
    new DataGridViewTextBoxColumn() {
        Name = "Name",
        DataPropertyName = "Name",
        HeaderText = "Наименование",
        Width = 200,
        MinimumWidth = 150,
        AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
    },
    new DataGridViewTextBoxColumn() {
        Name = "Type",
        DataPropertyName = "Type",
        HeaderText = "Тип",
        Width = 100,
        MinimumWidth = 80
    },
    new DataGridViewTextBoxColumn() {
        Name = "TaxId",
        DataPropertyName = "TaxId",
        HeaderText = "ИНН",
        Width = 100,
        MinimumWidth = 80
    },
    new DataGridViewTextBoxColumn() {
        Name = "Phone",
        DataPropertyName = "Phone",
        HeaderText = "Телефон",
        Width = 130,
        MinimumWidth = 110
    },
    new DataGridViewTextBoxColumn() {
        Name = "Email",
        DataPropertyName = "Email",
        HeaderText = "Email",
        Width = 180,
        MinimumWidth = 150
    }
            });

            // Настройки выравнивания и отображения
            dataGridView.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridView.DefaultCellStyle.Font = new Font("Arial", 9);
            dataGridView.RowTemplate.Height = 25;

            // Включаем нумерацию строк
            dataGridView.RowHeadersVisible = true;
            dataGridView.RowHeadersWidth = 40;

            // Чередование цветов строк
            dataGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.LemonChiffon;

            // Стиль для обычных строк
            dataGridView.DefaultCellStyle.Font = new Font("Arial", 9);
            dataGridView.DefaultCellStyle.ForeColor = Color.DarkSlateGray;
            dataGridView.DefaultCellStyle.SelectionBackColor = Color.SteelBlue;
            dataGridView.DefaultCellStyle.SelectionForeColor = Color.White;
            dataGridView.DefaultCellStyle.Padding = new Padding(3);

            this.Controls.Add(dataGridView);

            // Добавляем нумерацию строк
            dataGridView.RowPostPaint += DataGridView_RowPostPaint;
        }

        // Метод для нумерации строк
        private void DataGridView_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            var grid = sender as DataGridView;
            if (grid == null) return;

            // Рисуем номер строки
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
                    // Сбрасываем фильтр если поиск пустой
                    dataTable.DefaultView.RowFilter = "";
                }
                else
                {
                    // Создаем фильтр для поиска по всем текстовым полям
                    string filter = $@"[Name] LIKE '%{searchText}%' OR 
                              [Type] LIKE '%{searchText}%' OR 
                              [TaxId] LIKE '%{searchText}%' OR 
                              [Phone] LIKE '%{searchText}%' OR 
                              [Email] LIKE '%{searchText}%'";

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

        // Метод для обновления номеров строк
        private void UpdateRowNumbers()
        {
            if (dataGridView.DataSource is DataTable dataTable)
            {
                for (int i = 0; i < dataTable.Rows.Count; i++)
                {
                    dataTable.Rows[i]["Number"] = i + 1;
                }
            }
        }

        private void LoadContractors()
        {
            try
            {
                using (var connection = DatabaseHelper.CreateConnection())
                {
                    string query = @"SELECT 
                [ИД_контрагента] as ContractorId,
                [Наименование] as Name,
                [Тип] as Type,
                [ИНН] as TaxId,
                [Телефон] as Phone,
                [Email] as Email
            FROM [Контрагенты] 
            WHERE [Активен] = 1
            ORDER BY [Наименование]";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataGridView.DataSource = dataTable;

                    // Добавляем автоматическую нумерацию строк
                    dataGridView.RowPostPaint += (s, e) =>
                    {
                        var grid = s as DataGridView;
                        var rowIdx = (e.RowIndex + 1).ToString();
                        var centerFormat = new StringFormat()
                        {
                            Alignment = StringAlignment.Center,
                            LineAlignment = StringAlignment.Center
                        };
                        var headerBounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, grid.RowHeadersWidth, e.RowBounds.Height);
                        e.Graphics.DrawString(rowIdx, grid.Font, SystemBrushes.ControlText, headerBounds, centerFormat);
                    };
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке контрагентов: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            var addForm = new AddEditContragentForm();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                LoadContractors(); // Обновляем список после добавления
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView.SelectedRows[0];

                // Получаем ID из скрытой колонки
                int contractorId = Convert.ToInt32(selectedRow.Cells["ContractorId"].Value);
                string name = selectedRow.Cells["Name"].Value.ToString();
                string type = selectedRow.Cells["Type"].Value.ToString();
                string taxId = selectedRow.Cells["TaxId"].Value?.ToString() ?? "";
                string phone = selectedRow.Cells["Phone"].Value?.ToString() ?? "";
                string email = selectedRow.Cells["Email"].Value?.ToString() ?? "";

                var editForm = new AddEditContragentForm(contractorId, name, type, taxId, phone, email);
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadContractors();
                }
            }
            else
            {
                MessageBox.Show("Выберите контрагента для редактирования", "Внимание",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView.SelectedRows[0];
                string contractorName = selectedRow.Cells["Name"].Value.ToString();

                DialogResult result = MessageBox.Show(
                    $"Вы уверены, что хотите удалить контрагента:\n{contractorName}?",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        int contractorId = Convert.ToInt32(selectedRow.Cells["ContractorId"].Value);

                        using (var connection = DatabaseHelper.CreateConnection())
                        {
                            string query = "UPDATE [Контрагенты] SET [Активен] = 0 WHERE [ИД_контрагента] = @Id";
                            SqlCommand cmd = new SqlCommand(query, connection);
                            cmd.Parameters.AddWithValue("@Id", contractorId);

                            connection.Open();
                            cmd.ExecuteNonQuery();
                        }

                        MessageBox.Show($"Контрагент {contractorName} удален", "Успех",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadContractors();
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
                MessageBox.Show("Выберите контрагента для удаления", "Внимание",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadContractors();
        }

        private void Contragent_Load(object sender, EventArgs e)
        {

        }
    }
}
