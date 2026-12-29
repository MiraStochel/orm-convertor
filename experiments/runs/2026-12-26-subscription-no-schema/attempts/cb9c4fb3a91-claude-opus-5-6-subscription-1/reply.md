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
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class AlbumRepositoryGetAll
{
    public static List<Album> GetAll(IDbConnection connection)
    {
        const string sql = """
            SELECT [a].[Id], [a].[Title], [a].[ArtistId]
            FROM [{{schema}}].[Album] AS [a]
            """;

        return connection.Query<Album>(sql).ToList();
    }
}
```

FILE: AlbumRepositoryGetById.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class AlbumRepositoryGetById
{
    public static List<Album> GetById(IDbConnection connection, int? id)
    {
        const string sql = """
            SELECT TOP(1) [a].[Id], [a].[Title], [a].[ArtistId]
            FROM [{{schema}}].[Album] AS [a]
            WHERE [a].[Id] = @id
            """;

        return connection.Query<Album>(sql, new { id }).ToList();
    }
}
```

FILE: AlbumRepositoryGetByArtistId.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class AlbumRepositoryGetByArtistId
{
    public static List<Album> GetByArtistId(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT [a].[Id], [a].[Title], [a].[ArtistId]
            FROM [{{schema}}].[Album] AS [a]
            WHERE [a].[ArtistId] = @id
            """;

        return connection.Query<Album>(sql, new { id }).ToList();
    }
}
```

FILE: ArtistRepositoryGetAll.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class ArtistRepositoryGetAll
{
    public static List<Artist> GetAll(IDbConnection connection)
    {
        const string sql = """
            SELECT [a].[Id], [a].[Name]
            FROM [{{schema}}].[Artist] AS [a]
            """;

        return connection.Query<Artist>(sql).ToList();
    }
}
```

FILE: ArtistRepositoryGetById.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class ArtistRepositoryGetById
{
    public static List<Artist> GetById(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT TOP(1) [a].[Id], [a].[Name]
            FROM [{{schema}}].[Artist] AS [a]
            WHERE [a].[Id] = @id
            """;

        return connection.Query<Artist>(sql, new { id }).ToList();
    }
}
```

FILE: CustomerRepositoryGetAll.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class CustomerRepositoryGetAll
{
    public static List<Customer> GetAll(IDbConnection connection)
    {
        const string sql = """
            SELECT [c].[Id], [c].[FirstName], [c].[LastName], [c].[Company], [c].[Address], [c].[City], [c].[State],
                   [c].[Country], [c].[PostalCode], [c].[Phone], [c].[Fax], [c].[Email], [c].[SupportRepId]
            FROM [{{schema}}].[Customer] AS [c]
            """;

        return connection.Query<Customer>(sql).ToList();
    }
}
```

FILE: CustomerRepositoryGetById.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class CustomerRepositoryGetById
{
    public static List<Customer> GetById(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT TOP(1) [c].[Id], [c].[FirstName], [c].[LastName], [c].[Company], [c].[Address], [c].[City], [c].[State],
                   [c].[Country], [c].[PostalCode], [c].[Phone], [c].[Fax], [c].[Email], [c].[SupportRepId]
            FROM [{{schema}}].[Customer] AS [c]
            WHERE [c].[Id] = @id
            """;

        return connection.Query<Customer>(sql, new { id }).ToList();
    }
}
```

FILE: CustomerRepositoryGetBySupportRepId.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class CustomerRepositoryGetBySupportRepId
{
    public static List<Customer> GetBySupportRepId(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT [c].[Id], [c].[FirstName], [c].[LastName], [c].[Company], [c].[Address], [c].[City], [c].[State],
                   [c].[Country], [c].[PostalCode], [c].[Phone], [c].[Fax], [c].[Email], [c].[SupportRepId]
            FROM [{{schema}}].[Customer] AS [c]
            WHERE [c].[SupportRepId] = @id
            """;

        return connection.Query<Customer>(sql, new { id }).ToList();
    }
}
```

FILE: EmployeeRepositoryGetAll.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetAll
{
    public static List<Employee> GetAll(IDbConnection connection)
    {
        const string sql = """
            SELECT [e].[Id], [e].[LastName], [e].[FirstName], [e].[Title], [e].[ReportsTo], [e].[BirthDate], [e].[HireDate],
                   [e].[Address], [e].[City], [e].[State], [e].[Country], [e].[PostalCode], [e].[Phone], [e].[Fax], [e].[Email]
            FROM [{{schema}}].[Employee] AS [e]
            """;

        return connection.Query<Employee>(sql).ToList();
    }
}
```

FILE: EmployeeRepositoryGetById.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetById
{
    public static List<Employee> GetById(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT TOP(1) [e].[Id], [e].[LastName], [e].[FirstName], [e].[Title], [e].[ReportsTo], [e].[BirthDate], [e].[HireDate],
                   [e].[Address], [e].[City], [e].[State], [e].[Country], [e].[PostalCode], [e].[Phone], [e].[Fax], [e].[Email]
            FROM [{{schema}}].[Employee] AS [e]
            WHERE [e].[Id] = @id
            """;

        return connection.Query<Employee>(sql, new { id }).ToList();
    }
}
```

FILE: EmployeeRepositoryGetReportsTo.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetReportsTo
{
    public static List<Employee> GetReportsTo(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT TOP(1) [e].[Id], [e].[LastName], [e].[FirstName], [e].[Title], [e].[ReportsTo], [e].[BirthDate], [e].[HireDate],
                   [e].[Address], [e].[City], [e].[State], [e].[Country], [e].[PostalCode], [e].[Phone], [e].[Fax], [e].[Email]
            FROM [{{schema}}].[Employee] AS [e]
            WHERE [e].[Id] = @id
            """;

        return connection.Query<Employee>(sql, new { id }).ToList();
    }
}
```

FILE: EmployeeRepositoryGetDirectReports.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetDirectReports
{
    public static List<Employee> GetDirectReports(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT [e].[Id], [e].[LastName], [e].[FirstName], [e].[Title], [e].[ReportsTo], [e].[BirthDate], [e].[HireDate],
                   [e].[Address], [e].[City], [e].[State], [e].[Country], [e].[PostalCode], [e].[Phone], [e].[Fax], [e].[Email]
            FROM [{{schema}}].[Employee] AS [e]
            WHERE [e].[ReportsTo] = @id
            """;

        return connection.Query<Employee>(sql, new { id }).ToList();
    }
}
```

FILE: GenreRepositoryGetAll.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class GenreRepositoryGetAll
{
    public static List<Genre> GetAll(IDbConnection connection)
    {
        const string sql = """
            SELECT [g].[Id], [g].[Name]
            FROM [{{schema}}].[Genre] AS [g]
            """;

        return connection.Query<Genre>(sql).ToList();
    }
}
```

FILE: GenreRepositoryGetById.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class GenreRepositoryGetById
{
    public static List<Genre> GetById(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT TOP(1) [g].[Id], [g].[Name]
            FROM [{{schema}}].[Genre] AS [g]
            WHERE [g].[Id] = @id
            """;

        return connection.Query<Genre>(sql, new { id }).ToList();
    }
}
```

FILE: InvoiceLineRepositoryGetAll.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetAll
{
    public static List<InvoiceLine> GetAll(IDbConnection connection)
    {
        const string sql = """
            SELECT [i].[Id], [i].[InvoiceId], [i].[TrackId], [i].[UnitPrice], [i].[Quantity]
            FROM [{{schema}}].[InvoiceLine] AS [i]
            """;

        return connection.Query<InvoiceLine>(sql).ToList();
    }
}
```

FILE: InvoiceLineRepositoryGetById.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetById
{
    public static List<InvoiceLine> GetById(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT TOP(1) [i].[Id], [i].[InvoiceId], [i].[TrackId], [i].[UnitPrice], [i].[Quantity]
            FROM [{{schema}}].[InvoiceLine] AS [i]
            WHERE [i].[Id] = @id
            """;

        return connection.Query<InvoiceLine>(sql, new { id }).ToList();
    }
}
```

FILE: InvoiceLineRepositoryGetByInvoiceId.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetByInvoiceId
{
    public static List<InvoiceLine> GetByInvoiceId(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT [i].[Id], [i].[InvoiceId], [i].[TrackId], [i].[UnitPrice], [i].[Quantity]
            FROM [{{schema}}].[InvoiceLine] AS [i]
            WHERE [i].[InvoiceId] = @id
            """;

        return connection.Query<InvoiceLine>(sql, new { id }).ToList();
    }
}
```

FILE: InvoiceLineRepositoryGetByTrackId.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetByTrackId
{
    public static List<InvoiceLine> GetByTrackId(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT [i].[Id], [i].[InvoiceId], [i].[TrackId], [i].[UnitPrice], [i].[Quantity]
            FROM [{{schema}}].[InvoiceLine] AS [i]
            WHERE [i].[TrackId] = @id
            """;

        return connection.Query<InvoiceLine>(sql, new { id }).ToList();
    }
}
```

FILE: InvoiceRepositoryGetAll.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetAll
{
    public static List<Invoice> GetAll(IDbConnection connection)
    {
        const string sql = """
            SELECT [i].[Id], [i].[CustomerId], [i].[InvoiceDate], [i].[BillingAddress], [i].[BillingCity],
                   [i].[BillingState], [i].[BillingCountry], [i].[BillingPostalCode], [i].[Total]
            FROM [{{schema}}].[Invoice] AS [i]
            """;

        return connection.Query<Invoice>(sql).ToList();
    }
}
```

FILE: InvoiceRepositoryGetById.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetById
{
    public static List<Invoice> GetById(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT TOP(1) [i].[Id], [i].[CustomerId], [i].[InvoiceDate], [i].[BillingAddress], [i].[BillingCity],
                   [i].[BillingState], [i].[BillingCountry], [i].[BillingPostalCode], [i].[Total]
            FROM [{{schema}}].[Invoice] AS [i]
            WHERE [i].[Id] = @id
            """;

        return connection.Query<Invoice>(sql, new { id }).ToList();
    }
}
```

FILE: InvoiceRepositoryGetByEmployeeId.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetByEmployeeId
{
    // The source query compares SupportRepId with the constant 5 and ignores its parameter; this is kept.
    public static List<Invoice> GetByEmployeeId(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT [i].[Id], [i].[CustomerId], [i].[InvoiceDate], [i].[BillingAddress], [i].[BillingCity],
                   [i].[BillingState], [i].[BillingCountry], [i].[BillingPostalCode], [i].[Total]
            FROM [{{schema}}].[Invoice] AS [i]
            WHERE EXISTS (
                SELECT 1
                FROM [{{schema}}].[Customer] AS [c]
                WHERE [c].[Id] = [i].[CustomerId] AND [c].[SupportRepId] = 5)
            """;

        return connection.Query<Invoice>(sql).ToList();
    }
}
```

FILE: InvoiceRepositoryGetByCustomerId.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetByCustomerId
{
    public static List<Invoice> GetByCustomerId(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT [i].[Id], [i].[CustomerId], [i].[InvoiceDate], [i].[BillingAddress], [i].[BillingCity],
                   [i].[BillingState], [i].[BillingCountry], [i].[BillingPostalCode], [i].[Total]
            FROM [{{schema}}].[Invoice] AS [i]
            WHERE [i].[CustomerId] = @id
            """;

        return connection.Query<Invoice>(sql, new { id }).ToList();
    }
}
```

FILE: MediaTypeRepositoryGetAll.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepositoryGetAll
{
    public static List<MediaType> GetAll(IDbConnection connection)
    {
        const string sql = """
            SELECT [m].[Id], [m].[Name]
            FROM [{{schema}}].[MediaType] AS [m]
            """;

        return connection.Query<MediaType>(sql).ToList();
    }
}
```

FILE: MediaTypeRepositoryGetById.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepositoryGetById
{
    public static List<MediaType> GetById(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT TOP(1) [m].[Id], [m].[Name]
            FROM [{{schema}}].[MediaType] AS [m]
            WHERE [m].[Id] = @id
            """;

        return connection.Query<MediaType>(sql, new { id }).ToList();
    }
}
```

FILE: PlaylistRepositoryGetAll.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetAll
{
    public static List<Playlist> GetAll(IDbConnection connection)
    {
        const string sql = """
            SELECT [p].[Id], [p].[Name]
            FROM [{{schema}}].[Playlist] AS [p]
            """;

        return connection.Query<Playlist>(sql).ToList();
    }
}
```

FILE: PlaylistRepositoryGetById.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetById
{
    public static List<Playlist> GetById(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT TOP(1) [p].[Id], [p].[Name]
            FROM [{{schema}}].[Playlist] AS [p]
            WHERE [p].[Id] = @id
            """;

        return connection.Query<Playlist>(sql, new { id }).ToList();
    }
}
```

FILE: PlaylistRepositoryGetByTrackId.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetByTrackId
{
    public static List<Playlist> GetByTrackId(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT [p].[Id], [p].[Name]
            FROM [{{schema}}].[Playlist] AS [p]
            WHERE EXISTS (
                SELECT 1
                FROM [{{schema}}].[PlaylistTrack] AS [p0]
                WHERE [p0].[PlaylistId] = [p].[Id] AND [p0].[TrackId] = @id)
            """;

        return connection.Query<Playlist>(sql, new { id }).ToList();
    }
}
```

FILE: TrackRepositoryGetAll.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetAll
{
    public static List<Track> GetAll(IDbConnection connection)
    {
        const string sql = """
            SELECT [t].[Id], [t].[Name], [t].[AlbumId], [t].[MediaTypeId], [t].[GenreId],
                   [t].[Composer], [t].[Milliseconds], [t].[Bytes], [t].[UnitPrice]
            FROM [{{schema}}].[Track] AS [t]
            """;

        return connection.Query<Track>(sql).ToList();
    }
}
```

FILE: TrackRepositoryGetById.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetById
{
    public static List<Track> GetById(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT TOP(1) [t].[Id], [t].[Name], [t].[AlbumId], [t].[MediaTypeId], [t].[GenreId],
                   [t].[Composer], [t].[Milliseconds], [t].[Bytes], [t].[UnitPrice]
            FROM [{{schema}}].[Track] AS [t]
            WHERE [t].[Id] = @id
            """;

        return connection.Query<Track>(sql, new { id }).ToList();
    }
}
```

FILE: TrackRepositoryGetByAlbumId.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByAlbumId
{
    public static List<Track> GetByAlbumId(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT [t].[Id], [t].[Name], [t].[AlbumId], [t].[MediaTypeId], [t].[GenreId],
                   [t].[Composer], [t].[Milliseconds], [t].[Bytes], [t].[UnitPrice]
            FROM [{{schema}}].[Track] AS [t]
            WHERE [t].[AlbumId] = @id
            """;

        return connection.Query<Track>(sql, new { id }).ToList();
    }
}
```

FILE: TrackRepositoryGetByGenreId.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByGenreId
{
    public static List<Track> GetByGenreId(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT [t].[Id], [t].[Name], [t].[AlbumId], [t].[MediaTypeId], [t].[GenreId],
                   [t].[Composer], [t].[Milliseconds], [t].[Bytes], [t].[UnitPrice]
            FROM [{{schema}}].[Track] AS [t]
            WHERE [t].[GenreId] = @id
            """;

        return connection.Query<Track>(sql, new { id }).ToList();
    }
}
```

FILE: TrackRepositoryGetByMediaTypeId.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByMediaTypeId
{
    public static List<Track> GetByMediaTypeId(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT [t].[Id], [t].[Name], [t].[AlbumId], [t].[MediaTypeId], [t].[GenreId],
                   [t].[Composer], [t].[Milliseconds], [t].[Bytes], [t].[UnitPrice]
            FROM [{{schema}}].[Track] AS [t]
            WHERE [t].[MediaTypeId] = @id
            """;

        return connection.Query<Track>(sql, new { id }).ToList();
    }
}
```

FILE: TrackRepositoryGetByPlaylistId.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByPlaylistId
{
    public static List<Track> GetByPlaylistId(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT [t].[Id], [t].[Name], [t].[AlbumId], [t].[MediaTypeId], [t].[GenreId],
                   [t].[Composer], [t].[Milliseconds], [t].[Bytes], [t].[UnitPrice]
            FROM [{{schema}}].[Track] AS [t]
            WHERE EXISTS (
                SELECT 1
                FROM [{{schema}}].[PlaylistTrack] AS [p]
                WHERE [p].[TrackId] = [t].[Id] AND [p].[PlaylistId] = @id)
            """;

        return connection.Query<Track>(sql, new { id }).ToList();
    }
}
```

FILE: TrackRepositoryGetByArtistId.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByArtistId
{
    // The source query compares ArtistId with the constant 5 and ignores its parameter; this is kept.
    public static List<Track> GetByArtistId(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT [t].[Id], [t].[Name], [t].[AlbumId], [t].[MediaTypeId], [t].[GenreId],
                   [t].[Composer], [t].[Milliseconds], [t].[Bytes], [t].[UnitPrice]
            FROM [{{schema}}].[Track] AS [t]
            WHERE EXISTS (
                SELECT 1
                FROM [{{schema}}].[Album] AS [a]
                WHERE [a].[Id] = [t].[AlbumId] AND [a].[ArtistId] = 5)
            """;

        return connection.Query<Track>(sql).ToList();
    }
}
```

FILE: TrackRepositoryGetByInvoiceId.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByInvoiceId
{
    public static List<Track> GetByInvoiceId(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT [t].[Id], [t].[Name], [t].[AlbumId], [t].[MediaTypeId], [t].[GenreId],
                   [t].[Composer], [t].[Milliseconds], [t].[Bytes], [t].[UnitPrice]
            FROM [{{schema}}].[Track] AS [t]
            WHERE EXISTS (
                SELECT 1
                FROM [{{schema}}].[InvoiceLine] AS [i]
                WHERE [i].[TrackId] = [t].[Id] AND [i].[InvoiceId] = @id)
            """;

        return connection.Query<Track>(sql, new { id }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "System prompt of the interface (Claude Agent SDK): general instructions, a note on writing speed and time estimates, and the model name; not used for the translation",
    "Environment information supplied by the interface (working directory, operating system, shell, current date); ignored",
    "The user's e-mail address, attached automatically by Claude Code; ignored"
  ],
  "assumptions": [
    "Several repositories have queries of the same name (GetAll, GetById, GetByTrackId, GetByArtistId, GetByInvoiceId). Each method keeps its source name, and its static class and file are named <Repository><Query>, for example AlbumRepositoryGetAll, so that all names are unique in the one assembly.",
    "The query classes stand in the namespace of the entity classes, Chinook.Domain.Entities, not in the namespace of the source repositories.",
    "The asynchronous source queries become synchronous methods returning List<TRow>, as the required method shape demands.",
    "The FindAsync queries (every GetById, and GetReportsTo) become SELECT TOP(1) ... WHERE [Id] = @id. They return a list with one row, or an empty list where the source returns null.",
    "AlbumRepository.GetById keeps its nullable parameter int? id. For null the comparison is never true, so the list is empty, which corresponds to the null returned by FindAsync.",
    "InvoiceRepository.GetByEmployeeId and TrackRepository.GetByArtistId ignore their parameter in the source and compare with the constant 5. This looks like a bug in the source, but it is kept so that the same rows are returned; the parameter id stays in the signature unused.",
    "GetReportsTo looks up the employee whose Id equals the parameter, exactly as the source does; it does not follow the ReportsTo column.",
    "No source query orders its rows, so no ORDER BY was added and the row order is unspecified, as in the source.",
    "Navigation properties are left out of the entity classes, because no source query loads them (there is no Include and no projection) and they map to no column.",
    "The IConvertModel interface, the Convert and ConvertAsync methods and the API models are left out, because their types are not part of the input and the entities are to be plain classes.",
    "PlaylistTrack is translated as an entity class although no query returns it, because its table is mapped in the input.",
    "Column names equal the property names, following the EF Core convention, because the input configures no other column name. Index, key, length and constraint configuration has no counterpart in Dapper and is dropped.",
    "Required string properties are initialised with null! only to satisfy the nullable reference type analysis.",
    "{{schema}} is replaced with a bare schema name without brackets, so it is written inside brackets as [{{schema}}]."
  ]
}
```