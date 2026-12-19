FILE: Album.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Keyless]
public class Album
{
    public required int Id { get; set; }

    public required string Title { get; set; }

    public required int ArtistId { get; set; }

    [NotMapped]
    public virtual required Artist Artist { get; set; }

    [NotMapped]
    public virtual required List<Track> Tracks { get; set; }

}
```

FILE: Artist.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Keyless]
public class Artist
{
    public required int Id { get; set; }

    public string? Name { get; set; }

    [NotMapped]
    public virtual required List<Album> Albums { get; set; }

}
```

FILE: Customer.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Keyless]
public class Customer
{
    public required int Id { get; set; }

    public required string FirstName { get; set; }

    public required string LastName { get; set; }

    public string? Company { get; set; }

    public string? Address { get; set; }

    public string? City { get; set; }

    public string? State { get; set; }

    public string? Country { get; set; }

    public string? PostalCode { get; set; }

    public string? Phone { get; set; }

    public string? Fax { get; set; }

    public required string Email { get; set; }

    public int? SupportRepId { get; set; }

    [NotMapped]
    public virtual required Employee SupportRep { get; set; }

    [NotMapped]
    public virtual required List<Invoice> Invoices { get; set; }

}
```

FILE: Employee.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Keyless]
public class Employee
{
    public required int Id { get; set; }

    public required string LastName { get; set; }

    public required string FirstName { get; set; }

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

    [NotMapped]
    public virtual required Employee ReportsToNavigation { get; set; }

    [NotMapped]
    public virtual required List<Customer> Customers { get; set; }

    [NotMapped]
    public virtual required List<Employee> InverseReportsToNavigation { get; set; }

}
```

FILE: Genre.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Keyless]
public class Genre
{
    public required int Id { get; set; }

    public string? Name { get; set; }

    [NotMapped]
    public virtual required List<Track> Tracks { get; set; }

}
```

FILE: Invoice.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Keyless]
public class Invoice
{
    public required int Id { get; set; }

    public required int CustomerId { get; set; }

    public required DateTime InvoiceDate { get; set; }

    public string? BillingAddress { get; set; }

    public string? BillingCity { get; set; }

    public string? BillingState { get; set; }

    public string? BillingCountry { get; set; }

    public string? BillingPostalCode { get; set; }

    public required decimal Total { get; set; }

    [NotMapped]
    public virtual required Customer Customer { get; set; }

    [NotMapped]
    public virtual required List<InvoiceLine> InvoiceLines { get; set; }

}
```

FILE: InvoiceLine.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Keyless]
public class InvoiceLine
{
    public required int Id { get; set; }

    public required int InvoiceId { get; set; }

    public required int TrackId { get; set; }

    public required decimal UnitPrice { get; set; }

    public required int Quantity { get; set; }

    [NotMapped]
    public virtual required Invoice Invoice { get; set; }

    [NotMapped]
    public virtual required Track Track { get; set; }

}
```

FILE: MediaType.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Keyless]
public class MediaType
{
    public required int Id { get; set; }

    public string? Name { get; set; }

    [NotMapped]
    public virtual required List<Track> Tracks { get; set; }

}
```

FILE: Playlist.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Keyless]
public class Playlist
{
    public required int Id { get; set; }

    public string? Name { get; set; }

    [NotMapped]
    public virtual required List<PlaylistTrack> PlaylistTracks { get; set; }

}
```

FILE: PlaylistTrack.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Keyless]
public class PlaylistTrack
{
    public required int PlaylistId { get; set; }

    public required int TrackId { get; set; }

    [NotMapped]
    public virtual required Playlist Playlist { get; set; }

    [NotMapped]
    public virtual required Track Track { get; set; }

}
```

FILE: Track.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Keyless]
public class Track
{
    public required int Id { get; set; }

    public required string Name { get; set; }

    public int? AlbumId { get; set; }

    public required int MediaTypeId { get; set; }

    public int? GenreId { get; set; }

    public string? Composer { get; set; }

    public required int Milliseconds { get; set; }

    public int? Bytes { get; set; }

    public required decimal UnitPrice { get; set; }

    [NotMapped]
    public virtual Album? Album { get; set; }

    [NotMapped]
    public virtual Genre? Genre { get; set; }

    [NotMapped]
    public virtual MediaType? MediaType { get; set; }

    [NotMapped]
    public virtual required List<InvoiceLine> InvoiceLines { get; set; }

    [NotMapped]
    public virtual required List<PlaylistTrack> PlaylistTracks { get; set; }

}
```

FILE: CSharpQuery.cs | CSharpQuery
```csharp
public static IQueryable<Album> GetAll(DbContext ctx)
{
    return ctx.Set<Album>();
}
```

FILE: CSharpQuery2.cs | CSharpQuery
```csharp
public static IQueryable<Album> GetById(DbContext ctx, int id)
{
    return ctx.Set<Album>()
        .Where(Album => Album.Id == id);
}
```

FILE: CSharpQuery3.cs | CSharpQuery
```csharp
public static IQueryable<Album> GetByArtistId(DbContext ctx, int Id)
{
    return ctx.Set<Album>()
        .Where(Album => Album.ArtistId == Id);
}
```

FILE: CSharpQuery4.cs | CSharpQuery
```csharp
public static IQueryable<Artist> GetAll02(DbContext ctx)
{
    return ctx.Set<Artist>();
}
```

FILE: CSharpQuery5.cs | CSharpQuery
```csharp
public static IQueryable<Artist> GetById02(DbContext ctx, int Id)
{
    return ctx.Set<Artist>()
        .Where(Artist => Artist.Id == Id);
}
```

FILE: CSharpQuery6.cs | CSharpQuery
```csharp
public static IQueryable<Customer> GetAll03(DbContext ctx)
{
    return ctx.Set<Customer>();
}
```

FILE: CSharpQuery7.cs | CSharpQuery
```csharp
public static IQueryable<Customer> GetById03(DbContext ctx, int Id)
{
    return ctx.Set<Customer>()
        .Where(Customer => Customer.Id == Id);
}
```

FILE: CSharpQuery8.cs | CSharpQuery
```csharp
public static IQueryable<Customer> GetBySupportRepId(DbContext ctx, int Id)
{
    return ctx.Set<Customer>()
        .Where(Customer => Customer.SupportRepId == Id);
}
```

FILE: CSharpQuery9.cs | CSharpQuery
```csharp
public static IQueryable<Employee> GetAll04(DbContext ctx)
{
    return ctx.Set<Employee>();
}
```

FILE: CSharpQuery10.cs | CSharpQuery
```csharp
public static IQueryable<Employee> GetById04(DbContext ctx, int Id)
{
    return ctx.Set<Employee>()
        .Where(Employee => Employee.Id == Id);
}
```

FILE: CSharpQuery11.cs | CSharpQuery
```csharp
public static IQueryable<Employee> GetReportsTo(DbContext ctx, int Id)
{
    return ctx.Set<Employee>()
        .Where(Employee => Employee.ReportsTo == Id);
}
```

FILE: CSharpQuery12.cs | CSharpQuery
```csharp
public static IQueryable<Employee> GetDirectReports(DbContext ctx, int Id)
{
    return ctx.Set<Employee>()
        .Where(Employee => Employee.ReportsTo == Id);
}
```

FILE: CSharpQuery13.cs | CSharpQuery
```csharp
public static IQueryable<Genre> GetAll05(DbContext ctx)
{
    return ctx.Set<Genre>();
}
```

FILE: CSharpQuery14.cs | CSharpQuery
```csharp
public static IQueryable<Genre> GetById05(DbContext ctx, int Id)
{
    return ctx.Set<Genre>()
        .Where(Genre => Genre.Id == Id);
}
```

FILE: CSharpQuery15.cs | CSharpQuery
```csharp
public static IQueryable<InvoiceLine> GetAll06(DbContext ctx)
{
    return ctx.Set<InvoiceLine>();
}
```

FILE: CSharpQuery16.cs | CSharpQuery
```csharp
public static IQueryable<InvoiceLine> GetById06(DbContext ctx, int Id)
{
    return ctx.Set<InvoiceLine>()
        .Where(InvoiceLine => InvoiceLine.Id == Id);
}
```

FILE: CSharpQuery17.cs | CSharpQuery
```csharp
public static IQueryable<InvoiceLine> GetByInvoiceId(DbContext ctx, int Id)
{
    return ctx.Set<InvoiceLine>()
        .Where(InvoiceLine => InvoiceLine.InvoiceId == Id);
}
```

FILE: CSharpQuery18.cs | CSharpQuery
```csharp
public static IQueryable<InvoiceLine> GetByTrackId(DbContext ctx, int Id)
{
    return ctx.Set<InvoiceLine>()
        .Where(InvoiceLine => InvoiceLine.TrackId == Id);
}
```

FILE: CSharpQuery19.cs | CSharpQuery
```csharp
public static IQueryable<Invoice> GetAll07(DbContext ctx)
{
    return ctx.Set<Invoice>();
}
```

FILE: CSharpQuery20.cs | CSharpQuery
```csharp
public static IQueryable<Invoice> GetById07(DbContext ctx, int Id)
{
    return ctx.Set<Invoice>()
        .Where(Invoice => Invoice.Id == Id);
}
```

FILE: CSharpQuery21.cs | CSharpQuery
```csharp
public static IQueryable<Invoice> GetByCustomerId(DbContext ctx, int Id)
{
    return ctx.Set<Invoice>()
        .Where(Invoice => Invoice.CustomerId == Id);
}
```

FILE: CSharpQuery22.cs | CSharpQuery
```csharp
public static IQueryable<MediaType> GetAll08(DbContext ctx)
{
    return ctx.Set<MediaType>();
}
```

FILE: CSharpQuery23.cs | CSharpQuery
```csharp
public static IQueryable<MediaType> GetById08(DbContext ctx, int Id)
{
    return ctx.Set<MediaType>()
        .Where(MediaType => MediaType.Id == Id);
}
```

FILE: CSharpQuery24.cs | CSharpQuery
```csharp
public static IQueryable<Playlist> GetAll09(DbContext ctx)
{
    return ctx.Set<Playlist>();
}
```

FILE: CSharpQuery25.cs | CSharpQuery
```csharp
public static IQueryable<Playlist> GetById09(DbContext ctx, int Id)
{
    return ctx.Set<Playlist>()
        .Where(Playlist => Playlist.Id == Id);
}
```

FILE: CSharpQuery26.cs | CSharpQuery
```csharp
public static IQueryable<Track> GetTrackByPlaylistId(DbContext ctx, int Id)
{
    return ctx.Set<Playlist>()
        .Join(ctx.Set<PlaylistTrack>(), Playlist => Playlist.Id, PlaylistTrack => PlaylistTrack.PlaylistId, (Playlist, PlaylistTrack) => new { Playlist, PlaylistTrack })
        .Join(ctx.Set<Track>(), t => t.PlaylistTrack.TrackId, Track => Track.Id, (t, Track) => new { t.Playlist, t.PlaylistTrack, Track })
        .Where(t => t.Playlist.Id == Id)
        .Select(t => t.Track);
}
```

FILE: CSharpQuery27.cs | CSharpQuery
```csharp
public static IQueryable GetByTrackId02(DbContext ctx, int Id)
{
    return ctx.Set<Playlist>()
        .Join(ctx.Set<PlaylistTrack>(), PL => PL.Id, PLT => PLT.PlaylistId, (PL, PLT) => new { PL, PLT })
        .Where(t => t.PLT.TrackId == Id)
        .Select(t => new { Id = t.PL.Id, Name = t.PL.Name });
}
```

FILE: CSharpQuery28.cs | CSharpQuery
```csharp
public static IQueryable<PlaylistTrack> GetAll10(DbContext ctx)
{
    return ctx.Set<PlaylistTrack>();
}
```

FILE: CSharpQuery29.cs | CSharpQuery
```csharp
public static IQueryable<PlaylistTrack> GetByPlaylistId(DbContext ctx, int Id)
{
    return ctx.Set<PlaylistTrack>()
        .Where(PlaylistTrack => PlaylistTrack.PlaylistId == Id);
}
```

FILE: CSharpQuery30.cs | CSharpQuery
```csharp
public static IQueryable<PlaylistTrack> GetByTrackId03(DbContext ctx, int Id)
{
    return ctx.Set<PlaylistTrack>()
        .Where(PlaylistTrack => PlaylistTrack.TrackId == Id);
}
```

FILE: CSharpQuery31.cs | CSharpQuery
```csharp
public static IQueryable<Track> GetAll11(DbContext ctx)
{
    return ctx.Set<Track>();
}
```

FILE: CSharpQuery32.cs | CSharpQuery
```csharp
public static IQueryable<Track> GetById10(DbContext ctx, int Id)
{
    return ctx.Set<Track>()
        .Where(Track => Track.Id == Id);
}
```

FILE: CSharpQuery33.cs | CSharpQuery
```csharp
public static IQueryable GetByInvoiceId02(DbContext ctx, int Id)
{
    return ctx.Set<Track>()
        .Join(ctx.Set<InvoiceLine>(), T => T.Id, IL => IL.TrackId, (T, IL) => new { T, IL })
        .Where(row => row.IL.InvoiceId == Id)
        .Select(row => new { Id = row.T.Id, Name = row.T.Name, AlbumId = row.T.AlbumId, MediaTypeId = row.T.MediaTypeId, GenreId = row.T.GenreId, Composer = row.T.Composer, Milliseconds = row.T.Milliseconds, Bytes = row.T.Bytes, UnitPrice = row.T.UnitPrice });
}
```

FILE: CSharpQuery34.cs | CSharpQuery
```csharp
public static IQueryable GetByPlaylistId02(DbContext ctx, int Id)
{
    return ctx.Set<Track>()
        .Join(ctx.Set<PlaylistTrack>(), T => T.Id, PLT => PLT.TrackId, (T, PLT) => new { T, PLT })
        .Where(row => row.PLT.PlaylistId == Id)
        .Select(row => new { Id = row.T.Id, Name = row.T.Name, AlbumId = row.T.AlbumId, MediaTypeId = row.T.MediaTypeId, GenreId = row.T.GenreId, Composer = row.T.Composer, Milliseconds = row.T.Milliseconds, Bytes = row.T.Bytes, UnitPrice = row.T.UnitPrice });
}
```

FILE: CSharpQuery35.cs | CSharpQuery
```csharp
public static IQueryable GetByArtistId02(DbContext ctx, int Id)
{
    return ctx.Set<Track>()
        .Join(ctx.Set<Album>(), T => T.AlbumId, A => A.Id, (T, A) => new { T, A })
        .Where(row => row.A.Id == Id)
        .Select(row => new { Id = row.T.Id, Name = row.T.Name, AlbumId = row.T.AlbumId, MediaTypeId = row.T.MediaTypeId, GenreId = row.T.GenreId, Composer = row.T.Composer, Milliseconds = row.T.Milliseconds, Bytes = row.T.Bytes, UnitPrice = row.T.UnitPrice });
}
```

FILE: CSharpQuery36.cs | CSharpQuery
```csharp
public static IQueryable<Track> GetByAlbumId(DbContext ctx, int Id)
{
    return ctx.Set<Track>()
        .Where(Track => Track.AlbumId == Id);
}
```

FILE: CSharpQuery37.cs | CSharpQuery
```csharp
public static IQueryable<Track> GetByGenreId(DbContext ctx, int Id)
{
    return ctx.Set<Track>()
        .Where(Track => Track.GenreId == Id);
}
```

FILE: CSharpQuery38.cs | CSharpQuery
```csharp
public static IQueryable<Track> GetByMediaTypeId(DbContext ctx, int Id)
{
    return ctx.Set<Track>()
        .Where(Track => Track.MediaTypeId == Id);
}
```

REPORT:
```json
{
  "model": "tool 2.5.0",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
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
    "Incompleteness: No database connection is configured, so the catalog cannot supply the facts the target could express; missing facts fall back to conventions (decision 015).",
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
    "Loss (Track): The class Track lists IConvertModel<Track, TrackApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Track inherits from it - properties, possibly the key - the conversion does not see, and Track is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Incompleteness (Album.Artist, artifact CSharpEntity): 'Artist' has no key, and EF Core maps no relationship without the key of its principal: over this navigation it would refuse the model, ignore the navigation or invent a foreign key column. The navigation is written [NotMapped]; the key, and with it the navigation, is what the catalog supplies (decisions 015 and 177).",
    "Incompleteness (Album.Tracks, artifact CSharpEntity): 'Track' has no key, and EF Core maps no relationship without the key of its principal: over this navigation it would refuse the model, ignore the navigation or invent a foreign key column. The navigation is written [NotMapped]; the key, and with it the navigation, is what the catalog supplies (decisions 015 and 177).",
    "Incompleteness (Artist.Albums, artifact CSharpEntity): 'Album' has no key, and EF Core maps no relationship without the key of its principal: over this navigation it would refuse the model, ignore the navigation or invent a foreign key column. The navigation is written [NotMapped]; the key, and with it the navigation, is what the catalog supplies (decisions 015 and 177).",
    "Incompleteness (Customer.SupportRep, artifact CSharpEntity): 'Employee' has no key, and EF Core maps no relationship without the key of its principal: over this navigation it would refuse the model, ignore the navigation or invent a foreign key column. The navigation is written [NotMapped]; the key, and with it the navigation, is what the catalog supplies (decisions 015 and 177).",
    "Incompleteness (Customer.Invoices, artifact CSharpEntity): 'Invoice' has no key, and EF Core maps no relationship without the key of its principal: over this navigation it would refuse the model, ignore the navigation or invent a foreign key column. The navigation is written [NotMapped]; the key, and with it the navigation, is what the catalog supplies (decisions 015 and 177).",
    "Incompleteness (Employee.ReportsToNavigation, artifact CSharpEntity): 'Employee' has no key, and EF Core maps no relationship without the key of its principal: over this navigation it would refuse the model, ignore the navigation or invent a foreign key column. The navigation is written [NotMapped]; the key, and with it the navigation, is what the catalog supplies (decisions 015 and 177).",
    "Incompleteness (Employee.Customers, artifact CSharpEntity): 'Customer' has no key, and EF Core maps no relationship without the key of its principal: over this navigation it would refuse the model, ignore the navigation or invent a foreign key column. The navigation is written [NotMapped]; the key, and with it the navigation, is what the catalog supplies (decisions 015 and 177).",
    "Incompleteness (Employee.InverseReportsToNavigation, artifact CSharpEntity): 'Employee' has no key, and EF Core maps no relationship without the key of its principal: over this navigation it would refuse the model, ignore the navigation or invent a foreign key column. The navigation is written [NotMapped]; the key, and with it the navigation, is what the catalog supplies (decisions 015 and 177).",
    "Incompleteness (Genre.Tracks, artifact CSharpEntity): 'Track' has no key, and EF Core maps no relationship without the key of its principal: over this navigation it would refuse the model, ignore the navigation or invent a foreign key column. The navigation is written [NotMapped]; the key, and with it the navigation, is what the catalog supplies (decisions 015 and 177).",
    "Incompleteness (Invoice.Customer, artifact CSharpEntity): 'Customer' has no key, and EF Core maps no relationship without the key of its principal: over this navigation it would refuse the model, ignore the navigation or invent a foreign key column. The navigation is written [NotMapped]; the key, and with it the navigation, is what the catalog supplies (decisions 015 and 177).",
    "Incompleteness (Invoice.InvoiceLines, artifact CSharpEntity): 'InvoiceLine' has no key, and EF Core maps no relationship without the key of its principal: over this navigation it would refuse the model, ignore the navigation or invent a foreign key column. The navigation is written [NotMapped]; the key, and with it the navigation, is what the catalog supplies (decisions 015 and 177).",
    "Incompleteness (InvoiceLine.Invoice, artifact CSharpEntity): 'Invoice' has no key, and EF Core maps no relationship without the key of its principal: over this navigation it would refuse the model, ignore the navigation or invent a foreign key column. The navigation is written [NotMapped]; the key, and with it the navigation, is what the catalog supplies (decisions 015 and 177).",
    "Incompleteness (InvoiceLine.Track, artifact CSharpEntity): 'Track' has no key, and EF Core maps no relationship without the key of its principal: over this navigation it would refuse the model, ignore the navigation or invent a foreign key column. The navigation is written [NotMapped]; the key, and with it the navigation, is what the catalog supplies (decisions 015 and 177).",
    "Incompleteness (MediaType.Tracks, artifact CSharpEntity): 'Track' has no key, and EF Core maps no relationship without the key of its principal: over this navigation it would refuse the model, ignore the navigation or invent a foreign key column. The navigation is written [NotMapped]; the key, and with it the navigation, is what the catalog supplies (decisions 015 and 177).",
    "Incompleteness (Playlist.PlaylistTracks, artifact CSharpEntity): 'PlaylistTrack' has no key, and EF Core maps no relationship without the key of its principal: over this navigation it would refuse the model, ignore the navigation or invent a foreign key column. The navigation is written [NotMapped]; the key, and with it the navigation, is what the catalog supplies (decisions 015 and 177).",
    "Incompleteness (PlaylistTrack.Playlist, artifact CSharpEntity): 'Playlist' has no key, and EF Core maps no relationship without the key of its principal: over this navigation it would refuse the model, ignore the navigation or invent a foreign key column. The navigation is written [NotMapped]; the key, and with it the navigation, is what the catalog supplies (decisions 015 and 177).",
    "Incompleteness (PlaylistTrack.Track, artifact CSharpEntity): 'Track' has no key, and EF Core maps no relationship without the key of its principal: over this navigation it would refuse the model, ignore the navigation or invent a foreign key column. The navigation is written [NotMapped]; the key, and with it the navigation, is what the catalog supplies (decisions 015 and 177).",
    "Incompleteness (Track.Album, artifact CSharpEntity): 'Album' has no key, and EF Core maps no relationship without the key of its principal: over this navigation it would refuse the model, ignore the navigation or invent a foreign key column. The navigation is written [NotMapped]; the key, and with it the navigation, is what the catalog supplies (decisions 015 and 177).",
    "Incompleteness (Track.Genre, artifact CSharpEntity): 'Genre' has no key, and EF Core maps no relationship without the key of its principal: over this navigation it would refuse the model, ignore the navigation or invent a foreign key column. The navigation is written [NotMapped]; the key, and with it the navigation, is what the catalog supplies (decisions 015 and 177).",
    "Incompleteness (Track.MediaType, artifact CSharpEntity): 'MediaType' has no key, and EF Core maps no relationship without the key of its principal: over this navigation it would refuse the model, ignore the navigation or invent a foreign key column. The navigation is written [NotMapped]; the key, and with it the navigation, is what the catalog supplies (decisions 015 and 177).",
    "Incompleteness (Track.InvoiceLines, artifact CSharpEntity): 'InvoiceLine' has no key, and EF Core maps no relationship without the key of its principal: over this navigation it would refuse the model, ignore the navigation or invent a foreign key column. The navigation is written [NotMapped]; the key, and with it the navigation, is what the catalog supplies (decisions 015 and 177).",
    "Incompleteness (Track.PlaylistTracks, artifact CSharpEntity): 'PlaylistTrack' has no key, and EF Core maps no relationship without the key of its principal: over this navigation it would refuse the model, ignore the navigation or invent a foreign key column. The navigation is written [NotMapped]; the key, and with it the navigation, is what the catalog supplies (decisions 015 and 177)."
  ]
}
```
