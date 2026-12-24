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

FILE: ChinookContext.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Chinook.Domain.Entities">

  <class name="Album" table="`Album`" schema="{{schema}}">
    <id name="Id" column="`Id`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Title" column="`Title`" type="String" length="160" not-null="true" />
    <property name="ArtistId" column="`ArtistId`" type="Int32" not-null="true" />
    <many-to-one name="Artist" class="Artist" column="`ArtistId`" insert="false" update="false" />
    <set name="Tracks" inverse="true">
      <key column="`AlbumId`" />
      <one-to-many class="Track" />
    </set>
  </class>

  <class name="Artist" table="`Artist`" schema="{{schema}}">
    <id name="Id" column="`Id`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="`Name`" type="String" length="120" />
    <set name="Albums" inverse="true">
      <key column="`ArtistId`" />
      <one-to-many class="Album" />
    </set>
  </class>

  <class name="Customer" table="`Customer`" schema="{{schema}}">
    <id name="Id" column="`Id`" type="Int32">
      <generator class="assigned" />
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
      <generator class="assigned" />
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
      <generator class="assigned" />
    </id>
    <property name="Name" column="`Name`" type="String" length="120" />
    <set name="Tracks" inverse="true">
      <key column="`GenreId`" />
      <one-to-many class="Track" />
    </set>
  </class>

  <class name="Invoice" table="`Invoice`" schema="{{schema}}">
    <id name="Id" column="`Id`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="CustomerId" column="`CustomerId`" type="Int32" not-null="true" />
    <property name="InvoiceDate" column="`InvoiceDate`" type="DateTime" not-null="true" />
    <property name="BillingAddress" column="`BillingAddress`" type="String" length="70" />
    <property name="BillingCity" column="`BillingCity`" type="String" length="40" />
    <property name="BillingState" column="`BillingState`" type="String" length="40" />
    <property name="BillingCountry" column="`BillingCountry`" type="String" length="40" />
    <property name="BillingPostalCode" column="`BillingPostalCode`" type="String" length="10" />
    <property name="Total" column="`Total`" type="Decimal" precision="10" scale="2" not-null="true" />
    <many-to-one name="Customer" class="Customer" column="`CustomerId`" insert="false" update="false" />
    <set name="InvoiceLines" inverse="true">
      <key column="`InvoiceId`" />
      <one-to-many class="InvoiceLine" />
    </set>
  </class>

  <class name="InvoiceLine" table="`InvoiceLine`" schema="{{schema}}">
    <id name="Id" column="`Id`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="InvoiceId" column="`InvoiceId`" type="Int32" not-null="true" />
    <property name="TrackId" column="`TrackId`" type="Int32" not-null="true" />
    <property name="UnitPrice" column="`UnitPrice`" type="Decimal" precision="10" scale="2" not-null="true" />
    <property name="Quantity" column="`Quantity`" type="Int32" not-null="true" />
    <many-to-one name="Invoice" class="Invoice" column="`InvoiceId`" insert="false" update="false" />
    <many-to-one name="Track" class="Track" column="`TrackId`" insert="false" update="false" />
  </class>

  <class name="MediaType" table="`MediaType`" schema="{{schema}}">
    <id name="Id" column="`Id`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="`Name`" type="String" length="120" />
    <set name="Tracks" inverse="true">
      <key column="`MediaTypeId`" />
      <one-to-many class="Track" />
    </set>
  </class>

  <class name="Playlist" table="`Playlist`" schema="{{schema}}">
    <id name="Id" column="`Id`" type="Int32">
      <generator class="assigned" />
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
    <many-to-one name="Playlist" class="Playlist" column="`PlaylistId`" insert="false" update="false" />
    <many-to-one name="Track" class="Track" column="`TrackId`" insert="false" update="false" />
  </class>

  <class name="Track" table="`Track`" schema="{{schema}}">
    <id name="Id" column="`Id`" type="Int32">
      <generator class="assigned" />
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
    <many-to-one name="MediaType" class="MediaType" column="`MediaTypeId`" insert="false" update="false" />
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
        return session
            .CreateQuery("select a from Album a")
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
        return session
            .CreateQuery("select a from Album a where a.Id = :id")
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
        return session
            .CreateQuery("select a from Album a where a.ArtistId = :id")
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
        return session
            .CreateQuery("select a from Artist a")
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
        return session
            .CreateQuery("select a from Artist a where a.Id = :id")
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
        return session
            .CreateQuery("select c from Customer c")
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
        return session
            .CreateQuery("select c from Customer c where c.Id = :id")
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
        return session
            .CreateQuery("select a from Customer a where a.SupportRepId = :id")
            .SetInt32("id", id)
            .SetReadOnly(true);
    }
}
```

FILE: CustomerRepository_GetBySupportRepId.hql | HqlQuery
```hql
select a from Customer a where a.SupportRepId = :id
```

FILE: EmployeeRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        return session
            .CreateQuery("select e from Employee e")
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
        return session
            .CreateQuery("select e from Employee e where e.Id = :id")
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
        return session
            .CreateQuery("select e from Employee e where e.Id = :id")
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
        return session
            .CreateQuery("select e from Employee e where e.ReportsTo = :id")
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
        return session
            .CreateQuery("select g from Genre g")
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
        return session
            .CreateQuery("select g from Genre g where g.Id = :id")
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
        return session
            .CreateQuery("select l from InvoiceLine l")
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
        return session
            .CreateQuery("select l from InvoiceLine l where l.Id = :id")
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
        return session
            .CreateQuery("select a from InvoiceLine a where a.InvoiceId = :id")
            .SetInt32("id", id)
            .SetReadOnly(true);
    }
}
```

FILE: InvoiceLineRepository_GetByInvoiceId.hql | HqlQuery
```hql
select a from InvoiceLine a where a.InvoiceId = :id
```

FILE: InvoiceLineRepository_GetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepository_GetByTrackId
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        return session
            .CreateQuery("select a from InvoiceLine a where a.TrackId = :id")
            .SetInt32("id", id)
            .SetReadOnly(true);
    }
}
```

FILE: InvoiceLineRepository_GetByTrackId.hql | HqlQuery
```hql
select a from InvoiceLine a where a.TrackId = :id
```

FILE: InvoiceRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        return session
            .CreateQuery("select i from Invoice i")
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
        return session
            .CreateQuery("select i from Invoice i where i.Id = :id")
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
    // The source query ignores its parameter "id" and filters on the constant 5; the translation does the same.
    public static IQuery GetByEmployeeId(ISession session, int id)
    {
        return session
            .CreateQuery("select i from Invoice i where exists (select c.Id from Customer c where c.Id = i.CustomerId and c.SupportRepId = 5)")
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
        return session
            .CreateQuery("select i from Invoice i where i.CustomerId = :id")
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
        return session
            .CreateQuery("select m from MediaType m")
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
        return session
            .CreateQuery("select m from MediaType m where m.Id = :id")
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
        return session
            .CreateQuery("select c from Playlist c")
            .SetReadOnly(true);
    }
}
```

FILE: PlaylistRepository_GetAll.hql | HqlQuery
```hql
select c from Playlist c
```

FILE: PlaylistRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistRepository_GetById
{
    public static IQuery GetById(ISession session, int id)
    {
        return session
            .CreateQuery("select c from Playlist c where c.Id = :id")
            .SetInt32("id", id);
    }
}
```

FILE: PlaylistRepository_GetById.hql | HqlQuery
```hql
select c from Playlist c where c.Id = :id
```

FILE: PlaylistRepository_GetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistRepository_GetByTrackId
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        return session
            .CreateQuery("select c from Playlist c where exists (select o.PlaylistId from PlaylistTrack o where o.PlaylistId = c.Id and o.TrackId = :id)")
            .SetInt32("id", id)
            .SetReadOnly(true);
    }
}
```

FILE: PlaylistRepository_GetByTrackId.hql | HqlQuery
```hql
select c from Playlist c where exists (select o.PlaylistId from PlaylistTrack o where o.PlaylistId = c.Id and o.TrackId = :id)
```

FILE: TrackRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        return session
            .CreateQuery("select t from Track t")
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
        return session
            .CreateQuery("select t from Track t where t.Id = :id")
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
        return session
            .CreateQuery("select a from Track a where a.AlbumId = :id")
            .SetInt32("id", id)
            .SetReadOnly(true);
    }
}
```

FILE: TrackRepository_GetByAlbumId.hql | HqlQuery
```hql
select a from Track a where a.AlbumId = :id
```

FILE: TrackRepository_GetByGenreId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByGenreId
{
    public static IQuery GetByGenreId(ISession session, int id)
    {
        return session
            .CreateQuery("select a from Track a where a.GenreId = :id")
            .SetInt32("id", id)
            .SetReadOnly(true);
    }
}
```

FILE: TrackRepository_GetByGenreId.hql | HqlQuery
```hql
select a from Track a where a.GenreId = :id
```

FILE: TrackRepository_GetByMediaTypeId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByMediaTypeId
{
    public static IQuery GetByMediaTypeId(ISession session, int id)
    {
        return session
            .CreateQuery("select a from Track a where a.MediaTypeId = :id")
            .SetInt32("id", id)
            .SetReadOnly(true);
    }
}
```

FILE: TrackRepository_GetByMediaTypeId.hql | HqlQuery
```hql
select a from Track a where a.MediaTypeId = :id
```

FILE: TrackRepository_GetByPlaylistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByPlaylistId
{
    public static IQuery GetByPlaylistId(ISession session, int id)
    {
        return session
            .CreateQuery("select t from Track t where exists (select p.TrackId from PlaylistTrack p where p.TrackId = t.Id and p.PlaylistId = :id)")
            .SetInt32("id", id)
            .SetReadOnly(true);
    }
}
```

FILE: TrackRepository_GetByPlaylistId.hql | HqlQuery
```hql
select t from Track t where exists (select p.TrackId from PlaylistTrack p where p.TrackId = t.Id and p.PlaylistId = :id)
```

FILE: TrackRepository_GetByArtistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByArtistId
{
    // The source query ignores its parameter "id" and filters on the constant 5; the translation does the same.
    public static IQuery GetByArtistId(ISession session, int id)
    {
        return session
            .CreateQuery("select t from Track t where exists (select a.Id from Album a where a.Id = t.AlbumId and a.ArtistId = 5)")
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
        return session
            .CreateQuery("select c from Track c where exists (select o.Id from InvoiceLine o where o.TrackId = c.Id and o.InvoiceId = :id)")
            .SetInt32("id", id)
            .SetReadOnly(true);
    }
}
```

FILE: TrackRepository_GetByInvoiceId.hql | HqlQuery
```hql
select c from Track c where exists (select o.Id from InvoiceLine o where o.TrackId = c.Id and o.InvoiceId = :id)
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "Interface-supplied system reminder containing the user's email address - ignored, not used and not reproduced.",
    "Interface-supplied environment description (primary working directory, platform, shell, OS version, current date, guidance on handling downloaded files) - ignored, not used.",
    "Interface-supplied identity statement (Claude agent on Anthropic's Claude Agent SDK, model name and ID) - used only to fill the 'model' field of this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of NHibernate 5.x only.",
    "The method names GetAll, GetById and GetByArtistId (among others) occur in several repositories, and one assembly cannot hold two classes or files of the same name. Each query therefore has a static class and files named <Repository>_<Method> (for example AlbumRepository_GetAll.cs and .hql), while the method keeps the source name (GetAll, GetById, ...) and the source parameter name (id).",
    "The entity classes keep the input namespace Chinook.Domain.Entities, and the query classes live in the same namespace.",
    "The IConvertModel interface, the Convert/ConvertAsync methods and the [Key] attribute are dropped: the ApiModel and converter types are not part of the input, and entity classes must carry no attributes. The HashSet constructors are replaced by equivalent property initializers.",
    "ChinookContext.cs is translated into the single mapping document ChinookContext.hbm.xml. Index names and foreign-key constraint names of the EF model are not carried over, because the translation creates no schema objects.",
    "Each foreign-key column is mapped twice, as in the EF model: once as the scalar property (for example ArtistId) and once as a many-to-one with insert=\"false\" update=\"false\" (for example Artist). The inverse collections are mapped as inverse <set> with one-to-many. All associations are lazy, the NHibernate default, matching the absence of Include in the source.",
    "PlaylistTrack is mapped with an embedded composite-id (key-property PlaylistId and TrackId). Equals and GetHashCode are added to the class because NHibernate expects them for composite identifiers.",
    "All identifiers use generator \"assigned\", because the given tables have no IDENTITY columns.",
    "Table and column names are quoted with backticks (emitted as [..] by the dialect). The schema is written unquoted as schema=\"{{schema}}\" on every class, assuming the real schema name is a regular T-SQL identifier.",
    "FindAsync(id) (GetById, GetReportsTo) is translated as an HQL query by primary key that returns zero or one row. A tracker lookup has no counterpart, since each query runs in its own session.",
    "AlbumRepository.GetById keeps its int? parameter. With null, the translated query returns no row, whereas EF Core's FindAsync would throw for a null key value.",
    "InvoiceRepository.GetByEmployeeId and TrackRepository.GetByArtistId ignore their parameter id in the source and filter on the constant 5. The translation reproduces this: the parameter is accepted but not bound, and the HQL contains the literal 5.",
    "Queries using AsNoTrackingWithIdentityResolution are marked SetReadOnly(true) as the nearest NHibernate equivalent; this does not change the rows returned.",
    "No ORDER BY is added, since the source queries have none; row order is unspecified in both versions.",
    "The Any(...) predicates over navigation collections and over other DbSets are translated to correlated HQL EXISTS subqueries joined on the foreign-key properties, which return the same rows as the EXISTS SQL that EF Core generates."
  ]
}
```