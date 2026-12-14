using TravelMate.App.Dao;
using TravelMate.App.Entity;
using TravelMate.App.Exceptions;

namespace TravelMate.App.Services
{
    public class HotelServiceImpl : IHotelService
    {
        private readonly IHotelDao _dao;
        public HotelServiceImpl(IHotelDao dao) => _dao = dao;
        public Hotel GetHotelById(int id) => _dao.GetById(id);
        public List<Hotel> GetAllHotels() => _dao.GetAll();

        public void AddHotel(Hotel hotel)
        {
            Validate(hotel); _dao.Add(hotel);
        }

        public void UpdateHotel(Hotel hotel)
        {
            Validate(hotel); _dao.Update(hotel);
        }

        public void DeleteHotel(int id) => _dao.Delete(id);

        private static void Validate(Hotel hotel)
        {
            if (hotel == null) throw new ArgumentException("Hotel cannot be null.");
            if (hotel.RoomsAvailable < 0) throw new InventoryUnavailableException("Rooms available cannot be negative.");
            if (hotel.PricePerNight <= 0) throw new ArgumentException("Hotel price must be greater than zero.");
        }
    }
}
