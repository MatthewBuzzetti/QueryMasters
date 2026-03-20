using System;
using Xunit;
using System.IO;
using System.Collections.Generic;
using Calendar;
using System.Data.SqlTypes;
using System.Data.SQLite;

namespace CalendarCodeTests
{
    public class TestEvents
    {
        int numberOfEventsInFile = TestConstants.numberOfEventsInFile;
        String testInputFile = TestConstants.testEventsInputFile;
        int maxIDInEventFile = TestConstants.maxIDInEventFile;
        Event firstEventInFile = new Event(1, new DateTime(2021, 1, 10), 3, 40, "App Dev Homework");


        // ========================================================================

        [Fact]
        public void EventsObject_New()
        {
            // Arrange
            String dir = TestConstants.GetSolutionDir();
            string databaseFile = $"{dir}\\newdb.db";
            Database.newDatabase(databaseFile);
            SQLiteConnection connection = Database.dbConnection;
            // Act
            Events Events = new Events(connection);

            // Assert 
            Assert.IsType<Events>(Events);

        }



        // ========================================================================

        [Fact]
        public void EventsMethod_ReadFromDatabase_ValidateCorrectDataWasRead()
        {
            // Arrange
            String folder = TestConstants.GetSolutionDir();
            String existingDB = $"{folder}\\{TestConstants.testDBInputFile}";
            Database.existingDatabase(existingDB);
            SQLiteConnection connection = Database.dbConnection;

            // Act
            Events Events = new Events(connection);
            List<Event> list = Events.List();

            // Assert
            Assert.Equal(numberOfEventsInFile, list.Count);

            // Verify first event if there are any events
            if (list.Count > 0)
            {
                Event firstEvent = list[0];
                Assert.Equal(firstEventInFile.Id, firstEvent.Id);
                Assert.Equal(firstEventInFile.DurationInMinutes, firstEvent.DurationInMinutes);
                Assert.Equal(firstEventInFile.Details, firstEvent.Details);
                Assert.Equal(firstEventInFile.Category, firstEvent.Category);
            }

        }

        // ========================================================================

        [Fact]
        public void EventsMethod_List_ReturnsListOfEvents()
        {
            // Arrange
            String dir = TestConstants.GetSolutionDir();
            String existingDB = $"{dir}\\{TestConstants.testDBInputFile}";
            Database.existingDatabase(existingDB);
            SQLiteConnection connection = Database.dbConnection;

            // Act
            Events Events = new Events(connection);
            List<Event> list = Events.List();

            // Assert
            Assert.Equal(numberOfEventsInFile, list.Count);

        }

        // ========================================================================

        [Fact]
        public void EventsMethod_List_ModifyListDoesNotModifyEventsInstance()
        {
            // Arrange
            String dir = TestConstants.GetSolutionDir();
            String existingDB = $"{dir}\\{TestConstants.testDBInputFile}";
            Database.existingDatabase(existingDB);
            SQLiteConnection connection = Database.dbConnection;
            // Act
            Events Events = new Events(connection);
            List<Event> list = Events.List();
            list[0].DurationInMinutes = list[0].DurationInMinutes + 21.03;

            // Assert
            Assert.NotEqual(list[0].DurationInMinutes, Events.List()[0].DurationInMinutes);

        }

        // ========================================================================

        [Fact]

        public void EventsMethod_List_OrderedById()
        {

        }

        // ========================================================================

        [Fact]

        public void EventsMethod_List_EmptyDatabaseReturnsEmptyList()
        {
        }

        // ========================================================================

        [Fact]
        public void EventsMethod_Add()
        {
            // Arrange
            String dir = TestConstants.GetSolutionDir();
            String existingDB = $"{dir}\\{TestConstants.testDBInputFile}";
            Database.existingDatabase(existingDB);
            SQLiteConnection connection = Database.dbConnection;

            int category = 57;
            double DurationInMinutes = 98.1;

            // Act
            Events Events = new Events(connection);
            Events.Add(DateTime.Now, category, DurationInMinutes, "new Event");
            List<Event> EventsList = Events.List();
            int sizeOfList = Events.List().Count;

            // Assert
            Assert.Equal(numberOfEventsInFile + 1, sizeOfList);
            Assert.Equal(maxIDInEventFile + 1, EventsList[sizeOfList - 1].Id);
            Assert.Equal(DurationInMinutes, EventsList[sizeOfList - 1].DurationInMinutes);

        }

        // ========================================================================

        [Fact]

        public void EventsMethod_Add_VerifyAllPropertiesStored()
        {

        }


        // ========================================================================

        [Fact]
        public void EventsMethod_Add_AutoIncrementId()
        {

        }

        // ========================================================================

        [Fact]
        public void EventsMethod_Add_WithNullDetails()
        {
        }

        // ========================================================================

        [Fact]
        public void EventsMethod_Delete()
        {
            // Arrange
            String dir = TestConstants.GetSolutionDir();
            String existingDB = $"{dir}\\{TestConstants.testDBInputFile}";
            Database.existingDatabase(existingDB);
            SQLiteConnection connection = Database.dbConnection;
            int IdToDelete = 3;

            // Act
            Events Events = new Events(connection);
            Events.Delete(IdToDelete);
            List<Event> EventsList = Events.List();
            int sizeOfList = EventsList.Count;

            // Assert
            Assert.Equal(numberOfEventsInFile - 1, sizeOfList);
            Assert.False(EventsList.Exists(e => e.Id == IdToDelete), "correct Event item deleted");

        }

        // ========================================================================

        [Fact]
        public void EventsMethod_Delete_InvalidIDDoesntCrash()
        {
            // Arrange
            String dir = TestConstants.GetSolutionDir();
            String existingDB = $"{dir}\\{TestConstants.testDBInputFile}";
            Database.existingDatabase(existingDB);
            SQLiteConnection connection = Database.dbConnection;
            Events Events = new Events(connection);

            int IdToDelete = 1006;
            int sizeOfList = Events.List().Count;

            // Act
            try
            {
                Events.Delete(IdToDelete);
                Assert.Equal(sizeOfList, Events.List().Count);
            }

            // Assert
            catch
            {
                Assert.True(false, "Invalid ID causes Delete to break");
            }
        }

        // ========================================================================

        [Fact]

        public void EventsMethod_Delete_DeletedEventIsNotInList()
        {
            // Arrange
            String dir = TestConstants.GetSolutionDir();
            String existingDB = $"{dir}\\{TestConstants.testDBInputFile}";
            Database.existingDatabase(existingDB);
            SQLiteConnection connection = Database.dbConnection;
            Events Events = new Events(connection);

            int IdToDelete = 3;
            // Act
            Events.Delete(IdToDelete);
            List<Event> EventsList = Events.List();
            // Assert
            Assert.False(EventsList.Exists(e => e.Id == IdToDelete), "correct Event item deleted");
        }

        // ========================================================================

        [Fact]

        public void EventsMethod_Delete_VerifyCountDecreases()
        {

        }

        // ========================================================================

        [Fact]
        public void EventsMethod_UpdateProperties_AllFieldsUpdated()
        {

        }

        // ========================================================================

        [Fact]

        public void EventsMethod_UpdateProperties_IdRemainsUnchanged()
        {

        }

        // ========================================================================

        [Fact]

        public void EventsMethod_UpdateProperties_InvalidIdDoesNotCrash()
        {

        }

        // ========================================================================

        [Fact]

        public void EventsMethod_UpdateProperties_OnlySpecifiedEventUpdated()
        {

        }

    }

        
}

