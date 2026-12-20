FILE: EmailDomain.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Maps the table [{{schema}}].[EmailDomain].
/// </summary>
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

/// <summary>
/// Maps the table [{{schema}}].[ImageAsset]. The property DefaultAnchorLocation
/// reads the column ImageCropAnchorLocationId (alias it in SQL:
/// [ImageCropAnchorLocationId] AS [DefaultAnchorLocation]).
/// </summary>
public class ImageAsset
{
    public int ImageAssetId { get; set; }

    public string FileName { get; set; } = string.Empty;

    public string FileNameOnDisk { get; set; } = string.Empty;

    public string FileExtension { get; set; } = string.Empty;

    public string VerificationToken { get; set; } = string.Empty;

    public int WidthInPixels { get; set; }

    public int HeightInPixels { get; set; }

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
namespace Cofoundry.Domain.Data;

/// <summary>
/// Maps the table [{{schema}}].[ImageAssetGroup].
/// </summary>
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

/// <summary>
/// Maps the table [{{schema}}].[ImageAssetGroupItem].
/// </summary>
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

/// <summary>
/// Maps the table [{{schema}}].[ImageAssetTag].
/// </summary>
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

/// <summary>
/// Maps the table [{{schema}}].[Locale].
/// </summary>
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

/// <summary>
/// Maps the table [{{schema}}].[Page].
/// </summary>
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
namespace Cofoundry.Domain.Data;

/// <summary>
/// Maps the table [{{schema}}].[PageAccessRule].
/// </summary>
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

/// <summary>
/// Maps the table [{{schema}}].[PageBlockType].
/// </summary>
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

/// <summary>
/// Maps the table [{{schema}}].[PageBlockTypeTemplate].
/// </summary>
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

/// <summary>
/// Maps the table [{{schema}}].[PageDirectory].
/// </summary>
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

FILE: PageDirectoryAccessRule.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Maps the table [{{schema}}].[PageDirectoryAccessRule].
/// </summary>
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

/// <summary>
/// Maps the table [{{schema}}].[PageDirectoryClosure].
/// </summary>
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

/// <summary>
/// Maps the table [{{schema}}].[PageDirectoryLocale].
/// </summary>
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

/// <summary>
/// Maps the table [{{schema}}].[PageDirectoryPath].
/// </summary>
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

/// <summary>
/// Maps the table [{{schema}}].[PageGroup]. The property ParentGroupId reads the
/// column ParentPageGroupId (alias it in SQL: [ParentPageGroupId] AS [ParentGroupId]).
/// </summary>
public class PageGroup
{
    public int PageGroupId { get; set; }

    public string GroupName { get; set; } = string.Empty;

    public int? ParentGroupId { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
}
```

FILE: PageGroupItem.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Maps the table [{{schema}}].[PageGroupItem].
/// </summary>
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

/// <summary>
/// Maps the table [{{schema}}].[PagePublishStatusQuery].
/// </summary>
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

/// <summary>
/// Maps the table [{{schema}}].[PageTag].
/// </summary>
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

/// <summary>
/// Maps the table [{{schema}}].[PageTemplate].
/// </summary>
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

/// <summary>
/// Maps the table [{{schema}}].[PageTemplateRegion].
/// </summary>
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

/// <summary>
/// Maps the table [{{schema}}].[PageVersion].
/// </summary>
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

/// <summary>
/// Maps the table [{{schema}}].[PageVersionBlock].
/// </summary>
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

/// <summary>
/// Maps the table [{{schema}}].[Permission].
/// </summary>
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

/// <summary>
/// Maps the table [{{schema}}].[Role].
/// </summary>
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

/// <summary>
/// Maps the table [{{schema}}].[RolePermission].
/// </summary>
public class RolePermission
{
    public int RoleId { get; set; }

    public int PermissionId { get; set; }
}
```

FILE: Tag.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Maps the table [{{schema}}].[Tag].
/// </summary>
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

/// <summary>
/// Maps the table [{{schema}}].[User].
/// </summary>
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

/// <summary>
/// Maps the table [{{schema}}].[UserArea].
/// </summary>
public class UserArea
{
    public string UserAreaCode { get; set; } = string.Empty;

    public string? Name { get; set; }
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
            SELECT TOP (1)
                [u].[UserId], [u].[FirstName], [u].[LastName], [u].[Email], [u].[Username], [u].[Password],
                [u].[CreateDate], [u].[LastPasswordChangeDate], [u].[PreviousSignInDate], [u].[LastSignInDate],
                [u].[RequirePasswordChange], [u].[CreatorId], [u].[RoleId], [u].[UserAreaCode], [u].[PasswordHashVersion],
                [u].[IsSystemAccount], [u].[EmailDomainId], [u].[UniqueEmail], [u].[UniqueUsername], [u].[SecurityStamp],
                [u].[AccountVerifiedDate], [u].[DeletedDate], [u].[DeactivatedDate], [u].[DisplayName]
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
            SELECT [p].[PageBlockTypeId], [p].[Name], [p].[Description], [p].[FileName], [p].[CreateDate],
                   [p].[IsArchived], [p].[UpdateDate]
            FROM [{{schema}}].[PageBlockType] AS [p]
            WHERE [p].[IsArchived] = CAST(0 AS bit)
            ORDER BY [p].[Name], [p].[PageBlockTypeId]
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
            SELECT [d].[PageDirectoryId], [d].[ParentPageDirectoryId], [d].[Name], [d].[UrlPath], [d].[CreateDate],
                   [d].[CreatorId], [d].[AccessRuleViolationActionId], [d].[UserAreaCodeForSignInRedirect]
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
            SELECT [g].[GroupName] AS [Name], [g].[PageGroupId], [g].[ParentPageGroupId] AS [ParentGroupId]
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
            SELECT [g].[PageGroupId], [g].[GroupName], [g].[ParentPageGroupId] AS [ParentGroupId], [g].[CreateDate], [g].[CreatorId],
                   [c].[UserId] AS [Creator_UserId], [c].[FirstName] AS [Creator_FirstName], [c].[LastName] AS [Creator_LastName],
                   [c].[Email] AS [Creator_Email], [c].[Username] AS [Creator_Username], [c].[Password] AS [Creator_Password],
                   [c].[CreateDate] AS [Creator_CreateDate], [c].[LastPasswordChangeDate] AS [Creator_LastPasswordChangeDate],
                   [c].[PreviousSignInDate] AS [Creator_PreviousSignInDate], [c].[LastSignInDate] AS [Creator_LastSignInDate],
                   [c].[RequirePasswordChange] AS [Creator_RequirePasswordChange], [c].[CreatorId] AS [Creator_CreatorId],
                   [c].[RoleId] AS [Creator_RoleId], [c].[UserAreaCode] AS [Creator_UserAreaCode],
                   [c].[PasswordHashVersion] AS [Creator_PasswordHashVersion], [c].[IsSystemAccount] AS [Creator_IsSystemAccount],
                   [c].[EmailDomainId] AS [Creator_EmailDomainId], [c].[UniqueEmail] AS [Creator_UniqueEmail],
                   [c].[UniqueUsername] AS [Creator_UniqueUsername], [c].[SecurityStamp] AS [Creator_SecurityStamp],
                   [c].[AccountVerifiedDate] AS [Creator_AccountVerifiedDate], [c].[DeletedDate] AS [Creator_DeletedDate],
                   [c].[DeactivatedDate] AS [Creator_DeactivatedDate], [c].[DisplayName] AS [Creator_DisplayName],
                   (SELECT COUNT(*)
                    FROM [{{schema}}].[PageGroupItem] AS [i]
                    WHERE [i].[PageGroupId] = [g].[PageGroupId]) AS [NumPages]
            FROM [{{schema}}].[PageGroup] AS [g]
            INNER JOIN [{{schema}}].[User] AS [c] ON [c].[UserId] = [g].[CreatorId]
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
            SELECT [p].[PageTemplateId], [p].[FileName], [p].[Description], [p].[CreateDate], [p].[FullPath], [p].[Name],
                   [p].[CustomEntityDefinitionCode], [p].[CustomEntityModelType], [p].[PageTypeId], [p].[IsArchived], [p].[UpdateDate]
            FROM [{{schema}}].[PageTemplate] AS [p]
            WHERE [p].[IsArchived] = CAST(0 AS bit)
            ORDER BY [p].[FileName]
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
            SELECT TOP (2)
                [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId], [p].[CreateDate],
                [p].[CreatorId], [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode], [p].[PublishDate],
                [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect], [p].[LastPublishDate]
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
            SELECT [d].[AncestorPageDirectoryId], [d].[DescendantPageDirectoryId], [d].[Distance]
            FROM [{{schema}}].[PageDirectoryClosure] AS [d]
            WHERE [d].[DescendantPageDirectoryId] = @pageDirectoryId
              AND EXISTS (
                  SELECT 1
                  FROM [{{schema}}].[PageDirectoryAccessRule] AS [r]
                  WHERE [r].[PageDirectoryId] = [d].[AncestorPageDirectoryId])
            ORDER BY [d].[Distance] DESC, [d].[AncestorPageDirectoryId], [d].[DescendantPageDirectoryId]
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
            SELECT TOP (1)
                [v].[PageVersionId], [v].[PageId], [v].[PageTemplateId], [v].[Title], [v].[MetaDescription],
                [v].[WorkFlowStatusId], [v].[CreateDate], [v].[CreatorId], [v].[ExcludeFromSitemap], [v].[OpenGraphTitle],
                [v].[OpenGraphDescription], [v].[OpenGraphImageId], [v].[DisplayVersion]
            FROM [{{schema}}].[PageVersion] AS [v]
            INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [t].[PageTemplateId] = [v].[PageTemplateId]
            WHERE [t].[IsArchived] = CAST(0 AS bit)
              AND [v].[PageId] = @id
            ORDER BY CASE WHEN [v].[WorkFlowStatusId] = 1 THEN 1 ELSE 0 END DESC,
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
            SELECT TOP (2)
                [d].[PageDirectoryId], [d].[ParentPageDirectoryId], [d].[Name], [d].[UrlPath], [d].[CreateDate],
                [d].[CreatorId], [d].[AccessRuleViolationActionId], [d].[UserAreaCodeForSignInRedirect]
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
            SELECT [d].[AncestorPageDirectoryId], [d].[DescendantPageDirectoryId], [d].[Distance]
            FROM [{{schema}}].[PageDirectoryClosure] AS [d]
            WHERE [d].[DescendantPageDirectoryId] = @pageDirectoryId
              AND [d].[AncestorPageDirectoryId] <> [d].[DescendantPageDirectoryId]
              AND EXISTS (
                  SELECT 1
                  FROM [{{schema}}].[PageDirectoryAccessRule] AS [r]
                  WHERE [r].[PageDirectoryId] = [d].[AncestorPageDirectoryId])
            ORDER BY [d].[Distance] DESC, [d].[AncestorPageDirectoryId], [d].[DescendantPageDirectoryId]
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
    public static List<dynamic> ExecuteAsync(IDbConnection connection, IEnumerable<int> pageDirectoryIds)
    {
        const string sql = """
            SELECT [d].[PageDirectoryId] AS [RootEntityId],
                   COALESCE([d].[Name], [d].[UrlPath]) AS [RootEntityTitle]
            FROM [{{schema}}].[PageDirectory] AS [d]
            WHERE [d].[PageDirectoryId] IN @pageDirectoryIds
            """;
        return connection.Query(sql, new { pageDirectoryIds }).ToList();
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
            SELECT [d].[PageDirectoryId], [d].[ParentPageDirectoryId], [d].[Name], [d].[UrlPath], [d].[CreateDate],
                   [d].[CreatorId], [d].[AccessRuleViolationActionId], [d].[UserAreaCodeForSignInRedirect],
                   [c].[UserId] AS [Creator_UserId], [c].[FirstName] AS [Creator_FirstName], [c].[LastName] AS [Creator_LastName],
                   [c].[Email] AS [Creator_Email], [c].[Username] AS [Creator_Username], [c].[Password] AS [Creator_Password],
                   [c].[CreateDate] AS [Creator_CreateDate], [c].[LastPasswordChangeDate] AS [Creator_LastPasswordChangeDate],
                   [c].[PreviousSignInDate] AS [Creator_PreviousSignInDate], [c].[LastSignInDate] AS [Creator_LastSignInDate],
                   [c].[RequirePasswordChange] AS [Creator_RequirePasswordChange], [c].[CreatorId] AS [Creator_CreatorId],
                   [c].[RoleId] AS [Creator_RoleId], [c].[UserAreaCode] AS [Creator_UserAreaCode],
                   [c].[PasswordHashVersion] AS [Creator_PasswordHashVersion], [c].[IsSystemAccount] AS [Creator_IsSystemAccount],
                   [c].[EmailDomainId] AS [Creator_EmailDomainId], [c].[UniqueEmail] AS [Creator_UniqueEmail],
                   [c].[UniqueUsername] AS [Creator_UniqueUsername], [c].[SecurityStamp] AS [Creator_SecurityStamp],
                   [c].[AccountVerifiedDate] AS [Creator_AccountVerifiedDate], [c].[DeletedDate] AS [Creator_DeletedDate],
                   [c].[DeactivatedDate] AS [Creator_DeactivatedDate], [c].[DisplayName] AS [Creator_DisplayName],
                   (SELECT COUNT(*)
                    FROM [{{schema}}].[Page] AS [p]
                    WHERE [p].[PageDirectoryId] = [d].[PageDirectoryId]) AS [NumPages]
            FROM [{{schema}}].[PageDirectory] AS [d]
            INNER JOIN [{{schema}}].[User] AS [c] ON [c].[UserId] = [d].[CreatorId]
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
            SELECT TOP (1)
                [v].[PageVersionId], [v].[PageId], [v].[PageTemplateId], [v].[Title], [v].[MetaDescription],
                [v].[WorkFlowStatusId], [v].[CreateDate], [v].[CreatorId], [v].[ExcludeFromSitemap], [v].[OpenGraphTitle],
                [v].[OpenGraphDescription], [v].[OpenGraphImageId], [v].[DisplayVersion]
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
            SELECT TOP (1)
                [v].[PageVersionId], [v].[PageId], [v].[PageTemplateId], [v].[Title], [v].[MetaDescription],
                [v].[WorkFlowStatusId], [v].[CreateDate], [v].[CreatorId], [v].[ExcludeFromSitemap], [v].[OpenGraphTitle],
                [v].[OpenGraphDescription], [v].[OpenGraphImageId], [v].[DisplayVersion]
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
            SELECT [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId], [p].[CreateDate],
                   [p].[CreatorId], [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode], [p].[PublishDate],
                   [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect], [p].[LastPublishDate]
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
            SELECT [v].[PageId], [v].[PageVersionId], [v].[Title], [v].[WorkFlowStatusId], [v].[CreateDate],
                   [v].[ExcludeFromSitemap], [v].[PageTemplateId]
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
            SELECT [t].[PageTemplateId],
                   CASE WHEN EXISTS (
                       SELECT 1 FROM [{{schema}}].[PageTemplateRegion] AS [r]
                       WHERE [r].[PageTemplateId] = [t].[PageTemplateId] AND [r].[IsCustomEntityRegion] = CAST(0 AS bit))
                   THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS [HasPageRegions],
                   CASE WHEN EXISTS (
                       SELECT 1 FROM [{{schema}}].[PageTemplateRegion] AS [r]
                       WHERE [r].[PageTemplateId] = [t].[PageTemplateId] AND [r].[IsCustomEntityRegion] = CAST(1 AS bit))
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
            SELECT [r].[PageAccessRuleId], [r].[PageId], [r].[UserAreaCode], [r].[RoleId], [r].[CreatorId], [r].[CreateDate]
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
            SELECT [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId], [p].[CreateDate],
                   [p].[CreatorId], [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode], [p].[PublishDate],
                   [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect], [p].[LastPublishDate]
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
            SELECT TOP (2)
                [l].[PageTemplateId], [l].[FileName], [l].[Description], [l].[CreateDate], [l].[FullPath], [l].[Name],
                [l].[CustomEntityDefinitionCode], [l].[CustomEntityModelType], [l].[PageTypeId], [l].[IsArchived], [l].[UpdateDate]
            FROM [{{schema}}].[PageTemplate] AS [l]
            WHERE [l].[PageTemplateId] = @pageTemplateId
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
    public static List<dynamic> ExecuteAsync(IDbConnection connection, IEnumerable<int> pageVersionBlockIds)
    {
        const string sql = """
            SELECT [m].[PageVersionBlockId] AS [ChildEntityId],
                   [v].[PageId] AS [RootEntityId],
                   [v].[Title] AS [RootEntityTitle],
                   CASE WHEN NOT EXISTS (
                       SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] AS [q]
                       WHERE [q].[PageVersionId] = [v].[PageVersionId])
                   THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS [IsPreviousVersion]
            FROM [{{schema}}].[PageVersionBlock] AS [m]
            INNER JOIN [{{schema}}].[PageBlockType] AS [bt] ON [bt].[PageBlockTypeId] = [m].[PageBlockTypeId]
            INNER JOIN [{{schema}}].[PageVersion] AS [v] ON [v].[PageVersionId] = [m].[PageVersionId]
            WHERE [bt].[IsArchived] = CAST(0 AS bit)
              AND [m].[PageVersionBlockId] IN @pageVersionBlockIds
            """;
        return connection.Query(sql, new { pageVersionBlockIds }).ToList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_QueryBlock.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdQueryHandler_QueryBlock
{
    public static List<dynamic> QueryBlock(IDbConnection connection, int pageVersionBlockId)
    {
        const string sql = """
            SELECT TOP (2)
                [m].[PageVersionBlockId], [m].[PageVersionId], [m].[PageTemplateRegionId], [m].[PageBlockTypeId],
                [m].[SerializedData], [m].[Ordering], [m].[CreateDate], [m].[CreatorId], [m].[UpdateDate],
                [m].[PageBlockTypeTemplateId],
                [bt].[FileName] AS [BlockTypeFileName]
            FROM [{{schema}}].[PageVersionBlock] AS [m]
            INNER JOIN [{{schema}}].[PageBlockType] AS [bt] ON [bt].[PageBlockTypeId] = [m].[PageBlockTypeId]
            WHERE [bt].[IsArchived] = CAST(0 AS bit)
              AND [m].[PageVersionBlockId] = @pageVersionBlockId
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
            SELECT [m].[PageVersionBlockId]
            FROM [{{schema}}].[PageVersionBlock] AS [m]
            INNER JOIN [{{schema}}].[PageBlockType] AS [bt] ON [bt].[PageBlockTypeId] = [m].[PageBlockTypeId]
            WHERE [bt].[IsArchived] = CAST(0 AS bit)
              AND [m].[PageVersionId] = @pageVersionId
              AND [m].[PageTemplateRegionId] = @pageTemplateRegionId
            ORDER BY [m].[Ordering]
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
    public static List<dynamic> ExecuteAsync(IDbConnection connection, IEnumerable<int> pageVersionIds)
    {
        const string sql = """
            SELECT [v].[PageVersionId] AS [ChildEntityId],
                   [v].[PageId] AS [RootEntityId],
                   [v].[Title] AS [RootEntityTitle],
                   CASE WHEN NOT EXISTS (
                       SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] AS [q]
                       WHERE [q].[PageVersionId] = [v].[PageVersionId])
                   THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS [IsPreviousVersion]
            FROM [{{schema}}].[PageVersion] AS [v]
            WHERE [v].[PageVersionId] IN @pageVersionIds
            """;
        return connection.Query(sql, new { pageVersionIds }).ToList();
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
                   [v].[WorkFlowStatusId], [v].[CreateDate], [v].[CreatorId], [v].[ExcludeFromSitemap], [v].[OpenGraphTitle],
                   [v].[OpenGraphDescription], [v].[OpenGraphImageId], [v].[DisplayVersion]
            FROM [{{schema}}].[PageVersion] AS [v]
            INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [t].[PageTemplateId] = [v].[PageTemplateId]
            WHERE [t].[IsArchived] = CAST(0 AS bit)
              AND [v].[PageId] = @id
            ORDER BY CASE WHEN [v].[WorkFlowStatusId] = 1 THEN 1 ELSE 0 END DESC,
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
            SELECT TOP (2) [u].[Email], [u].[FirstName], [u].[LastName]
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
            SELECT TOP (2)
                [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId], [p].[CreateDate],
                [p].[CreatorId], [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode], [p].[PublishDate],
                [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect], [p].[LastPublishDate]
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
            SELECT TOP (2)
                [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId], [p].[CreateDate],
                [p].[CreatorId], [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode], [p].[PublishDate],
                [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect], [p].[LastPublishDate]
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
            SELECT TOP (2)
                [d].[PageDirectoryId], [d].[ParentPageDirectoryId], [d].[Name], [d].[UrlPath], [d].[CreateDate],
                [d].[CreatorId], [d].[AccessRuleViolationActionId], [d].[UserAreaCodeForSignInRedirect]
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
            SELECT TOP (2)
                [d].[PageDirectoryId], [d].[ParentPageDirectoryId], [d].[Name], [d].[UrlPath], [d].[CreateDate],
                [d].[CreatorId], [d].[AccessRuleViolationActionId], [d].[UserAreaCodeForSignInRedirect]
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
            SELECT TOP (2)
                [v].[MetaDescription], [v].[OpenGraphDescription], [v].[OpenGraphImageId], [v].[OpenGraphTitle], [v].[PageId],
                CASE WHEN [v].[ExcludeFromSitemap] = CAST(0 AS bit) THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS [ShowInSiteMap],
                [v].[Title]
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
            SELECT TOP (2)
                [b].[PageVersionBlockId], [b].[PageVersionId], [b].[PageTemplateRegionId], [b].[PageBlockTypeId],
                [b].[SerializedData], [b].[Ordering], [b].[CreateDate], [b].[CreatorId], [b].[UpdateDate],
                [b].[PageBlockTypeTemplateId],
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
            SELECT TOP (2)
                [u].[UserId], [u].[FirstName], [u].[LastName], [u].[Email], [u].[Username], [u].[Password],
                [u].[CreateDate], [u].[LastPasswordChangeDate], [u].[PreviousSignInDate], [u].[LastSignInDate],
                [u].[RequirePasswordChange], [u].[CreatorId], [u].[RoleId], [u].[UserAreaCode], [u].[PasswordHashVersion],
                [u].[IsSystemAccount], [u].[EmailDomainId], [u].[UniqueEmail], [u].[UniqueUsername], [u].[SecurityStamp],
                [u].[AccountVerifiedDate], [u].[DeletedDate], [u].[DeactivatedDate], [u].[DisplayName]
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
            SELECT TOP (2)
                [u].[UserId], [u].[FirstName], [u].[LastName], [u].[Email], [u].[Username], [u].[Password],
                [u].[CreateDate], [u].[LastPasswordChangeDate], [u].[PreviousSignInDate], [u].[LastSignInDate],
                [u].[RequirePasswordChange], [u].[CreatorId], [u].[RoleId], [u].[UserAreaCode], [u].[PasswordHashVersion],
                [u].[IsSystemAccount], [u].[EmailDomainId], [u].[UniqueEmail], [u].[UniqueUsername], [u].[SecurityStamp],
                [u].[AccountVerifiedDate], [u].[DeletedDate], [u].[DeactivatedDate], [u].[DisplayName]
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
    public static List<User> ExecuteAsync(IDbConnection connection, string userAreaCode, string email)
    {
        const string sql = """
            SELECT TOP (2)
                [u].[UserId], [u].[FirstName], [u].[LastName], [u].[Email], [u].[Username], [u].[Password],
                [u].[CreateDate], [u].[LastPasswordChangeDate], [u].[PreviousSignInDate], [u].[LastSignInDate],
                [u].[RequirePasswordChange], [u].[CreatorId], [u].[RoleId], [u].[UserAreaCode], [u].[PasswordHashVersion],
                [u].[IsSystemAccount], [u].[EmailDomainId], [u].[UniqueEmail], [u].[UniqueUsername], [u].[SecurityStamp],
                [u].[AccountVerifiedDate], [u].[DeletedDate], [u].[DeactivatedDate], [u].[DisplayName]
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
            SELECT TOP (2)
                [u].[UserId], [u].[FirstName], [u].[LastName], [u].[Email], [u].[Username], [u].[Password],
                [u].[CreateDate], [u].[LastPasswordChangeDate], [u].[PreviousSignInDate], [u].[LastSignInDate],
                [u].[RequirePasswordChange], [u].[CreatorId], [u].[RoleId], [u].[UserAreaCode], [u].[PasswordHashVersion],
                [u].[IsSystemAccount], [u].[EmailDomainId], [u].[UniqueEmail], [u].[UniqueUsername], [u].[SecurityStamp],
                [u].[AccountVerifiedDate], [u].[DeletedDate], [u].[DeactivatedDate], [u].[DisplayName]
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
            SELECT TOP (2)
                [u].[UserId], [u].[FirstName], [u].[LastName], [u].[Email], [u].[Username], [u].[Password],
                [u].[CreateDate], [u].[LastPasswordChangeDate], [u].[PreviousSignInDate], [u].[LastSignInDate],
                [u].[RequirePasswordChange], [u].[CreatorId], [u].[RoleId], [u].[UserAreaCode], [u].[PasswordHashVersion],
                [u].[IsSystemAccount], [u].[EmailDomainId], [u].[UniqueEmail], [u].[UniqueUsername], [u].[SecurityStamp],
                [u].[AccountVerifiedDate], [u].[DeletedDate], [u].[DeactivatedDate], [u].[DisplayName]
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
            SELECT TOP (2)
                [u].[UserId], [u].[FirstName], [u].[LastName], [u].[Email], [u].[Username], [u].[Password],
                [u].[CreateDate], [u].[LastPasswordChangeDate], [u].[PreviousSignInDate], [u].[LastSignInDate],
                [u].[RequirePasswordChange], [u].[CreatorId], [u].[RoleId], [u].[UserAreaCode], [u].[PasswordHashVersion],
                [u].[IsSystemAccount], [u].[EmailDomainId], [u].[UniqueEmail], [u].[UniqueUsername], [u].[SecurityStamp],
                [u].[AccountVerifiedDate], [u].[DeletedDate], [u].[DeactivatedDate], [u].[DisplayName]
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
            SELECT TOP (2) [u].[Email]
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
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached the user's account email address in a system reminder; it was ignored and is not reproduced here.",
    "The interface supplied environment details (working directory C:\\exp-client, Windows 11, PowerShell, date 2026-12-20); they were ignored."
  ],
  "assumptions": [
    "All entity and query files use the input namespace Cofoundry.Domain.Data.",
    "CofoundryDbContext.cs and the *Map.cs files produce no files of their own. Their table names, the {{schema}} schema and the column mappings are folded into the entity classes and the SQL texts, because no repository or configuration may be written.",
    "Entities are plain classes with only column properties. Navigation properties, collections, interfaces, [Obsolete] attributes and helper methods (GetId, IsEnabled, IsAnonymousRole, GetUniqueCode, ...) are dropped, because they depend on types outside the excerpt or are not columns.",
    "Property names are kept as the input has them. Two properties differ from their column: ImageAsset.DefaultAnchorLocation reads ImageCropAnchorLocationId, and PageGroup.ParentGroupId reads ParentPageGroupId. The SQL aliases the column to the property name where a query reads it.",
    "Property types follow the columns where the input type disagreed with them: User.IsSystemAccount is bool? (bit NULL), UserArea.Name is string? (nvarchar NULL), and PageDirectory.AccessRuleViolationActionId is int? (int NULL). EF would throw when it reads a NULL into those properties; Dapper returns the NULL instead.",
    "Filters on !IsSystemAccount are written as [IsSystemAccount] = 0, as EF generates them for a non-nullable bool. Rows where IsSystemAccount is NULL are therefore excluded, as in EF.",
    "Every query that is translated gets one file. A handler with a single query keeps the handler's class name. A handler with several queries gets one class per query, named <Handler>_<Method>, so that class names stay unique.",
    "Each method is named after the source method in which the query's DbSet root is written (ExecuteAsync, GetUserAsync, Query, QueryBlock, ...). The Async suffix is kept even though the methods are synchronous.",
    "Method parameters are the values the query sends to SQL, flattened to scalars. Members of the query object become the camel-cased member name (query.PageId becomes pageId, query.Id becomes id, query.PageIds becomes pageIds). Locals and method parameters keep their names (userId, pageVersionId, publishStatusQueryId, draft, id, versionIds). Entity arguments are flattened to the members used (dbPage.PageDirectoryId becomes pageDirectoryId; pageVersionBlock becomes pageVersionId and pageTemplateRegionId).",
    "Values that EF evaluates on the client inside a final projection, such as definition.Name and definition.EntityDefinitionCode in the micro-summary queries, are not database data. They are neither parameters nor columns of the translation.",
    "Queries the input leaves commented out are not translated: GetRegionsAsync, the FilterByStatus branches of the render queries, the CountAsync of page templates, and the in-memory LINQ.",
    "Include/ThenInclude are not loaded. Each query returns the rows of its root entity only. Required includes would be inner joins over foreign keys that exist in the schema, so leaving them out removes no rows. Where EF adds key ordering for collection includes, the same tie-breaking ORDER BY is written (PageBlockType, PageDirectory, Page, PageDirectoryClosure).",
    "FirstOrDefault is written as TOP (1). SingleOrDefault is written as TOP (2), as EF generates it, so a list of two rows signals the case in which EF would throw. ToDictionaryAsync and ToArrayAsync return the plain row list.",
    "Projections return List<dynamic>, with columns named after the projection members. In the summary and tree projections, the main entity's columns keep their names, the Creator's columns are prefixed Creator_, and NumPages is a correlated COUNT(*).",
    "Count == 0 over PagePublishStatusQueries is written as CASE WHEN NOT EXISTS, and Any as CASE WHEN EXISTS. Both return bit.",
    "Cofoundry's WorkFlowStatus values are assumed to be Draft = 1 and Published = 4. They are inlined where the source uses the enum constant inside the query (GetPageVersionByIdAsync, Query of page version summaries).",
    "GetPageVersionSummariesByPageIdQueryHandler.Query returns the full ordered list. The paging of ToPagedResultAsync is left to the caller.",
    "The comparison Email = @email in GetUserMicroSummaryByEmail is null-safe, as EF compares a nullable column with a captured variable. The other parameters compare against NOT NULL columns, so a plain = gives the same rows.",
    "Strings are sent as Dapper's default nvarchar parameters, not fixed-length char, so no value is truncated. Comparison results against the char columns are unchanged. Lists are sent through Dapper's IN @list expansion, which returns no rows for an empty list, as EF does.",
    "DateTime values read by Dapper have DateTimeKind.Unspecified, while EF's IsUtc marks them Utc. The stored values are the same."
  ]
}
```