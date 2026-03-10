using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Calendar;

// ============================================================================
// (c) Sandy Bultena 2018
// * Released under the GNU General Public License
// ============================================================================

namespace Calendar
{
    // ====================================================================
    // CLASS: CalendarItem
    //        A single calendar item, includes a Category and an Event
    // ====================================================================

    /// <summary>
    /// Represents a single calendar item that combines both a Category and an Event.
    /// </summary>
    /// <remarks>
    /// CalendarItem objects are are returned by methods such as <see cref="HomeCalendar.GetCalendarItems"/> 
    /// in <see cref="CalendarItemsByMonth"/> and <see cref="CalendarItemsByCategory"/> for groupings.
    /// </remarks>
    public class CalendarItem
    {
        /// <summary>
        /// Gets or sets the ID of the category this item belongs to.
        /// </summary>
        /// <value>
        /// An integer corresponding to a valid category ID in the <see cref="Categories"/> collection.
        /// </value>
        public int CategoryID { get; set; }

        /// <summary>
        /// Gets or sets the ID of the event associated with this calendar item.
        /// </summary>
        /// <value>
        /// An integer that uniquely identifies the event within the <see cref="Events"/> collection.
        /// </value>
        public int EventID { get; set; }

        /// <summary>
        /// Gets or sets the start date and time of this calendar item.
        /// </summary>
        /// <value>
        /// A DateTime representing when the event begins.
        /// </value>
        public DateTime StartDateTime { get; set; }

        /// <summary>
        /// Gets or sets the name of the category this item belongs to.
        /// </summary>
        /// <value>
        /// The category description string or null if not assigned.
        /// </value>
        public String? Category { get; set; }

        /// <summary>
        /// Gets or sets a brief description of this calendar item.
        /// </summary>
        /// <value>
        /// The event details string or null if not assigned.
        /// </value>
        public String? ShortDescription { get; set; }

        /// <summary>
        /// Gets or sets the duration of this calendar item.
        /// </summary>
        /// <value>
        /// A double representing the event duration in minutes.
        /// </value>
        public Double DurationInMinutes { get; set; }

        /// <summary>
        /// Gets or sets the cumulative busy time up to and including this calendar item.
        /// </summary>
        /// <value>
        /// A double representing the running total of DurationInMinutes for all items in the the list
        /// </value>
        public Double BusyTime { get; set; }


        /// <summary>
        /// Gets or sets the CategoryType for this item (Event, AllDayEvent, Holiday, Availability).
        /// This is used to determine whether the item should contribute to BusyTime.
        /// </summary>
        public Category.CategoryType CategoryType { get; set; }
    }


    /// <summary>
    /// Represents a group of calendar items that occur within the same month.
    /// These objects are returned by <see cref="HomeCalendar.GetCalendarItemsByMonth"/>.
    /// </summary>
    public class CalendarItemsByMonth
    {
        /// <summary>
        /// Gets or sets the month identifier for this group.
        /// </summary>
        /// <value>
        /// A string in "YYYY/MM" format or null if field isignored.
        /// </value>
        public String? Month { get; set; }
        /// <summary>
        /// Gets or sets the list of calendar items within this month.
        /// </summary>
        /// <value>
        /// A list of <see cref="CalendarItem"/> objects belonging to this month.
        /// </value>

        public List<CalendarItem>? Items { get; set; }

        /// <summary>
        /// Gets or sets the total busy time for all items in this month.
        /// </summary>
        /// <value>
        /// A double representing the sum of DurationInMinutes for all calendar items in this month.
        /// </value>
        public Double TotalBusyTime { get; set; }
    }

    /// <summary>
    /// Represents a group of calendar items that belong to the same category.
    /// These objects are returned by <see cref="HomeCalendar.GetCalendarItemsByCategory"/>.
    /// </summary>

    public class CalendarItemsByCategory
    {
        /// <summary>
        /// Gets or sets the name of the category for this group.
        /// </summary>
        /// <value>
        /// The category description string or null if ignored.
        /// </value>
        public String? Category { get; set; }

        /// <summary>
        /// Gets or sets the list of calendar items within this category.
        /// </summary>
        /// <value>
        /// A list of <see cref="CalendarItem"/> objects belonging to this category,  or null if not assigned.
        /// </value>
        public List<CalendarItem>? Items { get; set; }

        /// <summary>
        /// Gets or sets the total busy time for all items in this category.
        /// </summary>
        /// <value>
        /// A double representing the sum of DurationInMinutes for all calendar items in this category.
        /// </value>
        public Double TotalBusyTime { get; set; }

    }


}
