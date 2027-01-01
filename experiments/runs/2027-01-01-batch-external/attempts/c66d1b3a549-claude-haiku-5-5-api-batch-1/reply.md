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
      <generator class="assigned" />
    </id>
    <property name="Title" column="Title" length="160" not-null="true" />
    <property name="ArtistId" column="ArtistId" not-null="true" />
    <many-to-one name="Artist" column="ArtistId" insert="false" update="false" not-null="true" />
    <set name="Tracks" inverse="true">
      <key column="AlbumId" />
      <one-to-many class="Track" />
    </set>
  </class>

  <class name="Artist" table="Artist" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" length="120" />
    <set name="Albums" inverse="true">
      <key column="ArtistId" />
      <one-to-many class="Album" />
    </set>
  </class>

  <class name="Customer" table="Customer" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="FirstName" column="FirstName" length="40" not-null="true" />
    <property name="LastName" column="LastName" length="20" not-null="true" />
    <property name="Company" column="Company" length="80" />
    <property name="Address" column="Address" length="70" />
    <property name="City" column="City" length="40" />
    <property name="State" column="State" length="40" />
    <property name="Country" column="Country" length="40" />
    <property name="PostalCode" column="PostalCode" length="10" />
    <property name="Phone" column="Phone" length="24" />
    <property name="Fax" column="Fax" length="24" />
    <property name="Email" column="Email" length="60" not-null="true" />
    <property name="SupportRepId" column="SupportRepId" />
    <many-to-one name="SupportRep" column="SupportRepId" insert="false" update="false" />
    <set name="Invoices" inverse="true">
      <key column="CustomerId" />
      <one-to-many class="Invoice" />
    </set>
  </class>

  <class name="Employee" table="Employee" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="LastName" column="LastName" length="20" not-null="true" />
    <property name="FirstName" column="FirstName" length="20" not-null="true" />
    <property name="Title" column="Title" length="30" />
    <property name="ReportsTo" column="ReportsTo" />
    <property name="BirthDate" column="BirthDate" />
    <property name="HireDate" column="HireDate" />
    <property name="Address" column="Address" length="70" />
    <property name="City" column="City" length="40" />
    <property name="State" column="State" length="40" />
    <property name="Country" column="Country" length="40" />
    <property name="PostalCode" column="PostalCode" length="10" />
    <property name="Phone" column="Phone" length="24" />
    <property name="Fax" column="Fax" length="24" />
    <property name="Email" column="Email" length="60" />
    <many-to-one name="ReportsToNavigation" column="ReportsTo" insert="false" update="false" />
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
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" length="120" />
    <set name="Tracks" inverse="true">
      <key column="GenreId" />
      <one-to-many class="Track" />
    </set>
  </class>

  <class name="Invoice" table="Invoice" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="CustomerId" column="CustomerId" not-null="true" />
    <property name="InvoiceDate" column="InvoiceDate" not-null="true" />
    <property name="BillingAddress" column="BillingAddress" length="70" />
    <property name="BillingCity" column="BillingCity" length="40" />
    <property name="BillingState" column="BillingState" length="40" />
    <property name="BillingCountry" column="BillingCountry" length="40" />
    <property name="BillingPostalCode" column="BillingPostalCode" length="10" />
    <property name="Total" column="Total" precision="10" scale="2" not-null="true" />
    <many-to-one name="Customer" column="CustomerId" insert="false" update="false" not-null="true" />
    <set name="InvoiceLines" inverse="true">
      <key column="InvoiceId" />
      <one-to-many class="InvoiceLine" />
    </set>
  </class>

  <class name="InvoiceLine" table="InvoiceLine" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="InvoiceId" column="InvoiceId" not-null="true" />
    <property name="TrackId" column="TrackId" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" precision="10" scale="2" not-null="true" />
    <property name="Quantity" column="Quantity" not-null="true" />
    <many-to-one name="Invoice" column="InvoiceId" insert="false" update="false" not-null="true" />
    <many-to-one name="Track" column="TrackId" insert="false" update="false" not-null="true" />
  </class>

  <class name="MediaType" table="MediaType" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" length="120" />
    <set name="Tracks" inverse="true">
      <key column="MediaTypeId" />
      <one-to-many class="Track" />
    </set>
  </class>

  <class name="Playlist" table="Playlist" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" length="120" />
    <set name="PlaylistTracks" inverse="true">
      <key column="PlaylistId" />
      <one-to-many class="PlaylistTrack" />
    </set>
  </class>

  <class name="PlaylistTrack" table="PlaylistTrack" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="PlaylistId" column="PlaylistId" />
      <key-property name="TrackId" column="TrackId" />
    </composite-id>
    <many-to-one name="Playlist" column="PlaylistId" insert="false" update="false" not-null="true" />
    <many-to-one name="Track" column="TrackId" insert="false" update="false" not-null="true" />
  </class>

  <class name="Track" table="Track" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" length="200" not-null="true" />
    <property name="AlbumId" column="AlbumId" />
    <property name="MediaTypeId" column="MediaTypeId" not-null="true" />
    <property name="GenreId" column="GenreId" />
    <property name="Composer" column="Composer" length="220" />
    <property name="Milliseconds" column="Milliseconds" not-null="true" />
    <property name="Bytes" column="Bytes" />
    <property name="UnitPrice" column="UnitPrice" precision="10" scale="2" not-null="true" />
    <many-to-one name="Album" column="AlbumId" insert="false" update="false" />
    <many-to-one name="Genre" column="GenreId" insert="false" update="false" />
    <many-to-one name="MediaType" column="MediaTypeId" insert="false" update="false" not-null="true" />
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

FILE: AlbumGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumGetAllQuery
{
    private const string hql = "from Album";

    public static IQuery AlbumGetAll(ISession session) => session.CreateQuery(hql);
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
    private const string hql = "from Album a where a.Id = :id";

    public static IQuery AlbumGetById(ISession session, int? id) =>
        session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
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
    private const string hql = "from Album a where a.ArtistId = :id";

    public static IQuery AlbumGetByArtistId(ISession session, int id) =>
        session.CreateQuery(hql).SetParameter("id", id);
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
    private const string hql = "from Artist";

    public static IQuery ArtistGetAll(ISession session) => session.CreateQuery(hql);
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
    private const string hql = "from Artist a where a.Id = :id";

    public static IQuery ArtistGetById(ISession session, int id) =>
        session.CreateQuery(hql).SetParameter("id", id);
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
    private const string hql = "from Customer";

    public static IQuery CustomerGetAll(ISession session) => session.CreateQuery(hql);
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
    private const string hql = "from Customer c where c.Id = :id";

    public static IQuery CustomerGetById(ISession session, int id) =>
        session.CreateQuery(hql).SetParameter("id", id);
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
    private const string hql = "from Customer c where c.SupportRepId = :id";

    public static IQuery CustomerGetBySupportRepId(ISession session, int id) =>
        session.CreateQuery(hql).SetParameter("id", id);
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
    private const string hql = "from Employee";

    public static IQuery EmployeeGetAll(ISession session) => session.CreateQuery(hql);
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
    private const string hql = "from Employee e where e.Id = :id";

    public static IQuery EmployeeGetById(ISession session, int id) =>
        session.CreateQuery(hql).SetParameter("id", id);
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
    private const string hql = "from Employee e where e.Id = :id";

    public static IQuery EmployeeGetReportsTo(ISession session, int id) =>
        session.CreateQuery(hql).SetParameter("id", id);
}
```

FILE: EmployeeGetReportsTo.hql | HqlQuery
```
from Employee e where e.Id = :id
```

FILE: EmployeeGetDirectReports.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeGetDirectReportsQuery
{
    private const string hql = "from Employee e where e.ReportsTo = :id";

    public static IQuery EmployeeGetDirectReports(ISession session, int id) =>
        session.CreateQuery(hql).SetParameter("id", id);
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
    private const string hql = "from Genre";

    public static IQuery GenreGetAll(ISession session) => session.CreateQuery(hql);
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
    private const string hql = "from Genre g where g.Id = :id";

    public static IQuery GenreGetById(ISession session, int id) =>
        session.CreateQuery(hql).SetParameter("id", id);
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
    private const string hql = "from InvoiceLine";

    public static IQuery InvoiceLineGetAll(ISession session) => session.CreateQuery(hql);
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
    private const string hql = "from InvoiceLine l where l.Id = :id";

    public static IQuery InvoiceLineGetById(ISession session, int id) =>
        session.CreateQuery(hql).SetParameter("id", id);
}
```

FILE: InvoiceLineGetById.hql | HqlQuery
```
from InvoiceLine l where l.Id = :id
```

FILE: InvoiceLineGetByInvoiceId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetByInvoiceIdQuery
{
    private const string hql = "from InvoiceLine l where l.InvoiceId = :id";

    public static IQuery InvoiceLineGetByInvoiceId(ISession session, int id) =>
        session.CreateQuery(hql).SetParameter("id", id);
}
```

FILE: InvoiceLineGetByInvoiceId.hql | HqlQuery
```
from InvoiceLine l where l.InvoiceId = :id
```

FILE: InvoiceLineGetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetByTrackIdQuery
{
    private const string hql = "from InvoiceLine l where l.TrackId = :id";

    public static IQuery InvoiceLineGetByTrackId(ISession session, int id) =>
        session.CreateQuery(hql).SetParameter("id", id);
}
```

FILE: InvoiceLineGetByTrackId.hql | HqlQuery
```
from InvoiceLine l where l.TrackId = :id
```

FILE: InvoiceGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceGetAllQuery
{
    private const string hql = "from Invoice";

    public static IQuery InvoiceGetAll(ISession session) => session.CreateQuery(hql);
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
    private const string hql = "from Invoice i where i.Id = :id";

    public static IQuery InvoiceGetById(ISession session, int id) =>
        session.CreateQuery(hql).SetParameter("id", id);
}
```

FILE: InvoiceGetById.hql | HqlQuery
```
from Invoice i where i.Id = :id
```

FILE: InvoiceGetByEmployeeId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceGetByEmployeeIdQuery
{
    private const string hql =
        "from Invoice i where exists (select c.Id from Customer c where c.Id = i.CustomerId and c.SupportRepId = 5)";

    public static IQuery InvoiceGetByEmployeeId(ISession session, int id) =>
        session.CreateQuery(hql);
}
```

FILE: InvoiceGetByEmployeeId.hql | HqlQuery
```
from Invoice i where exists (select c.Id from Customer c where c.Id = i.CustomerId and c.SupportRepId = 5)
```

FILE: InvoiceGetByCustomerId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceGetByCustomerIdQuery
{
    private const string hql = "from Invoice i where i.CustomerId = :id";

    public static IQuery InvoiceGetByCustomerId(ISession session, int id) =>
        session.CreateQuery(hql).SetParameter("id", id);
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
    private const string hql = "from MediaType";

    public static IQuery MediaTypeGetAll(ISession session) => session.CreateQuery(hql);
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
    private const string hql = "from MediaType m where m.Id = :id";

    public static IQuery MediaTypeGetById(ISession session, int id) =>
        session.CreateQuery(hql).SetParameter("id", id);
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
    private const string hql = "from Playlist";

    public static IQuery PlaylistGetAll(ISession session) => session.CreateQuery(hql);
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
    private const string hql = "from Playlist p where p.Id = :id";

    public static IQuery PlaylistGetById(ISession session, int id) =>
        session.CreateQuery(hql).SetParameter("id", id);
}
```

FILE: PlaylistGetById.hql | HqlQuery
```
from Playlist p where p.Id = :id
```

FILE: PlaylistGetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistGetByTrackIdQuery
{
    private const string hql =
        "from Playlist p where exists (select pt.PlaylistId from PlaylistTrack pt where pt.PlaylistId = p.Id and pt.TrackId = :id)";

    public static IQuery PlaylistGetByTrackId(ISession session, int id) =>
        session.CreateQuery(hql).SetParameter("id", id);
}
```

FILE: PlaylistGetByTrackId.hql | HqlQuery
```
from Playlist p where exists (select pt.PlaylistId from PlaylistTrack pt where pt.PlaylistId = p.Id and pt.TrackId = :id)
```

FILE: TrackGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetAllQuery
{
    private const string hql = "from Track";

    public static IQuery TrackGetAll(ISession session) => session.CreateQuery(hql);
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
    private const string hql = "from Track t where t.Id = :id";

    public static IQuery TrackGetById(ISession session, int id) =>
        session.CreateQuery(hql).SetParameter("id", id);
}
```

FILE: TrackGetById.hql | HqlQuery
```
from Track t where t.Id = :id
```

FILE: TrackGetByAlbumId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByAlbumIdQuery
{
    private const string hql = "from Track t where t.AlbumId = :id";

    public static IQuery TrackGetByAlbumId(ISession session, int id) =>
        session.CreateQuery(hql).SetParameter("id", id);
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
    private const string hql = "from Track t where t.GenreId = :id";

    public static IQuery TrackGetByGenreId(ISession session, int id) =>
        session.CreateQuery(hql).SetParameter("id", id);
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
    private const string hql = "from Track t where t.MediaTypeId = :id";

    public static IQuery TrackGetByMediaTypeId(ISession session, int id) =>
        session.CreateQuery(hql).SetParameter("id", id);
}
```

FILE: TrackGetByMediaTypeId.hql | HqlQuery
```
from Track t where t.MediaTypeId = :id
```

FILE: TrackGetByPlaylistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByPlaylistIdQuery
{
    private const string hql =
        "from Track t where exists (select pt.TrackId from PlaylistTrack pt where pt.TrackId = t.Id and pt.PlaylistId = :id)";

    public static IQuery TrackGetByPlaylistId(ISession session, int id) =>
        session.CreateQuery(hql).SetParameter("id", id);
}
```

FILE: TrackGetByPlaylistId.hql | HqlQuery
```
from Track t where exists (select pt.TrackId from PlaylistTrack pt where pt.TrackId = t.Id and pt.PlaylistId = :id)
```

FILE: TrackGetByArtistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByArtistIdQuery
{
    private const string hql =
        "from Track t where exists (select a.Id from Album a where a.Id = t.AlbumId and a.ArtistId = 5)";

    public static IQuery TrackGetByArtistId(ISession session, int id) =>
        session.CreateQuery(hql);
}
```

FILE: TrackGetByArtistId.hql | HqlQuery
```
from Track t where exists (select a.Id from Album a where a.Id = t.AlbumId and a.ArtistId = 5)
```

FILE: TrackGetByInvoiceId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByInvoiceIdQuery
{
    private const string hql =
        "from Track t where exists (select il.Id from InvoiceLine il where il.TrackId = t.Id and il.InvoiceId = :id)";

    public static IQuery TrackGetByInvoiceId(ISession session, int id) =>
        session.CreateQuery(hql).SetParameter("id", id);
}
```

FILE: TrackGetByInvoiceId.hql | HqlQuery
```
from Track t where exists (select il.Id from InvoiceLine il where il.TrackId = t.Id and il.InvoiceId = :id)
```

REPORT:

```json
{
  "model": "Claude (Anthropic), model version not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity namespace Chinook.Domain.Entities is the input namespace; entity and query files use it as a file-scoped namespace. Entity files carry their own using directives because the CSharpEntity shape names no implicit usings.",
    "The ApiModel conversion members (IConvertModel, Convert, ConvertAsync) and the Chinook.Domain.Converters and Chinook.Domain.ApiModels types are not persistence code and their referenced types are not in the input, so they were not translated.",
    "Repository classes and interfaces (Chinook.Domain.Repositories, IXxxRepository, Dispose) are not translated as classes. Each repository method became one query file. Because HqlQuery files are named after the method and the method names GetAll, GetById etc. repeat across repositories, every method name is prefixed with its repository name (for example AlbumGetAll); each query class is named MethodNameQuery because a class and a method cannot share a name.",
    "Queries are written in HQL, so no SqlQuery file and no LINQ file were needed. Each C# query file embeds its HQL as a constant identical to the .hql file.",
    "AsNoTrackingWithIdentityResolution and the EF change tracker have no NHibernate counterpart in the query methods; NHibernate returns entities registered in the session, and the caller decides on the session's lifetime. Query rows are the same as in EF.",
    "FindAsync (which returns a single entity by key) is translated as an HQL query filtering on Id; the caller obtains the single result with UniqueResult. The first-level cache behaviour of FindAsync is not reproduced by the query methods.",
    "Album.GetById takes int? id; the parameter is set with the explicit type NHibernateUtil.Int32 so that a null value is accepted; a null id yields no rows, as with FindAsync.",
    "Employee.GetReportsTo returns the employee whose Id equals the argument, as the input does (it calls FindAsync(id)); it does not return the manager of that employee.",
    "InvoiceRepository.GetByEmployeeId and TrackRepository.GetByArtistId use the literal 5 in the input instead of the id argument. The literal is kept. Their id parameter is not used by the HQL and therefore is not set, because the HQL has no parameter.",
    "The EF Any(...) predicates are translated as HQL exists subqueries correlated with the outer alias; for primary-key matches this yields the same rows.",
    "Foreign-key columns are mapped both as a scalar property (for example AlbumId) and as a read-only many-to-one (insert=false, update=false), so that the scalar property and the navigation reference the same column.",
    "The Id columns have no identity in the DDL, so the id generator is assigned.",
    "PlaylistTrack has a composite key and is mapped with composite-id mapped=\"true\", so the entity itself is the identifier; Equals and GetHashCode were added to PlaylistTrack for this reason.",
    "Inverse collections (Album.Tracks, Artist.Albums, Customer.Invoices, Employee.Customers, Employee.InverseReportsToNavigation, Genre.Tracks, Invoice.InvoiceLines, MediaType.Tracks, Playlist.PlaylistTracks, Track.InvoiceLines, Track.PlaylistTracks) are mapped as inverse sets with default lazy loading; they do not affect the query results.",
    "Decimal columns NUMERIC(10,2) are mapped with precision 10 and scale 2; DATETIME columns are mapped from the reflected DateTime and DateTime? types; NVARCHAR columns are mapped with the lengths of the DDL.",
    "Foreign-key constraint names, index names, DeleteBehavior settings and the ClientSetNull behaviour of EF are not mapped: they concern DDL and cascades, which the translated code does not use.",
    "The mapping is one file, Chinook.hbm.xml, with a namespace attribute on hibernate-mapping and no assembly attribute; unqualified entity names are used in HQL through the default auto-import.",
    "Non-nullable reference properties were given the initializer null! to satisfy nullable reference types; nullable reference types follow the nullability of the input properties.",
    "Query ordering: none of the source queries has an OrderBy, so none was added; the result order is the database's natural order as in EF.",
    "No SQL statement file was produced because no native SQL query was written."
  ]
}
```