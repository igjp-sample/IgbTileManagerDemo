namespace BlazorApp1;

public class TileDescriptor
{
    public string TileId { get; set; } = Guid.NewGuid().ToString("N");

    public required string ComponentId { get; set; }
}
