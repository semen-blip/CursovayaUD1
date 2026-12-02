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
    public partial class FormManageOrders : Form
    {
        string connectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=Vasilev;Integrated Security=True;TrustServerCertificate=True;";
        DataGridView grid;
        bool isAdmin;
        ComboBox cmbStatus;

        // Конструктор теперь принимает параметр isAdmin (true - директор, false - механик)
        public FormManageOrders(bool adminRights)
        {
            InitializeComponent();
            this.isAdmin = adminRights;

            this.Text = isAdmin ? "Управление заказ-нарядами (Админ)" : "Заказ-наряды (Просмотр)";
            this.Size = new Size(1150, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(25, 25, 25);

            // --- Кнопка НАЗАД ---
            RoundedButton btnBack = new RoundedButton();
            btnBack.Text = "← Назад";
            btnBack.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnBack.BackColor = Color.FromArgb(60, 60, 60);
            btnBack.Size = new Size(110, 40);
            btnBack.Location = new Point(20, 20);
            btnBack.Click += (s, e) => this.Close();
            this.Controls.Add(btnBack);

            // --- ПАНЕЛЬ УПРАВЛЕНИЯ (только для админа) ---
            if (isAdmin)
            {
                // Выпадающий список статусов
                cmbStatus = new ComboBox();
                cmbStatus.Location = new Point(600, 20);
                cmbStatus.Size = new Size(150, 30);
                cmbStatus.Font = new Font("Segoe UI", 11);
                cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
                cmbStatus.BackColor = Color.FromArgb(45, 45, 45);
                cmbStatus.ForeColor = Color.White;
                cmbStatus.Items.AddRange(new string[] { "создан", "в работе", "выполнен" });
                cmbStatus.SelectedIndex = 0;
                this.Controls.Add(cmbStatus);

                // Кнопка смены статуса
                RoundedButton btnChangeStatus = new RoundedButton();
                btnChangeStatus.Text = "Сменить статус";
                btnChangeStatus.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                btnChangeStatus.BackColor = Color.FromArgb(255, 126, 0);
                btnChangeStatus.Size = new Size(160, 35);
                btnChangeStatus.Location = new Point(760, 18);
                btnChangeStatus.Click += BtnChangeStatus_Click;
                this.Controls.Add(btnChangeStatus);

                // Кнопка закрытия заказа (через процедуру)
                RoundedButton btnCloseOrder = new RoundedButton();
                btnCloseOrder.Text = "Оплатить и закрыть";
                btnCloseOrder.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                btnCloseOrder.BackColor = Color.FromArgb(200, 50, 50); // Красноватый оттенок для закрытия
                btnCloseOrder.Size = new Size(200, 35);
                btnCloseOrder.Location = new Point(930, 18);
                btnCloseOrder.Click += BtnCloseOrder_Click;
                this.Controls.Add(btnCloseOrder);
            }
            else
            {
                Label lblReadOnly = new Label();
                lblReadOnly.Text = "Режим просмотра (нет прав на изменение)";
                lblReadOnly.ForeColor = Color.Gray;
                lblReadOnly.Font = new Font("Segoe UI", 11, FontStyle.Italic);
                lblReadOnly.Location = new Point(700, 25);
                lblReadOnly.AutoSize = true;
                this.Controls.Add(lblReadOnly);
            }

            // --- ТАБЛИЦА ---
            grid = new DataGridView();
            grid.Location = new Point(20, 80);
            grid.Size = new Size(1095, 520);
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

            LoadOrders();
        }

        private void LoadOrders()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    // СОРТИРОВКА: ORDER BY Дата_создания DESC (сначала новые)
                    string query = "SELECT * FROM vw_ПолнаяИнформацияЗаказов ORDER BY Дата_создания DESC, Номер_заказа DESC";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    grid.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
            }
        }

        private void BtnChangeStatus_Click(object sender, EventArgs e)
        {
            if (grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите заказ в таблице.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Получаем номер заказа из первой колонки
            int orderId = Convert.ToInt32(grid.SelectedRows[0].Cells[0].Value);
            string newStatus = cmbStatus.SelectedItem.ToString();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"UPDATE Заказ_наряд SET Статус_заказа = @status WHERE Номер_заказа = @id AND Статус_заказа <> N'закрыт'";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@status", newStatus);
                    cmd.Parameters.AddWithValue("@id", orderId);
                    if (cmd.ExecuteNonQuery() == 0)
                    {
                        MessageBox.Show("Статус изменить нельзя. Заказ закрыт или больше не доступен.");
                        return;
                    }
                }
                MessageBox.Show($"Статус заказа №{orderId} изменен на '{newStatus}'.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadOrders(); // Обновляем таблицу
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при смене статуса: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCloseOrder_Click(object sender, EventArgs e)
        {
            if (grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите заказ в таблице для закрытия.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int orderId = Convert.ToInt32(grid.SelectedRows[0].Cells[0].Value);

            // Спрашиваем подтверждение
            DialogResult result = MessageBox.Show($"Подтверждаете, что оплата по заказу №{orderId} получена?",
                "Подтверждение оплаты", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        // ВЫЗЫВАЕМ НАШУ ХРАНИМУЮ ПРОЦЕДУРУ
                        SqlCommand cmd = new SqlCommand("pr_ЗакрытьЗаказ", conn);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@номер_заказа", orderId);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                        conn.Close();
                    }
                    MessageBox.Show($"Заказ №{orderId} успешно закрыт!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadOrders(); // Обновляем таблицу
                }
                catch (SqlException ex)
                {
                    // Ловим ошибку от нашего триггера trg_ЗапретПустогоЗаказа
                    if (ex.Number == 50000)
                    {
                        MessageBox.Show("Ошибка: Нельзя закрыть пустой заказ-наряд! Сначала добавьте хотя бы одну работу.",
                            "Ошибка бизнес-логики", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        MessageBox.Show("Ошибка SQL при закрытии: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при закрытии заказа: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}