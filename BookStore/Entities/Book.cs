using System.ComponentModel.DataAnnotations;

namespace BookStore.Entities;

public class Book
{
    public enum BookGenre
    {
        Fiction,
        Romance,
        Mystery,
        Biography
    }

    public Guid Id { get; }
    public string Title { get; set; }
    public string Author { get; set; }
    public BookGenre Genre { get; set; }
    public double Price { get; set; }
    public uint Amount { get; set; }

    public Book(string title, string author, BookGenre genre, double price, uint amount)
    {
        Id = Guid.NewGuid();
        Title = title;
        Author = author;
        Genre = genre;
        Price = price;
        Amount = amount;
    }
}