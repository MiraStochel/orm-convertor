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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Chinook.Domain.Entities">

  <class name="Album" table="{{schema}}.Album">
    <id name="Id" column="Id" unsaved-value="0">
      <generator class="identity"/>
    </id>
    <property name="Title" column="Title"/>
    <property name="ArtistId" column="ArtistId"/>
    <many-to-one name="Artist" class="Artist" column="ArtistId" insert="false" update="false"/>
    <bag name="Tracks" inverse="true" key="AlbumId">
      <one-to-many class="Track"/>
    </bag>
  </class>

  <class name="Artist" table="{{schema}}.Artist">
    <id name="Id" column="Id" unsaved-value="0">
      <generator class="identity"/>
    </id>
    <property name="Name" column="Name"/>
    <bag name="Albums" inverse="true" key="ArtistId">
      <one-to-many class="Album"/>
    </bag>
  </class>

  <class name="Customer" table="{{schema}}.Customer">
    <id name="Id" column="Id" unsaved-value="0">
      <generator class="identity"/>
    </id>
    <property name="FirstName" column="FirstName"/>
    <property name="LastName" column="LastName"/>
    <property name="Company" column="Company"/>
    <property name="Address" column="Address"/>
    <property name="City" column="City"/>
    <property name="State" column="State"/>
    <property name="Country" column="Country"/>
    <property name="PostalCode" column="PostalCode"/>
    <property name="Phone" column="Phone"/>
    <property name="Fax" column="Fax"/>
    <property name="Email" column="Email"/>
    <property name="SupportRepId" column="SupportRepId"/>
    <many-to-one name="SupportRep" class="Employee" column="SupportRepId" insert="false" update="false"/>
    <bag name="Invoices" inverse="true" key="CustomerId">
      <one-to-many class="Invoice"/>
    </bag>
  </class>

  <class name="Employee" table="{{schema}}.Employee">
    <id name="Id" column="Id" unsaved-value="0">
      <generator class="identity"/>
    </id>
    <property name="LastName" column="LastName"/>
    <property name="FirstName" column="FirstName"/>
    <property name="Title" column="Title"/>
    <property name="ReportsTo" column="ReportsTo"/>
    <property name="BirthDate" column="BirthDate"/>
    <property name="HireDate" column="HireDate"/>
    <property name="Address" column="Address"/>
    <property name="City" column="City"/>
    <property name="State" column="State"/>
    <property name="Country" column="Country"/>
    <property name="PostalCode" column="PostalCode"/>
    <property name="Phone" column="Phone"/>
    <property name="Fax" column="Fax"/>
    <property name="Email" column="Email"/>
    <many-to-one name="ReportsToNavigation" class="Employee" column="ReportsTo" insert="false" update="false"/>
    <bag name="Customers" inverse="true" key="SupportRepId">
      <one-to-many class="Customer"/>
    </bag>
    <bag name="InverseReportsToNavigation" inverse="true" key="ReportsTo">
      <one-to-many class="Employee"/>
    </bag>
  </class>

  <class name="Genre" table="{{schema}}.Genre">
    <id name="Id" column="Id" unsaved-value="0">
      <generator class="identity"/>
    </id>
    <property name="Name" column="Name"/>
    <bag name="Tracks" inverse="true" key="GenreId">
      <one-to-many class="Track"/>
    </bag>
  </class>

  <class name="Invoice" table="{{schema}}.Invoice">
    <id name="Id" column="Id" unsaved-value="0">
      <generator class="identity"/>
    </id>
    <property name="CustomerId" column="CustomerId"/>
    <property name="InvoiceDate" column="InvoiceDate"/>
    <property name="BillingAddress" column="BillingAddress"/>
    <property name="BillingCity" column="BillingCity"/>
    <property name="BillingState" column="BillingState"/>
    <property name="BillingCountry" column="BillingCountry"/>
    <property name="BillingPostalCode" column="BillingPostalCode"/>
    <property name="Total" column="Total"/>
    <many-to-one name="Customer" class="Customer" column="CustomerId" insert="false" update="false"/>
    <bag name="InvoiceLines" inverse="true" key="InvoiceId">
      <one-to-many class="InvoiceLine"/>
    </bag>
  </class>

  <class name="InvoiceLine" table="{{schema}}.InvoiceLine">
    <id name="Id" column="Id" unsaved-value="0">
      <generator class="identity"/>
    </id>
    <property name="InvoiceId" column="InvoiceId"/>
    <property name="TrackId" column="TrackId"/>
    <property name="UnitPrice" column="UnitPrice"/>
    <property name="Quantity" column="Quantity"/>
    <many-to-one name="Invoice" class="Invoice" column="InvoiceId" insert="false" update="false"/>
    <many-to-one name="Track" class="Track" column="TrackId" insert="false" update="false"/>
  </class>

  <class name="MediaType" table="{{schema}}.MediaType">
    <id name="Id" column="Id" unsaved-value="0">
      <generator class="identity"/>
    </id>
    <property name="Name" column="Name"/>
    <bag name="Tracks" inverse="true" key="MediaTypeId">
      <one-to-many class="Track"/>
    </bag>
  </class>

  <class name="Playlist" table="{{schema}}.Playlist">
    <id name="Id" column="Id" unsaved-value="0">
      <generator class="identity"/>
    </id>
    <property name="Name" column="Name"/>
    <bag name="PlaylistTracks" inverse="true" key="PlaylistId">
      <one-to-many class="PlaylistTrack"/>
    </bag>
  </class>

  <class name="PlaylistTrack" table="{{schema}}.PlaylistTrack">
    <composite-id>
      <key-property name="PlaylistId" column="PlaylistId"/>
      <key-property name="TrackId" column="TrackId"/>
    </composite-id>
    <many-to-one name="Playlist" class="Playlist" column="PlaylistId" insert="false" update="false"/>
    <many-to-one name="Track" class="Track" column="TrackId" insert="false" update="false"/>
  </class>

  <class name="Track" table="{{schema}}.Track">
    <id name="Id" column="Id" unsaved-value="0">
      <generator class="identity"/>
    </id>
    <property name="Name" column="Name"/>
    <property name="AlbumId" column="AlbumId"/>
    <property name="MediaTypeId" column="MediaTypeId"/>
    <property name="GenreId" column="GenreId"/>
    <property name="Composer" column="Composer"/>
    <property name="Milliseconds" column="Milliseconds"/>
    <property name="Bytes" column="Bytes"/>
    <property name="UnitPrice" column="UnitPrice"/>
    <many-to-one name="Album" class="Album" column="AlbumId" insert="false" update="false"/>
    <many-to-one name="Genre" class="Genre" column="GenreId" insert="false" update="false"/>
    <many-to-one name="MediaType" class="MediaType" column="MediaTypeId" insert="false" update="false"/>
    <bag name="InvoiceLines" inverse="true" key="TrackId">
      <one-to-many class="InvoiceLine"/>
    </bag>
    <bag name="PlaylistTracks" inverse="true" key="TrackId">
      <one-to-many class="PlaylistTrack"/>
    </bag>
  </class>

</hibernate-mapping>
```

FILE: AlbumRepository.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class AlbumRepository
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery(
            "select album from Chinook.Domain.Entities.Album album");
    }

    public static IQuery GetById(ISession session, int? id)
    {
        return session.CreateQuery(
            "select album from Chinook.Domain.Entities.Album album where album.Id = :id")
            .SetParameter("id", id);
    }

    public static IQuery GetByArtistId(ISession session, int id)
    {
        return session.CreateQuery(
            "select album from Chinook.Domain.Entities.Album album where album.ArtistId = :id")
            .SetParameter("id", id);
    }
}
```

FILE: AlbumRepository.GetAll.hql | HqlQuery
```
select album from Chinook.Domain.Entities.Album album
```

FILE: AlbumRepository.GetById.hql | HqlQuery
```
select album from Chinook.Domain.Entities.Album album where album.Id = :id
```

FILE: AlbumRepository.GetByArtistId.hql | HqlQuery
```
select album from Chinook.Domain.Entities.Album album where album.ArtistId = :id
```

FILE: ArtistRepository.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class ArtistRepository
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery(
            "select artist from Chinook.Domain.Entities.Artist artist");
    }

    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery(
            "select artist from Chinook.Domain.Entities.Artist artist where artist.Id = :id")
            .SetParameter("id", id);
    }
}
```

FILE: ArtistRepository.GetAll.hql | HqlQuery
```
select artist from Chinook.Domain.Entities.Artist artist
```

FILE: ArtistRepository.GetById.hql | HqlQuery
```
select artist from Chinook.Domain.Entities.Artist artist where artist.Id = :id
```

FILE: CustomerRepository.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class CustomerRepository
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery(
            "select customer from Chinook.Domain.Entities.Customer customer");
    }

    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery(
            "select customer from Chinook.Domain.Entities.Customer customer where customer.Id = :id")
            .SetParameter("id", id);
    }

    public static IQuery GetBySupportRepId(ISession session, int id)
    {
        return session.CreateQuery(
            "select customer from Chinook.Domain.Entities.Customer customer where customer.SupportRepId = :id")
            .SetParameter("id", id);
    }
}
```

FILE: CustomerRepository.GetAll.hql | HqlQuery
```
select customer from Chinook.Domain.Entities.Customer customer
```

FILE: CustomerRepository.GetById.hql | HqlQuery
```
select customer from Chinook.Domain.Entities.Customer customer where customer.Id = :id
```

FILE: CustomerRepository.GetBySupportRepId.hql | HqlQuery
```
select customer from Chinook.Domain.Entities.Customer customer where customer.SupportRepId = :id
```

FILE: EmployeeRepository.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class EmployeeRepository
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery(
            "select employee from Chinook.Domain.Entities.Employee employee");
    }

    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery(
            "select employee from Chinook.Domain.Entities.Employee employee where employee.Id = :id")
            .SetParameter("id", id);
    }

    public static IQuery GetReportsTo(ISession session, int id)
    {
        return session.CreateQuery(
            "select employee from Chinook.Domain.Entities.Employee employee where employee.ReportsTo = :id")
            .SetParameter("id", id);
    }

    public static IQuery GetDirectReports(ISession session, int id)
    {
        return session.CreateQuery(
            "select employee from Chinook.Domain.Entities.Employee employee where employee.ReportsTo = :id")
            .SetParameter("id", id);
    }
}
```

FILE: EmployeeRepository.GetAll.hql | HqlQuery
```
select employee from Chinook.Domain.Entities.Employee employee
```

FILE: EmployeeRepository.GetById.hql | HqlQuery
```
select employee from Chinook.Domain.Entities.Employee employee where employee.Id = :id
```

FILE: EmployeeRepository.GetReportsTo.hql | HqlQuery
```
select employee from Chinook.Domain.Entities.Employee employee where employee.ReportsTo = :id
```

FILE: EmployeeRepository.GetDirectReports.hql | HqlQuery
```
select employee from Chinook.Domain.Entities.Employee employee where employee.ReportsTo = :id
```

FILE: GenreRepository.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class GenreRepository
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery(
            "select genre from Chinook.Domain.Entities.Genre genre");
    }

    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery(
            "select genre from Chinook.Domain.Entities.Genre genre where genre.Id = :id")
            .SetParameter("id", id);
    }
}
```

FILE: GenreRepository.GetAll.hql | HqlQuery
```
select genre from Chinook.Domain.Entities.Genre genre
```

FILE: GenreRepository.GetById.hql | HqlQuery
```
select genre from Chinook.Domain.Entities.Genre genre where genre.Id = :id
```

FILE: InvoiceRepository.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceRepository
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery(
            "select invoice from Chinook.Domain.Entities.Invoice invoice");
    }

    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery(
            "select invoice from Chinook.Domain.Entities.Invoice invoice where invoice.Id = :id")
            .SetParameter("id", id);
    }

    public static IQuery GetByCustomerId(ISession session, int id)
    {
        return session.CreateQuery(
            "select invoice from Chinook.Domain.Entities.Invoice invoice where invoice.CustomerId = :id")
            .SetParameter("id", id);
    }
}
```

FILE: InvoiceRepository.GetAll.hql | HqlQuery
```
select invoice from Chinook.Domain.Entities.Invoice invoice
```

FILE: InvoiceRepository.GetById.hql | HqlQuery
```
select invoice from Chinook.Domain.Entities.Invoice invoice where invoice.Id = :id
```

FILE: InvoiceRepository.GetByCustomerId.hql | HqlQuery
```
select invoice from Chinook.Domain.Entities.Invoice invoice where invoice.CustomerId = :id
```

FILE: InvoiceLineRepository.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class InvoiceLineRepository
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery(
            "select invoiceLine from Chinook.Domain.Entities.InvoiceLine invoiceLine");
    }

    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery(
            "select invoiceLine from Chinook.Domain.Entities.InvoiceLine invoiceLine where invoiceLine.Id = :id")
            .SetParameter("id", id);
    }

    public static IQuery GetByInvoiceId(ISession session, int id)
    {
        return session.CreateQuery(
            "select invoiceLine from Chinook.Domain.Entities.InvoiceLine invoiceLine where invoiceLine.InvoiceId = :id")
            .SetParameter("id", id);
    }

    public static IQuery GetByTrackId(ISession session, int id)
    {
        return session.CreateQuery(
            "select invoiceLine from Chinook.Domain.Entities.InvoiceLine invoiceLine where invoiceLine.TrackId = :id")
            .SetParameter("id", id);
    }
}
```

FILE: InvoiceLineRepository.GetAll.hql | HqlQuery
```
select invoiceLine from Chinook.Domain.Entities.InvoiceLine invoiceLine
```

FILE: InvoiceLineRepository.GetById.hql | HqlQuery
```
select invoiceLine from Chinook.Domain.Entities.InvoiceLine invoiceLine where invoiceLine.Id = :id
```

FILE: InvoiceLineRepository.GetByInvoiceId.hql | HqlQuery
```
select invoiceLine from Chinook.Domain.Entities.InvoiceLine invoiceLine where invoiceLine.InvoiceId = :id
```

FILE: InvoiceLineRepository.GetByTrackId.hql | HqlQuery
```
select invoiceLine from Chinook.Domain.Entities.InvoiceLine invoiceLine where invoiceLine.TrackId = :id
```

FILE: MediaTypeRepository.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class MediaTypeRepository
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery(
            "select mediaType from Chinook.Domain.Entities.MediaType mediaType");
    }

    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery(
            "select mediaType from Chinook.Domain.Entities.MediaType mediaType where mediaType.Id = :id")
            .SetParameter("id", id);
    }
}
```

FILE: MediaTypeRepository.GetAll.hql | HqlQuery
```
select mediaType from Chinook.Domain.Entities.MediaType mediaType
```

FILE: MediaTypeRepository.GetById.hql | HqlQuery
```
select mediaType from Chinook.Domain.Entities.MediaType mediaType where mediaType.Id = :id
```

FILE: PlaylistRepository.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistRepository
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery(
            "select playlist from Chinook.Domain.Entities.Playlist playlist");
    }

    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery(
            "select playlist from Chinook.Domain.Entities.Playlist playlist where playlist.Id = :id")
            .SetParameter("id", id);
    }

    public static IQuery GetTrackByPlaylistId(ISession session, int id)
    {
        return session.CreateQuery(
            "select track from Chinook.Domain.Entities.Playlist playlist " +
            "inner join playlist.PlaylistTracks playlistTrack " +
            "inner join playlistTrack.Track track " +
            "where playlist.Id = :id")
            .SetParameter("id", id);
    }

    public static IQuery GetByTrackId(ISession session, int id)
    {
        return session.CreateQuery(
            "select playlist from Chinook.Domain.Entities.Playlist playlist " +
            "inner join playlist.PlaylistTracks playlistTrack " +
            "where playlistTrack.TrackId = :id")
            .SetParameter("id", id);
    }
}
```

FILE: PlaylistRepository.GetAll.hql | HqlQuery
```
select playlist from Chinook.Domain.Entities.Playlist playlist
```

FILE: PlaylistRepository.GetById.hql | HqlQuery
```
select playlist from Chinook.Domain.Entities.Playlist playlist where playlist.Id = :id
```

FILE: PlaylistRepository.GetTrackByPlaylistId.hql | HqlQuery
```
select track from Chinook.Domain.Entities.Playlist playlist inner join playlist.PlaylistTracks playlistTrack inner join playlistTrack.Track track where playlist.Id = :id
```

FILE: PlaylistRepository.GetByTrackId.hql | HqlQuery
```
select playlist from Chinook.Domain.Entities.Playlist playlist inner join playlist.PlaylistTracks playlistTrack where playlistTrack.TrackId = :id
```

FILE: PlaylistTrackRepository.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class PlaylistTrackRepository
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery(
            "select playlistTrack from Chinook.Domain.Entities.PlaylistTrack playlistTrack");
    }

    public static IQuery GetByPlaylistId(ISession session, int id)
    {
        return session.CreateQuery(
            "select playlistTrack from Chinook.Domain.Entities.PlaylistTrack playlistTrack where playlistTrack.PlaylistId = :id")
            .SetParameter("id", id);
    }

    public static IQuery GetByTrackId(ISession session, int id)
    {
        return session.CreateQuery(
            "select playlistTrack from Chinook.Domain.Entities.PlaylistTrack playlistTrack where playlistTrack.TrackId = :id")
            .SetParameter("id", id);
    }
}
```

FILE: PlaylistTrackRepository.GetAll.hql | HqlQuery
```
select playlistTrack from Chinook.Domain.Entities.PlaylistTrack playlistTrack
```

FILE: PlaylistTrackRepository.GetByPlaylistId.hql | HqlQuery
```
select playlistTrack from Chinook.Domain.Entities.PlaylistTrack playlistTrack where playlistTrack.PlaylistId = :id
```

FILE: PlaylistTrackRepository.GetByTrackId.hql | HqlQuery
```
select playlistTrack from Chinook.Domain.Entities.PlaylistTrack playlistTrack where playlistTrack.TrackId = :id
```

FILE: TrackRepository.cs | CSharpQuery
```csharp
using NHibernate;

namespace Chinook.Domain.Entities;

public static class TrackRepository
{
    public static IQuery GetAll(ISession session)
    {
        return session.CreateQuery(
            "select track from Chinook.Domain.Entities.Track track");
    }

    public static IQuery GetById(ISession session, int id)
    {
        return session.CreateQuery(
            "select track from Chinook.Domain.Entities.Track track where track.Id = :id")
            .SetParameter("id", id);
    }

    public static IQuery GetByInvoiceId(ISession session, int id)
    {
        return session.CreateQuery(
            "select track from Chinook.Domain.Entities.Track track " +
            "inner join track.InvoiceLines invoiceLine " +
            "inner join invoiceLine.Invoice invoice " +
            "where invoice.Id = :id")
            .SetParameter("id", id);
    }

    public static IQuery GetByPlaylistId(ISession session, int id)
    {
        return session.CreateQuery(
            "select track from Chinook.Domain.Entities.Track track " +
            "inner join track.PlaylistTracks playlistTrack " +
            "inner join playlistTrack.Playlist playlist " +
            "where playlist.Id = :id")
            .SetParameter("id", id);
    }

    public static IQuery GetByArtistId(ISession session, int id)
    {
        return session.CreateQuery(
            "select track from Chinook.Domain.Entities.Track track " +
            "inner join track.Album album " +
            "where album.Id = :id")
            .SetParameter("id", id);
    }

    public static IQuery GetByAlbumId(ISession session, int id)
    {
        return session.CreateQuery(
            "select track from Chinook.Domain.Entities.Track track where track.AlbumId = :id")
            .SetParameter("id", id);
    }

    public static IQuery GetByGenreId(ISession session, int id)
    {
        return session.CreateQuery(
            "select track from Chinook.Domain.Entities.Track track where track.GenreId = :id")
            .SetParameter("id", id);
    }

    public static IQuery GetByMediaTypeId(ISession session, int id)
    {
        return session.CreateQuery(
            "select track from Chinook.Domain.Entities.Track track where track.MediaTypeId = :id")
            .SetParameter("id", id);
    }
}
```

FILE: TrackRepository.GetAll.hql | HqlQuery
```
select track from Chinook.Domain.Entities.Track track
```

FILE: TrackRepository.GetById.hql | HqlQuery
```
select track from Chinook.Domain.Entities.Track track where track.Id = :id
```

FILE: TrackRepository.GetByInvoiceId.hql | HqlQuery
```
select track from Chinook.Domain.Entities.Track track inner join track.InvoiceLines invoiceLine inner join invoiceLine.Invoice invoice where invoice.Id = :id
```

FILE: TrackRepository.GetByPlaylistId.hql | HqlQuery
```
select track from Chinook.Domain.Entities.Track track inner join track.PlaylistTracks playlistTrack inner join playlistTrack.Playlist playlist where playlist.Id = :id
```

FILE: TrackRepository.GetByArtistId.hql | HqlQuery
```
select track from Chinook.Domain.Entities.Track track inner join track.Album album where album.Id = :id
```

FILE: TrackRepository.GetByAlbumId.hql | HqlQuery
```
select track from Chinook.Domain.Entities.Track track where track.AlbumId = :id
```

FILE: TrackRepository.GetByGenreId.hql | HqlQuery
```
select track from Chinook.Domain.Entities.Track track where track.GenreId = :id
```

FILE: TrackRepository.GetByMediaTypeId.hql | HqlQuery
```
select track from Chinook.Domain.Entities.Track track where track.MediaTypeId = :id
```

REPORT:

```json
{
  "model": "Claude (Anthropic), reported as Claude Sonnet 4.5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity classes keep only the mapped members: IConvertModel, the Convert/ConvertAsync methods and the *ApiModel types come from assemblies that are not part of the caller's build (no such package is referenced), so they were dropped. Constructors that fill the collections were kept.",
    "Every table is written with the schema placeholder: table=\"{{schema}}.<Table>\". Identifiers are not quoted anywhere, because hbm2ddl.keywords is none; none of the column/property names used (Id, Name, Title, Total, State, City, Country, Address, Phone, Fax, Email, Bytes, Quantity, ...) is a T-SQL reserved word.",
    "No type attributes are given in the mapping: NHibernate infers Int32, String, DateTime and Decimal from the CLR property types, which are the Chinook column types (identity columns use generator class=identity, unsaved-value 0).",
    "Associations are mapped as in the source model: each foreign-key scalar property (ArtistId, CustomerId, InvoiceId, TrackId, MediaTypeId, GenreId, AlbumId, ReportsTo, SupportRepId) is mapped together with the navigation as a many-to-one on the same column with insert=false update=false, and the collection side is a lazy, inverse bag keyed by that column.",
    "PlaylistTrack has no identity column, so it is mapped with a composite-id built from the scalar key properties PlaylistId and TrackId, plus the Playlist and Track navigations as many-to-one on those same columns with insert=false update=false. This keeps the source property names PlaylistId and TrackId in the class and in the queries.",
    "The source queries use @id and @Id inconsistently; Dapper matches parameter names case-insensitively while NHibernate parameters are case-sensitive, so every query uses one parameter named :id and every method parameter is named id (Album.GetById keeps the source type int?).",
    "Query methods of one repository are placed in a single file per repository (class AlbumRepository, ArtistRepository, ...) because the input puts them all in one class of that name; writing one file per method would declare the same class name twice in one namespace and would not compile. Each query still has its own .hql file, named <Repository>.<Method>.hql.",
    "HQL uses the fully qualified entity name Chinook.Domain.Entities.<Class>, matching the namespace declared on the hibernate-mapping root element, so that class-name resolution does not depend on the assembly name the caller substitutes.",
    "InvoiceRepository.GetByEmployeeId only threw NotImplementedException in the source and had no query, so no query file was produced for it.",
    "Methods whose source used QueryFirstOrDefault (Album/Artist/Customer/Employee/Genre/Invoice/InvoiceLine/MediaType/Playlist/Track GetById, Employee.GetReportsTo) return the IQuery for the same SELECT; taking the first row is left to the caller, since the method has to return an IQuery.",
    "The join queries were rewritten through the mapped associations and return whole entities: PlaylistRepository.GetTrackByPlaylistId (source selected Track.*), PlaylistRepository.GetByTrackId (source selected only PL.Id, PL.Name) and TrackRepository.GetByInvoiceId/GetByPlaylistId/GetByArtistId (source selected the nine Track columns) return the same rows because the joins are inner joins on the primary/foreign keys, which cannot multiply rows beyond the rows of the intermediate table.",
    "The hibernate-mapping document carries no assembly attribute, as required; the caller's build supplies it.",
    "No session factory, configuration or connection string is provided; only the entity classes, the mapping document and the query files are given."
  ]
}
```