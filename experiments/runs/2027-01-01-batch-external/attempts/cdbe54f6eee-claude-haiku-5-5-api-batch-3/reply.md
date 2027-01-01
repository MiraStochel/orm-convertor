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

FILE: AuthenticateUserCredentialsQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class AuthenticateUserCredentialsQueryHandler
{
    public static List<User> GetUserByUniqueUsername(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        const string sql = """
            SELECT TOP (1) *
            FROM [{{schema}}].[User]
            WHERE UserAreaCode = @userAreaCode
              AND IsSystemAccount = 0
              AND DeletedDate IS NULL
              AND DeactivatedDate IS NULL
              AND UniqueUsername = @uniqueUsername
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
    public static List<Locale> GetAllActiveLocales(IDbConnection connection)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[Locale]
            WHERE IsActive = 1
            ORDER BY LocaleName
            """;

        return connection.Query<Locale>(sql, new { }).ToList();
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
    public static List<PageBlockType> GetAllPageBlockTypes(IDbConnection connection)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageBlockType]
            WHERE IsArchived = 0
            ORDER BY Name
            """;

        return connection.Query<PageBlockType>(sql, new { }).ToList();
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
    public static List<PageBlockTypeTemplate> GetActivePageBlockTypeTemplates(IDbConnection connection)
    {
        const string sql = """
            SELECT t.*
            FROM [{{schema}}].[PageBlockTypeTemplate] t
            WHERE t.PageBlockTypeId IN (
                SELECT b.PageBlockTypeId
                FROM [{{schema}}].[PageBlockType] b
                WHERE b.IsArchived = 0)
            """;

        return connection.Query<PageBlockTypeTemplate>(sql, new { }).ToList();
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
    public static List<PageDirectory> GetAllPageDirectories(IDbConnection connection)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageDirectory]
            """;

        return connection.Query<PageDirectory>(sql, new { }).ToList();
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
    public static List<PageDirectoryAccessRule> GetAllPageDirectoryAccessRules(IDbConnection connection)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageDirectoryAccessRule]
            """;

        return connection.Query<PageDirectoryAccessRule>(sql, new { }).ToList();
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
    public static List<PageDirectoryLocale> GetAllPageDirectoryLocales(IDbConnection connection)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageDirectoryLocale]
            """;

        return connection.Query<PageDirectoryLocale>(sql, new { }).ToList();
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
    public static List<dynamic> GetAllPageGroupMicroSummaries(IDbConnection connection)
    {
        const string sql = """
            SELECT GroupName AS Name, PageGroupId, ParentPageGroupId AS ParentGroupId
            FROM [{{schema}}].[PageGroup]
            ORDER BY GroupName
            """;

        return connection.Query<dynamic>(sql, new { }).ToList();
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
    public static List<dynamic> GetAllPageGroupSummaries(IDbConnection connection)
    {
        const string sql = """
            SELECT g.*,
                   (SELECT COUNT(*)
                    FROM [{{schema}}].[PageGroupItem] i
                    WHERE i.PageGroupId = g.PageGroupId) AS NumPages
            FROM [{{schema}}].[PageGroup] g
            ORDER BY g.GroupName
            """;

        return connection.Query<dynamic>(sql, new { }).ToList();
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
    public static List<PageTemplate> GetAllPageTemplates(IDbConnection connection)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageTemplate]
            WHERE IsArchived = 0
            ORDER BY FileName
            """;

        return connection.Query<PageTemplate>(sql, new { }).ToList();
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
    public static List<Page> GetPageByIdForAccessRules(IDbConnection connection, int pageId)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[Page]
            WHERE PageId = @pageId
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
    public static List<PageAccessRule> GetPageAccessRules(IDbConnection connection, int pageId)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageAccessRule]
            WHERE PageId = @pageId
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
    public static List<dynamic> GetInheritedPageDirectories(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT c.AncestorPageDirectoryId, c.DescendantPageDirectoryId, c.Distance,
                   d.*, p.Depth, p.FullUrlPath
            FROM [{{schema}}].[PageDirectoryClosure] c
            INNER JOIN [{{schema}}].[PageDirectory] d ON d.PageDirectoryId = c.AncestorPageDirectoryId
            LEFT JOIN [{{schema}}].[PageDirectoryPath] p ON p.PageDirectoryId = c.AncestorPageDirectoryId
            WHERE c.DescendantPageDirectoryId = @pageDirectoryId
              AND EXISTS (
                  SELECT 1
                  FROM [{{schema}}].[PageDirectoryAccessRule] r
                  WHERE r.PageDirectoryId = c.AncestorPageDirectoryId)
            ORDER BY c.Distance DESC
            """;

        return connection.Query<dynamic>(sql, new { pageDirectoryId }).ToList();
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
    public static List<PageDirectoryAccessRule> GetInheritedPageDirectoryAccessRules(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT r.*
            FROM [{{schema}}].[PageDirectoryAccessRule] r
            WHERE r.PageDirectoryId IN (
                SELECT c.AncestorPageDirectoryId
                FROM [{{schema}}].[PageDirectoryClosure] c
                WHERE c.DescendantPageDirectoryId = @pageDirectoryId)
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
    public static List<PageVersion> GetLatestPageVersion(IDbConnection connection, int pageId)
    {
        const string sql = """
            SELECT TOP (1) v.*
            FROM [{{schema}}].[PageVersion] v
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @pageId
            ORDER BY
                CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
                CASE WHEN v.WorkFlowStatusId = 2 THEN 1 ELSE 0 END DESC,
                v.CreateDate DESC
            """;

        return connection.Query<PageVersion>(sql, new { pageId }).ToList();
    }
}
```

FILE: GetPageDetailsByIdQueryHandler.PageTags.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageDetailsByIdQueryHandlerPageTags
{
    public static List<Tag> GetPageTags(IDbConnection connection, int pageId)
    {
        const string sql = """
            SELECT t.TagId, t.TagText, t.CreateDate
            FROM [{{schema}}].[PageTag] pt
            INNER JOIN [{{schema}}].[Tag] t ON t.TagId = pt.TagId
            WHERE pt.PageId = @pageId
            ORDER BY t.TagText
            """;

        return connection.Query<Tag>(sql, new { pageId }).ToList();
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
    public static List<PageDirectory> GetPageDirectoryById(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageDirectory]
            WHERE PageDirectoryId = @pageDirectoryId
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
    public static List<PageDirectoryAccessRule> GetPageDirectoryAccessRules(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageDirectoryAccessRule]
            WHERE PageDirectoryId = @pageDirectoryId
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
    public static List<dynamic> GetInheritedPageDirectories(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT c.AncestorPageDirectoryId, c.DescendantPageDirectoryId, c.Distance,
                   d.*, p.Depth, p.FullUrlPath
            FROM [{{schema}}].[PageDirectoryClosure] c
            INNER JOIN [{{schema}}].[PageDirectory] d ON d.PageDirectoryId = c.AncestorPageDirectoryId
            LEFT JOIN [{{schema}}].[PageDirectoryPath] p ON p.PageDirectoryId = c.AncestorPageDirectoryId
            WHERE c.DescendantPageDirectoryId = @pageDirectoryId
              AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
              AND EXISTS (
                  SELECT 1
                  FROM [{{schema}}].[PageDirectoryAccessRule] r
                  WHERE r.PageDirectoryId = c.AncestorPageDirectoryId)
            ORDER BY c.Distance DESC
            """;

        return connection.Query<dynamic>(sql, new { pageDirectoryId }).ToList();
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
    public static List<PageDirectoryAccessRule> GetInheritedPageDirectoryAccessRules(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT r.*
            FROM [{{schema}}].[PageDirectoryAccessRule] r
            WHERE r.PageDirectoryId IN (
                SELECT c.AncestorPageDirectoryId
                FROM [{{schema}}].[PageDirectoryClosure] c
                WHERE c.DescendantPageDirectoryId = @pageDirectoryId
                  AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId)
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
    public static List<dynamic> GetPageDirectoryMicroSummaries(IDbConnection connection, IEnumerable<int> pageDirectoryIds)
    {
        const string sql = """
            SELECT d.PageDirectoryId AS RootEntityId,
                   COALESCE(d.Name, d.UrlPath) AS RootEntityTitle
            FROM [{{schema}}].[PageDirectory] d
            WHERE d.PageDirectoryId IN @pageDirectoryIds
            """;

        return connection.Query<dynamic>(sql, new { pageDirectoryIds }).ToList();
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
    public static List<dynamic> GetPageDirectoryTree(IDbConnection connection)
    {
        const string sql = """
            SELECT d.*,
                   (SELECT COUNT(*)
                    FROM [{{schema}}].[Page] p
                    WHERE p.PageDirectoryId = d.PageDirectoryId) AS NumPages
            FROM [{{schema}}].[PageDirectory] d
            """;

        return connection.Query<dynamic>(sql, new { }).ToList();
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
    public static List<dynamic> GetPageRegionsByPageVersionId(IDbConnection connection, int pageVersionId)
    {
        const string sql = """
            SELECT r.PageTemplateRegionId, r.Name
            FROM [{{schema}}].[PageVersion] v
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
            INNER JOIN [{{schema}}].[PageTemplateRegion] r ON r.PageTemplateId = t.PageTemplateId
            WHERE v.PageVersionId = @pageVersionId
              AND t.IsArchived = 0
              AND r.IsCustomEntityRegion = 0
            ORDER BY r.UpdateDate
            """;

        return connection.Query<dynamic>(sql, new { pageVersionId }).ToList();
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
            FROM [{{schema}}].[PageVersionBlock] b
            INNER JOIN [{{schema}}].[PageBlockType] t ON t.PageBlockTypeId = b.PageBlockTypeId
            WHERE t.IsArchived = 0
              AND b.PageVersionId = @pageVersionId
            """;

        return connection.Query<PageVersionBlock>(sql, new { pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandler.SpecificVersion.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdQueryHandlerSpecificVersion
{
    public static List<PageVersion> GetPageVersionForSpecificVersion(IDbConnection connection, int pageId, int pageVersionId)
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

FILE: GetPageRenderDetailsByIdQueryHandler.PublishStatus.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdQueryHandlerPublishStatus
{
    public static List<PageVersion> GetPageVersionByPublishStatus(IDbConnection connection, int pageId, short publishStatus)
    {
        const string sql = """
            SELECT TOP (1) v.*
            FROM [{{schema}}].[PagePublishStatusQuery] q
            INNER JOIN [{{schema}}].[PageVersion] v ON v.PageVersionId = q.PageVersionId
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND q.PageId = @pageId
              AND q.PublishStatusQueryId = @publishStatus
            """;

        return connection.Query<PageVersion>(sql, new { pageId, publishStatus }).ToList();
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
    public static List<PageVersionBlock> GetPageVersionBlocks(IDbConnection connection, int pageVersionId)
    {
        const string sql = """
            SELECT b.*
            FROM [{{schema}}].[PageVersionBlock] b
            INNER JOIN [{{schema}}].[PageBlockType] t ON t.PageBlockTypeId = b.PageBlockTypeId
            WHERE t.IsArchived = 0
              AND b.PageVersionId = @pageVersionId
            """;

        return connection.Query<PageVersionBlock>(sql, new { pageVersionId }).ToList();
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
    public static List<PageTemplateRegion> GetPageTemplateRegionsByPageVersionId(IDbConnection connection, int pageVersionId)
    {
        const string sql = """
            SELECT r.*
            FROM [{{schema}}].[PageTemplateRegion] r
            INNER JOIN [{{schema}}].[PageVersion] v ON v.PageTemplateId = r.PageTemplateId
            WHERE v.PageVersionId = @pageVersionId
            """;

        return connection.Query<PageTemplateRegion>(sql, new { pageVersionId }).ToList();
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
    public static List<PageVersion> GetPagePublishStatusVersions(IDbConnection connection, IEnumerable<int> pageIds, short publishStatus)
    {
        const string sql = """
            SELECT v.*
            FROM [{{schema}}].[PagePublishStatusQuery] q
            INNER JOIN [{{schema}}].[PageVersion] v ON v.PageVersionId = q.PageVersionId
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
            WHERE q.PublishStatusQueryId = @publishStatus
              AND q.PageId IN @pageIds
              AND t.IsArchived = 0
            """;

        return connection.Query<PageVersion>(sql, new { publishStatus, pageIds }).ToList();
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
    public static List<PageVersionBlock> GetPageVersionBlocksByVersionIds(IDbConnection connection, IEnumerable<int> pageVersionIds)
    {
        const string sql = """
            SELECT b.*
            FROM [{{schema}}].[PageVersionBlock] b
            INNER JOIN [{{schema}}].[PageBlockType] t ON t.PageBlockTypeId = b.PageBlockTypeId
            WHERE t.IsArchived = 0
              AND b.PageVersionId IN @pageVersionIds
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
    public static List<PageVersion> GetPageVersionForSpecificVersionSummary(IDbConnection connection, int pageId, int pageVersionId)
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

    public static List<PageVersion> GetPageVersionByPublishStatusSummary(IDbConnection connection, int pageId, short publishStatus)
    {
        const string sql = """
            SELECT TOP (1) v.*
            FROM [{{schema}}].[PagePublishStatusQuery] q
            INNER JOIN [{{schema}}].[PageVersion] v ON v.PageVersionId = q.PageVersionId
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND q.PageId = @pageId
              AND q.PublishStatusQueryId = @publishStatus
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
    public static List<Page> GetPages(IDbConnection connection)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[Page]
            """;

        return connection.Query<Page>(sql, new { }).ToList();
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
    public static List<dynamic> GetPageVersionRows(IDbConnection connection)
    {
        const string sql = """
            SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId,
                   v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId
            FROM [{{schema}}].[PageVersion] v
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
            ORDER BY v.PageId,
                CASE WHEN v.WorkFlowStatusId = 1 THEN 0 ELSE 1 END,
                CASE WHEN v.WorkFlowStatusId = 2 THEN 0 ELSE 1 END,
                v.CreateDate DESC
            """;

        return connection.Query<dynamic>(sql, new { }).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler.PageTemplates.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandlerPageTemplates
{
    public static List<dynamic> GetPageTemplateRows(IDbConnection connection)
    {
        const string sql = """
            SELECT t.PageTemplateId,
                   CAST(CASE WHEN EXISTS (
                       SELECT 1 FROM [{{schema}}].[PageTemplateRegion] r
                       WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = 0)
                   THEN 1 ELSE 0 END AS bit) AS HasPageRegions,
                   CAST(CASE WHEN EXISTS (
                       SELECT 1 FROM [{{schema}}].[PageTemplateRegion] r
                       WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = 1)
                   THEN 1 ELSE 0 END AS bit) AS HasCustomEntityRegions
            FROM [{{schema}}].[PageTemplate] t
            WHERE t.IsArchived = 0
            """;

        return connection.Query<dynamic>(sql, new { }).ToList();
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
    public static List<PageAccessRule> GetAccessRules(IDbConnection connection)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageAccessRule]
            ORDER BY UserAreaCode, RoleId
            """;

        return connection.Query<PageAccessRule>(sql, new { }).ToList();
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
    public static List<Page> GetLatestPagesByIds(IDbConnection connection, IEnumerable<int> pageIds)
    {
        const string sql = """
            SELECT pg.*
            FROM [{{schema}}].[PagePublishStatusQuery] q
            INNER JOIN [{{schema}}].[Page] pg ON pg.PageId = q.PageId
            INNER JOIN [{{schema}}].[PageVersion] v ON v.PageVersionId = q.PageVersionId
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
            WHERE q.PublishStatusQueryId = 1
              AND t.IsArchived = 0
              AND q.PageId IN @pageIds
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
    public static List<PageTemplate> GetPageTemplateById(IDbConnection connection, int pageTemplateId)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageTemplate]
            WHERE PageTemplateId = @pageTemplateId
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
    public static List<PageTemplateRegion> GetPageTemplateRegions(IDbConnection connection, int pageTemplateId)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageTemplateRegion]
            WHERE PageTemplateId = @pageTemplateId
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
    public static List<dynamic> GetPageVersionBlockMicroSummaries(IDbConnection connection, IEnumerable<int> pageVersionBlockIds)
    {
        const string sql = """
            SELECT b.PageVersionBlockId AS ChildEntityId,
                   v.PageId AS RootEntityId,
                   v.Title AS RootEntityTitle,
                   CAST(CASE WHEN NOT EXISTS (
                       SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] q
                       WHERE q.PageVersionId = v.PageVersionId)
                   THEN 1 ELSE 0 END AS bit) AS IsPreviousVersion
            FROM [{{schema}}].[PageVersionBlock] b
            INNER JOIN [{{schema}}].[PageVersion] v ON v.PageVersionId = b.PageVersionId
            INNER JOIN [{{schema}}].[PageBlockType] t ON t.PageBlockTypeId = b.PageBlockTypeId
            WHERE t.IsArchived = 0
              AND b.PageVersionBlockId IN @pageVersionBlockIds
            """;

        return connection.Query<dynamic>(sql, new { pageVersionBlockIds }).ToList();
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
    public static List<dynamic> GetPageVersionBlockWithFileName(IDbConnection connection, int pageVersionBlockId)
    {
        const string sql = """
            SELECT b.*, t.FileName AS BlockTypeFileName
            FROM [{{schema}}].[PageVersionBlock] b
            INNER JOIN [{{schema}}].[PageBlockType] t ON t.PageBlockTypeId = b.PageBlockTypeId
            WHERE t.IsArchived = 0
              AND b.PageVersionBlockId = @pageVersionBlockId
            """;

        return connection.Query<dynamic>(sql, new { pageVersionBlockId }).ToList();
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
    public static List<PageVersionBlock> GetOrderedBlockIds(IDbConnection connection, int pageVersionId, int pageTemplateRegionId)
    {
        const string sql = """
            SELECT b.PageVersionBlockId
            FROM [{{schema}}].[PageVersionBlock] b
            INNER JOIN [{{schema}}].[PageBlockType] t ON t.PageBlockTypeId = b.PageBlockTypeId
            WHERE t.IsArchived = 0
              AND b.PageVersionId = @pageVersionId
              AND b.PageTemplateRegionId = @pageTemplateRegionId
            ORDER BY b.Ordering
            """;

        return connection.Query<PageVersionBlock>(sql, new { pageVersionId, pageTemplateRegionId }).ToList();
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
    public static List<dynamic> GetPageVersionMicroSummaries(IDbConnection connection, IEnumerable<int> pageVersionIds)
    {
        const string sql = """
            SELECT v.PageVersionId AS ChildEntityId,
                   v.PageId AS RootEntityId,
                   v.Title AS RootEntityTitle,
                   CAST(CASE WHEN NOT EXISTS (
                       SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] q
                       WHERE q.PageVersionId = v.PageVersionId)
                   THEN 1 ELSE 0 END AS bit) AS IsPreviousVersion
            FROM [{{schema}}].[PageVersion] v
            WHERE v.PageVersionId IN @pageVersionIds
            """;

        return connection.Query<dynamic>(sql, new { pageVersionIds }).ToList();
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
    public static List<PageVersion> GetPageVersionsByPageId(IDbConnection connection, int pageId, int pageNumber, int pageSize)
    {
        const string sql = """
            SELECT v.*
            FROM [{{schema}}].[PageVersion] v
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @pageId
            ORDER BY
                CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
                v.CreateDate DESC
            OFFSET (@pageNumber - 1) * @pageSize ROWS FETCH NEXT @pageSize ROWS ONLY
            """;

        return connection.Query<PageVersion>(sql, new { pageId, pageNumber, pageSize }).ToList();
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
            SELECT RoleId, RoleCode
            FROM [{{schema}}].[Role]
            WHERE RoleCode IS NOT NULL
            """;

        return connection.Query<Role>(sql, new { }).ToList();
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
    public static List<User> GetCurrentUserForUpdate(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT UserId, Email, FirstName, LastName
            FROM [{{schema}}].[User]
            WHERE IsSystemAccount = 0
              AND DeletedDate IS NULL
              AND DeactivatedDate IS NULL
              AND UserId = @userId
            """;

        return connection.Query<User>(sql, new { userId }).ToList();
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
    public static List<Page> GetPageForAccessRuleUpdate(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[Page]
            WHERE PageId = @id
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
    public static List<PageAccessRule> GetPageAccessRulesForUpdate(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageAccessRule]
            WHERE PageId = @id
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
    public static List<Page> GetPageById(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[Page]
            WHERE PageId = @id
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
    public static List<Tag> GetPageTagsForUpdate(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT t.TagId, t.TagText, t.CreateDate
            FROM [{{schema}}].[PageTag] pt
            INNER JOIN [{{schema}}].[Tag] t ON t.TagId = pt.TagId
            WHERE pt.PageId = @id
            ORDER BY t.TagText
            """;

        return connection.Query<Tag>(sql, new { id }).ToList();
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
    public static List<PageDirectory> GetPageDirectoryForAccessRuleUpdate(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageDirectory]
            WHERE PageDirectoryId = @id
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
    public static List<PageDirectoryAccessRule> GetPageDirectoryAccessRulesForUpdate(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageDirectoryAccessRule]
            WHERE PageDirectoryId = @id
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
    public static List<PageDirectory> GetPageDirectoryForUpdate(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageDirectory]
            WHERE PageDirectoryId = @id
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
    public static List<PageVersion> GetDraftVersionForUpdate(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT v.*
            FROM [{{schema}}].[PageVersion] v
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @id
              AND v.WorkFlowStatusId = 1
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
    public static List<dynamic> GetPageVersionBlockForUpdate(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT b.*, t.FileName AS BlockTypeFileName
            FROM [{{schema}}].[PageVersionBlock] b
            INNER JOIN [{{schema}}].[PageBlockType] t ON t.PageBlockTypeId = b.PageBlockTypeId
            WHERE b.PageVersionBlockId = @id
            """;

        return connection.Query<dynamic>(sql, new { id }).ToList();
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
    public static List<User> GetUserForUpdate(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[User]
            WHERE DeletedDate IS NULL
              AND IsSystemAccount = 0
              AND UserId = @id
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
    public static List<User> GetUserById(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[User]
            WHERE UserId = @userId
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
    public static List<User> GetUserByEmail(IDbConnection connection, string userAreaCode, string email)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[User]
            WHERE UserAreaCode = @userAreaCode
              AND Email = @email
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
    public static List<User> GetUserMicroSummaryById(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[User]
            WHERE UserId = @userId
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
    public static List<User> GetUserByUniqueUsername(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[User]
            WHERE UserAreaCode = @userAreaCode
              AND UniqueUsername = @uniqueUsername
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
    public static List<User> GetUserSummaryById(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[User]
            WHERE UserId = @userId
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
    public static List<User> GetUserEmail(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT Email
            FROM [{{schema}}].[User]
            WHERE UserId = @userId
            """;

        return connection.Query<User>(sql, new { userId }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, Anthropic model (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "CofoundryDbContext.cs and the *Map.cs files have no Dapper counterpart and are not emitted as files (the roles allow only CSharpEntity and CSharpQuery). Their information is carried over: ToTable names and schema become [Table(..., Schema = \"{{schema}}\")] on the entity classes; the renamed columns become [Column] attributes (DefaultAnchorLocation -> ImageCropAnchorLocationId, ParentGroupId -> ParentPageGroupId) and the same aliases are used in SQL. Keys, FKs, lengths, triggers, IsUtc and char/nvarchar(max) settings are not reproduced.",
    "Entity classes carry only the column properties. Navigation properties, collections, computed methods and the throwing getters are omitted. Entity classes are named and typed after their columns; nullability follows the source (string? / int? where the source is optional).",
    "EF Include() calls are not materialised. Where a handler's own logic depends on a related set (inherited access rules, page tags, template regions, block templates, access rules per page, locales per directory), a separate statement/file returns those rows. Other includes (Creator, Role, Page, PageTemplate, OpenGraphImageAsset, UserArea, EmailDomain, etc.) are not loaded; the caller must fetch them by key. Projections that use included columns (e.g. creator id/name) are reduced to the columns shown in the SQL.",
    "Several handlers are incomplete in the input (undefined variables such as queryResult, dbRegions, template; commented-out EF queries). Where the EF query is present only in comments, the comment was translated (GetPageRegionDetailsByPageVersionId region query, GetPageRenderSummaryById publish-status branch, GetPageRenderDetailsByIdRange pages query). The broken branch in GetPageRenderDetailsById (publish-status) uses the commented query with TOP (1).",
    "Parameters: method parameters are the camelCase forms of the source properties (PageId -> pageId, UserAreaCode -> userAreaCode, PageIds -> pageIds, PublishStatus -> publishStatus); the ubiquitous Id of GetPatchableCommandByIdQuery is named id. Values the source takes from the execution context (userId of the current user) are passed as parameters. Values computed in C# by unseen helpers (normalized email, uniquified username, definition name and code from repositories, definition-based titles) are expected to be passed in already computed or added by the caller.",
    "Enum values not present in the input are assumed: WorkFlowStatus.Draft = 1, WorkFlowStatus.Published = 2, PublishStatusQuery.Latest = 1 (used as a literal in GetPageSummariesByIdRange and in the PagePublishStatusQuery filters, where publishStatus is a short parameter). Filters that the EF FilterByStatus helper applies by date (PreferPublished and the scheduled-date logic) are not reproduced; only the PublishStatusQueryId match is.",
    "FilterActive (not shown in the input) is translated as 'the page template is not archived' where a PageVersion or PagePublishStatusQuery is involved. The pages query of GetPageRouteLookup has no filter, as in the input.",
    "OrderByLatest (not shown in the input) is assumed to order versions by Draft first, then Published, then CreateDate descending, matching the ordering in the other handlers. Its exact behaviour is not verified.",
    "Paging in GetPageVersionSummariesByPageId assumes the paging base query carries PageNumber (1-based) and PageSize; the total count that ToPagedResultAsync would run is not translated. Ordering and paging follow the EF query (Draft first, CreateDate descending).",
    "GetRoleDetailsByRoleCodeQueryHandler's role-code lookup returns all roles with a non-null RoleCode (the cache's source), not a single role; the cache and the subsequent GetByIdAsync are outside this translation.",
    "GetPageDirectoryEntityMicroSummariesByIdRange returns the id and title only. EntityDefinitionName and EntityDefinitionCode come from IEntityDefinitionRepository, which is not in the input, and must be added by the caller.",
    "GetAllPageGroupSummaries and GetPageDirectoryTree and GetPageSummariesByIdRange do not return the creator object; their Creator columns are not projected (the PageGroup, PageDirectory and Page rows are returned with NumPages where the source counts).",
    "The inherited access-rule statements replicate the EF filters: ancestors that have at least one access rule, the page's own directory included for pages and excluded for directories. The ancestor rows are ordered by Distance descending, as in the EF query.",
    "GetPageRouteLookup: the PageVersion statement orders by PageId then Draft, Published, CreateDate descending; the PageTemplate statement returns HasPageRegions/HasCustomEntityRegions via EXISTS; the access-rule statement orders by UserAreaCode and RoleId. Grouping and dictionary construction are left to the caller.",
    "GetUserMicroSummaryByEmail and GetUserMicroSummaryByUsername take the normalized email and the uniquified username as parameters; normalisation is done by IUserDataFormatter, which is not translated.",
    "ValidateUserAccountVerificationByEmail returns User rows that carry only Email; the result is intended for the comparison the caller performs against TaskData.",
    "DateTime columns marked IsUtc are read by Dapper with DateTimeKind.Unspecified; the values are the stored ones and the server and process run in UTC, so the caller must treat them as UTC.",
    "SELECT * is used wherever the entity has all the columns of the table. Queries that return a projection use explicit column lists or aliases. Dapper maps by name, case-insensitively, and ignores extra columns.",
    "Table names and column names are written as in the mapping (e.g. PageDirectoryLocale, PageGroup). The reserved word User is bracketed in every SQL text. All identifiers use the schema placeholder {{schema}}.",
    "Collation SQL_Latin1_General_CP1_CI_AS makes the comparisons case-insensitive and trailing-space insensitive, as in EF; the IN lists use Dapper's list expansion, which yields no rows for an empty list, as EF's Contains does.",
    "The obsolete image-asset grouping and page-grouping entities are translated as they are mapped; the handlers that use them are translated too.",
    "Connections are used as given; no transaction, no command timeout and no type handler is configured, as required by the environment."
  ]
}
```