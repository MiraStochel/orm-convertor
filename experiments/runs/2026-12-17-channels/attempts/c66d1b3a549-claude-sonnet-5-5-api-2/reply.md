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

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not PlaylistTrack other) return false;
        return PlaylistId == other.PlaylistId && TrackId == other.TrackId;
    }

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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Chinook.Domain.Entities" default-access="property">

  <class name="Album" table="Album" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32" generator="assigned" />
    <property name="Title" column="Title" type="String" length="160" not-null="true" />
    <property name="ArtistId" column="ArtistId" type="Int32" not-null="true" />
    <many-to-one name="Artist" class="Artist" column="ArtistId" insert="false" update="false" />
    <set name="Tracks" inverse="true" lazy="true">
      <key column="AlbumId" />
      <one-to-many class="Track" />
    </set>
  </class>

  <class name="Artist" table="Artist" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32" generator="assigned" />
    <property name="Name" column="Name" type="String" length="120" />
    <set name="Albums" inverse="true" lazy="true">
      <key column="ArtistId" />
      <one-to-many class="Album" />
    </set>
  </class>

  <class name="Customer" table="Customer" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32" generator="assigned" />
    <property name="FirstName" column="FirstName" type="String" length="40" not-null="true" />
    <property name="LastName" column="LastName" type="String" length="20" not-null="true" />
    <property name="Company" column="Company" type="String" length="80" />
    <property name="Address" column="Address" type="String" length="70" />
    <property name="City" column="City" type="String" length="40" />
    <property name="State" column="State" type="String" length="40" />
    <property name="Country" column="Country" type="String" length="40" />
    <property name="PostalCode" column="PostalCode" type="String" length="10" />
    <property name="Phone" column="Phone" type="String" length="24" />
    <property name="Fax" column="Fax" type="String" length="24" />
    <property name="Email" column="Email" type="String" length="60" not-null="true" />
    <property name="SupportRepId" column="SupportRepId" type="Int32" />
    <many-to-one name="SupportRep" class="Employee" column="SupportRepId" insert="false" update="false" />
    <set name="Invoices" inverse="true" lazy="true">
      <key column="CustomerId" />
      <one-to-many class="Invoice" />
    </set>
  </class>

  <class name="Employee" table="Employee" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32" generator="assigned" />
    <property name="LastName" column="LastName" type="String" length="20" not-null="true" />
    <property name="FirstName" column="FirstName" type="String" length="20" not-null="true" />
    <property name="Title" column="Title" type="String" length="30" />
    <property name="ReportsTo" column="ReportsTo" type="Int32" />
    <property name="BirthDate" column="BirthDate" type="DateTime" />
    <property name="HireDate" column="HireDate" type="DateTime" />
    <property name="Address" column="Address" type="String" length="70" />
    <property name="City" column="City" type="String" length="40" />
    <property name="State" column="State" type="String" length="40" />
    <property name="Country" column="Country" type="String" length="40" />
    <property name="PostalCode" column="PostalCode" type="String" length="10" />
    <property name="Phone" column="Phone" type="String" length="24" />
    <property name="Fax" column="Fax" type="String" length="24" />
    <property name="Email" column="Email" type="String" length="60" />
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
    <id name="Id" column="Id" type="Int32" generator="assigned" />
    <property name="Name" column="Name" type="String" length="120" />
    <set name="Tracks" inverse="true" lazy="true">
      <key column="GenreId" />
      <one-to-many class="Track" />
    </set>
  </class>

  <class name="Invoice" table="Invoice" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32" generator="assigned" />
    <property name="CustomerId" column="CustomerId" type="Int32" not-null="true" />
    <property name="InvoiceDate" column="InvoiceDate" type="DateTime" not-null="true" />
    <property name="BillingAddress" column="BillingAddress" type="String" length="70" />
    <property name="BillingCity" column="BillingCity" type="String" length="40" />
    <property name="BillingState" column="BillingState" type="String" length="40" />
    <property name="BillingCountry" column="BillingCountry" type="String" length="40" />
    <property name="BillingPostalCode" column="BillingPostalCode" type="String" length="10" />
    <property name="Total" column="Total" type="Decimal" precision="10" scale="2" not-null="true" />
    <many-to-one name="Customer" class="Customer" column="CustomerId" insert="false" update="false" />
    <set name="InvoiceLines" inverse="true" lazy="true">
      <key column="InvoiceId" />
      <one-to-many class="InvoiceLine" />
    </set>
  </class>

  <class name="InvoiceLine" table="InvoiceLine" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32" generator="assigned" />
    <property name="InvoiceId" column="InvoiceId" type="Int32" not-null="true" />
    <property name="TrackId" column="TrackId" type="Int32" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" precision="10" scale="2" not-null="true" />
    <property name="Quantity" column="Quantity" type="Int32" not-null="true" />
    <many-to-one name="Invoice" class="Invoice" column="InvoiceId" insert="false" update="false" />
    <many-to-one name="Track" class="Track" column="TrackId" insert="false" update="false" />
  </class>

  <class name="MediaType" table="MediaType" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32" generator="assigned" />
    <property name="Name" column="Name" type="String" length="120" />
    <set name="Tracks" inverse="true" lazy="true">
      <key column="MediaTypeId" />
      <one-to-many class="Track" />
    </set>
  </class>

  <class name="Playlist" table="Playlist" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32" generator="assigned" />
    <property name="Name" column="Name" type="String" length="120" />
    <set name="PlaylistTracks" inverse="true" lazy="true">
      <key column="PlaylistId" />
      <one-to-many class="PlaylistTrack" />
    </set>
  </class>

  <class name="PlaylistTrack" table="PlaylistTrack" schema="{{schema}}">
    <composite-id>
      <key-property name="PlaylistId" column="PlaylistId" type="Int32" />
      <key-property name="TrackId" column="TrackId" type="Int32" />
    </composite-id>
    <many-to-one name="Playlist" class="Playlist" column="PlaylistId" insert="false" update="false" />
    <many-to-one name="Track" class="Track" column="TrackId" insert="false" update="false" />
  </class>

  <class name="Track" table="Track" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32" generator="assigned" />
    <property name="Name" column="Name" type="String" length="200" not-null="true" />
    <property name="AlbumId" column="AlbumId" type="Int32" />
    <property name="MediaTypeId" column="MediaTypeId" type="Int32" not-null="true" />
    <property name="GenreId" column="GenreId" type="Int32" />
    <property name="Composer" column="Composer" type="String" length="220" />
    <property name="Milliseconds" column="Milliseconds" type="Int32" not-null="true" />
    <property name="Bytes" column="Bytes" type="Int32" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" precision="10" scale="2" not-null="true" />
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

FILE: AlbumRepositoryGetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class AlbumRepositoryGetAllQuery
{
    public static IQueryable<Album> AlbumRepositoryGetAll(ISession session) =>
        session.Query<Album>();
}
```

FILE: AlbumRepositoryGetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class AlbumRepositoryGetByIdQuery
{
    public static IQueryable<Album> AlbumRepositoryGetById(ISession session, int? id) =>
        session.Query<Album>().Where(a => a.Id == id);
}
```

FILE: AlbumRepositoryGetByArtistId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class AlbumRepositoryGetByArtistIdQuery
{
    public static IQueryable<Album> AlbumRepositoryGetByArtistId(ISession session, int id) =>
        session.Query<Album>().Where(a => a.ArtistId == id);
}
```

FILE: ArtistRepositoryGetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class ArtistRepositoryGetAllQuery
{
    public static IQueryable<Artist> ArtistRepositoryGetAll(ISession session) =>
        session.Query<Artist>();
}
```

FILE: ArtistRepositoryGetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class ArtistRepositoryGetByIdQuery
{
    public static IQueryable<Artist> ArtistRepositoryGetById(ISession session, int id) =>
        session.Query<Artist>().Where(a => a.Id == id);
}
```

FILE: CustomerRepositoryGetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class CustomerRepositoryGetAllQuery
{
    public static IQueryable<Customer> CustomerRepositoryGetAll(ISession session) =>
        session.Query<Customer>();
}
```

FILE: CustomerRepositoryGetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class CustomerRepositoryGetByIdQuery
{
    public static IQueryable<Customer> CustomerRepositoryGetById(ISession session, int id) =>
        session.Query<Customer>().Where(c => c.Id == id);
}
```

FILE: CustomerRepositoryGetBySupportRepId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class CustomerRepositoryGetBySupportRepIdQuery
{
    public static IQueryable<Customer> CustomerRepositoryGetBySupportRepId(ISession session, int id) =>
        session.Query<Customer>().Where(a => a.SupportRepId == id);
}
```

FILE: EmployeeRepositoryGetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetAllQuery
{
    public static IQueryable<Employee> EmployeeRepositoryGetAll(ISession session) =>
        session.Query<Employee>();
}
```

FILE: EmployeeRepositoryGetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetByIdQuery
{
    public static IQueryable<Employee> EmployeeRepositoryGetById(ISession session, int id) =>
        session.Query<Employee>().Where(e => e.Id == id);
}
```

FILE: EmployeeRepositoryGetReportsTo.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetReportsToQuery
{
    public static IQueryable<Employee> EmployeeRepositoryGetReportsTo(ISession session, int id) =>
        session.Query<Employee>().Where(e => e.Id == id);
}
```

FILE: EmployeeRepositoryGetDirectReports.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetDirectReportsQuery
{
    public static IQueryable<Employee> EmployeeRepositoryGetDirectReports(ISession session, int id) =>
        session.Query<Employee>().Where(e => e.ReportsTo == id);
}
```

FILE: GenreRepositoryGetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GenreRepositoryGetAllQuery
{
    public static IQueryable<Genre> GenreRepositoryGetAll(ISession session) =>
        session.Query<Genre>();
}
```

FILE: GenreRepositoryGetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GenreRepositoryGetByIdQuery
{
    public static IQueryable<Genre> GenreRepositoryGetById(ISession session, int id) =>
        session.Query<Genre>().Where(g => g.Id == id);
}
```

FILE: InvoiceLineRepositoryGetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetAllQuery
{
    public static IQueryable<InvoiceLine> InvoiceLineRepositoryGetAll(ISession session) =>
        session.Query<InvoiceLine>();
}
```

FILE: InvoiceLineRepositoryGetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetByIdQuery
{
    public static IQueryable<InvoiceLine> InvoiceLineRepositoryGetById(ISession session, int id) =>
        session.Query<InvoiceLine>().Where(l => l.Id == id);
}
```

FILE: InvoiceLineRepositoryGetByInvoiceId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetByInvoiceIdQuery
{
    public static IQueryable<InvoiceLine> InvoiceLineRepositoryGetByInvoiceId(ISession session, int id) =>
        session.Query<InvoiceLine>().Where(a => a.InvoiceId == id);
}
```

FILE: InvoiceLineRepositoryGetByTrackId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetByTrackIdQuery
{
    public static IQueryable<InvoiceLine> InvoiceLineRepositoryGetByTrackId(ISession session, int id) =>
        session.Query<InvoiceLine>().Where(a => a.TrackId == id);
}
```

FILE: InvoiceRepositoryGetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetAllQuery
{
    public static IQueryable<Invoice> InvoiceRepositoryGetAll(ISession session) =>
        session.Query<Invoice>();
}
```

FILE: InvoiceRepositoryGetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetByIdQuery
{
    public static IQueryable<Invoice> InvoiceRepositoryGetById(ISession session, int id) =>
        session.Query<Invoice>().Where(i => i.Id == id);
}
```

FILE: InvoiceRepositoryGetByEmployeeId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetByEmployeeIdQuery
{
    // As in the source, the parameter id is not used; the support rep id is the literal 5.
    public static IQueryable<Invoice> InvoiceRepositoryGetByEmployeeId(ISession session, int id) =>
        session.Query<Invoice>()
            .Where(i => session.Query<Customer>().Any(c => c.Id == i.CustomerId && c.SupportRepId == 5));
}
```

FILE: InvoiceRepositoryGetByCustomerId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetByCustomerIdQuery
{
    public static IQueryable<Invoice> InvoiceRepositoryGetByCustomerId(ISession session, int id) =>
        session.Query<Invoice>().Where(i => i.CustomerId == id);
}
```

FILE: MediaTypeRepositoryGetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepositoryGetAllQuery
{
    public static IQueryable<MediaType> MediaTypeRepositoryGetAll(ISession session) =>
        session.Query<MediaType>();
}
```

FILE: MediaTypeRepositoryGetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepositoryGetByIdQuery
{
    public static IQueryable<MediaType> MediaTypeRepositoryGetById(ISession session, int id) =>
        session.Query<MediaType>().Where(m => m.Id == id);
}
```

FILE: PlaylistRepositoryGetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetAllQuery
{
    public static IQueryable<Playlist> PlaylistRepositoryGetAll(ISession session) =>
        session.Query<Playlist>();
}
```

FILE: PlaylistRepositoryGetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetByIdQuery
{
    public static IQueryable<Playlist> PlaylistRepositoryGetById(ISession session, int id) =>
        session.Query<Playlist>().Where(p => p.Id == id);
}
```

FILE: PlaylistRepositoryGetByTrackId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetByTrackIdQuery
{
    public static IQueryable<Playlist> PlaylistRepositoryGetByTrackId(ISession session, int id) =>
        session.Query<Playlist>().Where(c => c.PlaylistTracks.Any(o => o.TrackId == id));
}
```

FILE: TrackRepositoryGetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetAllQuery
{
    public static IQueryable<Track> TrackRepositoryGetAll(ISession session) =>
        session.Query<Track>();
}
```

FILE: TrackRepositoryGetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByIdQuery
{
    public static IQueryable<Track> TrackRepositoryGetById(ISession session, int id) =>
        session.Query<Track>().Where(t => t.Id == id);
}
```

FILE: TrackRepositoryGetByAlbumId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByAlbumIdQuery
{
    public static IQueryable<Track> TrackRepositoryGetByAlbumId(ISession session, int id) =>
        session.Query<Track>().Where(a => a.AlbumId == id);
}
```

FILE: TrackRepositoryGetByGenreId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByGenreIdQuery
{
    public static IQueryable<Track> TrackRepositoryGetByGenreId(ISession session, int id) =>
        session.Query<Track>().Where(a => a.GenreId == id);
}
```

FILE: TrackRepositoryGetByMediaTypeId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByMediaTypeIdQuery
{
    public static IQueryable<Track> TrackRepositoryGetByMediaTypeId(ISession session, int id) =>
        session.Query<Track>().Where(a => a.MediaTypeId == id);
}
```

FILE: TrackRepositoryGetByPlaylistId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByPlaylistIdQuery
{
    public static IQueryable<Track> TrackRepositoryGetByPlaylistId(ISession session, int id) =>
        session.Query<Track>()
            .Where(t => session.Query<PlaylistTrack>().Any(p => p.TrackId == t.Id && p.PlaylistId == id));
}
```

FILE: TrackRepositoryGetByArtistId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByArtistIdQuery
{
    // As in the source, the parameter id is not used; the artist id is the literal 5.
    public static IQueryable<Track> TrackRepositoryGetByArtistId(ISession session, int id) =>
        session.Query<Track>()
            .Where(t => session.Query<Album>().Any(a => a.Id == t.AlbumId && a.ArtistId == 5));
}
```

FILE: TrackRepositoryGetByInvoiceId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByInvoiceIdQuery
{
    public static IQueryable<Track> TrackRepositoryGetByInvoiceId(ISession session, int id) =>
        session.Query<Track>().Where(c => c.InvoiceLines.Any(o => o.InvoiceId == id));
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic), model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity namespace is Chinook.Domain.Entities (the input's), written file-scoped; the query classes use the same namespace. The mapping document uses namespace=\"Chinook.Domain.Entities\" and no assembly attribute.",
    "Only the persistent shape was translated: IConvertModel, the Convert/ConvertAsync methods, the ApiModels, the EF context and the repository classes are dropped. Every read-only repository method became one query.",
    "Method names must be unique across files (one .hql/.cs name per query), so each is prefixed with its repository: e.g. TrackRepositoryGetByAlbumId in class TrackRepositoryGetByAlbumIdQuery. Parameters keep the source names and types (AlbumRepository.GetById takes int? id).",
    "All queries use NHibernate LINQ (CSharpLinqQuery), so there are no HQL or SQL files. FindAsync(key) lookups are written as Where(Id == id) queries returning at most one row; the tracking and identity-resolution options of the source have no counterpart in the translation and no effect on the returned rows.",
    "GetByEmployeeId (Invoice) and GetByArtistId (Track) ignore their id parameter and use the literal 5, as the (rewritten) source does; the parameter is kept in the signature. EmployeeRepository.GetReportsTo is a plain lookup by id, as in the source.",
    "Table names and schema {{schema}} are given in each class element. Primary keys use generator=\"assigned\". Foreign key columns are mapped as plain properties, and the navigation many-to-one on the same column has insert/update=false. Collections are inverse sets of ICollection<T>.",
    "PlaylistTrack uses a composite-id on (PlaylistId, TrackId) with the entity as its own id class, so Equals/GetHashCode were added to it.",
    "Non-nullable reference properties are initialised with null! to avoid nullable warnings. Collections are initialised with HashSet in the constructors as in the source.",
    "Decimal columns map as precision 10, scale 2; datetime columns map to NHibernate DateTime; string lengths follow the DDL. Table and column names need no quoting.",
    "The mapping file is assumed to be embedded as a resource by the caller's build."
  ]
}
```