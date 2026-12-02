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
    public partial class FormManagePurchases : Form
    {
        string connectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=Vasilev;Integrated Security=True;TrustServerCertificate=True;";
        DataGridView grid;

        public FormManagePurchases()
        {
            this.Text = "Управление закупками";
            this.Size = new Size(800, 500);
            this.BackColor = Color.FromArgb(25, 25, 25);

            RoundedButton btnBack = new RoundedButton();
            btnBack.Text = "← Назад"; btnBack.Size = new Size(100, 35); btnBack.Location = new Point(20, 20);
            btnBack.Click += (s, e) => this.Close();
            this.Controls.Add(btnBack);

            RoundedButton btnDeliver = new RoundedButton();
            btnDeliver.Text = "Отметить как 'Поставлена'"; btnDeliver.Size = new Size(250, 35); btnDeliver.Location = new Point(20, 70);
            btnDeliver.Click += (s, e) => MarkAsDelivered();
            this.Controls.Add(btnDeliver);

            grid = new DataGridView();
            grid.Location = new Point(20, 120); grid.Size = new Size(745, 320);
            // ... (настройки цветов DataGridView как везде) ...
            this.Controls.Add(grid);

            LoadData();
        }

        private void LoadData()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT Номер_закупки, Дата_оформления, Срок_поставки, Статус_поставки FROM Закупка", conn);
                DataTable dt = new DataTable(); da.Fill(dt);
                grid.DataSource = dt;
            }
        }

        private void MarkAsDelivered()
        {
            if (grid.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(grid.SelectedRows[0].Cells[0].Value);
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // Триггер в БД сам пополнит склад!
                    SqlCommand cmd = new SqlCommand("UPDATE Закупка SET Статус_поставки = 'Поставлена' WHERE Номер_закупки = @id", conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Поставка принята! Склад пополнен.");
                LoadData();
            }
        }
    }
}
