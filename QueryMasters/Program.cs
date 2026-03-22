using Calendar;
using System.Reflection.PortableExecutable;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace QueryMasters
{
    internal class Program
    {
        private static HomeCalendar calendar; //Easy for save data when exit

        static void Main(string[] args)
        {
            try
            {
                Menu();
            }
            catch {
                Console.WriteLine("Error in system, press any key to exit.");
                Console.ReadKey();
            }
        }

        static void Menu()
        {
            string dbPath = "./calendar.db";
            string eventsPath = "./CalendarApp/test.calendar";
            HomeCalendar calendar = new HomeCalendar(dbPath, eventsPath, newDB: false);

            bool exit = false;

            while (!exit)
            {
                DisplayMenu();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Clear();
                        Console.WriteLine("Getting All Calendar Items...");
                        var filter = FilterChoices();
                        Thread.Sleep(500); //Fix : Lesser time for sleep
                        var result = calendar.GetCalendarItems(filter.startDate, filter.endDate, filter.filterFlag, filter.categoryID);
                        OrganizeTableInfo(result, filter.filterFlag, filter.categoryID);
                        break;

                    case "2":
                        Console.Clear();
                        Console.WriteLine("Getting Calendar Items by Month...");
                        Thread.Sleep(500); //Fix : Lesser time for sleep
                        var monthFilter = FilterChoices();
                        var result2 = calendar.GetCalendarItemsByMonth(monthFilter.startDate, monthFilter.endDate, monthFilter.filterFlag, monthFilter.categoryID);
                        OrganizeTableInfo(result2, monthFilter.filterFlag, monthFilter.categoryID);
                        break;

                    case "3":
                        Console.Clear();
                        Console.WriteLine("Getting Calendar Items by Category...");
                        Thread.Sleep(500); //Fix : Lesser time for sleep
                        var categoryFilter = FilterChoices();
                        var result3 = calendar.GetCalendarItemsByCategory(categoryFilter.startDate, categoryFilter.endDate, categoryFilter.filterFlag, categoryFilter.categoryID);
                        OrganizeTableInfo(result3, categoryFilter.filterFlag, categoryFilter.categoryID);


                        break;

                    case "4":
                        Console.Clear();
                        Console.WriteLine("Getting Calendar Items by Category and Month....");
                        Thread.Sleep(500); //Fix : Lesser time for sleep
                        var monthCategoryFilter = FilterChoices();
                        var result4 = calendar.GetCalendarDictionaryByCategoryAndMonth(monthCategoryFilter.startDate, monthCategoryFilter.endDate, monthCategoryFilter.filterFlag, monthCategoryFilter.categoryID);
                        OrganizeTableInfo(result4, monthCategoryFilter.filterFlag, monthCategoryFilter.categoryID);
                        break;

                    case "5":
                        Console.Clear();
                        Console.WriteLine("Exiting program");
                        exit = true;
                        break;

                    default:
                        Console.WriteLine("\nError in options selection, please select a valid option or exit with 5\n");
                        break;
                }
            }

        }

        /// <summary>
        /// Displays menu for user so that they can pass in args or displays it through console
        /// </summary>
        static void DisplayMenu()
        {
            StringBuilder menu = new StringBuilder();

            menu.AppendLine("Welcome to Home Calendar - By Matthew Buzzetti:"); //Add colors
            menu.AppendLine("1. All Calendar Items");
            menu.AppendLine("2. Calendar Items by Month");
            menu.AppendLine("3. Calendar Items by Category");
            menu.AppendLine("4. Calendar Items by Month And Category");
            menu.AppendLine("5. Save Data");
            menu.AppendLine("6. Exit");
            menu.Append("Choose an option (1-6): ");

            Console.Write(menu.ToString());
        }


        public static (DateTime? startDate, DateTime? endDate, bool filterFlag, int categoryID) FilterChoices()
        {
            Console.Write("Enter start date (YYYY-MM-DD) or just press Enter for no limit: ");
            string? startInput = Console.ReadLine();
            DateTime? startDate = null;

            if (!string.IsNullOrWhiteSpace(startInput))
            {
                try
                {
                    startDate = DateTime.Parse(startInput);
                }
                catch
                {
                    Console.WriteLine("Invalid date format. Using no start date limit.");
                }

            }

            Console.Write("Enter end date (YYYY-MM-DD) or just  press Enter for no limit: ");
            string? endInput = Console.ReadLine();
            DateTime? endDate = null;

            if (!string.IsNullOrWhiteSpace(endInput))
            {
                try
                {
                    endDate = DateTime.Parse(endInput);
                }
                catch
                {
                    Console.WriteLine("Invalid date format. Using no end date limit.");
                }
            }

            Console.Write("Apply category filter? (true/false): ");
            string filterInput = Console.ReadLine();
            bool filterFlag = false;

            if (bool.TryParse(filterInput, out bool parsedFilter))
                filterFlag = parsedFilter;

            Console.Write("Enter category ID (0 for all categories): ");
            string? categoryInput = Console.ReadLine();
            int categoryID = 0;

            if (int.TryParse(categoryInput, out int parsedCategory))
                categoryID = parsedCategory;

            //space for console
            Console.WriteLine();
            return (startDate, endDate, filterFlag, categoryID);
        }

        // For List<CalendarItem>
        public static void OrganizeTableInfo(List<CalendarItem> calendarData, bool filterFlag, int categoryID)
        {
            StringBuilder table = new StringBuilder();

            table.AppendLine(new string('=', 100));
            table.AppendFormat("{0,-10}{1,-12}{2,-25}{3,-30}{4,-20}", "Cat_ID", "Event_ID", "StartDateTime", "Details", "DurationInMinutes");
            table.AppendLine();
            table.AppendLine(new string('-', 100));


            if (filterFlag && categoryID != 0)
            {
                table.AppendLine($"\nFiltered by Category ID: {categoryID}\n");
            }
            else
            {
                table.AppendLine("\nShowing All Categories\n");
            }

            // Add each calendar item as a row
            foreach (var item in calendarData)
            {
                table.AppendFormat("{0,-10}{1,-12}{2,-25}{3,-30}{4,-20}",
                    item.CategoryID,
                    item.EventID,
                    item.StartDateTime.ToString("yyyy/MM/dd HH:mm"),
                    item.ShortDescription,
                    item.DurationInMinutes);
                table.AppendLine();
            }

            table.AppendLine(new string('=', 100));

            Console.WriteLine(table.ToString());
        }

        // For List<CalendarItemsByMonth>
        public static void OrganizeTableInfo(List<CalendarItemsByMonth> calendarData, bool filterFlag, int categoryID)
        {
            StringBuilder table = new StringBuilder();

            table.AppendLine(new string('=', 100));
            table.AppendLine("Calendar Items By Month");
            table.AppendLine(new string('=', 100));

            foreach (var monthGroup in calendarData)
            {
                table.AppendLine($"\nMonth: {monthGroup.Month}");
                table.AppendLine($"Total Busy Time: {monthGroup.TotalBusyTime} minutes");
                table.AppendLine(new string('-', 100));

                foreach (var item in monthGroup.Items)
                {
                    table.AppendFormat("{0,-10}{1,-12}{2,-25}{3,-30}{4,-20}",
                        item.CategoryID,
                        item.EventID,
                        item.StartDateTime.ToString("yyyy/MM/dd HH:mm"),
                        item.ShortDescription,
                        item.DurationInMinutes);
                    table.AppendLine();
                }
            }

            table.AppendLine(new string('=', 100));
            Console.WriteLine(table.ToString());
        }

        // For List<CalendarItemsByCategory>
        public static void OrganizeTableInfo(List<CalendarItemsByCategory> calendarData, bool filterFlag, int categoryID)
        {
            StringBuilder table = new StringBuilder();

            table.AppendLine(new string('=', 100));
            table.AppendLine("Calendar Items By Category");
            table.AppendLine(new string('=', 100));

            foreach (var categoryGroup in calendarData)
            {
                table.AppendLine($"\nCategory: {categoryGroup.Category}");
                table.AppendLine($"Total Busy Time: {categoryGroup.TotalBusyTime} minutes");
                table.AppendLine(new string('-', 100));

                foreach (var item in categoryGroup.Items)
                {
                    table.AppendFormat("{0,-10}{1,-12}{2,-25}{3,-30}{4,-20}",
                        item.CategoryID,
                        item.EventID,
                        item.StartDateTime.ToString("yyyy/MM/dd HH:mm"),
                        item.ShortDescription,
                        item.DurationInMinutes);
                    table.AppendLine();
                }
            }

            table.AppendLine(new string('=', 100));
            Console.WriteLine(table.ToString());
        }

        //  For List<Dictionary<string, object>> (Month and Category)
        public static void OrganizeTableInfo(List<Dictionary<string, object>> calendarData, bool filterFlag, int categoryID)
        {
            StringBuilder table = new StringBuilder();

            table.AppendLine(new string('=', 100));
            table.AppendLine("Calendar Items By Month and Category");
            table.AppendLine(new string('=', 100));

            foreach (var record in calendarData)
            {
                if (record.ContainsKey("Month"))
                {
                    table.AppendLine($"\nMonth: {record["Month"]}");
                }

                if (record.ContainsKey("TotalBusyTime"))
                {
                    table.AppendLine($"Total Busy Time: {record["TotalBusyTime"]} minutes");
                }

                table.AppendLine(new string('-', 100));

                // Display category totals
                foreach (var kvp in record)
                {
                    if (kvp.Key != "Month" && kvp.Key != "TotalBusyTime" && !kvp.Key.StartsWith("items:"))
                    {
                        table.AppendLine($"  {kvp.Key}: {kvp.Value} minutes");
                    }
                }

                table.AppendLine();
            }

            table.AppendLine(new string('=', 100));
            Console.WriteLine(table.ToString());
        }
    }
}