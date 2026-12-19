FILE: Album.cs | CSharpEntity
```csharp
using System;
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
using System;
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
using System;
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
using System;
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
using System;
using System.Collections.Generic;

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
using System;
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
        return PlaylistId == other.PlaylistId && TrackId == other.TrackId;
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Chinook.Domain.Entities" default-access="property">

  <class name="Album" table="Album" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Title" column="Title" type="String" length="160" not-null="true" />
    <property name="ArtistId" column="ArtistId" type="Int32" not-null="true" />
    <many-to-one name="Artist" class="Artist" column="ArtistId" insert="false" update="false" />
    <set name="Tracks" inverse="true" lazy="true">
      <key column="AlbumId" />
      <one-to-many class="Track" />
    </set>
  </class>

  <class name="Artist" table="Artist" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="120" />
    <set name="Albums" inverse="true" lazy="true">
      <key column="ArtistId" />
      <one-to-many class="Album" />
    </set>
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
    <set name="Invoices" inverse="true" lazy="true">
      <key column="CustomerId" />
      <one-to-many class="Invoice" />
    </set>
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
    <property name="Name" column="Name" type="String" length="120" />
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
    <property name="BillingAddress" column="BillingAddress" type="String" length="70" />
    <property name="BillingCity" column="BillingCity" type="String" length="40" />
    <property name="BillingState" column="BillingState" type="String" length="40" />
    <property name="BillingCountry" column="BillingCountry" type="String" length="40" />
    <property name="BillingPostalCode" column="BillingPostalCode" type="String" length="10" />
    <property name="Total" column="Total" type="Decimal" precision="10" scale="2" not-null="true" />
    <many-to-one name="Customer" class="Customer" column="CustomerId" insert="false" update="false" />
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
    <set name="Tracks" inverse="true" lazy="true">
      <key column="MediaTypeId" />
      <one-to-many class="Track" />
    </set>
  </class>

  <class name="Playlist" table="Playlist" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="120" />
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

FILE: AlbumGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumGetAllQuery
{
    public static IQuery AlbumGetAll(ISession session)
    {
        return session.CreateQuery("from Album a");
    }
}
```

FILE: AlbumGetAll.hql | HqlQuery
```
from Album a
```

FILE: AlbumGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumGetByIdQuery
{
    public static IQuery AlbumGetById(ISession session, int? id)
    {
        return session.CreateQuery("from Album a where a.Id = :id")
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: AlbumGetById.hql | HqlQuery
```
from Album a where a.Id = :id
```

FILE: AlbumGetByArtistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumGetByArtistIdQuery
{
    public static IQuery AlbumGetByArtistId(ISession session, int id)
    {
        return session.CreateQuery("from Album a where a.ArtistId = :id")
            .SetParameter("id", id);
    }
}
```

FILE: AlbumGetByArtistId.hql | HqlQuery
```
from Album a where a.ArtistId = :id
```

FILE: ArtistGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class ArtistGetAllQuery
{
    public static IQuery ArtistGetAll(ISession session)
    {
        return session.CreateQuery("from Artist a");
    }
}
```

FILE: ArtistGetAll.hql | HqlQuery
```
from Artist a
```

FILE: ArtistGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class ArtistGetByIdQuery
{
    public static IQuery ArtistGetById(ISession session, int id)
    {
        return session.CreateQuery("from Artist a where a.Id = :id")
            .SetParameter("id", id);
    }
}
```

FILE: ArtistGetById.hql | HqlQuery
```
from Artist a where a.Id = :id
```

FILE: CustomerGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerGetAllQuery
{
    public static IQuery CustomerGetAll(ISession session)
    {
        return session.CreateQuery("from Customer c");
    }
}
```

FILE: CustomerGetAll.hql | HqlQuery
```
from Customer c
```

FILE: CustomerGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerGetByIdQuery
{
    public static IQuery CustomerGetById(ISession session, int id)
    {
        return session.CreateQuery("from Customer c where c.Id = :id")
            .SetParameter("id", id);
    }
}
```

FILE: CustomerGetById.hql | HqlQuery
```
from Customer c where c.Id = :id
```

FILE: CustomerGetBySupportRepId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerGetBySupportRepIdQuery
{
    public static IQuery CustomerGetBySupportRepId(ISession session, int id)
    {
        return session.CreateQuery("from Customer c where c.SupportRepId = :id")
            .SetParameter("id", id);
    }
}
```

FILE: CustomerGetBySupportRepId.hql | HqlQuery
```
from Customer c where c.SupportRepId = :id
```

FILE: EmployeeGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeGetAllQuery
{
    public static IQuery EmployeeGetAll(ISession session)
    {
        return session.CreateQuery("from Employee e");
    }
}
```

FILE: EmployeeGetAll.hql | HqlQuery
```
from Employee e
```

FILE: EmployeeGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeGetByIdQuery
{
    public static IQuery EmployeeGetById(ISession session, int id)
    {
        return session.CreateQuery("from Employee e where e.Id = :id")
            .SetParameter("id", id);
    }
}
```

FILE: EmployeeGetById.hql | HqlQuery
```
from Employee e where e.Id = :id
```

FILE: EmployeeGetReportsTo.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeGetReportsToQuery
{
    public static IQuery EmployeeGetReportsTo(ISession session, int id)
    {
        return session.CreateQuery("from Employee e where e.Id = :id")
            .SetParameter("id", id);
    }
}
```

FILE: EmployeeGetReportsTo.hql | HqlQuery
```
from Employee e where e.Id = :id
```

FILE: EmployeeGetDirectReports.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeGetDirectReportsQuery
{
    public static IQuery EmployeeGetDirectReports(ISession session, int id)
    {
        return session.CreateQuery("from Employee e where e.ReportsTo = :id")
            .SetParameter("id", id);
    }
}
```

FILE: EmployeeGetDirectReports.hql | HqlQuery
```
from Employee e where e.ReportsTo = :id
```

FILE: GenreGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class GenreGetAllQuery
{
    public static IQuery GenreGetAll(ISession session)
    {
        return session.CreateQuery("from Genre g");
    }
}
```

FILE: GenreGetAll.hql | HqlQuery
```
from Genre g
```

FILE: GenreGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class GenreGetByIdQuery
{
    public static IQuery GenreGetById(ISession session, int id)
    {
        return session.CreateQuery("from Genre g where g.Id = :id")
            .SetParameter("id", id);
    }
}
```

FILE: GenreGetById.hql | HqlQuery
```
from Genre g where g.Id = :id
```

FILE: InvoiceLineGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetAllQuery
{
    public static IQuery InvoiceLineGetAll(ISession session)
    {
        return session.CreateQuery("from InvoiceLine il");
    }
}
```

FILE: InvoiceLineGetAll.hql | HqlQuery
```
from InvoiceLine il
```

FILE: InvoiceLineGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetByIdQuery
{
    public static IQuery InvoiceLineGetById(ISession session, int id)
    {
        return session.CreateQuery("from InvoiceLine il where il.Id = :id")
            .SetParameter("id", id);
    }
}
```

FILE: InvoiceLineGetById.hql | HqlQuery
```
from InvoiceLine il where il.Id = :id
```

FILE: InvoiceLineGetByInvoiceId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetByInvoiceIdQuery
{
    public static IQuery InvoiceLineGetByInvoiceId(ISession session, int id)
    {
        return session.CreateQuery("from InvoiceLine il where il.InvoiceId = :id")
            .SetParameter("id", id);
    }
}
```

FILE: InvoiceLineGetByInvoiceId.hql | HqlQuery
```
from InvoiceLine il where il.InvoiceId = :id
```

FILE: InvoiceLineGetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetByTrackIdQuery
{
    public static IQuery InvoiceLineGetByTrackId(ISession session, int id)
    {
        return session.CreateQuery("from InvoiceLine il where il.TrackId = :id")
            .SetParameter("id", id);
    }
}
```

FILE: InvoiceLineGetByTrackId.hql | HqlQuery
```
from InvoiceLine il where il.TrackId = :id
```

FILE: InvoiceGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceGetAllQuery
{
    public static IQuery InvoiceGetAll(ISession session)
    {
        return session.CreateQuery("from Invoice i");
    }
}
```

FILE: InvoiceGetAll.hql | HqlQuery
```
from Invoice i
```

FILE: InvoiceGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceGetByIdQuery
{
    public static IQuery InvoiceGetById(ISession session, int id)
    {
        return session.CreateQuery("from Invoice i where i.Id = :id")
            .SetParameter("id", id);
    }
}
```

FILE: InvoiceGetById.hql | HqlQuery
```
from Invoice i where i.Id = :id
```

FILE: InvoiceGetByEmployeeId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceGetByEmployeeIdQuery
{
    // As in the source query, the parameter id is not used: the support rep is the literal 5.
    public static IQuery InvoiceGetByEmployeeId(ISession session, int id)
    {
        return session.CreateQuery("from Invoice i where exists (select c.Id from Customer c where c.Id = i.CustomerId and c.SupportRepId = 5)");
    }
}
```

FILE: InvoiceGetByEmployeeId.hql | HqlQuery
```
from Invoice i where exists (select c.Id from Customer c where c.Id = i.CustomerId and c.SupportRepId = 5)
```

FILE: InvoiceGetByCustomerId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceGetByCustomerIdQuery
{
    public static IQuery InvoiceGetByCustomerId(ISession session, int id)
    {
        return session.CreateQuery("from Invoice i where i.CustomerId = :id")
            .SetParameter("id", id);
    }
}
```

FILE: InvoiceGetByCustomerId.hql | HqlQuery
```
from Invoice i where i.CustomerId = :id
```

FILE: MediaTypeGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class MediaTypeGetAllQuery
{
    public static IQuery MediaTypeGetAll(ISession session)
    {
        return session.CreateQuery("from MediaType m");
    }
}
```

FILE: MediaTypeGetAll.hql | HqlQuery
```
from MediaType m
```

FILE: MediaTypeGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class MediaTypeGetByIdQuery
{
    public static IQuery MediaTypeGetById(ISession session, int id)
    {
        return session.CreateQuery("from MediaType m where m.Id = :id")
            .SetParameter("id", id);
    }
}
```

FILE: MediaTypeGetById.hql | HqlQuery
```
from MediaType m where m.Id = :id
```

FILE: PlaylistGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistGetAllQuery
{
    public static IQuery PlaylistGetAll(ISession session)
    {
        return session.CreateQuery("from Playlist p");
    }
}
```

FILE: PlaylistGetAll.hql | HqlQuery
```
from Playlist p
```

FILE: PlaylistGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistGetByIdQuery
{
    public static IQuery PlaylistGetById(ISession session, int id)
    {
        return session.CreateQuery("from Playlist p where p.Id = :id")
            .SetParameter("id", id);
    }
}
```

FILE: PlaylistGetById.hql | HqlQuery
```
from Playlist p where p.Id = :id
```

FILE: PlaylistGetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistGetByTrackIdQuery
{
    public static IQuery PlaylistGetByTrackId(ISession session, int id)
    {
        return session.CreateQuery("from Playlist p where exists (select pt.PlaylistId from PlaylistTrack pt where pt.PlaylistId = p.Id and pt.TrackId = :id)")
            .SetParameter("id", id);
    }
}
```

FILE: PlaylistGetByTrackId.hql | HqlQuery
```
from Playlist p where exists (select pt.PlaylistId from PlaylistTrack pt where pt.PlaylistId = p.Id and pt.TrackId = :id)
```

FILE: TrackGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetAllQuery
{
    public static IQuery TrackGetAll(ISession session)
    {
        return session.CreateQuery("from Track t");
    }
}
```

FILE: TrackGetAll.hql | HqlQuery
```
from Track t
```

FILE: TrackGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByIdQuery
{
    public static IQuery TrackGetById(ISession session, int id)
    {
        return session.CreateQuery("from Track t where t.Id = :id")
            .SetParameter("id", id);
    }
}
```

FILE: TrackGetById.hql | HqlQuery
```
from Track t where t.Id = :id
```

FILE: TrackGetByAlbumId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByAlbumIdQuery
{
    public static IQuery TrackGetByAlbumId(ISession session, int id)
    {
        return session.CreateQuery("from Track t where t.AlbumId = :id")
            .SetParameter("id", id);
    }
}
```

FILE: TrackGetByAlbumId.hql | HqlQuery
```
from Track t where t.AlbumId = :id
```

FILE: TrackGetByGenreId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByGenreIdQuery
{
    public static IQuery TrackGetByGenreId(ISession session, int id)
    {
        return session.CreateQuery("from Track t where t.GenreId = :id")
            .SetParameter("id", id);
    }
}
```

FILE: TrackGetByGenreId.hql | HqlQuery
```
from Track t where t.GenreId = :id
```

FILE: TrackGetByMediaTypeId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByMediaTypeIdQuery
{
    public static IQuery TrackGetByMediaTypeId(ISession session, int id)
    {
        return session.CreateQuery("from Track t where t.MediaTypeId = :id")
            .SetParameter("id", id);
    }
}
```

FILE: TrackGetByMediaTypeId.hql | HqlQuery
```
from Track t where t.MediaTypeId = :id
```

FILE: TrackGetByPlaylistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByPlaylistIdQuery
{
    public static IQuery TrackGetByPlaylistId(ISession session, int id)
    {
        return session.CreateQuery("from Track t where exists (select pt.TrackId from PlaylistTrack pt where pt.TrackId = t.Id and pt.PlaylistId = :id)")
            .SetParameter("id", id);
    }
}
```

FILE: TrackGetByPlaylistId.hql | HqlQuery
```
from Track t where exists (select pt.TrackId from PlaylistTrack pt where pt.TrackId = t.Id and pt.PlaylistId = :id)
```

FILE: TrackGetByArtistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByArtistIdQuery
{
    // As in the source query, the parameter id is not used: the artist is the literal 5.
    public static IQuery TrackGetByArtistId(ISession session, int id)
    {
        return session.CreateQuery("from Track t where exists (select a.Id from Album a where a.Id = t.AlbumId and a.ArtistId = 5)");
    }
}
```

FILE: TrackGetByArtistId.hql | HqlQuery
```
from Track t where exists (select a.Id from Album a where a.Id = t.AlbumId and a.ArtistId = 5)
```

FILE: TrackGetByInvoiceId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByInvoiceIdQuery
{
    public static IQuery TrackGetByInvoiceId(ISession session, int id)
    {
        return session.CreateQuery("from Track t where exists (select il.Id from InvoiceLine il where il.TrackId = t.Id and il.InvoiceId = :id)")
            .SetParameter("id", id);
    }
}
```

FILE: TrackGetByInvoiceId.hql | HqlQuery
```
from Track t where exists (select il.Id from InvoiceLine il where il.TrackId = t.Id and il.InvoiceId = :id)
```

REPORT:

```json
{
  "model": "Claude (Anthropic), model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity namespace is Chinook.Domain.Entities, taken from the input; the mapping root carries namespace=\"Chinook.Domain.Entities\" and no assembly attribute. Query files use the same namespace.",
    "The IConvertModel interface, the Convert/ConvertAsync methods, the ApiModel types and the ChinookContext/DbContext/repository classes are not translated: they are not data access mapping, and the ApiModels are not part of the input. The ChinookContext fluent mapping is expressed in the hbm.xml (table names, lengths, nullability, numeric(10,2), datetime). Index and constraint names are not mapped because the tables already exist.",
    "Every repository method becomes one query. Because the repositories share method names, each query method is named <Entity><EFMethodName> (e.g. AlbumGetAll, TrackGetByPlaylistId) with class <MethodName>Query. Parameters keep their source names; the HQL parameter is :id throughout.",
    "FindAsync(id) (GetById, GetReportsTo) is translated as an HQL query by primary key, so it returns the same row or no row. Album.GetById takes int? id and sets the parameter with an explicit Int32 type so a null is accepted (a null matches no row, as Find(null) returns null).",
    "AsNoTrackingWithIdentityResolution has no counterpart in a returned IQuery; tracking is left to the caller's session.",
    "GetByEmployeeId (Invoice) and GetByArtistId (Track) keep the literal 5 of the source and do not use their id parameter; the parameter is accepted by the method but not set on the query, since setting an absent named parameter would throw.",
    "Foreign key columns are mapped both as plain properties and as many-to-one associations with insert/update=false; collections are inverse sets keyed on the foreign key column. All entity ids use the assigned generator, since the translation only reads.",
    "PlaylistTrack uses a composite-id of key-property PlaylistId and TrackId, and the class overrides Equals/GetHashCode as NHibernate requires. HQL refers to the key properties directly (pt.PlaylistId, pt.TrackId).",
    "Non-nullable reference properties and navigations are initialised with null! to satisfy nullable reference types; nullable columns use string? / int? / DateTime?. Collections are initialised with HashSet in the constructor and mapped as <set>.",
    "Navigation to a nullable FK (Track.Album, Genre, MediaType, Customer.SupportRep, Employee.ReportsToNavigation) is a lazy many-to-one; the many-to-one is not given not-null.",
    "No tool, search, file or additional context was used; no memory, custom instructions or project were supplied."
  ]
}
```