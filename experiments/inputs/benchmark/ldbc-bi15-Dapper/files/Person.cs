namespace LdbcSnb;

public class Person
{
    public long Id { get; set; }

    public string FirstName { get; set; } = "";

    public string LastName { get; set; } = "";

    public string Gender { get; set; } = "";

    public DateOnly Birthday { get; set; }

    public DateTime CreationDate { get; set; }

    public string LocationIp { get; set; } = "";

    public string BrowserUsed { get; set; } = "";

    public long LocationCityId { get; set; }
}
