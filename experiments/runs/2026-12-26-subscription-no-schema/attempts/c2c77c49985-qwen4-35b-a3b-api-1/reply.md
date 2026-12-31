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

    public virtual Employee ReportsToNavigation { get; set; } = null!;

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

    public decimal Total { get; set; }

    public virtual Customer Customer { get; set; } = null!;

    public virtual ICollection<InvoiceLine> InvoiceLines { get; set; }
}
```

FILE: InvoiceLine.cs | CSharpEntity

```csharp
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Chinook.Domain.Entities;

[Table("InvoiceLine", Schema = "{{schema}}")]
public class InvoiceLine
{
    public InvoiceLine()
    {
        InvoiceLines = null;
    }

    [Key]
    public int Id { get; set; }

    public int InvoiceId { get; set; }

    public int TrackId { get; set; }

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
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Chinook.Domain.Entities;

[Table("PlaylistTrack", Schema = "{{schema}}")]
public class PlaylistTrack
{
    [Key]
    public int PlaylistId { get; set; }

    [Key]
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
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class AlbumGetAll
{
    public static IQueryable<Album> GetAll(DbContext ctx) => ctx.Set<Album>();
}
```

FILE: AlbumGetById.cs | CSharpQuery

```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class AlbumGetById
{
    public static IQueryable<Album> GetById(DbContext ctx, int? id) =>
        ctx.Set<Album>().Where(album => album.Id == id);
}
```

FILE: AlbumGetByArtistId.cs | CSharpQuery

```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class AlbumGetByArtistId
{
    public static IQueryable<Album> GetByArtistId(DbContext ctx, int id) =>
        ctx.Set<Album>().Where(album => album.ArtistId == id);
}
```

FILE: ArtistGetAll.cs | CSharpQuery

```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class ArtistGetAll
{
    public static IQueryable<Artist> GetAll(DbContext ctx) => ctx.Set<Artist>();
}
```

FILE: ArtistGetById.cs | CSharpQuery

```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class ArtistGetById
{
    public static IQueryable<Artist> GetById(DbContext ctx, int id) =>
        ctx.Set<Artist>().Where(artist => artist.Id == id);
}
```

FILE: CustomerGetAll.cs | CSharpQuery

```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class CustomerGetAll
{
    public static IQueryable<Customer> GetAll(DbContext ctx) => ctx.Set<Customer>();
}
```

FILE: CustomerGetById.cs | CSharpQuery

```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class CustomerGetById
{
    public static IQueryable<Customer> GetById(DbContext ctx, int id) =>
        ctx.Set<Customer>().Where(customer => customer.Id == id);
}
```

FILE: CustomerGetBySupportRepId.cs | CSharpQuery

```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class CustomerGetBySupportRepId
{
    public static IQueryable<Customer> GetBySupportRepId(DbContext ctx, int id) =>
        ctx.Set<Customer>().Where(customer => customer.SupportRepId == id);
}
```

FILE: EmployeeGetAll.cs | CSharpQuery

```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class EmployeeGetAll
{
    public static IQueryable<Employee> GetAll(DbContext ctx) => ctx.Set<Employee>();
}
```

FILE: EmployeeGetById.cs | CSharpQuery

```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class EmployeeGetById
{
    public static IQueryable<Employee> GetById(DbContext ctx, int id) =>
        ctx.Set<Employee>().Where(employee => employee.Id == id);
}
```

FILE: EmployeeGetReportsTo.cs | CSharpQuery

```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class EmployeeGetReportsTo
{
    public static IQueryable<Employee> GetReportsTo(DbContext ctx, int id) =>
        ctx.Set<Employee>().Where(employee => employee.ReportsTo == id);
}
```

FILE: EmployeeGetDirectReports.cs | CSharpQuery

```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class EmployeeGetDirectReports
{
    public static IQueryable<Employee> GetDirectReports(DbContext ctx, int id) =>
        ctx.Set<Employee>().Where(employee => employee.ReportsTo == id);
}
```

FILE: GenreGetAll.cs | CSharpQuery

```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GenreGetAll
{
    public static IQueryable<Genre> GetAll(DbContext ctx) => ctx.Set<Genre>();
}
```

FILE: GenreGetById.cs | CSharpQuery

```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GenreGetById
{
    public static IQueryable<Genre> GetById(DbContext ctx, int id) =>
        ctx.Set<Genre>().Where(genre => genre.Id == id);
}
```

FILE: InvoiceGetAll.cs | CSharpQuery

```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceGetAll
{
    public static IQueryable<Invoice> GetAll(DbContext ctx) => ctx.Set<Invoice>();
}
```

FILE: InvoiceGetById.cs | CSharpQuery

```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceGetById
{
    public static IQueryable<Invoice> GetById(DbContext ctx, int id) =>
        ctx.Set<Invoice>().Where(invoice => invoice.Id == id);
}
```

FILE: InvoiceGetByCustomerId.cs | CSharpQuery

```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceGetByCustomerId
{
    public static IQueryable<Invoice> GetByCustomerId(DbContext ctx, int id) =>
        ctx.Set<Invoice>().Where(invoice => invoice.CustomerId == id);
}
```

FILE: InvoiceLineGetAll.cs | CSharpQuery

```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetAll
{
    public static IQueryable<InvoiceLine> GetAll(DbContext ctx) => ctx.Set<InvoiceLine>();
}
```

FILE: InvoiceLineGetById.cs | CSharpQuery

```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetById
{
    public static IQueryable<InvoiceLine> GetById(DbContext ctx, int id) =>
        ctx.Set<InvoiceLine>().Where(invoiceLine => invoiceLine.Id == id);
}
```

FILE: InvoiceLineGetByInvoiceId.cs | CSharpQuery

```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetByInvoiceId
{
    public static IQueryable<InvoiceLine> GetByInvoiceId(DbContext ctx, int id) =>
        ctx.Set<InvoiceLine>().Where(invoiceLine => invoiceLine.InvoiceId == id);
}
```

FILE: InvoiceLineGetByTrackId.cs | CSharpQuery

```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetByTrackId
{
    public static IQueryable<InvoiceLine> GetByTrackId(DbContext ctx, int id) =>
        ctx.Set<InvoiceLine>().Where(invoiceLine => invoiceLine.TrackId == id);
}
```

FILE: MediaTypeGetAll.cs | CSharpQuery

```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class MediaTypeGetAll
{
    public static IQueryable<MediaType> GetAll(DbContext ctx) => ctx.Set<MediaType>();
}
```

FILE: MediaTypeGetById.cs | CSharpQuery

```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class MediaTypeGetById
{
    public static IQueryable<MediaType> GetById(DbContext ctx, int id) =>
        ctx.Set<MediaType>().Where(mediaType => mediaType.Id == id);
}
```

FILE: PlaylistGetAll.cs | CSharpQuery

```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistGetAll
{
    public static IQueryable<Playlist> GetAll(DbContext ctx) => ctx.Set<Playlist>();
}
```

FILE: PlaylistGetById.cs | CSharpQuery

```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistGetById
{
    public static IQueryable<Playlist> GetById(DbContext ctx, int id) =>
        ctx.Set<Playlist>().Where(playlist => playlist.Id == id);
}
```

FILE: PlaylistGetTrackByPlaylistId.cs | CSharpQuery

```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistGetTrackByPlaylistId
{
    public static IQueryable<Track> GetTrackByPlaylistId(DbContext ctx, int id) =>
        from track in ctx.Set<Track>()
        join playlistTrack in ctx.Set<PlaylistTrack>() on track.Id equals playlistTrack.TrackId
        join playlist in ctx.Set<Playlist>() on playlistTrack.PlaylistId equals playlist.Id
        where playlist.Id == id
        select track;
}
```

FILE: PlaylistGetByTrackId.cs | CSharpQuery

```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistGetByTrackId
{
    public static IQueryable<Playlist> GetByTrackId(DbContext ctx, int id) =>
        from playlist in ctx.Set<Playlist>()
        join playlistTrack in ctx.Set<PlaylistTrack>() on playlist.Id equals playlistTrack.PlaylistId
        where playlistTrack.TrackId == id
        select playlist;
}
```

FILE: PlaylistTrackGetAll.cs | CSharpQuery

```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackGetAll
{
    public static IQueryable<PlaylistTrack> GetAll(DbContext ctx) => ctx.Set<PlaylistTrack>();
}
```

FILE: PlaylistTrackGetByPlaylistId.cs | CSharpQuery

```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackGetByPlaylistId
{
    public static IQueryable<PlaylistTrack> GetByPlaylistId(DbContext ctx, int id) =>
        ctx.Set<PlaylistTrack>().Where(playlistTrack => playlistTrack.PlaylistId == id);
}
```

FILE: PlaylistTrackGetByTrackId.cs | CSharpQuery

```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackGetByTrackId
{
    public static IQueryable<PlaylistTrack> GetByTrackId(DbContext ctx, int id) =>
        ctx.Set<PlaylistTrack>().Where(playlistTrack => playlistTrack.TrackId == id);
}
```

FILE: TrackGetAll.cs | CSharpQuery

```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackGetAll
{
    public static IQueryable<Track> GetAll(DbContext ctx) => ctx.Set<Track>();
}
```

FILE: TrackGetById.cs | CSharpQuery

```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackGetById
{
    public static IQueryable<Track> GetById(DbContext ctx, int id) =>
        ctx.Set<Track>().Where(track => track.Id == id);
}
```

FILE: TrackGetByInvoiceId.cs | CSharpQuery

```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackGetByInvoiceId
{
    public static IQueryable<Track> GetByInvoiceId(DbContext ctx, int id) =>
        from track in ctx.Set<Track>()
        join invoiceLine in ctx.Set<InvoiceLine>() on track.Id equals invoiceLine.TrackId
        where invoiceLine.InvoiceId == id
        select track;
}
```

FILE: TrackGetByPlaylistId.cs | CSharpQuery

```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackGetByPlaylistId
{
    public static IQueryable<Track> GetByPlaylistId(DbContext ctx, int id) =>
        from track in ctx.Set<Track>()
        join playlistTrack in ctx.Set<PlaylistTrack>() on track.Id equals playlistTrack.TrackId
        where playlistTrack.PlaylistId == id
        select track;
}
```

FILE: TrackGetByArtistId.cs | CSharpQuery

```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackGetByArtistId
{
    public static IQueryable<Track> GetByArtistId(DbContext ctx, int id) =>
        ctx.Set<Track>().Where(track => track.Album!.Id == id);
}
```

FILE: TrackGetByAlbumId.cs | CSharpQuery

```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackGetByAlbumId
{
    public static IQueryable<Track> GetByAlbumId(DbContext ctx, int id) =>
        ctx.Set<Track>().Where(track => track.AlbumId == id);
}
```

FILE: TrackGetByGenreId.cs | CSharpQuery

```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackGetByGenreId
{
    public static IQueryable<Track> GetByGenreId(DbContext ctx, int id) =>
        ctx.Set<Track>().Where(track => track.GenreId == id);
}
```

FILE: TrackGetByMediaTypeId.cs | CSharpQuery

```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackGetByMediaTypeId
{
    public static IQueryable<Track> GetByMediaTypeId(DbContext ctx, int id) =>
        ctx.Set<Track>().Where(track => track.MediaTypeId == id);
}
```

REPORT:

```json
{
  "model": "Claude Sonnet 4.5 (as an assistant in this interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity classes no longer implement IConvertModel and no longer carry Convert/ConvertAsync, because Chinook.Domain.Converters and Chinook.Domain.ApiModels (AlbumApiModel, ArtistApiModel, ...) are not part of the input and are not available to the compiled assembly; nothing in the mapping or the queries depends on them.",
    "Every entity is mapped to the input table name with [Table(\"<Name>\", Schema = \"{{schema}}\")]; the table names are the ones Dapper addressed unqualified (Album, Artist, Customer, Employee, Genre, Invoice, InvoiceLine, MediaType, Playlist, PlaylistTrack, Track), which EF Core would also derive from the class names.",
    "The input relied on the EF convention that a property named Id is the key for Artist, Customer, Employee, Genre, Invoice, InvoiceLine, MediaType and Playlist. An explicit [Key] was added there so the keys do not depend on convention discovery. Album already had [Key] on Id.",
    "PlaylistTrack has no single identity column in the input and no [Key]; it is mapped with the composite key (PlaylistId, TrackId), expressed with [Key] on both properties, which is what the source table's primary key is.",
    "Column names, types and nullability are left to the EF Core conventions and to the CLR types of the input (no [Column] TypeName, no MaxLength, no precision on the decimals). This does not change the rows returned by the read-only queries.",
    "Relationships are left to convention: Album.ArtistId to Artist, Invoice.CustomerId to Customer, InvoiceLine.InvoiceId/TrackId to Invoice/Track, Track.AlbumId/GenreId/MediaTypeId to Album/Genre/MediaType, Customer.SupportRepId to Employee, Employee.ReportsTo to Employee (ReportsToNavigation, with InverseReportsToNavigation as its inverse), PlaylistTrack to Playlist and Track. No FK is declared by attribute because the property names already match the conventions.",
    "Navigation nullability was kept exactly as the input wrote it (for example Customer.SupportRep is non-nullable while SupportRepId is int?), which EF Core reads as an optional relationship whose navigation may be null; the queries in the input never rely on those navigations being loaded.",
    "Each Dapper method became one query file with one public static class and one public static method whose name and parameter names are the source method's (Album.GetAll, Album.GetById(int? id), Track.GetByArtistId(int id), ...). The first parameter is always DbContext ctx.",
    "The methods only return the query. The Dapper QueryFirstOrDefault/QueryFirstOrDefaultAsync calls are reproduced as the filtered IQueryable without Take(1): the caller applies FirstOrDefault, which gives the same single row.",
    "No Distinct was added to the join queries (TrackRepository.GetByInvoiceId, GetByPlaylistId, PlaylistRepository.GetTrackByPlaylistId and GetByTrackId), so the row multiplicity of the original SQL is preserved; the original queries could return a track once per matching join row and so do these.",
    "TrackRepository.GetByArtistId filters through the Album navigation (t.Album!.Id == id) because Track.AlbumId is int? while Album.Id is int and cannot be a join key without a cast; EF translates it to a join on Album and filters out NULL album ids, giving the same rows as the original INNER JOIN.",
    "InvoiceRepository.GetByEmployeeId only threw NotImplementedException and holds no SQL, so it was not translated; there is no query file for it.",
    "The query files are declared in the entity namespace Chinook.Domain.Entities, as the required shape asks for the namespace of the entity classes; their class names (AlbumGetAll, TrackGetByInvoiceId, ...) do not collide with any entity name, and only the classes of the entity files are registered by the caller.",
    "No SqlQuery file was produced: every Dapper statement could be expressed in LINQ over the mapped entity sets, so no raw SQL text was needed."
  ]
}
```