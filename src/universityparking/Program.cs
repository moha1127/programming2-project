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
                {
                    reader.Close();

                    Console.WriteLine("Eligible for a parking permit.");
                    Console.Write("Enter plate number, or press Enter to skip: ");
                    string plate = Console.ReadLine()?.Trim() ?? "";

                    if (plate.Length == 0)
                        return;

                    if (plate.Length > 20)
                    {
                        Console.WriteLine("Plate number must be 20 characters or fewer.");
                        return;
                    }

                    string sql = "INSERT INTO dbo.Permits (StudentID, PlateNumber) " +
                                 "VALUES (@id, @plate)";

                    using var permitCommand = new SqlCommand(sql, connection);
                    permitCommand.Parameters.Add("@id", System.Data.SqlDbType.VarChar, 20).Value = studentId;
                    permitCommand.Parameters.Add("@plate", System.Data.SqlDbType.NVarChar, 20).Value = plate;

                    try
                    {
                        permitCommand.ExecuteNonQuery();
                        Console.WriteLine("Parking permit issued successfully.");
                    }
                    catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
                    {
                        Console.WriteLine("A permit already exists for this student or plate.");
                    }
                }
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