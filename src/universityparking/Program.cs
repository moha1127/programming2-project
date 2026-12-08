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
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== University Parking ===");
            Console.WriteLine("1. Check eligibility and issue a permit");
            Console.WriteLine("2. Register vehicle entry");
            Console.WriteLine("3. Register vehicle exit");
            Console.WriteLine("4. Cancel a parking permit");
            Console.WriteLine("0. Exit");
            Console.Write("Choose 0, 1, 2, 3 or 4: ");

            string? choice = Console.ReadLine()?.Trim();

            if (choice == null || choice == "0")
            {
                Console.WriteLine("Goodbye!");
                return;
            }

            if (choice != "1" && choice != "2" &&
                choice != "3" && choice != "4")
            {
                Console.WriteLine("Please choose 0, 1, 2, 3 or 4.");
                continue;
            }

            RunParkingOperation(choice, connectionString);
        }
    }

    static void RunParkingOperation(string choice, string connectionString)
    {
        if (choice == "4")
        {
            Console.Write("Enter plate number to cancel: ");
            string cancelPlate = Console.ReadLine()?.Trim() ?? "";

            if (cancelPlate.Length == 0 || cancelPlate.Length > 20)
            {
                Console.WriteLine("Please enter a valid plate number.");
                return;
            }

            try
            {
                using var cancelConnection = new SqlConnection(connectionString);
                cancelConnection.Open();

                string cancelSql = "DELETE FROM dbo.Permits " +
                                   "WHERE PlateNumber = @plate AND IsInside = 0";

                using var cancelCommand = new SqlCommand(cancelSql, cancelConnection);
                cancelCommand.Parameters.Add("@plate", System.Data.SqlDbType.NVarChar, 20).Value = cancelPlate;

                int deleted = cancelCommand.ExecuteNonQuery();

                if (deleted == 1)
                    Console.WriteLine("Parking permit cancelled.");
                else
                    Console.WriteLine("No permit found, or the vehicle is still inside.");
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database error: " + ex.Message);
            }

            return;
        }
        if (choice == "2" || choice == "3")
        {
            const int capacity = 50 ;

            Console.Write("Enter plate number: ");
            string entryPlate = Console.ReadLine()?.Trim() ?? "";

            if (entryPlate.Length == 0 || entryPlate.Length > 20)
            {
                Console.WriteLine("Please enter a valid plate number.");
                return;
            }

            try
            {
                using var gateConnection = new SqlConnection(connectionString);
                gateConnection.Open();
                using var transaction = gateConnection.BeginTransaction();

                string countSql =
                    "SELECT COUNT(*) FROM dbo.Permits WITH (TABLOCKX) WHERE IsInside = 1";

                using var countCommand = new SqlCommand(countSql, gateConnection, transaction);
                int occupied = (int)countCommand.ExecuteScalar()!;

                string statusSql = "SELECT IsInside FROM dbo.Permits WHERE PlateNumber = @plate";
                using var statusCommand = new SqlCommand(statusSql, gateConnection, transaction);
                statusCommand.Parameters.Add("@plate", System.Data.SqlDbType.NVarChar, 20).Value = entryPlate;
                object? status = statusCommand.ExecuteScalar();

                if (status == null)
                {
                    Console.WriteLine("No permit found for this plate.");
                }
                else if (choice == "3")
                {
                    if (!(bool)status)
                    {
                        Console.WriteLine("This vehicle is already outside.");
                    }
                    else
                    {
                        string exitSql = "UPDATE dbo.Permits SET IsInside = 0 WHERE PlateNumber = @plate";
                        using var exitCommand = new SqlCommand(exitSql, gateConnection, transaction);
                        exitCommand.Parameters.Add("@plate", System.Data.SqlDbType.NVarChar, 20).Value = entryPlate;
                        exitCommand.ExecuteNonQuery();

                        transaction.Commit();
                        Console.WriteLine("Exit registered.");
                        Console.WriteLine($"Available spaces: {capacity - occupied + 1}");
                        return;
                    }
                }
                else if ((bool)status)
                {
                    Console.WriteLine("This vehicle is already inside.");
                }
                else if (occupied >= capacity)
                {
                    Console.WriteLine("Parking is full.");
                }
                else
                {
                    string entrySql = "UPDATE dbo.Permits SET IsInside = 1 WHERE PlateNumber = @plate";
                    using var entryCommand = new SqlCommand(entrySql, gateConnection, transaction);
                    entryCommand.Parameters.Add("@plate", System.Data.SqlDbType.NVarChar, 20).Value = entryPlate;
                    entryCommand.ExecuteNonQuery();

                    transaction.Commit();
                    Console.WriteLine("Entry registered.");
                    Console.WriteLine($"Available spaces: {capacity - occupied - 1}");
                    return;
                }

                transaction.Rollback();
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database error: " + ex.Message);
            }

            return;
        }

        if (choice != "1")
        {
            Console.WriteLine("3. Register vehicle exit");
            Console.Write("please Choose 1, 2 ,3 or 4: ");
            return;
        }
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

                var student = new Student(name, gpa);
                if (student.IsEligibleForPermit())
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