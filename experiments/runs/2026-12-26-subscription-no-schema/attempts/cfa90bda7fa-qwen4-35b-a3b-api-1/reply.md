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
namespace Chinook.Domain.Entities;

public class PlaylistTrack
{
    public virtual int PlaylistId { get; set; }
    public virtual int TrackId { get; set; }

    public virtual Playlist Playlist { get; set; }
    public virtual Track Track { get; set; }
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" auto-import="true" default-lazy="true">

  <class name="Chinook.Domain.Entities.Album" table="{{schema}}.Album">
    <id name="Id" column="Id" type="Int32">
      <generator class="native" />
    </id>
    <property name="Title" type="String" length="160" not-null="true" />
    <property name="ArtistId" type="Int32" />
    <many-to-one name="Artist" column="ArtistId" class="Chinook.Domain.Entities.Artist" lazy="proxy" />
    <bag name="Tracks" inverse="true">
      <key column="AlbumId" />
      <one-to-many class="Chinook.Domain.Entities.Track" />
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.Artist" table="{{schema}}.Artist">
    <id name="Id" column="Id" type="Int32">
      <generator class="native" />
    </id>
    <property name="Name" type="String" length="120" />
    <bag name="Albums" inverse="true">
      <key column="ArtistId" />
      <one-to-many class="Chinook.Domain.Entities.Album" />
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.Customer" table="{{schema}}.Customer">
    <id name="Id" column="Id" type="Int32">
      <generator class="native" />
    </id>
    <property name="FirstName" type="String" length="40" not-null="true" />
    <property name="LastName" type="String" length="20" not-null="true" />
    <property name="Company" type="String" length="80" />
    <property name="Address" type="String" length="70" />
    <property name="City" type="String" length="40" />
    <property name="State" type="String" length="40" />
    <property name="Country" type="String" length="40" />
    <property name="PostalCode" type="String" length="10" />
    <property name="Phone" type="String" length="24" />
    <property name="Fax" type="String" length="24" />
    <property name="Email" type="String" length="60" not-null="true" />
    <property name="SupportRepId" type="Int32" />
    <many-to-one name="SupportRep" column="SupportRepId" class="Chinook.Domain.Entities.Employee" lazy="proxy" />
    <bag name="Invoices" inverse="true">
      <key column="CustomerId" />
      <one-to-many class="Chinook.Domain.Entities.Invoice" />
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.Employee" table="{{schema}}.Employee">
    <id name="Id" column="Id" type="Int32">
      <generator class="native" />
    </id>
    <property name="LastName" type="String" length="20" not-null="true" />
    <property name="FirstName" type="String" length="20" not-null="true" />
    <property name="Title" type="String" length="30" />
    <property name="ReportsTo" type="Int32" />
    <property name="BirthDate" type="DateTime" />
    <property name="HireDate" type="DateTime" />
    <property name="Address" type="String" length="70" />
    <property name="City" type="String" length="40" />
    <property name="State" type="String" length="40" />
    <property name="Country" type="String" length="40" />
    <property name="PostalCode" type="String" length="10" />
    <property name="Phone" type="String" length="24" />
    <property name="Fax" type="String" length="24" />
    <property name="Email" type="String" length="60" />
    <many-to-one name="ReportsToNavigation" column="ReportsTo" class="Chinook.Domain.Entities.Employee" lazy="proxy" />
    <bag name="Customers" inverse="true">
      <key column="SupportRepId" />
      <one-to-many class="Chinook.Domain.Entities.Customer" />
    </bag>
    <bag name="InverseReportsToNavigation" inverse="true">
      <key column="ReportsTo" />
      <one-to-many class="Chinook.Domain.Entities.Employee" />
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.Genre" table="{{schema}}.Genre">
    <id name="Id" column="Id" type="Int32">
      <generator class="native" />
    </id>
    <property name="Name" type="String" length="120" />
    <bag name="Tracks" inverse="true">
      <key column="GenreId" />
      <one-to-many class="Chinook.Domain.Entities.Track" />
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.Invoice" table="{{schema}}.Invoice">
    <id name="Id" column="Id" type="Int32">
      <generator class="native" />
    </id>
    <property name="CustomerId" type="Int32" />
    <property name="InvoiceDate" type="DateTime" />
    <property name="BillingAddress" type="String" length="70" />
    <property name="BillingCity" type="String" length="40" />
    <property name="BillingState" type="String" length="40" />
    <property name="BillingCountry" type="String" length="40" />
    <property name="BillingPostalCode" type="String" length="10" />
    <property name="Total" type="Decimal" precision="10" scale="2" />
    <many-to-one name="Customer" column="CustomerId" class="Chinook.Domain.Entities.Customer" lazy="proxy" />
    <bag name="InvoiceLines" inverse="true">
      <key column="InvoiceId" />
      <one-to-many class="Chinook.Domain.Entities.InvoiceLine" />
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.InvoiceLine" table="{{schema}}.InvoiceLine">
    <id name="Id" column="Id" type="Int32">
      <generator class="native" />
    </id>
    <property name="InvoiceId" type="Int32" />
    <property name="TrackId" type="Int32" />
    <property name="UnitPrice" type="Decimal" precision="10" scale="2" />
    <property name="Quantity" type="Int32" />
    <many-to-one name="Invoice" column="InvoiceId" class="Chinook.Domain.Entities.Invoice" lazy="proxy" />
    <many-to-one name="Track" column="TrackId" class="Chinook.Domain.Entities.Track" lazy="proxy" />
  </class>

  <class name="Chinook.Domain.Entities.MediaType" table="{{schema}}.MediaType">
    <id name="Id" column="Id" type="Int32">
      <generator class="native" />
    </id>
    <property name="Name" type="String" length="120" />
    <bag name="Tracks" inverse="true">
      <key column="MediaTypeId" />
      <one-to-many class="Chinook.Domain.Entities.Track" />
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.Playlist" table="{{schema}}.Playlist">
    <id name="Id" column="Id" type="Int32">
      <generator class="native" />
    </id>
    <property name="Name" type="String" length="120" />
    <bag name="PlaylistTracks" inverse="true">
      <key column="PlaylistId" />
      <one-to-many class="Chinook.Domain.Entities.PlaylistTrack" />
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.PlaylistTrack" table="{{schema}}.PlaylistTrack">
    <composite-id>
      <key-property name="PlaylistId" column="PlaylistId" type="Int32" />
      <key-property name="TrackId" column="TrackId" type="Int32" />
    </composite-id>
    <many-to-one name="Playlist" column="PlaylistId" class="Chinook.Domain.Entities.Playlist" lazy="proxy" />
    <many-to-one name="Track" column="TrackId" class="Chinook.Domain.Entities.Track" lazy="proxy" />
  </class>

  <class name="Chinook.Domain.Entities.Track" table="{{schema}}.Track">
    <id name="Id" column="Id" type="Int32">
      <generator class="native" />
    </id>
    <property name="Name" type="String" length="200" not-null="true" />
    <property name="AlbumId" type="Int32" />
    <property name="MediaTypeId" type="Int32" />
    <property name="GenreId" type="Int32" />
    <property name="Composer" type="String" length="220" />
    <property name="Milliseconds" type="Int32" />
    <property name="Bytes" type="Int32" />
    <property name="UnitPrice" type="Decimal" precision="10" scale="2" />
    <many-to-one name="Album" column="AlbumId" class="Chinook.Domain.Entities.Album" lazy="proxy" />
    <many-to-one name="Genre" column="GenreId" class="Chinook.Domain.Entities.Genre" lazy="proxy" />
    <many-to-one name="MediaType" column="MediaTypeId" class="Chinook.Domain.Entities.MediaType" lazy="proxy" />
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

FILE: AlbumRepository.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumRepository
{
    public static IQuery GetAll(ISession session) =>
        session.CreateQuery("from Album a");

    public static IQuery GetById(ISession session, int? id)
    {
        var query = session.CreateQuery("from Album a where a.Id = :id");
        if (id.HasValue)
        {
            query.SetParameter("id", id.Value);
        }
        else
        {
            query.SetParameter("id", 0);
        }
        return query;
    }

    public static IQuery GetByArtistId(ISession session, int id) =>
        session.CreateQuery("from Album a where a.ArtistId = :id")
            .SetParameter("id", id);
}
```

FILE: AlbumRepository_GetAll.hql | HqlQuery
```
from Album a
```

FILE: AlbumRepository_GetById.hql | HqlQuery
```
from Album a where a.Id = :id
```

FILE: AlbumRepository_GetByArtistId.hql | HqlQuery
```
from Album a where a.ArtistId = :id
```

FILE: ArtistRepository.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class ArtistRepository
{
    public static IQuery GetAll(ISession session) =>
        session.CreateQuery("from Artist a");

    public static IQuery GetById(ISession session, int id) =>
        session.CreateQuery("from Artist a where a.Id = :id")
            .SetParameter("id", id);
}
```

FILE: ArtistRepository_GetAll.hql | HqlQuery
```
from Artist a
```

FILE: ArtistRepository_GetById.hql | HqlQuery
```
from Artist a where a.Id = :id
```

FILE: CustomerRepository.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerRepository
{
    public static IQuery GetAll(ISession session) =>
        session.CreateQuery("from Customer c");

    public static IQuery GetById(ISession session, int id) =>
        session.CreateQuery("from Customer c where c.Id = :id")
            .SetParameter("id", id);

    public static IQuery GetBySupportRepId(ISession session, int id) =>
        session.CreateQuery("from Customer c where c.SupportRepId = :id")
            .SetParameter("id", id);
}
```

FILE: CustomerRepository_GetAll.hql | HqlQuery
```
from Customer c
```

FILE: CustomerRepository_GetById.hql | HqlQuery
```
from Customer c where c.Id = :id
```

FILE: CustomerRepository_GetBySupportRepId.hql | HqlQuery
```
from Customer c where c.SupportRepId = :id
```

FILE: EmployeeRepository.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeRepository
{
    public static IQuery GetAll(ISession session) =>
        session.CreateQuery("from Employee e");

    public static IQuery GetById(ISession session, int id) =>
        session.CreateQuery("from Employee e where e.Id = :id")
            .SetParameter("id", id);

    public static IQuery GetReportsTo(ISession session, int id) =>
        session.CreateQuery("from Employee e where e.Id = :id")
            .SetParameter("id", id);

    public static IQuery GetDirectReports(ISession session, int id) =>
        session.CreateQuery("from Employee e where e.ReportsTo = :id")
            .SetParameter("id", id);
}
```

FILE: EmployeeRepository_GetAll.hql | HqlQuery
```
from Employee e
```

FILE: EmployeeRepository_GetById.hql | HqlQuery
```
from Employee e where e.Id = :id
```

FILE: EmployeeRepository_GetReportsTo.hql | HqlQuery
```
from Employee e where e.Id = :id
```

FILE: EmployeeRepository_GetDirectReports.hql | HqlQuery
```
from Employee e where e.ReportsTo = :id
```

FILE: GenreRepository.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class GenreRepository
{
    public static IQuery GetAll(ISession session) =>
        session.CreateQuery("from Genre g");

    public static IQuery GetById(ISession session, int id) =>
        session.CreateQuery("from Genre g where g.Id = :id")
            .SetParameter("id", id);
}
```

FILE: GenreRepository_GetAll.hql | HqlQuery
```
from Genre g
```

FILE: GenreRepository_GetById.hql | HqlQuery
```
from Genre g where g.Id = :id
```

FILE: InvoiceLineRepository.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepository
{
    public static IQuery GetAll(ISession session) =>
        session.CreateQuery("from InvoiceLine il");

    public static IQuery GetById(ISession session, int id) =>
        session.CreateQuery("from InvoiceLine il where il.Id = :id")
            .SetParameter("id", id);

    public static IQuery GetByInvoiceId(ISession session, int id) =>
        session.CreateQuery("from InvoiceLine il where il.InvoiceId = :id")
            .SetParameter("id", id);

    public static IQuery GetByTrackId(ISession session, int id) =>
        session.CreateQuery("from InvoiceLine il where il.TrackId = :id")
            .SetParameter("id", id);
}
```

FILE: InvoiceLineRepository_GetAll.hql | HqlQuery
```
from InvoiceLine il
```

FILE: InvoiceLineRepository_GetById.hql | HqlQuery
```
from InvoiceLine il where il.Id = :id
```

FILE: InvoiceLineRepository_GetByInvoiceId.hql | HqlQuery
```
from InvoiceLine il where il.InvoiceId = :id
```

FILE: InvoiceLineRepository_GetByTrackId.hql | HqlQuery
```
from InvoiceLine il where il.TrackId = :id
```

FILE: InvoiceRepository.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceRepository
{
    public static IQuery GetAll(ISession session) =>
        session.CreateQuery("from Invoice i");

    public static IQuery GetById(ISession session, int id) =>
        session.CreateQuery("from Invoice i where i.Id = :id")
            .SetParameter("id", id);

    public static IQuery GetByEmployeeId(ISession session, int id) =>
        session.CreateQuery("from Invoice i where exists (select c.Id from Customer c where c.Id = i.CustomerId and c.SupportRepId = 5)");

    public static IQuery GetByCustomerId(ISession session, int id) =>
        session.CreateQuery("from Invoice i where i.CustomerId = :id")
            .SetParameter("id", id);
}
```

FILE: InvoiceRepository_GetAll.hql | HqlQuery
```
from Invoice i
```

FILE: InvoiceRepository_GetById.hql | HqlQuery
```
from Invoice i where i.Id = :id
```

FILE: InvoiceRepository_GetByEmployeeId.hql | HqlQuery
```
from Invoice i where exists (select c.Id from Customer c where c.Id = i.CustomerId and c.SupportRepId = 5)
```

FILE: InvoiceRepository_GetByCustomerId.hql | HqlQuery
```
from Invoice i where i.CustomerId = :id
```

FILE: MediaTypeRepository.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepository
{
    public static IQuery GetAll(ISession session) =>
        session.CreateQuery("from MediaType m");

    public static IQuery GetById(ISession session, int id) =>
        session.CreateQuery("from MediaType m where m.Id = :id")
            .SetParameter("id", id);
}
```

FILE: MediaTypeRepository_GetAll.hql | HqlQuery
```
from MediaType m
```

FILE: MediaTypeRepository_GetById.hql | HqlQuery
```
from MediaType m where m.Id = :id
```

FILE: PlaylistRepository.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistRepository
{
    public static IQuery GetAll(ISession session) =>
        session.CreateQuery("from Playlist p");

    public static IQuery GetById(ISession session, int id) =>
        session.CreateQuery("from Playlist p where p.Id = :id")
            .SetParameter("id", id);

    public static IQuery GetByTrackId(ISession session, int id) =>
        session.CreateQuery("from Playlist p where exists (select pt.PlaylistId from PlaylistTrack pt where pt.TrackId = :id and pt.PlaylistId = p.Id)")
            .SetParameter("id", id);
}
```

FILE: PlaylistRepository_GetAll.hql | HqlQuery
```
from Playlist p
```

FILE: PlaylistRepository_GetById.hql | HqlQuery
```
from Playlist p where p.Id = :id
```

FILE: PlaylistRepository_GetByTrackId.hql | HqlQuery
```
from Playlist p where exists (select pt.PlaylistId from PlaylistTrack pt where pt.TrackId = :id and pt.PlaylistId = p.Id)
```

FILE: TrackRepository.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepository
{
    public static IQuery GetAll(ISession session) =>
        session.CreateQuery("from Track t");

    public static IQuery GetById(ISession session, int id) =>
        session.CreateQuery("from Track t where t.Id = :id")
            .SetParameter("id", id);

    public static IQuery GetByAlbumId(ISession session, int id) =>
        session.CreateQuery("from Track t where t.AlbumId = :id")
            .SetParameter("id", id);

    public static IQuery GetByGenreId(ISession session, int id) =>
        session.CreateQuery("from Track t where t.GenreId = :id")
            .SetParameter("id", id);

    public static IQuery GetByMediaTypeId(ISession session, int id) =>
        session.CreateQuery("from Track t where t.MediaTypeId = :id")
            .SetParameter("id", id);

    public static IQuery GetByPlaylistId(ISession session, int id) =>
        session.CreateQuery("from Track t where exists (select pt.TrackId from PlaylistTrack pt where pt.TrackId = t.Id and pt.PlaylistId = :id)")
            .SetParameter("id", id);

    public static IQuery GetByArtistId(ISession session, int id) =>
        session.CreateQuery("from Track t where exists (select a.Id from Album a where a.Id = t.AlbumId and a.ArtistId = 5)");

    public static IQuery GetByInvoiceId(ISession session, int id) =>
        session.CreateQuery("from Track t where exists (select il.TrackId from InvoiceLine il where il.InvoiceId = :id and il.TrackId = t.Id)")
            .SetParameter("id", id);
}
```

FILE: TrackRepository_GetAll.hql | HqlQuery
```
from Track t
```

FILE: TrackRepository_GetById.hql | HqlQuery
```
from Track t where t.Id = :id
```

FILE: TrackRepository_GetByAlbumId.hql | HqlQuery
```
from Track t where t.AlbumId = :id
```

FILE: TrackRepository_GetByGenreId.hql | HqlQuery
```
from Track t where t.GenreId = :id
```

FILE: TrackRepository_GetByMediaTypeId.hql | HqlQuery
```
from Track t where t.MediaTypeId = :id
```

FILE: TrackRepository_GetByPlaylistId.hql | HqlQuery
```
from Track t where exists (select pt.TrackId from PlaylistTrack pt where pt.TrackId = t.Id and pt.PlaylistId = :id)
```

FILE: TrackRepository_GetByArtistId.hql | HqlQuery
```
from Track t where exists (select a.Id from Album a where a.Id = t.AlbumId and a.ArtistId = 5)
```

FILE: TrackRepository_GetByInvoiceId.hql | HqlQuery
```
from Track t where exists (select il.TrackId from InvoiceLine il where il.InvoiceId = :id and il.TrackId = t.Id)
```

REPORT:

```json
{
  "model": "Claude (Anthropic) - Claude Opus 4.1; the runtime does not expose an exact version string to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Column names follow the EF Core conventions of the input: every property name is also the column name (Id, ArtistId, Title, ...) and the table name is the entity's ToTable name (Album, Artist, ...). The input configures no column names, so this is the only mapping EF itself would use; the classic Chinook names (AlbumId, TrackId, ...) are therefore not used.",
    "Every table is written as {{schema}}.<Table> in the mapping, as required; the placeholder is left literal in the XML.",
    "ChinookContext.cs is not translated into C# code: the rules forbid a session factory, configuration or connection string, so its model (tables, keys, lengths, column types, associations) is expressed entirely in Chinook.hbm.xml.",
    "The IConvertModel<,> interface, the *ApiModel types and the Convert/ConvertAsync methods are dropped from the entity classes, because those types do not exist in the caller's project (only NHibernate and the implicit usings are referenced). All other members and names are kept.",
    "One query class per repository, named as in the input (AlbumRepository, ArtistRepository, ...), holding all of that repository's query methods, because the input's queries are grouped per repository; every method has the required signature public static IQuery Method(ISession session, ...).",
    "Query files use the namespace of the entity classes (Chinook.Domain.Entities) as the rules require, although the input's repositories live in Chinook.DataEFCore.Repositories.",
    "HQL files are named <RepositoryClass>_<Method>.hql instead of <Method>.hql, because method names (GetAll, GetById, ...) repeat across repositories and file names must be unique.",
    "EF Core's FindAsync is a key lookup, not a query; it is translated as an HQL select by key (from X x where x.Id = :id), which returns the same row as a one-element list and returns no row when the key is absent.",
    "Album.GetById takes int? as in the input. NHibernate cannot always bind a null parameter, so when the argument is null the parameter is set to 0, a key no row carries; this reproduces FindAsync(null) returning nothing. Non-null arguments are bound normally.",
    "AsNoTrackingWithIdentityResolution is not reproduced: the session is supplied by the caller and the required method body is only session.CreateQuery(hql) with the parameters set. The rows returned are identical; only the tracking behaviour of the returned entities may differ.",
    "InvoiceRepository.GetByEmployeeId and TrackRepository.GetByArtistId keep the hard-coded SupportRepId = 5 / ArtistId = 5 of the source LINQ and ignore their 'id' parameter, so that they return exactly the same rows as the Entity Framework version; the parameter is kept in the signature and left unset (NHibernate rejects parameters that the HQL does not declare).",
    "PlaylistTrack is mapped with an inline <composite-id> over PlaylistId and TrackId, because the input has no separate identifier class and the table's primary key is that pair.",
    "Foreign keys are mapped both as a scalar property (ArtistId, CustomerId, ...) and as a many-to-one navigation on the same column, exactly as the EF model does; no cascade, delete behaviour or not-null constraint on associations is declared, since no write path exists in the input's query set.",
    "Identifiers use <generator class=\"native\"/> (SQL Server identity), which mirrors EF's identity keys and is irrelevant for the read-only queries.",
    "No ORDER BY is added: none of the source queries order their results, so the row sets match.",
    "Nullable reference type warnings (CS8618) for non-nullable navigation properties declared as in the input are assumed not to be errors in the caller's build."
  ]
}
```