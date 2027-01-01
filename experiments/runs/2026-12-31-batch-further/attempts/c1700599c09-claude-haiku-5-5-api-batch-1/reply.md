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
    public virtual Employee? SupportRep { get; set; }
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
    public virtual Employee? ReportsToNavigation { get; set; }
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

  <class name="Album" table="Album" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="Title" column="Title" type="string" length="160" not-null="true" />
    <property name="ArtistId" column="ArtistId" type="int" not-null="true" />
    <many-to-one name="Artist" class="Artist" column="ArtistId" insert="false" update="false" />
    <set name="Tracks" inverse="true" cascade="none">
      <key column="AlbumId" />
      <one-to-many class="Track" />
    </set>
  </class>

  <class name="Artist" table="Artist" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="string" length="120" />
    <set name="Albums" inverse="true" cascade="none">
      <key column="ArtistId" />
      <one-to-many class="Album" />
    </set>
  </class>

  <class name="Customer" table="Customer" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="FirstName" column="FirstName" type="string" length="40" not-null="true" />
    <property name="LastName" column="LastName" type="string" length="20" not-null="true" />
    <property name="Company" column="Company" type="string" length="80" />
    <property name="Address" column="Address" type="string" length="70" />
    <property name="City" column="City" type="string" length="40" />
    <property name="State" column="State" type="string" length="40" />
    <property name="Country" column="Country" type="string" length="40" />
    <property name="PostalCode" column="PostalCode" type="string" length="10" />
    <property name="Phone" column="Phone" type="string" length="24" />
    <property name="Fax" column="Fax" type="string" length="24" />
    <property name="Email" column="Email" type="string" length="60" not-null="true" />
    <property name="SupportRepId" column="SupportRepId" type="int" />
    <many-to-one name="SupportRep" class="Employee" column="SupportRepId" insert="false" update="false" />
    <set name="Invoices" inverse="true" cascade="none">
      <key column="CustomerId" />
      <one-to-many class="Invoice" />
    </set>
  </class>

  <class name="Employee" table="Employee" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="LastName" column="LastName" type="string" length="20" not-null="true" />
    <property name="FirstName" column="FirstName" type="string" length="20" not-null="true" />
    <property name="Title" column="Title" type="string" length="30" />
    <property name="ReportsTo" column="ReportsTo" type="int" />
    <property name="BirthDate" column="BirthDate" type="DateTime" />
    <property name="HireDate" column="HireDate" type="DateTime" />
    <property name="Address" column="Address" type="string" length="70" />
    <property name="City" column="City" type="string" length="40" />
    <property name="State" column="State" type="string" length="40" />
    <property name="Country" column="Country" type="string" length="40" />
    <property name="PostalCode" column="PostalCode" type="string" length="10" />
    <property name="Phone" column="Phone" type="string" length="24" />
    <property name="Fax" column="Fax" type="string" length="24" />
    <property name="Email" column="Email" type="string" length="60" />
    <many-to-one name="ReportsToNavigation" class="Employee" column="ReportsTo" insert="false" update="false" />
    <set name="Customers" inverse="true" cascade="none">
      <key column="SupportRepId" />
      <one-to-many class="Customer" />
    </set>
    <set name="InverseReportsToNavigation" inverse="true" cascade="none">
      <key column="ReportsTo" />
      <one-to-many class="Employee" />
    </set>
  </class>

  <class name="Genre" table="Genre" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="string" length="120" />
    <set name="Tracks" inverse="true" cascade="none">
      <key column="GenreId" />
      <one-to-many class="Track" />
    </set>
  </class>

  <class name="Invoice" table="Invoice" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="CustomerId" column="CustomerId" type="int" not-null="true" />
    <property name="InvoiceDate" column="InvoiceDate" type="DateTime" not-null="true" />
    <property name="BillingAddress" column="BillingAddress" type="string" length="70" />
    <property name="BillingCity" column="BillingCity" type="string" length="40" />
    <property name="BillingState" column="BillingState" type="string" length="40" />
    <property name="BillingCountry" column="BillingCountry" type="string" length="40" />
    <property name="BillingPostalCode" column="BillingPostalCode" type="string" length="10" />
    <property name="Total" column="Total" type="decimal" precision="10" scale="2" not-null="true" />
    <many-to-one name="Customer" class="Customer" column="CustomerId" insert="false" update="false" />
    <set name="InvoiceLines" inverse="true" cascade="none">
      <key column="InvoiceId" />
      <one-to-many class="InvoiceLine" />
    </set>
  </class>

  <class name="InvoiceLine" table="InvoiceLine" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="InvoiceId" column="InvoiceId" type="int" not-null="true" />
    <property name="TrackId" column="TrackId" type="int" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" precision="10" scale="2" not-null="true" />
    <property name="Quantity" column="Quantity" type="int" not-null="true" />
    <many-to-one name="Invoice" class="Invoice" column="InvoiceId" insert="false" update="false" />
    <many-to-one name="Track" class="Track" column="TrackId" insert="false" update="false" />
  </class>

  <class name="MediaType" table="MediaType" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="string" length="120" />
    <set name="Tracks" inverse="true" cascade="none">
      <key column="MediaTypeId" />
      <one-to-many class="Track" />
    </set>
  </class>

  <class name="Playlist" table="Playlist" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="string" length="120" />
    <set name="PlaylistTracks" inverse="true" cascade="none">
      <key column="PlaylistId" />
      <one-to-many class="PlaylistTrack" />
    </set>
  </class>

  <class name="PlaylistTrack" table="PlaylistTrack" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="PlaylistId" column="PlaylistId" type="int" />
      <key-property name="TrackId" column="TrackId" type="int" />
    </composite-id>
    <many-to-one name="Playlist" class="Playlist" column="PlaylistId" insert="false" update="false" />
    <many-to-one name="Track" class="Track" column="TrackId" insert="false" update="false" />
  </class>

  <class name="Track" table="Track" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="string" length="200" not-null="true" />
    <property name="AlbumId" column="AlbumId" type="int" />
    <property name="MediaTypeId" column="MediaTypeId" type="int" not-null="true" />
    <property name="GenreId" column="GenreId" type="int" />
    <property name="Composer" column="Composer" type="string" length="220" />
    <property name="Milliseconds" column="Milliseconds" type="int" not-null="true" />
    <property name="Bytes" column="Bytes" type="int" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" precision="10" scale="2" not-null="true" />
    <many-to-one name="Album" class="Album" column="AlbumId" insert="false" update="false" />
    <many-to-one name="Genre" class="Genre" column="GenreId" insert="false" update="false" />
    <many-to-one name="MediaType" class="MediaType" column="MediaTypeId" insert="false" update="false" />
    <set name="InvoiceLines" inverse="true" cascade="none">
      <key column="TrackId" />
      <one-to-many class="InvoiceLine" />
    </set>
    <set name="PlaylistTracks" inverse="true" cascade="none">
      <key column="TrackId" />
      <one-to-many class="PlaylistTrack" />
    </set>
  </class>

</hibernate-mapping>
```

FILE: AlbumRepository.GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class AlbumRepository
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Album";
        return session.CreateQuery(hql);
    }
}
```

FILE: AlbumRepository.GetAll.hql | HqlQuery
```text
from Album
```

FILE: AlbumRepository.GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class AlbumRepository
{
    public static IQuery GetById(ISession session, int? id)
    {
        const string hql = "from Album a where a.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: AlbumRepository.GetById.hql | HqlQuery
```text
from Album a where a.Id = :id
```

FILE: AlbumRepository.GetByArtistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class AlbumRepository
{
    public static IQuery GetByArtistId(ISession session, int id)
    {
        const string hql = "from Album a where a.ArtistId = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: AlbumRepository.GetByArtistId.hql | HqlQuery
```text
from Album a where a.ArtistId = :id
```

FILE: ArtistRepository.GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class ArtistRepository
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Artist";
        return session.CreateQuery(hql);
    }
}
```

FILE: ArtistRepository.GetAll.hql | HqlQuery
```text
from Artist
```

FILE: ArtistRepository.GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class ArtistRepository
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Artist a where a.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: ArtistRepository.GetById.hql | HqlQuery
```text
from Artist a where a.Id = :id
```

FILE: CustomerRepository.GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class CustomerRepository
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Customer";
        return session.CreateQuery(hql);
    }
}
```

FILE: CustomerRepository.GetAll.hql | HqlQuery
```text
from Customer
```

FILE: CustomerRepository.GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class CustomerRepository
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Customer c where c.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: CustomerRepository.GetById.hql | HqlQuery
```text
from Customer c where c.Id = :id
```

FILE: CustomerRepository.GetBySupportRepId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class CustomerRepository
{
    public static IQuery GetBySupportRepId(ISession session, int id)
    {
        const string hql = "from Customer c where c.SupportRepId = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: CustomerRepository.GetBySupportRepId.hql | HqlQuery
```text
from Customer c where c.SupportRepId = :id
```

FILE: EmployeeRepository.GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class EmployeeRepository
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Employee";
        return session.CreateQuery(hql);
    }
}
```

FILE: EmployeeRepository.GetAll.hql | HqlQuery
```text
from Employee
```

FILE: EmployeeRepository.GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class EmployeeRepository
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Employee e where e.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: EmployeeRepository.GetById.hql | HqlQuery
```text
from Employee e where e.Id = :id
```

FILE: EmployeeRepository.GetReportsTo.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class EmployeeRepository
{
    public static IQuery GetReportsTo(ISession session, int id)
    {
        const string hql = "from Employee e where e.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: EmployeeRepository.GetReportsTo.hql | HqlQuery
```text
from Employee e where e.Id = :id
```

FILE: EmployeeRepository.GetDirectReports.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class EmployeeRepository
{
    public static IQuery GetDirectReports(ISession session, int id)
    {
        const string hql = "from Employee e where e.ReportsTo = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: EmployeeRepository.GetDirectReports.hql | HqlQuery
```text
from Employee e where e.ReportsTo = :id
```

FILE: GenreRepository.GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class GenreRepository
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Genre";
        return session.CreateQuery(hql);
    }
}
```

FILE: GenreRepository.GetAll.hql | HqlQuery
```text
from Genre
```

FILE: GenreRepository.GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class GenreRepository
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Genre g where g.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: GenreRepository.GetById.hql | HqlQuery
```text
from Genre g where g.Id = :id
```

FILE: InvoiceLineRepository.GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class InvoiceLineRepository
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from InvoiceLine";
        return session.CreateQuery(hql);
    }
}
```

FILE: InvoiceLineRepository.GetAll.hql | HqlQuery
```text
from InvoiceLine
```

FILE: InvoiceLineRepository.GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class InvoiceLineRepository
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from InvoiceLine l where l.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: InvoiceLineRepository.GetById.hql | HqlQuery
```text
from InvoiceLine l where l.Id = :id
```

FILE: InvoiceLineRepository.GetByInvoiceId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class InvoiceLineRepository
{
    public static IQuery GetByInvoiceId(ISession session, int id)
    {
        const string hql = "from InvoiceLine l where l.InvoiceId = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: InvoiceLineRepository.GetByInvoiceId.hql | HqlQuery
```text
from InvoiceLine l where l.InvoiceId = :id
```

FILE: InvoiceLineRepository.GetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class InvoiceLineRepository
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        const string hql = "from InvoiceLine l where l.TrackId = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: InvoiceLineRepository.GetByTrackId.hql | HqlQuery
```text
from InvoiceLine l where l.TrackId = :id
```

FILE: InvoiceRepository.GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class InvoiceRepository
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Invoice";
        return session.CreateQuery(hql);
    }
}
```

FILE: InvoiceRepository.GetAll.hql | HqlQuery
```text
from Invoice
```

FILE: InvoiceRepository.GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class InvoiceRepository
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Invoice i where i.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: InvoiceRepository.GetById.hql | HqlQuery
```text
from Invoice i where i.Id = :id
```

FILE: InvoiceRepository.GetByEmployeeId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class InvoiceRepository
{
    public static IQuery GetByEmployeeId(ISession session, int id)
    {
        const string hql = "from Invoice i where exists (select c.Id from Customer c where c.Id = i.CustomerId and c.SupportRepId = 5)";
        return session.CreateQuery(hql);
    }
}
```

FILE: InvoiceRepository.GetByEmployeeId.hql | HqlQuery
```text
from Invoice i where exists (select c.Id from Customer c where c.Id = i.CustomerId and c.SupportRepId = 5)
```

FILE: InvoiceRepository.GetByCustomerId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class InvoiceRepository
{
    public static IQuery GetByCustomerId(ISession session, int id)
    {
        const string hql = "from Invoice i where i.CustomerId = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: InvoiceRepository.GetByCustomerId.hql | HqlQuery
```text
from Invoice i where i.CustomerId = :id
```

FILE: MediaTypeRepository.GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class MediaTypeRepository
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from MediaType";
        return session.CreateQuery(hql);
    }
}
```

FILE: MediaTypeRepository.GetAll.hql | HqlQuery
```text
from MediaType
```

FILE: MediaTypeRepository.GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class MediaTypeRepository
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from MediaType m where m.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: MediaTypeRepository.GetById.hql | HqlQuery
```text
from MediaType m where m.Id = :id
```

FILE: PlaylistRepository.GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class PlaylistRepository
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Playlist";
        return session.CreateQuery(hql);
    }
}
```

FILE: PlaylistRepository.GetAll.hql | HqlQuery
```text
from Playlist
```

FILE: PlaylistRepository.GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class PlaylistRepository
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Playlist p where p.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: PlaylistRepository.GetById.hql | HqlQuery
```text
from Playlist p where p.Id = :id
```

FILE: PlaylistRepository.GetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class PlaylistRepository
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        const string hql = "from Playlist p where exists (select pt.PlaylistId from PlaylistTrack pt where pt.PlaylistId = p.Id and pt.TrackId = :id)";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: PlaylistRepository.GetByTrackId.hql | HqlQuery
```text
from Playlist p where exists (select pt.PlaylistId from PlaylistTrack pt where pt.PlaylistId = p.Id and pt.TrackId = :id)
```

FILE: TrackRepository.GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Track";
        return session.CreateQuery(hql);
    }
}
```

FILE: TrackRepository.GetAll.hql | HqlQuery
```text
from Track
```

FILE: TrackRepository.GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Track t where t.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: TrackRepository.GetById.hql | HqlQuery
```text
from Track t where t.Id = :id
```

FILE: TrackRepository.GetByAlbumId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQuery GetByAlbumId(ISession session, int id)
    {
        const string hql = "from Track t where t.AlbumId = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: TrackRepository.GetByAlbumId.hql | HqlQuery
```text
from Track t where t.AlbumId = :id
```

FILE: TrackRepository.GetByGenreId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQuery GetByGenreId(ISession session, int id)
    {
        const string hql = "from Track t where t.GenreId = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: TrackRepository.GetByGenreId.hql | HqlQuery
```text
from Track t where t.GenreId = :id
```

FILE: TrackRepository.GetByMediaTypeId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQuery GetByMediaTypeId(ISession session, int id)
    {
        const string hql = "from Track t where t.MediaTypeId = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: TrackRepository.GetByMediaTypeId.hql | HqlQuery
```text
from Track t where t.MediaTypeId = :id
```

FILE: TrackRepository.GetByPlaylistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQuery GetByPlaylistId(ISession session, int id)
    {
        const string hql = "from Track t where exists (select pt.TrackId from PlaylistTrack pt where pt.TrackId = t.Id and pt.PlaylistId = :id)";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: TrackRepository.GetByPlaylistId.hql | HqlQuery
```text
from Track t where exists (select pt.TrackId from PlaylistTrack pt where pt.TrackId = t.Id and pt.PlaylistId = :id)
```

FILE: TrackRepository.GetByArtistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQuery GetByArtistId(ISession session, int id)
    {
        const string hql = "from Track t where exists (select a.Id from Album a where a.Id = t.AlbumId and a.ArtistId = 5)";
        return session.CreateQuery(hql);
    }
}
```

FILE: TrackRepository.GetByArtistId.hql | HqlQuery
```text
from Track t where exists (select a.Id from Album a where a.Id = t.AlbumId and a.ArtistId = 5)
```

FILE: TrackRepository.GetByInvoiceId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQuery GetByInvoiceId(ISession session, int id)
    {
        const string hql = "from Track t where exists (select l.Id from InvoiceLine l where l.TrackId = t.Id and l.InvoiceId = :id)";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: TrackRepository.GetByInvoiceId.hql | HqlQuery
```text
from Track t where exists (select l.Id from InvoiceLine l where l.TrackId = t.Id and l.InvoiceId = :id)
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace kept as Chinook.Domain.Entities for entities; query files use the same namespace as the task requires. Query classes keep the input repository names (AlbumRepository, etc.) as public static partial classes, one part per file, so that the names are kept while each file holds one query method.",
    "Query file names are <Repository>.<Method>.cs and <Repository>.<Method>.hql, because method names such as GetAll repeat across repositories and file names must be unique.",
    "Each HQL text is written once in the .hql file and once as a const string in the .cs file, so that the method returns session.CreateQuery(hql) as required.",
    "All queries are HQL; no LINQ query files and no native SQL files are produced. Every method returns IQuery; callers take the single row (for FindAsync equivalents) with UniqueResult or the list with List.",
    "The ConvertAsync/Convert methods, the IConvertModel interface, the ApiModel types and the Json/Task usings were dropped: the ApiModel types are not part of the input and cannot compile without them; they are not data access.",
    "Dispose methods and the ChinookContext class were not translated as code; their role (session lifetime and model configuration) is taken by the caller and the mapping document.",
    "Entity navigation properties that were non-nullable in the input but refer to nullable foreign keys (Customer.SupportRep, Employee.ReportsToNavigation) were made nullable (Employee?), because the foreign key is nullable.",
    "Non-nullable reference properties are initialised with null! to avoid compiler warnings; NHibernate populates them from the database.",
    "Each foreign key is mapped twice: as a writable scalar property (the input's id property, e.g. ArtistId) and as a read-only many-to-one (insert=\"false\" update=\"false\") for the navigation. Writing the navigation alone does not change the foreign key column.",
    "All ids are mapped with the assigned generator, because the tables have no identity column.",
    "Decimal columns NUMERIC(10,2) are mapped as decimal with precision 10 and scale 2; DATETIME columns as DateTime; NVARCHAR columns as string with the lengths of the table definitions. NHibernate's MsSql2012Dialect produces NVARCHAR for string.",
    "The composite key of PlaylistTrack is a mapped composite identifier (composite-id mapped=\"true\") on the entity's own properties; Equals and GetHashCode were overridden on PlaylistTrack to compare both key properties.",
    "Collections are mapped as inverse one-to-many sets with cascade none; no collection is written by the translation.",
    "AsNoTrackingWithIdentityResolution has no NHibernate equivalent for ISession queries; the queries return tracked entities of the session. The returned rows are the same, but the instances may be the same objects within a session.",
    "Ordering is not specified in the input, so none is added; the order of rows is undefined in both versions.",
    "GetByEmployeeId and GetByArtistId keep the hard-coded constant 5 of the input (SupportRepId = 5 and ArtistId = 5), and their id parameter is therefore not used in the HQL; it is kept in the signature but not set, because no HQL parameter exists for it.",
    "FindAsync-based methods were translated as HQL queries on the id (GetById, GetReportsTo), because the method shape requires an IQuery; GetReportsTo is therefore identical to GetById.",
    "GetById(int? id) with a null value: EF's FindAsync with null fails, while the HQL parameter with a null value matches no row; this difference was accepted and not corrected.",
    "The parameter type int? of AlbumRepository.GetById is passed as the boxed value to SetParameter; NHibernate's handling of a null parameter value was not verified.",
    "The EF Core Customer/Invoice/Track navigations used in the Any subqueries were translated as explicit exists subqueries over the foreign key columns, which gives the same rows as the EF Core translation.",
    "The schema placeholder {{schema}} was written in every table annotation of the XML mapping; no other SQL text exists in the answer.",
    "The mapping uses the hibernate-mapping namespace attribute so that class names are short; no assembly attribute is written, as required.",
    "Constraint names, indexes, the collation annotation and the column type annotations of the EF model were not translated, because they are not part of the mapped data and the tables already exist.",
    "Unique names of query methods for the same name in different repositories were kept; the HQL entity names are the unqualified class names, which NHibernate imports automatically (auto-import default)."
  ]
}
```