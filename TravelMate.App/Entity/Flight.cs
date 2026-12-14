using System;
using TravelMate.App.Exceptions;

namespace TravelMate.App.Entity
{
    public class Flight : IBookable
    {
        private int _flightId;
        private string _flightNumber = string.Empty;
        private string _origin = string.Empty;
        private string _destination = string.Empty;
        private DateTime _departureTime;
        private int _seatsAvailable;
        private decimal _price;

        public Flight() { }

        public Flight(int flightId, string flightNumber, string origin, string destination, DateTime departureTime, int seatsAvailable, decimal price)
        {
            FlightID = flightId;
            FlightNumber = flightNumber;
            Origin = origin;
            Destination = destination;
            DepartureTime = departureTime;
            SeatsAvailable = seatsAvailable;
            Price = price;
        }

        public int FlightID { get => _flightId; set => _flightId = value; }
        public string FlightNumber { get => _flightNumber; set => _flightNumber = value; }
        public string Origin { get => _origin; set => _origin = value; }
        public string Destination { get => _destination; set => _destination = value; }
        public DateTime DepartureTime { get => _departureTime; set => _departureTime = value; }

        public int SeatsAvailable
        {
            get => _seatsAvailable;
            set
            {
                if (value < 0)
                    throw new InventoryUnavailableException("Flight seats available cannot drop below zero.");
                _seatsAvailable = value;
            }
        }

        public decimal Price
        {
            get => _price;
            set
            {
                if (value < 0) throw new ArgumentException("Price cannot be negative.");
                _price = value;
            }
        }

        public string ItemName => $"Flight {FlightNumber} ({Origin} -> {Destination})";

        public bool CheckAvailability(int quantity) => quantity > 0 && _seatsAvailable >= quantity;

        public void Reserve(int seats)
        {
            if (seats <= 0)
                throw new ArgumentException("Seats to reserve must be greater than zero.");
            if (!CheckAvailability(seats))
                throw new InventoryUnavailableException($"Only {_seatsAvailable} seats available on flight {FlightNumber}; requested {seats}.");

            _seatsAvailable -= seats;
        }

        public void Release(int seats)
        {
            if (seats <= 0)
                throw new ArgumentException("Seats to release must be greater than zero.");
            _seatsAvailable += seats;
        }

        public override string ToString() =>
            $"[{FlightID}] {FlightNumber}: {Origin} -> {Destination} | Departs: {DepartureTime:yyyy-MM-dd HH:mm} | Seats: {SeatsAvailable} | Price: {new Money(Price)}";
    }
}