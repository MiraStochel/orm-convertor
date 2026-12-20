FILE: EmailDomain.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("EmailDomain", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("ImageAsset", Schema = "{{schema}}")]
public class ImageAsset
{
    public int ImageAssetId { get; set; }

    public string FileName { get; set; } = string.Empty;

    public string FileNameOnDisk { get; set; } = string.Empty;

    public string FileExtension { get; set; } = string.Empty;

    public string VerificationToken { get; set; } = string.Empty;

    public int WidthInPixels { get; set; }

    public int HeightInPixels { get; set; }

    // Column ImageCropAnchorLocationId; SQL texts alias it to this property name.
    [Column("ImageCropAnchorLocationId")]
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

FILE: ImageAssetGroup.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("ImageAssetGroup", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("ImageAssetGroupItem", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("ImageAssetTag", Schema = "{{schema}}")]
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

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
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

    public bool IsArchived { get; set; }

    public DateTime CreateDate { get; set; }

    public DateTime UpdateDate { get; set; }
}
```

FILE: PageBlockTypeTemplate.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("PageBlockTypeTemplate", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("PageDirectory", Schema = "{{schema}}")]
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

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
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

FILE: PageDirectoryLocale.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("PageDirectoryLocale", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("PageDirectoryPath", Schema = "{{schema}}")]
public class PageDirectoryPath
{
    public int PageDirectoryId { get; set; }

    public int Depth { get; set; }

    public string FullUrlPath { get; set; } = string.Empty;
}
```

FILE: PageGroup.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("PageGroup", Schema = "{{schema}}")]
public class PageGroup
{
    public int PageGroupId { get; set; }

    public string GroupName { get; set; } = string.Empty;

    // Column ParentPageGroupId; SQL texts alias it to this property name.
    [Column("ParentPageGroupId")]
    public int? ParentGroupId { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
}
```

FILE: PageGroupItem.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("PageGroupItem", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("PagePublishStatusQuery", Schema = "{{schema}}")]
public class PagePublishStatusQuery
{
    public int PageId { get; set; }

    public short PublishStatusQueryId { get; set; }

    public int PageVersionId { get; set; }
}
```

FILE: PageTag.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("PageTag", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("PageTemplate", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("PageTemplateRegion", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("PageVersion", Schema = "{{schema}}")]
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

    public int? PageBlockTypeTemplateId { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }

    public DateTime UpdateDate { get; set; }
}
```

FILE: Permission.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("Permission", Schema = "{{schema}}")]
public class Permission
{
    public int PermissionId { get; set; }

    public string? EntityDefinitionCode { get; set; }

    public string PermissionCode { get; set; } = string.Empty;
}
```

FILE: Role.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("Role", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("RolePermission", Schema = "{{schema}}")]
public class RolePermission
{
    public int RoleId { get; set; }

    public int PermissionId { get; set; }
}
```

FILE: Tag.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("Tag", Schema = "{{schema}}")]
public class Tag
{
    public int TagId { get; set; }

    public string TagText { get; set; } = string.Empty;

    public DateTime CreateDate { get; set; }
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

    public bool IsSystemAccount { get; set; }

    public DateTime? AccountVerifiedDate { get; set; }

    public DateTime CreateDate { get; set; }

    public int? CreatorId { get; set; }
}
```

FILE: UserArea.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("UserArea", Schema = "{{schema}}")]
public class UserArea
{
    public string UserAreaCode { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;
}
```

FILE: AuthenticateUserCredentialsQueryHandler_GetUserAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

// Source: AuthenticateUserCredentialsQueryHandler.GetUserAsync (FirstOrDefaultAsync)
public static class AuthenticateUserCredentialsQueryHandler_GetUserAsync
{
    public static List<User> GetUserAsync(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        const string sql = """
            SELECT TOP(1)
                [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email], [u].[UniqueEmail],
                [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId], [u].[Password], [u].[PasswordHashVersion],
                [u].[SecurityStamp], [u].[DeletedDate], [u].[DeactivatedDate], [u].[LastPasswordChangeDate],
                [u].[LastSignInDate], [u].[PreviousSignInDate], [u].[RequirePasswordChange], [u].[RoleId],
                [u].[UserAreaCode], [u].[IsSystemAccount], [u].[AccountVerifiedDate], [u].[CreateDate], [u].[CreatorId]
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[UserAreaCode] = @userAreaCode
              AND [u].[IsSystemAccount] = CAST(0 AS bit)
              AND [u].[DeletedDate] IS NULL
              AND [u].[DeactivatedDate] IS NULL
              AND [u].[UniqueUsername] = @uniqueUsername
            """;

        return connection.Query<User>(sql, new
        {
            userAreaCode = new DbString { Value = userAreaCode, IsAnsi = true },
            uniqueUsername
        }).ToList();
    }
}
```

FILE: GetAllActiveLocalesQueryHandler_GetAllLocales.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

// Source: GetAllActiveLocalesQueryHandler.GetAllLocales
public static class GetAllActiveLocalesQueryHandler_GetAllLocales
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

FILE: GetAllPageBlockTypeSummariesQueryHandler_Query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

// Source: GetAllPageBlockTypeSummariesQueryHandler.Query
public static class GetAllPageBlockTypeSummariesQueryHandler_Query
{
    public static List<PageBlockType> Query(IDbConnection connection)
    {
        const string sql = """
            SELECT [t].[PageBlockTypeId], [t].[Name], [t].[Description], [t].[FileName], [t].[IsArchived],
                   [t].[CreateDate], [t].[UpdateDate]
            FROM [{{schema}}].[PageBlockType] AS [t]
            WHERE [t].[IsArchived] = CAST(0 AS bit)
            ORDER BY [t].[Name], [t].[PageBlockTypeId]
            """;

        return connection.Query<PageBlockType>(sql).ToList();
    }
}
```

FILE: GetAllPageDirectoryRoutesQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

// Source: GetAllPageDirectoryRoutesQueryHandler.ExecuteAsync
public static class GetAllPageDirectoryRoutesQueryHandler_ExecuteAsync
{
    public static List<PageDirectory> ExecuteAsync(IDbConnection connection)
    {
        const string sql = """
            SELECT [d].[PageDirectoryId], [d].[ParentPageDirectoryId], [d].[Name], [d].[UrlPath],
                   [d].[AccessRuleViolationActionId], [d].[UserAreaCodeForSignInRedirect], [d].[CreateDate], [d].[CreatorId]
            FROM [{{schema}}].[PageDirectory] AS [d]
            ORDER BY [d].[PageDirectoryId]
            """;

        return connection.Query<PageDirectory>(sql).ToList();
    }
}
```

FILE: GetAllPageGroupMicroSummariesQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

// Source: GetAllPageGroupMicroSummariesQueryHandler.ExecuteAsync (projection PageGroupMicroSummary)
public static class GetAllPageGroupMicroSummariesQueryHandler_ExecuteAsync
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

FILE: GetAllPageGroupSummariesQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

// Source: GetAllPageGroupSummariesQueryHandler.ExecuteAsync (projection PageGroupSummaryQueryModel:
// PageGroup = g, Creator = g.Creator, NumPages = g.PageGroupItems.Count())
public static class GetAllPageGroupSummariesQueryHandler_ExecuteAsync
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection)
    {
        const string sql = """
            SELECT
                [g].[PageGroupId], [g].[GroupName], [g].[ParentPageGroupId] AS [ParentGroupId], [g].[CreateDate], [g].[CreatorId],
                [u].[UserId] AS [Creator_UserId],
                [u].[FirstName] AS [Creator_FirstName],
                [u].[LastName] AS [Creator_LastName],
                [u].[DisplayName] AS [Creator_DisplayName],
                [u].[Email] AS [Creator_Email],
                [u].[UniqueEmail] AS [Creator_UniqueEmail],
                [u].[Username] AS [Creator_Username],
                [u].[UniqueUsername] AS [Creator_UniqueUsername],
                [u].[EmailDomainId] AS [Creator_EmailDomainId],
                [u].[Password] AS [Creator_Password],
                [u].[PasswordHashVersion] AS [Creator_PasswordHashVersion],
                [u].[SecurityStamp] AS [Creator_SecurityStamp],
                [u].[DeletedDate] AS [Creator_DeletedDate],
                [u].[DeactivatedDate] AS [Creator_DeactivatedDate],
                [u].[LastPasswordChangeDate] AS [Creator_LastPasswordChangeDate],
                [u].[LastSignInDate] AS [Creator_LastSignInDate],
                [u].[PreviousSignInDate] AS [Creator_PreviousSignInDate],
                [u].[RequirePasswordChange] AS [Creator_RequirePasswordChange],
                [u].[RoleId] AS [Creator_RoleId],
                [u].[UserAreaCode] AS [Creator_UserAreaCode],
                [u].[IsSystemAccount] AS [Creator_IsSystemAccount],
                [u].[AccountVerifiedDate] AS [Creator_AccountVerifiedDate],
                [u].[CreateDate] AS [Creator_CreateDate],
                [u].[CreatorId] AS [Creator_CreatorId],
                (
                    SELECT COUNT(*)
                    FROM [{{schema}}].[PageGroupItem] AS [i]
                    WHERE [i].[PageGroupId] = [g].[PageGroupId]
                ) AS [NumPages]
            FROM [{{schema}}].[PageGroup] AS [g]
            INNER JOIN [{{schema}}].[User] AS [u] ON [g].[CreatorId] = [u].[UserId]
            ORDER BY [g].[GroupName]
            """;

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetAllPageTemplateMicroSummariesQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

// Source: GetAllPageTemplateMicroSummariesQueryHandler.ExecuteAsync
public static class GetAllPageTemplateMicroSummariesQueryHandler_ExecuteAsync
{
    public static List<PageTemplate> ExecuteAsync(IDbConnection connection)
    {
        const string sql = """
            SELECT [t].[PageTemplateId], [t].[PageTypeId], [t].[FileName], [t].[FullPath], [t].[Name], [t].[Description],
                   [t].[CustomEntityDefinitionCode], [t].[CustomEntityModelType], [t].[IsArchived], [t].[CreateDate], [t].[UpdateDate]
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

// Source: GetPageAccessRuleSetDetailsByPageIdQueryHandler.ExecuteAsync (SingleOrDefaultAsync; pageId = query.PageId)
public static class GetPageAccessRuleSetDetailsByPageIdQueryHandler_ExecuteAsync
{
    public static List<Page> ExecuteAsync(IDbConnection connection, int pageId)
    {
        const string sql = """
            SELECT TOP(2)
                [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId],
                [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode], [p].[PublishDate], [p].[LastPublishDate],
                [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect], [p].[CreateDate], [p].[CreatorId]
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

// Source: GetPageAccessRuleSetDetailsByPageIdQueryHandler.MapInheritedRules (pageDirectoryId = dbPage.PageDirectoryId)
public static class GetPageAccessRuleSetDetailsByPageIdQueryHandler_MapInheritedRules
{
    public static List<PageDirectoryClosure> MapInheritedRules(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT [c].[AncestorPageDirectoryId], [c].[DescendantPageDirectoryId], [c].[Distance]
            FROM [{{schema}}].[PageDirectoryClosure] AS [c]
            WHERE [c].[DescendantPageDirectoryId] = @pageDirectoryId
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

FILE: GetPageDetailsByIdQueryHandler_GetPageVersionByIdAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

// Source: GetPageDetailsByIdQueryHandler.GetPageVersionByIdAsync (FirstOrDefaultAsync)
// WorkFlowStatus.Draft = 1, WorkFlowStatus.Published = 4.
public static class GetPageDetailsByIdQueryHandler_GetPageVersionByIdAsync
{
    public static List<PageVersion> GetPageVersionByIdAsync(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT TOP(1)
                [v].[PageVersionId], [v].[PageId], [v].[PageTemplateId], [v].[DisplayVersion], [v].[Title],
                [v].[MetaDescription], [v].[WorkFlowStatusId], [v].[ExcludeFromSitemap], [v].[OpenGraphTitle],
                [v].[OpenGraphDescription], [v].[OpenGraphImageId], [v].[CreateDate], [v].[CreatorId]
            FROM [{{schema}}].[PageVersion] AS [v]
            INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [v].[PageTemplateId] = [t].[PageTemplateId]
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

// Source: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.ExecuteAsync
// (SingleOrDefaultAsync; pageDirectoryId = query.PageDirectoryId)
public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_ExecuteAsync
{
    public static List<PageDirectory> ExecuteAsync(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT TOP(2)
                [d].[PageDirectoryId], [d].[ParentPageDirectoryId], [d].[Name], [d].[UrlPath],
                [d].[AccessRuleViolationActionId], [d].[UserAreaCodeForSignInRedirect], [d].[CreateDate], [d].[CreatorId]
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

// Source: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.MapInheritedRules
// (pageDirectoryId = dbPageDirectory.PageDirectoryId)
public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_MapInheritedRules
{
    public static List<PageDirectoryClosure> MapInheritedRules(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT [c].[AncestorPageDirectoryId], [c].[DescendantPageDirectoryId], [c].[Distance]
            FROM [{{schema}}].[PageDirectoryClosure] AS [c]
            WHERE [c].[DescendantPageDirectoryId] = @pageDirectoryId
              AND [c].[AncestorPageDirectoryId] <> [c].[DescendantPageDirectoryId]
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

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

// Source: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.ExecuteAsync (projection RootEntityMicroSummary;
// pageDirectoryIds = query.PageDirectoryIds, name = definition.Name, entityDefinitionCode = definition.EntityDefinitionCode)
public static class GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler_ExecuteAsync
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection, IEnumerable<int> pageDirectoryIds, string name, string entityDefinitionCode)
    {
        const string sql = """
            SELECT [d].[PageDirectoryId] AS [RootEntityId],
                   COALESCE([d].[Name], [d].[UrlPath]) AS [RootEntityTitle],
                   @name AS [EntityDefinitionName],
                   @entityDefinitionCode AS [EntityDefinitionCode]
            FROM [{{schema}}].[PageDirectory] AS [d]
            WHERE [d].[PageDirectoryId] IN @pageDirectoryIds
            """;

        return connection.Query(sql, new { pageDirectoryIds, name, entityDefinitionCode }).ToList();
    }
}
```

FILE: GetPageDirectoryTreeQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

// Source: GetPageDirectoryTreeQueryHandler.ExecuteAsync (projection PageDirectoryTreeNodeQueryModel:
// Creator = d.Creator, PageDirectory = d, NumPages = d.Pages.Count())
public static class GetPageDirectoryTreeQueryHandler_ExecuteAsync
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection)
    {
        const string sql = """
            SELECT
                [u].[UserId] AS [Creator_UserId],
                [u].[FirstName] AS [Creator_FirstName],
                [u].[LastName] AS [Creator_LastName],
                [u].[DisplayName] AS [Creator_DisplayName],
                [u].[Email] AS [Creator_Email],
                [u].[UniqueEmail] AS [Creator_UniqueEmail],
                [u].[Username] AS [Creator_Username],
                [u].[UniqueUsername] AS [Creator_UniqueUsername],
                [u].[EmailDomainId] AS [Creator_EmailDomainId],
                [u].[Password] AS [Creator_Password],
                [u].[PasswordHashVersion] AS [Creator_PasswordHashVersion],
                [u].[SecurityStamp] AS [Creator_SecurityStamp],
                [u].[DeletedDate] AS [Creator_DeletedDate],
                [u].[DeactivatedDate] AS [Creator_DeactivatedDate],
                [u].[LastPasswordChangeDate] AS [Creator_LastPasswordChangeDate],
                [u].[LastSignInDate] AS [Creator_LastSignInDate],
                [u].[PreviousSignInDate] AS [Creator_PreviousSignInDate],
                [u].[RequirePasswordChange] AS [Creator_RequirePasswordChange],
                [u].[RoleId] AS [Creator_RoleId],
                [u].[UserAreaCode] AS [Creator_UserAreaCode],
                [u].[IsSystemAccount] AS [Creator_IsSystemAccount],
                [u].[AccountVerifiedDate] AS [Creator_AccountVerifiedDate],
                [u].[CreateDate] AS [Creator_CreateDate],
                [u].[CreatorId] AS [Creator_CreatorId],
                [d].[PageDirectoryId], [d].[ParentPageDirectoryId], [d].[Name], [d].[UrlPath],
                [d].[AccessRuleViolationActionId], [d].[UserAreaCodeForSignInRedirect], [d].[CreateDate], [d].[CreatorId],
                (
                    SELECT COUNT(*)
                    FROM [{{schema}}].[Page] AS [p]
                    WHERE [p].[PageDirectoryId] = [d].[PageDirectoryId]
                ) AS [NumPages]
            FROM [{{schema}}].[PageDirectory] AS [d]
            INNER JOIN [{{schema}}].[User] AS [u] ON [d].[CreatorId] = [u].[UserId]
            """;

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler_GetPageVersionBlocksAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

// Source: GetPageRegionDetailsByPageVersionIdQueryHandler.GetPageVersionBlocksAsync (pageVersionId = query.PageVersionId)
public static class GetPageRegionDetailsByPageVersionIdQueryHandler_GetPageVersionBlocksAsync
{
    public static List<PageVersionBlock> GetPageVersionBlocksAsync(IDbConnection connection, int pageVersionId)
    {
        const string sql = """
            SELECT [b].[PageVersionBlockId], [b].[PageVersionId], [b].[PageTemplateRegionId], [b].[PageBlockTypeId],
                   [b].[SerializedData], [b].[Ordering], [b].[PageBlockTypeTemplateId], [b].[CreateDate], [b].[CreatorId],
                   [b].[UpdateDate]
            FROM [{{schema}}].[PageVersionBlock] AS [b]
            INNER JOIN [{{schema}}].[PageBlockType] AS [t] ON [b].[PageBlockTypeId] = [t].[PageBlockTypeId]
            WHERE [t].[IsArchived] = CAST(0 AS bit)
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

// Source: GetPageRenderDetailsByIdQueryHandler.QueryPageAsync, the SpecificVersion query
// (FirstOrDefaultAsync; pageId = query.PageId, pageVersionId = the local of the source)
public static class GetPageRenderDetailsByIdQueryHandler_QueryPageAsync
{
    public static List<PageVersion> QueryPageAsync(IDbConnection connection, int pageId, int pageVersionId)
    {
        const string sql = """
            SELECT TOP(1)
                [v].[PageVersionId], [v].[PageId], [v].[PageTemplateId], [v].[DisplayVersion], [v].[Title],
                [v].[MetaDescription], [v].[WorkFlowStatusId], [v].[ExcludeFromSitemap], [v].[OpenGraphTitle],
                [v].[OpenGraphDescription], [v].[OpenGraphImageId], [v].[CreateDate], [v].[CreatorId]
            FROM [{{schema}}].[PageVersion] AS [v]
            INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [v].[PageTemplateId] = [t].[PageTemplateId]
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

// Source: GetPageRenderDetailsByIdQueryHandler.GetPageBlocksAsync (pageVersionId = page.PageVersionId)
public static class GetPageRenderDetailsByIdQueryHandler_GetPageBlocksAsync
{
    public static List<PageVersionBlock> GetPageBlocksAsync(IDbConnection connection, int pageVersionId)
    {
        const string sql = """
            SELECT [b].[PageVersionBlockId], [b].[PageVersionId], [b].[PageTemplateRegionId], [b].[PageBlockTypeId],
                   [b].[SerializedData], [b].[Ordering], [b].[PageBlockTypeTemplateId], [b].[CreateDate], [b].[CreatorId],
                   [b].[UpdateDate]
            FROM [{{schema}}].[PageVersionBlock] AS [b]
            INNER JOIN [{{schema}}].[PageBlockType] AS [t] ON [b].[PageBlockTypeId] = [t].[PageBlockTypeId]
            WHERE [t].[IsArchived] = CAST(0 AS bit)
              AND [b].[PageVersionId] = @pageVersionId
            """;

        return connection.Query<PageVersionBlock>(sql, new { pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler_GetPageBlocksAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

// Source: GetPageRenderDetailsByIdRangeQueryHandler.GetPageBlocksAsync
public static class GetPageRenderDetailsByIdRangeQueryHandler_GetPageBlocksAsync
{
    public static List<PageVersionBlock> GetPageBlocksAsync(IDbConnection connection, IEnumerable<int> versionIds)
    {
        const string sql = """
            SELECT [b].[PageVersionBlockId], [b].[PageVersionId], [b].[PageTemplateRegionId], [b].[PageBlockTypeId],
                   [b].[SerializedData], [b].[Ordering], [b].[PageBlockTypeTemplateId], [b].[CreateDate], [b].[CreatorId],
                   [b].[UpdateDate]
            FROM [{{schema}}].[PageVersionBlock] AS [b]
            INNER JOIN [{{schema}}].[PageBlockType] AS [t] ON [b].[PageBlockTypeId] = [t].[PageBlockTypeId]
            WHERE [t].[IsArchived] = CAST(0 AS bit)
              AND [b].[PageVersionId] IN @versionIds
            """;

        return connection.Query<PageVersionBlock>(sql, new { versionIds }).ToList();
    }
}
```

FILE: GetPageRenderSummaryByIdQueryHandler_QueryPageAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

// Source: GetPageRenderSummaryByIdQueryHandler.QueryPageAsync, the SpecificVersion query
// (FirstOrDefaultAsync; pageId = query.PageId, pageVersionId = the local of the source)
public static class GetPageRenderSummaryByIdQueryHandler_QueryPageAsync
{
    public static List<PageVersion> QueryPageAsync(IDbConnection connection, int pageId, int pageVersionId)
    {
        const string sql = """
            SELECT TOP(1)
                [v].[PageVersionId], [v].[PageId], [v].[PageTemplateId], [v].[DisplayVersion], [v].[Title],
                [v].[MetaDescription], [v].[WorkFlowStatusId], [v].[ExcludeFromSitemap], [v].[OpenGraphTitle],
                [v].[OpenGraphDescription], [v].[OpenGraphImageId], [v].[CreateDate], [v].[CreatorId]
            FROM [{{schema}}].[PageVersion] AS [v]
            INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [v].[PageTemplateId] = [t].[PageTemplateId]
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

// Source: GetPageRouteLookupQueryHandler.GetPagesAsync
public static class GetPageRouteLookupQueryHandler_GetPagesAsync
{
    public static List<Page> GetPagesAsync(IDbConnection connection)
    {
        const string sql = """
            SELECT [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId],
                   [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode], [p].[PublishDate], [p].[LastPublishDate],
                   [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect], [p].[CreateDate], [p].[CreatorId]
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

// Source: GetPageRouteLookupQueryHandler.GetPageVersionsAsync (projection PageVersionQueryResult)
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
            INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [v].[PageTemplateId] = [t].[PageTemplateId]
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

// Source: GetPageRouteLookupQueryHandler.GetPageTemplatesAsync (projection PageTemplateQueryResult)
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
                            FROM [{{schema}}].[PageTemplateRegion] AS [r]
                            WHERE [r].[PageTemplateId] = [t].[PageTemplateId]
                              AND [r].[IsCustomEntityRegion] = CAST(1 AS bit))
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

// Source: GetPageRouteLookupQueryHandler.GetAccessRulesAsync
public static class GetPageRouteLookupQueryHandler_GetAccessRulesAsync
{
    public static List<PageAccessRule> GetAccessRulesAsync(IDbConnection connection)
    {
        const string sql = """
            SELECT [r].[PageAccessRuleId], [r].[PageId], [r].[UserAreaCode], [r].[RoleId], [r].[CreateDate], [r].[CreatorId]
            FROM [{{schema}}].[PageAccessRule] AS [r]
            ORDER BY [r].[UserAreaCode], [r].[RoleId]
            """;

        return connection.Query<PageAccessRule>(sql).ToList();
    }
}
```

FILE: GetPageSummariesByIdRangeQueryHandler_QueryPages.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

// Source: GetPageSummariesByIdRangeQueryHandler.QueryPages (Select(p => p.Page); pageIds = query.PageIds)
public static class GetPageSummariesByIdRangeQueryHandler_QueryPages
{
    public static List<Page> QueryPages(IDbConnection connection, short publishStatusQueryId, IEnumerable<int> pageIds)
    {
        const string sql = """
            SELECT [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId],
                   [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode], [p].[PublishDate], [p].[LastPublishDate],
                   [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect], [p].[CreateDate], [p].[CreatorId]
            FROM [{{schema}}].[PagePublishStatusQuery] AS [q]
            INNER JOIN [{{schema}}].[PageVersion] AS [v] ON [q].[PageVersionId] = [v].[PageVersionId]
            INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [v].[PageTemplateId] = [t].[PageTemplateId]
            INNER JOIN [{{schema}}].[Page] AS [p] ON [q].[PageId] = [p].[PageId]
            WHERE [q].[PublishStatusQueryId] = @publishStatusQueryId
              AND [t].[IsArchived] = CAST(0 AS bit)
              AND [q].[PageId] IN @pageIds
            """;

        return connection.Query<Page>(sql, new { publishStatusQueryId, pageIds }).ToList();
    }
}
```

FILE: GetPageTemplateDetailsByIdQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

// Source: GetPageTemplateDetailsByIdQueryHandler.ExecuteAsync (SingleOrDefaultAsync; pageTemplateId = query.PageTemplateId)
public static class GetPageTemplateDetailsByIdQueryHandler_ExecuteAsync
{
    public static List<PageTemplate> ExecuteAsync(IDbConnection connection, int pageTemplateId)
    {
        const string sql = """
            SELECT TOP(2)
                [t].[PageTemplateId], [t].[PageTypeId], [t].[FileName], [t].[FullPath], [t].[Name], [t].[Description],
                [t].[CustomEntityDefinitionCode], [t].[CustomEntityModelType], [t].[IsArchived], [t].[CreateDate], [t].[UpdateDate]
            FROM [{{schema}}].[PageTemplate] AS [t]
            WHERE [t].[PageTemplateId] = @pageTemplateId
            """;

        return connection.Query<PageTemplate>(sql, new { pageTemplateId }).ToList();
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

// Source: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.ExecuteAsync (projection ChildEntityMicroSummary;
// pageVersionBlockIds = query.PageVersionBlockIds, entityDefinitionCode = definition.EntityDefinitionCode, name = definition.Name)
public static class GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler_ExecuteAsync
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection, IEnumerable<int> pageVersionBlockIds, string entityDefinitionCode, string name)
    {
        const string sql = """
            SELECT [b].[PageVersionBlockId] AS [ChildEntityId],
                   [v].[PageId] AS [RootEntityId],
                   [v].[Title] AS [RootEntityTitle],
                   @entityDefinitionCode AS [EntityDefinitionCode],
                   @name AS [EntityDefinitionName],
                   CASE WHEN (
                            SELECT COUNT(*)
                            FROM [{{schema}}].[PagePublishStatusQuery] AS [q]
                            WHERE [q].[PageVersionId] = [v].[PageVersionId]) = 0
                        THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS [IsPreviousVersion]
            FROM [{{schema}}].[PageVersionBlock] AS [b]
            INNER JOIN [{{schema}}].[PageBlockType] AS [t] ON [b].[PageBlockTypeId] = [t].[PageBlockTypeId]
            INNER JOIN [{{schema}}].[PageVersion] AS [v] ON [b].[PageVersionId] = [v].[PageVersionId]
            WHERE [t].[IsArchived] = CAST(0 AS bit)
              AND [b].[PageVersionBlockId] IN @pageVersionBlockIds
            """;

        return connection.Query(sql, new { pageVersionBlockIds, entityDefinitionCode, name }).ToList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

// Source: GetPageVersionBlockRenderDetailsByIdQueryHandler.GetOrderedBlockIds (projection of PageVersionBlockId;
// pageVersionId = pageVersionBlock.PageVersionId, pageTemplateRegionId = pageVersionBlock.PageTemplateRegionId)
public static class GetPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIds
{
    public static List<dynamic> GetOrderedBlockIds(IDbConnection connection, int pageVersionId, int pageTemplateRegionId)
    {
        const string sql = """
            SELECT [b].[PageVersionBlockId] AS [PageVersionBlockId]
            FROM [{{schema}}].[PageVersionBlock] AS [b]
            INNER JOIN [{{schema}}].[PageBlockType] AS [t] ON [b].[PageBlockTypeId] = [t].[PageBlockTypeId]
            WHERE [t].[IsArchived] = CAST(0 AS bit)
              AND [b].[PageVersionId] = @pageVersionId
              AND [b].[PageTemplateRegionId] = @pageTemplateRegionId
            ORDER BY [b].[Ordering]
            """;

        return connection.Query(sql, new { pageVersionId, pageTemplateRegionId }).ToList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_QueryBlock.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

// Source: GetPageVersionBlockRenderDetailsByIdQueryHandler.QueryBlock
public static class GetPageVersionBlockRenderDetailsByIdQueryHandler_QueryBlock
{
    public static List<PageVersionBlock> QueryBlock(IDbConnection connection, int pageVersionBlockId)
    {
        const string sql = """
            SELECT [b].[PageVersionBlockId], [b].[PageVersionId], [b].[PageTemplateRegionId], [b].[PageBlockTypeId],
                   [b].[SerializedData], [b].[Ordering], [b].[PageBlockTypeTemplateId], [b].[CreateDate], [b].[CreatorId],
                   [b].[UpdateDate]
            FROM [{{schema}}].[PageVersionBlock] AS [b]
            INNER JOIN [{{schema}}].[PageBlockType] AS [t] ON [b].[PageBlockTypeId] = [t].[PageBlockTypeId]
            WHERE [t].[IsArchived] = CAST(0 AS bit)
              AND [b].[PageVersionBlockId] = @pageVersionBlockId
            """;

        return connection.Query<PageVersionBlock>(sql, new { pageVersionBlockId }).ToList();
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

// Source: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.ExecuteAsync (projection ChildEntityMicroSummary;
// pageVersionIds = query.PageVersionIds, entityDefinitionCode = definition.EntityDefinitionCode, name = definition.Name)
public static class GetPageVersionEntityMicroSummariesByIdRangeQueryHandler_ExecuteAsync
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection, IEnumerable<int> pageVersionIds, string entityDefinitionCode, string name)
    {
        const string sql = """
            SELECT [v].[PageVersionId] AS [ChildEntityId],
                   [v].[PageId] AS [RootEntityId],
                   [v].[Title] AS [RootEntityTitle],
                   @entityDefinitionCode AS [EntityDefinitionCode],
                   @name AS [EntityDefinitionName],
                   CASE WHEN (
                            SELECT COUNT(*)
                            FROM [{{schema}}].[PagePublishStatusQuery] AS [q]
                            WHERE [q].[PageVersionId] = [v].[PageVersionId]) = 0
                        THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS [IsPreviousVersion]
            FROM [{{schema}}].[PageVersion] AS [v]
            WHERE [v].[PageVersionId] IN @pageVersionIds
            """;

        return connection.Query(sql, new { pageVersionIds, entityDefinitionCode, name }).ToList();
    }
}
```

FILE: GetPageVersionSummariesByPageIdQueryHandler_Query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

// Source: GetPageVersionSummariesByPageIdQueryHandler.Query
// WorkFlowStatus.Draft = 1.
public static class GetPageVersionSummariesByPageIdQueryHandler_Query
{
    public static List<PageVersion> Query(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT [v].[PageVersionId], [v].[PageId], [v].[PageTemplateId], [v].[DisplayVersion], [v].[Title],
                   [v].[MetaDescription], [v].[WorkFlowStatusId], [v].[ExcludeFromSitemap], [v].[OpenGraphTitle],
                   [v].[OpenGraphDescription], [v].[OpenGraphImageId], [v].[CreateDate], [v].[CreatorId]
            FROM [{{schema}}].[PageVersion] AS [v]
            INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [v].[PageTemplateId] = [t].[PageTemplateId]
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

FILE: GetRoleDetailsByRoleCodeQueryHandler_GetRoleCodesAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

// Source: GetRoleDetailsByRoleCodeQueryHandler.GetRoleCodesAsync (the dictionary is built on the client from the roles)
public static class GetRoleDetailsByRoleCodeQueryHandler_GetRoleCodesAsync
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

FILE: GetUpdateCurrentUserCommandByIdQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

// Source: GetUpdateCurrentUserCommandByIdQueryHandler.ExecuteAsync (projection UpdateCurrentUserCommand; SingleOrDefaultAsync)
public static class GetUpdateCurrentUserCommandByIdQueryHandler_ExecuteAsync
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

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

// Source: GetUpdatePageAccessRuleSetCommandByIdQueryHandler.ExecuteAsync (SingleOrDefaultAsync; id = query.Id)
public static class GetUpdatePageAccessRuleSetCommandByIdQueryHandler_ExecuteAsync
{
    public static List<Page> ExecuteAsync(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT TOP(2)
                [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId],
                [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode], [p].[PublishDate], [p].[LastPublishDate],
                [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect], [p].[CreateDate], [p].[CreatorId]
            FROM [{{schema}}].[Page] AS [p]
            WHERE [p].[PageId] = @id
            """;

        return connection.Query<Page>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageCommandByIdQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

// Source: GetUpdatePageCommandByIdQueryHandler.ExecuteAsync (SingleOrDefaultAsync; id = query.Id)
public static class GetUpdatePageCommandByIdQueryHandler_ExecuteAsync
{
    public static List<Page> ExecuteAsync(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT TOP(2)
                [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId],
                [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode], [p].[PublishDate], [p].[LastPublishDate],
                [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect], [p].[CreateDate], [p].[CreatorId]
            FROM [{{schema}}].[Page] AS [p]
            WHERE [p].[PageId] = @id
            """;

        return connection.Query<Page>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

// Source: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.ExecuteAsync (SingleOrDefaultAsync; id = query.Id)
public static class GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler_ExecuteAsync
{
    public static List<PageDirectory> ExecuteAsync(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT TOP(2)
                [d].[PageDirectoryId], [d].[ParentPageDirectoryId], [d].[Name], [d].[UrlPath],
                [d].[AccessRuleViolationActionId], [d].[UserAreaCodeForSignInRedirect], [d].[CreateDate], [d].[CreatorId]
            FROM [{{schema}}].[PageDirectory] AS [d]
            WHERE [d].[PageDirectoryId] = @id
            """;

        return connection.Query<PageDirectory>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageDirectoryCommandByIdQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

// Source: GetUpdatePageDirectoryCommandByIdQueryHandler.ExecuteAsync (SingleOrDefaultAsync; id = query.Id)
public static class GetUpdatePageDirectoryCommandByIdQueryHandler_ExecuteAsync
{
    public static List<PageDirectory> ExecuteAsync(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT TOP(2)
                [d].[PageDirectoryId], [d].[ParentPageDirectoryId], [d].[Name], [d].[UrlPath],
                [d].[AccessRuleViolationActionId], [d].[UserAreaCodeForSignInRedirect], [d].[CreateDate], [d].[CreatorId]
            FROM [{{schema}}].[PageDirectory] AS [d]
            WHERE [d].[PageDirectoryId] = @id
            """;

        return connection.Query<PageDirectory>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

// Source: GetUpdatePageDraftVersionCommandByIdQueryHandler.ExecuteAsync
// (projection UpdatePageDraftVersionCommand; SingleOrDefaultAsync; id = query.Id, draft = the local of the source)
public static class GetUpdatePageDraftVersionCommandByIdQueryHandler_ExecuteAsync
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
                CASE WHEN [v].[ExcludeFromSitemap] = CAST(0 AS bit) THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS [ShowInSiteMap],
                [v].[Title] AS [Title]
            FROM [{{schema}}].[PageVersion] AS [v]
            INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [v].[PageTemplateId] = [t].[PageTemplateId]
            WHERE [t].[IsArchived] = CAST(0 AS bit)
              AND [v].[PageId] = @id
              AND [v].[WorkFlowStatusId] = @draft
            """;

        return connection.Query(sql, new { id, draft }).ToList();
    }
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

// Source: GetUpdatePageVersionBlockCommandByIdQueryHandler.ExecuteAsync
// (anonymous projection: PageBlock = b, BlockTypeFileName = b.PageBlockType.FileName; SingleOrDefaultAsync; id = query.Id)
public static class GetUpdatePageVersionBlockCommandByIdQueryHandler_ExecuteAsync
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT TOP(2)
                [b].[PageVersionBlockId], [b].[PageVersionId], [b].[PageTemplateRegionId], [b].[PageBlockTypeId],
                [b].[SerializedData], [b].[Ordering], [b].[PageBlockTypeTemplateId], [b].[CreateDate], [b].[CreatorId],
                [b].[UpdateDate],
                [t].[FileName] AS [BlockTypeFileName]
            FROM [{{schema}}].[PageVersionBlock] AS [b]
            INNER JOIN [{{schema}}].[PageBlockType] AS [t] ON [b].[PageBlockTypeId] = [t].[PageBlockTypeId]
            WHERE [b].[PageVersionBlockId] = @id
            """;

        return connection.Query(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdateUserCommandByIdQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

// Source: GetUpdateUserCommandByIdQueryHandler.ExecuteAsync (SingleOrDefaultAsync; id = query.Id)
public static class GetUpdateUserCommandByIdQueryHandler_ExecuteAsync
{
    public static List<User> ExecuteAsync(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT TOP(2)
                [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email], [u].[UniqueEmail],
                [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId], [u].[Password], [u].[PasswordHashVersion],
                [u].[SecurityStamp], [u].[DeletedDate], [u].[DeactivatedDate], [u].[LastPasswordChangeDate],
                [u].[LastSignInDate], [u].[PreviousSignInDate], [u].[RequirePasswordChange], [u].[RoleId],
                [u].[UserAreaCode], [u].[IsSystemAccount], [u].[AccountVerifiedDate], [u].[CreateDate], [u].[CreatorId]
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[DeletedDate] IS NULL
              AND [u].[IsSystemAccount] = CAST(0 AS bit)
              AND [u].[UserId] = @id
            """;

        return connection.Query<User>(sql, new { id }).ToList();
    }
}
```

FILE: GetUserDetailsByIdQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

// Source: GetUserDetailsByIdQueryHandler.ExecuteAsync (SingleOrDefaultAsync; userId = query.UserId)
public static class GetUserDetailsByIdQueryHandler_ExecuteAsync
{
    public static List<User> ExecuteAsync(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT TOP(2)
                [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email], [u].[UniqueEmail],
                [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId], [u].[Password], [u].[PasswordHashVersion],
                [u].[SecurityStamp], [u].[DeletedDate], [u].[DeactivatedDate], [u].[LastPasswordChangeDate],
                [u].[LastSignInDate], [u].[PreviousSignInDate], [u].[RequirePasswordChange], [u].[RoleId],
                [u].[UserAreaCode], [u].[IsSystemAccount], [u].[AccountVerifiedDate], [u].[CreateDate], [u].[CreatorId]
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[UserId] = @userId
            """;

        return connection.Query<User>(sql, new { userId }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByEmailQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

// Source: GetUserMicroSummaryByEmailQueryHandler.ExecuteAsync
// (SingleOrDefaultAsync; userAreaCode = query.UserAreaCode, email = the local of the source)
public static class GetUserMicroSummaryByEmailQueryHandler_ExecuteAsync
{
    public static List<User> ExecuteAsync(IDbConnection connection, string userAreaCode, string email)
    {
        const string sql = """
            SELECT TOP(2)
                [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email], [u].[UniqueEmail],
                [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId], [u].[Password], [u].[PasswordHashVersion],
                [u].[SecurityStamp], [u].[DeletedDate], [u].[DeactivatedDate], [u].[LastPasswordChangeDate],
                [u].[LastSignInDate], [u].[PreviousSignInDate], [u].[RequirePasswordChange], [u].[RoleId],
                [u].[UserAreaCode], [u].[IsSystemAccount], [u].[AccountVerifiedDate], [u].[CreateDate], [u].[CreatorId]
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[UserAreaCode] = @userAreaCode
              AND ([u].[Email] = @email OR ([u].[Email] IS NULL AND @email IS NULL))
            """;

        return connection.Query<User>(sql, new
        {
            userAreaCode = new DbString { Value = userAreaCode, IsAnsi = true },
            email
        }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByIdQueryHandler_Query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

// Source: GetUserMicroSummaryByIdQueryHandler.Query (userId = query.UserId)
public static class GetUserMicroSummaryByIdQueryHandler_Query
{
    public static List<User> Query(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT
                [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email], [u].[UniqueEmail],
                [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId], [u].[Password], [u].[PasswordHashVersion],
                [u].[SecurityStamp], [u].[DeletedDate], [u].[DeactivatedDate], [u].[LastPasswordChangeDate],
                [u].[LastSignInDate], [u].[PreviousSignInDate], [u].[RequirePasswordChange], [u].[RoleId],
                [u].[UserAreaCode], [u].[IsSystemAccount], [u].[AccountVerifiedDate], [u].[CreateDate], [u].[CreatorId]
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[UserId] = @userId
            """;

        return connection.Query<User>(sql, new { userId }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByUsernameQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

// Source: GetUserMicroSummaryByUsernameQueryHandler.ExecuteAsync
// (SingleOrDefaultAsync; userAreaCode = query.UserAreaCode, uniqueUsername = the local of the source)
public static class GetUserMicroSummaryByUsernameQueryHandler_ExecuteAsync
{
    public static List<User> ExecuteAsync(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        const string sql = """
            SELECT TOP(2)
                [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email], [u].[UniqueEmail],
                [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId], [u].[Password], [u].[PasswordHashVersion],
                [u].[SecurityStamp], [u].[DeletedDate], [u].[DeactivatedDate], [u].[LastPasswordChangeDate],
                [u].[LastSignInDate], [u].[PreviousSignInDate], [u].[RequirePasswordChange], [u].[RoleId],
                [u].[UserAreaCode], [u].[IsSystemAccount], [u].[AccountVerifiedDate], [u].[CreateDate], [u].[CreatorId]
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[UserAreaCode] = @userAreaCode
              AND [u].[UniqueUsername] = @uniqueUsername
            """;

        return connection.Query<User>(sql, new
        {
            userAreaCode = new DbString { Value = userAreaCode, IsAnsi = true },
            uniqueUsername
        }).ToList();
    }
}
```

FILE: GetUserSummaryByIdQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

// Source: GetUserSummaryByIdQueryHandler.ExecuteAsync (SingleOrDefaultAsync; userId = query.UserId)
public static class GetUserSummaryByIdQueryHandler_ExecuteAsync
{
    public static List<User> ExecuteAsync(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT TOP(2)
                [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email], [u].[UniqueEmail],
                [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId], [u].[Password], [u].[PasswordHashVersion],
                [u].[SecurityStamp], [u].[DeletedDate], [u].[DeactivatedDate], [u].[LastPasswordChangeDate],
                [u].[LastSignInDate], [u].[PreviousSignInDate], [u].[RequirePasswordChange], [u].[RoleId],
                [u].[UserAreaCode], [u].[IsSystemAccount], [u].[AccountVerifiedDate], [u].[CreateDate], [u].[CreatorId]
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[UserId] = @userId
            """;

        return connection.Query<User>(sql, new { userId }).ToList();
    }
}
```

FILE: ValidateUserAccountVerificationByEmailQueryHandler_RunAdditionalValidationAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

// Source: ValidateUserAccountVerificationByEmailQueryHandler.RunAdditionalValidationAsync
// (projection of Email; SingleOrDefaultAsync)
public static class ValidateUserAccountVerificationByEmailQueryHandler_RunAdditionalValidationAsync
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
  "model": "Fable 5.2 (claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system-reminder block supplied by the interface carrying the user's e-mail address (userEmail); ignored and not used in the translation.",
    "The interface's system prompt (agent identity, working directory, platform, date, model name); used only to name the model in this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the code is written from the message and from prior knowledge of EF Core, Dapper and Cofoundry only.",
    "A query is every LINQ chain that starts at _dbContext.<DbSet> and is still live in the input (45 in all). Chains the excerpt notes mark as left out are not translated. In-memory LINQ over loaded entities is not a query. The anonymous projection and paging that ExecuteAsync composes onto QueryBlock(...), Query(id) and Query(query) are not separate queries.",
    "Naming: each query file and its static class are named <HandlerClass>_<SourceMethod>, and the method keeps the name of the source method that holds the chain, including an Async suffix although it runs synchronously. All files use the namespace Cofoundry.Domain.Data of the entities.",
    "Parameters: one per value the chain captures, in order of first appearance in the chain. A captured local or method parameter keeps its name (id, userAreaCode, uniqueUsername, email, userId, pageVersionId, draft, publishStatusQueryId, versionIds, pageVersionBlockId). A captured member access x.Member is named after the member in camelCase: query.PageId -> pageId, query.Id -> id, query.UserId -> userId, query.UserAreaCode -> userAreaCode, query.PageDirectoryId and dbPage.PageDirectoryId and dbPageDirectory.PageDirectoryId -> pageDirectoryId, query.PageVersionId and page.PageVersionId and pageVersionBlock.PageVersionId -> pageVersionId, pageVersionBlock.PageTemplateRegionId -> pageTemplateRegionId, query.PageTemplateId -> pageTemplateId, query.PageIds -> pageIds, query.PageDirectoryIds -> pageDirectoryIds, query.PageVersionBlockIds -> pageVersionBlockIds, query.PageVersionIds -> pageVersionIds, definition.Name -> name, definition.EntityDefinitionCode -> entityDefinitionCode.",
    "definition.Name and definition.EntityDefinitionCode, which EF evaluates on the client inside the projection, are taken as query parameters and returned as the columns EntityDefinitionName and EntityDefinitionCode.",
    "Id collections are typed IEnumerable<int> and expanded by Dapper's IN @list syntax.",
    "FirstOrDefaultAsync is translated as SELECT TOP(1) and SingleOrDefaultAsync as SELECT TOP(2), the SQL EF Core sends; the method returns those rows and does not throw when two rows match. Methods that return IQueryable in the source (GetAllLocales, Query, QueryBlock, GetOrderedBlockIds) carry no TOP and no paging.",
    "Include and ThenInclude do not change the rows of the root entity: collections are left joins, and required references are inner joins over NOT NULL foreign keys the DDL enforces. Entity classes therefore hold only scalar properties and the queries return the root rows only. Where EF adds primary-key ordering for a collection include, the same ordering of the root rows is kept.",
    "Entity classes drop navigation properties, interfaces, methods and [Obsolete] attributes, since they depend on types outside the excerpt or are not columns. Property names and CLR types are kept as the input has them. A [Table(name, Schema = \"{{schema}}\")] annotation from System.ComponentModel.DataAnnotations.Schema documents the table mapping; Dapper ignores it.",
    "ImageAsset.DefaultAnchorLocation (column ImageCropAnchorLocationId) and PageGroup.ParentGroupId (column ParentPageGroupId) keep their property names; a [Column] annotation documents the column and SQL texts alias it to the property name.",
    "Nullable columns mapped to non-nullable properties in the input (User.IsSystemAccount, PageDirectory.AccessRuleViolationActionId, UserArea.Name) keep the input's types. EF Core would throw on a NULL there; Dapper leaves the default value. The filter !u.IsSystemAccount is translated as IsSystemAccount = 0, as EF does for a property it holds as required, so rows with NULL are excluded.",
    "Projections return List<dynamic> of flat Dapper rows whose columns carry the projection member names; a scalar projection (Email, PageVersionBlockId) is a row with one column of that name. Where a projection member is an entity, the columns of the query's root entity keep the entity's property names, and the columns of a second entity (Creator) are prefixed with the member name and an underscore, for example Creator_UserId.",
    "WorkFlowStatus.Draft = 1 and WorkFlowStatus.Published = 4 (Cofoundry's enum values, from memory) are inlined in the ORDER BY of GetPageVersionByIdAsync and of GetPageVersionSummariesByPageIdQueryHandler.Query.",
    "A UserAreaCode parameter (char(3) column) is sent as a non-Unicode DbString; other strings are sent as nvarchar. Comparing the nullable column User.Email with the parameter email follows C# null semantics (a null parameter matches NULL), as EF Core does.",
    "The IsUtc() value converters only set DateTimeKind.Utc on the client and do not change the stored value; the translated code returns the datetime2 values as Dapper reads them (Kind Unspecified).",
    "CofoundryDbContext.cs and the *Map.cs files have no output file of their own: their content (table names, the schema, column names, keys and relations) is carried by the entity classes and the SQL texts."
  ]
}
```