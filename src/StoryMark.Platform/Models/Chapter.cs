using System.ComponentModel.DataAnnotations;

namespace StoryMark.Platform.Models;

public class Chapter
{
    public int Id { get; set; }
    public int ChapterNo { get; set; }
    public Story? Story { get; set; }
    public int StoryId { get; set; }
    public required string StoryMarkText { get; set; }
    public bool IsDraft { get; set; }
}