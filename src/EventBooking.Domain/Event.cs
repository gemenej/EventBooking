namespace EventBooking.Domain;

public class Event
{
    public string Title { get; }
    public int Capacity { get; }
    public int BookedSeats { get; private set; }

    public Event(string title, int capacity)
    {
        if (capacity <= 0)
            throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity must be greater than zero.");
        Title = title;
        Capacity = capacity;
    }

    public int AvailableSeats => Capacity - BookedSeats;

    public void Book(int seats)
    {
        if (seats <= 0)
            throw new ArgumentOutOfRangeException(nameof(seats));

        if (seats > AvailableSeats)
            throw new InvalidOperationException($"Available seats are only: {AvailableSeats}.");
            
        BookedSeats += seats;
    }

    public void Cancel(int seats)
    {
        if (seats <= 0)
            throw new ArgumentOutOfRangeException(nameof(seats));

        if (seats > BookedSeats)
            throw new InvalidOperationException($"Cannot cancel more seats than booked. Booked seats: {BookedSeats}.");

        BookedSeats -= seats;
    }

}