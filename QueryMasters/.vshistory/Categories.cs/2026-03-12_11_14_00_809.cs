using System.ComponentModel;
using System.Data.Common;
using System.Data.SQLite;

// ============================================================================
// (c) Sandy Bultena 2018
// * Released under the GNU General Public License
// ============================================================================

namespace Calendar
{
    // ====================================================================
    // CLASS: categories
    //        - A collection of category items,
    //        - Read / write to file
    //        - etc
    // ====================================================================
    /// <summary>
    /// Manages a collection of Category itmes, providing osptions to add, delete, list,
    /// and arranges categories to XML files. 
    /// </summary>
    /// <remarks>
    /// The Categories class serves as a container for category definitions used by the calendar system.
    /// When a new Categories instance is created, it is automatically populated with a standard set of 
    /// 9 default categories. 
    /// </remarks>
    /// <example>
    /// <code>
    /// <![CDATA[
    /// Categories categories = new Categories();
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
        private List<Category> _Categories = new List<Category>();
        private DbConnection _connection;

        // ====================================================================
        // Constructor
        // ====================================================================
        /// <summary>
        /// Initializes a new instance of the Categories class populated with different categories for varied events.
        /// </summary>
        /// <example>
        /// <code>
        /// <![CDATA[
        /// Categories categories = new Categories();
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
        ///   2: Personal (Event)
        ///   3: VideoGames (Event)
        ///   4: Medical (Event)
        ///   5: Sleep (Event)
        ///   6: Vacation (AllDayEvent)
        ///   7: Travel days (AllDayEvent)
        ///   8: Canadian Holidays (Holiday)
        ///   9: US Holidays (Holiday)
        /// </code>
        /// </example>
        public Categories(DbConnection con, bool created)
        {
            _connection = con;
            _LoadFromDatabase(_connection);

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
        /// Categories categories = new Categories();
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
            Category? c = _Categories.Find(x => x.Id == i);
            if (c == null)
            {
                throw new Exception("Cannot find category with id " + i.ToString());
            }
            return c;
        }

        // ====================================================================
        // Add category
        // ====================================================================


        /// <summary>
        /// Adds a new category to the collection with the specified description and type.
        /// The category is automatically assigned an id that is unique.
        /// </summary>
        /// <param name="desc">The name or description of the new category (e.g., "Exercise").</param>
        /// <param name="type">
        /// The type of category being added. Valid types are Event, AllDayEvent, 
        /// Holiday, and Availability as defined in <see cref="Category.CategoryType"/>.
        /// </param>
        /// <remarks>
        /// The new category's ID is automatically determined by finding the current maximum ID 
        /// in the collection and incrementing it by one. If the collection is empty, the ID starts at 1.
        /// </remarks>
        /// <example>
        /// <code>
        /// <![CDATA[
        /// Categories categories = new Categories();
        /// 
        /// // Add different types of categories
        /// categories.Add("Exercise", Category.CategoryType.Event);
        /// categories.Add("Summer Break", Category.CategoryType.AllDayEvent);
        /// categories.Add("Family Day", Category.CategoryType.Holiday);
        /// 
        /// // Show the newly added categories
        /// foreach (Category cat in categories.List())
        /// {
        ///     if (cat.Id > 9) // Default categories have IDs 1-9
        ///         Console.WriteLine($"  {cat.Id}: {cat.Description} ({cat.Type})");
        /// }
        /// ]]>
        /// </code>
        /// 
        /// Sample output:
        /// <code>
        ///   10: Exercise (Event)
        ///   11: Summer Break (AllDayEvent)
        ///   12: Family Day (Holiday)
        /// </code>
        /// </example>
        public void Add(string desc, Category.CategoryType type)
        {
            using var typeCmd = new SQLiteCommand(Database.dbConnection);
            typeCmd.CommandText = "SELECT Id FROM categoryTypes WHERE Type = @typeName";
            typeCmd.Parameters.AddWithValue("@typeName", type.ToString());
            int typeId = Convert.ToInt32(typeCmd.ExecuteScalar());

            using var cmd = new SQLiteCommand(Database.dbConnection);
            cmd.CommandText = @"
            INSERT INTO categories (Description, TypeId) 
            VALUES (@desc, @typeId)";
            cmd.Parameters.AddWithValue("@desc", desc);
            cmd.Parameters.AddWithValue("@typeId", typeId);
            cmd.ExecuteNonQuery();

            _Categories.Clear();
            _LoadFromDatabase(_connection);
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
        /// category.delete(category1)
        /// 
        /// 
        /// ]]>
        /// </code>
        /// </example>
        public void Delete(int id)
        {
            using var cmd = new SQLiteCommand(Database.dbConnection);
            cmd.CommandText = "DELETE FROM categories WHERE Id = @id";
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();

            _Categories.Clear();
            _LoadFromDatabase(_connection);
        }

        // ====================================================================
        // Return list of categories
        // Note:  make new copy of list, so user cannot modify what is part of
        //        this instance
        // ====================================================================

        /// <summary>
        /// Returns a list of all events contained in this instance.
        /// </summary>
        /// <remarks>Each event in the returned list is a copy of the corresponding event in the
        /// original collection. This makes it so that changes to the returned events do not alter the state of
        /// this instance.</remarks>
        /// <returns>A new list containing copies of all categories.</returns>
        /// example>
        /// <code>
        /// <![CDATA[
        /// Categories category = new Categories();
        /// 
        /// category.Add("School", Category.CategoryType.Event);
        /// category.Add("Canadian Holidays", Category.CategoryType.Holiday);
        /// categoy.Add("Travel days", Category.CategoryType.AllDayEvent);
        /// 
        /// // Get a copy of all events
        /// List<Categories> categoryList = category.List();
        /// 
        /// // Display all events
        /// foreach (Categories cat in categoryList)
        /// {
        ///     Console.WriteLine($"{cat.Id}: {cat.Description} ({cat.Type})");
        /// }
        /// ]]>
        /// </code>
        /// </example>
        public List<Category> List()
        {
            List<Category> newList = new List<Category>();
            foreach (Category category in _Categories)
            {
                newList.Add(new Category(category));
            }
            return newList;
        }


        public void Update(int id, string newDescription, Category.CategoryType newType)
        {
            if (!Enum.IsDefined(typeof(Category.CategoryType), newType))
                throw new ArgumentException("Invalid category type");

            using var typeCmd = new SQLiteCommand(Database.dbConnection);
            typeCmd.CommandText = "SELECT * FROM categoryTypes WHERE Description = @typeName";
            typeCmd.Parameters.AddWithValue("@typeName", newType.ToString());

            int typeid = Convert.ToInt32(typeCmd.ExecuteScalar());

            using var Cmd = new SQLiteCommand(Database.dbConnection);
            Cmd.CommandText = @"
                UPDATE categories
                SET Description = @desc,
                    TypeId = @typeId
                WHERE Id = @id";

            Cmd.Parameters.AddWithValue("@desc", newDescription);
            Cmd.Parameters.AddWithValue("@typeId", newType);
            Cmd.Parameters.AddWithValue("@id", id);

            Cmd.ExecuteNonQuery();


        }








        /// <summary>
        /// Loads the information from the database
        /// </summary>
        /// <param name="con">
        /// variable to connect to database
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
        private void _LoadFromDatabase(DbConnection con)
        {

            using var cmd = new SQLiteCommand("", (SQLiteConnection)con);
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

                _Categories.Add(new Category(id, desc, type));
            }
        }



        /// <summary>
        /// Resets all the categories to default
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
            _Categories.Clear();
            _Categories.Add(new Category(1, "School", Category.CategoryType.Event));
            _Categories.Add(new Category(2, "Work", Category.CategoryType.Event));
            _Categories.Add(new Category(3, "Fun", Category.CategoryType.Event));
            _Categories.Add(new Category(4, "Medical", Category.CategoryType.Event));
            _Categories.Add(new Category(5, "Sleep", Category.CategoryType.AllDayEvent));
            _Categories.Add(new Category(6, "Working", Category.CategoryType.Holiday));
            _Categories.Add(new Category(7, "On call", Category.CategoryType.Availability));
            _Categories.Add(new Category(8, "Canadian Holidays", Category.CategoryType.Event));
            _Categories.Add(new Category(9, "Vacation", Category.CategoryType.Holiday));
            _Categories.Add(new Category(10, "Wellness days", Category.CategoryType.Availability));
            _Categories.Add(new Category(11, "Birthdays", Category.CategoryType.Event));
            _Categories.Add(new Category(11, "Non Standard", Category.CategoryType.Event));
        }

    }
}

