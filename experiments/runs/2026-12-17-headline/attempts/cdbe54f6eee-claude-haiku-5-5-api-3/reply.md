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
    // column ImageCropAnchorLocationId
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
    // column ParentPageGroupId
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
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class AuthenticateUserCredentialsQuery
{
    public static List<User> AuthenticateUserCredentials(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        const string sql = """
            SELECT TOP (1) u.*
            FROM [{{schema}}].[User] u
            WHERE u.UserAreaCode = @userAreaCode
              AND u.IsSystemAccount = 0
              AND u.DeletedDate IS NULL
              AND u.DeactivatedDate IS NULL
              AND u.UniqueUsername = @uniqueUsername
            """;

        return connection.Query<User>(sql, new { userAreaCode, uniqueUsername }).ToList();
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
    public static List<Locale> GetAllActiveLocales(IDbConnection connection)
    {
        const string sql = """
            SELECT l.*
            FROM [{{schema}}].[Locale] l
            WHERE l.IsActive = 1
            ORDER BY l.LocaleName
            """;

        return connection.Query<Locale>(sql).ToList();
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
    public static List<PageBlockType> GetAllPageBlockTypeSummaries(IDbConnection connection)
    {
        const string sql = """
            SELECT b.*
            FROM [{{schema}}].[PageBlockType] b
            WHERE b.IsArchived = 0
            ORDER BY b.Name
            """;

        return connection.Query<PageBlockType>(sql).ToList();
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
    public static List<PageDirectory> GetAllPageDirectoryRoutes(IDbConnection connection)
    {
        const string sql = """
            SELECT d.*
            FROM [{{schema}}].[PageDirectory] d
            """;

        return connection.Query<PageDirectory>(sql).ToList();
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
    public static List<dynamic> GetAllPageGroupMicroSummaries(IDbConnection connection)
    {
        const string sql = """
            SELECT g.GroupName AS Name,
                   g.PageGroupId,
                   g.ParentPageGroupId AS ParentGroupId
            FROM [{{schema}}].[PageGroup] g
            ORDER BY g.GroupName
            """;

        return connection.Query(sql).ToList();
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
    public static List<dynamic> GetAllPageGroupSummaries(IDbConnection connection)
    {
        const string sql = """
            SELECT g.PageGroupId,
                   g.GroupName,
                   g.ParentPageGroupId AS ParentGroupId,
                   g.CreateDate,
                   g.CreatorId,
                   (SELECT COUNT(*) FROM [{{schema}}].[PageGroupItem] i WHERE i.PageGroupId = g.PageGroupId) AS NumPages
            FROM [{{schema}}].[PageGroup] g
            ORDER BY g.GroupName
            """;

        return connection.Query(sql).ToList();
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
    public static List<PageTemplate> GetAllPageTemplateMicroSummaries(IDbConnection connection)
    {
        const string sql = """
            SELECT t.*
            FROM [{{schema}}].[PageTemplate] t
            WHERE t.IsArchived = 0
            ORDER BY t.FileName
            """;

        return connection.Query<PageTemplate>(sql).ToList();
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
    public static List<Page> GetPageAccessRuleSetDetailsByPageId(IDbConnection connection, int pageId)
    {
        const string sql = """
            SELECT p.*
            FROM [{{schema}}].[Page] p
            WHERE p.PageId = @pageId
            """;

        return connection.Query<Page>(sql, new { pageId }).ToList();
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
    public static List<PageDirectoryClosure> GetPageAccessRuleSetDetailsByPageIdInheritedRules(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT c.AncestorPageDirectoryId, c.DescendantPageDirectoryId, c.Distance
            FROM [{{schema}}].[PageDirectoryClosure] c
            WHERE c.DescendantPageDirectoryId = @pageDirectoryId
              AND EXISTS (SELECT 1 FROM [{{schema}}].[PageDirectoryAccessRule] r
                          WHERE r.PageDirectoryId = c.AncestorPageDirectoryId)
            ORDER BY c.Distance DESC
            """;

        return connection.Query<PageDirectoryClosure>(sql, new { pageDirectoryId }).ToList();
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
    public static List<PageVersion> GetPageDetailsById(IDbConnection connection, int pageId)
    {
        // WorkFlowStatus.Draft assumed 1, WorkFlowStatus.Published assumed 2
        const string sql = """
            SELECT TOP (1) v.*
            FROM [{{schema}}].[PageVersion] v
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @pageId
            ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
                     CASE WHEN v.WorkFlowStatusId = 2 THEN 1 ELSE 0 END DESC,
                     v.CreateDate DESC
            """;

        return connection.Query<PageVersion>(sql, new { pageId }).ToList();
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
    public static List<PageDirectory> GetPageDirectoryAccessDetailsByPageDirectoryId(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT d.*
            FROM [{{schema}}].[PageDirectory] d
            WHERE d.PageDirectoryId = @pageDirectoryId
            """;

        return connection.Query<PageDirectory>(sql, new { pageDirectoryId }).ToList();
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
    public static List<PageDirectoryClosure> GetPageDirectoryAccessDetailsByPageDirectoryIdInheritedRules(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT c.AncestorPageDirectoryId, c.DescendantPageDirectoryId, c.Distance
            FROM [{{schema}}].[PageDirectoryClosure] c
            WHERE c.DescendantPageDirectoryId = @pageDirectoryId
              AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
              AND EXISTS (SELECT 1 FROM [{{schema}}].[PageDirectoryAccessRule] r
                          WHERE r.PageDirectoryId = c.AncestorPageDirectoryId)
            ORDER BY c.Distance DESC
            """;

        return connection.Query<PageDirectoryClosure>(sql, new { pageDirectoryId }).ToList();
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
    public static List<dynamic> GetPageDirectoryEntityMicroSummariesByIdRange(IDbConnection connection, IEnumerable<int> pageDirectoryIds)
    {
        const string sql = """
            SELECT d.PageDirectoryId AS RootEntityId,
                   COALESCE(d.Name, d.UrlPath) AS RootEntityTitle
            FROM [{{schema}}].[PageDirectory] d
            WHERE d.PageDirectoryId IN @pageDirectoryIds
            """;

        return connection.Query(sql, new { pageDirectoryIds }).ToList();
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
    public static List<dynamic> GetPageDirectoryTree(IDbConnection connection)
    {
        const string sql = """
            SELECT d.*,
                   (SELECT COUNT(*) FROM [{{schema}}].[Page] p WHERE p.PageDirectoryId = d.PageDirectoryId) AS NumPages
            FROM [{{schema}}].[PageDirectory] d
            """;

        return connection.Query(sql).ToList();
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
    public static List<dynamic> GetPageRegionDetailsByPageVersionId(IDbConnection connection, int pageVersionId)
    {
        const string sql = """
            SELECT r.PageTemplateRegionId,
                   r.Name
            FROM [{{schema}}].[PageVersion] v
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
            INNER JOIN [{{schema}}].[PageTemplateRegion] r ON r.PageTemplateId = t.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageVersionId = @pageVersionId
              AND r.IsCustomEntityRegion = 0
            ORDER BY r.UpdateDate
            """;

        return connection.Query(sql, new { pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdSpecificVersionQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdSpecificVersionQuery
{
    public static List<PageVersion> GetPageRenderDetailsByIdSpecificVersion(IDbConnection connection, int pageId, int pageVersionId)
    {
        const string sql = """
            SELECT TOP (1) v.*
            FROM [{{schema}}].[PageVersion] v
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @pageId
              AND v.PageVersionId = @pageVersionId
            """;

        return connection.Query<PageVersion>(sql, new { pageId, pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdPageBlocksQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdPageBlocksQuery
{
    public static List<PageVersionBlock> GetPageRenderDetailsByIdPageBlocks(IDbConnection connection, int pageVersionId)
    {
        const string sql = """
            SELECT b.*
            FROM [{{schema}}].[PageVersionBlock] b
            INNER JOIN [{{schema}}].[PageBlockType] bt ON bt.PageBlockTypeId = b.PageBlockTypeId
            WHERE bt.IsArchived = 0
              AND b.PageVersionId = @pageVersionId
            """;

        return connection.Query<PageVersionBlock>(sql, new { pageVersionId }).ToList();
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
    public static List<PageVersionBlock> GetPageRenderDetailsByIdRangeBlocks(IDbConnection connection, IEnumerable<int> pageVersionIds)
    {
        const string sql = """
            SELECT b.*
            FROM [{{schema}}].[PageVersionBlock] b
            INNER JOIN [{{schema}}].[PageBlockType] bt ON bt.PageBlockTypeId = b.PageBlockTypeId
            WHERE bt.IsArchived = 0
              AND b.PageVersionId IN @pageVersionIds
            """;

        return connection.Query<PageVersionBlock>(sql, new { pageVersionIds }).ToList();
    }
}
```

FILE: GetPageRenderSummaryByIdSpecificVersionQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderSummaryByIdSpecificVersionQuery
{
    public static List<PageVersion> GetPageRenderSummaryByIdSpecificVersion(IDbConnection connection, int pageId, int pageVersionId)
    {
        const string sql = """
            SELECT TOP (1) v.*
            FROM [{{schema}}].[PageVersion] v
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @pageId
              AND v.PageVersionId = @pageVersionId
            """;

        return connection.Query<PageVersion>(sql, new { pageId, pageVersionId }).ToList();
    }
}
```

FILE: GetPageRouteLookupPagesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupPagesQuery
{
    public static List<Page> GetPageRouteLookupPages(IDbConnection connection)
    {
        const string sql = """
            SELECT p.*
            FROM [{{schema}}].[Page] p
            """;

        return connection.Query<Page>(sql).ToList();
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
    public static List<dynamic> GetPageRouteLookupVersions(IDbConnection connection)
    {
        const string sql = """
            SELECT v.PageId,
                   v.PageVersionId,
                   v.Title,
                   v.WorkFlowStatusId,
                   v.CreateDate,
                   v.ExcludeFromSitemap,
                   v.PageTemplateId
            FROM [{{schema}}].[PageVersion] v
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
            """;

        return connection.Query(sql).ToList();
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
    public static List<dynamic> GetPageRouteLookupTemplates(IDbConnection connection)
    {
        const string sql = """
            SELECT t.PageTemplateId,
                   CAST(CASE WHEN EXISTS (SELECT 1 FROM [{{schema}}].[PageTemplateRegion] r
                                          WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = 0)
                             THEN 1 ELSE 0 END AS bit) AS HasPageRegions,
                   CAST(CASE WHEN EXISTS (SELECT 1 FROM [{{schema}}].[PageTemplateRegion] r
                                          WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = 1)
                             THEN 1 ELSE 0 END AS bit) AS HasCustomEntityRegions
            FROM [{{schema}}].[PageTemplate] t
            WHERE t.IsArchived = 0
            """;

        return connection.Query(sql).ToList();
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
    public static List<PageAccessRule> GetPageRouteLookupAccessRules(IDbConnection connection)
    {
        const string sql = """
            SELECT r.*
            FROM [{{schema}}].[PageAccessRule] r
            ORDER BY r.UserAreaCode, r.RoleId
            """;

        return connection.Query<PageAccessRule>(sql).ToList();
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
    public static List<Page> GetPageSummariesByIdRange(IDbConnection connection, IEnumerable<int> pageIds)
    {
        // PublishStatusQuery.Latest assumed 1
        const string sql = """
            SELECT pg.*
            FROM [{{schema}}].[PagePublishStatusQuery] q
            INNER JOIN [{{schema}}].[PageVersion] v ON v.PageVersionId = q.PageVersionId
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
            INNER JOIN [{{schema}}].[Page] pg ON pg.PageId = q.PageId
            WHERE q.PublishStatusQueryId = 1
              AND t.IsArchived = 0
              AND q.PageId IN @pageIds
            """;

        return connection.Query<Page>(sql, new { pageIds }).ToList();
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
    public static List<PageTemplate> GetPageTemplateDetailsById(IDbConnection connection, int pageTemplateId)
    {
        const string sql = """
            SELECT t.*
            FROM [{{schema}}].[PageTemplate] t
            WHERE t.PageTemplateId = @pageTemplateId
            """;

        return connection.Query<PageTemplate>(sql, new { pageTemplateId }).ToList();
    }
}
```

FILE: GetPageTemplateDetailsByIdNumPagesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplateDetailsByIdNumPagesQuery
{
    public static List<dynamic> GetPageTemplateDetailsByIdNumPages(IDbConnection connection, int pageTemplateId)
    {
        const string sql = """
            SELECT COUNT(DISTINCT v.PageId) AS NumPages
            FROM [{{schema}}].[PageVersion] v
            WHERE v.PageTemplateId = @pageTemplateId
            """;

        return connection.Query(sql, new { pageTemplateId }).ToList();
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
    public static List<dynamic> GetPageVersionBlockEntityMicroSummariesByIdRange(IDbConnection connection, IEnumerable<int> pageVersionBlockIds)
    {
        const string sql = """
            SELECT b.PageVersionBlockId AS ChildEntityId,
                   v.PageId AS RootEntityId,
                   v.Title AS RootEntityTitle,
                   CAST(CASE WHEN NOT EXISTS (SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] q
                                              WHERE q.PageVersionId = v.PageVersionId)
                             THEN 1 ELSE 0 END AS bit) AS IsPreviousVersion
            FROM [{{schema}}].[PageVersionBlock] b
            INNER JOIN [{{schema}}].[PageBlockType] bt ON bt.PageBlockTypeId = b.PageBlockTypeId
            INNER JOIN [{{schema}}].[PageVersion] v ON v.PageVersionId = b.PageVersionId
            WHERE bt.IsArchived = 0
              AND b.PageVersionBlockId IN @pageVersionBlockIds
            """;

        return connection.Query(sql, new { pageVersionBlockIds }).ToList();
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
    public static List<dynamic> GetPageVersionBlockRenderDetailsById(IDbConnection connection, int pageVersionBlockId)
    {
        const string sql = """
            SELECT b.*,
                   bt.FileName AS BlockTypeFileName
            FROM [{{schema}}].[PageVersionBlock] b
            INNER JOIN [{{schema}}].[PageBlockType] bt ON bt.PageBlockTypeId = b.PageBlockTypeId
            WHERE bt.IsArchived = 0
              AND b.PageVersionBlockId = @pageVersionBlockId
            """;

        return connection.Query(sql, new { pageVersionBlockId }).ToList();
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
    public static List<dynamic> GetOrderedBlockIds(IDbConnection connection, int pageVersionId, int pageTemplateRegionId)
    {
        const string sql = """
            SELECT b.PageVersionBlockId
            FROM [{{schema}}].[PageVersionBlock] b
            INNER JOIN [{{schema}}].[PageBlockType] bt ON bt.PageBlockTypeId = b.PageBlockTypeId
            WHERE bt.IsArchived = 0
              AND b.PageVersionId = @pageVersionId
              AND b.PageTemplateRegionId = @pageTemplateRegionId
            ORDER BY b.Ordering
            """;

        return connection.Query(sql, new { pageVersionId, pageTemplateRegionId }).ToList();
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
    public static List<dynamic> GetPageVersionEntityMicroSummariesByIdRange(IDbConnection connection, IEnumerable<int> pageVersionIds)
    {
        const string sql = """
            SELECT v.PageVersionId AS ChildEntityId,
                   v.PageId AS RootEntityId,
                   v.Title AS RootEntityTitle,
                   CAST(CASE WHEN NOT EXISTS (SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] q
                                              WHERE q.PageVersionId = v.PageVersionId)
                             THEN 1 ELSE 0 END AS bit) AS IsPreviousVersion
            FROM [{{schema}}].[PageVersion] v
            WHERE v.PageVersionId IN @pageVersionIds
            """;

        return connection.Query(sql, new { pageVersionIds }).ToList();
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
    public static List<PageVersion> GetPageVersionSummariesByPageId(IDbConnection connection, int pageId, int pageNumber, int pageSize)
    {
        // WorkFlowStatus.Draft assumed 1; pageNumber is 1-based
        const string sql = """
            SELECT v.*
            FROM [{{schema}}].[PageVersion] v
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @pageId
            ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
                     v.CreateDate DESC
            OFFSET (@pageNumber - 1) * @pageSize ROWS FETCH NEXT @pageSize ROWS ONLY
            """;

        return connection.Query<PageVersion>(sql, new { pageId, pageNumber, pageSize }).ToList();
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
    public static List<Role> GetRoleDetailsByRoleCode(IDbConnection connection, string roleCode)
    {
        // Binary comparison, matching the ordinal lookup of the source dictionary
        const string sql = """
            SELECT r.*
            FROM [{{schema}}].[Role] r
            WHERE r.RoleCode = @roleCode COLLATE Latin1_General_BIN2
            """;

        return connection.Query<Role>(sql, new { roleCode }).ToList();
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
    public static List<dynamic> GetUpdateCurrentUserCommandById(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT u.Email,
                   u.FirstName,
                   u.LastName
            FROM [{{schema}}].[User] u
            WHERE u.IsSystemAccount = 0
              AND u.DeletedDate IS NULL
              AND u.DeactivatedDate IS NULL
              AND u.UserId = @userId
            """;

        return connection.Query(sql, new { userId }).ToList();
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
    public static List<Page> GetUpdatePageAccessRuleSetCommandById(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT p.*
            FROM [{{schema}}].[Page] p
            WHERE p.PageId = @id
            """;

        return connection.Query<Page>(sql, new { id }).ToList();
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
    public static List<Page> GetUpdatePageCommandById(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT p.*
            FROM [{{schema}}].[Page] p
            WHERE p.PageId = @id
            """;

        return connection.Query<Page>(sql, new { id }).ToList();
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
    public static List<PageDirectory> GetUpdatePageDirectoryAccessRuleSetCommandById(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT d.*
            FROM [{{schema}}].[PageDirectory] d
            WHERE d.PageDirectoryId = @id
            """;

        return connection.Query<PageDirectory>(sql, new { id }).ToList();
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
    public static List<PageDirectory> GetUpdatePageDirectoryCommandById(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT d.*
            FROM [{{schema}}].[PageDirectory] d
            WHERE d.PageDirectoryId = @id
            """;

        return connection.Query<PageDirectory>(sql, new { id }).ToList();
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
    public static List<dynamic> GetUpdatePageDraftVersionCommandById(IDbConnection connection, int id)
    {
        // WorkFlowStatus.Draft assumed 1
        const string sql = """
            SELECT v.MetaDescription,
                   v.OpenGraphDescription,
                   v.OpenGraphImageId,
                   v.OpenGraphTitle,
                   v.PageId,
                   CAST(CASE WHEN v.ExcludeFromSitemap = 1 THEN 0 ELSE 1 END AS bit) AS ShowInSiteMap,
                   v.Title
            FROM [{{schema}}].[PageVersion] v
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @id
              AND v.WorkFlowStatusId = 1
            """;

        return connection.Query(sql, new { id }).ToList();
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
    public static List<dynamic> GetUpdatePageVersionBlockCommandById(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT b.*,
                   bt.FileName AS BlockTypeFileName
            FROM [{{schema}}].[PageVersionBlock] b
            INNER JOIN [{{schema}}].[PageBlockType] bt ON bt.PageBlockTypeId = b.PageBlockTypeId
            WHERE b.PageVersionBlockId = @id
            """;

        return connection.Query(sql, new { id }).ToList();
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
    public static List<User> GetUpdateUserCommandById(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT u.*
            FROM [{{schema}}].[User] u
            WHERE u.DeletedDate IS NULL
              AND u.IsSystemAccount = 0
              AND u.UserId = @id
            """;

        return connection.Query<User>(sql, new { id }).ToList();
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
    public static List<User> GetUserDetailsById(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT u.*
            FROM [{{schema}}].[User] u
            WHERE u.UserId = @userId
            """;

        return connection.Query<User>(sql, new { userId }).ToList();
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
    public static List<User> GetUserMicroSummaryByEmail(IDbConnection connection, string userAreaCode, string email)
    {
        const string sql = """
            SELECT u.*
            FROM [{{schema}}].[User] u
            WHERE u.UserAreaCode = @userAreaCode
              AND u.Email = @email
            """;

        return connection.Query<User>(sql, new { userAreaCode, email }).ToList();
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
    public static List<User> GetUserMicroSummaryById(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT u.*
            FROM [{{schema}}].[User] u
            WHERE u.UserId = @userId
            """;

        return connection.Query<User>(sql, new { userId }).ToList();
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
    public static List<User> GetUserMicroSummaryByUsername(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        const string sql = """
            SELECT u.*
            FROM [{{schema}}].[User] u
            WHERE u.UserAreaCode = @userAreaCode
              AND u.UniqueUsername = @uniqueUsername
            """;

        return connection.Query<User>(sql, new { userAreaCode, uniqueUsername }).ToList();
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
    public static List<User> GetUserSummaryById(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT u.*
            FROM [{{schema}}].[User] u
            WHERE u.UserId = @userId
            """;

        return connection.Query<User>(sql, new { userId }).ToList();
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
    public static List<dynamic> ValidateUserAccountVerificationByEmail(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT u.Email
            FROM [{{schema}}].[User] u
            WHERE u.UserId = @userId
            """;

        return connection.Query(sql, new { userId }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Mapping files (*Map.cs) and CofoundryDbContext.cs produce no file: they only configure tables, columns, keys and triggers. Their table names, schema, column rename (ImageCropAnchorLocationId, ParentPageGroupId) and keys are carried by the [Table] attributes, the entity properties and the SQL text. The form forbids configuration files.",
    "Entity files: the interfaces (IUpdateAuditable, ICreateAuditable, IEntityVersion and others), the navigation properties, the collections, the methods (IsEnabled, CanSignIn, GetUniqueCode, IsCustomEntityTemplate and others), the field-keyword properties and the [Obsolete] attributes are left out, because the entity classes must be plain and their dependencies are not in the input. Only the scalar columns of each entity are kept.",
    "Every table name is written in the [Table] attribute and in the SQL text as [{{schema}}].[Table]. The brackets are used on every table because User is a reserved word in T-SQL.",
    "Navigations are not loaded. Each query file returns the rows of the root entity of the EF query with its filters, ordering and paging. The included navigations and collections (Include and ThenInclude) are not translated: Creator, Role, PageTemplate, Page, PageTags, Tag, OpenGraphImageAsset, AccessRules, PageDirectoryLocales, PageBlockTemplates, Regions, Users and the ancestor directories of the inherited rules. The caller has to load them with their own statements, because the entity classes have no navigation properties to receive them.",
    "Projections: the Creator join of GetAllPageGroupSummaries and GetPageDirectoryTree is not made, since the creator is required and the join would not change the rows; the creator columns are not returned.",
    "Not translated because the input does not give the SQL: the branch of GetPageRenderDetailsById that calls FilterByStatus (the publish status queries), the GetPagesAsync of GetPageRenderDetailsByIdRange, the else branch of GetPageRenderSummaryById, and the total count of GetPageVersionSummariesByPageId (ToPagedResultAsync). The filter of FilterByStatus is not in the input.",
    "Translated from the text the excerpt keeps as comments: GetPageRegionDetailsByPageVersionId and GetPageTemplateDetailsById (NumPages count, as GetPageTemplateDetailsByIdNumPages).",
    "Not translated because they are not SQL against the database or they are writes: the in-memory lookup of GetCustomTemplate, the GetByIdAsync of the internal role repository, the commands that log authentications, the rehash of the password, the entity definition lookups, the user area and password services, and the GetPageDirectoryEntityMicroSummaries definition name and code, which the caller adds from the repository.",
    "WorkFlowStatus values are assumed: Draft = 1 and Published = 2. The numeric values are not in the input; they are written as literals in the SQL and must be checked against the enum.",
    "PublishStatusQuery.Latest is assumed to be 1, written as a literal in GetPageSummariesByIdRange.",
    "The OrderByLatest of GetPageVersionSummariesByPageId and GetPageRouteLookup is taken from the excerpt's own comment: WorkFlowStatus Draft first, then CreateDate descending.",
    "Paging of GetPageVersionSummariesByPageId is assumed: pageNumber is 1-based and pageSize is the page size, with OFFSET (pageNumber - 1) * pageSize ROWS FETCH NEXT pageSize ROWS ONLY. The paged-query class is not in the input.",
    "FirstOrDefault and SingleOrDefault are translated with TOP (1) only where the EF query is FirstOrDefault; SingleOrDefault is translated without TOP, because the key makes the row unique.",
    "The parameters of the source queries (the query classes) are not in the input. Parameter names come from the properties the handlers read (PageId, PageVersionId, PageDirectoryId, PageDirectoryIds, PageIds, PageVersionIds, PageVersionBlockIds, Id, UserId, RoleCode, UserAreaCode, Email, PageNumber, PageSize). Where a handler derives the value (the unique username, the normalized email, the user id from the context, the pageDirectoryId from the page), the caller passes the derived value.",
    "AuthenticateUserCredentials takes the unique username; the caller computes it with the same formatter as the handler, and the password verification is not in the SQL.",
    "RoleCode lookup uses the Latin1_General_BIN2 collation so that the comparison is ordinal, as the source dictionary is.",
    "Email and username comparisons are plain equality in SQL, as EF translates them with the database collation.",
    "Projections (dynamic) are returned for: GetAllPageGroupMicroSummaries, GetAllPageGroupSummaries, GetPageDirectoryEntityMicroSummariesByIdRange, GetPageDirectoryTree, GetPageRegionDetailsByPageVersionId, GetPageRouteLookupVersions, GetPageRouteLookupTemplates, GetPageVersionBlockEntityMicroSummariesByIdRange, GetPageVersionBlockRenderDetailsById, GetOrderedBlockIds, GetPageVersionEntityMicroSummariesByIdRange, GetPageTemplateDetailsByIdNumPages, GetUpdateCurrentUserCommandById, GetUpdatePageDraftVersionCommandById, GetUpdatePageVersionBlockCommandById and ValidateUserAccountVerificationByEmail.",
    "The bool columns of GetPageRouteLookupTemplates and the ShowInSiteMap of GetUpdatePageDraftVersionCommandById are computed in SQL with CAST to bit.",
    "The IN lists are passed as IEnumerable<int>; Dapper expands them, and an empty list gives no rows.",
    "Dapper maps the columns to the properties by name, case-insensitively; columns without a property are ignored.",
    "The namespace of all files is Cofoundry.Domain.Data, the namespace of the entity classes in the input; the handlers in the input live in Cofoundry.Domain.Internal and Cofoundry.Domain, but their queries are placed with the entities.",
    "The [Obsolete] attributes of the entity classes are dropped, so the build raises no warnings for the obsolete entities.",
    "The write parts of the handlers (commands, saves, rehash) are not translated, because the task asks for the queries only.",
    "The method names are the query names of the input without the Query suffix; a handler with more than one SQL statement gets one file per statement, named after its part (for example ...InheritedRules, ...NumPages, ...OrderedBlockIds, ...SpecificVersion, ...PageBlocks)."
  ]
}
```