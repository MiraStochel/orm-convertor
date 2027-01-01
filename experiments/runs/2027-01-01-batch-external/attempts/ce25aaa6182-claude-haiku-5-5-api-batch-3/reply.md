FILE: Album.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Chinook.Domain.Entities;

[Table("Album", Schema = "{{schema}}")]
public class Album
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int ArtistId { get; set; }
}
```

FILE: Artist.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Chinook.Domain.Entities;

[Table("Artist", Schema = "{{schema}}")]
public class Artist
{
    public int Id { get; set; }
    public string? Name { get; set; }
}
```

FILE: Customer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Chinook.Domain.Entities;

[Table("Customer", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Chinook.Domain.Entities;

[Table("Employee", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Chinook.Domain.Entities;

[Table("Genre", Schema = "{{schema}}")]
public class Genre
{
    public int Id { get; set; }
    public string? Name { get; set; }
}
```

FILE: Invoice.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Chinook.Domain.Entities;

[Table("Invoice", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Chinook.Domain.Entities;

[Table("InvoiceLine", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Chinook.Domain.Entities;

[Table("MediaType", Schema = "{{schema}}")]
public class MediaType
{
    public int Id { get; set; }
    public string? Name { get; set; }
}
```

FILE: Playlist.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Chinook.Domain.Entities;

[Table("Playlist", Schema = "{{schema}}")]
public class Playlist
{
    public int Id { get; set; }
    public string? Name { get; set; }
}
```

FILE: PlaylistTrack.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Chinook.Domain.Entities;

[Table("PlaylistTrack", Schema = "{{schema}}")]
public class PlaylistTrack
{
    public int PlaylistId { get; set; }
    public int TrackId { get; set; }
}
```

FILE: Track.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Chinook.Domain.Entities;

[Table("Track", Schema = "{{schema}}")]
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

public static class AlbumGetAllQuery
{
    private const string Sql = """
        SELECT [Id], [Title], [ArtistId]
        FROM [{{schema}}].[Album]
        """;

    public static List<Album> GetAll(IDbConnection connection) =>
        connection.Query<Album>(Sql).ToList();
}
```

FILE: AlbumGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class AlbumGetByIdQuery
{
    private const string Sql = """
        SELECT [Id], [Title], [ArtistId]
        FROM [{{schema}}].[Album]
        WHERE [Id] = @id
        """;

    public static List<Album> GetById(IDbConnection connection, int? id) =>
        connection.Query<Album>(Sql, new { id }).ToList();
}
```

FILE: AlbumGetByArtistId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class AlbumGetByArtistIdQuery
{
    private const string Sql = """
        SELECT [Id], [Title], [ArtistId]
        FROM [{{schema}}].[Album]
        WHERE [ArtistId] = @id
        """;

    public static List<Album> GetByArtistId(IDbConnection connection, int id) =>
        connection.Query<Album>(Sql, new { id }).ToList();
}
```

FILE: ArtistGetAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class ArtistGetAllQuery
{
    private const string Sql = """
        SELECT [Id], [Name]
        FROM [{{schema}}].[Artist]
        """;

    public static List<Artist> GetAll(IDbConnection connection) =>
        connection.Query<Artist>(Sql).ToList();
}
```

FILE: ArtistGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class ArtistGetByIdQuery
{
    private const string Sql = """
        SELECT [Id], [Name]
        FROM [{{schema}}].[Artist]
        WHERE [Id] = @id
        """;

    public static List<Artist> GetById(IDbConnection connection, int id) =>
        connection.Query<Artist>(Sql, new { id }).ToList();
}
```

FILE: CustomerGetAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class CustomerGetAllQuery
{
    private const string Sql = """
        SELECT [Id], [FirstName], [LastName], [Company], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email], [SupportRepId]
        FROM [{{schema}}].[Customer]
        """;

    public static List<Customer> GetAll(IDbConnection connection) =>
        connection.Query<Customer>(Sql).ToList();
}
```

FILE: CustomerGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class CustomerGetByIdQuery
{
    private const string Sql = """
        SELECT [Id], [FirstName], [LastName], [Company], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email], [SupportRepId]
        FROM [{{schema}}].[Customer]
        WHERE [Id] = @id
        """;

    public static List<Customer> GetById(IDbConnection connection, int id) =>
        connection.Query<Customer>(Sql, new { id }).ToList();
}
```

FILE: CustomerGetBySupportRepId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class CustomerGetBySupportRepIdQuery
{
    private const string Sql = """
        SELECT [Id], [FirstName], [LastName], [Company], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email], [SupportRepId]
        FROM [{{schema}}].[Customer]
        WHERE [SupportRepId] = @id
        """;

    public static List<Customer> GetBySupportRepId(IDbConnection connection, int id) =>
        connection.Query<Customer>(Sql, new { id }).ToList();
}
```

FILE: EmployeeGetAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class EmployeeGetAllQuery
{
    private const string Sql = """
        SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email]
        FROM [{{schema}}].[Employee]
        """;

    public static List<Employee> GetAll(IDbConnection connection) =>
        connection.Query<Employee>(Sql).ToList();
}
```

FILE: EmployeeGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class EmployeeGetByIdQuery
{
    private const string Sql = """
        SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email]
        FROM [{{schema}}].[Employee]
        WHERE [Id] = @id
        """;

    public static List<Employee> GetById(IDbConnection connection, int id) =>
        connection.Query<Employee>(Sql, new { id }).ToList();
}
```

FILE: EmployeeGetReportsTo.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class EmployeeGetReportsToQuery
{
    private const string Sql = """
        SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email]
        FROM [{{schema}}].[Employee]
        WHERE [Id] = @id
        """;

    public static List<Employee> GetReportsTo(IDbConnection connection, int id) =>
        connection.Query<Employee>(Sql, new { id }).ToList();
}
```

FILE: EmployeeGetDirectReports.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class EmployeeGetDirectReportsQuery
{
    private const string Sql = """
        SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email]
        FROM [{{schema}}].[Employee]
        WHERE [ReportsTo] = @id
        """;

    public static List<Employee> GetDirectReports(IDbConnection connection, int id) =>
        connection.Query<Employee>(Sql, new { id }).ToList();
}
```

FILE: GenreGetAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class GenreGetAllQuery
{
    private const string Sql = """
        SELECT [Id], [Name]
        FROM [{{schema}}].[Genre]
        """;

    public static List<Genre> GetAll(IDbConnection connection) =>
        connection.Query<Genre>(Sql).ToList();
}
```

FILE: GenreGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class GenreGetByIdQuery
{
    private const string Sql = """
        SELECT [Id], [Name]
        FROM [{{schema}}].[Genre]
        WHERE [Id] = @id
        """;

    public static List<Genre> GetById(IDbConnection connection, int id) =>
        connection.Query<Genre>(Sql, new { id }).ToList();
}
```

FILE: InvoiceGetAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class InvoiceGetAllQuery
{
    private const string Sql = """
        SELECT [Id], [CustomerId], [InvoiceDate], [BillingAddress], [BillingCity], [BillingState], [BillingCountry], [BillingPostalCode], [Total]
        FROM [{{schema}}].[Invoice]
        """;

    public static List<Invoice> GetAll(IDbConnection connection) =>
        connection.Query<Invoice>(Sql).ToList();
}
```

FILE: InvoiceGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class InvoiceGetByIdQuery
{
    private const string Sql = """
        SELECT [Id], [CustomerId], [InvoiceDate], [BillingAddress], [BillingCity], [BillingState], [BillingCountry], [BillingPostalCode], [Total]
        FROM [{{schema}}].[Invoice]
        WHERE [Id] = @id
        """;

    public static List<Invoice> GetById(IDbConnection connection, int id) =>
        connection.Query<Invoice>(Sql, new { id }).ToList();
}
```

FILE: InvoiceGetByEmployeeId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class InvoiceGetByEmployeeIdQuery
{
    private const string Sql = """
        SELECT [Id], [CustomerId], [InvoiceDate], [BillingAddress], [BillingCity], [BillingState], [BillingCountry], [BillingPostalCode], [Total]
        FROM [{{schema}}].[Invoice] AS i
        WHERE EXISTS (
            SELECT 1
            FROM [{{schema}}].[Customer] AS c
            WHERE c.[Id] = i.[CustomerId] AND c.[SupportRepId] = 5)
        """;

    public static List<Invoice> GetByEmployeeId(IDbConnection connection, int id) =>
        connection.Query<Invoice>(Sql, new { id }).ToList();
}
```

FILE: InvoiceGetByCustomerId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class InvoiceGetByCustomerIdQuery
{
    private const string Sql = """
        SELECT [Id], [CustomerId], [InvoiceDate], [BillingAddress], [BillingCity], [BillingState], [BillingCountry], [BillingPostalCode], [Total]
        FROM [{{schema}}].[Invoice]
        WHERE [CustomerId] = @id
        """;

    public static List<Invoice> GetByCustomerId(IDbConnection connection, int id) =>
        connection.Query<Invoice>(Sql, new { id }).ToList();
}
```

FILE: InvoiceLineGetAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetAllQuery
{
    private const string Sql = """
        SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity]
        FROM [{{schema}}].[InvoiceLine]
        """;

    public static List<InvoiceLine> GetAll(IDbConnection connection) =>
        connection.Query<InvoiceLine>(Sql).ToList();
}
```

FILE: InvoiceLineGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetByIdQuery
{
    private const string Sql = """
        SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity]
        FROM [{{schema}}].[InvoiceLine]
        WHERE [Id] = @id
        """;

    public static List<InvoiceLine> GetById(IDbConnection connection, int id) =>
        connection.Query<InvoiceLine>(Sql, new { id }).ToList();
}
```

FILE: InvoiceLineGetByInvoiceId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetByInvoiceIdQuery
{
    private const string Sql = """
        SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity]
        FROM [{{schema}}].[InvoiceLine]
        WHERE [InvoiceId] = @id
        """;

    public static List<InvoiceLine> GetByInvoiceId(IDbConnection connection, int id) =>
        connection.Query<InvoiceLine>(Sql, new { id }).ToList();
}
```

FILE: InvoiceLineGetByTrackId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetByTrackIdQuery
{
    private const string Sql = """
        SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity]
        FROM [{{schema}}].[InvoiceLine]
        WHERE [TrackId] = @id
        """;

    public static List<InvoiceLine> GetByTrackId(IDbConnection connection, int id) =>
        connection.Query<InvoiceLine>(Sql, new { id }).ToList();
}
```

FILE: MediaTypeGetAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class MediaTypeGetAllQuery
{
    private const string Sql = """
        SELECT [Id], [Name]
        FROM [{{schema}}].[MediaType]
        """;

    public static List<MediaType> GetAll(IDbConnection connection) =>
        connection.Query<MediaType>(Sql).ToList();
}
```

FILE: MediaTypeGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class MediaTypeGetByIdQuery
{
    private const string Sql = """
        SELECT [Id], [Name]
        FROM [{{schema}}].[MediaType]
        WHERE [Id] = @id
        """;

    public static List<MediaType> GetById(IDbConnection connection, int id) =>
        connection.Query<MediaType>(Sql, new { id }).ToList();
}
```

FILE: PlaylistGetAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class PlaylistGetAllQuery
{
    private const string Sql = """
        SELECT [Id], [Name]
        FROM [{{schema}}].[Playlist]
        """;

    public static List<Playlist> GetAll(IDbConnection connection) =>
        connection.Query<Playlist>(Sql).ToList();
}
```

FILE: PlaylistGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class PlaylistGetByIdQuery
{
    private const string Sql = """
        SELECT [Id], [Name]
        FROM [{{schema}}].[Playlist]
        WHERE [Id] = @id
        """;

    public static List<Playlist> GetById(IDbConnection connection, int id) =>
        connection.Query<Playlist>(Sql, new { id }).ToList();
}
```

FILE: PlaylistGetByTrackId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class PlaylistGetByTrackIdQuery
{
    private const string Sql = """
        SELECT [Id], [Name]
        FROM [{{schema}}].[Playlist] AS p
        WHERE EXISTS (
            SELECT 1
            FROM [{{schema}}].[PlaylistTrack] AS pt
            WHERE pt.[PlaylistId] = p.[Id] AND pt.[TrackId] = @id)
        """;

    public static List<Playlist> GetByTrackId(IDbConnection connection, int id) =>
        connection.Query<Playlist>(Sql, new { id }).ToList();
}
```

FILE: TrackGetAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class TrackGetAllQuery
{
    private const string Sql = """
        SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice]
        FROM [{{schema}}].[Track]
        """;

    public static List<Track> GetAll(IDbConnection connection) =>
        connection.Query<Track>(Sql).ToList();
}
```

FILE: TrackGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class TrackGetByIdQuery
{
    private const string Sql = """
        SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice]
        FROM [{{schema}}].[Track]
        WHERE [Id] = @id
        """;

    public static List<Track> GetById(IDbConnection connection, int id) =>
        connection.Query<Track>(Sql, new { id }).ToList();
}
```

FILE: TrackGetByAlbumId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class TrackGetByAlbumIdQuery
{
    private const string Sql = """
        SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice]
        FROM [{{schema}}].[Track]
        WHERE [AlbumId] = @id
        """;

    public static List<Track> GetByAlbumId(IDbConnection connection, int id) =>
        connection.Query<Track>(Sql, new { id }).ToList();
}
```

FILE: TrackGetByGenreId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class TrackGetByGenreIdQuery
{
    private const string Sql = """
        SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice]
        FROM [{{schema}}].[Track]
        WHERE [GenreId] = @id
        """;

    public static List<Track> GetByGenreId(IDbConnection connection, int id) =>
        connection.Query<Track>(Sql, new { id }).ToList();
}
```

FILE: TrackGetByMediaTypeId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class TrackGetByMediaTypeIdQuery
{
    private const string Sql = """
        SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice]
        FROM [{{schema}}].[Track]
        WHERE [MediaTypeId] = @id
        """;

    public static List<Track> GetByMediaTypeId(IDbConnection connection, int id) =>
        connection.Query<Track>(Sql, new { id }).ToList();
}
```

FILE: TrackGetByPlaylistId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class TrackGetByPlaylistIdQuery
{
    private const string Sql = """
        SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice]
        FROM [{{schema}}].[Track] AS t
        WHERE EXISTS (
            SELECT 1
            FROM [{{schema}}].[PlaylistTrack] AS pt
            WHERE pt.[TrackId] = t.[Id] AND pt.[PlaylistId] = @id)
        """;

    public static List<Track> GetByPlaylistId(IDbConnection connection, int id) =>
        connection.Query<Track>(Sql, new { id }).ToList();
}
```

FILE: TrackGetByArtistId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class TrackGetByArtistIdQuery
{
    private const string Sql = """
        SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice]
        FROM [{{schema}}].[Track] AS t
        WHERE EXISTS (
            SELECT 1
            FROM [{{schema}}].[Album] AS a
            WHERE a.[Id] = t.[AlbumId] AND a.[ArtistId] = 5)
        """;

    public static List<Track> GetByArtistId(IDbConnection connection, int id) =>
        connection.Query<Track>(Sql, new { id }).ToList();
}
```

FILE: TrackGetByInvoiceId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class TrackGetByInvoiceIdQuery
{
    private const string Sql = """
        SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice]
        FROM [{{schema}}].[Track] AS t
        WHERE EXISTS (
            SELECT 1
            FROM [{{schema}}].[InvoiceLine] AS il
            WHERE il.[TrackId] = t.[Id] AND il.[InvoiceId] = @id)
        """;

    public static List<Track> GetByInvoiceId(IDbConnection connection, int id) =>
        connection.Query<Track>(Sql, new { id }).ToList();
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity and query files keep the input namespace Chinook.Domain.Entities (file-scoped). Query files use the entity namespace as the form requires.",
    "Interfaces, ApiModel types, Convert/ConvertAsync methods, navigation properties and collection properties were dropped: they depend on types not in the input, and Dapper needs plain classes with column-named properties.",
    "Entity properties are named and typed after the columns: NOT NULL columns are non-nullable (string properties initialised to string.Empty to avoid nullable warnings), nullable columns are nullable, NUMERIC(10,2) maps to decimal, DATETIME maps to DateTime.",
    "Each entity carries a Table attribute with the schema placeholder {{schema}}; Dapper does not read it, and no table annotation was in the input.",
    "Every query returns a List of the entity type, as the method form requires. FindAsync-style lookups by primary key become WHERE [Id] = @id and return zero or one row.",
    "GetById(int? id) in AlbumRepository: a null id is assumed to yield no row (WHERE [Id] = NULL matches nothing).",
    "EmployeeRepository.GetReportsTo uses FindAsync(id) on Employees, so it returns the employee with Id = id, not the manager. The translation keeps this behaviour.",
    "InvoiceRepository.GetByEmployeeId and TrackRepository.GetByArtistId ignore their id parameter and use the hard-coded value 5 in the source; the translation keeps the literal 5 and still accepts and passes the id parameter (Dapper ignores the unused member).",
    "Any() navigation filters are translated to EXISTS subqueries: Playlist via PlaylistTrack.PlaylistId, Track via PlaylistTrack.TrackId, Track via InvoiceLine.TrackId, and Track via Album.Id = Track.AlbumId.",
    "AsNoTrackingWithIdentityResolution has no effect on rows when there are no Include calls, so the queries are plain SELECTs with the same rows.",
    "No ORDER BY is added, as in the source; the row order of the result is not guaranteed in either version.",
    "Column lists name every column of the table; Dapper maps columns to properties by name (case-insensitive, as MatchNamesWithUnderscores is false and the names match exactly).",
    "Query file names follow <Entity><Method>.cs, with class <Entity><Method>Query and method <Method>; the class name differs from the method name, as C# requires.",
    "Queries use raw string literals (C# 11 and later, valid in C# 14) and the {{schema}} placeholder inside the SQL text; the connection is used as given, with no transaction and no configuration.",
    "Query methods return query.ToList() over Dapper's IEnumerable result; System.Linq is supplied by the implicit usings, so the files do not repeat it."
  ]
}
```