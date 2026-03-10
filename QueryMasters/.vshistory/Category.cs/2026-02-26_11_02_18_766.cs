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

        //Backing feilds
        private readonly int _id;
        private readonly String _description;
        private readonly CategoryType _type;
        public int Id
        {
            get { return _id; }
            set
            {
                if (value is int)
                    Id = value;
                else
                    throw new ArgumentException("");
            }
        }

        /// <summary>
        /// Gets or sets the description of this category.
        /// </summary>
        /// <value>
        /// A String that describes this info pertaining to this category's description
        /// </value>
        public String Description
        {
            get { return _description; }
            private set
            {
                if (value is string)
                    Description = value;
                else
                    throw new ArgumentException("");

            }
        }

        /// <summary>
        /// Gets or sets the type of this category
        /// </summary>
        /// <value>
        /// A <see cref="CategoryType"/> enum value. Types consist of Event, AllDayEvent, Holiday, and Availability.
        /// </value>
        public CategoryType Type
        {
            get
            {
                return _type;
            }
            private set
            {
                bool exists = Enum.IsDefined(typeof(CategoryType), value);


                if (exists)
                    Type = value;
                else
                    throw new Exception("");


            }
        }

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
            _id = id;
            _description = description;
            this.Type = type;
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
            _id = category.Id; ;
            _description = category.Description;
            this.Type = category.Type;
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

