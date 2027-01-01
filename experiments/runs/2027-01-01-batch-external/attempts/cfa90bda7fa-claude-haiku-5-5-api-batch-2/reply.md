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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Chinook.Domain.Entities.Album" table="Album" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="identity" />
    </id>
    <property name="Title" column="Title" type="string" length="160" not-null="true" />
    <property name="ArtistId" column="ArtistId" type="int" insert="false" update="false" />
    <many-to-one name="Artist" class="Chinook.Domain.Entities.Artist" column="ArtistId" not-null="true" />
    <set name="Tracks" inverse="true">
      <key column="AlbumId" />
      <one-to-many class="Chinook.Domain.Entities.Track" />
    </set>
  </class>

  <class name="Chinook.Domain.Entities.Artist" table="Artist" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="string" length="120" />
    <set name="Albums" inverse="true">
      <key column="ArtistId" />
      <one-to-many class="Chinook.Domain.Entities.Album" />
    </set>
  </class>

  <class name="Chinook.Domain.Entities.Customer" table="Customer" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="identity" />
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
    <property name="SupportRepId" column="SupportRepId" type="int" insert="false" update="false" />
    <many-to-one name="SupportRep" class="Chinook.Domain.Entities.Employee" column="SupportRepId" />
    <set name="Invoices" inverse="true">
      <key column="CustomerId" />
      <one-to-many class="Chinook.Domain.Entities.Invoice" />
    </set>
  </class>

  <class name="Chinook.Domain.Entities.Employee" table="Employee" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="identity" />
    </id>
    <property name="LastName" column="LastName" type="string" length="20" not-null="true" />
    <property name="FirstName" column="FirstName" type="string" length="20" not-null="true" />
    <property name="Title" column="Title" type="string" length="30" />
    <property name="ReportsTo" column="ReportsTo" type="int" insert="false" update="false" />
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
    <many-to-one name="ReportsToNavigation" class="Chinook.Domain.Entities.Employee" column="ReportsTo" />
    <set name="Customers" inverse="true">
      <key column="SupportRepId" />
      <one-to-many class="Chinook.Domain.Entities.Customer" />
    </set>
    <set name="InverseReportsToNavigation" inverse="true">
      <key column="ReportsTo" />
      <one-to-many class="Chinook.Domain.Entities.Employee" />
    </set>
  </class>

  <class name="Chinook.Domain.Entities.Genre" table="Genre" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="string" length="120" />
    <set name="Tracks" inverse="true">
      <key column="GenreId" />
      <one-to-many class="Chinook.Domain.Entities.Track" />
    </set>
  </class>

  <class name="Chinook.Domain.Entities.Invoice" table="Invoice" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="identity" />
    </id>
    <property name="CustomerId" column="CustomerId" type="int" insert="false" update="false" />
    <property name="InvoiceDate" column="InvoiceDate" type="DateTime" not-null="true" />
    <property name="BillingAddress" column="BillingAddress" type="string" length="70" />
    <property name="BillingCity" column="BillingCity" type="string" length="40" />
    <property name="BillingState" column="BillingState" type="string" length="40" />
    <property name="BillingCountry" column="BillingCountry" type="string" length="40" />
    <property name="BillingPostalCode" column="BillingPostalCode" type="string" length="10" />
    <property name="Total" column="Total" type="decimal" precision="10" scale="2" not-null="true" />
    <many-to-one name="Customer" class="Chinook.Domain.Entities.Customer" column="CustomerId" not-null="true" />
    <set name="InvoiceLines" inverse="true">
      <key column="InvoiceId" />
      <one-to-many class="Chinook.Domain.Entities.InvoiceLine" />
    </set>
  </class>

  <class name="Chinook.Domain.Entities.InvoiceLine" table="InvoiceLine" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="identity" />
    </id>
    <property name="InvoiceId" column="InvoiceId" type="int" insert="false" update="false" />
    <property name="TrackId" column="TrackId" type="int" insert="false" update="false" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" precision="10" scale="2" not-null="true" />
    <property name="Quantity" column="Quantity" type="int" not-null="true" />
    <many-to-one name="Invoice" class="Chinook.Domain.Entities.Invoice" column="InvoiceId" not-null="true" />
    <many-to-one name="Track" class="Chinook.Domain.Entities.Track" column="TrackId" not-null="true" />
  </class>

  <class name="Chinook.Domain.Entities.MediaType" table="MediaType" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="string" length="120" />
    <set name="Tracks" inverse="true">
      <key column="MediaTypeId" />
      <one-to-many class="Chinook.Domain.Entities.Track" />
    </set>
  </class>

  <class name="Chinook.Domain.Entities.Playlist" table="Playlist" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="string" length="120" />
    <set name="PlaylistTracks" inverse="true">
      <key column="PlaylistId" />
      <one-to-many class="Chinook.Domain.Entities.PlaylistTrack" />
    </set>
  </class>

  <class name="Chinook.Domain.Entities.PlaylistTrack" table="PlaylistTrack" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="PlaylistId" column="PlaylistId" type="int" />
      <key-property name="TrackId" column="TrackId" type="int" />
    </composite-id>
    <many-to-one name="Playlist" class="Chinook.Domain.Entities.Playlist" column="PlaylistId" insert="false" update="false" not-null="true" />
    <many-to-one name="Track" class="Chinook.Domain.Entities.Track" column="TrackId" insert="false" update="false" not-null="true" />
  </class>

  <class name="Chinook.Domain.Entities.Track" table="Track" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="string" length="200" not-null="true" />
    <property name="AlbumId" column="AlbumId" type="int" insert="false" update="false" />
    <property name="MediaTypeId" column="MediaTypeId" type="int" insert="false" update="false" />
    <property name="GenreId" column="GenreId" type="int" insert="false" update="false" />
    <property name="Composer" column="Composer" type="string" length="220" />
    <property name="Milliseconds" column="Milliseconds" type="int" not-null="true" />
    <property name="Bytes" column="Bytes" type="int" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" precision="10" scale="2" not-null="true" />
    <many-to-one name="Album" class="Chinook.Domain.Entities.Album" column="AlbumId" />
    <many-to-one name="Genre" class="Chinook.Domain.Entities.Genre" column="GenreId" />
    <many-to-one name="MediaType" class="Chinook.Domain.Entities.MediaType" column="MediaTypeId" not-null="true" />
    <set name="InvoiceLines" inverse="true">
      <key column="TrackId" />
      <one-to-many class="Chinook.Domain.Entities.InvoiceLine" />
    </set>
    <set name="PlaylistTracks" inverse="true">
      <key column="TrackId" />
      <one-to-many class="Chinook.Domain.Entities.PlaylistTrack" />
    </set>
  </class>
</hibernate-mapping>
```

FILE: AlbumRepository/GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumGetAll
{
    private const string hql = "from Album a";

    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: AlbumRepository/GetAll.hql | HqlQuery
```text
from Album a
```

FILE: AlbumRepository/GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumGetById
{
    private const string hql = "from Album a where a.Id = :id";

    public static IQuery GetById(ISession session, int? id)
    {
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: AlbumRepository/GetById.hql | HqlQuery
```text
from Album a where a.Id = :id
```

FILE: AlbumRepository/GetByArtistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumGetByArtistId
{
    private const string hql = "from Album a where a.ArtistId = :id";

    public static IQuery GetByArtistId(ISession session, int id)
    {
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: AlbumRepository/GetByArtistId.hql | HqlQuery
```text
from Album a where a.ArtistId = :id
```

FILE: ArtistRepository/GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class ArtistGetAll
{
    private const string hql = "from Artist a";

    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: ArtistRepository/GetAll.hql | HqlQuery
```text
from Artist a
```

FILE: ArtistRepository/GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class ArtistGetById
{
    private const string hql = "from Artist a where a.Id = :id";

    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: ArtistRepository/GetById.hql | HqlQuery
```text
from Artist a where a.Id = :id
```

FILE: CustomerRepository/GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerGetAll
{
    private const string hql = "from Customer c";

    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: CustomerRepository/GetAll.hql | HqlQuery
```text
from Customer c
```

FILE: CustomerRepository/GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerGetById
{
    private const string hql = "from Customer c where c.Id = :id";

    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: CustomerRepository/GetById.hql | HqlQuery
```text
from Customer c where c.Id = :id
```

FILE: CustomerRepository/GetBySupportRepId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerGetBySupportRepId
{
    private const string hql = "from Customer c where c.SupportRepId = :id";

    public static IQuery GetBySupportRepId(ISession session, int id)
    {
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: CustomerRepository/GetBySupportRepId.hql | HqlQuery
```text
from Customer c where c.SupportRepId = :id
```

FILE: EmployeeRepository/GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeGetAll
{
    private const string hql = "from Employee e";

    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: EmployeeRepository/GetAll.hql | HqlQuery
```text
from Employee e
```

FILE: EmployeeRepository/GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeGetById
{
    private const string hql = "from Employee e where e.Id = :id";

    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: EmployeeRepository/GetById.hql | HqlQuery
```text
from Employee e where e.Id = :id
```

FILE: EmployeeRepository/GetReportsTo.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeGetReportsTo
{
    private const string hql = "from Employee e where e.Id = :id";

    public static IQuery GetReportsTo(ISession session, int id)
    {
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: EmployeeRepository/GetReportsTo.hql | HqlQuery
```text
from Employee e where e.Id = :id
```

FILE: EmployeeRepository/GetDirectReports.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeGetDirectReports
{
    private const string hql = "from Employee e where e.ReportsTo = :id";

    public static IQuery GetDirectReports(ISession session, int id)
    {
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: EmployeeRepository/GetDirectReports.hql | HqlQuery
```text
from Employee e where e.ReportsTo = :id
```

FILE: GenreRepository/GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class GenreGetAll
{
    private const string hql = "from Genre g";

    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: GenreRepository/GetAll.hql | HqlQuery
```text
from Genre g
```

FILE: GenreRepository/GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class GenreGetById
{
    private const string hql = "from Genre g where g.Id = :id";

    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: GenreRepository/GetById.hql | HqlQuery
```text
from Genre g where g.Id = :id
```

FILE: InvoiceRepository/GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceGetAll
{
    private const string hql = "from Invoice i";

    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: InvoiceRepository/GetAll.hql | HqlQuery
```text
from Invoice i
```

FILE: InvoiceRepository/GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceGetById
{
    private const string hql = "from Invoice i where i.Id = :id";

    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: InvoiceRepository/GetById.hql | HqlQuery
```text
from Invoice i where i.Id = :id
```

FILE: InvoiceRepository/GetByEmployeeId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceGetByEmployeeId
{
    private const string hql = "from Invoice i where exists (select c.Id from Customer c where c.Id = i.CustomerId and c.SupportRepId = 5)";

    public static IQuery GetByEmployeeId(ISession session, int id)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: InvoiceRepository/GetByEmployeeId.hql | HqlQuery
```text
from Invoice i where exists (select c.Id from Customer c where c.Id = i.CustomerId and c.SupportRepId = 5)
```

FILE: InvoiceRepository/GetByCustomerId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceGetByCustomerId
{
    private const string hql = "from Invoice i where i.CustomerId = :id";

    public static IQuery GetByCustomerId(ISession session, int id)
    {
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: InvoiceRepository/GetByCustomerId.hql | HqlQuery
```text
from Invoice i where i.CustomerId = :id
```

FILE: InvoiceLineRepository/GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetAll
{
    private const string hql = "from InvoiceLine il";

    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: InvoiceLineRepository/GetAll.hql | HqlQuery
```text
from InvoiceLine il
```

FILE: InvoiceLineRepository/GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetById
{
    private const string hql = "from InvoiceLine il where il.Id = :id";

    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: InvoiceLineRepository/GetById.hql | HqlQuery
```text
from InvoiceLine il where il.Id = :id
```

FILE: InvoiceLineRepository/GetByInvoiceId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetByInvoiceId
{
    private const string hql = "from InvoiceLine il where il.InvoiceId = :id";

    public static IQuery GetByInvoiceId(ISession session, int id)
    {
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: InvoiceLineRepository/GetByInvoiceId.hql | HqlQuery
```text
from InvoiceLine il where il.InvoiceId = :id
```

FILE: InvoiceLineRepository/GetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetByTrackId
{
    private const string hql = "from InvoiceLine il where il.TrackId = :id";

    public static IQuery GetByTrackId(ISession session, int id)
    {
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: InvoiceLineRepository/GetByTrackId.hql | HqlQuery
```text
from InvoiceLine il where il.TrackId = :id
```

FILE: MediaTypeRepository/GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class MediaTypeGetAll
{
    private const string hql = "from MediaType m";

    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: MediaTypeRepository/GetAll.hql | HqlQuery
```text
from MediaType m
```

FILE: MediaTypeRepository/GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class MediaTypeGetById
{
    private const string hql = "from MediaType m where m.Id = :id";

    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: MediaTypeRepository/GetById.hql | HqlQuery
```text
from MediaType m where m.Id = :id
```

FILE: PlaylistRepository/GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistGetAll
{
    private const string hql = "from Playlist p";

    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: PlaylistRepository/GetAll.hql | HqlQuery
```text
from Playlist p
```

FILE: PlaylistRepository/GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistGetById
{
    private const string hql = "from Playlist p where p.Id = :id";

    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: PlaylistRepository/GetById.hql | HqlQuery
```text
from Playlist p where p.Id = :id
```

FILE: PlaylistRepository/GetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistGetByTrackId
{
    private const string hql = "from Playlist p where exists (select pt.PlaylistId from PlaylistTrack pt where pt.PlaylistId = p.Id and pt.TrackId = :id)";

    public static IQuery GetByTrackId(ISession session, int id)
    {
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: PlaylistRepository/GetByTrackId.hql | HqlQuery
```text
from Playlist p where exists (select pt.PlaylistId from PlaylistTrack pt where pt.PlaylistId = p.Id and pt.TrackId = :id)
```

FILE: TrackRepository/GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetAll
{
    private const string hql = "from Track t";

    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: TrackRepository/GetAll.hql | HqlQuery
```text
from Track t
```

FILE: TrackRepository/GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetById
{
    private const string hql = "from Track t where t.Id = :id";

    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: TrackRepository/GetById.hql | HqlQuery
```text
from Track t where t.Id = :id
```

FILE: TrackRepository/GetByAlbumId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByAlbumId
{
    private const string hql = "from Track t where t.AlbumId = :id";

    public static IQuery GetByAlbumId(ISession session, int id)
    {
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: TrackRepository/GetByAlbumId.hql | HqlQuery
```text
from Track t where t.AlbumId = :id
```

FILE: TrackRepository/GetByGenreId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByGenreId
{
    private const string hql = "from Track t where t.GenreId = :id";

    public static IQuery GetByGenreId(ISession session, int id)
    {
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: TrackRepository/GetByGenreId.hql | HqlQuery
```text
from Track t where t.GenreId = :id
```

FILE: TrackRepository/GetByMediaTypeId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByMediaTypeId
{
    private const string hql = "from Track t where t.MediaTypeId = :id";

    public static IQuery GetByMediaTypeId(ISession session, int id)
    {
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: TrackRepository/GetByMediaTypeId.hql | HqlQuery
```text
from Track t where t.MediaTypeId = :id
```

FILE: TrackRepository/GetByPlaylistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByPlaylistId
{
    private const string hql = "from Track t where exists (select pt.TrackId from PlaylistTrack pt where pt.TrackId = t.Id and pt.PlaylistId = :id)";

    public static IQuery GetByPlaylistId(ISession session, int id)
    {
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: TrackRepository/GetByPlaylistId.hql | HqlQuery
```text
from Track t where exists (select pt.TrackId from PlaylistTrack pt where pt.TrackId = t.Id and pt.PlaylistId = :id)
```

FILE: TrackRepository/GetByArtistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByArtistId
{
    private const string hql = "from Track t where exists (select a.Id from Album a where a.Id = t.AlbumId and a.ArtistId = 5)";

    public static IQuery GetByArtistId(ISession session, int id)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: TrackRepository/GetByArtistId.hql | HqlQuery
```text
from Track t where exists (select a.Id from Album a where a.Id = t.AlbumId and a.ArtistId = 5)
```

FILE: TrackRepository/GetByInvoiceId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByInvoiceId
{
    private const string hql = "from Track t where exists (select il.Id from InvoiceLine il where il.TrackId = t.Id and il.InvoiceId = :id)";

    public static IQuery GetByInvoiceId(ISession session, int id)
    {
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: TrackRepository/GetByInvoiceId.hql | HqlQuery
```text
from Track t where exists (select il.Id from InvoiceLine il where il.TrackId = t.Id and il.InvoiceId = :id)
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The schema placeholder {{schema}} is written as the schema attribute of every class in Chinook.hbm.xml.",
    "Each query file is placed in a folder named after its source repository (for example AlbumRepository/GetAll.cs and AlbumRepository/GetAll.hql), because many repositories have methods with the same name. The HQL file carries the bare method name as required; the folder keeps the names unique.",
    "Each C# query class has a unique name (repository entity name plus method name, for example AlbumGetAll) because one assembly cannot hold two classes with the same name; the method keeps the source name (GetAll, GetById, ...).",
    "The HQL text is written twice: once as a private constant in the C# query file, used by session.CreateQuery(hql), and once in the .hql file. The two copies must stay identical.",
    "Entity classes and query files use the namespace Chinook.Domain.Entities, the namespace of the input entities.",
    "Interfaces (IConvertModel, IAlbumRepository, ...), the ApiModel types, the Convert and ConvertAsync methods, Dispose methods and the repository constructors are not translated: they belong to other layers that the input does not include or that NHibernate does not need.",
    "The ChinookContext (EF model) is translated into the single mapping document Chinook.hbm.xml. Indexes, constraint names, the collation annotation and the delete behaviours are not mapped, because they are database metadata and the caller creates no schema.",
    "Primary keys of single int columns use the identity generator, which matches SQL Server identity columns and the EF default for int keys.",
    "Foreign key columns are mapped twice: as a read-only scalar property (insert=false, update=false) and as the many-to-one navigation, which is the writable side. Setting the scalar FK alone does not persist it; setting the navigation does.",
    "PlaylistTrack uses a composite identifier with mapped=true, so the entity itself is the identifier. Equals and GetHashCode are overridden on PlaylistId and TrackId for this purpose. The Playlist and Track navigations of PlaylistTrack are read-only for the same reason as the other foreign keys.",
    "String lengths come from HasMaxLength; string properties that are required in EF are not-null. The numeric(10, 2) columns are mapped as decimal with precision 10 and scale 2; the datetime columns are mapped with type DateTime, which uses the SQL Server datetime type.",
    "Collections are mapped as inverse sets keyed on the foreign column of the child table. They are initialised in the constructors, as in the input.",
    "Navigations are lazy by default, which requires the virtual members shown in the entity classes.",
    "AsNoTrackingWithIdentityResolution has no NHibernate equivalent. The queries return entities managed by the session; the rows returned are the same, but the entity instances are tracked by the session.",
    "EF FindAsync is translated as a query on the primary key (HQL where Id = :id). For a null id in GetById (Album), the query binds a typed null and returns no row, whereas EF would reject a null key; the result is null in both cases only if EF does not throw.",
    "The method GetReportsTo in EmployeeRepository returns the employee with Id equal to the parameter, as the source does; the name suggests a different meaning but the source behaviour is kept.",
    "In InvoiceRepository.GetByEmployeeId and TrackRepository.GetByArtistId the source uses the literal 5 instead of the parameter id. The translation keeps the literal, so the parameter id is not bound and is not used in the HQL text; the parameter stays in the method signature.",
    "Query results have no defined order, because the source has no OrderBy; the translation adds none.",
    "Exists subqueries are written in HQL as exists (select ... from ... where correlated condition), which NHibernate supports with outer references.",
    "HQL refers to entities by their unqualified class names, which NHibernate imports automatically (auto-import is on by default).",
    "The mapping root element carries no assembly attribute, as the rules require; class names are fully qualified.",
    "Parameters are bound with SetParameter(name, value, NHibernateUtil.Int32), which also works for the nullable int parameter of Album.GetById."
  ]
}
```