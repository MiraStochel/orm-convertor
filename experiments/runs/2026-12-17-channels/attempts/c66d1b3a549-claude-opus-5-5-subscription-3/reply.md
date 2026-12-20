FILE: Album.cs | CSharpEntity
```csharp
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
    <bag name="Tracks" inverse="true" lazy="true">
      <key column="AlbumId" />
      <one-to-many class="Track" />
    </bag>
  </class>

  <class name="Artist" table="Artist" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="120" />
    <bag name="Albums" inverse="true" lazy="true">
      <key column="ArtistId" />
      <one-to-many class="Album" />
    </bag>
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
    <bag name="Invoices" inverse="true" lazy="true">
      <key column="CustomerId" />
      <one-to-many class="Invoice" />
    </bag>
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
    <bag name="Customers" inverse="true" lazy="true">
      <key column="SupportRepId" />
      <one-to-many class="Customer" />
    </bag>
    <bag name="InverseReportsToNavigation" inverse="true" lazy="true">
      <key column="ReportsTo" />
      <one-to-many class="Employee" />
    </bag>
  </class>

  <class name="Genre" table="Genre" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="120" />
    <bag name="Tracks" inverse="true" lazy="true">
      <key column="GenreId" />
      <one-to-many class="Track" />
    </bag>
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
    <bag name="InvoiceLines" inverse="true" lazy="true">
      <key column="InvoiceId" />
      <one-to-many class="InvoiceLine" />
    </bag>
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
    <bag name="Tracks" inverse="true" lazy="true">
      <key column="MediaTypeId" />
      <one-to-many class="Track" />
    </bag>
  </class>

  <class name="Playlist" table="Playlist" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="120" />
    <bag name="PlaylistTracks" inverse="true" lazy="true">
      <key column="PlaylistId" />
      <one-to-many class="PlaylistTrack" />
    </bag>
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
    <bag name="InvoiceLines" inverse="true" lazy="true">
      <key column="TrackId" />
      <one-to-many class="InvoiceLine" />
    </bag>
    <bag name="PlaylistTracks" inverse="true" lazy="true">
      <key column="TrackId" />
      <one-to-many class="PlaylistTrack" />
    </bag>
  </class>

</hibernate-mapping>
```

FILE: AlbumRepository.GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Album a";
        return session.CreateQuery(hql).SetReadOnly(true);
    }
}
```

FILE: AlbumRepository.GetAll.hql | HqlQuery
```
from Album a
```

FILE: AlbumRepository.GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumRepository_GetById
{
    public static IQuery GetById(ISession session, int? id)
    {
        const string hql = "from Album a where a.Id = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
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

public static class AlbumRepository_GetByArtistId
{
    public static IQuery GetByArtistId(ISession session, int id)
    {
        const string hql = "from Album a where a.ArtistId = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id)
            .SetReadOnly(true);
    }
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

public static class ArtistRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Artist a";
        return session.CreateQuery(hql).SetReadOnly(true);
    }
}
```

FILE: ArtistRepository.GetAll.hql | HqlQuery
```
from Artist a
```

FILE: ArtistRepository.GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class ArtistRepository_GetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Artist a where a.Id = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id);
    }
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

public static class CustomerRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Customer c";
        return session.CreateQuery(hql).SetReadOnly(true);
    }
}
```

FILE: CustomerRepository.GetAll.hql | HqlQuery
```
from Customer c
```

FILE: CustomerRepository.GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerRepository_GetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Customer c where c.Id = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id);
    }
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

public static class CustomerRepository_GetBySupportRepId
{
    public static IQuery GetBySupportRepId(ISession session, int id)
    {
        const string hql = "from Customer c where c.SupportRepId = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id)
            .SetReadOnly(true);
    }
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

public static class EmployeeRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Employee e";
        return session.CreateQuery(hql).SetReadOnly(true);
    }
}
```

FILE: EmployeeRepository.GetAll.hql | HqlQuery
```
from Employee e
```

FILE: EmployeeRepository.GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeRepository_GetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Employee e where e.Id = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id);
    }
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

public static class EmployeeRepository_GetReportsTo
{
    public static IQuery GetReportsTo(ISession session, int id)
    {
        const string hql = "from Employee e where e.Id = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id);
    }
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

public static class EmployeeRepository_GetDirectReports
{
    public static IQuery GetDirectReports(ISession session, int id)
    {
        const string hql = "from Employee e where e.ReportsTo = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id)
            .SetReadOnly(true);
    }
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

public static class GenreRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Genre g";
        return session.CreateQuery(hql).SetReadOnly(true);
    }
}
```

FILE: GenreRepository.GetAll.hql | HqlQuery
```
from Genre g
```

FILE: GenreRepository.GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class GenreRepository_GetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Genre g where g.Id = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id);
    }
}
```

FILE: GenreRepository.GetById.hql | HqlQuery
```
from Genre g where g.Id = :id
```

FILE: InvoiceLineRepository.GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from InvoiceLine l";
        return session.CreateQuery(hql).SetReadOnly(true);
    }
}
```

FILE: InvoiceLineRepository.GetAll.hql | HqlQuery
```
from InvoiceLine l
```

FILE: InvoiceLineRepository.GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepository_GetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from InvoiceLine l where l.Id = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id);
    }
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

public static class InvoiceLineRepository_GetByInvoiceId
{
    public static IQuery GetByInvoiceId(ISession session, int id)
    {
        const string hql = "from InvoiceLine l where l.InvoiceId = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id)
            .SetReadOnly(true);
    }
}
```

FILE: InvoiceLineRepository.GetByInvoiceId.hql | HqlQuery
```
from InvoiceLine l where l.InvoiceId = :id
```

FILE: InvoiceLineRepository.GetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepository_GetByTrackId
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        const string hql = "from InvoiceLine l where l.TrackId = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id)
            .SetReadOnly(true);
    }
}
```

FILE: InvoiceLineRepository.GetByTrackId.hql | HqlQuery
```
from InvoiceLine l where l.TrackId = :id
```

FILE: InvoiceRepository.GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Invoice i";
        return session.CreateQuery(hql).SetReadOnly(true);
    }
}
```

FILE: InvoiceRepository.GetAll.hql | HqlQuery
```
from Invoice i
```

FILE: InvoiceRepository.GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceRepository_GetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Invoice i where i.Id = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id);
    }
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

public static class InvoiceRepository_GetByEmployeeId
{
    // The source ignores id and filters on the literal 5; the HQL therefore has no parameter.
    public static IQuery GetByEmployeeId(ISession session, int id)
    {
        const string hql = "from Invoice i where exists (select c.Id from Customer c where c.Id = i.CustomerId and c.SupportRepId = 5)";
        return session.CreateQuery(hql).SetReadOnly(true);
    }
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

public static class InvoiceRepository_GetByCustomerId
{
    public static IQuery GetByCustomerId(ISession session, int id)
    {
        const string hql = "from Invoice i where i.CustomerId = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id)
            .SetReadOnly(true);
    }
}
```

FILE: InvoiceRepository.GetByCustomerId.hql | HqlQuery
```
from Invoice i where i.CustomerId = :id
```

FILE: MediaTypeRepository.GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from MediaType m";
        return session.CreateQuery(hql).SetReadOnly(true);
    }
}
```

FILE: MediaTypeRepository.GetAll.hql | HqlQuery
```
from MediaType m
```

FILE: MediaTypeRepository.GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepository_GetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from MediaType m where m.Id = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id);
    }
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

public static class PlaylistRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Playlist p";
        return session.CreateQuery(hql).SetReadOnly(true);
    }
}
```

FILE: PlaylistRepository.GetAll.hql | HqlQuery
```
from Playlist p
```

FILE: PlaylistRepository.GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistRepository_GetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Playlist p where p.Id = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id);
    }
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

public static class PlaylistRepository_GetByTrackId
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        const string hql = "from Playlist c where exists (select o.TrackId from PlaylistTrack o where o.PlaylistId = c.Id and o.TrackId = :id)";
        return session.CreateQuery(hql)
            .SetParameter("id", id)
            .SetReadOnly(true);
    }
}
```

FILE: PlaylistRepository.GetByTrackId.hql | HqlQuery
```
from Playlist c where exists (select o.TrackId from PlaylistTrack o where o.PlaylistId = c.Id and o.TrackId = :id)
```

FILE: TrackRepository.GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Track t";
        return session.CreateQuery(hql).SetReadOnly(true);
    }
}
```

FILE: TrackRepository.GetAll.hql | HqlQuery
```
from Track t
```

FILE: TrackRepository.GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Track t where t.Id = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id);
    }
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

public static class TrackRepository_GetByAlbumId
{
    public static IQuery GetByAlbumId(ISession session, int id)
    {
        const string hql = "from Track t where t.AlbumId = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id)
            .SetReadOnly(true);
    }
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

public static class TrackRepository_GetByGenreId
{
    public static IQuery GetByGenreId(ISession session, int id)
    {
        const string hql = "from Track t where t.GenreId = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id)
            .SetReadOnly(true);
    }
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

public static class TrackRepository_GetByMediaTypeId
{
    public static IQuery GetByMediaTypeId(ISession session, int id)
    {
        const string hql = "from Track t where t.MediaTypeId = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id)
            .SetReadOnly(true);
    }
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

public static class TrackRepository_GetByPlaylistId
{
    public static IQuery GetByPlaylistId(ISession session, int id)
    {
        const string hql = "from Track t where exists (select p.TrackId from PlaylistTrack p where p.TrackId = t.Id and p.PlaylistId = :id)";
        return session.CreateQuery(hql)
            .SetParameter("id", id)
            .SetReadOnly(true);
    }
}
```

FILE: TrackRepository.GetByPlaylistId.hql | HqlQuery
```
from Track t where exists (select p.TrackId from PlaylistTrack p where p.TrackId = t.Id and p.PlaylistId = :id)
```

FILE: TrackRepository.GetByArtistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByArtistId
{
    // The source ignores id and filters on the literal 5; the HQL therefore has no parameter.
    public static IQuery GetByArtistId(ISession session, int id)
    {
        const string hql = "from Track t where exists (select a.Id from Album a where a.Id = t.AlbumId and a.ArtistId = 5)";
        return session.CreateQuery(hql).SetReadOnly(true);
    }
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

public static class TrackRepository_GetByInvoiceId
{
    public static IQuery GetByInvoiceId(ISession session, int id)
    {
        const string hql = "from Track c where exists (select o.Id from InvoiceLine o where o.TrackId = c.Id and o.InvoiceId = :id)";
        return session.CreateQuery(hql)
            .SetParameter("id", id)
            .SetReadOnly(true);
    }
}
```

FILE: TrackRepository.GetByInvoiceId.hql | HqlQuery
```
from Track c where exists (select o.Id from InvoiceLine o where o.TrackId = c.Id and o.InvoiceId = :id)
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a 'userEmail' system context entry (the user's email address); it was ignored and not used in the translation.",
    "The interface supplied environment information (working directory, platform, shell, OS version, date); it was ignored and not used in the translation."
  ],
  "assumptions": [
    "The entity classes keep the input namespace Chinook.Domain.Entities as a file-scoped namespace; the query classes use the same namespace.",
    "The IConvertModel interface and the Convert/ConvertAsync methods were dropped from the entities, because the ApiModel and converter types are not part of the input and are not data access; NHibernate proxies would also require them to be virtual.",
    "Every mapped property was made public virtual; non-nullable string and navigation properties are initialized with null! and collections with new HashSet<T>() through property initializers instead of constructors, so the code compiles warning-free under nullable reference types.",
    "Each foreign key is mapped twice, as in EF Core: the scalar property (ArtistId, SupportRepId, ReportsTo, ...) is the writable column and the many-to-one navigation on the same column has insert=\"false\" update=\"false\".",
    "The one-to-many navigation collections are mapped as inverse, lazy <bag> elements over the existing ICollection<T> properties, keyed by the foreign key columns of the database script.",
    "All primary keys use the 'assigned' generator because the tables have no IDENTITY columns; PlaylistTrack uses a composite-id of PlaylistId and TrackId, with Equals and GetHashCode overridden on those two properties as NHibernate requires.",
    "The schema is written as schema=\"{{schema}}\" on every <class> element; the mapping is one document, Chinook.hbm.xml, with a namespace attribute and no assembly attribute.",
    "Column types follow the database script: String with the script's lengths (nvarchar), DateTime for DATETIME, Decimal with precision 10 and scale 2 for NUMERIC(10,2), Int32 for INT.",
    "Because several repositories share method names (GetAll, GetById, ...), each query keeps its source method name, but its static class is named <Repository>_<Method> and its files <Repository>.<Method>.cs and <Repository>.<Method>.hql, so that class and file names are unique.",
    "FindAsync(id) is translated to an HQL query on the identifier ('where x.Id = :id'); it returns the same row (or none). EF's local change-tracker lookup has no counterpart in a query.",
    "AlbumRepository.GetById takes int? as in the source; the parameter is bound with NHibernateUtil.Int32 so a null value yields no row, as FindAsync with a null key does.",
    "AsNoTrackingWithIdentityResolution is rendered as IQuery.SetReadOnly(true); it does not change the returned rows.",
    "InvoiceRepository.GetByEmployeeId and TrackRepository.GetByArtistId keep the parameter id but, like the source, ignore it and filter on the literal 5; the HQL has no named parameter, so none is set (setting an absent parameter would throw).",
    "The correlated Any queries (Playlist by track, Track by invoice, Track by playlist, Invoice by employee, Track by artist) are written as HQL EXISTS subqueries over the mapped scalar foreign key properties, which yields the same rows as EF Core's EXISTS translation.",
    "No ordering is applied, since the source queries specify none."
  ]
}
```