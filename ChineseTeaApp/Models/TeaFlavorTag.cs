namespace ChineseTeaApp.Models;

public class TeaFlavorTag
{
    public int TeaId { get; set; }
    public int TagId { get; set; }

    public Tea Tea { get; set; } = null!;
    public FlavorTag FlavorTag { get; set; } = null!;
}