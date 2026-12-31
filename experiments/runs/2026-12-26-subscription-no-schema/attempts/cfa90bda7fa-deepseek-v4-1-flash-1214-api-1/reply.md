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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="Chinook.Domain.Entities.Album" table="Album" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="identity" />
    </id>
    <property name="Title" column="Title" not-null="true" length="160" />
    <property name="ArtistId" column="ArtistId" not-null="true" insert="false" update="false" />
    <many-to-one name="Artist" column="ArtistId" class="Chinook.Domain.Entities.Artist" not-null="true" />
    <bag name="Tracks" inverse="true">
      <key column="AlbumId" />
      <one-to-many class="Chinook.Domain.Entities.Track" />
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.Artist" table="Artist" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" length="120" />
    <bag name="Albums" inverse="true">
      <key column="ArtistId" />
      <one-to-many class="Chinook.Domain.Entities.Album" />
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.Customer" table="Customer" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="identity" />
    </id>
    <property name="FirstName" column="FirstName" not-null="true" length="40" />
    <property name="LastName" column="LastName" not-null="true" length="20" />
    <property name="Company" column="Company" length="80" />
    <property name="Address" column="Address" length="70" />
    <property name="City" column="City" length="40" />
    <property name="State" column="State" length="40" />
    <property name="Country" column="Country" length="40" />
    <property name="PostalCode" column="PostalCode" length="10" />
    <property name="Phone" column="Phone" length="24" />
    <property name="Fax" column="Fax" length="24" />
    <property name="Email" column="Email" not-null="true" length="60" />
    <property name="SupportRepId" column="SupportRepId" insert="false" update="false" />
    <many-to-one name="SupportRep" column="SupportRepId" class="Chinook.Domain.Entities.Employee" />
    <bag name="Invoices" inverse="true">
      <key column="CustomerId" />
      <one-to-many class="Chinook.Domain.Entities.Invoice" />
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.Employee" table="Employee" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="identity" />
    </id>
    <property name="LastName" column="LastName" not-null="true" length="20" />
    <property name="FirstName" column="FirstName" not-null="true" length="20" />
    <property name="Title" column="Title" length="30" />
    <property name="ReportsTo" column="ReportsTo" insert="false" update="false" />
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
    <many-to-one name="ReportsToNavigation" column="ReportsTo" class="Chinook.Domain.Entities.Employee" />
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
    <id name="Id" column="Id">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" length="120" />
    <bag name="Tracks" inverse="true">
      <key column="GenreId" />
      <one-to-many class="Chinook.Domain.Entities.Track" />
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.Invoice" table="Invoice" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="identity" />
    </id>
    <property name="CustomerId" column="CustomerId" not-null="true" insert="false" update="false" />
    <property name="InvoiceDate" column="InvoiceDate" not-null="true" />
    <property name="BillingAddress" column="BillingAddress" length="70" />
    <property name="BillingCity" column="BillingCity" length="40" />
    <property name="BillingState" column="BillingState" length="40" />
    <property name="BillingCountry" column="BillingCountry" length="40" />
    <property name="BillingPostalCode" column="BillingPostalCode" length="10" />
    <property name="Total" column="Total" not-null="true" precision="10" scale="2" />
    <many-to-one name="Customer" column="CustomerId" class="Chinook.Domain.Entities.Customer" not-null="true" />
    <bag name="InvoiceLines" inverse="true">
      <key column="InvoiceId" />
      <one-to-many class="Chinook.Domain.Entities.InvoiceLine" />
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.InvoiceLine" table="InvoiceLine" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="identity" />
    </id>
    <property name="InvoiceId" column="InvoiceId" not-null="true" insert="false" update="false" />
    <property name="TrackId" column="TrackId" not-null="true" insert="false" update="false" />
    <property name="UnitPrice" column="UnitPrice" not-null="true" precision="10" scale="2" />
    <property name="Quantity" column="Quantity" not-null="true" />
    <many-to-one name="Invoice" column="InvoiceId" class="Chinook.Domain.Entities.Invoice" not-null="true" />
    <many-to-one name="Track" column="TrackId" class="Chinook.Domain.Entities.Track" not-null="true" />
  </class>

  <class name="Chinook.Domain.Entities.MediaType" table="MediaType" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" length="120" />
    <bag name="Tracks" inverse="true">
      <key column="MediaTypeId" />
      <one-to-many class="Chinook.Domain.Entities.Track" />
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.Playlist" table="Playlist" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" length="120" />
    <bag name="PlaylistTracks" inverse="true">
      <key column="PlaylistId" />
      <one-to-many class="Chinook.Domain.Entities.PlaylistTrack" />
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.PlaylistTrack" table="PlaylistTrack" schema="{{schema}}">
    <composite-id>
      <key-property name="PlaylistId" column="PlaylistId" />
      <key-property name="TrackId" column="TrackId" />
    </composite-id>
    <many-to-one name="Playlist" column="PlaylistId" class="Chinook.Domain.Entities.Playlist" insert="false" update="false" not-null="true" />
    <many-to-one name="Track" column="TrackId" class="Chinook.Domain.Entities.Track" insert="false" update="false" not-null="true" />
  </class>

  <class name="Chinook.Domain.Entities.Track" table="Track" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" not-null="true" length="200" />
    <property name="AlbumId" column="AlbumId" insert="false" update="false" />
    <property name="MediaTypeId" column="MediaTypeId" not-null="true" insert="false" update="false" />
    <property name="GenreId" column="GenreId" insert="false" update="false" />
    <property name="Composer" column="Composer" length="220" />
    <property name="Milliseconds" column="Milliseconds" not-null="true" />
    <property name="Bytes" column="Bytes" />
    <property name="UnitPrice" column="UnitPrice" not-null="true" precision="10" scale="2" />
    <many-to-one name="Album" column="AlbumId" class="Chinook.Domain.Entities.Album" />
    <many-to-one name="Genre" column="GenreId" class="Chinook.Domain.Entities.Genre" />
    <many-to-one name="MediaType" column="MediaTypeId" class="Chinook.Domain.Entities.MediaType" not-null="true" />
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

FILE: AlbumRepository_GetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class AlbumRepository
{
    public static IQueryable<Album> GetAll(ISession session)
    {
        return session.Query<Album>();
    }
}
```

FILE: AlbumRepository_GetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class AlbumRepository
{
    public static IQueryable<Album> GetById(ISession session, int? id)
    {
        return session.Query<Album>().Where(a => a.Id == id);
    }
}
```

FILE: AlbumRepository_GetByArtistId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class AlbumRepository
{
    public static IQueryable<Album> GetByArtistId(ISession session, int id)
    {
        return session.Query<Album>().Where(a => a.ArtistId == id);
    }
}
```

FILE: ArtistRepository_GetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class ArtistRepository
{
    public static IQueryable<Artist> GetAll(ISession session)
    {
        return session.Query<Artist>();
    }
}
```

FILE: ArtistRepository_GetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class ArtistRepository
{
    public static IQueryable<Artist> GetById(ISession session, int id)
    {
        return session.Query<Artist>().Where(a => a.Id == id);
    }
}
```

FILE: CustomerRepository_GetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class CustomerRepository
{
    public static IQueryable<Customer> GetAll(ISession session)
    {
        return session.Query<Customer>();
    }
}
```

FILE: CustomerRepository_GetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class CustomerRepository
{
    public static IQueryable<Customer> GetById(ISession session, int id)
    {
        return session.Query<Customer>().Where(a => a.Id == id);
    }
}
```

FILE: CustomerRepository_GetBySupportRepId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class CustomerRepository
{
    public static IQueryable<Customer> GetBySupportRepId(ISession session, int id)
    {
        return session.Query<Customer>().Where(a => a.SupportRepId == id);
    }
}
```

FILE: EmployeeRepository_GetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class EmployeeRepository
{
    public static IQueryable<Employee> GetAll(ISession session)
    {
        return session.Query<Employee>();
    }
}
```

FILE: EmployeeRepository_GetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class EmployeeRepository
{
    public static IQueryable<Employee> GetById(ISession session, int id)
    {
        return session.Query<Employee>().Where(e => e.Id == id);
    }
}
```

FILE: EmployeeRepository_GetReportsTo.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class EmployeeRepository
{
    public static IQueryable<Employee> GetReportsTo(ISession session, int id)
    {
        return session.Query<Employee>().Where(e => e.Id == id);
    }
}
```

FILE: EmployeeRepository_GetDirectReports.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class EmployeeRepository
{
    public static IQueryable<Employee> GetDirectReports(ISession session, int id)
    {
        return session.Query<Employee>().Where(e => e.ReportsTo == id);
    }
}
```

FILE: GenreRepository_GetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class GenreRepository
{
    public static IQueryable<Genre> GetAll(ISession session)
    {
        return session.Query<Genre>();
    }
}
```

FILE: GenreRepository_GetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class GenreRepository
{
    public static IQueryable<Genre> GetById(ISession session, int id)
    {
        return session.Query<Genre>().Where(g => g.Id == id);
    }
}
```

FILE: InvoiceLineRepository_GetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class InvoiceLineRepository
{
    public static IQueryable<InvoiceLine> GetAll(ISession session)
    {
        return session.Query<InvoiceLine>();
    }
}
```

FILE: InvoiceLineRepository_GetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class InvoiceLineRepository
{
    public static IQueryable<InvoiceLine> GetById(ISession session, int id)
    {
        return session.Query<InvoiceLine>().Where(a => a.Id == id);
    }
}
```

FILE: InvoiceLineRepository_GetByInvoiceId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class InvoiceLineRepository
{
    public static IQueryable<InvoiceLine> GetByInvoiceId(ISession session, int id)
    {
        return session.Query<InvoiceLine>().Where(a => a.InvoiceId == id);
    }
}
```

FILE: InvoiceLineRepository_GetByTrackId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class InvoiceLineRepository
{
    public static IQueryable<InvoiceLine> GetByTrackId(ISession session, int id)
    {
        return session.Query<InvoiceLine>().Where(a => a.TrackId == id);
    }
}
```

FILE: InvoiceRepository_GetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class InvoiceRepository
{
    public static IQueryable<Invoice> GetAll(ISession session)
    {
        return session.Query<Invoice>();
    }
}
```

FILE: InvoiceRepository_GetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class InvoiceRepository
{
    public static IQueryable<Invoice> GetById(ISession session, int id)
    {
        return session.Query<Invoice>().Where(i => i.Id == id);
    }
}
```

FILE: InvoiceRepository_GetByEmployeeId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class InvoiceRepository
{
    public static IQuery GetByEmployeeId(ISession session, int id)
    {
        return session.CreateQuery("from Invoice i where i.CustomerId in (select c.Id from Customer c where c.SupportRepId = 5)");
    }
}
```

FILE: InvoiceRepository_GetByEmployeeId.hql | HqlQuery
```hql
from Invoice i where i.CustomerId in (select c.Id from Customer c where c.SupportRepId = 5)
```

FILE: InvoiceRepository_GetByCustomerId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class InvoiceRepository
{
    public static IQueryable<Invoice> GetByCustomerId(ISession session, int id)
    {
        return session.Query<Invoice>().Where(i => i.CustomerId == id);
    }
}
```

FILE: MediaTypeRepository_GetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class MediaTypeRepository
{
    public static IQueryable<MediaType> GetAll(ISession session)
    {
        return session.Query<MediaType>();
    }
}
```

FILE: MediaTypeRepository_GetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class MediaTypeRepository
{
    public static IQueryable<MediaType> GetById(ISession session, int id)
    {
        return session.Query<MediaType>().Where(m => m.Id == id);
    }
}
```

FILE: PlaylistRepository_GetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class PlaylistRepository
{
    public static IQueryable<Playlist> GetAll(ISession session)
    {
        return session.Query<Playlist>();
    }
}
```

FILE: PlaylistRepository_GetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class PlaylistRepository
{
    public static IQueryable<Playlist> GetById(ISession session, int id)
    {
        return session.Query<Playlist>().Where(p => p.Id == id);
    }
}
```

FILE: PlaylistRepository_GetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class PlaylistRepository
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        return session.CreateQuery("from Playlist p where p.Id in (select pt.PlaylistId from PlaylistTrack pt where pt.TrackId = :id)")
            .SetParameter("id", id);
    }
}
```

FILE: PlaylistRepository_GetByTrackId.hql | HqlQuery
```hql
from Playlist p where p.Id in (select pt.PlaylistId from PlaylistTrack pt where pt.TrackId = :id)
```

FILE: TrackRepository_GetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQueryable<Track> GetAll(ISession session)
    {
        return session.Query<Track>();
    }
}
```

FILE: TrackRepository_GetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQueryable<Track> GetById(ISession session, int id)
    {
        return session.Query<Track>().Where(t => t.Id == id);
    }
}
```

FILE: TrackRepository_GetByAlbumId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQueryable<Track> GetByAlbumId(ISession session, int id)
    {
        return session.Query<Track>().Where(a => a.AlbumId == id);
    }
}
```

FILE: TrackRepository_GetByGenreId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQueryable<Track> GetByGenreId(ISession session, int id)
    {
        return session.Query<Track>().Where(a => a.GenreId == id);
    }
}
```

FILE: TrackRepository_GetByMediaTypeId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQueryable<Track> GetByMediaTypeId(ISession session, int id)
    {
        return session.Query<Track>().Where(a => a.MediaTypeId == id);
    }
}
```

FILE: TrackRepository_GetByPlaylistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQuery GetByPlaylistId(ISession session, int id)
    {
        return session.CreateQuery("from Track t where t.Id in (select pt.TrackId from PlaylistTrack pt where pt.PlaylistId = :id)")
            .SetParameter("id", id);
    }
}
```

FILE: TrackRepository_GetByPlaylistId.hql | HqlQuery
```hql
from Track t where t.Id in (select pt.TrackId from PlaylistTrack pt where pt.PlaylistId = :id)
```

FILE: TrackRepository_GetByArtistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQuery GetByArtistId(ISession session, int id)
    {
        return session.CreateQuery("from Track t where t.AlbumId in (select a.Id from Album a where a.ArtistId = 5)");
    }
}
```

FILE: TrackRepository_GetByArtistId.hql | HqlQuery
```hql
from Track t where t.AlbumId in (select a.Id from Album a where a.ArtistId = 5)
```

FILE: TrackRepository_GetByInvoiceId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQuery GetByInvoiceId(ISession session, int id)
    {
        return session.CreateQuery("from Track t where t.Id in (select il.TrackId from InvoiceLine il where il.InvoiceId = :id)")
            .SetParameter("id", id);
    }
}
```

FILE: TrackRepository_GetByInvoiceId.hql | HqlQuery
```hql
from Track t where t.Id in (select il.TrackId from InvoiceLine il where il.InvoiceId = :id)
```

REPORT:
```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input namespace Chinook.Domain.Entities was retained for entities and query classes.",
    "Non-query EF Core infrastructure and conversion code that depends on unavailable API-model and converter types were omitted because the required output contains only entities, mappings, and queries.",
    "The source query names and parameter names were retained; each repository's queries are exposed through one public static partial class named after that repository.",
    "Single-entity FindAsync/GetById operations are represented as queries yielding at most one row, as required by the query-file shapes.",
    "EF Core tracking modifiers do not change returned rows and have no direct NHibernate query equivalent.",
    "The hard-coded value 5 in InvoiceRepository.GetByEmployeeId and TrackRepository.GetByArtistId was preserved, and the corresponding id parameters remain unused, matching the input.",
    "EmployeeRepository.GetReportsTo was translated exactly as written, namely as a lookup by employee Id rather than by the ReportsTo value.",
    "Foreign-key scalar properties are mapped read-only where the same column is also mapped by a many-to-one association, preventing duplicate-column mapping errors while retaining query and result access."
  ]
}
```