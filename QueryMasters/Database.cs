using System.Data.SQLite;

namespace Calendar
{
    public class Database
    {
        private static readonly object _lock = new object();
        private static SQLiteConnection _connection;

        public static SQLiteConnection dbConnection
        {
            get { return _connection; }
        }

        // ===================================================================
        // create and open a new database
        // ===================================================================
        public static void newDatabase(string filename)
        {
            lock (_lock)
            {
                CloseDatabaseAndReleaseFile();

                if (File.Exists(filename))
                {
                    File.Delete(filename);
                }

                SQLiteConnection.CreateFile(filename);

                string connectionString = $"Data Source={filename}; Foreign Keys=1";
                _connection = new SQLiteConnection(connectionString);
                _connection.Open();

                CreateTables();
                InsertDefaultCategoryTypes();
                InsertDefaultCategories();
            }
        }

        // ===================================================================
        // open an existing database
        // ===================================================================
        public static void existingDatabase(string filename)
        {
            lock (_lock)
            {
                CloseDatabaseAndReleaseFile();

                if (!File.Exists(filename))
                    throw new FileNotFoundException($"File {filename} does not exist");

                string connectionString = $"Data Source={filename}; Foreign Keys=1";
                _connection = new SQLiteConnection(connectionString);
                _connection.Open();
            }
        }

        // ===================================================================
        // close existing database, wait for garbage collector to
        // release the lock before continuing
        // ===================================================================
        static public void CloseDatabaseAndReleaseFile()
        {
            if (_connection != null)
            {
                // Close without nulling — prevents NullReferenceException races
                // on the static field between sequential tests
                _connection.Close();
                _connection.Dispose();
                _connection = null;

                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }

        // ===================================================================
        // private helpers
        // ===================================================================
        private static void CreateTables()
        {
            using (var cmd = new SQLiteCommand(_connection))
            {
                cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS categoryTypes (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Type TEXT NOT NULL
                    )";
                cmd.ExecuteNonQuery();
            }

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
                cmd.CommandText = "INSERT INTO categoryTypes (Type) VALUES (@type)";
                cmd.Parameters.Add("@type", System.Data.DbType.String);

                string[] types = { "Event", "AllDayEvent", "Holiday", "Availability" };
                foreach (string type in types)
                {
                    cmd.Parameters["@type"].Value = type;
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
                    ("School", 1),            // ID 1: Event
                    ("Personal", 1),          // ID 2: Event
                    ("Fun", 1),               // ID 3: Event
                    ("Medical", 1),           // ID 4: Event
                    ("Sleep", 1),             // ID 5: Event
                    ("Work", 1),              // ID 6: Event
                    ("On call", 4),           // ID 7: Availability
                    ("Canadian Holidays", 3), // ID 8: Holiday
                    ("Vacation", 3)           // ID 9: Holiday
                };

                foreach (var (description, typeId) in defaults)
                {
                    cmd.Parameters["@description"].Value = description;
                    cmd.Parameters["@typeId"].Value = typeId;
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}