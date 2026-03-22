using System;
using System.Collections.Generic;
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
    //        - Read / write to database
    //        - etc
    // ====================================================================

    

    /// <summary>
    /// Represents a collection of calendar events that are managed and persisted using an SQLite database.
    /// </summary>
    /// 
    /// <remarks>
    /// The class relies on a database connection to interact with the underlying database. 
    /// It provides functionality to add, delete, update, and retrieve lists of events.
    /// </remarks>
    /// 
    /// <example>
    /// <code>
    /// <![CDATA[
    /// 
    /// // Initialize with an open database connection
    /// Events events = new Events(conn);
    /// 
    /// // Add a new event
    /// events.Add(DateTime.Now, 1, 60, "Team Sync");
    /// 
    /// // Retrieve stored events
    /// List<Event> allEvents = events.List();
    /// 
    /// // Print all retrieved events
    /// foreach (Event evt in allEvents)
    /// {
    ///     Console.WriteLine($"Event {evt.Id}: {evt.Details} at {evt.StartDateTime}");
    /// }
    /// 
    /// ]]>
    /// </code>
    /// </example>
    public class Events
    {

        private DbConnection _connection;

        // ====================================================================
        // Constructor
        // ====================================================================

        /// <summary>
        /// Constructor for the Events class
        /// </summary>
        /// <param name="con">Database connection</param>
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
        /// <param name="duration">The duration of the event, in minutes. Must be a non-negative value.</param>
        /// <param name="details">Additional info or description about the event. Can be empty if field is ignored/not filled.</param>
        /// <example>
        /// <code>
        /// <![CDATA[
        /// Events events = new Events(conn);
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
        /// <example>
        /// <code>
        /// <![CDATA[
        /// Events events = new Events(conn);
        /// events.Add(DateTime.Now, 1, 60, "Meeting");
        /// events.Add(DateTime.Now.AddDays(1), 2, 30, "Code review");
        /// 
        /// int event1 = events.List()[0].Id;
        /// 
        /// events.Delete(event1);
        /// 
        /// ]]>
        /// </code>
        /// </example>
        public void Delete(int Id)
        {
            using var cmd = new SQLiteCommand((SQLiteConnection)_connection);
            cmd.CommandText = "DELETE FROM events WHERE Id = @id;";
            cmd.Parameters.AddWithValue("@id", Id);
            cmd.ExecuteNonQuery();
        }

        // ====================================================================
        // Return list of Events
        // ====================================================================

        /// <summary>
        /// Returns a list of all events stored in the database, sorted by Id.
        /// </summary>
        /// <returns>A list of Event objects.</returns>
        /// <example>
        /// <code>
        /// <![CDATA[
        /// Events events = new Events(conn);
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
                string details = reader.IsDBNull(2) ? null : reader.GetString(2);
                double duration = reader.GetDouble(3);
                int categoryId = reader.GetInt32(4);

                DateTime startDateTime = DateTime.Parse(dateTimeString);

                list.Add(new Event(id, startDateTime, categoryId, duration, details));
            }

            return list;
        }

        // ====================================================================
        // Update Event
        // ====================================================================

        /// <summary>
        /// Method used to update a specified event 
        /// </summary>
        /// <param name="id">The unique ID of the event</param>
        /// <param name="startDateTime">Date time</param>
        /// <param name="durationInMinutes">Duration in minutes</param>
        /// <param name="details">Event details</param>
        /// <param name="categoryId">The category ID</param>
        /// <example>
        /// <code>
        /// <![CDATA[
        /// 
        /// // Create an Events object 
        /// Events events = new Events(conn);
        /// 
        /// // Get an existing event (for example, first one)
        /// Event existingEvent = events.List().FirstOrDefault();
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
        /// else
        /// {
        ///     Console.WriteLine("No events found to update.");
        /// }
        /// 
        /// ]]>
        /// </code>
        /// </example>
        public void Update(int id, DateTime startDateTime, double durationInMinutes, string details, int categoryId)
        {
            using var cmd = new SQLiteCommand((SQLiteConnection)_connection);
            cmd.CommandText = @"
                UPDATE events
                SET StartDateTime = @startDateTime, 
                    DurationInMinutes = @durationInMinutes, 
                    Details = @details, 
                    CategoryId = @categoryId
                WHERE Id = @id";

            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@startDateTime", startDateTime);
            cmd.Parameters.AddWithValue("@durationInMinutes", durationInMinutes);
            cmd.Parameters.AddWithValue("@details", details);
            cmd.Parameters.AddWithValue("@categoryId", categoryId);
            cmd.ExecuteNonQuery();
        }
    }
}