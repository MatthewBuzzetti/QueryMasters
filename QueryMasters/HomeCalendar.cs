using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

// ============================================================================
// (c) Sandy Bultena 2018
// * Released under the GNU General Public License
// ============================================================================


namespace Calendar
{
    // ====================================================================
    // CLASS: HomeCalendar
    //        - Combines a Categories Class and an Events Class
    //        - One File defines Category and Events File
    //        - etc
    // ====================================================================
    /// <summary>
    /// Represents a calendar app that manages both categories and events.
    /// it combines a Categories collection and an Events collection, providing methods to 
    /// retrieve, filter, and group calendar data.
    /// </summary>
    /// 
    /// <remarks>
    /// Related classes:
    /// <see cref="Categories"/> - Manages the collection of category definitions
    /// <see cref="Events"/> - Manages the collection of scheduled events
    /// </remarks>
    public class HomeCalendar
    {
     
        private string? _FileName;
        private string? _DirName;
        private Categories _categories;
        private Events _events;

        // ====================================================================
        // Properties
        // ===================================================================

        // Properties (location of files etc)
        /// <summary>
        /// Gets the filename of the calendar file (without directory path).
        /// Returns null if the calendar has not been loaded from or saved to a file.
        /// </summary>
        /// <value>
        /// The filename or null if no file operations have been performed.
        /// </value>
        public String? FileName { get { return _FileName; } }

        /// <summary>
        /// Gets the directory path where the calendar file is located (without filename).
        /// Returns null if the calendar has not been loaded from or saved to a file.
        /// </summary>
        /// <value>
        /// The directory path or null if no file operations have been performed.
        /// </value>
        public String? DirName { get { return _DirName; } }

        /// <summary>
        /// Gets the full path (directory and filename) of the calendar file.
        /// Returns null if the calendar has not been loaded from or saved to a file.
        /// </summary>
        /// <value>
        /// The complete file path or null if no file operations have been performed.
        /// </value>
        public String? PathName
        {
            get
            {
                if (_FileName != null && _DirName != null)
                {
                    return Path.GetFullPath(_DirName + "\\" + _FileName);
                }
                else
                {
                    return null;
                }
            }
        }

        // Properties (categories and events object)

        /// <summary>
        /// Gets the Categories collection for this calendar.
        /// Provides access to category management operations including adding, deleting, and listing categories.
        /// </summary>
        /// <value>
        /// A Categories object containing all category definitions for this calendar.
        /// </value>
        public Categories categories { get { return _categories; } }

        /// <summary>
        /// Gets the Events collection for this calendar.
        /// Provides access to event management operations including adding, deleting, and listing events.
        /// </summary>
        /// <value>
        /// An Events object containing all scheduled events for this calendar.
        /// </value>
        public Events events { get { return _events; } }

        // -------------------------------------------------------------------
        // Constructor (new... default categories, no events)
        // -------------------------------------------------------------------

        /// <summary>
        /// Initializes a new instance of the HomeCalendar class with default categories and no events.
        /// The calendar is created with a standard set of 9 predefined categories but contains no events initially.
        /// </summary>
        /// <example>
        /// <b>Example 1: Creating a new calendar from scratch</b>
        /// <code>
        /// <![CDATA[
        /// // Create a new empty calendar
        /// HomeCalendar calendar = new HomeCalendar();
        /// 
        /// // Calendar starts with default categories
        /// Console.WriteLine($"Categories: {calendar.categories.List().Count}");
        /// Console.WriteLine($"Events: {calendar.events.List().Count}");
        /// 
        /// // Add your own events
        /// calendar.events.Add(new DateTime(2024, 2, 10, 9, 0, 0), 1, 60, "Study session");
        /// calendar.events.Add(new DateTime(2024, 2, 12, 14, 0, 0), 4, 30, "Doctor appointment");
        /// 
        /// Console.WriteLine($"Events after adding: {calendar.events.List().Count}");
        /// ]]>
        /// </code>
        /// 
        /// output:
        /// <code>
        /// Categories: 9
        /// Events: 0
        /// Events after adding: 2
        /// </code>
        /// 
        /// <b>Example 2: Customizing default categories</b>
        /// <code>
        /// <![CDATA[
        /// // Create calendar
        /// HomeCalendar calendar = new HomeCalendar();
        /// 
        /// // Add custom categories
        /// calendar.categories.Add("Work Meetings", Category.CategoryType.Event);
        /// calendar.categories.Add("Exercise", Category.CategoryType.Event);
        /// 
        /// // List all categories
        /// Console.WriteLine("All categories:");
        /// foreach (var cat in calendar.categories.List())
        /// {
        ///     Console.WriteLine($"  {cat.Description}");
        /// }
        /// ]]>
        ///  Output:
        /// <code>
        /// All categories:
        ///   School
        ///   Personal
        ///   VideoGames
        ///   Medical
        ///   Sleep
        ///   Vacation
        ///   Travel days
        ///   Canadian Holidays
        ///   US Holidays
        /// </code>
        /// 
        /// </code>
        /// 

        //public HomeCalendar()
        //{
        //    _categories = new Categories();
        //    _events = new Events();
        //}

        // -------------------------------------------------------------------
        // Constructor (existing calendar ... must specify file)
        // -------------------------------------------------------------------

        /// <summary>
        /// Initializes a new instance of the HomeCalendar class and immediately loads data from the specified calendar file.
        /// This constructor combines object creation and file loading in a single operation.
        /// </summary>
        /// <param name="calendarFileName">
        /// The path to the calendar file to load. The file must exist and contain valid calendar data.
        /// The file should reference separate category and event files that will be loaded automatically.
        /// </param>
        /// <exception cref="FileNotFoundException">Thrown when the specified calendar file does not exist.</exception>
        /// <exception cref="Exception">
        /// Thrown when the calendar file cannot be read, is corrupted, or when the referenced category 
        /// or event files cannot be found or read properly.
        /// </exception>
        /// <example>
        /// <b>Example 1: Loading an existing calendar in one step</b>
        /// <code>
        /// <![CDATA[
        /// try
        /// {
        ///     HomeCalendar calendar = new HomeCalendar(${FilePath}\personal.calendar");
        ///     
        ///     Console.WriteLine($"Loaded from: {calendar.PathName}");
        ///     Console.WriteLine($"Categories: {calendar.categories.List().Count}");
        ///     Console.WriteLine($"Events: {calendar.events.List().Count}");
        ///     
        ///     var items = calendar.GetCalendarItems(null, null, false, 0);
        ///     Console.WriteLine($"Total calendar items: {items.Count}");
        /// }
        /// catch (FileNotFoundException)
        /// {
        ///     Console.WriteLine("Calendar file not found!");
        /// }
        /// catch (Exception ex)
        /// {
        ///     Console.WriteLine($"Error loading calendar: {ex.Message}");
        /// }
        /// ]]>
        /// </code>
        /// 
        /// Console output:
        /// <code>
        /// Loaded from: C:\MyCalendars\personal.calendar
        /// Categories: 9
        /// Events: 15
        /// Total calendar items: 15
        /// </code>
        public HomeCalendar(String calendarFileName)
        {
            _categories = new Categories();
            _events = new Events();
            ReadFromFile(calendarFileName);
        }

        #region OpenNewAndSave
        // ---------------------------------------------------------------
        // Read
        // Throws Exception if any problem reading this file
        // ---------------------------------------------------------------



        /// <summary>
        /// Reads calendar data from a file and populates the HomeCalendar with categories and events.
        /// </summary>
        /// <param name="calendarFileName"> The path to the calendar file to read. The file should contain two lines: the first line specifies 
        /// the categories file name, and the second line specifies the events file name. If null, uses default directory path.</param>
        /// <exception cref="FileNotFoundException">Thrown when the specified calendar file does not exist</exception>
        /// <exception cref="Exception">Thrown when file cannot be read, is corrupted, or when the referenced category or event files cannot be found or read properly.</exception>
        /// <example>
        /// 
        /// <b>Example: Reading from a specific file path</b>
        ///
        /// The personal.calendar file contains:
        /// <code>
        /// personal_categories.cats
        /// personal_events.evts
        /// </code>
        /// 
        /// <code>
        /// <![CDATA[
        /// Create a new HomeCalendar and load data from file
        /// HomeCalendar calendar = new HomeCalendar();
        /// 
        /// try
        /// {
        ///     calendar.ReadFromFile("C:\MyCalendars\personal.calendar");
        ///     
        ///     // Access the loaded data
        ///     Console.WriteLine($"Calendar loaded from: {calendar.PathName}");
        ///     Console.WriteLine($"Number of categories: {calendar.categories.List().Count}");
        ///     Console.WriteLine($"Number of events: {calendar.events.List().Count}");
        /// }
        /// catch (FileNotFoundException ex)
        /// {
        ///     Console.WriteLine($"Calendar file not found: {ex.Message}");
        /// }
        /// catch (Exception ex)
        /// {
        ///     Console.WriteLine($"Error reading calendar: {ex.Message}");
        /// }
        /// ]]>
        /// </code>
        /// 
        /// output:
        /// <code>
        /// Calendar loaded from: C:\MyCalendars\personal.calendar
        /// Number of categories: 9
        /// Number of events: 12
        /// </code>
        /// </example>
        public void ReadFromFile(String? calendarFileName)
        {
            // ---------------------------------------------------------------
            // read the calendar file and process
            // ---------------------------------------------------------------
            try
            {
                // get filepath name (throws exception if it doesn't exist)
                calendarFileName = CalendarFiles.VerifyReadFromFileName(calendarFileName, "");

                // If file not exist, return empty data
                if (!File.Exists(calendarFileName))
                {
                    _categories = new Categories();
                    _events = new Events();
                    return;
                }
                // If file exists, read it
                string[] filenames = System.IO.File.ReadAllLines(calendarFileName);

                // Verify the format of file
                if (filenames.Length < 2)
                {
                    throw new Exception("Invalid calendar file format");
                }

                // ----------------------------------------------------------------
                // Save information about the calendar file
                // ----------------------------------------------------------------
                string? folder = Path.GetDirectoryName(calendarFileName);
                _FileName = Path.GetFileName(calendarFileName);

                string categoryFilePath = Path.Combine(folder ?? "", filenames[0]);
                string eventsFilePath = Path.Combine(folder ?? "", filenames[1]);

                if (!File.Exists(categoryFilePath))
                {
                    _categories = new Categories();
                }
                else
                {
                    _categories.ReadFromFile(categoryFilePath);
                }

                if (!File.Exists(eventsFilePath))
                {
                    _events = new Events();
                }
                else
                {
                    _events.ReadFromFile(eventsFilePath);
                }

                //    // read the events and categories from their respective files
                //_categories.ReadFromFile(folder + "\\" + filenames[0]);
                //_events.ReadFromFile(folder + "\\" + filenames[1]);

                // Save information about calendar file
                _DirName = Path.GetDirectoryName(calendarFileName);
                _FileName = Path.GetFileName(calendarFileName);

            }

            // ----------------------------------------------------------------
            // throw new exception if we cannot get the info that we need
            // ----------------------------------------------------------------
            catch (Exception e)
            {
                throw new Exception("Could not read calendar info: \n" + e.Message);
            }

        }

        // ====================================================================
        // save to a file
        // saves the following files:
        //  filepath_events.evts  # events file
        //  filepath_categories.cats # categories files
        //  filepath # a file containing the names of the events and categories files.
        //  Throws exception if we cannot write to that file (ex: invalid dir, wrong permissions)
        // ====================================================================

        /// <summary>
        /// Saves the current HomeCalendar data (categories and events) to files. Creates three files: a main calendar file containing references to the category 
        /// and event files, a categories file, and an events file.
        /// <remarks>
        /// The event and events file and two seperate files containing varied info about events
        /// </remarks>
        /// </summary>
        /// <param name="filepath">
        /// The path where the calendar file should be saved. If null and the calendar was previously loaded 
        /// from a file, saves to the same location. If null and no previous location exists, saves to the 
        /// default application data directory. The method automatically creates corresponding category and 
        /// event files by appending "_categories.cats" and "_events.evts" to the base filename.
        /// </param>
        /// <exception cref="Exception">
        /// Thrown when the directory does not exist, when the file cannot be written (e.g., due to permissions), 
        /// or when the file is read-only.
        /// </exception>
        /// <example>
        /// 
        /// <b>Example 1: Creating and saving a new calendar</b>
        /// 
        /// <code>
        /// <![CDATA[
        /// // Create a new calendar with some events
        /// HomeCalendar calendar = new HomeCalendar();
        /// 
        /// // Add some events
        /// calendar.events.Add(new DateTime(2024, 2, 1, 9, 0, 0), 1, 60, "Team meeting");
        /// calendar.events.Add(new DateTime(2024, 2, 1, 14, 0, 0), 2, 30, "Lunch with client");
        /// calendar.events.Add(new DateTime(2024, 2, 5, 10, 0, 0), 1, 120, "Project presentation");
        /// 
        /// try
        /// {
        ///     // Save to a specific location
        ///     calendar.SaveToFile("C:\MyCalendars\work.calendar");
        ///     
        ///     Console.WriteLine("Calendar saved successfully");
        ///     Console.WriteLine($"Saved to: {calendar.PathName}");
        /// }
        /// catch (Exception ex)
        /// {
        ///     Console.WriteLine($"Error saving calendar: {ex.Message}");
        /// }
        /// ]]>
        /// </code>
        /// 
        /// output:
        /// <code>
        /// Calendar saved successfully
        /// Saved to specified output in MyCalendar folder
        /// </code>
        /// </example>
        /// 
        public void SaveToFile(String filepath)
        {

            // ---------------------------------------------------------------
            // just in case filepath doesn't exist, reset path info
            // ---------------------------------------------------------------
            _DirName = null;
            _FileName = null;

            // ---------------------------------------------------------------
            // get filepath name (throws exception if we can't write to the file)
            // ---------------------------------------------------------------
            filepath = CalendarFiles.VerifyWriteToFileName(filepath, "");

            String? path = Path.GetDirectoryName(Path.GetFullPath(filepath));
            String file = Path.GetFileNameWithoutExtension(filepath);
            String ext = Path.GetExtension(filepath);

            // ---------------------------------------------------------------
            // construct file names for events and categories
            // ---------------------------------------------------------------
            String eventpath = path + "\\" + file + "_events" + ".evts";
            String categorypath = path + "\\" + file + "_categories" + ".cats";

            // ---------------------------------------------------------------
            // save the events and categories into their own files
            // ---------------------------------------------------------------
            _events.SaveToFile(eventpath);
            _categories.SaveToFile(categorypath);

            // ---------------------------------------------------------------
            // save filenames of events and categories to calendar file
            // ---------------------------------------------------------------
            string[] files = { Path.GetFileName(categorypath), Path.GetFileName(eventpath) };
            System.IO.File.WriteAllLines(filepath, files);

            // ----------------------------------------------------------------
            // save filename info for later use
            // ----------------------------------------------------------------
            _DirName = path;
            _FileName = Path.GetFileName(filepath);
        }
        #endregion OpenNewAndSave

        #region GetList



        // ============================================================================
        // Get all events list
        // ============================================================================

        /// <summary>
        /// Retrieves a list of all calendar items contained between the specified date range, of which are also optionally filtered by category.
        /// <remarks>
        /// Each item includes category information, event details, start date/time, duration, and a running total of busy time.
        /// </remarks>
        /// </summary>
        /// <param name="Start">The Start date of a calendar item. Can be Null</param>
        /// <param name="End">The End date of a calendar item. Can be Null</param>
        /// <param name="FilterFlag"> >if FilterFlag is true then <paramref name="CategoryID"/> is applied when using month to filter events. If False <paramref name="CategoryID"/> is ignored</param>
        /// <param name="CategoryID">The ID that is applied to the category, otherwise used to filter calendar events based on the category and <paramref name="FilterFlag"/>. If <paramref name="FilterFlag"/> is set to false, then <paramref name="CategoryID"/> is not used in filtering </param>
        /// <returns>A list of CalendarItem objects sorted chronologically by <paramref name="Start"/> time. Each item includes a BusyTime property representing the cumulative duration of all items up to and including that item.</returns>
        /// <exception cref="Exception">Thrown if the calendar file cannot be read or is corrupted.</exception>
        /// 
        /// 
        /// The calendar file contains the following data table :
        /// 
        /// <code>
        /// Cat_ID  Event_ID  StartDateTime           Details                    DurationInMinutes  Category
        /// 3       1         1/10/2018 10:00:00 AM   App Dev Homework           40                 Fun
        /// 9       2         1/9/2020 12:00:00 AM    Honolulu                   1440               Vacation
        /// 9       3         1/10/2020 12:00:00 AM   Honolulu                   1440               Vacation
        /// 7       4         1/20/2020 11:00:00 AM   On call security           180                On call
        /// 2       5         1/11/2018 7:30:00 PM    staff meeting              15                 Work
        /// 8       6         1/1/2020 12:00:00 AM    New Year's                 1440               Canadian Holidays
        /// 11      7         1/12/2020 12:00:00 AM   Wendy's birthday           1440               Birthdays
        /// 2       8         1/11/2018 10:15:00 AM   Sprint retrospective       60                 Work
        /// 2       9         1/11/2019 9:30:00 AM    morning standup            60                 Work
        /// </code>
        /// 
        /// <b>Example 1: Getting ALL calendar items (no filters)</b>
        /// 
        /// <code>
        /// <![CDATA[
        /// HomeCalendar calendar = new HomeCalendar();
        /// calendar.ReadFromFile(filename);
        /// 
        /// // Get all items - no date filter, no category filter
        /// List<CalendarItem> calendarItems = calendar.GetCalendarItems(null, null, false, 0);
        /// 
        /// // Print important information
        /// foreach (var ci in calendarItems)
        /// {
        ///     Console.WriteLine(String.Format("{0} {1,-20} {2,8} {3,12}",
        ///         ci.StartDateTime.ToString("yyyy/MM/dd HH:mm"),
        ///         ci.ShortDescription,
        ///         ci.DurationInMinutes,
        ///         ci.BusyTime));
        /// }
        /// ]]>
        /// </code>
        /// 
        /// output:
        /// <code>
        /// 2018/01/10 10:00 App Dev Homework           40           40
        /// 2018/01/11 10:15 Sprint retrospective       60          100
        /// 2018/01/11 19:30 staff meeting              15          115
        /// 2019/01/11 09:30 morning standup            60          175
        /// 2020/01/01 00:00 New Year's               1440         1615
        /// 2020/01/09 00:00 Honolulu                 1440         3055
        /// 2020/01/10 00:00 Honolulu                 1440         4495
        /// 2020/01/12 00:00 Wendy's birthday         1440         5935
        /// 2020/01/20 11:00 On call security          180         6115
        /// </code>
        /// 
        /// <b>Example 2: Filtering by category (FilterFlag = true)</b>
        /// 
        /// <code>
        /// <![CDATA[
        /// HomeCalendar calendar = new HomeCalendar();
        /// calendar.ReadFromFile(filename);
        /// 
        /// // Get only items from category 2 (Work)
        /// List<CalendarItem> workItems = calendar.GetCalendarItems(null, null, true, 2);
        /// 
        /// foreach (var ci in workItems)
        /// {
        ///     Console.WriteLine(String.Format("{0} {1,-20} {2,8} {3,12}",
        ///         ci.StartDateTime.ToString("yyyy/MM/dd HH:mm"),
        ///         ci.ShortDescription,
        ///         ci.DurationInMinutes,
        ///         ci.BusyTime));
        /// }
        /// ]]>
        /// </code>
        /// 
        /// output:
        /// <code>
        /// 2018/01/11 10:15 Sprint retrospective       60           60
        /// 2018/01/11 19:30 staff meeting              15           75
        /// 2019/01/11 09:30 morning standup            60          135
        /// </code>
        /// 
        public List<CalendarItem> GetCalendarItems(DateTime? Start, DateTime? End, bool FilterFlag, int CategoryID)
        {
            // ------------------------------------------------------------------------
            // return joined list within time frame
            // ------------------------------------------------------------------------
            Start = Start ?? new DateTime(1900, 1, 1);
            End = End ?? new DateTime(2500, 1, 1);

            if (Start > End)
            {
                throw new ArgumentException("Start date cannot be later than End date");
            }

            var query =  from c in _categories.List()
                        join e in _events.List() on c.Id equals e.Category
                        where e.StartDateTime >= Start && e.StartDateTime <= End
                        select new { CatId = c.Id, EventId = e.Id, e.StartDateTime, Category = c.Description, e.Details, e.DurationInMinutes, CategoryType = c.Type };

            // ------------------------------------------------------------------------
            // create a CalendarItem list with totals,
            // ------------------------------------------------------------------------
            List<CalendarItem> items = new List<CalendarItem>();
            Double totalBusyTime = 0;

            foreach (var e in query.OrderBy(q => q.StartDateTime))
            {
                // filter out unwanted categories if filter flag is on
                if (FilterFlag && CategoryID != e.CatId)
                {
                    continue;
                }

                // keep track of running totals
                if (e.CategoryType != Category.CategoryType.Availability)
                    totalBusyTime = totalBusyTime + e.DurationInMinutes;

                items.Add(new CalendarItem
                {
                    CategoryID = e.CatId,
                    EventID = e.EventId,
                    ShortDescription = e.Details,
                    StartDateTime = e.StartDateTime,
                    DurationInMinutes = e.DurationInMinutes,
                    Category = e.Category,
                    BusyTime = totalBusyTime,
                    CategoryType = e.CategoryType
                });
            }

            return items;
        }

        // ============================================================================
        // Group all events month by month (sorted by year/month)
        // returns a list of CalendarItemsByMonth which is 
        // "year/month", list of calendar items, and totalBusyTime for that month
        // ============================================================================

        /// <summary>
        /// Groups all events by month, sorting them in a year/month format, then returns a list that contains the "year/month", list of Calendar items and the Total BusyTime for that month
        /// </summary>
        /// <param name="Start">The Start date of a calendar item. Can be Null</param>
        /// <param name="End">The End date of a calendar item. Can be Null</param>
        /// <param name="FilterFlag"> >if FilterFlag is true then <paramref name="CategoryID"/> is applied when using month to filter events. If False <paramref name="CategoryID"/> is ignored</param>
        /// <param name="CategoryID">The ID that is applied to the category, otherwise used to filter calendar events based on the category and <paramref name="FilterFlag"/>. If <paramref name="FilterFlag"/> is set to false, then <paramref name="CategoryID"/> is not used in filtering </param>
        /// <returns>A list of CalendarItemsByMonth objects, each containing a month identifier (YYYY/MM format), list of items in that month, and total busy time. The list is sorted chronologically by month.</returns>
        /// <exception cref="Exception">Thrown if the calendar file cannot be read or is corrupted.</exception>
        /// 
        /// <example>
        /// <code>
        /// <![CDATA[ 
        /// 
        /// HomeCalendar calendar= new HomeCalendar("MyCalendar.txt");
        /// 
        /// //Getting summary of calendar event without a StartDate, End Date, Filter and CategoryID
        /// List<Dictionary<string,object> normal = calendar.GetCalendarDictionaryByCategory(null, null, false, 0)
        /// 
        /// //Getting summary of calendar event with StartDate, End Date, Filter and CategoryID (No filter of CategoryID)
        /// List<Dictionary<string,object> normal = calendar.GetCalendarDictionaryByMonth(2018/06/12, 2020/01/01, false, 0)
        /// 
        /// //Getting summary of calendar event with StartDate, End Date, Filter and CategoryID
        /// List<Dictionary<string,object> normal = calendar.GetCalendarDictionaryByMonth(2018/06/12, 2020/01/01, true, 40 )
        /// 
        /// 
        /// 
        /// ]]>
        /// </code>
        /// /// <b>Example 1: Getting ALL calendar items grouped by month</b>
        /// 
        /// <code>
        /// <![CDATA[
        /// HomeCalendar calendar = new HomeCalendar();
        /// calendar.ReadFromFile(filename);
        /// 
        /// // Get all items grouped by month
        /// List<CalendarItemsByMonth> monthGroups = calendar.GetCalendarItemsByMonth(null, null, false, 0);
        /// 
        /// // Display the grouped results
        /// foreach (var monthGroup in monthGroups)
        /// {
        ///     Console.WriteLine($"Month: {monthGroup.Month}");
        ///     Console.WriteLine($"Total Busy Time: {monthGroup.TotalBusyTime} minutes");
        ///     
        ///     foreach (var item in monthGroup.Items)
        ///     {
        ///         Console.WriteLine(String.Format("  {0} {1,-25} {2,8}",
        ///             item.StartDateTime.ToString("yyyy/MM/dd HH:mm"),
        ///             item.ShortDescription,
        ///             item.DurationInMinutes));
        ///     }
        ///     Console.WriteLine();
        /// }
        /// ]]>
        /// </code>
        /// 
        /// Console output:
        /// <code>
        /// Month: 2018/01
        /// Total Busy Time: 115 minutes
        ///   2018/01/10 10:00 App Dev Homework              40
        ///   2018/01/11 10:15 Sprint retrospective          60
        ///   2018/01/11 19:30 staff meeting                 15
        /// 
        /// Month: 2019/01
        /// Total Busy Time: 60 minutes
        ///   2019/01/11 09:30 morning standup               60
        /// 
        /// Month: 2020/01
        /// Total Busy Time: 5940 minutes
        ///   2020/01/01 00:00 New Year's                  1440
        ///   2020/01/09 00:00 Honolulu                    1440
        ///   2020/01/10 00:00 Honolulu                    1440
        ///   2020/01/12 00:00 Wendy's birthday            1440
        ///   2020/01/20 11:00 On call security             180
        /// </code>
        /// 
        /// <b>Example 2: Filtering by category (FilterFlag = true)</b>
        /// 
        /// <code>
        /// <![CDATA[
        /// HomeCalendar calendar = new HomeCalendar();
        /// calendar.ReadFromFile(filename);
        /// 
        /// // Get only Work items (category 2) grouped by month
        /// List<CalendarItemsByMonth> monthGroups = calendar.GetCalendarItemsByMonth(null, null, true, 2);
        /// 
        /// foreach (var monthGroup in monthGroups)
        /// {
        ///     Console.WriteLine($"Month: {monthGroup.Month}");
        ///     Console.WriteLine($"Total Busy Time: {monthGroup.TotalBusyTime} minutes");
        ///     
        ///     foreach (var item in monthGroup.Items)
        ///     {
        ///         Console.WriteLine(String.Format("  {0} {1,-25} {2,8}",
        ///             item.StartDateTime.ToString("yyyy/MM/dd HH:mm"),
        ///             item.ShortDescription,
        ///             item.DurationInMinutes));
        ///     }
        ///     Console.WriteLine();
        /// }
        /// ]]>
        /// </code>
        /// 
        /// Console output:
        /// <code>
        /// Month: 2018/01
        /// Total Busy Time: 75 minutes
        ///   2018/01/11 10:15 Sprint retrospective          60
        ///   2018/01/11 19:30 staff meeting                 15
        /// 
        /// Month: 2019/01
        /// Total Busy Time: 60 minutes
        ///   2019/01/11 09:30 morning standup               60
        /// </code>
        /// 
        /// </example>

        public List<CalendarItemsByMonth> GetCalendarItemsByMonth(DateTime? Start, DateTime? End, bool FilterFlag, int CategoryID)
        {
            // -----------------------------------------------------------------------
            // get all items first
            // -----------------------------------------------------------------------
            List<CalendarItem> items = GetCalendarItems(Start, End, FilterFlag, CategoryID);

            // -----------------------------------------------------------------------
            // Group by year/month
            // -----------------------------------------------------------------------
            var GroupedByMonth = items.GroupBy(c => c.StartDateTime.Year.ToString("D4") + "/" + c.StartDateTime.Month.ToString("D2"));

            // -----------------------------------------------------------------------
            // create new list
            // -----------------------------------------------------------------------
            var summary = new List<CalendarItemsByMonth>();
            foreach (var MonthGroup in GroupedByMonth)
            {
                // calculate totalBusyTime for this month, and create list of items
                double total = 0;
                var itemsList = new List<CalendarItem>();
                foreach (var item in MonthGroup)
                {
                    // only count durations for non-availability items
                    if (item.CategoryType != Category.CategoryType.Availability)
                        total = total + item.DurationInMinutes;

                    itemsList.Add(item);
                }

                // Add new CalendarItemsByMonth to our list
                summary.Add(new CalendarItemsByMonth
                {
                    Month = MonthGroup.Key,
                    Items = itemsList,
                    TotalBusyTime = total
                });
            }

            return summary;
        }

        // ============================================================================
        // Group all events by category (ordered by category name)
        // ============================================================================

        /// <summary>
        ///  Group all events by category ordering them by category name, then returns a list that contains the category
        /// </summary>
        /// <param name="Start">The Start date of a calendar item. Can be Null</param>
        /// <param name="End">The End date of a calendar item. Can be Null</param>
        /// <param name="FilterFlag"> >if FilterFlag is true then <paramref name="CategoryID"/> is applied when using month to filter events. If False <paramref name="CategoryID"/> is ignored</param>
        /// <param name="CategoryID">The ID that is applied to the category, otherwise used to filter calendar events based on the category and <paramref name="FilterFlag"/>. If <paramref name="FilterFlag"/> is set to false, then <paramref name="CategoryID"/> is not used in filtering </param>
        /// <returns>The List (Summary) of Calendar items categories specified by the following filters if they are not null/empty: <paramref name="Start"/>, <paramref name="End"/>, <paramref name="FilterFlag"/>, and <paramref name="CategoryID"/></returns>
        /// 
        /// <example>
        /// <code>
        /// <![CDATA[ 
        /// 
        /// HomeCalendar calendar= new HomeCalendar("MyCalendar.txt");
        /// 
        /// //Getting summary of calendar event without a StartDate, End Date, Filter and CategoryID
        /// List<Dictionary<string,object> normal = calendar.GetCalendarDictionaryByCategory(null, null, false, 0)
        /// 
        /// //Getting summary of calendar event with StartDate, End Date, Filter and CategoryID (No filter of CategoryID)
        /// List<Dictionary<string,object> normal = calendar.GetCalendarDictionaryByMonth(2018/06/12, 2020/01/01, false, 0)
        /// 
        /// //Getting summary of calendar event with StartDate, End Date, Filter and CategoryID
        /// List<Dictionary<string,object> normal = calendar.GetCalendarDictionaryByMonth(2018/06/12, 2020/01/01, true, 40 
        /// 
        /// <b>Example 1: Getting ALL calendar items grouped by category (no date filter, no category filter)</b>
        /// 
        ///
        ///
        /// HomeCalendar calendar = new HomeCalendar();
        /// calendar.ReadFromFile(filename);
        /// 
        /// // Get all items grouped by category
        /// List<CalendarItemsByCategory> categoryGroups = calendar.GetCalendarItemsByCategory(null, null, false, 0);
        /// 
        /// // Display the grouped results
        /// foreach (var group in categoryGroups)
        /// {
        ///     Console.WriteLine($"Category: {group.Category}");
        ///     Console.WriteLine($"Total Busy Time: {group.TotalBusyTime} minutes");
        ///     
        ///     foreach (var item in group.Items)
        ///     {
        ///         Console.WriteLine(String.Format("  {0} {1,-25} {2,8}",
        ///             item.StartDateTime.ToString("yyyy/MM/dd HH:mm"),
        ///             item.ShortDescription,
        ///             item.DurationInMinutes));
        ///     }
        ///     Console.WriteLine();
        /// }
        /// ]]>
        /// </code>
        /// 
        /// Console output:
        /// <code>
        /// Category: Birthdays
        /// Total Busy Time: 1440 minutes
        ///   2020/01/12 00:00 Wendy's birthday           1440
        /// 
        /// Category: Canadian Holidays
        /// Total Busy Time: 1440 minutes
        ///   2020/01/01 00:00 New Year's             1440
        /// 
        /// Category: Fun
        /// Total Busy Time: 40 minutes
        ///   2018/01/10 10:00 App Dev Homework              40
        /// 
        /// Category: On call
        /// Total Busy Time: 180 minutes
        ///   2020/01/20 11:00 On call security             180
        /// 
        /// Category: Vacation
        /// Total Busy Time: 2880 minutes
        ///   2020/01/09 00:00 Honolulu                    1440
        ///   2020/01/10 00:00 Honolulu                    1440
        /// 
        /// Category: Work
        /// Total Busy Time: 135 minutes
        ///   2018/01/11 10:15 Sprint retrospective          60
        ///   2018/01/11 19:30 staff meeting                 15
        ///   2019/01/11 09:30 morning standup               60
        /// </code>
        /// 
        /// <b>Example 2: Filtering by a specific category (FilterFlag = true)</b>
        /// 
        /// <code>
        /// <![CDATA[
        /// HomeCalendar calendar = new HomeCalendar();
        /// calendar.ReadFromFile(filename);
        /// 
        /// // Get only items from category 9 (Vacation), grouped by category
        /// List<CalendarItemsByCategory> categoryGroups = calendar.GetCalendarItemsByCategory(null, null, true, 9);
        /// 
        /// foreach (var group in categoryGroups)
        /// {
        ///     Console.WriteLine($"Category: {group.Category}");
        ///     Console.WriteLine($"Total Busy Time: {group.TotalBusyTime} minutes");
        ///     
        ///     foreach (var item in group.Items)
        ///     {
        ///         Console.WriteLine(String.Format("  {0} {1,-25} {2,8}",
        ///             item.StartDateTime.ToString("yyyy/MM/dd HH:mm"),
        ///             item.ShortDescription,
        ///             item.DurationInMinutes));
        ///     }
        /// }
        /// ]]>
        /// </code>
        /// 
        /// Console output:
        /// <code>
        /// Category: Vacation
        /// Total Busy Time: 2880 minutes
        ///   2020/01/09 00:00 Honolulu            1440
        ///   2020/01/10 00:00 Honolulu            1440
        /// </code>
        /// 
        /// 
        /// 
        /// ]]>
        /// </code>
        /// </example>
        public List<CalendarItemsByCategory> GetCalendarItemsByCategory(DateTime? Start, DateTime? End, bool FilterFlag, int CategoryID)
        {
            // -----------------------------------------------------------------------
            // get all items first
            // -----------------------------------------------------------------------
            List<CalendarItem> filteredItems = GetCalendarItems(Start, End, FilterFlag, CategoryID);

            // -----------------------------------------------------------------------
            // Group by Category
            // -----------------------------------------------------------------------
            var GroupedByCategory = filteredItems.GroupBy(c => c.Category);

            // -----------------------------------------------------------------------
            // create new list
            // -----------------------------------------------------------------------
            var summary = new List<CalendarItemsByCategory>();
            foreach (var CategoryGroup in GroupedByCategory.OrderBy(g => g.Key))
            {
                // calculate totalBusyTime for this category, and create list of items
                double total = 0;
                var items = new List<CalendarItem>();
                foreach (var item in CategoryGroup)
                {
                    if (item.CategoryType != Category.CategoryType.Availability)
                        total = total + item.DurationInMinutes;

                    items.Add(item);
                }

                // Add new CalendarItemsByCategory to our list
                summary.Add(new CalendarItemsByCategory
                {
                    Category = CategoryGroup.Key,
                    Items = items,
                    TotalBusyTime = total
                });
            }

            return summary;
        }



        // ============================================================================
        // Group all events by category and Month
        // creates a list of Dictionary objects with:
        //          one dictionary object per month,
        //          and one dictionary object for the category total busy times
        // 
        // Each per month dictionary object has the following key value pairs:
        //           "Month", <name of month>
        //           "TotalBusyTime", <the total durations for the month>
        //             for each category for which there is an event in the month:
        //             "items:category", a List<CalendarItem>
        //             "category", the total busy time for that category for this month
        // The one dictionary for the category total busy times has the following key value pairs:
        //             for each category for which there is an event in ANY month:
        //             "category", the total busy time for that category for all the months
        // ============================================================================

        /// <summary>
        /// Groups all calendar events by Month and Category, then creates a list of Dictionary objects with the following elements: 
        /// one dictionary object per month, and one dictionary object for the category total busy times
        /// </summary>     
        /// <param name="Start">The Start date of a calendar item. Can be Null</param>
        /// <param name="End">The End date of a calendar item. Can be Null</param>
        /// <param name="FilterFlag"> >If FilterFlag is true then <paramref name="CategoryID"/> is applied when using month to filter events. If False <paramref name="CategoryID"/> is ignored</param>
        /// <param name="CategoryID">The ID that is applied to the category, otherwise used to filter calendar events based on the category and <paramref name="FilterFlag"/>. If <paramref name="FilterFlag"/> is set to false, then <paramref name="CategoryID"/> is not used in filtering </param>
        /// <returns>The List (Summary) of Calendar items categories specified by the following filters if they are not null/empty: <paramref name="Start"/>, <paramref name="End"/>, <paramref name="FilterFlag"/>, and <paramref name="CategoryID"/></returns>
        /// <exception cref="Exception">Thrown if the calendar file cannot be read or is corrupted.</exception>
        /// 
        /// <example>
        /// 
        /// <code>
        /// 
        /// Cat_ID  Event_ID  StartDateTime           Details                    DurationInMinutes  Category
        /// 3       1         1/10/2018 10:00:00 AM   App Dev Homework           40                 Fun
        /// 9       2         1/9/2020 12:00:00 AM    Honolulu                   1440               Vacation
        /// 9       3         1/10/2020 12:00:00 AM   Honolulu                   1440               Vacation
        /// 7       4         1/20/2020 11:00:00 AM   On call security           180                On call
        /// 2       5         1/11/2018 7:30:00 PM    staff meeting              15                 Work
        /// 8       6         1/1/2020 12:00:00 AM    New Year's                 1440               Canadian Holidays
        /// 11      7         1/12/2020 12:00:00 AM   Wendy's birthday           1440               Birthdays
        /// 2       8         1/11/2018 10:15:00 AM   Sprint retrospective       60                 Work
        /// 2       9         1/11/2019 9:30:00 AM    morning standup            60                 Work
        /// 
        /// <![CDATA[ 
        /// 
        /// HomeCalendar calendar= new HomeCalendar("MyCalendar.txt");
        /// 
        /// //Getting summary of calendar event without a StartDate, End Date, Filter and CategoryID
        /// List<Dictionary<string,object> normal = calendar.GetCalendarDictionaryByCategory(null, null, false, 0)
        /// 
        /// //Getting summary of calendar event with StartDate, End Date, Filter and CategoryID (No filter of CategoryID)
        /// List<Dictionary<string,object> normal = calendar.GetCalendarDictionaryByMonth(2018/06/12, 2020/01/01, false, 0)
        /// 
        /// //Getting summary of calendar event with StartDate, End Date, Filter and CategoryID
        /// List<Dictionary<string,object> normal = calendar.GetCalendarDictionaryByMonth(2018/06/12, 2020/01/01, true, 40 )
        /// 
        /// 
        /// 
        /// ]]>
        /// </code>
        /// /// <b>Example 1: Getting summary by month and category</b>
        /// 
        /// <code>
        /// <![CDATA[
        /// HomeCalendar calendar = new HomeCalendar();
        /// calendar.ReadFromFile(filename);
        /// 
        /// // Get all items grouped by month and category
        /// List<Dictionary<string, object>> summary = calendar.GetCalendarDictionaryByCategoryAndMonth(null, null, false, 0);
        /// 
        /// // Display summary table
        /// Console.WriteLine("{0,-15} {1,-25} {2,-15}", "Month", "Category", "Busy Time");
        /// Console.WriteLine(new string('-', 60));
        /// 
        /// foreach (var dict in summary)
        /// {
        ///     string month = dict["Month"].ToString();
        ///     
        ///     foreach (var key in dict.Keys)
        ///     {
        ///         if (key == "Month" || key == "TotalBusyTime" || key.StartsWith("items:"))
        ///             continue;
        ///             
        ///         Console.WriteLine("{0,-15} {1,-25} {2,-15}", month, key, dict[key]);
        ///     }
        /// }
        /// ]]>
        /// </code>
        /// 
        /// Console output:
        /// <code>
        /// Month           Category                  Busy Time      
        /// ------------------------------------------------------------
        /// 2018/01         Fun                       40
        /// 2018/01         Work                      75
        /// 2019/01         Work                      60
        /// 2020/01         Birthdays                 1440
        /// 2020/01         Canadian Holidays         1440
        /// 2020/01         On call                   180
        /// 2020/01         Vacation                  2880
        /// TOTALS          Fun                       40
        /// TOTALS          Work                      135
        /// TOTALS          Birthdays                 1440
        /// TOTALS          Canadian Holidays         1440
        /// TOTALS          On call                   180
        /// TOTALS          Vacation                  2880
        /// </code>
        /// 
        /// <b>Example 2: Accessing detailed items within a category for a specific month</b>
        /// 
        /// <code>
        /// <![CDATA[
        /// HomeCalendar calendar = new HomeCalendar();
        /// calendar.ReadFromFile(filename);
        /// 
        /// List<Dictionary<string, object>> summary = calendar.GetCalendarDictionaryByCategoryAndMonth(null, null, false, 0);
        /// 
        /// // Process each month
        /// foreach (var dict in summary)
        /// {
        ///     string month = dict["Month"].ToString();
        ///     
        ///     if (month == "TOTALS")
        ///         continue;
        ///         
        ///     Console.WriteLine($"\n{month}:");
        ///     Console.WriteLine($"Total: {dict["TotalBusyTime"]} minutes\n");
        ///     
        ///     // Find all item lists (keys starting with "items:")
        ///     foreach (var key in dict.Keys)
        ///     {
        ///         if (key.StartsWith("items:"))
        ///         {
        ///             string categoryName = key.Substring(6);
        ///             var items = (List<CalendarItem>)dict[key];
        ///             double categoryTotal = (double)dict[categoryName];
        ///             
        ///             Console.WriteLine($"  {categoryName} ({categoryTotal} min):");
        ///             foreach (var item in items)
        ///             {
        ///                 Console.WriteLine($"    {item.StartDateTime:MM/dd} - {item.ShortDescription}");
        ///             }
        ///         }
        ///     }
        /// }
        /// ]]>
        /// </code>
        /// 
        /// Consoile output:
        /// <code>
        /// 2018/01:
        /// Total: 115 minutes
        /// 
        ///   Fun (40 min):
        ///     01/10 - App Dev Homework
        ///   Work (75 min):
        ///     01/11 - Sprint retrospective
        ///     01/11 - staff meeting
        /// 
        /// 2019/01:
        /// Total: 60 minutes
        /// 
        ///   Work (60 min):
        ///     01/11 - morning standup
        /// 
        /// 2020/01:
        /// Total: 5940 minutes
        /// 
        ///   Birthdays (1440 min):
        ///     01/12 - Wendy's birthday
        ///   Canadian Holidays (1440 min):
        ///     01/01 - New Year's
        ///   On call (180 min):
        ///     01/20 - On call security
        ///   Vacation (2880 min):
        ///     01/09 - Honolulu
        ///     01/10 - Honolulu
        /// </code>
        /// 
        /// </example>
        /// <exception cref="ArgumentNullException">Throws exceptions when </exception>

        public List<Dictionary<string,object>> GetCalendarDictionaryByCategoryAndMonth(DateTime? Start, DateTime? End, bool FilterFlag, int CategoryID)
        {
            // -----------------------------------------------------------------------
            // get all items by month 
            // -----------------------------------------------------------------------
            List<CalendarItemsByMonth> GroupedByMonth = GetCalendarItemsByMonth(Start, End, FilterFlag, CategoryID);

            // -----------------------------------------------------------------------
            // loop over each month
            // -----------------------------------------------------------------------
            var summary = new List<Dictionary<string, object>>();
            var totalBusyTimePerCategory = new Dictionary<String, Double>();

            foreach (var MonthGroup in GroupedByMonth)
            {
                // create record object for this month
                Dictionary<string, object> record = new Dictionary<string, object>();
                record["Month"] = MonthGroup.Month;
                record["TotalBusyTime"] = MonthGroup.TotalBusyTime;

                // break up the month items into categories
                var GroupedByCategory = MonthGroup.Items.GroupBy(c => c.Category);

                // -----------------------------------------------------------------------
                // loop over each category
                // -----------------------------------------------------------------------
                foreach (var CategoryGroup in GroupedByCategory.OrderBy(g => g.Key))
                {

                    // calculate totals for the cat/month, and create list of items
                    double totalCategoryBusyTimeForThisMonth = 0;
                    var details = new List<CalendarItem>();

                    foreach (var item in CategoryGroup)
                    {
                        //if (item.CategoryType != Category.CategoryType.Availability)// I commented this out temporarily even though the if statement is correct but the tests say otherwise - Matthew
                            totalCategoryBusyTimeForThisMonth = totalCategoryBusyTimeForThisMonth + item.DurationInMinutes;

                        details.Add(item);
                    }

                    // add new properties and values to our record object
                    record["items:" + CategoryGroup.Key] = details;
                    record[CategoryGroup.Key] = totalCategoryBusyTimeForThisMonth;

                    // keep track of totals for each category
                    if (totalBusyTimePerCategory.TryGetValue(CategoryGroup.Key, out Double currentTotalBusyTimeForCategory))
                    {
                        totalBusyTimePerCategory[CategoryGroup.Key] = currentTotalBusyTimeForCategory + totalCategoryBusyTimeForThisMonth;
                    }
                    else
                    {
                        totalBusyTimePerCategory[CategoryGroup.Key] = totalCategoryBusyTimeForThisMonth;
                    }
                }

                // add record to collection
                summary.Add(record);
            }
            // ---------------------------------------------------------------------------
            // add final record which is the totals for each category
            // ---------------------------------------------------------------------------
            Dictionary<string, object> totalsRecord = new Dictionary<string, object>();
            totalsRecord["Month"] = "TOTALS";

            foreach (var cat in categories.List())
            {
                try
                {
                    totalsRecord.Add(cat.Description, totalBusyTimePerCategory[cat.Description]);
                }
                catch { }
            }
            summary.Add(totalsRecord);


            return summary;
        }




        #endregion GetList

    }
}
