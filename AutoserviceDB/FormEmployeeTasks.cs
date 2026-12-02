using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace AutoserviceDB
{
    public partial class FormEmployeeTasks : Form
    {
        string connectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=Vasilev;Integrated Security=True;TrustServerCertificate=True;";
        int employeeId;

        public FormEmployeeTasks(int id)
        {
            InitializeComponent();
            this.employeeId = id;
            this.Text = "Мои задачи";
            this.Size = new Size(950, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(25, 25, 25);

            RoundedButton btnBack = new RoundedButton();
            btnBack.Text = "← Назад";
            btnBack.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnBack.BackColor = Color.FromArgb(60, 60, 60);
            btnBack.Size = new Size(110, 40);
            btnBack.Location = new Point(20, 20);
            btnBack.Click += (s, e) => this.Close();
            this.Controls.Add(btnBack);

            Label lblTitle = new Label();
            lblTitle.Text = "Мои текущие задачи";
            lblTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(255, 126, 0);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Size = new Size(400, 40);
            lblTitle.Location = new Point((this.ClientSize.Width - lblTitle.Width) / 2, 20);
            this.Controls.Add(lblTitle);

            DataGridView grid = new DataGridView();
            grid.Location = new Point(20, 130);
            grid.Size = new Size(895, 370);
            grid.BackgroundColor = Color.FromArgb(35, 35, 35);
            grid.BorderStyle = BorderStyle.None;
            grid.GridColor = Color.FromArgb(50, 50, 50);
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(255, 126, 0);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            grid.ColumnHeadersHeight = 40;
            grid.DefaultCellStyle.BackColor = Color.FromArgb(45, 45, 45);
            grid.DefaultCellStyle.ForeColor = Color.White;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 126, 0);
            grid.DefaultCellStyle.SelectionForeColor = Color.White;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            grid.RowTemplate.Height = 35;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.RowHeadersVisible = false;
            this.Controls.Add(grid);
            grid.MultiSelect = false;

            RoundedButton btnStart = new RoundedButton();
            btnStart.Text = "Начать работу";
            btnStart.Size = new Size(160, 36);
            btnStart.Location = new Point(20, 75);
            btnStart.BackColor = Color.FromArgb(60, 60, 60);
            btnStart.Click += (s, e) => ChangeTaskStatus(grid, "В работе");
            Controls.Add(btnStart);

            RoundedButton btnFinish = new RoundedButton();
            btnFinish.Text = "Завершить работу";
            btnFinish.Size = new Size(180, 36);
            btnFinish.Location = new Point(195, 75);
            btnFinish.BackColor = Color.FromArgb(255, 126, 0);
            btnFinish.Click += (s, e) => ChangeTaskStatus(grid, "Работы выполнены");
            Controls.Add(btnFinish);
            RoundedButton btnWriteOff = new RoundedButton();
            btnWriteOff.Text = "Списать материал";
            btnWriteOff.Size = new Size(180, 36);
            btnWriteOff.Location = new Point(390, 75);
            btnWriteOff.BackColor = Color.FromArgb(60, 60, 60);
            btnWriteOff.Click += (s, e) => WriteOffMaterial(grid);
            Controls.Add(btnWriteOff);
            LoadTasks(grid);
        }

        private void ChangeTaskStatus(DataGridView grid, string newStatus)
        {
            if (grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите задачу в таблице.");
                return;
            }

            int taskId = Convert.ToInt32(
                grid.SelectedRows[0].Cells["Номер_задачи"].Value);

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("dbo.pr_СменитьСтатусЗадачи", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@номер_задачи", SqlDbType.Int).Value = taskId;
                    cmd.Parameters.Add("@id_сотрудника", SqlDbType.Int).Value = employeeId;
                    cmd.Parameters.Add("@новый_статус", SqlDbType.NVarChar, 30).Value = newStatus;

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                LoadTasks(grid);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Не удалось изменить статус");
            }
        }

        private void WriteOffMaterial(DataGridView grid)
        {
            if (grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите задачу в таблице.");
                return;
            }

            DataGridViewRow row = grid.SelectedRows[0];

            if (Convert.ToString(row.Cells["Статус_выполнения"].Value) != "В работе")
            {
                MessageBox.Show("Сначала переведите задачу в статус «В работе».");
                return;
            }

            int taskId = Convert.ToInt32(row.Cells["Номер_задачи"].Value);
            int orderId = Convert.ToInt32(row.Cells["Номер_заказа"].Value);
            DataTable materials = new DataTable();

            try
            {
                string query = @"
            SELECT ID_материала,
                   CONCAT(Название, N' — остаток: ',
                          Количество_на_складе, N' ', Единица_измерения) AS Описание
            FROM dbo.Материал
            ORDER BY Название, ID_материала";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                {
                    adapter.Fill(materials);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Не удалось загрузить материалы");
                return;
            }

            if (materials.Rows.Count == 0)
            {
                MessageBox.Show("В справочнике пока нет материалов.");
                return;
            }

            using (Form dialog = new Form())
            {
                dialog.Text = $"Списание материала · заказ №{orderId}";
                dialog.ClientSize = new Size(540, 165);
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.MaximizeBox = false;
                dialog.MinimizeBox = false;

                Label materialLabel = new Label
                {
                    Text = "Материал и остаток на складе",
                    AutoSize = true,
                    Location = new Point(20, 15)
                };

                ComboBox material = new ComboBox
                {
                    Location = new Point(20, 38),
                    Width = 500,
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    DisplayMember = "Описание",
                    ValueMember = "ID_материала",
                    DataSource = materials,
                    SelectedIndex = -1
                };

                Label quantityLabel = new Label
                {
                    Text = "Количество",
                    AutoSize = true,
                    Location = new Point(20, 79)
                };

                NumericUpDown quantity = new NumericUpDown
                {
                    Location = new Point(20, 105),
                    Width = 140,
                    DecimalPlaces = 3,
                    Minimum = 0.001m,
                    Maximum = 999999999999999.999m,
                    Increment = 0.001m,
                    Value = 1m
                };

                Button save = new Button
                {
                    Text = "Списать",
                    Location = new Point(390, 100),
                    Size = new Size(130, 32)
                };

                save.Click += (s, e) =>
                {
                    if (material.SelectedValue == null)
                    {
                        MessageBox.Show(dialog, "Выберите материал.");
                        return;
                    }

                    try
                    {
                        using (SqlConnection conn = new SqlConnection(connectionString))
                        using (SqlCommand cmd = new SqlCommand("dbo.pr_СписатьМатериал", conn))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@номер_задачи", SqlDbType.Int).Value = taskId;
                            cmd.Parameters.Add("@id_сотрудника", SqlDbType.Int).Value = employeeId;
                            cmd.Parameters.Add("@id_материала", SqlDbType.Int).Value =
                                Convert.ToInt32(material.SelectedValue);

                            SqlParameter amount = cmd.Parameters.Add("@количество", SqlDbType.Decimal);
                            amount.Precision = 18;
                            amount.Scale = 3;
                            amount.Value = quantity.Value;

                            conn.Open();
                            cmd.ExecuteNonQuery();
                        }

                        dialog.DialogResult = DialogResult.OK;
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show(dialog, ex.Message, "Не удалось списать материал");
                    }
                };

                dialog.Controls.AddRange(new Control[]
                {
            materialLabel, material, quantityLabel, quantity, save
                });
                dialog.AcceptButton = save;

                if (dialog.ShowDialog(this) == DialogResult.OK)
                    MessageBox.Show($"Материал списан на заказ №{orderId}.");
            }
        }
        private void LoadTasks(DataGridView grid)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    // Запрос для вывода задач конкретного сотрудника с расшифровкой названий
                    string query = @"
                        SELECT 
                            Текущая_задача.Номер_задачи, 
                            Текущая_задача.Номер_заказа, 
                            Работа.Название as Работа, 
                            Текущая_задача.Статус_выполнения 
                        FROM Текущая_задача
                        JOIN Работа ON Текущая_задача.ID_работы = Работа.ID_работы
                        WHERE Текущая_задача.ID_сотрудника = @id";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", employeeId);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    grid.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
    }
}