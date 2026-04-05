using System;
using System.Data.SqlClient;

namespace StatisticsApp
{
    class Program
    {
        static string connectionString = "Server=.;Database=YourDatabase;Trusted_Connection=True;";

        static void Main()
        {
            ShowMenu();
        }

        static void ShowMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("МЕНЮ:");
                Console.WriteLine("1. Показати кількість записів у таблицях");
                Console.WriteLine("2. Статистика продажів");
                Console.WriteLine("3. Статистика фірм");
                Console.WriteLine("4. Повна статистика (п.6)");
                Console.WriteLine("0. Вихід");
                Console.Write("\nОберіть пункт: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": ShowTableCounts(); break;
                    case "2": ShowSalesStats(); break;
                    case "3": ShowFirmsStats(); break;
                    case "4": ShowFullStatistics(); break;
                    case "0": return;
                }

                Console.WriteLine("\nНатисніть будь-яку клавішу...");
                Console.ReadKey();
            }
        }

        static void ShowTableCounts()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
                    SELECT 'Firms' AS TableName, COUNT(*) AS RecordCount FROM Firms
                    UNION ALL
                    SELECT 'Employees', COUNT(*) FROM Employees
                    UNION ALL
                    SELECT 'Sales', COUNT(*) FROM Sales
                    UNION ALL
                    SELECT 'SaleItems', COUNT(*) FROM SaleItems
                    UNION ALL
                    SELECT 'Products', COUNT(*) FROM Products";

                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                Console.WriteLine("\n📊 Кількість записів у таблицях:");
                Console.WriteLine(new string('-', 40));
                while (reader.Read())
                {
                    Console.WriteLine($"{reader["TableName"],-15} : {reader["RecordCount"]}");
                }
                reader.Close();
            }
        }

        static void ShowSalesStats()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
                    SELECT 
                        MIN(SaleDate) AS FirstSale,
                        MAX(SaleDate) AS LastSale,
                        MIN(TotalAmount) AS MinCheck,
                        MAX(TotalAmount) AS MaxCheck,
                        AVG(TotalAmount) AS AvgCheck,
                        (SELECT MAX(ItemCount) FROM 
                            (SELECT SaleId, COUNT(*) AS ItemCount 
                             FROM SaleItems GROUP BY SaleId) AS Counts) AS MaxItemsInCheck
                    FROM Sales";

                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                Console.WriteLine("\n📈 Статистика продажів:");
                Console.WriteLine(new string('-', 50));
                if (reader.Read())
                {
                    Console.WriteLine($"Перший продаж   : {(reader["FirstSale"] != DBNull.Value ? reader["FirstSale"] : "немає даних")}");
                    Console.WriteLine($"Останній продаж  : {(reader["LastSale"] != DBNull.Value ? reader["LastSale"] : "немає даних")}");
                    Console.WriteLine($"Мін. сума чека   : {reader["MinCheck"],10:C}");
                    Console.WriteLine($"Макс. сума чека  : {reader["MaxCheck"],10:C}");
                    Console.WriteLine($"Серед. сума чека : {reader["AvgCheck"],10:C}");
                    Console.WriteLine($"Макс. товарів у чеку: {reader["MaxItemsInCheck"]}");
                }
                reader.Close();
            }
        }

        static void ShowFirmsStats()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
                    SELECT 
                        MIN(EmployeeCount) AS MinEmployees,
                        MAX(EmployeeCount) AS MaxEmployees
                    FROM 
                    (
                        SELECT f.Id, COUNT(e.Id) AS EmployeeCount
                        FROM Firms f
                        LEFT JOIN Employees e ON f.Id = e.FirmId
                        GROUP BY f.Id
                    ) AS FirmEmployees";

                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                Console.WriteLine("\n🏢 Статистика фірм:");
                Console.WriteLine(new string('-', 40));
                if (reader.Read())
                {
                    Console.WriteLine($"Мін. співробітників у фірмі: {reader["MinEmployees"]}");
                    Console.WriteLine($"Макс. співробітників у фірмі: {reader["MaxEmployees"]}");
                }
                reader.Close();
            }
        }

        static void ShowFullStatistics()
        {
            ShowTableCounts();
            ShowSalesStats();
            ShowFirmsStats();
        }
    }
}