namespace LdbcSnb;

public class Place
{
    public long Id { get; set; }

    public string Name { get; set; } = "";

    public string Url { get; set; } = "";

    public string Type { get; set; } = "";

    public long? PartOfPlaceId { get; set; }
}
