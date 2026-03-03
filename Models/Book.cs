using System.ComponentModel.DataAnnotations;

namespace LiMeApp.Models;

public class Book : Media
{
    [Required(ErrorMessage = "ISBN is required.")]
    [RegularExpression(@"^(?:\d{10}|\d{13})$", ErrorMessage = "ISBN must be 10 or 13 digits.")]
    public string Isbn { get; set; } = string.Empty;

    [Range(1, 10000, ErrorMessage = "Page count must be between 1 and 10,000.")]
    public int PageCount { get; set; }

    [Required(ErrorMessage = "Publisher is required.")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "Publisher must be between 1 and 100 characters.")]
    public string Publisher { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Summary cannot exceed 1,000 characters.")]
    public string Summary { get; set; } = string.Empty;

    [Url(ErrorMessage = "Cover image must be a valid URL.")]
    [StringLength(500, ErrorMessage = "Cover image URL cannot exceed 500 characters.")]
    public string CoverImageUrl { get; set; } = string.Empty;

    [Required(ErrorMessage = "Format is required.")]
    [RegularExpression(@"^(Hardcover|Softcover|eBook|Audiobook)$",
        ErrorMessage = "Format must be Hardcover, Softcover, eBook, or Audiobook.")]
    public string Format { get; set; } = string.Empty;

    public Book(string title, string creator, string genre, DateTime yearReleased)
        : base(title, creator, genre, yearReleased)
    {
    }
}