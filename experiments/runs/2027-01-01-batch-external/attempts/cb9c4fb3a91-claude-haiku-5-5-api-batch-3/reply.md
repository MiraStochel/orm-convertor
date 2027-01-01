FILE: Album.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Chinook.Domain.Entities;

[Table("Album", Schema = "{{schema}}")]
public class Album
{
    [Key] public int Id { get; set; }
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

public static class AlbumGetAll
{
    public static List<Album> GetAll(IDbConnection connection)
    {
        const string sql = """
            SELECT [Id], [Title], [ArtistId]
            FROM [{{schema}}].[Album]
            """;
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
        const string sql = """
            SELECT [Id], [Title], [ArtistId]
            FROM [{{schema}}].[Album]
            WHERE [Id] = @id
            """;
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
        const string sql = """
            SELECT [Id], [Title], [ArtistId]
            FROM [{{schema}}].[Album]
            WHERE [ArtistId] = @id
            """;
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
        const string sql = """
            SELECT [Id], [Name]
            FROM [{{schema}}].[Artist]
            """;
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
        const string sql = """
            SELECT [Id], [Name]
            FROM [{{schema}}].[Artist]
            WHERE [Id] = @id
            """;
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
        const string sql = """
            SELECT [Id], [FirstName], [LastName], [Company], [Address], [City], [State], [Country],
                   [PostalCode], [Phone], [Fax], [Email], [SupportRepId]
            FROM [{{schema}}].[Customer]
            """;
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
        const string sql = """
            SELECT [Id], [FirstName], [LastName], [Company], [Address], [City], [State], [Country],
                   [PostalCode], [Phone], [Fax], [Email], [SupportRepId]
            FROM [{{schema}}].[Customer]
            WHERE [Id] = @id
            """;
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
        const string sql = """
            SELECT [Id], [FirstName], [LastName], [Company], [Address], [City], [State], [Country],
                   [PostalCode], [Phone], [Fax], [Email], [SupportRepId]
            FROM [{{schema}}].[Customer]
            WHERE [SupportRepId] = @id
            """;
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
        const string sql = """
            SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate],
                   [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email]
            FROM [{{schema}}].[Employee]
            """;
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
        const string sql = """
            SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate],
                   [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email]
            FROM [{{schema}}].[Employee]
            WHERE [Id] = @id
            """;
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
    public static List<Employee> GetReportsTo(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate],
                   [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email]
            FROM [{{schema}}].[Employee]
            WHERE [Id] = @id
            """;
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
        const string sql = """
            SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate],
                   [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email]
            FROM [{{schema}}].[Employee]
            WHERE [ReportsTo] = @id
            """;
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
        const string sql = """
            SELECT [Id], [Name]
            FROM [{{schema}}].[Genre]
            """;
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
        const string sql = """
            SELECT [Id], [Name]
            FROM [{{schema}}].[Genre]
            WHERE [Id] = @id
            """;
        return connection.Query<Genre>(sql, new { id }).ToList();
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
        const string sql = """
            SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity]
            FROM [{{schema}}].[InvoiceLine]
            """;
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
        const string sql = """
            SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity]
            FROM [{{schema}}].[InvoiceLine]
            WHERE [Id] = @id
            """;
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
        const string sql = """
            SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity]
            FROM [{{schema}}].[InvoiceLine]
            WHERE [InvoiceId] = @id
            """;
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
        const string sql = """
            SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity]
            FROM [{{schema}}].[InvoiceLine]
            WHERE [TrackId] = @id
            """;
        return connection.Query<InvoiceLine>(sql, new { id }).ToList();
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
        const string sql = """
            SELECT [Id], [CustomerId], [InvoiceDate], [BillingAddress], [BillingCity], [BillingState],
                   [BillingCountry], [BillingPostalCode], [Total]
            FROM [{{schema}}].[Invoice]
            """;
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
        const string sql = """
            SELECT [Id], [CustomerId], [InvoiceDate], [BillingAddress], [BillingCity], [BillingState],
                   [BillingCountry], [BillingPostalCode], [Total]
            FROM [{{schema}}].[Invoice]
            WHERE [Id] = @id
            """;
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
    public static List<Invoice> GetByEmployeeId(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT i.[Id], i.[CustomerId], i.[InvoiceDate], i.[BillingAddress], i.[BillingCity],
                   i.[BillingState], i.[BillingCountry], i.[BillingPostalCode], i.[Total]
            FROM [{{schema}}].[Invoice] AS i
            WHERE EXISTS (
                SELECT 1
                FROM [{{schema}}].[Customer] AS c
                WHERE c.[Id] = i.[CustomerId] AND c.[SupportRepId] = 5)
            """;
        return connection.Query<Invoice>(sql, new { id }).ToList();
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
        const string sql = """
            SELECT [Id], [CustomerId], [InvoiceDate], [BillingAddress], [BillingCity], [BillingState],
                   [BillingCountry], [BillingPostalCode], [Total]
            FROM [{{schema}}].[Invoice]
            WHERE [CustomerId] = @id
            """;
        return connection.Query<Invoice>(sql, new { id }).ToList();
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
        const string sql = """
            SELECT [Id], [Name]
            FROM [{{schema}}].[MediaType]
            """;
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
        const string sql = """
            SELECT [Id], [Name]
            FROM [{{schema}}].[MediaType]
            WHERE [Id] = @id
            """;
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
        const string sql = """
            SELECT [Id], [Name]
            FROM [{{schema}}].[Playlist]
            """;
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
        const string sql = """
            SELECT [Id], [Name]
            FROM [{{schema}}].[Playlist]
            WHERE [Id] = @id
            """;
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
        const string sql = """
            SELECT p.[Id], p.[Name]
            FROM [{{schema}}].[Playlist] AS p
            WHERE EXISTS (
                SELECT 1
                FROM [{{schema}}].[PlaylistTrack] AS pt
                WHERE pt.[PlaylistId] = p.[Id] AND pt.[TrackId] = @id)
            """;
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
        const string sql = """
            SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice]
            FROM [{{schema}}].[Track]
            """;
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
        const string sql = """
            SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice]
            FROM [{{schema}}].[Track]
            WHERE [Id] = @id
            """;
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
        const string sql = """
            SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice]
            FROM [{{schema}}].[Track]
            WHERE [AlbumId] = @id
            """;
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
        const string sql = """
            SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice]
            FROM [{{schema}}].[Track]
            WHERE [GenreId] = @id
            """;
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
        const string sql = """
            SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice]
            FROM [{{schema}}].[Track]
            WHERE [MediaTypeId] = @id
            """;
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
        const string sql = """
            SELECT t.[Id], t.[Name], t.[AlbumId], t.[MediaTypeId], t.[GenreId], t.[Composer],
                   t.[Milliseconds], t.[Bytes], t.[UnitPrice]
            FROM [{{schema}}].[Track] AS t
            WHERE EXISTS (
                SELECT 1
                FROM [{{schema}}].[PlaylistTrack] AS p
                WHERE p.[TrackId] = t.[Id] AND p.[PlaylistId] = @id)
            """;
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
    public static List<Track> GetByArtistId(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT t.[Id], t.[Name], t.[AlbumId], t.[MediaTypeId], t.[GenreId], t.[Composer],
                   t.[Milliseconds], t.[Bytes], t.[UnitPrice]
            FROM [{{schema}}].[Track] AS t
            WHERE EXISTS (
                SELECT 1
                FROM [{{schema}}].[Album] AS a
                WHERE a.[Id] = t.[AlbumId] AND a.[ArtistId] = 5)
            """;
        return connection.Query<Track>(sql, new { id }).ToList();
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
        const string sql = """
            SELECT t.[Id], t.[Name], t.[AlbumId], t.[MediaTypeId], t.[GenreId], t.[Composer],
                   t.[Milliseconds], t.[Bytes], t.[UnitPrice]
            FROM [{{schema}}].[Track] AS t
            WHERE EXISTS (
                SELECT 1
                FROM [{{schema}}].[InvoiceLine] AS o
                WHERE o.[TrackId] = t.[Id] AND o.[InvoiceId] = @id)
            """;
        return connection.Query<Track>(sql, new { id }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic; the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The schema placeholder {{schema}} is written as the schema of every table: in the Table attribute of each entity and in every SQL text, inside square brackets.",
    "Each EF entity becomes a plain class that maps its own table through the Table attribute. Navigation properties, the ApiModels, the IConvertModel interface and the Convert methods are dropped, because they are not columns and their types are not part of this translation.",
    "Column names equal the property names, since the input sets no column mapping and EF conventions apply. Dapper matches names case-insensitively by default.",
    "Property types follow the EF configuration: a string with IsRequired is a non-nullable string and gets string.Empty as initial value, a nullable column is a nullable reference type, numeric(10, 2) maps to decimal, datetime maps to DateTime, and the ints that are nullable in the input stay nullable.",
    "The Album key is kept as the Key attribute from the input. The composite key of PlaylistTrack and the other indexes and foreign keys of the EF model are not translated, since Dapper and the queries do not use them.",
    "Every query method returns List of the entity type, as the shape requires, even where the source returns a single entity (FindAsync). Each FindAsync is translated to a SELECT with WHERE on the Id column, which returns zero or one row, the same rows FindAsync returns from the database.",
    "Album GetById takes int? id as in the source. When id is null, the parameter is sent as NULL, WHERE Id = NULL matches no row, and the result is an empty list. EF FindAsync with a null key may throw instead of returning null; this difference in the failure mode is not reproduced, and I decided to return an empty list.",
    "EmployeeGetReportsTo keeps the source behaviour: it looks up the employee whose Id equals the given id, not the manager.",
    "InvoiceGetByEmployeeId and TrackGetByArtistId keep the literal 5 from the source instead of the parameter id, so the rows returned are the same as in the source. The parameter id is still accepted and passed, but the SQL does not use it.",
    "The EXISTS subqueries replace the EF Any calls: an Invoice is returned when a matching Customer exists, a Playlist when a PlaylistTrack row with the TrackId exists, and a Track when a matching PlaylistTrack, Album or InvoiceLine row exists. No join is used, so no row is duplicated, and AsNoTrackingWithIdentityResolution has no effect on the rows and is dropped.",
    "No ORDER BY is written, because the input states no order and EF does not add one.",
    "Query classes are named after the repository and the method, for example AlbumGetAll with the method GetAll, so that each class name is unique in the assembly. The namespace is Chinook.Domain.Entities, the namespace of the entity classes in the input.",
    "The query files use the implicit usings System, System.Collections.Generic and System.Linq for List and ToList, and add only using Dapper and using System.Data.",
    "The dispose methods, the constructors, the DbContext, the DbSet and the OnModelCreating configuration are not translated, since Dapper needs no context and the task forbids configuration.",
    "The SQL is T-SQL for SQL Server 2022; the default schema dbo of the login is not used for any table, because every table is written with the schema placeholder."
  ]
}
```