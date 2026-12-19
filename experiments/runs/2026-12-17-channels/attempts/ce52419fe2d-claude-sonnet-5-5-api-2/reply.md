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

FILE: UserArea.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("UserArea", Schema = "{{schema}}")]
public class UserArea
{
    public string UserAreaCode { get; set; } = string.Empty;
    public string? Name { get; set; }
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

FILE: ImageAsset.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("ImageAsset", Schema = "{{schema}}")]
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
    public int CreatorId { get; set; }
    public DateTime CreateDate { get; set; }
    public int Ordering { get; set; }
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
    public int? AccessRuleViolationActionId { get; set; }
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

FILE: PageDirectoryPath.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("PageDirectoryPath", Schema = "{{schema}}")]
public class PageDirectoryPath
{
    public int PageDirectoryId { get; set; }
    public string FullUrlPath { get; set; } = string.Empty;
    public int Depth { get; set; }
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
    public DateTime CreateDate { get; set; }
    public bool IsCustomEntityRegion { get; set; }
    public DateTime UpdateDate { get; set; }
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
    public string FileName { get; set; } = string.Empty;
    public DateTime CreateDate { get; set; }
    public string? Description { get; set; }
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

FILE: PageGroup.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("PageGroup", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Cofoundry.Domain.Data;

[Table("PageGroupItem", Schema = "{{schema}}")]
public class PageGroupItem
{
    public int PageId { get; set; }
    public int PageGroupId { get; set; }
    public int Ordering { get; set; }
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
            SELECT TOP (1) u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.UserAreaCode = @userAreaCode
              AND u.IsSystemAccount = 0
              AND u.DeletedDate IS NULL
              AND u.DeactivatedDate IS NULL
              AND u.UniqueUsername = @uniqueUsername
            """;
        return connection.Query<User>(sql, new { userAreaCode, uniqueUsername }).AsList();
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
    public static List<Locale> GetAllLocales(IDbConnection connection)
    {
        const string sql = """
            SELECT l.*
            FROM [{{schema}}].[Locale] AS l
            WHERE l.IsActive = 1
            ORDER BY l.LocaleName
            """;
        return connection.Query<Locale>(sql).AsList();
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
    public static List<PageBlockType> Query(IDbConnection connection)
    {
        const string sql = """
            SELECT p.*
            FROM [{{schema}}].[PageBlockType] AS p
            WHERE p.IsArchived = 0
            ORDER BY p.Name
            """;
        return connection.Query<PageBlockType>(sql).AsList();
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
    public static List<PageDirectory> ExecuteAsync(IDbConnection connection)
    {
        const string sql = """
            SELECT d.*
            FROM [{{schema}}].[PageDirectory] AS d
            """;
        return connection.Query<PageDirectory>(sql).AsList();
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
    public static List<dynamic> ExecuteAsync(IDbConnection connection)
    {
        const string sql = """
            SELECT g.GroupName AS Name,
                   g.PageGroupId AS PageGroupId,
                   g.ParentPageGroupId AS ParentGroupId
            FROM [{{schema}}].[PageGroup] AS g
            ORDER BY g.GroupName
            """;
        return connection.Query<dynamic>(sql).AsList();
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
    public static List<dynamic> ExecuteAsync(IDbConnection connection)
    {
        const string sql = """
            SELECT g.PageGroupId AS PageGroup_PageGroupId,
                   g.GroupName AS PageGroup_GroupName,
                   g.ParentPageGroupId AS PageGroup_ParentPageGroupId,
                   g.CreateDate AS PageGroup_CreateDate,
                   g.CreatorId AS PageGroup_CreatorId,
                   c.UserId AS Creator_UserId,
                   c.FirstName AS Creator_FirstName,
                   c.LastName AS Creator_LastName,
                   c.Email AS Creator_Email,
                   c.Username AS Creator_Username,
                   c.Password AS Creator_Password,
                   c.CreateDate AS Creator_CreateDate,
                   c.LastPasswordChangeDate AS Creator_LastPasswordChangeDate,
                   c.PreviousSignInDate AS Creator_PreviousSignInDate,
                   c.LastSignInDate AS Creator_LastSignInDate,
                   c.RequirePasswordChange AS Creator_RequirePasswordChange,
                   c.CreatorId AS Creator_CreatorId,
                   c.RoleId AS Creator_RoleId,
                   c.UserAreaCode AS Creator_UserAreaCode,
                   c.PasswordHashVersion AS Creator_PasswordHashVersion,
                   c.IsSystemAccount AS Creator_IsSystemAccount,
                   c.EmailDomainId AS Creator_EmailDomainId,
                   c.UniqueEmail AS Creator_UniqueEmail,
                   c.UniqueUsername AS Creator_UniqueUsername,
                   c.SecurityStamp AS Creator_SecurityStamp,
                   c.AccountVerifiedDate AS Creator_AccountVerifiedDate,
                   c.DeletedDate AS Creator_DeletedDate,
                   c.DeactivatedDate AS Creator_DeactivatedDate,
                   c.DisplayName AS Creator_DisplayName,
                   (SELECT COUNT(*) FROM [{{schema}}].[PageGroupItem] AS i WHERE i.PageGroupId = g.PageGroupId) AS NumPages
            FROM [{{schema}}].[PageGroup] AS g
            INNER JOIN [{{schema}}].[User] AS c ON c.UserId = g.CreatorId
            ORDER BY g.GroupName
            """;
        return connection.Query<dynamic>(sql).AsList();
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
    public static List<PageTemplate> ExecuteAsync(IDbConnection connection)
    {
        const string sql = """
            SELECT t.*
            FROM [{{schema}}].[PageTemplate] AS t
            WHERE t.IsArchived = 0
            ORDER BY t.FileName
            """;
        return connection.Query<PageTemplate>(sql).AsList();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandlerExecuteAsync.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdQueryHandlerExecuteAsync
{
    public static List<Page> ExecuteAsync(IDbConnection connection, int PageId)
    {
        const string sql = """
            SELECT p.*
            FROM [{{schema}}].[Page] AS p
            WHERE p.PageId = @PageId
            """;
        return connection.Query<Page>(sql, new { PageId }).AsList();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandlerMapInheritedRules.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdQueryHandlerMapInheritedRules
{
    public static List<PageDirectoryClosure> MapInheritedRules(IDbConnection connection, int PageDirectoryId)
    {
        const string sql = """
            SELECT c.*
            FROM [{{schema}}].[PageDirectoryClosure] AS c
            WHERE c.DescendantPageDirectoryId = @PageDirectoryId
              AND EXISTS (SELECT 1
                          FROM [{{schema}}].[PageDirectoryAccessRule] AS r
                          WHERE r.PageDirectoryId = c.AncestorPageDirectoryId)
            ORDER BY c.Distance DESC
            """;
        return connection.Query<PageDirectoryClosure>(sql, new { PageDirectoryId }).AsList();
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
    public static List<PageVersion> GetPageVersionByIdAsync(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT TOP (1) v.*
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @id
            ORDER BY CASE WHEN v.WorkFlowStatusId = 0 THEN 1 ELSE 0 END DESC,
                     CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
                     v.CreateDate DESC
            """;
        return connection.Query<PageVersion>(sql, new { id }).AsList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandlerExecuteAsync.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandlerExecuteAsync
{
    public static List<PageDirectory> ExecuteAsync(IDbConnection connection, int PageDirectoryId)
    {
        const string sql = """
            SELECT d.*
            FROM [{{schema}}].[PageDirectory] AS d
            WHERE d.PageDirectoryId = @PageDirectoryId
            """;
        return connection.Query<PageDirectory>(sql, new { PageDirectoryId }).AsList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandlerMapInheritedRules.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandlerMapInheritedRules
{
    public static List<PageDirectoryClosure> MapInheritedRules(IDbConnection connection, int PageDirectoryId)
    {
        const string sql = """
            SELECT c.*
            FROM [{{schema}}].[PageDirectoryClosure] AS c
            WHERE c.DescendantPageDirectoryId = @PageDirectoryId
              AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
              AND EXISTS (SELECT 1
                          FROM [{{schema}}].[PageDirectoryAccessRule] AS r
                          WHERE r.PageDirectoryId = c.AncestorPageDirectoryId)
            ORDER BY c.Distance DESC
            """;
        return connection.Query<PageDirectoryClosure>(sql, new { PageDirectoryId }).AsList();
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
    public static List<dynamic> ExecuteAsync(IDbConnection connection, IEnumerable<int> PageDirectoryIds)
    {
        const string sql = """
            SELECT d.PageDirectoryId AS RootEntityId,
                   COALESCE(d.Name, d.UrlPath) AS RootEntityTitle
            FROM [{{schema}}].[PageDirectory] AS d
            WHERE d.PageDirectoryId IN @PageDirectoryIds
            """;
        return connection.Query<dynamic>(sql, new { PageDirectoryIds }).AsList();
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
    public static List<dynamic> ExecuteAsync(IDbConnection connection)
    {
        const string sql = """
            SELECT c.UserId AS Creator_UserId,
                   c.FirstName AS Creator_FirstName,
                   c.LastName AS Creator_LastName,
                   c.Email AS Creator_Email,
                   c.Username AS Creator_Username,
                   c.Password AS Creator_Password,
                   c.CreateDate AS Creator_CreateDate,
                   c.LastPasswordChangeDate AS Creator_LastPasswordChangeDate,
                   c.PreviousSignInDate AS Creator_PreviousSignInDate,
                   c.LastSignInDate AS Creator_LastSignInDate,
                   c.RequirePasswordChange AS Creator_RequirePasswordChange,
                   c.CreatorId AS Creator_CreatorId,
                   c.RoleId AS Creator_RoleId,
                   c.UserAreaCode AS Creator_UserAreaCode,
                   c.PasswordHashVersion AS Creator_PasswordHashVersion,
                   c.IsSystemAccount AS Creator_IsSystemAccount,
                   c.EmailDomainId AS Creator_EmailDomainId,
                   c.UniqueEmail AS Creator_UniqueEmail,
                   c.UniqueUsername AS Creator_UniqueUsername,
                   c.SecurityStamp AS Creator_SecurityStamp,
                   c.AccountVerifiedDate AS Creator_AccountVerifiedDate,
                   c.DeletedDate AS Creator_DeletedDate,
                   c.DeactivatedDate AS Creator_DeactivatedDate,
                   c.DisplayName AS Creator_DisplayName,
                   d.PageDirectoryId AS PageDirectory_PageDirectoryId,
                   d.ParentPageDirectoryId AS PageDirectory_ParentPageDirectoryId,
                   d.Name AS PageDirectory_Name,
                   d.UrlPath AS PageDirectory_UrlPath,
                   d.CreateDate AS PageDirectory_CreateDate,
                   d.CreatorId AS PageDirectory_CreatorId,
                   d.AccessRuleViolationActionId AS PageDirectory_AccessRuleViolationActionId,
                   d.UserAreaCodeForSignInRedirect AS PageDirectory_UserAreaCodeForSignInRedirect,
                   (SELECT COUNT(*) FROM [{{schema}}].[Page] AS p WHERE p.PageDirectoryId = d.PageDirectoryId) AS NumPages
            FROM [{{schema}}].[PageDirectory] AS d
            INNER JOIN [{{schema}}].[User] AS c ON c.UserId = d.CreatorId
            """;
        return connection.Query<dynamic>(sql).AsList();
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
    public static List<PageVersionBlock> GetPageVersionBlocksAsync(IDbConnection connection, int PageVersionId)
    {
        const string sql = """
            SELECT b.*
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.PageBlockTypeId = b.PageBlockTypeId
            WHERE bt.IsArchived = 0
              AND b.PageVersionId = @PageVersionId
            """;
        return connection.Query<PageVersionBlock>(sql, new { PageVersionId }).AsList();
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandlerQueryPageAsync.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdQueryHandlerQueryPageAsync
{
    public static List<PageVersion> QueryPageAsync(IDbConnection connection, int PageId, int PageVersionId)
    {
        const string sql = """
            SELECT TOP (1) v.*
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @PageId
              AND v.PageVersionId = @PageVersionId
            """;
        return connection.Query<PageVersion>(sql, new { PageId, PageVersionId }).AsList();
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandlerGetPageBlocksAsync.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdQueryHandlerGetPageBlocksAsync
{
    public static List<PageVersionBlock> GetPageBlocksAsync(IDbConnection connection, int PageVersionId)
    {
        const string sql = """
            SELECT b.*
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.PageBlockTypeId = b.PageBlockTypeId
            WHERE bt.IsArchived = 0
              AND b.PageVersionId = @PageVersionId
            """;
        return connection.Query<PageVersionBlock>(sql, new { PageVersionId }).AsList();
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
    public static List<PageVersionBlock> GetPageBlocksAsync(IDbConnection connection, IEnumerable<int> versionIds)
    {
        const string sql = """
            SELECT b.*
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.PageBlockTypeId = b.PageBlockTypeId
            WHERE bt.IsArchived = 0
              AND b.PageVersionId IN @versionIds
            """;
        return connection.Query<PageVersionBlock>(sql, new { versionIds }).AsList();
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
    public static List<PageVersion> QueryPageAsync(IDbConnection connection, int PageId, int PageVersionId)
    {
        const string sql = """
            SELECT TOP (1) v.*
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @PageId
              AND v.PageVersionId = @PageVersionId
            """;
        return connection.Query<PageVersion>(sql, new { PageId, PageVersionId }).AsList();
    }
}
```

FILE: GetPageRouteLookupQueryHandlerGetPagesAsync.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandlerGetPagesAsync
{
    public static List<Page> GetPagesAsync(IDbConnection connection)
    {
        const string sql = """
            SELECT p.*
            FROM [{{schema}}].[Page] AS p
            """;
        return connection.Query<Page>(sql).AsList();
    }
}
```

FILE: GetPageRouteLookupQueryHandlerGetPageVersionsAsync.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandlerGetPageVersionsAsync
{
    public static List<dynamic> GetPageVersionsAsync(IDbConnection connection)
    {
        const string sql = """
            SELECT v.PageId,
                   v.PageVersionId,
                   v.Title,
                   v.WorkFlowStatusId,
                   v.CreateDate,
                   v.ExcludeFromSitemap,
                   v.PageTemplateId
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
            """;
        return connection.Query<dynamic>(sql).AsList();
    }
}
```

FILE: GetPageRouteLookupQueryHandlerGetPageTemplatesAsync.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandlerGetPageTemplatesAsync
{
    public static List<dynamic> GetPageTemplatesAsync(IDbConnection connection)
    {
        const string sql = """
            SELECT t.PageTemplateId,
                   CAST(CASE WHEN EXISTS (SELECT 1
                                          FROM [{{schema}}].[PageTemplateRegion] AS s
                                          WHERE s.PageTemplateId = t.PageTemplateId AND s.IsCustomEntityRegion = 0)
                             THEN 1 ELSE 0 END AS bit) AS HasPageRegions,
                   CAST(CASE WHEN EXISTS (SELECT 1
                                          FROM [{{schema}}].[PageTemplateRegion] AS s
                                          WHERE s.PageTemplateId = t.PageTemplateId AND s.IsCustomEntityRegion = 1)
                             THEN 1 ELSE 0 END AS bit) AS HasCustomEntityRegions
            FROM [{{schema}}].[PageTemplate] AS t
            WHERE t.IsArchived = 0
            """;
        return connection.Query<dynamic>(sql).AsList();
    }
}
```

FILE: GetPageRouteLookupQueryHandlerGetAccessRulesAsync.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandlerGetAccessRulesAsync
{
    public static List<PageAccessRule> GetAccessRulesAsync(IDbConnection connection)
    {
        const string sql = """
            SELECT r.*
            FROM [{{schema}}].[PageAccessRule] AS r
            ORDER BY r.UserAreaCode, r.RoleId
            """;
        return connection.Query<PageAccessRule>(sql).AsList();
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
    public static List<Page> QueryPages(IDbConnection connection, IEnumerable<int> PageIds)
    {
        const string sql = """
            SELECT pg.*
            FROM [{{schema}}].[PagePublishStatusQuery] AS q
            INNER JOIN [{{schema}}].[Page] AS pg ON pg.PageId = q.PageId
            INNER JOIN [{{schema}}].[PageVersion] AS v ON v.PageVersionId = q.PageVersionId
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            WHERE q.PublishStatusQueryId = 0
              AND t.IsArchived = 0
              AND q.PageId IN @PageIds
            """;
        return connection.Query<Page>(sql, new { PageIds }).AsList();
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
    public static List<PageTemplate> ExecuteAsync(IDbConnection connection, int PageTemplateId)
    {
        const string sql = """
            SELECT l.*
            FROM [{{schema}}].[PageTemplate] AS l
            WHERE l.PageTemplateId = @PageTemplateId
            """;
        return connection.Query<PageTemplate>(sql, new { PageTemplateId }).AsList();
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
    public static List<dynamic> ExecuteAsync(IDbConnection connection, IEnumerable<int> PageVersionBlockIds)
    {
        const string sql = """
            SELECT m.PageVersionBlockId AS ChildEntityId,
                   v.PageId AS RootEntityId,
                   v.Title AS RootEntityTitle,
                   CAST(CASE WHEN (SELECT COUNT(*)
                                   FROM [{{schema}}].[PagePublishStatusQuery] AS q
                                   WHERE q.PageVersionId = v.PageVersionId) = 0
                             THEN 1 ELSE 0 END AS bit) AS IsPreviousVersion
            FROM [{{schema}}].[PageVersionBlock] AS m
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.PageBlockTypeId = m.PageBlockTypeId
            INNER JOIN [{{schema}}].[PageVersion] AS v ON v.PageVersionId = m.PageVersionId
            WHERE bt.IsArchived = 0
              AND m.PageVersionBlockId IN @PageVersionBlockIds
            """;
        return connection.Query<dynamic>(sql, new { PageVersionBlockIds }).AsList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandlerExecuteAsync.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdQueryHandlerExecuteAsync
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection, int PageVersionBlockId)
    {
        const string sql = """
            SELECT m.PageVersionBlockId AS PageBlock_PageVersionBlockId,
                   m.PageVersionId AS PageBlock_PageVersionId,
                   m.PageTemplateRegionId AS PageBlock_PageTemplateRegionId,
                   m.PageBlockTypeId AS PageBlock_PageBlockTypeId,
                   m.SerializedData AS PageBlock_SerializedData,
                   m.Ordering AS PageBlock_Ordering,
                   m.CreateDate AS PageBlock_CreateDate,
                   m.CreatorId AS PageBlock_CreatorId,
                   m.UpdateDate AS PageBlock_UpdateDate,
                   m.PageBlockTypeTemplateId AS PageBlock_PageBlockTypeTemplateId,
                   bt.FileName AS BlockTypeFileName
            FROM [{{schema}}].[PageVersionBlock] AS m
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.PageBlockTypeId = m.PageBlockTypeId
            WHERE bt.IsArchived = 0
              AND m.PageVersionBlockId = @PageVersionBlockId
            """;
        return connection.Query<dynamic>(sql, new { PageVersionBlockId }).AsList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandlerGetOrderedBlockIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdQueryHandlerGetOrderedBlockIds
{
    public static List<dynamic> GetOrderedBlockIds(IDbConnection connection, int PageVersionId, int PageTemplateRegionId)
    {
        const string sql = """
            SELECT m.PageVersionBlockId
            FROM [{{schema}}].[PageVersionBlock] AS m
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.PageBlockTypeId = m.PageBlockTypeId
            WHERE bt.IsArchived = 0
              AND m.PageVersionId = @PageVersionId
              AND m.PageTemplateRegionId = @PageTemplateRegionId
            ORDER BY m.Ordering
            """;
        return connection.Query<dynamic>(sql, new { PageVersionId, PageTemplateRegionId }).AsList();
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
    public static List<dynamic> ExecuteAsync(IDbConnection connection, IEnumerable<int> PageVersionIds)
    {
        const string sql = """
            SELECT v.PageVersionId AS ChildEntityId,
                   v.PageId AS RootEntityId,
                   v.Title AS RootEntityTitle,
                   CAST(CASE WHEN (SELECT COUNT(*)
                                   FROM [{{schema}}].[PagePublishStatusQuery] AS q
                                   WHERE q.PageVersionId = v.PageVersionId) = 0
                             THEN 1 ELSE 0 END AS bit) AS IsPreviousVersion
            FROM [{{schema}}].[PageVersion] AS v
            WHERE v.PageVersionId IN @PageVersionIds
            """;
        return connection.Query<dynamic>(sql, new { PageVersionIds }).AsList();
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
    public static List<PageVersion> Query(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT v.*
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @id
            ORDER BY CASE WHEN v.WorkFlowStatusId = 0 THEN 1 ELSE 0 END DESC,
                     v.CreateDate DESC
            """;
        return connection.Query<PageVersion>(sql, new { id }).AsList();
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
    public static List<Role> GetRoleCodesAsync(IDbConnection connection)
    {
        const string sql = """
            SELECT r.*
            FROM [{{schema}}].[Role] AS r
            WHERE r.RoleCode IS NOT NULL
            """;
        return connection.Query<Role>(sql).AsList();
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
    public static List<dynamic> ExecuteAsync(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT u.Email, u.FirstName, u.LastName
            FROM [{{schema}}].[User] AS u
            WHERE u.IsSystemAccount = 0
              AND u.DeletedDate IS NULL
              AND u.DeactivatedDate IS NULL
              AND u.UserId = @userId
            """;
        return connection.Query<dynamic>(sql, new { userId }).AsList();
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
    public static List<Page> ExecuteAsync(IDbConnection connection, int Id)
    {
        const string sql = """
            SELECT p.*
            FROM [{{schema}}].[Page] AS p
            WHERE p.PageId = @Id
            """;
        return connection.Query<Page>(sql, new { Id }).AsList();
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
    public static List<Page> ExecuteAsync(IDbConnection connection, int Id)
    {
        const string sql = """
            SELECT p.*
            FROM [{{schema}}].[Page] AS p
            WHERE p.PageId = @Id
            """;
        return connection.Query<Page>(sql, new { Id }).AsList();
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
    public static List<PageDirectory> ExecuteAsync(IDbConnection connection, int Id)
    {
        const string sql = """
            SELECT d.*
            FROM [{{schema}}].[PageDirectory] AS d
            WHERE d.PageDirectoryId = @Id
            """;
        return connection.Query<PageDirectory>(sql, new { Id }).AsList();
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
    public static List<PageDirectory> ExecuteAsync(IDbConnection connection, int Id)
    {
        const string sql = """
            SELECT d.*
            FROM [{{schema}}].[PageDirectory] AS d
            WHERE d.PageDirectoryId = @Id
            """;
        return connection.Query<PageDirectory>(sql, new { Id }).AsList();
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
    public static List<dynamic> ExecuteAsync(IDbConnection connection, int Id)
    {
        const string sql = """
            SELECT v.MetaDescription,
                   v.OpenGraphDescription,
                   v.OpenGraphImageId,
                   v.OpenGraphTitle,
                   v.PageId,
                   CAST(CASE WHEN v.ExcludeFromSitemap = 0 THEN 1 ELSE 0 END AS bit) AS ShowInSiteMap,
                   v.Title
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @Id
              AND v.WorkFlowStatusId = 0
            """;
        return connection.Query<dynamic>(sql, new { Id }).AsList();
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
    public static List<dynamic> ExecuteAsync(IDbConnection connection, int Id)
    {
        const string sql = """
            SELECT b.PageVersionBlockId AS PageBlock_PageVersionBlockId,
                   b.PageVersionId AS PageBlock_PageVersionId,
                   b.PageTemplateRegionId AS PageBlock_PageTemplateRegionId,
                   b.PageBlockTypeId AS PageBlock_PageBlockTypeId,
                   b.SerializedData AS PageBlock_SerializedData,
                   b.Ordering AS PageBlock_Ordering,
                   b.CreateDate AS PageBlock_CreateDate,
                   b.CreatorId AS PageBlock_CreatorId,
                   b.UpdateDate AS PageBlock_UpdateDate,
                   b.PageBlockTypeTemplateId AS PageBlock_PageBlockTypeTemplateId,
                   bt.FileName AS BlockTypeFileName
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.PageBlockTypeId = b.PageBlockTypeId
            WHERE b.PageVersionBlockId = @Id
            """;
        return connection.Query<dynamic>(sql, new { Id }).AsList();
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
    public static List<User> ExecuteAsync(IDbConnection connection, int Id)
    {
        const string sql = """
            SELECT u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.DeletedDate IS NULL
              AND u.IsSystemAccount = 0
              AND u.UserId = @Id
            """;
        return connection.Query<User>(sql, new { Id }).AsList();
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
    public static List<User> ExecuteAsync(IDbConnection connection, int UserId)
    {
        const string sql = """
            SELECT u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.UserId = @UserId
            """;
        return connection.Query<User>(sql, new { UserId }).AsList();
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
    public static List<User> ExecuteAsync(IDbConnection connection, string UserAreaCode, string email)
    {
        const string sql = """
            SELECT u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.UserAreaCode = @UserAreaCode
              AND u.Email = @email
            """;
        return connection.Query<User>(sql, new { UserAreaCode, email }).AsList();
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
    public static List<User> Query(IDbConnection connection, int UserId)
    {
        const string sql = """
            SELECT u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.UserId = @UserId
            """;
        return connection.Query<User>(sql, new { UserId }).AsList();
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
    public static List<User> ExecuteAsync(IDbConnection connection, string UserAreaCode, string uniqueUsername)
    {
        const string sql = """
            SELECT u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.UserAreaCode = @UserAreaCode
              AND u.UniqueUsername = @uniqueUsername
            """;
        return connection.Query<User>(sql, new { UserAreaCode, uniqueUsername }).AsList();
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
    public static List<User> ExecuteAsync(IDbConnection connection, int UserId)
    {
        const string sql = """
            SELECT u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.UserId = @UserId
            """;
        return connection.Query<User>(sql, new { UserId }).AsList();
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
    public static List<dynamic> RunAdditionalValidationAsync(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT u.Email
            FROM [{{schema}}].[User] AS u
            WHERE u.UserId = @userId
            """;
        return connection.Query<dynamic>(sql, new { userId }).AsList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); I do not know the exact version string",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "No tool, search, file access or extra context was used or supplied; the work is from this message and my own knowledge only.",
    "Namespace: the entity classes and the query classes use the namespace of the input, Cofoundry.Domain.Data, as a file-scoped namespace. The query classes sit in the same namespace as the entities.",
    "One entity class per table (29), with only column properties. Navigation properties, collections, methods and interfaces are dropped. Each class carries [Table(\"<name>\", Schema = \"{{schema}}\")]. Property types follow the columns: nullable columns give nullable types, so User.IsSystemAccount is bool?, PageDirectory.AccessRuleViolationActionId is int? and PageVersion.MetaDescription is string?. NOT NULL string columns default to string.Empty.",
    "Dapper maps by column name, so two properties are renamed to their columns: ImageAsset.DefaultAnchorLocation became ImageCropAnchorLocationId, and PageGroup.ParentGroupId became ParentPageGroupId. The PageGroupMicroSummary projection still outputs the alias ParentGroupId.",
    "Query files: one class per query, and the file name equals the class name. A handler with a single query gets the handler's class name. A handler with several queries gets the handler name plus the method name as the class name. The method keeps the name of the source method: ExecuteAsync for inline queries, otherwise the private method's name (GetUserAsync, Query, QueryPageAsync, …). The methods are synchronous and return List<T>, despite the Async suffix in some names.",
    "Parameter names: if the SQL value comes directly from a property of the source query, the parameter has that property's name (PageId, UserId, Id, PageIds, …). Otherwise it has the name of the source's local or method parameter (userAreaCode, uniqueUsername, email, userId, id, versionIds). Values the source took from an in-memory object get a scalar parameter: PageDirectoryId from dbPage.PageDirectoryId, and PageVersionId and PageTemplateRegionId from the block. The query-object parameter query is replaced by its properties. Collections are IEnumerable<int> and use Dapper's IN @name expansion.",
    "Include/ThenInclude are not translated: only the rows of the root entity are returned, since the entity classes have no navigation properties. The loaded collections are not fetched, for example PageBlockType.PageBlockTemplates, PageDirectory.AccessRules and Page.AccessRules.",
    "Queries whose projection holds whole entities (GetAllPageGroupSummaries, GetPageDirectoryTree, GetPageVersionBlockRenderDetailsById, GetUpdatePageVersionBlockCommandById) return List<dynamic>. Each column of an entity-valued member is prefixed with the member name (Creator_UserId, PageGroup_GroupName, PageBlock_Ordering, …). Scalar members keep their own name.",
    "Scalar projections (Select of one column) also return List<dynamic>, for example the block ids from GetOrderedBlockIds and the Email from ValidateUserAccountVerificationByEmail.",
    "ToDictionaryAsync with key and value selectors but no Select (GetRoleDetailsByRoleCode) materializes entities in EF, so it returns List<Role>. The same call after a Select (GetPageDirectoryEntityMicroSummariesByIdRange) returns the projection.",
    "Values EF would take from in-memory objects, not from the database, are omitted from the projections: EntityDefinitionName and EntityDefinitionCode of the micro-summary queries. The ExecutionDate, which only fed the left-out FilterByStatus, is not a parameter either.",
    "Queries that the input itself leaves out (marked in the excerpt notes) are not translated: GetRegionsAsync, the FilterByStatus branches, the NumPages count of GetPageTemplateDetailsById, GetPageRouteLookup's in-memory LINQ, the password rehash. Queries only composed into another one (QueryBlock) are folded into the executed query.",
    "GetPageVersionSummariesByPageId: only Query(id) is translated. The ToPagedResultAsync paging (skip/take and count) is not part of the visible source, so no paging parameters are added.",
    "FirstOrDefault queries become SELECT TOP (1). SingleOrDefault queries select by key or by a filter without TOP, since Dapper returns all matching rows and the caller takes the single one.",
    "!IsSystemAccount is translated as IsSystemAccount = 0, like EF does, so rows with a NULL IsSystemAccount are excluded. !HasValue of a nullable date is IS NULL. Booleans computed in the projection are CAST(... AS bit).",
    "Enum values are not in the input and are assumed from my memory of Cofoundry: WorkFlowStatus Draft = 0 and Published = 1, PublishStatusQuery Latest = 0. If the project's values differ, the literals 0 and 1 in the SQL of GetPageDetailsById, GetPageVersionSummariesByPageId, GetUpdatePageDraftVersionCommandById and GetPageSummariesByIdRange have to change.",
    "String parameters are sent as Dapper's default nvarchar; comparisons against char columns return the same rows.",
    "SQL is written as raw string literals containing [{{schema}}] before [Table], so the schema placeholder is replaced textually before compilation."
  ]
}
```