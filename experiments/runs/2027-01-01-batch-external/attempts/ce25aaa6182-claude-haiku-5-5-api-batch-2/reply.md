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
using System;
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
using System;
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

FILE: AlbumRepositoryGetAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class AlbumRepositoryGetAll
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

FILE: AlbumRepositoryGetById.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class AlbumRepositoryGetById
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

FILE: AlbumRepositoryGetByArtistId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class AlbumRepositoryGetByArtistId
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

FILE: ArtistRepositoryGetAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class ArtistRepositoryGetAll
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

FILE: ArtistRepositoryGetById.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class ArtistRepositoryGetById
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

FILE: CustomerRepositoryGetAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class CustomerRepositoryGetAll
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

FILE: CustomerRepositoryGetById.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class CustomerRepositoryGetById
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

FILE: CustomerRepositoryGetBySupportRepId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class CustomerRepositoryGetBySupportRepId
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

FILE: EmployeeRepositoryGetAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetAll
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

FILE: EmployeeRepositoryGetById.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetById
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

FILE: EmployeeRepositoryGetReportsTo.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

// Same as the source: the source looks up the employee with Id = id (FindAsync), not the manager.
public static class EmployeeRepositoryGetReportsTo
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

FILE: EmployeeRepositoryGetDirectReports.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetDirectReports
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

FILE: GenreRepositoryGetAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class GenreRepositoryGetAll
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

FILE: GenreRepositoryGetById.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class GenreRepositoryGetById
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

FILE: InvoiceLineRepositoryGetAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetAll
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

FILE: InvoiceLineRepositoryGetById.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetById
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

FILE: InvoiceLineRepositoryGetByInvoiceId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetByInvoiceId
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

FILE: InvoiceLineRepositoryGetByTrackId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetByTrackId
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

FILE: InvoiceRepositoryGetAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetAll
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

FILE: InvoiceRepositoryGetById.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetById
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

FILE: InvoiceRepositoryGetByEmployeeId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

// Same as the source: the literal 5 is compared with SupportRepId; the parameter id is not used.
public static class InvoiceRepositoryGetByEmployeeId
{
    public static List<Invoice> GetByEmployeeId(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT i.[Id], i.[CustomerId], i.[InvoiceDate], i.[BillingAddress], i.[BillingCity], i.[BillingState],
                   i.[BillingCountry], i.[BillingPostalCode], i.[Total]
            FROM [{{schema}}].[Invoice] AS i
            WHERE EXISTS (
                SELECT 1 FROM [{{schema}}].[Customer] AS c
                WHERE c.[Id] = i.[CustomerId] AND c.[SupportRepId] = 5)
            """;
        return connection.Query<Invoice>(sql).ToList();
    }
}
```

FILE: InvoiceRepositoryGetByCustomerId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetByCustomerId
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

FILE: MediaTypeRepositoryGetAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepositoryGetAll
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

FILE: MediaTypeRepositoryGetById.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepositoryGetById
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

FILE: PlaylistRepositoryGetAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetAll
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

FILE: PlaylistRepositoryGetById.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetById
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

FILE: PlaylistRepositoryGetByTrackId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetByTrackId
{
    public static List<Playlist> GetByTrackId(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT p.[Id], p.[Name]
            FROM [{{schema}}].[Playlist] AS p
            WHERE EXISTS (
                SELECT 1 FROM [{{schema}}].[PlaylistTrack] AS pt
                WHERE pt.[PlaylistId] = p.[Id] AND pt.[TrackId] = @id)
            """;
        return connection.Query<Playlist>(sql, new { id }).ToList();
    }
}
```

FILE: TrackRepositoryGetAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetAll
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

FILE: TrackRepositoryGetById.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetById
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

FILE: TrackRepositoryGetByAlbumId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByAlbumId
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

FILE: TrackRepositoryGetByGenreId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByGenreId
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

FILE: TrackRepositoryGetByMediaTypeId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByMediaTypeId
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

FILE: TrackRepositoryGetByPlaylistId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByPlaylistId
{
    public static List<Track> GetByPlaylistId(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice]
            FROM [{{schema}}].[Track] AS t
            WHERE EXISTS (
                SELECT 1 FROM [{{schema}}].[PlaylistTrack] AS p
                WHERE p.[TrackId] = t.[Id] AND p.[PlaylistId] = @id)
            """;
        return connection.Query<Track>(sql, new { id }).ToList();
    }
}
```

FILE: TrackRepositoryGetByArtistId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

// Same as the source: the literal 5 is compared with ArtistId; the parameter id is not used.
public static class TrackRepositoryGetByArtistId
{
    public static List<Track> GetByArtistId(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT t.[Id], t.[Name], t.[AlbumId], t.[MediaTypeId], t.[GenreId], t.[Composer], t.[Milliseconds], t.[Bytes], t.[UnitPrice]
            FROM [{{schema}}].[Track] AS t
            WHERE EXISTS (
                SELECT 1 FROM [{{schema}}].[Album] AS a
                WHERE a.[Id] = t.[AlbumId] AND a.[ArtistId] = 5)
            """;
        return connection.Query<Track>(sql).ToList();
    }
}
```

FILE: TrackRepositoryGetByInvoiceId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByInvoiceId
{
    public static List<Track> GetByInvoiceId(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice]
            FROM [{{schema}}].[Track] AS t
            WHERE EXISTS (
                SELECT 1 FROM [{{schema}}].[InvoiceLine] AS il
                WHERE il.[TrackId] = t.[Id] AND il.[InvoiceId] = @id)
            """;
        return connection.Query<Track>(sql, new { id }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated to me by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity files: one class per table in namespace Chinook.Domain.Entities (the input namespace), file-scoped. Each class carries only the table's columns as properties; navigation properties, the HashSet constructors, the IConvertModel/Convert/ConvertAsync members and the ApiModel, Converter and Repository interface types are not carried over, since the entities are plain classes and the repository interfaces and API models are not part of a Dapper translation.",
    "Each entity has [Table(\"<name>\", Schema = \"{{schema}}\")] from System.ComponentModel.DataAnnotations.Schema. Dapper does not read it; the SQL text names the table explicitly with the same schema.",
    "Column-to-type mapping: INT -> int or int?, NVARCHAR -> string (NOT NULL) or string? (nullable), DATETIME -> DateTime or DateTime?, NUMERIC(10,2) -> decimal. Non-nullable string properties get the initializer string.Empty so that nullable reference type warnings do not arise.",
    "ChinookContext.cs has no separate output: it holds only EF Core mapping (table names, indexes, foreign keys, constraint names, column types and lengths). Table names are carried by the Table attributes and the SQL text; the indexes, foreign keys and constraints already exist in the database and are not created, altered or validated by the translation.",
    "Queries: one static class per source query, named <SourceRepositoryName><Method> (for example AlbumRepositoryGetAll), in file <ClassName>.cs, in namespace Chinook.Domain.Entities, the same namespace as the entities. The method names and parameter names of the source are kept.",
    "Every method returns List<TRow> as the task requires, including the single-row lookups (GetById, GetReportsTo) that the source returns as a single entity or null. Such a lookup returns a list with zero or one row here; an empty list corresponds to null in the source.",
    "The source runs FindAsync by primary key for GetById queries; the translation uses WHERE [Id] = @id, which matches the same row. FindAsync with a null key (Album.GetById with int? id): the translation sends NULL, which matches no row and returns an empty list. I assumed this matches the source; the source may instead throw or return null, which is not reproduced exactly.",
    "Tracking mode: AsNoTrackingWithIdentityResolution has no effect on the rows returned, and the translation does not track entities. Dapper returns plain objects.",
    "Filters with a literal value are reproduced literally: InvoiceRepository.GetByEmployeeId compares Customer.SupportRepId with 5, and TrackRepository.GetByArtistId compares Album.ArtistId with 5, as the source does. Their parameter id is kept in the signature because the task requires the source parameters, but it is not used in the SQL and is not passed to Dapper.",
    "EmployeeRepository.GetReportsTo returns the employee whose Id equals the parameter, exactly as the source's FindAsync(id) does; it does not return the manager of that employee. The name is kept from the source.",
    "Queries over navigation collections are translated to EXISTS subqueries with the foreign-key columns of the related tables: Playlist.PlaylistTracks via PlaylistTrack.PlaylistId; Track.PlaylistTracks via PlaylistTrack.TrackId; Track.InvoiceLines via InvoiceLine.TrackId; Invoice.Customer via Customer.Id with Invoice.CustomerId. EXISTS does not duplicate rows, as the source's Any does not.",
    "Comparisons with nullable columns: for example a.Id = t.AlbumId is false when AlbumId is NULL, both in EF Core and in the SQL; no null-compensation is added.",
    "Neither the source nor the translation orders the rows; no ORDER BY is added, so the order of the result is unspecified in both.",
    "All methods are synchronous and take IDbConnection connection first, as the task specifies; the source's async signatures are not reproduced. The connection is used as given and is neither opened, closed nor disposed by the methods.",
    "No command timeout, transaction, type handler or type map is set in the translation; the environment supplied by the caller applies. Dapper's Query buffers the rows, as ToListAsync does.",
    "Queries without parameters call connection.Query<TRow>(sql) without an anonymous parameter object, since there is nothing to bind. Queries with a parameter call connection.Query<TRow>(sql, new { id }).",
    "The SQL texts use explicit schema qualification [{{schema}}] on every table, and bracketed identifiers. Subquery table references use aliases; outer column names are unqualified where only one table is in scope.",
    "Dapper maps columns to properties by exact name (DefaultTypeMap.MatchNamesWithUnderscores is false, and the names match), so the column lists in the SQL name the columns as the properties are named.",
    "Each query file has only the using directives it needs (System.Data and Dapper); System, System.Collections.Generic and System.Linq come from the caller's implicit usings. Entity files have System only where DateTime is used (Employee, Invoice)."
  ]
}
```