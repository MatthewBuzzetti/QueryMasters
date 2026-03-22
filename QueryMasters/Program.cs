using Calendar;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Data.SQLite;
using static System.Net.Mime.MediaTypeNames;

namespace QueryMasters
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Menu();
            // ===================================================================
            // REBUILD testDBInput.db - Run this once, then comment it out
            // ===================================================================

            string solutionDir = @"C:\Users\matth\source\repos\QueryMasters\TestCalendarApp";
            string testDBPath = System.IO.Path.Combine(solutionDir, "testDBInput.db");
            Console.WriteLine($"Creating database at: {testDBPath}");

            // Delete old database
            if (System.IO.File.Exists(testDBPath))
            {
                System.IO.File.Delete(testDBPath);
                Console.WriteLine("Deleted old database");
            }

            // Create new database (this creates 9 default categories)
            Database.newDatabase(testDBPath);
            Console.WriteLine("Created new database with 9 default categories");

            // Add additional categories to get to 13 total
            Categories categories = new Categories(Database.dbConnection, false);
            categories.Add("Wellness days", Category.CategoryType.Availability); // ID 10
            categories.Add("Birthdays", Category.CategoryType.Event);      // ID 11
            categories.Add("Travel days", Category.CategoryType.AllDayEvent); // ID 12
            categories.Add("Non Standard", Category.CategoryType.Event);   // ID 13

            Console.WriteLine($"Total categories: {categories.List().Count}");

            // Now manually insert events with SPECIFIC IDs
            using (var cmd = new SQLiteCommand(Database.dbConnection))
            {
                // Event ID 1: Dummy (will be deleted to make next ID start at 2)
                cmd.CommandText = "INSERT INTO events (Id, StartDateTime, CategoryId, DurationInMinutes, Details) VALUES (1, '2000-01-01', 1, 1, 'dummy')";
                cmd.ExecuteNonQuery();

                cmd.CommandText = "DELETE FROM events WHERE Id = 1";
                cmd.ExecuteNonQuery();

                // Event ID 2: Honolulu (Vacation = CategoryID 9 now)
                cmd.CommandText = "INSERT INTO events (StartDateTime, CategoryId, DurationInMinutes, Details) VALUES ('2020-01-09 00:00:00', 9, 1440, 'Honolulu')";
                cmd.ExecuteNonQuery();

                // Event ID 3: Honolulu Day 2 (Vacation = CategoryID 9)
                cmd.CommandText = "INSERT INTO events (StartDateTime, CategoryId, DurationInMinutes, Details) VALUES ('2020-01-10 00:00:00', 9, 1440, 'Honolulu')";
                cmd.ExecuteNonQuery();

                // Event ID 4: On call security (On call = CategoryID 7)
                cmd.CommandText = "INSERT INTO events (StartDateTime, CategoryId, DurationInMinutes, Details) VALUES ('2020-01-20 11:00:00', 7, 180, 'On call security')";
                cmd.ExecuteNonQuery();

                // Event ID 5: staff meeting (Work = CategoryID 6 now)
                cmd.CommandText = "INSERT INTO events (StartDateTime, CategoryId, DurationInMinutes, Details) VALUES ('2018-01-11 19:30:00', 6, 15, 'staff meeting')";
                cmd.ExecuteNonQuery();

                // Event ID 6: New Year's (Canadian Holidays)
                cmd.CommandText = "INSERT INTO events (StartDateTime, CategoryId, DurationInMinutes, Details) VALUES ('2020-01-01 00:00:00', 8, 1440, 'New Year''s')";
                cmd.ExecuteNonQuery();

                // Event ID 7: Wendy's birthday (Birthdays)
                cmd.CommandText = "INSERT INTO events (StartDateTime, CategoryId, DurationInMinutes, Details) VALUES ('2020-01-12 00:00:00', 11, 1440, 'Wendy''s birthday')";
                cmd.ExecuteNonQuery();

                // Event ID 8: Sprint retrospective (Work)
                cmd.CommandText = "INSERT INTO events (StartDateTime, CategoryId, DurationInMinutes, Details) VALUES ('2018-01-11 10:15:00', 10, 60, 'Sprint retrospective')";
                cmd.ExecuteNonQuery();

                // Event ID 9: training (Work)
                cmd.CommandText = "INSERT INTO events (StartDateTime, CategoryId, DurationInMinutes, Details) VALUES ('2019-01-11 09:30:00', 10, 60, 'training')";
                cmd.ExecuteNonQuery();
            }

            // But we still need Event ID 1 for the Fun category!
            // Need to INSERT with explicit ID
            using (var cmd = new SQLiteCommand(Database.dbConnection))
            {
                cmd.CommandText = "INSERT INTO events (Id, StartDateTime, CategoryId, DurationInMinutes, Details) VALUES (1, '2018-01-10 10:00:00', 3, 40, 'App Dev Homework')";
                cmd.ExecuteNonQuery();
            }

            // Verify
            Events events = new Events(Database.dbConnection);
            Console.WriteLine($"\nTotal events: {events.List().Count}");
            Console.WriteLine("\nEvents:");
            foreach (var evt in events.List())
            {
                Console.WriteLine($"  ID {evt.Id}: {evt.StartDateTime:yyyy-MM-dd HH:mm} - {evt.Details} (CategoryId {evt.Category})");
            }

            Database.CloseDatabaseAndReleaseFile();

            Console.WriteLine("\n✅ testDBInput.db rebuilt successfully with exact IDs!");
            Console.WriteLine("Comment out this code and run your tests!");

            // ===================================================================
            // Comment out the above code after running once!
            // ===================================================================
        }


        static void Menu()
        {
            string dbPath = "./calendar.db";
            string eventsPath = "./CalendarApp/test.calendar";
            HomeCalendar calendar = new HomeCalendar(dbPath, newDB: false);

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
                        Thread.Sleep(2000);
                        var result = calendar.GetCalendarItems(filter.startDate, filter.endDate, filter.filterFlag, filter.categoryID);
                        OrganizeTableInfo(result, filter.filterFlag, filter.categoryID);
                        break;

                    case "2":
                        Console.Clear();
                        Console.WriteLine("Getting Calendar Items by Month...");
                        Thread.Sleep(2000);
                        var monthFilter = FilterChoices();
                        var result2 = calendar.GetCalendarItemsByMonth(monthFilter.startDate, monthFilter.endDate, monthFilter.filterFlag, monthFilter.categoryID);
                        OrganizeTableInfo(result2, monthFilter.filterFlag, monthFilter.categoryID);
                        break;

                    case "3":
                        Console.Clear();
                        Console.WriteLine("Getting Calendar Items by Category...");
                        Thread.Sleep(2000);
                        var categoryFilter = FilterChoices();
                        var result3 = calendar.GetCalendarItemsByCategory(categoryFilter.startDate, categoryFilter.endDate, categoryFilter.filterFlag, categoryFilter.categoryID);
                        OrganizeTableInfo(result3, categoryFilter.filterFlag, categoryFilter.categoryID);


                        break;

                    case "4":
                        Console.Clear();
                        Console.WriteLine("Getting Calendar Items by Category and Month....");
                        Thread.Sleep(2000);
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
            menu.AppendLine("5. Exit");
            menu.Append("Choose an option (1-5): ");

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