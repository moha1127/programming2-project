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

        Console.Write("Enter student ID: ");
        string studentId = Console.ReadLine()?.Trim() ?? "";

        if (studentId.Length == 0 || studentId.Length > 20)
        {
            Console.WriteLine("Please enter a valid student ID.");
            return;
        }

        string query = "SELECT FullName, GPA FROM dbo.Students WHERE StudentID = @id";

        try
        {
            using var connection = new SqlConnection(connectionString);
            connection.Open();

            using var command = new SqlCommand(query, connection);
            command.Parameters.Add("@id", System.Data.SqlDbType.VarChar, 20).Value = studentId;

            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                string name = reader.GetString(0);
                decimal gpa = reader.GetDecimal(1);

                Console.WriteLine($"Name: {name}");
                Console.WriteLine($"GPA: {gpa:F2}");

                if (gpa > 3.5m)
                    Console.WriteLine("Eligible for a parking permit.");
                else
                    Console.WriteLine("Not eligible for a parking permit.");
            }
            else
            {
                Console.WriteLine("Student not found.");
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine("Database error: " + ex.Message);
        }
    }
}