# Notice

The files under `files/` are an excerpt of a third-party project. They are not the whole project and not an unchanged copy of it. `LICENSE.txt` is the licence of the project.

- The notes that name the project, the commit and the path of every file, say whether it was changed, and mark each changed place are in *Changes in the files* at the end of this document; the files hold none of them, so a prompt shows the code alone. A changed file of a project under the Apache License 2.0 keeps one line saying that it was modified from its original.
- `schema.sql` and `fixture.sql` are not files of the project. Their opening note says what they were made from. They hold tables and no rows.
- The description below was kept with the excerpt where this input was taken from. It covers the whole excerpt. This input holds the code files of `Entities/` and `DataDapper/`, without their folders.
- Where the description or a note says `README.md`, it means this document. "The tool" in them is the program the excerpt was first prepared for.
- Changed for this input, in the files and in the description: the first word of a note, references to numbered records of the place of origin, and line endings.

---

## Chinook Web API: one domain, a Dapper and an EF Core data layer

- **Project:** [cwoodruff/ChinookASPNETWebAPI](https://github.com/cwoodruff/ChinookASPNETWebAPI),
  an ASP.NET Core Web API over the Chinook sample database (a music store) whose repositories
  exist twice behind the same interfaces: once on Dapper, once on EF Core.
- **Commit:** `82c89e0e5f6d650b6d6ec30e3499bf895ab4dad8` (2026-07-06).
- **Licence:** MIT, [`LICENSE.txt`](LICENSE.txt).
- **Taken from:** `ChinookASPNETWebAPI/Chinook.Domain/Entities/` (11 entity classes shared by both
  layers), `Chinook.DataEF/ChinookContext.cs` (the fluent configuration) and the eleven
  repositories of `Chinook.DataDapper/Repositories/` and `Chinook.DataEF/Repositories/`.

The project runs against its author's variant of the Chinook schema, in which every primary key
column is called `Id`; `PlaylistTrack` keeps its composite key.

### Schema

`schema.sql` is `Scripts/Chinook_SqlServer.sql` of
[cwoodruff/ChinookDatabase](https://github.com/cwoodruff/ChinookDatabase) at `8065767`, the
database the project's README points at: the eleven tables and their foreign keys, without the
database creation, the indexes and the rows, every table qualified with `{{schema}}`. The
single-column primary keys are renamed from `<Table>Id` to `Id`, because that is the variant the
project runs against - every entity declares `[Key] public int Id`, the fluent configuration maps
it so and the Dapper statements say `Album.Id`; `PlaylistTrack` keeps its two foreign-key columns.

### What was changed

1. **Entities and the context are unchanged** apart from the provenance note.
2. **Both data layers keep their reads.** `Add`, `Update`, `Delete` and the `…Exists` helpers they
   use are left out of every repository: they write - the Dapper layer through Dapper.Contrib,
   which the tool does not read as Dapper - or ask a yes/no question (`AnyAsync`, `count(1)`)
   that the tool does not translate. The `using` of Dapper.Contrib goes with them.
   `EmployeeRepository.GetToReports` of the EF Core layer is left out as well: it hands
   `FindAsync` a query instead of a key, which EF Core rejects at run time.
3. **EF Core reads that the tool reads only in another form are rewritten**, each with a note and
   its original text above it: the tracks of a playlist, of an artist's albums and the invoices of
   a support representative's customers - written as a projected navigation (`Select(p => p.Track)`)
   or as `SelectMany` over a navigation - become a correlated `Any` over the other set; the tool
   reads both shapes as one side of a join. `FindAsync(id)` and `Any` over a collection navigation
   (`c.InvoiceLines.Any(…)`) stay as the project wrote them: the tool reads the first as the filter
   on the key with the one row taken and the second as the subquery correlated by the relation.
4. **Two Dapper queries are corrected.** `PlaylistRepository.GetTrackByPlaylistId` names
   `Playlist.PlaylistId`, a column the schema and the class call `Id`, so it does not run; it
   now says `Playlist.Id`, and its `Track.*` stays as written. `CustomerRepository.GetBySupportRepId`
   filters by `ArtistId`, a column `Customer` does not have, so it does not run either; it now
   says `SupportRepId`, which the method asks for.

Upstream mistakes that do not keep the code from running stay as they are: `GetByArtistId` of
the EF Core track repository and `GetByEmployeeId` of the invoice repository compare with the
literal `5` instead of `id`, and the Dapper `GetByArtistId` of the track repository compares
`A.Id`, another column than its method name promises.

---

## Changes in the files

The notes below stood as comments in the files until 2026-12-20 and were moved here, so that a prompt holds the code without them. Each note is kept as it was written; "the tool" in them is the program the excerpt was first prepared for.

### `Album.cs`

    Excerpt note: taken from cwoodruff/ChinookASPNETWebAPI at 82c89e0, ChinookASPNETWebAPI/Chinook.Domain/Entities/Album.cs.
    Unchanged apart from this note.

### `AlbumRepository.cs`

    Excerpt note: taken from cwoodruff/ChinookASPNETWebAPI at 82c89e0, ChinookASPNETWebAPI/Chinook.DataDapper/Repositories/AlbumRepository.cs.
    Changed: the read-only methods are kept and AlbumExists, Add, Update, Delete are left out,
    because they write through Dapper.Contrib or only serve writing; the using of Dapper.Contrib
    goes with them. See README.md in the folder above.

### `Artist.cs`

    Excerpt note: taken from cwoodruff/ChinookASPNETWebAPI at 82c89e0, ChinookASPNETWebAPI/Chinook.Domain/Entities/Artist.cs.
    Unchanged apart from this note.

### `ArtistRepository.cs`

    Excerpt note: taken from cwoodruff/ChinookASPNETWebAPI at 82c89e0, ChinookASPNETWebAPI/Chinook.DataDapper/Repositories/ArtistRepository.cs.
    Changed: the read-only methods are kept and ArtistExists, Add, Update, Delete are left out,
    because they write through Dapper.Contrib or only serve writing; the using of Dapper.Contrib
    goes with them. See README.md in the folder above.

### `Customer.cs`

    Excerpt note: taken from cwoodruff/ChinookASPNETWebAPI at 82c89e0, ChinookASPNETWebAPI/Chinook.Domain/Entities/Customer.cs.
    Unchanged apart from this note.

### `CustomerRepository.cs`

    Excerpt note: taken from cwoodruff/ChinookASPNETWebAPI at 82c89e0, ChinookASPNETWebAPI/Chinook.DataDapper/Repositories/CustomerRepository.cs.
    Changed: the read-only methods are kept and CustomerExists, Add, Update, Delete are left
    out, because they write through Dapper.Contrib or only serve writing; the using of
    Dapper.Contrib goes with them; in GetBySupportRepId the column ArtistId, which
    Customer does not have, is corrected to SupportRepId. See README.md in the folder above.
    Excerpt note: corrected - the query named the column ArtistId, which Customer does not
    have (the method asks for the support representative), so it did not run.
      was: "Select * From Customer WHERE ArtistId = @Id"

### `Employee.cs`

    Excerpt note: taken from cwoodruff/ChinookASPNETWebAPI at 82c89e0, ChinookASPNETWebAPI/Chinook.Domain/Entities/Employee.cs.
    Unchanged apart from this note.

### `EmployeeRepository.cs`

    Excerpt note: taken from cwoodruff/ChinookASPNETWebAPI at 82c89e0, ChinookASPNETWebAPI/Chinook.DataDapper/Repositories/EmployeeRepository.cs.
    Changed: the read-only methods are kept and EmployeeExists, Add, Update, Delete are left
    out, because they write through Dapper.Contrib or only serve writing; the using of
    Dapper.Contrib goes with them. See README.md in the folder above.

### `Genre.cs`

    Excerpt note: taken from cwoodruff/ChinookASPNETWebAPI at 82c89e0, ChinookASPNETWebAPI/Chinook.Domain/Entities/Genre.cs.
    Unchanged apart from this note.

### `GenreRepository.cs`

    Excerpt note: taken from cwoodruff/ChinookASPNETWebAPI at 82c89e0, ChinookASPNETWebAPI/Chinook.DataDapper/Repositories/GenreRepository.cs.
    Changed: the read-only methods are kept and GenreExists, Add, Update, Delete are left out,
    because they write through Dapper.Contrib or only serve writing; the using of Dapper.Contrib
    goes with them. See README.md in the folder above.

### `Invoice.cs`

    Excerpt note: taken from cwoodruff/ChinookASPNETWebAPI at 82c89e0, ChinookASPNETWebAPI/Chinook.Domain/Entities/Invoice.cs.
    Unchanged apart from this note.

### `InvoiceLine.cs`

    Excerpt note: taken from cwoodruff/ChinookASPNETWebAPI at 82c89e0, ChinookASPNETWebAPI/Chinook.Domain/Entities/InvoiceLine.cs.
    Unchanged apart from this note.

### `InvoiceLineRepository.cs`

    Excerpt note: taken from cwoodruff/ChinookASPNETWebAPI at 82c89e0, ChinookASPNETWebAPI/Chinook.DataDapper/Repositories/InvoiceLineRepository.cs.
    Changed: the read-only methods are kept and InvoiceLineExists, Add, Update, Delete are left
    out, because they write through Dapper.Contrib or only serve writing; the using of
    Dapper.Contrib goes with them. See README.md in the folder above.

### `InvoiceRepository.cs`

    Excerpt note: taken from cwoodruff/ChinookASPNETWebAPI at 82c89e0, ChinookASPNETWebAPI/Chinook.DataDapper/Repositories/InvoiceRepository.cs.
    Changed: the read-only methods are kept and InvoiceExists, Add, Update, Delete are left out,
    because they write through Dapper.Contrib or only serve writing; the using of Dapper.Contrib
    goes with them. See README.md in the folder above.

### `MediaType.cs`

    Excerpt note: taken from cwoodruff/ChinookASPNETWebAPI at 82c89e0, ChinookASPNETWebAPI/Chinook.Domain/Entities/MediaType.cs.
    Unchanged apart from this note.

### `MediaTypeRepository.cs`

    Excerpt note: taken from cwoodruff/ChinookASPNETWebAPI at 82c89e0, ChinookASPNETWebAPI/Chinook.DataDapper/Repositories/MediaTypeRepository.cs.
    Changed: the read-only methods are kept and MediaTypeExists, Add, Update, Delete are left
    out, because they write through Dapper.Contrib or only serve writing; the using of
    Dapper.Contrib goes with them. See README.md in the folder above.

### `Playlist.cs`

    Excerpt note: taken from cwoodruff/ChinookASPNETWebAPI at 82c89e0, ChinookASPNETWebAPI/Chinook.Domain/Entities/Playlist.cs.
    Unchanged apart from this note.

### `PlaylistRepository.cs`

    Excerpt note: taken from cwoodruff/ChinookASPNETWebAPI at 82c89e0, ChinookASPNETWebAPI/Chinook.DataDapper/Repositories/PlaylistRepository.cs.
    Changed: the read-only methods are kept and PlaylistExists, Add, Update, Delete are left
    out, because they write through Dapper.Contrib or only serve writing; the using of
    Dapper.Contrib goes with them; in GetTrackByPlaylistId the column Playlist.PlaylistId, which
    the schema and the class call Id, is corrected. See README.md in the folder above.
    Excerpt note: corrected - the query named the column Playlist.PlaylistId, which the
    schema of this project calls Id (the class Playlist has no PlaylistId either).
      was: "SELECT Track.* FROM Playlist INNER JOIN PlaylistTrack ON Playlist.PlaylistId = PlaylistTrack.PlaylistId INNER JOIN Track ON PlaylistTrack.TrackId = Track.Id WHERE Playlist.PlaylistId = @Id"

### `PlaylistTrack.cs`

    Excerpt note: taken from cwoodruff/ChinookASPNETWebAPI at 82c89e0, ChinookASPNETWebAPI/Chinook.Domain/Entities/PlaylistTrack.cs.
    Unchanged apart from this note.

### `PlaylistTrackRepository.cs`

    Excerpt note: taken from cwoodruff/ChinookASPNETWebAPI at 82c89e0, ChinookASPNETWebAPI/Chinook.DataDapper/Repositories/PlaylistTrackRepository.cs.
    Changed: the read-only methods are kept and Add, Update, Delete are left out, because they
    write through Dapper.Contrib or only serve writing; the using of Dapper.Contrib goes with
    them. See README.md in the folder above.

### `Track.cs`

    Excerpt note: taken from cwoodruff/ChinookASPNETWebAPI at 82c89e0, ChinookASPNETWebAPI/Chinook.Domain/Entities/Track.cs.
    Unchanged apart from this note.

### `TrackRepository.cs`

    Excerpt note: taken from cwoodruff/ChinookASPNETWebAPI at 82c89e0, ChinookASPNETWebAPI/Chinook.DataDapper/Repositories/TrackRepository.cs.
    Changed: the read-only methods are kept and TrackExists, Add, Update, Delete are left out,
    because they write through Dapper.Contrib or only serve writing; the using of Dapper.Contrib
    goes with them. See README.md in the folder above.

### `schema.sql` and `fixture.sql`

The note that opened both scripts until 2026-12-20, when it was moved here because the DDL of `schema.sql` is the database section of a prompt of the variant `schema`:

    Excerpt note: taken from cwoodruff/ChinookDatabase at 8065767, Scripts/Chinook_SqlServer.sql -
    the database the Web API's README points at (Chinook Database 1.4 by Luis Rocha, MIT).
    Changed: the eleven CREATE TABLE statements and the foreign keys are kept; the database
    creation, the indexes and the inserted rows are left out, and every table is qualified with
    {{schema}}, the schema the caller creates, where the script creates in dbo. The single-column
    primary keys are renamed from <Table>Id to Id - AlbumId to Album.Id, ArtistId to Artist.Id
    and so on -, because that is the variant the project runs against: every entity declares
    [Key] public int Id, its fluent configuration maps the table under that name, and its Dapper
    statements say Album.Id; PlaylistTrack keeps PlaylistId and TrackId, which are foreign keys
    as well. The foreign key columns, the types, the lengths, the nullability and the constraint
    names are the script's own.
    
    The test suites put these tables, empty, into a schema of their own as the catalog of the
    excerpt.
