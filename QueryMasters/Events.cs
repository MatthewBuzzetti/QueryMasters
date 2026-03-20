using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Xml;
using System.Globalization;
using System.Data.SQLite;
using System.Data.Common;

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
        private List<Event> _Events = new List<Event>();
        private DbConnection _connection;   //    *** FIELD TO STORE DATABASE CONNECTION  *** 

        // ======================   NEW STUFF FOR THE DATABASE   ======================


        public Events(DbConnection con)     //    *** CONSTRUCTOR FOR EVENTS, WHICH REQUIRES A DATABASE CONNECTION TO ADD, REMOVE AND RETREIVE  ***    
        {
            _connection = con;
        }

        // ====================================================================
        // Add Event
        // ====================================================================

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
            using var cmd = new SQLiteCommand((SQLiteConnection)_connection);
            cmd.CommandText = @"INSERT INTO events (StartDateTime, CategoryId, DurationInMinutes, Details) 
                        VALUES (@StartDateTime, @CategoryId, @DurationInMinutes, @Details)";
            cmd.Parameters.AddWithValue("@StartDateTime", date.ToString("yyyy-MM-dd HH:mm:ss"));
            cmd.Parameters.AddWithValue("@CategoryId", category);
            cmd.Parameters.AddWithValue("@DurationInMinutes", duration);
            cmd.Parameters.AddWithValue("@Details", details);
            cmd.ExecuteNonQuery();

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

            cmd.CommandText = "DELETE FROM events WHERE Id = @id;";

            cmd.Parameters.AddWithValue("@id", Id);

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

        public void AddEventToDatabase(Event newEvent)
        {
            //string connection = "_";

            var connection = new SQLiteConnection("Data Source=calendar.db;Version=3;");

            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @" 
                INSERT INTO Events,
                (Id, StartDateTime, CategoryId, DurationInMinuites, Details)
                Values
                (@Id, @StartDateTime, @CategoryId, @DurationInMinuites, @Details)";

            command.Parameters.AddWithValue("@Id", newEvent.Id);
            command.Parameters.AddWithValue("@StartDateTime", newEvent.StartDateTime.ToString("yyyy-MM-dd HH:mm:ss"));
            command.Parameters.AddWithValue("@CategoryId", newEvent.Category);
            command.Parameters.AddWithValue("@OurationInMinuites", newEvent.DurationInMinutes);
            command.Parameters.AddWithValue("@Details", newEvent.Details ?? "");

            command.ExecuteNonQuery();

            connection.Close();
        }
    }
}

