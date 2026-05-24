namespace ChineseTeaApp.Models;

public class BrewingParameters
{
    public int TeaId { get; set; }
    public string Temperature { get; set; } = string.Empty;
    public string BrewTime { get; set; } = string.Empty;
    public int? Infusions { get; set; }

    public Tea Tea { get; set; } = null!;
}