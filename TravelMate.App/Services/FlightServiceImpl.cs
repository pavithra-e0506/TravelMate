using TravelMate.App.Dao;
using TravelMate.App.Entity;
using TravelMate.App.Exceptions;

namespace TravelMate.App.Services
{
    public class FlightServiceImpl : IFlightService
    {
        private readonly IFlightDao _dao;
        public FlightServiceImpl(IFlightDao dao) => _dao = dao;
        public Flight GetFlightById(int id) => _dao.GetById(id);
        public List<Flight> GetAllFlights() => _dao.GetAll();

        public void AddFlight(Flight flight)
        {
            Validate(flight); _dao.Add(flight);
        }

        public void UpdateFlight(Flight flight)
        {
            Validate(flight); _dao.Update(flight);
        }

        public void DeleteFlight(int id) => _dao.Delete(id);

        private static void Validate(Flight flight)
        {
            if (flight == null) throw new ArgumentException("Flight cannot be null.");
            if (flight.SeatsAvailable < 0) throw new InventoryUnavailableException("Seats available cannot be negative.");
            if (flight.Price <= 0) throw new ArgumentException("Flight price must be greater than zero.");
        }
    }
}
