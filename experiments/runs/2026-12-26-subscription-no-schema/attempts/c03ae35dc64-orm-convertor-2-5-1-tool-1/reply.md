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
public static IQuery GetByTrackId02(ISession session, int Id)
{
    return session.CreateSQLQuery(
        """
        SELECT PL.Id, PL.Name
        FROM Playlist AS PL
        INNER JOIN PlaylistTrack PLT ON PL.Id = PLT.PlaylistId
        WHERE PLT.TrackID = :Id
        """)
        .AddScalar("Id", NHibernateUtil.Int32)
        .AddScalar("Name", NHibernateUtil.String)
        .SetParameter("Id", Id);
}
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
SELECT PL.Id, PL.Name
FROM Playlist AS PL
INNER JOIN PlaylistTrack PLT ON PL.Id = PLT.PlaylistId
WHERE PLT.TrackID = @Id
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
public static IQuery GetByInvoiceId02(ISession session, int Id)
{
    return session.CreateSQLQuery(
        """
        SELECT T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice
        FROM Track AS T
        INNER JOIN InvoiceLine IL ON T.Id = IL.TrackId
        WHERE IL.InvoiceID = :Id
        """)
        .AddScalar("Id", NHibernateUtil.Int32)
        .AddScalar("Name", NHibernateUtil.String)
        .AddScalar("AlbumId", NHibernateUtil.Int32)
        .AddScalar("MediaTypeId", NHibernateUtil.Int32)
        .AddScalar("GenreId", NHibernateUtil.Int32)
        .AddScalar("Composer", NHibernateUtil.String)
        .AddScalar("Milliseconds", NHibernateUtil.Int32)
        .AddScalar("Bytes", NHibernateUtil.Int32)
        .AddScalar("UnitPrice", NHibernateUtil.Decimal)
        .SetParameter("Id", Id);
}
}
```

FILE: SqlQuery2.sql | SqlQuery
```sql
SELECT T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice
FROM Track AS T
INNER JOIN InvoiceLine IL ON T.Id = IL.TrackId
WHERE IL.InvoiceID = @Id
```

FILE: GetByPlaylistId02Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Chinook.Domain.Entities;

public static class GetByPlaylistId02Query
{
public static IQuery GetByPlaylistId02(ISession session, int Id)
{
    return session.CreateSQLQuery(
        """
        SELECT T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice
        FROM Track AS T
        INNER JOIN PlaylistTrack PLT ON T.Id = PLT.TrackId
        WHERE PLT.PlayListId = :Id
        """)
        .AddScalar("Id", NHibernateUtil.Int32)
        .AddScalar("Name", NHibernateUtil.String)
        .AddScalar("AlbumId", NHibernateUtil.Int32)
        .AddScalar("MediaTypeId", NHibernateUtil.Int32)
        .AddScalar("GenreId", NHibernateUtil.Int32)
        .AddScalar("Composer", NHibernateUtil.String)
        .AddScalar("Milliseconds", NHibernateUtil.Int32)
        .AddScalar("Bytes", NHibernateUtil.Int32)
        .AddScalar("UnitPrice", NHibernateUtil.Decimal)
        .SetParameter("Id", Id);
}
}
```

FILE: SqlQuery3.sql | SqlQuery
```sql
SELECT T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice
FROM Track AS T
INNER JOIN PlaylistTrack PLT ON T.Id = PLT.TrackId
WHERE PLT.PlayListId = @Id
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
public static IQuery GetByArtistId02(ISession session, int Id)
{
    return session.CreateSQLQuery(
        """
        SELECT T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice
        FROM Track AS T
        INNER JOIN Album A ON T.AlbumId = A.Id
        WHERE A.Id = :Id
        """)
        .AddScalar("Id", NHibernateUtil.Int32)
        .AddScalar("Name", NHibernateUtil.String)
        .AddScalar("AlbumId", NHibernateUtil.Int32)
        .AddScalar("MediaTypeId", NHibernateUtil.Int32)
        .AddScalar("GenreId", NHibernateUtil.Int32)
        .AddScalar("Composer", NHibernateUtil.String)
        .AddScalar("Milliseconds", NHibernateUtil.Int32)
        .AddScalar("Bytes", NHibernateUtil.Int32)
        .AddScalar("UnitPrice", NHibernateUtil.Decimal)
        .SetParameter("Id", Id);
}
}
```

FILE: SqlQuery4.sql | SqlQuery
```sql
SELECT T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice
FROM Track AS T
INNER JOIN Album A ON T.AlbumId = A.Id
WHERE A.Id = @Id
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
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
    "Incompleteness: No database connection is configured, so the catalog cannot supply the facts the target could express; missing facts fall back to conventions (decision 015).",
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
    "Failure (Album): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Failure (Artist): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Failure (Customer): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Failure (Employee): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Failure (Genre): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Failure (Invoice): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Failure (InvoiceLine): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Failure (MediaType): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Failure (Playlist): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Failure (PlaylistTrack): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Failure (Track): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Failure (Album, query GetAll, unit AlbumRepository.cs, artifact CSharpQuery): The query hands over the whole row of 'Album', which NHibernate hands over as an entity of the output, and the output declares none for it: the target did not generate the entity 'Album' the table 'Album' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated; no artifact was generated.",
    "Failure (Album, query GetById, unit AlbumRepository.cs, artifact CSharpQuery): The query hands over the whole row of 'Album', which NHibernate hands over as an entity of the output, and the output declares none for it: the target did not generate the entity 'Album' the table 'Album' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated; no artifact was generated.",
    "Failure (Album, query GetByArtistId, unit AlbumRepository.cs, artifact CSharpQuery): The query hands over the whole row of 'Album', which NHibernate hands over as an entity of the output, and the output declares none for it: the target did not generate the entity 'Album' the table 'Album' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated; no artifact was generated.",
    "Failure (Artist, query GetAll02, unit ArtistRepository.cs, artifact CSharpQuery): The query hands over the whole row of 'Artist', which NHibernate hands over as an entity of the output, and the output declares none for it: the target did not generate the entity 'Artist' the table 'Artist' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated; no artifact was generated.",
    "Failure (Artist, query GetById02, unit ArtistRepository.cs, artifact CSharpQuery): The query hands over the whole row of 'Artist', which NHibernate hands over as an entity of the output, and the output declares none for it: the target did not generate the entity 'Artist' the table 'Artist' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated; no artifact was generated.",
    "Failure (Customer, query GetAll03, unit CustomerRepository.cs, artifact CSharpQuery): The query hands over the whole row of 'Customer', which NHibernate hands over as an entity of the output, and the output declares none for it: the target did not generate the entity 'Customer' the table 'Customer' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated; no artifact was generated.",
    "Failure (Customer, query GetById03, unit CustomerRepository.cs, artifact CSharpQuery): The query hands over the whole row of 'Customer', which NHibernate hands over as an entity of the output, and the output declares none for it: the target did not generate the entity 'Customer' the table 'Customer' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated; no artifact was generated.",
    "Failure (Customer, query GetBySupportRepId, unit CustomerRepository.cs, artifact CSharpQuery): The query hands over the whole row of 'Customer', which NHibernate hands over as an entity of the output, and the output declares none for it: the target did not generate the entity 'Customer' the table 'Customer' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated; no artifact was generated.",
    "Failure (Employee, query GetAll04, unit EmployeeRepository.cs, artifact CSharpQuery): The query hands over the whole row of 'Employee', which NHibernate hands over as an entity of the output, and the output declares none for it: the target did not generate the entity 'Employee' the table 'Employee' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated; no artifact was generated.",
    "Failure (Employee, query GetById04, unit EmployeeRepository.cs, artifact CSharpQuery): The query hands over the whole row of 'Employee', which NHibernate hands over as an entity of the output, and the output declares none for it: the target did not generate the entity 'Employee' the table 'Employee' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated; no artifact was generated.",
    "Failure (Employee, query GetReportsTo, unit EmployeeRepository.cs, artifact CSharpQuery): The query hands over the whole row of 'Employee', which NHibernate hands over as an entity of the output, and the output declares none for it: the target did not generate the entity 'Employee' the table 'Employee' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated; no artifact was generated.",
    "Failure (Employee, query GetDirectReports, unit EmployeeRepository.cs, artifact CSharpQuery): The query hands over the whole row of 'Employee', which NHibernate hands over as an entity of the output, and the output declares none for it: the target did not generate the entity 'Employee' the table 'Employee' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated; no artifact was generated.",
    "Failure (Genre, query GetAll05, unit GenreRepository.cs, artifact CSharpQuery): The query hands over the whole row of 'Genre', which NHibernate hands over as an entity of the output, and the output declares none for it: the target did not generate the entity 'Genre' the table 'Genre' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated; no artifact was generated.",
    "Failure (Genre, query GetById05, unit GenreRepository.cs, artifact CSharpQuery): The query hands over the whole row of 'Genre', which NHibernate hands over as an entity of the output, and the output declares none for it: the target did not generate the entity 'Genre' the table 'Genre' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated; no artifact was generated.",
    "Failure (InvoiceLine, query GetAll06, unit InvoiceLineRepository.cs, artifact CSharpQuery): The query hands over the whole row of 'InvoiceLine', which NHibernate hands over as an entity of the output, and the output declares none for it: the target did not generate the entity 'InvoiceLine' the table 'InvoiceLine' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated; no artifact was generated.",
    "Failure (InvoiceLine, query GetById06, unit InvoiceLineRepository.cs, artifact CSharpQuery): The query hands over the whole row of 'InvoiceLine', which NHibernate hands over as an entity of the output, and the output declares none for it: the target did not generate the entity 'InvoiceLine' the table 'InvoiceLine' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated; no artifact was generated.",
    "Failure (InvoiceLine, query GetByInvoiceId, unit InvoiceLineRepository.cs, artifact CSharpQuery): The query hands over the whole row of 'InvoiceLine', which NHibernate hands over as an entity of the output, and the output declares none for it: the target did not generate the entity 'InvoiceLine' the table 'InvoiceLine' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated; no artifact was generated.",
    "Failure (InvoiceLine, query GetByTrackId, unit InvoiceLineRepository.cs, artifact CSharpQuery): The query hands over the whole row of 'InvoiceLine', which NHibernate hands over as an entity of the output, and the output declares none for it: the target did not generate the entity 'InvoiceLine' the table 'InvoiceLine' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated; no artifact was generated.",
    "Failure (Invoice, query GetAll07, unit InvoiceRepository.cs, artifact CSharpQuery): The query hands over the whole row of 'Invoice', which NHibernate hands over as an entity of the output, and the output declares none for it: the target did not generate the entity 'Invoice' the table 'Invoice' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated; no artifact was generated.",
    "Failure (Invoice, query GetById07, unit InvoiceRepository.cs, artifact CSharpQuery): The query hands over the whole row of 'Invoice', which NHibernate hands over as an entity of the output, and the output declares none for it: the target did not generate the entity 'Invoice' the table 'Invoice' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated; no artifact was generated.",
    "Failure (Invoice, query GetByCustomerId, unit InvoiceRepository.cs, artifact CSharpQuery): The query hands over the whole row of 'Invoice', which NHibernate hands over as an entity of the output, and the output declares none for it: the target did not generate the entity 'Invoice' the table 'Invoice' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated; no artifact was generated.",
    "Failure (MediaType, query GetAll08, unit MediaTypeRepository.cs, artifact CSharpQuery): The query hands over the whole row of 'MediaType', which NHibernate hands over as an entity of the output, and the output declares none for it: the target did not generate the entity 'MediaType' the table 'MediaType' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated; no artifact was generated.",
    "Failure (MediaType, query GetById08, unit MediaTypeRepository.cs, artifact CSharpQuery): The query hands over the whole row of 'MediaType', which NHibernate hands over as an entity of the output, and the output declares none for it: the target did not generate the entity 'MediaType' the table 'MediaType' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated; no artifact was generated.",
    "Failure (Playlist, query GetAll09, unit PlaylistRepository.cs, artifact CSharpQuery): The query hands over the whole row of 'Playlist', which NHibernate hands over as an entity of the output, and the output declares none for it: the target did not generate the entity 'Playlist' the table 'Playlist' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated; no artifact was generated.",
    "Failure (Playlist, query GetById09, unit PlaylistRepository.cs, artifact CSharpQuery): The query hands over the whole row of 'Playlist', which NHibernate hands over as an entity of the output, and the output declares none for it: the target did not generate the entity 'Playlist' the table 'Playlist' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated; no artifact was generated.",
    "Failure (Track, query GetTrackByPlaylistId, unit PlaylistRepository.cs, artifact CSharpQuery): The query hands over the whole row of 'Track', which NHibernate hands over as an entity of the output, and the output declares none for it: the target did not generate the entity 'Track' the table 'Track' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated; no artifact was generated.",
    "Incompleteness (query GetTrackByPlaylistId, unit PlaylistRepository.cs, artifact CSharpQuery): The column 'Track.*' of the result carries no name, so no AddScalar declares the row; NHibernate reads its columns in the types the driver reports.",
    "Fallback (query GetByTrackId02, unit PlaylistRepository.cs, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table 'Playlist', for which the output declares none: the target did not generate the entity 'Playlist' the table 'Playlist' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Fallback (query GetByTrackId02, unit PlaylistRepository.cs, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table 'PlaylistTrack', for which the output declares none: the target did not generate the entity 'PlaylistTrack' the table 'PlaylistTrack' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Failure (PlaylistTrack, query GetAll10, unit PlaylistTrackRepository.cs, artifact CSharpQuery): The query hands over the whole row of 'PlaylistTrack', which NHibernate hands over as an entity of the output, and the output declares none for it: the target did not generate the entity 'PlaylistTrack' the table 'PlaylistTrack' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated; no artifact was generated.",
    "Failure (PlaylistTrack, query GetByPlaylistId, unit PlaylistTrackRepository.cs, artifact CSharpQuery): The query hands over the whole row of 'PlaylistTrack', which NHibernate hands over as an entity of the output, and the output declares none for it: the target did not generate the entity 'PlaylistTrack' the table 'PlaylistTrack' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated; no artifact was generated.",
    "Failure (PlaylistTrack, query GetByTrackId03, unit PlaylistTrackRepository.cs, artifact CSharpQuery): The query hands over the whole row of 'PlaylistTrack', which NHibernate hands over as an entity of the output, and the output declares none for it: the target did not generate the entity 'PlaylistTrack' the table 'PlaylistTrack' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated; no artifact was generated.",
    "Failure (Track, query GetAll11, unit TrackRepository.cs, artifact CSharpQuery): The query hands over the whole row of 'Track', which NHibernate hands over as an entity of the output, and the output declares none for it: the target did not generate the entity 'Track' the table 'Track' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated; no artifact was generated.",
    "Failure (Track, query GetById10, unit TrackRepository.cs, artifact CSharpQuery): The query hands over the whole row of 'Track', which NHibernate hands over as an entity of the output, and the output declares none for it: the target did not generate the entity 'Track' the table 'Track' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated; no artifact was generated.",
    "Fallback (query GetByInvoiceId02, unit TrackRepository.cs, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table 'Track', for which the output declares none: the target did not generate the entity 'Track' the table 'Track' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Fallback (query GetByInvoiceId02, unit TrackRepository.cs, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table 'InvoiceLine', for which the output declares none: the target did not generate the entity 'InvoiceLine' the table 'InvoiceLine' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Fallback (query GetByPlaylistId02, unit TrackRepository.cs, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table 'Track', for which the output declares none: the target did not generate the entity 'Track' the table 'Track' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Fallback (query GetByPlaylistId02, unit TrackRepository.cs, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table 'PlaylistTrack', for which the output declares none: the target did not generate the entity 'PlaylistTrack' the table 'PlaylistTrack' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Fallback (query GetByArtistId02, unit TrackRepository.cs, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table 'Track', for which the output declares none: the target did not generate the entity 'Track' the table 'Track' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Fallback (query GetByArtistId02, unit TrackRepository.cs, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table 'Album', for which the output declares none: the target did not generate the entity 'Album' the table 'Album' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Failure (Track, query GetByAlbumId, unit TrackRepository.cs, artifact CSharpQuery): The query hands over the whole row of 'Track', which NHibernate hands over as an entity of the output, and the output declares none for it: the target did not generate the entity 'Track' the table 'Track' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated; no artifact was generated.",
    "Failure (Track, query GetByGenreId, unit TrackRepository.cs, artifact CSharpQuery): The query hands over the whole row of 'Track', which NHibernate hands over as an entity of the output, and the output declares none for it: the target did not generate the entity 'Track' the table 'Track' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated; no artifact was generated.",
    "Failure (Track, query GetByMediaTypeId, unit TrackRepository.cs, artifact CSharpQuery): The query hands over the whole row of 'Track', which NHibernate hands over as an entity of the output, and the output declares none for it: the target did not generate the entity 'Track' the table 'Track' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated; no artifact was generated."
  ]
}
```
