You are given the data-access code of an application written for Hibernate ORM 7.4.5.Final. Translate it into Entity Framework Core 10.0.10, so that the translated code maps the same tables and its queries return the same rows from the same database.

## Rules

1. Work only from this message and from what you already know. Do not search the web, do not open links, do not open any repository on GitHub or on any other code host, do not run code, do not read or write files on any computer - the one your interface runs on included - and do not use any other tool. Do not try to find out where this task comes from. If your interface searched or used a tool by itself, say so in the report.
2. Use nothing from outside this conversation: no memory of other conversations, no saved facts about the user, no custom instructions, no project, no attached or uploaded file. If your interface supplied any such context, ignore it and name it in the report.
3. Answer in this one reply. There will be no follow-up message and no answer to a question: where something is unclear, decide, and write the assumption into the report.
4. The database is Microsoft SQL Server 2022, and the SQL is its T-SQL. Its tables already exist and stay as they are; the translated code creates, alters and drops nothing. Every table of the input lives in the schema `{{schema}}` of that database: write `{{schema}}` as the schema of every table - in a table annotation, a mapping attribute or an SQL text -, whether or not the input writes it. It is replaced with the real schema before the code is compiled.
5. Translate every input file. Keep the names of the classes, of their properties, of the queries and of their parameters as the input has them, unless Entity Framework Core requires another spelling.
6. Your reply is one document in the form given at the end of this message, and nothing else: no greeting, no explanation, no summary, no question, no text before the first `FILE:` line and none after the report. Everything you want to say goes into the report.
7. Each file carries every using directive or import it needs; the caller supplies only the implicit usings its shape names below, and nothing else.

## What the answer contains

- **Entity classes**, role `CSharpEntity`: public classes in a file-scoped namespace (`namespace Shop;` - the namespace of the input where it has one), mapped with attributes alone: the data annotations of `System.ComponentModel.DataAnnotations` and `System.ComponentModel.DataAnnotations.Schema` (`[Table]`, `[Key]`, `[Column]`, `[MaxLength]`, `[Required]`, `[DatabaseGenerated]`, …) and, for a composite key, `[PrimaryKey]` of `Microsoft.EntityFrameworkCore`. Each entity file carries its own using directives for the attributes it uses. No `DbContext` class, no `OnModelCreating`, no fluent configuration: the caller builds the context itself and registers every public class of these files as an entity type, apart from a class marked `[Owned]`, `[ComplexType]` or `[NotMapped]` and a class that derives from a type of Entity Framework Core.
- **One query file per query**, role `CSharpQuery`: a complete C# source file - its using directives (`using Microsoft.EntityFrameworkCore;`, …), the namespace of the entity classes (`namespace Shop;`) and one public static class holding one public static method `public static IQueryable<TEntity> MethodName(DbContext ctx, …)`, or `IQueryable` where the query returns a projection, built from `ctx.Set<TEntity>()`. The method returns the query and does not run it. The caller compiles the file as it is, together with the entity files, in a project that references Entity Framework Core with its SQL Server provider and has the implicit usings `System`, `System.Collections.Generic` and `System.Linq`; every other using directive stands in the file. The class around the method is no entity type: only the public classes of the entity files are registered.
- Where you write a query as SQL through EF Core (`FromSqlRaw`, `SqlQueryRaw`) rather than in LINQ, add its SQL statement as one more file of role `SqlQuery`.
- **The build of the caller**: the files are compiled as C# 14 for .NET 10 with nullable reference types enabled, in one assembly that references the packages `Microsoft.EntityFrameworkCore.SqlServer` of the version named above and `Microsoft.Data.SqlClient` with their dependencies, and no other package. The name of every file ends in the extension of its role: `.cs` for `CSharpEntity` and `CSharpQuery`, `.sql` for `SqlQuery`.
- Nothing else: no context class, no configuration, no connection string.

## How the query is called

The JPQL of each `.jpql` file is one query of the application, run by `em.createQuery(text)` with its parameters set and listed with `getResultList()`; the target method is named after the file. Each query method takes the context (`DbContext ctx`) first and then one parameter for each named parameter of its JPQL, under that name (`FindPurchasesInState` takes `state`, a value of the enumeration of the domain, given by the name of its constant). Every query returns a projection: each element is an object - an anonymous type or a class - whose members carry the names of the aliases of the select list. The caller compiles the translation, runs every query and compares its rows, value by value, with the rows the JPQL returns through Hibernate over the same data.

## The environment of the caller

The caller supplies this environment, and the translation neither configures nor changes it:

- The code runs against Microsoft SQL Server 2022, database compatibility level 160, collation `SQL_Latin1_General_CP1_CI_AS`.
- The session has the defaults of the driver: language `us_english`, `DATEFIRST 7`, `DATEFORMAT mdy`; `ANSI_NULLS`, `QUOTED_IDENTIFIER`, `ANSI_WARNINGS`, `ANSI_PADDING` and `CONCAT_NULL_YIELDS_NULL` on, `ARITHABORT` off; isolation level `READ COMMITTED`.
- The default schema of the login is `dbo`, and the tables of the input are not in it.
- The process and the server run in the time zone UTC. The culture of a .NET process is the invariant culture, the locale of a Java process is `en_US`.
- Every query runs in a connection, context, session or entity manager of its own, and the caller begins no transaction. The command timeout is 120 seconds.
- The caller creates and validates no table: no schema generation, no migration, no schema validation.
- The context is configured with `UseSqlServer(connectionString)` and a command timeout, and nothing else: the compatibility level of the provider is its default, 150; relational null semantics are off; queries track their entities and are not split.
- The caller adds no lazy-loading proxies, no interceptor, no package of naming conventions, no value converter and no configuration of conventions. The model is what the attributes of the entity classes and the conventions of Entity Framework Core make over all registered classes together.

## The database

The tables of the input are these, in the schema `{{schema}}`; the translation maps them and creates none of them:

```sql
CREATE TABLE [{{schema}}].[Client] (
    [ClientId]  INT            NOT NULL,
    [Name]      NVARCHAR(100)  NOT NULL,
    CONSTRAINT [PK_Client] PRIMARY KEY ([ClientId])
);
GO

CREATE TABLE [{{schema}}].[ShopCarriers] (
    [CarrierId]  INT           NOT NULL,
    [Name]       NVARCHAR(50)  NOT NULL,
    CONSTRAINT [PK_ShopCarriers] PRIMARY KEY ([CarrierId])
);
GO

CREATE TABLE [{{schema}}].[ShopPurchases] (
    [CompanyId]   INT            NOT NULL,
    [PurchaseId]  INT            NOT NULL,
    [State]       VARCHAR(16)    NOT NULL,
    [Total]       DECIMAL(10,2)  NOT NULL,
    CONSTRAINT [PK_ShopPurchases] PRIMARY KEY ([CompanyId], [PurchaseId])
);
GO

CREATE TABLE [{{schema}}].[ShopShipments] (
    [ShipmentId]         INT  NOT NULL,
    [Carrier_CarrierId]  INT  NOT NULL,
    [PurchaseRef]        INT  NOT NULL,
    [CompanyRef]         INT  NOT NULL,
    CONSTRAINT [PK_ShopShipments] PRIMARY KEY ([ShipmentId]),
    CONSTRAINT [FK_ShopShipments_ShopCarriers] FOREIGN KEY ([Carrier_CarrierId]) REFERENCES [{{schema}}].[ShopCarriers] ([CarrierId]),
    CONSTRAINT [FK_ShopShipments_ShopPurchases] FOREIGN KEY ([CompanyRef], [PurchaseRef]) REFERENCES [{{schema}}].[ShopPurchases] ([CompanyId], [PurchaseId])
);
GO
```

## Documentation of the target

The excerpts below are taken from the documentation of Entity Framework Core 10.0.10. They were chosen automatically, by a search of that documentation for the words of the input, and they are part of this message. Some of them may be irrelevant to the task, and the documentation may also describe other versions of Entity Framework Core. Where an excerpt conflicts with this message, this message wins.

### Excerpt 1: entity-framework/core/querying/complex-query-operators.md - Complex Query Operators > SelectMany > Collection selector references outer in a where clause

```csharp
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace EFQuerying.ComplexQuery;

internal class Program
{
    private static async Task Main(string[] args)
    {
        using (var context = new BloggingContext())
        {
            var query = from photo in context.Set<PersonPhoto>()
                        join person in context.Set<Person>()
                            on photo.PersonPhotoId equals person.PhotoId
                        select new { person, photo };
        }

        using (var context = new BloggingContext())
        {
            var query = from photo in context.Set<PersonPhoto>()
                        join person in context.Set<Person>()
                            on new { Id = (int?)photo.PersonPhotoId, photo.Caption }
                            equals new { Id = person.PhotoId, Caption = "SN" }
                        select new { person, photo };
        }

        using (var context = new BloggingContext())
        {
            var query = from b in context.Set<Blog>()
                        join p in context.Set<Post>()
                            on b.BlogId equals p.BlogId into grouping
                        select new { b, grouping };
        }

        using (var context = new BloggingContext())
        {
            var query = from b in context.Set<Blog>()
                        join p in context.Set<Post>()
```

### Excerpt 2: entity-framework/core/modeling/entity-properties.md - Entity Properties > Column data types

When using a relational database, the database provider selects a data type based on the .NET type of the property. It also takes into account other metadata, such as the configured maximum length, whether the property is part of a primary key, etc.

For example, the SQL Server provider maps `DateTime` properties to `datetime2(7)` columns, and `string` properties to `nvarchar(max)` columns (or to `nvarchar(450)` for properties that are used as a key).

You can also configure your columns to specify an exact data type for a column. For example, the following code configures `Url` as a non-unicode string with maximum length of `200` and `Rating` as decimal with precision of `5` and scale of `2`:

### Excerpt 3: entity-framework/core/querying/complex-query-operators.md - Complex Query Operators > SelectMany > Collection selector references outer in a non-where case

```csharp
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace EFQuerying.ComplexQuery;

internal class Program
{
    private static async Task Main(string[] args)
    {
        using (var context = new BloggingContext())
        {
            var query = from photo in context.Set<PersonPhoto>()
                        join person in context.Set<Person>()
                            on photo.PersonPhotoId equals person.PhotoId
                        select new { person, photo };
        }

        using (var context = new BloggingContext())
        {
            var query = from photo in context.Set<PersonPhoto>()
                        join person in context.Set<Person>()
                            on new { Id = (int?)photo.PersonPhotoId, photo.Caption }
                            equals new { Id = person.PhotoId, Caption = "SN" }
                        select new { person, photo };
        }

        using (var context = new BloggingContext())
        {
            var query = from b in context.Set<Blog>()
                        join p in context.Set<Post>()
                            on b.BlogId equals p.BlogId into grouping
                        select new { b, grouping };
        }

        using (var context = new BloggingContext())
        {
            var query = from b in context.Set<Blog>()
                        join p in context.Set<Post>()
```

### Excerpt 4: entity-framework/core/modeling/entity-types.md - Entity Types > Table-valued function mapping

```csharp
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace EFModeling.EntityTypes;

internal class Program
{
    private static async Task Main(string[] args)
    {
        using var context = new MyContextWithFunctionMapping();
        await context.Database.EnsureDeletedAsync();
        await context.Database.EnsureCreatedAsync();

        await context.Database.ExecuteSqlRawAsync(
            @"CREATE FUNCTION dbo.BlogsWithMultiplePosts()
                        RETURNS TABLE
                        AS
                        RETURN
                        (
                            SELECT b.Url, COUNT(p.BlogId) AS PostCount
                            FROM Blogs AS b
                            JOIN Posts AS p ON b.BlogId = p.BlogId
                            GROUP BY b.BlogId, b.Url
                            HAVING COUNT(p.BlogId) > 1
                        )");

        var query = from b in context.Set<BlogWithMultiplePosts>()
                    where b.PostCount > 3
                    select new { b.Url, b.PostCount };
        var result = await query.ToListAsync();
    }
}
```

Produces the following SQL:

```sql
SELECT [b].[Url], [b].[PostCount]
FROM [dbo].[BlogsWithMultiplePosts]() AS [b]
WHERE [b].[PostCount] > 3
```

### Excerpt 5: entity-framework/core/querying/sql-queries.md - SQL Queries > Composing with LINQ > Including related data

The `Include` operator can be used to load related data, just like with any other LINQ query:

```csharp
var searchTerm = "Lorem ipsum";

var blogs = await context.Blogs
    .FromSql($"SELECT * FROM dbo.SearchBlogs({searchTerm})")
    .Include(b => b.Posts)
    .ToListAsync();
```

Composing with LINQ requires your SQL query to be composable, since EF Core will treat the supplied SQL as a subquery. Composable SQL queries generally begin with the `SELECT` keyword, and cannot contain SQL features that aren't valid in a subquery, such as:

- A trailing semicolon
- On SQL Server, a trailing query-level hint (for example, `OPTION (HASH JOIN)`)
- On SQL Server, an `ORDER BY` clause that isn't used with `OFFSET 0` OR `TOP 100 PERCENT` in the `SELECT` clause

SQL Server doesn't allow composing over stored procedure calls, so any attempt to apply additional query operators to such a call will result in invalid SQL. Use `System.Linq.Enumerable.AsEnumerable` or `Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.AsAsyncEnumerable` right after `Microsoft.EntityFrameworkCore.RelationalQueryableExtensions.FromSql` or `Microsoft.EntityFrameworkCore.RelationalQueryableExtensions.FromSqlRaw` to make sure that EF Core doesn't try to compose over a stored procedure.

### Excerpt 6: entity-framework/core/querying/complex-query-operators.md - Complex Query Operators > Join

```csharp
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace EFQuerying.ComplexQuery;

internal class Program
{
    private static async Task Main(string[] args)
    {
        using (var context = new BloggingContext())
        {
            var query = from photo in context.Set<PersonPhoto>()
                        join person in context.Set<Person>()
                            on photo.PersonPhotoId equals person.PhotoId
                        select new { person, photo };
        }

        using (var context = new BloggingContext())
        {
            var query = from photo in context.Set<PersonPhoto>()
                        join person in context.Set<Person>()
                            on new { Id = (int?)photo.PersonPhotoId, photo.Caption }
                            equals new { Id = person.PhotoId, Caption = "SN" }
                        select new { person, photo };
        }

        using (var context = new BloggingContext())
        {
            var query = from b in context.Set<Blog>()
                        join p in context.Set<Post>()
                            on b.BlogId equals p.BlogId into grouping
                        select new { b, grouping };
        }

        using (var context = new BloggingContext())
        {
            var query = from b in context.Set<Blog>()
                        join p in context.Set<Post>()
```

### Excerpt 7: entity-framework/core/querying/complex-query-operators.md - Complex Query Operators > Left join

```csharp
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace EFQuerying.ComplexQuery;

internal class Program
{
    private static async Task Main(string[] args)
    {
        using (var context = new BloggingContext())
        {
            var query = from photo in context.Set<PersonPhoto>()
                        join person in context.Set<Person>()
                            on photo.PersonPhotoId equals person.PhotoId
                        select new { person, photo };
        }

        using (var context = new BloggingContext())
        {
            var query = from photo in context.Set<PersonPhoto>()
                        join person in context.Set<Person>()
                            on new { Id = (int?)photo.PersonPhotoId, photo.Caption }
                            equals new { Id = person.PhotoId, Caption = "SN" }
                        select new { person, photo };
        }

        using (var context = new BloggingContext())
        {
            var query = from b in context.Set<Blog>()
                        join p in context.Set<Post>()
                            on b.BlogId equals p.BlogId into grouping
                        select new { b, grouping };
        }

        using (var context = new BloggingContext())
        {
            var query = from b in context.Set<Blog>()
                        join p in context.Set<Post>()
```

### Excerpt 8: entity-framework/core/querying/complex-query-operators.md - Complex Query Operators > GroupJoin

```csharp
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace EFQuerying.ComplexQuery;

internal class Program
{
    private static async Task Main(string[] args)
    {
        using (var context = new BloggingContext())
        {
            var query = from photo in context.Set<PersonPhoto>()
                        join person in context.Set<Person>()
                            on photo.PersonPhotoId equals person.PhotoId
                        select new { person, photo };
        }

        using (var context = new BloggingContext())
        {
            var query = from photo in context.Set<PersonPhoto>()
                        join person in context.Set<Person>()
                            on new { Id = (int?)photo.PersonPhotoId, photo.Caption }
                            equals new { Id = person.PhotoId, Caption = "SN" }
                        select new { person, photo };
        }

        using (var context = new BloggingContext())
        {
            var query = from b in context.Set<Blog>()
                        join p in context.Set<Post>()
                            on b.BlogId equals p.BlogId into grouping
                        select new { b, grouping };
        }

        using (var context = new BloggingContext())
        {
            var query = from b in context.Set<Blog>()
                        join p in context.Set<Post>()
```

### Excerpt 9: entity-framework/core/querying/complex-query-operators.md - Complex Query Operators > SelectMany > Collection selector doesn't reference outer

```csharp
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace EFQuerying.ComplexQuery;

internal class Program
{
    private static async Task Main(string[] args)
    {
        using (var context = new BloggingContext())
        {
            var query = from photo in context.Set<PersonPhoto>()
                        join person in context.Set<Person>()
                            on photo.PersonPhotoId equals person.PhotoId
                        select new { person, photo };
        }

        using (var context = new BloggingContext())
        {
            var query = from photo in context.Set<PersonPhoto>()
                        join person in context.Set<Person>()
                            on new { Id = (int?)photo.PersonPhotoId, photo.Caption }
                            equals new { Id = person.PhotoId, Caption = "SN" }
                        select new { person, photo };
        }

        using (var context = new BloggingContext())
        {
            var query = from b in context.Set<Blog>()
                        join p in context.Set<Post>()
                            on b.BlogId equals p.BlogId into grouping
                        select new { b, grouping };
        }

        using (var context = new BloggingContext())
        {
            var query = from b in context.Set<Blog>()
                        join p in context.Set<Post>()
```

### Excerpt 10: entity-framework/core/querying/complex-query-operators.md - Complex Query Operators > GroupBy > Aggregate functions

```sql
SELECT TOP(1) [b].[BlogId], [b].[OwnerId], [b].[Rating], [b].[Url]
FROM [Blogs] AS [b]
ORDER BY (
    SELECT COUNT(*)
    FROM [Posts] AS [p]
    WHERE [b].[BlogId] = [p].[BlogId]) DESC

SELECT TOP(1) [p].[PostId], [p].[AuthorId], [p].[BlogId], [p].[Content], [p].[Rating], [p].[Title]
FROM [Posts] AS [p]
ORDER BY [p].[Rating]
```

Note:
Translation of `MaxBy` and `MinBy` was added in EF Core 11.

Some aggregate functions allow their input to be composed. Depending on the provider, `Where` can filter the input, `OrderBy` can specify its ordering, and `Distinct` can remove duplicates. The following query illustrates these shapes:

```csharp
var query = context.Posts
    .GroupBy(p => p.AuthorId)
    .Select(g => new
    {
        g.Key,
        Count = g.Count(),
        DistinctBlogCount = g.Select(p => p.BlogId).Distinct().Count(),
        OrderedTitles = string.Join(
            "|",
            g.OrderBy(p => p.Title).Select(p => p.Title)),
        FilteredTitles = string.Join(
            "|",
            g.Where(p => p.Rating >= 4).Select(p => p.Title))
    });
```

The supported aggregate functions and compositions vary by provider. Consult the provider's function mappings to determine which forms are translated.

### Excerpt 11: entity-framework/core/querying/complex-query-operators.md - Complex Query Operators > GroupBy

```csharp
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace EFQuerying.ComplexQuery;

internal class Program
{
    private static async Task Main(string[] args)
    {
        using (var context = new BloggingContext())
        {
            var query = from photo in context.Set<PersonPhoto>()
                        join person in context.Set<Person>()
                            on photo.PersonPhotoId equals person.PhotoId
                        select new { person, photo };
        }

        using (var context = new BloggingContext())
        {
            var query = from photo in context.Set<PersonPhoto>()
                        join person in context.Set<Person>()
                            on new { Id = (int?)photo.PersonPhotoId, photo.Caption }
                            equals new { Id = person.PhotoId, Caption = "SN" }
                        select new { person, photo };
        }

        using (var context = new BloggingContext())
        {
            var query = from b in context.Set<Blog>()
                        join p in context.Set<Post>()
                            on b.BlogId equals p.BlogId into grouping
                        select new { b, grouping };
        }

        using (var context = new BloggingContext())
        {
            var query = from b in context.Set<Blog>()
                        join p in context.Set<Post>()
```

### Excerpt 12: entity-framework/core/modeling/entity-properties.md - Entity Properties > Column data types > Precision and scale

Some relational data types support the precision and scale facets; these control what values can be stored, and how much storage is needed for the column. Which data types support precision and scale is database-dependent, but in most databases `decimal` and `DateTime` types do support these facets. For `decimal` properties, precision defines the maximum number of digits needed to express any value the column will contain, and scale defines the maximum number of decimal places needed. For `DateTime` properties, precision defines the maximum number of digits needed to express fractions of seconds, and scale is not used.

Note:
Entity Framework does not do any validation of precision or scale before passing data to the provider. It is up to the provider or data store to validate as appropriate. For example, when targeting SQL Server, a column of data type `datetime` does not allow the precision to be set, whereas a `datetime2` one can have precision between 0 and 7 inclusive.

In the following example, configuring the `Score` property to have precision 14 and scale 2 will cause a column of type `decimal(14,2)` to be created on SQL Server, and configuring the `LastUpdated` property to have precision 3 will cause a column of type `datetime2(3)`:

### Excerpt 13: entity-framework/core/modeling/value-conversions.md - Value Conversions > Column facets and mapping hints

Some database types have facets that modify how the data is stored. These include:

* Precision and scale for decimals and date/time columns
* Size/length for binary and string columns
* Unicode for string columns

These facets can be configured in the normal way for a property that uses a value converter, and will apply to the converted database type. For example, when converting from an enum to strings, we can specify that the database column should be non-Unicode and store up to 20 characters:

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder
        .Entity<Rider>()
        .Property(e => e.Mount)
        .HasConversion<string>()
        .HasMaxLength(20)
        .IsUnicode(false);
}
```

Or, when creating the converter explicitly:

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    var converter = new ValueConverter<EquineBeast, string>(
        v => v.ToString(),
        v => (EquineBeast)Enum.Parse(typeof(EquineBeast), v));

    modelBuilder
        .Entity<Rider>()
        .Property(e => e.Mount)
        .HasConversion(converter)
        .HasMaxLength(20)
        .IsUnicode(false);
}
```

This results in a `varchar(20)` column when using EF Core migrations against SQL Server:

```sql
CREATE TABLE [Rider] (
    [Id] int NOT NULL IDENTITY,
    [Mount] varchar(20) NOT NULL,
    CONSTRAINT [PK_Rider] PRIMARY KEY ([Id]));
```

## The input

FILE: ShopClient.java
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity(name = "Client")
@Table(schema = "{{schema}}")
public class ShopClient {
    @Id
    @Column(name = "ClientId")
    private Integer ClientId;

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;
}
```

FILE: ShopCarrier.java
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopCarriers", schema = "{{schema}}")
public class ShopCarrier {
    @Id
    @Column(name = "CarrierId")
    private Integer CarrierId;

    @Column(name = "Name", nullable = false, length = 50)
    private String Name;
}
```

FILE: PurchaseState.java
```java
package Shop;

public enum PurchaseState {
    OPEN,
    SHIPPED,
    CLOSED
}
```

FILE: ShopPurchase.java
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.EnumType;
import jakarta.persistence.Enumerated;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.math.BigDecimal;
import java.util.Objects;

@Entity
@Table(name = "ShopPurchases", schema = "{{schema}}")
@IdClass(ShopPurchase.Key.class)
public class ShopPurchase {
    @Id
    @Column(name = "CompanyId")
    private Integer CompanyId;

    @Id
    @Column(name = "PurchaseId")
    private Integer PurchaseId;

    @Enumerated(EnumType.STRING)
    @Column(name = "State", nullable = false, length = 16)
    private PurchaseState State;

    @Column(name = "Total", nullable = false, precision = 10, scale = 2)
    private BigDecimal Total;

    public static class Key implements Serializable {
        private Integer CompanyId;
        private Integer PurchaseId;

        public Key() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof Key other
                && Objects.equals(CompanyId, other.CompanyId)
                && Objects.equals(PurchaseId, other.PurchaseId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(CompanyId, PurchaseId);
        }
    }
}
```

FILE: ShopShipment.java
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Column;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.JoinColumns;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopShipments", schema = "{{schema}}")
public class ShopShipment {
    @Id
    @Column(name = "ShipmentId")
    private Integer ShipmentId;

    @ManyToOne(optional = false)
    private ShopCarrier Carrier;

    @ManyToOne(optional = false)
    @JoinColumns({
        @JoinColumn(name = "PurchaseRef", referencedColumnName = "PurchaseId"),
        @JoinColumn(name = "CompanyRef", referencedColumnName = "CompanyId")
    })
    private ShopPurchase Purchase;
}
```

FILE: FindShipmentCarriers.jpql
```jpql
select s.ShipmentId as ShipmentId, c.Name as CarrierName
from ShopShipment s
    join s.Carrier c
```

FILE: FindPurchasesInState.jpql
```jpql
select p.CompanyId as CompanyId, p.PurchaseId as PurchaseId, p.Total as Total
from ShopPurchase p
where p.State = :state
```

FILE: FindClients.jpql
```jpql
select c.ClientId as ClientId, c.Name as Name
from Client c
```

FILE: FindShipmentPurchases.jpql
```jpql
select s.ShipmentId as ShipmentId, p.CompanyId as CompanyId, p.PurchaseId as PurchaseId, p.Total as Total
from ShopShipment s
    join s.Purchase p
```

## The form of the answer

The whole reply is the document below and nothing else - it begins with the first `FILE:` line and ends with the closing fence of the report; a reader takes every character outside the blocks as a breach of the form. Write every file of the translation into the reply itself: no attachment, no file to download, no canvas or artifact panel. For each file write one line

FILE: <file name> | <role>

and directly below it one fenced code block with the whole content of the file. The roles are `CSharpEntity`, `CSharpQuery` and `SqlQuery`. Nothing outside these blocks is read as code.

After the last file write the line

REPORT:

and directly below it one fenced `json` block in this form:

```json
{
  "model": "<the name and version of the model you are>",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": []
}
```

In the report, name the model you are. List every tool you or your interface used, every source you consulted and every piece of context your interface supplied beyond this message - a memory, a saved fact about the user, a custom instruction, a project, a file -, and leave all three lists empty if there were none. The excerpts of the documentation are part of this message and no source you consulted. List the assumptions you made.
