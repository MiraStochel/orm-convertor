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

FILE: RolePermission.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class RolePermission
{
    public int RoleId { get; set; }

    public int PermissionId { get; set; }
}
```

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
    /// Reads the column ImageCropAnchorLocationId (select it AS DefaultAnchorLocation).
    /// </summary>
    public int? DefaultAnchorLocation { get; set; }

    public string Title { get; set; } = string.Empty;

    public long FileSizeInBytes { get; set; }

    public DateTime FileUpdateDate { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }

    public DateTime UpdateDate { get; set; }

    public int UpdaterId { get; set; }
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

FILE: PageGroup.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageGroup
{
    public int PageGroupId { get; set; }

    public string GroupName { get; set; } = string.Empty;

    /// <summary>
    /// Reads the column ParentPageGroupId (select it AS ParentGroupId).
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

FILE: AuthenticateUserCredentialsQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class AuthenticateUserCredentialsQueryHandler
{
    public static List<User> GetUserAsync(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        const string sql = """
            SELECT TOP(1)
                [u].[UserId], [u].[FirstName], [u].[LastName], [u].[Email], [u].[Username], [u].[Password],
                [u].[CreateDate], [u].[LastPasswordChangeDate], [u].[PreviousSignInDate], [u].[LastSignInDate],
                [u].[RequirePasswordChange], [u].[CreatorId], [u].[RoleId], [u].[UserAreaCode],
                [u].[PasswordHashVersion], [u].[IsSystemAccount], [u].[EmailDomainId], [u].[UniqueEmail],
                [u].[UniqueUsername], [u].[SecurityStamp], [u].[AccountVerifiedDate], [u].[DeletedDate],
                [u].[DeactivatedDate], [u].[DisplayName]
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[UserAreaCode] = @userAreaCode
              AND [u].[IsSystemAccount] = CAST(0 AS bit)
              AND [u].[DeletedDate] IS NULL
              AND [u].[DeactivatedDate] IS NULL
              AND [u].[UniqueUsername] = @uniqueUsername
            """;

        return connection.Query<User>(sql, new { userAreaCode, uniqueUsername }).ToList();
    }
}
```

FILE: GetAllActiveLocalesQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllActiveLocalesQueryHandler
{
    public static List<Locale> GetAllLocales(IDbConnection connection)
    {
        const string sql = """
            SELECT [l].[LocaleId], [l].[ParentLocaleId], [l].[IETFLanguageTag], [l].[LocaleName], [l].[IsActive]
            FROM [{{schema}}].[Locale] AS [l]
            WHERE [l].[IsActive] = CAST(1 AS bit)
            ORDER BY [l].[LocaleName]
            """;

        return connection.Query<Locale>(sql).ToList();
    }
}
```

FILE: GetAllPageBlockTypeSummariesQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageBlockTypeSummariesQueryHandler
{
    public static List<PageBlockType> Query(IDbConnection connection)
    {
        const string sql = """
            SELECT [t].[PageBlockTypeId], [t].[Name], [t].[Description], [t].[FileName],
                   [t].[CreateDate], [t].[IsArchived], [t].[UpdateDate]
            FROM [{{schema}}].[PageBlockType] AS [t]
            WHERE [t].[IsArchived] = CAST(0 AS bit)
            ORDER BY [t].[Name], [t].[PageBlockTypeId]
            """;

        return connection.Query<PageBlockType>(sql).ToList();
    }
}
```

FILE: GetAllPageDirectoryRoutesQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageDirectoryRoutesQueryHandler
{
    public static List<PageDirectory> ExecuteAsync(IDbConnection connection)
    {
        const string sql = """
            SELECT [d].[PageDirectoryId], [d].[ParentPageDirectoryId], [d].[Name], [d].[UrlPath],
                   [d].[CreateDate], [d].[CreatorId], [d].[AccessRuleViolationActionId],
                   [d].[UserAreaCodeForSignInRedirect]
            FROM [{{schema}}].[PageDirectory] AS [d]
            ORDER BY [d].[PageDirectoryId]
            """;

        return connection.Query<PageDirectory>(sql).ToList();
    }
}
```

FILE: GetAllPageGroupMicroSummariesQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupMicroSummariesQueryHandler
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection)
    {
        const string sql = """
            SELECT [g].[GroupName] AS [Name],
                   [g].[PageGroupId] AS [PageGroupId],
                   [g].[ParentPageGroupId] AS [ParentGroupId]
            FROM [{{schema}}].[PageGroup] AS [g]
            ORDER BY [g].[GroupName]
            """;

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetAllPageGroupSummariesQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupSummariesQueryHandler
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection)
    {
        const string sql = """
            SELECT
                [g].[PageGroupId] AS [PageGroup_PageGroupId],
                [g].[GroupName] AS [PageGroup_GroupName],
                [g].[ParentPageGroupId] AS [PageGroup_ParentGroupId],
                [g].[CreateDate] AS [PageGroup_CreateDate],
                [g].[CreatorId] AS [PageGroup_CreatorId],
                [u].[UserId] AS [Creator_UserId],
                [u].[FirstName] AS [Creator_FirstName],
                [u].[LastName] AS [Creator_LastName],
                [u].[Email] AS [Creator_Email],
                [u].[Username] AS [Creator_Username],
                [u].[Password] AS [Creator_Password],
                [u].[CreateDate] AS [Creator_CreateDate],
                [u].[LastPasswordChangeDate] AS [Creator_LastPasswordChangeDate],
                [u].[PreviousSignInDate] AS [Creator_PreviousSignInDate],
                [u].[LastSignInDate] AS [Creator_LastSignInDate],
                [u].[RequirePasswordChange] AS [Creator_RequirePasswordChange],
                [u].[CreatorId] AS [Creator_CreatorId],
                [u].[RoleId] AS [Creator_RoleId],
                [u].[UserAreaCode] AS [Creator_UserAreaCode],
                [u].[PasswordHashVersion] AS [Creator_PasswordHashVersion],
                [u].[IsSystemAccount] AS [Creator_IsSystemAccount],
                [u].[EmailDomainId] AS [Creator_EmailDomainId],
                [u].[UniqueEmail] AS [Creator_UniqueEmail],
                [u].[UniqueUsername] AS [Creator_UniqueUsername],
                [u].[SecurityStamp] AS [Creator_SecurityStamp],
                [u].[AccountVerifiedDate] AS [Creator_AccountVerifiedDate],
                [u].[DeletedDate] AS [Creator_DeletedDate],
                [u].[DeactivatedDate] AS [Creator_DeactivatedDate],
                [u].[DisplayName] AS [Creator_DisplayName],
                (SELECT COUNT(*)
                 FROM [{{schema}}].[PageGroupItem] AS [i]
                 WHERE [i].[PageGroupId] = [g].[PageGroupId]) AS [NumPages]
            FROM [{{schema}}].[PageGroup] AS [g]
            INNER JOIN [{{schema}}].[User] AS [u] ON [u].[UserId] = [g].[CreatorId]
            ORDER BY [g].[GroupName]
            """;

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetAllPageTemplateMicroSummariesQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageTemplateMicroSummariesQueryHandler
{
    public static List<PageTemplate> ExecuteAsync(IDbConnection connection)
    {
        const string sql = """
            SELECT [t].[PageTemplateId], [t].[FileName], [t].[Description], [t].[CreateDate], [t].[FullPath],
                   [t].[Name], [t].[CustomEntityDefinitionCode], [t].[CustomEntityModelType], [t].[PageTypeId],
                   [t].[IsArchived], [t].[UpdateDate]
            FROM [{{schema}}].[PageTemplate] AS [t]
            WHERE [t].[IsArchived] = CAST(0 AS bit)
            ORDER BY [t].[FileName]
            """;

        return connection.Query<PageTemplate>(sql).ToList();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdQueryHandler_ExecuteAsync
{
    public static List<Page> ExecuteAsync(IDbConnection connection, int pageId)
    {
        const string sql = """
            SELECT TOP(2)
                [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId],
                [p].[CreateDate], [p].[CreatorId], [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode],
                [p].[PublishDate], [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect],
                [p].[LastPublishDate]
            FROM [{{schema}}].[Page] AS [p]
            WHERE [p].[PageId] = @pageId
            """;

        return connection.Query<Page>(sql, new { pageId }).ToList();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_MapInheritedRules.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdQueryHandler_MapInheritedRules
{
    public static List<PageDirectoryClosure> MapInheritedRules(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT [c].[AncestorPageDirectoryId], [c].[DescendantPageDirectoryId], [c].[Distance]
            FROM [{{schema}}].[PageDirectoryClosure] AS [c]
            WHERE [c].[DescendantPageDirectoryId] = @pageDirectoryId
              AND [c].[DescendantPageDirectoryId] = @pageDirectoryId
              AND EXISTS (
                  SELECT 1
                  FROM [{{schema}}].[PageDirectoryAccessRule] AS [r]
                  WHERE [r].[PageDirectoryId] = [c].[AncestorPageDirectoryId])
            ORDER BY [c].[Distance] DESC, [c].[AncestorPageDirectoryId], [c].[DescendantPageDirectoryId]
            """;

        return connection.Query<PageDirectoryClosure>(sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDetailsByIdQueryHandler
{
    public static List<PageVersion> GetPageVersionByIdAsync(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT TOP(1)
                [v].[PageVersionId], [v].[PageId], [v].[PageTemplateId], [v].[Title], [v].[MetaDescription],
                [v].[WorkFlowStatusId], [v].[CreateDate], [v].[CreatorId], [v].[ExcludeFromSitemap],
                [v].[OpenGraphTitle], [v].[OpenGraphDescription], [v].[OpenGraphImageId], [v].[DisplayVersion]
            FROM [{{schema}}].[PageVersion] AS [v]
            INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [t].[PageTemplateId] = [v].[PageTemplateId]
            WHERE [t].[IsArchived] = CAST(0 AS bit)
              AND [v].[PageId] = @id
            ORDER BY
                CASE WHEN [v].[WorkFlowStatusId] = 1 THEN 1 ELSE 0 END DESC,
                CASE WHEN [v].[WorkFlowStatusId] = 4 THEN 1 ELSE 0 END DESC,
                [v].[CreateDate] DESC
            """;

        return connection.Query<PageVersion>(sql, new { id }).ToList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_ExecuteAsync
{
    public static List<PageDirectory> ExecuteAsync(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT TOP(2)
                [d].[PageDirectoryId], [d].[ParentPageDirectoryId], [d].[Name], [d].[UrlPath],
                [d].[CreateDate], [d].[CreatorId], [d].[AccessRuleViolationActionId],
                [d].[UserAreaCodeForSignInRedirect]
            FROM [{{schema}}].[PageDirectory] AS [d]
            WHERE [d].[PageDirectoryId] = @pageDirectoryId
            """;

        return connection.Query<PageDirectory>(sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_MapInheritedRules.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_MapInheritedRules
{
    public static List<PageDirectoryClosure> MapInheritedRules(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT [c].[AncestorPageDirectoryId], [c].[DescendantPageDirectoryId], [c].[Distance]
            FROM [{{schema}}].[PageDirectoryClosure] AS [c]
            WHERE [c].[DescendantPageDirectoryId] = @pageDirectoryId
              AND [c].[AncestorPageDirectoryId] <> [c].[DescendantPageDirectoryId]
              AND [c].[DescendantPageDirectoryId] = @pageDirectoryId
              AND EXISTS (
                  SELECT 1
                  FROM [{{schema}}].[PageDirectoryAccessRule] AS [r]
                  WHERE [r].[PageDirectoryId] = [c].[AncestorPageDirectoryId])
            ORDER BY [c].[Distance] DESC, [c].[AncestorPageDirectoryId], [c].[DescendantPageDirectoryId]
            """;

        return connection.Query<PageDirectoryClosure>(sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler
{
    public static List<dynamic> ExecuteAsync(
        IDbConnection connection,
        IEnumerable<int> pageDirectoryIds,
        string definitionName,
        string definitionEntityDefinitionCode)
    {
        const string sql = """
            SELECT [d].[PageDirectoryId] AS [RootEntityId],
                   COALESCE([d].[Name], [d].[UrlPath]) AS [RootEntityTitle],
                   @definitionName AS [EntityDefinitionName],
                   @definitionEntityDefinitionCode AS [EntityDefinitionCode]
            FROM [{{schema}}].[PageDirectory] AS [d]
            WHERE [d].[PageDirectoryId] IN @pageDirectoryIds
            """;

        return connection.Query(sql, new { pageDirectoryIds, definitionName, definitionEntityDefinitionCode }).ToList();
    }
}
```

FILE: GetPageDirectoryTreeQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryTreeQueryHandler
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection)
    {
        const string sql = """
            SELECT
                [u].[UserId] AS [Creator_UserId],
                [u].[FirstName] AS [Creator_FirstName],
                [u].[LastName] AS [Creator_LastName],
                [u].[Email] AS [Creator_Email],
                [u].[Username] AS [Creator_Username],
                [u].[Password] AS [Creator_Password],
                [u].[CreateDate] AS [Creator_CreateDate],
                [u].[LastPasswordChangeDate] AS [Creator_LastPasswordChangeDate],
                [u].[PreviousSignInDate] AS [Creator_PreviousSignInDate],
                [u].[LastSignInDate] AS [Creator_LastSignInDate],
                [u].[RequirePasswordChange] AS [Creator_RequirePasswordChange],
                [u].[CreatorId] AS [Creator_CreatorId],
                [u].[RoleId] AS [Creator_RoleId],
                [u].[UserAreaCode] AS [Creator_UserAreaCode],
                [u].[PasswordHashVersion] AS [Creator_PasswordHashVersion],
                [u].[IsSystemAccount] AS [Creator_IsSystemAccount],
                [u].[EmailDomainId] AS [Creator_EmailDomainId],
                [u].[UniqueEmail] AS [Creator_UniqueEmail],
                [u].[UniqueUsername] AS [Creator_UniqueUsername],
                [u].[SecurityStamp] AS [Creator_SecurityStamp],
                [u].[AccountVerifiedDate] AS [Creator_AccountVerifiedDate],
                [u].[DeletedDate] AS [Creator_DeletedDate],
                [u].[DeactivatedDate] AS [Creator_DeactivatedDate],
                [u].[DisplayName] AS [Creator_DisplayName],
                [d].[PageDirectoryId] AS [PageDirectory_PageDirectoryId],
                [d].[ParentPageDirectoryId] AS [PageDirectory_ParentPageDirectoryId],
                [d].[Name] AS [PageDirectory_Name],
                [d].[UrlPath] AS [PageDirectory_UrlPath],
                [d].[CreateDate] AS [PageDirectory_CreateDate],
                [d].[CreatorId] AS [PageDirectory_CreatorId],
                [d].[AccessRuleViolationActionId] AS [PageDirectory_AccessRuleViolationActionId],
                [d].[UserAreaCodeForSignInRedirect] AS [PageDirectory_UserAreaCodeForSignInRedirect],
                (SELECT COUNT(*)
                 FROM [{{schema}}].[Page] AS [p]
                 WHERE [p].[PageDirectoryId] = [d].[PageDirectoryId]) AS [NumPages]
            FROM [{{schema}}].[PageDirectory] AS [d]
            INNER JOIN [{{schema}}].[User] AS [u] ON [u].[UserId] = [d].[CreatorId]
            """;

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRegionDetailsByPageVersionIdQueryHandler
{
    public static List<PageVersionBlock> GetPageVersionBlocksAsync(IDbConnection connection, int pageVersionId)
    {
        const string sql = """
            SELECT [b].[PageVersionBlockId], [b].[PageVersionId], [b].[PageTemplateRegionId], [b].[PageBlockTypeId],
                   [b].[SerializedData], [b].[Ordering], [b].[CreateDate], [b].[CreatorId], [b].[UpdateDate],
                   [b].[PageBlockTypeTemplateId]
            FROM [{{schema}}].[PageVersionBlock] AS [b]
            INNER JOIN [{{schema}}].[PageBlockType] AS [bt] ON [bt].[PageBlockTypeId] = [b].[PageBlockTypeId]
            WHERE [bt].[IsArchived] = CAST(0 AS bit)
              AND [b].[PageVersionId] = @pageVersionId
            """;

        return connection.Query<PageVersionBlock>(sql, new { pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandler_QueryPageAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdQueryHandler_QueryPageAsync
{
    public static List<PageVersion> QueryPageAsync(IDbConnection connection, int pageId, int pageVersionId)
    {
        const string sql = """
            SELECT TOP(1)
                [v].[PageVersionId], [v].[PageId], [v].[PageTemplateId], [v].[Title], [v].[MetaDescription],
                [v].[WorkFlowStatusId], [v].[CreateDate], [v].[CreatorId], [v].[ExcludeFromSitemap],
                [v].[OpenGraphTitle], [v].[OpenGraphDescription], [v].[OpenGraphImageId], [v].[DisplayVersion]
            FROM [{{schema}}].[PageVersion] AS [v]
            INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [t].[PageTemplateId] = [v].[PageTemplateId]
            WHERE [t].[IsArchived] = CAST(0 AS bit)
              AND [v].[PageId] = @pageId
              AND [v].[PageVersionId] = @pageVersionId
            """;

        return connection.Query<PageVersion>(sql, new { pageId, pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandler_GetPageBlocksAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdQueryHandler_GetPageBlocksAsync
{
    public static List<PageVersionBlock> GetPageBlocksAsync(IDbConnection connection, int pageVersionId)
    {
        const string sql = """
            SELECT [b].[PageVersionBlockId], [b].[PageVersionId], [b].[PageTemplateRegionId], [b].[PageBlockTypeId],
                   [b].[SerializedData], [b].[Ordering], [b].[CreateDate], [b].[CreatorId], [b].[UpdateDate],
                   [b].[PageBlockTypeTemplateId]
            FROM [{{schema}}].[PageVersionBlock] AS [b]
            INNER JOIN [{{schema}}].[PageBlockType] AS [bt] ON [bt].[PageBlockTypeId] = [b].[PageBlockTypeId]
            WHERE [bt].[IsArchived] = CAST(0 AS bit)
              AND [b].[PageVersionId] = @pageVersionId
            """;

        return connection.Query<PageVersionBlock>(sql, new { pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdRangeQueryHandler
{
    public static List<PageVersionBlock> GetPageBlocksAsync(IDbConnection connection, IEnumerable<int> versionIds)
    {
        const string sql = """
            SELECT [b].[PageVersionBlockId], [b].[PageVersionId], [b].[PageTemplateRegionId], [b].[PageBlockTypeId],
                   [b].[SerializedData], [b].[Ordering], [b].[CreateDate], [b].[CreatorId], [b].[UpdateDate],
                   [b].[PageBlockTypeTemplateId]
            FROM [{{schema}}].[PageVersionBlock] AS [b]
            INNER JOIN [{{schema}}].[PageBlockType] AS [bt] ON [bt].[PageBlockTypeId] = [b].[PageBlockTypeId]
            WHERE [bt].[IsArchived] = CAST(0 AS bit)
              AND [b].[PageVersionId] IN @versionIds
            """;

        return connection.Query<PageVersionBlock>(sql, new { versionIds }).ToList();
    }
}
```

FILE: GetPageRenderSummaryByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderSummaryByIdQueryHandler
{
    public static List<PageVersion> QueryPageAsync(IDbConnection connection, int pageId, int pageVersionId)
    {
        const string sql = """
            SELECT TOP(1)
                [v].[PageVersionId], [v].[PageId], [v].[PageTemplateId], [v].[Title], [v].[MetaDescription],
                [v].[WorkFlowStatusId], [v].[CreateDate], [v].[CreatorId], [v].[ExcludeFromSitemap],
                [v].[OpenGraphTitle], [v].[OpenGraphDescription], [v].[OpenGraphImageId], [v].[DisplayVersion]
            FROM [{{schema}}].[PageVersion] AS [v]
            INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [t].[PageTemplateId] = [v].[PageTemplateId]
            WHERE [t].[IsArchived] = CAST(0 AS bit)
              AND [v].[PageId] = @pageId
              AND [v].[PageVersionId] = @pageVersionId
            """;

        return connection.Query<PageVersion>(sql, new { pageId, pageVersionId }).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetPagesAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler_GetPagesAsync
{
    public static List<Page> GetPagesAsync(IDbConnection connection)
    {
        const string sql = """
            SELECT [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId],
                   [p].[CreateDate], [p].[CreatorId], [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode],
                   [p].[PublishDate], [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect],
                   [p].[LastPublishDate]
            FROM [{{schema}}].[Page] AS [p]
            ORDER BY [p].[PageId]
            """;

        return connection.Query<Page>(sql).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetPageVersionsAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler_GetPageVersionsAsync
{
    public static List<dynamic> GetPageVersionsAsync(IDbConnection connection)
    {
        const string sql = """
            SELECT [v].[PageId] AS [PageId],
                   [v].[PageVersionId] AS [PageVersionId],
                   [v].[Title] AS [Title],
                   [v].[WorkFlowStatusId] AS [WorkFlowStatusId],
                   [v].[CreateDate] AS [CreateDate],
                   [v].[ExcludeFromSitemap] AS [ExcludeFromSitemap],
                   [v].[PageTemplateId] AS [PageTemplateId]
            FROM [{{schema}}].[PageVersion] AS [v]
            INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [t].[PageTemplateId] = [v].[PageTemplateId]
            WHERE [t].[IsArchived] = CAST(0 AS bit)
            """;

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetPageTemplatesAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler_GetPageTemplatesAsync
{
    public static List<dynamic> GetPageTemplatesAsync(IDbConnection connection)
    {
        const string sql = """
            SELECT [t].[PageTemplateId] AS [PageTemplateId],
                   CASE WHEN EXISTS (
                            SELECT 1
                            FROM [{{schema}}].[PageTemplateRegion] AS [r]
                            WHERE [r].[PageTemplateId] = [t].[PageTemplateId]
                              AND [r].[IsCustomEntityRegion] = CAST(0 AS bit))
                        THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS [HasPageRegions],
                   CASE WHEN EXISTS (
                            SELECT 1
                            FROM [{{schema}}].[PageTemplateRegion] AS [r0]
                            WHERE [r0].[PageTemplateId] = [t].[PageTemplateId]
                              AND [r0].[IsCustomEntityRegion] = CAST(1 AS bit))
                        THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS [HasCustomEntityRegions]
            FROM [{{schema}}].[PageTemplate] AS [t]
            WHERE [t].[IsArchived] = CAST(0 AS bit)
            """;

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetAccessRulesAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler_GetAccessRulesAsync
{
    public static List<PageAccessRule> GetAccessRulesAsync(IDbConnection connection)
    {
        const string sql = """
            SELECT [r].[PageAccessRuleId], [r].[PageId], [r].[UserAreaCode], [r].[RoleId],
                   [r].[CreatorId], [r].[CreateDate]
            FROM [{{schema}}].[PageAccessRule] AS [r]
            ORDER BY [r].[UserAreaCode], [r].[RoleId]
            """;

        return connection.Query<PageAccessRule>(sql).ToList();
    }
}
```

FILE: GetPageSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageSummariesByIdRangeQueryHandler
{
    public static List<Page> QueryPages(IDbConnection connection, short publishStatusQueryId, IEnumerable<int> pageIds)
    {
        const string sql = """
            SELECT [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId],
                   [p].[CreateDate], [p].[CreatorId], [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode],
                   [p].[PublishDate], [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect],
                   [p].[LastPublishDate]
            FROM [{{schema}}].[PagePublishStatusQuery] AS [q]
            INNER JOIN [{{schema}}].[Page] AS [p] ON [p].[PageId] = [q].[PageId]
            INNER JOIN [{{schema}}].[PageVersion] AS [v] ON [v].[PageVersionId] = [q].[PageVersionId]
            INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [t].[PageTemplateId] = [v].[PageTemplateId]
            WHERE [q].[PublishStatusQueryId] = @publishStatusQueryId
              AND [t].[IsArchived] = CAST(0 AS bit)
              AND [q].[PageId] IN @pageIds
            """;

        return connection.Query<Page>(sql, new { publishStatusQueryId, pageIds }).ToList();
    }
}
```

FILE: GetPageTemplateDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplateDetailsByIdQueryHandler
{
    public static List<PageTemplate> ExecuteAsync(IDbConnection connection, int pageTemplateId)
    {
        const string sql = """
            SELECT TOP(2)
                [t].[PageTemplateId], [t].[FileName], [t].[Description], [t].[CreateDate], [t].[FullPath],
                [t].[Name], [t].[CustomEntityDefinitionCode], [t].[CustomEntityModelType], [t].[PageTypeId],
                [t].[IsArchived], [t].[UpdateDate]
            FROM [{{schema}}].[PageTemplate] AS [t]
            WHERE [t].[PageTemplateId] = @pageTemplateId
            """;

        return connection.Query<PageTemplate>(sql, new { pageTemplateId }).ToList();
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler
{
    public static List<dynamic> ExecuteAsync(
        IDbConnection connection,
        IEnumerable<int> pageVersionBlockIds,
        string definitionEntityDefinitionCode,
        string definitionName)
    {
        const string sql = """
            SELECT [b].[PageVersionBlockId] AS [ChildEntityId],
                   [v].[PageId] AS [RootEntityId],
                   [v].[Title] AS [RootEntityTitle],
                   @definitionEntityDefinitionCode AS [EntityDefinitionCode],
                   @definitionName AS [EntityDefinitionName],
                   CASE WHEN NOT EXISTS (
                            SELECT 1
                            FROM [{{schema}}].[PagePublishStatusQuery] AS [q]
                            WHERE [q].[PageVersionId] = [v].[PageVersionId])
                        THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS [IsPreviousVersion]
            FROM [{{schema}}].[PageVersionBlock] AS [b]
            INNER JOIN [{{schema}}].[PageBlockType] AS [bt] ON [bt].[PageBlockTypeId] = [b].[PageBlockTypeId]
            INNER JOIN [{{schema}}].[PageVersion] AS [v] ON [v].[PageVersionId] = [b].[PageVersionId]
            WHERE [bt].[IsArchived] = CAST(0 AS bit)
              AND [b].[PageVersionBlockId] IN @pageVersionBlockIds
            """;

        return connection.Query(sql, new { pageVersionBlockIds, definitionEntityDefinitionCode, definitionName }).ToList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdQueryHandler_ExecuteAsync
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection, int pageVersionBlockId)
    {
        const string sql = """
            SELECT TOP(2)
                [b].[PageVersionBlockId] AS [PageBlock_PageVersionBlockId],
                [b].[PageVersionId] AS [PageBlock_PageVersionId],
                [b].[PageTemplateRegionId] AS [PageBlock_PageTemplateRegionId],
                [b].[PageBlockTypeId] AS [PageBlock_PageBlockTypeId],
                [b].[SerializedData] AS [PageBlock_SerializedData],
                [b].[Ordering] AS [PageBlock_Ordering],
                [b].[CreateDate] AS [PageBlock_CreateDate],
                [b].[CreatorId] AS [PageBlock_CreatorId],
                [b].[UpdateDate] AS [PageBlock_UpdateDate],
                [b].[PageBlockTypeTemplateId] AS [PageBlock_PageBlockTypeTemplateId],
                [bt].[FileName] AS [BlockTypeFileName]
            FROM [{{schema}}].[PageVersionBlock] AS [b]
            INNER JOIN [{{schema}}].[PageBlockType] AS [bt] ON [bt].[PageBlockTypeId] = [b].[PageBlockTypeId]
            WHERE [bt].[IsArchived] = CAST(0 AS bit)
              AND [b].[PageVersionBlockId] = @pageVersionBlockId
            """;

        return connection.Query(sql, new { pageVersionBlockId }).ToList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIds
{
    public static List<dynamic> GetOrderedBlockIds(IDbConnection connection, int pageVersionId, int pageTemplateRegionId)
    {
        const string sql = """
            SELECT [b].[PageVersionBlockId] AS [PageVersionBlockId]
            FROM [{{schema}}].[PageVersionBlock] AS [b]
            INNER JOIN [{{schema}}].[PageBlockType] AS [bt] ON [bt].[PageBlockTypeId] = [b].[PageBlockTypeId]
            WHERE [bt].[IsArchived] = CAST(0 AS bit)
              AND [b].[PageVersionId] = @pageVersionId
              AND [b].[PageTemplateRegionId] = @pageTemplateRegionId
            ORDER BY [b].[Ordering]
            """;

        return connection.Query(sql, new { pageVersionId, pageTemplateRegionId }).ToList();
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionEntityMicroSummariesByIdRangeQueryHandler
{
    public static List<dynamic> ExecuteAsync(
        IDbConnection connection,
        IEnumerable<int> pageVersionIds,
        string definitionEntityDefinitionCode,
        string definitionName)
    {
        const string sql = """
            SELECT [v].[PageVersionId] AS [ChildEntityId],
                   [v].[PageId] AS [RootEntityId],
                   [v].[Title] AS [RootEntityTitle],
                   @definitionEntityDefinitionCode AS [EntityDefinitionCode],
                   @definitionName AS [EntityDefinitionName],
                   CASE WHEN NOT EXISTS (
                            SELECT 1
                            FROM [{{schema}}].[PagePublishStatusQuery] AS [q]
                            WHERE [q].[PageVersionId] = [v].[PageVersionId])
                        THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS [IsPreviousVersion]
            FROM [{{schema}}].[PageVersion] AS [v]
            WHERE [v].[PageVersionId] IN @pageVersionIds
            """;

        return connection.Query(sql, new { pageVersionIds, definitionEntityDefinitionCode, definitionName }).ToList();
    }
}
```

FILE: GetPageVersionSummariesByPageIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionSummariesByPageIdQueryHandler
{
    public static List<PageVersion> Query(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT [v].[PageVersionId], [v].[PageId], [v].[PageTemplateId], [v].[Title], [v].[MetaDescription],
                   [v].[WorkFlowStatusId], [v].[CreateDate], [v].[CreatorId], [v].[ExcludeFromSitemap],
                   [v].[OpenGraphTitle], [v].[OpenGraphDescription], [v].[OpenGraphImageId], [v].[DisplayVersion]
            FROM [{{schema}}].[PageVersion] AS [v]
            INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [t].[PageTemplateId] = [v].[PageTemplateId]
            WHERE [t].[IsArchived] = CAST(0 AS bit)
              AND [v].[PageId] = @id
            ORDER BY
                CASE WHEN [v].[WorkFlowStatusId] = 1 THEN 1 ELSE 0 END DESC,
                [v].[CreateDate] DESC
            """;

        return connection.Query<PageVersion>(sql, new { id }).ToList();
    }
}
```

FILE: GetRoleDetailsByRoleCodeQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetRoleDetailsByRoleCodeQueryHandler
{
    public static List<Role> GetRoleCodesAsync(IDbConnection connection)
    {
        const string sql = """
            SELECT [r].[RoleId], [r].[Title], [r].[RoleCode], [r].[UserAreaCode]
            FROM [{{schema}}].[Role] AS [r]
            WHERE [r].[RoleCode] IS NOT NULL
            """;

        return connection.Query<Role>(sql).ToList();
    }
}
```

FILE: GetUpdateCurrentUserCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdateCurrentUserCommandByIdQueryHandler
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT TOP(2)
                [u].[Email] AS [Email],
                [u].[FirstName] AS [FirstName],
                [u].[LastName] AS [LastName]
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[IsSystemAccount] = CAST(0 AS bit)
              AND [u].[DeletedDate] IS NULL
              AND [u].[DeactivatedDate] IS NULL
              AND [u].[UserId] = @userId
            """;

        return connection.Query(sql, new { userId }).ToList();
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageAccessRuleSetCommandByIdQueryHandler
{
    public static List<Page> ExecuteAsync(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT TOP(2)
                [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId],
                [p].[CreateDate], [p].[CreatorId], [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode],
                [p].[PublishDate], [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect],
                [p].[LastPublishDate]
            FROM [{{schema}}].[Page] AS [p]
            WHERE [p].[PageId] = @id
            """;

        return connection.Query<Page>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageCommandByIdQueryHandler
{
    public static List<Page> ExecuteAsync(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT TOP(2)
                [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId],
                [p].[CreateDate], [p].[CreatorId], [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode],
                [p].[PublishDate], [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect],
                [p].[LastPublishDate]
            FROM [{{schema}}].[Page] AS [p]
            WHERE [p].[PageId] = @id
            """;

        return connection.Query<Page>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler
{
    public static List<PageDirectory> ExecuteAsync(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT TOP(2)
                [d].[PageDirectoryId], [d].[ParentPageDirectoryId], [d].[Name], [d].[UrlPath],
                [d].[CreateDate], [d].[CreatorId], [d].[AccessRuleViolationActionId],
                [d].[UserAreaCodeForSignInRedirect]
            FROM [{{schema}}].[PageDirectory] AS [d]
            WHERE [d].[PageDirectoryId] = @id
            """;

        return connection.Query<PageDirectory>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageDirectoryCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryCommandByIdQueryHandler
{
    public static List<PageDirectory> ExecuteAsync(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT TOP(2)
                [d].[PageDirectoryId], [d].[ParentPageDirectoryId], [d].[Name], [d].[UrlPath],
                [d].[CreateDate], [d].[CreatorId], [d].[AccessRuleViolationActionId],
                [d].[UserAreaCodeForSignInRedirect]
            FROM [{{schema}}].[PageDirectory] AS [d]
            WHERE [d].[PageDirectoryId] = @id
            """;

        return connection.Query<PageDirectory>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDraftVersionCommandByIdQueryHandler
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection, int id, int draft)
    {
        const string sql = """
            SELECT TOP(2)
                [v].[MetaDescription] AS [MetaDescription],
                [v].[OpenGraphDescription] AS [OpenGraphDescription],
                [v].[OpenGraphImageId] AS [OpenGraphImageId],
                [v].[OpenGraphTitle] AS [OpenGraphTitle],
                [v].[PageId] AS [PageId],
                CASE WHEN [v].[ExcludeFromSitemap] = CAST(0 AS bit)
                     THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS [ShowInSiteMap],
                [v].[Title] AS [Title]
            FROM [{{schema}}].[PageVersion] AS [v]
            INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [t].[PageTemplateId] = [v].[PageTemplateId]
            WHERE [t].[IsArchived] = CAST(0 AS bit)
              AND [v].[PageId] = @id
              AND [v].[WorkFlowStatusId] = @draft
            """;

        return connection.Query(sql, new { id, draft }).ToList();
    }
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageVersionBlockCommandByIdQueryHandler
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT TOP(2)
                [b].[PageVersionBlockId] AS [PageBlock_PageVersionBlockId],
                [b].[PageVersionId] AS [PageBlock_PageVersionId],
                [b].[PageTemplateRegionId] AS [PageBlock_PageTemplateRegionId],
                [b].[PageBlockTypeId] AS [PageBlock_PageBlockTypeId],
                [b].[SerializedData] AS [PageBlock_SerializedData],
                [b].[Ordering] AS [PageBlock_Ordering],
                [b].[CreateDate] AS [PageBlock_CreateDate],
                [b].[CreatorId] AS [PageBlock_CreatorId],
                [b].[UpdateDate] AS [PageBlock_UpdateDate],
                [b].[PageBlockTypeTemplateId] AS [PageBlock_PageBlockTypeTemplateId],
                [bt].[FileName] AS [BlockTypeFileName]
            FROM [{{schema}}].[PageVersionBlock] AS [b]
            INNER JOIN [{{schema}}].[PageBlockType] AS [bt] ON [bt].[PageBlockTypeId] = [b].[PageBlockTypeId]
            WHERE [b].[PageVersionBlockId] = @id
            """;

        return connection.Query(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdateUserCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdateUserCommandByIdQueryHandler
{
    public static List<User> ExecuteAsync(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT TOP(2)
                [u].[UserId], [u].[FirstName], [u].[LastName], [u].[Email], [u].[Username], [u].[Password],
                [u].[CreateDate], [u].[LastPasswordChangeDate], [u].[PreviousSignInDate], [u].[LastSignInDate],
                [u].[RequirePasswordChange], [u].[CreatorId], [u].[RoleId], [u].[UserAreaCode],
                [u].[PasswordHashVersion], [u].[IsSystemAccount], [u].[EmailDomainId], [u].[UniqueEmail],
                [u].[UniqueUsername], [u].[SecurityStamp], [u].[AccountVerifiedDate], [u].[DeletedDate],
                [u].[DeactivatedDate], [u].[DisplayName]
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[DeletedDate] IS NULL
              AND [u].[IsSystemAccount] = CAST(0 AS bit)
              AND [u].[UserId] = @id
            """;

        return connection.Query<User>(sql, new { id }).ToList();
    }
}
```

FILE: GetUserDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserDetailsByIdQueryHandler
{
    public static List<User> ExecuteAsync(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT TOP(2)
                [u].[UserId], [u].[FirstName], [u].[LastName], [u].[Email], [u].[Username], [u].[Password],
                [u].[CreateDate], [u].[LastPasswordChangeDate], [u].[PreviousSignInDate], [u].[LastSignInDate],
                [u].[RequirePasswordChange], [u].[CreatorId], [u].[RoleId], [u].[UserAreaCode],
                [u].[PasswordHashVersion], [u].[IsSystemAccount], [u].[EmailDomainId], [u].[UniqueEmail],
                [u].[UniqueUsername], [u].[SecurityStamp], [u].[AccountVerifiedDate], [u].[DeletedDate],
                [u].[DeactivatedDate], [u].[DisplayName]
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[UserId] = @userId
            """;

        return connection.Query<User>(sql, new { userId }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByEmailQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByEmailQueryHandler
{
    public static List<User> ExecuteAsync(IDbConnection connection, string userAreaCode, string? email)
    {
        const string sql = """
            SELECT TOP(2)
                [u].[UserId], [u].[FirstName], [u].[LastName], [u].[Email], [u].[Username], [u].[Password],
                [u].[CreateDate], [u].[LastPasswordChangeDate], [u].[PreviousSignInDate], [u].[LastSignInDate],
                [u].[RequirePasswordChange], [u].[CreatorId], [u].[RoleId], [u].[UserAreaCode],
                [u].[PasswordHashVersion], [u].[IsSystemAccount], [u].[EmailDomainId], [u].[UniqueEmail],
                [u].[UniqueUsername], [u].[SecurityStamp], [u].[AccountVerifiedDate], [u].[DeletedDate],
                [u].[DeactivatedDate], [u].[DisplayName]
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[UserAreaCode] = @userAreaCode
              AND ([u].[Email] = @email OR ([u].[Email] IS NULL AND @email IS NULL))
            """;

        return connection.Query<User>(sql, new { userAreaCode, email }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByIdQueryHandler
{
    public static List<User> Query(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT TOP(2)
                [u].[UserId], [u].[FirstName], [u].[LastName], [u].[Email], [u].[Username], [u].[Password],
                [u].[CreateDate], [u].[LastPasswordChangeDate], [u].[PreviousSignInDate], [u].[LastSignInDate],
                [u].[RequirePasswordChange], [u].[CreatorId], [u].[RoleId], [u].[UserAreaCode],
                [u].[PasswordHashVersion], [u].[IsSystemAccount], [u].[EmailDomainId], [u].[UniqueEmail],
                [u].[UniqueUsername], [u].[SecurityStamp], [u].[AccountVerifiedDate], [u].[DeletedDate],
                [u].[DeactivatedDate], [u].[DisplayName]
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[UserId] = @userId
            """;

        return connection.Query<User>(sql, new { userId }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByUsernameQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByUsernameQueryHandler
{
    public static List<User> ExecuteAsync(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        const string sql = """
            SELECT TOP(2)
                [u].[UserId], [u].[FirstName], [u].[LastName], [u].[Email], [u].[Username], [u].[Password],
                [u].[CreateDate], [u].[LastPasswordChangeDate], [u].[PreviousSignInDate], [u].[LastSignInDate],
                [u].[RequirePasswordChange], [u].[CreatorId], [u].[RoleId], [u].[UserAreaCode],
                [u].[PasswordHashVersion], [u].[IsSystemAccount], [u].[EmailDomainId], [u].[UniqueEmail],
                [u].[UniqueUsername], [u].[SecurityStamp], [u].[AccountVerifiedDate], [u].[DeletedDate],
                [u].[DeactivatedDate], [u].[DisplayName]
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[UserAreaCode] = @userAreaCode
              AND [u].[UniqueUsername] = @uniqueUsername
            """;

        return connection.Query<User>(sql, new { userAreaCode, uniqueUsername }).ToList();
    }
}
```

FILE: GetUserSummaryByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserSummaryByIdQueryHandler
{
    public static List<User> ExecuteAsync(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT TOP(2)
                [u].[UserId], [u].[FirstName], [u].[LastName], [u].[Email], [u].[Username], [u].[Password],
                [u].[CreateDate], [u].[LastPasswordChangeDate], [u].[PreviousSignInDate], [u].[LastSignInDate],
                [u].[RequirePasswordChange], [u].[CreatorId], [u].[RoleId], [u].[UserAreaCode],
                [u].[PasswordHashVersion], [u].[IsSystemAccount], [u].[EmailDomainId], [u].[UniqueEmail],
                [u].[UniqueUsername], [u].[SecurityStamp], [u].[AccountVerifiedDate], [u].[DeletedDate],
                [u].[DeactivatedDate], [u].[DisplayName]
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[UserId] = @userId
            """;

        return connection.Query<User>(sql, new { userId }).ToList();
    }
}
```

FILE: ValidateUserAccountVerificationByEmailQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class ValidateUserAccountVerificationByEmailQueryHandler
{
    public static List<dynamic> RunAdditionalValidationAsync(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT TOP(2) [u].[Email] AS [Email]
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[UserId] = @userId
            """;

        return connection.Query(sql, new { userId }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder from the interface (Claude Code) that contained the user's account email address. I ignored it: it is not used in the translation and is not repeated here.",
    "The interface's environment description (working directory, platform, date, model name and ID). I ignored it, except for taking the model name for this report."
  ],
  "assumptions": [
    "Namespace: every file uses the input's entity namespace, Cofoundry.Domain.Data. This includes the query files, whose handlers sat in Cofoundry.Domain or Cofoundry.Domain.Internal in the input.",
    "No output files exist for CofoundryDbContext.cs and the *Map.cs files. Their content (table names, schema, column renames, keys, relationships) is folded into the entity classes and the SQL texts.",
    "Entities keep only the column-backed properties. Navigation and collection properties, interfaces, helper methods (GetId, IsEnabled, CanSignIn, GetUniqueCode, IsAnonymousRole, IsCustomEntityTemplate, ...) and [Obsolete] attributes are dropped. This avoids dependencies outside the excerpt and CS0618 warnings.",
    "Property types follow the database columns where the input disagreed with the schema. User.IsSystemAccount is bool? (bit NULL). PageDirectory.AccessRuleViolationActionId is int? (int NULL). UserArea.Name is string? (nvarchar NULL).",
    "Renamed columns are read through SQL aliases so the input's property names stay. ImageAsset.DefaultAnchorLocation reads ImageCropAnchorLocationId. PageGroup.ParentGroupId reads ParentPageGroupId.",
    "Class naming: each query file holds one public static class. It is named after the source handler when the handler has one translated query, and HandlerName_MethodName when it has several (GetPageAccessRuleSetDetailsByPageIdQueryHandler, GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler, GetPageRenderDetailsByIdQueryHandler, GetPageRouteLookupQueryHandler, GetPageVersionBlockRenderDetailsByIdQueryHandler). The file name is the class name plus .cs.",
    "Method naming: the method keeps the name of the source method holding the LINQ chain, including the Async suffix, although the Dapper method is synchronous. For GetPageVersionBlockRenderDetailsById the terminal projection is in ExecuteAsync, so that name is used rather than QueryBlock.",
    "Parameter naming: method parameters are the values the LINQ expression captures, named by the camel-cased last member (query.PageId -> pageId, query.Id -> id, dbPage.PageDirectoryId -> pageDirectoryId, page.PageVersionId -> pageVersionId, pageVersionBlock.PageTemplateRegionId -> pageTemplateRegionId). Locals keep their own names (userId, pageVersionId, uniqueUsername, email, draft, publishStatusQueryId, versionIds). definition.Name and definition.EntityDefinitionCode become definitionName and definitionEntityDefinitionCode, in their order of appearance. Contains collections become IEnumerable<int> and use Dapper's 'IN @list' expansion, which is limited to about 2100 values by SQL Server's parameter limit.",
    "Enum constants written inline in the LINQ (not captured in locals) are hard-coded from my knowledge of Cofoundry: WorkFlowStatus.Draft = 1 and WorkFlowStatus.Published = 4 (used in GetPageVersionByIdAsync and GetPageVersionSummariesByPageIdQueryHandler.Query). PublishStatusQuery.Latest and WorkFlowStatus.Draft are not hard-coded, because the input captures them in locals; they are parameters.",
    "Return types: queries that return whole entities return List<Entity>. Projections return List<dynamic> (Dapper's non-generic Query), including single-column projections. In projections that hold whole entities (PageGroup/Creator, Creator/PageDirectory, PageBlock), each column of a nested entity is aliased as MemberName_PropertyName.",
    "Include/ThenInclude are not translated, because the entities carry no navigations. Required-reference includes would only add INNER JOINs that the existing foreign keys make row-neutral. Where an include of a collection makes EF add key tie-breakers to the ORDER BY, the root key tie-breaker is reproduced (Name, PageBlockTypeId; PageDirectoryId; PageId; Distance DESC, AncestorPageDirectoryId, DescendantPageDirectoryId).",
    "FirstOrDefault becomes TOP(1) and SingleOrDefault becomes TOP(2), as EF generates them. Throwing when a Single returns two rows is left to the caller.",
    "Filters through navigations (!PageTemplate.IsArchived, !PageBlockType.IsArchived, !PageVersion.PageTemplate.IsArchived) become INNER JOINs. Correlated Any becomes EXISTS. Count() becomes a COUNT(*) subquery. Count == 0 becomes CASE WHEN NOT EXISTS. The ?? operator becomes COALESCE. Boolean projections become CASE ... CAST(1/0 AS bit).",
    "Null semantics: comparing a nullable column to a nullable parameter (User.Email = email) is written null-safe, matching EF's C# semantics. Comparisons of NOT NULL columns use plain '='. '!IsSystemAccount' becomes IsSystemAccount = 0, which like EF excludes NULL rows.",
    "GetPageVersionSummariesByPageIdQueryHandler.Query is translated without the paging that ToPagedResultAsync (a project extension outside the excerpt) applies. It returns every matching version in the same order.",
    "Queries the input leaves out or comments out are not translated: GetRegionsAsync, the FilterByStatus branches of GetPageRenderDetailsById/ByIdRange/GetPageRenderSummaryById, the CountAsync in GetPageTemplateDetailsById, and the in-memory LINQ. Non-query handler logic (mapping, caching, permissions, logging) is not translated.",
    "DateTime values come back from Dapper with DateTimeKind.Unspecified. EF's IsUtc converter marks them Utc; the stored values and the rows are the same.",
    "Dapper sends string parameters as nvarchar(4000). Comparing them with char(n) columns gives the same equality results as EF's typed parameters, because SQL Server pads with blanks when comparing."
  ]
}
```