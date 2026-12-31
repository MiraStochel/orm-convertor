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
using System;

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

FILE: AlbumRepositoryGetAll.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class AlbumRepositoryGetAll
{
    public static List<Album> GetAll(IDbConnection connection)
    {
        const string sql = "SELECT a.[Id], a.[Title], a.[ArtistId] FROM {{schema}}.Album AS a";
        return connection.Query<Album>(sql);
    }
}
```

FILE: AlbumRepositoryGetById.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class AlbumRepositoryGetById
{
    public static List<Album> GetById(IDbConnection connection, int? id)
    {
        const string sql = "SELECT a.[Id], a.[Title], a.[ArtistId] FROM {{schema}}.Album AS a WHERE a.[Id] = @id";
        return connection.Query<Album>(sql, new { id });
    }
}
```

FILE: AlbumRepositoryGetByArtistId.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class AlbumRepositoryGetByArtistId
{
    public static List<Album> GetByArtistId(IDbConnection connection, int id)
    {
        const string sql = "SELECT a.[Id], a.[Title], a.[ArtistId] FROM {{schema}}.Album AS a WHERE a.[ArtistId] = @id";
        return connection.Query<Album>(sql, new { id });
    }
}
```

FILE: ArtistRepositoryGetAll.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class ArtistRepositoryGetAll
{
    public static List<Artist> GetAll(IDbConnection connection)
    {
        const string sql = "SELECT a.[Id], a.[Name] FROM {{schema}}.Artist AS a";
        return connection.Query<Artist>(sql);
    }
}
```

FILE: ArtistRepositoryGetById.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class ArtistRepositoryGetById
{
    public static List<Artist> GetById(IDbConnection connection, int id)
    {
        const string sql = "SELECT a.[Id], a.[Name] FROM {{schema}}.Artist AS a WHERE a.[Id] = @id";
        return connection.Query<Artist>(sql, new { id });
    }
}
```

FILE: CustomerRepositoryGetAll.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class CustomerRepositoryGetAll
{
    public static List<Customer> GetAll(IDbConnection connection)
    {
        const string sql = "SELECT c.[Id], c.[FirstName], c.[LastName], c.[Company], c.[Address], c.[City], c.[State], c.[Country], c.[PostalCode], c.[Phone], c.[Fax], c.[Email], c.[SupportRepId] FROM {{schema}}.Customer AS c";
        return connection.Query<Customer>(sql);
    }
}
```

FILE: CustomerRepositoryGetById.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class CustomerRepositoryGetById
{
    public static List<Customer> GetById(IDbConnection connection, int id)
    {
        const string sql = "SELECT c.[Id], c.[FirstName], c.[LastName], c.[Company], c.[Address], c.[City], c.[State], c.[Country], c.[PostalCode], c.[Phone], c.[Fax], c.[Email], c.[SupportRepId] FROM {{schema}}.Customer AS c WHERE c.[Id] = @id";
        return connection.Query<Customer>(sql, new { id });
    }
}
```

FILE: CustomerRepositoryGetBySupportRepId.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class CustomerRepositoryGetBySupportRepId
{
    public static List<Customer> GetBySupportRepId(IDbConnection connection, int id)
    {
        const string sql = "SELECT c.[Id], c.[FirstName], c.[LastName], c.[Company], c.[Address], c.[City], c.[State], c.[Country], c.[PostalCode], c.[Phone], c.[Fax], c.[Email], c.[SupportRepId] FROM {{schema}}.Customer AS c WHERE c.[SupportRepId] = @id";
        return connection.Query<Customer>(sql, new { id });
    }
}
```

FILE: EmployeeRepositoryGetAll.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetAll
{
    public static List<Employee> GetAll(IDbConnection connection)
    {
        const string sql = "SELECT e.[Id], e.[LastName], e.[FirstName], e.[Title], e.[ReportsTo], e.[BirthDate], e.[HireDate], e.[Address], e.[City], e.[State], e.[Country], e.[PostalCode], e.[Phone], e.[Fax], e.[Email] FROM {{schema}}.Employee AS e";
        return connection.Query<Employee>(sql);
    }
}
```

FILE: EmployeeRepositoryGetById.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetById
{
    public static List<Employee> GetById(IDbConnection connection, int id)
    {
        const string sql = "SELECT e.[Id], e.[LastName], e.[FirstName], e.[Title], e.[ReportsTo], e.[BirthDate], e.[HireDate], e.[Address], e.[City], e.[State], e.[Country], e.[PostalCode], e.[Phone], e.[Fax], e.[Email] FROM {{schema}}.Employee AS e WHERE e.[Id] = @id";
        return connection.Query<Employee>(sql, new { id });
    }
}
```

FILE: EmployeeRepositoryGetReportsTo.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetReportsTo
{
    public static List<Employee> GetReportsTo(IDbConnection connection, int id)
    {
        const string sql = "SELECT e.[Id], e.[LastName], e.[FirstName], e.[Title], e.[ReportsTo], e.[BirthDate], e.[HireDate], e.[Address], e.[City], e.[State], e.[Country], e.[PostalCode], e.[Phone], e.[Fax], e.[Email] FROM {{schema}}.Employee AS e WHERE e.[Id] = @id";
        return connection.Query<Employee>(sql, new { id });
    }
}
```

FILE: EmployeeRepositoryGetDirectReports.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetDirectReports
{
    public static List<Employee> GetDirectReports(IDbConnection connection, int id)
    {
        const string sql = "SELECT e.[Id], e.[LastName], e.[FirstName], e.[Title], e.[ReportsTo], e.[BirthDate], e.[HireDate], e.[Address], e.[City], e.[State], e.[Country], e.[PostalCode], e.[Phone], e.[Fax], e.[Email] FROM {{schema}}.Employee AS e WHERE e.[ReportsTo] = @id";
        return connection.Query<Employee>(sql, new { id });
    }
}
```

FILE: GenreRepositoryGetAll.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class GenreRepositoryGetAll
{
    public static List<Genre> GetAll(IDbConnection connection)
    {
        const string sql = "SELECT g.[Id], g.[Name] FROM {{schema}}.Genre AS g";
        return connection.Query<Genre>(sql);
    }
}
```

FILE: GenreRepositoryGetById.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class GenreRepositoryGetById
{
    public static List<Genre> GetById(IDbConnection connection, int id)
    {
        const string sql = "SELECT g.[Id], g.[Name] FROM {{schema}}.Genre AS g WHERE g.[Id] = @id";
        return connection.Query<Genre>(sql, new { id });
    }
}
```

FILE: InvoiceRepositoryGetAll.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetAll
{
    public static List<Invoice> GetAll(IDbConnection connection)
    {
        const string sql = "SELECT i.[Id], i.[CustomerId], i.[InvoiceDate], i.[BillingAddress], i.[BillingCity], i.[BillingState], i.[BillingCountry], i.[BillingPostalCode], i.[Total] FROM {{schema}}.Invoice AS i";
        return connection.Query<Invoice>(sql);
    }
}
```

FILE: InvoiceRepositoryGetById.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetById
{
    public static List<Invoice> GetById(IDbConnection connection, int id)
    {
        const string sql = "SELECT i.[Id], i.[CustomerId], i.[InvoiceDate], i.[BillingAddress], i.[BillingCity], i.[BillingState], i.[BillingCountry], i.[BillingPostalCode], i.[Total] FROM {{schema}}.Invoice AS i WHERE i.[Id] = @id";
        return connection.Query<Invoice>(sql, new { id });
    }
}
```

FILE: InvoiceRepositoryGetByEmployeeId.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetByEmployeeId
{
    public static List<Invoice> GetByEmployeeId(IDbConnection connection, int id)
    {
        const string sql = "SELECT i.[Id], i.[CustomerId], i.[InvoiceDate], i.[BillingAddress], i.[BillingCity], i.[BillingState], i.[BillingCountry], i.[BillingPostalCode], i.[Total] FROM {{schema}}.Invoice AS i WHERE EXISTS (SELECT 1 FROM {{schema}}.Customer AS c WHERE c.[Id] = i.[CustomerId] AND c.[SupportRepId] = 5)";
        return connection.Query<Invoice>(sql, new { id });
    }
}
```

FILE: InvoiceRepositoryGetByCustomerId.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetByCustomerId
{
    public static List<Invoice> GetByCustomerId(IDbConnection connection, int id)
    {
        const string sql = "SELECT i.[Id], i.[CustomerId], i.[InvoiceDate], i.[BillingAddress], i.[BillingCity], i.[BillingState], i.[BillingCountry], i.[BillingPostalCode], i.[Total] FROM {{schema}}.Invoice AS i WHERE i.[CustomerId] = @id";
        return connection.Query<Invoice>(sql, new { id });
    }
}
```

FILE: InvoiceLineRepositoryGetAll.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetAll
{
    public static List<InvoiceLine> GetAll(IDbConnection connection)
    {
        const string sql = "SELECT il.[Id], il.[InvoiceId], il.[TrackId], il.[UnitPrice], il.[Quantity] FROM {{schema}}.InvoiceLine AS il";
        return connection.Query<InvoiceLine>(sql);
    }
}
```

FILE: InvoiceLineRepositoryGetById.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetById
{
    public static List<InvoiceLine> GetById(IDbConnection connection, int id)
    {
        const string sql = "SELECT il.[Id], il.[InvoiceId], il.[TrackId], il.[UnitPrice], il.[Quantity] FROM {{schema}}.InvoiceLine AS il WHERE il.[Id] = @id";
        return connection.Query<InvoiceLine>(sql, new { id });
    }
}
```

FILE: InvoiceLineRepositoryGetByInvoiceId.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetByInvoiceId
{
    public static List<InvoiceLine> GetByInvoiceId(IDbConnection connection, int id)
    {
        const string sql = "SELECT il.[Id], il.[InvoiceId], il.[TrackId], il.[UnitPrice], il.[Quantity] FROM {{schema}}.InvoiceLine AS il WHERE il.[InvoiceId] = @id";
        return connection.Query<InvoiceLine>(sql, new { id });
    }
}
```

FILE: InvoiceLineRepositoryGetByTrackId.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetByTrackId
{
    public static List<InvoiceLine> GetByTrackId(IDbConnection connection, int id)
    {
        const string sql = "SELECT il.[Id], il.[InvoiceId], il.[TrackId], il.[UnitPrice], il.[Quantity] FROM {{schema}}.InvoiceLine AS il WHERE il.[TrackId] = @id";
        return connection.Query<InvoiceLine>(sql, new { id });
    }
}
```

FILE: MediaTypeRepositoryGetAll.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepositoryGetAll
{
    public static List<MediaType> GetAll(IDbConnection connection)
    {
        const string sql = "SELECT m.[Id], m.[Name] FROM {{schema}}.MediaType AS m";
        return connection.Query<MediaType>(sql);
    }
}
```

FILE: MediaTypeRepositoryGetById.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepositoryGetById
{
    public static List<MediaType> GetById(IDbConnection connection, int id)
    {
        const string sql = "SELECT m.[Id], m.[Name] FROM {{schema}}.MediaType AS m WHERE m.[Id] = @id";
        return connection.Query<MediaType>(sql, new { id });
    }
}
```

FILE: PlaylistRepositoryGetAll.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetAll
{
    public static List<Playlist> GetAll(IDbConnection connection)
    {
        const string sql = "SELECT p.[Id], p.[Name] FROM {{schema}}.Playlist AS p";
        return connection.Query<Playlist>(sql);
    }
}
```

FILE: PlaylistRepositoryGetById.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetById
{
    public static List<Playlist> GetById(IDbConnection connection, int id)
    {
        const string sql = "SELECT p.[Id], p.[Name] FROM {{schema}}.Playlist AS p WHERE p.[Id] = @id";
        return connection.Query<Playlist>(sql, new { id });
    }
}
```

FILE: PlaylistRepositoryGetByTrackId.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetByTrackId
{
    public static List<Playlist> GetByTrackId(IDbConnection connection, int id)
    {
        const string sql = "SELECT p.[Id], p.[Name] FROM {{schema}}.Playlist AS p WHERE EXISTS (SELECT 1 FROM {{schema}}.PlaylistTrack AS o WHERE o.[PlaylistId] = p.[Id] AND o.[TrackId] = @id)";
        return connection.Query<Playlist>(sql, new { id });
    }
}
```

FILE: TrackRepositoryGetAll.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetAll
{
    public static List<Track> GetAll(IDbConnection connection)
    {
        const string sql = "SELECT t.[Id], t.[Name], t.[AlbumId], t.[MediaTypeId], t.[GenreId], t.[Composer], t.[Milliseconds], t.[Bytes], t.[UnitPrice] FROM {{schema}}.Track AS t";
        return connection.Query<Track>(sql);
    }
}
```

FILE: TrackRepositoryGetById.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetById
{
    public static List<Track> GetById(IDbConnection connection, int id)
    {
        const string sql = "SELECT t.[Id], t.[Name], t.[AlbumId], t.[MediaTypeId], t.[GenreId], t.[Composer], t.[Milliseconds], t.[Bytes], t.[UnitPrice] FROM {{schema}}.Track AS t WHERE t.[Id] = @id";
        return connection.Query<Track>(sql, new { id });
    }
}
```

FILE: TrackRepositoryGetByAlbumId.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByAlbumId
{
    public static List<Track> GetByAlbumId(IDbConnection connection, int id)
    {
        const string sql = "SELECT t.[Id], t.[Name], t.[AlbumId], t.[MediaTypeId], t.[GenreId], t.[Composer], t.[Milliseconds], t.[Bytes], t.[UnitPrice] FROM {{schema}}.Track AS t WHERE t.[AlbumId] = @id";
        return connection.Query<Track>(sql, new { id });
    }
}
```

FILE: TrackRepositoryGetByGenreId.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByGenreId
{
    public static List<Track> GetByGenreId(IDbConnection connection, int id)
    {
        const string sql = "SELECT t.[Id], t.[Name], t.[AlbumId], t.[MediaTypeId], t.[GenreId], t.[Composer], t.[Milliseconds], t.[Bytes], t.[UnitPrice] FROM {{schema}}.Track AS t WHERE t.[GenreId] = @id";
        return connection.Query<Track>(sql, new { id });
    }
}
```

FILE: TrackRepositoryGetByMediaTypeId.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByMediaTypeId
{
    public static List<Track> GetByMediaTypeId(IDbConnection connection, int id)
    {
        const string sql = "SELECT t.[Id], t.[Name], t.[AlbumId], t.[MediaTypeId], t.[GenreId], t.[Composer], t.[Milliseconds], t.[Bytes], t.[UnitPrice] FROM {{schema}}.Track AS t WHERE t.[MediaTypeId] = @id";
        return connection.Query<Track>(sql, new { id });
    }
}
```

FILE: TrackRepositoryGetByPlaylistId.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByPlaylistId
{
    public static List<Track> GetByPlaylistId(IDbConnection connection, int id)
    {
        const string sql = "SELECT t.[Id], t.[Name], t.[AlbumId], t.[MediaTypeId], t.[GenreId], t.[Composer], t.[Milliseconds], t.[Bytes], t.[UnitPrice] FROM {{schema}}.Track AS t WHERE EXISTS (SELECT 1 FROM {{schema}}.PlaylistTrack AS p WHERE p.[TrackId] = t.[Id] AND p.[PlaylistId] = @id)";
        return connection.Query<Track>(sql, new { id });
    }
}
```

FILE: TrackRepositoryGetByArtistId.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByArtistId
{
    public static List<Track> GetByArtistId(IDbConnection connection, int id)
    {
        const string sql = "SELECT t.[Id], t.[Name], t.[AlbumId], t.[MediaTypeId], t.[GenreId], t.[Composer], t.[Milliseconds], t.[Bytes], t.[UnitPrice] FROM {{schema}}.Track AS t WHERE EXISTS (SELECT 1 FROM {{schema}}.Album AS a WHERE a.[Id] = t.[AlbumId] AND a.[ArtistId] = 5)";
        return connection.Query<Track>(sql, new { id });
    }
}
```

FILE: TrackRepositoryGetByInvoiceId.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByInvoiceId
{
    public static List<Track> GetByInvoiceId(IDbConnection connection, int id)
    {
        const string sql = "SELECT t.[Id], t.[Name], t.[AlbumId], t.[MediaTypeId], t.[GenreId], t.[Composer], t.[Milliseconds], t.[Bytes], t.[UnitPrice] FROM {{schema}}.Track AS t WHERE EXISTS (SELECT 1 FROM {{schema}}.InvoiceLine AS o WHERE o.[TrackId] = t.[Id] AND o.[InvoiceId] = @id)";
        return connection.Query<Track>(sql, new { id });
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not exposed to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Column names are taken to be the Entity Framework property names (Album.[Id], Track.[Id], Artist.[Id], PlaylistTrack.[PlaylistId]/[TrackId], ...). The input model contains no HasColumnName call and no other column renaming, so EF Core's default convention (column name = property name) is what EF used to build its SQL; the EF-style constraint names in the model (FK__Album__ArtistId__276EDEB3) point at a schema generated from this very model, not at the canonical Chinook naming (AlbumId, TrackId, ...).",
    "Navigation properties (Album.Artist, Album.Tracks, Artist.Albums, Customer.SupportRep, Customer.Invoices, Employee.ReportsToNavigation, Employee.Customers, Employee.InverseReportsToNavigation, Genre.Tracks, Invoice.Customer, Invoice.InvoiceLines, InvoiceLine.Invoice, InvoiceLine.Track, MediaType.Tracks, Playlist.PlaylistTracks, PlaylistTrack.Playlist, PlaylistTrack.Track, Track.Album/Genre/MediaType/InvoiceLines/PlaylistTracks) are dropped: no input query used Include, so no input query reads a column belonging to a related table, and the entity classes are limited to the columns the queries read.",
    "The IConvertModel<TModel, TApiModel> interface, the Convert/ConvertAsync methods and all *ApiModel types are dropped: those types are not part of the input file set and play no part in data access.",
    "The constructors that initialise the HashSet navigation collections, the [Key] attributes and the System.Text.Json.Serialization / Chinook.Domain.Converters imports are dropped.",
    "Each source query method becomes its own file and its own public static class. Class names are <RepositoryName><MethodName> (e.g. AlbumRepositoryGetAll) because the input class names alone would collide inside the single assembly (several files would otherwise declare AlbumRepository); the method names and the parameter name (id, or int? id for Album.GetById) are kept exactly as in the input.",
    "Every method returns List<T> as the required shape dictates, including the former single-entity FindAsync lookups: GetById/GetReportsTo return a list with zero or one row instead of a nullable entity.",
    "Album.GetById keeps its int? parameter. EF's FindAsync(null) short-circuits to null; here the comparison 'Id = @id' simply matches no row when the argument is null, so the result is an empty list.",
    "Employee.GetReportsTo, which in the input is the same FindAsync(id) as Employee.GetById, is kept as its own query with the same SQL and its own name.",
    "The hard-coded 5 in InvoiceRepository.GetByEmployeeId and TrackRepository.GetByArtistId is kept as a literal in the SQL, because the source predicates ignore the id parameter for the employee/artist test (only Invoice.GetByEmployeeId still binds @id, where the source query does not use it either; the parameter is kept for signature compatibility).",
    "The Any(...) subqueries are translated to correlated EXISTS subqueries with the same correlation columns, which returns exactly the same rows as EF's EXISTS translation.",
    "No ORDER BY, TOP, paging or hint is added: the EF queries had none, so the row order is whatever SQL Server returns, as before. AsNoTrackingWithIdentityResolution only affects tracking and identity resolution, not the rows.",
    "Dapper maps by exact column name; MatchNamesWithUnderscores is false, and every selected column name equals its property name, so no column aliases are needed. Nullable CLR types (int?, DateTime?, string?) are kept as the input declared them; Invoice.InvoiceDate stays DateTime and Invoice.Total/Track.UnitPrice/InvoiceLine.UnitPrice stay decimal, matching the numeric(10,2) columns.",
    "Non-nullable reference properties are initialised with null! so the files compile cleanly with nullable reference types enabled.",
    "Entity classes keep the input namespace Chinook.Domain.Entities; the query files use the same namespace, as the required shape specifies, so no extra using is needed to see the entity types. Query files add using Dapper, using System.Data and using System.Collections.Generic.",
    "The schema {{schema}} is written literally in every SQL text, before every table name; no object is qualified with dbo and nothing is created, altered or dropped.",
    "The connection is used exactly as given: no transaction, no command, no timeout and no type handler is set up, and Dispose from the input repositories has no counterpart."
  ]
}
```