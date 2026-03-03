using System.ComponentModel.DataAnnotations;

namespace LiMeApp.Models;

public class Movie :Media
{

    public Movie(string title, string creator, string genre, DateTime yearReleased)
    : base(title, creator, genre, yearReleased)
    {
    }
    [Range(1, 1200, ErrorMessage = "Runtime must be between 1 and 1,200 minutes.")]
    public int RuntimeMinutes { get; set; }

    [Required(ErrorMessage = "Director is required.")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "Director must be between 1 and 100 characters.")]
    public string Director { get; set; } = string.Empty;

    [Required(ErrorMessage = "Studio is required.")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "Studio must be between 1 and 100 characters.")]
    public string Studio { get; set; } = string.Empty;

    [Required(ErrorMessage = "Format is required.")]
    [RegularExpression(@"^(VHS|DVD|BluRay|Streaming)$",
        ErrorMessage = "Format must be VHS, DVD, BluRay, or Streaming.")]
    public string Format { get; set; } = string.Empty;
}
