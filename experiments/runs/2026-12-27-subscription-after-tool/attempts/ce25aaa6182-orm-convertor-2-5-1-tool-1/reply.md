FILE: Album.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

public class Album
{
    public string Title { get; set; }

    public int Id { get; set; }

    public int ArtistId { get; set; }

    public virtual Artist Artist { get; set; }

    public virtual List<Track> Tracks { get; set; }

}
```

FILE: Artist.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

public class Artist
{
    public string? Name { get; set; }

    public int Id { get; set; }

    public virtual List<Album> Albums { get; set; }

}
```

FILE: Customer.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

public class Customer
{
    public string? Address { get; set; }

    public string? City { get; set; }

    public string? Company { get; set; }

    public string? Country { get; set; }

    public string Email { get; set; }

    public string? Fax { get; set; }

    public string FirstName { get; set; }

    public string LastName { get; set; }

    public string? Phone { get; set; }

    public string? PostalCode { get; set; }

    public string? State { get; set; }

    public int Id { get; set; }

    public int? SupportRepId { get; set; }

    public virtual Employee SupportRep { get; set; }

    public virtual List<Invoice> Invoices { get; set; }

}
```

FILE: Employee.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

public class Employee
{
    public string? Address { get; set; }

    public DateTime? BirthDate { get; set; }

    public string? City { get; set; }

    public string? Country { get; set; }

    public string? Email { get; set; }

    public string? Fax { get; set; }

    public string FirstName { get; set; }

    public DateTime? HireDate { get; set; }

    public string LastName { get; set; }

    public string? Phone { get; set; }

    public string? PostalCode { get; set; }

    public string? State { get; set; }

    public string? Title { get; set; }

    public int Id { get; set; }

    public int? ReportsTo { get; set; }

    public virtual Employee ReportsToNavigation { get; set; }

    public virtual List<Customer> Customers { get; set; }

    public virtual List<Employee> InverseReportsToNavigation { get; set; }

}
```

FILE: Genre.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

public class Genre
{
    public string? Name { get; set; }

    public int Id { get; set; }

    public virtual List<Track> Tracks { get; set; }

}
```

FILE: Invoice.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

public class Invoice
{
    public string? BillingAddress { get; set; }

    public string? BillingCity { get; set; }

    public string? BillingCountry { get; set; }

    public string? BillingPostalCode { get; set; }

    public string? BillingState { get; set; }

    public DateTime InvoiceDate { get; set; }

    public decimal Total { get; set; }

    public int Id { get; set; }

    public int CustomerId { get; set; }

    public virtual Customer Customer { get; set; }

    public virtual List<InvoiceLine> InvoiceLines { get; set; }

}
```

FILE: InvoiceLine.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

public class InvoiceLine
{
    public decimal UnitPrice { get; set; }

    public int Id { get; set; }

    public int InvoiceId { get; set; }

    public int TrackId { get; set; }

    public int Quantity { get; set; }

    public virtual Invoice Invoice { get; set; }

    public virtual Track Track { get; set; }

}
```

FILE: MediaType.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

public class MediaType
{
    public string? Name { get; set; }

    public int Id { get; set; }

    public virtual List<Track> Tracks { get; set; }

}
```

FILE: Playlist.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

public class Playlist
{
    public string? Name { get; set; }

    public int Id { get; set; }

    public virtual List<PlaylistTrack> PlaylistTracks { get; set; }

}
```

FILE: PlaylistTrack.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

public class PlaylistTrack
{
    public int PlaylistId { get; set; }

    public int TrackId { get; set; }

    public virtual Playlist Playlist { get; set; }

    public virtual Track Track { get; set; }

}
```

FILE: Track.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

public class Track
{
    public string? Composer { get; set; }

    public string Name { get; set; }

    public decimal UnitPrice { get; set; }

    public int Id { get; set; }

    public int? AlbumId { get; set; }

    public int MediaTypeId { get; set; }

    public int? GenreId { get; set; }

    public int Milliseconds { get; set; }

    public int? Bytes { get; set; }

    public virtual Album? Album { get; set; }

    public virtual Genre? Genre { get; set; }

    public virtual MediaType? MediaType { get; set; }

    public virtual List<InvoiceLine> InvoiceLines { get; set; }

    public virtual List<PlaylistTrack> PlaylistTracks { get; set; }

}
```

FILE: GetAllQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class GetAllQuery
{
public static List<Album> GetAll(IDbConnection connection)
{
    return connection.Query<Album>(
        """
        SELECT *
        FROM Album AS a
        """).ToList();
}
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
SELECT *
FROM Album AS a
```

FILE: GetByIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class GetByIdQuery
{
public static List<Album> GetById(IDbConnection connection, int id)
{
    return connection.Query<Album>(
        """
        SELECT TOP (1) *
        FROM Album AS a2
        WHERE a2.Id = @id
        """, new { id }).ToList();
}
}
```

FILE: SqlQuery2.sql | SqlQuery
```sql
SELECT TOP (1) *
FROM Album AS a2
WHERE a2.Id = @id
```

FILE: GetByArtistIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class GetByArtistIdQuery
{
public static List<Album> GetByArtistId(IDbConnection connection, int id)
{
    return connection.Query<Album>(
        """
        SELECT *
        FROM Album AS a
        WHERE a.ArtistId = @id
        """, new { id }).ToList();
}
}
```

FILE: SqlQuery3.sql | SqlQuery
```sql
SELECT *
FROM Album AS a
WHERE a.ArtistId = @id
```

FILE: GetAll02Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class GetAll02Query
{
public static List<Artist> GetAll02(IDbConnection connection)
{
    return connection.Query<Artist>(
        """
        SELECT *
        FROM Artist AS a
        """).ToList();
}
}
```

FILE: SqlQuery4.sql | SqlQuery
```sql
SELECT *
FROM Artist AS a
```

FILE: GetById02Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class GetById02Query
{
public static List<Artist> GetById02(IDbConnection connection, int id)
{
    return connection.Query<Artist>(
        """
        SELECT TOP (1) *
        FROM Artist AS a2
        WHERE a2.Id = @id
        """, new { id }).ToList();
}
}
```

FILE: SqlQuery5.sql | SqlQuery
```sql
SELECT TOP (1) *
FROM Artist AS a2
WHERE a2.Id = @id
```

FILE: GetAll03Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class GetAll03Query
{
public static List<Customer> GetAll03(IDbConnection connection)
{
    return connection.Query<Customer>(
        """
        SELECT *
        FROM Customer AS c
        """).ToList();
}
}
```

FILE: SqlQuery6.sql | SqlQuery
```sql
SELECT *
FROM Customer AS c
```

FILE: GetById03Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class GetById03Query
{
public static List<Customer> GetById03(IDbConnection connection, int id)
{
    return connection.Query<Customer>(
        """
        SELECT TOP (1) *
        FROM Customer AS c2
        WHERE c2.Id = @id
        """, new { id }).ToList();
}
}
```

FILE: SqlQuery7.sql | SqlQuery
```sql
SELECT TOP (1) *
FROM Customer AS c2
WHERE c2.Id = @id
```

FILE: GetBySupportRepIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class GetBySupportRepIdQuery
{
public static List<Customer> GetBySupportRepId(IDbConnection connection, int id)
{
    return connection.Query<Customer>(
        """
        SELECT *
        FROM Customer AS a
        WHERE a.SupportRepId = @id
        """, new { id }).ToList();
}
}
```

FILE: SqlQuery8.sql | SqlQuery
```sql
SELECT *
FROM Customer AS a
WHERE a.SupportRepId = @id
```

FILE: GetAll04Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class GetAll04Query
{
public static List<Employee> GetAll04(IDbConnection connection)
{
    return connection.Query<Employee>(
        """
        SELECT *
        FROM Employee AS e
        """).ToList();
}
}
```

FILE: SqlQuery9.sql | SqlQuery
```sql
SELECT *
FROM Employee AS e
```

FILE: GetById04Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class GetById04Query
{
public static List<Employee> GetById04(IDbConnection connection, int id)
{
    return connection.Query<Employee>(
        """
        SELECT TOP (1) *
        FROM Employee AS e2
        WHERE e2.Id = @id
        """, new { id }).ToList();
}
}
```

FILE: SqlQuery10.sql | SqlQuery
```sql
SELECT TOP (1) *
FROM Employee AS e2
WHERE e2.Id = @id
```

FILE: GetReportsToQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class GetReportsToQuery
{
public static List<Employee> GetReportsTo(IDbConnection connection, int id)
{
    return connection.Query<Employee>(
        """
        SELECT TOP (1) *
        FROM Employee AS e
        WHERE e.Id = @id
        """, new { id }).ToList();
}
}
```

FILE: SqlQuery11.sql | SqlQuery
```sql
SELECT TOP (1) *
FROM Employee AS e
WHERE e.Id = @id
```

FILE: GetDirectReportsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class GetDirectReportsQuery
{
public static List<Employee> GetDirectReports(IDbConnection connection, int id)
{
    return connection.Query<Employee>(
        """
        SELECT *
        FROM Employee AS e
        WHERE e.ReportsTo = @id
        """, new { id }).ToList();
}
}
```

FILE: SqlQuery12.sql | SqlQuery
```sql
SELECT *
FROM Employee AS e
WHERE e.ReportsTo = @id
```

FILE: GetAll05Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class GetAll05Query
{
public static List<Genre> GetAll05(IDbConnection connection)
{
    return connection.Query<Genre>(
        """
        SELECT *
        FROM Genre AS g
        """).ToList();
}
}
```

FILE: SqlQuery13.sql | SqlQuery
```sql
SELECT *
FROM Genre AS g
```

FILE: GetById05Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class GetById05Query
{
public static List<Genre> GetById05(IDbConnection connection, int id)
{
    return connection.Query<Genre>(
        """
        SELECT TOP (1) *
        FROM Genre AS g2
        WHERE g2.Id = @id
        """, new { id }).ToList();
}
}
```

FILE: SqlQuery14.sql | SqlQuery
```sql
SELECT TOP (1) *
FROM Genre AS g2
WHERE g2.Id = @id
```

FILE: GetAll06Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class GetAll06Query
{
public static List<InvoiceLine> GetAll06(IDbConnection connection)
{
    return connection.Query<InvoiceLine>(
        """
        SELECT *
        FROM InvoiceLine AS i
        """).ToList();
}
}
```

FILE: SqlQuery15.sql | SqlQuery
```sql
SELECT *
FROM InvoiceLine AS i
```

FILE: GetById06Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class GetById06Query
{
public static List<InvoiceLine> GetById06(IDbConnection connection, int id)
{
    return connection.Query<InvoiceLine>(
        """
        SELECT TOP (1) *
        FROM InvoiceLine AS i2
        WHERE i2.Id = @id
        """, new { id }).ToList();
}
}
```

FILE: SqlQuery16.sql | SqlQuery
```sql
SELECT TOP (1) *
FROM InvoiceLine AS i2
WHERE i2.Id = @id
```

FILE: GetByInvoiceIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class GetByInvoiceIdQuery
{
public static List<InvoiceLine> GetByInvoiceId(IDbConnection connection, int id)
{
    return connection.Query<InvoiceLine>(
        """
        SELECT *
        FROM InvoiceLine AS a
        WHERE a.InvoiceId = @id
        """, new { id }).ToList();
}
}
```

FILE: SqlQuery17.sql | SqlQuery
```sql
SELECT *
FROM InvoiceLine AS a
WHERE a.InvoiceId = @id
```

FILE: GetByTrackIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class GetByTrackIdQuery
{
public static List<InvoiceLine> GetByTrackId(IDbConnection connection, int id)
{
    return connection.Query<InvoiceLine>(
        """
        SELECT *
        FROM InvoiceLine AS a
        WHERE a.TrackId = @id
        """, new { id }).ToList();
}
}
```

FILE: SqlQuery18.sql | SqlQuery
```sql
SELECT *
FROM InvoiceLine AS a
WHERE a.TrackId = @id
```

FILE: GetAll07Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class GetAll07Query
{
public static List<Invoice> GetAll07(IDbConnection connection)
{
    return connection.Query<Invoice>(
        """
        SELECT *
        FROM Invoice AS i
        """).ToList();
}
}
```

FILE: SqlQuery19.sql | SqlQuery
```sql
SELECT *
FROM Invoice AS i
```

FILE: GetById07Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class GetById07Query
{
public static List<Invoice> GetById07(IDbConnection connection, int id)
{
    return connection.Query<Invoice>(
        """
        SELECT TOP (1) *
        FROM Invoice AS i2
        WHERE i2.Id = @id
        """, new { id }).ToList();
}
}
```

FILE: SqlQuery20.sql | SqlQuery
```sql
SELECT TOP (1) *
FROM Invoice AS i2
WHERE i2.Id = @id
```

FILE: GetByEmployeeIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class GetByEmployeeIdQuery
{
public static List<Invoice> GetByEmployeeId(IDbConnection connection)
{
    return connection.Query<Invoice>(
        """
        SELECT *
        FROM Invoice AS i
        WHERE EXISTS (SELECT * FROM Customer AS c WHERE c.Id = i.CustomerId AND c.SupportRepId = 5)
        """).ToList();
}
}
```

FILE: SqlQuery21.sql | SqlQuery
```sql
SELECT *
FROM Invoice AS i
WHERE EXISTS (SELECT * FROM Customer AS c WHERE c.Id = i.CustomerId AND c.SupportRepId = 5)
```

FILE: GetByCustomerIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class GetByCustomerIdQuery
{
public static List<Invoice> GetByCustomerId(IDbConnection connection, int id)
{
    return connection.Query<Invoice>(
        """
        SELECT *
        FROM Invoice AS i
        WHERE i.CustomerId = @id
        """, new { id }).ToList();
}
}
```

FILE: SqlQuery22.sql | SqlQuery
```sql
SELECT *
FROM Invoice AS i
WHERE i.CustomerId = @id
```

FILE: GetAll08Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class GetAll08Query
{
public static List<MediaType> GetAll08(IDbConnection connection)
{
    return connection.Query<MediaType>(
        """
        SELECT *
        FROM MediaType AS m
        """).ToList();
}
}
```

FILE: SqlQuery23.sql | SqlQuery
```sql
SELECT *
FROM MediaType AS m
```

FILE: GetById08Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class GetById08Query
{
public static List<MediaType> GetById08(IDbConnection connection, int id)
{
    return connection.Query<MediaType>(
        """
        SELECT TOP (1) *
        FROM MediaType AS m2
        WHERE m2.Id = @id
        """, new { id }).ToList();
}
}
```

FILE: SqlQuery24.sql | SqlQuery
```sql
SELECT TOP (1) *
FROM MediaType AS m2
WHERE m2.Id = @id
```

FILE: GetAll09Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class GetAll09Query
{
public static List<Playlist> GetAll09(IDbConnection connection)
{
    return connection.Query<Playlist>(
        """
        SELECT *
        FROM Playlist AS p
        """).ToList();
}
}
```

FILE: SqlQuery25.sql | SqlQuery
```sql
SELECT *
FROM Playlist AS p
```

FILE: GetById09Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class GetById09Query
{
public static List<Playlist> GetById09(IDbConnection connection, int id)
{
    return connection.Query<Playlist>(
        """
        SELECT TOP (1) *
        FROM Playlist AS p2
        WHERE p2.Id = @id
        """, new { id }).ToList();
}
}
```

FILE: SqlQuery26.sql | SqlQuery
```sql
SELECT TOP (1) *
FROM Playlist AS p2
WHERE p2.Id = @id
```

FILE: GetByTrackId02Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class GetByTrackId02Query
{
public static List<Playlist> GetByTrackId02(IDbConnection connection, int id)
{
    return connection.Query<Playlist>(
        """
        SELECT *
        FROM Playlist AS c
        WHERE EXISTS (SELECT * FROM PlaylistTrack AS o WHERE o.PlaylistId = c.Id AND o.TrackId = @id)
        """, new { id }).ToList();
}
}
```

FILE: SqlQuery27.sql | SqlQuery
```sql
SELECT *
FROM Playlist AS c
WHERE EXISTS (SELECT * FROM PlaylistTrack AS o WHERE o.PlaylistId = c.Id AND o.TrackId = @id)
```

FILE: GetAll10Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class GetAll10Query
{
public static List<Track> GetAll10(IDbConnection connection)
{
    return connection.Query<Track>(
        """
        SELECT *
        FROM Track AS t
        """).ToList();
}
}
```

FILE: SqlQuery28.sql | SqlQuery
```sql
SELECT *
FROM Track AS t
```

FILE: GetById10Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class GetById10Query
{
public static List<Track> GetById10(IDbConnection connection, int id)
{
    return connection.Query<Track>(
        """
        SELECT TOP (1) *
        FROM Track AS t2
        WHERE t2.Id = @id
        """, new { id }).ToList();
}
}
```

FILE: SqlQuery29.sql | SqlQuery
```sql
SELECT TOP (1) *
FROM Track AS t2
WHERE t2.Id = @id
```

FILE: GetByAlbumIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class GetByAlbumIdQuery
{
public static List<Track> GetByAlbumId(IDbConnection connection, int id)
{
    return connection.Query<Track>(
        """
        SELECT *
        FROM Track AS a
        WHERE a.AlbumId = @id
        """, new { id }).ToList();
}
}
```

FILE: SqlQuery30.sql | SqlQuery
```sql
SELECT *
FROM Track AS a
WHERE a.AlbumId = @id
```

FILE: GetByGenreIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class GetByGenreIdQuery
{
public static List<Track> GetByGenreId(IDbConnection connection, int id)
{
    return connection.Query<Track>(
        """
        SELECT *
        FROM Track AS a
        WHERE a.GenreId = @id
        """, new { id }).ToList();
}
}
```

FILE: SqlQuery31.sql | SqlQuery
```sql
SELECT *
FROM Track AS a
WHERE a.GenreId = @id
```

FILE: GetByMediaTypeIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class GetByMediaTypeIdQuery
{
public static List<Track> GetByMediaTypeId(IDbConnection connection, int id)
{
    return connection.Query<Track>(
        """
        SELECT *
        FROM Track AS a
        WHERE a.MediaTypeId = @id
        """, new { id }).ToList();
}
}
```

FILE: SqlQuery32.sql | SqlQuery
```sql
SELECT *
FROM Track AS a
WHERE a.MediaTypeId = @id
```

FILE: GetByPlaylistIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class GetByPlaylistIdQuery
{
public static List<Track> GetByPlaylistId(IDbConnection connection, int id)
{
    return connection.Query<Track>(
        """
        SELECT *
        FROM Track AS t
        WHERE EXISTS (SELECT * FROM PlaylistTrack AS p WHERE p.TrackId = t.Id AND p.PlaylistId = @id)
        """, new { id }).ToList();
}
}
```

FILE: SqlQuery33.sql | SqlQuery
```sql
SELECT *
FROM Track AS t
WHERE EXISTS (SELECT * FROM PlaylistTrack AS p WHERE p.TrackId = t.Id AND p.PlaylistId = @id)
```

FILE: GetByArtistId02Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class GetByArtistId02Query
{
public static List<Track> GetByArtistId02(IDbConnection connection)
{
    return connection.Query<Track>(
        """
        SELECT *
        FROM Track AS t
        WHERE EXISTS (SELECT * FROM Album AS a WHERE a.Id = t.AlbumId AND a.ArtistId = 5)
        """).ToList();
}
}
```

FILE: SqlQuery34.sql | SqlQuery
```sql
SELECT *
FROM Track AS t
WHERE EXISTS (SELECT * FROM Album AS a WHERE a.Id = t.AlbumId AND a.ArtistId = 5)
```

FILE: GetByInvoiceId02Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Chinook.Domain.Entities;

public static class GetByInvoiceId02Query
{
public static List<Track> GetByInvoiceId02(IDbConnection connection, int id)
{
    return connection.Query<Track>(
        """
        SELECT *
        FROM Track AS c
        WHERE EXISTS (SELECT * FROM InvoiceLine AS o WHERE o.InvoiceId = c.Id AND o.InvoiceId = @id)
        """, new { id }).ToList();
}
}
```

FILE: SqlQuery35.sql | SqlQuery
```sql
SELECT *
FROM Track AS c
WHERE EXISTS (SELECT * FROM InvoiceLine AS o WHERE o.InvoiceId = c.Id AND o.InvoiceId = @id)
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Unused"
  ],
  "assumptions": [
    "Loss (unit ChinookContext.cs, artifact CSharp): The call HasAnnotation(…) is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (Album, unit ChinookContext.cs, artifact CSharp): The index over (ArtistId) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Album, unit ChinookContext.cs, artifact CSharp): The index over (Id) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Album.Artist, unit ChinookContext.cs, artifact CSharp): The call OnDelete(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (Album.Artist, unit ChinookContext.cs, artifact CSharp): The call HasConstraintName(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (Artist, unit ChinookContext.cs, artifact CSharp): The index over (Id) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Customer, unit ChinookContext.cs, artifact CSharp): The index over (SupportRepId) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Customer, unit ChinookContext.cs, artifact CSharp): The index over (Id) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Customer.SupportRep, unit ChinookContext.cs, artifact CSharp): The call HasConstraintName(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (Employee, unit ChinookContext.cs, artifact CSharp): The index over (ReportsTo) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Employee, unit ChinookContext.cs, artifact CSharp): The index over (Id) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Employee.ReportsToNavigation, unit ChinookContext.cs, artifact CSharp): The call HasConstraintName(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (Genre, unit ChinookContext.cs, artifact CSharp): The index over (Id) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Invoice, unit ChinookContext.cs, artifact CSharp): The index over (CustomerId) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Invoice, unit ChinookContext.cs, artifact CSharp): The index over (Id) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Invoice.Customer, unit ChinookContext.cs, artifact CSharp): The call OnDelete(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (Invoice.Customer, unit ChinookContext.cs, artifact CSharp): The call HasConstraintName(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (InvoiceLine, unit ChinookContext.cs, artifact CSharp): The index over (InvoiceId) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (InvoiceLine, unit ChinookContext.cs, artifact CSharp): The index over (TrackId) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (InvoiceLine, unit ChinookContext.cs, artifact CSharp): The index over (Id) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (InvoiceLine.Invoice, unit ChinookContext.cs, artifact CSharp): The call OnDelete(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (InvoiceLine.Invoice, unit ChinookContext.cs, artifact CSharp): The call HasConstraintName(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (InvoiceLine.Track, unit ChinookContext.cs, artifact CSharp): The call OnDelete(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (InvoiceLine.Track, unit ChinookContext.cs, artifact CSharp): The call HasConstraintName(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (MediaType, unit ChinookContext.cs, artifact CSharp): The index over (Id) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Playlist, unit ChinookContext.cs, artifact CSharp): The index over (Id) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (PlaylistTrack, unit ChinookContext.cs, artifact CSharp): The call HasName(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (PlaylistTrack, unit ChinookContext.cs, artifact CSharp): The index over (PlaylistId) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (PlaylistTrack, unit ChinookContext.cs, artifact CSharp): The index over (TrackId) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (PlaylistTrack, unit ChinookContext.cs, artifact CSharp): The index over (PlaylistId) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (PlaylistTrack.Playlist, unit ChinookContext.cs, artifact CSharp): The call OnDelete(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (PlaylistTrack.Playlist, unit ChinookContext.cs, artifact CSharp): The call HasConstraintName(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (PlaylistTrack.Track, unit ChinookContext.cs, artifact CSharp): The call OnDelete(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (PlaylistTrack.Track, unit ChinookContext.cs, artifact CSharp): The call HasConstraintName(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (Track, unit ChinookContext.cs, artifact CSharp): The index over (AlbumId) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Track, unit ChinookContext.cs, artifact CSharp): The index over (GenreId) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Track, unit ChinookContext.cs, artifact CSharp): The index over (MediaTypeId) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Track, unit ChinookContext.cs, artifact CSharp): The index over (Id) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Track.Album, unit ChinookContext.cs, artifact CSharp): The call HasConstraintName(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (Track.Genre, unit ChinookContext.cs, artifact CSharp): The call HasConstraintName(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (Track.MediaType, unit ChinookContext.cs, artifact CSharp): The call OnDelete(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (Track.MediaType, unit ChinookContext.cs, artifact CSharp): The call HasConstraintName(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (unit ChinookContext.cs, artifact CSharp): The statement 'OnModelCreatingPartial(modelBuilder);' in OnModelCreating of 'ChinookContext' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Convention (unit AlbumRepository.cs, artifact CSharp): The class 'AlbumRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit ArtistRepository.cs, artifact CSharp): The class 'ArtistRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Loss (unit ChinookContext.cs, artifact CSharp): The class 'ChinookContext' is the EF Core context, not an entity; its DbSet properties and OnModelCreating are read as configuration (decision 132), and the class itself is not carried into the output.",
    "Convention (unit CustomerRepository.cs, artifact CSharp): The class 'CustomerRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit EmployeeRepository.cs, artifact CSharp): The class 'EmployeeRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GenreRepository.cs, artifact CSharp): The class 'GenreRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit InvoiceLineRepository.cs, artifact CSharp): The class 'InvoiceLineRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit InvoiceRepository.cs, artifact CSharp): The class 'InvoiceRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit MediaTypeRepository.cs, artifact CSharp): The class 'MediaTypeRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit PlaylistRepository.cs, artifact CSharp): The class 'PlaylistRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit TrackRepository.cs, artifact CSharp): The class 'TrackRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Loss (Album): The class Album lists IConvertModel<Album, AlbumApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Album inherits from it - properties, possibly the key - the conversion does not see, and Album is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (Artist): The class Artist lists IConvertModel<Artist, ArtistApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Artist inherits from it - properties, possibly the key - the conversion does not see, and Artist is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (Customer): The class Customer lists IConvertModel<Customer, CustomerApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Customer inherits from it - properties, possibly the key - the conversion does not see, and Customer is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (Employee): The class Employee lists IConvertModel<Employee, EmployeeApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Employee inherits from it - properties, possibly the key - the conversion does not see, and Employee is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (Genre): The class Genre lists IConvertModel<Genre, GenreApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Genre inherits from it - properties, possibly the key - the conversion does not see, and Genre is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (Invoice): The class Invoice lists IConvertModel<Invoice, InvoiceApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Invoice inherits from it - properties, possibly the key - the conversion does not see, and Invoice is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (InvoiceLine): The class InvoiceLine lists IConvertModel<InvoiceLine, InvoiceLineApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what InvoiceLine inherits from it - properties, possibly the key - the conversion does not see, and InvoiceLine is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (MediaType): The class MediaType lists IConvertModel<MediaType, MediaTypeApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what MediaType inherits from it - properties, possibly the key - the conversion does not see, and MediaType is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (Playlist): The class Playlist lists IConvertModel<Playlist, PlaylistApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Playlist inherits from it - properties, possibly the key - the conversion does not see, and Playlist is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (PlaylistTrack): The class PlaylistTrack lists IConvertModel<PlaylistTrack, PlaylistTrackApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what PlaylistTrack inherits from it - properties, possibly the key - the conversion does not see, and PlaylistTrack is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (Track): The class Track lists IConvertModel<Track, TrackApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Track inherits from it - properties, possibly the key - the conversion does not see, and Track is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (Album): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Album.Title): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Album.Title): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Album.Id): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Album.ArtistId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Album.Artist): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Album.Tracks): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Album): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Album.Id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Album.Artist): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Album.Tracks): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Artist): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Artist.Name): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Artist.Name): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Artist.Id): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Artist.Albums): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Artist): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Artist.Id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Artist.Albums): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.Address): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.City): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.Company): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.Country): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.Email): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.Fax): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.FirstName): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.LastName): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.Phone): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.PostalCode): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.State): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.Address): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.City): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.Company): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.Country): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.Email): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.Fax): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.FirstName): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.LastName): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.Phone): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.PostalCode): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.State): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.Id): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.SupportRepId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.SupportRep): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.Invoices): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.Id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.SupportRep): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.Invoices): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.BirthDate): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.HireDate): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.Address): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.City): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.Country): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.Email): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.Fax): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.FirstName): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.LastName): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.Phone): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.PostalCode): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.State): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.Title): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.BirthDate): The source states PrecisionAndScale and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.HireDate): The source states PrecisionAndScale and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.Address): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.BirthDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.City): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.Country): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.Email): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.Fax): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.FirstName): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.HireDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.LastName): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.Phone): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.PostalCode): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.State): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.Title): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.Id): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.ReportsTo): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.ReportsToNavigation): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.Customers): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.InverseReportsToNavigation): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.Id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.ReportsToNavigation): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.Customers): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.InverseReportsToNavigation): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Genre): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Genre.Name): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Genre.Name): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Genre.Id): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Genre.Tracks): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Genre): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Genre.Id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Genre.Tracks): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Invoice): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Invoice.InvoiceDate): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Invoice.Total): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Invoice.BillingAddress): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Invoice.BillingCity): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Invoice.BillingCountry): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Invoice.BillingPostalCode): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Invoice.BillingState): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Invoice.InvoiceDate): The source states PrecisionAndScale and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Invoice.Total): The source states PrecisionAndScale and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Invoice.BillingAddress): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Invoice.BillingCity): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Invoice.BillingCountry): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Invoice.BillingPostalCode): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Invoice.BillingState): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Invoice.InvoiceDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Invoice.Total): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Invoice.Id): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Invoice.CustomerId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Invoice.Customer): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Invoice.InvoiceLines): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Invoice): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Invoice.Id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Invoice.Customer): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Invoice.InvoiceLines): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (InvoiceLine): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (InvoiceLine.UnitPrice): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (InvoiceLine.UnitPrice): The source states PrecisionAndScale and the target has no way to record it; the fact is dropped from the output.",
    "Loss (InvoiceLine.UnitPrice): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (InvoiceLine.Id): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (InvoiceLine.InvoiceId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (InvoiceLine.TrackId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (InvoiceLine.Quantity): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (InvoiceLine.Invoice): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (InvoiceLine.Track): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (InvoiceLine): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (InvoiceLine.Id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (InvoiceLine.Invoice): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (InvoiceLine.Track): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (MediaType): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (MediaType.Name): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (MediaType.Name): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (MediaType.Id): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (MediaType.Tracks): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (MediaType): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (MediaType.Id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (MediaType.Tracks): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Playlist): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Playlist.Name): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Playlist.Name): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Playlist.Id): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Playlist.PlaylistTracks): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Playlist): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Playlist.Id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Playlist.PlaylistTracks): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PlaylistTrack): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PlaylistTrack.PlaylistId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PlaylistTrack.TrackId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PlaylistTrack.Playlist): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PlaylistTrack.Track): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PlaylistTrack): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PlaylistTrack.PlaylistId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PlaylistTrack.TrackId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PlaylistTrack.Playlist): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PlaylistTrack.Track): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track.UnitPrice): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track.Composer): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track.Name): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track.UnitPrice): The source states PrecisionAndScale and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track.Composer): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track.Name): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track.UnitPrice): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track.Id): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track.AlbumId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track.MediaTypeId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track.GenreId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track.Milliseconds): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track.Bytes): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track.Album): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track.Genre): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track.MediaType): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track.InvoiceLines): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track.PlaylistTracks): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track.Id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track.Album): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track.Genre): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track.MediaType): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track.InvoiceLines): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track.PlaylistTracks): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Convention (query GetById, unit AlbumRepository.cs, artifact CSharpQuery): FindAsync() is carried as the filter on the key of 'Album' ('Id') with Take(1), which selects the same row; the look-up among the entities the context tracks before the database is asked, and that the caller receives one object rather than a list of one, are facts of the calling code, and the artifact does not carry them.",
    "Convention (query GetById02, unit ArtistRepository.cs, artifact CSharpQuery): FindAsync() is carried as the filter on the key of 'Artist' ('Id') with Take(1), which selects the same row; the look-up among the entities the context tracks before the database is asked, and that the caller receives one object rather than a list of one, are facts of the calling code, and the artifact does not carry them.",
    "Convention (query GetById03, unit CustomerRepository.cs, artifact CSharpQuery): FindAsync() is carried as the filter on the key of 'Customer' ('Id') with Take(1), which selects the same row; the look-up among the entities the context tracks before the database is asked, and that the caller receives one object rather than a list of one, are facts of the calling code, and the artifact does not carry them.",
    "Convention (query GetById04, unit EmployeeRepository.cs, artifact CSharpQuery): FindAsync() is carried as the filter on the key of 'Employee' ('Id') with Take(1), which selects the same row; the look-up among the entities the context tracks before the database is asked, and that the caller receives one object rather than a list of one, are facts of the calling code, and the artifact does not carry them.",
    "Convention (query GetReportsTo, unit EmployeeRepository.cs, artifact CSharpQuery): FindAsync() is carried as the filter on the key of 'Employee' ('Id') with Take(1), which selects the same row; the look-up among the entities the context tracks before the database is asked, and that the caller receives one object rather than a list of one, are facts of the calling code, and the artifact does not carry them.",
    "Convention (query GetById05, unit GenreRepository.cs, artifact CSharpQuery): FindAsync() is carried as the filter on the key of 'Genre' ('Id') with Take(1), which selects the same row; the look-up among the entities the context tracks before the database is asked, and that the caller receives one object rather than a list of one, are facts of the calling code, and the artifact does not carry them.",
    "Convention (query GetById06, unit InvoiceLineRepository.cs, artifact CSharpQuery): FindAsync() is carried as the filter on the key of 'InvoiceLine' ('Id') with Take(1), which selects the same row; the look-up among the entities the context tracks before the database is asked, and that the caller receives one object rather than a list of one, are facts of the calling code, and the artifact does not carry them.",
    "Convention (query GetById07, unit InvoiceRepository.cs, artifact CSharpQuery): FindAsync() is carried as the filter on the key of 'Invoice' ('Id') with Take(1), which selects the same row; the look-up among the entities the context tracks before the database is asked, and that the caller receives one object rather than a list of one, are facts of the calling code, and the artifact does not carry them.",
    "Convention (query GetById08, unit MediaTypeRepository.cs, artifact CSharpQuery): FindAsync() is carried as the filter on the key of 'MediaType' ('Id') with Take(1), which selects the same row; the look-up among the entities the context tracks before the database is asked, and that the caller receives one object rather than a list of one, are facts of the calling code, and the artifact does not carry them.",
    "Convention (query GetById09, unit PlaylistRepository.cs, artifact CSharpQuery): FindAsync() is carried as the filter on the key of 'Playlist' ('Id') with Take(1), which selects the same row; the look-up among the entities the context tracks before the database is asked, and that the caller receives one object rather than a list of one, are facts of the calling code, and the artifact does not carry them.",
    "Convention (query GetById10, unit TrackRepository.cs, artifact CSharpQuery): FindAsync() is carried as the filter on the key of 'Track' ('Id') with Take(1), which selects the same row; the look-up among the entities the context tracks before the database is asked, and that the caller receives one object rather than a list of one, are facts of the calling code, and the artifact does not carry them."
  ]
}
```
