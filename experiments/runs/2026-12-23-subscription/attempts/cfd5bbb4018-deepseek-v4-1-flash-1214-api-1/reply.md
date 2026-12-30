FILE: Album.cs | CSharpEntity
```csharp
using System;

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
using System;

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
using System;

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
using System;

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
using System;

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
using System;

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
using System;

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

[Serializable]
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

        if (obj is not PlaylistTrack other)
        {
            return false;
        }

        return Equals(PlaylistId, other.PlaylistId)
            && Equals(TrackId, other.TrackId);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(PlaylistId, TrackId);
    }
}
```

FILE: Track.cs | CSharpEntity
```csharp
using System;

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
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Title" column="Title" type="String" not-null="true" />
    <property name="ArtistId" column="ArtistId" type="Int32" not-null="true" />
    <many-to-one name="Artist" column="ArtistId" class="Artist" insert="false" update="false" />
    <set name="Tracks" inverse="true" lazy="true">
      <key column="AlbumId" />
      <one-to-many class="Track" />
    </set>
  </class>

  <class name="Artist" table="Artist" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" />
    <set name="Albums" inverse="true" lazy="true">
      <key column="ArtistId" />
      <one-to-many class="Album" />
    </set>
  </class>

  <class name="Customer" table="Customer" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="FirstName" column="FirstName" type="String" not-null="true" />
    <property name="LastName" column="LastName" type="String" not-null="true" />
    <property name="Company" column="Company" type="String" />
    <property name="Address" column="Address" type="String" />
    <property name="City" column="City" type="String" />
    <property name="State" column="State" type="String" />
    <property name="Country" column="Country" type="String" />
    <property name="PostalCode" column="PostalCode" type="String" />
    <property name="Phone" column="Phone" type="String" />
    <property name="Fax" column="Fax" type="String" />
    <property name="Email" column="Email" type="String" not-null="true" />
    <property name="SupportRepId" column="SupportRepId" type="Int32" />
    <many-to-one name="SupportRep" column="SupportRepId" class="Employee" insert="false" update="false" />
    <set name="Invoices" inverse="true" lazy="true">
      <key column="CustomerId" />
      <one-to-many class="Invoice" />
    </set>
  </class>

  <class name="Employee" table="Employee" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="LastName" column="LastName" type="String" not-null="true" />
    <property name="FirstName" column="FirstName" type="String" not-null="true" />
    <property name="Title" column="Title" type="String" />
    <property name="ReportsTo" column="ReportsTo" type="Int32" />
    <property name="BirthDate" column="BirthDate" type="DateTime" />
    <property name="HireDate" column="HireDate" type="DateTime" />
    <property name="Address" column="Address" type="String" />
    <property name="City" column="City" type="String" />
    <property name="State" column="State" type="String" />
    <property name="Country" column="Country" type="String" />
    <property name="PostalCode" column="PostalCode" type="String" />
    <property name="Phone" column="Phone" type="String" />
    <property name="Fax" column="Fax" type="String" />
    <property name="Email" column="Email" type="String" />
    <many-to-one name="ReportsToNavigation" column="ReportsTo" class="Employee" insert="false" update="false" />
    <set name="Customers" inverse="true" lazy="true">
      <key column="SupportRepId" />
      <one-to-many class="Customer" />
    </set>
    <set name="InverseReportsToNavigation" inverse="true" lazy="true">
      <key column="ReportsTo" />
      <one-to-many class="Employee" />
    </set>
  </class>

  <class name="Genre" table="Genre" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" />
    <set name="Tracks" inverse="true" lazy="true">
      <key column="GenreId" />
      <one-to-many class="Track" />
    </set>
  </class>

  <class name="Invoice" table="Invoice" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="CustomerId" column="CustomerId" type="Int32" not-null="true" />
    <property name="InvoiceDate" column="InvoiceDate" type="DateTime" not-null="true" />
    <property name="BillingAddress" column="BillingAddress" type="String" />
    <property name="BillingCity" column="BillingCity" type="String" />
    <property name="BillingState" column="BillingState" type="String" />
    <property name="BillingCountry" column="BillingCountry" type="String" />
    <property name="BillingPostalCode" column="BillingPostalCode" type="String" />
    <property name="Total" column="Total" type="Decimal" not-null="true" />
    <many-to-one name="Customer" column="CustomerId" class="Customer" insert="false" update="false" />
    <set name="InvoiceLines" inverse="true" lazy="true">
      <key column="InvoiceId" />
      <one-to-many class="InvoiceLine" />
    </set>
  </class>

  <class name="InvoiceLine" table="InvoiceLine" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="InvoiceId" column="InvoiceId" type="Int32" not-null="true" />
    <property name="TrackId" column="TrackId" type="Int32" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" not-null="true" />
    <property name="Quantity" column="Quantity" type="Int32" not-null="true" />
    <many-to-one name="Invoice" column="InvoiceId" class="Invoice" insert="false" update="false" />
    <many-to-one name="Track" column="TrackId" class="Track" insert="false" update="false" />
  </class>

  <class name="MediaType" table="MediaType" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" />
    <set name="Tracks" inverse="true" lazy="true">
      <key column="MediaTypeId" />
      <one-to-many class="Track" />
    </set>
  </class>

  <class name="Playlist" table="Playlist" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" />
    <set name="PlaylistTracks" inverse="true" lazy="true">
      <key column="PlaylistId" />
      <one-to-many class="PlaylistTrack" />
    </set>
  </class>

  <class name="PlaylistTrack" table="PlaylistTrack" schema="{{schema}}">
    <composite-id>
      <key-property name="PlaylistId" column="PlaylistId" type="Int32" />
      <key-property name="TrackId" column="TrackId" type="Int32" />
    </composite-id>
    <many-to-one name="Playlist" column="PlaylistId" class="Playlist" insert="false" update="false" />
    <many-to-one name="Track" column="TrackId" class="Track" insert="false" update="false" />
  </class>

  <class name="Track" table="Track" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" not-null="true" />
    <property name="AlbumId" column="AlbumId" type="Int32" />
    <property name="MediaTypeId" column="MediaTypeId" type="Int32" not-null="true" />
    <property name="GenreId" column="GenreId" type="Int32" />
    <property name="Composer" column="Composer" type="String" />
    <property name="Milliseconds" column="Milliseconds" type="Int32" not-null="true" />
    <property name="Bytes" column="Bytes" type="Int32" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" not-null="true" />
    <many-to-one name="Album" column="AlbumId" class="Album" insert="false" update="false" />
    <many-to-one name="Genre" column="GenreId" class="Genre" insert="false" update="false" />
    <many-to-one name="MediaType" column="MediaTypeId" class="MediaType" insert="false" update="false" />
    <set name="InvoiceLines" inverse="true" lazy="true">
      <key column="TrackId" />
      <one-to-many class="InvoiceLine" />
    </set>
    <set name="PlaylistTracks" inverse="true" lazy="true">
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

public static partial class AlbumRepository
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery("from Album");
    }
}
```

FILE: AlbumRepository_GetAll.hql | HqlQuery
```hql
from Album
```

FILE: AlbumRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class AlbumRepository
{
    public static IQuery GetById(ISession session, int? id)
    {
        return session.CreateQuery("from Album a where a.Id = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: AlbumRepository_GetById.hql | HqlQuery
```hql
from Album a where a.Id = :id
```

FILE: AlbumRepository_GetByArtistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class AlbumRepository
{
    public static IQuery GetByArtistId(ISession session, int id)
    {
        return session.CreateQuery("from Album a where a.ArtistId = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: AlbumRepository_GetByArtistId.hql | HqlQuery
```hql
from Album a where a.ArtistId = :id
```

FILE: ArtistRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class ArtistRepository
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery("from Artist");
    }
}
```

FILE: ArtistRepository_GetAll.hql | HqlQuery
```hql
from Artist
```

FILE: ArtistRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class ArtistRepository
{
    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery("from Artist a where a.Id = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: ArtistRepository_GetById.hql | HqlQuery
```hql
from Artist a where a.Id = :id
```

FILE: CustomerRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class CustomerRepository
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery("from Customer");
    }
}
```

FILE: CustomerRepository_GetAll.hql | HqlQuery
```hql
from Customer
```

FILE: CustomerRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class CustomerRepository
{
    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery("from Customer c where c.Id = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: CustomerRepository_GetById.hql | HqlQuery
```hql
from Customer c where c.Id = :id
```

FILE: CustomerRepository_GetBySupportRepId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class CustomerRepository
{
    public static IQuery GetBySupportRepId(ISession session, int id)
    {
        return session.CreateQuery("from Customer c where c.SupportRepId = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: CustomerRepository_GetBySupportRepId.hql | HqlQuery
```hql
from Customer c where c.SupportRepId = :id
```

FILE: EmployeeRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class EmployeeRepository
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery("from Employee");
    }
}
```

FILE: EmployeeRepository_GetAll.hql | HqlQuery
```hql
from Employee
```

FILE: EmployeeRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class EmployeeRepository
{
    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery("from Employee e where e.Id = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: EmployeeRepository_GetById.hql | HqlQuery
```hql
from Employee e where e.Id = :id
```

FILE: EmployeeRepository_GetReportsTo.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class EmployeeRepository
{
    public static IQuery GetReportsTo(ISession session, int id)
    {
        return session.CreateQuery("from Employee e where e.Id = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: EmployeeRepository_GetReportsTo.hql | HqlQuery
```hql
from Employee e where e.Id = :id
```

FILE: EmployeeRepository_GetDirectReports.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class EmployeeRepository
{
    public static IQuery GetDirectReports(ISession session, int id)
    {
        return session.CreateQuery("from Employee e where e.ReportsTo = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: EmployeeRepository_GetDirectReports.hql | HqlQuery
```hql
from Employee e where e.ReportsTo = :id
```

FILE: GenreRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class GenreRepository
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery("from Genre");
    }
}
```

FILE: GenreRepository_GetAll.hql | HqlQuery
```hql
from Genre
```

FILE: GenreRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class GenreRepository
{
    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery("from Genre g where g.Id = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: GenreRepository_GetById.hql | HqlQuery
```hql
from Genre g where g.Id = :id
```

FILE: InvoiceLineRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class InvoiceLineRepository
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery("from InvoiceLine");
    }
}
```

FILE: InvoiceLineRepository_GetAll.hql | HqlQuery
```hql
from InvoiceLine
```

FILE: InvoiceLineRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class InvoiceLineRepository
{
    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery("from InvoiceLine il where il.Id = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: InvoiceLineRepository_GetById.hql | HqlQuery
```hql
from InvoiceLine il where il.Id = :id
```

FILE: InvoiceLineRepository_GetByInvoiceId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class InvoiceLineRepository
{
    public static IQuery GetByInvoiceId(ISession session, int id)
    {
        return session.CreateQuery("from InvoiceLine il where il.InvoiceId = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: InvoiceLineRepository_GetByInvoiceId.hql | HqlQuery
```hql
from InvoiceLine il where il.InvoiceId = :id
```

FILE: InvoiceLineRepository_GetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class InvoiceLineRepository
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        return session.CreateQuery("from InvoiceLine il where il.TrackId = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: InvoiceLineRepository_GetByTrackId.hql | HqlQuery
```hql
from InvoiceLine il where il.TrackId = :id
```

FILE: InvoiceRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class InvoiceRepository
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery("from Invoice");
    }
}
```

FILE: InvoiceRepository_GetAll.hql | HqlQuery
```hql
from Invoice
```

FILE: InvoiceRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class InvoiceRepository
{
    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery("from Invoice i where i.Id = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: InvoiceRepository_GetById.hql | HqlQuery
```hql
from Invoice i where i.Id = :id
```

FILE: InvoiceRepository_GetByEmployeeId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class InvoiceRepository
{
    public static IQuery GetByEmployeeId(ISession session, int id)
    {
        return session.CreateQuery(
            "from Invoice i where i.CustomerId in (select c.Id from Customer c where c.SupportRepId = 5)");
    }
}
```

FILE: InvoiceRepository_GetByEmployeeId.hql | HqlQuery
```hql
from Invoice i where i.CustomerId in (select c.Id from Customer c where c.SupportRepId = 5)
```

FILE: InvoiceRepository_GetByCustomerId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class InvoiceRepository
{
    public static IQuery GetByCustomerId(ISession session, int id)
    {
        return session.CreateQuery("from Invoice i where i.CustomerId = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: InvoiceRepository_GetByCustomerId.hql | HqlQuery
```hql
from Invoice i where i.CustomerId = :id
```

FILE: MediaTypeRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class MediaTypeRepository
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery("from MediaType");
    }
}
```

FILE: MediaTypeRepository_GetAll.hql | HqlQuery
```hql
from MediaType
```

FILE: MediaTypeRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class MediaTypeRepository
{
    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery("from MediaType m where m.Id = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: MediaTypeRepository_GetById.hql | HqlQuery
```hql
from MediaType m where m.Id = :id
```

FILE: PlaylistRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class PlaylistRepository
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery("from Playlist");
    }
}
```

FILE: PlaylistRepository_GetAll.hql | HqlQuery
```hql
from Playlist
```

FILE: PlaylistRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class PlaylistRepository
{
    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery("from Playlist p where p.Id = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: PlaylistRepository_GetById.hql | HqlQuery
```hql
from Playlist p where p.Id = :id
```

FILE: PlaylistRepository_GetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class PlaylistRepository
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        return session.CreateQuery(
                "from Playlist p where p.Id in (select pt.PlaylistId from PlaylistTrack pt where pt.TrackId = :id)")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: PlaylistRepository_GetByTrackId.hql | HqlQuery
```hql
from Playlist p where p.Id in (select pt.PlaylistId from PlaylistTrack pt where pt.TrackId = :id)
```

FILE: TrackRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery("from Track");
    }
}
```

FILE: TrackRepository_GetAll.hql | HqlQuery
```hql
from Track
```

FILE: TrackRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery("from Track t where t.Id = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: TrackRepository_GetById.hql | HqlQuery
```hql
from Track t where t.Id = :id
```

FILE: TrackRepository_GetByAlbumId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQuery GetByAlbumId(ISession session, int id)
    {
        return session.CreateQuery("from Track t where t.AlbumId = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: TrackRepository_GetByAlbumId.hql | HqlQuery
```hql
from Track t where t.AlbumId = :id
```

FILE: TrackRepository_GetByGenreId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQuery GetByGenreId(ISession session, int id)
    {
        return session.CreateQuery("from Track t where t.GenreId = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: TrackRepository_GetByGenreId.hql | HqlQuery
```hql
from Track t where t.GenreId = :id
```

FILE: TrackRepository_GetByMediaTypeId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQuery GetByMediaTypeId(ISession session, int id)
    {
        return session.CreateQuery("from Track t where t.MediaTypeId = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: TrackRepository_GetByMediaTypeId.hql | HqlQuery
```hql
from Track t where t.MediaTypeId = :id
```

FILE: TrackRepository_GetByPlaylistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQuery GetByPlaylistId(ISession session, int id)
    {
        return session.CreateQuery(
                "from Track t where t.Id in (select pt.TrackId from PlaylistTrack pt where pt.PlaylistId = :id)")
            .SetParameter("id", id, NHibernateUtil.Int32);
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
        return session.CreateQuery(
            "from Track t where t.AlbumId in (select a.Id from Album a where a.ArtistId = 5)");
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
        return session.CreateQuery(
                "from Track t where t.Id in (select il.TrackId from InvoiceLine il where il.InvoiceId = :id)")
            .SetParameter("id", id, NHibernateUtil.Int32);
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
  "model": "OpenAI assistant (model name and version not exposed in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Non-query infrastructure from the EF Core code (DbContext, repository constructors, Dispose, interfaces, API-model conversion methods, and JSON/annotation usings) was omitted; model configuration was translated into the NHibernate mapping document.",
    "Each repository query is represented by its own partial static repository class declaration in the entity namespace, preserving repository and method names; file names are prefixed with the repository name to disambiguate repeated method names such as GetAll and GetById.",
    "All primary-key generators are assigned because the existing SQL Server tables have no IDENTITY columns; PlaylistTrack uses a composite id with Equals and GetHashCode.",
    "EF Core FindAsync calls are translated to primary-key HQL queries; when no row exists the query yields no rows, and a null Album id binds as an Int32 null and yields no row.",
    "The source methods GetByEmployeeId on InvoiceRepository and GetByArtistId on TrackRepository ignore their id parameter and hardcode support representative/artist 5; that behavior is preserved.",
    "AsNoTrackingWithIdentityResolution affects tracking only and was omitted; collection and many-to-one navigations are mapped, with foreign-key scalar properties retained and read-only many-to-one mappings used to avoid duplicate writes.",
    "NHibernate HQL subqueries using IN were used for EF Any predicates; primary-key uniqueness makes them row-equivalent."
  ]
}
```