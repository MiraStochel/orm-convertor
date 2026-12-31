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

    [ForeignKey(nameof(ArtistId))]
    [InverseProperty(nameof(Artist.Albums))]
    public virtual Artist Artist { get; set; } = null!;

    [InverseProperty(nameof(Track.Album))]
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

    [InverseProperty(nameof(Album.Artist))]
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
    public virtual Employee SupportRep { get; set; } = null!;

    [InverseProperty(nameof(Invoice.Customer))]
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
    [InverseProperty(nameof(Employee.InverseReportsToNavigation))]
    public virtual Employee ReportsToNavigation { get; set; } = null!;

    [InverseProperty(nameof(Customer.SupportRep))]
    public virtual ICollection<Customer> Customers { get; set; }

    [InverseProperty(nameof(Employee.ReportsToNavigation))]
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

    [InverseProperty(nameof(Track.Genre))]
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
    public int Id { get; set; }

    public int InvoiceId { get; set; }

    public int TrackId { get; set; }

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

    [InverseProperty(nameof(Track.MediaType))]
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
    public int PlaylistId { get; set; }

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
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class AlbumRepository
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

public static partial class AlbumRepository
{
    public static IQueryable<Album> GetById(DbContext ctx, int? id)
    {
        return ctx.Set<Album>().Where(album => album.Id == id);
    }
}
```

FILE: AlbumRepository_GetByArtistId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class AlbumRepository
{
    public static IQueryable<Album> GetByArtistId(DbContext ctx, int id)
    {
        return ctx.Set<Album>().Where(album => album.ArtistId == id);
    }
}
```

FILE: ArtistRepository_GetAll.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class ArtistRepository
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

public static partial class ArtistRepository
{
    public static IQueryable<Artist> GetById(DbContext ctx, int id)
    {
        return ctx.Set<Artist>().Where(artist => artist.Id == id);
    }
}
```

FILE: CustomerRepository_GetAll.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class CustomerRepository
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

public static partial class CustomerRepository
{
    public static IQueryable<Customer> GetById(DbContext ctx, int id)
    {
        return ctx.Set<Customer>().Where(customer => customer.Id == id);
    }
}
```

FILE: CustomerRepository_GetBySupportRepId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class CustomerRepository
{
    public static IQueryable<Customer> GetBySupportRepId(DbContext ctx, int id)
    {
        return ctx.Set<Customer>().Where(customer => customer.SupportRepId == id);
    }
}
```

FILE: EmployeeRepository_GetAll.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class EmployeeRepository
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

public static partial class EmployeeRepository
{
    public static IQueryable<Employee> GetById(DbContext ctx, int id)
    {
        return ctx.Set<Employee>().Where(employee => employee.Id == id);
    }
}
```

FILE: EmployeeRepository_GetReportsTo.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class EmployeeRepository
{
    public static IQueryable<Employee> GetReportsTo(DbContext ctx, int id)
    {
        return ctx.Set<Employee>().Where(employee => employee.ReportsTo == id);
    }
}
```

FILE: EmployeeRepository_GetDirectReports.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class EmployeeRepository
{
    public static IQueryable<Employee> GetDirectReports(DbContext ctx, int id)
    {
        return ctx.Set<Employee>().Where(employee => employee.ReportsTo == id);
    }
}
```

FILE: GenreRepository_GetAll.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class GenreRepository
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

public static partial class GenreRepository
{
    public static IQueryable<Genre> GetById(DbContext ctx, int id)
    {
        return ctx.Set<Genre>().Where(genre => genre.Id == id);
    }
}
```

FILE: InvoiceLineRepository_GetAll.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class InvoiceLineRepository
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

public static partial class InvoiceLineRepository
{
    public static IQueryable<InvoiceLine> GetById(DbContext ctx, int id)
    {
        return ctx.Set<InvoiceLine>().Where(invoiceLine => invoiceLine.Id == id);
    }
}
```

FILE: InvoiceLineRepository_GetByInvoiceId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class InvoiceLineRepository
{
    public static IQueryable<InvoiceLine> GetByInvoiceId(DbContext ctx, int id)
    {
        return ctx.Set<InvoiceLine>().Where(invoiceLine => invoiceLine.InvoiceId == id);
    }
}
```

FILE: InvoiceLineRepository_GetByTrackId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class InvoiceLineRepository
{
    public static IQueryable<InvoiceLine> GetByTrackId(DbContext ctx, int id)
    {
        return ctx.Set<InvoiceLine>().Where(invoiceLine => invoiceLine.TrackId == id);
    }
}
```

FILE: InvoiceRepository_GetAll.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class InvoiceRepository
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

public static partial class InvoiceRepository
{
    public static IQueryable<Invoice> GetById(DbContext ctx, int id)
    {
        return ctx.Set<Invoice>().Where(invoice => invoice.Id == id);
    }
}
```

FILE: InvoiceRepository_GetByCustomerId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class InvoiceRepository
{
    public static IQueryable<Invoice> GetByCustomerId(DbContext ctx, int id)
    {
        return ctx.Set<Invoice>().Where(invoice => invoice.CustomerId == id);
    }
}
```

FILE: InvoiceRepository_GetByEmployeeId.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class InvoiceRepository
{
    public static IQueryable<Invoice> GetByEmployeeId(DbContext ctx, int id)
    {
        throw new NotImplementedException();
    }
}
```

FILE: MediaTypeRepository_GetAll.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class MediaTypeRepository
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

public static partial class MediaTypeRepository
{
    public static IQueryable<MediaType> GetById(DbContext ctx, int id)
    {
        return ctx.Set<MediaType>().Where(mediaType => mediaType.Id == id);
    }
}
```

FILE: PlaylistRepository_GetAll.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class PlaylistRepository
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

public static partial class PlaylistRepository
{
    public static IQueryable<Playlist> GetById(DbContext ctx, int id)
    {
        return ctx.Set<Playlist>().Where(playlist => playlist.Id == id);
    }
}
```

FILE: PlaylistRepository_GetTrackByPlaylistId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class PlaylistRepository
{
    public static IQueryable<Track> GetTrackByPlaylistId(DbContext ctx, int id)
    {
        return
            from playlist in ctx.Set<Playlist>()
            join playlistTrack in ctx.Set<PlaylistTrack>()
                on playlist.Id equals playlistTrack.PlaylistId
            join track in ctx.Set<Track>()
                on playlistTrack.TrackId equals track.Id
            where playlist.Id == id
            select track;
    }
}
```

FILE: PlaylistRepository_GetByTrackId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class PlaylistRepository
{
    public static IQueryable<Playlist> GetByTrackId(DbContext ctx, int id)
    {
        return
            from playlist in ctx.Set<Playlist>()
            join playlistTrack in ctx.Set<PlaylistTrack>()
                on playlist.Id equals playlistTrack.PlaylistId
            where playlistTrack.TrackId == id
            select playlist;
    }
}
```

FILE: PlaylistTrackRepository_GetAll.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class PlaylistTrackRepository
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

public static partial class PlaylistTrackRepository
{
    public static IQueryable<PlaylistTrack> GetByPlaylistId(DbContext ctx, int id)
    {
        return ctx.Set<PlaylistTrack>().Where(playlistTrack => playlistTrack.PlaylistId == id);
    }
}
```

FILE: PlaylistTrackRepository_GetByTrackId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class PlaylistTrackRepository
{
    public static IQueryable<PlaylistTrack> GetByTrackId(DbContext ctx, int id)
    {
        return ctx.Set<PlaylistTrack>().Where(playlistTrack => playlistTrack.TrackId == id);
    }
}
```

FILE: TrackRepository_GetAll.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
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

public static partial class TrackRepository
{
    public static IQueryable<Track> GetById(DbContext ctx, int id)
    {
        return ctx.Set<Track>().Where(track => track.Id == id);
    }
}
```

FILE: TrackRepository_GetByInvoiceId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQueryable<Track> GetByInvoiceId(DbContext ctx, int id)
    {
        return
            from track in ctx.Set<Track>()
            join invoiceLine in ctx.Set<InvoiceLine>()
                on track.Id equals invoiceLine.TrackId
            where invoiceLine.InvoiceId == id
            select track;
    }
}
```

FILE: TrackRepository_GetByPlaylistId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQueryable<Track> GetByPlaylistId(DbContext ctx, int id)
    {
        return
            from track in ctx.Set<Track>()
            join playlistTrack in ctx.Set<PlaylistTrack>()
                on track.Id equals playlistTrack.TrackId
            where playlistTrack.PlaylistId == id
            select track;
    }
}
```

FILE: TrackRepository_GetByArtistId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQueryable<Track> GetByArtistId(DbContext ctx, int id)
    {
        return
            from track in ctx.Set<Track>()
            join album in ctx.Set<Album>()
                on track.AlbumId equals (int?)album.Id
            where album.Id == id
            select track;
    }
}
```

FILE: TrackRepository_GetByAlbumId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQueryable<Track> GetByAlbumId(DbContext ctx, int id)
    {
        return ctx.Set<Track>().Where(track => track.AlbumId == id);
    }
}
```

FILE: TrackRepository_GetByGenreId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQueryable<Track> GetByGenreId(DbContext ctx, int id)
    {
        return ctx.Set<Track>().Where(track => track.GenreId == id);
    }
}
```

FILE: TrackRepository_GetByMediaTypeId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQueryable<Track> GetByMediaTypeId(DbContext ctx, int id)
    {
        return ctx.Set<Track>().Where(track => track.MediaTypeId == id);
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
    "Repository classes are represented by partial public static query classes with the original repository class names, in the entity namespace, with one query file per query method; this preserves the original class and method names while satisfying the required query-file shape.",
    "Methods that originally used QueryFirstOrDefault return the corresponding filtered IQueryable; the caller applies the terminal single-row operation, preserving the same database rows.",
    "GetByEmployeeId in InvoiceRepository originally throws NotImplementedException and is translated to throw the same exception synchronously, with the required IQueryable return type.",
    "Joins in the original SQL are reproduced with LINQ joins, including the TrackRepository.GetByArtistId query, whose SQL filters on Album.Id rather than Album.ArtistId; this preserves the source query semantics.",
    "PlaylistTrack has the composite primary key (PlaylistId, TrackId), inferred from its two key properties and original table usage.",
    "Single-column Id properties are primary keys by convention and are also marked with [Key]; relationships and foreign keys are inferred from the original properties and made explicit with [ForeignKey] and [InverseProperty].",
    "No raw SQL query files are needed because every translated query is expressed with LINQ against the mapped entity sets."
  ]
}
```