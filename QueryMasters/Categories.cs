using System.Data.Common;
using System.Data.SQLite;

// ============================================================================
// (c) Sandy Bultena 2018
// * Released under the GNU General Public License
// ============================================================================

namespace Calendar
    {
        /// <summary>
        /// Manages a collection of Category items, providing options to add, delete, list,
        /// and load categories from a database.
        /// </summary>
        /// <remarks>
        /// The Categories class serves as a container for category definitions used by the calendar system.
        /// When a new Categories instance is created, it is automatically populated from the provided
        /// database connection. The default set of categories includes 12 entries covering events,
        /// holidays, availability, and all-day events.
        /// </remarks>
        /// <example>
        /// <code>
        /// <![CDATA[
        /// Categories categories = new Categories(conn, true);
        /// 
        /// // List all default categories
        /// foreach (Category cat in categories.List())
        /// {
        ///     Console.WriteLine($"{cat.Id}: {cat.Description} ({cat.Type})");
        /// }
        /// 
        /// //adding custom category
        /// categories.Add("Exercise", Category.CategoryType.Event);
        /// 
        /// Category school = categories.GetCategoryFromId(1);
        /// Console.WriteLine($"\nCategory 1: {school.Description}");
        /// ]]>
        /// </code>
        /// </example>

        public class Categories
        {
            private DbConnection _connection;

            // ====================================================================
            // Constructor
            // ====================================================================
            /// <summary>
            /// Initializes a new instance of the Categories class by loading categories from the provided database connection.
            /// </summary>
            /// <param name="con">The open database connection used to load and persist categories.</param>
            /// <param name="created">Indicates whether the database was newly created. Reserved for future use.</param>
            /// <example>
            /// <code>
            /// <![CDATA[
            /// Categories categories = new Categories(conn, true);
            /// 
            /// foreach (Category cat in categories.List())
            /// {
            ///     Console.WriteLine($"  {cat.Id}: {cat.Description} ({cat.Type})");
            /// }
            /// ]]>
            /// </code>
            /// 
            /// Output in console:
            /// <code>
            ///   1: School (Event)
            ///   2: Work (Event)
            ///   3: Fun (Event)
            ///   4: Medical (Event)
            ///   5: Sleep (AllDayEvent)
            ///   6: Working (Holiday)
            ///   7: On call (Availability)
            ///   8: Canadian Holidays (Event)
            ///   9: Vacation (Holiday)
            ///   10: Wellness days (Availability)
            ///   11: Birthdays (Event)
            ///   12: Non Standard (Event)
            /// </code>
            /// </example>
            public Categories(DbConnection con, bool created)
            {
                _connection = con;
            }

            // ====================================================================
            // get a specific category from the list where the id is the one specified
            // ====================================================================

            /// <summary>
            /// Retrieves a specific category from the collection by its id.
            /// </summary>
            /// <param name="i">The unique id of the category to retrieve.</param>
            /// <returns>
            /// The Category object whose Id matches the specified identifier.
            /// </returns>
            /// <exception cref="Exception">
            /// Thrown when no category with the specified ID exists in the collection.
            /// </exception>
            /// <example>
            /// <code>
            /// <![CDATA[
            /// Categories categories = new Categories(conn, true);
            /// 
            /// Category school = categories.GetCategoryFromId(1);
            /// Console.WriteLine($"Found: {school.Description} ({school.Type})");
            /// 
            /// //invalid category try- catch
            /// try
            /// {
            ///     Category invalid = categories.GetCategoryFromId(20);
            /// }
            /// catch (Exception ex)
            /// {
            ///     Console.WriteLine(ex.Message);
            /// }
            /// ]]>
            /// </code>
            /// 
            /// Sample output:
            /// <code>
            /// Found: School (Event)
            /// Cannot find category with id 20
            /// </code>
            /// </example>
            public Category GetCategoryFromId(int i)
            {
                using var cmd = new SQLiteCommand((SQLiteConnection)_connection);
                cmd.CommandText = @"
                SELECT c.Id, c.Description, ct.Type AS TypeName
                FROM categories c
                JOIN categoryTypes ct ON c.TypeId = ct.Id
                WHERE c.Id = @id";
                cmd.Parameters.AddWithValue("@id", i);

                using var reader = cmd.ExecuteReader();
                if (!reader.Read())
                    throw new Exception("Cannot find category with id " + i);

                string desc = reader.GetString(1);
                string typeName = reader.GetString(2);

                Category.CategoryType type = typeName switch
                {
                    "AllDayEvent" => Category.CategoryType.AllDayEvent,
                    "Holiday" => Category.CategoryType.Holiday,
                    "Availability" => Category.CategoryType.Availability,
                    _ => Category.CategoryType.Event
                };

                return new Category(i, desc, type);
            }

            // ====================================================================
            // Add category
            // ====================================================================

            /// <summary>
            /// Adds a new category to the database with the specified description and type.
            /// </summary>
            /// <param name="desc">The name or description of the new category (for example, "Exercise").</param>
            /// <param name="type">
            /// The type of category being added. Valid types are Event, AllDayEvent, 
            /// Holiday, and Availability as defined in <see cref="Category.CategoryType"/>.
            /// </param>
            /// <remarks>
            /// The new category is inserted into the database with the appropriate TypeId looked up
            /// from the categoryTypes table. The in-memory list is refreshed from the database after insertion.
            /// </remarks>
            /// <example>
            /// <code>
            /// <![CDATA[
            /// Categories categories = new Categories(conn, true);
            /// 
            /// // Add different types of categories
            /// categories.Add("Exercise", Category.CategoryType.Event);
            /// categories.Add("Summer Break", Category.CategoryType.AllDayEvent);
            /// categories.Add("Family Day", Category.CategoryType.Holiday);
            /// 
            /// // Show the newly added categories
            /// foreach (Category cat in categories.List())
            /// {
            ///     if (cat.Id > 12) // Default categories have IDs 1-12
            ///         Console.WriteLine($"  {cat.Id}: {cat.Description} ({cat.Type})");
            /// }
            /// ]]>
            /// </code>
            /// 
            /// Sample output:
            /// <code>
            ///   13: Exercise (Event)
            ///   14: Summer Break (AllDayEvent)
            ///   15: Family Day (Holiday)
            /// </code>
            /// </example>
            public void Add(string desc, Category.CategoryType type)
            {
                using var typeCmd = new SQLiteCommand((SQLiteConnection)_connection);
                typeCmd.CommandText = "SELECT Id FROM categoryTypes WHERE Type = @typeName";
                typeCmd.Parameters.AddWithValue("@typeName", type.ToString());
                int typeId = Convert.ToInt32(typeCmd.ExecuteScalar());

                using var cmd = new SQLiteCommand((SQLiteConnection)_connection);
                cmd.CommandText = @"
                INSERT INTO categories (Description, TypeId) 
                VALUES (@desc, @typeId)";
                cmd.Parameters.AddWithValue("@desc", desc);
                cmd.Parameters.AddWithValue("@typeId", typeId);
                cmd.ExecuteNonQuery();
            }
            _Categories.Add(new Category(new_num, desc, type));
        }

        // ====================================================================
        // Delete category
        // ====================================================================

        /// <summary>
        /// Removes the category with the specified id from the collection.
        /// </summary>
        /// <param name="Id">The unique id of the category to remove.</param>
        /// <example>
        /// <code>
        /// <![CDATA[
        /// Categories category = new Categories();
        /// 
        /// category.Add("School", Category.CategoryType.Event);
        /// category.Add("Canadian Holidays", Category.CategoryType.Holiday);
        /// categoy.Add("Travel days", Category.CategoryType.AllDayEvent);
        /// 
        /// int category1 = catgegory.List()[0].Id;
        /// 
        /// category.delete(category1);
        /// bool statement = category.delete(category1);
        /// Console.WriteLine($"The statement of category object: {statement});
        /// ]]>
        /// </code>
        /// </example>
        public bool Delete(int Id)
        {
            int i = _Categories.FindIndex(x => x.Id == Id);
            if (i >= 0)// Same as in events line 265, needs to find an existing id to actually delete the category
            {
                _Categories.RemoveAt(i);
                return true; //If delete successfully
            }
            return false; //If delete failed
        }

      
        // ====================================================================
        // Return list of categories
        // Note:  make new copy of list, so user cannot modify what is part of
        //        this instance
        // ====================================================================

            // ====================================================================
            // Delete category
            // ====================================================================

            /// <summary>
            /// Removes the category with the specified id from the database and reloads the in-memory collection.
            /// </summary>
            /// <param name="Id">The unique id of the category to remove.</param>
            /// <example>
            /// <code>
            /// <![CDATA[
            /// Categories category = new Categories(conn, true);
            /// 
            /// category.Add("School", Category.CategoryType.Event);
            /// category.Add("Canadian Holidays", Category.CategoryType.Holiday);
            /// category.Add("Travel days", Category.CategoryType.AllDayEvent);
            /// 
            /// int category1 = category.List()[0].Id;
            /// 
            /// category.Delete(category1);
            /// 
            /// 
            /// ]]>
            /// </code>
            /// </example>
            public void Delete(int id)
            {
                using var cmd = new SQLiteCommand((SQLiteConnection)_connection);
                cmd.CommandText = 
                @"
                    DELETE FROM events WHERE CategoryId = @id;
                    DELETE FROM categories WHERE Id = @id;
                ";

                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }

            // ====================================================================
            // Return list of categories
            // Note:  make new copy of list, so user cannot modify what is part of
            //        this instance
            // ====================================================================

            /// <summary>
            /// Returns a list of all categories contained in this instance.
            /// </summary>
            /// <remarks>Each category in the returned list is a copy of the corresponding category in the
            /// original collection. This makes it so that changes to the returned categories do not alter the state of
            /// this instance.</remarks>
            /// <returns>A new list containing copies of all categories.</returns>
            /// <example>
            /// <code>
            /// <![CDATA[
            /// Categories category = new Categories(conn, true);
            /// 
            /// category.Add("School", Category.CategoryType.Event);
            /// category.Add("Canadian Holidays", Category.CategoryType.Holiday);
            /// category.Add("Travel days", Category.CategoryType.AllDayEvent);
            /// 
            /// // Get a copy of all categories
            /// List<Category> categoryList = category.List();
            /// 
            /// // Display all categories
            /// foreach (Category cat in categoryList)
            /// {
            ///     Console.WriteLine($"{cat.Id}: {cat.Description} ({cat.Type})");
            /// }
            /// ]]>
            /// </code>
            /// </example>
            public List<Category> List()
            {
                var list = new List<Category>();

                using var cmd = new SQLiteCommand((SQLiteConnection)_connection);
                cmd.CommandText = @"
                SELECT c.Id, c.Description, ct.Type AS TypeName
                FROM categories c
                JOIN categoryTypes ct ON c.TypeId = ct.Id";

                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    int id = reader.GetInt32(0);
                    string desc = reader.GetString(1);
                    string typeName = reader.GetString(2);

                    Category.CategoryType type = typeName switch
                    {
                        "AllDayEvent" => Category.CategoryType.AllDayEvent,
                        "Holiday" => Category.CategoryType.Holiday,
                        "Availability" => Category.CategoryType.Availability,
                        _ => Category.CategoryType.Event
                    };

                    list.Add(new Category(id, desc, type));
                }

                return list;
            }

            public void Update(int id, Category category, Category.CategoryType newType)
            {
                if (!Enum.IsDefined(typeof(Category.CategoryType), newType))
                    throw new ArgumentException("Invalid category type");
            }

            /// <summary>
            /// Loads the information from the database.
            /// </summary>
            /// <param name="con">
            /// The connection to the database.
            /// </param>
            /// <example>
            /// <code>
            /// <![CDATA[
            ///   
            /// _connection = con;
            /// _LoadFromDatabase(_connection);
            /// 
            /// 
            /// ]]>
            /// </code>
            /// </example>
            private void _LoadFromDatabase(DbConnection con) { }

            /// <summary>
            /// Resets all the categories to default.
            /// </summary>
            /// 
            /// <example>
            /// <code>
            /// <![CDATA[
            ///     
            /// Categories categories = new Categories(conn, true);
            /// List<Category> originalList = categories.List();
            /// 
            /// categories.Add("Another one ", Category.CategoryType.Event);
            /// 
            /// categories.SetCategoriesToDefaults();
            /// 
            /// ]]>
            /// </code>
            /// </example>
            public void SetCategoriesToDefaults()
            {
                // Delete all current categories
                using var deleteCmd = new SQLiteCommand((SQLiteConnection)_connection);
                deleteCmd.CommandText = "DELETE FROM categories";
                deleteCmd.ExecuteNonQuery();

                // Reset auto-increment
                using var seqCmd = new SQLiteCommand((SQLiteConnection)_connection);
                seqCmd.CommandText = "DELETE FROM sqlite_sequence WHERE name='categories'";
                seqCmd.ExecuteNonQuery();

                // Insert default categories directly
                using var insertCmd = new SQLiteCommand((SQLiteConnection)_connection);
                insertCmd.CommandText = "INSERT INTO categories (Description, TypeId) VALUES (@description, @typeId)";
                insertCmd.Parameters.Add("@description", System.Data.DbType.String);
                insertCmd.Parameters.Add("@typeId", System.Data.DbType.Int32);

                // Same defaults as Database.InsertDefaultCategories()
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
                    insertCmd.Parameters["@description"].Value = description;
                    insertCmd.Parameters["@typeId"].Value = typeId;
                    insertCmd.ExecuteNonQuery();
                }

            }
        }
    }