using EventBooking.Domain;

var concert = new Event("Concert in philharmonic", capacity: 3);
Console.WriteLine($"{concert.Title}: only {concert.AvailableSeats} seats available of {concert.Capacity}");

concert.Book(2);
Console.WriteLine($"After booking available seats: {concert.AvailableSeats}");

try
{
    concert.Book(5);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}

try
{
    concert.Cancel(3);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}