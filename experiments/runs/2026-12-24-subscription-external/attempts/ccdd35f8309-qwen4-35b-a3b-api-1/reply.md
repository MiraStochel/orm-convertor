FILE: Album.cs | CSharpEntity

```csharp
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Chinook.Domain.Entities;

[Table("{{schema}}.Album")]
public class Album
{
    public Album()
    {
        Tracks = new HashSet<Track>();
    }

    [Key]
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

[Table("{{schema}}.Artist")]
public class Artist
{
    public Artist()
    {
        Albums = new HashSet<Album>();
    }

    [Key]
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

[Table("{{schema}}.Customer")]
public class Customer
{
    public Customer()
    {
        Invoices = new HashSet<Invoice>();
    }

    [Key]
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
    public virtual Employee SupportRep { get; set; } = null!;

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

[Table("{{schema}}.Employee")]
public class Employee
{
    public Employee()
    {
        Customers = new HashSet<Customer>();
        InverseReportsToNavigation = new HashSet<Employee>();
    }

    [Key]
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

    public DateTime? BirthDate { get; set; }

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
    public virtual Employee ReportsToNavigation { get; set; } = null!;

    public virtual ICollection<Customer> Customers { get; set; }

    [ForeignKey(nameof(ReportsTo))]
    public virtual ICollection<Employee> InverseReportsToNavigation { get; set; }
}
```

FILE: Genre.cs | CSharpEntity

```csharp
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Chinook.Domain.Entities;

[Table("{{schema}}.Genre")]
public class Genre
{
    public Genre()
    {
        Tracks = new HashSet<Track>();
    }

    [Key]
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

[Table("{{schema}}.Invoice")]
public class Invoice
{
    public Invoice()
    {
        InvoiceLines = new HashSet<InvoiceLine>();
    }

    [Key]
    public int Id { get; set; }

    public int CustomerId { get; set; }

    [Required]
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

    [Required]
    [Column(TypeName = "decimal(10,2)")]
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

[Table("{{schema}}.InvoiceLine")]
public class InvoiceLine
{
    [Key]
    public int Id { get; set; }

    public int InvoiceId { get; set; }

    public int TrackId { get; set; }

    [Required]
    [Column(TypeName = "decimal(10,2)")]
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

[Table("{{schema}}.MediaType")]
public class MediaType
{
    public MediaType()
    {
        Tracks = new HashSet<Track>();
    }

    [Key]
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

[Table("{{schema}}.Playlist")]
public class Playlist
{
    public Playlist()
    {
        PlaylistTracks = new HashSet<PlaylistTrack>();
    }

    [Key]
    public int Id { get; set; }

    [MaxLength(120)]
    public string? Name { get; set; }

    public virtual ICollection<PlaylistTrack> PlaylistTracks { get; set; }
}
```

FILE: PlaylistTrack.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

[Table("{{schema}}.PlaylistTrack")]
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

[Table("{{schema}}.Track")]
public class Track
{
    public Track()
    {
        InvoiceLines = new HashSet<InvoiceLine>();
        PlaylistTracks = new HashSet<PlaylistTrack>();
    }

    [Key]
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

    [Required]
    [Column(TypeName = "decimal(10,2)")]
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

FILE: AlbumRepository.cs | CSharpQuery

```csharp
using Chinook.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class AlbumRepository
{
    public static IQueryable<Album> GetAll(DbContext ctx)
    {
        return ctx.Set<Album>();
    }

    public static IQueryable<Album> GetById(DbContext ctx, int? id)
    {
        return ctx.Set<Album>().Where(a => a.Id == id);
    }

    public static IQueryable<Album> GetByArtistId(DbContext ctx, int id)
    {
        return ctx.Set<Album>().Where(a => a.ArtistId == id);
    }
}
```

FILE: ArtistRepository.cs | CSharpQuery

```csharp
using Chinook.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class ArtistRepository
{
    public static IQueryable<Artist> GetAll(DbContext ctx)
    {
        return ctx.Set<Artist>();
    }

    public static IQueryable<Artist> GetById(DbContext ctx, int id)
    {
        return ctx.Set<Artist>().Where(a => a.Id == id);
    }
}
```

FILE: CustomerRepository.cs | CSharpQuery

```csharp
using Chinook.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class CustomerRepository
{
    public static IQueryable<Customer> GetAll(DbContext ctx)
    {
        return ctx.Set<Customer>();
    }

    public static IQueryable<Customer> GetById(DbContext ctx, int id)
    {
        return ctx.Set<Customer>().Where(c => c.Id == id);
    }

    public static IQueryable<Customer> GetBySupportRepId(DbContext ctx, int id)
    {
        return ctx.Set<Customer>().Where(c => c.SupportRepId == id);
    }
}
```

FILE: EmployeeRepository.cs | CSharpQuery

```csharp
using Chinook.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class EmployeeRepository
{
    public static IQueryable<Employee> GetAll(DbContext ctx)
    {
        return ctx.Set<Employee>();
    }

    public static IQueryable<Employee> GetById(DbContext ctx, int id)
    {
        return ctx.Set<Employee>().Where(e => e.Id == id);
    }

    public static IQueryable<Employee> GetReportsTo(DbContext ctx, int id)
    {
        return ctx.Set<Employee>().Where(e => e.ReportsTo == id);
    }

    public static IQueryable<Employee> GetDirectReports(DbContext ctx, int id)
    {
        return ctx.Set<Employee>().Where(e => e.ReportsTo == id);
    }
}
```

FILE: GenreRepository.cs | CSharpQuery

```csharp
using Chinook.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GenreRepository
{
    public static IQueryable<Genre> GetAll(DbContext ctx)
    {
        return ctx.Set<Genre>();
    }

    public static IQueryable<Genre> GetById(DbContext ctx, int id)
    {
        return ctx.Set<Genre>().Where(g => g.Id == id);
    }
}
```

FILE: InvoiceRepository.cs | CSharpQuery

```csharp
using Chinook.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceRepository
{
    public static IQueryable<Invoice> GetAll(DbContext ctx)
    {
        return ctx.Set<Invoice>();
    }

    public static IQueryable<Invoice> GetById(DbContext ctx, int id)
    {
        return ctx.Set<Invoice>().Where(i => i.Id == id);
    }

    public static IQueryable<Invoice> GetByCustomerId(DbContext ctx, int id)
    {
        return ctx.Set<Invoice>().Where(i => i.CustomerId == id);
    }
}
```

FILE: InvoiceLineRepository.cs | CSharpQuery

```csharp
using Chinook.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepository
{
    public static IQueryable<InvoiceLine> GetAll(DbContext ctx)
    {
        return ctx.Set<InvoiceLine>();
    }

    public static IQueryable<InvoiceLine> GetById(DbContext ctx, int id)
    {
        return ctx.Set<InvoiceLine>().Where(il => il.Id == id);
    }

    public static IQueryable<InvoiceLine> GetByInvoiceId(DbContext ctx, int id)
    {
        return ctx.Set<InvoiceLine>().Where(il => il.InvoiceId == id);
    }

    public static IQueryable<InvoiceLine> GetByTrackId(DbContext ctx, int id)
    {
        return ctx.Set<InvoiceLine>().Where(il => il.TrackId == id);
    }
}
```

FILE: MediaTypeRepository.cs | CSharpQuery

```csharp
using Chinook.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepository
{
    public static IQueryable<MediaType> GetAll(DbContext ctx)
    {
        return ctx.Set<MediaType>();
    }

    public static IQueryable<MediaType> GetById(DbContext ctx, int id)
    {
        return ctx.Set<MediaType>().Where(m => m.Id == id);
    }
}
```

FILE: PlaylistRepository.cs | CSharpQuery

```csharp
using Chinook.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistRepository
{
    public static IQueryable<Playlist> GetAll(DbContext ctx)
    {
        return ctx.Set<Playlist>();
    }

    public static IQueryable<Playlist> GetById(DbContext ctx, int id)
    {
        return ctx.Set<Playlist>().Where(p => p.Id == id);
    }

    public static IQueryable<Track> GetTrackByPlaylistId(DbContext ctx, int id)
    {
        return from playlist in ctx.Set<Playlist>()
               join playlistTrack in ctx.Set<PlaylistTrack>()
                   on playlist.Id equals playlistTrack.PlaylistId
               join track in ctx.Set<Track>()
                   on playlistTrack.TrackId equals track.Id
               where playlist.Id == id
               select track;
    }

    public static IQueryable<Playlist> GetByTrackId(DbContext ctx, int id)
    {
        return from playlist in ctx.Set<Playlist>()
               join playlistTrack in ctx.Set<PlaylistTrack>()
                   on playlist.Id equals playlistTrack.PlaylistId
               where playlistTrack.TrackId == id
               select playlist;
    }
}
```

FILE: PlaylistTrackRepository.cs | CSharpQuery

```csharp
using Chinook.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackRepository
{
    public static IQueryable<PlaylistTrack> GetAll(DbContext ctx)
    {
        return ctx.Set<PlaylistTrack>();
    }

    public static IQueryable<PlaylistTrack> GetByPlaylistId(DbContext ctx, int id)
    {
        return ctx.Set<PlaylistTrack>().Where(pt => pt.PlaylistId == id);
    }

    public static IQueryable<PlaylistTrack> GetByTrackId(DbContext ctx, int id)
    {
        return ctx.Set<PlaylistTrack>().Where(pt => pt.TrackId == id);
    }
}
```

FILE: TrackRepository.cs | CSharpQuery

```csharp
using Chinook.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackRepository
{
    public static IQueryable<Track> GetAll(DbContext ctx)
    {
        return ctx.Set<Track>();
    }

    public static IQueryable<Track> GetById(DbContext ctx, int id)
    {
        return ctx.Set<Track>().Where(t => t.Id == id);
    }

    public static IQueryable<Track> GetByInvoiceId(DbContext ctx, int id)
    {
        return from track in ctx.Set<Track>()
               join invoiceLine in ctx.Set<InvoiceLine>()
                   on track.Id equals invoiceLine.TrackId
               where invoiceLine.InvoiceId == id
               select track;
    }

    public static IQueryable<Track> GetByPlaylistId(DbContext ctx, int id)
    {
        return from track in ctx.Set<Track>()
               join playlistTrack in ctx.Set<PlaylistTrack>()
                   on track.Id equals playlistTrack.TrackId
               where playlistTrack.PlaylistId == id
               select track;
    }

    public static IQueryable<Track> GetByArtistId(DbContext ctx, int id)
    {
        return from track in ctx.Set<Track>()
               join album in ctx.Set<Album>()
                   on track.AlbumId equals album.Id
               where album.Id == id
               select track;
    }

    public static IQueryable<Track> GetByAlbumId(DbContext ctx, int id)
    {
        return ctx.Set<Track>().Where(t => t.AlbumId == id);
    }

    public static IQueryable<Track> GetByGenreId(DbContext ctx, int id)
    {
        return ctx.Set<Track>().Where(t => t.GenreId == id);
    }

    public static IQueryable<Track> GetByMediaTypeId(DbContext ctx, int id)
    {
        return ctx.Set<Track>().Where(t => t.MediaTypeId == id);
    }
}
```

REPORT:

```json
{
  "model": "Claude Opus 4 (as delivered through this assistant interface; exact public build name reported as 'Claude Opus 4')",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every table is mapped with [Table(\"{{schema}}.<Table>\")]; the placeholder is left literally in the attribute string so the caller's substitution replaces it before compilation.",
    "The interfaces IConvertModel<,>, the *ApiModel types and the Convert/ConvertAsync methods were dropped: those types do not exist in the target project (only EF Core packages are referenced) and they carry no table mapping. All class names, property names and types are otherwise kept as in the input.",
    "Nullable reference types are enabled, so non-nullable string properties are given '= null!;' initializers and reference navigations that the input declares non-nullable (Album.Artist, Customer.SupportRep, Employee.ReportsToNavigation, Invoice.Customer, InvoiceLine.Invoice/Track, PlaylistTrack.Playlist/Track) are also given '= null!;'. This does not change the mapping or the returned rows.",
    "Relationships are made explicit with [ForeignKey(...)] attributes (including the self-referencing Employee pair ReportsToNavigation / InverseReportsToNavigation sharing the ReportsTo foreign key) so the conventions cannot bind them wrongly; PlaylistTrack gets [PrimaryKey(nameof(PlaylistId), nameof(TrackId))] of Microsoft.EntityFrameworkCore for its composite key.",
    "Column lengths from the DDL are reproduced with [MaxLength], and the three NUMERIC(10,2) columns (Invoice.Total, InvoiceLine.UnitPrice, Track.UnitPrice) with [Column(TypeName = \"decimal(10,2)\")]; neither affects which rows a query returns.",
    "Each repository becomes one public static class of the same name holding the static query methods; per the required shape these query files live in the namespace of the entity classes (Chinook.Domain.Entities) rather than in the input's Chinook.DataDapper.Repositories, since the caller only supplies implicit usings.",
    "Method signatures return IQueryable<TEntity> built from ctx.Set<TEntity>() and do not execute the query: QueryAsync/List results are a plain filtered set, and QueryFirstOrDefault becomes a key equality filter (so the caller's enumeration yields at most one row). AlbumRepository.GetById keeps its 'int? id' parameter as in the input.",
    "'Select *' is translated by selecting the whole entity, which projects the same columns as the input's Dapper mapping; no ordering is added because the input SQL has none.",
    "InvoiceRepository.GetByEmployeeId only threw NotImplementedException and has no SQL, so it is not translated into a query method.",
    "The join queries (TrackRepository.GetByInvoiceId/GetByPlaylistId/GetByArtistId, PlaylistRepository.GetTrackByPlaylistId/GetByTrackId) are written as inner joins on the mapped entities, which reproduce the same row sets; the column lists in the original SQL already cover all columns of Track, so no data is lost.",
    "No DbContext, no connection string, no SQL files: all queries are expressible as LINQ over the mapped entities, so FromSqlRaw/SqlQueryRaw were not needed."
  ]
}
```