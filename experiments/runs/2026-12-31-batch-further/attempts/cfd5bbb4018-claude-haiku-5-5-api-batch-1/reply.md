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

FILE: Chinook.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Chinook.Domain.Entities">
  <class name="Album" table="Album" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Title" column="Title" type="String" length="160" not-null="true" />
    <property name="ArtistId" column="ArtistId" type="Int32" not-null="true" />
    <many-to-one name="Artist" column="ArtistId" class="Artist" insert="false" update="false" />
    <set name="Tracks" inverse="true" cascade="none">
      <key column="AlbumId" />
      <one-to-many class="Track" />
    </set>
  </class>
  <class name="Artist" table="Artist" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="120" />
    <set name="Albums" inverse="true" cascade="none">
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
    <many-to-one name="SupportRep" column="SupportRepId" class="Employee" insert="false" update="false" />
    <set name="Invoices" inverse="true" cascade="none">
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
    <many-to-one name="ReportsToNavigation" column="ReportsTo" class="Employee" insert="false" update="false" />
    <set name="Customers" inverse="true" cascade="none">
      <key column="SupportRepId" />
      <one-to-many class="Customer" />
    </set>
    <set name="InverseReportsToNavigation" inverse="true" cascade="none">
      <key column="ReportsTo" />
      <one-to-many class="Employee" />
    </set>
  </class>
  <class name="Genre" table="Genre" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="120" />
    <set name="Tracks" inverse="true" cascade="none">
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
    <many-to-one name="Customer" column="CustomerId" class="Customer" insert="false" update="false" />
    <set name="InvoiceLines" inverse="true" cascade="none">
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
    <many-to-one name="Invoice" column="InvoiceId" class="Invoice" insert="false" update="false" />
    <many-to-one name="Track" column="TrackId" class="Track" insert="false" update="false" />
  </class>
  <class name="MediaType" table="MediaType" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="120" />
    <set name="Tracks" inverse="true" cascade="none">
      <key column="MediaTypeId" />
      <one-to-many class="Track" />
    </set>
  </class>
  <class name="Playlist" table="Playlist" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="120" />
    <set name="PlaylistTracks" inverse="true" cascade="none">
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
    <property name="Name" column="Name" type="String" length="200" not-null="true" />
    <property name="AlbumId" column="AlbumId" type="Int32" />
    <property name="MediaTypeId" column="MediaTypeId" type="Int32" not-null="true" />
    <property name="GenreId" column="GenreId" type="Int32" />
    <property name="Composer" column="Composer" type="String" length="220" />
    <property name="Milliseconds" column="Milliseconds" type="Int32" not-null="true" />
    <property name="Bytes" column="Bytes" type="Int32" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" precision="10" scale="2" not-null="true" />
    <many-to-one name="Album" column="AlbumId" class="Album" insert="false" update="false" />
    <many-to-one name="Genre" column="GenreId" class="Genre" insert="false" update="false" />
    <many-to-one name="MediaType" column="MediaTypeId" class="MediaType" insert="false" update="false" />
    <set name="InvoiceLines" inverse="true" cascade="none">
      <key column="TrackId" />
      <one-to-many class="InvoiceLine" />
    </set>
    <set name="PlaylistTracks" inverse="true" cascade="none">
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
        return session.Query<Customer>().Where(a => a.SupportRepId == id);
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
  "model": "Claude (Anthropic); exact model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes keep every scalar column and every navigation property of the input, all as public virtual; the input's IConvertModel implementations, Convert/ConvertAsync methods, ApiModels types and System.Text.Json usings are dropped because they are not data access and their sources are not part of the input.",
    "No attributes are placed on the entity classes (the rule says none), so the [Serializable] attribute used in the worked example is omitted; the Equals/GetHashCode pair is kept on PlaylistTrack, the only class with a composite key.",
    "All primary keys are assigned (the tables have no IDENTITY), so every id uses the assigned generator.",
    "Foreign-key columns are mapped twice: once as a writable scalar property (ArtistId, CustomerId, SupportRepId, ReportsTo, InvoiceId, TrackId, PlaylistId, AlbumId, GenreId, MediaTypeId) and once as a read-only many-to-one (insert=\"false\" update=\"false\"); setting the scalar property is what writes the foreign key.",
    "Collections (ICollection<T>) are mapped as inverse sets keyed on the foreign key column of the child table, so the child rows are written by the many-to-one side only; the constructors initialise HashSet<T> as in the input.",
    "Mapped navigation properties keep the input's nullability: Track.Album, Track.Genre and Track.MediaType are nullable; Customer.SupportRep and the other navigations are non-nullable as in the input, which gives only nullable-reference warnings.",
    "The Customer.SupportRep and Employee.ReportsToNavigation properties are mapped even though their foreign keys are nullable; a null key gives a null navigation.",
    "String lengths, Decimal precision/scale (10,2) for Invoice.Total, InvoiceLine.UnitPrice and Track.UnitPrice, and not-null flags are taken from the SQL DDL; DateTime properties map to the DATETIME columns and the input's EF column type annotations are not carried over.",
    "Every class mapping carries schema=\"{{schema}}\" and table names equal the SQL table names (Album, Artist, Customer, Employee, Genre, Invoice, InvoiceLine, MediaType, Playlist, PlaylistTrack, Track).",
    "One mapping document (Chinook.hbm.xml) is produced for all entities, with namespace=\"Chinook.Domain.Entities\" and no assembly attribute.",
    "Every query is written with NHibernate's LINQ provider (CSharpLinqQuery), so no HQL files and no SQL files are produced; each query gets its own static class named <Entity><Method>Query, since the repository method names repeat across repositories, and the method keeps the input's method name.",
    "All query files use the namespace of the entity classes (Chinook.Domain.Entities); System.Linq is not repeated because it is an implicit using of the caller.",
    "AsNoTrackingWithIdentityResolution has no NHibernate counterpart on ISession; the translation returns entities tracked by the session of the caller. Each query runs in its own session, so the rows returned are the same, but the entities are not forced to be read-only.",
    "FindAsync is translated as a keyed Where on the primary key; the result is the same as FindAsync except that a null id in Album.GetById returns no row instead of EF's error, and no first-level cache is consulted because the session is new.",
    "Employee.GetReportsTo keeps the input's behaviour: it returns the employee whose Id equals the parameter, not the employee's manager.",
    "The hard-coded constants of the input (SupportRepId == 5 in Invoice.GetByEmployeeId, ArtistId == 5 in Track.GetByArtistId) are kept as written; the id parameter of Track.GetByArtistId is unused, as in the input, and is kept in the signature.",
    "The input queries have no ordering and none is added; the translated queries return the rows in the order SQL Server chooses, as the input does.",
    "The input's nullable id parameter of Album.GetById is kept as int?; the other id parameters are int as in the input.",
    "The composite-key many-to-one mappings on PlaylistTrack overlap the key-property columns; they are read-only, so the key values come only from the key properties.",
    "The input's OnDelete and HasConstraintName settings, indexes and the Relational:Collation annotation have no effect in the translation, since the caller creates no schema and the foreign keys already exist in the database.",
    "The worked example's Equals pattern is followed for PlaylistTrack; no other entity overrides Equals or GetHashCode, as in the input."
  ]
}
```