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

    [Key] public int Id { get; set; }
    public string Title { get; set; }
    public int ArtistId { get; set; }
    [ForeignKey(nameof(ArtistId))]
    public virtual Artist Artist { get; set; }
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

    [Key] public int Id { get; set; }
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

    [Key] public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string? Company { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Country { get; set; }
    public string? PostalCode { get; set; }
    public string? Phone { get; set; }
    public string? Fax { get; set; }
    public string Email { get; set; }
    public int? SupportRepId { get; set; }

    [ForeignKey(nameof(SupportRepId))]
    public virtual Employee SupportRep { get; set; }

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

    [Key] public int Id { get; set; }
    public string LastName { get; set; }
    public string FirstName { get; set; }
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
    public virtual Employee ReportsToNavigation { get; set; }

    [InverseProperty(nameof(Customer.SupportRep))]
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

    [Key] public int Id { get; set; }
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

    [Key] public int Id { get; set; }
    public int CustomerId { get; set; }
    public DateTime InvoiceDate { get; set; }
    public string? BillingAddress { get; set; }
    public string? BillingCity { get; set; }
    public string? BillingState { get; set; }
    public string? BillingCountry { get; set; }
    public string? BillingPostalCode { get; set; }
    [Column(TypeName = "decimal(10,2)")]
    public decimal Total { get; set; }

    [ForeignKey(nameof(CustomerId))]
    public virtual Customer Customer { get; set; }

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
    [Key] public int Id { get; set; }
    public int InvoiceId { get; set; }
    public int TrackId { get; set; }
    [Column(TypeName = "decimal(10,2)")]
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }

    [ForeignKey(nameof(InvoiceId))]
    public virtual Invoice Invoice { get; set; }

    [ForeignKey(nameof(TrackId))]
    public virtual Track Track { get; set; }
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

    [Key] public int Id { get; set; }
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

    [Key] public int Id { get; set; }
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
    public virtual Playlist Playlist { get; set; }

    [ForeignKey(nameof(TrackId))]
    public virtual Track Track { get; set; }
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

    [Key] public int Id { get; set; }
    public string Name { get; set; }
    public int? AlbumId { get; set; }
    public int MediaTypeId { get; set; }
    public int? GenreId { get; set; }
    public string? Composer { get; set; }
    public int Milliseconds { get; set; }
    public int? Bytes { get; set; }
    [Column(TypeName = "decimal(10,2)")]
    public decimal UnitPrice { get; set; }

    [ForeignKey(nameof(AlbumId))]
    public virtual Album? Album { get; set; }

    [ForeignKey(nameof(GenreId))]
    public virtual Genre? Genre { get; set; }

    [ForeignKey(nameof(MediaTypeId))]
    public virtual MediaType? MediaType { get; set; }

    [InverseProperty(nameof(InvoiceLine.Track))]
    public virtual ICollection<InvoiceLine> InvoiceLines { get; set; }

    [InverseProperty(nameof(PlaylistTrack.Track))]
    public virtual ICollection<PlaylistTrack> PlaylistTracks { get; set; }
}
```

FILE: Album.GetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class Album_GetAll
{
    public static IQueryable<Album> GetAll(DbContext ctx) => ctx.Set<Album>();
}
```

FILE: Album.GetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class Album_GetById
{
    public static IQueryable<Album> GetById(DbContext ctx, int? id) =>
        ctx.Set<Album>().Where(a => a.Id == id);
}
```

FILE: Album.GetByArtistId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class Album_GetByArtistId
{
    public static IQueryable<Album> GetByArtistId(DbContext ctx, int id) =>
        ctx.Set<Album>().Where(a => a.ArtistId == id);
}
```

FILE: Artist.GetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class Artist_GetAll
{
    public static IQueryable<Artist> GetAll(DbContext ctx) => ctx.Set<Artist>();
}
```

FILE: Artist.GetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class Artist_GetById
{
    public static IQueryable<Artist> GetById(DbContext ctx, int id) =>
        ctx.Set<Artist>().Where(a => a.Id == id);
}
```

FILE: Customer.GetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class Customer_GetAll
{
    public static IQueryable<Customer> GetAll(DbContext ctx) => ctx.Set<Customer>();
}
```

FILE: Customer.GetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class Customer_GetById
{
    public static IQueryable<Customer> GetById(DbContext ctx, int id) =>
        ctx.Set<Customer>().Where(c => c.Id == id);
}
```

FILE: Customer.GetBySupportRepId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class Customer_GetBySupportRepId
{
    public static IQueryable<Customer> GetBySupportRepId(DbContext ctx, int id) =>
        ctx.Set<Customer>().Where(c => c.SupportRepId == id);
}
```

FILE: Employee.GetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class Employee_GetAll
{
    public static IQueryable<Employee> GetAll(DbContext ctx) => ctx.Set<Employee>();
}
```

FILE: Employee.GetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class Employee_GetById
{
    public static IQueryable<Employee> GetById(DbContext ctx, int id) =>
        ctx.Set<Employee>().Where(e => e.Id == id);
}
```

FILE: Employee.GetReportsTo.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class Employee_GetReportsTo
{
    public static IQueryable<Employee> GetReportsTo(DbContext ctx, int id) =>
        ctx.Set<Employee>().Where(e => e.ReportsTo == id);
}
```

FILE: Employee.GetDirectReports.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class Employee_GetDirectReports
{
    public static IQueryable<Employee> GetDirectReports(DbContext ctx, int id) =>
        ctx.Set<Employee>().Where(e => e.ReportsTo == id);
}
```

FILE: Genre.GetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class Genre_GetAll
{
    public static IQueryable<Genre> GetAll(DbContext ctx) => ctx.Set<Genre>();
}
```

FILE: Genre.GetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class Genre_GetById
{
    public static IQueryable<Genre> GetById(DbContext ctx, int id) =>
        ctx.Set<Genre>().Where(g => g.Id == id);
}
```

FILE: Invoice.GetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class Invoice_GetAll
{
    public static IQueryable<Invoice> GetAll(DbContext ctx) => ctx.Set<Invoice>();
}
```

FILE: Invoice.GetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class Invoice_GetById
{
    public static IQueryable<Invoice> GetById(DbContext ctx, int id) =>
        ctx.Set<Invoice>().Where(i => i.Id == id);
}
```

FILE: Invoice.GetByCustomerId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class Invoice_GetByCustomerId
{
    public static IQueryable<Invoice> GetByCustomerId(DbContext ctx, int id) =>
        ctx.Set<Invoice>().Where(i => i.CustomerId == id);
}
```

FILE: Invoice.GetByEmployeeId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class Invoice_GetByEmployeeId
{
    public static IQueryable<Invoice> GetByEmployeeId(DbContext ctx, int id) =>
        throw new NotImplementedException();
}
```

FILE: InvoiceLine.GetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceLine_GetAll
{
    public static IQueryable<InvoiceLine> GetAll(DbContext ctx) => ctx.Set<InvoiceLine>();
}
```

FILE: InvoiceLine.GetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceLine_GetById
{
    public static IQueryable<InvoiceLine> GetById(DbContext ctx, int id) =>
        ctx.Set<InvoiceLine>().Where(il => il.Id == id);
}
```

FILE: InvoiceLine.GetByInvoiceId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceLine_GetByInvoiceId
{
    public static IQueryable<InvoiceLine> GetByInvoiceId(DbContext ctx, int id) =>
        ctx.Set<InvoiceLine>().Where(il => il.InvoiceId == id);
}
```

FILE: InvoiceLine.GetByTrackId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceLine_GetByTrackId
{
    public static IQueryable<InvoiceLine> GetByTrackId(DbContext ctx, int id) =>
        ctx.Set<InvoiceLine>().Where(il => il.TrackId == id);
}
```

FILE: MediaType.GetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class MediaType_GetAll
{
    public static IQueryable<MediaType> GetAll(DbContext ctx) => ctx.Set<MediaType>();
}
```

FILE: MediaType.GetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class MediaType_GetById
{
    public static IQueryable<MediaType> GetById(DbContext ctx, int id) =>
        ctx.Set<MediaType>().Where(m => m.Id == id);
}
```

FILE: Playlist.GetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class Playlist_GetAll
{
    public static IQueryable<Playlist> GetAll(DbContext ctx) => ctx.Set<Playlist>();
}
```

FILE: Playlist.GetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class Playlist_GetById
{
    public static IQueryable<Playlist> GetById(DbContext ctx, int id) =>
        ctx.Set<Playlist>().Where(p => p.Id == id);
}
```

FILE: Playlist.GetTrackByPlaylistId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class Playlist_GetTrackByPlaylistId
{
    public static IQueryable<Track> GetTrackByPlaylistId(DbContext ctx, int id) =>
        from p in ctx.Set<Playlist>()
        join plt in ctx.Set<PlaylistTrack>() on p.Id equals plt.PlaylistId
        join t in ctx.Set<Track>() on plt.TrackId equals t.Id
        where p.Id == id
        select t;
}
```

FILE: Playlist.GetByTrackId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class Playlist_GetByTrackId
{
    public static IQueryable<Playlist> GetByTrackId(DbContext ctx, int id) =>
        from pl in ctx.Set<Playlist>()
        join plt in ctx.Set<PlaylistTrack>() on pl.Id equals plt.PlaylistId
        where plt.TrackId == id
        select pl;
}
```

FILE: PlaylistTrack.GetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistTrack_GetAll
{
    public static IQueryable<PlaylistTrack> GetAll(DbContext ctx) => ctx.Set<PlaylistTrack>();
}
```

FILE: PlaylistTrack.GetByPlaylistId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistTrack_GetByPlaylistId
{
    public static IQueryable<PlaylistTrack> GetByPlaylistId(DbContext ctx, int id) =>
        ctx.Set<PlaylistTrack>().Where(plt => plt.PlaylistId == id);
}
```

FILE: PlaylistTrack.GetByTrackId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistTrack_GetByTrackId
{
    public static IQueryable<PlaylistTrack> GetByTrackId(DbContext ctx, int id) =>
        ctx.Set<PlaylistTrack>().Where(plt => plt.TrackId == id);
}
```

FILE: Track.GetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class Track_GetAll
{
    public static IQueryable<Track> GetAll(DbContext ctx) => ctx.Set<Track>();
}
```

FILE: Track.GetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class Track_GetById
{
    public static IQueryable<Track> GetById(DbContext ctx, int id) =>
        ctx.Set<Track>().Where(t => t.Id == id);
}
```

FILE: Track.GetByInvoiceId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class Track_GetByInvoiceId
{
    public static IQueryable<Track> GetByInvoiceId(DbContext ctx, int id) =>
        from t in ctx.Set<Track>()
        join il in ctx.Set<InvoiceLine>() on t.Id equals il.TrackId
        where il.InvoiceId == id
        select t;
}
```

FILE: Track.GetByPlaylistId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class Track_GetByPlaylistId
{
    public static IQueryable<Track> GetByPlaylistId(DbContext ctx, int id) =>
        from t in ctx.Set<Track>()
        join plt in ctx.Set<PlaylistTrack>() on t.Id equals plt.TrackId
        where plt.PlaylistId == id
        select t;
}
```

FILE: Track.GetByArtistId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class Track_GetByArtistId
{
    public static IQueryable<Track> GetByArtistId(DbContext ctx, int id) =>
        from t in ctx.Set<Track>()
        join a in ctx.Set<Album>() on t.AlbumId equals (int?)a.Id
        where a.Id == id
        select t;
}
```

FILE: Track.GetByAlbumId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class Track_GetByAlbumId
{
    public static IQueryable<Track> GetByAlbumId(DbContext ctx, int id) =>
        ctx.Set<Track>().Where(t => t.AlbumId == id);
}
```

FILE: Track.GetByGenreId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class Track_GetByGenreId
{
    public static IQueryable<Track> GetByGenreId(DbContext ctx, int id) =>
        ctx.Set<Track>().Where(t => t.GenreId == id);
}
```

FILE: Track.GetByMediaTypeId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class Track_GetByMediaTypeId
{
    public static IQueryable<Track> GetByMediaTypeId(DbContext ctx, int id) =>
        ctx.Set<Track>().Where(t => t.MediaTypeId == id);
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every table is mapped with [Table(name, Schema = \"{{schema}}\")]; the {{schema}} placeholder is left as written.",
    "Column names equal the property names, as the Dapper 'Select *' queries imply; no [Column] name mapping is needed.",
    "Each Id property is the primary key and carries [Key]; identity generation is taken from the EF Core convention for integer keys.",
    "PlaylistTrack has the composite primary key (PlaylistId, TrackId), expressed with [PrimaryKey] on the class.",
    "A non-nullable reference type is a NOT NULL column and a nullable one is a NULL column, as the input declares them; no [Required] or [MaxLength] is added because the input gives no lengths.",
    "The decimal columns UnitPrice (InvoiceLine, Track) and Total (Invoice) are assumed to be decimal(10,2), as in the Chinook sample schema; no query compares or sends a decimal parameter, so the declared store type does not change any result.",
    "The IConvertModel interface and the Convert and ConvertAsync members, with their usings for Chinook.Domain.Converters, Chinook.Domain.ApiModels, System.Text.Json.Serialization and System.Threading.Tasks, are dropped: they depend on types that are not part of this translation. All data properties, navigation properties, constructors and the namespace Chinook.Domain.Entities are kept.",
    "Navigation relationships are made explicit with [ForeignKey] on the dependent side and [InverseProperty] on the collection side. Employee is a self-reference with two navigations to Employee (ReportsToNavigation and InverseReportsToNavigation), so the attributes are required there; Employee.Customers is paired with Customer.SupportRep.",
    "Query classes are named <Entity>_<Method> and stored in files named <Entity>.<Method>.cs, in the namespace Chinook.Domain.Entities that the entity classes use, as the spec requires.",
    "All queries are written in LINQ, so no SqlQuery file is needed. Every method returns an IQueryable that is not executed; the caller applies FirstOrDefault, ToListAsync or similar, as the Dapper methods did with QueryFirstOrDefault and QueryAsync.",
    "Album.GetById takes int? id as in the input. A null id gives no rows in both Dapper and EF Core, because the comparison with a null value is not true.",
    "Employee.GetReportsTo returns every matching row, where Dapper returned only the first one; the row order is unspecified in both, so the caller's FirstOrDefault gives the equivalent result set.",
    "Track.GetByArtistId is kept as in the input: it joins Track to Album on AlbumId and filters on Album.Id, so it returns the tracks of the album whose Id equals the parameter, not the tracks of an artist. The method name is kept. The join uses (int?)a.Id so that the nullable AlbumId compares correctly.",
    "Track.GetByInvoiceId keeps the Dapper behaviour of returning a track once for each matching invoice line (the join yields duplicates); no Distinct is applied.",
    "Playlist.GetTrackByPlaylistId and Playlist.GetByTrackId are written as joins and keep the row sets of the Dapper SQL. Playlist.GetByTrackId in Dapper projects only Id and Name; the EF Core query returns the full Playlist entity, whose only columns are Id and Name, so the values are the same.",
    "Invoice.GetByEmployeeId throws NotImplementedException, as the input does, and builds no query, because Invoice has no employee column.",
    "The Dapper method Invoice.GetAll and the other repository methods that are not async are translated to the same IQueryable shape; the connection handling (new SqlConnection per call) is replaced by the caller's context.",
    "Non-nullable reference properties without an initializer (for example string Title) produce compiler warnings CS8618 under nullable reference types, as they did in the input. They are warnings and not errors, so the declarations are kept unchanged.",
    "The decimal store type and the nullability of every column are assumptions about the existing tables; if the real tables differ, the translation must be adjusted to match them."
  ]
}
```