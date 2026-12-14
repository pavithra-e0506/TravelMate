using TravelMate.App.Entity;

namespace TravelMate.App.Dao
{
    public interface IHotelDao
    {
        Hotel GetById(int hotelId);
        List<Hotel> GetAll();
        void Add(Hotel hotel);
        void Update(Hotel hotel);
        void Delete(int hotelId);
    }
}
