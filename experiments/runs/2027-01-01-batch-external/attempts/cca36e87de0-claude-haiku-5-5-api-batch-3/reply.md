FILE: Album.cs | CSharpEntity
```csharp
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

FILE: Chinook.Domain.Entities.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="Chinook.Domain.Entities.Artist" schema="{{schema}}" table="Artist">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" length="120" />
    <set name="Albums" inverse="true" lazy="true">
      <key column="ArtistId" />
      <one-to-many class="Chinook.Domain.Entities.Album" />
    </set>
  </class>

  <class name="Chinook.Domain.Entities.Album" schema="{{schema}}" table="Album">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="Title" column="Title" length="160" not-null="true" />
    <property name="ArtistId" column="ArtistId" insert="false" update="false" />
    <many-to-one name="Artist" class="Chinook.Domain.Entities.Artist" column="ArtistId" not-null="true" />
    <set name="Tracks" inverse="true" lazy="true">
      <key column="AlbumId" />
      <one-to-many class="Chinook.Domain.Entities.Track" />
    </set>
  </class>

  <class name="Chinook.Domain.Entities.Customer" schema="{{schema}}" table="Customer">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="FirstName" column="FirstName" length="40" not-null="true" />
    <property name="LastName" column="LastName" length="20" not-null="true" />
    <property name="Company" column="Company" length="80" />
    <property name="Address" column="Address" length="70" />
    <property name="City" column="City" length="40" />
    <property name="State" column="State" length="40" />
    <property name="Country" column="Country" length="40" />
    <property name="PostalCode" column="PostalCode" length="10" />
    <property name="Phone" column="Phone" length="24" />
    <property name="Fax" column="Fax" length="24" />
    <property name="Email" column="Email" length="60" not-null="true" />
    <property name="SupportRepId" column="SupportRepId" insert="false" update="false" />
    <many-to-one name="SupportRep" class="Chinook.Domain.Entities.Employee" column="SupportRepId" />
    <set name="Invoices" inverse="true" lazy="true">
      <key column="CustomerId" />
      <one-to-many class="Chinook.Domain.Entities.Invoice" />
    </set>
  </class>

  <class name="Chinook.Domain.Entities.Employee" schema="{{schema}}" table="Employee">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="LastName" column="LastName" length="20" not-null="true" />
    <property name="FirstName" column="FirstName" length="20" not-null="true" />
    <property name="Title" column="Title" length="30" />
    <property name="ReportsTo" column="ReportsTo" insert="false" update="false" />
    <property name="BirthDate" column="BirthDate" />
    <property name="HireDate" column="HireDate" />
    <property name="Address" column="Address" length="70" />
    <property name="City" column="City" length="40" />
    <property name="State" column="State" length="40" />
    <property name="Country" column="Country" length="40" />
    <property name="PostalCode" column="PostalCode" length="10" />
    <property name="Phone" column="Phone" length="24" />
    <property name="Fax" column="Fax" length="24" />
    <property name="Email" column="Email" length="60" />
    <many-to-one name="ReportsToNavigation" class="Chinook.Domain.Entities.Employee" column="ReportsTo" />
    <set name="Customers" inverse="true" lazy="true">
      <key column="SupportRepId" />
      <one-to-many class="Chinook.Domain.Entities.Customer" />
    </set>
    <set name="InverseReportsToNavigation" inverse="true" lazy="true">
      <key column="ReportsTo" />
      <one-to-many class="Chinook.Domain.Entities.Employee" />
    </set>
  </class>

  <class name="Chinook.Domain.Entities.Genre" schema="{{schema}}" table="Genre">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" length="120" />
    <set name="Tracks" inverse="true" lazy="true">
      <key column="GenreId" />
      <one-to-many class="Chinook.Domain.Entities.Track" />
    </set>
  </class>

  <class name="Chinook.Domain.Entities.Invoice" schema="{{schema}}" table="Invoice">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="CustomerId" column="CustomerId" insert="false" update="false" />
    <property name="InvoiceDate" column="InvoiceDate" not-null="true" />
    <property name="BillingAddress" column="BillingAddress" length="70" />
    <property name="BillingCity" column="BillingCity" length="40" />
    <property name="BillingState" column="BillingState" length="40" />
    <property name="BillingCountry" column="BillingCountry" length="40" />
    <property name="BillingPostalCode" column="BillingPostalCode" length="10" />
    <property name="Total" column="Total" precision="10" scale="2" not-null="true" />
    <many-to-one name="Customer" class="Chinook.Domain.Entities.Customer" column="CustomerId" not-null="true" />
    <set name="InvoiceLines" inverse="true" lazy="true">
      <key column="InvoiceId" />
      <one-to-many class="Chinook.Domain.Entities.InvoiceLine" />
    </set>
  </class>

  <class name="Chinook.Domain.Entities.InvoiceLine" schema="{{schema}}" table="InvoiceLine">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="InvoiceId" column="InvoiceId" insert="false" update="false" />
    <property name="TrackId" column="TrackId" insert="false" update="false" />
    <property name="UnitPrice" column="UnitPrice" precision="10" scale="2" not-null="true" />
    <property name="Quantity" column="Quantity" not-null="true" />
    <many-to-one name="Invoice" class="Chinook.Domain.Entities.Invoice" column="InvoiceId" not-null="true" />
    <many-to-one name="Track" class="Chinook.Domain.Entities.Track" column="TrackId" not-null="true" />
  </class>

  <class name="Chinook.Domain.Entities.MediaType" schema="{{schema}}" table="MediaType">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" length="120" />
    <set name="Tracks" inverse="true" lazy="true">
      <key column="MediaTypeId" />
      <one-to-many class="Chinook.Domain.Entities.Track" />
    </set>
  </class>

  <class name="Chinook.Domain.Entities.Playlist" schema="{{schema}}" table="Playlist">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" length="120" />
    <set name="PlaylistTracks" inverse="true" lazy="true">
      <key column="PlaylistId" />
      <one-to-many class="Chinook.Domain.Entities.PlaylistTrack" />
    </set>
  </class>

  <class name="Chinook.Domain.Entities.PlaylistTrack" schema="{{schema}}" table="PlaylistTrack">
    <composite-id mapped="true">
      <key-property name="PlaylistId" column="PlaylistId" />
      <key-property name="TrackId" column="TrackId" />
    </composite-id>
    <many-to-one name="Playlist" class="Chinook.Domain.Entities.Playlist" column="PlaylistId" insert="false" update="false" />
    <many-to-one name="Track" class="Chinook.Domain.Entities.Track" column="TrackId" insert="false" update="false" />
  </class>

  <class name="Chinook.Domain.Entities.Track" schema="{{schema}}" table="Track">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" length="200" not-null="true" />
    <property name="AlbumId" column="AlbumId" insert="false" update="false" />
    <property name="MediaTypeId" column="MediaTypeId" insert="false" update="false" />
    <property name="GenreId" column="GenreId" insert="false" update="false" />
    <property name="Composer" column="Composer" length="220" />
    <property name="Milliseconds" column="Milliseconds" not-null="true" />
    <property name="Bytes" column="Bytes" />
    <property name="UnitPrice" column="UnitPrice" precision="10" scale="2" not-null="true" />
    <many-to-one name="Album" class="Chinook.Domain.Entities.Album" column="AlbumId" />
    <many-to-one name="Genre" class="Chinook.Domain.Entities.Genre" column="GenreId" />
    <many-to-one name="MediaType" class="Chinook.Domain.Entities.MediaType" column="MediaTypeId" not-null="true" />
    <set name="InvoiceLines" inverse="true" lazy="true">
      <key column="TrackId" />
      <one-to-many class="Chinook.Domain.Entities.InvoiceLine" />
    </set>
    <set name="PlaylistTracks" inverse="true" lazy="true">
      <key column="TrackId" />
      <one-to-many class="Chinook.Domain.Entities.PlaylistTrack" />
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
        const string hql = "select a from Album a";
        return session.CreateQuery(hql);
    }
}
```

FILE: AlbumGetAll.hql | HqlQuery
```text
select a from Album a
```

FILE: AlbumGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumGetByIdQuery
{
    public static IQuery AlbumGetById(ISession session, int? id)
    {
        const string hql = "select a from Album a where a.Id = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: AlbumGetById.hql | HqlQuery
```text
select a from Album a where a.Id = :id
```

FILE: AlbumGetByArtistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumGetByArtistIdQuery
{
    public static IQuery AlbumGetByArtistId(ISession session, int id)
    {
        const string hql = "select a from Album a where a.ArtistId = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: AlbumGetByArtistId.hql | HqlQuery
```text
select a from Album a where a.ArtistId = :id
```

FILE: ArtistGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class ArtistGetAllQuery
{
    public static IQuery ArtistGetAll(ISession session)
    {
        const string hql = "select a from Artist a";
        return session.CreateQuery(hql);
    }
}
```

FILE: ArtistGetAll.hql | HqlQuery
```text
select a from Artist a
```

FILE: ArtistGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class ArtistGetByIdQuery
{
    public static IQuery ArtistGetById(ISession session, int id)
    {
        const string hql = "select a from Artist a where a.Id = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: ArtistGetById.hql | HqlQuery
```text
select a from Artist a where a.Id = :id
```

FILE: CustomerGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerGetAllQuery
{
    public static IQuery CustomerGetAll(ISession session)
    {
        const string hql = "select c from Customer c";
        return session.CreateQuery(hql);
    }
}
```

FILE: CustomerGetAll.hql | HqlQuery
```text
select c from Customer c
```

FILE: CustomerGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerGetByIdQuery
{
    public static IQuery CustomerGetById(ISession session, int id)
    {
        const string hql = "select c from Customer c where c.Id = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: CustomerGetById.hql | HqlQuery
```text
select c from Customer c where c.Id = :id
```

FILE: CustomerGetBySupportRepId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerGetBySupportRepIdQuery
{
    public static IQuery CustomerGetBySupportRepId(ISession session, int id)
    {
        const string hql = "select c from Customer c where c.SupportRepId = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: CustomerGetBySupportRepId.hql | HqlQuery
```text
select c from Customer c where c.SupportRepId = :id
```

FILE: EmployeeGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeGetAllQuery
{
    public static IQuery EmployeeGetAll(ISession session)
    {
        const string hql = "select e from Employee e";
        return session.CreateQuery(hql);
    }
}
```

FILE: EmployeeGetAll.hql | HqlQuery
```text
select e from Employee e
```

FILE: EmployeeGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeGetByIdQuery
{
    public static IQuery EmployeeGetById(ISession session, int id)
    {
        const string hql = "select e from Employee e where e.Id = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: EmployeeGetById.hql | HqlQuery
```text
select e from Employee e where e.Id = :id
```

FILE: EmployeeGetReportsTo.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeGetReportsToQuery
{
    public static IQuery EmployeeGetReportsTo(ISession session, int id)
    {
        const string hql = "select e from Employee e where e.ReportsTo = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: EmployeeGetReportsTo.hql | HqlQuery
```text
select e from Employee e where e.ReportsTo = :id
```

FILE: EmployeeGetDirectReports.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeGetDirectReportsQuery
{
    public static IQuery EmployeeGetDirectReports(ISession session, int id)
    {
        const string hql = "select e from Employee e where e.ReportsTo = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: EmployeeGetDirectReports.hql | HqlQuery
```text
select e from Employee e where e.ReportsTo = :id
```

FILE: GenreGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class GenreGetAllQuery
{
    public static IQuery GenreGetAll(ISession session)
    {
        const string hql = "select g from Genre g";
        return session.CreateQuery(hql);
    }
}
```

FILE: GenreGetAll.hql | HqlQuery
```text
select g from Genre g
```

FILE: GenreGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class GenreGetByIdQuery
{
    public static IQuery GenreGetById(ISession session, int id)
    {
        const string hql = "select g from Genre g where g.Id = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: GenreGetById.hql | HqlQuery
```text
select g from Genre g where g.Id = :id
```

FILE: InvoiceLineGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetAllQuery
{
    public static IQuery InvoiceLineGetAll(ISession session)
    {
        const string hql = "select il from InvoiceLine il";
        return session.CreateQuery(hql);
    }
}
```

FILE: InvoiceLineGetAll.hql | HqlQuery
```text
select il from InvoiceLine il
```

FILE: InvoiceLineGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetByIdQuery
{
    public static IQuery InvoiceLineGetById(ISession session, int id)
    {
        const string hql = "select il from InvoiceLine il where il.Id = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: InvoiceLineGetById.hql | HqlQuery
```text
select il from InvoiceLine il where il.Id = :id
```

FILE: InvoiceLineGetByInvoiceId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetByInvoiceIdQuery
{
    public static IQuery InvoiceLineGetByInvoiceId(ISession session, int id)
    {
        const string hql = "select il from InvoiceLine il where il.InvoiceId = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: InvoiceLineGetByInvoiceId.hql | HqlQuery
```text
select il from InvoiceLine il where il.InvoiceId = :id
```

FILE: InvoiceLineGetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetByTrackIdQuery
{
    public static IQuery InvoiceLineGetByTrackId(ISession session, int id)
    {
        const string hql = "select il from InvoiceLine il where il.TrackId = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: InvoiceLineGetByTrackId.hql | HqlQuery
```text
select il from InvoiceLine il where il.TrackId = :id
```

FILE: InvoiceGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceGetAllQuery
{
    public static IQuery InvoiceGetAll(ISession session)
    {
        const string hql = "select i from Invoice i";
        return session.CreateQuery(hql);
    }
}
```

FILE: InvoiceGetAll.hql | HqlQuery
```text
select i from Invoice i
```

FILE: InvoiceGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceGetByIdQuery
{
    public static IQuery InvoiceGetById(ISession session, int id)
    {
        const string hql = "select i from Invoice i where i.Id = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: InvoiceGetById.hql | HqlQuery
```text
select i from Invoice i where i.Id = :id
```

FILE: InvoiceGetByCustomerId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceGetByCustomerIdQuery
{
    public static IQuery InvoiceGetByCustomerId(ISession session, int id)
    {
        const string hql = "select i from Invoice i where i.CustomerId = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: InvoiceGetByCustomerId.hql | HqlQuery
```text
select i from Invoice i where i.CustomerId = :id
```

FILE: MediaTypeGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class MediaTypeGetAllQuery
{
    public static IQuery MediaTypeGetAll(ISession session)
    {
        const string hql = "select m from MediaType m";
        return session.CreateQuery(hql);
    }
}
```

FILE: MediaTypeGetAll.hql | HqlQuery
```text
select m from MediaType m
```

FILE: MediaTypeGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class MediaTypeGetByIdQuery
{
    public static IQuery MediaTypeGetById(ISession session, int id)
    {
        const string hql = "select m from MediaType m where m.Id = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: MediaTypeGetById.hql | HqlQuery
```text
select m from MediaType m where m.Id = :id
```

FILE: PlaylistGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistGetAllQuery
{
    public static IQuery PlaylistGetAll(ISession session)
    {
        const string hql = "select p from Playlist p";
        return session.CreateQuery(hql);
    }
}
```

FILE: PlaylistGetAll.hql | HqlQuery
```text
select p from Playlist p
```

FILE: PlaylistGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistGetByIdQuery
{
    public static IQuery PlaylistGetById(ISession session, int id)
    {
        const string hql = "select p from Playlist p where p.Id = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: PlaylistGetById.hql | HqlQuery
```text
select p from Playlist p where p.Id = :id
```

FILE: PlaylistGetTrackByPlaylistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistGetTrackByPlaylistIdQuery
{
    public static IQuery PlaylistGetTrackByPlaylistId(ISession session, int id)
    {
        const string hql = "select t from PlaylistTrack plt join plt.Track t where plt.PlaylistId = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: PlaylistGetTrackByPlaylistId.hql | HqlQuery
```text
select t from PlaylistTrack plt join plt.Track t where plt.PlaylistId = :id
```

FILE: PlaylistGetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistGetByTrackIdQuery
{
    public static IQuery PlaylistGetByTrackId(ISession session, int id)
    {
        const string hql = "select pl from PlaylistTrack plt join plt.Playlist pl where plt.TrackId = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: PlaylistGetByTrackId.hql | HqlQuery
```text
select pl from PlaylistTrack plt join plt.Playlist pl where plt.TrackId = :id
```

FILE: PlaylistTrackGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackGetAllQuery
{
    public static IQuery PlaylistTrackGetAll(ISession session)
    {
        const string hql = "select plt from PlaylistTrack plt";
        return session.CreateQuery(hql);
    }
}
```

FILE: PlaylistTrackGetAll.hql | HqlQuery
```text
select plt from PlaylistTrack plt
```

FILE: PlaylistTrackGetByPlaylistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackGetByPlaylistIdQuery
{
    public static IQuery PlaylistTrackGetByPlaylistId(ISession session, int id)
    {
        const string hql = "select plt from PlaylistTrack plt where plt.PlaylistId = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: PlaylistTrackGetByPlaylistId.hql | HqlQuery
```text
select plt from PlaylistTrack plt where plt.PlaylistId = :id
```

FILE: PlaylistTrackGetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackGetByTrackIdQuery
{
    public static IQuery PlaylistTrackGetByTrackId(ISession session, int id)
    {
        const string hql = "select plt from PlaylistTrack plt where plt.TrackId = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: PlaylistTrackGetByTrackId.hql | HqlQuery
```text
select plt from PlaylistTrack plt where plt.TrackId = :id
```

FILE: TrackGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetAllQuery
{
    public static IQuery TrackGetAll(ISession session)
    {
        const string hql = "select t from Track t";
        return session.CreateQuery(hql);
    }
}
```

FILE: TrackGetAll.hql | HqlQuery
```text
select t from Track t
```

FILE: TrackGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByIdQuery
{
    public static IQuery TrackGetById(ISession session, int id)
    {
        const string hql = "select t from Track t where t.Id = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: TrackGetById.hql | HqlQuery
```text
select t from Track t where t.Id = :id
```

FILE: TrackGetByInvoiceId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByInvoiceIdQuery
{
    public static IQuery TrackGetByInvoiceId(ISession session, int id)
    {
        const string hql = "select t from InvoiceLine il join il.Track t where il.InvoiceId = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: TrackGetByInvoiceId.hql | HqlQuery
```text
select t from InvoiceLine il join il.Track t where il.InvoiceId = :id
```

FILE: TrackGetByPlaylistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByPlaylistIdQuery
{
    public static IQuery TrackGetByPlaylistId(ISession session, int id)
    {
        const string hql = "select t from PlaylistTrack plt join plt.Track t where plt.PlaylistId = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: TrackGetByPlaylistId.hql | HqlQuery
```text
select t from PlaylistTrack plt join plt.Track t where plt.PlaylistId = :id
```

FILE: TrackGetByArtistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByArtistIdQuery
{
    public static IQuery TrackGetByArtistId(ISession session, int id)
    {
        const string hql = "select t from Track t join t.Album a where a.Id = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: TrackGetByArtistId.hql | HqlQuery
```text
select t from Track t join t.Album a where a.Id = :id
```

FILE: TrackGetByAlbumId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByAlbumIdQuery
{
    public static IQuery TrackGetByAlbumId(ISession session, int id)
    {
        const string hql = "select t from Track t where t.AlbumId = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: TrackGetByAlbumId.hql | HqlQuery
```text
select t from Track t where t.AlbumId = :id
```

FILE: TrackGetByGenreId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByGenreIdQuery
{
    public static IQuery TrackGetByGenreId(ISession session, int id)
    {
        const string hql = "select t from Track t where t.GenreId = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: TrackGetByGenreId.hql | HqlQuery
```text
select t from Track t where t.GenreId = :id
```

FILE: TrackGetByMediaTypeId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackGetByMediaTypeIdQuery
{
    public static IQuery TrackGetByMediaTypeId(ISession session, int id)
    {
        const string hql = "select t from Track t where t.MediaTypeId = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id, NHibernateUtil.Int32);
    }
}
```

FILE: TrackGetByMediaTypeId.hql | HqlQuery
```text
select t from Track t where t.MediaTypeId = :id
```

REPORT:
```json
{
  "model": "Claude, a model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity namespace kept as Chinook.Domain.Entities (file-scoped). The IConvertModel interface, the Convert and ConvertAsync methods and the ApiModel types were dropped because they depend on namespaces and types not supplied; the entities keep only the mapped state and navigation properties.",
    "Every mapped property is public virtual without attributes. Non-nullable reference properties are initialised with null! to satisfy nullable reference types; collections are initialised with HashSet in the constructors as in the input.",
    "Foreign-key scalar properties (ArtistId, SupportRepId, ReportsTo, CustomerId, InvoiceId, TrackId, AlbumId, MediaTypeId, GenreId, PlaylistId, TrackId) are mapped read-only (insert=false, update=false) and the navigation many-to-one properties on the same column are writable. Navigation properties are mapped so the entity graph of the input is kept; they are not fetched by any query.",
    "Collections are mapped as inverse sets with lazy loading; their declared type ICollection is kept, NHibernate supplies its persistent set on load.",
    "PlaylistTrack has a composite key (PlaylistId, TrackId) mapped as a mapped composite-id on the entity itself, with Equals and GetHashCode overridden on the two key properties.",
    "Ids are mapped with the assigned generator because the DDL has no identity columns; the application supplies the keys.",
    "Query method names are prefixed with the entity name (for example AlbumGetAll instead of GetAll) so that the file names MethodName.cs and MethodName.hql are unique across the repositories; each query class is named MethodNameQuery because a class cannot share the name of its method.",
    "Every query is translated to HQL (role HqlQuery) with the HQL text also written as a local constant in the C# file; no LINQ, native SQL or SqlQuery files were needed.",
    "Query methods return the unexecuted IQuery with the parameter set; the caller chooses the result shape (List for the repository methods returning lists, UniqueResult for the methods returning one entity). The Dapper QueryFirstOrDefault calls therefore correspond to the caller calling UniqueResult on the primary-key queries, and to the caller taking the first row of the Employee GetReportsTo query; the input has no ORDER BY, so which row is first is not defined there either. No TOP or SetMaxResults was added.",
    "Parameters are bound with the explicit NHibernateUtil.Int32 type so that a null int? (Album GetById) binds as SQL NULL and matches no row, as in Dapper.",
    "Album GetById takes int? as in the input. All other id parameters are int, as in the input.",
    "Track GetByArtistId keeps the input's behaviour: it joins Album and filters on Album.Id with the parameter it receives, so the parameter is an album id despite the method name.",
    "Track GetByInvoiceId keeps the SQL join semantics: a track is returned once per matching invoice line, so duplicates are possible as in the input; no distinct is applied. The same applies to the other joins, which cannot produce duplicates because of the key constraints.",
    "Playlist GetByTrackId and Playlist GetTrackByPlaylistId return full entities rather than the partially populated entities Dapper builds from the selected columns; the rows are the same.",
    "Invoice GetByEmployeeId was not translated: the input method always throws NotImplementedException and runs no query. Its translation would be a method that throws, and there is no HQL to write.",
    "Dapper's repository connections, the Dispose methods, the sync and async distinction and the DbInfo type were dropped; the session is supplied by the caller.",
    "The Invoice GetAll input uses a second connection for Query; this is not reproduced, as the query is the same.",
    "Decimal columns NUMERIC(10,2) are mapped with precision 10 and scale 2; NVARCHAR and DATETIME columns are mapped with the default NHibernate types, with lengths taken from the DDL where a length is written.",
    "Track.MediaType is kept as a nullable reference as in the input, although the column MediaTypeId is NOT NULL; the many-to-one is mapped not-null accordingly.",
    "Table names, column names and entity names are used exactly as in the DDL; all tables use the schema placeholder. No reserved-word quoting was added, as hbm2ddl.keywords is none and none of the names is a reserved word in SQL Server 2022.",
    "The mapping is written as one hbm.xml document for all entities; the root element has no assembly attribute and the class names are fully qualified."
  ]
}
```