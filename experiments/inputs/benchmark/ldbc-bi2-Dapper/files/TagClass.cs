namespace LdbcSnb;

public class TagClass
{
    public long Id { get; set; }

    public string Name { get; set; } = "";

    public string Url { get; set; } = "";

    public long? SubclassOfTagClassId { get; set; }
}
