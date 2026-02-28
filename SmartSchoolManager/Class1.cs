using Microsoft.Data.Sqlite;
using System.Data;
using SQLitePCL;
class Database
{
    private static string connectionString = "Data Source=school.db;";

    public static SqliteConnection GetConnection()
    {
        return new SqliteConnection(connectionString);
    }

    public static void InitializeDatabase()
    {
        using (var conn = GetConnection())
        {
            conn.Open();
            string studentTable = @"CREATE TABLE IF NOT EXISTS Students(
                                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                    Name TEXT,
                                    Age INTEGER,
                                    Class TEXT);";
            string teacherTable = @"CREATE TABLE IF NOT EXISTS Teachers(
                                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                    Name TEXT,
                                    Subject TEXT);";
            string gradeTable = @"CREATE TABLE IF NOT EXISTS Grades(
                                  Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                  StudentId INTEGER,
                                  Subject TEXT,
                                  Score REAL);";

            SqliteCommand cmd = new SqliteCommand(studentTable, conn);
            cmd.ExecuteNonQuery();
            cmd.CommandText = teacherTable;
            cmd.ExecuteNonQuery();
            cmd.CommandText = gradeTable;
            cmd.ExecuteNonQuery();
        }
    }
}