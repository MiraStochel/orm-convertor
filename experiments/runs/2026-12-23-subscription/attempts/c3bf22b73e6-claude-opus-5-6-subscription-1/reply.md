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
    /// Read from the column [ImageCropAnchorLocationId], which the queries alias to this name.
    /// </summary>
    public int? DefaultAnchorLocation { get; set; }

    public string Title { get; set; } = string.Empty;

    public long FileSizeInBytes { get; set; }

    public DateTime FileUpdateDate { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }

    /// <summary>
    /// Filled only by the queries that load it.
    /// </summary>
    public User? Creator { get; set; }

    public DateTime UpdateDate { get; set; }

    public int UpdaterId { get; set; }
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
    /// Filled only by the queries that load it.
    /// </summary>
    public User? Creator { get; set; }

    /// <summary>
    /// Filled only by the queries that load it.
    /// </summary>
    public ICollection<PageTag> PageTags { get; set; } = new List<PageTag>();

    /// <summary>
    /// Filled only by the queries that load it.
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
    /// Filled only by the queries that load it.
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
    /// Filled only by the queries that load it.
    /// </summary>
    public ICollection<PageDirectoryLocale> PageDirectoryLocales { get; set; } = new List<PageDirectoryLocale>();

    /// <summary>
    /// Filled only by the queries that load it.
    /// </summary>
    public ICollection<PageDirectoryAccessRule> AccessRules { get; set; } = new List<PageDirectoryAccessRule>();

    /// <summary>
    /// Filled only by the queries that load it.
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

    /// <summary>
    /// Filled only by the queries that load it.
    /// </summary>
    public PageDirectory? AncestorPageDirectory { get; set; }

    public int DescendantPageDirectoryId { get; set; }

    public int Distance { get; set; }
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
    /// Read from the column [ParentPageGroupId], which the queries alias to this name.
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

    /// <summary>
    /// Filled only by the queries that load it.
    /// </summary>
    public Tag? Tag { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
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
    /// Filled only by the queries that load it.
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

    /// <summary>
    /// Filled only by the queries that load it.
    /// </summary>
    public Page? Page { get; set; }

    public int PageTemplateId { get; set; }

    /// <summary>
    /// Filled only by the queries that load it.
    /// </summary>
    public PageTemplate? PageTemplate { get; set; }

    public int DisplayVersion { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? MetaDescription { get; set; }

    public int WorkFlowStatusId { get; set; }

    public bool ExcludeFromSitemap { get; set; }

    public string? OpenGraphTitle { get; set; }

    public string? OpenGraphDescription { get; set; }

    public int? OpenGraphImageId { get; set; }

    /// <summary>
    /// Filled only by the queries that load it.
    /// </summary>
    public ImageAsset? OpenGraphImageAsset { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }

    /// <summary>
    /// Filled only by the queries that load it.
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

    /// <summary>
    /// Filled only by the queries that load it.
    /// </summary>
    public Role? Role { get; set; }

    public string UserAreaCode { get; set; } = string.Empty;

    public bool? IsSystemAccount { get; set; }

    public DateTime? AccountVerifiedDate { get; set; }

    public DateTime CreateDate { get; set; }

    public int? CreatorId { get; set; }

    /// <summary>
    /// Filled only by the queries that load it.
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

FILE: AuthenticateUserCredentials_GetUserQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class AuthenticateUserCredentials_GetUserQuery
{
    private const string Sql = """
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
            AND u.[UniqueUsername] = @uniqueUsername;
        """;

    public static List<User> AuthenticateUserCredentials_GetUser(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        return connection.Query<User>(
            Sql,
            new
            {
                userAreaCode = new DbString { Value = userAreaCode, IsAnsi = true },
                uniqueUsername
            }).AsList();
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
    private const string Sql = """
        SELECT l.[LocaleId], l.[ParentLocaleId], l.[IETFLanguageTag], l.[LocaleName], l.[IsActive]
        FROM [{{schema}}].[Locale] AS l
        WHERE l.[IsActive] = CAST(1 AS bit)
        ORDER BY l.[LocaleName];
        """;

    public static List<Locale> GetAllActiveLocales(IDbConnection connection)
    {
        return connection.Query<Locale>(Sql).AsList();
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
    private const string Sql = """
        SELECT p.[PageBlockTypeId], p.[Name], p.[Description], p.[FileName], p.[IsArchived], p.[CreateDate], p.[UpdateDate]
        FROM [{{schema}}].[PageBlockType] AS p
        WHERE p.[IsArchived] = CAST(0 AS bit)
        ORDER BY p.[Name], p.[PageBlockTypeId];

        SELECT t.[PageBlockTypeTemplateId], t.[PageBlockTypeId], t.[Name], t.[Description], t.[FileName], t.[CreateDate]
        FROM [{{schema}}].[PageBlockTypeTemplate] AS t
        INNER JOIN [{{schema}}].[PageBlockType] AS p ON t.[PageBlockTypeId] = p.[PageBlockTypeId]
        WHERE p.[IsArchived] = CAST(0 AS bit)
        ORDER BY t.[PageBlockTypeTemplateId];
        """;

    public static List<PageBlockType> GetAllPageBlockTypeSummaries(IDbConnection connection)
    {
        using var grid = connection.QueryMultiple(Sql);

        var blockTypes = grid.Read<PageBlockType>().AsList();
        var templates = grid.Read<PageBlockTypeTemplate>().ToLookup(t => t.PageBlockTypeId);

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
    private const string Sql = """
        SELECT d.[PageDirectoryId], d.[ParentPageDirectoryId], d.[Name], d.[UrlPath], d.[AccessRuleViolationActionId],
            d.[UserAreaCodeForSignInRedirect], d.[CreateDate], d.[CreatorId]
        FROM [{{schema}}].[PageDirectory] AS d
        ORDER BY d.[PageDirectoryId];

        SELECT r.[PageDirectoryAccessRuleId], r.[PageDirectoryId], r.[UserAreaCode], r.[RoleId], r.[CreateDate], r.[CreatorId]
        FROM [{{schema}}].[PageDirectoryAccessRule] AS r
        ORDER BY r.[PageDirectoryAccessRuleId];

        SELECT l.[PageDirectoryLocaleId], l.[PageDirectoryId], l.[LocaleId], l.[UrlPath], l.[CreateDate], l.[CreatorId]
        FROM [{{schema}}].[PageDirectoryLocale] AS l
        ORDER BY l.[PageDirectoryLocaleId];
        """;

    public static List<PageDirectory> GetAllPageDirectoryRoutes(IDbConnection connection)
    {
        using var grid = connection.QueryMultiple(Sql);

        var directories = grid.Read<PageDirectory>().AsList();
        var accessRules = grid.Read<PageDirectoryAccessRule>().ToLookup(r => r.PageDirectoryId);
        var locales = grid.Read<PageDirectoryLocale>().ToLookup(l => l.PageDirectoryId);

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
    private const string Sql = """
        SELECT g.[GroupName] AS [Name], g.[PageGroupId], g.[ParentPageGroupId] AS [ParentGroupId]
        FROM [{{schema}}].[PageGroup] AS g
        ORDER BY g.[GroupName];
        """;

    public static List<dynamic> GetAllPageGroupMicroSummaries(IDbConnection connection)
    {
        return connection.Query(Sql).AsList();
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
    private const string Sql = """
        SELECT
            g.[PageGroupId] AS [PageGroup_PageGroupId],
            g.[GroupName] AS [PageGroup_GroupName],
            g.[ParentPageGroupId] AS [PageGroup_ParentGroupId],
            g.[CreateDate] AS [PageGroup_CreateDate],
            g.[CreatorId] AS [PageGroup_CreatorId],
            c.[UserId] AS [Creator_UserId],
            c.[FirstName] AS [Creator_FirstName],
            c.[LastName] AS [Creator_LastName],
            c.[DisplayName] AS [Creator_DisplayName],
            c.[Email] AS [Creator_Email],
            c.[UniqueEmail] AS [Creator_UniqueEmail],
            c.[Username] AS [Creator_Username],
            c.[UniqueUsername] AS [Creator_UniqueUsername],
            c.[EmailDomainId] AS [Creator_EmailDomainId],
            c.[Password] AS [Creator_Password],
            c.[PasswordHashVersion] AS [Creator_PasswordHashVersion],
            c.[SecurityStamp] AS [Creator_SecurityStamp],
            c.[DeletedDate] AS [Creator_DeletedDate],
            c.[DeactivatedDate] AS [Creator_DeactivatedDate],
            c.[LastPasswordChangeDate] AS [Creator_LastPasswordChangeDate],
            c.[LastSignInDate] AS [Creator_LastSignInDate],
            c.[PreviousSignInDate] AS [Creator_PreviousSignInDate],
            c.[RequirePasswordChange] AS [Creator_RequirePasswordChange],
            c.[RoleId] AS [Creator_RoleId],
            c.[UserAreaCode] AS [Creator_UserAreaCode],
            c.[IsSystemAccount] AS [Creator_IsSystemAccount],
            c.[AccountVerifiedDate] AS [Creator_AccountVerifiedDate],
            c.[CreateDate] AS [Creator_CreateDate],
            c.[CreatorId] AS [Creator_CreatorId],
            (
                SELECT COUNT(*)
                FROM [{{schema}}].[PageGroupItem] AS i
                WHERE i.[PageGroupId] = g.[PageGroupId]
            ) AS [NumPages]
        FROM [{{schema}}].[PageGroup] AS g
        INNER JOIN [{{schema}}].[User] AS c ON g.[CreatorId] = c.[UserId]
        ORDER BY g.[GroupName];
        """;

    public static List<dynamic> GetAllPageGroupSummaries(IDbConnection connection)
    {
        return connection.Query(Sql).AsList();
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
    private const string Sql = """
        SELECT p.[PageTemplateId], p.[PageTypeId], p.[FileName], p.[FullPath], p.[Name], p.[Description],
            p.[CustomEntityDefinitionCode], p.[CustomEntityModelType], p.[IsArchived], p.[CreateDate], p.[UpdateDate]
        FROM [{{schema}}].[PageTemplate] AS p
        WHERE p.[IsArchived] = CAST(0 AS bit)
        ORDER BY p.[FileName];
        """;

    public static List<PageTemplate> GetAllPageTemplateMicroSummaries(IDbConnection connection)
    {
        return connection.Query<PageTemplate>(Sql).AsList();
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
    private const string Sql = """
        SELECT p.[PageId], p.[PageDirectoryId], p.[LocaleId], p.[UrlPath], p.[PageTypeId], p.[CustomEntityDefinitionCode],
            p.[PublishStatusCode], p.[PublishDate], p.[LastPublishDate], p.[AccessRuleViolationActionId],
            p.[UserAreaCodeForSignInRedirect], p.[CreateDate], p.[CreatorId]
        FROM [{{schema}}].[Page] AS p
        WHERE p.[PageId] = @pageId;

        SELECT r.[PageAccessRuleId], r.[PageId], r.[UserAreaCode], r.[RoleId], r.[CreateDate], r.[CreatorId]
        FROM [{{schema}}].[PageAccessRule] AS r
        WHERE r.[PageId] = @pageId
        ORDER BY r.[PageAccessRuleId];
        """;

    public static List<Page> GetPageAccessRuleSetDetailsByPageId(IDbConnection connection, int pageId)
    {
        using var grid = connection.QueryMultiple(Sql, new { pageId });

        var pages = grid.Read<Page>().AsList();
        var accessRules = grid.Read<PageAccessRule>().ToLookup(r => r.PageId);

        foreach (var page in pages)
        {
            page.AccessRules = accessRules[page.PageId].ToList();
        }

        return pages;
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageId_MapInheritedRulesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageId_MapInheritedRulesQuery
{
    private const string Sql = """
        SELECT
            c.[AncestorPageDirectoryId], c.[DescendantPageDirectoryId], c.[Distance],
            d.[PageDirectoryId], d.[ParentPageDirectoryId], d.[Name], d.[UrlPath], d.[AccessRuleViolationActionId],
            d.[UserAreaCodeForSignInRedirect], d.[CreateDate], d.[CreatorId],
            h.[PageDirectoryId], h.[Depth], h.[FullUrlPath]
        FROM [{{schema}}].[PageDirectoryClosure] AS c
        INNER JOIN [{{schema}}].[PageDirectory] AS d ON c.[AncestorPageDirectoryId] = d.[PageDirectoryId]
        LEFT JOIN [{{schema}}].[PageDirectoryPath] AS h ON d.[PageDirectoryId] = h.[PageDirectoryId]
        WHERE c.[DescendantPageDirectoryId] = @pageDirectoryId
            AND EXISTS (
                SELECT 1
                FROM [{{schema}}].[PageDirectoryAccessRule] AS r
                WHERE r.[PageDirectoryId] = c.[AncestorPageDirectoryId]
            )
        ORDER BY c.[Distance] DESC, c.[AncestorPageDirectoryId], c.[DescendantPageDirectoryId];

        SELECT r.[PageDirectoryAccessRuleId], r.[PageDirectoryId], r.[UserAreaCode], r.[RoleId], r.[CreateDate], r.[CreatorId]
        FROM [{{schema}}].[PageDirectoryAccessRule] AS r
        WHERE EXISTS (
            SELECT 1
            FROM [{{schema}}].[PageDirectoryClosure] AS c
            WHERE c.[DescendantPageDirectoryId] = @pageDirectoryId
                AND c.[AncestorPageDirectoryId] = r.[PageDirectoryId]
        )
        ORDER BY r.[PageDirectoryAccessRuleId];
        """;

    public static List<PageDirectoryClosure> GetPageAccessRuleSetDetailsByPageId_MapInheritedRules(IDbConnection connection, int pageDirectoryId)
    {
        using var grid = connection.QueryMultiple(Sql, new { pageDirectoryId });

        var closures = grid.Read<PageDirectoryClosure, PageDirectory, PageDirectoryPath, PageDirectoryClosure>(
            (closure, directory, path) =>
            {
                directory.PageDirectoryPath = path;
                closure.AncestorPageDirectory = directory;
                return closure;
            },
            splitOn: "PageDirectoryId,PageDirectoryId").AsList();
        var accessRules = grid.Read<PageDirectoryAccessRule>().ToLookup(r => r.PageDirectoryId);

        foreach (var closure in closures)
        {
            if (closure.AncestorPageDirectory is { } directory)
            {
                directory.AccessRules = accessRules[directory.PageDirectoryId].ToList();
            }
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
    // WorkFlowStatus.Draft = 1, WorkFlowStatus.Published = 4
    private const string Sql = """
        SELECT TOP (1)
            v.[PageVersionId], v.[PageId], v.[PageTemplateId], v.[DisplayVersion], v.[Title], v.[MetaDescription],
            v.[WorkFlowStatusId], v.[ExcludeFromSitemap], v.[OpenGraphTitle], v.[OpenGraphDescription],
            v.[OpenGraphImageId], v.[CreateDate], v.[CreatorId],

            vc.[UserId], vc.[FirstName], vc.[LastName], vc.[DisplayName], vc.[Email], vc.[UniqueEmail],
            vc.[Username], vc.[UniqueUsername], vc.[EmailDomainId], vc.[Password], vc.[PasswordHashVersion],
            vc.[SecurityStamp], vc.[DeletedDate], vc.[DeactivatedDate], vc.[LastPasswordChangeDate],
            vc.[LastSignInDate], vc.[PreviousSignInDate], vc.[RequirePasswordChange], vc.[RoleId],
            vc.[UserAreaCode], vc.[IsSystemAccount], vc.[AccountVerifiedDate], vc.[CreateDate], vc.[CreatorId],

            t.[PageTemplateId], t.[PageTypeId], t.[FileName], t.[FullPath], t.[Name], t.[Description],
            t.[CustomEntityDefinitionCode], t.[CustomEntityModelType], t.[IsArchived], t.[CreateDate], t.[UpdateDate],

            p.[PageId], p.[PageDirectoryId], p.[LocaleId], p.[UrlPath], p.[PageTypeId], p.[CustomEntityDefinitionCode],
            p.[PublishStatusCode], p.[PublishDate], p.[LastPublishDate], p.[AccessRuleViolationActionId],
            p.[UserAreaCodeForSignInRedirect], p.[CreateDate], p.[CreatorId],

            pc.[UserId], pc.[FirstName], pc.[LastName], pc.[DisplayName], pc.[Email], pc.[UniqueEmail],
            pc.[Username], pc.[UniqueUsername], pc.[EmailDomainId], pc.[Password], pc.[PasswordHashVersion],
            pc.[SecurityStamp], pc.[DeletedDate], pc.[DeactivatedDate], pc.[LastPasswordChangeDate],
            pc.[LastSignInDate], pc.[PreviousSignInDate], pc.[RequirePasswordChange], pc.[RoleId],
            pc.[UserAreaCode], pc.[IsSystemAccount], pc.[AccountVerifiedDate], pc.[CreateDate], pc.[CreatorId],

            i.[ImageAssetId], i.[FileName], i.[FileNameOnDisk], i.[FileExtension], i.[VerificationToken],
            i.[WidthInPixels], i.[HeightInPixels], i.[ImageCropAnchorLocationId] AS [DefaultAnchorLocation], i.[Title],
            i.[FileSizeInBytes], i.[FileUpdateDate], i.[CreateDate], i.[CreatorId], i.[UpdateDate], i.[UpdaterId],

            ic.[UserId], ic.[FirstName], ic.[LastName], ic.[DisplayName], ic.[Email], ic.[UniqueEmail],
            ic.[Username], ic.[UniqueUsername], ic.[EmailDomainId], ic.[Password], ic.[PasswordHashVersion],
            ic.[SecurityStamp], ic.[DeletedDate], ic.[DeactivatedDate], ic.[LastPasswordChangeDate],
            ic.[LastSignInDate], ic.[PreviousSignInDate], ic.[RequirePasswordChange], ic.[RoleId],
            ic.[UserAreaCode], ic.[IsSystemAccount], ic.[AccountVerifiedDate], ic.[CreateDate], ic.[CreatorId]
        FROM [{{schema}}].[PageVersion] AS v
        INNER JOIN [{{schema}}].[PageTemplate] AS t ON v.[PageTemplateId] = t.[PageTemplateId]
        INNER JOIN [{{schema}}].[User] AS vc ON v.[CreatorId] = vc.[UserId]
        INNER JOIN [{{schema}}].[Page] AS p ON v.[PageId] = p.[PageId]
        INNER JOIN [{{schema}}].[User] AS pc ON p.[CreatorId] = pc.[UserId]
        LEFT JOIN [{{schema}}].[ImageAsset] AS i ON v.[OpenGraphImageId] = i.[ImageAssetId]
        LEFT JOIN [{{schema}}].[User] AS ic ON i.[CreatorId] = ic.[UserId]
        WHERE t.[IsArchived] = CAST(0 AS bit)
            AND v.[PageId] = @id
        ORDER BY
            CASE WHEN v.[WorkFlowStatusId] = 1 THEN 1 ELSE 0 END DESC,
            CASE WHEN v.[WorkFlowStatusId] = 4 THEN 1 ELSE 0 END DESC,
            v.[CreateDate] DESC;

        SELECT
            pt.[PageId], pt.[TagId], pt.[CreateDate], pt.[CreatorId],
            g.[TagId], g.[TagText], g.[CreateDate]
        FROM [{{schema}}].[PageTag] AS pt
        INNER JOIN [{{schema}}].[Tag] AS g ON pt.[TagId] = g.[TagId]
        WHERE pt.[PageId] = @id
        ORDER BY pt.[PageId], pt.[TagId];
        """;

    public static List<PageVersion> GetPageDetailsById(IDbConnection connection, int id)
    {
        using var grid = connection.QueryMultiple(Sql, new { id });

        var versions = grid.Read<PageVersion, User, PageTemplate, Page, User, ImageAsset, User, PageVersion>(
            (version, versionCreator, template, page, pageCreator, image, imageCreator) =>
            {
                page.Creator = pageCreator;
                version.Creator = versionCreator;
                version.PageTemplate = template;
                version.Page = page;

                if (image is not null)
                {
                    image.Creator = imageCreator;
                    version.OpenGraphImageAsset = image;
                }

                return version;
            },
            splitOn: "UserId,PageTemplateId,PageId,UserId,ImageAssetId,UserId").AsList();
        var pageTags = grid.Read<PageTag, Tag, PageTag>(
            (pageTag, tag) =>
            {
                pageTag.Tag = tag;
                return pageTag;
            },
            splitOn: "TagId").ToLookup(t => t.PageId);

        foreach (var version in versions)
        {
            if (version.Page is { } page)
            {
                page.PageTags = pageTags[page.PageId].ToList();
            }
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
    private const string Sql = """
        SELECT d.[PageDirectoryId], d.[ParentPageDirectoryId], d.[Name], d.[UrlPath], d.[AccessRuleViolationActionId],
            d.[UserAreaCodeForSignInRedirect], d.[CreateDate], d.[CreatorId]
        FROM [{{schema}}].[PageDirectory] AS d
        WHERE d.[PageDirectoryId] = @pageDirectoryId;

        SELECT r.[PageDirectoryAccessRuleId], r.[PageDirectoryId], r.[UserAreaCode], r.[RoleId], r.[CreateDate], r.[CreatorId]
        FROM [{{schema}}].[PageDirectoryAccessRule] AS r
        WHERE r.[PageDirectoryId] = @pageDirectoryId
        ORDER BY r.[PageDirectoryAccessRuleId];
        """;

    public static List<PageDirectory> GetPageDirectoryAccessDetailsByPageDirectoryId(IDbConnection connection, int pageDirectoryId)
    {
        using var grid = connection.QueryMultiple(Sql, new { pageDirectoryId });

        var directories = grid.Read<PageDirectory>().AsList();
        var accessRules = grid.Read<PageDirectoryAccessRule>().ToLookup(r => r.PageDirectoryId);

        foreach (var directory in directories)
        {
            directory.AccessRules = accessRules[directory.PageDirectoryId].ToList();
        }

        return directories;
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId_MapInheritedRulesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryId_MapInheritedRulesQuery
{
    private const string Sql = """
        SELECT
            c.[AncestorPageDirectoryId], c.[DescendantPageDirectoryId], c.[Distance],
            d.[PageDirectoryId], d.[ParentPageDirectoryId], d.[Name], d.[UrlPath], d.[AccessRuleViolationActionId],
            d.[UserAreaCodeForSignInRedirect], d.[CreateDate], d.[CreatorId],
            h.[PageDirectoryId], h.[Depth], h.[FullUrlPath]
        FROM [{{schema}}].[PageDirectoryClosure] AS c
        INNER JOIN [{{schema}}].[PageDirectory] AS d ON c.[AncestorPageDirectoryId] = d.[PageDirectoryId]
        LEFT JOIN [{{schema}}].[PageDirectoryPath] AS h ON d.[PageDirectoryId] = h.[PageDirectoryId]
        WHERE c.[DescendantPageDirectoryId] = @pageDirectoryId
            AND c.[AncestorPageDirectoryId] <> c.[DescendantPageDirectoryId]
            AND EXISTS (
                SELECT 1
                FROM [{{schema}}].[PageDirectoryAccessRule] AS r
                WHERE r.[PageDirectoryId] = c.[AncestorPageDirectoryId]
            )
        ORDER BY c.[Distance] DESC, c.[AncestorPageDirectoryId], c.[DescendantPageDirectoryId];

        SELECT r.[PageDirectoryAccessRuleId], r.[PageDirectoryId], r.[UserAreaCode], r.[RoleId], r.[CreateDate], r.[CreatorId]
        FROM [{{schema}}].[PageDirectoryAccessRule] AS r
        WHERE EXISTS (
            SELECT 1
            FROM [{{schema}}].[PageDirectoryClosure] AS c
            WHERE c.[DescendantPageDirectoryId] = @pageDirectoryId
                AND c.[AncestorPageDirectoryId] <> c.[DescendantPageDirectoryId]
                AND c.[AncestorPageDirectoryId] = r.[PageDirectoryId]
        )
        ORDER BY r.[PageDirectoryAccessRuleId];
        """;

    public static List<PageDirectoryClosure> GetPageDirectoryAccessDetailsByPageDirectoryId_MapInheritedRules(IDbConnection connection, int pageDirectoryId)
    {
        using var grid = connection.QueryMultiple(Sql, new { pageDirectoryId });

        var closures = grid.Read<PageDirectoryClosure, PageDirectory, PageDirectoryPath, PageDirectoryClosure>(
            (closure, directory, path) =>
            {
                directory.PageDirectoryPath = path;
                closure.AncestorPageDirectory = directory;
                return closure;
            },
            splitOn: "PageDirectoryId,PageDirectoryId").AsList();
        var accessRules = grid.Read<PageDirectoryAccessRule>().ToLookup(r => r.PageDirectoryId);

        foreach (var closure in closures)
        {
            if (closure.AncestorPageDirectory is { } directory)
            {
                directory.AccessRules = accessRules[directory.PageDirectoryId].ToList();
            }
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
    private const string Sql = """
        SELECT
            d.[PageDirectoryId] AS [RootEntityId],
            COALESCE(d.[Name], d.[UrlPath]) AS [RootEntityTitle],
            @definitionName AS [EntityDefinitionName],
            @definitionEntityDefinitionCode AS [EntityDefinitionCode]
        FROM [{{schema}}].[PageDirectory] AS d
        WHERE d.[PageDirectoryId] IN @pageDirectoryIds;
        """;

    public static List<dynamic> GetPageDirectoryEntityMicroSummariesByIdRange(
        IDbConnection connection,
        IEnumerable<int> pageDirectoryIds,
        string definitionName,
        string definitionEntityDefinitionCode)
    {
        return connection.Query(Sql, new { pageDirectoryIds, definitionName, definitionEntityDefinitionCode }).AsList();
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
    private const string Sql = """
        SELECT
            c.[UserId] AS [Creator_UserId],
            c.[FirstName] AS [Creator_FirstName],
            c.[LastName] AS [Creator_LastName],
            c.[DisplayName] AS [Creator_DisplayName],
            c.[Email] AS [Creator_Email],
            c.[UniqueEmail] AS [Creator_UniqueEmail],
            c.[Username] AS [Creator_Username],
            c.[UniqueUsername] AS [Creator_UniqueUsername],
            c.[EmailDomainId] AS [Creator_EmailDomainId],
            c.[Password] AS [Creator_Password],
            c.[PasswordHashVersion] AS [Creator_PasswordHashVersion],
            c.[SecurityStamp] AS [Creator_SecurityStamp],
            c.[DeletedDate] AS [Creator_DeletedDate],
            c.[DeactivatedDate] AS [Creator_DeactivatedDate],
            c.[LastPasswordChangeDate] AS [Creator_LastPasswordChangeDate],
            c.[LastSignInDate] AS [Creator_LastSignInDate],
            c.[PreviousSignInDate] AS [Creator_PreviousSignInDate],
            c.[RequirePasswordChange] AS [Creator_RequirePasswordChange],
            c.[RoleId] AS [Creator_RoleId],
            c.[UserAreaCode] AS [Creator_UserAreaCode],
            c.[IsSystemAccount] AS [Creator_IsSystemAccount],
            c.[AccountVerifiedDate] AS [Creator_AccountVerifiedDate],
            c.[CreateDate] AS [Creator_CreateDate],
            c.[CreatorId] AS [Creator_CreatorId],
            d.[PageDirectoryId] AS [PageDirectory_PageDirectoryId],
            d.[ParentPageDirectoryId] AS [PageDirectory_ParentPageDirectoryId],
            d.[Name] AS [PageDirectory_Name],
            d.[UrlPath] AS [PageDirectory_UrlPath],
            d.[AccessRuleViolationActionId] AS [PageDirectory_AccessRuleViolationActionId],
            d.[UserAreaCodeForSignInRedirect] AS [PageDirectory_UserAreaCodeForSignInRedirect],
            d.[CreateDate] AS [PageDirectory_CreateDate],
            d.[CreatorId] AS [PageDirectory_CreatorId],
            (
                SELECT COUNT(*)
                FROM [{{schema}}].[Page] AS p
                WHERE p.[PageDirectoryId] = d.[PageDirectoryId]
            ) AS [NumPages]
        FROM [{{schema}}].[PageDirectory] AS d
        INNER JOIN [{{schema}}].[User] AS c ON d.[CreatorId] = c.[UserId];
        """;

    public static List<dynamic> GetPageDirectoryTree(IDbConnection connection)
    {
        return connection.Query(Sql).AsList();
    }
}
```

FILE: GetPageRegionDetailsByPageVersionId_GetPageVersionBlocksQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRegionDetailsByPageVersionId_GetPageVersionBlocksQuery
{
    private const string Sql = """
        SELECT b.[PageVersionBlockId], b.[PageVersionId], b.[PageTemplateRegionId], b.[PageBlockTypeId], b.[SerializedData],
            b.[Ordering], b.[PageBlockTypeTemplateId], b.[CreateDate], b.[CreatorId], b.[UpdateDate]
        FROM [{{schema}}].[PageVersionBlock] AS b
        INNER JOIN [{{schema}}].[PageBlockType] AS t ON b.[PageBlockTypeId] = t.[PageBlockTypeId]
        WHERE t.[IsArchived] = CAST(0 AS bit)
            AND b.[PageVersionId] = @pageVersionId;
        """;

    public static List<PageVersionBlock> GetPageRegionDetailsByPageVersionId_GetPageVersionBlocks(IDbConnection connection, int pageVersionId)
    {
        return connection.Query<PageVersionBlock>(Sql, new { pageVersionId }).AsList();
    }
}
```

FILE: GetPageRenderDetailsById_QueryPageQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsById_QueryPageQuery
{
    private const string Sql = """
        SELECT TOP (1)
            v.[PageVersionId], v.[PageId], v.[PageTemplateId], v.[DisplayVersion], v.[Title], v.[MetaDescription],
            v.[WorkFlowStatusId], v.[ExcludeFromSitemap], v.[OpenGraphTitle], v.[OpenGraphDescription],
            v.[OpenGraphImageId], v.[CreateDate], v.[CreatorId],

            p.[PageId], p.[PageDirectoryId], p.[LocaleId], p.[UrlPath], p.[PageTypeId], p.[CustomEntityDefinitionCode],
            p.[PublishStatusCode], p.[PublishDate], p.[LastPublishDate], p.[AccessRuleViolationActionId],
            p.[UserAreaCodeForSignInRedirect], p.[CreateDate], p.[CreatorId],

            i.[ImageAssetId], i.[FileName], i.[FileNameOnDisk], i.[FileExtension], i.[VerificationToken],
            i.[WidthInPixels], i.[HeightInPixels], i.[ImageCropAnchorLocationId] AS [DefaultAnchorLocation], i.[Title],
            i.[FileSizeInBytes], i.[FileUpdateDate], i.[CreateDate], i.[CreatorId], i.[UpdateDate], i.[UpdaterId],

            t.[PageTemplateId], t.[PageTypeId], t.[FileName], t.[FullPath], t.[Name], t.[Description],
            t.[CustomEntityDefinitionCode], t.[CustomEntityModelType], t.[IsArchived], t.[CreateDate], t.[UpdateDate]
        FROM [{{schema}}].[PageVersion] AS v
        INNER JOIN [{{schema}}].[PageTemplate] AS t ON v.[PageTemplateId] = t.[PageTemplateId]
        INNER JOIN [{{schema}}].[Page] AS p ON v.[PageId] = p.[PageId]
        LEFT JOIN [{{schema}}].[ImageAsset] AS i ON v.[OpenGraphImageId] = i.[ImageAssetId]
        WHERE t.[IsArchived] = CAST(0 AS bit)
            AND v.[PageId] = @pageId
            AND v.[PageVersionId] = @pageVersionId;

        SELECT r.[PageTemplateRegionId], r.[PageTemplateId], r.[Name], r.[IsCustomEntityRegion], r.[CreateDate], r.[UpdateDate]
        FROM [{{schema}}].[PageTemplateRegion] AS r
        INNER JOIN [{{schema}}].[PageVersion] AS v ON r.[PageTemplateId] = v.[PageTemplateId]
        WHERE v.[PageId] = @pageId
            AND v.[PageVersionId] = @pageVersionId
        ORDER BY r.[PageTemplateRegionId];
        """;

    public static List<PageVersion> GetPageRenderDetailsById_QueryPage(IDbConnection connection, int pageId, int pageVersionId)
    {
        using var grid = connection.QueryMultiple(Sql, new { pageId, pageVersionId });

        var versions = grid.Read<PageVersion, Page, ImageAsset, PageTemplate, PageVersion>(
            (version, page, image, template) =>
            {
                version.Page = page;
                version.OpenGraphImageAsset = image;
                version.PageTemplate = template;
                return version;
            },
            splitOn: "PageId,ImageAssetId,PageTemplateId").AsList();
        var regions = grid.Read<PageTemplateRegion>().ToLookup(r => r.PageTemplateId);

        foreach (var version in versions)
        {
            if (version.PageTemplate is { } template)
            {
                template.PageTemplateRegions = regions[template.PageTemplateId].ToList();
            }
        }

        return versions;
    }
}
```

FILE: GetPageRenderDetailsById_GetPageBlocksQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsById_GetPageBlocksQuery
{
    private const string Sql = """
        SELECT b.[PageVersionBlockId], b.[PageVersionId], b.[PageTemplateRegionId], b.[PageBlockTypeId], b.[SerializedData],
            b.[Ordering], b.[PageBlockTypeTemplateId], b.[CreateDate], b.[CreatorId], b.[UpdateDate]
        FROM [{{schema}}].[PageVersionBlock] AS b
        INNER JOIN [{{schema}}].[PageBlockType] AS t ON b.[PageBlockTypeId] = t.[PageBlockTypeId]
        WHERE t.[IsArchived] = CAST(0 AS bit)
            AND b.[PageVersionId] = @pageVersionId;
        """;

    public static List<PageVersionBlock> GetPageRenderDetailsById_GetPageBlocks(IDbConnection connection, int pageVersionId)
    {
        return connection.Query<PageVersionBlock>(Sql, new { pageVersionId }).AsList();
    }
}
```

FILE: GetPageRenderDetailsByIdRange_GetPageBlocksQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdRange_GetPageBlocksQuery
{
    private const string Sql = """
        SELECT b.[PageVersionBlockId], b.[PageVersionId], b.[PageTemplateRegionId], b.[PageBlockTypeId], b.[SerializedData],
            b.[Ordering], b.[PageBlockTypeTemplateId], b.[CreateDate], b.[CreatorId], b.[UpdateDate]
        FROM [{{schema}}].[PageVersionBlock] AS b
        INNER JOIN [{{schema}}].[PageBlockType] AS t ON b.[PageBlockTypeId] = t.[PageBlockTypeId]
        WHERE t.[IsArchived] = CAST(0 AS bit)
            AND b.[PageVersionId] IN @versionIds;
        """;

    public static List<PageVersionBlock> GetPageRenderDetailsByIdRange_GetPageBlocks(IDbConnection connection, IEnumerable<int> versionIds)
    {
        return connection.Query<PageVersionBlock>(Sql, new { versionIds }).AsList();
    }
}
```

FILE: GetPageRenderSummaryById_QueryPageQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderSummaryById_QueryPageQuery
{
    private const string Sql = """
        SELECT TOP (1)
            v.[PageVersionId], v.[PageId], v.[PageTemplateId], v.[DisplayVersion], v.[Title], v.[MetaDescription],
            v.[WorkFlowStatusId], v.[ExcludeFromSitemap], v.[OpenGraphTitle], v.[OpenGraphDescription],
            v.[OpenGraphImageId], v.[CreateDate], v.[CreatorId],

            i.[ImageAssetId], i.[FileName], i.[FileNameOnDisk], i.[FileExtension], i.[VerificationToken],
            i.[WidthInPixels], i.[HeightInPixels], i.[ImageCropAnchorLocationId] AS [DefaultAnchorLocation], i.[Title],
            i.[FileSizeInBytes], i.[FileUpdateDate], i.[CreateDate], i.[CreatorId], i.[UpdateDate], i.[UpdaterId]
        FROM [{{schema}}].[PageVersion] AS v
        INNER JOIN [{{schema}}].[PageTemplate] AS t ON v.[PageTemplateId] = t.[PageTemplateId]
        LEFT JOIN [{{schema}}].[ImageAsset] AS i ON v.[OpenGraphImageId] = i.[ImageAssetId]
        WHERE t.[IsArchived] = CAST(0 AS bit)
            AND v.[PageId] = @pageId
            AND v.[PageVersionId] = @pageVersionId;
        """;

    public static List<PageVersion> GetPageRenderSummaryById_QueryPage(IDbConnection connection, int pageId, int pageVersionId)
    {
        return connection.Query<PageVersion, ImageAsset, PageVersion>(
            Sql,
            (version, image) =>
            {
                version.OpenGraphImageAsset = image;
                return version;
            },
            new { pageId, pageVersionId },
            splitOn: "ImageAssetId").AsList();
    }
}
```

FILE: GetPageRouteLookup_GetPagesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookup_GetPagesQuery
{
    private const string Sql = """
        SELECT p.[PageId], p.[PageDirectoryId], p.[LocaleId], p.[UrlPath], p.[PageTypeId], p.[CustomEntityDefinitionCode],
            p.[PublishStatusCode], p.[PublishDate], p.[LastPublishDate], p.[AccessRuleViolationActionId],
            p.[UserAreaCodeForSignInRedirect], p.[CreateDate], p.[CreatorId]
        FROM [{{schema}}].[Page] AS p
        ORDER BY p.[PageId];

        SELECT r.[PageAccessRuleId], r.[PageId], r.[UserAreaCode], r.[RoleId], r.[CreateDate], r.[CreatorId]
        FROM [{{schema}}].[PageAccessRule] AS r
        ORDER BY r.[PageAccessRuleId];
        """;

    public static List<Page> GetPageRouteLookup_GetPages(IDbConnection connection)
    {
        using var grid = connection.QueryMultiple(Sql);

        var pages = grid.Read<Page>().AsList();
        var accessRules = grid.Read<PageAccessRule>().ToLookup(r => r.PageId);

        foreach (var page in pages)
        {
            page.AccessRules = accessRules[page.PageId].ToList();
        }

        return pages;
    }
}
```

FILE: GetPageRouteLookup_GetPageVersionsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookup_GetPageVersionsQuery
{
    private const string Sql = """
        SELECT v.[PageId], v.[PageVersionId], v.[Title], v.[WorkFlowStatusId], v.[CreateDate], v.[ExcludeFromSitemap], v.[PageTemplateId]
        FROM [{{schema}}].[PageVersion] AS v
        INNER JOIN [{{schema}}].[PageTemplate] AS t ON v.[PageTemplateId] = t.[PageTemplateId]
        WHERE t.[IsArchived] = CAST(0 AS bit);
        """;

    public static List<dynamic> GetPageRouteLookup_GetPageVersions(IDbConnection connection)
    {
        return connection.Query(Sql).AsList();
    }
}
```

FILE: GetPageRouteLookup_GetPageTemplatesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookup_GetPageTemplatesQuery
{
    private const string Sql = """
        SELECT
            t.[PageTemplateId],
            CAST(CASE WHEN EXISTS (
                SELECT 1
                FROM [{{schema}}].[PageTemplateRegion] AS r
                WHERE r.[PageTemplateId] = t.[PageTemplateId] AND r.[IsCustomEntityRegion] = CAST(0 AS bit)
            ) THEN 1 ELSE 0 END AS bit) AS [HasPageRegions],
            CAST(CASE WHEN EXISTS (
                SELECT 1
                FROM [{{schema}}].[PageTemplateRegion] AS r
                WHERE r.[PageTemplateId] = t.[PageTemplateId] AND r.[IsCustomEntityRegion] = CAST(1 AS bit)
            ) THEN 1 ELSE 0 END AS bit) AS [HasCustomEntityRegions]
        FROM [{{schema}}].[PageTemplate] AS t
        WHERE t.[IsArchived] = CAST(0 AS bit);
        """;

    public static List<dynamic> GetPageRouteLookup_GetPageTemplates(IDbConnection connection)
    {
        return connection.Query(Sql).AsList();
    }
}
```

FILE: GetPageRouteLookup_GetAccessRulesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookup_GetAccessRulesQuery
{
    private const string Sql = """
        SELECT r.[PageAccessRuleId], r.[PageId], r.[UserAreaCode], r.[RoleId], r.[CreateDate], r.[CreatorId]
        FROM [{{schema}}].[PageAccessRule] AS r
        ORDER BY r.[UserAreaCode], r.[RoleId];
        """;

    public static List<PageAccessRule> GetPageRouteLookup_GetAccessRules(IDbConnection connection)
    {
        return connection.Query<PageAccessRule>(Sql).AsList();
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
    private const string Sql = """
        SELECT
            p.[PageId], p.[PageDirectoryId], p.[LocaleId], p.[UrlPath], p.[PageTypeId], p.[CustomEntityDefinitionCode],
            p.[PublishStatusCode], p.[PublishDate], p.[LastPublishDate], p.[AccessRuleViolationActionId],
            p.[UserAreaCodeForSignInRedirect], p.[CreateDate], p.[CreatorId],

            c.[UserId], c.[FirstName], c.[LastName], c.[DisplayName], c.[Email], c.[UniqueEmail],
            c.[Username], c.[UniqueUsername], c.[EmailDomainId], c.[Password], c.[PasswordHashVersion],
            c.[SecurityStamp], c.[DeletedDate], c.[DeactivatedDate], c.[LastPasswordChangeDate],
            c.[LastSignInDate], c.[PreviousSignInDate], c.[RequirePasswordChange], c.[RoleId],
            c.[UserAreaCode], c.[IsSystemAccount], c.[AccountVerifiedDate], c.[CreateDate], c.[CreatorId]
        FROM [{{schema}}].[PagePublishStatusQuery] AS q
        INNER JOIN [{{schema}}].[PageVersion] AS v ON q.[PageVersionId] = v.[PageVersionId]
        INNER JOIN [{{schema}}].[PageTemplate] AS t ON v.[PageTemplateId] = t.[PageTemplateId]
        INNER JOIN [{{schema}}].[Page] AS p ON q.[PageId] = p.[PageId]
        INNER JOIN [{{schema}}].[User] AS c ON p.[CreatorId] = c.[UserId]
        WHERE q.[PublishStatusQueryId] = @publishStatusQueryId
            AND t.[IsArchived] = CAST(0 AS bit)
            AND q.[PageId] IN @pageIds;
        """;

    public static List<Page> GetPageSummariesByIdRange(IDbConnection connection, short publishStatusQueryId, IEnumerable<int> pageIds)
    {
        return connection.Query<Page, User, Page>(
            Sql,
            (page, creator) =>
            {
                page.Creator = creator;
                return page;
            },
            new { publishStatusQueryId, pageIds },
            splitOn: "UserId").AsList();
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
    private const string Sql = """
        SELECT t.[PageTemplateId], t.[PageTypeId], t.[FileName], t.[FullPath], t.[Name], t.[Description],
            t.[CustomEntityDefinitionCode], t.[CustomEntityModelType], t.[IsArchived], t.[CreateDate], t.[UpdateDate]
        FROM [{{schema}}].[PageTemplate] AS t
        WHERE t.[PageTemplateId] = @pageTemplateId;

        SELECT r.[PageTemplateRegionId], r.[PageTemplateId], r.[Name], r.[IsCustomEntityRegion], r.[CreateDate], r.[UpdateDate]
        FROM [{{schema}}].[PageTemplateRegion] AS r
        WHERE r.[PageTemplateId] = @pageTemplateId
        ORDER BY r.[PageTemplateRegionId];
        """;

    public static List<PageTemplate> GetPageTemplateDetailsById(IDbConnection connection, int pageTemplateId)
    {
        using var grid = connection.QueryMultiple(Sql, new { pageTemplateId });

        var templates = grid.Read<PageTemplate>().AsList();
        var regions = grid.Read<PageTemplateRegion>().ToLookup(r => r.PageTemplateId);

        foreach (var template in templates)
        {
            template.PageTemplateRegions = regions[template.PageTemplateId].ToList();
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
    private const string Sql = """
        SELECT
            b.[PageVersionBlockId] AS [ChildEntityId],
            v.[PageId] AS [RootEntityId],
            v.[Title] AS [RootEntityTitle],
            @definitionEntityDefinitionCode AS [EntityDefinitionCode],
            @definitionName AS [EntityDefinitionName],
            CAST(CASE WHEN NOT EXISTS (
                SELECT 1
                FROM [{{schema}}].[PagePublishStatusQuery] AS q
                WHERE q.[PageVersionId] = v.[PageVersionId]
            ) THEN 1 ELSE 0 END AS bit) AS [IsPreviousVersion]
        FROM [{{schema}}].[PageVersionBlock] AS b
        INNER JOIN [{{schema}}].[PageBlockType] AS t ON b.[PageBlockTypeId] = t.[PageBlockTypeId]
        INNER JOIN [{{schema}}].[PageVersion] AS v ON b.[PageVersionId] = v.[PageVersionId]
        WHERE t.[IsArchived] = CAST(0 AS bit)
            AND b.[PageVersionBlockId] IN @pageVersionBlockIds;
        """;

    public static List<dynamic> GetPageVersionBlockEntityMicroSummariesByIdRange(
        IDbConnection connection,
        IEnumerable<int> pageVersionBlockIds,
        string definitionName,
        string definitionEntityDefinitionCode)
    {
        return connection.Query(Sql, new { pageVersionBlockIds, definitionName, definitionEntityDefinitionCode }).AsList();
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
    private const string Sql = """
        SELECT
            b.[PageVersionBlockId] AS [PageBlock_PageVersionBlockId],
            b.[PageVersionId] AS [PageBlock_PageVersionId],
            b.[PageTemplateRegionId] AS [PageBlock_PageTemplateRegionId],
            b.[PageBlockTypeId] AS [PageBlock_PageBlockTypeId],
            b.[SerializedData] AS [PageBlock_SerializedData],
            b.[Ordering] AS [PageBlock_Ordering],
            b.[PageBlockTypeTemplateId] AS [PageBlock_PageBlockTypeTemplateId],
            b.[CreateDate] AS [PageBlock_CreateDate],
            b.[CreatorId] AS [PageBlock_CreatorId],
            b.[UpdateDate] AS [PageBlock_UpdateDate],
            t.[FileName] AS [BlockTypeFileName]
        FROM [{{schema}}].[PageVersionBlock] AS b
        INNER JOIN [{{schema}}].[PageBlockType] AS t ON b.[PageBlockTypeId] = t.[PageBlockTypeId]
        WHERE t.[IsArchived] = CAST(0 AS bit)
            AND b.[PageVersionBlockId] = @pageVersionBlockId;
        """;

    public static List<dynamic> GetPageVersionBlockRenderDetailsById(IDbConnection connection, int pageVersionBlockId)
    {
        return connection.Query(Sql, new { pageVersionBlockId }).AsList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsById_GetOrderedBlockIdsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsById_GetOrderedBlockIdsQuery
{
    private const string Sql = """
        SELECT b.[PageVersionBlockId]
        FROM [{{schema}}].[PageVersionBlock] AS b
        INNER JOIN [{{schema}}].[PageBlockType] AS t ON b.[PageBlockTypeId] = t.[PageBlockTypeId]
        WHERE t.[IsArchived] = CAST(0 AS bit)
            AND b.[PageVersionId] = @pageVersionId
            AND b.[PageTemplateRegionId] = @pageTemplateRegionId
        ORDER BY b.[Ordering];
        """;

    public static List<dynamic> GetPageVersionBlockRenderDetailsById_GetOrderedBlockIds(IDbConnection connection, int pageVersionId, int pageTemplateRegionId)
    {
        return connection.Query(Sql, new { pageVersionId, pageTemplateRegionId }).AsList();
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
    private const string Sql = """
        SELECT
            v.[PageVersionId] AS [ChildEntityId],
            v.[PageId] AS [RootEntityId],
            v.[Title] AS [RootEntityTitle],
            @definitionEntityDefinitionCode AS [EntityDefinitionCode],
            @definitionName AS [EntityDefinitionName],
            CAST(CASE WHEN NOT EXISTS (
                SELECT 1
                FROM [{{schema}}].[PagePublishStatusQuery] AS q
                WHERE q.[PageVersionId] = v.[PageVersionId]
            ) THEN 1 ELSE 0 END AS bit) AS [IsPreviousVersion]
        FROM [{{schema}}].[PageVersion] AS v
        WHERE v.[PageVersionId] IN @pageVersionIds;
        """;

    public static List<dynamic> GetPageVersionEntityMicroSummariesByIdRange(
        IDbConnection connection,
        IEnumerable<int> pageVersionIds,
        string definitionName,
        string definitionEntityDefinitionCode)
    {
        return connection.Query(Sql, new { pageVersionIds, definitionName, definitionEntityDefinitionCode }).AsList();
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
    // WorkFlowStatus.Draft = 1
    private const string Sql = """
        SELECT
            v.[PageVersionId], v.[PageId], v.[PageTemplateId], v.[DisplayVersion], v.[Title], v.[MetaDescription],
            v.[WorkFlowStatusId], v.[ExcludeFromSitemap], v.[OpenGraphTitle], v.[OpenGraphDescription],
            v.[OpenGraphImageId], v.[CreateDate], v.[CreatorId],

            c.[UserId], c.[FirstName], c.[LastName], c.[DisplayName], c.[Email], c.[UniqueEmail],
            c.[Username], c.[UniqueUsername], c.[EmailDomainId], c.[Password], c.[PasswordHashVersion],
            c.[SecurityStamp], c.[DeletedDate], c.[DeactivatedDate], c.[LastPasswordChangeDate],
            c.[LastSignInDate], c.[PreviousSignInDate], c.[RequirePasswordChange], c.[RoleId],
            c.[UserAreaCode], c.[IsSystemAccount], c.[AccountVerifiedDate], c.[CreateDate], c.[CreatorId],

            t.[PageTemplateId], t.[PageTypeId], t.[FileName], t.[FullPath], t.[Name], t.[Description],
            t.[CustomEntityDefinitionCode], t.[CustomEntityModelType], t.[IsArchived], t.[CreateDate], t.[UpdateDate],

            i.[ImageAssetId], i.[FileName], i.[FileNameOnDisk], i.[FileExtension], i.[VerificationToken],
            i.[WidthInPixels], i.[HeightInPixels], i.[ImageCropAnchorLocationId] AS [DefaultAnchorLocation], i.[Title],
            i.[FileSizeInBytes], i.[FileUpdateDate], i.[CreateDate], i.[CreatorId], i.[UpdateDate], i.[UpdaterId]
        FROM [{{schema}}].[PageVersion] AS v
        INNER JOIN [{{schema}}].[PageTemplate] AS t ON v.[PageTemplateId] = t.[PageTemplateId]
        INNER JOIN [{{schema}}].[User] AS c ON v.[CreatorId] = c.[UserId]
        LEFT JOIN [{{schema}}].[ImageAsset] AS i ON v.[OpenGraphImageId] = i.[ImageAssetId]
        WHERE t.[IsArchived] = CAST(0 AS bit)
            AND v.[PageId] = @id
        ORDER BY
            CASE WHEN v.[WorkFlowStatusId] = 1 THEN 1 ELSE 0 END DESC,
            v.[CreateDate] DESC;
        """;

    public static List<PageVersion> GetPageVersionSummariesByPageId(IDbConnection connection, int id)
    {
        return connection.Query<PageVersion, User, PageTemplate, ImageAsset, PageVersion>(
            Sql,
            (version, creator, template, image) =>
            {
                version.Creator = creator;
                version.PageTemplate = template;
                version.OpenGraphImageAsset = image;
                return version;
            },
            new { id },
            splitOn: "UserId,PageTemplateId,ImageAssetId").AsList();
    }
}
```

FILE: GetRoleDetailsByRoleCode_GetRoleCodesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetRoleDetailsByRoleCode_GetRoleCodesQuery
{
    private const string Sql = """
        SELECT r.[RoleId], r.[Title], r.[RoleCode], r.[UserAreaCode]
        FROM [{{schema}}].[Role] AS r
        WHERE r.[RoleCode] IS NOT NULL;
        """;

    public static List<Role> GetRoleDetailsByRoleCode_GetRoleCodes(IDbConnection connection)
    {
        return connection.Query<Role>(Sql).AsList();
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
    private const string Sql = """
        SELECT u.[Email], u.[FirstName], u.[LastName]
        FROM [{{schema}}].[User] AS u
        WHERE u.[IsSystemAccount] = CAST(0 AS bit)
            AND u.[DeletedDate] IS NULL
            AND u.[DeactivatedDate] IS NULL
            AND u.[UserId] = @userId;
        """;

    public static List<dynamic> GetUpdateCurrentUserCommandById(IDbConnection connection, int userId)
    {
        return connection.Query(Sql, new { userId }).AsList();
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
    private const string Sql = """
        SELECT p.[PageId], p.[PageDirectoryId], p.[LocaleId], p.[UrlPath], p.[PageTypeId], p.[CustomEntityDefinitionCode],
            p.[PublishStatusCode], p.[PublishDate], p.[LastPublishDate], p.[AccessRuleViolationActionId],
            p.[UserAreaCodeForSignInRedirect], p.[CreateDate], p.[CreatorId]
        FROM [{{schema}}].[Page] AS p
        WHERE p.[PageId] = @id;

        SELECT r.[PageAccessRuleId], r.[PageId], r.[UserAreaCode], r.[RoleId], r.[CreateDate], r.[CreatorId]
        FROM [{{schema}}].[PageAccessRule] AS r
        WHERE r.[PageId] = @id
        ORDER BY r.[PageAccessRuleId];
        """;

    public static List<Page> GetUpdatePageAccessRuleSetCommandById(IDbConnection connection, int id)
    {
        using var grid = connection.QueryMultiple(Sql, new { id });

        var pages = grid.Read<Page>().AsList();
        var accessRules = grid.Read<PageAccessRule>().ToLookup(r => r.PageId);

        foreach (var page in pages)
        {
            page.AccessRules = accessRules[page.PageId].ToList();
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
    private const string Sql = """
        SELECT p.[PageId], p.[PageDirectoryId], p.[LocaleId], p.[UrlPath], p.[PageTypeId], p.[CustomEntityDefinitionCode],
            p.[PublishStatusCode], p.[PublishDate], p.[LastPublishDate], p.[AccessRuleViolationActionId],
            p.[UserAreaCodeForSignInRedirect], p.[CreateDate], p.[CreatorId]
        FROM [{{schema}}].[Page] AS p
        WHERE p.[PageId] = @id;

        SELECT
            pt.[PageId], pt.[TagId], pt.[CreateDate], pt.[CreatorId],
            g.[TagId], g.[TagText], g.[CreateDate]
        FROM [{{schema}}].[PageTag] AS pt
        INNER JOIN [{{schema}}].[Tag] AS g ON pt.[TagId] = g.[TagId]
        WHERE pt.[PageId] = @id
        ORDER BY pt.[PageId], pt.[TagId];
        """;

    public static List<Page> GetUpdatePageCommandById(IDbConnection connection, int id)
    {
        using var grid = connection.QueryMultiple(Sql, new { id });

        var pages = grid.Read<Page>().AsList();
        var pageTags = grid.Read<PageTag, Tag, PageTag>(
            (pageTag, tag) =>
            {
                pageTag.Tag = tag;
                return pageTag;
            },
            splitOn: "TagId").ToLookup(t => t.PageId);

        foreach (var page in pages)
        {
            page.PageTags = pageTags[page.PageId].ToList();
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
    private const string Sql = """
        SELECT d.[PageDirectoryId], d.[ParentPageDirectoryId], d.[Name], d.[UrlPath], d.[AccessRuleViolationActionId],
            d.[UserAreaCodeForSignInRedirect], d.[CreateDate], d.[CreatorId]
        FROM [{{schema}}].[PageDirectory] AS d
        WHERE d.[PageDirectoryId] = @id;

        SELECT r.[PageDirectoryAccessRuleId], r.[PageDirectoryId], r.[UserAreaCode], r.[RoleId], r.[CreateDate], r.[CreatorId]
        FROM [{{schema}}].[PageDirectoryAccessRule] AS r
        WHERE r.[PageDirectoryId] = @id
        ORDER BY r.[PageDirectoryAccessRuleId];
        """;

    public static List<PageDirectory> GetUpdatePageDirectoryAccessRuleSetCommandById(IDbConnection connection, int id)
    {
        using var grid = connection.QueryMultiple(Sql, new { id });

        var directories = grid.Read<PageDirectory>().AsList();
        var accessRules = grid.Read<PageDirectoryAccessRule>().ToLookup(r => r.PageDirectoryId);

        foreach (var directory in directories)
        {
            directory.AccessRules = accessRules[directory.PageDirectoryId].ToList();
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
    private const string Sql = """
        SELECT d.[PageDirectoryId], d.[ParentPageDirectoryId], d.[Name], d.[UrlPath], d.[AccessRuleViolationActionId],
            d.[UserAreaCodeForSignInRedirect], d.[CreateDate], d.[CreatorId]
        FROM [{{schema}}].[PageDirectory] AS d
        WHERE d.[PageDirectoryId] = @id;
        """;

    public static List<PageDirectory> GetUpdatePageDirectoryCommandById(IDbConnection connection, int id)
    {
        return connection.Query<PageDirectory>(Sql, new { id }).AsList();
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
    private const string Sql = """
        SELECT TOP (2)
            v.[MetaDescription],
            v.[OpenGraphDescription],
            v.[OpenGraphImageId],
            v.[OpenGraphTitle],
            v.[PageId],
            ~v.[ExcludeFromSitemap] AS [ShowInSiteMap],
            v.[Title]
        FROM [{{schema}}].[PageVersion] AS v
        INNER JOIN [{{schema}}].[PageTemplate] AS t ON v.[PageTemplateId] = t.[PageTemplateId]
        WHERE t.[IsArchived] = CAST(0 AS bit)
            AND v.[PageId] = @id
            AND v.[WorkFlowStatusId] = @draft;
        """;

    public static List<dynamic> GetUpdatePageDraftVersionCommandById(IDbConnection connection, int id, int draft)
    {
        return connection.Query(Sql, new { id, draft }).AsList();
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
    private const string Sql = """
        SELECT
            b.[PageVersionBlockId] AS [PageBlock_PageVersionBlockId],
            b.[PageVersionId] AS [PageBlock_PageVersionId],
            b.[PageTemplateRegionId] AS [PageBlock_PageTemplateRegionId],
            b.[PageBlockTypeId] AS [PageBlock_PageBlockTypeId],
            b.[SerializedData] AS [PageBlock_SerializedData],
            b.[Ordering] AS [PageBlock_Ordering],
            b.[PageBlockTypeTemplateId] AS [PageBlock_PageBlockTypeTemplateId],
            b.[CreateDate] AS [PageBlock_CreateDate],
            b.[CreatorId] AS [PageBlock_CreatorId],
            b.[UpdateDate] AS [PageBlock_UpdateDate],
            t.[FileName] AS [BlockTypeFileName]
        FROM [{{schema}}].[PageVersionBlock] AS b
        INNER JOIN [{{schema}}].[PageBlockType] AS t ON b.[PageBlockTypeId] = t.[PageBlockTypeId]
        WHERE b.[PageVersionBlockId] = @id;
        """;

    public static List<dynamic> GetUpdatePageVersionBlockCommandById(IDbConnection connection, int id)
    {
        return connection.Query(Sql, new { id }).AsList();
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
    private const string Sql = """
        SELECT
            u.[UserId], u.[FirstName], u.[LastName], u.[DisplayName], u.[Email], u.[UniqueEmail],
            u.[Username], u.[UniqueUsername], u.[EmailDomainId], u.[Password], u.[PasswordHashVersion],
            u.[SecurityStamp], u.[DeletedDate], u.[DeactivatedDate], u.[LastPasswordChangeDate],
            u.[LastSignInDate], u.[PreviousSignInDate], u.[RequirePasswordChange], u.[RoleId],
            u.[UserAreaCode], u.[IsSystemAccount], u.[AccountVerifiedDate], u.[CreateDate], u.[CreatorId]
        FROM [{{schema}}].[User] AS u
        WHERE u.[DeletedDate] IS NULL
            AND u.[IsSystemAccount] = CAST(0 AS bit)
            AND u.[UserId] = @id;
        """;

    public static List<User> GetUpdateUserCommandById(IDbConnection connection, int id)
    {
        return connection.Query<User>(Sql, new { id }).AsList();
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
    private const string Sql = """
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
        WHERE u.[UserId] = @userId;
        """;

    public static List<User> GetUserDetailsById(IDbConnection connection, int userId)
    {
        return connection.Query<User, Role, User, User>(
            Sql,
            (user, role, creator) =>
            {
                user.Role = role;
                user.Creator = creator;
                return user;
            },
            new { userId },
            splitOn: "RoleId,UserId").AsList();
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
    private const string Sql = """
        SELECT TOP (2)
            u.[UserId], u.[FirstName], u.[LastName], u.[DisplayName], u.[Email], u.[UniqueEmail],
            u.[Username], u.[UniqueUsername], u.[EmailDomainId], u.[Password], u.[PasswordHashVersion],
            u.[SecurityStamp], u.[DeletedDate], u.[DeactivatedDate], u.[LastPasswordChangeDate],
            u.[LastSignInDate], u.[PreviousSignInDate], u.[RequirePasswordChange], u.[RoleId],
            u.[UserAreaCode], u.[IsSystemAccount], u.[AccountVerifiedDate], u.[CreateDate], u.[CreatorId]
        FROM [{{schema}}].[User] AS u
        WHERE u.[UserAreaCode] = @userAreaCode
            AND u.[Email] = @email;
        """;

    public static List<User> GetUserMicroSummaryByEmail(IDbConnection connection, string userAreaCode, string email)
    {
        return connection.Query<User>(
            Sql,
            new
            {
                userAreaCode = new DbString { Value = userAreaCode, IsAnsi = true },
                email
            }).AsList();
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
    private const string Sql = """
        SELECT
            u.[UserId], u.[FirstName], u.[LastName], u.[DisplayName], u.[Email], u.[UniqueEmail],
            u.[Username], u.[UniqueUsername], u.[EmailDomainId], u.[Password], u.[PasswordHashVersion],
            u.[SecurityStamp], u.[DeletedDate], u.[DeactivatedDate], u.[LastPasswordChangeDate],
            u.[LastSignInDate], u.[PreviousSignInDate], u.[RequirePasswordChange], u.[RoleId],
            u.[UserAreaCode], u.[IsSystemAccount], u.[AccountVerifiedDate], u.[CreateDate], u.[CreatorId]
        FROM [{{schema}}].[User] AS u
        WHERE u.[UserId] = @userId;
        """;

    public static List<User> GetUserMicroSummaryById(IDbConnection connection, int userId)
    {
        return connection.Query<User>(Sql, new { userId }).AsList();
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
    private const string Sql = """
        SELECT TOP (2)
            u.[UserId], u.[FirstName], u.[LastName], u.[DisplayName], u.[Email], u.[UniqueEmail],
            u.[Username], u.[UniqueUsername], u.[EmailDomainId], u.[Password], u.[PasswordHashVersion],
            u.[SecurityStamp], u.[DeletedDate], u.[DeactivatedDate], u.[LastPasswordChangeDate],
            u.[LastSignInDate], u.[PreviousSignInDate], u.[RequirePasswordChange], u.[RoleId],
            u.[UserAreaCode], u.[IsSystemAccount], u.[AccountVerifiedDate], u.[CreateDate], u.[CreatorId]
        FROM [{{schema}}].[User] AS u
        WHERE u.[UserAreaCode] = @userAreaCode
            AND u.[UniqueUsername] = @uniqueUsername;
        """;

    public static List<User> GetUserMicroSummaryByUsername(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        return connection.Query<User>(
            Sql,
            new
            {
                userAreaCode = new DbString { Value = userAreaCode, IsAnsi = true },
                uniqueUsername
            }).AsList();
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
    private const string Sql = """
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
        WHERE u.[UserId] = @userId;
        """;

    public static List<User> GetUserSummaryById(IDbConnection connection, int userId)
    {
        return connection.Query<User, Role, User, User>(
            Sql,
            (user, role, creator) =>
            {
                user.Role = role;
                user.Creator = creator;
                return user;
            },
            new { userId },
            splitOn: "RoleId,UserId").AsList();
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
    private const string Sql = """
        SELECT u.[Email]
        FROM [{{schema}}].[User] AS u
        WHERE u.[UserId] = @userId;
        """;

    public static List<dynamic> ValidateUserAccountVerificationByEmail(IDbConnection connection, int userId)
    {
        return connection.Query(Sql, new { userId }).AsList();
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
    "The interface supplied a system prompt with agent instructions, a note on writing speed and environment details (working directory, operating system, shell, current date). None of it was used for the translation, except the model name given in this report.",
    "The interface supplied the user's account e-mail address as context. It was not used."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation was checked by reading only.",
    "Naming: each query is named after its handler without the suffix QueryHandler. Where a query is only one part of a handler, the name of the private source method is appended after an underscore (e.g. GetPageRouteLookup_GetPages). The static class has the same name plus the suffix Query. All files use the namespace Cofoundry.Domain.Data.",
    "LINQ that exists in the input only as comments was not translated. No live query replaces it in these places: GetRegionsAsync in GetPageRegionDetailsByPageVersionIdQueryHandler; the PagePublishStatusQueries branch in GetPageRenderDetailsByIdQueryHandler, GetPageRenderDetailsByIdRangeQueryHandler and GetPageRenderSummaryByIdQueryHandler; the page count in GetPageTemplateDetailsByIdQueryHandler. The helper FilterByStatus used by some of them is not in the input.",
    "Only the data access is translated. Handler logic (caching, permission checks, mapping, dictionary building, exceptions) is left out, and the methods are synchronous as the required signature asks.",
    "Parameters are the values the source query captures, under the source name in camel case: query.PageId becomes pageId, query.Id becomes id, and the locals draft, publishStatusQueryId, userId, pageVersionId, versionIds, email and uniqueUsername keep their names. Values that the handler normalises first (email, uniqueUsername) are expected already normalised.",
    "publishStatusQueryId ((short)PublishStatusQuery.Latest) and draft ((int)WorkFlowStatus.Draft) are captured locals in the source and therefore method parameters; the caller passes the enum values.",
    "definition.Name and definition.EntityDefinitionCode come from application code that is not in the input, so the three entity micro summary queries take them as the parameters definitionName and definitionEntityDefinitionCode.",
    "WorkFlowStatus is not in the input. The inline enum constants in the ORDER BY of GetPageDetailsById and GetPageVersionSummariesByPageId are written as Draft = 1 and Published = 4, from general knowledge of Cofoundry.",
    "ToPagedResultAsync and its paging properties are not in the input. GetPageVersionSummariesByPageId therefore returns all rows of Query(int id) in the source order, without paging and without the total count.",
    "Includes are honoured: entity classes keep the navigation properties that at least one translated query loads, declared nullable or as empty collections, and the queries fill them. All other navigation properties are dropped. Inverse navigations (e.g. PageAccessRule.Page) are not set.",
    "The included collections are read by further SELECT statements in the same batch through QueryMultiple instead of one joined statement. Under READ COMMITTED a concurrent write between the statements could be visible, which a single EF Core statement would mostly avoid.",
    "In GetPageSummariesByIdRange the Include of Page.Creator is assumed to survive the final Select(p => p.Page), so Creator is loaded.",
    "Projections return List<dynamic> with flat rows. Where a projection contains a whole entity, its columns are prefixed with the projected member name and an underscore (PageGroup_, Creator_, PageDirectory_, PageBlock_), because the column names would otherwise collide. Projections of a single scalar (GetOrderedBlockIds, ValidateUserAccountVerificationByEmail) also return List<dynamic>, with one column.",
    "ImageAsset.DefaultAnchorLocation and PageGroup.ParentGroupId keep their source names; the SQL aliases the columns ImageCropAnchorLocationId and ParentPageGroupId to them.",
    "Property types follow the nullability of the columns where the input differs: User.IsSystemAccount is bool?, PageDirectory.AccessRuleViolationActionId is int?, UserArea.Name is string?. EF Core would throw when it reads NULL into the non-nullable source properties; the translation returns NULL.",
    "The source filter !IsSystemAccount is translated to IsSystemAccount = 0, as EF Core does for a required property, so rows with NULL in that column are not returned.",
    "The helpers IsUtc, CreateAuditableMappingHelper and UpdateAuditableMappingHelper are not in the input. They are assumed to affect only DateTime.Kind and the creator and updater relationships. Dapper returns the same date values with DateTimeKind.Unspecified.",
    "FirstOrDefault is written as TOP (1). SingleOrDefault on a filter that is not a primary key is written as TOP (2): the method returns both rows where EF Core would throw for more than one. For primary key filters no TOP is needed.",
    "Rows with equal sort keys come back in no guaranteed order, as in the source. Key columns were added to the ORDER BY only where EF Core orders by them itself for collection includes, and included collections are ordered by their own key.",
    "User area codes are sent as ANSI strings (DbString with IsAnsi) to match the char(3) column; all other strings are sent as nvarchar.",
    "Id lists use the list expansion of Dapper (IN @ids). An empty list returns no rows; a list is limited by the SQL Server maximum of 2100 parameters per command.",
    "The methods of the entity classes (GetId, IsEnabled, CanSignIn, GetUniqueCode, IsAnonymousRole and others), their interfaces and their Obsolete attributes are omitted, because plain classes are asked for and some of them depend on types outside the input. DbContext and the mapping classes have no counterpart in Dapper; their table and column mapping is contained in the SQL."
  ]
}
```