# Notice

The files under `files/` are an excerpt of a third-party project. They are not the whole project and not an unchanged copy of it. `LICENSE.txt` is the licence of the project.

- The notes that name the project, the commit and the path of every file, say whether it was changed, and mark each changed place are in *Changes in the files* at the end of this document; the files hold none of them, so a prompt shows the code alone. A changed file of a project under the Apache License 2.0 keeps one line saying that it was modified from its original.
- `schema.sql` and `fixture.sql` are not files of the project. Their opening note says what they were made from. They hold tables and no rows.
- The description below was kept with the excerpt where this input was taken from. It covers the whole excerpt. This input holds the code files of `Data/` and `Queries/`, without their folders.
- Where the description or a note says `README.md`, it means this document. "The tool" in them is the program the excerpt was first prepared for.
- Changed for this input, in the files and in the description: the first word of a note, references to numbered records of the place of origin, and line endings.

---

## Cofoundry: pages, directories, templates, users and roles

- **Project:** [cofoundry-cms/cofoundry](https://github.com/cofoundry-cms/cofoundry), a content
  management system on ASP.NET Core; EF Core 10 with SQL Server as its only database.
- **Commit:** `d3b30b1016c509c077ed1518d8a30864dcd799ed` (2026-02-13).
- **Licence:** MIT, [`LICENSE.txt`](LICENSE.txt).
- **Taken from:** `src/Cofoundry.Domain/Data/DbContext/` - 29 of the 47 entity classes there with
  their `IEntityTypeConfiguration<T>` classes and the context `CofoundryDbContext`: pages, their
  versions, blocks, tags, groups, access rules and publish status; page directories with their
  closure, paths, locales and access rules; templates and their regions; block types; users, user
  areas, email domains, roles and permissions; tags, locales and image assets. And from
  `src/Cofoundry.Domain/Domain/{Pages,PageDirectories,PageTemplates,PageBlockTypes,Users,Roles,Locales}/Queries/`
  the query handlers that read the context, each of which runs its queries over
  `CofoundryDbContext` directly.

### Schema

`schema.sql` is the schema of the 29 tables, scripted from a database built by the project's own
installation scripts at the same commit (`src/Cofoundry.Domain/Install/Db/Schema/00001.sql` to
`00010.sql`, run in order): Cofoundry publishes no single DDL script, and its scripts create the
tables and then alter, rename and drop along the versions. Columns, defaults, primary keys and
unique constraints are those of that database; the foreign keys between these tables are kept and
the nine that lead out of the excerpt left out, with the check constraints, the triggers and the
indexes, and `Cofoundry` is replaced by `{{schema}}`.

### What was changed

Every change is marked where it stands, with a note and, for a query, the project's text above
it; the opening note of each file says whether the file was changed.

1. **The context keeps the `DbSet` properties of the excerpt's entities only.** The tool takes a
   `DbSet` for an entity of the conversion, and the classes of the other eighteen - custom
   entities, documents, settings, rewrite rules, authentication logs and the rest - are not here.
2. **Four navigations to entities outside the excerpt are left out** with the relations that
   configure them: `CustomEntityDefinition` of `Page` and `PageTemplate`, `EntityDefinition` of
   `Permission`, and the collection `CustomEntityVersionPageBlocks` of `PageBlockType`. The key
   columns stay.
3. **`ImageAsset.DefaultAnchorLocation` is typed `int?`**, the type of its column
   `ImageCropAnchorLocationId`, instead of the project's enum `ImageAnchorLocation`, which is not
   part of the excerpt and which no Java target could compile.
4. **Fifteen handlers are left out** because nothing in them is a query the tool translates: six
   ask a yes/no question with `AnyAsync` (`DoesPageHaveDraftVersion`, `IsPagePathUnique`,
   `IsPageDirectoryPathUnique`, `IsRoleTitleUnique`, `IsUserEmailAddressUnique`,
   `IsUsernameUnique`); five search handlers (`SearchPageRenderSummaries`, `SearchPageSummaries`,
   `SearchPageTemplateSummaries`, `SearchRoles`, `SearchUserSummaries`) compose their query at run
   time from the optional criteria of the search; `GetPageEntityMicroSummariesByIdRange` projects
   an intermediate result that the tool reads as a lateral reference;
   `GetPageRenderSummariesByIdRange` filters by a publish status chosen at run time (change 7);
   and `GetPageRoutingInfoByCustomEntityIdRange` and `ValidateUserAccountRecoveryByEmail` query
   custom entities and authorized tasks, which are not part of the excerpt.
5. **The project's query extensions are written as what they wrap.** Most queries are composed
   from Cofoundry's own extension methods over `IQueryable` (`FilterActive`, `FilterById`,
   `FilterByPageId`, `FilterByUserArea`, `OrderByLatest`, `IncludeForSummary` and others, in
   `Data/DbContext/**/*QueryExtensions.cs` of the project). The tool does not see the body of a
   method and drops a step it does not know with a `Loss`, which here would drop the filter; so
   each call is written as the `Where` (`OrderBy`, `Include`) its body consists of, with the call
   in a note at the end of the line. The `FilterActive` of `Page` returns the pages unchanged and
   is left out. Where the argument of a call is more than a name or a member of one
   (`query.PageVersionId.Value`, `tokenResult.Data.UserId`), it is evaluated into a local before
   the query, as the call evaluates it, and so is the enum constant `(int)WorkFlowStatus.Draft`
   in the predicate of `GetUpdatePageDraftVersionCommandById`: `WorkFlowStatus` is not part of
   the excerpt, so the tool reads its member as a value of the scope and cannot type it through
   the cast; `!x.HasValue` in the bodies of `FilterCanSignIn` and `FilterNotDeleted` is written
   `x == null`, the form the tool reads.
6. **A query the tool reads only in another form is rewritten**: the inherited access rules of a
   page and of a page directory filter by `d.AncestorPageDirectory.AccessRules.Count != 0`, a
   path into a collection, which becomes a correlated `Any` over `PageDirectoryAccessRules`
   matching the ancestor directory.
7. **Queries the tool does not translate are left out**, their text kept as a comment:
   `FilterByStatus` with a status the caller passes (`GetPageRenderDetailsById`,
   `GetPageRenderDetailsByIdRange`, `GetPageRenderSummaryById`) picks one of two filters by the
   value, so the query is chosen at run time - with the constant `Latest`
   (`GetPageSummariesByIdRange`) it is the filter of its branch; the join along two associations
   in `GetPageRegionDetailsByPageVersionId`; the `CountAsync` of `GetPageTemplateDetailsById`; and
   in `GetPageRouteLookup` two statements of LINQ over versions already in memory, which the tool
   takes for a query because `PageRoute`, whose member they read, is not part of the excerpt, and the private classes that carry its projections, which the tool would read
   as entities; and in `GetPageVersionBlockRenderDetailsById` the lookup of a template among the
   templates of a block type summary already in memory, taken for a query over a table
   `Templates` for the same reason (`PageBlockTypeSummary` is not part of the excerpt).
8. **The write is left out**: `AuthenticateUserCredentials` rehashes a password and saves the
   user; the method, its call and the helper it uses go.
9. **An upstream mistake is corrected**: `PageGroup.ParentGroupId` maps by convention to a
   column `ParentGroupId`, while the project's installation script creates `ParentPageGroupId`,
   so no query over page groups runs against the project's own schema; `PageGroupMap` names the
   column. The project marks its page groups obsolete.

Named projections (`new PageGroupMicroSummary { … }`), `Include`, `ThenInclude` and
`ToDictionaryAsync` stay as the project wrote them: the tool materializes the entity instead of a
named projection and leaves the other three out, each with a `Loss`, and none of it changes the
rows a query returns.

---

## Changes in the files

The notes below stood as comments in the files until 2026-12-20 and were moved here, so that a prompt holds the code without them. Each note is kept as it was written; "the tool" in them is the program the excerpt was first prepared for.

### `AuthenticateUserCredentialsQueryHandler.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Domain/Users/Queries/AuthenticateUserCredentialsQueryHandler.cs.
    Changed: the project's query extensions are written as the Where (OrderBy, Include) each one wraps,
    and what the tool does not read is rewritten or left out, each change marked where it stands.
    See README.md in the folder.
    Excerpt note: left out - the call rehashes the password and saves the user, a write. The project's text:
    await RehashPasswordIfNeededAsync(query, passwordVerificationResult, dbUser);
    Excerpt note: was .FilterByUserArea(userAreaCode)
    Excerpt note: was .FilterCanSignIn()
    Excerpt note: RehashPasswordIfNeededAsync is left out - it updates the password hash and saves the user,
    a write, and the helper that hashes it goes with it (field, constructor parameter and assignment).

### `CofoundryDbContext.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/CofoundryDbContext.cs.
    Changed: the DbSet properties of the entities outside the excerpt are left out, marked where they
    stood. See README.md in the folder.
    Excerpt note: the DbSet properties of the entities outside the excerpt are left out - authorized tasks,
    asset file cleanup, custom entities and their definitions, entity definitions, document assets, IP
    addresses, rewrite rules, settings, user authentication logs and unstructured data dependencies -,
    because the tool takes a DbSet for an entity of the conversion and none of their classes is here.

### `EmailDomain.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Users/EmailDomain.cs.
    Unchanged apart from this note.

### `EmailDomainMap.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Users/EmailDomainMap.cs.
    Unchanged apart from this note.

### `GetAllActiveLocalesQueryHandler.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Domain/Locales/Queries/GetAllActiveLocalesQueryHandler.cs.
    Unchanged apart from this note.

### `GetAllPageBlockTypeSummariesQueryHandler.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Domain/PageBlockTypes/Queries/GetAllPageBlockTypeSummariesQueryHandler.cs.
    Changed: the project's query extensions are written as the Where (OrderBy, Include) each one wraps,
    and what the tool does not read is rewritten or left out, each change marked where it stands.
    See README.md in the folder.
    Excerpt note: was .FilterActive()

### `GetAllPageDirectoryRoutesQueryHandler.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Domain/PageDirectories/Queries/GetAllPageDirectoryRoutesQueryHandler.cs.
    Changed: the project's query extensions are written as the Where (OrderBy, Include) each one wraps,
    and what the tool does not read is rewritten or left out, each change marked where it stands.
    See README.md in the folder.

### `GetAllPageGroupMicroSummariesQueryHandler.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Domain/Pages/Queries/GetAllPageGroupMicroSummariesQueryHandler.cs.
    Unchanged apart from this note.

### `GetAllPageGroupSummariesQueryHandler.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Domain/Pages/Queries/GetAllPageGroupSummariesQueryHandler.cs.
    Unchanged apart from this note.

### `GetAllPageTemplateMicroSummariesQueryHandler.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Domain/PageTemplates/Queries/GetAllPageTemplateMicroSummariesQueryHandler.cs.
    Changed: the project's query extensions are written as the Where (OrderBy, Include) each one wraps,
    and what the tool does not read is rewritten or left out, each change marked where it stands.
    See README.md in the folder.
    Excerpt note: was .FilterActive()

### `GetPageAccessRuleSetDetailsByPageIdQueryHandler.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Domain/Pages/Queries/AccessRules/GetPageAccessRuleSetDetailsByPageIdQueryHandler.cs.
    Changed: the project's query extensions are written as the Where (OrderBy, Include) each one wraps,
    and what the tool does not read is rewritten or left out, each change marked where it stands.
    See README.md in the folder.
    Excerpt note: .FilterActive() is left out - the FilterActive of Page returns the pages unchanged (PageQueryExtensions)
    Excerpt note: was .FilterById(query.PageId)
    Excerpt note: rewritten - FilterByDescendantId as the Where it wraps (PageDirectoryClosureQueryExtensions),
    and the count of the ancestor's access rules through the collection AccessRules, a path the tool does not
    read, as a correlated Any over the access rules of the same directory. The project's text:
    var dbInheritedRules = await _dbContext

### `GetPageDetailsByIdQueryHandler.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Domain/Pages/Queries/GetPageDetailsByIdQueryHandler.cs.
    Changed: the project's query extensions are written as the Where (OrderBy, Include) each one wraps,
    and what the tool does not read is rewritten or left out, each change marked where it stands.
    See README.md in the folder.
    Excerpt note: was .FilterActive()
    Excerpt note: was .FilterByPageId(id)

### `GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Domain/PageDirectories/Queries/AccessRules/GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.cs.
    Changed: the project's query extensions are written as the Where (OrderBy, Include) each one wraps,
    and what the tool does not read is rewritten or left out, each change marked where it stands.
    See README.md in the folder.
    Excerpt note: was .FilterById(query.PageDirectoryId)
    Excerpt note: rewritten - FilterByDescendantId and FilterNotSelfReferencing as the Where each wraps
    (PageDirectoryClosureQueryExtensions), and the count of the ancestor's access rules through the collection
    AccessRules, a path the tool does not read, as a correlated Any over the access rules of the same
    directory. The project's text:
    var dbInheritedRules = await _dbContext

### `GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Domain/PageDirectories/Queries/GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.cs.
    Changed: the project's query extensions are written as the Where (OrderBy, Include) each one wraps,
    and what the tool does not read is rewritten or left out, each change marked where it stands.
    See README.md in the folder.

### `GetPageDirectoryTreeQueryHandler.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Domain/PageDirectories/Queries/GetPageDirectoryTreeQueryHandler.cs.
    Changed: the project's query extensions are written as the Where (OrderBy, Include) each one wraps,
    and what the tool does not read is rewritten or left out, each change marked where it stands.
    See README.md in the folder.

### `GetPageRegionDetailsByPageVersionIdQueryHandler.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Domain/Pages/Queries/GetPageRegionDetailsByPageVersionIdQueryHandler.cs.
    Changed: the project's query extensions are written as the Where (OrderBy, Include) each one wraps,
    and what the tool does not read is rewritten or left out, each change marked where it stands.
    See README.md in the folder.
    Excerpt note: was .FilterActive()
    Excerpt note: left out - the query joins along v.PageTemplate.PageTemplateRegions, a path across two
    associations, which the tool does not read. The project's text:
    var dbRegions = await _dbContext

### `GetPageRenderDetailsByIdQueryHandler.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Domain/Pages/Queries/GetPageRenderDetailsByIdQueryHandler.cs.
    Changed: the project's query extensions are written as the Where (OrderBy, Include) each one wraps,
    and what the tool does not read is rewritten or left out, each change marked where it stands.
    See README.md in the folder.
    Excerpt note: rewritten - FilterActive, FilterByPageId and FilterByPageVersionId as the Where each wraps
    (PageVersionQueryExtensions), the argument of FilterByPageVersionId evaluated before the query, as the
    call evaluates it. The project's text:
    result = await _dbContext
    Excerpt note: left out - FilterByStatus picks its filter by the status the caller passes - with the publish date for Published, without
    it otherwise -, so the query is chosen at run time, which the tool does not read. The project's text:
    var queryResult = await _dbContext
    Excerpt note: was .FilterActive()

### `GetPageRenderDetailsByIdRangeQueryHandler.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Domain/Pages/Queries/GetPageRenderDetailsByIdRangeQueryHandler.cs.
    Changed: the project's query extensions are written as the Where (OrderBy, Include) each one wraps,
    and what the tool does not read is rewritten or left out, each change marked where it stands.
    See README.md in the folder.
    Excerpt note: left out - FilterByStatus picks its filter by the status the caller passes - with the publish date for Published, without
    it otherwise -, so the query is chosen at run time, which the tool does not read. The project's text:
    var dbResults = await _dbContext
    Excerpt note: was .FilterActive()

### `GetPageRenderSummaryByIdQueryHandler.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Domain/Pages/Queries/GetPageRenderSummaryByIdQueryHandler.cs.
    Changed: the project's query extensions are written as the Where (OrderBy, Include) each one wraps,
    and what the tool does not read is rewritten or left out, each change marked where it stands.
    See README.md in the folder.
    Excerpt note: rewritten - FilterActive, FilterByPageId and FilterByPageVersionId as the Where each wraps
    (PageVersionQueryExtensions), the argument of FilterByPageVersionId evaluated before the query, as the
    call evaluates it. The project's text:
    result = await _dbContext
    Excerpt note: left out - FilterByStatus picks its filter by the status the caller passes - with the publish date for Published, without
    it otherwise -, so the query is chosen at run time, which the tool does not read. The project's text:
    result = await _dbContext

### `GetPageRouteLookupQueryHandler.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Domain/Pages/Queries/GetPageRouteLookupQueryHandler.cs.
    Changed: the project's query extensions are written as the Where (OrderBy, Include) each one wraps,
    and what the tool does not read is rewritten or left out, each change marked where it stands.
    See README.md in the folder.
    Excerpt note: .FilterActive() is left out - the FilterActive of Page returns the pages unchanged (PageQueryExtensions)
    Excerpt note: was .FilterActive()
    Excerpt note: was .FilterActive()
    Excerpt note: was .OrderByDefault()
    Excerpt note: left out - LINQ over the versions already in memory, which the tool takes for a query
    because PageRoute, whose member Versions is, is not part of the excerpt. The project's text:
    pageRoute.HasDraftVersion = pageRoute.Versions.Any(v => v.WorkFlowStatus == WorkFlowStatus.Draft);
    pageRoute.HasPublishedVersion = pageRoute.Versions.Any(v => v.WorkFlowStatus == WorkFlowStatus.Published);
    Excerpt note: the private classes PageQueryResult, PageVersionQueryResult and PageTemplateQueryResult
    are left out - they only carry what the projections of this handler return, and the tool reads every
    class of a unit that is not a query as an entity, which these are not.

### `GetPageSummariesByIdRangeQueryHandler.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Domain/Pages/Queries/GetPageSummariesByIdRangeQueryHandler.cs.
    Changed: the project's query extensions are written as the Where (OrderBy, Include) each one wraps,
    and what the tool does not read is rewritten or left out, each change marked where it stands.
    See README.md in the folder.
    Excerpt note: rewritten - FilterByStatus with the constant Latest as the Where of its branch for every
    status but Published, the status evaluated before the query, as the call evaluates it; FilterActive as
    its Where (PagePublishStatusQueryExtensions). The project's text:
    var results = await _dbContext

### `GetPageTemplateDetailsByIdQueryHandler.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Domain/PageTemplates/Queries/GetPageTemplateDetailsByIdQueryHandler.cs.
    Changed: the project's query extensions are written as the Where (OrderBy, Include) each one wraps,
    and what the tool does not read is rewritten or left out, each change marked where it stands.
    See README.md in the folder.
    Excerpt note: left out - the query ends in CountAsync, a scalar the tool does not translate. The project's text:
    queryModel.NumPages = await _dbContext

### `GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Domain/Pages/Queries/GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.cs.
    Changed: the project's query extensions are written as the Where (OrderBy, Include) each one wraps,
    and what the tool does not read is rewritten or left out, each change marked where it stands.
    See README.md in the folder.
    Excerpt note: was .FilterActive()

### `GetPageVersionBlockRenderDetailsByIdQueryHandler.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Domain/Pages/Queries/GetPageVersionBlockRenderDetailsByIdQueryHandler.cs.
    Changed: the project's query extensions are written as the Where (OrderBy, Include) each one wraps,
    and what the tool does not read is rewritten or left out, each change marked where it stands.
    See README.md in the folder.
    Excerpt note: was .FilterActive()
    Excerpt note: was .FilterActive()
    Excerpt note: left out - LINQ over the templates of a block type summary already in memory, which the tool
    takes for a query because PageBlockTypeSummary, whose member it reads, is not part of the excerpt
    ; a query over a table Templates would come out of it. The project's text:
    var template = blockType

### `GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Domain/Pages/Queries/GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.cs.
    Unchanged apart from this note.

### `GetPageVersionSummariesByPageIdQueryHandler.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Domain/Pages/Queries/GetPageVersionSummariesByPageIdQueryHandler.cs.
    Changed: the project's query extensions are written as the Where (OrderBy, Include) each one wraps,
    and what the tool does not read is rewritten or left out, each change marked where it stands.
    See README.md in the folder.
    Excerpt note: was .FilterActive()
    Excerpt note: was .FilterByPageId(id)
    Excerpt note: was .OrderByLatest();

### `GetRoleDetailsByRoleCodeQueryHandler.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Domain/Roles/Queries/GetRoleDetailsByRoleCodeQueryHandler.cs.
    Unchanged apart from this note.

### `GetUpdateCurrentUserCommandByIdQueryHandler.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Domain/Users/Queries/GetUpdateCurrentUserCommandByIdQueryHandler.cs.
    Changed: the project's query extensions are written as the Where (OrderBy, Include) each one wraps,
    and what the tool does not read is rewritten or left out, each change marked where it stands.
    See README.md in the folder.
    Excerpt note: rewritten - FilterCanSignIn and FilterById as the Where each wraps (UserQueryExtensions),
    !HasValue of a nullable date as its comparison with null, and the argument of FilterById evaluated before
    the query, as the call evaluates it. The project's text, up to the projection:
    var user = await _dbContext

### `GetUpdatePageAccessRuleSetCommandByIdQueryHandler.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Domain/Pages/Queries/AccessRules/GetUpdatePageAccessRuleSetCommandByIdQueryHandler.cs.
    Changed: the project's query extensions are written as the Where (OrderBy, Include) each one wraps,
    and what the tool does not read is rewritten or left out, each change marked where it stands.
    See README.md in the folder.
    Excerpt note: was .FilterById(query.Id)

### `GetUpdatePageCommandByIdQueryHandler.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Domain/Pages/Queries/GetUpdatePageCommandByIdQueryHandler.cs.
    Changed: the project's query extensions are written as the Where (OrderBy, Include) each one wraps,
    and what the tool does not read is rewritten or left out, each change marked where it stands.
    See README.md in the folder.
    Excerpt note: .FilterActive() is left out - the FilterActive of Page returns the pages unchanged (PageQueryExtensions)
    Excerpt note: was .FilterById(query.Id)

### `GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Domain/PageDirectories/Queries/AccessRules/GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.cs.
    Changed: the project's query extensions are written as the Where (OrderBy, Include) each one wraps,
    and what the tool does not read is rewritten or left out, each change marked where it stands.
    See README.md in the folder.
    Excerpt note: was .FilterById(query.Id)

### `GetUpdatePageDirectoryCommandByIdQueryHandler.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Domain/PageDirectories/Queries/GetUpdatePageDirectoryCommandByIdQueryHandler.cs.
    Changed: the project's query extensions are written as the Where (OrderBy, Include) each one wraps,
    and what the tool does not read is rewritten or left out, each change marked where it stands.
    See README.md in the folder.
    Excerpt note: was .FilterById(query.Id)

### `GetUpdatePageDraftVersionCommandByIdQueryHandler.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Domain/Pages/Queries/GetUpdatePageDraftVersionCommandByIdQueryHandler.cs.
    Changed: the project's query extensions are written as the Where (OrderBy, Include) each one wraps,
    and what the tool does not read is rewritten or left out, each change marked where it stands.
    See README.md in the folder.
    Excerpt note: evaluated into a local before the query (README, change 5)
    Excerpt note: was .FilterActive()
    Excerpt note: was .FilterByPageId(query.Id)
    Excerpt note: was == (int)WorkFlowStatus.Draft

### `GetUpdatePageVersionBlockCommandByIdQueryHandler.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Domain/Pages/Queries/GetUpdatePageVersionBlockCommandByIdQueryHandler.cs.
    Unchanged apart from this note.

### `GetUpdateUserCommandByIdQueryHandler.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Domain/Users/Queries/GetUpdateUserCommandByIdQueryHandler.cs.
    Changed: the project's query extensions are written as the Where (OrderBy, Include) each one wraps,
    and what the tool does not read is rewritten or left out, each change marked where it stands.
    See README.md in the folder.
    Excerpt note: was .FilterNotDeleted()
    Excerpt note: was .FilterNotSystemAccount()
    Excerpt note: was .FilterById(query.Id)

### `GetUserDetailsByIdQueryHandler.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Domain/Users/Queries/GetUserDetailsByIdQueryHandler.cs.
    Unchanged apart from this note.

### `GetUserMicroSummaryByEmailQueryHandler.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Domain/Users/Queries/GetUserMicroSummaryByEmailQueryHandler.cs.
    Changed: the project's query extensions are written as the Where (OrderBy, Include) each one wraps,
    and what the tool does not read is rewritten or left out, each change marked where it stands.
    See README.md in the folder.
    Excerpt note: was .FilterByUserArea(query.UserAreaCode)

### `GetUserMicroSummaryByIdQueryHandler.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Domain/Users/Queries/GetUserMicroSummaryByIdQueryHandler.cs.
    Unchanged apart from this note.

### `GetUserMicroSummaryByUsernameQueryHandler.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Domain/Users/Queries/GetUserMicroSummaryByUsernameQueryHandler.cs.
    Changed: the project's query extensions are written as the Where (OrderBy, Include) each one wraps,
    and what the tool does not read is rewritten or left out, each change marked where it stands.
    See README.md in the folder.
    Excerpt note: was .FilterByUserArea(query.UserAreaCode)

### `GetUserSummaryByIdQueryHandler.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Domain/Users/Queries/GetUserSummaryByIdQueryHandler.cs.
    Changed: the project's query extensions are written as the Where (OrderBy, Include) each one wraps,
    and what the tool does not read is rewritten or left out, each change marked where it stands.
    See README.md in the folder.
    Excerpt note: was .IncludeForSummary()
    Excerpt note: was .FilterById(query.UserId)

### `ImageAsset.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Assets/ImageAsset.cs.
    Changed: the property typed with an enum outside the excerpt is written with the type of its column,
    marked where it stands. See README.md in the folder.
    Excerpt note: the project types this property with its enum ImageAnchorLocation, which is not part of
    the excerpt; it is written as int?, the type of its column ImageCropAnchorLocationId.
    Original: public ImageAnchorLocation? DefaultAnchorLocation { get; set; }

### `ImageAssetGroup.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Assets/ImageAssetGroup.cs.
    Unchanged apart from this note.

### `ImageAssetGroupItem.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Assets/ImageAssetGroupItem.cs.
    Unchanged apart from this note.

### `ImageAssetGroupItemMap.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Assets/ImageAssetGroupItemMap.cs.
    Unchanged apart from this note.

### `ImageAssetGroupMap.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Assets/ImageAssetGroupMap.cs.
    Unchanged apart from this note.

### `ImageAssetMap.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Assets/ImageAssetMap.cs.
    Unchanged apart from this note.

### `ImageAssetTag.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Assets/ImageAssetTag.cs.
    Unchanged apart from this note.

### `ImageAssetTagMap.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Assets/ImageAssetTagMap.cs.
    Unchanged apart from this note.

### `Locale.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Locales/Locale.cs.
    Unchanged apart from this note.

### `LocaleMap.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Locales/LocaleMap.cs.
    Unchanged apart from this note.

### `Page.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Pages/Page.cs.
    Changed: the navigation to an entity outside the excerpt is left out, marked where it stood. See README.md in the folder.
    Excerpt note: the navigation CustomEntityDefinition is left out: it leads to an entity outside the excerpt, and CustomEntityDefinitionCode above keeps its column.

### `PageAccessRule.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Pages/PageAccessRule.cs.
    Unchanged apart from this note.

### `PageAccessRuleMap.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Pages/PageAccessRuleMap.cs.
    Unchanged apart from this note.

### `PageBlockType.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Pages/PageBlockType.cs.
    Changed: the navigation to an entity outside the excerpt is left out, marked where it stood. See README.md in the folder.
    Excerpt note: the collection CustomEntityVersionPageBlocks is left out: its elements are an entity outside the excerpt.

### `PageBlockTypeMap.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Pages/PageBlockTypeMap.cs.
    Unchanged apart from this note.

### `PageBlockTypeTemplate.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Pages/PageBlockTypeTemplate.cs.
    Unchanged apart from this note.

### `PageBlockTypeTemplateMap.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Pages/PageBlockTypeTemplateMap.cs.
    Unchanged apart from this note.

### `PageDirectory.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Pages/PageDirectory.cs.
    Unchanged apart from this note.

### `PageDirectoryAccessRule.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Pages/PageDirectoryAccessRule.cs.
    Unchanged apart from this note.

### `PageDirectoryAccessRuleMap.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Pages/PageDirectoryAccessRuleMap.cs.
    Unchanged apart from this note.

### `PageDirectoryClosure.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Pages/PageDirectoryClosure.cs.
    Unchanged apart from this note.

### `PageDirectoryClosureMap.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Pages/PageDirectoryClosureMap.cs.
    Unchanged apart from this note.

### `PageDirectoryLocale.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Pages/PageDirectoryLocale.cs.
    Unchanged apart from this note.

### `PageDirectoryLocaleMap.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Pages/PageDirectoryLocaleMap.cs.
    Unchanged apart from this note.

### `PageDirectoryMap.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Pages/PageDirectoryMap.cs.
    Unchanged apart from this note.

### `PageDirectoryPath.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Pages/PageDirectoryPath.cs.
    Unchanged apart from this note.

### `PageDirectoryPathMap.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Pages/PageDirectoryPathMap.cs.
    Unchanged apart from this note.

### `PageGroup.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Pages/PageGroup.cs.
    Unchanged apart from this note.

### `PageGroupItem.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Pages/PageGroupItem.cs.
    Unchanged apart from this note.

### `PageGroupItemMap.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Pages/PageGroupItemMap.cs.
    Unchanged apart from this note.

### `PageGroupMap.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Pages/PageGroupMap.cs.
    Changed: the column of ParentGroupId is named, an upstream mistake corrected where it stands.
    See README.md in the folder.
    Excerpt note: added - the project maps ParentGroupId by convention to a column ParentGroupId, but its
    installation script creates the column ParentPageGroupId (00001.sql), so no query over page groups
    runs against the project's own schema; the column is named here.

### `PageMap.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Pages/PageMap.cs.
    Changed: the relation to an entity outside the excerpt is left out, marked where it stood. See README.md in the folder.
    Excerpt note: the relation to CustomEntityDefinition is left out with its navigation (see Page.cs).

### `PagePublishStatusQuery.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Pages/PagePublishStatusQuery.cs.
    Unchanged apart from this note.

### `PagePublishStatusQueryMap.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Pages/PagePublishStatusQueryMap.cs.
    Unchanged apart from this note.

### `PageTag.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Pages/PageTag.cs.
    Unchanged apart from this note.

### `PageTagMap.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Pages/PageTagMap.cs.
    Unchanged apart from this note.

### `PageTemplate.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/PageTemplates/PageTemplate.cs.
    Changed: the navigation to an entity outside the excerpt is left out, marked where it stood. See README.md in the folder.
    Excerpt note: the navigation CustomEntityDefinition is left out: it leads to an entity outside the excerpt, and CustomEntityDefinitionCode above keeps its column.

### `PageTemplateMap.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/PageTemplates/PageTemplateMap.cs.
    Changed: the relation to an entity outside the excerpt is left out, marked where it stood. See README.md in the folder.
    Excerpt note: the relation to CustomEntityDefinition is left out with its navigation (see PageTemplate.cs).

### `PageTemplateRegion.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/PageTemplates/PageTemplateRegion.cs.
    Unchanged apart from this note.

### `PageTemplateRegionMap.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/PageTemplates/PageTemplateRegionMap.cs.
    Unchanged apart from this note.

### `PageVersion.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Pages/PageVersion.cs.
    Unchanged apart from this note.

### `PageVersionBlock.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Pages/PageVersionBlock.cs.
    Unchanged apart from this note.

### `PageVersionBlockMap.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Pages/PageVersionBlockMap.cs.
    Unchanged apart from this note.

### `PageVersionMap.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Pages/PageVersionMap.cs.
    Unchanged apart from this note.

### `Permission.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Roles/Permission.cs.
    Changed: the navigation to an entity outside the excerpt is left out, marked where it stood. See README.md in the folder.
    Excerpt note: the navigation EntityDefinition is left out: it leads to an entity outside the excerpt, and EntityDefinitionCode above keeps its column.

### `PermissionMap.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Roles/PermissionMap.cs.
    Changed: the relation to an entity outside the excerpt is left out, marked where it stood. See README.md in the folder.
    Excerpt note: the relation to EntityDefinition is left out with its navigation (see Permission.cs).

### `Role.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Roles/Role.cs.
    Unchanged apart from this note.

### `RoleMap.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Roles/RoleMap.cs.
    Unchanged apart from this note.

### `RolePermission.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Roles/RolePermission.cs.
    Unchanged apart from this note.

### `RolePermissionMap.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Roles/RolePermissionMap.cs.
    Unchanged apart from this note.

### `Tag.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Tags/Tag.cs.
    Unchanged apart from this note.

### `TagMap.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Tags/TagMap.cs.
    Unchanged apart from this note.

### `User.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Users/User.cs.
    Unchanged apart from this note.

### `UserArea.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Users/UserArea.cs.
    Unchanged apart from this note.

### `UserAreaMap.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Users/UserAreaMap.cs.
    Unchanged apart from this note.

### `UserMap.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Data/DbContext/Users/UserMap.cs.
    Unchanged apart from this note.

### `ValidateUserAccountVerificationByEmailQueryHandler.cs`

    Excerpt note: taken from cofoundry-cms/cofoundry at d3b30b1, src/Cofoundry.Domain/Domain/Users/Queries/ValidateUserAccountVerificationByEmailQueryHandler.cs.
    Changed: the project's query extensions are written as the Where (OrderBy, Include) each one wraps,
    and what the tool does not read is rewritten or left out, each change marked where it stands.
    See README.md in the folder.
    Excerpt note: rewritten - FilterById as the Where it wraps (UserQueryExtensions), its argument evaluated
    before the query, as the call evaluates it. The project's text:
    var email = await _dbContext

### `schema.sql` and `fixture.sql`

The note that opened both scripts until 2026-12-20, when it was moved here because the DDL of `schema.sql` is the database section of a prompt of the variant `schema`:

    Excerpt note: this file is not part of cofoundry-cms/cofoundry; it is the schema of the excerpt's
    29 tables, scripted from a database built by the project's own installation scripts at d3b30b1
    (src/Cofoundry.Domain/Install/Db/Schema/00001.sql to 00010.sql, run in order on SQL Server):
    columns with their types, nullability, identity and defaults, primary keys and unique
    constraints as that database holds them, and the foreign keys between these tables. Cofoundry
    publishes no single DDL script; its scripts create the schema and then alter, rename and drop
    along the versions, which is why the tables are taken from the database they build.
    
    Left out: the nine foreign keys that lead out of the excerpt - to ImageCropAnchorLocation,
    CustomEntityDefinition, PageType (two), PublishStatus, PublishStatusQuery, WorkFlowStatus and
    EntityDefinition, the code tables and entities the excerpt does not take -, the check
    constraints, the triggers and the indexes, none of which the catalog reads, and the schema
    Cofoundry, which {{schema}} replaces.
    
    {{schema}} is the schema the caller creates; the test suites put these tables, empty, into a
    schema of their own as the catalog of the excerpt.
