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
    public virtual Employee SupportRep { get; set; } = null!;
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
    public virtual Employee ReportsToNavigation { get; set; } = null!;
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

FILE: Chinook.Domain.Entities.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Chinook.Domain.Entities" default-lazy="true">

  <class name="Album" table="Album" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="Title" column="Title" type="string" not-null="true" />
    <property name="ArtistId" column="ArtistId" type="int" not-null="true" />
    <many-to-one name="Artist" column="ArtistId" class="Artist" not-null="true" insert="false" update="false" />
    <set name="Tracks" inverse="true" lazy="true">
      <key column="AlbumId" />
      <one-to-many class="Track" />
    </set>
  </class>

  <class name="Artist" table="Artist" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="string" />
    <set name="Albums" inverse="true" lazy="true">
      <key column="ArtistId" />
      <one-to-many class="Album" />
    </set>
  </class>

  <class name="Customer" table="Customer" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="FirstName" column="FirstName" type="string" not-null="true" />
    <property name="LastName" column="LastName" type="string" not-null="true" />
    <property name="Company" column="Company" type="string" />
    <property name="Address" column="Address" type="string" />
    <property name="City" column="City" type="string" />
    <property name="State" column="State" type="string" />
    <property name="Country" column="Country" type="string" />
    <property name="PostalCode" column="PostalCode" type="string" />
    <property name="Phone" column="Phone" type="string" />
    <property name="Fax" column="Fax" type="string" />
    <property name="Email" column="Email" type="string" not-null="true" />
    <property name="SupportRepId" column="SupportRepId" type="int" />
    <many-to-one name="SupportRep" column="SupportRepId" class="Employee" insert="false" update="false" />
    <set name="Invoices" inverse="true" lazy="true">
      <key column="CustomerId" />
      <one-to-many class="Invoice" />
    </set>
  </class>

  <class name="Employee" table="Employee" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="LastName" column="LastName" type="string" not-null="true" />
    <property name="FirstName" column="FirstName" type="string" not-null="true" />
    <property name="Title" column="Title" type="string" />
    <property name="ReportsTo" column="ReportsTo" type="int" />
    <property name="BirthDate" column="BirthDate" type="DateTime" />
    <property name="HireDate" column="HireDate" type="DateTime" />
    <property name="Address" column="Address" type="string" />
    <property name="City" column="City" type="string" />
    <property name="State" column="State" type="string" />
    <property name="Country" column="Country" type="string" />
    <property name="PostalCode" column="PostalCode" type="string" />
    <property name="Phone" column="Phone" type="string" />
    <property name="Fax" column="Fax" type="string" />
    <property name="Email" column="Email" type="string" />
    <many-to-one name="ReportsToNavigation" column="ReportsTo" class="Employee" insert="false" update="false" />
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
    <property name="Name" column="Name" type="string" />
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
    <property name="BillingAddress" column="BillingAddress" type="string" />
    <property name="BillingCity" column="BillingCity" type="string" />
    <property name="BillingState" column="BillingState" type="string" />
    <property name="BillingCountry" column="BillingCountry" type="string" />
    <property name="BillingPostalCode" column="BillingPostalCode" type="string" />
    <property name="Total" column="Total" type="decimal" precision="10" scale="2" not-null="true" />
    <many-to-one name="Customer" column="CustomerId" class="Customer" not-null="true" insert="false" update="false" />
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
    <many-to-one name="Invoice" column="InvoiceId" class="Invoice" not-null="true" insert="false" update="false" />
    <many-to-one name="Track" column="TrackId" class="Track" not-null="true" insert="false" update="false" />
  </class>

  <class name="MediaType" table="MediaType" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="string" />
    <set name="Tracks" inverse="true" lazy="true">
      <key column="MediaTypeId" />
      <one-to-many class="Track" />
    </set>
  </class>

  <class name="Playlist" table="Playlist" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="string" />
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
    <many-to-one name="Playlist" column="PlaylistId" class="Playlist" not-null="true" insert="false" update="false" />
    <many-to-one name="Track" column="TrackId" class="Track" not-null="true" insert="false" update="false" />
  </class>

  <class name="Track" table="Track" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="string" not-null="true" />
    <property name="AlbumId" column="AlbumId" type="int" />
    <property name="MediaTypeId" column="MediaTypeId" type="int" not-null="true" />
    <property name="GenreId" column="GenreId" type="int" />
    <property name="Composer" column="Composer" type="string" />
    <property name="Milliseconds" column="Milliseconds" type="int" not-null="true" />
    <property name="Bytes" column="Bytes" type="int" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" precision="10" scale="2" not-null="true" />
    <many-to-one name="Album" column="AlbumId" class="Album" insert="false" update="false" />
    <many-to-one name="Genre" column="GenreId" class="Genre" insert="false" update="false" />
    <many-to-one name="MediaType" column="MediaTypeId" class="MediaType" not-null="true" insert="false" update="false" />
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

FILE: AlbumRepository.GetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class AlbumRepositoryGetAll
{
    public static IQueryable<Album> GetAll(ISession session) =>
        session.Query<Album>();
}
```

FILE: AlbumRepository.GetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class AlbumRepositoryGetById
{
    public static IQueryable<Album> GetById(ISession session, int? id) =>
        session.Query<Album>().Where(a => a.Id == id);
}
```

FILE: AlbumRepository.GetByArtistId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class AlbumRepositoryGetByArtistId
{
    public static IQueryable<Album> GetByArtistId(ISession session, int id) =>
        session.Query<Album>().Where(a => a.ArtistId == id);
}
```

FILE: ArtistRepository.GetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class ArtistRepositoryGetAll
{
    public static IQueryable<Artist> GetAll(ISession session) =>
        session.Query<Artist>();
}
```

FILE: ArtistRepository.GetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class ArtistRepositoryGetById
{
    public static IQueryable<Artist> GetById(ISession session, int id) =>
        session.Query<Artist>().Where(a => a.Id == id);
}
```

FILE: CustomerRepository.GetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class CustomerRepositoryGetAll
{
    public static IQueryable<Customer> GetAll(ISession session) =>
        session.Query<Customer>();
}
```

FILE: CustomerRepository.GetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class CustomerRepositoryGetById
{
    public static IQueryable<Customer> GetById(ISession session, int id) =>
        session.Query<Customer>().Where(c => c.Id == id);
}
```

FILE: CustomerRepository.GetBySupportRepId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class CustomerRepositoryGetBySupportRepId
{
    public static IQueryable<Customer> GetBySupportRepId(ISession session, int id) =>
        session.Query<Customer>().Where(c => c.SupportRepId == id);
}
```

FILE: EmployeeRepository.GetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetAll
{
    public static IQueryable<Employee> GetAll(ISession session) =>
        session.Query<Employee>();
}
```

FILE: EmployeeRepository.GetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetById
{
    public static IQueryable<Employee> GetById(ISession session, int id) =>
        session.Query<Employee>().Where(e => e.Id == id);
}
```

FILE: EmployeeRepository.GetReportsTo.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetReportsTo
{
    public static IQueryable<Employee> GetReportsTo(ISession session, int id) =>
        session.Query<Employee>().Where(e => e.ReportsTo == id);
}
```

FILE: EmployeeRepository.GetDirectReports.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetDirectReports
{
    public static IQueryable<Employee> GetDirectReports(ISession session, int id) =>
        session.Query<Employee>().Where(e => e.ReportsTo == id);
}
```

FILE: GenreRepository.GetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GenreRepositoryGetAll
{
    public static IQueryable<Genre> GetAll(ISession session) =>
        session.Query<Genre>();
}
```

FILE: GenreRepository.GetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GenreRepositoryGetById
{
    public static IQueryable<Genre> GetById(ISession session, int id) =>
        session.Query<Genre>().Where(g => g.Id == id);
}
```

FILE: InvoiceLineRepository.GetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetAll
{
    public static IQueryable<InvoiceLine> GetAll(ISession session) =>
        session.Query<InvoiceLine>();
}
```

FILE: InvoiceLineRepository.GetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetById
{
    public static IQueryable<InvoiceLine> GetById(ISession session, int id) =>
        session.Query<InvoiceLine>().Where(il => il.Id == id);
}
```

FILE: InvoiceLineRepository.GetByInvoiceId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetByInvoiceId
{
    public static IQueryable<InvoiceLine> GetByInvoiceId(ISession session, int id) =>
        session.Query<InvoiceLine>().Where(il => il.InvoiceId == id);
}
```

FILE: InvoiceLineRepository.GetByTrackId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetByTrackId
{
    public static IQueryable<InvoiceLine> GetByTrackId(ISession session, int id) =>
        session.Query<InvoiceLine>().Where(il => il.TrackId == id);
}
```

FILE: InvoiceRepository.GetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetAll
{
    public static IQueryable<Invoice> GetAll(ISession session) =>
        session.Query<Invoice>();
}
```

FILE: InvoiceRepository.GetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetById
{
    public static IQueryable<Invoice> GetById(ISession session, int id) =>
        session.Query<Invoice>().Where(i => i.Id == id);
}
```

FILE: InvoiceRepository.GetByCustomerId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetByCustomerId
{
    public static IQueryable<Invoice> GetByCustomerId(ISession session, int id) =>
        session.Query<Invoice>().Where(i => i.CustomerId == id);
}
```

FILE: MediaTypeRepository.GetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepositoryGetAll
{
    public static IQueryable<MediaType> GetAll(ISession session) =>
        session.Query<MediaType>();
}
```

FILE: MediaTypeRepository.GetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepositoryGetById
{
    public static IQueryable<MediaType> GetById(ISession session, int id) =>
        session.Query<MediaType>().Where(m => m.Id == id);
}
```

FILE: PlaylistRepository.GetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetAll
{
    public static IQueryable<Playlist> GetAll(ISession session) =>
        session.Query<Playlist>();
}
```

FILE: PlaylistRepository.GetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetById
{
    public static IQueryable<Playlist> GetById(ISession session, int id) =>
        session.Query<Playlist>().Where(p => p.Id == id);
}
```

FILE: PlaylistRepository.GetTrackByPlaylistId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetTrackByPlaylistId
{
    public static IQueryable<Track> GetTrackByPlaylistId(ISession session, int id) =>
        session.Query<PlaylistTrack>()
            .Where(plt => plt.PlaylistId == id)
            .Select(plt => plt.Track);
}
```

FILE: PlaylistRepository.GetByTrackId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetByTrackId
{
    public static IQueryable<Playlist> GetByTrackId(ISession session, int id) =>
        session.Query<PlaylistTrack>()
            .Where(plt => plt.TrackId == id)
            .Select(plt => plt.Playlist);
}
```

FILE: PlaylistTrackRepository.GetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackRepositoryGetAll
{
    public static IQueryable<PlaylistTrack> GetAll(ISession session) =>
        session.Query<PlaylistTrack>();
}
```

FILE: PlaylistTrackRepository.GetByPlaylistId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackRepositoryGetByPlaylistId
{
    public static IQueryable<PlaylistTrack> GetByPlaylistId(ISession session, int id) =>
        session.Query<PlaylistTrack>().Where(plt => plt.PlaylistId == id);
}
```

FILE: PlaylistTrackRepository.GetByTrackId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackRepositoryGetByTrackId
{
    public static IQueryable<PlaylistTrack> GetByTrackId(ISession session, int id) =>
        session.Query<PlaylistTrack>().Where(plt => plt.TrackId == id);
}
```

FILE: TrackRepository.GetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetAll
{
    public static IQueryable<Track> GetAll(ISession session) =>
        session.Query<Track>();
}
```

FILE: TrackRepository.GetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetById
{
    public static IQueryable<Track> GetById(ISession session, int id) =>
        session.Query<Track>().Where(t => t.Id == id);
}
```

FILE: TrackRepository.GetByInvoiceId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByInvoiceId
{
    public static IQueryable<Track> GetByInvoiceId(ISession session, int id) =>
        session.Query<InvoiceLine>()
            .Where(il => il.InvoiceId == id)
            .Select(il => il.Track);
}
```

FILE: TrackRepository.GetByPlaylistId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByPlaylistId
{
    public static IQueryable<Track> GetByPlaylistId(ISession session, int id) =>
        session.Query<PlaylistTrack>()
            .Where(plt => plt.PlaylistId == id)
            .Select(plt => plt.Track);
}
```

FILE: TrackRepository.GetByArtistId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByArtistId
{
    public static IQueryable<Track> GetByArtistId(ISession session, int id) =>
        session.Query<Track>().Where(t => t.AlbumId == id);
}
```

FILE: TrackRepository.GetByAlbumId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByAlbumId
{
    public static IQueryable<Track> GetByAlbumId(ISession session, int id) =>
        session.Query<Track>().Where(t => t.AlbumId == id);
}
```

FILE: TrackRepository.GetByGenreId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByGenreId
{
    public static IQueryable<Track> GetByGenreId(ISession session, int id) =>
        session.Query<Track>().Where(t => t.GenreId == id);
}
```

FILE: TrackRepository.GetByMediaTypeId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByMediaTypeId
{
    public static IQueryable<Track> GetByMediaTypeId(ISession session, int id) =>
        session.Query<Track>().Where(t => t.MediaTypeId == id);
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact model version is not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace of entity and query files is Chinook.Domain.Entities, the namespace of the input entities. Query classes are named <Repository><Method> and sit in that namespace; each query is one file, so no HQL files were needed.",
    "Queries are written with the LINQ provider (session.Query<T>()), so each method returns IQueryable<TEntity>. Callers take the first row where the source used QueryFirstOrDefault (GetById, GetReportsTo); the source has no ORDER BY, so neither side guarantees an order.",
    "Album.GetById keeps the nullable int? parameter; a null id matches no row in either version.",
    "Joined queries are written as selects over the joined entity (for example InvoiceLine.Track, PlaylistTrack.Track). Every join in the source follows a NOT NULL foreign key to the table it joins, so the rows match. Duplicates are kept as in the INNER JOIN queries: one row per invoice line or playlist-track row.",
    "TrackRepository.GetByArtistId keeps the source SQL, which filters on Album.Id = @Id (the album id), not on an artist id. The name suggests an artist filter; the translation keeps the source behaviour and filters on AlbumId. Flagged as a likely defect in the source.",
    "PlaylistRepository.GetByTrackId and PlaylistTrackRepository.GetByTrackId use the corrected column names (Id, PlaylistId, TrackId) from the input notes.",
    "InvoiceRepository.GetByEmployeeId is not translated: the source throws NotImplementedException and runs no query.",
    "Add, Update, Delete, *Exists and the Dapper.Contrib usings are not translated, as the input notes state.",
    "Entity types drop the IConvertModel implementation, the Convert/ConvertAsync methods, the JSON and DataAnnotations attributes and the [Key] attribute, because the input's Chinook.Domain types are not part of this build and the rules forbid attributes on entities.",
    "Every mapped scalar and navigation property is kept. Scalar foreign-key properties are writable; the many-to-one navigations on the same column are insert=false and update=false, so NHibernate sees no duplicate writable column.",
    "not-null=\"true\" is set on many-to-one navigations only where the foreign-key column is NOT NULL. Track.MediaType is an exception to the nullable C# type, because its column is NOT NULL; Customer.SupportRep and Employee.ReportsToNavigation are nullable columns, so they have no not-null. This matters because a not-null many-to-one makes NHibernate use inner joins.",
    "Primary keys use the assigned generator, because the schema has no identity columns. The composite key of PlaylistTrack uses an embedded composite-id on the entity itself; the entity has no Equals/GetHashCode overrides, which the rules do not allow as extra members.",
    "decimal properties map to NUMERIC(10,2) with precision 10 and scale 2; DateTime properties map to DATETIME columns, typed DateTime.",
    "Non-nullable reference properties use the null-forgiving initializer = null! and collections use = new HashSet<T>(); these carry no attributes.",
    "The root element of the mapping has no assembly attribute; class names are resolved through the namespace attribute.",
    "The {{schema}} placeholder is written as the schema of each class element (schema attribute); table names are unqualified otherwise.",
    "No session factory, configuration or connection string is produced. The caller registers the mapping document and compiles the files.",
    "Nothing was compiled or run; the translation was written from knowledge of NHibernate 5.7 and has not been checked against the framework."
  ]
}
```