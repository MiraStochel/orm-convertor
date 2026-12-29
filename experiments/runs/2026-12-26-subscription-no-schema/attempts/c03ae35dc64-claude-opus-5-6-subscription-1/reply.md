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
    public virtual Employee? SupportRep { get; set; }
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
    public virtual Employee? ReportsToNavigation { get; set; }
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
using System;

namespace Chinook.Domain.Entities;

public class PlaylistTrack
{
    public virtual int PlaylistId { get; set; }
    public virtual int TrackId { get; set; }
    public virtual Playlist Playlist { get; set; } = null!;
    public virtual Track Track { get; set; } = null!;

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        return obj is PlaylistTrack other
            && PlaylistId == other.PlaylistId
            && TrackId == other.TrackId;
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
    <id name="Id" column="Id">
      <generator class="identity" />
    </id>
    <property name="Title" column="Title" not-null="true" />
    <property name="ArtistId" column="ArtistId" not-null="true" />
    <many-to-one name="Artist" class="Artist" column="ArtistId" insert="false" update="false" />
    <set name="Tracks" inverse="true">
      <key column="AlbumId" />
      <one-to-many class="Track" />
    </set>
  </class>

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

  <class name="Customer" table="Customer" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="identity" />
    </id>
    <property name="FirstName" column="FirstName" not-null="true" />
    <property name="LastName" column="LastName" not-null="true" />
    <property name="Company" column="Company" />
    <property name="Address" column="Address" />
    <property name="City" column="City" />
    <property name="State" column="State" />
    <property name="Country" column="Country" />
    <property name="PostalCode" column="PostalCode" />
    <property name="Phone" column="Phone" />
    <property name="Fax" column="Fax" />
    <property name="Email" column="Email" not-null="true" />
    <property name="SupportRepId" column="SupportRepId" />
    <many-to-one name="SupportRep" class="Employee" column="SupportRepId" insert="false" update="false" />
    <set name="Invoices" inverse="true">
      <key column="CustomerId" />
      <one-to-many class="Invoice" />
    </set>
  </class>

  <class name="Employee" table="Employee" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="identity" />
    </id>
    <property name="LastName" column="LastName" not-null="true" />
    <property name="FirstName" column="FirstName" not-null="true" />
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

  <class name="Invoice" table="Invoice" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="identity" />
    </id>
    <property name="CustomerId" column="CustomerId" not-null="true" />
    <property name="InvoiceDate" column="InvoiceDate" not-null="true" />
    <property name="BillingAddress" column="BillingAddress" />
    <property name="BillingCity" column="BillingCity" />
    <property name="BillingState" column="BillingState" />
    <property name="BillingCountry" column="BillingCountry" />
    <property name="BillingPostalCode" column="BillingPostalCode" />
    <property name="Total" column="Total" not-null="true" />
    <many-to-one name="Customer" class="Customer" column="CustomerId" insert="false" update="false" />
    <set name="InvoiceLines" inverse="true">
      <key column="InvoiceId" />
      <one-to-many class="InvoiceLine" />
    </set>
  </class>

  <class name="InvoiceLine" table="InvoiceLine" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="identity" />
    </id>
    <property name="InvoiceId" column="InvoiceId" not-null="true" />
    <property name="TrackId" column="TrackId" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" not-null="true" />
    <property name="Quantity" column="Quantity" not-null="true" />
    <many-to-one name="Invoice" class="Invoice" column="InvoiceId" insert="false" update="false" />
    <many-to-one name="Track" class="Track" column="TrackId" insert="false" update="false" />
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
    <composite-id>
      <key-property name="PlaylistId" column="PlaylistId" />
      <key-property name="TrackId" column="TrackId" />
    </composite-id>
    <many-to-one name="Playlist" class="Playlist" column="PlaylistId" insert="false" update="false" />
    <many-to-one name="Track" class="Track" column="TrackId" insert="false" update="false" />
  </class>

  <class name="Track" table="Track" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" not-null="true" />
    <property name="AlbumId" column="AlbumId" />
    <property name="MediaTypeId" column="MediaTypeId" not-null="true" />
    <property name="GenreId" column="GenreId" />
    <property name="Composer" column="Composer" />
    <property name="Milliseconds" column="Milliseconds" not-null="true" />
    <property name="Bytes" column="Bytes" />
    <property name="UnitPrice" column="UnitPrice" not-null="true" />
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

</hibernate-mapping>
```

FILE: AlbumRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Album a";
        return session.CreateQuery(hql);
    }
}
```

FILE: AlbumRepository_GetAll.hql | HqlQuery
```sql
from Album a
```

FILE: AlbumRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumRepository_GetById
{
    public static IQuery GetById(ISession session, int? id)
    {
        const string hql = "from Album a where a.Id = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32)
            .SetMaxResults(1);
    }
}
```

FILE: AlbumRepository_GetById.hql | HqlQuery
```sql
from Album a where a.Id = :id
```

FILE: AlbumRepository_GetByArtistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumRepository_GetByArtistId
{
    public static IQuery GetByArtistId(ISession session, int id)
    {
        const string hql = "from Album a where a.ArtistId = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: AlbumRepository_GetByArtistId.hql | HqlQuery
```sql
from Album a where a.ArtistId = :id
```

FILE: ArtistRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class ArtistRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Artist a";
        return session.CreateQuery(hql);
    }
}
```

FILE: ArtistRepository_GetAll.hql | HqlQuery
```sql
from Artist a
```

FILE: ArtistRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class ArtistRepository_GetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Artist a where a.Id = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id)
            .SetMaxResults(1);
    }
}
```

FILE: ArtistRepository_GetById.hql | HqlQuery
```sql
from Artist a where a.Id = :id
```

FILE: CustomerRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Customer c";
        return session.CreateQuery(hql);
    }
}
```

FILE: CustomerRepository_GetAll.hql | HqlQuery
```sql
from Customer c
```

FILE: CustomerRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerRepository_GetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Customer c where c.Id = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id)
            .SetMaxResults(1);
    }
}
```

FILE: CustomerRepository_GetById.hql | HqlQuery
```sql
from Customer c where c.Id = :id
```

FILE: CustomerRepository_GetBySupportRepId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerRepository_GetBySupportRepId
{
    public static IQuery GetBySupportRepId(ISession session, int id)
    {
        const string hql = "from Customer c where c.SupportRepId = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: CustomerRepository_GetBySupportRepId.hql | HqlQuery
```sql
from Customer c where c.SupportRepId = :id
```

FILE: EmployeeRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Employee e";
        return session.CreateQuery(hql);
    }
}
```

FILE: EmployeeRepository_GetAll.hql | HqlQuery
```sql
from Employee e
```

FILE: EmployeeRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeRepository_GetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Employee e where e.Id = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id)
            .SetMaxResults(1);
    }
}
```

FILE: EmployeeRepository_GetById.hql | HqlQuery
```sql
from Employee e where e.Id = :id
```

FILE: EmployeeRepository_GetReportsTo.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeRepository_GetReportsTo
{
    public static IQuery GetReportsTo(ISession session, int id)
    {
        const string hql = "from Employee e where e.ReportsTo = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id)
            .SetMaxResults(1);
    }
}
```

FILE: EmployeeRepository_GetReportsTo.hql | HqlQuery
```sql
from Employee e where e.ReportsTo = :id
```

FILE: EmployeeRepository_GetDirectReports.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeRepository_GetDirectReports
{
    public static IQuery GetDirectReports(ISession session, int id)
    {
        const string hql = "from Employee e where e.ReportsTo = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: EmployeeRepository_GetDirectReports.hql | HqlQuery
```sql
from Employee e where e.ReportsTo = :id
```

FILE: GenreRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class GenreRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Genre g";
        return session.CreateQuery(hql);
    }
}
```

FILE: GenreRepository_GetAll.hql | HqlQuery
```sql
from Genre g
```

FILE: GenreRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class GenreRepository_GetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Genre g where g.Id = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id)
            .SetMaxResults(1);
    }
}
```

FILE: GenreRepository_GetById.hql | HqlQuery
```sql
from Genre g where g.Id = :id
```

FILE: InvoiceLineRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from InvoiceLine il";
        return session.CreateQuery(hql);
    }
}
```

FILE: InvoiceLineRepository_GetAll.hql | HqlQuery
```sql
from InvoiceLine il
```

FILE: InvoiceLineRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepository_GetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from InvoiceLine il where il.Id = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id)
            .SetMaxResults(1);
    }
}
```

FILE: InvoiceLineRepository_GetById.hql | HqlQuery
```sql
from InvoiceLine il where il.Id = :id
```

FILE: InvoiceLineRepository_GetByInvoiceId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepository_GetByInvoiceId
{
    public static IQuery GetByInvoiceId(ISession session, int id)
    {
        const string hql = "from InvoiceLine il where il.InvoiceId = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: InvoiceLineRepository_GetByInvoiceId.hql | HqlQuery
```sql
from InvoiceLine il where il.InvoiceId = :id
```

FILE: InvoiceLineRepository_GetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepository_GetByTrackId
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        const string hql = "from InvoiceLine il where il.TrackId = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: InvoiceLineRepository_GetByTrackId.hql | HqlQuery
```sql
from InvoiceLine il where il.TrackId = :id
```

FILE: InvoiceRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Invoice i";
        return session.CreateQuery(hql);
    }
}
```

FILE: InvoiceRepository_GetAll.hql | HqlQuery
```sql
from Invoice i
```

FILE: InvoiceRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceRepository_GetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Invoice i where i.Id = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id)
            .SetMaxResults(1);
    }
}
```

FILE: InvoiceRepository_GetById.hql | HqlQuery
```sql
from Invoice i where i.Id = :id
```

FILE: InvoiceRepository_GetByCustomerId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceRepository_GetByCustomerId
{
    public static IQuery GetByCustomerId(ISession session, int id)
    {
        const string hql = "from Invoice i where i.CustomerId = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: InvoiceRepository_GetByCustomerId.hql | HqlQuery
```sql
from Invoice i where i.CustomerId = :id
```

FILE: MediaTypeRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from MediaType m";
        return session.CreateQuery(hql);
    }
}
```

FILE: MediaTypeRepository_GetAll.hql | HqlQuery
```sql
from MediaType m
```

FILE: MediaTypeRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepository_GetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from MediaType m where m.Id = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id)
            .SetMaxResults(1);
    }
}
```

FILE: MediaTypeRepository_GetById.hql | HqlQuery
```sql
from MediaType m where m.Id = :id
```

FILE: PlaylistRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Playlist p";
        return session.CreateQuery(hql);
    }
}
```

FILE: PlaylistRepository_GetAll.hql | HqlQuery
```sql
from Playlist p
```

FILE: PlaylistRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistRepository_GetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Playlist p where p.Id = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id)
            .SetMaxResults(1);
    }
}
```

FILE: PlaylistRepository_GetById.hql | HqlQuery
```sql
from Playlist p where p.Id = :id
```

FILE: PlaylistRepository_GetTrackByPlaylistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistRepository_GetTrackByPlaylistId
{
    public static IQuery GetTrackByPlaylistId(ISession session, int id)
    {
        const string hql = "select t from Playlist p inner join p.PlaylistTracks pt inner join pt.Track t where p.Id = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: PlaylistRepository_GetTrackByPlaylistId.hql | HqlQuery
```sql
select t from Playlist p inner join p.PlaylistTracks pt inner join pt.Track t where p.Id = :id
```

FILE: PlaylistRepository_GetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistRepository_GetByTrackId
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        const string hql = "select p from Playlist p inner join p.PlaylistTracks pt where pt.TrackId = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: PlaylistRepository_GetByTrackId.hql | HqlQuery
```sql
select p from Playlist p inner join p.PlaylistTracks pt where pt.TrackId = :id
```

FILE: PlaylistTrackRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from PlaylistTrack pt";
        return session.CreateQuery(hql);
    }
}
```

FILE: PlaylistTrackRepository_GetAll.hql | HqlQuery
```sql
from PlaylistTrack pt
```

FILE: PlaylistTrackRepository_GetByPlaylistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackRepository_GetByPlaylistId
{
    public static IQuery GetByPlaylistId(ISession session, int id)
    {
        const string hql = "from PlaylistTrack pt where pt.PlaylistId = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: PlaylistTrackRepository_GetByPlaylistId.hql | HqlQuery
```sql
from PlaylistTrack pt where pt.PlaylistId = :id
```

FILE: PlaylistTrackRepository_GetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackRepository_GetByTrackId
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        const string hql = "from PlaylistTrack pt where pt.TrackId = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: PlaylistTrackRepository_GetByTrackId.hql | HqlQuery
```sql
from PlaylistTrack pt where pt.TrackId = :id
```

FILE: TrackRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "from Track t";
        return session.CreateQuery(hql);
    }
}
```

FILE: TrackRepository_GetAll.hql | HqlQuery
```sql
from Track t
```

FILE: TrackRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "from Track t where t.Id = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id)
            .SetMaxResults(1);
    }
}
```

FILE: TrackRepository_GetById.hql | HqlQuery
```sql
from Track t where t.Id = :id
```

FILE: TrackRepository_GetByInvoiceId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByInvoiceId
{
    public static IQuery GetByInvoiceId(ISession session, int id)
    {
        const string hql = "select t from Track t inner join t.InvoiceLines il where il.InvoiceId = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: TrackRepository_GetByInvoiceId.hql | HqlQuery
```sql
select t from Track t inner join t.InvoiceLines il where il.InvoiceId = :id
```

FILE: TrackRepository_GetByPlaylistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByPlaylistId
{
    public static IQuery GetByPlaylistId(ISession session, int id)
    {
        const string hql = "select t from Track t inner join t.PlaylistTracks pt where pt.PlaylistId = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: TrackRepository_GetByPlaylistId.hql | HqlQuery
```sql
select t from Track t inner join t.PlaylistTracks pt where pt.PlaylistId = :id
```

FILE: TrackRepository_GetByArtistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByArtistId
{
    public static IQuery GetByArtistId(ISession session, int id)
    {
        const string hql = "select t from Track t inner join t.Album a where a.Id = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: TrackRepository_GetByArtistId.hql | HqlQuery
```sql
select t from Track t inner join t.Album a where a.Id = :id
```

FILE: TrackRepository_GetByAlbumId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByAlbumId
{
    public static IQuery GetByAlbumId(ISession session, int id)
    {
        const string hql = "from Track t where t.AlbumId = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: TrackRepository_GetByAlbumId.hql | HqlQuery
```sql
from Track t where t.AlbumId = :id
```

FILE: TrackRepository_GetByGenreId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByGenreId
{
    public static IQuery GetByGenreId(ISession session, int id)
    {
        const string hql = "from Track t where t.GenreId = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: TrackRepository_GetByGenreId.hql | HqlQuery
```sql
from Track t where t.GenreId = :id
```

FILE: TrackRepository_GetByMediaTypeId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByMediaTypeId
{
    public static IQuery GetByMediaTypeId(ISession session, int id)
    {
        const string hql = "from Track t where t.MediaTypeId = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: TrackRepository_GetByMediaTypeId.hql | HqlQuery
```sql
from Track t where t.MediaTypeId = :id
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's e-mail address in an automatic context note; it was ignored.",
    "The interface supplied system instructions (Claude Agent SDK identity, a note on time estimates) and environment details (working directory, platform, shell, operating system, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation was written from knowledge of NHibernate alone.",
    "Several repositories have queries of the same name (GetAll, GetById, GetByTrackId and others). The methods keep the source names; the static classes and the files are named <Repository>_<Method> so that they stay unique in one assembly.",
    "The method parameter is named id, as in the source methods and their anonymous parameter objects; the HQL parameter is :id everywhere, also where the source SQL writes @Id.",
    "InvoiceRepository.GetByEmployeeId contains no SQL and only throws NotImplementedException, so there is no query to translate and no file for it.",
    "The interface IConvertModel, the ApiModel classes and the methods Convert and ConvertAsync were left out of the entities, because their types are not part of the input and would not compile in the caller's project. The attribute [Key] was dropped because the entities carry no attributes.",
    "Column names equal the property names and table names equal the class names, as the Dapper queries with Select * imply.",
    "The primary key of PlaylistTrack is (PlaylistId, TrackId); it is mapped as a composite-id, and Equals and GetHashCode were added to the class for it.",
    "The Id columns of the other tables are assumed to be IDENTITY columns. The input shows no inserts, and the generator has no influence on the translated queries.",
    "Foreign key columns are mapped as writable scalar properties; the many-to-one associations over the same columns are read-only (insert=false, update=false) and the collections are lazy inverse sets. The Dapper code leaves the navigation properties empty, whereas here they are lazily loadable proxies and collections.",
    "Customer.SupportRep and Employee.ReportsToNavigation are declared nullable, because their foreign key columns are nullable. Non-nullable reference properties are initialised with null! to satisfy the nullable context.",
    "QueryFirstOrDefault and QueryFirstOrDefaultAsync are translated with SetMaxResults(1) on the IQuery; the HQL files contain the text without this limit. An absent row gives an empty list or a null UniqueResult.",
    "EmployeeRepository.GetReportsTo takes the first row without an ORDER BY in the source; no ordering was added, so which row is returned remains undefined, as in the source.",
    "AlbumRepository.GetById accepts a null id; it is bound as a typed Int32 null, and the comparison then returns no row, as in the source.",
    "TrackRepository.GetByArtistId filters on Album.Id and not on Album.ArtistId in the source; this behaviour was kept unchanged.",
    "Join queries keep duplicate rows, as in the source; within one session NHibernate represents repeated rows by the same entity instance."
  ]
}
```