using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace AutoserviceDB
{
    public class FormEmployees : Form
    {
        private readonly string connectionString =
            @"Data Source=localhost\SQLEXPRESS;Initial Catalog=Vasilev;Integrated Security=True;TrustServerCertificate=True;";

        private readonly DataGridView grid;

        public FormEmployees()
        {
            Text = "Сотрудники";
            ClientSize = new Size(950, 450);
            StartPosition = FormStartPosition.CenterParent;

            RoundedButton hire = new RoundedButton
            {
                Text = "Принять сотрудника",
                Location = new Point(20, 15),
                Size = new Size(200, 36),
                BackColor = Color.FromArgb(255, 126, 0)
            };
            hire.Click += (s, e) => HireEmployee();

            grid = new DataGridView
            {
                Location = new Point(20, 65),
                Size = new Size(910, 365),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                         AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            Controls.Add(hire);
            Controls.Add(grid);
            LoadEmployees();
        }

        private void LoadEmployees()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlDataAdapter adapter = new SqlDataAdapter(@"
                    SELECT ID_сотрудника AS [ID], ФИО, Должность,
                           Дата_приема AS [Дата приёма], Стаж,
                           Номер_телефона AS [Телефон],
                           Электронная_почта AS [Почта]
                    FROM dbo.Сотрудник
                    ORDER BY ФИО, ID_сотрудника;", conn))
                {
                    DataTable employees = new DataTable();
                    adapter.Fill(employees);
                    grid.DataSource = employees;
                    grid.Columns["Дата приёма"].DefaultCellStyle.Format = "dd.MM.yyyy";
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, ex.Message, "Не удалось загрузить сотрудников");
            }
        }

        private void HireEmployee()
        {
            using (Form dialog = new Form())
            {
                dialog.Text = "Приём сотрудника";
                dialog.ClientSize = new Size(490, 375);
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.MaximizeBox = false;
                dialog.MinimizeBox = false;

                TableLayoutPanel fields = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    Padding = new Padding(12),
                    ColumnCount = 2,
                    RowCount = 9
                };

                fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 165));
                fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

                for (int row = 0; row < fields.RowCount; row++)
                    fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));

                TextBox name = new TextBox { MaxLength = 100 };

                ComboBox position = new ComboBox
                {
                    DropDownStyle = ComboBoxStyle.DropDownList
                };
                position.Items.AddRange(new string[]
                {
                    "автомеханик", "мастер-приемщик", "диагност", "электрик",
                    "сварщик", "директор", "бухгалтер"
                });
                position.SelectedIndex = 0;

                DateTimePicker birth = new DateTimePicker
                {
                    Format = DateTimePickerFormat.Short,
                    MaxDate = DateTime.Today,
                    Value = DateTime.Today.AddYears(-18)
                };

                DateTimePicker hired = new DateTimePicker
                {
                    Format = DateTimePickerFormat.Short,
                    MaxDate = DateTime.Today,
                    Value = DateTime.Today
                };

                NumericUpDown experience = new NumericUpDown
                {
                    Minimum = 0,
                    Maximum = int.MaxValue
                };

                TextBox phone = new TextBox { MaxLength = 11 };
                TextBox email = new TextBox { MaxLength = 100 };
                TextBox password = new TextBox
                {
                    MaxLength = 20,
                    UseSystemPasswordChar = true
                };

                AddField(fields, "ФИО", name, 0);
                AddField(fields, "Должность", position, 1);
                AddField(fields, "Дата рождения", birth, 2);
                AddField(fields, "Дата приёма", hired, 3);
                AddField(fields, "Стаж, лет", experience, 4);
                AddField(fields, "Телефон, 11 цифр", phone, 5);
                AddField(fields, "Электронная почта", email, 6);
                AddField(fields, "Пароль для входа", password, 7);

                Button save = new Button { Text = "Сохранить", AutoSize = true };
                fields.Controls.Add(save, 1, 8);
                dialog.Controls.Add(fields);
                dialog.AcceptButton = save;

                save.Click += (s, e) =>
                {
                    try
                    {
                        using (SqlConnection conn = new SqlConnection(connectionString))
                        using (SqlCommand cmd = new SqlCommand(
                            "dbo.pr_ДобавитьСотрудника", conn))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@фио", SqlDbType.NVarChar, 100).Value = name.Text.Trim();
                            cmd.Parameters.Add("@должность", SqlDbType.NVarChar, 50).Value = position.Text;
                            cmd.Parameters.Add("@дата_рождения", SqlDbType.Date).Value = birth.Value.Date;
                            cmd.Parameters.Add("@дата_приема", SqlDbType.Date).Value = hired.Value.Date;
                            cmd.Parameters.Add("@стаж", SqlDbType.Int).Value = (int)experience.Value;
                            cmd.Parameters.Add("@телефон", SqlDbType.VarChar, 12).Value = phone.Text.Trim();
                            cmd.Parameters.Add("@почта", SqlDbType.NVarChar, 100).Value = email.Text.Trim();
                            cmd.Parameters.Add("@пароль", SqlDbType.NVarChar, 20).Value = password.Text;

                            conn.Open();
                            cmd.ExecuteScalar();
                        }

                        dialog.DialogResult = DialogResult.OK;
                    }
                    catch (SqlException ex)
                    {
                        string message = ex.Number == 2601 || ex.Number == 2627
                            ? "Сотрудник с таким телефоном или почтой уже есть."
                            : ex.Message;

                        MessageBox.Show(dialog, message, "Не удалось принять сотрудника");
                    }
                };

                if (dialog.ShowDialog(this) == DialogResult.OK)
                    LoadEmployees();
            }
        }

        private static void AddField(
            TableLayoutPanel fields, string text, Control input, int row)
        {
            Label label = new Label
            {
                Text = text,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };

            input.Dock = DockStyle.Fill;
            fields.Controls.Add(label, 0, row);
            fields.Controls.Add(input, 1, row);
        }
    }
}
