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
    public partial class FormCars : Form
    {
        string connectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=Vasilev;Integrated Security=True;TrustServerCertificate=True;";

        public FormCars()
        {
            InitializeComponent();
            this.Text = "Справочник автомобилей";
            this.Size = new Size(1000, 550);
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
            lblTitle.Text = "Все автомобили клиентов";
            lblTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(255, 126, 0);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Size = new Size(400, 40);
            lblTitle.Location = new Point((this.ClientSize.Width - lblTitle.Width) / 2, 20);
            this.Controls.Add(lblTitle);

            DataGridView grid = new DataGridView();
            grid.Location = new Point(20, 80);
            grid.Size = new Size(945, 420);
            grid.BackgroundColor = Color.FromArgb(35, 35, 35);
            grid.BorderStyle = BorderStyle.None;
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

            RoundedButton btnRegister = new RoundedButton();
            btnRegister.Text = "Зарегистрировать автомобиль";
            btnRegister.Size = new Size(230, 40);
            btnRegister.Location = new Point(ClientSize.Width - 250, 20);
            btnRegister.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRegister.BackColor = Color.FromArgb(255, 126, 0);
            btnRegister.Click += (s, e) => RegisterCar(grid);
            Controls.Add(btnRegister);

            LoadCars(grid);
        }

        private void LoadCars(DataGridView grid)
        {
            try
            {
                string query = @"
                    SELECT Автомобиль.VIN, Автомобиль.Марка, Автомобиль.Модель,
                           Автомобиль.Государственный_номер, Автомобиль.Год_выпуска,
                           Клиент.ФИО AS Владелец
                    FROM dbo.Автомобиль
                    JOIN dbo.Клиент ON Автомобиль.ID_клиента = Клиент.ID_клиента
                    ORDER BY Клиент.ФИО, Автомобиль.Марка, Автомобиль.Модель";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                {
                    DataTable cars = new DataTable();
                    adapter.Fill(cars);
                    grid.DataSource = cars;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки автомобилей: " + ex.Message);
            }
        }

        private void RegisterCar(DataGridView grid)
        {
            DataTable clients = new DataTable();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlDataAdapter adapter = new SqlDataAdapter(
                    "SELECT ID_клиента, ФИО FROM dbo.Клиент ORDER BY ФИО, ID_клиента", conn))
                {
                    adapter.Fill(clients);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки клиентов: " + ex.Message);
                return;
            }

            if (clients.Rows.Count == 0)
            {
                MessageBox.Show("Сначала зарегистрируйте клиента.");
                return;
            }

            using (Form dialog = new Form())
            {
                dialog.Text = "Регистрация автомобиля";
                dialog.ClientSize = new Size(470, 300);
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.MaximizeBox = false;
                dialog.MinimizeBox = false;
                dialog.Font = new Font("Segoe UI", 10);

                TableLayoutPanel layout = new TableLayoutPanel();
                layout.Dock = DockStyle.Fill;
                layout.Padding = new Padding(12);
                layout.ColumnCount = 2;
                layout.RowCount = 7;
                layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140));
                layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

                for (int row = 0; row < layout.RowCount; row++)
                    layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));

                ComboBox owner = new ComboBox();
                owner.DropDownStyle = ComboBoxStyle.DropDownList;
                owner.DisplayMember = "ФИО";
                owner.ValueMember = "ID_клиента";
                owner.DataSource = clients;
                owner.SelectedIndex = -1;

                TextBox vin = new TextBox { MaxLength = 17 };
                TextBox brand = new TextBox { MaxLength = 50 };
                TextBox model = new TextBox { MaxLength = 50 };
                TextBox plate = new TextBox { MaxLength = 9 };
                NumericUpDown year = new NumericUpDown
                {
                    Minimum = 1,
                    Maximum = DateTime.Today.Year,
                    Value = DateTime.Today.Year
                };

                AddCarField(layout, "Владелец", owner, 0);
                AddCarField(layout, "VIN", vin, 1);
                AddCarField(layout, "Марка", brand, 2);
                AddCarField(layout, "Модель", model, 3);
                AddCarField(layout, "Госномер", plate, 4);
                AddCarField(layout, "Год выпуска", year, 5);

                Button save = new Button { Text = "Сохранить", AutoSize = true };
                layout.Controls.Add(save, 1, 6);
                dialog.Controls.Add(layout);
                dialog.AcceptButton = save;

                save.Click += (s, e) =>
                {
                    if (owner.SelectedValue == null)
                    {
                        MessageBox.Show(dialog, "Выберите владельца автомобиля.");
                        return;
                    }

                    try
                    {
                        using (SqlConnection conn = new SqlConnection(connectionString))
                        using (SqlCommand cmd = new SqlCommand("dbo.pr_ДобавитьАвтомобиль", conn))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@vin", SqlDbType.VarChar, 50).Value = vin.Text;
                            cmd.Parameters.Add("@id_клиента", SqlDbType.Int).Value =
                                Convert.ToInt32(owner.SelectedValue);
                            cmd.Parameters.Add("@марка", SqlDbType.NVarChar, 100).Value = brand.Text;
                            cmd.Parameters.Add("@модель", SqlDbType.NVarChar, 100).Value = model.Text;
                            cmd.Parameters.Add("@госномер", SqlDbType.VarChar, 30).Value = plate.Text;
                            cmd.Parameters.Add("@год_выпуска", SqlDbType.Int).Value =
                                (int)year.Value;

                            conn.Open();
                            cmd.ExecuteNonQuery();
                        }

                        dialog.DialogResult = DialogResult.OK;
                    }
                    catch (SqlException ex)
                    {
                        string message = ex.Number == 2627 || ex.Number == 2601
                            ? "Автомобиль с таким VIN уже зарегистрирован."
                            : ex.Message;
                        MessageBox.Show(dialog, message, "Ошибка сохранения");
                    }
                };

                if (dialog.ShowDialog(this) == DialogResult.OK)
                    LoadCars(grid);
            }
        }

        private static void AddCarField(
            TableLayoutPanel layout, string title, Control input, int row)
        {
            Label label = new Label
            {
                Text = title,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };

            input.Dock = DockStyle.Fill;
            layout.Controls.Add(label, 0, row);
            layout.Controls.Add(input, 1, row);
        }
    }
}
