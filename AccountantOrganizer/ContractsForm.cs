using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using Guna.UI2.WinForms;
using AccountantOrganizer.Data;

namespace AccountantOrganizer
{
    public partial class ContractsForm : Form
    {
        private DataGridView dataGridView;
        private Guna2Button btnAdd, btnEdit, btnDelete, btnRefresh;
        private Guna2TextBox txtSearch;

        public ContractsForm()
        {
            InitializeComponent();
            CreateInterface();
            LoadContracts();
        }

        private void CreateInterface()
        {
            this.Text = "Договоры";
            this.BackColor = Color.LightBlue;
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
            txtSearch.PlaceholderText = "Введите номер или контрагента...";
            txtSearch.FillColor = Color.LightYellow;
            txtSearch.BorderColor = Color.Goldenrod;
            txtSearch.BorderThickness = 1;
            txtSearch.TextChanged += TxtSearch_TextChanged;

            // Кнопки
            btnAdd = new Guna2Button();
            btnAdd.Text = "➕ Добавить";
            btnAdd.Location = new Point(270, 10);
            btnAdd.Size = new Size(100, 30);
            btnAdd.FillColor = Color.SeaGreen;
            btnAdd.ForeColor = Color.White;
            btnAdd.BorderColor = Color.SeaGreen;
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
            btnRefresh.FillColor = Color.MediumSlateBlue;
            btnRefresh.ForeColor = Color.White;
            btnRefresh.BorderColor = Color.MediumSlateBlue;
            btnRefresh.BorderThickness = 1;
            btnRefresh.Font = new Font("Arial", 9);
            btnRefresh.Click += BtnRefresh_Click;

            // Добавляем элементы на панель
            panelControls.Controls.AddRange(new Control[]
            {
                lblSearch, txtSearch, btnAdd, btnEdit, btnDelete, btnRefresh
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
            dataGridView.ColumnHeadersHeight = 205;

            // Высота строк
            dataGridView.RowTemplate.Height = 30;

            // Колонки таблицы
            dataGridView.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn() {
                    Name = "ContractId",
                    DataPropertyName = "ContractId",
                    HeaderText = "ID",
                    Width = 60,
                    MinimumWidth = 50,
                    ReadOnly = true,
                    Visible = false
                },
                new DataGridViewTextBoxColumn() {
                    Name = "ContractNumber",
                    DataPropertyName = "ContractNumber",
                    HeaderText = "НОМЕР ДОГОВОРА",
                    MinimumWidth = 150
                },
                new DataGridViewTextBoxColumn() {
                    Name = "ContractDate",
                    DataPropertyName = "ContractDate",
                    HeaderText = "ДАТА НАЧАЛА",
                    Width = 120,
                    MinimumWidth = 100
                },
                new DataGridViewTextBoxColumn() {
                    Name = "ContractorName",
                    DataPropertyName = "ContractorName",
                    HeaderText = "КОНТРАГЕНТ",
                    Width = 200,
                    MinimumWidth = 150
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
                    MinimumWidth = 60
                },
                new DataGridViewTextBoxColumn() {
                    Name = "Status",
                    DataPropertyName = "Status",
                    HeaderText = "СТАТУС",
                    Width = 120,
                    MinimumWidth = 100
                },
                new DataGridViewTextBoxColumn() {
                    Name = "EndDate",
                    DataPropertyName = "EndDate",
                    HeaderText = "ДАТА ОКОНЧАНИЯ",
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
                    string filter = $@"[ContractNumber] LIKE '%{searchText}%' OR 
                                      [ContractorName] LIKE '%{searchText}%' OR 
                                      [Status] LIKE '%{searchText}%'";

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

        private void LoadContracts()
        {
            try
            {
                using (var connection = DatabaseHelper.CreateConnection())
                {
                    string query = @"SELECT 
                        d.[ИД_договора] as ContractId,
                        d.[НомерДоговора] as ContractNumber,
                        FORMAT(d.[ДатаНачала], 'dd.MM.yyyy') as ContractDate,
                        c.[Наименование] as ContractorName,
                        FORMAT(d.[СуммаДоговора], 'N2') as Amount,
                        d.[Валюта] as Currency,
                        d.[Статус] as Status,
                        FORMAT(d.[ДатаОкончания], 'dd.MM.yyyy') as EndDate
                    FROM [Договоры] d
                    INNER JOIN [Контрагенты] c ON d.[ИД_контрагента] = c.[ИД_контрагента]
                    ORDER BY d.[ДатаНачала] DESC";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataGridView.DataSource = dataTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке договоров: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            var addForm = new AddEditContractForm();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                LoadContracts();
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView.SelectedRows[0];
                int contractId = Convert.ToInt32(selectedRow.Cells["ContractId"].Value);
                string contractNumber = selectedRow.Cells["ContractNumber"].Value.ToString();
                string contractDate = selectedRow.Cells["ContractDate"].Value.ToString();
                string contractorName = selectedRow.Cells["ContractorName"].Value.ToString();
                string amount = selectedRow.Cells["Amount"].Value.ToString();
                string currency = selectedRow.Cells["Currency"].Value.ToString();
                string status = selectedRow.Cells["Status"].Value.ToString();
                string endDate = selectedRow.Cells["EndDate"].Value?.ToString() ?? "";

                var editForm = new AddEditContractForm(contractId, contractNumber, contractDate, contractorName, amount, currency, status, endDate);
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadContracts();
                }
            }
            else
            {
                MessageBox.Show("Выберите договор для редактирования", "Внимание",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView.SelectedRows[0];
                string contractNumber = selectedRow.Cells["ContractNumber"].Value.ToString();
                string contractorName = selectedRow.Cells["ContractorName"].Value.ToString();

                DialogResult result = MessageBox.Show(
                    $"Вы уверены, что хотите удалить договор:\n{contractNumber}\nКонтрагент: {contractorName}?",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        int contractId = Convert.ToInt32(selectedRow.Cells["ContractId"].Value);

                        using (var connection = DatabaseHelper.CreateConnection())
                        {
                            string query = "DELETE FROM [Договоры] WHERE [ИД_договора] = @Id";
                            SqlCommand cmd = new SqlCommand(query, connection);
                            cmd.Parameters.AddWithValue("@Id", contractId);

                            connection.Open();
                            cmd.ExecuteNonQuery();
                        }

                        MessageBox.Show($"Договор {contractNumber} удален", "Успех",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadContracts();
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
                MessageBox.Show("Выберите договор для удаления", "Внимание",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadContracts();
        }

        private void ContractsForm_Load(object sender, EventArgs e)
        {
            
        }
    }
}