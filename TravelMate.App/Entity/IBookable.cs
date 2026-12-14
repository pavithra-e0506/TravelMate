namespace TravelMate.App.Entity
{
    public interface IBookable
    {
        string ItemName { get; }
        bool CheckAvailability(int quantity);
        void Reserve(int quantity);
        void Release(int quantity);
    }
}