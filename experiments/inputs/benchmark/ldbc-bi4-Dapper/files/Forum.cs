namespace LdbcSnb;

public class Forum
{
    public long Id { get; set; }

    public string Title { get; set; } = "";

    public DateTime CreationDate { get; set; }

    public long? ModeratorPersonId { get; set; }
}
