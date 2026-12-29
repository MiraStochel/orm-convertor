FILE: EmailDomain.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// A domain used as part of an email address i.e. the part after the '@'.
/// </summary>
public class EmailDomain
{
    public virtual int EmailDomainId { get; set; }

    public virtual string Name { get; set; } = string.Empty;

    public virtual byte[] NameHash { get; set; } = [];

    public virtual DateTime CreateDate { get; set; }

    public virtual ICollection<User> Users { get; set; } = new HashSet<User>();
}
```

FILE: ImageAsset.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Represents an image file that has been uploaded to the CMS.
/// </summary>
public class ImageAsset
{
    public virtual int ImageAssetId { get; set; }

    public virtual string FileName { get; set; } = string.Empty;

    public virtual string FileNameOnDisk { get; set; } = string.Empty;

    public virtual string FileExtension { get; set; } = string.Empty;

    public virtual string VerificationToken { get; set; } = string.Empty;

    public virtual int WidthInPixels { get; set; }

    public virtual int HeightInPixels { get; set; }

    /// <summary>
    /// Stored in the column ImageCropAnchorLocationId.
    /// </summary>
    public virtual int? DefaultAnchorLocation { get; set; }

    public virtual string Title { get; set; } = string.Empty;

    public virtual long FileSizeInBytes { get; set; }

    public virtual DateTime FileUpdateDate { get; set; }

    public virtual DateTime CreateDate { get; set; }

    public virtual int CreatorId { get; set; }

    public virtual User Creator { get; set; } = null!;

    public virtual DateTime UpdateDate { get; set; }

    public virtual int UpdaterId { get; set; }

    public virtual User Updater { get; set; } = null!;

    public virtual ICollection<ImageAssetGroupItem> ImageAssetGroupItems { get; set; } = new HashSet<ImageAssetGroupItem>();

    public virtual ICollection<ImageAssetTag> ImageAssetTags { get; set; } = new HashSet<ImageAssetTag>();
}
```

FILE: ImageAssetGroup.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class ImageAssetGroup
{
    public virtual int ImageAssetGroupId { get; set; }

    public virtual string GroupName { get; set; } = string.Empty;

    public virtual int? ParentImageAssetGroupId { get; set; }

    public virtual ImageAssetGroup? ParentImageAssetGroup { get; set; }

    public virtual DateTime CreateDate { get; set; }

    public virtual int CreatorId { get; set; }

    public virtual User Creator { get; set; } = null!;

    public virtual ICollection<ImageAssetGroupItem> ImageAssetGroupItems { get; set; } = new HashSet<ImageAssetGroupItem>();

    public virtual ICollection<ImageAssetGroup> ChildImageAssetGroups { get; set; } = new HashSet<ImageAssetGroup>();
}
```

FILE: ImageAssetGroupItem.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class ImageAssetGroupItem
{
    public virtual int ImageAssetId { get; set; }

    public virtual ImageAsset ImageAsset { get; set; } = null!;

    public virtual int ImageAssetGroupId { get; set; }

    public virtual ImageAssetGroup ImageAssetGroup { get; set; } = null!;

    public virtual int Ordering { get; set; }

    public virtual DateTime CreateDate { get; set; }

    public virtual int CreatorId { get; set; }

    public virtual User Creator { get; set; } = null!;

    public override bool Equals(object? obj)
    {
        return obj is ImageAssetGroupItem other
            && ImageAssetId == other.ImageAssetId
            && ImageAssetGroupId == other.ImageAssetGroupId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(ImageAssetId, ImageAssetGroupId);
    }
}
```

FILE: ImageAssetTag.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class ImageAssetTag
{
    public virtual int ImageAssetId { get; set; }

    public virtual ImageAsset ImageAsset { get; set; } = null!;

    public virtual int TagId { get; set; }

    public virtual Tag Tag { get; set; } = null!;

    public virtual DateTime CreateDate { get; set; }

    public virtual int CreatorId { get; set; }

    public virtual User Creator { get; set; } = null!;

    public override bool Equals(object? obj)
    {
        return obj is ImageAssetTag other
            && ImageAssetId == other.ImageAssetId
            && TagId == other.TagId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(ImageAssetId, TagId);
    }
}
```

FILE: Locale.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class Locale
{
    public virtual int LocaleId { get; set; }

    public virtual int? ParentLocaleId { get; set; }

    public virtual Locale? ParentLocale { get; set; }

    public virtual string IETFLanguageTag { get; set; } = string.Empty;

    public virtual string LocaleName { get; set; } = string.Empty;

    public virtual bool IsActive { get; set; }

    public virtual ICollection<Locale> ChildLocales { get; set; } = new HashSet<Locale>();
}
```

FILE: Page.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Pages represent the dynamically navigable pages of your website.
/// </summary>
public class Page
{
    public virtual int PageId { get; set; }

    public virtual int PageDirectoryId { get; set; }

    public virtual PageDirectory PageDirectory { get; set; } = null!;

    public virtual int? LocaleId { get; set; }

    public virtual Locale? Locale { get; set; }

    public virtual string UrlPath { get; set; } = string.Empty;

    public virtual int PageTypeId { get; set; }

    public virtual string? CustomEntityDefinitionCode { get; set; }

    public virtual string PublishStatusCode { get; set; } = string.Empty;

    public virtual DateTime? PublishDate { get; set; }

    public virtual DateTime? LastPublishDate { get; set; }

    public virtual int AccessRuleViolationActionId { get; set; }

    public virtual string? UserAreaCodeForSignInRedirect { get; set; }

    public virtual UserArea? UserAreaForSignInRedirect { get; set; }

    public virtual DateTime CreateDate { get; set; }

    public virtual int CreatorId { get; set; }

    public virtual User Creator { get; set; } = null!;

    public virtual ICollection<PageGroupItem> PageGroupItems { get; set; } = new HashSet<PageGroupItem>();

    public virtual ICollection<PageTag> PageTags { get; set; } = new HashSet<PageTag>();

    public virtual ICollection<PageVersion> PageVersions { get; set; } = new HashSet<PageVersion>();

    public virtual ICollection<PagePublishStatusQuery> PagePublishStatusQueries { get; set; } = new HashSet<PagePublishStatusQuery>();

    public virtual ICollection<PageAccessRule> AccessRules { get; set; } = new HashSet<PageAccessRule>();

    public virtual int GetId()
    {
        return PageId;
    }
}
```

FILE: PageAccessRule.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Access rule defined at the page level.
/// </summary>
public class PageAccessRule
{
    public virtual int PageAccessRuleId { get; set; }

    public virtual int PageId { get; set; }

    public virtual Page Page { get; set; } = null!;

    public virtual string UserAreaCode { get; set; } = string.Empty;

    public virtual UserArea UserArea { get; set; } = null!;

    public virtual int? RoleId { get; set; }

    public virtual Role? Role { get; set; }

    public virtual DateTime CreateDate { get; set; }

    public virtual int CreatorId { get; set; }

    public virtual User Creator { get; set; } = null!;

    public virtual int GetId()
    {
        return PageAccessRuleId;
    }
}
```

FILE: PageBlockType.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Page block types represent a type of content that can be inserted into a content
/// region of a page.
/// </summary>
public class PageBlockType
{
    public virtual int PageBlockTypeId { get; set; }

    public virtual string Name { get; set; } = string.Empty;

    public virtual string? Description { get; set; }

    public virtual string FileName { get; set; } = string.Empty;

    public virtual bool IsArchived { get; set; }

    public virtual DateTime CreateDate { get; set; }

    public virtual DateTime UpdateDate { get; set; }

    public virtual ICollection<PageBlockTypeTemplate> PageBlockTemplates { get; set; } = new HashSet<PageBlockTypeTemplate>();

    public virtual ICollection<PageVersionBlock> PageVersionBlocks { get; set; } = new HashSet<PageVersionBlock>();
}
```

FILE: PageBlockTypeTemplate.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// An optional display template of a page block type.
/// </summary>
public class PageBlockTypeTemplate
{
    public virtual int PageBlockTypeTemplateId { get; set; }

    public virtual int PageBlockTypeId { get; set; }

    public virtual PageBlockType PageBlockType { get; set; } = null!;

    public virtual string Name { get; set; } = string.Empty;

    public virtual string? Description { get; set; }

    public virtual string FileName { get; set; } = string.Empty;

    public virtual DateTime CreateDate { get; set; }
}
```

FILE: PageDirectory.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Represents a folder in the dynamic web page heirarchy. There is always a
/// single root directory.
/// </summary>
public class PageDirectory
{
    public virtual int PageDirectoryId { get; set; }

    public virtual int? ParentPageDirectoryId { get; set; }

    public virtual PageDirectory? ParentPageDirectory { get; set; }

    public virtual string? Name { get; set; }

    public virtual string UrlPath { get; set; } = string.Empty;

    public virtual int AccessRuleViolationActionId { get; set; }

    public virtual string? UserAreaCodeForSignInRedirect { get; set; }

    public virtual UserArea? UserAreaForSignInRedirect { get; set; }

    public virtual DateTime CreateDate { get; set; }

    public virtual int CreatorId { get; set; }

    public virtual User Creator { get; set; } = null!;

    public virtual ICollection<Page> Pages { get; set; } = new HashSet<Page>();

    public virtual ICollection<PageDirectory> ChildPageDirectories { get; set; } = new HashSet<PageDirectory>();

    public virtual ICollection<PageDirectoryLocale> PageDirectoryLocales { get; set; } = new HashSet<PageDirectoryLocale>();

    public virtual ICollection<PageDirectoryAccessRule> AccessRules { get; set; } = new HashSet<PageDirectoryAccessRule>();

    /// <summary>
    /// Closure records where this directory is the descendant.
    /// </summary>
    public virtual ICollection<PageDirectoryClosure> AncestorPageDirectories { get; set; } = new HashSet<PageDirectoryClosure>();

    /// <summary>
    /// Closure records where this directory is the ancestor.
    /// </summary>
    public virtual ICollection<PageDirectoryClosure> DescendantPageDirectories { get; set; } = new HashSet<PageDirectoryClosure>();

    public virtual PageDirectoryPath PageDirectoryPath { get; set; } = null!;

    public virtual int GetId()
    {
        return PageDirectoryId;
    }
}
```

FILE: PageDirectoryAccessRule.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Access rule defined at the page directory level.
/// </summary>
public class PageDirectoryAccessRule
{
    public virtual int PageDirectoryAccessRuleId { get; set; }

    public virtual int PageDirectoryId { get; set; }

    public virtual PageDirectory PageDirectory { get; set; } = null!;

    public virtual string UserAreaCode { get; set; } = string.Empty;

    public virtual UserArea UserArea { get; set; } = null!;

    public virtual int? RoleId { get; set; }

    public virtual Role? Role { get; set; }

    public virtual DateTime CreateDate { get; set; }

    public virtual int CreatorId { get; set; }

    public virtual User Creator { get; set; } = null!;

    public virtual int GetId()
    {
        return PageDirectoryAccessRuleId;
    }
}
```

FILE: PageDirectoryClosure.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// A "closure table" for the page directory heirarchy that connects every page
/// directory with each of it's ancestor directories, including itself.
/// </summary>
public class PageDirectoryClosure
{
    public virtual int AncestorPageDirectoryId { get; set; }

    public virtual PageDirectory AncestorPageDirectory { get; set; } = null!;

    public virtual int DescendantPageDirectoryId { get; set; }

    public virtual PageDirectory DescendantPageDirectory { get; set; } = null!;

    public virtual int Distance { get; set; }

    public override bool Equals(object? obj)
    {
        return obj is PageDirectoryClosure other
            && AncestorPageDirectoryId == other.AncestorPageDirectoryId
            && DescendantPageDirectoryId == other.DescendantPageDirectoryId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(AncestorPageDirectoryId, DescendantPageDirectoryId);
    }
}
```

FILE: PageDirectoryLocale.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageDirectoryLocale
{
    public virtual int PageDirectoryLocaleId { get; set; }

    public virtual int PageDirectoryId { get; set; }

    public virtual PageDirectory PageDirectory { get; set; } = null!;

    public virtual int LocaleId { get; set; }

    public virtual Locale Locale { get; set; } = null!;

    public virtual string UrlPath { get; set; } = string.Empty;

    public virtual DateTime CreateDate { get; set; }

    public virtual int CreatorId { get; set; }

    public virtual User Creator { get; set; } = null!;
}
```

FILE: PageDirectoryPath.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Information about the full directory path and it's position in the directory
/// heirachy.
/// </summary>
public class PageDirectoryPath
{
    public virtual int PageDirectoryId { get; set; }

    public virtual PageDirectory PageDirectory { get; set; } = null!;

    public virtual int Depth { get; set; }

    public virtual string FullUrlPath { get; set; } = string.Empty;
}
```

FILE: PageGroup.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageGroup
{
    public virtual int PageGroupId { get; set; }

    public virtual string GroupName { get; set; } = string.Empty;

    /// <summary>
    /// Stored in the column ParentPageGroupId.
    /// </summary>
    public virtual int? ParentGroupId { get; set; }

    public virtual PageGroup? ParentPageGroup { get; set; }

    public virtual DateTime CreateDate { get; set; }

    public virtual int CreatorId { get; set; }

    public virtual User Creator { get; set; } = null!;

    public virtual ICollection<PageGroupItem> PageGroupItems { get; set; } = new HashSet<PageGroupItem>();

    public virtual ICollection<PageGroup> ChildPageGroups { get; set; } = new HashSet<PageGroup>();
}
```

FILE: PageGroupItem.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageGroupItem
{
    public virtual int PageId { get; set; }

    public virtual Page Page { get; set; } = null!;

    public virtual int PageGroupId { get; set; }

    public virtual PageGroup PageGroup { get; set; } = null!;

    public virtual int Ordering { get; set; }

    public virtual DateTime CreateDate { get; set; }

    public virtual int CreatorId { get; set; }

    public virtual User Creator { get; set; } = null!;

    public override bool Equals(object? obj)
    {
        return obj is PageGroupItem other
            && PageId == other.PageId
            && PageGroupId == other.PageGroupId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(PageId, PageGroupId);
    }
}
```

FILE: PagePublishStatusQuery.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Lookup cache used for quickly finding the correct version for a
/// specific publish status query.
/// </summary>
public class PagePublishStatusQuery
{
    public virtual int PageId { get; set; }

    public virtual short PublishStatusQueryId { get; set; }

    public virtual int PageVersionId { get; set; }

    public virtual Page Page { get; set; } = null!;

    public virtual PageVersion PageVersion { get; set; } = null!;

    public override bool Equals(object? obj)
    {
        return obj is PagePublishStatusQuery other
            && PageId == other.PageId
            && PublishStatusQueryId == other.PublishStatusQueryId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(PageId, PublishStatusQueryId);
    }
}
```

FILE: PageTag.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageTag
{
    public virtual int PageId { get; set; }

    public virtual Page Page { get; set; } = null!;

    public virtual int TagId { get; set; }

    public virtual Tag Tag { get; set; } = null!;

    public virtual DateTime CreateDate { get; set; }

    public virtual int CreatorId { get; set; }

    public virtual User Creator { get; set; } = null!;

    public override bool Equals(object? obj)
    {
        return obj is PageTag other
            && PageId == other.PageId
            && TagId == other.TagId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(PageId, TagId);
    }
}
```

FILE: PageTemplate.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// A Page Template represents a physical view template file and is used
/// by a Page to render out content.
/// </summary>
public class PageTemplate
{
    public virtual int PageTemplateId { get; set; }

    public virtual int PageTypeId { get; set; }

    public virtual string FileName { get; set; } = string.Empty;

    public virtual string FullPath { get; set; } = string.Empty;

    public virtual string Name { get; set; } = string.Empty;

    public virtual string? Description { get; set; }

    public virtual string? CustomEntityDefinitionCode { get; set; }

    public virtual string? CustomEntityModelType { get; set; }

    public virtual bool IsArchived { get; set; }

    public virtual DateTime CreateDate { get; set; }

    public virtual DateTime UpdateDate { get; set; }

    public virtual ICollection<PageTemplateRegion> PageTemplateRegions { get; set; } = new HashSet<PageTemplateRegion>();

    public virtual ICollection<PageVersion> PageVersions { get; set; } = new HashSet<PageVersion>();

    /// <summary>
    /// Indicates whether the template supports custom entities.
    /// </summary>
    public virtual bool IsCustomEntityTemplate()
    {
        return !string.IsNullOrWhiteSpace(CustomEntityDefinitionCode);
    }
}
```

FILE: PageTemplateRegion.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// A region of a page template where page blocks can be placed.
/// </summary>
public class PageTemplateRegion
{
    public virtual int PageTemplateRegionId { get; set; }

    public virtual int PageTemplateId { get; set; }

    public virtual PageTemplate PageTemplate { get; set; } = null!;

    public virtual string Name { get; set; } = string.Empty;

    public virtual bool IsCustomEntityRegion { get; set; }

    public virtual DateTime CreateDate { get; set; }

    public virtual DateTime UpdateDate { get; set; }

    public virtual ICollection<PageVersionBlock> PageVersionBlocks { get; set; } = new HashSet<PageVersionBlock>();
}
```

FILE: PageVersion.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// A version of a page. At one time a page may only have one draft version, but
/// can have many published versions.
/// </summary>
public class PageVersion
{
    public virtual int PageVersionId { get; set; }

    public virtual int PageId { get; set; }

    public virtual Page Page { get; set; } = null!;

    public virtual int PageTemplateId { get; set; }

    public virtual PageTemplate PageTemplate { get; set; } = null!;

    public virtual int DisplayVersion { get; set; }

    public virtual string Title { get; set; } = string.Empty;

    public virtual string? MetaDescription { get; set; }

    public virtual int WorkFlowStatusId { get; set; }

    public virtual bool ExcludeFromSitemap { get; set; }

    public virtual string? OpenGraphTitle { get; set; }

    public virtual string? OpenGraphDescription { get; set; }

    public virtual int? OpenGraphImageId { get; set; }

    public virtual ImageAsset? OpenGraphImageAsset { get; set; }

    public virtual DateTime CreateDate { get; set; }

    public virtual int CreatorId { get; set; }

    public virtual User Creator { get; set; } = null!;

    public virtual ICollection<PagePublishStatusQuery> PagePublishStatusQueries { get; set; } = new HashSet<PagePublishStatusQuery>();

    public virtual ICollection<PageVersionBlock> PageVersionBlocks { get; set; } = new HashSet<PageVersionBlock>();
}
```

FILE: PageVersionBlock.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Page block data for a specific page version.
/// </summary>
public class PageVersionBlock
{
    public virtual int PageVersionBlockId { get; set; }

    public virtual int PageVersionId { get; set; }

    public virtual PageVersion PageVersion { get; set; } = null!;

    public virtual int PageTemplateRegionId { get; set; }

    public virtual PageTemplateRegion PageTemplateRegion { get; set; } = null!;

    public virtual int PageBlockTypeId { get; set; }

    public virtual PageBlockType PageBlockType { get; set; } = null!;

    public virtual string SerializedData { get; set; } = string.Empty;

    public virtual int Ordering { get; set; }

    public virtual int? PageBlockTypeTemplateId { get; set; }

    public virtual PageBlockTypeTemplate? PageBlockTypeTemplate { get; set; }

    public virtual DateTime CreateDate { get; set; }

    public virtual int CreatorId { get; set; }

    public virtual User Creator { get; set; } = null!;

    public virtual DateTime UpdateDate { get; set; }

    public virtual int GetVersionBlockId()
    {
        return PageVersionBlockId;
    }
}
```

FILE: Permission.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// A permission represents an type action a user can be permitted to perform.
/// </summary>
public class Permission
{
    public virtual int PermissionId { get; set; }

    public virtual string? EntityDefinitionCode { get; set; }

    public virtual string PermissionCode { get; set; } = string.Empty;

    public virtual ICollection<RolePermission> RolePermissions { get; set; } = new HashSet<RolePermission>();

    /// <summary>
    /// Creates a unique code that represents this permission by combining the
    /// entity definition code and the permission code.
    /// </summary>
    public virtual string? GetUniqueCode()
    {
        var code = EntityDefinitionCode + PermissionCode;
        if (code == null)
        {
            return null;
        }

        return code.ToUpperInvariant();
    }

    /// <summary>
    /// As <see cref="GetUniqueCode"/>, but throws when the code is empty.
    /// </summary>
    public virtual string GetRequiredUniqueCode()
    {
        var code = GetUniqueCode();

        if (string.IsNullOrEmpty(code))
        {
            throw new InvalidOperationException($"Unique code for permission with id {PermissionId} is expected to have a value");
        }

        return code;
    }
}
```

FILE: Role.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Roles are an assignable collection of permissions. Every user has to be assigned
/// to one role.
/// </summary>
public class Role
{
    public virtual int RoleId { get; set; }

    public virtual string Title { get; set; } = string.Empty;

    public virtual string? RoleCode { get; set; }

    public virtual string UserAreaCode { get; set; } = string.Empty;

    public virtual UserArea UserArea { get; set; } = null!;

    public virtual ICollection<RolePermission> RolePermissions { get; set; } = new HashSet<RolePermission>();

    public virtual ICollection<PageAccessRule> PageAccessRules { get; set; } = new HashSet<PageAccessRule>();

    public virtual ICollection<PageDirectoryAccessRule> PageDirectoryAccessRules { get; set; } = new HashSet<PageDirectoryAccessRule>();
}
```

FILE: RolePermission.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class RolePermission
{
    public virtual int RoleId { get; set; }

    public virtual Role Role { get; set; } = null!;

    public virtual int PermissionId { get; set; }

    public virtual Permission Permission { get; set; } = null!;

    public override bool Equals(object? obj)
    {
        return obj is RolePermission other
            && RoleId == other.RoleId
            && PermissionId == other.PermissionId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(RoleId, PermissionId);
    }
}
```

FILE: Tag.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class Tag
{
    public virtual int TagId { get; set; }

    public virtual string TagText { get; set; } = string.Empty;

    public virtual DateTime CreateDate { get; set; }
}
```

FILE: User.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Represents a user in the Cofoundry custom identity system.
/// </summary>
public class User
{
    public virtual int UserId { get; set; }

    public virtual string? FirstName { get; set; }

    public virtual string? LastName { get; set; }

    public virtual string? DisplayName { get; set; }

    public virtual string? Email { get; set; }

    public virtual string? UniqueEmail { get; set; }

    public virtual string Username { get; set; } = string.Empty;

    public virtual string UniqueUsername { get; set; } = string.Empty;

    public virtual int? EmailDomainId { get; set; }

    public virtual EmailDomain? EmailDomain { get; set; }

    public virtual string? Password { get; set; }

    public virtual int? PasswordHashVersion { get; set; }

    public virtual string SecurityStamp { get; set; } = string.Empty;

    public virtual DateTime? DeletedDate { get; set; }

    public virtual DateTime? DeactivatedDate { get; set; }

    public virtual DateTime LastPasswordChangeDate { get; set; }

    public virtual DateTime? LastSignInDate { get; set; }

    public virtual DateTime? PreviousSignInDate { get; set; }

    public virtual bool RequirePasswordChange { get; set; }

    public virtual int RoleId { get; set; }

    public virtual Role Role { get; set; } = null!;

    public virtual string UserAreaCode { get; set; } = string.Empty;

    public virtual UserArea UserArea { get; set; } = null!;

    public virtual bool IsSystemAccount { get; set; }

    public virtual DateTime? AccountVerifiedDate { get; set; }

    public virtual DateTime CreateDate { get; set; }

    public virtual int? CreatorId { get; set; }

    public virtual User? Creator { get; set; }

    /// <summary>
    /// True if the user is active and not deleted.
    /// </summary>
    public virtual bool IsEnabled()
    {
        return !DeletedDate.HasValue && !DeactivatedDate.HasValue;
    }

    /// <summary>
    /// True if the user is active, not deleted and not the system user.
    /// </summary>
    public virtual bool CanSignIn()
    {
        return !IsSystemAccount && !DeletedDate.HasValue && !DeactivatedDate.HasValue;
    }
}
```

FILE: UserArea.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Users can be partitioned into different 'User Areas'.
/// </summary>
public class UserArea
{
    /// <summary>
    /// 3 character code and primary key.
    /// </summary>
    public virtual string UserAreaCode { get; set; } = string.Empty;

    public virtual string Name { get; set; } = string.Empty;

    public virtual ICollection<User> Users { get; set; } = new HashSet<User>();

    public virtual ICollection<PageAccessRule> PageAccessRules { get; set; } = new HashSet<PageAccessRule>();

    public virtual ICollection<PageDirectoryAccessRule> PageDirectoryAccessRules { get; set; } = new HashSet<PageDirectoryAccessRule>();
}
```

FILE: Cofoundry.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Cofoundry.Domain.Data">

  <class name="EmailDomain" table="EmailDomain" schema="{{schema}}">
    <id name="EmailDomainId" column="EmailDomainId">
      <generator class="identity" />
    </id>
    <property name="Name" type="String" length="255" not-null="true" />
    <property name="NameHash" not-null="true" />
    <property name="CreateDate" type="UtcDateTime" />
    <set name="Users" inverse="true">
      <key column="EmailDomainId" />
      <one-to-many class="User" />
    </set>
  </class>

  <class name="ImageAsset" table="ImageAsset" schema="{{schema}}">
    <id name="ImageAssetId" column="ImageAssetId">
      <generator class="identity" />
    </id>
    <property name="FileName" type="String" length="130" not-null="true" />
    <property name="FileNameOnDisk" type="String" length="50" not-null="true" />
    <property name="FileExtension" type="String" length="30" not-null="true" />
    <property name="VerificationToken" type="AnsiString" length="6" not-null="true" />
    <property name="WidthInPixels" />
    <property name="HeightInPixels" />
    <property name="DefaultAnchorLocation" column="ImageCropAnchorLocationId" />
    <property name="Title" type="String" length="130" not-null="true" />
    <property name="FileSizeInBytes" />
    <property name="FileUpdateDate" type="UtcDateTime" />
    <property name="CreateDate" type="UtcDateTime" />
    <property name="CreatorId" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" />
    <property name="UpdateDate" type="UtcDateTime" />
    <property name="UpdaterId" />
    <many-to-one name="Updater" column="UpdaterId" insert="false" update="false" />
    <set name="ImageAssetGroupItems" inverse="true">
      <key column="ImageAssetId" />
      <one-to-many class="ImageAssetGroupItem" />
    </set>
    <set name="ImageAssetTags" inverse="true">
      <key column="ImageAssetId" />
      <one-to-many class="ImageAssetTag" />
    </set>
  </class>

  <class name="ImageAssetGroup" table="ImageAssetGroup" schema="{{schema}}">
    <id name="ImageAssetGroupId" column="ImageAssetGroupId">
      <generator class="identity" />
    </id>
    <property name="GroupName" type="String" length="64" not-null="true" />
    <property name="ParentImageAssetGroupId" />
    <many-to-one name="ParentImageAssetGroup" column="ParentImageAssetGroupId" insert="false" update="false" />
    <property name="CreateDate" type="UtcDateTime" />
    <property name="CreatorId" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" />
    <set name="ImageAssetGroupItems" inverse="true">
      <key column="ImageAssetGroupId" />
      <one-to-many class="ImageAssetGroupItem" />
    </set>
    <set name="ChildImageAssetGroups" inverse="true">
      <key column="ParentImageAssetGroupId" />
      <one-to-many class="ImageAssetGroup" />
    </set>
  </class>

  <class name="ImageAssetGroupItem" table="ImageAssetGroupItem" schema="{{schema}}">
    <composite-id>
      <key-property name="ImageAssetId" column="ImageAssetId" />
      <key-property name="ImageAssetGroupId" column="ImageAssetGroupId" />
    </composite-id>
    <many-to-one name="ImageAsset" column="ImageAssetId" insert="false" update="false" />
    <many-to-one name="ImageAssetGroup" column="ImageAssetGroupId" insert="false" update="false" />
    <property name="Ordering" />
    <property name="CreateDate" type="UtcDateTime" />
    <property name="CreatorId" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="ImageAssetTag" table="ImageAssetTag" schema="{{schema}}">
    <composite-id>
      <key-property name="ImageAssetId" column="ImageAssetId" />
      <key-property name="TagId" column="TagId" />
    </composite-id>
    <many-to-one name="ImageAsset" column="ImageAssetId" insert="false" update="false" />
    <many-to-one name="Tag" column="TagId" insert="false" update="false" />
    <property name="CreateDate" type="UtcDateTime" />
    <property name="CreatorId" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="Locale" table="Locale" schema="{{schema}}">
    <id name="LocaleId" column="LocaleId">
      <generator class="identity" />
    </id>
    <property name="ParentLocaleId" />
    <many-to-one name="ParentLocale" column="ParentLocaleId" insert="false" update="false" />
    <property name="IETFLanguageTag" type="String" length="16" not-null="true" />
    <property name="LocaleName" type="String" length="64" not-null="true" />
    <property name="IsActive" />
    <set name="ChildLocales" inverse="true">
      <key column="ParentLocaleId" />
      <one-to-many class="Locale" />
    </set>
  </class>

  <class name="Page" table="Page" schema="{{schema}}">
    <id name="PageId" column="PageId">
      <generator class="identity" />
    </id>
    <property name="PageDirectoryId" />
    <many-to-one name="PageDirectory" column="PageDirectoryId" insert="false" update="false" />
    <property name="LocaleId" />
    <many-to-one name="Locale" column="LocaleId" insert="false" update="false" />
    <property name="UrlPath" type="String" length="200" not-null="true" />
    <property name="PageTypeId" />
    <property name="CustomEntityDefinitionCode" type="AnsiString" length="6" />
    <property name="PublishStatusCode" type="AnsiString" length="1" not-null="true" />
    <property name="PublishDate" type="UtcDateTime" />
    <property name="LastPublishDate" type="UtcDateTime" />
    <property name="AccessRuleViolationActionId" />
    <property name="UserAreaCodeForSignInRedirect" type="AnsiString" length="3" />
    <many-to-one name="UserAreaForSignInRedirect" column="UserAreaCodeForSignInRedirect" insert="false" update="false" />
    <property name="CreateDate" type="UtcDateTime" />
    <property name="CreatorId" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" />
    <set name="PageGroupItems" inverse="true">
      <key column="PageId" />
      <one-to-many class="PageGroupItem" />
    </set>
    <set name="PageTags" inverse="true">
      <key column="PageId" />
      <one-to-many class="PageTag" />
    </set>
    <set name="PageVersions" inverse="true">
      <key column="PageId" />
      <one-to-many class="PageVersion" />
    </set>
    <set name="PagePublishStatusQueries" inverse="true">
      <key column="PageId" />
      <one-to-many class="PagePublishStatusQuery" />
    </set>
    <set name="AccessRules" inverse="true">
      <key column="PageId" />
      <one-to-many class="PageAccessRule" />
    </set>
  </class>

  <class name="PageAccessRule" table="PageAccessRule" schema="{{schema}}">
    <id name="PageAccessRuleId" column="PageAccessRuleId">
      <generator class="identity" />
    </id>
    <property name="PageId" />
    <many-to-one name="Page" column="PageId" insert="false" update="false" />
    <property name="UserAreaCode" type="AnsiString" length="3" not-null="true" />
    <many-to-one name="UserArea" column="UserAreaCode" insert="false" update="false" />
    <property name="RoleId" />
    <many-to-one name="Role" column="RoleId" insert="false" update="false" />
    <property name="CreateDate" type="UtcDateTime" />
    <property name="CreatorId" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="PageBlockType" table="PageBlockType" schema="{{schema}}">
    <id name="PageBlockTypeId" column="PageBlockTypeId">
      <generator class="identity" />
    </id>
    <property name="Name" type="String" length="50" not-null="true" />
    <property name="Description" type="StringClob" />
    <property name="FileName" type="String" length="50" not-null="true" />
    <property name="IsArchived" />
    <property name="CreateDate" type="UtcDateTime" />
    <property name="UpdateDate" type="UtcDateTime" />
    <set name="PageBlockTemplates" inverse="true">
      <key column="PageBlockTypeId" />
      <one-to-many class="PageBlockTypeTemplate" />
    </set>
    <set name="PageVersionBlocks" inverse="true">
      <key column="PageBlockTypeId" />
      <one-to-many class="PageVersionBlock" />
    </set>
  </class>

  <class name="PageBlockTypeTemplate" table="PageBlockTypeTemplate" schema="{{schema}}">
    <id name="PageBlockTypeTemplateId" column="PageBlockTypeTemplateId">
      <generator class="identity" />
    </id>
    <property name="PageBlockTypeId" />
    <many-to-one name="PageBlockType" column="PageBlockTypeId" insert="false" update="false" />
    <property name="Name" type="String" length="50" not-null="true" />
    <property name="Description" type="StringClob" />
    <property name="FileName" type="String" length="50" not-null="true" />
    <property name="CreateDate" type="UtcDateTime" />
  </class>

  <class name="PageDirectory" table="PageDirectory" schema="{{schema}}">
    <id name="PageDirectoryId" column="PageDirectoryId">
      <generator class="identity" />
    </id>
    <property name="ParentPageDirectoryId" />
    <many-to-one name="ParentPageDirectory" column="ParentPageDirectoryId" insert="false" update="false" />
    <property name="Name" type="String" length="200" />
    <property name="UrlPath" type="String" length="200" not-null="true" />
    <property name="AccessRuleViolationActionId" />
    <property name="UserAreaCodeForSignInRedirect" type="AnsiString" length="3" />
    <many-to-one name="UserAreaForSignInRedirect" column="UserAreaCodeForSignInRedirect" insert="false" update="false" />
    <property name="CreateDate" type="UtcDateTime" />
    <property name="CreatorId" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" />
    <one-to-one name="PageDirectoryPath" class="PageDirectoryPath" />
    <set name="Pages" inverse="true">
      <key column="PageDirectoryId" />
      <one-to-many class="Page" />
    </set>
    <set name="ChildPageDirectories" inverse="true">
      <key column="ParentPageDirectoryId" />
      <one-to-many class="PageDirectory" />
    </set>
    <set name="PageDirectoryLocales" inverse="true">
      <key column="PageDirectoryId" />
      <one-to-many class="PageDirectoryLocale" />
    </set>
    <set name="AccessRules" inverse="true">
      <key column="PageDirectoryId" />
      <one-to-many class="PageDirectoryAccessRule" />
    </set>
    <set name="AncestorPageDirectories" inverse="true">
      <key column="DescendantPageDirectoryId" />
      <one-to-many class="PageDirectoryClosure" />
    </set>
    <set name="DescendantPageDirectories" inverse="true">
      <key column="AncestorPageDirectoryId" />
      <one-to-many class="PageDirectoryClosure" />
    </set>
  </class>

  <class name="PageDirectoryAccessRule" table="PageDirectoryAccessRule" schema="{{schema}}">
    <id name="PageDirectoryAccessRuleId" column="PageDirectoryAccessRuleId">
      <generator class="identity" />
    </id>
    <property name="PageDirectoryId" />
    <many-to-one name="PageDirectory" column="PageDirectoryId" insert="false" update="false" />
    <property name="UserAreaCode" type="AnsiString" length="3" not-null="true" />
    <many-to-one name="UserArea" column="UserAreaCode" insert="false" update="false" />
    <property name="RoleId" />
    <many-to-one name="Role" column="RoleId" insert="false" update="false" />
    <property name="CreateDate" type="UtcDateTime" />
    <property name="CreatorId" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="PageDirectoryClosure" table="PageDirectoryClosure" schema="{{schema}}">
    <composite-id>
      <key-property name="AncestorPageDirectoryId" column="AncestorPageDirectoryId" />
      <key-property name="DescendantPageDirectoryId" column="DescendantPageDirectoryId" />
    </composite-id>
    <many-to-one name="AncestorPageDirectory" column="AncestorPageDirectoryId" insert="false" update="false" />
    <many-to-one name="DescendantPageDirectory" column="DescendantPageDirectoryId" insert="false" update="false" />
    <property name="Distance" />
  </class>

  <class name="PageDirectoryLocale" table="PageDirectoryLocale" schema="{{schema}}">
    <id name="PageDirectoryLocaleId" column="PageDirectoryLocaleId">
      <generator class="identity" />
    </id>
    <property name="PageDirectoryId" />
    <many-to-one name="PageDirectory" column="PageDirectoryId" insert="false" update="false" />
    <property name="LocaleId" />
    <many-to-one name="Locale" column="LocaleId" insert="false" update="false" />
    <property name="UrlPath" type="String" length="64" not-null="true" />
    <property name="CreateDate" type="UtcDateTime" />
    <property name="CreatorId" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="PageDirectoryPath" table="PageDirectoryPath" schema="{{schema}}">
    <id name="PageDirectoryId" column="PageDirectoryId">
      <generator class="foreign">
        <param name="property">PageDirectory</param>
      </generator>
    </id>
    <one-to-one name="PageDirectory" class="PageDirectory" constrained="true" />
    <property name="Depth" />
    <property name="FullUrlPath" type="StringClob" not-null="true" />
  </class>

  <class name="PageGroup" table="PageGroup" schema="{{schema}}">
    <id name="PageGroupId" column="PageGroupId">
      <generator class="identity" />
    </id>
    <property name="GroupName" type="String" length="64" not-null="true" />
    <property name="ParentGroupId" column="ParentPageGroupId" />
    <many-to-one name="ParentPageGroup" column="ParentPageGroupId" insert="false" update="false" />
    <property name="CreateDate" type="UtcDateTime" />
    <property name="CreatorId" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" />
    <set name="PageGroupItems" inverse="true">
      <key column="PageGroupId" />
      <one-to-many class="PageGroupItem" />
    </set>
    <set name="ChildPageGroups" inverse="true">
      <key column="ParentPageGroupId" />
      <one-to-many class="PageGroup" />
    </set>
  </class>

  <class name="PageGroupItem" table="PageGroupItem" schema="{{schema}}">
    <composite-id>
      <key-property name="PageId" column="PageId" />
      <key-property name="PageGroupId" column="PageGroupId" />
    </composite-id>
    <many-to-one name="Page" column="PageId" insert="false" update="false" />
    <many-to-one name="PageGroup" column="PageGroupId" insert="false" update="false" />
    <property name="Ordering" />
    <property name="CreateDate" type="UtcDateTime" />
    <property name="CreatorId" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="PagePublishStatusQuery" table="PagePublishStatusQuery" schema="{{schema}}">
    <composite-id>
      <key-property name="PageId" column="PageId" />
      <key-property name="PublishStatusQueryId" column="PublishStatusQueryId" />
    </composite-id>
    <property name="PageVersionId" />
    <many-to-one name="Page" column="PageId" insert="false" update="false" />
    <many-to-one name="PageVersion" column="PageVersionId" insert="false" update="false" />
  </class>

  <class name="PageTag" table="PageTag" schema="{{schema}}">
    <composite-id>
      <key-property name="PageId" column="PageId" />
      <key-property name="TagId" column="TagId" />
    </composite-id>
    <many-to-one name="Page" column="PageId" insert="false" update="false" />
    <many-to-one name="Tag" column="TagId" insert="false" update="false" />
    <property name="CreateDate" type="UtcDateTime" />
    <property name="CreatorId" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="PageTemplate" table="PageTemplate" schema="{{schema}}">
    <id name="PageTemplateId" column="PageTemplateId">
      <generator class="identity" />
    </id>
    <property name="PageTypeId" />
    <property name="FileName" type="String" length="100" not-null="true" />
    <property name="FullPath" type="String" length="400" not-null="true" />
    <property name="Name" type="String" length="100" not-null="true" />
    <property name="Description" type="StringClob" />
    <property name="CustomEntityDefinitionCode" type="String" length="6" />
    <property name="CustomEntityModelType" type="String" length="400" />
    <property name="IsArchived" />
    <property name="CreateDate" type="UtcDateTime" />
    <property name="UpdateDate" type="UtcDateTime" />
    <set name="PageTemplateRegions" inverse="true">
      <key column="PageTemplateId" />
      <one-to-many class="PageTemplateRegion" />
    </set>
    <set name="PageVersions" inverse="true">
      <key column="PageTemplateId" />
      <one-to-many class="PageVersion" />
    </set>
  </class>

  <class name="PageTemplateRegion" table="PageTemplateRegion" schema="{{schema}}">
    <id name="PageTemplateRegionId" column="PageTemplateRegionId">
      <generator class="identity" />
    </id>
    <property name="PageTemplateId" />
    <many-to-one name="PageTemplate" column="PageTemplateId" insert="false" update="false" />
    <property name="Name" type="String" length="50" not-null="true" />
    <property name="IsCustomEntityRegion" />
    <property name="CreateDate" type="UtcDateTime" />
    <property name="UpdateDate" type="UtcDateTime" />
    <set name="PageVersionBlocks" inverse="true">
      <key column="PageTemplateRegionId" />
      <one-to-many class="PageVersionBlock" />
    </set>
  </class>

  <class name="PageVersion" table="PageVersion" schema="{{schema}}">
    <id name="PageVersionId" column="PageVersionId">
      <generator class="identity" />
    </id>
    <property name="PageId" />
    <many-to-one name="Page" column="PageId" insert="false" update="false" />
    <property name="PageTemplateId" />
    <many-to-one name="PageTemplate" column="PageTemplateId" insert="false" update="false" />
    <property name="DisplayVersion" />
    <property name="Title" type="String" length="300" not-null="true" />
    <property name="MetaDescription" type="String" length="300" not-null="true" />
    <property name="WorkFlowStatusId" />
    <property name="ExcludeFromSitemap" />
    <property name="OpenGraphTitle" type="String" length="300" />
    <property name="OpenGraphDescription" type="StringClob" />
    <property name="OpenGraphImageId" />
    <many-to-one name="OpenGraphImageAsset" column="OpenGraphImageId" insert="false" update="false" />
    <property name="CreateDate" type="UtcDateTime" />
    <property name="CreatorId" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" />
    <set name="PagePublishStatusQueries" inverse="true">
      <key column="PageVersionId" />
      <one-to-many class="PagePublishStatusQuery" />
    </set>
    <set name="PageVersionBlocks" inverse="true">
      <key column="PageVersionId" />
      <one-to-many class="PageVersionBlock" />
    </set>
  </class>

  <class name="PageVersionBlock" table="PageVersionBlock" schema="{{schema}}">
    <id name="PageVersionBlockId" column="PageVersionBlockId">
      <generator class="identity" />
    </id>
    <property name="PageVersionId" />
    <many-to-one name="PageVersion" column="PageVersionId" insert="false" update="false" />
    <property name="PageTemplateRegionId" />
    <many-to-one name="PageTemplateRegion" column="PageTemplateRegionId" insert="false" update="false" />
    <property name="PageBlockTypeId" />
    <many-to-one name="PageBlockType" column="PageBlockTypeId" insert="false" update="false" />
    <property name="SerializedData" type="StringClob" not-null="true" />
    <property name="Ordering" />
    <property name="PageBlockTypeTemplateId" />
    <many-to-one name="PageBlockTypeTemplate" column="PageBlockTypeTemplateId" insert="false" update="false" />
    <property name="CreateDate" type="UtcDateTime" />
    <property name="CreatorId" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" />
    <property name="UpdateDate" type="DateTime" />
  </class>

  <class name="Permission" table="Permission" schema="{{schema}}">
    <id name="PermissionId" column="PermissionId">
      <generator class="identity" />
    </id>
    <property name="EntityDefinitionCode" type="AnsiString" length="6" />
    <property name="PermissionCode" type="AnsiString" length="6" not-null="true" />
    <set name="RolePermissions" inverse="true">
      <key column="PermissionId" />
      <one-to-many class="RolePermission" />
    </set>
  </class>

  <class name="Role" table="Role" schema="{{schema}}">
    <id name="RoleId" column="RoleId">
      <generator class="identity" />
    </id>
    <property name="Title" type="String" length="50" not-null="true" />
    <property name="RoleCode" type="AnsiString" length="3" />
    <property name="UserAreaCode" type="AnsiString" length="3" not-null="true" />
    <many-to-one name="UserArea" column="UserAreaCode" insert="false" update="false" />
    <set name="RolePermissions" inverse="true">
      <key column="RoleId" />
      <one-to-many class="RolePermission" />
    </set>
    <set name="PageAccessRules" inverse="true">
      <key column="RoleId" />
      <one-to-many class="PageAccessRule" />
    </set>
    <set name="PageDirectoryAccessRules" inverse="true">
      <key column="RoleId" />
      <one-to-many class="PageDirectoryAccessRule" />
    </set>
  </class>

  <class name="RolePermission" table="RolePermission" schema="{{schema}}">
    <composite-id>
      <key-property name="RoleId" column="RoleId" />
      <key-property name="PermissionId" column="PermissionId" />
    </composite-id>
    <many-to-one name="Role" column="RoleId" insert="false" update="false" />
    <many-to-one name="Permission" column="PermissionId" insert="false" update="false" />
  </class>

  <class name="Tag" table="Tag" schema="{{schema}}">
    <id name="TagId" column="TagId">
      <generator class="identity" />
    </id>
    <property name="TagText" type="String" length="32" not-null="true" />
    <property name="CreateDate" type="UtcDateTime" />
  </class>

  <!-- USER is a reserved word of T-SQL, so the table name is quoted. -->
  <class name="User" table="`User`" schema="{{schema}}">
    <id name="UserId" column="UserId">
      <generator class="identity" />
    </id>
    <property name="FirstName" type="String" length="32" />
    <property name="LastName" type="String" length="32" />
    <property name="DisplayName" type="String" length="150" />
    <property name="Email" type="String" length="150" />
    <property name="UniqueEmail" type="String" length="150" />
    <property name="Username" type="String" length="150" not-null="true" />
    <property name="UniqueUsername" type="String" length="150" not-null="true" />
    <property name="EmailDomainId" />
    <many-to-one name="EmailDomain" column="EmailDomainId" insert="false" update="false" />
    <property name="Password" type="StringClob" />
    <property name="PasswordHashVersion" />
    <property name="SecurityStamp" type="StringClob" not-null="true" />
    <property name="DeletedDate" type="UtcDateTime" />
    <property name="DeactivatedDate" type="UtcDateTime" />
    <property name="LastPasswordChangeDate" type="UtcDateTime" />
    <property name="LastSignInDate" type="UtcDateTime" />
    <property name="PreviousSignInDate" type="UtcDateTime" />
    <property name="RequirePasswordChange" />
    <property name="RoleId" />
    <many-to-one name="Role" column="RoleId" insert="false" update="false" />
    <property name="UserAreaCode" type="AnsiString" length="3" not-null="true" />
    <many-to-one name="UserArea" column="UserAreaCode" insert="false" update="false" />
    <property name="IsSystemAccount" />
    <property name="AccountVerifiedDate" type="DateTime" />
    <property name="CreateDate" type="UtcDateTime" />
    <property name="CreatorId" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="UserArea" table="UserArea" schema="{{schema}}">
    <id name="UserAreaCode" column="UserAreaCode" type="AnsiString" length="3">
      <generator class="assigned" />
    </id>
    <property name="Name" type="String" length="20" not-null="true" />
    <set name="Users" inverse="true">
      <key column="UserAreaCode" />
      <one-to-many class="User" />
    </set>
    <set name="PageAccessRules" inverse="true">
      <key column="UserAreaCode" />
      <one-to-many class="PageAccessRule" />
    </set>
    <set name="PageDirectoryAccessRules" inverse="true">
      <key column="UserAreaCode" />
      <one-to-many class="PageDirectoryAccessRule" />
    </set>
  </class>

</hibernate-mapping>
```

FILE: AuthenticateUserCredentialsQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class AuthenticateUserCredentialsQueryHandler
{
    public static IQuery AuthenticateUserCredentialsQuery(ISession session, string userAreaCode, string uniqueUsername)
    {
        const string hql = """
            select u
            from User u
            where u.UserAreaCode = :userAreaCode
              and u.IsSystemAccount = false
              and u.DeletedDate is null
              and u.DeactivatedDate is null
              and u.UniqueUsername = :uniqueUsername
            """;

        return session.CreateQuery(hql)
            .SetAnsiString("userAreaCode", userAreaCode)
            .SetString("uniqueUsername", uniqueUsername)
            .SetMaxResults(1);
    }
}
```

FILE: AuthenticateUserCredentialsQuery.hql | HqlQuery
```hql
select u
from User u
where u.UserAreaCode = :userAreaCode
  and u.IsSystemAccount = false
  and u.DeletedDate is null
  and u.DeactivatedDate is null
  and u.UniqueUsername = :uniqueUsername
```

FILE: GetAllActiveLocalesQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllActiveLocalesQueryHandler
{
    public static IQuery GetAllActiveLocalesQuery(ISession session)
    {
        const string hql = """
            select l
            from Locale l
            where l.IsActive = true
            order by l.LocaleName
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: GetAllActiveLocalesQuery.hql | HqlQuery
```hql
select l
from Locale l
where l.IsActive = true
order by l.LocaleName
```

FILE: GetAllPageBlockTypeSummariesQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageBlockTypeSummariesQueryHandler
{
    public static IQuery GetAllPageBlockTypeSummariesQuery(ISession session)
    {
        const string hql = """
            select distinct t
            from PageBlockType t
            left join fetch t.PageBlockTemplates
            where t.IsArchived = false
            order by t.Name
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: GetAllPageBlockTypeSummariesQuery.hql | HqlQuery
```hql
select distinct t
from PageBlockType t
left join fetch t.PageBlockTemplates
where t.IsArchived = false
order by t.Name
```

FILE: GetAllPageDirectoryRoutesQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageDirectoryRoutesQueryHandler
{
    public static IQuery GetAllPageDirectoryRoutesQuery(ISession session)
    {
        // PageDirectoryPath is fetched because NHibernate would otherwise load
        // this one-to-one association with one more select per directory.
        const string hql = """
            select distinct d
            from PageDirectory d
            left join fetch d.PageDirectoryPath
            left join fetch d.AccessRules
            left join fetch d.PageDirectoryLocales
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: GetAllPageDirectoryRoutesQuery.hql | HqlQuery
```hql
select distinct d
from PageDirectory d
left join fetch d.PageDirectoryPath
left join fetch d.AccessRules
left join fetch d.PageDirectoryLocales
```

FILE: GetAllPageGroupMicroSummariesQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupMicroSummariesQueryHandler
{
    public static IQuery GetAllPageGroupMicroSummariesQuery(ISession session)
    {
        const string hql = """
            select g.GroupName as Name,
                   g.PageGroupId as PageGroupId,
                   g.ParentGroupId as ParentGroupId
            from PageGroup g
            order by g.GroupName
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: GetAllPageGroupMicroSummariesQuery.hql | HqlQuery
```hql
select g.GroupName as Name,
       g.PageGroupId as PageGroupId,
       g.ParentGroupId as ParentGroupId
from PageGroup g
order by g.GroupName
```

FILE: GetAllPageGroupSummariesQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupSummariesQueryHandler
{
    public static IQuery GetAllPageGroupSummariesQuery(ISession session)
    {
        const string hql = """
            select g as PageGroup,
                   c as Creator,
                   (select count(*) from PageGroupItem i where i.PageGroupId = g.PageGroupId) as NumPages
            from PageGroup g
            join g.Creator c
            order by g.GroupName
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: GetAllPageGroupSummariesQuery.hql | HqlQuery
```hql
select g as PageGroup,
       c as Creator,
       (select count(*) from PageGroupItem i where i.PageGroupId = g.PageGroupId) as NumPages
from PageGroup g
join g.Creator c
order by g.GroupName
```

FILE: GetAllPageTemplateMicroSummariesQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageTemplateMicroSummariesQueryHandler
{
    public static IQuery GetAllPageTemplateMicroSummariesQuery(ISession session)
    {
        const string hql = """
            select t
            from PageTemplate t
            where t.IsArchived = false
            order by t.FileName
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: GetAllPageTemplateMicroSummariesQuery.hql | HqlQuery
```hql
select t
from PageTemplate t
where t.IsArchived = false
order by t.FileName
```

FILE: GetPageAccessRuleSetDetailsByPageIdQuery_ExecuteAsync.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdQueryHandler_ExecuteAsync
{
    public static IQuery GetPageAccessRuleSetDetailsByPageIdQuery_ExecuteAsync(ISession session, int PageId)
    {
        const string hql = """
            select distinct p
            from Page p
            left join fetch p.AccessRules
            where p.PageId = :PageId
            """;

        return session.CreateQuery(hql)
            .SetInt32("PageId", PageId);
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQuery_ExecuteAsync.hql | HqlQuery
```hql
select distinct p
from Page p
left join fetch p.AccessRules
where p.PageId = :PageId
```

FILE: GetPageAccessRuleSetDetailsByPageIdQuery_MapInheritedRules.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdQueryHandler_MapInheritedRules
{
    public static IQuery GetPageAccessRuleSetDetailsByPageIdQuery_MapInheritedRules(ISession session, int PageDirectoryId)
    {
        const string hql = """
            select distinct c
            from PageDirectoryClosure c
            join fetch c.AncestorPageDirectory a
            left join fetch a.PageDirectoryPath
            left join fetch a.AccessRules
            where c.DescendantPageDirectoryId = :PageDirectoryId
              and exists (select r.PageDirectoryAccessRuleId
                          from PageDirectoryAccessRule r
                          where r.PageDirectoryId = c.AncestorPageDirectoryId)
            order by c.Distance desc
            """;

        return session.CreateQuery(hql)
            .SetInt32("PageDirectoryId", PageDirectoryId);
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQuery_MapInheritedRules.hql | HqlQuery
```hql
select distinct c
from PageDirectoryClosure c
join fetch c.AncestorPageDirectory a
left join fetch a.PageDirectoryPath
left join fetch a.AccessRules
where c.DescendantPageDirectoryId = :PageDirectoryId
  and exists (select r.PageDirectoryAccessRuleId
              from PageDirectoryAccessRule r
              where r.PageDirectoryId = c.AncestorPageDirectoryId)
order by c.Distance desc
```

FILE: GetPageDetailsByIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageDetailsByIdQueryHandler
{
    public static IQuery GetPageDetailsByIdQuery(ISession session, int id)
    {
        // WorkFlowStatus.Draft = 1, WorkFlowStatus.Published = 4.
        // Because a collection is fetched, NHibernate applies the limit to the
        // distinct root entities in memory and not to the joined rows.
        const string hql = """
            select v
            from PageVersion v
            join fetch v.Creator
            join fetch v.PageTemplate t
            join fetch v.Page p
            join fetch p.Creator
            left join fetch p.PageTags pt
            left join fetch pt.Tag
            left join fetch v.OpenGraphImageAsset a
            left join fetch a.Creator
            where t.IsArchived = false
              and v.PageId = :id
            order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc,
                     case when v.WorkFlowStatusId = 4 then 1 else 0 end desc,
                     v.CreateDate desc
            """;

        return session.CreateQuery(hql)
            .SetInt32("id", id)
            .SetMaxResults(1);
    }
}
```

FILE: GetPageDetailsByIdQuery.hql | HqlQuery
```hql
select v
from PageVersion v
join fetch v.Creator
join fetch v.PageTemplate t
join fetch v.Page p
join fetch p.Creator
left join fetch p.PageTags pt
left join fetch pt.Tag
left join fetch v.OpenGraphImageAsset a
left join fetch a.Creator
where t.IsArchived = false
  and v.PageId = :id
order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc,
         case when v.WorkFlowStatusId = 4 then 1 else 0 end desc,
         v.CreateDate desc
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery_ExecuteAsync.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_ExecuteAsync
{
    public static IQuery GetPageDirectoryAccessDetailsByPageDirectoryIdQuery_ExecuteAsync(ISession session, int PageDirectoryId)
    {
        const string hql = """
            select distinct d
            from PageDirectory d
            left join fetch d.PageDirectoryPath
            left join fetch d.AccessRules
            where d.PageDirectoryId = :PageDirectoryId
            """;

        return session.CreateQuery(hql)
            .SetInt32("PageDirectoryId", PageDirectoryId);
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery_ExecuteAsync.hql | HqlQuery
```hql
select distinct d
from PageDirectory d
left join fetch d.PageDirectoryPath
left join fetch d.AccessRules
where d.PageDirectoryId = :PageDirectoryId
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery_MapInheritedRules.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_MapInheritedRules
{
    public static IQuery GetPageDirectoryAccessDetailsByPageDirectoryIdQuery_MapInheritedRules(ISession session, int PageDirectoryId)
    {
        const string hql = """
            select distinct c
            from PageDirectoryClosure c
            join fetch c.AncestorPageDirectory a
            left join fetch a.PageDirectoryPath
            left join fetch a.AccessRules
            where c.DescendantPageDirectoryId = :PageDirectoryId
              and c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
              and exists (select r.PageDirectoryAccessRuleId
                          from PageDirectoryAccessRule r
                          where r.PageDirectoryId = c.AncestorPageDirectoryId)
            order by c.Distance desc
            """;

        return session.CreateQuery(hql)
            .SetInt32("PageDirectoryId", PageDirectoryId);
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery_MapInheritedRules.hql | HqlQuery
```hql
select distinct c
from PageDirectoryClosure c
join fetch c.AncestorPageDirectory a
left join fetch a.PageDirectoryPath
left join fetch a.AccessRules
where c.DescendantPageDirectoryId = :PageDirectoryId
  and c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
  and exists (select r.PageDirectoryAccessRuleId
              from PageDirectoryAccessRule r
              where r.PageDirectoryId = c.AncestorPageDirectoryId)
order by c.Distance desc
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler
{
    public static IQuery GetPageDirectoryEntityMicroSummariesByIdRangeQuery(
        ISession session,
        IEnumerable<int> PageDirectoryIds,
        string Name,
        string EntityDefinitionCode)
    {
        const string hql = """
            select d.PageDirectoryId as RootEntityId,
                   coalesce(d.Name, d.UrlPath) as RootEntityTitle,
                   cast(:Name as String) as EntityDefinitionName,
                   cast(:EntityDefinitionCode as String) as EntityDefinitionCode
            from PageDirectory d
            where d.PageDirectoryId in (:PageDirectoryIds)
            """;

        var ids = PageDirectoryIds.ToArray();

        // An empty list matches no row, but "in ()" is not valid T-SQL.
        var query = ids.Length == 0
            ? session.CreateQuery(hql + " and 1 = 0").SetParameterList("PageDirectoryIds", new[] { 0 }, NHibernateUtil.Int32)
            : session.CreateQuery(hql).SetParameterList("PageDirectoryIds", ids, NHibernateUtil.Int32);

        return query
            .SetString("Name", Name)
            .SetString("EntityDefinitionCode", EntityDefinitionCode);
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQuery.hql | HqlQuery
```hql
select d.PageDirectoryId as RootEntityId,
       coalesce(d.Name, d.UrlPath) as RootEntityTitle,
       cast(:Name as String) as EntityDefinitionName,
       cast(:EntityDefinitionCode as String) as EntityDefinitionCode
from PageDirectory d
where d.PageDirectoryId in (:PageDirectoryIds)
```

FILE: GetPageDirectoryTreeQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryTreeQueryHandler
{
    public static IQuery GetPageDirectoryTreeQuery(ISession session)
    {
        const string hql = """
            select c as Creator,
                   d as PageDirectory,
                   (select count(p.PageId) from Page p where p.PageDirectoryId = d.PageDirectoryId) as NumPages
            from PageDirectory d
            join d.Creator c
            left join fetch d.PageDirectoryPath
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: GetPageDirectoryTreeQuery.hql | HqlQuery
```hql
select c as Creator,
       d as PageDirectory,
       (select count(p.PageId) from Page p where p.PageDirectoryId = d.PageDirectoryId) as NumPages
from PageDirectory d
join d.Creator c
left join fetch d.PageDirectoryPath
```

FILE: GetPageRegionDetailsByPageVersionIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRegionDetailsByPageVersionIdQueryHandler
{
    public static IQuery GetPageRegionDetailsByPageVersionIdQuery(ISession session, int PageVersionId)
    {
        const string hql = """
            select b
            from PageVersionBlock b
            join b.PageBlockType t
            where t.IsArchived = false
              and b.PageVersionId = :PageVersionId
            """;

        return session.CreateQuery(hql)
            .SetInt32("PageVersionId", PageVersionId);
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdQuery.hql | HqlQuery
```hql
select b
from PageVersionBlock b
join b.PageBlockType t
where t.IsArchived = false
  and b.PageVersionId = :PageVersionId
```

FILE: GetPageRenderDetailsByIdQuery_QueryPageAsync.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdQueryHandler_QueryPageAsync
{
    public static IQuery GetPageRenderDetailsByIdQuery_QueryPageAsync(ISession session, int PageId, int pageVersionId)
    {
        // Because a collection is fetched, NHibernate applies the limit to the
        // distinct root entities in memory and not to the joined rows.
        const string hql = """
            select v
            from PageVersion v
            join fetch v.Page
            left join fetch v.OpenGraphImageAsset
            join fetch v.PageTemplate t
            left join fetch t.PageTemplateRegions
            where t.IsArchived = false
              and v.PageId = :PageId
              and v.PageVersionId = :pageVersionId
            """;

        return session.CreateQuery(hql)
            .SetInt32("PageId", PageId)
            .SetInt32("pageVersionId", pageVersionId)
            .SetMaxResults(1);
    }
}
```

FILE: GetPageRenderDetailsByIdQuery_QueryPageAsync.hql | HqlQuery
```hql
select v
from PageVersion v
join fetch v.Page
left join fetch v.OpenGraphImageAsset
join fetch v.PageTemplate t
left join fetch t.PageTemplateRegions
where t.IsArchived = false
  and v.PageId = :PageId
  and v.PageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdQuery_GetPageBlocksAsync.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdQueryHandler_GetPageBlocksAsync
{
    public static IQuery GetPageRenderDetailsByIdQuery_GetPageBlocksAsync(ISession session, int PageVersionId)
    {
        const string hql = """
            select b
            from PageVersionBlock b
            join b.PageBlockType t
            where t.IsArchived = false
              and b.PageVersionId = :PageVersionId
            """;

        return session.CreateQuery(hql)
            .SetInt32("PageVersionId", PageVersionId);
    }
}
```

FILE: GetPageRenderDetailsByIdQuery_GetPageBlocksAsync.hql | HqlQuery
```hql
select b
from PageVersionBlock b
join b.PageBlockType t
where t.IsArchived = false
  and b.PageVersionId = :PageVersionId
```

FILE: GetPageRenderDetailsByIdRangeQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdRangeQueryHandler
{
    public static IQuery GetPageRenderDetailsByIdRangeQuery(ISession session, IEnumerable<int> versionIds)
    {
        const string hql = """
            select b
            from PageVersionBlock b
            join b.PageBlockType t
            where t.IsArchived = false
              and b.PageVersionId in (:versionIds)
            """;

        var ids = versionIds.ToArray();

        // An empty list matches no row, but "in ()" is not valid T-SQL.
        return ids.Length == 0
            ? session.CreateQuery(hql + " and 1 = 0").SetParameterList("versionIds", new[] { 0 }, NHibernateUtil.Int32)
            : session.CreateQuery(hql).SetParameterList("versionIds", ids, NHibernateUtil.Int32);
    }
}
```

FILE: GetPageRenderDetailsByIdRangeQuery.hql | HqlQuery
```hql
select b
from PageVersionBlock b
join b.PageBlockType t
where t.IsArchived = false
  and b.PageVersionId in (:versionIds)
```

FILE: GetPageRenderSummaryByIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderSummaryByIdQueryHandler
{
    public static IQuery GetPageRenderSummaryByIdQuery(ISession session, int PageId, int pageVersionId)
    {
        const string hql = """
            select v
            from PageVersion v
            left join fetch v.OpenGraphImageAsset
            join v.PageTemplate t
            where t.IsArchived = false
              and v.PageId = :PageId
              and v.PageVersionId = :pageVersionId
            """;

        return session.CreateQuery(hql)
            .SetInt32("PageId", PageId)
            .SetInt32("pageVersionId", pageVersionId)
            .SetMaxResults(1);
    }
}
```

FILE: GetPageRenderSummaryByIdQuery.hql | HqlQuery
```hql
select v
from PageVersion v
left join fetch v.OpenGraphImageAsset
join v.PageTemplate t
where t.IsArchived = false
  and v.PageId = :PageId
  and v.PageVersionId = :pageVersionId
```

FILE: GetPageRouteLookupQuery_GetPagesAsync.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler_GetPagesAsync
{
    public static IQuery GetPageRouteLookupQuery_GetPagesAsync(ISession session)
    {
        const string hql = """
            select distinct p
            from Page p
            left join fetch p.AccessRules
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: GetPageRouteLookupQuery_GetPagesAsync.hql | HqlQuery
```hql
select distinct p
from Page p
left join fetch p.AccessRules
```

FILE: GetPageRouteLookupQuery_GetPageVersionsAsync.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler_GetPageVersionsAsync
{
    public static IQuery GetPageRouteLookupQuery_GetPageVersionsAsync(ISession session)
    {
        const string hql = """
            select v.PageId as PageId,
                   v.PageVersionId as PageVersionId,
                   v.Title as Title,
                   v.WorkFlowStatusId as WorkFlowStatusId,
                   v.CreateDate as CreateDate,
                   v.ExcludeFromSitemap as ExcludeFromSitemap,
                   v.PageTemplateId as PageTemplateId
            from PageVersion v
            join v.PageTemplate t
            where t.IsArchived = false
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: GetPageRouteLookupQuery_GetPageVersionsAsync.hql | HqlQuery
```hql
select v.PageId as PageId,
       v.PageVersionId as PageVersionId,
       v.Title as Title,
       v.WorkFlowStatusId as WorkFlowStatusId,
       v.CreateDate as CreateDate,
       v.ExcludeFromSitemap as ExcludeFromSitemap,
       v.PageTemplateId as PageTemplateId
from PageVersion v
join v.PageTemplate t
where t.IsArchived = false
```

FILE: GetPageRouteLookupQuery_GetPageTemplatesAsync.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler_GetPageTemplatesAsync
{
    public static IQuery GetPageRouteLookupQuery_GetPageTemplatesAsync(ISession session)
    {
        const string hql = """
            select t.PageTemplateId as PageTemplateId,
                   cast(case when exists (select r1.PageTemplateRegionId
                                          from PageTemplateRegion r1
                                          where r1.PageTemplateId = t.PageTemplateId
                                            and r1.IsCustomEntityRegion = false)
                             then 1 else 0 end as Boolean) as HasPageRegions,
                   cast(case when exists (select r2.PageTemplateRegionId
                                          from PageTemplateRegion r2
                                          where r2.PageTemplateId = t.PageTemplateId
                                            and r2.IsCustomEntityRegion = true)
                             then 1 else 0 end as Boolean) as HasCustomEntityRegions
            from PageTemplate t
            where t.IsArchived = false
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: GetPageRouteLookupQuery_GetPageTemplatesAsync.hql | HqlQuery
```hql
select t.PageTemplateId as PageTemplateId,
       cast(case when exists (select r1.PageTemplateRegionId
                              from PageTemplateRegion r1
                              where r1.PageTemplateId = t.PageTemplateId
                                and r1.IsCustomEntityRegion = false)
                 then 1 else 0 end as Boolean) as HasPageRegions,
       cast(case when exists (select r2.PageTemplateRegionId
                              from PageTemplateRegion r2
                              where r2.PageTemplateId = t.PageTemplateId
                                and r2.IsCustomEntityRegion = true)
                 then 1 else 0 end as Boolean) as HasCustomEntityRegions
from PageTemplate t
where t.IsArchived = false
```

FILE: GetPageRouteLookupQuery_GetAccessRulesAsync.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler_GetAccessRulesAsync
{
    public static IQuery GetPageRouteLookupQuery_GetAccessRulesAsync(ISession session)
    {
        const string hql = """
            select r
            from PageAccessRule r
            order by r.UserAreaCode, r.RoleId
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: GetPageRouteLookupQuery_GetAccessRulesAsync.hql | HqlQuery
```hql
select r
from PageAccessRule r
order by r.UserAreaCode, r.RoleId
```

FILE: GetPageSummariesByIdRangeQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageSummariesByIdRangeQueryHandler
{
    public static IQuery GetPageSummariesByIdRangeQuery(ISession session, short publishStatusQueryId, IEnumerable<int> PageIds)
    {
        const string hql = """
            select p
            from PagePublishStatusQuery q
            join q.Page p
            join fetch p.Creator
            join q.PageVersion v
            join v.PageTemplate t
            where q.PublishStatusQueryId = :publishStatusQueryId
              and t.IsArchived = false
              and q.PageId in (:PageIds)
            """;

        var ids = PageIds.ToArray();

        // An empty list matches no row, but "in ()" is not valid T-SQL.
        var query = ids.Length == 0
            ? session.CreateQuery(hql + " and 1 = 0").SetParameterList("PageIds", new[] { 0 }, NHibernateUtil.Int32)
            : session.CreateQuery(hql).SetParameterList("PageIds", ids, NHibernateUtil.Int32);

        return query.SetInt16("publishStatusQueryId", publishStatusQueryId);
    }
}
```

FILE: GetPageSummariesByIdRangeQuery.hql | HqlQuery
```hql
select p
from PagePublishStatusQuery q
join q.Page p
join fetch p.Creator
join q.PageVersion v
join v.PageTemplate t
where q.PublishStatusQueryId = :publishStatusQueryId
  and t.IsArchived = false
  and q.PageId in (:PageIds)
```

FILE: GetPageTemplateDetailsByIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplateDetailsByIdQueryHandler
{
    public static IQuery GetPageTemplateDetailsByIdQuery(ISession session, int PageTemplateId)
    {
        const string hql = """
            select distinct t
            from PageTemplate t
            left join fetch t.PageTemplateRegions
            where t.PageTemplateId = :PageTemplateId
            """;

        return session.CreateQuery(hql)
            .SetInt32("PageTemplateId", PageTemplateId);
    }
}
```

FILE: GetPageTemplateDetailsByIdQuery.hql | HqlQuery
```hql
select distinct t
from PageTemplate t
left join fetch t.PageTemplateRegions
where t.PageTemplateId = :PageTemplateId
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler
{
    public static IQuery GetPageVersionBlockEntityMicroSummariesByIdRangeQuery(
        ISession session,
        IEnumerable<int> PageVersionBlockIds,
        string EntityDefinitionCode,
        string Name)
    {
        const string hql = """
            select b.PageVersionBlockId as ChildEntityId,
                   v.PageId as RootEntityId,
                   v.Title as RootEntityTitle,
                   cast(:EntityDefinitionCode as String) as EntityDefinitionCode,
                   cast(:Name as String) as EntityDefinitionName,
                   cast(case when exists (select q.PageId
                                          from PagePublishStatusQuery q
                                          where q.PageVersionId = v.PageVersionId)
                             then 0 else 1 end as Boolean) as IsPreviousVersion
            from PageVersionBlock b
            join b.PageBlockType t
            join b.PageVersion v
            where t.IsArchived = false
              and b.PageVersionBlockId in (:PageVersionBlockIds)
            """;

        var ids = PageVersionBlockIds.ToArray();

        // An empty list matches no row, but "in ()" is not valid T-SQL.
        var query = ids.Length == 0
            ? session.CreateQuery(hql + " and 1 = 0").SetParameterList("PageVersionBlockIds", new[] { 0 }, NHibernateUtil.Int32)
            : session.CreateQuery(hql).SetParameterList("PageVersionBlockIds", ids, NHibernateUtil.Int32);

        return query
            .SetString("EntityDefinitionCode", EntityDefinitionCode)
            .SetString("Name", Name);
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQuery.hql | HqlQuery
```hql
select b.PageVersionBlockId as ChildEntityId,
       v.PageId as RootEntityId,
       v.Title as RootEntityTitle,
       cast(:EntityDefinitionCode as String) as EntityDefinitionCode,
       cast(:Name as String) as EntityDefinitionName,
       cast(case when exists (select q.PageId
                              from PagePublishStatusQuery q
                              where q.PageVersionId = v.PageVersionId)
                 then 0 else 1 end as Boolean) as IsPreviousVersion
from PageVersionBlock b
join b.PageBlockType t
join b.PageVersion v
where t.IsArchived = false
  and b.PageVersionBlockId in (:PageVersionBlockIds)
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery_ExecuteAsync.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdQueryHandler_ExecuteAsync
{
    public static IQuery GetPageVersionBlockRenderDetailsByIdQuery_ExecuteAsync(ISession session, int pageVersionBlockId)
    {
        const string hql = """
            select b as PageBlock,
                   t.FileName as BlockTypeFileName
            from PageVersionBlock b
            join b.PageBlockType t
            where t.IsArchived = false
              and b.PageVersionBlockId = :pageVersionBlockId
            """;

        return session.CreateQuery(hql)
            .SetInt32("pageVersionBlockId", pageVersionBlockId);
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery_ExecuteAsync.hql | HqlQuery
```hql
select b as PageBlock,
       t.FileName as BlockTypeFileName
from PageVersionBlock b
join b.PageBlockType t
where t.IsArchived = false
  and b.PageVersionBlockId = :pageVersionBlockId
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery_GetOrderedBlockIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIds
{
    public static IQuery GetPageVersionBlockRenderDetailsByIdQuery_GetOrderedBlockIds(
        ISession session,
        int PageVersionId,
        int PageTemplateRegionId)
    {
        const string hql = """
            select b.PageVersionBlockId
            from PageVersionBlock b
            join b.PageBlockType t
            where t.IsArchived = false
              and b.PageVersionId = :PageVersionId
              and b.PageTemplateRegionId = :PageTemplateRegionId
            order by b.Ordering
            """;

        return session.CreateQuery(hql)
            .SetInt32("PageVersionId", PageVersionId)
            .SetInt32("PageTemplateRegionId", PageTemplateRegionId);
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery_GetOrderedBlockIds.hql | HqlQuery
```hql
select b.PageVersionBlockId
from PageVersionBlock b
join b.PageBlockType t
where t.IsArchived = false
  and b.PageVersionId = :PageVersionId
  and b.PageTemplateRegionId = :PageTemplateRegionId
order by b.Ordering
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionEntityMicroSummariesByIdRangeQueryHandler
{
    public static IQuery GetPageVersionEntityMicroSummariesByIdRangeQuery(
        ISession session,
        IEnumerable<int> PageVersionIds,
        string EntityDefinitionCode,
        string Name)
    {
        const string hql = """
            select v.PageVersionId as ChildEntityId,
                   v.PageId as RootEntityId,
                   v.Title as RootEntityTitle,
                   cast(:EntityDefinitionCode as String) as EntityDefinitionCode,
                   cast(:Name as String) as EntityDefinitionName,
                   cast(case when exists (select q.PageId
                                          from PagePublishStatusQuery q
                                          where q.PageVersionId = v.PageVersionId)
                             then 0 else 1 end as Boolean) as IsPreviousVersion
            from PageVersion v
            where v.PageVersionId in (:PageVersionIds)
            """;

        var ids = PageVersionIds.ToArray();

        // An empty list matches no row, but "in ()" is not valid T-SQL.
        var query = ids.Length == 0
            ? session.CreateQuery(hql + " and 1 = 0").SetParameterList("PageVersionIds", new[] { 0 }, NHibernateUtil.Int32)
            : session.CreateQuery(hql).SetParameterList("PageVersionIds", ids, NHibernateUtil.Int32);

        return query
            .SetString("EntityDefinitionCode", EntityDefinitionCode)
            .SetString("Name", Name);
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQuery.hql | HqlQuery
```hql
select v.PageVersionId as ChildEntityId,
       v.PageId as RootEntityId,
       v.Title as RootEntityTitle,
       cast(:EntityDefinitionCode as String) as EntityDefinitionCode,
       cast(:Name as String) as EntityDefinitionName,
       cast(case when exists (select q.PageId
                              from PagePublishStatusQuery q
                              where q.PageVersionId = v.PageVersionId)
                 then 0 else 1 end as Boolean) as IsPreviousVersion
from PageVersion v
where v.PageVersionId in (:PageVersionIds)
```

FILE: GetPageVersionSummariesByPageIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionSummariesByPageIdQueryHandler
{
    public static IQuery GetPageVersionSummariesByPageIdQuery(ISession session, int id)
    {
        // WorkFlowStatus.Draft = 1.
        const string hql = """
            select v
            from PageVersion v
            join fetch v.Creator
            join fetch v.PageTemplate t
            left join fetch v.OpenGraphImageAsset
            where t.IsArchived = false
              and v.PageId = :id
            order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc,
                     v.CreateDate desc
            """;

        return session.CreateQuery(hql)
            .SetInt32("id", id);
    }
}
```

FILE: GetPageVersionSummariesByPageIdQuery.hql | HqlQuery
```hql
select v
from PageVersion v
join fetch v.Creator
join fetch v.PageTemplate t
left join fetch v.OpenGraphImageAsset
where t.IsArchived = false
  and v.PageId = :id
order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc,
         v.CreateDate desc
```

FILE: GetRoleDetailsByRoleCodeQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetRoleDetailsByRoleCodeQueryHandler
{
    public static IQuery GetRoleDetailsByRoleCodeQuery(ISession session)
    {
        const string hql = """
            select r
            from Role r
            where r.RoleCode is not null
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: GetRoleDetailsByRoleCodeQuery.hql | HqlQuery
```hql
select r
from Role r
where r.RoleCode is not null
```

FILE: GetUpdateCurrentUserCommandByIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUpdateCurrentUserCommandByIdQueryHandler
{
    public static IQuery GetUpdateCurrentUserCommandByIdQuery(ISession session, int userId)
    {
        const string hql = """
            select u.Email as Email,
                   u.FirstName as FirstName,
                   u.LastName as LastName
            from User u
            where u.IsSystemAccount = false
              and u.DeletedDate is null
              and u.DeactivatedDate is null
              and u.UserId = :userId
            """;

        return session.CreateQuery(hql)
            .SetInt32("userId", userId);
    }
}
```

FILE: GetUpdateCurrentUserCommandByIdQuery.hql | HqlQuery
```hql
select u.Email as Email,
       u.FirstName as FirstName,
       u.LastName as LastName
from User u
where u.IsSystemAccount = false
  and u.DeletedDate is null
  and u.DeactivatedDate is null
  and u.UserId = :userId
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageAccessRuleSetCommandByIdQueryHandler
{
    public static IQuery GetUpdatePageAccessRuleSetCommandByIdQuery(ISession session, int Id)
    {
        const string hql = """
            select distinct p
            from Page p
            left join fetch p.AccessRules
            where p.PageId = :Id
            """;

        return session.CreateQuery(hql)
            .SetInt32("Id", Id);
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQuery.hql | HqlQuery
```hql
select distinct p
from Page p
left join fetch p.AccessRules
where p.PageId = :Id
```

FILE: GetUpdatePageCommandByIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageCommandByIdQueryHandler
{
    public static IQuery GetUpdatePageCommandByIdQuery(ISession session, int Id)
    {
        const string hql = """
            select distinct p
            from Page p
            left join fetch p.PageTags pt
            left join fetch pt.Tag
            where p.PageId = :Id
            """;

        return session.CreateQuery(hql)
            .SetInt32("Id", Id);
    }
}
```

FILE: GetUpdatePageCommandByIdQuery.hql | HqlQuery
```hql
select distinct p
from Page p
left join fetch p.PageTags pt
left join fetch pt.Tag
where p.PageId = :Id
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler
{
    public static IQuery GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery(ISession session, int Id)
    {
        const string hql = """
            select distinct d
            from PageDirectory d
            left join fetch d.PageDirectoryPath
            left join fetch d.AccessRules
            where d.PageDirectoryId = :Id
            """;

        return session.CreateQuery(hql)
            .SetInt32("Id", Id);
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery.hql | HqlQuery
```hql
select distinct d
from PageDirectory d
left join fetch d.PageDirectoryPath
left join fetch d.AccessRules
where d.PageDirectoryId = :Id
```

FILE: GetUpdatePageDirectoryCommandByIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryCommandByIdQueryHandler
{
    public static IQuery GetUpdatePageDirectoryCommandByIdQuery(ISession session, int Id)
    {
        const string hql = """
            select d
            from PageDirectory d
            left join fetch d.PageDirectoryPath
            where d.PageDirectoryId = :Id
            """;

        return session.CreateQuery(hql)
            .SetInt32("Id", Id);
    }
}
```

FILE: GetUpdatePageDirectoryCommandByIdQuery.hql | HqlQuery
```hql
select d
from PageDirectory d
left join fetch d.PageDirectoryPath
where d.PageDirectoryId = :Id
```

FILE: GetUpdatePageDraftVersionCommandByIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDraftVersionCommandByIdQueryHandler
{
    public static IQuery GetUpdatePageDraftVersionCommandByIdQuery(ISession session, int Id, int draft)
    {
        const string hql = """
            select v.MetaDescription as MetaDescription,
                   v.OpenGraphDescription as OpenGraphDescription,
                   v.OpenGraphImageId as OpenGraphImageId,
                   v.OpenGraphTitle as OpenGraphTitle,
                   v.PageId as PageId,
                   cast(case when v.ExcludeFromSitemap = true then 0 else 1 end as Boolean) as ShowInSiteMap,
                   v.Title as Title
            from PageVersion v
            join v.PageTemplate t
            where t.IsArchived = false
              and v.PageId = :Id
              and v.WorkFlowStatusId = :draft
            """;

        // SingleOrDefault reads at most two rows, to detect a second one.
        return session.CreateQuery(hql)
            .SetInt32("Id", Id)
            .SetInt32("draft", draft)
            .SetMaxResults(2);
    }
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQuery.hql | HqlQuery
```hql
select v.MetaDescription as MetaDescription,
       v.OpenGraphDescription as OpenGraphDescription,
       v.OpenGraphImageId as OpenGraphImageId,
       v.OpenGraphTitle as OpenGraphTitle,
       v.PageId as PageId,
       cast(case when v.ExcludeFromSitemap = true then 0 else 1 end as Boolean) as ShowInSiteMap,
       v.Title as Title
from PageVersion v
join v.PageTemplate t
where t.IsArchived = false
  and v.PageId = :Id
  and v.WorkFlowStatusId = :draft
```

FILE: GetUpdatePageVersionBlockCommandByIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageVersionBlockCommandByIdQueryHandler
{
    public static IQuery GetUpdatePageVersionBlockCommandByIdQuery(ISession session, int Id)
    {
        const string hql = """
            select b as PageBlock,
                   t.FileName as BlockTypeFileName
            from PageVersionBlock b
            join b.PageBlockType t
            where b.PageVersionBlockId = :Id
            """;

        return session.CreateQuery(hql)
            .SetInt32("Id", Id);
    }
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQuery.hql | HqlQuery
```hql
select b as PageBlock,
       t.FileName as BlockTypeFileName
from PageVersionBlock b
join b.PageBlockType t
where b.PageVersionBlockId = :Id
```

FILE: GetUpdateUserCommandByIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUpdateUserCommandByIdQueryHandler
{
    public static IQuery GetUpdateUserCommandByIdQuery(ISession session, int Id)
    {
        const string hql = """
            select u
            from User u
            where u.DeletedDate is null
              and u.IsSystemAccount = false
              and u.UserId = :Id
            """;

        return session.CreateQuery(hql)
            .SetInt32("Id", Id);
    }
}
```

FILE: GetUpdateUserCommandByIdQuery.hql | HqlQuery
```hql
select u
from User u
where u.DeletedDate is null
  and u.IsSystemAccount = false
  and u.UserId = :Id
```

FILE: GetUserDetailsByIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserDetailsByIdQueryHandler
{
    public static IQuery GetUserDetailsByIdQuery(ISession session, int UserId)
    {
        const string hql = """
            select u
            from User u
            left join fetch u.Creator
            join fetch u.Role
            where u.UserId = :UserId
            """;

        return session.CreateQuery(hql)
            .SetInt32("UserId", UserId);
    }
}
```

FILE: GetUserDetailsByIdQuery.hql | HqlQuery
```hql
select u
from User u
left join fetch u.Creator
join fetch u.Role
where u.UserId = :UserId
```

FILE: GetUserMicroSummaryByEmailQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByEmailQueryHandler
{
    public static IQuery GetUserMicroSummaryByEmailQuery(ISession session, string UserAreaCode, string email)
    {
        const string hql = """
            select u
            from User u
            where u.UserAreaCode = :UserAreaCode
              and u.Email = :email
            """;

        // SingleOrDefault reads at most two rows, to detect a second one.
        return session.CreateQuery(hql)
            .SetAnsiString("UserAreaCode", UserAreaCode)
            .SetString("email", email)
            .SetMaxResults(2);
    }
}
```

FILE: GetUserMicroSummaryByEmailQuery.hql | HqlQuery
```hql
select u
from User u
where u.UserAreaCode = :UserAreaCode
  and u.Email = :email
```

FILE: GetUserMicroSummaryByIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByIdQueryHandler
{
    public static IQuery GetUserMicroSummaryByIdQuery(ISession session, int UserId)
    {
        const string hql = """
            select u
            from User u
            where u.UserId = :UserId
            """;

        return session.CreateQuery(hql)
            .SetInt32("UserId", UserId);
    }
}
```

FILE: GetUserMicroSummaryByIdQuery.hql | HqlQuery
```hql
select u
from User u
where u.UserId = :UserId
```

FILE: GetUserMicroSummaryByUsernameQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByUsernameQueryHandler
{
    public static IQuery GetUserMicroSummaryByUsernameQuery(ISession session, string UserAreaCode, string uniqueUsername)
    {
        const string hql = """
            select u
            from User u
            where u.UserAreaCode = :UserAreaCode
              and u.UniqueUsername = :uniqueUsername
            """;

        // SingleOrDefault reads at most two rows, to detect a second one.
        return session.CreateQuery(hql)
            .SetAnsiString("UserAreaCode", UserAreaCode)
            .SetString("uniqueUsername", uniqueUsername)
            .SetMaxResults(2);
    }
}
```

FILE: GetUserMicroSummaryByUsernameQuery.hql | HqlQuery
```hql
select u
from User u
where u.UserAreaCode = :UserAreaCode
  and u.UniqueUsername = :uniqueUsername
```

FILE: GetUserSummaryByIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserSummaryByIdQueryHandler
{
    public static IQuery GetUserSummaryByIdQuery(ISession session, int UserId)
    {
        const string hql = """
            select u
            from User u
            join fetch u.Role
            left join fetch u.Creator
            where u.UserId = :UserId
            """;

        return session.CreateQuery(hql)
            .SetInt32("UserId", UserId);
    }
}
```

FILE: GetUserSummaryByIdQuery.hql | HqlQuery
```hql
select u
from User u
join fetch u.Role
left join fetch u.Creator
where u.UserId = :UserId
```

FILE: ValidateUserAccountVerificationByEmailQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class ValidateUserAccountVerificationByEmailQueryHandler
{
    public static IQuery ValidateUserAccountVerificationByEmailQuery(ISession session, int userId)
    {
        const string hql = """
            select u.Email
            from User u
            where u.UserId = :userId
            """;

        return session.CreateQuery(hql)
            .SetInt32("userId", userId);
    }
}
```

FILE: ValidateUserAccountVerificationByEmailQuery.hql | HqlQuery
```hql
select u.Email
from User u
where u.UserId = :userId
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's e-mail address as automatic context; it was ignored.",
    "The interface supplied a system prompt with agent instructions, environment details (working directory, operating system, shell, current date) and the model name; only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of EF Core and NHibernate alone.",
    "Naming: a query method is named after its handler without the suffix 'Handler' (GetAllActiveLocalesQueryHandler -> GetAllActiveLocalesQuery). Where a handler holds several live queries, the name of the source method that runs the query is appended (GetPageRouteLookupQuery_GetPagesAsync). The static class keeps the handler name, because a C# member cannot have the name of its class.",
    "Parameters keep the exact spelling of the source: the last member name for values read from an object (query.PageId -> PageId, query.Id -> Id, dbPage.PageDirectoryId -> PageDirectoryId, page.PageVersionId -> PageVersionId), and the variable name for local variables (pageVersionId, userId, email, uniqueUsername, versionIds).",
    "The captured local variables publishStatusQueryId (PublishStatusQuery.Latest) and draft (WorkFlowStatus.Draft) are parameters of the source queries and stay method parameters; the caller passes their values.",
    "definition.Name and definition.EntityDefinitionCode are application values that the source puts into its projections. They are the method parameters Name and EntityDefinitionCode and are returned as columns, so that the rows hold the same members.",
    "The enum WorkFlowStatus is not in the input. Its values Draft = 1 and Published = 4 are taken from knowledge of Cofoundry and stand as literals in the ORDER BY of GetPageDetailsByIdQuery and GetPageVersionSummariesByPageIdQuery.",
    "Queries that exist in the input only as comments were not translated: the region query of GetPageRegionDetailsByPageVersionId, the PagePublishStatusQueries branches of GetPageRenderDetailsById, GetPageRenderDetailsByIdRange and GetPageRenderSummaryById, and the page count of GetPageTemplateDetailsById.",
    "Mapping, permission, cache, logging and command code of the handlers is not data access and was not translated.",
    "The input applies SettingMap and RewriteRuleMap but contains neither these maps nor their entities, so they are not mapped. DbConstants.CofoundrySchema is replaced by {{schema}}.",
    "CreateAuditableMappingHelper and UpdateAuditableMappingHelper are not in the input. They are assumed to map Creator/CreatorId, Updater/UpdaterId and to mark CreateDate and UpdateDate as UTC.",
    "IsUtc() is translated as the type UtcDateTime, which returns DateTimeKind.Utc. User.AccountVerifiedDate and PageVersionBlock.UpdateDate are not marked as UTC in the input and use the type DateTime.",
    "IsCharType(n) is taken as char(n) and IsNVarCharMaxType() as nvarchar(max); they are mapped as AnsiString with a length and as StringClob. UserAreaCodeForSignInRedirect takes the char(3) type of the key it refers to.",
    "Integer keys without other configuration are identity columns, by the EF Core convention. PageDirectoryPath takes its key from PageDirectory, and UserArea has an assigned key.",
    "Foreign key properties are the writable mapping of their columns; the associations over the same columns are mapped with insert=false and update=false.",
    "Collections are mapped as inverse sets and initialised with HashSet instead of List, because NHibernate cannot fetch several bags in one query. The property type stays ICollection<T>. The order inside a collection is not defined.",
    "Entities with a composite key override Equals and GetHashCode, as NHibernate requires. Public methods of entities are virtual, as its proxies require.",
    "Navigation getters that throw NavigationPropertyNotInitializedException became plain virtual properties: that exception type is not in the input, and NHibernate loads associations lazily.",
    "The interfaces of the entities are not in the input and were dropped, as were the Obsolete attributes. Role.IsAnonymousRole and Role.IsSuperAdminRole were left out because they depend on constants that are not in the input.",
    "Queries that return PageDirectory as root also fetch PageDirectoryPath, although the source does not include it: NHibernate loads the inverse side of a one-to-one eagerly and would otherwise issue one more select per directory. The returned rows do not change.",
    "FirstOrDefault is translated as SetMaxResults(1). In GetPageDetailsByIdQuery and GetPageRenderDetailsByIdQuery_QueryPageAsync a collection is fetched, so NHibernate applies this limit in memory to the distinct root entities.",
    "SingleOrDefault is translated without a limit where a primary key is filtered, and as SetMaxResults(2) elsewhere. The exception on a second row is left to the caller, for example through UniqueResult.",
    "Queries that fetch a collection without a limit use 'select distinct', so that each root entity is returned once.",
    "GetPageVersionSummariesByPageIdQuery returns the ordered, unpaged query. The source pages it with ToPagedResultAsync, which is not in the input; the caller can add SetFirstResult and SetMaxResults.",
    "ToDictionary, GroupBy and the ordering after materialisation run in the application in the source and are not part of the translated queries. GetRoleDetailsByRoleCodeQuery therefore returns Role entities.",
    "Projections return object[] rows with aliases named after the members of the source projection. NumPages is returned as Int64, because count in HQL has this type; the source has an int.",
    "An empty id list returns no rows, as in the source; the C# code appends 'and 1 = 0' to the HQL in that case. Each id is one SQL parameter, so lists near the SQL Server limit of 2100 parameters are not supported.",
    "Rows with equal sort values, and rows of queries without ORDER BY, have no defined order in either framework."
  ]
}
```