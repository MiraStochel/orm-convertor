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
    <id name="Id" column="Id" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Title" column="Title" type="String" length="160" not-null="true" />
    <property name="ArtistId" column="ArtistId" type="Int32" not-null="true" />
    <many-to-one name="Artist" class="Artist" column="ArtistId" insert="false" update="false" />
    <set name="Tracks" inverse="true">
      <key column="AlbumId" />
      <one-to-many class="Track" />
    </set>
  </class>

  <class name="Artist" table="Artist" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="String" length="120" />
    <set name="Albums" inverse="true">
      <key column="ArtistId" />
      <one-to-many class="Album" />
    </set>
  </class>

  <class name="Customer" table="Customer" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="identity" />
    </id>
    <property name="FirstName" column="FirstName" type="String" length="40" not-null="true" />
    <property name="LastName" column="LastName" type="String" length="20" not-null="true" />
    <property name="Company" column="Company" type="String" length="80" />
    <property name="Address" column="Address" type="String" length="70" />
    <property name="City" column="City" type="String" length="40" />
    <property name="State" column="State" type="String" length="40" />
    <property name="Country" column="Country" type="String" length="40" />
    <property name="PostalCode" column="PostalCode" type="String" length="10" />
    <property name="Phone" column="Phone" type="String" length="24" />
    <property name="Fax" column="Fax" type="String" length="24" />
    <property name="Email" column="Email" type="String" length="60" not-null="true" />
    <property name="SupportRepId" column="SupportRepId" type="Int32" />
    <many-to-one name="SupportRep" class="Employee" column="SupportRepId" insert="false" update="false" />
    <set name="Invoices" inverse="true">
      <key column="CustomerId" />
      <one-to-many class="Invoice" />
    </set>
  </class>

  <class name="Employee" table="Employee" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="identity" />
    </id>
    <property name="LastName" column="LastName" type="String" length="20" not-null="true" />
    <property name="FirstName" column="FirstName" type="String" length="20" not-null="true" />
    <property name="Title" column="Title" type="String" length="30" />
    <property name="ReportsTo" column="ReportsTo" type="Int32" />
    <property name="BirthDate" column="BirthDate" type="DateTime" />
    <property name="HireDate" column="HireDate" type="DateTime" />
    <property name="Address" column="Address" type="String" length="70" />
    <property name="City" column="City" type="String" length="40" />
    <property name="State" column="State" type="String" length="40" />
    <property name="Country" column="Country" type="String" length="40" />
    <property name="PostalCode" column="PostalCode" type="String" length="10" />
    <property name="Phone" column="Phone" type="String" length="24" />
    <property name="Fax" column="Fax" type="String" length="24" />
    <property name="Email" column="Email" type="String" length="60" />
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
    <id name="Id" column="Id" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="String" length="120" />
    <set name="Tracks" inverse="true">
      <key column="GenreId" />
      <one-to-many class="Track" />
    </set>
  </class>

  <class name="Invoice" table="Invoice" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="identity" />
    </id>
    <property name="CustomerId" column="CustomerId" type="Int32" not-null="true" />
    <property name="InvoiceDate" column="InvoiceDate" type="DateTime" not-null="true" />
    <property name="BillingAddress" column="BillingAddress" type="String" length="70" />
    <property name="BillingCity" column="BillingCity" type="String" length="40" />
    <property name="BillingState" column="BillingState" type="String" length="40" />
    <property name="BillingCountry" column="BillingCountry" type="String" length="40" />
    <property name="BillingPostalCode" column="BillingPostalCode" type="String" length="10" />
    <property name="Total" column="Total" type="Decimal" precision="10" scale="2" not-null="true" />
    <many-to-one name="Customer" class="Customer" column="CustomerId" insert="false" update="false" />
    <set name="InvoiceLines" inverse="true">
      <key column="InvoiceId" />
      <one-to-many class="InvoiceLine" />
    </set>
  </class>

  <class name="InvoiceLine" table="InvoiceLine" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="identity" />
    </id>
    <property name="InvoiceId" column="InvoiceId" type="Int32" not-null="true" />
    <property name="TrackId" column="TrackId" type="Int32" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" precision="10" scale="2" not-null="true" />
    <property name="Quantity" column="Quantity" type="Int32" not-null="true" />
    <many-to-one name="Invoice" class="Invoice" column="InvoiceId" insert="false" update="false" />
    <many-to-one name="Track" class="Track" column="TrackId" insert="false" update="false" />
  </class>

  <class name="MediaType" table="MediaType" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="String" length="120" />
    <set name="Tracks" inverse="true">
      <key column="MediaTypeId" />
      <one-to-many class="Track" />
    </set>
  </class>

  <class name="Playlist" table="Playlist" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="String" length="120" />
    <set name="PlaylistTracks" inverse="true">
      <key column="PlaylistId" />
      <one-to-many class="PlaylistTrack" />
    </set>
  </class>

  <class name="PlaylistTrack" table="PlaylistTrack" schema="{{schema}}">
    <composite-id>
      <key-property name="PlaylistId" column="PlaylistId" type="Int32" />
      <key-property name="TrackId" column="TrackId" type="Int32" />
    </composite-id>
    <many-to-one name="Playlist" class="Playlist" column="PlaylistId" insert="false" update="false" />
    <many-to-one name="Track" class="Track" column="TrackId" insert="false" update="false" />
  </class>

  <class name="Track" table="Track" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="String" length="200" not-null="true" />
    <property name="AlbumId" column="AlbumId" type="Int32" />
    <property name="MediaTypeId" column="MediaTypeId" type="Int32" not-null="true" />
    <property name="GenreId" column="GenreId" type="Int32" />
    <property name="Composer" column="Composer" type="String" length="220" />
    <property name="Milliseconds" column="Milliseconds" type="Int32" not-null="true" />
    <property name="Bytes" column="Bytes" type="Int32" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" precision="10" scale="2" not-null="true" />
    <many-to-one name="Album" class="Album" column="AlbumId" insert="false" update="false" />
    <many-to-one name="Genre" class="Genre" column="GenreId" insert="false" update="false" />
    <many-to-one name="MediaType" class="MediaType" column="MediaTypeId" insert="false" update="false" />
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
        const string hql = "select a from Customer a where a.SupportRepId = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: CustomerRepositoryGetBySupportRepId.hql | HqlQuery
```sql
select a from Customer a where a.SupportRepId = :id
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
        const string hql = "select e from Employee e where e.Id = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: EmployeeRepositoryGetReportsTo.hql | HqlQuery
```sql
select e from Employee e where e.Id = :id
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
        const string hql = "select l from InvoiceLine l";
        return session.CreateQuery(hql);
    }
}
```

FILE: InvoiceLineRepositoryGetAll.hql | HqlQuery
```sql
select l from InvoiceLine l
```

FILE: InvoiceLineRepositoryGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "select l from InvoiceLine l where l.Id = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: InvoiceLineRepositoryGetById.hql | HqlQuery
```sql
select l from InvoiceLine l where l.Id = :id
```

FILE: InvoiceLineRepositoryGetByInvoiceId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetByInvoiceId
{
    public static IQuery GetByInvoiceId(ISession session, int id)
    {
        const string hql = "select a from InvoiceLine a where a.InvoiceId = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: InvoiceLineRepositoryGetByInvoiceId.hql | HqlQuery
```sql
select a from InvoiceLine a where a.InvoiceId = :id
```

FILE: InvoiceLineRepositoryGetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetByTrackId
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        const string hql = "select a from InvoiceLine a where a.TrackId = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: InvoiceLineRepositoryGetByTrackId.hql | HqlQuery
```sql
select a from InvoiceLine a where a.TrackId = :id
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

FILE: InvoiceRepositoryGetByEmployeeId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetByEmployeeId
{
    // The source query ignores its parameter and compares with the constant 5; this is kept.
    public static IQuery GetByEmployeeId(ISession session, int id)
    {
        const string hql = "select i from Invoice i where exists (select c.Id from Customer c where c.Id = i.CustomerId and c.SupportRepId = 5)";
        return session.CreateQuery(hql);
    }
}
```

FILE: InvoiceRepositoryGetByEmployeeId.hql | HqlQuery
```sql
select i from Invoice i where exists (select c.Id from Customer c where c.Id = i.CustomerId and c.SupportRepId = 5)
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

FILE: PlaylistRepositoryGetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetByTrackId
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        const string hql = "select c from Playlist c where exists (select o.TrackId from PlaylistTrack o where o.PlaylistId = c.Id and o.TrackId = :id)";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: PlaylistRepositoryGetByTrackId.hql | HqlQuery
```sql
select c from Playlist c where exists (select o.TrackId from PlaylistTrack o where o.PlaylistId = c.Id and o.TrackId = :id)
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

FILE: TrackRepositoryGetByAlbumId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByAlbumId
{
    public static IQuery GetByAlbumId(ISession session, int id)
    {
        const string hql = "select a from Track a where a.AlbumId = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: TrackRepositoryGetByAlbumId.hql | HqlQuery
```sql
select a from Track a where a.AlbumId = :id
```

FILE: TrackRepositoryGetByGenreId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByGenreId
{
    public static IQuery GetByGenreId(ISession session, int id)
    {
        const string hql = "select a from Track a where a.GenreId = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: TrackRepositoryGetByGenreId.hql | HqlQuery
```sql
select a from Track a where a.GenreId = :id
```

FILE: TrackRepositoryGetByMediaTypeId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByMediaTypeId
{
    public static IQuery GetByMediaTypeId(ISession session, int id)
    {
        const string hql = "select a from Track a where a.MediaTypeId = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: TrackRepositoryGetByMediaTypeId.hql | HqlQuery
```sql
select a from Track a where a.MediaTypeId = :id
```

FILE: TrackRepositoryGetByPlaylistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByPlaylistId
{
    public static IQuery GetByPlaylistId(ISession session, int id)
    {
        const string hql = "select t from Track t where exists (select p.TrackId from PlaylistTrack p where p.TrackId = t.Id and p.PlaylistId = :id)";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: TrackRepositoryGetByPlaylistId.hql | HqlQuery
```sql
select t from Track t where exists (select p.TrackId from PlaylistTrack p where p.TrackId = t.Id and p.PlaylistId = :id)
```

FILE: TrackRepositoryGetByArtistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByArtistId
{
    // The source query ignores its parameter and compares with the constant 5; this is kept.
    public static IQuery GetByArtistId(ISession session, int id)
    {
        const string hql = "select t from Track t where exists (select a.Id from Album a where a.Id = t.AlbumId and a.ArtistId = 5)";
        return session.CreateQuery(hql);
    }
}
```

FILE: TrackRepositoryGetByArtistId.hql | HqlQuery
```sql
select t from Track t where exists (select a.Id from Album a where a.Id = t.AlbumId and a.ArtistId = 5)
```

FILE: TrackRepositoryGetByInvoiceId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByInvoiceId
{
    public static IQuery GetByInvoiceId(ISession session, int id)
    {
        const string hql = "select c from Track c where exists (select o.Id from InvoiceLine o where o.TrackId = c.Id and o.InvoiceId = :id)";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: TrackRepositoryGetByInvoiceId.hql | HqlQuery
```sql
select c from Track c where exists (select o.Id from InvoiceLine o where o.TrackId = c.Id and o.InvoiceId = :id)
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's e-mail address as automatic context; it was ignored in the translation.",
    "The interface supplied a system prompt with environment details (agent identity, working directory, operating system, shell, current date, model name, handling rules for downloads, a note on writing speed); only the model name was used, for this report."
  ],
  "assumptions": [
    "Several repositories contain queries of the same name (GetAll, GetById, GetByTrackId, GetByArtistId, GetByInvoiceId). The methods keep their source names; the class and the .cs and .hql files are named <Repository><Method>, so that the names are unique and each pair of files belongs together.",
    "InvoiceRepository.GetByEmployeeId and TrackRepository.GetByArtistId ignore their parameter id in the source and compare with the constant 5. This is kept so that the same rows are returned; the method still takes id, but the HQL has no such parameter and none is set.",
    "FindAsync is translated as a query by primary key that returns zero or one row; the caller takes the single row or null. AlbumRepository.GetById keeps its int? parameter, and a null value returns no row, as FindAsync returns null.",
    "EmployeeRepository.GetReportsTo finds the employee whose own Id equals id, exactly as the source does.",
    "The methods Convert and ConvertAsync and the interface IConvertModel are left out: the ApiModel types and the interface are not part of the input, they would not compile, and they do not take part in the mapping or the queries.",
    "The repository classes, their interfaces, Dispose and the DbContext have no counterpart; their content is carried by the query classes and the mapping document.",
    "Columns have the names of the properties, because the source configures no column names. The integer Id keys are mapped with the identity generator, following the EF Core convention for SQL Server.",
    "The foreign key properties (ArtistId, SupportRepId, ReportsTo and so on) are the writable mapping of their columns; the many-to-one associations on the same columns are mapped with insert=\"false\" update=\"false\", and the collections are inverse.",
    "Navigations are not fetched by the source queries. In NHibernate they are lazy proxies and lazy collections instead of null references and empty collections; the rows of the queries are the same.",
    "AsNoTrackingWithIdentityResolution has no direct counterpart and is left out: the entities are attached to the session, which already resolves identity, and the rows are not affected.",
    "The asynchronous execution is left to the caller, because the query methods return an IQuery that is not listed.",
    "PlaylistTrack has a composite identifier made of its own properties, so Equals and GetHashCode are overridden over PlaylistId and TrackId, as NHibernate requires.",
    "Customer.SupportRep and Employee.ReportsToNavigation are declared nullable, because their foreign keys are nullable.",
    "Index names, constraint names, the collation annotation and the delete behaviour are left out, because the tables already exist and no schema is generated.",
    "The source queries have no ordering, so the translated queries have none and the order of the rows is undefined in both.",
    "The code was neither compiled nor run."
  ]
}
```