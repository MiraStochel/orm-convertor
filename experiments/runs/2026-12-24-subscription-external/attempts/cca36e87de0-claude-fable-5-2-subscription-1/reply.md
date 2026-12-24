FILE: Album.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace Chinook.Domain.Entities;

public class Album
{
    public virtual int Id { get; set; }
    public virtual string Title { get; set; } = null!;
    public virtual int ArtistId { get; set; }

    // Not mapped: the Dapper source never populates the navigation members.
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

    // Not mapped: the Dapper source never populates the navigation members.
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

    // Not mapped: the Dapper source never populates the navigation members.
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

    // Not mapped: the Dapper source never populates the navigation members.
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

    // Not mapped: the Dapper source never populates the navigation members.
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

    // Not mapped: the Dapper source never populates the navigation members.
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

    // Not mapped: the Dapper source never populates the navigation members.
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

    // Not mapped: the Dapper source never populates the navigation members.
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

    // Not mapped: the Dapper source never populates the navigation members.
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

    // Not mapped: the Dapper source never populates the navigation members.
    public virtual Playlist Playlist { get; set; } = null!;
    public virtual Track Track { get; set; } = null!;

    // The class is its own composite identifier (PlaylistId, TrackId).
    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        return obj is PlaylistTrack other
            && other.PlaylistId == PlaylistId
            && other.TrackId == TrackId;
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

    // Not mapped: the Dapper source never populates the navigation members.
    public virtual Album? Album { get; set; }
    public virtual Genre? Genre { get; set; }
    public virtual MediaType? MediaType { get; set; }
    public virtual ICollection<InvoiceLine> InvoiceLines { get; set; } = new HashSet<InvoiceLine>();
    public virtual ICollection<PlaylistTrack> PlaylistTracks { get; set; } = new HashSet<PlaylistTrack>();
}
```

FILE: Album.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Chinook.Domain.Entities">
  <class name="Album" table="`Album`" schema="`{{schema}}`">
    <id name="Id" column="`Id`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Title" column="`Title`" type="String" length="160" not-null="true" />
    <property name="ArtistId" column="`ArtistId`" type="Int32" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: Artist.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Chinook.Domain.Entities">
  <class name="Artist" table="`Artist`" schema="`{{schema}}`">
    <id name="Id" column="`Id`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="`Name`" type="String" length="120" />
  </class>
</hibernate-mapping>
```

FILE: Customer.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Chinook.Domain.Entities">
  <class name="Customer" table="`Customer`" schema="`{{schema}}`">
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
  </class>
</hibernate-mapping>
```

FILE: Employee.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Chinook.Domain.Entities">
  <class name="Employee" table="`Employee`" schema="`{{schema}}`">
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
  </class>
</hibernate-mapping>
```

FILE: Genre.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Chinook.Domain.Entities">
  <class name="Genre" table="`Genre`" schema="`{{schema}}`">
    <id name="Id" column="`Id`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="`Name`" type="String" length="120" />
  </class>
</hibernate-mapping>
```

FILE: Invoice.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Chinook.Domain.Entities">
  <class name="Invoice" table="`Invoice`" schema="`{{schema}}`">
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
  </class>
</hibernate-mapping>
```

FILE: InvoiceLine.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Chinook.Domain.Entities">
  <class name="InvoiceLine" table="`InvoiceLine`" schema="`{{schema}}`">
    <id name="Id" column="`Id`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="InvoiceId" column="`InvoiceId`" type="Int32" not-null="true" />
    <property name="TrackId" column="`TrackId`" type="Int32" not-null="true" />
    <property name="UnitPrice" column="`UnitPrice`" type="Decimal" precision="10" scale="2" not-null="true" />
    <property name="Quantity" column="`Quantity`" type="Int32" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: MediaType.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Chinook.Domain.Entities">
  <class name="MediaType" table="`MediaType`" schema="`{{schema}}`">
    <id name="Id" column="`Id`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="`Name`" type="String" length="120" />
  </class>
</hibernate-mapping>
```

FILE: Playlist.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Chinook.Domain.Entities">
  <class name="Playlist" table="`Playlist`" schema="`{{schema}}`">
    <id name="Id" column="`Id`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="`Name`" type="String" length="120" />
  </class>
</hibernate-mapping>
```

FILE: PlaylistTrack.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Chinook.Domain.Entities">
  <class name="PlaylistTrack" table="`PlaylistTrack`" schema="`{{schema}}`">
    <composite-id>
      <key-property name="PlaylistId" column="`PlaylistId`" type="Int32" />
      <key-property name="TrackId" column="`TrackId`" type="Int32" />
    </composite-id>
  </class>
</hibernate-mapping>
```

FILE: Track.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Chinook.Domain.Entities">
  <class name="Track" table="`Track`" schema="`{{schema}}`">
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
        return session.CreateQuery(hql);
    }
}
```

FILE: AlbumRepository_GetAll.hql | HqlQuery
```text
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
```text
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
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: AlbumRepository_GetByArtistId.hql | HqlQuery
```text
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
        return session.CreateQuery(hql);
    }
}
```

FILE: ArtistRepository_GetAll.hql | HqlQuery
```text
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
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: ArtistRepository_GetById.hql | HqlQuery
```text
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
        return session.CreateQuery(hql);
    }
}
```

FILE: CustomerRepository_GetAll.hql | HqlQuery
```text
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
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: CustomerRepository_GetById.hql | HqlQuery
```text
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
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: CustomerRepository_GetBySupportRepId.hql | HqlQuery
```text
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
        return session.CreateQuery(hql);
    }
}
```

FILE: EmployeeRepository_GetAll.hql | HqlQuery
```text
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
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: EmployeeRepository_GetById.hql | HqlQuery
```text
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
        const string hql = "select e from Employee e where e.ReportsTo = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: EmployeeRepository_GetReportsTo.hql | HqlQuery
```text
select e from Employee e where e.ReportsTo = :id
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
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: EmployeeRepository_GetDirectReports.hql | HqlQuery
```text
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
        return session.CreateQuery(hql);
    }
}
```

FILE: GenreRepository_GetAll.hql | HqlQuery
```text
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
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: GenreRepository_GetById.hql | HqlQuery
```text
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
        const string hql = "select il from InvoiceLine il";
        return session.CreateQuery(hql);
    }
}
```

FILE: InvoiceLineRepository_GetAll.hql | HqlQuery
```text
select il from InvoiceLine il
```

FILE: InvoiceLineRepository_GetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepository_GetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "select il from InvoiceLine il where il.Id = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: InvoiceLineRepository_GetById.hql | HqlQuery
```text
select il from InvoiceLine il where il.Id = :id
```

FILE: InvoiceLineRepository_GetByInvoiceId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepository_GetByInvoiceId
{
    public static IQuery GetByInvoiceId(ISession session, int id)
    {
        const string hql = "select il from InvoiceLine il where il.InvoiceId = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: InvoiceLineRepository_GetByInvoiceId.hql | HqlQuery
```text
select il from InvoiceLine il where il.InvoiceId = :id
```

FILE: InvoiceLineRepository_GetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepository_GetByTrackId
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        const string hql = "select il from InvoiceLine il where il.TrackId = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: InvoiceLineRepository_GetByTrackId.hql | HqlQuery
```text
select il from InvoiceLine il where il.TrackId = :id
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
        return session.CreateQuery(hql);
    }
}
```

FILE: InvoiceRepository_GetAll.hql | HqlQuery
```text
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
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: InvoiceRepository_GetById.hql | HqlQuery
```text
select i from Invoice i where i.Id = :id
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
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: InvoiceRepository_GetByCustomerId.hql | HqlQuery
```text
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
        return session.CreateQuery(hql);
    }
}
```

FILE: MediaTypeRepository_GetAll.hql | HqlQuery
```text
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
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: MediaTypeRepository_GetById.hql | HqlQuery
```text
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
        return session.CreateQuery(hql);
    }
}
```

FILE: PlaylistRepository_GetAll.hql | HqlQuery
```text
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
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: PlaylistRepository_GetById.hql | HqlQuery
```text
select p from Playlist p where p.Id = :id
```

FILE: PlaylistRepository_GetTrackByPlaylistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistRepository_GetTrackByPlaylistId
{
    public static IQuery GetTrackByPlaylistId(ISession session, int id)
    {
        const string hql = "select t from Playlist p, PlaylistTrack pt, Track t where p.Id = pt.PlaylistId and pt.TrackId = t.Id and p.Id = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: PlaylistRepository_GetTrackByPlaylistId.hql | HqlQuery
```text
select t from Playlist p, PlaylistTrack pt, Track t where p.Id = pt.PlaylistId and pt.TrackId = t.Id and p.Id = :id
```

FILE: PlaylistRepository_GetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistRepository_GetByTrackId
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        const string hql = "select pl from Playlist pl, PlaylistTrack plt where pl.Id = plt.PlaylistId and plt.TrackId = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: PlaylistRepository_GetByTrackId.hql | HqlQuery
```text
select pl from Playlist pl, PlaylistTrack plt where pl.Id = plt.PlaylistId and plt.TrackId = :id
```

FILE: PlaylistTrackRepository_GetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackRepository_GetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "select pt from PlaylistTrack pt";
        return session.CreateQuery(hql);
    }
}
```

FILE: PlaylistTrackRepository_GetAll.hql | HqlQuery
```text
select pt from PlaylistTrack pt
```

FILE: PlaylistTrackRepository_GetByPlaylistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackRepository_GetByPlaylistId
{
    public static IQuery GetByPlaylistId(ISession session, int id)
    {
        const string hql = "select pt from PlaylistTrack pt where pt.PlaylistId = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: PlaylistTrackRepository_GetByPlaylistId.hql | HqlQuery
```text
select pt from PlaylistTrack pt where pt.PlaylistId = :id
```

FILE: PlaylistTrackRepository_GetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackRepository_GetByTrackId
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        const string hql = "select pt from PlaylistTrack pt where pt.TrackId = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: PlaylistTrackRepository_GetByTrackId.hql | HqlQuery
```text
select pt from PlaylistTrack pt where pt.TrackId = :id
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
        return session.CreateQuery(hql);
    }
}
```

FILE: TrackRepository_GetAll.hql | HqlQuery
```text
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
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: TrackRepository_GetById.hql | HqlQuery
```text
select t from Track t where t.Id = :id
```

FILE: TrackRepository_GetByInvoiceId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByInvoiceId
{
    public static IQuery GetByInvoiceId(ISession session, int id)
    {
        const string hql = "select t from Track t, InvoiceLine il where t.Id = il.TrackId and il.InvoiceId = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: TrackRepository_GetByInvoiceId.hql | HqlQuery
```text
select t from Track t, InvoiceLine il where t.Id = il.TrackId and il.InvoiceId = :id
```

FILE: TrackRepository_GetByPlaylistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByPlaylistId
{
    public static IQuery GetByPlaylistId(ISession session, int id)
    {
        const string hql = "select t from Track t, PlaylistTrack plt where t.Id = plt.TrackId and plt.PlaylistId = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: TrackRepository_GetByPlaylistId.hql | HqlQuery
```text
select t from Track t, PlaylistTrack plt where t.Id = plt.TrackId and plt.PlaylistId = :id
```

FILE: TrackRepository_GetByArtistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepository_GetByArtistId
{
    public static IQuery GetByArtistId(ISession session, int id)
    {
        // As in the source SQL, the filter is on the album's Id, not on its ArtistId.
        const string hql = "select t from Track t, Album a where t.AlbumId = a.Id and a.Id = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: TrackRepository_GetByArtistId.hql | HqlQuery
```text
select t from Track t, Album a where t.AlbumId = a.Id and a.Id = :id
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
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: TrackRepository_GetByAlbumId.hql | HqlQuery
```text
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
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: TrackRepository_GetByGenreId.hql | HqlQuery
```text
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
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: TrackRepository_GetByMediaTypeId.hql | HqlQuery
```text
select t from Track t where t.MediaTypeId = :id
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder from the interface carrying the user's e-mail address: ignored, not used and not reproduced.",
    "An environment block from the interface (working directory, platform, shell, OS version, current date): ignored, not used.",
    "The system prompt's statement of the agent and model identity: used only to fill the 'model' field of this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of NHibernate 5.x only.",
    "The entity classes keep the namespace of the input (Chinook.Domain.Entities), and the query classes are placed in the same namespace.",
    "The interface IConvertModel<,> and the methods Convert()/ConvertAsync() are dropped, because the ApiModel and converter types are not part of the input and no other package is referenced.",
    "The navigation properties (Artist, Tracks, SupportRep, Invoices and so on) are kept as public virtual members but are not mapped. Dapper never populates them, so they stay null or empty as in the source, and only the table columns are mapped.",
    "Non-nullable reference properties are initialised with null! and collections with an empty HashSet through property initialisers instead of the constructors; this only avoids nullable warnings.",
    "The tables have no IDENTITY columns, so every Id uses the generator 'assigned'. PlaylistTrack is mapped with an embedded composite-id (PlaylistId, TrackId) and overrides Equals/GetHashCode for it.",
    "Table, column and schema names are quoted with backticks in the mappings so that NHibernate emits them in brackets. The schema is written as {{schema}} inside those backticks.",
    "Several repositories use the same method names (GetAll, GetById, ...). Each query therefore lives in a static class and file named <Repository>_<Method>, for example AlbumRepository_GetAll, while the method keeps the source name, for example GetAll. The .hql file carries the same stem as its .cs file.",
    "The parameter of every query is named id, as in the source methods and anonymous objects (the SQL spells it @Id or @id). AlbumRepository.GetById keeps the type int?, and a null value yields no rows, as in the source.",
    "Queries that the source reads with QueryFirstOrDefault are translated as the SQL statement itself, without SetMaxResults(1). The caller lists the query and gets every row the source SQL returns. This only matters for EmployeeRepository.GetReportsTo, whose SQL can return several rows.",
    "The SQL joins are written as HQL theta joins between the entities with the join condition in the where clause. They return one row per joined row, duplicates included, exactly as the inner joins of the source.",
    "TrackRepository.GetByArtistId is translated as written in the source: it joins Album and filters on Album.Id, not on ArtistId.",
    "InvoiceRepository.GetByEmployeeId only throws NotImplementedException and contains no query, so nothing is produced for it.",
    "No ORDER BY is added, since the source queries have none; the order of the rows is left to the database.",
    "One hbm.xml document per entity, each with the namespace attribute and without an assembly attribute."
  ]
}
```