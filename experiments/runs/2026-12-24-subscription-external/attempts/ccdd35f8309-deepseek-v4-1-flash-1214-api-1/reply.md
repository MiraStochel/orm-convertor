FILE: Album.cs | CSharpEntity
```csharp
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
    [InverseProperty(nameof(Artist.Albums))]
    public virtual Artist Artist { get; set; } = null!;

    [InverseProperty(nameof(Track.Album))]
    public virtual ICollection<Track> Tracks { get; set; }
}
```

FILE: Artist.cs | CSharpEntity
```csharp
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

    [InverseProperty(nameof(Album.Artist))]
    public virtual ICollection<Album> Albums { get; set; }
}
```

FILE: Customer.cs | CSharpEntity
```csharp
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

    [InverseProperty(nameof(Invoice.Customer))]
    public virtual ICollection<Invoice> Invoices { get; set; }
}
```

FILE: Employee.cs | CSharpEntity
```csharp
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

    [InverseProperty(nameof(Customer.SupportRep))]
    public virtual ICollection<Customer> Customers { get; set; }

    [InverseProperty(nameof(ReportsToNavigation))]
    public virtual ICollection<Employee> InverseReportsToNavigation { get; set; }
}
```

FILE: Genre.cs | CSharpEntity
```csharp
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

    [InverseProperty(nameof(Track.Genre))]
    public virtual ICollection<Track> Tracks { get; set; }
}
```

FILE: Invoice.cs | CSharpEntity
```csharp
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
    [InverseProperty(nameof(Customer.Invoices))]
    public virtual Customer Customer { get; set; } = null!;

    [InverseProperty(nameof(InvoiceLine.Invoice))]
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
    [InverseProperty(nameof(Invoice.InvoiceLines))]
    public virtual Invoice Invoice { get; set; } = null!;

    [ForeignKey(nameof(TrackId))]
    [InverseProperty(nameof(Track.InvoiceLines))]
    public virtual Track Track { get; set; } = null!;
}
```

FILE: MediaType.cs | CSharpEntity
```csharp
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

    [InverseProperty(nameof(Track.MediaType))]
    public virtual ICollection<Track> Tracks { get; set; }
}
```

FILE: Playlist.cs | CSharpEntity
```csharp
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

    [InverseProperty(nameof(PlaylistTrack.Playlist))]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int PlaylistId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int TrackId { get; set; }

    [ForeignKey(nameof(PlaylistId))]
    [InverseProperty(nameof(Playlist.PlaylistTracks))]
    public virtual Playlist Playlist { get; set; } = null!;

    [ForeignKey(nameof(TrackId))]
    [InverseProperty(nameof(Track.PlaylistTracks))]
    public virtual Track Track { get; set; } = null!;
}
```

FILE: Track.cs | CSharpEntity
```csharp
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
    [InverseProperty(nameof(Album.Tracks))]
    public virtual Album? Album { get; set; }

    [ForeignKey(nameof(GenreId))]
    [InverseProperty(nameof(Genre.Tracks))]
    public virtual Genre? Genre { get; set; }

    [ForeignKey(nameof(MediaTypeId))]
    [InverseProperty(nameof(MediaType.Tracks))]
    public virtual MediaType? MediaType { get; set; }

    [InverseProperty(nameof(InvoiceLine.Track))]
    public virtual ICollection<InvoiceLine> InvoiceLines { get; set; }

    [InverseProperty(nameof(PlaylistTrack.Track))]
    public virtual ICollection<PlaylistTrack> PlaylistTracks { get; set; }
}
```

FILE: AlbumRepository_GetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class AlbumRepository
{
    public static IQueryable<Album> GetAll(DbContext ctx) => ctx.Set<Album>();
}
```

FILE: AlbumRepository_GetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class AlbumRepository
{
    public static IQueryable<Album> GetById(DbContext ctx, int? id) =>
        ctx.Set<Album>().Where(a => a.Id == id);
}
```

FILE: AlbumRepository_GetByArtistId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class AlbumRepository
{
    public static IQueryable<Album> GetByArtistId(DbContext ctx, int id) =>
        ctx.Set<Album>().Where(a => a.ArtistId == id);
}
```

FILE: ArtistRepository_GetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class ArtistRepository
{
    public static IQueryable<Artist> GetAll(DbContext ctx) => ctx.Set<Artist>();
}
```

FILE: ArtistRepository_GetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class ArtistRepository
{
    public static IQueryable<Artist> GetById(DbContext ctx, int id) =>
        ctx.Set<Artist>().Where(a => a.Id == id);
}
```

FILE: CustomerRepository_GetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class CustomerRepository
{
    public static IQueryable<Customer> GetAll(DbContext ctx) => ctx.Set<Customer>();
}
```

FILE: CustomerRepository_GetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class CustomerRepository
{
    public static IQueryable<Customer> GetById(DbContext ctx, int id) =>
        ctx.Set<Customer>().Where(c => c.Id == id);
}
```

FILE: CustomerRepository_GetBySupportRepId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class CustomerRepository
{
    public static IQueryable<Customer> GetBySupportRepId(DbContext ctx, int id) =>
        ctx.Set<Customer>().Where(c => c.SupportRepId == id);
}
```

FILE: EmployeeRepository_GetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class EmployeeRepository
{
    public static IQueryable<Employee> GetAll(DbContext ctx) => ctx.Set<Employee>();
}
```

FILE: EmployeeRepository_GetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class EmployeeRepository
{
    public static IQueryable<Employee> GetById(DbContext ctx, int id) =>
        ctx.Set<Employee>().Where(e => e.Id == id);
}
```

FILE: EmployeeRepository_GetReportsTo.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class EmployeeRepository
{
    public static IQueryable<Employee> GetReportsTo(DbContext ctx, int id) =>
        ctx.Set<Employee>().Where(e => e.ReportsTo == id);
}
```

FILE: EmployeeRepository_GetDirectReports.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class EmployeeRepository
{
    public static IQueryable<Employee> GetDirectReports(DbContext ctx, int id) =>
        ctx.Set<Employee>().Where(e => e.ReportsTo == id);
}
```

FILE: GenreRepository_GetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class GenreRepository
{
    public static IQueryable<Genre> GetAll(DbContext ctx) => ctx.Set<Genre>();
}
```

FILE: GenreRepository_GetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class GenreRepository
{
    public static IQueryable<Genre> GetById(DbContext ctx, int id) =>
        ctx.Set<Genre>().Where(g => g.Id == id);
}
```

FILE: InvoiceLineRepository_GetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class InvoiceLineRepository
{
    public static IQueryable<InvoiceLine> GetAll(DbContext ctx) => ctx.Set<InvoiceLine>();
}
```

FILE: InvoiceLineRepository_GetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class InvoiceLineRepository
{
    public static IQueryable<InvoiceLine> GetById(DbContext ctx, int id) =>
        ctx.Set<InvoiceLine>().Where(il => il.Id == id);
}
```

FILE: InvoiceLineRepository_GetByInvoiceId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class InvoiceLineRepository
{
    public static IQueryable<InvoiceLine> GetByInvoiceId(DbContext ctx, int id) =>
        ctx.Set<InvoiceLine>().Where(il => il.InvoiceId == id);
}
```

FILE: InvoiceLineRepository_GetByTrackId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class InvoiceLineRepository
{
    public static IQueryable<InvoiceLine> GetByTrackId(DbContext ctx, int id) =>
        ctx.Set<InvoiceLine>().Where(il => il.TrackId == id);
}
```

FILE: InvoiceRepository_GetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class InvoiceRepository
{
    public static IQueryable<Invoice> GetAll(DbContext ctx) => ctx.Set<Invoice>();
}
```

FILE: InvoiceRepository_GetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class InvoiceRepository
{
    public static IQueryable<Invoice> GetById(DbContext ctx, int id) =>
        ctx.Set<Invoice>().Where(i => i.Id == id);
}
```

FILE: InvoiceRepository_GetByCustomerId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class InvoiceRepository
{
    public static IQueryable<Invoice> GetByCustomerId(DbContext ctx, int id) =>
        ctx.Set<Invoice>().Where(i => i.CustomerId == id);
}
```

FILE: MediaTypeRepository_GetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class MediaTypeRepository
{
    public static IQueryable<MediaType> GetAll(DbContext ctx) => ctx.Set<MediaType>();
}
```

FILE: MediaTypeRepository_GetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class MediaTypeRepository
{
    public static IQueryable<MediaType> GetById(DbContext ctx, int id) =>
        ctx.Set<MediaType>().Where(m => m.Id == id);
}
```

FILE: PlaylistRepository_GetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class PlaylistRepository
{
    public static IQueryable<Playlist> GetAll(DbContext ctx) => ctx.Set<Playlist>();
}
```

FILE: PlaylistRepository_GetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class PlaylistRepository
{
    public static IQueryable<Playlist> GetById(DbContext ctx, int id) =>
        ctx.Set<Playlist>().Where(p => p.Id == id);
}
```

FILE: PlaylistRepository_GetTrackByPlaylistId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class PlaylistRepository
{
    public static IQueryable<Track> GetTrackByPlaylistId(DbContext ctx, int id) =>
        from p in ctx.Set<Playlist>()
        join pt in ctx.Set<PlaylistTrack>() on p.Id equals pt.PlaylistId
        join t in ctx.Set<Track>() on pt.TrackId equals t.Id
        where p.Id == id
        select t;
}
```

FILE: PlaylistRepository_GetByTrackId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class PlaylistRepository
{
    public static IQueryable<Playlist> GetByTrackId(DbContext ctx, int id) =>
        from p in ctx.Set<Playlist>()
        join pt in ctx.Set<PlaylistTrack>() on p.Id equals pt.PlaylistId
        where pt.TrackId == id
        select p;
}
```

FILE: PlaylistTrackRepository_GetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class PlaylistTrackRepository
{
    public static IQueryable<PlaylistTrack> GetAll(DbContext ctx) => ctx.Set<PlaylistTrack>();
}
```

FILE: PlaylistTrackRepository_GetByPlaylistId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class PlaylistTrackRepository
{
    public static IQueryable<PlaylistTrack> GetByPlaylistId(DbContext ctx, int id) =>
        ctx.Set<PlaylistTrack>().Where(pt => pt.PlaylistId == id);
}
```

FILE: PlaylistTrackRepository_GetByTrackId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class PlaylistTrackRepository
{
    public static IQueryable<PlaylistTrack> GetByTrackId(DbContext ctx, int id) =>
        ctx.Set<PlaylistTrack>().Where(pt => pt.TrackId == id);
}
```

FILE: TrackRepository_GetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQueryable<Track> GetAll(DbContext ctx) => ctx.Set<Track>();
}
```

FILE: TrackRepository_GetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQueryable<Track> GetById(DbContext ctx, int id) =>
        ctx.Set<Track>().Where(t => t.Id == id);
}
```

FILE: TrackRepository_GetByInvoiceId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQueryable<Track> GetByInvoiceId(DbContext ctx, int id) =>
        from t in ctx.Set<Track>()
        join il in ctx.Set<InvoiceLine>() on t.Id equals il.TrackId
        where il.InvoiceId == id
        select t;
}
```

FILE: TrackRepository_GetByPlaylistId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQueryable<Track> GetByPlaylistId(DbContext ctx, int id) =>
        from t in ctx.Set<Track>()
        join pt in ctx.Set<PlaylistTrack>() on t.Id equals pt.TrackId
        where pt.PlaylistId == id
        select t;
}
```

FILE: TrackRepository_GetByArtistId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQueryable<Track> GetByArtistId(DbContext ctx, int id) =>
        from t in ctx.Set<Track>()
        join a in ctx.Set<Album>() on t.AlbumId equals (int?)a.Id
        where a.Id == id
        select t;
}
```

FILE: TrackRepository_GetByAlbumId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQueryable<Track> GetByAlbumId(DbContext ctx, int id) =>
        ctx.Set<Track>().Where(t => t.AlbumId == id);
}
```

FILE: TrackRepository_GetByGenreId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQueryable<Track> GetByGenreId(DbContext ctx, int id) =>
        ctx.Set<Track>().Where(t => t.GenreId == id);
}
```

FILE: TrackRepository_GetByMediaTypeId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQueryable<Track> GetByMediaTypeId(DbContext ctx, int id) =>
        ctx.Set<Track>().Where(t => t.MediaTypeId == id);
}
```

REPORT:
```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input's Dapper repository methods were translated into partial static query classes retaining the repository class and method names, placed in the entity namespace as required.",
    "Single-row Dapper methods are represented as filtered IQueryable queries because query methods must return the query without executing it.",
    "InvoiceRepository.GetByEmployeeId has no SQL query and throws NotImplementedException in the input, so no CSharpQuery file was generated for it.",
    "Dapper-only conversion interfaces, conversion methods, repository constructors, connection handling, Dispose methods, and repository interface types were omitted because they are not entities or queries and are outside the required output shape.",
    "Table schema, column lengths, nullability, DATETIME columns, NUMERIC(10,2) columns, and the composite PlaylistTrack key were mapped from the supplied database definition; key columns are marked as not database-generated because the supplied tables use no IDENTITY columns.",
    "The unusual TrackRepository.GetByArtistId SQL predicate on Album.Id rather than Album.ArtistId was preserved exactly."
  ]
}
```