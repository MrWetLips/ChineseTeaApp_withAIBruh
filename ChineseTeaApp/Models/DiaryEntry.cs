namespace ChineseTeaApp.Models;

public class DiaryEntry
{
    public int EntryId { get; set; }
    public int UserId { get; set; }
    public int? TeaId { get; set; }
    public string TeaName { get; set; } = string.Empty;
    public int Rating { get; set; }
    public int? Temperature { get; set; }
    public string? BrewTime { get; set; }
    public int? Infusions { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
}
