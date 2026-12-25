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
    public virtual Employee? SupportRep { get; set; }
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
    public virtual Employee? ReportsToNavigation { get; set; }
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

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        return obj is PlaylistTrack other
            && PlaylistId == other.PlaylistId
            && TrackId == other.TrackId;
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
    <many-to-one name="Artist" class="Artist" column="ArtistId" not-null="true" insert="false" update="false" />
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
    <many-to-one name="SupportRep" class="Employee" column="SupportRepId" insert="false" update="false" />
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
    <many-to-one name="ReportsToNavigation" class="Employee" column="ReportsTo" insert="false" update="false" />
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
    <many-to-one name="Customer" class="Customer" column="CustomerId" not-null="true" insert="false" update="false" />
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
    <many-to-one name="Invoice" class="Invoice" column="InvoiceId" not-null="true" insert="false" update="false" />
    <many-to-one name="Track" class="Track" column="TrackId" not-null="true" insert="false" update="false" />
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
    <composite-id>
      <key-property name="PlaylistId" column="PlaylistId" />
      <key-property name="TrackId" column="TrackId" />
    </composite-id>
    <many-to-one name="Playlist" class="Playlist" column="PlaylistId" not-null="true" insert="false" update="false" />
    <many-to-one name="Track" class="Track" column="TrackId" not-null="true" insert="false" update="false" />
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
    <many-to-one name="MediaType" class="MediaType" column="MediaTypeId" not-null="true" insert="false" update="false" />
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

FILE: AlbumRepositoryGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumRepositoryGetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "select a from Album a";
        return session.CreateQuery(hql);
    }
}
```

FILE: AlbumRepositoryGetAll.hql | HqlQuery
```sql
select a from Album a
```

FILE: AlbumRepositoryGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumRepositoryGetById
{
    public static IQuery GetById(ISession session, int? id)
    {
        const string hql = "select a from Album a where a.Id = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: AlbumRepositoryGetById.hql | HqlQuery
```sql
select a from Album a where a.Id = :id
```

FILE: AlbumRepositoryGetByArtistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumRepositoryGetByArtistId
{
    public static IQuery GetByArtistId(ISession session, int id)
    {
        const string hql = "select a from Album a where a.ArtistId = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: AlbumRepositoryGetByArtistId.hql | HqlQuery
```sql
select a from Album a where a.ArtistId = :id
```

FILE: ArtistRepositoryGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class ArtistRepositoryGetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "select a from Artist a";
        return session.CreateQuery(hql);
    }
}
```

FILE: ArtistRepositoryGetAll.hql | HqlQuery
```sql
select a from Artist a
```

FILE: ArtistRepositoryGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class ArtistRepositoryGetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "select a from Artist a where a.Id = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: ArtistRepositoryGetById.hql | HqlQuery
```sql
select a from Artist a where a.Id = :id
```

FILE: CustomerRepositoryGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerRepositoryGetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "select c from Customer c";
        return session.CreateQuery(hql);
    }
}
```

FILE: CustomerRepositoryGetAll.hql | HqlQuery
```sql
select c from Customer c
```

FILE: CustomerRepositoryGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerRepositoryGetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "select c from Customer c where c.Id = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: CustomerRepositoryGetById.hql | HqlQuery
```sql
select c from Customer c where c.Id = :id
```

FILE: CustomerRepositoryGetBySupportRepId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerRepositoryGetBySupportRepId
{
    public static IQuery GetBySupportRepId(ISession session, int id)
    {
        const string hql = "select c from Customer c where c.SupportRepId = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: CustomerRepositoryGetBySupportRepId.hql | HqlQuery
```sql
select c from Customer c where c.SupportRepId = :id
```

FILE: EmployeeRepositoryGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "select e from Employee e";
        return session.CreateQuery(hql);
    }
}
```

FILE: EmployeeRepositoryGetAll.hql | HqlQuery
```sql
select e from Employee e
```

FILE: EmployeeRepositoryGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "select e from Employee e where e.Id = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: EmployeeRepositoryGetById.hql | HqlQuery
```sql
select e from Employee e where e.Id = :id
```

FILE: EmployeeRepositoryGetReportsTo.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetReportsTo
{
    public static IQuery GetReportsTo(ISession session, int id)
    {
        const string hql = "select e from Employee e where e.ReportsTo = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id)
            .SetMaxResults(1);
    }
}
```

FILE: EmployeeRepositoryGetReportsTo.hql | HqlQuery
```sql
select e from Employee e where e.ReportsTo = :id
```

FILE: EmployeeRepositoryGetDirectReports.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetDirectReports
{
    public static IQuery GetDirectReports(ISession session, int id)
    {
        const string hql = "select e from Employee e where e.ReportsTo = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: EmployeeRepositoryGetDirectReports.hql | HqlQuery
```sql
select e from Employee e where e.ReportsTo = :id
```

FILE: GenreRepositoryGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class GenreRepositoryGetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "select g from Genre g";
        return session.CreateQuery(hql);
    }
}
```

FILE: GenreRepositoryGetAll.hql | HqlQuery
```sql
select g from Genre g
```

FILE: GenreRepositoryGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class GenreRepositoryGetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "select g from Genre g where g.Id = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: GenreRepositoryGetById.hql | HqlQuery
```sql
select g from Genre g where g.Id = :id
```

FILE: InvoiceLineRepositoryGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "select il from InvoiceLine il";
        return session.CreateQuery(hql);
    }
}
```

FILE: InvoiceLineRepositoryGetAll.hql | HqlQuery
```sql
select il from InvoiceLine il
```

FILE: InvoiceLineRepositoryGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "select il from InvoiceLine il where il.Id = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: InvoiceLineRepositoryGetById.hql | HqlQuery
```sql
select il from InvoiceLine il where il.Id = :id
```

FILE: InvoiceLineRepositoryGetByInvoiceId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetByInvoiceId
{
    public static IQuery GetByInvoiceId(ISession session, int id)
    {
        const string hql = "select il from InvoiceLine il where il.InvoiceId = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: InvoiceLineRepositoryGetByInvoiceId.hql | HqlQuery
```sql
select il from InvoiceLine il where il.InvoiceId = :id
```

FILE: InvoiceLineRepositoryGetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetByTrackId
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        const string hql = "select il from InvoiceLine il where il.TrackId = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: InvoiceLineRepositoryGetByTrackId.hql | HqlQuery
```sql
select il from InvoiceLine il where il.TrackId = :id
```

FILE: InvoiceRepositoryGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "select i from Invoice i";
        return session.CreateQuery(hql);
    }
}
```

FILE: InvoiceRepositoryGetAll.hql | HqlQuery
```sql
select i from Invoice i
```

FILE: InvoiceRepositoryGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "select i from Invoice i where i.Id = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: InvoiceRepositoryGetById.hql | HqlQuery
```sql
select i from Invoice i where i.Id = :id
```

FILE: InvoiceRepositoryGetByCustomerId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetByCustomerId
{
    public static IQuery GetByCustomerId(ISession session, int id)
    {
        const string hql = "select i from Invoice i where i.CustomerId = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: InvoiceRepositoryGetByCustomerId.hql | HqlQuery
```sql
select i from Invoice i where i.CustomerId = :id
```

FILE: MediaTypeRepositoryGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepositoryGetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "select m from MediaType m";
        return session.CreateQuery(hql);
    }
}
```

FILE: MediaTypeRepositoryGetAll.hql | HqlQuery
```sql
select m from MediaType m
```

FILE: MediaTypeRepositoryGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepositoryGetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "select m from MediaType m where m.Id = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: MediaTypeRepositoryGetById.hql | HqlQuery
```sql
select m from MediaType m where m.Id = :id
```

FILE: PlaylistRepositoryGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "select p from Playlist p";
        return session.CreateQuery(hql);
    }
}
```

FILE: PlaylistRepositoryGetAll.hql | HqlQuery
```sql
select p from Playlist p
```

FILE: PlaylistRepositoryGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "select p from Playlist p where p.Id = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: PlaylistRepositoryGetById.hql | HqlQuery
```sql
select p from Playlist p where p.Id = :id
```

FILE: PlaylistRepositoryGetTrackByPlaylistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetTrackByPlaylistId
{
    public static IQuery GetTrackByPlaylistId(ISession session, int id)
    {
        const string hql = "select t from Playlist p inner join p.PlaylistTracks pt inner join pt.Track t where p.Id = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: PlaylistRepositoryGetTrackByPlaylistId.hql | HqlQuery
```sql
select t from Playlist p inner join p.PlaylistTracks pt inner join pt.Track t where p.Id = :id
```

FILE: PlaylistRepositoryGetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetByTrackId
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        const string hql = "select p from Playlist p inner join p.PlaylistTracks pt where pt.TrackId = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: PlaylistRepositoryGetByTrackId.hql | HqlQuery
```sql
select p from Playlist p inner join p.PlaylistTracks pt where pt.TrackId = :id
```

FILE: PlaylistTrackRepositoryGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackRepositoryGetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "select pt from PlaylistTrack pt";
        return session.CreateQuery(hql);
    }
}
```

FILE: PlaylistTrackRepositoryGetAll.hql | HqlQuery
```sql
select pt from PlaylistTrack pt
```

FILE: PlaylistTrackRepositoryGetByPlaylistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackRepositoryGetByPlaylistId
{
    public static IQuery GetByPlaylistId(ISession session, int id)
    {
        const string hql = "select pt from PlaylistTrack pt where pt.PlaylistId = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: PlaylistTrackRepositoryGetByPlaylistId.hql | HqlQuery
```sql
select pt from PlaylistTrack pt where pt.PlaylistId = :id
```

FILE: PlaylistTrackRepositoryGetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackRepositoryGetByTrackId
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        const string hql = "select pt from PlaylistTrack pt where pt.TrackId = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: PlaylistTrackRepositoryGetByTrackId.hql | HqlQuery
```sql
select pt from PlaylistTrack pt where pt.TrackId = :id
```

FILE: TrackRepositoryGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "select t from Track t";
        return session.CreateQuery(hql);
    }
}
```

FILE: TrackRepositoryGetAll.hql | HqlQuery
```sql
select t from Track t
```

FILE: TrackRepositoryGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "select t from Track t where t.Id = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: TrackRepositoryGetById.hql | HqlQuery
```sql
select t from Track t where t.Id = :id
```

FILE: TrackRepositoryGetByInvoiceId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByInvoiceId
{
    public static IQuery GetByInvoiceId(ISession session, int id)
    {
        const string hql = "select t from Track t inner join t.InvoiceLines il where il.InvoiceId = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: TrackRepositoryGetByInvoiceId.hql | HqlQuery
```sql
select t from Track t inner join t.InvoiceLines il where il.InvoiceId = :id
```

FILE: TrackRepositoryGetByPlaylistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByPlaylistId
{
    public static IQuery GetByPlaylistId(ISession session, int id)
    {
        const string hql = "select t from Track t inner join t.PlaylistTracks pt where pt.PlaylistId = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: TrackRepositoryGetByPlaylistId.hql | HqlQuery
```sql
select t from Track t inner join t.PlaylistTracks pt where pt.PlaylistId = :id
```

FILE: TrackRepositoryGetByArtistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByArtistId
{
    public static IQuery GetByArtistId(ISession session, int id)
    {
        const string hql = "select t from Track t inner join t.Album a where a.Id = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: TrackRepositoryGetByArtistId.hql | HqlQuery
```sql
select t from Track t inner join t.Album a where a.Id = :id
```

FILE: TrackRepositoryGetByAlbumId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByAlbumId
{
    public static IQuery GetByAlbumId(ISession session, int id)
    {
        const string hql = "select t from Track t where t.AlbumId = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: TrackRepositoryGetByAlbumId.hql | HqlQuery
```sql
select t from Track t where t.AlbumId = :id
```

FILE: TrackRepositoryGetByGenreId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByGenreId
{
    public static IQuery GetByGenreId(ISession session, int id)
    {
        const string hql = "select t from Track t where t.GenreId = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: TrackRepositoryGetByGenreId.hql | HqlQuery
```sql
select t from Track t where t.GenreId = :id
```

FILE: TrackRepositoryGetByMediaTypeId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByMediaTypeId
{
    public static IQuery GetByMediaTypeId(ISession session, int id)
    {
        const string hql = "select t from Track t where t.MediaTypeId = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: TrackRepositoryGetByMediaTypeId.hql | HqlQuery
```sql
select t from Track t where t.MediaTypeId = :id
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface (an agent built on the Claude Agent SDK) supplied a system prompt with general instructions, including a rule about time estimates; it was not used for the translation.",
    "The interface supplied environment information: working directory, platform, shell, operating system version, current date and model name; only the model name was used, for this report.",
    "The interface supplied the user's email address as automatic context; it was ignored and is not repeated here."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation was written from knowledge of NHibernate alone.",
    "Several repositories have queries of the same name (GetAll, GetById, GetByTrackId and others). The method keeps the source name; the static class and the files are named <Repository><Method>, for example AlbumRepositoryGetAll, so that all files compile in one assembly without collisions.",
    "The query classes are in the namespace of the entity classes, Chinook.Domain.Entities, instead of Chinook.DataDapper.Repositories.",
    "IConvertModel, the ApiModel classes and their namespaces are not part of the input, so the interface and the methods Convert and ConvertAsync were left out of the entities; they contain no data access.",
    "The attribute [Key] on Album.Id was dropped, because the entities carry no attributes; the key is in the mapping document.",
    "InvoiceRepository.GetByEmployeeId only throws NotImplementedException and contains no query, so there is no file for it.",
    "The repository infrastructure (DbInfo, the connection, Dispose, async wrappers) has no counterpart, because the caller supplies the session and executes the query.",
    "Each foreign key column is mapped twice: as the writable scalar property of the input and as a many-to-one association with insert=\"false\" and update=\"false\". The collections are lazy inverse sets.",
    "The identifiers use the generator 'assigned', because the key columns are not IDENTITY columns.",
    "PlaylistTrack has a composite-id of PlaylistId and TrackId; Equals and GetHashCode were added to the class because NHibernate needs them for a composite identifier.",
    "Customer.SupportRep and Employee.ReportsToNavigation are declared nullable, because their foreign key columns are nullable. Non-nullable reference properties are initialised with null! to avoid compiler warnings.",
    "The parameter is named id everywhere, as in the C# methods and the anonymous objects of the source; the SQL texts spell it @Id or @id, which Dapper and SQL Server treat as the same name here.",
    "AlbumRepository.GetById keeps its nullable parameter int? id; it is bound with the explicit type Int32, so that null gives a comparison with NULL and no row, as in the source.",
    "QueryFirstOrDefault in the GetById queries filters on the primary key and can return one row at most, so no row limit was set there. EmployeeRepository.GetReportsTo can match several rows, so it sets SetMaxResults(1) in the C# file; the limit is not visible in the HQL file. The source has no ORDER BY, so which row comes first is not defined there, and none was added.",
    "TrackRepository.GetByArtistId filters on the Id of the album and not on ArtistId in the source; this looks like an error, but it was kept so that the same rows are returned.",
    "TrackRepository.GetByInvoiceId can return the same track more than once when an invoice has several lines for it; the HQL has no distinct, so the duplicates are kept.",
    "No query of the source has an ORDER BY, and none was added; the order of the rows is undefined in both versions."
  ]
}
```