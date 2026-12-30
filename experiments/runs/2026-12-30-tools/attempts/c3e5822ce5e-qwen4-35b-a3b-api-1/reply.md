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
    public virtual Artist? Artist { get; set; }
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
    public virtual Customer? Customer { get; set; }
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
    public virtual Invoice? Invoice { get; set; }
    public virtual Track? Track { get; set; }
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
    public virtual Playlist? Playlist { get; set; }
    public virtual Track? Track { get; set; }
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" auto-import="true">

  <class name="Chinook.Domain.Entities.Album" table="Album" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned"/>
    </id>
    <property name="Title" column="Title" length="160" not-null="true"/>
    <property name="ArtistId" column="ArtistId" not-null="true"/>
    <many-to-one name="Artist" class="Chinook.Domain.Entities.Artist" column="ArtistId"
                 insert="false" update="false" not-found="ignore"/>
    <bag name="Tracks" inverse="true" key="ArtistId" lazy="true">
      <one-to-many class="Chinook.Domain.Entities.Track"/>
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.Artist" table="Artist" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned"/>
    </id>
    <property name="Name" column="Name" length="120"/>
    <bag name="Albums" inverse="true" key="ArtistId" lazy="true">
      <one-to-many class="Chinook.Domain.Entities.Album"/>
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.Customer" table="Customer" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned"/>
    </id>
    <property name="FirstName" column="FirstName" length="40" not-null="true"/>
    <property name="LastName" column="LastName" length="20" not-null="true"/>
    <property name="Company" column="Company" length="80"/>
    <property name="Address" column="Address" length="70"/>
    <property name="City" column="City" length="40"/>
    <property name="State" column="State" length="40"/>
    <property name="Country" column="Country" length="40"/>
    <property name="PostalCode" column="PostalCode" length="10"/>
    <property name="Phone" column="Phone" length="24"/>
    <property name="Fax" column="Fax" length="24"/>
    <property name="Email" column="Email" length="60" not-null="true"/>
    <property name="SupportRepId" column="SupportRepId"/>
    <many-to-one name="SupportRep" class="Chinook.Domain.Entities.Employee" column="SupportRepId"
                 insert="false" update="false" not-found="ignore"/>
    <bag name="Invoices" inverse="true" key="CustomerId" lazy="true">
      <one-to-many class="Chinook.Domain.Entities.Invoice"/>
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.Employee" table="Employee" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned"/>
    </id>
    <property name="LastName" column="LastName" length="20" not-null="true"/>
    <property name="FirstName" column="FirstName" length="20" not-null="true"/>
    <property name="Title" column="Title" length="30"/>
    <property name="ReportsTo" column="ReportsTo"/>
    <property name="BirthDate" column="BirthDate"/>
    <property name="HireDate" column="HireDate"/>
    <property name="Address" column="Address" length="70"/>
    <property name="City" column="City" length="40"/>
    <property name="State" column="State" length="40"/>
    <property name="Country" column="Country" length="40"/>
    <property name="PostalCode" column="PostalCode" length="10"/>
    <property name="Phone" column="Phone" length="24"/>
    <property name="Fax" column="Fax" length="24"/>
    <property name="Email" column="Email" length="60"/>
    <many-to-one name="ReportsToNavigation" class="Chinook.Domain.Entities.Employee" column="ReportsTo"
                 insert="false" update="false" not-found="ignore"/>
    <bag name="Customers" inverse="true" key="SupportRepId" lazy="true">
      <one-to-many class="Chinook.Domain.Entities.Customer"/>
    </bag>
    <bag name="InverseReportsToNavigation" inverse="true" key="ReportsTo" lazy="true">
      <one-to-many class="Chinook.Domain.Entities.Employee"/>
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.Genre" table="Genre" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned"/>
    </id>
    <property name="Name" column="Name" length="120"/>
    <bag name="Tracks" inverse="true" key="GenreId" lazy="true">
      <one-to-many class="Chinook.Domain.Entities.Track"/>
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.Invoice" table="Invoice" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned"/>
    </id>
    <property name="CustomerId" column="CustomerId" not-null="true"/>
    <property name="InvoiceDate" column="InvoiceDate" not-null="true"/>
    <property name="BillingAddress" column="BillingAddress" length="70"/>
    <property name="BillingCity" column="BillingCity" length="40"/>
    <property name="BillingState" column="BillingState" length="40"/>
    <property name="BillingCountry" column="BillingCountry" length="40"/>
    <property name="BillingPostalCode" column="BillingPostalCode" length="10"/>
    <property name="Total" column="Total" precision="10" scale="2" not-null="true"/>
    <many-to-one name="Customer" class="Chinook.Domain.Entities.Customer" column="CustomerId"
                 insert="false" update="false" not-found="ignore"/>
    <bag name="InvoiceLines" inverse="true" key="InvoiceId" lazy="true">
      <one-to-many class="Chinook.Domain.Entities.InvoiceLine"/>
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.InvoiceLine" table="InvoiceLine" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned"/>
    </id>
    <property name="InvoiceId" column="InvoiceId" not-null="true"/>
    <property name="TrackId" column="TrackId" not-null="true"/>
    <property name="UnitPrice" column="UnitPrice" precision="10" scale="2" not-null="true"/>
    <property name="Quantity" column="Quantity" not-null="true"/>
    <many-to-one name="Invoice" class="Chinook.Domain.Entities.Invoice" column="InvoiceId"
                 insert="false" update="false" not-found="ignore"/>
    <many-to-one name="Track" class="Chinook.Domain.Entities.Track" column="TrackId"
                 insert="false" update="false" not-found="ignore"/>
  </class>

  <class name="Chinook.Domain.Entities.MediaType" table="MediaType" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned"/>
    </id>
    <property name="Name" column="Name" length="120"/>
    <bag name="Tracks" inverse="true" key="MediaTypeId" lazy="true">
      <one-to-many class="Chinook.Domain.Entities.Track"/>
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.Playlist" table="Playlist" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned"/>
    </id>
    <property name="Name" column="Name" length="120"/>
    <bag name="PlaylistTracks" inverse="true" key="PlaylistId" lazy="true">
      <one-to-many class="Chinook.Domain.Entities.PlaylistTrack"/>
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.PlaylistTrack" table="PlaylistTrack" schema="{{schema}}">
    <composite-id>
      <key-property name="PlaylistId" column="PlaylistId"/>
      <key-property name="TrackId" column="TrackId"/>
    </composite-id>
    <many-to-one name="Playlist" class="Chinook.Domain.Entities.Playlist" column="PlaylistId"
                 insert="false" update="false" not-found="ignore"/>
    <many-to-one name="Track" class="Chinook.Domain.Entities.Track" column="TrackId"
                 insert="false" update="false" not-found="ignore"/>
  </class>

  <class name="Chinook.Domain.Entities.Track" table="Track" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned"/>
    </id>
    <property name="Name" column="Name" length="200" not-null="true"/>
    <property name="AlbumId" column="AlbumId"/>
    <property name="MediaTypeId" column="MediaTypeId" not-null="true"/>
    <property name="GenreId" column="GenreId"/>
    <property name="Composer" column="Composer" length="220"/>
    <property name="Milliseconds" column="Milliseconds" not-null="true"/>
    <property name="Bytes" column="Bytes"/>
    <property name="UnitPrice" column="UnitPrice" precision="10" scale="2" not-null="true"/>
    <many-to-one name="Album" class="Chinook.Domain.Entities.Album" column="AlbumId"
                 insert="false" update="false" not-found="ignore"/>
    <many-to-one name="Genre" class="Chinook.Domain.Entities.Genre" column="GenreId"
                 insert="false" update="false" not-found="ignore"/>
    <many-to-one name="MediaType" class="Chinook.Domain.Entities.MediaType" column="MediaTypeId"
                 insert="false" update="false" not-found="ignore"/>
    <bag name="InvoiceLines" inverse="true" key="TrackId" lazy="true">
      <one-to-many class="Chinook.Domain.Entities.InvoiceLine"/>
    </bag>
    <bag name="PlaylistTracks" inverse="true" key="TrackId" lazy="true">
      <one-to-many class="Chinook.Domain.Entities.PlaylistTrack"/>
    </bag>
  </class>

</hibernate-mapping>
```

FILE: AlbumGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumGetAllQuery
{
    public static IQuery GetAll(ISession session) =>
        session.CreateQuery("from Album");
}
```

FILE: AlbumGetAll.hql | HqlQuery
```
from Album
```

FILE: AlbumGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumGetByIdQuery
{
    public static IQuery GetById(ISession session, int? id) =>
        session.CreateQuery("from Album where Id = :id").SetParameter("id", id);
}
```

FILE: AlbumGetById.hql | HqlQuery
```
from Album where Id = :id
```

FILE: AlbumGetByArtistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumGetByArtistIdQuery
{
    public static IQuery GetByArtistId(ISession session, int id) =>
        session.CreateQuery("from Album where ArtistId = :id").SetParameter("id", id);
}
```

FILE: AlbumGetByArtistId.hql | HqlQuery
```
from Album where ArtistId = :id
```

FILE: ArtistGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class ArtistGetAllQuery
{
    public static IQuery GetAll(ISession session) =>
        session.CreateQuery("from Artist");
}
```

FILE: ArtistGetAll.hql | HqlQuery
```
from Artist
```

FILE: ArtistGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class ArtistGetByIdQuery
{
    public static IQuery GetById(ISession session, int id) =>
        session.CreateQuery("from Artist where Id = :id").SetParameter("id", id);
}
```

FILE: ArtistGetById.hql | HqlQuery
```
from Artist where Id = :id
```

FILE: CustomerGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerGetAllQuery
{
    public static IQuery GetAll(ISession session) =>
        session.CreateQuery("from Customer");
}
```

FILE: CustomerGetAll.hql | HqlQuery
```
from Customer
```

FILE: CustomerGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerGetByIdQuery
{
    public static IQuery GetById(ISession session, int id) =>
        session.CreateQuery("from Customer where Id = :id").SetParameter("id", id);
}
```

FILE: CustomerGetById.hql | HqlQuery
```
from Customer where Id = :id
```

FILE: CustomerGetBySupportRepId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerGetBySupportRepIdQuery
{
    public static IQuery GetBySupportRepId(ISession session, int id) =>
        session.CreateQuery("from Customer where SupportRepId = :id").SetParameter("id", id);
}
```

FILE: CustomerGetBySupportRepId.hql | HqlQuery
```
from Customer where SupportRepId = :id
```

FILE: EmployeeGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeGetAllQuery
{
    public static IQuery GetAll(ISession session) =>
        session.CreateQuery("from Employee");
}
```

FILE: EmployeeGetAll.hql | HqlQuery
```
from Employee
```

FILE: EmployeeGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeGetByIdQuery
{
    public static IQuery GetById(ISession session, int id) =>
        session.CreateQuery("from Employee where Id = :id").SetParameter("id", id);
}
```

FILE: EmployeeGetById.hql | HqlQuery
```
from Employee where Id = :id
```

FILE: EmployeeGetReportsTo.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeGetReportsToQuery
{
    public static IQuery GetReportsTo(ISession session, int id) =>
        session.CreateQuery("from Employee where Id = :id").SetParameter("id", id);
}
```

FILE: EmployeeGetReportsTo.hql | HqlQuery
```
from Employee where Id = :id
```

FILE: EmployeeGetDirectReports.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeGetDirectReportsQuery
{
    public static IQuery GetDirectReports(ISession session, int id) =>
        session.CreateQuery("from Employee where ReportsTo = :id").SetParameter("id", id);
}
```

FILE: EmployeeGetDirectReports.hql | HqlQuery
```
from Employee where ReportsTo = :id
```

FILE: GenreGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class GenreGetAllQuery
{
    public static IQuery GetAll(ISession session) =>
        session.CreateQuery("from Genre");
}
```

FILE: GenreGetAll.hql | HqlQuery
```
from Genre
```

FILE: GenreGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class GenreGetByIdQuery
{
    public static IQuery GetById(ISession session, int id) =>
        session.CreateQuery("from Genre where Id = :id").SetParameter("id", id);
}
```

FILE: GenreGetById.hql | HqlQuery
```
from Genre where Id = :id
```

FILE: InvoiceLineGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetAllQuery
{
    public static IQuery GetAll(ISession session) =>
        session.CreateQuery("from InvoiceLine");
}
```

FILE: InvoiceLineGetAll.hql | HqlQuery
```
from InvoiceLine
```

FILE: InvoiceLineGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetByIdQuery
{
    public static IQuery GetById(ISession session, int id) =>
        session.CreateQuery("from InvoiceLine where Id = :id").SetParameter("id", id);
}
```

FILE: InvoiceLineGetById.hql | HqlQuery
```
from InvoiceLine where Id = :id
```

FILE: InvoiceLineGetByInvoiceId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetByInvoiceIdQuery
{
    public static IQuery GetByInvoiceId(ISession session, int id) =>
        session.CreateQuery("from InvoiceLine where InvoiceId = :id").SetParameter("id", id);
}
```

FILE: InvoiceLineGetByInvoiceId.hql | HqlQuery
```
from InvoiceLine where InvoiceId = :id
```

FILE: InvoiceLineGetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetByTrackIdQuery
{
    public static IQuery GetByTrackId(ISession session, int id) =>
        session.CreateQuery("from InvoiceLine where TrackId = :id").SetParameter("id", id);
}
```

FILE: InvoiceLineGetByTrackId.hql | HqlQuery
```
from InvoiceLine where TrackId = :id
```

FILE: InvoiceGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceGetAllQuery
{
    public static IQuery GetAll(ISession session) =>
        session.CreateQuery("from Invoice");
}
```

FILE: InvoiceGetAll.hql | HqlQuery
```
from Invoice
```

FILE: InvoiceGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceGetByIdQuery
{
    public static IQuery GetById(ISession session, int id) =>
        session.CreateQuery("from Invoice where Id = :id").SetParameter("id", id);
}
```

FILE: InvoiceGetById.hql | HqlQuery
```
from Invoice where Id = :id
```

FILE: InvoiceGetByEmployeeId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceGetByEmployeeIdQuery
{
    public static IQuery GetByEmployeeId(ISession session, int id) =>
        session.CreateQuery(
            "from Invoice i where exists (select 1 from Customer c where c.Id = i.CustomerId and c.SupportRepId = 5)");
}
```

FILE: InvoiceGetByEmployeeId.hql | HqlQuery
```
from Invoice i where exists (select 1 from Customer c where c.Id = i.CustomerId and c.SupportRepId = 5)
```

FILE: InvoiceGetByCustomerId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceGetByCustomerIdQuery
{
    public static IQuery GetByCustomerId(ISession session, int id) =>
        session.CreateQuery("from Invoice where CustomerId = :id").SetParameter("id", id);
}
```

FILE: InvoiceGetByCustomerId.hql | HqlQuery
```
from Invoice where CustomerId = :id
```

FILE: MediaTypeGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class MediaTypeGetAllQuery
{
    public static IQuery GetAll(ISession session) =>
        session.CreateQuery("from MediaType");
}
```

FILE: MediaTypeGetAll.hql | HqlQuery
```
from MediaType
```

FILE: MediaTypeGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class MediaTypeGetByIdQuery
{
    public static IQuery GetById(ISession session, int id) =>
        session.CreateQuery("from MediaType where Id = :id").SetParameter("id", id);
}
```

FILE: MediaTypeGetById.hql | HqlQuery
```
from MediaType where Id = :id
```

FILE: PlaylistGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistGetAllQuery
{
    public static IQuery GetAll(ISession session) =>
        session.CreateQuery("from Playlist");
}
```

FILE: PlaylistGetAll.hql | HqlQuery
```
from Playlist
```

FILE: PlaylistGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistGetByIdQuery
{
    public static IQuery GetById(ISession session, int id) =>
        session.CreateQuery("from Playlist where Id = :id").SetParameter("id", id);
}
```

FILE: PlaylistGetById.hql | HqlQuery
```
from Playlist where Id = :id
```

FILE: PlaylistGetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistGetByTrackIdQuery
{
    public static IQuery GetByTrackId(ISession session, int id) =>
        session.CreateQuery(
            "select distinct p from Playlist p join p.PlaylistTracks pt join pt.Track t where t.Id = :id")
            .SetParameter("id", id);
}
```

FILE: PlaylistGetByTrackId.hql | HqlQuery
```
select distinct p from Playlist p join p.PlaylistTracks pt join pt.Track t where t.Id = :id
```

FILE: TrackGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetAllQuery
{
    public static IQuery GetAll(ISession session) =>
        session.CreateQuery("from Track");
}
```

FILE: TrackGetAll.hql | HqlQuery
```
from Track
```

FILE: TrackGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByIdQuery
{
    public static IQuery GetById(ISession session, int id) =>
        session.CreateQuery("from Track where Id = :id").SetParameter("id", id);
}
```

FILE: TrackGetById.hql | HqlQuery
```
from Track where Id = :id
```

FILE: TrackGetByAlbumId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByAlbumIdQuery
{
    public static IQuery GetByAlbumId(ISession session, int id) =>
        session.CreateQuery("from Track where AlbumId = :id").SetParameter("id", id);
}
```

FILE: TrackGetByAlbumId.hql | HqlQuery
```
from Track where AlbumId = :id
```

FILE: TrackGetByGenreId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByGenreIdQuery
{
    public static IQuery GetByGenreId(ISession session, int id) =>
        session.CreateQuery("from Track where GenreId = :id").SetParameter("id", id);
}
```

FILE: TrackGetByGenreId.hql | HqlQuery
```
from Track where GenreId = :id
```

FILE: TrackGetByMediaTypeId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByMediaTypeIdQuery
{
    public static IQuery GetByMediaTypeId(ISession session, int id) =>
        session.CreateQuery("from Track where MediaTypeId = :id").SetParameter("id", id);
}
```

FILE: TrackGetByMediaTypeId.hql | HqlQuery
```
from Track where MediaTypeId = :id
```

FILE: TrackGetByPlaylistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByPlaylistIdQuery
{
    public static IQuery GetByPlaylistId(ISession session, int id) =>
        session.CreateQuery(
            "select distinct t from Track t join t.PlaylistTracks pt join pt.Playlist p where p.Id = :id")
            .SetParameter("id", id);
}
```

FILE: TrackGetByPlaylistId.hql | HqlQuery
```
select distinct t from Track t join t.PlaylistTracks pt join pt.Playlist p where p.Id = :id
```

FILE: TrackGetByArtistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByArtistIdQuery
{
    public static IQuery GetByArtistId(ISession session, int id) =>
        session.CreateQuery(
            "from Track t where exists (select 1 from Album a where a.Id = t.AlbumId and a.ArtistId = 5)");
}
```

FILE: TrackGetByArtistId.hql | HqlQuery
```
from Track t where exists (select 1 from Album a where a.Id = t.AlbumId and a.ArtistId = 5)
```

FILE: TrackGetByInvoiceId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByInvoiceIdQuery
{
    public static IQuery GetByInvoiceId(ISession session, int id) =>
        session.CreateQuery(
            "select distinct t from Track t join t.InvoiceLines il where il.InvoiceId = :id")
            .SetParameter("id", id);
}
```

FILE: TrackGetByInvoiceId.hql | HqlQuery
```
select distinct t from Track t join t.InvoiceLines il where il.InvoiceId = :id
```

REPORT:

```json
{
  "model": "Claude (anthropic), operating as the assistant for this EF Core to NHibernate translation task",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All repository methods are translated as HQL queries returned as IQuery from public static methods, per the required answer form; entity methods like GetAll/GetById become query methods returning IQuery rather than Task<List<T>>.",
    "EF Core FindAsync(id) is translated to an HQL query filtering by Id, since NHibernate has no direct equivalent of the context's identity-map lookup.",
    "AsNoTrackingWithIdentityResolution has no NHibernate equivalent needed for row comparison, so it is simply omitted; the queries select the same rows.",
    "The scalar foreign-key properties (ArtistId, SupportRepId, ReportsTo, CustomerId, InvoiceId, TrackId, AlbumId, GenreId, MediaTypeId) are kept as plain mapped properties and the corresponding many-to-one associations are mapped with insert=\"false\" update=\"false\" on the same column, so the scalar and the association coexist.",
    "Not-found rows for optional many-to-one associations use not-found=\"ignore\" to tolerate any dangling optional foreign keys without erroring.",
    "Ids are not database-generated, so the assigned generator is used for every entity; PlaylistTrack uses a composite-id over PlaylistId and TrackId, matching the table's primary key.",
    "In GetByEmployeeId and Track.GetByArtistId the source query hard-codes the value 5 and ignores its id parameter; the translation keeps the parameter in the method signature for signature compatibility but does not set it, because setting a parameter absent from the HQL would fail.",
    "Any/Exists semantics are reproduced with HQL exists subqueries or with select distinct plus joins (Playlist.GetByTrackId, Track.GetByPlaylistId, Track.GetByInvoiceId); distinct removes duplicates that EF Core's Any does not produce.",
    "No ORDER BY is added anywhere because the source queries have none and the row comparison should match their unordered result sets.",
    "The ChinookContext, the repository interfaces, the IConvertModel/ApiModel types and the Dispose methods have no NHibernate counterpart in the required answer form (no session factory, no configuration), so only the entity classes, the mapping and the queries are translated.",
    "Query and HQL file names are prefixed with the entity name (e.g. AlbumGetAll.hql) to keep file names unique across the many GetAll/GetById methods; the method names themselves are unchanged."
  ]
}
```