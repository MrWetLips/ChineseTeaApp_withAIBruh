namespace ChineseTeaApp.Models;

public class TeaCategory
{
    public int CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<Tea> Teas { get; set; } = new List<Tea>();
}