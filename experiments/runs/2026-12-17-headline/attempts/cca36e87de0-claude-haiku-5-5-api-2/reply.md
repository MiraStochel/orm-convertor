FILE: Album.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace Chinook.Domain.Entities;

public class Album
{
    public virtual int Id { get; set; }
    public virtual string Title { get; set; } = null!;
    public virtual int ArtistId { get; set; }
    public virtual Artist Artist { get; set; } = null!;
    public virtual ICollection<Track> Tracks { get; set; } = new HashSet<Track>();
}
```

FILE: Artist.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace Chinook.Domain.Entities;

public class Artist
{
    public virtual int Id { get; set; }
    public virtual string? Name { get; set; }
    public virtual ICollection<Album> Albums { get; set; } = new HashSet<Album>();
}
```

FILE: Customer.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace Chinook.Domain.Entities;

public class Customer
{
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
    public virtual ICollection<Invoice> Invoices { get; set; } = new HashSet<Invoice>();
}
```

FILE: Employee.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

namespace Chinook.Domain.Entities;

public class Employee
{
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
    public virtual ICollection<Customer> Customers { get; set; } = new HashSet<Customer>();
    public virtual ICollection<Employee> InverseReportsToNavigation { get; set; } = new HashSet<Employee>();
}
```

FILE: Genre.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace Chinook.Domain.Entities;

public class Genre
{
    public virtual int Id { get; set; }
    public virtual string? Name { get; set; }
    public virtual ICollection<Track> Tracks { get; set; } = new HashSet<Track>();
}
```

FILE: Invoice.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

namespace Chinook.Domain.Entities;

public class Invoice
{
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
    public virtual ICollection<InvoiceLine> InvoiceLines { get; set; } = new HashSet<InvoiceLine>();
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
    public virtual int Id { get; set; }
    public virtual string? Name { get; set; }
    public virtual ICollection<Track> Tracks { get; set; } = new HashSet<Track>();
}
```

FILE: Playlist.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace Chinook.Domain.Entities;

public class Playlist
{
    public virtual int Id { get; set; }
    public virtual string? Name { get; set; }
    public virtual ICollection<PlaylistTrack> PlaylistTracks { get; set; } = new HashSet<PlaylistTrack>();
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
        obj is PlaylistTrack other && other.PlaylistId == PlaylistId && other.TrackId == TrackId;

    public override int GetHashCode() => HashCode.Combine(PlaylistId, TrackId);
}
```

FILE: Track.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace Chinook.Domain.Entities;

public class Track
{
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
    public virtual ICollection<InvoiceLine> InvoiceLines { get; set; } = new HashSet<InvoiceLine>();
    public virtual ICollection<PlaylistTrack> PlaylistTracks { get; set; } = new HashSet<PlaylistTrack>();
}
```

FILE: Chinook.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Chinook.Domain.Entities">

  <class name="Album" table="Album" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="Title" column="Title" type="string" length="160" not-null="true" />
    <property name="ArtistId" column="ArtistId" type="int" not-null="true" />
    <many-to-one name="Artist" class="Artist" column="ArtistId" insert="false" update="false" />
    <set name="Tracks" inverse="true" lazy="true">
      <key column="AlbumId" />
      <one-to-many class="Track" />
    </set>
  </class>

  <class name="Artist" table="Artist" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="string" length="120" />
    <set name="Albums" inverse="true" lazy="true">
      <key column="ArtistId" />
      <one-to-many class="Album" />
    </set>
  </class>

  <class name="Customer" table="Customer" schema="{{schema}}">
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
    <property name="SupportRepId" column="SupportRepId" type="int" />
    <many-to-one name="SupportRep" class="Employee" column="SupportRepId" insert="false" update="false" />
    <set name="Invoices" inverse="true" lazy="true">
      <key column="CustomerId" />
      <one-to-many class="Invoice" />
    </set>
  </class>

  <class name="Employee" table="Employee" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="LastName" column="LastName" type="string" length="20" not-null="true" />
    <property name="FirstName" column="FirstName" type="string" length="20" not-null="true" />
    <property name="Title" column="Title" type="string" length="30" />
    <property name="ReportsTo" column="ReportsTo" type="int" />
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
    <many-to-one name="ReportsToNavigation" class="Employee" column="ReportsTo" insert="false" update="false" />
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
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="string" length="120" />
    <set name="Tracks" inverse="true" lazy="true">
      <key column="GenreId" />
      <one-to-many class="Track" />
    </set>
  </class>

  <class name="Invoice" table="Invoice" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="CustomerId" column="CustomerId" type="int" not-null="true" />
    <property name="InvoiceDate" column="InvoiceDate" type="DateTime" not-null="true" />
    <property name="BillingAddress" column="BillingAddress" type="string" length="70" />
    <property name="BillingCity" column="BillingCity" type="string" length="40" />
    <property name="BillingState" column="BillingState" type="string" length="40" />
    <property name="BillingCountry" column="BillingCountry" type="string" length="40" />
    <property name="BillingPostalCode" column="BillingPostalCode" type="string" length="10" />
    <property name="Total" column="Total" type="decimal" precision="10" scale="2" not-null="true" />
    <many-to-one name="Customer" class="Customer" column="CustomerId" insert="false" update="false" />
    <set name="InvoiceLines" inverse="true" lazy="true">
      <key column="InvoiceId" />
      <one-to-many class="InvoiceLine" />
    </set>
  </class>

  <class name="InvoiceLine" table="InvoiceLine" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="InvoiceId" column="InvoiceId" type="int" not-null="true" />
    <property name="TrackId" column="TrackId" type="int" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" precision="10" scale="2" not-null="true" />
    <property name="Quantity" column="Quantity" type="int" not-null="true" />
    <many-to-one name="Invoice" class="Invoice" column="InvoiceId" insert="false" update="false" />
    <many-to-one name="Track" class="Track" column="TrackId" insert="false" update="false" />
  </class>

  <class name="MediaType" table="MediaType" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="string" length="120" />
    <set name="Tracks" inverse="true" lazy="true">
      <key column="MediaTypeId" />
      <one-to-many class="Track" />
    </set>
  </class>

  <class name="Playlist" table="Playlist" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="string" length="120" />
    <set name="PlaylistTracks" inverse="true" lazy="true">
      <key column="PlaylistId" />
      <one-to-many class="PlaylistTrack" />
    </set>
  </class>

  <class name="PlaylistTrack" table="PlaylistTrack" schema="{{schema}}">
    <composite-id>
      <key-property name="PlaylistId" column="PlaylistId" type="int" />
      <key-property name="TrackId" column="TrackId" type="int" />
    </composite-id>
    <many-to-one name="Playlist" class="Playlist" column="PlaylistId" insert="false" update="false" />
    <many-to-one name="Track" class="Track" column="TrackId" insert="false" update="false" />
  </class>

  <class name="Track" table="Track" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="string" length="200" not-null="true" />
    <property name="AlbumId" column="AlbumId" type="int" />
    <property name="MediaTypeId" column="MediaTypeId" type="int" not-null="true" />
    <property name="GenreId" column="GenreId" type="int" />
    <property name="Composer" column="Composer" type="string" length="220" />
    <property name="Milliseconds" column="Milliseconds" type="int" not-null="true" />
    <property name="Bytes" column="Bytes" type="int" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" precision="10" scale="2" not-null="true" />
    <many-to-one name="Album" class="Album" column="AlbumId" insert="false" update="false" />
    <many-to-one name="Genre" class="Genre" column="GenreId" insert="false" update="false" />
    <many-to-one name="MediaType" class="MediaType" column="MediaTypeId" insert="false" update="false" />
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

FILE: InvoiceGetByEmployeeId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;
using System;

namespace Chinook.Domain.Entities;

public static class InvoiceGetByEmployeeId
{
    public static IQueryable<Invoice> GetByEmployeeId(ISession session, int id) =>
        throw new NotImplementedException();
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
  "model": "Claude, by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only the read-only methods of the repositories were translated, as the input's excerpt note describes. The repository classes, their Dispose and Connection members, DbInfo, the Dapper usings and the Dapper.Contrib writes are not translated; the query methods are the only ones with a counterpart in the translation.",
    "The IConvertModel implementations, the Convert and ConvertAsync methods and the ApiModel types were dropped: they are not mapping concerns and their ApiModel types are not part of the input.",
    "The entity classes use the namespace Chinook.Domain.Entities, the namespace of the input entities, and the query files use the same namespace, as the answer form requires.",
    "All mappings are in one document, Chinook.hbm.xml, with a namespace attribute on hibernate-mapping and no assembly attribute; the caller's build supplies the assembly.",
    "Every table is mapped with schema={{schema}} on its class element. The schema has no IDENTITY columns, so the identifiers use the assigned generator.",
    "Foreign key columns that are also mapped as scalar properties (Album.ArtistId, Customer.SupportRepId, Employee.ReportsTo, Invoice.CustomerId, InvoiceLine.InvoiceId and TrackId, Track.AlbumId, GenreId and MediaTypeId, PlaylistTrack.PlaylistId and TrackId) have their many-to-one navigation mapped with insert=false and update=false, so that the column is written once.",
    "The one-to-many collections are mapped as inverse sets with no cascade and are lazy; the translation writes nothing, so no cascade is needed.",
    "PlaylistTrack has the composite identifier PlaylistId and TrackId, mapped with composite-id and no separate class, so the entity is its own identifier. Equals and GetHashCode were overridden on PlaylistTrack for identity by those two values.",
    "Navigation properties are nullable where the foreign key is nullable (Customer.SupportRep, Employee.ReportsToNavigation, Track.Album, Track.Genre, Track.MediaType); the other non-scalar properties are non-nullable with null! initialisation.",
    "Decimal columns NUMERIC(10,2) are mapped as decimal with precision 10 and scale 2; DATETIME columns as DateTime; NVARCHAR columns as string with their lengths.",
    "Each query is translated as a LINQ query (CSharpLinqQuery), so there are no HQL files; the method returns IQueryable<T>, and the caller executes it. The Dapper async wrappers were dropped, so the methods are synchronous, and a caller that needs asynchronous execution can call ToListAsync or FirstOrDefaultAsync on the result.",
    "Each query file has a unique class name made of the entity and the method name (for example TrackGetById), because one class per file must not collide within the namespace.",
    "The Dapper QueryFirstOrDefault queries (GetById, GetReportsTo, the one-row lookups) return a single row or null in Dapper. The translated methods return IQueryable; the caller must apply FirstOrDefault or SingleOrDefault. For GetById on a primary key this gives the same row. For Employee.GetReportsTo, which returns the first of several rows in Dapper, the caller must pick one row explicitly, since no ORDER BY exists in the source and the row chosen is not defined.",
    "No ORDER BY was present in any source query, and none was added; the row order of list results is undefined in both versions.",
    "Track.GetByArtistId keeps the source's filter, WHERE A.Id = @Id, which compares the album identifier, not the artist identifier. It is translated as t.AlbumId == id, so it returns the same rows as the source, but it does not return the tracks of an artist. This is flagged as a probable defect in the source and was not corrected, because the task requires the same rows.",
    "Track.GetByAlbumId and Track.GetByArtistId are therefore the same query in the translation.",
    "Playlist.GetTrackByPlaylistId uses the corrected column Playlist.Id from the input's note; it is translated through PlaylistTrack with PlaylistId, which gives the same rows as the source join, because the source joins PlaylistTrack once per track of the playlist.",
    "Track.GetByInvoiceId and Track.GetByPlaylistId and Playlist.GetTrackByPlaylistId and Playlist.GetByTrackId are translated with Select over the link entity, so each row appears once per matching link row, as the source's INNER JOIN produces.",
    "Customer.GetBySupportRepId uses the corrected column SupportRepId from the input's note.",
    "Invoice.GetByEmployeeId in the input throws NotImplementedException; the translation keeps that behaviour, and the method still returns an IQueryable so its signature matches the other queries.",
    "The Invoice.GetAll method of the input opens a second connection (Connection.Query) without awaiting; this is an artefact of the input and is not reproduced, since the translation has no connection."
  ]
}
```