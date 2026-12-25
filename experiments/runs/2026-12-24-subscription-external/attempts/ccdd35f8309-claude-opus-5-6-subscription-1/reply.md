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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int Id { get; set; }

    [MaxLength(160)]
    public string Title { get; set; } = null!;

    public int ArtistId { get; set; }

    [ForeignKey(nameof(ArtistId))]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int Id { get; set; }

    [MaxLength(120)]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int Id { get; set; }

    [MaxLength(40)]
    public string FirstName { get; set; } = null!;

    [MaxLength(20)]
    public string LastName { get; set; } = null!;

    [MaxLength(80)]
    public string? Company { get; set; }

    [MaxLength(70)]
    public string? Address { get; set; }

    [MaxLength(40)]
    public string? City { get; set; }

    [MaxLength(40)]
    public string? State { get; set; }

    [MaxLength(40)]
    public string? Country { get; set; }

    [MaxLength(10)]
    public string? PostalCode { get; set; }

    [MaxLength(24)]
    public string? Phone { get; set; }

    [MaxLength(24)]
    public string? Fax { get; set; }

    [MaxLength(60)]
    public string Email { get; set; } = null!;

    public int? SupportRepId { get; set; }

    [ForeignKey(nameof(SupportRepId))]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int Id { get; set; }

    [MaxLength(20)]
    public string LastName { get; set; } = null!;

    [MaxLength(20)]
    public string FirstName { get; set; } = null!;

    [MaxLength(30)]
    public string? Title { get; set; }

    public int? ReportsTo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? BirthDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? HireDate { get; set; }

    [MaxLength(70)]
    public string? Address { get; set; }

    [MaxLength(40)]
    public string? City { get; set; }

    [MaxLength(40)]
    public string? State { get; set; }

    [MaxLength(40)]
    public string? Country { get; set; }

    [MaxLength(10)]
    public string? PostalCode { get; set; }

    [MaxLength(24)]
    public string? Phone { get; set; }

    [MaxLength(24)]
    public string? Fax { get; set; }

    [MaxLength(60)]
    public string? Email { get; set; }

    [ForeignKey(nameof(ReportsTo))]
    [InverseProperty(nameof(InverseReportsToNavigation))]
    public virtual Employee? ReportsToNavigation { get; set; }

    public virtual ICollection<Customer> Customers { get; set; }

    [InverseProperty(nameof(ReportsToNavigation))]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int Id { get; set; }

    [MaxLength(120)]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int Id { get; set; }

    public int CustomerId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime InvoiceDate { get; set; }

    [MaxLength(70)]
    public string? BillingAddress { get; set; }

    [MaxLength(40)]
    public string? BillingCity { get; set; }

    [MaxLength(40)]
    public string? BillingState { get; set; }

    [MaxLength(40)]
    public string? BillingCountry { get; set; }

    [MaxLength(10)]
    public string? BillingPostalCode { get; set; }

    [Column(TypeName = "numeric(10,2)")]
    public decimal Total { get; set; }

    [ForeignKey(nameof(CustomerId))]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int Id { get; set; }

    public int InvoiceId { get; set; }

    public int TrackId { get; set; }

    [Column(TypeName = "numeric(10,2)")]
    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }

    [ForeignKey(nameof(InvoiceId))]
    public virtual Invoice Invoice { get; set; } = null!;

    [ForeignKey(nameof(TrackId))]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int Id { get; set; }

    [MaxLength(120)]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int Id { get; set; }

    [MaxLength(120)]
    public string? Name { get; set; }

    public virtual ICollection<PlaylistTrack> PlaylistTracks { get; set; }
}
```

FILE: PlaylistTrack.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

[Table("PlaylistTrack", Schema = "{{schema}}")]
[PrimaryKey(nameof(PlaylistId), nameof(TrackId))]
public class PlaylistTrack
{
    public int PlaylistId { get; set; }

    public int TrackId { get; set; }

    [ForeignKey(nameof(PlaylistId))]
    public virtual Playlist Playlist { get; set; } = null!;

    [ForeignKey(nameof(TrackId))]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int Id { get; set; }

    [MaxLength(200)]
    public string Name { get; set; } = null!;

    public int? AlbumId { get; set; }

    public int MediaTypeId { get; set; }

    public int? GenreId { get; set; }

    [MaxLength(220)]
    public string? Composer { get; set; }

    public int Milliseconds { get; set; }

    public int? Bytes { get; set; }

    [Column(TypeName = "numeric(10,2)")]
    public decimal UnitPrice { get; set; }

    [ForeignKey(nameof(AlbumId))]
    public virtual Album? Album { get; set; }

    [ForeignKey(nameof(GenreId))]
    public virtual Genre? Genre { get; set; }

    [ForeignKey(nameof(MediaTypeId))]
    public virtual MediaType? MediaType { get; set; }

    public virtual ICollection<InvoiceLine> InvoiceLines { get; set; }

    public virtual ICollection<PlaylistTrack> PlaylistTracks { get; set; }
}
```

FILE: AlbumRepositoryGetAll.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class AlbumRepositoryGetAll
{
    public static IQueryable<Album> GetAll(DbContext ctx)
    {
        return ctx.Set<Album>();
    }
}
```

FILE: AlbumRepositoryGetById.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class AlbumRepositoryGetById
{
    public static IQueryable<Album> GetById(DbContext ctx, int? id)
    {
        return ctx.Set<Album>().Where(a => a.Id == id);
    }
}
```

FILE: AlbumRepositoryGetByArtistId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class AlbumRepositoryGetByArtistId
{
    public static IQueryable<Album> GetByArtistId(DbContext ctx, int id)
    {
        return ctx.Set<Album>().Where(a => a.ArtistId == id);
    }
}
```

FILE: ArtistRepositoryGetAll.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class ArtistRepositoryGetAll
{
    public static IQueryable<Artist> GetAll(DbContext ctx)
    {
        return ctx.Set<Artist>();
    }
}
```

FILE: ArtistRepositoryGetById.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class ArtistRepositoryGetById
{
    public static IQueryable<Artist> GetById(DbContext ctx, int id)
    {
        return ctx.Set<Artist>().Where(a => a.Id == id);
    }
}
```

FILE: CustomerRepositoryGetAll.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class CustomerRepositoryGetAll
{
    public static IQueryable<Customer> GetAll(DbContext ctx)
    {
        return ctx.Set<Customer>();
    }
}
```

FILE: CustomerRepositoryGetById.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class CustomerRepositoryGetById
{
    public static IQueryable<Customer> GetById(DbContext ctx, int id)
    {
        return ctx.Set<Customer>().Where(c => c.Id == id);
    }
}
```

FILE: CustomerRepositoryGetBySupportRepId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class CustomerRepositoryGetBySupportRepId
{
    public static IQueryable<Customer> GetBySupportRepId(DbContext ctx, int id)
    {
        return ctx.Set<Customer>().Where(c => c.SupportRepId == id);
    }
}
```

FILE: EmployeeRepositoryGetAll.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetAll
{
    public static IQueryable<Employee> GetAll(DbContext ctx)
    {
        return ctx.Set<Employee>();
    }
}
```

FILE: EmployeeRepositoryGetById.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetById
{
    public static IQueryable<Employee> GetById(DbContext ctx, int id)
    {
        return ctx.Set<Employee>().Where(e => e.Id == id);
    }
}
```

FILE: EmployeeRepositoryGetReportsTo.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetReportsTo
{
    public static IQueryable<Employee> GetReportsTo(DbContext ctx, int id)
    {
        // The source reads only the first row (QueryFirstOrDefault) of a filter that is not unique.
        return ctx.Set<Employee>()
            .Where(e => e.ReportsTo == id)
            .OrderBy(e => e.Id)
            .Take(1);
    }
}
```

FILE: EmployeeRepositoryGetDirectReports.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetDirectReports
{
    public static IQueryable<Employee> GetDirectReports(DbContext ctx, int id)
    {
        return ctx.Set<Employee>().Where(e => e.ReportsTo == id);
    }
}
```

FILE: GenreRepositoryGetAll.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GenreRepositoryGetAll
{
    public static IQueryable<Genre> GetAll(DbContext ctx)
    {
        return ctx.Set<Genre>();
    }
}
```

FILE: GenreRepositoryGetById.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GenreRepositoryGetById
{
    public static IQueryable<Genre> GetById(DbContext ctx, int id)
    {
        return ctx.Set<Genre>().Where(g => g.Id == id);
    }
}
```

FILE: InvoiceLineRepositoryGetAll.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetAll
{
    public static IQueryable<InvoiceLine> GetAll(DbContext ctx)
    {
        return ctx.Set<InvoiceLine>();
    }
}
```

FILE: InvoiceLineRepositoryGetById.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetById
{
    public static IQueryable<InvoiceLine> GetById(DbContext ctx, int id)
    {
        return ctx.Set<InvoiceLine>().Where(l => l.Id == id);
    }
}
```

FILE: InvoiceLineRepositoryGetByInvoiceId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetByInvoiceId
{
    public static IQueryable<InvoiceLine> GetByInvoiceId(DbContext ctx, int id)
    {
        return ctx.Set<InvoiceLine>().Where(l => l.InvoiceId == id);
    }
}
```

FILE: InvoiceLineRepositoryGetByTrackId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetByTrackId
{
    public static IQueryable<InvoiceLine> GetByTrackId(DbContext ctx, int id)
    {
        return ctx.Set<InvoiceLine>().Where(l => l.TrackId == id);
    }
}
```

FILE: InvoiceRepositoryGetAll.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetAll
{
    public static IQueryable<Invoice> GetAll(DbContext ctx)
    {
        return ctx.Set<Invoice>();
    }
}
```

FILE: InvoiceRepositoryGetById.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetById
{
    public static IQueryable<Invoice> GetById(DbContext ctx, int id)
    {
        return ctx.Set<Invoice>().Where(i => i.Id == id);
    }
}
```

FILE: InvoiceRepositoryGetByCustomerId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetByCustomerId
{
    public static IQueryable<Invoice> GetByCustomerId(DbContext ctx, int id)
    {
        return ctx.Set<Invoice>().Where(i => i.CustomerId == id);
    }
}
```

FILE: MediaTypeRepositoryGetAll.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepositoryGetAll
{
    public static IQueryable<MediaType> GetAll(DbContext ctx)
    {
        return ctx.Set<MediaType>();
    }
}
```

FILE: MediaTypeRepositoryGetById.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepositoryGetById
{
    public static IQueryable<MediaType> GetById(DbContext ctx, int id)
    {
        return ctx.Set<MediaType>().Where(m => m.Id == id);
    }
}
```

FILE: PlaylistRepositoryGetAll.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetAll
{
    public static IQueryable<Playlist> GetAll(DbContext ctx)
    {
        return ctx.Set<Playlist>();
    }
}
```

FILE: PlaylistRepositoryGetById.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetById
{
    public static IQueryable<Playlist> GetById(DbContext ctx, int id)
    {
        return ctx.Set<Playlist>().Where(p => p.Id == id);
    }
}
```

FILE: PlaylistRepositoryGetTrackByPlaylistId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetTrackByPlaylistId
{
    public static IQueryable<Track> GetTrackByPlaylistId(DbContext ctx, int id)
    {
        return from pl in ctx.Set<Playlist>()
               join plt in ctx.Set<PlaylistTrack>() on pl.Id equals plt.PlaylistId
               join t in ctx.Set<Track>() on plt.TrackId equals t.Id
               where pl.Id == id
               select t;
    }
}
```

FILE: PlaylistRepositoryGetByTrackId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetByTrackId
{
    public static IQueryable<Playlist> GetByTrackId(DbContext ctx, int id)
    {
        return from pl in ctx.Set<Playlist>()
               join plt in ctx.Set<PlaylistTrack>() on pl.Id equals plt.PlaylistId
               where plt.TrackId == id
               select pl;
    }
}
```

FILE: PlaylistTrackRepositoryGetAll.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackRepositoryGetAll
{
    public static IQueryable<PlaylistTrack> GetAll(DbContext ctx)
    {
        return ctx.Set<PlaylistTrack>();
    }
}
```

FILE: PlaylistTrackRepositoryGetByPlaylistId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackRepositoryGetByPlaylistId
{
    public static IQueryable<PlaylistTrack> GetByPlaylistId(DbContext ctx, int id)
    {
        return ctx.Set<PlaylistTrack>().Where(pt => pt.PlaylistId == id);
    }
}
```

FILE: PlaylistTrackRepositoryGetByTrackId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackRepositoryGetByTrackId
{
    public static IQueryable<PlaylistTrack> GetByTrackId(DbContext ctx, int id)
    {
        return ctx.Set<PlaylistTrack>().Where(pt => pt.TrackId == id);
    }
}
```

FILE: TrackRepositoryGetAll.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetAll
{
    public static IQueryable<Track> GetAll(DbContext ctx)
    {
        return ctx.Set<Track>();
    }
}
```

FILE: TrackRepositoryGetById.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetById
{
    public static IQueryable<Track> GetById(DbContext ctx, int id)
    {
        return ctx.Set<Track>().Where(t => t.Id == id);
    }
}
```

FILE: TrackRepositoryGetByInvoiceId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByInvoiceId
{
    public static IQueryable<Track> GetByInvoiceId(DbContext ctx, int id)
    {
        return from t in ctx.Set<Track>()
               join il in ctx.Set<InvoiceLine>() on t.Id equals il.TrackId
               where il.InvoiceId == id
               select t;
    }
}
```

FILE: TrackRepositoryGetByPlaylistId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByPlaylistId
{
    public static IQueryable<Track> GetByPlaylistId(DbContext ctx, int id)
    {
        return from t in ctx.Set<Track>()
               join plt in ctx.Set<PlaylistTrack>() on t.Id equals plt.TrackId
               where plt.PlaylistId == id
               select t;
    }
}
```

FILE: TrackRepositoryGetByArtistId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByArtistId
{
    public static IQueryable<Track> GetByArtistId(DbContext ctx, int id)
    {
        // The source filters on the key of Album, not on Album.ArtistId; this is kept.
        return from t in ctx.Set<Track>()
               join a in ctx.Set<Album>() on t.AlbumId equals (int?)a.Id
               where a.Id == id
               select t;
    }
}
```

FILE: TrackRepositoryGetByAlbumId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByAlbumId
{
    public static IQueryable<Track> GetByAlbumId(DbContext ctx, int id)
    {
        return ctx.Set<Track>().Where(t => t.AlbumId == id);
    }
}
```

FILE: TrackRepositoryGetByGenreId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByGenreId
{
    public static IQueryable<Track> GetByGenreId(DbContext ctx, int id)
    {
        return ctx.Set<Track>().Where(t => t.GenreId == id);
    }
}
```

FILE: TrackRepositoryGetByMediaTypeId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByMediaTypeId
{
    public static IQueryable<Track> GetByMediaTypeId(DbContext ctx, int id)
    {
        return ctx.Set<Track>().Where(t => t.MediaTypeId == id);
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
    "Supplied by the interface, not used for the translation: a context note with the user's e-mail address",
    "Supplied by the interface, not used for the translation: a system prompt with environment information (agent framework, working directory, operating system, shell, model name, current date) and general instructions on time estimates and handling of downloaded files"
  ],
  "assumptions": [
    "The code was neither compiled nor run.",
    "The interface IConvertModel, the ApiModel classes and the methods Convert and ConvertAsync were left out of the entity classes: their types are not part of the input and they play no part in the mapping or the queries.",
    "The repository classes, their interfaces, DbInfo and the connection handling have no counterpart; only their queries are translated.",
    "Several repositories have queries of the same name (GetAll, GetById, GetByTrackId and others). The method keeps the name of the query, and the class and file around it are named repository plus query, for example AlbumRepositoryGetAll, so that all files compile in one assembly.",
    "InvoiceRepository.GetByEmployeeId only throws NotImplementedException and contains no query, so no query file was written for it.",
    "The parameter is named id everywhere, as in the source methods and in the anonymous objects passed to Dapper; the SQL texts spell it @id or @Id. AlbumRepository.GetById keeps the type int?, and a null value returns no row, as in the source.",
    "The GetById queries read the first row of a filter on the primary key. They return at most one row anyway, so no Take(1) was added.",
    "EmployeeRepository.GetReportsTo reads only the first row of a filter that is not unique and has no ORDER BY. It is translated with Take(1), and an ordering by Id was added to make the row deterministic; this is the row a scan of the clustered primary key is expected to deliver first.",
    "TrackRepository.GetByArtistId filters on Album.Id rather than Album.ArtistId in the source. This looks like a mistake but was kept so that the same rows are returned.",
    "The joins keep duplicates as the source does: TrackRepository.GetByInvoiceId returns a track once per matching invoice line. With tracking, repeated rows refer to the same entity instance.",
    "Customer.SupportRep and Employee.ReportsToNavigation were declared nullable because their foreign key columns are nullable; otherwise the conventions for nullable reference types would treat the relationships as required.",
    "The Id keys are marked DatabaseGeneratedOption.None because the columns are not IDENTITY columns.",
    "The nonclustered primary key of PlaylistTrack and the NO ACTION delete behaviour of the foreign keys are not expressed in the attributes; neither affects the queries.",
    "All queries are written in LINQ, so there is no file of role SqlQuery."
  ]
}
```