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
    public partial class FormNewOrder : Form
    {
        string connectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=Vasilev;Integrated Security=True;TrustServerCertificate=True;";

        ComboBox cmbCars, cmbWorks, cmbEmployees, cmbMaterials;
        NumericUpDown numQuantity;
        DataGridView gridWorks, gridMaterials;
        Label lblOrderInfo, lblTotalPrice;

        int currentOrderId = -1;

        public FormNewOrder()
        {
            InitializeComponent();
            this.Text = "Создание заказ-наряда";
            this.Size = new Size(1000, 700);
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

            // --- Блок 1: Выбор автомобиля ---
            Label lblStep1 = new Label();
            lblStep1.Text = "1. Выберите автомобиль клиента:";
            lblStep1.ForeColor = Color.White;
            lblStep1.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblStep1.Location = new Point(20, 70);
            lblStep1.AutoSize = true;
            this.Controls.Add(lblStep1);

            cmbCars = new ComboBox();
            cmbCars.Location = new Point(20, 100);
            cmbCars.Size = new Size(400, 30);
            cmbCars.Font = new Font("Segoe UI", 11);
            cmbCars.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCars.BackColor = Color.FromArgb(45, 45, 45);
            cmbCars.ForeColor = Color.White;
            this.Controls.Add(cmbCars);

            RoundedButton btnCreateOrder = new RoundedButton();
            btnCreateOrder.Text = "Создать заказ-наряд";
            btnCreateOrder.Size = new Size(200, 35);
            btnCreateOrder.Location = new Point(430, 98);
            btnCreateOrder.Click += BtnCreateOrder_Click;
            this.Controls.Add(btnCreateOrder);

            lblOrderInfo = new Label();
            lblOrderInfo.Text = "Заказ не создан";
            lblOrderInfo.ForeColor = Color.FromArgb(255, 126, 0);
            lblOrderInfo.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblOrderInfo.Location = new Point(660, 100);
            lblOrderInfo.AutoSize = true;
            this.Controls.Add(lblOrderInfo);

            // --- Блок 2: Добавление работ ---
            Label lblStep2 = new Label();
            lblStep2.Text = "2. Добавить работу (мастеру):";
            lblStep2.ForeColor = Color.White;
            lblStep2.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblStep2.Location = new Point(20, 160);
            lblStep2.AutoSize = true;
            this.Controls.Add(lblStep2);

            cmbWorks = new ComboBox();
            cmbWorks.Location = new Point(20, 190);
            cmbWorks.Size = new Size(250, 30);
            cmbWorks.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbWorks.BackColor = Color.FromArgb(45, 45, 45);
            cmbWorks.ForeColor = Color.White;
            this.Controls.Add(cmbWorks);

            cmbEmployees = new ComboBox();
            cmbEmployees.Location = new Point(280, 190);
            cmbEmployees.Size = new Size(150, 30);
            cmbEmployees.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEmployees.BackColor = Color.FromArgb(45, 45, 45);
            cmbEmployees.ForeColor = Color.White;
            this.Controls.Add(cmbEmployees);

            RoundedButton btnAddWork = new RoundedButton();
            btnAddWork.Text = "+ Добавить работу";
            btnAddWork.Size = new Size(150, 30);
            btnAddWork.Location = new Point(440, 188);
            btnAddWork.Click += BtnAddWork_Click;
            this.Controls.Add(btnAddWork);

            gridWorks = CreateGrid(new Point(20, 230), new Size(600, 150));

            // --- Блок 3: Добавление материалов ---
            Label lblStep3 = new Label();
            lblStep3.Text = "3. Добавить материал (со склада):";
            lblStep3.ForeColor = Color.White;
            lblStep3.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblStep3.Location = new Point(20, 400);
            lblStep3.AutoSize = true;
            this.Controls.Add(lblStep3);

            cmbMaterials = new ComboBox();
            cmbMaterials.Location = new Point(20, 430);
            cmbMaterials.Size = new Size(250, 30);
            cmbMaterials.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMaterials.BackColor = Color.FromArgb(45, 45, 45);
            cmbMaterials.ForeColor = Color.White;
            this.Controls.Add(cmbMaterials);

            numQuantity = new NumericUpDown();
            numQuantity.Location = new Point(280, 430);
            numQuantity.Size = new Size(100, 30);
            numQuantity.DecimalPlaces = 2;
            numQuantity.Minimum = 0.1m;
            numQuantity.Maximum = 100;
            numQuantity.Value = 1;
            numQuantity.BackColor = Color.FromArgb(45, 45, 45);
            numQuantity.ForeColor = Color.White;
            this.Controls.Add(numQuantity);

            RoundedButton btnAddMaterial = new RoundedButton();
            btnAddMaterial.Text = "+ Добавить материал";
            btnAddMaterial.Size = new Size(160, 30);
            btnAddMaterial.Location = new Point(390, 428);
            btnAddMaterial.Click += BtnAddMaterial_Click;
            this.Controls.Add(btnAddMaterial);

            gridMaterials = CreateGrid(new Point(20, 470), new Size(600, 150));

            // --- Блок 4: Итоговая стоимость ---
            lblTotalPrice = new Label();
            lblTotalPrice.Text = "Итого: 0.00 руб.";
            lblTotalPrice.ForeColor = Color.FromArgb(255, 126, 0);
            lblTotalPrice.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTotalPrice.Location = new Point(650, 470);
            lblTotalPrice.AutoSize = true;
            this.Controls.Add(lblTotalPrice);

            LoadCombos();
        }

        private DataGridView CreateGrid(Point loc, Size size)
        {
            DataGridView grid = new DataGridView();
            grid.Location = loc;
            grid.Size = size;
            grid.BackgroundColor = Color.FromArgb(35, 35, 35);
            grid.BorderStyle = BorderStyle.None;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(255, 126, 0);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.DefaultCellStyle.BackColor = Color.FromArgb(45, 45, 45);
            grid.DefaultCellStyle.ForeColor = Color.White;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.RowHeadersVisible = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.Controls.Add(grid);
            return grid;
        }

        private void LoadCombos()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    SqlDataAdapter da1 = new SqlDataAdapter("SELECT VIN, Марка + ' ' + Модель + ' (' + Государственный_номер + ')' as Info FROM Автомобиль", conn);
                    DataTable dt1 = new DataTable(); da1.Fill(dt1);
                    cmbCars.DataSource = dt1; cmbCars.DisplayMember = "Info"; cmbCars.ValueMember = "VIN";

                    SqlDataAdapter da2 = new SqlDataAdapter("SELECT ID_работы, Название FROM Работа", conn);
                    DataTable dt2 = new DataTable(); da2.Fill(dt2);
                    cmbWorks.DataSource = dt2; cmbWorks.DisplayMember = "Название"; cmbWorks.ValueMember = "ID_работы";

                    SqlDataAdapter da3 = new SqlDataAdapter("SELECT ID_сотрудника, ФИО FROM Сотрудник WHERE Должность IN ('автомеханик', 'электрик', 'диагност')", conn);
                    DataTable dt3 = new DataTable(); da3.Fill(dt3);
                    cmbEmployees.DataSource = dt3; cmbEmployees.DisplayMember = "ФИО"; cmbEmployees.ValueMember = "ID_сотрудника";

                    SqlDataAdapter da4 = new SqlDataAdapter("SELECT ID_материала, Название + ' (ост: ' + CAST(Количество_на_складе as varchar) + ')' as Info FROM Материал", conn);
                    DataTable dt4 = new DataTable(); da4.Fill(dt4);
                    cmbMaterials.DataSource = dt4; cmbMaterials.DisplayMember = "Info"; cmbMaterials.ValueMember = "ID_материала";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки списков: " + ex.Message);
            }
        }

        private void BtnCreateOrder_Click(object sender, EventArgs e)
        {
            if (cmbCars.SelectedValue == null ||
                cmbWorks.SelectedValue == null ||
                cmbEmployees.SelectedValue == null)
            {
                MessageBox.Show("Выберите автомобиль, первую работу и исполнителя.");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("dbo.pr_СоздатьЗаказ", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@vin", SqlDbType.Char, 17).Value =
                        cmbCars.SelectedValue.ToString();

                    cmd.Parameters.Add("@id_работы", SqlDbType.Int).Value =
                        Convert.ToInt32(cmbWorks.SelectedValue);

                    cmd.Parameters.Add("@id_сотрудника", SqlDbType.Int).Value =
                        Convert.ToInt32(cmbEmployees.SelectedValue);

                    conn.Open();
                    currentOrderId = Convert.ToInt32(cmd.ExecuteScalar());
                }

                lblOrderInfo.Text = $"Заказ №{currentOrderId} успешно создан!";
                LoadOrderData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при создании заказа: " + ex.Message);
            }
        }

        private void BtnAddWork_Click(object sender, EventArgs e)
        {
            if (currentOrderId == -1)
            {
                MessageBox.Show("Сначала создайте заказ-наряд!");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmdGetMaxTask = new SqlCommand("SELECT ISNULL(MAX(Номер_задачи), 0) + 1 FROM Текущая_задача", conn);
                    int newTaskId = (int)cmdGetMaxTask.ExecuteScalar();

                    string query = @"INSERT INTO Текущая_задача (Номер_задачи, Номер_заказа, ID_работы, ID_сотрудника, Статус_выполнения) VALUES (@taskId, @order, @work, @emp, 'Создана')";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@taskId", newTaskId);
                    cmd.Parameters.AddWithValue("@order", currentOrderId);
                    cmd.Parameters.AddWithValue("@work", Convert.ToInt32(cmbWorks.SelectedValue));
                    cmd.Parameters.AddWithValue("@emp", Convert.ToInt32(cmbEmployees.SelectedValue));
                    cmd.ExecuteNonQuery();
                }
                LoadOrderData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при добавлении работы: " + ex.Message);
            }
        }

        private void BtnAddMaterial_Click(object sender, EventArgs e)
        {
            if (currentOrderId == -1) { MessageBox.Show("Сначала создайте заказ-наряд!"); return; }
            if (cmbMaterials.SelectedValue == null) { MessageBox.Show("Выберите материал!"); return; }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmdGetMaxMat = new SqlCommand("SELECT ISNULL(MAX(ID_матзаказа), 0) + 1 FROM МатериалыЗаказНаряда", conn);
                    int newMatOrderId = (int)cmdGetMaxMat.ExecuteScalar();

                    string query = @"
                        INSERT INTO МатериалыЗаказНаряда (ID_матзаказа, Номер_заказа, ID_материала, Количество, Единица_измерения) 
                        VALUES (@matOrderId, @order, @mat, @qty, (SELECT Единица_измерения FROM Материал WHERE ID_материала = @mat))";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@matOrderId", newMatOrderId);
                    cmd.Parameters.AddWithValue("@order", currentOrderId);
                    cmd.Parameters.AddWithValue("@mat", Convert.ToInt32(cmbMaterials.SelectedValue));
                    cmd.Parameters.AddWithValue("@qty", numQuantity.Value);
                    cmd.ExecuteNonQuery();
                }

                // Сообщение об успехе, чтобы ты видела, что код сработал
                MessageBox.Show("Материал успешно добавлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadCombos(); // Обновляем остатки в списке
                LoadOrderData(); // Обновляем таблицу и цену
            }
            catch (SqlException ex)
            {
                // 547 - код ошибки SQL Server при нарушении ограничения CHECK (нехватка на складе)
                if (ex.Number == 547)
                {
                    MessageBox.Show("Ошибка: На складе недостаточно этого материала!\nУменьшите количество или выберите другой.",
                        "Нехватка на складе", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Ошибка базы данных: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadOrderData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    SqlDataAdapter daW = new SqlDataAdapter($"SELECT Работа.Название as Работа, Работа.Стоимость as Цена, Сотрудник.ФИО as Исполнитель FROM Текущая_задача JOIN Работа ON Текущая_задача.ID_работы = Работа.ID_работы JOIN Сотрудник ON Текущая_задача.ID_сотрудника = Сотрудник.ID_сотрудника WHERE Текущая_задача.Номер_заказа = {currentOrderId}", conn);
                    DataTable dtW = new DataTable(); daW.Fill(dtW);
                    gridWorks.DataSource = dtW;

                    SqlDataAdapter daM = new SqlDataAdapter($"SELECT Материал.Название as Материал, МатериалыЗаказНаряда.Количество, Материал.Цена_за_единицу as Цена FROM МатериалыЗаказНаряда JOIN Материал ON МатериалыЗаказНаряда.ID_материала = Материал.ID_материала WHERE МатериалыЗаказНаряда.Номер_заказа = {currentOrderId}", conn);
                    DataTable dtM = new DataTable(); daM.Fill(dtM);
                    gridMaterials.DataSource = dtM;

                    SqlCommand cmdPrice = new SqlCommand($"SELECT Стоимость_работ FROM Заказ_наряд WHERE Номер_заказа = {currentOrderId}", conn);
                    object price = cmdPrice.ExecuteScalar();
                    if (price != null)
                    {
                        lblTotalPrice.Text = $"Итого: {Convert.ToDecimal(price):N2} руб.";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка обновления таблицы: " + ex.Message);
            }
        }
    }
}