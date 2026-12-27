FILE: Album.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace Chinook.Domain.Entities;

public class Album
{
    public virtual int Id { get; set; }
    public virtual string Title { get; set; } = null!;
    public virtual int ArtistId { get; set; }

    // Not mapped: Dapper never populated the navigation members.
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

    // Not mapped: Dapper never populated the navigation members.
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

    // Not mapped: Dapper never populated the navigation members.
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

    // Not mapped: Dapper never populated the navigation members.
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

    // Not mapped: Dapper never populated the navigation members.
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

    // Not mapped: Dapper never populated the navigation members.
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

    // Not mapped: Dapper never populated the navigation members.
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

    // Not mapped: Dapper never populated the navigation members.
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

    // Not mapped: Dapper never populated the navigation members.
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

    // Not mapped: Dapper never populated the navigation members.
    public virtual Playlist Playlist { get; set; } = null!;
    public virtual Track Track { get; set; } = null!;

    // The entity carries its own composite identifier (PlaylistId, TrackId).
    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not PlaylistTrack other)
        {
            return false;
        }

        return PlaylistId == other.PlaylistId && TrackId == other.TrackId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(PlaylistId, TrackId);
    }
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

    // Not mapped: Dapper never populated the navigation members.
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

  <class name="Album" schema="{{schema}}" table="Album">
    <id name="Id" column="Id" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Title" column="Title" type="String" not-null="true" />
    <property name="ArtistId" column="ArtistId" type="Int32" not-null="true" />
  </class>

  <class name="Artist" schema="{{schema}}" table="Artist">
    <id name="Id" column="Id" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="String" />
  </class>

  <class name="Customer" schema="{{schema}}" table="Customer">
    <id name="Id" column="Id" type="Int32">
      <generator class="identity" />
    </id>
    <property name="FirstName" column="FirstName" type="String" not-null="true" />
    <property name="LastName" column="LastName" type="String" not-null="true" />
    <property name="Company" column="Company" type="String" />
    <property name="Address" column="Address" type="String" />
    <property name="City" column="City" type="String" />
    <property name="State" column="State" type="String" />
    <property name="Country" column="Country" type="String" />
    <property name="PostalCode" column="PostalCode" type="String" />
    <property name="Phone" column="Phone" type="String" />
    <property name="Fax" column="Fax" type="String" />
    <property name="Email" column="Email" type="String" not-null="true" />
    <property name="SupportRepId" column="SupportRepId" type="Int32" />
  </class>

  <class name="Employee" schema="{{schema}}" table="Employee">
    <id name="Id" column="Id" type="Int32">
      <generator class="identity" />
    </id>
    <property name="LastName" column="LastName" type="String" not-null="true" />
    <property name="FirstName" column="FirstName" type="String" not-null="true" />
    <property name="Title" column="Title" type="String" />
    <property name="ReportsTo" column="ReportsTo" type="Int32" />
    <property name="BirthDate" column="BirthDate" type="DateTime" />
    <property name="HireDate" column="HireDate" type="DateTime" />
    <property name="Address" column="Address" type="String" />
    <property name="City" column="City" type="String" />
    <property name="State" column="State" type="String" />
    <property name="Country" column="Country" type="String" />
    <property name="PostalCode" column="PostalCode" type="String" />
    <property name="Phone" column="Phone" type="String" />
    <property name="Fax" column="Fax" type="String" />
    <property name="Email" column="Email" type="String" />
  </class>

  <class name="Genre" schema="{{schema}}" table="Genre">
    <id name="Id" column="Id" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="String" />
  </class>

  <class name="Invoice" schema="{{schema}}" table="Invoice">
    <id name="Id" column="Id" type="Int32">
      <generator class="identity" />
    </id>
    <property name="CustomerId" column="CustomerId" type="Int32" not-null="true" />
    <property name="InvoiceDate" column="InvoiceDate" type="DateTime" not-null="true" />
    <property name="BillingAddress" column="BillingAddress" type="String" />
    <property name="BillingCity" column="BillingCity" type="String" />
    <property name="BillingState" column="BillingState" type="String" />
    <property name="BillingCountry" column="BillingCountry" type="String" />
    <property name="BillingPostalCode" column="BillingPostalCode" type="String" />
    <property name="Total" column="Total" type="Decimal" not-null="true" />
  </class>

  <class name="InvoiceLine" schema="{{schema}}" table="InvoiceLine">
    <id name="Id" column="Id" type="Int32">
      <generator class="identity" />
    </id>
    <property name="InvoiceId" column="InvoiceId" type="Int32" not-null="true" />
    <property name="TrackId" column="TrackId" type="Int32" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" not-null="true" />
    <property name="Quantity" column="Quantity" type="Int32" not-null="true" />
  </class>

  <class name="MediaType" schema="{{schema}}" table="MediaType">
    <id name="Id" column="Id" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="String" />
  </class>

  <class name="Playlist" schema="{{schema}}" table="Playlist">
    <id name="Id" column="Id" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="String" />
  </class>

  <class name="PlaylistTrack" schema="{{schema}}" table="PlaylistTrack">
    <composite-id>
      <key-property name="PlaylistId" column="PlaylistId" type="Int32" />
      <key-property name="TrackId" column="TrackId" type="Int32" />
    </composite-id>
  </class>

  <class name="Track" schema="{{schema}}" table="Track">
    <id name="Id" column="Id" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="String" not-null="true" />
    <property name="AlbumId" column="AlbumId" type="Int32" />
    <property name="MediaTypeId" column="MediaTypeId" type="Int32" not-null="true" />
    <property name="GenreId" column="GenreId" type="Int32" />
    <property name="Composer" column="Composer" type="String" />
    <property name="Milliseconds" column="Milliseconds" type="Int32" not-null="true" />
    <property name="Bytes" column="Bytes" type="Int32" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: AlbumRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "select alb from Album alb";
        return session.CreateQuery(hql);
    }
}
```

FILE: AlbumRepository_GetAll.hql | HqlQuery
```hql
select alb from Album alb
```

FILE: AlbumRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumRepository_GetById
{
    public static IQuery GetById(ISession session, int? id)
    {
        const string hql = "select alb from Album alb where alb.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: AlbumRepository_GetById.hql | HqlQuery
```hql
select alb from Album alb where alb.Id = :id
```

FILE: AlbumRepository_GetByArtistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumRepository_GetByArtistId
{
    public static IQuery GetByArtistId(ISession session, int id)
    {
        const string hql = "select alb from Album alb where alb.ArtistId = :id";
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: AlbumRepository_GetByArtistId.hql | HqlQuery
```hql
select alb from Album alb where alb.ArtistId = :id
```

FILE: ArtistRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class ArtistRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "select art from Artist art";
        return session.CreateQuery(hql);
    }
}
```

FILE: ArtistRepository_GetAll.hql | HqlQuery
```hql
select art from Artist art
```

FILE: ArtistRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class ArtistRepository_GetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "select art from Artist art where art.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: ArtistRepository_GetById.hql | HqlQuery
```hql
select art from Artist art where art.Id = :id
```

FILE: CustomerRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "select cust from Customer cust";
        return session.CreateQuery(hql);
    }
}
```

FILE: CustomerRepository_GetAll.hql | HqlQuery
```hql
select cust from Customer cust
```

FILE: CustomerRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerRepository_GetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "select cust from Customer cust where cust.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: CustomerRepository_GetById.hql | HqlQuery
```hql
select cust from Customer cust where cust.Id = :id
```

FILE: CustomerRepository_GetBySupportRepId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerRepository_GetBySupportRepId
{
    public static IQuery GetBySupportRepId(ISession session, int id)
    {
        const string hql = "select cust from Customer cust where cust.SupportRepId = :id";
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: CustomerRepository_GetBySupportRepId.hql | HqlQuery
```hql
select cust from Customer cust where cust.SupportRepId = :id
```

FILE: EmployeeRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "select emp from Employee emp";
        return session.CreateQuery(hql);
    }
}
```

FILE: EmployeeRepository_GetAll.hql | HqlQuery
```hql
select emp from Employee emp
```

FILE: EmployeeRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeRepository_GetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "select emp from Employee emp where emp.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: EmployeeRepository_GetById.hql | HqlQuery
```hql
select emp from Employee emp where emp.Id = :id
```

FILE: EmployeeRepository_GetReportsTo.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeRepository_GetReportsTo
{
    public static IQuery GetReportsTo(ISession session, int id)
    {
        const string hql = "select emp from Employee emp where emp.ReportsTo = :id";
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: EmployeeRepository_GetReportsTo.hql | HqlQuery
```hql
select emp from Employee emp where emp.ReportsTo = :id
```

FILE: EmployeeRepository_GetDirectReports.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeRepository_GetDirectReports
{
    public static IQuery GetDirectReports(ISession session, int id)
    {
        const string hql = "select emp from Employee emp where emp.ReportsTo = :id";
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: EmployeeRepository_GetDirectReports.hql | HqlQuery
```hql
select emp from Employee emp where emp.ReportsTo = :id
```

FILE: GenreRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class GenreRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "select gen from Genre gen";
        return session.CreateQuery(hql);
    }
}
```

FILE: GenreRepository_GetAll.hql | HqlQuery
```hql
select gen from Genre gen
```

FILE: GenreRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class GenreRepository_GetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "select gen from Genre gen where gen.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: GenreRepository_GetById.hql | HqlQuery
```hql
select gen from Genre gen where gen.Id = :id
```

FILE: InvoiceLineRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "select il from InvoiceLine il";
        return session.CreateQuery(hql);
    }
}
```

FILE: InvoiceLineRepository_GetAll.hql | HqlQuery
```hql
select il from InvoiceLine il
```

FILE: InvoiceLineRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepository_GetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "select il from InvoiceLine il where il.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: InvoiceLineRepository_GetById.hql | HqlQuery
```hql
select il from InvoiceLine il where il.Id = :id
```

FILE: InvoiceLineRepository_GetByInvoiceId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepository_GetByInvoiceId
{
    public static IQuery GetByInvoiceId(ISession session, int id)
    {
        const string hql = "select il from InvoiceLine il where il.InvoiceId = :id";
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: InvoiceLineRepository_GetByInvoiceId.hql | HqlQuery
```hql
select il from InvoiceLine il where il.InvoiceId = :id
```

FILE: InvoiceLineRepository_GetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepository_GetByTrackId
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        const string hql = "select il from InvoiceLine il where il.TrackId = :id";
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: InvoiceLineRepository_GetByTrackId.hql | HqlQuery
```hql
select il from InvoiceLine il where il.TrackId = :id
```

FILE: InvoiceRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "select inv from Invoice inv";
        return session.CreateQuery(hql);
    }
}
```

FILE: InvoiceRepository_GetAll.hql | HqlQuery
```hql
select inv from Invoice inv
```

FILE: InvoiceRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceRepository_GetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "select inv from Invoice inv where inv.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: InvoiceRepository_GetById.hql | HqlQuery
```hql
select inv from Invoice inv where inv.Id = :id
```

FILE: InvoiceRepository_GetByCustomerId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceRepository_GetByCustomerId
{
    public static IQuery GetByCustomerId(ISession session, int id)
    {
        const string hql = "select inv from Invoice inv where inv.CustomerId = :id";
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: InvoiceRepository_GetByCustomerId.hql | HqlQuery
```hql
select inv from Invoice inv where inv.CustomerId = :id
```

FILE: MediaTypeRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "select mt from MediaType mt";
        return session.CreateQuery(hql);
    }
}
```

FILE: MediaTypeRepository_GetAll.hql | HqlQuery
```hql
select mt from MediaType mt
```

FILE: MediaTypeRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepository_GetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "select mt from MediaType mt where mt.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: MediaTypeRepository_GetById.hql | HqlQuery
```hql
select mt from MediaType mt where mt.Id = :id
```

FILE: PlaylistRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "select pl from Playlist pl";
        return session.CreateQuery(hql);
    }
}
```

FILE: PlaylistRepository_GetAll.hql | HqlQuery
```hql
select pl from Playlist pl
```

FILE: PlaylistRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistRepository_GetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "select pl from Playlist pl where pl.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: PlaylistRepository_GetById.hql | HqlQuery
```hql
select pl from Playlist pl where pl.Id = :id
```

FILE: PlaylistRepository_GetTrackByPlaylistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistRepository_GetTrackByPlaylistId
{
    public static IQuery GetTrackByPlaylistId(ISession session, int id)
    {
        const string hql = "select trk from Playlist pl inner join PlaylistTrack plt with pl.Id = plt.PlaylistId inner join Track trk with plt.TrackId = trk.Id where pl.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: PlaylistRepository_GetTrackByPlaylistId.hql | HqlQuery
```hql
select trk from Playlist pl inner join PlaylistTrack plt with pl.Id = plt.PlaylistId inner join Track trk with plt.TrackId = trk.Id where pl.Id = :id
```

FILE: PlaylistRepository_GetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistRepository_GetByTrackId
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        const string hql = "select pl from Playlist pl inner join PlaylistTrack plt with pl.Id = plt.PlaylistId where plt.TrackId = :id";
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: PlaylistRepository_GetByTrackId.hql | HqlQuery
```hql
select pl from Playlist pl inner join PlaylistTrack plt with pl.Id = plt.PlaylistId where plt.TrackId = :id
```

FILE: PlaylistTrackRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "select plt from PlaylistTrack plt";
        return session.CreateQuery(hql);
    }
}
```

FILE: PlaylistTrackRepository_GetAll.hql | HqlQuery
```hql
select plt from PlaylistTrack plt
```

FILE: PlaylistTrackRepository_GetByPlaylistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackRepository_GetByPlaylistId
{
    public static IQuery GetByPlaylistId(ISession session, int id)
    {
        const string hql = "select plt from PlaylistTrack plt where plt.PlaylistId = :id";
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: PlaylistTrackRepository_GetByPlaylistId.hql | HqlQuery
```hql
select plt from PlaylistTrack plt where plt.PlaylistId = :id
```

FILE: PlaylistTrackRepository_GetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackRepository_GetByTrackId
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        const string hql = "select plt from PlaylistTrack plt where plt.TrackId = :id";
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: PlaylistTrackRepository_GetByTrackId.hql | HqlQuery
```hql
select plt from PlaylistTrack plt where plt.TrackId = :id
```

FILE: TrackRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "select trk from Track trk";
        return session.CreateQuery(hql);
    }
}
```

FILE: TrackRepository_GetAll.hql | HqlQuery
```hql
select trk from Track trk
```

FILE: TrackRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "select trk from Track trk where trk.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: TrackRepository_GetById.hql | HqlQuery
```hql
select trk from Track trk where trk.Id = :id
```

FILE: TrackRepository_GetByInvoiceId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByInvoiceId
{
    public static IQuery GetByInvoiceId(ISession session, int id)
    {
        const string hql = "select trk from Track trk inner join InvoiceLine il with trk.Id = il.TrackId where il.InvoiceId = :id";
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: TrackRepository_GetByInvoiceId.hql | HqlQuery
```hql
select trk from Track trk inner join InvoiceLine il with trk.Id = il.TrackId where il.InvoiceId = :id
```

FILE: TrackRepository_GetByPlaylistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByPlaylistId
{
    public static IQuery GetByPlaylistId(ISession session, int id)
    {
        const string hql = "select trk from Track trk inner join PlaylistTrack plt with trk.Id = plt.TrackId where plt.PlaylistId = :id";
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: TrackRepository_GetByPlaylistId.hql | HqlQuery
```hql
select trk from Track trk inner join PlaylistTrack plt with trk.Id = plt.TrackId where plt.PlaylistId = :id
```

FILE: TrackRepository_GetByArtistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByArtistId
{
    public static IQuery GetByArtistId(ISession session, int id)
    {
        const string hql = "select trk from Track trk inner join Album alb with trk.AlbumId = alb.Id where alb.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: TrackRepository_GetByArtistId.hql | HqlQuery
```hql
select trk from Track trk inner join Album alb with trk.AlbumId = alb.Id where alb.Id = :id
```

FILE: TrackRepository_GetByAlbumId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByAlbumId
{
    public static IQuery GetByAlbumId(ISession session, int id)
    {
        const string hql = "select trk from Track trk where trk.AlbumId = :id";
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: TrackRepository_GetByAlbumId.hql | HqlQuery
```hql
select trk from Track trk where trk.AlbumId = :id
```

FILE: TrackRepository_GetByGenreId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByGenreId
{
    public static IQuery GetByGenreId(ISession session, int id)
    {
        const string hql = "select trk from Track trk where trk.GenreId = :id";
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: TrackRepository_GetByGenreId.hql | HqlQuery
```hql
select trk from Track trk where trk.GenreId = :id
```

FILE: TrackRepository_GetByMediaTypeId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByMediaTypeId
{
    public static IQuery GetByMediaTypeId(ISession session, int id)
    {
        const string hql = "select trk from Track trk where trk.MediaTypeId = :id";
        return session.CreateQuery(hql).SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: TrackRepository_GetByMediaTypeId.hql | HqlQuery
```hql
select trk from Track trk where trk.MediaTypeId = :id
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder containing the e-mail address of the user's account; it was ignored, not used in the translation and is not reproduced here.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, handling notes for downloaded files, and the model name and ID); only the model name and ID were used, for the 'model' field of this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of NHibernate 5.7 and is untested.",
    "The source has many queries with the same method name (GetAll, GetById, ...) in different repositories. Each query therefore lives in a static class and file named <Repository>_<Method> (e.g. AlbumRepository_GetAll.cs / .hql), while the single public static method keeps the source method name (GetAll, GetById, ...).",
    "The query parameter is named 'id' as in the source methods and Dapper parameter objects (the SQL spells it @Id or @id, which SQL Server treats as the same). AlbumRepository.GetById keeps its type int?; a null value is bound as a NULL Int32, so 'Id = NULL' returns no rows, as in the source.",
    "Table and column names are taken from the SQL texts and from the property names Dapper matches by name: tables Album, Artist, Customer, Employee, Genre, Invoice, InvoiceLine, MediaType, Playlist, PlaylistTrack, Track, each with a column per scalar property of the same name. None is a T-SQL reserved word, so nothing is quoted.",
    "Column types are assumed to be the usual Chinook ones (int keys, nvarchar strings, datetime dates, numeric(10,2) amounts), readable as Int32, String, DateTime and Decimal.",
    "The Id columns are mapped with the 'identity' generator and PlaylistTrack with a composite id (PlaylistId, TrackId), assumed to be its primary key; the generator and the not-null attributes matter only for writes, which the translation never performs.",
    "Dapper fills only scalar columns, so the navigation properties (Artist, Tracks, SupportRep, Invoices, ...) are kept in the entity classes under their names as public virtual but are not mapped; they stay null or empty collections exactly as with Dapper. No associations are mapped, so no lazy loading and no additional SQL can occur.",
    "The interface IConvertModel<,>, the methods Convert/ConvertAsync and the [Key] attribute were removed from the entity classes because the ApiModel and converter types are not part of the input and entity classes must carry no attributes. Collection initialisation was moved from the constructors to property initialisers; non-nullable reference properties are initialised with null! to avoid nullable warnings.",
    "Joins between entities are written as HQL entity joins ('inner join Entity alias with ...', supported since NHibernate 5.1) on the scalar foreign-key properties, which reproduces the INNER JOINs of the source, including duplicate rows (for example a track that appears on several lines of one invoice).",
    "Queries the source executes with QueryFirstOrDefault (all GetById methods, EmployeeRepository.GetReportsTo) are translated as the SQL statement itself, without SetMaxResults(1): the returned IQuery yields every row the statement yields, and taking the first row is left to the caller as in Dapper. For EmployeeRepository.GetReportsTo this can be several rows.",
    "TrackRepository.GetByArtistId is translated as written: the source SQL joins Album and filters on A.Id (the album id), not on the artist id; this behaviour is kept.",
    "InvoiceRepository.GetByEmployeeId only throws NotImplementedException and contains no query, so no query file was produced for it.",
    "'Select *' queries are translated as selections of the whole entity; columns of the tables that have no property in the entity classes (if any exist) are not read, as Dapper would discard them as well.",
    "No ORDER BY is added because the source has none; row order is whatever SQL Server returns.",
    "All classes and query classes are placed in the namespace Chinook.Domain.Entities (the namespace of the input entities); the mapping document has no assembly attribute and writes {{schema}} as the schema attribute of every class."
  ]
}
```