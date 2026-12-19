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
    public virtual Artist Artist { get; set; }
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
    [InverseProperty("Customers")]
    public virtual Employee SupportRep { get; set; }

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
    [InverseProperty("InverseReportsToNavigation")]
    public virtual Employee ReportsToNavigation { get; set; }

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

    [Key] public int Id { get; set; }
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

    [Key] public int Id { get; set; }
    public int CustomerId { get; set; }
    public DateTime InvoiceDate { get; set; }
    public string? BillingAddress { get; set; }
    public string? BillingCity { get; set; }
    public string? BillingState { get; set; }
    public string? BillingCountry { get; set; }
    public string? BillingPostalCode { get; set; }
    public decimal Total { get; set; }
    public virtual Customer Customer { get; set; }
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
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public virtual Invoice Invoice { get; set; }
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
    public virtual Playlist Playlist { get; set; }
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
    public decimal UnitPrice { get; set; }
    public virtual Album? Album { get; set; }
    public virtual Genre? Genre { get; set; }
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
        ctx.Set<Album>().AsNoTracking();
}
```

FILE: AlbumRepository.GetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class AlbumRepositoryGetById
{
    public static IQueryable<Album> GetById(DbContext ctx, int? id) =>
        ctx.Set<Album>().AsNoTracking().Where(a => a.Id == id);
}
```

FILE: AlbumRepository.GetByArtistId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class AlbumRepositoryGetByArtistId
{
    public static IQueryable<Album> GetByArtistId(DbContext ctx, int id) =>
        ctx.Set<Album>().AsNoTracking().Where(a => a.ArtistId == id);
}
```

FILE: ArtistRepository.GetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class ArtistRepositoryGetAll
{
    public static IQueryable<Artist> GetAll(DbContext ctx) =>
        ctx.Set<Artist>().AsNoTracking();
}
```

FILE: ArtistRepository.GetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class ArtistRepositoryGetById
{
    public static IQueryable<Artist> GetById(DbContext ctx, int id) =>
        ctx.Set<Artist>().AsNoTracking().Where(a => a.Id == id);
}
```

FILE: CustomerRepository.GetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class CustomerRepositoryGetAll
{
    public static IQueryable<Customer> GetAll(DbContext ctx) =>
        ctx.Set<Customer>().AsNoTracking();
}
```

FILE: CustomerRepository.GetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class CustomerRepositoryGetById
{
    public static IQueryable<Customer> GetById(DbContext ctx, int id) =>
        ctx.Set<Customer>().AsNoTracking().Where(c => c.Id == id);
}
```

FILE: CustomerRepository.GetBySupportRepId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class CustomerRepositoryGetBySupportRepId
{
    public static IQueryable<Customer> GetBySupportRepId(DbContext ctx, int id) =>
        ctx.Set<Customer>().AsNoTracking().Where(c => c.SupportRepId == id);
}
```

FILE: EmployeeRepository.GetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetAll
{
    public static IQueryable<Employee> GetAll(DbContext ctx) =>
        ctx.Set<Employee>().AsNoTracking();
}
```

FILE: EmployeeRepository.GetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetById
{
    public static IQueryable<Employee> GetById(DbContext ctx, int id) =>
        ctx.Set<Employee>().AsNoTracking().Where(e => e.Id == id);
}
```

FILE: EmployeeRepository.GetReportsTo.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetReportsTo
{
    public static IQueryable<Employee> GetReportsTo(DbContext ctx, int id) =>
        ctx.Set<Employee>().AsNoTracking().Where(e => e.ReportsTo == id);
}
```

FILE: EmployeeRepository.GetDirectReports.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetDirectReports
{
    public static IQueryable<Employee> GetDirectReports(DbContext ctx, int id) =>
        ctx.Set<Employee>().AsNoTracking().Where(e => e.ReportsTo == id);
}
```

FILE: GenreRepository.GetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GenreRepositoryGetAll
{
    public static IQueryable<Genre> GetAll(DbContext ctx) =>
        ctx.Set<Genre>().AsNoTracking();
}
```

FILE: GenreRepository.GetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GenreRepositoryGetById
{
    public static IQueryable<Genre> GetById(DbContext ctx, int id) =>
        ctx.Set<Genre>().AsNoTracking().Where(g => g.Id == id);
}
```

FILE: InvoiceRepository.GetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetAll
{
    public static IQueryable<Invoice> GetAll(DbContext ctx) =>
        ctx.Set<Invoice>().AsNoTracking();
}
```

FILE: InvoiceRepository.GetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetById
{
    public static IQueryable<Invoice> GetById(DbContext ctx, int id) =>
        ctx.Set<Invoice>().AsNoTracking().Where(i => i.Id == id);
}
```

FILE: InvoiceRepository.GetByCustomerId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetByCustomerId
{
    public static IQueryable<Invoice> GetByCustomerId(DbContext ctx, int id) =>
        ctx.Set<Invoice>().AsNoTracking().Where(i => i.CustomerId == id);
}
```

FILE: InvoiceRepository.GetByEmployeeId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

// Same as the source: the method throws NotImplementedException and runs no query.
public static class InvoiceRepositoryGetByEmployeeId
{
    public static IQueryable<Invoice> GetByEmployeeId(DbContext ctx, int id) =>
        throw new NotImplementedException();
}
```

FILE: InvoiceLineRepository.GetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetAll
{
    public static IQueryable<InvoiceLine> GetAll(DbContext ctx) =>
        ctx.Set<InvoiceLine>().AsNoTracking();
}
```

FILE: InvoiceLineRepository.GetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetById
{
    public static IQueryable<InvoiceLine> GetById(DbContext ctx, int id) =>
        ctx.Set<InvoiceLine>().AsNoTracking().Where(il => il.Id == id);
}
```

FILE: InvoiceLineRepository.GetByInvoiceId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetByInvoiceId
{
    public static IQueryable<InvoiceLine> GetByInvoiceId(DbContext ctx, int id) =>
        ctx.Set<InvoiceLine>().AsNoTracking().Where(il => il.InvoiceId == id);
}
```

FILE: InvoiceLineRepository.GetByTrackId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetByTrackId
{
    public static IQueryable<InvoiceLine> GetByTrackId(DbContext ctx, int id) =>
        ctx.Set<InvoiceLine>().AsNoTracking().Where(il => il.TrackId == id);
}
```

FILE: MediaTypeRepository.GetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepositoryGetAll
{
    public static IQueryable<MediaType> GetAll(DbContext ctx) =>
        ctx.Set<MediaType>().AsNoTracking();
}
```

FILE: MediaTypeRepository.GetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepositoryGetById
{
    public static IQueryable<MediaType> GetById(DbContext ctx, int id) =>
        ctx.Set<MediaType>().AsNoTracking().Where(m => m.Id == id);
}
```

FILE: PlaylistRepository.GetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetAll
{
    public static IQueryable<Playlist> GetAll(DbContext ctx) =>
        ctx.Set<Playlist>().AsNoTracking();
}
```

FILE: PlaylistRepository.GetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetById
{
    public static IQueryable<Playlist> GetById(DbContext ctx, int id) =>
        ctx.Set<Playlist>().AsNoTracking().Where(p => p.Id == id);
}
```

FILE: PlaylistRepository.GetTrackByPlaylistId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetTrackByPlaylistId
{
    public static IQueryable<Track> GetTrackByPlaylistId(DbContext ctx, int id) =>
        from pt in ctx.Set<PlaylistTrack>().AsNoTracking()
        join p in ctx.Set<Playlist>().AsNoTracking() on pt.PlaylistId equals p.Id
        join t in ctx.Set<Track>().AsNoTracking() on pt.TrackId equals t.Id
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
        from p in ctx.Set<Playlist>().AsNoTracking()
        join pt in ctx.Set<PlaylistTrack>().AsNoTracking() on p.Id equals pt.PlaylistId
        where pt.TrackId == id
        select p;
}
```

FILE: PlaylistTrackRepository.GetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackRepositoryGetAll
{
    public static IQueryable<PlaylistTrack> GetAll(DbContext ctx) =>
        ctx.Set<PlaylistTrack>().AsNoTracking();
}
```

FILE: PlaylistTrackRepository.GetByPlaylistId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackRepositoryGetByPlaylistId
{
    public static IQueryable<PlaylistTrack> GetByPlaylistId(DbContext ctx, int id) =>
        ctx.Set<PlaylistTrack>().AsNoTracking().Where(pt => pt.PlaylistId == id);
}
```

FILE: PlaylistTrackRepository.GetByTrackId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackRepositoryGetByTrackId
{
    public static IQueryable<PlaylistTrack> GetByTrackId(DbContext ctx, int id) =>
        ctx.Set<PlaylistTrack>().AsNoTracking().Where(pt => pt.TrackId == id);
}
```

FILE: TrackRepository.GetAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetAll
{
    public static IQueryable<Track> GetAll(DbContext ctx) =>
        ctx.Set<Track>().AsNoTracking();
}
```

FILE: TrackRepository.GetById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetById
{
    public static IQueryable<Track> GetById(DbContext ctx, int id) =>
        ctx.Set<Track>().AsNoTracking().Where(t => t.Id == id);
}
```

FILE: TrackRepository.GetByInvoiceId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByInvoiceId
{
    public static IQueryable<Track> GetByInvoiceId(DbContext ctx, int id) =>
        from t in ctx.Set<Track>().AsNoTracking()
        join il in ctx.Set<InvoiceLine>().AsNoTracking() on t.Id equals il.TrackId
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
        from t in ctx.Set<Track>().AsNoTracking()
        join pt in ctx.Set<PlaylistTrack>().AsNoTracking() on t.Id equals pt.TrackId
        where pt.PlaylistId == id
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
        from t in ctx.Set<Track>().AsNoTracking()
        join a in ctx.Set<Album>().AsNoTracking() on t.AlbumId equals a.Id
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
        ctx.Set<Track>().AsNoTracking().Where(t => t.AlbumId == id);
}
```

FILE: TrackRepository.GetByGenreId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByGenreId
{
    public static IQueryable<Track> GetByGenreId(DbContext ctx, int id) =>
        ctx.Set<Track>().AsNoTracking().Where(t => t.GenreId == id);
}
```

FILE: TrackRepository.GetByMediaTypeId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByMediaTypeId
{
    public static IQueryable<Track> GetByMediaTypeId(DbContext ctx, int id) =>
        ctx.Set<Track>().AsNoTracking().Where(t => t.MediaTypeId == id);
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every table is taken to be named after its entity class (Album, Artist, Customer, Employee, Genre, Invoice, InvoiceLine, MediaType, Playlist, PlaylistTrack, Track) in schema {{schema}}, and every column has the name of its property, as the Dapper SQL implies.",
    "The Convert and ConvertAsync methods and the IConvertModel interface were dropped from the entity classes: they depend on the ApiModels and Converters types, which were not supplied, and they are not data access. The Dapper repository code and the Dapper/Dapper.Contrib usings were dropped as well, as the input's own notes say; the Json and Task usings went with the dropped members.",
    "Entity namespace is Chinook.Domain.Entities, the namespace of the input entities; the query files use the same namespace, as the rules require.",
    "Primary keys: Id in every entity, by [Key] (EF Core treats an integer key as identity, which only matters for writes). PlaylistTrack has the composite key (PlaylistId, TrackId) via [PrimaryKey]; this is assumed to match the table.",
    "Relationships are found by EF Core convention for the foreign keys ArtistId, AlbumId, GenreId, MediaTypeId, CustomerId, InvoiceId, TrackId, PlaylistId. Employee.ReportsToNavigation and Customer.SupportRep carry [ForeignKey] and [InverseProperty] because their names do not follow the convention. No foreign-key constraints are assumed to exist in the database; navigations are not used by any query.",
    "Nullability of the input is kept as it is. A non-nullable reference property such as Album.Title or Customer.Email may receive NULL from a NULL column; this gives compiler nullability warnings only, and the rows are not changed by EF Core.",
    "decimal properties (Invoice.Total, InvoiceLine.UnitPrice, Track.UnitPrice) carry no store type or precision; this affects only schema generation and possibly a model warning, not the values read.",
    "No query uses FromSqlRaw or SqlQuery, so no SqlQuery file was written. Every query is written in LINQ over ctx.Set<T>().",
    "Each query uses AsNoTracking(), to match Dapper, which returns untracked objects.",
    "Each query method returns the filtered query without running it; the caller applies FirstOrDefaultAsync, ToListAsync or the like. Dapper's QueryFirstOrDefault had no ORDER BY, so which row is 'first' is undefined in both; no ordering was added.",
    "GetById(int? id) in AlbumRepository keeps the int? parameter. A null id gives no rows in both Dapper (Id = NULL) and EF Core.",
    "The method EmployeeRepository.GetReportsTo keeps the input's SQL: it returns employees whose ReportsTo equals id (the first of them), although its name suggests the manager. This was preserved, not corrected.",
    "The method TrackRepository.GetByArtistId keeps the input's SQL: it joins Album and filters on Album.Id = id, so it returns tracks whose AlbumId equals id. The name suggests an artist filter; this was preserved, not corrected.",
    "The corrections recorded in the input's excerpt notes (Customer.GetBySupportRepId uses SupportRepId; Playlist queries use Playlist.Id) were taken as the source to translate.",
    "The join queries (PlaylistRepository.GetTrackByPlaylistId and GetByTrackId, TrackRepository.GetByInvoiceId, GetByPlaylistId, GetByArtistId) keep the row multiplicity of the SQL inner joins; the Playlist join in GetTrackByPlaylistId is kept as a filter that needs the playlist row to exist, as in the source.",
    "Invoice.GetByEmployeeId, which throws NotImplementedException in the input without running a query, was translated as a method that throws the same exception synchronously. The query file is therefore not a real query.",
    "InvoiceRepository.GetAll used a second connection (Connection.Query) in the input; the translation returns the same rows from the same table in one query.",
    "The repositories' write methods (Exists, Add, Update, Delete) were not translated, as the input's notes say they are left out.",
    "Class names of the query files are the repository name followed by the method name (for example TrackRepositoryGetByAlbumId), so that each class name is unique in the assembly; the method names are those of the input."
  ]
}
```