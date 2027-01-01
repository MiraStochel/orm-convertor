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

FILE: Chinook.Entities.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Chinook.Domain.Entities">
  <class name="Album" table="Album" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="Title" column="Title" type="string" length="160" not-null="true" />
    <property name="ArtistId" column="ArtistId" type="int" not-null="true" />
  </class>

  <class name="Artist" table="Artist" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="string" length="120" />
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
  </class>

  <class name="Genre" table="Genre" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="string" length="120" />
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
  </class>

  <class name="InvoiceLine" table="InvoiceLine" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="InvoiceId" column="InvoiceId" type="int" not-null="true" />
    <property name="TrackId" column="TrackId" type="int" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" precision="10" scale="2" not-null="true" />
    <property name="Quantity" column="Quantity" type="int" not-null="true" />
  </class>

  <class name="MediaType" table="MediaType" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="string" length="120" />
  </class>

  <class name="Playlist" table="Playlist" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="string" length="120" />
  </class>

  <class name="PlaylistTrack" table="PlaylistTrack" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="PlaylistId" column="PlaylistId" type="int" />
      <key-property name="TrackId" column="TrackId" type="int" />
    </composite-id>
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
  </class>
</hibernate-mapping>
```

FILE: AlbumGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumGetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Album";
        return session.CreateQuery(hql);
    }
}
```

FILE: AlbumGetAll.hql | HqlQuery
```text
from Album
```

FILE: AlbumGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumGetById
{
    public static IQuery GetById(ISession session, int? id)
    {
        const string hql = "from Album a where a.Id = :id";
        var query = session.CreateQuery(hql);
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: AlbumGetById.hql | HqlQuery
```text
from Album a where a.Id = :id
```

FILE: AlbumGetByArtistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumGetByArtistId
{
    public static IQuery GetByArtistId(ISession session, int id)
    {
        const string hql = "from Album a where a.ArtistId = :id";
        var query = session.CreateQuery(hql);
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: AlbumGetByArtistId.hql | HqlQuery
```text
from Album a where a.ArtistId = :id
```

FILE: ArtistGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class ArtistGetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Artist";
        return session.CreateQuery(hql);
    }
}
```

FILE: ArtistGetAll.hql | HqlQuery
```text
from Artist
```

FILE: ArtistGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class ArtistGetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Artist a where a.Id = :id";
        var query = session.CreateQuery(hql);
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: ArtistGetById.hql | HqlQuery
```text
from Artist a where a.Id = :id
```

FILE: CustomerGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerGetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Customer";
        return session.CreateQuery(hql);
    }
}
```

FILE: CustomerGetAll.hql | HqlQuery
```text
from Customer
```

FILE: CustomerGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerGetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Customer c where c.Id = :id";
        var query = session.CreateQuery(hql);
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: CustomerGetById.hql | HqlQuery
```text
from Customer c where c.Id = :id
```

FILE: CustomerGetBySupportRepId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerGetBySupportRepId
{
    public static IQuery GetBySupportRepId(ISession session, int id)
    {
        const string hql = "from Customer c where c.SupportRepId = :id";
        var query = session.CreateQuery(hql);
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: CustomerGetBySupportRepId.hql | HqlQuery
```text
from Customer c where c.SupportRepId = :id
```

FILE: EmployeeGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeGetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Employee";
        return session.CreateQuery(hql);
    }
}
```

FILE: EmployeeGetAll.hql | HqlQuery
```text
from Employee
```

FILE: EmployeeGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeGetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Employee e where e.Id = :id";
        var query = session.CreateQuery(hql);
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: EmployeeGetById.hql | HqlQuery
```text
from Employee e where e.Id = :id
```

FILE: EmployeeGetReportsTo.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeGetReportsTo
{
    public static IQuery GetReportsTo(ISession session, int id)
    {
        const string hql = "from Employee e where e.ReportsTo = :id";
        var query = session.CreateQuery(hql);
        query.SetParameter("id", id, NHibernateUtil.Int32);
        query.SetMaxResults(1);
        return query;
    }
}
```

FILE: EmployeeGetReportsTo.hql | HqlQuery
```text
from Employee e where e.ReportsTo = :id
```

FILE: EmployeeGetDirectReports.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeGetDirectReports
{
    public static IQuery GetDirectReports(ISession session, int id)
    {
        const string hql = "from Employee e where e.ReportsTo = :id";
        var query = session.CreateQuery(hql);
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: EmployeeGetDirectReports.hql | HqlQuery
```text
from Employee e where e.ReportsTo = :id
```

FILE: GenreGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class GenreGetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Genre";
        return session.CreateQuery(hql);
    }
}
```

FILE: GenreGetAll.hql | HqlQuery
```text
from Genre
```

FILE: GenreGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class GenreGetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Genre g where g.Id = :id";
        var query = session.CreateQuery(hql);
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: GenreGetById.hql | HqlQuery
```text
from Genre g where g.Id = :id
```

FILE: InvoiceGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceGetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Invoice";
        return session.CreateQuery(hql);
    }
}
```

FILE: InvoiceGetAll.hql | HqlQuery
```text
from Invoice
```

FILE: InvoiceGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceGetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Invoice i where i.Id = :id";
        var query = session.CreateQuery(hql);
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: InvoiceGetById.hql | HqlQuery
```text
from Invoice i where i.Id = :id
```

FILE: InvoiceGetByCustomerId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceGetByCustomerId
{
    public static IQuery GetByCustomerId(ISession session, int id)
    {
        const string hql = "from Invoice i where i.CustomerId = :id";
        var query = session.CreateQuery(hql);
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: InvoiceGetByCustomerId.hql | HqlQuery
```text
from Invoice i where i.CustomerId = :id
```

FILE: InvoiceGetByEmployeeId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceGetByEmployeeId
{
    public static IQuery GetByEmployeeId(ISession session, int id)
    {
        throw new NotImplementedException();
    }
}
```

FILE: InvoiceLineGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from InvoiceLine";
        return session.CreateQuery(hql);
    }
}
```

FILE: InvoiceLineGetAll.hql | HqlQuery
```text
from InvoiceLine
```

FILE: InvoiceLineGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from InvoiceLine il where il.Id = :id";
        var query = session.CreateQuery(hql);
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: InvoiceLineGetById.hql | HqlQuery
```text
from InvoiceLine il where il.Id = :id
```

FILE: InvoiceLineGetByInvoiceId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetByInvoiceId
{
    public static IQuery GetByInvoiceId(ISession session, int id)
    {
        const string hql = "from InvoiceLine il where il.InvoiceId = :id";
        var query = session.CreateQuery(hql);
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: InvoiceLineGetByInvoiceId.hql | HqlQuery
```text
from InvoiceLine il where il.InvoiceId = :id
```

FILE: InvoiceLineGetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetByTrackId
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        const string hql = "from InvoiceLine il where il.TrackId = :id";
        var query = session.CreateQuery(hql);
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: InvoiceLineGetByTrackId.hql | HqlQuery
```text
from InvoiceLine il where il.TrackId = :id
```

FILE: MediaTypeGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class MediaTypeGetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from MediaType";
        return session.CreateQuery(hql);
    }
}
```

FILE: MediaTypeGetAll.hql | HqlQuery
```text
from MediaType
```

FILE: MediaTypeGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class MediaTypeGetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from MediaType m where m.Id = :id";
        var query = session.CreateQuery(hql);
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: MediaTypeGetById.hql | HqlQuery
```text
from MediaType m where m.Id = :id
```

FILE: PlaylistGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistGetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Playlist";
        return session.CreateQuery(hql);
    }
}
```

FILE: PlaylistGetAll.hql | HqlQuery
```text
from Playlist
```

FILE: PlaylistGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistGetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Playlist p where p.Id = :id";
        var query = session.CreateQuery(hql);
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: PlaylistGetById.hql | HqlQuery
```text
from Playlist p where p.Id = :id
```

FILE: PlaylistGetTrackByPlaylistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistGetTrackByPlaylistId
{
    public static IQuery GetTrackByPlaylistId(ISession session, int id)
    {
        const string hql = "select t from Playlist p, PlaylistTrack plt, Track t where p.Id = plt.PlaylistId and plt.TrackId = t.Id and p.Id = :id";
        var query = session.CreateQuery(hql);
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: PlaylistGetTrackByPlaylistId.hql | HqlQuery
```text
select t from Playlist p, PlaylistTrack plt, Track t where p.Id = plt.PlaylistId and plt.TrackId = t.Id and p.Id = :id
```

FILE: PlaylistGetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistGetByTrackId
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        const string hql = "select p from Playlist p, PlaylistTrack plt where p.Id = plt.PlaylistId and plt.TrackId = :id";
        var query = session.CreateQuery(hql);
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: PlaylistGetByTrackId.hql | HqlQuery
```text
select p from Playlist p, PlaylistTrack plt where p.Id = plt.PlaylistId and plt.TrackId = :id
```

FILE: PlaylistTrackGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackGetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from PlaylistTrack";
        return session.CreateQuery(hql);
    }
}
```

FILE: PlaylistTrackGetAll.hql | HqlQuery
```text
from PlaylistTrack
```

FILE: PlaylistTrackGetByPlaylistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackGetByPlaylistId
{
    public static IQuery GetByPlaylistId(ISession session, int id)
    {
        const string hql = "from PlaylistTrack plt where plt.PlaylistId = :id";
        var query = session.CreateQuery(hql);
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: PlaylistTrackGetByPlaylistId.hql | HqlQuery
```text
from PlaylistTrack plt where plt.PlaylistId = :id
```

FILE: PlaylistTrackGetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackGetByTrackId
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        const string hql = "from PlaylistTrack plt where plt.TrackId = :id";
        var query = session.CreateQuery(hql);
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: PlaylistTrackGetByTrackId.hql | HqlQuery
```text
from PlaylistTrack plt where plt.TrackId = :id
```

FILE: TrackGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Track";
        return session.CreateQuery(hql);
    }
}
```

FILE: TrackGetAll.hql | HqlQuery
```text
from Track
```

FILE: TrackGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Track t where t.Id = :id";
        var query = session.CreateQuery(hql);
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: TrackGetById.hql | HqlQuery
```text
from Track t where t.Id = :id
```

FILE: TrackGetByInvoiceId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByInvoiceId
{
    public static IQuery GetByInvoiceId(ISession session, int id)
    {
        const string hql = "select t from Track t, InvoiceLine il where t.Id = il.TrackId and il.InvoiceId = :id";
        var query = session.CreateQuery(hql);
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: TrackGetByInvoiceId.hql | HqlQuery
```text
select t from Track t, InvoiceLine il where t.Id = il.TrackId and il.InvoiceId = :id
```

FILE: TrackGetByPlaylistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByPlaylistId
{
    public static IQuery GetByPlaylistId(ISession session, int id)
    {
        const string hql = "select t from Track t, PlaylistTrack plt where t.Id = plt.TrackId and plt.PlaylistId = :id";
        var query = session.CreateQuery(hql);
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: TrackGetByPlaylistId.hql | HqlQuery
```text
select t from Track t, PlaylistTrack plt where t.Id = plt.TrackId and plt.PlaylistId = :id
```

FILE: TrackGetByArtistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByArtistId
{
    public static IQuery GetByArtistId(ISession session, int id)
    {
        const string hql = "select t from Track t, Album a where t.AlbumId = a.Id and a.Id = :id";
        var query = session.CreateQuery(hql);
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: TrackGetByArtistId.hql | HqlQuery
```text
select t from Track t, Album a where t.AlbumId = a.Id and a.Id = :id
```

FILE: TrackGetByAlbumId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByAlbumId
{
    public static IQuery GetByAlbumId(ISession session, int id)
    {
        const string hql = "from Track t where t.AlbumId = :id";
        var query = session.CreateQuery(hql);
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: TrackGetByAlbumId.hql | HqlQuery
```text
from Track t where t.AlbumId = :id
```

FILE: TrackGetByGenreId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByGenreId
{
    public static IQuery GetByGenreId(ISession session, int id)
    {
        const string hql = "from Track t where t.GenreId = :id";
        var query = session.CreateQuery(hql);
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: TrackGetByGenreId.hql | HqlQuery
```text
from Track t where t.GenreId = :id
```

FILE: TrackGetByMediaTypeId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByMediaTypeId
{
    public static IQuery GetByMediaTypeId(ISession session, int id)
    {
        const string hql = "from Track t where t.MediaTypeId = :id";
        var query = session.CreateQuery(hql);
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: TrackGetByMediaTypeId.hql | HqlQuery
```text
from Track t where t.MediaTypeId = :id
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace Chinook.Domain.Entities is kept for the entities and for the query classes. Entity files carry their own using directives because the entity shape gets no implicit usings.",
    "Only the scalar columns are mapped. The navigation properties and collections are kept as unmapped virtual properties, because Dapper never populated them; the rows and columns loaded are the same.",
    "The Dapper-only members (IConvertModel, the Convert and ConvertAsync methods, the ApiModels types, the [Key] attribute and the unused usings) are dropped, because they refer to types that are not part of the translation.",
    "All primary keys are assigned by the application (generator class assigned), because the DDL declares no IDENTITY column.",
    "PlaylistTrack uses a mapped composite id on its own two properties, and the entity overrides Equals and GetHashCode over PlaylistId and TrackId.",
    "Types: NVARCHAR(n) maps to string with length n; NOT NULL columns map to non-nullable properties with not-null set; nullable columns map to nullable properties; NUMERIC(10,2) maps to decimal with precision 10 and scale 2; DATETIME maps to DateTime.",
    "Query names are kept as the source names (GetAll, GetById, ...). Because those names repeat across repositories, each query class and its HQL file are prefixed with the entity name (for example AlbumGetAll.cs and AlbumGetAll.hql) instead of using the bare MethodName.hql form. The HQL text is also embedded as a const string in the C# method, identical to the .hql file.",
    "All queries are written in HQL. No native SQL is used, so there are no SqlQuery files, and no LINQ query is used.",
    "Each parameter is bound with NHibernateUtil.Int32, so that a null id (GetById of Album) is bound as a typed null and yields no row, as in Dapper.",
    "Dapper QueryFirstOrDefault on a primary key is translated to a plain HQL query; the caller takes the unique result. EmployeeGetReportsTo is not a primary key lookup, so its query sets MaxResults to 1 to return the first row only.",
    "InvoiceRepository.GetByEmployeeId throws NotImplementedException in the source; the translation keeps that behaviour, so InvoiceGetByEmployeeId has no HQL file.",
    "Track.GetByArtistId filters on the album id (A.Id = @Id) in the source. This is kept as it is: the HQL joins Track to Album on AlbumId and filters a.Id = :id. It looks like a defect in the source.",
    "The joins of the Dapper SQL are written as theta-style HQL joins (from A a, B b where ...), so that each matching row appears once per join row, as in the SQL, with no distinct applied.",
    "The HQL entity names (from Album, and so on) rely on the default auto-import of the mapping; the mapping has no name attribute, so the entity name is the full class name and its unqualified form is imported.",
    "The mapping file is one document for all eleven classes, with the namespace attribute on the hibernate-mapping root and no assembly attribute. The schema placeholder is written on every table annotation.",
    "None of the table or column names of the input is a reserved word of Transact-SQL, so no quoting is written; the hbm2ddl.keywords setting is not needed for them.",
    "The repositories' separate connections, the Dispose methods and the cn.Open() calls have no counterpart: the caller supplies the session, and the translation does not open connections or transactions."
  ]
}
```