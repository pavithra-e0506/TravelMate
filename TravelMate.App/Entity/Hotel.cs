using System;
using TravelMate.App.Exceptions;

namespace TravelMate.App.Entity
{
    public class Hotel : IBookable
    {
        private int _hotelId;
        private string _hotelName = string.Empty;
        private string _city = string.Empty;
        private int _roomsAvailable;
        private decimal _pricePerNight;

        public Hotel() { }

        public Hotel(int hotelId, string hotelName, string city, int roomsAvailable, decimal pricePerNight)
        {
            HotelID = hotelId;
            HotelName = hotelName;
            City = city;
            RoomsAvailable = roomsAvailable;
            PricePerNight = pricePerNight;
        }

        public int HotelID { get => _hotelId; set => _hotelId = value; }
        public string HotelName { get => _hotelName; set => _hotelName = value; }
        public string City { get => _city; set => _city = value; }

        public int RoomsAvailable
        {
            get => _roomsAvailable;
            set
            {
                if (value < 0)
                    throw new InventoryUnavailableException("Hotel rooms available cannot drop below zero.");
                _roomsAvailable = value;
            }
        }

        public decimal PricePerNight
        {
            get => _pricePerNight;
            set
            {
                if (value < 0) throw new ArgumentException("Price per night cannot be negative.");
                _pricePerNight = value;
            }
        }

        public string ItemName => $"Hotel {HotelName} ({City})";

        public bool CheckAvailability(int quantity) => quantity > 0 && _roomsAvailable >= quantity;

        public void Reserve(int rooms)
        {
            if (rooms <= 0)
                throw new ArgumentException("Rooms to reserve must be greater than zero.");
            if (!CheckAvailability(rooms))
                throw new InventoryUnavailableException($"Only {_roomsAvailable} rooms available at {HotelName}; requested {rooms}.");

            _roomsAvailable -= rooms;
        }

        public void Release(int rooms)
        {
            if (rooms <= 0)
                throw new ArgumentException("Rooms to release must be greater than zero.");
            _roomsAvailable += rooms;
        }

        public override string ToString() =>
            $"[{HotelID}] {HotelName} ({City}) | Rooms: {RoomsAvailable} | Per Night: {new Money(PricePerNight)}";
    }
}