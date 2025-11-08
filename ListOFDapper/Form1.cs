using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Dapper;

namespace ListOFDapper
{
    public partial class Form1 : Form
    {

        private SqlConnection connection;
        private string connectionString;
        public Form1()
        {
            connectionString = ConfigurationManager.ConnectionStrings["ListOFDapper.Properties.Settings.stringBD"].ConnectionString;
            InitializeComponent();
        }

        private void vivodInformation_Click(object sender, EventArgs e)
        {
            string query = "SELECT * FROM List";
            ShowQueryResults(query);
        }

        private void disconect_Click(object sender, EventArgs e)
        {
            if (connection != null && connection.State == ConnectionState.Open)
            {
                connection.Close();
                MessageBox.Show("Подключение закрыто.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Нет активного соединения.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void connect_Click(object sender, EventArgs e)
        {
            try
            {
                connection = new SqlConnection(connectionString);
                connection.Open();
                MessageBox.Show("Подключено успешно.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private async void ShowQueryResults(string query)
        {
            if (connection == null || connection.State != ConnectionState.Open)
            {
                MessageBox.Show("Сначала установите соединение.", "Предупреждение");
                return;
            }

            try
            {
                var dt = new DataTable();

                var result = await connection.QueryAsync(query);

                MessageBox.Show($"Результатов: {result.Count()}", "Отладка");

                if (!result.Any())
                {
                    dataGridView1.DataSource = dt;
                    return;
                }

                var firstRow = (IDictionary<string, object>)result.First();
                foreach (var kvp in firstRow)
                {
                    dt.Columns.Add(kvp.Key);
                }

                foreach (var row in result)
                {
                    var dict = (IDictionary<string, object>)row;
                    var dataRow = dt.NewRow();
                    foreach (var kvp in dict)
                    {
                        dataRow[kvp.Key] = kvp.Value ?? DBNull.Value;
                    }
                    dt.Rows.Add(dataRow);
                }

                dataGridView1.DataSource = dt;
                MessageBox.Show("Данные загружены");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void Imail_Click(object sender, EventArgs e)
        {
            string query = "SELECT Email FROM List";
            ShowQueryResults(query);
        }

        private void List_Click(object sender, EventArgs e)
        {
            string query = "SELECT Section FROM List";
            ShowQueryResults(query);
        }

        private void Auksion_Click(object sender, EventArgs e)
        {
            string query = "SELECT AuksionTovar FROM List";
            ShowQueryResults(query);
        }

        private void City_Click(object sender, EventArgs e)
        {
            string query = "SELECT City FROM List";
            ShowQueryResults(query);
        }

        private void Country_Click(object sender, EventArgs e)
        {
            string query = "SELECT Country FROM List";
            ShowQueryResults(query);
        }

        private void OpredCity_Click(object sender, EventArgs e)
        {
            string query = "SELECT City,LastName FROM List WHERE City='Novgorod'";
            ShowQueryResults(query);
        }

        private void opredCountry_Click(object sender, EventArgs e)
        {
            string query = "SELECT Country,LastName FROM List WHERE Country='Russia'";
            ShowQueryResults(query);
        }

        private void acsiiCountry_Click(object sender, EventArgs e)
        {
            string query = "SELECT Country,Acsia FROM List WHERE Country='Russia'";
            ShowQueryResults(query);
        }

        private void PokVCity_Click(object sender, EventArgs e)
        {
            string query = @"
            SELECT City, COUNT(*) AS NumberOfBuyers
            FROM List
            GROUP BY City";

            ShowQueryResults(query);
        }

        private void VCountry_Click(object sender, EventArgs e)
        {
            string query = @"
            SELECT Country, COUNT(*) AS CountOfCustomers
            FROM List
            GROUP BY Country";

            ShowQueryResults(query);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string query = @"
            SELECT Country, COUNT(DISTINCT City) AS NumberOfCities
            FROM List
            GROUP BY Country";

            ShowQueryResults(query);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string query = @"
            SELECT AVG(NumberOfCities) AS AverageCitiesPerCountry
            FROM (
                SELECT COUNT(DISTINCT City) AS NumberOfCities
                FROM List
                GROUP BY Country
            ) AS Subquery";

            ShowQueryResults(query);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string query = @"
            SELECT Section
            FROM List
            WHERE Country = 'Russia' AND LastName = 'Михалыя'";

            ShowQueryResults(query);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string query = @"
                SELECT AuksionTovar
                FROM List
                WHERE Section = 'мобилки' AND StartOfShares = '2010-09-21' AND EndOfShares = '2011-12-31'";

            ShowQueryResults(query);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string query = @"
                SELECT AuksionTovar
                FROM List
                WHERE LastName = 'Михалыя'";

            ShowQueryResults(query);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string query = @"
                SELECT TOP 3 Country, COUNT(*) AS NumberOfBuyers
                FROM List
                GROUP BY Country
                ORDER BY NumberOfBuyers DESC";

            ShowQueryResults(query);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            string query = @"
                SELECT TOP 1 Country, COUNT(*) AS NumberOfBuyers
                FROM List
                GROUP BY Country
                ORDER BY NumberOfBuyers DESC";

            ShowQueryResults(query);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            string query = @"
                SELECT TOP 3 City, COUNT(*) AS NumberOfBuyers
                FROM List
                GROUP BY City
                ORDER BY NumberOfBuyers DESC";

            ShowQueryResults(query);
        }

        private void button9_Click(object sender, EventArgs e)
        {
            string query = @"
                SELECT TOP 1 City, COUNT(*) AS NumberOfBuyers
                FROM List
                GROUP BY City
                ORDER BY NumberOfBuyers DESC";

            ShowQueryResults(query);
        }

        private void vstavka_Click(object sender, EventArgs e)
        {
            string input = textBox1.Text;
            string[] fields = input.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

            if (fields.Length != 15)
            {
                MessageBox.Show("Пожалуйста, введите все 15 полей через запятую: ID и 14 остальных");
                return;
            }

            string idStr = fields[0].Trim();
            int id;
            if (!int.TryParse(idStr, out id))
            {
                MessageBox.Show("Некорректный ID");
                return;
            }

            string firstname = fields[1].Trim();
            string lastname = fields[2].Trim();
            string patrName = fields[3].Trim();
            DateTime dateOfBirth = DateTime.Parse(fields[4].Trim());
            string gender = fields[5].Trim();
            string email = fields[6].Trim();
            string country = fields[7].Trim();
            string city = fields[8].Trim();
            string section = fields[9].Trim();
            string auksionTovar = fields[10].Trim();
            DateTime startOfShares = DateTime.Parse(fields[11].Trim());
            DateTime endOfShares = DateTime.Parse(fields[12].Trim());
            int acsia = int.Parse(fields[13].Trim());

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO YourTableName 
                         (ID, Firstname, Lastname, PatrName, DateOfBirth, Gender, Email, Country, City, Section, AuksionTovar, StartOfShares, EndOfShares, Acsia)
                         VALUES
                         (@ID, @Firstname, @Lastname, @PatrName, @DateOfBirth, @Gender, @Email, @Country, @City, @Section, @AuksionTovar, @StartOfShares, @EndOfShares, @Acsia)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ID", id);
                cmd.Parameters.AddWithValue("@Firstname", firstname);
                cmd.Parameters.AddWithValue("@Lastname", lastname);
                cmd.Parameters.AddWithValue("@PatrName", patrName);
                cmd.Parameters.AddWithValue("@DateOfBirth", dateOfBirth);
                cmd.Parameters.AddWithValue("@Gender", gender);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Country", country);
                cmd.Parameters.AddWithValue("@City", city);
                cmd.Parameters.AddWithValue("@Section", section);
                cmd.Parameters.AddWithValue("@AuksionTovar", auksionTovar);
                cmd.Parameters.AddWithValue("@StartOfShares", startOfShares);
                cmd.Parameters.AddWithValue("@EndOfShares", endOfShares);
                cmd.Parameters.AddWithValue("@Acsia", acsia);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private void obnova_Click(object sender, EventArgs e)
        {
            string oldName = textBox1.Text.Trim();
            if (string.IsNullOrEmpty(oldName))
            {
                MessageBox.Show("Пожалуйста, введите существующее имя для поиска");
                return;
            }

            string newName = textBox2.Text.Trim();
            if (string.IsNullOrEmpty(newName))
            {
                MessageBox.Show("Пожалуйста, введите новое имя");
                return;
            }

            
            string query = "UPDATE List SET FirstName = @newName WHERE FirstName = @oldName";

            try
            {
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@oldName", oldName);
                    cmd.Parameters.AddWithValue("@newName", newName);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                        MessageBox.Show($"Обновлено {rowsAffected} записей");
                    else
                        MessageBox.Show("Имя не найдено в таблице");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при выполнении запроса: " + ex.Message);
            }
        }

        private void delite_Click(object sender, EventArgs e)
        {
            string deleteName = textBox3.Text.Trim();

            if (string.IsNullOrEmpty(deleteName))
            {
                MessageBox.Show("Пожалуйста, введите имя покупателя для удаления");
                return;
            }
          
            string deleteQuery = "DELETE FROM List WHERE FirstName = @deleteName";

            try
            {
                using (SqlCommand cmd = new SqlCommand(deleteQuery, connection))
                {
                    cmd.Parameters.AddWithValue("@deleteName", deleteName);

                    int rowsDeleted = cmd.ExecuteNonQuery();

                    if (rowsDeleted > 0)
                        MessageBox.Show($"Удалено {rowsDeleted} покупатель(ей)");
                    else
                        MessageBox.Show("Покупатель с таким именем не найден");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при выполнении удаления: " + ex.Message);
            }
        }

        private void delContry_Click(object sender, EventArgs e)
        {
            string countryName = textBox3.Text.Trim();

            if (string.IsNullOrEmpty(countryName))
            {
                MessageBox.Show("Пожалуйста, введите название страны для удаления");
                return;
            }
          
            string deleteQuery = "DELETE FROM List WHERE Country = @countryName";

            try
            {
                using (SqlCommand cmd = new SqlCommand(deleteQuery, connection))
                {
                    cmd.Parameters.AddWithValue("@countryName", countryName);

                    int rowsDeleted = cmd.ExecuteNonQuery();

                    if (rowsDeleted > 0)
                        MessageBox.Show($"Удалено {rowsDeleted} страны(стран)");
                    else
                        MessageBox.Show("Страна с таким названием не найдена");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при выполнении удаления: " + ex.Message);
            }
        }

        private void delCity_Click(object sender, EventArgs e)
        {
            string cityName = textBox3.Text.Trim();

            if (string.IsNullOrEmpty(cityName))
            {
                MessageBox.Show("Пожалуйста, введите название города для удаления");
                return;
            }

            string deleteQuery = "DELETE FROM List WHERE City = @cityName";

            try
            {
                using (SqlCommand cmd = new SqlCommand(deleteQuery, connection))
                {
                    cmd.Parameters.AddWithValue("@cityName", cityName);

                    int rowsDeleted = cmd.ExecuteNonQuery();

                    if (rowsDeleted > 0)
                        MessageBox.Show($"Удалено {rowsDeleted} город(а)");
                    else
                        MessageBox.Show("Город с таким названием не найден");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при выполнении удаления: " + ex.Message);
            }
        }

        private void DelSection_Click(object sender, EventArgs e)
        {
            string sectionName = textBox3.Text.Trim();

            if (string.IsNullOrEmpty(sectionName))
            {
                MessageBox.Show("Пожалуйста, введите название раздела для удаления");
                return;
            }

            string deleteQuery = "DELETE FROM List WHERE Section = @sectionName";

            try
            {
                using (SqlCommand cmd = new SqlCommand(deleteQuery, connection))
                {
                    cmd.Parameters.AddWithValue("@sectionName", sectionName);

                    int rowsDeleted = cmd.ExecuteNonQuery();

                    if (rowsDeleted > 0)
                        MessageBox.Show($"Удалено {rowsDeleted} раздел(ов)");
                    else
                        MessageBox.Show("Раздел с таким названием не найден");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при выполнении удаления: " + ex.Message);
            }

        }

        private void delAuksionTovar_Click(object sender, EventArgs e)
        {
            string auksionTovarName = textBox3.Text.Trim();

            if (string.IsNullOrEmpty(auksionTovarName))
            {
                MessageBox.Show("Пожалуйста, введите название акции товара для удаления");
                return;
            }

            string deleteQuery = "DELETE FROM List WHERE AuksionTovar = @tovarName";

            try
            {
                using (SqlCommand cmd = new SqlCommand(deleteQuery, connection))
                {
                    cmd.Parameters.AddWithValue("@tovarName", auksionTovarName);

                    int rowsDeleted = cmd.ExecuteNonQuery();

                    if (rowsDeleted > 0)
                        MessageBox.Show($"Удалено {rowsDeleted} товар(ов) акции");
                    else
                        MessageBox.Show("Акционный товар с таким названием не найден");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при выполнении удаления: " + ex.Message);
            }
        }

        private void cityConcrete_Click(object sender, EventArgs e)
        {
            string Country = textBox4.Text.Trim();

            if (string.IsNullOrEmpty(Country))
            {
                MessageBox.Show("Пожалуйста, введите название страны");
                return;
            }

            string query = "SELECT City FROM List WHERE Country  = @Country";

            try
            {
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@Country", Country);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        List<string> cities = new List<string>();

                        while (reader.Read())
                        {
                            cities.Add(reader["City"].ToString());
                        }

                        if (cities.Count > 0)
                        {
                            string message = "Города в стране " + Country + ":\n" + string.Join(", ", cities);
                            MessageBox.Show(message);
                        }
                        else
                        {
                            MessageBox.Show("Города для выбранной страны не найдены");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при выполнении запроса: " + ex.Message);
            }
        }

        private void ConcretePerson_Click(object sender, EventArgs e)
        {
            string FirstName = textBox4.Text.Trim();

            if (string.IsNullOrEmpty(FirstName))
            {
                MessageBox.Show("Пожалуйста, введите имя покупателя");
                return;
            }

            
            string query = "SELECT Section FROM List WHERE FirstName = @FirstName";

            try
            {
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@FirstName", FirstName);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        List<string> sections = new List<string>();

                        while (reader.Read())
                        {
                            sections.Add(reader["Section"].ToString());
                        }

                        if (sections.Count > 0)
                        {
                            string message = "Разделы покупателя " + FirstName + ":\n" + string.Join(", ", sections);
                            MessageBox.Show(message);
                        }
                        else
                        {
                            MessageBox.Show("Для этого покупателя разделы не найдены");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при выполнении запроса: " + ex.Message);
            }
        }

        private void ConcretSection_Click(object sender, EventArgs e)
        {
            string Section = textBox4.Text.Trim();

            if (string.IsNullOrEmpty(Section))
            {
                MessageBox.Show("Пожалуйста, введите название раздела");
                return;
            }

            
            string query = "SELECT AuksionTovar FROM List WHERE Section = @Section";

            try
            {
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@Section", Section);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        List<string> products = new List<string>();

                        while (reader.Read())
                        {
                            products.Add(reader["AuksionTovar"].ToString());
                        }

                        if (products.Count > 0)
                        {
                            string message = "Акционные товары раздела " + Section + ":\n" + string.Join(", ", products);
                            MessageBox.Show(message);
                        }
                        else
                        {
                            MessageBox.Show("Товары для этого раздела не найдены");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при выполнении запроса: " + ex.Message);
            }
        }
    }
}
