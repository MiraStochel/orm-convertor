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

    public override bool Equals(object? obj)
    {
        return obj is PlaylistTrack other && PlaylistId == other.PlaylistId && TrackId == other.TrackId;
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
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Title" column="Title" />
    <property name="ArtistId" column="ArtistId" />
  </class>
  <class name="Chinook.Domain.Entities.Artist" table="Artist" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" />
  </class>
  <class name="Chinook.Domain.Entities.Customer" table="Customer" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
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
  </class>
  <class name="Chinook.Domain.Entities.Employee" table="Employee" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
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
  </class>
  <class name="Chinook.Domain.Entities.Genre" table="Genre" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" />
  </class>
  <class name="Chinook.Domain.Entities.Invoice" table="Invoice" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="CustomerId" column="CustomerId" />
    <property name="InvoiceDate" column="InvoiceDate" />
    <property name="BillingAddress" column="BillingAddress" />
    <property name="BillingCity" column="BillingCity" />
    <property name="BillingState" column="BillingState" />
    <property name="BillingCountry" column="BillingCountry" />
    <property name="BillingPostalCode" column="BillingPostalCode" />
    <property name="Total" column="Total" />
  </class>
  <class name="Chinook.Domain.Entities.InvoiceLine" table="InvoiceLine" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="InvoiceId" column="InvoiceId" />
    <property name="TrackId" column="TrackId" />
    <property name="UnitPrice" column="UnitPrice" />
    <property name="Quantity" column="Quantity" />
  </class>
  <class name="Chinook.Domain.Entities.MediaType" table="MediaType" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" />
  </class>
  <class name="Chinook.Domain.Entities.Playlist" table="Playlist" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" />
  </class>
  <class name="Chinook.Domain.Entities.PlaylistTrack" table="PlaylistTrack" schema="{{schema}}">
    <composite-id>
      <key-property name="PlaylistId" column="PlaylistId" />
      <key-property name="TrackId" column="TrackId" />
    </composite-id>
  </class>
  <class name="Chinook.Domain.Entities.Track" table="Track" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" />
    <property name="AlbumId" column="AlbumId" />
    <property name="MediaTypeId" column="MediaTypeId" />
    <property name="GenreId" column="GenreId" />
    <property name="Composer" column="Composer" />
    <property name="Milliseconds" column="Milliseconds" />
    <property name="Bytes" column="Bytes" />
    <property name="UnitPrice" column="UnitPrice" />
  </class>
</hibernate-mapping>
```

FILE: AlbumRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class AlbumRepository
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery("from Chinook.Domain.Entities.Album");
    }
}
```

FILE: AlbumRepository_GetAll.hql | HqlQuery
```
from Chinook.Domain.Entities.Album
```

FILE: AlbumRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class AlbumRepository
{
    public static IQuery GetById(ISession session, int? id)
    {
        return session.CreateQuery("from Chinook.Domain.Entities.Album where Id = :id").SetParameter("id", (object?)id);
    }
}
```

FILE: AlbumRepository_GetById.hql | HqlQuery
```
from Chinook.Domain.Entities.Album where Id = :id
```

FILE: AlbumRepository_GetByArtistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class AlbumRepository
{
    public static IQuery GetByArtistId(ISession session, int id)
    {
        return session.CreateQuery("from Chinook.Domain.Entities.Album where ArtistId = :id").SetParameter("id", (object)id);
    }
}
```

FILE: AlbumRepository_GetByArtistId.hql | HqlQuery
```
from Chinook.Domain.Entities.Album where ArtistId = :id
```

FILE: ArtistRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class ArtistRepository
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery("from Chinook.Domain.Entities.Artist");
    }
}
```

FILE: ArtistRepository_GetAll.hql | HqlQuery
```
from Chinook.Domain.Entities.Artist
```

FILE: ArtistRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class ArtistRepository
{
    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery("from Chinook.Domain.Entities.Artist where Id = :id").SetParameter("id", (object)id);
    }
}
```

FILE: ArtistRepository_GetById.hql | HqlQuery
```
from Chinook.Domain.Entities.Artist where Id = :id
```

FILE: CustomerRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class CustomerRepository
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery("from Chinook.Domain.Entities.Customer");
    }
}
```

FILE: CustomerRepository_GetAll.hql | HqlQuery
```
from Chinook.Domain.Entities.Customer
```

FILE: CustomerRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class CustomerRepository
{
    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery("from Chinook.Domain.Entities.Customer where Id = :id").SetParameter("id", (object)id);
    }
}
```

FILE: CustomerRepository_GetById.hql | HqlQuery
```
from Chinook.Domain.Entities.Customer where Id = :id
```

FILE: CustomerRepository_GetBySupportRepId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class CustomerRepository
{
    public static IQuery GetBySupportRepId(ISession session, int id)
    {
        return session.CreateQuery("from Chinook.Domain.Entities.Customer where SupportRepId = :id").SetParameter("id", (object)id);
    }
}
```

FILE: CustomerRepository_GetBySupportRepId.hql | HqlQuery
```
from Chinook.Domain.Entities.Customer where SupportRepId = :id
```

FILE: EmployeeRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class EmployeeRepository
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery("from Chinook.Domain.Entities.Employee");
    }
}
```

FILE: EmployeeRepository_GetAll.hql | HqlQuery
```
from Chinook.Domain.Entities.Employee
```

FILE: EmployeeRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class EmployeeRepository
{
    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery("from Chinook.Domain.Entities.Employee where Id = :id").SetParameter("id", (object)id);
    }
}
```

FILE: EmployeeRepository_GetById.hql | HqlQuery
```
from Chinook.Domain.Entities.Employee where Id = :id
```

FILE: EmployeeRepository_GetReportsTo.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class EmployeeRepository
{
    public static IQuery GetReportsTo(ISession session, int id)
    {
        return session.CreateQuery("from Chinook.Domain.Entities.Employee where Id = :id").SetParameter("id", (object)id);
    }
}
```

FILE: EmployeeRepository_GetReportsTo.hql | HqlQuery
```
from Chinook.Domain.Entities.Employee where Id = :id
```

FILE: EmployeeRepository_GetDirectReports.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class EmployeeRepository
{
    public static IQuery GetDirectReports(ISession session, int id)
    {
        return session.CreateQuery("from Chinook.Domain.Entities.Employee where ReportsTo = :id").SetParameter("id", (object)id);
    }
}
```

FILE: EmployeeRepository_GetDirectReports.hql | HqlQuery
```
from Chinook.Domain.Entities.Employee where ReportsTo = :id
```

FILE: GenreRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class GenreRepository
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery("from Chinook.Domain.Entities.Genre");
    }
}
```

FILE: GenreRepository_GetAll.hql | HqlQuery
```
from Chinook.Domain.Entities.Genre
```

FILE: GenreRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class GenreRepository
{
    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery("from Chinook.Domain.Entities.Genre where Id = :id").SetParameter("id", (object)id);
    }
}
```

FILE: GenreRepository_GetById.hql | HqlQuery
```
from Chinook.Domain.Entities.Genre where Id = :id
```

FILE: InvoiceLineRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class InvoiceLineRepository
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery("from Chinook.Domain.Entities.InvoiceLine");
    }
}
```

FILE: InvoiceLineRepository_GetAll.hql | HqlQuery
```
from Chinook.Domain.Entities.InvoiceLine
```

FILE: InvoiceLineRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class InvoiceLineRepository
{
    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery("from Chinook.Domain.Entities.InvoiceLine where Id = :id").SetParameter("id", (object)id);
    }
}
```

FILE: InvoiceLineRepository_GetById.hql | HqlQuery
```
from Chinook.Domain.Entities.InvoiceLine where Id = :id
```

FILE: InvoiceLineRepository_GetByInvoiceId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class InvoiceLineRepository
{
    public static IQuery GetByInvoiceId(ISession session, int id)
    {
        return session.CreateQuery("from Chinook.Domain.Entities.InvoiceLine where InvoiceId = :id").SetParameter("id", (object)id);
    }
}
```

FILE: InvoiceLineRepository_GetByInvoiceId.hql | HqlQuery
```
from Chinook.Domain.Entities.InvoiceLine where InvoiceId = :id
```

FILE: InvoiceLineRepository_GetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class InvoiceLineRepository
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        return session.CreateQuery("from Chinook.Domain.Entities.InvoiceLine where TrackId = :id").SetParameter("id", (object)id);
    }
}
```

FILE: InvoiceLineRepository_GetByTrackId.hql | HqlQuery
```
from Chinook.Domain.Entities.InvoiceLine where TrackId = :id
```

FILE: InvoiceRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class InvoiceRepository
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery("from Chinook.Domain.Entities.Invoice");
    }
}
```

FILE: InvoiceRepository_GetAll.hql | HqlQuery
```
from Chinook.Domain.Entities.Invoice
```

FILE: InvoiceRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class InvoiceRepository
{
    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery("from Chinook.Domain.Entities.Invoice where Id = :id").SetParameter("id", (object)id);
    }
}
```

FILE: InvoiceRepository_GetById.hql | HqlQuery
```
from Chinook.Domain.Entities.Invoice where Id = :id
```

FILE: InvoiceRepository_GetByEmployeeId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class InvoiceRepository
{
    public static IQuery GetByEmployeeId(ISession session, int id)
    {
        return session.CreateQuery("from Chinook.Domain.Entities.Invoice i where i.CustomerId in (select c.Id from Chinook.Domain.Entities.Customer c where c.SupportRepId = 5)");
    }
}
```

FILE: InvoiceRepository_GetByEmployeeId.hql | HqlQuery
```
from Chinook.Domain.Entities.Invoice i where i.CustomerId in (select c.Id from Chinook.Domain.Entities.Customer c where c.SupportRepId = 5)
```

FILE: InvoiceRepository_GetByCustomerId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class InvoiceRepository
{
    public static IQuery GetByCustomerId(ISession session, int id)
    {
        return session.CreateQuery("from Chinook.Domain.Entities.Invoice where CustomerId = :id").SetParameter("id", (object)id);
    }
}
```

FILE: InvoiceRepository_GetByCustomerId.hql | HqlQuery
```
from Chinook.Domain.Entities.Invoice where CustomerId = :id
```

FILE: MediaTypeRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class MediaTypeRepository
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery("from Chinook.Domain.Entities.MediaType");
    }
}
```

FILE: MediaTypeRepository_GetAll.hql | HqlQuery
```
from Chinook.Domain.Entities.MediaType
```

FILE: MediaTypeRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class MediaTypeRepository
{
    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery("from Chinook.Domain.Entities.MediaType where Id = :id").SetParameter("id", (object)id);
    }
}
```

FILE: MediaTypeRepository_GetById.hql | HqlQuery
```
from Chinook.Domain.Entities.MediaType where Id = :id
```

FILE: PlaylistRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class PlaylistRepository
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery("from Chinook.Domain.Entities.Playlist");
    }
}
```

FILE: PlaylistRepository_GetAll.hql | HqlQuery
```
from Chinook.Domain.Entities.Playlist
```

FILE: PlaylistRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class PlaylistRepository
{
    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery("from Chinook.Domain.Entities.Playlist where Id = :id").SetParameter("id", (object)id);
    }
}
```

FILE: PlaylistRepository_GetById.hql | HqlQuery
```
from Chinook.Domain.Entities.Playlist where Id = :id
```

FILE: PlaylistRepository_GetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class PlaylistRepository
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        return session.CreateQuery("from Chinook.Domain.Entities.Playlist p where p.Id in (select pt.PlaylistId from Chinook.Domain.Entities.PlaylistTrack pt where pt.TrackId = :id)").SetParameter("id", (object)id);
    }
}
```

FILE: PlaylistRepository_GetByTrackId.hql | HqlQuery
```
from Chinook.Domain.Entities.Playlist p where p.Id in (select pt.PlaylistId from Chinook.Domain.Entities.PlaylistTrack pt where pt.TrackId = :id)
```

FILE: TrackRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery("from Chinook.Domain.Entities.Track");
    }
}
```

FILE: TrackRepository_GetAll.hql | HqlQuery
```
from Chinook.Domain.Entities.Track
```

FILE: TrackRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery("from Chinook.Domain.Entities.Track where Id = :id").SetParameter("id", (object)id);
    }
}
```

FILE: TrackRepository_GetById.hql | HqlQuery
```
from Chinook.Domain.Entities.Track where Id = :id
```

FILE: TrackRepository_GetByAlbumId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQuery GetByAlbumId(ISession session, int id)
    {
        return session.CreateQuery("from Chinook.Domain.Entities.Track where AlbumId = :id").SetParameter("id", (object)id);
    }
}
```

FILE: TrackRepository_GetByAlbumId.hql | HqlQuery
```
from Chinook.Domain.Entities.Track where AlbumId = :id
```

FILE: TrackRepository_GetByGenreId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQuery GetByGenreId(ISession session, int id)
    {
        return session.CreateQuery("from Chinook.Domain.Entities.Track where GenreId = :id").SetParameter("id", (object)id);
    }
}
```

FILE: TrackRepository_GetByGenreId.hql | HqlQuery
```
from Chinook.Domain.Entities.Track where GenreId = :id
```

FILE: TrackRepository_GetByMediaTypeId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQuery GetByMediaTypeId(ISession session, int id)
    {
        return session.CreateQuery("from Chinook.Domain.Entities.Track where MediaTypeId = :id").SetParameter("id", (object)id);
    }
}
```

FILE: TrackRepository_GetByMediaTypeId.hql | HqlQuery
```
from Chinook.Domain.Entities.Track where MediaTypeId = :id
```

FILE: TrackRepository_GetByPlaylistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQuery GetByPlaylistId(ISession session, int id)
    {
        return session.CreateQuery("from Chinook.Domain.Entities.Track t where t.Id in (select pt.TrackId from Chinook.Domain.Entities.PlaylistTrack pt where pt.PlaylistId = :id)").SetParameter("id", (object)id);
    }
}
```

FILE: TrackRepository_GetByPlaylistId.hql | HqlQuery
```
from Chinook.Domain.Entities.Track t where t.Id in (select pt.TrackId from Chinook.Domain.Entities.PlaylistTrack pt where pt.PlaylistId = :id)
```

FILE: TrackRepository_GetByArtistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQuery GetByArtistId(ISession session, int id)
    {
        return session.CreateQuery("from Chinook.Domain.Entities.Track t where t.AlbumId in (select a.Id from Chinook.Domain.Entities.Album a where a.ArtistId = 5)");
    }
}
```

FILE: TrackRepository_GetByArtistId.hql | HqlQuery
```
from Chinook.Domain.Entities.Track t where t.AlbumId in (select a.Id from Chinook.Domain.Entities.Album a where a.ArtistId = 5)
```

FILE: TrackRepository_GetByInvoiceId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQuery GetByInvoiceId(ISession session, int id)
    {
        return session.CreateQuery("from Chinook.Domain.Entities.Track t where t.Id in (select il.TrackId from Chinook.Domain.Entities.InvoiceLine il where il.InvoiceId = :id)").SetParameter("id", (object)id);
    }
}
```

FILE: TrackRepository_GetByInvoiceId.hql | HqlQuery
```
from Chinook.Domain.Entities.Track t where t.Id in (select il.TrackId from Chinook.Domain.Entities.InvoiceLine il where il.InvoiceId = :id)
```

REPORT:
```json
{
  "model": "OpenAI GPT-5.2",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The repository query methods are translated into query files named by repository and method; the query classes are partial static classes so the repository class names are preserved while each file holds one query method.",
    "Navigation properties are kept on the entity classes but not mapped; the repository queries use scalar foreign-key properties and explicit HQL subqueries over the mapped tables.",
    "The hard-coded SupportRepId value 5 in InvoiceRepository.GetByEmployeeId and the hard-coded ArtistId value 5 in TrackRepository.GetByArtistId are preserved, including the unused id parameters.",
    "PlaylistTrack overrides Equals and GetHashCode because NHibernate requires that for a composite-id class."
  ]
}
```