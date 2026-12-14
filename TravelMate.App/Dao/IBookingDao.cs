using TravelMate.App.Entity;

namespace TravelMate.App.Dao
{
    public interface IBookingDao
    {
        Booking GetById(int bookingId);
        List<Booking> GetAll();
        void Add(Booking booking);
        void Update(Booking booking);
        void Delete(int bookingId);
        void Cancel(int bookingId);
        decimal GetTotalPaid(int bookingId);
        Task<PackageBooking> AddPackageAsync(PackageBooking package);
    }
}
