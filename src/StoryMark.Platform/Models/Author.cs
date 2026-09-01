using System.ComponentModel.DataAnnotations;

namespace StoryMark.Platform.Models;

public class Author
{
    public int Id { get; set; }
    public required string PenName { get; set; }
    public string? Bio { get; set; }
    public List<Story> Stories = new List<Story>();
}