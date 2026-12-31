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
    public int? DefaultAnchorLocation { get; set; }
    public string Title { get; set; } = string.Empty;
    public long FileSizeInBytes { get; set; }
    public DateTime FileUpdateDate { get; set; }
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
    public User? Creator { get; set; }
    public DateTime UpdateDate { get; set; }
    public int UpdaterId { get; set; }
    public User? Updater { get; set; }
    public ICollection<ImageAssetGroupItem> ImageAssetGroupItems { get; set; } = [];
    public ICollection<ImageAssetTag> ImageAssetTags { get; set; } = [];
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
    public ImageAssetGroup? ParentImageAssetGroup { get; set; }
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
    public User? Creator { get; set; }
    public ICollection<ImageAssetGroupItem> ImageAssetGroupItems { get; set; } = [];
    public ICollection<ImageAssetGroup> ChildImageAssetGroups { get; set; } = [];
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
    public ImageAsset? ImageAsset { get; set; }
    public int ImageAssetGroupId { get; set; }
    public ImageAssetGroup? ImageAssetGroup { get; set; }
    public int Ordering { get; set; }
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
    public User? Creator { get; set; }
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
    public ImageAsset? ImageAsset { get; set; }
    public int TagId { get; set; }
    public Tag? Tag { get; set; }
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
    public User? Creator { get; set; }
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
    public Locale? ParentLocale { get; set; }
    public string IETFLanguageTag { get; set; } = string.Empty;
    public string LocaleName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public ICollection<Locale> ChildLocales { get; set; } = [];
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
    public PageDirectory? PageDirectory { get; set; }
    public int? LocaleId { get; set; }
    public Locale? Locale { get; set; }
    public string UrlPath { get; set; } = string.Empty;
    public int PageTypeId { get; set; }
    public string? CustomEntityDefinitionCode { get; set; }
    public string PublishStatusCode { get; set; } = string.Empty;
    public DateTime? PublishDate { get; set; }
    public DateTime? LastPublishDate { get; set; }
    public int AccessRuleViolationActionId { get; set; }
    public string? UserAreaCodeForSignInRedirect { get; set; }
    public UserArea? UserAreaForSignInRedirect { get; set; }
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
    public User? Creator { get; set; }
    public ICollection<PageGroupItem> PageGroupItems { get; set; } = [];
    public ICollection<PageTag> PageTags { get; set; } = [];
    public ICollection<PageVersion> PageVersions { get; set; } = [];
    public ICollection<PagePublishStatusQuery> PagePublishStatusQueries { get; set; } = [];
    public ICollection<PageAccessRule> AccessRules { get; set; } = [];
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
    public Page? Page { get; set; }
    public string UserAreaCode { get; set; } = string.Empty;
    public UserArea? UserArea { get; set; }
    public int? RoleId { get; set; }
    public Role? Role { get; set; }
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
    public User? Creator { get; set; }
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
    public ICollection<PageBlockTypeTemplate> PageBlockTemplates { get; set; } = [];
    public ICollection<PageVersionBlock> PageVersionBlocks { get; set; } = [];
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
    public PageBlockType? PageBlockType { get; set; }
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
    public PageDirectory? ParentPageDirectory { get; set; }
    public string? Name { get; set; }
    public string UrlPath { get; set; } = string.Empty;
    public int? AccessRuleViolationActionId { get; set; }
    public string? UserAreaCodeForSignInRedirect { get; set; }
    public UserArea? UserAreaForSignInRedirect { get; set; }
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
    public User? Creator { get; set; }
    public ICollection<Page> Pages { get; set; } = [];
    public ICollection<PageDirectory> ChildPageDirectories { get; set; } = [];
    public ICollection<PageDirectoryLocale> PageDirectoryLocales { get; set; } = [];
    public ICollection<PageDirectoryAccessRule> AccessRules { get; set; } = [];
    public ICollection<PageDirectoryClosure> AncestorPageDirectories { get; set; } = [];
    public ICollection<PageDirectoryClosure> DescendantPageDirectories { get; set; } = [];
    public PageDirectoryPath? PageDirectoryPath { get; set; }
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
    public PageDirectory? PageDirectory { get; set; }
    public string UserAreaCode { get; set; } = string.Empty;
    public UserArea? UserArea { get; set; }
    public int? RoleId { get; set; }
    public Role? Role { get; set; }
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
    public User? Creator { get; set; }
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
    public PageDirectory? AncestorPageDirectory { get; set; }
    public int DescendantPageDirectoryId { get; set; }
    public PageDirectory? DescendantPageDirectory { get; set; }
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
    public PageDirectory? PageDirectory { get; set; }
    public int LocaleId { get; set; }
    public Locale? Locale { get; set; }
    public string UrlPath { get; set; } = string.Empty;
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
    public User? Creator { get; set; }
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
    public PageDirectory? PageDirectory { get; set; }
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
    public int? ParentGroupId { get; set; }
    public PageGroup? ParentPageGroup { get; set; }
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
    public User? Creator { get; set; }
    public ICollection<PageGroupItem> PageGroupItems { get; set; } = [];
    public ICollection<PageGroup> ChildPageGroups { get; set; } = [];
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
    public Page? Page { get; set; }
    public int PageGroupId { get; set; }
    public PageGroup? PageGroup { get; set; }
    public int Ordering { get; set; }
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
    public User? Creator { get; set; }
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
    public Page? Page { get; set; }
    public PageVersion? PageVersion { get; set; }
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
    public Page? Page { get; set; }
    public int TagId { get; set; }
    public Tag? Tag { get; set; }
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
    public User? Creator { get; set; }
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
    public ICollection<PageTemplateRegion> PageTemplateRegions { get; set; } = [];
    public ICollection<PageVersion> PageVersions { get; set; } = [];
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
    public PageTemplate? PageTemplate { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsCustomEntityRegion { get; set; }
    public DateTime CreateDate { get; set; }
    public DateTime UpdateDate { get; set; }
    public ICollection<PageVersionBlock> PageVersionBlocks { get; set; } = [];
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
    public Page? Page { get; set; }
    public int PageTemplateId { get; set; }
    public PageTemplate? PageTemplate { get; set; }
    public int DisplayVersion { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? MetaDescription { get; set; }
    public int WorkFlowStatusId { get; set; }
    public bool ExcludeFromSitemap { get; set; }
    public string? OpenGraphTitle { get; set; }
    public string? OpenGraphDescription { get; set; }
    public int? OpenGraphImageId { get; set; }
    public ImageAsset? OpenGraphImageAsset { get; set; }
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
    public User? Creator { get; set; }
    public ICollection<PagePublishStatusQuery> PagePublishStatusQueries { get; set; } = [];
    public ICollection<PageVersionBlock> PageVersionBlocks { get; set; } = [];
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
    public PageVersion? PageVersion { get; set; }
    public int PageTemplateRegionId { get; set; }
    public PageTemplateRegion? PageTemplateRegion { get; set; }
    public int PageBlockTypeId { get; set; }
    public PageBlockType? PageBlockType { get; set; }
    public string SerializedData { get; set; } = string.Empty;
    public int Ordering { get; set; }
    public int? PageBlockTypeTemplateId { get; set; }
    public PageBlockTypeTemplate? PageBlockTypeTemplate { get; set; }
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
    public User? Creator { get; set; }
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
    public ICollection<RolePermission> RolePermissions { get; set; } = [];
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
    public UserArea? UserArea { get; set; }
    public ICollection<RolePermission> RolePermissions { get; set; } = [];
    public ICollection<PageAccessRule> PageAccessRules { get; set; } = [];
    public ICollection<PageDirectoryAccessRule> PageDirectoryAccessRules { get; set; } = [];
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
    public Role? Role { get; set; }
    public int PermissionId { get; set; }
    public Permission? Permission { get; set; }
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
    public EmailDomain? EmailDomain { get; set; }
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
    public Role? Role { get; set; }
    public string UserAreaCode { get; set; } = string.Empty;
    public UserArea? UserArea { get; set; }
    public bool? IsSystemAccount { get; set; }
    public DateTime? AccountVerifiedDate { get; set; }
    public DateTime CreateDate { get; set; }
    public int? CreatorId { get; set; }
    public User? Creator { get; set; }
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
    public ICollection<User> Users { get; set; } = [];
    public ICollection<PageAccessRule> PageAccessRules { get; set; } = [];
    public ICollection<PageDirectoryAccessRule> PageDirectoryAccessRules { get; set; } = [];
}
```
FILE: CofoundryDbContext.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

// Shared SELECT lists. Each list starts with the entity key for Dapper multi-mapping.
internal static class CofoundryDbContext
{
    internal const string UserColumns = """
        u.UserId, u.FirstName, u.LastName, u.DisplayName, u.Email, u.UniqueEmail,
        u.Username, u.UniqueUsername, u.EmailDomainId, u.Password, u.PasswordHashVersion,
        u.SecurityStamp, u.DeletedDate, u.DeactivatedDate, u.LastPasswordChangeDate,
        u.LastSignInDate, u.PreviousSignInDate, u.RequirePasswordChange, u.RoleId,
        u.UserAreaCode, u.IsSystemAccount, u.AccountVerifiedDate, u.CreateDate, u.CreatorId
        """;

    internal const string PageColumns = """
        p.PageId, p.PageDirectoryId, p.LocaleId, p.UrlPath, p.PageTypeId,
        p.CustomEntityDefinitionCode, p.PublishStatusCode, p.PublishDate, p.LastPublishDate,
        p.AccessRuleViolationActionId, p.UserAreaCodeForSignInRedirect, p.CreateDate, p.CreatorId
        """;

    internal const string DirectoryColumns = """
        d.PageDirectoryId, d.ParentPageDirectoryId, d.Name, d.UrlPath,
        d.AccessRuleViolationActionId, d.UserAreaCodeForSignInRedirect, d.CreateDate, d.CreatorId
        """;

    internal const string VersionColumns = """
        v.PageVersionId, v.PageId, v.PageTemplateId, v.DisplayVersion, v.Title,
        v.MetaDescription, v.WorkFlowStatusId, v.ExcludeFromSitemap, v.OpenGraphTitle,
        v.OpenGraphDescription, v.OpenGraphImageId, v.CreateDate, v.CreatorId
        """;

    internal const string TemplateColumns = """
        t.PageTemplateId, t.PageTypeId, t.FileName, t.FullPath, t.Name, t.Description,
        t.CustomEntityDefinitionCode, t.CustomEntityModelType, t.IsArchived, t.CreateDate, t.UpdateDate
        """;

    internal const string ImageColumns = """
        i.ImageAssetId, i.FileName, i.FileNameOnDisk, i.FileExtension, i.VerificationToken,
        i.WidthInPixels, i.HeightInPixels, i.DefaultAnchorLocation, i.Title, i.FileSizeInBytes,
        i.FileUpdateDate, i.CreateDate, i.CreatorId, i.UpdateDate, i.UpdaterId
        """;

    internal const string BlockColumns = """
        b.PageVersionBlockId, b.PageVersionId, b.PageTemplateRegionId, b.PageBlockTypeId,
        b.SerializedData, b.Ordering, b.PageBlockTypeTemplateId, b.CreateDate, b.CreatorId, b.UpdateDate
        """;

    internal static string UserColumnsFor(string alias) =>
        UserColumns.Replace("u.", alias + ".", StringComparison.Ordinal);

    internal static string IdList(IEnumerable<int> ids) =>
        System.Text.Json.JsonSerializer.Serialize(ids);

    internal static List<T> SingleOrEmpty<T>(IEnumerable<T> rows) where T : class
    {
        var row = rows.SingleOrDefault();
        return row is null ? [] : [row];
    }
}
```
FILE: AuthenticateUserCredentialsQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class AuthenticateUserCredentialsQueryHandler
{
    public static List<User> GetUserAsync(
        IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        if (string.IsNullOrWhiteSpace(uniqueUsername)) return [];

        const string sql = "SELECT TOP (1) " + CofoundryDbContext.UserColumns + """
            
            FROM [{{schema}}].[User] AS u
            WHERE u.UserAreaCode = @userAreaCode
              AND u.IsSystemAccount = 0
              AND u.DeletedDate IS NULL
              AND u.DeactivatedDate IS NULL
              AND u.UniqueUsername = @uniqueUsername
            """;

        return connection.Query<User>(sql, new { userAreaCode, uniqueUsername },
            commandTimeout: 120).ToList();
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
            SELECT LocaleId, ParentLocaleId, IETFLanguageTag, LocaleName, IsActive
            FROM [{{schema}}].[Locale]
            WHERE IsActive = 1
            ORDER BY LocaleName
            """;

        return connection.Query<Locale>(sql, commandTimeout: 120).ToList();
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
            SELECT b.PageBlockTypeId, b.Name, b.Description, b.FileName,
                   b.IsArchived, b.CreateDate, b.UpdateDate,
                   t.PageBlockTypeTemplateId, t.PageBlockTypeId, t.Name,
                   t.Description, t.FileName, t.CreateDate
            FROM [{{schema}}].[PageBlockType] AS b
            LEFT JOIN [{{schema}}].[PageBlockTypeTemplate] AS t
              ON t.PageBlockTypeId = b.PageBlockTypeId
            WHERE b.IsArchived = 0
            ORDER BY b.Name, b.PageBlockTypeId
            """;

        var results = new List<PageBlockType>();
        var byId = new Dictionary<int, PageBlockType>();
        connection.Query<PageBlockType, PageBlockTypeTemplate, PageBlockType>(
            sql, (type, template) =>
            {
                if (!byId.TryGetValue(type.PageBlockTypeId, out var parent))
                {
                    parent = type;
                    byId.Add(type.PageBlockTypeId, parent);
                    results.Add(parent);
                }
                if (template != null)
                {
                    template.PageBlockType = parent;
                    parent.PageBlockTemplates.Add(template);
                }
                return parent;
            }, splitOn: "PageBlockTypeTemplateId", commandTimeout: 120);
        return results;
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
            SELECT d.*
            FROM [{{schema}}].[PageDirectory] AS d
            ORDER BY d.PageDirectoryId;

            SELECT r.*
            FROM [{{schema}}].[PageDirectoryAccessRule] AS r
            ORDER BY r.PageDirectoryId, r.PageDirectoryAccessRuleId;

            SELECT l.*
            FROM [{{schema}}].[PageDirectoryLocale] AS l
            ORDER BY l.PageDirectoryId, l.PageDirectoryLocaleId;
            """;

        using var grid = connection.QueryMultiple(sql, commandTimeout: 120);
        var directories = grid.Read<PageDirectory>().ToList();
        var byId = directories.ToDictionary(d => d.PageDirectoryId);
        foreach (var rule in grid.Read<PageDirectoryAccessRule>())
        {
            if (byId.TryGetValue(rule.PageDirectoryId, out var directory))
            {
                rule.PageDirectory = directory;
                directory.AccessRules.Add(rule);
            }
        }
        foreach (var variation in grid.Read<PageDirectoryLocale>())
        {
            if (byId.TryGetValue(variation.PageDirectoryId, out var directory))
            {
                variation.PageDirectory = directory;
                directory.PageDirectoryLocales.Add(variation);
            }
        }
        return directories;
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
            SELECT GroupName AS Name, PageGroupId, ParentPageGroupId AS ParentGroupId
            FROM [{{schema}}].[PageGroup]
            ORDER BY GroupName
            """;

        return connection.Query<dynamic>(sql, commandTimeout: 120).ToList();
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
            SELECT g.PageGroupId, g.GroupName, g.ParentPageGroupId AS ParentGroupId,
                   g.CreateDate, g.CreatorId,
            """ + "\n" + CofoundryDbContext.UserColumns + """
            ,
                   (SELECT COUNT(*) FROM [{{schema}}].[PageGroupItem] AS gi
                    WHERE gi.PageGroupId = g.PageGroupId) AS NumPages
            FROM [{{schema}}].[PageGroup] AS g
            INNER JOIN [{{schema}}].[User] AS u ON u.UserId = g.CreatorId
            ORDER BY g.GroupName
            """;

        return connection.Query<PageGroup, User, int, dynamic>(
            sql, (group, creator, count) =>
            {
                group.Creator = creator;
                return new { PageGroup = group, Creator = creator, NumPages = count };
            }, splitOn: "UserId,NumPages", commandTimeout: 120).ToList();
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
            SELECT t.*
            FROM [{{schema}}].[PageTemplate] AS t
            WHERE t.IsArchived = 0
            ORDER BY t.FileName
            """;

        return connection.Query<PageTemplate>(sql, commandTimeout: 120).ToList();
    }
}
```
FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdQueryHandler
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection, int PageId)
    {
        var pages = GetUpdatePageAccessRuleSetCommandByIdQueryHandler.ExecuteAsync(connection, PageId);
        if (pages.Count == 0) return [];

        var page = pages[0];
        var inherited = GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler
            .ReadAncestors(connection, page.PageDirectoryId, includeSelf: true);

        return [new { Page = page, AccessRules = page.AccessRules, InheritedAccessRules = inherited }];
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
    public static List<PageVersion> GetPageVersionByIdAsync(
        IDbConnection connection, int id, int draft = 1, int published = 2)
    {
        var sql = """
            WITH chosen AS
            (
                SELECT TOP (1) candidate.*
                FROM [{{schema}}].[PageVersion] AS candidate
                INNER JOIN [{{schema}}].[PageTemplate] AS active
                  ON active.PageTemplateId = candidate.PageTemplateId
                WHERE candidate.PageId = @id AND active.IsArchived = 0
                ORDER BY CASE WHEN candidate.WorkFlowStatusId = @draft THEN 1 ELSE 0 END DESC,
                         CASE WHEN candidate.WorkFlowStatusId = @published THEN 1 ELSE 0 END DESC,
                         candidate.CreateDate DESC
            )
            SELECT
            """ + "\n" + CofoundryDbContext.VersionColumns + ",\n"
            + CofoundryDbContext.UserColumnsFor("vc") + ",\n"
            + CofoundryDbContext.TemplateColumns + ",\n"
            + CofoundryDbContext.PageColumns + ",\n"
            + CofoundryDbContext.UserColumnsFor("pc") + ",\n"
            + CofoundryDbContext.ImageColumns + ",\n"
            + CofoundryDbContext.UserColumnsFor("ic") + """
            ,
                pt.PageId, pt.TagId, pt.CreateDate, pt.CreatorId,
                tag.TagId, tag.TagText, tag.CreateDate
            FROM chosen AS v
            INNER JOIN [{{schema}}].[User] AS vc ON vc.UserId = v.CreatorId
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            INNER JOIN [{{schema}}].[Page] AS p ON p.PageId = v.PageId
            INNER JOIN [{{schema}}].[User] AS pc ON pc.UserId = p.CreatorId
            LEFT JOIN [{{schema}}].[ImageAsset] AS i ON i.ImageAssetId = v.OpenGraphImageId
            LEFT JOIN [{{schema}}].[User] AS ic ON ic.UserId = i.CreatorId
            LEFT JOIN [{{schema}}].[PageTag] AS pt ON pt.PageId = p.PageId
            LEFT JOIN [{{schema}}].[Tag] AS tag ON tag.TagId = pt.TagId
            """;

        Type[] types =
        [
            typeof(PageVersion), typeof(User), typeof(PageTemplate), typeof(Page),
            typeof(User), typeof(ImageAsset), typeof(User), typeof(PageTag), typeof(Tag)
        ];

        PageVersion? result = null;
        connection.Query<PageVersion>(sql, types, parts =>
        {
            if (result == null)
            {
                result = (PageVersion)parts[0];
                result.Creator = (User)parts[1];
                result.PageTemplate = (PageTemplate)parts[2];
                result.Page = (Page)parts[3];
                result.Page.Creator = (User)parts[4];
                result.OpenGraphImageAsset = parts[5] as ImageAsset;
                if (result.OpenGraphImageAsset != null)
                    result.OpenGraphImageAsset.Creator = parts[6] as User;
            }

            if (parts[7] is PageTag link)
            {
                link.Tag = (Tag)parts[8];
                link.Page = result.Page;
                result.Page!.PageTags.Add(link);
            }
            return result;
        }, new { id, draft, published },
            splitOn: "UserId,PageTemplateId,PageId,UserId,ImageAssetId,UserId,PageId,TagId",
            commandTimeout: 120);

        if (result == null) return [];
        result.Page!.PageTags = result.Page.PageTags.OrderBy(x => x.Tag!.TagText).ToList();
        return [result];
    }
}
```
FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection, int PageDirectoryId)
    {
        var directories = GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler
            .ExecuteAsync(connection, PageDirectoryId);
        if (directories.Count == 0) return [];

        var directory = directories[0];
        var inherited = ReadAncestors(connection, PageDirectoryId, includeSelf: false);
        return [new
        {
            PageDirectory = directory,
            AccessRules = directory.AccessRules,
            InheritedAccessRules = inherited
        }];
    }

    internal static List<PageDirectoryClosure> ReadAncestors(
        IDbConnection connection, int PageDirectoryId, bool includeSelf)
    {
        const string sql = """
            SELECT c.AncestorPageDirectoryId, c.DescendantPageDirectoryId, c.Distance,
                   d.PageDirectoryId, d.ParentPageDirectoryId, d.Name, d.UrlPath,
                   d.AccessRuleViolationActionId, d.UserAreaCodeForSignInRedirect,
                   d.CreateDate, d.CreatorId,
                   path.PageDirectoryId, path.FullUrlPath, path.Depth,
                   r.PageDirectoryAccessRuleId, r.PageDirectoryId, r.UserAreaCode,
                   r.RoleId, r.CreatorId, r.CreateDate
            FROM [{{schema}}].[PageDirectoryClosure] AS c
            INNER JOIN [{{schema}}].[PageDirectory] AS d
              ON d.PageDirectoryId = c.AncestorPageDirectoryId
            INNER JOIN [{{schema}}].[PageDirectoryAccessRule] AS r
              ON r.PageDirectoryId = c.AncestorPageDirectoryId
            LEFT JOIN [{{schema}}].[PageDirectoryPath] AS path
              ON path.PageDirectoryId = d.PageDirectoryId
            WHERE c.DescendantPageDirectoryId = @PageDirectoryId
              AND (@includeSelf = 1 OR c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId)
            ORDER BY c.Distance DESC, c.AncestorPageDirectoryId, r.PageDirectoryAccessRuleId
            """;

        var results = new List<PageDirectoryClosure>();
        var ancestors = new Dictionary<int, PageDirectory>();
        connection.Query<PageDirectoryClosure, PageDirectory, PageDirectoryPath,
            PageDirectoryAccessRule, PageDirectoryClosure>(
            sql, (closure, directory, path, rule) =>
            {
                if (!ancestors.TryGetValue(directory.PageDirectoryId, out var ancestor))
                {
                    ancestor = directory;
                    ancestor.PageDirectoryPath = path;
                    if (path != null) path.PageDirectory = ancestor;
                    ancestors.Add(ancestor.PageDirectoryId, ancestor);
                    closure.AncestorPageDirectory = ancestor;
                    results.Add(closure);
                }
                rule.PageDirectory = ancestor;
                ancestor.AccessRules.Add(rule);
                return closure;
            }, new { PageDirectoryId, includeSelf },
            splitOn: "PageDirectoryId,PageDirectoryId,PageDirectoryAccessRuleId",
            commandTimeout: 120);
        return results;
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
        IDbConnection connection, IEnumerable<int> PageDirectoryIds,
        string? Name = null, string? EntityDefinitionCode = null)
    {
        const string sql = """
            SELECT d.PageDirectoryId AS RootEntityId,
                   COALESCE(d.Name, d.UrlPath) AS RootEntityTitle,
                   @Name AS EntityDefinitionName, @EntityDefinitionCode AS EntityDefinitionCode
            FROM [{{schema}}].[PageDirectory] AS d
            WHERE d.PageDirectoryId IN
                (SELECT [value] FROM OPENJSON(@PageDirectoryIds) WITH ([value] int '$'))
            """;

        return connection.Query<dynamic>(sql, new
        {
            PageDirectoryIds = CofoundryDbContext.IdList(PageDirectoryIds),
            Name,
            EntityDefinitionCode
        }, commandTimeout: 120).ToList();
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
        const string sql = "SELECT " + CofoundryDbContext.DirectoryColumns + ",\n"
            + CofoundryDbContext.UserColumns + """
            ,
                (SELECT COUNT(*) FROM [{{schema}}].[Page] AS p
                 WHERE p.PageDirectoryId = d.PageDirectoryId) AS NumPages
            FROM [{{schema}}].[PageDirectory] AS d
            INNER JOIN [{{schema}}].[User] AS u ON u.UserId = d.CreatorId
            """;

        return connection.Query<PageDirectory, User, int, dynamic>(
            sql, (directory, creator, count) =>
            {
                directory.Creator = creator;
                return new { Creator = creator, PageDirectory = directory, NumPages = count };
            }, splitOn: "UserId,NumPages", commandTimeout: 120).ToList();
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
    public static List<dynamic> ExecuteAsync(IDbConnection connection, int PageVersionId)
    {
        const string sql = """
            SELECT r.PageTemplateRegionId, r.Name
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            INNER JOIN [{{schema}}].[PageTemplateRegion] AS r ON r.PageTemplateId = t.PageTemplateId
            WHERE v.PageVersionId = @PageVersionId
              AND t.IsArchived = 0 AND r.IsCustomEntityRegion = 0
            ORDER BY r.UpdateDate;

            SELECT b.*
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.PageBlockTypeId = b.PageBlockTypeId
            WHERE b.PageVersionId = @PageVersionId AND bt.IsArchived = 0
            ORDER BY b.Ordering;
            """;

        using var grid = connection.QueryMultiple(sql, new { PageVersionId }, commandTimeout: 120);
        var regions = grid.Read<dynamic>().ToList();
        var blocks = grid.Read<PageVersionBlock>().ToLookup(b => b.PageTemplateRegionId);
        var types = GetAllPageBlockTypeSummariesQueryHandler.Query(connection)
            .ToDictionary(t => t.PageBlockTypeId);

        foreach (var region in regions)
        {
            int regionId = region.PageTemplateRegionId;
            var items = blocks[regionId].ToArray();
            foreach (var block in items)
            {
                var type = types[block.PageBlockTypeId];
                block.PageBlockType = type;
                block.PageBlockTypeTemplate = type.PageBlockTemplates
                    .FirstOrDefault(t => t.PageBlockTypeTemplateId == block.PageBlockTypeTemplateId);
            }
            region.Blocks = items;
        }
        return regions;
    }
}
```
FILE: GetPageRenderDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdQueryHandler
{
    public static List<PageVersion> QueryPageAsync(
        IDbConnection connection, int PageId, short PublishStatus,
        int? PageVersionId = null, DateTime? ExecutionDate = null, short specificVersion = 4)
    {
        if (PublishStatus == specificVersion && !PageVersionId.HasValue)
            throw new ArgumentException("SpecificVersion requires a PageVersionId.", nameof(PageVersionId));

        return GetPageRenderDetailsByIdRangeQueryHandler.ReadVersions(
            connection, [PageId], PublishStatus, ExecutionDate ?? DateTime.UtcNow,
            PublishStatus == specificVersion ? PageVersionId : null);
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
    public static List<PageVersion> GetPagesAsync(
        IDbConnection connection, IEnumerable<int> PageIds, short PublishStatus,
        DateTime? ExecutionDate = null, short specificVersion = 4)
    {
        if (PublishStatus == specificVersion)
            throw new InvalidOperationException("SpecificVersion is unsupported for a page range.");

        return ReadVersions(connection, PageIds, PublishStatus, ExecutionDate ?? DateTime.UtcNow, null);
    }

    internal static List<PageVersion> ReadVersions(
        IDbConnection connection, IEnumerable<int> PageIds, short PublishStatus,
        DateTime ExecutionDate, int? PageVersionId)
    {
        const string sql = "SELECT " + CofoundryDbContext.VersionColumns + ",\n"
            + CofoundryDbContext.PageColumns + ",\n"
            + CofoundryDbContext.ImageColumns + ",\n"
            + CofoundryDbContext.TemplateColumns + """
            ,
                r.PageTemplateRegionId, r.PageTemplateId, r.Name, r.IsCustomEntityRegion,
                r.CreateDate, r.UpdateDate
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[Page] AS p ON p.PageId = v.PageId
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            LEFT JOIN [{{schema}}].[ImageAsset] AS i ON i.ImageAssetId = v.OpenGraphImageId
            LEFT JOIN [{{schema}}].[PageTemplateRegion] AS r ON r.PageTemplateId = t.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId IN (SELECT [value] FROM OPENJSON(@PageIds) WITH ([value] int '$'))
              AND (
                  (@PageVersionId IS NOT NULL AND v.PageVersionId = @PageVersionId)
                  OR (@PageVersionId IS NULL AND EXISTS (
                      SELECT 1
                      FROM [{{schema}}].[PagePublishStatusQuery] AS q
                      WHERE q.PageId = v.PageId AND q.PageVersionId = v.PageVersionId
                        AND q.PublishStatusQueryId = @PublishStatus
                        AND (@PublishStatus <> 1 OR
                             (p.PublishStatusCode = 'P'
                              AND (p.PublishDate IS NULL OR p.PublishDate <= @ExecutionDate)))
                  ))
              )
            ORDER BY v.PageVersionId, r.PageTemplateRegionId
            """;

        var parameters = new DynamicParameters();
        parameters.Add("PageIds", CofoundryDbContext.IdList(PageIds));
        parameters.Add("PublishStatus", PublishStatus);
        parameters.Add("PageVersionId", PageVersionId, DbType.Int32);
        parameters.Add("ExecutionDate", ExecutionDate, DbType.DateTime2);

        var versions = new List<PageVersion>();
        var byId = new Dictionary<int, PageVersion>();
        connection.Query<PageVersion, Page, ImageAsset, PageTemplate, PageTemplateRegion, PageVersion>(
            sql, (version, page, image, template, region) =>
            {
                if (!byId.TryGetValue(version.PageVersionId, out var parent))
                {
                    parent = version;
                    parent.Page = page;
                    parent.OpenGraphImageAsset = image;
                    parent.PageTemplate = template;
                    byId.Add(parent.PageVersionId, parent);
                    versions.Add(parent);
                }
                if (region != null)
                {
                    region.PageTemplate = parent.PageTemplate;
                    parent.PageTemplate!.PageTemplateRegions.Add(region);
                }
                return parent;
            }, parameters, splitOn: "PageId,ImageAssetId,PageTemplateId,PageTemplateRegionId",
            commandTimeout: 120);

        if (versions.Count == 0) return versions;

        const string blockSql = """
            SELECT b.*
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.PageBlockTypeId = b.PageBlockTypeId
            WHERE bt.IsArchived = 0
              AND b.PageVersionId IN
                  (SELECT [value] FROM OPENJSON(@versionIds) WITH ([value] int '$'))
            ORDER BY b.PageVersionId, b.PageTemplateRegionId, b.Ordering
            """;

        var blocks = connection.Query<PageVersionBlock>(blockSql,
            new { versionIds = CofoundryDbContext.IdList(byId.Keys) }, commandTimeout: 120);
        var types = GetAllPageBlockTypeSummariesQueryHandler.Query(connection)
            .ToDictionary(t => t.PageBlockTypeId);

        foreach (var block in blocks)
        {
            var version = byId[block.PageVersionId];
            block.PageVersion = version;
            version.PageVersionBlocks.Add(block);
            var region = version.PageTemplate!.PageTemplateRegions
                .FirstOrDefault(r => r.PageTemplateRegionId == block.PageTemplateRegionId);
            block.PageTemplateRegion = region;
            region?.PageVersionBlocks.Add(block);
            var type = types[block.PageBlockTypeId];
            block.PageBlockType = type;
            block.PageBlockTypeTemplate = type.PageBlockTemplates
                .FirstOrDefault(t => t.PageBlockTypeTemplateId == block.PageBlockTypeTemplateId);
        }
        return versions;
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
    public static List<PageVersion> QueryPageAsync(
        IDbConnection connection, int PageId, short PublishStatus,
        int? PageVersionId = null, DateTime? ExecutionDate = null, short specificVersion = 4)
    {
        if (PublishStatus == specificVersion && !PageVersionId.HasValue)
            throw new ArgumentException("SpecificVersion requires a PageVersionId.", nameof(PageVersionId));

        const string sql = "SELECT TOP (1) " + CofoundryDbContext.VersionColumns + ",\n"
            + CofoundryDbContext.ImageColumns + "\n" + """
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            INNER JOIN [{{schema}}].[Page] AS p ON p.PageId = v.PageId
            LEFT JOIN [{{schema}}].[ImageAsset] AS i ON i.ImageAssetId = v.OpenGraphImageId
            WHERE v.PageId = @PageId AND t.IsArchived = 0
              AND (
                  (@PublishStatus = @specificVersion AND v.PageVersionId = @PageVersionId)
                  OR (@PublishStatus <> @specificVersion AND EXISTS (
                      SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] AS q
                      WHERE q.PageId = @PageId AND q.PageVersionId = v.PageVersionId
                        AND q.PublishStatusQueryId = @PublishStatus
                        AND (@PublishStatus <> 1 OR
                             (p.PublishStatusCode = 'P'
                              AND (p.PublishDate IS NULL OR p.PublishDate <= @ExecutionDate)))
                  ))
              )
            """;

        var parameters = new DynamicParameters(new { PageId, PublishStatus, PageVersionId, specificVersion });
        parameters.Add("ExecutionDate", ExecutionDate ?? DateTime.UtcNow, DbType.DateTime2);
        return connection.Query<PageVersion, ImageAsset, PageVersion>(
            sql, (version, image) =>
            {
                version.OpenGraphImageAsset = image;
                return version;
            }, parameters, splitOn: "ImageAssetId", commandTimeout: 120).ToList();
    }
}
```
FILE: GetPageRouteLookupQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler
{
    public static List<dynamic> GetAllPageRoutesAsync(
        IDbConnection connection, int draft = 1, int published = 2)
    {
        const string sql = """
            SELECT p.* FROM [{{schema}}].[Page] AS p;

            SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate,
                   v.ExcludeFromSitemap, v.PageTemplateId,
                   CAST(CASE WHEN EXISTS (
                       SELECT 1 FROM [{{schema}}].[PageTemplateRegion] AS r
                       WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = 0
                   ) THEN 1 ELSE 0 END AS bit) AS HasPageRegions,
                   CAST(CASE WHEN EXISTS (
                       SELECT 1 FROM [{{schema}}].[PageTemplateRegion] AS r
                       WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = 1
                   ) THEN 1 ELSE 0 END AS bit) AS HasCustomEntityRegions
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
            ORDER BY v.PageId,
                     CASE WHEN v.WorkFlowStatusId = @draft THEN 1 ELSE 0 END DESC,
                     CASE WHEN v.WorkFlowStatusId = @published THEN 1 ELSE 0 END DESC,
                     v.CreateDate DESC;

            SELECT r.* FROM [{{schema}}].[PageAccessRule] AS r
            ORDER BY r.UserAreaCode, r.RoleId;
            """;

        using var grid = connection.QueryMultiple(sql, new { draft, published }, commandTimeout: 120);
        var pages = grid.Read<Page>().ToList();
        var versions = grid.Read<dynamic>().ToLookup(v => (int)v.PageId);
        var rules = grid.Read<PageAccessRule>().ToLookup(r => r.PageId);
        var directories = GetAllPageDirectoryRoutesQueryHandler.ExecuteAsync(connection)
            .ToDictionary(d => d.PageDirectoryId);
        var locales = GetAllActiveLocalesQueryHandler.GetAllLocales(connection)
            .ToDictionary(l => l.LocaleId);

        var routes = new List<dynamic>();
        foreach (var page in pages)
        {
            var ordered = versions[page.PageId].ToList();
            if (ordered.Count == 0) continue;

            Locale? locale = null;
            if (page.LocaleId is int localeId && !locales.TryGetValue(localeId, out locale))
                throw new InvalidOperationException($"Active locale {localeId} was not found.");

            var segments = new Stack<string>();
            var visited = new HashSet<int>();
            var currentId = (int?)page.PageDirectoryId;
            while (currentId is int directoryId && directories.TryGetValue(directoryId, out var directory))
            {
                if (!visited.Add(directoryId))
                    throw new InvalidOperationException("Cycle in the page directory hierarchy.");

                var variation = directory.PageDirectoryLocales
                    .FirstOrDefault(l => l.LocaleId == page.LocaleId);
                var segment = variation?.UrlPath ?? directory.UrlPath;
                if (!string.IsNullOrWhiteSpace(segment)) segments.Push(segment);
                currentId = directory.ParentPageDirectoryId;
            }
            if (currentId.HasValue) continue;

            var path = "/" + string.Join("/", segments);
            if (!string.IsNullOrWhiteSpace(page.UrlPath))
                path = path.EndsWith('/') ? path + page.UrlPath : path + "/" + page.UrlPath;
            if (locale != null)
            {
                var prefix = "/" + locale.IETFLanguageTag.ToLowerInvariant();
                path = path == "/" ? prefix : prefix + path;
            }

            page.AccessRules = rules[page.PageId].ToList();
            var mappedVersions = new List<dynamic>();
            var foundPublished = false;
            foreach (var version in ordered)
            {
                bool latestPublished = !foundPublished && (int)version.WorkFlowStatusId == published;
                foundPublished |= latestPublished;
                mappedVersions.Add(new
                {
                    WorkFlowStatus = (int)version.WorkFlowStatusId,
                    Title = (string)version.Title,
                    CreateDate = (DateTime)version.CreateDate,
                    VersionId = (int)version.PageVersionId,
                    PageTemplateId = (int)version.PageTemplateId,
                    HasCustomEntityRegions = (bool)version.HasCustomEntityRegions,
                    HasPageRegions = (bool)version.HasPageRegions,
                    IsLatestPublishedVersion = latestPublished
                });
            }

            var latest = ordered[0];
            routes.Add(new
            {
                page.PageId,
                page.UrlPath,
                PageType = page.PageTypeId,
                CustomEntityDefinitionCode = page.CustomEntityDefinitionCode,
                page.PublishDate,
                page.LastPublishDate,
                PublishStatus = page.PublishStatusCode,
                PageDirectory = directories[page.PageDirectoryId],
                Title = (string)latest.Title,
                ShowInSiteMap = !(bool)latest.ExcludeFromSitemap,
                Versions = mappedVersions,
                AccessRuleSet = new
                {
                    page.AccessRuleViolationActionId,
                    page.UserAreaCodeForSignInRedirect,
                    page.AccessRules
                },
                Locale = locale,
                FullUrlPath = path
            });
        }
        return routes;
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
    public static List<Page> QueryPages(
        IDbConnection connection, IEnumerable<int> PageIds, short publishStatusQueryId = 2)
    {
        const string sql = "SELECT " + CofoundryDbContext.PageColumns + ",\n"
            + CofoundryDbContext.UserColumns + "\n" + """
            FROM [{{schema}}].[PagePublishStatusQuery] AS q
            INNER JOIN [{{schema}}].[Page] AS p ON p.PageId = q.PageId
            INNER JOIN [{{schema}}].[User] AS u ON u.UserId = p.CreatorId
            INNER JOIN [{{schema}}].[PageVersion] AS v ON v.PageVersionId = q.PageVersionId
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            WHERE q.PublishStatusQueryId = @publishStatusQueryId AND t.IsArchived = 0
              AND q.PageId IN (SELECT [value] FROM OPENJSON(@PageIds) WITH ([value] int '$'))
            """;

        return connection.Query<Page, User, Page>(
            sql, (page, creator) =>
            {
                page.Creator = creator;
                return page;
            }, new { PageIds = CofoundryDbContext.IdList(PageIds), publishStatusQueryId },
            splitOn: "UserId", commandTimeout: 120).ToList();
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
    public static List<PageTemplate> ExecuteAsync(IDbConnection connection, int PageTemplateId)
    {
        const string sql = """
            SELECT t.*, r.PageTemplateRegionId, r.PageTemplateId, r.Name,
                   r.IsCustomEntityRegion, r.CreateDate, r.UpdateDate
            FROM [{{schema}}].[PageTemplate] AS t
            LEFT JOIN [{{schema}}].[PageTemplateRegion] AS r ON r.PageTemplateId = t.PageTemplateId
            WHERE t.PageTemplateId = @PageTemplateId
            """;

        PageTemplate? result = null;
        connection.Query<PageTemplate, PageTemplateRegion, PageTemplate>(
            sql, (template, region) =>
            {
                result ??= template;
                if (region != null)
                {
                    region.PageTemplate = result;
                    result.PageTemplateRegions.Add(region);
                }
                return result;
            }, new { PageTemplateId }, splitOn: "PageTemplateRegionId", commandTimeout: 120);
        return result == null ? [] : [result];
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
        IDbConnection connection, IEnumerable<int> PageVersionBlockIds,
        string? EntityDefinitionCode = null, string? Name = null)
    {
        const string sql = """
            SELECT b.PageVersionBlockId AS ChildEntityId, v.PageId AS RootEntityId,
                   v.Title AS RootEntityTitle, @EntityDefinitionCode AS EntityDefinitionCode,
                   @Name AS EntityDefinitionName,
                   CAST(CASE WHEN NOT EXISTS (
                       SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] AS q
                       WHERE q.PageVersionId = v.PageVersionId
                   ) THEN 1 ELSE 0 END AS bit) AS IsPreviousVersion
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.PageBlockTypeId = b.PageBlockTypeId
            INNER JOIN [{{schema}}].[PageVersion] AS v ON v.PageVersionId = b.PageVersionId
            WHERE bt.IsArchived = 0
              AND b.PageVersionBlockId IN
                  (SELECT [value] FROM OPENJSON(@PageVersionBlockIds) WITH ([value] int '$'))
            """;

        return connection.Query<dynamic>(sql, new
        {
            PageVersionBlockIds = CofoundryDbContext.IdList(PageVersionBlockIds),
            EntityDefinitionCode,
            Name
        }, commandTimeout: 120).ToList();
    }
}
```
FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdQueryHandler
{
    public static List<dynamic> QueryBlock(IDbConnection connection, int pageVersionBlockId)
    {
        const string sql = "SELECT " + CofoundryDbContext.BlockColumns + """
            , bt.FileName AS BlockTypeFileName
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.PageBlockTypeId = b.PageBlockTypeId
            WHERE b.PageVersionBlockId = @pageVersionBlockId AND bt.IsArchived = 0
            """;

        var rows = connection.Query<PageVersionBlock, string, dynamic>(
            sql, (block, fileName) => new { PageBlock = block, BlockTypeFileName = fileName },
            new { pageVersionBlockId }, splitOn: "BlockTypeFileName", commandTimeout: 120).ToList();
        if (rows.Count == 0) return [];

        PageVersionBlock pageBlock = rows[0].PageBlock;
        const string orderedSql = """
            SELECT b.PageVersionBlockId
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.PageBlockTypeId = b.PageBlockTypeId
            WHERE b.PageVersionId = @PageVersionId AND b.PageTemplateRegionId = @PageTemplateRegionId
              AND bt.IsArchived = 0
            ORDER BY b.Ordering
            """;

        var ids = connection.Query<int>(orderedSql,
            new { pageBlock.PageVersionId, pageBlock.PageTemplateRegionId },
            commandTimeout: 120).ToList();
        return [new
        {
            PageBlock = pageBlock,
            BlockTypeFileName = (string)rows[0].BlockTypeFileName,
            ListContext = new { Index = ids.IndexOf(pageVersionBlockId), NumBlocks = ids.Count }
        }];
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
        IDbConnection connection, IEnumerable<int> PageVersionIds,
        string? EntityDefinitionCode = null, string? Name = null)
    {
        const string sql = """
            SELECT v.PageVersionId AS ChildEntityId, v.PageId AS RootEntityId,
                   v.Title AS RootEntityTitle, @EntityDefinitionCode AS EntityDefinitionCode,
                   @Name AS EntityDefinitionName,
                   CAST(CASE WHEN NOT EXISTS (
                       SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] AS q
                       WHERE q.PageVersionId = v.PageVersionId
                   ) THEN 1 ELSE 0 END AS bit) AS IsPreviousVersion
            FROM [{{schema}}].[PageVersion] AS v
            WHERE v.PageVersionId IN
                (SELECT [value] FROM OPENJSON(@PageVersionIds) WITH ([value] int '$'))
            """;

        return connection.Query<dynamic>(sql, new
        {
            PageVersionIds = CofoundryDbContext.IdList(PageVersionIds),
            EntityDefinitionCode,
            Name
        }, commandTimeout: 120).ToList();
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
    public static List<PageVersion> Query(
        IDbConnection connection, int id, int PageNumber = 1, int PageSize = 20, int draft = 1)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(PageNumber, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(PageSize, 1);

        const string sql = "SELECT " + CofoundryDbContext.VersionColumns + ",\n"
            + CofoundryDbContext.UserColumns + ",\n"
            + CofoundryDbContext.TemplateColumns + ",\n"
            + CofoundryDbContext.ImageColumns + "\n" + """
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[User] AS u ON u.UserId = v.CreatorId
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            LEFT JOIN [{{schema}}].[ImageAsset] AS i ON i.ImageAssetId = v.OpenGraphImageId
            WHERE t.IsArchived = 0 AND v.PageId = @id
            ORDER BY CASE WHEN v.WorkFlowStatusId = @draft THEN 1 ELSE 0 END DESC,
                     v.CreateDate DESC
            OFFSET @offset ROWS FETCH NEXT @PageSize ROWS ONLY
            """;

        return connection.Query<PageVersion, User, PageTemplate, ImageAsset, PageVersion>(
            sql, (version, creator, template, image) =>
            {
                version.Creator = creator;
                version.PageTemplate = template;
                version.OpenGraphImageAsset = image;
                return version;
            }, new { id, draft, offset = (long)(PageNumber - 1) * PageSize, PageSize },
            splitOn: "UserId,PageTemplateId,ImageAssetId", commandTimeout: 120).ToList();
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
    public static List<Role> ExecuteAsync(IDbConnection connection, string RoleCode)
    {
        const string sql = """
            SELECT RoleId, Title, RoleCode, UserAreaCode
            FROM [{{schema}}].[Role]
            WHERE RoleCode IS NOT NULL
            """;

        var lookup = connection.Query<Role>(sql, commandTimeout: 120)
            .ToDictionary(r => r.RoleCode!, StringComparer.Ordinal);
        return lookup.TryGetValue(RoleCode, out var role) && role.RoleId > 0 ? [role] : [];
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
    public static List<dynamic> ExecuteAsync(IDbConnection connection, int? userId)
    {
        if (!userId.HasValue) return [];

        const string sql = """
            SELECT Email, FirstName, LastName
            FROM [{{schema}}].[User]
            WHERE UserId = @userId AND IsSystemAccount = 0
              AND DeletedDate IS NULL AND DeactivatedDate IS NULL
            """;

        return connection.Query<dynamic>(sql, new { userId }, commandTimeout: 120).ToList();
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
    public static List<Page> ExecuteAsync(IDbConnection connection, int Id)
    {
        const string sql = """
            SELECT p.*, r.PageAccessRuleId, r.PageId, r.UserAreaCode, r.RoleId,
                   r.CreatorId, r.CreateDate
            FROM [{{schema}}].[Page] AS p
            LEFT JOIN [{{schema}}].[PageAccessRule] AS r ON r.PageId = p.PageId
            WHERE p.PageId = @Id
            """;

        Page? result = null;
        connection.Query<Page, PageAccessRule, Page>(
            sql, (page, rule) =>
            {
                result ??= page;
                if (rule != null)
                {
                    rule.Page = result;
                    result.AccessRules.Add(rule);
                }
                return result;
            }, new { Id }, splitOn: "PageAccessRuleId", commandTimeout: 120);
        return result == null ? [] : [result];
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
    public static List<Page> ExecuteAsync(IDbConnection connection, int Id)
    {
        const string sql = """
            SELECT p.*, pt.PageId, pt.TagId, pt.CreateDate, pt.CreatorId,
                   t.TagId, t.TagText, t.CreateDate
            FROM [{{schema}}].[Page] AS p
            LEFT JOIN [{{schema}}].[PageTag] AS pt ON pt.PageId = p.PageId
            LEFT JOIN [{{schema}}].[Tag] AS t ON t.TagId = pt.TagId
            WHERE p.PageId = @Id
            """;

        Page? result = null;
        connection.Query<Page, PageTag, Tag, Page>(
            sql, (page, link, tag) =>
            {
                result ??= page;
                if (link != null)
                {
                    link.Page = result;
                    link.Tag = tag;
                    result.PageTags.Add(link);
                }
                return result;
            }, new { Id }, splitOn: "PageId,TagId", commandTimeout: 120);

        if (result == null) return [];
        result.PageTags = result.PageTags.OrderBy(x => x.Tag!.TagText).ToList();
        return [result];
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
    public static List<PageDirectory> ExecuteAsync(IDbConnection connection, int Id)
    {
        const string sql = """
            SELECT d.*, r.PageDirectoryAccessRuleId, r.PageDirectoryId, r.UserAreaCode,
                   r.RoleId, r.CreatorId, r.CreateDate
            FROM [{{schema}}].[PageDirectory] AS d
            LEFT JOIN [{{schema}}].[PageDirectoryAccessRule] AS r
              ON r.PageDirectoryId = d.PageDirectoryId
            WHERE d.PageDirectoryId = @Id
            """;

        PageDirectory? result = null;
        connection.Query<PageDirectory, PageDirectoryAccessRule, PageDirectory>(
            sql, (directory, rule) =>
            {
                result ??= directory;
                if (rule != null)
                {
                    rule.PageDirectory = result;
                    result.AccessRules.Add(rule);
                }
                return result;
            }, new { Id }, splitOn: "PageDirectoryAccessRuleId", commandTimeout: 120);
        return result == null ? [] : [result];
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
    public static List<PageDirectory> ExecuteAsync(IDbConnection connection, int Id)
    {
        const string sql = """
            SELECT d.*
            FROM [{{schema}}].[PageDirectory] AS d
            WHERE d.PageDirectoryId = @Id
            """;

        var rows = connection.Query<PageDirectory>(sql, new { Id }, commandTimeout: 120).ToList();
        if (rows.Count == 0)
            throw new KeyNotFoundException($"Page directory {Id} was not found.");
        if (!rows[0].ParentPageDirectoryId.HasValue)
            throw new InvalidOperationException("The root directory cannot be updated.");
        return rows;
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
    public static List<dynamic> ExecuteAsync(IDbConnection connection, int Id, int draft = 1)
    {
        const string sql = """
            SELECT TOP (2) v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId,
                   v.OpenGraphTitle, v.PageId,
                   CAST(CASE WHEN v.ExcludeFromSitemap = 0 THEN 1 ELSE 0 END AS bit) AS ShowInSiteMap,
                   v.Title
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0 AND v.PageId = @Id AND v.WorkFlowStatusId = @draft
            """;

        return CofoundryDbContext.SingleOrEmpty<dynamic>(
            connection.Query<dynamic>(sql, new { Id, draft }, commandTimeout: 120));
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
    public static List<dynamic> ExecuteAsync(IDbConnection connection, int Id)
    {
        const string sql = "SELECT " + CofoundryDbContext.BlockColumns + """
            , bt.FileName AS BlockTypeFileName
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.PageBlockTypeId = b.PageBlockTypeId
            WHERE b.PageVersionBlockId = @Id
            """;

        return connection.Query<PageVersionBlock, string, dynamic>(
            sql, (block, fileName) => new { PageBlock = block, BlockTypeFileName = fileName },
            new { Id }, splitOn: "BlockTypeFileName", commandTimeout: 120).ToList();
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
    public static List<User> ExecuteAsync(IDbConnection connection, int Id)
    {
        const string sql = """
            SELECT u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.DeletedDate IS NULL AND u.IsSystemAccount = 0 AND u.UserId = @Id
            """;

        return connection.Query<User>(sql, new { Id }, commandTimeout: 120).ToList();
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
    public static List<User> ExecuteAsync(IDbConnection connection, int UserId)
    {
        var sql = "SELECT " + CofoundryDbContext.UserColumns + ",\n"
            + CofoundryDbContext.UserColumnsFor("c") + """
            ,
                r.RoleId, r.Title, r.RoleCode, r.UserAreaCode
            FROM [{{schema}}].[User] AS u
            LEFT JOIN [{{schema}}].[User] AS c ON c.UserId = u.CreatorId
            INNER JOIN [{{schema}}].[Role] AS r ON r.RoleId = u.RoleId
            WHERE u.UserId = @UserId
            """;

        return connection.Query<User, User, Role, User>(
            sql, (user, creator, role) =>
            {
                user.Creator = creator;
                user.Role = role;
                return user;
            }, new { UserId }, splitOn: "UserId,RoleId", commandTimeout: 120).ToList();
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
    public static List<User> ExecuteAsync(IDbConnection connection, string UserAreaCode, string? email)
    {
        if (string.IsNullOrWhiteSpace(email)) return [];

        const string sql = """
            SELECT TOP (2) u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.UserAreaCode = @UserAreaCode AND u.Email = @email
            """;

        return CofoundryDbContext.SingleOrEmpty(
            connection.Query<User>(sql, new { UserAreaCode, email }, commandTimeout: 120));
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
    public static List<User> Query(IDbConnection connection, int UserId)
    {
        const string sql = """
            SELECT u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.UserId = @UserId
            """;

        return connection.Query<User>(sql, new { UserId }, commandTimeout: 120).ToList();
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
    public static List<User> ExecuteAsync(
        IDbConnection connection, string UserAreaCode, string? uniqueUsername)
    {
        if (string.IsNullOrWhiteSpace(uniqueUsername)) return [];

        const string sql = """
            SELECT TOP (2) u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.UserAreaCode = @UserAreaCode AND u.UniqueUsername = @uniqueUsername
            """;

        return CofoundryDbContext.SingleOrEmpty(
            connection.Query<User>(sql, new { UserAreaCode, uniqueUsername }, commandTimeout: 120));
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
    public static List<User> ExecuteAsync(IDbConnection connection, int UserId)
    {
        return GetUserDetailsByIdQueryHandler.ExecuteAsync(connection, UserId);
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
            SELECT u.Email
            FROM [{{schema}}].[User] AS u
            WHERE u.UserId = @userId
            """;

        return connection.Query<dynamic>(sql, new { userId }, commandTimeout: 120).ToList();
    }
}
```
REPORT:
```json
{
  "model": "GPT-6, Codex",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied Codex developer instructions, a skills catalog, tool descriptions, sandbox permissions, approved command prefixes, and agent metadata. I ignored these as sources for the translation.",
    "The interface supplied a Windows workspace path, PowerShell environment, date, and time zone. I ignored these as sources for the translation."
  ],
  "assumptions": [
    "I used the supplied DDL as authoritative for physical identifiers, SQL types and nullability. I used the entity and handler names for the C# model. Several EF mappings and handler references conflict with the DDL or refer to missing members, so the supplied EF code cannot establish an executable baseline as written.",
    "I translated each handler into one synchronous list-returning database entry point, retaining the handler class and using the source query-building method name where available. When several reads form one result, I combined them or reused another translated read. I flattened query objects, execution context values and external lookup results into scalar or collection parameters. The input supplies no separate caller signature manifest.",
    "CofoundryDbContext.cs holds shared SQL column lists and materialization helpers. Each entity file incorporates its corresponding Map file. Table attributes document physical names. Default Dapper materialization uses matching column names, SQL aliases and explicit multi-mapping. EF change tracking, schema configuration, trigger metadata, domain interfaces and domain methods have no role in these reads.",
    "I treated the requested rows as the database results before external application mappers. Included relationships are populated on the returned objects. Missing single rows generally produce empty lists. SingleOrDefault duplicate checks are retained where the DDL permits multiple matches. The directory update query uses standard exceptions for missing and root directories.",
    "I interpreted Tag, Locale, Role, Permission, AccessRule, PublishStatus, OpenGraph, IsArchived, Ordering and Url names as the corresponding Tag, Locale, Role, Permission, AccessRule, PublishStatus, OpenGraph, IsArchived, Ordering and Url identifiers in the DDL. I mapped ParentGroupId to ParentPageGroupId and DefaultAnchorLocation to ImageCropAnchorLocationId. I used nullable types for IsSystemAccount, UserArea.Name, PageDirectory.AccessRuleViolationActionId and PageVersion.MetaDescription because the database permits nulls. The sign-in and update filters require IsSystemAccount = 0, excluding NULL.",
    "The authentication method returns the candidate User row, including its stored password value. It does not authenticate a caller. The caller must supply the formatted uniqueUsername after the source prechecks. The verification method returns the email lookup for a previously validated token and area. Password verification, attempt limits, logging, token validation, authorization, formatting, caching and domain mapping depend on implementations absent from the message. User entity results can contain sensitive fields and are intended for the data-access layer.",
    "The email and username lookups accept the formatter outputs email and uniqueUsername. Entity micro-summary methods accept definition metadata as optional parameters because the repositories and constants are absent. The role lookup uses the source dictionary's ordinal string comparison, including fixed-width padding, and returns the matching Role. The subsequent role repository implementation is absent.",
    "I assumed Draft = 1, Published = 2, Latest = 2, SpecificVersion = 4, the published lookup id = 1 and the published page code = 'P'. The source omits the enum values and FilterByStatus implementation. I exposed several of these values as optional parameters. For published lookups I assumed a published page with a null or elapsed PublishDate. I assumed other lookup statuses use their numeric cache key directly. The render lookup assumes each cache row points to a version of its own page, which the separate foreign keys do not enforce.",
    "I reconstructed missing dbRegions, queryResult and dbResults expressions from the adjacent commented LINQ. I interpreted FilterActive as requiring an unarchived template and used the page's directory itself for inherited page rules. Directory inheritance excludes the directory itself. A missing directory path leaves the ancestor present.",
    "I assumed OrderByLatest prioritizes drafts, then published versions, then creation date descending. I assumed one-based paging with a default page size of 20. The paging helper, route mapper, locale mapper and directory activation rules are absent. The route lookup uses the supplied hierarchy and locale variations, accepts all reachable directories and returns the stored publish code. Render reads return the version data before external route checks. Actual route eligibility and status behavior may differ.",
    "The block render query supplies ordered list context for every matching block because the external display mapper determines listability. Region and render results contain stored blocks and type metadata. External display models, custom entity definitions and mapper-specific transformations cannot be derived from the supplied code.",
    "SQL Server datetime2 values retain their stored ticks. Default SqlClient materialization can yield DateTimeKind.Unspecified where EF IsUtc may have assigned Utc. I used OPENJSON for integer ranges to preserve membership semantics without expanding the SQL parameter count.",
    "I used no tools, searches, external sources or files. I did not compile or execute the translation. Row equivalence remains unverified, particularly for the incomplete handlers and missing domain definitions."
  ]
}
```