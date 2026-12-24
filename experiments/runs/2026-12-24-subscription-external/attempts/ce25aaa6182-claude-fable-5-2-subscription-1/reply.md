FILE: Album.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

public class Album
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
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

namespace Chinook.Domain.Entities;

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

FILE: AlbumRepository_GetAll.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class AlbumRepository_GetAll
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

FILE: AlbumRepository_GetById.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class AlbumRepository_GetById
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

FILE: AlbumRepository_GetByArtistId.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class AlbumRepository_GetByArtistId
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

FILE: ArtistRepository_GetAll.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class ArtistRepository_GetAll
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

FILE: ArtistRepository_GetById.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class ArtistRepository_GetById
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

FILE: CustomerRepository_GetAll.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class CustomerRepository_GetAll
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

FILE: CustomerRepository_GetById.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class CustomerRepository_GetById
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

FILE: CustomerRepository_GetBySupportRepId.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class CustomerRepository_GetBySupportRepId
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

FILE: EmployeeRepository_GetAll.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class EmployeeRepository_GetAll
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

FILE: EmployeeRepository_GetById.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class EmployeeRepository_GetById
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

FILE: EmployeeRepository_GetReportsTo.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class EmployeeRepository_GetReportsTo
{
    public static List<Employee> GetReportsTo(IDbConnection connection, int id)
    {
        // The source looks the employee up by its primary key (FindAsync(id)), exactly as GetById does.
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

FILE: EmployeeRepository_GetDirectReports.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class EmployeeRepository_GetDirectReports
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

FILE: GenreRepository_GetAll.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class GenreRepository_GetAll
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

FILE: GenreRepository_GetById.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class GenreRepository_GetById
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

FILE: InvoiceLineRepository_GetAll.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepository_GetAll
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

FILE: InvoiceLineRepository_GetById.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepository_GetById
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

FILE: InvoiceLineRepository_GetByInvoiceId.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepository_GetByInvoiceId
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

FILE: InvoiceLineRepository_GetByTrackId.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepository_GetByTrackId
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

FILE: InvoiceRepository_GetAll.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class InvoiceRepository_GetAll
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

FILE: InvoiceRepository_GetById.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class InvoiceRepository_GetById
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

FILE: InvoiceRepository_GetByEmployeeId.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class InvoiceRepository_GetByEmployeeId
{
    public static List<Invoice> GetByEmployeeId(IDbConnection connection, int id)
    {
        // The source query ignores its parameter and filters on the constant 5; this is kept as it is.
        _ = id;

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

FILE: InvoiceRepository_GetByCustomerId.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class InvoiceRepository_GetByCustomerId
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

FILE: MediaTypeRepository_GetAll.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepository_GetAll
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

FILE: MediaTypeRepository_GetById.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepository_GetById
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

FILE: PlaylistRepository_GetAll.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class PlaylistRepository_GetAll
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

FILE: PlaylistRepository_GetById.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class PlaylistRepository_GetById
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

FILE: PlaylistRepository_GetByTrackId.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class PlaylistRepository_GetByTrackId
{
    public static List<Playlist> GetByTrackId(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT [p].[Id], [p].[Name]
            FROM [{{schema}}].[Playlist] AS [p]
            WHERE EXISTS (
                SELECT 1
                FROM [{{schema}}].[PlaylistTrack] AS [p0]
                WHERE [p].[Id] = [p0].[PlaylistId] AND [p0].[TrackId] = @id)
            """;

        return connection.Query<Playlist>(sql, new { id }).ToList();
    }
}
```

FILE: TrackRepository_GetAll.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetAll
{
    public static List<Track> GetAll(IDbConnection connection)
    {
        const string sql = """
            SELECT [t].[Id], [t].[Name], [t].[AlbumId], [t].[MediaTypeId], [t].[GenreId], [t].[Composer],
                   [t].[Milliseconds], [t].[Bytes], [t].[UnitPrice]
            FROM [{{schema}}].[Track] AS [t]
            """;

        return connection.Query<Track>(sql).ToList();
    }
}
```

FILE: TrackRepository_GetById.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetById
{
    public static List<Track> GetById(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT TOP(1) [t].[Id], [t].[Name], [t].[AlbumId], [t].[MediaTypeId], [t].[GenreId], [t].[Composer],
                   [t].[Milliseconds], [t].[Bytes], [t].[UnitPrice]
            FROM [{{schema}}].[Track] AS [t]
            WHERE [t].[Id] = @id
            """;

        return connection.Query<Track>(sql, new { id }).ToList();
    }
}
```

FILE: TrackRepository_GetByAlbumId.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByAlbumId
{
    public static List<Track> GetByAlbumId(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT [t].[Id], [t].[Name], [t].[AlbumId], [t].[MediaTypeId], [t].[GenreId], [t].[Composer],
                   [t].[Milliseconds], [t].[Bytes], [t].[UnitPrice]
            FROM [{{schema}}].[Track] AS [t]
            WHERE [t].[AlbumId] = @id
            """;

        return connection.Query<Track>(sql, new { id }).ToList();
    }
}
```

FILE: TrackRepository_GetByGenreId.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByGenreId
{
    public static List<Track> GetByGenreId(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT [t].[Id], [t].[Name], [t].[AlbumId], [t].[MediaTypeId], [t].[GenreId], [t].[Composer],
                   [t].[Milliseconds], [t].[Bytes], [t].[UnitPrice]
            FROM [{{schema}}].[Track] AS [t]
            WHERE [t].[GenreId] = @id
            """;

        return connection.Query<Track>(sql, new { id }).ToList();
    }
}
```

FILE: TrackRepository_GetByMediaTypeId.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByMediaTypeId
{
    public static List<Track> GetByMediaTypeId(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT [t].[Id], [t].[Name], [t].[AlbumId], [t].[MediaTypeId], [t].[GenreId], [t].[Composer],
                   [t].[Milliseconds], [t].[Bytes], [t].[UnitPrice]
            FROM [{{schema}}].[Track] AS [t]
            WHERE [t].[MediaTypeId] = @id
            """;

        return connection.Query<Track>(sql, new { id }).ToList();
    }
}
```

FILE: TrackRepository_GetByPlaylistId.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByPlaylistId
{
    public static List<Track> GetByPlaylistId(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT [t].[Id], [t].[Name], [t].[AlbumId], [t].[MediaTypeId], [t].[GenreId], [t].[Composer],
                   [t].[Milliseconds], [t].[Bytes], [t].[UnitPrice]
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

FILE: TrackRepository_GetByArtistId.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByArtistId
{
    public static List<Track> GetByArtistId(IDbConnection connection, int id)
    {
        // The source query ignores its parameter and filters on the constant 5; this is kept as it is.
        _ = id;

        const string sql = """
            SELECT [t].[Id], [t].[Name], [t].[AlbumId], [t].[MediaTypeId], [t].[GenreId], [t].[Composer],
                   [t].[Milliseconds], [t].[Bytes], [t].[UnitPrice]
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

FILE: TrackRepository_GetByInvoiceId.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByInvoiceId
{
    public static List<Track> GetByInvoiceId(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT [t].[Id], [t].[Name], [t].[AlbumId], [t].[MediaTypeId], [t].[GenreId], [t].[Composer],
                   [t].[Milliseconds], [t].[Bytes], [t].[UnitPrice]
            FROM [{{schema}}].[Track] AS [t]
            WHERE EXISTS (
                SELECT 1
                FROM [{{schema}}].[InvoiceLine] AS [i]
                WHERE [t].[Id] = [i].[TrackId] AND [i].[InvoiceId] = @id)
            """;

        return connection.Query<Track>(sql, new { id }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "System prompt of the interface: environment description (working directory, platform, shell, OS version, today's date, model name and ID). Ignored for the translation; only the model name was used to fill the 'model' field of this report.",
    "An automatically attached system reminder containing the user's e-mail address. Ignored and not used anywhere in the translation."
  ],
  "assumptions": [
    "Entity classes and query classes are placed in the file-scoped namespace Chinook.Domain.Entities, the namespace of the input entity classes.",
    "Entities are reduced to plain classes with only the column properties: navigation properties, constructors, the IConvertModel interface, the Convert/ConvertAsync methods and the [Key] attribute are dropped, because they depend on types outside the input (ApiModels, Converters) and Dapper does not use them.",
    "Non-nullable string properties are initialised with string.Empty to compile cleanly with nullable reference types enabled; the corresponding columns are NOT NULL, so Dapper always overwrites the value.",
    "The method names GetAll and GetById repeat across repositories, so each query file holds one static class named <Repository>_<Method> (for example AlbumRepository_GetAll) with the method keeping the source name (GetAll); the file name equals the class name.",
    "ChinookContext.cs has no counterpart file in Dapper: its table mapping is carried by the entity classes and by the table names, written as [{{schema}}].[Table], in every SQL text. No table attribute is used.",
    "Repository methods that return a single entity through FindAsync (GetById, EmployeeRepository.GetReportsTo) are translated to methods returning a List with zero or one row (SELECT TOP(1) ... WHERE [Id] = @id), because the required method shape returns List<TRow>.",
    "AlbumRepository.GetById keeps its int? parameter; a null id yields an empty list, as [Id] = NULL matches no row, which corresponds to FindAsync returning null.",
    "EmployeeRepository.GetReportsTo is translated literally: the source looks the employee up by primary key with the given id, the same as GetById.",
    "InvoiceRepository.GetByEmployeeId and TrackRepository.GetByArtistId ignore their id parameter in the source and filter on the constant 5 (SupportRepId == 5, ArtistId == 5). This behaviour is preserved: the methods still take id, but the SQL uses the literal 5 and no parameter is passed.",
    "The source queries have no ORDER BY, so none is added; the order of the rows is whatever the server returns.",
    "The async source methods are translated to synchronous methods, as the required signature returns List<TRow>; Dapper's buffered Query is used and materialised with ToList().",
    "No command timeout, transaction or Dapper setting is set by the translated code; the connection is used as given.",
    "Redundant using directives (System, System.Collections.Generic, System.Linq) are written explicitly in the files although the caller supplies them implicitly; they produce only hidden diagnostics."
  ]
}
```