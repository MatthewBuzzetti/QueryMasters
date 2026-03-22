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
    /// <remarks>
    /// The class relies on Database.dbConnection to interact with the underlying database.
    /// It provides functionality to add, delete, update, and retrieve lists of events.
    /// </remarks>
    public class Events
    {
        // No stored connection — always use Database.dbConnection directly
        // Constructor parameter kept for API compatibility only

        // ====================================================================
        // Constructor
        // ====================================================================

        /// <summary>
        /// Constructor for the Events class.
        /// </summary>
        /// <param name="con">Database connection (kept for API compatibility, not stored).</param>
        public Events(DbConnection con)
        {
            // con is intentionally not stored — use Database.dbConnection directly
        }

        // ====================================================================
        // Add Event
        // ====================================================================

        /// <summary>
        /// Adds a new event to the collection with the specified date, category, duration, and details.
        /// </summary>
        /// <param name="date">The date and time when the event occurs.</param>
        /// <param name="category">The category identifier for the event.</param>
        /// <param name="duration">The duration of the event in minutes.</param>
        /// <param name="details">Additional info or description about the event.</param>
        public void Add(DateTime date, int category, Double duration, String details)
        {
            using var cmd = new SQLiteCommand(Database.dbConnection);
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
        public void Delete(int Id)
        {
            using var cmd = new SQLiteCommand(Database.dbConnection);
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
        public List<Event> List()
        {
            var list = new List<Event>();

            using var cmd = new SQLiteCommand(Database.dbConnection);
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
        /// Updates an existing event with new values.
        /// </summary>
        /// <param name="id">The unique ID of the event to update.</param>
        /// <param name="startDateTime">New start date and time.</param>
        /// <param name="durationInMinutes">New duration in minutes.</param>
        /// <param name="details">New event details.</param>
        /// <param name="categoryId">New category ID.</param>
        public void Update(int id, DateTime startDateTime, double durationInMinutes, string details, int categoryId)
        {
            using var cmd = new SQLiteCommand(Database.dbConnection);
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