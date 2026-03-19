using System.Data.Common;
using System.Data.SQLite;
using System.Globalization;
using System.Xml;
// ============================================================================
// (c) Sandy Bultena 2018
// * Released under the GNU General Public License
// ============================================================================

namespace Calendar
{
    // ====================================================================
    // CLASS: Events
    //        - A collection of Event items,
    //        - Read / write to file
    //        - etc
    // ====================================================================

    /// <summary>
    /// Represents a collection of calendar events that can be managed in memory and persisted to or loaded from a file.
    /// </summary>
    /// <remarks>The class contains info about the most recently used file and directory, which can be accessed via the FileName and DirName properties.
    /// </remarks>
    public class Events
    {
        private static String DefaultFileName = "calendar.txt";
        private List<Event> _Events = new List<Event>();
        private string _FileName;
        private string _DirName;
        private DbConnection _connection;   //    *** FIELD TO STORE DATABASE CONNECTION  *** 

        // ======================   NEW STUFF FOR THE DATABASE   ======================


        /// <summary>
        /// Constructor for the Events class
        /// </summary>
        /// <param name="con"></param>
        /// <example>
        /// <code>
        /// <![CDATA[
        /// // Create Events object using the connection
        /// Events events = new Events(conn);
        ///
        /// // Now you can work with events (list, add, update, delete, etc.)
        /// List<Event> allEvents = events.List();
        ///
        /// foreach (Event evt in allEvents)
        /// {
        ///     Console.WriteLine($"Event {evt.Id}: {evt.Details}");
        /// }
        /// ]]>
        /// </code>
        /// </example>
        public Events(DbConnection con)      
        {
            _connection = con;
        }


        /// <summary>
        /// Method that connects to the database and retreives all the events
        /// </summary>
        /// <param name="con"></param>
        private void _LoadFromDatabase(DbConnection con)    // ***  LOAD THE EVENTS FROM THE DATABASE  ***
        {

        }

        /// ====================== ====================== ======================



        // ====================================================================
        // Properties
        // ==================================================
        //
        //
        // ==================

        /// <summary>
        /// Gets the filename of the events file.
        /// </summary>
        /// <value>The filename or null.</value>
        public String FileName { get { return _FileName; } }

        /// <summary>
        /// Gets the directory path where the events file is located 
        /// Returns null if no files been loaded or saved.
        /// </summary>
        /// <value>The directory path or null.</value>
        public String DirName { get { return _DirName; } }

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
        /// format, an exception is thrown.</remarks>
        /// <param name="filepath">The path to the file to read event categories from. If null or not specified, the method reads from the
        /// default application data file.</param>
        ///  /// <exception cref="FileNotFoundException">Thrown when the specified file does not exist.</exception>
        /// <exception cref="Exception">
        /// Thrown when the file cannot be read or contains invalid format.
        /// </exception>
        /// <example>
        /// <code>
        /// <![CDATA[
        /// Events events = new Events();
        /// 
        /// try
        /// {
        ///     // Load events from file
        ///     events.ReadFromFile(@"C:\MyCalendars\work_events.evts");
        ///     
        ///     Console.WriteLine($"Loaded {events.List().Count} events");
        ///     Console.WriteLine($"From: {events.DirName}\{events.FileName}");
        /// }
        /// catch (FileNotFoundException)
        /// {
        ///     Console.WriteLine("Events file not found");
        /// }
        /// catch (Exception ex)
        /// {
        ///     Console.WriteLine($"Error reading events: {ex.Message}");
        /// }
        /// ]]>
        /// </code>
        /// </example>
        public void ReadFromFile(String filepath = null)
        {

            // ---------------------------------------------------------------
            // reading from file resets all the current Events,
            // so clear out any old definitions
            // ---------------------------------------------------------------
            _Events.Clear();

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
            // read the Events from the xml file
            // ---------------------------------------------------------------
            _ReadXMLFile(filepath);

            // ----------------------------------------------------------------
            // save filename info for later use?
            // ----------------------------------------------------------------
            _DirName = Path.GetDirectoryName(filepath);
            _FileName = Path.GetFileName(filepath);

        }

        // ====================================================================
        // save to a file
        // if filepath is not specified, read/save in AppData file
        // ====================================================================

        /// <summary>
        /// Saves the current calendar data to a file in XML format.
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
        /// Events events = new Events();
        /// 
        /// events.Add(new DateTime(2024, 2, 10, 9, 0, 0), 1, 60, "Meeting");
        /// events.Add(new DateTime(2024, 2, 10, 14, 30, 0), 2, 120, "Presentation");
        /// events.Add(new DateTime(2024, 2, 15, 10, 0, 0), 4, 30, "Dentist appointment");
        /// 
        ///  events.SaveToFile(FilePath);
        /// Console.WriteLine("Events saved successfully");
        /// ]]>
        /// </code>
        /// </example>
        public void SaveToFile(String filepath = null)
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
        // Add Event
        // ====================================================================

        private void Add(Event exp)
        {
            _Events.Add(exp);
        }

        /// <summary>
        /// Adds a new event to the collection with the specified date, category, duration, and details.
        /// </summary>
        /// <remarks>The new event is assigned a unique identifier automatically. This method does not
        /// validate whether the category exists; ensure that the provided category is valid before calling.</remarks>
        /// <param name="date">The date and time when the event occurred.</param>
        /// <param name="category">The category identifier for the event. Has to correspond to a valid category.</param>
        /// <param name="duration">The duration of the event, in hours. Must be a non-negative value.</param>
        /// <param name="details">Additional info or description about the event. Can be empty if field is ignored/not filled.</param>
        /// <example>
        /// <code>
        /// <![CDATA[
        /// Events events = new Events();
        /// 
        /// events.Add(new DateTime(2024, 2, 10, 9, 0, 0), 1, 60, "Meeting");
        /// events.Add(new DateTime(2024, 2, 10, 14, 30, 0), 2, 120, "Presentation");
        /// events.Add(new DateTime(2024, 2, 15, 10, 0, 0), 4, 30, "Dentist appointment");
        /// 
        /// ]]>
        /// </code>
        /// </example>
        public void Add(DateTime date, int category, Double duration, String details)
        {
            int new_id = 1;

            // if we already have Events, set ID to max
            if (_Events.Count > 0)
            {
                new_id = (from e in _Events select e.Id).Max();
                new_id++;
            }

            _Events.Add(new Event(new_id, date, category, duration, details));

        }

        // ====================================================================
        // Delete Event
        // ====================================================================

        /// <summary>
        /// Removes the event with the specified id from the collection.
        /// </summary>
        /// <param name="Id">The unique id of the event to remove.</param>
        /// example>
        /// <code>
        /// <![CDATA[
        /// Events events = new Events();
        /// events.Add(DateTime.Now, 1, 60, "Meeting");
        /// events.Add(DateTime.Now.AddDays(1), 2, 30, "Code review");
        /// 
        /// int event1 = events.List()[0].Id;
        /// 
        /// events.delete(event1)
        /// 
        /// 
        /// ]]>
        /// </code>
        /// </example>
        public void Delete(int Id)
        {
            int i = _Events.FindIndex(x => x.Id == Id);
            if (i != -1) // this makes it so that it only delets an event if the id is found (if its not neg 1) - Matthew
                _Events.RemoveAt(i);


            using var cmd = new SQLiteCommand((SQLiteConnection)_connection);
            cmd.CommandText =
            @"
                    DELETE FROM events WHERE CategoryId = @id;
                    
            ";

                cmd.ExecuteNonQuery();
            
  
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
        public List<Event> List()
        {
            var list = new List<Event>();

            using var cmd = new SQLiteCommand((SQLiteConnection)_connection);
            cmd.CommandText = @"
                SELECT Id, StartDateTime, Details, DurationInMinutes, CategoryId
                FROM events
                ORDER BY Id";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                int id = reader.GetInt32(0);
                string dateTimeString = reader.GetString(1);
                string details = reader.IsDBNull(2) ? string.Empty : reader.GetString(2);
                double duration = reader.GetDouble(3);
                int categoryId = reader.GetInt32(4);

                DateTime startDateTime = DateTime.Parse(dateTimeString);

                list.Add(new Event(id, startDateTime, categoryId, duration, details));
            }

            return list;
        }

        private void _ReadXMLFile(String filepath)
        {


            try
            {
                XmlDocument doc = new XmlDocument();
                doc.Load(filepath);

                // Loop over each Event
                foreach (XmlNode Event in doc.DocumentElement.ChildNodes)
                {
                    // set default Event parameters
                    int id = int.Parse((((XmlElement)Event).GetAttributeNode("ID")).InnerText);
                    String description = "";
                    DateTime date = DateTime.Parse("2000-01-01");
                    int category = 0;
                    Double DurationInMinutes = 0.0;

                    // get Event parameters
                    foreach (XmlNode info in Event.ChildNodes)
                    {
                        switch (info.Name)
                        {
                            case "StartDateTime":
                                date = DateTime.ParseExact(info.InnerText, "M/d/yyyy h:mm:ss tt", System.Globalization.CultureInfo.InvariantCulture);
                                break;
                            case "DurationInMinutes":
                                DurationInMinutes = Double.Parse(info.InnerText);
                                break;
                            case "Details":
                                description = info.InnerText;
                                break;
                            case "Category":
                                category = int.Parse(info.InnerText);
                                break;
                        }
                    }

                    // have all info for Event, so create new one
                    this.Add(new Event(id, date, category, DurationInMinutes, description));

                }

            }
            catch (Exception e)
            {
                throw new Exception("ReadFromFileException: Reading XML " + e.Message);
            }
        }


        // ====================================================================
        // write to an XML file
        // if filepath is not specified, read/save in AppData file
        // ====================================================================
        private void _WriteXMLFile(String filepath)
        {
            // ---------------------------------------------------------------
            // loop over all categories and write them out as XML
            // ---------------------------------------------------------------
            try
            {
                // create top level element of Events
                XmlDocument doc = new XmlDocument();
                doc.LoadXml("<Events></Events>");

                // foreach Category, create an new xml element
                foreach (Event exp in _Events)
                {
                    // main element 'Event' with attribute ID
                    XmlElement ele = doc.CreateElement("Event");
                    XmlAttribute attr = doc.CreateAttribute("ID");
                    attr.Value = exp.Id.ToString();
                    ele.SetAttributeNode(attr);
                    doc.DocumentElement.AppendChild(ele);

                    // child attributes (date, description, DurationInMinutes, category)
                    XmlElement d = doc.CreateElement("StartDateTime");
                    XmlText dText = doc.CreateTextNode(exp.StartDateTime.ToString("M/d/yyyy h:mm:ss tt", CultureInfo.InvariantCulture));
                    ele.AppendChild(d);
                    d.AppendChild(dText);

                    XmlElement de = doc.CreateElement("Details");
                    XmlText deText = doc.CreateTextNode(exp.Details);
                    ele.AppendChild(de);
                    de.AppendChild(deText);

                    XmlElement a = doc.CreateElement("DurationInMinutes");
                    XmlText aText = doc.CreateTextNode(exp.DurationInMinutes.ToString());
                    ele.AppendChild(a);
                    a.AppendChild(aText);

                    XmlElement c = doc.CreateElement("Category");
                    XmlText cText = doc.CreateTextNode(exp.Category.ToString());
                    ele.AppendChild(c);
                    c.AppendChild(cText);

                }

                // write the xml to FilePath
                doc.Save(filepath);

            }
            catch (Exception e)
            {
                throw new Exception("SaveToFileException: Reading XML " + e.Message);
            }
        }


        /// <summary>
        /// Method used to update a specified event 
        /// </summary>
        /// <param name="id"> The unique ID of the event </param>
        /// <param name="startDateTime">Date time</param>
        /// <param name="durationInMinutes"> Duration in minutes </param>
        /// <param name="details"> Event details </param>
        /// <param name="categoryId"> The category ID </param>
        /// <example>
        /// <code>
        /// <![CDATA[
        /// 
        /// // Create an Events object 
        /// Events events = new Events(conn);
        /// 
        /// 
        /// // Get an existing event (for example, first one)
        /// Event existingEvent = events.List().FirstOrDefault();
        /// 
        /// 
        /// if (existingEvent != null)
        /// {
        ///     // Update the event
        ///     events.Update(
        ///         id: existingEvent.Id,
        ///         startDateTime: DateTime.Now.AddDays(1).ToString("yyyy-MM-dd HH:mm:ss"),
        ///         durationInMinutes: 120,
        ///         details: "Updated team meeting",
        ///         categoryId: 2
        ///     );
        ///
        ///     Console.WriteLine("Event updated successfully.");
        /// }
        /// 
        /// else
        /// {
        ///     Console.WriteLine("No events found to update.");
        /// }
        /// 
        /// ]]>
        /// </code>
        /// </example>
        public void Update(int id, string startDateTime, float durationInMinutes, string details, int categoryId)
        {
            using var cmd = new SQLiteCommand((SQLiteConnection)_connection);
            cmd.CommandText =
            @"
                  UPDATE events
                  SET StartDateTime = @startDateTime, DurationInMinutes = @durationInMinutes, Details = @details, CategoryId = @categoryId
                  WHERE Id = @id;
  
                ";

            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@startDateTime", startDateTime);
            cmd.Parameters.AddWithValue("@durationInMinutes", durationInMinutes);
            cmd.Parameters.AddWithValue("@details", details);
            cmd.Parameters.AddWithValue("@categoryId", categoryId);
            cmd.ExecuteNonQuery();
        }

    }
}

