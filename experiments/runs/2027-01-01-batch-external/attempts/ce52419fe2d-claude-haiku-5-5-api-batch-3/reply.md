FILE: Locale.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("Locale", Schema = "{{schema}}")]
public class Locale
{
    public int LocaleId { get; set; }

    public int? ParentLocaleId { get; set; }

    public string IETFLanguageTag { get; set; } = string.Empty;

    public string LocaleName { get; set; } = string.Empty;

    public bool IsActive { get; set; }
}
```

FILE: PageBlockType.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("PageBlockType", Schema = "{{schema}}")]
public class PageBlockType
{
    public int PageBlockTypeId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string FileName { get; set; } = string.Empty;

    public DateTime CreateDate { get; set; }

    public bool IsArchived { get; set; }

    public DateTime UpdateDate { get; set; }
}
```

FILE: PageTemplate.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("PageTemplate", Schema = "{{schema}}")]
public class PageTemplate
{
    public int PageTemplateId { get; set; }

    public string FileName { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime CreateDate { get; set; }

    public string FullPath { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? CustomEntityDefinitionCode { get; set; }

    public string? CustomEntityModelType { get; set; }

    public int PageTypeId { get; set; }

    public bool IsArchived { get; set; }

    public DateTime UpdateDate { get; set; }
}
```

FILE: PageDirectory.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("PageDirectory", Schema = "{{schema}}")]
public class PageDirectory
{
    public int PageDirectoryId { get; set; }

    public int? ParentPageDirectoryId { get; set; }

    public string? Name { get; set; }

    public string UrlPath { get; set; } = string.Empty;

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }

    public int AccessRuleViolationActionId { get; set; }

    public string? UserAreaCodeForSignInRedirect { get; set; }
}
```

FILE: PageDirectoryClosure.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("PageDirectoryClosure", Schema = "{{schema}}")]
public class PageDirectoryClosure
{
    public int AncestorPageDirectoryId { get; set; }

    public int DescendantPageDirectoryId { get; set; }

    public int Distance { get; set; }
}
```

FILE: PageDirectoryAccessRule.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("PageDirectoryAccessRule", Schema = "{{schema}}")]
public class PageDirectoryAccessRule
{
    public int PageDirectoryAccessRuleId { get; set; }

    public int PageDirectoryId { get; set; }

    public string UserAreaCode { get; set; } = string.Empty;

    public int? RoleId { get; set; }

    public int CreatorId { get; set; }

    public DateTime CreateDate { get; set; }
}
```

FILE: PageAccessRule.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("PageAccessRule", Schema = "{{schema}}")]
public class PageAccessRule
{
    public int PageAccessRuleId { get; set; }

    public int PageId { get; set; }

    public string UserAreaCode { get; set; } = string.Empty;

    public int? RoleId { get; set; }

    public int CreatorId { get; set; }

    public DateTime CreateDate { get; set; }
}
```

FILE: Page.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("Page", Schema = "{{schema}}")]
public class Page
{
    public int PageId { get; set; }

    public int PageDirectoryId { get; set; }

    public int? LocaleId { get; set; }

    public string UrlPath { get; set; } = string.Empty;

    public int PageTypeId { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }

    public string? CustomEntityDefinitionCode { get; set; }

    public string PublishStatusCode { get; set; } = string.Empty;

    public DateTime? PublishDate { get; set; }

    public int AccessRuleViolationActionId { get; set; }

    public string? UserAreaCodeForSignInRedirect { get; set; }

    public DateTime? LastPublishDate { get; set; }
}
```

FILE: PageVersion.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("PageVersion", Schema = "{{schema}}")]
public class PageVersion
{
    public int PageVersionId { get; set; }

    public int PageId { get; set; }

    public int PageTemplateId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? MetaDescription { get; set; }

    public int WorkFlowStatusId { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }

    public bool ExcludeFromSitemap { get; set; }

    public string? OpenGraphTitle { get; set; }

    public string? OpenGraphDescription { get; set; }

    public int? OpenGraphImageId { get; set; }

    public int DisplayVersion { get; set; }
}
```

FILE: PageVersionBlock.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("PageVersionBlock", Schema = "{{schema}}")]
public class PageVersionBlock
{
    public int PageVersionBlockId { get; set; }

    public int PageVersionId { get; set; }

    public int PageTemplateRegionId { get; set; }

    public int PageBlockTypeId { get; set; }

    public string SerializedData { get; set; } = string.Empty;

    public int Ordering { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }

    public DateTime UpdateDate { get; set; }

    public int? PageBlockTypeTemplateId { get; set; }
}
```

FILE: User.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("User", Schema = "{{schema}}")]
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

FILE: GetUserAsyncQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserAsyncQuery
{
    public static List<User> GetUserAsync(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        const string sql = """
            SELECT TOP (1) u.*
            FROM [{{schema}}].[User] u
            WHERE u.[UserAreaCode] = @userAreaCode
              AND u.[UniqueUsername] = @uniqueUsername
              AND u.[IsSystemAccount] <> 1
              AND u.[DeletedDate] IS NULL
              AND u.[DeactivatedDate] IS NULL
            """;

        return connection.Query<User>(sql, new { userAreaCode, uniqueUsername }).ToList();
    }
}
```

FILE: GetAllLocalesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllLocalesQuery
{
    public static List<Locale> GetAllLocales(IDbConnection connection)
    {
        const string sql = """
            SELECT l.*
            FROM [{{schema}}].[Locale] l
            WHERE l.[IsActive] = 1
            ORDER BY l.[LocaleName]
            """;

        return connection.Query<Locale>(sql).ToList();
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
    public static List<PageBlockType> GetAllPageBlockTypeSummaries(IDbConnection connection)
    {
        const string sql = """
            SELECT b.*
            FROM [{{schema}}].[PageBlockType] b
            WHERE b.[IsArchived] = 0
            ORDER BY b.[Name]
            """;

        return connection.Query<PageBlockType>(sql).ToList();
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
    public static List<PageDirectory> GetAllPageDirectoryRoutes(IDbConnection connection)
    {
        const string sql = """
            SELECT d.*
            FROM [{{schema}}].[PageDirectory] d
            """;

        return connection.Query<PageDirectory>(sql).ToList();
    }
}
```

FILE: GetAllPageGroupMicroSummariesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupMicroSummariesQuery
{
    public static List<dynamic> GetAllPageGroupMicroSummaries(IDbConnection connection)
    {
        const string sql = """
            SELECT g.[GroupName] AS [Name],
                   g.[PageGroupId],
                   g.[ParentPageGroupId] AS [ParentGroupId]
            FROM [{{schema}}].[PageGroup] g
            ORDER BY g.[GroupName]
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: GetAllPageGroupSummariesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupSummariesQuery
{
    public static List<dynamic> GetAllPageGroupSummaries(IDbConnection connection)
    {
        const string sql = """
            SELECT g.*,
                   (SELECT COUNT(*)
                    FROM [{{schema}}].[PageGroupItem] i
                    WHERE i.[PageGroupId] = g.[PageGroupId]) AS [NumPages]
            FROM [{{schema}}].[PageGroup] g
            ORDER BY g.[GroupName]
            """;

        return connection.Query<dynamic>(sql).ToList();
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
    public static List<PageTemplate> GetAllPageTemplateMicroSummaries(IDbConnection connection)
    {
        const string sql = """
            SELECT t.*
            FROM [{{schema}}].[PageTemplate] t
            WHERE t.[IsArchived] = 0
            ORDER BY t.[FileName]
            """;

        return connection.Query<PageTemplate>(sql).ToList();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdQuery
{
    public static List<Page> GetPageAccessRuleSetDetailsByPageId(IDbConnection connection, int pageId)
    {
        const string sql = """
            SELECT p.*
            FROM [{{schema}}].[Page] p
            WHERE p.[PageId] = @pageId
            """;

        return connection.Query<Page>(sql, new { pageId }).ToList();
    }
}
```

FILE: MapInheritedRulesForPageQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class MapInheritedRulesForPageQuery
{
    public static List<PageDirectoryClosure> MapInheritedRules(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT c.*
            FROM [{{schema}}].[PageDirectoryClosure] c
            INNER JOIN [{{schema}}].[PageDirectory] anc ON anc.[PageDirectoryId] = c.[AncestorPageDirectoryId]
            INNER JOIN [{{schema}}].[PageDirectoryPath] dp ON dp.[PageDirectoryId] = anc.[PageDirectoryId]
            WHERE c.[DescendantPageDirectoryId] = @pageDirectoryId
              AND EXISTS (SELECT 1
                          FROM [{{schema}}].[PageDirectoryAccessRule] r
                          WHERE r.[PageDirectoryId] = c.[AncestorPageDirectoryId])
            ORDER BY c.[Distance] DESC
            """;

        return connection.Query<PageDirectoryClosure>(sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetPageVersionByIdAsyncQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionByIdAsyncQuery
{
    public static List<PageVersion> GetPageVersionByIdAsync(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT TOP (1) v.*
            FROM [{{schema}}].[PageVersion] v
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.[PageTemplateId] = v.[PageTemplateId]
            WHERE t.[IsArchived] = 0
              AND v.[PageId] = @id
            ORDER BY CASE WHEN v.[WorkFlowStatusId] = 1 THEN 1 ELSE 0 END DESC,
                     CASE WHEN v.[WorkFlowStatusId] = 2 THEN 1 ELSE 0 END DESC,
                     v.[CreateDate] DESC
            """;

        return connection.Query<PageVersion>(sql, new { id }).ToList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQuery
{
    public static List<PageDirectory> GetPageDirectoryAccessDetailsByPageDirectoryId(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT d.*
            FROM [{{schema}}].[PageDirectory] d
            WHERE d.[PageDirectoryId] = @pageDirectoryId
            """;

        return connection.Query<PageDirectory>(sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: MapInheritedRulesForPageDirectoryQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class MapInheritedRulesForPageDirectoryQuery
{
    public static List<PageDirectoryClosure> MapInheritedRules(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT c.*
            FROM [{{schema}}].[PageDirectoryClosure] c
            INNER JOIN [{{schema}}].[PageDirectory] anc ON anc.[PageDirectoryId] = c.[AncestorPageDirectoryId]
            INNER JOIN [{{schema}}].[PageDirectoryPath] dp ON dp.[PageDirectoryId] = anc.[PageDirectoryId]
            WHERE c.[DescendantPageDirectoryId] = @pageDirectoryId
              AND c.[AncestorPageDirectoryId] <> c.[DescendantPageDirectoryId]
              AND EXISTS (SELECT 1
                          FROM [{{schema}}].[PageDirectoryAccessRule] r
                          WHERE r.[PageDirectoryId] = c.[AncestorPageDirectoryId])
            ORDER BY c.[Distance] DESC
            """;

        return connection.Query<PageDirectoryClosure>(sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryEntityMicroSummariesByIdRangeQuery
{
    public static List<dynamic> GetPageDirectoryEntityMicroSummariesByIdRange(IDbConnection connection, IEnumerable<int> pageDirectoryIds)
    {
        const string sql = """
            SELECT d.[PageDirectoryId] AS [RootEntityId],
                   COALESCE(d.[Name], d.[UrlPath]) AS [RootEntityTitle]
            FROM [{{schema}}].[PageDirectory] d
            WHERE d.[PageDirectoryId] IN @pageDirectoryIds
            """;

        return connection.Query<dynamic>(sql, new { pageDirectoryIds }).ToList();
    }
}
```

FILE: GetPageDirectoryTreeQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryTreeQuery
{
    public static List<dynamic> GetPageDirectoryTree(IDbConnection connection)
    {
        const string sql = """
            SELECT d.*,
                   (SELECT COUNT(*)
                    FROM [{{schema}}].[Page] p
                    WHERE p.[PageDirectoryId] = d.[PageDirectoryId]) AS [NumPages]
            FROM [{{schema}}].[PageDirectory] d
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: GetPageVersionBlocksAsyncQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlocksAsyncQuery
{
    public static List<PageVersionBlock> GetPageVersionBlocksAsync(IDbConnection connection, int pageVersionId)
    {
        const string sql = """
            SELECT b.*
            FROM [{{schema}}].[PageVersionBlock] b
            INNER JOIN [{{schema}}].[PageBlockType] bt ON bt.[PageBlockTypeId] = b.[PageBlockTypeId]
            WHERE bt.[IsArchived] = 0
              AND b.[PageVersionId] = @pageVersionId
            """;

        return connection.Query<PageVersionBlock>(sql, new { pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdSpecificVersionQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdSpecificVersionQuery
{
    public static List<PageVersion> QueryPageAsync(IDbConnection connection, int pageId, int pageVersionId)
    {
        const string sql = """
            SELECT TOP (1) v.*
            FROM [{{schema}}].[PageVersion] v
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.[PageTemplateId] = v.[PageTemplateId]
            WHERE t.[IsArchived] = 0
              AND v.[PageId] = @pageId
              AND v.[PageVersionId] = @pageVersionId
            """;

        return connection.Query<PageVersion>(sql, new { pageId, pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsBlocksQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsBlocksQuery
{
    public static List<PageVersionBlock> GetPageBlocksAsync(IDbConnection connection, int pageVersionId)
    {
        const string sql = """
            SELECT b.*
            FROM [{{schema}}].[PageVersionBlock] b
            INNER JOIN [{{schema}}].[PageBlockType] bt ON bt.[PageBlockTypeId] = b.[PageBlockTypeId]
            WHERE bt.[IsArchived] = 0
              AND b.[PageVersionId] = @pageVersionId
            """;

        return connection.Query<PageVersionBlock>(sql, new { pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdRangeBlocksQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdRangeBlocksQuery
{
    public static List<PageVersionBlock> GetPageBlocksAsync(IDbConnection connection, IEnumerable<int> versionIds)
    {
        const string sql = """
            SELECT b.*
            FROM [{{schema}}].[PageVersionBlock] b
            INNER JOIN [{{schema}}].[PageBlockType] bt ON bt.[PageBlockTypeId] = b.[PageBlockTypeId]
            WHERE bt.[IsArchived] = 0
              AND b.[PageVersionId] IN @versionIds
            """;

        return connection.Query<PageVersionBlock>(sql, new { versionIds }).ToList();
    }
}
```

FILE: GetPageRenderSummaryByIdSpecificVersionQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderSummaryByIdSpecificVersionQuery
{
    public static List<PageVersion> QueryPageAsync(IDbConnection connection, int pageId, int pageVersionId)
    {
        const string sql = """
            SELECT TOP (1) v.*
            FROM [{{schema}}].[PageVersion] v
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.[PageTemplateId] = v.[PageTemplateId]
            WHERE t.[IsArchived] = 0
              AND v.[PageId] = @pageId
              AND v.[PageVersionId] = @pageVersionId
            """;

        return connection.Query<PageVersion>(sql, new { pageId, pageVersionId }).ToList();
    }
}
```

FILE: GetPageRouteLookupPagesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupPagesQuery
{
    public static List<Page> GetPagesAsync(IDbConnection connection)
    {
        const string sql = """
            SELECT p.*
            FROM [{{schema}}].[Page] p
            """;

        return connection.Query<Page>(sql).ToList();
    }
}
```

FILE: GetPageRouteLookupPageVersionsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupPageVersionsQuery
{
    public static List<dynamic> GetPageVersionsAsync(IDbConnection connection)
    {
        const string sql = """
            SELECT v.[PageId],
                   v.[PageVersionId],
                   v.[Title],
                   v.[WorkFlowStatusId],
                   v.[CreateDate],
                   v.[ExcludeFromSitemap],
                   v.[PageTemplateId]
            FROM [{{schema}}].[PageVersion] v
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.[PageTemplateId] = v.[PageTemplateId]
            WHERE t.[IsArchived] = 0
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: GetPageRouteLookupPageTemplatesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupPageTemplatesQuery
{
    public static List<dynamic> GetPageTemplatesAsync(IDbConnection connection)
    {
        const string sql = """
            SELECT t.[PageTemplateId],
                   CAST(CASE WHEN EXISTS (SELECT 1
                                          FROM [{{schema}}].[PageTemplateRegion] r
                                          WHERE r.[PageTemplateId] = t.[PageTemplateId]
                                            AND r.[IsCustomEntityRegion] = 0)
                             THEN 1 ELSE 0 END AS bit) AS [HasPageRegions],
                   CAST(CASE WHEN EXISTS (SELECT 1
                                          FROM [{{schema}}].[PageTemplateRegion] r
                                          WHERE r.[PageTemplateId] = t.[PageTemplateId]
                                            AND r.[IsCustomEntityRegion] = 1)
                             THEN 1 ELSE 0 END AS bit) AS [HasCustomEntityRegions]
            FROM [{{schema}}].[PageTemplate] t
            WHERE t.[IsArchived] = 0
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: GetPageRouteLookupAccessRulesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupAccessRulesQuery
{
    public static List<PageAccessRule> GetAccessRulesAsync(IDbConnection connection)
    {
        const string sql = """
            SELECT r.*
            FROM [{{schema}}].[PageAccessRule] r
            ORDER BY r.[UserAreaCode], r.[RoleId]
            """;

        return connection.Query<PageAccessRule>(sql).ToList();
    }
}
```

FILE: GetPageSummariesByIdRangeQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageSummariesByIdRangeQuery
{
    public static List<Page> QueryPages(IDbConnection connection, short publishStatusQueryId, IEnumerable<int> pageIds)
    {
        const string sql = """
            SELECT p.*
            FROM [{{schema}}].[PagePublishStatusQuery] q
            INNER JOIN [{{schema}}].[Page] p ON p.[PageId] = q.[PageId]
            INNER JOIN [{{schema}}].[PageVersion] v ON v.[PageVersionId] = q.[PageVersionId]
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.[PageTemplateId] = v.[PageTemplateId]
            WHERE q.[PublishStatusQueryId] = @publishStatusQueryId
              AND t.[IsArchived] = 0
              AND q.[PageId] IN @pageIds
            """;

        return connection.Query<Page>(sql, new { publishStatusQueryId, pageIds }).ToList();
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
    public static List<PageTemplate> GetPageTemplateDetailsById(IDbConnection connection, int pageTemplateId)
    {
        const string sql = """
            SELECT t.*
            FROM [{{schema}}].[PageTemplate] t
            WHERE t.[PageTemplateId] = @pageTemplateId
            """;

        return connection.Query<PageTemplate>(sql, new { pageTemplateId }).ToList();
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockEntityMicroSummariesByIdRangeQuery
{
    public static List<dynamic> GetPageVersionBlockEntityMicroSummariesByIdRange(IDbConnection connection, IEnumerable<int> pageVersionBlockIds)
    {
        const string sql = """
            SELECT b.[PageVersionBlockId] AS [ChildEntityId],
                   v.[PageId] AS [RootEntityId],
                   v.[Title] AS [RootEntityTitle],
                   CAST(CASE WHEN NOT EXISTS (SELECT 1
                                              FROM [{{schema}}].[PagePublishStatusQuery] q
                                              WHERE q.[PageVersionId] = v.[PageVersionId])
                             THEN 1 ELSE 0 END AS bit) AS [IsPreviousVersion]
            FROM [{{schema}}].[PageVersionBlock] b
            INNER JOIN [{{schema}}].[PageVersion] v ON v.[PageVersionId] = b.[PageVersionId]
            INNER JOIN [{{schema}}].[PageBlockType] bt ON bt.[PageBlockTypeId] = b.[PageBlockTypeId]
            WHERE bt.[IsArchived] = 0
              AND b.[PageVersionBlockId] IN @pageVersionBlockIds
            """;

        return connection.Query<dynamic>(sql, new { pageVersionBlockIds }).ToList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdQuery
{
    public static List<dynamic> QueryBlock(IDbConnection connection, int pageVersionBlockId)
    {
        const string sql = """
            SELECT b.*,
                   bt.[FileName] AS [BlockTypeFileName]
            FROM [{{schema}}].[PageVersionBlock] b
            INNER JOIN [{{schema}}].[PageBlockType] bt ON bt.[PageBlockTypeId] = b.[PageBlockTypeId]
            WHERE bt.[IsArchived] = 0
              AND b.[PageVersionBlockId] = @pageVersionBlockId
            """;

        return connection.Query<dynamic>(sql, new { pageVersionBlockId }).ToList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsOrderedBlockIdsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsOrderedBlockIdsQuery
{
    public static List<dynamic> GetOrderedBlockIds(IDbConnection connection, int pageVersionId, int pageTemplateRegionId)
    {
        const string sql = """
            SELECT b.[PageVersionBlockId]
            FROM [{{schema}}].[PageVersionBlock] b
            INNER JOIN [{{schema}}].[PageBlockType] bt ON bt.[PageBlockTypeId] = b.[PageBlockTypeId]
            WHERE bt.[IsArchived] = 0
              AND b.[PageVersionId] = @pageVersionId
              AND b.[PageTemplateRegionId] = @pageTemplateRegionId
            ORDER BY b.[Ordering]
            """;

        return connection.Query<dynamic>(sql, new { pageVersionId, pageTemplateRegionId }).ToList();
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionEntityMicroSummariesByIdRangeQuery
{
    public static List<dynamic> GetPageVersionEntityMicroSummariesByIdRange(IDbConnection connection, IEnumerable<int> pageVersionIds)
    {
        const string sql = """
            SELECT v.[PageVersionId] AS [ChildEntityId],
                   v.[PageId] AS [RootEntityId],
                   v.[Title] AS [RootEntityTitle],
                   CAST(CASE WHEN NOT EXISTS (SELECT 1
                                              FROM [{{schema}}].[PagePublishStatusQuery] q
                                              WHERE q.[PageVersionId] = v.[PageVersionId])
                             THEN 1 ELSE 0 END AS bit) AS [IsPreviousVersion]
            FROM [{{schema}}].[PageVersion] v
            WHERE v.[PageVersionId] IN @pageVersionIds
            """;

        return connection.Query<dynamic>(sql, new { pageVersionIds }).ToList();
    }
}
```

FILE: GetPageVersionSummariesByPageIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionSummariesByPageIdQuery
{
    public static List<PageVersion> GetPageVersionSummariesByPageId(IDbConnection connection, int pageId, int pageNumber, int pageSize)
    {
        const string sql = """
            SELECT v.*
            FROM [{{schema}}].[PageVersion] v
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.[PageTemplateId] = v.[PageTemplateId]
            WHERE t.[IsArchived] = 0
              AND v.[PageId] = @pageId
            ORDER BY CASE WHEN v.[WorkFlowStatusId] = 1 THEN 1 ELSE 0 END DESC,
                     v.[CreateDate] DESC
            OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY
            """;

        var offset = (Math.Max(pageNumber, 1) - 1) * pageSize;

        return connection.Query<PageVersion>(sql, new { pageId, offset, pageSize }).ToList();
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
    public static List<dynamic> GetRoleCodes(IDbConnection connection)
    {
        const string sql = """
            SELECT r.[RoleCode],
                   r.[RoleId]
            FROM [{{schema}}].[Role] r
            WHERE r.[RoleCode] IS NOT NULL
            """;

        return connection.Query<dynamic>(sql).ToList();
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
    public static List<dynamic> GetUpdateCurrentUserCommandById(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT u.[Email],
                   u.[FirstName],
                   u.[LastName]
            FROM [{{schema}}].[User] u
            WHERE u.[IsSystemAccount] <> 1
              AND u.[DeletedDate] IS NULL
              AND u.[DeactivatedDate] IS NULL
              AND u.[UserId] = @userId
            """;

        return connection.Query<dynamic>(sql, new { userId }).ToList();
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageAccessRuleSetCommandByIdQuery
{
    public static List<Page> GetUpdatePageAccessRuleSetCommandById(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT p.*
            FROM [{{schema}}].[Page] p
            WHERE p.[PageId] = @id
            """;

        return connection.Query<Page>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageAccessRuleSetAccessRulesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageAccessRuleSetAccessRulesQuery
{
    public static List<PageAccessRule> GetAccessRules(IDbConnection connection, int pageId)
    {
        const string sql = """
            SELECT r.*
            FROM [{{schema}}].[PageAccessRule] r
            WHERE r.[PageId] = @pageId
            """;

        return connection.Query<PageAccessRule>(sql, new { pageId }).ToList();
    }
}
```

FILE: GetUpdatePageCommandByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageCommandByIdQuery
{
    public static List<Page> GetUpdatePageCommandById(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT p.*
            FROM [{{schema}}].[Page] p
            WHERE p.[PageId] = @id
            """;

        return connection.Query<Page>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageCommandByIdTagsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageCommandByIdTagsQuery
{
    public static List<dynamic> GetPageTagTexts(IDbConnection connection, int pageId)
    {
        const string sql = """
            SELECT t.[TagText]
            FROM [{{schema}}].[PageTag] pt
            INNER JOIN [{{schema}}].[Tag] t ON t.[TagId] = pt.[TagId]
            WHERE pt.[PageId] = @pageId
            ORDER BY t.[TagText]
            """;

        return connection.Query<dynamic>(sql, new { pageId }).ToList();
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery
{
    public static List<PageDirectory> GetUpdatePageDirectoryAccessRuleSetCommandById(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT d.*
            FROM [{{schema}}].[PageDirectory] d
            WHERE d.[PageDirectoryId] = @id
            """;

        return connection.Query<PageDirectory>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetAccessRulesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryAccessRuleSetAccessRulesQuery
{
    public static List<PageDirectoryAccessRule> GetAccessRules(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT r.*
            FROM [{{schema}}].[PageDirectoryAccessRule] r
            WHERE r.[PageDirectoryId] = @pageDirectoryId
            """;

        return connection.Query<PageDirectoryAccessRule>(sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetUpdatePageDirectoryCommandByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryCommandByIdQuery
{
    public static List<PageDirectory> GetUpdatePageDirectoryCommandById(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT d.*
            FROM [{{schema}}].[PageDirectory] d
            WHERE d.[PageDirectoryId] = @id
            """;

        return connection.Query<PageDirectory>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDraftVersionCommandByIdQuery
{
    public static List<dynamic> GetUpdatePageDraftVersionCommandById(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT v.[PageId],
                   v.[MetaDescription],
                   v.[OpenGraphDescription],
                   v.[OpenGraphImageId],
                   v.[OpenGraphTitle],
                   v.[Title],
                   CAST(CASE WHEN v.[ExcludeFromSitemap] = 1 THEN 0 ELSE 1 END AS bit) AS [ShowInSiteMap]
            FROM [{{schema}}].[PageVersion] v
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.[PageTemplateId] = v.[PageTemplateId]
            WHERE t.[IsArchived] = 0
              AND v.[PageId] = @id
              AND v.[WorkFlowStatusId] = 1
            """;

        return connection.Query<dynamic>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageVersionBlockCommandByIdQuery
{
    public static List<dynamic> GetUpdatePageVersionBlockCommandById(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT b.*,
                   bt.[FileName] AS [BlockTypeFileName]
            FROM [{{schema}}].[PageVersionBlock] b
            INNER JOIN [{{schema}}].[PageBlockType] bt ON bt.[PageBlockTypeId] = b.[PageBlockTypeId]
            WHERE b.[PageVersionBlockId] = @id
            """;

        return connection.Query<dynamic>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdateUserCommandByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdateUserCommandByIdQuery
{
    public static List<User> GetUpdateUserCommandById(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT u.*
            FROM [{{schema}}].[User] u
            WHERE u.[DeletedDate] IS NULL
              AND u.[IsSystemAccount] <> 1
              AND u.[UserId] = @id
            """;

        return connection.Query<User>(sql, new { id }).ToList();
    }
}
```

FILE: GetUserDetailsByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserDetailsByIdQuery
{
    public static List<User> GetUserDetailsById(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT u.*
            FROM [{{schema}}].[User] u
            WHERE u.[UserId] = @userId
            """;

        return connection.Query<User>(sql, new { userId }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByEmailQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByEmailQuery
{
    public static List<User> GetUserMicroSummaryByEmail(IDbConnection connection, string userAreaCode, string email)
    {
        const string sql = """
            SELECT u.*
            FROM [{{schema}}].[User] u
            WHERE u.[UserAreaCode] = @userAreaCode
              AND u.[Email] = @email
            """;

        return connection.Query<User>(sql, new { userAreaCode, email }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByIdQuery
{
    public static List<User> GetUserMicroSummaryById(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT u.*
            FROM [{{schema}}].[User] u
            WHERE u.[UserId] = @userId
            """;

        return connection.Query<User>(sql, new { userId }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByUsernameQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByUsernameQuery
{
    public static List<User> GetUserMicroSummaryByUsername(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        const string sql = """
            SELECT u.*
            FROM [{{schema}}].[User] u
            WHERE u.[UserAreaCode] = @userAreaCode
              AND u.[UniqueUsername] = @uniqueUsername
            """;

        return connection.Query<User>(sql, new { userAreaCode, uniqueUsername }).ToList();
    }
}
```

FILE: GetUserSummaryByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserSummaryByIdQuery
{
    public static List<User> GetUserSummaryById(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT u.*
            FROM [{{schema}}].[User] u
            WHERE u.[UserId] = @userId
            """;

        return connection.Query<User>(sql, new { userId }).ToList();
    }
}
```

FILE: GetUserEmailQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserEmailQuery
{
    public static List<dynamic> GetUserEmail(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT u.[Email]
            FROM [{{schema}}].[User] u
            WHERE u.[UserId] = @userId
            """;

        return connection.Query<dynamic>(sql, new { userId }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not confirmed by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Output scope: entity classes are produced only for the 11 tables whose rows the translated queries return as entities (Locale, PageBlockType, PageTemplate, PageDirectory, PageDirectoryClosure, PageDirectoryAccessRule, PageAccessRule, Page, PageVersion, PageVersionBlock, User). The other tables are mapped only through projections or not at all. The DbContext and the Map/configuration classes have no file of their own: their table names, schema and column names are carried by the [Table] attributes and the SQL text.",
    "Every entity carries all columns of its table; nullable columns are typed nullable (int?, string?, DateTime?, bool?), non-nullable reference columns are initialised with string.Empty. This follows the database definition, where it differs from the input's C# types (for example User.IsSystemAccount is a nullable bit, so it is typed bool?).",
    "Namespace Cofoundry.Domain.Data is used for entities and queries, the namespace of the input's entity classes. Query classes are named after the input query (or the private helper method) and the method is named after the input method, with Async and Query suffixes kept where the input names them; several helpers share method names (MapInheritedRules, QueryPageAsync, GetPageBlocksAsync, GetAccessRules) and are told apart by their class names.",
    "Dapper returns List<TRow>: entity rows as List<Entity>; projections and scalar results as List<dynamic>. Where the input uses SingleOrDefault or FirstOrDefault, the translation returns a list: FirstOrDefault becomes SELECT TOP (1) with the input's ordering, SingleOrDefault keeps no TOP, so a result with more than one row returns all rows instead of throwing.",
    "Navigation Include/ThenInclude calls are not loaded: the translated queries return the principal rows. This holds because the foreign keys of the schema guarantee the included rows exist, so Include does not change the principal row set. The exception is PageDirectoryPath, which is required in the input's model but not guaranteed by the schema; its Include is translated as an INNER JOIN. Navigation collections (for example PageBlockType.PageBlockTemplates, PageDirectory.AccessRules, Page.PageTags) are therefore not returned by the translated queries; the mapping code that consumes them is outside this translation.",
    "Where clauses on navigations are translated as joins or EXISTS/NOT EXISTS with the same row effect: !PageTemplate.IsArchived as INNER JOIN PageTemplate with IsArchived = 0; Count() == 0 as NOT EXISTS; Any() as EXISTS; Tag.TagText and PageVersion.Page references as inner joins.",
    "Boolean negation of a bit column is translated as <> 1. Rows with a NULL IsSystemAccount are therefore excluded, as a negated comparison in EF Core does for a NULL bit.",
    "WorkFlowStatus values are assumed to be Draft = 1 and Published = 2; these literals appear in the SQL of GetPageVersionByIdAsync, GetPageVersionSummariesByPageId and GetUpdatePageDraftVersionCommandById. The input does not define the enum.",
    "The PublishStatusQuery.Latest value is not known, so GetPageSummariesByIdRangeQuery.QueryPages takes it as a short parameter publishStatusQueryId; the caller supplies (short)PublishStatusQuery.Latest.",
    "The caller supplies the already normalised email (GetUserMicroSummaryByEmail) and the already uniquified username (GetUserMicroSummaryByUsername and GetUserAsync), because the normalisation and uniquification methods are not part of the input.",
    "Paging: ToPagedResultAsync is not in the input. I assumed PageNumber is one-based and PageSize is the page length, so the query uses OFFSET (pageNumber - 1) * pageSize ROWS FETCH NEXT pageSize ROWS ONLY, with pageNumber clamped to at least 1. The separate count statement that ToPagedResultAsync would run is not translated.",
    "Commented-out EF queries are not translated: GetPageRegionDetailsByPageVersionIdQueryHandler.GetRegionsAsync (its body is commented out and returns an undefined variable), GetPageDirectoryAccessDetails MapInheritedRules commented alternative, the commented query bodies in GetPageRenderSummaryByIdQueryHandler, GetPageRenderDetailsByIdRangeQueryHandler.GetPagesAsync and GetPageSummariesByIdRangeQueryHandler.QueryPages alternatives. The else branches of GetPageRenderDetailsByIdQueryHandler.QueryPageAsync and GetPageRenderSummaryByIdQueryHandler.QueryPageAsync are also not translated: they use the undefined FilterByStatus extension and an undefined queryResult variable.",
    "Queries dispatched to other handlers or services are not translated: IQueryExecutor calls, domain repository commands and queries (for example HasExceededMaxAuthenticationAttemptsQuery, ValidateAuthorizedTaskTokenQuery), caches, mappers and EntityAccessRuleSet/PageDirectoryRoute mapping, the FilterActive and FilterByStatus extensions, the ToPagedResultAsync count and the ToDictionary/ToImmutableDictionary shaping in the C# code.",
    "GetRoleDetailsByRoleCodeQueryHandler.GetRoleCodesAsync builds a dictionary in EF; the translation returns the raw (RoleCode, RoleId) rows, so a duplicate RoleCode would not raise the error that ToDictionaryAsync raises.",
    "Mapping of a NULL IDENTITY column or of char(n) values follows Dapper and Microsoft.Data.SqlClient defaults; char(3) and char(6) values come back padded with spaces, exactly as EF Core returns them.",
    "Column aliases in projections (for example Name, ParentGroupId, NumPages, RootEntityId, ShowInSiteMap, HasPageRegions) are spelled as the input's projection members, so the dynamic members have the input's names.",
    "Dapper default behaviour: unmapped columns are ignored, the anonymous parameter objects use the parameter names of the source query, and IN lists are passed as IEnumerable<int>.",
    "The [Table] attributes with Schema = \"{{schema}}\" are written on the entity classes; the SQL text also uses [{{schema}}] for every table. The placeholder is replaced before compilation.",
    "Obsolete attributes of the input are not carried into the translation, since nothing in the translation references the obsolete members through a compile-time check.",
    "The translation is not compiled or run against a database; the SQL has been checked by reading only."
  ]
}
```