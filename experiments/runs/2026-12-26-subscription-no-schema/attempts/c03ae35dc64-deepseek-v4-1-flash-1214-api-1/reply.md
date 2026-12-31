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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" auto-import="true">

  <class name="Chinook.Domain.Entities.Album, Assembly" table="{{schema}}.Album">
    <id name="Id" column="Id">
      <generator class="native" />
    </id>
    <property name="Title" column="Title" />
    <property name="ArtistId" column="ArtistId" insert="false" update="false" />
    <many-to-one name="Artist" class="Chinook.Domain.Entities.Artist, Assembly" column="ArtistId" />
    <bag name="Tracks" inverse="true">
      <key column="AlbumId" />
      <one-to-many class="Chinook.Domain.Entities.Track, Assembly" />
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.Artist, Assembly" table="{{schema}}.Artist">
    <id name="Id" column="Id">
      <generator class="native" />
    </id>
    <property name="Name" column="Name" />
    <bag name="Albums" inverse="true">
      <key column="ArtistId" />
      <one-to-many class="Chinook.Domain.Entities.Album, Assembly" />
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.Customer, Assembly" table="{{schema}}.Customer">
    <id name="Id" column="Id">
      <generator class="native" />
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
    <property name="SupportRepId" column="SupportRepId" insert="false" update="false" />
    <many-to-one name="SupportRep" class="Chinook.Domain.Entities.Employee, Assembly" column="SupportRepId" />
    <bag name="Invoices" inverse="true">
      <key column="CustomerId" />
      <one-to-many class="Chinook.Domain.Entities.Invoice, Assembly" />
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.Employee, Assembly" table="{{schema}}.Employee">
    <id name="Id" column="Id">
      <generator class="native" />
    </id>
    <property name="LastName" column="LastName" />
    <property name="FirstName" column="FirstName" />
    <property name="Title" column="Title" />
    <property name="ReportsTo" column="ReportsTo" insert="false" update="false" />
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
    <many-to-one name="ReportsToNavigation" class="Chinook.Domain.Entities.Employee, Assembly" column="ReportsTo" />
    <bag name="Customers" inverse="true">
      <key column="SupportRepId" />
      <one-to-many class="Chinook.Domain.Entities.Customer, Assembly" />
    </bag>
    <bag name="InverseReportsToNavigation" inverse="true">
      <key column="ReportsTo" />
      <one-to-many class="Chinook.Domain.Entities.Employee, Assembly" />
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.Genre, Assembly" table="{{schema}}.Genre">
    <id name="Id" column="Id">
      <generator class="native" />
    </id>
    <property name="Name" column="Name" />
    <bag name="Tracks" inverse="true">
      <key column="GenreId" />
      <one-to-many class="Chinook.Domain.Entities.Track, Assembly" />
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.Invoice, Assembly" table="{{schema}}.Invoice">
    <id name="Id" column="Id">
      <generator class="native" />
    </id>
    <property name="CustomerId" column="CustomerId" insert="false" update="false" />
    <property name="InvoiceDate" column="InvoiceDate" />
    <property name="BillingAddress" column="BillingAddress" />
    <property name="BillingCity" column="BillingCity" />
    <property name="BillingState" column="BillingState" />
    <property name="BillingCountry" column="BillingCountry" />
    <property name="BillingPostalCode" column="BillingPostalCode" />
    <property name="Total" column="Total" />
    <many-to-one name="Customer" class="Chinook.Domain.Entities.Customer, Assembly" column="CustomerId" />
    <bag name="InvoiceLines" inverse="true">
      <key column="InvoiceId" />
      <one-to-many class="Chinook.Domain.Entities.InvoiceLine, Assembly" />
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.InvoiceLine, Assembly" table="{{schema}}.InvoiceLine">
    <id name="Id" column="Id">
      <generator class="native" />
    </id>
    <property name="InvoiceId" column="InvoiceId" insert="false" update="false" />
    <property name="TrackId" column="TrackId" insert="false" update="false" />
    <property name="UnitPrice" column="UnitPrice" />
    <property name="Quantity" column="Quantity" />
    <many-to-one name="Invoice" class="Chinook.Domain.Entities.Invoice, Assembly" column="InvoiceId" />
    <many-to-one name="Track" class="Chinook.Domain.Entities.Track, Assembly" column="TrackId" />
  </class>

  <class name="Chinook.Domain.Entities.MediaType, Assembly" table="{{schema}}.MediaType">
    <id name="Id" column="Id">
      <generator class="native" />
    </id>
    <property name="Name" column="Name" />
    <bag name="Tracks" inverse="true">
      <key column="MediaTypeId" />
      <one-to-many class="Chinook.Domain.Entities.Track, Assembly" />
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.Playlist, Assembly" table="{{schema}}.Playlist">
    <id name="Id" column="Id">
      <generator class="native" />
    </id>
    <property name="Name" column="Name" />
    <bag name="PlaylistTracks" inverse="true">
      <key column="PlaylistId" />
      <one-to-many class="Chinook.Domain.Entities.PlaylistTrack, Assembly" />
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.PlaylistTrack, Assembly" table="{{schema}}.PlaylistTrack">
    <composite-id>
      <key-property name="PlaylistId" column="PlaylistId" />
      <key-property name="TrackId" column="TrackId" />
    </composite-id>
    <many-to-one name="Playlist" class="Chinook.Domain.Entities.Playlist, Assembly" column="PlaylistId" insert="false" update="false" />
    <many-to-one name="Track" class="Chinook.Domain.Entities.Track, Assembly" column="TrackId" insert="false" update="false" />
  </class>

  <class name="Chinook.Domain.Entities.Track, Assembly" table="{{schema}}.Track">
    <id name="Id" column="Id">
      <generator class="native" />
    </id>
    <property name="Name" column="Name" />
    <property name="AlbumId" column="AlbumId" insert="false" update="false" />
    <property name="MediaTypeId" column="MediaTypeId" insert="false" update="false" />
    <property name="GenreId" column="GenreId" insert="false" update="false" />
    <property name="Composer" column="Composer" />
    <property name="Milliseconds" column="Milliseconds" />
    <property name="Bytes" column="Bytes" />
    <property name="UnitPrice" column="UnitPrice" />
    <many-to-one name="Album" class="Chinook.Domain.Entities.Album, Assembly" column="AlbumId" />
    <many-to-one name="Genre" class="Chinook.Domain.Entities.Genre, Assembly" column="GenreId" />
    <many-to-one name="MediaType" class="Chinook.Domain.Entities.MediaType, Assembly" column="MediaTypeId" />
    <bag name="InvoiceLines" inverse="true">
      <key column="TrackId" />
      <one-to-many class="Chinook.Domain.Entities.InvoiceLine, Assembly" />
    </bag>
    <bag name="PlaylistTracks" inverse="true">
      <key column="TrackId" />
      <one-to-many class="Chinook.Domain.Entities.PlaylistTrack, Assembly" />
    </bag>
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

FILE: AlbumRepositoryGetAllQuery.hql | HqlQuery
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
            .SetParameter("id", id, NHibernateUtil.Int32)
            .SetMaxResults(1);
    }
}
```

FILE: AlbumRepositoryGetByIdQuery.hql | HqlQuery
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

FILE: AlbumRepositoryGetByArtistIdQuery.hql | HqlQuery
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

FILE: ArtistRepositoryGetAllQuery.hql | HqlQuery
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
            .SetParameter("id", id, NHibernateUtil.Int32)
            .SetMaxResults(1);
    }
}
```

FILE: ArtistRepositoryGetByIdQuery.hql | HqlQuery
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

FILE: CustomerRepositoryGetAllQuery.hql | HqlQuery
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
            .SetParameter("id", id, NHibernateUtil.Int32)
            .SetMaxResults(1);
    }
}
```

FILE: CustomerRepositoryGetByIdQuery.hql | HqlQuery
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
        return session.CreateQuery("from Customer c where c.SupportRepId = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: CustomerRepositoryGetBySupportRepIdQuery.hql | HqlQuery
```hql
from Customer c where c.SupportRepId = :id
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

FILE: EmployeeRepositoryGetAllQuery.hql | HqlQuery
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
            .SetParameter("id", id, NHibernateUtil.Int32)
            .SetMaxResults(1);
    }
}
```

FILE: EmployeeRepositoryGetByIdQuery.hql | HqlQuery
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
        return session.CreateQuery("from Employee e where e.ReportsTo = :id")
            .SetParameter("id", id, NHibernateUtil.Int32)
            .SetMaxResults(1);
    }
}
```

FILE: EmployeeRepositoryGetReportsToQuery.hql | HqlQuery
```hql
from Employee e where e.ReportsTo = :id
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

FILE: EmployeeRepositoryGetDirectReportsQuery.hql | HqlQuery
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

FILE: GenreRepositoryGetAllQuery.hql | HqlQuery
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
            .SetParameter("id", id, NHibernateUtil.Int32)
            .SetMaxResults(1);
    }
}
```

FILE: GenreRepositoryGetByIdQuery.hql | HqlQuery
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
        return session.CreateQuery("from InvoiceLine il");
    }
}
```

FILE: InvoiceLineRepositoryGetAllQuery.hql | HqlQuery
```hql
from InvoiceLine il
```

FILE: InvoiceLineRepositoryGetByIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetByIdQuery
{
    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery("from InvoiceLine il where il.Id = :id")
            .SetParameter("id", id, NHibernateUtil.Int32)
            .SetMaxResults(1);
    }
}
```

FILE: InvoiceLineRepositoryGetByIdQuery.hql | HqlQuery
```hql
from InvoiceLine il where il.Id = :id
```

FILE: InvoiceLineRepositoryGetByInvoiceIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetByInvoiceIdQuery
{
    public static IQuery GetByInvoiceId(ISession session, int id)
    {
        return session.CreateQuery("from InvoiceLine il where il.InvoiceId = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: InvoiceLineRepositoryGetByInvoiceIdQuery.hql | HqlQuery
```hql
from InvoiceLine il where il.InvoiceId = :id
```

FILE: InvoiceLineRepositoryGetByTrackIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetByTrackIdQuery
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        return session.CreateQuery("from InvoiceLine il where il.TrackId = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: InvoiceLineRepositoryGetByTrackIdQuery.hql | HqlQuery
```hql
from InvoiceLine il where il.TrackId = :id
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

FILE: InvoiceRepositoryGetAllQuery.hql | HqlQuery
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
            .SetParameter("id", id, NHibernateUtil.Int32)
            .SetMaxResults(1);
    }
}
```

FILE: InvoiceRepositoryGetByIdQuery.hql | HqlQuery
```hql
from Invoice i where i.Id = :id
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

FILE: InvoiceRepositoryGetByCustomerIdQuery.hql | HqlQuery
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

FILE: MediaTypeRepositoryGetAllQuery.hql | HqlQuery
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
            .SetParameter("id", id, NHibernateUtil.Int32)
            .SetMaxResults(1);
    }
}
```

FILE: MediaTypeRepositoryGetByIdQuery.hql | HqlQuery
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
        return session.CreateQuery("from Playlist p");
    }
}
```

FILE: PlaylistRepositoryGetAllQuery.hql | HqlQuery
```hql
from Playlist p
```

FILE: PlaylistRepositoryGetByIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetByIdQuery
{
    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery("from Playlist p where p.Id = :id")
            .SetParameter("id", id, NHibernateUtil.Int32)
            .SetMaxResults(1);
    }
}
```

FILE: PlaylistRepositoryGetByIdQuery.hql | HqlQuery
```hql
from Playlist p where p.Id = :id
```

FILE: PlaylistRepositoryGetTrackByPlaylistIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetTrackByPlaylistIdQuery
{
    public static IQuery GetTrackByPlaylistId(ISession session, int id)
    {
        return session.CreateQuery("select t from Playlist p inner join p.PlaylistTracks pt inner join pt.Track t where p.Id = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: PlaylistRepositoryGetTrackByPlaylistIdQuery.hql | HqlQuery
```hql
select t from Playlist p inner join p.PlaylistTracks pt inner join pt.Track t where p.Id = :id
```

FILE: PlaylistRepositoryGetByTrackIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetByTrackIdQuery
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        return session.CreateQuery("select p from Playlist p inner join p.PlaylistTracks pt where pt.TrackId = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: PlaylistRepositoryGetByTrackIdQuery.hql | HqlQuery
```hql
select p from Playlist p inner join p.PlaylistTracks pt where pt.TrackId = :id
```

FILE: PlaylistTrackRepositoryGetAllQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackRepositoryGetAllQuery
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery("from PlaylistTrack pt");
    }
}
```

FILE: PlaylistTrackRepositoryGetAllQuery.hql | HqlQuery
```hql
from PlaylistTrack pt
```

FILE: PlaylistTrackRepositoryGetByPlaylistIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackRepositoryGetByPlaylistIdQuery
{
    public static IQuery GetByPlaylistId(ISession session, int id)
    {
        return session.CreateQuery("from PlaylistTrack pt where pt.PlaylistId = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: PlaylistTrackRepositoryGetByPlaylistIdQuery.hql | HqlQuery
```hql
from PlaylistTrack pt where pt.PlaylistId = :id
```

FILE: PlaylistTrackRepositoryGetByTrackIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackRepositoryGetByTrackIdQuery
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        return session.CreateQuery("from PlaylistTrack pt where pt.TrackId = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: PlaylistTrackRepositoryGetByTrackIdQuery.hql | HqlQuery
```hql
from PlaylistTrack pt where pt.TrackId = :id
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

FILE: TrackRepositoryGetAllQuery.hql | HqlQuery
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
            .SetParameter("id", id, NHibernateUtil.Int32)
            .SetMaxResults(1);
    }
}
```

FILE: TrackRepositoryGetByIdQuery.hql | HqlQuery
```hql
from Track t where t.Id = :id
```

FILE: TrackRepositoryGetByInvoiceIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByInvoiceIdQuery
{
    public static IQuery GetByInvoiceId(ISession session, int id)
    {
        return session.CreateQuery("select t from Track t inner join t.InvoiceLines il where il.InvoiceId = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: TrackRepositoryGetByInvoiceIdQuery.hql | HqlQuery
```hql
select t from Track t inner join t.InvoiceLines il where il.InvoiceId = :id
```

FILE: TrackRepositoryGetByPlaylistIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByPlaylistIdQuery
{
    public static IQuery GetByPlaylistId(ISession session, int id)
    {
        return session.CreateQuery("select t from Track t inner join t.PlaylistTracks pt where pt.PlaylistId = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: TrackRepositoryGetByPlaylistIdQuery.hql | HqlQuery
```hql
select t from Track t inner join t.PlaylistTracks pt where pt.PlaylistId = :id
```

FILE: TrackRepositoryGetByArtistIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByArtistIdQuery
{
    public static IQuery GetByArtistId(ISession session, int id)
    {
        return session.CreateQuery("select t from Track t inner join t.Album a where a.Id = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: TrackRepositoryGetByArtistIdQuery.hql | HqlQuery
```hql
select t from Track t inner join t.Album a where a.Id = :id
```

FILE: TrackRepositoryGetByAlbumIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByAlbumIdQuery
{
    public static IQuery GetByAlbumId(ISession session, int id)
    {
        return session.CreateQuery("from Track t where t.AlbumId = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: TrackRepositoryGetByAlbumIdQuery.hql | HqlQuery
```hql
from Track t where t.AlbumId = :id
```

FILE: TrackRepositoryGetByGenreIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByGenreIdQuery
{
    public static IQuery GetByGenreId(ISession session, int id)
    {
        return session.CreateQuery("from Track t where t.GenreId = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: TrackRepositoryGetByGenreIdQuery.hql | HqlQuery
```hql
from Track t where t.GenreId = :id
```

FILE: TrackRepositoryGetByMediaTypeIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByMediaTypeIdQuery
{
    public static IQuery GetByMediaTypeId(ISession session, int id)
    {
        return session.CreateQuery("from Track t where t.MediaTypeId = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: TrackRepositoryGetByMediaTypeIdQuery.hql | HqlQuery
```hql
from Track t where t.MediaTypeId = :id
```

REPORT:
```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The repository methods that execute SQL were translated as separate query files; methods that only dispose, construct, or throw NotImplementedException were not emitted as queries, so InvoiceRepository.GetByEmployeeId has no query file.",
    "FirstOrDefault source queries are represented by HQL queries with SetMaxResults(1); collection-returning queries have no row limit.",
    "HQL files are named after their unique static query classes because several source queries share method names such as GetAll and GetById.",
    "The mapping document uses an assembly part named Assembly in every class reference, without a root assembly attribute, so that the caller can replace it with its own assembly name.",
    "Entity conversion interfaces and conversion methods were omitted because they are not mapped data-access members and their supporting API-model and converter types are not part of the supplied compilation environment.",
    "PlaylistTrack is mapped with a composite key over PlaylistId and TrackId, with its Playlist and Track many-to-one mappings marked insert=false and update=false to avoid duplicating the key columns.",
    "Foreign-key scalar properties are mapped read-only where the same column is also used by a many-to-one association, preserving both scalar access in HQL and association navigation.",
    "Join queries use inner joins matching the source SQL; queries selecting Track or Playlist through a collection join retain row multiplicity rather than applying DISTINCT."
  ]
}
```