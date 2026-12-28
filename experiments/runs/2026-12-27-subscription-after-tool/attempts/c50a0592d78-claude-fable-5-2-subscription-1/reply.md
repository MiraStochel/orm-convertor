FILE: Album.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

public class Album
{
    public virtual int Id { get; set; }

    public virtual string Title { get; set; }

    public virtual int ArtistId { get; set; }

    public virtual Artist Artist { get; set; }

    public virtual IList<Track> Tracks { get; set; }

}
```

FILE: Album.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Chinook.Domain.Entities">
    <class name="Album" table="Album" schema="{{schema}}">
        <id name="Id" column="Id" type="Int32">
            <generator class="native" />
        </id>
        <property name="Title" not-null="true" type="String" length="160" />
        <property name="ArtistId" insert="false" update="false" not-null="true" type="Int32" />
        <many-to-one name="Artist" class="Artist" column="ArtistId" />
        <bag name="Tracks" inverse="true">
            <key column="AlbumId" />
            <one-to-many class="Track" />
        </bag>
    </class>
</hibernate-mapping>
```

FILE: Artist.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

public class Artist
{
    public virtual int Id { get; set; }

    public virtual string? Name { get; set; }

    public virtual IList<Album> Albums { get; set; }

}
```

FILE: Artist.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Chinook.Domain.Entities">
    <class name="Artist" table="Artist" schema="{{schema}}">
        <id name="Id" column="Id" type="Int32">
            <generator class="native" />
        </id>
        <property name="Name" not-null="false" type="String" length="120" />
        <bag name="Albums" inverse="true">
            <key column="ArtistId" />
            <one-to-many class="Album" />
        </bag>
    </class>
</hibernate-mapping>
```

FILE: Customer.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

public class Customer
{
    public virtual int Id { get; set; }

    public virtual string? Address { get; set; }

    public virtual string? City { get; set; }

    public virtual string? Company { get; set; }

    public virtual string? Country { get; set; }

    public virtual string Email { get; set; }

    public virtual string? Fax { get; set; }

    public virtual string FirstName { get; set; }

    public virtual string LastName { get; set; }

    public virtual string? Phone { get; set; }

    public virtual string? PostalCode { get; set; }

    public virtual string? State { get; set; }

    public virtual int? SupportRepId { get; set; }

    public virtual Employee SupportRep { get; set; }

    public virtual IList<Invoice> Invoices { get; set; }

}
```

FILE: Customer.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Chinook.Domain.Entities">
    <class name="Customer" table="Customer" schema="{{schema}}">
        <id name="Id" column="Id" type="Int32">
            <generator class="native" />
        </id>
        <property name="Address" not-null="false" type="String" length="70" />
        <property name="City" not-null="false" type="String" length="40" />
        <property name="Company" not-null="false" type="String" length="80" />
        <property name="Country" not-null="false" type="String" length="40" />
        <property name="Email" not-null="true" type="String" length="60" />
        <property name="Fax" not-null="false" type="String" length="24" />
        <property name="FirstName" not-null="true" type="String" length="40" />
        <property name="LastName" not-null="true" type="String" length="20" />
        <property name="Phone" not-null="false" type="String" length="24" />
        <property name="PostalCode" not-null="false" type="String" length="10" />
        <property name="State" not-null="false" type="String" length="40" />
        <property name="SupportRepId" insert="false" update="false" not-null="false" type="Int32" />
        <many-to-one name="SupportRep" class="Employee" column="SupportRepId" />
        <bag name="Invoices" inverse="true">
            <key column="CustomerId" />
            <one-to-many class="Invoice" />
        </bag>
    </class>
</hibernate-mapping>
```

FILE: Employee.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

public class Employee
{
    public virtual int Id { get; set; }

    public virtual string? Address { get; set; }

    public virtual DateTime? BirthDate { get; set; }

    public virtual string? City { get; set; }

    public virtual string? Country { get; set; }

    public virtual string? Email { get; set; }

    public virtual string? Fax { get; set; }

    public virtual string FirstName { get; set; }

    public virtual DateTime? HireDate { get; set; }

    public virtual string LastName { get; set; }

    public virtual string? Phone { get; set; }

    public virtual string? PostalCode { get; set; }

    public virtual string? State { get; set; }

    public virtual string? Title { get; set; }

    public virtual int? ReportsTo { get; set; }

    public virtual Employee ReportsToNavigation { get; set; }

    public virtual IList<Customer> Customers { get; set; }

    public virtual IList<Employee> InverseReportsToNavigation { get; set; }

}
```

FILE: Employee.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Chinook.Domain.Entities">
    <class name="Employee" table="Employee" schema="{{schema}}">
        <id name="Id" column="Id" type="Int32">
            <generator class="native" />
        </id>
        <property name="Address" not-null="false" type="String" length="70" />
        <property name="BirthDate" type="DateTime">
            <column name="BirthDate" not-null="false" precision="3" sql-type="datetime" />
        </property>
        <property name="City" not-null="false" type="String" length="40" />
        <property name="Country" not-null="false" type="String" length="40" />
        <property name="Email" not-null="false" type="String" length="60" />
        <property name="Fax" not-null="false" type="String" length="24" />
        <property name="FirstName" not-null="true" type="String" length="20" />
        <property name="HireDate" type="DateTime">
            <column name="HireDate" not-null="false" precision="3" sql-type="datetime" />
        </property>
        <property name="LastName" not-null="true" type="String" length="20" />
        <property name="Phone" not-null="false" type="String" length="24" />
        <property name="PostalCode" not-null="false" type="String" length="10" />
        <property name="State" not-null="false" type="String" length="40" />
        <property name="Title" not-null="false" type="String" length="30" />
        <property name="ReportsTo" insert="false" update="false" not-null="false" type="Int32" />
        <many-to-one name="ReportsToNavigation" class="Employee" column="ReportsTo" />
        <bag name="Customers" inverse="true">
            <key column="SupportRepId" />
            <one-to-many class="Customer" />
        </bag>
        <bag name="InverseReportsToNavigation" inverse="true">
            <key column="ReportsTo" />
            <one-to-many class="Employee" />
        </bag>
    </class>
</hibernate-mapping>
```

FILE: Genre.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

public class Genre
{
    public virtual int Id { get; set; }

    public virtual string? Name { get; set; }

    public virtual IList<Track> Tracks { get; set; }

}
```

FILE: Genre.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Chinook.Domain.Entities">
    <class name="Genre" table="Genre" schema="{{schema}}">
        <id name="Id" column="Id" type="Int32">
            <generator class="native" />
        </id>
        <property name="Name" not-null="false" type="String" length="120" />
        <bag name="Tracks">
            <key column="AlbumId" />
            <one-to-many class="Track" />
        </bag>
    </class>
</hibernate-mapping>
```

FILE: Invoice.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

public class Invoice
{
    public virtual int Id { get; set; }

    public virtual string? BillingAddress { get; set; }

    public virtual string? BillingCity { get; set; }

    public virtual string? BillingCountry { get; set; }

    public virtual string? BillingPostalCode { get; set; }

    public virtual string? BillingState { get; set; }

    public virtual DateTime InvoiceDate { get; set; }

    public virtual decimal Total { get; set; }

    public virtual int CustomerId { get; set; }

    public virtual Customer Customer { get; set; }

    public virtual IList<InvoiceLine> InvoiceLines { get; set; }

}
```

FILE: Invoice.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Chinook.Domain.Entities">
    <class name="Invoice" table="Invoice" schema="{{schema}}">
        <id name="Id" column="Id" type="Int32">
            <generator class="native" />
        </id>
        <property name="BillingAddress" not-null="false" type="String" length="70" />
        <property name="BillingCity" not-null="false" type="String" length="40" />
        <property name="BillingCountry" not-null="false" type="String" length="40" />
        <property name="BillingPostalCode" not-null="false" type="String" length="10" />
        <property name="BillingState" not-null="false" type="String" length="40" />
        <property name="InvoiceDate" type="DateTime">
            <column name="InvoiceDate" not-null="true" precision="3" sql-type="datetime" />
        </property>
        <property name="Total" not-null="true" type="Decimal" precision="10" scale="2" />
        <property name="CustomerId" insert="false" update="false" not-null="true" type="Int32" />
        <many-to-one name="Customer" class="Customer" column="CustomerId" />
        <bag name="InvoiceLines" inverse="true">
            <key column="InvoiceId" />
            <one-to-many class="InvoiceLine" />
        </bag>
    </class>
</hibernate-mapping>
```

FILE: InvoiceLine.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

public class InvoiceLine
{
    public virtual int Id { get; set; }

    public virtual decimal UnitPrice { get; set; }

    public virtual int InvoiceId { get; set; }

    public virtual int TrackId { get; set; }

    public virtual int Quantity { get; set; }

    public virtual Invoice Invoice { get; set; }

    public virtual Track Track { get; set; }

}
```

FILE: InvoiceLine.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Chinook.Domain.Entities">
    <class name="InvoiceLine" table="InvoiceLine" schema="{{schema}}">
        <id name="Id" column="Id" type="Int32">
            <generator class="native" />
        </id>
        <property name="UnitPrice" not-null="true" type="Decimal" precision="10" scale="2" />
        <property name="InvoiceId" insert="false" update="false" not-null="true" type="Int32" />
        <property name="TrackId" insert="false" update="false" not-null="true" type="Int32" />
        <property name="Quantity" not-null="true" type="Int32" />
        <many-to-one name="Invoice" class="Invoice" column="InvoiceId" />
        <many-to-one name="Track" class="Track" column="TrackId" />
    </class>
</hibernate-mapping>
```

FILE: MediaType.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

public class MediaType
{
    public virtual int Id { get; set; }

    public virtual string? Name { get; set; }

    public virtual IList<Track> Tracks { get; set; }

}
```

FILE: MediaType.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Chinook.Domain.Entities">
    <class name="MediaType" table="MediaType" schema="{{schema}}">
        <id name="Id" column="Id" type="Int32">
            <generator class="native" />
        </id>
        <property name="Name" not-null="false" type="String" length="120" />
        <bag name="Tracks">
            <key column="AlbumId" />
            <one-to-many class="Track" />
        </bag>
    </class>
</hibernate-mapping>
```

FILE: Playlist.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

public class Playlist
{
    public virtual int Id { get; set; }

    public virtual string? Name { get; set; }

    public virtual IList<PlaylistTrack> PlaylistTracks { get; set; }

}
```

FILE: Playlist.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Chinook.Domain.Entities">
    <class name="Playlist" table="Playlist" schema="{{schema}}">
        <id name="Id" column="Id" type="Int32">
            <generator class="native" />
        </id>
        <property name="Name" not-null="false" type="String" length="120" />
        <bag name="PlaylistTracks" inverse="true">
            <key column="PlaylistId" />
            <one-to-many class="PlaylistTrack" />
        </bag>
    </class>
</hibernate-mapping>
```

FILE: PlaylistTrack.cs | CSharpEntity
```csharp
using System;

namespace Chinook.Domain.Entities;

[Serializable]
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

        return Equals(PlaylistId, other.PlaylistId)
            && Equals(TrackId, other.TrackId);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(PlaylistId, TrackId);
    }

}
```

FILE: PlaylistTrack.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Chinook.Domain.Entities">
    <class name="PlaylistTrack" table="PlaylistTrack" schema="{{schema}}">
        <composite-id>
            <key-property name="PlaylistId" column="PlaylistId" type="Int32" />
            <key-property name="TrackId" column="TrackId" type="Int32" />
        </composite-id>
        <many-to-one name="Playlist" class="Playlist" column="PlaylistId" insert="false" update="false" />
        <many-to-one name="Track" class="Track" column="TrackId" insert="false" update="false" />
    </class>
</hibernate-mapping>
```

FILE: Track.cs | CSharpEntity
```csharp
namespace Chinook.Domain.Entities;

public class Track
{
    public virtual int Id { get; set; }

    public virtual string? Composer { get; set; }

    public virtual string Name { get; set; }

    public virtual decimal UnitPrice { get; set; }

    public virtual int? AlbumId { get; set; }

    public virtual int MediaTypeId { get; set; }

    public virtual int? GenreId { get; set; }

    public virtual int Milliseconds { get; set; }

    public virtual int? Bytes { get; set; }

    public virtual Album? Album { get; set; }

    public virtual Genre? Genre { get; set; }

    public virtual MediaType? MediaType { get; set; }

    public virtual IList<InvoiceLine> InvoiceLines { get; set; }

    public virtual IList<PlaylistTrack> PlaylistTracks { get; set; }

}
```

FILE: Track.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Chinook.Domain.Entities">
    <class name="Track" table="Track" schema="{{schema}}">
        <id name="Id" column="Id" type="Int32">
            <generator class="native" />
        </id>
        <property name="Composer" not-null="false" type="String" length="220" />
        <property name="Name" not-null="true" type="String" length="200" />
        <property name="UnitPrice" not-null="true" type="Decimal" precision="10" scale="2" />
        <property name="AlbumId" insert="false" update="false" not-null="false" type="Int32" />
        <property name="MediaTypeId" insert="false" update="false" not-null="true" type="Int32" />
        <property name="GenreId" insert="false" update="false" not-null="false" type="Int32" />
        <property name="Milliseconds" not-null="true" type="Int32" />
        <property name="Bytes" not-null="false" type="Int32" />
        <many-to-one name="Album" class="Album" column="AlbumId" />
        <many-to-one name="Genre" class="Genre" column="GenreId" />
        <many-to-one name="MediaType" class="MediaType" column="MediaTypeId" />
        <bag name="InvoiceLines">
            <key column="InvoiceId" />
            <one-to-many class="InvoiceLine" />
        </bag>
        <bag name="PlaylistTracks">
            <key column="PlaylistId" />
            <one-to-many class="PlaylistTrack" />
        </bag>
    </class>
</hibernate-mapping>
```

FILE: GetAllQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetAllQuery
{
public static IQuery GetAll(ISession session)
{
    return session.CreateQuery(
        """
        from Album a
        """);
}
}
```

FILE: HqlQuery.hql | HqlQuery
```hql
from Album a
```

FILE: GetAllLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetAllLinqQuery
{
public static IQueryable<Album> GetAll(ISession session)
{
    return session.Query<Album>();
}
}
```

FILE: GetByIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetByIdQuery
{
public static IQuery GetById(ISession session, int id)
{
    return session.CreateQuery(
        """
        from Album a2
        where a2.Id = :id
        """)
        .SetParameter("id", id)
        .SetMaxResults(1);
}
}
```

FILE: HqlQuery2.hql | HqlQuery
```hql
from Album a2
where a2.Id = :id
```

FILE: GetByIdLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetByIdLinqQuery
{
public static IQueryable<Album> GetById(ISession session, int id)
{
    return session.Query<Album>()
        .Where(a2 => a2.Id == id)
        .Take(1);
}
}
```

FILE: GetByArtistIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetByArtistIdQuery
{
public static IQuery GetByArtistId(ISession session, int id)
{
    return session.CreateQuery(
        """
        from Album a
        where a.ArtistId = :id
        """)
        .SetParameter("id", id);
}
}
```

FILE: HqlQuery3.hql | HqlQuery
```hql
from Album a
where a.ArtistId = :id
```

FILE: GetByArtistIdLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetByArtistIdLinqQuery
{
public static IQueryable<Album> GetByArtistId(ISession session, int id)
{
    return session.Query<Album>()
        .Where(a => a.ArtistId == id);
}
}
```

FILE: GetAll02Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetAll02Query
{
public static IQuery GetAll02(ISession session)
{
    return session.CreateQuery(
        """
        from Artist a
        """);
}
}
```

FILE: HqlQuery4.hql | HqlQuery
```hql
from Artist a
```

FILE: GetAll02LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetAll02LinqQuery
{
public static IQueryable<Artist> GetAll02(ISession session)
{
    return session.Query<Artist>();
}
}
```

FILE: GetById02Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetById02Query
{
public static IQuery GetById02(ISession session, int id)
{
    return session.CreateQuery(
        """
        from Artist a2
        where a2.Id = :id
        """)
        .SetParameter("id", id)
        .SetMaxResults(1);
}
}
```

FILE: HqlQuery5.hql | HqlQuery
```hql
from Artist a2
where a2.Id = :id
```

FILE: GetById02LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetById02LinqQuery
{
public static IQueryable<Artist> GetById02(ISession session, int id)
{
    return session.Query<Artist>()
        .Where(a2 => a2.Id == id)
        .Take(1);
}
}
```

FILE: GetAll03Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetAll03Query
{
public static IQuery GetAll03(ISession session)
{
    return session.CreateQuery(
        """
        from Customer c
        """);
}
}
```

FILE: HqlQuery6.hql | HqlQuery
```hql
from Customer c
```

FILE: GetAll03LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetAll03LinqQuery
{
public static IQueryable<Customer> GetAll03(ISession session)
{
    return session.Query<Customer>();
}
}
```

FILE: GetById03Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetById03Query
{
public static IQuery GetById03(ISession session, int id)
{
    return session.CreateQuery(
        """
        from Customer c2
        where c2.Id = :id
        """)
        .SetParameter("id", id)
        .SetMaxResults(1);
}
}
```

FILE: HqlQuery7.hql | HqlQuery
```hql
from Customer c2
where c2.Id = :id
```

FILE: GetById03LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetById03LinqQuery
{
public static IQueryable<Customer> GetById03(ISession session, int id)
{
    return session.Query<Customer>()
        .Where(c2 => c2.Id == id)
        .Take(1);
}
}
```

FILE: GetBySupportRepIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetBySupportRepIdQuery
{
public static IQuery GetBySupportRepId(ISession session, int id)
{
    return session.CreateQuery(
        """
        from Customer a
        where a.SupportRepId = :id
        """)
        .SetParameter("id", id);
}
}
```

FILE: HqlQuery8.hql | HqlQuery
```hql
from Customer a
where a.SupportRepId = :id
```

FILE: GetBySupportRepIdLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetBySupportRepIdLinqQuery
{
public static IQueryable<Customer> GetBySupportRepId(ISession session, int id)
{
    return session.Query<Customer>()
        .Where(a => a.SupportRepId == id);
}
}
```

FILE: GetAll04Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetAll04Query
{
public static IQuery GetAll04(ISession session)
{
    return session.CreateQuery(
        """
        from Employee e
        """);
}
}
```

FILE: HqlQuery9.hql | HqlQuery
```hql
from Employee e
```

FILE: GetAll04LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetAll04LinqQuery
{
public static IQueryable<Employee> GetAll04(ISession session)
{
    return session.Query<Employee>();
}
}
```

FILE: GetById04Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetById04Query
{
public static IQuery GetById04(ISession session, int id)
{
    return session.CreateQuery(
        """
        from Employee e2
        where e2.Id = :id
        """)
        .SetParameter("id", id)
        .SetMaxResults(1);
}
}
```

FILE: HqlQuery10.hql | HqlQuery
```hql
from Employee e2
where e2.Id = :id
```

FILE: GetById04LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetById04LinqQuery
{
public static IQueryable<Employee> GetById04(ISession session, int id)
{
    return session.Query<Employee>()
        .Where(e2 => e2.Id == id)
        .Take(1);
}
}
```

FILE: GetReportsToQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetReportsToQuery
{
public static IQuery GetReportsTo(ISession session, int id)
{
    return session.CreateQuery(
        """
        from Employee e
        where e.Id = :id
        """)
        .SetParameter("id", id)
        .SetMaxResults(1);
}
}
```

FILE: HqlQuery11.hql | HqlQuery
```hql
from Employee e
where e.Id = :id
```

FILE: GetReportsToLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetReportsToLinqQuery
{
public static IQueryable<Employee> GetReportsTo(ISession session, int id)
{
    return session.Query<Employee>()
        .Where(e => e.Id == id)
        .Take(1);
}
}
```

FILE: GetDirectReportsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetDirectReportsQuery
{
public static IQuery GetDirectReports(ISession session, int id)
{
    return session.CreateQuery(
        """
        from Employee e
        where e.ReportsTo = :id
        """)
        .SetParameter("id", id);
}
}
```

FILE: HqlQuery12.hql | HqlQuery
```hql
from Employee e
where e.ReportsTo = :id
```

FILE: GetDirectReportsLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetDirectReportsLinqQuery
{
public static IQueryable<Employee> GetDirectReports(ISession session, int id)
{
    return session.Query<Employee>()
        .Where(e => e.ReportsTo == id);
}
}
```

FILE: GetAll05Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetAll05Query
{
public static IQuery GetAll05(ISession session)
{
    return session.CreateQuery(
        """
        from Genre g
        """);
}
}
```

FILE: HqlQuery13.hql | HqlQuery
```hql
from Genre g
```

FILE: GetAll05LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetAll05LinqQuery
{
public static IQueryable<Genre> GetAll05(ISession session)
{
    return session.Query<Genre>();
}
}
```

FILE: GetById05Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetById05Query
{
public static IQuery GetById05(ISession session, int id)
{
    return session.CreateQuery(
        """
        from Genre g2
        where g2.Id = :id
        """)
        .SetParameter("id", id)
        .SetMaxResults(1);
}
}
```

FILE: HqlQuery14.hql | HqlQuery
```hql
from Genre g2
where g2.Id = :id
```

FILE: GetById05LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetById05LinqQuery
{
public static IQueryable<Genre> GetById05(ISession session, int id)
{
    return session.Query<Genre>()
        .Where(g2 => g2.Id == id)
        .Take(1);
}
}
```

FILE: GetAll06Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetAll06Query
{
public static IQuery GetAll06(ISession session)
{
    return session.CreateQuery(
        """
        from InvoiceLine i
        """);
}
}
```

FILE: HqlQuery15.hql | HqlQuery
```hql
from InvoiceLine i
```

FILE: GetAll06LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetAll06LinqQuery
{
public static IQueryable<InvoiceLine> GetAll06(ISession session)
{
    return session.Query<InvoiceLine>();
}
}
```

FILE: GetById06Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetById06Query
{
public static IQuery GetById06(ISession session, int id)
{
    return session.CreateQuery(
        """
        from InvoiceLine i2
        where i2.Id = :id
        """)
        .SetParameter("id", id)
        .SetMaxResults(1);
}
}
```

FILE: HqlQuery16.hql | HqlQuery
```hql
from InvoiceLine i2
where i2.Id = :id
```

FILE: GetById06LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetById06LinqQuery
{
public static IQueryable<InvoiceLine> GetById06(ISession session, int id)
{
    return session.Query<InvoiceLine>()
        .Where(i2 => i2.Id == id)
        .Take(1);
}
}
```

FILE: GetByInvoiceIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetByInvoiceIdQuery
{
public static IQuery GetByInvoiceId(ISession session, int id)
{
    return session.CreateQuery(
        """
        from InvoiceLine a
        where a.InvoiceId = :id
        """)
        .SetParameter("id", id);
}
}
```

FILE: HqlQuery17.hql | HqlQuery
```hql
from InvoiceLine a
where a.InvoiceId = :id
```

FILE: GetByInvoiceIdLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetByInvoiceIdLinqQuery
{
public static IQueryable<InvoiceLine> GetByInvoiceId(ISession session, int id)
{
    return session.Query<InvoiceLine>()
        .Where(a => a.InvoiceId == id);
}
}
```

FILE: GetByTrackIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetByTrackIdQuery
{
public static IQuery GetByTrackId(ISession session, int id)
{
    return session.CreateQuery(
        """
        from InvoiceLine a
        where a.TrackId = :id
        """)
        .SetParameter("id", id);
}
}
```

FILE: HqlQuery18.hql | HqlQuery
```hql
from InvoiceLine a
where a.TrackId = :id
```

FILE: GetByTrackIdLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetByTrackIdLinqQuery
{
public static IQueryable<InvoiceLine> GetByTrackId(ISession session, int id)
{
    return session.Query<InvoiceLine>()
        .Where(a => a.TrackId == id);
}
}
```

FILE: GetAll07Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetAll07Query
{
public static IQuery GetAll07(ISession session)
{
    return session.CreateQuery(
        """
        from Invoice i
        """);
}
}
```

FILE: HqlQuery19.hql | HqlQuery
```hql
from Invoice i
```

FILE: GetAll07LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetAll07LinqQuery
{
public static IQueryable<Invoice> GetAll07(ISession session)
{
    return session.Query<Invoice>();
}
}
```

FILE: GetById07Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetById07Query
{
public static IQuery GetById07(ISession session, int id)
{
    return session.CreateQuery(
        """
        from Invoice i2
        where i2.Id = :id
        """)
        .SetParameter("id", id)
        .SetMaxResults(1);
}
}
```

FILE: HqlQuery20.hql | HqlQuery
```hql
from Invoice i2
where i2.Id = :id
```

FILE: GetById07LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetById07LinqQuery
{
public static IQueryable<Invoice> GetById07(ISession session, int id)
{
    return session.Query<Invoice>()
        .Where(i2 => i2.Id == id)
        .Take(1);
}
}
```

FILE: GetByEmployeeIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetByEmployeeIdQuery
{
public static IQuery GetByEmployeeId(ISession session)
{
    return session.CreateQuery(
        """
        from Invoice i
        where exists (from Customer c where c.Id = i.CustomerId and c.SupportRepId = 5)
        """);
}
}
```

FILE: HqlQuery21.hql | HqlQuery
```hql
from Invoice i
where exists (from Customer c where c.Id = i.CustomerId and c.SupportRepId = 5)
```

FILE: GetByEmployeeIdLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetByEmployeeIdLinqQuery
{
public static IQueryable<Invoice> GetByEmployeeId(ISession session)
{
    return session.Query<Invoice>()
        .Where(i => session.Query<Customer>().Where(c => c.Id == i.CustomerId && c.SupportRepId == 5).Any());
}
}
```

FILE: GetByCustomerIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetByCustomerIdQuery
{
public static IQuery GetByCustomerId(ISession session, int id)
{
    return session.CreateQuery(
        """
        from Invoice i
        where i.CustomerId = :id
        """)
        .SetParameter("id", id);
}
}
```

FILE: HqlQuery22.hql | HqlQuery
```hql
from Invoice i
where i.CustomerId = :id
```

FILE: GetByCustomerIdLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetByCustomerIdLinqQuery
{
public static IQueryable<Invoice> GetByCustomerId(ISession session, int id)
{
    return session.Query<Invoice>()
        .Where(i => i.CustomerId == id);
}
}
```

FILE: GetAll08Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetAll08Query
{
public static IQuery GetAll08(ISession session)
{
    return session.CreateQuery(
        """
        from MediaType m
        """);
}
}
```

FILE: HqlQuery23.hql | HqlQuery
```hql
from MediaType m
```

FILE: GetAll08LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetAll08LinqQuery
{
public static IQueryable<MediaType> GetAll08(ISession session)
{
    return session.Query<MediaType>();
}
}
```

FILE: GetById08Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetById08Query
{
public static IQuery GetById08(ISession session, int id)
{
    return session.CreateQuery(
        """
        from MediaType m2
        where m2.Id = :id
        """)
        .SetParameter("id", id)
        .SetMaxResults(1);
}
}
```

FILE: HqlQuery24.hql | HqlQuery
```hql
from MediaType m2
where m2.Id = :id
```

FILE: GetById08LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetById08LinqQuery
{
public static IQueryable<MediaType> GetById08(ISession session, int id)
{
    return session.Query<MediaType>()
        .Where(m2 => m2.Id == id)
        .Take(1);
}
}
```

FILE: GetAll09Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetAll09Query
{
public static IQuery GetAll09(ISession session)
{
    return session.CreateQuery(
        """
        from Playlist p
        """);
}
}
```

FILE: HqlQuery25.hql | HqlQuery
```hql
from Playlist p
```

FILE: GetAll09LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetAll09LinqQuery
{
public static IQueryable<Playlist> GetAll09(ISession session)
{
    return session.Query<Playlist>();
}
}
```

FILE: GetById09Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetById09Query
{
public static IQuery GetById09(ISession session, int id)
{
    return session.CreateQuery(
        """
        from Playlist p2
        where p2.Id = :id
        """)
        .SetParameter("id", id)
        .SetMaxResults(1);
}
}
```

FILE: HqlQuery26.hql | HqlQuery
```hql
from Playlist p2
where p2.Id = :id
```

FILE: GetById09LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetById09LinqQuery
{
public static IQueryable<Playlist> GetById09(ISession session, int id)
{
    return session.Query<Playlist>()
        .Where(p2 => p2.Id == id)
        .Take(1);
}
}
```

FILE: GetByTrackId02Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetByTrackId02Query
{
public static IQuery GetByTrackId02(ISession session, int id)
{
    return session.CreateQuery(
        """
        from Playlist c
        where exists (from PlaylistTrack o where o.PlaylistId = c.Id and o.TrackId = :id)
        """)
        .SetParameter("id", id);
}
}
```

FILE: HqlQuery27.hql | HqlQuery
```hql
from Playlist c
where exists (from PlaylistTrack o where o.PlaylistId = c.Id and o.TrackId = :id)
```

FILE: GetByTrackId02LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetByTrackId02LinqQuery
{
public static IQueryable<Playlist> GetByTrackId02(ISession session, int id)
{
    return session.Query<Playlist>()
        .Where(c => session.Query<PlaylistTrack>().Where(o => o.PlaylistId == c.Id && o.TrackId == id).Any());
}
}
```

FILE: GetAll10Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetAll10Query
{
public static IQuery GetAll10(ISession session)
{
    return session.CreateQuery(
        """
        from Track t
        """);
}
}
```

FILE: HqlQuery28.hql | HqlQuery
```hql
from Track t
```

FILE: GetAll10LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetAll10LinqQuery
{
public static IQueryable<Track> GetAll10(ISession session)
{
    return session.Query<Track>();
}
}
```

FILE: GetById10Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetById10Query
{
public static IQuery GetById10(ISession session, int id)
{
    return session.CreateQuery(
        """
        from Track t2
        where t2.Id = :id
        """)
        .SetParameter("id", id)
        .SetMaxResults(1);
}
}
```

FILE: HqlQuery29.hql | HqlQuery
```hql
from Track t2
where t2.Id = :id
```

FILE: GetById10LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetById10LinqQuery
{
public static IQueryable<Track> GetById10(ISession session, int id)
{
    return session.Query<Track>()
        .Where(t2 => t2.Id == id)
        .Take(1);
}
}
```

FILE: GetByAlbumIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetByAlbumIdQuery
{
public static IQuery GetByAlbumId(ISession session, int id)
{
    return session.CreateQuery(
        """
        from Track a
        where a.AlbumId = :id
        """)
        .SetParameter("id", id);
}
}
```

FILE: HqlQuery30.hql | HqlQuery
```hql
from Track a
where a.AlbumId = :id
```

FILE: GetByAlbumIdLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetByAlbumIdLinqQuery
{
public static IQueryable<Track> GetByAlbumId(ISession session, int id)
{
    return session.Query<Track>()
        .Where(a => a.AlbumId == id);
}
}
```

FILE: GetByGenreIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetByGenreIdQuery
{
public static IQuery GetByGenreId(ISession session, int id)
{
    return session.CreateQuery(
        """
        from Track a
        where a.GenreId = :id
        """)
        .SetParameter("id", id);
}
}
```

FILE: HqlQuery31.hql | HqlQuery
```hql
from Track a
where a.GenreId = :id
```

FILE: GetByGenreIdLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetByGenreIdLinqQuery
{
public static IQueryable<Track> GetByGenreId(ISession session, int id)
{
    return session.Query<Track>()
        .Where(a => a.GenreId == id);
}
}
```

FILE: GetByMediaTypeIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetByMediaTypeIdQuery
{
public static IQuery GetByMediaTypeId(ISession session, int id)
{
    return session.CreateQuery(
        """
        from Track a
        where a.MediaTypeId = :id
        """)
        .SetParameter("id", id);
}
}
```

FILE: HqlQuery32.hql | HqlQuery
```hql
from Track a
where a.MediaTypeId = :id
```

FILE: GetByMediaTypeIdLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetByMediaTypeIdLinqQuery
{
public static IQueryable<Track> GetByMediaTypeId(ISession session, int id)
{
    return session.Query<Track>()
        .Where(a => a.MediaTypeId == id);
}
}
```

FILE: GetByPlaylistIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetByPlaylistIdQuery
{
public static IQuery GetByPlaylistId(ISession session, int id)
{
    return session.CreateQuery(
        """
        from Track t
        where exists (from PlaylistTrack p where p.TrackId = t.Id and p.PlaylistId = :id)
        """)
        .SetParameter("id", id);
}
}
```

FILE: HqlQuery33.hql | HqlQuery
```hql
from Track t
where exists (from PlaylistTrack p where p.TrackId = t.Id and p.PlaylistId = :id)
```

FILE: GetByPlaylistIdLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetByPlaylistIdLinqQuery
{
public static IQueryable<Track> GetByPlaylistId(ISession session, int id)
{
    return session.Query<Track>()
        .Where(t => session.Query<PlaylistTrack>().Where(p => p.TrackId == t.Id && p.PlaylistId == id).Any());
}
}
```

FILE: GetByArtistId02Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetByArtistId02Query
{
public static IQuery GetByArtistId02(ISession session)
{
    return session.CreateQuery(
        """
        from Track t
        where exists (from Album a where a.Id = t.AlbumId and a.ArtistId = 5)
        """);
}
}
```

FILE: HqlQuery34.hql | HqlQuery
```hql
from Track t
where exists (from Album a where a.Id = t.AlbumId and a.ArtistId = 5)
```

FILE: GetByArtistId02LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetByArtistId02LinqQuery
{
public static IQueryable<Track> GetByArtistId02(ISession session)
{
    return session.Query<Track>()
        .Where(t => session.Query<Album>().Where(a => a.Id == t.AlbumId && a.ArtistId == 5).Any());
}
}
```

FILE: GetByInvoiceId02Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetByInvoiceId02Query
{
public static IQuery GetByInvoiceId02(ISession session, int id)
{
    return session.CreateQuery(
        """
        from Track c
        where exists (from InvoiceLine o where o.InvoiceId = c.Id and o.InvoiceId = :id)
        """)
        .SetParameter("id", id);
}
}
```

FILE: HqlQuery35.hql | HqlQuery
```hql
from Track c
where exists (from InvoiceLine o where o.InvoiceId = c.Id and o.InvoiceId = :id)
```

FILE: GetByInvoiceId02LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetByInvoiceId02LinqQuery
{
public static IQueryable<Track> GetByInvoiceId02(ISession session, int id)
{
    return session.Query<Track>()
        .Where(c => session.Query<InvoiceLine>().Where(o => o.InvoiceId == c.Id && o.InvoiceId == id).Any());
}
}
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Reached"
  ],
  "assumptions": [
    "Loss (unit ChinookContext.cs, artifact CSharp): The call HasAnnotation(…) is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (Album, unit ChinookContext.cs, artifact CSharp): The index over (ArtistId) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Album, unit ChinookContext.cs, artifact CSharp): The index over (Id) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Album.Artist, unit ChinookContext.cs, artifact CSharp): The call OnDelete(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (Album.Artist, unit ChinookContext.cs, artifact CSharp): The call HasConstraintName(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (Artist, unit ChinookContext.cs, artifact CSharp): The index over (Id) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Customer, unit ChinookContext.cs, artifact CSharp): The index over (SupportRepId) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Customer, unit ChinookContext.cs, artifact CSharp): The index over (Id) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Customer.SupportRep, unit ChinookContext.cs, artifact CSharp): The call HasConstraintName(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (Employee, unit ChinookContext.cs, artifact CSharp): The index over (ReportsTo) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Employee, unit ChinookContext.cs, artifact CSharp): The index over (Id) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Employee.ReportsToNavigation, unit ChinookContext.cs, artifact CSharp): The call HasConstraintName(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (Genre, unit ChinookContext.cs, artifact CSharp): The index over (Id) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Invoice, unit ChinookContext.cs, artifact CSharp): The index over (CustomerId) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Invoice, unit ChinookContext.cs, artifact CSharp): The index over (Id) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Invoice.Customer, unit ChinookContext.cs, artifact CSharp): The call OnDelete(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (Invoice.Customer, unit ChinookContext.cs, artifact CSharp): The call HasConstraintName(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (InvoiceLine, unit ChinookContext.cs, artifact CSharp): The index over (InvoiceId) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (InvoiceLine, unit ChinookContext.cs, artifact CSharp): The index over (TrackId) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (InvoiceLine, unit ChinookContext.cs, artifact CSharp): The index over (Id) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (InvoiceLine.Invoice, unit ChinookContext.cs, artifact CSharp): The call OnDelete(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (InvoiceLine.Invoice, unit ChinookContext.cs, artifact CSharp): The call HasConstraintName(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (InvoiceLine.Track, unit ChinookContext.cs, artifact CSharp): The call OnDelete(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (InvoiceLine.Track, unit ChinookContext.cs, artifact CSharp): The call HasConstraintName(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (MediaType, unit ChinookContext.cs, artifact CSharp): The index over (Id) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Playlist, unit ChinookContext.cs, artifact CSharp): The index over (Id) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (PlaylistTrack, unit ChinookContext.cs, artifact CSharp): The call HasName(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (PlaylistTrack, unit ChinookContext.cs, artifact CSharp): The index over (PlaylistId) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (PlaylistTrack, unit ChinookContext.cs, artifact CSharp): The index over (TrackId) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (PlaylistTrack, unit ChinookContext.cs, artifact CSharp): The index over (PlaylistId) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (PlaylistTrack.Playlist, unit ChinookContext.cs, artifact CSharp): The call OnDelete(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (PlaylistTrack.Playlist, unit ChinookContext.cs, artifact CSharp): The call HasConstraintName(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (PlaylistTrack.Track, unit ChinookContext.cs, artifact CSharp): The call OnDelete(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (PlaylistTrack.Track, unit ChinookContext.cs, artifact CSharp): The call HasConstraintName(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (Track, unit ChinookContext.cs, artifact CSharp): The index over (AlbumId) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Track, unit ChinookContext.cs, artifact CSharp): The index over (GenreId) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Track, unit ChinookContext.cs, artifact CSharp): The index over (MediaTypeId) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Track, unit ChinookContext.cs, artifact CSharp): The index over (Id) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Track.Album, unit ChinookContext.cs, artifact CSharp): The call HasConstraintName(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (Track.Genre, unit ChinookContext.cs, artifact CSharp): The call HasConstraintName(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (Track.MediaType, unit ChinookContext.cs, artifact CSharp): The call OnDelete(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (Track.MediaType, unit ChinookContext.cs, artifact CSharp): The call HasConstraintName(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (unit ChinookContext.cs, artifact CSharp): The statement 'OnModelCreatingPartial(modelBuilder);' in OnModelCreating of 'ChinookContext' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Convention (unit AlbumRepository.cs, artifact CSharp): The class 'AlbumRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit ArtistRepository.cs, artifact CSharp): The class 'ArtistRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Loss (unit ChinookContext.cs, artifact CSharp): The class 'ChinookContext' is the EF Core context, not an entity; its DbSet properties and OnModelCreating are read as configuration (decision 132), and the class itself is not carried into the output.",
    "Convention (unit CustomerRepository.cs, artifact CSharp): The class 'CustomerRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit EmployeeRepository.cs, artifact CSharp): The class 'EmployeeRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GenreRepository.cs, artifact CSharp): The class 'GenreRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit InvoiceLineRepository.cs, artifact CSharp): The class 'InvoiceLineRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit InvoiceRepository.cs, artifact CSharp): The class 'InvoiceRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit MediaTypeRepository.cs, artifact CSharp): The class 'MediaTypeRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit PlaylistRepository.cs, artifact CSharp): The class 'PlaylistRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit TrackRepository.cs, artifact CSharp): The class 'TrackRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Supplied (Album): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Album.Title): Database type VarChar supplied by the database catalog from '{{schema}}.Album'.",
    "Supplied (Album.Id): Database type Integer supplied by the database catalog from '{{schema}}.Album'.",
    "Supplied (Album.ArtistId): Database type Integer supplied by the database catalog from '{{schema}}.Album'.",
    "Conflict (Album.Id): The source states the strategy Auto, the catalog column 'Id' is not an IDENTITY column of '{{schema}}.Album'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (Artist): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Artist.Name): Database type VarChar supplied by the database catalog from '{{schema}}.Artist'.",
    "Supplied (Artist.Id): Database type Integer supplied by the database catalog from '{{schema}}.Artist'.",
    "Conflict (Artist.Id): The source states the strategy Auto, the catalog column 'Id' is not an IDENTITY column of '{{schema}}.Artist'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (Customer): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Customer.Address): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.City): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Company): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Country): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Email): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Fax): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.FirstName): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.LastName): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Phone): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.PostalCode): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.State): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Id): Database type Integer supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.SupportRepId): Database type Integer supplied by the database catalog from '{{schema}}.Customer'.",
    "Conflict (Customer.Id): The source states the strategy Auto, the catalog column 'Id' is not an IDENTITY column of '{{schema}}.Customer'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (Employee): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Employee.Address): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.City): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Country): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Email): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Fax): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.FirstName): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.LastName): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Phone): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.PostalCode): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.State): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Title): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Id): Database type Integer supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.ReportsTo): Database type Integer supplied by the database catalog from '{{schema}}.Employee'.",
    "Conflict (Employee.Id): The source states the strategy Auto, the catalog column 'Id' is not an IDENTITY column of '{{schema}}.Employee'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (Genre): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Genre.Name): Database type VarChar supplied by the database catalog from '{{schema}}.Genre'.",
    "Supplied (Genre.Id): Database type Integer supplied by the database catalog from '{{schema}}.Genre'.",
    "Conflict (Genre.Id): The source states the strategy Auto, the catalog column 'Id' is not an IDENTITY column of '{{schema}}.Genre'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (Invoice): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Invoice.BillingAddress): Database type VarChar supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingCity): Database type VarChar supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingCountry): Database type VarChar supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingPostalCode): Database type VarChar supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingState): Database type VarChar supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.Id): Database type Integer supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.CustomerId): Database type Integer supplied by the database catalog from '{{schema}}.Invoice'.",
    "Conflict (Invoice.Id): The source states the strategy Auto, the catalog column 'Id' is not an IDENTITY column of '{{schema}}.Invoice'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (InvoiceLine): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (InvoiceLine.Id): Database type Integer supplied by the database catalog from '{{schema}}.InvoiceLine'.",
    "Supplied (InvoiceLine.InvoiceId): Database type Integer supplied by the database catalog from '{{schema}}.InvoiceLine'.",
    "Supplied (InvoiceLine.TrackId): Database type Integer supplied by the database catalog from '{{schema}}.InvoiceLine'.",
    "Supplied (InvoiceLine.Quantity): Database type Integer supplied by the database catalog from '{{schema}}.InvoiceLine'.",
    "Conflict (InvoiceLine.Id): The source states the strategy Auto, the catalog column 'Id' is not an IDENTITY column of '{{schema}}.InvoiceLine'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (MediaType): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (MediaType.Name): Database type VarChar supplied by the database catalog from '{{schema}}.MediaType'.",
    "Supplied (MediaType.Id): Database type Integer supplied by the database catalog from '{{schema}}.MediaType'.",
    "Conflict (MediaType.Id): The source states the strategy Auto, the catalog column 'Id' is not an IDENTITY column of '{{schema}}.MediaType'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (Playlist): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Playlist.Name): Database type VarChar supplied by the database catalog from '{{schema}}.Playlist'.",
    "Supplied (Playlist.Id): Database type Integer supplied by the database catalog from '{{schema}}.Playlist'.",
    "Conflict (Playlist.Id): The source states the strategy Auto, the catalog column 'Id' is not an IDENTITY column of '{{schema}}.Playlist'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (PlaylistTrack): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (PlaylistTrack.PlaylistId): Database type Integer supplied by the database catalog from '{{schema}}.PlaylistTrack'.",
    "Supplied (PlaylistTrack.TrackId): Database type Integer supplied by the database catalog from '{{schema}}.PlaylistTrack'.",
    "Supplied (Track): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Track.Composer): Database type VarChar supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.Name): Database type VarChar supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.Id): Database type Integer supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.AlbumId): Database type Integer supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.MediaTypeId): Database type Integer supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.GenreId): Database type Integer supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.Milliseconds): Database type Integer supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.Bytes): Database type Integer supplied by the database catalog from '{{schema}}.Track'.",
    "Conflict (Track.Id): The source states the strategy Auto, the catalog column 'Id' is not an IDENTITY column of '{{schema}}.Track'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (PlaylistTrack): The whole primary key of '{{schema}}.PlaylistTrack' consists of two foreign keys, so the entity is marked as a junction table (decisions 005 and 015).",
    "Conflict (Track.InvoiceLines): The source states key columns for the collection towards 'InvoiceLine' that do not match the catalog's FK_InvoiceLineTrackId (TrackId). The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Conflict (Track.PlaylistTracks): The source states key columns for the collection towards 'PlaylistTrack' that do not match the catalog's FK_PlaylistTrackTrackId (TrackId). The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Conflict (Genre.Tracks): The source states key columns for the collection towards 'Track' that do not match the catalog's FK_TrackGenreId (GenreId). The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Conflict (MediaType.Tracks): The source states key columns for the collection towards 'Track' that do not match the catalog's FK_TrackMediaTypeId (MediaTypeId). The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Loss (Album): The class Album lists IConvertModel<Album, AlbumApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Album inherits from it - properties, possibly the key - the conversion does not see, and Album is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (Artist): The class Artist lists IConvertModel<Artist, ArtistApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Artist inherits from it - properties, possibly the key - the conversion does not see, and Artist is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (Customer): The class Customer lists IConvertModel<Customer, CustomerApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Customer inherits from it - properties, possibly the key - the conversion does not see, and Customer is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (Employee): The class Employee lists IConvertModel<Employee, EmployeeApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Employee inherits from it - properties, possibly the key - the conversion does not see, and Employee is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (Genre): The class Genre lists IConvertModel<Genre, GenreApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Genre inherits from it - properties, possibly the key - the conversion does not see, and Genre is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (Invoice): The class Invoice lists IConvertModel<Invoice, InvoiceApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Invoice inherits from it - properties, possibly the key - the conversion does not see, and Invoice is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (InvoiceLine): The class InvoiceLine lists IConvertModel<InvoiceLine, InvoiceLineApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what InvoiceLine inherits from it - properties, possibly the key - the conversion does not see, and InvoiceLine is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (MediaType): The class MediaType lists IConvertModel<MediaType, MediaTypeApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what MediaType inherits from it - properties, possibly the key - the conversion does not see, and MediaType is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (Playlist): The class Playlist lists IConvertModel<Playlist, PlaylistApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Playlist inherits from it - properties, possibly the key - the conversion does not see, and Playlist is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (PlaylistTrack): The class PlaylistTrack lists IConvertModel<PlaylistTrack, PlaylistTrackApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what PlaylistTrack inherits from it - properties, possibly the key - the conversion does not see, and PlaylistTrack is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (Track): The class Track lists IConvertModel<Track, TrackApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Track inherits from it - properties, possibly the key - the conversion does not see, and Track is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Convention (query GetById, unit AlbumRepository.cs, artifact CSharpQuery): FindAsync() is carried as the filter on the key of 'Album' ('Id') with Take(1), which selects the same row; the look-up among the entities the context tracks before the database is asked, and that the caller receives one object rather than a list of one, are facts of the calling code, and the artifact does not carry them.",
    "Convention (query GetById02, unit ArtistRepository.cs, artifact CSharpQuery): FindAsync() is carried as the filter on the key of 'Artist' ('Id') with Take(1), which selects the same row; the look-up among the entities the context tracks before the database is asked, and that the caller receives one object rather than a list of one, are facts of the calling code, and the artifact does not carry them.",
    "Convention (query GetById03, unit CustomerRepository.cs, artifact CSharpQuery): FindAsync() is carried as the filter on the key of 'Customer' ('Id') with Take(1), which selects the same row; the look-up among the entities the context tracks before the database is asked, and that the caller receives one object rather than a list of one, are facts of the calling code, and the artifact does not carry them.",
    "Convention (query GetById04, unit EmployeeRepository.cs, artifact CSharpQuery): FindAsync() is carried as the filter on the key of 'Employee' ('Id') with Take(1), which selects the same row; the look-up among the entities the context tracks before the database is asked, and that the caller receives one object rather than a list of one, are facts of the calling code, and the artifact does not carry them.",
    "Convention (query GetReportsTo, unit EmployeeRepository.cs, artifact CSharpQuery): FindAsync() is carried as the filter on the key of 'Employee' ('Id') with Take(1), which selects the same row; the look-up among the entities the context tracks before the database is asked, and that the caller receives one object rather than a list of one, are facts of the calling code, and the artifact does not carry them.",
    "Convention (query GetById05, unit GenreRepository.cs, artifact CSharpQuery): FindAsync() is carried as the filter on the key of 'Genre' ('Id') with Take(1), which selects the same row; the look-up among the entities the context tracks before the database is asked, and that the caller receives one object rather than a list of one, are facts of the calling code, and the artifact does not carry them.",
    "Convention (query GetById06, unit InvoiceLineRepository.cs, artifact CSharpQuery): FindAsync() is carried as the filter on the key of 'InvoiceLine' ('Id') with Take(1), which selects the same row; the look-up among the entities the context tracks before the database is asked, and that the caller receives one object rather than a list of one, are facts of the calling code, and the artifact does not carry them.",
    "Convention (query GetById07, unit InvoiceRepository.cs, artifact CSharpQuery): FindAsync() is carried as the filter on the key of 'Invoice' ('Id') with Take(1), which selects the same row; the look-up among the entities the context tracks before the database is asked, and that the caller receives one object rather than a list of one, are facts of the calling code, and the artifact does not carry them.",
    "Convention (query GetById08, unit MediaTypeRepository.cs, artifact CSharpQuery): FindAsync() is carried as the filter on the key of 'MediaType' ('Id') with Take(1), which selects the same row; the look-up among the entities the context tracks before the database is asked, and that the caller receives one object rather than a list of one, are facts of the calling code, and the artifact does not carry them.",
    "Convention (query GetById09, unit PlaylistRepository.cs, artifact CSharpQuery): FindAsync() is carried as the filter on the key of 'Playlist' ('Id') with Take(1), which selects the same row; the look-up among the entities the context tracks before the database is asked, and that the caller receives one object rather than a list of one, are facts of the calling code, and the artifact does not carry them.",
    "Convention (query GetById10, unit TrackRepository.cs, artifact CSharpQuery): FindAsync() is carried as the filter on the key of 'Track' ('Id') with Take(1), which selects the same row; the look-up among the entities the context tracks before the database is asked, and that the caller receives one object rather than a list of one, are facts of the calling code, and the artifact does not carry them."
  ]
}
```
