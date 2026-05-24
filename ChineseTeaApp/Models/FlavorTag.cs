namespace ChineseTeaApp.Models;

public class FlavorTag
{
    public int TagId { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<TeaFlavorTag> TeaFlavorTags { get; set; } = new List<TeaFlavorTag>();
}