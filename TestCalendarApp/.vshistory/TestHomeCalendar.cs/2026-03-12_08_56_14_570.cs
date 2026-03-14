using System;
using Xunit;
using System.IO;
using System.Collections.Generic;
using Calendar;

namespace Calendar
{
    public class TestHomeCalendar
    {
        string testInputFile = TestConstants.testCalendarFile;


        // ========================================================================

        [Fact]
        public void HomeCalendarObject_New_NoFileSpecified()
        {
            // Arrange

            // Act
            HomeCalendar homeCalendar = new HomeCalendar();

            // Assert 
            Assert.IsType<HomeCalendar>(homeCalendar);

            Assert.True(typeof(HomeCalendar).GetProperty("FileName").CanWrite == false, "Filename read only");
            Assert.True(typeof(HomeCalendar).GetProperty("DirName").CanWrite == false, "Dirname read only");
            Assert.True(typeof(HomeCalendar).GetProperty("PathName").CanWrite == false, "Pathname read only");
            Assert.True(typeof(HomeCalendar).GetProperty("categories").CanWrite == false, "categories read only");
            Assert.True(typeof(HomeCalendar).GetProperty("events").CanWrite == false, "Events read only");

            Assert.Empty(homeCalendar.events.List());
            Assert.NotEmpty(homeCalendar.categories.List());
        }

        // ========================================================================

        [Fact]
        public void HomeCalendarObject_New_WithFilename()
        {
            // Arrange
            string file = TestConstants.GetSolutionDir() + "\\" + testInputFile;
            int numEvents = TestConstants.numberOfEventsInFile;
            int numCategories = TestConstants.numberOfCategoriesInFile;

            // Act
            HomeCalendar homeCalendar = new HomeCalendar(file);

            // Assert 
            Assert.IsType<HomeCalendar>(homeCalendar);
            Assert.Equal(numEvents, homeCalendar.events.List().Count);
            Assert.Equal(numCategories, homeCalendar.categories.List().Count);

        }

        // ========================================================================

        [Fact]
        public void HomeBudgeMethod_ReadFromFile_ReadsCorrectData()
        {
            // Arrange
            string file = TestConstants.GetSolutionDir() + "\\" + testInputFile;
            int numEvents = TestConstants.numberOfEventsInFile;
            int numCategories = TestConstants.numberOfCategoriesInFile;
            Event firstEventInFile = TestConstants.firstEventInFile;
            Category firstCategoryInFile = TestConstants.firstCategoryInFile;
            HomeCalendar homeCalendar = new HomeCalendar();

            // Act
            homeCalendar.ReadFromFile(file);
            Event firstEvent = homeCalendar.events.List()[0];
            Category firstCategory = homeCalendar.categories.List()[0];


            // Assert 
            Assert.Equal(numEvents, homeCalendar.events.List().Count);
            Assert.Equal(numCategories, homeCalendar.categories.List().Count);
            Assert.Equal(firstEventInFile.Details, firstEvent.Details);
            Assert.Equal(firstCategoryInFile.Description, firstCategory.Description);
        }

        // ========================================================================

        // ========================================================================

    }
}

