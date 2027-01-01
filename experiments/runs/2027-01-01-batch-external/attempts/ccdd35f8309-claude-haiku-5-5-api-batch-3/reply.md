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

    [Required]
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

    [Required]
    [MaxLength(40)]
    public string FirstName { get; set; } = null!;

    [Required]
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

    [Required]
    [MaxLength(60)]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int Id { get; set; }

    [Required]
    [MaxLength(20)]
    public string LastName { get; set; } = null!;

    [Required]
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

    [Required]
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

    [Required]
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

FILE: AlbumRepository.GetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class AlbumRepositoryGetAll
{
    public static IQueryable<Album> GetAll(DbContext ctx) =>
        ctx.Set<Album>();
}
```

FILE: AlbumRepository.GetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class AlbumRepositoryGetById
{
    public static IQueryable<Album> GetById(DbContext ctx, int? id) =>
        ctx.Set<Album>().Where(a => a.Id == id).Take(1);
}
```

FILE: AlbumRepository.GetByArtistId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class AlbumRepositoryGetByArtistId
{
    public static IQueryable<Album> GetByArtistId(DbContext ctx, int id) =>
        ctx.Set<Album>().Where(a => a.ArtistId == id);
}
```

FILE: ArtistRepository.GetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class ArtistRepositoryGetAll
{
    public static IQueryable<Artist> GetAll(DbContext ctx) =>
        ctx.Set<Artist>();
}
```

FILE: ArtistRepository.GetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class ArtistRepositoryGetById
{
    public static IQueryable<Artist> GetById(DbContext ctx, int id) =>
        ctx.Set<Artist>().Where(a => a.Id == id).Take(1);
}
```

FILE: CustomerRepository.GetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class CustomerRepositoryGetAll
{
    public static IQueryable<Customer> GetAll(DbContext ctx) =>
        ctx.Set<Customer>();
}
```

FILE: CustomerRepository.GetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class CustomerRepositoryGetById
{
    public static IQueryable<Customer> GetById(DbContext ctx, int id) =>
        ctx.Set<Customer>().Where(c => c.Id == id).Take(1);
}
```

FILE: CustomerRepository.GetBySupportRepId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class CustomerRepositoryGetBySupportRepId
{
    public static IQueryable<Customer> GetBySupportRepId(DbContext ctx, int id) =>
        ctx.Set<Customer>().Where(c => c.SupportRepId == id);
}
```

FILE: EmployeeRepository.GetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetAll
{
    public static IQueryable<Employee> GetAll(DbContext ctx) =>
        ctx.Set<Employee>();
}
```

FILE: EmployeeRepository.GetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetById
{
    public static IQueryable<Employee> GetById(DbContext ctx, int id) =>
        ctx.Set<Employee>().Where(e => e.Id == id).Take(1);
}
```

FILE: EmployeeRepository.GetReportsTo.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetReportsTo
{
    public static IQueryable<Employee> GetReportsTo(DbContext ctx, int id) =>
        ctx.Set<Employee>().Where(e => e.ReportsTo == id).Take(1);
}
```

FILE: EmployeeRepository.GetDirectReports.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetDirectReports
{
    public static IQueryable<Employee> GetDirectReports(DbContext ctx, int id) =>
        ctx.Set<Employee>().Where(e => e.ReportsTo == id);
}
```

FILE: GenreRepository.GetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GenreRepositoryGetAll
{
    public static IQueryable<Genre> GetAll(DbContext ctx) =>
        ctx.Set<Genre>();
}
```

FILE: GenreRepository.GetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GenreRepositoryGetById
{
    public static IQueryable<Genre> GetById(DbContext ctx, int id) =>
        ctx.Set<Genre>().Where(g => g.Id == id).Take(1);
}
```

FILE: InvoiceLineRepository.GetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetAll
{
    public static IQueryable<InvoiceLine> GetAll(DbContext ctx) =>
        ctx.Set<InvoiceLine>();
}
```

FILE: InvoiceLineRepository.GetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetById
{
    public static IQueryable<InvoiceLine> GetById(DbContext ctx, int id) =>
        ctx.Set<InvoiceLine>().Where(il => il.Id == id).Take(1);
}
```

FILE: InvoiceLineRepository.GetByInvoiceId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetByInvoiceId
{
    public static IQueryable<InvoiceLine> GetByInvoiceId(DbContext ctx, int id) =>
        ctx.Set<InvoiceLine>().Where(il => il.InvoiceId == id);
}
```

FILE: InvoiceLineRepository.GetByTrackId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetByTrackId
{
    public static IQueryable<InvoiceLine> GetByTrackId(DbContext ctx, int id) =>
        ctx.Set<InvoiceLine>().Where(il => il.TrackId == id);
}
```

FILE: InvoiceRepository.GetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetAll
{
    public static IQueryable<Invoice> GetAll(DbContext ctx) =>
        ctx.Set<Invoice>();
}
```

FILE: InvoiceRepository.GetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetById
{
    public static IQueryable<Invoice> GetById(DbContext ctx, int id) =>
        ctx.Set<Invoice>().Where(i => i.Id == id).Take(1);
}
```

FILE: InvoiceRepository.GetByCustomerId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetByCustomerId
{
    public static IQueryable<Invoice> GetByCustomerId(DbContext ctx, int id) =>
        ctx.Set<Invoice>().Where(i => i.CustomerId == id);
}
```

FILE: InvoiceRepository.GetByEmployeeId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetByEmployeeId
{
    public static IQueryable<Invoice> GetByEmployeeId(DbContext ctx, int id) =>
        throw new NotImplementedException();
}
```

FILE: MediaTypeRepository.GetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepositoryGetAll
{
    public static IQueryable<MediaType> GetAll(DbContext ctx) =>
        ctx.Set<MediaType>();
}
```

FILE: MediaTypeRepository.GetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepositoryGetById
{
    public static IQueryable<MediaType> GetById(DbContext ctx, int id) =>
        ctx.Set<MediaType>().Where(m => m.Id == id).Take(1);
}
```

FILE: PlaylistRepository.GetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetAll
{
    public static IQueryable<Playlist> GetAll(DbContext ctx) =>
        ctx.Set<Playlist>();
}
```

FILE: PlaylistRepository.GetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetById
{
    public static IQueryable<Playlist> GetById(DbContext ctx, int id) =>
        ctx.Set<Playlist>().Where(p => p.Id == id).Take(1);
}
```

FILE: PlaylistRepository.GetTrackByPlaylistId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetTrackByPlaylistId
{
    public static IQueryable<Track> GetTrackByPlaylistId(DbContext ctx, int id) =>
        from p in ctx.Set<Playlist>()
        join pt in ctx.Set<PlaylistTrack>() on p.Id equals pt.PlaylistId
        join t in ctx.Set<Track>() on pt.TrackId equals t.Id
        where p.Id == id
        select t;
}
```

FILE: PlaylistRepository.GetByTrackId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetByTrackId
{
    public static IQueryable<Playlist> GetByTrackId(DbContext ctx, int id) =>
        from pl in ctx.Set<Playlist>()
        join plt in ctx.Set<PlaylistTrack>() on pl.Id equals plt.PlaylistId
        where plt.TrackId == id
        select pl;
}
```

FILE: PlaylistTrackRepository.GetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackRepositoryGetAll
{
    public static IQueryable<PlaylistTrack> GetAll(DbContext ctx) =>
        ctx.Set<PlaylistTrack>();
}
```

FILE: PlaylistTrackRepository.GetByPlaylistId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackRepositoryGetByPlaylistId
{
    public static IQueryable<PlaylistTrack> GetByPlaylistId(DbContext ctx, int id) =>
        ctx.Set<PlaylistTrack>().Where(pt => pt.PlaylistId == id);
}
```

FILE: PlaylistTrackRepository.GetByTrackId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackRepositoryGetByTrackId
{
    public static IQueryable<PlaylistTrack> GetByTrackId(DbContext ctx, int id) =>
        ctx.Set<PlaylistTrack>().Where(pt => pt.TrackId == id);
}
```

FILE: TrackRepository.GetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetAll
{
    public static IQueryable<Track> GetAll(DbContext ctx) =>
        ctx.Set<Track>();
}
```

FILE: TrackRepository.GetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetById
{
    public static IQueryable<Track> GetById(DbContext ctx, int id) =>
        ctx.Set<Track>().Where(t => t.Id == id).Take(1);
}
```

FILE: TrackRepository.GetByInvoiceId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByInvoiceId
{
    public static IQueryable<Track> GetByInvoiceId(DbContext ctx, int id) =>
        from t in ctx.Set<Track>()
        join il in ctx.Set<InvoiceLine>() on t.Id equals il.TrackId
        where il.InvoiceId == id
        select t;
}
```

FILE: TrackRepository.GetByPlaylistId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByPlaylistId
{
    public static IQueryable<Track> GetByPlaylistId(DbContext ctx, int id) =>
        from t in ctx.Set<Track>()
        join plt in ctx.Set<PlaylistTrack>() on t.Id equals plt.TrackId
        where plt.PlaylistId == id
        select t;
}
```

FILE: TrackRepository.GetByArtistId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByArtistId
{
    public static IQueryable<Track> GetByArtistId(DbContext ctx, int id) =>
        from t in ctx.Set<Track>()
        join a in ctx.Set<Album>() on t.AlbumId equals a.Id
        where a.Id == id
        select t;
}
```

FILE: TrackRepository.GetByAlbumId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByAlbumId
{
    public static IQueryable<Track> GetByAlbumId(DbContext ctx, int id) =>
        ctx.Set<Track>().Where(t => t.AlbumId == id);
}
```

FILE: TrackRepository.GetByGenreId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByGenreId
{
    public static IQueryable<Track> GetByGenreId(DbContext ctx, int id) =>
        ctx.Set<Track>().Where(t => t.GenreId == id);
}
```

FILE: TrackRepository.GetByMediaTypeId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByMediaTypeId
{
    public static IQueryable<Track> GetByMediaTypeId(DbContext ctx, int id) =>
        ctx.Set<Track>().Where(t => t.MediaTypeId == id);
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace kept as Chinook.Domain.Entities for entities and query files; file-scoped namespaces used.",
    "The IConvertModel interfaces, the Convert and ConvertAsync methods, and the ApiModel and Converter usings were dropped because the types they reference are not part of the input. Json and Task usings were dropped with them.",
    "The repository interfaces, Dispose methods, the DbInfo class and the connection handling are not translated; the caller supplies the context.",
    "Table names are the input names in schema {{schema}}, written literally in every Table attribute.",
    "Id columns have no IDENTITY in the DDL, so every single-column key is marked DatabaseGenerated None.",
    "PlaylistTrack has a composite key declared with the PrimaryKey attribute of Microsoft.EntityFrameworkCore.",
    "String lengths come from the DDL as MaxLength; NOT NULL strings are marked Required and are non-nullable reference types with a null! initializer, nullable columns are string?.",
    "NUMERIC(10,2) columns are mapped with TypeName numeric(10,2), DATETIME columns with TypeName datetime, so that the column types match the tables instead of EF defaults.",
    "Foreign keys are declared with ForeignKey on the navigations; the self-reference Employee.ReportsToNavigation and Customer.SupportRep also carry InverseProperty. Track.MediaType keeps the nullable type of the input although MediaTypeId is NOT NULL; the required relationship follows from the non-nullable int key property.",
    "Queries return IQueryable and are not executed. Default tracking is kept; no AsNoTracking is added.",
    "Dapper QueryFirstOrDefault queries are translated with Take(1), so they return at most one row as the source does. Employee.GetReportsTo has no ORDER BY in the source, so which row is returned among several is unspecified in both versions.",
    "Album.GetById takes int? and compares it to the non-nullable Id column; a null value matches no row, as with the Dapper parameter.",
    "Playlist.GetTrackByPlaylistId, Playlist.GetByTrackId, Track.GetByInvoiceId, Track.GetByPlaylistId and Track.GetByArtistId are translated as joins with the same filters as the SQL; joins keep duplicates as the SQL does (Track.GetByInvoiceId can return a track once per invoice line). Track.GetByArtistId filters on Album.Id as the source SQL does.",
    "Playlist.GetByTrackId selects Playlist.Id and Playlist.Name in the source; Playlist has no other columns, so the entity query returns the same values.",
    "Invoice.GetAll used a second connection in the source, which yields the same rows; it is translated as the plain set query.",
    "Invoice.GetByEmployeeId throws NotImplementedException in the source and is translated the same way; the method keeps its parameters.",
    "Query class names are the repository name with the method name appended (for example AlbumRepositoryGetAll) and the method keeps the source name; file names are the repository name and the method name.",
    "No SqlQuery file was needed because every query is expressed in LINQ.",
    "Navigation collections are kept with their constructors as in the input; virtual is kept but no proxies are configured by the caller."
  ]
}
```