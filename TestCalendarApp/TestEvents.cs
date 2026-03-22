using System;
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
            Events Events = new Events(connection);
            int initCount = Events.List().Count;

            // Act
            List<Event> list = Events.List();

            // Assert
            Assert.Equal(initCount, list.Count);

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
            Events Events = new Events(connection);
            int initCount = Events.List().Count;


            // Act
            List<Event> list = Events.List();

            // Assert
            Assert.Equal(initCount, list.Count);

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
            // Arrange
            String dir = TestConstants.GetSolutionDir();
            String goodDB = $"{dir}\\{TestConstants.testDBInputFile}";
            String messyDB = $"{dir}\\messy.db";
            System.IO.File.Copy(goodDB, messyDB, true);
            Database.existingDatabase(messyDB);
            SQLiteConnection connection = Database.dbConnection;
            Events events = new Events(connection);

            //Act
            events.Add(new DateTime(2026, 12, 1), 5, 60.0, "Event Z");
            events.Add(new DateTime(2026, 1, 1), 2, 30.0, "Event A");
            events.Add(new DateTime(2026, 6, 15), 3, 45.0, "Event M");

            // Act
            List<Event> list = events.List();

            // Assert - Verify list is ordered by Id (ascending)
            Assert.True(list.Count >= 3, "Should have at least 3 events");

            for (int i = 0; i < list.Count - 1; i++)
            {
                Assert.True(list[i].Id < list[i + 1].Id,
                    $"Events should be ordered by Id. Event at index {i} has Id {list[i].Id}, " +
                    $"but event at index {i + 1} has Id {list[i + 1].Id}");
            }

        }

        // ========================================================================

        [Fact]

        public void EventsMethod_List_EmptyDatabaseReturnsEmptyList()
        {
            // Arrange
            String dir = TestConstants.GetSolutionDir();
            String emptyDB = $"{dir}\\emptyEvents.db";

            // Create a new database
            Database.newDatabase(emptyDB);
            SQLiteConnection connection = Database.dbConnection;

            // Manually clear the events table to make it empty
            using var cmd = new SQLiteCommand(connection);
            cmd.CommandText = "DELETE FROM events";
            cmd.ExecuteNonQuery();

            Events events = new Events(connection);

            // Act
            List<Event> list = events.List();

            // Assert
            Assert.NotNull(list);
            Assert.Empty(list);
            Assert.Equal(0, list.Count);
        }

        // ========================================================================

        [Fact]
        public void EventsMethod_Add()
        {
            // Arrange
            String dir = TestConstants.GetSolutionDir();
            String goodDB = $"{dir}\\{TestConstants.testDBInputFile}";
            String messyDB = $"{dir}\\messy.db";
            System.IO.File.Copy(goodDB, messyDB, true);
            Database.existingDatabase(messyDB);
            SQLiteConnection connection = Database.dbConnection;
            Events events = new Events(connection);

            int initialCount = events.List().Count;  
            int category = 2;
            double durationInMinutes = 98.1;

            // Act
            events.Add(DateTime.Now, category, durationInMinutes, "new Event");
            List<Event> eventsList = events.List();
            int sizeOfList = eventsList.Count;

            // Assert
            Assert.Equal(initialCount + 1, sizeOfList);  
            Assert.Equal(durationInMinutes, eventsList[sizeOfList - 1].DurationInMinutes);

        }

        // ========================================================================

        [Fact]

        public void EventsMethod_Add_VerifyAllPropertiesStored()
        {
            // Arrange
            String dir = TestConstants.GetSolutionDir();
            String goodDB = $"{dir}\\{TestConstants.testDBInputFile}";
            String messyDB = $"{dir}\\messy.db";
            System.IO.File.Copy(goodDB, messyDB, true);
            Database.existingDatabase(messyDB);
            SQLiteConnection connection = Database.dbConnection;
            Events events = new Events(connection);

            int category = 1;
            double DurationInMinutes = 98.1;

            Events Events = new Events(connection);

            // Act
            Events.Add(DateTime.Now, category, DurationInMinutes, "new Event");
            List<Event> EventsList = Events.List();

            // Assert
            Assert.Equal(category, EventsList[EventsList.Count - 1].Category);
            Assert.Equal(DurationInMinutes, EventsList[EventsList.Count - 1].DurationInMinutes);

        }


        // ========================================================================

        [Fact]
        public void EventsMethod_Add_AutoIncrementId()
        {
            // Arrange
            String dir = TestConstants.GetSolutionDir();
            String goodDB = $"{dir}\\{TestConstants.testDBInputFile}";
            String messyDB = $"{dir}\\messy.db";
            System.IO.File.Copy(goodDB, messyDB, true);
            Database.existingDatabase(messyDB);
            SQLiteConnection connection = Database.dbConnection;
            Events events = new Events(connection);

            int initialCount = events.List().Count;
            int lastId = initialCount > 0 ? events.List()[initialCount - 1].Id : 0;

            // Act - Add 3 events
            events.Add(DateTime.Now, 1, 30.0, "First Event");
            events.Add(DateTime.Now.AddHours(1), 2, 45.0, "Second Event");
            events.Add(DateTime.Now.AddHours(2), 3, 60.0, "Third Event");

            List<Event> eventsList = events.List();

            // Assert - Verify we have 3 more events
            Assert.Equal(initialCount + 3, eventsList.Count);

            // Verify IDs are sequential and incrementing
            Event event1 = eventsList[initialCount];
            Event event2 = eventsList[initialCount + 1];
            Event event3 = eventsList[initialCount + 2];

            Assert.Equal(lastId + 1, event1.Id);
            Assert.Equal(lastId + 2, event2.Id);
            Assert.Equal(lastId + 3, event3.Id);

            // Verify each ID is unique
            Assert.NotEqual(event1.Id, event2.Id);
            Assert.NotEqual(event2.Id, event3.Id);
            Assert.NotEqual(event1.Id, event3.Id);
        }

        // ========================================================================

        [Fact]
        public void EventsMethod_Add_WithNullDetails()
        {
            // Arrange
            String dir = TestConstants.GetSolutionDir();
            String goodDB = $"{dir}\\{TestConstants.testDBInputFile}";
            String messyDB = $"{dir}\\messy.db";
            System.IO.File.Copy(goodDB, messyDB, true);
            Database.existingDatabase(messyDB);
            SQLiteConnection connection = Database.dbConnection;
            Events events = new Events(connection);

            int initialCount = events.List().Count;
            DateTime startDateTime = new DateTime(2026, 5, 20, 9, 0, 0);
            int categoryId = 2;
            double duration = 45.0;

            // Act - Add event with null Details
            events.Add(startDateTime, categoryId, duration, null);

            // Assert
            List<Event> eventsList = events.List();
            Assert.Equal(initialCount + 1, eventsList.Count);

            // here we find the newly added event (should probably be last since ordered by Id, I think)
            Event addedEvent = eventsList[eventsList.Count - 1];

            // Verify all properties
            Assert.Equal(startDateTime, addedEvent.StartDateTime);
            Assert.Null(addedEvent.Details);  // Details should be null
            Assert.Equal(duration, addedEvent.DurationInMinutes);
            Assert.Equal(categoryId, addedEvent.Category);
        }

        // ========================================================================

        [Fact]
        public void EventsMethod_Delete()
        {
            // Arrange
            String dir = TestConstants.GetSolutionDir();
            String goodDB = $"{dir}\\{TestConstants.testDBInputFile}";
            String messyDB = $"{dir}\\messy.db";
            System.IO.File.Copy(goodDB, messyDB, true);
            Database.existingDatabase(messyDB);
            SQLiteConnection connection = Database.dbConnection;
            Events Events = new Events(connection);

            int initialCount = Events.List().Count;  
            int idToDelete = Events.List()[0].Id;

            // Act

            Events.Delete(idToDelete);
            List<Event> EventsList = Events.List();
            int sizeOfList = EventsList.Count;

            // Assert
            Assert.Equal(initialCount - 1, sizeOfList);
            Assert.False(EventsList.Exists(e => e.Id == idToDelete), "correct Event item deleted");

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
            // Arrange
            String dir = TestConstants.GetSolutionDir();
            String goodDB = $"{dir}\\{TestConstants.testDBInputFile}";
            String messyDB = $"{dir}\\messy.db";
            System.IO.File.Copy(goodDB, messyDB, true);
            Database.existingDatabase(messyDB);
            SQLiteConnection connection = Database.dbConnection;
            Events events = new Events(connection);

            int initialCount = events.List().Count;
            int idToDelete = events.List()[0].Id;

            // Act
            events.Delete(idToDelete);

            // Assert
            int newCount = events.List().Count;
            Assert.Equal(initialCount - 1, newCount);
        }

        // ========================================================================

        [Fact]
        public void EventsMethod_UpdateProperties_AllFieldsUpdated()
        {
            // Arrange
            String dir = TestConstants.GetSolutionDir();
            String goodDB = $"{dir}\\{TestConstants.testDBInputFile}";
            String messyDB = $"{dir}\\messy.db";
            System.IO.File.Copy(goodDB, messyDB, true);
            Database.existingDatabase(messyDB);
            SQLiteConnection connection = Database.dbConnection;
            Events events = new Events(connection);

            // Get an existing event to update
            int idToUpdate = events.List()[0].Id;

            // New values for all fields
            DateTime newStartDateTime = new DateTime(2025, 12, 25, 14, 30, 0);
            string newDetails = "Updated Event Details";
            float newDuration = 125.5f;
            int newCategoryId = 5;

            // Act // Update(int id, string startDateTime, float durationInMinutes, string details, int categoryId)
            events.Update(idToUpdate, newStartDateTime, newDuration, newDetails, newCategoryId);

            // Assert - Retrieve the updated event
            Event updatedEvent = events.List().Find(e => e.Id == idToUpdate);

            Assert.NotNull(updatedEvent);
            Assert.Equal(newStartDateTime, updatedEvent.StartDateTime);
            Assert.Equal(newDetails, updatedEvent.Details);
            Assert.Equal(newDuration, updatedEvent.DurationInMinutes);
            Assert.Equal(newCategoryId, updatedEvent.Category);
        }

        // ========================================================================

        [Fact]

        public void EventsMethod_UpdateProperties_IdRemainsUnchanged()
        {
            // Arrange
            String dir = TestConstants.GetSolutionDir();
            String goodDB = $"{dir}\\{TestConstants.testDBInputFile}";
            String messyDB = $"{dir}\\messy.db";
            System.IO.File.Copy(goodDB, messyDB, true);
            Database.existingDatabase(messyDB);
            SQLiteConnection connection = Database.dbConnection;
            Events events = new Events(connection);

            // Get an existing event
            int originalId = events.List()[0].Id;

            // New values
            DateTime newStartDateTime = new DateTime(2026, 6, 15, 10, 0, 0);
            string newDetails = "Modified Details";
            float newDuration = 90.0f;
            int newCategoryId = 3;

            // Act - make sure to change update method name accrodingly
            events.Update(originalId, newStartDateTime, newDuration, newDetails, newCategoryId);

            // Assert - Verify ID hasn't changed
            Event updatedEvent = events.List().Find(e => e.Id == originalId);

            Assert.NotNull(updatedEvent);
            Assert.Equal(originalId, updatedEvent.Id);

            // Also verify the event was actually updated (not just left alone)
            Assert.Equal(newDetails, updatedEvent.Details);
        }

        // ========================================================================

        [Fact]

        public void EventsMethod_UpdateProperties_InvalidIdDoesNotCrash()
        {
            
            // Arrange
            String dir = TestConstants.GetSolutionDir();
            String goodDB = $"{dir}\\{TestConstants.testDBInputFile}";
            String messyDB = $"{dir}\\messy.db";
            System.IO.File.Copy(goodDB, messyDB, true);
            Database.existingDatabase(messyDB);
            SQLiteConnection connection = Database.dbConnection;
            Events events = new Events(connection);

            int invalidId = 9999;  // ID that doesn't exist
            int sizeOfList = events.List().Count;

            // New values (doesn't matter what they are since ID doesn't exist)
            DateTime newStartDateTime = new DateTime(2026, 1, 1);
            string newDetails = "Should not be added";
            float newDuration = 60.0f;
            int newCategoryId = 1;

            // Act
            try
            {
                events.Update(invalidId, newStartDateTime, newDuration, newDetails, newCategoryId);
                Assert.Equal(sizeOfList, events.List().Count);  // Count should remain the same
            }
            // Assert
            catch
            {
                Assert.True(false, "Invalid ID causes UpdateProperties to break");
            }

        }

        // ========================================================================

        [Fact]
        // makes sure that Update targets the correct event in db
        public void EventsMethod_UpdateProperties_OnlySpecifiedEventUpdated()
        {
            // Arrange
            String dir = TestConstants.GetSolutionDir();
            String goodDB = $"{dir}\\{TestConstants.testDBInputFile}";
            String messyDB = $"{dir}\\messy.db";
            System.IO.File.Copy(goodDB, messyDB, true);
            Database.existingDatabase(messyDB);
            SQLiteConnection connection = Database.dbConnection;
            Events events = new Events(connection);

            // Get 3 events to work with
            List<Event> originalList = events.List();
            Assert.True(originalList.Count >= 3, "Need at least 3 events in test database");

            Event event1 = originalList[0];
            Event event2 = originalList[1];
            Event event3 = originalList[2];

            // Store original values of events 1 and 3
            int event1_OriginalId = event1.Id;
            DateTime event1_OriginalStartDateTime = event1.StartDateTime;
            string event1_OriginalDetails = event1.Details;
            double event1_OriginalDuration = event1.DurationInMinutes;
            int event1_OriginalCategoryId = event1.Category;

            int event3_OriginalId = event3.Id;
            DateTime event3_OriginalStartDateTime = event3.StartDateTime;
            string event3_OriginalDetails = event3.Details;
            double event3_OriginalDuration = event3.DurationInMinutes;
            int event3_OriginalCategoryId = event3.Category;

            // Act - Update ONLY event #2
            DateTime newStartDateTime = new DateTime(2026, 3, 15, 11, 30, 0);
            string newDetails = "Updated Event 2 Only";
            float newDuration = 75.5f;
            int newCategoryId = 4;

            events.Update(event2.Id, newStartDateTime, newDuration, newDetails, newCategoryId);

            // Assert - Get fresh list after update
            List<Event> updatedList = events.List();

            Event updatedEvent1 = updatedList.Find(e => e.Id == event1_OriginalId);
            Event updatedEvent2 = updatedList.Find(e => e.Id == event2.Id);
            Event updatedEvent3 = updatedList.Find(e => e.Id == event3_OriginalId);

            // Verify event #2 was updated
            Assert.Equal(newStartDateTime, updatedEvent2.StartDateTime);
            Assert.Equal(newDetails, updatedEvent2.Details);
            Assert.Equal(newDuration, updatedEvent2.DurationInMinutes);
            Assert.Equal(newCategoryId, updatedEvent2.Category);

            // Verify event #1 remains unchanged
            Assert.Equal(event1_OriginalStartDateTime, updatedEvent1.StartDateTime);
            Assert.Equal(event1_OriginalDetails, updatedEvent1.Details);
            Assert.Equal(event1_OriginalDuration, updatedEvent1.DurationInMinutes);
            Assert.Equal(event1_OriginalCategoryId, updatedEvent1.Category);

            // Verify event #3 remains unchanged
            Assert.Equal(event3_OriginalStartDateTime, updatedEvent3.StartDateTime);
            Assert.Equal(event3_OriginalDetails, updatedEvent3.Details);
            Assert.Equal(event3_OriginalDuration, updatedEvent3.DurationInMinutes);
            Assert.Equal(event3_OriginalCategoryId, updatedEvent3.Category);


        }

    }

        
}

