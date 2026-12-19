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
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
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
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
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
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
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
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    public string LastName { get; set; } = null!;

    [Required]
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

    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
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
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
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
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    public int InvoiceId { get; set; }

    public int TrackId { get; set; }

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
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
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
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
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
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = null!;

    public int? AlbumId { get; set; }

    public int MediaTypeId { get; set; }

    public int? GenreId { get; set; }

    public string? Composer { get; set; }

    public int Milliseconds { get; set; }

    public int? Bytes { get; set; }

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

FILE: AlbumGetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class AlbumGetAll
{
    public static IQueryable<Album> GetAll(DbContext ctx) =>
        ctx.Set<Album>().AsNoTracking();
}
```

FILE: AlbumGetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class AlbumGetById
{
    public static IQueryable<Album> GetById(DbContext ctx, int? id) =>
        ctx.Set<Album>().AsNoTracking().Where(a => a.Id == id);
}
```

FILE: AlbumGetByArtistId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class AlbumGetByArtistId
{
    public static IQueryable<Album> GetByArtistId(DbContext ctx, int id) =>
        ctx.Set<Album>().AsNoTracking().Where(a => a.ArtistId == id);
}
```

FILE: ArtistGetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class ArtistGetAll
{
    public static IQueryable<Artist> GetAll(DbContext ctx) =>
        ctx.Set<Artist>().AsNoTracking();
}
```

FILE: ArtistGetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class ArtistGetById
{
    public static IQueryable<Artist> GetById(DbContext ctx, int id) =>
        ctx.Set<Artist>().AsNoTracking().Where(a => a.Id == id);
}
```

FILE: CustomerGetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class CustomerGetAll
{
    public static IQueryable<Customer> GetAll(DbContext ctx) =>
        ctx.Set<Customer>().AsNoTracking();
}
```

FILE: CustomerGetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class CustomerGetById
{
    public static IQueryable<Customer> GetById(DbContext ctx, int id) =>
        ctx.Set<Customer>().AsNoTracking().Where(c => c.Id == id);
}
```

FILE: CustomerGetBySupportRepId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class CustomerGetBySupportRepId
{
    public static IQueryable<Customer> GetBySupportRepId(DbContext ctx, int id) =>
        ctx.Set<Customer>().AsNoTracking().Where(c => c.SupportRepId == id);
}
```

FILE: EmployeeGetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class EmployeeGetAll
{
    public static IQueryable<Employee> GetAll(DbContext ctx) =>
        ctx.Set<Employee>().AsNoTracking();
}
```

FILE: EmployeeGetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class EmployeeGetById
{
    public static IQueryable<Employee> GetById(DbContext ctx, int id) =>
        ctx.Set<Employee>().AsNoTracking().Where(e => e.Id == id);
}
```

FILE: EmployeeGetReportsTo.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class EmployeeGetReportsTo
{
    public static IQueryable<Employee> GetReportsTo(DbContext ctx, int id) =>
        ctx.Set<Employee>().AsNoTracking().Where(e => e.ReportsTo == id);
}
```

FILE: EmployeeGetDirectReports.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class EmployeeGetDirectReports
{
    public static IQueryable<Employee> GetDirectReports(DbContext ctx, int id) =>
        ctx.Set<Employee>().AsNoTracking().Where(e => e.ReportsTo == id);
}
```

FILE: GenreGetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GenreGetAll
{
    public static IQueryable<Genre> GetAll(DbContext ctx) =>
        ctx.Set<Genre>().AsNoTracking();
}
```

FILE: GenreGetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GenreGetById
{
    public static IQueryable<Genre> GetById(DbContext ctx, int id) =>
        ctx.Set<Genre>().AsNoTracking().Where(g => g.Id == id);
}
```

FILE: InvoiceLineGetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetAll
{
    public static IQueryable<InvoiceLine> GetAll(DbContext ctx) =>
        ctx.Set<InvoiceLine>().AsNoTracking();
}
```

FILE: InvoiceLineGetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetById
{
    public static IQueryable<InvoiceLine> GetById(DbContext ctx, int id) =>
        ctx.Set<InvoiceLine>().AsNoTracking().Where(il => il.Id == id);
}
```

FILE: InvoiceLineGetByInvoiceId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetByInvoiceId
{
    public static IQueryable<InvoiceLine> GetByInvoiceId(DbContext ctx, int id) =>
        ctx.Set<InvoiceLine>().AsNoTracking().Where(il => il.InvoiceId == id);
}
```

FILE: InvoiceLineGetByTrackId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetByTrackId
{
    public static IQueryable<InvoiceLine> GetByTrackId(DbContext ctx, int id) =>
        ctx.Set<InvoiceLine>().AsNoTracking().Where(il => il.TrackId == id);
}
```

FILE: InvoiceGetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceGetAll
{
    public static IQueryable<Invoice> GetAll(DbContext ctx) =>
        ctx.Set<Invoice>().AsNoTracking();
}
```

FILE: InvoiceGetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceGetById
{
    public static IQueryable<Invoice> GetById(DbContext ctx, int id) =>
        ctx.Set<Invoice>().AsNoTracking().Where(i => i.Id == id);
}
```

FILE: InvoiceGetByCustomerId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceGetByCustomerId
{
    public static IQueryable<Invoice> GetByCustomerId(DbContext ctx, int id) =>
        ctx.Set<Invoice>().AsNoTracking().Where(i => i.CustomerId == id);
}
```

FILE: MediaTypeGetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class MediaTypeGetAll
{
    public static IQueryable<MediaType> GetAll(DbContext ctx) =>
        ctx.Set<MediaType>().AsNoTracking();
}
```

FILE: MediaTypeGetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class MediaTypeGetById
{
    public static IQueryable<MediaType> GetById(DbContext ctx, int id) =>
        ctx.Set<MediaType>().AsNoTracking().Where(m => m.Id == id);
}
```

FILE: PlaylistGetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistGetAll
{
    public static IQueryable<Playlist> GetAll(DbContext ctx) =>
        ctx.Set<Playlist>().AsNoTracking();
}
```

FILE: PlaylistGetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistGetById
{
    public static IQueryable<Playlist> GetById(DbContext ctx, int id) =>
        ctx.Set<Playlist>().AsNoTracking().Where(p => p.Id == id);
}
```

FILE: PlaylistGetTrackByPlaylistId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistGetTrackByPlaylistId
{
    public static IQueryable<Track> GetTrackByPlaylistId(DbContext ctx, int id) =>
        ctx.Set<Playlist>().AsNoTracking()
            .Where(p => p.Id == id)
            .Join(ctx.Set<PlaylistTrack>().AsNoTracking(),
                p => p.Id,
                plt => plt.PlaylistId,
                (p, plt) => plt)
            .Join(ctx.Set<Track>().AsNoTracking(),
                plt => plt.TrackId,
                t => t.Id,
                (plt, t) => t);
}
```

FILE: PlaylistGetByTrackId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistGetByTrackId
{
    public static IQueryable<Playlist> GetByTrackId(DbContext ctx, int id) =>
        ctx.Set<PlaylistTrack>().AsNoTracking()
            .Where(plt => plt.TrackId == id)
            .Join(ctx.Set<Playlist>().AsNoTracking(),
                plt => plt.PlaylistId,
                p => p.Id,
                (plt, p) => p);
}
```

FILE: PlaylistTrackGetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackGetAll
{
    public static IQueryable<PlaylistTrack> GetAll(DbContext ctx) =>
        ctx.Set<PlaylistTrack>().AsNoTracking();
}
```

FILE: PlaylistTrackGetByPlaylistId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackGetByPlaylistId
{
    public static IQueryable<PlaylistTrack> GetByPlaylistId(DbContext ctx, int id) =>
        ctx.Set<PlaylistTrack>().AsNoTracking().Where(plt => plt.PlaylistId == id);
}
```

FILE: PlaylistTrackGetByTrackId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackGetByTrackId
{
    public static IQueryable<PlaylistTrack> GetByTrackId(DbContext ctx, int id) =>
        ctx.Set<PlaylistTrack>().AsNoTracking().Where(plt => plt.TrackId == id);
}
```

FILE: TrackGetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackGetAll
{
    public static IQueryable<Track> GetAll(DbContext ctx) =>
        ctx.Set<Track>().AsNoTracking();
}
```

FILE: TrackGetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackGetById
{
    public static IQueryable<Track> GetById(DbContext ctx, int id) =>
        ctx.Set<Track>().AsNoTracking().Where(t => t.Id == id);
}
```

FILE: TrackGetByInvoiceId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackGetByInvoiceId
{
    public static IQueryable<Track> GetByInvoiceId(DbContext ctx, int id) =>
        ctx.Set<InvoiceLine>().AsNoTracking()
            .Where(il => il.InvoiceId == id)
            .Join(ctx.Set<Track>().AsNoTracking(),
                il => il.TrackId,
                t => t.Id,
                (il, t) => t);
}
```

FILE: TrackGetByPlaylistId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackGetByPlaylistId
{
    public static IQueryable<Track> GetByPlaylistId(DbContext ctx, int id) =>
        ctx.Set<PlaylistTrack>().AsNoTracking()
            .Where(plt => plt.PlaylistId == id)
            .Join(ctx.Set<Track>().AsNoTracking(),
                plt => plt.TrackId,
                t => t.Id,
                (plt, t) => t);
}
```

FILE: TrackGetByArtistId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackGetByArtistId
{
    public static IQueryable<Track> GetByArtistId(DbContext ctx, int id) =>
        ctx.Set<Album>().AsNoTracking()
            .Where(a => a.Id == id)
            .Join(ctx.Set<Track>().AsNoTracking(),
                a => (int?)a.Id,
                t => t.AlbumId,
                (a, t) => t);
}
```

FILE: TrackGetByAlbumId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackGetByAlbumId
{
    public static IQueryable<Track> GetByAlbumId(DbContext ctx, int id) =>
        ctx.Set<Track>().AsNoTracking().Where(t => t.AlbumId == id);
}
```

FILE: TrackGetByGenreId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackGetByGenreId
{
    public static IQueryable<Track> GetByGenreId(DbContext ctx, int id) =>
        ctx.Set<Track>().AsNoTracking().Where(t => t.GenreId == id);
}
```

FILE: TrackGetByMediaTypeId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackGetByMediaTypeId
{
    public static IQueryable<Track> GetByMediaTypeId(DbContext ctx, int id) =>
        ctx.Set<Track>().AsNoTracking().Where(t => t.MediaTypeId == id);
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
    "Every Table attribute uses the placeholder {{schema}} as Schema; no other schema text is written.",
    "The namespace Chinook.Domain.Entities of the input is kept for the entity files and for the query files.",
    "Convert and ConvertAsync, the IConvertModel interfaces and the ApiModel types are dropped, because they serve no data access and reference types outside this translation.",
    "Each entity maps to the table of the same name, and each property to the column of the same name, as the Dapper SQL uses them.",
    "Single int keys Id are [Key] and [DatabaseGenerated(Identity)]; this matters only for writes, which are not translated.",
    "PlaylistTrack has the composite key (PlaylistId, TrackId), given by the class-level [PrimaryKey].",
    "Non-nullable C# strings are marked [Required] and initialised with null! to avoid nullable warnings; the marking changes nothing for reads.",
    "Decimal properties carry no [Column(TypeName)]; the precision of the existing columns is unknown, and reads are not affected.",
    "Foreign keys are declared with [ForeignKey] on the navigations. The self-reference Employee.ReportsTo is paired with Employee.InverseReportsToNavigation by [InverseProperty]; Customer.SupportRep is paired with Employee.Customers.",
    "Customer.SupportRep and Employee.ReportsToNavigation are nullable, because their foreign keys are nullable.",
    "Every query returns the entity type, because the Dapper column lists name all columns of the entity; the assumption is that the tables have no further columns beyond the properties of the classes.",
    "Each Dapper query is written as LINQ, so no FromSqlRaw or SqlQueryRaw is used and no SqlQuery file is needed.",
    "All queries use AsNoTracking(), to match the untracked results that Dapper returns.",
    "The joins keep the duplicates that an SQL INNER JOIN would return, as the Dapper queries do; no Distinct is added.",
    "The Dapper methods that return a single row (QueryFirstOrDefault) are translated as IQueryable returning all matching rows; the caller applies FirstOrDefault. Where the Id is the key, at most one row matches.",
    "AlbumRepository.GetById(int? id) keeps the nullable parameter; a null id matches no row, as the Dapper query does, because Album.Id is never null.",
    "The corrected SQL of CustomerRepository.GetBySupportRepId (SupportRepId) and PlaylistRepository.GetTrackByPlaylistId (Playlist.Id) from the excerpt notes is translated as corrected.",
    "PlaylistRepository.GetByTrackId selects PL.Id and PL.Name; the translation returns the whole Playlist entity, which has only those two columns.",
    "TrackRepository.GetByArtistId filters Album.Id = @Id, as its SQL does, although its name suggests an artist. The rows are kept as the SQL returns them; the translation keeps the name GetByArtistId.",
    "TrackRepository.GetByPlaylistId writes PLT.PlayListId; the translation uses PlaylistId, which SQL Server matches case-insensitively under the usual collation (assumed).",
    "InvoiceRepository.GetByEmployeeId throws NotImplementedException and runs no query, so no query file is written for it.",
    "InvoiceRepository.GetAll opened a second connection for its query; the translation is a single query over the same table, with the same rows.",
    "The methods are IQueryable and do not run the query, as the specification requires; EmployeeGetDirectReports and EmployeeGetReportsTo run the same SQL, and each has its own file.",
    "The schema of every table is {{schema}}; the database is SQL Server 2022 and the tables exist already, as the specification states."
  ]
}
```