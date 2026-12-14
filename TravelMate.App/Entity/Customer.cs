using System.Collections.Generic;

namespace TravelMate.App.Entity
{
    public class Customer
    {
        private int _customerId;
        private string _firstName = string.Empty;
        private string _lastName = string.Empty;
        private string _email = string.Empty;
        private string? _passportNumber;
        private List<Booking> _itinerary = new();

        public Customer() { }

        public Customer(int customerId, string firstName, string lastName, string email, string? passportNumber)
        {
            CustomerID = customerId;
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            PassportNumber = passportNumber;
        }

        public int CustomerID { get => _customerId; set => _customerId = value; }
        public string FirstName { get => _firstName; set => _firstName = value; }
        public string LastName { get => _lastName; set => _lastName = value; }
        public string Email { get => _email; set => _email = value; }
        public string? PassportNumber { get => _passportNumber; set => _passportNumber = value; }
        public List<Booking> Itinerary { get => _itinerary; set => _itinerary = value ?? new List<Booking>(); }

        public void AddBooking(Booking booking)
        {
            if (booking != null)
            {
                _itinerary.Add(booking);
            }
        }

        public List<Booking> GetFullItinerary() => new List<Booking>(_itinerary);

        public override string ToString() =>
            $"[{CustomerID}] {FirstName} {LastName} | Email: {Email} | Passport: {PassportNumber ?? "N/A"}";
    }
}