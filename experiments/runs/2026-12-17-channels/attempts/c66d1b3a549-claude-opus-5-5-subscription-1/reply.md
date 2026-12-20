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
    public virtual Employee SupportRep { get; set; } = null!;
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
    public virtual Employee ReportsToNavigation { get; set; } = null!;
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Chinook.Domain.Entities" schema="{{schema}}">

  <class name="Album" table="Album" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Title" column="Title" type="String" length="160" not-null="true" />
    <property name="ArtistId" column="ArtistId" type="Int32" not-null="true" />
    <many-to-one name="Artist" class="Artist" column="ArtistId" insert="false" update="false" />
    <set name="Tracks" inverse="true">
      <key column="AlbumId" />
      <one-to-many class="Track" />
    </set>
  </class>

  <class name="Artist" table="Artist" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="120" />
    <set name="Albums" inverse="true">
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
    <set name="Invoices" inverse="true">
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
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="120" />
    <set name="Tracks" inverse="true">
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
    <set name="InvoiceLines" inverse="true">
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
    <set name="Tracks" inverse="true">
      <key column="MediaTypeId" />
      <one-to-many class="Track" />
    </set>
  </class>

  <class name="Playlist" table="Playlist" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="120" />
    <set name="PlaylistTracks" inverse="true">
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

FILE: AlbumGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumGetAllQuery
{
    public static IQuery AlbumGetAll(ISession session)
    {
        const string hql = "from Album a";
        return session.CreateQuery(hql);
    }
}
```

FILE: AlbumGetAll.hql | HqlQuery
```sql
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
        const string hql = "from Album a where a.Id = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: AlbumGetById.hql | HqlQuery
```sql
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
        const string hql = "from Album a where a.ArtistId = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: AlbumGetByArtistId.hql | HqlQuery
```sql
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
        const string hql = "from Artist a";
        return session.CreateQuery(hql);
    }
}
```

FILE: ArtistGetAll.hql | HqlQuery
```sql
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
        const string hql = "from Artist a where a.Id = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: ArtistGetById.hql | HqlQuery
```sql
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
        const string hql = "from Customer c";
        return session.CreateQuery(hql);
    }
}
```

FILE: CustomerGetAll.hql | HqlQuery
```sql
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
        const string hql = "from Customer c where c.Id = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: CustomerGetById.hql | HqlQuery
```sql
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
        const string hql = "from Customer c where c.SupportRepId = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: CustomerGetBySupportRepId.hql | HqlQuery
```sql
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
        const string hql = "from Employee e";
        return session.CreateQuery(hql);
    }
}
```

FILE: EmployeeGetAll.hql | HqlQuery
```sql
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
        const string hql = "from Employee e where e.Id = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: EmployeeGetById.hql | HqlQuery
```sql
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
        const string hql = "from Employee e where e.Id = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: EmployeeGetReportsTo.hql | HqlQuery
```sql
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
        const string hql = "from Employee e where e.ReportsTo = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: EmployeeGetDirectReports.hql | HqlQuery
```sql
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
        const string hql = "from Genre g";
        return session.CreateQuery(hql);
    }
}
```

FILE: GenreGetAll.hql | HqlQuery
```sql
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
        const string hql = "from Genre g where g.Id = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: GenreGetById.hql | HqlQuery
```sql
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
        const string hql = "from InvoiceLine il";
        return session.CreateQuery(hql);
    }
}
```

FILE: InvoiceLineGetAll.hql | HqlQuery
```sql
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
        const string hql = "from InvoiceLine il where il.Id = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: InvoiceLineGetById.hql | HqlQuery
```sql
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
        const string hql = "from InvoiceLine il where il.InvoiceId = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: InvoiceLineGetByInvoiceId.hql | HqlQuery
```sql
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
        const string hql = "from InvoiceLine il where il.TrackId = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: InvoiceLineGetByTrackId.hql | HqlQuery
```sql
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
        const string hql = "from Invoice i";
        return session.CreateQuery(hql);
    }
}
```

FILE: InvoiceGetAll.hql | HqlQuery
```sql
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
        const string hql = "from Invoice i where i.Id = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: InvoiceGetById.hql | HqlQuery
```sql
from Invoice i where i.Id = :id
```

FILE: InvoiceGetByEmployeeId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceGetByEmployeeIdQuery
{
    public static IQuery InvoiceGetByEmployeeId(ISession session, int id)
    {
        const string hql = "from Invoice i where exists (from Customer c where c.Id = i.CustomerId and c.SupportRepId = 5)";
        return session.CreateQuery(hql);
    }
}
```

FILE: InvoiceGetByEmployeeId.hql | HqlQuery
```sql
from Invoice i where exists (from Customer c where c.Id = i.CustomerId and c.SupportRepId = 5)
```

FILE: InvoiceGetByCustomerId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceGetByCustomerIdQuery
{
    public static IQuery InvoiceGetByCustomerId(ISession session, int id)
    {
        const string hql = "from Invoice i where i.CustomerId = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: InvoiceGetByCustomerId.hql | HqlQuery
```sql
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
        const string hql = "from MediaType m";
        return session.CreateQuery(hql);
    }
}
```

FILE: MediaTypeGetAll.hql | HqlQuery
```sql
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
        const string hql = "from MediaType m where m.Id = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: MediaTypeGetById.hql | HqlQuery
```sql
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
        const string hql = "from Playlist p";
        return session.CreateQuery(hql);
    }
}
```

FILE: PlaylistGetAll.hql | HqlQuery
```sql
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
        const string hql = "from Playlist p where p.Id = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: PlaylistGetById.hql | HqlQuery
```sql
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
        const string hql = "from Playlist c where exists (from PlaylistTrack o where o.PlaylistId = c.Id and o.TrackId = :id)";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: PlaylistGetByTrackId.hql | HqlQuery
```sql
from Playlist c where exists (from PlaylistTrack o where o.PlaylistId = c.Id and o.TrackId = :id)
```

FILE: TrackGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetAllQuery
{
    public static IQuery TrackGetAll(ISession session)
    {
        const string hql = "from Track t";
        return session.CreateQuery(hql);
    }
}
```

FILE: TrackGetAll.hql | HqlQuery
```sql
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
        const string hql = "from Track t where t.Id = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: TrackGetById.hql | HqlQuery
```sql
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
        const string hql = "from Track t where t.AlbumId = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: TrackGetByAlbumId.hql | HqlQuery
```sql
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
        const string hql = "from Track t where t.GenreId = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: TrackGetByGenreId.hql | HqlQuery
```sql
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
        const string hql = "from Track t where t.MediaTypeId = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: TrackGetByMediaTypeId.hql | HqlQuery
```sql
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
        const string hql = "from Track t where exists (from PlaylistTrack p where p.TrackId = t.Id and p.PlaylistId = :id)";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: TrackGetByPlaylistId.hql | HqlQuery
```sql
from Track t where exists (from PlaylistTrack p where p.TrackId = t.Id and p.PlaylistId = :id)
```

FILE: TrackGetByArtistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByArtistIdQuery
{
    public static IQuery TrackGetByArtistId(ISession session, int id)
    {
        const string hql = "from Track t where exists (from Album a where a.Id = t.AlbumId and a.ArtistId = 5)";
        return session.CreateQuery(hql);
    }
}
```

FILE: TrackGetByArtistId.hql | HqlQuery
```sql
from Track t where exists (from Album a where a.Id = t.AlbumId and a.ArtistId = 5)
```

FILE: TrackGetByInvoiceId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByInvoiceIdQuery
{
    public static IQuery TrackGetByInvoiceId(ISession session, int id)
    {
        const string hql = "from Track c where exists (from InvoiceLine o where o.TrackId = c.Id and o.InvoiceId = :id)";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: TrackGetByInvoiceId.hql | HqlQuery
```sql
from Track c where exists (from InvoiceLine o where o.TrackId = c.Id and o.InvoiceId = :id)
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder with the user's account email address. It was not used and is not repeated here.",
    "The interface attached an environment description: working directory, platform, shell, OS version, model name and date. It was not used for the translation; only the model name was taken from it for this report."
  ],
  "assumptions": [
    "The repository method names (GetAll, GetById, ...) repeat across repositories. One file and one HQL file per query must have unique names, so each query is named after its repository without the 'Repository' suffix plus the method name: AlbumRepository.GetAll becomes AlbumGetAll. The holding static class is named <MethodName>Query because C# forbids a member having the name of its enclosing class.",
    "The entity namespace Chinook.Domain.Entities is kept as a file-scoped namespace. The query files use the same namespace.",
    "The Convert/ConvertAsync methods and the IConvertModel interface are dropped from the entities. They depend on ApiModel types that are not part of the input. NHibernate's lazy proxies would also require every public member to be virtual. The [Key] attribute is dropped as required.",
    "Non-nullable reference properties are initialized with null! and collections with new HashSet<T>() to compile cleanly with nullable reference types enabled. The nullability annotations of the source are kept, for example Customer.SupportRep stays non-nullable as in the source.",
    "Each scalar foreign key property (ArtistId, CustomerId, SupportRepId, ReportsTo, AlbumId, ...) is mapped as a plain property. The many-to-one navigation on the same column is mapped with insert=\"false\" update=\"false\". Inverse navigations are mapped as inverse <set> collections over ICollection<T>.",
    "Primary keys use the 'assigned' generator because the table columns are not IDENTITY. Nothing is written by the translated code.",
    "PlaylistTrack is mapped with an embedded <composite-id> of PlaylistId and TrackId and overrides Equals/GetHashCode as NHibernate requires. HQL refers to its key properties directly (o.PlaylistId, p.TrackId).",
    "FindAsync (GetById, GetReportsTo) is translated as a query on the primary key. It returns the same row (or none). Album GetById keeps the int? parameter; a null id yields no row, as FindAsync with a null key returns null.",
    "AsNoTrackingWithIdentityResolution has no row-affecting counterpart and is not reproduced. Queries without ordering return rows in unspecified order, as in the source.",
    "InvoiceRepository.GetByEmployeeId and TrackRepository.GetByArtistId use the literal 5 as the source does. They keep the unused 'id' parameter in the method signature, but cannot set it on the query because the HQL has no such parameter.",
    "The correlated Any subqueries are written as HQL 'exists' subqueries. Playlist.GetByTrackId and Track.GetByInvoiceId are written as explicit correlated subqueries equivalent to the navigation-based Any.",
    "{{schema}} is written both on the hibernate-mapping root and on every class element. All entities are in one mapping document, Chinook.hbm.xml, without an assembly attribute."
  ]
}
```