using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace AutoserviceDB
{
    public class FormDirectories : Form
    {
        private readonly string connectionString =
            @"Data Source=localhost\SQLEXPRESS;Initial Catalog=Vasilev;Integrated Security=True;TrustServerCertificate=True;";

        public FormDirectories()
        {
            Text = "Справочники";
            ClientSize = new Size(950, 450);
            StartPosition = FormStartPosition.CenterParent;

            TabControl tabs = new TabControl { Dock = DockStyle.Fill };
            Controls.Add(tabs);

            AddDirectory(tabs, "Поставщики", @"
                SELECT Название_компании AS [Поставщик],
                       Юридический_адрес AS [Адрес],
                       Контактный_телефон AS [Телефон],
                       Электронная_почта AS [Почта]
                FROM dbo.Поставщик
                ORDER BY Название_компании;");

            AddDirectory(tabs, "Работы", @"
                SELECT Название AS [Работа],
                       Стоимость,
                       Нормативное_время AS [Нормативное время],
                       Описание
                FROM dbo.Работа
                ORDER BY Название;");

            AddDirectory(tabs, "Материалы", @"
                SELECT Материал.Название AS [Материал],
                       Материал.Количество_на_складе AS [Остаток],
                       Материал.Единица_измерения AS [Ед. изм.],
                       Материал.Цена_за_единицу AS [Цена за единицу],
                       Поставщик.Название_компании AS [Поставщик]
                FROM dbo.Материал
                JOIN dbo.Поставщик
                    ON Поставщик.ID_поставщика = Материал.ID_поставщика
                ORDER BY Материал.Название;");
        }

        private void AddDirectory(TabControl tabs, string title, string query)
        {
            TabPage page = new TabPage(title);
            DataGridView grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            page.Controls.Add(grid);
            tabs.TabPages.Add(page);

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                {
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    grid.DataSource = table;
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, ex.Message, $"Не удалось открыть «{title}»");
            }
        }
    }
}