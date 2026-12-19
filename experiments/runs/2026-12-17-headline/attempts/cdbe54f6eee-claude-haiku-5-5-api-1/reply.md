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

FILE: AuthenticateUserCredentialsQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class AuthenticateUserCredentialsQuery
{
    public static List<User> Execute(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        const string sql = """
            SELECT TOP (1) *
            FROM {{schema}}.[User]
            WHERE UserAreaCode = @userAreaCode
              AND IsSystemAccount = 0
              AND DeletedDate IS NULL
              AND DeactivatedDate IS NULL
              AND UniqueUsername = @uniqueUsername;
            """;

        return connection.Query<User>(sql, new { userAreaCode, uniqueUsername }).ToList();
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
    public static List<Locale> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT *
            FROM {{schema}}.[Locale]
            WHERE IsActive = 1
            ORDER BY LocaleName;
            """;

        return connection.Query<Locale>(sql, new { }).ToList();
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
    public static List<PageBlockType> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT *
            FROM {{schema}}.[PageBlockType]
            WHERE IsArchived = 0
            ORDER BY Name;
            """;

        return connection.Query<PageBlockType>(sql, new { }).ToList();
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
    public static List<PageDirectory> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT *
            FROM {{schema}}.[PageDirectory];
            """;

        return connection.Query<PageDirectory>(sql, new { }).ToList();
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
    public static List<dynamic> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT GroupName AS Name,
                   PageGroupId,
                   ParentPageGroupId AS ParentGroupId
            FROM {{schema}}.[PageGroup]
            ORDER BY GroupName;
            """;

        return connection.Query<dynamic>(sql, new { }).ToList();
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
    public static List<PageTemplate> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT *
            FROM {{schema}}.[PageTemplate]
            WHERE IsArchived = 0
            ORDER BY FileName;
            """;

        return connection.Query<PageTemplate>(sql, new { }).ToList();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdQuery
{
    public static List<Page> Execute(IDbConnection connection, int pageId)
    {
        const string sql = """
            SELECT *
            FROM {{schema}}.[Page]
            WHERE PageId = @pageId;
            """;

        return connection.Query<Page>(sql, new { pageId }).ToList();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdInheritedRulesQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdInheritedRulesQuery
{
    public static List<PageDirectoryClosure> Execute(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT c.*
            FROM {{schema}}.[PageDirectoryClosure] c
            WHERE c.DescendantPageDirectoryId = @pageDirectoryId
              AND EXISTS (
                  SELECT 1
                  FROM {{schema}}.[PageDirectoryAccessRule] r
                  WHERE r.PageDirectoryId = c.AncestorPageDirectoryId
              )
            ORDER BY c.Distance DESC;
            """;

        return connection.Query<PageDirectoryClosure>(sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQuery
{
    public static List<PageDirectory> Execute(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT *
            FROM {{schema}}.[PageDirectory]
            WHERE PageDirectoryId = @pageDirectoryId;
            """;

        return connection.Query<PageDirectory>(sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdInheritedRulesQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdInheritedRulesQuery
{
    public static List<PageDirectoryClosure> Execute(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT c.*
            FROM {{schema}}.[PageDirectoryClosure] c
            WHERE c.DescendantPageDirectoryId = @pageDirectoryId
              AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
              AND EXISTS (
                  SELECT 1
                  FROM {{schema}}.[PageDirectoryAccessRule] r
                  WHERE r.PageDirectoryId = c.AncestorPageDirectoryId
              )
            ORDER BY c.Distance DESC;
            """;

        return connection.Query<PageDirectoryClosure>(sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDetailsByIdQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageDetailsByIdQuery
{
    // Assumed values of WorkFlowStatus.Draft and WorkFlowStatus.Published; to be verified.
    private const int DraftWorkFlowStatusId = 1;
    private const int PublishedWorkFlowStatusId = 2;

    public static List<PageVersion> Execute(IDbConnection connection, int pageId)
    {
        const string sql = """
            SELECT TOP (1) v.*
            FROM {{schema}}.[PageVersion] v
            INNER JOIN {{schema}}.[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @pageId
            ORDER BY CASE WHEN v.WorkFlowStatusId = @draftWorkFlowStatusId THEN 1 ELSE 0 END DESC,
                     CASE WHEN v.WorkFlowStatusId = @publishedWorkFlowStatusId THEN 1 ELSE 0 END DESC,
                     v.CreateDate DESC;
            """;

        return connection.Query<PageVersion>(sql, new
        {
            pageId,
            draftWorkFlowStatusId = DraftWorkFlowStatusId,
            publishedWorkFlowStatusId = PublishedWorkFlowStatusId
        }).ToList();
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
    public static List<dynamic> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT d.*,
                   (SELECT COUNT(*)
                    FROM {{schema}}.[Page] p
                    WHERE p.PageDirectoryId = d.PageDirectoryId) AS NumPages
            FROM {{schema}}.[PageDirectory] d;
            """;

        return connection.Query<dynamic>(sql, new { }).ToList();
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
    // Assumed value of PublishStatusQuery.Latest; to be verified.
    private const short LatestPublishStatusQueryId = 1;

    public static List<Page> Execute(IDbConnection connection, IEnumerable<int> pageIds)
    {
        const string sql = """
            SELECT p.*
            FROM {{schema}}.[PagePublishStatusQuery] q
            INNER JOIN {{schema}}.[Page] p ON p.PageId = q.PageId
            INNER JOIN {{schema}}.[PageVersion] v ON v.PageVersionId = q.PageVersionId
            INNER JOIN {{schema}}.[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
            WHERE q.PublishStatusQueryId = @publishStatusQueryId
              AND t.IsArchived = 0
              AND q.PageId IN @pageIds;
            """;

        return connection.Query<Page>(sql, new
        {
            publishStatusQueryId = LatestPublishStatusQueryId,
            pageIds
        }).ToList();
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
    public static List<PageTemplate> Execute(IDbConnection connection, int pageTemplateId)
    {
        const string sql = """
            SELECT *
            FROM {{schema}}.[PageTemplate]
            WHERE PageTemplateId = @pageTemplateId;
            """;

        return connection.Query<PageTemplate>(sql, new { pageTemplateId }).ToList();
    }
}
```

FILE: GetRoleDetailsByRoleCodeQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetRoleDetailsByRoleCodeQuery
{
    public static List<Role> Execute(IDbConnection connection, string roleCode)
    {
        const string sql = """
            SELECT *
            FROM {{schema}}.[Role]
            WHERE RoleCode = @roleCode;
            """;

        return connection.Query<Role>(sql, new { roleCode }).ToList();
    }
}
```

FILE: GetUpdateCurrentUserCommandByIdQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdateCurrentUserCommandByIdQuery
{
    public static List<dynamic> Execute(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT u.Email,
                   u.FirstName,
                   u.LastName
            FROM {{schema}}.[User] u
            WHERE u.IsSystemAccount = 0
              AND u.DeletedDate IS NULL
              AND u.DeactivatedDate IS NULL
              AND u.UserId = @userId;
            """;

        return connection.Query<dynamic>(sql, new { userId }).ToList();
    }
}
```

FILE: GetUpdatePageDirectoryCommandByIdQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryCommandByIdQuery
{
    public static List<PageDirectory> Execute(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT *
            FROM {{schema}}.[PageDirectory]
            WHERE PageDirectoryId = @id;
            """;

        return connection.Query<PageDirectory>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDraftVersionCommandByIdQuery
{
    // Assumed value of WorkFlowStatus.Draft; to be verified.
    private const int DraftWorkFlowStatusId = 1;

    public static List<dynamic> Execute(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT v.MetaDescription,
                   v.OpenGraphDescription,
                   v.OpenGraphImageId,
                   v.OpenGraphTitle,
                   v.PageId,
                   CAST(CASE WHEN v.ExcludeFromSitemap = 0 THEN 1 ELSE 0 END AS bit) AS ShowInSiteMap,
                   v.Title
            FROM {{schema}}.[PageVersion] v
            INNER JOIN {{schema}}.[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @id
              AND v.WorkFlowStatusId = @draftWorkFlowStatusId;
            """;

        return connection.Query<dynamic>(sql, new { id, draftWorkFlowStatusId = DraftWorkFlowStatusId }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByIdQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByIdQuery
{
    public static List<User> Execute(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT *
            FROM {{schema}}.[User]
            WHERE UserId = @userId;
            """;

        return connection.Query<User>(sql, new { userId }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByEmailQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByEmailQuery
{
    public static List<User> Execute(IDbConnection connection, string userAreaCode, string email)
    {
        const string sql = """
            SELECT *
            FROM {{schema}}.[User]
            WHERE UserAreaCode = @userAreaCode
              AND Email = @email;
            """;

        return connection.Query<User>(sql, new { userAreaCode, email }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByUsernameQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByUsernameQuery
{
    public static List<User> Execute(IDbConnection connection, string userAreaCode, string username)
    {
        const string sql = """
            SELECT *
            FROM {{schema}}.[User]
            WHERE UserAreaCode = @userAreaCode
              AND UniqueUsername = @username;
            """;

        return connection.Query<User>(sql, new { userAreaCode, username }).ToList();
    }
}
```

FILE: GetUpdateUserCommandByIdQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdateUserCommandByIdQuery
{
    public static List<User> Execute(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT *
            FROM {{schema}}.[User]
            WHERE DeletedDate IS NULL
              AND IsSystemAccount = 0
              AND UserId = @id;
            """;

        return connection.Query<User>(sql, new { id }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not available to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace Cofoundry.Domain.Data is used for all entity and query files, as the entity namespace of the input; query files use it as the rules require.",
    "Entity files hold only the columns of their table as properties. Navigation properties, collections, methods and the Obsolete attributes are left out; the classes of the obsolete grouping system are translated without the attribute.",
    "Table names are written in [Table] attributes and in SQL with the placeholder schema; User is bracketed in SQL because it is a reserved word. Table annotations use the names given by the map files.",
    "The DbContext, the EntityTypeConfiguration map files and the excerpt helpers have no role among the allowed roles and are not translated as files; their table names, schema, keys, column names and lengths are carried by the entity classes and the SQL.",
    "PageGroup.ParentGroupId maps to column ParentPageGroupId, following the excerpt's correction. ImageAsset.DefaultAnchorLocation is int? mapped to ImageCropAnchorLocationId, following the excerpt.",
    "Method name is Execute in every query class; class names are the handler names without the Handler suffix; parameters are the camelCase names of the source query properties, and the caller passes them in that order after the connection.",
    "Include() navigations are not loaded: each query returns only the rows of its main table or the projected columns; a second query would be needed for included collections.",
    "Dapper maps columns by name, case-insensitively; SELECT star returns columns of the table, extra columns are ignored by Dapper. FirstOrDefault and SingleOrDefault are written as TOP (1) or as a plain filter on a key, as EF translates them.",
    "Assumed values to verify: WorkFlowStatus.Draft = 1 and WorkFlowStatus.Published = 2; PublishStatusQuery.Latest = 1 (stored as smallint). Wrong values would change which rows are returned.",
    "The excerpt's rewritten parts are followed: FilterActive of PageTemplate, PageBlockType and PageVersion is IsArchived = 0 on the template; FilterActive of PagePublishStatusQuery is IsArchived = 0 on its version's template; FilterActive of Page does nothing.",
    "Inherited access rules are separate queries. Their pageDirectoryId is taken by the caller from the PageDirectoryId of the page or directory row, because the handler reads it from the row, not from the query.",
    "Email and username parameters of the user queries are passed by the caller already normalized or uniquified (IUserDataFormatter is outside this translation); the SQL compares them as given.",
    "Role code lookup: the handler's dictionary comparison is case-sensitive, the SQL comparison follows the column collation, which is usually case-insensitive; the rows may differ for role codes that differ only in case.",
    "GetUpdateCurrentUserCommandByIdQuery takes userId from the user context; GetUpdatePageDirectoryCommandByIdQuery does not raise the root-directory error, which stays with the caller.",
    "Not given a query file, because their table reads are done through another query, a cache, a mapper, a domain repository, a write, a paging helper not in the excerpt, a SpecificVersion or run-time-chosen branch, or a scalar count: AuthenticateUserCredentialsQueryHandler writes (rehash, logging) and its max-attempts check; GetAllPageGroupSummariesQueryHandler; GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler and GetPageVersionEntityMicroSummariesByIdRangeQueryHandler and GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler (definition from repository); GetPageDetailsByIdQueryHandler region and route steps; GetPageRegionDetailsByPageVersionIdQueryHandler (its region read is missing from the excerpt); GetPageRenderDetailsByIdQueryHandler and GetPageRenderDetailsByIdRangeQueryHandler and GetPageRenderSummaryByIdQueryHandler (run-time publish-status branches); GetPageVersionBlockRenderDetailsByIdQueryHandler; GetPageRouteLookupQueryHandler (several reads, mapped in memory); GetPageTemplateDetailsByIdQueryHandler count; GetPageVersionSummariesByPageIdQueryHandler (paged); GetUpdatePageAccessRuleSetCommandByIdQueryHandler, GetUpdatePageCommandByIdQueryHandler, GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler and GetUpdatePageVersionBlockCommandByIdQueryHandler (extra joins or includes not translated); GetUserSummaryByIdQueryHandler; GetUserDetailsByIdQueryHandler; ValidateUserAccountVerificationByEmailQueryHandler; GetUpdatePageDraftVersionCommandByIdQueryHandler is translated; GetPageSummariesByIdRangeQueryHandler is translated.",
    "Type of the excerpt's ImageAsset.DefaultAnchorLocation remains int? in the entity; no query returns the ImageAsset table.",
    "Dapper is called with the methods Query<T> and Query<dynamic> with anonymous parameter objects; no other package is used; the connection is supplied by the caller and is not opened or disposed here."
  ]
}
```