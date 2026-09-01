using System.ComponentModel.DataAnnotations;

namespace StoryMark.Platform.Models;

public enum Genres
{
    Fantasy,
    Horror,
    Romance,
    Mystery
}
public class Story
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public string? Description { get; set; }
    public Author? Author { get; set; }
    public int AuthorId { get; set; }
    public List<Genres> Genres = new List<Genres>();
    public List<Chapter> Chapters = new List<Chapter>();
    public bool IsPublished { get; set; }
}