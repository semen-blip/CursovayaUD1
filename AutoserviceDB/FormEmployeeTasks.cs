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
            grid.Location = new Point(20, 80);
            grid.Size = new Size(895, 420);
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

            LoadTasks(grid);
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