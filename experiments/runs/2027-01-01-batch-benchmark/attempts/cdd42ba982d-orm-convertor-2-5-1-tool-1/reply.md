FILE: Message.cs | CSharpEntity
```csharp
namespace LdbcSnb;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("Message", Schema = "{{schema}}")]
public class Message
{
    [Key]
    [Column(TypeName="bigint")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required long Id { get; set; }

    [Column(TypeName="datetime2")]
    [Precision(3)]
    public required DateTime CreationDate { get; set; }

    [Column(TypeName="varchar")]
    [MaxLength(40)]
    public string LocationIp { get; set; } = "";

    [Column(TypeName="varchar")]
    [MaxLength(40)]
    public string BrowserUsed { get; set; } = "";

    [Column(TypeName="nvarchar")]
    [MaxLength(2000)]
    public string? Content { get; set; }

    [Column(TypeName="varchar")]
    [MaxLength(256)]
    public string? ImageFile { get; set; }

    [Column(TypeName="int")]
    public required int Length { get; set; }

    [Column(TypeName="bigint")]
    public required long CreatorPersonId { get; set; }

    [Column(TypeName="bigint")]
    public required long LocationCountryId { get; set; }

    [Column(TypeName="bigint")]
    public long? ParentMessageId { get; set; }

    [Column(TypeName="bigint")]
    public required long RootPostId { get; set; }

    [Column(TypeName="bigint")]
    public required long ContainerForumId { get; set; }

    [Column(TypeName="varchar")]
    [MaxLength(40)]
    public string? RootPostLanguage { get; set; }

}
```

FILE: Person.cs | CSharpEntity
```csharp
namespace LdbcSnb;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("Person", Schema = "{{schema}}")]
public class Person
{
    [Key]
    [Column(TypeName="bigint")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required long Id { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(80)]
    public string FirstName { get; set; } = "";

    [Column(TypeName="nvarchar")]
    [MaxLength(80)]
    public string LastName { get; set; } = "";

    [Column(TypeName="varchar")]
    [MaxLength(10)]
    public string Gender { get; set; } = "";

    [Column(TypeName="date")]
    public required DateOnly Birthday { get; set; }

    [Column(TypeName="datetime2")]
    [Precision(3)]
    public required DateTime CreationDate { get; set; }

    [Column(TypeName="varchar")]
    [MaxLength(40)]
    public string LocationIp { get; set; } = "";

    [Column(TypeName="varchar")]
    [MaxLength(40)]
    public string BrowserUsed { get; set; } = "";

    [Column(TypeName="bigint")]
    public required long LocationCityId { get; set; }

}
```

FILE: Person_knows_Person.cs | CSharpEntity
```csharp
namespace LdbcSnb;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("Person_knows_Person", Schema = "{{schema}}")]
[PrimaryKey(nameof(Person1Id), nameof(Person2Id))]
public class Person_knows_Person
{
    [Column(TypeName="bigint")]
    public required long Person1Id { get; set; }

    [Column(TypeName="bigint")]
    public required long Person2Id { get; set; }

    [Column(TypeName="datetime2")]
    [Precision(3)]
    public required DateTime CreationDate { get; set; }

}
```

FILE: Person_likes_Message.cs | CSharpEntity
```csharp
namespace LdbcSnb;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("Person_likes_Message", Schema = "{{schema}}")]
[PrimaryKey(nameof(PersonId), nameof(MessageId))]
public class Person_likes_Message
{
    [Column(TypeName="bigint")]
    public required long PersonId { get; set; }

    [Column(TypeName="bigint")]
    public required long MessageId { get; set; }

    [Column(TypeName="datetime2")]
    [Precision(3)]
    public required DateTime CreationDate { get; set; }

}
```

FILE: LdbcIc7Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace LdbcSnb;

public static class LdbcIc7Query
{
public static IQueryable LdbcIc7(DbContext ctx, long personId)
{
    return ctx.Set<Message>()
        .Join(ctx.Set<Person_likes_Message>(), m => m.Id, l => l.MessageId, (m, l) => new { m, l })
        .Join(ctx.Set<Person>(), t => t.l.PersonId, f => f.Id, (t, f) => new { t.m, t.l, f })
        .LeftJoin(ctx.Set<Person_knows_Person>(), t => new { Person1Id = t.m.CreatorPersonId, Person2Id = t.f.Id }, k => new { Person1Id = k.Person1Id, Person2Id = k.Person2Id }, (t, k) => new { t.m, t.l, t.f, k })
        .Where(t => t.m.CreatorPersonId == personId && !(ctx.Set<Person_likes_Message>().Join(ctx.Set<Message>(), later => later.MessageId, lm => lm.Id, (later, lm) => new { later, lm }).Where(row => row.later.PersonId == t.l.PersonId && row.lm.CreatorPersonId == personId && (row.later.CreationDate > t.l.CreationDate || (row.later.CreationDate == t.l.CreationDate && row.later.MessageId < t.l.MessageId))).Any()))
        .OrderByDescending(t => t.l.CreationDate)
        .ThenBy(t => t.f.Id)
        .Select(t => new { PersonId = t.f.Id, PersonFirstName = t.f.FirstName, PersonLastName = t.f.LastName, LikeCreationDate = t.l.CreationDate, MessageId = t.m.Id, MessageContent = (t.m.Content ?? t.m.ImageFile), MinutesLatency = EF.Functions.DateDiffMinute(t.m.CreationDate, t.l.CreationDate) - (t.m.CreationDate.AddMinutes(EF.Functions.DateDiffMinute(t.m.CreationDate, t.l.CreationDate)) > t.l.CreationDate ? 1 : 0), IsNew = (t.k.Person1Id == null ? 1 : 0) })
        .Take(20);
}
}
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Reached"
  ],
  "assumptions": [
    "Supplied (Message): Table name 'Message' supplied by the database catalog.",
    "Supplied (Message): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Message.Id): Database type BigInt supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.CreationDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.CreationDate): Precision and scale (3, ) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.CreationDate): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.LocationIp): Database type VarChar supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.LocationIp): Length 40 supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.LocationIp): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.BrowserUsed): Database type VarChar supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.BrowserUsed): Length 40 supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.BrowserUsed): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.Content): Database type VarChar supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.Content): Length 2000 supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.Content): Nullability (NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.ImageFile): Database type VarChar supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.ImageFile): Length 256 supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.ImageFile): Nullability (NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.Length): Database type Integer supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.Length): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.CreatorPersonId): Database type BigInt supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.CreatorPersonId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.LocationCountryId): Database type BigInt supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.LocationCountryId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.ParentMessageId): Database type BigInt supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.ParentMessageId): Nullability (NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.RootPostId): Database type BigInt supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.RootPostId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.ContainerForumId): Database type BigInt supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.ContainerForumId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.RootPostLanguage): Database type VarChar supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.RootPostLanguage): Length 40 supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.RootPostLanguage): Nullability (NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message): Primary key (Id) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Person): Table name 'Person' supplied by the database catalog.",
    "Supplied (Person): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Person.Id): Database type BigInt supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.FirstName): Database type VarChar supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.FirstName): Length 80 supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.FirstName): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.LastName): Database type VarChar supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.LastName): Length 80 supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.LastName): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.Gender): Database type VarChar supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.Gender): Length 10 supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.Gender): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.Birthday): Database type Date supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.Birthday): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.CreationDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.CreationDate): Precision and scale (3, ) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.CreationDate): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.LocationIp): Database type VarChar supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.LocationIp): Length 40 supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.LocationIp): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.BrowserUsed): Database type VarChar supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.BrowserUsed): Length 40 supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.BrowserUsed): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.LocationCityId): Database type BigInt supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.LocationCityId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person): Primary key (Id) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person_knows_Person): Table name 'Person_knows_Person' supplied by the database catalog.",
    "Supplied (Person_knows_Person): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Person_knows_Person.Person1Id): Database type BigInt supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Person_knows_Person.Person1Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Person_knows_Person.Person2Id): Database type BigInt supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Person_knows_Person.Person2Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Person_knows_Person.CreationDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Person_knows_Person.CreationDate): Precision and scale (3, ) supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Person_knows_Person.CreationDate): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Person_knows_Person): Primary key (Person1Id, Person2Id) supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Person_likes_Message): Table name 'Person_likes_Message' supplied by the database catalog.",
    "Supplied (Person_likes_Message): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Person_likes_Message.PersonId): Database type BigInt supplied by the database catalog from '{{schema}}.Person_likes_Message'.",
    "Supplied (Person_likes_Message.PersonId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person_likes_Message'.",
    "Supplied (Person_likes_Message.MessageId): Database type BigInt supplied by the database catalog from '{{schema}}.Person_likes_Message'.",
    "Supplied (Person_likes_Message.MessageId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person_likes_Message'.",
    "Supplied (Person_likes_Message.CreationDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Person_likes_Message'.",
    "Supplied (Person_likes_Message.CreationDate): Precision and scale (3, ) supplied by the database catalog from '{{schema}}.Person_likes_Message'.",
    "Supplied (Person_likes_Message.CreationDate): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person_likes_Message'.",
    "Supplied (Person_likes_Message): Primary key (PersonId, MessageId) supplied by the database catalog from '{{schema}}.Person_likes_Message'.",
    "Incompleteness (Message): The catalog states the foreign key FK_Message_CreatorPerson towards 'Person', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Message): The catalog states the foreign key FK_Message_ParentMessage towards 'Message', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Message): The catalog states the foreign key FK_Message_RootPost towards 'Message', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Person_knows_Person): The catalog states the foreign key FK_Person_knows_Person_Person1 towards 'Person', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Person_knows_Person): The catalog states the foreign key FK_Person_knows_Person_Person2 towards 'Person', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Person_likes_Message): The catalog states the foreign key FK_Person_likes_Message_Message towards 'Message', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Person_likes_Message): The catalog states the foreign key FK_Person_likes_Message_Person towards 'Person', but the entity has no navigation property of that type; the relation is not generated.",
    "Supplied (Person_knows_Person): The whole primary key of '{{schema}}.Person_knows_Person' consists of two foreign keys, so the entity is marked as a junction table (decisions 005 and 015).",
    "Supplied (Person_likes_Message): The whole primary key of '{{schema}}.Person_likes_Message' consists of two foreign keys, so the entity is marked as a junction table (decisions 005 and 015)."
  ]
}
```
