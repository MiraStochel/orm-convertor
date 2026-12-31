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
namespace Chinook.Domain.Entities;

public class PlaylistTrack
{
    public virtual int PlaylistId { get; set; }
    public virtual int TrackId { get; set; }
    public virtual Playlist Playlist { get; set; } = null!;
    public virtual Track Track { get; set; } = null!;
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

FILE: Mappings.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Chinook.Domain.Entities.Album" table="Album" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Title" column="Title" type="String" length="160" not-null="true" />
    <property name="ArtistId" column="ArtistId" type="Int32" not-null="true" />
    <many-to-one name="Artist" class="Chinook.Domain.Entities.Artist" column="ArtistId" insert="false" update="false" />
    <bag name="Tracks" inverse="true">
      <key column="AlbumId" />
      <one-to-many class="Chinook.Domain.Entities.Track" />
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.Artist" table="Artist" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="120" />
    <bag name="Albums" inverse="true">
      <key column="ArtistId" />
      <one-to-many class="Chinook.Domain.Entities.Album" />
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.Customer" table="Customer" schema="{{schema}}">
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
    <many-to-one name="SupportRep" class="Chinook.Domain.Entities.Employee" column="SupportRepId" insert="false" update="false" />
    <bag name="Invoices" inverse="true">
      <key column="CustomerId" />
      <one-to-many class="Chinook.Domain.Entities.Invoice" />
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.Employee" table="Employee" schema="{{schema}}">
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
    <many-to-one name="ReportsToNavigation" class="Chinook.Domain.Entities.Employee" column="ReportsTo" insert="false" update="false" />
    <bag name="Customers" inverse="true">
      <key column="SupportRepId" />
      <one-to-many class="Chinook.Domain.Entities.Customer" />
    </bag>
    <bag name="InverseReportsToNavigation" inverse="true">
      <key column="ReportsTo" />
      <one-to-many class="Chinook.Domain.Entities.Employee" />
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.Genre" table="Genre" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="120" />
    <bag name="Tracks" inverse="true">
      <key column="GenreId" />
      <one-to-many class="Chinook.Domain.Entities.Track" />
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.Invoice" table="Invoice" schema="{{schema}}">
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
    <many-to-one name="Customer" class="Chinook.Domain.Entities.Customer" column="CustomerId" insert="false" update="false" />
    <bag name="InvoiceLines" inverse="true">
      <key column="InvoiceId" />
      <one-to-many class="Chinook.Domain.Entities.InvoiceLine" />
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.InvoiceLine" table="InvoiceLine" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="InvoiceId" column="InvoiceId" type="Int32" not-null="true" />
    <property name="TrackId" column="TrackId" type="Int32" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" precision="10" scale="2" not-null="true" />
    <property name="Quantity" column="Quantity" type="Int32" not-null="true" />
    <many-to-one name="Invoice" class="Chinook.Domain.Entities.Invoice" column="InvoiceId" insert="false" update="false" />
    <many-to-one name="Track" class="Chinook.Domain.Entities.Track" column="TrackId" insert="false" update="false" />
  </class>

  <class name="Chinook.Domain.Entities.MediaType" table="MediaType" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="120" />
    <bag name="Tracks" inverse="true">
      <key column="MediaTypeId" />
      <one-to-many class="Chinook.Domain.Entities.Track" />
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.Playlist" table="Playlist" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="120" />
    <bag name="PlaylistTracks" inverse="true">
      <key column="PlaylistId" />
      <one-to-many class="Chinook.Domain.Entities.PlaylistTrack" />
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.PlaylistTrack" table="PlaylistTrack" schema="{{schema}}">
    <composite-id>
      <key-property name="PlaylistId" column="PlaylistId" type="Int32" />
      <key-property name="TrackId" column="TrackId" type="Int32" />
    </composite-id>
    <many-to-one name="Playlist" class="Chinook.Domain.Entities.Playlist" column="PlaylistId" insert="false" update="false" />
    <many-to-one name="Track" class="Chinook.Domain.Entities.Track" column="TrackId" insert="false" update="false" />
  </class>

  <class name="Chinook.Domain.Entities.Track" table="Track" schema="{{schema}}">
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
    <many-to-one name="Album" class="Chinook.Domain.Entities.Album" column="AlbumId" insert="false" update="false" />
    <many-to-one name="Genre" class="Chinook.Domain.Entities.Genre" column="GenreId" insert="false" update="false" />
    <many-to-one name="MediaType" class="Chinook.Domain.Entities.MediaType" column="MediaTypeId" insert="false" update="false" />
    <bag name="InvoiceLines" inverse="true">
      <key column="TrackId" />
      <one-to-many class="Chinook.Domain.Entities.InvoiceLine" />
    </bag>
    <bag name="PlaylistTracks" inverse="true">
      <key column="TrackId" />
      <one-to-many class="Chinook.Domain.Entities.PlaylistTrack" />
    </bag>
  </class>
</hibernate-mapping>
```

FILE: AlbumRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumRepositoryGetAll
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery("from Album");
    }
}
```

FILE: AlbumRepository_GetAll.hql | HqlQuery
```hql
from Album
```

FILE: AlbumRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumRepositoryGetById
{
    public static IQuery GetById(ISession session, int? id)
    {
        var query = session.CreateQuery("from Album a where a.Id = :id");
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: AlbumRepository_GetById.hql | HqlQuery
```hql
from Album a where a.Id = :id
```

FILE: AlbumRepository_GetByArtistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumRepositoryGetByArtistId
{
    public static IQuery GetByArtistId(ISession session, int id)
    {
        var query = session.CreateQuery("from Album a where a.ArtistId = :id");
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: AlbumRepository_GetByArtistId.hql | HqlQuery
```hql
from Album a where a.ArtistId = :id
```

FILE: ArtistRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class ArtistRepositoryGetAll
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery("from Artist");
    }
}
```

FILE: ArtistRepository_GetAll.hql | HqlQuery
```hql
from Artist
```

FILE: ArtistRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class ArtistRepositoryGetById
{
    public static IQuery GetById(ISession session, int id)
    {
        var query = session.CreateQuery("from Artist a where a.Id = :id");
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: ArtistRepository_GetById.hql | HqlQuery
```hql
from Artist a where a.Id = :id
```

FILE: CustomerRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerRepositoryGetAll
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery("from Customer");
    }
}
```

FILE: CustomerRepository_GetAll.hql | HqlQuery
```hql
from Customer
```

FILE: CustomerRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerRepositoryGetById
{
    public static IQuery GetById(ISession session, int id)
    {
        var query = session.CreateQuery("from Customer c where c.Id = :id");
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: CustomerRepository_GetById.hql | HqlQuery
```hql
from Customer c where c.Id = :id
```

FILE: CustomerRepository_GetBySupportRepId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerRepositoryGetBySupportRepId
{
    public static IQuery GetBySupportRepId(ISession session, int id)
    {
        var query = session.CreateQuery("from Customer c where c.SupportRepId = :id");
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: CustomerRepository_GetBySupportRepId.hql | HqlQuery
```hql
from Customer c where c.SupportRepId = :id
```

FILE: EmployeeRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetAll
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery("from Employee");
    }
}
```

FILE: EmployeeRepository_GetAll.hql | HqlQuery
```hql
from Employee
```

FILE: EmployeeRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetById
{
    public static IQuery GetById(ISession session, int id)
    {
        var query = session.CreateQuery("from Employee e where e.Id = :id");
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: EmployeeRepository_GetById.hql | HqlQuery
```hql
from Employee e where e.Id = :id
```

FILE: EmployeeRepository_GetReportsTo.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetReportsTo
{
    public static IQuery GetReportsTo(ISession session, int id)
    {
        var query = session.CreateQuery("from Employee e where e.ReportsTo = :id");
        query.SetParameter("id", id, NHibernateUtil.Int32);
        query.SetMaxResults(1);
        return query;
    }
}
```

FILE: EmployeeRepository_GetReportsTo.hql | HqlQuery
```hql
from Employee e where e.ReportsTo = :id
```

FILE: EmployeeRepository_GetDirectReports.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetDirectReports
{
    public static IQuery GetDirectReports(ISession session, int id)
    {
        var query = session.CreateQuery("from Employee e where e.ReportsTo = :id");
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: EmployeeRepository_GetDirectReports.hql | HqlQuery
```hql
from Employee e where e.ReportsTo = :id
```

FILE: GenreRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class GenreRepositoryGetAll
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery("from Genre");
    }
}
```

FILE: GenreRepository_GetAll.hql | HqlQuery
```hql
from Genre
```

FILE: GenreRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class GenreRepositoryGetById
{
    public static IQuery GetById(ISession session, int id)
    {
        var query = session.CreateQuery("from Genre g where g.Id = :id");
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: GenreRepository_GetById.hql | HqlQuery
```hql
from Genre g where g.Id = :id
```

FILE: InvoiceLineRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetAll
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery("from InvoiceLine");
    }
}
```

FILE: InvoiceLineRepository_GetAll.hql | HqlQuery
```hql
from InvoiceLine
```

FILE: InvoiceLineRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetById
{
    public static IQuery GetById(ISession session, int id)
    {
        var query = session.CreateQuery("from InvoiceLine il where il.Id = :id");
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: InvoiceLineRepository_GetById.hql | HqlQuery
```hql
from InvoiceLine il where il.Id = :id
```

FILE: InvoiceLineRepository_GetByInvoiceId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetByInvoiceId
{
    public static IQuery GetByInvoiceId(ISession session, int id)
    {
        var query = session.CreateQuery("from InvoiceLine il where il.InvoiceId = :id");
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: InvoiceLineRepository_GetByInvoiceId.hql | HqlQuery
```hql
from InvoiceLine il where il.InvoiceId = :id
```

FILE: InvoiceLineRepository_GetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetByTrackId
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        var query = session.CreateQuery("from InvoiceLine il where il.TrackId = :id");
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: InvoiceLineRepository_GetByTrackId.hql | HqlQuery
```hql
from InvoiceLine il where il.TrackId = :id
```

FILE: InvoiceRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetAll
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery("from Invoice");
    }
}
```

FILE: InvoiceRepository_GetAll.hql | HqlQuery
```hql
from Invoice
```

FILE: InvoiceRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetById
{
    public static IQuery GetById(ISession session, int id)
    {
        var query = session.CreateQuery("from Invoice i where i.Id = :id");
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: InvoiceRepository_GetById.hql | HqlQuery
```hql
from Invoice i where i.Id = :id
```

FILE: InvoiceRepository_GetByCustomerId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetByCustomerId
{
    public static IQuery GetByCustomerId(ISession session, int id)
    {
        var query = session.CreateQuery("from Invoice i where i.CustomerId = :id");
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: InvoiceRepository_GetByCustomerId.hql | HqlQuery
```hql
from Invoice i where i.CustomerId = :id
```

FILE: MediaTypeRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepositoryGetAll
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery("from MediaType");
    }
}
```

FILE: MediaTypeRepository_GetAll.hql | HqlQuery
```hql
from MediaType
```

FILE: MediaTypeRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepositoryGetById
{
    public static IQuery GetById(ISession session, int id)
    {
        var query = session.CreateQuery("from MediaType m where m.Id = :id");
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: MediaTypeRepository_GetById.hql | HqlQuery
```hql
from MediaType m where m.Id = :id
```

FILE: PlaylistRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetAll
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery("from Playlist");
    }
}
```

FILE: PlaylistRepository_GetAll.hql | HqlQuery
```hql
from Playlist
```

FILE: PlaylistRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetById
{
    public static IQuery GetById(ISession session, int id)
    {
        var query = session.CreateQuery("from Playlist p where p.Id = :id");
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: PlaylistRepository_GetById.hql | HqlQuery
```hql
from Playlist p where p.Id = :id
```

FILE: PlaylistRepository_GetTrackByPlaylistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetTrackByPlaylistId
{
    public static IQuery GetTrackByPlaylistId(ISession session, int id)
    {
        var query = session.CreateQuery("select t from PlaylistTrack pt inner join pt.Track t where pt.PlaylistId = :id");
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: PlaylistRepository_GetTrackByPlaylistId.hql | HqlQuery
```hql
select t from PlaylistTrack pt inner join pt.Track t where pt.PlaylistId = :id
```

FILE: PlaylistRepository_GetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetByTrackId
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        var query = session.CreateQuery("select p from PlaylistTrack pt inner join pt.Playlist p where pt.TrackId = :id");
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: PlaylistRepository_GetByTrackId.hql | HqlQuery
```hql
select p from PlaylistTrack pt inner join pt.Playlist p where pt.TrackId = :id
```

FILE: PlaylistTrackRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackRepositoryGetAll
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery("from PlaylistTrack");
    }
}
```

FILE: PlaylistTrackRepository_GetAll.hql | HqlQuery
```hql
from PlaylistTrack
```

FILE: PlaylistTrackRepository_GetByPlaylistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackRepositoryGetByPlaylistId
{
    public static IQuery GetByPlaylistId(ISession session, int id)
    {
        var query = session.CreateQuery("from PlaylistTrack pt where pt.PlaylistId = :id");
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: PlaylistTrackRepository_GetByPlaylistId.hql | HqlQuery
```hql
from PlaylistTrack pt where pt.PlaylistId = :id
```

FILE: PlaylistTrackRepository_GetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackRepositoryGetByTrackId
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        var query = session.CreateQuery("from PlaylistTrack pt where pt.TrackId = :id");
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: PlaylistTrackRepository_GetByTrackId.hql | HqlQuery
```hql
from PlaylistTrack pt where pt.TrackId = :id
```

FILE: TrackRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetAll
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery("from Track");
    }
}
```

FILE: TrackRepository_GetAll.hql | HqlQuery
```hql
from Track
```

FILE: TrackRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetById
{
    public static IQuery GetById(ISession session, int id)
    {
        var query = session.CreateQuery("from Track t where t.Id = :id");
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: TrackRepository_GetById.hql | HqlQuery
```hql
from Track t where t.Id = :id
```

FILE: TrackRepository_GetByInvoiceId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByInvoiceId
{
    public static IQuery GetByInvoiceId(ISession session, int id)
    {
        var query = session.CreateQuery("select t from InvoiceLine il inner join il.Track t where il.InvoiceId = :id");
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: TrackRepository_GetByInvoiceId.hql | HqlQuery
```hql
select t from InvoiceLine il inner join il.Track t where il.InvoiceId = :id
```

FILE: TrackRepository_GetByPlaylistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByPlaylistId
{
    public static IQuery GetByPlaylistId(ISession session, int id)
    {
        var query = session.CreateQuery("select t from PlaylistTrack pt inner join pt.Track t where pt.PlaylistId = :id");
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: TrackRepository_GetByPlaylistId.hql | HqlQuery
```hql
select t from PlaylistTrack pt inner join pt.Track t where pt.PlaylistId = :id
```

FILE: TrackRepository_GetByArtistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByArtistId
{
    public static IQuery GetByArtistId(ISession session, int id)
    {
        var query = session.CreateQuery("select t from Track t inner join t.Album a where a.Id = :id");
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: TrackRepository_GetByArtistId.hql | HqlQuery
```hql
select t from Track t inner join t.Album a where a.Id = :id
```

FILE: TrackRepository_GetByAlbumId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByAlbumId
{
    public static IQuery GetByAlbumId(ISession session, int id)
    {
        var query = session.CreateQuery("from Track t where t.AlbumId = :id");
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: TrackRepository_GetByAlbumId.hql | HqlQuery
```hql
from Track t where t.AlbumId = :id
```

FILE: TrackRepository_GetByGenreId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByGenreId
{
    public static IQuery GetByGenreId(ISession session, int id)
    {
        var query = session.CreateQuery("from Track t where t.GenreId = :id");
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: TrackRepository_GetByGenreId.hql | HqlQuery
```hql
from Track t where t.GenreId = :id
```

FILE: TrackRepository_GetByMediaTypeId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByMediaTypeId
{
    public static IQuery GetByMediaTypeId(ISession session, int id)
    {
        var query = session.CreateQuery("from Track t where t.MediaTypeId = :id");
        query.SetParameter("id", id, NHibernateUtil.Int32);
        return query;
    }
}
```

FILE: TrackRepository_GetByMediaTypeId.hql | HqlQuery
```hql
from Track t where t.MediaTypeId = :id
```

REPORT:
```json
{
  "model": "Anthropic Claude Sonnet 4.5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input namespace Chinook.Domain.Entities was preserved; Shop in the answer format is treated as an example namespace.",
    "InvoiceRepository.GetByEmployeeId was omitted because it throws NotImplementedException and issues no database query.",
    "Each query static class is named by concatenating the source repository class and method name, while every query method name and parameter name is preserved.",
    "Foreign-key scalar properties are mapped alongside many-to-one associations; the many-to-one mappings are insert/update-disabled so the same columns are mapped without duplication on writes, while scalar FK properties and joins both remain available.",
    "PlaylistTrack is mapped with a composite identifier consisting of PlaylistId and TrackId, matching its composite primary key.",
    "EmployeeRepository.GetReportsTo sets a maximum result size of one to reflect the source QueryFirstOrDefault call; GetById queries need no limit because the primary key allows at most one row.",
    "HQL entity queries are used for Select * queries because every mapped entity contains all columns of its table; joins are used where the source query joins tables and can return duplicate Track rows.",
    "DTO conversion methods, repository interfaces, connection management, and the unimplemented repository method were excluded because they are outside the entity, mapping, and query roles required by the output format."
  ]
}
```