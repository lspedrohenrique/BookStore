using BookStore.Communication.Requests;
using BookStore.Communication.Responses;
using BookStore.Data;
using BookStore.Entities;

namespace BookStore.Services;

public static class BookService
{
    public static List<ResponseGenresJson> GetGenres()
    {
        var genres = Enum.GetValues(typeof(Book.BookGenre))
                      .Cast<Book.BookGenre>()
                      .Select(genre => new ResponseGenresJson
                      {
                          Id = (int)genre,
                          Name = genre.ToString()
                      })
                      .ToList();

        return genres;
    }

    public static Book? GetBookById(Guid id)
    {
        var book = InMemoryDatabase.GetBookById(id);

        if (book is null)
        {
            return null;
        }

        return book;
    }

    public static List<Book> GetAllBooks()
    {
        return InMemoryDatabase.GetBooks();
    }

    public static Guid CreateBook(RequestBookJson bookDto)
    {
        var book = new Book(bookDto.Title, bookDto.Author, bookDto.Genre, bookDto.Price, bookDto.Amount);

        InMemoryDatabase.AddBook(book);

        return book.Id;
    }

    public static bool UpdateBook(Guid id, RequestBookJson newBookDto)
    {
        var books = InMemoryDatabase.GetBooks();
        var oldBook = books.FirstOrDefault(x => x.Id == id);

        if (oldBook is null)
        {
            return false;
        }

        oldBook.Title = newBookDto.Title;
        oldBook.Author = newBookDto.Author;
        oldBook.Genre = newBookDto.Genre;
        oldBook.Price = newBookDto.Price;
        oldBook.Amount = newBookDto.Amount;

        return true;
    }

    public static bool DeleteBook(Guid id)
    {
        var book = InMemoryDatabase.GetBookById(id);

        if (book is null)
        {
            return false;
        }

        InMemoryDatabase.DeleteBook(book);
        return true;
    }
}
