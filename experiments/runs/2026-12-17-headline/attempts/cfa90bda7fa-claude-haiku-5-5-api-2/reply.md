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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Chinook.Domain.Entities" default-lazy="true">

  <class name="Album" table="Album" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="native" />
    </id>
    <property name="Title" type="string" length="160" not-null="true" />
    <property name="ArtistId" type="int" insert="false" update="false" />
    <many-to-one name="Artist" class="Artist" column="ArtistId" not-null="true" />
    <set name="Tracks" inverse="true" lazy="true">
      <key column="AlbumId" />
      <one-to-many class="Track" />
    </set>
  </class>

  <class name="Artist" table="Artist" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="native" />
    </id>
    <property name="Name" type="string" length="120" />
    <set name="Albums" inverse="true" lazy="true">
      <key column="ArtistId" />
      <one-to-many class="Album" />
    </set>
  </class>

  <class name="Customer" table="Customer" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="native" />
    </id>
    <property name="FirstName" type="string" length="40" not-null="true" />
    <property name="LastName" type="string" length="20" not-null="true" />
    <property name="Company" type="string" length="80" />
    <property name="Address" type="string" length="70" />
    <property name="City" type="string" length="40" />
    <property name="State" type="string" length="40" />
    <property name="Country" type="string" length="40" />
    <property name="PostalCode" type="string" length="10" />
    <property name="Phone" type="string" length="24" />
    <property name="Fax" type="string" length="24" />
    <property name="Email" type="string" length="60" not-null="true" />
    <property name="SupportRepId" type="int" insert="false" update="false" />
    <many-to-one name="SupportRep" class="Employee" column="SupportRepId" />
    <set name="Invoices" inverse="true" lazy="true">
      <key column="CustomerId" />
      <one-to-many class="Invoice" />
    </set>
  </class>

  <class name="Employee" table="Employee" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="native" />
    </id>
    <property name="LastName" type="string" length="20" not-null="true" />
    <property name="FirstName" type="string" length="20" not-null="true" />
    <property name="Title" type="string" length="30" />
    <property name="ReportsTo" type="int" insert="false" update="false" />
    <property name="BirthDate" type="DateTime" />
    <property name="HireDate" type="DateTime" />
    <property name="Address" type="string" length="70" />
    <property name="City" type="string" length="40" />
    <property name="State" type="string" length="40" />
    <property name="Country" type="string" length="40" />
    <property name="PostalCode" type="string" length="10" />
    <property name="Phone" type="string" length="24" />
    <property name="Fax" type="string" length="24" />
    <property name="Email" type="string" length="60" />
    <many-to-one name="ReportsToNavigation" class="Employee" column="ReportsTo" />
    <set name="Customers" inverse="true" lazy="true">
      <key column="SupportRepId" />
      <one-to-many class="Customer" />
    </set>
    <set name="InverseReportsToNavigation" inverse="true" lazy="true">
      <key column="ReportsTo" />
      <one-to-many class="Employee" />
    </set>
  </class>

  <class name="Genre" table="Genre" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="native" />
    </id>
    <property name="Name" type="string" length="120" />
    <set name="Tracks" inverse="true" lazy="true">
      <key column="GenreId" />
      <one-to-many class="Track" />
    </set>
  </class>

  <class name="Invoice" table="Invoice" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="native" />
    </id>
    <property name="CustomerId" type="int" insert="false" update="false" />
    <property name="InvoiceDate" type="DateTime" not-null="true" />
    <property name="BillingAddress" type="string" length="70" />
    <property name="BillingCity" type="string" length="40" />
    <property name="BillingState" type="string" length="40" />
    <property name="BillingCountry" type="string" length="40" />
    <property name="BillingPostalCode" type="string" length="10" />
    <property name="Total" type="decimal" not-null="true">
      <column name="Total" precision="10" scale="2" />
    </property>
    <many-to-one name="Customer" class="Customer" column="CustomerId" not-null="true" />
    <set name="InvoiceLines" inverse="true" lazy="true">
      <key column="InvoiceId" />
      <one-to-many class="InvoiceLine" />
    </set>
  </class>

  <class name="InvoiceLine" table="InvoiceLine" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="native" />
    </id>
    <property name="InvoiceId" type="int" insert="false" update="false" />
    <property name="TrackId" type="int" insert="false" update="false" />
    <property name="UnitPrice" type="decimal" not-null="true">
      <column name="UnitPrice" precision="10" scale="2" />
    </property>
    <property name="Quantity" type="int" not-null="true" />
    <many-to-one name="Invoice" class="Invoice" column="InvoiceId" not-null="true" />
    <many-to-one name="Track" class="Track" column="TrackId" not-null="true" />
  </class>

  <class name="MediaType" table="MediaType" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="native" />
    </id>
    <property name="Name" type="string" length="120" />
    <set name="Tracks" inverse="true" lazy="true">
      <key column="MediaTypeId" />
      <one-to-many class="Track" />
    </set>
  </class>

  <class name="Playlist" table="Playlist" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="native" />
    </id>
    <property name="Name" type="string" length="120" />
    <set name="PlaylistTracks" inverse="true" lazy="true">
      <key column="PlaylistId" />
      <one-to-many class="PlaylistTrack" />
    </set>
  </class>

  <class name="PlaylistTrack" table="PlaylistTrack" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="PlaylistId" column="PlaylistId" type="int" />
      <key-property name="TrackId" column="TrackId" type="int" />
    </composite-id>
    <many-to-one name="Playlist" class="Playlist" column="PlaylistId" insert="false" update="false" not-null="true" />
    <many-to-one name="Track" class="Track" column="TrackId" insert="false" update="false" not-null="true" />
  </class>

  <class name="Track" table="Track" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="native" />
    </id>
    <property name="Name" type="string" length="200" not-null="true" />
    <property name="AlbumId" type="int" insert="false" update="false" />
    <property name="MediaTypeId" type="int" insert="false" update="false" not-null="true" />
    <property name="GenreId" type="int" insert="false" update="false" />
    <property name="Composer" type="string" length="220" />
    <property name="Milliseconds" type="int" not-null="true" />
    <property name="Bytes" type="int" />
    <property name="UnitPrice" type="decimal" not-null="true">
      <column name="UnitPrice" precision="10" scale="2" />
    </property>
    <many-to-one name="Album" class="Album" column="AlbumId" />
    <many-to-one name="Genre" class="Genre" column="GenreId" />
    <many-to-one name="MediaType" class="MediaType" column="MediaTypeId" not-null="true" />
    <set name="InvoiceLines" inverse="true" lazy="true">
      <key column="TrackId" />
      <one-to-many class="InvoiceLine" />
    </set>
    <set name="PlaylistTracks" inverse="true" lazy="true">
      <key column="TrackId" />
      <one-to-many class="PlaylistTrack" />
    </set>
  </class>

</hibernate-mapping>
```

FILE: AlbumGetAllQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class AlbumGetAllQuery
{
    public static IQueryable<Album> GetAll(ISession session) =>
        session.Query<Album>();
}
```

FILE: AlbumGetByIdQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class AlbumGetByIdQuery
{
    public static IQueryable<Album> GetById(ISession session, int? id) =>
        session.Query<Album>().Where(a => a.Id == id);
}
```

FILE: AlbumGetByArtistIdQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class AlbumGetByArtistIdQuery
{
    public static IQueryable<Album> GetByArtistId(ISession session, int id) =>
        session.Query<Album>().Where(a => a.ArtistId == id);
}
```

FILE: ArtistGetAllQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class ArtistGetAllQuery
{
    public static IQueryable<Artist> GetAll(ISession session) =>
        session.Query<Artist>();
}
```

FILE: ArtistGetByIdQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class ArtistGetByIdQuery
{
    public static IQueryable<Artist> GetById(ISession session, int id) =>
        session.Query<Artist>().Where(a => a.Id == id);
}
```

FILE: CustomerGetAllQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class CustomerGetAllQuery
{
    public static IQueryable<Customer> GetAll(ISession session) =>
        session.Query<Customer>();
}
```

FILE: CustomerGetByIdQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class CustomerGetByIdQuery
{
    public static IQueryable<Customer> GetById(ISession session, int id) =>
        session.Query<Customer>().Where(c => c.Id == id);
}
```

FILE: CustomerGetBySupportRepIdQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class CustomerGetBySupportRepIdQuery
{
    public static IQueryable<Customer> GetBySupportRepId(ISession session, int id) =>
        session.Query<Customer>().Where(c => c.SupportRepId == id);
}
```

FILE: EmployeeGetAllQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class EmployeeGetAllQuery
{
    public static IQueryable<Employee> GetAll(ISession session) =>
        session.Query<Employee>();
}
```

FILE: EmployeeGetByIdQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class EmployeeGetByIdQuery
{
    public static IQueryable<Employee> GetById(ISession session, int id) =>
        session.Query<Employee>().Where(e => e.Id == id);
}
```

FILE: EmployeeGetReportsToQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class EmployeeGetReportsToQuery
{
    public static IQueryable<Employee> GetReportsTo(ISession session, int id) =>
        session.Query<Employee>().Where(e => e.Id == id);
}
```

FILE: EmployeeGetDirectReportsQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class EmployeeGetDirectReportsQuery
{
    public static IQueryable<Employee> GetDirectReports(ISession session, int id) =>
        session.Query<Employee>().Where(e => e.ReportsTo == id);
}
```

FILE: GenreGetAllQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GenreGetAllQuery
{
    public static IQueryable<Genre> GetAll(ISession session) =>
        session.Query<Genre>();
}
```

FILE: GenreGetByIdQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GenreGetByIdQuery
{
    public static IQueryable<Genre> GetById(ISession session, int id) =>
        session.Query<Genre>().Where(g => g.Id == id);
}
```

FILE: InvoiceGetAllQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class InvoiceGetAllQuery
{
    public static IQueryable<Invoice> GetAll(ISession session) =>
        session.Query<Invoice>();
}
```

FILE: InvoiceGetByIdQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class InvoiceGetByIdQuery
{
    public static IQueryable<Invoice> GetById(ISession session, int id) =>
        session.Query<Invoice>().Where(i => i.Id == id);
}
```

FILE: InvoiceGetByEmployeeIdQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class InvoiceGetByEmployeeIdQuery
{
    // The source filters on the literal 5 and never reads id; the literal is kept.
    public static IQueryable<Invoice> GetByEmployeeId(ISession session, int id) =>
        session.Query<Invoice>().Where(i => i.Customer.SupportRepId == 5);
}
```

FILE: InvoiceGetByCustomerIdQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class InvoiceGetByCustomerIdQuery
{
    public static IQueryable<Invoice> GetByCustomerId(ISession session, int id) =>
        session.Query<Invoice>().Where(i => i.CustomerId == id);
}
```

FILE: InvoiceLineGetAllQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetAllQuery
{
    public static IQueryable<InvoiceLine> GetAll(ISession session) =>
        session.Query<InvoiceLine>();
}
```

FILE: InvoiceLineGetByIdQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetByIdQuery
{
    public static IQueryable<InvoiceLine> GetById(ISession session, int id) =>
        session.Query<InvoiceLine>().Where(l => l.Id == id);
}
```

FILE: InvoiceLineGetByInvoiceIdQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetByInvoiceIdQuery
{
    public static IQueryable<InvoiceLine> GetByInvoiceId(ISession session, int id) =>
        session.Query<InvoiceLine>().Where(a => a.InvoiceId == id);
}
```

FILE: InvoiceLineGetByTrackIdQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetByTrackIdQuery
{
    public static IQueryable<InvoiceLine> GetByTrackId(ISession session, int id) =>
        session.Query<InvoiceLine>().Where(a => a.TrackId == id);
}
```

FILE: MediaTypeGetAllQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class MediaTypeGetAllQuery
{
    public static IQueryable<MediaType> GetAll(ISession session) =>
        session.Query<MediaType>();
}
```

FILE: MediaTypeGetByIdQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class MediaTypeGetByIdQuery
{
    public static IQueryable<MediaType> GetById(ISession session, int id) =>
        session.Query<MediaType>().Where(m => m.Id == id);
}
```

FILE: PlaylistGetAllQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class PlaylistGetAllQuery
{
    public static IQueryable<Playlist> GetAll(ISession session) =>
        session.Query<Playlist>();
}
```

FILE: PlaylistGetByIdQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class PlaylistGetByIdQuery
{
    public static IQueryable<Playlist> GetById(ISession session, int id) =>
        session.Query<Playlist>().Where(p => p.Id == id);
}
```

FILE: PlaylistGetByTrackIdQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class PlaylistGetByTrackIdQuery
{
    public static IQueryable<Playlist> GetByTrackId(ISession session, int id) =>
        session.Query<Playlist>().Where(c => c.PlaylistTracks.Any(o => o.TrackId == id));
}
```

FILE: TrackGetAllQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class TrackGetAllQuery
{
    public static IQueryable<Track> GetAll(ISession session) =>
        session.Query<Track>();
}
```

FILE: TrackGetByIdQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class TrackGetByIdQuery
{
    public static IQueryable<Track> GetById(ISession session, int id) =>
        session.Query<Track>().Where(t => t.Id == id);
}
```

FILE: TrackGetByAlbumIdQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class TrackGetByAlbumIdQuery
{
    public static IQueryable<Track> GetByAlbumId(ISession session, int id) =>
        session.Query<Track>().Where(a => a.AlbumId == id);
}
```

FILE: TrackGetByGenreIdQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class TrackGetByGenreIdQuery
{
    public static IQueryable<Track> GetByGenreId(ISession session, int id) =>
        session.Query<Track>().Where(a => a.GenreId == id);
}
```

FILE: TrackGetByMediaTypeIdQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class TrackGetByMediaTypeIdQuery
{
    public static IQueryable<Track> GetByMediaTypeId(ISession session, int id) =>
        session.Query<Track>().Where(a => a.MediaTypeId == id);
}
```

FILE: TrackGetByPlaylistIdQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class TrackGetByPlaylistIdQuery
{
    public static IQueryable<Track> GetByPlaylistId(ISession session, int id) =>
        session.Query<Track>().Where(t => t.PlaylistTracks.Any(p => p.PlaylistId == id));
}
```

FILE: TrackGetByArtistIdQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class TrackGetByArtistIdQuery
{
    // The source filters on the literal 5 and never reads id; the literal is kept.
    public static IQueryable<Track> GetByArtistId(ISession session, int id) =>
        session.Query<Track>().Where(t => t.Album != null && t.Album.ArtistId == 5);
}
```

FILE: TrackGetByInvoiceIdQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class TrackGetByInvoiceIdQuery
{
    public static IQueryable<Track> GetByInvoiceId(ISession session, int id) =>
        session.Query<Track>().Where(c => c.InvoiceLines.Any(o => o.InvoiceId == id));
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
    "Entity namespace is Chinook.Domain.Entities, the namespace of the input entity files; query files use the same namespace, as the form requires.",
    "The IConvertModel interface, the Convert/ConvertAsync methods, the ApiModel types and the Converters namespace were dropped: their types are not part of the input and they are not mapping. The System.Text.Json, System.Threading.Tasks, DataAnnotations and System.Runtime.CompilerServices usings went with them.",
    "Mapped properties are public virtual. Non-nullable reference properties carry '= null!' so that the nullable build has no warnings; nullable reference properties are declared with '?'.",
    "Customer.SupportRep and Employee.ReportsToNavigation are declared Employee? because their foreign keys are nullable in the database; the input declared them non-nullable.",
    "Collections are declared ICollection<T> and initialized to HashSet<T> in the constructors, as in the input; they are mapped as inverse <set> elements, which NHibernate fills with its own persistent set.",
    "Column names equal property names: the input has no column renaming. Table names come from the ToTable calls and every class carries schema=\"{{schema}}\".",
    "Primary keys use the native generator, which is identity on SQL Server. No insert, update or delete is translated, so the generator is never exercised.",
    "Foreign-key columns are mapped twice: once as a scalar property with insert=\"false\" update=\"false\" and once as a many-to-one, so the scalar keeps the input's properties. The many-to-one is the navigation the input declared.",
    "PlaylistTrack has a composite identifier with mapped=\"true\": the entity is its own identifier. It therefore overrides Equals and GetHashCode over PlaylistId and TrackId, which NHibernate requires for such identifiers. This is the only added member beyond the input.",
    "Decimal columns are numeric(10,2), mapped as decimal with precision 10 and scale 2. Strings carry the lengths of the EF HasMaxLength and IsRequired settings; DateTime maps to the datetime column.",
    "Lazy loading is the NHibernate default (default-lazy=\"true\"); the entities have public virtual members, so proxies can be generated.",
    "Each read-only repository method is one LINQ query file (CSharpLinqQuery) with an IQueryable<T> result, so no HQL or native SQL files are needed; there is therefore no SqlQuery file.",
    "FindAsync is translated to a LINQ filter on Id. NHibernate's first-level cache is not short-cut, so the rows returned are the same but the database may be queried where EF would answer from its cache. A caller that wants one entity calls SingleOrDefault or UniqueResult on the result.",
    "GetById(int? id) in Album: EF's FindAsync with a null key throws at run time; the translation compares Id to null, which returns no rows. This is a behavioral difference in the null case only.",
    "AsNoTrackingWithIdentityResolution has no NHibernate equivalent in the query. NHibernate sessions track the entities they load, so the translation returns the same rows but not the same tracking behavior.",
    "InvoiceRepository.GetByEmployeeId: the input's rewritten query hard-codes SupportRepId == 5 and does not use id. The translation keeps the literal 5 and the unused id parameter, so it returns the rows of the same database query; the id parameter has no effect. The rewrite's correlated Any over Customers is replaced by i.Customer.SupportRepId == 5, which is equivalent because Invoice.CustomerId is a non-null foreign key.",
    "TrackRepository.GetByArtistId: the same situation. The literal 5 is kept, id is unused, and the correlated Any over Albums is written as t.Album != null && t.Album.ArtistId == 5, which is equivalent because a track without an album is excluded in both forms.",
    "TrackRepository.GetByPlaylistId: the rewritten correlated Any over PlaylistTracks is written as Track.PlaylistTracks.Any(p => p.PlaylistId == id); the two return the same tracks because the collection is keyed by TrackId.",
    "PlaylistRepository.GetByTrackId, Track.GetByInvoiceId and the other Any-based queries are translated as collection Any predicates on the mapped inverse sets.",
    "EmployeeRepository.GetReportsTo returns the same LINQ query as GetById, as the input's FindAsync does; the input's excluded methods (Exists, Add, Update, Delete, GetToReports) are not translated.",
    "Query method and class names: each query class is named <Entity><Method>Query, and the method keeps the name of the source query. Parameters keep the names of the source (id); the Album GetById parameter is int? as in the source.",
    "The mapping file uses no assembly attribute; the caller's build supplies the assembly. The hibernate-mapping namespace attribute lets the class references use short names.",
    "The entity files carry their System and System.Collections.Generic usings explicitly, although the caller also supplies them as implicit usings."
  ]
}
```