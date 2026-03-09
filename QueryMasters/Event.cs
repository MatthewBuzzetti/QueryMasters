using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

// ============================================================================
// (c) Sandy Bultena 2018
// * Released under the GNU General Public License
// ============================================================================

namespace Calendar
{
    // ====================================================================
    // CLASS: Event
    //        - An individual event for calendar program
    // ====================================================================
    /// <summary>
    /// Represents a single calendar event, including its start time, duration, details, and category.
    /// </summary>
    /// <remarks> Each event has a unique id, a scheduled start date and time, a duration in minutes,
    /// descriptive details, and a category.
    /// </remarks>
    public class Event
    {
        // =======
        // Private backfield
        // =======
        private readonly int _id;
        private readonly DateTime _startDateTime;
        private int _category;
        private double _durationInMinutes;
        private string _details;

        // ====================================================================
        // Properties
        // ====================================================================


        /// <summary>
        /// Gets the unique identifier for this event.
        /// </summary>
        /// <value>
        /// A positive int that uniquely identifies an event in the collection. Automatically assigned when events are created
        /// </value>
        public int Id 
        {
            get { return _id; }
        }

        /// <summary>
        /// Gets the StartDateTime for this event
        /// </summary>
        /// <value>
        /// A DateTime representing when the event begins. This value is set when the 
        /// event is created
        /// </value>
        public DateTime StartDateTime 
        { 
            get { return _startDateTime; }
        }

        /// <summary>
        /// Gets the duration of this event in minutes
        /// </summary>
        /// <value>
        /// A Double represting the length of the event that is assigned when the event is created.
        /// </value>
        public Double DurationInMinutes 
        {
            get { return _durationInMinutes; }
            set { _durationInMinutes = value; } 
            }

        /// <summary>
        /// Gets additional details about this event. Can be null
        /// </summary>
        /// <value>
        /// A String represting the following details and circumstances of the event upon its creation.
        /// </value>
        public String Details 
        { 
            get { return _details; }
            set { _details = value; }
        }

        /// <summary>
        /// Gets category to categorize this event 
        /// </summary>
        /// <value> 
        /// A integer that is assigned to the specified category upon its creation, used to classify it.
        /// </value>
        public int Category 
        {
            get { return _category; }
            set { _category = value; }
        }

        // ====================================================================
        // Constructor
        //    NB: there is no verification the event category exists in the
        //        categories object
        // ====================================================================

        /// <summary>
        /// Initializes a new instance of the Event class with the specified parameters.
        /// </summary>
        /// <param name="id">The unique identifier for the event. Should be a positive integer.</param>
        /// <param name="date">The start date and time when the event occurs.</param>
        /// <param name="category">
        /// The category ID that this event belongs to. Note: This constructor does not validate 
        /// whether the category ID exists in the Categories collection.
        /// </param>
        /// <param name="duration">The duration of the event in minutes. Should be a non-negative value.</param>
        /// <param name="details">A description or additional information about the event.</param>
        /// <example>
        /// <code>
        /// <![CDATA[
        /// // Create a new event for a team meeting
        /// Event meeting = new Event(
        ///     id: 1,
        ///     date: new DateTime(2024, 2, 10, 9, 0, 0),
        ///     category: 2,
        ///     duration: 60,
        ///     details: "Monthly Meeting"
        /// );
        /// 
        /// Console.WriteLine($"Event: {meeting.Details}");
        /// Console.WriteLine($"Start: {meeting.StartDateTime}");
        /// Console.WriteLine($"Duration: {meeting.DurationInMinutes} minutes");
        /// ]]>
        /// </code>
        /// </example>
        public Event(int id, DateTime date, int category, Double duration, String details)
        {
            this.Id = id;
            this.StartDateTime = date;
            this.Category = category;
            this.DurationInMinutes = duration;
            this.Details = details;
        }

        // ====================================================================
        // Copy constructor - does a deep copy
        // ====================================================================


        /// <summary>
        /// Initializes a new instance of the Event class by creating a deep copy of an existing Event object.
        /// </summary>
        /// <param name="obj">The Event object that is copied. All properties are copied to the new instance.</param>
        /// <remarks>
        /// This copy constructor creates a completely independent copy of the event.
        /// </remarks>
        /// <example>
        /// <code>
        /// <![CDATA[
        /// // Create an original event
        /// Event original = new Event(1, new DateTime(2024, 2, 10, 9, 0, 0), 2, 60, "Team meeting");
        /// 
        /// // Create a copy using the copy constructor
        /// Event copy = new Event(original);
        /// 
        /// // The copy has the same values
        /// Console.WriteLine($"Original: {original.Details} (ID: {original.Id})");
        /// Console.WriteLine($"Copy: {copy.Details} (ID: {copy.Id})");
        /// 
        /// // Both events are independent - they share the same values but are separate objects
        /// ]]>
        /// </code>
        /// </example>
        public Event (Event obj)
        {
            this.Id = obj.Id;
            this.StartDateTime = obj.StartDateTime;
            this.Category = obj.Category;
            this.DurationInMinutes = obj.DurationInMinutes;
            this.Details = obj.Details;
           
        }
    }
}
