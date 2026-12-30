FILE: Album.cs | CSharpEntity
```csharp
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" auto-import="true">

  <class name="Chinook.Domain.Entities.Album" table="Album" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned"/>
    </id>
    <property name="Title" column="Title" type="String" length="160" not-null="true"/>
    <property name="ArtistId" column="ArtistId" type="Int32" not-null="true"/>
    <many-to-one name="Artist" column="ArtistId" class="Chinook.Domain.Entities.Artist" not-null="true"/>
    <bag name="Tracks" inverse="true">
      <key column="AlbumId"/>
      <one-to-many class="Chinook.Domain.Entities.Track"/>
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.Artist" table="Artist" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned"/>
    </id>
    <property name="Name" column="Name" type="String" length="120"/>
    <bag name="Albums" inverse="true">
      <key column="ArtistId"/>
      <one-to-many class="Chinook.Domain.Entities.Album"/>
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.Customer" table="Customer" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned"/>
    </id>
    <property name="FirstName" column="FirstName" type="String" length="40" not-null="true"/>
    <property name="LastName" column="LastName" type="String" length="20" not-null="true"/>
    <property name="Company" column="Company" type="String" length="80"/>
    <property name="Address" column="Address" type="String" length="70"/>
    <property name="City" column="City" type="String" length="40"/>
    <property name="State" column="State" type="String" length="40"/>
    <property name="Country" column="Country" type="String" length="40"/>
    <property name="PostalCode" column="PostalCode" type="String" length="10"/>
    <property name="Phone" column="Phone" type="String" length="24"/>
    <property name="Fax" column="Fax" type="String" length="24"/>
    <property name="Email" column="Email" type="String" length="60" not-null="true"/>
    <property name="SupportRepId" column="SupportRepId" type="Int32"/>
    <many-to-one name="SupportRep" column="SupportRepId" class="Chinook.Domain.Entities.Employee"/>
    <bag name="Invoices" inverse="true">
      <key column="CustomerId"/>
      <one-to-many class="Chinook.Domain.Entities.Invoice"/>
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.Employee" table="Employee" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned"/>
    </id>
    <property name="LastName" column="LastName" type="String" length="20" not-null="true"/>
    <property name="FirstName" column="FirstName" type="String" length="20" not-null="true"/>
    <property name="Title" column="Title" type="String" length="30"/>
    <property name="ReportsTo" column="ReportsTo" type="Int32"/>
    <property name="BirthDate" column="BirthDate" type="DateTime"/>
    <property name="HireDate" column="HireDate" type="DateTime"/>
    <property name="Address" column="Address" type="String" length="70"/>
    <property name="City" column="City" type="String" length="40"/>
    <property name="State" column="State" type="String" length="40"/>
    <property name="Country" column="Country" type="String" length="40"/>
    <property name="PostalCode" column="PostalCode" type="String" length="10"/>
    <property name="Phone" column="Phone" type="String" length="24"/>
    <property name="Fax" column="Fax" type="String" length="24"/>
    <property name="Email" column="Email" type="String" length="60"/>
    <many-to-one name="ReportsToNavigation" column="ReportsTo" class="Chinook.Domain.Entities.Employee"/>
    <bag name="Customers" inverse="true">
      <key column="SupportRepId"/>
      <one-to-many class="Chinook.Domain.Entities.Customer"/>
    </bag>
    <bag name="InverseReportsToNavigation" inverse="true">
      <key column="ReportsTo"/>
      <one-to-many class="Chinook.Domain.Entities.Employee"/>
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.Genre" table="Genre" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned"/>
    </id>
    <property name="Name" column="Name" type="String" length="120"/>
    <bag name="Tracks" inverse="true">
      <key column="GenreId"/>
      <one-to-many class="Chinook.Domain.Entities.Track"/>
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.Invoice" table="Invoice" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned"/>
    </id>
    <property name="CustomerId" column="CustomerId" type="Int32" not-null="true"/>
    <property name="InvoiceDate" column="InvoiceDate" type="DateTime" not-null="true"/>
    <property name="BillingAddress" column="BillingAddress" type="String" length="70"/>
    <property name="BillingCity" column="BillingCity" type="String" length="40"/>
    <property name="BillingState" column="BillingState" type="String" length="40"/>
    <property name="BillingCountry" column="BillingCountry" type="String" length="40"/>
    <property name="BillingPostalCode" column="BillingPostalCode" type="String" length="10"/>
    <property name="Total" column="Total" type="Decimal" precision="10" scale="2" not-null="true"/>
    <many-to-one name="Customer" column="CustomerId" class="Chinook.Domain.Entities.Customer" not-null="true"/>
    <bag name="InvoiceLines" inverse="true">
      <key column="InvoiceId"/>
      <one-to-many class="Chinook.Domain.Entities.InvoiceLine"/>
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.InvoiceLine" table="InvoiceLine" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned"/>
    </id>
    <property name="InvoiceId" column="InvoiceId" type="Int32" not-null="true"/>
    <property name="TrackId" column="TrackId" type="Int32" not-null="true"/>
    <property name="UnitPrice" column="UnitPrice" type="Decimal" precision="10" scale="2" not-null="true"/>
    <property name="Quantity" column="Quantity" type="Int32" not-null="true"/>
    <many-to-one name="Invoice" column="InvoiceId" class="Chinook.Domain.Entities.Invoice" not-null="true"/>
    <many-to-one name="Track" column="TrackId" class="Chinook.Domain.Entities.Track" not-null="true"/>
  </class>

  <class name="Chinook.Domain.Entities.MediaType" table="MediaType" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned"/>
    </id>
    <property name="Name" column="Name" type="String" length="120"/>
    <bag name="Tracks" inverse="true">
      <key column="MediaTypeId"/>
      <one-to-many class="Chinook.Domain.Entities.Track"/>
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.Playlist" table="Playlist" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned"/>
    </id>
    <property name="Name" column="Name" type="String" length="120"/>
    <bag name="PlaylistTracks" inverse="true">
      <key column="PlaylistId"/>
      <one-to-many class="Chinook.Domain.Entities.PlaylistTrack"/>
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.PlaylistTrack" table="PlaylistTrack" schema="{{schema}}">
    <composite-id>
      <key-property name="PlaylistId" column="PlaylistId" type="Int32"/>
      <key-property name="TrackId" column="TrackId" type="Int32"/>
    </composite-id>
    <many-to-one name="Playlist" column="PlaylistId" class="Chinook.Domain.Entities.Playlist" not-null="true" insert="false" update="false"/>
    <many-to-one name="Track" column="TrackId" class="Chinook.Domain.Entities.Track" not-null="true" insert="false" update="false"/>
  </class>

  <class name="Chinook.Domain.Entities.Track" table="Track" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned"/>
    </id>
    <property name="Name" column="Name" type="String" length="200" not-null="true"/>
    <property name="AlbumId" column="AlbumId" type="Int32"/>
    <property name="MediaTypeId" column="MediaTypeId" type="Int32" not-null="true"/>
    <property name="GenreId" column="GenreId" type="Int32"/>
    <property name="Composer" column="Composer" type="String" length="220"/>
    <property name="Milliseconds" column="Milliseconds" type="Int32" not-null="true"/>
    <property name="Bytes" column="Bytes" type="Int32"/>
    <property name="UnitPrice" column="UnitPrice" type="Decimal" precision="10" scale="2" not-null="true"/>
    <many-to-one name="Album" column="AlbumId" class="Chinook.Domain.Entities.Album"/>
    <many-to-one name="Genre" column="GenreId" class="Chinook.Domain.Entities.Genre"/>
    <many-to-one name="MediaType" column="MediaTypeId" class="Chinook.Domain.Entities.MediaType" not-null="true"/>
    <bag name="InvoiceLines" inverse="true">
      <key column="TrackId"/>
      <one-to-many class="Chinook.Domain.Entities.InvoiceLine"/>
    </bag>
    <bag name="PlaylistTracks" inverse="true">
      <key column="TrackId"/>
      <one-to-many class="Chinook.Domain.Entities.PlaylistTrack"/>
    </bag>
  </class>

</hibernate-mapping>
```

FILE: AlbumGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumGetAll
{
    public static IQuery GetAll(ISession session) =>
        session.CreateQuery("from Chinook.Domain.Entities.Album");
}
```

FILE: AlbumGetAll.hql | HqlQuery
```
from Chinook.Domain.Entities.Album
```

FILE: AlbumGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumGetById
{
    public static IQuery GetById(ISession session, int? id) =>
        session.CreateQuery("from Chinook.Domain.Entities.Album a where a.Id = :id").SetParameter("id", id);
}
```

FILE: AlbumGetById.hql | HqlQuery
```
from Chinook.Domain.Entities.Album a where a.Id = :id
```

FILE: AlbumGetByArtistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumGetByArtistId
{
    public static IQuery GetByArtistId(ISession session, int id) =>
        session.CreateQuery("from Chinook.Domain.Entities.Album a where a.ArtistId = :id").SetParameter("id", id);
}
```

FILE: AlbumGetByArtistId.hql | HqlQuery
```
from Chinook.Domain.Entities.Album a where a.ArtistId = :id
```

FILE: ArtistGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class ArtistGetAll
{
    public static IQuery GetAll(ISession session) =>
        session.CreateQuery("from Chinook.Domain.Entities.Artist");
}
```

FILE: ArtistGetAll.hql | HqlQuery
```
from Chinook.Domain.Entities.Artist
```

FILE: ArtistGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class ArtistGetById
{
    public static IQuery GetById(ISession session, int id) =>
        session.CreateQuery("from Chinook.Domain.Entities.Artist a where a.Id = :id").SetParameter("id", id);
}
```

FILE: ArtistGetById.hql | HqlQuery
```
from Chinook.Domain.Entities.Artist a where a.Id = :id
```

FILE: CustomerGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerGetAll
{
    public static IQuery GetAll(ISession session) =>
        session.CreateQuery("from Chinook.Domain.Entities.Customer");
}
```

FILE: CustomerGetAll.hql | HqlQuery
```
from Chinook.Domain.Entities.Customer
```

FILE: CustomerGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerGetById
{
    public static IQuery GetById(ISession session, int id) =>
        session.CreateQuery("from Chinook.Domain.Entities.Customer c where c.Id = :id").SetParameter("id", id);
}
```

FILE: CustomerGetById.hql | HqlQuery
```
from Chinook.Domain.Entities.Customer c where c.Id = :id
```

FILE: CustomerGetBySupportRepId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerGetBySupportRepId
{
    public static IQuery GetBySupportRepId(ISession session, int id) =>
        session.CreateQuery("from Chinook.Domain.Entities.Customer c where c.SupportRepId = :id").SetParameter("id", id);
}
```

FILE: CustomerGetBySupportRepId.hql | HqlQuery
```
from Chinook.Domain.Entities.Customer c where c.SupportRepId = :id
```

FILE: EmployeeGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeGetAll
{
    public static IQuery GetAll(ISession session) =>
        session.CreateQuery("from Chinook.Domain.Entities.Employee");
}
```

FILE: EmployeeGetAll.hql | HqlQuery
```
from Chinook.Domain.Entities.Employee
```

FILE: EmployeeGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeGetById
{
    public static IQuery GetById(ISession session, int id) =>
        session.CreateQuery("from Chinook.Domain.Entities.Employee e where e.Id = :id").SetParameter("id", id);
}
```

FILE: EmployeeGetById.hql | HqlQuery
```
from Chinook.Domain.Entities.Employee e where e.Id = :id
```

FILE: EmployeeGetReportsTo.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeGetReportsTo
{
    public static IQuery GetReportsTo(ISession session, int id) =>
        session.CreateQuery("from Chinook.Domain.Entities.Employee e where e.Id = :id").SetParameter("id", id);
}
```

FILE: EmployeeGetReportsTo.hql | HqlQuery
```
from Chinook.Domain.Entities.Employee e where e.Id = :id
```

FILE: EmployeeGetDirectReports.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeGetDirectReports
{
    public static IQuery GetDirectReports(ISession session, int id) =>
        session.CreateQuery("from Chinook.Domain.Entities.Employee e where e.ReportsTo = :id").SetParameter("id", id);
}
```

FILE: EmployeeGetDirectReports.hql | HqlQuery
```
from Chinook.Domain.Entities.Employee e where e.ReportsTo = :id
```

FILE: GenreGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class GenreGetAll
{
    public static IQuery GetAll(ISession session) =>
        session.CreateQuery("from Chinook.Domain.Entities.Genre");
}
```

FILE: GenreGetAll.hql | HqlQuery
```
from Chinook.Domain.Entities.Genre
```

FILE: GenreGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class GenreGetById
{
    public static IQuery GetById(ISession session, int id) =>
        session.CreateQuery("from Chinook.Domain.Entities.Genre g where g.Id = :id").SetParameter("id", id);
}
```

FILE: GenreGetById.hql | HqlQuery
```
from Chinook.Domain.Entities.Genre g where g.Id = :id
```

FILE: InvoiceLineGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetAll
{
    public static IQuery GetAll(ISession session) =>
        session.CreateQuery("from Chinook.Domain.Entities.InvoiceLine");
}
```

FILE: InvoiceLineGetAll.hql | HqlQuery
```
from Chinook.Domain.Entities.InvoiceLine
```

FILE: InvoiceLineGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetById
{
    public static IQuery GetById(ISession session, int id) =>
        session.CreateQuery("from Chinook.Domain.Entities.InvoiceLine il where il.Id = :id").SetParameter("id", id);
}
```

FILE: InvoiceLineGetById.hql | HqlQuery
```
from Chinook.Domain.Entities.InvoiceLine il where il.Id = :id
```

FILE: InvoiceLineGetByInvoiceId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetByInvoiceId
{
    public static IQuery GetByInvoiceId(ISession session, int id) =>
        session.CreateQuery("from Chinook.Domain.Entities.InvoiceLine il where il.InvoiceId = :id").SetParameter("id", id);
}
```

FILE: InvoiceLineGetByInvoiceId.hql | HqlQuery
```
from Chinook.Domain.Entities.InvoiceLine il where il.InvoiceId = :id
```

FILE: InvoiceLineGetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetByTrackId
{
    public static IQuery GetByTrackId(ISession session, int id) =>
        session.CreateQuery("from Chinook.Domain.Entities.InvoiceLine il where il.TrackId = :id").SetParameter("id", id);
}
```

FILE: InvoiceLineGetByTrackId.hql | HqlQuery
```
from Chinook.Domain.Entities.InvoiceLine il where il.TrackId = :id
```

FILE: InvoiceGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceGetAll
{
    public static IQuery GetAll(ISession session) =>
        session.CreateQuery("from Chinook.Domain.Entities.Invoice");
}
```

FILE: InvoiceGetAll.hql | HqlQuery
```
from Chinook.Domain.Entities.Invoice
```

FILE: InvoiceGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceGetById
{
    public static IQuery GetById(ISession session, int id) =>
        session.CreateQuery("from Chinook.Domain.Entities.Invoice i where i.Id = :id").SetParameter("id", id);
}
```

FILE: InvoiceGetById.hql | HqlQuery
```
from Chinook.Domain.Entities.Invoice i where i.Id = :id
```

FILE: InvoiceGetByEmployeeId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceGetByEmployeeId
{
    public static IQuery GetByEmployeeId(ISession session, int id) =>
        session.CreateQuery("from Chinook.Domain.Entities.Invoice i where i.CustomerId in (select c.Id from Chinook.Domain.Entities.Customer c where c.SupportRepId = 5)")
               .SetParameter("id", id);
}
```

FILE: InvoiceGetByEmployeeId.hql | HqlQuery
```
from Chinook.Domain.Entities.Invoice i where i.CustomerId in (select c.Id from Chinook.Domain.Entities.Customer c where c.SupportRepId = 5)
```

FILE: InvoiceGetByCustomerId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceGetByCustomerId
{
    public static IQuery GetByCustomerId(ISession session, int id) =>
        session.CreateQuery("from Chinook.Domain.Entities.Invoice i where i.CustomerId = :id").SetParameter("id", id);
}
```

FILE: InvoiceGetByCustomerId.hql | HqlQuery
```
from Chinook.Domain.Entities.Invoice i where i.CustomerId = :id
```

FILE: MediaTypeGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class MediaTypeGetAll
{
    public static IQuery GetAll(ISession session) =>
        session.CreateQuery("from Chinook.Domain.Entities.MediaType");
}
```

FILE: MediaTypeGetAll.hql | HqlQuery
```
from Chinook.Domain.Entities.MediaType
```

FILE: MediaTypeGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class MediaTypeGetById
{
    public static IQuery GetById(ISession session, int id) =>
        session.CreateQuery("from Chinook.Domain.Entities.MediaType m where m.Id = :id").SetParameter("id", id);
}
```

FILE: MediaTypeGetById.hql | HqlQuery
```
from Chinook.Domain.Entities.MediaType m where m.Id = :id
```

FILE: PlaylistGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistGetAll
{
    public static IQuery GetAll(ISession session) =>
        session.CreateQuery("from Chinook.Domain.Entities.Playlist");
}
```

FILE: PlaylistGetAll.hql | HqlQuery
```
from Chinook.Domain.Entities.Playlist
```

FILE: PlaylistGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistGetById
{
    public static IQuery GetById(ISession session, int id) =>
        session.CreateQuery("from Chinook.Domain.Entities.Playlist p where p.Id = :id").SetParameter("id", id);
}
```

FILE: PlaylistGetById.hql | HqlQuery
```
from Chinook.Domain.Entities.Playlist p where p.Id = :id
```

FILE: PlaylistGetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistGetByTrackId
{
    public static IQuery GetByTrackId(ISession session, int id) =>
        session.CreateQuery("from Chinook.Domain.Entities.Playlist p where p.Id in (select pt.PlaylistId from Chinook.Domain.Entities.PlaylistTrack pt where pt.TrackId = :id)")
               .SetParameter("id", id);
}
```

FILE: PlaylistGetByTrackId.hql | HqlQuery
```
from Chinook.Domain.Entities.Playlist p where p.Id in (select pt.PlaylistId from Chinook.Domain.Entities.PlaylistTrack pt where pt.TrackId = :id)
```

FILE: TrackGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetAll
{
    public static IQuery GetAll(ISession session) =>
        session.CreateQuery("from Chinook.Domain.Entities.Track");
}
```

FILE: TrackGetAll.hql | HqlQuery
```
from Chinook.Domain.Entities.Track
```

FILE: TrackGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetById
{
    public static IQuery GetById(ISession session, int id) =>
        session.CreateQuery("from Chinook.Domain.Entities.Track t where t.Id = :id").SetParameter("id", id);
}
```

FILE: TrackGetById.hql | HqlQuery
```
from Chinook.Domain.Entities.Track t where t.Id = :id
```

FILE: TrackGetByAlbumId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByAlbumId
{
    public static IQuery GetByAlbumId(ISession session, int id) =>
        session.CreateQuery("from Chinook.Domain.Entities.Track t where t.AlbumId = :id").SetParameter("id", id);
}
```

FILE: TrackGetByAlbumId.hql | HqlQuery
```
from Chinook.Domain.Entities.Track t where t.AlbumId = :id
```

FILE: TrackGetByGenreId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByGenreId
{
    public static IQuery GetByGenreId(ISession session, int id) =>
        session.CreateQuery("from Chinook.Domain.Entities.Track t where t.GenreId = :id").SetParameter("id", id);
}
```

FILE: TrackGetByGenreId.hql | HqlQuery
```
from Chinook.Domain.Entities.Track t where t.GenreId = :id
```

FILE: TrackGetByMediaTypeId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByMediaTypeId
{
    public static IQuery GetByMediaTypeId(ISession session, int id) =>
        session.CreateQuery("from Chinook.Domain.Entities.Track t where t.MediaTypeId = :id").SetParameter("id", id);
}
```

FILE: TrackGetByMediaTypeId.hql | HqlQuery
```
from Chinook.Domain.Entities.Track t where t.MediaTypeId = :id
```

FILE: TrackGetByPlaylistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByPlaylistId
{
    public static IQuery GetByPlaylistId(ISession session, int id) =>
        session.CreateQuery("from Chinook.Domain.Entities.Track t where t.Id in (select pt.TrackId from Chinook.Domain.Entities.PlaylistTrack pt where pt.PlaylistId = :id)")
               .SetParameter("id", id);
}
```

FILE: TrackGetByPlaylistId.hql | HqlQuery
```
from Chinook.Domain.Entities.Track t where t.Id in (select pt.TrackId from Chinook.Domain.Entities.PlaylistTrack pt where pt.PlaylistId = :id)
```

FILE: TrackGetByArtistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByArtistId
{
    public static IQuery GetByArtistId(ISession session, int id) =>
        session.CreateQuery("from Chinook.Domain.Entities.Track t where t.AlbumId in (select a.Id from Chinook.Domain.Entities.Album a where a.ArtistId = 5)")
               .SetParameter("id", id);
}
```

FILE: TrackGetByArtistId.hql | HqlQuery
```
from Chinook.Domain.Entities.Track t where t.AlbumId in (select a.Id from Chinook.Domain.Entities.Album a where a.ArtistId = 5)
```

FILE: TrackGetByInvoiceId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByInvoiceId
{
    public static IQuery GetByInvoiceId(ISession session, int id) =>
        session.CreateQuery("from Chinook.Domain.Entities.Track t where t.Id in (select il.TrackId from Chinook.Domain.Entities.InvoiceLine il where il.InvoiceId = :id)")
               .SetParameter("id", id);
}
```

FILE: TrackGetByInvoiceId.hql | HqlQuery
```
from Chinook.Domain.Entities.Track t where t.Id in (select il.TrackId from Chinook.Domain.Entities.InvoiceLine il where il.InvoiceId = :id)
```

REPORT:

```json
{
  "model": "Anthropic Claude",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The mapping document had failed to load because it named the persistent classes by their simple names ('Album', 'Track', ...) while the entity classes live in the namespace Chinook.Domain.Entities; NHibernate resolved the type name against the caller's assembly and found no such type. Every class name in the mapping (class name, many-to-one class, one-to-many class) is therefore written fully qualified as Chinook.Domain.Entities.<Entity>, and the HQL statements name the entities the same way, so no query relies on auto-import. No assembly attribute is written on the root element, as the task requires.",
    "Namespace of the input entity classes (Chinook.Domain.Entities) was kept and is also used by the query files, as the answer form requires; the entity files use a file-scoped namespace.",
    "The IConvertModel<TApi> interface, the *ApiModel types and the Convert/ConvertAsync methods were dropped: those types belong to another assembly that the caller's build does not supply. Only the mapped state (properties and navigations) and the parameterless constructors that initialise the collections were kept.",
    "Each repository became a set of static query methods, one method per source query method, in one file each. Method names are the source names (GetAll, GetById, GetByArtistId, ...). Because several repositories share a method name (e.g. GetAll), the class names and the file names were prefixed with the entity name (AlbumGetAll.cs / AlbumGetAll.hql, ...) so that no two files or types collide; the method names themselves are unchanged.",
    "The ChinookContext (DbSet properties, indexes, HasMaxLength, HasColumnType, constraint names) has no counterpart in NHibernate: the indexes and the foreign-key constraint names are database objects that the mapping does not create; the string lengths, nullability and decimal precision/scale were carried into the hbm.xml properties, and the table names plus the {{schema}} schema were written on every <class>.",
    "AsNoTrackingWithIdentityResolution has no NHibernate counterpart in a read-only query, so it was dropped; the HQL selects the entity type only, which returns the same rows.",
    "FindAsync (GetById) returns a tracked entity or null; the translation returns an IQuery over 'from X where x.Id = :id', which yields at most the same single row. AlbumRepository.GetById keeps the source's nullable parameter type (int? id) and is bound with SetParameter(\"id\", id); if the caller passes null, NHibernate binds a null parameter and no row matches.",
    "EmployeeRepository.GetReportsTo is, in the source, the same call as GetById (FindAsync(id)), so it is translated as the same query over Employee by Id, not as a query by the ReportsTo column.",
    "The EF Core Any(...) sub-queries were translated as non-correlated 'in (select ...)' HQL sub-queries, which produce the same rows as EXISTS in these cases (the outer columns compared are primary keys, and a NULL AlbumId matches nothing under either form).",
    "The constants 5 hard-coded in the source (GetByEmployeeId's SupportRepId == 5, GetByArtistId's ArtistId == 5) were kept as literals in the HQL, exactly as the source query uses them; the repository parameter 'id' of those two methods is therefore bound but unused by the source predicate. It is still bound so that the method signature and the rule that every parameter is set hold.",
    "Identifier strategy is 'assigned' for every class: the tables have no IDENTITY column (the columns are plain INT NOT NULL) and the translation performs no writes, so no generator can be derived from the database; 'assigned' avoids NHibernate assuming an identity column.",
    "For each one-to-many/many-to-one pair the many-to-one side is the owning (writable) side and the collections are mapped inverse=\"true\", which keeps the reads identical. PlaylistTrack has a composite key over PlaylistId and TrackId, so its two many-to-one associations are mapped with insert=\"false\" update=\"false\" on the same columns as the key properties, and Playlist.PlaylistTracks / Track.PlaylistTracks are inverse collections over those columns.",
    "The mapping root sets no default-lazy attribute, so classes are not proxied by default while collections stay lazily loaded (the NHibernate default). Lazy proxies were left out because nothing in the source reads depends on them and they would add surrogate-identity behaviour the EF Core reads do not have. No fetch plans or orderings were added: the source queries specify none, so row order is whatever SQL Server returns.",
    "C# nullability of the entity properties mirrors the source (non-nullable strings and required navigations are non-nullable, given a 'null!' initialiser to satisfy the nullable-enabled build; optional ones stay nullable). The database column nullability is expressed in the mapping via not-null, independently of the C# declaration; Customer.SupportRep and Employee.ReportsToNavigation are optional in the database although the source declares them non-nullable.",
    "The mapping document carries no assembly attribute and no xsi:schemaLocation; the root uses only the default NHibernate mapping namespace, with auto-import set.",
    "No tool, web access, repository, file system access or code execution was used, and no context beyond this message was supplied or used."
  ]
}
```