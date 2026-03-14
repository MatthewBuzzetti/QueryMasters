using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;
using System.Threading;
using System.IO;



namespace Calendar
{
    public class Database
    {

        public static SQLiteConnection dbConnection { get { return _connection; } }
        private static SQLiteConnection _connection;

        // ===================================================================
        // create and open a new database
        // ===================================================================
        public static void newDatabase(string filename)
        {
            CloseDatabaseAndReleaseFile();

            SQLiteConnection.CreateFile(filename);

            string connectionString = $"Data Source={filename}; Foreign Keys=1";
            _connection = new SQLiteConnection(connectionString);
            _connection.Open();


            CreateTables();
            InsertDefaultCategoryTypes();
            InsertDefaultCategories();
            
        }

            private static void CreateTables()
            {
                // Create categoryTypes table
                using (var cmd = new SQLiteCommand(_connection))
                {
                    cmd.CommandText = @"
                        CREATE TABLE IF NOT EXISTS categoryTypes (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Type TEXT NOT NULL
                        )";
                    cmd.ExecuteNonQuery();
                }

                // Create categories table
                using (var cmd = new SQLiteCommand(_connection))
                {
                    cmd.CommandText = @"
                        CREATE TABLE IF NOT EXISTS categories (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Description TEXT NOT NULL,
                            TypeId INTEGER NOT NULL,
                            FOREIGN KEY (TypeId) REFERENCES categoryTypes(Id)
                        )";
                    cmd.ExecuteNonQuery();
                }

                using (var cmd = new SQLiteCommand(_connection))
                {
                    cmd.CommandText = @"
                        CREATE TABLE IF NOT EXISTS events (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            StartDateTime TEXT NOT NULL,
                            Details TEXT,
                            DurationInMinutes REAL NOT NULL,
                            CategoryId INTEGER NOT NULL,
                            FOREIGN KEY (CategoryId) REFERENCES categories(Id)
                        )";
                    cmd.ExecuteNonQuery();
                }
            }

            private static void InsertDefaultCategoryTypes()
            {
                using (var cmd = new SQLiteCommand(_connection))
                {
                    cmd.CommandText = "INSERT INTO categoryTypes (Type) VALUES (@description)";
                    cmd.Parameters.Add("@description", System.Data.DbType.String);

               
                    string[] types = { "Event", "AllDayEvent", "Holiday", "Availability" };
                    foreach (string type in types)
                    {
                        cmd.Parameters["@description"].Value = type;
                        cmd.ExecuteNonQuery();
                    }
                }
            }

            private static void InsertDefaultCategories()
            {
                using (var cmd = new SQLiteCommand(_connection))
                {
                    cmd.CommandText = "INSERT INTO categories (Description, TypeId) VALUES (@description, @typeId)";
                    cmd.Parameters.Add("@description", System.Data.DbType.String);
                    cmd.Parameters.Add("@typeId", System.Data.DbType.Int32);
                
                    var defaults = new[]
                    {
                        ("School", 1),
                        ("Personal", 1),
                        ("VideoGames", 1),
                        ("Medical", 1),
                        ("Sleep", 1),
                        ("Vacation", 2),
                        ("Travel days", 2),
                        ("Canadian Holidays", 3),
                        ("US Holidays", 3)
                    };

                    foreach (var (description, typeId) in defaults)
                    {
                        cmd.Parameters["@description"].Value = description;
                        cmd.Parameters["@typeId"].Value = typeId;
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            // ===================================================================
            // open an existing database
            // ===================================================================
            public static void existingDatabase(string filename)
            {
            

                CloseDatabaseAndReleaseFile();

                if (!File.Exists(filename))
                    throw new FileNotFoundException($"File {filename} does not exist");
            
                string connectionString = $"Data Source={filename}; Foreign Keys=1";
                _connection = new SQLiteConnection(connectionString);
                _connection.Open();
            
            }

       


        // ===================================================================
        // close existing database, wait for garbage collector to
        // release the lock before continuing
        // ===================================================================
        static public void CloseDatabaseAndReleaseFile()
        {
            if (_connection != null)
            {
           
                _connection.Close();
                _connection.Dispose();
                _connection = null;

                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }
    }

}
