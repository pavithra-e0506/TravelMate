using TravelMate.App.Entity;

namespace TravelMate.App.Dao
{
    public interface ITourDao
    {
        Tour GetById(int tourId);
        List<Tour> GetAll();
        void Add(Tour tour);
        void Update(Tour tour);
        void Delete(int tourId);
    }
}
