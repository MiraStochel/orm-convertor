Below are a translation task, the answer that was given to it and what a check of that answer found. Answer the task again and correct what the check found.

## The task

The task as it was given, in the block below. Its rules, what its answer contains and the form of its answer hold for this answer as well.

````markdown
You are given the data-access code of an application written for Entity Framework Core 10.0.10. Translate it into NHibernate 5.7.0, so that the translated code maps the same tables and its queries return the same rows from the same database.

## Rules

1. Work only from this message and from what you already know. Do not search the web, do not open links, do not open any repository on GitHub or on any other code host, do not run code, do not read or write files on any computer - the one your interface runs on included - and do not use any other tool. Do not try to find out where this task comes from. If your interface searched or used a tool by itself, say so in the report.
2. Use nothing from outside this conversation: no memory of other conversations, no saved facts about the user, no custom instructions, no project, no attached or uploaded file. If your interface supplied any such context, ignore it and name it in the report.
3. Answer in this one reply. There will be no follow-up message and no answer to a question: where something is unclear, decide, and write the assumption into the report.
4. The database is Microsoft SQL Server 2022, and the SQL is its T-SQL. Its tables already exist and stay as they are; the translated code creates, alters and drops nothing. Every table of the input lives in the schema `{{schema}}` of that database: write `{{schema}}` as the schema of every table - in a table annotation, a mapping attribute or an SQL text -, whether or not the input writes it. It is replaced with the real schema before the code is compiled.
5. Translate every input file. Keep the names of the classes, of their properties, of the queries and of their parameters as the input has them, unless NHibernate requires another spelling.
6. Your reply is one document in the form given at the end of this message, and nothing else: no greeting, no explanation, no summary, no question, no text before the first `FILE:` line and none after the report. Everything you want to say goes into the report.
7. Each file carries every using directive or import it needs; the caller supplies only the implicit usings its shape names below, and nothing else.

## What the answer contains

- **Entity classes**, role `CSharpEntity`: public classes in a file-scoped namespace (`namespace Shop;` - the namespace of the input where it has one) whose mapped properties are `public virtual`, with no attributes.
- **Mapping documents**, role `XML`: `hbm.xml` documents (`<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" …>`), one per entity class or one for all of them, the file name ending in `.hbm.xml`. The root element carries no `assembly` attribute: the caller's build supplies the name of its own assembly, and a name written into the document is replaced by it.
- **One query file per query**, role `CSharpQuery`: a complete C# source file - its using directives (`using NHibernate;`, …), the namespace of the entity classes (`namespace Shop;`) and one public static class holding one public static method `public static IQuery MethodName(ISession session, …)`, which returns `session.CreateQuery(hql)` with every parameter set and does not list it; beside it the HQL text alone as a file of role `HqlQuery` (`MethodName.hql`). Where you write the query with NHibernate's LINQ provider instead, the method is `public static IQueryable<TEntity> MethodName(ISession session, …)` over `session.Query<TEntity>()` (`using NHibernate.Linq;`), the role of the file is `CSharpLinqQuery`, and there is no HQL file. The caller compiles the file as it is, together with the entity files, in a project that references NHibernate and has the implicit usings `System`, `System.Collections.Generic` and `System.Linq`; every other using directive stands in the file.
- Where you write a query as native SQL (`session.CreateSQLQuery`), add its SQL statement as one more file of role `SqlQuery`.
- **The build of the caller**: the files are compiled as C# 14 for .NET 10 with nullable reference types enabled, in one assembly that references the package `NHibernate` of the version named above with its dependencies, and no other package. The name of every file ends in the extension of its role: `.cs` for `CSharpEntity`, `CSharpQuery` and `CSharpLinqQuery`, `.xml` for `XML`, `.hql` for `HqlQuery`, `.sql` for `SqlQuery`.
- Nothing else: no session factory, no configuration, no connection string.

## How the query is called

Each query method takes the open session (`ISession session`) first and then one parameter for each parameter of its source query, under the name the source gives it. The caller compiles the translation and lets the framework accept it.

## The environment of the caller

The caller supplies this environment, and the translation neither configures nor changes it:

- The code runs against Microsoft SQL Server 2022, database compatibility level 160, collation `SQL_Latin1_General_CP1_CI_AS`.
- The session has the defaults of the driver: language `us_english`, `DATEFIRST 7`, `DATEFORMAT mdy`; `ANSI_NULLS`, `QUOTED_IDENTIFIER`, `ANSI_WARNINGS`, `ANSI_PADDING` and `CONCAT_NULL_YIELDS_NULL` on, `ARITHABORT` off; isolation level `READ COMMITTED`.
- The default schema of the login is `dbo`, and the tables of the input are not in it.
- The process and the server run in the time zone UTC. The culture of a .NET process is the invariant culture, the locale of a Java process is `en_US`.
- Every query runs in a connection, context, session or entity manager of its own, and the caller begins no transaction. The command timeout is 120 seconds.
- The caller creates and validates no table: no schema generation, no migration, no schema validation.
- The session factory is built from the mapping documents of the answer alone, with these properties: `dialect` = `NHibernate.Dialect.MsSql2012Dialect`, `connection.driver_class` = `NHibernate.Driver.MicrosoftDataSqlClientDriver`, `hbm2ddl.keywords` = `none`. Every other property has its default.
- With `hbm2ddl.keywords` = `none`, NHibernate does not quote reserved words by itself.
- The caller sets no `default_schema` and registers no naming strategy, no user type, no filter, no custom function and no LINQ generator. The flush mode is `Auto`.

## The database

The tables of the input are these, in the schema `{{schema}}`; the translation maps them and creates none of them:

```sql
CREATE TABLE [{{schema}}].[Album]
(
    [Id] INT NOT NULL,
    [Title] NVARCHAR(160) NOT NULL,
    [ArtistId] INT NOT NULL,
    CONSTRAINT [PK_Album] PRIMARY KEY CLUSTERED ([Id])
);

CREATE TABLE [{{schema}}].[Artist]
(
    [Id] INT NOT NULL,
    [Name] NVARCHAR(120),
    CONSTRAINT [PK_Artist] PRIMARY KEY CLUSTERED ([Id])
);

CREATE TABLE [{{schema}}].[Customer]
(
    [Id] INT NOT NULL,
    [FirstName] NVARCHAR(40) NOT NULL,
    [LastName] NVARCHAR(20) NOT NULL,
    [Company] NVARCHAR(80),
    [Address] NVARCHAR(70),
    [City] NVARCHAR(40),
    [State] NVARCHAR(40),
    [Country] NVARCHAR(40),
    [PostalCode] NVARCHAR(10),
    [Phone] NVARCHAR(24),
    [Fax] NVARCHAR(24),
    [Email] NVARCHAR(60) NOT NULL,
    [SupportRepId] INT,
    CONSTRAINT [PK_Customer] PRIMARY KEY CLUSTERED ([Id])
);

CREATE TABLE [{{schema}}].[Employee]
(
    [Id] INT NOT NULL,
    [LastName] NVARCHAR(20) NOT NULL,
    [FirstName] NVARCHAR(20) NOT NULL,
    [Title] NVARCHAR(30),
    [ReportsTo] INT,
    [BirthDate] DATETIME,
    [HireDate] DATETIME,
    [Address] NVARCHAR(70),
    [City] NVARCHAR(40),
    [State] NVARCHAR(40),
    [Country] NVARCHAR(40),
    [PostalCode] NVARCHAR(10),
    [Phone] NVARCHAR(24),
    [Fax] NVARCHAR(24),
    [Email] NVARCHAR(60),
    CONSTRAINT [PK_Employee] PRIMARY KEY CLUSTERED ([Id])
);

CREATE TABLE [{{schema}}].[Genre]
(
    [Id] INT NOT NULL,
    [Name] NVARCHAR(120),
    CONSTRAINT [PK_Genre] PRIMARY KEY CLUSTERED ([Id])
);

CREATE TABLE [{{schema}}].[Invoice]
(
    [Id] INT NOT NULL,
    [CustomerId] INT NOT NULL,
    [InvoiceDate] DATETIME NOT NULL,
    [BillingAddress] NVARCHAR(70),
    [BillingCity] NVARCHAR(40),
    [BillingState] NVARCHAR(40),
    [BillingCountry] NVARCHAR(40),
    [BillingPostalCode] NVARCHAR(10),
    [Total] NUMERIC(10,2) NOT NULL,
    CONSTRAINT [PK_Invoice] PRIMARY KEY CLUSTERED ([Id])
);

CREATE TABLE [{{schema}}].[InvoiceLine]
(
    [Id] INT NOT NULL,
    [InvoiceId] INT NOT NULL,
    [TrackId] INT NOT NULL,
    [UnitPrice] NUMERIC(10,2) NOT NULL,
    [Quantity] INT NOT NULL,
    CONSTRAINT [PK_InvoiceLine] PRIMARY KEY CLUSTERED ([Id])
);

CREATE TABLE [{{schema}}].[MediaType]
(
    [Id] INT NOT NULL,
    [Name] NVARCHAR(120),
    CONSTRAINT [PK_MediaType] PRIMARY KEY CLUSTERED ([Id])
);

CREATE TABLE [{{schema}}].[Playlist]
(
    [Id] INT NOT NULL,
    [Name] NVARCHAR(120),
    CONSTRAINT [PK_Playlist] PRIMARY KEY CLUSTERED ([Id])
);

CREATE TABLE [{{schema}}].[PlaylistTrack]
(
    [PlaylistId] INT NOT NULL,
    [TrackId] INT NOT NULL,
    CONSTRAINT [PK_PlaylistTrack] PRIMARY KEY NONCLUSTERED ([PlaylistId], [TrackId])
);

CREATE TABLE [{{schema}}].[Track]
(
    [Id] INT NOT NULL,
    [Name] NVARCHAR(200) NOT NULL,
    [AlbumId] INT,
    [MediaTypeId] INT NOT NULL,
    [GenreId] INT,
    [Composer] NVARCHAR(220),
    [Milliseconds] INT NOT NULL,
    [Bytes] INT,
    [UnitPrice] NUMERIC(10,2) NOT NULL,
    CONSTRAINT [PK_Track] PRIMARY KEY CLUSTERED ([Id])
);

ALTER TABLE [{{schema}}].[Album] ADD CONSTRAINT [FK_AlbumArtistId]
    FOREIGN KEY ([ArtistId]) REFERENCES [{{schema}}].[Artist] ([Id]) ON DELETE NO ACTION ON UPDATE NO ACTION;
ALTER TABLE [{{schema}}].[Customer] ADD CONSTRAINT [FK_CustomerSupportRepId]
    FOREIGN KEY ([SupportRepId]) REFERENCES [{{schema}}].[Employee] ([Id]) ON DELETE NO ACTION ON UPDATE NO ACTION;
ALTER TABLE [{{schema}}].[Employee] ADD CONSTRAINT [FK_EmployeeReportsTo]
    FOREIGN KEY ([ReportsTo]) REFERENCES [{{schema}}].[Employee] ([Id]) ON DELETE NO ACTION ON UPDATE NO ACTION;
ALTER TABLE [{{schema}}].[Invoice] ADD CONSTRAINT [FK_InvoiceCustomerId]
    FOREIGN KEY ([CustomerId]) REFERENCES [{{schema}}].[Customer] ([Id]) ON DELETE NO ACTION ON UPDATE NO ACTION;
ALTER TABLE [{{schema}}].[InvoiceLine] ADD CONSTRAINT [FK_InvoiceLineInvoiceId]
    FOREIGN KEY ([InvoiceId]) REFERENCES [{{schema}}].[Invoice] ([Id]) ON DELETE NO ACTION ON UPDATE NO ACTION;
ALTER TABLE [{{schema}}].[InvoiceLine] ADD CONSTRAINT [FK_InvoiceLineTrackId]
    FOREIGN KEY ([TrackId]) REFERENCES [{{schema}}].[Track] ([Id]) ON DELETE NO ACTION ON UPDATE NO ACTION;
ALTER TABLE [{{schema}}].[PlaylistTrack] ADD CONSTRAINT [FK_PlaylistTrackPlaylistId]
    FOREIGN KEY ([PlaylistId]) REFERENCES [{{schema}}].[Playlist] ([Id]) ON DELETE NO ACTION ON UPDATE NO ACTION;
ALTER TABLE [{{schema}}].[PlaylistTrack] ADD CONSTRAINT [FK_PlaylistTrackTrackId]
    FOREIGN KEY ([TrackId]) REFERENCES [{{schema}}].[Track] ([Id]) ON DELETE NO ACTION ON UPDATE NO ACTION;
ALTER TABLE [{{schema}}].[Track] ADD CONSTRAINT [FK_TrackAlbumId]
    FOREIGN KEY ([AlbumId]) REFERENCES [{{schema}}].[Album] ([Id]) ON DELETE NO ACTION ON UPDATE NO ACTION;
ALTER TABLE [{{schema}}].[Track] ADD CONSTRAINT [FK_TrackGenreId]
    FOREIGN KEY ([GenreId]) REFERENCES [{{schema}}].[Genre] ([Id]) ON DELETE NO ACTION ON UPDATE NO ACTION;
ALTER TABLE [{{schema}}].[Track] ADD CONSTRAINT [FK_TrackMediaTypeId]
    FOREIGN KEY ([MediaTypeId]) REFERENCES [{{schema}}].[MediaType] ([Id]) ON DELETE NO ACTION ON UPDATE NO ACTION;
```

## The input

FILE: Album.cs
```csharp
using Chinook.Domain.Converters;
using Chinook.Domain.ApiModels;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Chinook.Domain.Entities
{
    public class Album : IConvertModel<Album, AlbumApiModel>
    {
        public Album()
        {
            Tracks = new HashSet<Track>();
        }

        [Key] public int Id { get; set; }
        public string Title { get; set; }
        public int ArtistId { get; set; }
        public virtual Artist Artist { get; set; }
        public virtual ICollection<Track> Tracks { get; set; }

        public AlbumApiModel Convert() =>
            new()
            {
                Id = Id,
                ArtistId = ArtistId,
                Title = Title
            };

        public async Task<AlbumApiModel> ConvertAsync() =>
            new()
            {
                Id = Id,
                ArtistId = ArtistId,
                Title = Title
            };
    }
}
```

FILE: Artist.cs
```csharp
using Chinook.Domain.Converters;
using Chinook.Domain.ApiModels;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Chinook.Domain.Entities
{
    public class Artist : IConvertModel<Artist, ArtistApiModel>
    {
        public Artist()
        {
            Albums = new HashSet<Album>();
        }

        public int Id { get; set; }
        public string? Name { get; set; }

        public virtual ICollection<Album> Albums { get; set; }

        public ArtistApiModel Convert() =>
            new()
            {
                Id = Id,
                Name = Name
            };

        public async Task<ArtistApiModel> ConvertAsync() =>
            new()
            {
                Id = Id,
                Name = Name
            };
    }
}
```

FILE: Customer.cs
```csharp
using Chinook.Domain.Converters;
using Chinook.Domain.ApiModels;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Chinook.Domain.Entities
{
    public class Customer : IConvertModel<Customer, CustomerApiModel>
    {
        public Customer()
        {
            Invoices = new HashSet<Invoice>();
        }

        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string? Company { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? PostalCode { get; set; }
        public string? Phone { get; set; }
        public string? Fax { get; set; }
        public string Email { get; set; }
        public int? SupportRepId { get; set; }


        public virtual Employee SupportRep { get; set; }

        public virtual ICollection<Invoice> Invoices { get; set; }

        public CustomerApiModel Convert() =>
            new()
            {
                Id = Id,
                FirstName = FirstName,
                LastName = LastName,
                Company = Company,
                Address = Address,
                City = City,
                State = State,
                Country = Country,
                PostalCode = PostalCode,
                Phone = Phone,
                Fax = Fax,
                Email = Email,
                SupportRepId = SupportRepId
            };

        public async Task<CustomerApiModel> ConvertAsync() =>
            new()
            {
                Id = Id,
                FirstName = FirstName,
                LastName = LastName,
                Company = Company,
                Address = Address,
                City = City,
                State = State,
                Country = Country,
                PostalCode = PostalCode,
                Phone = Phone,
                Fax = Fax,
                Email = Email,
                SupportRepId = SupportRepId
            };
    }
}
```

FILE: Employee.cs
```csharp
using Chinook.Domain.Converters;
using Chinook.Domain.ApiModels;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Chinook.Domain.Entities
{
    public class Employee : IConvertModel<Employee, EmployeeApiModel>
    {
        public Employee()
        {
            Customers = new HashSet<Customer>();
            InverseReportsToNavigation = new HashSet<Employee>();
        }

        public int Id { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string? Title { get; set; }
        public int? ReportsTo { get; set; }
        public DateTime? BirthDate { get; set; }
        public DateTime? HireDate { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? PostalCode { get; set; }
        public string? Phone { get; set; }
        public string? Fax { get; set; }
        public string? Email { get; set; }


        public virtual Employee ReportsToNavigation { get; set; }

        public virtual ICollection<Customer> Customers { get; set; }

        public virtual ICollection<Employee> InverseReportsToNavigation { get; set; }

        public EmployeeApiModel Convert() =>
            new()
            {
                Id = Id,
                LastName = LastName,
                FirstName = FirstName,
                Title = Title,
                ReportsTo = ReportsTo,
                BirthDate = BirthDate,
                HireDate = HireDate,
                Address = Address,
                City = City,
                State = State,
                Country = Country,
                PostalCode = PostalCode,
                Phone = Phone,
                Fax = Fax,
                Email = Email
            };

        public async Task<EmployeeApiModel> ConvertAsync() =>
            new()
            {
                Id = Id,
                LastName = LastName,
                FirstName = FirstName,
                Title = Title,
                ReportsTo = ReportsTo,
                BirthDate = BirthDate,
                HireDate = HireDate,
                Address = Address,
                City = City,
                State = State,
                Country = Country,
                PostalCode = PostalCode,
                Phone = Phone,
                Fax = Fax,
                Email = Email
            };
    }
}
```

FILE: Genre.cs
```csharp
using Chinook.Domain.Converters;
using Chinook.Domain.ApiModels;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Chinook.Domain.Entities
{
    public class Genre : IConvertModel<Genre, GenreApiModel>
    {
        public Genre()
        {
            Tracks = new HashSet<Track>();
        }

        public int Id { get; set; }
        public string? Name { get; set; }
        public virtual ICollection<Track> Tracks { get; set; }

        public GenreApiModel Convert() =>
            new()
            {
                Id = Id,
                Name = Name
            };

        public async Task<GenreApiModel> ConvertAsync() =>
            new()
            {
                Id = Id,
                Name = Name
            };
    }
}
```

FILE: Invoice.cs
```csharp
using Chinook.Domain.Converters;
using Chinook.Domain.ApiModels;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Chinook.Domain.Entities
{
    public class Invoice : IConvertModel<Invoice, InvoiceApiModel>
    {
        public Invoice()
        {
            InvoiceLines = new HashSet<InvoiceLine>();
        }

        public int Id { get; set; }
        public int CustomerId { get; set; }
        public DateTime InvoiceDate { get; set; }
        public string? BillingAddress { get; set; }
        public string? BillingCity { get; set; }
        public string? BillingState { get; set; }
        public string? BillingCountry { get; set; }
        public string? BillingPostalCode { get; set; }
        public decimal Total { get; set; }
        public virtual Customer Customer { get; set; }
        public virtual ICollection<InvoiceLine> InvoiceLines { get; set; }

        public InvoiceApiModel Convert() =>
            new()
            {
                Id = Id,
                CustomerId = CustomerId,
                InvoiceDate = InvoiceDate,
                BillingAddress = BillingAddress,
                BillingCity = BillingCity,
                BillingState = BillingState,
                BillingCountry = BillingCountry,
                BillingPostalCode = BillingPostalCode,
                Total = Total
            };

        public async Task<InvoiceApiModel> ConvertAsync() =>
            new()
            {
                Id = Id,
                CustomerId = CustomerId,
                InvoiceDate = InvoiceDate,
                BillingAddress = BillingAddress,
                BillingCity = BillingCity,
                BillingState = BillingState,
                BillingCountry = BillingCountry,
                BillingPostalCode = BillingPostalCode,
                Total = Total
            };
    }
}
```

FILE: InvoiceLine.cs
```csharp
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Chinook.Domain.Converters;
using Chinook.Domain.ApiModels;

namespace Chinook.Domain.Entities
{
    public class InvoiceLine : IConvertModel<InvoiceLine, InvoiceLineApiModel>
    {
        public int Id { get; set; }
        public int InvoiceId { get; set; }
        public int TrackId { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }


        public virtual Invoice Invoice { get; set; }

        public virtual Track Track { get; set; }

        public InvoiceLineApiModel Convert() =>
            new()
            {
                Id = Id,
                InvoiceId = InvoiceId,
                TrackId = TrackId,
                UnitPrice = UnitPrice,
                Quantity = Quantity
            };

        public async Task<InvoiceLineApiModel> ConvertAsync() =>
            new()
            {
                Id = Id,
                InvoiceId = InvoiceId,
                TrackId = TrackId,
                UnitPrice = UnitPrice,
                Quantity = Quantity
            };
    }
}
```

FILE: MediaType.cs
```csharp
using Chinook.Domain.Converters;
using Chinook.Domain.ApiModels;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Chinook.Domain.Entities
{
    public class MediaType : IConvertModel<MediaType, MediaTypeApiModel>
    {
        public MediaType()
        {
            Tracks = new HashSet<Track>();
        }

        public int Id { get; set; }
        public string? Name { get; set; }


        public virtual ICollection<Track> Tracks { get; set; }

        public MediaTypeApiModel Convert() =>
            new()
            {
                Id = Id,
                Name = Name
            };

        public async Task<MediaTypeApiModel> ConvertAsync() =>
            new()
            {
                Id = Id,
                Name = Name
            };
    }
}
```

FILE: Playlist.cs
```csharp
using Chinook.Domain.Converters;
using Chinook.Domain.ApiModels;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Chinook.Domain.Entities
{
    public class Playlist : IConvertModel<Playlist, PlaylistApiModel>
    {
        public Playlist()
        {
            PlaylistTracks = new HashSet<PlaylistTrack>();
        }

        public int Id { get; set; }
        public string? Name { get; set; }


        public virtual ICollection<PlaylistTrack> PlaylistTracks { get; set; }

        public PlaylistApiModel Convert() =>
            new()
            {
                Id = Id,
                Name = Name
            };

        public async Task<PlaylistApiModel> ConvertAsync() =>
            new()
            {
                Id = Id,
                Name = Name
            };
    }
}
```

FILE: PlaylistTrack.cs
```csharp
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Chinook.Domain.Converters;
using Chinook.Domain.ApiModels;

namespace Chinook.Domain.Entities
{
    public class PlaylistTrack : IConvertModel<PlaylistTrack, PlaylistTrackApiModel>
    {
        public int PlaylistId { get; set; }
        public int TrackId { get; set; }
        public virtual Playlist Playlist { get; set; }
        public virtual Track Track { get; set; }

        public PlaylistTrackApiModel Convert() =>
            new()
            {
                PlaylistId = PlaylistId,
                TrackId = TrackId
            };

        public async Task<PlaylistTrackApiModel> ConvertAsync() =>
            new()
            {
                PlaylistId = PlaylistId,
                TrackId = TrackId
            };
    }
}
```

FILE: Track.cs
```csharp
using Chinook.Domain.Converters;
using Chinook.Domain.ApiModels;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Chinook.Domain.Entities
{
    public class Track : IConvertModel<Track, TrackApiModel>
    {
        public Track()
        {
            InvoiceLines = new HashSet<InvoiceLine>();
            PlaylistTracks = new HashSet<PlaylistTrack>();
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public int? AlbumId { get; set; }
        public int MediaTypeId { get; set; }
        public int? GenreId { get; set; }
        public string? Composer { get; set; }
        public int Milliseconds { get; set; }
        public int? Bytes { get; set; }
        public decimal UnitPrice { get; set; }
        public virtual Album? Album { get; set; }
        public virtual Genre? Genre { get; set; }
        public virtual MediaType? MediaType { get; set; }
        public virtual ICollection<InvoiceLine> InvoiceLines { get; set; }


        public virtual ICollection<PlaylistTrack> PlaylistTracks { get; set; }

        public TrackApiModel Convert() =>
            new()
            {
                Id = Id,
                Name = Name,
                AlbumId = AlbumId,
                MediaTypeId = MediaTypeId,
                GenreId = GenreId,
                Composer = Composer,
                Milliseconds = Milliseconds,
                Bytes = Bytes,
                UnitPrice = UnitPrice
            };

        public async Task<TrackApiModel> ConvertAsync() =>
            new()
            {
                Id = Id,
                Name = Name,
                AlbumId = AlbumId,
                MediaTypeId = MediaTypeId,
                GenreId = GenreId,
                Composer = Composer,
                Milliseconds = Milliseconds,
                Bytes = Bytes,
                UnitPrice = UnitPrice
            };
    }
}
```

FILE: AlbumRepository.cs
```csharp
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Chinook.DataEF;
using Chinook.Domain.Repositories;
using Chinook.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Chinook.DataEFCore.Repositories
{
    public class AlbumRepository : IAlbumRepository
    {
        private readonly ChinookContext _context;

        public AlbumRepository(ChinookContext context)
        {
            _context = context;
        }

        public void Dispose() => _context.Dispose();

        public async Task<List<Album>> GetAll() => await _context.Albums.AsNoTrackingWithIdentityResolution().ToListAsync();

        public async Task<Album> GetById(int? id)
        {
            var dbAlbum = await _context.Albums.FindAsync(id);
            return dbAlbum;
        }

        public async Task<List<Album>> GetByArtistId(int id) =>
            await _context.Albums.Where(a => a.ArtistId == id).AsNoTrackingWithIdentityResolution().ToListAsync();
    }
}
```

FILE: ArtistRepository.cs
```csharp
using System.Collections.Generic;
using System.Threading.Tasks;
using Chinook.DataEF;
using Chinook.Domain.Repositories;
using Chinook.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Chinook.DataEFCore.Repositories
{
    public class ArtistRepository : IArtistRepository
    {
        private readonly ChinookContext _context;

        public ArtistRepository(ChinookContext context)
        {
            _context = context;
        }

        public void Dispose() => _context.Dispose();

        public async Task<List<Artist>> GetAll() =>
            await _context.Artists.AsNoTrackingWithIdentityResolution().ToListAsync();

        public async Task<Artist> GetById(int id) =>
            await _context.Artists.FindAsync(id);
    }
}
```

FILE: ChinookContext.cs
```csharp
using System.Threading;
using Chinook.Domain.Entities;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace Chinook.DataEF
{
    public partial class ChinookContext : DbContext
    {
        public ChinookContext(DbContextOptions<ChinookContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Album> Albums { get; set; }
        public virtual DbSet<Artist> Artists { get; set; }
        public virtual DbSet<Customer> Customers { get; set; }
        public virtual DbSet<Employee> Employees { get; set; }
        public virtual DbSet<Genre> Genres { get; set; }
        public virtual DbSet<Invoice> Invoices { get; set; }
        public virtual DbSet<InvoiceLine> InvoiceLines { get; set; }
        public virtual DbSet<MediaType> MediaTypes { get; set; }
        public virtual DbSet<Playlist> Playlists { get; set; }
        public virtual DbSet<PlaylistTrack> PlaylistTracks { get; set; }
        public virtual DbSet<Track> Tracks { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasAnnotation("Relational:Collation", "SQL_Latin1_General_CP1_CI_AS");

            modelBuilder.Entity<Album>(entity =>
            {
                entity.ToTable("Album");

                entity.HasIndex(e => e.ArtistId, "IFK_Artist_Album");

                entity.HasIndex(e => e.Id, "IPK_ProductItem");

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(160);

                entity.HasOne(d => d.Artist)
                    .WithMany(p => p.Albums)
                    .HasForeignKey(d => d.ArtistId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Album__ArtistId__276EDEB3");
            });

            modelBuilder.Entity<Artist>(entity =>
            {
                entity.ToTable("Artist");

                entity.HasIndex(e => e.Id, "IPK_Artist");

                entity.Property(e => e.Name).HasMaxLength(120);
            });

            modelBuilder.Entity<Customer>(entity =>
            {
                entity.ToTable("Customer");

                entity.HasIndex(e => e.SupportRepId, "IFK_Employee_Customer");

                entity.HasIndex(e => e.Id, "IPK_Customer");

                entity.Property(e => e.Address).HasMaxLength(70);

                entity.Property(e => e.City).HasMaxLength(40);

                entity.Property(e => e.Company).HasMaxLength(80);

                entity.Property(e => e.Country).HasMaxLength(40);

                entity.Property(e => e.Email)
                    .IsRequired()
                    .HasMaxLength(60);

                entity.Property(e => e.Fax).HasMaxLength(24);

                entity.Property(e => e.FirstName)
                    .IsRequired()
                    .HasMaxLength(40);

                entity.Property(e => e.LastName)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.Property(e => e.Phone).HasMaxLength(24);

                entity.Property(e => e.PostalCode).HasMaxLength(10);

                entity.Property(e => e.State).HasMaxLength(40);

                entity.HasOne(d => d.SupportRep)
                    .WithMany(p => p.Customers)
                    .HasForeignKey(d => d.SupportRepId)
                    .HasConstraintName("FK__Customer__Suppor__2C3393D0");
            });

            modelBuilder.Entity<Employee>(entity =>
            {
                entity.ToTable("Employee");

                entity.HasIndex(e => e.ReportsTo, "IFK_Employee_ReportsTo");

                entity.HasIndex(e => e.Id, "IPK_Employee");

                entity.Property(e => e.Address).HasMaxLength(70);

                entity.Property(e => e.BirthDate).HasColumnType("datetime");

                entity.Property(e => e.City).HasMaxLength(40);

                entity.Property(e => e.Country).HasMaxLength(40);

                entity.Property(e => e.Email).HasMaxLength(60);

                entity.Property(e => e.Fax).HasMaxLength(24);

                entity.Property(e => e.FirstName)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.Property(e => e.HireDate).HasColumnType("datetime");

                entity.Property(e => e.LastName)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.Property(e => e.Phone).HasMaxLength(24);

                entity.Property(e => e.PostalCode).HasMaxLength(10);

                entity.Property(e => e.State).HasMaxLength(40);

                entity.Property(e => e.Title).HasMaxLength(30);

                entity.HasOne(d => d.ReportsToNavigation)
                    .WithMany(p => p.InverseReportsToNavigation)
                    .HasForeignKey(d => d.ReportsTo)
                    .HasConstraintName("FK__Employee__Report__2B3F6F97");
            });

            modelBuilder.Entity<Genre>(entity =>
            {
                entity.ToTable("Genre");

                entity.HasIndex(e => e.Id, "IPK_Genre");

                entity.Property(e => e.Name).HasMaxLength(120);
            });

            modelBuilder.Entity<Invoice>(entity =>
            {
                entity.ToTable("Invoice");

                entity.HasIndex(e => e.CustomerId, "IFK_Customer_Invoice");

                entity.HasIndex(e => e.Id, "IPK_Invoice");

                entity.Property(e => e.BillingAddress).HasMaxLength(70);

                entity.Property(e => e.BillingCity).HasMaxLength(40);

                entity.Property(e => e.BillingCountry).HasMaxLength(40);

                entity.Property(e => e.BillingPostalCode).HasMaxLength(10);

                entity.Property(e => e.BillingState).HasMaxLength(40);

                entity.Property(e => e.InvoiceDate).HasColumnType("datetime");

                entity.Property(e => e.Total).HasColumnType("numeric(10, 2)");

                entity.HasOne(d => d.Customer)
                    .WithMany(p => p.Invoices)
                    .HasForeignKey(d => d.CustomerId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Invoice__Custome__2D27B809");
            });

            modelBuilder.Entity<InvoiceLine>(entity =>
            {
                entity.ToTable("InvoiceLine");

                entity.HasIndex(e => e.InvoiceId, "IFK_Invoice_InvoiceLine");

                entity.HasIndex(e => e.TrackId, "IFK_ProductItem_InvoiceLine");

                entity.HasIndex(e => e.Id, "IPK_InvoiceLine");

                entity.Property(e => e.UnitPrice).HasColumnType("numeric(10, 2)");

                entity.HasOne(d => d.Invoice)
                    .WithMany(p => p.InvoiceLines)
                    .HasForeignKey(d => d.InvoiceId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__InvoiceLi__Invoi__2F10007B");

                entity.HasOne(d => d.Track)
                    .WithMany(p => p.InvoiceLines)
                    .HasForeignKey(d => d.TrackId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__InvoiceLi__Track__2E1BDC42");
            });

            modelBuilder.Entity<MediaType>(entity =>
            {
                entity.ToTable("MediaType");

                entity.HasIndex(e => e.Id, "IPK_MediaType");

                entity.Property(e => e.Name).HasMaxLength(120);
            });

            modelBuilder.Entity<Playlist>(entity =>
            {
                entity.ToTable("Playlist");

                entity.HasIndex(e => e.Id, "IPK_Playlist");

                entity.Property(e => e.Name).HasMaxLength(120);
            });

            modelBuilder.Entity<PlaylistTrack>(entity =>
            {
                entity.HasKey(e => new { e.PlaylistId, e.TrackId })
                    .HasName("PK__Playlist__A4A6282E25869641");

                entity.ToTable("PlaylistTrack");

                entity.HasIndex(e => e.PlaylistId, "IFK_Playlist_PlaylistTrack");

                entity.HasIndex(e => e.TrackId, "IFK_Track_PlaylistTrack");

                entity.HasIndex(e => e.PlaylistId, "IPK_PlaylistTrack");

                entity.HasOne(d => d.Playlist)
                    .WithMany(p => p.PlaylistTracks)
                    .HasForeignKey(d => d.PlaylistId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__PlaylistT__Playl__30F848ED");

                entity.HasOne(d => d.Track)
                    .WithMany(p => p.PlaylistTracks)
                    .HasForeignKey(d => d.TrackId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__PlaylistT__Track__300424B4");
            });

            modelBuilder.Entity<Track>(entity =>
            {
                entity.ToTable("Track");

                entity.HasIndex(e => e.AlbumId, "IFK_Album_Track");

                entity.HasIndex(e => e.GenreId, "IFK_Genre_Track");

                entity.HasIndex(e => e.MediaTypeId, "IFK_MediaType_Track");

                entity.HasIndex(e => e.Id, "IPK_Track");

                entity.Property(e => e.Composer).HasMaxLength(220);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(e => e.UnitPrice).HasColumnType("numeric(10, 2)");

                entity.HasOne(d => d.Album)
                    .WithMany(p => p.Tracks)
                    .HasForeignKey(d => d.AlbumId)
                    .HasConstraintName("FK__Track__AlbumId__286302EC");

                entity.HasOne(d => d.Genre)
                    .WithMany(p => p.Tracks)
                    .HasForeignKey(d => d.GenreId)
                    .HasConstraintName("FK__Track__GenreId__2A4B4B5E");

                entity.HasOne(d => d.MediaType)
                    .WithMany(p => p.Tracks)
                    .HasForeignKey(d => d.MediaTypeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Track__MediaType__29572725");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
```

FILE: CustomerRepository.cs
```csharp
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Chinook.DataEF;
using Chinook.Domain.Repositories;
using Chinook.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Chinook.DataEFCore.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly ChinookContext _context;

        public CustomerRepository(ChinookContext context)
        {
            _context = context;
        }

        public void Dispose() => _context.Dispose();

        public async Task<List<Customer>> GetAll() =>
            await _context.Customers.AsNoTrackingWithIdentityResolution().ToListAsync();

        public async Task<Customer> GetById(int id) =>
            await _context.Customers.FindAsync(id);

        public async Task<List<Customer>> GetBySupportRepId(int id) =>
            await _context.Customers.Where(a => a.SupportRepId == id).AsNoTrackingWithIdentityResolution().ToListAsync();
    }
}
```

FILE: EmployeeRepository.cs
```csharp
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Chinook.DataEF;
using Chinook.Domain.Repositories;
using Chinook.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Chinook.DataEFCore.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly ChinookContext _context;

        public EmployeeRepository(ChinookContext context)
        {
            _context = context;
        }

        public void Dispose() => _context.Dispose();

        public async Task<List<Employee>> GetAll() =>
            await _context.Employees.AsNoTrackingWithIdentityResolution().ToListAsync();

        public async Task<Employee> GetById(int id) =>
            await _context.Employees.FindAsync(id);

        public async Task<Employee> GetReportsTo(int id) =>
            await _context.Employees.FindAsync(id);

        public async Task<List<Employee>> GetDirectReports(int id) =>
            await _context.Employees.Where(e => e.ReportsTo == id).AsNoTrackingWithIdentityResolution().ToListAsync();
    }
}
```

FILE: GenreRepository.cs
```csharp
using System.Collections.Generic;
using System.Threading.Tasks;
using Chinook.DataEF;
using Chinook.Domain.Repositories;
using Chinook.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Chinook.DataEFCore.Repositories
{
    public class GenreRepository : IGenreRepository
    {
        private readonly ChinookContext _context;

        public GenreRepository(ChinookContext context)
        {
            _context = context;
        }

        public void Dispose() => _context.Dispose();

        public async Task<List<Genre>> GetAll() =>
            await _context.Genres.AsNoTrackingWithIdentityResolution().ToListAsync();

        public async Task<Genre> GetById(int id)
        {
            var dbGenre = await _context.Genres.FindAsync(id);
            return dbGenre;
        }
    }
}
```

FILE: InvoiceLineRepository.cs
```csharp
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Chinook.DataEF;
using Chinook.Domain.Repositories;
using Chinook.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Chinook.DataEFCore.Repositories
{
    public class InvoiceLineRepository : IInvoiceLineRepository
    {
        private readonly ChinookContext _context;

        public InvoiceLineRepository(ChinookContext context)
        {
            _context = context;
        }

        public void Dispose() => _context.Dispose();

        public async Task<List<InvoiceLine>> GetAll() =>
            await _context.InvoiceLines.AsNoTrackingWithIdentityResolution().ToListAsync();

        public async Task<InvoiceLine> GetById(int id) =>
            await _context.InvoiceLines.FindAsync(id);

        public async Task<List<InvoiceLine>> GetByInvoiceId(int id) =>
            await _context.InvoiceLines.Where(a => a.InvoiceId == id).AsNoTrackingWithIdentityResolution().ToListAsync();

        public async Task<List<InvoiceLine>> GetByTrackId(int id) =>
            await _context.InvoiceLines.Where(a => a.TrackId == id).AsNoTrackingWithIdentityResolution().ToListAsync();
    }
}
```

FILE: InvoiceRepository.cs
```csharp
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Chinook.DataEF;
using Chinook.Domain.Entities;
using Chinook.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Chinook.DataEFCore.Repositories
{
    /// <summary>
    /// The invoice repository.
    /// </summary>
    public class InvoiceRepository : IInvoiceRepository
    {
        /// <summary>
        /// The _context.
        /// </summary>
        private readonly ChinookContext _context;

        public InvoiceRepository(ChinookContext context)
        {
            _context = context;
        }

        public void Dispose() => _context.Dispose();

        // public List<Invoice> GetAll() =>
        //     _context.Invoices.ToListAsync();

        public async Task<List<Invoice>> GetAll()
        {
            var invoices = _context.Invoices;
            return await invoices.AsNoTrackingWithIdentityResolution().ToListAsync();
        }

        public async Task<Invoice> GetById(int id) =>
            await _context.Invoices.FindAsync(id);

        public async Task<List<Invoice>> GetByEmployeeId(int id) =>
            await _context.Invoices.Where(i => _context.Customers.Any(c => c.Id == i.CustomerId && c.SupportRepId == 5)).AsNoTrackingWithIdentityResolution().ToListAsync();

        public async Task<List<Invoice>> GetByCustomerId(int id) =>
            await _context.Invoices.Where(i => i.CustomerId == id).AsNoTrackingWithIdentityResolution().ToListAsync();
    }
}
```

FILE: MediaTypeRepository.cs
```csharp
using System.Collections.Generic;
using System.Threading.Tasks;
using Chinook.DataEF;
using Chinook.Domain.Repositories;
using Chinook.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Chinook.DataEFCore.Repositories
{
    public class MediaTypeRepository : IMediaTypeRepository
    {
        private readonly ChinookContext _context;

        public MediaTypeRepository(ChinookContext context)
        {
            _context = context;
        }

        public void Dispose() => _context.Dispose();

        public async Task<List<MediaType>> GetAll() =>
            await _context.MediaTypes.AsNoTrackingWithIdentityResolution().ToListAsync();

        public async Task<MediaType> GetById(int id) =>
            await _context.MediaTypes.FindAsync(id);
    }
}
```

FILE: PlaylistRepository.cs
```csharp
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Chinook.DataEF;
using Chinook.Domain.Repositories;
using Chinook.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Chinook.DataEFCore.Repositories
{
    public class PlaylistRepository : IPlaylistRepository
    {
        private readonly ChinookContext _context;

        public PlaylistRepository(ChinookContext context)
        {
            _context = context;
        }

        public void Dispose() => _context.Dispose();

        public async Task<List<Playlist>> GetAll() =>
            await _context.Playlists.AsNoTrackingWithIdentityResolution().ToListAsync();

        public async Task<Playlist> GetById(int id) =>
            await _context.Playlists.FindAsync(id);

        public async Task<List<Playlist>> GetByTrackId(int id)
        {
            return await _context.Playlists
                .Where(c => c.PlaylistTracks.Any(o => o.TrackId == id))
                .AsNoTrackingWithIdentityResolution().ToListAsync();
        }
    }
}
```

FILE: TrackRepository.cs
```csharp
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Chinook.DataEF;
using Chinook.Domain.Repositories;
using Chinook.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Chinook.DataEFCore.Repositories
{
    public class TrackRepository : ITrackRepository
    {
        private readonly ChinookContext _context;

        public TrackRepository(ChinookContext context)
        {
            _context = context;
        }

        public void Dispose() => _context.Dispose();

        public async Task<List<Track>> GetAll() =>
            await _context.Tracks.AsNoTrackingWithIdentityResolution().ToListAsync();

        public async Task<Track> GetById(int id) =>
            await _context.Tracks.FindAsync(id);

        public async Task<List<Track>> GetByAlbumId(int id) =>
            await _context.Tracks.Where(a => a.AlbumId == id).AsNoTrackingWithIdentityResolution().ToListAsync();

        public async Task<List<Track>> GetByGenreId(int id) =>
            await _context.Tracks.Where(a => a.GenreId == id).AsNoTrackingWithIdentityResolution().ToListAsync();

        public async Task<List<Track>> GetByMediaTypeId(int id) =>
            await _context.Tracks.Where(a => a.MediaTypeId == id).AsNoTrackingWithIdentityResolution().ToListAsync();

        public async Task<List<Track>> GetByPlaylistId(int id) =>
            await _context.Tracks.Where(t => _context.PlaylistTracks.Any(p => p.TrackId == t.Id && p.PlaylistId == id)).AsNoTrackingWithIdentityResolution().ToListAsync();

        public async Task<List<Track>> GetByArtistId(int id) =>
            await _context.Tracks.Where(t => _context.Albums.Any(a => a.Id == t.AlbumId && a.ArtistId == 5)).AsNoTrackingWithIdentityResolution().ToListAsync();

        public async Task<List<Track>> GetByInvoiceId(int id) => await _context.Tracks
            .Where(c => c.InvoiceLines.Any(o => o.InvoiceId == id))
            .AsNoTrackingWithIdentityResolution().ToListAsync();
    }
}
```

## The form of the answer

The whole reply is the document below and nothing else - it begins with the first `FILE:` line and ends with the closing fence of the report; a reader takes every character outside the blocks as a breach of the form. Write every file of the translation into the reply itself: no attachment, no file to download, no canvas or artifact panel. For each file write one line

FILE: <file name> | <role>

and directly below it one fenced code block with the whole content of the file. The roles are `CSharpEntity`, `XML`, `CSharpQuery`, `HqlQuery`, `CSharpLinqQuery` and `SqlQuery`. Nothing outside these blocks is read as code.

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

In the report, name the model you are. List every tool you or your interface used, every source you consulted and every piece of context your interface supplied beyond this message - a memory, a saved fact about the user, a custom instruction, a project, a file -, and leave all three lists empty if there were none. List the assumptions you made.
````

## The answer that was given

````markdown
FILE: Album.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace Chinook.Domain.Entities;

public class Album
{
    public virtual int Id { get; set; }
    public virtual string Title { get; set; } = null!;
    public virtual int ArtistId { get; set; }
    public virtual Artist Artist { get; set; } = null!;
    public virtual ICollection<Track> Tracks { get; set; } = new HashSet<Track>();
}
```
FILE: Artist.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace Chinook.Domain.Entities;

public class Artist
{
    public virtual int Id { get; set; }
    public virtual string? Name { get; set; }
    public virtual ICollection<Album> Albums { get; set; } = new HashSet<Album>();
}
```
FILE: Customer.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace Chinook.Domain.Entities;

public class Customer
{
    public virtual int Id { get; set; }
    public virtual string FirstName { get; set; } = null!;
    public virtual string LastName { get; set; } = null!;
    public virtual string? Company { get; set; }
    public virtual string? Address { get; set; }
    public virtual string? City { get; set; }
    public virtual string? State { get; set; }
    public virtual string? Country { get; set; }
    public virtual string? PostalCode { get; set; }
    public virtual string? Phone { get; set; }
    public virtual string? Fax { get; set; }
    public virtual string Email { get; set; } = null!;
    public virtual int? SupportRepId { get; set; }
    public virtual Employee SupportRep { get; set; } = null!;
    public virtual ICollection<Invoice> Invoices { get; set; } = new HashSet<Invoice>();
}
```
FILE: Employee.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

namespace Chinook.Domain.Entities;

public class Employee
{
    public virtual int Id { get; set; }
    public virtual string LastName { get; set; } = null!;
    public virtual string FirstName { get; set; } = null!;
    public virtual string? Title { get; set; }
    public virtual int? ReportsTo { get; set; }
    public virtual DateTime? BirthDate { get; set; }
    public virtual DateTime? HireDate { get; set; }
    public virtual string? Address { get; set; }
    public virtual string? City { get; set; }
    public virtual string? State { get; set; }
    public virtual string? Country { get; set; }
    public virtual string? PostalCode { get; set; }
    public virtual string? Phone { get; set; }
    public virtual string? Fax { get; set; }
    public virtual string? Email { get; set; }
    public virtual Employee ReportsToNavigation { get; set; } = null!;
    public virtual ICollection<Customer> Customers { get; set; } = new HashSet<Customer>();
    public virtual ICollection<Employee> InverseReportsToNavigation { get; set; } = new HashSet<Employee>();
}
```
FILE: Genre.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace Chinook.Domain.Entities;

public class Genre
{
    public virtual int Id { get; set; }
    public virtual string? Name { get; set; }
    public virtual ICollection<Track> Tracks { get; set; } = new HashSet<Track>();
}
```
FILE: Invoice.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

namespace Chinook.Domain.Entities;

public class Invoice
{
    public virtual int Id { get; set; }
    public virtual int CustomerId { get; set; }
    public virtual DateTime InvoiceDate { get; set; }
    public virtual string? BillingAddress { get; set; }
    public virtual string? BillingCity { get; set; }
    public virtual string? BillingState { get; set; }
    public virtual string? BillingCountry { get; set; }
    public virtual string? BillingPostalCode { get; set; }
    public virtual decimal Total { get; set; }
    public virtual Customer Customer { get; set; } = null!;
    public virtual ICollection<InvoiceLine> InvoiceLines { get; set; } = new HashSet<InvoiceLine>();
}
```
FILE: InvoiceLine.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

public class InvoiceLine
{
    public virtual int Id { get; set; }
    public virtual int InvoiceId { get; set; }
    public virtual int TrackId { get; set; }
    public virtual decimal UnitPrice { get; set; }
    public virtual int Quantity { get; set; }
    public virtual Invoice Invoice { get; set; } = null!;
    public virtual Track Track { get; set; } = null!;
}
```
FILE: MediaType.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace Chinook.Domain.Entities;

public class MediaType
{
    public virtual int Id { get; set; }
    public virtual string? Name { get; set; }
    public virtual ICollection<Track> Tracks { get; set; } = new HashSet<Track>();
}
```
FILE: Playlist.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace Chinook.Domain.Entities;

public class Playlist
{
    public virtual int Id { get; set; }
    public virtual string? Name { get; set; }
    public virtual ICollection<PlaylistTrack> PlaylistTracks { get; set; } = new HashSet<PlaylistTrack>();
}
```
FILE: PlaylistTrack.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

public class PlaylistTrack
{
    public virtual int PlaylistId { get; set; }
    public virtual int TrackId { get; set; }
    public virtual Playlist Playlist { get; set; } = null!;
    public virtual Track Track { get; set; } = null!;
}
```
FILE: Track.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace Chinook.Domain.Entities;

public class Track
{
    public virtual int Id { get; set; }
    public virtual string Name { get; set; } = null!;
    public virtual int? AlbumId { get; set; }
    public virtual int MediaTypeId { get; set; }
    public virtual int? GenreId { get; set; }
    public virtual string? Composer { get; set; }
    public virtual int Milliseconds { get; set; }
    public virtual int? Bytes { get; set; }
    public virtual decimal UnitPrice { get; set; }
    public virtual Album? Album { get; set; }
    public virtual Genre? Genre { get; set; }
    public virtual MediaType? MediaType { get; set; }
    public virtual ICollection<InvoiceLine> InvoiceLines { get; set; } = new HashSet<InvoiceLine>();
    public virtual ICollection<PlaylistTrack> PlaylistTracks { get; set; } = new HashSet<PlaylistTrack>();
}
```
FILE: Album.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Chinook.Domain.Entities.Album" table="Album" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Title" column="Title" type="String" length="160" not-null="true" />
    <property name="ArtistId" column="ArtistId" type="Int32" not-null="true" />
    <many-to-one name="Artist" class="Chinook.Domain.Entities.Artist" column="ArtistId" insert="false" update="false" />
    <bag name="Tracks" inverse="true" lazy="true">
      <key column="AlbumId" />
      <one-to-many class="Chinook.Domain.Entities.Track" />
    </bag>
  </class>
</hibernate-mapping>
```
FILE: Artist.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Chinook.Domain.Entities.Artist" table="Artist" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="120" />
    <bag name="Albums" inverse="true" lazy="true">
      <key column="ArtistId" />
      <one-to-many class="Chinook.Domain.Entities.Album" />
    </bag>
  </class>
</hibernate-mapping>
```
FILE: Customer.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Chinook.Domain.Entities.Customer" table="Customer" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="FirstName" column="FirstName" type="String" length="40" not-null="true" />
    <property name="LastName" column="LastName" type="String" length="20" not-null="true" />
    <property name="Company" column="Company" type="String" length="80" />
    <property name="Address" column="Address" type="String" length="70" />
    <property name="City" column="City" type="String" length="40" />
    <property name="State" column="State" type="String" length="40" />
    <property name="Country" column="Country" type="String" length="40" />
    <property name="PostalCode" column="PostalCode" type="String" length="10" />
    <property name="Phone" column="Phone" type="String" length="24" />
    <property name="Fax" column="Fax" type="String" length="24" />
    <property name="Email" column="Email" type="String" length="60" not-null="true" />
    <property name="SupportRepId" column="SupportRepId" type="Int32" />
    <many-to-one name="SupportRep" class="Chinook.Domain.Entities.Employee" column="SupportRepId" insert="false" update="false" />
    <bag name="Invoices" inverse="true" lazy="true">
      <key column="CustomerId" />
      <one-to-many class="Chinook.Domain.Entities.Invoice" />
    </bag>
  </class>
</hibernate-mapping>
```
FILE: Employee.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Chinook.Domain.Entities.Employee" table="Employee" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="LastName" column="LastName" type="String" length="20" not-null="true" />
    <property name="FirstName" column="FirstName" type="String" length="20" not-null="true" />
    <property name="Title" column="Title" type="String" length="30" />
    <property name="ReportsTo" column="ReportsTo" type="Int32" />
    <property name="BirthDate" column="BirthDate" type="DateTime" />
    <property name="HireDate" column="HireDate" type="DateTime" />
    <property name="Address" column="Address" type="String" length="70" />
    <property name="City" column="City" type="String" length="40" />
    <property name="State" column="State" type="String" length="40" />
    <property name="Country" column="Country" type="String" length="40" />
    <property name="PostalCode" column="PostalCode" type="String" length="10" />
    <property name="Phone" column="Phone" type="String" length="24" />
    <property name="Fax" column="Fax" type="String" length="24" />
    <property name="Email" column="Email" type="String" length="60" />
    <many-to-one name="ReportsToNavigation" class="Chinook.Domain.Entities.Employee" column="ReportsTo" insert="false" update="false" />
    <bag name="Customers" inverse="true" lazy="true">
      <key column="SupportRepId" />
      <one-to-many class="Chinook.Domain.Entities.Customer" />
    </bag>
    <bag name="InverseReportsToNavigation" inverse="true" lazy="true">
      <key column="ReportsTo" />
      <one-to-many class="Chinook.Domain.Entities.Employee" />
    </bag>
  </class>
</hibernate-mapping>
```
FILE: Genre.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Chinook.Domain.Entities.Genre" table="Genre" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="120" />
    <bag name="Tracks" inverse="true" lazy="true">
      <key column="GenreId" />
      <one-to-many class="Chinook.Domain.Entities.Track" />
    </bag>
  </class>
</hibernate-mapping>
```
FILE: Invoice.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Chinook.Domain.Entities.Invoice" table="Invoice" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="CustomerId" column="CustomerId" type="Int32" not-null="true" />
    <property name="InvoiceDate" column="InvoiceDate" type="DateTime" not-null="true" />
    <property name="BillingAddress" column="BillingAddress" type="String" length="70" />
    <property name="BillingCity" column="BillingCity" type="String" length="40" />
    <property name="BillingState" column="BillingState" type="String" length="40" />
    <property name="BillingCountry" column="BillingCountry" type="String" length="40" />
    <property name="BillingPostalCode" column="BillingPostalCode" type="String" length="10" />
    <property name="Total" column="Total" type="Decimal" precision="10" scale="2" not-null="true" />
    <many-to-one name="Customer" class="Chinook.Domain.Entities.Customer" column="CustomerId" insert="false" update="false" />
    <bag name="InvoiceLines" inverse="true" lazy="true">
      <key column="InvoiceId" />
      <one-to-many class="Chinook.Domain.Entities.InvoiceLine" />
    </bag>
  </class>
</hibernate-mapping>
```
FILE: InvoiceLine.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Chinook.Domain.Entities.InvoiceLine" table="InvoiceLine" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="InvoiceId" column="InvoiceId" type="Int32" not-null="true" />
    <property name="TrackId" column="TrackId" type="Int32" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" precision="10" scale="2" not-null="true" />
    <property name="Quantity" column="Quantity" type="Int32" not-null="true" />
    <many-to-one name="Invoice" class="Chinook.Domain.Entities.Invoice" column="InvoiceId" insert="false" update="false" />
    <many-to-one name="Track" class="Chinook.Domain.Entities.Track" column="TrackId" insert="false" update="false" />
  </class>
</hibernate-mapping>
```
FILE: MediaType.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Chinook.Domain.Entities.MediaType" table="MediaType" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="120" />
    <bag name="Tracks" inverse="true" lazy="true">
      <key column="MediaTypeId" />
      <one-to-many class="Chinook.Domain.Entities.Track" />
    </bag>
  </class>
</hibernate-mapping>
```
FILE: Playlist.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Chinook.Domain.Entities.Playlist" table="Playlist" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="120" />
    <bag name="PlaylistTracks" inverse="true" lazy="true">
      <key column="PlaylistId" />
      <one-to-many class="Chinook.Domain.Entities.PlaylistTrack" />
    </bag>
  </class>
</hibernate-mapping>
```
FILE: PlaylistTrack.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Chinook.Domain.Entities.PlaylistTrack" table="PlaylistTrack" schema="{{schema}}">
    <composite-id>
      <key-property name="PlaylistId" column="PlaylistId" type="Int32" />
      <key-property name="TrackId" column="TrackId" type="Int32" />
    </composite-id>
    <many-to-one name="Playlist" class="Chinook.Domain.Entities.Playlist" column="PlaylistId" insert="false" update="false" />
    <many-to-one name="Track" class="Chinook.Domain.Entities.Track" column="TrackId" insert="false" update="false" />
  </class>
</hibernate-mapping>
```
FILE: Track.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Chinook.Domain.Entities.Track" table="Track" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="200" not-null="true" />
    <property name="AlbumId" column="AlbumId" type="Int32" />
    <property name="MediaTypeId" column="MediaTypeId" type="Int32" not-null="true" />
    <property name="GenreId" column="GenreId" type="Int32" />
    <property name="Composer" column="Composer" type="String" length="220" />
    <property name="Milliseconds" column="Milliseconds" type="Int32" not-null="true" />
    <property name="Bytes" column="Bytes" type="Int32" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" precision="10" scale="2" not-null="true" />
    <many-to-one name="Album" class="Chinook.Domain.Entities.Album" column="AlbumId" insert="false" update="false" />
    <many-to-one name="Genre" class="Chinook.Domain.Entities.Genre" column="GenreId" insert="false" update="false" />
    <many-to-one name="MediaType" class="Chinook.Domain.Entities.MediaType" column="MediaTypeId" insert="false" update="false" />
    <bag name="InvoiceLines" inverse="true" lazy="true">
      <key column="TrackId" />
      <one-to-many class="Chinook.Domain.Entities.InvoiceLine" />
    </bag>
    <bag name="PlaylistTracks" inverse="true" lazy="true">
      <key column="TrackId" />
      <one-to-many class="Chinook.Domain.Entities.PlaylistTrack" />
    </bag>
  </class>
</hibernate-mapping>
```
FILE: AlbumRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Album";
        return session.CreateQuery(hql);
    }
}
```
FILE: AlbumRepository_GetAll.hql | HqlQuery
```
from Album
```
FILE: AlbumRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumRepository_GetById
{
    public static IQuery GetById(ISession session, int? id)
    {
        const string hql = "from Album a where a.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```
FILE: AlbumRepository_GetById.hql | HqlQuery
```
from Album a where a.Id = :id
```
FILE: AlbumRepository_GetByArtistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumRepository_GetByArtistId
{
    public static IQuery GetByArtistId(ISession session, int id)
    {
        const string hql = "from Album a where a.ArtistId = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```
FILE: AlbumRepository_GetByArtistId.hql | HqlQuery
```
from Album a where a.ArtistId = :id
```
FILE: ArtistRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class ArtistRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Artist";
        return session.CreateQuery(hql);
    }
}
```
FILE: ArtistRepository_GetAll.hql | HqlQuery
```
from Artist
```
FILE: ArtistRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class ArtistRepository_GetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Artist a where a.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```
FILE: ArtistRepository_GetById.hql | HqlQuery
```
from Artist a where a.Id = :id
```
FILE: CustomerRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Customer";
        return session.CreateQuery(hql);
    }
}
```
FILE: CustomerRepository_GetAll.hql | HqlQuery
```
from Customer
```
FILE: CustomerRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerRepository_GetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Customer c where c.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```
FILE: CustomerRepository_GetById.hql | HqlQuery
```
from Customer c where c.Id = :id
```
FILE: CustomerRepository_GetBySupportRepId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerRepository_GetBySupportRepId
{
    public static IQuery GetBySupportRepId(ISession session, int id)
    {
        const string hql = "from Customer c where c.SupportRepId = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```
FILE: CustomerRepository_GetBySupportRepId.hql | HqlQuery
```
from Customer c where c.SupportRepId = :id
```
FILE: EmployeeRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Employee";
        return session.CreateQuery(hql);
    }
}
```
FILE: EmployeeRepository_GetAll.hql | HqlQuery
```
from Employee
```
FILE: EmployeeRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeRepository_GetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Employee e where e.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```
FILE: EmployeeRepository_GetById.hql | HqlQuery
```
from Employee e where e.Id = :id
```
FILE: EmployeeRepository_GetReportsTo.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeRepository_GetReportsTo
{
    public static IQuery GetReportsTo(ISession session, int id)
    {
        const string hql = "from Employee e where e.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```
FILE: EmployeeRepository_GetReportsTo.hql | HqlQuery
```
from Employee e where e.Id = :id
```
FILE: EmployeeRepository_GetDirectReports.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeRepository_GetDirectReports
{
    public static IQuery GetDirectReports(ISession session, int id)
    {
        const string hql = "from Employee e where e.ReportsTo = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```
FILE: EmployeeRepository_GetDirectReports.hql | HqlQuery
```
from Employee e where e.ReportsTo = :id
```
FILE: GenreRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class GenreRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Genre";
        return session.CreateQuery(hql);
    }
}
```
FILE: GenreRepository_GetAll.hql | HqlQuery
```
from Genre
```
FILE: GenreRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class GenreRepository_GetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Genre g where g.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```
FILE: GenreRepository_GetById.hql | HqlQuery
```
from Genre g where g.Id = :id
```
FILE: InvoiceLineRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from InvoiceLine";
        return session.CreateQuery(hql);
    }
}
```
FILE: InvoiceLineRepository_GetAll.hql | HqlQuery
```
from InvoiceLine
```
FILE: InvoiceLineRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepository_GetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from InvoiceLine il where il.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```
FILE: InvoiceLineRepository_GetById.hql | HqlQuery
```
from InvoiceLine il where il.Id = :id
```
FILE: InvoiceLineRepository_GetByInvoiceId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepository_GetByInvoiceId
{
    public static IQuery GetByInvoiceId(ISession session, int id)
    {
        const string hql = "from InvoiceLine il where il.InvoiceId = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```
FILE: InvoiceLineRepository_GetByInvoiceId.hql | HqlQuery
```
from InvoiceLine il where il.InvoiceId = :id
```
FILE: InvoiceLineRepository_GetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepository_GetByTrackId
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        const string hql = "from InvoiceLine il where il.TrackId = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```
FILE: InvoiceLineRepository_GetByTrackId.hql | HqlQuery
```
from InvoiceLine il where il.TrackId = :id
```
FILE: InvoiceRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Invoice";
        return session.CreateQuery(hql);
    }
}
```
FILE: InvoiceRepository_GetAll.hql | HqlQuery
```
from Invoice
```
FILE: InvoiceRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceRepository_GetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Invoice i where i.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```
FILE: InvoiceRepository_GetById.hql | HqlQuery
```
from Invoice i where i.Id = :id
```
FILE: InvoiceRepository_GetByEmployeeId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceRepository_GetByEmployeeId
{
    public static IQuery GetByEmployeeId(ISession session, int id)
    {
        const string hql = "from Invoice i where i.CustomerId in (select c.Id from Customer c where c.SupportRepId = 5)";
        return session.CreateQuery(hql);
    }
}
```
FILE: InvoiceRepository_GetByEmployeeId.hql | HqlQuery
```
from Invoice i where i.CustomerId in (select c.Id from Customer c where c.SupportRepId = 5)
```
FILE: InvoiceRepository_GetByCustomerId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceRepository_GetByCustomerId
{
    public static IQuery GetByCustomerId(ISession session, int id)
    {
        const string hql = "from Invoice i where i.CustomerId = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```
FILE: InvoiceRepository_GetByCustomerId.hql | HqlQuery
```
from Invoice i where i.CustomerId = :id
```
FILE: MediaTypeRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from MediaType";
        return session.CreateQuery(hql);
    }
}
```
FILE: MediaTypeRepository_GetAll.hql | HqlQuery
```
from MediaType
```
FILE: MediaTypeRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepository_GetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from MediaType m where m.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```
FILE: MediaTypeRepository_GetById.hql | HqlQuery
```
from MediaType m where m.Id = :id
```
FILE: PlaylistRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Playlist";
        return session.CreateQuery(hql);
    }
}
```
FILE: PlaylistRepository_GetAll.hql | HqlQuery
```
from Playlist
```
FILE: PlaylistRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistRepository_GetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Playlist p where p.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```
FILE: PlaylistRepository_GetById.hql | HqlQuery
```
from Playlist p where p.Id = :id
```
FILE: PlaylistRepository_GetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistRepository_GetByTrackId
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        const string hql = "from Playlist p where p.Id in (select pt.PlaylistId from PlaylistTrack pt where pt.TrackId = :id)";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```
FILE: PlaylistRepository_GetByTrackId.hql | HqlQuery
```
from Playlist p where p.Id in (select pt.PlaylistId from PlaylistTrack pt where pt.TrackId = :id)
```
FILE: TrackRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Track";
        return session.CreateQuery(hql);
    }
}
```
FILE: TrackRepository_GetAll.hql | HqlQuery
```
from Track
```
FILE: TrackRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Track t where t.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```
FILE: TrackRepository_GetById.hql | HqlQuery
```
from Track t where t.Id = :id
```
FILE: TrackRepository_GetByAlbumId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByAlbumId
{
    public static IQuery GetByAlbumId(ISession session, int id)
    {
        const string hql = "from Track t where t.AlbumId = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```
FILE: TrackRepository_GetByAlbumId.hql | HqlQuery
```
from Track t where t.AlbumId = :id
```
FILE: TrackRepository_GetByGenreId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByGenreId
{
    public static IQuery GetByGenreId(ISession session, int id)
    {
        const string hql = "from Track t where t.GenreId = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```
FILE: TrackRepository_GetByGenreId.hql | HqlQuery
```
from Track t where t.GenreId = :id
```
FILE: TrackRepository_GetByMediaTypeId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByMediaTypeId
{
    public static IQuery GetByMediaTypeId(ISession session, int id)
    {
        const string hql = "from Track t where t.MediaTypeId = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```
FILE: TrackRepository_GetByMediaTypeId.hql | HqlQuery
```
from Track t where t.MediaTypeId = :id
```
FILE: TrackRepository_GetByPlaylistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByPlaylistId
{
    public static IQuery GetByPlaylistId(ISession session, int id)
    {
        const string hql = "from Track t where t.Id in (select pt.TrackId from PlaylistTrack pt where pt.PlaylistId = :id)";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```
FILE: TrackRepository_GetByPlaylistId.hql | HqlQuery
```
from Track t where t.Id in (select pt.TrackId from PlaylistTrack pt where pt.PlaylistId = :id)
```
FILE: TrackRepository_GetByArtistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByArtistId
{
    public static IQuery GetByArtistId(ISession session, int id)
    {
        const string hql = "from Track t where t.AlbumId in (select a.Id from Album a where a.ArtistId = 5)";
        return session.CreateQuery(hql);
    }
}
```
FILE: TrackRepository_GetByArtistId.hql | HqlQuery
```
from Track t where t.AlbumId in (select a.Id from Album a where a.ArtistId = 5)
```
FILE: TrackRepository_GetByInvoiceId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByInvoiceId
{
    public static IQuery GetByInvoiceId(ISession session, int id)
    {
        const string hql = "from Track t where t.Id in (select il.TrackId from InvoiceLine il where il.InvoiceId = :id)";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```
FILE: TrackRepository_GetByInvoiceId.hql | HqlQuery
```
from Track t where t.Id in (select il.TrackId from InvoiceLine il where il.InvoiceId = :id)
```
REPORT:
```json
{
  "model": "OpenAI ChatGPT (GPT-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The placeholder {{schema}} is written verbatim in every NHibernate table mapping, as required.",
    "Repository query methods become one query file each; because several repositories have methods with the same name, file names and static class names are prefixed with the repository name while the source method names and parameter names remain unchanged.",
    "FindAsync calls are translated to HQL queries by primary key, returning an IQuery as required by the answer format.",
    "The hard-coded SupportRepId value 5 in InvoiceRepository.GetByEmployeeId and the hard-coded ArtistId value 5 in TrackRepository.GetByArtistId are preserved, even though the corresponding id parameter is unused.",
    "Nullable reference annotations and collection initializers are retained where they do not conflict with NHibernate mapping; NHibernate collection properties use bag mappings over ICollection<T>."
  ]
}
```
````

## What the check found

The check compiled the files of that answer against the target framework of the task, let the framework accept the mapping, ran every query over test data and compared its rows with the rows the source query returns over the same data. It never shows the expected rows.

The check gave the verdict `not accepted` and reached level 2 of 3 (0 unreadable, 1 every file read, 2 compiled, 3 the framework accepted the mapping and built the queries).

Errors of the compiler and the framework:
- building the session factory: MappingException: Could not compile the mapping document: (string) ---> MappingException: composite-id class must override Equals(): Chinook.Domain.Entities.PlaylistTrack

Queries: none is run for this task; the check ends when the framework accepts the mapping.

## What to answer

Write the whole answer again, in the form the task gives: every file of the translation, each one whole, then the report - also the files that stay as they were, and no list of changes. Nothing before the first `FILE:` line and nothing after the report. This is the last answer: there will be no further check and no follow-up message.
