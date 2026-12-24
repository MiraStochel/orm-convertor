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

FILE: Message_hasTag_Tag.cs | CSharpEntity
```csharp
namespace LdbcSnb;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("Message_hasTag_Tag", Schema = "{{schema}}")]
[PrimaryKey(nameof(MessageId), nameof(TagId))]
public class Message_hasTag_Tag
{
    [Column(TypeName="bigint")]
    public required long MessageId { get; set; }

    [Column(TypeName="bigint")]
    public required long TagId { get; set; }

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

FILE: Person_hasInterest_Tag.cs | CSharpEntity
```csharp
namespace LdbcSnb;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("Person_hasInterest_Tag", Schema = "{{schema}}")]
[PrimaryKey(nameof(PersonId), nameof(TagId))]
public class Person_hasInterest_Tag
{
    [Column(TypeName="bigint")]
    public required long PersonId { get; set; }

    [Column(TypeName="bigint")]
    public required long TagId { get; set; }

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

FILE: Tag.cs | CSharpEntity
```csharp
namespace LdbcSnb;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("Tag", Schema = "{{schema}}")]
public class Tag
{
    [Key]
    [Column(TypeName="bigint")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required long Id { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(256)]
    public string Name { get; set; } = "";

    [Column(TypeName="nvarchar")]
    [MaxLength(256)]
    public string Url { get; set; } = "";

    [Column(TypeName="bigint")]
    public required long TypeTagClassId { get; set; }

}
```

FILE: LdbcBi8Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace LdbcSnb;

public static class LdbcBi8Query
{
public static IQueryable LdbcBi8(DbContext ctx, string tag, DateTime startDate, DateTime endDate)
{
    var PersonScore = ctx.Set<Person>()
        .SelectMany(p => ctx.Set<Tag>().Where(t => t.Name == tag), (p, t) => new { p, t })
        .LeftJoin(ctx.Set<Person_hasInterest_Tag>(), row => new { PersonId = row.p.Id, TagId = row.t.Id }, i => new { PersonId = i.PersonId, TagId = i.TagId }, (row, i) => new { row.p, row.t, i })
        .LeftJoin(ctx.Set<Message>().Where(m => m.CreationDate > startDate && m.CreationDate < endDate), row => row.p.Id, m => m.CreatorPersonId, (row, m) => new { row.p, row.t, row.i, m })
        .LeftJoin(ctx.Set<Message_hasTag_Tag>(), row => new { MessageId = row.m.Id, TagId = row.t.Id }, mt => new { MessageId = mt.MessageId, TagId = mt.TagId }, (row, mt) => new { row.p, row.t, row.i, row.m, mt })
        .Where(row => row.i.PersonId != null || row.mt.MessageId != null)
        .GroupBy(row => new { row.p.Id, row.i.PersonId })
        .Select(g => new { PersonId = g.Key.Id, Score = (g.Key.PersonId == null ? 0 : 100) + g.Select(row => row.mt.MessageId).Distinct().Count() });
    return PersonScore
        .LeftJoin(ctx.Set<Person_knows_Person>(), ps => ps.PersonId, k => k.Person1Id, (ps, k) => new { ps, k })
        .LeftJoin(PersonScore, t => t.k.Person2Id, fs => fs.PersonId, (t, fs) => new { t.ps, t.k, fs })
        .GroupBy(t => new { t.ps.PersonId, t.ps.Score })
        .OrderByDescending(g => g.Key.Score + g.Sum(t => t.fs.Score))
        .ThenBy(g => g.Key.PersonId)
        .Select(g => new { PersonId = g.Key.PersonId, Score = g.Key.Score, FriendsScore = g.Sum(t => t.fs.Score) })
        .Take(100);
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
    "Supplied (Message_hasTag_Tag): Table name 'Message_hasTag_Tag' supplied by the database catalog.",
    "Supplied (Message_hasTag_Tag): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Message_hasTag_Tag.MessageId): Database type BigInt supplied by the database catalog from '{{schema}}.Message_hasTag_Tag'.",
    "Supplied (Message_hasTag_Tag.MessageId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message_hasTag_Tag'.",
    "Supplied (Message_hasTag_Tag.TagId): Database type BigInt supplied by the database catalog from '{{schema}}.Message_hasTag_Tag'.",
    "Supplied (Message_hasTag_Tag.TagId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message_hasTag_Tag'.",
    "Supplied (Message_hasTag_Tag): Primary key (MessageId, TagId) supplied by the database catalog from '{{schema}}.Message_hasTag_Tag'.",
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
    "Supplied (Person_hasInterest_Tag): Table name 'Person_hasInterest_Tag' supplied by the database catalog.",
    "Supplied (Person_hasInterest_Tag): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Person_hasInterest_Tag.PersonId): Database type BigInt supplied by the database catalog from '{{schema}}.Person_hasInterest_Tag'.",
    "Supplied (Person_hasInterest_Tag.PersonId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person_hasInterest_Tag'.",
    "Supplied (Person_hasInterest_Tag.TagId): Database type BigInt supplied by the database catalog from '{{schema}}.Person_hasInterest_Tag'.",
    "Supplied (Person_hasInterest_Tag.TagId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person_hasInterest_Tag'.",
    "Supplied (Person_hasInterest_Tag): Primary key (PersonId, TagId) supplied by the database catalog from '{{schema}}.Person_hasInterest_Tag'.",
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
    "Supplied (Tag): Table name 'Tag' supplied by the database catalog.",
    "Supplied (Tag): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Tag.Id): Database type BigInt supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag.Name): Database type VarChar supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag.Name): Length 256 supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag.Name): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag.Url): Database type VarChar supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag.Url): Length 256 supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag.Url): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag.TypeTagClassId): Database type BigInt supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag.TypeTagClassId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag): Primary key (Id) supplied by the database catalog from '{{schema}}.Tag'.",
    "Incompleteness (Message): The catalog states the foreign key FK_Message_CreatorPerson towards 'Person', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Message): The catalog states the foreign key FK_Message_ParentMessage towards 'Message', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Message): The catalog states the foreign key FK_Message_RootPost towards 'Message', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Message_hasTag_Tag): The catalog states the foreign key FK_Message_hasTag_Tag_Message towards 'Message', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Message_hasTag_Tag): The catalog states the foreign key FK_Message_hasTag_Tag_Tag towards 'Tag', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Person_hasInterest_Tag): The catalog states the foreign key FK_Person_hasInterest_Tag_Person towards 'Person', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Person_hasInterest_Tag): The catalog states the foreign key FK_Person_hasInterest_Tag_Tag towards 'Tag', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Person_knows_Person): The catalog states the foreign key FK_Person_knows_Person_Person1 towards 'Person', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Person_knows_Person): The catalog states the foreign key FK_Person_knows_Person_Person2 towards 'Person', but the entity has no navigation property of that type; the relation is not generated.",
    "Supplied (Message_hasTag_Tag): The whole primary key of '{{schema}}.Message_hasTag_Tag' consists of two foreign keys, so the entity is marked as a junction table (decisions 005 and 015).",
    "Supplied (Person_hasInterest_Tag): The whole primary key of '{{schema}}.Person_hasInterest_Tag' consists of two foreign keys, so the entity is marked as a junction table (decisions 005 and 015).",
    "Supplied (Person_knows_Person): The whole primary key of '{{schema}}.Person_knows_Person' consists of two foreign keys, so the entity is marked as a junction table (decisions 005 and 015)."
  ]
}
```
