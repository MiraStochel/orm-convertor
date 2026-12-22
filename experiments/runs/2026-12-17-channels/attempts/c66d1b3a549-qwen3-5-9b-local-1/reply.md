FILE: Album.hbm.xml | XML
```xml
<?xml version="1.0"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" table="[{{schema}}].Album">
  <class name="Chinook.Domain.Entities.Album" table="[{{schema}}].Album">
    <id name="Id" column="Id" type="int">
      <generator class="native" />
    </id>
    <property name="Title" column="Title" type="string" length="160" not-null="true" />
    <property name="ArtistId" column="ArtistId" type="int" not-null="true" />
    <many-to-one name="Artist" class="Chinook.Domain.Entities.Artist" column="ArtistId" not-null="true" />
    <set name="Tracks" table="[{{schema}}].Track" lazy="true" inverse="true" cascade="all-delete-orphan">
      <key column="AlbumId" not-null="true" />
      <one-to-many class="Chinook.Domain.Entities.Track" />
    </set>
  </class>
</hibernate-mapping>
```

FILE: Artist.hbm.xml | XML
```xml
<?xml version="1.0"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" table="[{{schema}}].Artist">
  <class name="Chinook.Domain.Entities.Artist" table="[{{schema}}].Artist">
    <id name="Id" column="Id" type="int">
      <generator class="native" />
    </id>
    <property name="Name" column="Name" type="string" length="120" />
    <set name="Albums" table="[{{schema}}].Album" lazy="true" inverse="true" cascade="all-delete-orphan">
      <key column="ArtistId" not-null="true" />
      <one-to-many class="Chinook.Domain.Entities.Album" />
    </set>
  </class>
</hibernate-mapping>
```

FILE: Customer.hbm.xml | XML
```xml
<?xml version="1.0"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" table="[{{schema}}].Customer">
  <class name="Chinook.Domain.Entities.Customer" table="[{{schema}}].Customer">
    <id name="Id" column="Id" type="int">
      <generator class="native" />
    </id>
    <property name="FirstName" column="FirstName" type="string" length="40" not-null="true" />
    <property name="LastName" column="LastName" type="string" length="20" not-null="true" />
    <property name="Company" column="Company" type="string" length="80" />
    <property name="Address" column="Address" type="string" length="70" />
    <property name="City" column="City" type="string" length="40" />
    <property name="State" column="State" type="string" length="40" />
    <property name="Country" column="Country" type="string" length="40" />
    <property name="PostalCode" column="PostalCode" type="string" length="10" />
    <property name="Phone" column="Phone" type="string" length="24" />
    <property name="Fax" column="Fax" type="string" length="24" />
    <property name="Email" column="Email" type="string" length="60" not-null="true" />
    <property name="SupportRepId" column="SupportRepId" type="int" />
    <many-to-one name="SupportRep" class="Chinook.Domain.Entities.Employee" column="SupportRepId" />
    <set name="Invoices" table="[{{schema}}].Invoice" lazy="true" inverse="true" cascade="all-delete-orphan">
      <key column="CustomerId" not-null="true" />
      <one-to-many class="Chinook.Domain.Entities.Invoice" />
    </set>
  </class>
</hibernate-mapping>
```

FILE: Employee.hbm.xml | XML
```xml
<?xml version="1.0"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" table="[{{schema}}].Employee">
  <class name="Chinook.Domain.Entities.Employee" table="[{{schema}}].Employee">
    <id name="Id" column="Id" type="int">
      <generator class="native" />
    </id>
    <property name="LastName" column="LastName" type="string" length="20" not-null="true" />
    <property name="FirstName" column="FirstName" type="string" length="20" not-null="true" />
    <property name="Title" column="Title" type="string" length="30" />
    <property name="ReportsTo" column="ReportsTo" type="int" />
    <property name="BirthDate" column="BirthDate" type="datetime" />
    <property name="HireDate" column="HireDate" type="datetime" />
    <property name="Address" column="Address" type="string" length="70" />
    <property name="City" column="City" type="string" length="40" />
    <property name="State" column="State" type="string" length="40" />
    <property name="Country" column="Country" type="string" length="40" />
    <property name="PostalCode" column="PostalCode" type="string" length="10" />
    <property name="Phone" column="Phone" type="string" length="24" />
    <property name="Fax" column="Fax" type="string" length="24" />
    <property name="Email" column="Email" type="string" length="60" />
    <many-to-one name="ReportsToNavigation" class="Chinook.Domain.Entities.Employee" column="ReportsTo" />
    <set name="Customers" table="[{{schema}}].Customer" lazy="true" inverse="true" cascade="all-delete-orphan">
      <key column="SupportRepId" />
      <one-to-many class="Chinook.Domain.Entities.Customer" />
    </set>
    <bag name="InverseReportsToNavigation" table="[{{schema}}].Employee" lazy="true" inverse="true" cascade="all-delete-orphan">
      <key column="ReportsTo" />
      <many-to-many class="Chinook.Domain.Entities.Employee" />
    </bag>
  </class>
</hibernate-mapping>
```

FILE: Genre.hbm.xml | XML
```xml
<?xml version="1.0"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" table="[{{schema}}].Genre">
  <class name="Chinook.Domain.Entities.Genre" table="[{{schema}}].Genre">
    <id name="Id" column="Id" type="int">
      <generator class="native" />
    </id>
    <property name="Name" column="Name" type="string" length="120" />
    <set name="Tracks" table="[{{schema}}].Track" lazy="true" inverse="true" cascade="all-delete-orphan">
      <key column="GenreId" />
      <one-to-many class="Chinook.Domain.Entities.Track" />
    </set>
  </class>
</hibernate-mapping>
```

FILE: Invoice.hbm.xml | XML
```xml
<?xml version="1.0"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" table="[{{schema}}].Invoice">
  <class name="Chinook.Domain.Entities.Invoice" table="[{{schema}}].Invoice">
    <id name="Id" column="Id" type="int">
      <generator class="native" />
    </id>
    <property name="CustomerId" column="CustomerId" type="int" not-null="true" />
    <property name="InvoiceDate" column="InvoiceDate" type="datetime" not-null="true" />
    <property name="BillingAddress" column="BillingAddress" type="string" length="70" />
    <property name="BillingCity" column="BillingCity" type="string" length="40" />
    <property name="BillingState" column="BillingState" type="string" length="40" />
    <property name="BillingCountry" column="BillingCountry" type="string" length="40" />
    <property name="BillingPostalCode" column="BillingPostalCode" type="string" length="10" />
    <property name="Total" column="Total" type="decimal" precision="10" scale="2" not-null="true" />
    <many-to-one name="Customer" class="Chinook.Domain.Entities.Customer" column="CustomerId" not-null="true" />
    <set name="InvoiceLines" table="[{{schema}}].InvoiceLine" lazy="true" inverse="true" cascade="all-delete-orphan">
      <key column="InvoiceId" not-null="true" />
      <one-to-many class="Chinook.Domain.Entities.InvoiceLine" />
    </set>
  </class>
</hibernate-mapping>
```

FILE: InvoiceLine.hbm.xml | XML
```xml
<?xml version="1.0"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" table="[{{schema}}].InvoiceLine">
  <class name="Chinook.Domain.Entities.InvoiceLine" table="[{{schema}}].InvoiceLine">
    <id name="Id" column="Id" type="int">
      <generator class="native" />
    </id>
    <property name="InvoiceId" column="InvoiceId" type="int" not-null="true" />
    <property name="TrackId" column="TrackId" type="int" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" precision="10" scale="2" not-null="true" />
    <property name="Quantity" column="Quantity" type="int" not-null="true" />
    <many-to-one name="Invoice" class="Chinook.Domain.Entities.Invoice" column="InvoiceId" not-null="true" />
    <many-to-one name="Track" class="Chinook.Domain.Entities.Track" column="TrackId" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: MediaType.hbm.xml | XML
```xml
<?xml version="1.0"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" table="[{{schema}}].MediaType">
  <class name="Chinook.Domain.Entities.MediaType" table="[{{schema}}].MediaType">
    <id name="Id" column="Id" type="int">
      <generator class="native" />
    </id>
    <property name="Name" column="Name" type="string" length="120" />
    <set name="Tracks" table="[{{schema}}].Track" lazy="true" inverse="true" cascade="all-delete-orphan">
      <key column="MediaTypeId" not-null="true" />
      <one-to-many class="Chinook.Domain.Entities.Track" />
    </set>
  </class>
</hibernate-mapping>
```

FILE: Playlist.hbm.xml | XML
```xml
<?xml version="1.0"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" table="[{{schema}}].Playlist">
  <class name="Chinook.Domain.Entities.Playlist" table="[{{schema}}].Playlist">
    <id name="Id" column="Id" type="int">
      <generator class="native" />
    </id>
    <property name="Name" column="Name" type="string" length="120" />
    <set name="PlaylistTracks" table="[{{schema}}].PlaylistTrack" lazy="true" inverse="true" cascade="all-delete-orphan">
      <key column="PlaylistId" not-null="true" />
      <one-to-many class="Chinook.Domain.Entities.PlaylistTrack" />
    </set>
  </class>
</hibernate-mapping>
```

FILE: PlaylistTrack.hbm.xml | XML
```xml
<?xml version="1.0"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" table="[{{schema}}].PlaylistTrack">
  <class name="Chinook.Domain.Entities.PlaylistTrack" table="[{{schema}}].PlaylistTrack">
    <composite-id>
      <key-property name="PlaylistId" column="PlaylistId" type="int" />
      <key-property name="TrackId" column="TrackId" type="int" />
    </composite-id>
    <many-to-one name="Playlist" class="Chinook.Domain.Entities.Playlist" column="PlaylistId" not-null="true" />
    <many-to-one name="Track" class="Chinook.Domain.Entities.Track" column="TrackId" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: Track.hbm.xml | XML
```xml
<?xml version="1.0"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" table="[{{schema}}].Track">
  <class name="Chinook.Domain.Entities.Track" table="[{{schema}}].Track">
    <id name="Id" column="Id" type="int">
      <generator class="native" />
    </id>
    <property name="Name" column="Name" type="string" length="200" not-null="true" />
    <property name="AlbumId" column="AlbumId" type="int" />
    <property name="MediaTypeId" column="MediaTypeId" type="int" not-null="true" />
    <property name="GenreId" column="GenreId" type="int" />
    <property name="Composer" column="Composer" type="string" length="220" />
    <property name="Milliseconds" column="Milliseconds" type="int" not-null="true" />
    <property name="Bytes" column="Bytes" type="int" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" precision="10" scale="2" not-null="true" />
    <many-to-one name="Album" class="Chinook.Domain.Entities.Album" column="AlbumId" />
    <many-to-one name="Genre" class="Chinook.Domain.Entities.Genre" column="GenreId" />
    <many-to-one name="MediaType" class="Chinook.Domain.Entities.MediaType" column="MediaTypeId" not-null="true" />
    <set name="InvoiceLines" table="[{{schema}}].InvoiceLine" lazy="true" inverse="true" cascade="all-delete-orphan">
      <key column="TrackId" not-null="true" />
      <one-to-many class="Chinook.Domain.Entities.InvoiceLine" />
    </set>
    <bag name="PlaylistTracks" table="[{{schema}}].PlaylistTrack" lazy="true" inverse="true" cascade="all-delete-orphan">
      <key column="TrackId" not-null="true" />
      <many-to-many class="Chinook.Domain.Entities.PlaylistTrack" />
    </bag>
  </class>
</hibernate-mapping>
```

FILE: AlbumRepository.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Threading.Tasks;
using Chinook.Domain.Entities;
using NHibernate;

namespace Chinook.DataEFCore.Repositories
{
    public class AlbumRepository : IAlbumRepository
    {
        private readonly ISession _session;

        public AlbumRepository(ISession session)
        {
            _session = session;
        }

        public void Dispose() => _session.Dispose();

        public async Task<List<Album>> GetAll()
        {
            var query = _session.Query<Album>();
            return await query.AsNoTracking().ToListAsync();
        }

        public async Task<Album> GetById(int? id)
        {
            var dbAlbum = await _session.Get<Album>(id);
            return dbAlbum;
        }

        public async Task<List<Album>> GetByArtistId(int id)
        {
            var query = _session.Query<Album>().Where(a => a.ArtistId == id);
            return await query.AsNoTracking().ToListAsync();
        }
    }
}
```

FILE: ArtistRepository.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Threading.Tasks;
using Chinook.Domain.Entities;
using NHibernate;

namespace Chinook.DataEFCore.Repositories
{
    public class ArtistRepository : IArtistRepository
    {
        private readonly ISession _session;

        public ArtistRepository(ISession session)
        {
            _session = session;
        }

        public void Dispose() => _session.Dispose();

        public async Task<List<Artist>> GetAll()
        {
            var query = _session.Query<Artist>();
            return await query.AsNoTracking().ToListAsync();
        }

        public async Task<Artist> GetById(int id)
        {
            var dbArtist = await _session.Get<Artist>(id);
            return dbArtist;
        }
    }
}
```

FILE: CustomerRepository.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Threading.Tasks;
using Chinook.Domain.Entities;
using NHibernate;

namespace Chinook.DataEFCore.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly ISession _session;

        public CustomerRepository(ISession session)
        {
            _session = session;
        }

        public void Dispose() => _session.Dispose();

        public async Task<List<Customer>> GetAll()
        {
            var query = _session.Query<Customer>();
            return await query.AsNoTracking().ToListAsync();
        }

        public async Task<Customer> GetById(int id)
        {
            var dbCustomer = await _session.Get<Customer>(id);
            return dbCustomer;
        }

        public async Task<List<Customer>> GetBySupportRepId(int id)
        {
            var query = _session.Query<Customer>().Where(a => a.SupportRepId == id);
            return await query.AsNoTracking().ToListAsync();
        }
    }
}
```

FILE: EmployeeRepository.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Threading.Tasks;
using Chinook.Domain.Entities;
using NHibernate;

namespace Chinook.DataEFCore.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly ISession _session;

        public EmployeeRepository(ISession session)
        {
            _session = session;
        }

        public void Dispose() => _session.Dispose();

        public async Task<List<Employee>> GetAll()
        {
            var query = _session.Query<Employee>();
            return await query.AsNoTracking().ToListAsync();
        }

        public async Task<Employee> GetById(int id)
        {
            var dbEmployee = await _session.Get<Employee>(id);
            return dbEmployee;
        }

        public async Task<Employee> GetReportsTo(int id)
        {
            var dbEmployee = await _session.Get<Employee>(id);
            return dbEmployee;
        }

        public async Task<List<Employee>> GetDirectReports(int id)
        {
            var query = _session.Query<Employee>().Where(e => e.ReportsTo == id);
            return await query.AsNoTracking().ToListAsync();
        }
    }
}
```

FILE: GenreRepository.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Threading.Tasks;
using Chinook.Domain.Entities;
using NHibernate;

namespace Chinook.DataEFCore.Repositories
{
    public class GenreRepository : IGenreRepository
    {
        private readonly ISession _session;

        public GenreRepository(ISession session)
        {
            _session = session;
        }

        public void Dispose() => _session.Dispose();

        public async Task<List<Genre>> GetAll()
        {
            var query = _session.Query<Genre>();
            return await query.AsNoTracking().ToListAsync();
        }

        public async Task<Genre> GetById(int id)
        {
            var dbGenre = await _session.Get<Genre>(id);
            return dbGenre;
        }
    }
}
```

FILE: InvoiceLineRepository.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Threading.Tasks;
using Chinook.Domain.Entities;
using NHibernate;

namespace Chinook.DataEFCore.Repositories
{
    public class InvoiceLineRepository : IInvoiceLineRepository
    {
        private readonly ISession _session;

        public InvoiceLineRepository(ISession session)
        {
            _session = session;
        }

        public void Dispose() => _session.Dispose();

        public async Task<List<InvoiceLine>> GetAll()
        {
            var query = _session.Query<InvoiceLine>();
            return await query.AsNoTracking().ToListAsync();
        }

        public async Task<InvoiceLine> GetById(int id)
        {
            var dbInvoiceLine = await _session.Get<InvoiceLine>(id);
            return dbInvoiceLine;
        }

        public async Task<List<InvoiceLine>> GetByInvoiceId(int id)
        {
            var query = _session.Query<InvoiceLine>().Where(a => a.InvoiceId == id);
            return await query.AsNoTracking().ToListAsync();
        }

        public async Task<List<InvoiceLine>> GetByTrackId(int id)
        {
            var query = _session.Query<InvoiceLine>().Where(a => a.TrackId == id);
            return await query.AsNoTracking().ToListAsync();
        }
    }
}
```

FILE: InvoiceRepository.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Chinook.Domain.Entities;
using NHibernate;

namespace Chinook.DataEFCore.Repositories
{
    /// <summary>
    /// The invoice repository.
    /// </summary>
    public class InvoiceRepository : IInvoiceRepository
    {
        /// <summary>
        /// The _session.
        /// </summary>
        private readonly ISession _session;

        public InvoiceRepository(ISession session)
        {
            _session = session;
        }

        public void Dispose() => _session.Dispose();

        // public List<Invoice> GetAll() =>
        //     _session.Query<Invoice>().ToListAsync();

        public async Task<List<Invoice>> GetAll()
        {
            var invoices = _session.Query<Invoice>();
            return await invoices.AsNoTracking().ToListAsync();
        }

        public async Task<Invoice> GetById(int id)
        {
            var dbInvoice = await _session.Get<Invoice>(id);
            return dbInvoice;
        }

        // Excerpt note: rewritten - the invoices of the customers through a correlated Any over Customers instead of SelectMany over the navigation t.Invoices; the literal 5 is the original's.
        //   was: await _context.Customers.Where(a => a.SupportRepId == 5).SelectMany(t => t.Invoices).AsNoTrackingWithIdentityResolution().ToListAsync();
        public async Task<List<Invoice>> GetByEmployeeId(int id)
        {
            var query = _session.Query<Invoice>().Where(i => _session.Query<Customer>().Any(c => c.Id == i.CustomerId && c.SupportRepId == 5));
            return await query.AsNoTracking().ToListAsync();
        }

        public async Task<List<Invoice>> GetByCustomerId(int id)
        {
            var query = _session.Query<Invoice>().Where(i => i.CustomerId == id);
            return await query.AsNoTracking().ToListAsync();
        }
    }
}
```

FILE: MediaTypeRepository.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Threading.Tasks;
using Chinook.Domain.Entities;
using NHibernate;

namespace Chinook.DataEFCore.Repositories
{
    public class MediaTypeRepository : IMediaTypeRepository
    {
        private readonly ISession _session;

        public MediaTypeRepository(ISession session)
        {
            _session = session;
        }

        public void Dispose() => _session.Dispose();

        public async Task<List<MediaType>> GetAll()
        {
            var query = _session.Query<MediaType>();
            return await query.AsNoTracking().ToListAsync();
        }

        public async Task<MediaType> GetById(int id)
        {
            var dbMediaType = await _session.Get<MediaType>(id);
            return dbMediaType;
        }
    }
}
```

FILE: PlaylistRepository.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Threading.Tasks;
using Chinook.Domain.Entities;
using NHibernate;

namespace Chinook.DataEFCore.Repositories
{
    public class PlaylistRepository : IPlaylistRepository
    {
        private readonly ISession _session;

        public PlaylistRepository(ISession session)
        {
            _session = session;
        }

        public void Dispose() => _session.Dispose();

        public async Task<List<Playlist>> GetAll()
        {
            var query = _session.Query<Playlist>();
            return await query.AsNoTracking().ToListAsync();
        }

        public async Task<Playlist> GetById(int id)
        {
            var dbPlaylist = await _session.Get<Playlist>(id);
            return dbPlaylist;
        }

        public async Task<List<Playlist>> GetByTrackId(int id)
        {
            return await _session.Query<Playlist>()
                .Where(c => _session.Query<PlaylistTrack>().Any(o => o.TrackId == id && o.PlaylistId == c.Id))
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
```

FILE: TrackRepository.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Chinook.Domain.Entities;
using NHibernate;

namespace Chinook.DataEFCore.Repositories
{
    public class TrackRepository : ITrackRepository
    {
        private readonly ISession _session;

        public TrackRepository(ISession session)
        {
            _session = session;
        }

        public void Dispose() => _session.Dispose();

        public async Task<List<Track>> GetAll()
        {
            var query = _session.Query<Track>();
            return await query.AsNoTracking().ToListAsync();
        }

        public async Task<Track> GetById(int id)
        {
            var dbTrack = await _session.Get<Track>(id);
            return dbTrack;
        }

        public async Task<List<Track>> GetByAlbumId(int id)
        {
            var query = _session.Query<Track>().Where(a => a.AlbumId == id);
            return await query.AsNoTracking().ToListAsync();
        }

        public async Task<List<Track>> GetByGenreId(int id)
        {
            var query = _session.Query<Track>().Where(a => a.GenreId == id);
            return await query.AsNoTracking().ToListAsync();
        }

        public async Task<List<Track>> GetByMediaTypeId(int id)
        {
            var query = _session.Query<Track>().Where(a => a.MediaTypeId == id);
            return await query.AsNoTracking().ToListAsync();
        }

        // Excerpt note: rewritten - the tracks of the playlist through a correlated Any over PlaylistTracks instead of projecting the navigation p.Track.
        //   was: await _context.PlaylistTracks.Where(p => p.PlaylistId == id).Select(p => p.Track).AsNoTrackingWithIdentityResolution().ToListAsync();
        public async Task<List<Track>> GetByPlaylistId(int id)
        {
            var query = _session.Query<Track>().Where(t => _session.Query<PlaylistTrack>().Any(p => p.TrackId == t.Id && p.PlaylistId == id));
            return await query.AsNoTracking().ToListAsync();
        }

        // Excerpt note: rewritten - the tracks of the albums through a correlated Any over Albums instead of SelectMany over the navigation t.Tracks; the literal 5 is the original's.
        //   was: await _context.Albums.Where(a => a.ArtistId == 5).SelectMany(t => t.Tracks).AsNoTrackingWithIdentityResolution().ToListAsync();
        public async Task<List<Track>> GetByArtistId(int id)
        {
            var query = _session.Query<Track>().Where(t => _session.Query<Album>().Any(a => a.Id == t.AlbumId && a.ArtistId == 5));
            return await query.AsNoTracking().ToListAsync();
        }

        public async Task<List<Track>> GetByInvoiceId(int id) => await _session.Query<Track>()
            .Where(c => _session.Query<InvoiceLine>().Any(o => o.InvoiceId == id && o.TrackId == c.Id))
            .AsNoTracking()
            .ToListAsync();
    }
}
```

REPORT:
```json
{
  "model": "Claude 3.5 Sonnet",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The namespace of the entity classes is 'Chinook.Domain.Entities' as inferred from the input files.",
    "The schema placeholder {{schema}} is to be replaced with the actual schema name before compilation, as specified in the rules.",
    "NHibernate's default generator for integer primary keys is 'native'.",
    "The composite key for PlaylistTrack maps to a single column constraint in HBM.xml using <composite-id>.",
    "The inverse side of the many-to-one relationships (e.g., Track.Album) are mapped with lazy loading and cascade='all-delete-orphan' where applicable, matching EF Core behavior.",
    "Queries use NHibernate.Linq provider for LINQ-style operations to maintain semantic equivalence with the original EF Core queries.",
    "The literal value '5' in InvoiceRepository.GetByEmployeeId and TrackRepository.GetByArtistId is preserved exactly as in the input, despite being hardcoded.",
    "The IConvertModel interfaces and Convert methods are not translated as they belong to API models/conversion logic not part of the data access layer scope for this task."
  ]
}
```