namespace LdbcSnb;

public class Message
{
    public long Id { get; set; }

    public DateTime CreationDate { get; set; }

    public string LocationIp { get; set; } = "";

    public string BrowserUsed { get; set; } = "";

    public string? Content { get; set; }

    public string? ImageFile { get; set; }

    public int Length { get; set; }

    public long CreatorPersonId { get; set; }

    public long LocationCountryId { get; set; }

    public long? ParentMessageId { get; set; }

    public long RootPostId { get; set; }

    public long ContainerForumId { get; set; }

    public string? RootPostLanguage { get; set; }
}
