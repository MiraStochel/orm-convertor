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
            <generator class="assigned" />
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
            <generator class="assigned" />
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

    public virtual IList<Invoice> Invoices { get; set; }

}
```

FILE: Customer.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Chinook.Domain.Entities">
    <class name="Customer" table="Customer" schema="{{schema}}">
        <id name="Id" column="Id" type="Int32">
            <generator class="assigned" />
        </id>
        <property name="FirstName" not-null="true" type="String" length="40" />
        <property name="LastName" not-null="true" type="String" length="20" />
        <property name="Company" not-null="false" type="String" length="80" />
        <property name="Address" not-null="false" type="String" length="70" />
        <property name="City" not-null="false" type="String" length="40" />
        <property name="State" not-null="false" type="String" length="40" />
        <property name="Country" not-null="false" type="String" length="40" />
        <property name="PostalCode" not-null="false" type="String" length="10" />
        <property name="Phone" not-null="false" type="String" length="24" />
        <property name="Fax" not-null="false" type="String" length="24" />
        <property name="Email" not-null="true" type="String" length="60" />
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

    public virtual IList<Employee> InverseReportsToNavigation { get; set; }

    public virtual Employee ReportsToNavigation { get; set; }

    public virtual IList<Customer> Customers { get; set; }

}
```

FILE: Employee.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Chinook.Domain.Entities">
    <class name="Employee" table="Employee" schema="{{schema}}">
        <id name="Id" column="Id" type="Int32">
            <generator class="assigned" />
        </id>
        <property name="LastName" not-null="true" type="String" length="20" />
        <property name="FirstName" not-null="true" type="String" length="20" />
        <property name="Title" not-null="false" type="String" length="30" />
        <property name="ReportsTo" insert="false" update="false" not-null="false" type="Int32" />
        <property name="BirthDate" type="DateTime">
            <column name="BirthDate" not-null="false" precision="3" sql-type="datetime" />
        </property>
        <property name="HireDate" type="DateTime">
            <column name="HireDate" not-null="false" precision="3" sql-type="datetime" />
        </property>
        <property name="Address" not-null="false" type="String" length="70" />
        <property name="City" not-null="false" type="String" length="40" />
        <property name="State" not-null="false" type="String" length="40" />
        <property name="Country" not-null="false" type="String" length="40" />
        <property name="PostalCode" not-null="false" type="String" length="10" />
        <property name="Phone" not-null="false" type="String" length="24" />
        <property name="Fax" not-null="false" type="String" length="24" />
        <property name="Email" not-null="false" type="String" length="60" />
        <many-to-one name="ReportsToNavigation" class="Employee" column="ReportsTo" />
        <bag name="Customers" inverse="true">
            <key column="SupportRepId" />
            <one-to-many class="Customer" />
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
            <generator class="assigned" />
        </id>
        <property name="Name" not-null="false" type="String" length="120" />
        <bag name="Tracks" inverse="true">
            <key column="GenreId" />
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

    public virtual int CustomerId { get; set; }

    public virtual DateTime InvoiceDate { get; set; }

    public virtual string? BillingAddress { get; set; }

    public virtual string? BillingCity { get; set; }

    public virtual string? BillingState { get; set; }

    public virtual string? BillingCountry { get; set; }

    public virtual string? BillingPostalCode { get; set; }

    public virtual decimal Total { get; set; }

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
            <generator class="assigned" />
        </id>
        <property name="CustomerId" insert="false" update="false" not-null="true" type="Int32" />
        <property name="InvoiceDate" type="DateTime">
            <column name="InvoiceDate" not-null="true" precision="3" sql-type="datetime" />
        </property>
        <property name="BillingAddress" not-null="false" type="String" length="70" />
        <property name="BillingCity" not-null="false" type="String" length="40" />
        <property name="BillingState" not-null="false" type="String" length="40" />
        <property name="BillingCountry" not-null="false" type="String" length="40" />
        <property name="BillingPostalCode" not-null="false" type="String" length="10" />
        <property name="Total" not-null="true" type="Decimal" precision="10" scale="2" />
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

    public virtual int InvoiceId { get; set; }

    public virtual int TrackId { get; set; }

    public virtual decimal UnitPrice { get; set; }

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
            <generator class="assigned" />
        </id>
        <property name="InvoiceId" insert="false" update="false" not-null="true" type="Int32" />
        <property name="TrackId" insert="false" update="false" not-null="true" type="Int32" />
        <property name="UnitPrice" not-null="true" type="Decimal" precision="10" scale="2" />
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
            <generator class="assigned" />
        </id>
        <property name="Name" not-null="false" type="String" length="120" />
        <bag name="Tracks" inverse="true">
            <key column="MediaTypeId" />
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
            <generator class="assigned" />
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
            <generator class="assigned" />
        </id>
        <property name="Name" not-null="true" type="String" length="200" />
        <property name="AlbumId" insert="false" update="false" not-null="false" type="Int32" />
        <property name="MediaTypeId" insert="false" update="false" not-null="true" type="Int32" />
        <property name="GenreId" insert="false" update="false" not-null="false" type="Int32" />
        <property name="Composer" not-null="false" type="String" length="220" />
        <property name="Milliseconds" not-null="true" type="Int32" />
        <property name="Bytes" not-null="false" type="Int32" />
        <property name="UnitPrice" not-null="true" type="Decimal" precision="10" scale="2" />
        <many-to-one name="Album" class="Album" column="AlbumId" />
        <many-to-one name="Genre" class="Genre" column="GenreId" />
        <many-to-one name="MediaType" class="MediaType" column="MediaTypeId" />
        <bag name="InvoiceLines" inverse="true">
            <key column="TrackId" />
            <one-to-many class="InvoiceLine" />
        </bag>
        <bag name="PlaylistTracks" inverse="true">
            <key column="TrackId" />
            <one-to-many class="PlaylistTrack" />
        </bag>
    </class>
</hibernate-mapping>
```

FILE: CSharpQuery.cs | CSharpQuery
```csharp
public static IQuery GetAll(ISession session)
{
    return session.CreateQuery(
        """
        from Album Album
        """);
}
```

FILE: HqlQuery.hql | HqlQuery
```hql
from Album Album
```

FILE: CSharpLinqQuery.cs | CSharpLinqQuery
```csharp
public static IQueryable<Album> GetAll(ISession session)
{
    return session.Query<Album>();
}
```

FILE: CSharpQuery2.cs | CSharpQuery
```csharp
public static IQuery GetById(ISession session, int id)
{
    return session.CreateQuery(
        """
        from Album Album
        where Album.Id = :id
        """)
        .SetParameter("id", id);
}
```

FILE: HqlQuery2.hql | HqlQuery
```hql
from Album Album
where Album.Id = :id
```

FILE: CSharpLinqQuery2.cs | CSharpLinqQuery
```csharp
public static IQueryable<Album> GetById(ISession session, int id)
{
    return session.Query<Album>()
        .Where(Album => Album.Id == id);
}
```

FILE: CSharpQuery3.cs | CSharpQuery
```csharp
public static IQuery GetByArtistId(ISession session, int Id)
{
    return session.CreateQuery(
        """
        from Album Album
        where Album.ArtistId = :Id
        """)
        .SetParameter("Id", Id);
}
```

FILE: HqlQuery3.hql | HqlQuery
```hql
from Album Album
where Album.ArtistId = :Id
```

FILE: CSharpLinqQuery3.cs | CSharpLinqQuery
```csharp
public static IQueryable<Album> GetByArtistId(ISession session, int Id)
{
    return session.Query<Album>()
        .Where(Album => Album.ArtistId == Id);
}
```

FILE: CSharpQuery4.cs | CSharpQuery
```csharp
public static IQuery GetAll02(ISession session)
{
    return session.CreateQuery(
        """
        from Artist Artist
        """);
}
```

FILE: HqlQuery4.hql | HqlQuery
```hql
from Artist Artist
```

FILE: CSharpLinqQuery4.cs | CSharpLinqQuery
```csharp
public static IQueryable<Artist> GetAll02(ISession session)
{
    return session.Query<Artist>();
}
```

FILE: CSharpQuery5.cs | CSharpQuery
```csharp
public static IQuery GetById02(ISession session, int Id)
{
    return session.CreateQuery(
        """
        from Artist Artist
        where Artist.Id = :Id
        """)
        .SetParameter("Id", Id);
}
```

FILE: HqlQuery5.hql | HqlQuery
```hql
from Artist Artist
where Artist.Id = :Id
```

FILE: CSharpLinqQuery5.cs | CSharpLinqQuery
```csharp
public static IQueryable<Artist> GetById02(ISession session, int Id)
{
    return session.Query<Artist>()
        .Where(Artist => Artist.Id == Id);
}
```

FILE: CSharpQuery6.cs | CSharpQuery
```csharp
public static IQuery GetAll03(ISession session)
{
    return session.CreateQuery(
        """
        from Customer Customer
        """);
}
```

FILE: HqlQuery6.hql | HqlQuery
```hql
from Customer Customer
```

FILE: CSharpLinqQuery6.cs | CSharpLinqQuery
```csharp
public static IQueryable<Customer> GetAll03(ISession session)
{
    return session.Query<Customer>();
}
```

FILE: CSharpQuery7.cs | CSharpQuery
```csharp
public static IQuery GetById03(ISession session, int Id)
{
    return session.CreateQuery(
        """
        from Customer Customer
        where Customer.Id = :Id
        """)
        .SetParameter("Id", Id);
}
```

FILE: HqlQuery7.hql | HqlQuery
```hql
from Customer Customer
where Customer.Id = :Id
```

FILE: CSharpLinqQuery7.cs | CSharpLinqQuery
```csharp
public static IQueryable<Customer> GetById03(ISession session, int Id)
{
    return session.Query<Customer>()
        .Where(Customer => Customer.Id == Id);
}
```

FILE: CSharpQuery8.cs | CSharpQuery
```csharp
public static IQuery GetBySupportRepId(ISession session, int Id)
{
    return session.CreateQuery(
        """
        from Customer Customer
        where Customer.SupportRepId = :Id
        """)
        .SetParameter("Id", Id);
}
```

FILE: HqlQuery8.hql | HqlQuery
```hql
from Customer Customer
where Customer.SupportRepId = :Id
```

FILE: CSharpLinqQuery8.cs | CSharpLinqQuery
```csharp
public static IQueryable<Customer> GetBySupportRepId(ISession session, int Id)
{
    return session.Query<Customer>()
        .Where(Customer => Customer.SupportRepId == Id);
}
```

FILE: CSharpQuery9.cs | CSharpQuery
```csharp
public static IQuery GetAll04(ISession session)
{
    return session.CreateQuery(
        """
        from Employee Employee
        """);
}
```

FILE: HqlQuery9.hql | HqlQuery
```hql
from Employee Employee
```

FILE: CSharpLinqQuery9.cs | CSharpLinqQuery
```csharp
public static IQueryable<Employee> GetAll04(ISession session)
{
    return session.Query<Employee>();
}
```

FILE: CSharpQuery10.cs | CSharpQuery
```csharp
public static IQuery GetById04(ISession session, int Id)
{
    return session.CreateQuery(
        """
        from Employee Employee
        where Employee.Id = :Id
        """)
        .SetParameter("Id", Id);
}
```

FILE: HqlQuery10.hql | HqlQuery
```hql
from Employee Employee
where Employee.Id = :Id
```

FILE: CSharpLinqQuery10.cs | CSharpLinqQuery
```csharp
public static IQueryable<Employee> GetById04(ISession session, int Id)
{
    return session.Query<Employee>()
        .Where(Employee => Employee.Id == Id);
}
```

FILE: CSharpQuery11.cs | CSharpQuery
```csharp
public static IQuery GetReportsTo(ISession session, int Id)
{
    return session.CreateQuery(
        """
        from Employee Employee
        where Employee.ReportsTo = :Id
        """)
        .SetParameter("Id", Id);
}
```

FILE: HqlQuery11.hql | HqlQuery
```hql
from Employee Employee
where Employee.ReportsTo = :Id
```

FILE: CSharpLinqQuery11.cs | CSharpLinqQuery
```csharp
public static IQueryable<Employee> GetReportsTo(ISession session, int Id)
{
    return session.Query<Employee>()
        .Where(Employee => Employee.ReportsTo == Id);
}
```

FILE: CSharpQuery12.cs | CSharpQuery
```csharp
public static IQuery GetDirectReports(ISession session, int Id)
{
    return session.CreateQuery(
        """
        from Employee Employee
        where Employee.ReportsTo = :Id
        """)
        .SetParameter("Id", Id);
}
```

FILE: HqlQuery12.hql | HqlQuery
```hql
from Employee Employee
where Employee.ReportsTo = :Id
```

FILE: CSharpLinqQuery12.cs | CSharpLinqQuery
```csharp
public static IQueryable<Employee> GetDirectReports(ISession session, int Id)
{
    return session.Query<Employee>()
        .Where(Employee => Employee.ReportsTo == Id);
}
```

FILE: CSharpQuery13.cs | CSharpQuery
```csharp
public static IQuery GetAll05(ISession session)
{
    return session.CreateQuery(
        """
        from Genre Genre
        """);
}
```

FILE: HqlQuery13.hql | HqlQuery
```hql
from Genre Genre
```

FILE: CSharpLinqQuery13.cs | CSharpLinqQuery
```csharp
public static IQueryable<Genre> GetAll05(ISession session)
{
    return session.Query<Genre>();
}
```

FILE: CSharpQuery14.cs | CSharpQuery
```csharp
public static IQuery GetById05(ISession session, int Id)
{
    return session.CreateQuery(
        """
        from Genre Genre
        where Genre.Id = :Id
        """)
        .SetParameter("Id", Id);
}
```

FILE: HqlQuery14.hql | HqlQuery
```hql
from Genre Genre
where Genre.Id = :Id
```

FILE: CSharpLinqQuery14.cs | CSharpLinqQuery
```csharp
public static IQueryable<Genre> GetById05(ISession session, int Id)
{
    return session.Query<Genre>()
        .Where(Genre => Genre.Id == Id);
}
```

FILE: CSharpQuery15.cs | CSharpQuery
```csharp
public static IQuery GetAll06(ISession session)
{
    return session.CreateQuery(
        """
        from InvoiceLine InvoiceLine
        """);
}
```

FILE: HqlQuery15.hql | HqlQuery
```hql
from InvoiceLine InvoiceLine
```

FILE: CSharpLinqQuery15.cs | CSharpLinqQuery
```csharp
public static IQueryable<InvoiceLine> GetAll06(ISession session)
{
    return session.Query<InvoiceLine>();
}
```

FILE: CSharpQuery16.cs | CSharpQuery
```csharp
public static IQuery GetById06(ISession session, int Id)
{
    return session.CreateQuery(
        """
        from InvoiceLine InvoiceLine
        where InvoiceLine.Id = :Id
        """)
        .SetParameter("Id", Id);
}
```

FILE: HqlQuery16.hql | HqlQuery
```hql
from InvoiceLine InvoiceLine
where InvoiceLine.Id = :Id
```

FILE: CSharpLinqQuery16.cs | CSharpLinqQuery
```csharp
public static IQueryable<InvoiceLine> GetById06(ISession session, int Id)
{
    return session.Query<InvoiceLine>()
        .Where(InvoiceLine => InvoiceLine.Id == Id);
}
```

FILE: CSharpQuery17.cs | CSharpQuery
```csharp
public static IQuery GetByInvoiceId(ISession session, int Id)
{
    return session.CreateQuery(
        """
        from InvoiceLine InvoiceLine
        where InvoiceLine.InvoiceId = :Id
        """)
        .SetParameter("Id", Id);
}
```

FILE: HqlQuery17.hql | HqlQuery
```hql
from InvoiceLine InvoiceLine
where InvoiceLine.InvoiceId = :Id
```

FILE: CSharpLinqQuery17.cs | CSharpLinqQuery
```csharp
public static IQueryable<InvoiceLine> GetByInvoiceId(ISession session, int Id)
{
    return session.Query<InvoiceLine>()
        .Where(InvoiceLine => InvoiceLine.InvoiceId == Id);
}
```

FILE: CSharpQuery18.cs | CSharpQuery
```csharp
public static IQuery GetByTrackId(ISession session, int Id)
{
    return session.CreateQuery(
        """
        from InvoiceLine InvoiceLine
        where InvoiceLine.TrackId = :Id
        """)
        .SetParameter("Id", Id);
}
```

FILE: HqlQuery18.hql | HqlQuery
```hql
from InvoiceLine InvoiceLine
where InvoiceLine.TrackId = :Id
```

FILE: CSharpLinqQuery18.cs | CSharpLinqQuery
```csharp
public static IQueryable<InvoiceLine> GetByTrackId(ISession session, int Id)
{
    return session.Query<InvoiceLine>()
        .Where(InvoiceLine => InvoiceLine.TrackId == Id);
}
```

FILE: CSharpQuery19.cs | CSharpQuery
```csharp
public static IQuery GetAll07(ISession session)
{
    return session.CreateQuery(
        """
        from Invoice Invoice
        """);
}
```

FILE: HqlQuery19.hql | HqlQuery
```hql
from Invoice Invoice
```

FILE: CSharpLinqQuery19.cs | CSharpLinqQuery
```csharp
public static IQueryable<Invoice> GetAll07(ISession session)
{
    return session.Query<Invoice>();
}
```

FILE: CSharpQuery20.cs | CSharpQuery
```csharp
public static IQuery GetById07(ISession session, int Id)
{
    return session.CreateQuery(
        """
        from Invoice Invoice
        where Invoice.Id = :Id
        """)
        .SetParameter("Id", Id);
}
```

FILE: HqlQuery20.hql | HqlQuery
```hql
from Invoice Invoice
where Invoice.Id = :Id
```

FILE: CSharpLinqQuery20.cs | CSharpLinqQuery
```csharp
public static IQueryable<Invoice> GetById07(ISession session, int Id)
{
    return session.Query<Invoice>()
        .Where(Invoice => Invoice.Id == Id);
}
```

FILE: CSharpQuery21.cs | CSharpQuery
```csharp
public static IQuery GetByCustomerId(ISession session, int Id)
{
    return session.CreateQuery(
        """
        from Invoice Invoice
        where Invoice.CustomerId = :Id
        """)
        .SetParameter("Id", Id);
}
```

FILE: HqlQuery21.hql | HqlQuery
```hql
from Invoice Invoice
where Invoice.CustomerId = :Id
```

FILE: CSharpLinqQuery21.cs | CSharpLinqQuery
```csharp
public static IQueryable<Invoice> GetByCustomerId(ISession session, int Id)
{
    return session.Query<Invoice>()
        .Where(Invoice => Invoice.CustomerId == Id);
}
```

FILE: CSharpQuery22.cs | CSharpQuery
```csharp
public static IQuery GetAll08(ISession session)
{
    return session.CreateQuery(
        """
        from MediaType MediaType
        """);
}
```

FILE: HqlQuery22.hql | HqlQuery
```hql
from MediaType MediaType
```

FILE: CSharpLinqQuery22.cs | CSharpLinqQuery
```csharp
public static IQueryable<MediaType> GetAll08(ISession session)
{
    return session.Query<MediaType>();
}
```

FILE: CSharpQuery23.cs | CSharpQuery
```csharp
public static IQuery GetById08(ISession session, int Id)
{
    return session.CreateQuery(
        """
        from MediaType MediaType
        where MediaType.Id = :Id
        """)
        .SetParameter("Id", Id);
}
```

FILE: HqlQuery23.hql | HqlQuery
```hql
from MediaType MediaType
where MediaType.Id = :Id
```

FILE: CSharpLinqQuery23.cs | CSharpLinqQuery
```csharp
public static IQueryable<MediaType> GetById08(ISession session, int Id)
{
    return session.Query<MediaType>()
        .Where(MediaType => MediaType.Id == Id);
}
```

FILE: CSharpQuery24.cs | CSharpQuery
```csharp
public static IQuery GetAll09(ISession session)
{
    return session.CreateQuery(
        """
        from Playlist Playlist
        """);
}
```

FILE: HqlQuery24.hql | HqlQuery
```hql
from Playlist Playlist
```

FILE: CSharpLinqQuery24.cs | CSharpLinqQuery
```csharp
public static IQueryable<Playlist> GetAll09(ISession session)
{
    return session.Query<Playlist>();
}
```

FILE: CSharpQuery25.cs | CSharpQuery
```csharp
public static IQuery GetById09(ISession session, int Id)
{
    return session.CreateQuery(
        """
        from Playlist Playlist
        where Playlist.Id = :Id
        """)
        .SetParameter("Id", Id);
}
```

FILE: HqlQuery25.hql | HqlQuery
```hql
from Playlist Playlist
where Playlist.Id = :Id
```

FILE: CSharpLinqQuery25.cs | CSharpLinqQuery
```csharp
public static IQueryable<Playlist> GetById09(ISession session, int Id)
{
    return session.Query<Playlist>()
        .Where(Playlist => Playlist.Id == Id);
}
```

FILE: CSharpQuery26.cs | CSharpQuery
```csharp
public static IQuery GetTrackByPlaylistId(ISession session, int Id)
{
    return session.CreateQuery(
        """
        select Track
        from Playlist Playlist
            inner join PlaylistTrack PlaylistTrack with Playlist.Id = PlaylistTrack.PlaylistId
            inner join Track Track with PlaylistTrack.TrackId = Track.Id
        where Playlist.Id = :Id
        """)
        .SetParameter("Id", Id);
}
```

FILE: HqlQuery26.hql | HqlQuery
```hql
select Track
from Playlist Playlist
    inner join PlaylistTrack PlaylistTrack with Playlist.Id = PlaylistTrack.PlaylistId
    inner join Track Track with PlaylistTrack.TrackId = Track.Id
where Playlist.Id = :Id
```

FILE: CSharpLinqQuery26.cs | CSharpLinqQuery
```csharp
public static IQueryable<Track> GetTrackByPlaylistId(ISession session, int Id)
{
    return session.Query<Playlist>()
        .Join(session.Query<PlaylistTrack>(), Playlist => Playlist.Id, PlaylistTrack => PlaylistTrack.PlaylistId, (Playlist, PlaylistTrack) => new { Playlist, PlaylistTrack })
        .Join(session.Query<Track>(), t => t.PlaylistTrack.TrackId, Track => Track.Id, (t, Track) => new { t.Playlist, t.PlaylistTrack, Track })
        .Where(t => t.Playlist.Id == Id)
        .Select(t => t.Track);
}
```

FILE: CSharpQuery27.cs | CSharpQuery
```csharp
public static IQuery GetByTrackId02(ISession session, int Id)
{
    return session.CreateQuery(
        """
        select PL.Id, PL.Name
        from Playlist PL
            inner join PlaylistTrack PLT with PL.Id = PLT.PlaylistId
        where PLT.TrackId = :Id
        """)
        .SetParameter("Id", Id);
}
```

FILE: HqlQuery27.hql | HqlQuery
```hql
select PL.Id, PL.Name
from Playlist PL
    inner join PlaylistTrack PLT with PL.Id = PLT.PlaylistId
where PLT.TrackId = :Id
```

FILE: CSharpLinqQuery27.cs | CSharpLinqQuery
```csharp
public static IQueryable GetByTrackId02(ISession session, int Id)
{
    return session.Query<Playlist>()
        .Join(session.Query<PlaylistTrack>(), PL => PL.Id, PLT => PLT.PlaylistId, (PL, PLT) => new { PL, PLT })
        .Where(t => t.PLT.TrackId == Id)
        .Select(t => new { Id = t.PL.Id, Name = t.PL.Name });
}
```

FILE: CSharpQuery28.cs | CSharpQuery
```csharp
public static IQuery GetAll10(ISession session)
{
    return session.CreateQuery(
        """
        from PlaylistTrack PlaylistTrack
        """);
}
```

FILE: HqlQuery28.hql | HqlQuery
```hql
from PlaylistTrack PlaylistTrack
```

FILE: CSharpLinqQuery28.cs | CSharpLinqQuery
```csharp
public static IQueryable<PlaylistTrack> GetAll10(ISession session)
{
    return session.Query<PlaylistTrack>();
}
```

FILE: CSharpQuery29.cs | CSharpQuery
```csharp
public static IQuery GetByPlaylistId(ISession session, int Id)
{
    return session.CreateQuery(
        """
        from PlaylistTrack PlaylistTrack
        where PlaylistTrack.PlaylistId = :Id
        """)
        .SetParameter("Id", Id);
}
```

FILE: HqlQuery29.hql | HqlQuery
```hql
from PlaylistTrack PlaylistTrack
where PlaylistTrack.PlaylistId = :Id
```

FILE: CSharpLinqQuery29.cs | CSharpLinqQuery
```csharp
public static IQueryable<PlaylistTrack> GetByPlaylistId(ISession session, int Id)
{
    return session.Query<PlaylistTrack>()
        .Where(PlaylistTrack => PlaylistTrack.PlaylistId == Id);
}
```

FILE: CSharpQuery30.cs | CSharpQuery
```csharp
public static IQuery GetByTrackId03(ISession session, int Id)
{
    return session.CreateQuery(
        """
        from PlaylistTrack PlaylistTrack
        where PlaylistTrack.TrackId = :Id
        """)
        .SetParameter("Id", Id);
}
```

FILE: HqlQuery30.hql | HqlQuery
```hql
from PlaylistTrack PlaylistTrack
where PlaylistTrack.TrackId = :Id
```

FILE: CSharpLinqQuery30.cs | CSharpLinqQuery
```csharp
public static IQueryable<PlaylistTrack> GetByTrackId03(ISession session, int Id)
{
    return session.Query<PlaylistTrack>()
        .Where(PlaylistTrack => PlaylistTrack.TrackId == Id);
}
```

FILE: CSharpQuery31.cs | CSharpQuery
```csharp
public static IQuery GetAll11(ISession session)
{
    return session.CreateQuery(
        """
        from Track Track
        """);
}
```

FILE: HqlQuery31.hql | HqlQuery
```hql
from Track Track
```

FILE: CSharpLinqQuery31.cs | CSharpLinqQuery
```csharp
public static IQueryable<Track> GetAll11(ISession session)
{
    return session.Query<Track>();
}
```

FILE: CSharpQuery32.cs | CSharpQuery
```csharp
public static IQuery GetById10(ISession session, int Id)
{
    return session.CreateQuery(
        """
        from Track Track
        where Track.Id = :Id
        """)
        .SetParameter("Id", Id);
}
```

FILE: HqlQuery32.hql | HqlQuery
```hql
from Track Track
where Track.Id = :Id
```

FILE: CSharpLinqQuery32.cs | CSharpLinqQuery
```csharp
public static IQueryable<Track> GetById10(ISession session, int Id)
{
    return session.Query<Track>()
        .Where(Track => Track.Id == Id);
}
```

FILE: CSharpQuery33.cs | CSharpQuery
```csharp
public static IQuery GetByInvoiceId02(ISession session, int Id)
{
    return session.CreateQuery(
        """
        select T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice
        from Track T
            inner join InvoiceLine IL with T.Id = IL.TrackId
        where IL.InvoiceId = :Id
        """)
        .SetParameter("Id", Id);
}
```

FILE: HqlQuery33.hql | HqlQuery
```hql
select T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice
from Track T
    inner join InvoiceLine IL with T.Id = IL.TrackId
where IL.InvoiceId = :Id
```

FILE: CSharpLinqQuery33.cs | CSharpLinqQuery
```csharp
public static IQueryable GetByInvoiceId02(ISession session, int Id)
{
    return session.Query<Track>()
        .Join(session.Query<InvoiceLine>(), T => T.Id, IL => IL.TrackId, (T, IL) => new { T, IL })
        .Where(row => row.IL.InvoiceId == Id)
        .Select(row => new { Id = row.T.Id, Name = row.T.Name, AlbumId = row.T.AlbumId, MediaTypeId = row.T.MediaTypeId, GenreId = row.T.GenreId, Composer = row.T.Composer, Milliseconds = row.T.Milliseconds, Bytes = row.T.Bytes, UnitPrice = row.T.UnitPrice });
}
```

FILE: CSharpQuery34.cs | CSharpQuery
```csharp
public static IQuery GetByPlaylistId02(ISession session, int Id)
{
    return session.CreateQuery(
        """
        select T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice
        from Track T
            inner join PlaylistTrack PLT with T.Id = PLT.TrackId
        where PLT.PlaylistId = :Id
        """)
        .SetParameter("Id", Id);
}
```

FILE: HqlQuery34.hql | HqlQuery
```hql
select T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice
from Track T
    inner join PlaylistTrack PLT with T.Id = PLT.TrackId
where PLT.PlaylistId = :Id
```

FILE: CSharpLinqQuery34.cs | CSharpLinqQuery
```csharp
public static IQueryable GetByPlaylistId02(ISession session, int Id)
{
    return session.Query<Track>()
        .Join(session.Query<PlaylistTrack>(), T => T.Id, PLT => PLT.TrackId, (T, PLT) => new { T, PLT })
        .Where(row => row.PLT.PlaylistId == Id)
        .Select(row => new { Id = row.T.Id, Name = row.T.Name, AlbumId = row.T.AlbumId, MediaTypeId = row.T.MediaTypeId, GenreId = row.T.GenreId, Composer = row.T.Composer, Milliseconds = row.T.Milliseconds, Bytes = row.T.Bytes, UnitPrice = row.T.UnitPrice });
}
```

FILE: CSharpQuery35.cs | CSharpQuery
```csharp
public static IQuery GetByArtistId02(ISession session, int Id)
{
    return session.CreateQuery(
        """
        select T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice
        from Track T
            inner join Album A with T.AlbumId = A.Id
        where A.Id = :Id
        """)
        .SetParameter("Id", Id);
}
```

FILE: HqlQuery35.hql | HqlQuery
```hql
select T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice
from Track T
    inner join Album A with T.AlbumId = A.Id
where A.Id = :Id
```

FILE: CSharpLinqQuery35.cs | CSharpLinqQuery
```csharp
public static IQueryable GetByArtistId02(ISession session, int Id)
{
    return session.Query<Track>()
        .Join(session.Query<Album>(), T => T.AlbumId, A => A.Id, (T, A) => new { T, A })
        .Where(row => row.A.Id == Id)
        .Select(row => new { Id = row.T.Id, Name = row.T.Name, AlbumId = row.T.AlbumId, MediaTypeId = row.T.MediaTypeId, GenreId = row.T.GenreId, Composer = row.T.Composer, Milliseconds = row.T.Milliseconds, Bytes = row.T.Bytes, UnitPrice = row.T.UnitPrice });
}
```

FILE: CSharpQuery36.cs | CSharpQuery
```csharp
public static IQuery GetByAlbumId(ISession session, int Id)
{
    return session.CreateQuery(
        """
        from Track Track
        where Track.AlbumId = :Id
        """)
        .SetParameter("Id", Id);
}
```

FILE: HqlQuery36.hql | HqlQuery
```hql
from Track Track
where Track.AlbumId = :Id
```

FILE: CSharpLinqQuery36.cs | CSharpLinqQuery
```csharp
public static IQueryable<Track> GetByAlbumId(ISession session, int Id)
{
    return session.Query<Track>()
        .Where(Track => Track.AlbumId == Id);
}
```

FILE: CSharpQuery37.cs | CSharpQuery
```csharp
public static IQuery GetByGenreId(ISession session, int Id)
{
    return session.CreateQuery(
        """
        from Track Track
        where Track.GenreId = :Id
        """)
        .SetParameter("Id", Id);
}
```

FILE: HqlQuery37.hql | HqlQuery
```hql
from Track Track
where Track.GenreId = :Id
```

FILE: CSharpLinqQuery37.cs | CSharpLinqQuery
```csharp
public static IQueryable<Track> GetByGenreId(ISession session, int Id)
{
    return session.Query<Track>()
        .Where(Track => Track.GenreId == Id);
}
```

FILE: CSharpQuery38.cs | CSharpQuery
```csharp
public static IQuery GetByMediaTypeId(ISession session, int Id)
{
    return session.CreateQuery(
        """
        from Track Track
        where Track.MediaTypeId = :Id
        """)
        .SetParameter("Id", Id);
}
```

FILE: HqlQuery38.hql | HqlQuery
```hql
from Track Track
where Track.MediaTypeId = :Id
```

FILE: CSharpLinqQuery38.cs | CSharpLinqQuery
```csharp
public static IQueryable<Track> GetByMediaTypeId(ISession session, int Id)
{
    return session.Query<Track>()
        .Where(Track => Track.MediaTypeId == Id);
}
```

REPORT:
```json
{
  "model": "tool 2.5.0",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Reached"
  ],
  "assumptions": [
    "Loss (Album.Id, unit Album.cs, artifact CSharp): The annotation [Key] on the property 'Id' is not read: the source framework carries no mapping in the class, so the reading takes its structure alone and what the annotation states is dropped.",
    "Convention (unit AlbumRepository.cs, artifact CSharp): The class 'AlbumRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit ArtistRepository.cs, artifact CSharp): The class 'ArtistRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit CustomerRepository.cs, artifact CSharp): The class 'CustomerRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit EmployeeRepository.cs, artifact CSharp): The class 'EmployeeRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GenreRepository.cs, artifact CSharp): The class 'GenreRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit InvoiceLineRepository.cs, artifact CSharp): The class 'InvoiceLineRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit InvoiceRepository.cs, artifact CSharp): The class 'InvoiceRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit MediaTypeRepository.cs, artifact CSharp): The class 'MediaTypeRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit PlaylistRepository.cs, artifact CSharp): The class 'PlaylistRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit PlaylistTrackRepository.cs, artifact CSharp): The class 'PlaylistTrackRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit TrackRepository.cs, artifact CSharp): The class 'TrackRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Supplied (Album): Table name 'Album' supplied by the database catalog.",
    "Supplied (Album): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Album.Id): Database type Integer supplied by the database catalog from '{{schema}}.Album'.",
    "Supplied (Album.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Album'.",
    "Supplied (Album.Title): Database type VarChar supplied by the database catalog from '{{schema}}.Album'.",
    "Supplied (Album.Title): Length 160 supplied by the database catalog from '{{schema}}.Album'.",
    "Supplied (Album.Title): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Album'.",
    "Supplied (Album.ArtistId): Database type Integer supplied by the database catalog from '{{schema}}.Album'.",
    "Supplied (Album.ArtistId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Album'.",
    "Supplied (Album): Primary key (Id) supplied by the database catalog from '{{schema}}.Album'.",
    "Supplied (Artist): Table name 'Artist' supplied by the database catalog.",
    "Supplied (Artist): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Artist.Id): Database type Integer supplied by the database catalog from '{{schema}}.Artist'.",
    "Supplied (Artist.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Artist'.",
    "Supplied (Artist.Name): Database type VarChar supplied by the database catalog from '{{schema}}.Artist'.",
    "Supplied (Artist.Name): Length 120 supplied by the database catalog from '{{schema}}.Artist'.",
    "Supplied (Artist.Name): Nullability (NULL) supplied by the database catalog from '{{schema}}.Artist'.",
    "Supplied (Artist): Primary key (Id) supplied by the database catalog from '{{schema}}.Artist'.",
    "Supplied (Customer): Table name 'Customer' supplied by the database catalog.",
    "Supplied (Customer): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Customer.Id): Database type Integer supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.FirstName): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.FirstName): Length 40 supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.FirstName): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.LastName): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.LastName): Length 20 supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.LastName): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Company): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Company): Length 80 supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Company): Nullability (NULL) supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Address): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Address): Length 70 supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Address): Nullability (NULL) supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.City): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.City): Length 40 supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.City): Nullability (NULL) supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.State): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.State): Length 40 supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.State): Nullability (NULL) supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Country): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Country): Length 40 supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Country): Nullability (NULL) supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.PostalCode): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.PostalCode): Length 10 supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.PostalCode): Nullability (NULL) supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Phone): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Phone): Length 24 supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Phone): Nullability (NULL) supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Fax): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Fax): Length 24 supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Fax): Nullability (NULL) supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Email): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Email): Length 60 supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Email): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.SupportRepId): Database type Integer supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.SupportRepId): Nullability (NULL) supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer): Primary key (Id) supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Employee): Table name 'Employee' supplied by the database catalog.",
    "Supplied (Employee): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Employee.Id): Database type Integer supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.LastName): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.LastName): Length 20 supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.LastName): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.FirstName): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.FirstName): Length 20 supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.FirstName): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Title): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Title): Length 30 supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Title): Nullability (NULL) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.ReportsTo): Database type Integer supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.ReportsTo): Nullability (NULL) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.BirthDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.BirthDate): Precision and scale (3, ) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.BirthDate): Nullability (NULL) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.HireDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.HireDate): Precision and scale (3, ) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.HireDate): Nullability (NULL) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Address): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Address): Length 70 supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Address): Nullability (NULL) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.City): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.City): Length 40 supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.City): Nullability (NULL) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.State): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.State): Length 40 supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.State): Nullability (NULL) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Country): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Country): Length 40 supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Country): Nullability (NULL) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.PostalCode): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.PostalCode): Length 10 supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.PostalCode): Nullability (NULL) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Phone): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Phone): Length 24 supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Phone): Nullability (NULL) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Fax): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Fax): Length 24 supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Fax): Nullability (NULL) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Email): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Email): Length 60 supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Email): Nullability (NULL) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee): Primary key (Id) supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Genre): Table name 'Genre' supplied by the database catalog.",
    "Supplied (Genre): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Genre.Id): Database type Integer supplied by the database catalog from '{{schema}}.Genre'.",
    "Supplied (Genre.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Genre'.",
    "Supplied (Genre.Name): Database type VarChar supplied by the database catalog from '{{schema}}.Genre'.",
    "Supplied (Genre.Name): Length 120 supplied by the database catalog from '{{schema}}.Genre'.",
    "Supplied (Genre.Name): Nullability (NULL) supplied by the database catalog from '{{schema}}.Genre'.",
    "Supplied (Genre): Primary key (Id) supplied by the database catalog from '{{schema}}.Genre'.",
    "Supplied (Invoice): Table name 'Invoice' supplied by the database catalog.",
    "Supplied (Invoice): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Invoice.Id): Database type Integer supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.CustomerId): Database type Integer supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.CustomerId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.InvoiceDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.InvoiceDate): Precision and scale (3, ) supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.InvoiceDate): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingAddress): Database type VarChar supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingAddress): Length 70 supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingAddress): Nullability (NULL) supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingCity): Database type VarChar supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingCity): Length 40 supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingCity): Nullability (NULL) supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingState): Database type VarChar supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingState): Length 40 supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingState): Nullability (NULL) supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingCountry): Database type VarChar supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingCountry): Length 40 supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingCountry): Nullability (NULL) supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingPostalCode): Database type VarChar supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingPostalCode): Length 10 supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingPostalCode): Nullability (NULL) supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.Total): Database type Decimal supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.Total): Precision and scale (10, 2) supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.Total): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice): Primary key (Id) supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (InvoiceLine): Table name 'InvoiceLine' supplied by the database catalog.",
    "Supplied (InvoiceLine): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (InvoiceLine.Id): Database type Integer supplied by the database catalog from '{{schema}}.InvoiceLine'.",
    "Supplied (InvoiceLine.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.InvoiceLine'.",
    "Supplied (InvoiceLine.InvoiceId): Database type Integer supplied by the database catalog from '{{schema}}.InvoiceLine'.",
    "Supplied (InvoiceLine.InvoiceId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.InvoiceLine'.",
    "Supplied (InvoiceLine.TrackId): Database type Integer supplied by the database catalog from '{{schema}}.InvoiceLine'.",
    "Supplied (InvoiceLine.TrackId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.InvoiceLine'.",
    "Supplied (InvoiceLine.UnitPrice): Database type Decimal supplied by the database catalog from '{{schema}}.InvoiceLine'.",
    "Supplied (InvoiceLine.UnitPrice): Precision and scale (10, 2) supplied by the database catalog from '{{schema}}.InvoiceLine'.",
    "Supplied (InvoiceLine.UnitPrice): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.InvoiceLine'.",
    "Supplied (InvoiceLine.Quantity): Database type Integer supplied by the database catalog from '{{schema}}.InvoiceLine'.",
    "Supplied (InvoiceLine.Quantity): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.InvoiceLine'.",
    "Supplied (InvoiceLine): Primary key (Id) supplied by the database catalog from '{{schema}}.InvoiceLine'.",
    "Supplied (MediaType): Table name 'MediaType' supplied by the database catalog.",
    "Supplied (MediaType): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (MediaType.Id): Database type Integer supplied by the database catalog from '{{schema}}.MediaType'.",
    "Supplied (MediaType.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.MediaType'.",
    "Supplied (MediaType.Name): Database type VarChar supplied by the database catalog from '{{schema}}.MediaType'.",
    "Supplied (MediaType.Name): Length 120 supplied by the database catalog from '{{schema}}.MediaType'.",
    "Supplied (MediaType.Name): Nullability (NULL) supplied by the database catalog from '{{schema}}.MediaType'.",
    "Supplied (MediaType): Primary key (Id) supplied by the database catalog from '{{schema}}.MediaType'.",
    "Supplied (Playlist): Table name 'Playlist' supplied by the database catalog.",
    "Supplied (Playlist): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Playlist.Id): Database type Integer supplied by the database catalog from '{{schema}}.Playlist'.",
    "Supplied (Playlist.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Playlist'.",
    "Supplied (Playlist.Name): Database type VarChar supplied by the database catalog from '{{schema}}.Playlist'.",
    "Supplied (Playlist.Name): Length 120 supplied by the database catalog from '{{schema}}.Playlist'.",
    "Supplied (Playlist.Name): Nullability (NULL) supplied by the database catalog from '{{schema}}.Playlist'.",
    "Supplied (Playlist): Primary key (Id) supplied by the database catalog from '{{schema}}.Playlist'.",
    "Supplied (PlaylistTrack): Table name 'PlaylistTrack' supplied by the database catalog.",
    "Supplied (PlaylistTrack): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (PlaylistTrack.PlaylistId): Database type Integer supplied by the database catalog from '{{schema}}.PlaylistTrack'.",
    "Supplied (PlaylistTrack.PlaylistId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.PlaylistTrack'.",
    "Supplied (PlaylistTrack.TrackId): Database type Integer supplied by the database catalog from '{{schema}}.PlaylistTrack'.",
    "Supplied (PlaylistTrack.TrackId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.PlaylistTrack'.",
    "Supplied (PlaylistTrack): Primary key (PlaylistId, TrackId) supplied by the database catalog from '{{schema}}.PlaylistTrack'.",
    "Supplied (Track): Table name 'Track' supplied by the database catalog.",
    "Supplied (Track): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Track.Id): Database type Integer supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.Name): Database type VarChar supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.Name): Length 200 supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.Name): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.AlbumId): Database type Integer supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.AlbumId): Nullability (NULL) supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.MediaTypeId): Database type Integer supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.MediaTypeId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.GenreId): Database type Integer supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.GenreId): Nullability (NULL) supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.Composer): Database type VarChar supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.Composer): Length 220 supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.Composer): Nullability (NULL) supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.Milliseconds): Database type Integer supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.Milliseconds): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.Bytes): Database type Integer supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.Bytes): Nullability (NULL) supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.UnitPrice): Database type Decimal supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.UnitPrice): Precision and scale (10, 2) supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.UnitPrice): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track): Primary key (Id) supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Album.Artist): Foreign key (ArtistId) towards 'Artist' supplied by the database catalog (FK_AlbumArtistId).",
    "Supplied (Customer.SupportRep): Foreign key (SupportRepId) towards 'Employee' supplied by the database catalog (FK_CustomerSupportRepId).",
    "Supplied (Employee.ReportsToNavigation): Foreign key (ReportsTo) towards 'Employee' supplied by the database catalog (FK_EmployeeReportsTo).",
    "Supplied (Invoice.Customer): Foreign key (CustomerId) towards 'Customer' supplied by the database catalog (FK_InvoiceCustomerId).",
    "Supplied (InvoiceLine.Invoice): Foreign key (InvoiceId) towards 'Invoice' supplied by the database catalog (FK_InvoiceLineInvoiceId).",
    "Supplied (InvoiceLine.Track): Foreign key (TrackId) towards 'Track' supplied by the database catalog (FK_InvoiceLineTrackId).",
    "Supplied (PlaylistTrack.Playlist): Foreign key (PlaylistId) towards 'Playlist' supplied by the database catalog (FK_PlaylistTrackPlaylistId).",
    "Supplied (PlaylistTrack.Track): Foreign key (TrackId) towards 'Track' supplied by the database catalog (FK_PlaylistTrackTrackId).",
    "Supplied (Track.Album): Foreign key (AlbumId) towards 'Album' supplied by the database catalog (FK_TrackAlbumId).",
    "Supplied (Track.Genre): Foreign key (GenreId) towards 'Genre' supplied by the database catalog (FK_TrackGenreId).",
    "Supplied (Track.MediaType): Foreign key (MediaTypeId) towards 'MediaType' supplied by the database catalog (FK_TrackMediaTypeId).",
    "Supplied (PlaylistTrack): The whole primary key of '{{schema}}.PlaylistTrack' consists of two foreign keys, so the entity is marked as a junction table (decisions 005 and 015).",
    "Supplied (Artist.Albums): Inverse one-to-many towards 'Album' over its foreign key (ArtistId) supplied by the database catalog (FK_AlbumArtistId); the source declares the collection, the schema the relation.",
    "Supplied (Employee.Customers): Inverse one-to-many towards 'Customer' over its foreign key (SupportRepId) supplied by the database catalog (FK_CustomerSupportRepId); the source declares the collection, the schema the relation.",
    "Supplied (Customer.Invoices): Inverse one-to-many towards 'Invoice' over its foreign key (CustomerId) supplied by the database catalog (FK_InvoiceCustomerId); the source declares the collection, the schema the relation.",
    "Supplied (Invoice.InvoiceLines): Inverse one-to-many towards 'InvoiceLine' over its foreign key (InvoiceId) supplied by the database catalog (FK_InvoiceLineInvoiceId); the source declares the collection, the schema the relation.",
    "Supplied (Track.InvoiceLines): Inverse one-to-many towards 'InvoiceLine' over its foreign key (TrackId) supplied by the database catalog (FK_InvoiceLineTrackId); the source declares the collection, the schema the relation.",
    "Supplied (Playlist.PlaylistTracks): Inverse one-to-many towards 'PlaylistTrack' over its foreign key (PlaylistId) supplied by the database catalog (FK_PlaylistTrackPlaylistId); the source declares the collection, the schema the relation.",
    "Supplied (Track.PlaylistTracks): Inverse one-to-many towards 'PlaylistTrack' over its foreign key (TrackId) supplied by the database catalog (FK_PlaylistTrackTrackId); the source declares the collection, the schema the relation.",
    "Supplied (Album.Tracks): Inverse one-to-many towards 'Track' over its foreign key (AlbumId) supplied by the database catalog (FK_TrackAlbumId); the source declares the collection, the schema the relation.",
    "Supplied (Genre.Tracks): Inverse one-to-many towards 'Track' over its foreign key (GenreId) supplied by the database catalog (FK_TrackGenreId); the source declares the collection, the schema the relation.",
    "Supplied (MediaType.Tracks): Inverse one-to-many towards 'Track' over its foreign key (MediaTypeId) supplied by the database catalog (FK_TrackMediaTypeId); the source declares the collection, the schema the relation.",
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
    "Incompleteness (Employee.InverseReportsToNavigation, artifact XML): The collection has no relation behind it, so there is nothing to build its mapping from; the property stays on the class and the mapping leaves it unmapped."
  ]
}
```
