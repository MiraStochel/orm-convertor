FILE: Album.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("Album", Schema = "{{schema}}")]
public class Album
{
    [Key]
    [Column(TypeName="int")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required int Id { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(160)]
    public required string Title { get; set; }

    [Column(TypeName="int")]
    public required int ArtistId { get; set; }

    [ForeignKey("ArtistId")]
    public virtual required Artist Artist { get; set; }

    public virtual required List<Track> Tracks { get; set; }

}
```

FILE: Artist.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("Artist", Schema = "{{schema}}")]
public class Artist
{
    [Key]
    [Column(TypeName="int")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required int Id { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(120)]
    public string? Name { get; set; }

    public virtual required List<Album> Albums { get; set; }

}
```

FILE: Customer.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("Customer", Schema = "{{schema}}")]
public class Customer
{
    [Key]
    [Column(TypeName="int")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required int Id { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(40)]
    public required string FirstName { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(20)]
    public required string LastName { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(80)]
    public string? Company { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(70)]
    public string? Address { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(40)]
    public string? City { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(40)]
    public string? State { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(40)]
    public string? Country { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(10)]
    public string? PostalCode { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(24)]
    public string? Phone { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(24)]
    public string? Fax { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(60)]
    public required string Email { get; set; }

    [Column(TypeName="int")]
    public int? SupportRepId { get; set; }

    [ForeignKey("SupportRepId")]
    public virtual required Employee SupportRep { get; set; }

    public virtual required List<Invoice> Invoices { get; set; }

}
```

FILE: Employee.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("Employee", Schema = "{{schema}}")]
public class Employee
{
    [Key]
    [Column(TypeName="int")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required int Id { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(20)]
    public required string LastName { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(20)]
    public required string FirstName { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(30)]
    public string? Title { get; set; }

    [Column(TypeName="int")]
    public int? ReportsTo { get; set; }

    [Column(TypeName="datetime")]
    [Precision(3)]
    public DateTime? BirthDate { get; set; }

    [Column(TypeName="datetime")]
    [Precision(3)]
    public DateTime? HireDate { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(70)]
    public string? Address { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(40)]
    public string? City { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(40)]
    public string? State { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(40)]
    public string? Country { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(10)]
    public string? PostalCode { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(24)]
    public string? Phone { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(24)]
    public string? Fax { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(60)]
    public string? Email { get; set; }

    public virtual required List<Employee> InverseReportsToNavigation { get; set; }

    [ForeignKey("ReportsTo")]
    public virtual required Employee ReportsToNavigation { get; set; }

    public virtual required List<Customer> Customers { get; set; }

}
```

FILE: Genre.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("Genre", Schema = "{{schema}}")]
public class Genre
{
    [Key]
    [Column(TypeName="int")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required int Id { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(120)]
    public string? Name { get; set; }

    public virtual required List<Track> Tracks { get; set; }

}
```

FILE: Invoice.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("Invoice", Schema = "{{schema}}")]
public class Invoice
{
    [Key]
    [Column(TypeName="int")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required int Id { get; set; }

    [Column(TypeName="int")]
    public required int CustomerId { get; set; }

    [Column(TypeName="datetime")]
    [Precision(3)]
    public required DateTime InvoiceDate { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(70)]
    public string? BillingAddress { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(40)]
    public string? BillingCity { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(40)]
    public string? BillingState { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(40)]
    public string? BillingCountry { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(10)]
    public string? BillingPostalCode { get; set; }

    [Column(TypeName="decimal")]
    [Precision(10, 2)]
    public required decimal Total { get; set; }

    [ForeignKey("CustomerId")]
    public virtual required Customer Customer { get; set; }

    public virtual required List<InvoiceLine> InvoiceLines { get; set; }

}
```

FILE: InvoiceLine.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("InvoiceLine", Schema = "{{schema}}")]
public class InvoiceLine
{
    [Key]
    [Column(TypeName="int")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required int Id { get; set; }

    [Column(TypeName="int")]
    public required int InvoiceId { get; set; }

    [Column(TypeName="int")]
    public required int TrackId { get; set; }

    [Column(TypeName="decimal")]
    [Precision(10, 2)]
    public required decimal UnitPrice { get; set; }

    [Column(TypeName="int")]
    public required int Quantity { get; set; }

    [ForeignKey("InvoiceId")]
    public virtual required Invoice Invoice { get; set; }

    [ForeignKey("TrackId")]
    public virtual required Track Track { get; set; }

}
```

FILE: MediaType.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("MediaType", Schema = "{{schema}}")]
public class MediaType
{
    [Key]
    [Column(TypeName="int")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required int Id { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(120)]
    public string? Name { get; set; }

    public virtual required List<Track> Tracks { get; set; }

}
```

FILE: Playlist.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("Playlist", Schema = "{{schema}}")]
public class Playlist
{
    [Key]
    [Column(TypeName="int")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required int Id { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(120)]
    public string? Name { get; set; }

    public virtual required List<PlaylistTrack> PlaylistTracks { get; set; }

}
```

FILE: PlaylistTrack.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("PlaylistTrack", Schema = "{{schema}}")]
[PrimaryKey(nameof(PlaylistId), nameof(TrackId))]
public class PlaylistTrack
{
    [Column(TypeName="int")]
    public required int PlaylistId { get; set; }

    [Column(TypeName="int")]
    public required int TrackId { get; set; }

    [ForeignKey("PlaylistId")]
    public virtual required Playlist Playlist { get; set; }

    [ForeignKey("TrackId")]
    public virtual required Track Track { get; set; }

}
```

FILE: Track.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("Track", Schema = "{{schema}}")]
public class Track
{
    [Key]
    [Column(TypeName="int")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required int Id { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(200)]
    public required string Name { get; set; }

    [Column(TypeName="int")]
    public int? AlbumId { get; set; }

    [Column(TypeName="int")]
    public required int MediaTypeId { get; set; }

    [Column(TypeName="int")]
    public int? GenreId { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(220)]
    public string? Composer { get; set; }

    [Column(TypeName="int")]
    public required int Milliseconds { get; set; }

    [Column(TypeName="int")]
    public int? Bytes { get; set; }

    [Column(TypeName="decimal")]
    [Precision(10, 2)]
    public required decimal UnitPrice { get; set; }

    [ForeignKey("AlbumId")]
    public virtual Album? Album { get; set; }

    [ForeignKey("GenreId")]
    public virtual Genre? Genre { get; set; }

    [ForeignKey("MediaTypeId")]
    public virtual MediaType? MediaType { get; set; }

    public virtual required List<InvoiceLine> InvoiceLines { get; set; }

    public virtual required List<PlaylistTrack> PlaylistTracks { get; set; }

}
```

FILE: GetAllQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GetAllQuery
{
public static IQueryable<Album> GetAll(DbContext ctx)
{
    return ctx.Set<Album>();
}
}
```

FILE: GetByIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GetByIdQuery
{
public static IQueryable<Album> GetById(DbContext ctx, int id)
{
    return ctx.Set<Album>()
        .Where(Album => Album.Id == id);
}
}
```

FILE: GetByArtistIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GetByArtistIdQuery
{
public static IQueryable<Album> GetByArtistId(DbContext ctx, int Id)
{
    return ctx.Set<Album>()
        .Where(Album => Album.ArtistId == Id);
}
}
```

FILE: GetAll02Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GetAll02Query
{
public static IQueryable<Artist> GetAll02(DbContext ctx)
{
    return ctx.Set<Artist>();
}
}
```

FILE: GetById02Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GetById02Query
{
public static IQueryable<Artist> GetById02(DbContext ctx, int Id)
{
    return ctx.Set<Artist>()
        .Where(Artist => Artist.Id == Id);
}
}
```

FILE: GetAll03Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GetAll03Query
{
public static IQueryable<Customer> GetAll03(DbContext ctx)
{
    return ctx.Set<Customer>();
}
}
```

FILE: GetById03Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GetById03Query
{
public static IQueryable<Customer> GetById03(DbContext ctx, int Id)
{
    return ctx.Set<Customer>()
        .Where(Customer => Customer.Id == Id);
}
}
```

FILE: GetBySupportRepIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GetBySupportRepIdQuery
{
public static IQueryable<Customer> GetBySupportRepId(DbContext ctx, int Id)
{
    return ctx.Set<Customer>()
        .Where(Customer => Customer.SupportRepId == Id);
}
}
```

FILE: GetAll04Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GetAll04Query
{
public static IQueryable<Employee> GetAll04(DbContext ctx)
{
    return ctx.Set<Employee>();
}
}
```

FILE: GetById04Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GetById04Query
{
public static IQueryable<Employee> GetById04(DbContext ctx, int Id)
{
    return ctx.Set<Employee>()
        .Where(Employee => Employee.Id == Id);
}
}
```

FILE: GetReportsToQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GetReportsToQuery
{
public static IQueryable<Employee> GetReportsTo(DbContext ctx, int Id)
{
    return ctx.Set<Employee>()
        .Where(Employee => Employee.ReportsTo == Id);
}
}
```

FILE: GetDirectReportsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GetDirectReportsQuery
{
public static IQueryable<Employee> GetDirectReports(DbContext ctx, int Id)
{
    return ctx.Set<Employee>()
        .Where(Employee => Employee.ReportsTo == Id);
}
}
```

FILE: GetAll05Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GetAll05Query
{
public static IQueryable<Genre> GetAll05(DbContext ctx)
{
    return ctx.Set<Genre>();
}
}
```

FILE: GetById05Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GetById05Query
{
public static IQueryable<Genre> GetById05(DbContext ctx, int Id)
{
    return ctx.Set<Genre>()
        .Where(Genre => Genre.Id == Id);
}
}
```

FILE: GetAll06Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GetAll06Query
{
public static IQueryable<InvoiceLine> GetAll06(DbContext ctx)
{
    return ctx.Set<InvoiceLine>();
}
}
```

FILE: GetById06Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GetById06Query
{
public static IQueryable<InvoiceLine> GetById06(DbContext ctx, int Id)
{
    return ctx.Set<InvoiceLine>()
        .Where(InvoiceLine => InvoiceLine.Id == Id);
}
}
```

FILE: GetByInvoiceIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GetByInvoiceIdQuery
{
public static IQueryable<InvoiceLine> GetByInvoiceId(DbContext ctx, int Id)
{
    return ctx.Set<InvoiceLine>()
        .Where(InvoiceLine => InvoiceLine.InvoiceId == Id);
}
}
```

FILE: GetByTrackIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GetByTrackIdQuery
{
public static IQueryable<InvoiceLine> GetByTrackId(DbContext ctx, int Id)
{
    return ctx.Set<InvoiceLine>()
        .Where(InvoiceLine => InvoiceLine.TrackId == Id);
}
}
```

FILE: GetAll07Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GetAll07Query
{
public static IQueryable<Invoice> GetAll07(DbContext ctx)
{
    return ctx.Set<Invoice>();
}
}
```

FILE: GetById07Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GetById07Query
{
public static IQueryable<Invoice> GetById07(DbContext ctx, int Id)
{
    return ctx.Set<Invoice>()
        .Where(Invoice => Invoice.Id == Id);
}
}
```

FILE: GetByCustomerIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GetByCustomerIdQuery
{
public static IQueryable<Invoice> GetByCustomerId(DbContext ctx, int Id)
{
    return ctx.Set<Invoice>()
        .Where(Invoice => Invoice.CustomerId == Id);
}
}
```

FILE: GetAll08Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GetAll08Query
{
public static IQueryable<MediaType> GetAll08(DbContext ctx)
{
    return ctx.Set<MediaType>();
}
}
```

FILE: GetById08Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GetById08Query
{
public static IQueryable<MediaType> GetById08(DbContext ctx, int Id)
{
    return ctx.Set<MediaType>()
        .Where(MediaType => MediaType.Id == Id);
}
}
```

FILE: GetAll09Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GetAll09Query
{
public static IQueryable<Playlist> GetAll09(DbContext ctx)
{
    return ctx.Set<Playlist>();
}
}
```

FILE: GetById09Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GetById09Query
{
public static IQueryable<Playlist> GetById09(DbContext ctx, int Id)
{
    return ctx.Set<Playlist>()
        .Where(Playlist => Playlist.Id == Id);
}
}
```

FILE: GetTrackByPlaylistIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GetTrackByPlaylistIdQuery
{
public static IQueryable<Track> GetTrackByPlaylistId(DbContext ctx, int Id)
{
    return ctx.Set<Playlist>()
        .Join(ctx.Set<PlaylistTrack>(), Playlist => Playlist.Id, PlaylistTrack => PlaylistTrack.PlaylistId, (Playlist, PlaylistTrack) => new { Playlist, PlaylistTrack })
        .Join(ctx.Set<Track>(), t => t.PlaylistTrack.TrackId, Track => Track.Id, (t, Track) => new { t.Playlist, t.PlaylistTrack, Track })
        .Where(t => t.Playlist.Id == Id)
        .Select(t => t.Track);
}
}
```

FILE: GetByTrackId02Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GetByTrackId02Query
{
public static IQueryable GetByTrackId02(DbContext ctx, int Id)
{
    return ctx.Set<Playlist>()
        .Join(ctx.Set<PlaylistTrack>(), PL => PL.Id, PLT => PLT.PlaylistId, (PL, PLT) => new { PL, PLT })
        .Where(t => t.PLT.TrackId == Id)
        .Select(t => new { Id = t.PL.Id, Name = t.PL.Name });
}
}
```

FILE: GetAll10Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GetAll10Query
{
public static IQueryable<PlaylistTrack> GetAll10(DbContext ctx)
{
    return ctx.Set<PlaylistTrack>();
}
}
```

FILE: GetByPlaylistIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GetByPlaylistIdQuery
{
public static IQueryable<PlaylistTrack> GetByPlaylistId(DbContext ctx, int Id)
{
    return ctx.Set<PlaylistTrack>()
        .Where(PlaylistTrack => PlaylistTrack.PlaylistId == Id);
}
}
```

FILE: GetByTrackId03Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GetByTrackId03Query
{
public static IQueryable<PlaylistTrack> GetByTrackId03(DbContext ctx, int Id)
{
    return ctx.Set<PlaylistTrack>()
        .Where(PlaylistTrack => PlaylistTrack.TrackId == Id);
}
}
```

FILE: GetAll11Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GetAll11Query
{
public static IQueryable<Track> GetAll11(DbContext ctx)
{
    return ctx.Set<Track>();
}
}
```

FILE: GetById10Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GetById10Query
{
public static IQueryable<Track> GetById10(DbContext ctx, int Id)
{
    return ctx.Set<Track>()
        .Where(Track => Track.Id == Id);
}
}
```

FILE: GetByInvoiceId02Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GetByInvoiceId02Query
{
public static IQueryable GetByInvoiceId02(DbContext ctx, int Id)
{
    return ctx.Set<Track>()
        .Join(ctx.Set<InvoiceLine>(), T => T.Id, IL => IL.TrackId, (T, IL) => new { T, IL })
        .Where(row => row.IL.InvoiceId == Id)
        .Select(row => new { Id = row.T.Id, Name = row.T.Name, AlbumId = row.T.AlbumId, MediaTypeId = row.T.MediaTypeId, GenreId = row.T.GenreId, Composer = row.T.Composer, Milliseconds = row.T.Milliseconds, Bytes = row.T.Bytes, UnitPrice = row.T.UnitPrice });
}
}
```

FILE: GetByPlaylistId02Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GetByPlaylistId02Query
{
public static IQueryable GetByPlaylistId02(DbContext ctx, int Id)
{
    return ctx.Set<Track>()
        .Join(ctx.Set<PlaylistTrack>(), T => T.Id, PLT => PLT.TrackId, (T, PLT) => new { T, PLT })
        .Where(row => row.PLT.PlaylistId == Id)
        .Select(row => new { Id = row.T.Id, Name = row.T.Name, AlbumId = row.T.AlbumId, MediaTypeId = row.T.MediaTypeId, GenreId = row.T.GenreId, Composer = row.T.Composer, Milliseconds = row.T.Milliseconds, Bytes = row.T.Bytes, UnitPrice = row.T.UnitPrice });
}
}
```

FILE: GetByArtistId02Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GetByArtistId02Query
{
public static IQueryable GetByArtistId02(DbContext ctx, int Id)
{
    return ctx.Set<Track>()
        .Join(ctx.Set<Album>(), T => T.AlbumId, A => A.Id, (T, A) => new { T, A })
        .Where(row => row.A.Id == Id)
        .Select(row => new { Id = row.T.Id, Name = row.T.Name, AlbumId = row.T.AlbumId, MediaTypeId = row.T.MediaTypeId, GenreId = row.T.GenreId, Composer = row.T.Composer, Milliseconds = row.T.Milliseconds, Bytes = row.T.Bytes, UnitPrice = row.T.UnitPrice });
}
}
```

FILE: GetByAlbumIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GetByAlbumIdQuery
{
public static IQueryable<Track> GetByAlbumId(DbContext ctx, int Id)
{
    return ctx.Set<Track>()
        .Where(Track => Track.AlbumId == Id);
}
}
```

FILE: GetByGenreIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GetByGenreIdQuery
{
public static IQueryable<Track> GetByGenreId(DbContext ctx, int Id)
{
    return ctx.Set<Track>()
        .Where(Track => Track.GenreId == Id);
}
}
```

FILE: GetByMediaTypeIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Chinook.Domain.Entities;

public static class GetByMediaTypeIdQuery
{
public static IQueryable<Track> GetByMediaTypeId(DbContext ctx, int Id)
{
    return ctx.Set<Track>()
        .Where(Track => Track.MediaTypeId == Id);
}
}
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Reached"
  ],
  "assumptions": [
    "Loss (Album.Id, unit Album.cs, artifact CSharp): The annotation [Key] on the property 'Id' is not read: the source framework carries no mapping in the class, so the reading takes its structure alone and what the annotation states is dropped.",
    "Convention (unit AlbumRepository.cs, artifact CSharp): The class 'AlbumRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit ArtistRepository.cs, artifact CSharp): The class 'ArtistRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit CustomerRepository.cs, artifact CSharp): The class 'CustomerRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit EmployeeRepository.cs, artifact CSharp): The class 'EmployeeRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GenreRepository.cs, artifact CSharp): The class 'GenreRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit InvoiceLineRepository.cs, artifact CSharp): The class 'InvoiceLineRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit InvoiceRepository.cs, artifact CSharp): The class 'InvoiceRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit MediaTypeRepository.cs, artifact CSharp): The class 'MediaTypeRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit PlaylistRepository.cs, artifact CSharp): The class 'PlaylistRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit PlaylistTrackRepository.cs, artifact CSharp): The class 'PlaylistTrackRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit TrackRepository.cs, artifact CSharp): The class 'TrackRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Supplied (Album): Table name 'Album' supplied by the database catalog.",
    "Supplied (Album): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Album.Id): Database type Integer supplied by the database catalog from '{{schema}}.Album'.",
    "Supplied (Album.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Album'.",
    "Supplied (Album.Title): Database type VarChar supplied by the database catalog from '{{schema}}.Album'.",
    "Supplied (Album.Title): Length 160 supplied by the database catalog from '{{schema}}.Album'.",
    "Supplied (Album.Title): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Album'.",
    "Supplied (Album.ArtistId): Database type Integer supplied by the database catalog from '{{schema}}.Album'.",
    "Supplied (Album.ArtistId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Album'.",
    "Supplied (Album): Primary key (Id) supplied by the database catalog from '{{schema}}.Album'.",
    "Supplied (Artist): Table name 'Artist' supplied by the database catalog.",
    "Supplied (Artist): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Artist.Id): Database type Integer supplied by the database catalog from '{{schema}}.Artist'.",
    "Supplied (Artist.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Artist'.",
    "Supplied (Artist.Name): Database type VarChar supplied by the database catalog from '{{schema}}.Artist'.",
    "Supplied (Artist.Name): Length 120 supplied by the database catalog from '{{schema}}.Artist'.",
    "Supplied (Artist.Name): Nullability (NULL) supplied by the database catalog from '{{schema}}.Artist'.",
    "Supplied (Artist): Primary key (Id) supplied by the database catalog from '{{schema}}.Artist'.",
    "Supplied (Customer): Table name 'Customer' supplied by the database catalog.",
    "Supplied (Customer): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Customer.Id): Database type Integer supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.FirstName): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.FirstName): Length 40 supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.FirstName): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.LastName): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.LastName): Length 20 supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.LastName): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Company): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Company): Length 80 supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Company): Nullability (NULL) supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Address): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Address): Length 70 supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Address): Nullability (NULL) supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.City): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.City): Length 40 supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.City): Nullability (NULL) supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.State): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.State): Length 40 supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.State): Nullability (NULL) supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Country): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Country): Length 40 supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Country): Nullability (NULL) supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.PostalCode): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.PostalCode): Length 10 supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.PostalCode): Nullability (NULL) supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Phone): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Phone): Length 24 supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Phone): Nullability (NULL) supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Fax): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Fax): Length 24 supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Fax): Nullability (NULL) supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Email): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Email): Length 60 supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Email): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.SupportRepId): Database type Integer supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.SupportRepId): Nullability (NULL) supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer): Primary key (Id) supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Employee): Table name 'Employee' supplied by the database catalog.",
    "Supplied (Employee): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Employee.Id): Database type Integer supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.LastName): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.LastName): Length 20 supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.LastName): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.FirstName): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.FirstName): Length 20 supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.FirstName): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Title): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Title): Length 30 supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Title): Nullability (NULL) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.ReportsTo): Database type Integer supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.ReportsTo): Nullability (NULL) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.BirthDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.BirthDate): Precision and scale (3, ) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.BirthDate): Nullability (NULL) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.HireDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.HireDate): Precision and scale (3, ) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.HireDate): Nullability (NULL) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Address): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Address): Length 70 supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Address): Nullability (NULL) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.City): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.City): Length 40 supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.City): Nullability (NULL) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.State): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.State): Length 40 supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.State): Nullability (NULL) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Country): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Country): Length 40 supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Country): Nullability (NULL) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.PostalCode): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.PostalCode): Length 10 supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.PostalCode): Nullability (NULL) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Phone): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Phone): Length 24 supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Phone): Nullability (NULL) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Fax): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Fax): Length 24 supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Fax): Nullability (NULL) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Email): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Email): Length 60 supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Email): Nullability (NULL) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee): Primary key (Id) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Genre): Table name 'Genre' supplied by the database catalog.",
    "Supplied (Genre): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Genre.Id): Database type Integer supplied by the database catalog from '{{schema}}.Genre'.",
    "Supplied (Genre.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Genre'.",
    "Supplied (Genre.Name): Database type VarChar supplied by the database catalog from '{{schema}}.Genre'.",
    "Supplied (Genre.Name): Length 120 supplied by the database catalog from '{{schema}}.Genre'.",
    "Supplied (Genre.Name): Nullability (NULL) supplied by the database catalog from '{{schema}}.Genre'.",
    "Supplied (Genre): Primary key (Id) supplied by the database catalog from '{{schema}}.Genre'.",
    "Supplied (Invoice): Table name 'Invoice' supplied by the database catalog.",
    "Supplied (Invoice): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Invoice.Id): Database type Integer supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.CustomerId): Database type Integer supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.CustomerId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.InvoiceDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.InvoiceDate): Precision and scale (3, ) supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.InvoiceDate): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingAddress): Database type VarChar supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingAddress): Length 70 supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingAddress): Nullability (NULL) supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingCity): Database type VarChar supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingCity): Length 40 supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingCity): Nullability (NULL) supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingState): Database type VarChar supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingState): Length 40 supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingState): Nullability (NULL) supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingCountry): Database type VarChar supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingCountry): Length 40 supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingCountry): Nullability (NULL) supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingPostalCode): Database type VarChar supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingPostalCode): Length 10 supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingPostalCode): Nullability (NULL) supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.Total): Database type Decimal supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.Total): Precision and scale (10, 2) supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.Total): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice): Primary key (Id) supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (InvoiceLine): Table name 'InvoiceLine' supplied by the database catalog.",
    "Supplied (InvoiceLine): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (InvoiceLine.Id): Database type Integer supplied by the database catalog from '{{schema}}.InvoiceLine'.",
    "Supplied (InvoiceLine.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.InvoiceLine'.",
    "Supplied (InvoiceLine.InvoiceId): Database type Integer supplied by the database catalog from '{{schema}}.InvoiceLine'.",
    "Supplied (InvoiceLine.InvoiceId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.InvoiceLine'.",
    "Supplied (InvoiceLine.TrackId): Database type Integer supplied by the database catalog from '{{schema}}.InvoiceLine'.",
    "Supplied (InvoiceLine.TrackId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.InvoiceLine'.",
    "Supplied (InvoiceLine.UnitPrice): Database type Decimal supplied by the database catalog from '{{schema}}.InvoiceLine'.",
    "Supplied (InvoiceLine.UnitPrice): Precision and scale (10, 2) supplied by the database catalog from '{{schema}}.InvoiceLine'.",
    "Supplied (InvoiceLine.UnitPrice): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.InvoiceLine'.",
    "Supplied (InvoiceLine.Quantity): Database type Integer supplied by the database catalog from '{{schema}}.InvoiceLine'.",
    "Supplied (InvoiceLine.Quantity): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.InvoiceLine'.",
    "Supplied (InvoiceLine): Primary key (Id) supplied by the database catalog from '{{schema}}.InvoiceLine'.",
    "Supplied (MediaType): Table name 'MediaType' supplied by the database catalog.",
    "Supplied (MediaType): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (MediaType.Id): Database type Integer supplied by the database catalog from '{{schema}}.MediaType'.",
    "Supplied (MediaType.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.MediaType'.",
    "Supplied (MediaType.Name): Database type VarChar supplied by the database catalog from '{{schema}}.MediaType'.",
    "Supplied (MediaType.Name): Length 120 supplied by the database catalog from '{{schema}}.MediaType'.",
    "Supplied (MediaType.Name): Nullability (NULL) supplied by the database catalog from '{{schema}}.MediaType'.",
    "Supplied (MediaType): Primary key (Id) supplied by the database catalog from '{{schema}}.MediaType'.",
    "Supplied (Playlist): Table name 'Playlist' supplied by the database catalog.",
    "Supplied (Playlist): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Playlist.Id): Database type Integer supplied by the database catalog from '{{schema}}.Playlist'.",
    "Supplied (Playlist.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Playlist'.",
    "Supplied (Playlist.Name): Database type VarChar supplied by the database catalog from '{{schema}}.Playlist'.",
    "Supplied (Playlist.Name): Length 120 supplied by the database catalog from '{{schema}}.Playlist'.",
    "Supplied (Playlist.Name): Nullability (NULL) supplied by the database catalog from '{{schema}}.Playlist'.",
    "Supplied (Playlist): Primary key (Id) supplied by the database catalog from '{{schema}}.Playlist'.",
    "Supplied (PlaylistTrack): Table name 'PlaylistTrack' supplied by the database catalog.",
    "Supplied (PlaylistTrack): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (PlaylistTrack.PlaylistId): Database type Integer supplied by the database catalog from '{{schema}}.PlaylistTrack'.",
    "Supplied (PlaylistTrack.PlaylistId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.PlaylistTrack'.",
    "Supplied (PlaylistTrack.TrackId): Database type Integer supplied by the database catalog from '{{schema}}.PlaylistTrack'.",
    "Supplied (PlaylistTrack.TrackId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.PlaylistTrack'.",
    "Supplied (PlaylistTrack): Primary key (PlaylistId, TrackId) supplied by the database catalog from '{{schema}}.PlaylistTrack'.",
    "Supplied (Track): Table name 'Track' supplied by the database catalog.",
    "Supplied (Track): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Track.Id): Database type Integer supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.Name): Database type VarChar supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.Name): Length 200 supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.Name): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.AlbumId): Database type Integer supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.AlbumId): Nullability (NULL) supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.MediaTypeId): Database type Integer supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.MediaTypeId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.GenreId): Database type Integer supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.GenreId): Nullability (NULL) supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.Composer): Database type VarChar supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.Composer): Length 220 supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.Composer): Nullability (NULL) supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.Milliseconds): Database type Integer supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.Milliseconds): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.Bytes): Database type Integer supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.Bytes): Nullability (NULL) supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.UnitPrice): Database type Decimal supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.UnitPrice): Precision and scale (10, 2) supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.UnitPrice): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track): Primary key (Id) supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Album.Artist): Foreign key (ArtistId) towards 'Artist' supplied by the database catalog (FK_AlbumArtistId).",
    "Supplied (Customer.SupportRep): Foreign key (SupportRepId) towards 'Employee' supplied by the database catalog (FK_CustomerSupportRepId).",
    "Supplied (Employee.ReportsToNavigation): Foreign key (ReportsTo) towards 'Employee' supplied by the database catalog (FK_EmployeeReportsTo).",
    "Supplied (Invoice.Customer): Foreign key (CustomerId) towards 'Customer' supplied by the database catalog (FK_InvoiceCustomerId).",
    "Supplied (InvoiceLine.Invoice): Foreign key (InvoiceId) towards 'Invoice' supplied by the database catalog (FK_InvoiceLineInvoiceId).",
    "Supplied (InvoiceLine.Track): Foreign key (TrackId) towards 'Track' supplied by the database catalog (FK_InvoiceLineTrackId).",
    "Supplied (PlaylistTrack.Playlist): Foreign key (PlaylistId) towards 'Playlist' supplied by the database catalog (FK_PlaylistTrackPlaylistId).",
    "Supplied (PlaylistTrack.Track): Foreign key (TrackId) towards 'Track' supplied by the database catalog (FK_PlaylistTrackTrackId).",
    "Supplied (Track.Album): Foreign key (AlbumId) towards 'Album' supplied by the database catalog (FK_TrackAlbumId).",
    "Supplied (Track.Genre): Foreign key (GenreId) towards 'Genre' supplied by the database catalog (FK_TrackGenreId).",
    "Supplied (Track.MediaType): Foreign key (MediaTypeId) towards 'MediaType' supplied by the database catalog (FK_TrackMediaTypeId).",
    "Supplied (PlaylistTrack): The whole primary key of '{{schema}}.PlaylistTrack' consists of two foreign keys, so the entity is marked as a junction table (decisions 005 and 015).",
    "Supplied (Artist.Albums): Inverse one-to-many towards 'Album' over its foreign key (ArtistId) supplied by the database catalog (FK_AlbumArtistId); the source declares the collection, the schema the relation.",
    "Supplied (Employee.Customers): Inverse one-to-many towards 'Customer' over its foreign key (SupportRepId) supplied by the database catalog (FK_CustomerSupportRepId); the source declares the collection, the schema the relation.",
    "Supplied (Customer.Invoices): Inverse one-to-many towards 'Invoice' over its foreign key (CustomerId) supplied by the database catalog (FK_InvoiceCustomerId); the source declares the collection, the schema the relation.",
    "Supplied (Invoice.InvoiceLines): Inverse one-to-many towards 'InvoiceLine' over its foreign key (InvoiceId) supplied by the database catalog (FK_InvoiceLineInvoiceId); the source declares the collection, the schema the relation.",
    "Supplied (Track.InvoiceLines): Inverse one-to-many towards 'InvoiceLine' over its foreign key (TrackId) supplied by the database catalog (FK_InvoiceLineTrackId); the source declares the collection, the schema the relation.",
    "Supplied (Playlist.PlaylistTracks): Inverse one-to-many towards 'PlaylistTrack' over its foreign key (PlaylistId) supplied by the database catalog (FK_PlaylistTrackPlaylistId); the source declares the collection, the schema the relation.",
    "Supplied (Track.PlaylistTracks): Inverse one-to-many towards 'PlaylistTrack' over its foreign key (TrackId) supplied by the database catalog (FK_PlaylistTrackTrackId); the source declares the collection, the schema the relation.",
    "Supplied (Album.Tracks): Inverse one-to-many towards 'Track' over its foreign key (AlbumId) supplied by the database catalog (FK_TrackAlbumId); the source declares the collection, the schema the relation.",
    "Supplied (Genre.Tracks): Inverse one-to-many towards 'Track' over its foreign key (GenreId) supplied by the database catalog (FK_TrackGenreId); the source declares the collection, the schema the relation.",
    "Supplied (MediaType.Tracks): Inverse one-to-many towards 'Track' over its foreign key (MediaTypeId) supplied by the database catalog (FK_TrackMediaTypeId); the source declares the collection, the schema the relation.",
    "Loss (Album): The class Album lists IConvertModel<Album, AlbumApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Album inherits from it - properties, possibly the key - the conversion does not see, and Album is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (Artist): The class Artist lists IConvertModel<Artist, ArtistApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Artist inherits from it - properties, possibly the key - the conversion does not see, and Artist is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (Customer): The class Customer lists IConvertModel<Customer, CustomerApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Customer inherits from it - properties, possibly the key - the conversion does not see, and Customer is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (Employee): The class Employee lists IConvertModel<Employee, EmployeeApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Employee inherits from it - properties, possibly the key - the conversion does not see, and Employee is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (Genre): The class Genre lists IConvertModel<Genre, GenreApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Genre inherits from it - properties, possibly the key - the conversion does not see, and Genre is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (Invoice): The class Invoice lists IConvertModel<Invoice, InvoiceApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Invoice inherits from it - properties, possibly the key - the conversion does not see, and Invoice is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (InvoiceLine): The class InvoiceLine lists IConvertModel<InvoiceLine, InvoiceLineApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what InvoiceLine inherits from it - properties, possibly the key - the conversion does not see, and InvoiceLine is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (MediaType): The class MediaType lists IConvertModel<MediaType, MediaTypeApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what MediaType inherits from it - properties, possibly the key - the conversion does not see, and MediaType is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (Playlist): The class Playlist lists IConvertModel<Playlist, PlaylistApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Playlist inherits from it - properties, possibly the key - the conversion does not see, and Playlist is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (PlaylistTrack): The class PlaylistTrack lists IConvertModel<PlaylistTrack, PlaylistTrackApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what PlaylistTrack inherits from it - properties, possibly the key - the conversion does not see, and PlaylistTrack is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (Track): The class Track lists IConvertModel<Track, TrackApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Track inherits from it - properties, possibly the key - the conversion does not see, and Track is translated with the members it declares itself; if it is an interface, the generated class does not implement it."
  ]
}
```
