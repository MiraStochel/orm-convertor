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

[Obsolete("The image asset grouping system will be revised in an upcomming release.")]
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

[Obsolete("The image asset grouping system will be revised in an upcomming release.")]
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

[Obsolete("The page grouping system will be revised in an upcomming release.")]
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

[Obsolete("The page grouping system will be revised in an upcomming release.")]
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

    public string MetaDescription { get; set; } = string.Empty;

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
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class AuthenticateUserCredentialsQuery
{
    public static List<User> Execute(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        return connection.Query<User>("""
            SELECT TOP (1) u.*
            FROM [{{schema}}].[User] u
            WHERE u.UserAreaCode = @userAreaCode
              AND u.IsSystemAccount = 0
              AND u.DeletedDate IS NULL
              AND u.DeactivatedDate IS NULL
              AND u.UniqueUsername = @uniqueUsername
            """, new { userAreaCode, uniqueUsername }).ToList();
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
    public static List<Locale> Execute(IDbConnection connection)
    {
        return connection.Query<Locale>("""
            SELECT l.*
            FROM [{{schema}}].[Locale] l
            WHERE l.IsActive = 1
            ORDER BY l.LocaleName
            """).ToList();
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
    public static List<PageBlockType> Execute(IDbConnection connection)
    {
        return connection.Query<PageBlockType>("""
            SELECT b.*
            FROM [{{schema}}].[PageBlockType] b
            WHERE b.IsArchived = 0
            ORDER BY b.Name
            """).ToList();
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
    public static List<PageDirectory> Execute(IDbConnection connection)
    {
        return connection.Query<PageDirectory>("""
            SELECT d.*
            FROM [{{schema}}].[PageDirectory] d
            """).ToList();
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
    public static List<dynamic> Execute(IDbConnection connection)
    {
        return connection.Query<dynamic>("""
            SELECT g.GroupName AS Name, g.PageGroupId, g.ParentPageGroupId AS ParentGroupId
            FROM [{{schema}}].[PageGroup] g
            ORDER BY g.GroupName
            """).ToList();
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
    public static List<dynamic> Execute(IDbConnection connection)
    {
        return connection.Query<dynamic>("""
            SELECT g.*, g.ParentPageGroupId AS ParentGroupId,
                (SELECT COUNT(*) FROM [{{schema}}].[PageGroupItem] i WHERE i.PageGroupId = g.PageGroupId) AS NumPages
            FROM [{{schema}}].[PageGroup] g
            ORDER BY g.GroupName
            """).ToList();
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
    public static List<PageTemplate> Execute(IDbConnection connection)
    {
        return connection.Query<PageTemplate>("""
            SELECT t.*
            FROM [{{schema}}].[PageTemplate] t
            WHERE t.IsArchived = 0
            ORDER BY t.FileName
            """).ToList();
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
    public static List<Page> Execute(IDbConnection connection, int pageId)
    {
        return connection.Query<Page>("""
            SELECT p.*
            FROM [{{schema}}].[Page] p
            WHERE p.PageId = @pageId
            """, new { pageId }).ToList();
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
    public static List<dynamic> Execute(IDbConnection connection, int pageDirectoryId)
    {
        return connection.Query<dynamic>("""
            SELECT c.AncestorPageDirectoryId, c.DescendantPageDirectoryId, c.Distance, a.*
            FROM [{{schema}}].[PageDirectoryClosure] c
            INNER JOIN [{{schema}}].[PageDirectory] a ON a.PageDirectoryId = c.AncestorPageDirectoryId
            WHERE c.DescendantPageDirectoryId = @pageDirectoryId
              AND EXISTS (SELECT 1 FROM [{{schema}}].[PageDirectoryAccessRule] r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId)
            ORDER BY c.Distance DESC
            """, new { pageDirectoryId }).ToList();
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
    public static List<PageVersion> Execute(IDbConnection connection, int pageId)
    {
        return connection.Query<PageVersion>("""
            SELECT TOP (1) v.*
            FROM [{{schema}}].[PageVersion] v
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @pageId
            ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
                     CASE WHEN v.WorkFlowStatusId = 2 THEN 1 ELSE 0 END DESC,
                     v.CreateDate DESC
            """, new { pageId }).ToList();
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
    public static List<PageDirectory> Execute(IDbConnection connection, int pageDirectoryId)
    {
        return connection.Query<PageDirectory>("""
            SELECT d.*
            FROM [{{schema}}].[PageDirectory] d
            WHERE d.PageDirectoryId = @pageDirectoryId
            """, new { pageDirectoryId }).ToList();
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
    public static List<dynamic> Execute(IDbConnection connection, int pageDirectoryId)
    {
        return connection.Query<dynamic>("""
            SELECT c.AncestorPageDirectoryId, c.DescendantPageDirectoryId, c.Distance, a.*
            FROM [{{schema}}].[PageDirectoryClosure] c
            INNER JOIN [{{schema}}].[PageDirectory] a ON a.PageDirectoryId = c.AncestorPageDirectoryId
            WHERE c.DescendantPageDirectoryId = @pageDirectoryId
              AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
              AND EXISTS (SELECT 1 FROM [{{schema}}].[PageDirectoryAccessRule] r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId)
            ORDER BY c.Distance DESC
            """, new { pageDirectoryId }).ToList();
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
    public static List<dynamic> Execute(IDbConnection connection, IEnumerable<int> pageDirectoryIds)
    {
        return connection.Query<dynamic>("""
            SELECT d.PageDirectoryId AS RootEntityId, COALESCE(d.Name, d.UrlPath) AS RootEntityTitle
            FROM [{{schema}}].[PageDirectory] d
            WHERE d.PageDirectoryId IN @pageDirectoryIds
            """, new { pageDirectoryIds }).ToList();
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
    public static List<dynamic> Execute(IDbConnection connection)
    {
        return connection.Query<dynamic>("""
            SELECT d.*,
                (SELECT COUNT(*) FROM [{{schema}}].[Page] p WHERE p.PageDirectoryId = d.PageDirectoryId) AS NumPages
            FROM [{{schema}}].[PageDirectory] d
            """).ToList();
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRegionDetailsByPageVersionIdQuery
{
    public static List<dynamic> Execute(IDbConnection connection, int pageVersionId)
    {
        return connection.Query<dynamic>("""
            SELECT r.PageTemplateRegionId, r.Name
            FROM [{{schema}}].[PageVersion] v
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
            INNER JOIN [{{schema}}].[PageTemplateRegion] r ON r.PageTemplateId = t.PageTemplateId
            WHERE v.PageVersionId = @pageVersionId
              AND t.IsArchived = 0
              AND r.IsCustomEntityRegion = 0
            ORDER BY r.UpdateDate
            """, new { pageVersionId }).ToList();
    }
}
```

FILE: GetPageVersionBlocksByPageVersionIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlocksByPageVersionIdQuery
{
    public static List<PageVersionBlock> Execute(IDbConnection connection, int pageVersionId)
    {
        return connection.Query<PageVersionBlock>("""
            SELECT b.*
            FROM [{{schema}}].[PageVersionBlock] b
            INNER JOIN [{{schema}}].[PageBlockType] bt ON bt.PageBlockTypeId = b.PageBlockTypeId
            WHERE bt.IsArchived = 0
              AND b.PageVersionId = @pageVersionId
            """, new { pageVersionId }).ToList();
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
    public static List<PageVersion> Execute(IDbConnection connection, int pageId, int pageVersionId)
    {
        return connection.Query<PageVersion>("""
            SELECT TOP (1) v.*
            FROM [{{schema}}].[PageVersion] v
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @pageId
              AND v.PageVersionId = @pageVersionId
            """, new { pageId, pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdPublishStatusQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdPublishStatusQuery
{
    public static List<PageVersion> Execute(IDbConnection connection, int pageId, short publishStatus)
    {
        return connection.Query<PageVersion>("""
            SELECT TOP (1) v.*
            FROM [{{schema}}].[PagePublishStatusQuery] q
            INNER JOIN [{{schema}}].[PageVersion] v ON v.PageVersionId = q.PageVersionId
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
            WHERE q.PageId = @pageId
              AND q.PublishStatusQueryId = @publishStatus
              AND t.IsArchived = 0
            """, new { pageId, publishStatus }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdRangeQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdRangeQuery
{
    public static List<PageVersion> Execute(IDbConnection connection, IEnumerable<int> pageIds, short publishStatus)
    {
        return connection.Query<PageVersion>("""
            SELECT v.*
            FROM [{{schema}}].[PagePublishStatusQuery] q
            INNER JOIN [{{schema}}].[PageVersion] v ON v.PageVersionId = q.PageVersionId
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
            WHERE q.PublishStatusQueryId = @publishStatus
              AND t.IsArchived = 0
              AND q.PageId IN @pageIds
            """, new { pageIds, publishStatus }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdRangeBlocksQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdRangeBlocksQuery
{
    public static List<PageVersionBlock> Execute(IDbConnection connection, IEnumerable<int> pageVersionIds)
    {
        return connection.Query<PageVersionBlock>("""
            SELECT b.*
            FROM [{{schema}}].[PageVersionBlock] b
            INNER JOIN [{{schema}}].[PageBlockType] bt ON bt.PageBlockTypeId = b.PageBlockTypeId
            WHERE bt.IsArchived = 0
              AND b.PageVersionId IN @pageVersionIds
            """, new { pageVersionIds }).ToList();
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
    public static List<PageVersion> Execute(IDbConnection connection, int pageId, int pageVersionId)
    {
        return connection.Query<PageVersion>("""
            SELECT TOP (1) v.*
            FROM [{{schema}}].[PageVersion] v
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @pageId
              AND v.PageVersionId = @pageVersionId
            """, new { pageId, pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderSummaryByIdPublishStatusQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderSummaryByIdPublishStatusQuery
{
    public static List<PageVersion> Execute(IDbConnection connection, int pageId, short publishStatus)
    {
        return connection.Query<PageVersion>("""
            SELECT TOP (1) v.*
            FROM [{{schema}}].[PagePublishStatusQuery] q
            INNER JOIN [{{schema}}].[PageVersion] v ON v.PageVersionId = q.PageVersionId
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
            WHERE q.PageId = @pageId
              AND q.PublishStatusQueryId = @publishStatus
              AND t.IsArchived = 0
            """, new { pageId, publishStatus }).ToList();
    }
}
```

FILE: GetPageRouteLookupQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQuery
{
    public static List<Page> Execute(IDbConnection connection)
    {
        return connection.Query<Page>("""
            SELECT p.*
            FROM [{{schema}}].[Page] p
            """).ToList();
    }
}
```

FILE: GetPageRouteLookupVersionsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupVersionsQuery
{
    public static List<dynamic> Execute(IDbConnection connection)
    {
        return connection.Query<dynamic>("""
            SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId
            FROM [{{schema}}].[PageVersion] v
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
            """).ToList();
    }
}
```

FILE: GetPageRouteLookupTemplatesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupTemplatesQuery
{
    public static List<dynamic> Execute(IDbConnection connection)
    {
        return connection.Query<dynamic>("""
            SELECT t.PageTemplateId,
                CAST(CASE WHEN EXISTS (SELECT 1 FROM [{{schema}}].[PageTemplateRegion] r WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = 0) THEN 1 ELSE 0 END AS bit) AS HasPageRegions,
                CAST(CASE WHEN EXISTS (SELECT 1 FROM [{{schema}}].[PageTemplateRegion] r WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = 1) THEN 1 ELSE 0 END AS bit) AS HasCustomEntityRegions
            FROM [{{schema}}].[PageTemplate] t
            WHERE t.IsArchived = 0
            """).ToList();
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
    public static List<PageAccessRule> Execute(IDbConnection connection)
    {
        return connection.Query<PageAccessRule>("""
            SELECT r.*
            FROM [{{schema}}].[PageAccessRule] r
            ORDER BY r.UserAreaCode, r.RoleId
            """).ToList();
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
    public static List<Page> Execute(IDbConnection connection, IEnumerable<int> pageIds, short publishStatus)
    {
        return connection.Query<Page>("""
            SELECT p.*
            FROM [{{schema}}].[PagePublishStatusQuery] q
            INNER JOIN [{{schema}}].[PageVersion] v ON v.PageVersionId = q.PageVersionId
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
            INNER JOIN [{{schema}}].[Page] p ON p.PageId = q.PageId
            WHERE q.PublishStatusQueryId = @publishStatus
              AND t.IsArchived = 0
              AND q.PageId IN @pageIds
            """, new { pageIds, publishStatus }).ToList();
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
    public static List<PageTemplate> Execute(IDbConnection connection, int pageTemplateId)
    {
        return connection.Query<PageTemplate>("""
            SELECT t.*
            FROM [{{schema}}].[PageTemplate] t
            WHERE t.PageTemplateId = @pageTemplateId
            """, new { pageTemplateId }).ToList();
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
    public static List<dynamic> Execute(IDbConnection connection, IEnumerable<int> pageVersionBlockIds)
    {
        return connection.Query<dynamic>("""
            SELECT b.PageVersionBlockId AS ChildEntityId, v.PageId AS RootEntityId, v.Title AS RootEntityTitle,
                CAST(CASE WHEN NOT EXISTS (SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] q WHERE q.PageVersionId = v.PageVersionId) THEN 1 ELSE 0 END AS bit) AS IsPreviousVersion
            FROM [{{schema}}].[PageVersionBlock] b
            INNER JOIN [{{schema}}].[PageBlockType] bt ON bt.PageBlockTypeId = b.PageBlockTypeId
            INNER JOIN [{{schema}}].[PageVersion] v ON v.PageVersionId = b.PageVersionId
            WHERE bt.IsArchived = 0
              AND b.PageVersionBlockId IN @pageVersionBlockIds
            """, new { pageVersionBlockIds }).ToList();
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
    public static List<dynamic> Execute(IDbConnection connection, int pageVersionBlockId)
    {
        return connection.Query<dynamic>("""
            SELECT b.*, bt.FileName AS BlockTypeFileName
            FROM [{{schema}}].[PageVersionBlock] b
            INNER JOIN [{{schema}}].[PageBlockType] bt ON bt.PageBlockTypeId = b.PageBlockTypeId
            WHERE bt.IsArchived = 0
              AND b.PageVersionBlockId = @pageVersionBlockId
            """, new { pageVersionBlockId }).ToList();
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
    public static List<dynamic> Execute(IDbConnection connection, int pageVersionId, int pageTemplateRegionId)
    {
        return connection.Query<dynamic>("""
            SELECT b.PageVersionBlockId
            FROM [{{schema}}].[PageVersionBlock] b
            INNER JOIN [{{schema}}].[PageBlockType] bt ON bt.PageBlockTypeId = b.PageBlockTypeId
            WHERE bt.IsArchived = 0
              AND b.PageVersionId = @pageVersionId
              AND b.PageTemplateRegionId = @pageTemplateRegionId
            ORDER BY b.Ordering
            """, new { pageVersionId, pageTemplateRegionId }).ToList();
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
    public static List<dynamic> Execute(IDbConnection connection, IEnumerable<int> pageVersionIds)
    {
        return connection.Query<dynamic>("""
            SELECT v.PageVersionId AS ChildEntityId, v.PageId AS RootEntityId, v.Title AS RootEntityTitle,
                CAST(CASE WHEN NOT EXISTS (SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] q WHERE q.PageVersionId = v.PageVersionId) THEN 1 ELSE 0 END AS bit) AS IsPreviousVersion
            FROM [{{schema}}].[PageVersion] v
            WHERE v.PageVersionId IN @pageVersionIds
            """, new { pageVersionIds }).ToList();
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
    public static List<PageVersion> Execute(IDbConnection connection, int pageId, int pageNumber, int pageSize)
    {
        return connection.Query<PageVersion>("""
            SELECT v.*
            FROM [{{schema}}].[PageVersion] v
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @pageId
            ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, v.CreateDate DESC
            OFFSET (@pageNumber - 1) * @pageSize ROWS FETCH NEXT @pageSize ROWS ONLY
            """, new { pageId, pageNumber, pageSize }).ToList();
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
    public static List<Role> Execute(IDbConnection connection, string roleCode)
    {
        return connection.Query<Role>("""
            SELECT r.*
            FROM [{{schema}}].[Role] r
            WHERE r.RoleCode = @roleCode
            """, new { roleCode }).ToList();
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
    public static List<dynamic> Execute(IDbConnection connection, int userId)
    {
        return connection.Query<dynamic>("""
            SELECT u.Email, u.FirstName, u.LastName
            FROM [{{schema}}].[User] u
            WHERE u.IsSystemAccount = 0
              AND u.DeletedDate IS NULL
              AND u.DeactivatedDate IS NULL
              AND u.UserId = @userId
            """, new { userId }).ToList();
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
    public static List<dynamic> Execute(IDbConnection connection, int id)
    {
        return connection.Query<dynamic>("""
            SELECT p.PageId, p.UserAreaCodeForSignInRedirect, p.AccessRuleViolationActionId
            FROM [{{schema}}].[Page] p
            WHERE p.PageId = @id
            """, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdAccessRulesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageAccessRuleSetCommandByIdAccessRulesQuery
{
    public static List<dynamic> Execute(IDbConnection connection, int id)
    {
        return connection.Query<dynamic>("""
            SELECT r.PageAccessRuleId, r.UserAreaCode, r.RoleId
            FROM [{{schema}}].[PageAccessRule] r
            WHERE r.PageId = @id
            """, new { id }).ToList();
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
    public static List<Page> Execute(IDbConnection connection, int id)
    {
        return connection.Query<Page>("""
            SELECT p.*
            FROM [{{schema}}].[Page] p
            WHERE p.PageId = @id
            """, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageCommandByIdTagsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageCommandByIdTagsQuery
{
    public static List<dynamic> Execute(IDbConnection connection, int id)
    {
        return connection.Query<dynamic>("""
            SELECT t.TagText
            FROM [{{schema}}].[PageTag] pt
            INNER JOIN [{{schema}}].[Tag] t ON t.TagId = pt.TagId
            WHERE pt.PageId = @id
            ORDER BY t.TagText
            """, new { id }).ToList();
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
    public static List<PageDirectory> Execute(IDbConnection connection, int id)
    {
        return connection.Query<PageDirectory>("""
            SELECT d.*
            FROM [{{schema}}].[PageDirectory] d
            WHERE d.PageDirectoryId = @id
            """, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdAccessRulesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryAccessRuleSetCommandByIdAccessRulesQuery
{
    public static List<dynamic> Execute(IDbConnection connection, int id)
    {
        return connection.Query<dynamic>("""
            SELECT r.PageDirectoryAccessRuleId, r.UserAreaCode, r.RoleId
            FROM [{{schema}}].[PageDirectoryAccessRule] r
            WHERE r.PageDirectoryId = @id
            """, new { id }).ToList();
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
    public static List<PageDirectory> Execute(IDbConnection connection, int id)
    {
        return connection.Query<PageDirectory>("""
            SELECT d.*
            FROM [{{schema}}].[PageDirectory] d
            WHERE d.PageDirectoryId = @id
            """, new { id }).ToList();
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
    public static List<PageVersion> Execute(IDbConnection connection, int id)
    {
        return connection.Query<PageVersion>("""
            SELECT v.*
            FROM [{{schema}}].[PageVersion] v
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @id
              AND v.WorkFlowStatusId = 1
            """, new { id }).ToList();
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
    public static List<dynamic> Execute(IDbConnection connection, int id)
    {
        return connection.Query<dynamic>("""
            SELECT b.*, bt.FileName AS BlockTypeFileName
            FROM [{{schema}}].[PageVersionBlock] b
            INNER JOIN [{{schema}}].[PageBlockType] bt ON bt.PageBlockTypeId = b.PageBlockTypeId
            WHERE b.PageVersionBlockId = @id
            """, new { id }).ToList();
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
    public static List<User> Execute(IDbConnection connection, int id)
    {
        return connection.Query<User>("""
            SELECT u.*
            FROM [{{schema}}].[User] u
            WHERE u.DeletedDate IS NULL
              AND u.IsSystemAccount = 0
              AND u.UserId = @id
            """, new { id }).ToList();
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
    public static List<User> Execute(IDbConnection connection, int userId)
    {
        return connection.Query<User>("""
            SELECT u.*
            FROM [{{schema}}].[User] u
            WHERE u.UserId = @userId
            """, new { userId }).ToList();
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
    public static List<User> Execute(IDbConnection connection, string userAreaCode, string email)
    {
        return connection.Query<User>("""
            SELECT u.*
            FROM [{{schema}}].[User] u
            WHERE u.UserAreaCode = @userAreaCode
              AND u.Email = @email
            """, new { userAreaCode, email }).ToList();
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
    public static List<User> Execute(IDbConnection connection, int userId)
    {
        return connection.Query<User>("""
            SELECT u.*
            FROM [{{schema}}].[User] u
            WHERE u.UserId = @userId
            """, new { userId }).ToList();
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
    public static List<User> Execute(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        return connection.Query<User>("""
            SELECT u.*
            FROM [{{schema}}].[User] u
            WHERE u.UserAreaCode = @userAreaCode
              AND u.UniqueUsername = @uniqueUsername
            """, new { userAreaCode, uniqueUsername }).ToList();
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
    public static List<User> Execute(IDbConnection connection, int userId)
    {
        return connection.Query<User>("""
            SELECT u.*
            FROM [{{schema}}].[User] u
            WHERE u.UserId = @userId
            """, new { userId }).ToList();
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
    public static List<dynamic> Execute(IDbConnection connection, int userId)
    {
        return connection.Query<dynamic>("""
            SELECT u.Email
            FROM [{{schema}}].[User] u
            WHERE u.UserId = @userId
            """, new { userId }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes and query files use namespace Cofoundry.Domain.Data, the namespace of the input entity classes. Entity classes carry only column-backed properties; navigation properties and collections are not mapped.",
    "Every entity has a Table attribute with Schema = {{schema}}. Every SQL table reference is written [{{schema}}].[Table]; User and Role are bracketed because they are keywords or risky identifiers.",
    "Column names follow the property names. Renamed columns are ImageAsset.DefaultAnchorLocation <- ImageCropAnchorLocationId and PageGroup.ParentGroupId <- ParentPageGroupId; both use Column attributes and explicit SQL aliases.",
    "Column types are inferred from the C# types and the configured lengths. Columns without configuration (for example PageBlockType.IsArchived, Page.UserAreaCodeForSignInRedirect, NameHash varbinary) are assumed to have the names and types the property implies.",
    "ImageAsset, Page, PageDirectory, PageVersion, PageVersionBlock, PageTemplate, PageTemplateRegion, PageBlockType, User and Role audit columns (CreateDate, CreatorId, UpdateDate, UpdaterId) are assumed to be named as the properties are, as produced by the audit mapping helpers that are not in the input.",
    "Each EF query becomes one Dapper query file. A handler with several database statements becomes several files, named by the statement (for example ...InheritedRulesQuery, ...PublishStatusQuery, ...BlocksQuery, ...TagsQuery, ...AccessRulesQuery, and the four GetPageRouteLookup files).",
    "Each file has one method named Execute. Methods return List<Entity> when the EF query returns entity rows, and List<dynamic> when it returns a projection.",
    "Include of navigations (Creator, Role, PageTags, AccessRules, PageDirectoryLocales, PageTemplateRegions, PageBlockTemplates, Tag and others) is not translated into the same method; the result rows are the root rows of each query. Navigation data used by mappers outside the input must be fetched by separate queries by the caller.",
    "Required navigation filters (for example !PageTemplate.IsArchived, !PageBlockType.IsArchived, !PageVersion.PageTemplate.IsArchived) are translated to INNER JOINs, which keeps the same rows for non-null foreign keys.",
    "The filter helper FilterActive is not in the input; it is assumed to mean PageTemplate.IsArchived = 0 for the page version and publish-status queries.",
    "FilterByStatus is assumed to filter only PagePublishStatusQuery.PublishStatusQueryId. The numeric PublishStatusQuery value is passed as short publishStatus; the caller passes (short)PublishStatusQuery.Latest for GetPageSummariesByIdRangeQuery, which has no publishStatus parameter in the input.",
    "The WorkFlowStatus values are assumed to be Draft = 1 and Published = 2, because the enum is not in the input.",
    "In handlers where the DB statement is commented out or missing, the commented EF query was translated: GetPageRegionDetailsByPageVersionIdQuery (GetRegionsAsync), the publish-status branches of GetPageRenderDetailsByIdQuery and GetPageRenderSummaryByIdQuery, and GetPageRenderDetailsByIdRangeQuery (GetPagesAsync).",
    "The PageDirectory and PageVersion ordering is kept with CASE expressions (descending booleans) and the same sort keys as the EF OrderBy calls.",
    "GetPageVersionSummariesByPageIdQuery assumes the paging base query has PageNumber (1-based) and PageSize, passed as pageNumber and pageSize. The total count query from ToPagedResultAsync is not translated.",
    "GetRoleDetailsByRoleCodeQuery takes roleCode and filters by RoleCode, so it returns the role for one code. The handler's cache dictionary of all coded roles is not reproduced, and the follow-up GetByIdAsync is not in the input.",
    "AuthenticateUserCredentialsQuery receives uniqueUsername already formatted by IUserDataFormatter.UniquifyUsername; GetUserMicroSummaryByEmailQuery receives the email already normalized by NormalizeEmail; GetUserMicroSummaryByUsernameQuery receives the uniqueUsername already formatted. These formatters are not in the input.",
    "The definition data (EntityDefinitionCode and EntityDefinitionName) that the EF handlers take from IEntityDefinitionRepository is not read from the database and is not added by the query files; the caller supplies it.",
    "The stub and non-database parts of the input are not translated: GetPageVersionBlockRenderDetailsByIdQueryHandler.GetCustomTemplate (always null), the commented count in GetPageTemplateDetailsByIdQueryHandler (not executed), the commented version of GetPageRenderDetailsByIdRangeQueryHandler.GetPageRoutesAsync (calls another query), and calls to other queries, repositories and commands.",
    "The SpecificVersion check (throw when PublishStatus is SpecificVersion in the range handler) is not in the query files; the caller must not call GetPageRenderDetailsByIdRangeQuery with SpecificVersion.",
    "Dates are read as DateTime with kind Unspecified, whereas EF with IsUtc may return kind Utc. The process runs in UTC, so the values are the same.",
    "Char columns (UserAreaCode char(3), VerificationToken char(6), PermissionCode char(6), EntityDefinitionCode char(6)) are read as string as EF does; stored values are assumed to be of the full length.",
    "String comparisons such as RoleCode = @roleCode and Email = @email use the database collation SQL_Latin1_General_CP1_CI_AS, which is case-insensitive, as EF does; C# dictionaries in the handlers remain case-sensitive.",
    "Dapper maps the renamed columns only through the explicit aliases in the SQL text. The Column attributes are documentation and do not depend on Dapper's attribute support.",
    "The input has [Obsolete] on some entity classes and handlers; the [Obsolete] attributes are kept on the corresponding entity classes. They produce compiler warnings only.",
    "Dapper's IN @name expansion is used for every IEnumerable<int> parameter. An empty list is handled by Dapper."
  ]
}
```