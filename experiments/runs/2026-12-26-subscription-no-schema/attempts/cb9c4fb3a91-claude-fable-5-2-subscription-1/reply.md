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
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class AlbumRepository_GetAll
{
    public static List<Album> GetAll(IDbConnection connection)
    {
        const string sql =
            "SELECT [a].[Id], [a].[ArtistId], [a].[Title] " +
            "FROM [{{schema}}].[Album] AS [a]";

        return connection.Query<Album>(sql).AsList();
    }
}
```

FILE: AlbumRepository_GetById.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class AlbumRepository_GetById
{
    public static List<Album> GetById(IDbConnection connection, int? id)
    {
        const string sql =
            "SELECT TOP(1) [a].[Id], [a].[ArtistId], [a].[Title] " +
            "FROM [{{schema}}].[Album] AS [a] " +
            "WHERE [a].[Id] = @id";

        return connection.Query<Album>(sql, new { id }).AsList();
    }
}
```

FILE: AlbumRepository_GetByArtistId.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class AlbumRepository_GetByArtistId
{
    public static List<Album> GetByArtistId(IDbConnection connection, int id)
    {
        const string sql =
            "SELECT [a].[Id], [a].[ArtistId], [a].[Title] " +
            "FROM [{{schema}}].[Album] AS [a] " +
            "WHERE [a].[ArtistId] = @id";

        return connection.Query<Album>(sql, new { id }).AsList();
    }
}
```

FILE: ArtistRepository_GetAll.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class ArtistRepository_GetAll
{
    public static List<Artist> GetAll(IDbConnection connection)
    {
        const string sql =
            "SELECT [a].[Id], [a].[Name] " +
            "FROM [{{schema}}].[Artist] AS [a]";

        return connection.Query<Artist>(sql).AsList();
    }
}
```

FILE: ArtistRepository_GetById.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class ArtistRepository_GetById
{
    public static List<Artist> GetById(IDbConnection connection, int id)
    {
        const string sql =
            "SELECT TOP(1) [a].[Id], [a].[Name] " +
            "FROM [{{schema}}].[Artist] AS [a] " +
            "WHERE [a].[Id] = @id";

        return connection.Query<Artist>(sql, new { id }).AsList();
    }
}
```

FILE: CustomerRepository_GetAll.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class CustomerRepository_GetAll
{
    public static List<Customer> GetAll(IDbConnection connection)
    {
        const string sql =
            "SELECT [c].[Id], [c].[Address], [c].[City], [c].[Company], [c].[Country], [c].[Email], [c].[Fax], " +
            "[c].[FirstName], [c].[LastName], [c].[Phone], [c].[PostalCode], [c].[State], [c].[SupportRepId] " +
            "FROM [{{schema}}].[Customer] AS [c]";

        return connection.Query<Customer>(sql).AsList();
    }
}
```

FILE: CustomerRepository_GetById.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class CustomerRepository_GetById
{
    public static List<Customer> GetById(IDbConnection connection, int id)
    {
        const string sql =
            "SELECT TOP(1) [c].[Id], [c].[Address], [c].[City], [c].[Company], [c].[Country], [c].[Email], [c].[Fax], " +
            "[c].[FirstName], [c].[LastName], [c].[Phone], [c].[PostalCode], [c].[State], [c].[SupportRepId] " +
            "FROM [{{schema}}].[Customer] AS [c] " +
            "WHERE [c].[Id] = @id";

        return connection.Query<Customer>(sql, new { id }).AsList();
    }
}
```

FILE: CustomerRepository_GetBySupportRepId.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class CustomerRepository_GetBySupportRepId
{
    public static List<Customer> GetBySupportRepId(IDbConnection connection, int id)
    {
        const string sql =
            "SELECT [c].[Id], [c].[Address], [c].[City], [c].[Company], [c].[Country], [c].[Email], [c].[Fax], " +
            "[c].[FirstName], [c].[LastName], [c].[Phone], [c].[PostalCode], [c].[State], [c].[SupportRepId] " +
            "FROM [{{schema}}].[Customer] AS [c] " +
            "WHERE [c].[SupportRepId] = @id";

        return connection.Query<Customer>(sql, new { id }).AsList();
    }
}
```

FILE: EmployeeRepository_GetAll.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class EmployeeRepository_GetAll
{
    public static List<Employee> GetAll(IDbConnection connection)
    {
        const string sql =
            "SELECT [e].[Id], [e].[Address], [e].[BirthDate], [e].[City], [e].[Country], [e].[Email], [e].[Fax], " +
            "[e].[FirstName], [e].[HireDate], [e].[LastName], [e].[Phone], [e].[PostalCode], [e].[ReportsTo], " +
            "[e].[State], [e].[Title] " +
            "FROM [{{schema}}].[Employee] AS [e]";

        return connection.Query<Employee>(sql).AsList();
    }
}
```

FILE: EmployeeRepository_GetById.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class EmployeeRepository_GetById
{
    public static List<Employee> GetById(IDbConnection connection, int id)
    {
        const string sql =
            "SELECT TOP(1) [e].[Id], [e].[Address], [e].[BirthDate], [e].[City], [e].[Country], [e].[Email], [e].[Fax], " +
            "[e].[FirstName], [e].[HireDate], [e].[LastName], [e].[Phone], [e].[PostalCode], [e].[ReportsTo], " +
            "[e].[State], [e].[Title] " +
            "FROM [{{schema}}].[Employee] AS [e] " +
            "WHERE [e].[Id] = @id";

        return connection.Query<Employee>(sql, new { id }).AsList();
    }
}
```

FILE: EmployeeRepository_GetReportsTo.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class EmployeeRepository_GetReportsTo
{
    public static List<Employee> GetReportsTo(IDbConnection connection, int id)
    {
        const string sql =
            "SELECT TOP(1) [e].[Id], [e].[Address], [e].[BirthDate], [e].[City], [e].[Country], [e].[Email], [e].[Fax], " +
            "[e].[FirstName], [e].[HireDate], [e].[LastName], [e].[Phone], [e].[PostalCode], [e].[ReportsTo], " +
            "[e].[State], [e].[Title] " +
            "FROM [{{schema}}].[Employee] AS [e] " +
            "WHERE [e].[Id] = @id";

        return connection.Query<Employee>(sql, new { id }).AsList();
    }
}
```

FILE: EmployeeRepository_GetDirectReports.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class EmployeeRepository_GetDirectReports
{
    public static List<Employee> GetDirectReports(IDbConnection connection, int id)
    {
        const string sql =
            "SELECT [e].[Id], [e].[Address], [e].[BirthDate], [e].[City], [e].[Country], [e].[Email], [e].[Fax], " +
            "[e].[FirstName], [e].[HireDate], [e].[LastName], [e].[Phone], [e].[PostalCode], [e].[ReportsTo], " +
            "[e].[State], [e].[Title] " +
            "FROM [{{schema}}].[Employee] AS [e] " +
            "WHERE [e].[ReportsTo] = @id";

        return connection.Query<Employee>(sql, new { id }).AsList();
    }
}
```

FILE: GenreRepository_GetAll.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class GenreRepository_GetAll
{
    public static List<Genre> GetAll(IDbConnection connection)
    {
        const string sql =
            "SELECT [g].[Id], [g].[Name] " +
            "FROM [{{schema}}].[Genre] AS [g]";

        return connection.Query<Genre>(sql).AsList();
    }
}
```

FILE: GenreRepository_GetById.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class GenreRepository_GetById
{
    public static List<Genre> GetById(IDbConnection connection, int id)
    {
        const string sql =
            "SELECT TOP(1) [g].[Id], [g].[Name] " +
            "FROM [{{schema}}].[Genre] AS [g] " +
            "WHERE [g].[Id] = @id";

        return connection.Query<Genre>(sql, new { id }).AsList();
    }
}
```

FILE: InvoiceLineRepository_GetAll.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepository_GetAll
{
    public static List<InvoiceLine> GetAll(IDbConnection connection)
    {
        const string sql =
            "SELECT [i].[Id], [i].[InvoiceId], [i].[Quantity], [i].[TrackId], [i].[UnitPrice] " +
            "FROM [{{schema}}].[InvoiceLine] AS [i]";

        return connection.Query<InvoiceLine>(sql).AsList();
    }
}
```

FILE: InvoiceLineRepository_GetById.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepository_GetById
{
    public static List<InvoiceLine> GetById(IDbConnection connection, int id)
    {
        const string sql =
            "SELECT TOP(1) [i].[Id], [i].[InvoiceId], [i].[Quantity], [i].[TrackId], [i].[UnitPrice] " +
            "FROM [{{schema}}].[InvoiceLine] AS [i] " +
            "WHERE [i].[Id] = @id";

        return connection.Query<InvoiceLine>(sql, new { id }).AsList();
    }
}
```

FILE: InvoiceLineRepository_GetByInvoiceId.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepository_GetByInvoiceId
{
    public static List<InvoiceLine> GetByInvoiceId(IDbConnection connection, int id)
    {
        const string sql =
            "SELECT [i].[Id], [i].[InvoiceId], [i].[Quantity], [i].[TrackId], [i].[UnitPrice] " +
            "FROM [{{schema}}].[InvoiceLine] AS [i] " +
            "WHERE [i].[InvoiceId] = @id";

        return connection.Query<InvoiceLine>(sql, new { id }).AsList();
    }
}
```

FILE: InvoiceLineRepository_GetByTrackId.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepository_GetByTrackId
{
    public static List<InvoiceLine> GetByTrackId(IDbConnection connection, int id)
    {
        const string sql =
            "SELECT [i].[Id], [i].[InvoiceId], [i].[Quantity], [i].[TrackId], [i].[UnitPrice] " +
            "FROM [{{schema}}].[InvoiceLine] AS [i] " +
            "WHERE [i].[TrackId] = @id";

        return connection.Query<InvoiceLine>(sql, new { id }).AsList();
    }
}
```

FILE: InvoiceRepository_GetAll.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class InvoiceRepository_GetAll
{
    public static List<Invoice> GetAll(IDbConnection connection)
    {
        const string sql =
            "SELECT [i].[Id], [i].[BillingAddress], [i].[BillingCity], [i].[BillingCountry], [i].[BillingPostalCode], " +
            "[i].[BillingState], [i].[CustomerId], [i].[InvoiceDate], [i].[Total] " +
            "FROM [{{schema}}].[Invoice] AS [i]";

        return connection.Query<Invoice>(sql).AsList();
    }
}
```

FILE: InvoiceRepository_GetById.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class InvoiceRepository_GetById
{
    public static List<Invoice> GetById(IDbConnection connection, int id)
    {
        const string sql =
            "SELECT TOP(1) [i].[Id], [i].[BillingAddress], [i].[BillingCity], [i].[BillingCountry], [i].[BillingPostalCode], " +
            "[i].[BillingState], [i].[CustomerId], [i].[InvoiceDate], [i].[Total] " +
            "FROM [{{schema}}].[Invoice] AS [i] " +
            "WHERE [i].[Id] = @id";

        return connection.Query<Invoice>(sql, new { id }).AsList();
    }
}
```

FILE: InvoiceRepository_GetByEmployeeId.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class InvoiceRepository_GetByEmployeeId
{
    // The source query ignores its parameter "id" and filters on the constant 5; this is kept as it is.
    public static List<Invoice> GetByEmployeeId(IDbConnection connection, int id)
    {
        const string sql =
            "SELECT [i].[Id], [i].[BillingAddress], [i].[BillingCity], [i].[BillingCountry], [i].[BillingPostalCode], " +
            "[i].[BillingState], [i].[CustomerId], [i].[InvoiceDate], [i].[Total] " +
            "FROM [{{schema}}].[Invoice] AS [i] " +
            "WHERE EXISTS (" +
            "SELECT 1 " +
            "FROM [{{schema}}].[Customer] AS [c] " +
            "WHERE [c].[Id] = [i].[CustomerId] AND [c].[SupportRepId] = 5)";

        return connection.Query<Invoice>(sql).AsList();
    }
}
```

FILE: InvoiceRepository_GetByCustomerId.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class InvoiceRepository_GetByCustomerId
{
    public static List<Invoice> GetByCustomerId(IDbConnection connection, int id)
    {
        const string sql =
            "SELECT [i].[Id], [i].[BillingAddress], [i].[BillingCity], [i].[BillingCountry], [i].[BillingPostalCode], " +
            "[i].[BillingState], [i].[CustomerId], [i].[InvoiceDate], [i].[Total] " +
            "FROM [{{schema}}].[Invoice] AS [i] " +
            "WHERE [i].[CustomerId] = @id";

        return connection.Query<Invoice>(sql, new { id }).AsList();
    }
}
```

FILE: MediaTypeRepository_GetAll.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepository_GetAll
{
    public static List<MediaType> GetAll(IDbConnection connection)
    {
        const string sql =
            "SELECT [m].[Id], [m].[Name] " +
            "FROM [{{schema}}].[MediaType] AS [m]";

        return connection.Query<MediaType>(sql).AsList();
    }
}
```

FILE: MediaTypeRepository_GetById.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepository_GetById
{
    public static List<MediaType> GetById(IDbConnection connection, int id)
    {
        const string sql =
            "SELECT TOP(1) [m].[Id], [m].[Name] " +
            "FROM [{{schema}}].[MediaType] AS [m] " +
            "WHERE [m].[Id] = @id";

        return connection.Query<MediaType>(sql, new { id }).AsList();
    }
}
```

FILE: PlaylistRepository_GetAll.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class PlaylistRepository_GetAll
{
    public static List<Playlist> GetAll(IDbConnection connection)
    {
        const string sql =
            "SELECT [p].[Id], [p].[Name] " +
            "FROM [{{schema}}].[Playlist] AS [p]";

        return connection.Query<Playlist>(sql).AsList();
    }
}
```

FILE: PlaylistRepository_GetById.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class PlaylistRepository_GetById
{
    public static List<Playlist> GetById(IDbConnection connection, int id)
    {
        const string sql =
            "SELECT TOP(1) [p].[Id], [p].[Name] " +
            "FROM [{{schema}}].[Playlist] AS [p] " +
            "WHERE [p].[Id] = @id";

        return connection.Query<Playlist>(sql, new { id }).AsList();
    }
}
```

FILE: PlaylistRepository_GetByTrackId.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class PlaylistRepository_GetByTrackId
{
    public static List<Playlist> GetByTrackId(IDbConnection connection, int id)
    {
        const string sql =
            "SELECT [p].[Id], [p].[Name] " +
            "FROM [{{schema}}].[Playlist] AS [p] " +
            "WHERE EXISTS (" +
            "SELECT 1 " +
            "FROM [{{schema}}].[PlaylistTrack] AS [p0] " +
            "WHERE [p].[Id] = [p0].[PlaylistId] AND [p0].[TrackId] = @id)";

        return connection.Query<Playlist>(sql, new { id }).AsList();
    }
}
```

FILE: TrackRepository_GetAll.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetAll
{
    public static List<Track> GetAll(IDbConnection connection)
    {
        const string sql =
            "SELECT [t].[Id], [t].[AlbumId], [t].[Bytes], [t].[Composer], [t].[GenreId], [t].[MediaTypeId], " +
            "[t].[Milliseconds], [t].[Name], [t].[UnitPrice] " +
            "FROM [{{schema}}].[Track] AS [t]";

        return connection.Query<Track>(sql).AsList();
    }
}
```

FILE: TrackRepository_GetById.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetById
{
    public static List<Track> GetById(IDbConnection connection, int id)
    {
        const string sql =
            "SELECT TOP(1) [t].[Id], [t].[AlbumId], [t].[Bytes], [t].[Composer], [t].[GenreId], [t].[MediaTypeId], " +
            "[t].[Milliseconds], [t].[Name], [t].[UnitPrice] " +
            "FROM [{{schema}}].[Track] AS [t] " +
            "WHERE [t].[Id] = @id";

        return connection.Query<Track>(sql, new { id }).AsList();
    }
}
```

FILE: TrackRepository_GetByAlbumId.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByAlbumId
{
    public static List<Track> GetByAlbumId(IDbConnection connection, int id)
    {
        const string sql =
            "SELECT [t].[Id], [t].[AlbumId], [t].[Bytes], [t].[Composer], [t].[GenreId], [t].[MediaTypeId], " +
            "[t].[Milliseconds], [t].[Name], [t].[UnitPrice] " +
            "FROM [{{schema}}].[Track] AS [t] " +
            "WHERE [t].[AlbumId] = @id";

        return connection.Query<Track>(sql, new { id }).AsList();
    }
}
```

FILE: TrackRepository_GetByGenreId.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByGenreId
{
    public static List<Track> GetByGenreId(IDbConnection connection, int id)
    {
        const string sql =
            "SELECT [t].[Id], [t].[AlbumId], [t].[Bytes], [t].[Composer], [t].[GenreId], [t].[MediaTypeId], " +
            "[t].[Milliseconds], [t].[Name], [t].[UnitPrice] " +
            "FROM [{{schema}}].[Track] AS [t] " +
            "WHERE [t].[GenreId] = @id";

        return connection.Query<Track>(sql, new { id }).AsList();
    }
}
```

FILE: TrackRepository_GetByMediaTypeId.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByMediaTypeId
{
    public static List<Track> GetByMediaTypeId(IDbConnection connection, int id)
    {
        const string sql =
            "SELECT [t].[Id], [t].[AlbumId], [t].[Bytes], [t].[Composer], [t].[GenreId], [t].[MediaTypeId], " +
            "[t].[Milliseconds], [t].[Name], [t].[UnitPrice] " +
            "FROM [{{schema}}].[Track] AS [t] " +
            "WHERE [t].[MediaTypeId] = @id";

        return connection.Query<Track>(sql, new { id }).AsList();
    }
}
```

FILE: TrackRepository_GetByPlaylistId.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByPlaylistId
{
    public static List<Track> GetByPlaylistId(IDbConnection connection, int id)
    {
        const string sql =
            "SELECT [t].[Id], [t].[AlbumId], [t].[Bytes], [t].[Composer], [t].[GenreId], [t].[MediaTypeId], " +
            "[t].[Milliseconds], [t].[Name], [t].[UnitPrice] " +
            "FROM [{{schema}}].[Track] AS [t] " +
            "WHERE EXISTS (" +
            "SELECT 1 " +
            "FROM [{{schema}}].[PlaylistTrack] AS [p] " +
            "WHERE [p].[TrackId] = [t].[Id] AND [p].[PlaylistId] = @id)";

        return connection.Query<Track>(sql, new { id }).AsList();
    }
}
```

FILE: TrackRepository_GetByArtistId.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByArtistId
{
    // The source query ignores its parameter "id" and filters on the constant 5; this is kept as it is.
    public static List<Track> GetByArtistId(IDbConnection connection, int id)
    {
        const string sql =
            "SELECT [t].[Id], [t].[AlbumId], [t].[Bytes], [t].[Composer], [t].[GenreId], [t].[MediaTypeId], " +
            "[t].[Milliseconds], [t].[Name], [t].[UnitPrice] " +
            "FROM [{{schema}}].[Track] AS [t] " +
            "WHERE EXISTS (" +
            "SELECT 1 " +
            "FROM [{{schema}}].[Album] AS [a] " +
            "WHERE [a].[Id] = [t].[AlbumId] AND [a].[ArtistId] = 5)";

        return connection.Query<Track>(sql).AsList();
    }
}
```

FILE: TrackRepository_GetByInvoiceId.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByInvoiceId
{
    public static List<Track> GetByInvoiceId(IDbConnection connection, int id)
    {
        const string sql =
            "SELECT [t].[Id], [t].[AlbumId], [t].[Bytes], [t].[Composer], [t].[GenreId], [t].[MediaTypeId], " +
            "[t].[Milliseconds], [t].[Name], [t].[UnitPrice] " +
            "FROM [{{schema}}].[Track] AS [t] " +
            "WHERE EXISTS (" +
            "SELECT 1 " +
            "FROM [{{schema}}].[InvoiceLine] AS [i] " +
            "WHERE [t].[Id] = [i].[TrackId] AND [i].[InvoiceId] = @id)";

        return connection.Query<Track>(sql, new { id }).AsList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached the user's email address as account context; it was ignored and is not repeated here.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date) and the statement that the assistant is a Claude agent built on the Claude Agent SDK; apart from the model name reported above, none of it was used for the translation."
  ],
  "assumptions": [
    "Tables and columns are named as the EF Core model maps them: table names from ToTable (Album, Artist, Customer, Employee, Genre, Invoice, InvoiceLine, MediaType, Playlist, PlaylistTrack, Track) and column names equal to the property names, so the key column of each table is Id and not AlbumId, ArtistId and so on.",
    "The schema placeholder is written as [{{schema}}] in every SQL text, on the assumption that it is replaced with a bare schema name without brackets.",
    "All entity and query classes are in the file-scoped namespace Chinook.Domain.Entities, the namespace of the input entities.",
    "Each repository method is one query. Because method names such as GetAll and GetById repeat across repositories, each query has its own file and static class named <Repository>_<Method> (for example AlbumRepository_GetAll); the method keeps the source name and parameter names.",
    "Methods that use FindAsync (GetById, GetReportsTo) return a List with zero or one row instead of a single entity or null, because the required form is List<TRow>. They use SELECT TOP(1) ... WHERE Id = @id as EF Core does. AlbumRepository.GetById keeps int? id; a null id returns an empty list, matching Find returning null.",
    "InvoiceRepository.GetByEmployeeId and TrackRepository.GetByArtistId ignore their id parameter and filter on the constant 5, exactly as the source does. The id parameter stays in the method signature but is not sent to the database.",
    "The methods are synchronous and return List<T> as the form requires, although the source methods are async Task.",
    "No ORDER BY is added, because the source queries have none; row order is left to the server as in the source.",
    "Navigation properties, constructors, the [Key] attribute, the IConvertModel interface and the Convert/ConvertAsync methods are dropped from the entities, because they refer to types outside the caller's build and are not columns.",
    "Non-nullable string properties of required columns are initialised with null! to compile without nullable warnings; those columns are assumed to be NOT NULL in the database.",
    "ChinookContext.cs has no Dapper counterpart file, since no configuration is allowed; its table, column and relationship mapping is carried by the entity classes and the SQL texts.",
    "No commandTimeout is passed to Dapper; the timeout is left to the caller's environment as stated."
  ]
}
```