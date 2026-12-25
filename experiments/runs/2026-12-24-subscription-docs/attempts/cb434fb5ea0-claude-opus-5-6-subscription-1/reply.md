FILE: EmailDomain.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class EmailDomain
{
    public int EmailDomainId { get; set; }

    public string Name { get; set; } = string.Empty;

    public byte[] NameHash { get; set; } = [];

    public DateTime CreateDate { get; set; }
}
```

FILE: ImageAsset.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class ImageAsset
{
    public int ImageAssetId { get; set; }

    public string FileName { get; set; } = string.Empty;

    public string FileNameOnDisk { get; set; } = string.Empty;

    public string FileExtension { get; set; } = string.Empty;

    public string VerificationToken { get; set; } = string.Empty;

    public int WidthInPixels { get; set; }

    public int HeightInPixels { get; set; }

    /// <summary>
    /// Column [ImageCropAnchorLocationId]; the queries alias it to this name.
    /// </summary>
    public int? DefaultAnchorLocation { get; set; }

    public string Title { get; set; } = string.Empty;

    public long FileSizeInBytes { get; set; }

    public DateTime FileUpdateDate { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }

    public DateTime UpdateDate { get; set; }

    public int UpdaterId { get; set; }

    /// <summary>
    /// Filled only by the queries that include it.
    /// </summary>
    public User? Creator { get; set; }
}
```

FILE: ImageAssetGroup.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class ImageAssetGroup
{
    public int ImageAssetGroupId { get; set; }

    public string GroupName { get; set; } = string.Empty;

    public int? ParentImageAssetGroupId { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
}
```

FILE: ImageAssetGroupItem.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class ImageAssetGroupItem
{
    public int ImageAssetId { get; set; }

    public int ImageAssetGroupId { get; set; }

    public int Ordering { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
}
```

FILE: ImageAssetTag.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class ImageAssetTag
{
    public int ImageAssetId { get; set; }

    public int TagId { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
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

FILE: Page.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class Page
{
    public int PageId { get; set; }

    public int PageDirectoryId { get; set; }

    public int? LocaleId { get; set; }

    public string UrlPath { get; set; } = string.Empty;

    public int PageTypeId { get; set; }

    public string? CustomEntityDefinitionCode { get; set; }

    public string PublishStatusCode { get; set; } = string.Empty;

    public DateTime? PublishDate { get; set; }

    public DateTime? LastPublishDate { get; set; }

    public int AccessRuleViolationActionId { get; set; }

    public string? UserAreaCodeForSignInRedirect { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }

    /// <summary>
    /// Filled only by the queries that include it.
    /// </summary>
    public User? Creator { get; set; }

    /// <summary>
    /// Filled only by the queries that include it.
    /// </summary>
    public ICollection<PageTag> PageTags { get; set; } = new List<PageTag>();

    /// <summary>
    /// Filled only by the queries that include it.
    /// </summary>
    public ICollection<PageAccessRule> AccessRules { get; set; } = new List<PageAccessRule>();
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

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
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

    /// <summary>
    /// Filled only by the queries that include it.
    /// </summary>
    public ICollection<PageBlockTypeTemplate> PageBlockTemplates { get; set; } = new List<PageBlockTypeTemplate>();
}
```

FILE: PageBlockTypeTemplate.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageBlockTypeTemplate
{
    public int PageBlockTypeTemplateId { get; set; }

    public int PageBlockTypeId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string FileName { get; set; } = string.Empty;

    public DateTime CreateDate { get; set; }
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

    /// <summary>
    /// Filled only by the queries that include it.
    /// </summary>
    public User? Creator { get; set; }

    /// <summary>
    /// Filled only by the queries that include it.
    /// </summary>
    public ICollection<PageDirectoryLocale> PageDirectoryLocales { get; set; } = new List<PageDirectoryLocale>();

    /// <summary>
    /// Filled only by the queries that include it.
    /// </summary>
    public ICollection<PageDirectoryAccessRule> AccessRules { get; set; } = new List<PageDirectoryAccessRule>();

    /// <summary>
    /// Filled only by the queries that include it.
    /// </summary>
    public PageDirectoryPath? PageDirectoryPath { get; set; }
}
```

FILE: PageDirectoryAccessRule.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageDirectoryAccessRule
{
    public int PageDirectoryAccessRuleId { get; set; }

    public int PageDirectoryId { get; set; }

    public string UserAreaCode { get; set; } = string.Empty;

    public int? RoleId { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
}
```

FILE: PageDirectoryClosure.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageDirectoryClosure
{
    public int AncestorPageDirectoryId { get; set; }

    public int DescendantPageDirectoryId { get; set; }

    public int Distance { get; set; }

    /// <summary>
    /// Filled only by the queries that include it.
    /// </summary>
    public PageDirectory? AncestorPageDirectory { get; set; }
}
```

FILE: PageDirectoryLocale.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageDirectoryLocale
{
    public int PageDirectoryLocaleId { get; set; }

    public int PageDirectoryId { get; set; }

    public int LocaleId { get; set; }

    public string UrlPath { get; set; } = string.Empty;

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
}
```

FILE: PageDirectoryPath.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageDirectoryPath
{
    public int PageDirectoryId { get; set; }

    public int Depth { get; set; }

    public string FullUrlPath { get; set; } = string.Empty;
}
```

FILE: PageGroup.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageGroup
{
    public int PageGroupId { get; set; }

    public string GroupName { get; set; } = string.Empty;

    /// <summary>
    /// Column [ParentPageGroupId]; the queries alias it to this name.
    /// </summary>
    public int? ParentGroupId { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
}
```

FILE: PageGroupItem.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageGroupItem
{
    public int PageId { get; set; }

    public int PageGroupId { get; set; }

    public int Ordering { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
}
```

FILE: PagePublishStatusQuery.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PagePublishStatusQuery
{
    public int PageId { get; set; }

    public short PublishStatusQueryId { get; set; }

    public int PageVersionId { get; set; }
}
```

FILE: PageTag.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageTag
{
    public int PageId { get; set; }

    public int TagId { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }

    /// <summary>
    /// Filled only by the queries that include it.
    /// </summary>
    public Tag? Tag { get; set; }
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

    /// <summary>
    /// Filled only by the queries that include it.
    /// </summary>
    public ICollection<PageTemplateRegion> PageTemplateRegions { get; set; } = new List<PageTemplateRegion>();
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

    public bool IsCustomEntityRegion { get; set; }

    public DateTime CreateDate { get; set; }

    public DateTime UpdateDate { get; set; }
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

    /// <summary>
    /// Filled only by the queries that include it.
    /// </summary>
    public Page? Page { get; set; }

    /// <summary>
    /// Filled only by the queries that include it.
    /// </summary>
    public PageTemplate? PageTemplate { get; set; }

    /// <summary>
    /// Filled only by the queries that include it.
    /// </summary>
    public ImageAsset? OpenGraphImageAsset { get; set; }

    /// <summary>
    /// Filled only by the queries that include it.
    /// </summary>
    public User? Creator { get; set; }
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

FILE: Permission.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class Permission
{
    public int PermissionId { get; set; }

    public string? EntityDefinitionCode { get; set; }

    public string PermissionCode { get; set; } = string.Empty;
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

FILE: RolePermission.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class RolePermission
{
    public int RoleId { get; set; }

    public int PermissionId { get; set; }
}
```

FILE: Tag.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class Tag
{
    public int TagId { get; set; }

    public string TagText { get; set; } = string.Empty;

    public DateTime CreateDate { get; set; }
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

    public string? DisplayName { get; set; }

    public string? Email { get; set; }

    public string? UniqueEmail { get; set; }

    public string Username { get; set; } = string.Empty;

    public string UniqueUsername { get; set; } = string.Empty;

    public int? EmailDomainId { get; set; }

    public string? Password { get; set; }

    public int? PasswordHashVersion { get; set; }

    public string SecurityStamp { get; set; } = string.Empty;

    public DateTime? DeletedDate { get; set; }

    public DateTime? DeactivatedDate { get; set; }

    public DateTime LastPasswordChangeDate { get; set; }

    public DateTime? LastSignInDate { get; set; }

    public DateTime? PreviousSignInDate { get; set; }

    public bool RequirePasswordChange { get; set; }

    public int RoleId { get; set; }

    public string UserAreaCode { get; set; } = string.Empty;

    public bool? IsSystemAccount { get; set; }

    public DateTime? AccountVerifiedDate { get; set; }

    public DateTime CreateDate { get; set; }

    public int? CreatorId { get; set; }

    /// <summary>
    /// Filled only by the queries that include it.
    /// </summary>
    public Role? Role { get; set; }

    /// <summary>
    /// Filled only by the queries that include it.
    /// </summary>
    public User? Creator { get; set; }
}
```

FILE: UserArea.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class UserArea
{
    public string UserAreaCode { get; set; } = string.Empty;

    public string? Name { get; set; }
}
```

FILE: AuthenticateUserCredentialsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class AuthenticateUserCredentialsQuery
{
    public static List<User> AuthenticateUserCredentials(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        const string sql = """
            SELECT TOP (1)
                u.[UserId], u.[FirstName], u.[LastName], u.[DisplayName], u.[Email], u.[UniqueEmail],
                u.[Username], u.[UniqueUsername], u.[EmailDomainId], u.[Password], u.[PasswordHashVersion],
                u.[SecurityStamp], u.[DeletedDate], u.[DeactivatedDate], u.[LastPasswordChangeDate],
                u.[LastSignInDate], u.[PreviousSignInDate], u.[RequirePasswordChange], u.[RoleId],
                u.[UserAreaCode], u.[IsSystemAccount], u.[AccountVerifiedDate], u.[CreateDate], u.[CreatorId]
            FROM [{{schema}}].[User] AS u
            WHERE u.[UserAreaCode] = @userAreaCode
                AND u.[IsSystemAccount] = CAST(0 AS bit)
                AND u.[DeletedDate] IS NULL
                AND u.[DeactivatedDate] IS NULL
                AND u.[UniqueUsername] = @uniqueUsername
            """;

        return connection.Query<User>(sql, new
        {
            userAreaCode = new DbString { Value = userAreaCode, IsAnsi = true },
            uniqueUsername
        }).ToList();
    }
}
```

FILE: GetAllActiveLocalesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllActiveLocalesQuery
{
    public static List<Locale> GetAllActiveLocales(IDbConnection connection)
    {
        const string sql = """
            SELECT l.[LocaleId], l.[ParentLocaleId], l.[IETFLanguageTag], l.[LocaleName], l.[IsActive]
            FROM [{{schema}}].[Locale] AS l
            WHERE l.[IsActive] = CAST(1 AS bit)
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
            SELECT p.[PageBlockTypeId], p.[Name], p.[Description], p.[FileName], p.[IsArchived],
                p.[CreateDate], p.[UpdateDate]
            FROM [{{schema}}].[PageBlockType] AS p
            WHERE p.[IsArchived] = CAST(0 AS bit)
            ORDER BY p.[Name], p.[PageBlockTypeId]
            """;

        const string templatesSql = """
            SELECT t.[PageBlockTypeTemplateId], t.[PageBlockTypeId], t.[Name], t.[Description],
                t.[FileName], t.[CreateDate]
            FROM [{{schema}}].[PageBlockTypeTemplate] AS t
            INNER JOIN [{{schema}}].[PageBlockType] AS p ON t.[PageBlockTypeId] = p.[PageBlockTypeId]
            WHERE p.[IsArchived] = CAST(0 AS bit)
            ORDER BY t.[PageBlockTypeTemplateId]
            """;

        var blockTypes = connection.Query<PageBlockType>(sql).ToList();
        var templates = connection.Query<PageBlockTypeTemplate>(templatesSql).ToLookup(t => t.PageBlockTypeId);

        foreach (var blockType in blockTypes)
        {
            blockType.PageBlockTemplates = templates[blockType.PageBlockTypeId].ToList();
        }

        return blockTypes;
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
            SELECT d.[PageDirectoryId], d.[ParentPageDirectoryId], d.[Name], d.[UrlPath],
                d.[AccessRuleViolationActionId], d.[UserAreaCodeForSignInRedirect], d.[CreateDate], d.[CreatorId]
            FROM [{{schema}}].[PageDirectory] AS d
            ORDER BY d.[PageDirectoryId]
            """;

        const string accessRulesSql = """
            SELECT r.[PageDirectoryAccessRuleId], r.[PageDirectoryId], r.[UserAreaCode], r.[RoleId],
                r.[CreateDate], r.[CreatorId]
            FROM [{{schema}}].[PageDirectoryAccessRule] AS r
            ORDER BY r.[PageDirectoryAccessRuleId]
            """;

        const string localesSql = """
            SELECT l.[PageDirectoryLocaleId], l.[PageDirectoryId], l.[LocaleId], l.[UrlPath],
                l.[CreateDate], l.[CreatorId]
            FROM [{{schema}}].[PageDirectoryLocale] AS l
            ORDER BY l.[PageDirectoryLocaleId]
            """;

        var directories = connection.Query<PageDirectory>(sql).ToList();
        var accessRules = connection.Query<PageDirectoryAccessRule>(accessRulesSql).ToLookup(r => r.PageDirectoryId);
        var locales = connection.Query<PageDirectoryLocale>(localesSql).ToLookup(l => l.PageDirectoryId);

        foreach (var directory in directories)
        {
            directory.AccessRules = accessRules[directory.PageDirectoryId].ToList();
            directory.PageDirectoryLocales = locales[directory.PageDirectoryId].ToList();
        }

        return directories;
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
            SELECT g.[GroupName] AS [Name], g.[PageGroupId], g.[ParentPageGroupId] AS [ParentGroupId]
            FROM [{{schema}}].[PageGroup] AS g
            ORDER BY g.[GroupName]
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: GetAllPageGroupSummariesQuery.cs | CSharpQuery
```csharp
using System.Data;
using System.Dynamic;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupSummariesQuery
{
    public static List<dynamic> GetAllPageGroupSummaries(IDbConnection connection)
    {
        const string sql = """
            SELECT
                g.[PageGroupId], g.[GroupName], g.[ParentPageGroupId] AS [ParentGroupId], g.[CreateDate], g.[CreatorId],
                u.[UserId], u.[FirstName], u.[LastName], u.[DisplayName], u.[Email], u.[UniqueEmail],
                u.[Username], u.[UniqueUsername], u.[EmailDomainId], u.[Password], u.[PasswordHashVersion],
                u.[SecurityStamp], u.[DeletedDate], u.[DeactivatedDate], u.[LastPasswordChangeDate],
                u.[LastSignInDate], u.[PreviousSignInDate], u.[RequirePasswordChange], u.[RoleId],
                u.[UserAreaCode], u.[IsSystemAccount], u.[AccountVerifiedDate], u.[CreateDate], u.[CreatorId],
                (
                    SELECT COUNT(*)
                    FROM [{{schema}}].[PageGroupItem] AS i
                    WHERE i.[PageGroupId] = g.[PageGroupId]
                ) AS [NumPages]
            FROM [{{schema}}].[PageGroup] AS g
            INNER JOIN [{{schema}}].[User] AS u ON g.[CreatorId] = u.[UserId]
            ORDER BY g.[GroupName]
            """;

        return connection.Query<PageGroup, User, int, dynamic>(
            sql,
            (pageGroup, creator, numPages) =>
            {
                dynamic row = new ExpandoObject();
                row.PageGroup = pageGroup;
                row.Creator = creator;
                row.NumPages = numPages;
                return row;
            },
            splitOn: "UserId,NumPages").ToList();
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
            SELECT t.[PageTemplateId], t.[PageTypeId], t.[FileName], t.[FullPath], t.[Name], t.[Description],
                t.[CustomEntityDefinitionCode], t.[CustomEntityModelType], t.[IsArchived], t.[CreateDate], t.[UpdateDate]
            FROM [{{schema}}].[PageTemplate] AS t
            WHERE t.[IsArchived] = CAST(0 AS bit)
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
            SELECT p.[PageId], p.[PageDirectoryId], p.[LocaleId], p.[UrlPath], p.[PageTypeId],
                p.[CustomEntityDefinitionCode], p.[PublishStatusCode], p.[PublishDate], p.[LastPublishDate],
                p.[AccessRuleViolationActionId], p.[UserAreaCodeForSignInRedirect], p.[CreateDate], p.[CreatorId]
            FROM [{{schema}}].[Page] AS p
            WHERE p.[PageId] = @pageId
            """;

        const string accessRulesSql = """
            SELECT r.[PageAccessRuleId], r.[PageId], r.[UserAreaCode], r.[RoleId], r.[CreateDate], r.[CreatorId]
            FROM [{{schema}}].[PageAccessRule] AS r
            WHERE r.[PageId] = @pageId
            ORDER BY r.[PageAccessRuleId]
            """;

        var pages = connection.Query<Page>(sql, new { pageId }).ToList();

        foreach (var page in pages)
        {
            page.AccessRules = connection.Query<PageAccessRule>(accessRulesSql, new { pageId }).ToList();
        }

        return pages;
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdInheritedRulesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdInheritedRulesQuery
{
    public static List<PageDirectoryClosure> GetPageAccessRuleSetDetailsByPageIdInheritedRules(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT
                c.[AncestorPageDirectoryId], c.[DescendantPageDirectoryId], c.[Distance],
                d.[PageDirectoryId], d.[ParentPageDirectoryId], d.[Name], d.[UrlPath],
                d.[AccessRuleViolationActionId], d.[UserAreaCodeForSignInRedirect], d.[CreateDate], d.[CreatorId],
                p.[PageDirectoryId], p.[Depth], p.[FullUrlPath]
            FROM [{{schema}}].[PageDirectoryClosure] AS c
            INNER JOIN [{{schema}}].[PageDirectory] AS d ON c.[AncestorPageDirectoryId] = d.[PageDirectoryId]
            LEFT JOIN [{{schema}}].[PageDirectoryPath] AS p ON d.[PageDirectoryId] = p.[PageDirectoryId]
            WHERE c.[DescendantPageDirectoryId] = @pageDirectoryId
                AND EXISTS (
                    SELECT 1
                    FROM [{{schema}}].[PageDirectoryAccessRule] AS r
                    WHERE r.[PageDirectoryId] = c.[AncestorPageDirectoryId])
            ORDER BY c.[Distance] DESC, c.[AncestorPageDirectoryId], c.[DescendantPageDirectoryId]
            """;

        const string accessRulesSql = """
            SELECT r.[PageDirectoryAccessRuleId], r.[PageDirectoryId], r.[UserAreaCode], r.[RoleId],
                r.[CreateDate], r.[CreatorId]
            FROM [{{schema}}].[PageDirectoryAccessRule] AS r
            WHERE EXISTS (
                SELECT 1
                FROM [{{schema}}].[PageDirectoryClosure] AS c
                WHERE c.[AncestorPageDirectoryId] = r.[PageDirectoryId]
                    AND c.[DescendantPageDirectoryId] = @pageDirectoryId)
            ORDER BY r.[PageDirectoryAccessRuleId]
            """;

        var closures = connection.Query<PageDirectoryClosure, PageDirectory, PageDirectoryPath, PageDirectoryClosure>(
            sql,
            (closure, directory, path) =>
            {
                directory.PageDirectoryPath = path;
                closure.AncestorPageDirectory = directory;
                return closure;
            },
            new { pageDirectoryId },
            splitOn: "PageDirectoryId,PageDirectoryId").ToList();

        var accessRules = connection
            .Query<PageDirectoryAccessRule>(accessRulesSql, new { pageDirectoryId })
            .ToLookup(r => r.PageDirectoryId);

        foreach (var closure in closures)
        {
            closure.AncestorPageDirectory!.AccessRules = accessRules[closure.AncestorPageDirectoryId].ToList();
        }

        return closures;
    }
}
```

FILE: GetPageDetailsByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDetailsByIdQuery
{
    public static List<PageVersion> GetPageDetailsById(IDbConnection connection, int id)
    {
        // WorkFlowStatus.Draft = 1, WorkFlowStatus.Published = 4
        const string sql = """
            SELECT TOP (1)
                v.[PageVersionId], v.[PageId], v.[PageTemplateId], v.[DisplayVersion], v.[Title], v.[MetaDescription],
                v.[WorkFlowStatusId], v.[ExcludeFromSitemap], v.[OpenGraphTitle], v.[OpenGraphDescription],
                v.[OpenGraphImageId], v.[CreateDate], v.[CreatorId],
                vu.[UserId], vu.[FirstName], vu.[LastName], vu.[DisplayName], vu.[Email], vu.[UniqueEmail],
                vu.[Username], vu.[UniqueUsername], vu.[EmailDomainId], vu.[Password], vu.[PasswordHashVersion],
                vu.[SecurityStamp], vu.[DeletedDate], vu.[DeactivatedDate], vu.[LastPasswordChangeDate],
                vu.[LastSignInDate], vu.[PreviousSignInDate], vu.[RequirePasswordChange], vu.[RoleId],
                vu.[UserAreaCode], vu.[IsSystemAccount], vu.[AccountVerifiedDate], vu.[CreateDate], vu.[CreatorId],
                t.[PageTemplateId], t.[PageTypeId], t.[FileName], t.[FullPath], t.[Name], t.[Description],
                t.[CustomEntityDefinitionCode], t.[CustomEntityModelType], t.[IsArchived], t.[CreateDate], t.[UpdateDate],
                p.[PageId], p.[PageDirectoryId], p.[LocaleId], p.[UrlPath], p.[PageTypeId],
                p.[CustomEntityDefinitionCode], p.[PublishStatusCode], p.[PublishDate], p.[LastPublishDate],
                p.[AccessRuleViolationActionId], p.[UserAreaCodeForSignInRedirect], p.[CreateDate], p.[CreatorId],
                pu.[UserId], pu.[FirstName], pu.[LastName], pu.[DisplayName], pu.[Email], pu.[UniqueEmail],
                pu.[Username], pu.[UniqueUsername], pu.[EmailDomainId], pu.[Password], pu.[PasswordHashVersion],
                pu.[SecurityStamp], pu.[DeletedDate], pu.[DeactivatedDate], pu.[LastPasswordChangeDate],
                pu.[LastSignInDate], pu.[PreviousSignInDate], pu.[RequirePasswordChange], pu.[RoleId],
                pu.[UserAreaCode], pu.[IsSystemAccount], pu.[AccountVerifiedDate], pu.[CreateDate], pu.[CreatorId],
                a.[ImageAssetId], a.[FileName], a.[FileNameOnDisk], a.[FileExtension], a.[VerificationToken],
                a.[WidthInPixels], a.[HeightInPixels], a.[ImageCropAnchorLocationId] AS [DefaultAnchorLocation],
                a.[Title], a.[FileSizeInBytes], a.[FileUpdateDate], a.[CreateDate], a.[CreatorId],
                a.[UpdateDate], a.[UpdaterId],
                au.[UserId], au.[FirstName], au.[LastName], au.[DisplayName], au.[Email], au.[UniqueEmail],
                au.[Username], au.[UniqueUsername], au.[EmailDomainId], au.[Password], au.[PasswordHashVersion],
                au.[SecurityStamp], au.[DeletedDate], au.[DeactivatedDate], au.[LastPasswordChangeDate],
                au.[LastSignInDate], au.[PreviousSignInDate], au.[RequirePasswordChange], au.[RoleId],
                au.[UserAreaCode], au.[IsSystemAccount], au.[AccountVerifiedDate], au.[CreateDate], au.[CreatorId]
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON v.[PageTemplateId] = t.[PageTemplateId]
            INNER JOIN [{{schema}}].[User] AS vu ON v.[CreatorId] = vu.[UserId]
            INNER JOIN [{{schema}}].[Page] AS p ON v.[PageId] = p.[PageId]
            INNER JOIN [{{schema}}].[User] AS pu ON p.[CreatorId] = pu.[UserId]
            LEFT JOIN [{{schema}}].[ImageAsset] AS a ON v.[OpenGraphImageId] = a.[ImageAssetId]
            LEFT JOIN [{{schema}}].[User] AS au ON a.[CreatorId] = au.[UserId]
            WHERE t.[IsArchived] = CAST(0 AS bit)
                AND v.[PageId] = @id
            ORDER BY
                CASE WHEN v.[WorkFlowStatusId] = 1 THEN 1 ELSE 0 END DESC,
                CASE WHEN v.[WorkFlowStatusId] = 4 THEN 1 ELSE 0 END DESC,
                v.[CreateDate] DESC
            """;

        const string tagsSql = """
            SELECT pt.[PageId], pt.[TagId], pt.[CreateDate], pt.[CreatorId],
                t.[TagId], t.[TagText], t.[CreateDate]
            FROM [{{schema}}].[PageTag] AS pt
            INNER JOIN [{{schema}}].[Tag] AS t ON pt.[TagId] = t.[TagId]
            WHERE pt.[PageId] = @id
            ORDER BY pt.[PageId], pt.[TagId]
            """;

        var versions = connection.Query<PageVersion, User, PageTemplate, Page, User, ImageAsset, User, PageVersion>(
            sql,
            (version, versionCreator, template, page, pageCreator, image, imageCreator) =>
            {
                version.Creator = versionCreator;
                version.PageTemplate = template;
                page.Creator = pageCreator;
                version.Page = page;

                if (image != null)
                {
                    image.Creator = imageCreator;
                    version.OpenGraphImageAsset = image;
                }

                return version;
            },
            new { id },
            splitOn: "UserId,PageTemplateId,PageId,UserId,ImageAssetId,UserId").ToList();

        foreach (var version in versions)
        {
            version.Page!.PageTags = connection.Query<PageTag, Tag, PageTag>(
                tagsSql,
                (pageTag, tag) =>
                {
                    pageTag.Tag = tag;
                    return pageTag;
                },
                new { id },
                splitOn: "TagId").ToList();
        }

        return versions;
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
            SELECT d.[PageDirectoryId], d.[ParentPageDirectoryId], d.[Name], d.[UrlPath],
                d.[AccessRuleViolationActionId], d.[UserAreaCodeForSignInRedirect], d.[CreateDate], d.[CreatorId]
            FROM [{{schema}}].[PageDirectory] AS d
            WHERE d.[PageDirectoryId] = @pageDirectoryId
            """;

        const string accessRulesSql = """
            SELECT r.[PageDirectoryAccessRuleId], r.[PageDirectoryId], r.[UserAreaCode], r.[RoleId],
                r.[CreateDate], r.[CreatorId]
            FROM [{{schema}}].[PageDirectoryAccessRule] AS r
            WHERE r.[PageDirectoryId] = @pageDirectoryId
            ORDER BY r.[PageDirectoryAccessRuleId]
            """;

        var directories = connection.Query<PageDirectory>(sql, new { pageDirectoryId }).ToList();

        foreach (var directory in directories)
        {
            directory.AccessRules = connection
                .Query<PageDirectoryAccessRule>(accessRulesSql, new { pageDirectoryId })
                .ToList();
        }

        return directories;
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdInheritedRulesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdInheritedRulesQuery
{
    public static List<PageDirectoryClosure> GetPageDirectoryAccessDetailsByPageDirectoryIdInheritedRules(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT
                c.[AncestorPageDirectoryId], c.[DescendantPageDirectoryId], c.[Distance],
                d.[PageDirectoryId], d.[ParentPageDirectoryId], d.[Name], d.[UrlPath],
                d.[AccessRuleViolationActionId], d.[UserAreaCodeForSignInRedirect], d.[CreateDate], d.[CreatorId],
                p.[PageDirectoryId], p.[Depth], p.[FullUrlPath]
            FROM [{{schema}}].[PageDirectoryClosure] AS c
            INNER JOIN [{{schema}}].[PageDirectory] AS d ON c.[AncestorPageDirectoryId] = d.[PageDirectoryId]
            LEFT JOIN [{{schema}}].[PageDirectoryPath] AS p ON d.[PageDirectoryId] = p.[PageDirectoryId]
            WHERE c.[DescendantPageDirectoryId] = @pageDirectoryId
                AND c.[AncestorPageDirectoryId] <> c.[DescendantPageDirectoryId]
                AND EXISTS (
                    SELECT 1
                    FROM [{{schema}}].[PageDirectoryAccessRule] AS r
                    WHERE r.[PageDirectoryId] = c.[AncestorPageDirectoryId])
            ORDER BY c.[Distance] DESC, c.[AncestorPageDirectoryId], c.[DescendantPageDirectoryId]
            """;

        const string accessRulesSql = """
            SELECT r.[PageDirectoryAccessRuleId], r.[PageDirectoryId], r.[UserAreaCode], r.[RoleId],
                r.[CreateDate], r.[CreatorId]
            FROM [{{schema}}].[PageDirectoryAccessRule] AS r
            WHERE EXISTS (
                SELECT 1
                FROM [{{schema}}].[PageDirectoryClosure] AS c
                WHERE c.[AncestorPageDirectoryId] = r.[PageDirectoryId]
                    AND c.[DescendantPageDirectoryId] = @pageDirectoryId
                    AND c.[AncestorPageDirectoryId] <> c.[DescendantPageDirectoryId])
            ORDER BY r.[PageDirectoryAccessRuleId]
            """;

        var closures = connection.Query<PageDirectoryClosure, PageDirectory, PageDirectoryPath, PageDirectoryClosure>(
            sql,
            (closure, directory, path) =>
            {
                directory.PageDirectoryPath = path;
                closure.AncestorPageDirectory = directory;
                return closure;
            },
            new { pageDirectoryId },
            splitOn: "PageDirectoryId,PageDirectoryId").ToList();

        var accessRules = connection
            .Query<PageDirectoryAccessRule>(accessRulesSql, new { pageDirectoryId })
            .ToLookup(r => r.PageDirectoryId);

        foreach (var closure in closures)
        {
            closure.AncestorPageDirectory!.AccessRules = accessRules[closure.AncestorPageDirectoryId].ToList();
        }

        return closures;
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
    public static List<dynamic> GetPageDirectoryEntityMicroSummariesByIdRange(
        IDbConnection connection,
        IEnumerable<int> pageDirectoryIds,
        string name,
        string entityDefinitionCode)
    {
        const string sql = """
            SELECT
                d.[PageDirectoryId] AS [RootEntityId],
                COALESCE(d.[Name], d.[UrlPath]) AS [RootEntityTitle],
                @name AS [EntityDefinitionName],
                @entityDefinitionCode AS [EntityDefinitionCode]
            FROM [{{schema}}].[PageDirectory] AS d
            WHERE d.[PageDirectoryId] IN @pageDirectoryIds
            """;

        return connection.Query<dynamic>(sql, new { pageDirectoryIds, name, entityDefinitionCode }).ToList();
    }
}
```

FILE: GetPageDirectoryTreeQuery.cs | CSharpQuery
```csharp
using System.Data;
using System.Dynamic;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryTreeQuery
{
    public static List<dynamic> GetPageDirectoryTree(IDbConnection connection)
    {
        const string sql = """
            SELECT
                d.[PageDirectoryId], d.[ParentPageDirectoryId], d.[Name], d.[UrlPath],
                d.[AccessRuleViolationActionId], d.[UserAreaCodeForSignInRedirect], d.[CreateDate], d.[CreatorId],
                u.[UserId], u.[FirstName], u.[LastName], u.[DisplayName], u.[Email], u.[UniqueEmail],
                u.[Username], u.[UniqueUsername], u.[EmailDomainId], u.[Password], u.[PasswordHashVersion],
                u.[SecurityStamp], u.[DeletedDate], u.[DeactivatedDate], u.[LastPasswordChangeDate],
                u.[LastSignInDate], u.[PreviousSignInDate], u.[RequirePasswordChange], u.[RoleId],
                u.[UserAreaCode], u.[IsSystemAccount], u.[AccountVerifiedDate], u.[CreateDate], u.[CreatorId],
                (
                    SELECT COUNT(*)
                    FROM [{{schema}}].[Page] AS p
                    WHERE p.[PageDirectoryId] = d.[PageDirectoryId]
                ) AS [NumPages]
            FROM [{{schema}}].[PageDirectory] AS d
            INNER JOIN [{{schema}}].[User] AS u ON d.[CreatorId] = u.[UserId]
            """;

        return connection.Query<PageDirectory, User, int, dynamic>(
            sql,
            (pageDirectory, creator, numPages) =>
            {
                pageDirectory.Creator = creator;

                dynamic row = new ExpandoObject();
                row.Creator = creator;
                row.PageDirectory = pageDirectory;
                row.NumPages = numPages;
                return row;
            },
            splitOn: "UserId,NumPages").ToList();
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdPageVersionBlocksQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRegionDetailsByPageVersionIdPageVersionBlocksQuery
{
    public static List<PageVersionBlock> GetPageRegionDetailsByPageVersionIdPageVersionBlocks(IDbConnection connection, int pageVersionId)
    {
        const string sql = """
            SELECT b.[PageVersionBlockId], b.[PageVersionId], b.[PageTemplateRegionId], b.[PageBlockTypeId],
                b.[SerializedData], b.[Ordering], b.[PageBlockTypeTemplateId], b.[CreateDate], b.[CreatorId], b.[UpdateDate]
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS t ON b.[PageBlockTypeId] = t.[PageBlockTypeId]
            WHERE t.[IsArchived] = CAST(0 AS bit)
                AND b.[PageVersionId] = @pageVersionId
            """;

        return connection.Query<PageVersionBlock>(sql, new { pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdQuery
{
    public static List<PageVersion> GetPageRenderDetailsById(IDbConnection connection, int pageId, int pageVersionId)
    {
        const string sql = """
            SELECT TOP (1)
                v.[PageVersionId], v.[PageId], v.[PageTemplateId], v.[DisplayVersion], v.[Title], v.[MetaDescription],
                v.[WorkFlowStatusId], v.[ExcludeFromSitemap], v.[OpenGraphTitle], v.[OpenGraphDescription],
                v.[OpenGraphImageId], v.[CreateDate], v.[CreatorId],
                p.[PageId], p.[PageDirectoryId], p.[LocaleId], p.[UrlPath], p.[PageTypeId],
                p.[CustomEntityDefinitionCode], p.[PublishStatusCode], p.[PublishDate], p.[LastPublishDate],
                p.[AccessRuleViolationActionId], p.[UserAreaCodeForSignInRedirect], p.[CreateDate], p.[CreatorId],
                a.[ImageAssetId], a.[FileName], a.[FileNameOnDisk], a.[FileExtension], a.[VerificationToken],
                a.[WidthInPixels], a.[HeightInPixels], a.[ImageCropAnchorLocationId] AS [DefaultAnchorLocation],
                a.[Title], a.[FileSizeInBytes], a.[FileUpdateDate], a.[CreateDate], a.[CreatorId],
                a.[UpdateDate], a.[UpdaterId],
                t.[PageTemplateId], t.[PageTypeId], t.[FileName], t.[FullPath], t.[Name], t.[Description],
                t.[CustomEntityDefinitionCode], t.[CustomEntityModelType], t.[IsArchived], t.[CreateDate], t.[UpdateDate]
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON v.[PageTemplateId] = t.[PageTemplateId]
            INNER JOIN [{{schema}}].[Page] AS p ON v.[PageId] = p.[PageId]
            LEFT JOIN [{{schema}}].[ImageAsset] AS a ON v.[OpenGraphImageId] = a.[ImageAssetId]
            WHERE t.[IsArchived] = CAST(0 AS bit)
                AND v.[PageId] = @pageId
                AND v.[PageVersionId] = @pageVersionId
            """;

        const string regionsSql = """
            SELECT r.[PageTemplateRegionId], r.[PageTemplateId], r.[Name], r.[IsCustomEntityRegion],
                r.[CreateDate], r.[UpdateDate]
            FROM [{{schema}}].[PageTemplateRegion] AS r
            WHERE r.[PageTemplateId] = @pageTemplateId
            ORDER BY r.[PageTemplateRegionId]
            """;

        var versions = connection.Query<PageVersion, Page, ImageAsset, PageTemplate, PageVersion>(
            sql,
            (version, page, image, template) =>
            {
                version.Page = page;
                version.OpenGraphImageAsset = image;
                version.PageTemplate = template;
                return version;
            },
            new { pageId, pageVersionId },
            splitOn: "PageId,ImageAssetId,PageTemplateId").ToList();

        foreach (var version in versions)
        {
            version.PageTemplate!.PageTemplateRegions = connection
                .Query<PageTemplateRegion>(regionsSql, new { pageTemplateId = version.PageTemplateId })
                .ToList();
        }

        return versions;
    }
}
```

FILE: GetPageRenderDetailsByIdPageBlocksQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdPageBlocksQuery
{
    public static List<PageVersionBlock> GetPageRenderDetailsByIdPageBlocks(IDbConnection connection, int pageVersionId)
    {
        const string sql = """
            SELECT b.[PageVersionBlockId], b.[PageVersionId], b.[PageTemplateRegionId], b.[PageBlockTypeId],
                b.[SerializedData], b.[Ordering], b.[PageBlockTypeTemplateId], b.[CreateDate], b.[CreatorId], b.[UpdateDate]
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS t ON b.[PageBlockTypeId] = t.[PageBlockTypeId]
            WHERE t.[IsArchived] = CAST(0 AS bit)
                AND b.[PageVersionId] = @pageVersionId
            """;

        return connection.Query<PageVersionBlock>(sql, new { pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdRangePageBlocksQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdRangePageBlocksQuery
{
    public static List<PageVersionBlock> GetPageRenderDetailsByIdRangePageBlocks(IDbConnection connection, IEnumerable<int> versionIds)
    {
        const string sql = """
            SELECT b.[PageVersionBlockId], b.[PageVersionId], b.[PageTemplateRegionId], b.[PageBlockTypeId],
                b.[SerializedData], b.[Ordering], b.[PageBlockTypeTemplateId], b.[CreateDate], b.[CreatorId], b.[UpdateDate]
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS t ON b.[PageBlockTypeId] = t.[PageBlockTypeId]
            WHERE t.[IsArchived] = CAST(0 AS bit)
                AND b.[PageVersionId] IN @versionIds
            """;

        return connection.Query<PageVersionBlock>(sql, new { versionIds }).ToList();
    }
}
```

FILE: GetPageRenderSummaryByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderSummaryByIdQuery
{
    public static List<PageVersion> GetPageRenderSummaryById(IDbConnection connection, int pageId, int pageVersionId)
    {
        const string sql = """
            SELECT TOP (1)
                v.[PageVersionId], v.[PageId], v.[PageTemplateId], v.[DisplayVersion], v.[Title], v.[MetaDescription],
                v.[WorkFlowStatusId], v.[ExcludeFromSitemap], v.[OpenGraphTitle], v.[OpenGraphDescription],
                v.[OpenGraphImageId], v.[CreateDate], v.[CreatorId],
                a.[ImageAssetId], a.[FileName], a.[FileNameOnDisk], a.[FileExtension], a.[VerificationToken],
                a.[WidthInPixels], a.[HeightInPixels], a.[ImageCropAnchorLocationId] AS [DefaultAnchorLocation],
                a.[Title], a.[FileSizeInBytes], a.[FileUpdateDate], a.[CreateDate], a.[CreatorId],
                a.[UpdateDate], a.[UpdaterId]
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON v.[PageTemplateId] = t.[PageTemplateId]
            LEFT JOIN [{{schema}}].[ImageAsset] AS a ON v.[OpenGraphImageId] = a.[ImageAssetId]
            WHERE t.[IsArchived] = CAST(0 AS bit)
                AND v.[PageId] = @pageId
                AND v.[PageVersionId] = @pageVersionId
            """;

        return connection.Query<PageVersion, ImageAsset, PageVersion>(
            sql,
            (version, image) =>
            {
                version.OpenGraphImageAsset = image;
                return version;
            },
            new { pageId, pageVersionId },
            splitOn: "ImageAssetId").ToList();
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
    public static List<Page> GetPageRouteLookupPages(IDbConnection connection)
    {
        const string sql = """
            SELECT p.[PageId], p.[PageDirectoryId], p.[LocaleId], p.[UrlPath], p.[PageTypeId],
                p.[CustomEntityDefinitionCode], p.[PublishStatusCode], p.[PublishDate], p.[LastPublishDate],
                p.[AccessRuleViolationActionId], p.[UserAreaCodeForSignInRedirect], p.[CreateDate], p.[CreatorId]
            FROM [{{schema}}].[Page] AS p
            ORDER BY p.[PageId]
            """;

        const string accessRulesSql = """
            SELECT r.[PageAccessRuleId], r.[PageId], r.[UserAreaCode], r.[RoleId], r.[CreateDate], r.[CreatorId]
            FROM [{{schema}}].[PageAccessRule] AS r
            ORDER BY r.[PageAccessRuleId]
            """;

        var pages = connection.Query<Page>(sql).ToList();
        var accessRules = connection.Query<PageAccessRule>(accessRulesSql).ToLookup(r => r.PageId);

        foreach (var page in pages)
        {
            page.AccessRules = accessRules[page.PageId].ToList();
        }

        return pages;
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
    public static List<dynamic> GetPageRouteLookupPageVersions(IDbConnection connection)
    {
        const string sql = """
            SELECT v.[PageId], v.[PageVersionId], v.[Title], v.[WorkFlowStatusId], v.[CreateDate],
                v.[ExcludeFromSitemap], v.[PageTemplateId]
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON v.[PageTemplateId] = t.[PageTemplateId]
            WHERE t.[IsArchived] = CAST(0 AS bit)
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
    public static List<dynamic> GetPageRouteLookupPageTemplates(IDbConnection connection)
    {
        const string sql = """
            SELECT
                t.[PageTemplateId],
                CASE WHEN EXISTS (
                    SELECT 1
                    FROM [{{schema}}].[PageTemplateRegion] AS r
                    WHERE r.[PageTemplateId] = t.[PageTemplateId] AND r.[IsCustomEntityRegion] = CAST(0 AS bit)
                ) THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS [HasPageRegions],
                CASE WHEN EXISTS (
                    SELECT 1
                    FROM [{{schema}}].[PageTemplateRegion] AS r
                    WHERE r.[PageTemplateId] = t.[PageTemplateId] AND r.[IsCustomEntityRegion] = CAST(1 AS bit)
                ) THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS [HasCustomEntityRegions]
            FROM [{{schema}}].[PageTemplate] AS t
            WHERE t.[IsArchived] = CAST(0 AS bit)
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
    public static List<PageAccessRule> GetPageRouteLookupAccessRules(IDbConnection connection)
    {
        const string sql = """
            SELECT r.[PageAccessRuleId], r.[PageId], r.[UserAreaCode], r.[RoleId], r.[CreateDate], r.[CreatorId]
            FROM [{{schema}}].[PageAccessRule] AS r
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
    public static List<Page> GetPageSummariesByIdRange(IDbConnection connection, short publishStatusQueryId, IEnumerable<int> pageIds)
    {
        const string sql = """
            SELECT
                p.[PageId], p.[PageDirectoryId], p.[LocaleId], p.[UrlPath], p.[PageTypeId],
                p.[CustomEntityDefinitionCode], p.[PublishStatusCode], p.[PublishDate], p.[LastPublishDate],
                p.[AccessRuleViolationActionId], p.[UserAreaCodeForSignInRedirect], p.[CreateDate], p.[CreatorId],
                u.[UserId], u.[FirstName], u.[LastName], u.[DisplayName], u.[Email], u.[UniqueEmail],
                u.[Username], u.[UniqueUsername], u.[EmailDomainId], u.[Password], u.[PasswordHashVersion],
                u.[SecurityStamp], u.[DeletedDate], u.[DeactivatedDate], u.[LastPasswordChangeDate],
                u.[LastSignInDate], u.[PreviousSignInDate], u.[RequirePasswordChange], u.[RoleId],
                u.[UserAreaCode], u.[IsSystemAccount], u.[AccountVerifiedDate], u.[CreateDate], u.[CreatorId]
            FROM [{{schema}}].[PagePublishStatusQuery] AS q
            INNER JOIN [{{schema}}].[PageVersion] AS v ON q.[PageVersionId] = v.[PageVersionId]
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON v.[PageTemplateId] = t.[PageTemplateId]
            INNER JOIN [{{schema}}].[Page] AS p ON q.[PageId] = p.[PageId]
            INNER JOIN [{{schema}}].[User] AS u ON p.[CreatorId] = u.[UserId]
            WHERE q.[PublishStatusQueryId] = @publishStatusQueryId
                AND t.[IsArchived] = CAST(0 AS bit)
                AND q.[PageId] IN @pageIds
            """;

        return connection.Query<Page, User, Page>(
            sql,
            (page, creator) =>
            {
                page.Creator = creator;
                return page;
            },
            new { publishStatusQueryId, pageIds },
            splitOn: "UserId").ToList();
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
            SELECT t.[PageTemplateId], t.[PageTypeId], t.[FileName], t.[FullPath], t.[Name], t.[Description],
                t.[CustomEntityDefinitionCode], t.[CustomEntityModelType], t.[IsArchived], t.[CreateDate], t.[UpdateDate]
            FROM [{{schema}}].[PageTemplate] AS t
            WHERE t.[PageTemplateId] = @pageTemplateId
            """;

        const string regionsSql = """
            SELECT r.[PageTemplateRegionId], r.[PageTemplateId], r.[Name], r.[IsCustomEntityRegion],
                r.[CreateDate], r.[UpdateDate]
            FROM [{{schema}}].[PageTemplateRegion] AS r
            WHERE r.[PageTemplateId] = @pageTemplateId
            ORDER BY r.[PageTemplateRegionId]
            """;

        var templates = connection.Query<PageTemplate>(sql, new { pageTemplateId }).ToList();

        foreach (var template in templates)
        {
            template.PageTemplateRegions = connection
                .Query<PageTemplateRegion>(regionsSql, new { pageTemplateId })
                .ToList();
        }

        return templates;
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
    public static List<dynamic> GetPageVersionBlockEntityMicroSummariesByIdRange(
        IDbConnection connection,
        IEnumerable<int> pageVersionBlockIds,
        string entityDefinitionCode,
        string name)
    {
        const string sql = """
            SELECT
                b.[PageVersionBlockId] AS [ChildEntityId],
                v.[PageId] AS [RootEntityId],
                v.[Title] AS [RootEntityTitle],
                @entityDefinitionCode AS [EntityDefinitionCode],
                @name AS [EntityDefinitionName],
                CASE WHEN NOT EXISTS (
                    SELECT 1
                    FROM [{{schema}}].[PagePublishStatusQuery] AS q
                    WHERE q.[PageVersionId] = v.[PageVersionId]
                ) THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS [IsPreviousVersion]
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS t ON b.[PageBlockTypeId] = t.[PageBlockTypeId]
            INNER JOIN [{{schema}}].[PageVersion] AS v ON b.[PageVersionId] = v.[PageVersionId]
            WHERE t.[IsArchived] = CAST(0 AS bit)
                AND b.[PageVersionBlockId] IN @pageVersionBlockIds
            """;

        return connection.Query<dynamic>(sql, new { pageVersionBlockIds, entityDefinitionCode, name }).ToList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using System.Dynamic;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdQuery
{
    public static List<dynamic> GetPageVersionBlockRenderDetailsById(IDbConnection connection, int pageVersionBlockId)
    {
        const string sql = """
            SELECT b.[PageVersionBlockId], b.[PageVersionId], b.[PageTemplateRegionId], b.[PageBlockTypeId],
                b.[SerializedData], b.[Ordering], b.[PageBlockTypeTemplateId], b.[CreateDate], b.[CreatorId], b.[UpdateDate],
                t.[FileName] AS [BlockTypeFileName]
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS t ON b.[PageBlockTypeId] = t.[PageBlockTypeId]
            WHERE t.[IsArchived] = CAST(0 AS bit)
                AND b.[PageVersionBlockId] = @pageVersionBlockId
            """;

        return connection.Query<PageVersionBlock, string, dynamic>(
            sql,
            (pageBlock, blockTypeFileName) =>
            {
                dynamic row = new ExpandoObject();
                row.PageBlock = pageBlock;
                row.BlockTypeFileName = blockTypeFileName;
                return row;
            },
            new { pageVersionBlockId },
            splitOn: "BlockTypeFileName").ToList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdOrderedBlockIdsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdOrderedBlockIdsQuery
{
    public static List<dynamic> GetPageVersionBlockRenderDetailsByIdOrderedBlockIds(
        IDbConnection connection,
        int pageVersionId,
        int pageTemplateRegionId)
    {
        const string sql = """
            SELECT b.[PageVersionBlockId]
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS t ON b.[PageBlockTypeId] = t.[PageBlockTypeId]
            WHERE t.[IsArchived] = CAST(0 AS bit)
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
    public static List<dynamic> GetPageVersionEntityMicroSummariesByIdRange(
        IDbConnection connection,
        IEnumerable<int> pageVersionIds,
        string entityDefinitionCode,
        string name)
    {
        const string sql = """
            SELECT
                v.[PageVersionId] AS [ChildEntityId],
                v.[PageId] AS [RootEntityId],
                v.[Title] AS [RootEntityTitle],
                @entityDefinitionCode AS [EntityDefinitionCode],
                @name AS [EntityDefinitionName],
                CASE WHEN NOT EXISTS (
                    SELECT 1
                    FROM [{{schema}}].[PagePublishStatusQuery] AS q
                    WHERE q.[PageVersionId] = v.[PageVersionId]
                ) THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS [IsPreviousVersion]
            FROM [{{schema}}].[PageVersion] AS v
            WHERE v.[PageVersionId] IN @pageVersionIds
            """;

        return connection.Query<dynamic>(sql, new { pageVersionIds, entityDefinitionCode, name }).ToList();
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
    public static List<PageVersion> GetPageVersionSummariesByPageId(IDbConnection connection, int id)
    {
        // WorkFlowStatus.Draft = 1
        const string sql = """
            SELECT
                v.[PageVersionId], v.[PageId], v.[PageTemplateId], v.[DisplayVersion], v.[Title], v.[MetaDescription],
                v.[WorkFlowStatusId], v.[ExcludeFromSitemap], v.[OpenGraphTitle], v.[OpenGraphDescription],
                v.[OpenGraphImageId], v.[CreateDate], v.[CreatorId],
                u.[UserId], u.[FirstName], u.[LastName], u.[DisplayName], u.[Email], u.[UniqueEmail],
                u.[Username], u.[UniqueUsername], u.[EmailDomainId], u.[Password], u.[PasswordHashVersion],
                u.[SecurityStamp], u.[DeletedDate], u.[DeactivatedDate], u.[LastPasswordChangeDate],
                u.[LastSignInDate], u.[PreviousSignInDate], u.[RequirePasswordChange], u.[RoleId],
                u.[UserAreaCode], u.[IsSystemAccount], u.[AccountVerifiedDate], u.[CreateDate], u.[CreatorId],
                t.[PageTemplateId], t.[PageTypeId], t.[FileName], t.[FullPath], t.[Name], t.[Description],
                t.[CustomEntityDefinitionCode], t.[CustomEntityModelType], t.[IsArchived], t.[CreateDate], t.[UpdateDate],
                a.[ImageAssetId], a.[FileName], a.[FileNameOnDisk], a.[FileExtension], a.[VerificationToken],
                a.[WidthInPixels], a.[HeightInPixels], a.[ImageCropAnchorLocationId] AS [DefaultAnchorLocation],
                a.[Title], a.[FileSizeInBytes], a.[FileUpdateDate], a.[CreateDate], a.[CreatorId],
                a.[UpdateDate], a.[UpdaterId]
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON v.[PageTemplateId] = t.[PageTemplateId]
            INNER JOIN [{{schema}}].[User] AS u ON v.[CreatorId] = u.[UserId]
            LEFT JOIN [{{schema}}].[ImageAsset] AS a ON v.[OpenGraphImageId] = a.[ImageAssetId]
            WHERE t.[IsArchived] = CAST(0 AS bit)
                AND v.[PageId] = @id
            ORDER BY
                CASE WHEN v.[WorkFlowStatusId] = 1 THEN 1 ELSE 0 END DESC,
                v.[CreateDate] DESC
            """;

        return connection.Query<PageVersion, User, PageTemplate, ImageAsset, PageVersion>(
            sql,
            (version, creator, template, image) =>
            {
                version.Creator = creator;
                version.PageTemplate = template;
                version.OpenGraphImageAsset = image;
                return version;
            },
            new { id },
            splitOn: "UserId,PageTemplateId,ImageAssetId").ToList();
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
    public static List<Role> GetRoleDetailsByRoleCode(IDbConnection connection)
    {
        const string sql = """
            SELECT r.[RoleId], r.[Title], r.[RoleCode], r.[UserAreaCode]
            FROM [{{schema}}].[Role] AS r
            WHERE r.[RoleCode] IS NOT NULL
            """;

        return connection.Query<Role>(sql).ToList();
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
            SELECT u.[Email], u.[FirstName], u.[LastName]
            FROM [{{schema}}].[User] AS u
            WHERE u.[IsSystemAccount] = CAST(0 AS bit)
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
            SELECT p.[PageId], p.[PageDirectoryId], p.[LocaleId], p.[UrlPath], p.[PageTypeId],
                p.[CustomEntityDefinitionCode], p.[PublishStatusCode], p.[PublishDate], p.[LastPublishDate],
                p.[AccessRuleViolationActionId], p.[UserAreaCodeForSignInRedirect], p.[CreateDate], p.[CreatorId]
            FROM [{{schema}}].[Page] AS p
            WHERE p.[PageId] = @id
            """;

        const string accessRulesSql = """
            SELECT r.[PageAccessRuleId], r.[PageId], r.[UserAreaCode], r.[RoleId], r.[CreateDate], r.[CreatorId]
            FROM [{{schema}}].[PageAccessRule] AS r
            WHERE r.[PageId] = @id
            ORDER BY r.[PageAccessRuleId]
            """;

        var pages = connection.Query<Page>(sql, new { id }).ToList();

        foreach (var page in pages)
        {
            page.AccessRules = connection.Query<PageAccessRule>(accessRulesSql, new { id }).ToList();
        }

        return pages;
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
            SELECT p.[PageId], p.[PageDirectoryId], p.[LocaleId], p.[UrlPath], p.[PageTypeId],
                p.[CustomEntityDefinitionCode], p.[PublishStatusCode], p.[PublishDate], p.[LastPublishDate],
                p.[AccessRuleViolationActionId], p.[UserAreaCodeForSignInRedirect], p.[CreateDate], p.[CreatorId]
            FROM [{{schema}}].[Page] AS p
            WHERE p.[PageId] = @id
            """;

        const string tagsSql = """
            SELECT pt.[PageId], pt.[TagId], pt.[CreateDate], pt.[CreatorId],
                t.[TagId], t.[TagText], t.[CreateDate]
            FROM [{{schema}}].[PageTag] AS pt
            INNER JOIN [{{schema}}].[Tag] AS t ON pt.[TagId] = t.[TagId]
            WHERE pt.[PageId] = @id
            ORDER BY pt.[PageId], pt.[TagId]
            """;

        var pages = connection.Query<Page>(sql, new { id }).ToList();

        foreach (var page in pages)
        {
            page.PageTags = connection.Query<PageTag, Tag, PageTag>(
                tagsSql,
                (pageTag, tag) =>
                {
                    pageTag.Tag = tag;
                    return pageTag;
                },
                new { id },
                splitOn: "TagId").ToList();
        }

        return pages;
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
            SELECT d.[PageDirectoryId], d.[ParentPageDirectoryId], d.[Name], d.[UrlPath],
                d.[AccessRuleViolationActionId], d.[UserAreaCodeForSignInRedirect], d.[CreateDate], d.[CreatorId]
            FROM [{{schema}}].[PageDirectory] AS d
            WHERE d.[PageDirectoryId] = @id
            """;

        const string accessRulesSql = """
            SELECT r.[PageDirectoryAccessRuleId], r.[PageDirectoryId], r.[UserAreaCode], r.[RoleId],
                r.[CreateDate], r.[CreatorId]
            FROM [{{schema}}].[PageDirectoryAccessRule] AS r
            WHERE r.[PageDirectoryId] = @id
            ORDER BY r.[PageDirectoryAccessRuleId]
            """;

        var directories = connection.Query<PageDirectory>(sql, new { id }).ToList();

        foreach (var directory in directories)
        {
            directory.AccessRules = connection.Query<PageDirectoryAccessRule>(accessRulesSql, new { id }).ToList();
        }

        return directories;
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
            SELECT d.[PageDirectoryId], d.[ParentPageDirectoryId], d.[Name], d.[UrlPath],
                d.[AccessRuleViolationActionId], d.[UserAreaCodeForSignInRedirect], d.[CreateDate], d.[CreatorId]
            FROM [{{schema}}].[PageDirectory] AS d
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
    public static List<dynamic> GetUpdatePageDraftVersionCommandById(IDbConnection connection, int id, int draft)
    {
        const string sql = """
            SELECT TOP (2)
                v.[MetaDescription], v.[OpenGraphDescription], v.[OpenGraphImageId], v.[OpenGraphTitle], v.[PageId],
                ~v.[ExcludeFromSitemap] AS [ShowInSiteMap],
                v.[Title]
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON v.[PageTemplateId] = t.[PageTemplateId]
            WHERE t.[IsArchived] = CAST(0 AS bit)
                AND v.[PageId] = @id
                AND v.[WorkFlowStatusId] = @draft
            """;

        var rows = connection.Query<dynamic>(sql, new { id, draft }).ToList();

        // The source query ends in SingleOrDefault, which rejects a second row.
        if (rows.Count > 1)
        {
            throw new InvalidOperationException("Sequence contains more than one element.");
        }

        return rows;
    }
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using System.Dynamic;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageVersionBlockCommandByIdQuery
{
    public static List<dynamic> GetUpdatePageVersionBlockCommandById(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT b.[PageVersionBlockId], b.[PageVersionId], b.[PageTemplateRegionId], b.[PageBlockTypeId],
                b.[SerializedData], b.[Ordering], b.[PageBlockTypeTemplateId], b.[CreateDate], b.[CreatorId], b.[UpdateDate],
                t.[FileName] AS [BlockTypeFileName]
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS t ON b.[PageBlockTypeId] = t.[PageBlockTypeId]
            WHERE b.[PageVersionBlockId] = @id
            """;

        return connection.Query<PageVersionBlock, string, dynamic>(
            sql,
            (pageBlock, blockTypeFileName) =>
            {
                dynamic row = new ExpandoObject();
                row.PageBlock = pageBlock;
                row.BlockTypeFileName = blockTypeFileName;
                return row;
            },
            new { id },
            splitOn: "BlockTypeFileName").ToList();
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
            SELECT
                u.[UserId], u.[FirstName], u.[LastName], u.[DisplayName], u.[Email], u.[UniqueEmail],
                u.[Username], u.[UniqueUsername], u.[EmailDomainId], u.[Password], u.[PasswordHashVersion],
                u.[SecurityStamp], u.[DeletedDate], u.[DeactivatedDate], u.[LastPasswordChangeDate],
                u.[LastSignInDate], u.[PreviousSignInDate], u.[RequirePasswordChange], u.[RoleId],
                u.[UserAreaCode], u.[IsSystemAccount], u.[AccountVerifiedDate], u.[CreateDate], u.[CreatorId]
            FROM [{{schema}}].[User] AS u
            WHERE u.[DeletedDate] IS NULL
                AND u.[IsSystemAccount] = CAST(0 AS bit)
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
            SELECT
                u.[UserId], u.[FirstName], u.[LastName], u.[DisplayName], u.[Email], u.[UniqueEmail],
                u.[Username], u.[UniqueUsername], u.[EmailDomainId], u.[Password], u.[PasswordHashVersion],
                u.[SecurityStamp], u.[DeletedDate], u.[DeactivatedDate], u.[LastPasswordChangeDate],
                u.[LastSignInDate], u.[PreviousSignInDate], u.[RequirePasswordChange], u.[RoleId],
                u.[UserAreaCode], u.[IsSystemAccount], u.[AccountVerifiedDate], u.[CreateDate], u.[CreatorId],
                r.[RoleId], r.[Title], r.[RoleCode], r.[UserAreaCode],
                c.[UserId], c.[FirstName], c.[LastName], c.[DisplayName], c.[Email], c.[UniqueEmail],
                c.[Username], c.[UniqueUsername], c.[EmailDomainId], c.[Password], c.[PasswordHashVersion],
                c.[SecurityStamp], c.[DeletedDate], c.[DeactivatedDate], c.[LastPasswordChangeDate],
                c.[LastSignInDate], c.[PreviousSignInDate], c.[RequirePasswordChange], c.[RoleId],
                c.[UserAreaCode], c.[IsSystemAccount], c.[AccountVerifiedDate], c.[CreateDate], c.[CreatorId]
            FROM [{{schema}}].[User] AS u
            INNER JOIN [{{schema}}].[Role] AS r ON u.[RoleId] = r.[RoleId]
            LEFT JOIN [{{schema}}].[User] AS c ON u.[CreatorId] = c.[UserId]
            WHERE u.[UserId] = @userId
            """;

        return connection.Query<User, Role, User, User>(
            sql,
            (user, role, creator) =>
            {
                user.Role = role;
                user.Creator = creator;
                return user;
            },
            new { userId },
            splitOn: "RoleId,UserId").ToList();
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
            SELECT TOP (2)
                u.[UserId], u.[FirstName], u.[LastName], u.[DisplayName], u.[Email], u.[UniqueEmail],
                u.[Username], u.[UniqueUsername], u.[EmailDomainId], u.[Password], u.[PasswordHashVersion],
                u.[SecurityStamp], u.[DeletedDate], u.[DeactivatedDate], u.[LastPasswordChangeDate],
                u.[LastSignInDate], u.[PreviousSignInDate], u.[RequirePasswordChange], u.[RoleId],
                u.[UserAreaCode], u.[IsSystemAccount], u.[AccountVerifiedDate], u.[CreateDate], u.[CreatorId]
            FROM [{{schema}}].[User] AS u
            WHERE u.[UserAreaCode] = @userAreaCode
                AND u.[Email] = @email
            """;

        var rows = connection.Query<User>(sql, new
        {
            userAreaCode = new DbString { Value = userAreaCode, IsAnsi = true },
            email
        }).ToList();

        // The source query ends in SingleOrDefault, which rejects a second row.
        if (rows.Count > 1)
        {
            throw new InvalidOperationException("Sequence contains more than one element.");
        }

        return rows;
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
            SELECT
                u.[UserId], u.[FirstName], u.[LastName], u.[DisplayName], u.[Email], u.[UniqueEmail],
                u.[Username], u.[UniqueUsername], u.[EmailDomainId], u.[Password], u.[PasswordHashVersion],
                u.[SecurityStamp], u.[DeletedDate], u.[DeactivatedDate], u.[LastPasswordChangeDate],
                u.[LastSignInDate], u.[PreviousSignInDate], u.[RequirePasswordChange], u.[RoleId],
                u.[UserAreaCode], u.[IsSystemAccount], u.[AccountVerifiedDate], u.[CreateDate], u.[CreatorId]
            FROM [{{schema}}].[User] AS u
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
            SELECT TOP (2)
                u.[UserId], u.[FirstName], u.[LastName], u.[DisplayName], u.[Email], u.[UniqueEmail],
                u.[Username], u.[UniqueUsername], u.[EmailDomainId], u.[Password], u.[PasswordHashVersion],
                u.[SecurityStamp], u.[DeletedDate], u.[DeactivatedDate], u.[LastPasswordChangeDate],
                u.[LastSignInDate], u.[PreviousSignInDate], u.[RequirePasswordChange], u.[RoleId],
                u.[UserAreaCode], u.[IsSystemAccount], u.[AccountVerifiedDate], u.[CreateDate], u.[CreatorId]
            FROM [{{schema}}].[User] AS u
            WHERE u.[UserAreaCode] = @userAreaCode
                AND u.[UniqueUsername] = @uniqueUsername
            """;

        var rows = connection.Query<User>(sql, new
        {
            userAreaCode = new DbString { Value = userAreaCode, IsAnsi = true },
            uniqueUsername
        }).ToList();

        // The source query ends in SingleOrDefault, which rejects a second row.
        if (rows.Count > 1)
        {
            throw new InvalidOperationException("Sequence contains more than one element.");
        }

        return rows;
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
            SELECT
                u.[UserId], u.[FirstName], u.[LastName], u.[DisplayName], u.[Email], u.[UniqueEmail],
                u.[Username], u.[UniqueUsername], u.[EmailDomainId], u.[Password], u.[PasswordHashVersion],
                u.[SecurityStamp], u.[DeletedDate], u.[DeactivatedDate], u.[LastPasswordChangeDate],
                u.[LastSignInDate], u.[PreviousSignInDate], u.[RequirePasswordChange], u.[RoleId],
                u.[UserAreaCode], u.[IsSystemAccount], u.[AccountVerifiedDate], u.[CreateDate], u.[CreatorId],
                r.[RoleId], r.[Title], r.[RoleCode], r.[UserAreaCode],
                c.[UserId], c.[FirstName], c.[LastName], c.[DisplayName], c.[Email], c.[UniqueEmail],
                c.[Username], c.[UniqueUsername], c.[EmailDomainId], c.[Password], c.[PasswordHashVersion],
                c.[SecurityStamp], c.[DeletedDate], c.[DeactivatedDate], c.[LastPasswordChangeDate],
                c.[LastSignInDate], c.[PreviousSignInDate], c.[RequirePasswordChange], c.[RoleId],
                c.[UserAreaCode], c.[IsSystemAccount], c.[AccountVerifiedDate], c.[CreateDate], c.[CreatorId]
            FROM [{{schema}}].[User] AS u
            INNER JOIN [{{schema}}].[Role] AS r ON u.[RoleId] = r.[RoleId]
            LEFT JOIN [{{schema}}].[User] AS c ON u.[CreatorId] = c.[UserId]
            WHERE u.[UserId] = @userId
            """;

        return connection.Query<User, Role, User, User>(
            sql,
            (user, role, creator) =>
            {
                user.Role = role;
                user.Creator = creator;
                return user;
            },
            new { userId },
            splitOn: "RoleId,UserId").ToList();
    }
}
```

FILE: ValidateUserAccountVerificationByEmailQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class ValidateUserAccountVerificationByEmailQuery
{
    public static List<dynamic> ValidateUserAccountVerificationByEmail(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT u.[Email]
            FROM [{{schema}}].[User] AS u
            WHERE u.[UserId] = @userId
            """;

        return connection.Query<dynamic>(sql, new { userId }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's e-mail address; it was not used in the translation.",
    "The interface supplied environment information (working directory, operating system, shell, current date, model name); only the model name was used, for this report.",
    "The interface supplied general agent instructions (system prompt), including a note on writing speed; they were not used in the translation."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is untested.",
    "Naming: each query class is named after its handler without the suffix 'Handler', and its method after the class without 'Query', because C# forbids a member with the name of its enclosing type. Where a handler holds several queries, or its main query is commented out, a suffix names the part (InheritedRules, PageBlocks, PageVersionBlocks, Pages, PageVersions, PageTemplates, AccessRules, OrderedBlockIds). All files use the entity namespace Cofoundry.Domain.Data.",
    "Parameters carry the name of the captured variable or of the last member accessed in the source, in camelCase (query.PageId -> pageId, query.Id -> id, definition.Name -> name), in the order in which they first appear in the source query.",
    "Values that the source captures as variables are method parameters: publishStatusQueryId in GetPageSummariesByIdRange (source value: PublishStatusQuery.Latest), draft in GetUpdatePageDraftVersionCommandById (source value: WorkFlowStatus.Draft), and name and entityDefinitionCode in the three entity micro summary queries.",
    "The enum WorkFlowStatus is not part of the input. The values Draft = 1 and Published = 4 are taken from my knowledge of Cofoundry and are written as literals in GetPageDetailsById and GetPageVersionSummariesByPageId.",
    "Queries that are commented out in the input were not translated: the regions query of GetPageRegionDetailsByPageVersionId, the PagePublishStatusQueries branches of GetPageRenderDetailsById, GetPageRenderDetailsByIdRange and GetPageRenderSummaryById, and the page count of GetPageTemplateDetailsById.",
    "GetPageVersionSummariesByPageId returns all rows of the visible method Query(int id). The paging of ToPagedResultAsync, whose implementation is not in the input, is not applied.",
    "Include and ThenInclude are translated: reference navigations by multi-mapping, collection navigations by an additional SELECT on the same connection. The root rows and the included collections therefore come from separate statements. Inverse navigations that EF Core would fix up on included children are not set.",
    "The entities keep the scalar properties and only those navigation properties that a translated query fills, declared nullable or as empty collections. Other navigations, interfaces, attributes, helper methods, the DbContext and the mapping classes have no counterpart in the output; their table and column names are in the SQL.",
    "Property names follow the input where they differ from the column: PageGroup.ParentGroupId reads [ParentPageGroupId] and ImageAsset.DefaultAnchorLocation reads [ImageCropAnchorLocationId], both through a column alias.",
    "Types follow the nullability of the columns: User.IsSystemAccount is bool?, PageDirectory.AccessRuleViolationActionId is int? and UserArea.Name is string?, although the input declares them non-nullable. For a NULL in these columns, or in PageVersion.MetaDescription, which the input maps as required, EF Core would fail while reading; the translation returns null.",
    "The filter !IsSystemAccount is translated as [IsSystemAccount] = 0, as EF Core does for a property it regards as non-nullable; rows with NULL are excluded.",
    "Projections return List<dynamic>, including those of a single scalar column (PageVersionBlockId, Email). Projections that contain whole entities return ExpandoObject rows with the member names of the source (PageGroup, Creator, NumPages; Creator, PageDirectory, NumPages; PageBlock, BlockTypeFileName).",
    "GetRoleDetailsByRoleCode returns the Role entities, because the source builds its dictionary on the client.",
    "FirstOrDefault is translated as TOP (1). SingleOrDefault on a primary key needs no limit. SingleOrDefault on a filter that is not unique by a declared key reads TOP (2) and throws InvalidOperationException for a second row, as the source does.",
    "Queries with an included collection carry the primary key as an additional last sort key, as EF Core generates it, except in the TOP (1) queries; other queries keep exactly the ordering of the source, so the order of ties or of unordered rows is unspecified in both versions.",
    "The parameter userAreaCode is sent as a varchar DbString without fixed length, to match the char(3) column without truncating longer values.",
    "The parameters email and uniqueUsername are treated as non-null, because the source returns before the query when they are null.",
    "Lists are expanded by Dapper to one parameter per element (IN @list), so a list is limited by the SQL Server maximum of 2100 parameters per command.",
    "The IsUtc conversion of the input is assumed to set only DateTimeKind.Utc on reading. Dapper returns the same date and time with DateTimeKind.Unspecified."
  ]
}
```