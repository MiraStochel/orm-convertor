FILE: EmailDomain.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class EmailDomain
{
    public int EmailDomainId { get; set; }

    public string Name { get; set; } = string.Empty;

    public byte[] NameHash { get; set; } = [];

    public DateTime CreateDate { get; set; }

    public ICollection<User> Users { get; set; } = new List<User>();
}
```

FILE: ImageAsset.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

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
    /// Read from the column ImageCropAnchorLocationId; the queries alias it.
    /// </summary>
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

    public ICollection<ImageAssetGroupItem> ImageAssetGroupItems { get; set; } = new List<ImageAssetGroupItem>();

    public ICollection<ImageAssetTag> ImageAssetTags { get; set; } = new List<ImageAssetTag>();
}
```

FILE: ImageAssetGroup.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class ImageAssetGroup
{
    public int ImageAssetGroupId { get; set; }

    public string GroupName { get; set; } = string.Empty;

    public int? ParentImageAssetGroupId { get; set; }

    public ImageAssetGroup? ParentImageAssetGroup { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }

    public User? Creator { get; set; }

    public ICollection<ImageAssetGroupItem> ImageAssetGroupItems { get; set; } = new List<ImageAssetGroupItem>();

    public ICollection<ImageAssetGroup> ChildImageAssetGroups { get; set; } = new List<ImageAssetGroup>();
}
```

FILE: ImageAssetGroupItem.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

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
namespace Cofoundry.Domain.Data;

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
namespace Cofoundry.Domain.Data;

public class Locale
{
    public int LocaleId { get; set; }

    public int? ParentLocaleId { get; set; }

    public Locale? ParentLocale { get; set; }

    public string IETFLanguageTag { get; set; } = string.Empty;

    public string LocaleName { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public ICollection<Locale> ChildLocales { get; set; } = new List<Locale>();
}
```

FILE: Page.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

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

    public ICollection<PageGroupItem> PageGroupItems { get; set; } = new List<PageGroupItem>();

    public ICollection<PageTag> PageTags { get; set; } = new List<PageTag>();

    public ICollection<PageVersion> PageVersions { get; set; } = new List<PageVersion>();

    public ICollection<PagePublishStatusQuery> PagePublishStatusQueries { get; set; } = new List<PagePublishStatusQuery>();

    public ICollection<PageAccessRule> AccessRules { get; set; } = new List<PageAccessRule>();
}
```

FILE: PageAccessRule.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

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
namespace Cofoundry.Domain.Data;

public class PageBlockType
{
    public int PageBlockTypeId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string FileName { get; set; } = string.Empty;

    public bool IsArchived { get; set; }

    public DateTime CreateDate { get; set; }

    public DateTime UpdateDate { get; set; }

    public ICollection<PageBlockTypeTemplate> PageBlockTemplates { get; set; } = new List<PageBlockTypeTemplate>();

    public ICollection<PageVersionBlock> PageVersionBlocks { get; set; } = new List<PageVersionBlock>();
}
```

FILE: PageBlockTypeTemplate.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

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
namespace Cofoundry.Domain.Data;

public class PageDirectory
{
    public int PageDirectoryId { get; set; }

    public int? ParentPageDirectoryId { get; set; }

    public PageDirectory? ParentPageDirectory { get; set; }

    public string? Name { get; set; }

    public string UrlPath { get; set; } = string.Empty;

    public int AccessRuleViolationActionId { get; set; }

    public string? UserAreaCodeForSignInRedirect { get; set; }

    public UserArea? UserAreaForSignInRedirect { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }

    public User? Creator { get; set; }

    public ICollection<Page> Pages { get; set; } = new List<Page>();

    public ICollection<PageDirectory> ChildPageDirectories { get; set; } = new List<PageDirectory>();

    public ICollection<PageDirectoryLocale> PageDirectoryLocales { get; set; } = new List<PageDirectoryLocale>();

    public ICollection<PageDirectoryAccessRule> AccessRules { get; set; } = new List<PageDirectoryAccessRule>();

    public ICollection<PageDirectoryClosure> AncestorPageDirectories { get; set; } = new List<PageDirectoryClosure>();

    public ICollection<PageDirectoryClosure> DescendantPageDirectories { get; set; } = new List<PageDirectoryClosure>();

    public PageDirectoryPath? PageDirectoryPath { get; set; }
}
```

FILE: PageDirectoryAccessRule.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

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
namespace Cofoundry.Domain.Data;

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
namespace Cofoundry.Domain.Data;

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
namespace Cofoundry.Domain.Data;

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
namespace Cofoundry.Domain.Data;

public class PageGroup
{
    public int PageGroupId { get; set; }

    public string GroupName { get; set; } = string.Empty;

    /// <summary>
    /// Read from the column ParentPageGroupId; the queries alias it.
    /// </summary>
    public int? ParentGroupId { get; set; }

    public PageGroup? ParentPageGroup { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }

    public User? Creator { get; set; }

    public ICollection<PageGroupItem> PageGroupItems { get; set; } = new List<PageGroupItem>();

    public ICollection<PageGroup> ChildPageGroups { get; set; } = new List<PageGroup>();
}
```

FILE: PageGroupItem.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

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
namespace Cofoundry.Domain.Data;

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
namespace Cofoundry.Domain.Data;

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
namespace Cofoundry.Domain.Data;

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

    public ICollection<PageTemplateRegion> PageTemplateRegions { get; set; } = new List<PageTemplateRegion>();

    public ICollection<PageVersion> PageVersions { get; set; } = new List<PageVersion>();
}
```

FILE: PageTemplateRegion.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageTemplateRegion
{
    public int PageTemplateRegionId { get; set; }

    public int PageTemplateId { get; set; }

    public PageTemplate? PageTemplate { get; set; }

    public string Name { get; set; } = string.Empty;

    public bool IsCustomEntityRegion { get; set; }

    public DateTime CreateDate { get; set; }

    public DateTime UpdateDate { get; set; }

    public ICollection<PageVersionBlock> PageVersionBlocks { get; set; } = new List<PageVersionBlock>();
}
```

FILE: PageVersion.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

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

    public ICollection<PagePublishStatusQuery> PagePublishStatusQueries { get; set; } = new List<PagePublishStatusQuery>();

    public ICollection<PageVersionBlock> PageVersionBlocks { get; set; } = new List<PageVersionBlock>();
}
```

FILE: PageVersionBlock.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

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
namespace Cofoundry.Domain.Data;

public class Permission
{
    public int PermissionId { get; set; }

    public string? EntityDefinitionCode { get; set; }

    public string PermissionCode { get; set; } = string.Empty;

    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}
```

FILE: Role.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class Role
{
    public int RoleId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? RoleCode { get; set; }

    public string UserAreaCode { get; set; } = string.Empty;

    public UserArea? UserArea { get; set; }

    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();

    public ICollection<PageAccessRule> PageAccessRules { get; set; } = new List<PageAccessRule>();

    public ICollection<PageDirectoryAccessRule> PageDirectoryAccessRules { get; set; } = new List<PageDirectoryAccessRule>();
}
```

FILE: RolePermission.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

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
namespace Cofoundry.Domain.Data;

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

    public bool IsSystemAccount { get; set; }

    public DateTime? AccountVerifiedDate { get; set; }

    public DateTime CreateDate { get; set; }

    public int? CreatorId { get; set; }

    public User? Creator { get; set; }
}
```

FILE: UserArea.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class UserArea
{
    public string UserAreaCode { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public ICollection<User> Users { get; set; } = new List<User>();

    public ICollection<PageAccessRule> PageAccessRules { get; set; } = new List<PageAccessRule>();

    public ICollection<PageDirectoryAccessRule> PageDirectoryAccessRules { get; set; } = new List<PageDirectoryAccessRule>();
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
                u.UserId, u.FirstName, u.LastName, u.DisplayName, u.Email, u.UniqueEmail, u.Username, u.UniqueUsername,
                u.EmailDomainId, u.Password, u.PasswordHashVersion, u.SecurityStamp, u.DeletedDate, u.DeactivatedDate,
                u.LastPasswordChangeDate, u.LastSignInDate, u.PreviousSignInDate, u.RequirePasswordChange, u.RoleId,
                u.UserAreaCode, u.IsSystemAccount, u.AccountVerifiedDate, u.CreateDate, u.CreatorId
            FROM [{{schema}}].[User] AS u
            WHERE u.UserAreaCode = @userAreaCode
                AND u.IsSystemAccount = 0
                AND u.DeletedDate IS NULL
                AND u.DeactivatedDate IS NULL
                AND u.UniqueUsername = @uniqueUsername
            """;

        return connection.Query<User>(sql, new
        {
            userAreaCode = new DbString { Value = userAreaCode, IsAnsi = true },
            uniqueUsername
        }).AsList();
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
            SELECT l.LocaleId, l.ParentLocaleId, l.IETFLanguageTag, l.LocaleName, l.IsActive
            FROM [{{schema}}].[Locale] AS l
            WHERE l.IsActive = 1
            ORDER BY l.LocaleName
            """;

        return connection.Query<Locale>(sql).AsList();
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
            SELECT p.PageBlockTypeId, p.Name, p.Description, p.FileName, p.IsArchived, p.CreateDate, p.UpdateDate
            FROM [{{schema}}].[PageBlockType] AS p
            WHERE p.IsArchived = 0
            ORDER BY p.Name, p.PageBlockTypeId
            """;

        const string templatesSql = """
            SELECT t.PageBlockTypeTemplateId, t.PageBlockTypeId, t.Name, t.Description, t.FileName, t.CreateDate
            FROM [{{schema}}].[PageBlockTypeTemplate] AS t
            INNER JOIN [{{schema}}].[PageBlockType] AS p ON p.PageBlockTypeId = t.PageBlockTypeId
            WHERE p.IsArchived = 0
            ORDER BY t.PageBlockTypeTemplateId
            """;

        var blockTypes = connection.Query<PageBlockType>(sql).AsList();
        var templates = connection.Query<PageBlockTypeTemplate>(templatesSql).ToLookup(t => t.PageBlockTypeId);

        foreach (var blockType in blockTypes)
        {
            blockType.PageBlockTemplates = templates[blockType.PageBlockTypeId].ToList();
        }

        return blockTypes;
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
            SELECT
                d.PageDirectoryId, d.ParentPageDirectoryId, d.Name, d.UrlPath, d.AccessRuleViolationActionId,
                d.UserAreaCodeForSignInRedirect, d.CreateDate, d.CreatorId
            FROM [{{schema}}].[PageDirectory] AS d
            ORDER BY d.PageDirectoryId
            """;

        const string accessRulesSql = """
            SELECT r.PageDirectoryAccessRuleId, r.PageDirectoryId, r.UserAreaCode, r.RoleId, r.CreateDate, r.CreatorId
            FROM [{{schema}}].[PageDirectoryAccessRule] AS r
            ORDER BY r.PageDirectoryAccessRuleId
            """;

        const string localesSql = """
            SELECT l.PageDirectoryLocaleId, l.PageDirectoryId, l.LocaleId, l.UrlPath, l.CreateDate, l.CreatorId
            FROM [{{schema}}].[PageDirectoryLocale] AS l
            ORDER BY l.PageDirectoryLocaleId
            """;

        var directories = connection.Query<PageDirectory>(sql).AsList();
        var accessRules = connection.Query<PageDirectoryAccessRule>(accessRulesSql).ToLookup(r => r.PageDirectoryId);
        var locales = connection.Query<PageDirectoryLocale>(localesSql).ToLookup(l => l.PageDirectoryId);

        foreach (var directory in directories)
        {
            directory.AccessRules = accessRules[directory.PageDirectoryId].ToList();
            directory.PageDirectoryLocales = locales[directory.PageDirectoryId].ToList();
        }

        return directories;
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
            SELECT
                g.GroupName AS [Name],
                g.PageGroupId AS [PageGroupId],
                g.ParentPageGroupId AS [ParentGroupId]
            FROM [{{schema}}].[PageGroup] AS g
            ORDER BY g.GroupName
            """;

        return connection.Query<dynamic>(sql).AsList();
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
                g.PageGroupId AS [PageGroup_PageGroupId],
                g.GroupName AS [PageGroup_GroupName],
                g.ParentPageGroupId AS [PageGroup_ParentGroupId],
                g.CreateDate AS [PageGroup_CreateDate],
                g.CreatorId AS [PageGroup_CreatorId],
                c.UserId AS [Creator_UserId],
                c.FirstName AS [Creator_FirstName],
                c.LastName AS [Creator_LastName],
                c.DisplayName AS [Creator_DisplayName],
                c.Email AS [Creator_Email],
                c.UniqueEmail AS [Creator_UniqueEmail],
                c.Username AS [Creator_Username],
                c.UniqueUsername AS [Creator_UniqueUsername],
                c.EmailDomainId AS [Creator_EmailDomainId],
                c.Password AS [Creator_Password],
                c.PasswordHashVersion AS [Creator_PasswordHashVersion],
                c.SecurityStamp AS [Creator_SecurityStamp],
                c.DeletedDate AS [Creator_DeletedDate],
                c.DeactivatedDate AS [Creator_DeactivatedDate],
                c.LastPasswordChangeDate AS [Creator_LastPasswordChangeDate],
                c.LastSignInDate AS [Creator_LastSignInDate],
                c.PreviousSignInDate AS [Creator_PreviousSignInDate],
                c.RequirePasswordChange AS [Creator_RequirePasswordChange],
                c.RoleId AS [Creator_RoleId],
                c.UserAreaCode AS [Creator_UserAreaCode],
                c.IsSystemAccount AS [Creator_IsSystemAccount],
                c.AccountVerifiedDate AS [Creator_AccountVerifiedDate],
                c.CreateDate AS [Creator_CreateDate],
                c.CreatorId AS [Creator_CreatorId],
                (
                    SELECT COUNT(*)
                    FROM [{{schema}}].[PageGroupItem] AS i
                    WHERE i.PageGroupId = g.PageGroupId
                ) AS [NumPages]
            FROM [{{schema}}].[PageGroup] AS g
            INNER JOIN [{{schema}}].[User] AS c ON c.UserId = g.CreatorId
            ORDER BY g.GroupName
            """;

        return connection.Query<dynamic>(sql).AsList();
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
            SELECT
                t.PageTemplateId, t.PageTypeId, t.FileName, t.FullPath, t.Name, t.Description,
                t.CustomEntityDefinitionCode, t.CustomEntityModelType, t.IsArchived, t.CreateDate, t.UpdateDate
            FROM [{{schema}}].[PageTemplate] AS t
            WHERE t.IsArchived = 0
            ORDER BY t.FileName
            """;

        return connection.Query<PageTemplate>(sql).AsList();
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
    public static List<Page> ExecuteAsync(IDbConnection connection, int PageId)
    {
        const string sql = """
            SELECT TOP (2)
                p.PageId, p.PageDirectoryId, p.LocaleId, p.UrlPath, p.PageTypeId, p.CustomEntityDefinitionCode,
                p.PublishStatusCode, p.PublishDate, p.LastPublishDate, p.AccessRuleViolationActionId,
                p.UserAreaCodeForSignInRedirect, p.CreateDate, p.CreatorId
            FROM [{{schema}}].[Page] AS p
            WHERE p.PageId = @PageId
            """;

        const string accessRulesSql = """
            SELECT r.PageAccessRuleId, r.PageId, r.UserAreaCode, r.RoleId, r.CreateDate, r.CreatorId
            FROM [{{schema}}].[PageAccessRule] AS r
            WHERE r.PageId = @PageId
            ORDER BY r.PageAccessRuleId
            """;

        var pages = connection.Query<Page>(sql, new { PageId }).AsList();
        var accessRules = connection.Query<PageAccessRule>(accessRulesSql, new { PageId }).ToLookup(r => r.PageId);

        foreach (var page in pages)
        {
            page.AccessRules = accessRules[page.PageId].ToList();
        }

        return pages;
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
    public static List<PageDirectoryClosure> MapInheritedRules(IDbConnection connection, int PageDirectoryId)
    {
        const string sql = """
            SELECT
                d.AncestorPageDirectoryId, d.DescendantPageDirectoryId, d.Distance,
                a.PageDirectoryId, a.ParentPageDirectoryId, a.Name, a.UrlPath, a.AccessRuleViolationActionId,
                a.UserAreaCodeForSignInRedirect, a.CreateDate, a.CreatorId,
                p.PageDirectoryId, p.Depth, p.FullUrlPath
            FROM [{{schema}}].[PageDirectoryClosure] AS d
            INNER JOIN [{{schema}}].[PageDirectory] AS a ON a.PageDirectoryId = d.AncestorPageDirectoryId
            LEFT JOIN [{{schema}}].[PageDirectoryPath] AS p ON p.PageDirectoryId = a.PageDirectoryId
            WHERE d.DescendantPageDirectoryId = @PageDirectoryId
                AND EXISTS (
                    SELECT 1
                    FROM [{{schema}}].[PageDirectoryAccessRule] AS r
                    WHERE r.PageDirectoryId = d.AncestorPageDirectoryId
                )
            ORDER BY d.Distance DESC, d.AncestorPageDirectoryId, d.DescendantPageDirectoryId
            """;

        const string accessRulesSql = """
            SELECT r.PageDirectoryAccessRuleId, r.PageDirectoryId, r.UserAreaCode, r.RoleId, r.CreateDate, r.CreatorId
            FROM [{{schema}}].[PageDirectoryAccessRule] AS r
            WHERE r.PageDirectoryId IN (
                SELECT d.AncestorPageDirectoryId
                FROM [{{schema}}].[PageDirectoryClosure] AS d
                WHERE d.DescendantPageDirectoryId = @PageDirectoryId
            )
            ORDER BY r.PageDirectoryAccessRuleId
            """;

        var closures = connection.Query<PageDirectoryClosure, PageDirectory, PageDirectoryPath, PageDirectoryClosure>(
            sql,
            (closure, ancestor, path) =>
            {
                ancestor.PageDirectoryPath = path;
                closure.AncestorPageDirectory = ancestor;
                return closure;
            },
            new { PageDirectoryId },
            splitOn: "PageDirectoryId,PageDirectoryId").AsList();

        var accessRules = connection
            .Query<PageDirectoryAccessRule>(accessRulesSql, new { PageDirectoryId })
            .ToLookup(r => r.PageDirectoryId);

        foreach (var closure in closures)
        {
            if (closure.AncestorPageDirectory is not null)
            {
                closure.AncestorPageDirectory.AccessRules = accessRules[closure.AncestorPageDirectoryId].ToList();
            }
        }

        return closures;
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
        // WorkFlowStatus.Draft = 1, WorkFlowStatus.Published = 4
        const string sql = """
            SELECT TOP (1)
                v.PageVersionId, v.PageId, v.PageTemplateId, v.DisplayVersion, v.Title, v.MetaDescription,
                v.WorkFlowStatusId, v.ExcludeFromSitemap, v.OpenGraphTitle, v.OpenGraphDescription, v.OpenGraphImageId,
                v.CreateDate, v.CreatorId,
                vc.UserId, vc.FirstName, vc.LastName, vc.DisplayName, vc.Email, vc.UniqueEmail, vc.Username, vc.UniqueUsername,
                vc.EmailDomainId, vc.Password, vc.PasswordHashVersion, vc.SecurityStamp, vc.DeletedDate, vc.DeactivatedDate,
                vc.LastPasswordChangeDate, vc.LastSignInDate, vc.PreviousSignInDate, vc.RequirePasswordChange, vc.RoleId,
                vc.UserAreaCode, vc.IsSystemAccount, vc.AccountVerifiedDate, vc.CreateDate, vc.CreatorId,
                t.PageTemplateId, t.PageTypeId, t.FileName, t.FullPath, t.Name, t.Description,
                t.CustomEntityDefinitionCode, t.CustomEntityModelType, t.IsArchived, t.CreateDate, t.UpdateDate,
                p.PageId, p.PageDirectoryId, p.LocaleId, p.UrlPath, p.PageTypeId, p.CustomEntityDefinitionCode,
                p.PublishStatusCode, p.PublishDate, p.LastPublishDate, p.AccessRuleViolationActionId,
                p.UserAreaCodeForSignInRedirect, p.CreateDate, p.CreatorId,
                pc.UserId, pc.FirstName, pc.LastName, pc.DisplayName, pc.Email, pc.UniqueEmail, pc.Username, pc.UniqueUsername,
                pc.EmailDomainId, pc.Password, pc.PasswordHashVersion, pc.SecurityStamp, pc.DeletedDate, pc.DeactivatedDate,
                pc.LastPasswordChangeDate, pc.LastSignInDate, pc.PreviousSignInDate, pc.RequirePasswordChange, pc.RoleId,
                pc.UserAreaCode, pc.IsSystemAccount, pc.AccountVerifiedDate, pc.CreateDate, pc.CreatorId,
                i.ImageAssetId, i.FileName, i.FileNameOnDisk, i.FileExtension, i.VerificationToken, i.WidthInPixels,
                i.HeightInPixels, i.ImageCropAnchorLocationId AS [DefaultAnchorLocation], i.Title, i.FileSizeInBytes,
                i.FileUpdateDate, i.CreateDate, i.CreatorId, i.UpdateDate, i.UpdaterId,
                ic.UserId, ic.FirstName, ic.LastName, ic.DisplayName, ic.Email, ic.UniqueEmail, ic.Username, ic.UniqueUsername,
                ic.EmailDomainId, ic.Password, ic.PasswordHashVersion, ic.SecurityStamp, ic.DeletedDate, ic.DeactivatedDate,
                ic.LastPasswordChangeDate, ic.LastSignInDate, ic.PreviousSignInDate, ic.RequirePasswordChange, ic.RoleId,
                ic.UserAreaCode, ic.IsSystemAccount, ic.AccountVerifiedDate, ic.CreateDate, ic.CreatorId
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            INNER JOIN [{{schema}}].[User] AS vc ON vc.UserId = v.CreatorId
            INNER JOIN [{{schema}}].[Page] AS p ON p.PageId = v.PageId
            INNER JOIN [{{schema}}].[User] AS pc ON pc.UserId = p.CreatorId
            LEFT JOIN [{{schema}}].[ImageAsset] AS i ON i.ImageAssetId = v.OpenGraphImageId
            LEFT JOIN [{{schema}}].[User] AS ic ON ic.UserId = i.CreatorId
            WHERE t.IsArchived = 0
                AND v.PageId = @id
            ORDER BY
                CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
                CASE WHEN v.WorkFlowStatusId = 4 THEN 1 ELSE 0 END DESC,
                v.CreateDate DESC
            """;

        const string tagsSql = """
            SELECT
                pt.PageId, pt.TagId, pt.CreateDate, pt.CreatorId,
                t.TagId, t.TagText, t.CreateDate
            FROM [{{schema}}].[PageTag] AS pt
            INNER JOIN [{{schema}}].[Tag] AS t ON t.TagId = pt.TagId
            WHERE pt.PageId = @id
            ORDER BY pt.PageId, pt.TagId
            """;

        var versions = connection.Query<PageVersion, User, PageTemplate, Page, User, ImageAsset, User, PageVersion>(
            sql,
            (version, creator, template, page, pageCreator, image, imageCreator) =>
            {
                page.Creator = pageCreator;

                if (image is not null)
                {
                    image.Creator = imageCreator;
                }

                version.Creator = creator;
                version.PageTemplate = template;
                version.Page = page;
                version.OpenGraphImageAsset = image;
                return version;
            },
            new { id },
            splitOn: "UserId,PageTemplateId,PageId,UserId,ImageAssetId,UserId").AsList();

        var pageTags = connection.Query<PageTag, Tag, PageTag>(
            tagsSql,
            (pageTag, tag) =>
            {
                pageTag.Tag = tag;
                return pageTag;
            },
            new { id },
            splitOn: "TagId").ToLookup(t => t.PageId);

        foreach (var version in versions)
        {
            if (version.Page is not null)
            {
                version.Page.PageTags = pageTags[version.PageId].ToList();
            }
        }

        return versions;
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
    public static List<PageDirectory> ExecuteAsync(IDbConnection connection, int PageDirectoryId)
    {
        const string sql = """
            SELECT TOP (2)
                d.PageDirectoryId, d.ParentPageDirectoryId, d.Name, d.UrlPath, d.AccessRuleViolationActionId,
                d.UserAreaCodeForSignInRedirect, d.CreateDate, d.CreatorId
            FROM [{{schema}}].[PageDirectory] AS d
            WHERE d.PageDirectoryId = @PageDirectoryId
            """;

        const string accessRulesSql = """
            SELECT r.PageDirectoryAccessRuleId, r.PageDirectoryId, r.UserAreaCode, r.RoleId, r.CreateDate, r.CreatorId
            FROM [{{schema}}].[PageDirectoryAccessRule] AS r
            WHERE r.PageDirectoryId = @PageDirectoryId
            ORDER BY r.PageDirectoryAccessRuleId
            """;

        var directories = connection.Query<PageDirectory>(sql, new { PageDirectoryId }).AsList();
        var accessRules = connection
            .Query<PageDirectoryAccessRule>(accessRulesSql, new { PageDirectoryId })
            .ToLookup(r => r.PageDirectoryId);

        foreach (var directory in directories)
        {
            directory.AccessRules = accessRules[directory.PageDirectoryId].ToList();
        }

        return directories;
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
    public static List<PageDirectoryClosure> MapInheritedRules(IDbConnection connection, int PageDirectoryId)
    {
        const string sql = """
            SELECT
                d.AncestorPageDirectoryId, d.DescendantPageDirectoryId, d.Distance,
                a.PageDirectoryId, a.ParentPageDirectoryId, a.Name, a.UrlPath, a.AccessRuleViolationActionId,
                a.UserAreaCodeForSignInRedirect, a.CreateDate, a.CreatorId,
                p.PageDirectoryId, p.Depth, p.FullUrlPath
            FROM [{{schema}}].[PageDirectoryClosure] AS d
            INNER JOIN [{{schema}}].[PageDirectory] AS a ON a.PageDirectoryId = d.AncestorPageDirectoryId
            LEFT JOIN [{{schema}}].[PageDirectoryPath] AS p ON p.PageDirectoryId = a.PageDirectoryId
            WHERE d.DescendantPageDirectoryId = @PageDirectoryId
                AND d.AncestorPageDirectoryId <> d.DescendantPageDirectoryId
                AND EXISTS (
                    SELECT 1
                    FROM [{{schema}}].[PageDirectoryAccessRule] AS r
                    WHERE r.PageDirectoryId = d.AncestorPageDirectoryId
                )
            ORDER BY d.Distance DESC, d.AncestorPageDirectoryId, d.DescendantPageDirectoryId
            """;

        const string accessRulesSql = """
            SELECT r.PageDirectoryAccessRuleId, r.PageDirectoryId, r.UserAreaCode, r.RoleId, r.CreateDate, r.CreatorId
            FROM [{{schema}}].[PageDirectoryAccessRule] AS r
            WHERE r.PageDirectoryId IN (
                SELECT d.AncestorPageDirectoryId
                FROM [{{schema}}].[PageDirectoryClosure] AS d
                WHERE d.DescendantPageDirectoryId = @PageDirectoryId
                    AND d.AncestorPageDirectoryId <> d.DescendantPageDirectoryId
            )
            ORDER BY r.PageDirectoryAccessRuleId
            """;

        var closures = connection.Query<PageDirectoryClosure, PageDirectory, PageDirectoryPath, PageDirectoryClosure>(
            sql,
            (closure, ancestor, path) =>
            {
                ancestor.PageDirectoryPath = path;
                closure.AncestorPageDirectory = ancestor;
                return closure;
            },
            new { PageDirectoryId },
            splitOn: "PageDirectoryId,PageDirectoryId").AsList();

        var accessRules = connection
            .Query<PageDirectoryAccessRule>(accessRulesSql, new { PageDirectoryId })
            .ToLookup(r => r.PageDirectoryId);

        foreach (var closure in closures)
        {
            if (closure.AncestorPageDirectory is not null)
            {
                closure.AncestorPageDirectory.AccessRules = accessRules[closure.AncestorPageDirectoryId].ToList();
            }
        }

        return closures;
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
    public static List<dynamic> ExecuteAsync(
        IDbConnection connection,
        IEnumerable<int> PageDirectoryIds,
        string Name,
        string EntityDefinitionCode)
    {
        const string sql = """
            SELECT
                d.PageDirectoryId AS [RootEntityId],
                COALESCE(d.Name, d.UrlPath) AS [RootEntityTitle],
                @Name AS [EntityDefinitionName],
                @EntityDefinitionCode AS [EntityDefinitionCode]
            FROM [{{schema}}].[PageDirectory] AS d
            WHERE d.PageDirectoryId IN @PageDirectoryIds
            """;

        return connection.Query<dynamic>(sql, new { PageDirectoryIds, Name, EntityDefinitionCode }).AsList();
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
                c.UserId AS [Creator_UserId],
                c.FirstName AS [Creator_FirstName],
                c.LastName AS [Creator_LastName],
                c.DisplayName AS [Creator_DisplayName],
                c.Email AS [Creator_Email],
                c.UniqueEmail AS [Creator_UniqueEmail],
                c.Username AS [Creator_Username],
                c.UniqueUsername AS [Creator_UniqueUsername],
                c.EmailDomainId AS [Creator_EmailDomainId],
                c.Password AS [Creator_Password],
                c.PasswordHashVersion AS [Creator_PasswordHashVersion],
                c.SecurityStamp AS [Creator_SecurityStamp],
                c.DeletedDate AS [Creator_DeletedDate],
                c.DeactivatedDate AS [Creator_DeactivatedDate],
                c.LastPasswordChangeDate AS [Creator_LastPasswordChangeDate],
                c.LastSignInDate AS [Creator_LastSignInDate],
                c.PreviousSignInDate AS [Creator_PreviousSignInDate],
                c.RequirePasswordChange AS [Creator_RequirePasswordChange],
                c.RoleId AS [Creator_RoleId],
                c.UserAreaCode AS [Creator_UserAreaCode],
                c.IsSystemAccount AS [Creator_IsSystemAccount],
                c.AccountVerifiedDate AS [Creator_AccountVerifiedDate],
                c.CreateDate AS [Creator_CreateDate],
                c.CreatorId AS [Creator_CreatorId],
                d.PageDirectoryId AS [PageDirectory_PageDirectoryId],
                d.ParentPageDirectoryId AS [PageDirectory_ParentPageDirectoryId],
                d.Name AS [PageDirectory_Name],
                d.UrlPath AS [PageDirectory_UrlPath],
                d.AccessRuleViolationActionId AS [PageDirectory_AccessRuleViolationActionId],
                d.UserAreaCodeForSignInRedirect AS [PageDirectory_UserAreaCodeForSignInRedirect],
                d.CreateDate AS [PageDirectory_CreateDate],
                d.CreatorId AS [PageDirectory_CreatorId],
                (
                    SELECT COUNT(*)
                    FROM [{{schema}}].[Page] AS p
                    WHERE p.PageDirectoryId = d.PageDirectoryId
                ) AS [NumPages]
            FROM [{{schema}}].[PageDirectory] AS d
            INNER JOIN [{{schema}}].[User] AS c ON c.UserId = d.CreatorId
            """;

        return connection.Query<dynamic>(sql).AsList();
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
    public static List<PageVersionBlock> GetPageVersionBlocksAsync(IDbConnection connection, int PageVersionId)
    {
        const string sql = """
            SELECT
                b.PageVersionBlockId, b.PageVersionId, b.PageTemplateRegionId, b.PageBlockTypeId, b.SerializedData,
                b.Ordering, b.PageBlockTypeTemplateId, b.CreateDate, b.CreatorId, b.UpdateDate
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.PageBlockTypeId = b.PageBlockTypeId
            WHERE bt.IsArchived = 0
                AND b.PageVersionId = @PageVersionId
            """;

        return connection.Query<PageVersionBlock>(sql, new { PageVersionId }).AsList();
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
    public static List<PageVersion> QueryPageAsync(IDbConnection connection, int PageId, int pageVersionId)
    {
        const string sql = """
            SELECT TOP (1)
                v.PageVersionId, v.PageId, v.PageTemplateId, v.DisplayVersion, v.Title, v.MetaDescription,
                v.WorkFlowStatusId, v.ExcludeFromSitemap, v.OpenGraphTitle, v.OpenGraphDescription, v.OpenGraphImageId,
                v.CreateDate, v.CreatorId,
                p.PageId, p.PageDirectoryId, p.LocaleId, p.UrlPath, p.PageTypeId, p.CustomEntityDefinitionCode,
                p.PublishStatusCode, p.PublishDate, p.LastPublishDate, p.AccessRuleViolationActionId,
                p.UserAreaCodeForSignInRedirect, p.CreateDate, p.CreatorId,
                i.ImageAssetId, i.FileName, i.FileNameOnDisk, i.FileExtension, i.VerificationToken, i.WidthInPixels,
                i.HeightInPixels, i.ImageCropAnchorLocationId AS [DefaultAnchorLocation], i.Title, i.FileSizeInBytes,
                i.FileUpdateDate, i.CreateDate, i.CreatorId, i.UpdateDate, i.UpdaterId,
                t.PageTemplateId, t.PageTypeId, t.FileName, t.FullPath, t.Name, t.Description,
                t.CustomEntityDefinitionCode, t.CustomEntityModelType, t.IsArchived, t.CreateDate, t.UpdateDate
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            INNER JOIN [{{schema}}].[Page] AS p ON p.PageId = v.PageId
            LEFT JOIN [{{schema}}].[ImageAsset] AS i ON i.ImageAssetId = v.OpenGraphImageId
            WHERE t.IsArchived = 0
                AND v.PageId = @PageId
                AND v.PageVersionId = @pageVersionId
            """;

        const string regionsSql = """
            SELECT r.PageTemplateRegionId, r.PageTemplateId, r.Name, r.IsCustomEntityRegion, r.CreateDate, r.UpdateDate
            FROM [{{schema}}].[PageTemplateRegion] AS r
            WHERE r.PageTemplateId = @PageTemplateId
            ORDER BY r.PageTemplateRegionId
            """;

        var versions = connection.Query<PageVersion, Page, ImageAsset, PageTemplate, PageVersion>(
            sql,
            (version, page, image, template) =>
            {
                version.Page = page;
                version.OpenGraphImageAsset = image;
                version.PageTemplate = template;
                return version;
            },
            new { PageId, pageVersionId },
            splitOn: "PageId,ImageAssetId,PageTemplateId").AsList();

        foreach (var version in versions)
        {
            if (version.PageTemplate is not null)
            {
                version.PageTemplate.PageTemplateRegions = connection
                    .Query<PageTemplateRegion>(regionsSql, new { version.PageTemplateId })
                    .AsList();
            }
        }

        return versions;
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
    public static List<PageVersionBlock> GetPageBlocksAsync(IDbConnection connection, int PageVersionId)
    {
        const string sql = """
            SELECT
                b.PageVersionBlockId, b.PageVersionId, b.PageTemplateRegionId, b.PageBlockTypeId, b.SerializedData,
                b.Ordering, b.PageBlockTypeTemplateId, b.CreateDate, b.CreatorId, b.UpdateDate
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.PageBlockTypeId = b.PageBlockTypeId
            WHERE bt.IsArchived = 0
                AND b.PageVersionId = @PageVersionId
            """;

        return connection.Query<PageVersionBlock>(sql, new { PageVersionId }).AsList();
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
            SELECT
                b.PageVersionBlockId, b.PageVersionId, b.PageTemplateRegionId, b.PageBlockTypeId, b.SerializedData,
                b.Ordering, b.PageBlockTypeTemplateId, b.CreateDate, b.CreatorId, b.UpdateDate
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.PageBlockTypeId = b.PageBlockTypeId
            WHERE bt.IsArchived = 0
                AND b.PageVersionId IN @versionIds
            """;

        return connection.Query<PageVersionBlock>(sql, new { versionIds }).AsList();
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
    public static List<PageVersion> QueryPageAsync(IDbConnection connection, int PageId, int pageVersionId)
    {
        const string sql = """
            SELECT TOP (1)
                v.PageVersionId, v.PageId, v.PageTemplateId, v.DisplayVersion, v.Title, v.MetaDescription,
                v.WorkFlowStatusId, v.ExcludeFromSitemap, v.OpenGraphTitle, v.OpenGraphDescription, v.OpenGraphImageId,
                v.CreateDate, v.CreatorId,
                i.ImageAssetId, i.FileName, i.FileNameOnDisk, i.FileExtension, i.VerificationToken, i.WidthInPixels,
                i.HeightInPixels, i.ImageCropAnchorLocationId AS [DefaultAnchorLocation], i.Title, i.FileSizeInBytes,
                i.FileUpdateDate, i.CreateDate, i.CreatorId, i.UpdateDate, i.UpdaterId
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            LEFT JOIN [{{schema}}].[ImageAsset] AS i ON i.ImageAssetId = v.OpenGraphImageId
            WHERE t.IsArchived = 0
                AND v.PageId = @PageId
                AND v.PageVersionId = @pageVersionId
            """;

        return connection.Query<PageVersion, ImageAsset, PageVersion>(
            sql,
            (version, image) =>
            {
                version.OpenGraphImageAsset = image;
                return version;
            },
            new { PageId, pageVersionId },
            splitOn: "ImageAssetId").AsList();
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
            SELECT
                p.PageId, p.PageDirectoryId, p.LocaleId, p.UrlPath, p.PageTypeId, p.CustomEntityDefinitionCode,
                p.PublishStatusCode, p.PublishDate, p.LastPublishDate, p.AccessRuleViolationActionId,
                p.UserAreaCodeForSignInRedirect, p.CreateDate, p.CreatorId
            FROM [{{schema}}].[Page] AS p
            ORDER BY p.PageId
            """;

        const string accessRulesSql = """
            SELECT r.PageAccessRuleId, r.PageId, r.UserAreaCode, r.RoleId, r.CreateDate, r.CreatorId
            FROM [{{schema}}].[PageAccessRule] AS r
            ORDER BY r.PageAccessRuleId
            """;

        var pages = connection.Query<Page>(sql).AsList();
        var accessRules = connection.Query<PageAccessRule>(accessRulesSql).ToLookup(r => r.PageId);

        foreach (var page in pages)
        {
            page.AccessRules = accessRules[page.PageId].ToList();
        }

        return pages;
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
            SELECT
                v.PageId,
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
            SELECT
                t.PageTemplateId,
                CAST(CASE WHEN EXISTS (
                    SELECT 1
                    FROM [{{schema}}].[PageTemplateRegion] AS r
                    WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = 0
                ) THEN 1 ELSE 0 END AS bit) AS [HasPageRegions],
                CAST(CASE WHEN EXISTS (
                    SELECT 1
                    FROM [{{schema}}].[PageTemplateRegion] AS r
                    WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = 1
                ) THEN 1 ELSE 0 END AS bit) AS [HasCustomEntityRegions]
            FROM [{{schema}}].[PageTemplate] AS t
            WHERE t.IsArchived = 0
            """;

        return connection.Query<dynamic>(sql).AsList();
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
            SELECT r.PageAccessRuleId, r.PageId, r.UserAreaCode, r.RoleId, r.CreateDate, r.CreatorId
            FROM [{{schema}}].[PageAccessRule] AS r
            ORDER BY r.UserAreaCode, r.RoleId
            """;

        return connection.Query<PageAccessRule>(sql).AsList();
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
    public static List<Page> QueryPages(IDbConnection connection, short publishStatusQueryId, IEnumerable<int> PageIds)
    {
        const string sql = """
            SELECT
                p.PageId, p.PageDirectoryId, p.LocaleId, p.UrlPath, p.PageTypeId, p.CustomEntityDefinitionCode,
                p.PublishStatusCode, p.PublishDate, p.LastPublishDate, p.AccessRuleViolationActionId,
                p.UserAreaCodeForSignInRedirect, p.CreateDate, p.CreatorId,
                c.UserId, c.FirstName, c.LastName, c.DisplayName, c.Email, c.UniqueEmail, c.Username, c.UniqueUsername,
                c.EmailDomainId, c.Password, c.PasswordHashVersion, c.SecurityStamp, c.DeletedDate, c.DeactivatedDate,
                c.LastPasswordChangeDate, c.LastSignInDate, c.PreviousSignInDate, c.RequirePasswordChange, c.RoleId,
                c.UserAreaCode, c.IsSystemAccount, c.AccountVerifiedDate, c.CreateDate, c.CreatorId
            FROM [{{schema}}].[PagePublishStatusQuery] AS q
            INNER JOIN [{{schema}}].[PageVersion] AS v ON v.PageVersionId = q.PageVersionId
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            INNER JOIN [{{schema}}].[Page] AS p ON p.PageId = q.PageId
            INNER JOIN [{{schema}}].[User] AS c ON c.UserId = p.CreatorId
            WHERE q.PublishStatusQueryId = @publishStatusQueryId
                AND t.IsArchived = 0
                AND q.PageId IN @PageIds
            """;

        return connection.Query<Page, User, Page>(
            sql,
            (page, creator) =>
            {
                page.Creator = creator;
                return page;
            },
            new { publishStatusQueryId, PageIds },
            splitOn: "UserId").AsList();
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
    public static List<PageTemplate> ExecuteAsync(IDbConnection connection, int PageTemplateId)
    {
        const string sql = """
            SELECT TOP (2)
                t.PageTemplateId, t.PageTypeId, t.FileName, t.FullPath, t.Name, t.Description,
                t.CustomEntityDefinitionCode, t.CustomEntityModelType, t.IsArchived, t.CreateDate, t.UpdateDate
            FROM [{{schema}}].[PageTemplate] AS t
            WHERE t.PageTemplateId = @PageTemplateId
            """;

        const string regionsSql = """
            SELECT r.PageTemplateRegionId, r.PageTemplateId, r.Name, r.IsCustomEntityRegion, r.CreateDate, r.UpdateDate
            FROM [{{schema}}].[PageTemplateRegion] AS r
            WHERE r.PageTemplateId = @PageTemplateId
            ORDER BY r.PageTemplateRegionId
            """;

        var templates = connection.Query<PageTemplate>(sql, new { PageTemplateId }).AsList();
        var regions = connection
            .Query<PageTemplateRegion>(regionsSql, new { PageTemplateId })
            .ToLookup(r => r.PageTemplateId);

        foreach (var template in templates)
        {
            template.PageTemplateRegions = regions[template.PageTemplateId].ToList();
        }

        return templates;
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
    public static List<dynamic> ExecuteAsync(
        IDbConnection connection,
        IEnumerable<int> PageVersionBlockIds,
        string EntityDefinitionCode,
        string Name)
    {
        const string sql = """
            SELECT
                b.PageVersionBlockId AS [ChildEntityId],
                v.PageId AS [RootEntityId],
                v.Title AS [RootEntityTitle],
                @EntityDefinitionCode AS [EntityDefinitionCode],
                @Name AS [EntityDefinitionName],
                CAST(CASE WHEN NOT EXISTS (
                    SELECT 1
                    FROM [{{schema}}].[PagePublishStatusQuery] AS q
                    WHERE q.PageVersionId = v.PageVersionId
                ) THEN 1 ELSE 0 END AS bit) AS [IsPreviousVersion]
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.PageBlockTypeId = b.PageBlockTypeId
            INNER JOIN [{{schema}}].[PageVersion] AS v ON v.PageVersionId = b.PageVersionId
            WHERE bt.IsArchived = 0
                AND b.PageVersionBlockId IN @PageVersionBlockIds
            """;

        return connection.Query<dynamic>(sql, new { PageVersionBlockIds, EntityDefinitionCode, Name }).AsList();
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
                b.PageVersionBlockId AS [PageBlock_PageVersionBlockId],
                b.PageVersionId AS [PageBlock_PageVersionId],
                b.PageTemplateRegionId AS [PageBlock_PageTemplateRegionId],
                b.PageBlockTypeId AS [PageBlock_PageBlockTypeId],
                b.SerializedData AS [PageBlock_SerializedData],
                b.Ordering AS [PageBlock_Ordering],
                b.PageBlockTypeTemplateId AS [PageBlock_PageBlockTypeTemplateId],
                b.CreateDate AS [PageBlock_CreateDate],
                b.CreatorId AS [PageBlock_CreatorId],
                b.UpdateDate AS [PageBlock_UpdateDate],
                bt.FileName AS [BlockTypeFileName]
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.PageBlockTypeId = b.PageBlockTypeId
            WHERE bt.IsArchived = 0
                AND b.PageVersionBlockId = @pageVersionBlockId
            """;

        return connection.Query<dynamic>(sql, new { pageVersionBlockId }).AsList();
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
    public static List<dynamic> GetOrderedBlockIds(IDbConnection connection, int PageVersionId, int PageTemplateRegionId)
    {
        const string sql = """
            SELECT b.PageVersionBlockId
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.PageBlockTypeId = b.PageBlockTypeId
            WHERE bt.IsArchived = 0
                AND b.PageVersionId = @PageVersionId
                AND b.PageTemplateRegionId = @PageTemplateRegionId
            ORDER BY b.Ordering
            """;

        return connection.Query<dynamic>(sql, new { PageVersionId, PageTemplateRegionId }).AsList();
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
    public static List<dynamic> ExecuteAsync(
        IDbConnection connection,
        IEnumerable<int> PageVersionIds,
        string EntityDefinitionCode,
        string Name)
    {
        const string sql = """
            SELECT
                v.PageVersionId AS [ChildEntityId],
                v.PageId AS [RootEntityId],
                v.Title AS [RootEntityTitle],
                @EntityDefinitionCode AS [EntityDefinitionCode],
                @Name AS [EntityDefinitionName],
                CAST(CASE WHEN NOT EXISTS (
                    SELECT 1
                    FROM [{{schema}}].[PagePublishStatusQuery] AS q
                    WHERE q.PageVersionId = v.PageVersionId
                ) THEN 1 ELSE 0 END AS bit) AS [IsPreviousVersion]
            FROM [{{schema}}].[PageVersion] AS v
            WHERE v.PageVersionId IN @PageVersionIds
            """;

        return connection.Query<dynamic>(sql, new { PageVersionIds, EntityDefinitionCode, Name }).AsList();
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
        // WorkFlowStatus.Draft = 1
        const string sql = """
            SELECT
                v.PageVersionId, v.PageId, v.PageTemplateId, v.DisplayVersion, v.Title, v.MetaDescription,
                v.WorkFlowStatusId, v.ExcludeFromSitemap, v.OpenGraphTitle, v.OpenGraphDescription, v.OpenGraphImageId,
                v.CreateDate, v.CreatorId,
                c.UserId, c.FirstName, c.LastName, c.DisplayName, c.Email, c.UniqueEmail, c.Username, c.UniqueUsername,
                c.EmailDomainId, c.Password, c.PasswordHashVersion, c.SecurityStamp, c.DeletedDate, c.DeactivatedDate,
                c.LastPasswordChangeDate, c.LastSignInDate, c.PreviousSignInDate, c.RequirePasswordChange, c.RoleId,
                c.UserAreaCode, c.IsSystemAccount, c.AccountVerifiedDate, c.CreateDate, c.CreatorId,
                t.PageTemplateId, t.PageTypeId, t.FileName, t.FullPath, t.Name, t.Description,
                t.CustomEntityDefinitionCode, t.CustomEntityModelType, t.IsArchived, t.CreateDate, t.UpdateDate,
                i.ImageAssetId, i.FileName, i.FileNameOnDisk, i.FileExtension, i.VerificationToken, i.WidthInPixels,
                i.HeightInPixels, i.ImageCropAnchorLocationId AS [DefaultAnchorLocation], i.Title, i.FileSizeInBytes,
                i.FileUpdateDate, i.CreateDate, i.CreatorId, i.UpdateDate, i.UpdaterId
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            INNER JOIN [{{schema}}].[User] AS c ON c.UserId = v.CreatorId
            LEFT JOIN [{{schema}}].[ImageAsset] AS i ON i.ImageAssetId = v.OpenGraphImageId
            WHERE t.IsArchived = 0
                AND v.PageId = @id
            ORDER BY
                CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
                v.CreateDate DESC
            """;

        return connection.Query<PageVersion, User, PageTemplate, ImageAsset, PageVersion>(
            sql,
            (version, creator, template, image) =>
            {
                version.Creator = creator;
                version.PageTemplate = template;
                version.OpenGraphImageAsset = image;
                return version;
            },
            new { id },
            splitOn: "UserId,PageTemplateId,ImageAssetId").AsList();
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
            SELECT r.RoleId, r.Title, r.RoleCode, r.UserAreaCode
            FROM [{{schema}}].[Role] AS r
            WHERE r.RoleCode IS NOT NULL
            """;

        return connection.Query<Role>(sql).AsList();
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
            SELECT TOP (2) u.Email, u.FirstName, u.LastName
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

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageAccessRuleSetCommandByIdQueryHandler_ExecuteAsync
{
    public static List<Page> ExecuteAsync(IDbConnection connection, int Id)
    {
        const string sql = """
            SELECT TOP (2)
                p.PageId, p.PageDirectoryId, p.LocaleId, p.UrlPath, p.PageTypeId, p.CustomEntityDefinitionCode,
                p.PublishStatusCode, p.PublishDate, p.LastPublishDate, p.AccessRuleViolationActionId,
                p.UserAreaCodeForSignInRedirect, p.CreateDate, p.CreatorId
            FROM [{{schema}}].[Page] AS p
            WHERE p.PageId = @Id
            """;

        const string accessRulesSql = """
            SELECT r.PageAccessRuleId, r.PageId, r.UserAreaCode, r.RoleId, r.CreateDate, r.CreatorId
            FROM [{{schema}}].[PageAccessRule] AS r
            WHERE r.PageId = @Id
            ORDER BY r.PageAccessRuleId
            """;

        var pages = connection.Query<Page>(sql, new { Id }).AsList();
        var accessRules = connection.Query<PageAccessRule>(accessRulesSql, new { Id }).ToLookup(r => r.PageId);

        foreach (var page in pages)
        {
            page.AccessRules = accessRules[page.PageId].ToList();
        }

        return pages;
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
    public static List<Page> ExecuteAsync(IDbConnection connection, int Id)
    {
        const string sql = """
            SELECT TOP (2)
                p.PageId, p.PageDirectoryId, p.LocaleId, p.UrlPath, p.PageTypeId, p.CustomEntityDefinitionCode,
                p.PublishStatusCode, p.PublishDate, p.LastPublishDate, p.AccessRuleViolationActionId,
                p.UserAreaCodeForSignInRedirect, p.CreateDate, p.CreatorId
            FROM [{{schema}}].[Page] AS p
            WHERE p.PageId = @Id
            """;

        const string tagsSql = """
            SELECT
                pt.PageId, pt.TagId, pt.CreateDate, pt.CreatorId,
                t.TagId, t.TagText, t.CreateDate
            FROM [{{schema}}].[PageTag] AS pt
            INNER JOIN [{{schema}}].[Tag] AS t ON t.TagId = pt.TagId
            WHERE pt.PageId = @Id
            ORDER BY pt.PageId, pt.TagId
            """;

        var pages = connection.Query<Page>(sql, new { Id }).AsList();
        var pageTags = connection.Query<PageTag, Tag, PageTag>(
            tagsSql,
            (pageTag, tag) =>
            {
                pageTag.Tag = tag;
                return pageTag;
            },
            new { Id },
            splitOn: "TagId").ToLookup(t => t.PageId);

        foreach (var page in pages)
        {
            page.PageTags = pageTags[page.PageId].ToList();
        }

        return pages;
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
    public static List<PageDirectory> ExecuteAsync(IDbConnection connection, int Id)
    {
        const string sql = """
            SELECT TOP (2)
                d.PageDirectoryId, d.ParentPageDirectoryId, d.Name, d.UrlPath, d.AccessRuleViolationActionId,
                d.UserAreaCodeForSignInRedirect, d.CreateDate, d.CreatorId
            FROM [{{schema}}].[PageDirectory] AS d
            WHERE d.PageDirectoryId = @Id
            """;

        const string accessRulesSql = """
            SELECT r.PageDirectoryAccessRuleId, r.PageDirectoryId, r.UserAreaCode, r.RoleId, r.CreateDate, r.CreatorId
            FROM [{{schema}}].[PageDirectoryAccessRule] AS r
            WHERE r.PageDirectoryId = @Id
            ORDER BY r.PageDirectoryAccessRuleId
            """;

        var directories = connection.Query<PageDirectory>(sql, new { Id }).AsList();
        var accessRules = connection
            .Query<PageDirectoryAccessRule>(accessRulesSql, new { Id })
            .ToLookup(r => r.PageDirectoryId);

        foreach (var directory in directories)
        {
            directory.AccessRules = accessRules[directory.PageDirectoryId].ToList();
        }

        return directories;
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
    public static List<PageDirectory> ExecuteAsync(IDbConnection connection, int Id)
    {
        const string sql = """
            SELECT TOP (2)
                d.PageDirectoryId, d.ParentPageDirectoryId, d.Name, d.UrlPath, d.AccessRuleViolationActionId,
                d.UserAreaCodeForSignInRedirect, d.CreateDate, d.CreatorId
            FROM [{{schema}}].[PageDirectory] AS d
            WHERE d.PageDirectoryId = @Id
            """;

        return connection.Query<PageDirectory>(sql, new { Id }).AsList();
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
    public static List<dynamic> ExecuteAsync(IDbConnection connection, int Id, int draft)
    {
        const string sql = """
            SELECT TOP (2)
                v.MetaDescription,
                v.OpenGraphDescription,
                v.OpenGraphImageId,
                v.OpenGraphTitle,
                v.PageId,
                CAST(CASE WHEN v.ExcludeFromSitemap = 0 THEN 1 ELSE 0 END AS bit) AS [ShowInSiteMap],
                v.Title
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
                AND v.PageId = @Id
                AND v.WorkFlowStatusId = @draft
            """;

        return connection.Query<dynamic>(sql, new { Id, draft }).AsList();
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
    public static List<dynamic> ExecuteAsync(IDbConnection connection, int Id)
    {
        const string sql = """
            SELECT TOP (2)
                b.PageVersionBlockId AS [PageBlock_PageVersionBlockId],
                b.PageVersionId AS [PageBlock_PageVersionId],
                b.PageTemplateRegionId AS [PageBlock_PageTemplateRegionId],
                b.PageBlockTypeId AS [PageBlock_PageBlockTypeId],
                b.SerializedData AS [PageBlock_SerializedData],
                b.Ordering AS [PageBlock_Ordering],
                b.PageBlockTypeTemplateId AS [PageBlock_PageBlockTypeTemplateId],
                b.CreateDate AS [PageBlock_CreateDate],
                b.CreatorId AS [PageBlock_CreatorId],
                b.UpdateDate AS [PageBlock_UpdateDate],
                bt.FileName AS [BlockTypeFileName]
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.PageBlockTypeId = b.PageBlockTypeId
            WHERE b.PageVersionBlockId = @Id
            """;

        return connection.Query<dynamic>(sql, new { Id }).AsList();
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
    public static List<User> ExecuteAsync(IDbConnection connection, int Id)
    {
        const string sql = """
            SELECT TOP (2)
                u.UserId, u.FirstName, u.LastName, u.DisplayName, u.Email, u.UniqueEmail, u.Username, u.UniqueUsername,
                u.EmailDomainId, u.Password, u.PasswordHashVersion, u.SecurityStamp, u.DeletedDate, u.DeactivatedDate,
                u.LastPasswordChangeDate, u.LastSignInDate, u.PreviousSignInDate, u.RequirePasswordChange, u.RoleId,
                u.UserAreaCode, u.IsSystemAccount, u.AccountVerifiedDate, u.CreateDate, u.CreatorId
            FROM [{{schema}}].[User] AS u
            WHERE u.DeletedDate IS NULL
                AND u.IsSystemAccount = 0
                AND u.UserId = @Id
            """;

        return connection.Query<User>(sql, new { Id }).AsList();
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
    public static List<User> ExecuteAsync(IDbConnection connection, int UserId)
    {
        const string sql = """
            SELECT TOP (2)
                u.UserId, u.FirstName, u.LastName, u.DisplayName, u.Email, u.UniqueEmail, u.Username, u.UniqueUsername,
                u.EmailDomainId, u.Password, u.PasswordHashVersion, u.SecurityStamp, u.DeletedDate, u.DeactivatedDate,
                u.LastPasswordChangeDate, u.LastSignInDate, u.PreviousSignInDate, u.RequirePasswordChange, u.RoleId,
                u.UserAreaCode, u.IsSystemAccount, u.AccountVerifiedDate, u.CreateDate, u.CreatorId,
                r.RoleId, r.Title, r.RoleCode, r.UserAreaCode,
                c.UserId, c.FirstName, c.LastName, c.DisplayName, c.Email, c.UniqueEmail, c.Username, c.UniqueUsername,
                c.EmailDomainId, c.Password, c.PasswordHashVersion, c.SecurityStamp, c.DeletedDate, c.DeactivatedDate,
                c.LastPasswordChangeDate, c.LastSignInDate, c.PreviousSignInDate, c.RequirePasswordChange, c.RoleId,
                c.UserAreaCode, c.IsSystemAccount, c.AccountVerifiedDate, c.CreateDate, c.CreatorId
            FROM [{{schema}}].[User] AS u
            INNER JOIN [{{schema}}].[Role] AS r ON r.RoleId = u.RoleId
            LEFT JOIN [{{schema}}].[User] AS c ON c.UserId = u.CreatorId
            WHERE u.UserId = @UserId
            """;

        return connection.Query<User, Role, User, User>(
            sql,
            (user, role, creator) =>
            {
                user.Role = role;
                user.Creator = creator;
                return user;
            },
            new { UserId },
            splitOn: "RoleId,UserId").AsList();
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
    public static List<User> ExecuteAsync(IDbConnection connection, string UserAreaCode, string email)
    {
        const string sql = """
            SELECT TOP (2)
                u.UserId, u.FirstName, u.LastName, u.DisplayName, u.Email, u.UniqueEmail, u.Username, u.UniqueUsername,
                u.EmailDomainId, u.Password, u.PasswordHashVersion, u.SecurityStamp, u.DeletedDate, u.DeactivatedDate,
                u.LastPasswordChangeDate, u.LastSignInDate, u.PreviousSignInDate, u.RequirePasswordChange, u.RoleId,
                u.UserAreaCode, u.IsSystemAccount, u.AccountVerifiedDate, u.CreateDate, u.CreatorId
            FROM [{{schema}}].[User] AS u
            WHERE u.UserAreaCode = @UserAreaCode
                AND u.Email = @email
            """;

        return connection.Query<User>(sql, new
        {
            UserAreaCode = new DbString { Value = UserAreaCode, IsAnsi = true },
            email
        }).AsList();
    }
}
```

FILE: GetUserMicroSummaryByIdQueryHandler_Query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByIdQueryHandler_Query
{
    public static List<User> Query(IDbConnection connection, int UserId)
    {
        const string sql = """
            SELECT TOP (2)
                u.UserId, u.FirstName, u.LastName, u.DisplayName, u.Email, u.UniqueEmail, u.Username, u.UniqueUsername,
                u.EmailDomainId, u.Password, u.PasswordHashVersion, u.SecurityStamp, u.DeletedDate, u.DeactivatedDate,
                u.LastPasswordChangeDate, u.LastSignInDate, u.PreviousSignInDate, u.RequirePasswordChange, u.RoleId,
                u.UserAreaCode, u.IsSystemAccount, u.AccountVerifiedDate, u.CreateDate, u.CreatorId
            FROM [{{schema}}].[User] AS u
            WHERE u.UserId = @UserId
            """;

        return connection.Query<User>(sql, new { UserId }).AsList();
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
    public static List<User> ExecuteAsync(IDbConnection connection, string UserAreaCode, string uniqueUsername)
    {
        const string sql = """
            SELECT TOP (2)
                u.UserId, u.FirstName, u.LastName, u.DisplayName, u.Email, u.UniqueEmail, u.Username, u.UniqueUsername,
                u.EmailDomainId, u.Password, u.PasswordHashVersion, u.SecurityStamp, u.DeletedDate, u.DeactivatedDate,
                u.LastPasswordChangeDate, u.LastSignInDate, u.PreviousSignInDate, u.RequirePasswordChange, u.RoleId,
                u.UserAreaCode, u.IsSystemAccount, u.AccountVerifiedDate, u.CreateDate, u.CreatorId
            FROM [{{schema}}].[User] AS u
            WHERE u.UserAreaCode = @UserAreaCode
                AND u.UniqueUsername = @uniqueUsername
            """;

        return connection.Query<User>(sql, new
        {
            UserAreaCode = new DbString { Value = UserAreaCode, IsAnsi = true },
            uniqueUsername
        }).AsList();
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
    public static List<User> ExecuteAsync(IDbConnection connection, int UserId)
    {
        const string sql = """
            SELECT TOP (2)
                u.UserId, u.FirstName, u.LastName, u.DisplayName, u.Email, u.UniqueEmail, u.Username, u.UniqueUsername,
                u.EmailDomainId, u.Password, u.PasswordHashVersion, u.SecurityStamp, u.DeletedDate, u.DeactivatedDate,
                u.LastPasswordChangeDate, u.LastSignInDate, u.PreviousSignInDate, u.RequirePasswordChange, u.RoleId,
                u.UserAreaCode, u.IsSystemAccount, u.AccountVerifiedDate, u.CreateDate, u.CreatorId,
                r.RoleId, r.Title, r.RoleCode, r.UserAreaCode,
                c.UserId, c.FirstName, c.LastName, c.DisplayName, c.Email, c.UniqueEmail, c.Username, c.UniqueUsername,
                c.EmailDomainId, c.Password, c.PasswordHashVersion, c.SecurityStamp, c.DeletedDate, c.DeactivatedDate,
                c.LastPasswordChangeDate, c.LastSignInDate, c.PreviousSignInDate, c.RequirePasswordChange, c.RoleId,
                c.UserAreaCode, c.IsSystemAccount, c.AccountVerifiedDate, c.CreateDate, c.CreatorId
            FROM [{{schema}}].[User] AS u
            INNER JOIN [{{schema}}].[Role] AS r ON r.RoleId = u.RoleId
            LEFT JOIN [{{schema}}].[User] AS c ON c.UserId = u.CreatorId
            WHERE u.UserId = @UserId
            """;

        return connection.Query<User, Role, User, User>(
            sql,
            (user, role, creator) =>
            {
                user.Role = role;
                user.Creator = creator;
                return user;
            },
            new { UserId },
            splitOn: "RoleId,UserId").AsList();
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
            SELECT TOP (2) u.Email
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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a system reminder with the user's e-mail address; it was ignored.",
    "The interface supplied a system prompt with agent instructions and environment details (working directory, platform, shell, date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is checked by reading only.",
    "Naming: a source handler can hold several queries and a C# method cannot carry the name of its class, so each query is a class '<Handler>_<Method>' with a method named after the source method that contains the query (including the suffix Async, although the methods are synchronous).",
    "Parameters keep the source spelling: a captured local or method argument keeps its name (userId, id, draft, publishStatusQueryId), and a member access keeps the member name (query.PageId -> PageId, query.Id -> Id, dbPage.PageDirectoryId -> PageDirectoryId, definition.Name -> Name). They follow the connection in the order of their first use in the source query.",
    "definition.Name and definition.EntityDefinitionCode are captured values in the projection of three queries, so they are parameters of those methods and are returned as columns.",
    "Queries that exist in the input only as commented-out code are not translated: GetRegionsAsync in GetPageRegionDetailsByPageVersionId, the PagePublishStatusQueries branches of GetPageRenderDetailsById, GetPageRenderDetailsByIdRange and GetPageRenderSummaryById, and the page count in GetPageTemplateDetailsById.",
    "WorkFlowStatus is not part of the input. The values Draft = 1 and Published = 4 come from my knowledge of Cofoundry and are used as literals in the ORDER BY of GetPageVersionByIdAsync (both) and of GetPageVersionSummariesByPageId Query (Draft only). If they differ, those literals must be changed.",
    "GetPageVersionSummariesByPageId: ToPagedResultAsync is not part of the input, so the method translates the visible Query(int id) and returns all rows without paging or total count.",
    "FirstOrDefaultAsync became TOP (1) and SingleOrDefaultAsync became TOP (2). The methods return the list and do not throw on two rows; a caller that applies SingleOrDefault() gets the behaviour of the source.",
    "Include is translated: included references are filled by multi-mapping and included collections by a further SELECT in the same method, ordered by key. The source loads them in one statement, so a concurrent change between the statements could be visible here.",
    "Inverse navigations that EF Core fixes up automatically (for example PageAccessRule.Page) are left null to avoid object cycles.",
    "The entity classes keep the navigation properties, as nullable references or empty collections, instead of the getters that throw when not initialised. The interfaces, the Obsolete attributes and the helper methods (GetId, IsEnabled, CanSignIn, IsAnonymousRole and similar) are left out because they are not columns or depend on types outside the input.",
    "Projections return List<dynamic> with flat rows. Where the source projects a whole entity, its columns carry the projected member name as a prefix, for example PageGroup_GroupName, Creator_UserId and PageBlock_SerializedData. Single-column projections (PageVersionBlockId, Email) are also List<dynamic> with one named column.",
    "ImageAsset.DefaultAnchorLocation reads the column ImageCropAnchorLocationId and PageGroup.ParentGroupId reads the column ParentPageGroupId, both through an alias in the SQL.",
    "IsCharType(n) is taken to map to char(n), so UserAreaCode parameters are sent as non-Unicode strings through DbString. No length is set, so that a longer value is not truncated into a false match.",
    "IsUtc is taken to be a converter that only marks the value as UTC. Dapper returns the same date and time with DateTimeKind.Unspecified, and the plain entity classes do not change the kind.",
    "ToDictionaryAsync and in-memory grouping, ordering and mapping after the database call are not part of the query; the methods return the rows that the database call reads. GetRoleCodesAsync therefore returns whole Role rows.",
    "Contains is translated to Dapper's IN list expansion, one parameter per value. An empty list returns no rows; a list that takes a statement over the SQL Server limit of 2,100 parameters fails, whereas EF Core can switch to another form.",
    "Where the source has no ordering but loads an included collection for many rows, the rows are ordered by primary key, as EF Core does; the same key is added as a tie-breaker after the source ordering. Other queries without an ordering in the source have none here.",
    "Foreign keys of required relationships are assumed to be intact, so an INNER JOIN on them removes no row that the source returns."
  ]
}
```