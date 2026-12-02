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
    public partial class FormClients : Form
    {
        string connectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=Vasilev;Integrated Security=True;TrustServerCertificate=True;";
        string userRole;
        DataTable dt = new DataTable();
        SqlDataAdapter adapter;
        DataGridView grid;

        public FormClients(string role)
        {
            this.userRole = role;
            this.Text = "Таблица «Клиенты» (Роль: " + role + ")";
            this.Size = new Size(800, 500);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Панель с кнопками
            ToolStrip toolStrip = new ToolStrip();

            if (userRole == "Сотрудник")
            {
                ToolStripButton btnSave = new ToolStripButton("Сохранить");
                btnSave.Click += (s, e) => SaveData();
                toolStrip.Items.Add(btnSave);

                ToolStripButton btnAdd = new ToolStripButton("Добавить");
                btnAdd.Click += (s, e) => dt.Rows.Add();
                toolStrip.Items.Add(btnAdd);

                ToolStripButton btnDelete = new ToolStripButton("Удалить");
                btnDelete.Click += (s, e) => DeleteData();
                toolStrip.Items.Add(btnDelete);
            }
            else
            {
                ToolStripLabel lblReadOnly = new ToolStripLabel("Режим просмотра (только чтение)");
                toolStrip.Items.Add(lblReadOnly);
            }

            this.Controls.Add(toolStrip);

            // Таблица
            grid = new DataGridView();
            grid.Dock = DockStyle.Fill; // Занимает всё свободное место
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.AllowUserToAddRows = (userRole == "Сотрудник"); // Запрет на ручное добавление для клиента
            grid.ReadOnly = (userRole != "Сотрудник"); // Клиент не может редактировать ячейки
            this.Controls.Add(grid);

            LoadData();
        }

        private void LoadData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    // SELECT запрос для получения данных
                    string query = "SELECT ID_клиента, ФИО, Пол, Номер_телефона, Электронная_почта FROM Клиент";

                    adapter = new SqlDataAdapter(query, conn);
                    // SqlCommandBuilder автоматически создает запросы INSERT, UPDATE, DELETE
                    SqlCommandBuilder builder = new SqlCommandBuilder(adapter);

                    dt.Clear();
                    adapter.Fill(dt);
                    grid.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке: " + ex.Message);
            }
        }

        private void SaveData()
        {
            try
            {
                // Сохраняем изменения в базу
                adapter.Update(dt);
                MessageBox.Show("Данные успешно сохранены!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении (проверьте заполнение полей): " + ex.Message);
            }
        }

        private void DeleteData()
        {
            if (grid.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("Удалить выбранную запись?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    grid.Rows.RemoveAt(grid.SelectedRows[0].Index);
                    SaveData(); // Сразу сохраняем после удаления
                }
            }
            else
            {
                MessageBox.Show("Выберите строку для удаления.");
            }
        }
    }
}
