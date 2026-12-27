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

    [Required]
    public string Title { get; set; } = null!;

    public int ArtistId { get; set; }

    [ForeignKey("ArtistId")]
    [InverseProperty("Albums")]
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
    public int Id { get; set; }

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

    [Required]
    public string FirstName { get; set; } = null!;

    [Required]
    public string LastName { get; set; } = null!;

    public string? Company { get; set; }

    public string? Address { get; set; }

    public string? City { get; set; }

    public string? State { get; set; }

    public string? Country { get; set; }

    public string? PostalCode { get; set; }

    public string? Phone { get; set; }

    public string? Fax { get; set; }

    [Required]
    public string Email { get; set; } = null!;

    public int? SupportRepId { get; set; }

    [ForeignKey("SupportRepId")]
    [InverseProperty("Customers")]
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

    [Required]
    public string LastName { get; set; } = null!;

    [Required]
    public string FirstName { get; set; } = null!;

    public string? Title { get; set; }

    public int? ReportsTo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? BirthDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? HireDate { get; set; }

    public string? Address { get; set; }

    public string? City { get; set; }

    public string? State { get; set; }

    public string? Country { get; set; }

    public string? PostalCode { get; set; }

    public string? Phone { get; set; }

    public string? Fax { get; set; }

    public string? Email { get; set; }

    [ForeignKey("ReportsTo")]
    [InverseProperty("InverseReportsToNavigation")]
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
    public int Id { get; set; }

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

    [Column(TypeName = "datetime")]
    public DateTime InvoiceDate { get; set; }

    public string? BillingAddress { get; set; }

    public string? BillingCity { get; set; }

    public string? BillingState { get; set; }

    public string? BillingCountry { get; set; }

    public string? BillingPostalCode { get; set; }

    [Column(TypeName = "numeric(10,2)")]
    public decimal Total { get; set; }

    [ForeignKey("CustomerId")]
    [InverseProperty("Invoices")]
    public virtual Customer Customer { get; set; } = null!;

    [InverseProperty("Invoice")]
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

    [Column(TypeName = "numeric(10,2)")]
    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }

    [ForeignKey("InvoiceId")]
    [InverseProperty("InvoiceLines")]
    public virtual Invoice Invoice { get; set; } = null!;

    [ForeignKey("TrackId")]
    [InverseProperty("InvoiceLines")]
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
    public int Id { get; set; }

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
    public int PlaylistId { get; set; }

    public int TrackId { get; set; }

    [ForeignKey("PlaylistId")]
    [InverseProperty("PlaylistTracks")]
    public virtual Playlist Playlist { get; set; } = null!;

    [ForeignKey("TrackId")]
    [InverseProperty("PlaylistTracks")]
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

    [Required]
    public string Name { get; set; } = null!;

    public int? AlbumId { get; set; }

    public int MediaTypeId { get; set; }

    public int? GenreId { get; set; }

    public string? Composer { get; set; }

    public int Milliseconds { get; set; }

    public int? Bytes { get; set; }

    [Column(TypeName = "numeric(10,2)")]
    public decimal UnitPrice { get; set; }

    [ForeignKey("AlbumId")]
    [InverseProperty("Tracks")]
    public virtual Album? Album { get; set; }

    [ForeignKey("GenreId")]
    [InverseProperty("Tracks")]
    public virtual Genre? Genre { get; set; }

    [ForeignKey("MediaTypeId")]
    [InverseProperty("Tracks")]
    public virtual MediaType? MediaType { get; set; }

    [InverseProperty("Track")]
    public virtual ICollection<InvoiceLine> InvoiceLines { get; set; }

    [InverseProperty("Track")]
    public virtual ICollection<PlaylistTrack> PlaylistTracks { get; set; }
}
```

FILE: AlbumRepository.GetAll.cs | CSharpQuery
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

FILE: AlbumRepository.GetById.cs | CSharpQuery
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

FILE: AlbumRepository.GetByArtistId.cs | CSharpQuery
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

FILE: ArtistRepository.GetAll.cs | CSharpQuery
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

FILE: ArtistRepository.GetById.cs | CSharpQuery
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

FILE: CustomerRepository.GetAll.cs | CSharpQuery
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

FILE: CustomerRepository.GetById.cs | CSharpQuery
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

FILE: CustomerRepository.GetBySupportRepId.cs | CSharpQuery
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

FILE: EmployeeRepository.GetAll.cs | CSharpQuery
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

FILE: EmployeeRepository.GetById.cs | CSharpQuery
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

FILE: EmployeeRepository.GetReportsTo.cs | CSharpQuery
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

FILE: EmployeeRepository.GetDirectReports.cs | CSharpQuery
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

FILE: GenreRepository.GetAll.cs | CSharpQuery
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

FILE: GenreRepository.GetById.cs | CSharpQuery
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

FILE: InvoiceLineRepository.GetAll.cs | CSharpQuery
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

FILE: InvoiceLineRepository.GetById.cs | CSharpQuery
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

FILE: InvoiceLineRepository.GetByInvoiceId.cs | CSharpQuery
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

FILE: InvoiceLineRepository.GetByTrackId.cs | CSharpQuery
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

FILE: InvoiceRepository.GetAll.cs | CSharpQuery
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

FILE: InvoiceRepository.GetById.cs | CSharpQuery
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

FILE: InvoiceRepository.GetByCustomerId.cs | CSharpQuery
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

FILE: MediaTypeRepository.GetAll.cs | CSharpQuery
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

FILE: MediaTypeRepository.GetById.cs | CSharpQuery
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

FILE: PlaylistRepository.GetAll.cs | CSharpQuery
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

FILE: PlaylistRepository.GetById.cs | CSharpQuery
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

FILE: PlaylistRepository.GetTrackByPlaylistId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistRepository_GetTrackByPlaylistId
{
    public static IQueryable<Track> GetTrackByPlaylistId(DbContext ctx, int id)
    {
        return from p in ctx.Set<Playlist>()
               join pt in ctx.Set<PlaylistTrack>() on p.Id equals pt.PlaylistId
               join t in ctx.Set<Track>() on pt.TrackId equals t.Id
               where p.Id == id
               select t;
    }
}
```

FILE: PlaylistRepository.GetByTrackId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistRepository_GetByTrackId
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

FILE: PlaylistTrackRepository.GetAll.cs | CSharpQuery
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

FILE: PlaylistTrackRepository.GetByPlaylistId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackRepository_GetByPlaylistId
{
    public static IQueryable<PlaylistTrack> GetByPlaylistId(DbContext ctx, int id)
    {
        return ctx.Set<PlaylistTrack>().Where(pt => pt.PlaylistId == id);
    }
}
```

FILE: PlaylistTrackRepository.GetByTrackId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackRepository_GetByTrackId
{
    public static IQueryable<PlaylistTrack> GetByTrackId(DbContext ctx, int id)
    {
        return ctx.Set<PlaylistTrack>().Where(pt => pt.TrackId == id);
    }
}
```

FILE: TrackRepository.GetAll.cs | CSharpQuery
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

FILE: TrackRepository.GetById.cs | CSharpQuery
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

FILE: TrackRepository.GetByInvoiceId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByInvoiceId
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

FILE: TrackRepository.GetByPlaylistId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByPlaylistId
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

FILE: TrackRepository.GetByArtistId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByArtistId
{
    public static IQueryable<Track> GetByArtistId(DbContext ctx, int id)
    {
        return from t in ctx.Set<Track>()
               join a in ctx.Set<Album>() on t.AlbumId equals (int?)a.Id
               where a.Id == id
               select t;
    }
}
```

FILE: TrackRepository.GetByAlbumId.cs | CSharpQuery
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

FILE: TrackRepository.GetByGenreId.cs | CSharpQuery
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

FILE: TrackRepository.GetByMediaTypeId.cs | CSharpQuery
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
  "model": "Fable 5.2 (claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached an automatic context note with the user's account e-mail address; it was ignored and is not used or repeated anywhere in the translation.",
    "The interface supplied a system prompt with environment details (working directory, platform, shell, OS version, current date, model identity); only the model identity was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from the message and from prior knowledge of Dapper and EF Core only.",
    "Table names are taken from the SQL texts (Album, Artist, Customer, Employee, Genre, Invoice, InvoiceLine, MediaType, Playlist, PlaylistTrack, Track), each in schema {{schema}}; column names equal the property names, as Dapper maps them by name.",
    "The entities keep the namespace Chinook.Domain.Entities, file-scoped; the query classes are in the same namespace.",
    "IConvertModel<,>, the Convert/ConvertAsync methods and the ApiModel types were removed from the entities, because their definitions are not part of the input and they are not data access; the caller could not compile them.",
    "Navigation properties are kept and mapped as relationships with [ForeignKey]/[InverseProperty]. Employee.ReportsToNavigation is bound to the existing column ReportsTo so that EF Core creates no shadow foreign-key column.",
    "Customer.SupportRep and Employee.ReportsToNavigation were changed to nullable reference types, because their foreign keys (SupportRepId, ReportsTo) are nullable and a non-nullable navigation would make EF Core treat the relationship as required. Other non-nullable navigations and strings are initialised with null! only to satisfy nullable reference types.",
    "Column nullability follows the input: non-nullable string properties (Album.Title, Customer.FirstName/LastName/Email, Employee.LastName/FirstName, Track.Name) are marked [Required]; it is assumed these columns hold no NULL.",
    "PlaylistTrack is assumed to have the composite primary key (PlaylistId, TrackId), as in the Chinook schema; every other table has the primary key Id.",
    "Decimal columns (Invoice.Total, InvoiceLine.UnitPrice, Track.UnitPrice) are annotated as numeric(10,2) and DateTime columns (Invoice.InvoiceDate, Employee.BirthDate, Employee.HireDate) as datetime, as in the Chinook schema. This is an assumption about the existing tables; it does not change the rows read.",
    "Each query method keeps the name of its repository method. Because several repositories share method names and each file must hold one static class with one method, the classes are named <Repository>_<Method> and the files <Repository>.<Method>.cs.",
    "The query parameter is named id (the member name of the Dapper anonymous object and of the source method), although most SQL texts write @Id; its type is int, and int? for AlbumRepository.GetById as in the source.",
    "Queries run with QueryFirstOrDefault (GetById in every repository, EmployeeRepository.GetReportsTo) are translated as the full filtered query without TOP/Take: Dapper sends the same SQL and only reads the first row on the client. For the Id lookups this is at most one row; EmployeeRepository.GetReportsTo can return several rows, and the caller takes the first to reproduce Dapper's single result, which has no defined order in the source either.",
    "InvoiceRepository.GetByEmployeeId only throws NotImplementedException and contains no query, so no query file was produced for it.",
    "TrackRepository.GetByArtistId is translated as written: it joins Album and filters on Album.Id = @Id (not on ArtistId), so the source behaviour is preserved.",
    "Join queries are written as explicit LINQ inner joins without Distinct, so duplicate rows are returned exactly as the source SQL returns them; PlaylistRepository.GetTrackByPlaylistId keeps the join to Playlist.",
    "PlaylistRepository.GetByTrackId selects PL.Id and PL.Name, which are all mapped columns of Playlist, so it returns IQueryable<Playlist>.",
    "All queries are written in LINQ; no FromSqlRaw/SqlQueryRaw is used, so there is no SqlQuery file.",
    "Queries are left as tracking queries, as the caller's context configures them; with tracking, EF Core may fix up navigations between entities loaded in the same context (for example Employee.ReportsToNavigation in EmployeeRepository.GetAll), which does not change the rows or their column values."
  ]
}
```