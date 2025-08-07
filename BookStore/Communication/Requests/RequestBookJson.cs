using System.ComponentModel.DataAnnotations;
using static BookStore.Entities.Book;

namespace BookStore.Communication.Requests;

public class RequestBookJson
{
    [Required(ErrorMessage = "The book title is required.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "The title must be between 3 and 100 characters.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "The book author is required.")]
    [StringLength(50, ErrorMessage = "The author's name cannot exceed 50 characters.")]
    public string Author { get; set; } = string.Empty;

    [Required(ErrorMessage = "The book genre is required.")]
    public BookGenre Genre { get; set; }

    [Required(ErrorMessage = "The price is required.")]
    [Range(0.01, 10000.00, ErrorMessage = "The price must be between 0.01 and 10000.00.")]
    public double Price { get; set; }

    [Range(0, 10000, ErrorMessage = "The stock quantity must be between 0 and 10000.")]
    public uint Amount { get; set; }
}
