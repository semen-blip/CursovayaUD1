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
    public partial class FormMain : Form
    {
        private string userRole;
        private int userId;
        private string userName;
        private string jobTitle;

        public FormMain(string role, int id, string name, string title = "")
        {
            InitializeComponent();
            this.userRole = role;
            this.userId = id;
            this.userName = name;
            this.jobTitle = title;

            this.Text = $"Автосервис - {role}: {name}";
            this.Size = new Size(500, 700); 
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(25, 25, 25);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Label lblTitle = new Label();
            lblTitle.Text = $"Добро пожаловать,\n{userName}!";
            lblTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(255, 126, 0);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Size = new Size(480, 90);
            lblTitle.Location = new Point((this.ClientSize.Width - lblTitle.Width) / 2, 30);
            this.Controls.Add(lblTitle);

            int startY = 140;

            if (userRole == "Сотрудник")
            {
                if (jobTitle == "директор" || jobTitle == "мастер-приемщик")
                {
                    // --- МЕНЮ АДМИНИСТРАТОРА (ДИРЕКТОРА) ---
                    Button btnNewOrder = CreateStyledButton("Оформить новый Заказ", startY);
                    btnNewOrder.Click += (s, e) => new FormNewOrder().Show();
                    this.Controls.Add(btnNewOrder);

                    Button btnOrders = CreateStyledButton("Управление Заказ-нарядами", startY + 70);
                    btnOrders.Click += (s, e) => new FormManageOrders(true).Show(); // true = права админа
                    this.Controls.Add(btnOrders);

                    Button btnPurchases = CreateStyledButton("Управление Закупками", startY + 140);
                    btnPurchases.Click += (s, e) => new FormManagePurchases().Show();
                    this.Controls.Add(btnPurchases);

                    Button btnClients = CreateStyledButton("Справочник Клиентов", startY + 210);
                    btnClients.Click += (s, e) => new FormClients("Сотрудник").Show();
                    this.Controls.Add(btnClients);

                    Button btnCars = CreateStyledButton("Справочник Автомобилей", startY + 280);
                    btnCars.Click += (s, e) => new FormCars().Show();
                    this.Controls.Add(btnCars);
                    if (jobTitle == "директор")
                    {
                        Button btnReport = CreateStyledButton("Сводка по заказам", startY + 350);
                        btnReport.Width = 155;
                        btnReport.Click += (s, e) => ShowOrderReport();
                        this.Controls.Add(btnReport);

                        Button btnEmployees = CreateStyledButton("Сотрудники", startY + 350);
                        btnEmployees.Width = 155;
                        btnEmployees.Left = btnReport.Left + 165;
                        btnEmployees.Click += (s, e) =>
                        {
                            using (FormEmployees form = new FormEmployees())
                                form.ShowDialog(this);
                        };
                        this.Controls.Add(btnEmployees);
                        this.Height += 60;

                        Button btnDirectories = CreateStyledButton("Справочники", startY + 420);
                        btnDirectories.Click += (s, e) =>
                        {
                            using (FormDirectories form = new FormDirectories())
                                form.ShowDialog(this);
                        };
                        this.Controls.Add(btnDirectories);
                    }
                }
                else
                {
                    // --- МЕНЮ АВТОМЕХАНИКА ---
                    Button btnTasks = CreateStyledButton("Мои задачи", startY);
                    btnTasks.Click += (s, e) => new FormEmployeeTasks(userId).Show();
                    this.Controls.Add(btnTasks);

                    Button btnOrders = CreateStyledButton("Заказ-наряды (Просмотр)", startY + 70);
                    btnOrders.Click += (s, e) => new FormManageOrders(false).Show(); // false = без прав закрытия
                    this.Controls.Add(btnOrders);
                }
            }
            else
            {
                // --- МЕНЮ КЛИЕНТА ---
                Button btnMyOrders = CreateStyledButton("Мои автомобили и заказы", startY);
                btnMyOrders.Click += (s, e) => new FormClientOrders(userId).Show();
                this.Controls.Add(btnMyOrders);
            }

            // Кнопка Выйти (всегда внизу)
            RoundedButton btnLogout = new RoundedButton();
            btnLogout.Text = "Выйти (Сменить пользователя)";
            btnLogout.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnLogout.BackColor = Color.FromArgb(60, 60, 60);
            btnLogout.Size = new Size(320, 50);
            btnLogout.Location = new Point((this.ClientSize.Width - btnLogout.Width) / 2, this.ClientSize.Height - 90);
            btnLogout.Click += (s, e) => { new FormLogin().Show(); this.Close(); };
            this.Controls.Add(btnLogout);
        }

        private void ShowOrderReport()
        {
            using (Form dialog = new Form())
            {
                dialog.Text = "Сводка по заказам";
                dialog.ClientSize = new Size(600, 355);
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.MaximizeBox = false;
                dialog.MinimizeBox = false;

                Label fromLabel = new Label
                {
                    Text = "Дата создания с",
                    AutoSize = true,
                    Location = new Point(20, 15)
                };

                Label toLabel = new Label
                {
                    Text = "По",
                    AutoSize = true,
                    Location = new Point(200, 15)
                };

                DateTimePicker fromDate = new DateTimePicker
                {
                    Format = DateTimePickerFormat.Short,
                    Location = new Point(20, 38),
                    Width = 150,
                    Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1)
                };

                DateTimePicker toDate = new DateTimePicker
                {
                    Format = DateTimePickerFormat.Short,
                    Location = new Point(200, 38),
                    Width = 150,
                    Value = DateTime.Today
                };

                Button show = new Button
                {
                    Text = "Показать сводку",
                    Location = new Point(420, 33),
                    Size = new Size(160, 30)
                };

                DataGridView report = new DataGridView
                {
                    Location = new Point(20, 85),
                    Size = new Size(560, 250),
                    ReadOnly = true,
                    AllowUserToAddRows = false,
                    RowHeadersVisible = false,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                };

                report.Columns.Add("Показатель", "Показатель");
                report.Columns.Add("Значение", "Значение");
                report.Columns["Показатель"].FillWeight = 180;

                show.Click += (s, e) =>
                    LoadOrderReport(report, fromDate.Value.Date, toDate.Value.Date);

                dialog.Controls.AddRange(new Control[]
                {
            fromLabel, toLabel, fromDate, toDate, show, report
                });

                dialog.AcceptButton = show;
                dialog.ShowDialog(this);
            }
        }

        private void LoadOrderReport(DataGridView report, DateTime fromDate, DateTime toDate)
        {
            if (fromDate > toDate)
            {
                MessageBox.Show("Начальная дата должна быть раньше конечной или совпадать с ней.");
                return;
            }

            string connectionString =
                @"Data Source=localhost\SQLEXPRESS;Initial Catalog=Vasilev;Integrated Security=True;TrustServerCertificate=True;";

            report.Rows.Clear();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("dbo.pr_СводкаПоЗаказам", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@дата_с", SqlDbType.Date).Value = fromDate;
                    cmd.Parameters.Add("@дата_по", SqlDbType.Date).Value = toDate;

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                            return;

                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            string name = reader.GetName(i);
                            string value = name == "Стоимость закрытых заказов"
                                ? $"{reader.GetDecimal(i):N2} ₽"
                                : Convert.ToString(reader.GetValue(i));

                            report.Rows.Add(name, value);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Не удалось сформировать сводку");
            }
        }

        private Button CreateStyledButton(string text, int y)
        {
            RoundedButton btn = new RoundedButton();
            btn.Text = text;
            btn.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btn.BackColor = Color.FromArgb(255, 126, 0);
            btn.Size = new Size(320, 50);
            btn.Location = new Point((this.ClientSize.Width - btn.Width) / 2, y);
            return btn;
        }
    }
}