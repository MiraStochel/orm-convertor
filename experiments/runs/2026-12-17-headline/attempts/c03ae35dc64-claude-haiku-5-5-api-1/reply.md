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

  <class name="Artist" table="Artist" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" />
    <set name="Albums" inverse="true">
      <key column="ArtistId" />
      <one-to-many class="Album" />
    </set>
  </class>

  <class name="Album" table="Album" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="identity" />
    </id>
    <property name="Title" column="Title" />
    <property name="ArtistId" column="ArtistId" />
    <many-to-one name="Artist" class="Artist" column="ArtistId" insert="false" update="false" />
    <set name="Tracks" inverse="true">
      <key column="AlbumId" />
      <one-to-many class="Track" />
    </set>
  </class>

  <class name="Employee" table="Employee" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="identity" />
    </id>
    <property name="LastName" column="LastName" />
    <property name="FirstName" column="FirstName" />
    <property name="Title" column="Title" />
    <property name="ReportsTo" column="ReportsTo" />
    <property name="BirthDate" column="BirthDate" />
    <property name="HireDate" column="HireDate" />
    <property name="Address" column="Address" />
    <property name="City" column="City" />
    <property name="State" column="State" />
    <property name="Country" column="Country" />
    <property name="PostalCode" column="PostalCode" />
    <property name="Phone" column="Phone" />
    <property name="Fax" column="Fax" />
    <property name="Email" column="Email" />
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

  <class name="Customer" table="Customer" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="identity" />
    </id>
    <property name="FirstName" column="FirstName" />
    <property name="LastName" column="LastName" />
    <property name="Company" column="Company" />
    <property name="Address" column="Address" />
    <property name="City" column="City" />
    <property name="State" column="State" />
    <property name="Country" column="Country" />
    <property name="PostalCode" column="PostalCode" />
    <property name="Phone" column="Phone" />
    <property name="Fax" column="Fax" />
    <property name="Email" column="Email" />
    <property name="SupportRepId" column="SupportRepId" />
    <many-to-one name="SupportRep" class="Employee" column="SupportRepId" insert="false" update="false" />
    <set name="Invoices" inverse="true">
      <key column="CustomerId" />
      <one-to-many class="Invoice" />
    </set>
  </class>

  <class name="Invoice" table="Invoice" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="identity" />
    </id>
    <property name="CustomerId" column="CustomerId" />
    <property name="InvoiceDate" column="InvoiceDate" />
    <property name="BillingAddress" column="BillingAddress" />
    <property name="BillingCity" column="BillingCity" />
    <property name="BillingState" column="BillingState" />
    <property name="BillingCountry" column="BillingCountry" />
    <property name="BillingPostalCode" column="BillingPostalCode" />
    <property name="Total" column="Total" />
    <many-to-one name="Customer" class="Customer" column="CustomerId" insert="false" update="false" />
    <set name="InvoiceLines" inverse="true">
      <key column="InvoiceId" />
      <one-to-many class="InvoiceLine" />
    </set>
  </class>

  <class name="Genre" table="Genre" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" />
    <set name="Tracks" inverse="true">
      <key column="GenreId" />
      <one-to-many class="Track" />
    </set>
  </class>

  <class name="MediaType" table="MediaType" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" />
    <set name="Tracks" inverse="true">
      <key column="MediaTypeId" />
      <one-to-many class="Track" />
    </set>
  </class>

  <class name="Track" table="Track" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" />
    <property name="AlbumId" column="AlbumId" />
    <property name="MediaTypeId" column="MediaTypeId" />
    <property name="GenreId" column="GenreId" />
    <property name="Composer" column="Composer" />
    <property name="Milliseconds" column="Milliseconds" />
    <property name="Bytes" column="Bytes" />
    <property name="UnitPrice" column="UnitPrice" />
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

  <class name="InvoiceLine" table="InvoiceLine" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="identity" />
    </id>
    <property name="InvoiceId" column="InvoiceId" />
    <property name="TrackId" column="TrackId" />
    <property name="UnitPrice" column="UnitPrice" />
    <property name="Quantity" column="Quantity" />
    <many-to-one name="Invoice" class="Invoice" column="InvoiceId" insert="false" update="false" />
    <many-to-one name="Track" class="Track" column="TrackId" insert="false" update="false" />
  </class>

  <class name="Playlist" table="Playlist" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" />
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
    <many-to-one name="Playlist" class="Playlist" column="PlaylistId" insert="false" update="false" />
    <many-to-one name="Track" class="Track" column="TrackId" insert="false" update="false" />
  </class>

</hibernate-mapping>
```

FILE: AlbumRepository.GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumRepositoryGetAll
{
    public static IQuery GetAll(ISession session) =>
        session.CreateQuery("from Album");
}
```

FILE: AlbumRepository.GetAll.hql | HqlQuery
```hql
from Album
```

FILE: AlbumRepository.GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumRepositoryGetById
{
    public static IQuery GetById(ISession session, int? id) =>
        session.CreateQuery("from Album a where a.Id = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
}
```

FILE: AlbumRepository.GetById.hql | HqlQuery
```hql
from Album a where a.Id = :id
```

FILE: AlbumRepository.GetByArtistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumRepositoryGetByArtistId
{
    public static IQuery GetByArtistId(ISession session, int id) =>
        session.CreateQuery("from Album a where a.ArtistId = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
}
```

FILE: AlbumRepository.GetByArtistId.hql | HqlQuery
```hql
from Album a where a.ArtistId = :id
```

FILE: ArtistRepository.GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class ArtistRepositoryGetAll
{
    public static IQuery GetAll(ISession session) =>
        session.CreateQuery("from Artist");
}
```

FILE: ArtistRepository.GetAll.hql | HqlQuery
```hql
from Artist
```

FILE: ArtistRepository.GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class ArtistRepositoryGetById
{
    public static IQuery GetById(ISession session, int id) =>
        session.CreateQuery("from Artist a where a.Id = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
}
```

FILE: ArtistRepository.GetById.hql | HqlQuery
```hql
from Artist a where a.Id = :id
```

FILE: CustomerRepository.GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerRepositoryGetAll
{
    public static IQuery GetAll(ISession session) =>
        session.CreateQuery("from Customer");
}
```

FILE: CustomerRepository.GetAll.hql | HqlQuery
```hql
from Customer
```

FILE: CustomerRepository.GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerRepositoryGetById
{
    public static IQuery GetById(ISession session, int id) =>
        session.CreateQuery("from Customer c where c.Id = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
}
```

FILE: CustomerRepository.GetById.hql | HqlQuery
```hql
from Customer c where c.Id = :id
```

FILE: CustomerRepository.GetBySupportRepId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerRepositoryGetBySupportRepId
{
    public static IQuery GetBySupportRepId(ISession session, int id) =>
        session.CreateQuery("from Customer c where c.SupportRepId = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
}
```

FILE: CustomerRepository.GetBySupportRepId.hql | HqlQuery
```hql
from Customer c where c.SupportRepId = :id
```

FILE: EmployeeRepository.GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetAll
{
    public static IQuery GetAll(ISession session) =>
        session.CreateQuery("from Employee");
}
```

FILE: EmployeeRepository.GetAll.hql | HqlQuery
```hql
from Employee
```

FILE: EmployeeRepository.GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetById
{
    public static IQuery GetById(ISession session, int id) =>
        session.CreateQuery("from Employee e where e.Id = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
}
```

FILE: EmployeeRepository.GetById.hql | HqlQuery
```hql
from Employee e where e.Id = :id
```

FILE: EmployeeRepository.GetReportsTo.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetReportsTo
{
    public static IQuery GetReportsTo(ISession session, int id) =>
        session.CreateQuery("from Employee e where e.ReportsTo = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
}
```

FILE: EmployeeRepository.GetReportsTo.hql | HqlQuery
```hql
from Employee e where e.ReportsTo = :id
```

FILE: EmployeeRepository.GetDirectReports.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetDirectReports
{
    public static IQuery GetDirectReports(ISession session, int id) =>
        session.CreateQuery("from Employee e where e.ReportsTo = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
}
```

FILE: EmployeeRepository.GetDirectReports.hql | HqlQuery
```hql
from Employee e where e.ReportsTo = :id
```

FILE: GenreRepository.GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class GenreRepositoryGetAll
{
    public static IQuery GetAll(ISession session) =>
        session.CreateQuery("from Genre");
}
```

FILE: GenreRepository.GetAll.hql | HqlQuery
```hql
from Genre
```

FILE: GenreRepository.GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class GenreRepositoryGetById
{
    public static IQuery GetById(ISession session, int id) =>
        session.CreateQuery("from Genre g where g.Id = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
}
```

FILE: GenreRepository.GetById.hql | HqlQuery
```hql
from Genre g where g.Id = :id
```

FILE: InvoiceLineRepository.GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetAll
{
    public static IQuery GetAll(ISession session) =>
        session.CreateQuery("from InvoiceLine");
}
```

FILE: InvoiceLineRepository.GetAll.hql | HqlQuery
```hql
from InvoiceLine
```

FILE: InvoiceLineRepository.GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetById
{
    public static IQuery GetById(ISession session, int id) =>
        session.CreateQuery("from InvoiceLine il where il.Id = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
}
```

FILE: InvoiceLineRepository.GetById.hql | HqlQuery
```hql
from InvoiceLine il where il.Id = :id
```

FILE: InvoiceLineRepository.GetByInvoiceId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetByInvoiceId
{
    public static IQuery GetByInvoiceId(ISession session, int id) =>
        session.CreateQuery("from InvoiceLine il where il.InvoiceId = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
}
```

FILE: InvoiceLineRepository.GetByInvoiceId.hql | HqlQuery
```hql
from InvoiceLine il where il.InvoiceId = :id
```

FILE: InvoiceLineRepository.GetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetByTrackId
{
    public static IQuery GetByTrackId(ISession session, int id) =>
        session.CreateQuery("from InvoiceLine il where il.TrackId = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
}
```

FILE: InvoiceLineRepository.GetByTrackId.hql | HqlQuery
```hql
from InvoiceLine il where il.TrackId = :id
```

FILE: InvoiceRepository.GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetAll
{
    public static IQuery GetAll(ISession session) =>
        session.CreateQuery("from Invoice");
}
```

FILE: InvoiceRepository.GetAll.hql | HqlQuery
```hql
from Invoice
```

FILE: InvoiceRepository.GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetById
{
    public static IQuery GetById(ISession session, int id) =>
        session.CreateQuery("from Invoice i where i.Id = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
}
```

FILE: InvoiceRepository.GetById.hql | HqlQuery
```hql
from Invoice i where i.Id = :id
```

FILE: InvoiceRepository.GetByCustomerId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetByCustomerId
{
    public static IQuery GetByCustomerId(ISession session, int id) =>
        session.CreateQuery("from Invoice i where i.CustomerId = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
}
```

FILE: InvoiceRepository.GetByCustomerId.hql | HqlQuery
```hql
from Invoice i where i.CustomerId = :id
```

FILE: MediaTypeRepository.GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepositoryGetAll
{
    public static IQuery GetAll(ISession session) =>
        session.CreateQuery("from MediaType");
}
```

FILE: MediaTypeRepository.GetAll.hql | HqlQuery
```hql
from MediaType
```

FILE: MediaTypeRepository.GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepositoryGetById
{
    public static IQuery GetById(ISession session, int id) =>
        session.CreateQuery("from MediaType m where m.Id = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
}
```

FILE: MediaTypeRepository.GetById.hql | HqlQuery
```hql
from MediaType m where m.Id = :id
```

FILE: PlaylistRepository.GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetAll
{
    public static IQuery GetAll(ISession session) =>
        session.CreateQuery("from Playlist");
}
```

FILE: PlaylistRepository.GetAll.hql | HqlQuery
```hql
from Playlist
```

FILE: PlaylistRepository.GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetById
{
    public static IQuery GetById(ISession session, int id) =>
        session.CreateQuery("from Playlist p where p.Id = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
}
```

FILE: PlaylistRepository.GetById.hql | HqlQuery
```hql
from Playlist p where p.Id = :id
```

FILE: PlaylistRepository.GetTrackByPlaylistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetTrackByPlaylistId
{
    public static IQuery GetTrackByPlaylistId(ISession session, int id) =>
        session.CreateQuery("select t from Playlist p join p.PlaylistTracks pt join pt.Track t where p.Id = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
}
```

FILE: PlaylistRepository.GetTrackByPlaylistId.hql | HqlQuery
```hql
select t from Playlist p join p.PlaylistTracks pt join pt.Track t where p.Id = :id
```

FILE: PlaylistRepository.GetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetByTrackId
{
    public static IQuery GetByTrackId(ISession session, int id) =>
        session.CreateQuery("select p from PlaylistTrack pt join pt.Playlist p where pt.TrackId = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
}
```

FILE: PlaylistRepository.GetByTrackId.hql | HqlQuery
```hql
select p from PlaylistTrack pt join pt.Playlist p where pt.TrackId = :id
```

FILE: PlaylistTrackRepository.GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackRepositoryGetAll
{
    public static IQuery GetAll(ISession session) =>
        session.CreateQuery("from PlaylistTrack");
}
```

FILE: PlaylistTrackRepository.GetAll.hql | HqlQuery
```hql
from PlaylistTrack
```

FILE: PlaylistTrackRepository.GetByPlaylistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackRepositoryGetByPlaylistId
{
    public static IQuery GetByPlaylistId(ISession session, int id) =>
        session.CreateQuery("from PlaylistTrack pt where pt.PlaylistId = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
}
```

FILE: PlaylistTrackRepository.GetByPlaylistId.hql | HqlQuery
```hql
from PlaylistTrack pt where pt.PlaylistId = :id
```

FILE: PlaylistTrackRepository.GetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackRepositoryGetByTrackId
{
    public static IQuery GetByTrackId(ISession session, int id) =>
        session.CreateQuery("from PlaylistTrack pt where pt.TrackId = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
}
```

FILE: PlaylistTrackRepository.GetByTrackId.hql | HqlQuery
```hql
from PlaylistTrack pt where pt.TrackId = :id
```

FILE: TrackRepository.GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetAll
{
    public static IQuery GetAll(ISession session) =>
        session.CreateQuery("from Track");
}
```

FILE: TrackRepository.GetAll.hql | HqlQuery
```hql
from Track
```

FILE: TrackRepository.GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetById
{
    public static IQuery GetById(ISession session, int id) =>
        session.CreateQuery("from Track t where t.Id = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
}
```

FILE: TrackRepository.GetById.hql | HqlQuery
```hql
from Track t where t.Id = :id
```

FILE: TrackRepository.GetByInvoiceId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByInvoiceId
{
    public static IQuery GetByInvoiceId(ISession session, int id) =>
        session.CreateQuery("select t from InvoiceLine il join il.Track t where il.InvoiceId = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
}
```

FILE: TrackRepository.GetByInvoiceId.hql | HqlQuery
```hql
select t from InvoiceLine il join il.Track t where il.InvoiceId = :id
```

FILE: TrackRepository.GetByPlaylistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByPlaylistId
{
    public static IQuery GetByPlaylistId(ISession session, int id) =>
        session.CreateQuery("select t from PlaylistTrack pt join pt.Track t where pt.PlaylistId = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
}
```

FILE: TrackRepository.GetByPlaylistId.hql | HqlQuery
```hql
select t from PlaylistTrack pt join pt.Track t where pt.PlaylistId = :id
```

FILE: TrackRepository.GetByArtistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByArtistId
{
    public static IQuery GetByArtistId(ISession session, int id) =>
        session.CreateQuery("select t from Track t join t.Album a where a.Id = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
}
```

FILE: TrackRepository.GetByArtistId.hql | HqlQuery
```hql
select t from Track t join t.Album a where a.Id = :id
```

FILE: TrackRepository.GetByAlbumId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByAlbumId
{
    public static IQuery GetByAlbumId(ISession session, int id) =>
        session.CreateQuery("from Track t where t.AlbumId = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
}
```

FILE: TrackRepository.GetByAlbumId.hql | HqlQuery
```hql
from Track t where t.AlbumId = :id
```

FILE: TrackRepository.GetByGenreId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByGenreId
{
    public static IQuery GetByGenreId(ISession session, int id) =>
        session.CreateQuery("from Track t where t.GenreId = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
}
```

FILE: TrackRepository.GetByGenreId.hql | HqlQuery
```hql
from Track t where t.GenreId = :id
```

FILE: TrackRepository.GetByMediaTypeId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByMediaTypeId
{
    public static IQuery GetByMediaTypeId(ISession session, int id) =>
        session.CreateQuery("from Track t where t.MediaTypeId = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
}
```

FILE: TrackRepository.GetByMediaTypeId.hql | HqlQuery
```hql
from Track t where t.MediaTypeId = :id
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not stated by the interface; I am not certain of it)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity files keep the input namespace Chinook.Domain.Entities as a file-scoped namespace. The Convert and ConvertAsync methods and the IConvertModel interface are dropped, because they are not data access and depend on the ApiModels and Converters types, which are not part of this translation.",
    "The entity classes keep the declared types of the input, including the non-nullable reference types Customer.SupportRep and Employee.ReportsToNavigation. Non-nullable reference properties get '= null!' to avoid warnings. Entity properties are public virtual, without attributes.",
    "The column names equal the property names. Every table has an identity primary key named Id, except PlaylistTrack, whose primary key is the composite (PlaylistId, TrackId). The generator is 'identity'; the translated code only reads.",
    "PlaylistTrack uses a composite id mapped on the entity itself (composite-id mapped=\"true\"). Equals and GetHashCode are added to PlaylistTrack on PlaylistId and TrackId, as NHibernate needs for a composite id on the entity.",
    "Each foreign key is mapped twice: as a writable scalar property (for example Album.ArtistId) and as a many-to-one navigation with insert=\"false\" update=\"false\" (for example Album.Artist), so that NHibernate does not map one column twice. Nullable foreign keys are int?.",
    "The one-to-many collections are inverse sets with no cascade. Collections are declared as ICollection<T> and initialized in the constructors as in the input.",
    "The XML mapping is one document, Chinook.hbm.xml, with namespace Chinook.Domain.Entities and no assembly attribute, as the rules require. Table attributes use schema=\"{{schema}}\".",
    "Each query is a C# file with one public static class and one public static method that returns IQuery, plus a file with the same HQL. The HQL is also written as a literal in the C# method, so the .cs file is self-contained. Every query is written in HQL; no LINQ and no native SQL queries are used, so no SqlQuery files exist.",
    "Method names repeat across repositories (GetAll, GetById, GetByTrackId and others), so each file and each class is named <Repository>Repository<Method>, for example AlbumRepositoryGetAll in AlbumRepository.GetAll.cs. The method keeps the input name (GetAll, GetById and so on). Each HQL file is named <Repository>Repository.<Method>.hql.",
    "The integer parameters are bound with NHibernateUtil.Int32, so that a null int? (in Album.GetById) is bound with a type and gives no rows, as Dapper's 'WHERE Id = NULL' does. Each method returns IQuery, so the caller chooses first-or-default or list, as the input did.",
    "Track.GetByArtistId keeps the input behaviour: it joins Album and filters a.Id = :id, that is, it filters by the album id, not by the artist id (Album.ArtistId). This is probably a defect of the input, but the rows returned are kept the same as the input's rows; it is not corrected here.",
    "Playlist.GetTrackByPlaylistId and PlaylistTrack-based queries use Playlist.Id, as the input's excerpt notes say the schema calls the column Id. Playlist.GetByTrackId returns full Playlist entities, where the input selected only Id and Name. Playlist has no other columns, so the rows are the same.",
    "Customer.GetBySupportRepId filters by SupportRepId, as the input's excerpt note corrects it.",
    "Invoice.GetByEmployeeId in the input throws NotImplementedException and has no query. It is not translated (no query file). Invoice.GetAll in the input opened a second connection, and that is not carried over; the rows are the same.",
    "Employee.GetReportsTo and Employee.GetDirectReports have the same HQL, as in the input. Each has its own file, because the input has two methods.",
    "Mapping property types are inferred from the .NET types (no type attributes), so that the mapping does not need DB-specific type names.",
    "The queries of the joins use 'join' in HQL, which is an inner join, as the input's INNER JOIN. No DISTINCT is used, because the input SQL had none, so duplicate rows are kept as in the input.",
    "The Dapper-only usings (Dapper, Microsoft.Data.SqlClient, System.Data, Chinook.Domain.DbInfo and Chinook.Domain.Repositories) are dropped, and the DbInfo and repository interfaces are not translated, because they are not data access in NHibernate terms.",
    "Query files carry 'using NHibernate;' only. The implicit usings System, System.Collections.Generic and System.Linq are supplied by the caller and are not repeated."
  ]
}
```