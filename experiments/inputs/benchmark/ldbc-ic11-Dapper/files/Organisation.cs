namespace LdbcSnb;

public class Organisation
{
    public long Id { get; set; }

    public string Type { get; set; } = "";

    public string Name { get; set; } = "";

    public string Url { get; set; } = "";

    public long LocationPlaceId { get; set; }
}
