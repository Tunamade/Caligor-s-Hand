namespace IblisinEliClone.Models;

public class MapNode
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Type { get; set; } = "Enemy"; // Enemy, Heal, Shop
    public string Emoji { get; set; } = "";
    public string Status { get; set; } = "locked"; // locked, available, completed, skipped
    public int DifficultyLevel { get; set; }
}

public class MapStage
{
    public int StageIndex { get; set; }
    public List<MapNode> Nodes { get; set; } = new();
}