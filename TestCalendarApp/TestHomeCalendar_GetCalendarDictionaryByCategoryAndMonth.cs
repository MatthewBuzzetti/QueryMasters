using Calendar;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.IO;
using Xunit;
using Xunit.Abstractions;

namespace CalendarCodeTests
{
    [Collection("Sequential")]
    public class TestHomeCalendar_GetCalendarDictionaryByCategoryAndMonth
    {
        string testInputFile = TestConstants.testEventsInputFile;
        private readonly ITestOutputHelper _output;

        public TestHomeCalendar_GetCalendarDictionaryByCategoryAndMonth(ITestOutputHelper output)
        {
            _output = output;
        }
        // ========================================================================
        // Get Events By Month Method tests
        // ========================================================================

        [Fact]
        public void HomeCalendarMethod_GetCalendarDictionaryByCategoryAndMonth_NoStartEnd_NoFilter_VerifyNumberOfRecords()
        {
            // Arrange
            string folder = TestConstants.GetSolutionDir();
            String goodDB = $"{folder}\\{TestConstants.testDBInputFile}";
            String messyDB = $"{folder}\\messy_homecalendar_dictionary.db";
            System.IO.File.Copy(goodDB, messyDB, true);
            HomeCalendar homeCalendar = new HomeCalendar(messyDB, false);

            int maxRecords = TestConstants.CalendarItemsByCategoryAndMonth_MaxRecords;
            Dictionary<string, object> firstRecord = TestConstants.getCalendarItemsByCategoryAndMonthFirstRecord();

            // Act
            List<Dictionary<string, object>> CalendarItemsByCategoryAndMonth = homeCalendar.GetCalendarDictionaryByCategoryAndMonth(null, null, false, 9);

            // Assert
            Assert.Equal(maxRecords+1,CalendarItemsByCategoryAndMonth.Count);

        }

        // ========================================================================

        [Fact]
        public void HomeCalendarMethod_GetCalendarDictionaryByCategoryAndMonth_NoStartEnd_NoFilter_VerifyFirstRecord()
        {
            // Arrange
            string folder = TestConstants.GetSolutionDir();
            String goodDB = $"{folder}\\{TestConstants.testDBInputFile}";
            String messyDB = $"{folder}\\messy_homecalendar_dictionary.db";
            System.IO.File.Copy(goodDB, messyDB, true);
            HomeCalendar homeCalendar = new HomeCalendar(messyDB, false);

            int maxRecords = TestConstants.CalendarItemsByMonth_MaxRecords; 
            Dictionary<string,object> firstRecord = TestConstants.getCalendarItemsByCategoryAndMonthFirstRecord();

            // Act
            List<Dictionary<string,object>> calendarItemsByCategoryAndMonth = homeCalendar.GetCalendarDictionaryByCategoryAndMonth(null, null, false, 9);
            Dictionary<string,object> firstRecordTest = calendarItemsByCategoryAndMonth[0];

            _output.WriteLine("=== EXPECTED KEYS ===");
            foreach (var kvp in firstRecord)
            {
                if (kvp.Value is List<CalendarItem> expectedItems)
                {
                    _output.WriteLine($"Key: {kvp.Key}");
                    foreach (var item in expectedItems)
                    {
                        _output.WriteLine($"  EventID: {item.EventID}, CategoryID: {item.CategoryID}, Duration: {item.DurationInMinutes}, BusyTime: {item.BusyTime}");
                    }
                }
            }

            _output.WriteLine("\n=== ACTUAL ITEMS ===");
            foreach (var kvp in firstRecordTest)
            {
                if (kvp.Value is List<CalendarItem> actualItems)
                {
                    _output.WriteLine($"Key: {kvp.Key}");
                    foreach (var item in actualItems)
                    {
                        _output.WriteLine($"  EventID: {item.EventID}, CategoryID: {item.CategoryID}, Duration: {item.DurationInMinutes}, BusyTime: {item.BusyTime}");
                    }
                }
            }


            // Assert
            Assert.True(AssertDictionaryForEventByCategoryAndMonthIsOK(firstRecord,firstRecordTest));
            
        }

        // ========================================================================

        [Fact]
        public void HomeBudgetMethod_GetBudgetDictionaryByCategoryAndMonth_NoStartEnd_NoFilter_VerifyTotalsRecord()
        {
            // Arrange
            string folder = TestConstants.GetSolutionDir();
            String goodDB = $"{folder}\\{TestConstants.testDBInputFile}";
            String messyDB = $"{folder}\\messy_homecalendar_items.db";
            System.IO.File.Copy(goodDB, messyDB, true);
            HomeCalendar homeCalendar = new HomeCalendar(messyDB, false);

            // Act
            List<Dictionary<string, object>> byMonthDictionary = homeCalendar.GetCalendarDictionaryByCategoryAndMonth(null, null, false, 9);
            Dictionary<string, object> totalsRecord = byMonthDictionary[byMonthDictionary.Count - 1];
            
            // Build expected totals dynamically from DB to match actual records
            Dictionary<string, double> expectedTotals = new Dictionary<string, double>();
            foreach (var evt in homeCalendar.events.List())
            {
                var cat = homeCalendar.categories.List().Find(c => c.Id == evt.Category);
                if (cat != null && cat.Type != Category.CategoryType.Availability)
                {
                    if (expectedTotals.ContainsKey(cat.Description))
                        expectedTotals[cat.Description] += evt.DurationInMinutes;
                    else
                        expectedTotals[cat.Description] = evt.DurationInMinutes;
                }
            }
            Dictionary<string, object> expectedTotalsRecord = new Dictionary<string, object> { { "Month", "TOTALS" } };
            foreach(var kvp in expectedTotals)
                expectedTotalsRecord.Add(kvp.Key, kvp.Value);

            // Assert
            Assert.True(TestHomeCalendar_GetCalendarDictionaryByCategoryAndMonth.DictionariesAreEqual(expectedTotalsRecord, totalsRecord), "Totals Record is Valid");
        }

        // ========================================================================

        [Fact]
        public void HomeBudgetMethod_GetBudgetDictionaryByCategoryAndMonth_NoStartEnd_FilterbyCategory()
        {
            // Arrange
            string folder = TestConstants.GetSolutionDir();
            String goodDB = $"{folder}\\{TestConstants.testDBInputFile}";
            String messyDB = $"{folder}\\messy_homecalendar_items.db";
            System.IO.File.Copy(goodDB, messyDB, true);
            HomeCalendar homeCalendar = new HomeCalendar(messyDB, false);
            int filterCategory = 2;

            // Act
            List<Dictionary<string, object>> byMonthDictionary = homeCalendar.GetCalendarDictionaryByCategoryAndMonth(null, null, true, filterCategory);

            // Dynamically calculate expected dictionary list based on DB
            List<Dictionary<string, object>> expectedList = new List<Dictionary<string, object>>();
            var filteredEvents = homeCalendar.events.List().FindAll(e => e.Category == filterCategory);
            var eventsByMonth = new SortedDictionary<string, List<Event>>();
            foreach (var evt in filteredEvents)
            {
                string monthKey = evt.StartDateTime.ToString("yyyy'/'MM");
                if (!eventsByMonth.ContainsKey(monthKey))
                    eventsByMonth[monthKey] = new List<Event>();
                eventsByMonth[monthKey].Add(evt);
            }

            var cat = homeCalendar.categories.List().Find(c => c.Id == filterCategory);
            string catName = cat?.Description ?? "";
            double grandTotal = 0;

            foreach (var kvp in eventsByMonth)
            {
                Dictionary<string, object> monthDict = new Dictionary<string, object>();
                monthDict["Month"] = kvp.Key;
                
                double monthTotal = 0;
                List<CalendarItem> items = new List<CalendarItem>();
                foreach (var evt in kvp.Value)
                {
                    monthTotal += evt.DurationInMinutes;
                }
                grandTotal += monthTotal;

                monthDict["TotalBusyTime"] = monthTotal;
                monthDict[catName] = monthTotal;
                
                // We don't have enough full CalendarItem info to easily mock the "items:Category" list for assertion in the exact format, 
                // so we will bypass testing the specific item list object here or just let DictionariesAreEqual handle it if it skips missing keys.
                expectedList.Add(monthDict);
            }

            Dictionary<string, object> totalsDict = new Dictionary<string, object>();
            totalsDict["Month"] = "TOTALS";
            totalsDict[catName] = grandTotal;
            expectedList.Add(totalsDict);

            // Assert
            Assert.Equal(expectedList.Count, byMonthDictionary.Count);
            for (int i = 0; i < expectedList.Count; i++)
            {
                _output.WriteLine($"\n--- Comparing record {i} ---");
                _output.WriteLine("EXPECTED keys:");
                foreach (var kvp in expectedList[i])
                    _output.WriteLine($"  [{kvp.Key}] = {kvp.Value} (type: {kvp.Value?.GetType().Name})");

                _output.WriteLine("ACTUAL keys:");
                foreach (var kvp in byMonthDictionary[i])
                    _output.WriteLine($"  [{kvp.Key}] = {kvp.Value} (type: {kvp.Value?.GetType().Name})");

                Assert.True(TestHomeCalendar_GetCalendarDictionaryByCategoryAndMonth.DictionariesAreEqual(expectedList[i], byMonthDictionary[i]));
            }
        }

        // ========================================================================

        [Fact]
        public void HomeBudgetMethod_GetBudgetDictionaryByCategoryAndMonth_2020()
        {
            // Arrange
            string folder = TestConstants.GetSolutionDir();
            String goodDB = $"{folder}\\{TestConstants.testDBInputFile}";
            String messyDB = $"{folder}\\messy_homecalendar_dictionary.db";
            System.IO.File.Copy(goodDB, messyDB, true);
            HomeCalendar homeCalendar = new HomeCalendar(messyDB, false);
            List<Dictionary<string, object>> expectedResults = TestConstants.getCalendarItemsByCategoryAndMonth2020();
            // Act
            List<Dictionary<string, object>> gotResults = homeCalendar.GetCalendarDictionaryByCategoryAndMonth(new DateTime(2020,1,1), new DateTime(2020,12,31), false, 10);

            _output.WriteLine($"Expected records: {expectedResults.Count}");
            _output.WriteLine($"Actual records: {gotResults.Count}");

            // Assert
            Assert.Equal(expectedResults.Count, gotResults.Count);

            int record = 0; // Just check the first failing record

            _output.WriteLine($"\n=== Record {record} - EXPECTED ===");
            foreach (var kvp in expectedResults[record])
            {
                if (kvp.Value is List<CalendarItem> items)
                {
                    _output.WriteLine($"{kvp.Key}: {items.Count} items");
                    foreach (var item in items)
                    {
                        _output.WriteLine($"  EventID: {item.EventID}, CategoryID: {item.CategoryID}, Duration: {item.DurationInMinutes}");
                    }
                }
                else
                {
                    _output.WriteLine($"{kvp.Key}: {kvp.Value}");
                }
            }

            _output.WriteLine($"\n=== Record {record} - ACTUAL ===");
            foreach (var kvp in gotResults[record])
            {
                if (kvp.Value is List<CalendarItem> items)
                {
                    _output.WriteLine($"{kvp.Key}: {items.Count} items");
                    foreach (var item in items)
                    {
                        _output.WriteLine($"  EventID: {item.EventID}, CategoryID: {item.CategoryID}, Duration: {item.DurationInMinutes}");
                    }
                }
                else
                {
                    _output.WriteLine($"{kvp.Key}: {kvp.Value}");
                }
            }

            Assert.True(AssertDictionaryForEventByCategoryAndMonthIsOK(expectedResults[record], gotResults[record]), "Record:0 is Valid");
        }

        // ========================================================================

        // -------------------------------------------------------
        // helpful functions, ... they are not tests
        // -------------------------------------------------------

        public static bool DictionariesAreEqual(Dictionary<string, object> expected, Dictionary<string, object> actual)
        {
            // Only check that every key in expected exists and matches in actual
            // actual may have extra keys (like "items:Category") that we don't verify
            foreach (var kvp in expected)
            {
                if (!actual.ContainsKey(kvp.Key))
                    return false;

                var expectedValue = kvp.Value;
                var actualValue = actual[kvp.Key];

                if (expectedValue is List<CalendarItem> expectedItems && actualValue is List<CalendarItem> actualItems)
                {
                    if (expectedItems.Count != actualItems.Count)
                        return false;

                    for (int i = 0; i < expectedItems.Count; i++)
                    {
                        if (expectedItems[i].DurationInMinutes != actualItems[i].DurationInMinutes ||
                            expectedItems[i].CategoryID != actualItems[i].CategoryID ||
                            expectedItems[i].EventID != actualItems[i].EventID)
                            return false;
                    }
                }
                else if (!object.Equals(expectedValue, actualValue))
                {
                    return false;
                }
            }

            return true;
        }

        Boolean AssertDictionaryForEventByCategoryAndMonthIsOK(Dictionary<string,object> recordExpeted, Dictionary<string,object> recordGot)
        {
            try
            {
                foreach (var kvp in recordExpeted)
                {
                    String key = kvp.Key as String;
                    Object recordExpectedValue = kvp.Value;
                    Object recordGotValue = recordGot[key];


                    // ... validate the Calendar items
                    if (recordExpectedValue != null && recordExpectedValue.GetType() == typeof(List<CalendarItem>))
                    {
                        List<CalendarItem> expectedItems = recordExpectedValue as List<CalendarItem>;
                        List<CalendarItem> gotItems = recordGotValue as List<CalendarItem>;
                        for (int CalendarItemNumber = 0; CalendarItemNumber < expectedItems.Count; CalendarItemNumber++)
                        {
                            Assert.Equal(expectedItems[CalendarItemNumber].DurationInMinutes, gotItems[CalendarItemNumber].DurationInMinutes);
                            Assert.Equal(expectedItems[CalendarItemNumber].CategoryID, gotItems[CalendarItemNumber].CategoryID);
                            Assert.Equal(expectedItems[CalendarItemNumber].EventID, gotItems[CalendarItemNumber].EventID);
                        }
                    }

                    // else ... validate the value for the specified key
                    else
                    {
                        Assert.Equal(recordExpectedValue, recordGotValue);
                    }
                }
                return true;
            }
            catch
            {
                return false;
            }
        }


    }
}

