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
    public virtual string Title { get; set; }
    public virtual int ArtistId { get; set; }
    public virtual Artist Artist { get; set; }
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
    public virtual string FirstName { get; set; }
    public virtual string LastName { get; set; }
    public virtual string? Company { get; set; }
    public virtual string? Address { get; set; }
    public virtual string? City { get; set; }
    public virtual string? State { get; set; }
    public virtual string? Country { get; set; }
    public virtual string? PostalCode { get; set; }
    public virtual string? Phone { get; set; }
    public virtual string? Fax { get; set; }
    public virtual string Email { get; set; }
    public virtual int? SupportRepId { get; set; }
    public virtual Employee SupportRep { get; set; }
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
    public virtual string LastName { get; set; }
    public virtual string FirstName { get; set; }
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
    public virtual Employee ReportsToNavigation { get; set; }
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
    public virtual Customer Customer { get; set; }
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
    public virtual Invoice Invoice { get; set; }
    public virtual Track Track { get; set; }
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
namespace Chinook.Domain.Entities;

public class PlaylistTrack
{
    public virtual int PlaylistId { get; set; }
    public virtual int TrackId { get; set; }
    public virtual Playlist Playlist { get; set; }
    public virtual Track Track { get; set; }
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
    public virtual string Name { get; set; }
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="Chinook.Domain.Entities.Album" table="{{schema}}.Album">
    <id name="Id" column="Id" unsaved-value="0">
      <generator class="native"/>
    </id>
    <property name="Title" column="Title" type="String" length="160" not-null="true"/>
    <property name="ArtistId" column="ArtistId" type="Int32" not-null="true"/>
    <many-to-one name="Artist" class="Chinook.Domain.Entities.Artist" column="ArtistId"
                 not-null="true" insert="false" update="false"/>
    <bag name="Tracks" inverse="true" batch-size="0">
      <key column="ArtistId"/>
      <one-to-many class="Chinook.Domain.Entities.Track"/>
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.Artist" table="{{schema}}.Artist">
    <id name="Id" column="Id" unsaved-value="0">
      <generator class="native"/>
    </id>
    <property name="Name" column="Name" type="String" length="120"/>
    <bag name="Albums" inverse="true" batch-size="0">
      <key column="ArtistId"/>
      <one-to-many class="Chinook.Domain.Entities.Album"/>
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.Customer" table="{{schema}}.Customer">
    <id name="Id" column="Id" unsaved-value="0">
      <generator class="native"/>
    </id>
    <property name="FirstName" column="FirstName" type="String" length="40" not-null="true"/>
    <property name="LastName" column="LastName" type="String" length="20" not-null="true"/>
    <property name="Company" column="Company" type="String" length="80"/>
    <property name="Address" column="Address" type="String" length="70"/>
    <property name="City" column="City" type="String" length="40"/>
    <property name="State" column="State" type="String" length="40"/>
    <property name="Country" column="Country" type="String" length="40"/>
    <property name="PostalCode" column="PostalCode" type="String" length="10"/>
    <property name="Phone" column="Phone" type="String" length="24"/>
    <property name="Fax" column="Fax" type="String" length="24"/>
    <property name="Email" column="Email" type="String" length="60" not-null="true"/>
    <property name="SupportRepId" column="SupportRepId" type="Int32"/>
    <many-to-one name="SupportRep" class="Chinook.Domain.Entities.Employee" column="SupportRepId"
                 insert="false" update="false"/>
    <bag name="Invoices" inverse="true" batch-size="0">
      <key column="CustomerId"/>
      <one-to-many class="Chinook.Domain.Entities.Invoice"/>
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.Employee" table="{{schema}}.Employee">
    <id name="Id" column="Id" unsaved-value="0">
      <generator class="native"/>
    </id>
    <property name="LastName" column="LastName" type="String" length="20" not-null="true"/>
    <property name="FirstName" column="FirstName" type="String" length="20" not-null="true"/>
    <property name="Title" column="Title" type="String" length="30"/>
    <property name="ReportsTo" column="ReportsTo" type="Int32"/>
    <property name="BirthDate" column="BirthDate" type="DateTime"/>
    <property name="HireDate" column="HireDate" type="DateTime"/>
    <property name="Address" column="Address" type="String" length="70"/>
    <property name="City" column="City" type="String" length="40"/>
    <property name="State" column="State" type="String" length="40"/>
    <property name="Country" column="Country" type="String" length="40"/>
    <property name="PostalCode" column="PostalCode" type="String" length="10"/>
    <property name="Phone" column="Phone" type="String" length="24"/>
    <property name="Fax" column="Fax" type="String" length="24"/>
    <property name="Email" column="Email" type="String" length="60"/>
    <many-to-one name="ReportsToNavigation" class="Chinook.Domain.Entities.Employee" column="ReportsTo"
                 insert="false" update="false"/>
    <bag name="Customers" inverse="true" batch-size="0">
      <key column="SupportRepId"/>
      <one-to-many class="Chinook.Domain.Entities.Customer"/>
    </bag>
    <bag name="InverseReportsToNavigation" inverse="true" batch-size="0">
      <key column="ReportsTo"/>
      <one-to-many class="Chinook.Domain.Entities.Employee"/>
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.Genre" table="{{schema}}.Genre">
    <id name="Id" column="Id" unsaved-value="0">
      <generator class="native"/>
    </id>
    <property name="Name" column="Name" type="String" length="120"/>
    <bag name="Tracks" inverse="true" batch-size="0">
      <key column="GenreId"/>
      <one-to-many class="Chinook.Domain.Entities.Track"/>
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.Invoice" table="{{schema}}.Invoice">
    <id name="Id" column="Id" unsaved-value="0">
      <generator class="native"/>
    </id>
    <property name="CustomerId" column="CustomerId" type="Int32" not-null="true"/>
    <property name="InvoiceDate" column="InvoiceDate" type="DateTime" not-null="true"/>
    <property name="BillingAddress" column="BillingAddress" type="String" length="70"/>
    <property name="BillingCity" column="BillingCity" type="String" length="40"/>
    <property name="BillingState" column="BillingState" type="String" length="40"/>
    <property name="BillingCountry" column="BillingCountry" type="String" length="40"/>
    <property name="BillingPostalCode" column="BillingPostalCode" type="String" length="10"/>
    <property name="Total" column="Total" type="Decimal" precision="10" scale="2" not-null="true"/>
    <many-to-one name="Customer" class="Chinook.Domain.Entities.Customer" column="CustomerId"
                 not-null="true" insert="false" update="false"/>
    <bag name="InvoiceLines" inverse="true" batch-size="0">
      <key column="InvoiceId"/>
      <one-to-many class="Chinook.Domain.Entities.InvoiceLine"/>
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.InvoiceLine" table="{{schema}}.InvoiceLine">
    <id name="Id" column="Id" unsaved-value="0">
      <generator class="native"/>
    </id>
    <property name="InvoiceId" column="InvoiceId" type="Int32" not-null="true"/>
    <property name="TrackId" column="TrackId" type="Int32" not-null="true"/>
    <property name="UnitPrice" column="UnitPrice" type="Decimal" precision="10" scale="2" not-null="true"/>
    <property name="Quantity" column="Quantity" type="Int32" not-null="true"/>
    <many-to-one name="Invoice" class="Chinook.Domain.Entities.Invoice" column="InvoiceId"
                 not-null="true" insert="false" update="false"/>
    <many-to-one name="Track" class="Chinook.Domain.Entities.Track" column="TrackId"
                 not-null="true" insert="false" update="false"/>
  </class>

  <class name="Chinook.Domain.Entities.MediaType" table="{{schema}}.MediaType">
    <id name="Id" column="Id" unsaved-value="0">
      <generator class="native"/>
    </id>
    <property name="Name" column="Name" type="String" length="120"/>
    <bag name="Tracks" inverse="true" batch-size="0">
      <key column="MediaTypeId"/>
      <one-to-many class="Chinook.Domain.Entities.Track"/>
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.Playlist" table="{{schema}}.Playlist">
    <id name="Id" column="Id" unsaved-value="0">
      <generator class="native"/>
    </id>
    <property name="Name" column="Name" type="String" length="120"/>
    <bag name="PlaylistTracks" inverse="true" batch-size="0">
      <key column="PlaylistId"/>
      <one-to-many class="Chinook.Domain.Entities.PlaylistTrack"/>
    </bag>
  </class>

  <class name="Chinook.Domain.Entities.PlaylistTrack" table="{{schema}}.PlaylistTrack">
    <composite-id>
      <key-property name="PlaylistId" column="PlaylistId" type="Int32"/>
      <key-property name="TrackId" column="TrackId" type="Int32"/>
    </composite-id>
    <many-to-one name="Playlist" class="Chinook.Domain.Entities.Playlist" column="PlaylistId"
                 not-null="true" insert="false" update="false"/>
    <many-to-one name="Track" class="Chinook.Domain.Entities.Track" column="TrackId"
                 not-null="true" insert="false" update="false"/>
  </class>

  <class name="Chinook.Domain.Entities.Track" table="{{schema}}.Track">
    <id name="Id" column="Id" unsaved-value="0">
      <generator class="native"/>
    </id>
    <property name="Name" column="Name" type="String" length="200" not-null="true"/>
    <property name="AlbumId" column="AlbumId" type="Int32"/>
    <property name="MediaTypeId" column="MediaTypeId" type="Int32" not-null="true"/>
    <property name="GenreId" column="GenreId" type="Int32"/>
    <property name="Composer" column="Composer" type="String" length="220"/>
    <property name="Milliseconds" column="Milliseconds" type="Int32" not-null="true"/>
    <property name="Bytes" column="Bytes" type="Int32"/>
    <property name="UnitPrice" column="UnitPrice" type="Decimal" precision="10" scale="2" not-null="true"/>
    <many-to-one name="Album" class="Chinook.Domain.Entities.Album" column="AlbumId"
                 insert="false" update="false"/>
    <many-to-one name="Genre" class="Chinook.Domain.Entities.Genre" column="GenreId"
                 insert="false" update="false"/>
    <many-to-one name="MediaType" class="Chinook.Domain.Entities.MediaType" column="MediaTypeId"
                 not-null="true" insert="false" update="false"/>
    <bag name="InvoiceLines" inverse="true" batch-size="0">
      <key column="TrackId"/>
      <one-to-many class="Chinook.Domain.Entities.InvoiceLine"/>
    </bag>
    <bag name="PlaylistTracks" inverse="true" batch-size="0">
      <key column="TrackId"/>
      <one-to-many class="Chinook.Domain.Entities.PlaylistTrack"/>
    </bag>
  </class>

</hibernate-mapping>
```

FILE: AlbumRepositoryGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumRepositoryGetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "select album from Album as album";
        return session.CreateQuery(hql);
    }
}
```

FILE: AlbumRepositoryGetAll.hql | HqlQuery
```
select album from Album as album
```

FILE: AlbumRepositoryGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumRepositoryGetById
{
    public static IQuery GetById(ISession session, int? id)
    {
        const string hql = "select album from Album as album where album.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: AlbumRepositoryGetById.hql | HqlQuery
```
select album from Album as album where album.Id = :id
```

FILE: AlbumRepositoryGetByArtistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumRepositoryGetByArtistId
{
    public static IQuery GetByArtistId(ISession session, int id)
    {
        const string hql = "select album from Album as album where album.ArtistId = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: AlbumRepositoryGetByArtistId.hql | HqlQuery
```
select album from Album as album where album.ArtistId = :id
```

FILE: ArtistRepositoryGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class ArtistRepositoryGetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "select artist from Artist as artist";
        return session.CreateQuery(hql);
    }
}
```

FILE: ArtistRepositoryGetAll.hql | HqlQuery
```
select artist from Artist as artist
```

FILE: ArtistRepositoryGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class ArtistRepositoryGetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "select artist from Artist as artist where artist.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: ArtistRepositoryGetById.hql | HqlQuery
```
select artist from Artist as artist where artist.Id = :id
```

FILE: CustomerRepositoryGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerRepositoryGetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "select customer from Customer as customer";
        return session.CreateQuery(hql);
    }
}
```

FILE: CustomerRepositoryGetAll.hql | HqlQuery
```
select customer from Customer as customer
```

FILE: CustomerRepositoryGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerRepositoryGetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "select customer from Customer as customer where customer.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: CustomerRepositoryGetById.hql | HqlQuery
```
select customer from Customer as customer where customer.Id = :id
```

FILE: CustomerRepositoryGetBySupportRepId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerRepositoryGetBySupportRepId
{
    public static IQuery GetBySupportRepId(ISession session, int id)
    {
        const string hql = "select customer from Customer as customer where customer.SupportRepId = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: CustomerRepositoryGetBySupportRepId.hql | HqlQuery
```
select customer from Customer as customer where customer.SupportRepId = :id
```

FILE: EmployeeRepositoryGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "select employee from Employee as employee";
        return session.CreateQuery(hql);
    }
}
```

FILE: EmployeeRepositoryGetAll.hql | HqlQuery
```
select employee from Employee as employee
```

FILE: EmployeeRepositoryGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "select employee from Employee as employee where employee.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: EmployeeRepositoryGetById.hql | HqlQuery
```
select employee from Employee as employee where employee.Id = :id
```

FILE: EmployeeRepositoryGetReportsTo.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetReportsTo
{
    public static IQuery GetReportsTo(ISession session, int id)
    {
        const string hql = "select employee from Employee as employee where employee.ReportsTo = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: EmployeeRepositoryGetReportsTo.hql | HqlQuery
```
select employee from Employee as employee where employee.ReportsTo = :id
```

FILE: EmployeeRepositoryGetDirectReports.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeRepositoryGetDirectReports
{
    public static IQuery GetDirectReports(ISession session, int id)
    {
        const string hql = "select employee from Employee as employee where employee.ReportsTo = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: EmployeeRepositoryGetDirectReports.hql | HqlQuery
```
select employee from Employee as employee where employee.ReportsTo = :id
```

FILE: GenreRepositoryGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class GenreRepositoryGetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "select genre from Genre as genre";
        return session.CreateQuery(hql);
    }
}
```

FILE: GenreRepositoryGetAll.hql | HqlQuery
```
select genre from Genre as genre
```

FILE: GenreRepositoryGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class GenreRepositoryGetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "select genre from Genre as genre where genre.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: GenreRepositoryGetById.hql | HqlQuery
```
select genre from Genre as genre where genre.Id = :id
```

FILE: InvoiceRepositoryGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "select invoice from Invoice as invoice";
        return session.CreateQuery(hql);
    }
}
```

FILE: InvoiceRepositoryGetAll.hql | HqlQuery
```
select invoice from Invoice as invoice
```

FILE: InvoiceRepositoryGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "select invoice from Invoice as invoice where invoice.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: InvoiceRepositoryGetById.hql | HqlQuery
```
select invoice from Invoice as invoice where invoice.Id = :id
```

FILE: InvoiceRepositoryGetByCustomerId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceRepositoryGetByCustomerId
{
    public static IQuery GetByCustomerId(ISession session, int id)
    {
        const string hql = "select invoice from Invoice as invoice where invoice.CustomerId = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: InvoiceRepositoryGetByCustomerId.hql | HqlQuery
```
select invoice from Invoice as invoice where invoice.CustomerId = :id
```

FILE: InvoiceLineRepositoryGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "select invoiceLine from InvoiceLine as invoiceLine";
        return session.CreateQuery(hql);
    }
}
```

FILE: InvoiceLineRepositoryGetAll.hql | HqlQuery
```
select invoiceLine from InvoiceLine as invoiceLine
```

FILE: InvoiceLineRepositoryGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "select invoiceLine from InvoiceLine as invoiceLine where invoiceLine.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: InvoiceLineRepositoryGetById.hql | HqlQuery
```
select invoiceLine from InvoiceLine as invoiceLine where invoiceLine.Id = :id
```

FILE: InvoiceLineRepositoryGetByInvoiceId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetByInvoiceId
{
    public static IQuery GetByInvoiceId(ISession session, int id)
    {
        const string hql = "select invoiceLine from InvoiceLine as invoiceLine where invoiceLine.InvoiceId = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: InvoiceLineRepositoryGetByInvoiceId.hql | HqlQuery
```
select invoiceLine from InvoiceLine as invoiceLine where invoiceLine.InvoiceId = :id
```

FILE: InvoiceLineRepositoryGetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepositoryGetByTrackId
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        const string hql = "select invoiceLine from InvoiceLine as invoiceLine where invoiceLine.TrackId = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: InvoiceLineRepositoryGetByTrackId.hql | HqlQuery
```
select invoiceLine from InvoiceLine as invoiceLine where invoiceLine.TrackId = :id
```

FILE: MediaTypeRepositoryGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepositoryGetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "select mediaType from MediaType as mediaType";
        return session.CreateQuery(hql);
    }
}
```

FILE: MediaTypeRepositoryGetAll.hql | HqlQuery
```
select mediaType from MediaType as mediaType
```

FILE: MediaTypeRepositoryGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepositoryGetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "select mediaType from MediaType as mediaType where mediaType.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: MediaTypeRepositoryGetById.hql | HqlQuery
```
select mediaType from MediaType as mediaType where mediaType.Id = :id
```

FILE: PlaylistRepositoryGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "select playlist from Playlist as playlist";
        return session.CreateQuery(hql);
    }
}
```

FILE: PlaylistRepositoryGetAll.hql | HqlQuery
```
select playlist from Playlist as playlist
```

FILE: PlaylistRepositoryGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "select playlist from Playlist as playlist where playlist.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: PlaylistRepositoryGetById.hql | HqlQuery
```
select playlist from Playlist as playlist where playlist.Id = :id
```

FILE: PlaylistRepositoryGetTrackByPlaylistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetTrackByPlaylistId
{
    public static IQuery GetTrackByPlaylistId(ISession session, int id)
    {
        const string hql = "select track from Playlist as playlist " +
                           "inner join playlist.PlaylistTracks as playlistTrack " +
                           "inner join playlistTrack.Track as track " +
                           "where playlist.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: PlaylistRepositoryGetTrackByPlaylistId.hql | HqlQuery
```
select track from Playlist as playlist inner join playlist.PlaylistTracks as playlistTrack inner join playlistTrack.Track as track where playlist.Id = :id
```

FILE: PlaylistRepositoryGetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistRepositoryGetByTrackId
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        const string hql = "select playlist from Playlist as playlist " +
                           "inner join playlist.PlaylistTracks as playlistTrack " +
                           "inner join playlistTrack.Track as track " +
                           "where track.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: PlaylistRepositoryGetByTrackId.hql | HqlQuery
```
select playlist from Playlist as playlist inner join playlist.PlaylistTracks as playlistTrack inner join playlistTrack.Track as track where track.Id = :id
```

FILE: PlaylistTrackRepositoryGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackRepositoryGetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "select playlistTrack from PlaylistTrack as playlistTrack";
        return session.CreateQuery(hql);
    }
}
```

FILE: PlaylistTrackRepositoryGetAll.hql | HqlQuery
```
select playlistTrack from PlaylistTrack as playlistTrack
```

FILE: PlaylistTrackRepositoryGetByPlaylistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackRepositoryGetByPlaylistId
{
    public static IQuery GetByPlaylistId(ISession session, int id)
    {
        const string hql = "select playlistTrack from PlaylistTrack as playlistTrack " +
                           "where playlistTrack.PlaylistId = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: PlaylistTrackRepositoryGetByPlaylistId.hql | HqlQuery
```
select playlistTrack from PlaylistTrack as playlistTrack where playlistTrack.PlaylistId = :id
```

FILE: PlaylistTrackRepositoryGetByTrackId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackRepositoryGetByTrackId
{
    public static IQuery GetByTrackId(ISession session, int id)
    {
        const string hql = "select playlistTrack from PlaylistTrack as playlistTrack " +
                           "where playlistTrack.TrackId = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: PlaylistTrackRepositoryGetByTrackId.hql | HqlQuery
```
select playlistTrack from PlaylistTrack as playlistTrack where playlistTrack.TrackId = :id
```

FILE: TrackRepositoryGetAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetAll
{
    public static IQuery GetAll(ISession session)
    {
        const string hql = "select track from Track as track";
        return session.CreateQuery(hql);
    }
}
```

FILE: TrackRepositoryGetAll.hql | HqlQuery
```
select track from Track as track
```

FILE: TrackRepositoryGetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetById
{
    public static IQuery GetById(ISession session, int id)
    {
        const string hql = "select track from Track as track where track.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: TrackRepositoryGetById.hql | HqlQuery
```
select track from Track as track where track.Id = :id
```

FILE: TrackRepositoryGetByInvoiceId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByInvoiceId
{
    public static IQuery GetByInvoiceId(ISession session, int id)
    {
        const string hql = "select track from Track as track " +
                           "inner join track.InvoiceLines as invoiceLine " +
                           "inner join invoiceLine.Invoice as invoice " +
                           "where invoice.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: TrackRepositoryGetByInvoiceId.hql | HqlQuery
```
select track from Track as track inner join track.InvoiceLines as invoiceLine inner join invoiceLine.Invoice as invoice where invoice.Id = :id
```

FILE: TrackRepositoryGetByPlaylistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByPlaylistId
{
    public static IQuery GetByPlaylistId(ISession session, int id)
    {
        const string hql = "select track from Track as track " +
                           "inner join track.PlaylistTracks as playlistTrack " +
                           "inner join playlistTrack.Playlist as playlist " +
                           "where playlist.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: TrackRepositoryGetByPlaylistId.hql | HqlQuery
```
select track from Track as track inner join track.PlaylistTracks as playlistTrack inner join playlistTrack.Playlist as playlist where playlist.Id = :id
```

FILE: TrackRepositoryGetByArtistId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByArtistId
{
    public static IQuery GetByArtistId(ISession session, int id)
    {
        const string hql = "select track from Track as track " +
                           "inner join track.Album as album " +
                           "where album.Id = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: TrackRepositoryGetByArtistId.hql | HqlQuery
```
select track from Track as track inner join track.Album as album where album.Id = :id
```

FILE: TrackRepositoryGetByAlbumId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByAlbumId
{
    public static IQuery GetByAlbumId(ISession session, int id)
    {
        const string hql = "select track from Track as track where track.AlbumId = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: TrackRepositoryGetByAlbumId.hql | HqlQuery
```
select track from Track as track where track.AlbumId = :id
```

FILE: TrackRepositoryGetByGenreId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByGenreId
{
    public static IQuery GetByGenreId(ISession session, int id)
    {
        const string hql = "select track from Track as track where track.GenreId = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: TrackRepositoryGetByGenreId.hql | HqlQuery
```
select track from Track as track where track.GenreId = :id
```

FILE: TrackRepositoryGetByMediaTypeId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepositoryGetByMediaTypeId
{
    public static IQuery GetByMediaTypeId(ISession session, int id)
    {
        const string hql = "select track from Track as track where track.MediaTypeId = :id";
        return session.CreateQuery(hql).SetParameter("id", id);
    }
}
```

FILE: TrackRepositoryGetByMediaTypeId.hql | HqlQuery
```
select track from Track as track where track.MediaTypeId = :id
```

REPORT:

```json
{
  "model": "Claude Opus 4.5 (as deployed through this interface; model identifier not disclosed by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The Chinook.Domain.ApiModels and Chinook.Domain.Converters types (IConvertModel<T, TApi>, *ApiModel) are not part of the deliverable and are not available to the caller's build, so the Convert/ConvertAsync members and the IConvertModel base type were dropped from the entity classes; only the mapped members and their constructors' collection initialisation were kept.",
    "Query-file class names: the form allows exactly one public static class per query file, and several repository queries share the same method name (GetAll, GetById, ...), so each class is named <RepositoryName><MethodName> (e.g. AlbumRepositoryGetById) instead of the repository class name; method names and parameter names are unchanged from the input.",
    "Every input query is written as HQL (role CSharpQuery + HqlQuery) returning entities, which yields the same rows as the input's 'Select * From <table>' statements; the join-based queries are written over the mapped associations (Playlist.PlaylistTracks, Track.InvoiceLines, Track.Album, ...) so they return the same rows, including the same possible duplicate rows when a track appears on several invoice lines or playlists.",
    "'Select * From X WHERE Id = @Id' becomes 'select x from X as x where x.Id = :id'; the single HQL parameter is named :id in every query, matching the input method parameter name 'id' (the input's @Id/@id difference is only Dapper's case-insensitive matching).",
    "AlbumRepository.GetById keeps its int? parameter type; SetParameter is called with that value, so a null id binds a null parameter and returns no row, as the input would.",
    "All mappings are in a single hbm.xml document; the root element carries no assembly attribute, as required.",
    "Identifiers are mapped with <generator class=\"native\"/> and unsaved-value=\"0\" (SQL Server IDENTITY, INT columns) - the tables are not created by the translation, only read.",
    "Columns are given explicitly for every property, matching the table definitions; the foreign-key columns are mapped twice (scalar property plus many-to-one with insert/update=\"false\") exactly as the input classes do, and the one-to-many sides are inverse=\"true\".",
    "PlaylistTrack, whose primary key is the composite (PlaylistId, TrackId), is mapped with a composite-id of key-properties on the same columns that the many-to-one associations to Playlist and Track use.",
    "Explicit type/length/precision attributes on the properties mirror the DDL (NVARCHAR lengths, NUMERIC(10,2), DATETIME); no property is marked not-null="false" for nullable columns and nullable CLR types are used where the input used nullable types.",
    "The repository interfaces, DbInfo, SqlConnection plumbing, Dispose and the async/Task wrappers are not part of the requested output shape (a static method returning IQuery), so they were not translated; each method returns the open query without executing it.",
    "InvoiceRepository.GetByEmployeeId in the input only throws NotImplementedException and has no query, so nothing was translated for it."
  ]
}
```