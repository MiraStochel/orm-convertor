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
    public virtual string Title { get; set; }
    public virtual int ArtistId { get; set; }
    public virtual Artist Artist { get; set; }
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
    public virtual string FirstName { get; set; }
    public virtual string LastName { get; set; }
    public virtual string? Company { get; set; }
    public virtual string? Address { get; set; }
    public virtual string? City { get; set; }
    public virtual string? State { get; set; }
    public virtual string? Country { get; set; }
    public virtual string? PostalCode { get; set; }
    public virtual string? Phone { get; set; }
    public virtual string? Fax { get; set; }
    public virtual string Email { get; set; }
    public virtual int? SupportRepId { get; set; }
    public virtual Employee SupportRep { get; set; }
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
    public virtual string LastName { get; set; }
    public virtual string FirstName { get; set; }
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
    public virtual Employee ReportsToNavigation { get; set; }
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
    public virtual Customer Customer { get; set; }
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
    public virtual Invoice Invoice { get; set; }
    public virtual Track Track { get; set; }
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
    public virtual Playlist Playlist { get; set; }
    public virtual Track Track { get; set; }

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
    public virtual string Name { get; set; }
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" auto-import="true" default-lazy="true">

  <class name="Chinook.Domain.Entities.Album" table="Album" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="identity" />
    </id>
    <property name="Title" column="Title" />
    <property name="ArtistId" column="ArtistId" />
    <many-to-one name="Artist" column="ArtistId" insert="false" update="false" />
    <set name="Tracks" inverse="true" lazy="true" cascade="none">
      <key column="AlbumId" />
      <one-to-many class="Chinook.Domain.Entities.Track" />
    </set>
  </class>

  <class name="Chinook.Domain.Entities.Artist" table="Artist" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" />
    <set name="Albums" inverse="true" lazy="true" cascade="none">
      <key column="ArtistId" />
      <one-to-many class="Chinook.Domain.Entities.Album" />
    </set>
  </class>

  <class name="Chinook.Domain.Entities.Customer" table="Customer" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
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
    <set name="Invoices" inverse="true" lazy="true" cascade="none">
      <key column="CustomerId" />
      <one-to-many class="Chinook.Domain.Entities.Invoice" />
    </set>
  </class>

  <class name="Chinook.Domain.Entities.Employee" table="Employee" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="identity" />
    </id>
    <property name="LastName" column="LastName" />
    <property name="FirstName" column="FirstName" />
    <property name="Title" column="Title" />
    <property name="ReportsTo" column="ReportsTo" />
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
    <many-to-one name="ReportsToNavigation" column="ReportsTo" insert="false" update="false" />
    <set name="Customers" inverse="true" lazy="true" cascade="none">
      <key column="SupportRepId" />
      <one-to-many class="Chinook.Domain.Entities.Customer" />
    </set>
    <set name="InverseReportsToNavigation" inverse="true" lazy="true" cascade="none">
      <key column="ReportsTo" />
      <one-to-many class="Chinook.Domain.Entities.Employee" />
    </set>
  </class>

  <class name="Chinook.Domain.Entities.Genre" table="Genre" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" />
    <set name="Tracks" inverse="true" lazy="true" cascade="none">
      <key column="GenreId" />
      <one-to-many class="Chinook.Domain.Entities.Track" />
    </set>
  </class>

  <class name="Chinook.Domain.Entities.Invoice" table="Invoice" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="identity" />
    </id>
    <property name="CustomerId" column="CustomerId" />
    <property name="InvoiceDate" column="InvoiceDate" />
    <property name="BillingAddress" column="BillingAddress" />
    <property name="BillingCity" column="BillingCity" />
    <property name="BillingState" column="BillingState" />
    <property name="BillingCountry" column="BillingCountry" />
    <property name="BillingPostalCode" column="BillingPostalCode" />
    <property name="Total" column="Total" />
    <many-to-one name="Customer" column="CustomerId" insert="false" update="false" />
    <set name="InvoiceLines" inverse="true" lazy="true" cascade="none">
      <key column="InvoiceId" />
      <one-to-many class="Chinook.Domain.Entities.InvoiceLine" />
    </set>
  </class>

  <class name="Chinook.Domain.Entities.InvoiceLine" table="InvoiceLine" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="identity" />
    </id>
    <property name="InvoiceId" column="InvoiceId" />
    <property name="TrackId" column="TrackId" />
    <property name="UnitPrice" column="UnitPrice" />
    <property name="Quantity" column="Quantity" />
    <many-to-one name="Invoice" column="InvoiceId" insert="false" update="false" />
    <many-to-one name="Track" column="TrackId" insert="false" update="false" />
  </class>

  <class name="Chinook.Domain.Entities.MediaType" table="MediaType" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" />
    <set name="Tracks" inverse="true" lazy="true" cascade="none">
      <key column="MediaTypeId" />
      <one-to-many class="Chinook.Domain.Entities.Track" />
    </set>
  </class>

  <class name="Chinook.Domain.Entities.Playlist" table="Playlist" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" />
    <set name="PlaylistTracks" inverse="true" lazy="true" cascade="none">
      <key column="PlaylistId" />
      <one-to-many class="Chinook.Domain.Entities.PlaylistTrack" />
    </set>
  </class>

  <class name="Chinook.Domain.Entities.PlaylistTrack" table="PlaylistTrack" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="PlaylistId" column="PlaylistId" />
      <key-property name="TrackId" column="TrackId" />
    </composite-id>
    <many-to-one name="Playlist" column="PlaylistId" insert="false" update="false" />
    <many-to-one name="Track" column="TrackId" insert="false" update="false" />
  </class>

  <class name="Chinook.Domain.Entities.Track" table="Track" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" />
    <property name="AlbumId" column="AlbumId" />
    <property name="MediaTypeId" column="MediaTypeId" />
    <property name="GenreId" column="GenreId" />
    <property name="Composer" column="Composer" />
    <property name="Milliseconds" column="Milliseconds" />
    <property name="Bytes" column="Bytes" />
    <property name="UnitPrice" column="UnitPrice" />
    <many-to-one name="Album" column="AlbumId" insert="false" update="false" />
    <many-to-one name="Genre" column="GenreId" insert="false" update="false" />
    <many-to-one name="MediaType" column="MediaTypeId" insert="false" update="false" />
    <set name="InvoiceLines" inverse="true" lazy="true" cascade="none">
      <key column="TrackId" />
      <one-to-many class="Chinook.Domain.Entities.InvoiceLine" />
    </set>
    <set name="PlaylistTracks" inverse="true" lazy="true" cascade="none">
      <key column="TrackId" />
      <one-to-many class="Chinook.Domain.Entities.PlaylistTrack" />
    </set>
  </class>

</hibernate-mapping>
```

FILE: AlbumGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumGetAllQuery
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Album";
        return session.CreateQuery(hql);
    }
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
    public static IQuery GetById(ISession session, int? id)
    {
        const string hql = "from Album a where a.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: AlbumGetById.hql | HqlQuery
```
from Album a where a.Id = :id
```

FILE: AlbumGetByArtistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumGetByArtistIdQuery
{
    public static IQuery GetByArtistId(ISession session, int id)
    {
        const string hql = "from Album a where a.ArtistId = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: AlbumGetByArtistId.hql | HqlQuery
```
from Album a where a.ArtistId = :id
```

FILE: ArtistGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class ArtistGetAllQuery
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Artist";
        return session.CreateQuery(hql);
    }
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
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Artist a where a.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: ArtistGetById.hql | HqlQuery
```
from Artist a where a.Id = :id
```

FILE: CustomerGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerGetAllQuery
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Customer";
        return session.CreateQuery(hql);
    }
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
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Customer c where c.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: CustomerGetById.hql | HqlQuery
```
from Customer c where c.Id = :id
```

FILE: CustomerGetBySupportRepId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerGetBySupportRepIdQuery
{
    public static IQuery GetBySupportRepId(ISession session, int id)
    {
        const string hql = "from Customer c where c.SupportRepId = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: CustomerGetBySupportRepId.hql | HqlQuery
```
from Customer c where c.SupportRepId = :id
```

FILE: EmployeeGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeGetAllQuery
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Employee";
        return session.CreateQuery(hql);
    }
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
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Employee e where e.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: EmployeeGetById.hql | HqlQuery
```
from Employee e where e.Id = :id
```

FILE: EmployeeGetReportsTo.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeGetReportsToQuery
{
    public static IQuery GetReportsTo(ISession session, int id)
    {
        const string hql = "from Employee e where e.ReportsTo = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: EmployeeGetReportsTo.hql | HqlQuery
```
from Employee e where e.ReportsTo = :id
```

FILE: EmployeeGetDirectReports.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeGetDirectReportsQuery
{
    public static IQuery GetDirectReports(ISession session, int id)
    {
        const string hql = "from Employee e where e.ReportsTo = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: EmployeeGetDirectReports.hql | HqlQuery
```
from Employee e where e.ReportsTo = :id
```

FILE: GenreGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class GenreGetAllQuery
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Genre";
        return session.CreateQuery(hql);
    }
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
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Genre g where g.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: GenreGetById.hql | HqlQuery
```
from Genre g where g.Id = :id
```

FILE: InvoiceLineGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetAllQuery
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from InvoiceLine";
        return session.CreateQuery(hql);
    }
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
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from InvoiceLine il where il.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: InvoiceLineGetById.hql | HqlQuery
```
from InvoiceLine il where il.Id = :id
```

FILE: InvoiceLineGetByInvoiceId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetByInvoiceIdQuery
{
    public static IQuery GetByInvoiceId(ISession session, int id)
    {
        const string hql = "from InvoiceLine il where il.InvoiceId = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: InvoiceLineGetByInvoiceId.hql | HqlQuery
```
from InvoiceLine il where il.InvoiceId = :id
```

FILE: InvoiceLineGetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetByTrackIdQuery
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        const string hql = "from InvoiceLine il where il.TrackId = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: InvoiceLineGetByTrackId.hql | HqlQuery
```
from InvoiceLine il where il.TrackId = :id
```

FILE: InvoiceGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceGetAllQuery
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Invoice";
        return session.CreateQuery(hql);
    }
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
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Invoice i where i.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: InvoiceGetById.hql | HqlQuery
```
from Invoice i where i.Id = :id
```

FILE: InvoiceGetByCustomerId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceGetByCustomerIdQuery
{
    public static IQuery GetByCustomerId(ISession session, int id)
    {
        const string hql = "from Invoice i where i.CustomerId = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: InvoiceGetByCustomerId.hql | HqlQuery
```
from Invoice i where i.CustomerId = :id
```

FILE: MediaTypeGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class MediaTypeGetAllQuery
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from MediaType";
        return session.CreateQuery(hql);
    }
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
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from MediaType m where m.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: MediaTypeGetById.hql | HqlQuery
```
from MediaType m where m.Id = :id
```

FILE: PlaylistGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistGetAllQuery
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Playlist";
        return session.CreateQuery(hql);
    }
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
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Playlist p where p.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: PlaylistGetById.hql | HqlQuery
```
from Playlist p where p.Id = :id
```

FILE: PlaylistGetTrackByPlaylistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistGetTrackByPlaylistIdQuery
{
    public static IQuery GetTrackByPlaylistId(ISession session, int id)
    {
        const string hql = "select t from Playlist p inner join p.PlaylistTracks plt inner join plt.Track t where p.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: PlaylistGetTrackByPlaylistId.hql | HqlQuery
```
select t from Playlist p inner join p.PlaylistTracks plt inner join plt.Track t where p.Id = :id
```

FILE: PlaylistGetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistGetByTrackIdQuery
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        const string hql = "select p from PlaylistTrack plt inner join plt.Playlist p where plt.TrackId = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: PlaylistGetByTrackId.hql | HqlQuery
```
select p from PlaylistTrack plt inner join plt.Playlist p where plt.TrackId = :id
```

FILE: PlaylistTrackGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackGetAllQuery
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from PlaylistTrack";
        return session.CreateQuery(hql);
    }
}
```

FILE: PlaylistTrackGetAll.hql | HqlQuery
```
from PlaylistTrack
```

FILE: PlaylistTrackGetByPlaylistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackGetByPlaylistIdQuery
{
    public static IQuery GetByPlaylistId(ISession session, int id)
    {
        const string hql = "from PlaylistTrack plt where plt.PlaylistId = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: PlaylistTrackGetByPlaylistId.hql | HqlQuery
```
from PlaylistTrack plt where plt.PlaylistId = :id
```

FILE: PlaylistTrackGetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackGetByTrackIdQuery
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        const string hql = "from PlaylistTrack plt where plt.TrackId = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: PlaylistTrackGetByTrackId.hql | HqlQuery
```
from PlaylistTrack plt where plt.TrackId = :id
```

FILE: TrackGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetAllQuery
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Track";
        return session.CreateQuery(hql);
    }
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
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Track t where t.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: TrackGetById.hql | HqlQuery
```
from Track t where t.Id = :id
```

FILE: TrackGetByInvoiceId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByInvoiceIdQuery
{
    public static IQuery GetByInvoiceId(ISession session, int id)
    {
        const string hql = "select t from InvoiceLine il inner join il.Track t where il.InvoiceId = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: TrackGetByInvoiceId.hql | HqlQuery
```
select t from InvoiceLine il inner join il.Track t where il.InvoiceId = :id
```

FILE: TrackGetByPlaylistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByPlaylistIdQuery
{
    public static IQuery GetByPlaylistId(ISession session, int id)
    {
        const string hql = "select t from PlaylistTrack plt inner join plt.Track t where plt.PlaylistId = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: TrackGetByPlaylistId.hql | HqlQuery
```
select t from PlaylistTrack plt inner join plt.Track t where plt.PlaylistId = :id
```

FILE: TrackGetByArtistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByArtistIdQuery
{
    public static IQuery GetByArtistId(ISession session, int id)
    {
        const string hql = "select t from Track t inner join t.Album a where a.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: TrackGetByArtistId.hql | HqlQuery
```
select t from Track t inner join t.Album a where a.Id = :id
```

FILE: TrackGetByAlbumId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByAlbumIdQuery
{
    public static IQuery GetByAlbumId(ISession session, int id)
    {
        const string hql = "from Track t where t.AlbumId = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: TrackGetByAlbumId.hql | HqlQuery
```
from Track t where t.AlbumId = :id
```

FILE: TrackGetByGenreId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByGenreIdQuery
{
    public static IQuery GetByGenreId(ISession session, int id)
    {
        const string hql = "from Track t where t.GenreId = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: TrackGetByGenreId.hql | HqlQuery
```
from Track t where t.GenreId = :id
```

FILE: TrackGetByMediaTypeId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByMediaTypeIdQuery
{
    public static IQuery GetByMediaTypeId(ISession session, int id)
    {
        const string hql = "from Track t where t.MediaTypeId = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: TrackGetByMediaTypeId.hql | HqlQuery
```
from Track t where t.MediaTypeId = :id
```

REPORT:
```json
{
  "model": "Claude, large language model by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table and column names equal the property names of the entities (Dapper mapped by name); the column types are those implied by the C# property types.",
    "Every Id is generated by the database (identity); the translation never inserts, so the generator has no effect on the queries.",
    "Entity classes keep the namespace Chinook.Domain.Entities; the ApiModel, Converter and JSON usings and the Convert/ConvertAsync methods were dropped, because they are not part of the data access and the ApiModel types are not supplied.",
    "All mapped properties are public virtual; collections are initialised in the constructors as in the input.",
    "Navigation references (Album, Artist, Customer, SupportRep, ReportsToNavigation, Invoice, Track, Genre, MediaType, Playlist) are many-to-one mappings with insert=false and update=false, so the scalar foreign key properties alone own the columns; collections are inverse one-to-many sets, lazily loaded, and are not populated by the queries, as in Dapper.",
    "PlaylistTrack has no key column in the input, so its key is the composite of PlaylistId and TrackId (composite-id mapped=true); it overrides Equals and GetHashCode on that key, as NHibernate expects for a mapped composite identifier.",
    "The hbm.xml document has no assembly attribute; class names are fully qualified, and auto-import is on so that HQL uses the short entity names.",
    "Query files use the namespace Chinook.Domain.Entities, one static class per query named NameOfQueryQuery (for example AlbumGetAllQuery) so that the method name equals the input query name without a clash with the class name; file names are prefixed with the entity name (AlbumGetAll.cs, AlbumGetAll.hql) because the method names GetAll, GetById and so on repeat across repositories.",
    "The HQL text is written both as a const string inside the C# method and as the .hql file; both hold identical text.",
    "Every query is HQL, not native SQL, so no SqlQuery file was produced. All queries use unparameterised ordering, as the Dapper SQL does, so the row order is unspecified in both versions.",
    "Track queries that join Album, InvoiceLine or PlaylistTrack use inner joins, as in the Dapper SQL, so rows without a match are dropped in both versions; duplicates are returned in both versions because neither HQL nor the SQL uses DISTINCT.",
    "TrackRepository.GetByArtistId filters A.Id = @Id, that is the album id, so the HQL keeps that meaning (a.Id = :id) under the name GetByArtistId.",
    "PlaylistRepository.GetByTrackId selects full Playlist entities where the Dapper SQL selected only Id and Name; the rows are the same, the extra columns are loaded.",
    "EmployeeRepository.GetReportsTo uses QueryFirstOrDefault without ORDER BY; with several direct reports the returned row is undefined in Dapper and is the first of the list in NHibernate, so the caller takes the first element.",
    "InvoiceRepository.GetByEmployeeId only throws NotImplementedException and contains no query; it produced no query file. The translated repository cannot return rows for it either.",
    "InvoiceRepository.GetAll in the input reads from a second, unopened connection; the HQL query returns the same rows as the intended query on the session.",
    "Query methods take the parameter id with the type of the input (int, or int? for AlbumRepository.GetById) and set it with SetParameter; a null int? yields no rows, as the SQL WHERE Id = @id does.",
    "Query methods do not set MaxResults; the caller applies UniqueResult or first-element selection, as the Dapper QueryFirstOrDefault results were single rows for primary-key lookups.",
    "The Dapper methods that are declared async return Task; the translated methods return IQuery and are executed by the caller. Dapper's connection handling (one connection per call) is replaced by the session supplied by the caller.",
    "Nullable reference type warnings for non-nullable properties without initialisers are kept as in the input; they are warnings only.",
    "The mapping documents rely on the FK column names matching property names; no naming strategy and no default_schema are used, and the {{schema}} placeholder is written in each class element.",
    "Only the files of the answer were produced: no session factory, configuration, connection string or table creation."
  ]
}
```