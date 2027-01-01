FILE: Album.cs | CSharpEntity
```csharp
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
    public virtual Employee? SupportRep { get; set; }
    public virtual ICollection<Invoice> Invoices { get; set; }
}
```

FILE: Employee.cs | CSharpEntity
```csharp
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
    public virtual Employee? ReportsToNavigation { get; set; }
    public virtual ICollection<Customer> Customers { get; set; }
    public virtual ICollection<Employee> InverseReportsToNavigation { get; set; }
}
```

FILE: Genre.cs | CSharpEntity
```csharp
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

    public override bool Equals(object? obj) =>
        obj is PlaylistTrack other && PlaylistId == other.PlaylistId && TrackId == other.TrackId;

    public override int GetHashCode() => HashCode.Combine(PlaylistId, TrackId);
}
```

FILE: Track.cs | CSharpEntity
```csharp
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
      <generator class="assigned" />
    </id>
    <property name="Title" column="Title" length="160" not-null="true" />
    <property name="ArtistId" column="ArtistId" not-null="true" />
    <many-to-one name="Artist" class="Chinook.Domain.Entities.Artist" column="ArtistId" not-null="true" insert="false" update="false" />
    <set name="Tracks" inverse="true">
      <key column="AlbumId" />
      <one-to-many class="Chinook.Domain.Entities.Track" />
    </set>
  </class>

  <class name="Chinook.Domain.Entities.Artist" table="Artist" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" length="120" />
    <set name="Albums" inverse="true">
      <key column="ArtistId" />
      <one-to-many class="Chinook.Domain.Entities.Album" />
    </set>
  </class>

  <class name="Chinook.Domain.Entities.Customer" table="Customer" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="FirstName" column="FirstName" length="40" not-null="true" />
    <property name="LastName" column="LastName" length="20" not-null="true" />
    <property name="Company" column="Company" length="80" />
    <property name="Address" column="Address" length="70" />
    <property name="City" column="City" length="40" />
    <property name="State" column="State" length="40" />
    <property name="Country" column="Country" length="40" />
    <property name="PostalCode" column="PostalCode" length="10" />
    <property name="Phone" column="Phone" length="24" />
    <property name="Fax" column="Fax" length="24" />
    <property name="Email" column="Email" length="60" not-null="true" />
    <property name="SupportRepId" column="SupportRepId" />
    <many-to-one name="SupportRep" class="Chinook.Domain.Entities.Employee" column="SupportRepId" insert="false" update="false" />
    <set name="Invoices" inverse="true">
      <key column="CustomerId" />
      <one-to-many class="Chinook.Domain.Entities.Invoice" />
    </set>
  </class>

  <class name="Chinook.Domain.Entities.Employee" table="Employee" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="LastName" column="LastName" length="20" not-null="true" />
    <property name="FirstName" column="FirstName" length="20" not-null="true" />
    <property name="Title" column="Title" length="30" />
    <property name="ReportsTo" column="ReportsTo" />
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
    <many-to-one name="ReportsToNavigation" class="Chinook.Domain.Entities.Employee" column="ReportsTo" insert="false" update="false" />
    <set name="Customers" inverse="true">
      <key column="SupportRepId" />
      <one-to-many class="Chinook.Domain.Entities.Customer" />
    </set>
    <set name="InverseReportsToNavigation" inverse="true">
      <key column="ReportsTo" />
      <one-to-many class="Chinook.Domain.Entities.Employee" />
    </set>
  </class>

  <class name="Chinook.Domain.Entities.Genre" table="Genre" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" length="120" />
    <set name="Tracks" inverse="true">
      <key column="GenreId" />
      <one-to-many class="Chinook.Domain.Entities.Track" />
    </set>
  </class>

  <class name="Chinook.Domain.Entities.Invoice" table="Invoice" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="CustomerId" column="CustomerId" not-null="true" />
    <property name="InvoiceDate" column="InvoiceDate" not-null="true" />
    <property name="BillingAddress" column="BillingAddress" length="70" />
    <property name="BillingCity" column="BillingCity" length="40" />
    <property name="BillingState" column="BillingState" length="40" />
    <property name="BillingCountry" column="BillingCountry" length="40" />
    <property name="BillingPostalCode" column="BillingPostalCode" length="10" />
    <property name="Total" column="Total" precision="10" scale="2" not-null="true" />
    <many-to-one name="Customer" class="Chinook.Domain.Entities.Customer" column="CustomerId" not-null="true" insert="false" update="false" />
    <set name="InvoiceLines" inverse="true">
      <key column="InvoiceId" />
      <one-to-many class="Chinook.Domain.Entities.InvoiceLine" />
    </set>
  </class>

  <class name="Chinook.Domain.Entities.InvoiceLine" table="InvoiceLine" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="InvoiceId" column="InvoiceId" not-null="true" />
    <property name="TrackId" column="TrackId" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" precision="10" scale="2" not-null="true" />
    <property name="Quantity" column="Quantity" not-null="true" />
    <many-to-one name="Invoice" class="Chinook.Domain.Entities.Invoice" column="InvoiceId" not-null="true" insert="false" update="false" />
    <many-to-one name="Track" class="Chinook.Domain.Entities.Track" column="TrackId" not-null="true" insert="false" update="false" />
  </class>

  <class name="Chinook.Domain.Entities.MediaType" table="MediaType" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" length="120" />
    <set name="Tracks" inverse="true">
      <key column="MediaTypeId" />
      <one-to-many class="Chinook.Domain.Entities.Track" />
    </set>
  </class>

  <class name="Chinook.Domain.Entities.Playlist" table="Playlist" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" length="120" />
    <set name="PlaylistTracks" inverse="true">
      <key column="PlaylistId" />
      <one-to-many class="Chinook.Domain.Entities.PlaylistTrack" />
    </set>
  </class>

  <class name="Chinook.Domain.Entities.PlaylistTrack" table="PlaylistTrack" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="PlaylistId" column="PlaylistId" />
      <key-property name="TrackId" column="TrackId" />
    </composite-id>
    <many-to-one name="Playlist" class="Chinook.Domain.Entities.Playlist" column="PlaylistId" not-null="true" insert="false" update="false" />
    <many-to-one name="Track" class="Chinook.Domain.Entities.Track" column="TrackId" not-null="true" insert="false" update="false" />
  </class>

  <class name="Chinook.Domain.Entities.Track" table="Track" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" length="200" not-null="true" />
    <property name="AlbumId" column="AlbumId" />
    <property name="MediaTypeId" column="MediaTypeId" not-null="true" />
    <property name="GenreId" column="GenreId" />
    <property name="Composer" column="Composer" length="220" />
    <property name="Milliseconds" column="Milliseconds" not-null="true" />
    <property name="Bytes" column="Bytes" />
    <property name="UnitPrice" column="UnitPrice" precision="10" scale="2" not-null="true" />
    <many-to-one name="Album" class="Chinook.Domain.Entities.Album" column="AlbumId" insert="false" update="false" />
    <many-to-one name="Genre" class="Chinook.Domain.Entities.Genre" column="GenreId" insert="false" update="false" />
    <many-to-one name="MediaType" class="Chinook.Domain.Entities.MediaType" column="MediaTypeId" insert="false" update="false" />
    <set name="InvoiceLines" inverse="true">
      <key column="TrackId" />
      <one-to-many class="Chinook.Domain.Entities.InvoiceLine" />
    </set>
    <set name="PlaylistTracks" inverse="true">
      <key column="TrackId" />
      <one-to-many class="Chinook.Domain.Entities.PlaylistTrack" />
    </set>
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
```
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
```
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
```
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
```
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
```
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
```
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
```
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
```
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
```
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
```
from Employee e where e.Id = :id
```

FILE: EmployeeRepository.GetReportsTo.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetReportsTo
{
    public static IQuery GetReportsTo(ISession session, int id) =>
        session.CreateQuery("from Employee e where e.Id = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
}
```

FILE: EmployeeRepository.GetReportsTo.hql | HqlQuery
```
from Employee e where e.Id = :id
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
```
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
```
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
```
from Genre g where g.Id = :id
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
```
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
```
from Invoice i where i.Id = :id
```

FILE: InvoiceRepository.GetByEmployeeId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetByEmployeeId
{
    // The source ignores its id argument and filters on the literal 5; kept as is.
    public static IQuery GetByEmployeeId(ISession session, int id) =>
        session.CreateQuery("from Invoice i where exists (select c.Id from Customer c where c.Id = i.CustomerId and c.SupportRepId = 5)");
}
```

FILE: InvoiceRepository.GetByEmployeeId.hql | HqlQuery
```
from Invoice i where exists (select c.Id from Customer c where c.Id = i.CustomerId and c.SupportRepId = 5)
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
```
from Invoice i where i.CustomerId = :id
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
```
from InvoiceLine
```

FILE: InvoiceLineRepository.GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetById
{
    public static IQuery GetById(ISession session, int id) =>
        session.CreateQuery("from InvoiceLine l where l.Id = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
}
```

FILE: InvoiceLineRepository.GetById.hql | HqlQuery
```
from InvoiceLine l where l.Id = :id
```

FILE: InvoiceLineRepository.GetByInvoiceId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetByInvoiceId
{
    public static IQuery GetByInvoiceId(ISession session, int id) =>
        session.CreateQuery("from InvoiceLine a where a.InvoiceId = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
}
```

FILE: InvoiceLineRepository.GetByInvoiceId.hql | HqlQuery
```
from InvoiceLine a where a.InvoiceId = :id
```

FILE: InvoiceLineRepository.GetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetByTrackId
{
    public static IQuery GetByTrackId(ISession session, int id) =>
        session.CreateQuery("from InvoiceLine a where a.TrackId = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
}
```

FILE: InvoiceLineRepository.GetByTrackId.hql | HqlQuery
```
from InvoiceLine a where a.TrackId = :id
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
```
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
```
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
```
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
```
from Playlist p where p.Id = :id
```

FILE: PlaylistRepository.GetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetByTrackId
{
    public static IQuery GetByTrackId(ISession session, int id) =>
        session.CreateQuery("from Playlist p where exists (select pt.PlaylistId from PlaylistTrack pt where pt.PlaylistId = p.Id and pt.TrackId = :id)")
            .SetParameter("id", id, NHibernateUtil.Int32);
}
```

FILE: PlaylistRepository.GetByTrackId.hql | HqlQuery
```
from Playlist p where exists (select pt.PlaylistId from PlaylistTrack pt where pt.PlaylistId = p.Id and pt.TrackId = :id)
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
```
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
```
from Track t where t.Id = :id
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
```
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
```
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
```
from Track t where t.MediaTypeId = :id
```

FILE: TrackRepository.GetByPlaylistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByPlaylistId
{
    public static IQuery GetByPlaylistId(ISession session, int id) =>
        session.CreateQuery("from Track t where exists (select pt.TrackId from PlaylistTrack pt where pt.TrackId = t.Id and pt.PlaylistId = :id)")
            .SetParameter("id", id, NHibernateUtil.Int32);
}
```

FILE: TrackRepository.GetByPlaylistId.hql | HqlQuery
```
from Track t where exists (select pt.TrackId from PlaylistTrack pt where pt.TrackId = t.Id and pt.PlaylistId = :id)
```

FILE: TrackRepository.GetByArtistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByArtistId
{
    // The source ignores its id argument and filters on the literal 5; kept as is.
    public static IQuery GetByArtistId(ISession session, int id) =>
        session.CreateQuery("from Track t where exists (select a.Id from Album a where a.Id = t.AlbumId and a.ArtistId = 5)");
}
```

FILE: TrackRepository.GetByArtistId.hql | HqlQuery
```
from Track t where exists (select a.Id from Album a where a.Id = t.AlbumId and a.ArtistId = 5)
```

FILE: TrackRepository.GetByInvoiceId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByInvoiceId
{
    public static IQuery GetByInvoiceId(ISession session, int id) =>
        session.CreateQuery("from Track t where exists (select il.Id from InvoiceLine il where il.TrackId = t.Id and il.InvoiceId = :id)")
            .SetParameter("id", id, NHibernateUtil.Int32);
}
```

FILE: TrackRepository.GetByInvoiceId.hql | HqlQuery
```
from Track t where exists (select il.Id from InvoiceLine il where il.TrackId = t.Id and il.InvoiceId = :id)
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity namespace is Chinook.Domain.Entities (from the input). IConvertModel, the ApiModel conversion methods, data annotations and System.Text.Json attributes are not persistence concerns and were dropped. Mapped properties are public virtual; navigation properties are included.",
    "Repository classes, the DbContext, constructors and Dispose are not translated; the session is passed as the first parameter of each query method.",
    "Every repository method that runs a query became one query file of role CSharpQuery plus one HqlQuery file (35 queries). Each class is named RepositoryMethod (for example AlbumRepositoryGetAll) to keep class names unique; method names keep the source names. File names are Repository.Method.cs and Repository.Method.hql.",
    "FindAsync (key lookup) was translated as an HQL where a.Id = :id query. The caller must call UniqueResult to get the entity or null. The first-level-cache behaviour of FindAsync is not reproduced; the rows returned are the same.",
    "AsNoTrackingWithIdentityResolution has no direct equivalent: NHibernate's session tracks loaded entities. The rows returned are the same.",
    "GetById(int? id) with a null id: the NULL parameter matches no row, so the result is null. EF's behaviour for a null key is not specified in the input; this is an assumption.",
    "GetByEmployeeId and GetByArtistId ignore their id argument and filter on the literal 5, as the source does. The id parameter stays in the signature and is not set on the query.",
    "The source queries have no ORDER BY, so the row order is unspecified in both versions; the set of rows is the same.",
    "Foreign-key columns are mapped as read-write scalar properties; the navigation properties are many-to-one with insert=false and update=false. Collections are inverse one-to-many sets keyed by the foreign-key column on the other side.",
    "PlaylistTrack uses a mapped composite id (composite-id mapped=true, no class). Equals and GetHashCode were added to PlaylistTrack for this, as NHibernate requires for a mapped composite id.",
    "Identifiers are assigned by the application (generator class assigned), since the DDL has no IDENTITY column.",
    "String properties use the default NHibernate String type (nvarchar) with the lengths of the DDL. Decimal properties use precision 10, scale 2. DateTime properties map to the datetime columns.",
    "Track.MediaType is nullable in the input although MediaTypeId is NOT NULL; the input's nullability was kept.",
    "The mapping document is one file with all eleven classes, fully qualified class names, schema set on each class and no assembly attribute. No native SQL and no LINQ queries were used, so there are no SqlQuery or CSharpLinqQuery files.",
    "Entity names in HQL use the short class names through the default auto-import. None of the table or column names is a reserved word in SQL Server, so no quoting is required.",
    "The HQL text is written inline in each C# file and also as its own .hql file with the same content."
  ]
}
```