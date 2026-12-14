using TravelMate.App.Entity;

namespace TravelMate.App.Dao
{
    public interface IFlightDao
    {
        Flight GetById(int flightId);
        List<Flight> GetAll();
        void Add(Flight flight);
        void Update(Flight flight);
        void Delete(int flightId);
    }
}
