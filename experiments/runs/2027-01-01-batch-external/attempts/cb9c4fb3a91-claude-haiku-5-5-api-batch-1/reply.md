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
    public static List<Album> GetAll(IDbConnection connection)
    {
        const string sql = "SELECT [Id], [Title], [ArtistId] FROM [{{schema}}].[Album]";
        return connection.Query<Album>(sql).ToList();
    }
}
```

FILE: AlbumRepositoryGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class AlbumRepositoryGetById
{
    public static List<Album> GetById(IDbConnection connection, int? id)
    {
        const string sql = "SELECT [Id], [Title], [ArtistId] FROM [{{schema}}].[Album] WHERE [Id] = @id";
        return connection.Query<Album>(sql, new { id }).ToList();
    }
}
```

FILE: AlbumRepositoryGetByArtistId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class AlbumRepositoryGetByArtistId
{
    public static List<Album> GetByArtistId(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [Title], [ArtistId] FROM [{{schema}}].[Album] WHERE [ArtistId] = @id";
        return connection.Query<Album>(sql, new { id }).ToList();
    }
}
```

FILE: ArtistRepositoryGetAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class ArtistRepositoryGetAll
{
    public static List<Artist> GetAll(IDbConnection connection)
    {
        const string sql = "SELECT [Id], [Name] FROM [{{schema}}].[Artist]";
        return connection.Query<Artist>(sql).ToList();
    }
}
```

FILE: ArtistRepositoryGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class ArtistRepositoryGetById
{
    public static List<Artist> GetById(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [Name] FROM [{{schema}}].[Artist] WHERE [Id] = @id";
        return connection.Query<Artist>(sql, new { id }).ToList();
    }
}
```

FILE: CustomerRepositoryGetAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class CustomerRepositoryGetAll
{
    public static List<Customer> GetAll(IDbConnection connection)
    {
        const string sql = "SELECT [Id], [FirstName], [LastName], [Company], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email], [SupportRepId] FROM [{{schema}}].[Customer]";
        return connection.Query<Customer>(sql).ToList();
    }
}
```

FILE: CustomerRepositoryGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class CustomerRepositoryGetById
{
    public static List<Customer> GetById(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [FirstName], [LastName], [Company], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email], [SupportRepId] FROM [{{schema}}].[Customer] WHERE [Id] = @id";
        return connection.Query<Customer>(sql, new { id }).ToList();
    }
}
```

FILE: CustomerRepositoryGetBySupportRepId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class CustomerRepositoryGetBySupportRepId
{
    public static List<Customer> GetBySupportRepId(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [FirstName], [LastName], [Company], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email], [SupportRepId] FROM [{{schema}}].[Customer] WHERE [SupportRepId] = @id";
        return connection.Query<Customer>(sql, new { id }).ToList();
    }
}
```

FILE: EmployeeRepositoryGetAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetAll
{
    public static List<Employee> GetAll(IDbConnection connection)
    {
        const string sql = "SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email] FROM [{{schema}}].[Employee]";
        return connection.Query<Employee>(sql).ToList();
    }
}
```

FILE: EmployeeRepositoryGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetById
{
    public static List<Employee> GetById(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email] FROM [{{schema}}].[Employee] WHERE [Id] = @id";
        return connection.Query<Employee>(sql, new { id }).ToList();
    }
}
```

FILE: EmployeeRepositoryGetReportsTo.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetReportsTo
{
    public static List<Employee> GetReportsTo(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email] FROM [{{schema}}].[Employee] WHERE [Id] = @id";
        return connection.Query<Employee>(sql, new { id }).ToList();
    }
}
```

FILE: EmployeeRepositoryGetDirectReports.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetDirectReports
{
    public static List<Employee> GetDirectReports(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email] FROM [{{schema}}].[Employee] WHERE [ReportsTo] = @id";
        return connection.Query<Employee>(sql, new { id }).ToList();
    }
}
```

FILE: GenreRepositoryGetAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class GenreRepositoryGetAll
{
    public static List<Genre> GetAll(IDbConnection connection)
    {
        const string sql = "SELECT [Id], [Name] FROM [{{schema}}].[Genre]";
        return connection.Query<Genre>(sql).ToList();
    }
}
```

FILE: GenreRepositoryGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class GenreRepositoryGetById
{
    public static List<Genre> GetById(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [Name] FROM [{{schema}}].[Genre] WHERE [Id] = @id";
        return connection.Query<Genre>(sql, new { id }).ToList();
    }
}
```

FILE: InvoiceRepositoryGetAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetAll
{
    public static List<Invoice> GetAll(IDbConnection connection)
    {
        const string sql = "SELECT [Id], [CustomerId], [InvoiceDate], [BillingAddress], [BillingCity], [BillingState], [BillingCountry], [BillingPostalCode], [Total] FROM [{{schema}}].[Invoice]";
        return connection.Query<Invoice>(sql).ToList();
    }
}
```

FILE: InvoiceRepositoryGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetById
{
    public static List<Invoice> GetById(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [CustomerId], [InvoiceDate], [BillingAddress], [BillingCity], [BillingState], [BillingCountry], [BillingPostalCode], [Total] FROM [{{schema}}].[Invoice] WHERE [Id] = @id";
        return connection.Query<Invoice>(sql, new { id }).ToList();
    }
}
```

FILE: InvoiceRepositoryGetByEmployeeId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetByEmployeeId
{
    public static List<Invoice> GetByEmployeeId(IDbConnection connection, int id)
    {
        const string sql = "SELECT [i].[Id], [i].[CustomerId], [i].[InvoiceDate], [i].[BillingAddress], [i].[BillingCity], [i].[BillingState], [i].[BillingCountry], [i].[BillingPostalCode], [i].[Total] FROM [{{schema}}].[Invoice] AS [i] WHERE EXISTS (SELECT 1 FROM [{{schema}}].[Customer] AS [c] WHERE [c].[Id] = [i].[CustomerId] AND [c].[SupportRepId] = 5)";
        return connection.Query<Invoice>(sql, new { id }).ToList();
    }
}
```

FILE: InvoiceRepositoryGetByCustomerId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetByCustomerId
{
    public static List<Invoice> GetByCustomerId(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [CustomerId], [InvoiceDate], [BillingAddress], [BillingCity], [BillingState], [BillingCountry], [BillingPostalCode], [Total] FROM [{{schema}}].[Invoice] WHERE [CustomerId] = @id";
        return connection.Query<Invoice>(sql, new { id }).ToList();
    }
}
```

FILE: InvoiceLineRepositoryGetAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetAll
{
    public static List<InvoiceLine> GetAll(IDbConnection connection)
    {
        const string sql = "SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity] FROM [{{schema}}].[InvoiceLine]";
        return connection.Query<InvoiceLine>(sql).ToList();
    }
}
```

FILE: InvoiceLineRepositoryGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetById
{
    public static List<InvoiceLine> GetById(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity] FROM [{{schema}}].[InvoiceLine] WHERE [Id] = @id";
        return connection.Query<InvoiceLine>(sql, new { id }).ToList();
    }
}
```

FILE: InvoiceLineRepositoryGetByInvoiceId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetByInvoiceId
{
    public static List<InvoiceLine> GetByInvoiceId(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity] FROM [{{schema}}].[InvoiceLine] WHERE [InvoiceId] = @id";
        return connection.Query<InvoiceLine>(sql, new { id }).ToList();
    }
}
```

FILE: InvoiceLineRepositoryGetByTrackId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetByTrackId
{
    public static List<InvoiceLine> GetByTrackId(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity] FROM [{{schema}}].[InvoiceLine] WHERE [TrackId] = @id";
        return connection.Query<InvoiceLine>(sql, new { id }).ToList();
    }
}
```

FILE: MediaTypeRepositoryGetAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepositoryGetAll
{
    public static List<MediaType> GetAll(IDbConnection connection)
    {
        const string sql = "SELECT [Id], [Name] FROM [{{schema}}].[MediaType]";
        return connection.Query<MediaType>(sql).ToList();
    }
}
```

FILE: MediaTypeRepositoryGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepositoryGetById
{
    public static List<MediaType> GetById(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [Name] FROM [{{schema}}].[MediaType] WHERE [Id] = @id";
        return connection.Query<MediaType>(sql, new { id }).ToList();
    }
}
```

FILE: PlaylistRepositoryGetAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetAll
{
    public static List<Playlist> GetAll(IDbConnection connection)
    {
        const string sql = "SELECT [Id], [Name] FROM [{{schema}}].[Playlist]";
        return connection.Query<Playlist>(sql).ToList();
    }
}
```

FILE: PlaylistRepositoryGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetById
{
    public static List<Playlist> GetById(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [Name] FROM [{{schema}}].[Playlist] WHERE [Id] = @id";
        return connection.Query<Playlist>(sql, new { id }).ToList();
    }
}
```

FILE: PlaylistRepositoryGetByTrackId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetByTrackId
{
    public static List<Playlist> GetByTrackId(IDbConnection connection, int id)
    {
        const string sql = "SELECT [p].[Id], [p].[Name] FROM [{{schema}}].[Playlist] AS [p] WHERE EXISTS (SELECT 1 FROM [{{schema}}].[PlaylistTrack] AS [pt] WHERE [pt].[PlaylistId] = [p].[Id] AND [pt].[TrackId] = @id)";
        return connection.Query<Playlist>(sql, new { id }).ToList();
    }
}
```

FILE: TrackRepositoryGetAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetAll
{
    public static List<Track> GetAll(IDbConnection connection)
    {
        const string sql = "SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice] FROM [{{schema}}].[Track]";
        return connection.Query<Track>(sql).ToList();
    }
}
```

FILE: TrackRepositoryGetById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetById
{
    public static List<Track> GetById(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice] FROM [{{schema}}].[Track] WHERE [Id] = @id";
        return connection.Query<Track>(sql, new { id }).ToList();
    }
}
```

FILE: TrackRepositoryGetByAlbumId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByAlbumId
{
    public static List<Track> GetByAlbumId(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice] FROM [{{schema}}].[Track] WHERE [AlbumId] = @id";
        return connection.Query<Track>(sql, new { id }).ToList();
    }
}
```

FILE: TrackRepositoryGetByGenreId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByGenreId
{
    public static List<Track> GetByGenreId(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice] FROM [{{schema}}].[Track] WHERE [GenreId] = @id";
        return connection.Query<Track>(sql, new { id }).ToList();
    }
}
```

FILE: TrackRepositoryGetByMediaTypeId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByMediaTypeId
{
    public static List<Track> GetByMediaTypeId(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice] FROM [{{schema}}].[Track] WHERE [MediaTypeId] = @id";
        return connection.Query<Track>(sql, new { id }).ToList();
    }
}
```

FILE: TrackRepositoryGetByPlaylistId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByPlaylistId
{
    public static List<Track> GetByPlaylistId(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice] FROM [{{schema}}].[Track] AS [t] WHERE EXISTS (SELECT 1 FROM [{{schema}}].[PlaylistTrack] AS [pt] WHERE [pt].[TrackId] = [t].[Id] AND [pt].[PlaylistId] = @id)";
        return connection.Query<Track>(sql, new { id }).ToList();
    }
}
```

FILE: TrackRepositoryGetByArtistId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByArtistId
{
    public static List<Track> GetByArtistId(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice] FROM [{{schema}}].[Track] AS [t] WHERE EXISTS (SELECT 1 FROM [{{schema}}].[Album] AS [a] WHERE [a].[Id] = [t].[AlbumId] AND [a].[ArtistId] = 5)";
        return connection.Query<Track>(sql, new { id }).ToList();
    }
}
```

FILE: TrackRepositoryGetByInvoiceId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByInvoiceId
{
    public static List<Track> GetByInvoiceId(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice] FROM [{{schema}}].[Track] AS [t] WHERE EXISTS (SELECT 1 FROM [{{schema}}].[InvoiceLine] AS [il] WHERE [il].[TrackId] = [t].[Id] AND [il].[InvoiceId] = @id)";
        return connection.Query<Track>(sql, new { id }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes keep only the column properties; navigation properties, the virtual collections, the Convert/ConvertAsync methods and the IConvertModel interface and ApiModel types (not supplied) are dropped, since Dapper maps columns only.",
    "Entity column names equal the property names, as the EF default applies (the input has no HasColumnName); every query selects an explicit column list in property order.",
    "Every table is named in a [Table] attribute and in the SQL text with the schema placeholder {{schema}}; the ChinookContext mapping (keys, indexes, foreign keys, constraint names, column types, max lengths, collation annotation) is not reproduced, because the tables already exist and Dapper needs none of it.",
    "Non-nullable reference properties are initialized to string.Empty; nullable reference properties follow the input's ? annotations; decimal, DateTime and int? types follow the input.",
    "Each query file holds one static class named RepositoryName plus method name (for example AlbumRepositoryGetAll) with the source method name as the public static method; the class names avoid duplicates across files.",
    "Every query method returns List<Entity>; FindAsync-based methods (GetById, GetReportsTo) become a WHERE on the primary key and return a list of zero or one row, where the caller takes the first element.",
    "Album.GetById(int? id) with a null id yields no rows (WHERE Id = NULL). EF Core's FindAsync with a null key value may behave differently (throw or return null); this is not verified.",
    "Employee.GetReportsTo keeps the source behaviour: it returns the employee whose Id equals the parameter (FindAsync on Employees by id), not the manager. This is a probable defect in the source, preserved as is.",
    "Invoice.GetByEmployeeId keeps the source behaviour: the EXISTS condition compares SupportRepId with the constant 5 and ignores the parameter id. The parameter is kept in the signature and passed to Dapper, where SQL Server ignores the unused parameter. Probable defect, preserved.",
    "Track.GetByArtistId keeps the source behaviour: the EXISTS condition compares Album.ArtistId with the constant 5 and ignores the parameter id. Probable defect, preserved; the parameter is passed but unused.",
    "Any(...) navigations become correlated EXISTS subqueries, as EF Core translates them, so no duplicate rows arise; the joins and Include calls do not exist in the input, so none are generated.",
    "AsNoTrackingWithIdentityResolution has no effect on the rows returned by these queries, since no query includes navigations and the rows are unique by primary key.",
    "No ORDER BY is added, as the source has none; the row order is unspecified in both the source and the translation, while the set of rows is the same.",
    "The input's Dispose methods and the repository classes are not translated, since the connection is supplied by the caller and no repository class is to be created.",
    "PlaylistTrack has no query in the input, so it gets an entity file only; PlaylistTrack has no primary key column in the entity, because the input's composite key is not needed by Dapper.",
    "The commented-out InvoiceRepository.GetAll variant is ignored; the active GetAll is translated.",
    "Dapper is called with its defaults: no command timeout is passed per call, so the 120-second timeout is assumed to be configured by the caller on the connection or environment, and no transaction is begun.",
    "Parameter types are inferred by Dapper from the C# types (int and int?), and the SQL parameters are named @id in every query, matching the source parameter name.",
    "The string comparisons use the database collation SQL_Latin1_General_CP1_CI_AS, as the EF mapping and the SQL Server defaults do, so case-insensitive behaviour is the same.",
    "The entity files use the namespace Chinook.Domain.Entities, the namespace of the input's entity classes, and the query files use the same namespace, as the brief requires."
  ]
}
```