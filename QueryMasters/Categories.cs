using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Xml;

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
                
                if (created)
                {
                    SetCategoriesToDefaults();
                }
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
            
        

        public void Update(int id, Category category, Category.CategoryType newType)
        {
            if (!Enum.IsDefined(typeof(Category.CategoryType), newType))
                throw new ArgumentException("Invalid category type");

            if (category == null) throw new ArgumentNullException(nameof(category), "object cannot be null");

            using var checkCmd = new SQLiteCommand((SQLiteConnection)_connection);
            checkCmd.CommandText = "SELECT COUNT(*) FROM categories WHERE Id = @id";
            checkCmd.Parameters.AddWithValue("@id", id);

            int exists = Convert.ToInt32(checkCmd.ExecuteScalar());
            if (exists == 0)
            {
                throw new Exception($"Cannot find category with id : {id}");
            }

            using var typeCmd = new SQLiteCommand((SQLiteConnection)_connection);
            typeCmd.CommandText = "SELECT Id FROM categoryTypes WHERE Type = @typeName";
            typeCmd.Parameters.AddWithValue("@typeName", newType.ToString());

            object result = typeCmd.ExecuteScalar();
            if (result == null)
            {
                throw new Exception($"Cannot find type: {newType}");
            }

            int typeId = Convert.ToInt32(result);

            using var updateCmd = new SQLiteCommand((SQLiteConnection)_connection);
            updateCmd.CommandText = @"
                    UPDATE categories 
                    SET Description = @description, TypeId = @typeId 
                    WHERE Id = @id";

            updateCmd.Parameters.AddWithValue("@id", id);
            updateCmd.Parameters.AddWithValue("@description", category.Description);
            updateCmd.Parameters.AddWithValue("@typeId", typeId);

            int rowsAffected = updateCmd.ExecuteNonQuery();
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
                // First, check if any events are attached to this category
                using var checkCmd = new SQLiteCommand((SQLiteConnection)_connection);
                checkCmd.CommandText = "SELECT COUNT(*) FROM events WHERE CategoryId = @id";
                checkCmd.Parameters.AddWithValue("@id", id);
                
                int eventCount = Convert.ToInt32(checkCmd.ExecuteScalar());
                if (eventCount > 0)
                {
                    throw new InvalidOperationException($"Cannot delete category with Id '{id}' because there are {eventCount} event(s) attached to it.");
                }

                // If no events are attached, proceed with deleting the category
                using var deleteCmd = new SQLiteCommand((SQLiteConnection)_connection);
                deleteCmd.CommandText = "DELETE FROM categories WHERE Id = @id";
                deleteCmd.Parameters.AddWithValue("@id", id);
                deleteCmd.ExecuteNonQuery();
            }

            // ====================================================================
            // Return list of Events
            // Note:  make new copy of list, so user cannot modify what is part of
            //        this instance
            // ====================================================================

            /// <summary>
            /// Returns a list of all events stored in the database, sorted by Id.
            /// </summary>
            /// <returns>A list of Event objects.</returns>
            /// <example>
            /// <code>
            /// <![CDATA[
            /// Events events = new Events(conn, false);
            /// List<Event> allEvents = events.List();
            /// 
            /// foreach (Event evt in allEvents)
            /// {
            ///     Console.WriteLine($"Event {evt.Id}: {evt.Details} at {evt.StartDateTime}");
            /// }
            /// ]]>
            /// </code>
            /// </example>
            public List<Category> List()
                {
                    List<Category> list = new List<Category>();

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
            /// SetCategoryTypesToDefaults();
            /// 
            /// categories.Add("Another one ", Category.CategoryType.Event);
            /// 
            /// categories.SetCategoriesToDefaults();
            /// 
            /// ]]>
            /// </code>
            /// </example>
            /// <summary>
            /// Resets the categories table to the default set of categories.
            /// Also resets categoryTypes to ensure consistency.
            /// </summary>
            public void SetCategoriesToDefaults()
                {
                    using var cmd = new SQLiteCommand((SQLiteConnection)_connection);

                    // Clear existing categories
                    cmd.CommandText = "DELETE FROM categories";
                    cmd.ExecuteNonQuery();

                    // Reset auto-increment counter
                    cmd.CommandText = "DELETE FROM sqlite_sequence WHERE name='categories'";
                    cmd.ExecuteNonQuery();

                    // Reset category types first
                    SetCategoryTypesToDefaults();

                    // Add default categories
                    Add("School", Category.CategoryType.Event);
                    Add("Personal", Category.CategoryType.Event);
                    Add("VideoGames", Category.CategoryType.Event);
                    Add("Medical", Category.CategoryType.Event);
                    Add("Sleep", Category.CategoryType.Event);
                    Add("Vacation", Category.CategoryType.Event);
                    Add("Travel days", Category.CategoryType.AllDayEvent);
                    Add("Canadian Holidays", Category.CategoryType.Holiday);
                    Add("US Holidays", Category.CategoryType.Holiday);
                }


            /// <summary>
            /// Resets the categoryTypes table to contain all enum values. (helper method for SetCategoriesToDefaults)
            /// </summary>
            private void SetCategoryTypesToDefaults()
            {
                using var cmd = new SQLiteCommand((SQLiteConnection)_connection);

                // Clear existing category types
                cmd.CommandText = "DELETE FROM categoryTypes";
                cmd.ExecuteNonQuery();

                // Insert all category types from enum
                foreach (Category.CategoryType type in Enum.GetValues<Category.CategoryType>())
                {
                    cmd.CommandText = "INSERT INTO categoryTypes (Id, Type) VALUES (@id, @type)";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@id", (int)type);
                    cmd.Parameters.AddWithValue("@type", type.ToString());
                    cmd.ExecuteNonQuery();
                }
            }

        }
}