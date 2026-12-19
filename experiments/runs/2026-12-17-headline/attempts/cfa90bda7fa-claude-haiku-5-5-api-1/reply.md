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
namespace Chinook.Domain.Entities;

public class PlaylistTrack
{
    public virtual int PlaylistId { get; set; }
    public virtual int TrackId { get; set; }
    public virtual Playlist Playlist { get; set; } = null!;
    public virtual Track Track { get; set; } = null!;

    public override bool Equals(object? obj) =>
        obj is PlaylistTrack other && PlaylistId == other.PlaylistId && TrackId == other.TrackId;

    public override int GetHashCode() => System.HashCode.Combine(PlaylistId, TrackId);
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

  <class name="Chinook.Domain.Entities.Artist" table="Artist" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" length="120" />
    <set name="Albums" inverse="true" lazy="true">
      <key column="ArtistId" />
      <one-to-many class="Chinook.Domain.Entities.Album" />
    </set>
  </class>

  <class name="Chinook.Domain.Entities.Album" table="Album" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="identity" />
    </id>
    <property name="Title" column="Title" length="160" not-null="true" />
    <property name="ArtistId" column="ArtistId" insert="false" update="false" />
    <many-to-one name="Artist" class="Chinook.Domain.Entities.Artist" column="ArtistId" not-null="true" />
    <set name="Tracks" inverse="true" lazy="true">
      <key column="AlbumId" />
      <one-to-many class="Chinook.Domain.Entities.Track" />
    </set>
  </class>

  <class name="Chinook.Domain.Entities.Customer" table="Customer" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="identity" />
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
    <property name="SupportRepId" column="SupportRepId" insert="false" update="false" />
    <many-to-one name="SupportRep" class="Chinook.Domain.Entities.Employee" column="SupportRepId" />
    <set name="Invoices" inverse="true" lazy="true">
      <key column="CustomerId" />
      <one-to-many class="Chinook.Domain.Entities.Invoice" />
    </set>
  </class>

  <class name="Chinook.Domain.Entities.Employee" table="Employee" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="identity" />
    </id>
    <property name="LastName" column="LastName" length="20" not-null="true" />
    <property name="FirstName" column="FirstName" length="20" not-null="true" />
    <property name="Title" column="Title" length="30" />
    <property name="ReportsTo" column="ReportsTo" insert="false" update="false" />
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
    <many-to-one name="ReportsToNavigation" class="Chinook.Domain.Entities.Employee" column="ReportsTo" />
    <set name="Customers" inverse="true" lazy="true">
      <key column="SupportRepId" />
      <one-to-many class="Chinook.Domain.Entities.Customer" />
    </set>
    <set name="InverseReportsToNavigation" inverse="true" lazy="true">
      <key column="ReportsTo" />
      <one-to-many class="Chinook.Domain.Entities.Employee" />
    </set>
  </class>

  <class name="Chinook.Domain.Entities.Genre" table="Genre" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" length="120" />
    <set name="Tracks" inverse="true" lazy="true">
      <key column="GenreId" />
      <one-to-many class="Chinook.Domain.Entities.Track" />
    </set>
  </class>

  <class name="Chinook.Domain.Entities.Invoice" table="Invoice" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="identity" />
    </id>
    <property name="CustomerId" column="CustomerId" insert="false" update="false" />
    <property name="InvoiceDate" column="InvoiceDate" not-null="true" />
    <property name="BillingAddress" column="BillingAddress" length="70" />
    <property name="BillingCity" column="BillingCity" length="40" />
    <property name="BillingState" column="BillingState" length="40" />
    <property name="BillingCountry" column="BillingCountry" length="40" />
    <property name="BillingPostalCode" column="BillingPostalCode" length="10" />
    <property name="Total" column="Total" precision="10" scale="2" not-null="true" />
    <many-to-one name="Customer" class="Chinook.Domain.Entities.Customer" column="CustomerId" not-null="true" />
    <set name="InvoiceLines" inverse="true" lazy="true">
      <key column="InvoiceId" />
      <one-to-many class="Chinook.Domain.Entities.InvoiceLine" />
    </set>
  </class>

  <class name="Chinook.Domain.Entities.InvoiceLine" table="InvoiceLine" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="identity" />
    </id>
    <property name="InvoiceId" column="InvoiceId" insert="false" update="false" />
    <property name="TrackId" column="TrackId" insert="false" update="false" />
    <property name="UnitPrice" column="UnitPrice" precision="10" scale="2" not-null="true" />
    <property name="Quantity" column="Quantity" not-null="true" />
    <many-to-one name="Invoice" class="Chinook.Domain.Entities.Invoice" column="InvoiceId" not-null="true" />
    <many-to-one name="Track" class="Chinook.Domain.Entities.Track" column="TrackId" not-null="true" />
  </class>

  <class name="Chinook.Domain.Entities.MediaType" table="MediaType" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" length="120" />
    <set name="Tracks" inverse="true" lazy="true">
      <key column="MediaTypeId" />
      <one-to-many class="Chinook.Domain.Entities.Track" />
    </set>
  </class>

  <class name="Chinook.Domain.Entities.Playlist" table="Playlist" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" length="120" />
    <set name="PlaylistTracks" inverse="true" lazy="true">
      <key column="PlaylistId" />
      <one-to-many class="Chinook.Domain.Entities.PlaylistTrack" />
    </set>
  </class>

  <class name="Chinook.Domain.Entities.PlaylistTrack" table="PlaylistTrack" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="PlaylistId" column="PlaylistId" />
      <key-property name="TrackId" column="TrackId" />
    </composite-id>
    <many-to-one name="Playlist" class="Chinook.Domain.Entities.Playlist" column="PlaylistId" insert="false" update="false" not-null="true" />
    <many-to-one name="Track" class="Chinook.Domain.Entities.Track" column="TrackId" insert="false" update="false" not-null="true" />
  </class>

  <class name="Chinook.Domain.Entities.Track" table="Track" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" length="200" not-null="true" />
    <property name="AlbumId" column="AlbumId" insert="false" update="false" />
    <property name="MediaTypeId" column="MediaTypeId" insert="false" update="false" />
    <property name="GenreId" column="GenreId" insert="false" update="false" />
    <property name="Composer" column="Composer" length="220" />
    <property name="Milliseconds" column="Milliseconds" not-null="true" />
    <property name="Bytes" column="Bytes" />
    <property name="UnitPrice" column="UnitPrice" precision="10" scale="2" not-null="true" />
    <many-to-one name="Album" class="Chinook.Domain.Entities.Album" column="AlbumId" />
    <many-to-one name="Genre" class="Chinook.Domain.Entities.Genre" column="GenreId" />
    <many-to-one name="MediaType" class="Chinook.Domain.Entities.MediaType" column="MediaTypeId" not-null="true" />
    <set name="InvoiceLines" inverse="true" lazy="true">
      <key column="TrackId" />
      <one-to-many class="Chinook.Domain.Entities.InvoiceLine" />
    </set>
    <set name="PlaylistTracks" inverse="true" lazy="true">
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

public static class AlbumGetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Album a";
        return session.CreateQuery(hql).SetReadOnly(true);
    }
}
```

FILE: AlbumGetAll.hql | HqlQuery
```text
from Album a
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
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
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
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32)
            .SetReadOnly(true);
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
        const string hql = "from Artist a";
        return session.CreateQuery(hql).SetReadOnly(true);
    }
}
```

FILE: ArtistGetAll.hql | HqlQuery
```text
from Artist a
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
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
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
        const string hql = "from Customer c";
        return session.CreateQuery(hql).SetReadOnly(true);
    }
}
```

FILE: CustomerGetAll.hql | HqlQuery
```text
from Customer c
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
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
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
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32)
            .SetReadOnly(true);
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
        const string hql = "from Employee e";
        return session.CreateQuery(hql).SetReadOnly(true);
    }
}
```

FILE: EmployeeGetAll.hql | HqlQuery
```text
from Employee e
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
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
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
        const string hql = "from Employee e where e.Id = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: EmployeeGetReportsTo.hql | HqlQuery
```text
from Employee e where e.Id = :id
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
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32)
            .SetReadOnly(true);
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
        const string hql = "from Genre g";
        return session.CreateQuery(hql).SetReadOnly(true);
    }
}
```

FILE: GenreGetAll.hql | HqlQuery
```text
from Genre g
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
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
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
        const string hql = "from Invoice i";
        return session.CreateQuery(hql).SetReadOnly(true);
    }
}
```

FILE: InvoiceGetAll.hql | HqlQuery
```text
from Invoice i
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
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: InvoiceGetById.hql | HqlQuery
```text
from Invoice i where i.Id = :id
```

FILE: InvoiceGetByEmployeeId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceGetByEmployeeId
{
    // The source query does not use its id parameter and compares SupportRepId with the literal 5.
    // The literal is kept, so the parameter is not bound.
    public static IQuery GetByEmployeeId(ISession session, int id)
    {
        const string hql = "select i from Invoice i where exists (select c.Id from Customer c where c.Id = i.CustomerId and c.SupportRepId = 5)";
        return session.CreateQuery(hql).SetReadOnly(true);
    }
}
```

FILE: InvoiceGetByEmployeeId.hql | HqlQuery
```text
select i from Invoice i where exists (select c.Id from Customer c where c.Id = i.CustomerId and c.SupportRepId = 5)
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
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32)
            .SetReadOnly(true);
    }
}
```

FILE: InvoiceGetByCustomerId.hql | HqlQuery
```text
from Invoice i where i.CustomerId = :id
```

FILE: InvoiceLineGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from InvoiceLine il";
        return session.CreateQuery(hql).SetReadOnly(true);
    }
}
```

FILE: InvoiceLineGetAll.hql | HqlQuery
```text
from InvoiceLine il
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
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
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
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32)
            .SetReadOnly(true);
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
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32)
            .SetReadOnly(true);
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
        const string hql = "from MediaType m";
        return session.CreateQuery(hql).SetReadOnly(true);
    }
}
```

FILE: MediaTypeGetAll.hql | HqlQuery
```text
from MediaType m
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
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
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
        const string hql = "from Playlist p";
        return session.CreateQuery(hql).SetReadOnly(true);
    }
}
```

FILE: PlaylistGetAll.hql | HqlQuery
```text
from Playlist p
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
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: PlaylistGetById.hql | HqlQuery
```text
from Playlist p where p.Id = :id
```

FILE: PlaylistGetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistGetByTrackId
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        const string hql = "select p from Playlist p where exists (select pt.TrackId from PlaylistTrack pt where pt.PlaylistId = p.Id and pt.TrackId = :id)";
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32)
            .SetReadOnly(true);
    }
}
```

FILE: PlaylistGetByTrackId.hql | HqlQuery
```text
select p from Playlist p where exists (select pt.TrackId from PlaylistTrack pt where pt.PlaylistId = p.Id and pt.TrackId = :id)
```

FILE: TrackGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Track t";
        return session.CreateQuery(hql).SetReadOnly(true);
    }
}
```

FILE: TrackGetAll.hql | HqlQuery
```text
from Track t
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
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: TrackGetById.hql | HqlQuery
```text
from Track t where t.Id = :id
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
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32)
            .SetReadOnly(true);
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
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32)
            .SetReadOnly(true);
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
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32)
            .SetReadOnly(true);
    }
}
```

FILE: TrackGetByMediaTypeId.hql | HqlQuery
```text
from Track t where t.MediaTypeId = :id
```

FILE: TrackGetByPlaylistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByPlaylistId
{
    public static IQuery GetByPlaylistId(ISession session, int id)
    {
        const string hql = "select t from Track t where exists (select pt.TrackId from PlaylistTrack pt where pt.TrackId = t.Id and pt.PlaylistId = :id)";
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32)
            .SetReadOnly(true);
    }
}
```

FILE: TrackGetByPlaylistId.hql | HqlQuery
```text
select t from Track t where exists (select pt.TrackId from PlaylistTrack pt where pt.TrackId = t.Id and pt.PlaylistId = :id)
```

FILE: TrackGetByArtistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByArtistId
{
    // The source query does not use its id parameter and compares ArtistId with the literal 5.
    // The literal is kept, so the parameter is not bound.
    public static IQuery GetByArtistId(ISession session, int id)
    {
        const string hql = "select t from Track t where exists (select a.Id from Album a where a.Id = t.AlbumId and a.ArtistId = 5)";
        return session.CreateQuery(hql).SetReadOnly(true);
    }
}
```

FILE: TrackGetByArtistId.hql | HqlQuery
```text
select t from Track t where exists (select a.Id from Album a where a.Id = t.AlbumId and a.ArtistId = 5)
```

FILE: TrackGetByInvoiceId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByInvoiceId
{
    public static IQuery GetByInvoiceId(ISession session, int id)
    {
        const string hql = "select t from Track t where exists (select il.Id from InvoiceLine il where il.TrackId = t.Id and il.InvoiceId = :id)";
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32)
            .SetReadOnly(true);
    }
}
```

FILE: TrackGetByInvoiceId.hql | HqlQuery
```text
select t from Track t where exists (select il.Id from InvoiceLine il where il.TrackId = t.Id and il.InvoiceId = :id)
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes keep the namespace Chinook.Domain.Entities; the query files use the same namespace, as the shape requires. Interfaces, Convert and ConvertAsync methods, ApiModels, data annotations and JSON attributes are not persistence concerns and are not translated. The [Key] attribute on Album.Id is dropped because Id is mapped by name.",
    "Only the read methods of the repositories are translated. The write methods and GetToReports were already left out of the input.",
    "Table names come from ToTable. Column names equal property names, because the input has no column annotations. Every class carries schema {{schema}}.",
    "Primary keys are assumed to be int identity columns (EF convention for int keys), so the generator is identity. The PlaylistTrack composite key is PlaylistId plus TrackId; the constraint name in the input is ignored.",
    "Lengths, required flags and precision come from the EF configuration: IsRequired maps to not-null, HasMaxLength to length, numeric(10, 2) to precision 10 and scale 2, datetime columns map to DateTime. Nullable navigations follow nullable foreign keys (Customer.SupportRep and Employee.ReportsToNavigation are nullable).",
    "Each foreign key is owned by the many-to-one association; the scalar foreign key property is mapped read-only (insert and update false) so that HQL can compare it.",
    "Collections are mapped as inverse sets keyed on the foreign key column and lazy; NHibernate exposes them through the ICollection properties, which the constructors initialize.",
    "PlaylistTrack uses a mapped composite id with key properties PlaylistId and TrackId. The entity overrides Equals and GetHashCode on these keys, because NHibernate needs key-based identity for a mapped composite id.",
    "AsNoTrackingWithIdentityResolution is translated as SetReadOnly(true) on the list queries. The FindAsync-based GetById and GetReportsTo methods are translated as HQL queries on Id, with the caller taking the unique result, not as session.Get. Album GetById with a null id returns no row, where EF FindAsync would throw.",
    "GetByEmployeeId (Invoice) and GetByArtistId (Track) in the input ignore their id parameter and compare with the literal 5. The literal is kept and the id is not bound, which would otherwise fail, so the parameter stays in the signature unused. This is probably an error in the source, reproduced as written.",
    "The rewritten excerpts in InvoiceRepository.GetByEmployeeId, TrackRepository.GetByPlaylistId and TrackRepository.GetByArtistId are followed. Their Any subqueries become EXISTS subqueries in HQL, which return the same rows without duplicates.",
    "Track.GetByInvoiceId and Playlist.GetByTrackId use Any, which becomes EXISTS in HQL with the same semantics.",
    "No query has an ORDER BY, as in the source, so the order of rows is undefined in both versions.",
    "Query classes are named with the entity prefix (for example AlbumGetAll) because method names repeat across repositories. The HQL file has the same base name as its C# file, not MethodName.hql, so that files do not collide. The method names are kept.",
    "The HQL text appears twice: as a local constant in the C# file and as the .hql file.",
    "The collation annotation and the DbContext configuration are not translated; no session factory, configuration or connection string is provided.",
    "The mapping is one document Chinook.hbm.xml for all classes. It has no assembly attribute, and class names are given without an assembly qualifier.",
    "The query code uses the NHibernate 5.7 API: ISession.CreateQuery, IQuery.SetParameter with NHibernateUtil.Int32 as the type (so null values bind), and IQuery.SetReadOnly. Nothing was compiled or run.",
    "Track.MediaType stays nullable as in the input, although the database column is not null."
  ]
}
```