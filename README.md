# 📅 QueryMasters: Home Calendar

**A C# calendar library backed by SQLite.** It stores categories and events in a real
database and answers questions like *"what's on my calendar this month?"*,
*"how much time did I spend on each category?"* or *"what's coming up for work?"*.

Built by a team of five for a programming course at **John Abbott College** (Winter 2026).

---

## Why it exists

Anyone who wants to build a calendar app, whether a desktop planner, a family schedule or a
time tracker, needs the same core underneath: somewhere to **store** events reliably, and a
way to **query** them by date, by category and by month.

QueryMasters is that core. It's a class library that a user-interface app can sit on top of,
so the app never has to deal with SQL or file formats directly.

## The challenge

We started from instructor-provided starter code: a calendar that saved everything to XML
files. Our job as a team was to **rebuild its storage on a relational database** without
breaking anything that already depended on it:

- design a SQLite schema for categories, category types and events
- rewrite every create / read / update / delete operation to use SQL
- keep the calendar's query methods returning exactly the same results
- prove it with an automated test suite

## What it does

| Area | Features |
|---|---|
| **Categories** | Add, update, delete and list categories. Each category has a type: *Event*, *All-day event*, *Holiday* or *Availability*. A category can't be deleted while events still use it. |
| **Events** | Add, update, delete and list events, each with a start time, duration, details and category. Input is validated before it reaches the database. |
| **Calendar queries** | `GetCalendarItems` gives every event in a date range, with a running total of busy time. `GetCalendarItemsByMonth` and `GetCalendarItemsByCategory` give grouped summaries. `GetCalendarDictionaryByCategoryAndMonth` gives a month × category breakdown, ready for a report or chart. Every query can filter by date range and category. |
| **Database** | Create a new calendar database (with default categories), or open an existing one safely. |

## How it's built

```
┌──────────────────────────┐
│   HomeCalendar           │   queries: by date, month, category
├────────────┬─────────────┤
│ Categories │   Events    │   CRUD + validation
├────────────┴─────────────┤
│   Database (SQLite)      │   connection, schema, defaults
└──────────────────────────┘
```

**Schema** (SQLite, with foreign keys):

```
categoryTypes (Id, Type)
categories    (Id, Description, TypeId → categoryTypes.Id)
events        (Id, StartDateTime, Details, DurationInMinutes, CategoryId → categories.Id)
```

- **Parameterized SQL everywhere**, with no string-built queries, so input can't inject SQL
- **Read-only models:** `Category` and `Event` use private backing fields, so an object can't be
  changed after it's created
- **Documented:** XML doc comments on the public API, with [DocFX](https://dotnet.github.io/docfx/) set up to generate a documentation site

## Testing

The `TestCalendarApp` project holds **66 xUnit tests**, all passing, covering categories, events, the
database layer and every calendar query.

Each test suite runs against its own prepared SQLite file (in `TestCalendarApp/`), so tests
start from known data. The tests run one at a time (see `xunit.runner.json`) because several
of them share database files.

## Tech stack

C# · .NET 8 · SQLite (`System.Data.SQLite`) · xUnit · DocFX · Visual Studio · Git and GitHub
(feature branches and pull requests)

## Running it

You need the [.NET 8 SDK](https://dotnet.microsoft.com/download).

```bash
git clone https://github.com/MatthewBuzzetti/QueryMasters.git
cd QueryMasters
dotnet test -p:BuildDocFx=false
```

`BuildDocFx=false` skips the documentation step. The DocFX package we used (2.59) fails
to run on newer .NET SDKs, but the library and tests build fine without it.

Or open `QueryMasters.sln` in Visual Studio and use **Test → Run All Tests**.

## Project structure

```
QueryMasters/              The calendar library
  Database.cs              Creates/opens the SQLite database, schema and defaults
  Categories.cs, Category.cs
  Events.cs, Event.cs
  HomeCalendar.cs          Date / month / category queries
  CalendarItem.cs          Query result types
TestCalendarApp/           xUnit test suite and test databases
```

## How we worked

Five people worked on the same codebase over about a month, so we used **one branch per
feature or fix**, reviewed through **pull requests** (45 merged), and kept `master` building
with the tests as the safety net.

| | Main contributions |
|---|---|
| **Matthew Buzzetti** | Repo and solution setup; `Database` layer (schema, default categories, open/create validation); moving `HomeCalendar` onto the database; rebuilding the test databases and getting the test suite passing |
| **Aidin Yaseri** | Moving `Categories` onto the database; read-only `Category` model and validation; restoring default categories |
| **Suheng Li** | Read-only `Event` model; test dependencies and fixes; documentation |
| **Gabriel Moreno-Batista** | Preventing deletes of categories still in use; `GetCalendarItems` fixes; code cleanup and documentation |

## Credits

Starter code © Sandy Bultena (2018), released under the GNU General Public License. Our team's
changes are released under the same licence.
