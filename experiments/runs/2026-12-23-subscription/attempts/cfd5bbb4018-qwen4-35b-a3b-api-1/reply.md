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

[Serializable]
public class PlaylistTrack
{
    public virtual int PlaylistId { get; set; }
    public virtual int TrackId { get; set; }
    public virtual Playlist Playlist { get; set; }
    public virtual Track Track { get; set; }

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

        return Equals(PlaylistId, other.PlaylistId)
            && Equals(TrackId, other.TrackId);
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Chinook.Domain.Entities">
  <class name="Album" table="Album" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Title" column="Title" type="String" length="160" not-null="true" />
    <property name="ArtistId" column="ArtistId" type="Int32" not-null="true" />
  </class>
  <class name="Artist" table="Artist" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="120" />
  </class>
  <class name="Customer" table="Customer" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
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
  </class>
  <class name="Employee" table="Employee" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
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
  </class>
  <class name="Genre" table="Genre" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="120" />
  </class>
  <class name="Invoice" table="Invoice" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="CustomerId" column="CustomerId" type="Int32" not-null="true" />
    <property name="InvoiceDate" column="InvoiceDate" type="DateTime" not-null="true" />
    <property name="BillingAddress" column="BillingAddress" type="String" length="70" />
    <property name="BillingCity" column="BillingCity" type="String" length="40" />
    <property name="BillingState" column="BillingState" type="String" length="40" />
    <property name="BillingCountry" column="BillingCountry" type="String" length="40" />
    <property name="BillingPostalCode" column="BillingPostalCode" type="String" length="10" />
    <property name="Total" column="Total" type="Decimal" precision="10" scale="2" not-null="true" />
  </class>
  <class name="InvoiceLine" table="InvoiceLine" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="InvoiceId" column="InvoiceId" type="Int32" not-null="true" />
    <property name="TrackId" column="TrackId" type="Int32" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" precision="10" scale="2" not-null="true" />
    <property name="Quantity" column="Quantity" type="Int32" not-null="true" />
  </class>
  <class name="MediaType" table="MediaType" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="120" />
  </class>
  <class name="Playlist" table="Playlist" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="120" />
  </class>
  <class name="PlaylistTrack" table="PlaylistTrack" schema="{{schema}}">
    <composite-id>
      <key-property name="PlaylistId" column="PlaylistId" type="Int32" />
      <key-property name="TrackId" column="TrackId" type="Int32" />
    </composite-id>
  </class>
  <class name="Track" table="Track" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="200" not-null="true" />
    <property name="AlbumId" column="AlbumId" type="Int32" />
    <property name="MediaTypeId" column="MediaTypeId" type="Int32" not-null="true" />
    <property name="GenreId" column="GenreId" type="Int32" />
    <property name="Composer" column="Composer" type="String" length="220" />
    <property name="Milliseconds" column="Milliseconds" type="Int32" not-null="true" />
    <property name="Bytes" column="Bytes" type="Int32" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" precision="10" scale="2" not-null="true" />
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
        return session.CreateQuery(
            "from Album a");
    }
}
```

FILE: AlbumRepositoryGetAll.hql | HqlQuery
```hql
from Album a
```

FILE: AlbumRepositoryGetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class AlbumRepositoryGetById
{
    public static IQueryable<Album> GetById(ISession session, int? id)
    {
        return session.Query<Album>().Where(a => a.Id == id);
    }
}
```

FILE: AlbumRepositoryGetByArtistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumRepositoryGetByArtistId
{
    public static IQuery GetByArtistId(ISession session, int id)
    {
        return session.CreateQuery(
            "from Album a where a.ArtistId = :id")
            .SetInt32("id", id);
    }
}
```

FILE: AlbumRepositoryGetByArtistId.hql | HqlQuery
```hql
from Album a where a.ArtistId = :id
```

FILE: ArtistRepositoryGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class ArtistRepositoryGetAll
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery(
            "from Artist a");
    }
}
```

FILE: ArtistRepositoryGetAll.hql | HqlQuery
```hql
from Artist a
```

FILE: ArtistRepositoryGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class ArtistRepositoryGetById
{
    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery(
            "from Artist a where a.Id = :id")
            .SetInt32("id", id);
    }
}
```

FILE: ArtistRepositoryGetById.hql | HqlQuery
```hql
from Artist a where a.Id = :id
```

FILE: CustomerRepositoryGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerRepositoryGetAll
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery(
            "from Customer c");
    }
}
```

FILE: CustomerRepositoryGetAll.hql | HqlQuery
```hql
from Customer c
```

FILE: CustomerRepositoryGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerRepositoryGetById
{
    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery(
            "from Customer c where c.Id = :id")
            .SetInt32("id", id);
    }
}
```

FILE: CustomerRepositoryGetById.hql | HqlQuery
```hql
from Customer c where c.Id = :id
```

FILE: CustomerRepositoryGetBySupportRepId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerRepositoryGetBySupportRepId
{
    public static IQuery GetBySupportRepId(ISession session, int id)
    {
        return session.CreateQuery(
            "from Customer c where c.SupportRepId = :id")
            .SetInt32("id", id);
    }
}
```

FILE: CustomerRepositoryGetBySupportRepId.hql | HqlQuery
```hql
from Customer c where c.SupportRepId = :id
```

FILE: EmployeeRepositoryGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetAll
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery(
            "from Employee e");
    }
}
```

FILE: EmployeeRepositoryGetAll.hql | HqlQuery
```hql
from Employee e
```

FILE: EmployeeRepositoryGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetById
{
    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery(
            "from Employee e where e.Id = :id")
            .SetInt32("id", id);
    }
}
```

FILE: EmployeeRepositoryGetById.hql | HqlQuery
```hql
from Employee e where e.Id = :id
```

FILE: EmployeeRepositoryGetReportsTo.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetReportsTo
{
    public static IQuery GetReportsTo(ISession session, int id)
    {
        return session.CreateQuery(
            "from Employee e where e.Id = :id")
            .SetInt32("id", id);
    }
}
```

FILE: EmployeeRepositoryGetReportsTo.hql | HqlQuery
```hql
from Employee e where e.Id = :id
```

FILE: EmployeeRepositoryGetDirectReports.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetDirectReports
{
    public static IQuery GetDirectReports(ISession session, int id)
    {
        return session.CreateQuery(
            "from Employee e where e.ReportsTo = :id")
            .SetInt32("id", id);
    }
}
```

FILE: EmployeeRepositoryGetDirectReports.hql | HqlQuery
```hql
from Employee e where e.ReportsTo = :id
```

FILE: GenreRepositoryGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class GenreRepositoryGetAll
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery(
            "from Genre g");
    }
}
```

FILE: GenreRepositoryGetAll.hql | HqlQuery
```hql
from Genre g
```

FILE: GenreRepositoryGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class GenreRepositoryGetById
{
    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery(
            "from Genre g where g.Id = :id")
            .SetInt32("id", id);
    }
}
```

FILE: GenreRepositoryGetById.hql | HqlQuery
```hql
from Genre g where g.Id = :id
```

FILE: InvoiceRepositoryGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetAll
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery(
            "from Invoice i");
    }
}
```

FILE: InvoiceRepositoryGetAll.hql | HqlQuery
```hql
from Invoice i
```

FILE: InvoiceRepositoryGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetById
{
    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery(
            "from Invoice i where i.Id = :id")
            .SetInt32("id", id);
    }
}
```

FILE: InvoiceRepositoryGetById.hql | HqlQuery
```hql
from Invoice i where i.Id = :id
```

FILE: InvoiceRepositoryGetByEmployeeId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetByEmployeeId
{
    // The source query declares id but does not use it: it always filters on SupportRepId = 5.
    public static IQuery GetByEmployeeId(ISession session, int id)
    {
        return session.CreateQuery(
            "from Invoice i where i.CustomerId in (select c.Id from Customer c where c.SupportRepId = 5)");
    }
}
```

FILE: InvoiceRepositoryGetByEmployeeId.hql | HqlQuery
```hql
from Invoice i where i.CustomerId in (select c.Id from Customer c where c.SupportRepId = 5)
```

FILE: InvoiceRepositoryGetByCustomerId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetByCustomerId
{
    public static IQuery GetByCustomerId(ISession session, int id)
    {
        return session.CreateQuery(
            "from Invoice i where i.CustomerId = :id")
            .SetInt32("id", id);
    }
}
```

FILE: InvoiceRepositoryGetByCustomerId.hql | HqlQuery
```hql
from Invoice i where i.CustomerId = :id
```

FILE: InvoiceLineRepositoryGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetAll
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery(
            "from InvoiceLine il");
    }
}
```

FILE: InvoiceLineRepositoryGetAll.hql | HqlQuery
```hql
from InvoiceLine il
```

FILE: InvoiceLineRepositoryGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetById
{
    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery(
            "from InvoiceLine il where il.Id = :id")
            .SetInt32("id", id);
    }
}
```

FILE: InvoiceLineRepositoryGetById.hql | HqlQuery
```hql
from InvoiceLine il where il.Id = :id
```

FILE: InvoiceLineRepositoryGetByInvoiceId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetByInvoiceId
{
    public static IQuery GetByInvoiceId(ISession session, int id)
    {
        return session.CreateQuery(
            "from InvoiceLine il where il.InvoiceId = :id")
            .SetInt32("id", id);
    }
}
```

FILE: InvoiceLineRepositoryGetByInvoiceId.hql | HqlQuery
```hql
from InvoiceLine il where il.InvoiceId = :id
```

FILE: InvoiceLineRepositoryGetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetByTrackId
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        return session.CreateQuery(
            "from InvoiceLine il where il.TrackId = :id")
            .SetInt32("id", id);
    }
}
```

FILE: InvoiceLineRepositoryGetByTrackId.hql | HqlQuery
```hql
from InvoiceLine il where il.TrackId = :id
```

FILE: MediaTypeRepositoryGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepositoryGetAll
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery(
            "from MediaType m");
    }
}
```

FILE: MediaTypeRepositoryGetAll.hql | HqlQuery
```hql
from MediaType m
```

FILE: MediaTypeRepositoryGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepositoryGetById
{
    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery(
            "from MediaType m where m.Id = :id")
            .SetInt32("id", id);
    }
}
```

FILE: MediaTypeRepositoryGetById.hql | HqlQuery
```hql
from MediaType m where m.Id = :id
```

FILE: PlaylistRepositoryGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetAll
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery(
            "from Playlist p");
    }
}
```

FILE: PlaylistRepositoryGetAll.hql | HqlQuery
```hql
from Playlist p
```

FILE: PlaylistRepositoryGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetById
{
    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery(
            "from Playlist p where p.Id = :id")
            .SetInt32("id", id);
    }
}
```

FILE: PlaylistRepositoryGetById.hql | HqlQuery
```hql
from Playlist p where p.Id = :id
```

FILE: PlaylistRepositoryGetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetByTrackId
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        return session.CreateQuery(
            "from Playlist p where p.Id in (select pt.PlaylistId from PlaylistTrack pt where pt.TrackId = :id)")
            .SetInt32("id", id);
    }
}
```

FILE: PlaylistRepositoryGetByTrackId.hql | HqlQuery
```hql
from Playlist p where p.Id in (select pt.PlaylistId from PlaylistTrack pt where pt.TrackId = :id)
```

FILE: TrackRepositoryGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetAll
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery(
            "from Track t");
    }
}
```

FILE: TrackRepositoryGetAll.hql | HqlQuery
```hql
from Track t
```

FILE: TrackRepositoryGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetById
{
    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery(
            "from Track t where t.Id = :id")
            .SetInt32("id", id);
    }
}
```

FILE: TrackRepositoryGetById.hql | HqlQuery
```hql
from Track t where t.Id = :id
```

FILE: TrackRepositoryGetByAlbumId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByAlbumId
{
    public static IQuery GetByAlbumId(ISession session, int id)
    {
        return session.CreateQuery(
            "from Track t where t.AlbumId = :id")
            .SetInt32("id", id);
    }
}
```

FILE: TrackRepositoryGetByAlbumId.hql | HqlQuery
```hql
from Track t where t.AlbumId = :id
```

FILE: TrackRepositoryGetByGenreId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByGenreId
{
    public static IQuery GetByGenreId(ISession session, int id)
    {
        return session.CreateQuery(
            "from Track t where t.GenreId = :id")
            .SetInt32("id", id);
    }
}
```

FILE: TrackRepositoryGetByGenreId.hql | HqlQuery
```hql
from Track t where t.GenreId = :id
```

FILE: TrackRepositoryGetByMediaTypeId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByMediaTypeId
{
    public static IQuery GetByMediaTypeId(ISession session, int id)
    {
        return session.CreateQuery(
            "from Track t where t.MediaTypeId = :id")
            .SetInt32("id", id);
    }
}
```

FILE: TrackRepositoryGetByMediaTypeId.hql | HqlQuery
```hql
from Track t where t.MediaTypeId = :id
```

FILE: TrackRepositoryGetByPlaylistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByPlaylistId
{
    public static IQuery GetByPlaylistId(ISession session, int id)
    {
        return session.CreateQuery(
            "from Track t where t.Id in (select pt.TrackId from PlaylistTrack pt where pt.PlaylistId = :id)")
            .SetInt32("id", id);
    }
}
```

FILE: TrackRepositoryGetByPlaylistId.hql | HqlQuery
```hql
from Track t where t.Id in (select pt.TrackId from PlaylistTrack pt where pt.PlaylistId = :id)
```

FILE: TrackRepositoryGetByArtistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByArtistId
{
    // The source query declares id but does not use it: it always filters on ArtistId = 5.
    public static IQuery GetByArtistId(ISession session, int id)
    {
        return session.CreateQuery(
            "from Track t where t.AlbumId in (select a.Id from Album a where a.ArtistId = 5)");
    }
}
```

FILE: TrackRepositoryGetByArtistId.hql | HqlQuery
```hql
from Track t where t.AlbumId in (select a.Id from Album a where a.ArtistId = 5)
```

FILE: TrackRepositoryGetByInvoiceId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByInvoiceId
{
    public static IQuery GetByInvoiceId(ISession session, int id)
    {
        return session.CreateQuery(
            "from Track t where t.Id in (select il.TrackId from InvoiceLine il where il.InvoiceId = :id)")
            .SetInt32("id", id);
    }
}
```

FILE: TrackRepositoryGetByInvoiceId.hql | HqlQuery
```hql
from Track t where t.Id in (select il.TrackId from InvoiceLine il where il.InvoiceId = :id)
```

REPORT:

```json
{
  "model": "Qwen3-Max (Qwen)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ChinookContext.cs has no NHibernate counterpart in the allowed roles (no session factory, no configuration may be produced); its table names, column types, lengths, nullability, keys and indexes are translated into the single mapping document Chinook.hbm.xml. Indexes (IPK_*, IFK_*) carry no read-semantics and are dropped.",
    "Every input entity implemented IConvertModel<TSource,TApiModel> with Convert()/ConvertAsync(); the ApiModel and converter types are not part of the input and are not referenced anywhere else, so those interface members were dropped. All class, property, query and parameter names of the input are otherwise unchanged.",
    "The entity navigation properties (Artist, Tracks, SupportRep, Invoices, ReportsToNavigation, Customers, InverseReportsToNavigation, Invoice, Track, Album, Genre, MediaType, InvoiceLines, PlaylistTracks, Playlist) are kept on the classes but left unmapped. Each one shares its column with the scalar foreign-key property that the source queries filter on (ArtistId, SupportRepId, ReportsTo, CustomerId, InvoiceId, TrackId, AlbumId, GenreId, MediaTypeId, PlaylistId); mapping the column twice in one class is the classic cause of a mapping failure, and no query in the input reads through a navigation, so only the scalar columns are mapped. The result rows of every query are unaffected.",
    "The answer form requires one class and one method per query file, but the input holds 9 repositories whose methods are named alike (GetAll, GetById, ...), and all query classes share the namespace of the entities, so names would collide in one assembly. Each query class is therefore named <Repository><Method> (e.g. AlbumRepositoryGetAll) and its HQL file <Repository><Method>.hql; the method names, their parameters and their meaning are exactly those of the source.",
    "EmployeeRepository.GetReportsTo(id) is a duplicate of GetById(id) in the source (both call FindAsync(id)); it is translated the same way and kept as its own query.",
    "EF's FindAsync(id) consults the change tracker first; since every query runs in its own session it degenerates to a primary-key lookup, so it is translated as 'from X x where x.Id = :id'.",
    "AlbumRepository.GetById takes int? id. It is written with the NHibernate LINQ provider (role CSharpLinqQuery, hence no .hql file) because IQuery offers no setter I can rely on for a nullable Int32. EF's FindAsync(null) returns null without hitting the database; the LINQ query compares the key to a null parameter and returns no rows, which is the same observable result.",
    "InvoiceRepository.GetByEmployeeId(id) and TrackRepository.GetByArtistId(id) take an id that their source query never uses (both hardcode 5). The parameter is kept with its source name and the hardcoded 5 is kept, so the same rows come back.",
    "The sub-queries written as 'in (select ...)' replace EF's 'Any(...)' / 'EXISTS' forms. Because PlaylistTrack has (PlaylistId, TrackId) as its key, the IN form cannot duplicate rows, so the row sets are identical.",
    "Identifiers use <generator class=\"assigned\" /> because no table has an IDENTITY column (EF also found no store-generated values). PlaylistTrack uses a composite-id, so its class carries [Serializable] and Equals/GetHashCode over the key.",
    "AsNoTrackingWithIdentityResolution has no NHibernate equivalent that changes the returned rows; the queries return mapped instances in an identity-mapped session. Nothing is written, so flush mode Auto never emits SQL.",
    "No ORDER BY was added: the source queries issued none, so row order is whatever SQL Server returns.",
    "String properties are mapped as type=\"String\" (NVARCHAR) with the lengths from OnModelCreating; numeric(10,2) columns as type=\"Decimal\" with precision 10 and scale 2; datetime columns as type=\"DateTime\".",
    "Non-nullable reference-typed properties are declared exactly as in the input, which under nullable reference types produces compiler warnings only, not errors."
  ]
}
```