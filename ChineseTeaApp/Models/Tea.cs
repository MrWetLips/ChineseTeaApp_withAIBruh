namespace ChineseTeaApp.Models;

public class Tea
{
    public int TeaId { get; set; }
    public int CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Origin { get; set; }
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public DateTime CreatedAt { get; set; }

    public TeaCategory Category { get; set; } = null!;
    public BrewingParameters? BrewingParameters { get; set; }
    public ICollection<TeaFlavorTag> TeaFlavorTags { get; set; } = new List<TeaFlavorTag>();
}
