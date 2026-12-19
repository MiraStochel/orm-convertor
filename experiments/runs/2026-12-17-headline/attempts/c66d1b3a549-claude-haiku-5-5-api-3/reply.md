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
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="Title" column="Title" length="160" not-null="true" />
    <property name="ArtistId" column="ArtistId" not-null="true" />
    <many-to-one name="Artist" class="Artist" column="ArtistId" insert="false" update="false" />
    <set name="Tracks" inverse="true" cascade="none">
      <key column="AlbumId" />
      <one-to-many class="Track" />
    </set>
  </class>

  <class name="Artist" table="Artist" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" length="120" />
    <set name="Albums" inverse="true" cascade="none">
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
    <many-to-one name="SupportRep" class="Employee" column="SupportRepId" insert="false" update="false" />
    <set name="Invoices" inverse="true" cascade="none">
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
    <many-to-one name="ReportsToNavigation" class="Employee" column="ReportsTo" insert="false" update="false" />
    <set name="Customers" inverse="true" cascade="none">
      <key column="SupportRepId" />
      <one-to-many class="Customer" />
    </set>
    <set name="InverseReportsToNavigation" inverse="true" cascade="none">
      <key column="ReportsTo" />
      <one-to-many class="Employee" />
    </set>
  </class>

  <class name="Genre" table="Genre" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" length="120" />
    <set name="Tracks" inverse="true" cascade="none">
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
    <many-to-one name="Customer" class="Customer" column="CustomerId" insert="false" update="false" />
    <set name="InvoiceLines" inverse="true" cascade="none">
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
    <many-to-one name="Invoice" class="Invoice" column="InvoiceId" insert="false" update="false" />
    <many-to-one name="Track" class="Track" column="TrackId" insert="false" update="false" />
  </class>

  <class name="MediaType" table="MediaType" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" length="120" />
    <set name="Tracks" inverse="true" cascade="none">
      <key column="MediaTypeId" />
      <one-to-many class="Track" />
    </set>
  </class>

  <class name="Playlist" table="Playlist" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" length="120" />
    <set name="PlaylistTracks" inverse="true" cascade="none">
      <key column="PlaylistId" />
      <one-to-many class="PlaylistTrack" />
    </set>
  </class>

  <class name="PlaylistTrack" table="PlaylistTrack" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="PlaylistId" column="PlaylistId" />
      <key-property name="TrackId" column="TrackId" />
    </composite-id>
    <many-to-one name="Playlist" class="Playlist" column="PlaylistId" insert="false" update="false" />
    <many-to-one name="Track" class="Track" column="TrackId" insert="false" update="false" />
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
    <many-to-one name="Album" class="Album" column="AlbumId" insert="false" update="false" />
    <many-to-one name="Genre" class="Genre" column="GenreId" insert="false" update="false" />
    <many-to-one name="MediaType" class="MediaType" column="MediaTypeId" insert="false" update="false" />
    <set name="InvoiceLines" inverse="true" cascade="none">
      <key column="TrackId" />
      <one-to-many class="InvoiceLine" />
    </set>
    <set name="PlaylistTracks" inverse="true" cascade="none">
      <key column="TrackId" />
      <one-to-many class="PlaylistTrack" />
    </set>
  </class>

</hibernate-mapping>
```

FILE: AlbumGetAllQuery.cs | CSharpQuery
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

FILE: AlbumGetAllQuery.hql | HqlQuery
```text
from Album
```

FILE: AlbumGetByIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumGetByIdQuery
{
    public static IQuery GetById(ISession session, int? id)
    {
        const string hql = "from Album a where a.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: AlbumGetByIdQuery.hql | HqlQuery
```text
from Album a where a.Id = :id
```

FILE: AlbumGetByArtistIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumGetByArtistIdQuery
{
    public static IQuery GetByArtistId(ISession session, int id)
    {
        const string hql = "from Album a where a.ArtistId = :id";
        return session.CreateQuery(hql).SetInt32("id", id);
    }
}
```

FILE: AlbumGetByArtistIdQuery.hql | HqlQuery
```text
from Album a where a.ArtistId = :id
```

FILE: ArtistGetAllQuery.cs | CSharpQuery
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

FILE: ArtistGetAllQuery.hql | HqlQuery
```text
from Artist
```

FILE: ArtistGetByIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class ArtistGetByIdQuery
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Artist a where a.Id = :id";
        return session.CreateQuery(hql).SetInt32("id", id);
    }
}
```

FILE: ArtistGetByIdQuery.hql | HqlQuery
```text
from Artist a where a.Id = :id
```

FILE: CustomerGetAllQuery.cs | CSharpQuery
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

FILE: CustomerGetAllQuery.hql | HqlQuery
```text
from Customer
```

FILE: CustomerGetByIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerGetByIdQuery
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Customer c where c.Id = :id";
        return session.CreateQuery(hql).SetInt32("id", id);
    }
}
```

FILE: CustomerGetByIdQuery.hql | HqlQuery
```text
from Customer c where c.Id = :id
```

FILE: CustomerGetBySupportRepIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerGetBySupportRepIdQuery
{
    public static IQuery GetBySupportRepId(ISession session, int id)
    {
        const string hql = "from Customer c where c.SupportRepId = :id";
        return session.CreateQuery(hql).SetInt32("id", id);
    }
}
```

FILE: CustomerGetBySupportRepIdQuery.hql | HqlQuery
```text
from Customer c where c.SupportRepId = :id
```

FILE: EmployeeGetAllQuery.cs | CSharpQuery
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

FILE: EmployeeGetAllQuery.hql | HqlQuery
```text
from Employee
```

FILE: EmployeeGetByIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeGetByIdQuery
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Employee e where e.Id = :id";
        return session.CreateQuery(hql).SetInt32("id", id);
    }
}
```

FILE: EmployeeGetByIdQuery.hql | HqlQuery
```text
from Employee e where e.Id = :id
```

FILE: EmployeeGetReportsToQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeGetReportsToQuery
{
    public static IQuery GetReportsTo(ISession session, int id)
    {
        const string hql = "from Employee e where e.Id = :id";
        return session.CreateQuery(hql).SetInt32("id", id);
    }
}
```

FILE: EmployeeGetReportsToQuery.hql | HqlQuery
```text
from Employee e where e.Id = :id
```

FILE: EmployeeGetDirectReportsQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeGetDirectReportsQuery
{
    public static IQuery GetDirectReports(ISession session, int id)
    {
        const string hql = "from Employee e where e.ReportsTo = :id";
        return session.CreateQuery(hql).SetInt32("id", id);
    }
}
```

FILE: EmployeeGetDirectReportsQuery.hql | HqlQuery
```text
from Employee e where e.ReportsTo = :id
```

FILE: GenreGetAllQuery.cs | CSharpQuery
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

FILE: GenreGetAllQuery.hql | HqlQuery
```text
from Genre
```

FILE: GenreGetByIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class GenreGetByIdQuery
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Genre g where g.Id = :id";
        return session.CreateQuery(hql).SetInt32("id", id);
    }
}
```

FILE: GenreGetByIdQuery.hql | HqlQuery
```text
from Genre g where g.Id = :id
```

FILE: InvoiceLineGetAllQuery.cs | CSharpQuery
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

FILE: InvoiceLineGetAllQuery.hql | HqlQuery
```text
from InvoiceLine
```

FILE: InvoiceLineGetByIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetByIdQuery
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from InvoiceLine il where il.Id = :id";
        return session.CreateQuery(hql).SetInt32("id", id);
    }
}
```

FILE: InvoiceLineGetByIdQuery.hql | HqlQuery
```text
from InvoiceLine il where il.Id = :id
```

FILE: InvoiceLineGetByInvoiceIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetByInvoiceIdQuery
{
    public static IQuery GetByInvoiceId(ISession session, int id)
    {
        const string hql = "from InvoiceLine il where il.InvoiceId = :id";
        return session.CreateQuery(hql).SetInt32("id", id);
    }
}
```

FILE: InvoiceLineGetByInvoiceIdQuery.hql | HqlQuery
```text
from InvoiceLine il where il.InvoiceId = :id
```

FILE: InvoiceLineGetByTrackIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetByTrackIdQuery
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        const string hql = "from InvoiceLine il where il.TrackId = :id";
        return session.CreateQuery(hql).SetInt32("id", id);
    }
}
```

FILE: InvoiceLineGetByTrackIdQuery.hql | HqlQuery
```text
from InvoiceLine il where il.TrackId = :id
```

FILE: InvoiceGetAllQuery.cs | CSharpQuery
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

FILE: InvoiceGetAllQuery.hql | HqlQuery
```text
from Invoice
```

FILE: InvoiceGetByIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceGetByIdQuery
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Invoice i where i.Id = :id";
        return session.CreateQuery(hql).SetInt32("id", id);
    }
}
```

FILE: InvoiceGetByIdQuery.hql | HqlQuery
```text
from Invoice i where i.Id = :id
```

FILE: InvoiceGetByEmployeeIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceGetByEmployeeIdQuery
{
    // The parameter id is not used by the statement, as in the source: the literal 5 is kept.
    public static IQuery GetByEmployeeId(ISession session, int id)
    {
        const string hql = "from Invoice i where exists (select c.Id from Customer c where c.Id = i.CustomerId and c.SupportRepId = 5)";
        return session.CreateQuery(hql);
    }
}
```

FILE: InvoiceGetByEmployeeIdQuery.hql | HqlQuery
```text
from Invoice i where exists (select c.Id from Customer c where c.Id = i.CustomerId and c.SupportRepId = 5)
```

FILE: InvoiceGetByCustomerIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceGetByCustomerIdQuery
{
    public static IQuery GetByCustomerId(ISession session, int id)
    {
        const string hql = "from Invoice i where i.CustomerId = :id";
        return session.CreateQuery(hql).SetInt32("id", id);
    }
}
```

FILE: InvoiceGetByCustomerIdQuery.hql | HqlQuery
```text
from Invoice i where i.CustomerId = :id
```

FILE: MediaTypeGetAllQuery.cs | CSharpQuery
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

FILE: MediaTypeGetAllQuery.hql | HqlQuery
```text
from MediaType
```

FILE: MediaTypeGetByIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class MediaTypeGetByIdQuery
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from MediaType m where m.Id = :id";
        return session.CreateQuery(hql).SetInt32("id", id);
    }
}
```

FILE: MediaTypeGetByIdQuery.hql | HqlQuery
```text
from MediaType m where m.Id = :id
```

FILE: PlaylistGetAllQuery.cs | CSharpQuery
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

FILE: PlaylistGetAllQuery.hql | HqlQuery
```text
from Playlist
```

FILE: PlaylistGetByIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistGetByIdQuery
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Playlist p where p.Id = :id";
        return session.CreateQuery(hql).SetInt32("id", id);
    }
}
```

FILE: PlaylistGetByIdQuery.hql | HqlQuery
```text
from Playlist p where p.Id = :id
```

FILE: PlaylistGetByTrackIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistGetByTrackIdQuery
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        const string hql = "from Playlist p where exists (select pt.PlaylistId from PlaylistTrack pt where pt.PlaylistId = p.Id and pt.TrackId = :id)";
        return session.CreateQuery(hql).SetInt32("id", id);
    }
}
```

FILE: PlaylistGetByTrackIdQuery.hql | HqlQuery
```text
from Playlist p where exists (select pt.PlaylistId from PlaylistTrack pt where pt.PlaylistId = p.Id and pt.TrackId = :id)
```

FILE: TrackGetAllQuery.cs | CSharpQuery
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

FILE: TrackGetAllQuery.hql | HqlQuery
```text
from Track
```

FILE: TrackGetByIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByIdQuery
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Track t where t.Id = :id";
        return session.CreateQuery(hql).SetInt32("id", id);
    }
}
```

FILE: TrackGetByIdQuery.hql | HqlQuery
```text
from Track t where t.Id = :id
```

FILE: TrackGetByAlbumIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByAlbumIdQuery
{
    public static IQuery GetByAlbumId(ISession session, int id)
    {
        const string hql = "from Track t where t.AlbumId = :id";
        return session.CreateQuery(hql).SetInt32("id", id);
    }
}
```

FILE: TrackGetByAlbumIdQuery.hql | HqlQuery
```text
from Track t where t.AlbumId = :id
```

FILE: TrackGetByGenreIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByGenreIdQuery
{
    public static IQuery GetByGenreId(ISession session, int id)
    {
        const string hql = "from Track t where t.GenreId = :id";
        return session.CreateQuery(hql).SetInt32("id", id);
    }
}
```

FILE: TrackGetByGenreIdQuery.hql | HqlQuery
```text
from Track t where t.GenreId = :id
```

FILE: TrackGetByMediaTypeIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByMediaTypeIdQuery
{
    public static IQuery GetByMediaTypeId(ISession session, int id)
    {
        const string hql = "from Track t where t.MediaTypeId = :id";
        return session.CreateQuery(hql).SetInt32("id", id);
    }
}
```

FILE: TrackGetByMediaTypeIdQuery.hql | HqlQuery
```text
from Track t where t.MediaTypeId = :id
```

FILE: TrackGetByPlaylistIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByPlaylistIdQuery
{
    public static IQuery GetByPlaylistId(ISession session, int id)
    {
        const string hql = "from Track t where exists (select pt.TrackId from PlaylistTrack pt where pt.TrackId = t.Id and pt.PlaylistId = :id)";
        return session.CreateQuery(hql).SetInt32("id", id);
    }
}
```

FILE: TrackGetByPlaylistIdQuery.hql | HqlQuery
```text
from Track t where exists (select pt.TrackId from PlaylistTrack pt where pt.TrackId = t.Id and pt.PlaylistId = :id)
```

FILE: TrackGetByArtistIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByArtistIdQuery
{
    // The parameter id is not used by the statement, as in the source: the literal 5 is kept.
    public static IQuery GetByArtistId(ISession session, int id)
    {
        const string hql = "from Track t where exists (select a.Id from Album a where a.Id = t.AlbumId and a.ArtistId = 5)";
        return session.CreateQuery(hql);
    }
}
```

FILE: TrackGetByArtistIdQuery.hql | HqlQuery
```text
from Track t where exists (select a.Id from Album a where a.Id = t.AlbumId and a.ArtistId = 5)
```

FILE: TrackGetByInvoiceIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByInvoiceIdQuery
{
    public static IQuery GetByInvoiceId(ISession session, int id)
    {
        const string hql = "from Track t where exists (select il.Id from InvoiceLine il where il.TrackId = t.Id and il.InvoiceId = :id)";
        return session.CreateQuery(hql).SetInt32("id", id);
    }
}
```

FILE: TrackGetByInvoiceIdQuery.hql | HqlQuery
```text
from Track t where exists (select il.Id from InvoiceLine il where il.TrackId = t.Id and il.InvoiceId = :id)
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity namespace kept as Chinook.Domain.Entities, the namespace of the input entities; query classes live in the same namespace.",
    "The IConvertModel implementations, the Convert and ConvertAsync methods, the ApiModel and Converter types, the Json and Task usings and the [Key] attribute were dropped: they are not data access and their types are not part of the input set. No attributes remain on the entities.",
    "Non-nullable reference properties of the input are declared with '= null!' to avoid nullable warnings; collections are initialised inline with HashSet.",
    "Employee.ReportsToNavigation and Customer.SupportRep keep the input's non-nullable declaration although their foreign keys are nullable; NHibernate sets null for them.",
    "Every table is written as schema '{{schema}}' on its class element; the hibernate-mapping root has no assembly attribute and carries the namespace attribute.",
    "Primary keys use the 'assigned' generator because the schema defines no identity columns and the input never generates keys.",
    "Foreign-key columns that are also mapped as scalar properties (ArtistId, SupportRepId, ReportsTo, CustomerId, InvoiceId, TrackId, AlbumId, GenreId, MediaTypeId, PlaylistId) keep a many-to-one with insert=false and update=false, so the scalar property writes the column.",
    "PlaylistTrack uses a composite-id with mapped=true (the entity is its own identifier class); it overrides Equals and GetHashCode over PlaylistId and TrackId, which the composite identifier needs; this is an addition beyond the input.",
    "Collections are mapped as inverse sets with cascade none, following the input's navigation properties and their EF foreign keys.",
    "Decimal columns NUMERIC(10,2) are mapped with precision 10 and scale 2; string lengths follow the table definitions; nullable value types and DateTime are mapped by type inference.",
    "Queries are written in HQL with one IQuery-returning method per input method, because the input's AsNoTrackingWithIdentityResolution has no NHibernate counterpart; NHibernate returns the same rows, tracked in the session, which is the only difference.",
    "FindAsync-based methods (GetById, GetReportsTo) are HQL 'where Id = :id' statements; the caller reads the single row or null from the query (for example UniqueResult), as FindAsync returns at most one entity.",
    "Album.GetById takes int? and binds it with NHibernateUtil.Int32; a null id matches no row, which I take to be what FindAsync returns for a null key.",
    "The rewritten methods of the input are translated as they are: Invoice.GetByEmployeeId and Track.GetByArtistId keep the literal 5 and do not use their id parameter, which is still declared in the signature.",
    "Correlated Any over a navigation or a related table is written as HQL exists subqueries, and the inner select returns the same rows as EF's Any.",
    "The HQL and the C# query of each method contain the same text; the HQL file name is the class name with the role extension, because the bare method name is not unique across repositories.",
    "Each query method takes ISession session first, then its input parameters under their source names; no session factory, configuration or connection string is included.",
    "The SqlQuery role is not used, because no input query is native SQL.",
    "The translation was not compiled or run; the assembly is expected to reference the NHibernate package 5.7.0 with its dependencies (including the proxy library used for lazy loading)."
  ]
}
```