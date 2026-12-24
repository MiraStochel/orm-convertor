FILE: EmailDomain.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class EmailDomain
{
    public string Name { get; set; } = string.Empty;

    public int EmailDomainId { get; set; }

    public byte[] NameHash { get; set; } = [];

    public DateTime CreateDate { get; set; }

    public List<User> Users { get; set; } = new List<User>();

}
```

FILE: ImageAssetGroupItem.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class ImageAssetGroupItem
{
    public int ImageAssetId { get; set; }

    public int ImageAssetGroupId { get; set; }

    public ImageAsset ImageAsset { get; set; }

    public ImageAssetGroup ImageAssetGroup { get; set; }

    public int Ordering { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }

    public User Creator { get; set; }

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

    public User Creator { get; set; }

    public List<ImageAssetGroupItem> ImageAssetGroupItems { get; set; } = new List<ImageAssetGroupItem>();

    public List<ImageAssetGroup> ChildImageAssetGroups { get; set; } = new List<ImageAssetGroup>();

}
```

FILE: ImageAsset.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class ImageAsset
{
    public string FileName { get; set; } = string.Empty;

    public string FileNameOnDisk { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string FileExtension { get; set; } = string.Empty;

    public string VerificationToken { get; set; } = string.Empty;

    public int? DefaultAnchorLocation { get; set; }

    public int ImageAssetId { get; set; }

    public int WidthInPixels { get; set; }

    public int HeightInPixels { get; set; }

    public long FileSizeInBytes { get; set; }

    public DateTime FileUpdateDate { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }

    public User Creator { get; set; }

    public DateTime UpdateDate { get; set; }

    public int UpdaterId { get; set; }

    public User Updater { get; set; }

    public List<ImageAssetGroupItem> ImageAssetGroupItems { get; set; } = new List<ImageAssetGroupItem>();

    public List<ImageAssetTag> ImageAssetTags { get; set; } = new List<ImageAssetTag>();

}
```

FILE: ImageAssetTag.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class ImageAssetTag
{
    public int ImageAssetId { get; set; }

    public int TagId { get; set; }

    public ImageAsset ImageAsset { get; set; }

    public Tag Tag { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }

    public User Creator { get; set; }

}
```

FILE: PageTemplate.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageTemplate
{
    public string FileName { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string FullPath { get; set; } = string.Empty;

    public string? CustomEntityDefinitionCode { get; set; }

    public string? CustomEntityModelType { get; set; }

    public int PageTemplateId { get; set; }

    public int PageTypeId { get; set; }

    public string? Description { get; set; }

    public bool IsArchived { get; set; }

    public DateTime CreateDate { get; set; }

    public DateTime UpdateDate { get; set; }

    public List<PageTemplateRegion> PageTemplateRegions { get; set; } = new List<PageTemplateRegion>();

    public List<PageVersion> PageVersions { get; set; } = new List<PageVersion>();

}
```

FILE: PageTemplateRegion.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageTemplateRegion
{
    public string Name { get; set; } = string.Empty;

    public int PageTemplateRegionId { get; set; }

    public int PageTemplateId { get; set; }

    public PageTemplate PageTemplate { get; set; }

    public bool IsCustomEntityRegion { get; set; }

    public DateTime CreateDate { get; set; }

    public DateTime UpdateDate { get; set; }

    public List<PageVersionBlock> PageVersionBlocks { get; set; } = new List<PageVersionBlock>();

}
```

FILE: Locale.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class Locale
{
    public int LocaleId { get; set; }

    public string IETFLanguageTag { get; set; } = string.Empty;

    public string LocaleName { get; set; } = string.Empty;

    public int? ParentLocaleId { get; set; }

    public Locale? ParentLocale { get; set; }

    public bool IsActive { get; set; }

    public List<Locale> ChildLocales { get; set; } = new List<Locale>();

}
```

FILE: Page.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class Page
{
    public string UrlPath { get; set; } = string.Empty;

    public string? CustomEntityDefinitionCode { get; set; }

    public string PublishStatusCode { get; set; } = string.Empty;

    public int PageId { get; set; }

    public int PageDirectoryId { get; set; }

    public PageDirectory PageDirectory { get; set; }

    public int? LocaleId { get; set; }

    public Locale? Locale { get; set; }

    public int PageTypeId { get; set; }

    public DateTime? PublishDate { get; set; }

    public DateTime? LastPublishDate { get; set; }

    public int AccessRuleViolationActionId { get; set; }

    public string? UserAreaCodeForSignInRedirect { get; set; }

    public UserArea? UserAreaForSignInRedirect { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }

    public User Creator { get; set; }

    public List<PageGroupItem> PageGroupItems { get; set; } = new List<PageGroupItem>();

    public List<PageTag> PageTags { get; set; } = new List<PageTag>();

    public List<PageVersion> PageVersions { get; set; } = new List<PageVersion>();

    public List<PagePublishStatusQuery> PagePublishStatusQueries { get; set; } = new List<PagePublishStatusQuery>();

    public List<PageAccessRule> AccessRules { get; set; } = new List<PageAccessRule>();

}
```

FILE: PageAccessRule.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageAccessRule
{
    public string UserAreaCode { get; set; } = string.Empty;

    public int PageAccessRuleId { get; set; }

    public int PageId { get; set; }

    public Page Page { get; set; }

    public UserArea UserArea { get; set; }

    public int? RoleId { get; set; }

    public Role? Role { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }

    public User Creator { get; set; }

}
```

FILE: PageDirectory.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageDirectory
{
    public int PageDirectoryId { get; set; }

    public string? Name { get; set; }

    public string UrlPath { get; set; } = string.Empty;

    public int? ParentPageDirectoryId { get; set; }

    public PageDirectory? ParentPageDirectory { get; set; }

    public int AccessRuleViolationActionId { get; set; }

    public string? UserAreaCodeForSignInRedirect { get; set; }

    public UserArea? UserAreaForSignInRedirect { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }

    public User Creator { get; set; }

    public List<Page> Pages { get; set; } = new List<Page>();

    public List<PageDirectory> ChildPageDirectories { get; set; } = new List<PageDirectory>();

    public List<PageDirectoryLocale> PageDirectoryLocales { get; set; } = new List<PageDirectoryLocale>();

    public List<PageDirectoryAccessRule> AccessRules { get; set; } = new List<PageDirectoryAccessRule>();

    public List<PageDirectoryClosure> AncestorPageDirectories { get; set; } = new List<PageDirectoryClosure>();

    public List<PageDirectoryClosure> DescendantPageDirectories { get; set; } = new List<PageDirectoryClosure>();

    public PageDirectoryPath PageDirectoryPath { get; set; }

}
```

FILE: PageDirectoryPath.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageDirectoryPath
{
    public int PageDirectoryId { get; set; }

    public string FullUrlPath { get; set; } = string.Empty;

    public PageDirectory PageDirectory { get; set; }

    public int Depth { get; set; }

}
```

FILE: PageDirectoryClosure.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageDirectoryClosure
{
    public int AncestorPageDirectoryId { get; set; }

    public int DescendantPageDirectoryId { get; set; }

    public PageDirectory AncestorPageDirectory { get; set; }

    public PageDirectory DescendantPageDirectory { get; set; }

    public int Distance { get; set; }

}
```

FILE: PageDirectoryAccessRule.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageDirectoryAccessRule
{
    public string UserAreaCode { get; set; } = string.Empty;

    public int PageDirectoryAccessRuleId { get; set; }

    public int PageDirectoryId { get; set; }

    public PageDirectory PageDirectory { get; set; }

    public UserArea UserArea { get; set; }

    public int? RoleId { get; set; }

    public Role? Role { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }

    public User Creator { get; set; }

}
```

FILE: PageDirectoryLocale.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageDirectoryLocale
{
    public int PageDirectoryLocaleId { get; set; }

    public string UrlPath { get; set; } = string.Empty;

    public int PageDirectoryId { get; set; }

    public PageDirectory PageDirectory { get; set; }

    public int LocaleId { get; set; }

    public Locale Locale { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }

    public User Creator { get; set; }

}
```

FILE: PageBlockTypeTemplate.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageBlockTypeTemplate
{
    public string Name { get; set; } = string.Empty;

    public string FileName { get; set; } = string.Empty;

    public int PageBlockTypeTemplateId { get; set; }

    public int PageBlockTypeId { get; set; }

    public PageBlockType PageBlockType { get; set; }

    public string? Description { get; set; }

    public DateTime CreateDate { get; set; }

}
```

FILE: PageBlockType.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageBlockType
{
    public string Name { get; set; } = string.Empty;

    public string FileName { get; set; } = string.Empty;

    public int PageBlockTypeId { get; set; }

    public string? Description { get; set; }

    public bool IsArchived { get; set; }

    public DateTime CreateDate { get; set; }

    public DateTime UpdateDate { get; set; }

    public List<PageBlockTypeTemplate> PageBlockTemplates { get; set; } = new List<PageBlockTypeTemplate>();

    public List<PageVersionBlock> PageVersionBlocks { get; set; } = new List<PageVersionBlock>();

}
```

FILE: PageGroupItem.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageGroupItem
{
    public int PageId { get; set; }

    public int PageGroupId { get; set; }

    public Page Page { get; set; }

    public PageGroup PageGroup { get; set; }

    public int Ordering { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }

    public User Creator { get; set; }

}
```

FILE: PageGroup.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageGroup
{
    public string GroupName { get; set; } = string.Empty;

    public int? ParentGroupId { get; set; }

    public int PageGroupId { get; set; }

    public PageGroup? ParentPageGroup { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }

    public User Creator { get; set; }

    public List<PageGroupItem> PageGroupItems { get; set; } = new List<PageGroupItem>();

    public List<PageGroup> ChildPageGroups { get; set; } = new List<PageGroup>();

}
```

FILE: PageTag.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageTag
{
    public int PageId { get; set; }

    public int TagId { get; set; }

    public Page Page { get; set; }

    public Tag Tag { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }

    public User Creator { get; set; }

}
```

FILE: PageVersion.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageVersion
{
    public string Title { get; set; } = string.Empty;

    public string? MetaDescription { get; set; }

    public string? OpenGraphTitle { get; set; }

    public int PageVersionId { get; set; }

    public int PageId { get; set; }

    public Page Page { get; set; }

    public int PageTemplateId { get; set; }

    public PageTemplate PageTemplate { get; set; }

    public int DisplayVersion { get; set; }

    public int WorkFlowStatusId { get; set; }

    public bool ExcludeFromSitemap { get; set; }

    public string? OpenGraphDescription { get; set; }

    public int? OpenGraphImageId { get; set; }

    public ImageAsset? OpenGraphImageAsset { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }

    public User Creator { get; set; }

    public List<PagePublishStatusQuery> PagePublishStatusQueries { get; set; } = new List<PagePublishStatusQuery>();

    public List<PageVersionBlock> PageVersionBlocks { get; set; } = new List<PageVersionBlock>();

}
```

FILE: PageVersionBlock.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageVersionBlock
{
    public string SerializedData { get; set; } = string.Empty;

    public int PageVersionBlockId { get; set; }

    public int PageVersionId { get; set; }

    public PageVersion PageVersion { get; set; }

    public int PageTemplateRegionId { get; set; }

    public PageTemplateRegion PageTemplateRegion { get; set; }

    public int PageBlockTypeId { get; set; }

    public PageBlockType PageBlockType { get; set; }

    public int Ordering { get; set; }

    public int? PageBlockTypeTemplateId { get; set; }

    public PageBlockTypeTemplate? PageBlockTypeTemplate { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }

    public User Creator { get; set; }

    public DateTime UpdateDate { get; set; }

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

    public Page Page { get; set; }

    public PageVersion PageVersion { get; set; }

}
```

FILE: Permission.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class Permission
{
    public string PermissionCode { get; set; } = string.Empty;

    public int PermissionId { get; set; }

    public string? EntityDefinitionCode { get; set; }

    public List<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();

}
```

FILE: Role.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class Role
{
    public string Title { get; set; } = string.Empty;

    public int RoleId { get; set; }

    public string? RoleCode { get; set; }

    public string UserAreaCode { get; set; } = string.Empty;

    public UserArea UserArea { get; set; }

    public List<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();

    public List<PageAccessRule> PageAccessRules { get; set; } = new List<PageAccessRule>();

    public List<PageDirectoryAccessRule> PageDirectoryAccessRules { get; set; } = new List<PageDirectoryAccessRule>();

}
```

FILE: RolePermission.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class RolePermission
{
    public int RoleId { get; set; }

    public int PermissionId { get; set; }

    public Role Role { get; set; }

    public Permission Permission { get; set; }

}
```

FILE: Tag.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class Tag
{
    public string TagText { get; set; } = string.Empty;

    public int TagId { get; set; }

    public DateTime CreateDate { get; set; }

}
```

FILE: User.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class User
{
    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? DisplayName { get; set; }

    public string? Email { get; set; }

    public string? UniqueEmail { get; set; }

    public string Username { get; set; } = string.Empty;

    public string UniqueUsername { get; set; } = string.Empty;

    public string UserAreaCode { get; set; } = string.Empty;

    public string SecurityStamp { get; set; } = string.Empty;

    public int UserId { get; set; }

    public int? EmailDomainId { get; set; }

    public EmailDomain? EmailDomain { get; set; }

    public string? Password { get; set; }

    public int? PasswordHashVersion { get; set; }

    public DateTime? DeletedDate { get; set; }

    public DateTime? DeactivatedDate { get; set; }

    public DateTime LastPasswordChangeDate { get; set; }

    public DateTime? LastSignInDate { get; set; }

    public DateTime? PreviousSignInDate { get; set; }

    public bool RequirePasswordChange { get; set; }

    public int RoleId { get; set; }

    public Role Role { get; set; }

    public UserArea UserArea { get; set; }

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

    public List<User> Users { get; set; } = new List<User>();

    public List<PageAccessRule> PageAccessRules { get; set; } = new List<PageAccessRule>();

    public List<PageDirectoryAccessRule> PageDirectoryAccessRules { get; set; } = new List<PageDirectoryAccessRule>();

}
```

FILE: GetUserAsyncQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserAsyncQuery
{
public static List<User> GetUserAsync(IDbConnection connection, string userAreaCode, string uniqueUsername)
{
    return connection.Query<User>(
        """
        SELECT TOP (1) *
        FROM [User] AS u
        WHERE u.UserAreaCode = @userAreaCode AND (u.IsSystemAccount = 0 AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL) AND u.UniqueUsername = @uniqueUsername
        """, new { userAreaCode, uniqueUsername }).ToList();
}
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
SELECT TOP (1) *
FROM [User] AS u
WHERE u.UserAreaCode = @userAreaCode AND (u.IsSystemAccount = 0 AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL) AND u.UniqueUsername = @uniqueUsername
```

FILE: GetAllLocalesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllLocalesQuery
{
public static List<Locale> GetAllLocales(IDbConnection connection)
{
    return connection.Query<Locale>(
        """
        SELECT *
        FROM Locale AS l
        WHERE l.IsActive = 1
        ORDER BY l.LocaleName ASC
        """).ToList();
}
}
```

FILE: SqlQuery2.sql | SqlQuery
```sql
SELECT *
FROM Locale AS l
WHERE l.IsActive = 1
ORDER BY l.LocaleName ASC
```

FILE: QueryQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class QueryQuery
{
public static List<PageBlockType> Query(IDbConnection connection)
{
    return connection.Query<PageBlockType>(
        """
        SELECT *
        FROM PageBlockType AS p
        WHERE p.IsArchived = 0
        ORDER BY p.Name ASC
        """).ToList();
}
}
```

FILE: SqlQuery3.sql | SqlQuery
```sql
SELECT *
FROM PageBlockType AS p
WHERE p.IsArchived = 0
ORDER BY p.Name ASC
```

FILE: ExecuteAsyncQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsyncQuery
{
public static List<PageDirectory> ExecuteAsync(IDbConnection connection)
{
    return connection.Query<PageDirectory>(
        """
        SELECT *
        FROM PageDirectory AS p
        """).ToList();
}
}
```

FILE: SqlQuery4.sql | SqlQuery
```sql
SELECT *
FROM PageDirectory AS p
```

FILE: ExecuteAsync02Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync02Query
{
public static List<PageGroup> ExecuteAsync02(IDbConnection connection)
{
    return connection.Query<PageGroup>(
        """
        SELECT *
        FROM PageGroup AS p
        ORDER BY p.GroupName ASC
        """).ToList();
}
}
```

FILE: SqlQuery5.sql | SqlQuery
```sql
SELECT *
FROM PageGroup AS p
ORDER BY p.GroupName ASC
```

FILE: ExecuteAsync03Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync03Query
{
public static List<PageGroup> ExecuteAsync03(IDbConnection connection)
{
    return connection.Query<PageGroup>(
        """
        SELECT *
        FROM PageGroup AS p
        ORDER BY p.GroupName ASC
        """).ToList();
}
}
```

FILE: SqlQuery6.sql | SqlQuery
```sql
SELECT *
FROM PageGroup AS p
ORDER BY p.GroupName ASC
```

FILE: ExecuteAsync04Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync04Query
{
public static List<PageTemplate> ExecuteAsync04(IDbConnection connection)
{
    return connection.Query<PageTemplate>(
        """
        SELECT *
        FROM PageTemplate AS p
        WHERE p.IsArchived = 0
        ORDER BY p.FileName ASC
        """).ToList();
}
}
```

FILE: SqlQuery7.sql | SqlQuery
```sql
SELECT *
FROM PageTemplate AS p
WHERE p.IsArchived = 0
ORDER BY p.FileName ASC
```

FILE: ExecuteAsync05Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync05Query
{
public static List<Page> ExecuteAsync05(IDbConnection connection, int query_PageId)
{
    return connection.Query<Page>(
        """
        SELECT TOP (1) *
        FROM Page AS p
        WHERE p.PageId = @query_PageId
        """, new { query_PageId }).ToList();
}
}
```

FILE: SqlQuery8.sql | SqlQuery
```sql
SELECT TOP (1) *
FROM Page AS p
WHERE p.PageId = @query_PageId
```

FILE: MapInheritedRulesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class MapInheritedRulesQuery
{
public static List<PageDirectoryClosure> MapInheritedRules(IDbConnection connection, int dbPage_PageDirectoryId)
{
    return connection.Query<PageDirectoryClosure>(
        """
        SELECT *
        FROM PageDirectoryClosure AS p
        WHERE p.DescendantPageDirectoryId = @dbPage_PageDirectoryId AND (p.DescendantPageDirectoryId = @dbPage_PageDirectoryId AND EXISTS (SELECT * FROM PageDirectoryAccessRule AS r WHERE r.PageDirectoryId = p.AncestorPageDirectoryId))
        ORDER BY p.Distance DESC
        """, new { dbPage_PageDirectoryId }).ToList();
}
}
```

FILE: SqlQuery9.sql | SqlQuery
```sql
SELECT *
FROM PageDirectoryClosure AS p
WHERE p.DescendantPageDirectoryId = @dbPage_PageDirectoryId AND (p.DescendantPageDirectoryId = @dbPage_PageDirectoryId AND EXISTS (SELECT * FROM PageDirectoryAccessRule AS r WHERE r.PageDirectoryId = p.AncestorPageDirectoryId))
ORDER BY p.Distance DESC
```

FILE: GetPageVersionByIdAsyncQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionByIdAsyncQuery
{
public static List<PageVersion> GetPageVersionByIdAsync(IDbConnection connection, int id)
{
    return connection.Query<PageVersion>(
        """
        SELECT TOP (1) p.*
        FROM PageVersion AS p
        INNER JOIN PageTemplate p_PageTemplate ON p.PageTemplateId = p_PageTemplate.PageTemplateId
        WHERE p_PageTemplate.IsArchived = 0 AND p.PageId = @id
        ORDER BY p.CreateDate DESC
        """, new { id }).ToList();
}
}
```

FILE: SqlQuery10.sql | SqlQuery
```sql
SELECT TOP (1) p.*
FROM PageVersion AS p
INNER JOIN PageTemplate p_PageTemplate ON p.PageTemplateId = p_PageTemplate.PageTemplateId
WHERE p_PageTemplate.IsArchived = 0 AND p.PageId = @id
ORDER BY p.CreateDate DESC
```

FILE: ExecuteAsync06Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync06Query
{
public static List<PageDirectory> ExecuteAsync06(IDbConnection connection, int query_PageDirectoryId)
{
    return connection.Query<PageDirectory>(
        """
        SELECT TOP (1) *
        FROM PageDirectory AS p
        WHERE p.PageDirectoryId = @query_PageDirectoryId
        """, new { query_PageDirectoryId }).ToList();
}
}
```

FILE: SqlQuery11.sql | SqlQuery
```sql
SELECT TOP (1) *
FROM PageDirectory AS p
WHERE p.PageDirectoryId = @query_PageDirectoryId
```

FILE: MapInheritedRules02Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class MapInheritedRules02Query
{
public static List<PageDirectoryClosure> MapInheritedRules02(IDbConnection connection, int dbPageDirectory_PageDirectoryId)
{
    return connection.Query<PageDirectoryClosure>(
        """
        SELECT *
        FROM PageDirectoryClosure AS p
        WHERE p.DescendantPageDirectoryId = @dbPageDirectory_PageDirectoryId AND p.AncestorPageDirectoryId <> p.DescendantPageDirectoryId AND (p.DescendantPageDirectoryId = @dbPageDirectory_PageDirectoryId AND EXISTS (SELECT * FROM PageDirectoryAccessRule AS r WHERE r.PageDirectoryId = p.AncestorPageDirectoryId))
        ORDER BY p.Distance DESC
        """, new { dbPageDirectory_PageDirectoryId }).ToList();
}
}
```

FILE: SqlQuery12.sql | SqlQuery
```sql
SELECT *
FROM PageDirectoryClosure AS p
WHERE p.DescendantPageDirectoryId = @dbPageDirectory_PageDirectoryId AND p.AncestorPageDirectoryId <> p.DescendantPageDirectoryId AND (p.DescendantPageDirectoryId = @dbPageDirectory_PageDirectoryId AND EXISTS (SELECT * FROM PageDirectoryAccessRule AS r WHERE r.PageDirectoryId = p.AncestorPageDirectoryId))
ORDER BY p.Distance DESC
```

FILE: ExecuteAsync07Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync07Query
{
public static List<PageDirectory> ExecuteAsync07(IDbConnection connection, IEnumerable<int> query_PageDirectoryIds)
{
    return connection.Query<PageDirectory>(
        """
        SELECT *
        FROM PageDirectory AS p
        WHERE p.PageDirectoryId IN @query_PageDirectoryIds
        """, new { query_PageDirectoryIds }).ToList();
}
}
```

FILE: SqlQuery13.sql | SqlQuery
```sql
SELECT *
FROM PageDirectory AS p
WHERE p.PageDirectoryId IN @query_PageDirectoryIds
```

FILE: ExecuteAsync08Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync08Query
{
public static List<PageDirectory> ExecuteAsync08(IDbConnection connection)
{
    return connection.Query<PageDirectory>(
        """
        SELECT *
        FROM PageDirectory AS p
        """).ToList();
}
}
```

FILE: SqlQuery14.sql | SqlQuery
```sql
SELECT *
FROM PageDirectory AS p
```

FILE: GetPageVersionBlocksAsyncQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlocksAsyncQuery
{
public static List<PageVersionBlock> GetPageVersionBlocksAsync(IDbConnection connection, int query_PageVersionId)
{
    return connection.Query<PageVersionBlock>(
        """
        SELECT p.*
        FROM PageVersionBlock AS p
        INNER JOIN PageBlockType p_PageBlockType ON p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
        WHERE p_PageBlockType.IsArchived = 0 AND p.PageVersionId = @query_PageVersionId
        """, new { query_PageVersionId }).ToList();
}
}
```

FILE: SqlQuery15.sql | SqlQuery
```sql
SELECT p.*
FROM PageVersionBlock AS p
INNER JOIN PageBlockType p_PageBlockType ON p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
WHERE p_PageBlockType.IsArchived = 0 AND p.PageVersionId = @query_PageVersionId
```

FILE: QueryPageAsyncQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class QueryPageAsyncQuery
{
public static List<PageVersion> QueryPageAsync(IDbConnection connection, int query_PageId, int pageVersionId)
{
    return connection.Query<PageVersion>(
        """
        SELECT TOP (1) p.*
        FROM PageVersion AS p
        INNER JOIN PageTemplate p_PageTemplate ON p.PageTemplateId = p_PageTemplate.PageTemplateId
        WHERE p_PageTemplate.IsArchived = 0 AND p.PageId = @query_PageId AND p.PageVersionId = @pageVersionId
        """, new { query_PageId, pageVersionId }).ToList();
}
}
```

FILE: SqlQuery16.sql | SqlQuery
```sql
SELECT TOP (1) p.*
FROM PageVersion AS p
INNER JOIN PageTemplate p_PageTemplate ON p.PageTemplateId = p_PageTemplate.PageTemplateId
WHERE p_PageTemplate.IsArchived = 0 AND p.PageId = @query_PageId AND p.PageVersionId = @pageVersionId
```

FILE: GetPageBlocksAsyncQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageBlocksAsyncQuery
{
public static List<PageVersionBlock> GetPageBlocksAsync(IDbConnection connection, int page_PageVersionId)
{
    return connection.Query<PageVersionBlock>(
        """
        SELECT p.*
        FROM PageVersionBlock AS p
        INNER JOIN PageBlockType p_PageBlockType ON p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
        WHERE p_PageBlockType.IsArchived = 0 AND p.PageVersionId = @page_PageVersionId
        """, new { page_PageVersionId }).ToList();
}
}
```

FILE: SqlQuery17.sql | SqlQuery
```sql
SELECT p.*
FROM PageVersionBlock AS p
INNER JOIN PageBlockType p_PageBlockType ON p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
WHERE p_PageBlockType.IsArchived = 0 AND p.PageVersionId = @page_PageVersionId
```

FILE: GetPageBlocksAsync02Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageBlocksAsync02Query
{
public static List<PageVersionBlock> GetPageBlocksAsync02(IDbConnection connection, IEnumerable<int> versionIds)
{
    return connection.Query<PageVersionBlock>(
        """
        SELECT p.*
        FROM PageVersionBlock AS p
        INNER JOIN PageBlockType p_PageBlockType ON p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
        WHERE p_PageBlockType.IsArchived = 0 AND p.PageVersionId IN @versionIds
        """, new { versionIds }).ToList();
}
}
```

FILE: SqlQuery18.sql | SqlQuery
```sql
SELECT p.*
FROM PageVersionBlock AS p
INNER JOIN PageBlockType p_PageBlockType ON p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
WHERE p_PageBlockType.IsArchived = 0 AND p.PageVersionId IN @versionIds
```

FILE: QueryPageAsync02Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class QueryPageAsync02Query
{
public static List<PageVersion> QueryPageAsync02(IDbConnection connection, int query_PageId, int pageVersionId)
{
    return connection.Query<PageVersion>(
        """
        SELECT TOP (1) p.*
        FROM PageVersion AS p
        INNER JOIN PageTemplate p_PageTemplate ON p.PageTemplateId = p_PageTemplate.PageTemplateId
        WHERE p_PageTemplate.IsArchived = 0 AND p.PageId = @query_PageId AND p.PageVersionId = @pageVersionId
        """, new { query_PageId, pageVersionId }).ToList();
}
}
```

FILE: SqlQuery19.sql | SqlQuery
```sql
SELECT TOP (1) p.*
FROM PageVersion AS p
INNER JOIN PageTemplate p_PageTemplate ON p.PageTemplateId = p_PageTemplate.PageTemplateId
WHERE p_PageTemplate.IsArchived = 0 AND p.PageId = @query_PageId AND p.PageVersionId = @pageVersionId
```

FILE: GetPagesAsyncQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPagesAsyncQuery
{
public static List<Page> GetPagesAsync(IDbConnection connection)
{
    return connection.Query<Page>(
        """
        SELECT *
        FROM Page AS p
        """).ToList();
}
}
```

FILE: SqlQuery20.sql | SqlQuery
```sql
SELECT *
FROM Page AS p
```

FILE: GetPageVersionsAsyncQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionsAsyncQuery
{
public static List<PageVersion> GetPageVersionsAsync(IDbConnection connection)
{
    return connection.Query<PageVersion>(
        """
        SELECT p.*
        FROM PageVersion AS p
        INNER JOIN PageTemplate p_PageTemplate ON p.PageTemplateId = p_PageTemplate.PageTemplateId
        WHERE p_PageTemplate.IsArchived = 0
        """).ToList();
}
}
```

FILE: SqlQuery21.sql | SqlQuery
```sql
SELECT p.*
FROM PageVersion AS p
INNER JOIN PageTemplate p_PageTemplate ON p.PageTemplateId = p_PageTemplate.PageTemplateId
WHERE p_PageTemplate.IsArchived = 0
```

FILE: GetPageTemplatesAsyncQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplatesAsyncQuery
{
public static List<PageTemplate> GetPageTemplatesAsync(IDbConnection connection)
{
    return connection.Query<PageTemplate>(
        """
        SELECT *
        FROM PageTemplate AS p
        WHERE p.IsArchived = 0
        """).ToList();
}
}
```

FILE: SqlQuery22.sql | SqlQuery
```sql
SELECT *
FROM PageTemplate AS p
WHERE p.IsArchived = 0
```

FILE: GetAccessRulesAsyncQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAccessRulesAsyncQuery
{
public static List<PageAccessRule> GetAccessRulesAsync(IDbConnection connection)
{
    return connection.Query<PageAccessRule>(
        """
        SELECT *
        FROM PageAccessRule AS p
        ORDER BY p.UserAreaCode ASC, p.RoleId ASC
        """).ToList();
}
}
```

FILE: SqlQuery23.sql | SqlQuery
```sql
SELECT *
FROM PageAccessRule AS p
ORDER BY p.UserAreaCode ASC, p.RoleId ASC
```

FILE: QueryPagesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class QueryPagesQuery
{
public static List<PagePublishStatusQuery> QueryPages(IDbConnection connection, short publishStatusQueryId, IEnumerable<int> query_PageIds)
{
    return connection.Query<PagePublishStatusQuery>(
        """
        SELECT *
        FROM PagePublishStatusQuery AS p
        INNER JOIN PageVersion p_PageVersion ON p.PageVersionId = p_PageVersion.PageVersionId
        INNER JOIN PageTemplate p_PageVersion_PageTemplate ON p_PageVersion.PageTemplateId = p_PageVersion_PageTemplate.PageTemplateId
        WHERE p.PublishStatusQueryId = @publishStatusQueryId AND p_PageVersion_PageTemplate.IsArchived = 0 AND p.PageId IN @query_PageIds
        """, new { publishStatusQueryId, query_PageIds }).ToList();
}
}
```

FILE: SqlQuery24.sql | SqlQuery
```sql
SELECT *
FROM PagePublishStatusQuery AS p
INNER JOIN PageVersion p_PageVersion ON p.PageVersionId = p_PageVersion.PageVersionId
INNER JOIN PageTemplate p_PageVersion_PageTemplate ON p_PageVersion.PageTemplateId = p_PageVersion_PageTemplate.PageTemplateId
WHERE p.PublishStatusQueryId = @publishStatusQueryId AND p_PageVersion_PageTemplate.IsArchived = 0 AND p.PageId IN @query_PageIds
```

FILE: ExecuteAsync09Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync09Query
{
public static List<PageTemplate> ExecuteAsync09(IDbConnection connection, int query_PageTemplateId)
{
    return connection.Query<PageTemplate>(
        """
        SELECT TOP (1) *
        FROM PageTemplate AS p
        WHERE p.PageTemplateId = @query_PageTemplateId
        """, new { query_PageTemplateId }).ToList();
}
}
```

FILE: SqlQuery25.sql | SqlQuery
```sql
SELECT TOP (1) *
FROM PageTemplate AS p
WHERE p.PageTemplateId = @query_PageTemplateId
```

FILE: ExecuteAsync10Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync10Query
{
public static List<PageVersionBlock> ExecuteAsync10(IDbConnection connection, IEnumerable<int> query_PageVersionBlockIds)
{
    return connection.Query<PageVersionBlock>(
        """
        SELECT p.*
        FROM PageVersionBlock AS p
        INNER JOIN PageBlockType p_PageBlockType ON p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
        WHERE p_PageBlockType.IsArchived = 0 AND p.PageVersionBlockId IN @query_PageVersionBlockIds
        """, new { query_PageVersionBlockIds }).ToList();
}
}
```

FILE: SqlQuery26.sql | SqlQuery
```sql
SELECT p.*
FROM PageVersionBlock AS p
INNER JOIN PageBlockType p_PageBlockType ON p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
WHERE p_PageBlockType.IsArchived = 0 AND p.PageVersionBlockId IN @query_PageVersionBlockIds
```

FILE: GetOrderedBlockIdsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetOrderedBlockIdsQuery
{
public static List<dynamic> GetOrderedBlockIds(IDbConnection connection, int pageVersionBlock_PageVersionId, int pageVersionBlock_PageTemplateRegionId)
{
    return connection.Query(
        """
        SELECT p.PageVersionBlockId AS PageVersionBlockId
        FROM PageVersionBlock AS p
        INNER JOIN PageBlockType p_PageBlockType ON p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
        WHERE p_PageBlockType.IsArchived = 0 AND (p.PageVersionId = @pageVersionBlock_PageVersionId AND p.PageTemplateRegionId = @pageVersionBlock_PageTemplateRegionId)
        ORDER BY p.Ordering ASC
        """, new { pageVersionBlock_PageVersionId, pageVersionBlock_PageTemplateRegionId }).ToList();
}
}
```

FILE: SqlQuery27.sql | SqlQuery
```sql
SELECT p.PageVersionBlockId AS PageVersionBlockId
FROM PageVersionBlock AS p
INNER JOIN PageBlockType p_PageBlockType ON p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
WHERE p_PageBlockType.IsArchived = 0 AND (p.PageVersionId = @pageVersionBlock_PageVersionId AND p.PageTemplateRegionId = @pageVersionBlock_PageTemplateRegionId)
ORDER BY p.Ordering ASC
```

FILE: QueryBlockQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class QueryBlockQuery
{
public static List<PageVersionBlock> QueryBlock(IDbConnection connection, int pageVersionBlockId)
{
    return connection.Query<PageVersionBlock>(
        """
        SELECT p.*
        FROM PageVersionBlock AS p
        INNER JOIN PageBlockType p_PageBlockType ON p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
        WHERE p_PageBlockType.IsArchived = 0 AND p.PageVersionBlockId = @pageVersionBlockId
        """, new { pageVersionBlockId }).ToList();
}
}
```

FILE: SqlQuery28.sql | SqlQuery
```sql
SELECT p.*
FROM PageVersionBlock AS p
INNER JOIN PageBlockType p_PageBlockType ON p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
WHERE p_PageBlockType.IsArchived = 0 AND p.PageVersionBlockId = @pageVersionBlockId
```

FILE: ExecuteAsync11Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync11Query
{
public static List<PageVersion> ExecuteAsync11(IDbConnection connection, IEnumerable<int> query_PageVersionIds)
{
    return connection.Query<PageVersion>(
        """
        SELECT *
        FROM PageVersion AS p
        WHERE p.PageVersionId IN @query_PageVersionIds
        """, new { query_PageVersionIds }).ToList();
}
}
```

FILE: SqlQuery29.sql | SqlQuery
```sql
SELECT *
FROM PageVersion AS p
WHERE p.PageVersionId IN @query_PageVersionIds
```

FILE: Query02Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class Query02Query
{
public static List<PageVersion> Query02(IDbConnection connection, int id)
{
    return connection.Query<PageVersion>(
        """
        SELECT p.*
        FROM PageVersion AS p
        INNER JOIN PageTemplate p_PageTemplate ON p.PageTemplateId = p_PageTemplate.PageTemplateId
        WHERE p_PageTemplate.IsArchived = 0 AND p.PageId = @id
        ORDER BY p.CreateDate DESC
        """, new { id }).ToList();
}
}
```

FILE: SqlQuery30.sql | SqlQuery
```sql
SELECT p.*
FROM PageVersion AS p
INNER JOIN PageTemplate p_PageTemplate ON p.PageTemplateId = p_PageTemplate.PageTemplateId
WHERE p_PageTemplate.IsArchived = 0 AND p.PageId = @id
ORDER BY p.CreateDate DESC
```

FILE: GetRoleCodesAsyncQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetRoleCodesAsyncQuery
{
public static List<Role> GetRoleCodesAsync(IDbConnection connection)
{
    return connection.Query<Role>(
        """
        SELECT *
        FROM Role AS r
        WHERE r.RoleCode IS NOT NULL
        """).ToList();
}
}
```

FILE: SqlQuery31.sql | SqlQuery
```sql
SELECT *
FROM Role AS r
WHERE r.RoleCode IS NOT NULL
```

FILE: ExecuteAsync12Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync12Query
{
public static List<User> ExecuteAsync12(IDbConnection connection, int userId)
{
    return connection.Query<User>(
        """
        SELECT TOP (1) *
        FROM [User] AS u
        WHERE (u.IsSystemAccount = 0 AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL) AND u.UserId = @userId
        """, new { userId }).ToList();
}
}
```

FILE: SqlQuery32.sql | SqlQuery
```sql
SELECT TOP (1) *
FROM [User] AS u
WHERE (u.IsSystemAccount = 0 AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL) AND u.UserId = @userId
```

FILE: ExecuteAsync13Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync13Query
{
public static List<Page> ExecuteAsync13(IDbConnection connection, int query_Id)
{
    return connection.Query<Page>(
        """
        SELECT TOP (1) *
        FROM Page AS p
        WHERE p.PageId = @query_Id
        """, new { query_Id }).ToList();
}
}
```

FILE: SqlQuery33.sql | SqlQuery
```sql
SELECT TOP (1) *
FROM Page AS p
WHERE p.PageId = @query_Id
```

FILE: ExecuteAsync14Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync14Query
{
public static List<Page> ExecuteAsync14(IDbConnection connection, int query_Id)
{
    return connection.Query<Page>(
        """
        SELECT TOP (1) *
        FROM Page AS p
        WHERE p.PageId = @query_Id
        """, new { query_Id }).ToList();
}
}
```

FILE: SqlQuery34.sql | SqlQuery
```sql
SELECT TOP (1) *
FROM Page AS p
WHERE p.PageId = @query_Id
```

FILE: ExecuteAsync15Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync15Query
{
public static List<PageDirectory> ExecuteAsync15(IDbConnection connection, int query_Id)
{
    return connection.Query<PageDirectory>(
        """
        SELECT TOP (1) *
        FROM PageDirectory AS p
        WHERE p.PageDirectoryId = @query_Id
        """, new { query_Id }).ToList();
}
}
```

FILE: SqlQuery35.sql | SqlQuery
```sql
SELECT TOP (1) *
FROM PageDirectory AS p
WHERE p.PageDirectoryId = @query_Id
```

FILE: ExecuteAsync16Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync16Query
{
public static List<PageDirectory> ExecuteAsync16(IDbConnection connection, int query_Id)
{
    return connection.Query<PageDirectory>(
        """
        SELECT TOP (1) *
        FROM PageDirectory AS p
        WHERE p.PageDirectoryId = @query_Id
        """, new { query_Id }).ToList();
}
}
```

FILE: SqlQuery36.sql | SqlQuery
```sql
SELECT TOP (1) *
FROM PageDirectory AS p
WHERE p.PageDirectoryId = @query_Id
```

FILE: ExecuteAsync17Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync17Query
{
public static List<PageVersion> ExecuteAsync17(IDbConnection connection, int query_Id, int draft)
{
    return connection.Query<PageVersion>(
        """
        SELECT TOP (1) p.*
        FROM PageVersion AS p
        INNER JOIN PageTemplate p_PageTemplate ON p.PageTemplateId = p_PageTemplate.PageTemplateId
        WHERE p_PageTemplate.IsArchived = 0 AND p.PageId = @query_Id AND p.WorkFlowStatusId = @draft
        """, new { query_Id, draft }).ToList();
}
}
```

FILE: SqlQuery37.sql | SqlQuery
```sql
SELECT TOP (1) p.*
FROM PageVersion AS p
INNER JOIN PageTemplate p_PageTemplate ON p.PageTemplateId = p_PageTemplate.PageTemplateId
WHERE p_PageTemplate.IsArchived = 0 AND p.PageId = @query_Id AND p.WorkFlowStatusId = @draft
```

FILE: ExecuteAsync18Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync18Query
{
public static List<dynamic> ExecuteAsync18(IDbConnection connection, int query_Id)
{
    return connection.Query(
        """
        SELECT TOP (1) p_PageBlockType.FileName AS BlockTypeFileName
        FROM PageVersionBlock AS p
        INNER JOIN PageBlockType p_PageBlockType ON p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
        WHERE p.PageVersionBlockId = @query_Id
        """, new { query_Id }).ToList();
}
}
```

FILE: SqlQuery38.sql | SqlQuery
```sql
SELECT TOP (1) p_PageBlockType.FileName AS BlockTypeFileName
FROM PageVersionBlock AS p
INNER JOIN PageBlockType p_PageBlockType ON p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
WHERE p.PageVersionBlockId = @query_Id
```

FILE: ExecuteAsync19Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync19Query
{
public static List<User> ExecuteAsync19(IDbConnection connection, int query_Id)
{
    return connection.Query<User>(
        """
        SELECT TOP (1) *
        FROM [User] AS u
        WHERE u.DeletedDate IS NULL AND u.IsSystemAccount = 0 AND u.UserId = @query_Id
        """, new { query_Id }).ToList();
}
}
```

FILE: SqlQuery39.sql | SqlQuery
```sql
SELECT TOP (1) *
FROM [User] AS u
WHERE u.DeletedDate IS NULL AND u.IsSystemAccount = 0 AND u.UserId = @query_Id
```

FILE: ExecuteAsync20Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync20Query
{
public static List<User> ExecuteAsync20(IDbConnection connection, int query_UserId)
{
    return connection.Query<User>(
        """
        SELECT TOP (1) *
        FROM [User] AS u
        WHERE u.UserId = @query_UserId
        """, new { query_UserId }).ToList();
}
}
```

FILE: SqlQuery40.sql | SqlQuery
```sql
SELECT TOP (1) *
FROM [User] AS u
WHERE u.UserId = @query_UserId
```

FILE: ExecuteAsync21Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync21Query
{
public static List<User> ExecuteAsync21(IDbConnection connection, string query_UserAreaCode, string email)
{
    return connection.Query<User>(
        """
        SELECT TOP (1) *
        FROM [User] AS u
        WHERE u.UserAreaCode = @query_UserAreaCode AND u.Email = @email
        """, new { query_UserAreaCode, email }).ToList();
}
}
```

FILE: SqlQuery41.sql | SqlQuery
```sql
SELECT TOP (1) *
FROM [User] AS u
WHERE u.UserAreaCode = @query_UserAreaCode AND u.Email = @email
```

FILE: Query03Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class Query03Query
{
public static List<User> Query03(IDbConnection connection, int query_UserId)
{
    return connection.Query<User>(
        """
        SELECT *
        FROM [User] AS u
        WHERE u.UserId = @query_UserId
        """, new { query_UserId }).ToList();
}
}
```

FILE: SqlQuery42.sql | SqlQuery
```sql
SELECT *
FROM [User] AS u
WHERE u.UserId = @query_UserId
```

FILE: ExecuteAsync22Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync22Query
{
public static List<User> ExecuteAsync22(IDbConnection connection, string query_UserAreaCode, string uniqueUsername)
{
    return connection.Query<User>(
        """
        SELECT TOP (1) *
        FROM [User] AS u
        WHERE u.UserAreaCode = @query_UserAreaCode AND u.UniqueUsername = @uniqueUsername
        """, new { query_UserAreaCode, uniqueUsername }).ToList();
}
}
```

FILE: SqlQuery43.sql | SqlQuery
```sql
SELECT TOP (1) *
FROM [User] AS u
WHERE u.UserAreaCode = @query_UserAreaCode AND u.UniqueUsername = @uniqueUsername
```

FILE: ExecuteAsync23Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync23Query
{
public static List<User> ExecuteAsync23(IDbConnection connection, int query_UserId)
{
    return connection.Query<User>(
        """
        SELECT TOP (1) *
        FROM [User] AS u
        WHERE u.UserId = @query_UserId
        """, new { query_UserId }).ToList();
}
}
```

FILE: SqlQuery44.sql | SqlQuery
```sql
SELECT TOP (1) *
FROM [User] AS u
WHERE u.UserId = @query_UserId
```

FILE: RunAdditionalValidationAsyncQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class RunAdditionalValidationAsyncQuery
{
public static List<dynamic> RunAdditionalValidationAsync(IDbConnection connection, int userId)
{
    return connection.Query(
        """
        SELECT TOP (1) u.Email AS Email
        FROM [User] AS u
        WHERE u.UserId = @userId
        """, new { userId }).ToList();
}
}
```

FILE: SqlQuery45.sql | SqlQuery
```sql
SELECT TOP (1) u.Email AS Email
FROM [User] AS u
WHERE u.UserId = @userId
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Unused"
  ],
  "assumptions": [
    "Loss (unit CofoundryDbContext.cs, artifact CSharp): The call HasDefaultSchema(…) has an argument that is neither a literal, nameof nor a lambda naming a member, so what it states is not read and was dropped (decision 132).",
    "Loss (unit CofoundryDbContext.cs, artifact CSharp): The call MapCofoundryContent() is outside the fluent configuration the tool reads; it and the rest of its chain (ApplyConfiguration(…), ApplyConfiguration(…)) were dropped (decision 132).",
    "Loss (EmailDomain, unit EmailDomainMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (EmailDomain.CreateDate, unit EmailDomainMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (ImageAssetGroupItem, unit ImageAssetGroupItemMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (unit ImageAssetGroupItemMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'ImageAssetGroupItemMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (ImageAssetGroup, unit ImageAssetGroupMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (unit ImageAssetGroupMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'ImageAssetGroupMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (ImageAsset, unit ImageAssetMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (ImageAsset.VerificationToken, unit ImageAssetMap.cs, artifact CSharp): The call IsCharType(…) is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (ImageAsset.FileUpdateDate, unit ImageAssetMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (unit ImageAssetMap.cs, artifact CSharp): The statement 'UpdateAuditableMappingHelper.Map(builder);' in Configure of 'ImageAssetMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (ImageAssetTag, unit ImageAssetTagMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (unit ImageAssetTagMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'ImageAssetTagMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (Locale, unit LocaleMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (PageAccessRule, unit PageAccessRuleMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (PageAccessRule.UserAreaCode, unit PageAccessRuleMap.cs, artifact CSharp): The call IsCharType(…) is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (unit PageAccessRuleMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'PageAccessRuleMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (PageBlockType, unit PageBlockTypeMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (PageBlockType.Description, unit PageBlockTypeMap.cs, artifact CSharp): The call IsNVarCharMaxType() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (PageBlockType.CreateDate, unit PageBlockTypeMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (PageBlockType.UpdateDate, unit PageBlockTypeMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (PageBlockTypeTemplate, unit PageBlockTypeTemplateMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (PageBlockTypeTemplate.Description, unit PageBlockTypeTemplateMap.cs, artifact CSharp): The call IsNVarCharMaxType() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (PageBlockTypeTemplate.CreateDate, unit PageBlockTypeTemplateMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (PageDirectoryAccessRule, unit PageDirectoryAccessRuleMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (PageDirectoryAccessRule.UserAreaCode, unit PageDirectoryAccessRuleMap.cs, artifact CSharp): The call IsCharType(…) is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (unit PageDirectoryAccessRuleMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'PageDirectoryAccessRuleMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (PageDirectoryClosure, unit PageDirectoryClosureMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (PageDirectoryLocale, unit PageDirectoryLocaleMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (unit PageDirectoryLocaleMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'PageDirectoryLocaleMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (PageDirectory, unit PageDirectoryMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (unit PageDirectoryMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'PageDirectoryMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (PageDirectoryPath, unit PageDirectoryPathMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (PageDirectoryPath.FullUrlPath, unit PageDirectoryPathMap.cs, artifact CSharp): The call IsNVarCharMaxType() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (PageGroupItem, unit PageGroupItemMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (unit PageGroupItemMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'PageGroupItemMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (PageGroup, unit PageGroupMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (unit PageGroupMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'PageGroupMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (Page, unit PageMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (Page.PublishDate, unit PageMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (Page.LastPublishDate, unit PageMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (unit PageMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'PageMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (PagePublishStatusQuery, unit PagePublishStatusQueryMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (PageTag, unit PageTagMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (unit PageTagMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'PageTagMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (PageTemplate, unit PageTemplateMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (PageTemplate.Description, unit PageTemplateMap.cs, artifact CSharp): The call IsNVarCharMaxType() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (PageTemplate.CreateDate, unit PageTemplateMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (PageTemplate.UpdateDate, unit PageTemplateMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (PageTemplateRegion, unit PageTemplateRegionMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (PageTemplateRegion.CreateDate, unit PageTemplateRegionMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (PageTemplateRegion.UpdateDate, unit PageTemplateRegionMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (PageVersionBlock, unit PageVersionBlockMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (PageVersionBlock.SerializedData, unit PageVersionBlockMap.cs, artifact CSharp): The call IsNVarCharMaxType() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (unit PageVersionBlockMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'PageVersionBlockMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (PageVersion, unit PageVersionMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (unit PageVersionMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'PageVersionMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (Permission, unit PermissionMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (Permission.PermissionCode, unit PermissionMap.cs, artifact CSharp): The call IsCharType(…) is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (Permission.EntityDefinitionCode, unit PermissionMap.cs, artifact CSharp): The call IsCharType(…) is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (Role, unit RoleMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (Role.RoleCode, unit RoleMap.cs, artifact CSharp): The call IsCharType(…) is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (Role.UserAreaCode, unit RoleMap.cs, artifact CSharp): The call IsCharType(…) is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (RolePermission, unit RolePermissionMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (Tag, unit TagMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (Tag.CreateDate, unit TagMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (UserArea, unit UserAreaMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (UserArea.UserAreaCode, unit UserAreaMap.cs, artifact CSharp): The call IsCharType(…) is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (User, unit UserMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (User.Password, unit UserMap.cs, artifact CSharp): The call IsNVarCharMaxType() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (User.UserAreaCode, unit UserMap.cs, artifact CSharp): The call IsCharType(…) is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (User.SecurityStamp, unit UserMap.cs, artifact CSharp): The call IsNVarCharMaxType() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (User.LastSignInDate, unit UserMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (User.LastPasswordChangeDate, unit UserMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (User.PreviousSignInDate, unit UserMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (User.CreateDate, unit UserMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (User.DeactivatedDate, unit UserMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (User.DeletedDate, unit UserMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (unit CofoundryDbContext.cs, artifact CSharp): The class 'CofoundryDbContext' is the EF Core context, not an entity; its DbSet properties and OnModelCreating are read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit EmailDomainMap.cs, artifact CSharp): The class 'EmailDomainMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (ImageAsset.ImageAssetGroupItems, unit ImageAsset.cs, artifact CSharpEntity): The annotation [Obsolete] has no counterpart in the intermediate representation and was dropped.",
    "Loss (ImageAssetGroup, unit ImageAssetGroup.cs, artifact CSharpEntity): The class annotation [Obsolete] has no counterpart in the intermediate representation and was dropped.",
    "Loss (ImageAssetGroupItem, unit ImageAssetGroupItem.cs, artifact CSharpEntity): The class annotation [Obsolete] has no counterpart in the intermediate representation and was dropped.",
    "Loss (unit ImageAssetGroupItemMap.cs, artifact CSharp): The class 'ImageAssetGroupItemMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit ImageAssetGroupMap.cs, artifact CSharp): The class 'ImageAssetGroupMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit ImageAssetMap.cs, artifact CSharp): The class 'ImageAssetMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit ImageAssetTagMap.cs, artifact CSharp): The class 'ImageAssetTagMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit LocaleMap.cs, artifact CSharp): The class 'LocaleMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (Page.PageGroupItems, unit Page.cs, artifact CSharpEntity): The annotation [Obsolete] has no counterpart in the intermediate representation and was dropped.",
    "Loss (unit PageAccessRuleMap.cs, artifact CSharp): The class 'PageAccessRuleMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageBlockTypeMap.cs, artifact CSharp): The class 'PageBlockTypeMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageBlockTypeTemplateMap.cs, artifact CSharp): The class 'PageBlockTypeTemplateMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageDirectoryAccessRuleMap.cs, artifact CSharp): The class 'PageDirectoryAccessRuleMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageDirectoryClosureMap.cs, artifact CSharp): The class 'PageDirectoryClosureMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageDirectoryLocaleMap.cs, artifact CSharp): The class 'PageDirectoryLocaleMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageDirectoryMap.cs, artifact CSharp): The class 'PageDirectoryMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageDirectoryPathMap.cs, artifact CSharp): The class 'PageDirectoryPathMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (PageGroup, unit PageGroup.cs, artifact CSharpEntity): The class annotation [Obsolete] has no counterpart in the intermediate representation and was dropped.",
    "Loss (PageGroupItem, unit PageGroupItem.cs, artifact CSharpEntity): The class annotation [Obsolete] has no counterpart in the intermediate representation and was dropped.",
    "Loss (unit PageGroupItemMap.cs, artifact CSharp): The class 'PageGroupItemMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageGroupMap.cs, artifact CSharp): The class 'PageGroupMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageMap.cs, artifact CSharp): The class 'PageMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PagePublishStatusQueryMap.cs, artifact CSharp): The class 'PagePublishStatusQueryMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageTagMap.cs, artifact CSharp): The class 'PageTagMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageTemplateMap.cs, artifact CSharp): The class 'PageTemplateMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageTemplateRegionMap.cs, artifact CSharp): The class 'PageTemplateRegionMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageVersionBlockMap.cs, artifact CSharp): The class 'PageVersionBlockMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageVersionMap.cs, artifact CSharp): The class 'PageVersionMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PermissionMap.cs, artifact CSharp): The class 'PermissionMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit RoleMap.cs, artifact CSharp): The class 'RoleMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit RolePermissionMap.cs, artifact CSharp): The class 'RolePermissionMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit TagMap.cs, artifact CSharp): The class 'TagMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit UserAreaMap.cs, artifact CSharp): The class 'UserAreaMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit UserMap.cs, artifact CSharp): The class 'UserMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Convention (unit AuthenticateUserCredentialsQueryHandler.cs, artifact CSharp): The class 'AuthenticateUserCredentialsQueryHandler' hands a query over to the framework in its member 'GetUserAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetAllActiveLocalesQueryHandler.cs, artifact CSharp): The class 'GetAllActiveLocalesQueryHandler' hands a query over to the framework in its member 'GetAllLocales', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetAllPageBlockTypeSummariesQueryHandler.cs, artifact CSharp): The class 'GetAllPageBlockTypeSummariesQueryHandler' hands a query over to the framework in its member 'Query', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetAllPageDirectoryRoutesQueryHandler.cs, artifact CSharp): The class 'GetAllPageDirectoryRoutesQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetAllPageGroupMicroSummariesQueryHandler.cs, artifact CSharp): The class 'GetAllPageGroupMicroSummariesQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetAllPageGroupSummariesQueryHandler.cs, artifact CSharp): The class 'GetAllPageGroupSummariesQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetAllPageTemplateMicroSummariesQueryHandler.cs, artifact CSharp): The class 'GetAllPageTemplateMicroSummariesQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageAccessRuleSetDetailsByPageIdQueryHandler.cs, artifact CSharp): The class 'GetPageAccessRuleSetDetailsByPageIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageDetailsByIdQueryHandler.cs, artifact CSharp): The class 'GetPageDetailsByIdQueryHandler' hands a query over to the framework in its member 'GetPageVersionByIdAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.cs, artifact CSharp): The class 'GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.cs, artifact CSharp): The class 'GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageDirectoryTreeQueryHandler.cs, artifact CSharp): The class 'GetPageDirectoryTreeQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageRegionDetailsByPageVersionIdQueryHandler.cs, artifact CSharp): The class 'GetPageRegionDetailsByPageVersionIdQueryHandler' hands a query over to the framework in its member 'GetPageVersionBlocksAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageRenderDetailsByIdQueryHandler.cs, artifact CSharp): The class 'GetPageRenderDetailsByIdQueryHandler' hands a query over to the framework in its member 'QueryPageAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageRenderDetailsByIdRangeQueryHandler.cs, artifact CSharp): The class 'GetPageRenderDetailsByIdRangeQueryHandler' hands a query over to the framework in its member 'GetPageBlocksAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageRenderSummaryByIdQueryHandler.cs, artifact CSharp): The class 'GetPageRenderSummaryByIdQueryHandler' hands a query over to the framework in its member 'QueryPageAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageRouteLookupQueryHandler.cs, artifact CSharp): The class 'GetPageRouteLookupQueryHandler' hands a query over to the framework in its member 'GetPagesAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageSummariesByIdRangeQueryHandler.cs, artifact CSharp): The class 'GetPageSummariesByIdRangeQueryHandler' hands a query over to the framework in its member 'QueryPages', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageTemplateDetailsByIdQueryHandler.cs, artifact CSharp): The class 'GetPageTemplateDetailsByIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.cs, artifact CSharp): The class 'GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageVersionBlockRenderDetailsByIdQueryHandler.cs, artifact CSharp): The class 'GetPageVersionBlockRenderDetailsByIdQueryHandler' hands a query over to the framework in its member 'GetOrderedBlockIds', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.cs, artifact CSharp): The class 'GetPageVersionEntityMicroSummariesByIdRangeQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageVersionSummariesByPageIdQueryHandler.cs, artifact CSharp): The class 'GetPageVersionSummariesByPageIdQueryHandler' hands a query over to the framework in its member 'Query', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetRoleDetailsByRoleCodeQueryHandler.cs, artifact CSharp): The class 'GetRoleDetailsByRoleCodeQueryHandler' hands a query over to the framework in its member 'GetRoleCodesAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUpdateCurrentUserCommandByIdQueryHandler.cs, artifact CSharp): The class 'GetUpdateCurrentUserCommandByIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUpdatePageAccessRuleSetCommandByIdQueryHandler.cs, artifact CSharp): The class 'GetUpdatePageAccessRuleSetCommandByIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUpdatePageCommandByIdQueryHandler.cs, artifact CSharp): The class 'GetUpdatePageCommandByIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.cs, artifact CSharp): The class 'GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUpdatePageDirectoryCommandByIdQueryHandler.cs, artifact CSharp): The class 'GetUpdatePageDirectoryCommandByIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUpdatePageDraftVersionCommandByIdQueryHandler.cs, artifact CSharp): The class 'GetUpdatePageDraftVersionCommandByIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUpdatePageVersionBlockCommandByIdQueryHandler.cs, artifact CSharp): The class 'GetUpdatePageVersionBlockCommandByIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUpdateUserCommandByIdQueryHandler.cs, artifact CSharp): The class 'GetUpdateUserCommandByIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUserDetailsByIdQueryHandler.cs, artifact CSharp): The class 'GetUserDetailsByIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUserMicroSummaryByEmailQueryHandler.cs, artifact CSharp): The class 'GetUserMicroSummaryByEmailQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUserMicroSummaryByIdQueryHandler.cs, artifact CSharp): The class 'GetUserMicroSummaryByIdQueryHandler' hands a query over to the framework in its member 'Query', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUserMicroSummaryByUsernameQueryHandler.cs, artifact CSharp): The class 'GetUserMicroSummaryByUsernameQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUserSummaryByIdQueryHandler.cs, artifact CSharp): The class 'GetUserSummaryByIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit ValidateUserAccountVerificationByEmailQueryHandler.cs, artifact CSharp): The class 'ValidateUserAccountVerificationByEmailQueryHandler' hands a query over to the framework in its member 'RunAdditionalValidationAsync', so it is read as the code around its queries and not as an entity.",
    "Loss (ImageAsset): The class ImageAsset lists IUpdateAuditable first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what ImageAsset inherits from it - properties, possibly the key - the conversion does not see, and ImageAsset is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (ImageAssetGroup): The class ImageAssetGroup lists ICreateAuditable first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what ImageAssetGroup inherits from it - properties, possibly the key - the conversion does not see, and ImageAssetGroup is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (ImageAssetGroupItem): The class ImageAssetGroupItem lists ICreateAuditable first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what ImageAssetGroupItem inherits from it - properties, possibly the key - the conversion does not see, and ImageAssetGroupItem is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (ImageAssetTag): The class ImageAssetTag lists IEntityTag first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what ImageAssetTag inherits from it - properties, possibly the key - the conversion does not see, and ImageAssetTag is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (Page): The class Page lists IEntityAccessRestrictable<PageAccessRule> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Page inherits from it - properties, possibly the key - the conversion does not see, and Page is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (PageAccessRule): The class PageAccessRule lists IEntityAccessRule first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what PageAccessRule inherits from it - properties, possibly the key - the conversion does not see, and PageAccessRule is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (PageDirectory): The class PageDirectory lists IEntityAccessRestrictable<PageDirectoryAccessRule> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what PageDirectory inherits from it - properties, possibly the key - the conversion does not see, and PageDirectory is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (PageDirectoryAccessRule): The class PageDirectoryAccessRule lists IEntityAccessRule first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what PageDirectoryAccessRule inherits from it - properties, possibly the key - the conversion does not see, and PageDirectoryAccessRule is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (PageDirectoryLocale): The class PageDirectoryLocale lists ICreateAuditable first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what PageDirectoryLocale inherits from it - properties, possibly the key - the conversion does not see, and PageDirectoryLocale is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (PageGroup): The class PageGroup lists ICreateAuditable first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what PageGroup inherits from it - properties, possibly the key - the conversion does not see, and PageGroup is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (PageGroupItem): The class PageGroupItem lists ICreateAuditable first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what PageGroupItem inherits from it - properties, possibly the key - the conversion does not see, and PageGroupItem is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (PageTag): The class PageTag lists IEntityTag first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what PageTag inherits from it - properties, possibly the key - the conversion does not see, and PageTag is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (PageVersion): The class PageVersion lists ICreateAuditable first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what PageVersion inherits from it - properties, possibly the key - the conversion does not see, and PageVersion is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (PageVersionBlock): The class PageVersionBlock lists ICreateAuditable first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what PageVersionBlock inherits from it - properties, possibly the key - the conversion does not see, and PageVersionBlock is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (EmailDomain): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (EmailDomain.Name): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (EmailDomain.Name): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (EmailDomain.EmailDomainId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (EmailDomain.NameHash): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (EmailDomain.CreateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (EmailDomain.Users): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (EmailDomain): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (EmailDomain.EmailDomainId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (EmailDomain.Users): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroupItem): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroupItem.ImageAssetId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroupItem.ImageAssetGroupId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroupItem.ImageAsset): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroupItem.ImageAssetGroup): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroupItem.Ordering): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroupItem.CreateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroupItem.CreatorId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroupItem.Creator): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroupItem): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroupItem.ImageAssetId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroupItem.ImageAssetGroupId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroupItem.ImageAsset): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroupItem.ImageAssetGroup): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroupItem.Creator): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroup): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroup.GroupName): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroup.ImageAssetGroupId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroup.GroupName): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroup.ParentImageAssetGroupId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroup.ParentImageAssetGroup): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroup.CreateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroup.CreatorId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroup.Creator): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroup.ImageAssetGroupItems): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroup.ChildImageAssetGroups): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroup): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroup.ImageAssetGroupId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroup.ParentImageAssetGroup): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroup.ImageAssetGroupItems): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroup.ChildImageAssetGroups): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroup.Creator): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.DefaultAnchorLocation): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.FileName): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.FileNameOnDisk): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.Title): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.FileExtension): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.FileName): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.FileNameOnDisk): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.Title): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.FileExtension): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.VerificationToken): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.DefaultAnchorLocation): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.ImageAssetId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.WidthInPixels): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.HeightInPixels): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.FileSizeInBytes): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.FileUpdateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.CreateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.CreatorId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.Creator): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.UpdateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.UpdaterId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.Updater): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.ImageAssetGroupItems): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.ImageAssetTags): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.ImageAssetId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.ImageAssetGroupItems): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.ImageAssetTags): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.Creator): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.Updater): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetTag): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetTag.ImageAssetId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetTag.TagId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetTag.ImageAsset): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetTag.Tag): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetTag.CreateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetTag.CreatorId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetTag.Creator): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetTag): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetTag.ImageAssetId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetTag.TagId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetTag.ImageAsset): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetTag.Tag): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetTag.Creator): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplate): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplate.FileName): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplate.Name): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplate.FullPath): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplate.CustomEntityDefinitionCode): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplate.CustomEntityModelType): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplate.FileName): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplate.Name): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplate.FullPath): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplate.CustomEntityDefinitionCode): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplate.CustomEntityModelType): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplate.PageTemplateId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplate.PageTypeId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplate.Description): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplate.IsArchived): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplate.CreateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplate.UpdateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplate.PageTemplateRegions): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplate.PageVersions): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplate): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplate.PageTemplateId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplate.PageTemplateRegions): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplate.PageVersions): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplateRegion): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplateRegion.Name): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplateRegion.Name): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplateRegion.PageTemplateRegionId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplateRegion.PageTemplateId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplateRegion.PageTemplate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplateRegion.IsCustomEntityRegion): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplateRegion.CreateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplateRegion.UpdateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplateRegion.PageVersionBlocks): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplateRegion): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplateRegion.PageTemplateRegionId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplateRegion.PageTemplate): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplateRegion.PageVersionBlocks): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Locale): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Locale.IETFLanguageTag): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Locale.LocaleName): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Locale.LocaleId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Locale.IETFLanguageTag): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Locale.LocaleName): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Locale.ParentLocaleId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Locale.ParentLocale): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Locale.IsActive): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Locale.ChildLocales): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Locale): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Locale.LocaleId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Locale.ParentLocale): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Locale.ChildLocales): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.CustomEntityDefinitionCode): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.PublishStatusCode): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.UrlPath): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.CustomEntityDefinitionCode): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.PublishStatusCode): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.UrlPath): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.CustomEntityDefinitionCode): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.PublishStatusCode): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.PageId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.PageDirectoryId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.PageDirectory): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.LocaleId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.Locale): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.PageTypeId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.PublishDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.LastPublishDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.AccessRuleViolationActionId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.UserAreaCodeForSignInRedirect): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.UserAreaForSignInRedirect): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.CreateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.CreatorId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.Creator): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.PageGroupItems): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.PageTags): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.PageVersions): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.PagePublishStatusQueries): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.AccessRules): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.PageId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.PageDirectory): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.Locale): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.UserAreaForSignInRedirect): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.PageGroupItems): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.PageTags): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.PageVersions): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.PagePublishStatusQueries): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.AccessRules): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.Creator): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageAccessRule): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageAccessRule.UserAreaCode): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageAccessRule.PageAccessRuleId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageAccessRule.PageId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageAccessRule.Page): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageAccessRule.UserArea): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageAccessRule.RoleId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageAccessRule.Role): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageAccessRule.CreateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageAccessRule.CreatorId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageAccessRule.Creator): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageAccessRule): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageAccessRule.PageAccessRuleId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageAccessRule.Page): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageAccessRule.UserArea): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageAccessRule.Role): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageAccessRule.Creator): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.Name): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.UrlPath): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.PageDirectoryId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.Name): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.UrlPath): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.ParentPageDirectoryId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.ParentPageDirectory): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.AccessRuleViolationActionId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.UserAreaCodeForSignInRedirect): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.UserAreaForSignInRedirect): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.CreateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.CreatorId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.Creator): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.Pages): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.ChildPageDirectories): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.PageDirectoryLocales): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.AccessRules): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.AncestorPageDirectories): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.DescendantPageDirectories): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.PageDirectoryPath): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.PageDirectoryId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.ParentPageDirectory): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.UserAreaForSignInRedirect): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.Pages): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.ChildPageDirectories): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.PageDirectoryLocales): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.AccessRules): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.AncestorPageDirectories): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.DescendantPageDirectories): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.PageDirectoryPath): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.Creator): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryPath): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryPath.PageDirectoryId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryPath.FullUrlPath): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryPath.PageDirectory): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryPath.Depth): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryPath): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryPath.PageDirectoryId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryPath.PageDirectory): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryClosure): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryClosure.AncestorPageDirectoryId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryClosure.DescendantPageDirectoryId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryClosure.AncestorPageDirectory): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryClosure.DescendantPageDirectory): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryClosure.Distance): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryClosure): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryClosure.AncestorPageDirectoryId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryClosure.DescendantPageDirectoryId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryClosure.AncestorPageDirectory): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryClosure.DescendantPageDirectory): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryAccessRule): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryAccessRule.UserAreaCode): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryAccessRule.PageDirectoryAccessRuleId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryAccessRule.PageDirectoryId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryAccessRule.PageDirectory): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryAccessRule.UserArea): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryAccessRule.RoleId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryAccessRule.Role): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryAccessRule.CreateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryAccessRule.CreatorId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryAccessRule.Creator): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryAccessRule): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryAccessRule.PageDirectoryAccessRuleId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryAccessRule.PageDirectory): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryAccessRule.UserArea): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryAccessRule.Role): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryAccessRule.Creator): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryLocale): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryLocale.UrlPath): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryLocale.PageDirectoryLocaleId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryLocale.UrlPath): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryLocale.PageDirectoryId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryLocale.PageDirectory): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryLocale.LocaleId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryLocale.Locale): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryLocale.CreateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryLocale.CreatorId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryLocale.Creator): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryLocale): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryLocale.PageDirectoryLocaleId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryLocale.PageDirectory): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryLocale.Locale): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryLocale.Creator): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockTypeTemplate): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockTypeTemplate.Name): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockTypeTemplate.FileName): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockTypeTemplate.Name): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockTypeTemplate.FileName): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockTypeTemplate.PageBlockTypeTemplateId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockTypeTemplate.PageBlockTypeId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockTypeTemplate.PageBlockType): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockTypeTemplate.Description): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockTypeTemplate.CreateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockTypeTemplate): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockTypeTemplate.PageBlockTypeTemplateId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockTypeTemplate.PageBlockType): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockType): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockType.Name): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockType.FileName): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockType.Name): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockType.FileName): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockType.PageBlockTypeId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockType.Description): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockType.IsArchived): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockType.CreateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockType.UpdateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockType.PageBlockTemplates): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockType.PageVersionBlocks): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockType): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockType.PageBlockTypeId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockType.PageBlockTemplates): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockType.PageVersionBlocks): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroupItem): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroupItem.PageId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroupItem.PageGroupId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroupItem.Page): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroupItem.PageGroup): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroupItem.Ordering): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroupItem.CreateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroupItem.CreatorId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroupItem.Creator): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroupItem): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroupItem.PageId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroupItem.PageGroupId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroupItem.Page): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroupItem.PageGroup): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroupItem.Creator): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroup): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroup.ParentGroupId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroup.GroupName): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroup.GroupName): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroup.ParentGroupId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroup.PageGroupId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroup.ParentPageGroup): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroup.CreateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroup.CreatorId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroup.Creator): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroup.PageGroupItems): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroup.ChildPageGroups): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroup): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroup.PageGroupId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroup.ParentPageGroup): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroup.PageGroupItems): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroup.ChildPageGroups): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroup.Creator): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTag): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTag.PageId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTag.TagId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTag.Page): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTag.Tag): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTag.CreateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTag.CreatorId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTag.Creator): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTag): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTag.PageId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTag.TagId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTag.Page): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTag.Tag): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTag.Creator): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.Title): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.MetaDescription): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.OpenGraphTitle): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.Title): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.MetaDescription): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.OpenGraphTitle): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.PageVersionId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.PageId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.Page): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.PageTemplateId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.PageTemplate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.DisplayVersion): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.WorkFlowStatusId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.ExcludeFromSitemap): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.OpenGraphDescription): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.OpenGraphImageId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.OpenGraphImageAsset): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.CreateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.CreatorId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.Creator): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.PagePublishStatusQueries): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.PageVersionBlocks): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.PageVersionId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.Page): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.PageTemplate): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.OpenGraphImageAsset): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.PagePublishStatusQueries): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.PageVersionBlocks): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.Creator): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersionBlock): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersionBlock.SerializedData): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersionBlock.PageVersionBlockId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersionBlock.PageVersionId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersionBlock.PageVersion): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersionBlock.PageTemplateRegionId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersionBlock.PageTemplateRegion): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersionBlock.PageBlockTypeId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersionBlock.PageBlockType): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersionBlock.Ordering): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersionBlock.PageBlockTypeTemplateId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersionBlock.PageBlockTypeTemplate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersionBlock.CreateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersionBlock.CreatorId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersionBlock.Creator): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersionBlock.UpdateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersionBlock): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersionBlock.PageVersionBlockId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersionBlock.PageVersion): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersionBlock.PageTemplateRegion): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersionBlock.PageBlockType): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersionBlock.PageBlockTypeTemplate): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersionBlock.Creator): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PagePublishStatusQuery): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PagePublishStatusQuery.PageId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PagePublishStatusQuery.PublishStatusQueryId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PagePublishStatusQuery.PageVersionId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PagePublishStatusQuery.Page): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PagePublishStatusQuery.PageVersion): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PagePublishStatusQuery): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PagePublishStatusQuery.PageId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PagePublishStatusQuery.PublishStatusQueryId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PagePublishStatusQuery.Page): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PagePublishStatusQuery.PageVersion): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Permission): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Permission.PermissionCode): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Permission.PermissionId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Permission.EntityDefinitionCode): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Permission.RolePermissions): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Permission): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Permission.PermissionId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Permission.RolePermissions): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Role): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Role.Title): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Role.Title): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Role.RoleId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Role.RoleCode): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Role.UserAreaCode): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Role.UserArea): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Role.RolePermissions): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Role.PageAccessRules): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Role.PageDirectoryAccessRules): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Role): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Role.RoleId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Role.UserArea): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Role.RolePermissions): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Role.PageAccessRules): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Role.PageDirectoryAccessRules): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RolePermission): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RolePermission.RoleId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RolePermission.PermissionId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RolePermission.Role): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RolePermission.Permission): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RolePermission): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RolePermission.RoleId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RolePermission.PermissionId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RolePermission.Role): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RolePermission.Permission): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Tag): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Tag.TagText): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Tag.TagText): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Tag.TagId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Tag.CreateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Tag): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Tag.TagId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.FirstName): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.LastName): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.DisplayName): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.Email): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.UniqueEmail): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.Username): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.UniqueUsername): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.FirstName): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.LastName): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.DisplayName): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.Email): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.UniqueEmail): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.Username): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.UniqueUsername): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.UserAreaCode): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.SecurityStamp): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.UserId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.EmailDomainId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.EmailDomain): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.Password): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.PasswordHashVersion): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.DeletedDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.DeactivatedDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.LastPasswordChangeDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.LastSignInDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.PreviousSignInDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.RequirePasswordChange): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.RoleId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.Role): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.UserArea): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.IsSystemAccount): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.AccountVerifiedDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.CreateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.CreatorId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.Creator): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.UserId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.EmailDomain): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.Role): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.UserArea): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.Creator): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserArea): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserArea.Name): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserArea.UserAreaCode): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserArea.Name): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserArea.Users): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserArea.PageAccessRules): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserArea.PageDirectoryAccessRules): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserArea): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserArea.UserAreaCode): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserArea.Users): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserArea.PageAccessRules): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserArea.PageDirectoryAccessRules): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Convention (query GetUserAsync, unit AuthenticateUserCredentialsQueryHandler.cs, artifact CSharpQuery): FirstOrDefaultAsync() is carried as Take(1), which selects the same row; that the caller receives it as a single value rather than as a list of one is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query Query, unit GetAllPageBlockTypeSummariesQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query ExecuteAsync, unit GetAllPageDirectoryRoutesQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query ExecuteAsync, unit GetAllPageDirectoryRoutesQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query ExecuteAsync02, unit GetAllPageGroupMicroSummariesQueryHandler.cs, artifact CSharpQuery): The projection 'new PageGroupMicroSummary()\n            {\n                Name = g.GroupName,\n                PageGroupId = g.PageGroupId,\n                ParentGroupId = g.ParentGroupId\n            }' is not a shape the query representation carries; the whole entity is materialized instead.",
    "Loss (query ExecuteAsync03, unit GetAllPageGroupSummariesQueryHandler.cs, artifact CSharpQuery): The projection 'new PageGroupSummaryQueryModel()\n            {\n                PageGroup = g,\n                Creator = g.Creator,\n                NumPages = g\n                    .PageGroupItems\n                    .Count()\n            }' is not a shape the query representation carries; the whole entity is materialized instead.",
    "Loss (query ExecuteAsync05, unit GetPageAccessRuleSetDetailsByPageIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Convention (query ExecuteAsync05, unit GetPageAccessRuleSetDetailsByPageIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query MapInheritedRules, unit GetPageAccessRuleSetDetailsByPageIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query MapInheritedRules, unit GetPageAccessRuleSetDetailsByPageIdQueryHandler.cs, artifact CSharpQuery): The query calls ThenInclude(), which the query representation does not carry; the call was left out.",
    "Loss (query MapInheritedRules, unit GetPageAccessRuleSetDetailsByPageIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query MapInheritedRules, unit GetPageAccessRuleSetDetailsByPageIdQueryHandler.cs, artifact CSharpQuery): The query calls ThenInclude(), which the query representation does not carry; the call was left out.",
    "Loss (query GetPageVersionByIdAsync, unit GetPageDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query GetPageVersionByIdAsync, unit GetPageDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query GetPageVersionByIdAsync, unit GetPageDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query GetPageVersionByIdAsync, unit GetPageDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls ThenInclude(), which the query representation does not carry; the call was left out.",
    "Loss (query GetPageVersionByIdAsync, unit GetPageDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query GetPageVersionByIdAsync, unit GetPageDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls ThenInclude(), which the query representation does not carry; the call was left out.",
    "Loss (query GetPageVersionByIdAsync, unit GetPageDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls ThenInclude(), which the query representation does not carry; the call was left out.",
    "Loss (query GetPageVersionByIdAsync, unit GetPageDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query GetPageVersionByIdAsync, unit GetPageDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls ThenInclude(), which the query representation does not carry; the call was left out.",
    "Loss (query GetPageVersionByIdAsync, unit GetPageDetailsByIdQueryHandler.cs, artifact CSharpQuery): The ordering key 'g.WorkFlowStatusId == (int)WorkFlowStatus.Draft' is not a column, an aggregate or an expression the query representation carries, and was dropped.",
    "Loss (query GetPageVersionByIdAsync, unit GetPageDetailsByIdQueryHandler.cs, artifact CSharpQuery): The ordering key 'g.WorkFlowStatusId == (int)WorkFlowStatus.Published' is not a column, an aggregate or an expression the query representation carries, and was dropped.",
    "Convention (query GetPageVersionByIdAsync, unit GetPageDetailsByIdQueryHandler.cs, artifact CSharpQuery): FirstOrDefaultAsync() is carried as Take(1), which selects the same row; that the caller receives it as a single value rather than as a list of one is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query ExecuteAsync06, unit GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Convention (query ExecuteAsync06, unit GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query MapInheritedRules02, unit GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query MapInheritedRules02, unit GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.cs, artifact CSharpQuery): The query calls ThenInclude(), which the query representation does not carry; the call was left out.",
    "Loss (query MapInheritedRules02, unit GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query MapInheritedRules02, unit GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.cs, artifact CSharpQuery): The query calls ThenInclude(), which the query representation does not carry; the call was left out.",
    "Loss (query ExecuteAsync07, unit GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.cs, artifact CSharpQuery): The projection 'new RootEntityMicroSummary()\n            {\n                RootEntityId = d.PageDirectoryId,\n                RootEntityTitle = d.Name ?? d.UrlPath,\n                EntityDefinitionName = definition.Name,\n                EntityDefinitionCode = definition.EntityDefinitionCode\n            }' is not a shape the query representation carries; the whole entity is materialized instead.",
    "Loss (query ExecuteAsync07, unit GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.cs, artifact CSharpQuery): The query calls ToDictionaryAsync(), which the query representation does not carry; the call was left out.",
    "Loss (query ExecuteAsync08, unit GetPageDirectoryTreeQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query ExecuteAsync08, unit GetPageDirectoryTreeQueryHandler.cs, artifact CSharpQuery): The projection 'new PageDirectoryTreeNodeQueryModel()\n               {\n                   Creator = d.Creator,\n                   PageDirectory = d,\n                   NumPages = d.Pages.Count()\n               }' is not a shape the query representation carries; the whole entity is materialized instead.",
    "Loss (query QueryPageAsync, unit GetPageRenderDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query QueryPageAsync, unit GetPageRenderDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query QueryPageAsync, unit GetPageRenderDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query QueryPageAsync, unit GetPageRenderDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls ThenInclude(), which the query representation does not carry; the call was left out.",
    "Convention (query QueryPageAsync, unit GetPageRenderDetailsByIdQueryHandler.cs, artifact CSharpQuery): FirstOrDefaultAsync() is carried as Take(1), which selects the same row; that the caller receives it as a single value rather than as a list of one is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query QueryPageAsync, unit GetPageRenderDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query reads 'pageVersionId', a local the member computes before the query as 'query.PageVersionId.Value'; the generated method takes it as a parameter, so its caller computes the value.",
    "Loss (query QueryPageAsync, unit GetPageRenderDetailsByIdQueryHandler.cs, artifact CSharpQuery): The member runs 'if (!query.PageVersionId.HasValue) { throw new Exception(\"A PageVersionId mus...' before the query, which may return or throw without running it; the generated method holds the query alone, so its caller keeps that condition.",
    "Loss (query QueryPageAsync, unit GetPageRenderDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query stands under 'if (query.PublishStatus == PublishStatusQuery.SpecificVersion)', which the generated method does not hold; its caller decides whether the query runs.",
    "Loss (query QueryPageAsync02, unit GetPageRenderSummaryByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Convention (query QueryPageAsync02, unit GetPageRenderSummaryByIdQueryHandler.cs, artifact CSharpQuery): FirstOrDefaultAsync() is carried as Take(1), which selects the same row; that the caller receives it as a single value rather than as a list of one is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query QueryPageAsync02, unit GetPageRenderSummaryByIdQueryHandler.cs, artifact CSharpQuery): The query reads 'pageVersionId', a local the member computes before the query as 'query.PageVersionId.Value'; the generated method takes it as a parameter, so its caller computes the value.",
    "Loss (query QueryPageAsync02, unit GetPageRenderSummaryByIdQueryHandler.cs, artifact CSharpQuery): The member runs 'if (!query.PageVersionId.HasValue) { throw new Exception(\"A PageVersionId mus...' before the query, which may return or throw without running it; the generated method holds the query alone, so its caller keeps that condition.",
    "Loss (query QueryPageAsync02, unit GetPageRenderSummaryByIdQueryHandler.cs, artifact CSharpQuery): The query stands under 'if (query.PublishStatus == PublishStatusQuery.SpecificVersion)', which the generated method does not hold; its caller decides whether the query runs.",
    "Loss (query GetPagesAsync, unit GetPageRouteLookupQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query GetPageVersionsAsync, unit GetPageRouteLookupQueryHandler.cs, artifact CSharpQuery): The projection 'new PageVersionQueryResult()\n            {\n                PageId = v.PageId,\n                PageVersionId = v.PageVersionId,\n                Title = v.Title,\n                WorkFlowStatusId = v.WorkFlowStatusId,\n                CreateDate = v.CreateDate,\n                ExcludeFromSitemap = v.ExcludeFromSitemap,\n                PageTemplateId = v.PageTemplateId,\n            }' is not a shape the query representation carries; the whole entity is materialized instead.",
    "Loss (query GetPageTemplatesAsync, unit GetPageRouteLookupQueryHandler.cs, artifact CSharpQuery): The projection 'new PageTemplateQueryResult()\n            {\n                PageTemplateId = t.PageTemplateId,\n                HasPageRegions = t.PageTemplateRegions.Any(s => !s.IsCustomEntityRegion),\n                HasCustomEntityRegions = t.PageTemplateRegions.Any(s => s.IsCustomEntityRegion)\n            }' is not a shape the query representation carries; the whole entity is materialized instead.",
    "Loss (query GetPageTemplatesAsync, unit GetPageRouteLookupQueryHandler.cs, artifact CSharpQuery): The query calls ToDictionaryAsync(), which the query representation does not carry; the call was left out.",
    "Loss (query QueryPages, unit GetPageSummariesByIdRangeQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query QueryPages, unit GetPageSummariesByIdRangeQueryHandler.cs, artifact CSharpQuery): The query calls ThenInclude(), which the query representation does not carry; the call was left out.",
    "Loss (query QueryPages, unit GetPageSummariesByIdRangeQueryHandler.cs, artifact CSharpQuery): The projected expression 'p.Page' uses 'p.Page', a navigation of the entity rather than a column, which no operand of the query representation stands for, and was dropped.",
    "Loss (query QueryPages, unit GetPageSummariesByIdRangeQueryHandler.cs, artifact CSharpQuery): The query reads 'publishStatusQueryId', a local the member computes before the query as '(short)PublishStatusQuery.Latest'; the generated method takes it as a parameter, so its caller computes the value.",
    "Loss (query ExecuteAsync09, unit GetPageTemplateDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Convention (query ExecuteAsync09, unit GetPageTemplateDetailsByIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query ExecuteAsync10, unit GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.cs, artifact CSharpQuery): The projection 'new ChildEntityMicroSummary()\n            {\n                ChildEntityId = m.PageVersionBlockId,\n                RootEntityId = m.PageVersion.PageId,\n                RootEntityTitle = m.PageVersion.Title,\n                EntityDefinitionCode = definition.EntityDefinitionCode,\n                EntityDefinitionName = definition.Name,\n                IsPreviousVersion = m.PageVersion.PagePublishStatusQueries.Count == 0\n            }' is not a shape the query representation carries; the whole entity is materialized instead.",
    "Loss (query ExecuteAsync10, unit GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.cs, artifact CSharpQuery): The query calls ToDictionaryAsync(), which the query representation does not carry; the call was left out.",
    "Loss (query ExecuteAsync11, unit GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.cs, artifact CSharpQuery): The projection 'new ChildEntityMicroSummary()\n            {\n                ChildEntityId = v.PageVersionId,\n                RootEntityId = v.PageId,\n                RootEntityTitle = v.Title,\n                EntityDefinitionCode = definition.EntityDefinitionCode,\n                EntityDefinitionName = definition.Name,\n                IsPreviousVersion = v.PagePublishStatusQueries.Count == 0 // not draft or latest published version\n            }' is not a shape the query representation carries; the whole entity is materialized instead.",
    "Loss (query ExecuteAsync11, unit GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.cs, artifact CSharpQuery): The query calls ToDictionaryAsync(), which the query representation does not carry; the call was left out.",
    "Loss (query Query02, unit GetPageVersionSummariesByPageIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query Query02, unit GetPageVersionSummariesByPageIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query Query02, unit GetPageVersionSummariesByPageIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query Query02, unit GetPageVersionSummariesByPageIdQueryHandler.cs, artifact CSharpQuery): The ordering key 'v.WorkFlowStatusId == (int)WorkFlowStatus.Draft' is not a column, an aggregate or an expression the query representation carries, and was dropped.",
    "Loss (query GetRoleCodesAsync, unit GetRoleDetailsByRoleCodeQueryHandler.cs, artifact CSharpQuery): The query calls ToDictionaryAsync(), which the query representation does not carry; the call was left out.",
    "Loss (query ExecuteAsync12, unit GetUpdateCurrentUserCommandByIdQueryHandler.cs, artifact CSharpQuery): The projection 'new UpdateCurrentUserCommand()\n            {\n                Email = u.Email,\n                FirstName = u.FirstName,\n                LastName = u.LastName\n            }' is not a shape the query representation carries; the whole entity is materialized instead.",
    "Convention (query ExecuteAsync12, unit GetUpdateCurrentUserCommandByIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query ExecuteAsync12, unit GetUpdateCurrentUserCommandByIdQueryHandler.cs, artifact CSharpQuery): The query reads 'userId', a local the member computes before the query as 'executionContext.UserContext.UserId.Value'; the generated method takes it as a parameter, so its caller computes the value.",
    "Loss (query ExecuteAsync12, unit GetUpdateCurrentUserCommandByIdQueryHandler.cs, artifact CSharpQuery): The member runs 'if (!executionContext.UserContext.UserId.HasValue) { return null; }' before the query, which may return or throw without running it; the generated method holds the query alone, so its caller keeps that condition.",
    "Loss (query ExecuteAsync13, unit GetUpdatePageAccessRuleSetCommandByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Convention (query ExecuteAsync13, unit GetUpdatePageAccessRuleSetCommandByIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query ExecuteAsync14, unit GetUpdatePageCommandByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query ExecuteAsync14, unit GetUpdatePageCommandByIdQueryHandler.cs, artifact CSharpQuery): The query calls ThenInclude(), which the query representation does not carry; the call was left out.",
    "Convention (query ExecuteAsync14, unit GetUpdatePageCommandByIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query ExecuteAsync15, unit GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Convention (query ExecuteAsync15, unit GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Convention (query ExecuteAsync16, unit GetUpdatePageDirectoryCommandByIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query ExecuteAsync17, unit GetUpdatePageDraftVersionCommandByIdQueryHandler.cs, artifact CSharpQuery): The projection 'new UpdatePageDraftVersionCommand\n            {\n                MetaDescription = v.MetaDescription,\n                OpenGraphDescription = v.OpenGraphDescription,\n                OpenGraphImageId = v.OpenGraphImageId,\n                OpenGraphTitle = v.OpenGraphTitle,\n                PageId = v.PageId,\n                ShowInSiteMap = !v.ExcludeFromSitemap,\n                Title = v.Title\n            }' is not a shape the query representation carries; the whole entity is materialized instead.",
    "Convention (query ExecuteAsync17, unit GetUpdatePageDraftVersionCommandByIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query ExecuteAsync17, unit GetUpdatePageDraftVersionCommandByIdQueryHandler.cs, artifact CSharpQuery): The query reads 'draft', a local the member computes before the query as '(int)WorkFlowStatus.Draft'; the generated method takes it as a parameter, so its caller computes the value.",
    "Loss (query ExecuteAsync18, unit GetUpdatePageVersionBlockCommandByIdQueryHandler.cs, artifact CSharpQuery): The projected expression 'b' is not a column, an aggregate or an expression the query representation carries, and was dropped.",
    "Convention (query ExecuteAsync18, unit GetUpdatePageVersionBlockCommandByIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Convention (query ExecuteAsync19, unit GetUpdateUserCommandByIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query ExecuteAsync20, unit GetUserDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query ExecuteAsync20, unit GetUserDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Convention (query ExecuteAsync20, unit GetUserDetailsByIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Convention (query ExecuteAsync21, unit GetUserMicroSummaryByEmailQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query ExecuteAsync21, unit GetUserMicroSummaryByEmailQueryHandler.cs, artifact CSharpQuery): The query reads 'email', a local the member computes before the query as '_userDataFormatter.NormalizeEmail(query.UserAreaCode, query.Email)'; the generated method takes it as a parameter, so its caller computes the value.",
    "Loss (query ExecuteAsync21, unit GetUserMicroSummaryByEmailQueryHandler.cs, artifact CSharpQuery): The member runs 'if (string.IsNullOrWhiteSpace(query.Email)) { return null; }' before the query, which may return or throw without running it; the generated method holds the query alone, so its caller keeps that condition.",
    "Loss (query ExecuteAsync21, unit GetUserMicroSummaryByEmailQueryHandler.cs, artifact CSharpQuery): The member runs 'if (email == null) { return null; }' before the query, which may return or throw without running it; the generated method holds the query alone, so its caller keeps that condition.",
    "Convention (query ExecuteAsync22, unit GetUserMicroSummaryByUsernameQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query ExecuteAsync22, unit GetUserMicroSummaryByUsernameQueryHandler.cs, artifact CSharpQuery): The query reads 'uniqueUsername', a local the member computes before the query as '_userDataFormatter.UniquifyUsername(query.UserAreaCode, query.Username)'; the generated method takes it as a parameter, so its caller computes the value.",
    "Loss (query ExecuteAsync22, unit GetUserMicroSummaryByUsernameQueryHandler.cs, artifact CSharpQuery): The member runs 'if (string.IsNullOrWhiteSpace(query.Username)) { return null; }' before the query, which may return or throw without running it; the generated method holds the query alone, so its caller keeps that condition.",
    "Loss (query ExecuteAsync22, unit GetUserMicroSummaryByUsernameQueryHandler.cs, artifact CSharpQuery): The member runs 'if (uniqueUsername == null) { return null; }' before the query, which may return or throw without running it; the generated method holds the query alone, so its caller keeps that condition.",
    "Loss (query ExecuteAsync23, unit GetUserSummaryByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query ExecuteAsync23, unit GetUserSummaryByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Convention (query ExecuteAsync23, unit GetUserSummaryByIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Convention (query RunAdditionalValidationAsync, unit ValidateUserAccountVerificationByEmailQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query RunAdditionalValidationAsync, unit ValidateUserAccountVerificationByEmailQueryHandler.cs, artifact CSharpQuery): The query reads 'userId', a local the member computes before the query as 'tokenResult.Data.UserId'; the generated method takes it as a parameter, so its caller computes the value.",
    "Loss (query RunAdditionalValidationAsync, unit ValidateUserAccountVerificationByEmailQueryHandler.cs, artifact CSharpQuery): The member runs 'if (tokenResult == null) { throw new InvalidUserAccountVerificationRequestExc...' before the query, which may return or throw without running it; the generated method holds the query alone, so its caller keeps that condition.",
    "Loss (query RunAdditionalValidationAsync, unit ValidateUserAccountVerificationByEmailQueryHandler.cs, artifact CSharpQuery): The member runs 'if (!tokenResult.IsSuccess) { return; }' before the query, which may return or throw without running it; the generated method holds the query alone, so its caller keeps that condition.",
    "Loss (query RunAdditionalValidationAsync, unit ValidateUserAccountVerificationByEmailQueryHandler.cs, artifact CSharpQuery): The member runs 'if (tokenResult.Data.UserAreaCode != query.UserAreaCode) { throw new InvalidU...' before the query, which may return or throw without running it; the generated method holds the query alone, so its caller keeps that condition."
  ]
}
```
