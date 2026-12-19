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
using System;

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
using System;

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
            SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds],
                   [Bytes], [UnitPrice]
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
            SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds],
                   [Bytes], [UnitPrice]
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
            SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds],
                   [Bytes], [UnitPrice]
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
            SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds],
                   [Bytes], [UnitPrice]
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
            SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds],
                   [Bytes], [UnitPrice]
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
                FROM [{{schema}}].[PlaylistTrack] AS pt
                WHERE pt.[TrackId] = t.[Id] AND pt.[PlaylistId] = @id)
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
                FROM [{{schema}}].[InvoiceLine] AS il
                WHERE il.[TrackId] = t.[Id] AND il.[InvoiceId] = @id)
            """;
        return connection.Query<Track>(sql, new { id }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The namespace Chinook.Domain.Entities of the input is kept for the entity classes and, as the namespace of the entity classes, for the query files; file-scoped namespaces are used.",
    "Entity classes contain only the properties that map columns of the excerpt, typed after the column types and nullability; navigation properties, the IConvertModel interface, the Convert methods, the collection initializers and the DataAnnotations attributes are dropped because they are not columns and Dapper does not use them. Non-nullable string properties are initialized to string.Empty to avoid nullable warnings on construction.",
    "The entity classes carry no table annotation or mapping attribute; the schema appears only in the SQL text, as [{{schema}}].[Table].",
    "Every query returns List<TRow> as the rule requires, so the by-key lookups (FindAsync in the source) become WHERE [Id] = @id and return a list of at most one row. The source's single-object return is not reproduced.",
    "GetById(int? id) in AlbumRepository: the source passes a nullable key to FindAsync. I assumed that a null id yields no row; the translation sends a NULL parameter, which matches no row.",
    "No ORDER BY is added to any query, because the source has none; the order of the returned rows is therefore unspecified in both versions.",
    "AsNoTrackingWithIdentityResolution and ToListAsync have no effect on the rows returned and are dropped; the methods are synchronous over IDbConnection as the shape requires.",
    "Query classes are named <Repository entity><Method> (for example TrackGetAll, InvoiceLineGetByTrackId) so that the class names are unique within one assembly; the method names are the source's names.",
    "InvoiceRepository.GetByEmployeeId keeps the source's rewritten form (correlated EXISTS over Customer) and its literal 5 for SupportRepId, because the source ignores its id parameter. The parameter id is kept in the signature and passed in the anonymous object, but the SQL does not use it. The EXISTS form returns the same invoices as the original SelectMany over the customers' invoices, since the foreign key from Invoice to Customer is single-valued.",
    "TrackRepository.GetByArtistId keeps the source's rewritten form (correlated EXISTS over Album) and its literal 5 for ArtistId; the parameter id is kept but not used in the SQL, for the same reason as above.",
    "TrackRepository.GetByPlaylistId and PlaylistRepository.GetByTrackId use the source's rewritten or navigation-based conditions as correlated EXISTS over PlaylistTrack, with the foreign keys of the excerpt; TrackRepository.GetByInvoiceId uses EXISTS over InvoiceLine on TrackId and InvoiceId.",
    "EmployeeRepository.GetReportsTo is translated with the same SQL as GetById, since the source looks up the employee by the key id.",
    "The write methods (Exists, Add, Update, Delete) and GetToReports, which the source already leaves out, are not translated; the context class, the repository interfaces and the DbSet configuration are not translated because they are not data-access queries in the requested form.",
    "The source's AsNoTracking and identity-resolution behaviour is not reproduced; Dapper returns new objects for every row, which matches a result without tracking.",
    "Dapper maps result columns to properties by name, case-insensitively; the column names in each SELECT are the column names of the excerpt, so no custom type map is needed.",
    "The explicit using directives are written only where a file needs them beyond the implicit usings: System for DateTime in Employee and Invoice, and Dapper and System.Data in each query file; System.Collections.Generic and System.Linq are relied on as implicit usings for List<T> and ToList()."
  ]
}
```