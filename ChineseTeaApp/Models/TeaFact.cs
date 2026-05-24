namespace ChineseTeaApp.Models;

public class TeaFact
{
    public int FactId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}