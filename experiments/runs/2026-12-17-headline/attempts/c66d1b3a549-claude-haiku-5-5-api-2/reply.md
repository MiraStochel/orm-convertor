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
    public virtual Employee? SupportRep { get; set; }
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
    public virtual Employee? ReportsToNavigation { get; set; }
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="Chinook.Domain.Entities.Album" table="Album" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="Title" column="Title" type="string" length="160" not-null="true" />
    <property name="ArtistId" column="ArtistId" type="int" insert="false" update="false" />
    <many-to-one name="Artist" class="Chinook.Domain.Entities.Artist" column="ArtistId" not-null="true" />
    <set name="Tracks" inverse="true">
      <key column="AlbumId" />
      <one-to-many class="Chinook.Domain.Entities.Track" />
    </set>
  </class>

  <class name="Chinook.Domain.Entities.Artist" table="Artist" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="string" length="120" />
    <set name="Albums" inverse="true">
      <key column="ArtistId" />
      <one-to-many class="Chinook.Domain.Entities.Album" />
    </set>
  </class>

  <class name="Chinook.Domain.Entities.Customer" table="Customer" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="FirstName" column="FirstName" type="string" length="40" not-null="true" />
    <property name="LastName" column="LastName" type="string" length="20" not-null="true" />
    <property name="Company" column="Company" type="string" length="80" />
    <property name="Address" column="Address" type="string" length="70" />
    <property name="City" column="City" type="string" length="40" />
    <property name="State" column="State" type="string" length="40" />
    <property name="Country" column="Country" type="string" length="40" />
    <property name="PostalCode" column="PostalCode" type="string" length="10" />
    <property name="Phone" column="Phone" type="string" length="24" />
    <property name="Fax" column="Fax" type="string" length="24" />
    <property name="Email" column="Email" type="string" length="60" not-null="true" />
    <property name="SupportRepId" column="SupportRepId" type="int" insert="false" update="false" />
    <many-to-one name="SupportRep" class="Chinook.Domain.Entities.Employee" column="SupportRepId" />
    <set name="Invoices" inverse="true">
      <key column="CustomerId" />
      <one-to-many class="Chinook.Domain.Entities.Invoice" />
    </set>
  </class>

  <class name="Chinook.Domain.Entities.Employee" table="Employee" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="LastName" column="LastName" type="string" length="20" not-null="true" />
    <property name="FirstName" column="FirstName" type="string" length="20" not-null="true" />
    <property name="Title" column="Title" type="string" length="30" />
    <property name="ReportsTo" column="ReportsTo" type="int" insert="false" update="false" />
    <property name="BirthDate" column="BirthDate" type="DateTime" />
    <property name="HireDate" column="HireDate" type="DateTime" />
    <property name="Address" column="Address" type="string" length="70" />
    <property name="City" column="City" type="string" length="40" />
    <property name="State" column="State" type="string" length="40" />
    <property name="Country" column="Country" type="string" length="40" />
    <property name="PostalCode" column="PostalCode" type="string" length="10" />
    <property name="Phone" column="Phone" type="string" length="24" />
    <property name="Fax" column="Fax" type="string" length="24" />
    <property name="Email" column="Email" type="string" length="60" />
    <many-to-one name="ReportsToNavigation" class="Chinook.Domain.Entities.Employee" column="ReportsTo" />
    <set name="Customers" inverse="true">
      <key column="SupportRepId" />
      <one-to-many class="Chinook.Domain.Entities.Customer" />
    </set>
    <set name="InverseReportsToNavigation" inverse="true">
      <key column="ReportsTo" />
      <one-to-many class="Chinook.Domain.Entities.Employee" />
    </set>
  </class>

  <class name="Chinook.Domain.Entities.Genre" table="Genre" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="string" length="120" />
    <set name="Tracks" inverse="true">
      <key column="GenreId" />
      <one-to-many class="Chinook.Domain.Entities.Track" />
    </set>
  </class>

  <class name="Chinook.Domain.Entities.Invoice" table="Invoice" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="CustomerId" column="CustomerId" type="int" insert="false" update="false" />
    <property name="InvoiceDate" column="InvoiceDate" type="DateTime" not-null="true" />
    <property name="BillingAddress" column="BillingAddress" type="string" length="70" />
    <property name="BillingCity" column="BillingCity" type="string" length="40" />
    <property name="BillingState" column="BillingState" type="string" length="40" />
    <property name="BillingCountry" column="BillingCountry" type="string" length="40" />
    <property name="BillingPostalCode" column="BillingPostalCode" type="string" length="10" />
    <property name="Total" column="Total" type="decimal" precision="10" scale="2" not-null="true" />
    <many-to-one name="Customer" class="Chinook.Domain.Entities.Customer" column="CustomerId" not-null="true" />
    <set name="InvoiceLines" inverse="true">
      <key column="InvoiceId" />
      <one-to-many class="Chinook.Domain.Entities.InvoiceLine" />
    </set>
  </class>

  <class name="Chinook.Domain.Entities.InvoiceLine" table="InvoiceLine" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="InvoiceId" column="InvoiceId" type="int" insert="false" update="false" />
    <property name="TrackId" column="TrackId" type="int" insert="false" update="false" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" precision="10" scale="2" not-null="true" />
    <property name="Quantity" column="Quantity" type="int" not-null="true" />
    <many-to-one name="Invoice" class="Chinook.Domain.Entities.Invoice" column="InvoiceId" not-null="true" />
    <many-to-one name="Track" class="Chinook.Domain.Entities.Track" column="TrackId" not-null="true" />
  </class>

  <class name="Chinook.Domain.Entities.MediaType" table="MediaType" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="string" length="120" />
    <set name="Tracks" inverse="true">
      <key column="MediaTypeId" />
      <one-to-many class="Chinook.Domain.Entities.Track" />
    </set>
  </class>

  <class name="Chinook.Domain.Entities.Playlist" table="Playlist" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="string" length="120" />
    <set name="PlaylistTracks" inverse="true">
      <key column="PlaylistId" />
      <one-to-many class="Chinook.Domain.Entities.PlaylistTrack" />
    </set>
  </class>

  <class name="Chinook.Domain.Entities.PlaylistTrack" table="PlaylistTrack" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="PlaylistId" column="PlaylistId" type="int" />
      <key-property name="TrackId" column="TrackId" type="int" />
    </composite-id>
    <many-to-one name="Playlist" class="Chinook.Domain.Entities.Playlist" column="PlaylistId" insert="false" update="false" not-null="true" />
    <many-to-one name="Track" class="Chinook.Domain.Entities.Track" column="TrackId" insert="false" update="false" not-null="true" />
  </class>

  <class name="Chinook.Domain.Entities.Track" table="Track" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="string" length="200" not-null="true" />
    <property name="AlbumId" column="AlbumId" type="int" insert="false" update="false" />
    <property name="MediaTypeId" column="MediaTypeId" type="int" insert="false" update="false" />
    <property name="GenreId" column="GenreId" type="int" insert="false" update="false" />
    <property name="Composer" column="Composer" type="string" length="220" />
    <property name="Milliseconds" column="Milliseconds" type="int" not-null="true" />
    <property name="Bytes" column="Bytes" type="int" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" precision="10" scale="2" not-null="true" />
    <many-to-one name="Album" class="Chinook.Domain.Entities.Album" column="AlbumId" />
    <many-to-one name="Genre" class="Chinook.Domain.Entities.Genre" column="GenreId" />
    <many-to-one name="MediaType" class="Chinook.Domain.Entities.MediaType" column="MediaTypeId" not-null="true" />
    <set name="InvoiceLines" inverse="true">
      <key column="TrackId" />
      <one-to-many class="Chinook.Domain.Entities.InvoiceLine" />
    </set>
    <set name="PlaylistTracks" inverse="true">
      <key column="TrackId" />
      <one-to-many class="Chinook.Domain.Entities.PlaylistTrack" />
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
    public static IQueryable<Album> GetAll(ISession session) => session.Query<Album>();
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
    public static IQueryable<Artist> GetAll(ISession session) => session.Query<Artist>();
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
    public static IQueryable<Customer> GetAll(ISession session) => session.Query<Customer>();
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
    public static IQueryable<Employee> GetAll(ISession session) => session.Query<Employee>();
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
        session.Query<Employee>().Where(e => e.Id == id);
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
    public static IQueryable<Genre> GetAll(ISession session) => session.Query<Genre>();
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
    public static IQueryable<Invoice> GetAll(ISession session) => session.Query<Invoice>();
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

FILE: InvoiceGetByEmployeeId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class InvoiceGetByEmployeeId
{
    public static IQueryable<Invoice> GetByEmployeeId(ISession session, int id) =>
        session.Query<Invoice>().Where(i =>
            session.Query<Customer>().Any(c => c.Id == i.CustomerId && c.SupportRepId == 5));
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
    public static IQueryable<InvoiceLine> GetAll(ISession session) => session.Query<InvoiceLine>();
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
        session.Query<InvoiceLine>().Where(l => l.Id == id);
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
        session.Query<InvoiceLine>().Where(a => a.InvoiceId == id);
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
        session.Query<InvoiceLine>().Where(a => a.TrackId == id);
}
```

FILE: MediaTypeGetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class MediaTypeGetAll
{
    public static IQueryable<MediaType> GetAll(ISession session) => session.Query<MediaType>();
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
    public static IQueryable<Playlist> GetAll(ISession session) => session.Query<Playlist>();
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

FILE: PlaylistGetByTrackId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class PlaylistGetByTrackId
{
    public static IQueryable<Playlist> GetByTrackId(ISession session, int id) =>
        session.Query<Playlist>().Where(c => c.PlaylistTracks.Any(o => o.TrackId == id));
}
```

FILE: TrackGetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class TrackGetAll
{
    public static IQueryable<Track> GetAll(ISession session) => session.Query<Track>();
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

FILE: TrackGetByAlbumId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class TrackGetByAlbumId
{
    public static IQueryable<Track> GetByAlbumId(ISession session, int id) =>
        session.Query<Track>().Where(a => a.AlbumId == id);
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
        session.Query<Track>().Where(a => a.GenreId == id);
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
        session.Query<Track>().Where(a => a.MediaTypeId == id);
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
        session.Query<Track>().Where(t =>
            session.Query<PlaylistTrack>().Any(p => p.TrackId == t.Id && p.PlaylistId == id));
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
        session.Query<Track>().Where(t =>
            session.Query<Album>().Any(a => a.Id == t.AlbumId && a.ArtistId == 5));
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
        session.Query<Track>().Where(c => c.InvoiceLines.Any(o => o.InvoiceId == id));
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
    "Entity namespace kept as in the input: Chinook.Domain.Entities; the query files use the same namespace, as the rules ask for the entity namespace.",
    "Dropped from the entity classes: the IConvertModel interface, the Convert and ConvertAsync methods, and the ApiModel, Converter and System.Text.Json usings. They belong to conversion code outside the data access, and their types are not part of the input.",
    "Every mapped property is public virtual, including Id; non-nullable reference properties carry = null! so the classes compile without warnings. Navigations that the database allows to be empty (Customer.SupportRep, Employee.ReportsToNavigation, Track.Album, Track.Genre, Track.MediaType) are typed nullable.",
    "Each foreign key column is mapped twice, which NHibernate allows only when one mapping is read-only: the scalar FK property (ArtistId, SupportRepId, ReportsTo, CustomerId, InvoiceId, TrackId, AlbumId, MediaTypeId, GenreId) is mapped with insert=false and update=false, and the many-to-one navigation writes the column. The translation is read-only in practice; no writes are translated.",
    "PlaylistTrack uses a composite id with mapped=true, so the entity is its own identifier; the composite-id key properties are writable and the many-to-one navigations to Playlist and Track are read-only (insert=false, update=false). PlaylistTrack overrides Equals and GetHashCode over PlaylistId and TrackId.",
    "All ids are assigned (generator class assigned), because the tables have no identity column.",
    "Types: NVARCHAR columns map to string with their length, DATETIME to DateTime, NUMERIC(10,2) to decimal with precision 10 and scale 2, INT to int, and nullable columns to nullable CLR types.",
    "Collections are mapped as sets with inverse=true on the one-to-many side and are lazy by default, which matches the HashSet initialisation in the constructors.",
    "The mapping is one file, Chinook.hbm.xml, with full class names and no assembly attribute, as the caller supplies the assembly. Every table is qualified with the schema placeholder {{schema}}.",
    "Query methods are named by the repository method names, but each file's class is named after its entity and method (for example AlbumGetAll.GetAll), because many repositories share the names GetAll and GetById and the classes must be unique within the assembly.",
    "Each query is written with the LINQ provider (session.Query<T>()), returns IQueryable<T> and is not executed; the caller runs it (for example ToList, SingleOrDefault or Count). Thus there are no HQL or SQL files.",
    "FindAsync (GetById, GetReportsTo) is translated as a filter on Id returning the same single row; the caller must take the single result (SingleOrDefault) to mirror FindAsync. The Album.GetById parameter is int? as in the input; a null id yields no rows here, whereas EF FindAsync with a null key fails.",
    "AsNoTrackingWithIdentityResolution has no NHibernate counterpart in the query files; the session tracks the entities it loads. The rows returned are the same, but the entity instances are session-managed.",
    "The literal 5 of the input is kept in InvoiceGetByEmployeeId and TrackGetByArtistId. Their id parameter is therefore unused, as in the input.",
    "The rewritten queries of the input (InvoiceRepository.GetByEmployeeId, TrackRepository.GetByPlaylistId, TrackRepository.GetByArtistId) are translated in their rewritten form, which is equivalent to the original SelectMany/projection forms.",
    "The nested session.Query<T>() inside Any lambdas is assumed to be supported by the NHibernate 5.7 LINQ provider as a correlated subquery.",
    "The write methods of the input (Exists, Add, Update, Delete) and the faulty GetToReports are not translated, as the input notes state.",
    "Rows are not ordered, as in the input, where no ordering is given."
  ]
}
```