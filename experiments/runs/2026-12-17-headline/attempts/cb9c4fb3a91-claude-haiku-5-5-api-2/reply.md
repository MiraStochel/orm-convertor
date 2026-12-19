FILE: Album.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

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

namespace Shop;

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

namespace Shop;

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

namespace Shop;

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

namespace Shop;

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

namespace Shop;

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

namespace Shop;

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

namespace Shop;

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

namespace Shop;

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

namespace Shop;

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

namespace Shop;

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

FILE: AlbumGetAllQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class AlbumGetAllQuery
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

FILE: AlbumGetByIdQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class AlbumGetByIdQuery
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

FILE: AlbumGetByArtistIdQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class AlbumGetByArtistIdQuery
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

FILE: ArtistGetAllQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class ArtistGetAllQuery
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

FILE: ArtistGetByIdQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class ArtistGetByIdQuery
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

FILE: CustomerGetAllQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class CustomerGetAllQuery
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

FILE: CustomerGetByIdQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class CustomerGetByIdQuery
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

FILE: CustomerGetBySupportRepIdQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class CustomerGetBySupportRepIdQuery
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

FILE: EmployeeGetAllQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class EmployeeGetAllQuery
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

FILE: EmployeeGetByIdQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class EmployeeGetByIdQuery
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

FILE: EmployeeGetReportsToQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class EmployeeGetReportsToQuery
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

FILE: EmployeeGetDirectReportsQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class EmployeeGetDirectReportsQuery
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

FILE: GenreGetAllQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class GenreGetAllQuery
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

FILE: GenreGetByIdQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class GenreGetByIdQuery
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

FILE: InvoiceGetAllQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class InvoiceGetAllQuery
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

FILE: InvoiceGetByIdQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class InvoiceGetByIdQuery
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

FILE: InvoiceGetByEmployeeIdQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class InvoiceGetByEmployeeIdQuery
{
    // The source compares SupportRepId with the literal 5 and ignores the id parameter; the literal is kept.
    public static List<Invoice> GetByEmployeeId(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT i.Id, i.CustomerId, i.InvoiceDate, i.BillingAddress, i.BillingCity, i.BillingState, i.BillingCountry, i.BillingPostalCode, i.Total
            FROM {{schema}}.Invoice AS i
            WHERE EXISTS (
                SELECT 1
                FROM {{schema}}.Customer AS c
                WHERE c.Id = i.CustomerId AND c.SupportRepId = 5)
            """;
        return connection.Query<Invoice>(sql).ToList();
    }
}
```

FILE: InvoiceGetByCustomerIdQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class InvoiceGetByCustomerIdQuery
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

FILE: InvoiceLineGetAllQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class InvoiceLineGetAllQuery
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

FILE: InvoiceLineGetByIdQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class InvoiceLineGetByIdQuery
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

FILE: InvoiceLineGetByInvoiceIdQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class InvoiceLineGetByInvoiceIdQuery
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

FILE: InvoiceLineGetByTrackIdQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class InvoiceLineGetByTrackIdQuery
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

FILE: MediaTypeGetAllQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class MediaTypeGetAllQuery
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

FILE: MediaTypeGetByIdQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class MediaTypeGetByIdQuery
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

FILE: PlaylistGetAllQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class PlaylistGetAllQuery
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

FILE: PlaylistGetByIdQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class PlaylistGetByIdQuery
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

FILE: PlaylistGetByTrackIdQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class PlaylistGetByTrackIdQuery
{
    public static List<Playlist> GetByTrackId(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT p.Id, p.Name
            FROM {{schema}}.Playlist AS p
            WHERE EXISTS (
                SELECT 1
                FROM {{schema}}.PlaylistTrack AS pt
                WHERE pt.PlaylistId = p.Id AND pt.TrackId = @id)
            """;
        return connection.Query<Playlist>(sql, new { id }).ToList();
    }
}
```

FILE: TrackGetAllQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class TrackGetAllQuery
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

FILE: TrackGetByIdQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class TrackGetByIdQuery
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

FILE: TrackGetByAlbumIdQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class TrackGetByAlbumIdQuery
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

FILE: TrackGetByGenreIdQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class TrackGetByGenreIdQuery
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

FILE: TrackGetByMediaTypeIdQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class TrackGetByMediaTypeIdQuery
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

FILE: TrackGetByPlaylistIdQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class TrackGetByPlaylistIdQuery
{
    public static List<Track> GetByPlaylistId(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT t.Id, t.Name, t.AlbumId, t.MediaTypeId, t.GenreId, t.Composer, t.Milliseconds, t.Bytes, t.UnitPrice
            FROM {{schema}}.Track AS t
            WHERE EXISTS (
                SELECT 1
                FROM {{schema}}.PlaylistTrack AS pt
                WHERE pt.TrackId = t.Id AND pt.PlaylistId = @id)
            """;
        return connection.Query<Track>(sql, new { id }).ToList();
    }
}
```

FILE: TrackGetByArtistIdQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class TrackGetByArtistIdQuery
{
    // The source compares ArtistId with the literal 5 and ignores the id parameter; the literal is kept.
    public static List<Track> GetByArtistId(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT t.Id, t.Name, t.AlbumId, t.MediaTypeId, t.GenreId, t.Composer, t.Milliseconds, t.Bytes, t.UnitPrice
            FROM {{schema}}.Track AS t
            WHERE EXISTS (
                SELECT 1
                FROM {{schema}}.Album AS a
                WHERE a.Id = t.AlbumId AND a.ArtistId = 5)
            """;
        return connection.Query<Track>(sql).ToList();
    }
}
```

FILE: TrackGetByInvoiceIdQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class TrackGetByInvoiceIdQuery
{
    public static List<Track> GetByInvoiceId(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT t.Id, t.Name, t.AlbumId, t.MediaTypeId, t.GenreId, t.Composer, t.Milliseconds, t.Bytes, t.UnitPrice
            FROM {{schema}}.Track AS t
            WHERE EXISTS (
                SELECT 1
                FROM {{schema}}.InvoiceLine AS il
                WHERE il.TrackId = t.Id AND il.InvoiceId = @id)
            """;
        return connection.Query<Track>(sql, new { id }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic), model version not stated",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes hold only the columns of their tables; navigation properties, Convert/ConvertAsync methods, interfaces, converters and API models are dropped because Dapper and the requested shape do not use them.",
    "Each entity carries a Table attribute with Schema = \"{{schema}}\". Album keeps its [Key] attribute from the input; the other entities have none, as in the input.",
    "Nullability follows the input: a non-nullable C# reference type in the source (NOT NULL column) is a non-nullable string initialised to string.Empty; a nullable reference type is string?. Value-type nullability follows the input (int?, DateTime?, decimal non-nullable).",
    "Column names equal property names, so Dapper maps by name without extra configuration.",
    "Every query method returns List<TRow>. Methods that EF returns as a single entity (FindAsync: GetById, GetReportsTo) are translated as a WHERE on the key that returns zero or one row in a list.",
    "Album.GetById takes int? id as in the source. FindAsync with a null key is an error in EF Core; the translation runs WHERE Id = NULL, which returns no row. This difference is accepted.",
    "AsNoTrackingWithIdentityResolution has no Dapper counterpart; Dapper always returns fresh objects. The queries are flat reads of one table or of EXISTS filters, so no rows are duplicated or collapsed.",
    "The EF queries have no OrderBy, so no ORDER BY is added; the order of the returned rows is not guaranteed, as in the source.",
    "InvoiceRepository.GetByEmployeeId and TrackRepository.GetByArtistId in the input compare with the literal 5 and ignore their id parameter. The translation keeps the literal 5 and keeps the parameter in the signature without sending it to SQL.",
    "Invoice and Track EXISTS translations replace the SelectMany and navigation projections as the input's rewritten code does; the EXISTS forms return the same rows as the SelectMany forms without duplicates.",
    "Playlist.GetByTrackId and Track.GetByPlaylistId and Track.GetByInvoiceId use EXISTS over PlaylistTrack and InvoiceLine, joined on the foreign keys shown in the input's OnModelCreating.",
    "The write methods (Exists, Add, Update, Delete) and EmployeeRepository.GetToReports are not translated, as the input already leaves them out.",
    "PlaylistTrack has no repository in the input, so it gets an entity class and no query file.",
    "Query classes are named <Entity><Method>Query so that class names stay unique across the assembly; method names are kept as in the source.",
    "Each query method takes IDbConnection connection first, then the source parameters under their original names. No connection is opened or disposed by the translated code.",
    "Dapper 2.1.79 is used through its Query<T>(sql, param) extension; ToList comes from the implicit System.Linq using supplied by the caller, and IDbConnection comes from System.Data.",
    "No database driver, configuration or connection string is included, as requested."
  ]
}
```