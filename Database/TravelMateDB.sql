CREATE DATABASE TravelMateDB;
GO

USE TravelMateDB;

-- 3.1 CUSTOMER TABLE
CREATE TABLE Customer
(
    CustomerID INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    PassportNumber NVARCHAR(30) NULL 
);

-- 3.2 FLIGHT TABLE
CREATE TABLE Flight
(
    FlightID INT IDENTITY(1,1) PRIMARY KEY,
    FlightNumber NVARCHAR(20) NOT NULL,
    Origin NVARCHAR(50) NOT NULL,
    Destination NVARCHAR(50) NOT NULL,
    DepartureTime DATETIME2 NOT NULL,
    SeatsAvailable INT NOT NULL
        CONSTRAINT CK_Flight_Seats CHECK (SeatsAvailable >= 0),
    Price DECIMAL(10,2) NOT NULL
        CONSTRAINT CK_Flight_Price CHECK (Price >= 0)
);

-- 3.3 HOTEL TABLE
CREATE TABLE Hotel
(
    HotelID INT IDENTITY(1,1) PRIMARY KEY,
    HotelName NVARCHAR(100) NOT NULL,
    City NVARCHAR(50) NOT NULL,
    RoomsAvailable INT NOT NULL
        CONSTRAINT CK_Hotel_Rooms CHECK (RoomsAvailable >= 0),
    PricePerNight DECIMAL(10,2) NOT NULL
        CONSTRAINT CK_Hotel_Price CHECK (PricePerNight >= 0)
);

-- 3.4 TOUR TABLE
CREATE TABLE Tour
(
    TourID INT IDENTITY(1,1) PRIMARY KEY,
    TourName NVARCHAR(100) NOT NULL,
    City NVARCHAR(50) NOT NULL,
    SlotsAvailable INT NOT NULL
        CONSTRAINT CK_Tour_Slots CHECK (SlotsAvailable >= 0),
    Price DECIMAL(10,2) NOT NULL
        CONSTRAINT CK_Tour_Price CHECK (Price >= 0)
);

-- 3.5 BOOKING TABLE
CREATE TABLE Booking
(
    BookingID INT IDENTITY(1,1) PRIMARY KEY,
    CustomerID INT NOT NULL,
    BookingDate DATE NOT NULL,
    BookingType NVARCHAR(20) NOT NULL,
    ReferenceID INT NOT NULL,
    Status NVARCHAR(20) NOT NULL
        CONSTRAINT DF_Booking_Status DEFAULT 'Confirmed',
    TotalAmount DECIMAL(10,2) NOT NULL
        CONSTRAINT CK_Booking_Amount CHECK (TotalAmount >= 0),

    CONSTRAINT FK_Booking_Customer
        FOREIGN KEY (CustomerID)
        REFERENCES Customer(CustomerID),

    CONSTRAINT CK_Booking_Type
        CHECK (BookingType IN ('Flight', 'Hotel', 'Tour', 'Package')),

    CONSTRAINT CK_Booking_Status
        CHECK (Status IN ('Confirmed', 'Cancelled', 'Completed', 'PendingPayment'))
);

-- 3.6 PAYMENT TABLE
CREATE TABLE Payment
(
    PaymentID INT IDENTITY(1,1) PRIMARY KEY,
    BookingID INT NOT NULL,
    AmountPaid DECIMAL(10,2) NOT NULL
        CONSTRAINT CK_Payment_AmountPaid CHECK (AmountPaid > 0),
    PaymentDate DATE NOT NULL,
    Method NVARCHAR(30) NOT NULL,

    CONSTRAINT FK_Payment_Booking
        FOREIGN KEY (BookingID)
        REFERENCES Booking(BookingID),

    CONSTRAINT CK_Payment_Method
        CHECK (Method IN ('UPI', 'Credit Card', 'Debit Card', 'Net Banking', 'Cash'))
);

CREATE NONCLUSTERED INDEX IX_Booking_CustomerID ON Booking(CustomerID);
CREATE NONCLUSTERED INDEX IX_Booking_Status_Date ON Booking(Status, BookingDate);
CREATE NONCLUSTERED INDEX IX_Payment_BookingID  ON Payment(BookingID);
GO

CREATE VIEW vw_CustomerUnifiedItinerary AS
SELECT 
    b.BookingID,
    c.CustomerID,
    c.FirstName + ' ' + c.LastName AS CustomerName,
    c.Email,
    c.PassportNumber,
    b.BookingDate,
    b.BookingType,
    CASE b.BookingType
        WHEN 'Flight'  THEN f.FlightNumber + ' (' + f.Origin + ' -> ' + f.Destination + ')'
        WHEN 'Hotel'   THEN h.HotelName + ' (' + h.City + ')'
        WHEN 'Tour'    THEN t.TourName + ' (' + t.City + ')'
        WHEN 'Package' THEN 'Multi-Component Bundle #' + CAST(b.ReferenceID AS NVARCHAR(10))
    END AS ItemDetails,
    b.Status,
    b.TotalAmount
FROM Booking b
INNER JOIN Customer c ON b.CustomerID = c.CustomerID
LEFT JOIN Flight f    ON b.BookingType = 'Flight' AND b.ReferenceID = f.FlightID
LEFT JOIN Hotel h     ON b.BookingType = 'Hotel'  AND b.ReferenceID = h.HotelID
LEFT JOIN Tour t      ON b.BookingType = 'Tour'   AND b.ReferenceID = t.TourID;
GO

-- 6.1 CUSTOMER SAMPLE DATA (11 RECORDS - includes 1 NULL passport for validation testing)
INSERT INTO Customer (FirstName, LastName, Email, PassportNumber)
VALUES
('Arun', 'Kumar', 'arun@gmail.com', 'P100001'),
('Priya', 'Sharma', 'priya@gmail.com', 'P100002'),
('Rahul', 'Verma', 'rahul@gmail.com', 'P100003'),
('Sneha', 'Ravi', 'sneha@gmail.com', 'P100004'),
('Karthik', 'Raj', 'karthik@gmail.com', 'P100005'),
('Divya', 'Menon', 'divya@gmail.com', 'P100006'),
('Vikram', 'Singh', 'vikram@gmail.com', 'P100007'),
('Ananya', 'Iyer', 'ananya@gmail.com', 'P100008'),
('Rohit', 'Das', 'rohit@gmail.com', 'P100009'),
('Meera', 'Nair', 'meera@gmail.com', 'P100010'),
('Kiran', 'Bose', 'domestic@gmail.com', NULL);

-- 6.2 FLIGHT SAMPLE DATA (10 RECORDS - FlightID 7 has low stock for alerts)
INSERT INTO Flight (FlightNumber, Origin, Destination, DepartureTime, SeatsAvailable, Price)
VALUES
('AI101', 'Chennai', 'Delhi', '2026-12-01 08:00', 50, 6500.00),
('AI102', 'Mumbai', 'Bangalore', '2026-12-02 10:30', 40, 5200.00),
('6E201', 'Chennai', 'Mumbai', '2026-12-03 14:00', 35, 4800.00),
('6E202', 'Delhi', 'Kolkata', '2026-12-04 09:15', 45, 5500.00),
('UK301', 'Bangalore', 'Hyderabad', '2026-12-05 11:00', 30, 3500.00),
('AI103', 'Mumbai', 'Delhi', '2026-12-06 16:30', 25, 7200.00),
('6E203', 'Coimbatore', 'Chennai', '2026-12-07 07:45', 3, 2800.00),
('UK302', 'Kolkata', 'Bangalore', '2026-12-08 13:20', 40, 6100.00),
('AI104', 'Hyderabad', 'Mumbai', '2026-12-09 18:00', 35, 4900.00),
('6E204', 'Chennai', 'Goa', '2026-12-10 06:30', 30, 5800.00);

-- 6.3 HOTEL SAMPLE DATA (10 RECORDS - HotelID 7 has low stock for alerts)
INSERT INTO Hotel (HotelName, City, RoomsAvailable, PricePerNight)
VALUES
('Grand Palace', 'Delhi', 20, 3500.00),
('Ocean View', 'Goa', 15, 4200.00),
('City Comfort', 'Mumbai', 25, 2800.00),
('Royal Stay', 'Jaipur', 18, 3200.00),
('Green Valley', 'Ooty', 12, 2500.00),
('Sunrise Resort', 'Kochi', 20, 3800.00),
('Mountain Retreat', 'Manali', 2, 4500.00),
('Lake View Inn', 'Udaipur', 15, 3000.00),
('Urban Suites', 'Bangalore', 30, 2700.00),
('Beach Paradise', 'Chennai', 22, 3300.00);

-- 6.4 TOUR SAMPLE DATA (10 RECORDS - TourID 5 has low stock for alerts)
INSERT INTO Tour (TourName, City, SlotsAvailable, Price)
VALUES
('Heritage City Tour', 'Delhi', 30, 1500.00),
('Beach Adventure', 'Goa', 25, 2200.00),
('Hill Station Tour', 'Ooty', 20, 1800.00),
('Palace Tour', 'Jaipur', 25, 1600.00),
('Backwater Cruise', 'Kochi', 4, 2500.00),
('Mountain Trekking', 'Manali', 20, 3000.00),
('City Sightseeing', 'Mumbai', 30, 1200.00),
('Lake Boat Ride', 'Udaipur', 18, 1400.00),
('Temple Tour', 'Chennai', 25, 1000.00),
('Garden Tour', 'Bangalore', 20, 1100.00);

-- 6.5 INITIAL BOOKING SAMPLE DATA (10 RECORDS)
INSERT INTO Booking (CustomerID, BookingDate, BookingType, ReferenceID, TotalAmount, Status)
VALUES
(1, '2026-11-20', 'Flight', 1, 6500.00, DEFAULT),
(2, '2026-11-20', 'Hotel', 2, 8400.00, DEFAULT),
(3, '2026-11-20', 'Tour', 3, 1800.00, DEFAULT),
(4, '2026-11-21', 'Flight', 4, 5500.00, DEFAULT),
(5, '2026-11-21', 'Hotel', 5, 5000.00, DEFAULT),
(6, '2026-11-21', 'Tour', 6, 3000.00, DEFAULT),
(7, '2026-11-21', 'Flight', 7, 2800.00, DEFAULT),
(8, '2026-11-22', 'Hotel', 8, 6000.00, DEFAULT),
(9, '2026-11-22', 'Tour', 9, 1000.00, DEFAULT),
(10, '2026-11-22', 'Flight', 10, 5800.00, DEFAULT);

-- 6.6 PAYMENT SAMPLE DATA (10 RECORDS)
INSERT INTO Payment (BookingID, AmountPaid, PaymentDate, Method)
VALUES
(1, 6500.00, '2026-11-20', 'UPI'),
(2, 8400.00, '2026-11-20', 'Credit Card'),
(3, 1800.00, '2026-11-20', 'UPI'),
(4, 5500.00, '2026-11-21', 'Debit Card'),
(5, 5000.00, '2026-11-21', 'UPI'),
(6, 3000.00, '2026-11-21', 'Net Banking'),
(7, 2800.00, '2026-11-21', 'UPI'),
(8, 6000.00, '2026-11-22', 'Credit Card'),
(9, 1000.00, '2026-11-22', 'UPI'),
(10, 5800.00, '2026-11-22', 'Debit Card');

-- 6.7 GENERATE 200 ADDITIONAL BOOKING RECORDS (Highest-volume table: 210 total)
;WITH Numbers AS
(
    SELECT TOP (200)
        ROW_NUMBER() OVER (ORDER BY object_id) AS RowNum
    FROM sys.all_objects
)
INSERT INTO Booking (CustomerID, BookingDate, BookingType, ReferenceID, Status, TotalAmount)
SELECT
    ((N.RowNum - 1) % 10) + 1,
    DATEADD(DAY, N.RowNum, CAST('2026-11-22' AS DATE)),
    CASE (N.RowNum % 4)
        WHEN 1 THEN 'Flight'
        WHEN 2 THEN 'Hotel'
        WHEN 3 THEN 'Tour'
        ELSE 'Package'
    END,
    ((N.RowNum - 1) % 10) + 1,
    CASE
        WHEN N.RowNum % 10 = 0 THEN 'Cancelled'
        WHEN N.RowNum % 7 = 0  THEN 'PendingPayment'
        WHEN N.RowNum % 5 = 0  THEN 'Completed'
        ELSE 'Confirmed'
    END,
    CASE (N.RowNum % 4)
        WHEN 1 THEN F.Price
        WHEN 2 THEN H.PricePerNight
        WHEN 3 THEN T.Price
        ELSE ROUND((F.Price + H.PricePerNight + T.Price) * 0.90, 2)
    END
FROM Numbers N
LEFT JOIN Flight F ON F.FlightID = ((N.RowNum - 1) % 10) + 1
LEFT JOIN Hotel H  ON H.HotelID  = ((N.RowNum - 1) % 10) + 1
LEFT JOIN Tour T   ON T.TourID   = ((N.RowNum - 1) % 10) + 1;