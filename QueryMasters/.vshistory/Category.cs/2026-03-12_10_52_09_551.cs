using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// ============================================================================
// (c) Sandy Bultena 2018
// * Released under the GNU General Public License
// ============================================================================

namespace Calendar
{
    // ====================================================================
    // CLASS: Category
    //        - An individual category for Calendar program
    //        - Valid category types: Event,AllDayEvent,Holiday
    // ====================================================================
    /// <summary>
    /// Represents a category used to classify events in the calendar system.
    /// </summary>
    /// <remarks>
    /// Categories are managed by the <see cref="Categories"/> collection class. 
    /// Each category has a unique id a description, and a type that determines 
    /// how events in that category are handled.
    /// </remarks>

    public class Category
    {
        // ====================================================================
        // Properties
        // ====================================================================
        /// <summary>
        /// Gets or sets the unique id for this category.
        /// </summary>
        /// <value>
        /// An integer that uniquely classifies this category within the <see cref="Categories"/> collection.
        /// </value>

        public int Id { get; }

        /// <summary>
        /// Gets or sets the description of this category.
        /// </summary>
        /// <value>
        /// A String that describes this info pertaining to this category's description
        /// </value>
        public String Description { get;}

        /// <summary>
        /// Gets or sets the type of this category
        /// </summary>
        /// <value>
        /// A <see cref="CategoryType"/> enum value. Types consist of Event, AllDayEvent, Holiday, and Availability.
        /// </value>
        public CategoryType Type { get; set; } //I left this as public for now due to contridiction between unit tests and solution build errors -Matthew 

        /// <summary>
        /// Defines the possible types a category can be assigned.
        /// The category type determines how events within that category are displayed and handled.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description><b>Event</b> - A standard timed event with a specific start time and duration </description></item>
        /// <item><description><b>AllDayEvent</b> - An event that spans an entire day with a duration of 1440 minutes (Max duration in minutes) .</description></item>
        /// <item><description><b>Holiday</b> - A recognized holiday that spans an entire day </description></item>
        /// <item><description><b>Availability</b> - Represents a block of time indicating free time.</description></item>
        /// </list>
        /// </remarks>
        public enum CategoryType
        {
            Event,
            AllDayEvent,
            Holiday,
            Availability
        };

        // ====================================================================
        // Constructor
        // ====================================================================

        /// <summary>
        /// Initializes a new instance of the Category class with the specified id, description, and optional type.
        /// </summary>
        /// <param name="id">The unique identifier for this category.</param>
        /// <param name="description">The name or description of the category.</param>
        /// <param name="type"></param>
        /// <example>
        /// <code>
        /// <![CDATA[
        /// 
        /// Category school = new Category(1, "School"); 
        /// Category vacation = new Category(6, "Vacation", Category.CategoryType.AllDayEvent);
        /// Category holiday = new Category(8, "Canadian Holidays", Category.CategoryType.Holiday);
        /// 
        /// Console.WriteLine($"{school.Description}: {school.Type}");
        /// Console.WriteLine($"{vacation.Description}: {vacation.Type}");
        /// Console.WriteLine($"{holiday.Description}: {holiday.Type}");
        /// ]]>
        /// </code>
        /// 
        /// Console output:
        /// <code>
        /// School: Event
        /// Vacation: AllDayEvent
        /// Canadian Holidays: Holiday
        /// </code>
        /// </example>
        public Category(int id, String description, CategoryType type = CategoryType.Event)
        {
            if (description == null)
                throw new ArgumentNullException(nameof(description), "Description cannot be null.");

            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Description cannot be empty.", nameof(description));

            if (!Enum.IsDefined(typeof(CategoryType), type))
                throw new ArgumentException($"Invalid category type: {type}", nameof(type));

            Id = id;
            Description = description;
            Type = type;
        }

        // ====================================================================
        // Copy Constructor
        // ====================================================================

        /// <summary>
        /// Initializes a new instance of the Category class by creating a copy of Category object.
        /// </summary>
        /// <param name="category">The Category object to copy. All properties are copied to the new instance.</param>
        /// <example>
        /// <code>
        /// <![CDATA[
        /// Category original = new Category(1, "School", Category.CategoryType.Event);
        /// Category copy = new Category(original);
        /// 
        /// Console.WriteLine($"Original: {original.Id} - {original.Description}");
        /// Console.WriteLine($"Copy:{copy.Id} - {copy.Description}");
        /// ]]>
        /// </code>
        /// </example>
        public Category(Category category)
        {
            if (category == null)
                throw new ArgumentNullException(nameof(category), "Category to copy cannot be null.");

            this.Id = category.Id;;
            this.Description = category.Description;
            this.Type = category.Type;
        }

        public bool Update(int id, string newDescription, Category.CategoryType newType)
        {
            if (!Enum.IsDefined(typeof(CategoryType), newType))
                return false;

            int index = _Categories.FindIndex(c => c.Id == id);
            if (index < 0)
            {
                return false;
            }

            Category updatedCategory = new Category(id, newDescription, newType);
            _Categories[index] = updatedCategory;
            return true;


            return false;
        }
        // ====================================================================
        // String version of object
        // ====================================================================
        /// <summary>
        /// Returns the description of the category in string format.
        /// </summary>
        /// <returns>The category's Description string.</returns>
        public override string ToString()
        {
            return Description;
        }

    }
}

