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
        obj is PlaylistTrack other && other.PlaylistId == PlaylistId && other.TrackId == TrackId;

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
    <property name="Title">
      <column name="Title" length="160" not-null="true" />
    </property>
    <property name="ArtistId" column="ArtistId" insert="false" update="false" />
    <many-to-one name="Artist" class="Artist" column="ArtistId" not-null="true" />
    <set name="Tracks" inverse="true">
      <key column="AlbumId" />
      <one-to-many class="Track" />
    </set>
  </class>

  <class name="Artist" table="Artist" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name">
      <column name="Name" length="120" />
    </property>
    <set name="Albums" inverse="true">
      <key column="ArtistId" />
      <one-to-many class="Album" />
    </set>
  </class>

  <class name="Customer" table="Customer" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="FirstName">
      <column name="FirstName" length="40" not-null="true" />
    </property>
    <property name="LastName">
      <column name="LastName" length="20" not-null="true" />
    </property>
    <property name="Company">
      <column name="Company" length="80" />
    </property>
    <property name="Address">
      <column name="Address" length="70" />
    </property>
    <property name="City">
      <column name="City" length="40" />
    </property>
    <property name="State">
      <column name="State" length="40" />
    </property>
    <property name="Country">
      <column name="Country" length="40" />
    </property>
    <property name="PostalCode">
      <column name="PostalCode" length="10" />
    </property>
    <property name="Phone">
      <column name="Phone" length="24" />
    </property>
    <property name="Fax">
      <column name="Fax" length="24" />
    </property>
    <property name="Email">
      <column name="Email" length="60" not-null="true" />
    </property>
    <property name="SupportRepId" column="SupportRepId" insert="false" update="false" />
    <many-to-one name="SupportRep" class="Employee" column="SupportRepId" />
    <set name="Invoices" inverse="true">
      <key column="CustomerId" />
      <one-to-many class="Invoice" />
    </set>
  </class>

  <class name="Employee" table="Employee" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="LastName">
      <column name="LastName" length="20" not-null="true" />
    </property>
    <property name="FirstName">
      <column name="FirstName" length="20" not-null="true" />
    </property>
    <property name="Title">
      <column name="Title" length="30" />
    </property>
    <property name="ReportsTo" column="ReportsTo" insert="false" update="false" />
    <property name="BirthDate" />
    <property name="HireDate" />
    <property name="Address">
      <column name="Address" length="70" />
    </property>
    <property name="City">
      <column name="City" length="40" />
    </property>
    <property name="State">
      <column name="State" length="40" />
    </property>
    <property name="Country">
      <column name="Country" length="40" />
    </property>
    <property name="PostalCode">
      <column name="PostalCode" length="10" />
    </property>
    <property name="Phone">
      <column name="Phone" length="24" />
    </property>
    <property name="Fax">
      <column name="Fax" length="24" />
    </property>
    <property name="Email">
      <column name="Email" length="60" />
    </property>
    <many-to-one name="ReportsToNavigation" class="Employee" column="ReportsTo" />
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
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name">
      <column name="Name" length="120" />
    </property>
    <set name="Tracks" inverse="true">
      <key column="GenreId" />
      <one-to-many class="Track" />
    </set>
  </class>

  <class name="Invoice" table="Invoice" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="CustomerId" column="CustomerId" insert="false" update="false" />
    <property name="InvoiceDate" not-null="true" />
    <property name="BillingAddress">
      <column name="BillingAddress" length="70" />
    </property>
    <property name="BillingCity">
      <column name="BillingCity" length="40" />
    </property>
    <property name="BillingState">
      <column name="BillingState" length="40" />
    </property>
    <property name="BillingCountry">
      <column name="BillingCountry" length="40" />
    </property>
    <property name="BillingPostalCode">
      <column name="BillingPostalCode" length="10" />
    </property>
    <property name="Total">
      <column name="Total" precision="10" scale="2" not-null="true" />
    </property>
    <many-to-one name="Customer" class="Customer" column="CustomerId" not-null="true" />
    <set name="InvoiceLines" inverse="true">
      <key column="InvoiceId" />
      <one-to-many class="InvoiceLine" />
    </set>
  </class>

  <class name="InvoiceLine" table="InvoiceLine" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="InvoiceId" column="InvoiceId" insert="false" update="false" />
    <property name="TrackId" column="TrackId" insert="false" update="false" />
    <property name="UnitPrice">
      <column name="UnitPrice" precision="10" scale="2" not-null="true" />
    </property>
    <property name="Quantity" not-null="true" />
    <many-to-one name="Invoice" class="Invoice" column="InvoiceId" not-null="true" />
    <many-to-one name="Track" class="Track" column="TrackId" not-null="true" />
  </class>

  <class name="MediaType" table="MediaType" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name">
      <column name="Name" length="120" />
    </property>
    <set name="Tracks" inverse="true">
      <key column="MediaTypeId" />
      <one-to-many class="Track" />
    </set>
  </class>

  <class name="Playlist" table="Playlist" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name">
      <column name="Name" length="120" />
    </property>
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
    <many-to-one name="Playlist" class="Playlist" column="PlaylistId" insert="false" update="false" not-null="true" />
    <many-to-one name="Track" class="Track" column="TrackId" insert="false" update="false" not-null="true" />
  </class>

  <class name="Track" table="Track" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name">
      <column name="Name" length="200" not-null="true" />
    </property>
    <property name="AlbumId" column="AlbumId" insert="false" update="false" />
    <property name="MediaTypeId" column="MediaTypeId" insert="false" update="false" />
    <property name="GenreId" column="GenreId" insert="false" update="false" />
    <property name="Composer">
      <column name="Composer" length="220" />
    </property>
    <property name="Milliseconds" not-null="true" />
    <property name="Bytes" />
    <property name="UnitPrice">
      <column name="UnitPrice" precision="10" scale="2" not-null="true" />
    </property>
    <many-to-one name="Album" class="Album" column="AlbumId" />
    <many-to-one name="Genre" class="Genre" column="GenreId" />
    <many-to-one name="MediaType" class="MediaType" column="MediaTypeId" not-null="true" />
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
  "model": "Claude (Anthropic); the exact model version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entities and query files use the input namespace Chinook.Domain.Entities; the repository namespace Chinook.DataEFCore.Repositories is not carried over.",
    "The Convert and ConvertAsync methods, the IConvertModel interface, the ApiModel types, the Converters, the JSON and Data Annotation attributes and the using directives of the entity files were dropped: they depend on types outside the input and on no persistence behaviour.",
    "ICollection<T> navigation properties are kept and initialised to HashSet<T> in the constructors, as in the input; they are mapped as inverse set collections.",
    "Every foreign key column is mapped twice: as a scalar property with insert=false and update=false, and as a many-to-one (or key) that writes it. The scalar properties keep the names of the input.",
    "Customer.SupportRep and Employee.ReportsToNavigation are typed Employee? because their foreign keys are nullable; Track.MediaType stays Employee-style nullable as in the input although its column is NOT NULL.",
    "Non-nullable reference properties are initialised with null! to avoid nullable warnings; this is not a behaviour change.",
    "All primary keys are assigned (generator class assigned): the database columns are plain INT NOT NULL without IDENTITY.",
    "PlaylistTrack uses a composite id with mapped=true, so the entity is its own identifier; it therefore overrides Equals and GetHashCode over PlaylistId and TrackId. These are the only members beyond properties and navigations.",
    "Column lengths, precision and scale come from the database script; DATETIME and nullable value types are mapped by reflection without an explicit type attribute.",
    "Every class carries schema=\"{{schema}}\" and every table name is written without brackets.",
    "ChinookContext and its OnModelCreating configuration (ToTable, HasMaxLength, HasColumnType, HasIndex, HasConstraintName, OnDelete) map to the single hbm.xml document; the indexes and EF-specific constraint names are not carried over because they do not affect reads. The Relational:Collation annotation is not carried over.",
    "The repositories' read methods map to HQL query methods on static partial classes named after the repository; because the method names repeat across repositories, the file names are prefixed with the repository name (e.g. AlbumRepository.GetAll.hql), not MethodName.hql.",
    "FindAsync is replaced by HQL queries that return a list; the caller takes the first row or UniqueResult. Identity resolution is inherent in an NHibernate session, so AsNoTrackingWithIdentityResolution has no direct equivalent; the caller must not modify the returned entities if no changes should be flushed.",
    "AlbumRepository.GetById keeps the nullable parameter int? id; with a null value the HQL returns no row, which is assumed to match the intent of the original.",
    "InvoiceRepository.GetByEmployeeId and TrackRepository.GetByArtistId keep the literal 5 of the rewritten input and ignore their id parameter, as the input does; the translation returns the same rows as the input, but this is probably a defect of the input.",
    "PlaylistRepository.GetByTrackId, TrackRepository.GetByPlaylistId and TrackRepository.GetByInvoiceId use correlated exists subqueries in HQL, which mirror the input's Any calls and yield no duplicate rows.",
    "The translation was not compiled or run against NHibernate 5.7.0 or SQL Server 2022; the validity of the composite-id with mapped=true, of the many-to-one and key properties sharing columns, and of the HQL exists subqueries is assumed.",
    "No native SQL and no LINQ provider queries are used, so there are no SqlQuery or CSharpLinqQuery files."
  ]
}
```