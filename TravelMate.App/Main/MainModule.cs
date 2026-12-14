using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TravelMate.App.Entity;
using TravelMate.App.Exceptions;
using TravelMate.App.Services;

namespace TravelMate.App.Main
{
    public class MainModule
    {
        private readonly ICustomerService _customerService;
        private readonly IFlightService _flightService;
        private readonly IHotelService _hotelService;
        private readonly ITourService _tourService;
        private readonly IBookingService _bookingService;
        private readonly IPaymentService _paymentService;
        private readonly ReportGenerator _reportGenerator;
        private readonly ConcurrencyService _concurrencyService;

        public MainModule(ICustomerService customerService, IFlightService flightService, IHotelService hotelService,
            ITourService tourService, IBookingService bookingService, IPaymentService paymentService,
            ReportGenerator reportGenerator, ConcurrencyService concurrencyService)
        {
            _customerService = customerService;
            _flightService = flightService;
            _hotelService = hotelService;
            _tourService = tourService;
            _bookingService = bookingService;
            _paymentService = paymentService;
            _reportGenerator = reportGenerator;
            _concurrencyService = concurrencyService;
        }

        public async Task RunAsync()
        {
            bool running = true;
            while (running)
            {
                Console.WriteLine("\n==================================================");
                Console.WriteLine("        TRAVELMATE - TRAVEL BOOKING SYSTEM        ");
                Console.WriteLine("==================================================");
                Console.WriteLine("1. Customer Operations");
                Console.WriteLine("2. Flight Operations");
                Console.WriteLine("3. Hotel Operations");
                Console.WriteLine("4. Tour Operations");
                Console.WriteLine("5. Booking Operations");
                Console.WriteLine("6. Payment Operations");
                Console.WriteLine("7. Package & Pricing Preview");
                Console.WriteLine("8. Analytics & Reports");
                Console.WriteLine("9. Multi-User Booking Simulation");
                Console.WriteLine("0. Exit");
                Console.Write("Select an option: ");

                string? choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1": HandleCustomerMenu(); break;
                        case "2": HandleFlightMenu(); break;
                        case "3": HandleHotelMenu(); break;
                        case "4": HandleTourMenu(); break;
                        case "5": await HandleBookingMenu(); break;
                        case "6": HandlePaymentMenu(); break;
                        case "7": RunDomainOperationsDemo(); break;
                        case "8": HandleReportsMenu(); break;
                        case "9": await HandleConcurrencyMenuAsync(); break;
                        case "0":
                            running = false;
                            Console.WriteLine("Exiting TravelMate. Safe travels!");
                            break;
                        default:
                            Console.WriteLine("[!] Invalid menu choice. Please select 0–9.");
                            break;
                    }
                }
                catch (BookingNotFoundException ex)
                {
                    Console.WriteLine($"[NOT FOUND] {ex.Message}");
                }
                catch (InventoryUnavailableException ex)
                {
                    Console.WriteLine($"[INVENTORY ERROR] {ex.Message}");
                }
                catch (InvalidBookingDateException ex)
                {
                    Console.WriteLine($"[DATE ERROR] {ex.Message}");
                }
                catch (BookingCancellationException ex)
                {
                    Console.WriteLine($"[CANCELLATION ERROR] {ex.Message}");
                }
                catch (RefundCalculationException ex)
                {
                    Console.WriteLine($"[FINANCE ESCALATION] {ex.Message}");
                }
                catch (PassportValidationException ex)
                {
                    Console.WriteLine($"[PASSPORT VALIDATION ERROR] {ex.Message}");
                }
                catch (PaymentMismatchException ex)
                {
                    Console.WriteLine($"[PAYMENT HELD - MISMATCH] {ex.Message}");
                }
                catch (FormatException)
                {
                    Console.WriteLine("[INPUT ERROR] Invalid format entered. Please enter numbers/dates in the expected format.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[ERROR] {ex.Message}");
                }
            }
        }

        // ==================== 1. CUSTOMER OPERATIONS ====================
        private void HandleCustomerMenu()
        {
            Console.WriteLine("\n--- Customer Operations ---");
            Console.WriteLine("1. Get Customer By ID | 2. View All | 3. Add | 4. Update | 5. Delete | 6. Validate Passport");
            Console.Write("Choice: ");
            switch (Console.ReadLine())
            {
                case "1":
                    int id = ReadInt("Enter Customer ID: ");
                    Console.WriteLine(_customerService.GetCustomerById(id));
                    break;
                case "2":
                    foreach (var c in _customerService.GetAllCustomers()) Console.WriteLine(c);
                    break;
                case "3":
                    var newCust = new Customer
                    {
                        FirstName = ReadString("First Name: "),
                        LastName = ReadString("Last Name: "),
                        Email = ReadString("Email: "),
                        PassportNumber = ReadOptionalString("Passport Number (optional): ")
                    };
                    _customerService.AddCustomer(newCust);
                    Console.WriteLine($"[OK] Added Customer with ID {newCust.CustomerID}");
                    break;
                case "4":
                    int updId = ReadInt("Customer ID to update: ");
                    var existing = _customerService.GetCustomerById(updId);
                    existing.FirstName = ReadString($"First Name ({existing.FirstName}): ");
                    existing.LastName = ReadString($"Last Name ({existing.LastName}): ");
                    existing.Email = ReadString($"Email ({existing.Email}): ");
                    existing.PassportNumber = ReadOptionalString($"Passport ({existing.PassportNumber ?? "None"}): ");
                    _customerService.UpdateCustomer(existing);
                    Console.WriteLine("[OK] Customer updated.");
                    break;
                case "5":
                    int delId = ReadInt("Customer ID to delete: ");
                    _customerService.DeleteCustomer(delId);
                    Console.WriteLine("[OK] Customer deleted.");
                    break;
                case "6":
                    int valId = ReadInt("Customer ID to validate for international travel: ");
                    var cust = _customerService.GetCustomerById(valId);
                    _customerService.ValidateForInternationalTravel(cust);
                    Console.WriteLine($"[OK] Passport '{cust.PassportNumber}' is valid for international travel.");
                    break;
                default:
                    Console.WriteLine("[!] Invalid sub-option.");
                    break;
            }
        }

        // ==================== 2. FLIGHT OPERATIONS ====================
        private void HandleFlightMenu()
        {
            Console.WriteLine("\n--- Flight Operations ---");
            Console.WriteLine("1. Get Flight By ID | 2. View All | 3. Add | 4. Update | 5. Delete");
            Console.Write("Choice: ");
            switch (Console.ReadLine())
            {
                case "1":
                    Console.WriteLine(_flightService.GetFlightById(ReadInt("Flight ID: ")));
                    break;
                case "2":
                    foreach (var f in _flightService.GetAllFlights()) Console.WriteLine(f);
                    break;
                case "3":
                    var fNew = new Flight
                    {
                        FlightNumber = ReadString("Flight Number: "),
                        Origin = ReadString("Origin: "),
                        Destination = ReadString("Destination: "),
                        DepartureTime = ReadDate("Departure Date (yyyy-MM-dd): "),
                        SeatsAvailable = ReadInt("Seats Available: "),
                        Price = ReadDecimal("Price: ")
                    };
                    _flightService.AddFlight(fNew);
                    Console.WriteLine($"[OK] Added Flight ID {fNew.FlightID}");
                    break;
                case "4":
                    var fUpd = _flightService.GetFlightById(ReadInt("Flight ID to update: "));
                    fUpd.SeatsAvailable = ReadInt($"New Seats Available ({fUpd.SeatsAvailable}): ");
                    fUpd.Price = ReadDecimal($"New Price ({fUpd.Price}): ");
                    _flightService.UpdateFlight(fUpd);
                    Console.WriteLine("[OK] Flight updated.");
                    break;
                case "5":
                    _flightService.DeleteFlight(ReadInt("Flight ID to delete: "));
                    Console.WriteLine("[OK] Flight deleted.");
                    break;
                default:
                    Console.WriteLine("[!] Invalid sub-option.");
                    break;  
            }
        }

        // ==================== 3. HOTEL OPERATIONS ====================
        private void HandleHotelMenu()
        {
            Console.WriteLine("\n--- Hotel Operations ---");
            Console.WriteLine("1. Get Hotel By ID | 2. View All | 3. Add | 4. Update | 5. Delete");
            Console.Write("Choice: ");
            switch (Console.ReadLine())
            {
                case "1":
                    Console.WriteLine(_hotelService.GetHotelById(ReadInt("Hotel ID: ")));
                    break;
                case "2":
                    foreach (var h in _hotelService.GetAllHotels()) Console.WriteLine(h);
                    break;
                case "3":
                    var hNew = new Hotel
                    {
                        HotelName = ReadString("Hotel Name: "),
                        City = ReadString("City: "),
                        RoomsAvailable = ReadInt("Rooms Available: "),
                        PricePerNight = ReadDecimal("Price Per Night: ")
                    };
                    _hotelService.AddHotel(hNew);
                    Console.WriteLine($"[OK] Added Hotel ID {hNew.HotelID}");
                    break;
                case "4":
                    var hUpd = _hotelService.GetHotelById(ReadInt("Hotel ID to update: "));
                    hUpd.RoomsAvailable = ReadInt($"New Rooms Available ({hUpd.RoomsAvailable}): ");
                    hUpd.PricePerNight = ReadDecimal($"New Price Per Night ({hUpd.PricePerNight}): ");
                    _hotelService.UpdateHotel(hUpd);
                    Console.WriteLine("[OK] Hotel updated.");
                    break;
                case "5":
                    _hotelService.DeleteHotel(ReadInt("Hotel ID to delete: "));
                    Console.WriteLine("[OK] Hotel deleted.");
                    break;
                default:
                    Console.WriteLine("[!] Invalid sub-option.");
                    break;
            }
        }

        // ==================== 4. TOUR OPERATIONS ====================
        private void HandleTourMenu()
        {
            Console.WriteLine("\n--- Tour Operations ---");
            Console.WriteLine("1. Get Tour By ID | 2. View All | 3. Add | 4. Update | 5. Delete");
            Console.Write("Choice: ");
            switch (Console.ReadLine())
            {
                case "1":
                    Console.WriteLine(_tourService.GetTourById(ReadInt("Tour ID: ")));
                    break;
                case "2":
                    foreach (var t in _tourService.GetAllTours()) Console.WriteLine(t);
                    break;
                case "3":
                    var tNew = new Tour
                    {
                        TourName = ReadString("Tour Name: "),
                        City = ReadString("City: "),
                        SlotsAvailable = ReadInt("Slots Available: "),
                        Price = ReadDecimal("Price: ")
                    };
                    _tourService.AddTour(tNew);
                    Console.WriteLine($"[OK] Added Tour ID {tNew.TourID}");
                    break;
                case "4":
                    var tUpd = _tourService.GetTourById(ReadInt("Tour ID to update: "));
                    tUpd.SlotsAvailable = ReadInt($"New Slots Available ({tUpd.SlotsAvailable}): ");
                    tUpd.Price = ReadDecimal($"New Price ({tUpd.Price}): ");
                    _tourService.UpdateTour(tUpd);
                    Console.WriteLine("[OK] Tour updated.");
                    break;
                case "5":
                    _tourService.DeleteTour(ReadInt("Tour ID to delete: "));
                    Console.WriteLine("[OK] Tour deleted.");
                    break;
                default:
                    Console.WriteLine("[!] Invalid sub-option.");
                    break;
            }
        }

        // ==================== 5. BOOKING OPERATIONS ====================
        private async Task HandleBookingMenu()
        {
            Console.WriteLine("\n--- Existing Bookings ---");
            var existingBookings = _bookingService.GetAllBookings();
            Console.WriteLine("BookingID | CustomerID | BookingType | ReferenceID | Status | TotalAmount");
            Console.WriteLine("----------|------------|-------------|-------------|--------|------------");
            foreach (var booking in existingBookings)
            {
                Console.WriteLine($"{booking.BookingID,-10}| {booking.CustomerID,-10}| {booking.BookingType,-11}| {booking.ReferenceID,-11}| {booking.Status,-6}| {new Money(booking.TotalAmount)}");
            }

            Console.WriteLine("\n--- Booking Operations ---");
            Console.WriteLine("1. Get By ID | 2. View All (Top 20) | 3. Add Booking | 4. Update Status | 5. Delete | 6. Cancel Booking | 7. Calculate Refund | 8. Create Package");
            Console.Write("Choice: ");
            switch (Console.ReadLine())
            {
                case "1":
                    Console.WriteLine(_bookingService.GetBookingById(ReadInt("Booking ID: ")));
                    break;
                case "2":
                    var all = _bookingService.GetAllBookings();
                    Console.WriteLine($"Total Bookings in DB: {all.Count} (Showing first 20):");
                    foreach (var b in all.Take(20)) Console.WriteLine(b);
                    break;
                case "3":
                    var customerId = ReadInt("Customer ID: ");
                    var bookingDate = ReadDate("Booking Date (yyyy-MM-dd): ");
                    var travelDate = ReadDate("Travel Date (yyyy-MM-dd): ");
                    var bookingType = ReadString("Type (Flight / Hotel / Tour): ");
                    int nights = 1;

                    string normalizedType = bookingType.Trim().ToLowerInvariant();
                    if (normalizedType == "hotel")
                        nights = ReadOptionalInt("Number of Nights (default 1): ", 1);

                    DisplayAvailableInventory(normalizedType);
                    var referenceId = ReadInt("Reference ID (choose from the available items above): ");

                    var bNew = new StandardBooking
                    {
                        CustomerID = customerId,
                        BookingDate = bookingDate,
                        TravelDate = travelDate,
                        BookingType = bookingType,
                        ReferenceID = referenceId,
                        Status = "Confirmed",
                        Nights = nights
                    };

                    _bookingService.AddBooking(bNew);
                    Console.WriteLine($"[OK] Booking created with ID {bNew.BookingID}");
                    PrintBookingPriceBreakdown(bNew);
                    break;
                case "4":
                    var bUpd = _bookingService.GetBookingById(ReadInt("Booking ID to update: "));
                    bUpd.Status = ReadString("New Status (Confirmed / Completed / PendingPayment): ");
                    _bookingService.UpdateBooking(bUpd);
                    Console.WriteLine("[OK] Booking updated.");
                    break;
                case "5":
                    _bookingService.DeleteBooking(ReadInt("Booking ID to delete: "));
                    Console.WriteLine("[OK] Booking deleted.");
                    break;
                case "6":
                    int cancelId = ReadInt("Booking ID to cancel: ");
                    _bookingService.CancelBooking(cancelId);
                    Console.WriteLine($"[OK] Booking #{cancelId} cancelled and inventory restored.");
                    break;
                case "7":
                    int refId = ReadInt("Booking ID for refund calculation: ");
                    decimal refund = _bookingService.CalculateRefund(refId);
                    Console.WriteLine($"[OK] Eligible Refund Amount: {new Money(refund)}");
                    break;
                case "8":
                    var packageCustomer = _customerService.GetCustomerById(ReadInt("Customer ID: "));
                    Console.WriteLine("\nAvailable Flights:");
                    foreach (var flight in _flightService.GetAllFlights())
                        Console.WriteLine($"  FlightID: {flight.FlightID} | {flight.Origin} -> {flight.Destination} | Seats: {flight.SeatsAvailable} | Unit Price: {new Money(flight.Price)}");
                    var packageFlight = _flightService.GetFlightById(ReadInt("Flight ID: "));

                    Console.WriteLine("\nAvailable Hotels:");
                    foreach (var hotel in _hotelService.GetAllHotels())
                        Console.WriteLine($"  HotelID: {hotel.HotelID} | {hotel.HotelName} ({hotel.City}) | Rooms: {hotel.RoomsAvailable} | Price/Night: {new Money(hotel.PricePerNight)}");
                    var packageHotel = _hotelService.GetHotelById(ReadInt("Hotel ID: "));

                    Console.WriteLine("\nAvailable Tours:");
                    foreach (var tour in _tourService.GetAllTours())
                        Console.WriteLine($"  TourID: {tour.TourID} | {tour.TourName} ({tour.City}) | Slots: {tour.SlotsAvailable} | Unit Price: {new Money(tour.Price)}");
                    var packageTour = _tourService.GetTourById(ReadInt("Tour ID: "));
                    int packageNights = ReadOptionalInt("Number of Nights (default 1): ", 1);

                    var package = await _bookingService.BookPackageAsync(packageCustomer, packageFlight, packageHotel, packageTour, packageNights);
                    Console.WriteLine($"[OK] Package created with ID {package.BookingID}");
                    Console.WriteLine($"  Flight: {new Money(packageFlight.Price)}");
                    Console.WriteLine($"  Hotel: {new Money(packageHotel.PricePerNight)} x {packageNights} nights = {new Money(packageHotel.PricePerNight * packageNights)}");
                    Console.WriteLine($"  Tour: {new Money(packageTour.Price)}");
                    Console.WriteLine("  Package Discount: 10%");
                    Console.WriteLine($"  Final Total: {new Money(package.TotalAmount)}");
                    break;
                default:
                    Console.WriteLine("[!] Invalid sub-option.");
                    break;
            }
        }

        // ==================== 6. PAYMENT OPERATIONS ====================
        private void HandlePaymentMenu()
        {
            Console.WriteLine("\n--- Payment Operations ---");
            Console.WriteLine("1. Get By ID | 2. View All | 3. Add Raw Payment | 4. Update | 5. Delete | 6. Record Verified Payment");
            Console.Write("Choice: ");
            switch (Console.ReadLine())
            {
                case "1":
                    Console.WriteLine(_paymentService.GetPaymentById(ReadInt("Payment ID: ")));
                    break;
                case "2":
                    foreach (var p in _paymentService.GetAllPayments()) Console.WriteLine(p);
                    break;
                case "3":
                    var pNew = new Payment
                    {
                        BookingID = ReadInt("Booking ID: "),
                        AmountPaid = ReadDecimal("Amount Paid: "),
                        PaymentDate = DateTime.Today,
                        Method = ReadString("Method (UPI / Credit Card / Debit Card / Net Banking / Cash): ")
                    };
                    _paymentService.AddPayment(pNew);
                    Console.WriteLine($"[OK] Payment recorded with ID {pNew.PaymentID}");
                    break;
                case "4":
                    var pUpd = _paymentService.GetPaymentById(ReadInt("Payment ID to update: "));
                    pUpd.Method = ReadString($"New Method ({pUpd.Method}): ");
                    _paymentService.UpdatePayment(pUpd);
                    Console.WriteLine("[OK] Payment updated.");
                    break;
                case "5":
                    _paymentService.DeletePayment(ReadInt("Payment ID to delete: "));
                    Console.WriteLine("[OK] Payment deleted.");
                    break;
                case "6":
                    var verifiedPay = new Payment
                    {
                        BookingID = ReadInt("Booking ID: "),
                        AmountPaid = ReadDecimal("Amount Paid: "),
                        PaymentDate = DateTime.Today,
                        Method = ReadString("Method (UPI / Credit Card / Debit Card / Net Banking / Cash): ")
                    };
                    _paymentService.RecordPayment(verifiedPay);
                    Console.WriteLine($"[OK] Verified payment recorded (ID {verifiedPay.PaymentID}) and booking confirmed!");
                    break;
                default:
                    Console.WriteLine("[!] Invalid sub-option.");
                    break;
            }
        }

        // ==================== 7. DOMAIN OPERATIONS DEMO ====================
        private void RunDomainOperationsDemo()
        {
            Console.WriteLine("\n--- Domain Model & OOP Polymorphism Demo ---");

            var flight = new Flight(101, "AI-999", "Chennai", "London", DateTime.Today.AddDays(15), 10, 50000m);
            var hotel = new Hotel(201, "The Savoy", "London", 5, 15000m);
            var tour = new Tour(301, "Thames Cruise", "London", 8, 5000m);

            // Runtime polymorphism over IBookable without any type-checking branching
            List<IBookable> items = new() { flight, hotel, tour };
            Console.WriteLine("Reserving 1 unit across mixed IBookable list polymorphically:");
            foreach (var item in items)
            {
                item.Reserve(1);
                Console.WriteLine($"  -> Reserved 1x {item.ItemName}");
            }

            // PackageBooking bundle discount rule (at least 2 components -> 10% discount)
            var customer = new Customer(1, "Arun", "Kumar", "arun@gmail.com", "P100001");
            var pkg = new PackageBooking(501, customer, DateTime.Today, DateTime.Today.AddDays(15), flight, hotel, tour, nights: 2);
            customer.AddBooking(pkg);

            Console.WriteLine($"\nPackage Booking Total (Flight + 2N Hotel + Tour with 10% bundle discount): {new Money(pkg.CalculateTotal())}");
            Console.WriteLine($"Customer Unified Itinerary Count: {customer.GetFullItinerary().Count}");
            Console.WriteLine($"Calculated Refund if Cancelled Today: {new Money(pkg.CalculateRefund())}");
        }

        // ==================== 8. REPORTS MENU ====================
        private void HandleReportsMenu()
        {
            Console.WriteLine("\n--- Analytics & Reports ---");
            Console.WriteLine("1. Most Popular Flight Destinations");
            Console.WriteLine("2. Upcoming Itinerary By Customer");
            Console.WriteLine("3. Monthly Booking Revenue");
            Console.WriteLine("4. Low Inventory Alerts");
            Console.WriteLine("5. Cancellation Rate By Booking Type");
            Console.WriteLine("6. Top Spending Customers");
            Console.Write("Choice: ");

            var bookings = _bookingService.GetAllBookings();

            switch (Console.ReadLine())
            {
                case "1":
                    int topDest = ReadInt("Top N destinations: ");
                    var flights = _flightService.GetAllFlights();
                    foreach (var (dest, count) in _reportGenerator.GetMostPopularDestinations(bookings, flights, topDest))
                        Console.WriteLine($"  {dest}: {count} bookings");
                    break;
                case "2":
                    var cust = _customerService.GetCustomerById(ReadInt("Customer ID: "));
                    var upcoming = _reportGenerator.GetUpcomingItineraryByCustomer(bookings, cust);
                    Console.WriteLine($"Upcoming bookings for {cust.FirstName} {cust.LastName}: {upcoming.Count}");
                    foreach (var b in upcoming.Take(15)) Console.WriteLine($"  {b}");
                    break;
                case "3":
                    foreach (var kv in _reportGenerator.GetMonthlyBookingRevenue(bookings))
                        Console.WriteLine($"  {kv.Key}: {new Money(kv.Value)}");
                    break;
                case "4":
                    int threshold = ReadInt("Low inventory threshold (e.g., 5): ");
                    var alerts = _reportGenerator.GetLowInventoryAlerts(
                        _flightService.GetAllFlights(), _hotelService.GetAllHotels(), _tourService.GetAllTours(), threshold);
                    foreach (var (type, name, avail) in alerts)
                        Console.WriteLine($"  [{type}] {name} -> Only {avail} left!");
                    break;
                case "5":
                    foreach (var kv in _reportGenerator.GetCancellationRateByType(bookings))
                        Console.WriteLine($"  {kv.Key}: {kv.Value}% cancelled");
                    break;
                case "6":
                    int topCust = ReadInt("Top N customers: ");
                    foreach (var (cid, spent) in _reportGenerator.GetTopSpendingCustomers(bookings, topCust))
                        Console.WriteLine($"  Customer #{cid}: {new Money(spent)}");
                    break;
                default:
                    Console.WriteLine("[!] Invalid sub-option.");
                    break;
            }
        }

        // ==================== 9. CONCURRENCY DEMO ====================
        private async Task HandleConcurrencyMenuAsync()
        {
            Console.WriteLine("\n--- Concurrency Scenarios Demo ---");
            Console.WriteLine("1. Parallel Package Pricing Check & Rollback");
            Console.WriteLine("2. Bulk Itinerary Confirmation Emails (Task.WhenAll)");
            Console.WriteLine("3. Nightly Inventory Reconciliation");
            Console.WriteLine("4. Concurrent Agent Dashboard Load");
            Console.Write("Choice: ");

            switch (Console.ReadLine())
            {
                case "1":
                    Console.WriteLine($"[START] {DateTime.Now:HH:mm:ss.fff}");
                    var cust = _customerService.GetCustomerById(1);
                    var f = _flightService.GetFlightById(1);
                    var h = _hotelService.GetHotelById(1);
                    var t = _tourService.GetTourById(1);
                    var (pkg, el1) = await _concurrencyService.ParallelPackageCheckAndReserveAsync(cust, f, h, t, 2);
                    Console.WriteLine($"[END]   {DateTime.Now:HH:mm:ss.fff} (Elapsed: {el1.TotalMilliseconds:F0} ms)");
                    Console.WriteLine($"Package validated concurrently! Bundle Total: {new Money(pkg.TotalAmount)}");
                    break;

                case "2":
                    Console.WriteLine($"[START] {DateTime.Now:HH:mm:ss.fff}");
                    var (sent, el2) = await _concurrencyService.SendBulkConfirmationEmailsAsync(_bookingService.GetAllBookings());
                    Console.WriteLine($"[END]   {DateTime.Now:HH:mm:ss.fff} (Elapsed: {el2.TotalMilliseconds:F0} ms)");
                    Console.WriteLine($"Sent {sent} confirmation emails concurrently.");
                    break;

                case "3":
                    Console.WriteLine($"[START] {DateTime.Now:HH:mm:ss.fff}");
                    var (released, el3) = await _concurrencyService.RunNightlyInventoryReconciliationAsync(
                        _bookingService.GetAllBookings(), _flightService.GetAllFlights(), _hotelService.GetAllHotels(), _tourService.GetAllTours());
                    Console.WriteLine($"[END]   {DateTime.Now:HH:mm:ss.fff} (Elapsed: {el3.TotalMilliseconds:F0} ms)");
                    Console.WriteLine($"Reconciled and released {released} expired PendingPayment holds.");
                    break;

                case "4":
                    Console.WriteLine($"[START] {DateTime.Now:HH:mm:ss.fff}");
                    var (todayCount, lowStock, pending, el4) = await _concurrencyService.LoadAgentDashboardAsync(
                        _bookingService, _flightService, _hotelService, _tourService, _paymentService);
                    Console.WriteLine($"[END]   {DateTime.Now:HH:mm:ss.fff} (Elapsed: {el4.TotalMilliseconds:F0} ms)");
                    Console.WriteLine($"Dashboard -> Today's Bookings: {todayCount} | Low Stock Items: {lowStock} | Pending Payments: {pending}");
                    break;
                default:
                    Console.WriteLine("[!] Invalid sub-option.");
                    break;
            }
        }

        // ==================== INPUT HELPERS ====================
        private static int ReadInt(string prompt)
        {
            Console.Write(prompt);
            return int.Parse(Console.ReadLine() ?? throw new FormatException());
        }

        private static decimal ReadDecimal(string prompt)
        {
            Console.Write(prompt);
            return decimal.Parse(Console.ReadLine() ?? throw new FormatException());
        }

        private static DateTime ReadDate(string prompt)
        {
            Console.Write(prompt);
            return DateTime.Parse(Console.ReadLine() ?? throw new FormatException());
        }

        private static string ReadString(string prompt)
        {
            Console.Write(prompt);
            string? val = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(val))
                throw new ArgumentException("Input cannot be empty.");
            return val.Trim();
        }

        private static string? ReadOptionalString(string prompt)
        {
            Console.Write(prompt);
            string? val = Console.ReadLine();
            return string.IsNullOrWhiteSpace(val) ? null : val.Trim();
        }

        private static int ReadOptionalInt(string prompt, int defaultValue)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
                return defaultValue;
            return int.Parse(input);
        }

        private void DisplayAvailableInventory(string type)
        {
            Console.WriteLine($"\n--- Available {char.ToUpper(type[0]) + type[1..]} Inventory ---");
            switch (type.Trim().ToLowerInvariant())
            {
                case "flight":
                    foreach (var item in _flightService.GetAllFlights())
                        Console.WriteLine($"FlightID: {item.FlightID} | {item.Origin} -> {item.Destination} | Seats: {item.SeatsAvailable} | Price: {new Money(item.Price)}");
                    break;
                case "hotel":
                    foreach (var item in _hotelService.GetAllHotels())
                        Console.WriteLine($"HotelID: {item.HotelID} | {item.HotelName} ({item.City}) | Rooms: {item.RoomsAvailable} | Price/Night: {new Money(item.PricePerNight)}");
                    break;
                case "tour":
                    foreach (var item in _tourService.GetAllTours())
                        Console.WriteLine($"TourID: {item.TourID} | {item.TourName} ({item.City}) | Slots: {item.SlotsAvailable} | Price: {new Money(item.Price)}");
                    break;
                default:
                    Console.WriteLine("[!] Unknown type or no inventory available.");
                    break;
            }
        }

        private void PrintBookingPriceBreakdown(StandardBooking booking)
        {
            Console.WriteLine("\n--- Booking Price Breakdown ---");
            if (booking.BookingType.Equals("Flight", StringComparison.OrdinalIgnoreCase))
            {
                var flight = _flightService.GetFlightById(booking.ReferenceID);
                Console.WriteLine($"  Flight Unit Price: {new Money(flight.Price)}");
                Console.WriteLine("  Quantity: 1");
            }
            else if (booking.BookingType.Equals("Hotel", StringComparison.OrdinalIgnoreCase))
            {
                var hotel = _hotelService.GetHotelById(booking.ReferenceID);
                Console.WriteLine($"  Hotel Unit Price/Night: {new Money(hotel.PricePerNight)}");
                Console.WriteLine($"  Nights: {booking.Nights}");
                Console.WriteLine($"  Calculated Subtotal: {new Money(hotel.PricePerNight * booking.Nights)}");
            }
            else if (booking.BookingType.Equals("Tour", StringComparison.OrdinalIgnoreCase))
            {
                var tour = _tourService.GetTourById(booking.ReferenceID);
                Console.WriteLine($"  Tour Unit Price: {new Money(tour.Price)}");
                Console.WriteLine("  Quantity: 1");
            }
            Console.WriteLine($"  Final Total: {new Money(booking.TotalAmount)}");
        }
    }
}