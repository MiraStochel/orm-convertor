FILE: Album.cs | CSharpEntity
```csharp
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Chinook.Domain.Entities;

[Table("Album", Schema = "{{schema}}")]
public class Album
{
    public Album()
    {
        Tracks = new HashSet<Track>();
    }

    [Key]
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public int ArtistId { get; set; }
    public virtual Artist Artist { get; set; } = null!;
    public virtual ICollection<Track> Tracks { get; set; }
}
```

FILE: Artist.cs | CSharpEntity
```csharp
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Chinook.Domain.Entities;

[Table("Artist", Schema = "{{schema}}")]
public class Artist
{
    public Artist()
    {
        Albums = new HashSet<Album>();
    }

    [Key]
    public int Id { get; set; }
    public string? Name { get; set; }
    public virtual ICollection<Album> Albums { get; set; }
}
```

FILE: Customer.cs | CSharpEntity
```csharp
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Chinook.Domain.Entities;

[Table("Customer", Schema = "{{schema}}")]
public class Customer
{
    public Customer()
    {
        Invoices = new HashSet<Invoice>();
    }

    [Key]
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

    [ForeignKey(nameof(SupportRepId))]
    [InverseProperty(nameof(Employee.Customers))]
    public virtual Employee? SupportRep { get; set; }

    public virtual ICollection<Invoice> Invoices { get; set; }
}
```

FILE: Employee.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Chinook.Domain.Entities;

[Table("Employee", Schema = "{{schema}}")]
public class Employee
{
    public Employee()
    {
        Customers = new HashSet<Customer>();
        InverseReportsToNavigation = new HashSet<Employee>();
    }

    [Key]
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

    [ForeignKey(nameof(ReportsTo))]
    [InverseProperty(nameof(InverseReportsToNavigation))]
    public virtual Employee? ReportsToNavigation { get; set; }

    public virtual ICollection<Customer> Customers { get; set; }

    public virtual ICollection<Employee> InverseReportsToNavigation { get; set; }
}
```

FILE: Genre.cs | CSharpEntity
```csharp
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Chinook.Domain.Entities;

[Table("Genre", Schema = "{{schema}}")]
public class Genre
{
    public Genre()
    {
        Tracks = new HashSet<Track>();
    }

    [Key]
    public int Id { get; set; }
    public string? Name { get; set; }
    public virtual ICollection<Track> Tracks { get; set; }
}
```

FILE: Invoice.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Chinook.Domain.Entities;

[Table("Invoice", Schema = "{{schema}}")]
public class Invoice
{
    public Invoice()
    {
        InvoiceLines = new HashSet<InvoiceLine>();
    }

    [Key]
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public DateTime InvoiceDate { get; set; }
    public string? BillingAddress { get; set; }
    public string? BillingCity { get; set; }
    public string? BillingState { get; set; }
    public string? BillingCountry { get; set; }
    public string? BillingPostalCode { get; set; }
    [Column(TypeName = "decimal(10,2)")]
    public decimal Total { get; set; }
    public virtual Customer Customer { get; set; } = null!;
    public virtual ICollection<InvoiceLine> InvoiceLines { get; set; }
}
```

FILE: InvoiceLine.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Chinook.Domain.Entities;

[Table("InvoiceLine", Schema = "{{schema}}")]
public class InvoiceLine
{
    [Key]
    public int Id { get; set; }
    public int InvoiceId { get; set; }
    public int TrackId { get; set; }
    [Column(TypeName = "decimal(10,2)")]
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public virtual Invoice Invoice { get; set; } = null!;
    public virtual Track Track { get; set; } = null!;
}
```

FILE: MediaType.cs | CSharpEntity
```csharp
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Chinook.Domain.Entities;

[Table("MediaType", Schema = "{{schema}}")]
public class MediaType
{
    public MediaType()
    {
        Tracks = new HashSet<Track>();
    }

    [Key]
    public int Id { get; set; }
    public string? Name { get; set; }
    public virtual ICollection<Track> Tracks { get; set; }
}
```

FILE: Playlist.cs | CSharpEntity
```csharp
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Chinook.Domain.Entities;

[Table("Playlist", Schema = "{{schema}}")]
public class Playlist
{
    public Playlist()
    {
        PlaylistTracks = new HashSet<PlaylistTrack>();
    }

    [Key]
    public int Id { get; set; }
    public string? Name { get; set; }
    public virtual ICollection<PlaylistTrack> PlaylistTracks { get; set; }
}
```

FILE: PlaylistTrack.cs | CSharpEntity
```csharp
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace Chinook.Domain.Entities;

[Table("PlaylistTrack", Schema = "{{schema}}")]
[PrimaryKey(nameof(PlaylistId), nameof(TrackId))]
public class PlaylistTrack
{
    public int PlaylistId { get; set; }
    public int TrackId { get; set; }
    public virtual Playlist Playlist { get; set; } = null!;
    public virtual Track Track { get; set; } = null!;
}
```

FILE: Track.cs | CSharpEntity
```csharp
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Chinook.Domain.Entities;

[Table("Track", Schema = "{{schema}}")]
public class Track
{
    public Track()
    {
        InvoiceLines = new HashSet<InvoiceLine>();
        PlaylistTracks = new HashSet<PlaylistTrack>();
    }

    [Key]
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int? AlbumId { get; set; }
    public int MediaTypeId { get; set; }
    public int? GenreId { get; set; }
    public string? Composer { get; set; }
    public int Milliseconds { get; set; }
    public int? Bytes { get; set; }
    [Column(TypeName = "decimal(10,2)")]
    public decimal UnitPrice { get; set; }
    public virtual Album? Album { get; set; }
    public virtual Genre? Genre { get; set; }
    public virtual MediaType? MediaType { get; set; }
    public virtual ICollection<InvoiceLine> InvoiceLines { get; set; }
    public virtual ICollection<PlaylistTrack> PlaylistTracks { get; set; }
}
```

FILE: AlbumGetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class AlbumGetAll
{
    public static IQueryable<Album> GetAll(DbContext ctx) =>
        ctx.Set<Album>();
}
```

FILE: AlbumGetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class AlbumGetById
{
    public static IQueryable<Album> GetById(DbContext ctx, int? id) =>
        ctx.Set<Album>().Where(a => a.Id == id);
}
```

FILE: AlbumGetByArtistId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class AlbumGetByArtistId
{
    public static IQueryable<Album> GetByArtistId(DbContext ctx, int id) =>
        ctx.Set<Album>().Where(a => a.ArtistId == id);
}
```

FILE: ArtistGetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class ArtistGetAll
{
    public static IQueryable<Artist> GetAll(DbContext ctx) =>
        ctx.Set<Artist>();
}
```

FILE: ArtistGetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class ArtistGetById
{
    public static IQueryable<Artist> GetById(DbContext ctx, int id) =>
        ctx.Set<Artist>().Where(a => a.Id == id);
}
```

FILE: CustomerGetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class CustomerGetAll
{
    public static IQueryable<Customer> GetAll(DbContext ctx) =>
        ctx.Set<Customer>();
}
```

FILE: CustomerGetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class CustomerGetById
{
    public static IQueryable<Customer> GetById(DbContext ctx, int id) =>
        ctx.Set<Customer>().Where(c => c.Id == id);
}
```

FILE: CustomerGetBySupportRepId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class CustomerGetBySupportRepId
{
    public static IQueryable<Customer> GetBySupportRepId(DbContext ctx, int id) =>
        ctx.Set<Customer>().Where(c => c.SupportRepId == id);
}
```

FILE: EmployeeGetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class EmployeeGetAll
{
    public static IQueryable<Employee> GetAll(DbContext ctx) =>
        ctx.Set<Employee>();
}
```

FILE: EmployeeGetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class EmployeeGetById
{
    public static IQueryable<Employee> GetById(DbContext ctx, int id) =>
        ctx.Set<Employee>().Where(e => e.Id == id);
}
```

FILE: EmployeeGetReportsTo.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class EmployeeGetReportsTo
{
    public static IQueryable<Employee> GetReportsTo(DbContext ctx, int id) =>
        ctx.Set<Employee>().Where(e => e.ReportsTo == id);
}
```

FILE: EmployeeGetDirectReports.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class EmployeeGetDirectReports
{
    public static IQueryable<Employee> GetDirectReports(DbContext ctx, int id) =>
        ctx.Set<Employee>().Where(e => e.ReportsTo == id);
}
```

FILE: GenreGetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GenreGetAll
{
    public static IQueryable<Genre> GetAll(DbContext ctx) =>
        ctx.Set<Genre>();
}
```

FILE: GenreGetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GenreGetById
{
    public static IQueryable<Genre> GetById(DbContext ctx, int id) =>
        ctx.Set<Genre>().Where(g => g.Id == id);
}
```

FILE: InvoiceGetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceGetAll
{
    public static IQueryable<Invoice> GetAll(DbContext ctx) =>
        ctx.Set<Invoice>();
}
```

FILE: InvoiceGetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceGetById
{
    public static IQueryable<Invoice> GetById(DbContext ctx, int id) =>
        ctx.Set<Invoice>().Where(i => i.Id == id);
}
```

FILE: InvoiceGetByCustomerId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceGetByCustomerId
{
    public static IQueryable<Invoice> GetByCustomerId(DbContext ctx, int id) =>
        ctx.Set<Invoice>().Where(i => i.CustomerId == id);
}
```

FILE: InvoiceGetByEmployeeId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceGetByEmployeeId
{
    public static IQueryable<Invoice> GetByEmployeeId(DbContext ctx, int id) =>
        throw new NotImplementedException();
}
```

FILE: InvoiceLineGetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetAll
{
    public static IQueryable<InvoiceLine> GetAll(DbContext ctx) =>
        ctx.Set<InvoiceLine>();
}
```

FILE: InvoiceLineGetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetById
{
    public static IQueryable<InvoiceLine> GetById(DbContext ctx, int id) =>
        ctx.Set<InvoiceLine>().Where(il => il.Id == id);
}
```

FILE: InvoiceLineGetByInvoiceId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetByInvoiceId
{
    public static IQueryable<InvoiceLine> GetByInvoiceId(DbContext ctx, int id) =>
        ctx.Set<InvoiceLine>().Where(il => il.InvoiceId == id);
}
```

FILE: InvoiceLineGetByTrackId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetByTrackId
{
    public static IQueryable<InvoiceLine> GetByTrackId(DbContext ctx, int id) =>
        ctx.Set<InvoiceLine>().Where(il => il.TrackId == id);
}
```

FILE: MediaTypeGetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class MediaTypeGetAll
{
    public static IQueryable<MediaType> GetAll(DbContext ctx) =>
        ctx.Set<MediaType>();
}
```

FILE: MediaTypeGetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class MediaTypeGetById
{
    public static IQueryable<MediaType> GetById(DbContext ctx, int id) =>
        ctx.Set<MediaType>().Where(m => m.Id == id);
}
```

FILE: PlaylistGetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistGetAll
{
    public static IQueryable<Playlist> GetAll(DbContext ctx) =>
        ctx.Set<Playlist>();
}
```

FILE: PlaylistGetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistGetById
{
    public static IQueryable<Playlist> GetById(DbContext ctx, int id) =>
        ctx.Set<Playlist>().Where(p => p.Id == id);
}
```

FILE: PlaylistGetTrackByPlaylistId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistGetTrackByPlaylistId
{
    public static IQueryable<Track> GetTrackByPlaylistId(DbContext ctx, int id) =>
        ctx.Set<Playlist>()
            .Where(p => p.Id == id)
            .SelectMany(p => p.PlaylistTracks)
            .Select(pt => pt.Track);
}
```

FILE: PlaylistGetByTrackId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistGetByTrackId
{
    public static IQueryable<Playlist> GetByTrackId(DbContext ctx, int id) =>
        ctx.Set<PlaylistTrack>()
            .Where(plt => plt.TrackId == id)
            .Select(plt => plt.Playlist);
}
```

FILE: PlaylistTrackGetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackGetAll
{
    public static IQueryable<PlaylistTrack> GetAll(DbContext ctx) =>
        ctx.Set<PlaylistTrack>();
}
```

FILE: PlaylistTrackGetByPlaylistId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackGetByPlaylistId
{
    public static IQueryable<PlaylistTrack> GetByPlaylistId(DbContext ctx, int id) =>
        ctx.Set<PlaylistTrack>().Where(pt => pt.PlaylistId == id);
}
```

FILE: PlaylistTrackGetByTrackId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackGetByTrackId
{
    public static IQueryable<PlaylistTrack> GetByTrackId(DbContext ctx, int id) =>
        ctx.Set<PlaylistTrack>().Where(pt => pt.TrackId == id);
}
```

FILE: TrackGetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackGetAll
{
    public static IQueryable<Track> GetAll(DbContext ctx) =>
        ctx.Set<Track>();
}
```

FILE: TrackGetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackGetById
{
    public static IQueryable<Track> GetById(DbContext ctx, int id) =>
        ctx.Set<Track>().Where(t => t.Id == id);
}
```

FILE: TrackGetByInvoiceId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackGetByInvoiceId
{
    public static IQueryable<Track> GetByInvoiceId(DbContext ctx, int id) =>
        ctx.Set<InvoiceLine>()
            .Where(il => il.InvoiceId == id)
            .Select(il => il.Track);
}
```

FILE: TrackGetByPlaylistId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackGetByPlaylistId
{
    public static IQueryable<Track> GetByPlaylistId(DbContext ctx, int id) =>
        ctx.Set<PlaylistTrack>()
            .Where(pt => pt.PlaylistId == id)
            .Select(pt => pt.Track);
}
```

FILE: TrackGetByArtistId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackGetByArtistId
{
    public static IQueryable<Track> GetByArtistId(DbContext ctx, int id) =>
        ctx.Set<Album>()
            .Where(a => a.Id == id)
            .SelectMany(a => a.Tracks);
}
```

FILE: TrackGetByAlbumId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackGetByAlbumId
{
    public static IQueryable<Track> GetByAlbumId(DbContext ctx, int id) =>
        ctx.Set<Track>().Where(t => t.AlbumId == id);
}
```

FILE: TrackGetByGenreId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackGetByGenreId
{
    public static IQueryable<Track> GetByGenreId(DbContext ctx, int id) =>
        ctx.Set<Track>().Where(t => t.GenreId == id);
}
```

FILE: TrackGetByMediaTypeId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackGetByMediaTypeId
{
    public static IQueryable<Track> GetByMediaTypeId(DbContext ctx, int id) =>
        ctx.Set<Track>().Where(t => t.MediaTypeId == id);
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
    "Every entity class maps to the table of the same name in the schema {{schema}}, given by a Table attribute; the Table attributes are the only place the schema is written.",
    "Every property has the name of its column, as in the Dapper SQL; the tables may hold further columns, which EF Core does not select and which Dapper ignored through Select *. The row set of each query is the same.",
    "The namespace Chinook.Domain.Entities of the input is kept for entities and queries; the query classes live in that namespace, so entities need no using for them.",
    "IConvertModel, the ApiModels, the converters and the Convert and ConvertAsync methods are dropped: they refer to types not in the input and are not part of data access. The repositories and their interfaces are not translated, since they are Dapper access code that the query methods replace.",
    "Every entity has Id as its key, marked with Key; int keys keep the default value generation. PlaylistTrack has no single key: its key is the pair PlaylistId and TrackId, given by a PrimaryKey attribute (EF Core 10). The database primary keys are assumed to be the same.",
    "Employee.ReportsToNavigation carries ForeignKey for ReportsTo and InverseProperty for InverseReportsToNavigation, because its name does not yield the FK by convention; it is declared nullable because ReportsTo is nullable. Customer.SupportRep carries ForeignKey for SupportRepId and InverseProperty for Employee.Customers, and is nullable for the same reason.",
    "Non-nullable reference properties have the initializer null! to avoid nullable warnings; this changes no mapping. A non-nullable string stays required by convention, as in the input.",
    "The decimal columns Invoice.Total, InvoiceLine.UnitPrice and Track.UnitPrice are declared decimal(10,2), the Chinook type; the real type is unknown. It affects only parameter typing, and no query here passes a decimal parameter; reading is unchanged.",
    "Each Dapper single-row call (QueryFirstOrDefault) is translated as a filtered IQueryable; the caller takes FirstOrDefault. No ordering and no Take are added. Where the filter can match several rows (GetReportsTo, GetByTrackId and similar), which row comes first is undefined in both the Dapper and the EF version.",
    "No query has an ORDER BY; the order of the rows is undefined in both versions, so no order is added.",
    "Query GetById(int? id) of Album keeps the nullable parameter; a null value matches no row in both versions, since ANSI_NULLS is on and Id is never null.",
    "TrackRepository.GetByArtistId joins Track to Album and filters on Album.Id = @Id. The SQL is kept as written, so the method returns the tracks of the album whose id is given, not of an artist. The translation is TrackGetByArtistId: Album filtered by Id, then its Tracks, which gives the same INNER JOIN on AlbumId.",
    "InvoiceRepository.GetByEmployeeId throws NotImplementedException and has no SQL; its translation is a method that throws the same exception. Invoice has no EmployeeId, so no query can be written for it.",
    "The join queries translate to navigation-based joins: a join through a navigation keeps duplicates when the join produces them (TrackGetByInvoiceId returns a track once per matching invoice line), as the SQL inner join does. Required foreign keys are assumed to exist in the database, so the inner joins on Playlist, Album, Track and InvoiceLine match the SQL joins.",
    "PlaylistRepository.GetByTrackId selects only Id and Name of Playlist in the SQL; the Playlist entity has only these two columns, so the rows are the same.",
    "PlaylistRepository.GetTrackByPlaylistId joins Playlist, PlaylistTrack and Track and returns the Track columns; the translation starts from Playlist filtered by Id, as the SQL does.",
    "Entities are tracked and queries are not split, as the caller configures; no AsNoTracking is added. No FromSqlRaw or SqlQuery is used, so no SqlQuery file exists.",
    "Each query class is named after its file, and its method carries the name of the repository method. The class names are unique inside the namespace.",
    "Entity files carry the using directives for System, System.Collections.Generic, System.ComponentModel.DataAnnotations and System.ComponentModel.DataAnnotations.Schema, and for Microsoft.EntityFrameworkCore in PlaylistTrack. Query files carry Microsoft.EntityFrameworkCore; the System.Linq types come from the implicit usings the caller supplies.",
    "No tool, no source and no context beyond this message was used."
  ]
}
```