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
            String messyDB = $"{folder}\\messy_homecalendar_dictionary.db";
            System.IO.File.Copy(goodDB, messyDB, true);
            HomeCalendar homeCalendar = new HomeCalendar(messyDB, false);
            Dictionary<string, object> totalsRecord = TestConstants.getCalendarItemsByCategoryAndMonthTotalsRecord();

            // Act
            List<Dictionary<string, object>> CalendarItemsByCategoryAndMonth = homeCalendar.GetCalendarDictionaryByCategoryAndMonth(null, null, false, 9);
            Dictionary<string, object> totalsRecordTest = CalendarItemsByCategoryAndMonth[CalendarItemsByCategoryAndMonth.Count - 1];

            // Assert
            // ... loop over all key/value pairs 
            Assert.True(AssertDictionaryForEventByCategoryAndMonthIsOK(totalsRecord, totalsRecordTest), "Totals Record is Valid");

        }

        // ========================================================================

        [Fact]
        public void HomeBudgetMethod_GetBudgetDictionaryByCategoryAndMonth_NoStartEnd_FilterbyCategory()
        {
            // Arrange
            string folder = TestConstants.GetSolutionDir();
            String goodDB = $"{folder}\\{TestConstants.testDBInputFile}";
            String messyDB = $"{folder}\\messy_homecalendar_dictionary.db";
            System.IO.File.Copy(goodDB, messyDB, true);
            HomeCalendar homeCalendar = new HomeCalendar(messyDB, false);
            List<Dictionary<string, object>> expectedResults = TestConstants.getCalendarItemsByCategoryAndMonthCat2();

            _output.WriteLine("Test is filtering by CategoryID: 2");
            _output.WriteLine($"Category 2 is: {homeCalendar.categories.GetCategoryFromId(2).Description}");

            // Act
            List<Dictionary<string, object>> gotResults = homeCalendar.GetCalendarDictionaryByCategoryAndMonth(null, null, true, 2);

            // DEBUG
            _output.WriteLine($"Expected: {expectedResults.Count} records");
            _output.WriteLine($"Actual: {gotResults.Count} records");

            var expectedResults2 = TestConstants.getCalendarItemsByCategoryAndMonthCat2();
            _output.WriteLine("\nExpected months and events:");
            foreach (var record in expectedResults2)
            {
                if (record.ContainsKey("Month") && record["Month"].ToString() != "TOTALS")
                {
                    _output.WriteLine($"Month: {record["Month"]}");
                    foreach (var kvp in record)
                    {
                        if (kvp.Value is List<CalendarItem> items)
                        {
                            foreach (var item in items)
                            {
                                _output.WriteLine($"  EventID: {item.EventID}, Duration: {item.DurationInMinutes}");
                            }
                        }
                    }
                }
            }

            foreach (var record in gotResults)
            {
                if (record.ContainsKey("Month"))
                    _output.WriteLine($"  Month: {record["Month"]}");
            }

            // Assert
            Assert.Equal(expectedResults.Count, gotResults.Count);
            for (int record = 0; record < expectedResults.Count; record++)
            {
                Assert.True(AssertDictionaryForEventByCategoryAndMonthIsOK(expectedResults[record],
                    gotResults[record]), "Record:" + record + " is Valid");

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

