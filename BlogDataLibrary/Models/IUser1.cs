namespace BlogDataLibrary.Models
{
    public interface IUser1
    {
        string FirstName { get; set; }
        int Id { get; init; }
        string LastName { get; set; }
        string Password { get; set; }
        string Username { get; set; }

        void Deconstruct(out int Id);
        bool Equals(object? obj);
        bool Equals(User? other);
        int GetHashCode();
        string ToString();
    }
}