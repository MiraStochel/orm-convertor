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

FILE: AlbumRepositoryGetAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class AlbumRepositoryGetAll
{
    public static List<Album> GetAll(IDbConnection connection)
    {
        const string sql = "SELECT [Id], [Title], [ArtistId] FROM {{schema}}.[Album]";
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
        const string sql = "SELECT [Id], [Title], [ArtistId] FROM {{schema}}.[Album] WHERE [Id] = @id";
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
        const string sql = "SELECT [Id], [Title], [ArtistId] FROM {{schema}}.[Album] WHERE [ArtistId] = @id";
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
        const string sql = "SELECT [Id], [Name] FROM {{schema}}.[Artist]";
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
        const string sql = "SELECT [Id], [Name] FROM {{schema}}.[Artist] WHERE [Id] = @id";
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
        const string sql = "SELECT [Id], [FirstName], [LastName], [Company], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email], [SupportRepId] FROM {{schema}}.[Customer]";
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
        const string sql = "SELECT [Id], [FirstName], [LastName], [Company], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email], [SupportRepId] FROM {{schema}}.[Customer] WHERE [Id] = @id";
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
        const string sql = "SELECT [Id], [FirstName], [LastName], [Company], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email], [SupportRepId] FROM {{schema}}.[Customer] WHERE [SupportRepId] = @id";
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
        const string sql = "SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email] FROM {{schema}}.[Employee]";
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
        const string sql = "SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email] FROM {{schema}}.[Employee] WHERE [Id] = @id";
        return connection.Query<Employee>(sql, new { id }).ToList();
    }
}
```

FILE: EmployeeRepositoryGetReportsTo.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetReportsTo
{
    public static List<Employee> GetReportsTo(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email] FROM {{schema}}.[Employee] WHERE [Id] = @id";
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
        const string sql = "SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email] FROM {{schema}}.[Employee] WHERE [ReportsTo] = @id";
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
        const string sql = "SELECT [Id], [Name] FROM {{schema}}.[Genre]";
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
        const string sql = "SELECT [Id], [Name] FROM {{schema}}.[Genre] WHERE [Id] = @id";
        return connection.Query<Genre>(sql, new { id }).ToList();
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
        const string sql = "SELECT [Id], [CustomerId], [InvoiceDate], [BillingAddress], [BillingCity], [BillingState], [BillingCountry], [BillingPostalCode], [Total] FROM {{schema}}.[Invoice]";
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
        const string sql = "SELECT [Id], [CustomerId], [InvoiceDate], [BillingAddress], [BillingCity], [BillingState], [BillingCountry], [BillingPostalCode], [Total] FROM {{schema}}.[Invoice] WHERE [Id] = @id";
        return connection.Query<Invoice>(sql, new { id }).ToList();
    }
}
```

FILE: InvoiceRepositoryGetByEmployeeId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetByEmployeeId
{
    // The source ignores its id argument and filters on SupportRepId = 5; the literal is kept.
    public static List<Invoice> GetByEmployeeId(IDbConnection connection, int id)
    {
        const string sql = "SELECT i.[Id], i.[CustomerId], i.[InvoiceDate], i.[BillingAddress], i.[BillingCity], i.[BillingState], i.[BillingCountry], i.[BillingPostalCode], i.[Total] FROM {{schema}}.[Invoice] AS i WHERE EXISTS (SELECT 1 FROM {{schema}}.[Customer] AS c WHERE c.[Id] = i.[CustomerId] AND c.[SupportRepId] = 5)";
        return connection.Query<Invoice>(sql, new { id }).ToList();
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
        const string sql = "SELECT [Id], [CustomerId], [InvoiceDate], [BillingAddress], [BillingCity], [BillingState], [BillingCountry], [BillingPostalCode], [Total] FROM {{schema}}.[Invoice] WHERE [CustomerId] = @id";
        return connection.Query<Invoice>(sql, new { id }).ToList();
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
        const string sql = "SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity] FROM {{schema}}.[InvoiceLine]";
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
        const string sql = "SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity] FROM {{schema}}.[InvoiceLine] WHERE [Id] = @id";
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
        const string sql = "SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity] FROM {{schema}}.[InvoiceLine] WHERE [InvoiceId] = @id";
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
        const string sql = "SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity] FROM {{schema}}.[InvoiceLine] WHERE [TrackId] = @id";
        return connection.Query<InvoiceLine>(sql, new { id }).ToList();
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
        const string sql = "SELECT [Id], [Name] FROM {{schema}}.[MediaType]";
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
        const string sql = "SELECT [Id], [Name] FROM {{schema}}.[MediaType] WHERE [Id] = @id";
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
        const string sql = "SELECT [Id], [Name] FROM {{schema}}.[Playlist]";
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
        const string sql = "SELECT [Id], [Name] FROM {{schema}}.[Playlist] WHERE [Id] = @id";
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
        const string sql = "SELECT p.[Id], p.[Name] FROM {{schema}}.[Playlist] AS p WHERE EXISTS (SELECT 1 FROM {{schema}}.[PlaylistTrack] AS pt WHERE pt.[PlaylistId] = p.[Id] AND pt.[TrackId] = @id)";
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
        const string sql = "SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice] FROM {{schema}}.[Track]";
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
        const string sql = "SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice] FROM {{schema}}.[Track] WHERE [Id] = @id";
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
        const string sql = "SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice] FROM {{schema}}.[Track] WHERE [AlbumId] = @id";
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
        const string sql = "SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice] FROM {{schema}}.[Track] WHERE [GenreId] = @id";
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
        const string sql = "SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice] FROM {{schema}}.[Track] WHERE [MediaTypeId] = @id";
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
        const string sql = "SELECT t.[Id], t.[Name], t.[AlbumId], t.[MediaTypeId], t.[GenreId], t.[Composer], t.[Milliseconds], t.[Bytes], t.[UnitPrice] FROM {{schema}}.[Track] AS t WHERE EXISTS (SELECT 1 FROM {{schema}}.[PlaylistTrack] AS p WHERE p.[TrackId] = t.[Id] AND p.[PlaylistId] = @id)";
        return connection.Query<Track>(sql, new { id }).ToList();
    }
}
```

FILE: TrackRepositoryGetByArtistId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByArtistId
{
    // The source ignores its id argument and filters on ArtistId = 5; the literal is kept.
    public static List<Track> GetByArtistId(IDbConnection connection, int id)
    {
        const string sql = "SELECT t.[Id], t.[Name], t.[AlbumId], t.[MediaTypeId], t.[GenreId], t.[Composer], t.[Milliseconds], t.[Bytes], t.[UnitPrice] FROM {{schema}}.[Track] AS t WHERE EXISTS (SELECT 1 FROM {{schema}}.[Album] AS a WHERE a.[Id] = t.[AlbumId] AND a.[ArtistId] = 5)";
        return connection.Query<Track>(sql, new { id }).ToList();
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
        const string sql = "SELECT t.[Id], t.[Name], t.[AlbumId], t.[MediaTypeId], t.[GenreId], t.[Composer], t.[Milliseconds], t.[Bytes], t.[UnitPrice] FROM {{schema}}.[Track] AS t WHERE EXISTS (SELECT 1 FROM {{schema}}.[InvoiceLine] AS o WHERE o.[TrackId] = t.[Id] AND o.[InvoiceId] = @id)";
        return connection.Query<Track>(sql, new { id }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not stated by my interface and not reliably known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names come from ToTable calls; every table is written as {{schema}}.[Name] in SQL text and carries a Table attribute with Schema set to {{schema}}. The attribute is a framework type and needs no package; Dapper itself does not read it.",
    "Column names equal the property names; column types are inferred from the entity property types and the HasColumnType/HasMaxLength configuration (numeric(10, 2) as decimal, datetime as DateTime, nullable columns as nullable types). Column sets are the properties of each entity minus navigation properties.",
    "Navigation properties, the Convert and ConvertAsync methods, the IConvertModel interface, the ApiModel types, the repository interfaces, the Dispose methods and the ChinookContext with its mapping are not translated; they are not data access or need types not supplied. Mapping lives in the SQL text and in the Table attributes.",
    "Entity classes keep the namespace Chinook.Domain.Entities of the input, and the query classes are in the same namespace so that entity types need no using directive.",
    "Non-nullable string properties of NOT NULL columns are initialized to string.Empty to avoid nullable warnings; nullable columns map to nullable reference or value types.",
    "Query class names are the repository name followed by the query name (for example AlbumRepositoryGetAll), and each file is named after its class. Each method keeps the query name and the parameter names of the source.",
    "FindAsync is translated to a SELECT filtered on the primary key. The method shape requires a List, so it returns a list with zero or one element where EF returns an entity or null.",
    "A null id passed to AlbumRepository.GetById (int?) produces WHERE [Id] = NULL, which matches no row. This is assumed to match EF Core's FindAsync behaviour for a null key, which returns no entity.",
    "EmployeeRepository.GetReportsTo calls FindAsync on the id argument, so it returns the employee with that Id and not the manager. This behaviour is preserved as written in the source.",
    "InvoiceRepository.GetByEmployeeId and TrackRepository.GetByArtistId ignore their id argument and use the literals 5 in their predicates, as the source does. The id parameter is still passed with new { id } under its source name, and Dapper sends it although the SQL text does not reference it; SQL Server accepts unreferenced parameters.",
    "Any() over navigation collections is translated to EXISTS with the correlation given by the configured foreign keys: Playlist to PlaylistTrack by PlaylistId, Track to PlaylistTrack by TrackId, Track to InvoiceLine by TrackId, Invoice to Customer by CustomerId, and Track to Album by AlbumId.",
    "Comparisons of nullable columns with non-null values use plain equality; NULL never matches, as in the EF translation.",
    "No ORDER BY is added to any query, because the source specifies no order; row order is unspecified in both versions, but the same rows are returned.",
    "AsNoTrackingWithIdentityResolution has no effect on the rows returned: the queries are single-table or EXISTS-based, without joins, so no duplicate keys arise, and Dapper materializes new instances with no change tracking.",
    "Queries use the synchronous Dapper Query<T> extension on the given open IDbConnection and return the buffered list with ToList from System.Linq, which is an implicit using. The command timeout and transactions are the caller's concern.",
    "T-SQL identifiers are bracketed and the column lists are explicit; the date column is read as datetime with no conversion, in the UTC server time zone configured by the caller.",
    "The Table attribute in System.ComponentModel.DataAnnotations.Schema is part of the .NET 10 base class library and requires no extra package."
  ]
}
```