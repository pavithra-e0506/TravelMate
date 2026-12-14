namespace TravelMate.App.Entity
{
    // Note: Case study names this Bookable; in C#, IBookable or Bookable works—using IBookable with a type alias or direct interface
    public interface IBookable
    {
        string ItemName { get; }
        bool CheckAvailability(int quantity);
        void Reserve(int quantity);
        void Release(int quantity);
    }
}