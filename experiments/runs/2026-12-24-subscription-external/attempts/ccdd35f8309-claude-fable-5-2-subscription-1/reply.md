FILE: Album.cs | CSharpEntity
```csharp
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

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
    [Column("Id")]
    public int Id { get; set; }

    [Required]
    [MaxLength(160)]
    [Column("Title")]
    public string Title { get; set; } = null!;

    [Column("ArtistId")]
    public int ArtistId { get; set; }

    [ForeignKey("ArtistId")]
    [InverseProperty("Albums")]
    [DeleteBehavior(DeleteBehavior.NoAction)]
    public virtual Artist Artist { get; set; } = null!;

    [InverseProperty("Album")]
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
    [Column("Id")]
    public int Id { get; set; }

    [MaxLength(120)]
    [Column("Name")]
    public string? Name { get; set; }

    [InverseProperty("Artist")]
    public virtual ICollection<Album> Albums { get; set; }
}
```

FILE: Customer.cs | CSharpEntity
```csharp
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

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
    [Column("Id")]
    public int Id { get; set; }

    [Required]
    [MaxLength(40)]
    [Column("FirstName")]
    public string FirstName { get; set; } = null!;

    [Required]
    [MaxLength(20)]
    [Column("LastName")]
    public string LastName { get; set; } = null!;

    [MaxLength(80)]
    [Column("Company")]
    public string? Company { get; set; }

    [MaxLength(70)]
    [Column("Address")]
    public string? Address { get; set; }

    [MaxLength(40)]
    [Column("City")]
    public string? City { get; set; }

    [MaxLength(40)]
    [Column("State")]
    public string? State { get; set; }

    [MaxLength(40)]
    [Column("Country")]
    public string? Country { get; set; }

    [MaxLength(10)]
    [Column("PostalCode")]
    public string? PostalCode { get; set; }

    [MaxLength(24)]
    [Column("Phone")]
    public string? Phone { get; set; }

    [MaxLength(24)]
    [Column("Fax")]
    public string? Fax { get; set; }

    [Required]
    [MaxLength(60)]
    [Column("Email")]
    public string Email { get; set; } = null!;

    [Column("SupportRepId")]
    public int? SupportRepId { get; set; }

    [ForeignKey("SupportRepId")]
    [InverseProperty("Customers")]
    [DeleteBehavior(DeleteBehavior.NoAction)]
    public virtual Employee? SupportRep { get; set; }

    [InverseProperty("Customer")]
    public virtual ICollection<Invoice> Invoices { get; set; }
}
```

FILE: Employee.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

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
    [Column("Id")]
    public int Id { get; set; }

    [Required]
    [MaxLength(20)]
    [Column("LastName")]
    public string LastName { get; set; } = null!;

    [Required]
    [MaxLength(20)]
    [Column("FirstName")]
    public string FirstName { get; set; } = null!;

    [MaxLength(30)]
    [Column("Title")]
    public string? Title { get; set; }

    [Column("ReportsTo")]
    public int? ReportsTo { get; set; }

    [Column("BirthDate", TypeName = "datetime")]
    public DateTime? BirthDate { get; set; }

    [Column("HireDate", TypeName = "datetime")]
    public DateTime? HireDate { get; set; }

    [MaxLength(70)]
    [Column("Address")]
    public string? Address { get; set; }

    [MaxLength(40)]
    [Column("City")]
    public string? City { get; set; }

    [MaxLength(40)]
    [Column("State")]
    public string? State { get; set; }

    [MaxLength(40)]
    [Column("Country")]
    public string? Country { get; set; }

    [MaxLength(10)]
    [Column("PostalCode")]
    public string? PostalCode { get; set; }

    [MaxLength(24)]
    [Column("Phone")]
    public string? Phone { get; set; }

    [MaxLength(24)]
    [Column("Fax")]
    public string? Fax { get; set; }

    [MaxLength(60)]
    [Column("Email")]
    public string? Email { get; set; }

    [ForeignKey("ReportsTo")]
    [InverseProperty("InverseReportsToNavigation")]
    [DeleteBehavior(DeleteBehavior.NoAction)]
    public virtual Employee? ReportsToNavigation { get; set; }

    [InverseProperty("SupportRep")]
    public virtual ICollection<Customer> Customers { get; set; }

    [InverseProperty("ReportsToNavigation")]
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
    [Column("Id")]
    public int Id { get; set; }

    [MaxLength(120)]
    [Column("Name")]
    public string? Name { get; set; }

    [InverseProperty("Genre")]
    public virtual ICollection<Track> Tracks { get; set; }
}
```

FILE: Invoice.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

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
    [Column("Id")]
    public int Id { get; set; }

    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Column("InvoiceDate", TypeName = "datetime")]
    public DateTime InvoiceDate { get; set; }

    [MaxLength(70)]
    [Column("BillingAddress")]
    public string? BillingAddress { get; set; }

    [MaxLength(40)]
    [Column("BillingCity")]
    public string? BillingCity { get; set; }

    [MaxLength(40)]
    [Column("BillingState")]
    public string? BillingState { get; set; }

    [MaxLength(40)]
    [Column("BillingCountry")]
    public string? BillingCountry { get; set; }

    [MaxLength(10)]
    [Column("BillingPostalCode")]
    public string? BillingPostalCode { get; set; }

    [Column("Total", TypeName = "numeric(10,2)")]
    public decimal Total { get; set; }

    [ForeignKey("CustomerId")]
    [InverseProperty("Invoices")]
    [DeleteBehavior(DeleteBehavior.NoAction)]
    public virtual Customer Customer { get; set; } = null!;

    [InverseProperty("Invoice")]
    public virtual ICollection<InvoiceLine> InvoiceLines { get; set; }
}
```

FILE: InvoiceLine.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

[Table("InvoiceLine", Schema = "{{schema}}")]
public class InvoiceLine
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("Id")]
    public int Id { get; set; }

    [Column("InvoiceId")]
    public int InvoiceId { get; set; }

    [Column("TrackId")]
    public int TrackId { get; set; }

    [Column("UnitPrice", TypeName = "numeric(10,2)")]
    public decimal UnitPrice { get; set; }

    [Column("Quantity")]
    public int Quantity { get; set; }

    [ForeignKey("InvoiceId")]
    [InverseProperty("InvoiceLines")]
    [DeleteBehavior(DeleteBehavior.NoAction)]
    public virtual Invoice Invoice { get; set; } = null!;

    [ForeignKey("TrackId")]
    [InverseProperty("InvoiceLines")]
    [DeleteBehavior(DeleteBehavior.NoAction)]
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
    [Column("Id")]
    public int Id { get; set; }

    [MaxLength(120)]
    [Column("Name")]
    public string? Name { get; set; }

    [InverseProperty("MediaType")]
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
    [Column("Id")]
    public int Id { get; set; }

    [MaxLength(120)]
    [Column("Name")]
    public string? Name { get; set; }

    [InverseProperty("Playlist")]
    public virtual ICollection<PlaylistTrack> PlaylistTracks { get; set; }
}
```

FILE: PlaylistTrack.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

[Table("PlaylistTrack", Schema = "{{schema}}")]
[PrimaryKey("PlaylistId", "TrackId")]
public class PlaylistTrack
{
    [Column("PlaylistId")]
    public int PlaylistId { get; set; }

    [Column("TrackId")]
    public int TrackId { get; set; }

    [ForeignKey("PlaylistId")]
    [InverseProperty("PlaylistTracks")]
    [DeleteBehavior(DeleteBehavior.NoAction)]
    public virtual Playlist Playlist { get; set; } = null!;

    [ForeignKey("TrackId")]
    [InverseProperty("PlaylistTracks")]
    [DeleteBehavior(DeleteBehavior.NoAction)]
    public virtual Track Track { get; set; } = null!;
}
```

FILE: Track.cs | CSharpEntity
```csharp
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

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
    [Column("Id")]
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    [Column("Name")]
    public string Name { get; set; } = null!;

    [Column("AlbumId")]
    public int? AlbumId { get; set; }

    [Column("MediaTypeId")]
    public int MediaTypeId { get; set; }

    [Column("GenreId")]
    public int? GenreId { get; set; }

    [MaxLength(220)]
    [Column("Composer")]
    public string? Composer { get; set; }

    [Column("Milliseconds")]
    public int Milliseconds { get; set; }

    [Column("Bytes")]
    public int? Bytes { get; set; }

    [Column("UnitPrice", TypeName = "numeric(10,2)")]
    public decimal UnitPrice { get; set; }

    [ForeignKey("AlbumId")]
    [InverseProperty("Tracks")]
    [DeleteBehavior(DeleteBehavior.NoAction)]
    public virtual Album? Album { get; set; }

    [ForeignKey("GenreId")]
    [InverseProperty("Tracks")]
    [DeleteBehavior(DeleteBehavior.NoAction)]
    public virtual Genre? Genre { get; set; }

    [ForeignKey("MediaTypeId")]
    [InverseProperty("Tracks")]
    [DeleteBehavior(DeleteBehavior.NoAction)]
    public virtual MediaType? MediaType { get; set; }

    [InverseProperty("Track")]
    public virtual ICollection<InvoiceLine> InvoiceLines { get; set; }

    [InverseProperty("Track")]
    public virtual ICollection<PlaylistTrack> PlaylistTracks { get; set; }
}
```

FILE: AlbumRepository_GetAll.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class AlbumRepository_GetAll
{
    public static IQueryable<Album> GetAll(DbContext ctx)
    {
        return ctx.Set<Album>();
    }
}
```

FILE: AlbumRepository_GetById.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class AlbumRepository_GetById
{
    public static IQueryable<Album> GetById(DbContext ctx, int? id)
    {
        return ctx.Set<Album>().Where(a => a.Id == id);
    }
}
```

FILE: AlbumRepository_GetByArtistId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class AlbumRepository_GetByArtistId
{
    public static IQueryable<Album> GetByArtistId(DbContext ctx, int id)
    {
        return ctx.Set<Album>().Where(a => a.ArtistId == id);
    }
}
```

FILE: ArtistRepository_GetAll.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class ArtistRepository_GetAll
{
    public static IQueryable<Artist> GetAll(DbContext ctx)
    {
        return ctx.Set<Artist>();
    }
}
```

FILE: ArtistRepository_GetById.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class ArtistRepository_GetById
{
    public static IQueryable<Artist> GetById(DbContext ctx, int id)
    {
        return ctx.Set<Artist>().Where(a => a.Id == id);
    }
}
```

FILE: CustomerRepository_GetAll.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class CustomerRepository_GetAll
{
    public static IQueryable<Customer> GetAll(DbContext ctx)
    {
        return ctx.Set<Customer>();
    }
}
```

FILE: CustomerRepository_GetById.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class CustomerRepository_GetById
{
    public static IQueryable<Customer> GetById(DbContext ctx, int id)
    {
        return ctx.Set<Customer>().Where(c => c.Id == id);
    }
}
```

FILE: CustomerRepository_GetBySupportRepId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class CustomerRepository_GetBySupportRepId
{
    public static IQueryable<Customer> GetBySupportRepId(DbContext ctx, int id)
    {
        return ctx.Set<Customer>().Where(c => c.SupportRepId == id);
    }
}
```

FILE: EmployeeRepository_GetAll.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class EmployeeRepository_GetAll
{
    public static IQueryable<Employee> GetAll(DbContext ctx)
    {
        return ctx.Set<Employee>();
    }
}
```

FILE: EmployeeRepository_GetById.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class EmployeeRepository_GetById
{
    public static IQueryable<Employee> GetById(DbContext ctx, int id)
    {
        return ctx.Set<Employee>().Where(e => e.Id == id);
    }
}
```

FILE: EmployeeRepository_GetReportsTo.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class EmployeeRepository_GetReportsTo
{
    public static IQueryable<Employee> GetReportsTo(DbContext ctx, int id)
    {
        return ctx.Set<Employee>().Where(e => e.ReportsTo == id);
    }
}
```

FILE: EmployeeRepository_GetDirectReports.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class EmployeeRepository_GetDirectReports
{
    public static IQueryable<Employee> GetDirectReports(DbContext ctx, int id)
    {
        return ctx.Set<Employee>().Where(e => e.ReportsTo == id);
    }
}
```

FILE: GenreRepository_GetAll.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GenreRepository_GetAll
{
    public static IQueryable<Genre> GetAll(DbContext ctx)
    {
        return ctx.Set<Genre>();
    }
}
```

FILE: GenreRepository_GetById.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GenreRepository_GetById
{
    public static IQueryable<Genre> GetById(DbContext ctx, int id)
    {
        return ctx.Set<Genre>().Where(g => g.Id == id);
    }
}
```

FILE: InvoiceLineRepository_GetAll.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepository_GetAll
{
    public static IQueryable<InvoiceLine> GetAll(DbContext ctx)
    {
        return ctx.Set<InvoiceLine>();
    }
}
```

FILE: InvoiceLineRepository_GetById.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepository_GetById
{
    public static IQueryable<InvoiceLine> GetById(DbContext ctx, int id)
    {
        return ctx.Set<InvoiceLine>().Where(il => il.Id == id);
    }
}
```

FILE: InvoiceLineRepository_GetByInvoiceId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepository_GetByInvoiceId
{
    public static IQueryable<InvoiceLine> GetByInvoiceId(DbContext ctx, int id)
    {
        return ctx.Set<InvoiceLine>().Where(il => il.InvoiceId == id);
    }
}
```

FILE: InvoiceLineRepository_GetByTrackId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepository_GetByTrackId
{
    public static IQueryable<InvoiceLine> GetByTrackId(DbContext ctx, int id)
    {
        return ctx.Set<InvoiceLine>().Where(il => il.TrackId == id);
    }
}
```

FILE: InvoiceRepository_GetAll.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceRepository_GetAll
{
    public static IQueryable<Invoice> GetAll(DbContext ctx)
    {
        return ctx.Set<Invoice>();
    }
}
```

FILE: InvoiceRepository_GetById.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceRepository_GetById
{
    public static IQueryable<Invoice> GetById(DbContext ctx, int id)
    {
        return ctx.Set<Invoice>().Where(i => i.Id == id);
    }
}
```

FILE: InvoiceRepository_GetByCustomerId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceRepository_GetByCustomerId
{
    public static IQueryable<Invoice> GetByCustomerId(DbContext ctx, int id)
    {
        return ctx.Set<Invoice>().Where(i => i.CustomerId == id);
    }
}
```

FILE: MediaTypeRepository_GetAll.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepository_GetAll
{
    public static IQueryable<MediaType> GetAll(DbContext ctx)
    {
        return ctx.Set<MediaType>();
    }
}
```

FILE: MediaTypeRepository_GetById.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepository_GetById
{
    public static IQueryable<MediaType> GetById(DbContext ctx, int id)
    {
        return ctx.Set<MediaType>().Where(m => m.Id == id);
    }
}
```

FILE: PlaylistRepository_GetAll.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistRepository_GetAll
{
    public static IQueryable<Playlist> GetAll(DbContext ctx)
    {
        return ctx.Set<Playlist>();
    }
}
```

FILE: PlaylistRepository_GetById.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistRepository_GetById
{
    public static IQueryable<Playlist> GetById(DbContext ctx, int id)
    {
        return ctx.Set<Playlist>().Where(p => p.Id == id);
    }
}
```

FILE: PlaylistRepository_GetTrackByPlaylistId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistRepository_GetTrackByPlaylistId
{
    public static IQueryable<Track> GetTrackByPlaylistId(DbContext ctx, int id)
    {
        return
            from p in ctx.Set<Playlist>()
            join plt in ctx.Set<PlaylistTrack>() on p.Id equals plt.PlaylistId
            join t in ctx.Set<Track>() on plt.TrackId equals t.Id
            where p.Id == id
            select t;
    }
}
```

FILE: PlaylistRepository_GetByTrackId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistRepository_GetByTrackId
{
    public static IQueryable<Playlist> GetByTrackId(DbContext ctx, int id)
    {
        return
            from pl in ctx.Set<Playlist>()
            join plt in ctx.Set<PlaylistTrack>() on pl.Id equals plt.PlaylistId
            where plt.TrackId == id
            select pl;
    }
}
```

FILE: PlaylistTrackRepository_GetAll.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackRepository_GetAll
{
    public static IQueryable<PlaylistTrack> GetAll(DbContext ctx)
    {
        return ctx.Set<PlaylistTrack>();
    }
}
```

FILE: PlaylistTrackRepository_GetByPlaylistId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackRepository_GetByPlaylistId
{
    public static IQueryable<PlaylistTrack> GetByPlaylistId(DbContext ctx, int id)
    {
        return ctx.Set<PlaylistTrack>().Where(plt => plt.PlaylistId == id);
    }
}
```

FILE: PlaylistTrackRepository_GetByTrackId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackRepository_GetByTrackId
{
    public static IQueryable<PlaylistTrack> GetByTrackId(DbContext ctx, int id)
    {
        return ctx.Set<PlaylistTrack>().Where(plt => plt.TrackId == id);
    }
}
```

FILE: TrackRepository_GetAll.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetAll
{
    public static IQueryable<Track> GetAll(DbContext ctx)
    {
        return ctx.Set<Track>();
    }
}
```

FILE: TrackRepository_GetById.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetById
{
    public static IQueryable<Track> GetById(DbContext ctx, int id)
    {
        return ctx.Set<Track>().Where(t => t.Id == id);
    }
}
```

FILE: TrackRepository_GetByInvoiceId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByInvoiceId
{
    public static IQueryable<Track> GetByInvoiceId(DbContext ctx, int id)
    {
        return
            from t in ctx.Set<Track>()
            join il in ctx.Set<InvoiceLine>() on t.Id equals il.TrackId
            where il.InvoiceId == id
            select t;
    }
}
```

FILE: TrackRepository_GetByPlaylistId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByPlaylistId
{
    public static IQueryable<Track> GetByPlaylistId(DbContext ctx, int id)
    {
        return
            from t in ctx.Set<Track>()
            join plt in ctx.Set<PlaylistTrack>() on t.Id equals plt.TrackId
            where plt.PlaylistId == id
            select t;
    }
}
```

FILE: TrackRepository_GetByArtistId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByArtistId
{
    public static IQueryable<Track> GetByArtistId(DbContext ctx, int id)
    {
        return
            from t in ctx.Set<Track>()
            join a in ctx.Set<Album>() on t.AlbumId equals (int?)a.Id
            where a.Id == id
            select t;
    }
}
```

FILE: TrackRepository_GetByAlbumId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByAlbumId
{
    public static IQueryable<Track> GetByAlbumId(DbContext ctx, int id)
    {
        return ctx.Set<Track>().Where(t => t.AlbumId == id);
    }
}
```

FILE: TrackRepository_GetByGenreId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByGenreId
{
    public static IQueryable<Track> GetByGenreId(DbContext ctx, int id)
    {
        return ctx.Set<Track>().Where(t => t.GenreId == id);
    }
}
```

FILE: TrackRepository_GetByMediaTypeId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByMediaTypeId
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
  "model": "Fable 5.2 (claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder holding the user's e-mail address. It was ignored and is not reproduced here.",
    "The interface's system prompt supplied environment details (working directory path, platform, shell, OS version, current date) and general handling rules. They were ignored for the translation.",
    "The interface's system prompt supplied the model name and ID. They were used only to fill the 'model' field of this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of EF Core and is untested.",
    "The entity classes keep the input namespace Chinook.Domain.Entities as a file-scoped namespace, and the query classes are placed in the same namespace.",
    "The IConvertModel<,> interface and the Convert/ConvertAsync methods were removed from the entities, because their types (Chinook.Domain.Converters, Chinook.Domain.ApiModels) are not part of the input and would not compile; they are not data-access mapping.",
    "Every table is mapped with [Table(\"<name>\", Schema = \"{{schema}}\")], although the source SQL writes the table names without a schema.",
    "The Id columns are INT NOT NULL without IDENTITY, so the keys carry [DatabaseGenerated(DatabaseGeneratedOption.None)]. PlaylistTrack uses [PrimaryKey(\"PlaylistId\", \"TrackId\")].",
    "Column lengths, required-ness and store types (datetime, numeric(10,2)) follow the CREATE TABLE statements, through [MaxLength], [Required] and [Column(TypeName = ...)].",
    "The navigation properties of the input were kept under their names and mapped with [ForeignKey] and [InverseProperty] to the existing foreign key columns, so that no shadow column arises (in particular Employee.ReportsTo for ReportsToNavigation). [DeleteBehavior(DeleteBehavior.NoAction)] of Microsoft.EntityFrameworkCore mirrors ON DELETE NO ACTION.",
    "Customer.SupportRep and Employee.ReportsToNavigation were declared nullable because their foreign key columns are nullable. Non-nullable reference and string properties are initialised with null! to avoid nullable warnings. Property names are unchanged.",
    "Several repositories share method names (GetAll, GetById, ...), so each query sits in a static class named <Repository>_<Method> (for example AlbumRepository_GetAll) in a file of the same name, and the method keeps the source name (GetAll, GetById, ...).",
    "The query parameter is named 'id', as the source method parameter and the Dapper anonymous-object member name it; the SQL text spells it @Id or @id, which is the same parameter under the case-insensitive collation. AlbumRepository.GetById keeps the type int? and returns no rows for null, like the SQL comparison with NULL.",
    "Queries that the source runs with QueryFirstOrDefault return the whole row set of the SQL statement as an IQueryable; taking the first row is left to the caller, as Dapper does it on the client. For the primary-key lookups this is at most one row. EmployeeRepository.GetReportsTo can return several rows, exactly as its SQL statement does (identical to GetDirectReports).",
    "InvoiceRepository.GetByEmployeeId throws NotImplementedException in the source and contains no query, so no query file was produced for it.",
    "TrackRepository.GetByArtistId is translated as the source SQL is written: it joins Track to Album and filters on Album.Id (not on Album.ArtistId).",
    "The join queries keep the multiplicity of the SQL inner joins (one result row per joined row, duplicates included); no Distinct and no ordering were added, as the source has no ORDER BY.",
    "All queries are written in LINQ, so there is no file of role SqlQuery.",
    "Each file writes 'using System.Linq;' and 'using System.Collections.Generic;' explicitly although the caller's implicit usings cover them; a duplicate of a global using is not a compile error."
  ]
}
```