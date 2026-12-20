FILE: User.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Represents a user in the Cofoundry custom identity system. Maps the table [{{schema}}].[User].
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

    /// <summary>
    /// The column [IsSystemAccount] is a nullable bit.
    /// </summary>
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

    /// <summary>
    /// The column [Name] is a nullable nvarchar(20).
    /// </summary>
    public string? Name { get; set; }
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

FILE: ImageAsset.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Maps the table [{{schema}}].[ImageAsset].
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

    /// <summary>
    /// Reads the column [ImageCropAnchorLocationId]; a query selects it
    /// as [ImageCropAnchorLocationId] AS [DefaultAnchorLocation].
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

FILE: ImageAssetGroup.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Maps the table [{{schema}}].[ImageAssetGroup].
/// </summary>
[Obsolete("The image asset grouping system will be revised in an upcomming release.")]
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
[Obsolete("The image asset grouping system will be revised in an upcomming release.")]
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

/// <summary>
/// Maps the table [{{schema}}].[PageDirectory].
/// </summary>
public class PageDirectory
{
    public int PageDirectoryId { get; set; }

    public int? ParentPageDirectoryId { get; set; }

    public string? Name { get; set; }

    public string UrlPath { get; set; } = string.Empty;

    /// <summary>
    /// The column [AccessRuleViolationActionId] is a nullable int.
    /// </summary>
    public int? AccessRuleViolationActionId { get; set; }

    public string? UserAreaCodeForSignInRedirect { get; set; }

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

FILE: PageGroup.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Maps the table [{{schema}}].[PageGroup].
/// </summary>
[Obsolete("The page grouping system will be revised in an upcomming release.")]
public class PageGroup
{
    public int PageGroupId { get; set; }

    public string GroupName { get; set; } = string.Empty;

    /// <summary>
    /// Reads the column [ParentPageGroupId]; a query selects it
    /// as [ParentPageGroupId] AS [ParentGroupId].
    /// </summary>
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
[Obsolete("The page grouping system will be revised in an upcomming release.")]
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

FILE: AuthenticateUserCredentialsQueryHandler_GetUserAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class AuthenticateUserCredentialsQueryHandler_GetUserAsync
{
    public static List<User> GetUserAsync(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        const string sql = """
            SELECT TOP (1)
                u.[UserId], u.[FirstName], u.[LastName], u.[Email], u.[Username], u.[Password],
                u.[CreateDate], u.[LastPasswordChangeDate], u.[PreviousSignInDate], u.[LastSignInDate],
                u.[RequirePasswordChange], u.[CreatorId], u.[RoleId], u.[UserAreaCode], u.[PasswordHashVersion],
                u.[IsSystemAccount], u.[EmailDomainId], u.[UniqueEmail], u.[UniqueUsername], u.[SecurityStamp],
                u.[AccountVerifiedDate], u.[DeletedDate], u.[DeactivatedDate], u.[DisplayName]
            FROM [{{schema}}].[User] AS u
            WHERE u.[UserAreaCode] = @userAreaCode
              AND u.[IsSystemAccount] = 0 AND u.[DeletedDate] IS NULL AND u.[DeactivatedDate] IS NULL
              AND u.[UniqueUsername] = @uniqueUsername;
            """;

        return connection.Query<User>(sql, new { userAreaCode, uniqueUsername }).ToList();
    }
}
```

FILE: GetAllActiveLocalesQueryHandler_GetAllLocales.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllActiveLocalesQueryHandler_GetAllLocales
{
    public static List<Locale> GetAllLocales(IDbConnection connection)
    {
        const string sql = """
            SELECT l.[LocaleId], l.[ParentLocaleId], l.[IETFLanguageTag], l.[LocaleName], l.[IsActive]
            FROM [{{schema}}].[Locale] AS l
            WHERE l.[IsActive] = 1
            ORDER BY l.[LocaleName];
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

public static class GetAllPageBlockTypeSummariesQueryHandler_Query
{
    public static List<PageBlockType> Query(IDbConnection connection)
    {
        const string sql = """
            SELECT t.[PageBlockTypeId], t.[Name], t.[Description], t.[FileName], t.[CreateDate], t.[IsArchived], t.[UpdateDate]
            FROM [{{schema}}].[PageBlockType] AS t
            WHERE t.[IsArchived] = 0
            ORDER BY t.[Name], t.[PageBlockTypeId];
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

public static class GetAllPageDirectoryRoutesQueryHandler_ExecuteAsync
{
    public static List<PageDirectory> ExecuteAsync(IDbConnection connection)
    {
        const string sql = """
            SELECT d.[PageDirectoryId], d.[ParentPageDirectoryId], d.[Name], d.[UrlPath], d.[CreateDate],
                   d.[CreatorId], d.[AccessRuleViolationActionId], d.[UserAreaCodeForSignInRedirect]
            FROM [{{schema}}].[PageDirectory] AS d
            ORDER BY d.[PageDirectoryId];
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

public static class GetAllPageGroupMicroSummariesQueryHandler_ExecuteAsync
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection)
    {
        const string sql = """
            SELECT g.[GroupName] AS [Name], g.[PageGroupId], g.[ParentPageGroupId] AS [ParentGroupId]
            FROM [{{schema}}].[PageGroup] AS g
            ORDER BY g.[GroupName];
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

public static class GetAllPageGroupSummariesQueryHandler_ExecuteAsync
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection)
    {
        const string sql = """
            SELECT
                g.[PageGroupId], g.[GroupName], g.[ParentPageGroupId] AS [ParentGroupId], g.[CreateDate], g.[CreatorId],
                c.[UserId] AS [Creator_UserId], c.[FirstName] AS [Creator_FirstName], c.[LastName] AS [Creator_LastName],
                c.[Email] AS [Creator_Email], c.[Username] AS [Creator_Username], c.[Password] AS [Creator_Password],
                c.[CreateDate] AS [Creator_CreateDate], c.[LastPasswordChangeDate] AS [Creator_LastPasswordChangeDate],
                c.[PreviousSignInDate] AS [Creator_PreviousSignInDate], c.[LastSignInDate] AS [Creator_LastSignInDate],
                c.[RequirePasswordChange] AS [Creator_RequirePasswordChange], c.[CreatorId] AS [Creator_CreatorId],
                c.[RoleId] AS [Creator_RoleId], c.[UserAreaCode] AS [Creator_UserAreaCode],
                c.[PasswordHashVersion] AS [Creator_PasswordHashVersion], c.[IsSystemAccount] AS [Creator_IsSystemAccount],
                c.[EmailDomainId] AS [Creator_EmailDomainId], c.[UniqueEmail] AS [Creator_UniqueEmail],
                c.[UniqueUsername] AS [Creator_UniqueUsername], c.[SecurityStamp] AS [Creator_SecurityStamp],
                c.[AccountVerifiedDate] AS [Creator_AccountVerifiedDate], c.[DeletedDate] AS [Creator_DeletedDate],
                c.[DeactivatedDate] AS [Creator_DeactivatedDate], c.[DisplayName] AS [Creator_DisplayName],
                (SELECT COUNT(*) FROM [{{schema}}].[PageGroupItem] AS i WHERE i.[PageGroupId] = g.[PageGroupId]) AS [NumPages]
            FROM [{{schema}}].[PageGroup] AS g
            INNER JOIN [{{schema}}].[User] AS c ON c.[UserId] = g.[CreatorId]
            ORDER BY g.[GroupName];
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

public static class GetAllPageTemplateMicroSummariesQueryHandler_ExecuteAsync
{
    public static List<PageTemplate> ExecuteAsync(IDbConnection connection)
    {
        const string sql = """
            SELECT t.[PageTemplateId], t.[FileName], t.[Description], t.[CreateDate], t.[FullPath], t.[Name],
                   t.[CustomEntityDefinitionCode], t.[CustomEntityModelType], t.[PageTypeId], t.[IsArchived], t.[UpdateDate]
            FROM [{{schema}}].[PageTemplate] AS t
            WHERE t.[IsArchived] = 0
            ORDER BY t.[FileName];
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
                p.[PageId], p.[PageDirectoryId], p.[LocaleId], p.[UrlPath], p.[PageTypeId], p.[CreateDate], p.[CreatorId],
                p.[CustomEntityDefinitionCode], p.[PublishStatusCode], p.[PublishDate], p.[AccessRuleViolationActionId],
                p.[UserAreaCodeForSignInRedirect], p.[LastPublishDate]
            FROM [{{schema}}].[Page] AS p
            WHERE p.[PageId] = @pageId;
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
            SELECT c.[AncestorPageDirectoryId], c.[DescendantPageDirectoryId], c.[Distance]
            FROM [{{schema}}].[PageDirectoryClosure] AS c
            INNER JOIN [{{schema}}].[PageDirectory] AS a ON a.[PageDirectoryId] = c.[AncestorPageDirectoryId]
            WHERE c.[DescendantPageDirectoryId] = @pageDirectoryId
              AND c.[DescendantPageDirectoryId] = @pageDirectoryId
              AND EXISTS (
                  SELECT 1
                  FROM [{{schema}}].[PageDirectoryAccessRule] AS r
                  WHERE r.[PageDirectoryId] = c.[AncestorPageDirectoryId])
            ORDER BY c.[Distance] DESC, c.[AncestorPageDirectoryId], c.[DescendantPageDirectoryId];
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

public static class GetPageDetailsByIdQueryHandler_GetPageVersionByIdAsync
{
    public static List<PageVersion> GetPageVersionByIdAsync(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT TOP (1)
                v.[PageVersionId], v.[PageId], v.[PageTemplateId], v.[Title], v.[MetaDescription], v.[WorkFlowStatusId],
                v.[CreateDate], v.[CreatorId], v.[ExcludeFromSitemap], v.[OpenGraphTitle], v.[OpenGraphDescription],
                v.[OpenGraphImageId], v.[DisplayVersion]
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
            WHERE t.[IsArchived] = 0
              AND v.[PageId] = @id
            ORDER BY
                CASE WHEN v.[WorkFlowStatusId] = 1 THEN 1 ELSE 0 END DESC, -- WorkFlowStatus.Draft
                CASE WHEN v.[WorkFlowStatusId] = 4 THEN 1 ELSE 0 END DESC, -- WorkFlowStatus.Published
                v.[CreateDate] DESC;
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
                d.[PageDirectoryId], d.[ParentPageDirectoryId], d.[Name], d.[UrlPath], d.[CreateDate],
                d.[CreatorId], d.[AccessRuleViolationActionId], d.[UserAreaCodeForSignInRedirect]
            FROM [{{schema}}].[PageDirectory] AS d
            WHERE d.[PageDirectoryId] = @pageDirectoryId;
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
            SELECT c.[AncestorPageDirectoryId], c.[DescendantPageDirectoryId], c.[Distance]
            FROM [{{schema}}].[PageDirectoryClosure] AS c
            INNER JOIN [{{schema}}].[PageDirectory] AS a ON a.[PageDirectoryId] = c.[AncestorPageDirectoryId]
            WHERE c.[DescendantPageDirectoryId] = @pageDirectoryId
              AND c.[AncestorPageDirectoryId] <> c.[DescendantPageDirectoryId]
              AND c.[DescendantPageDirectoryId] = @pageDirectoryId
              AND EXISTS (
                  SELECT 1
                  FROM [{{schema}}].[PageDirectoryAccessRule] AS r
                  WHERE r.[PageDirectoryId] = c.[AncestorPageDirectoryId])
            ORDER BY c.[Distance] DESC, c.[AncestorPageDirectoryId], c.[DescendantPageDirectoryId];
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

public static class GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler_ExecuteAsync
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection, IEnumerable<int> pageDirectoryIds)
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

FILE: GetPageDirectoryTreeQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryTreeQueryHandler_ExecuteAsync
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection)
    {
        const string sql = """
            SELECT
                d.[PageDirectoryId], d.[ParentPageDirectoryId], d.[Name], d.[UrlPath], d.[CreateDate],
                d.[CreatorId], d.[AccessRuleViolationActionId], d.[UserAreaCodeForSignInRedirect],
                c.[UserId] AS [Creator_UserId], c.[FirstName] AS [Creator_FirstName], c.[LastName] AS [Creator_LastName],
                c.[Email] AS [Creator_Email], c.[Username] AS [Creator_Username], c.[Password] AS [Creator_Password],
                c.[CreateDate] AS [Creator_CreateDate], c.[LastPasswordChangeDate] AS [Creator_LastPasswordChangeDate],
                c.[PreviousSignInDate] AS [Creator_PreviousSignInDate], c.[LastSignInDate] AS [Creator_LastSignInDate],
                c.[RequirePasswordChange] AS [Creator_RequirePasswordChange], c.[CreatorId] AS [Creator_CreatorId],
                c.[RoleId] AS [Creator_RoleId], c.[UserAreaCode] AS [Creator_UserAreaCode],
                c.[PasswordHashVersion] AS [Creator_PasswordHashVersion], c.[IsSystemAccount] AS [Creator_IsSystemAccount],
                c.[EmailDomainId] AS [Creator_EmailDomainId], c.[UniqueEmail] AS [Creator_UniqueEmail],
                c.[UniqueUsername] AS [Creator_UniqueUsername], c.[SecurityStamp] AS [Creator_SecurityStamp],
                c.[AccountVerifiedDate] AS [Creator_AccountVerifiedDate], c.[DeletedDate] AS [Creator_DeletedDate],
                c.[DeactivatedDate] AS [Creator_DeactivatedDate], c.[DisplayName] AS [Creator_DisplayName],
                (SELECT COUNT(*) FROM [{{schema}}].[Page] AS p WHERE p.[PageDirectoryId] = d.[PageDirectoryId]) AS [NumPages]
            FROM [{{schema}}].[PageDirectory] AS d
            INNER JOIN [{{schema}}].[User] AS c ON c.[UserId] = d.[CreatorId];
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

public static class GetPageRegionDetailsByPageVersionIdQueryHandler_GetPageVersionBlocksAsync
{
    public static List<PageVersionBlock> GetPageVersionBlocksAsync(IDbConnection connection, int pageVersionId)
    {
        const string sql = """
            SELECT b.[PageVersionBlockId], b.[PageVersionId], b.[PageTemplateRegionId], b.[PageBlockTypeId],
                   b.[SerializedData], b.[Ordering], b.[CreateDate], b.[CreatorId], b.[UpdateDate], b.[PageBlockTypeTemplateId]
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.[PageBlockTypeId] = b.[PageBlockTypeId]
            WHERE t.[IsArchived] = 0
              AND b.[PageVersionId] = @pageVersionId;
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
                v.[PageVersionId], v.[PageId], v.[PageTemplateId], v.[Title], v.[MetaDescription], v.[WorkFlowStatusId],
                v.[CreateDate], v.[CreatorId], v.[ExcludeFromSitemap], v.[OpenGraphTitle], v.[OpenGraphDescription],
                v.[OpenGraphImageId], v.[DisplayVersion]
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
            SELECT b.[PageVersionBlockId], b.[PageVersionId], b.[PageTemplateRegionId], b.[PageBlockTypeId],
                   b.[SerializedData], b.[Ordering], b.[CreateDate], b.[CreatorId], b.[UpdateDate], b.[PageBlockTypeTemplateId]
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.[PageBlockTypeId] = b.[PageBlockTypeId]
            WHERE t.[IsArchived] = 0
              AND b.[PageVersionId] = @pageVersionId;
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

public static class GetPageRenderDetailsByIdRangeQueryHandler_GetPageBlocksAsync
{
    public static List<PageVersionBlock> GetPageBlocksAsync(IDbConnection connection, IEnumerable<int> versionIds)
    {
        const string sql = """
            SELECT b.[PageVersionBlockId], b.[PageVersionId], b.[PageTemplateRegionId], b.[PageBlockTypeId],
                   b.[SerializedData], b.[Ordering], b.[CreateDate], b.[CreatorId], b.[UpdateDate], b.[PageBlockTypeTemplateId]
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.[PageBlockTypeId] = b.[PageBlockTypeId]
            WHERE t.[IsArchived] = 0
              AND b.[PageVersionId] IN @versionIds;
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

public static class GetPageRenderSummaryByIdQueryHandler_QueryPageAsync
{
    public static List<PageVersion> QueryPageAsync(IDbConnection connection, int pageId, int pageVersionId)
    {
        const string sql = """
            SELECT TOP (1)
                v.[PageVersionId], v.[PageId], v.[PageTemplateId], v.[Title], v.[MetaDescription], v.[WorkFlowStatusId],
                v.[CreateDate], v.[CreatorId], v.[ExcludeFromSitemap], v.[OpenGraphTitle], v.[OpenGraphDescription],
                v.[OpenGraphImageId], v.[DisplayVersion]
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
            SELECT p.[PageId], p.[PageDirectoryId], p.[LocaleId], p.[UrlPath], p.[PageTypeId], p.[CreateDate], p.[CreatorId],
                   p.[CustomEntityDefinitionCode], p.[PublishStatusCode], p.[PublishDate], p.[AccessRuleViolationActionId],
                   p.[UserAreaCodeForSignInRedirect], p.[LastPublishDate]
            FROM [{{schema}}].[Page] AS p
            ORDER BY p.[PageId];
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
            SELECT v.[PageId], v.[PageVersionId], v.[Title], v.[WorkFlowStatusId], v.[CreateDate],
                   v.[ExcludeFromSitemap], v.[PageTemplateId]
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
            WHERE t.[IsArchived] = 0;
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
            SELECT t.[PageTemplateId],
                   CAST(CASE WHEN EXISTS (
                       SELECT 1 FROM [{{schema}}].[PageTemplateRegion] AS r
                       WHERE r.[PageTemplateId] = t.[PageTemplateId] AND r.[IsCustomEntityRegion] = 0)
                   THEN 1 ELSE 0 END AS bit) AS [HasPageRegions],
                   CAST(CASE WHEN EXISTS (
                       SELECT 1 FROM [{{schema}}].[PageTemplateRegion] AS r
                       WHERE r.[PageTemplateId] = t.[PageTemplateId] AND r.[IsCustomEntityRegion] = 1)
                   THEN 1 ELSE 0 END AS bit) AS [HasCustomEntityRegions]
            FROM [{{schema}}].[PageTemplate] AS t
            WHERE t.[IsArchived] = 0;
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
            SELECT r.[PageAccessRuleId], r.[PageId], r.[UserAreaCode], r.[RoleId], r.[CreatorId], r.[CreateDate]
            FROM [{{schema}}].[PageAccessRule] AS r
            ORDER BY r.[UserAreaCode], r.[RoleId];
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

public static class GetPageSummariesByIdRangeQueryHandler_QueryPages
{
    /// <summary>
    /// The value of PublishStatusQuery.Latest, which the source evaluates into a local before the query.
    /// </summary>
    private const short LatestPublishStatusQueryId = 0;

    public static List<Page> QueryPages(IDbConnection connection, IEnumerable<int> pageIds)
    {
        const string sql = """
            SELECT p.[PageId], p.[PageDirectoryId], p.[LocaleId], p.[UrlPath], p.[PageTypeId], p.[CreateDate], p.[CreatorId],
                   p.[CustomEntityDefinitionCode], p.[PublishStatusCode], p.[PublishDate], p.[AccessRuleViolationActionId],
                   p.[UserAreaCodeForSignInRedirect], p.[LastPublishDate]
            FROM [{{schema}}].[PagePublishStatusQuery] AS q
            INNER JOIN [{{schema}}].[PageVersion] AS v ON v.[PageVersionId] = q.[PageVersionId]
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
            INNER JOIN [{{schema}}].[Page] AS p ON p.[PageId] = q.[PageId]
            WHERE q.[PublishStatusQueryId] = @publishStatusQueryId
              AND t.[IsArchived] = 0
              AND q.[PageId] IN @pageIds;
            """;

        return connection.Query<Page>(sql, new { publishStatusQueryId = LatestPublishStatusQueryId, pageIds }).ToList();
    }
}
```

FILE: GetPageTemplateDetailsByIdQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplateDetailsByIdQueryHandler_ExecuteAsync
{
    public static List<PageTemplate> ExecuteAsync(IDbConnection connection, int pageTemplateId)
    {
        const string sql = """
            SELECT TOP (2)
                t.[PageTemplateId], t.[FileName], t.[Description], t.[CreateDate], t.[FullPath], t.[Name],
                t.[CustomEntityDefinitionCode], t.[CustomEntityModelType], t.[PageTypeId], t.[IsArchived], t.[UpdateDate]
            FROM [{{schema}}].[PageTemplate] AS t
            WHERE t.[PageTemplateId] = @pageTemplateId;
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

public static class GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler_ExecuteAsync
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection, IEnumerable<int> pageVersionBlockIds)
    {
        const string sql = """
            SELECT b.[PageVersionBlockId] AS [ChildEntityId],
                   v.[PageId] AS [RootEntityId],
                   v.[Title] AS [RootEntityTitle],
                   CAST(CASE WHEN (
                       SELECT COUNT(*) FROM [{{schema}}].[PagePublishStatusQuery] AS q
                       WHERE q.[PageVersionId] = v.[PageVersionId]) = 0
                   THEN 1 ELSE 0 END AS bit) AS [IsPreviousVersion]
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.[PageBlockTypeId] = b.[PageBlockTypeId]
            INNER JOIN [{{schema}}].[PageVersion] AS v ON v.[PageVersionId] = b.[PageVersionId]
            WHERE t.[IsArchived] = 0
              AND b.[PageVersionBlockId] IN @pageVersionBlockIds;
            """;

        return connection.Query(sql, new { pageVersionBlockIds }).ToList();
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
            SELECT TOP (2)
                b.[PageVersionBlockId], b.[PageVersionId], b.[PageTemplateRegionId], b.[PageBlockTypeId],
                b.[SerializedData], b.[Ordering], b.[CreateDate], b.[CreatorId], b.[UpdateDate], b.[PageBlockTypeTemplateId],
                t.[FileName] AS [BlockTypeFileName]
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.[PageBlockTypeId] = b.[PageBlockTypeId]
            WHERE t.[IsArchived] = 0
              AND b.[PageVersionBlockId] = @pageVersionBlockId;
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
            SELECT b.[PageVersionBlockId]
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.[PageBlockTypeId] = b.[PageBlockTypeId]
            WHERE t.[IsArchived] = 0
              AND b.[PageVersionId] = @pageVersionId
              AND b.[PageTemplateRegionId] = @pageTemplateRegionId
            ORDER BY b.[Ordering];
            """;

        return connection.Query(sql, new { pageVersionId, pageTemplateRegionId }).ToList();
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionEntityMicroSummariesByIdRangeQueryHandler_ExecuteAsync
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection, IEnumerable<int> pageVersionIds)
    {
        const string sql = """
            SELECT v.[PageVersionId] AS [ChildEntityId],
                   v.[PageId] AS [RootEntityId],
                   v.[Title] AS [RootEntityTitle],
                   CAST(CASE WHEN (
                       SELECT COUNT(*) FROM [{{schema}}].[PagePublishStatusQuery] AS q
                       WHERE q.[PageVersionId] = v.[PageVersionId]) = 0
                   THEN 1 ELSE 0 END AS bit) AS [IsPreviousVersion]
            FROM [{{schema}}].[PageVersion] AS v
            WHERE v.[PageVersionId] IN @pageVersionIds;
            """;

        return connection.Query(sql, new { pageVersionIds }).ToList();
    }
}
```

FILE: GetPageVersionSummariesByPageIdQueryHandler_Query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionSummariesByPageIdQueryHandler_Query
{
    public static List<PageVersion> Query(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT v.[PageVersionId], v.[PageId], v.[PageTemplateId], v.[Title], v.[MetaDescription], v.[WorkFlowStatusId],
                   v.[CreateDate], v.[CreatorId], v.[ExcludeFromSitemap], v.[OpenGraphTitle], v.[OpenGraphDescription],
                   v.[OpenGraphImageId], v.[DisplayVersion]
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
            WHERE t.[IsArchived] = 0
              AND v.[PageId] = @id
            ORDER BY
                CASE WHEN v.[WorkFlowStatusId] = 1 THEN 1 ELSE 0 END DESC, -- WorkFlowStatus.Draft
                v.[CreateDate] DESC;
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

public static class GetRoleDetailsByRoleCodeQueryHandler_GetRoleCodesAsync
{
    public static List<Role> GetRoleCodesAsync(IDbConnection connection)
    {
        const string sql = """
            SELECT r.[RoleId], r.[Title], r.[RoleCode], r.[UserAreaCode]
            FROM [{{schema}}].[Role] AS r
            WHERE r.[RoleCode] IS NOT NULL;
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

public static class GetUpdateCurrentUserCommandByIdQueryHandler_ExecuteAsync
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT TOP (2) u.[Email], u.[FirstName], u.[LastName]
            FROM [{{schema}}].[User] AS u
            WHERE u.[IsSystemAccount] = 0 AND u.[DeletedDate] IS NULL AND u.[DeactivatedDate] IS NULL
              AND u.[UserId] = @userId;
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

public static class GetUpdatePageAccessRuleSetCommandByIdQueryHandler_ExecuteAsync
{
    public static List<Page> ExecuteAsync(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT TOP (2)
                p.[PageId], p.[PageDirectoryId], p.[LocaleId], p.[UrlPath], p.[PageTypeId], p.[CreateDate], p.[CreatorId],
                p.[CustomEntityDefinitionCode], p.[PublishStatusCode], p.[PublishDate], p.[AccessRuleViolationActionId],
                p.[UserAreaCodeForSignInRedirect], p.[LastPublishDate]
            FROM [{{schema}}].[Page] AS p
            WHERE p.[PageId] = @id;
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

public static class GetUpdatePageCommandByIdQueryHandler_ExecuteAsync
{
    public static List<Page> ExecuteAsync(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT TOP (2)
                p.[PageId], p.[PageDirectoryId], p.[LocaleId], p.[UrlPath], p.[PageTypeId], p.[CreateDate], p.[CreatorId],
                p.[CustomEntityDefinitionCode], p.[PublishStatusCode], p.[PublishDate], p.[AccessRuleViolationActionId],
                p.[UserAreaCodeForSignInRedirect], p.[LastPublishDate]
            FROM [{{schema}}].[Page] AS p
            WHERE p.[PageId] = @id;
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

public static class GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler_ExecuteAsync
{
    public static List<PageDirectory> ExecuteAsync(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT TOP (2)
                d.[PageDirectoryId], d.[ParentPageDirectoryId], d.[Name], d.[UrlPath], d.[CreateDate],
                d.[CreatorId], d.[AccessRuleViolationActionId], d.[UserAreaCodeForSignInRedirect]
            FROM [{{schema}}].[PageDirectory] AS d
            WHERE d.[PageDirectoryId] = @id;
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

public static class GetUpdatePageDirectoryCommandByIdQueryHandler_ExecuteAsync
{
    public static List<PageDirectory> ExecuteAsync(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT TOP (2)
                d.[PageDirectoryId], d.[ParentPageDirectoryId], d.[Name], d.[UrlPath], d.[CreateDate],
                d.[CreatorId], d.[AccessRuleViolationActionId], d.[UserAreaCodeForSignInRedirect]
            FROM [{{schema}}].[PageDirectory] AS d
            WHERE d.[PageDirectoryId] = @id;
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

public static class GetUpdatePageDraftVersionCommandByIdQueryHandler_ExecuteAsync
{
    /// <summary>
    /// The value of WorkFlowStatus.Draft, which the source evaluates into the local draft before the query.
    /// </summary>
    private const int Draft = 1;

    public static List<dynamic> ExecuteAsync(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT TOP (2)
                v.[MetaDescription], v.[OpenGraphDescription], v.[OpenGraphImageId], v.[OpenGraphTitle], v.[PageId],
                CAST(CASE WHEN v.[ExcludeFromSitemap] = 0 THEN 1 ELSE 0 END AS bit) AS [ShowInSiteMap],
                v.[Title]
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.[PageTemplateId] = v.[PageTemplateId]
            WHERE t.[IsArchived] = 0
              AND v.[PageId] = @id
              AND v.[WorkFlowStatusId] = @draft;
            """;

        return connection.Query(sql, new { id, draft = Draft }).ToList();
    }
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageVersionBlockCommandByIdQueryHandler_ExecuteAsync
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT TOP (2)
                b.[PageVersionBlockId], b.[PageVersionId], b.[PageTemplateRegionId], b.[PageBlockTypeId],
                b.[SerializedData], b.[Ordering], b.[CreateDate], b.[CreatorId], b.[UpdateDate], b.[PageBlockTypeTemplateId],
                t.[FileName] AS [BlockTypeFileName]
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.[PageBlockTypeId] = b.[PageBlockTypeId]
            WHERE b.[PageVersionBlockId] = @id;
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

public static class GetUpdateUserCommandByIdQueryHandler_ExecuteAsync
{
    public static List<User> ExecuteAsync(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT TOP (2)
                u.[UserId], u.[FirstName], u.[LastName], u.[Email], u.[Username], u.[Password],
                u.[CreateDate], u.[LastPasswordChangeDate], u.[PreviousSignInDate], u.[LastSignInDate],
                u.[RequirePasswordChange], u.[CreatorId], u.[RoleId], u.[UserAreaCode], u.[PasswordHashVersion],
                u.[IsSystemAccount], u.[EmailDomainId], u.[UniqueEmail], u.[UniqueUsername], u.[SecurityStamp],
                u.[AccountVerifiedDate], u.[DeletedDate], u.[DeactivatedDate], u.[DisplayName]
            FROM [{{schema}}].[User] AS u
            WHERE u.[DeletedDate] IS NULL
              AND u.[IsSystemAccount] = 0
              AND u.[UserId] = @id;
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

public static class GetUserDetailsByIdQueryHandler_ExecuteAsync
{
    public static List<User> ExecuteAsync(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT TOP (2)
                u.[UserId], u.[FirstName], u.[LastName], u.[Email], u.[Username], u.[Password],
                u.[CreateDate], u.[LastPasswordChangeDate], u.[PreviousSignInDate], u.[LastSignInDate],
                u.[RequirePasswordChange], u.[CreatorId], u.[RoleId], u.[UserAreaCode], u.[PasswordHashVersion],
                u.[IsSystemAccount], u.[EmailDomainId], u.[UniqueEmail], u.[UniqueUsername], u.[SecurityStamp],
                u.[AccountVerifiedDate], u.[DeletedDate], u.[DeactivatedDate], u.[DisplayName]
            FROM [{{schema}}].[User] AS u
            INNER JOIN [{{schema}}].[Role] AS r ON r.[RoleId] = u.[RoleId]
            WHERE u.[UserId] = @userId;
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

public static class GetUserMicroSummaryByEmailQueryHandler_ExecuteAsync
{
    public static List<User> ExecuteAsync(IDbConnection connection, string userAreaCode, string? email)
    {
        const string sql = """
            SELECT TOP (2)
                u.[UserId], u.[FirstName], u.[LastName], u.[Email], u.[Username], u.[Password],
                u.[CreateDate], u.[LastPasswordChangeDate], u.[PreviousSignInDate], u.[LastSignInDate],
                u.[RequirePasswordChange], u.[CreatorId], u.[RoleId], u.[UserAreaCode], u.[PasswordHashVersion],
                u.[IsSystemAccount], u.[EmailDomainId], u.[UniqueEmail], u.[UniqueUsername], u.[SecurityStamp],
                u.[AccountVerifiedDate], u.[DeletedDate], u.[DeactivatedDate], u.[DisplayName]
            FROM [{{schema}}].[User] AS u
            WHERE u.[UserAreaCode] = @userAreaCode
              AND (u.[Email] = @email OR (u.[Email] IS NULL AND @email IS NULL));
            """;

        return connection.Query<User>(sql, new { userAreaCode, email }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByIdQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByIdQueryHandler_ExecuteAsync
{
    public static List<User> ExecuteAsync(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT TOP (2)
                u.[UserId], u.[FirstName], u.[LastName], u.[Email], u.[Username], u.[Password],
                u.[CreateDate], u.[LastPasswordChangeDate], u.[PreviousSignInDate], u.[LastSignInDate],
                u.[RequirePasswordChange], u.[CreatorId], u.[RoleId], u.[UserAreaCode], u.[PasswordHashVersion],
                u.[IsSystemAccount], u.[EmailDomainId], u.[UniqueEmail], u.[UniqueUsername], u.[SecurityStamp],
                u.[AccountVerifiedDate], u.[DeletedDate], u.[DeactivatedDate], u.[DisplayName]
            FROM [{{schema}}].[User] AS u
            WHERE u.[UserId] = @userId;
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

public static class GetUserMicroSummaryByUsernameQueryHandler_ExecuteAsync
{
    public static List<User> ExecuteAsync(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        const string sql = """
            SELECT TOP (2)
                u.[UserId], u.[FirstName], u.[LastName], u.[Email], u.[Username], u.[Password],
                u.[CreateDate], u.[LastPasswordChangeDate], u.[PreviousSignInDate], u.[LastSignInDate],
                u.[RequirePasswordChange], u.[CreatorId], u.[RoleId], u.[UserAreaCode], u.[PasswordHashVersion],
                u.[IsSystemAccount], u.[EmailDomainId], u.[UniqueEmail], u.[UniqueUsername], u.[SecurityStamp],
                u.[AccountVerifiedDate], u.[DeletedDate], u.[DeactivatedDate], u.[DisplayName]
            FROM [{{schema}}].[User] AS u
            WHERE u.[UserAreaCode] = @userAreaCode
              AND u.[UniqueUsername] = @uniqueUsername;
            """;

        return connection.Query<User>(sql, new { userAreaCode, uniqueUsername }).ToList();
    }
}
```

FILE: GetUserSummaryByIdQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserSummaryByIdQueryHandler_ExecuteAsync
{
    public static List<User> ExecuteAsync(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT TOP (2)
                u.[UserId], u.[FirstName], u.[LastName], u.[Email], u.[Username], u.[Password],
                u.[CreateDate], u.[LastPasswordChangeDate], u.[PreviousSignInDate], u.[LastSignInDate],
                u.[RequirePasswordChange], u.[CreatorId], u.[RoleId], u.[UserAreaCode], u.[PasswordHashVersion],
                u.[IsSystemAccount], u.[EmailDomainId], u.[UniqueEmail], u.[UniqueUsername], u.[SecurityStamp],
                u.[AccountVerifiedDate], u.[DeletedDate], u.[DeactivatedDate], u.[DisplayName]
            FROM [{{schema}}].[User] AS u
            INNER JOIN [{{schema}}].[Role] AS r ON r.[RoleId] = u.[RoleId]
            WHERE u.[UserId] = @userId;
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

public static class ValidateUserAccountVerificationByEmailQueryHandler_RunAdditionalValidationAsync
{
    public static List<dynamic> RunAdditionalValidationAsync(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT TOP (2) u.[Email]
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
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder with the user's email address (value deliberately not reproduced here); it was ignored and not used in the translation.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, model name, knowledge cutoff, current date); only the model name was used, to fill the 'model' field of this report."
  ],
  "assumptions": [
    "All entity and query files use the namespace of the input entities, Cofoundry.Domain.Data, because the query files must use the entity namespace.",
    "CofoundryDbContext.cs and the *Map.cs files have no Dapper counterpart. Their content is folded into the entities and the SQL: table names, the {{schema}} schema, the column renames ImageCropAnchorLocationId -> DefaultAnchorLocation and ParentPageGroupId -> ParentGroupId, which are done with SQL aliases, and the joins along the configured foreign keys.",
    "Entities keep only the column properties. Navigation properties, collections, interfaces and helper methods are dropped (some helpers reference types outside the excerpt). The [Obsolete] attributes on the grouping classes are kept.",
    "Property types follow the nullability of the columns where the input disagrees with the schema: User.IsSystemAccount is bool?, PageDirectory.AccessRuleViolationActionId is int?, UserArea.Name is string?.",
    "IsUtc value converters are not reproduced: Dapper returns datetime2 values with DateTimeKind.Unspecified. The values themselves are the same.",
    "Naming. Each translated query is one static class named <HandlerName>_<SourceMethodName>, in a file of the same name. The method keeps the source method that runs the query, including the 'Async' suffix. When a query is composed in a helper and executed in ExecuteAsync, the method is named after ExecuteAsync.",
    "Method parameters are named after the source value, camel-cased: query.PageId -> pageId, query.Id -> id, dbPage.PageDirectoryId -> pageDirectoryId. Locals that carry input data (userId, pageVersionId, email, uniqueUsername) are parameters.",
    "Constant locals are not parameters. draft = WorkFlowStatus.Draft and publishStatusQueryId = PublishStatusQuery.Latest are private constants passed to the SQL.",
    "Enum values (taken from memory, not verified): WorkFlowStatus.Draft = 1, WorkFlowStatus.Published = 4, PublishStatusQuery.Latest = 0.",
    "Include/ThenInclude are not materialized; each query returns the rows of its root entity. Reference includes on required foreign keys become INNER JOINs where EF uses them for filtering or where they cannot change the row set; optional ones are omitted.",
    "Where EF adds key ordering for collection includes, the same tie-breaker columns are appended (PageBlockType, PageDirectory, Page, PageDirectoryClosure).",
    "FirstOrDefault is translated as TOP (1) and SingleOrDefault as TOP (2), mirroring EF's SQL. The caller applies first/single semantics. ToDictionary and ToArray results are returned as lists.",
    "Projections (anonymous types, query models, DTOs, scalars) return List<dynamic>. When a projection holds whole entities (PageGroup + Creator, PageDirectory + Creator, PageVersionBlock + BlockTypeFileName), the columns are flattened, and the Creator's columns are prefixed 'Creator_'.",
    "In the entity micro-summary queries, EntityDefinitionName and EntityDefinitionCode come from the in-memory entity definition repository, not the database. They are left out of the SQL and are not method parameters.",
    "GetPageVersionSummariesByPageIdQueryHandler.Query is translated without the paging of ToPagedResultAsync, whose page number and size are outside the source query; the full ordered list is returned.",
    "Negating a bool column (!x) is translated as x = 0. This matches EF's '= CAST(0 AS bit)', so NULL IsSystemAccount rows are excluded as in EF.",
    "Email equality on a nullable parameter uses (col = @p OR (col IS NULL AND @p IS NULL)), equivalent to EF's null-parameter compensation. Count == 0 and Any become COUNT/EXISTS wrapped in CASE ... AS bit.",
    "String parameters are sent with Dapper's default nvarchar typing. For char/varchar columns the matched rows are the same as with EF's typed parameters.",
    "Queries the input leaves out or comments out (GetRegionsAsync, the FilterByStatus branches, the CountAsync of NumPages, the in-memory LINQ) are not translated."
  ]
}
```