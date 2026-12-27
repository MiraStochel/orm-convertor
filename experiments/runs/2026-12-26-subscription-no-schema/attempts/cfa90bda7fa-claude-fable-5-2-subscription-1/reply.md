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

  <class name="Album" table="`Album`" schema="{{schema}}">
    <id name="Id" column="`Id`" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Title" column="`Title`" type="String" length="160" not-null="true" />
    <property name="ArtistId" column="`ArtistId`" type="Int32" not-null="true" />
    <many-to-one name="Artist" class="Artist" column="`ArtistId`" not-null="true" insert="false" update="false" />
    <set name="Tracks" inverse="true">
      <key column="`AlbumId`" />
      <one-to-many class="Track" />
    </set>
  </class>

  <class name="Artist" table="`Artist`" schema="{{schema}}">
    <id name="Id" column="`Id`" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Name" column="`Name`" type="String" length="120" />
    <set name="Albums" inverse="true">
      <key column="`ArtistId`" />
      <one-to-many class="Album" />
    </set>
  </class>

  <class name="Customer" table="`Customer`" schema="{{schema}}">
    <id name="Id" column="`Id`" type="Int32">
      <generator class="identity" />
    </id>
    <property name="FirstName" column="`FirstName`" type="String" length="40" not-null="true" />
    <property name="LastName" column="`LastName`" type="String" length="20" not-null="true" />
    <property name="Company" column="`Company`" type="String" length="80" />
    <property name="Address" column="`Address`" type="String" length="70" />
    <property name="City" column="`City`" type="String" length="40" />
    <property name="State" column="`State`" type="String" length="40" />
    <property name="Country" column="`Country`" type="String" length="40" />
    <property name="PostalCode" column="`PostalCode`" type="String" length="10" />
    <property name="Phone" column="`Phone`" type="String" length="24" />
    <property name="Fax" column="`Fax`" type="String" length="24" />
    <property name="Email" column="`Email`" type="String" length="60" not-null="true" />
    <property name="SupportRepId" column="`SupportRepId`" type="Int32" />
    <many-to-one name="SupportRep" class="Employee" column="`SupportRepId`" insert="false" update="false" />
    <set name="Invoices" inverse="true">
      <key column="`CustomerId`" />
      <one-to-many class="Invoice" />
    </set>
  </class>

  <class name="Employee" table="`Employee`" schema="{{schema}}">
    <id name="Id" column="`Id`" type="Int32">
      <generator class="identity" />
    </id>
    <property name="LastName" column="`LastName`" type="String" length="20" not-null="true" />
    <property name="FirstName" column="`FirstName`" type="String" length="20" not-null="true" />
    <property name="Title" column="`Title`" type="String" length="30" />
    <property name="ReportsTo" column="`ReportsTo`" type="Int32" />
    <property name="BirthDate" column="`BirthDate`" type="DateTime" />
    <property name="HireDate" column="`HireDate`" type="DateTime" />
    <property name="Address" column="`Address`" type="String" length="70" />
    <property name="City" column="`City`" type="String" length="40" />
    <property name="State" column="`State`" type="String" length="40" />
    <property name="Country" column="`Country`" type="String" length="40" />
    <property name="PostalCode" column="`PostalCode`" type="String" length="10" />
    <property name="Phone" column="`Phone`" type="String" length="24" />
    <property name="Fax" column="`Fax`" type="String" length="24" />
    <property name="Email" column="`Email`" type="String" length="60" />
    <many-to-one name="ReportsToNavigation" class="Employee" column="`ReportsTo`" insert="false" update="false" />
    <set name="Customers" inverse="true">
      <key column="`SupportRepId`" />
      <one-to-many class="Customer" />
    </set>
    <set name="InverseReportsToNavigation" inverse="true">
      <key column="`ReportsTo`" />
      <one-to-many class="Employee" />
    </set>
  </class>

  <class name="Genre" table="`Genre`" schema="{{schema}}">
    <id name="Id" column="`Id`" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Name" column="`Name`" type="String" length="120" />
    <set name="Tracks" inverse="true">
      <key column="`GenreId`" />
      <one-to-many class="Track" />
    </set>
  </class>

  <class name="Invoice" table="`Invoice`" schema="{{schema}}">
    <id name="Id" column="`Id`" type="Int32">
      <generator class="identity" />
    </id>
    <property name="CustomerId" column="`CustomerId`" type="Int32" not-null="true" />
    <property name="InvoiceDate" column="`InvoiceDate`" type="DateTime" not-null="true" />
    <property name="BillingAddress" column="`BillingAddress`" type="String" length="70" />
    <property name="BillingCity" column="`BillingCity`" type="String" length="40" />
    <property name="BillingState" column="`BillingState`" type="String" length="40" />
    <property name="BillingCountry" column="`BillingCountry`" type="String" length="40" />
    <property name="BillingPostalCode" column="`BillingPostalCode`" type="String" length="10" />
    <property name="Total" column="`Total`" type="Decimal" precision="10" scale="2" not-null="true" />
    <many-to-one name="Customer" class="Customer" column="`CustomerId`" not-null="true" insert="false" update="false" />
    <set name="InvoiceLines" inverse="true">
      <key column="`InvoiceId`" />
      <one-to-many class="InvoiceLine" />
    </set>
  </class>

  <class name="InvoiceLine" table="`InvoiceLine`" schema="{{schema}}">
    <id name="Id" column="`Id`" type="Int32">
      <generator class="identity" />
    </id>
    <property name="InvoiceId" column="`InvoiceId`" type="Int32" not-null="true" />
    <property name="TrackId" column="`TrackId`" type="Int32" not-null="true" />
    <property name="UnitPrice" column="`UnitPrice`" type="Decimal" precision="10" scale="2" not-null="true" />
    <property name="Quantity" column="`Quantity`" type="Int32" not-null="true" />
    <many-to-one name="Invoice" class="Invoice" column="`InvoiceId`" not-null="true" insert="false" update="false" />
    <many-to-one name="Track" class="Track" column="`TrackId`" not-null="true" insert="false" update="false" />
  </class>

  <class name="MediaType" table="`MediaType`" schema="{{schema}}">
    <id name="Id" column="`Id`" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Name" column="`Name`" type="String" length="120" />
    <set name="Tracks" inverse="true">
      <key column="`MediaTypeId`" />
      <one-to-many class="Track" />
    </set>
  </class>

  <class name="Playlist" table="`Playlist`" schema="{{schema}}">
    <id name="Id" column="`Id`" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Name" column="`Name`" type="String" length="120" />
    <set name="PlaylistTracks" inverse="true">
      <key column="`PlaylistId`" />
      <one-to-many class="PlaylistTrack" />
    </set>
  </class>

  <class name="PlaylistTrack" table="`PlaylistTrack`" schema="{{schema}}">
    <composite-id>
      <key-property name="PlaylistId" column="`PlaylistId`" type="Int32" />
      <key-property name="TrackId" column="`TrackId`" type="Int32" />
    </composite-id>
    <many-to-one name="Playlist" class="Playlist" column="`PlaylistId`" not-null="true" insert="false" update="false" />
    <many-to-one name="Track" class="Track" column="`TrackId`" not-null="true" insert="false" update="false" />
  </class>

  <class name="Track" table="`Track`" schema="{{schema}}">
    <id name="Id" column="`Id`" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Name" column="`Name`" type="String" length="200" not-null="true" />
    <property name="AlbumId" column="`AlbumId`" type="Int32" />
    <property name="MediaTypeId" column="`MediaTypeId`" type="Int32" not-null="true" />
    <property name="GenreId" column="`GenreId`" type="Int32" />
    <property name="Composer" column="`Composer`" type="String" length="220" />
    <property name="Milliseconds" column="`Milliseconds`" type="Int32" not-null="true" />
    <property name="Bytes" column="`Bytes`" type="Int32" />
    <property name="UnitPrice" column="`UnitPrice`" type="Decimal" precision="10" scale="2" not-null="true" />
    <many-to-one name="Album" class="Album" column="`AlbumId`" insert="false" update="false" />
    <many-to-one name="Genre" class="Genre" column="`GenreId`" insert="false" update="false" />
    <many-to-one name="MediaType" class="MediaType" column="`MediaTypeId`" not-null="true" insert="false" update="false" />
    <set name="InvoiceLines" inverse="true">
      <key column="`TrackId`" />
      <one-to-many class="InvoiceLine" />
    </set>
    <set name="PlaylistTracks" inverse="true">
      <key column="`TrackId`" />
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
        const string hql = "select a from Album a";
        return session.CreateQuery(hql)
            .SetReadOnly(true);
    }
}
```

FILE: AlbumRepository_GetAll.hql | HqlQuery
```hql
select a from Album a
```

FILE: AlbumRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumRepository_GetById
{
    public static IQuery GetById(ISession session, int? id)
    {
        const string hql = "select a from Album a where a.Id = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: AlbumRepository_GetById.hql | HqlQuery
```hql
select a from Album a where a.Id = :id
```

FILE: AlbumRepository_GetByArtistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumRepository_GetByArtistId
{
    public static IQuery GetByArtistId(ISession session, int id)
    {
        const string hql = "select a from Album a where a.ArtistId = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id)
            .SetReadOnly(true);
    }
}
```

FILE: AlbumRepository_GetByArtistId.hql | HqlQuery
```hql
select a from Album a where a.ArtistId = :id
```

FILE: ArtistRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class ArtistRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "select a from Artist a";
        return session.CreateQuery(hql)
            .SetReadOnly(true);
    }
}
```

FILE: ArtistRepository_GetAll.hql | HqlQuery
```hql
select a from Artist a
```

FILE: ArtistRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class ArtistRepository_GetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "select a from Artist a where a.Id = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: ArtistRepository_GetById.hql | HqlQuery
```hql
select a from Artist a where a.Id = :id
```

FILE: CustomerRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "select c from Customer c";
        return session.CreateQuery(hql)
            .SetReadOnly(true);
    }
}
```

FILE: CustomerRepository_GetAll.hql | HqlQuery
```hql
select c from Customer c
```

FILE: CustomerRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerRepository_GetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "select c from Customer c where c.Id = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: CustomerRepository_GetById.hql | HqlQuery
```hql
select c from Customer c where c.Id = :id
```

FILE: CustomerRepository_GetBySupportRepId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerRepository_GetBySupportRepId
{
    public static IQuery GetBySupportRepId(ISession session, int id)
    {
        const string hql = "select c from Customer c where c.SupportRepId = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id)
            .SetReadOnly(true);
    }
}
```

FILE: CustomerRepository_GetBySupportRepId.hql | HqlQuery
```hql
select c from Customer c where c.SupportRepId = :id
```

FILE: EmployeeRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "select e from Employee e";
        return session.CreateQuery(hql)
            .SetReadOnly(true);
    }
}
```

FILE: EmployeeRepository_GetAll.hql | HqlQuery
```hql
select e from Employee e
```

FILE: EmployeeRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeRepository_GetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "select e from Employee e where e.Id = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: EmployeeRepository_GetById.hql | HqlQuery
```hql
select e from Employee e where e.Id = :id
```

FILE: EmployeeRepository_GetReportsTo.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeRepository_GetReportsTo
{
    public static IQuery GetReportsTo(ISession session, int id)
    {
        const string hql = "select e from Employee e where e.Id = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: EmployeeRepository_GetReportsTo.hql | HqlQuery
```hql
select e from Employee e where e.Id = :id
```

FILE: EmployeeRepository_GetDirectReports.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeRepository_GetDirectReports
{
    public static IQuery GetDirectReports(ISession session, int id)
    {
        const string hql = "select e from Employee e where e.ReportsTo = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id)
            .SetReadOnly(true);
    }
}
```

FILE: EmployeeRepository_GetDirectReports.hql | HqlQuery
```hql
select e from Employee e where e.ReportsTo = :id
```

FILE: GenreRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class GenreRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "select g from Genre g";
        return session.CreateQuery(hql)
            .SetReadOnly(true);
    }
}
```

FILE: GenreRepository_GetAll.hql | HqlQuery
```hql
select g from Genre g
```

FILE: GenreRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class GenreRepository_GetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "select g from Genre g where g.Id = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: GenreRepository_GetById.hql | HqlQuery
```hql
select g from Genre g where g.Id = :id
```

FILE: InvoiceLineRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "select l from InvoiceLine l";
        return session.CreateQuery(hql)
            .SetReadOnly(true);
    }
}
```

FILE: InvoiceLineRepository_GetAll.hql | HqlQuery
```hql
select l from InvoiceLine l
```

FILE: InvoiceLineRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepository_GetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "select l from InvoiceLine l where l.Id = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: InvoiceLineRepository_GetById.hql | HqlQuery
```hql
select l from InvoiceLine l where l.Id = :id
```

FILE: InvoiceLineRepository_GetByInvoiceId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepository_GetByInvoiceId
{
    public static IQuery GetByInvoiceId(ISession session, int id)
    {
        const string hql = "select l from InvoiceLine l where l.InvoiceId = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id)
            .SetReadOnly(true);
    }
}
```

FILE: InvoiceLineRepository_GetByInvoiceId.hql | HqlQuery
```hql
select l from InvoiceLine l where l.InvoiceId = :id
```

FILE: InvoiceLineRepository_GetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepository_GetByTrackId
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        const string hql = "select l from InvoiceLine l where l.TrackId = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id)
            .SetReadOnly(true);
    }
}
```

FILE: InvoiceLineRepository_GetByTrackId.hql | HqlQuery
```hql
select l from InvoiceLine l where l.TrackId = :id
```

FILE: InvoiceRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "select i from Invoice i";
        return session.CreateQuery(hql)
            .SetReadOnly(true);
    }
}
```

FILE: InvoiceRepository_GetAll.hql | HqlQuery
```hql
select i from Invoice i
```

FILE: InvoiceRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceRepository_GetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "select i from Invoice i where i.Id = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: InvoiceRepository_GetById.hql | HqlQuery
```hql
select i from Invoice i where i.Id = :id
```

FILE: InvoiceRepository_GetByEmployeeId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceRepository_GetByEmployeeId
{
    public static IQuery GetByEmployeeId(ISession session, int id)
    {
        // The source query ignores its parameter and filters on the constant 5; that is kept.
        const string hql = "select i from Invoice i where exists (select c.Id from Customer c where c.Id = i.CustomerId and c.SupportRepId = 5)";
        return session.CreateQuery(hql)
            .SetReadOnly(true);
    }
}
```

FILE: InvoiceRepository_GetByEmployeeId.hql | HqlQuery
```hql
select i from Invoice i where exists (select c.Id from Customer c where c.Id = i.CustomerId and c.SupportRepId = 5)
```

FILE: InvoiceRepository_GetByCustomerId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceRepository_GetByCustomerId
{
    public static IQuery GetByCustomerId(ISession session, int id)
    {
        const string hql = "select i from Invoice i where i.CustomerId = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id)
            .SetReadOnly(true);
    }
}
```

FILE: InvoiceRepository_GetByCustomerId.hql | HqlQuery
```hql
select i from Invoice i where i.CustomerId = :id
```

FILE: MediaTypeRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "select m from MediaType m";
        return session.CreateQuery(hql)
            .SetReadOnly(true);
    }
}
```

FILE: MediaTypeRepository_GetAll.hql | HqlQuery
```hql
select m from MediaType m
```

FILE: MediaTypeRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepository_GetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "select m from MediaType m where m.Id = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: MediaTypeRepository_GetById.hql | HqlQuery
```hql
select m from MediaType m where m.Id = :id
```

FILE: PlaylistRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "select p from Playlist p";
        return session.CreateQuery(hql)
            .SetReadOnly(true);
    }
}
```

FILE: PlaylistRepository_GetAll.hql | HqlQuery
```hql
select p from Playlist p
```

FILE: PlaylistRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistRepository_GetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "select p from Playlist p where p.Id = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: PlaylistRepository_GetById.hql | HqlQuery
```hql
select p from Playlist p where p.Id = :id
```

FILE: PlaylistRepository_GetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistRepository_GetByTrackId
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        const string hql = "select p from Playlist p where exists (select pt.PlaylistId from PlaylistTrack pt where pt.PlaylistId = p.Id and pt.TrackId = :id)";
        return session.CreateQuery(hql)
            .SetInt32("id", id)
            .SetReadOnly(true);
    }
}
```

FILE: PlaylistRepository_GetByTrackId.hql | HqlQuery
```hql
select p from Playlist p where exists (select pt.PlaylistId from PlaylistTrack pt where pt.PlaylistId = p.Id and pt.TrackId = :id)
```

FILE: TrackRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "select t from Track t";
        return session.CreateQuery(hql)
            .SetReadOnly(true);
    }
}
```

FILE: TrackRepository_GetAll.hql | HqlQuery
```hql
select t from Track t
```

FILE: TrackRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "select t from Track t where t.Id = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: TrackRepository_GetById.hql | HqlQuery
```hql
select t from Track t where t.Id = :id
```

FILE: TrackRepository_GetByAlbumId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByAlbumId
{
    public static IQuery GetByAlbumId(ISession session, int id)
    {
        const string hql = "select t from Track t where t.AlbumId = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id)
            .SetReadOnly(true);
    }
}
```

FILE: TrackRepository_GetByAlbumId.hql | HqlQuery
```hql
select t from Track t where t.AlbumId = :id
```

FILE: TrackRepository_GetByGenreId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByGenreId
{
    public static IQuery GetByGenreId(ISession session, int id)
    {
        const string hql = "select t from Track t where t.GenreId = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id)
            .SetReadOnly(true);
    }
}
```

FILE: TrackRepository_GetByGenreId.hql | HqlQuery
```hql
select t from Track t where t.GenreId = :id
```

FILE: TrackRepository_GetByMediaTypeId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByMediaTypeId
{
    public static IQuery GetByMediaTypeId(ISession session, int id)
    {
        const string hql = "select t from Track t where t.MediaTypeId = :id";
        return session.CreateQuery(hql)
            .SetInt32("id", id)
            .SetReadOnly(true);
    }
}
```

FILE: TrackRepository_GetByMediaTypeId.hql | HqlQuery
```hql
select t from Track t where t.MediaTypeId = :id
```

FILE: TrackRepository_GetByPlaylistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByPlaylistId
{
    public static IQuery GetByPlaylistId(ISession session, int id)
    {
        const string hql = "select t from Track t where exists (select pt.TrackId from PlaylistTrack pt where pt.TrackId = t.Id and pt.PlaylistId = :id)";
        return session.CreateQuery(hql)
            .SetInt32("id", id)
            .SetReadOnly(true);
    }
}
```

FILE: TrackRepository_GetByPlaylistId.hql | HqlQuery
```hql
select t from Track t where exists (select pt.TrackId from PlaylistTrack pt where pt.TrackId = t.Id and pt.PlaylistId = :id)
```

FILE: TrackRepository_GetByArtistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByArtistId
{
    public static IQuery GetByArtistId(ISession session, int id)
    {
        // The source query ignores its parameter and filters on the constant 5; that is kept.
        const string hql = "select t from Track t where exists (select a.Id from Album a where a.Id = t.AlbumId and a.ArtistId = 5)";
        return session.CreateQuery(hql)
            .SetReadOnly(true);
    }
}
```

FILE: TrackRepository_GetByArtistId.hql | HqlQuery
```hql
select t from Track t where exists (select a.Id from Album a where a.Id = t.AlbumId and a.ArtistId = 5)
```

FILE: TrackRepository_GetByInvoiceId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByInvoiceId
{
    public static IQuery GetByInvoiceId(ISession session, int id)
    {
        const string hql = "select t from Track t where exists (select l.Id from InvoiceLine l where l.TrackId = t.Id and l.InvoiceId = :id)";
        return session.CreateQuery(hql)
            .SetInt32("id", id)
            .SetReadOnly(true);
    }
}
```

FILE: TrackRepository_GetByInvoiceId.hql | HqlQuery
```hql
select t from Track t where exists (select l.Id from InvoiceLine l where l.TrackId = t.Id and l.InvoiceId = :id)
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder from the interface supplying the user's e-mail address; ignored and not used anywhere in the answer.",
    "A system prompt from the interface describing the agent and its environment (working directory, platform, shell, OS version, current date, model name); ignored except for the model name reported here."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of EF Core and NHibernate 5 alone.",
    "Query names repeat across repositories (GetAll, GetById, ...), so each query file and its static class are named <Repository>_<Method> (for example AlbumRepository_GetAll.cs, class AlbumRepository_GetAll, method GetAll), and the HQL file carries the same base name (AlbumRepository_GetAll.hql). Method and parameter names are those of the source.",
    "The DbContext and repository classes are not translated as classes: every repository method becomes one query file, and ChinookContext.OnModelCreating becomes the mapping document Chinook.hbm.xml.",
    "FindAsync(id) calls are translated as HQL queries filtering on the primary key, returning one row or none. AlbumRepository.GetById keeps its int? parameter; a null value yields no rows.",
    "InvoiceRepository.GetByEmployeeId and TrackRepository.GetByArtistId ignore their id parameter in the source and filter on the constant 5; this is reproduced literally, so the parameter is accepted but unused and the HQL has no parameter.",
    "AsNoTrackingWithIdentityResolution is rendered as IQuery.SetReadOnly(true); queries that replace FindAsync stay tracked.",
    "Entity classes drop the IConvertModel<,> interface and the Convert/ConvertAsync methods, because the ApiModel and converter types are not part of the input and are not data access; the [Key] attribute is dropped as entity classes must carry no attributes.",
    "Table and column names follow EF Core conventions of the given model: table names from ToTable, column names equal to property names, primary key column Id; PlaylistTrack has the composite key (PlaylistId, TrackId).",
    "Integer primary keys are assumed to be IDENTITY columns (EF Core convention for int keys), mapped with generator class identity; this does not affect the read queries.",
    "Foreign-key scalar properties (e.g. ArtistId) are mapped as plain properties and the navigation properties are mapped on the same columns as many-to-one with insert=false and update=false; collection navigations are mapped as inverse one-to-many sets. All associations are lazy (NHibernate default), so no navigation is loaded by the queries, as in the source which has no Include.",
    "Collection properties are initialised by property initialisers instead of constructors to avoid virtual calls in constructors; PlaylistTrack overrides Equals and GetHashCode because it is its own composite identifier.",
    "Nullability annotations of some navigation properties were adjusted (Customer.SupportRep and Employee.ReportsToNavigation are declared nullable because their foreign keys are nullable); non-nullable reference properties are initialised with null! to compile cleanly with nullable reference types.",
    "Table and column identifiers are written with NHibernate backtick quoting so that they are emitted as bracket-quoted identifiers like EF Core does; the schema is written unquoted as {{schema}} on every class element.",
    "The decimal columns are numeric(10,2) and the date columns are datetime as declared in the model; they are mapped with the NHibernate Decimal (precision 10, scale 2) and DateTime types.",
    "The source queries have no ORDER BY, so the row order is unspecified in both versions."
  ]
}
```