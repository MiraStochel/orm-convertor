FILE: Locale.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class Locale
{
    public int LocaleId { get; set; }

    public int? ParentLocaleId { get; set; }

    public string IETFLanguageTag { get; set; } = string.Empty;

    public string LocaleName { get; set; } = string.Empty;

    public bool IsActive { get; set; }
}
```

FILE: PageTemplate.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageTemplate
{
    public int PageTemplateId { get; set; }

    public int PageTypeId { get; set; }

    public string FileName { get; set; } = string.Empty;

    public string FullPath { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string? CustomEntityDefinitionCode { get; set; }

    public string? CustomEntityModelType { get; set; }

    public bool IsArchived { get; set; }

    public DateTime CreateDate { get; set; }

    public DateTime UpdateDate { get; set; }
}
```

FILE: PageBlockType.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageBlockType
{
    public int PageBlockTypeId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string FileName { get; set; } = string.Empty;

    public bool IsArchived { get; set; }

    public DateTime CreateDate { get; set; }

    public DateTime UpdateDate { get; set; }
}
```

FILE: PageDirectory.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageDirectory
{
    public int PageDirectoryId { get; set; }

    public int? ParentPageDirectoryId { get; set; }

    public string? Name { get; set; }

    public string UrlPath { get; set; } = string.Empty;

    public int? AccessRuleViolationActionId { get; set; }

    public string? UserAreaCodeForSignInRedirect { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
}
```

FILE: Role.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class Role
{
    public int RoleId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? RoleCode { get; set; }

    public string UserAreaCode { get; set; } = string.Empty;
}
```

FILE: User.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class User
{
    public int UserId { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? Email { get; set; }

    public string Username { get; set; } = string.Empty;

    public string? Password { get; set; }

    public DateTime CreateDate { get; set; }

    public DateTime LastPasswordChangeDate { get; set; }

    public DateTime? PreviousSignInDate { get; set; }

    public DateTime? LastSignInDate { get; set; }

    public bool RequirePasswordChange { get; set; }

    public int? CreatorId { get; set; }

    public int RoleId { get; set; }

    public string UserAreaCode { get; set; } = string.Empty;

    public int? PasswordHashVersion { get; set; }

    public bool? IsSystemAccount { get; set; }

    public int? EmailDomainId { get; set; }

    public string? UniqueEmail { get; set; }

    public string UniqueUsername { get; set; } = string.Empty;

    public string SecurityStamp { get; set; } = string.Empty;

    public DateTime? AccountVerifiedDate { get; set; }

    public DateTime? DeletedDate { get; set; }

    public DateTime? DeactivatedDate { get; set; }

    public string? DisplayName { get; set; }
}
```

FILE: GetAllActiveLocalesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllActiveLocalesQuery
{
    private const string Sql = @"
SELECT [LocaleId], [ParentLocaleId], [IETFLanguageTag], [LocaleName], [IsActive]
FROM [{{schema}}].[Locale]
WHERE [IsActive] = 1
ORDER BY [LocaleName];";

    public static List<Locale> GetAllActiveLocales(IDbConnection connection)
    {
        return connection.Query<Locale>(Sql, new { }).ToList();
    }
}
```

FILE: GetAllPageTemplateMicroSummariesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageTemplateMicroSummariesQuery
{
    private const string Sql = @"
SELECT [PageTemplateId], [PageTypeId], [FileName], [FullPath], [Name], [Description],
       [CustomEntityDefinitionCode], [CustomEntityModelType], [IsArchived], [CreateDate], [UpdateDate]
FROM [{{schema}}].[PageTemplate]
WHERE [IsArchived] = 0
ORDER BY [FileName];";

    public static List<PageTemplate> GetAllPageTemplateMicroSummaries(IDbConnection connection)
    {
        return connection.Query<PageTemplate>(Sql, new { }).ToList();
    }
}
```

FILE: GetPageTemplateDetailsByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplateDetailsByIdQuery
{
    private const string Sql = @"
SELECT [PageTemplateId], [PageTypeId], [FileName], [FullPath], [Name], [Description],
       [CustomEntityDefinitionCode], [CustomEntityModelType], [IsArchived], [CreateDate], [UpdateDate]
FROM [{{schema}}].[PageTemplate]
WHERE [PageTemplateId] = @pageTemplateId;";

    public static List<PageTemplate> GetPageTemplateDetailsById(IDbConnection connection, int pageTemplateId)
    {
        return connection.Query<PageTemplate>(Sql, new { pageTemplateId }).ToList();
    }
}
```

FILE: GetAllPageBlockTypeSummariesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageBlockTypeSummariesQuery
{
    private const string Sql = @"
SELECT [PageBlockTypeId], [Name], [Description], [FileName], [CreateDate], [IsArchived], [UpdateDate]
FROM [{{schema}}].[PageBlockType]
WHERE [IsArchived] = 0
ORDER BY [Name];";

    public static List<PageBlockType> GetAllPageBlockTypeSummaries(IDbConnection connection)
    {
        return connection.Query<PageBlockType>(Sql, new { }).ToList();
    }
}
```

FILE: GetAllPageDirectoryRoutesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageDirectoryRoutesQuery
{
    private const string Sql = @"
SELECT [PageDirectoryId], [ParentPageDirectoryId], [Name], [UrlPath],
       [AccessRuleViolationActionId], [UserAreaCodeForSignInRedirect], [CreateDate], [CreatorId]
FROM [{{schema}}].[PageDirectory];";

    public static List<PageDirectory> GetAllPageDirectoryRoutes(IDbConnection connection)
    {
        return connection.Query<PageDirectory>(Sql, new { }).ToList();
    }
}
```

FILE: GetRoleDetailsByRoleCodeQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetRoleDetailsByRoleCodeQuery
{
    private const string Sql = @"
SELECT [RoleId], [Title], [RoleCode], [UserAreaCode]
FROM [{{schema}}].[Role]
WHERE [RoleCode] = @roleCode COLLATE SQL_Latin1_General_CP1_CS_AS;";

    public static List<Role> GetRoleDetailsByRoleCode(IDbConnection connection, string roleCode)
    {
        return connection.Query<Role>(Sql, new { roleCode }).ToList();
    }
}
```

FILE: GetUpdateCurrentUserCommandByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdateCurrentUserCommandByIdQuery
{
    private const string Sql = @"
SELECT [Email], [FirstName], [LastName]
FROM [{{schema}}].[User]
WHERE [IsSystemAccount] = 0
  AND [DeletedDate] IS NULL
  AND [DeactivatedDate] IS NULL
  AND [UserId] = @userId;";

    public static List<dynamic> GetUpdateCurrentUserCommandById(IDbConnection connection, int userId)
    {
        return connection.Query<dynamic>(Sql, new { userId }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, an Anthropic model; the exact version is not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "This reply replaces the earlier answer, which broke the form: it had a FILE line without a code block and a wrong file name.",
    "Only entity classes and query files are written, because the form has only the roles CSharpEntity and CSharpQuery. CofoundryDbContext.cs and the Map files produce no file; their table names, keys, lengths and UTC flags are reflected in the SQL and the entity types where they affect reads. UTC flags have no effect on reads through Dapper.",
    "Not translated: AuthenticateUserCredentialsQueryHandler, the user queries that need the C# uniquify or normalize steps (by email, by username), the user queries whose result is a mapper projection of unknown shape (by id, summary, details), the page directory access and inherited-rule queries, the page detail, render, summary, version, route and summary queries, the group queries (obsolete), the block render queries, the entity micro-summary queries (they need the entity definition repository), the update commands for pages, page directories, page access rules, page versions and users, and the account verification validation. Several handler bodies in the input are incomplete (GetPageRegionDetailsByPageVersionId, GetPageRenderDetailsById, GetPageRenderDetailsByIdRange, GetPageRenderSummaryById, GetPageVersionBlockRenderDetailsById), so they cannot be translated as written.",
    "Navigation collections (AccessRules, PageDirectoryLocales, PageBlockTemplates) are not loaded; each query returns only the columns of its own table, because a Dapper row has no navigation members.",
    "Entity property types follow the nullability of the database columns, which differs from the input's C# types where they differ: PageDirectory.AccessRuleViolationActionId is int? and User.IsSystemAccount is bool?.",
    "GetRoleDetailsByRoleCode: the input compares role codes case-sensitively in a C# dictionary, so the SQL uses COLLATE SQL_Latin1_General_CP1_CS_AS. The input's ToDictionary would throw on duplicate codes; the query returns every matching row.",
    "GetUpdateCurrentUserCommandById takes userId as a parameter, because the input reads it from the execution context. The filter IsSystemAccount = 0 excludes NULL values, as the input's negated condition does.",
    "The enumerations WorkFlowStatus, PublishStatusQuery and AccessRuleViolationAction have no values in the input, so no translated query depends on them.",
    "The second query of GetPageTemplateDetailsByIdQueryHandler (custom entity definition) and the block type template includes of GetAllPageBlockTypeSummariesQueryHandler are not translated.",
    "Entity property names equal the column names; Dapper matches names case-insensitively with its default settings, and no attributes are used.",
    "The schema placeholder {{schema}} is written in every SQL text, and the table names are bracketed.",
    "Dapper parameters are anonymous objects whose property names equal the method parameter names, under the names the source queries give them."
  ]
}
```