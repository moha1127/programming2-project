using System;
using System.Text;
using Microsoft.Data.SqlClient;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        string connectionString =
            @"Server=localhost\SQLEXPRESS01;Database=UniversityParkingDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";

        string query = "SELECT StudentID, FullName, GPA FROM dbo.Students";

        try
        {
            using var connection = new SqlConnection(connectionString);
            connection.Open();

            using var command = new SqlCommand(query, connection);
            using var reader = command.ExecuteReader();

            Console.WriteLine("Student ID | Full Name | GPA");

            while (reader.Read())
            {
                string id = reader.GetString(0);
                string name = reader.GetString(1);
                decimal gpa = reader.GetDecimal(2);

                Console.WriteLine($"{id} | {name} | {gpa:F2}");
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine("Database error: " + ex.Message);
        }
    }
}