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

FILE: AlbumRepository_GetAll.cs | CSharpQuery

```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Chinook.Domain.Entities;

public static class AlbumRepository
{
    public static List<Album> GetAll(IDbConnection connection)
    {
        const string sql =
            "SELECT [a].[Id], [a].[Title], [a].[ArtistId] FROM {{schema}}.[Album] AS [a];";
        return connection.Query<Album>(sql).ToList();
    }
}
```

FILE: AlbumRepository_GetById.cs | CSharpQuery

```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Chinook.Domain.Entities;

public static class AlbumRepository
{
    public static List<Album> GetById(IDbConnection connection, int? id)
    {
        const string sql =
            "SELECT [a].[Id], [a].[Title], [a].[ArtistId] FROM {{schema}}.[Album] AS [a] WHERE [a].[Id] = @id;";
        return connection.Query<Album>(sql, new { id }).ToList();
    }
}
```

FILE: AlbumRepository_GetByArtistId.cs | CSharpQuery

```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Chinook.Domain.Entities;

public static class AlbumRepository
{
    public static List<Album> GetByArtistId(IDbConnection connection, int id)
    {
        const string sql =
            "SELECT [a].[Id], [a].[Title], [a].[ArtistId] FROM {{schema}}.[Album] AS [a] WHERE [a].[ArtistId] = @id;";
        return connection.Query<Album>(sql, new { id }).ToList();
    }
}
```

FILE: ArtistRepository_GetAll.cs | CSharpQuery

```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Chinook.Domain.Entities;

public static class ArtistRepository
{
    public static List<Artist> GetAll(IDbConnection connection)
    {
        const string sql =
            "SELECT [a].[Id], [a].[Name] FROM {{schema}}.[Artist] AS [a];";
        return connection.Query<Artist>(sql).ToList();
    }
}
```

FILE: ArtistRepository_GetById.cs | CSharpQuery

```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Chinook.Domain.Entities;

public static class ArtistRepository
{
    public static List<Artist> GetById(IDbConnection connection, int id)
    {
        const string sql =
            "SELECT [a].[Id], [a].[Name] FROM {{schema}}.[Artist] AS [a] WHERE [a].[Id] = @id;";
        return connection.Query<Artist>(sql, new { id }).ToList();
    }
}
```

FILE: CustomerRepository_GetAll.cs | CSharpQuery

```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Chinook.Domain.Entities;

public static class CustomerRepository
{
    public static List<Customer> GetAll(IDbConnection connection)
    {
        const string sql =
            "SELECT [c].[Id], [c].[FirstName], [c].[LastName], [c].[Company], [c].[Address], [c].[City], [c].[State], [c].[Country], [c].[PostalCode], [c].[Phone], [c].[Fax], [c].[Email], [c].[SupportRepId] FROM {{schema}}.[Customer] AS [c];";
        return connection.Query<Customer>(sql).ToList();
    }
}
```

FILE: CustomerRepository_GetById.cs | CSharpQuery

```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Chinook.Domain.Entities;

public static class CustomerRepository
{
    public static List<Customer> GetById(IDbConnection connection, int id)
    {
        const string sql =
            "SELECT [c].[Id], [c].[FirstName], [c].[LastName], [c].[Company], [c].[Address], [c].[City], [c].[State], [c].[Country], [c].[PostalCode], [c].[Phone], [c].[Fax], [c].[Email], [c].[SupportRepId] FROM {{schema}}.[Customer] AS [c] WHERE [c].[Id] = @id;";
        return connection.Query<Customer>(sql, new { id }).ToList();
    }
}
```

FILE: CustomerRepository_GetBySupportRepId.cs | CSharpQuery

```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Chinook.Domain.Entities;

public static class CustomerRepository
{
    public static List<Customer> GetBySupportRepId(IDbConnection connection, int id)
    {
        const string sql =
            "SELECT [c].[Id], [c].[FirstName], [c].[LastName], [c].[Company], [c].[Address], [c].[City], [c].[State], [c].[Country], [c].[PostalCode], [c].[Phone], [c].[Fax], [c].[Email], [c].[SupportRepId] FROM {{schema}}.[Customer] AS [c] WHERE [c].[SupportRepId] = @id;";
        return connection.Query<Customer>(sql, new { id }).ToList();
    }
}
```

FILE: EmployeeRepository_GetAll.cs | CSharpQuery

```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Chinook.Domain.Entities;

public static class EmployeeRepository
{
    public static List<Employee> GetAll(IDbConnection connection)
    {
        const string sql =
            "SELECT [e].[Id], [e].[LastName], [e].[FirstName], [e].[Title], [e].[ReportsTo], [e].[BirthDate], [e].[HireDate], [e].[Address], [e].[City], [e].[State], [e].[Country], [e].[PostalCode], [e].[Phone], [e].[Fax], [e].[Email] FROM {{schema}}.[Employee] AS [e];";
        return connection.Query<Employee>(sql).ToList();
    }
}
```

FILE: EmployeeRepository_GetById.cs | CSharpQuery

```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Chinook.Domain.Entities;

public static class EmployeeRepository
{
    public static List<Employee> GetById(IDbConnection connection, int id)
    {
        const string sql =
            "SELECT [e].[Id], [e].[LastName], [e].[FirstName], [e].[Title], [e].[ReportsTo], [e].[BirthDate], [e].[HireDate], [e].[Address], [e].[City], [e].[State], [e].[Country], [e].[PostalCode], [e].[Phone], [e].[Fax], [e].[Email] FROM {{schema}}.[Employee] AS [e] WHERE [e].[Id] = @id;";
        return connection.Query<Employee>(sql, new { id }).ToList();
    }
}
```

FILE: EmployeeRepository_GetReportsTo.cs | CSharpQuery

```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Chinook.Domain.Entities;

public static class EmployeeRepository
{
    public static List<Employee> GetReportsTo(IDbConnection connection, int id)
    {
        const string sql =
            "SELECT [e].[Id], [e].[LastName], [e].[FirstName], [e].[Title], [e].[ReportsTo], [e].[BirthDate], [e].[HireDate], [e].[Address], [e].[City], [e].[State], [e].[Country], [e].[PostalCode], [e].[Phone], [e].[Fax], [e].[Email] FROM {{schema}}.[Employee] AS [e] WHERE [e].[Id] = @id;";
        return connection.Query<Employee>(sql, new { id }).ToList();
    }
}
```

FILE: EmployeeRepository_GetDirectReports.cs | CSharpQuery

```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Chinook.Domain.Entities;

public static class EmployeeRepository
{
    public static List<Employee> GetDirectReports(IDbConnection connection, int id)
    {
        const string sql =
            "SELECT [e].[Id], [e].[LastName], [e].[FirstName], [e].[Title], [e].[ReportsTo], [e].[BirthDate], [e].[HireDate], [e].[Address], [e].[City], [e].[State], [e].[Country], [e].[PostalCode], [e].[Phone], [e].[Fax], [e].[Email] FROM {{schema}}.[Employee] AS [e] WHERE [e].[ReportsTo] = @id;";
        return connection.Query<Employee>(sql, new { id }).ToList();
    }
}
```

FILE: GenreRepository_GetAll.cs | CSharpQuery

```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Chinook.Domain.Entities;

public static class GenreRepository
{
    public static List<Genre> GetAll(IDbConnection connection)
    {
        const string sql =
            "SELECT [g].[Id], [g].[Name] FROM {{schema}}.[Genre] AS [g];";
        return connection.Query<Genre>(sql).ToList();
    }
}
```

FILE: GenreRepository_GetById.cs | CSharpQuery

```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Chinook.Domain.Entities;

public static class GenreRepository
{
    public static List<Genre> GetById(IDbConnection connection, int id)
    {
        const string sql =
            "SELECT [g].[Id], [g].[Name] FROM {{schema}}.[Genre] AS [g] WHERE [g].[Id] = @id;";
        return connection.Query<Genre>(sql, new { id }).ToList();
    }
}
```

FILE: InvoiceLineRepository_GetAll.cs | CSharpQuery

```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepository
{
    public static List<InvoiceLine> GetAll(IDbConnection connection)
    {
        const string sql =
            "SELECT [i].[Id], [i].[InvoiceId], [i].[TrackId], [i].[UnitPrice], [i].[Quantity] FROM {{schema}}.[InvoiceLine] AS [i];";
        return connection.Query<InvoiceLine>(sql).ToList();
    }
}
```

FILE: InvoiceLineRepository_GetById.cs | CSharpQuery

```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepository
{
    public static List<InvoiceLine> GetById(IDbConnection connection, int id)
    {
        const string sql =
            "SELECT [i].[Id], [i].[InvoiceId], [i].[TrackId], [i].[UnitPrice], [i].[Quantity] FROM {{schema}}.[InvoiceLine] AS [i] WHERE [i].[Id] = @id;";
        return connection.Query<InvoiceLine>(sql, new { id }).ToList();
    }
}
```

FILE: InvoiceLineRepository_GetByInvoiceId.cs | CSharpQuery

```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepository
{
    public static List<InvoiceLine> GetByInvoiceId(IDbConnection connection, int id)
    {
        const string sql =
            "SELECT [i].[Id], [i].[InvoiceId], [i].[TrackId], [i].[UnitPrice], [i].[Quantity] FROM {{schema}}.[InvoiceLine] AS [i] WHERE [i].[InvoiceId] = @id;";
        return connection.Query<InvoiceLine>(sql, new { id }).ToList();
    }
}
```

FILE: InvoiceLineRepository_GetByTrackId.cs | CSharpQuery

```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepository
{
    public static List<InvoiceLine> GetByTrackId(IDbConnection connection, int id)
    {
        const string sql =
            "SELECT [i].[Id], [i].[InvoiceId], [i].[TrackId], [i].[UnitPrice], [i].[Quantity] FROM {{schema}}.[InvoiceLine] AS [i] WHERE [i].[TrackId] = @id;";
        return connection.Query<InvoiceLine>(sql, new { id }).ToList();
    }
}
```

FILE: InvoiceRepository_GetAll.cs | CSharpQuery

```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Chinook.Domain.Entities;

public static class InvoiceRepository
{
    public static List<Invoice> GetAll(IDbConnection connection)
    {
        const string sql =
            "SELECT [i].[Id], [i].[CustomerId], [i].[InvoiceDate], [i].[BillingAddress], [i].[BillingCity], [i].[BillingState], [i].[BillingCountry], [i].[BillingPostalCode], [i].[Total] FROM {{schema}}.[Invoice] AS [i];";
        return connection.Query<Invoice>(sql).ToList();
    }
}
```

FILE: InvoiceRepository_GetById.cs | CSharpQuery

```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Chinook.Domain.Entities;

public static class InvoiceRepository
{
    public static List<Invoice> GetById(IDbConnection connection, int id)
    {
        const string sql =
            "SELECT [i].[Id], [i].[CustomerId], [i].[InvoiceDate], [i].[BillingAddress], [i].[BillingCity], [i].[BillingState], [i].[BillingCountry], [i].[BillingPostalCode], [i].[Total] FROM {{schema}}.[Invoice] AS [i] WHERE [i].[Id] = @id;";
        return connection.Query<Invoice>(sql, new { id }).ToList();
    }
}
```

FILE: InvoiceRepository_GetByEmployeeId.cs | CSharpQuery

```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Chinook.Domain.Entities;

public static class InvoiceRepository
{
    public static List<Invoice> GetByEmployeeId(IDbConnection connection, int id)
    {
        const string sql =
            "SELECT [i].[Id], [i].[CustomerId], [i].[InvoiceDate], [i].[BillingAddress], [i].[BillingCity], [i].[BillingState], [i].[BillingCountry], [i].[BillingPostalCode], [i].[Total] FROM {{schema}}.[Invoice] AS [i] WHERE EXISTS (SELECT 1 FROM {{schema}}.[Customer] AS [c] WHERE [c].[Id] = [i].[CustomerId] AND [c].[SupportRepId] = 5);";
        return connection.Query<Invoice>(sql, new { id }).ToList();
    }
}
```

FILE: InvoiceRepository_GetByCustomerId.cs | CSharpQuery

```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Chinook.Domain.Entities;

public static class InvoiceRepository
{
    public static List<Invoice> GetByCustomerId(IDbConnection connection, int id)
    {
        const string sql =
            "SELECT [i].[Id], [i].[CustomerId], [i].[InvoiceDate], [i].[BillingAddress], [i].[BillingCity], [i].[BillingState], [i].[BillingCountry], [i].[BillingPostalCode], [i].[Total] FROM {{schema}}.[Invoice] AS [i] WHERE [i].[CustomerId] = @id;";
        return connection.Query<Invoice>(sql, new { id }).ToList();
    }
}
```

FILE: MediaTypeRepository_GetAll.cs | CSharpQuery

```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepository
{
    public static List<MediaType> GetAll(IDbConnection connection)
    {
        const string sql =
            "SELECT [m].[Id], [m].[Name] FROM {{schema}}.[MediaType] AS [m];";
        return connection.Query<MediaType>(sql).ToList();
    }
}
```

FILE: MediaTypeRepository_GetById.cs | CSharpQuery

```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepository
{
    public static List<MediaType> GetById(IDbConnection connection, int id)
    {
        const string sql =
            "SELECT [m].[Id], [m].[Name] FROM {{schema}}.[MediaType] AS [m] WHERE [m].[Id] = @id;";
        return connection.Query<MediaType>(sql, new { id }).ToList();
    }
}
```

FILE: PlaylistRepository_GetAll.cs | CSharpQuery

```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Chinook.Domain.Entities;

public static class PlaylistRepository
{
    public static List<Playlist> GetAll(IDbConnection connection)
    {
        const string sql =
            "SELECT [p].[Id], [p].[Name] FROM {{schema}}.[Playlist] AS [p];";
        return connection.Query<Playlist>(sql).ToList();
    }
}
```

FILE: PlaylistRepository_GetById.cs | CSharpQuery

```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Chinook.Domain.Entities;

public static class PlaylistRepository
{
    public static List<Playlist> GetById(IDbConnection connection, int id)
    {
        const string sql =
            "SELECT [p].[Id], [p].[Name] FROM {{schema}}.[Playlist] AS [p] WHERE [p].[Id] = @id;";
        return connection.Query<Playlist>(sql, new { id }).ToList();
    }
}
```

FILE: PlaylistRepository_GetByTrackId.cs | CSharpQuery

```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Chinook.Domain.Entities;

public static class PlaylistRepository
{
    public static List<Playlist> GetByTrackId(IDbConnection connection, int id)
    {
        const string sql =
            "SELECT [p].[Id], [p].[Name] FROM {{schema}}.[Playlist] AS [p] WHERE EXISTS (SELECT 1 FROM {{schema}}.[PlaylistTrack] AS [o] WHERE [o].[PlaylistId] = [p].[Id] AND [o].[TrackId] = @id);";
        return connection.Query<Playlist>(sql, new { id }).ToList();
    }
}
```

FILE: TrackRepository_GetAll.cs | CSharpQuery

```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Chinook.Domain.Entities;

public static class TrackRepository
{
    public static List<Track> GetAll(IDbConnection connection)
    {
        const string sql =
            "SELECT [t].[Id], [t].[Name], [t].[AlbumId], [t].[MediaTypeId], [t].[GenreId], [t].[Composer], [t].[Milliseconds], [t].[Bytes], [t].[UnitPrice] FROM {{schema}}.[Track] AS [t];";
        return connection.Query<Track>(sql).ToList();
    }
}
```

FILE: TrackRepository_GetById.cs | CSharpQuery

```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Chinook.Domain.Entities;

public static class TrackRepository
{
    public static List<Track> GetById(IDbConnection connection, int id)
    {
        const string sql =
            "SELECT [t].[Id], [t].[Name], [t].[AlbumId], [t].[MediaTypeId], [t].[GenreId], [t].[Composer], [t].[Milliseconds], [t].[Bytes], [t].[UnitPrice] FROM {{schema}}.[Track] AS [t] WHERE [t].[Id] = @id;";
        return connection.Query<Track>(sql, new { id }).ToList();
    }
}
```

FILE: TrackRepository_GetByAlbumId.cs | CSharpQuery

```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Chinook.Domain.Entities;

public static class TrackRepository
{
    public static List<Track> GetByAlbumId(IDbConnection connection, int id)
    {
        const string sql =
            "SELECT [t].[Id], [t].[Name], [t].[AlbumId], [t].[MediaTypeId], [t].[GenreId], [t].[Composer], [t].[Milliseconds], [t].[Bytes], [t].[UnitPrice] FROM {{schema}}.[Track] AS [t] WHERE [t].[AlbumId] = @id;";
        return connection.Query<Track>(sql, new { id }).ToList();
    }
}
```

FILE: TrackRepository_GetByGenreId.cs | CSharpQuery

```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Chinook.Domain.Entities;

public static class TrackRepository
{
    public static List<Track> GetByGenreId(IDbConnection connection, int id)
    {
        const string sql =
            "SELECT [t].[Id], [t].[Name], [t].[AlbumId], [t].[MediaTypeId], [t].[GenreId], [t].[Composer], [t].[Milliseconds], [t].[Bytes], [t].[UnitPrice] FROM {{schema}}.[Track] AS [t] WHERE [t].[GenreId] = @id;";
        return connection.Query<Track>(sql, new { id }).ToList();
    }
}
```

FILE: TrackRepository_GetByMediaTypeId.cs | CSharpQuery

```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Chinook.Domain.Entities;

public static class TrackRepository
{
    public static List<Track> GetByMediaTypeId(IDbConnection connection, int id)
    {
        const string sql =
            "SELECT [t].[Id], [t].[Name], [t].[AlbumId], [t].[MediaTypeId], [t].[GenreId], [t].[Composer], [t].[Milliseconds], [t].[Bytes], [t].[UnitPrice] FROM {{schema}}.[Track] AS [t] WHERE [t].[MediaTypeId] = @id;";
        return connection.Query<Track>(sql, new { id }).ToList();
    }
}
```

FILE: TrackRepository_GetByPlaylistId.cs | CSharpQuery

```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Chinook.Domain.Entities;

public static class TrackRepository
{
    public static List<Track> GetByPlaylistId(IDbConnection connection, int id)
    {
        const string sql =
            "SELECT [t].[Id], [t].[Name], [t].[AlbumId], [t].[MediaTypeId], [t].[GenreId], [t].[Composer], [t].[Milliseconds], [t].[Bytes], [t].[UnitPrice] FROM {{schema}}.[Track] AS [t] WHERE EXISTS (SELECT 1 FROM {{schema}}.[PlaylistTrack] AS [p] WHERE [p].[TrackId] = [t].[Id] AND [p].[PlaylistId] = @id);";
        return connection.Query<Track>(sql, new { id }).ToList();
    }
}
```

FILE: TrackRepository_GetByArtistId.cs | CSharpQuery

```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Chinook.Domain.Entities;

public static class TrackRepository
{
    public static List<Track> GetByArtistId(IDbConnection connection, int id)
    {
        const string sql =
            "SELECT [t].[Id], [t].[Name], [t].[AlbumId], [t].[MediaTypeId], [t].[GenreId], [t].[Composer], [t].[Milliseconds], [t].[Bytes], [t].[UnitPrice] FROM {{schema}}.[Track] AS [t] WHERE EXISTS (SELECT 1 FROM {{schema}}.[Album] AS [a] WHERE [a].[Id] = [t].[AlbumId] AND [a].[ArtistId] = 5);";
        return connection.Query<Track>(sql, new { id }).ToList();
    }
}
```

FILE: TrackRepository_GetByInvoiceId.cs | CSharpQuery

```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Chinook.Domain.Entities;

public static class TrackRepository
{
    public static List<Track> GetByInvoiceId(IDbConnection connection, int id)
    {
        const string sql =
            "SELECT [t].[Id], [t].[Name], [t].[AlbumId], [t].[MediaTypeId], [t].[GenreId], [t].[Composer], [t].[Milliseconds], [t].[Bytes], [t].[UnitPrice] FROM {{schema}}.[Track] AS [t] WHERE EXISTS (SELECT 1 FROM {{schema}}.[InvoiceLine] AS [o] WHERE [o].[InvoiceId] = @id);";
        return connection.Query<Track>(sql, new { id }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude Opus 4.5 (as an assistant answering in this chat interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The required query shape is `public static List<TRow> MethodName(IDbConnection connection, …)`, so the source methods that returned a single entity in Entity Framework (every GetById, and EmployeeRepository.GetReportsTo) return List<T> here; their WHERE clause is the same primary-key lookup, so the same rows (zero or one) come back. Album.GetById keeps its `int? id` parameter; with NULL it matches nothing, as FindAsync(null) returned nothing.",
    "One query file per source query, named <SourceClassName>_<MethodName>.cs; the static class keeps the source class name (e.g. AlbumRepository) and the method keeps its source name and parameter name (`id`). The query files use the entity namespace Chinook.Domain.Entities, as the required shape states (the namespace of the entity classes), not the source repository namespace Chinook.DataEFCore.Repositories.",
    "ChinookContext.cs holds no query and no row access - only DbSet declarations and model configuration (table names, indexes, max lengths, relationships, collation). Since the answer may contain nothing but entity classes and query files (no configuration), no file was written for it; the table names it maps, schema-qualified with {{schema}}, appear in the SQL texts instead.",
    "Entity classes keep only the scalar properties that read columns, with the source names, types and nullability; navigation properties (Artist, Tracks, Albums, Invoices, InvoiceLines, SupportRep, SupportRepId navigation, ReportsToNavigation, InverseReportsToNavigation, Playlist, PlaylistTracks, Customer, PlaylistTrack collections), the IConvertModel implementation with Convert/ConvertAsync, the collection-initialising constructors, and the [Key] and JSON attributes were dropped because Dapper maps columns only and the ApiModel/Converter types are outside the input. Non-nullable string properties are initialised with `null!` so the project compiles with nullable reference types enabled.",
    "Column lists are written explicitly (the mapped scalar columns of each table) so the projection matches what the EF queries selected; Dapper matches them by name (case-insensitive), and MatchNamesWithUnderscores stays false.",
    "AsNoTrackingWithIdentityResolution does not change the generated SQL, so it has no counterpart here; no ORDER BY is emitted because the source queries had none, so row order is whatever SQL Server returns.",
    "The subquery translations use EXISTS to keep the source semantics (Any) and to return each parent row once, as the EF queries did; the EF-generated JOIN forms would have returned duplicate rows only where duplicates exist in the joined set, which the primary keys prevent.",
    "InvoiceRepository.GetByEmployeeId and TrackRepository.GetByArtistId use a hard-coded 5 in the source (not the parameter value), so the literal 5 is kept in the SQL; the `id` parameter is still part of the method and is passed to Dapper, where an unused parameter is simply sent as an extra command parameter without affecting the result.",
    "No transaction, schema change, type handler, type map or SqlMapper.Settings change is made; the connection is used as given and every table is addressed as {{schema}}.[Table]."
  ]
}
```