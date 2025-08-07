using BookStore.Entities;

namespace BookStore.Data;

public static class InMemoryDatabase
{
    private static List<Book> Books { get; set; }

    static InMemoryDatabase()
    {
        Books = new List<Book>();
    }

    public static Book? GetBookById(Guid id)
    {
        return Books.FirstOrDefault(x => x.Id == id);
    }

    public static List<Book> GetBooks()
    {
        return Books;
    }

    public static bool AddBook(Book book)
    {
        Books.Add(book);
        return true;
    }

    // O Update é desnecessário, pois o Serviço já altera o objeto por referência.

    public static bool DeleteBook(Book book)
    {
        Books.Remove(book);
        return true;
    }
}
