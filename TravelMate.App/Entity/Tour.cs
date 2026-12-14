using System;
using TravelMate.App.Exceptions;

namespace TravelMate.App.Entity
{
    public class Tour : IBookable
    {
        private int _tourId;
        private string _tourName = string.Empty;
        private string _city = string.Empty;
        private int _slotsAvailable;
        private decimal _price;

        public Tour() { }

        public Tour(int tourId, string tourName, string city, int slotsAvailable, decimal price)
        {
            TourID = tourId;
            TourName = tourName;
            City = city;
            SlotsAvailable = slotsAvailable;
            Price = price;
        }

        public int TourID { get => _tourId; set => _tourId = value; }
        public string TourName { get => _tourName; set => _tourName = value; }
        public string City { get => _city; set => _city = value; }

        public int SlotsAvailable
        {
            get => _slotsAvailable;
            set
            {
                if (value < 0)
                    throw new InventoryUnavailableException("Tour slots available cannot drop below zero.");
                _slotsAvailable = value;
            }
        }

        public decimal Price
        {
            get => _price;
            set
            {
                if (value < 0) throw new ArgumentException("Tour price cannot be negative.");
                _price = value;
            }
        }

        public string ItemName => $"Tour {TourName} ({City})";

        public bool CheckAvailability(int quantity) => quantity > 0 && _slotsAvailable >= quantity;

        public void Reserve(int slots)
        {
            if (slots <= 0)
                throw new ArgumentException("Slots to reserve must be greater than zero.");
            if (!CheckAvailability(slots))
                throw new InventoryUnavailableException($"Only {_slotsAvailable} slots available for {TourName}; requested {slots}.");

            _slotsAvailable -= slots;
        }

        public void Release(int slots)
        {
            if (slots <= 0)
                throw new ArgumentException("Slots to release must be greater than zero.");
            _slotsAvailable += slots;
        }

        public override string ToString() =>
            $"[{TourID}] {TourName} ({City}) | Slots: {SlotsAvailable} | Price: {new Money(Price)}";
    }
}