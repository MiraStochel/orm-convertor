FILE: Album.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace Chinook.Domain.Entities;

public class Album
{
    public Album()
    {
        Tracks = new HashSet<Track>();
    }

    public virtual int Id { get; set; }
    public virtual string Title { get; set; } = null!;
    public virtual int ArtistId { get; set; }
    public virtual Artist Artist { get; set; } = null!;
    public virtual ICollection<Track> Tracks { get; set; }
}
```

FILE: Artist.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace Chinook.Domain.Entities;

public class Artist
{
    public Artist()
    {
        Albums = new HashSet<Album>();
    }

    public virtual int Id { get; set; }
    public virtual string? Name { get; set; }
    public virtual ICollection<Album> Albums { get; set; }
}
```

FILE: Customer.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace Chinook.Domain.Entities;

public class Customer
{
    public Customer()
    {
        Invoices = new HashSet<Invoice>();
    }

    public virtual int Id { get; set; }
    public virtual string FirstName { get; set; } = null!;
    public virtual string LastName { get; set; } = null!;
    public virtual string? Company { get; set; }
    public virtual string? Address { get; set; }
    public virtual string? City { get; set; }
    public virtual string? State { get; set; }
    public virtual string? Country { get; set; }
    public virtual string? PostalCode { get; set; }
    public virtual string? Phone { get; set; }
    public virtual string? Fax { get; set; }
    public virtual string Email { get; set; } = null!;
    public virtual int? SupportRepId { get; set; }
    public virtual Employee SupportRep { get; set; } = null!;
    public virtual ICollection<Invoice> Invoices { get; set; }
}
```

FILE: Employee.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

namespace Chinook.Domain.Entities;

public class Employee
{
    public Employee()
    {
        Customers = new HashSet<Customer>();
        InverseReportsToNavigation = new HashSet<Employee>();
    }

    public virtual int Id { get; set; }
    public virtual string LastName { get; set; } = null!;
    public virtual string FirstName { get; set; } = null!;
    public virtual string? Title { get; set; }
    public virtual int? ReportsTo { get; set; }
    public virtual DateTime? BirthDate { get; set; }
    public virtual DateTime? HireDate { get; set; }
    public virtual string? Address { get; set; }
    public virtual string? City { get; set; }
    public virtual string? State { get; set; }
    public virtual string? Country { get; set; }
    public virtual string? PostalCode { get; set; }
    public virtual string? Phone { get; set; }
    public virtual string? Fax { get; set; }
    public virtual string? Email { get; set; }
    public virtual Employee ReportsToNavigation { get; set; } = null!;
    public virtual ICollection<Customer> Customers { get; set; }
    public virtual ICollection<Employee> InverseReportsToNavigation { get; set; }
}
```

FILE: Genre.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace Chinook.Domain.Entities;

public class Genre
{
    public Genre()
    {
        Tracks = new HashSet<Track>();
    }

    public virtual int Id { get; set; }
    public virtual string? Name { get; set; }
    public virtual ICollection<Track> Tracks { get; set; }
}
```

FILE: Invoice.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

namespace Chinook.Domain.Entities;

public class Invoice
{
    public Invoice()
    {
        InvoiceLines = new HashSet<InvoiceLine>();
    }

    public virtual int Id { get; set; }
    public virtual int CustomerId { get; set; }
    public virtual DateTime InvoiceDate { get; set; }
    public virtual string? BillingAddress { get; set; }
    public virtual string? BillingCity { get; set; }
    public virtual string? BillingState { get; set; }
    public virtual string? BillingCountry { get; set; }
    public virtual string? BillingPostalCode { get; set; }
    public virtual decimal Total { get; set; }
    public virtual Customer Customer { get; set; } = null!;
    public virtual ICollection<InvoiceLine> InvoiceLines { get; set; }
}
```

FILE: InvoiceLine.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

public class InvoiceLine
{
    public virtual int Id { get; set; }
    public virtual int InvoiceId { get; set; }
    public virtual int TrackId { get; set; }
    public virtual decimal UnitPrice { get; set; }
    public virtual int Quantity { get; set; }
    public virtual Invoice Invoice { get; set; } = null!;
    public virtual Track Track { get; set; } = null!;
}
```

FILE: MediaType.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace Chinook.Domain.Entities;

public class MediaType
{
    public MediaType()
    {
        Tracks = new HashSet<Track>();
    }

    public virtual int Id { get; set; }
    public virtual string? Name { get; set; }
    public virtual ICollection<Track> Tracks { get; set; }
}
```

FILE: Playlist.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace Chinook.Domain.Entities;

public class Playlist
{
    public Playlist()
    {
        PlaylistTracks = new HashSet<PlaylistTrack>();
    }

    public virtual int Id { get; set; }
    public virtual string? Name { get; set; }
    public virtual ICollection<PlaylistTrack> PlaylistTracks { get; set; }
}
```

FILE: PlaylistTrack.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

public class PlaylistTrack
{
    public virtual int PlaylistId { get; set; }
    public virtual int TrackId { get; set; }
    public virtual Playlist Playlist { get; set; } = null!;
    public virtual Track Track { get; set; } = null!;
}
```

FILE: Track.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace Chinook.Domain.Entities;

public class Track
{
    public Track()
    {
        InvoiceLines = new HashSet<InvoiceLine>();
        PlaylistTracks = new HashSet<PlaylistTrack>();
    }

    public virtual int Id { get; set; }
    public virtual string Name { get; set; } = null!;
    public virtual int? AlbumId { get; set; }
    public virtual int MediaTypeId { get; set; }
    public virtual int? GenreId { get; set; }
    public virtual string? Composer { get; set; }
    public virtual int Milliseconds { get; set; }
    public virtual int? Bytes { get; set; }
    public virtual decimal UnitPrice { get; set; }
    public virtual Album? Album { get; set; }
    public virtual Genre? Genre { get; set; }
    public virtual MediaType? MediaType { get; set; }
    public virtual ICollection<InvoiceLine> InvoiceLines { get; set; }
    public virtual ICollection<PlaylistTrack> PlaylistTracks { get; set; }
}
```

FILE: Chinook.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Chinook.Domain.Entities">

  <class name="Album" table="Album" schema="{{schema}}">
    <id name="Id">
      <generator class="identity" />
    </id>
    <property name="Title" />
    <property name="ArtistId" />
  </class>

  <class name="Artist" table="Artist" schema="{{schema}}">
    <id name="Id">
      <generator class="identity" />
    </id>
    <property name="Name" />
  </class>

  <class name="Customer" table="Customer" schema="{{schema}}">
    <id name="Id">
      <generator class="identity" />
    </id>
    <property name="FirstName" />
    <property name="LastName" />
    <property name="Company" />
    <property name="Address" />
    <property name="City" />
    <property name="State" />
    <property name="Country" />
    <property name="PostalCode" />
    <property name="Phone" />
    <property name="Fax" />
    <property name="Email" />
    <property name="SupportRepId" />
  </class>

  <class name="Employee" table="Employee" schema="{{schema}}">
    <id name="Id">
      <generator class="identity" />
    </id>
    <property name="LastName" />
    <property name="FirstName" />
    <property name="Title" />
    <property name="ReportsTo" />
    <property name="BirthDate" />
    <property name="HireDate" />
    <property name="Address" />
    <property name="City" />
    <property name="State" />
    <property name="Country" />
    <property name="PostalCode" />
    <property name="Phone" />
    <property name="Fax" />
    <property name="Email" />
  </class>

  <class name="Genre" table="Genre" schema="{{schema}}">
    <id name="Id">
      <generator class="identity" />
    </id>
    <property name="Name" />
  </class>

  <class name="Invoice" table="Invoice" schema="{{schema}}">
    <id name="Id">
      <generator class="identity" />
    </id>
    <property name="CustomerId" />
    <property name="InvoiceDate" />
    <property name="BillingAddress" />
    <property name="BillingCity" />
    <property name="BillingState" />
    <property name="BillingCountry" />
    <property name="BillingPostalCode" />
    <property name="Total" />
  </class>

  <class name="InvoiceLine" table="InvoiceLine" schema="{{schema}}">
    <id name="Id">
      <generator class="identity" />
    </id>
    <property name="InvoiceId" />
    <property name="TrackId" />
    <property name="UnitPrice" />
    <property name="Quantity" />
  </class>

  <class name="MediaType" table="MediaType" schema="{{schema}}">
    <id name="Id">
      <generator class="identity" />
    </id>
    <property name="Name" />
  </class>

  <class name="Playlist" table="Playlist" schema="{{schema}}">
    <id name="Id">
      <generator class="identity" />
    </id>
    <property name="Name" />
  </class>

  <class name="PlaylistTrack" table="PlaylistTrack" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="PlaylistId" />
      <key-property name="TrackId" />
    </composite-id>
  </class>

  <class name="Track" table="Track" schema="{{schema}}">
    <id name="Id">
      <generator class="identity" />
    </id>
    <property name="Name" />
    <property name="AlbumId" />
    <property name="MediaTypeId" />
    <property name="GenreId" />
    <property name="Composer" />
    <property name="Milliseconds" />
    <property name="Bytes" />
    <property name="UnitPrice" />
  </class>

</hibernate-mapping>
```

FILE: AlbumGetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class AlbumGetAll
{
    public static IQueryable<Album> GetAll(ISession session) =>
        session.Query<Album>();
}
```

FILE: AlbumGetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class AlbumGetById
{
    public static IQueryable<Album> GetById(ISession session, int? id) =>
        session.Query<Album>().Where(a => a.Id == id);
}
```

FILE: AlbumGetByArtistId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class AlbumGetByArtistId
{
    public static IQueryable<Album> GetByArtistId(ISession session, int id) =>
        session.Query<Album>().Where(a => a.ArtistId == id);
}
```

FILE: ArtistGetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class ArtistGetAll
{
    public static IQueryable<Artist> GetAll(ISession session) =>
        session.Query<Artist>();
}
```

FILE: ArtistGetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class ArtistGetById
{
    public static IQueryable<Artist> GetById(ISession session, int id) =>
        session.Query<Artist>().Where(a => a.Id == id);
}
```

FILE: CustomerGetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class CustomerGetAll
{
    public static IQueryable<Customer> GetAll(ISession session) =>
        session.Query<Customer>();
}
```

FILE: CustomerGetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class CustomerGetById
{
    public static IQueryable<Customer> GetById(ISession session, int id) =>
        session.Query<Customer>().Where(c => c.Id == id);
}
```

FILE: CustomerGetBySupportRepId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class CustomerGetBySupportRepId
{
    public static IQueryable<Customer> GetBySupportRepId(ISession session, int id) =>
        session.Query<Customer>().Where(c => c.SupportRepId == id);
}
```

FILE: EmployeeGetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class EmployeeGetAll
{
    public static IQueryable<Employee> GetAll(ISession session) =>
        session.Query<Employee>();
}
```

FILE: EmployeeGetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class EmployeeGetById
{
    public static IQueryable<Employee> GetById(ISession session, int id) =>
        session.Query<Employee>().Where(e => e.Id == id);
}
```

FILE: EmployeeGetReportsTo.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class EmployeeGetReportsTo
{
    public static IQueryable<Employee> GetReportsTo(ISession session, int id) =>
        session.Query<Employee>().Where(e => e.ReportsTo == id);
}
```

FILE: EmployeeGetDirectReports.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class EmployeeGetDirectReports
{
    public static IQueryable<Employee> GetDirectReports(ISession session, int id) =>
        session.Query<Employee>().Where(e => e.ReportsTo == id);
}
```

FILE: GenreGetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GenreGetAll
{
    public static IQueryable<Genre> GetAll(ISession session) =>
        session.Query<Genre>();
}
```

FILE: GenreGetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GenreGetById
{
    public static IQueryable<Genre> GetById(ISession session, int id) =>
        session.Query<Genre>().Where(g => g.Id == id);
}
```

FILE: InvoiceGetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class InvoiceGetAll
{
    public static IQueryable<Invoice> GetAll(ISession session) =>
        session.Query<Invoice>();
}
```

FILE: InvoiceGetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class InvoiceGetById
{
    public static IQueryable<Invoice> GetById(ISession session, int id) =>
        session.Query<Invoice>().Where(i => i.Id == id);
}
```

FILE: InvoiceGetByCustomerId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class InvoiceGetByCustomerId
{
    public static IQueryable<Invoice> GetByCustomerId(ISession session, int id) =>
        session.Query<Invoice>().Where(i => i.CustomerId == id);
}
```

FILE: InvoiceLineGetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetAll
{
    public static IQueryable<InvoiceLine> GetAll(ISession session) =>
        session.Query<InvoiceLine>();
}
```

FILE: InvoiceLineGetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetById
{
    public static IQueryable<InvoiceLine> GetById(ISession session, int id) =>
        session.Query<InvoiceLine>().Where(il => il.Id == id);
}
```

FILE: InvoiceLineGetByInvoiceId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetByInvoiceId
{
    public static IQueryable<InvoiceLine> GetByInvoiceId(ISession session, int id) =>
        session.Query<InvoiceLine>().Where(il => il.InvoiceId == id);
}
```

FILE: InvoiceLineGetByTrackId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetByTrackId
{
    public static IQueryable<InvoiceLine> GetByTrackId(ISession session, int id) =>
        session.Query<InvoiceLine>().Where(il => il.TrackId == id);
}
```

FILE: MediaTypeGetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class MediaTypeGetAll
{
    public static IQueryable<MediaType> GetAll(ISession session) =>
        session.Query<MediaType>();
}
```

FILE: MediaTypeGetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class MediaTypeGetById
{
    public static IQueryable<MediaType> GetById(ISession session, int id) =>
        session.Query<MediaType>().Where(m => m.Id == id);
}
```

FILE: PlaylistGetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class PlaylistGetAll
{
    public static IQueryable<Playlist> GetAll(ISession session) =>
        session.Query<Playlist>();
}
```

FILE: PlaylistGetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class PlaylistGetById
{
    public static IQueryable<Playlist> GetById(ISession session, int id) =>
        session.Query<Playlist>().Where(p => p.Id == id);
}
```

FILE: PlaylistGetTrackByPlaylistId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class PlaylistGetTrackByPlaylistId
{
    public static IQueryable<Track> GetTrackByPlaylistId(ISession session, int id) =>
        from p in session.Query<Playlist>()
        from pt in session.Query<PlaylistTrack>()
        from t in session.Query<Track>()
        where p.Id == pt.PlaylistId && pt.TrackId == t.Id && p.Id == id
        select t;
}
```

FILE: PlaylistGetByTrackId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class PlaylistGetByTrackId
{
    public static IQueryable<Playlist> GetByTrackId(ISession session, int id) =>
        from p in session.Query<Playlist>()
        from pt in session.Query<PlaylistTrack>()
        where p.Id == pt.PlaylistId && pt.TrackId == id
        select p;
}
```

FILE: PlaylistTrackGetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackGetAll
{
    public static IQueryable<PlaylistTrack> GetAll(ISession session) =>
        session.Query<PlaylistTrack>();
}
```

FILE: PlaylistTrackGetByPlaylistId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackGetByPlaylistId
{
    public static IQueryable<PlaylistTrack> GetByPlaylistId(ISession session, int id) =>
        session.Query<PlaylistTrack>().Where(pt => pt.PlaylistId == id);
}
```

FILE: PlaylistTrackGetByTrackId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackGetByTrackId
{
    public static IQueryable<PlaylistTrack> GetByTrackId(ISession session, int id) =>
        session.Query<PlaylistTrack>().Where(pt => pt.TrackId == id);
}
```

FILE: TrackGetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class TrackGetAll
{
    public static IQueryable<Track> GetAll(ISession session) =>
        session.Query<Track>();
}
```

FILE: TrackGetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class TrackGetById
{
    public static IQueryable<Track> GetById(ISession session, int id) =>
        session.Query<Track>().Where(t => t.Id == id);
}
```

FILE: TrackGetByInvoiceId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class TrackGetByInvoiceId
{
    public static IQueryable<Track> GetByInvoiceId(ISession session, int id) =>
        from t in session.Query<Track>()
        from il in session.Query<InvoiceLine>()
        where t.Id == il.TrackId && il.InvoiceId == id
        select t;
}
```

FILE: TrackGetByPlaylistId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class TrackGetByPlaylistId
{
    public static IQueryable<Track> GetByPlaylistId(ISession session, int id) =>
        from t in session.Query<Track>()
        from plt in session.Query<PlaylistTrack>()
        where t.Id == plt.TrackId && plt.PlaylistId == id
        select t;
}
```

FILE: TrackGetByArtistId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class TrackGetByArtistId
{
    public static IQueryable<Track> GetByArtistId(ISession session, int id) =>
        from t in session.Query<Track>()
        from a in session.Query<Album>()
        where t.AlbumId == a.Id && a.Id == id
        select t;
}
```

FILE: TrackGetByAlbumId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class TrackGetByAlbumId
{
    public static IQueryable<Track> GetByAlbumId(ISession session, int id) =>
        session.Query<Track>().Where(t => t.AlbumId == id);
}
```

FILE: TrackGetByGenreId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class TrackGetByGenreId
{
    public static IQueryable<Track> GetByGenreId(ISession session, int id) =>
        session.Query<Track>().Where(t => t.GenreId == id);
}
```

FILE: TrackGetByMediaTypeId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class TrackGetByMediaTypeId
{
    public static IQueryable<Track> GetByMediaTypeId(ISession session, int id) =>
        session.Query<Track>().Where(t => t.MediaTypeId == id);
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every table has the columns named as the entity properties, and the primary key column is Id, except PlaylistTrack whose key is the pair (PlaylistId, TrackId). The {{schema}} placeholder is used for every table.",
    "Id columns are identity columns; the generator is only relevant for inserts, which the translation does not perform.",
    "Dapper does not populate navigation properties, so the navigation and collection properties (Artist, Tracks, Customer, Invoices, and so on) are kept as unmapped virtual properties, with the same constructors. Associations are therefore not mapped, and queries join through plain properties with implicit joins.",
    "The Dapper ApiModel, Convert and ConvertAsync members and the Chinook.Domain.Converters and Chinook.Domain.ApiModels usings are dropped, because they are not data access and their types are not supplied.",
    "Each input query is written with the NHibernate LINQ provider. A LINQ query returns IQueryable; where Dapper used QueryFirstOrDefault (GetById methods and EmployeeGetReportsTo), the caller applies FirstOrDefault. For the primary-key lookups the result is at most one row, as in Dapper; for GetReportsTo, which may return several rows, the first row is taken in the order the database returns it, as Dapper does without ORDER BY.",
    "The Dapper query with a null int? argument (AlbumGetById) compares Id with NULL and returns no rows, which the LINQ translation keeps.",
    "Join queries are written as multiple from clauses with a where condition, which is an inner join. Duplicate rows produced by the original joins (for example a track appearing twice in a playlist, or an invoice line repeated for the same track) are produced again, as in the input.",
    "TrackGetByArtistId keeps the input behaviour: it filters on the album identifier (A.Id = @Id) although its name says artist.",
    "InvoiceRepository.GetByEmployeeId only throws NotImplementedException and has no SQL, so it has no query file.",
    "PlaylistTrack uses a composite identifier with mapped=\"true\"; the entity does not override Equals or GetHashCode, so NHibernate compares its identifier by the values of its two key properties.",
    "Properties of non-nullable reference types are declared with the null-forgiving initializer = null!, which keeps the input's non-nullable declarations without compiler warnings.",
    "Property types in the mapping are not stated explicitly; NHibernate infers them from the CLR types, which map to the SQL Server column types of the tables.",
    "Column names in the mapping are the property names; the SQL Server collation SQL_Latin1_General_CP1_CI_AS makes the case difference in the input's InvoiceID and PlayListId spellings irrelevant.",
    "The one mapping document is named Chinook.hbm.xml and holds all eleven classes; the root element has no assembly attribute."
  ]
}
```