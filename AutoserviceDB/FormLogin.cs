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
using System.Drawing.Drawing2D; // Подключаем для гладких углов
using System.Drawing.Text;


namespace AutoserviceDB
{
    public partial class FormLogin : Form
    {
        string connectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=Vasilev;Integrated Security=True;TrustServerCertificate=True;";

        // 1. ОБЪЯВЛЕНИЕ ПЕРЕМЕННЫХ
        ComboBox cmbUsers;
        TextBox txtPassword; 
        RoundedButton btnRoleEmployee;
        RoundedButton btnRoleClient;
        RoundedButton btnLogin;
        bool isEmployee = true;

        public FormLogin()
        {
            InitializeComponent();
            this.Text = "Автосервис - Вход";
            this.Size = new Size(450, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(25, 25, 25);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Label lblTitle = new Label();
            lblTitle.Text = "ВХОД В СИСТЕМУ";
            lblTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(255, 126, 0);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Size = new Size(400, 50);
            lblTitle.Location = new Point((this.ClientSize.Width - lblTitle.Width) / 2, 40);
            this.Controls.Add(lblTitle);

            btnRoleEmployee = new RoundedButton();
            btnRoleEmployee.Text = "Сотрудник";
            btnRoleEmployee.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnRoleEmployee.Size = new Size(150, 45);
            btnRoleEmployee.Location = new Point(60, 120);
            btnRoleEmployee.Click += (s, e) => SetRole(true);
            this.Controls.Add(btnRoleEmployee);

            btnRoleClient = new RoundedButton();
            btnRoleClient.Text = "Клиент";
            btnRoleClient.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnRoleClient.Size = new Size(150, 45);
            btnRoleClient.Location = new Point(240, 120);
            btnRoleClient.Click += (s, e) => SetRole(false);
            this.Controls.Add(btnRoleClient);

            cmbUsers = new ComboBox();
            cmbUsers.Location = new Point(60, 200);
            cmbUsers.Size = new Size(330, 35);
            cmbUsers.Font = new Font("Segoe UI", 12);
            cmbUsers.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUsers.FlatStyle = FlatStyle.Flat;
            cmbUsers.BackColor = Color.FromArgb(45, 45, 45);
            cmbUsers.ForeColor = Color.White;
            this.Controls.Add(cmbUsers);

            // 2. СОЗДАНИЕ ПОЛЯ ПАРОЛЯ
            txtPassword = new TextBox(); // <--- ВОТ ОНО
            txtPassword.Location = new Point(60, 250);
            txtPassword.Size = new Size(330, 35);
            txtPassword.Font = new Font("Segoe UI", 12);
            txtPassword.PasswordChar = '*';
            txtPassword.BackColor = Color.FromArgb(45, 45, 45);
            txtPassword.ForeColor = Color.White;
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(txtPassword);

            btnLogin = new RoundedButton();
            btnLogin.Text = "ВОЙТИ В СИСТЕМУ";
            btnLogin.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnLogin.Size = new Size(330, 55);
            btnLogin.Location = new Point(60, 320);
            btnLogin.Click += BtnLogin_Click;
            this.Controls.Add(btnLogin);

            SetRole(true);
        }

        private void SetRole(bool employee)
        {
            isEmployee = employee;

            if (isEmployee)
            {
                btnRoleEmployee.BackColor = Color.FromArgb(255, 126, 0);
                btnRoleEmployee.ForeColor = Color.White;
                btnRoleClient.BackColor = Color.FromArgb(45, 45, 45);
                btnRoleClient.ForeColor = Color.LightGray;
                txtPassword.Enabled = true;
            }
            else
            {
                btnRoleClient.BackColor = Color.FromArgb(255, 126, 0);
                btnRoleClient.ForeColor = Color.White;
                btnRoleEmployee.BackColor = Color.FromArgb(45, 45, 45);
                btnRoleEmployee.ForeColor = Color.LightGray;
                txtPassword.Enabled = false;
                txtPassword.Text = "";
            }

            btnRoleEmployee.Invalidate();
            btnRoleClient.Invalidate();

            LoadUsers();
        }

        private void LoadUsers()
        {
            string query = isEmployee ? "SELECT ID_сотрудника, ФИО FROM Сотрудник" : "SELECT ID_клиента, ФИО FROM Клиент";
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    cmbUsers.DataSource = dt;
                    cmbUsers.DisplayMember = "ФИО";
                    cmbUsers.ValueMember = isEmployee ? "ID_сотрудника" : "ID_клиента";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки пользователей: " + ex.Message);
            }
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (cmbUsers.SelectedValue == null) return;

            int userId = (int)cmbUsers.SelectedValue;
            string userName = cmbUsers.Text;
            string role = isEmployee ? "Сотрудник" : "Клиент";
            string jobTitle = "";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    if (isEmployee)
                    {
                        string query = "SELECT Должность FROM Сотрудник WHERE ID_сотрудника = @id AND Пароль = @pass";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@id", userId);
                        cmd.Parameters.AddWithValue("@pass", txtPassword.Text);

                        object result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            jobTitle = result.ToString();
                        }
                        else
                        {
                            MessageBox.Show("Неверный пароль! Попробуйте еще раз.", "Ошибка доступа", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    FormMain mainForm = new FormMain(role, userId, userName, jobTitle);
                    mainForm.Show();
                    this.Hide();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
    }
}