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
    <many-to-one name="Artist" class="Artist" column="ArtistId" insert="false" update="false" />
    <set name="Tracks" inverse="true">
      <key column="AlbumId" />
      <one-to-many class="Track" />
    </set>
  </class>
  <class name="Artist" table="Artist" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="120" />
    <set name="Albums" inverse="true">
      <key column="ArtistId" />
      <one-to-many class="Album" />
    </set>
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
    <many-to-one name="SupportRep" class="Employee" column="SupportRepId" insert="false" update="false" />
    <set name="Invoices" inverse="true">
      <key column="CustomerId" />
      <one-to-many class="Invoice" />
    </set>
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
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="120" />
    <set name="Tracks" inverse="true">
      <key column="GenreId" />
      <one-to-many class="Track" />
    </set>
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
    <many-to-one name="Customer" class="Customer" column="CustomerId" insert="false" update="false" />
    <set name="InvoiceLines" inverse="true">
      <key column="InvoiceId" />
      <one-to-many class="InvoiceLine" />
    </set>
  </class>
  <class name="InvoiceLine" table="InvoiceLine" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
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
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="120" />
    <set name="Tracks" inverse="true">
      <key column="MediaTypeId" />
      <one-to-many class="Track" />
    </set>
  </class>
  <class name="Playlist" table="Playlist" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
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

FILE: AlbumRepositoryGetAllQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumRepositoryGetAllQuery
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery("from Album a");
    }
}
```

FILE: AlbumRepositoryGetAll.hql | HqlQuery
```hql
from Album a
```

FILE: AlbumRepositoryGetByIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumRepositoryGetByIdQuery
{
    public static IQuery GetById(ISession session, int? id)
    {
        return session.CreateQuery("from Album a where a.Id = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: AlbumRepositoryGetById.hql | HqlQuery
```hql
from Album a where a.Id = :id
```

FILE: AlbumRepositoryGetByArtistIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumRepositoryGetByArtistIdQuery
{
    public static IQuery GetByArtistId(ISession session, int id)
    {
        return session.CreateQuery("from Album a where a.ArtistId = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: AlbumRepositoryGetByArtistId.hql | HqlQuery
```hql
from Album a where a.ArtistId = :id
```

FILE: ArtistRepositoryGetAllQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class ArtistRepositoryGetAllQuery
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery("from Artist a");
    }
}
```

FILE: ArtistRepositoryGetAll.hql | HqlQuery
```hql
from Artist a
```

FILE: ArtistRepositoryGetByIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class ArtistRepositoryGetByIdQuery
{
    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery("from Artist a where a.Id = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: ArtistRepositoryGetById.hql | HqlQuery
```hql
from Artist a where a.Id = :id
```

FILE: CustomerRepositoryGetAllQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerRepositoryGetAllQuery
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery("from Customer c");
    }
}
```

FILE: CustomerRepositoryGetAll.hql | HqlQuery
```hql
from Customer c
```

FILE: CustomerRepositoryGetByIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerRepositoryGetByIdQuery
{
    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery("from Customer c where c.Id = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: CustomerRepositoryGetById.hql | HqlQuery
```hql
from Customer c where c.Id = :id
```

FILE: CustomerRepositoryGetBySupportRepIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerRepositoryGetBySupportRepIdQuery
{
    public static IQuery GetBySupportRepId(ISession session, int id)
    {
        return session.CreateQuery("from Customer a where a.SupportRepId = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: CustomerRepositoryGetBySupportRepId.hql | HqlQuery
```hql
from Customer a where a.SupportRepId = :id
```

FILE: EmployeeRepositoryGetAllQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetAllQuery
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery("from Employee e");
    }
}
```

FILE: EmployeeRepositoryGetAll.hql | HqlQuery
```hql
from Employee e
```

FILE: EmployeeRepositoryGetByIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetByIdQuery
{
    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery("from Employee e where e.Id = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: EmployeeRepositoryGetById.hql | HqlQuery
```hql
from Employee e where e.Id = :id
```

FILE: EmployeeRepositoryGetReportsToQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetReportsToQuery
{
    public static IQuery GetReportsTo(ISession session, int id)
    {
        return session.CreateQuery("from Employee e where e.Id = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: EmployeeRepositoryGetReportsTo.hql | HqlQuery
```hql
from Employee e where e.Id = :id
```

FILE: EmployeeRepositoryGetDirectReportsQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetDirectReportsQuery
{
    public static IQuery GetDirectReports(ISession session, int id)
    {
        return session.CreateQuery("from Employee e where e.ReportsTo = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: EmployeeRepositoryGetDirectReports.hql | HqlQuery
```hql
from Employee e where e.ReportsTo = :id
```

FILE: GenreRepositoryGetAllQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class GenreRepositoryGetAllQuery
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery("from Genre g");
    }
}
```

FILE: GenreRepositoryGetAll.hql | HqlQuery
```hql
from Genre g
```

FILE: GenreRepositoryGetByIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class GenreRepositoryGetByIdQuery
{
    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery("from Genre g where g.Id = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: GenreRepositoryGetById.hql | HqlQuery
```hql
from Genre g where g.Id = :id
```

FILE: InvoiceLineRepositoryGetAllQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetAllQuery
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery("from InvoiceLine a");
    }
}
```

FILE: InvoiceLineRepositoryGetAll.hql | HqlQuery
```hql
from InvoiceLine a
```

FILE: InvoiceLineRepositoryGetByIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetByIdQuery
{
    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery("from InvoiceLine a where a.Id = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: InvoiceLineRepositoryGetById.hql | HqlQuery
```hql
from InvoiceLine a where a.Id = :id
```

FILE: InvoiceLineRepositoryGetByInvoiceIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetByInvoiceIdQuery
{
    public static IQuery GetByInvoiceId(ISession session, int id)
    {
        return session.CreateQuery("from InvoiceLine a where a.InvoiceId = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: InvoiceLineRepositoryGetByInvoiceId.hql | HqlQuery
```hql
from InvoiceLine a where a.InvoiceId = :id
```

FILE: InvoiceLineRepositoryGetByTrackIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetByTrackIdQuery
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        return session.CreateQuery("from InvoiceLine a where a.TrackId = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: InvoiceLineRepositoryGetByTrackId.hql | HqlQuery
```hql
from InvoiceLine a where a.TrackId = :id
```

FILE: InvoiceRepositoryGetAllQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetAllQuery
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery("from Invoice i");
    }
}
```

FILE: InvoiceRepositoryGetAll.hql | HqlQuery
```hql
from Invoice i
```

FILE: InvoiceRepositoryGetByIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetByIdQuery
{
    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery("from Invoice i where i.Id = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: InvoiceRepositoryGetById.hql | HqlQuery
```hql
from Invoice i where i.Id = :id
```

FILE: InvoiceRepositoryGetByEmployeeIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetByEmployeeIdQuery
{
    // The source query compares with the constant 5 and never reads its parameter id.
    public static IQuery GetByEmployeeId(ISession session, int id)
    {
        return session.CreateQuery(
            "from Invoice i where exists (select c.Id from Customer c where c.Id = i.CustomerId and c.SupportRepId = 5)");
    }
}
```

FILE: InvoiceRepositoryGetByEmployeeId.hql | HqlQuery
```hql
from Invoice i where exists (select c.Id from Customer c where c.Id = i.CustomerId and c.SupportRepId = 5)
```

FILE: InvoiceRepositoryGetByCustomerIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetByCustomerIdQuery
{
    public static IQuery GetByCustomerId(ISession session, int id)
    {
        return session.CreateQuery("from Invoice i where i.CustomerId = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: InvoiceRepositoryGetByCustomerId.hql | HqlQuery
```hql
from Invoice i where i.CustomerId = :id
```

FILE: MediaTypeRepositoryGetAllQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepositoryGetAllQuery
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery("from MediaType m");
    }
}
```

FILE: MediaTypeRepositoryGetAll.hql | HqlQuery
```hql
from MediaType m
```

FILE: MediaTypeRepositoryGetByIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepositoryGetByIdQuery
{
    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery("from MediaType m where m.Id = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: MediaTypeRepositoryGetById.hql | HqlQuery
```hql
from MediaType m where m.Id = :id
```

FILE: PlaylistRepositoryGetAllQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetAllQuery
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery("from Playlist c");
    }
}
```

FILE: PlaylistRepositoryGetAll.hql | HqlQuery
```hql
from Playlist c
```

FILE: PlaylistRepositoryGetByIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetByIdQuery
{
    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery("from Playlist c where c.Id = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: PlaylistRepositoryGetById.hql | HqlQuery
```hql
from Playlist c where c.Id = :id
```

FILE: PlaylistRepositoryGetByTrackIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetByTrackIdQuery
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        return session.CreateQuery(
            "from Playlist c where exists (select o.TrackId from PlaylistTrack o where o.PlaylistId = c.Id and o.TrackId = :id)")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: PlaylistRepositoryGetByTrackId.hql | HqlQuery
```hql
from Playlist c where exists (select o.TrackId from PlaylistTrack o where o.PlaylistId = c.Id and o.TrackId = :id)
```

FILE: TrackRepositoryGetAllQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetAllQuery
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery("from Track t");
    }
}
```

FILE: TrackRepositoryGetAll.hql | HqlQuery
```hql
from Track t
```

FILE: TrackRepositoryGetByIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByIdQuery
{
    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery("from Track t where t.Id = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: TrackRepositoryGetById.hql | HqlQuery
```hql
from Track t where t.Id = :id
```

FILE: TrackRepositoryGetByAlbumIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByAlbumIdQuery
{
    public static IQuery GetByAlbumId(ISession session, int id)
    {
        return session.CreateQuery("from Track a where a.AlbumId = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: TrackRepositoryGetByAlbumId.hql | HqlQuery
```hql
from Track a where a.AlbumId = :id
```

FILE: TrackRepositoryGetByGenreIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByGenreIdQuery
{
    public static IQuery GetByGenreId(ISession session, int id)
    {
        return session.CreateQuery("from Track a where a.GenreId = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: TrackRepositoryGetByGenreId.hql | HqlQuery
```hql
from Track a where a.GenreId = :id
```

FILE: TrackRepositoryGetByMediaTypeIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByMediaTypeIdQuery
{
    public static IQuery GetByMediaTypeId(ISession session, int id)
    {
        return session.CreateQuery("from Track a where a.MediaTypeId = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: TrackRepositoryGetByMediaTypeId.hql | HqlQuery
```hql
from Track a where a.MediaTypeId = :id
```

FILE: TrackRepositoryGetByPlaylistIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByPlaylistIdQuery
{
    public static IQuery GetByPlaylistId(ISession session, int id)
    {
        return session.CreateQuery(
            "from Track t where exists (select p.TrackId from PlaylistTrack p where p.TrackId = t.Id and p.PlaylistId = :id)")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: TrackRepositoryGetByPlaylistId.hql | HqlQuery
```hql
from Track t where exists (select p.TrackId from PlaylistTrack p where p.TrackId = t.Id and p.PlaylistId = :id)
```

FILE: TrackRepositoryGetByArtistIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByArtistIdQuery
{
    // The source query compares with the constant 5 and never reads its parameter id.
    public static IQuery GetByArtistId(ISession session, int id)
    {
        return session.CreateQuery(
            "from Track t where exists (select a.Id from Album a where a.Id = t.AlbumId and a.ArtistId = 5)");
    }
}
```

FILE: TrackRepositoryGetByArtistId.hql | HqlQuery
```hql
from Track t where exists (select a.Id from Album a where a.Id = t.AlbumId and a.ArtistId = 5)
```

FILE: TrackRepositoryGetByInvoiceIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByInvoiceIdQuery
{
    public static IQuery GetByInvoiceId(ISession session, int id)
    {
        return session.CreateQuery(
            "from Track c where exists (select o.Id from InvoiceLine o where o.TrackId = c.Id and o.InvoiceId = :id)")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: TrackRepositoryGetByInvoiceId.hql | HqlQuery
```hql
from Track c where exists (select o.Id from InvoiceLine o where o.TrackId = c.Id and o.InvoiceId = :id)
```

REPORT:

```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's e-mail address as account context; it was ignored.",
    "The interface supplied environment details (working directory, platform, shell, operating system, current date) and general agent instructions, including a note on time estimates; none of it was used for the translation."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation was written from knowledge of both frameworks only.",
    "IConvertModel and the *ApiModel classes are not part of the input and the caller's assembly references only NHibernate, so the interface and the methods Convert and ConvertAsync were left out of the entity classes. They touch no table.",
    "ChinookContext became the mapping document. The repository classes, their interfaces and Dispose were dropped; each repository method became one query class.",
    "Several repositories have methods of the same name (GetAll, GetById, GetByTrackId, GetByArtistId, GetByInvoiceId). The method names are kept, and the class and file names carry the repository name as a prefix, for example AlbumRepositoryGetAllQuery.GetAll with AlbumRepositoryGetAll.hql.",
    "All query classes stand in the namespace of the entity classes, Chinook.Domain.Entities, instead of Chinook.DataEFCore.Repositories.",
    "InvoiceRepository.GetByEmployeeId and TrackRepository.GetByArtistId compare with the constant 5 and ignore their parameter id. This looks like a defect of the source, but it was preserved so that the same rows are returned; the parameter stays in the signature and is not bound, because the HQL has no such parameter.",
    "FindAsync(id) was translated as an HQL query on the primary key that returns zero or one row. For AlbumRepository.GetById a null id is bound as an Int32 null and yields no row, as FindAsync yields null.",
    "The methods return an unexecuted IQuery, so the asynchronous execution of the source is left to the caller. AsNoTrackingWithIdentityResolution has no counterpart in the queries; the entities are tracked by the session, which does not change the rows.",
    "The foreign key columns are mapped twice: as writable scalar properties, and as many-to-one associations with insert=false and update=false. The collections are inverse sets.",
    "The associations use NHibernate's default lazy loading. In the source, which shows no lazy-loading configuration, navigations that are not loaded stay null or empty; here they are proxies or lazy collections. The columns of the rows are the same.",
    "The key generator is 'assigned', because the Id columns of the given tables are not IDENTITY columns, although EF Core would by convention treat an int key as generated on insert.",
    "Index names, constraint names, delete behaviours and the collation annotation of the EF Core model were left out, because the tables already exist and no schema is generated.",
    "PlaylistTrack carries [Serializable] and overrides Equals and GetHashCode, since it serves as its own composite identifier in NHibernate.",
    "The Any() subqueries were written as HQL exists subqueries over the child entity with an explicit correlation, including those the source writes over a collection navigation."
  ]
}
```