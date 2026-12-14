# TravelMate — Travel Booking Management System


## 1. Project Overview

TravelMate is a console-based travel booking application built with C# (.NET 10), ADO.NET, and Microsoft SQL Server (TravelMateDB).

It handles customer management, shared flight/hotel/tour inventory, single and multi-component package bookings with automatic bundle pricing, payment tracking, cancellation and refund rules, LINQ-based reports, and concurrent availability checks. The codebase follows a 4-layer architecture (Entity, Dao, Services, Main) with manual Dependency Injection in Program.cs, custom domain exceptions, parameterized SQL queries, and 65 NUnit + Moq unit tests.

---

## 2. Problem Statement & Objectives

### 2.1 Problem Statement
Wayfarer Journeys Ltd. bundles flights, hotel stays, and guided tour packages for its customers. Historically, bookings were confirmed by phone and tracked in separate per-agent spreadsheets, creating four recurring operational failures:
* **Overbooking & Inventory Conflicts:** Separate spreadsheets caused double-booked flight seats, hotel rooms, and tour slots.
* **Inconsistent Cancellation & Refund Handling:** Manual policy checks led to invalid cancellations on completed trips and unverified refunds.
* **Fragmented Customer Itineraries:** Agents lacked a unified, chronological view spanning all booked components for a customer.
* **Manual Pricing Under-Calculation:** Multi-component packages were calculated manually, resulting in frequent pricing and discount errors.

### 2.2 Project Objectives
1. **Shared Real-Time Inventory:** Maintain a single normalized SQL Server inventory for flights, hotels, and tours protected by database `CHECK` constraints (`>= 0`) and domain validation.
2. **Automated Cancellation & Refund Policy Enforcement:** Enforce strict booking lifecycle states (`Confirmed`, `PendingPayment`, `Cancelled`, `Completed`) and validate payment records prior to issuing refunds.
3. **Unified Customer Itinerary:** Consolidate single and multi-component bookings into a unified customer view via SQL views (`vw_CustomerUnifiedItinerary`) and LINQ queries.
4. **Reliable Auto-Calculated Pricing:** Fetch live component unit prices directly from SQL Server (`Flight.Price`, `Hotel.PricePerNight * nights`, `Tour.Price`) and automatically apply a **10% bundle discount** when two or more components are packaged together.

---

## 3. Main Features & Business Rules

### 3.1 Core Booking & Inventory Management
* **Full CRUD Operations:** Complete Create, Read, Update, and Delete workflows across all 6 core entities (`Customer`, `Flight`, `Hotel`, `Tour`, `Booking`, `Payment`).
* **Auto-Calculated Pricing Engine:** `BookingServiceImpl` calculates totals automatically from live SQL Server rates, preventing manual price tampering.
* **Multi-Component Bundle Discount:** `PackageBooking` validates component counts and applies a **10% discount** only when $\ge 2$ components (Flight, Hotel, Tour) are combined.
* **International Passport Validation:** Blocks international itinerary bookings if a customer's passport number is missing or malformed.

### 3.2 LINQ Analytics & Reporting (`ReportGenerator`)
Operates on in-memory collections with full edge-case handling (such as empty lists):
1. `GetMostPopularDestinations(bookings, topN)` — Groups flight bookings by destination and returns the top $N$ destinations.
2. `GetUpcomingItineraryByCustomer(bookings, customer)` — Filters a customer's future bookings sorted ascending by travel date.
3. `GetMonthlyBookingRevenue(bookings)` — Aggregates cumulative booking revenue grouped by year and month.
4. `GetLowInventoryAlerts(flights, hotels, tours, threshold)` — Scans all three inventories and flags items below the availability threshold.
5. `GetCancellationRateByType(bookings)` — Computes the percentage of cancelled bookings per booking type (`Flight`, `Hotel`, `Tour`, `Package`).
6. `GetTopSpendingCustomers(bookings, topN)` — Ranks the top $N$ customers by total booking expenditure.

### 3.3 Concurrency & Thread-Safety (`ConcurrencyService`)
Executes independent, I/O-bound operations concurrently using `Task.WhenAll` and `SemaphoreSlim` synchronization, printing **before and after execution timestamps**:
* **Parallel Package Availability & Reservation Check:** Checks and reserves flight, hotel, and tour inventory concurrently, automatically rolling back succeeded reservations if any single component fails.
* **Bulk Itinerary Confirmation Dispatch:** Dispatches batch booking confirmations concurrently via `Task.WhenAll`.
* **Nightly Inventory Reconciliation & Agent Dashboard Load:** Reconciles held-but-unpaid reservations and loads agent dashboard metrics concurrently.

### 3.4 Custom Exception Handling
All business rule violations raise custom exceptions in the domain/service layers and are caught cleanly in `MainModule.cs` so the console never crashes:

| Exception Class | Trigger Condition | Handling Behavior |
| :--- | :--- | :--- |
| `InventoryUnavailableException` | Requested seats, rooms, or slots exceed available inventory | Rejects booking before payment; inventory never drops below `0` |
| `InvalidBookingDateException` | Booking date is invalid relative to the scheduled travel date | Rejected at service validation boundary before persistence |
| `BookingCancellationException` | Attempting to cancel a booking that is `Cancelled` or `Completed` | Caught in `MainModule` and reports the current immutable status |
| `RefundCalculationException` | Refund requested for a booking with missing or invalid payment | Caught and escalated with a descriptive console message |
| `PassportValidationException` | Missing or malformed passport number on an international itinerary | Rejected at the service boundary as a validation error |
| `BookingNotFoundException` | Querying, updating, or deleting a non-existent `BookingID` | Displays a clear `"Booking not found"` message in the console |
| `PaymentMismatchException` | `AmountPaid` does not match the booking's `TotalAmount` | Rejects mismatched payment and holds booking in `PendingPayment` |

---

## 4. System Architecture & Layered Design

### 4.1 4-Layer Architecture & Manual Dependency Injection
The solution enforces strict separation of concerns across four layers (`Entity` $\rightarrow$ `Dao` $\rightarrow$ `Services` $\rightarrow$ `Main`):
* **Composition Root (`Program.cs`):** Uses an explicit `Program.Main(string[] args)` entry point to instantiate concrete `*DaoSql` implementations and inject them into `*ServiceImpl` constructors behind interfaces (`ICustomerService`, `IFlightService`, `IHotelService`, `ITourService`, `IBookingService`, `IPaymentService`).
* **Zero SQL in Services / Zero Business Logic in DAOs:** All SQL queries live exclusively in `*DaoSql` classes using parameterized `SqlCommand` statements, while services contain zero console I/O or raw SQL.

### 4.2 Object-Oriented Design Principles
* **Encapsulation:** Entity classes use private backing fields with validated public properties and contain zero database access code.
* **Interface & Runtime Polymorphism (`IBookable`):** Implemented by `Flight`, `Hotel`, and `Tour` (`CheckAvailability`, `Reserve`, `Release`), allowing polymorphic reservation loops across mixed `List<IBookable>` collections without type-checking branches.
* **Inheritance & Abstraction (`Booking` $\rightarrow$ `StandardBooking`, `PackageBooking`):** Abstract `Booking` encapsulates shared state, `Confirm()`, `Cancel()`, and `CalculateRefund()`, while `PackageBooking` overrides `CalculateTotal()`.
* **Composition & Value Objects:** `Customer` composes a collection of `Booking` itinerary items; `PackageBooking` composes `Flight`, `Hotel`, and `Tour` references; `Money` models an immutable currency-aware value type.

---

## 5. Project Folder Structure

```text
TravelMate/
├── Database/
│   ├── TravelMateDB.sql              # DDL schema, constraints, indexes, unified view, and 210 seed rows
│   ├── constraints.sql           # Automated T-SQL constraint verification script (11 test cases)
│   └── ER_Diagram.png            # Entity-Relationship diagram exported from SSMS
├── TravelMate.App/
│   ├── Dao/                      # 6 DAO interfaces (I*Dao) & parameterized ADO.NET (*DaoSql) classes
│   ├── Entity/                   # Customer, Flight, Hotel, Tour, Booking, StandardBooking, PackageBooking, Payment, Money, IBookable
│   ├── Exceptions/               # 7 custom domain exception classes
│   ├── Main/                     # MainModule.cs — loop-driven interactive console UI
│   ├── Services/                 # Business services, auto-pricing, ReportGenerator (LINQ), ConcurrencyService
│   ├── Util/                     # PropertyUtil.cs (appsettings reader) & DBConnection.cs (SqlConnection factory)
│   ├── Program.cs                # Composition Root with explicit Main entry point and manual DI
│   ├── appsettings.json          # Externalized SQL Server connection string configuration
│   └── TravelMate.App.csproj
├── TravelMate.Tests/
│   ├── CustomerServiceTests.cs       # Customer CRUD & passport validation unit tests
│   ├── InventoryServiceTests.cs      # Flight, Hotel, Tour inventory & boundary unit tests
│   ├── BookingServiceTests.cs        # Auto-pricing, bundle discount, date & cancellation unit tests
│   ├── PaymentServiceTests.cs        # Payment amount matching & refund validation unit tests
│   ├── DomainAndReportTests.cs       # Polymorphism, LINQ analytics, & concurrency unit tests
│   └── TravelMate.Tests.csproj
├── TravelMate.slnx
├── .gitignore
└── README.md
```

---

## 6. Database Design (`TravelMateDB`)

### 6.1 Schema & Entity-Relationship Overview
* **Database Name:** `TravelMateDB` (diagram available at `Database/ER_Diagram.png`).
* **Core Tables (6):** `Customer`, `Flight`, `Hotel`, `Tour`, `Booking`, and `Payment` using `INT IDENTITY(1,1)` primary keys, `NVARCHAR`, `DECIMAL(10,2)`, `DATETIME2`, and `DATE` data types.
* **Relationships (2):**
  * `Customer` (`1`) $\rightarrow$ `Booking` (`Many`) via `FK_Booking_Customer` (`Booking.CustomerID`).
  * `Booking` (`1`) $\rightarrow$ `Payment` (`Many`) via `FK_Payment_Booking` (`Payment.BookingID`).

### 6.2 Constraints, Indexes & Unified View
* **Data Integrity Constraints:**
  * `UNIQUE` constraint on `Customer.Email`.
  * `CHECK` constraints ensuring `SeatsAvailable >= 0`, `RoomsAvailable >= 0`, `SlotsAvailable >= 0`, `Price >= 0`, `TotalAmount >= 0`, `AmountPaid > 0`, valid `BookingType` (`Flight`, `Hotel`, `Tour`, `Package`), valid `Status` (`Confirmed`, `Cancelled`, `Completed`, `PendingPayment`), and valid `Method` (`UPI`, `Credit Card`, `Debit Card`, `Net Banking`, `Cash`).
  * `DEFAULT 'Confirmed'` constraint on `Booking.Status`.
* **Performance Indexes:** Non-clustered indexes on `Booking(CustomerID)`, `Booking(Status, BookingDate)`, and `Payment(BookingID)`.
* **Unified View (`vw_CustomerUnifiedItinerary`):** Joins `Booking` with `Customer`, `Flight`, `Hotel`, and `Tour` to present human-readable itinerary details across all booking types.
* **Seed Data & Constraint Verification:** `TravelMateDB.sql` seeds 11 customers, 10 flights, 10 hotels, 10 tours, 10 payments, and **210 total bookings** via a SQL CTE. `Database/constraints.sql` verifies all 11 `UNIQUE`, `CHECK`, `DEFAULT`, and `FOREIGN KEY` constraints.

---

## 7. Prerequisites & Setup Instructions

### 7.1 Software Requirements
* [.NET 10 SDK](https://dotnet.microsoft.com/download) (`net10.0`)
* Microsoft SQL Server (Express, Developer, or LocalDB) & SQL Server Management Studio (SSMS)
* Git

### 7.2 Database Initialization
1. Open **SQL Server Management Studio (SSMS)** and connect to your SQL Server instance (e.g., `localhost` or `.\SQLEXPRESS`).
2. Open `Database/TravelMateDB.sql` and press **`F5` (Execute)** to create `TravelMateDB`, all 6 tables, constraints, indexes, `vw_CustomerUnifiedItinerary`, and the 210+ seed records.
3. *(Optional)* Open `Database/constraints.sql` and execute it to verify that invalid rows are rejected and valid inserts succeed.

### 7.3 Application Configuration
Verify that the connection string in `TravelMate.App/appsettings.json` matches your SQL Server instance (`PropertyUtil.GetPropertyString()` reads this file without hardcoding credentials in C# source code):

```json
{
  "ConnectionStrings": {
    "TravelMateDB": "Server=localhost;Database=TravelMateDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

---

## 8. Running the Application & Console Menu Guide

### 8.1 Launch Command
Run the console application from the root `TravelMate/` directory:

```powershell
dotnet run --project TravelMate.App
```

### 8.2 Interactive Console Menu Options
`MainModule` displays current active bookings and available inventory on startup, then runs a continuous loop covering all service and domain operations:

| Menu Option | Module | Operations Covered |
| :--- | :--- | :--- |
| **1** | **Customer Operations** | `GetCustomerById`, `GetAllCustomers`, `AddCustomer`, `UpdateCustomer`, `DeleteCustomer` |
| **2** | **Flight Operations** | `GetFlightById`, `GetAllFlights`, `AddFlight`, `UpdateFlight`, `DeleteFlight` |
| **3** | **Hotel Operations** | `GetHotelById`, `GetAllHotels`, `AddHotel`, `UpdateHotel`, `DeleteHotel` |
| **4** | **Tour Operations** | `GetTourById`, `GetAllTours`, `AddTour`, `UpdateTour`, `DeleteTour` |
| **5** | **Booking Operations** | `GetBookingById`, `GetAllBookings`, `AddBooking` (Single & Package auto-pricing), `UpdateBooking`, `DeleteBooking` / Cancel |
| **6** | **Payment Operations** | `GetPaymentById`, `GetAllPayments`, `AddPayment` (exact-total check), `UpdatePayment`, `DeletePayment`, Refund processing |
| **7** | **Reports (`ReportGenerator`)** | All 6 LINQ analytical reports (Popular Destinations, Upcoming Itinerary, Monthly Revenue, Low Inventory, Cancellation Rate, Top Customers) |
| **8** | **Concurrency Demo** | Parallel package availability check & reservation with before/after timestamps |
| **9** | **Domain Model & OOP Demo** | Live `IBookable` polymorphism, `PackageBooking` 10% bundle discount calculation, and encapsulation rule checks |
| **0** | **Exit** | Cleanly closes database resources and exits the application |

---

## 9. Unit Testing & Code Coverage

### 9.1 NUnit + Moq Test Suite (65 Passing Tests)
`TravelMate.Tests` contains **65 automated unit tests** using **NUnit** and **Moq** (`Mock<I*Dao>`) so every service rule runs in milliseconds without a live database:

| Scenario ID | Area | Test Coverage Summary |
| :--- | :--- | :--- |
| **TC01** | Inventory Boundary | Exceeding available seats/rooms/slots raises `InventoryUnavailableException`; stock never drops below `0` |
| **TC02** | Booking Date | Invalid past booking/travel dates raise `InvalidBookingDateException` |
| **TC03** | Cancellation Policy | Cancelling `Cancelled` or `Completed` bookings raises `BookingCancellationException` |
| **TC04** | Refund Validation | Requesting a refund with missing or invalid payment raises `RefundCalculationException` |
| **TC05** | Passport Validation | International travel with null or malformed passport raises `PassportValidationException` |
| **TC06** | Payment Validation | Paying an amount different from `TotalAmount` raises `PaymentMismatchException` |
| **TC07** | Package Pricing | Data-driven `[TestCase]` tests proving the 10% bundle discount applies only with $\ge 2$ components |
| **TC08** | Lookup Exception | Querying a non-existent `BookingID` raises `BookingNotFoundException` with exact error message |
| **TC09** | LINQ Analytics | `ReportGenerator` methods verified with both populated collections and empty lists |
| **TC10** | Polymorphism | Mixed `List<IBookable>` (`Flight`, `Hotel`, `Tour`) reserves inventory without type branching |

Execute all 65 tests:
```powershell
dotnet test .\TravelMate.slnx
```

### 9.2 Generating HTML Code Coverage Reports
```powershell
dotnet test .\TravelMate.slnx --collect:"XPlat Code Coverage" --results-directory .\TestResults
reportgenerator -reports:".\TestResults\**\coverage.cobertura.xml" -targetdir:"coveragereport" -reporttypes:"Html" -classfilters:"-*MainModule;-*DaoSql;-*DBConnection;-*Program"
```
