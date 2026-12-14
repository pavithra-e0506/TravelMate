using TravelMate.App.Dao;
using TravelMate.App.Entity;
using TravelMate.App.Exceptions;

namespace TravelMate.App.Services
{
    public class TourServiceImpl : ITourService
    {
        private readonly ITourDao _dao;
        public TourServiceImpl(ITourDao dao) => _dao = dao;
        public Tour GetTourById(int id) => _dao.GetById(id);
        public List<Tour> GetAllTours() => _dao.GetAll();

        public void AddTour(Tour tour)
        {
            Validate(tour); _dao.Add(tour);
        }

        public void UpdateTour(Tour tour)
        {
            Validate(tour); _dao.Update(tour);
        }

        public void DeleteTour(int id) => _dao.Delete(id);

        private static void Validate(Tour tour)
        {
            if (tour == null) throw new ArgumentException("Tour cannot be null.");
            if (tour.SlotsAvailable < 0) throw new InventoryUnavailableException("Slots available cannot be negative.");
            if (tour.Price <= 0) throw new ArgumentException("Tour price must be greater than zero.");
        }
    }
}
