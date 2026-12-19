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

public static class AlbumGetAll
{
    private const string Sql = "SELECT [Id], [Title], [ArtistId] FROM [{{schema}}].[Album]";

    public static List<Album> GetAll(IDbConnection connection) =>
        connection.Query<Album>(Sql).ToList();
}
```

FILE: AlbumGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class AlbumGetById
{
    private const string Sql = "SELECT [Id], [Title], [ArtistId] FROM [{{schema}}].[Album] WHERE [Id] = @id";

    public static List<Album> GetById(IDbConnection connection, int? id) =>
        connection.Query<Album>(Sql, new { id }).ToList();
}
```

FILE: AlbumGetByArtistId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class AlbumGetByArtistId
{
    private const string Sql = "SELECT [Id], [Title], [ArtistId] FROM [{{schema}}].[Album] WHERE [ArtistId] = @id";

    public static List<Album> GetByArtistId(IDbConnection connection, int id) =>
        connection.Query<Album>(Sql, new { id }).ToList();
}
```

FILE: ArtistGetAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class ArtistGetAll
{
    private const string Sql = "SELECT [Id], [Name] FROM [{{schema}}].[Artist]";

    public static List<Artist> GetAll(IDbConnection connection) =>
        connection.Query<Artist>(Sql).ToList();
}
```

FILE: ArtistGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class ArtistGetById
{
    private const string Sql = "SELECT [Id], [Name] FROM [{{schema}}].[Artist] WHERE [Id] = @id";

    public static List<Artist> GetById(IDbConnection connection, int id) =>
        connection.Query<Artist>(Sql, new { id }).ToList();
}
```

FILE: CustomerGetAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class CustomerGetAll
{
    private const string Sql = "SELECT [Id], [FirstName], [LastName], [Company], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email], [SupportRepId] FROM [{{schema}}].[Customer]";

    public static List<Customer> GetAll(IDbConnection connection) =>
        connection.Query<Customer>(Sql).ToList();
}
```

FILE: CustomerGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class CustomerGetById
{
    private const string Sql = "SELECT [Id], [FirstName], [LastName], [Company], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email], [SupportRepId] FROM [{{schema}}].[Customer] WHERE [Id] = @id";

    public static List<Customer> GetById(IDbConnection connection, int id) =>
        connection.Query<Customer>(Sql, new { id }).ToList();
}
```

FILE: CustomerGetBySupportRepId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class CustomerGetBySupportRepId
{
    private const string Sql = "SELECT [Id], [FirstName], [LastName], [Company], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email], [SupportRepId] FROM [{{schema}}].[Customer] WHERE [SupportRepId] = @id";

    public static List<Customer> GetBySupportRepId(IDbConnection connection, int id) =>
        connection.Query<Customer>(Sql, new { id }).ToList();
}
```

FILE: EmployeeGetAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class EmployeeGetAll
{
    private const string Sql = "SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email] FROM [{{schema}}].[Employee]";

    public static List<Employee> GetAll(IDbConnection connection) =>
        connection.Query<Employee>(Sql).ToList();
}
```

FILE: EmployeeGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class EmployeeGetById
{
    private const string Sql = "SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email] FROM [{{schema}}].[Employee] WHERE [Id] = @id";

    public static List<Employee> GetById(IDbConnection connection, int id) =>
        connection.Query<Employee>(Sql, new { id }).ToList();
}
```

FILE: EmployeeGetReportsTo.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class EmployeeGetReportsTo
{
    // The source looks the employee up by its key (FindAsync(id)), so this selects Id = @id.
    private const string Sql = "SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email] FROM [{{schema}}].[Employee] WHERE [Id] = @id";

    public static List<Employee> GetReportsTo(IDbConnection connection, int id) =>
        connection.Query<Employee>(Sql, new { id }).ToList();
}
```

FILE: EmployeeGetDirectReports.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class EmployeeGetDirectReports
{
    private const string Sql = "SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email] FROM [{{schema}}].[Employee] WHERE [ReportsTo] = @id";

    public static List<Employee> GetDirectReports(IDbConnection connection, int id) =>
        connection.Query<Employee>(Sql, new { id }).ToList();
}
```

FILE: GenreGetAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class GenreGetAll
{
    private const string Sql = "SELECT [Id], [Name] FROM [{{schema}}].[Genre]";

    public static List<Genre> GetAll(IDbConnection connection) =>
        connection.Query<Genre>(Sql).ToList();
}
```

FILE: GenreGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class GenreGetById
{
    private const string Sql = "SELECT [Id], [Name] FROM [{{schema}}].[Genre] WHERE [Id] = @id";

    public static List<Genre> GetById(IDbConnection connection, int id) =>
        connection.Query<Genre>(Sql, new { id }).ToList();
}
```

FILE: InvoiceLineGetAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetAll
{
    private const string Sql = "SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity] FROM [{{schema}}].[InvoiceLine]";

    public static List<InvoiceLine> GetAll(IDbConnection connection) =>
        connection.Query<InvoiceLine>(Sql).ToList();
}
```

FILE: InvoiceLineGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetById
{
    private const string Sql = "SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity] FROM [{{schema}}].[InvoiceLine] WHERE [Id] = @id";

    public static List<InvoiceLine> GetById(IDbConnection connection, int id) =>
        connection.Query<InvoiceLine>(Sql, new { id }).ToList();
}
```

FILE: InvoiceLineGetByInvoiceId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetByInvoiceId
{
    private const string Sql = "SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity] FROM [{{schema}}].[InvoiceLine] WHERE [InvoiceId] = @id";

    public static List<InvoiceLine> GetByInvoiceId(IDbConnection connection, int id) =>
        connection.Query<InvoiceLine>(Sql, new { id }).ToList();
}
```

FILE: InvoiceLineGetByTrackId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetByTrackId
{
    private const string Sql = "SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity] FROM [{{schema}}].[InvoiceLine] WHERE [TrackId] = @id";

    public static List<InvoiceLine> GetByTrackId(IDbConnection connection, int id) =>
        connection.Query<InvoiceLine>(Sql, new { id }).ToList();
}
```

FILE: InvoiceGetAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class InvoiceGetAll
{
    private const string Sql = "SELECT [Id], [CustomerId], [InvoiceDate], [BillingAddress], [BillingCity], [BillingState], [BillingCountry], [BillingPostalCode], [Total] FROM [{{schema}}].[Invoice]";

    public static List<Invoice> GetAll(IDbConnection connection) =>
        connection.Query<Invoice>(Sql).ToList();
}
```

FILE: InvoiceGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class InvoiceGetById
{
    private const string Sql = "SELECT [Id], [CustomerId], [InvoiceDate], [BillingAddress], [BillingCity], [BillingState], [BillingCountry], [BillingPostalCode], [Total] FROM [{{schema}}].[Invoice] WHERE [Id] = @id";

    public static List<Invoice> GetById(IDbConnection connection, int id) =>
        connection.Query<Invoice>(Sql, new { id }).ToList();
}
```

FILE: InvoiceGetByEmployeeId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class InvoiceGetByEmployeeId
{
    // The source compares SupportRepId with the literal 5 and ignores its id parameter; the translation keeps that.
    private const string Sql = "SELECT [Id], [CustomerId], [InvoiceDate], [BillingAddress], [BillingCity], [BillingState], [BillingCountry], [BillingPostalCode], [Total] FROM [{{schema}}].[Invoice] AS i WHERE EXISTS (SELECT 1 FROM [{{schema}}].[Customer] AS c WHERE c.[Id] = i.[CustomerId] AND c.[SupportRepId] = 5)";

    public static List<Invoice> GetByEmployeeId(IDbConnection connection, int id) =>
        connection.Query<Invoice>(Sql).ToList();
}
```

FILE: InvoiceGetByCustomerId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class InvoiceGetByCustomerId
{
    private const string Sql = "SELECT [Id], [CustomerId], [InvoiceDate], [BillingAddress], [BillingCity], [BillingState], [BillingCountry], [BillingPostalCode], [Total] FROM [{{schema}}].[Invoice] WHERE [CustomerId] = @id";

    public static List<Invoice> GetByCustomerId(IDbConnection connection, int id) =>
        connection.Query<Invoice>(Sql, new { id }).ToList();
}
```

FILE: MediaTypeGetAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class MediaTypeGetAll
{
    private const string Sql = "SELECT [Id], [Name] FROM [{{schema}}].[MediaType]";

    public static List<MediaType> GetAll(IDbConnection connection) =>
        connection.Query<MediaType>(Sql).ToList();
}
```

FILE: MediaTypeGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class MediaTypeGetById
{
    private const string Sql = "SELECT [Id], [Name] FROM [{{schema}}].[MediaType] WHERE [Id] = @id";

    public static List<MediaType> GetById(IDbConnection connection, int id) =>
        connection.Query<MediaType>(Sql, new { id }).ToList();
}
```

FILE: PlaylistGetAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class PlaylistGetAll
{
    private const string Sql = "SELECT [Id], [Name] FROM [{{schema}}].[Playlist]";

    public static List<Playlist> GetAll(IDbConnection connection) =>
        connection.Query<Playlist>(Sql).ToList();
}
```

FILE: PlaylistGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class PlaylistGetById
{
    private const string Sql = "SELECT [Id], [Name] FROM [{{schema}}].[Playlist] WHERE [Id] = @id";

    public static List<Playlist> GetById(IDbConnection connection, int id) =>
        connection.Query<Playlist>(Sql, new { id }).ToList();
}
```

FILE: PlaylistGetByTrackId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class PlaylistGetByTrackId
{
    private const string Sql = "SELECT [Id], [Name] FROM [{{schema}}].[Playlist] AS p WHERE EXISTS (SELECT 1 FROM [{{schema}}].[PlaylistTrack] AS pt WHERE pt.[PlaylistId] = p.[Id] AND pt.[TrackId] = @id)";

    public static List<Playlist> GetByTrackId(IDbConnection connection, int id) =>
        connection.Query<Playlist>(Sql, new { id }).ToList();
}
```

FILE: TrackGetAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class TrackGetAll
{
    private const string Sql = "SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice] FROM [{{schema}}].[Track]";

    public static List<Track> GetAll(IDbConnection connection) =>
        connection.Query<Track>(Sql).ToList();
}
```

FILE: TrackGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class TrackGetById
{
    private const string Sql = "SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice] FROM [{{schema}}].[Track] WHERE [Id] = @id";

    public static List<Track> GetById(IDbConnection connection, int id) =>
        connection.Query<Track>(Sql, new { id }).ToList();
}
```

FILE: TrackGetByAlbumId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class TrackGetByAlbumId
{
    private const string Sql = "SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice] FROM [{{schema}}].[Track] WHERE [AlbumId] = @id";

    public static List<Track> GetByAlbumId(IDbConnection connection, int id) =>
        connection.Query<Track>(Sql, new { id }).ToList();
}
```

FILE: TrackGetByGenreId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class TrackGetByGenreId
{
    private const string Sql = "SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice] FROM [{{schema}}].[Track] WHERE [GenreId] = @id";

    public static List<Track> GetByGenreId(IDbConnection connection, int id) =>
        connection.Query<Track>(Sql, new { id }).ToList();
}
```

FILE: TrackGetByMediaTypeId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class TrackGetByMediaTypeId
{
    private const string Sql = "SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice] FROM [{{schema}}].[Track] WHERE [MediaTypeId] = @id";

    public static List<Track> GetByMediaTypeId(IDbConnection connection, int id) =>
        connection.Query<Track>(Sql, new { id }).ToList();
}
```

FILE: TrackGetByPlaylistId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class TrackGetByPlaylistId
{
    private const string Sql = "SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice] FROM [{{schema}}].[Track] AS t WHERE EXISTS (SELECT 1 FROM [{{schema}}].[PlaylistTrack] AS p WHERE p.[TrackId] = t.[Id] AND p.[PlaylistId] = @id)";

    public static List<Track> GetByPlaylistId(IDbConnection connection, int id) =>
        connection.Query<Track>(Sql, new { id }).ToList();
}
```

FILE: TrackGetByArtistId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class TrackGetByArtistId
{
    // The source compares ArtistId with the literal 5 and ignores its id parameter; the translation keeps that.
    private const string Sql = "SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice] FROM [{{schema}}].[Track] AS t WHERE EXISTS (SELECT 1 FROM [{{schema}}].[Album] AS a WHERE a.[Id] = t.[AlbumId] AND a.[ArtistId] = 5)";

    public static List<Track> GetByArtistId(IDbConnection connection, int id) =>
        connection.Query<Track>(Sql).ToList();
}
```

FILE: TrackGetByInvoiceId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class TrackGetByInvoiceId
{
    private const string Sql = "SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice] FROM [{{schema}}].[Track] AS t WHERE EXISTS (SELECT 1 FROM [{{schema}}].[InvoiceLine] AS il WHERE il.[TrackId] = t.[Id] AND il.[InvoiceId] = @id)";

    public static List<Track> GetByInvoiceId(IDbConnection connection, int id) =>
        connection.Query<Track>(Sql, new { id }).ToList();
}
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact model version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes keep only the column properties; the navigation properties, the Convert and ConvertAsync methods and the IConvertModel interface are dropped, because the ApiModels and converters are not part of the input.",
    "Entity and query files use the namespace Chinook.Domain.Entities of the input's entities, so the query files can name the entity types without a using directive.",
    "Each entity carries a Table attribute with the schema placeholder; each SQL text qualifies every table with the schema placeholder in square brackets.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; nullable columns map to nullable C# types as in the input.",
    "Each query method returns List of the entity type, as the required method shape demands; the GetById methods return a list of zero or one element, since Id is the primary key.",
    "The GetById methods of AlbumRepository take int? id, as in the input. With a null id the SQL compares Id with NULL and returns no rows; the EF FindAsync call with a null key may behave differently (possibly throwing), which this translation does not reproduce.",
    "FindAsync on a key is translated to WHERE Id = @id on the table of the entity.",
    "EmployeeGetReportsTo keeps the source behaviour: FindAsync(id) on Employees returns the employee with that Id, not the manager, so the SQL selects Id = @id.",
    "InvoiceGetByEmployeeId keeps the literal 5 of the source: the rows are the invoices of customers whose SupportRepId is 5, and the id parameter is accepted but not used, so the rows are the same as the source returns.",
    "TrackGetByArtistId keeps the literal 5 of the source: the rows are the tracks whose album has ArtistId 5, and the id parameter is accepted but not used.",
    "The correlated EXISTS subqueries replace the Any calls of the source and the navigation-based SelectMany and projection rewrites in the input; they return the same rows without duplicates.",
    "No ORDER BY is added, because the source has none; the order of the rows is unspecified in both versions.",
    "The write methods (Exists, Add, Update, Delete) and the Dispose methods are not translated, because the input leaves them out and the task needs only the read queries.",
    "The query methods take the parameters as the source names them, and the anonymous parameter objects use the same names, so Dapper binds them to the @-parameters of the SQL.",
    "Explicit column lists match the column names of the tables, so Dapper maps them to the properties by name.",
    "The identity resolution and tracking of the source have no counterpart in Dapper and are not reproduced.",
    "The tables are assumed to exist in the schema given by the placeholder and to have the columns of the excerpt."
  ]
}
```