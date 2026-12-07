namespace OefLes1;

public class Book
{
    public string Title { get; private set; }
    public int AvailableCopies { get; private set; }

    public Book(string title, int availableCopies)
    {
        Title = title;
        AvailableCopies = availableCopies;
    }

    public void Borrow(int amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(amount),
                "Het aantal moet groter zijn dan nul."
            );
        }

        if (amount > AvailableCopies)
        {
            throw new InvalidOperationException(
                "Er zijn onvoldoende exemplaren beschikbaar."
            );
        }

        AvailableCopies -= amount;
    }

    public void Return(int amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(amount),
                "Het aantal moet groter zijn dan nul."
            );
        }

        AvailableCopies += amount;
    }
}