FILE: Entities.cs | CSharpEntity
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
    public virtual string Title { get; set; }
    public virtual int ArtistId { get; set; }
    public virtual Artist Artist { get; set; }
    public virtual ICollection<Track> Tracks { get; set; }
}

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

public class PlaylistTrack
{
    public virtual int PlaylistId { get; set; }
    public virtual int TrackId { get; set; }
    public virtual Playlist Playlist { get; set; }
    public virtual Track Track { get; set; }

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

        return PlaylistId == other.PlaylistId
            && TrackId == other.TrackId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(PlaylistId, TrackId);
    }
}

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

FILE: Entities.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Chinook.Domain.Entities">
  <class name="Album" table="Album" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Title" column="Title" type="String" length="160" not-null="true" />
    <property name="ArtistId" column="ArtistId" type="Int32" not-null="true" />
    <many-to-one name="Artist" class="Artist" column="ArtistId" insert="false" update="false" not-null="true" />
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
    <many-to-one name="Customer" class="Customer" column="CustomerId" insert="false" update="false" not-null="true" />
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
    <many-to-one name="Invoice" class="Invoice" column="InvoiceId" insert="false" update="false" not-null="true" />
    <many-to-one name="Track" class="Track" column="TrackId" insert="false" update="false" not-null="true" />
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
    <many-to-one name="Playlist" class="Playlist" column="PlaylistId" insert="false" update="false" not-null="true" />
    <many-to-one name="Track" class="Track" column="TrackId" insert="false" update="false" not-null="true" />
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

FILE: AlbumGetAllQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class AlbumGetAllQuery
{
    public static IQueryable<Album> GetAll(ISession session)
    {
        return session.Query<Album>();
    }
}
```

FILE: AlbumGetByIdQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class AlbumGetByIdQuery
{
    public static IQueryable<Album> GetById(ISession session, int? id)
    {
        return session.Query<Album>().Where(a => a.Id == id);
    }
}
```

FILE: AlbumGetByArtistIdQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class AlbumGetByArtistIdQuery
{
    public static IQueryable<Album> GetByArtistId(ISession session, int id)
    {
        return session.Query<Album>().Where(a => a.ArtistId == id);
    }
}
```

FILE: ArtistGetAllQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class ArtistGetAllQuery
{
    public static IQueryable<Artist> GetAll(ISession session)
    {
        return session.Query<Artist>();
    }
}
```

FILE: ArtistGetByIdQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class ArtistGetByIdQuery
{
    public static IQueryable<Artist> GetById(ISession session, int id)
    {
        return session.Query<Artist>().Where(a => a.Id == id);
    }
}
```

FILE: CustomerGetAllQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class CustomerGetAllQuery
{
    public static IQueryable<Customer> GetAll(ISession session)
    {
        return session.Query<Customer>();
    }
}
```

FILE: CustomerGetByIdQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class CustomerGetByIdQuery
{
    public static IQueryable<Customer> GetById(ISession session, int id)
    {
        return session.Query<Customer>().Where(c => c.Id == id);
    }
}
```

FILE: CustomerGetBySupportRepIdQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class CustomerGetBySupportRepIdQuery
{
    public static IQueryable<Customer> GetBySupportRepId(ISession session, int id)
    {
        return session.Query<Customer>().Where(c => c.SupportRepId == id);
    }
}
```

FILE: EmployeeGetAllQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class EmployeeGetAllQuery
{
    public static IQueryable<Employee> GetAll(ISession session)
    {
        return session.Query<Employee>();
    }
}
```

FILE: EmployeeGetByIdQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class EmployeeGetByIdQuery
{
    public static IQueryable<Employee> GetById(ISession session, int id)
    {
        return session.Query<Employee>().Where(e => e.Id == id);
    }
}
```

FILE: EmployeeGetReportsToQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class EmployeeGetReportsToQuery
{
    public static IQueryable<Employee> GetReportsTo(ISession session, int id)
    {
        return session.Query<Employee>().Where(e => e.Id == id);
    }
}
```

FILE: EmployeeGetDirectReportsQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class EmployeeGetDirectReportsQuery
{
    public static IQueryable<Employee> GetDirectReports(ISession session, int id)
    {
        return session.Query<Employee>().Where(e => e.ReportsTo == id);
    }
}
```

FILE: GenreGetAllQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GenreGetAllQuery
{
    public static IQueryable<Genre> GetAll(ISession session)
    {
        return session.Query<Genre>();
    }
}
```

FILE: GenreGetByIdQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GenreGetByIdQuery
{
    public static IQueryable<Genre> GetById(ISession session, int id)
    {
        return session.Query<Genre>().Where(g => g.Id == id);
    }
}
```

FILE: InvoiceGetAllQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class InvoiceGetAllQuery
{
    public static IQueryable<Invoice> GetAll(ISession session)
    {
        return session.Query<Invoice>();
    }
}
```

FILE: InvoiceGetByIdQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class InvoiceGetByIdQuery
{
    public static IQueryable<Invoice> GetById(ISession session, int id)
    {
        return session.Query<Invoice>().Where(i => i.Id == id);
    }
}
```

FILE: InvoiceGetByEmployeeIdQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class InvoiceGetByEmployeeIdQuery
{
    public static IQueryable<Invoice> GetByEmployeeId(ISession session, int id)
    {
        return session.Query<Invoice>()
            .Where(i => session.Query<Customer>().Any(c => c.Id == i.CustomerId && c.SupportRepId == 5));
    }
}
```

FILE: InvoiceGetByCustomerIdQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class InvoiceGetByCustomerIdQuery
{
    public static IQueryable<Invoice> GetByCustomerId(ISession session, int id)
    {
        return session.Query<Invoice>().Where(i => i.CustomerId == id);
    }
}
```

FILE: InvoiceLineGetAllQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetAllQuery
{
    public static IQueryable<InvoiceLine> GetAll(ISession session)
    {
        return session.Query<InvoiceLine>();
    }
}
```

FILE: InvoiceLineGetByIdQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetByIdQuery
{
    public static IQueryable<InvoiceLine> GetById(ISession session, int id)
    {
        return session.Query<InvoiceLine>().Where(i => i.Id == id);
    }
}
```

FILE: InvoiceLineGetByInvoiceIdQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetByInvoiceIdQuery
{
    public static IQueryable<InvoiceLine> GetByInvoiceId(ISession session, int id)
    {
        return session.Query<InvoiceLine>().Where(a => a.InvoiceId == id);
    }
}
```

FILE: InvoiceLineGetByTrackIdQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class InvoiceLineGetByTrackIdQuery
{
    public static IQueryable<InvoiceLine> GetByTrackId(ISession session, int id)
    {
        return session.Query<InvoiceLine>().Where(a => a.TrackId == id);
    }
}
```

FILE: MediaTypeGetAllQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class MediaTypeGetAllQuery
{
    public static IQueryable<MediaType> GetAll(ISession session)
    {
        return session.Query<MediaType>();
    }
}
```

FILE: MediaTypeGetByIdQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class MediaTypeGetByIdQuery
{
    public static IQueryable<MediaType> GetById(ISession session, int id)
    {
        return session.Query<MediaType>().Where(m => m.Id == id);
    }
}
```

FILE: PlaylistGetAllQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class PlaylistGetAllQuery
{
    public static IQueryable<Playlist> GetAll(ISession session)
    {
        return session.Query<Playlist>();
    }
}
```

FILE: PlaylistGetByIdQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class PlaylistGetByIdQuery
{
    public static IQueryable<Playlist> GetById(ISession session, int id)
    {
        return session.Query<Playlist>().Where(p => p.Id == id);
    }
}
```

FILE: PlaylistGetByTrackIdQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class PlaylistGetByTrackIdQuery
{
    public static IQueryable<Playlist> GetByTrackId(ISession session, int id)
    {
        return session.Query<Playlist>()
            .Where(c => c.PlaylistTracks.Any(o => o.TrackId == id));
    }
}
```

FILE: TrackGetAllQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class TrackGetAllQuery
{
    public static IQueryable<Track> GetAll(ISession session)
    {
        return session.Query<Track>();
    }
}
```

FILE: TrackGetByIdQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class TrackGetByIdQuery
{
    public static IQueryable<Track> GetById(ISession session, int id)
    {
        return session.Query<Track>().Where(t => t.Id == id);
    }
}
```

FILE: TrackGetByAlbumIdQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class TrackGetByAlbumIdQuery
{
    public static IQueryable<Track> GetByAlbumId(ISession session, int id)
    {
        return session.Query<Track>().Where(a => a.AlbumId == id);
    }
}
```

FILE: TrackGetByGenreIdQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class TrackGetByGenreIdQuery
{
    public static IQueryable<Track> GetByGenreId(ISession session, int id)
    {
        return session.Query<Track>().Where(a => a.GenreId == id);
    }
}
```

FILE: TrackGetByMediaTypeIdQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class TrackGetByMediaTypeIdQuery
{
    public static IQueryable<Track> GetByMediaTypeId(ISession session, int id)
    {
        return session.Query<Track>().Where(a => a.MediaTypeId == id);
    }
}
```

FILE: TrackGetByPlaylistIdQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class TrackGetByPlaylistIdQuery
{
    public static IQueryable<Track> GetByPlaylistId(ISession session, int id)
    {
        return session.Query<Track>()
            .Where(t => session.Query<PlaylistTrack>().Any(p => p.TrackId == t.Id && p.PlaylistId == id));
    }
}
```

FILE: TrackGetByArtistIdQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class TrackGetByArtistIdQuery
{
    public static IQueryable<Track> GetByArtistId(ISession session, int id)
    {
        return session.Query<Track>()
            .Where(t => session.Query<Album>().Any(a => a.Id == t.AlbumId && a.ArtistId == 5));
    }
}
```

FILE: TrackGetByInvoiceIdQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class TrackGetByInvoiceIdQuery
{
    public static IQueryable<Track> GetByInvoiceId(ISession session, int id)
    {
        return session.Query<Track>()
            .Where(c => c.InvoiceLines.Any(o => o.InvoiceId == id));
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The 11 entity classes of the input are merged into one file Entities.cs in namespace Chinook.Domain.Entities; the mapping for all of them is one file Entities.hbm.xml with namespace=\"Chinook.Domain.Entities\" and no assembly attribute.",
    "The entity files need their own usings (System, System.Collections.Generic) because the caller supplies no implicit usings for the entity shape.",
    "Dropped from the entities as not data access: the IConvertModel implementations, Convert and ConvertAsync, the ApiModels and Converters usings, the JSON and data-annotation attributes; the API model types were not supplied.",
    "Navigation properties are kept: many-to-one references are read-only (insert and update false) beside the scalar foreign key properties on the same columns; the collections are inverse sets keyed on the foreign key column, lazy by default. Constraint names and DeleteBehavior are not translated because no DDL is written.",
    "All primary keys are assigned by the application (generator assigned), because the database declares no IDENTITY columns. PlaylistTrack has a composite key (PlaylistId, TrackId) and overrides Equals and GetHashCode on it; the other entities keep reference equality.",
    "Types: NVARCHAR columns map to String with the declared length; INT to Int32; DATETIME to DateTime; NUMERIC(10,2) to Decimal with precision 10 and scale 2. Nullable columns map to nullable C# properties.",
    "Each of the 35 repository query methods is translated to one NHibernate LINQ query file, class named <Entity><Method>Query, method named as in the input, namespace Chinook.Domain.Entities as the rule for query files requires. No HQL or SQL files are written.",
    "The query methods return IQueryable<T> without materializing; the caller calls ToList, FirstOrDefault or similar where the input awaited ToListAsync or FindAsync.",
    "FindAsync is translated to a filter on the primary key. Unlike FindAsync, the query always goes to the database and does not consult the session cache; the rows are the same.",
    "AsNoTrackingWithIdentityResolution has no NHibernate counterpart; the returned entities are tracked by the session. The input only reads, so nothing is written back unless the caller modifies the entities.",
    "Album.GetById takes int? id as in the input. EF FindAsync with a null key fails, while the LINQ filter on a null id returns no rows; this difference is assumed not to matter for non-null callers.",
    "EmployeeRepository.GetReportsTo is the same primary-key lookup as GetById; it is translated as such.",
    "InvoiceRepository.GetByEmployeeId and TrackRepository.GetByArtistId compare against the constant 5 and ignore their id parameter; the constant is kept and the parameter stays in the signature unused.",
    "Repository classes, ChinookContext, DbSet properties, OnModelCreating, the collation annotation, Dispose and the DI wiring are not translated; the caller supplies the ISession. Result ordering is not specified in the input and none is added.",
    "Non-nullable reference properties without initializers produce CS8618 warnings under nullable reference types; they are kept as in the input and are not errors.",
    "Employee.ReportsToNavigation is kept non-nullable as in the input, although ReportsTo is nullable.",
    "The decimal precision and scale attributes on property elements are assumed to be accepted by NHibernate 5.7 hbm mapping and to be used for the parameter type."
  ]
}
```