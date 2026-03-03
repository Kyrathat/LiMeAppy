using System.ComponentModel.DataAnnotations;

namespace LiMeApp.Models;

public class Music : Media
{
    public Music (string title, string creator, string genre, DateTime yearReleased)
    : base (title, creator, genre, yearReleased)
    {
        
    }

    [Required(ErrorMessage = "Label is required.")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "Label must be between 1 and 100 characters.")]
    public string Label { get; set; } = string.Empty;

    [Range(1, 100, ErrorMessage = "Track count must be between 1 and 100.")]
    public int TrackCount { get; set; }

    [Required(ErrorMessage = "Format is required.")]
    [RegularExpression(@"^(CD|Vinyl|Digital|Cassette)$",
        ErrorMessage = "Format must be CD, Vinyl, Digital, Cassette, or Streaming.")]
    public string Format { get; set; } = string.Empty;

    public string? CoverImageUrl { get; set; }
}
