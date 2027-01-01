FILE: Album.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

public class Album
{
    public virtual int Id { get; set; }
    public virtual string Title { get; set; } = null!;
    public virtual int ArtistId { get; set; }
}
```

FILE: Artist.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

public class Artist
{
    public virtual int Id { get; set; }
    public virtual string? Name { get; set; }
}
```

FILE: Customer.cs | CSharpEntity
```csharp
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
}
```

FILE: Employee.cs | CSharpEntity
```csharp
using System;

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
}
```

FILE: Genre.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

public class Genre
{
    public virtual int Id { get; set; }
    public virtual string? Name { get; set; }
}
```

FILE: Invoice.cs | CSharpEntity
```csharp
using System;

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
}
```

FILE: MediaType.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

public class MediaType
{
    public virtual int Id { get; set; }
    public virtual string? Name { get; set; }
}
```

FILE: Playlist.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

public class Playlist
{
    public virtual int Id { get; set; }
    public virtual string? Name { get; set; }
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
```

FILE: Track.cs | CSharpEntity
```csharp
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
  </class>
  <class name="Artist" table="Artist" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="120" />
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
  </class>
  <class name="Genre" table="Genre" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="120" />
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
    <property name="Total" type="Decimal" not-null="true">
      <column name="Total" precision="10" scale="2" not-null="true" />
    </property>
  </class>
  <class name="InvoiceLine" table="InvoiceLine" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="InvoiceId" column="InvoiceId" type="Int32" not-null="true" />
    <property name="TrackId" column="TrackId" type="Int32" not-null="true" />
    <property name="UnitPrice" type="Decimal" not-null="true">
      <column name="UnitPrice" precision="10" scale="2" not-null="true" />
    </property>
    <property name="Quantity" column="Quantity" type="Int32" not-null="true" />
  </class>
  <class name="MediaType" table="MediaType" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="120" />
  </class>
  <class name="Playlist" table="Playlist" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="120" />
  </class>
  <class name="PlaylistTrack" table="PlaylistTrack" schema="{{schema}}">
    <composite-id>
      <key-property name="PlaylistId" column="PlaylistId" type="Int32" />
      <key-property name="TrackId" column="TrackId" type="Int32" />
    </composite-id>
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
    <property name="UnitPrice" type="Decimal" not-null="true">
      <column name="UnitPrice" precision="10" scale="2" not-null="true" />
    </property>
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
        return session.Query<InvoiceLine>().Where(l => l.Id == id);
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
            .Where(c => session.Query<PlaylistTrack>().Any(o => o.TrackId == id && o.PlaylistId == c.Id));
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
            .Where(c => session.Query<InvoiceLine>().Any(o => o.TrackId == c.Id && o.InvoiceId == id));
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All queries are written with the NHibernate LINQ provider (session.Query<T>()), so each query is one CSharpLinqQuery file and no HQL or SQL files are produced. Each query method returns an unexecuted IQueryable<TEntity>; the caller applies SingleOrDefault() where the source used FindAsync and ToListAsync() where it used a list.",
    "Query class names are <Entity><Method>Query; method names are those of the source repositories. Entity files, the mapping file and query files use the namespace Chinook.Domain.Entities, the namespace of the entity classes in the input.",
    "The navigation properties and collections of the entities (Album.Artist, Album.Tracks, Customer.SupportRep, Customer.Invoices, Employee.ReportsToNavigation, Employee.Customers, Employee.InverseReportsToNavigation, Invoice.Customer, Invoice.InvoiceLines, InvoiceLine.Invoice, InvoiceLine.Track, Playlist.PlaylistTracks, PlaylistTrack.Playlist, PlaylistTrack.Track, Track.Album, Track.Genre, Track.MediaType, Track.InvoiceLines, Track.PlaylistTracks, and the Artist/Genre/MediaType collections) are not mapped. The foreign-key columns are mapped as plain properties. The queries that used navigations are written as correlated subqueries over the foreign-key columns, with the same correlation EF Core uses.",
    "The Convert and ConvertAsync methods, the IConvertModel interface and the Chinook.Domain.Converters and Chinook.Domain.ApiModels types are dropped: they are not data access and their definitions are not in the input.",
    "The repository classes, their interfaces, the constructors, Dispose and the ChinookContext class are not translated as such; the mapping file replaces ChinookContext and the query files replace the repository methods. The commented-out method in InvoiceRepository is dropped.",
    "The EF Core AsNoTrackingWithIdentityResolution calls have no NHibernate equivalent. Queries run in the caller's session, whose entities are managed by that session; the rows returned are the same.",
    "The EF Core FindAsync calls are written as a filter on the key property (Where(x => x.Id == id)); for one key the row returned is the same. The EF Core identity map of a context is replaced by the session's own identity map.",
    "Source quirks are preserved as written: Invoice GetByEmployeeId ignores its id parameter and tests SupportRepId == 5; Track GetByArtistId ignores its id parameter and tests ArtistId == 5; Employee GetReportsTo filters on Id (not ReportsTo), as FindAsync did; Track GetByAlbumId, GetByGenreId, GetByMediaTypeId and others use the column named by the source.",
    "Album GetById takes int? id as in the source. A null id yields no rows here; EF Core's FindAsync with a null key may instead throw, which is not reproduced.",
    "No ordering is added, because the source specifies none; the order of returned rows is not defined in either form.",
    "Every key is mapped with the assigned generator, because the DDL declares no IDENTITY column for any key.",
    "NOT NULL columns map to non-nullable C# properties initialised with null! to avoid nullable warnings; nullable columns map to nullable C# properties. The entity classes carry no attributes, as the rules require, so [Serializable] of the example is not used.",
    "PlaylistTrack has a composite identifier (PlaylistId, TrackId) mapped as composite-id without a class attribute, so the entity class itself is the identifier. It overrides Equals and GetHashCode over those two properties.",
    "NUMERIC(10,2) columns map to Decimal with column precision 10 and scale 2; NVARCHAR columns map to String with their lengths; DATETIME columns map to DateTime; INT columns map to Int32.",
    "The mapping document has no assembly attribute on the root element, as the rules require, and names the classes with the namespace attribute. All classes use the schema {{schema}}.",
    "The LINQ subqueries use the session parameter captured in the lambda, which NHibernate evaluates as a nested query. The Playlist GetByTrackId correlation (o.PlaylistId == c.Id) and the Track GetByInvoiceId correlation (o.TrackId == c.Id) are the foreign-key relations of the DDL; EF Core applied the same ones through its navigations.",
    "Lazy loading is left at the default; since no navigation is mapped, no lazily loaded association exists. Proxies are still generated for the entity classes, which are public, non-sealed and have virtual properties.",
    "The translation assumes the caller's session is opened per query, as the environment states, and no transaction is begun by the translation."
  ]
}
```