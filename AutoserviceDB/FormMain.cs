using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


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
            this.Size = new Size(500, 700); // Увеличили высоту (у админа много кнопок)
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
                if (jobTitle == "директор")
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