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

    public int WidthInPixels { get; set; }

    public int HeightInPixels { get; set; }

    public string FileExtension { get; set; } = string.Empty;

    public long FileSizeInBytes { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }

    public DateTime UpdateDate { get; set; }

    public int? ImageCropAnchorLocationId { get; set; }

    public int UpdaterId { get; set; }

    public string Title { get; set; } = string.Empty;

    public DateTime FileUpdateDate { get; set; }

    public string FileNameOnDisk { get; set; } = string.Empty;

    public string VerificationToken { get; set; } = string.Empty;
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

    public int CreatorId { get; set; }

    public DateTime CreateDate { get; set; }

    public int Ordering { get; set; }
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

FILE: PageBlockType.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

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

FILE: PageBlockTypeTemplate.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageBlockTypeTemplate
{
    public int PageBlockTypeTemplateId { get; set; }

    public int PageBlockTypeId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string FileName { get; set; } = string.Empty;

    public DateTime CreateDate { get; set; }

    public string? Description { get; set; }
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

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }

    public int? AccessRuleViolationActionId { get; set; }

    public string? UserAreaCodeForSignInRedirect { get; set; }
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

    public int CreatorId { get; set; }

    public DateTime CreateDate { get; set; }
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

    public string FullUrlPath { get; set; } = string.Empty;

    public int Depth { get; set; }
}
```

FILE: PageGroup.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageGroup
{
    public int PageGroupId { get; set; }

    public string GroupName { get; set; } = string.Empty;

    public int? ParentPageGroupId { get; set; }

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

    public int CreatorId { get; set; }

    public DateTime CreateDate { get; set; }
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

FILE: PageVersion.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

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
namespace Cofoundry.Domain.Data;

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

FILE: UserArea.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class UserArea
{
    public string UserAreaCode { get; set; } = string.Empty;

    public string? Name { get; set; }
}
```

FILE: AuthenticateUserCredentialsQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class AuthenticateUserCredentialsQueryHandler
{
    public static List<User> GetUserAsync(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        const string sql = """
            SELECT TOP (1) *
            FROM [{{schema}}].[User]
            WHERE [UserAreaCode] = @userAreaCode
              AND [IsSystemAccount] = 0
              AND [DeletedDate] IS NULL
              AND [DeactivatedDate] IS NULL
              AND [UniqueUsername] = @uniqueUsername;
            """;

        return connection.Query<User>(sql, new { userAreaCode, uniqueUsername }).ToList();
    }
}
```

FILE: GetAllActiveLocalesQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllActiveLocalesQueryHandler
{
    public static List<Locale> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[Locale]
            WHERE [IsActive] = 1
            ORDER BY [LocaleName];
            """;

        return connection.Query<Locale>(sql).ToList();
    }
}
```

FILE: GetAllPageBlockTypeSummariesQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllPageBlockTypeSummariesQueryHandler
{
    public static List<PageBlockType> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageBlockType]
            WHERE [IsArchived] = 0
            ORDER BY [Name];
            """;

        return connection.Query<PageBlockType>(sql).ToList();
    }
}
```

FILE: GetAllPageBlockTypeSummariesQueryHandler.Templates.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllPageBlockTypeSummariesQueryHandlerTemplates
{
    public static List<PageBlockTypeTemplate> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT t.*
            FROM [{{schema}}].[PageBlockTypeTemplate] AS t
            WHERE t.[PageBlockTypeId] IN (
                SELECT b.[PageBlockTypeId]
                FROM [{{schema}}].[PageBlockType] AS b
                WHERE b.[IsArchived] = 0);
            """;

        return connection.Query<PageBlockTypeTemplate>(sql).ToList();
    }
}
```

FILE: GetAllPageDirectoryRoutesQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllPageDirectoryRoutesQueryHandler
{
    public static List<PageDirectory> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageDirectory];
            """;

        return connection.Query<PageDirectory>(sql).ToList();
    }
}
```

FILE: GetAllPageDirectoryRoutesQueryHandler.AccessRules.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllPageDirectoryRoutesQueryHandlerAccessRules
{
    public static List<PageDirectoryAccessRule> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageDirectoryAccessRule];
            """;

        return connection.Query<PageDirectoryAccessRule>(sql).ToList();
    }
}
```

FILE: GetAllPageDirectoryRoutesQueryHandler.Locales.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllPageDirectoryRoutesQueryHandlerLocales
{
    public static List<PageDirectoryLocale> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageDirectoryLocale];
            """;

        return connection.Query<PageDirectoryLocale>(sql).ToList();
    }
}
```

FILE: GetAllPageGroupMicroSummariesQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupMicroSummariesQueryHandler
{
    public static List<dynamic> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT g.[GroupName] AS [Name],
                   g.[PageGroupId],
                   g.[ParentPageGroupId] AS [ParentGroupId]
            FROM [{{schema}}].[PageGroup] AS g
            ORDER BY g.[GroupName];
            """;

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetAllPageGroupSummariesQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupSummariesQueryHandler
{
    public static List<dynamic> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT g.[PageGroupId],
                   g.[GroupName],
                   g.[ParentPageGroupId],
                   g.[CreateDate],
                   g.[CreatorId],
                   c.[UserId] AS [CreatorUserId],
                   c.[FirstName] AS [CreatorFirstName],
                   c.[LastName] AS [CreatorLastName],
                   c.[Username] AS [CreatorUsername],
                   c.[DisplayName] AS [CreatorDisplayName],
                   (SELECT COUNT(*)
                    FROM [{{schema}}].[PageGroupItem] AS i
                    WHERE i.[PageGroupId] = g.[PageGroupId]) AS [NumPages]
            FROM [{{schema}}].[PageGroup] AS g
            INNER JOIN [{{schema}}].[User] AS c ON c.[UserId] = g.[CreatorId]
            ORDER BY g.[GroupName];
            """;

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetAllPageTemplateMicroSummariesQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllPageTemplateMicroSummariesQueryHandler
{
    public static List<PageTemplate> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageTemplate]
            WHERE [IsArchived] = 0
            ORDER BY [FileName];
            """;

        return connection.Query<PageTemplate>(sql).ToList();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdQueryHandler
{
    public static List<Page> GetPage(IDbConnection connection, int pageId)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[Page]
            WHERE [PageId] = @pageId;
            """;

        return connection.Query<Page>(sql, new { pageId }).ToList();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler.AccessRules.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdQueryHandlerAccessRules
{
    public static List<PageAccessRule> GetAccessRules(IDbConnection connection, int pageId)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageAccessRule]
            WHERE [PageId] = @pageId;
            """;

        return connection.Query<PageAccessRule>(sql, new { pageId }).ToList();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler.InheritedDirectories.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdQueryHandlerInheritedDirectories
{
    public static List<dynamic> GetInheritedDirectories(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT c.[AncestorPageDirectoryId],
                   c.[DescendantPageDirectoryId],
                   c.[Distance],
                   d.*,
                   p.[FullUrlPath],
                   p.[Depth]
            FROM [{{schema}}].[PageDirectoryClosure] AS c
            INNER JOIN [{{schema}}].[PageDirectory] AS d ON d.[PageDirectoryId] = c.[AncestorPageDirectoryId]
            LEFT JOIN [{{schema}}].[PageDirectoryPath] AS p ON p.[PageDirectoryId] = d.[PageDirectoryId]
            WHERE c.[DescendantPageDirectoryId] = @pageDirectoryId
              AND EXISTS (
                  SELECT 1
                  FROM [{{schema}}].[PageDirectoryAccessRule] AS r
                  WHERE r.[PageDirectoryId] = c.[AncestorPageDirectoryId])
            ORDER BY c.[Distance] DESC;
            """;

        return connection.Query(sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler.InheritedAccessRules.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdQueryHandlerInheritedAccessRules
{
    public static List<PageDirectoryAccessRule> GetInheritedAccessRules(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT r.*
            FROM [{{schema}}].[PageDirectoryAccessRule] AS r
            WHERE r.[PageDirectoryId] IN (
                SELECT c.[AncestorPageDirectoryId]
                FROM [{{schema}}].[PageDirectoryClosure] AS c
                WHERE c.[DescendantPageDirectoryId] = @pageDirectoryId);
            """;

        return connection.Query<PageDirectoryAccessRule>(sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageDetailsByIdQueryHandler
{
    public static List<PageVersion> GetPageVersionById(IDbConnection connection, int pageId)
    {
        // WorkFlowStatus.Draft = 1 and WorkFlowStatus.Published = 2 are assumed (see report).
        const string sql = """
            SELECT TOP (1) v.*
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
            WHERE t.[IsArchived] = 0
              AND v.[PageId] = @pageId
            ORDER BY CASE WHEN v.[WorkFlowStatusId] = 1 THEN 1 ELSE 0 END DESC,
                     CASE WHEN v.[WorkFlowStatusId] = 2 THEN 1 ELSE 0 END DESC,
                     v.[CreateDate] DESC;
            """;

        return connection.Query<PageVersion>(sql, new { pageId }).ToList();
    }
}
```

FILE: GetPageDetailsByIdQueryHandler.Tags.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageDetailsByIdQueryHandlerTags
{
    public static List<dynamic> GetPageTags(IDbConnection connection, int pageId)
    {
        const string sql = """
            SELECT t.[TagText]
            FROM [{{schema}}].[PageTag] AS pt
            INNER JOIN [{{schema}}].[Tag] AS t ON t.[TagId] = pt.[TagId]
            WHERE pt.[PageId] = @pageId;
            """;

        return connection.Query(sql, new { pageId }).ToList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler
{
    public static List<PageDirectory> GetPageDirectory(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageDirectory]
            WHERE [PageDirectoryId] = @pageDirectoryId;
            """;

        return connection.Query<PageDirectory>(sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.AccessRules.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandlerAccessRules
{
    public static List<PageDirectoryAccessRule> GetAccessRules(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageDirectoryAccessRule]
            WHERE [PageDirectoryId] = @pageDirectoryId;
            """;

        return connection.Query<PageDirectoryAccessRule>(sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.InheritedDirectories.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandlerInheritedDirectories
{
    public static List<dynamic> GetInheritedDirectories(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT c.[AncestorPageDirectoryId],
                   c.[DescendantPageDirectoryId],
                   c.[Distance],
                   d.*,
                   p.[FullUrlPath],
                   p.[Depth]
            FROM [{{schema}}].[PageDirectoryClosure] AS c
            INNER JOIN [{{schema}}].[PageDirectory] AS d ON d.[PageDirectoryId] = c.[AncestorPageDirectoryId]
            LEFT JOIN [{{schema}}].[PageDirectoryPath] AS p ON p.[PageDirectoryId] = d.[PageDirectoryId]
            WHERE c.[DescendantPageDirectoryId] = @pageDirectoryId
              AND c.[AncestorPageDirectoryId] <> c.[DescendantPageDirectoryId]
              AND EXISTS (
                  SELECT 1
                  FROM [{{schema}}].[PageDirectoryAccessRule] AS r
                  WHERE r.[PageDirectoryId] = c.[AncestorPageDirectoryId])
            ORDER BY c.[Distance] DESC;
            """;

        return connection.Query(sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.InheritedAccessRules.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandlerInheritedAccessRules
{
    public static List<PageDirectoryAccessRule> GetInheritedAccessRules(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT r.*
            FROM [{{schema}}].[PageDirectoryAccessRule] AS r
            WHERE r.[PageDirectoryId] IN (
                SELECT c.[AncestorPageDirectoryId]
                FROM [{{schema}}].[PageDirectoryClosure] AS c
                WHERE c.[DescendantPageDirectoryId] = @pageDirectoryId
                  AND c.[AncestorPageDirectoryId] <> c.[DescendantPageDirectoryId]);
            """;

        return connection.Query<PageDirectoryAccessRule>(sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler
{
    public static List<dynamic> Execute(IDbConnection connection, IEnumerable<int> pageDirectoryIds)
    {
        const string sql = """
            SELECT d.[PageDirectoryId] AS [RootEntityId],
                   COALESCE(d.[Name], d.[UrlPath]) AS [RootEntityTitle]
            FROM [{{schema}}].[PageDirectory] AS d
            WHERE d.[PageDirectoryId] IN @pageDirectoryIds;
            """;

        return connection.Query(sql, new { pageDirectoryIds }).ToList();
    }
}
```

FILE: GetPageDirectoryTreeQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryTreeQueryHandler
{
    public static List<dynamic> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT d.[PageDirectoryId],
                   d.[ParentPageDirectoryId],
                   d.[Name],
                   d.[UrlPath],
                   d.[AccessRuleViolationActionId],
                   d.[UserAreaCodeForSignInRedirect],
                   d.[CreateDate],
                   d.[CreatorId],
                   c.[UserId] AS [CreatorUserId],
                   c.[FirstName] AS [CreatorFirstName],
                   c.[LastName] AS [CreatorLastName],
                   c.[Username] AS [CreatorUsername],
                   c.[DisplayName] AS [CreatorDisplayName],
                   (SELECT COUNT(*)
                    FROM [{{schema}}].[Page] AS p
                    WHERE p.[PageDirectoryId] = d.[PageDirectoryId]) AS [NumPages]
            FROM [{{schema}}].[PageDirectory] AS d
            INNER JOIN [{{schema}}].[User] AS c ON c.[UserId] = d.[CreatorId];
            """;

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRegionDetailsByPageVersionIdQueryHandler
{
    // Translated from the EF query that is commented out in GetRegionsAsync.
    public static List<dynamic> GetRegions(IDbConnection connection, int pageVersionId)
    {
        const string sql = """
            SELECT r.[PageTemplateRegionId],
                   r.[Name]
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
            INNER JOIN [{{schema}}].[PageTemplateRegion] AS r ON r.[PageTemplateId] = t.[PageTemplateId]
            WHERE v.[PageVersionId] = @pageVersionId
              AND t.[IsArchived] = 0
              AND r.[IsCustomEntityRegion] = 0
            ORDER BY r.[UpdateDate];
            """;

        return connection.Query(sql, new { pageVersionId }).ToList();
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler.Blocks.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRegionDetailsByPageVersionIdQueryHandlerBlocks
{
    public static List<PageVersionBlock> GetPageVersionBlocks(IDbConnection connection, int pageVersionId)
    {
        const string sql = """
            SELECT b.*
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.[PageBlockTypeId] = b.[PageBlockTypeId]
            WHERE bt.[IsArchived] = 0
              AND b.[PageVersionId] = @pageVersionId;
            """;

        return connection.Query<PageVersionBlock>(sql, new { pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdQueryHandler
{
    public static List<PageVersion> QueryPageVersion(IDbConnection connection, int pageId, int pageVersionId)
    {
        const string sql = """
            SELECT TOP (1) v.*
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
            WHERE t.[IsArchived] = 0
              AND v.[PageId] = @pageId
              AND v.[PageVersionId] = @pageVersionId;
            """;

        return connection.Query<PageVersion>(sql, new { pageId, pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandler.PublishStatus.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdQueryHandlerPublishStatus
{
    // publishStatus is the numeric value of PublishStatusQuery; status-date filtering is not reproduced (see report).
    public static List<PageVersion> QueryPublishedPageVersion(IDbConnection connection, int pageId, short publishStatus)
    {
        const string sql = """
            SELECT TOP (1) v.*
            FROM [{{schema}}].[PagePublishStatusQuery] AS q
            INNER JOIN [{{schema}}].[PageVersion] AS v ON v.[PageVersionId] = q.[PageVersionId]
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
            WHERE q.[PageId] = @pageId
              AND q.[PublishStatusQueryId] = @publishStatus
              AND t.[IsArchived] = 0;
            """;

        return connection.Query<PageVersion>(sql, new { pageId, publishStatus }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandler.Regions.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdQueryHandlerRegions
{
    public static List<PageTemplateRegion> GetPageTemplateRegions(IDbConnection connection, int pageTemplateId)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageTemplateRegion]
            WHERE [PageTemplateId] = @pageTemplateId;
            """;

        return connection.Query<PageTemplateRegion>(sql, new { pageTemplateId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandler.Blocks.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdQueryHandlerBlocks
{
    public static List<PageVersionBlock> GetPageBlocks(IDbConnection connection, int pageVersionId)
    {
        const string sql = """
            SELECT b.*
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.[PageBlockTypeId] = b.[PageBlockTypeId]
            WHERE bt.[IsArchived] = 0
              AND b.[PageVersionId] = @pageVersionId;
            """;

        return connection.Query<PageVersionBlock>(sql, new { pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdRangeQueryHandler
{
    public static List<PageVersion> GetPages(IDbConnection connection, short publishStatus, IEnumerable<int> pageIds)
    {
        const string sql = """
            SELECT v.*
            FROM [{{schema}}].[PagePublishStatusQuery] AS q
            INNER JOIN [{{schema}}].[PageVersion] AS v ON v.[PageVersionId] = q.[PageVersionId]
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
            WHERE q.[PublishStatusQueryId] = @publishStatus
              AND t.[IsArchived] = 0
              AND q.[PageId] IN @pageIds;
            """;

        return connection.Query<PageVersion>(sql, new { publishStatus, pageIds }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler.Regions.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdRangeQueryHandlerRegions
{
    public static List<PageTemplateRegion> GetRegions(IDbConnection connection, short publishStatus, IEnumerable<int> pageIds)
    {
        const string sql = """
            SELECT DISTINCT r.*
            FROM [{{schema}}].[PagePublishStatusQuery] AS q
            INNER JOIN [{{schema}}].[PageVersion] AS v ON v.[PageVersionId] = q.[PageVersionId]
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
            INNER JOIN [{{schema}}].[PageTemplateRegion] AS r ON r.[PageTemplateId] = t.[PageTemplateId]
            WHERE q.[PublishStatusQueryId] = @publishStatus
              AND t.[IsArchived] = 0
              AND q.[PageId] IN @pageIds;
            """;

        return connection.Query<PageTemplateRegion>(sql, new { publishStatus, pageIds }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler.Blocks.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdRangeQueryHandlerBlocks
{
    public static List<PageVersionBlock> GetPageBlocks(IDbConnection connection, IEnumerable<int> pageVersionIds)
    {
        const string sql = """
            SELECT b.*
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.[PageBlockTypeId] = b.[PageBlockTypeId]
            WHERE bt.[IsArchived] = 0
              AND b.[PageVersionId] IN @pageVersionIds;
            """;

        return connection.Query<PageVersionBlock>(sql, new { pageVersionIds }).ToList();
    }
}
```

FILE: GetPageRenderSummaryByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderSummaryByIdQueryHandler
{
    public static List<PageVersion> QueryPageVersion(IDbConnection connection, int pageId, int pageVersionId)
    {
        const string sql = """
            SELECT TOP (1) v.*
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
            WHERE t.[IsArchived] = 0
              AND v.[PageId] = @pageId
              AND v.[PageVersionId] = @pageVersionId;
            """;

        return connection.Query<PageVersion>(sql, new { pageId, pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderSummaryByIdQueryHandler.PublishStatus.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderSummaryByIdQueryHandlerPublishStatus
{
    // Translated from the EF query that is commented out in the publish status branch.
    public static List<PageVersion> QueryPublishedPageVersion(IDbConnection connection, int pageId, short publishStatus)
    {
        const string sql = """
            SELECT TOP (1) v.*
            FROM [{{schema}}].[PagePublishStatusQuery] AS q
            INNER JOIN [{{schema}}].[PageVersion] AS v ON v.[PageVersionId] = q.[PageVersionId]
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
            WHERE q.[PageId] = @pageId
              AND q.[PublishStatusQueryId] = @publishStatus
              AND t.[IsArchived] = 0;
            """;

        return connection.Query<PageVersion>(sql, new { pageId, publishStatus }).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler
{
    public static List<Page> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[Page];
            """;

        return connection.Query<Page>(sql).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler.AccessRules.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandlerAccessRules
{
    public static List<PageAccessRule> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageAccessRule]
            ORDER BY [UserAreaCode], [RoleId];
            """;

        return connection.Query<PageAccessRule>(sql).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler.PageVersions.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandlerPageVersions
{
    public static List<PageVersion> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT v.*
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
            WHERE t.[IsArchived] = 0;
            """;

        return connection.Query<PageVersion>(sql).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler.Templates.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandlerTemplates
{
    public static List<dynamic> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT t.[PageTemplateId],
                   CASE WHEN EXISTS (
                       SELECT 1
                       FROM [{{schema}}].[PageTemplateRegion] AS r
                       WHERE r.[PageTemplateId] = t.[PageTemplateId]
                         AND r.[IsCustomEntityRegion] = 0)
                   THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS [HasPageRegions],
                   CASE WHEN EXISTS (
                       SELECT 1
                       FROM [{{schema}}].[PageTemplateRegion] AS r
                       WHERE r.[PageTemplateId] = t.[PageTemplateId]
                         AND r.[IsCustomEntityRegion] = 1)
                   THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS [HasCustomEntityRegions]
            FROM [{{schema}}].[PageTemplate] AS t
            WHERE t.[IsArchived] = 0;
            """;

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetPageSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageSummariesByIdRangeQueryHandler
{
    // PublishStatusQuery.Latest is assumed to be 1 (see report).
    public static List<Page> Execute(IDbConnection connection, IEnumerable<int> pageIds)
    {
        const string sql = """
            SELECT p.*
            FROM [{{schema}}].[PagePublishStatusQuery] AS q
            INNER JOIN [{{schema}}].[PageVersion] AS v ON v.[PageVersionId] = q.[PageVersionId]
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
            INNER JOIN [{{schema}}].[Page] AS p ON p.[PageId] = q.[PageId]
            WHERE q.[PublishStatusQueryId] = 1
              AND t.[IsArchived] = 0
              AND q.[PageId] IN @pageIds;
            """;

        return connection.Query<Page>(sql, new { pageIds }).ToList();
    }
}
```

FILE: GetPageTemplateDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplateDetailsByIdQueryHandler
{
    public static List<PageTemplate> Execute(IDbConnection connection, int pageTemplateId)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageTemplate]
            WHERE [PageTemplateId] = @pageTemplateId;
            """;

        return connection.Query<PageTemplate>(sql, new { pageTemplateId }).ToList();
    }
}
```

FILE: GetPageTemplateDetailsByIdQueryHandler.Regions.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplateDetailsByIdQueryHandlerRegions
{
    public static List<PageTemplateRegion> GetRegions(IDbConnection connection, int pageTemplateId)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageTemplateRegion]
            WHERE [PageTemplateId] = @pageTemplateId;
            """;

        return connection.Query<PageTemplateRegion>(sql, new { pageTemplateId }).ToList();
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler
{
    public static List<dynamic> Execute(IDbConnection connection, IEnumerable<int> pageVersionBlockIds)
    {
        const string sql = """
            SELECT b.[PageVersionBlockId] AS [ChildEntityId],
                   v.[PageId] AS [RootEntityId],
                   v.[Title] AS [RootEntityTitle],
                   CAST(CASE WHEN EXISTS (
                       SELECT 1
                       FROM [{{schema}}].[PagePublishStatusQuery] AS q
                       WHERE q.[PageVersionId] = v.[PageVersionId]) THEN 0 ELSE 1 END AS bit) AS [IsPreviousVersion]
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.[PageBlockTypeId] = b.[PageBlockTypeId]
            INNER JOIN [{{schema}}].[PageVersion] AS v ON v.[PageVersionId] = b.[PageVersionId]
            WHERE bt.[IsArchived] = 0
              AND b.[PageVersionBlockId] IN @pageVersionBlockIds;
            """;

        return connection.Query(sql, new { pageVersionBlockIds }).ToList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdQueryHandler
{
    public static List<dynamic> Execute(IDbConnection connection, int pageVersionBlockId)
    {
        const string sql = """
            SELECT b.*,
                   bt.[FileName] AS [BlockTypeFileName]
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.[PageBlockTypeId] = b.[PageBlockTypeId]
            WHERE bt.[IsArchived] = 0
              AND b.[PageVersionBlockId] = @pageVersionBlockId;
            """;

        return connection.Query(sql, new { pageVersionBlockId }).ToList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler.OrderedBlockIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdQueryHandlerOrderedBlockIds
{
    public static List<dynamic> GetOrderedBlockIds(IDbConnection connection, int pageVersionId, int pageTemplateRegionId)
    {
        const string sql = """
            SELECT b.[PageVersionBlockId]
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.[PageBlockTypeId] = b.[PageBlockTypeId]
            WHERE bt.[IsArchived] = 0
              AND b.[PageVersionId] = @pageVersionId
              AND b.[PageTemplateRegionId] = @pageTemplateRegionId
            ORDER BY b.[Ordering];
            """;

        return connection.Query(sql, new { pageVersionId, pageTemplateRegionId }).ToList();
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionEntityMicroSummariesByIdRangeQueryHandler
{
    public static List<dynamic> Execute(IDbConnection connection, IEnumerable<int> pageVersionIds)
    {
        const string sql = """
            SELECT v.[PageVersionId] AS [ChildEntityId],
                   v.[PageId] AS [RootEntityId],
                   v.[Title] AS [RootEntityTitle],
                   CAST(CASE WHEN EXISTS (
                       SELECT 1
                       FROM [{{schema}}].[PagePublishStatusQuery] AS q
                       WHERE q.[PageVersionId] = v.[PageVersionId]) THEN 0 ELSE 1 END AS bit) AS [IsPreviousVersion]
            FROM [{{schema}}].[PageVersion] AS v
            WHERE v.[PageVersionId] IN @pageVersionIds;
            """;

        return connection.Query(sql, new { pageVersionIds }).ToList();
    }
}
```

FILE: GetPageVersionSummariesByPageIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionSummariesByPageIdQueryHandler
{
    // pageNumber (1-based) and pageSize are assumed to be the paging properties of the source query (see report).
    public static List<PageVersion> Execute(IDbConnection connection, int pageId, int pageNumber, int pageSize)
    {
        const string sql = """
            SELECT v.*
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
            WHERE t.[IsArchived] = 0
              AND v.[PageId] = @pageId
            ORDER BY CASE WHEN v.[WorkFlowStatusId] = 1 THEN 1 ELSE 0 END DESC,
                     v.[CreateDate] DESC
            OFFSET (@pageNumber - 1) * @pageSize ROWS FETCH NEXT @pageSize ROWS ONLY;
            """;

        return connection.Query<PageVersion>(sql, new { pageId, pageNumber, pageSize }).ToList();
    }
}
```

FILE: GetPageVersionSummariesByPageIdQueryHandler.Count.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionSummariesByPageIdQueryHandlerCount
{
    public static List<dynamic> Execute(IDbConnection connection, int pageId)
    {
        const string sql = """
            SELECT COUNT(*) AS [Total]
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
            WHERE t.[IsArchived] = 0
              AND v.[PageId] = @pageId;
            """;

        return connection.Query(sql, new { pageId }).ToList();
    }
}
```

FILE: GetRoleDetailsByRoleCodeQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetRoleDetailsByRoleCodeQueryHandler
{
    public static List<Role> GetRoleCodes(IDbConnection connection)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[Role]
            WHERE [RoleCode] IS NOT NULL;
            """;

        return connection.Query<Role>(sql).ToList();
    }
}
```

FILE: GetUpdateCurrentUserCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdateCurrentUserCommandByIdQueryHandler
{
    public static List<dynamic> Execute(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT u.[Email],
                   u.[FirstName],
                   u.[LastName]
            FROM [{{schema}}].[User] AS u
            WHERE u.[IsSystemAccount] = 0
              AND u.[DeletedDate] IS NULL
              AND u.[DeactivatedDate] IS NULL
              AND u.[UserId] = @userId;
            """;

        return connection.Query(sql, new { userId }).ToList();
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageAccessRuleSetCommandByIdQueryHandler
{
    public static List<Page> Execute(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[Page]
            WHERE [PageId] = @id;
            """;

        return connection.Query<Page>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryHandler.AccessRules.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageAccessRuleSetCommandByIdQueryHandlerAccessRules
{
    public static List<PageAccessRule> Execute(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageAccessRule]
            WHERE [PageId] = @id;
            """;

        return connection.Query<PageAccessRule>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageCommandByIdQueryHandler
{
    public static List<Page> Execute(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[Page]
            WHERE [PageId] = @id;
            """;

        return connection.Query<Page>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageCommandByIdQueryHandler.Tags.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageCommandByIdQueryHandlerTags
{
    public static List<dynamic> Execute(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT t.[TagText]
            FROM [{{schema}}].[PageTag] AS pt
            INNER JOIN [{{schema}}].[Tag] AS t ON t.[TagId] = pt.[TagId]
            WHERE pt.[PageId] = @id;
            """;

        return connection.Query(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler
{
    public static List<PageDirectory> Execute(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageDirectory]
            WHERE [PageDirectoryId] = @id;
            """;

        return connection.Query<PageDirectory>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.AccessRules.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandlerAccessRules
{
    public static List<PageDirectoryAccessRule> Execute(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageDirectoryAccessRule]
            WHERE [PageDirectoryId] = @id;
            """;

        return connection.Query<PageDirectoryAccessRule>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageDirectoryCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryCommandByIdQueryHandler
{
    public static List<PageDirectory> Execute(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageDirectory]
            WHERE [PageDirectoryId] = @id;
            """;

        return connection.Query<PageDirectory>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDraftVersionCommandByIdQueryHandler
{
    // WorkFlowStatus.Draft is assumed to be 1 (see report).
    public static List<PageVersion> Execute(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT v.*
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
            WHERE t.[IsArchived] = 0
              AND v.[PageId] = @id
              AND v.[WorkFlowStatusId] = 1;
            """;

        return connection.Query<PageVersion>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageVersionBlockCommandByIdQueryHandler
{
    public static List<dynamic> Execute(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT b.*,
                   bt.[FileName] AS [BlockTypeFileName]
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.[PageBlockTypeId] = b.[PageBlockTypeId]
            WHERE b.[PageVersionBlockId] = @id;
            """;

        return connection.Query(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdateUserCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdateUserCommandByIdQueryHandler
{
    public static List<User> Execute(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[User]
            WHERE [DeletedDate] IS NULL
              AND [IsSystemAccount] = 0
              AND [UserId] = @id;
            """;

        return connection.Query<User>(sql, new { id }).ToList();
    }
}
```

FILE: GetUserDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserDetailsByIdQueryHandler
{
    public static List<User> Execute(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[User]
            WHERE [UserId] = @userId;
            """;

        return connection.Query<User>(sql, new { userId }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByEmailQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByEmailQueryHandler
{
    // email is the value already normalized by the caller with the same normalization as NormalizeEmail.
    public static List<User> Execute(IDbConnection connection, string userAreaCode, string email)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[User]
            WHERE [UserAreaCode] = @userAreaCode
              AND [Email] = @email;
            """;

        return connection.Query<User>(sql, new { userAreaCode, email }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByIdQueryHandler
{
    public static List<User> Execute(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[User]
            WHERE [UserId] = @userId;
            """;

        return connection.Query<User>(sql, new { userId }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByUsernameQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByUsernameQueryHandler
{
    // uniqueUsername is the value already formatted by the caller with the same formatting as UniquifyUsername.
    public static List<User> Execute(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[User]
            WHERE [UserAreaCode] = @userAreaCode
              AND [UniqueUsername] = @uniqueUsername;
            """;

        return connection.Query<User>(sql, new { userAreaCode, uniqueUsername }).ToList();
    }
}
```

FILE: GetUserSummaryByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserSummaryByIdQueryHandler
{
    public static List<User> Execute(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[User]
            WHERE [UserId] = @userId;
            """;

        return connection.Query<User>(sql, new { userId }).ToList();
    }
}
```

FILE: ValidateUserAccountVerificationByEmailQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class ValidateUserAccountVerificationByEmailQueryHandler
{
    public static List<dynamic> Execute(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT u.[Email]
            FROM [{{schema}}].[User] AS u
            WHERE u.[UserId] = @userId;
            """;

        return connection.Query(sql, new { userId }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not disclosed to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Configuration-only input files (CofoundryDbContext.cs and every *Map.cs) have no Dapper counterpart and no role in the allowed roles; they are not emitted. Their table names, schema and column renames are carried by the SQL text ([{{schema}}].[Table]) and by the column-named properties of the entity classes.",
    "Entity classes hold only column properties named after the columns: ImageAsset.DefaultAnchorLocation became ImageCropAnchorLocationId, and PageGroup.ParentGroupId became ParentPageGroupId. Navigation properties, collections and computed methods were removed.",
    "Entity property types follow the column nullability of the database, not the CLR types of the EF entities: nullable columns are nullable CLR types (User.IsSystemAccount is bool?, PageDirectory.AccessRuleViolationActionId is int?) so that Dapper does not fail on NULL.",
    "Column types map as: nvarchar/varchar/char to string, int to int, bigint to long, smallint to short, bit to bool, datetime2 to DateTime, binary(32) to byte[]. char columns are returned as stored (padded), without trimming.",
    "The Obsolete attributes of the input entity classes were omitted to avoid compiler warnings in the query files; no behaviour depends on them.",
    "Single-reference Include calls (navigation properties) were not reproduced as joins in the result, because the Dapper entities have no navigation properties; the translated queries return the principal rows. Joins are used only where the EF query filtered on a navigation (for example !PageTemplate.IsArchived) or where a projection selects navigation columns (PageGroup and PageDirectory tree queries, with the creator columns aliased CreatorUserId, CreatorFirstName, CreatorLastName, CreatorUsername, CreatorDisplayName). The row sets are the same, because the foreign keys of the database are enforced.",
    "Collection Include calls were translated as separate queries (one file each), since Dapper returns one flat list per call; the caller groups the rows by the foreign key.",
    "Projections are returned as List<dynamic> with the aliases given in the SQL text; the aliases follow the property names of the EF projection classes that are not part of the input.",
    "FirstOrDefault and SingleOrDefault translate to plain SQL with TOP (1) where several rows are possible and without TOP where the primary key or a unique key guarantees at most one row; the caller takes the first element of the returned list.",
    "WorkFlowStatus.Draft is assumed to be 1 and WorkFlowStatus.Published to be 2; the enum values are not in the input. Verify them before use.",
    "PublishStatusQuery.Latest is assumed to be 1 and is written as a literal in GetPageSummariesByIdRangeQueryHandler. In the publish-status queries the status is a parameter of type short that the caller passes as the numeric value of PublishStatusQuery.",
    "The FilterActive() and FilterByStatus(..., executionDate) extension methods are not in the input. FilterActive is assumed to mean that the page template is not archived. FilterByStatus is reduced to matching PagePublishStatusQuery.PublishStatusQueryId; any date-based logic is not reproduced, because its implementation is not in the input.",
    "The commented-out EF queries in GetPageRegionDetailsByPageVersionIdQueryHandler.GetRegionsAsync, GetPageRenderSummaryByIdQueryHandler and GetPageRenderDetailsByIdRangeQueryHandler.GetPagesAsync, GetPageRenderDetailsByIdQueryHandler.QueryPageAsync and GetPageVersionBlockRenderDetailsByIdQueryHandler were translated from their commented-out form, which is the only query text the input gives for those paths. The input does not compile in those places (undefined dbRegions, queryResult and an unassigned result); the translation does not reproduce those defects.",
    "GetPageVersionBlockRenderDetailsByIdQueryHandler.GetCustomTemplate performs no database access in the input and is therefore not translated.",
    "Parameters derived in the handlers (uniqueUsername, email, pageTemplateId, pageVersionId for block ids and page template regions) are passed by the caller, who must compute them with the same services as the input (UniquifyUsername, NormalizeEmail) and the same values as the handler. Their names are the local variable names of the handler.",
    "The query methods take the parameters of the source query under the names the source gives them: pageId, pageDirectoryId, id, userId, userAreaCode, pageIds, pageDirectoryIds, pageVersionIds, pageVersionBlockIds, pageTemplateId, publishStatus. Where the source used a property of a query object with a different casing, the camelCase name was used.",
    "GetPageVersionSummariesByPageIdQueryHandler: the paging properties of the source query are not in the input. The translation assumes PageNumber (1-based) and PageSize, and the caller passes them; the count is a separate query. The paging behaviour of ToPagedResultAsync is assumed to be OFFSET (PageNumber - 1) * PageSize ROWS FETCH NEXT PageSize ROWS.",
    "Handler methods that call other queries or services (HasExceededMaxAuthenticationAttempts, GetPageRouteById, GetAllPageBlockTypeSummaries via IQueryExecutor, GetCustomEntityDefinitionMicroSummaryByCode, repositories, mappers, permission checks, caches, commands that log authentication) are not translated as data access of this handler; their queries belong to other input files only where they are in the input, and each handler in the input with its own database access is translated.",
    "Each Dapper method takes IDbConnection as its first parameter and uses the connection as given. No transaction, no type handler and no settings are used; Dapper defaults apply. Empty id lists handled by IN @list are expanded by Dapper.",
    "The static class names equal the input handler class names where the handler has one query, and carry a suffix (for example GetPageDetailsByIdQueryHandlerTags) where the handler has several queries, so that each file has a unique class name.",
    "PageVersion rows selected with v.* exclude nothing; navigation-only Include calls for PageVersion (Page, PageTemplate, Creator, OpenGraphImageAsset) are dropped as described above.",
    "The Dapper entity for the User table includes every column of the table, so SELECT * returns the same columns as EF."
  ]
}
```