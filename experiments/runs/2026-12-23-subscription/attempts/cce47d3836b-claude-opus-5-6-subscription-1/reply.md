FILE: EmailDomain.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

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
using System;
using System.Collections.Generic;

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
    /// Read from the column ImageCropAnchorLocationId, which the queries alias to this name.
    /// </summary>
    public int? DefaultAnchorLocation { get; set; }

    public string Title { get; set; } = string.Empty;
    public long FileSizeInBytes { get; set; }
    public DateTime FileUpdateDate { get; set; }
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
    public DateTime UpdateDate { get; set; }
    public int UpdaterId { get; set; }

    public User Creator { get; set; } = null!;
    public User Updater { get; set; } = null!;
    public ICollection<ImageAssetGroupItem> ImageAssetGroupItems { get; set; } = new List<ImageAssetGroupItem>();
    public ICollection<ImageAssetTag> ImageAssetTags { get; set; } = new List<ImageAssetTag>();
}
```

FILE: ImageAssetGroup.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

namespace Cofoundry.Domain.Data;

public class ImageAssetGroup
{
    public int ImageAssetGroupId { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public int? ParentImageAssetGroupId { get; set; }
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }

    public ImageAssetGroup? ParentImageAssetGroup { get; set; }
    public User Creator { get; set; } = null!;
    public ICollection<ImageAssetGroupItem> ImageAssetGroupItems { get; set; } = new List<ImageAssetGroupItem>();
    public ICollection<ImageAssetGroup> ChildImageAssetGroups { get; set; } = new List<ImageAssetGroup>();
}
```

FILE: ImageAssetGroupItem.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

public class ImageAssetGroupItem
{
    public int ImageAssetId { get; set; }
    public int ImageAssetGroupId { get; set; }
    public int Ordering { get; set; }
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }

    public ImageAsset ImageAsset { get; set; } = null!;
    public ImageAssetGroup ImageAssetGroup { get; set; } = null!;
    public User Creator { get; set; } = null!;
}
```

FILE: ImageAssetTag.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

public class ImageAssetTag
{
    public int ImageAssetId { get; set; }
    public int TagId { get; set; }
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }

    public ImageAsset ImageAsset { get; set; } = null!;
    public Tag Tag { get; set; } = null!;
    public User Creator { get; set; } = null!;
}
```

FILE: Locale.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace Cofoundry.Domain.Data;

public class Locale
{
    public int LocaleId { get; set; }
    public int? ParentLocaleId { get; set; }
    public string IETFLanguageTag { get; set; } = string.Empty;
    public string LocaleName { get; set; } = string.Empty;
    public bool IsActive { get; set; }

    public Locale? ParentLocale { get; set; }
    public ICollection<Locale> ChildLocales { get; set; } = new List<Locale>();
}
```

FILE: Page.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

namespace Cofoundry.Domain.Data;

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

    public PageDirectory PageDirectory { get; set; } = null!;
    public Locale? Locale { get; set; }
    public UserArea? UserAreaForSignInRedirect { get; set; }
    public User Creator { get; set; } = null!;
    public ICollection<PageGroupItem> PageGroupItems { get; set; } = new List<PageGroupItem>();
    public ICollection<PageTag> PageTags { get; set; } = new List<PageTag>();
    public ICollection<PageVersion> PageVersions { get; set; } = new List<PageVersion>();
    public ICollection<PagePublishStatusQuery> PagePublishStatusQueries { get; set; } = new List<PagePublishStatusQuery>();
    public ICollection<PageAccessRule> AccessRules { get; set; } = new List<PageAccessRule>();
}
```

FILE: PageAccessRule.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

public class PageAccessRule
{
    public int PageAccessRuleId { get; set; }
    public int PageId { get; set; }
    public string UserAreaCode { get; set; } = string.Empty;
    public int? RoleId { get; set; }
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }

    public Page Page { get; set; } = null!;
    public UserArea UserArea { get; set; } = null!;
    public Role? Role { get; set; }
    public User Creator { get; set; } = null!;
}
```

FILE: PageBlockType.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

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
using System;

namespace Cofoundry.Domain.Data;

public class PageBlockTypeTemplate
{
    public int PageBlockTypeTemplateId { get; set; }
    public int PageBlockTypeId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string FileName { get; set; } = string.Empty;
    public DateTime CreateDate { get; set; }

    public PageBlockType PageBlockType { get; set; } = null!;
}
```

FILE: PageDirectory.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

namespace Cofoundry.Domain.Data;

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

    public PageDirectory? ParentPageDirectory { get; set; }
    public UserArea? UserAreaForSignInRedirect { get; set; }
    public User Creator { get; set; } = null!;
    public PageDirectoryPath PageDirectoryPath { get; set; } = null!;
    public ICollection<Page> Pages { get; set; } = new List<Page>();
    public ICollection<PageDirectory> ChildPageDirectories { get; set; } = new List<PageDirectory>();
    public ICollection<PageDirectoryLocale> PageDirectoryLocales { get; set; } = new List<PageDirectoryLocale>();
    public ICollection<PageDirectoryAccessRule> AccessRules { get; set; } = new List<PageDirectoryAccessRule>();
    public ICollection<PageDirectoryClosure> AncestorPageDirectories { get; set; } = new List<PageDirectoryClosure>();
    public ICollection<PageDirectoryClosure> DescendantPageDirectories { get; set; } = new List<PageDirectoryClosure>();
}
```

FILE: PageDirectoryAccessRule.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

public class PageDirectoryAccessRule
{
    public int PageDirectoryAccessRuleId { get; set; }
    public int PageDirectoryId { get; set; }
    public string UserAreaCode { get; set; } = string.Empty;
    public int? RoleId { get; set; }
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }

    public PageDirectory PageDirectory { get; set; } = null!;
    public UserArea UserArea { get; set; } = null!;
    public Role? Role { get; set; }
    public User Creator { get; set; } = null!;
}
```

FILE: PageDirectoryClosure.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageDirectoryClosure
{
    public int AncestorPageDirectoryId { get; set; }
    public int DescendantPageDirectoryId { get; set; }
    public int Distance { get; set; }

    public PageDirectory AncestorPageDirectory { get; set; } = null!;
    public PageDirectory DescendantPageDirectory { get; set; } = null!;
}
```

FILE: PageDirectoryLocale.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

public class PageDirectoryLocale
{
    public int PageDirectoryLocaleId { get; set; }
    public int PageDirectoryId { get; set; }
    public int LocaleId { get; set; }
    public string UrlPath { get; set; } = string.Empty;
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }

    public PageDirectory PageDirectory { get; set; } = null!;
    public Locale Locale { get; set; } = null!;
    public User Creator { get; set; } = null!;
}
```

FILE: PageDirectoryPath.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageDirectoryPath
{
    public int PageDirectoryId { get; set; }
    public int Depth { get; set; }
    public string FullUrlPath { get; set; } = string.Empty;

    public PageDirectory PageDirectory { get; set; } = null!;
}
```

FILE: PageGroup.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

namespace Cofoundry.Domain.Data;

public class PageGroup
{
    public int PageGroupId { get; set; }
    public string GroupName { get; set; } = string.Empty;

    /// <summary>
    /// Read from the column ParentPageGroupId, which the queries alias to this name.
    /// </summary>
    public int? ParentGroupId { get; set; }

    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }

    public PageGroup? ParentPageGroup { get; set; }
    public User Creator { get; set; } = null!;
    public ICollection<PageGroupItem> PageGroupItems { get; set; } = new List<PageGroupItem>();
    public ICollection<PageGroup> ChildPageGroups { get; set; } = new List<PageGroup>();
}
```

FILE: PageGroupItem.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

public class PageGroupItem
{
    public int PageId { get; set; }
    public int PageGroupId { get; set; }
    public int Ordering { get; set; }
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }

    public Page Page { get; set; } = null!;
    public PageGroup PageGroup { get; set; } = null!;
    public User Creator { get; set; } = null!;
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

    public Page Page { get; set; } = null!;
    public PageVersion PageVersion { get; set; } = null!;
}
```

FILE: PageTag.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

public class PageTag
{
    public int PageId { get; set; }
    public int TagId { get; set; }
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }

    public Page Page { get; set; } = null!;
    public Tag Tag { get; set; } = null!;
    public User Creator { get; set; } = null!;
}
```

FILE: PageTemplate.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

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
using System;
using System.Collections.Generic;

namespace Cofoundry.Domain.Data;

public class PageTemplateRegion
{
    public int PageTemplateRegionId { get; set; }
    public int PageTemplateId { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsCustomEntityRegion { get; set; }
    public DateTime CreateDate { get; set; }
    public DateTime UpdateDate { get; set; }

    public PageTemplate PageTemplate { get; set; } = null!;
    public ICollection<PageVersionBlock> PageVersionBlocks { get; set; } = new List<PageVersionBlock>();
}
```

FILE: PageVersion.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

namespace Cofoundry.Domain.Data;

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

    public Page Page { get; set; } = null!;
    public PageTemplate PageTemplate { get; set; } = null!;
    public ImageAsset? OpenGraphImageAsset { get; set; }
    public User Creator { get; set; } = null!;
    public ICollection<PagePublishStatusQuery> PagePublishStatusQueries { get; set; } = new List<PagePublishStatusQuery>();
    public ICollection<PageVersionBlock> PageVersionBlocks { get; set; } = new List<PageVersionBlock>();
}
```

FILE: PageVersionBlock.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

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

    public PageVersion PageVersion { get; set; } = null!;
    public PageTemplateRegion PageTemplateRegion { get; set; } = null!;
    public PageBlockType PageBlockType { get; set; } = null!;
    public PageBlockTypeTemplate? PageBlockTypeTemplate { get; set; }
    public User Creator { get; set; } = null!;
}
```

FILE: Permission.cs | CSharpEntity
```csharp
using System.Collections.Generic;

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
using System.Collections.Generic;

namespace Cofoundry.Domain.Data;

public class Role
{
    public int RoleId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? RoleCode { get; set; }
    public string UserAreaCode { get; set; } = string.Empty;

    public UserArea UserArea { get; set; } = null!;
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
    public int PermissionId { get; set; }

    public Role Role { get; set; } = null!;
    public Permission Permission { get; set; } = null!;
}
```

FILE: Tag.cs | CSharpEntity
```csharp
using System;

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
using System;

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

    public EmailDomain? EmailDomain { get; set; }
    public Role Role { get; set; } = null!;
    public UserArea UserArea { get; set; } = null!;
    public User? Creator { get; set; }
}
```

FILE: UserArea.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace Cofoundry.Domain.Data;

public class UserArea
{
    public string UserAreaCode { get; set; } = string.Empty;
    public string? Name { get; set; }

    public ICollection<User> Users { get; set; } = new List<User>();
    public ICollection<PageAccessRule> PageAccessRules { get; set; } = new List<PageAccessRule>();
    public ICollection<PageDirectoryAccessRule> PageDirectoryAccessRules { get; set; } = new List<PageDirectoryAccessRule>();
}
```

FILE: AuthenticateUserCredentialsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class AuthenticateUserCredentialsQuery
{
    public static List<User> AuthenticateUserCredentials(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        const string sql = @"
            SELECT TOP (1) u.*
            FROM {{schema}}.[User] AS u
            WHERE u.UserAreaCode = @userAreaCode
                AND u.IsSystemAccount = 0
                AND u.DeletedDate IS NULL
                AND u.DeactivatedDate IS NULL
                AND u.UniqueUsername = @uniqueUsername";

        return connection.Query<User>(
            sql,
            new
            {
                userAreaCode = new DbString { Value = userAreaCode, IsAnsi = true },
                uniqueUsername
            }).ToList();
    }
}
```

FILE: GetAllActiveLocalesQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllActiveLocalesQuery
{
    public static List<Locale> GetAllActiveLocales(IDbConnection connection)
    {
        const string sql = @"
            SELECT l.*
            FROM {{schema}}.Locale AS l
            WHERE l.IsActive = 1
            ORDER BY l.LocaleName";

        return connection.Query<Locale>(sql).ToList();
    }
}
```

FILE: GetAllPageBlockTypeSummariesQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageBlockTypeSummariesQuery
{
    public static List<PageBlockType> GetAllPageBlockTypeSummaries(IDbConnection connection)
    {
        const string sql = @"
            SELECT p.*, t.*
            FROM {{schema}}.PageBlockType AS p
            LEFT JOIN {{schema}}.PageBlockTypeTemplate AS t ON t.PageBlockTypeId = p.PageBlockTypeId
            WHERE p.IsArchived = 0
            ORDER BY p.Name, p.PageBlockTypeId, t.PageBlockTypeTemplateId";

        var results = new Dictionary<int, PageBlockType>();

        connection.Query<PageBlockType, PageBlockTypeTemplate, PageBlockType>(
            sql,
            (row, template) =>
            {
                if (!results.TryGetValue(row.PageBlockTypeId, out var blockType))
                {
                    blockType = row;
                    results.Add(row.PageBlockTypeId, blockType);
                }

                if (template is not null)
                {
                    blockType.PageBlockTemplates.Add(template);
                }

                return blockType;
            },
            splitOn: "PageBlockTypeTemplateId");

        return results.Values.ToList();
    }
}
```

FILE: GetAllPageDirectoryRoutesQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageDirectoryRoutesQuery
{
    public static List<PageDirectory> GetAllPageDirectoryRoutes(IDbConnection connection)
    {
        const string sql = @"
            SELECT d.*, r.*, l.*
            FROM {{schema}}.PageDirectory AS d
            LEFT JOIN {{schema}}.PageDirectoryAccessRule AS r ON r.PageDirectoryId = d.PageDirectoryId
            LEFT JOIN {{schema}}.PageDirectoryLocale AS l ON l.PageDirectoryId = d.PageDirectoryId
            ORDER BY d.PageDirectoryId, r.PageDirectoryAccessRuleId, l.PageDirectoryLocaleId";

        var results = new Dictionary<int, PageDirectory>();

        connection.Query<PageDirectory, PageDirectoryAccessRule, PageDirectoryLocale, PageDirectory>(
            sql,
            (row, rule, locale) =>
            {
                if (!results.TryGetValue(row.PageDirectoryId, out var directory))
                {
                    directory = row;
                    results.Add(row.PageDirectoryId, directory);
                }

                // The two collections multiply each other in the join, so each child is added once.
                if (rule is not null
                    && !directory.AccessRules.Any(r => r.PageDirectoryAccessRuleId == rule.PageDirectoryAccessRuleId))
                {
                    directory.AccessRules.Add(rule);
                }

                if (locale is not null
                    && !directory.PageDirectoryLocales.Any(l => l.PageDirectoryLocaleId == locale.PageDirectoryLocaleId))
                {
                    directory.PageDirectoryLocales.Add(locale);
                }

                return directory;
            },
            splitOn: "PageDirectoryAccessRuleId,PageDirectoryLocaleId");

        return results.Values.ToList();
    }
}
```

FILE: GetAllPageGroupMicroSummariesQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupMicroSummariesQuery
{
    public static List<dynamic> GetAllPageGroupMicroSummaries(IDbConnection connection)
    {
        const string sql = @"
            SELECT g.GroupName AS Name, g.PageGroupId AS PageGroupId, g.ParentPageGroupId AS ParentGroupId
            FROM {{schema}}.PageGroup AS g
            ORDER BY g.GroupName";

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetAllPageGroupSummariesQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupSummariesQuery
{
    public static List<dynamic> GetAllPageGroupSummaries(IDbConnection connection)
    {
        const string sql = @"
            SELECT g.*, g.ParentPageGroupId AS ParentGroupId,
                u.*,
                (SELECT COUNT(*) FROM {{schema}}.PageGroupItem AS i WHERE i.PageGroupId = g.PageGroupId) AS NumPages
            FROM {{schema}}.PageGroup AS g
            INNER JOIN {{schema}}.[User] AS u ON u.UserId = g.CreatorId
            ORDER BY g.GroupName";

        return connection.Query<PageGroup, User, int, dynamic>(
            sql,
            (pageGroup, creator, numPages) =>
            {
                dynamic row = new ExpandoObject();
                row.PageGroup = pageGroup;
                row.Creator = creator;
                row.NumPages = numPages;
                return row;
            },
            splitOn: "UserId,NumPages").ToList();
    }
}
```

FILE: GetAllPageTemplateMicroSummariesQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageTemplateMicroSummariesQuery
{
    public static List<PageTemplate> GetAllPageTemplateMicroSummaries(IDbConnection connection)
    {
        const string sql = @"
            SELECT p.*
            FROM {{schema}}.PageTemplate AS p
            WHERE p.IsArchived = 0
            ORDER BY p.FileName";

        return connection.Query<PageTemplate>(sql).ToList();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdQuery
{
    public static List<Page> GetPageAccessRuleSetDetailsByPageId(IDbConnection connection, int pageId)
    {
        const string sql = @"
            SELECT p.*, r.*
            FROM {{schema}}.Page AS p
            LEFT JOIN {{schema}}.PageAccessRule AS r ON r.PageId = p.PageId
            WHERE p.PageId = @pageId
            ORDER BY p.PageId, r.PageAccessRuleId";

        var results = new Dictionary<int, Page>();

        connection.Query<Page, PageAccessRule, Page>(
            sql,
            (row, rule) =>
            {
                if (!results.TryGetValue(row.PageId, out var page))
                {
                    page = row;
                    results.Add(row.PageId, page);
                }

                if (rule is not null)
                {
                    page.AccessRules.Add(rule);
                }

                return page;
            },
            new { pageId },
            splitOn: "PageAccessRuleId");

        return results.Values.ToList();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdInheritedRulesQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdInheritedRulesQuery
{
    public static List<PageDirectoryClosure> GetPageAccessRuleSetDetailsByPageIdInheritedRules(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = @"
            SELECT d.*, a.*, pp.*, r.*
            FROM {{schema}}.PageDirectoryClosure AS d
            INNER JOIN {{schema}}.PageDirectory AS a ON a.PageDirectoryId = d.AncestorPageDirectoryId
            LEFT JOIN {{schema}}.PageDirectoryPath AS pp ON pp.PageDirectoryId = a.PageDirectoryId
            LEFT JOIN {{schema}}.PageDirectoryAccessRule AS r ON r.PageDirectoryId = a.PageDirectoryId
            WHERE d.DescendantPageDirectoryId = @pageDirectoryId
                AND EXISTS (
                    SELECT 1
                    FROM {{schema}}.PageDirectoryAccessRule AS e
                    WHERE e.PageDirectoryId = d.AncestorPageDirectoryId)
            ORDER BY d.Distance DESC, d.AncestorPageDirectoryId, r.PageDirectoryAccessRuleId";

        // The descendant is fixed by the filter, so the ancestor id identifies a row.
        var results = new Dictionary<int, PageDirectoryClosure>();

        connection.Query<PageDirectoryClosure, PageDirectory, PageDirectoryPath, PageDirectoryAccessRule, PageDirectoryClosure>(
            sql,
            (row, ancestor, path, rule) =>
            {
                if (!results.TryGetValue(row.AncestorPageDirectoryId, out var closure))
                {
                    closure = row;
                    closure.AncestorPageDirectory = ancestor;
                    closure.AncestorPageDirectory.PageDirectoryPath = path;
                    results.Add(row.AncestorPageDirectoryId, closure);
                }

                if (rule is not null)
                {
                    closure.AncestorPageDirectory.AccessRules.Add(rule);
                }

                return closure;
            },
            new { pageDirectoryId },
            splitOn: "PageDirectoryId,PageDirectoryId,PageDirectoryAccessRuleId");

        return results.Values.ToList();
    }
}
```

FILE: GetPageDetailsByIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDetailsByIdQuery
{
    public static List<PageVersion> GetPageDetailsById(IDbConnection connection, int id)
    {
        // WorkFlowStatus: 1 = Draft, 4 = Published.
        const string sql = @"
            SELECT v.*, vc.*, t.*, p.*, pc.*, pt.*, tg.*,
                o.*, o.ImageCropAnchorLocationId AS DefaultAnchorLocation,
                oc.*
            FROM (
                SELECT TOP (1) v0.*
                FROM {{schema}}.PageVersion AS v0
                INNER JOIN {{schema}}.PageTemplate AS t0 ON t0.PageTemplateId = v0.PageTemplateId
                WHERE t0.IsArchived = 0 AND v0.PageId = @id
                ORDER BY
                    CASE WHEN v0.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
                    CASE WHEN v0.WorkFlowStatusId = 4 THEN 1 ELSE 0 END DESC,
                    v0.CreateDate DESC
            ) AS v
            INNER JOIN {{schema}}.[User] AS vc ON vc.UserId = v.CreatorId
            INNER JOIN {{schema}}.PageTemplate AS t ON t.PageTemplateId = v.PageTemplateId
            INNER JOIN {{schema}}.Page AS p ON p.PageId = v.PageId
            INNER JOIN {{schema}}.[User] AS pc ON pc.UserId = p.CreatorId
            LEFT JOIN {{schema}}.PageTag AS pt ON pt.PageId = p.PageId
            LEFT JOIN {{schema}}.Tag AS tg ON tg.TagId = pt.TagId
            LEFT JOIN {{schema}}.ImageAsset AS o ON o.ImageAssetId = v.OpenGraphImageId
            LEFT JOIN {{schema}}.[User] AS oc ON oc.UserId = o.CreatorId
            ORDER BY v.PageVersionId, pt.TagId";

        var types = new[]
        {
            typeof(PageVersion),
            typeof(User),
            typeof(PageTemplate),
            typeof(Page),
            typeof(User),
            typeof(PageTag),
            typeof(Tag),
            typeof(ImageAsset),
            typeof(User)
        };

        var results = new Dictionary<int, PageVersion>();

        connection.Query<PageVersion>(
            sql,
            types,
            parts =>
            {
                var row = (PageVersion)parts[0];

                if (!results.TryGetValue(row.PageVersionId, out var version))
                {
                    version = row;
                    version.Creator = (User)parts[1];
                    version.PageTemplate = (PageTemplate)parts[2];
                    version.Page = (Page)parts[3];
                    version.Page.Creator = (User)parts[4];

                    if (parts[7] is ImageAsset image)
                    {
                        image.Creator = (User)parts[8];
                        version.OpenGraphImageAsset = image;
                    }

                    results.Add(row.PageVersionId, version);
                }

                if (parts[5] is PageTag pageTag)
                {
                    pageTag.Tag = (Tag)parts[6];
                    version.Page.PageTags.Add(pageTag);
                }

                return version;
            },
            new { id },
            splitOn: "UserId,PageTemplateId,PageId,UserId,PageId,TagId,ImageAssetId,UserId");

        return results.Values.ToList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQuery
{
    public static List<PageDirectory> GetPageDirectoryAccessDetailsByPageDirectoryId(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = @"
            SELECT d.*, r.*
            FROM {{schema}}.PageDirectory AS d
            LEFT JOIN {{schema}}.PageDirectoryAccessRule AS r ON r.PageDirectoryId = d.PageDirectoryId
            WHERE d.PageDirectoryId = @pageDirectoryId
            ORDER BY d.PageDirectoryId, r.PageDirectoryAccessRuleId";

        var results = new Dictionary<int, PageDirectory>();

        connection.Query<PageDirectory, PageDirectoryAccessRule, PageDirectory>(
            sql,
            (row, rule) =>
            {
                if (!results.TryGetValue(row.PageDirectoryId, out var directory))
                {
                    directory = row;
                    results.Add(row.PageDirectoryId, directory);
                }

                if (rule is not null)
                {
                    directory.AccessRules.Add(rule);
                }

                return directory;
            },
            new { pageDirectoryId },
            splitOn: "PageDirectoryAccessRuleId");

        return results.Values.ToList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdInheritedRulesQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdInheritedRulesQuery
{
    public static List<PageDirectoryClosure> GetPageDirectoryAccessDetailsByPageDirectoryIdInheritedRules(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = @"
            SELECT d.*, a.*, pp.*, r.*
            FROM {{schema}}.PageDirectoryClosure AS d
            INNER JOIN {{schema}}.PageDirectory AS a ON a.PageDirectoryId = d.AncestorPageDirectoryId
            LEFT JOIN {{schema}}.PageDirectoryPath AS pp ON pp.PageDirectoryId = a.PageDirectoryId
            LEFT JOIN {{schema}}.PageDirectoryAccessRule AS r ON r.PageDirectoryId = a.PageDirectoryId
            WHERE d.DescendantPageDirectoryId = @pageDirectoryId
                AND d.AncestorPageDirectoryId <> d.DescendantPageDirectoryId
                AND EXISTS (
                    SELECT 1
                    FROM {{schema}}.PageDirectoryAccessRule AS e
                    WHERE e.PageDirectoryId = d.AncestorPageDirectoryId)
            ORDER BY d.Distance DESC, d.AncestorPageDirectoryId, r.PageDirectoryAccessRuleId";

        // The descendant is fixed by the filter, so the ancestor id identifies a row.
        var results = new Dictionary<int, PageDirectoryClosure>();

        connection.Query<PageDirectoryClosure, PageDirectory, PageDirectoryPath, PageDirectoryAccessRule, PageDirectoryClosure>(
            sql,
            (row, ancestor, path, rule) =>
            {
                if (!results.TryGetValue(row.AncestorPageDirectoryId, out var closure))
                {
                    closure = row;
                    closure.AncestorPageDirectory = ancestor;
                    closure.AncestorPageDirectory.PageDirectoryPath = path;
                    results.Add(row.AncestorPageDirectoryId, closure);
                }

                if (rule is not null)
                {
                    closure.AncestorPageDirectory.AccessRules.Add(rule);
                }

                return closure;
            },
            new { pageDirectoryId },
            splitOn: "PageDirectoryId,PageDirectoryId,PageDirectoryAccessRuleId");

        return results.Values.ToList();
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryEntityMicroSummariesByIdRangeQuery
{
    public static List<dynamic> GetPageDirectoryEntityMicroSummariesByIdRange(
        IDbConnection connection,
        IEnumerable<int> pageDirectoryIds,
        string entityDefinitionName = "Page Directory",
        string entityDefinitionCode = "COFDIR")
    {
        const string sql = @"
            SELECT d.PageDirectoryId AS RootEntityId,
                COALESCE(d.Name, d.UrlPath) AS RootEntityTitle,
                @entityDefinitionName AS EntityDefinitionName,
                @entityDefinitionCode AS EntityDefinitionCode
            FROM {{schema}}.PageDirectory AS d
            WHERE d.PageDirectoryId IN @pageDirectoryIds";

        return connection.Query(sql, new { pageDirectoryIds, entityDefinitionName, entityDefinitionCode }).ToList();
    }
}
```

FILE: GetPageDirectoryTreeQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryTreeQuery
{
    public static List<dynamic> GetPageDirectoryTree(IDbConnection connection)
    {
        const string sql = @"
            SELECT d.*,
                u.*,
                (SELECT COUNT(*) FROM {{schema}}.Page AS p WHERE p.PageDirectoryId = d.PageDirectoryId) AS NumPages
            FROM {{schema}}.PageDirectory AS d
            INNER JOIN {{schema}}.[User] AS u ON u.UserId = d.CreatorId";

        return connection.Query<PageDirectory, User, int, dynamic>(
            sql,
            (pageDirectory, creator, numPages) =>
            {
                pageDirectory.Creator = creator;

                dynamic row = new ExpandoObject();
                row.Creator = creator;
                row.PageDirectory = pageDirectory;
                row.NumPages = numPages;
                return row;
            },
            splitOn: "UserId,NumPages").ToList();
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRegionDetailsByPageVersionIdQuery
{
    public static List<PageVersionBlock> GetPageRegionDetailsByPageVersionId(IDbConnection connection, int pageVersionId)
    {
        const string sql = @"
            SELECT b.*
            FROM {{schema}}.PageVersionBlock AS b
            INNER JOIN {{schema}}.PageBlockType AS bt ON bt.PageBlockTypeId = b.PageBlockTypeId
            WHERE bt.IsArchived = 0 AND b.PageVersionId = @pageVersionId";

        return connection.Query<PageVersionBlock>(sql, new { pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdQuery
{
    public static List<PageVersion> GetPageRenderDetailsById(IDbConnection connection, int pageId, int pageVersionId)
    {
        // PageVersionId is the primary key, so at most one page version matches.
        const string sql = @"
            SELECT v.*, p.*,
                o.*, o.ImageCropAnchorLocationId AS DefaultAnchorLocation,
                t.*, r.*
            FROM {{schema}}.PageVersion AS v
            INNER JOIN {{schema}}.PageTemplate AS t ON t.PageTemplateId = v.PageTemplateId
            INNER JOIN {{schema}}.Page AS p ON p.PageId = v.PageId
            LEFT JOIN {{schema}}.ImageAsset AS o ON o.ImageAssetId = v.OpenGraphImageId
            LEFT JOIN {{schema}}.PageTemplateRegion AS r ON r.PageTemplateId = t.PageTemplateId
            WHERE t.IsArchived = 0 AND v.PageId = @pageId AND v.PageVersionId = @pageVersionId
            ORDER BY v.PageVersionId, r.PageTemplateRegionId";

        var results = new Dictionary<int, PageVersion>();

        connection.Query<PageVersion, Page, ImageAsset, PageTemplate, PageTemplateRegion, PageVersion>(
            sql,
            (row, page, image, template, region) =>
            {
                if (!results.TryGetValue(row.PageVersionId, out var version))
                {
                    version = row;
                    version.Page = page;
                    version.OpenGraphImageAsset = image;
                    version.PageTemplate = template;
                    results.Add(row.PageVersionId, version);
                }

                if (region is not null)
                {
                    version.PageTemplate.PageTemplateRegions.Add(region);
                }

                return version;
            },
            new { pageId, pageVersionId },
            splitOn: "PageId,ImageAssetId,PageTemplateId,PageTemplateRegionId");

        return results.Values.ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdPageBlocksQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdPageBlocksQuery
{
    public static List<PageVersionBlock> GetPageRenderDetailsByIdPageBlocks(IDbConnection connection, int pageVersionId)
    {
        const string sql = @"
            SELECT b.*
            FROM {{schema}}.PageVersionBlock AS b
            INNER JOIN {{schema}}.PageBlockType AS bt ON bt.PageBlockTypeId = b.PageBlockTypeId
            WHERE bt.IsArchived = 0 AND b.PageVersionId = @pageVersionId";

        return connection.Query<PageVersionBlock>(sql, new { pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdRangeQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdRangeQuery
{
    public static List<PageVersionBlock> GetPageRenderDetailsByIdRange(IDbConnection connection, IEnumerable<int> versionIds)
    {
        const string sql = @"
            SELECT b.*
            FROM {{schema}}.PageVersionBlock AS b
            INNER JOIN {{schema}}.PageBlockType AS bt ON bt.PageBlockTypeId = b.PageBlockTypeId
            WHERE bt.IsArchived = 0 AND b.PageVersionId IN @versionIds";

        return connection.Query<PageVersionBlock>(sql, new { versionIds }).ToList();
    }
}
```

FILE: GetPageRenderSummaryByIdQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderSummaryByIdQuery
{
    public static List<PageVersion> GetPageRenderSummaryById(IDbConnection connection, int pageId, int pageVersionId)
    {
        const string sql = @"
            SELECT TOP (1) v.*,
                o.*, o.ImageCropAnchorLocationId AS DefaultAnchorLocation
            FROM {{schema}}.PageVersion AS v
            INNER JOIN {{schema}}.PageTemplate AS t ON t.PageTemplateId = v.PageTemplateId
            LEFT JOIN {{schema}}.ImageAsset AS o ON o.ImageAssetId = v.OpenGraphImageId
            WHERE t.IsArchived = 0 AND v.PageId = @pageId AND v.PageVersionId = @pageVersionId";

        return connection.Query<PageVersion, ImageAsset, PageVersion>(
            sql,
            (version, image) =>
            {
                version.OpenGraphImageAsset = image;
                return version;
            },
            new { pageId, pageVersionId },
            splitOn: "ImageAssetId").ToList();
    }
}
```

FILE: GetPageRouteLookupPagesQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupPagesQuery
{
    public static List<Page> GetPageRouteLookupPages(IDbConnection connection)
    {
        const string sql = @"
            SELECT p.*, r.*
            FROM {{schema}}.Page AS p
            LEFT JOIN {{schema}}.PageAccessRule AS r ON r.PageId = p.PageId
            ORDER BY p.PageId, r.PageAccessRuleId";

        var results = new Dictionary<int, Page>();

        connection.Query<Page, PageAccessRule, Page>(
            sql,
            (row, rule) =>
            {
                if (!results.TryGetValue(row.PageId, out var page))
                {
                    page = row;
                    results.Add(row.PageId, page);
                }

                if (rule is not null)
                {
                    page.AccessRules.Add(rule);
                }

                return page;
            },
            splitOn: "PageAccessRuleId");

        return results.Values.ToList();
    }
}
```

FILE: GetPageRouteLookupPageVersionsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupPageVersionsQuery
{
    public static List<dynamic> GetPageRouteLookupPageVersions(IDbConnection connection)
    {
        const string sql = @"
            SELECT v.PageId AS PageId,
                v.PageVersionId AS PageVersionId,
                v.Title AS Title,
                v.WorkFlowStatusId AS WorkFlowStatusId,
                v.CreateDate AS CreateDate,
                v.ExcludeFromSitemap AS ExcludeFromSitemap,
                v.PageTemplateId AS PageTemplateId
            FROM {{schema}}.PageVersion AS v
            INNER JOIN {{schema}}.PageTemplate AS t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0";

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetPageRouteLookupPageTemplatesQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupPageTemplatesQuery
{
    public static List<dynamic> GetPageRouteLookupPageTemplates(IDbConnection connection)
    {
        const string sql = @"
            SELECT t.PageTemplateId AS PageTemplateId,
                CAST(CASE WHEN EXISTS (
                    SELECT 1
                    FROM {{schema}}.PageTemplateRegion AS r
                    WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = 0
                ) THEN 1 ELSE 0 END AS bit) AS HasPageRegions,
                CAST(CASE WHEN EXISTS (
                    SELECT 1
                    FROM {{schema}}.PageTemplateRegion AS r
                    WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = 1
                ) THEN 1 ELSE 0 END AS bit) AS HasCustomEntityRegions
            FROM {{schema}}.PageTemplate AS t
            WHERE t.IsArchived = 0";

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetPageRouteLookupAccessRulesQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupAccessRulesQuery
{
    public static List<PageAccessRule> GetPageRouteLookupAccessRules(IDbConnection connection)
    {
        const string sql = @"
            SELECT r.*
            FROM {{schema}}.PageAccessRule AS r
            ORDER BY r.UserAreaCode, r.RoleId";

        return connection.Query<PageAccessRule>(sql).ToList();
    }
}
```

FILE: GetPageSummariesByIdRangeQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageSummariesByIdRangeQuery
{
    // publishStatusQueryId defaults to PublishStatusQuery.Latest, the value the source always uses.
    public static List<Page> GetPageSummariesByIdRange(
        IDbConnection connection,
        IEnumerable<int> pageIds,
        short publishStatusQueryId = 1)
    {
        const string sql = @"
            SELECT p.*, u.*
            FROM {{schema}}.PagePublishStatusQuery AS q
            INNER JOIN {{schema}}.PageVersion AS v ON v.PageVersionId = q.PageVersionId
            INNER JOIN {{schema}}.PageTemplate AS t ON t.PageTemplateId = v.PageTemplateId
            INNER JOIN {{schema}}.Page AS p ON p.PageId = q.PageId
            INNER JOIN {{schema}}.[User] AS u ON u.UserId = p.CreatorId
            WHERE q.PublishStatusQueryId = @publishStatusQueryId
                AND t.IsArchived = 0
                AND q.PageId IN @pageIds";

        return connection.Query<Page, User, Page>(
            sql,
            (page, creator) =>
            {
                page.Creator = creator;
                return page;
            },
            new { pageIds, publishStatusQueryId },
            splitOn: "UserId").ToList();
    }
}
```

FILE: GetPageTemplateDetailsByIdQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplateDetailsByIdQuery
{
    public static List<PageTemplate> GetPageTemplateDetailsById(IDbConnection connection, int pageTemplateId)
    {
        const string sql = @"
            SELECT t.*, r.*
            FROM {{schema}}.PageTemplate AS t
            LEFT JOIN {{schema}}.PageTemplateRegion AS r ON r.PageTemplateId = t.PageTemplateId
            WHERE t.PageTemplateId = @pageTemplateId
            ORDER BY t.PageTemplateId, r.PageTemplateRegionId";

        var results = new Dictionary<int, PageTemplate>();

        connection.Query<PageTemplate, PageTemplateRegion, PageTemplate>(
            sql,
            (row, region) =>
            {
                if (!results.TryGetValue(row.PageTemplateId, out var template))
                {
                    template = row;
                    results.Add(row.PageTemplateId, template);
                }

                if (region is not null)
                {
                    template.PageTemplateRegions.Add(region);
                }

                return template;
            },
            new { pageTemplateId },
            splitOn: "PageTemplateRegionId");

        return results.Values.ToList();
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockEntityMicroSummariesByIdRangeQuery
{
    public static List<dynamic> GetPageVersionBlockEntityMicroSummariesByIdRange(
        IDbConnection connection,
        IEnumerable<int> pageVersionBlockIds,
        string entityDefinitionCode = "COFPGE",
        string entityDefinitionName = "Page")
    {
        const string sql = @"
            SELECT b.PageVersionBlockId AS ChildEntityId,
                v.PageId AS RootEntityId,
                v.Title AS RootEntityTitle,
                @entityDefinitionCode AS EntityDefinitionCode,
                @entityDefinitionName AS EntityDefinitionName,
                CAST(CASE WHEN NOT EXISTS (
                    SELECT 1
                    FROM {{schema}}.PagePublishStatusQuery AS q
                    WHERE q.PageVersionId = v.PageVersionId
                ) THEN 1 ELSE 0 END AS bit) AS IsPreviousVersion
            FROM {{schema}}.PageVersionBlock AS b
            INNER JOIN {{schema}}.PageBlockType AS bt ON bt.PageBlockTypeId = b.PageBlockTypeId
            INNER JOIN {{schema}}.PageVersion AS v ON v.PageVersionId = b.PageVersionId
            WHERE bt.IsArchived = 0 AND b.PageVersionBlockId IN @pageVersionBlockIds";

        return connection.Query(sql, new { pageVersionBlockIds, entityDefinitionCode, entityDefinitionName }).ToList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdQuery
{
    public static List<dynamic> GetPageVersionBlockRenderDetailsById(IDbConnection connection, int pageVersionBlockId)
    {
        const string sql = @"
            SELECT b.*, bt.FileName AS BlockTypeFileName
            FROM {{schema}}.PageVersionBlock AS b
            INNER JOIN {{schema}}.PageBlockType AS bt ON bt.PageBlockTypeId = b.PageBlockTypeId
            WHERE bt.IsArchived = 0 AND b.PageVersionBlockId = @pageVersionBlockId";

        return connection.Query<PageVersionBlock, string, dynamic>(
            sql,
            (pageBlock, blockTypeFileName) =>
            {
                dynamic row = new ExpandoObject();
                row.PageBlock = pageBlock;
                row.BlockTypeFileName = blockTypeFileName;
                return row;
            },
            new { pageVersionBlockId },
            splitOn: "BlockTypeFileName").ToList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdOrderedBlockIdsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdOrderedBlockIdsQuery
{
    public static List<dynamic> GetPageVersionBlockRenderDetailsByIdOrderedBlockIds(
        IDbConnection connection,
        int pageVersionId,
        int pageTemplateRegionId)
    {
        const string sql = @"
            SELECT b.PageVersionBlockId AS PageVersionBlockId
            FROM {{schema}}.PageVersionBlock AS b
            INNER JOIN {{schema}}.PageBlockType AS bt ON bt.PageBlockTypeId = b.PageBlockTypeId
            WHERE bt.IsArchived = 0
                AND b.PageVersionId = @pageVersionId
                AND b.PageTemplateRegionId = @pageTemplateRegionId
            ORDER BY b.Ordering";

        return connection.Query(sql, new { pageVersionId, pageTemplateRegionId }).ToList();
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionEntityMicroSummariesByIdRangeQuery
{
    public static List<dynamic> GetPageVersionEntityMicroSummariesByIdRange(
        IDbConnection connection,
        IEnumerable<int> pageVersionIds,
        string entityDefinitionCode = "COFPGE",
        string entityDefinitionName = "Page")
    {
        const string sql = @"
            SELECT v.PageVersionId AS ChildEntityId,
                v.PageId AS RootEntityId,
                v.Title AS RootEntityTitle,
                @entityDefinitionCode AS EntityDefinitionCode,
                @entityDefinitionName AS EntityDefinitionName,
                CAST(CASE WHEN NOT EXISTS (
                    SELECT 1
                    FROM {{schema}}.PagePublishStatusQuery AS q
                    WHERE q.PageVersionId = v.PageVersionId
                ) THEN 1 ELSE 0 END AS bit) AS IsPreviousVersion
            FROM {{schema}}.PageVersion AS v
            WHERE v.PageVersionId IN @pageVersionIds";

        return connection.Query(sql, new { pageVersionIds, entityDefinitionCode, entityDefinitionName }).ToList();
    }
}
```

FILE: GetPageVersionSummariesByPageIdQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionSummariesByPageIdQuery
{
    public static List<PageVersion> GetPageVersionSummariesByPageId(IDbConnection connection, int id)
    {
        // WorkFlowStatus: 1 = Draft.
        const string sql = @"
            SELECT v.*, u.*, t.*,
                o.*, o.ImageCropAnchorLocationId AS DefaultAnchorLocation
            FROM {{schema}}.PageVersion AS v
            INNER JOIN {{schema}}.PageTemplate AS t ON t.PageTemplateId = v.PageTemplateId
            INNER JOIN {{schema}}.[User] AS u ON u.UserId = v.CreatorId
            LEFT JOIN {{schema}}.ImageAsset AS o ON o.ImageAssetId = v.OpenGraphImageId
            WHERE t.IsArchived = 0 AND v.PageId = @id
            ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, v.CreateDate DESC";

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
            splitOn: "UserId,PageTemplateId,ImageAssetId").ToList();
    }
}
```

FILE: GetRoleDetailsByRoleCodeQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetRoleDetailsByRoleCodeQuery
{
    public static List<Role> GetRoleDetailsByRoleCode(IDbConnection connection)
    {
        const string sql = @"
            SELECT r.*
            FROM {{schema}}.Role AS r
            WHERE r.RoleCode IS NOT NULL";

        return connection.Query<Role>(sql).ToList();
    }
}
```

FILE: GetUpdateCurrentUserCommandByIdQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdateCurrentUserCommandByIdQuery
{
    public static List<dynamic> GetUpdateCurrentUserCommandById(IDbConnection connection, int userId)
    {
        const string sql = @"
            SELECT u.Email AS Email, u.FirstName AS FirstName, u.LastName AS LastName
            FROM {{schema}}.[User] AS u
            WHERE u.IsSystemAccount = 0
                AND u.DeletedDate IS NULL
                AND u.DeactivatedDate IS NULL
                AND u.UserId = @userId";

        return connection.Query(sql, new { userId }).ToList();
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageAccessRuleSetCommandByIdQuery
{
    public static List<Page> GetUpdatePageAccessRuleSetCommandById(IDbConnection connection, int id)
    {
        const string sql = @"
            SELECT p.*, r.*
            FROM {{schema}}.Page AS p
            LEFT JOIN {{schema}}.PageAccessRule AS r ON r.PageId = p.PageId
            WHERE p.PageId = @id
            ORDER BY p.PageId, r.PageAccessRuleId";

        var results = new Dictionary<int, Page>();

        connection.Query<Page, PageAccessRule, Page>(
            sql,
            (row, rule) =>
            {
                if (!results.TryGetValue(row.PageId, out var page))
                {
                    page = row;
                    results.Add(row.PageId, page);
                }

                if (rule is not null)
                {
                    page.AccessRules.Add(rule);
                }

                return page;
            },
            new { id },
            splitOn: "PageAccessRuleId");

        return results.Values.ToList();
    }
}
```

FILE: GetUpdatePageCommandByIdQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageCommandByIdQuery
{
    public static List<Page> GetUpdatePageCommandById(IDbConnection connection, int id)
    {
        const string sql = @"
            SELECT p.*, pt.*, tg.*
            FROM {{schema}}.Page AS p
            LEFT JOIN {{schema}}.PageTag AS pt ON pt.PageId = p.PageId
            LEFT JOIN {{schema}}.Tag AS tg ON tg.TagId = pt.TagId
            WHERE p.PageId = @id
            ORDER BY p.PageId, pt.TagId";

        var results = new Dictionary<int, Page>();

        connection.Query<Page, PageTag, Tag, Page>(
            sql,
            (row, pageTag, tag) =>
            {
                if (!results.TryGetValue(row.PageId, out var page))
                {
                    page = row;
                    results.Add(row.PageId, page);
                }

                if (pageTag is not null)
                {
                    pageTag.Tag = tag;
                    page.PageTags.Add(pageTag);
                }

                return page;
            },
            new { id },
            splitOn: "PageId,TagId");

        return results.Values.ToList();
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery
{
    public static List<PageDirectory> GetUpdatePageDirectoryAccessRuleSetCommandById(IDbConnection connection, int id)
    {
        const string sql = @"
            SELECT d.*, r.*
            FROM {{schema}}.PageDirectory AS d
            LEFT JOIN {{schema}}.PageDirectoryAccessRule AS r ON r.PageDirectoryId = d.PageDirectoryId
            WHERE d.PageDirectoryId = @id
            ORDER BY d.PageDirectoryId, r.PageDirectoryAccessRuleId";

        var results = new Dictionary<int, PageDirectory>();

        connection.Query<PageDirectory, PageDirectoryAccessRule, PageDirectory>(
            sql,
            (row, rule) =>
            {
                if (!results.TryGetValue(row.PageDirectoryId, out var directory))
                {
                    directory = row;
                    results.Add(row.PageDirectoryId, directory);
                }

                if (rule is not null)
                {
                    directory.AccessRules.Add(rule);
                }

                return directory;
            },
            new { id },
            splitOn: "PageDirectoryAccessRuleId");

        return results.Values.ToList();
    }
}
```

FILE: GetUpdatePageDirectoryCommandByIdQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryCommandByIdQuery
{
    public static List<PageDirectory> GetUpdatePageDirectoryCommandById(IDbConnection connection, int id)
    {
        const string sql = @"
            SELECT d.*
            FROM {{schema}}.PageDirectory AS d
            WHERE d.PageDirectoryId = @id";

        return connection.Query<PageDirectory>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDraftVersionCommandByIdQuery
{
    // draft defaults to WorkFlowStatus.Draft, the value the source always uses.
    public static List<dynamic> GetUpdatePageDraftVersionCommandById(IDbConnection connection, int id, int draft = 1)
    {
        const string sql = @"
            SELECT TOP (2)
                v.MetaDescription AS MetaDescription,
                v.OpenGraphDescription AS OpenGraphDescription,
                v.OpenGraphImageId AS OpenGraphImageId,
                v.OpenGraphTitle AS OpenGraphTitle,
                v.PageId AS PageId,
                ~v.ExcludeFromSitemap AS ShowInSiteMap,
                v.Title AS Title
            FROM {{schema}}.PageVersion AS v
            INNER JOIN {{schema}}.PageTemplate AS t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0 AND v.PageId = @id AND v.WorkFlowStatusId = @draft";

        return connection.Query(sql, new { id, draft }).ToList();
    }
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageVersionBlockCommandByIdQuery
{
    public static List<dynamic> GetUpdatePageVersionBlockCommandById(IDbConnection connection, int id)
    {
        const string sql = @"
            SELECT b.*, bt.FileName AS BlockTypeFileName
            FROM {{schema}}.PageVersionBlock AS b
            INNER JOIN {{schema}}.PageBlockType AS bt ON bt.PageBlockTypeId = b.PageBlockTypeId
            WHERE b.PageVersionBlockId = @id";

        return connection.Query<PageVersionBlock, string, dynamic>(
            sql,
            (pageBlock, blockTypeFileName) =>
            {
                dynamic row = new ExpandoObject();
                row.PageBlock = pageBlock;
                row.BlockTypeFileName = blockTypeFileName;
                return row;
            },
            new { id },
            splitOn: "BlockTypeFileName").ToList();
    }
}
```

FILE: GetUpdateUserCommandByIdQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdateUserCommandByIdQuery
{
    public static List<User> GetUpdateUserCommandById(IDbConnection connection, int id)
    {
        const string sql = @"
            SELECT u.*
            FROM {{schema}}.[User] AS u
            WHERE u.DeletedDate IS NULL AND u.IsSystemAccount = 0 AND u.UserId = @id";

        return connection.Query<User>(sql, new { id }).ToList();
    }
}
```

FILE: GetUserDetailsByIdQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserDetailsByIdQuery
{
    public static List<User> GetUserDetailsById(IDbConnection connection, int userId)
    {
        const string sql = @"
            SELECT u.*, c.*, r.*
            FROM {{schema}}.[User] AS u
            LEFT JOIN {{schema}}.[User] AS c ON c.UserId = u.CreatorId
            INNER JOIN {{schema}}.Role AS r ON r.RoleId = u.RoleId
            WHERE u.UserId = @userId";

        return connection.Query<User, User, Role, User>(
            sql,
            (user, creator, role) =>
            {
                user.Creator = creator;
                user.Role = role;
                return user;
            },
            new { userId },
            splitOn: "UserId,RoleId").ToList();
    }
}
```

FILE: GetUserMicroSummaryByEmailQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByEmailQuery
{
    public static List<User> GetUserMicroSummaryByEmail(IDbConnection connection, string userAreaCode, string email)
    {
        const string sql = @"
            SELECT TOP (2) u.*
            FROM {{schema}}.[User] AS u
            WHERE u.UserAreaCode = @userAreaCode AND u.Email = @email";

        return connection.Query<User>(
            sql,
            new
            {
                userAreaCode = new DbString { Value = userAreaCode, IsAnsi = true },
                email
            }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByIdQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByIdQuery
{
    public static List<User> GetUserMicroSummaryById(IDbConnection connection, int userId)
    {
        const string sql = @"
            SELECT u.*
            FROM {{schema}}.[User] AS u
            WHERE u.UserId = @userId";

        return connection.Query<User>(sql, new { userId }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByUsernameQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByUsernameQuery
{
    public static List<User> GetUserMicroSummaryByUsername(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        const string sql = @"
            SELECT TOP (2) u.*
            FROM {{schema}}.[User] AS u
            WHERE u.UserAreaCode = @userAreaCode AND u.UniqueUsername = @uniqueUsername";

        return connection.Query<User>(
            sql,
            new
            {
                userAreaCode = new DbString { Value = userAreaCode, IsAnsi = true },
                uniqueUsername
            }).ToList();
    }
}
```

FILE: GetUserSummaryByIdQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserSummaryByIdQuery
{
    public static List<User> GetUserSummaryById(IDbConnection connection, int userId)
    {
        const string sql = @"
            SELECT u.*, r.*, c.*
            FROM {{schema}}.[User] AS u
            INNER JOIN {{schema}}.Role AS r ON r.RoleId = u.RoleId
            LEFT JOIN {{schema}}.[User] AS c ON c.UserId = u.CreatorId
            WHERE u.UserId = @userId";

        return connection.Query<User, Role, User, User>(
            sql,
            (user, role, creator) =>
            {
                user.Role = role;
                user.Creator = creator;
                return user;
            },
            new { userId },
            splitOn: "RoleId,UserId").ToList();
    }
}
```

FILE: ValidateUserAccountVerificationByEmailQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class ValidateUserAccountVerificationByEmailQuery
{
    public static List<dynamic> ValidateUserAccountVerificationByEmail(IDbConnection connection, int userId)
    {
        const string sql = @"
            SELECT u.Email AS Email
            FROM {{schema}}.[User] AS u
            WHERE u.UserId = @userId";

        return connection.Query(sql, new { userId }).ToList();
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
    "The interface supplied the user's email address; it was not used.",
    "The interface supplied environment details (working directory, operating system, shell, current date) and general agent instructions; they were not used for the translation."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation was checked by reading only.",
    "Only the database queries of the handlers are translated. Caching, permission checks, mappers, logging and commands are left out. The DbContext and the Map classes have no counterpart in Dapper; their table and column mappings are carried by the SQL.",
    "Naming: a handler XQueryHandler becomes the static class XQuery with the method X. Where a handler runs several queries, the further ones carry a suffix taken from the source method (InheritedRules, PageBlocks, OrderedBlockIds, Pages, PageVersions, PageTemplates, AccessRules). All query classes are in the namespace of the entities, Cofoundry.Domain.Data.",
    "Parameters are named after the variable or member the source query uses, in camelCase: query.PageId becomes pageId, query.Id becomes id, and the locals and method parameters id, versionIds, userId, pageVersionId and uniqueUsername keep their names.",
    "Queries that exist in the input only as commented-out code without live replacement are not translated: the regions query of GetPageRegionDetailsByPageVersionId, the publish-status branches of GetPageRenderDetailsById, GetPageRenderDetailsByIdRange and GetPageRenderSummaryById, and the page count of GetPageTemplateDetailsById. The class GetPageRegionDetailsByPageVersionIdQuery therefore holds the page version blocks query, and GetPageRenderDetailsByIdRangeQuery holds the page blocks query.",
    "Enum values that the input does not define are taken from knowledge of Cofoundry: WorkFlowStatus.Draft = 1, WorkFlowStatus.Published = 4, PublishStatusQuery.Latest = 1.",
    "The captured locals draft and publishStatusQueryId are optional trailing parameters whose defaults are those enum values.",
    "The captured values definition.Name and definition.EntityDefinitionCode are the optional trailing parameters entityDefinitionName and entityDefinitionCode. Their defaults are from knowledge of Cofoundry: 'Page Directory' / 'COFDIR' for directories and 'Page' / 'COFPGE' for pages.",
    "Entities keep the navigation properties of the input beside the column properties, and the queries fill those that the source includes. Inverse navigations, which EF Core would also set (for example PageAccessRule.Page), are not set, which avoids reference cycles. A navigation that was not loaded is null or empty instead of throwing NavigationPropertyNotInitializedException.",
    "The interfaces, helper methods, Obsolete attributes and most documentation comments of the entities are dropped, because the answer asks for plain classes and some of them depend on types that are not in the input.",
    "Three properties are nullable because their columns are nullable, although the input declares them non-nullable: PageDirectory.AccessRuleViolationActionId (int?), User.IsSystemAccount (bool?) and UserArea.Name (string?). For a NULL in such a column EF Core would throw, while the translation returns null.",
    "ImageAsset.DefaultAnchorLocation and PageGroup.ParentGroupId keep their input names; the SQL aliases the columns ImageCropAnchorLocationId and ParentPageGroupId to them.",
    "The IsUtc() helper is not in the input and is taken to mark dates as DateTimeKind.Utc. The translation returns the same date and time values with DateTimeKind.Unspecified.",
    "Every method returns a list. FirstOrDefault is written as TOP (1), except in GetPageRenderDetailsById, where the primary key filter already limits the result to one page version. SingleOrDefault is written as TOP (2) where the filter is not on a primary key. The translation does not throw when two rows match; the caller applies the single-row check.",
    "ToPagedResultAsync in GetPageVersionSummariesByPageId is not defined in the input, so the method returns all ordered rows without paging and without a total count.",
    "Projections that contain whole entities (GetAllPageGroupSummaries, GetPageDirectoryTree, GetPageVersionBlockRenderDetailsById, GetUpdatePageVersionBlockCommandById) return ExpandoObject rows with the member names of the source projection. All other projections return Dapper rows with those names as columns.",
    "Projections of a single column (the ordered block ids and the user email) are returned as List<dynamic> with the column named after the source property.",
    "GetRoleDetailsByRoleCode returns the Role rows from which the source builds its dictionary; ToDictionary and GroupBy steps after a query are left to the caller.",
    "userAreaCode is sent as a varchar parameter to match the char(3) column.",
    "Id lists use Dapper's IN expansion, so a call is limited by SQL Server's maximum of 2100 parameters.",
    "Where the source gives no order or a partial one, key columns were added to ORDER BY only in the queries that load a collection, to make the grouping of the joined rows deterministic."
  ]
}
```