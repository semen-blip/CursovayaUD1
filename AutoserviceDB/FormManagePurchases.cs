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
            RoundedButton btnCreate = new RoundedButton();
            btnCreate.Text = "Создать закупку";
            btnCreate.Size = new Size(180, 35);
            btnCreate.Location = new Point(290, 70);
            btnCreate.Click += (s, e) => CreatePurchase();
            this.Controls.Add(btnCreate);

            grid = new DataGridView();
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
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

        private void CreatePurchase()
        {
            DataTable suppliers = new DataTable();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlDataAdapter adapter = new SqlDataAdapter(@"
            SELECT ID_поставщика, Название_компании
            FROM dbo.Поставщик
            ORDER BY Название_компании;", conn))
                {
                    adapter.Fill(suppliers);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Не удалось загрузить поставщиков");
                return;
            }

            if (suppliers.Rows.Count == 0)
            {
                MessageBox.Show("Добавьте поставщика перед созданием закупки.");
                return;
            }

            using (Form dialog = new Form())
            {
                dialog.Text = "Создание закупки";
                dialog.ClientSize = new Size(640, 450);
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.MaximizeBox = false;
                dialog.MinimizeBox = false;

                Label supplierLabel = new Label
                {
                    Text = "Поставщик",
                    AutoSize = true,
                    Location = new Point(20, 17)
                };

                ComboBox supplier = new ComboBox
                {
                    Location = new Point(20, 40),
                    Width = 360,
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    DisplayMember = "Название_компании",
                    ValueMember = "ID_поставщика"
                };

                Label dateLabel = new Label
                {
                    Text = "Срок поставки",
                    AutoSize = true,
                    Location = new Point(430, 17)
                };

                DateTimePicker delivery = new DateTimePicker
                {
                    Location = new Point(430, 40),
                    Width = 190,
                    Format = DateTimePickerFormat.Short,
                    MinDate = DateTime.Today.AddDays(1),
                    Value = DateTime.Today.AddDays(1)
                };

                Label hint = new Label
                {
                    Text = "Укажите количество напротив нужных материалов.",
                    AutoSize = true,
                    Location = new Point(20, 80)
                };

                DataGridView materials = new DataGridView
                {
                    Location = new Point(20, 105),
                    Size = new Size(600, 280),
                    AllowUserToAddRows = false,
                    AllowUserToDeleteRows = false,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                    EditMode = DataGridViewEditMode.EditOnEnter,
                    RowHeadersVisible = false
                };

                materials.Columns.Add("ID_материала", "ID");
                materials.Columns.Add("Название", "Материал");
                materials.Columns.Add("Единица_измерения", "Ед. изм.");
                materials.Columns.Add("Количество", "Количество");

                materials.Columns["ID_материала"].Visible = false;
                materials.Columns["Название"].ReadOnly = true;
                materials.Columns["Единица_измерения"].ReadOnly = true;
                materials.Columns["Название"].FillWeight = 200;

                Button save = new Button
                {
                    Text = "Сохранить закупку",
                    Location = new Point(450, 400),
                    Size = new Size(170, 32),
                    Enabled = false
                };

                Action refreshMaterials = () =>
                {
                    if (supplier.SelectedValue is int supplierId)
                        LoadPurchaseMaterials(materials, supplierId);
                    else
                        materials.Rows.Clear();

                    save.Enabled = materials.Rows.Count > 0;
                    hint.Text = materials.Rows.Count > 0
                        ? "Укажите количество напротив нужных материалов."
                        : "Список материалов выбранного поставщика пуст.";
                };

                dialog.Shown += (s, e) => refreshMaterials();
                supplier.SelectionChangeCommitted += (s, e) => refreshMaterials();

                save.Click += (s, e) =>
                {
                    if (supplier.SelectedValue is int supplierId)
                        SavePurchase(dialog, materials, supplierId, delivery.Value.Date);
                };

                dialog.Controls.AddRange(new Control[]
                {
            supplierLabel, supplier, dateLabel, delivery, hint, materials, save
                });

                supplier.DataSource = suppliers;

                if (dialog.ShowDialog(this) == DialogResult.OK)
                    LoadData();
            }
        }

        private void LoadPurchaseMaterials(DataGridView materials, int supplierId)
        {
            materials.Rows.Clear();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(@"
            SELECT ID_материала, Название, Единица_измерения
            FROM dbo.Материал
            WHERE ID_поставщика = @id
            ORDER BY Название, ID_материала;", conn))
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = supplierId;
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                            materials.Rows.Add(reader.GetInt32(0), reader.GetString(1), reader.GetString(2));
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Не удалось загрузить материалы");
            }
        }

        private void SavePurchase(Form dialog, DataGridView materials, int supplierId, DateTime deliveryDate)
        {
            if (!materials.EndEdit())
                return;

            DataTable positions = new DataTable();
            positions.Columns.Add("ID_материала", typeof(int));
            positions.Columns.Add("Количество", typeof(decimal));

            foreach (DataGridViewRow row in materials.Rows)
            {
                string input = Convert.ToString(row.Cells["Количество"].Value).Trim();

                if (input.Length == 0)
                    continue;

                decimal quantity;
                if (!decimal.TryParse(input, out quantity) || quantity <= 0 ||
                    quantity > 999999999999999.999m || decimal.Round(quantity, 3) != quantity)
                {
                    string materialName = Convert.ToString(row.Cells["Название"].Value);
                    MessageBox.Show(dialog,
                        $"Укажите положительное количество для «{materialName}» с точностью до трёх знаков после запятой.");
                    return;
                }

                positions.Rows.Add(Convert.ToInt32(row.Cells["ID_материала"].Value), quantity);
            }

            if (positions.Rows.Count == 0)
            {
                MessageBox.Show(dialog, "Укажите количество хотя бы для одного материала.");
                return;
            }

            try
            {
                int purchaseId;

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("dbo.pr_СоздатьЗакупку", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@id_поставщика", SqlDbType.Int).Value = supplierId;
                    cmd.Parameters.Add("@срок_поставки", SqlDbType.Date).Value = deliveryDate;

                    SqlParameter items = cmd.Parameters.Add("@позиции", SqlDbType.Structured);
                    items.TypeName = "dbo.ПозицииЗакупки";
                    items.Value = positions;

                    conn.Open();
                    purchaseId = Convert.ToInt32(cmd.ExecuteScalar());
                }

                MessageBox.Show(dialog, $"Закупка №{purchaseId} оформлена.");
                dialog.DialogResult = DialogResult.OK;
            }
            catch (SqlException ex)
            {
                MessageBox.Show(dialog, ex.Message, "Не удалось сохранить закупку");
            }
        }
        private void MarkAsDelivered()
        {
            if (grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите закупку в таблице.");
                return;
            }

            int purchaseId = Convert.ToInt32(
                grid.SelectedRows[0].Cells["Номер_закупки"].Value);

            int updated;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(@"
            UPDATE dbo.Закупка
            SET Статус_поставки = N'Поставлена'
            WHERE Номер_закупки = @id
              AND Статус_поставки = N'Оформлена';", conn))
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = purchaseId;

                    conn.Open();
                    updated = cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Не удалось принять закупку");
                return;
            }

            MessageBox.Show(updated == 0
                ? "Закупка уже принята или больше недоступна."
                : "Поставка принята. Остатки на складе обновлены.");

            LoadData();
        }
    }
}
