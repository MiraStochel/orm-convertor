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
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class AlbumRepositoryGetAll
{
    private const string Sql = "SELECT [Id], [Title], [ArtistId] FROM [{{schema}}].[Album]";

    public static List<Album> GetAll(IDbConnection connection)
        => new List<Album>(connection.Query<Album>(Sql, new { }));
}
```

FILE: AlbumRepositoryGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class AlbumRepositoryGetById
{
    private const string Sql = "SELECT [Id], [Title], [ArtistId] FROM [{{schema}}].[Album] WHERE [Id] = @id";

    public static List<Album> GetById(IDbConnection connection, int? id)
        => new List<Album>(connection.Query<Album>(Sql, new { id }));
}
```

FILE: AlbumRepositoryGetByArtistId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class AlbumRepositoryGetByArtistId
{
    private const string Sql = "SELECT [Id], [Title], [ArtistId] FROM [{{schema}}].[Album] WHERE [ArtistId] = @id";

    public static List<Album> GetByArtistId(IDbConnection connection, int id)
        => new List<Album>(connection.Query<Album>(Sql, new { id }));
}
```

FILE: ArtistRepositoryGetAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class ArtistRepositoryGetAll
{
    private const string Sql = "SELECT [Id], [Name] FROM [{{schema}}].[Artist]";

    public static List<Artist> GetAll(IDbConnection connection)
        => new List<Artist>(connection.Query<Artist>(Sql, new { }));
}
```

FILE: ArtistRepositoryGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class ArtistRepositoryGetById
{
    private const string Sql = "SELECT [Id], [Name] FROM [{{schema}}].[Artist] WHERE [Id] = @id";

    public static List<Artist> GetById(IDbConnection connection, int id)
        => new List<Artist>(connection.Query<Artist>(Sql, new { id }));
}
```

FILE: CustomerRepositoryGetAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class CustomerRepositoryGetAll
{
    private const string Sql = "SELECT [Id], [FirstName], [LastName], [Company], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email], [SupportRepId] FROM [{{schema}}].[Customer]";

    public static List<Customer> GetAll(IDbConnection connection)
        => new List<Customer>(connection.Query<Customer>(Sql, new { }));
}
```

FILE: CustomerRepositoryGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class CustomerRepositoryGetById
{
    private const string Sql = "SELECT [Id], [FirstName], [LastName], [Company], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email], [SupportRepId] FROM [{{schema}}].[Customer] WHERE [Id] = @id";

    public static List<Customer> GetById(IDbConnection connection, int id)
        => new List<Customer>(connection.Query<Customer>(Sql, new { id }));
}
```

FILE: CustomerRepositoryGetBySupportRepId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class CustomerRepositoryGetBySupportRepId
{
    private const string Sql = "SELECT [Id], [FirstName], [LastName], [Company], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email], [SupportRepId] FROM [{{schema}}].[Customer] WHERE [SupportRepId] = @id";

    public static List<Customer> GetBySupportRepId(IDbConnection connection, int id)
        => new List<Customer>(connection.Query<Customer>(Sql, new { id }));
}
```

FILE: EmployeeRepositoryGetAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetAll
{
    private const string Sql = "SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email] FROM [{{schema}}].[Employee]";

    public static List<Employee> GetAll(IDbConnection connection)
        => new List<Employee>(connection.Query<Employee>(Sql, new { }));
}
```

FILE: EmployeeRepositoryGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetById
{
    private const string Sql = "SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email] FROM [{{schema}}].[Employee] WHERE [Id] = @id";

    public static List<Employee> GetById(IDbConnection connection, int id)
        => new List<Employee>(connection.Query<Employee>(Sql, new { id }));
}
```

FILE: EmployeeRepositoryGetReportsTo.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetReportsTo
{
    private const string Sql = "SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email] FROM [{{schema}}].[Employee] WHERE [Id] = @id";

    public static List<Employee> GetReportsTo(IDbConnection connection, int id)
        => new List<Employee>(connection.Query<Employee>(Sql, new { id }));
}
```

FILE: EmployeeRepositoryGetDirectReports.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetDirectReports
{
    private const string Sql = "SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email] FROM [{{schema}}].[Employee] WHERE [ReportsTo] = @id";

    public static List<Employee> GetDirectReports(IDbConnection connection, int id)
        => new List<Employee>(connection.Query<Employee>(Sql, new { id }));
}
```

FILE: GenreRepositoryGetAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class GenreRepositoryGetAll
{
    private const string Sql = "SELECT [Id], [Name] FROM [{{schema}}].[Genre]";

    public static List<Genre> GetAll(IDbConnection connection)
        => new List<Genre>(connection.Query<Genre>(Sql, new { }));
}
```

FILE: GenreRepositoryGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class GenreRepositoryGetById
{
    private const string Sql = "SELECT [Id], [Name] FROM [{{schema}}].[Genre] WHERE [Id] = @id";

    public static List<Genre> GetById(IDbConnection connection, int id)
        => new List<Genre>(connection.Query<Genre>(Sql, new { id }));
}
```

FILE: InvoiceLineRepositoryGetAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetAll
{
    private const string Sql = "SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity] FROM [{{schema}}].[InvoiceLine]";

    public static List<InvoiceLine> GetAll(IDbConnection connection)
        => new List<InvoiceLine>(connection.Query<InvoiceLine>(Sql, new { }));
}
```

FILE: InvoiceLineRepositoryGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetById
{
    private const string Sql = "SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity] FROM [{{schema}}].[InvoiceLine] WHERE [Id] = @id";

    public static List<InvoiceLine> GetById(IDbConnection connection, int id)
        => new List<InvoiceLine>(connection.Query<InvoiceLine>(Sql, new { id }));
}
```

FILE: InvoiceLineRepositoryGetByInvoiceId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetByInvoiceId
{
    private const string Sql = "SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity] FROM [{{schema}}].[InvoiceLine] WHERE [InvoiceId] = @id";

    public static List<InvoiceLine> GetByInvoiceId(IDbConnection connection, int id)
        => new List<InvoiceLine>(connection.Query<InvoiceLine>(Sql, new { id }));
}
```

FILE: InvoiceLineRepositoryGetByTrackId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetByTrackId
{
    private const string Sql = "SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity] FROM [{{schema}}].[InvoiceLine] WHERE [TrackId] = @id";

    public static List<InvoiceLine> GetByTrackId(IDbConnection connection, int id)
        => new List<InvoiceLine>(connection.Query<InvoiceLine>(Sql, new { id }));
}
```

FILE: InvoiceRepositoryGetAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetAll
{
    private const string Sql = "SELECT [Id], [CustomerId], [InvoiceDate], [BillingAddress], [BillingCity], [BillingState], [BillingCountry], [BillingPostalCode], [Total] FROM [{{schema}}].[Invoice]";

    public static List<Invoice> GetAll(IDbConnection connection)
        => new List<Invoice>(connection.Query<Invoice>(Sql, new { }));
}
```

FILE: InvoiceRepositoryGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetById
{
    private const string Sql = "SELECT [Id], [CustomerId], [InvoiceDate], [BillingAddress], [BillingCity], [BillingState], [BillingCountry], [BillingPostalCode], [Total] FROM [{{schema}}].[Invoice] WHERE [Id] = @id";

    public static List<Invoice> GetById(IDbConnection connection, int id)
        => new List<Invoice>(connection.Query<Invoice>(Sql, new { id }));
}
```

FILE: InvoiceRepositoryGetByEmployeeId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetByEmployeeId
{
    private const string Sql = "SELECT i.[Id], i.[CustomerId], i.[InvoiceDate], i.[BillingAddress], i.[BillingCity], i.[BillingState], i.[BillingCountry], i.[BillingPostalCode], i.[Total] FROM [{{schema}}].[Invoice] AS i WHERE EXISTS (SELECT 1 FROM [{{schema}}].[Customer] AS c WHERE c.[Id] = i.[CustomerId] AND c.[SupportRepId] = 5)";

    public static List<Invoice> GetByEmployeeId(IDbConnection connection, int id)
        => new List<Invoice>(connection.Query<Invoice>(Sql, new { }));
}
```

FILE: InvoiceRepositoryGetByCustomerId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetByCustomerId
{
    private const string Sql = "SELECT [Id], [CustomerId], [InvoiceDate], [BillingAddress], [BillingCity], [BillingState], [BillingCountry], [BillingPostalCode], [Total] FROM [{{schema}}].[Invoice] WHERE [CustomerId] = @id";

    public static List<Invoice> GetByCustomerId(IDbConnection connection, int id)
        => new List<Invoice>(connection.Query<Invoice>(Sql, new { id }));
}
```

FILE: MediaTypeRepositoryGetAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepositoryGetAll
{
    private const string Sql = "SELECT [Id], [Name] FROM [{{schema}}].[MediaType]";

    public static List<MediaType> GetAll(IDbConnection connection)
        => new List<MediaType>(connection.Query<MediaType>(Sql, new { }));
}
```

FILE: MediaTypeRepositoryGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepositoryGetById
{
    private const string Sql = "SELECT [Id], [Name] FROM [{{schema}}].[MediaType] WHERE [Id] = @id";

    public static List<MediaType> GetById(IDbConnection connection, int id)
        => new List<MediaType>(connection.Query<MediaType>(Sql, new { id }));
}
```

FILE: PlaylistRepositoryGetAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetAll
{
    private const string Sql = "SELECT [Id], [Name] FROM [{{schema}}].[Playlist]";

    public static List<Playlist> GetAll(IDbConnection connection)
        => new List<Playlist>(connection.Query<Playlist>(Sql, new { }));
}
```

FILE: PlaylistRepositoryGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetById
{
    private const string Sql = "SELECT [Id], [Name] FROM [{{schema}}].[Playlist] WHERE [Id] = @id";

    public static List<Playlist> GetById(IDbConnection connection, int id)
        => new List<Playlist>(connection.Query<Playlist>(Sql, new { id }));
}
```

FILE: PlaylistRepositoryGetByTrackId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetByTrackId
{
    private const string Sql = "SELECT p.[Id], p.[Name] FROM [{{schema}}].[Playlist] AS p WHERE EXISTS (SELECT 1 FROM [{{schema}}].[PlaylistTrack] AS pt WHERE pt.[PlaylistId] = p.[Id] AND pt.[TrackId] = @id)";

    public static List<Playlist> GetByTrackId(IDbConnection connection, int id)
        => new List<Playlist>(connection.Query<Playlist>(Sql, new { id }));
}
```

FILE: TrackRepositoryGetAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetAll
{
    private const string Sql = "SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice] FROM [{{schema}}].[Track]";

    public static List<Track> GetAll(IDbConnection connection)
        => new List<Track>(connection.Query<Track>(Sql, new { }));
}
```

FILE: TrackRepositoryGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetById
{
    private const string Sql = "SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice] FROM [{{schema}}].[Track] WHERE [Id] = @id";

    public static List<Track> GetById(IDbConnection connection, int id)
        => new List<Track>(connection.Query<Track>(Sql, new { id }));
}
```

FILE: TrackRepositoryGetByAlbumId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByAlbumId
{
    private const string Sql = "SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice] FROM [{{schema}}].[Track] WHERE [AlbumId] = @id";

    public static List<Track> GetByAlbumId(IDbConnection connection, int id)
        => new List<Track>(connection.Query<Track>(Sql, new { id }));
}
```

FILE: TrackRepositoryGetByGenreId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByGenreId
{
    private const string Sql = "SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice] FROM [{{schema}}].[Track] WHERE [GenreId] = @id";

    public static List<Track> GetByGenreId(IDbConnection connection, int id)
        => new List<Track>(connection.Query<Track>(Sql, new { id }));
}
```

FILE: TrackRepositoryGetByMediaTypeId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByMediaTypeId
{
    private const string Sql = "SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice] FROM [{{schema}}].[Track] WHERE [MediaTypeId] = @id";

    public static List<Track> GetByMediaTypeId(IDbConnection connection, int id)
        => new List<Track>(connection.Query<Track>(Sql, new { id }));
}
```

FILE: TrackRepositoryGetByPlaylistId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByPlaylistId
{
    private const string Sql = "SELECT t.[Id], t.[Name], t.[AlbumId], t.[MediaTypeId], t.[GenreId], t.[Composer], t.[Milliseconds], t.[Bytes], t.[UnitPrice] FROM [{{schema}}].[Track] AS t WHERE EXISTS (SELECT 1 FROM [{{schema}}].[PlaylistTrack] AS pt WHERE pt.[TrackId] = t.[Id] AND pt.[PlaylistId] = @id)";

    public static List<Track> GetByPlaylistId(IDbConnection connection, int id)
        => new List<Track>(connection.Query<Track>(Sql, new { id }));
}
```

FILE: TrackRepositoryGetByArtistId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByArtistId
{
    private const string Sql = "SELECT t.[Id], t.[Name], t.[AlbumId], t.[MediaTypeId], t.[GenreId], t.[Composer], t.[Milliseconds], t.[Bytes], t.[UnitPrice] FROM [{{schema}}].[Track] AS t WHERE EXISTS (SELECT 1 FROM [{{schema}}].[Album] AS a WHERE a.[Id] = t.[AlbumId] AND a.[ArtistId] = 5)";

    public static List<Track> GetByArtistId(IDbConnection connection, int id)
        => new List<Track>(connection.Query<Track>(Sql, new { }));
}
```

FILE: TrackRepositoryGetByInvoiceId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByInvoiceId
{
    private const string Sql = "SELECT t.[Id], t.[Name], t.[AlbumId], t.[MediaTypeId], t.[GenreId], t.[Composer], t.[Milliseconds], t.[Bytes], t.[UnitPrice] FROM [{{schema}}].[Track] AS t WHERE EXISTS (SELECT 1 FROM [{{schema}}].[InvoiceLine] AS il WHERE il.[TrackId] = t.[Id] AND il.[InvoiceId] = @id)";

    public static List<Track> GetByInvoiceId(IDbConnection connection, int id)
        => new List<Track>(connection.Query<Track>(Sql, new { id }));
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input namespace Chinook.Domain.Entities is kept for the entity files, and the query files use the same namespace, since the rules name the namespace of the input where it has one.",
    "Entity classes carry only the column properties. Navigation properties, the Convert/ConvertAsync methods, the IConvertModel interface and the Chinook.Domain.Converters and ApiModels usings were dropped, because they are not columns and the referenced types are not part of the input.",
    "Each entity has a [Table(..., Schema = \"{{schema}}\")] attribute. Dapper does not need it; it only documents the mapping.",
    "Non-nullable reference properties are initialised to string.Empty to avoid nullable warnings. Other nullability follows the NOT NULL constraints of the tables (for example Track.Bytes is int?, Track.Name is string).",
    "One query class per file, named Repository name plus method name (for example AlbumRepositoryGetAll), because each file declares its own static class in the shared namespace and the names must be unique.",
    "Every query method returns List<T>, as the required signature says, even where the source returns a single entity (GetById, FindAsync-based methods, GetReportsTo). Those methods return zero or one row.",
    "Every query method takes IDbConnection connection first and then the source parameters under their source names (id; Album.GetById keeps int? id).",
    "FindAsync(id) was translated as WHERE [Id] = @id on the primary key. Navigation-based Any(...) tests were translated as EXISTS subqueries, not joins, so that no row is duplicated. The AsNoTrackingWithIdentityResolution calls have no effect on the row set and were not translated.",
    "InvoiceRepository.GetByEmployeeId ignores its id parameter in the source and filters on SupportRepId == 5. The translation keeps the literal 5 and leaves the id parameter unused in the signature, so the returned rows match the source.",
    "TrackRepository.GetByArtistId also ignores its id parameter in the source and filters on ArtistId == 5. The translation keeps the literal 5, and the id parameter is unused for the same reason.",
    "EmployeeRepository.GetReportsTo takes the employee whose Id equals id, exactly as the source's FindAsync(id) does. It does not return the manager. The translation keeps that behaviour.",
    "AlbumRepository.GetById(int? id) with a null id: the translation sends a NULL parameter, so WHERE [Id] = NULL returns no rows and the result is an empty list. I did not verify how FindAsync(null) behaves in EF Core 10, so the two may differ in the exception case.",
    "No ORDER BY was added, because the source has none. Row order is unspecified in both versions; only the set of rows is intended to match.",
    "Column lists are explicit, not SELECT *. Column names equal property names, so Dapper's default case-insensitive mapping applies without any configuration.",
    "Dapper's default buffered Query<T> is used, and the result is wrapped with new List<T>(...), which avoids depending on System.Linq.",
    "No command timeout is passed to Dapper, so the command default applies. The caller states 120 seconds, and the translation neither configures nor changes it.",
    "The session and environment are taken as given. No transaction is begun, and no DDL, schema generation or validation is written. Indexes, constraint names and the Relational:Collation annotation of the input were not translated, because they do not affect which rows are read.",
    "The translation of EF queries that sort or page does not arise here: none of the source queries has a Skip, Take, OrderBy or projection, so every result is an entity list and no List<dynamic> is needed."
  ]
}
```