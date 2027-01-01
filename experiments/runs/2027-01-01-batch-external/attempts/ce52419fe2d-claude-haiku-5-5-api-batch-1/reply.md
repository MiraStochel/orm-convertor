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

FILE: PageTemplateRegion.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

public class PageTemplateRegion
{
    public int PageTemplateRegionId { get; set; }

    public int PageTemplateId { get; set; }

    public string Name { get; set; } = string.Empty;

    public DateTime CreateDate { get; set; }

    public bool IsCustomEntityRegion { get; set; }

    public DateTime UpdateDate { get; set; }
}
```

FILE: PageAccessRule.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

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

FILE: PageVersion.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

public class PageVersion
{
    public int PageVersionId { get; set; }

    public int PageId { get; set; }

    public int PageTemplateId { get; set; }

    public int DisplayVersion { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? MetaDescription { get; set; }

    public int WorkFlowStatusId { get; set; }

    public bool ExcludeFromSitemap { get; set; }

    public string? OpenGraphTitle { get; set; }

    public string? OpenGraphDescription { get; set; }

    public int? OpenGraphImageId { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
}
```

FILE: PageVersionBlock.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

public class PageVersionBlock
{
    public int PageVersionBlockId { get; set; }

    public int PageVersionId { get; set; }

    public int PageTemplateRegionId { get; set; }

    public int PageBlockTypeId { get; set; }

    public string SerializedData { get; set; } = string.Empty;

    public int Ordering { get; set; }

    public int? PageBlockTypeTemplateId { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }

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

    public int AccessRuleViolationActionId { get; set; }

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

FILE: GetUserForAuthenticationQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserForAuthenticationQuery
{
    private const string Sql = """
            SELECT TOP (1) *
            FROM [{{schema}}].[User]
            WHERE [UserAreaCode] = @userAreaCode
              AND [IsSystemAccount] = 0
              AND [DeletedDate] IS NULL
              AND [DeactivatedDate] IS NULL
              AND [UniqueUsername] = @uniqueUsername
        """;

    public static List<User> GetUserForAuthentication(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        return connection.Query<User>(Sql, new { userAreaCode, uniqueUsername }).ToList();
    }
}
```

FILE: GetAllActiveLocalesQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllActiveLocalesQuery
{
    private const string Sql = """
            SELECT [LocaleId], [ParentLocaleId], [IETFLanguageTag], [LocaleName], [IsActive]
            FROM [{{schema}}].[Locale]
            WHERE [IsActive] = 1
            ORDER BY [LocaleName]
        """;

    public static List<Locale> GetAllActiveLocales(IDbConnection connection)
    {
        return connection.Query<Locale>(Sql).ToList();
    }
}
```

FILE: GetAllPageBlockTypeSummariesQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllPageBlockTypeSummariesQuery
{
    private const string Sql = """
            SELECT bt.[PageBlockTypeId], bt.[Name], bt.[Description], bt.[FileName], bt.[CreateDate], bt.[UpdateDate], bt.[IsArchived],
                   t.[PageBlockTypeTemplateId] AS [TemplateId], t.[Name] AS [TemplateName], t.[FileName] AS [TemplateFileName],
                   t.[Description] AS [TemplateDescription], t.[CreateDate] AS [TemplateCreateDate]
            FROM [{{schema}}].[PageBlockType] AS bt
            LEFT JOIN [{{schema}}].[PageBlockTypeTemplate] AS t ON t.[PageBlockTypeId] = bt.[PageBlockTypeId]
            WHERE bt.[IsArchived] = 0
            ORDER BY bt.[Name]
        """;

    public static List<dynamic> GetAllPageBlockTypeSummaries(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

FILE: GetAllPageDirectoryRoutesQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllPageDirectoryRoutesQuery
{
    private const string Sql = """
            SELECT d.[PageDirectoryId], d.[ParentPageDirectoryId], d.[Name], d.[UrlPath], d.[AccessRuleViolationActionId],
                   d.[UserAreaCodeForSignInRedirect], d.[CreateDate], d.[CreatorId],
                   r.[PageDirectoryAccessRuleId], r.[UserAreaCode] AS [RuleUserAreaCode], r.[RoleId] AS [RuleRoleId],
                   l.[PageDirectoryLocaleId], l.[LocaleId] AS [LocaleVariationLocaleId], l.[UrlPath] AS [LocaleVariationUrlPath]
            FROM [{{schema}}].[PageDirectory] AS d
            LEFT JOIN [{{schema}}].[PageDirectoryAccessRule] AS r ON r.[PageDirectoryId] = d.[PageDirectoryId]
            LEFT JOIN [{{schema}}].[PageDirectoryLocale] AS l ON l.[PageDirectoryId] = d.[PageDirectoryId]
        """;

    public static List<dynamic> GetAllPageDirectoryRoutes(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

FILE: GetAllPageGroupMicroSummariesQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupMicroSummariesQuery
{
    private const string Sql = """
            SELECT [GroupName] AS [Name], [PageGroupId], [ParentPageGroupId] AS [ParentGroupId]
            FROM [{{schema}}].[PageGroup]
            ORDER BY [GroupName]
        """;

    public static List<dynamic> GetAllPageGroupMicroSummaries(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

FILE: GetAllPageGroupSummariesQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupSummariesQuery
{
    private const string Sql = """
            SELECT g.[PageGroupId], g.[GroupName], g.[ParentPageGroupId], g.[CreateDate], g.[CreatorId],
                   c.[UserId] AS [CreatorUserId], c.[Username] AS [CreatorUsername], c.[DisplayName] AS [CreatorDisplayName],
                   (SELECT COUNT(*) FROM [{{schema}}].[PageGroupItem] AS i WHERE i.[PageGroupId] = g.[PageGroupId]) AS [NumPages]
            FROM [{{schema}}].[PageGroup] AS g
            INNER JOIN [{{schema}}].[User] AS c ON c.[UserId] = g.[CreatorId]
            ORDER BY g.[GroupName]
        """;

    public static List<dynamic> GetAllPageGroupSummaries(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

FILE: GetAllPageTemplateMicroSummariesQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllPageTemplateMicroSummariesQuery
{
    private const string Sql = """
            SELECT *
            FROM [{{schema}}].[PageTemplate]
            WHERE [IsArchived] = 0
            ORDER BY [FileName]
        """;

    public static List<PageTemplate> GetAllPageTemplateMicroSummaries(IDbConnection connection)
    {
        return connection.Query<PageTemplate>(Sql).ToList();
    }
}
```

FILE: GetPageAccessRuleSetByPageIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetByPageIdQuery
{
    private const string Sql = """
            SELECT p.[PageId], p.[PageDirectoryId], p.[AccessRuleViolationActionId], p.[UserAreaCodeForSignInRedirect],
                   r.[PageAccessRuleId], r.[UserAreaCode] AS [RuleUserAreaCode], r.[RoleId] AS [RuleRoleId]
            FROM [{{schema}}].[Page] AS p
            LEFT JOIN [{{schema}}].[PageAccessRule] AS r ON r.[PageId] = p.[PageId]
            WHERE p.[PageId] = @pageId
        """;

    public static List<dynamic> GetPageAccessRuleSetByPageId(IDbConnection connection, int pageId)
    {
        return connection.Query(Sql, new { pageId }).ToList();
    }
}
```

FILE: GetInheritedPageAccessRulesByPageIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetInheritedPageAccessRulesByPageIdQuery
{
    private const string Sql = """
            SELECT c.[AncestorPageDirectoryId], c.[DescendantPageDirectoryId], c.[Distance],
                   d.[Name] AS [AncestorName], d.[UrlPath] AS [AncestorUrlPath],
                   pp.[FullUrlPath] AS [AncestorFullUrlPath], pp.[Depth] AS [AncestorDepth],
                   r.[PageDirectoryAccessRuleId], r.[UserAreaCode] AS [RuleUserAreaCode], r.[RoleId] AS [RuleRoleId]
            FROM [{{schema}}].[PageDirectoryClosure] AS c
            INNER JOIN [{{schema}}].[PageDirectory] AS d ON d.[PageDirectoryId] = c.[AncestorPageDirectoryId]
            INNER JOIN [{{schema}}].[PageDirectoryPath] AS pp ON pp.[PageDirectoryId] = c.[AncestorPageDirectoryId]
            LEFT JOIN [{{schema}}].[PageDirectoryAccessRule] AS r ON r.[PageDirectoryId] = c.[AncestorPageDirectoryId]
            WHERE c.[DescendantPageDirectoryId] = (SELECT pg.[PageDirectoryId] FROM [{{schema}}].[Page] AS pg WHERE pg.[PageId] = @pageId)
              AND EXISTS (SELECT 1 FROM [{{schema}}].[PageDirectoryAccessRule] AS x WHERE x.[PageDirectoryId] = c.[AncestorPageDirectoryId])
            ORDER BY c.[Distance] DESC
        """;

    public static List<dynamic> GetInheritedPageAccessRulesByPageId(IDbConnection connection, int pageId)
    {
        return connection.Query(Sql, new { pageId }).ToList();
    }
}
```

FILE: GetPageDirectoryAccessByPageDirectoryIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessByPageDirectoryIdQuery
{
    private const string Sql = """
            SELECT d.[PageDirectoryId], d.[ParentPageDirectoryId], d.[Name], d.[UrlPath], d.[AccessRuleViolationActionId],
                   d.[UserAreaCodeForSignInRedirect],
                   r.[PageDirectoryAccessRuleId], r.[UserAreaCode] AS [RuleUserAreaCode], r.[RoleId] AS [RuleRoleId]
            FROM [{{schema}}].[PageDirectory] AS d
            LEFT JOIN [{{schema}}].[PageDirectoryAccessRule] AS r ON r.[PageDirectoryId] = d.[PageDirectoryId]
            WHERE d.[PageDirectoryId] = @pageDirectoryId
        """;

    public static List<dynamic> GetPageDirectoryAccessByPageDirectoryId(IDbConnection connection, int pageDirectoryId)
    {
        return connection.Query(Sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetInheritedPageDirectoryAccessRulesByPageDirectoryIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetInheritedPageDirectoryAccessRulesByPageDirectoryIdQuery
{
    private const string Sql = """
            SELECT c.[AncestorPageDirectoryId], c.[DescendantPageDirectoryId], c.[Distance],
                   d.[Name] AS [AncestorName], d.[UrlPath] AS [AncestorUrlPath],
                   pp.[FullUrlPath] AS [AncestorFullUrlPath], pp.[Depth] AS [AncestorDepth],
                   r.[PageDirectoryAccessRuleId], r.[UserAreaCode] AS [RuleUserAreaCode], r.[RoleId] AS [RuleRoleId]
            FROM [{{schema}}].[PageDirectoryClosure] AS c
            INNER JOIN [{{schema}}].[PageDirectory] AS d ON d.[PageDirectoryId] = c.[AncestorPageDirectoryId]
            INNER JOIN [{{schema}}].[PageDirectoryPath] AS pp ON pp.[PageDirectoryId] = c.[AncestorPageDirectoryId]
            LEFT JOIN [{{schema}}].[PageDirectoryAccessRule] AS r ON r.[PageDirectoryId] = c.[AncestorPageDirectoryId]
            WHERE c.[DescendantPageDirectoryId] = @pageDirectoryId
              AND c.[AncestorPageDirectoryId] <> c.[DescendantPageDirectoryId]
              AND EXISTS (SELECT 1 FROM [{{schema}}].[PageDirectoryAccessRule] AS x WHERE x.[PageDirectoryId] = c.[AncestorPageDirectoryId])
            ORDER BY c.[Distance] DESC
        """;

    public static List<dynamic> GetInheritedPageDirectoryAccessRulesByPageDirectoryId(IDbConnection connection, int pageDirectoryId)
    {
        return connection.Query(Sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryEntityMicroSummariesByIdRangeQuery
{
    private const string Sql = """
            SELECT d.[PageDirectoryId] AS [RootEntityId], COALESCE(d.[Name], d.[UrlPath]) AS [RootEntityTitle]
            FROM [{{schema}}].[PageDirectory] AS d
            WHERE d.[PageDirectoryId] IN @pageDirectoryIds
        """;

    public static List<dynamic> GetPageDirectoryEntityMicroSummariesByIdRange(IDbConnection connection, IEnumerable<int> pageDirectoryIds)
    {
        return connection.Query(Sql, new { pageDirectoryIds }).ToList();
    }
}
```

FILE: GetPageDirectoryTreeQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryTreeQuery
{
    private const string Sql = """
            SELECT d.[PageDirectoryId], d.[ParentPageDirectoryId], d.[Name], d.[UrlPath], d.[CreateDate], d.[CreatorId],
                   c.[UserId] AS [CreatorUserId], c.[Username] AS [CreatorUsername], c.[DisplayName] AS [CreatorDisplayName],
                   (SELECT COUNT(*) FROM [{{schema}}].[Page] AS p WHERE p.[PageDirectoryId] = d.[PageDirectoryId]) AS [NumPages]
            FROM [{{schema}}].[PageDirectory] AS d
            INNER JOIN [{{schema}}].[User] AS c ON c.[UserId] = d.[CreatorId]
        """;

    public static List<dynamic> GetPageDirectoryTree(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

FILE: GetPageRegionsByPageVersionIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRegionsByPageVersionIdQuery
{
    private const string Sql = """
            SELECT r.*
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
            INNER JOIN [{{schema}}].[PageTemplateRegion] AS r ON r.[PageTemplateId] = t.[PageTemplateId]
            WHERE v.[PageVersionId] = @pageVersionId
              AND t.[IsArchived] = 0
              AND r.[IsCustomEntityRegion] = 0
            ORDER BY r.[UpdateDate]
        """;

    public static List<PageTemplateRegion> GetPageRegionsByPageVersionId(IDbConnection connection, int pageVersionId)
    {
        return connection.Query<PageTemplateRegion>(Sql, new { pageVersionId }).ToList();
    }
}
```

FILE: GetPageVersionBlocksByPageVersionIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlocksByPageVersionIdQuery
{
    private const string Sql = """
            SELECT b.*
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.[PageBlockTypeId] = b.[PageBlockTypeId]
            WHERE bt.[IsArchived] = 0
              AND b.[PageVersionId] = @pageVersionId
        """;

    public static List<PageVersionBlock> GetPageVersionBlocksByPageVersionId(IDbConnection connection, int pageVersionId)
    {
        return connection.Query<PageVersionBlock>(Sql, new { pageVersionId }).ToList();
    }
}
```

FILE: GetPageVersionWithPageDetailsQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionWithPageDetailsQuery
{
    private const string Sql = """
            SELECT v.*,
                   p.[PageDirectoryId], p.[LocaleId], p.[CreateDate] AS [PageCreateDate], p.[CreatorId] AS [PageCreatorId],
                   pc.[UserId] AS [PageCreatorUserId], pc.[Username] AS [PageCreatorUsername], pc.[DisplayName] AS [PageCreatorDisplayName],
                   vc.[UserId] AS [CreatorUserId], vc.[Username] AS [CreatorUsername], vc.[DisplayName] AS [CreatorDisplayName],
                   t.[Name] AS [TemplateName], t.[FileName] AS [TemplateFileName], t.[FullPath] AS [TemplateFullPath],
                   tg.[TagText],
                   og.[FileName] AS [OpenGraphImageFileName], og.[FileNameOnDisk] AS [OpenGraphImageFileNameOnDisk],
                   og.[FileExtension] AS [OpenGraphImageFileExtension], og.[Title] AS [OpenGraphImageTitle]
            FROM (
                SELECT TOP (1) pv.*
                FROM [{{schema}}].[PageVersion] AS pv
                INNER JOIN [{{schema}}].[PageTemplate] AS pt ON pt.[PageTemplateId] = pv.[PageTemplateId]
                WHERE pt.[IsArchived] = 0
                  AND pv.[PageId] = @pageId
                ORDER BY CASE WHEN pv.[WorkFlowStatusId] = 1 THEN 1 ELSE 0 END DESC,
                         CASE WHEN pv.[WorkFlowStatusId] = 2 THEN 1 ELSE 0 END DESC,
                         pv.[CreateDate] DESC
            ) AS v
            INNER JOIN [{{schema}}].[Page] AS p ON p.[PageId] = v.[PageId]
            INNER JOIN [{{schema}}].[User] AS pc ON pc.[UserId] = p.[CreatorId]
            INNER JOIN [{{schema}}].[User] AS vc ON vc.[UserId] = v.[CreatorId]
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
            LEFT JOIN [{{schema}}].[PageTag] AS pgt ON pgt.[PageId] = p.[PageId]
            LEFT JOIN [{{schema}}].[Tag] AS tg ON tg.[TagId] = pgt.[TagId]
            LEFT JOIN [{{schema}}].[ImageAsset] AS og ON og.[ImageAssetId] = v.[OpenGraphImageId]
        """;

    public static List<dynamic> GetPageVersionWithPageDetails(IDbConnection connection, int pageId)
    {
        return connection.Query(Sql, new { pageId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsSpecificVersionQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsSpecificVersionQuery
{
    private const string Sql = """
            SELECT v.[PageVersionId], v.[PageId], v.[PageTemplateId], v.[Title], v.[MetaDescription], v.[DisplayVersion],
                   v.[ExcludeFromSitemap], v.[OpenGraphTitle], v.[OpenGraphDescription], v.[OpenGraphImageId],
                   p.[PageDirectoryId], p.[LocaleId], p.[UrlPath] AS [PageUrlPath], p.[PageTypeId], p.[CustomEntityDefinitionCode],
                   t.[Name] AS [TemplateName], t.[FileName] AS [TemplateFileName], t.[FullPath] AS [TemplateFullPath],
                   t.[CustomEntityDefinitionCode] AS [TemplateCustomEntityDefinitionCode],
                   t.[CustomEntityModelType] AS [TemplateCustomEntityModelType],
                   r.[PageTemplateRegionId], r.[Name] AS [RegionName], r.[IsCustomEntityRegion] AS [RegionIsCustomEntityRegion],
                   og.[FileName] AS [OpenGraphImageFileName], og.[FileNameOnDisk] AS [OpenGraphImageFileNameOnDisk],
                   og.[FileExtension] AS [OpenGraphImageFileExtension], og.[FileUpdateDate] AS [OpenGraphImageFileUpdateDate]
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[Page] AS p ON p.[PageId] = v.[PageId]
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
            LEFT JOIN [{{schema}}].[PageTemplateRegion] AS r ON r.[PageTemplateId] = t.[PageTemplateId]
            LEFT JOIN [{{schema}}].[ImageAsset] AS og ON og.[ImageAssetId] = v.[OpenGraphImageId]
            WHERE t.[IsArchived] = 0
              AND v.[PageId] = @pageId
              AND v.[PageVersionId] = @pageVersionId
        """;

    public static List<dynamic> GetPageRenderDetailsSpecificVersion(IDbConnection connection, int pageId, int pageVersionId)
    {
        return connection.Query(Sql, new { pageId, pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderSummarySpecificVersionQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderSummarySpecificVersionQuery
{
    private const string Sql = """
            SELECT v.[PageVersionId], v.[PageId], v.[PageTemplateId], v.[Title], v.[MetaDescription], v.[WorkFlowStatusId],
                   v.[CreateDate], v.[CreatorId], v.[ExcludeFromSitemap], v.[OpenGraphTitle], v.[OpenGraphDescription],
                   v.[OpenGraphImageId], v.[DisplayVersion],
                   og.[FileName] AS [OpenGraphImageFileName], og.[FileNameOnDisk] AS [OpenGraphImageFileNameOnDisk],
                   og.[FileExtension] AS [OpenGraphImageFileExtension], og.[FileUpdateDate] AS [OpenGraphImageFileUpdateDate]
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
            LEFT JOIN [{{schema}}].[ImageAsset] AS og ON og.[ImageAssetId] = v.[OpenGraphImageId]
            WHERE t.[IsArchived] = 0
              AND v.[PageId] = @pageId
              AND v.[PageVersionId] = @pageVersionId
        """;

    public static List<dynamic> GetPageRenderSummarySpecificVersion(IDbConnection connection, int pageId, int pageVersionId)
    {
        return connection.Query(Sql, new { pageId, pageVersionId }).ToList();
    }
}
```

FILE: GetPageRouteLookupPagesQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupPagesQuery
{
    private const string Sql = """
            SELECT p.[PageId], p.[PageDirectoryId], p.[LocaleId], p.[UrlPath], p.[PageTypeId], p.[CustomEntityDefinitionCode],
                   p.[PublishStatusCode], p.[PublishDate], p.[LastPublishDate], p.[AccessRuleViolationActionId],
                   p.[UserAreaCodeForSignInRedirect],
                   r.[PageAccessRuleId], r.[UserAreaCode] AS [RuleUserAreaCode], r.[RoleId] AS [RuleRoleId]
            FROM [{{schema}}].[Page] AS p
            LEFT JOIN [{{schema}}].[PageAccessRule] AS r ON r.[PageId] = p.[PageId]
        """;

    public static List<dynamic> GetPageRouteLookupPages(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

FILE: GetPageRouteLookupVersionsQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupVersionsQuery
{
    private const string Sql = """
            SELECT v.[PageId], v.[PageVersionId], v.[Title], v.[WorkFlowStatusId], v.[CreateDate],
                   v.[ExcludeFromSitemap], v.[PageTemplateId]
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
            WHERE t.[IsArchived] = 0
        """;

    public static List<dynamic> GetPageRouteLookupVersions(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

FILE: GetPageRouteLookupTemplatesQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupTemplatesQuery
{
    private const string Sql = """
            SELECT t.[PageTemplateId],
                   CAST(CASE WHEN EXISTS (SELECT 1 FROM [{{schema}}].[PageTemplateRegion] AS r
                                          WHERE r.[PageTemplateId] = t.[PageTemplateId] AND r.[IsCustomEntityRegion] = 0)
                             THEN 1 ELSE 0 END AS bit) AS [HasPageRegions],
                   CAST(CASE WHEN EXISTS (SELECT 1 FROM [{{schema}}].[PageTemplateRegion] AS r
                                          WHERE r.[PageTemplateId] = t.[PageTemplateId] AND r.[IsCustomEntityRegion] = 1)
                             THEN 1 ELSE 0 END AS bit) AS [HasCustomEntityRegions]
            FROM [{{schema}}].[PageTemplate] AS t
            WHERE t.[IsArchived] = 0
        """;

    public static List<dynamic> GetPageRouteLookupTemplates(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

FILE: GetPageRouteLookupAccessRulesQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupAccessRulesQuery
{
    private const string Sql = """
            SELECT *
            FROM [{{schema}}].[PageAccessRule]
            ORDER BY [UserAreaCode], [RoleId]
        """;

    public static List<PageAccessRule> GetPageRouteLookupAccessRules(IDbConnection connection)
    {
        return connection.Query<PageAccessRule>(Sql).ToList();
    }
}
```

FILE: GetPageSummariesByIdRangeQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageSummariesByIdRangeQuery
{
    private const string Sql = """
            SELECT p.[PageId], p.[PageDirectoryId], p.[LocaleId], p.[UrlPath], p.[PageTypeId], p.[CustomEntityDefinitionCode],
                   p.[PublishStatusCode], p.[PublishDate], p.[LastPublishDate], p.[AccessRuleViolationActionId],
                   p.[UserAreaCodeForSignInRedirect], p.[CreateDate], p.[CreatorId],
                   c.[UserId] AS [CreatorUserId], c.[Username] AS [CreatorUsername], c.[DisplayName] AS [CreatorDisplayName]
            FROM [{{schema}}].[PagePublishStatusQuery] AS q
            INNER JOIN [{{schema}}].[Page] AS p ON p.[PageId] = q.[PageId]
            INNER JOIN [{{schema}}].[User] AS c ON c.[UserId] = p.[CreatorId]
            INNER JOIN [{{schema}}].[PageVersion] AS v ON v.[PageVersionId] = q.[PageVersionId]
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
            WHERE q.[PublishStatusQueryId] = 1
              AND t.[IsArchived] = 0
              AND q.[PageId] IN @pageIds
        """;

    public static List<dynamic> GetPageSummariesByIdRange(IDbConnection connection, IEnumerable<int> pageIds)
    {
        return connection.Query(Sql, new { pageIds }).ToList();
    }
}
```

FILE: GetPageTemplateDetailsByIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplateDetailsByIdQuery
{
    private const string Sql = """
            SELECT t.*,
                   r.[PageTemplateRegionId], r.[Name] AS [RegionName], r.[IsCustomEntityRegion],
                   r.[CreateDate] AS [RegionCreateDate], r.[UpdateDate] AS [RegionUpdateDate]
            FROM [{{schema}}].[PageTemplate] AS t
            LEFT JOIN [{{schema}}].[PageTemplateRegion] AS r ON r.[PageTemplateId] = t.[PageTemplateId]
            WHERE t.[PageTemplateId] = @pageTemplateId
        """;

    public static List<dynamic> GetPageTemplateDetailsById(IDbConnection connection, int pageTemplateId)
    {
        return connection.Query(Sql, new { pageTemplateId }).ToList();
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockEntityMicroSummariesByIdRangeQuery
{
    private const string Sql = """
            SELECT b.[PageVersionBlockId] AS [ChildEntityId], v.[PageId] AS [RootEntityId], v.[Title] AS [RootEntityTitle],
                   CAST(CASE WHEN NOT EXISTS (SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] AS q
                                              WHERE q.[PageVersionId] = v.[PageVersionId])
                             THEN 1 ELSE 0 END AS bit) AS [IsPreviousVersion]
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.[PageBlockTypeId] = b.[PageBlockTypeId]
            INNER JOIN [{{schema}}].[PageVersion] AS v ON v.[PageVersionId] = b.[PageVersionId]
            WHERE bt.[IsArchived] = 0
              AND b.[PageVersionBlockId] IN @pageVersionBlockIds
        """;

    public static List<dynamic> GetPageVersionBlockEntityMicroSummariesByIdRange(IDbConnection connection, IEnumerable<int> pageVersionBlockIds)
    {
        return connection.Query(Sql, new { pageVersionBlockIds }).ToList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdQuery
{
    private const string Sql = """
            SELECT b.*, bt.[FileName] AS [BlockTypeFileName]
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.[PageBlockTypeId] = b.[PageBlockTypeId]
            WHERE bt.[IsArchived] = 0
              AND b.[PageVersionBlockId] = @pageVersionBlockId
        """;

    public static List<dynamic> GetPageVersionBlockRenderDetailsById(IDbConnection connection, int pageVersionBlockId)
    {
        return connection.Query(Sql, new { pageVersionBlockId }).ToList();
    }
}
```

FILE: GetPageVersionBlockForUpdateQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockForUpdateQuery
{
    private const string Sql = """
            SELECT b.*, bt.[FileName] AS [BlockTypeFileName]
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.[PageBlockTypeId] = b.[PageBlockTypeId]
            WHERE b.[PageVersionBlockId] = @id
        """;

    public static List<dynamic> GetPageVersionBlockForUpdate(IDbConnection connection, int id)
    {
        return connection.Query(Sql, new { id }).ToList();
    }
}
```

FILE: GetOrderedPageVersionBlockIdsQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetOrderedPageVersionBlockIdsQuery
{
    private const string Sql = """
            SELECT b.[PageVersionBlockId]
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.[PageBlockTypeId] = b.[PageBlockTypeId]
            WHERE bt.[IsArchived] = 0
              AND b.[PageVersionId] = (SELECT x.[PageVersionId] FROM [{{schema}}].[PageVersionBlock] AS x WHERE x.[PageVersionBlockId] = @pageVersionBlockId)
              AND b.[PageTemplateRegionId] = (SELECT x.[PageTemplateRegionId] FROM [{{schema}}].[PageVersionBlock] AS x WHERE x.[PageVersionBlockId] = @pageVersionBlockId)
            ORDER BY b.[Ordering]
        """;

    public static List<dynamic> GetOrderedPageVersionBlockIds(IDbConnection connection, int pageVersionBlockId)
    {
        return connection.Query(Sql, new { pageVersionBlockId }).ToList();
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionEntityMicroSummariesByIdRangeQuery
{
    private const string Sql = """
            SELECT v.[PageVersionId] AS [ChildEntityId], v.[PageId] AS [RootEntityId], v.[Title] AS [RootEntityTitle],
                   CAST(CASE WHEN NOT EXISTS (SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] AS q
                                              WHERE q.[PageVersionId] = v.[PageVersionId])
                             THEN 1 ELSE 0 END AS bit) AS [IsPreviousVersion]
            FROM [{{schema}}].[PageVersion] AS v
            WHERE v.[PageVersionId] IN @pageVersionIds
        """;

    public static List<dynamic> GetPageVersionEntityMicroSummariesByIdRange(IDbConnection connection, IEnumerable<int> pageVersionIds)
    {
        return connection.Query(Sql, new { pageVersionIds }).ToList();
    }
}
```

FILE: GetPageVersionSummariesByPageIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionSummariesByPageIdQuery
{
    private const string Sql = """
            SELECT v.*,
                   c.[UserId] AS [CreatorUserId], c.[Username] AS [CreatorUsername], c.[DisplayName] AS [CreatorDisplayName],
                   t.[Name] AS [TemplateName], t.[FileName] AS [TemplateFileName],
                   og.[FileName] AS [OpenGraphImageFileName], og.[FileNameOnDisk] AS [OpenGraphImageFileNameOnDisk],
                   og.[FileExtension] AS [OpenGraphImageFileExtension]
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[User] AS c ON c.[UserId] = v.[CreatorId]
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
            LEFT JOIN [{{schema}}].[ImageAsset] AS og ON og.[ImageAssetId] = v.[OpenGraphImageId]
            WHERE t.[IsArchived] = 0
              AND v.[PageId] = @pageId
            ORDER BY CASE WHEN v.[WorkFlowStatusId] = 1 THEN 1 ELSE 0 END DESC, v.[CreateDate] DESC
            OFFSET (@pageNumber - 1) * @pageSize ROWS FETCH NEXT @pageSize ROWS ONLY
        """;

    public static List<dynamic> GetPageVersionSummariesByPageId(IDbConnection connection, int pageId, int pageNumber, int pageSize)
    {
        return connection.Query(Sql, new { pageId, pageNumber, pageSize }).ToList();
    }
}
```

FILE: GetRoleByRoleCodeQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetRoleByRoleCodeQuery
{
    private const string Sql = """
            SELECT *
            FROM [{{schema}}].[Role]
            WHERE [RoleCode] IS NOT NULL
              AND [RoleCode] = @roleCode
        """;

    public static List<Role> GetRoleByRoleCode(IDbConnection connection, string roleCode)
    {
        return connection.Query<Role>(Sql, new { roleCode }).ToList();
    }
}
```

FILE: GetCurrentUserContactDetailsQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetCurrentUserContactDetailsQuery
{
    private const string Sql = """
            SELECT u.[Email], u.[FirstName], u.[LastName]
            FROM [{{schema}}].[User] AS u
            WHERE u.[IsSystemAccount] = 0
              AND u.[DeletedDate] IS NULL
              AND u.[DeactivatedDate] IS NULL
              AND u.[UserId] = @userId
        """;

    public static List<dynamic> GetCurrentUserContactDetails(IDbConnection connection, int userId)
    {
        return connection.Query(Sql, new { userId }).ToList();
    }
}
```

FILE: GetPageTagsByPageIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageTagsByPageIdQuery
{
    private const string Sql = """
            SELECT p.[PageId], t.[TagText]
            FROM [{{schema}}].[Page] AS p
            LEFT JOIN [{{schema}}].[PageTag] AS pt ON pt.[PageId] = p.[PageId]
            LEFT JOIN [{{schema}}].[Tag] AS t ON t.[TagId] = pt.[TagId]
            WHERE p.[PageId] = @pageId
        """;

    public static List<dynamic> GetPageTagsByPageId(IDbConnection connection, int pageId)
    {
        return connection.Query(Sql, new { pageId }).ToList();
    }
}
```

FILE: GetUserForUpdateQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserForUpdateQuery
{
    private const string Sql = """
            SELECT *
            FROM [{{schema}}].[User]
            WHERE [DeletedDate] IS NULL
              AND [IsSystemAccount] = 0
              AND [UserId] = @id
        """;

    public static List<User> GetUserForUpdate(IDbConnection connection, int id)
    {
        return connection.Query<User>(Sql, new { id }).ToList();
    }
}
```

FILE: GetUserWithRoleAndCreatorByIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserWithRoleAndCreatorByIdQuery
{
    private const string Sql = """
            SELECT u.*,
                   r.[Title] AS [RoleTitle], r.[RoleCode] AS [RoleCode],
                   c.[UserId] AS [CreatorUserId], c.[Username] AS [CreatorUsername], c.[DisplayName] AS [CreatorDisplayName]
            FROM [{{schema}}].[User] AS u
            INNER JOIN [{{schema}}].[Role] AS r ON r.[RoleId] = u.[RoleId]
            LEFT JOIN [{{schema}}].[User] AS c ON c.[UserId] = u.[CreatorId]
            WHERE u.[UserId] = @userId
        """;

    public static List<dynamic> GetUserWithRoleAndCreatorById(IDbConnection connection, int userId)
    {
        return connection.Query(Sql, new { userId }).ToList();
    }
}
```

FILE: GetUserByIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserByIdQuery
{
    private const string Sql = """
            SELECT *
            FROM [{{schema}}].[User]
            WHERE [UserId] = @userId
        """;

    public static List<User> GetUserById(IDbConnection connection, int userId)
    {
        return connection.Query<User>(Sql, new { userId }).ToList();
    }
}
```

FILE: GetUserByEmailQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserByEmailQuery
{
    private const string Sql = """
            SELECT *
            FROM [{{schema}}].[User]
            WHERE [UserAreaCode] = @userAreaCode
              AND [Email] = @email
        """;

    public static List<User> GetUserByEmail(IDbConnection connection, string userAreaCode, string email)
    {
        return connection.Query<User>(Sql, new { userAreaCode, email }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByUniqueUsernameQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByUniqueUsernameQuery
{
    private const string Sql = """
            SELECT *
            FROM [{{schema}}].[User]
            WHERE [UserAreaCode] = @userAreaCode
              AND [UniqueUsername] = @uniqueUsername
        """;

    public static List<User> GetUserMicroSummaryByUniqueUsername(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        return connection.Query<User>(Sql, new { userAreaCode, uniqueUsername }).ToList();
    }
}
```

FILE: GetUserEmailByIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserEmailByIdQuery
{
    private const string Sql = """
            SELECT u.[Email]
            FROM [{{schema}}].[User] AS u
            WHERE u.[UserId] = @userId
        """;

    public static List<dynamic> GetUserEmailById(IDbConnection connection, int userId)
    {
        return connection.Query(Sql, new { userId }).ToList();
    }
}
```

FILE: GetDraftPageVersionQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetDraftPageVersionQuery
{
    private const string Sql = """
            SELECT v.*
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
            WHERE t.[IsArchived] = 0
              AND v.[PageId] = @id
              AND v.[WorkFlowStatusId] = 1
        """;

    public static List<PageVersion> GetDraftPageVersion(IDbConnection connection, int id)
    {
        return connection.Query<PageVersion>(Sql, new { id }).ToList();
    }
}
```

FILE: GetPageDirectoryByIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryByIdQuery
{
    private const string Sql = """
            SELECT *
            FROM [{{schema}}].[PageDirectory]
            WHERE [PageDirectoryId] = @id
        """;

    public static List<PageDirectory> GetPageDirectoryById(IDbConnection connection, int id)
    {
        return connection.Query<PageDirectory>(Sql, new { id }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version string not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are generated only for the tables whose rows a query returns as a typed row (User, Locale, PageTemplate, PageTemplateRegion, PageAccessRule, PageVersion, PageVersionBlock, PageDirectory, Role). The other input entity files, the DbContext and the *Map configuration classes are not translated: the output forbids configuration, and their table and column mapping is reflected in the SQL text.",
    "Entity property names are kept as the input has them; navigation properties and collections are omitted because they are not columns. ImageAsset.DefaultAnchorLocation and PageGroup.ParentGroupId are not in an entity; their columns are aliased in SQL where used.",
    "User.IsSystemAccount is typed bool? because the column is bit NULL and Dapper must not map NULL into a non-nullable bool. The input declares bool.",
    "Includes and collection navigations are translated as flat LEFT JOIN projections returned as List<dynamic>; the caller has to group the rows by the root key. Column sets of these projections are the columns the input handler reads directly; the mappers that consume them are not in the input, so their column needs are best-effort.",
    "Queries whose EF code has no order (no OrderBy) get no ORDER BY, except where the handler orders. Projections from a LEFT JOIN of two collections produce a cartesian product of rows, as EF's single-query Include does.",
    "WorkFlowStatus values are assumed: Draft = 1, Published = 2. PublishStatusQuery.Latest is assumed to be 1 in PagePublishStatusQuery.PublishStatusQueryId. The input does not give these enum values.",
    "FilterActive is used only in commented-out code in the input. Where the commented intent is translated (GetPageRegionsByPageVersionId), FilterActive is assumed to mean that the template is not archived.",
    "The region query of GetPageRegionDetailsByPageVersionIdQueryHandler is commented out in the input (and the code refers to an undefined dbRegions); it is translated from its commented intent.",
    "Not translated because the input has no active database code: the else branch of GetPageDetailsById's QueryPageAsync (refers to undefined queryResult), the else branch of GetPageRenderDetailsById and GetPageRenderSummaryById (commented out), GetPageRenderDetailsByIdRange's page query (commented out, dbResults undefined) and its dependent block query, the date-based FilterByStatus logic (needs executionContext.ExecutionDate), and the entity-definition lookups, which come from a repository and not from the database.",
    "Not translated: the count query of ToPagedResultAsync in GetPageVersionSummariesByPageIdQueryHandler. The paging query uses pageNumber (1-based) and pageSize, assumed to be the members of the paged source query.",
    "GetCurrentUserContactDetails takes an int userId. The input takes the id from executionContext.UserContext, which is not a query parameter; the caller passes that value.",
    "GetPageAccessRuleSetByPageId is the single SQL used by both GetPageAccessRuleSetDetailsByPageIdQueryHandler and GetUpdatePageAccessRuleSetCommandByIdQueryHandler, since both load the same rows. GetPageDirectoryAccessByPageDirectoryId is shared the same way. GetUserWithRoleAndCreatorById is shared by GetUserDetailsByIdQueryHandler and GetUserSummaryByIdQueryHandler, which include the same navigations.",
    "Inherited access rules of a page are selected by a subquery on the page's PageDirectoryId, so the query keeps the single pageId parameter of its source query.",
    "GetRoleByRoleCode reproduces the handler's role-code lookup as a single query. The handler's dictionary lookup is case-sensitive in C#, while SQL Server's collation SQL_Latin1_General_CP1_CI_AS is case-insensitive; this difference is not reproduced. The handler's subsequent GetByIdAsync call is not translated.",
    "The IsSystemAccount and IsActive and IsArchived filters are written as = 0 or = 1 on bit columns; this matches EF's translation of the negated and boolean predicates, which also exclude NULL.",
    "GetPageDirectoryEntityMicroSummariesByIdRange returns the id and the title only; EntityDefinitionName and EntityDefinitionCode come from IEntityDefinitionRepository, not the database, and are not in the result.",
    "GetPageVersionBlockEntityMicroSummaries and GetPageVersionEntityMicroSummaries omit the same definition fields for the same reason.",
    "GetPageVersionBlockRenderDetailsById's GetCustomTemplate is a stub in the input (it always returns null) and is not translated.",
    "GetPageVersionBlockForUpdate has no archived-block-type filter, because the source handler has none. GetPageVersionBlockRenderDetailsById has the filter, as its source does.",
    "The draft and published selection in GetPageVersionWithPageDetails uses a derived table with TOP (1) and the EF ordering, so the tags of the selected page version are kept in the flat result.",
    "The Dapper pattern is connection.Query<T>(sql, new { ... }).ToList() with the implicit System.Linq. Dynamic results use connection.Query(sql, ...).ToList() and are returned as List<dynamic>.",
    "Every table is addressed as [{{schema}}].[Table] in the SQL text; the placeholder is replaced before compilation."
  ]
}
```