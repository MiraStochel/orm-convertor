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
        const string sql = """
            SELECT Id, Title, ArtistId
            FROM {{schema}}.Album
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
            SELECT Id, Title, ArtistId
            FROM {{schema}}.Album
            WHERE Id = @id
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
            SELECT Id, Title, ArtistId
            FROM {{schema}}.Album
            WHERE ArtistId = @id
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
            SELECT Id, Name
            FROM {{schema}}.Artist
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
            SELECT Id, Name
            FROM {{schema}}.Artist
            WHERE Id = @id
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
            SELECT Id, FirstName, LastName, Company, Address, City, State, Country, PostalCode, Phone, Fax, Email, SupportRepId
            FROM {{schema}}.Customer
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
            SELECT Id, FirstName, LastName, Company, Address, City, State, Country, PostalCode, Phone, Fax, Email, SupportRepId
            FROM {{schema}}.Customer
            WHERE Id = @id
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
            SELECT Id, FirstName, LastName, Company, Address, City, State, Country, PostalCode, Phone, Fax, Email, SupportRepId
            FROM {{schema}}.Customer
            WHERE SupportRepId = @id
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
            SELECT Id, LastName, FirstName, Title, ReportsTo, BirthDate, HireDate, Address, City, State, Country, PostalCode, Phone, Fax, Email
            FROM {{schema}}.Employee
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
            SELECT Id, LastName, FirstName, Title, ReportsTo, BirthDate, HireDate, Address, City, State, Country, PostalCode, Phone, Fax, Email
            FROM {{schema}}.Employee
            WHERE Id = @id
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
            SELECT Id, LastName, FirstName, Title, ReportsTo, BirthDate, HireDate, Address, City, State, Country, PostalCode, Phone, Fax, Email
            FROM {{schema}}.Employee
            WHERE Id = @id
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
            SELECT Id, LastName, FirstName, Title, ReportsTo, BirthDate, HireDate, Address, City, State, Country, PostalCode, Phone, Fax, Email
            FROM {{schema}}.Employee
            WHERE ReportsTo = @id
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
            SELECT Id, Name
            FROM {{schema}}.Genre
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
            SELECT Id, Name
            FROM {{schema}}.Genre
            WHERE Id = @id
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
            SELECT Id, CustomerId, InvoiceDate, BillingAddress, BillingCity, BillingState, BillingCountry, BillingPostalCode, Total
            FROM {{schema}}.Invoice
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
            SELECT Id, CustomerId, InvoiceDate, BillingAddress, BillingCity, BillingState, BillingCountry, BillingPostalCode, Total
            FROM {{schema}}.Invoice
            WHERE Id = @id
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
            SELECT i.Id, i.CustomerId, i.InvoiceDate, i.BillingAddress, i.BillingCity, i.BillingState, i.BillingCountry, i.BillingPostalCode, i.Total
            FROM {{schema}}.Invoice AS i
            WHERE EXISTS (SELECT 1 FROM {{schema}}.Customer AS c WHERE c.Id = i.CustomerId AND c.SupportRepId = 5)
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
            SELECT Id, CustomerId, InvoiceDate, BillingAddress, BillingCity, BillingState, BillingCountry, BillingPostalCode, Total
            FROM {{schema}}.Invoice
            WHERE CustomerId = @id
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
            SELECT Id, InvoiceId, TrackId, UnitPrice, Quantity
            FROM {{schema}}.InvoiceLine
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
            SELECT Id, InvoiceId, TrackId, UnitPrice, Quantity
            FROM {{schema}}.InvoiceLine
            WHERE Id = @id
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
            SELECT Id, InvoiceId, TrackId, UnitPrice, Quantity
            FROM {{schema}}.InvoiceLine
            WHERE InvoiceId = @id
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
            SELECT Id, InvoiceId, TrackId, UnitPrice, Quantity
            FROM {{schema}}.InvoiceLine
            WHERE TrackId = @id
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
            SELECT Id, Name
            FROM {{schema}}.MediaType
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
            SELECT Id, Name
            FROM {{schema}}.MediaType
            WHERE Id = @id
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
            SELECT Id, Name
            FROM {{schema}}.Playlist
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
            SELECT Id, Name
            FROM {{schema}}.Playlist
            WHERE Id = @id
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
            SELECT p.Id, p.Name
            FROM {{schema}}.Playlist AS p
            WHERE EXISTS (SELECT 1 FROM {{schema}}.PlaylistTrack AS pt WHERE pt.PlaylistId = p.Id AND pt.TrackId = @id)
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
            SELECT Id, Name, AlbumId, MediaTypeId, GenreId, Composer, Milliseconds, Bytes, UnitPrice
            FROM {{schema}}.Track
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
            SELECT Id, Name, AlbumId, MediaTypeId, GenreId, Composer, Milliseconds, Bytes, UnitPrice
            FROM {{schema}}.Track
            WHERE Id = @id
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
            SELECT Id, Name, AlbumId, MediaTypeId, GenreId, Composer, Milliseconds, Bytes, UnitPrice
            FROM {{schema}}.Track
            WHERE AlbumId = @id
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
            SELECT Id, Name, AlbumId, MediaTypeId, GenreId, Composer, Milliseconds, Bytes, UnitPrice
            FROM {{schema}}.Track
            WHERE GenreId = @id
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
            SELECT Id, Name, AlbumId, MediaTypeId, GenreId, Composer, Milliseconds, Bytes, UnitPrice
            FROM {{schema}}.Track
            WHERE MediaTypeId = @id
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
            SELECT t.Id, t.Name, t.AlbumId, t.MediaTypeId, t.GenreId, t.Composer, t.Milliseconds, t.Bytes, t.UnitPrice
            FROM {{schema}}.Track AS t
            WHERE EXISTS (SELECT 1 FROM {{schema}}.PlaylistTrack AS p WHERE p.TrackId = t.Id AND p.PlaylistId = @id)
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
            SELECT t.Id, t.Name, t.AlbumId, t.MediaTypeId, t.GenreId, t.Composer, t.Milliseconds, t.Bytes, t.UnitPrice
            FROM {{schema}}.Track AS t
            WHERE EXISTS (SELECT 1 FROM {{schema}}.Album AS a WHERE a.Id = t.AlbumId AND a.ArtistId = 5)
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
            SELECT t.Id, t.Name, t.AlbumId, t.MediaTypeId, t.GenreId, t.Composer, t.Milliseconds, t.Bytes, t.UnitPrice
            FROM {{schema}}.Track AS t
            WHERE EXISTS (SELECT 1 FROM {{schema}}.InvoiceLine AS il WHERE il.TrackId = t.Id AND il.InvoiceId = @id)
            """;
        return connection.Query<Track>(sql, new { id }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names come from the ToTable calls in ChinookContext and are written as {{schema}}.<Table> in every SQL text; column names are the entity property names, which the input leaves at their default column mapping.",
    "Entity classes are in the input namespace Chinook.Domain.Entities (the input has a namespace), not in Shop. Navigation properties, collections, IConvertModel, the Convert methods, ApiModels and the [Key] attribute are dropped because they are not columns and Dapper does not need them.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; all other nullability and types follow the input (datetime to DateTime or DateTime?, numeric(10, 2) to decimal).",
    "ChinookContext has no file in the translation: Dapper has no context, and its model configuration (collation annotation, indexes, foreign keys, constraint names, DeleteBehavior) has no effect on the read queries. The table names it maps are carried into the SQL texts.",
    "Repository classes are not translated; each read method becomes one query file, and the write methods (Exists, Add, Update, Delete) are not in the input's read-only set and are not translated.",
    "The query classes are named <Entity><Method> (for example AlbumGetAll) and each holds one method named as the source method; the parameter names are kept (id).",
    "Each query returns List<T> of the entity class; no projection is needed, so no List<dynamic> is used. Query methods take the open IDbConnection and never open or close it.",
    "AlbumGetById, EmployeeGetById and the other GetById methods use plain SQL WHERE Id = @id instead of FindAsync. FindAsync may answer from the identity map of the context; with a fresh connection and a primary key the rows are the same. Album.GetById takes int? as in the source; with null, the SQL returns no rows, whereas EF's FindAsync with a null key throws. This difference is accepted.",
    "EmployeeGetReportsTo keeps the source behaviour, which is a lookup of the employee with Id = id, not of the manager; the name is kept.",
    "InvoiceGetByEmployeeId and TrackGetByArtistId keep the literal 5 of the source's rewritten queries (SupportRepId = 5 and ArtistId = 5). The id parameter is kept in the signature and passed to Dapper, but the SQL does not reference @id; SQL Server accepts this.",
    "The rewritten EF queries (Any over Customers, Albums, PlaylistTracks and InvoiceLines) are translated to EXISTS subqueries with the same predicates; because each invoice, track and playlist row matches at most once per join key, they return the same rows as the SelectMany forms they replace.",
    "AsNoTrackingWithIdentityResolution has no counterpart: Dapper does not track entities, and identity resolution does not change which rows are returned.",
    "No ORDER BY is written; EF also had none, so the order of rows is unspecified in both versions.",
    "The SQL uses the database's default collation; no query compares strings, so the EF collation annotation has no effect on the rows.",
    "Each query file uses only 'using Dapper;' and 'using System.Data;'. System, System.Collections.Generic and System.Linq (ToList) are supplied by the caller as implicit usings and are not repeated. Entity files need no using directives.",
    "The caller opens the connection; the translation runs with the connection as given and does not manage transactions."
  ]
}
```