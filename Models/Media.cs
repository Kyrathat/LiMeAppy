using System.ComponentModel.DataAnnotations;

namespace LiMeApp.Models;

public class Media
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required.")]
    [StringLength(200, MinimumLength = 1, ErrorMessage = "Title must be between 1 and 200 characters.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Creator is required.")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "Creator must be between 1 and 100 characters.")]
    public string Creator { get; set; } = string.Empty;

    [Required(ErrorMessage = "Genre is required.")]
    [StringLength(50, MinimumLength = 1, ErrorMessage = "Genre must be between 1 and 50 characters.")]
    public string Genre { get; set; } = string.Empty;

    [Required(ErrorMessage = "Year released is required.")]
    [DataType(DataType.Date)]
    public DateTime YearReleased { get; set; }

    public Media(string title, string creator, string genre, DateTime yearReleased)
    {
        Title = title;
        Creator = creator;
        Genre = genre;
        YearReleased = yearReleased;
    }
}