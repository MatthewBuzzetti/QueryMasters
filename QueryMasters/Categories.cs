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
        private static String DefaultFileName = "calendarCategories.txt";
        private List<Category> _Categories = new List<Category>();
        private string? _FileName;
        private string? _DirName;

        // ====================================================================
        // Properties
        // ====================================================================
        /// <summary>
        /// Gets the filename of the categories file 
        /// </summary>
        /// <value>
        /// The filename  or null if no file has been loaded or saved.
        /// </value>
        public String? FileName { get { return _FileName; } }
        /// <summary>
        /// Gets the directory path where the categories file is located 
        /// </summary>
        /// <value>
        /// The directory path or null if no file has been loaded or saved.
        /// </value>
        public String? DirName { get { return _DirName; } }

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
        public Categories()
        {
            SetCategoriesToDefaults();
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
        // populate categories from a file
        // if filepath is not specified, read/save in AppData file
        // Throws System.IO.FileNotFoundException if file does not exist
        // Throws System.Exception if cannot read the file correctly (parsing XML)
        // ====================================================================


        /// <summary>
        /// Reads event categories from the specified file and replaces the current set of events.
        /// </summary>
        /// <remarks>Reading from a file clears all existing events before loading new ones. If the file
        /// does not exist, a FileNotFoundException is thrown. If the file cannot be read or is not in the expected XML
        /// format, exception is thrown.</remarks>
        /// <param name="filepath">The path to the file to read event categories from. If null or just not specified, the method reads from the
        /// default data file.</param>
        ///  /// <exception cref="FileNotFoundException">Thrown when the specified file does not exist.</exception>
        /// <exception cref="Exception">
        /// Thrown when the file cannot be read or contains invalid format.
        /// </exception>
        /// <example>
        /// <code>
        /// <![CDATA[
        /// Categories category = new Categories();
        /// 
        /// try
        /// {
        ///     events.ReadFromFile(FilePath); //Load categoruies
        ///     
        ///     Console.WriteLine($"Loaded {category.List().Count} categories");
        /// }
        /// catch (FileNotFoundException)
        /// {
        ///     Console.WriteLine("Catgeory file not found");
        /// }
        /// catch (Exception ex)
        /// {
        ///     Console.WriteLine($"Error reading categories: {ex.Message}");
        /// }
        /// ]]>
        /// </code>
        /// </example>
        public void ReadFromFile(String? filepath = null)
        {

            // ---------------------------------------------------------------
            // reading from file resets all the current categories,
            // ---------------------------------------------------------------
            _Categories.Clear();

            // ---------------------------------------------------------------
            // reset default dir/filename to null 
            // ... filepath may not be valid, 
            // ---------------------------------------------------------------
            _DirName = null;
            _FileName = null;

            // ---------------------------------------------------------------
            // get filepath name (throws exception if it doesn't exist)
            // ---------------------------------------------------------------
            filepath = CalendarFiles.VerifyReadFromFileName(filepath, DefaultFileName);

            // ---------------------------------------------------------------
            // If file exists, read it
            // ---------------------------------------------------------------
            _ReadXMLFile(filepath);
            _DirName = Path.GetDirectoryName(filepath);
            _FileName = Path.GetFileName(filepath);
        }

        // ====================================================================
        // save to a file
        // if filepath is not specified, read/save in AppData file
        // ====================================================================

        /// <summary>
        /// Saves the current calendar category data to a file in XML format.
        /// </summary>
        /// <remarks>If the specified file path is null and no previous file information is available, the
        /// method uses a default file name and location.
        /// </remarks>
        /// <param name="filepath">The path to the file where the data will be saved. If null, the method saves to the default location.</param>
        /// /// <exception cref="Exception">
        /// Thrown when the directory does not exist, the file cannot be written, or the file is read-only.
        /// </exception>
        /// <example>
        /// <code>
        /// <![CDATA[
        /// Categories category = new Categories();
        /// 
        /// category.Add("School", Category.CategoryType.Event);
        /// category.Add("Canadian Holidays", Category.CategoryType.Holiday);
        /// categoy.Add("Travel days", Category.CategoryType.AllDayEvent);
        /// 
        /// category.SaveToFile(FilePath);
        /// Console.WriteLine("Categories saved successfully");
        /// ]]>
        /// </code>
        /// </example>

        public void SaveToFile(String? filepath = null)
        {
            // ---------------------------------------------------------------
            // if file path not specified, set to last read file
            // ---------------------------------------------------------------
            if (filepath == null && DirName != null && FileName != null)
            {
                filepath = DirName + "\\" + FileName;
            }

            // ---------------------------------------------------------------
            // just in case filepath doesn't exist, reset path info
            // ---------------------------------------------------------------
            _DirName = null;
            _FileName = null;

            // ---------------------------------------------------------------
            // get filepath name (throws exception if it doesn't exist)
            // ---------------------------------------------------------------
            filepath = CalendarFiles.VerifyWriteToFileName(filepath, DefaultFileName);

            // ---------------------------------------------------------------
            // save as XML
            // ---------------------------------------------------------------
            _WriteXMLFile(filepath);

            // ----------------------------------------------------------------
            // save filename info for later use
            // ----------------------------------------------------------------
            _DirName = Path.GetDirectoryName(filepath);
            _FileName = Path.GetFileName(filepath);
        }

        // ====================================================================
        // set categories to default
        // ====================================================================

        /// <summary>
        /// Resets the group of category by clearing all existing categories and replacing them 
        /// with the standard categories.
        /// </summary>
        /// <remarks>
        /// Any new/custom categories that were previously added will be removed.
        /// </remarks>
        /// <example>
        /// <code>
        /// <![CDATA[
        /// Categories categories = new Categories();
        /// 
        /// // Add a custom category
        /// categories.Add("Exercise", Category.CategoryType.Event);
        /// Console.WriteLine($"Categories after adding: {categories.List().Count}");
        /// 
        /// // Reset back to defaults
        /// categories.SetCategoriesToDefaults();
        /// Console.WriteLine($"Categories after reset: {categories.List().Count}");
        /// 
        /// foreach (Category cat in categories.List())
        /// {
        ///     Console.WriteLine($"  {cat.Id}: {cat.Description}");
        /// }
        /// ]]>
        /// </code>
        /// 
        /// Console output:
        /// <code>
        /// Categories after adding: 10
        /// Categories after reset: 9
        ///   1: School
        ///   2: Personal
        ///   3: VideoGames
        ///   4: Medical
        ///   5: Sleep
        ///   6: Vacation
        ///   7: Travel days
        ///   8: Canadian Holidays
        ///   9: US Holidays
        /// </code>
        /// </example>
        public void SetCategoriesToDefaults()
        {
            // ---------------------------------------------------------------
            // reset any current categories,
            // ---------------------------------------------------------------
            _Categories.Clear();

            // ---------------------------------------------------------------
            // Add Defaults
            // ---------------------------------------------------------------
            Add("School", Category.CategoryType.Event);
            Add("Personal", Category.CategoryType.Event);
            Add("VideoGames", Category.CategoryType.Event);
            Add("Medical", Category.CategoryType.Event);
            Add("Sleep", Category.CategoryType.Event);
            Add("Vacation", Category.CategoryType.AllDayEvent);
            Add("Travel days", Category.CategoryType.AllDayEvent);
            Add("Canadian Holidays", Category.CategoryType.Holiday);
            Add("US Holidays", Category.CategoryType.Holiday);
        }

        // ====================================================================
        // Add category
        // ====================================================================
        private void Add(Category category)
        {
            _Categories.Add(category);
        }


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
        public void Add(String desc, Category.CategoryType type)
        {
            int new_num = 1;
            if (_Categories.Count > 0)
            {
                new_num = (from c in _Categories select c.Id).Max();
                new_num++;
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

        // ====================================================================
        // read from an XML file and add categories to our categories list
        // ====================================================================
        private void _ReadXMLFile(String filepath)
        {

            // ---------------------------------------------------------------
            // read the categories from the xml file, and add to this instance
            // ---------------------------------------------------------------
            try
            {
                XmlDocument doc = new XmlDocument();
                doc.Load(filepath);

                foreach (XmlNode category in doc.DocumentElement.ChildNodes)
                {
                    String id = (((XmlElement)category).GetAttributeNode("ID")).InnerText;
                    String typestring = (((XmlElement)category).GetAttributeNode("type")).InnerText;
                    String desc = ((XmlElement)category).InnerText;

                    Category.CategoryType type;
                    switch (typestring.ToLower())
                    {
                        case "event":
                            type = Category.CategoryType.Event;
                            break;
                        case "alldayevent":
                            type = Category.CategoryType.AllDayEvent;
                            break;
                        case "holiday":
                            type = Category.CategoryType.Holiday;
                            break;
                        case "availability":  
                            type = Category.CategoryType.Availability;
                            break;
                        default:
                            type = Category.CategoryType.Event;
                            break;
                    }

                    this.Add(new Category(int.Parse(id), desc, type));
                }

            }
            catch (Exception e)
            {
                throw new Exception("ReadXMLFile: Reading XML " + e.Message);
            }

        }


        // ====================================================================
        // write all categories in our list to XML file
        // ====================================================================
        private void _WriteXMLFile(String filepath)
        {
            try
            {
                // create top level element of categories
                XmlDocument doc = new XmlDocument();
                doc.LoadXml("<Categories></Categories>");

                // foreach Category, create an new xml element
                foreach (Category cat in _Categories)
                {
                    XmlElement ele = doc.CreateElement("Category");
                    XmlAttribute attr = doc.CreateAttribute("ID");
                    attr.Value = cat.Id.ToString();
                    ele.SetAttributeNode(attr);
                    XmlAttribute type = doc.CreateAttribute("type");
                    type.Value = cat.Type.ToString();
                    ele.SetAttributeNode(type);

                    XmlText text = doc.CreateTextNode(cat.Description);
                    doc.DocumentElement.AppendChild(ele);
                    doc.DocumentElement.LastChild.AppendChild(text);

                }

                // write the xml to FilePath
                doc.Save(filepath);

            }
            catch (Exception e)
            {
                throw new Exception("_WriteXMLFile: Reading XML " + e.Message);
            }

        }

    }
}

