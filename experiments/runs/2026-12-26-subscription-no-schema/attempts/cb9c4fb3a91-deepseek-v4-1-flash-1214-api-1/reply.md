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
using System.Linq;
using Dapper;

namespace Chinook.Domain.Entities;

public static partial class AlbumRepository
{
    public static List<Album> GetAll(IDbConnection connection)
    {
        const string sql = "SELECT Id, Title, ArtistId FROM {{schema}}.Album;";
        return connection.Query<Album>(sql, new { }).ToList();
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

public static partial class AlbumRepository
{
    public static List<Album> GetById(IDbConnection connection, int? id)
    {
        const string sql = "SELECT Id, Title, ArtistId FROM {{schema}}.Album WHERE Id = @id;";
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

public static partial class AlbumRepository
{
    public static List<Album> GetByArtistId(IDbConnection connection, int id)
    {
        const string sql = "SELECT Id, Title, ArtistId FROM {{schema}}.Album WHERE ArtistId = @id;";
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

public static partial class ArtistRepository
{
    public static List<Artist> GetAll(IDbConnection connection)
    {
        const string sql = "SELECT Id, Name FROM {{schema}}.Artist;";
        return connection.Query<Artist>(sql, new { }).ToList();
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

public static partial class ArtistRepository
{
    public static List<Artist> GetById(IDbConnection connection, int id)
    {
        const string sql = "SELECT Id, Name FROM {{schema}}.Artist WHERE Id = @id;";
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

public static partial class CustomerRepository
{
    public static List<Customer> GetAll(IDbConnection connection)
    {
        const string sql = """
            SELECT Id, FirstName, LastName, Company, Address, City, State, Country,
                   PostalCode, Phone, Fax, Email, SupportRepId
            FROM {{schema}}.Customer;
            """;
        return connection.Query<Customer>(sql, new { }).ToList();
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

public static partial class CustomerRepository
{
    public static List<Customer> GetById(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT Id, FirstName, LastName, Company, Address, City, State, Country,
                   PostalCode, Phone, Fax, Email, SupportRepId
            FROM {{schema}}.Customer
            WHERE Id = @id;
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

public static partial class CustomerRepository
{
    public static List<Customer> GetBySupportRepId(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT Id, FirstName, LastName, Company, Address, City, State, Country,
                   PostalCode, Phone, Fax, Email, SupportRepId
            FROM {{schema}}.Customer
            WHERE SupportRepId = @id;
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

public static partial class EmployeeRepository
{
    public static List<Employee> GetAll(IDbConnection connection)
    {
        const string sql = """
            SELECT Id, LastName, FirstName, Title, ReportsTo, BirthDate, HireDate,
                   Address, City, State, Country, PostalCode, Phone, Fax, Email
            FROM {{schema}}.Employee;
            """;
        return connection.Query<Employee>(sql, new { }).ToList();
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

public static partial class EmployeeRepository
{
    public static List<Employee> GetById(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT Id, LastName, FirstName, Title, ReportsTo, BirthDate, HireDate,
                   Address, City, State, Country, PostalCode, Phone, Fax, Email
            FROM {{schema}}.Employee
            WHERE Id = @id;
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

public static partial class EmployeeRepository
{
    public static List<Employee> GetReportsTo(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT Id, LastName, FirstName, Title, ReportsTo, BirthDate, HireDate,
                   Address, City, State, Country, PostalCode, Phone, Fax, Email
            FROM {{schema}}.Employee
            WHERE Id = @id;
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

public static partial class EmployeeRepository
{
    public static List<Employee> GetDirectReports(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT Id, LastName, FirstName, Title, ReportsTo, BirthDate, HireDate,
                   Address, City, State, Country, PostalCode, Phone, Fax, Email
            FROM {{schema}}.Employee
            WHERE ReportsTo = @id;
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

public static partial class GenreRepository
{
    public static List<Genre> GetAll(IDbConnection connection)
    {
        const string sql = "SELECT Id, Name FROM {{schema}}.Genre;";
        return connection.Query<Genre>(sql, new { }).ToList();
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

public static partial class GenreRepository
{
    public static List<Genre> GetById(IDbConnection connection, int id)
    {
        const string sql = "SELECT Id, Name FROM {{schema}}.Genre WHERE Id = @id;";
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

public static partial class InvoiceLineRepository
{
    public static List<InvoiceLine> GetAll(IDbConnection connection)
    {
        const string sql = "SELECT Id, InvoiceId, TrackId, UnitPrice, Quantity FROM {{schema}}.InvoiceLine;";
        return connection.Query<InvoiceLine>(sql, new { }).ToList();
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

public static partial class InvoiceLineRepository
{
    public static List<InvoiceLine> GetById(IDbConnection connection, int id)
    {
        const string sql = "SELECT Id, InvoiceId, TrackId, UnitPrice, Quantity FROM {{schema}}.InvoiceLine WHERE Id = @id;";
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

public static partial class InvoiceLineRepository
{
    public static List<InvoiceLine> GetByInvoiceId(IDbConnection connection, int id)
    {
        const string sql = "SELECT Id, InvoiceId, TrackId, UnitPrice, Quantity FROM {{schema}}.InvoiceLine WHERE InvoiceId = @id;";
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

public static partial class InvoiceLineRepository
{
    public static List<InvoiceLine> GetByTrackId(IDbConnection connection, int id)
    {
        const string sql = "SELECT Id, InvoiceId, TrackId, UnitPrice, Quantity FROM {{schema}}.InvoiceLine WHERE TrackId = @id;";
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

public static partial class InvoiceRepository
{
    public static List<Invoice> GetAll(IDbConnection connection)
    {
        const string sql = """
            SELECT Id, CustomerId, InvoiceDate, BillingAddress, BillingCity, BillingState,
                   BillingCountry, BillingPostalCode, Total
            FROM {{schema}}.Invoice;
            """;
        return connection.Query<Invoice>(sql, new { }).ToList();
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

public static partial class InvoiceRepository
{
    public static List<Invoice> GetById(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT Id, CustomerId, InvoiceDate, BillingAddress, BillingCity, BillingState,
                   BillingCountry, BillingPostalCode, Total
            FROM {{schema}}.Invoice
            WHERE Id = @id;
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

public static partial class InvoiceRepository
{
    public static List<Invoice> GetByEmployeeId(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT i.Id, i.CustomerId, i.InvoiceDate, i.BillingAddress, i.BillingCity,
                   i.BillingState, i.BillingCountry, i.BillingPostalCode, i.Total
            FROM {{schema}}.Invoice AS i
            WHERE EXISTS (
                SELECT 1
                FROM {{schema}}.Customer AS c
                WHERE c.Id = i.CustomerId
                  AND c.SupportRepId = 5
            );
            """;
        return connection.Query<Invoice>(sql, new { id }).ToList();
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

public static partial class InvoiceRepository
{
    public static List<Invoice> GetByCustomerId(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT Id, CustomerId, InvoiceDate, BillingAddress, BillingCity, BillingState,
                   BillingCountry, BillingPostalCode, Total
            FROM {{schema}}.Invoice
            WHERE CustomerId = @id;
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

public static partial class MediaTypeRepository
{
    public static List<MediaType> GetAll(IDbConnection connection)
    {
        const string sql = "SELECT Id, Name FROM {{schema}}.MediaType;";
        return connection.Query<MediaType>(sql, new { }).ToList();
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

public static partial class MediaTypeRepository
{
    public static List<MediaType> GetById(IDbConnection connection, int id)
    {
        const string sql = "SELECT Id, Name FROM {{schema}}.MediaType WHERE Id = @id;";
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

public static partial class PlaylistRepository
{
    public static List<Playlist> GetAll(IDbConnection connection)
    {
        const string sql = "SELECT Id, Name FROM {{schema}}.Playlist;";
        return connection.Query<Playlist>(sql, new { }).ToList();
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

public static partial class PlaylistRepository
{
    public static List<Playlist> GetById(IDbConnection connection, int id)
    {
        const string sql = "SELECT Id, Name FROM {{schema}}.Playlist WHERE Id = @id;";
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

public static partial class PlaylistRepository
{
    public static List<Playlist> GetByTrackId(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT p.Id, p.Name
            FROM {{schema}}.Playlist AS p
            WHERE EXISTS (
                SELECT 1
                FROM {{schema}}.PlaylistTrack AS pt
                WHERE pt.PlaylistId = p.Id
                  AND pt.TrackId = @id
            );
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

public static partial class TrackRepository
{
    public static List<Track> GetAll(IDbConnection connection)
    {
        const string sql = """
            SELECT Id, Name, AlbumId, MediaTypeId, GenreId, Composer, Milliseconds,
                   Bytes, UnitPrice
            FROM {{schema}}.Track;
            """;
        return connection.Query<Track>(sql, new { }).ToList();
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

public static partial class TrackRepository
{
    public static List<Track> GetById(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT Id, Name, AlbumId, MediaTypeId, GenreId, Composer, Milliseconds,
                   Bytes, UnitPrice
            FROM {{schema}}.Track
            WHERE Id = @id;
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

public static partial class TrackRepository
{
    public static List<Track> GetByAlbumId(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT Id, Name, AlbumId, MediaTypeId, GenreId, Composer, Milliseconds,
                   Bytes, UnitPrice
            FROM {{schema}}.Track
            WHERE AlbumId = @id;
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

public static partial class TrackRepository
{
    public static List<Track> GetByGenreId(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT Id, Name, AlbumId, MediaTypeId, GenreId, Composer, Milliseconds,
                   Bytes, UnitPrice
            FROM {{schema}}.Track
            WHERE GenreId = @id;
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

public static partial class TrackRepository
{
    public static List<Track> GetByMediaTypeId(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT Id, Name, AlbumId, MediaTypeId, GenreId, Composer, Milliseconds,
                   Bytes, UnitPrice
            FROM {{schema}}.Track
            WHERE MediaTypeId = @id;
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

public static partial class TrackRepository
{
    public static List<Track> GetByPlaylistId(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT t.Id, t.Name, t.AlbumId, t.MediaTypeId, t.GenreId, t.Composer,
                   t.Milliseconds, t.Bytes, t.UnitPrice
            FROM {{schema}}.Track AS t
            WHERE EXISTS (
                SELECT 1
                FROM {{schema}}.PlaylistTrack AS p
                WHERE p.TrackId = t.Id
                  AND p.PlaylistId = @id
            );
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

public static partial class TrackRepository
{
    public static List<Track> GetByArtistId(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT t.Id, t.Name, t.AlbumId, t.MediaTypeId, t.GenreId, t.Composer,
                   t.Milliseconds, t.Bytes, t.UnitPrice
            FROM {{schema}}.Track AS t
            WHERE EXISTS (
                SELECT 1
                FROM {{schema}}.Album AS a
                WHERE a.Id = t.AlbumId
                  AND a.ArtistId = 5
            );
            """;
        return connection.Query<Track>(sql, new { id }).ToList();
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

public static partial class TrackRepository
{
    public static List<Track> GetByInvoiceId(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT t.Id, t.Name, t.AlbumId, t.MediaTypeId, t.GenreId, t.Composer,
                   t.Milliseconds, t.Bytes, t.UnitPrice
            FROM {{schema}}.Track AS t
            WHERE EXISTS (
                SELECT 1
                FROM {{schema}}.InvoiceLine AS c
                WHERE c.TrackId = t.Id
                  AND c.InvoiceId = @id
            );
            """;
        return connection.Query<Track>(sql, new { id }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each repository query was translated into its own CSharpQuery file. To preserve repository and method names while satisfying the one-class-per-file requirement, the query classes are static partial classes named after the source repositories in the entity namespace.",
    "Methods corresponding to EF Core FindAsync return a List containing zero or one entity, as required by the List-returning query method shape.",
    "Only scalar mapped properties were retained on entity classes; navigation properties, constructors, conversion methods, interfaces, and EF configuration were omitted because Dapper does not map them.",
    "The source hard-coded value 5 was retained in InvoiceRepository.GetByEmployeeId and TrackRepository.GetByArtistId, and their unused id parameters were preserved.",
    "No ORDER BY clauses were added because the source EF Core queries specified no ordering.",
    "AlbumRepository.GetById accepts a nullable id and uses an equality predicate; a null id therefore returns no rows under normal SQL comparison semantics.",
    "Table and column names follow the mappings and conventions declared in the supplied context, with every table qualified by the literal placeholder {{schema}}."
  ]
}
```