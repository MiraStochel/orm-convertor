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

    public string FileNameOnDisk { get; set; } = string.Empty;

    public string FileExtension { get; set; } = string.Empty;

    public string VerificationToken { get; set; } = string.Empty;

    public int WidthInPixels { get; set; }

    public int HeightInPixels { get; set; }

    // Column ImageCropAnchorLocationId.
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

    public int Ordering { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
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

    public int Depth { get; set; }

    public string FullUrlPath { get; set; } = string.Empty;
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

    // Column ParentPageGroupId.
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
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class AuthenticateUserCredentialsQueryHandler
{
    public static List<User> AuthenticateUserCredentials(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        const string sql = @"
SELECT TOP (1) u.*
FROM [{{schema}}].[User] u
WHERE u.UserAreaCode = @userAreaCode
  AND u.IsSystemAccount = 0
  AND u.DeletedDate IS NULL
  AND u.DeactivatedDate IS NULL
  AND u.UniqueUsername = @uniqueUsername";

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
    public static List<Locale> GetAllActiveLocales(IDbConnection connection)
    {
        const string sql = @"
SELECT l.*
FROM [{{schema}}].[Locale] l
WHERE l.IsActive = 1
ORDER BY l.LocaleName";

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
    public static List<PageBlockType> GetAllPageBlockTypeSummaries(IDbConnection connection)
    {
        const string sql = @"
SELECT p.*
FROM [{{schema}}].[PageBlockType] p
WHERE p.IsArchived = 0
ORDER BY p.Name";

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
    public static List<PageDirectory> GetAllPageDirectoryRoutes(IDbConnection connection)
    {
        const string sql = @"
SELECT d.*
FROM [{{schema}}].[PageDirectory] d
ORDER BY d.PageDirectoryId";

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
    public static List<dynamic> GetAllPageGroupMicroSummaries(IDbConnection connection)
    {
        const string sql = @"
SELECT g.GroupName AS Name,
       g.PageGroupId AS PageGroupId,
       g.ParentPageGroupId AS ParentGroupId
FROM [{{schema}}].[PageGroup] g
ORDER BY g.GroupName";

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetAllPageGroupSummariesQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using System.Dynamic;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupSummariesQueryHandler
{
    public static List<dynamic> GetAllPageGroupSummaries(IDbConnection connection)
    {
        const string sql = @"
SELECT g.PageGroupId,
       g.GroupName,
       g.ParentPageGroupId AS ParentGroupId,
       g.CreateDate,
       g.CreatorId,
       u.*,
       (SELECT COUNT(*) FROM [{{schema}}].[PageGroupItem] i WHERE i.PageGroupId = g.PageGroupId) AS NumPages
FROM [{{schema}}].[PageGroup] g
INNER JOIN [{{schema}}].[User] u ON u.UserId = g.CreatorId
ORDER BY g.GroupName";

        return connection
            .Query<PageGroup, User, int, dynamic>(
                sql,
                (pageGroup, creator, numPages) =>
                {
                    var row = new ExpandoObject();
                    var values = (IDictionary<string, object?>)row;
                    values["PageGroup"] = pageGroup;
                    values["Creator"] = creator;
                    values["NumPages"] = numPages;
                    return row;
                },
                splitOn: "UserId,NumPages")
            .ToList();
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
    public static List<PageTemplate> GetAllPageTemplateMicroSummaries(IDbConnection connection)
    {
        const string sql = @"
SELECT p.*
FROM [{{schema}}].[PageTemplate] p
WHERE p.IsArchived = 0
ORDER BY p.FileName";

        return connection.Query<PageTemplate>(sql).ToList();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_GetPage.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdQueryHandler_GetPage
{
    public static List<Page> GetPage(IDbConnection connection, int pageId)
    {
        const string sql = @"
SELECT p.*
FROM [{{schema}}].[Page] p
WHERE p.PageId = @pageId";

        return connection.Query<Page>(sql, new { pageId }).ToList();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_GetInheritedRules.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdQueryHandler_GetInheritedRules
{
    public static List<PageDirectoryClosure> GetInheritedRules(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = @"
SELECT c.*
FROM [{{schema}}].[PageDirectoryClosure] c
WHERE c.DescendantPageDirectoryId = @pageDirectoryId
  AND EXISTS (SELECT 1
              FROM [{{schema}}].[PageDirectoryAccessRule] r
              WHERE r.PageDirectoryId = c.AncestorPageDirectoryId)
ORDER BY c.Distance DESC";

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
    public static List<PageVersion> GetPageDetailsById(IDbConnection connection, int id)
    {
        const string sql = @"
SELECT TOP (1) v.*
FROM [{{schema}}].[PageVersion] v
INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
WHERE t.IsArchived = 0
  AND v.PageId = @id
ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
         CASE WHEN v.WorkFlowStatusId = 2 THEN 1 ELSE 0 END DESC,
         v.CreateDate DESC";

        return connection.Query<PageVersion>(sql, new { id }).ToList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_GetPageDirectory.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_GetPageDirectory
{
    public static List<PageDirectory> GetPageDirectory(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = @"
SELECT d.*
FROM [{{schema}}].[PageDirectory] d
WHERE d.PageDirectoryId = @pageDirectoryId";

        return connection.Query<PageDirectory>(sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_GetInheritedRules.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_GetInheritedRules
{
    public static List<PageDirectoryClosure> GetInheritedRules(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = @"
SELECT c.*
FROM [{{schema}}].[PageDirectoryClosure] c
WHERE c.DescendantPageDirectoryId = @pageDirectoryId
  AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
  AND EXISTS (SELECT 1
              FROM [{{schema}}].[PageDirectoryAccessRule] r
              WHERE r.PageDirectoryId = c.AncestorPageDirectoryId)
ORDER BY c.Distance DESC";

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
    public static List<dynamic> GetPageDirectoryEntityMicroSummariesByIdRange(IDbConnection connection, IEnumerable<int> pageDirectoryIds)
    {
        const string sql = @"
SELECT d.PageDirectoryId AS RootEntityId,
       COALESCE(d.Name, d.UrlPath) AS RootEntityTitle
FROM [{{schema}}].[PageDirectory] d
WHERE d.PageDirectoryId IN @pageDirectoryIds";

        return connection.Query(sql, new { pageDirectoryIds }).ToList();
    }
}
```

FILE: GetPageDirectoryTreeQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using System.Dynamic;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryTreeQueryHandler
{
    public static List<dynamic> GetPageDirectoryTree(IDbConnection connection)
    {
        const string sql = @"
SELECT d.*,
       u.*,
       (SELECT COUNT(*) FROM [{{schema}}].[Page] p WHERE p.PageDirectoryId = d.PageDirectoryId) AS NumPages
FROM [{{schema}}].[PageDirectory] d
INNER JOIN [{{schema}}].[User] u ON u.UserId = d.CreatorId";

        return connection
            .Query<PageDirectory, User, int, dynamic>(
                sql,
                (pageDirectory, creator, numPages) =>
                {
                    var row = new ExpandoObject();
                    var values = (IDictionary<string, object?>)row;
                    values["Creator"] = creator;
                    values["PageDirectory"] = pageDirectory;
                    values["NumPages"] = numPages;
                    return row;
                },
                splitOn: "UserId,NumPages")
            .ToList();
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
    public static List<PageVersionBlock> GetPageRegionDetailsByPageVersionId(IDbConnection connection, int pageVersionId)
    {
        const string sql = @"
SELECT b.*
FROM [{{schema}}].[PageVersionBlock] b
INNER JOIN [{{schema}}].[PageBlockType] t ON t.PageBlockTypeId = b.PageBlockTypeId
WHERE t.IsArchived = 0
  AND b.PageVersionId = @pageVersionId";

        return connection.Query<PageVersionBlock>(sql, new { pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandler_GetPageVersion.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdQueryHandler_GetPageVersion
{
    public static List<PageVersion> GetPageVersion(IDbConnection connection, int pageId, int pageVersionId)
    {
        const string sql = @"
SELECT TOP (1) v.*
FROM [{{schema}}].[PageVersion] v
INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
WHERE t.IsArchived = 0
  AND v.PageId = @pageId
  AND v.PageVersionId = @pageVersionId";

        return connection.Query<PageVersion>(sql, new { pageId, pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandler_GetPageBlocks.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdQueryHandler_GetPageBlocks
{
    public static List<PageVersionBlock> GetPageBlocks(IDbConnection connection, int pageVersionId)
    {
        const string sql = @"
SELECT b.*
FROM [{{schema}}].[PageVersionBlock] b
INNER JOIN [{{schema}}].[PageBlockType] t ON t.PageBlockTypeId = b.PageBlockTypeId
WHERE t.IsArchived = 0
  AND b.PageVersionId = @pageVersionId";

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
    public static List<PageVersionBlock> GetPageRenderDetailsByIdRange(IDbConnection connection, IEnumerable<int> versionIds)
    {
        const string sql = @"
SELECT b.*
FROM [{{schema}}].[PageVersionBlock] b
INNER JOIN [{{schema}}].[PageBlockType] t ON t.PageBlockTypeId = b.PageBlockTypeId
WHERE t.IsArchived = 0
  AND b.PageVersionId IN @versionIds";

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
    public static List<PageVersion> GetPageRenderSummaryById(IDbConnection connection, int pageId, int pageVersionId)
    {
        const string sql = @"
SELECT TOP (1) v.*
FROM [{{schema}}].[PageVersion] v
INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
WHERE t.IsArchived = 0
  AND v.PageId = @pageId
  AND v.PageVersionId = @pageVersionId";

        return connection.Query<PageVersion>(sql, new { pageId, pageVersionId }).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetPages.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler_GetPages
{
    public static List<Page> GetPages(IDbConnection connection)
    {
        const string sql = @"
SELECT p.*
FROM [{{schema}}].[Page] p
ORDER BY p.PageId";

        return connection.Query<Page>(sql).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetPageVersions.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler_GetPageVersions
{
    public static List<dynamic> GetPageVersions(IDbConnection connection)
    {
        const string sql = @"
SELECT v.PageId,
       v.PageVersionId,
       v.Title,
       v.WorkFlowStatusId,
       v.CreateDate,
       v.ExcludeFromSitemap,
       v.PageTemplateId
FROM [{{schema}}].[PageVersion] v
INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
WHERE t.IsArchived = 0";

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetPageTemplates.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler_GetPageTemplates
{
    public static List<dynamic> GetPageTemplates(IDbConnection connection)
    {
        const string sql = @"
SELECT t.PageTemplateId,
       CASE WHEN EXISTS (SELECT 1 FROM [{{schema}}].[PageTemplateRegion] r
                         WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = 0)
            THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS HasPageRegions,
       CASE WHEN EXISTS (SELECT 1 FROM [{{schema}}].[PageTemplateRegion] r
                         WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = 1)
            THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS HasCustomEntityRegions
FROM [{{schema}}].[PageTemplate] t
WHERE t.IsArchived = 0";

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetAccessRules.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler_GetAccessRules
{
    public static List<PageAccessRule> GetAccessRules(IDbConnection connection)
    {
        const string sql = @"
SELECT r.*
FROM [{{schema}}].[PageAccessRule] r
ORDER BY r.UserAreaCode, r.RoleId";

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
    public static List<Page> GetPageSummariesByIdRange(IDbConnection connection, IEnumerable<int> pageIds)
    {
        // PublishStatusQueryId 0 is PublishStatusQuery.Latest.
        const string sql = @"
SELECT p.*
FROM [{{schema}}].[PagePublishStatusQuery] q
INNER JOIN [{{schema}}].[Page] p ON p.PageId = q.PageId
INNER JOIN [{{schema}}].[PageVersion] v ON v.PageVersionId = q.PageVersionId
INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
WHERE q.PublishStatusQueryId = 0
  AND t.IsArchived = 0
  AND q.PageId IN @pageIds";

        return connection.Query<Page>(sql, new { pageIds }).ToList();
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
    public static List<PageTemplate> GetPageTemplateDetailsById(IDbConnection connection, int pageTemplateId)
    {
        const string sql = @"
SELECT t.*
FROM [{{schema}}].[PageTemplate] t
WHERE t.PageTemplateId = @pageTemplateId";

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
    public static List<dynamic> GetPageVersionBlockEntityMicroSummariesByIdRange(IDbConnection connection, IEnumerable<int> pageVersionBlockIds)
    {
        const string sql = @"
SELECT b.PageVersionBlockId AS ChildEntityId,
       v.PageId AS RootEntityId,
       v.Title AS RootEntityTitle,
       CASE WHEN (SELECT COUNT(*) FROM [{{schema}}].[PagePublishStatusQuery] q WHERE q.PageVersionId = v.PageVersionId) = 0
            THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS IsPreviousVersion
FROM [{{schema}}].[PageVersionBlock] b
INNER JOIN [{{schema}}].[PageBlockType] t ON t.PageBlockTypeId = b.PageBlockTypeId
INNER JOIN [{{schema}}].[PageVersion] v ON v.PageVersionId = b.PageVersionId
WHERE t.IsArchived = 0
  AND b.PageVersionBlockId IN @pageVersionBlockIds";

        return connection.Query(sql, new { pageVersionBlockIds }).ToList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_QueryBlock.cs | CSharpQuery
```csharp
using System.Data;
using System.Dynamic;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdQueryHandler_QueryBlock
{
    public static List<dynamic> QueryBlock(IDbConnection connection, int pageVersionBlockId)
    {
        const string sql = @"
SELECT b.*,
       t.FileName AS BlockTypeFileName
FROM [{{schema}}].[PageVersionBlock] b
INNER JOIN [{{schema}}].[PageBlockType] t ON t.PageBlockTypeId = b.PageBlockTypeId
WHERE t.IsArchived = 0
  AND b.PageVersionBlockId = @pageVersionBlockId";

        return connection
            .Query<PageVersionBlock, string, dynamic>(
                sql,
                (pageBlock, blockTypeFileName) =>
                {
                    var row = new ExpandoObject();
                    var values = (IDictionary<string, object?>)row;
                    values["PageBlock"] = pageBlock;
                    values["BlockTypeFileName"] = blockTypeFileName;
                    return row;
                },
                new { pageVersionBlockId },
                splitOn: "BlockTypeFileName")
            .ToList();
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
        const string sql = @"
SELECT b.PageVersionBlockId
FROM [{{schema}}].[PageVersionBlock] b
INNER JOIN [{{schema}}].[PageBlockType] t ON t.PageBlockTypeId = b.PageBlockTypeId
WHERE t.IsArchived = 0
  AND b.PageVersionId = @pageVersionId
  AND b.PageTemplateRegionId = @pageTemplateRegionId
ORDER BY b.Ordering";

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
    public static List<dynamic> GetPageVersionEntityMicroSummariesByIdRange(IDbConnection connection, IEnumerable<int> pageVersionIds)
    {
        const string sql = @"
SELECT v.PageVersionId AS ChildEntityId,
       v.PageId AS RootEntityId,
       v.Title AS RootEntityTitle,
       CASE WHEN (SELECT COUNT(*) FROM [{{schema}}].[PagePublishStatusQuery] q WHERE q.PageVersionId = v.PageVersionId) = 0
            THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS IsPreviousVersion
FROM [{{schema}}].[PageVersion] v
WHERE v.PageVersionId IN @pageVersionIds";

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
    public static List<PageVersion> GetPageVersionSummariesByPageId(IDbConnection connection, int id)
    {
        const string sql = @"
SELECT v.*
FROM [{{schema}}].[PageVersion] v
INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
WHERE t.IsArchived = 0
  AND v.PageId = @id
ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
         v.CreateDate DESC";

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
    public static List<Role> GetRoleDetailsByRoleCode(IDbConnection connection)
    {
        const string sql = @"
SELECT r.*
FROM [{{schema}}].[Role] r
WHERE r.RoleCode IS NOT NULL";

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
    public static List<dynamic> GetUpdateCurrentUserCommandById(IDbConnection connection, int userId)
    {
        const string sql = @"
SELECT u.Email, u.FirstName, u.LastName
FROM [{{schema}}].[User] u
WHERE u.IsSystemAccount = 0
  AND u.DeletedDate IS NULL
  AND u.DeactivatedDate IS NULL
  AND u.UserId = @userId";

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
    public static List<Page> GetUpdatePageAccessRuleSetCommandById(IDbConnection connection, int id)
    {
        const string sql = @"
SELECT p.*
FROM [{{schema}}].[Page] p
WHERE p.PageId = @id";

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
    public static List<Page> GetUpdatePageCommandById(IDbConnection connection, int id)
    {
        const string sql = @"
SELECT p.*
FROM [{{schema}}].[Page] p
WHERE p.PageId = @id";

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
    public static List<PageDirectory> GetUpdatePageDirectoryAccessRuleSetCommandById(IDbConnection connection, int id)
    {
        const string sql = @"
SELECT d.*
FROM [{{schema}}].[PageDirectory] d
WHERE d.PageDirectoryId = @id";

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
    public static List<PageDirectory> GetUpdatePageDirectoryCommandById(IDbConnection connection, int id)
    {
        const string sql = @"
SELECT d.*
FROM [{{schema}}].[PageDirectory] d
WHERE d.PageDirectoryId = @id";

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
    public static List<dynamic> GetUpdatePageDraftVersionCommandById(IDbConnection connection, int id)
    {
        // WorkFlowStatusId 1 is WorkFlowStatus.Draft.
        const string sql = @"
SELECT v.MetaDescription,
       v.OpenGraphDescription,
       v.OpenGraphImageId,
       v.OpenGraphTitle,
       v.PageId,
       CASE WHEN v.ExcludeFromSitemap = 0 THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS ShowInSiteMap,
       v.Title
FROM [{{schema}}].[PageVersion] v
INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
WHERE t.IsArchived = 0
  AND v.PageId = @id
  AND v.WorkFlowStatusId = 1";

        return connection.Query(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using System.Dynamic;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageVersionBlockCommandByIdQueryHandler
{
    public static List<dynamic> GetUpdatePageVersionBlockCommandById(IDbConnection connection, int id)
    {
        const string sql = @"
SELECT b.*,
       t.FileName AS BlockTypeFileName
FROM [{{schema}}].[PageVersionBlock] b
INNER JOIN [{{schema}}].[PageBlockType] t ON t.PageBlockTypeId = b.PageBlockTypeId
WHERE b.PageVersionBlockId = @id";

        return connection
            .Query<PageVersionBlock, string, dynamic>(
                sql,
                (pageBlock, blockTypeFileName) =>
                {
                    var row = new ExpandoObject();
                    var values = (IDictionary<string, object?>)row;
                    values["PageBlock"] = pageBlock;
                    values["BlockTypeFileName"] = blockTypeFileName;
                    return row;
                },
                new { id },
                splitOn: "BlockTypeFileName")
            .ToList();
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
    public static List<User> GetUpdateUserCommandById(IDbConnection connection, int id)
    {
        const string sql = @"
SELECT u.*
FROM [{{schema}}].[User] u
WHERE u.DeletedDate IS NULL
  AND u.IsSystemAccount = 0
  AND u.UserId = @id";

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
    public static List<User> GetUserDetailsById(IDbConnection connection, int userId)
    {
        const string sql = @"
SELECT u.*
FROM [{{schema}}].[User] u
WHERE u.UserId = @userId";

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
    public static List<User> GetUserMicroSummaryByEmail(IDbConnection connection, string userAreaCode, string email)
    {
        const string sql = @"
SELECT u.*
FROM [{{schema}}].[User] u
WHERE u.UserAreaCode = @userAreaCode
  AND u.Email = @email";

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
    public static List<User> GetUserMicroSummaryById(IDbConnection connection, int userId)
    {
        const string sql = @"
SELECT u.*
FROM [{{schema}}].[User] u
WHERE u.UserId = @userId";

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
    public static List<User> GetUserMicroSummaryByUsername(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        const string sql = @"
SELECT u.*
FROM [{{schema}}].[User] u
WHERE u.UserAreaCode = @userAreaCode
  AND u.UniqueUsername = @uniqueUsername";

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
    public static List<User> GetUserSummaryById(IDbConnection connection, int userId)
    {
        const string sql = @"
SELECT u.*
FROM [{{schema}}].[User] u
WHERE u.UserId = @userId";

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
    public static List<dynamic> ValidateUserAccountVerificationByEmail(IDbConnection connection, int userId)
    {
        const string sql = @"
SELECT u.Email
FROM [{{schema}}].[User] u
WHERE u.UserId = @userId";

        return connection.Query(sql, new { userId }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "No tool, web search, file access or outside context was used. My interface supplied no memory, custom instruction, project or attached file.",
    "Namespace: all files use 'namespace Cofoundry.Domain.Data;', the namespace of the input entities. Query classes sit in the same namespace.",
    "Entities: one class per table (29), holding only column properties. Navigation properties, collections, methods and interfaces are left out because Dapper maps flat rows. Property names and types follow the input classes, including nullability, except those named below. The Table attribute carries the schema placeholder; Dapper itself does not read it.",
    "Where the input type differs from the column's nullability, I kept the input type. Affected: User.IsSystemAccount (bool, column NULL), UserArea.Name (string, column NULL) and PageDirectory.AccessRuleViolationActionId (int, column NULL). Dapper leaves value-type properties at their default when the column is NULL.",
    "Properties whose names differ from their columns: ImageAsset.DefaultAnchorLocation (ImageCropAnchorLocationId) and PageGroup.ParentGroupId (ParentPageGroupId). No Dapper query returns ImageAsset. The PageGroup queries alias the column explicitly.",
    "DateTime values come back with Kind Unspecified, where EF's IsUtc conversion gave Utc. The instants are the same.",
    "Files with no counterpart: CofoundryDbContext.cs and all *Map.cs files only configure EF mapping, which Dapper does not need. The tables, keys, defaults and the PageGroup/ImageAsset column names they describe are covered by the entity classes and the SQL. No output file exists for them.",
    "Query files: each LINQ query that is live in the input became one file with one static class and one method. A handler with a single query is named after the handler, e.g. GetAllActiveLocalesQueryHandler with method GetAllActiveLocales (handler name minus 'QueryHandler'). A handler with several queries gets one file per query, named <Handler>_<Name>, with the method <Name>. I invented those names: GetPage, GetInheritedRules, GetPageDirectory, GetPageVersion, GetPageBlocks, GetPages, GetPageVersions, GetPageTemplates, GetAccessRules, QueryBlock and GetOrderedBlockIds.",
    "Parameter names are the camelCase spelling of the query properties or local variables the SQL depends on: pageId, pageVersionId, pageDirectoryId, userId, userAreaCode, uniqueUsername, email, id, pageIds, pageDirectoryIds, pageVersionIds, pageVersionBlockIds, versionIds, pageTemplateId, pageTemplateRegionId. For example, query.PageId became pageId and query.Id became id. Where the source rewrote an argument into a local variable (pageVersionId, userId, email, uniqueUsername), that local is the parameter. Collections are IEnumerable<int> and are expanded by Dapper with IN @name.",
    "Queries that return root entity rows return List<Entity>. Include/ThenInclude calls are not translated, because the entities carry no navigation properties; the root rows are the same, since the included relations are inner joins on foreign keys or left joins. SingleOrDefault and FirstOrDefault become a plain filter or TOP (1) and a list of at most one row. Queries without an ORDER BY in the source have none, except GetAllPageDirectoryRoutes, which orders by PageDirectoryId, the order EF uses when it includes collections.",
    "Projections return List<dynamic>. Scalar projections (GetOrderedBlockIds, ValidateUserAccountVerificationByEmail) return rows with one column (PageVersionBlockId, Email) rather than bare values. Projections that carry entities (GetAllPageGroupSummaries, GetPageDirectoryTree, QueryBlock, GetUpdatePageVersionBlockCommandById) use Dapper multi-mapping and return an ExpandoObject with the members PageGroup/Creator/NumPages, Creator/PageDirectory/NumPages, or PageBlock/BlockTypeFileName. The page-group queries join User on the NOT NULL creator column.",
    "Enum constants written into SQL: WorkFlowStatus.Draft = 1 and Published = 2, and PublishStatusQuery.Latest = 0. They are not in the excerpt and are taken from my knowledge of Cofoundry; PublishStatusQueryId 0 for Latest is the less certain of the three.",
    "The microsummary queries for page directories and page version blocks, and the page-version microsummary query, also read definition.Name and definition.EntityDefinitionCode from an in-memory repository, not from the database (the EntityDefinition table is not in the excerpt). I did not invent those values and left those two columns out of the projections. The other columns and the IsPreviousVersion test are translated.",
    "GetPageVersionSummariesByPageId: the paging done by the unseen ToPagedResultAsync is not translated. The method returns all rows of the Query(int id) body in the stated order.",
    "Queries left out in the input (GetRegionsAsync, the FilterByStatus branches, the page-count query of GetPageTemplateDetailsById and the like) exist only as comments in the source. I did not translate them. Calls that write (password rehash, logging) and the in-memory LINQ over versions or templates are not queries and are not translated.",
    "GetUserMicroSummaryByEmail compares Email as given, and the string parameters are sent as nvarchar even for char(3) columns. The result is the same; comparison rules come from the column collation, as in EF.",
    "The code is not compiled or run (no tools allowed). It targets C# 14, .NET 10, Dapper 2.1.79 and nullable enabled, using only System.Data, System.Dynamic, System.ComponentModel.DataAnnotations.Schema and Dapper."
  ]
}
```