USE TravelMateDB;
GO

PRINT 'SPRINT 1 (S1-T5): DATABASE CONSTRAINT VERIFICATION';

-- Test 1: UNIQUE constraint on Customer.Email (Expect REJECT)
BEGIN TRY
    INSERT INTO Customer (FirstName, LastName, Email, PassportNumber)
    VALUES ('Duplicate', 'User', 'arun@gmail.com', 'P999999');
    PRINT '[FAIL] Test 1: Duplicate Email was unexpectedly accepted!';
END TRY
BEGIN CATCH
    PRINT '[PASS] Test 1 (UNIQUE Email): Rejected -> ' + ERROR_MESSAGE();
END CATCH;

-- Test 2: CHECK constraint on Flight.SeatsAvailable >= 0 (Expect REJECT)
BEGIN TRY
    INSERT INTO Flight (FlightNumber, Origin, Destination, DepartureTime, SeatsAvailable, Price)
    VALUES ('AI999', 'Chennai', 'London', '2027-01-10 10:00', -1, 45000.00);
    PRINT '[FAIL] Test 2: Negative SeatsAvailable was unexpectedly accepted!';
END TRY
BEGIN CATCH
    PRINT '[PASS] Test 2 (CHECK SeatsAvailable >= 0): Rejected -> ' + ERROR_MESSAGE();
END CATCH;

-- Test 3: CHECK constraint on Hotel.RoomsAvailable >= 0 (Expect REJECT)
BEGIN TRY
    INSERT INTO Hotel (HotelName, City, RoomsAvailable, PricePerNight)
    VALUES ('Invalid Hotel', 'Delhi', -5, 3000.00);
    PRINT '[FAIL] Test 3: Negative RoomsAvailable was unexpectedly accepted!';
END TRY
BEGIN CATCH
    PRINT '[PASS] Test 3 (CHECK RoomsAvailable >= 0): Rejected -> ' + ERROR_MESSAGE();
END CATCH;

-- Test 4: CHECK constraint on Tour.Price >= 0 (Expect REJECT)
BEGIN TRY
    INSERT INTO Tour (TourName, City, SlotsAvailable, Price)
    VALUES ('Invalid Tour', 'Goa', 10, -500.00);
    PRINT '[FAIL] Test 4: Negative Tour Price was unexpectedly accepted!';
END TRY
BEGIN CATCH
    PRINT '[PASS] Test 4 (CHECK Tour Price >= 0): Rejected -> ' + ERROR_MESSAGE();
END CATCH;

-- Test 5: FOREIGN KEY constraint on Booking.CustomerID (Expect REJECT)
BEGIN TRY
    INSERT INTO Booking (CustomerID, BookingDate, BookingType, ReferenceID, TotalAmount)
    VALUES (9999, '2026-12-15', 'Flight', 1, 6500.00);
    PRINT '[FAIL] Test 5: Non-existent CustomerID was unexpectedly accepted!';
END TRY
BEGIN CATCH
    PRINT '[PASS] Test 5 (FK CustomerID): Rejected -> ' + ERROR_MESSAGE();
END CATCH;

-- Test 6: CHECK constraint on Booking.BookingType (Expect REJECT)
BEGIN TRY
    INSERT INTO Booking (CustomerID, BookingDate, BookingType, ReferenceID, TotalAmount)
    VALUES (1, '2026-12-15', 'Cruise', 1, 15000.00);
    PRINT '[FAIL] Test 6: Invalid BookingType was unexpectedly accepted!';
END TRY
BEGIN CATCH
    PRINT '[PASS] Test 6 (CHECK BookingType): Rejected -> ' + ERROR_MESSAGE();
END CATCH;

-- Test 7: CHECK constraint on Booking.Status (Expect REJECT)
BEGIN TRY
    INSERT INTO Booking (CustomerID, BookingDate, BookingType, ReferenceID, Status, TotalAmount)
    VALUES (1, '2026-12-15', 'Flight', 1, 'UnknownStatus', 6500.00);
    PRINT '[FAIL] Test 7: Invalid Booking Status was unexpectedly accepted!';
END TRY
BEGIN CATCH
    PRINT '[PASS] Test 7 (CHECK Booking Status): Rejected -> ' + ERROR_MESSAGE();
END CATCH;

-- Test 8: FOREIGN KEY constraint on Payment.BookingID (Expect REJECT)
BEGIN TRY
    INSERT INTO Payment (BookingID, AmountPaid, PaymentDate, Method)
    VALUES (99999, 5000.00, '2026-12-15', 'UPI');
    PRINT '[FAIL] Test 8: Non-existent BookingID in Payment was unexpectedly accepted!';
END TRY
BEGIN CATCH
    PRINT '[PASS] Test 8 (FK Payment.BookingID): Rejected -> ' + ERROR_MESSAGE();
END CATCH;

-- Test 9: CHECK constraint on Payment.AmountPaid > 0 (Expect REJECT)
BEGIN TRY
    INSERT INTO Payment (BookingID, AmountPaid, PaymentDate, Method)
    VALUES (1, 0.00, '2026-12-15', 'UPI');
    PRINT '[FAIL] Test 9: Zero AmountPaid was unexpectedly accepted!';
END TRY
BEGIN CATCH
    PRINT '[PASS] Test 9 (CHECK AmountPaid > 0): Rejected -> ' + ERROR_MESSAGE();
END CATCH;

-- Test 10: CHECK constraint on Payment.Method (Expect REJECT)
BEGIN TRY
    INSERT INTO Payment (BookingID, AmountPaid, PaymentDate, Method)
    VALUES (1, 5000.00, '2026-12-15', 'Bitcoin');
    PRINT '[FAIL] Test 10: Invalid Payment Method was unexpectedly accepted!';
END TRY
BEGIN CATCH
    PRINT '[PASS] Test 10 (CHECK Payment Method): Rejected -> ' + ERROR_MESSAGE();
END CATCH;

-- Test 11: Valid insert and DEFAULT Status check (Expect ACCEPT, then rollback)
BEGIN TRANSACTION;
BEGIN TRY
    INSERT INTO Booking (CustomerID, BookingDate, BookingType, ReferenceID, TotalAmount)
    VALUES (1, '2026-12-20', 'Package', 1, 10000.00);

    DECLARE @NewID INT = SCOPE_IDENTITY();
    DECLARE @AssignedStatus NVARCHAR(20);
    SELECT @AssignedStatus = Status FROM Booking WHERE BookingID = @NewID;

    IF @AssignedStatus = 'Confirmed'
        PRINT '[PASS] Test 11 (Valid Package Insert & DEFAULT Status): Accepted with Status = Confirmed';
    ELSE
        PRINT '[FAIL] Test 11: Default status was not Confirmed!';
END TRY
BEGIN CATCH
    PRINT '[FAIL] Test 11: Valid insert failed unexpectedly -> ' + ERROR_MESSAGE();
END CATCH;
ROLLBACK TRANSACTION;
GO