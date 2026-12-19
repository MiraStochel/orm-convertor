FILE: Album.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

public class Album
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int ArtistId { get; set; }
}
```

FILE: Artist.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

public class Artist
{
    public int Id { get; set; }
    public string? Name { get; set; }
}
```

FILE: Customer.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

public class Customer
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Company { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Country { get; set; }
    public string? PostalCode { get; set; }
    public string? Phone { get; set; }
    public string? Fax { get; set; }
    public string Email { get; set; } = string.Empty;
    public int? SupportRepId { get; set; }
}
```

FILE: Employee.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

public class Employee
{
    public int Id { get; set; }
    public string LastName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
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
}
```

FILE: Genre.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

public class Genre
{
    public int Id { get; set; }
    public string? Name { get; set; }
}
```

FILE: Invoice.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

public class Invoice
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public DateTime InvoiceDate { get; set; }
    public string? BillingAddress { get; set; }
    public string? BillingCity { get; set; }
    public string? BillingState { get; set; }
    public string? BillingCountry { get; set; }
    public string? BillingPostalCode { get; set; }
    public decimal Total { get; set; }
}
```

FILE: InvoiceLine.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

public class InvoiceLine
{
    public int Id { get; set; }
    public int InvoiceId { get; set; }
    public int TrackId { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
}
```

FILE: MediaType.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

public class MediaType
{
    public int Id { get; set; }
    public string? Name { get; set; }
}
```

FILE: Playlist.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

public class Playlist
{
    public int Id { get; set; }
    public string? Name { get; set; }
}
```

FILE: PlaylistTrack.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

public class PlaylistTrack
{
    public int PlaylistId { get; set; }
    public int TrackId { get; set; }
}
```

FILE: Track.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

public class Track
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? AlbumId { get; set; }
    public int MediaTypeId { get; set; }
    public int? GenreId { get; set; }
    public string? Composer { get; set; }
    public int Milliseconds { get; set; }
    public int? Bytes { get; set; }
    public decimal UnitPrice { get; set; }
}
```

FILE: AlbumGetAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class AlbumGetAll
{
    public static List<Album> GetAll(IDbConnection connection)
    {
        const string sql = "SELECT [Id], [Title], [ArtistId] FROM [{{schema}}].[Album]";
        return connection.Query<Album>(sql).ToList();
    }
}
```

FILE: AlbumGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class AlbumGetById
{
    public static List<Album> GetById(IDbConnection connection, int? id)
    {
        const string sql = "SELECT [Id], [Title], [ArtistId] FROM [{{schema}}].[Album] WHERE [Id] = @id";
        return connection.Query<Album>(sql, new { id }).ToList();
    }
}
```

FILE: AlbumGetByArtistId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class AlbumGetByArtistId
{
    public static List<Album> GetByArtistId(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [Title], [ArtistId] FROM [{{schema}}].[Album] WHERE [ArtistId] = @id";
        return connection.Query<Album>(sql, new { id }).ToList();
    }
}
```

FILE: ArtistGetAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class ArtistGetAll
{
    public static List<Artist> GetAll(IDbConnection connection)
    {
        const string sql = "SELECT [Id], [Name] FROM [{{schema}}].[Artist]";
        return connection.Query<Artist>(sql).ToList();
    }
}
```

FILE: ArtistGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class ArtistGetById
{
    public static List<Artist> GetById(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [Name] FROM [{{schema}}].[Artist] WHERE [Id] = @id";
        return connection.Query<Artist>(sql, new { id }).ToList();
    }
}
```

FILE: CustomerGetAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class CustomerGetAll
{
    public static List<Customer> GetAll(IDbConnection connection)
    {
        const string sql = "SELECT [Id], [FirstName], [LastName], [Company], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email], [SupportRepId] FROM [{{schema}}].[Customer]";
        return connection.Query<Customer>(sql).ToList();
    }
}
```

FILE: CustomerGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class CustomerGetById
{
    public static List<Customer> GetById(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [FirstName], [LastName], [Company], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email], [SupportRepId] FROM [{{schema}}].[Customer] WHERE [Id] = @id";
        return connection.Query<Customer>(sql, new { id }).ToList();
    }
}
```

FILE: CustomerGetBySupportRepId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class CustomerGetBySupportRepId
{
    public static List<Customer> GetBySupportRepId(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [FirstName], [LastName], [Company], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email], [SupportRepId] FROM [{{schema}}].[Customer] WHERE [SupportRepId] = @id";
        return connection.Query<Customer>(sql, new { id }).ToList();
    }
}
```

FILE: EmployeeGetAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class EmployeeGetAll
{
    public static List<Employee> GetAll(IDbConnection connection)
    {
        const string sql = "SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email] FROM [{{schema}}].[Employee]";
        return connection.Query<Employee>(sql).ToList();
    }
}
```

FILE: EmployeeGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class EmployeeGetById
{
    public static List<Employee> GetById(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email] FROM [{{schema}}].[Employee] WHERE [Id] = @id";
        return connection.Query<Employee>(sql, new { id }).ToList();
    }
}
```

FILE: EmployeeGetReportsTo.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class EmployeeGetReportsTo
{
    // The source calls FindAsync(id), so the employee with this Id is returned, not the manager.
    public static List<Employee> GetReportsTo(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email] FROM [{{schema}}].[Employee] WHERE [Id] = @id";
        return connection.Query<Employee>(sql, new { id }).ToList();
    }
}
```

FILE: EmployeeGetDirectReports.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class EmployeeGetDirectReports
{
    public static List<Employee> GetDirectReports(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email] FROM [{{schema}}].[Employee] WHERE [ReportsTo] = @id";
        return connection.Query<Employee>(sql, new { id }).ToList();
    }
}
```

FILE: GenreGetAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class GenreGetAll
{
    public static List<Genre> GetAll(IDbConnection connection)
    {
        const string sql = "SELECT [Id], [Name] FROM [{{schema}}].[Genre]";
        return connection.Query<Genre>(sql).ToList();
    }
}
```

FILE: GenreGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class GenreGetById
{
    public static List<Genre> GetById(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [Name] FROM [{{schema}}].[Genre] WHERE [Id] = @id";
        return connection.Query<Genre>(sql, new { id }).ToList();
    }
}
```

FILE: InvoiceGetAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class InvoiceGetAll
{
    public static List<Invoice> GetAll(IDbConnection connection)
    {
        const string sql = "SELECT [Id], [CustomerId], [InvoiceDate], [BillingAddress], [BillingCity], [BillingState], [BillingCountry], [BillingPostalCode], [Total] FROM [{{schema}}].[Invoice]";
        return connection.Query<Invoice>(sql).ToList();
    }
}
```

FILE: InvoiceGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class InvoiceGetById
{
    public static List<Invoice> GetById(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [CustomerId], [InvoiceDate], [BillingAddress], [BillingCity], [BillingState], [BillingCountry], [BillingPostalCode], [Total] FROM [{{schema}}].[Invoice] WHERE [Id] = @id";
        return connection.Query<Invoice>(sql, new { id }).ToList();
    }
}
```

FILE: InvoiceGetByEmployeeId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class InvoiceGetByEmployeeId
{
    // The source ignores its id parameter and compares SupportRepId with the literal 5; this is kept.
    public static List<Invoice> GetByEmployeeId(IDbConnection connection, int id)
    {
        const string sql = "SELECT i.[Id], i.[CustomerId], i.[InvoiceDate], i.[BillingAddress], i.[BillingCity], i.[BillingState], i.[BillingCountry], i.[BillingPostalCode], i.[Total] FROM [{{schema}}].[Invoice] AS i WHERE EXISTS (SELECT 1 FROM [{{schema}}].[Customer] AS c WHERE c.[Id] = i.[CustomerId] AND c.[SupportRepId] = 5)";
        return connection.Query<Invoice>(sql).ToList();
    }
}
```

FILE: InvoiceGetByCustomerId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class InvoiceGetByCustomerId
{
    public static List<Invoice> GetByCustomerId(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [CustomerId], [InvoiceDate], [BillingAddress], [BillingCity], [BillingState], [BillingCountry], [BillingPostalCode], [Total] FROM [{{schema}}].[Invoice] WHERE [CustomerId] = @id";
        return connection.Query<Invoice>(sql, new { id }).ToList();
    }
}
```

FILE: InvoiceLineGetAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetAll
{
    public static List<InvoiceLine> GetAll(IDbConnection connection)
    {
        const string sql = "SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity] FROM [{{schema}}].[InvoiceLine]";
        return connection.Query<InvoiceLine>(sql).ToList();
    }
}
```

FILE: InvoiceLineGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetById
{
    public static List<InvoiceLine> GetById(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity] FROM [{{schema}}].[InvoiceLine] WHERE [Id] = @id";
        return connection.Query<InvoiceLine>(sql, new { id }).ToList();
    }
}
```

FILE: InvoiceLineGetByInvoiceId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetByInvoiceId
{
    public static List<InvoiceLine> GetByInvoiceId(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity] FROM [{{schema}}].[InvoiceLine] WHERE [InvoiceId] = @id";
        return connection.Query<InvoiceLine>(sql, new { id }).ToList();
    }
}
```

FILE: InvoiceLineGetByTrackId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetByTrackId
{
    public static List<InvoiceLine> GetByTrackId(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity] FROM [{{schema}}].[InvoiceLine] WHERE [TrackId] = @id";
        return connection.Query<InvoiceLine>(sql, new { id }).ToList();
    }
}
```

FILE: MediaTypeGetAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class MediaTypeGetAll
{
    public static List<MediaType> GetAll(IDbConnection connection)
    {
        const string sql = "SELECT [Id], [Name] FROM [{{schema}}].[MediaType]";
        return connection.Query<MediaType>(sql).ToList();
    }
}
```

FILE: MediaTypeGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class MediaTypeGetById
{
    public static List<MediaType> GetById(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [Name] FROM [{{schema}}].[MediaType] WHERE [Id] = @id";
        return connection.Query<MediaType>(sql, new { id }).ToList();
    }
}
```

FILE: PlaylistGetAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class PlaylistGetAll
{
    public static List<Playlist> GetAll(IDbConnection connection)
    {
        const string sql = "SELECT [Id], [Name] FROM [{{schema}}].[Playlist]";
        return connection.Query<Playlist>(sql).ToList();
    }
}
```

FILE: PlaylistGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class PlaylistGetById
{
    public static List<Playlist> GetById(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [Name] FROM [{{schema}}].[Playlist] WHERE [Id] = @id";
        return connection.Query<Playlist>(sql, new { id }).ToList();
    }
}
```

FILE: PlaylistGetByTrackId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class PlaylistGetByTrackId
{
    public static List<Playlist> GetByTrackId(IDbConnection connection, int id)
    {
        const string sql = "SELECT p.[Id], p.[Name] FROM [{{schema}}].[Playlist] AS p WHERE EXISTS (SELECT 1 FROM [{{schema}}].[PlaylistTrack] AS pt WHERE pt.[PlaylistId] = p.[Id] AND pt.[TrackId] = @id)";
        return connection.Query<Playlist>(sql, new { id }).ToList();
    }
}
```

FILE: TrackGetAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class TrackGetAll
{
    public static List<Track> GetAll(IDbConnection connection)
    {
        const string sql = "SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice] FROM [{{schema}}].[Track]";
        return connection.Query<Track>(sql).ToList();
    }
}
```

FILE: TrackGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class TrackGetById
{
    public static List<Track> GetById(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice] FROM [{{schema}}].[Track] WHERE [Id] = @id";
        return connection.Query<Track>(sql, new { id }).ToList();
    }
}
```

FILE: TrackGetByAlbumId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class TrackGetByAlbumId
{
    public static List<Track> GetByAlbumId(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice] FROM [{{schema}}].[Track] WHERE [AlbumId] = @id";
        return connection.Query<Track>(sql, new { id }).ToList();
    }
}
```

FILE: TrackGetByGenreId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class TrackGetByGenreId
{
    public static List<Track> GetByGenreId(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice] FROM [{{schema}}].[Track] WHERE [GenreId] = @id";
        return connection.Query<Track>(sql, new { id }).ToList();
    }
}
```

FILE: TrackGetByMediaTypeId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class TrackGetByMediaTypeId
{
    public static List<Track> GetByMediaTypeId(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice] FROM [{{schema}}].[Track] WHERE [MediaTypeId] = @id";
        return connection.Query<Track>(sql, new { id }).ToList();
    }
}
```

FILE: TrackGetByPlaylistId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class TrackGetByPlaylistId
{
    public static List<Track> GetByPlaylistId(IDbConnection connection, int id)
    {
        const string sql = "SELECT t.[Id], t.[Name], t.[AlbumId], t.[MediaTypeId], t.[GenreId], t.[Composer], t.[Milliseconds], t.[Bytes], t.[UnitPrice] FROM [{{schema}}].[Track] AS t WHERE EXISTS (SELECT 1 FROM [{{schema}}].[PlaylistTrack] AS pt WHERE pt.[TrackId] = t.[Id] AND pt.[PlaylistId] = @id)";
        return connection.Query<Track>(sql, new { id }).ToList();
    }
}
```

FILE: TrackGetByArtistId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class TrackGetByArtistId
{
    // The source ignores its id parameter and compares ArtistId with the literal 5; this is kept.
    public static List<Track> GetByArtistId(IDbConnection connection, int id)
    {
        const string sql = "SELECT t.[Id], t.[Name], t.[AlbumId], t.[MediaTypeId], t.[GenreId], t.[Composer], t.[Milliseconds], t.[Bytes], t.[UnitPrice] FROM [{{schema}}].[Track] AS t WHERE EXISTS (SELECT 1 FROM [{{schema}}].[Album] AS a WHERE a.[Id] = t.[AlbumId] AND a.[ArtistId] = 5)";
        return connection.Query<Track>(sql).ToList();
    }
}
```

FILE: TrackGetByInvoiceId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class TrackGetByInvoiceId
{
    public static List<Track> GetByInvoiceId(IDbConnection connection, int id)
    {
        const string sql = "SELECT t.[Id], t.[Name], t.[AlbumId], t.[MediaTypeId], t.[GenreId], t.[Composer], t.[Milliseconds], t.[Bytes], t.[UnitPrice] FROM [{{schema}}].[Track] AS t WHERE EXISTS (SELECT 1 FROM [{{schema}}].[InvoiceLine] AS il WHERE il.[TrackId] = t.[Id] AND il.[InvoiceId] = @id)";
        return connection.Query<Track>(sql, new { id }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The namespace Chinook.Domain.Entities of the input is kept for the entity files and for the query files; no using directives are written for the implicit usings System, System.Collections.Generic and System.Linq.",
    "Only the read methods of the repositories are translated; Add, Update, Delete, the Exists methods, the constructors and Dispose are left out, as the input already leaves them out. EmployeeRepository.GetToReports is not present in the input's read set, as the input states.",
    "ChinookContext.cs produces no file: it carries only the EF mapping (table names, indexes, constraint names, max lengths, column types, collation annotation) and the DbSets, and the spec allows no configuration or repository class. The table names are written in the SQL text with the placeholder schema; the mapping has no effect on which rows a query returns.",
    "Entity classes have only the column properties. Navigation properties, [Key], the Convert and ConvertAsync methods and the ApiModel usings are dropped, because they are not data access and Dapper does not use them.",
    "Entity property types follow the column nullability: NOT NULL columns become non-nullable C# types initialised with string.Empty for strings; nullable columns become nullable C# types (string?, int?, DateTime?). NUMERIC(10,2) becomes decimal and DATETIME becomes DateTime.",
    "Every query returns List<T> as the required signature says, also for the single-row lookups; a lookup that finds no row returns an empty list where EF's FindAsync returns null.",
    "Each query uses an explicit column list whose names match the entity properties; Dapper maps them by name.",
    "Album.GetById keeps its parameter type int? id. For a null id, EF's FindAsync would throw; Dapper sends NULL, and WHERE [Id] = NULL returns no rows. This difference is accepted.",
    "Employee.GetReportsTo keeps the source behaviour: FindAsync(id) returns the employee whose Id is id, not the manager. The SQL is WHERE [Id] = @id.",
    "Invoice.GetByEmployeeId and Track.GetByArtistId keep the literal 5 of the input's current code (the rewritten versions named in the excerpt notes). Their id parameter stays in the signature under the source name, is not used in the SQL and is not passed to Dapper. The rewritten correlated EXISTS forms are taken as equivalent to the original navigation queries: an invoice has one customer, and an album has one artist, so no row is duplicated.",
    "Playlist.GetByTrackId, Track.GetByPlaylistId and Track.GetByInvoiceId use correlated EXISTS subqueries over PlaylistTrack and InvoiceLine, which is what EF's Any translates to; the PlaylistTrack primary key (PlaylistId, TrackId) guarantees no duplicates from the join.",
    "No ORDER BY is written, as the source has none; the order of the returned rows is unspecified in both the source and the translation.",
    "AsNoTrackingWithIdentityResolution has no effect on the rows returned, since no query includes navigations; the translation simply reads the rows.",
    "The methods do not open or close the connection; the caller passes an open IDbConnection, as the spec requires.",
    "The PlaylistTrack entity is produced although no query returns it, because the input has a PlaylistTrack.cs file that must be translated.",
    "The string {{schema}} is written as the schema of every table in the SQL text, and no table is created, altered or dropped.",
    "No tools, searches, sources or outside context were used to produce this reply."
  ]
}
```