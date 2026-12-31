FILE: Album.cs | CSharpEntity
```csharp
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
namespace Chinook.Domain.Entities;

public class PlaylistTrack
{
    public virtual int PlaylistId { get; set; }
    public virtual int TrackId { get; set; }
    public virtual Playlist Playlist { get; set; } = null!;
    public virtual Track Track { get; set; } = null!;

    public override bool Equals(object? obj) =>
        obj is PlaylistTrack other &&
        PlaylistId == other.PlaylistId &&
        TrackId == other.TrackId;

    public override int GetHashCode() => HashCode.Combine(PlaylistId, TrackId);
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
    public virtual Album? Album { get; set; }
    public virtual Genre? Genre { get; set; }
    public virtual MediaType? MediaType { get; set; }
    public virtual ICollection<InvoiceLine> InvoiceLines { get; set; } = new HashSet<InvoiceLine>();
    public virtual ICollection<PlaylistTrack> PlaylistTracks { get; set; } = new HashSet<PlaylistTrack>();
}
```
FILE: ChinookContext.hbm.xml | XML
```xml
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Chinook.Domain.Entities">
  <class name="Album" table="`Album`" schema="{{schema}}">
    <id name="Id" column="`Id`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Title" column="`Title`" type="String" length="160" not-null="true" />
    <property name="ArtistId" column="`ArtistId`" type="Int32" not-null="true" />
    <many-to-one name="Artist" class="Artist" column="`ArtistId`" not-null="true" insert="false" update="false" />
    <bag name="Tracks" inverse="true">
      <key column="`AlbumId`" />
      <one-to-many class="Track" />
    </bag>
  </class>

  <class name="Artist" table="`Artist`" schema="{{schema}}">
    <id name="Id" column="`Id`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="`Name`" type="String" length="120" />
    <bag name="Albums" inverse="true">
      <key column="`ArtistId`" not-null="true" />
      <one-to-many class="Album" />
    </bag>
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
    <bag name="Invoices" inverse="true">
      <key column="`CustomerId`" not-null="true" />
      <one-to-many class="Invoice" />
    </bag>
  </class>

  <class name="Employee" table="`Employee`" schema="{{schema}}">
    <id name="Id" column="`Id`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="LastName" column="`LastName`" type="String" length="20" not-null="true" />
    <property name="FirstName" column="`FirstName`" type="String" length="20" not-null="true" />
    <property name="Title" column="`Title`" type="String" length="30" />
    <property name="ReportsTo" column="`ReportsTo`" type="Int32" />
    <property name="BirthDate" type="DateTime">
      <column name="`BirthDate`" sql-type="datetime" />
    </property>
    <property name="HireDate" type="DateTime">
      <column name="`HireDate`" sql-type="datetime" />
    </property>
    <property name="Address" column="`Address`" type="String" length="70" />
    <property name="City" column="`City`" type="String" length="40" />
    <property name="State" column="`State`" type="String" length="40" />
    <property name="Country" column="`Country`" type="String" length="40" />
    <property name="PostalCode" column="`PostalCode`" type="String" length="10" />
    <property name="Phone" column="`Phone`" type="String" length="24" />
    <property name="Fax" column="`Fax`" type="String" length="24" />
    <property name="Email" column="`Email`" type="String" length="60" />
    <many-to-one name="ReportsToNavigation" class="Employee" column="`ReportsTo`" insert="false" update="false" />
    <bag name="Customers" inverse="true">
      <key column="`SupportRepId`" />
      <one-to-many class="Customer" />
    </bag>
    <bag name="InverseReportsToNavigation" inverse="true">
      <key column="`ReportsTo`" />
      <one-to-many class="Employee" />
    </bag>
  </class>

  <class name="Genre" table="`Genre`" schema="{{schema}}">
    <id name="Id" column="`Id`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="`Name`" type="String" length="120" />
    <bag name="Tracks" inverse="true">
      <key column="`GenreId`" />
      <one-to-many class="Track" />
    </bag>
  </class>

  <class name="Invoice" table="`Invoice`" schema="{{schema}}">
    <id name="Id" column="`Id`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="CustomerId" column="`CustomerId`" type="Int32" not-null="true" />
    <property name="InvoiceDate" type="DateTime" not-null="true">
      <column name="`InvoiceDate`" sql-type="datetime" />
    </property>
    <property name="BillingAddress" column="`BillingAddress`" type="String" length="70" />
    <property name="BillingCity" column="`BillingCity`" type="String" length="40" />
    <property name="BillingState" column="`BillingState`" type="String" length="40" />
    <property name="BillingCountry" column="`BillingCountry`" type="String" length="40" />
    <property name="BillingPostalCode" column="`BillingPostalCode`" type="String" length="10" />
    <property name="Total" type="Decimal" not-null="true">
      <column name="`Total`" precision="10" scale="2" sql-type="numeric(10,2)" />
    </property>
    <many-to-one name="Customer" class="Customer" column="`CustomerId`" not-null="true" insert="false" update="false" />
    <bag name="InvoiceLines" inverse="true">
      <key column="`InvoiceId`" not-null="true" />
      <one-to-many class="InvoiceLine" />
    </bag>
  </class>

  <class name="InvoiceLine" table="`InvoiceLine`" schema="{{schema}}">
    <id name="Id" column="`Id`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="InvoiceId" column="`InvoiceId`" type="Int32" not-null="true" />
    <property name="TrackId" column="`TrackId`" type="Int32" not-null="true" />
    <property name="UnitPrice" type="Decimal" not-null="true">
      <column name="`UnitPrice`" precision="10" scale="2" sql-type="numeric(10,2)" />
    </property>
    <property name="Quantity" column="`Quantity`" type="Int32" not-null="true" />
    <many-to-one name="Invoice" class="Invoice" column="`InvoiceId`" not-null="true" insert="false" update="false" />
    <many-to-one name="Track" class="Track" column="`TrackId`" not-null="true" insert="false" update="false" />
  </class>

  <class name="MediaType" table="`MediaType`" schema="{{schema}}">
    <id name="Id" column="`Id`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="`Name`" type="String" length="120" />
    <bag name="Tracks" inverse="true">
      <key column="`MediaTypeId`" not-null="true" />
      <one-to-many class="Track" />
    </bag>
  </class>

  <class name="Playlist" table="`Playlist`" schema="{{schema}}">
    <id name="Id" column="`Id`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="`Name`" type="String" length="120" />
    <bag name="PlaylistTracks" inverse="true">
      <key column="`PlaylistId`" not-null="true" />
      <one-to-many class="PlaylistTrack" />
    </bag>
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
      <generator class="assigned" />
    </id>
    <property name="Name" column="`Name`" type="String" length="200" not-null="true" />
    <property name="AlbumId" column="`AlbumId`" type="Int32" />
    <property name="MediaTypeId" column="`MediaTypeId`" type="Int32" not-null="true" />
    <property name="GenreId" column="`GenreId`" type="Int32" />
    <property name="Composer" column="`Composer`" type="String" length="220" />
    <property name="Milliseconds" column="`Milliseconds`" type="Int32" not-null="true" />
    <property name="Bytes" column="`Bytes`" type="Int32" />
    <property name="UnitPrice" type="Decimal" not-null="true">
      <column name="`UnitPrice`" precision="10" scale="2" sql-type="numeric(10,2)" />
    </property>
    <many-to-one name="Album" class="Album" column="`AlbumId`" insert="false" update="false" />
    <many-to-one name="Genre" class="Genre" column="`GenreId`" insert="false" update="false" />
    <many-to-one name="MediaType" class="MediaType" column="`MediaTypeId`" not-null="true" insert="false" update="false" />
    <bag name="InvoiceLines" inverse="true">
      <key column="`TrackId`" not-null="true" />
      <one-to-many class="InvoiceLine" />
    </bag>
    <bag name="PlaylistTracks" inverse="true">
      <key column="`TrackId`" not-null="true" />
      <one-to-many class="PlaylistTrack" />
    </bag>
  </class>
</hibernate-mapping>
```
FILE: AlbumRepository.GetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class AlbumRepository
{
    public static IQueryable<Album> GetAll(ISession session) =>
        session.Query<Album>().WithOptions(options => options.SetReadOnly(true));
}
```
FILE: AlbumRepository.GetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class AlbumRepository
{
    public static IQueryable<Album> GetById(ISession session, int? id) =>
        id is int albumId
            ? session.Query<Album>().Where(a => a.Id == albumId)
            : session.Query<Album>().Where(a => false);
}
```
FILE: AlbumRepository.GetByArtistId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class AlbumRepository
{
    public static IQueryable<Album> GetByArtistId(ISession session, int id) =>
        session.Query<Album>()
            .Where(a => a.ArtistId == id)
            .WithOptions(options => options.SetReadOnly(true));
}
```
FILE: ArtistRepository.GetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class ArtistRepository
{
    public static IQueryable<Artist> GetAll(ISession session) =>
        session.Query<Artist>().WithOptions(options => options.SetReadOnly(true));
}
```
FILE: ArtistRepository.GetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class ArtistRepository
{
    public static IQueryable<Artist> GetById(ISession session, int id) =>
        session.Query<Artist>().Where(a => a.Id == id);
}
```
FILE: CustomerRepository.GetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class CustomerRepository
{
    public static IQueryable<Customer> GetAll(ISession session) =>
        session.Query<Customer>().WithOptions(options => options.SetReadOnly(true));
}
```
FILE: CustomerRepository.GetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class CustomerRepository
{
    public static IQueryable<Customer> GetById(ISession session, int id) =>
        session.Query<Customer>().Where(c => c.Id == id);
}
```
FILE: CustomerRepository.GetBySupportRepId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class CustomerRepository
{
    public static IQueryable<Customer> GetBySupportRepId(ISession session, int id) =>
        session.Query<Customer>()
            .Where(c => c.SupportRepId == id)
            .WithOptions(options => options.SetReadOnly(true));
}
```
FILE: EmployeeRepository.GetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class EmployeeRepository
{
    public static IQueryable<Employee> GetAll(ISession session) =>
        session.Query<Employee>().WithOptions(options => options.SetReadOnly(true));
}
```
FILE: EmployeeRepository.GetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class EmployeeRepository
{
    public static IQueryable<Employee> GetById(ISession session, int id) =>
        session.Query<Employee>().Where(e => e.Id == id);
}
```
FILE: EmployeeRepository.GetReportsTo.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class EmployeeRepository
{
    public static IQueryable<Employee> GetReportsTo(ISession session, int id) =>
        session.Query<Employee>().Where(e => e.Id == id);
}
```
FILE: EmployeeRepository.GetDirectReports.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class EmployeeRepository
{
    public static IQueryable<Employee> GetDirectReports(ISession session, int id) =>
        session.Query<Employee>()
            .Where(e => e.ReportsTo == id)
            .WithOptions(options => options.SetReadOnly(true));
}
```
FILE: GenreRepository.GetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class GenreRepository
{
    public static IQueryable<Genre> GetAll(ISession session) =>
        session.Query<Genre>().WithOptions(options => options.SetReadOnly(true));
}
```
FILE: GenreRepository.GetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class GenreRepository
{
    public static IQueryable<Genre> GetById(ISession session, int id) =>
        session.Query<Genre>().Where(g => g.Id == id);
}
```
FILE: InvoiceLineRepository.GetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class InvoiceLineRepository
{
    public static IQueryable<InvoiceLine> GetAll(ISession session) =>
        session.Query<InvoiceLine>().WithOptions(options => options.SetReadOnly(true));
}
```
FILE: InvoiceLineRepository.GetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class InvoiceLineRepository
{
    public static IQueryable<InvoiceLine> GetById(ISession session, int id) =>
        session.Query<InvoiceLine>().Where(line => line.Id == id);
}
```
FILE: InvoiceLineRepository.GetByInvoiceId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class InvoiceLineRepository
{
    public static IQueryable<InvoiceLine> GetByInvoiceId(ISession session, int id) =>
        session.Query<InvoiceLine>()
            .Where(line => line.InvoiceId == id)
            .WithOptions(options => options.SetReadOnly(true));
}
```
FILE: InvoiceLineRepository.GetByTrackId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class InvoiceLineRepository
{
    public static IQueryable<InvoiceLine> GetByTrackId(ISession session, int id) =>
        session.Query<InvoiceLine>()
            .Where(line => line.TrackId == id)
            .WithOptions(options => options.SetReadOnly(true));
}
```
FILE: InvoiceRepository.GetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class InvoiceRepository
{
    public static IQueryable<Invoice> GetAll(ISession session) =>
        session.Query<Invoice>().WithOptions(options => options.SetReadOnly(true));
}
```
FILE: InvoiceRepository.GetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class InvoiceRepository
{
    public static IQueryable<Invoice> GetById(ISession session, int id) =>
        session.Query<Invoice>().Where(i => i.Id == id);
}
```
FILE: InvoiceRepository.GetByEmployeeId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class InvoiceRepository
{
    public static IQueryable<Invoice> GetByEmployeeId(ISession session, int id) =>
        session.Query<Invoice>()
            .Where(i => i.Customer.SupportRepId == 5)
            .WithOptions(options => options.SetReadOnly(true));
}
```
FILE: InvoiceRepository.GetByCustomerId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class InvoiceRepository
{
    public static IQueryable<Invoice> GetByCustomerId(ISession session, int id) =>
        session.Query<Invoice>()
            .Where(i => i.CustomerId == id)
            .WithOptions(options => options.SetReadOnly(true));
}
```
FILE: MediaTypeRepository.GetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class MediaTypeRepository
{
    public static IQueryable<MediaType> GetAll(ISession session) =>
        session.Query<MediaType>().WithOptions(options => options.SetReadOnly(true));
}
```
FILE: MediaTypeRepository.GetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class MediaTypeRepository
{
    public static IQueryable<MediaType> GetById(ISession session, int id) =>
        session.Query<MediaType>().Where(m => m.Id == id);
}
```
FILE: PlaylistRepository.GetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class PlaylistRepository
{
    public static IQueryable<Playlist> GetAll(ISession session) =>
        session.Query<Playlist>().WithOptions(options => options.SetReadOnly(true));
}
```
FILE: PlaylistRepository.GetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class PlaylistRepository
{
    public static IQueryable<Playlist> GetById(ISession session, int id) =>
        session.Query<Playlist>().Where(p => p.Id == id);
}
```
FILE: PlaylistRepository.GetByTrackId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class PlaylistRepository
{
    public static IQueryable<Playlist> GetByTrackId(ISession session, int id) =>
        session.Query<Playlist>()
            .Where(p => p.PlaylistTracks.Any(pt => pt.TrackId == id))
            .WithOptions(options => options.SetReadOnly(true));
}
```
FILE: TrackRepository.GetAll.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQueryable<Track> GetAll(ISession session) =>
        session.Query<Track>().WithOptions(options => options.SetReadOnly(true));
}
```
FILE: TrackRepository.GetById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQueryable<Track> GetById(ISession session, int id) =>
        session.Query<Track>().Where(t => t.Id == id);
}
```
FILE: TrackRepository.GetByAlbumId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQueryable<Track> GetByAlbumId(ISession session, int id) =>
        session.Query<Track>()
            .Where(t => t.AlbumId == id)
            .WithOptions(options => options.SetReadOnly(true));
}
```
FILE: TrackRepository.GetByGenreId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQueryable<Track> GetByGenreId(ISession session, int id) =>
        session.Query<Track>()
            .Where(t => t.GenreId == id)
            .WithOptions(options => options.SetReadOnly(true));
}
```
FILE: TrackRepository.GetByMediaTypeId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQueryable<Track> GetByMediaTypeId(ISession session, int id) =>
        session.Query<Track>()
            .Where(t => t.MediaTypeId == id)
            .WithOptions(options => options.SetReadOnly(true));
}
```
FILE: TrackRepository.GetByPlaylistId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQueryable<Track> GetByPlaylistId(ISession session, int id) =>
        session.Query<Track>()
            .Where(t => t.PlaylistTracks.Any(pt => pt.PlaylistId == id))
            .WithOptions(options => options.SetReadOnly(true));
}
```
FILE: TrackRepository.GetByArtistId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQueryable<Track> GetByArtistId(ISession session, int id) =>
        session.Query<Track>()
            .Where(t => t.Album != null && t.Album.ArtistId == 5)
            .WithOptions(options => options.SetReadOnly(true));
}
```
FILE: TrackRepository.GetByInvoiceId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static partial class TrackRepository
{
    public static IQueryable<Track> GetByInvoiceId(ISession session, int id) =>
        session.Query<Track>()
            .Where(t => t.InvoiceLines.Any(line => line.InvoiceId == id))
            .WithOptions(options => options.SetReadOnly(true));
}
```
REPORT:
```json
{
  "model": "GPT-6 (Codex, exact build unavailable)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied workspace and environment metadata, including a project directory, shell, date, time zone and filesystem permissions. I ignored them for the translation.",
    "The interface supplied coding-agent and style instructions, tool and skill descriptions, sandbox settings and previously approved command prefixes. I used none as a source for the translation."
  ],
  "assumptions": [
    "The caller supplies the mapping assembly name as described and replaces {{schema}} before loading the mapping.",
    "ChinookContext is represented by the combined mapping document. Each repository is a public static partial class in the entity namespace so that each query has its own file and retains its original class and method names.",
    "The requested data-access scope excludes the API model conversion methods, converter interfaces, repository interfaces, constructors and disposal logic. The caller supplies the session and owns its lifetime.",
    "FindAsync is represented by a deferred primary-key query returning zero or one row. A null AlbumRepository.GetById argument returns zero rows.",
    "EmployeeRepository.GetReportsTo looks up Employee.Id exactly as the source does. InvoiceRepository.GetByEmployeeId and TrackRepository.GetByArtistId retain the literal 5 and ignore their id arguments.",
    "The declared foreign keys and primary keys make the Customer and Album navigation predicates equivalent to the corresponding source existence checks.",
    "Read-only NHibernate queries provide session identity resolution for the source list queries. Results remain associated with the caller's session. The source specifies no ordering.",
    "Scalar foreign-key properties own writes to their columns. Navigation properties share those columns with insert and update disabled. Single-column primary keys are assigned because the supplied DDL declares no identity columns.",
    "SupportRep and ReportsToNavigation are nullable to reflect their nullable foreign keys. Track.MediaType retains the source's nullable C# declaration and its required database association.",
    "I did not compile or execute the translation or validate the mappings against NHibernate or SQL Server, in accordance with the tool restrictions."
  ]
}
```