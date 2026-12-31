FILE: Album.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

public class Album
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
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
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string? Company { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Country { get; set; }
    public string? PostalCode { get; set; }
    public string? Phone { get; set; }
    public string? Fax { get; set; }
    public string Email { get; set; } = null!;
    public int? SupportRepId { get; set; }
}
```

FILE: Employee.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

public class Employee
{
    public int Id { get; set; }
    public string LastName { get; set; } = null!;
    public string FirstName { get; set; } = null!;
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
    public string Name { get; set; } = null!;
    public int? AlbumId { get; set; }
    public int MediaTypeId { get; set; }
    public int? GenreId { get; set; }
    public string? Composer { get; set; }
    public int Milliseconds { get; set; }
    public int? Bytes { get; set; }
    public decimal UnitPrice { get; set; }
}
```

FILE: Album_GetAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class AlbumGetAllQuery
{
    public static List<Album> GetAll(IDbConnection connection)
    {
        const string sql = "SELECT [Id], [Title], [ArtistId] FROM [{{schema}}].[Album]";
        return connection.Query<Album>(sql).ToList();
    }
}
```

FILE: Album_GetById.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class AlbumGetByIdQuery
{
    public static List<Album> GetById(IDbConnection connection, int? id)
    {
        const string sql = "SELECT [Id], [Title], [ArtistId] FROM [{{schema}}].[Album] WHERE [Id] = @id";
        return connection.Query<Album>(sql, new { id }).ToList();
    }
}
```

FILE: Album_GetByArtistId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class AlbumGetByArtistIdQuery
{
    public static List<Album> GetByArtistId(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [Title], [ArtistId] FROM [{{schema}}].[Album] WHERE [ArtistId] = @id";
        return connection.Query<Album>(sql, new { id }).ToList();
    }
}
```

FILE: Artist_GetAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class ArtistGetAllQuery
{
    public static List<Artist> GetAll(IDbConnection connection)
    {
        const string sql = "SELECT [Id], [Name] FROM [{{schema}}].[Artist]";
        return connection.Query<Artist>(sql).ToList();
    }
}
```

FILE: Artist_GetById.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class ArtistGetByIdQuery
{
    public static List<Artist> GetById(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [Name] FROM [{{schema}}].[Artist] WHERE [Id] = @id";
        return connection.Query<Artist>(sql, new { id }).ToList();
    }
}
```

FILE: Customer_GetAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class CustomerGetAllQuery
{
    public static List<Customer> GetAll(IDbConnection connection)
    {
        const string sql = "SELECT [Id], [FirstName], [LastName], [Company], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email], [SupportRepId] FROM [{{schema}}].[Customer]";
        return connection.Query<Customer>(sql).ToList();
    }
}
```

FILE: Customer_GetById.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class CustomerGetByIdQuery
{
    public static List<Customer> GetById(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [FirstName], [LastName], [Company], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email], [SupportRepId] FROM [{{schema}}].[Customer] WHERE [Id] = @id";
        return connection.Query<Customer>(sql, new { id }).ToList();
    }
}
```

FILE: Customer_GetBySupportRepId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class CustomerGetBySupportRepIdQuery
{
    public static List<Customer> GetBySupportRepId(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [FirstName], [LastName], [Company], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email], [SupportRepId] FROM [{{schema}}].[Customer] WHERE [SupportRepId] = @id";
        return connection.Query<Customer>(sql, new { id }).ToList();
    }
}
```

FILE: Employee_GetAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class EmployeeGetAllQuery
{
    public static List<Employee> GetAll(IDbConnection connection)
    {
        const string sql = "SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email] FROM [{{schema}}].[Employee]";
        return connection.Query<Employee>(sql).ToList();
    }
}
```

FILE: Employee_GetById.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class EmployeeGetByIdQuery
{
    public static List<Employee> GetById(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email] FROM [{{schema}}].[Employee] WHERE [Id] = @id";
        return connection.Query<Employee>(sql, new { id }).ToList();
    }
}
```

FILE: Employee_GetReportsTo.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class EmployeeGetReportsToQuery
{
    public static List<Employee> GetReportsTo(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email] FROM [{{schema}}].[Employee] WHERE [Id] = @id";
        return connection.Query<Employee>(sql, new { id }).ToList();
    }
}
```

FILE: Employee_GetDirectReports.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class EmployeeGetDirectReportsQuery
{
    public static List<Employee> GetDirectReports(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email] FROM [{{schema}}].[Employee] WHERE [ReportsTo] = @id";
        return connection.Query<Employee>(sql, new { id }).ToList();
    }
}
```

FILE: Genre_GetAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class GenreGetAllQuery
{
    public static List<Genre> GetAll(IDbConnection connection)
    {
        const string sql = "SELECT [Id], [Name] FROM [{{schema}}].[Genre]";
        return connection.Query<Genre>(sql).ToList();
    }
}
```

FILE: Genre_GetById.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class GenreGetByIdQuery
{
    public static List<Genre> GetById(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [Name] FROM [{{schema}}].[Genre] WHERE [Id] = @id";
        return connection.Query<Genre>(sql, new { id }).ToList();
    }
}
```

FILE: InvoiceLine_GetAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetAllQuery
{
    public static List<InvoiceLine> GetAll(IDbConnection connection)
    {
        const string sql = "SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity] FROM [{{schema}}].[InvoiceLine]";
        return connection.Query<InvoiceLine>(sql).ToList();
    }
}
```

FILE: InvoiceLine_GetById.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetByIdQuery
{
    public static List<InvoiceLine> GetById(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity] FROM [{{schema}}].[InvoiceLine] WHERE [Id] = @id";
        return connection.Query<InvoiceLine>(sql, new { id }).ToList();
    }
}
```

FILE: InvoiceLine_GetByInvoiceId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetByInvoiceIdQuery
{
    public static List<InvoiceLine> GetByInvoiceId(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity] FROM [{{schema}}].[InvoiceLine] WHERE [InvoiceId] = @id";
        return connection.Query<InvoiceLine>(sql, new { id }).ToList();
    }
}
```

FILE: InvoiceLine_GetByTrackId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetByTrackIdQuery
{
    public static List<InvoiceLine> GetByTrackId(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity] FROM [{{schema}}].[InvoiceLine] WHERE [TrackId] = @id";
        return connection.Query<InvoiceLine>(sql, new { id }).ToList();
    }
}
```

FILE: Invoice_GetAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class InvoiceGetAllQuery
{
    public static List<Invoice> GetAll(IDbConnection connection)
    {
        const string sql = "SELECT [Id], [CustomerId], [InvoiceDate], [BillingAddress], [BillingCity], [BillingState], [BillingCountry], [BillingPostalCode], [Total] FROM [{{schema}}].[Invoice]";
        return connection.Query<Invoice>(sql).ToList();
    }
}
```

FILE: Invoice_GetById.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class InvoiceGetByIdQuery
{
    public static List<Invoice> GetById(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [CustomerId], [InvoiceDate], [BillingAddress], [BillingCity], [BillingState], [BillingCountry], [BillingPostalCode], [Total] FROM [{{schema}}].[Invoice] WHERE [Id] = @id";
        return connection.Query<Invoice>(sql, new { id }).ToList();
    }
}
```

FILE: Invoice_GetByEmployeeId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class InvoiceGetByEmployeeIdQuery
{
    public static List<Invoice> GetByEmployeeId(IDbConnection connection, int id)
    {
        const string sql = "SELECT [i].[Id], [i].[CustomerId], [i].[InvoiceDate], [i].[BillingAddress], [i].[BillingCity], [i].[BillingState], [i].[BillingCountry], [i].[BillingPostalCode], [i].[Total] FROM [{{schema}}].[Invoice] AS [i] WHERE EXISTS (SELECT 1 FROM [{{schema}}].[Customer] AS [c] WHERE [c].[Id] = [i].[CustomerId] AND [c].[SupportRepId] = 5)";
        return connection.Query<Invoice>(sql).ToList();
    }
}
```

FILE: Invoice_GetByCustomerId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class InvoiceGetByCustomerIdQuery
{
    public static List<Invoice> GetByCustomerId(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [CustomerId], [InvoiceDate], [BillingAddress], [BillingCity], [BillingState], [BillingCountry], [BillingPostalCode], [Total] FROM [{{schema}}].[Invoice] WHERE [CustomerId] = @id";
        return connection.Query<Invoice>(sql, new { id }).ToList();
    }
}
```

FILE: MediaType_GetAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class MediaTypeGetAllQuery
{
    public static List<MediaType> GetAll(IDbConnection connection)
    {
        const string sql = "SELECT [Id], [Name] FROM [{{schema}}].[MediaType]";
        return connection.Query<MediaType>(sql).ToList();
    }
}
```

FILE: MediaType_GetById.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class MediaTypeGetByIdQuery
{
    public static List<MediaType> GetById(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [Name] FROM [{{schema}}].[MediaType] WHERE [Id] = @id";
        return connection.Query<MediaType>(sql, new { id }).ToList();
    }
}
```

FILE: Playlist_GetAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class PlaylistGetAllQuery
{
    public static List<Playlist> GetAll(IDbConnection connection)
    {
        const string sql = "SELECT [Id], [Name] FROM [{{schema}}].[Playlist]";
        return connection.Query<Playlist>(sql).ToList();
    }
}
```

FILE: Playlist_GetById.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class PlaylistGetByIdQuery
{
    public static List<Playlist> GetById(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [Name] FROM [{{schema}}].[Playlist] WHERE [Id] = @id";
        return connection.Query<Playlist>(sql, new { id }).ToList();
    }
}
```

FILE: Playlist_GetByTrackId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class PlaylistGetByTrackIdQuery
{
    public static List<Playlist> GetByTrackId(IDbConnection connection, int id)
    {
        const string sql = "SELECT [p].[Id], [p].[Name] FROM [{{schema}}].[Playlist] AS [p] WHERE EXISTS (SELECT 1 FROM [{{schema}}].[PlaylistTrack] AS [pt] WHERE [pt].[PlaylistId] = [p].[Id] AND [pt].[TrackId] = @id)";
        return connection.Query<Playlist>(sql, new { id }).ToList();
    }
}
```

FILE: Track_GetAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class TrackGetAllQuery
{
    public static List<Track> GetAll(IDbConnection connection)
    {
        const string sql = "SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice] FROM [{{schema}}].[Track]";
        return connection.Query<Track>(sql).ToList();
    }
}
```

FILE: Track_GetById.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class TrackGetByIdQuery
{
    public static List<Track> GetById(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice] FROM [{{schema}}].[Track] WHERE [Id] = @id";
        return connection.Query<Track>(sql, new { id }).ToList();
    }
}
```

FILE: Track_GetByAlbumId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class TrackGetByAlbumIdQuery
{
    public static List<Track> GetByAlbumId(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice] FROM [{{schema}}].[Track] WHERE [AlbumId] = @id";
        return connection.Query<Track>(sql, new { id }).ToList();
    }
}
```

FILE: Track_GetByGenreId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class TrackGetByGenreIdQuery
{
    public static List<Track> GetByGenreId(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice] FROM [{{schema}}].[Track] WHERE [GenreId] = @id";
        return connection.Query<Track>(sql, new { id }).ToList();
    }
}
```

FILE: Track_GetByMediaTypeId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class TrackGetByMediaTypeIdQuery
{
    public static List<Track> GetByMediaTypeId(IDbConnection connection, int id)
    {
        const string sql = "SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice] FROM [{{schema}}].[Track] WHERE [MediaTypeId] = @id";
        return connection.Query<Track>(sql, new { id }).ToList();
    }
}
```

FILE: Track_GetByPlaylistId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class TrackGetByPlaylistIdQuery
{
    public static List<Track> GetByPlaylistId(IDbConnection connection, int id)
    {
        const string sql = "SELECT [t].[Id], [t].[Name], [t].[AlbumId], [t].[MediaTypeId], [t].[GenreId], [t].[Composer], [t].[Milliseconds], [t].[Bytes], [t].[UnitPrice] FROM [{{schema}}].[Track] AS [t] WHERE EXISTS (SELECT 1 FROM [{{schema}}].[PlaylistTrack] AS [pt] WHERE [pt].[TrackId] = [t].[Id] AND [pt].[PlaylistId] = @id)";
        return connection.Query<Track>(sql, new { id }).ToList();
    }
}
```

FILE: Track_GetByArtistId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class TrackGetByArtistIdQuery
{
    public static List<Track> GetByArtistId(IDbConnection connection, int id)
    {
        const string sql = "SELECT [t].[Id], [t].[Name], [t].[AlbumId], [t].[MediaTypeId], [t].[GenreId], [t].[Composer], [t].[Milliseconds], [t].[Bytes], [t].[UnitPrice] FROM [{{schema}}].[Track] AS [t] WHERE EXISTS (SELECT 1 FROM [{{schema}}].[Album] AS [a] WHERE [a].[Id] = [t].[AlbumId] AND [a].[ArtistId] = 5)";
        return connection.Query<Track>(sql).ToList();
    }
}
```

FILE: Track_GetByInvoiceId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class TrackGetByInvoiceIdQuery
{
    public static List<Track> GetByInvoiceId(IDbConnection connection, int id)
    {
        const string sql = "SELECT [t].[Id], [t].[Name], [t].[AlbumId], [t].[MediaTypeId], [t].[GenreId], [t].[Composer], [t].[Milliseconds], [t].[Bytes], [t].[UnitPrice] FROM [{{schema}}].[Track] AS [t] WHERE EXISTS (SELECT 1 FROM [{{schema}}].[InvoiceLine] AS [il] WHERE [il].[TrackId] = [t].[Id] AND [il].[InvoiceId] = @id)";
        return connection.Query<Track>(sql, new { id }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Single-row FindAsync-style queries are represented as queries returning a zero-or-one-element List<Entity>, as required by the fixed query method return shape.",
    "The source queries had no ordering, so no ORDER BY clause was added.",
    "The source hardcoded values were preserved: Invoice.GetByEmployeeId uses SupportRepId = 5, and Track.GetByArtistId uses ArtistId = 5; their id parameters remain in the method signatures but are unused.",
    "Employee.GetReportsTo was translated exactly as written, using FindAsync(id), so it selects the employee whose Id equals id rather than filtering by ReportsTo.",
    "Navigation properties, constructors, interfaces, converter methods, validation attributes, and JSON attributes were omitted because Dapper maps the scalar table columns directly.",
    "Each query file uses a generated unique static class name, while all source query method names and parameter names are preserved.",
    "The literal schema placeholder [{{schema}}] is used in every SQL table reference."
  ]
}
```