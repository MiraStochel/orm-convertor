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
using System;

namespace Chinook.Domain.Entities;

public class PlaylistTrack
{
    public virtual int PlaylistId { get; set; }
    public virtual int TrackId { get; set; }
    public virtual Playlist Playlist { get; set; } = null!;
    public virtual Track Track { get; set; } = null!;

    public override bool Equals(object? obj) =>
        obj is PlaylistTrack other && PlaylistId == other.PlaylistId && TrackId == other.TrackId;

    public override int GetHashCode() => HashCode.Combine(PlaylistId, TrackId);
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
    <id name="Id" column="Id">
      <generator class="identity" />
    </id>
    <property name="Title" column="Title" />
    <property name="ArtistId" column="ArtistId" />
    <many-to-one name="Artist" column="ArtistId" insert="false" update="false" />
    <set name="Tracks" inverse="true">
      <key column="AlbumId" />
      <one-to-many class="Track" />
    </set>
  </class>

  <class name="Artist" table="Artist" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" />
    <set name="Albums" inverse="true">
      <key column="ArtistId" />
      <one-to-many class="Album" />
    </set>
  </class>

  <class name="Customer" table="Customer" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="identity" />
    </id>
    <property name="FirstName" column="FirstName" />
    <property name="LastName" column="LastName" />
    <property name="Company" column="Company" />
    <property name="Address" column="Address" />
    <property name="City" column="City" />
    <property name="State" column="State" />
    <property name="Country" column="Country" />
    <property name="PostalCode" column="PostalCode" />
    <property name="Phone" column="Phone" />
    <property name="Fax" column="Fax" />
    <property name="Email" column="Email" />
    <property name="SupportRepId" column="SupportRepId" />
    <many-to-one name="SupportRep" column="SupportRepId" insert="false" update="false" />
    <set name="Invoices" inverse="true">
      <key column="CustomerId" />
      <one-to-many class="Invoice" />
    </set>
  </class>

  <class name="Employee" table="Employee" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="identity" />
    </id>
    <property name="LastName" column="LastName" />
    <property name="FirstName" column="FirstName" />
    <property name="Title" column="Title" />
    <property name="ReportsTo" column="ReportsTo" />
    <many-to-one name="ReportsToNavigation" column="ReportsTo" insert="false" update="false" />
    <property name="BirthDate" column="BirthDate" />
    <property name="HireDate" column="HireDate" />
    <property name="Address" column="Address" />
    <property name="City" column="City" />
    <property name="State" column="State" />
    <property name="Country" column="Country" />
    <property name="PostalCode" column="PostalCode" />
    <property name="Phone" column="Phone" />
    <property name="Fax" column="Fax" />
    <property name="Email" column="Email" />
    <set name="Customers" inverse="true">
      <key column="SupportRepId" />
      <one-to-many class="Customer" />
    </set>
    <set name="InverseReportsToNavigation" inverse="true">
      <key column="ReportsTo" />
      <one-to-many class="Employee" />
    </set>
  </class>

  <class name="Genre" table="Genre" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" />
    <set name="Tracks" inverse="true">
      <key column="GenreId" />
      <one-to-many class="Track" />
    </set>
  </class>

  <class name="Invoice" table="Invoice" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="identity" />
    </id>
    <property name="CustomerId" column="CustomerId" />
    <many-to-one name="Customer" column="CustomerId" insert="false" update="false" />
    <property name="InvoiceDate" column="InvoiceDate" />
    <property name="BillingAddress" column="BillingAddress" />
    <property name="BillingCity" column="BillingCity" />
    <property name="BillingState" column="BillingState" />
    <property name="BillingCountry" column="BillingCountry" />
    <property name="BillingPostalCode" column="BillingPostalCode" />
    <property name="Total" column="Total" />
    <set name="InvoiceLines" inverse="true">
      <key column="InvoiceId" />
      <one-to-many class="InvoiceLine" />
    </set>
  </class>

  <class name="InvoiceLine" table="InvoiceLine" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="identity" />
    </id>
    <property name="InvoiceId" column="InvoiceId" />
    <many-to-one name="Invoice" column="InvoiceId" insert="false" update="false" />
    <property name="TrackId" column="TrackId" />
    <many-to-one name="Track" column="TrackId" insert="false" update="false" />
    <property name="UnitPrice" column="UnitPrice" />
    <property name="Quantity" column="Quantity" />
  </class>

  <class name="MediaType" table="MediaType" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" />
    <set name="Tracks" inverse="true">
      <key column="MediaTypeId" />
      <one-to-many class="Track" />
    </set>
  </class>

  <class name="Playlist" table="Playlist" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" />
    <set name="PlaylistTracks" inverse="true">
      <key column="PlaylistId" />
      <one-to-many class="PlaylistTrack" />
    </set>
  </class>

  <class name="PlaylistTrack" table="PlaylistTrack" schema="{{schema}}">
    <composite-id>
      <key-property name="PlaylistId" column="PlaylistId" />
      <key-property name="TrackId" column="TrackId" />
    </composite-id>
    <many-to-one name="Playlist" column="PlaylistId" insert="false" update="false" />
    <many-to-one name="Track" column="TrackId" insert="false" update="false" />
  </class>

  <class name="Track" table="Track" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" />
    <property name="AlbumId" column="AlbumId" />
    <many-to-one name="Album" column="AlbumId" insert="false" update="false" />
    <property name="MediaTypeId" column="MediaTypeId" />
    <many-to-one name="MediaType" column="MediaTypeId" insert="false" update="false" />
    <property name="GenreId" column="GenreId" />
    <many-to-one name="Genre" column="GenreId" insert="false" update="false" />
    <property name="Composer" column="Composer" />
    <property name="Milliseconds" column="Milliseconds" />
    <property name="Bytes" column="Bytes" />
    <property name="UnitPrice" column="UnitPrice" />
    <set name="InvoiceLines" inverse="true">
      <key column="TrackId" />
      <one-to-many class="InvoiceLine" />
    </set>
    <set name="PlaylistTracks" inverse="true">
      <key column="TrackId" />
      <one-to-many class="PlaylistTrack" />
    </set>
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
        session.Query<Employee>().Where(e => e.ReportsTo == id).Take(1);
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
        session.Query<PlaylistTrack>()
            .Where(pt => pt.PlaylistId == id)
            .Select(pt => pt.Track);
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
        session.Query<PlaylistTrack>()
            .Where(pt => pt.TrackId == id)
            .Select(pt => pt.Playlist);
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
        session.Query<InvoiceLine>()
            .Where(il => il.InvoiceId == id)
            .Select(il => il.Track);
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
        session.Query<PlaylistTrack>()
            .Where(pt => pt.PlaylistId == id)
            .Select(pt => pt.Track);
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
        session.Query<Track>().Where(t => t.AlbumId == id);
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
  "model": "Claude, made by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Queries are written with NHibernate's LINQ provider, so no HQL or SQL files are produced. Each query method returns IQueryable<T> without executing it; the caller applies FirstOrDefault, ToList or similar where Dapper returned a single row or a list.",
    "Invoice.GetByEmployeeId is not translated: in the input it only throws NotImplementedException and contains no query.",
    "Track.GetByArtistId keeps the input's behaviour: its SQL joins Album and filters on A.Id, which is the album id, so it is translated as t.AlbumId == id. It returns the same rows as GetByAlbumId.",
    "Employee.GetReportsTo returned the first row of an unordered result in Dapper; the translation adds Take(1) to keep that single-row result shape. The query has no ORDER BY, so which row is first is not fixed, as in the input.",
    "The corrections already present in the input excerpts are used: Customer.GetBySupportRepId filters on SupportRepId, and Playlist.GetTrackByPlaylistId and Playlist.GetByTrackId use Playlist.Id.",
    "Joins are translated as a select from the joined side (for example InvoiceLine filtered, then Select(il => il.Track)), so duplicate rows that the SQL join produces are kept, as Dapper returned them.",
    "Track.GetByPlaylistId uses the property PlaylistId of PlaylistTrack; the input SQL writes PlayListId, which SQL Server matches case-insensitively to the same column.",
    "The entity and query namespace is Chinook.Domain.Entities, which is the namespace of the input entity classes. The mapping root uses a namespace attribute with that name instead of an assembly attribute.",
    "Foreign-key columns are mapped as writable scalar properties (for example ArtistId, InvoiceId, TrackId) and the navigation properties as many-to-one with insert=\"false\" update=\"false\" on the same column. The collections are mapped as inverse sets; no query uses them.",
    "PlaylistTrack has the composite key (PlaylistId, TrackId), so it is mapped with composite-id and given Equals and GetHashCode overrides based on that key.",
    "Id columns use the identity generator, which is the SQL Server identity; the translation only reads, so the generator has no effect on the queries.",
    "Convert and ConvertAsync methods, IConvertModel and the ApiModels types were removed, since they depend on types outside this translation.",
    "The Dapper Invoice.GetAll used a second connection for its query; the translation has one session, which returns the same rows.",
    "Column types and lengths are not given in the mapping, so NHibernate uses its defaults for strings, decimals and dates; this does not change which rows are returned.",
    "Comparisons with a nullable id parameter (Album.GetById takes int? id) follow SQL semantics as in Dapper: a null id matches no row.",
    "The code was not compiled or run against a database; the output is written from the input alone."
  ]
}
```