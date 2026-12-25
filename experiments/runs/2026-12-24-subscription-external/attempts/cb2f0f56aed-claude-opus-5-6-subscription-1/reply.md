FILE: EmailDomain.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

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

public class ImageAsset
{
    public virtual int ImageAssetId { get; set; }

    public virtual string FileName { get; set; } = string.Empty;

    public virtual string FileNameOnDisk { get; set; } = string.Empty;

    public virtual string FileExtension { get; set; } = string.Empty;

    public virtual string VerificationToken { get; set; } = string.Empty;

    public virtual int WidthInPixels { get; set; }

    public virtual int HeightInPixels { get; set; }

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

    public virtual bool IsCustomEntityTemplate()
    {
        return !string.IsNullOrWhiteSpace(CustomEntityDefinitionCode);
    }
}
```

FILE: PageTemplateRegion.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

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

public class Permission
{
    public virtual int PermissionId { get; set; }

    public virtual string? EntityDefinitionCode { get; set; }

    public virtual string PermissionCode { get; set; } = string.Empty;

    public virtual ICollection<RolePermission> RolePermissions { get; set; } = new HashSet<RolePermission>();

    public virtual string? GetUniqueCode()
    {
        var code = EntityDefinitionCode + PermissionCode;
        if (code == null)
        {
            return null;
        }

        return code.ToUpperInvariant();
    }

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

    public virtual bool IsEnabled()
    {
        return !DeletedDate.HasValue && !DeactivatedDate.HasValue;
    }

    public virtual bool CanSignIn()
    {
        return !IsSystemAccount && !DeletedDate.HasValue && !DeactivatedDate.HasValue;
    }
}
```

FILE: UserArea.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class UserArea
{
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

  <class name="EmailDomain" table="`EmailDomain`" schema="{{schema}}">
    <id name="EmailDomainId" column="EmailDomainId">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" length="255" not-null="true" />
    <property name="NameHash" column="NameHash" length="32" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <set name="Users" inverse="true">
      <key column="EmailDomainId" />
      <one-to-many class="User" />
    </set>
  </class>

  <class name="ImageAsset" table="`ImageAsset`" schema="{{schema}}">
    <id name="ImageAssetId" column="ImageAssetId">
      <generator class="identity" />
    </id>
    <property name="FileName" column="FileName" length="130" not-null="true" />
    <property name="FileNameOnDisk" column="FileNameOnDisk" type="AnsiString" length="50" not-null="true" />
    <property name="FileExtension" column="FileExtension" length="30" not-null="true" />
    <property name="VerificationToken" column="VerificationToken" type="AnsiString" length="6" not-null="true" />
    <property name="WidthInPixels" column="WidthInPixels" not-null="true" />
    <property name="HeightInPixels" column="HeightInPixels" not-null="true" />
    <property name="DefaultAnchorLocation" column="ImageCropAnchorLocationId" />
    <property name="Title" column="Title" length="130" not-null="true" />
    <property name="FileSizeInBytes" column="FileSizeInBytes" not-null="true" />
    <property name="FileUpdateDate" column="FileUpdateDate" type="UtcDateTime" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" not-null="true" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
    <property name="UpdateDate" column="UpdateDate" type="UtcDateTime" not-null="true" />
    <property name="UpdaterId" column="UpdaterId" not-null="true" />
    <many-to-one name="Updater" class="User" column="UpdaterId" insert="false" update="false" />
    <set name="ImageAssetGroupItems" inverse="true">
      <key column="ImageAssetId" />
      <one-to-many class="ImageAssetGroupItem" />
    </set>
    <set name="ImageAssetTags" inverse="true">
      <key column="ImageAssetId" />
      <one-to-many class="ImageAssetTag" />
    </set>
  </class>

  <class name="ImageAssetGroup" table="`ImageAssetGroup`" schema="{{schema}}">
    <id name="ImageAssetGroupId" column="ImageAssetGroupId">
      <generator class="identity" />
    </id>
    <property name="GroupName" column="GroupName" length="64" not-null="true" />
    <property name="ParentImageAssetGroupId" column="ParentImageAssetGroupId" />
    <many-to-one name="ParentImageAssetGroup" class="ImageAssetGroup" column="ParentImageAssetGroupId" insert="false" update="false" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" not-null="true" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
    <set name="ImageAssetGroupItems" inverse="true">
      <key column="ImageAssetGroupId" />
      <one-to-many class="ImageAssetGroupItem" />
    </set>
    <set name="ChildImageAssetGroups" inverse="true">
      <key column="ParentImageAssetGroupId" />
      <one-to-many class="ImageAssetGroup" />
    </set>
  </class>

  <class name="ImageAssetGroupItem" table="`ImageAssetGroupItem`" schema="{{schema}}">
    <composite-id>
      <key-property name="ImageAssetId" column="ImageAssetId" />
      <key-property name="ImageAssetGroupId" column="ImageAssetGroupId" />
    </composite-id>
    <many-to-one name="ImageAsset" class="ImageAsset" column="ImageAssetId" insert="false" update="false" />
    <many-to-one name="ImageAssetGroup" class="ImageAssetGroup" column="ImageAssetGroupId" insert="false" update="false" />
    <property name="Ordering" column="Ordering" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" not-null="true" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="ImageAssetTag" table="`ImageAssetTag`" schema="{{schema}}">
    <composite-id>
      <key-property name="ImageAssetId" column="ImageAssetId" />
      <key-property name="TagId" column="TagId" />
    </composite-id>
    <many-to-one name="ImageAsset" class="ImageAsset" column="ImageAssetId" insert="false" update="false" />
    <many-to-one name="Tag" class="Tag" column="TagId" insert="false" update="false" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" not-null="true" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="Locale" table="`Locale`" schema="{{schema}}">
    <id name="LocaleId" column="LocaleId">
      <generator class="identity" />
    </id>
    <property name="ParentLocaleId" column="ParentLocaleId" />
    <many-to-one name="ParentLocale" class="Locale" column="ParentLocaleId" insert="false" update="false" />
    <property name="IETFLanguageTag" column="IETFLanguageTag" length="16" not-null="true" />
    <property name="LocaleName" column="LocaleName" length="64" not-null="true" />
    <property name="IsActive" column="IsActive" not-null="true" />
    <set name="ChildLocales" inverse="true">
      <key column="ParentLocaleId" />
      <one-to-many class="Locale" />
    </set>
  </class>

  <class name="Page" table="`Page`" schema="{{schema}}">
    <id name="PageId" column="PageId">
      <generator class="identity" />
    </id>
    <property name="PageDirectoryId" column="PageDirectoryId" not-null="true" />
    <many-to-one name="PageDirectory" class="PageDirectory" column="PageDirectoryId" insert="false" update="false" />
    <property name="LocaleId" column="LocaleId" />
    <many-to-one name="Locale" class="Locale" column="LocaleId" insert="false" update="false" />
    <property name="UrlPath" column="UrlPath" length="200" not-null="true" />
    <property name="PageTypeId" column="PageTypeId" not-null="true" />
    <property name="CustomEntityDefinitionCode" column="CustomEntityDefinitionCode" type="AnsiString" length="6" />
    <property name="PublishStatusCode" column="PublishStatusCode" type="AnsiString" length="1" not-null="true" />
    <property name="PublishDate" column="PublishDate" type="UtcDateTime" />
    <property name="LastPublishDate" column="LastPublishDate" type="UtcDateTime" />
    <property name="AccessRuleViolationActionId" column="AccessRuleViolationActionId" not-null="true" />
    <property name="UserAreaCodeForSignInRedirect" column="UserAreaCodeForSignInRedirect" type="AnsiString" length="3" />
    <many-to-one name="UserAreaForSignInRedirect" class="UserArea" column="UserAreaCodeForSignInRedirect" insert="false" update="false" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" not-null="true" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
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

  <class name="PageAccessRule" table="`PageAccessRule`" schema="{{schema}}">
    <id name="PageAccessRuleId" column="PageAccessRuleId">
      <generator class="identity" />
    </id>
    <property name="PageId" column="PageId" not-null="true" />
    <many-to-one name="Page" class="Page" column="PageId" insert="false" update="false" />
    <property name="UserAreaCode" column="UserAreaCode" type="AnsiString" length="3" not-null="true" />
    <many-to-one name="UserArea" class="UserArea" column="UserAreaCode" insert="false" update="false" />
    <property name="RoleId" column="RoleId" />
    <many-to-one name="Role" class="Role" column="RoleId" insert="false" update="false" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" not-null="true" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="PageBlockType" table="`PageBlockType`" schema="{{schema}}">
    <id name="PageBlockTypeId" column="PageBlockTypeId">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" length="50" not-null="true" />
    <property name="Description" column="Description" type="StringClob" />
    <property name="FileName" column="FileName" length="50" not-null="true" />
    <property name="IsArchived" column="IsArchived" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="UpdateDate" column="UpdateDate" type="UtcDateTime" not-null="true" />
    <set name="PageBlockTemplates" inverse="true">
      <key column="PageBlockTypeId" />
      <one-to-many class="PageBlockTypeTemplate" />
    </set>
    <set name="PageVersionBlocks" inverse="true">
      <key column="PageBlockTypeId" />
      <one-to-many class="PageVersionBlock" />
    </set>
  </class>

  <class name="PageBlockTypeTemplate" table="`PageBlockTypeTemplate`" schema="{{schema}}">
    <id name="PageBlockTypeTemplateId" column="PageBlockTypeTemplateId">
      <generator class="identity" />
    </id>
    <property name="PageBlockTypeId" column="PageBlockTypeId" not-null="true" />
    <many-to-one name="PageBlockType" class="PageBlockType" column="PageBlockTypeId" insert="false" update="false" />
    <property name="Name" column="Name" length="50" not-null="true" />
    <property name="Description" column="Description" type="StringClob" />
    <property name="FileName" column="FileName" length="50" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
  </class>

  <class name="PageDirectory" table="`PageDirectory`" schema="{{schema}}">
    <id name="PageDirectoryId" column="PageDirectoryId">
      <generator class="identity" />
    </id>
    <property name="ParentPageDirectoryId" column="ParentPageDirectoryId" />
    <many-to-one name="ParentPageDirectory" class="PageDirectory" column="ParentPageDirectoryId" insert="false" update="false" />
    <property name="Name" column="Name" length="200" />
    <property name="UrlPath" column="UrlPath" length="200" not-null="true" />
    <property name="AccessRuleViolationActionId" column="AccessRuleViolationActionId" />
    <property name="UserAreaCodeForSignInRedirect" column="UserAreaCodeForSignInRedirect" type="AnsiString" length="3" />
    <many-to-one name="UserAreaForSignInRedirect" class="UserArea" column="UserAreaCodeForSignInRedirect" insert="false" update="false" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" not-null="true" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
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

  <class name="PageDirectoryAccessRule" table="`PageDirectoryAccessRule`" schema="{{schema}}">
    <id name="PageDirectoryAccessRuleId" column="PageDirectoryAccessRuleId">
      <generator class="identity" />
    </id>
    <property name="PageDirectoryId" column="PageDirectoryId" not-null="true" />
    <many-to-one name="PageDirectory" class="PageDirectory" column="PageDirectoryId" insert="false" update="false" />
    <property name="UserAreaCode" column="UserAreaCode" type="AnsiString" length="3" not-null="true" />
    <many-to-one name="UserArea" class="UserArea" column="UserAreaCode" insert="false" update="false" />
    <property name="RoleId" column="RoleId" />
    <many-to-one name="Role" class="Role" column="RoleId" insert="false" update="false" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" not-null="true" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="PageDirectoryClosure" table="`PageDirectoryClosure`" schema="{{schema}}">
    <composite-id>
      <key-property name="AncestorPageDirectoryId" column="AncestorPageDirectoryId" />
      <key-property name="DescendantPageDirectoryId" column="DescendantPageDirectoryId" />
    </composite-id>
    <many-to-one name="AncestorPageDirectory" class="PageDirectory" column="AncestorPageDirectoryId" insert="false" update="false" />
    <many-to-one name="DescendantPageDirectory" class="PageDirectory" column="DescendantPageDirectoryId" insert="false" update="false" />
    <property name="Distance" column="Distance" not-null="true" />
  </class>

  <class name="PageDirectoryLocale" table="`PageDirectoryLocale`" schema="{{schema}}">
    <id name="PageDirectoryLocaleId" column="PageDirectoryLocaleId">
      <generator class="identity" />
    </id>
    <property name="PageDirectoryId" column="PageDirectoryId" not-null="true" />
    <many-to-one name="PageDirectory" class="PageDirectory" column="PageDirectoryId" insert="false" update="false" />
    <property name="LocaleId" column="LocaleId" not-null="true" />
    <many-to-one name="Locale" class="Locale" column="LocaleId" insert="false" update="false" />
    <property name="UrlPath" column="UrlPath" length="64" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" not-null="true" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="PageDirectoryPath" table="`PageDirectoryPath`" schema="{{schema}}">
    <id name="PageDirectoryId" column="PageDirectoryId">
      <generator class="foreign">
        <param name="property">PageDirectory</param>
      </generator>
    </id>
    <one-to-one name="PageDirectory" class="PageDirectory" constrained="true" />
    <property name="Depth" column="Depth" not-null="true" />
    <property name="FullUrlPath" column="FullUrlPath" type="StringClob" not-null="true" />
  </class>

  <class name="PageGroup" table="`PageGroup`" schema="{{schema}}">
    <id name="PageGroupId" column="PageGroupId">
      <generator class="identity" />
    </id>
    <property name="GroupName" column="GroupName" length="64" not-null="true" />
    <property name="ParentGroupId" column="ParentPageGroupId" />
    <many-to-one name="ParentPageGroup" class="PageGroup" column="ParentPageGroupId" insert="false" update="false" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" not-null="true" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
    <set name="PageGroupItems" inverse="true">
      <key column="PageGroupId" />
      <one-to-many class="PageGroupItem" />
    </set>
    <set name="ChildPageGroups" inverse="true">
      <key column="ParentPageGroupId" />
      <one-to-many class="PageGroup" />
    </set>
  </class>

  <class name="PageGroupItem" table="`PageGroupItem`" schema="{{schema}}">
    <composite-id>
      <key-property name="PageId" column="PageId" />
      <key-property name="PageGroupId" column="PageGroupId" />
    </composite-id>
    <many-to-one name="Page" class="Page" column="PageId" insert="false" update="false" />
    <many-to-one name="PageGroup" class="PageGroup" column="PageGroupId" insert="false" update="false" />
    <property name="Ordering" column="Ordering" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" not-null="true" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="PagePublishStatusQuery" table="`PagePublishStatusQuery`" schema="{{schema}}">
    <composite-id>
      <key-property name="PageId" column="PageId" />
      <key-property name="PublishStatusQueryId" column="PublishStatusQueryId" />
    </composite-id>
    <property name="PageVersionId" column="PageVersionId" not-null="true" />
    <many-to-one name="Page" class="Page" column="PageId" insert="false" update="false" />
    <many-to-one name="PageVersion" class="PageVersion" column="PageVersionId" insert="false" update="false" />
  </class>

  <class name="PageTag" table="`PageTag`" schema="{{schema}}">
    <composite-id>
      <key-property name="PageId" column="PageId" />
      <key-property name="TagId" column="TagId" />
    </composite-id>
    <many-to-one name="Page" class="Page" column="PageId" insert="false" update="false" />
    <many-to-one name="Tag" class="Tag" column="TagId" insert="false" update="false" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" not-null="true" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="PageTemplate" table="`PageTemplate`" schema="{{schema}}">
    <id name="PageTemplateId" column="PageTemplateId">
      <generator class="identity" />
    </id>
    <property name="PageTypeId" column="PageTypeId" not-null="true" />
    <property name="FileName" column="FileName" length="100" not-null="true" />
    <property name="FullPath" column="FullPath" length="400" not-null="true" />
    <property name="Name" column="Name" length="100" not-null="true" />
    <property name="Description" column="Description" type="StringClob" />
    <property name="CustomEntityDefinitionCode" column="CustomEntityDefinitionCode" type="AnsiString" length="6" />
    <property name="CustomEntityModelType" column="CustomEntityModelType" length="400" />
    <property name="IsArchived" column="IsArchived" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="UpdateDate" column="UpdateDate" type="UtcDateTime" not-null="true" />
    <set name="PageTemplateRegions" inverse="true">
      <key column="PageTemplateId" />
      <one-to-many class="PageTemplateRegion" />
    </set>
    <set name="PageVersions" inverse="true">
      <key column="PageTemplateId" />
      <one-to-many class="PageVersion" />
    </set>
  </class>

  <class name="PageTemplateRegion" table="`PageTemplateRegion`" schema="{{schema}}">
    <id name="PageTemplateRegionId" column="PageTemplateRegionId">
      <generator class="identity" />
    </id>
    <property name="PageTemplateId" column="PageTemplateId" not-null="true" />
    <many-to-one name="PageTemplate" class="PageTemplate" column="PageTemplateId" insert="false" update="false" />
    <property name="Name" column="Name" length="50" not-null="true" />
    <property name="IsCustomEntityRegion" column="IsCustomEntityRegion" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="UpdateDate" column="UpdateDate" type="UtcDateTime" not-null="true" />
    <set name="PageVersionBlocks" inverse="true">
      <key column="PageTemplateRegionId" />
      <one-to-many class="PageVersionBlock" />
    </set>
  </class>

  <class name="PageVersion" table="`PageVersion`" schema="{{schema}}">
    <id name="PageVersionId" column="PageVersionId">
      <generator class="identity" />
    </id>
    <property name="PageId" column="PageId" not-null="true" />
    <many-to-one name="Page" class="Page" column="PageId" insert="false" update="false" />
    <property name="PageTemplateId" column="PageTemplateId" not-null="true" />
    <many-to-one name="PageTemplate" class="PageTemplate" column="PageTemplateId" insert="false" update="false" />
    <property name="DisplayVersion" column="DisplayVersion" not-null="true" />
    <property name="Title" column="Title" length="300" not-null="true" />
    <property name="MetaDescription" column="MetaDescription" length="300" />
    <property name="WorkFlowStatusId" column="WorkFlowStatusId" not-null="true" />
    <property name="ExcludeFromSitemap" column="ExcludeFromSitemap" not-null="true" />
    <property name="OpenGraphTitle" column="OpenGraphTitle" length="300" />
    <property name="OpenGraphDescription" column="OpenGraphDescription" type="StringClob" />
    <property name="OpenGraphImageId" column="OpenGraphImageId" />
    <many-to-one name="OpenGraphImageAsset" class="ImageAsset" column="OpenGraphImageId" insert="false" update="false" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" not-null="true" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
    <set name="PagePublishStatusQueries" inverse="true">
      <key column="PageVersionId" />
      <one-to-many class="PagePublishStatusQuery" />
    </set>
    <set name="PageVersionBlocks" inverse="true">
      <key column="PageVersionId" />
      <one-to-many class="PageVersionBlock" />
    </set>
  </class>

  <class name="PageVersionBlock" table="`PageVersionBlock`" schema="{{schema}}">
    <id name="PageVersionBlockId" column="PageVersionBlockId">
      <generator class="identity" />
    </id>
    <property name="PageVersionId" column="PageVersionId" not-null="true" />
    <many-to-one name="PageVersion" class="PageVersion" column="PageVersionId" insert="false" update="false" />
    <property name="PageTemplateRegionId" column="PageTemplateRegionId" not-null="true" />
    <many-to-one name="PageTemplateRegion" class="PageTemplateRegion" column="PageTemplateRegionId" insert="false" update="false" />
    <property name="PageBlockTypeId" column="PageBlockTypeId" not-null="true" />
    <many-to-one name="PageBlockType" class="PageBlockType" column="PageBlockTypeId" insert="false" update="false" />
    <property name="SerializedData" column="SerializedData" type="StringClob" not-null="true" />
    <property name="Ordering" column="Ordering" not-null="true" />
    <property name="PageBlockTypeTemplateId" column="PageBlockTypeTemplateId" />
    <many-to-one name="PageBlockTypeTemplate" class="PageBlockTypeTemplate" column="PageBlockTypeTemplateId" insert="false" update="false" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" not-null="true" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
    <property name="UpdateDate" column="UpdateDate" not-null="true" />
  </class>

  <class name="Permission" table="`Permission`" schema="{{schema}}">
    <id name="PermissionId" column="PermissionId">
      <generator class="identity" />
    </id>
    <property name="EntityDefinitionCode" column="EntityDefinitionCode" type="AnsiString" length="6" />
    <property name="PermissionCode" column="PermissionCode" type="AnsiString" length="6" not-null="true" />
    <set name="RolePermissions" inverse="true">
      <key column="PermissionId" />
      <one-to-many class="RolePermission" />
    </set>
  </class>

  <class name="Role" table="`Role`" schema="{{schema}}">
    <id name="RoleId" column="RoleId">
      <generator class="identity" />
    </id>
    <property name="Title" column="Title" length="50" not-null="true" />
    <property name="RoleCode" column="RoleCode" type="AnsiString" length="3" />
    <property name="UserAreaCode" column="UserAreaCode" type="AnsiString" length="3" not-null="true" />
    <many-to-one name="UserArea" class="UserArea" column="UserAreaCode" insert="false" update="false" />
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

  <class name="RolePermission" table="`RolePermission`" schema="{{schema}}">
    <composite-id>
      <key-property name="RoleId" column="RoleId" />
      <key-property name="PermissionId" column="PermissionId" />
    </composite-id>
    <many-to-one name="Role" class="Role" column="RoleId" insert="false" update="false" />
    <many-to-one name="Permission" class="Permission" column="PermissionId" insert="false" update="false" />
  </class>

  <class name="Tag" table="`Tag`" schema="{{schema}}">
    <id name="TagId" column="TagId">
      <generator class="identity" />
    </id>
    <property name="TagText" column="TagText" length="32" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
  </class>

  <class name="User" table="`User`" schema="{{schema}}">
    <id name="UserId" column="UserId">
      <generator class="identity" />
    </id>
    <property name="FirstName" column="FirstName" length="32" />
    <property name="LastName" column="LastName" length="32" />
    <property name="DisplayName" column="DisplayName" length="150" />
    <property name="Email" column="Email" length="150" />
    <property name="UniqueEmail" column="UniqueEmail" length="150" />
    <property name="Username" column="Username" length="150" not-null="true" />
    <property name="UniqueUsername" column="UniqueUsername" length="150" not-null="true" />
    <property name="EmailDomainId" column="EmailDomainId" />
    <many-to-one name="EmailDomain" class="EmailDomain" column="EmailDomainId" insert="false" update="false" />
    <property name="Password" column="Password" type="StringClob" />
    <property name="PasswordHashVersion" column="PasswordHashVersion" />
    <property name="SecurityStamp" column="SecurityStamp" type="StringClob" not-null="true" />
    <property name="DeletedDate" column="DeletedDate" type="UtcDateTime" />
    <property name="DeactivatedDate" column="DeactivatedDate" type="UtcDateTime" />
    <property name="LastPasswordChangeDate" column="LastPasswordChangeDate" type="UtcDateTime" not-null="true" />
    <property name="LastSignInDate" column="LastSignInDate" type="UtcDateTime" />
    <property name="PreviousSignInDate" column="PreviousSignInDate" type="UtcDateTime" />
    <property name="RequirePasswordChange" column="RequirePasswordChange" not-null="true" />
    <property name="RoleId" column="RoleId" not-null="true" />
    <many-to-one name="Role" class="Role" column="RoleId" insert="false" update="false" />
    <property name="UserAreaCode" column="UserAreaCode" type="AnsiString" length="3" not-null="true" />
    <many-to-one name="UserArea" class="UserArea" column="UserAreaCode" insert="false" update="false" />
    <property name="IsSystemAccount" column="IsSystemAccount" />
    <property name="AccountVerifiedDate" column="AccountVerifiedDate" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="UserArea" table="`UserArea`" schema="{{schema}}">
    <id name="UserAreaCode" column="UserAreaCode" type="AnsiString" length="3">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" length="20" />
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

FILE: AuthenticateUserCredentials.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class AuthenticateUserCredentialsQuery
{
    private const string Hql = """
        select u
        from User u
        where u.UserAreaCode = :userAreaCode
          and u.IsSystemAccount = false
          and u.DeletedDate is null
          and u.DeactivatedDate is null
          and u.UniqueUsername = :uniqueUsername
        """;

    public static IQuery AuthenticateUserCredentials(ISession session, string userAreaCode, string uniqueUsername)
    {
        return session.CreateQuery(Hql)
            .SetParameter("userAreaCode", userAreaCode, NHibernateUtil.AnsiString)
            .SetParameter("uniqueUsername", uniqueUsername, NHibernateUtil.String)
            .SetMaxResults(1);
    }
}
```

FILE: AuthenticateUserCredentials.hql | HqlQuery
```sql
select u
from User u
where u.UserAreaCode = :userAreaCode
  and u.IsSystemAccount = false
  and u.DeletedDate is null
  and u.DeactivatedDate is null
  and u.UniqueUsername = :uniqueUsername
```

FILE: GetAllActiveLocales.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllActiveLocalesQuery
{
    private const string Hql = """
        select l
        from Locale l
        where l.IsActive = true
        order by l.LocaleName
        """;

    public static IQuery GetAllActiveLocales(ISession session)
    {
        return session.CreateQuery(Hql)
            .SetReadOnly(true);
    }
}
```

FILE: GetAllActiveLocales.hql | HqlQuery
```sql
select l
from Locale l
where l.IsActive = true
order by l.LocaleName
```

FILE: GetAllPageBlockTypeSummaries.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageBlockTypeSummariesQuery
{
    private const string Hql = """
        select distinct t
        from PageBlockType t
        left join fetch t.PageBlockTemplates
        where t.IsArchived = false
        order by t.Name
        """;

    public static IQuery GetAllPageBlockTypeSummaries(ISession session)
    {
        return session.CreateQuery(Hql)
            .SetReadOnly(true);
    }
}
```

FILE: GetAllPageBlockTypeSummaries.hql | HqlQuery
```sql
select distinct t
from PageBlockType t
left join fetch t.PageBlockTemplates
where t.IsArchived = false
order by t.Name
```

FILE: GetAllPageDirectoryRoutes.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageDirectoryRoutesQuery
{
    private const string Hql = """
        select distinct d
        from PageDirectory d
        left join fetch d.AccessRules
        left join fetch d.PageDirectoryLocales
        left join fetch d.PageDirectoryPath
        """;

    public static IQuery GetAllPageDirectoryRoutes(ISession session)
    {
        return session.CreateQuery(Hql)
            .SetReadOnly(true);
    }
}
```

FILE: GetAllPageDirectoryRoutes.hql | HqlQuery
```sql
select distinct d
from PageDirectory d
left join fetch d.AccessRules
left join fetch d.PageDirectoryLocales
left join fetch d.PageDirectoryPath
```

FILE: GetAllPageGroupMicroSummaries.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupMicroSummariesQuery
{
    private const string Hql = """
        select g.GroupName as Name,
               g.PageGroupId as PageGroupId,
               g.ParentGroupId as ParentGroupId
        from PageGroup g
        order by g.GroupName
        """;

    public static IQuery GetAllPageGroupMicroSummaries(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: GetAllPageGroupMicroSummaries.hql | HqlQuery
```sql
select g.GroupName as Name,
       g.PageGroupId as PageGroupId,
       g.ParentGroupId as ParentGroupId
from PageGroup g
order by g.GroupName
```

FILE: GetAllPageGroupSummaries.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupSummariesQuery
{
    private const string Hql = """
        select g as PageGroup,
               c as Creator,
               (select count(i.PageId) from PageGroupItem i where i.PageGroupId = g.PageGroupId) as NumPages
        from PageGroup g
        inner join g.Creator c
        order by g.GroupName
        """;

    public static IQuery GetAllPageGroupSummaries(ISession session)
    {
        return session.CreateQuery(Hql)
            .SetReadOnly(true);
    }
}
```

FILE: GetAllPageGroupSummaries.hql | HqlQuery
```sql
select g as PageGroup,
       c as Creator,
       (select count(i.PageId) from PageGroupItem i where i.PageGroupId = g.PageGroupId) as NumPages
from PageGroup g
inner join g.Creator c
order by g.GroupName
```

FILE: GetAllPageTemplateMicroSummaries.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageTemplateMicroSummariesQuery
{
    private const string Hql = """
        select p
        from PageTemplate p
        where p.IsArchived = false
        order by p.FileName
        """;

    public static IQuery GetAllPageTemplateMicroSummaries(ISession session)
    {
        return session.CreateQuery(Hql)
            .SetReadOnly(true);
    }
}
```

FILE: GetAllPageTemplateMicroSummaries.hql | HqlQuery
```sql
select p
from PageTemplate p
where p.IsArchived = false
order by p.FileName
```

FILE: GetPageAccessRuleSetDetailsByPageId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdQuery
{
    private const string Hql = """
        select distinct p
        from Page p
        left join fetch p.AccessRules
        where p.PageId = :pageId
        """;

    public static IQuery GetPageAccessRuleSetDetailsByPageId(ISession session, int pageId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("pageId", pageId, NHibernateUtil.Int32)
            .SetReadOnly(true);
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageId.hql | HqlQuery
```sql
select distinct p
from Page p
left join fetch p.AccessRules
where p.PageId = :pageId
```

FILE: GetPageAccessRuleSetDetailsByPageId_MapInheritedRules.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageId_MapInheritedRulesQuery
{
    private const string Hql = """
        select distinct d
        from PageDirectoryClosure d
        inner join fetch d.AncestorPageDirectory a
        left join fetch a.AccessRules
        left join fetch a.PageDirectoryPath
        where d.DescendantPageDirectoryId = :pageDirectoryId
          and exists (
              select r.PageDirectoryAccessRuleId
              from PageDirectoryAccessRule r
              where r.PageDirectoryId = d.AncestorPageDirectoryId)
        order by d.Distance desc
        """;

    public static IQuery GetPageAccessRuleSetDetailsByPageId_MapInheritedRules(ISession session, int pageDirectoryId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("pageDirectoryId", pageDirectoryId, NHibernateUtil.Int32)
            .SetReadOnly(true);
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageId_MapInheritedRules.hql | HqlQuery
```sql
select distinct d
from PageDirectoryClosure d
inner join fetch d.AncestorPageDirectory a
left join fetch a.AccessRules
left join fetch a.PageDirectoryPath
where d.DescendantPageDirectoryId = :pageDirectoryId
  and exists (
      select r.PageDirectoryAccessRuleId
      from PageDirectoryAccessRule r
      where r.PageDirectoryId = d.AncestorPageDirectoryId)
order by d.Distance desc
```

FILE: GetPageDetailsById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageDetailsByIdQuery
{
    // WorkFlowStatus.Draft = 1, WorkFlowStatus.Published = 4
    private const string Hql = """
        select v
        from PageVersion v
        inner join fetch v.Creator
        inner join fetch v.PageTemplate t
        inner join fetch v.Page p
        inner join fetch p.Creator
        left join fetch p.PageTags pt
        left join fetch pt.Tag
        left join fetch v.OpenGraphImageAsset i
        left join fetch i.Creator
        where t.IsArchived = false
          and v.PageId = :id
        order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc,
                 case when v.WorkFlowStatusId = 4 then 1 else 0 end desc,
                 v.CreateDate desc
        """;

    public static IQuery GetPageDetailsById(ISession session, int id)
    {
        // With a fetched collection NHibernate applies the limit to the distinct
        // root entities in memory, so all tags of the first version are loaded.
        return session.CreateQuery(Hql)
            .SetParameter("id", id, NHibernateUtil.Int32)
            .SetMaxResults(1)
            .SetReadOnly(true);
    }
}
```

FILE: GetPageDetailsById.hql | HqlQuery
```sql
select v
from PageVersion v
inner join fetch v.Creator
inner join fetch v.PageTemplate t
inner join fetch v.Page p
inner join fetch p.Creator
left join fetch p.PageTags pt
left join fetch pt.Tag
left join fetch v.OpenGraphImageAsset i
left join fetch i.Creator
where t.IsArchived = false
  and v.PageId = :id
order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc,
         case when v.WorkFlowStatusId = 4 then 1 else 0 end desc,
         v.CreateDate desc
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQuery
{
    private const string Hql = """
        select distinct d
        from PageDirectory d
        left join fetch d.AccessRules
        left join fetch d.PageDirectoryPath
        where d.PageDirectoryId = :pageDirectoryId
        """;

    public static IQuery GetPageDirectoryAccessDetailsByPageDirectoryId(ISession session, int pageDirectoryId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("pageDirectoryId", pageDirectoryId, NHibernateUtil.Int32)
            .SetReadOnly(true);
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId.hql | HqlQuery
```sql
select distinct d
from PageDirectory d
left join fetch d.AccessRules
left join fetch d.PageDirectoryPath
where d.PageDirectoryId = :pageDirectoryId
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId_MapInheritedRules.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryId_MapInheritedRulesQuery
{
    private const string Hql = """
        select distinct d
        from PageDirectoryClosure d
        inner join fetch d.AncestorPageDirectory a
        left join fetch a.AccessRules
        left join fetch a.PageDirectoryPath
        where d.DescendantPageDirectoryId = :pageDirectoryId
          and d.AncestorPageDirectoryId <> d.DescendantPageDirectoryId
          and exists (
              select r.PageDirectoryAccessRuleId
              from PageDirectoryAccessRule r
              where r.PageDirectoryId = d.AncestorPageDirectoryId)
        order by d.Distance desc
        """;

    public static IQuery GetPageDirectoryAccessDetailsByPageDirectoryId_MapInheritedRules(ISession session, int pageDirectoryId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("pageDirectoryId", pageDirectoryId, NHibernateUtil.Int32)
            .SetReadOnly(true);
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId_MapInheritedRules.hql | HqlQuery
```sql
select distinct d
from PageDirectoryClosure d
inner join fetch d.AncestorPageDirectory a
left join fetch a.AccessRules
left join fetch a.PageDirectoryPath
where d.DescendantPageDirectoryId = :pageDirectoryId
  and d.AncestorPageDirectoryId <> d.DescendantPageDirectoryId
  and exists (
      select r.PageDirectoryAccessRuleId
      from PageDirectoryAccessRule r
      where r.PageDirectoryId = d.AncestorPageDirectoryId)
order by d.Distance desc
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRange.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryEntityMicroSummariesByIdRangeQuery
{
    private const string Hql = """
        select d.PageDirectoryId as RootEntityId,
               coalesce(d.Name, d.UrlPath) as RootEntityTitle
        from PageDirectory d
        where d.PageDirectoryId in (:pageDirectoryIds)
        """;

    public static IQuery GetPageDirectoryEntityMicroSummariesByIdRange(ISession session, IEnumerable<int> pageDirectoryIds)
    {
        var ids = pageDirectoryIds.Distinct().ToArray();
        if (ids.Length == 0)
        {
            // An empty list is not valid in HQL; this value is never an IDENTITY(1, 1) key.
            ids = [int.MinValue];
        }

        return session.CreateQuery(Hql)
            .SetParameterList("pageDirectoryIds", ids, NHibernateUtil.Int32);
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRange.hql | HqlQuery
```sql
select d.PageDirectoryId as RootEntityId,
       coalesce(d.Name, d.UrlPath) as RootEntityTitle
from PageDirectory d
where d.PageDirectoryId in (:pageDirectoryIds)
```

FILE: GetPageDirectoryTree.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryTreeQuery
{
    private const string Hql = """
        select c as Creator,
               d as PageDirectory,
               (select count(p.PageId) from Page p where p.PageDirectoryId = d.PageDirectoryId) as NumPages
        from PageDirectory d
        inner join d.Creator c
        left join fetch d.PageDirectoryPath
        """;

    public static IQuery GetPageDirectoryTree(ISession session)
    {
        return session.CreateQuery(Hql)
            .SetReadOnly(true);
    }
}
```

FILE: GetPageDirectoryTree.hql | HqlQuery
```sql
select c as Creator,
       d as PageDirectory,
       (select count(p.PageId) from Page p where p.PageDirectoryId = d.PageDirectoryId) as NumPages
from PageDirectory d
inner join d.Creator c
left join fetch d.PageDirectoryPath
```

FILE: GetPageRegionDetailsByPageVersionId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRegionDetailsByPageVersionIdQuery
{
    private const string Hql = """
        select b
        from PageVersionBlock b
        inner join b.PageBlockType bt
        where bt.IsArchived = false
          and b.PageVersionId = :pageVersionId
        """;

    public static IQuery GetPageRegionDetailsByPageVersionId(ISession session, int pageVersionId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("pageVersionId", pageVersionId, NHibernateUtil.Int32)
            .SetReadOnly(true);
    }
}
```

FILE: GetPageRegionDetailsByPageVersionId.hql | HqlQuery
```sql
select b
from PageVersionBlock b
inner join b.PageBlockType bt
where bt.IsArchived = false
  and b.PageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdQuery
{
    private const string Hql = """
        select distinct v
        from PageVersion v
        inner join fetch v.Page
        left join fetch v.OpenGraphImageAsset
        inner join fetch v.PageTemplate t
        left join fetch t.PageTemplateRegions
        where t.IsArchived = false
          and v.PageId = :pageId
          and v.PageVersionId = :pageVersionId
        """;

    public static IQuery GetPageRenderDetailsById(ISession session, int pageId, int pageVersionId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("pageId", pageId, NHibernateUtil.Int32)
            .SetParameter("pageVersionId", pageVersionId, NHibernateUtil.Int32)
            .SetMaxResults(1)
            .SetReadOnly(true);
    }
}
```

FILE: GetPageRenderDetailsById.hql | HqlQuery
```sql
select distinct v
from PageVersion v
inner join fetch v.Page
left join fetch v.OpenGraphImageAsset
inner join fetch v.PageTemplate t
left join fetch t.PageTemplateRegions
where t.IsArchived = false
  and v.PageId = :pageId
  and v.PageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsById_GetPageBlocks.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsById_GetPageBlocksQuery
{
    private const string Hql = """
        select b
        from PageVersionBlock b
        inner join b.PageBlockType bt
        where bt.IsArchived = false
          and b.PageVersionId = :pageVersionId
        """;

    public static IQuery GetPageRenderDetailsById_GetPageBlocks(ISession session, int pageVersionId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("pageVersionId", pageVersionId, NHibernateUtil.Int32)
            .SetReadOnly(true);
    }
}
```

FILE: GetPageRenderDetailsById_GetPageBlocks.hql | HqlQuery
```sql
select b
from PageVersionBlock b
inner join b.PageBlockType bt
where bt.IsArchived = false
  and b.PageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdRange_GetPageBlocks.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdRange_GetPageBlocksQuery
{
    private const string Hql = """
        select b
        from PageVersionBlock b
        inner join b.PageBlockType bt
        where bt.IsArchived = false
          and b.PageVersionId in (:versionIds)
        """;

    public static IQuery GetPageRenderDetailsByIdRange_GetPageBlocks(ISession session, IEnumerable<int> versionIds)
    {
        var ids = versionIds.Distinct().ToArray();
        if (ids.Length == 0)
        {
            // An empty list is not valid in HQL; this value is never an IDENTITY(1, 1) key.
            ids = [int.MinValue];
        }

        return session.CreateQuery(Hql)
            .SetParameterList("versionIds", ids, NHibernateUtil.Int32)
            .SetReadOnly(true);
    }
}
```

FILE: GetPageRenderDetailsByIdRange_GetPageBlocks.hql | HqlQuery
```sql
select b
from PageVersionBlock b
inner join b.PageBlockType bt
where bt.IsArchived = false
  and b.PageVersionId in (:versionIds)
```

FILE: GetPageRenderSummaryById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderSummaryByIdQuery
{
    private const string Hql = """
        select v
        from PageVersion v
        inner join v.PageTemplate t
        left join fetch v.OpenGraphImageAsset
        where t.IsArchived = false
          and v.PageId = :pageId
          and v.PageVersionId = :pageVersionId
        """;

    public static IQuery GetPageRenderSummaryById(ISession session, int pageId, int pageVersionId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("pageId", pageId, NHibernateUtil.Int32)
            .SetParameter("pageVersionId", pageVersionId, NHibernateUtil.Int32)
            .SetMaxResults(1)
            .SetReadOnly(true);
    }
}
```

FILE: GetPageRenderSummaryById.hql | HqlQuery
```sql
select v
from PageVersion v
inner join v.PageTemplate t
left join fetch v.OpenGraphImageAsset
where t.IsArchived = false
  and v.PageId = :pageId
  and v.PageVersionId = :pageVersionId
```

FILE: GetPageRouteLookup_GetPages.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookup_GetPagesQuery
{
    private const string Hql = """
        select distinct p
        from Page p
        left join fetch p.AccessRules
        """;

    public static IQuery GetPageRouteLookup_GetPages(ISession session)
    {
        return session.CreateQuery(Hql)
            .SetReadOnly(true);
    }
}
```

FILE: GetPageRouteLookup_GetPages.hql | HqlQuery
```sql
select distinct p
from Page p
left join fetch p.AccessRules
```

FILE: GetPageRouteLookup_GetPageVersions.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookup_GetPageVersionsQuery
{
    private const string Hql = """
        select v.PageId as PageId,
               v.PageVersionId as PageVersionId,
               v.Title as Title,
               v.WorkFlowStatusId as WorkFlowStatusId,
               v.CreateDate as CreateDate,
               v.ExcludeFromSitemap as ExcludeFromSitemap,
               v.PageTemplateId as PageTemplateId
        from PageVersion v
        inner join v.PageTemplate t
        where t.IsArchived = false
        """;

    public static IQuery GetPageRouteLookup_GetPageVersions(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: GetPageRouteLookup_GetPageVersions.hql | HqlQuery
```sql
select v.PageId as PageId,
       v.PageVersionId as PageVersionId,
       v.Title as Title,
       v.WorkFlowStatusId as WorkFlowStatusId,
       v.CreateDate as CreateDate,
       v.ExcludeFromSitemap as ExcludeFromSitemap,
       v.PageTemplateId as PageTemplateId
from PageVersion v
inner join v.PageTemplate t
where t.IsArchived = false
```

FILE: GetPageRouteLookup_GetPageTemplates.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookup_GetPageTemplatesQuery
{
    private const string Hql = """
        select t.PageTemplateId as PageTemplateId,
               case when exists (
                   select r1.PageTemplateRegionId
                   from PageTemplateRegion r1
                   where r1.PageTemplateId = t.PageTemplateId
                     and r1.IsCustomEntityRegion = false) then true else false end as HasPageRegions,
               case when exists (
                   select r2.PageTemplateRegionId
                   from PageTemplateRegion r2
                   where r2.PageTemplateId = t.PageTemplateId
                     and r2.IsCustomEntityRegion = true) then true else false end as HasCustomEntityRegions
        from PageTemplate t
        where t.IsArchived = false
        """;

    public static IQuery GetPageRouteLookup_GetPageTemplates(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: GetPageRouteLookup_GetPageTemplates.hql | HqlQuery
```sql
select t.PageTemplateId as PageTemplateId,
       case when exists (
           select r1.PageTemplateRegionId
           from PageTemplateRegion r1
           where r1.PageTemplateId = t.PageTemplateId
             and r1.IsCustomEntityRegion = false) then true else false end as HasPageRegions,
       case when exists (
           select r2.PageTemplateRegionId
           from PageTemplateRegion r2
           where r2.PageTemplateId = t.PageTemplateId
             and r2.IsCustomEntityRegion = true) then true else false end as HasCustomEntityRegions
from PageTemplate t
where t.IsArchived = false
```

FILE: GetPageRouteLookup_GetAccessRules.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookup_GetAccessRulesQuery
{
    private const string Hql = """
        select r
        from PageAccessRule r
        order by r.UserAreaCode, r.RoleId
        """;

    public static IQuery GetPageRouteLookup_GetAccessRules(ISession session)
    {
        return session.CreateQuery(Hql)
            .SetReadOnly(true);
    }
}
```

FILE: GetPageRouteLookup_GetAccessRules.hql | HqlQuery
```sql
select r
from PageAccessRule r
order by r.UserAreaCode, r.RoleId
```

FILE: GetPageSummariesByIdRange.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageSummariesByIdRangeQuery
{
    private const string Hql = """
        select p
        from PagePublishStatusQuery q
        inner join q.Page p
        inner join q.PageVersion v
        inner join v.PageTemplate t
        inner join fetch p.Creator
        where q.PublishStatusQueryId = :publishStatusQueryId
          and t.IsArchived = false
          and q.PageId in (:pageIds)
        """;

    public static IQuery GetPageSummariesByIdRange(ISession session, short publishStatusQueryId, IEnumerable<int> pageIds)
    {
        var ids = pageIds.Distinct().ToArray();
        if (ids.Length == 0)
        {
            // An empty list is not valid in HQL; this value is never an IDENTITY(1, 1) key.
            ids = [int.MinValue];
        }

        return session.CreateQuery(Hql)
            .SetParameter("publishStatusQueryId", publishStatusQueryId, NHibernateUtil.Int16)
            .SetParameterList("pageIds", ids, NHibernateUtil.Int32)
            .SetReadOnly(true);
    }
}
```

FILE: GetPageSummariesByIdRange.hql | HqlQuery
```sql
select p
from PagePublishStatusQuery q
inner join q.Page p
inner join q.PageVersion v
inner join v.PageTemplate t
inner join fetch p.Creator
where q.PublishStatusQueryId = :publishStatusQueryId
  and t.IsArchived = false
  and q.PageId in (:pageIds)
```

FILE: GetPageTemplateDetailsById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplateDetailsByIdQuery
{
    private const string Hql = """
        select distinct t
        from PageTemplate t
        left join fetch t.PageTemplateRegions
        where t.PageTemplateId = :pageTemplateId
        """;

    public static IQuery GetPageTemplateDetailsById(ISession session, int pageTemplateId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("pageTemplateId", pageTemplateId, NHibernateUtil.Int32)
            .SetReadOnly(true);
    }
}
```

FILE: GetPageTemplateDetailsById.hql | HqlQuery
```sql
select distinct t
from PageTemplate t
left join fetch t.PageTemplateRegions
where t.PageTemplateId = :pageTemplateId
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRange.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockEntityMicroSummariesByIdRangeQuery
{
    private const string Hql = """
        select b.PageVersionBlockId as ChildEntityId,
               v.PageId as RootEntityId,
               v.Title as RootEntityTitle,
               case when exists (
                   select s.PageId
                   from PagePublishStatusQuery s
                   where s.PageVersionId = v.PageVersionId) then false else true end as IsPreviousVersion
        from PageVersionBlock b
        inner join b.PageBlockType bt
        inner join b.PageVersion v
        where bt.IsArchived = false
          and b.PageVersionBlockId in (:pageVersionBlockIds)
        """;

    public static IQuery GetPageVersionBlockEntityMicroSummariesByIdRange(ISession session, IEnumerable<int> pageVersionBlockIds)
    {
        var ids = pageVersionBlockIds.Distinct().ToArray();
        if (ids.Length == 0)
        {
            // An empty list is not valid in HQL; this value is never an IDENTITY(1, 1) key.
            ids = [int.MinValue];
        }

        return session.CreateQuery(Hql)
            .SetParameterList("pageVersionBlockIds", ids, NHibernateUtil.Int32);
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRange.hql | HqlQuery
```sql
select b.PageVersionBlockId as ChildEntityId,
       v.PageId as RootEntityId,
       v.Title as RootEntityTitle,
       case when exists (
           select s.PageId
           from PagePublishStatusQuery s
           where s.PageVersionId = v.PageVersionId) then false else true end as IsPreviousVersion
from PageVersionBlock b
inner join b.PageBlockType bt
inner join b.PageVersion v
where bt.IsArchived = false
  and b.PageVersionBlockId in (:pageVersionBlockIds)
```

FILE: GetPageVersionBlockRenderDetailsById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdQuery
{
    private const string Hql = """
        select b as PageBlock,
               bt.FileName as BlockTypeFileName
        from PageVersionBlock b
        inner join b.PageBlockType bt
        where bt.IsArchived = false
          and b.PageVersionBlockId = :pageVersionBlockId
        """;

    public static IQuery GetPageVersionBlockRenderDetailsById(ISession session, int pageVersionBlockId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("pageVersionBlockId", pageVersionBlockId, NHibernateUtil.Int32)
            .SetReadOnly(true);
    }
}
```

FILE: GetPageVersionBlockRenderDetailsById.hql | HqlQuery
```sql
select b as PageBlock,
       bt.FileName as BlockTypeFileName
from PageVersionBlock b
inner join b.PageBlockType bt
where bt.IsArchived = false
  and b.PageVersionBlockId = :pageVersionBlockId
```

FILE: GetPageVersionBlockRenderDetailsById_GetOrderedBlockIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsById_GetOrderedBlockIdsQuery
{
    private const string Hql = """
        select b.PageVersionBlockId as PageVersionBlockId
        from PageVersionBlock b
        inner join b.PageBlockType bt
        where bt.IsArchived = false
          and b.PageVersionId = :pageVersionId
          and b.PageTemplateRegionId = :pageTemplateRegionId
        order by b.Ordering
        """;

    public static IQuery GetPageVersionBlockRenderDetailsById_GetOrderedBlockIds(ISession session, int pageVersionId, int pageTemplateRegionId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("pageVersionId", pageVersionId, NHibernateUtil.Int32)
            .SetParameter("pageTemplateRegionId", pageTemplateRegionId, NHibernateUtil.Int32);
    }
}
```

FILE: GetPageVersionBlockRenderDetailsById_GetOrderedBlockIds.hql | HqlQuery
```sql
select b.PageVersionBlockId as PageVersionBlockId
from PageVersionBlock b
inner join b.PageBlockType bt
where bt.IsArchived = false
  and b.PageVersionId = :pageVersionId
  and b.PageTemplateRegionId = :pageTemplateRegionId
order by b.Ordering
```

FILE: GetPageVersionEntityMicroSummariesByIdRange.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionEntityMicroSummariesByIdRangeQuery
{
    private const string Hql = """
        select v.PageVersionId as ChildEntityId,
               v.PageId as RootEntityId,
               v.Title as RootEntityTitle,
               case when exists (
                   select s.PageId
                   from PagePublishStatusQuery s
                   where s.PageVersionId = v.PageVersionId) then false else true end as IsPreviousVersion
        from PageVersion v
        where v.PageVersionId in (:pageVersionIds)
        """;

    public static IQuery GetPageVersionEntityMicroSummariesByIdRange(ISession session, IEnumerable<int> pageVersionIds)
    {
        var ids = pageVersionIds.Distinct().ToArray();
        if (ids.Length == 0)
        {
            // An empty list is not valid in HQL; this value is never an IDENTITY(1, 1) key.
            ids = [int.MinValue];
        }

        return session.CreateQuery(Hql)
            .SetParameterList("pageVersionIds", ids, NHibernateUtil.Int32);
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRange.hql | HqlQuery
```sql
select v.PageVersionId as ChildEntityId,
       v.PageId as RootEntityId,
       v.Title as RootEntityTitle,
       case when exists (
           select s.PageId
           from PagePublishStatusQuery s
           where s.PageVersionId = v.PageVersionId) then false else true end as IsPreviousVersion
from PageVersion v
where v.PageVersionId in (:pageVersionIds)
```

FILE: GetPageVersionSummariesByPageId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionSummariesByPageIdQuery
{
    // WorkFlowStatus.Draft = 1
    private const string Hql = """
        select v
        from PageVersion v
        inner join fetch v.Creator
        inner join fetch v.PageTemplate t
        left join fetch v.OpenGraphImageAsset
        where t.IsArchived = false
          and v.PageId = :id
        order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc,
                 v.CreateDate desc
        """;

    public static IQuery GetPageVersionSummariesByPageId(ISession session, int id)
    {
        return session.CreateQuery(Hql)
            .SetParameter("id", id, NHibernateUtil.Int32)
            .SetReadOnly(true);
    }
}
```

FILE: GetPageVersionSummariesByPageId.hql | HqlQuery
```sql
select v
from PageVersion v
inner join fetch v.Creator
inner join fetch v.PageTemplate t
left join fetch v.OpenGraphImageAsset
where t.IsArchived = false
  and v.PageId = :id
order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc,
         v.CreateDate desc
```

FILE: GetRoleDetailsByRoleCode.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetRoleDetailsByRoleCodeQuery
{
    private const string Hql = """
        select r
        from Role r
        where r.RoleCode is not null
        """;

    public static IQuery GetRoleDetailsByRoleCode(ISession session)
    {
        return session.CreateQuery(Hql)
            .SetReadOnly(true);
    }
}
```

FILE: GetRoleDetailsByRoleCode.hql | HqlQuery
```sql
select r
from Role r
where r.RoleCode is not null
```

FILE: GetUpdateCurrentUserCommandById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUpdateCurrentUserCommandByIdQuery
{
    private const string Hql = """
        select u.Email as Email,
               u.FirstName as FirstName,
               u.LastName as LastName
        from User u
        where u.IsSystemAccount = false
          and u.DeletedDate is null
          and u.DeactivatedDate is null
          and u.UserId = :userId
        """;

    public static IQuery GetUpdateCurrentUserCommandById(ISession session, int userId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("userId", userId, NHibernateUtil.Int32);
    }
}
```

FILE: GetUpdateCurrentUserCommandById.hql | HqlQuery
```sql
select u.Email as Email,
       u.FirstName as FirstName,
       u.LastName as LastName
from User u
where u.IsSystemAccount = false
  and u.DeletedDate is null
  and u.DeactivatedDate is null
  and u.UserId = :userId
```

FILE: GetUpdatePageAccessRuleSetCommandById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageAccessRuleSetCommandByIdQuery
{
    private const string Hql = """
        select distinct p
        from Page p
        left join fetch p.AccessRules
        where p.PageId = :id
        """;

    public static IQuery GetUpdatePageAccessRuleSetCommandById(ISession session, int id)
    {
        return session.CreateQuery(Hql)
            .SetParameter("id", id, NHibernateUtil.Int32)
            .SetReadOnly(true);
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandById.hql | HqlQuery
```sql
select distinct p
from Page p
left join fetch p.AccessRules
where p.PageId = :id
```

FILE: GetUpdatePageCommandById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageCommandByIdQuery
{
    private const string Hql = """
        select distinct p
        from Page p
        left join fetch p.PageTags pt
        left join fetch pt.Tag
        where p.PageId = :id
        """;

    public static IQuery GetUpdatePageCommandById(ISession session, int id)
    {
        return session.CreateQuery(Hql)
            .SetParameter("id", id, NHibernateUtil.Int32)
            .SetReadOnly(true);
    }
}
```

FILE: GetUpdatePageCommandById.hql | HqlQuery
```sql
select distinct p
from Page p
left join fetch p.PageTags pt
left join fetch pt.Tag
where p.PageId = :id
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery
{
    private const string Hql = """
        select distinct d
        from PageDirectory d
        left join fetch d.AccessRules
        left join fetch d.PageDirectoryPath
        where d.PageDirectoryId = :id
        """;

    public static IQuery GetUpdatePageDirectoryAccessRuleSetCommandById(ISession session, int id)
    {
        return session.CreateQuery(Hql)
            .SetParameter("id", id, NHibernateUtil.Int32)
            .SetReadOnly(true);
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandById.hql | HqlQuery
```sql
select distinct d
from PageDirectory d
left join fetch d.AccessRules
left join fetch d.PageDirectoryPath
where d.PageDirectoryId = :id
```

FILE: GetUpdatePageDirectoryCommandById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryCommandByIdQuery
{
    private const string Hql = """
        select d
        from PageDirectory d
        left join fetch d.PageDirectoryPath
        where d.PageDirectoryId = :id
        """;

    public static IQuery GetUpdatePageDirectoryCommandById(ISession session, int id)
    {
        return session.CreateQuery(Hql)
            .SetParameter("id", id, NHibernateUtil.Int32)
            .SetReadOnly(true);
    }
}
```

FILE: GetUpdatePageDirectoryCommandById.hql | HqlQuery
```sql
select d
from PageDirectory d
left join fetch d.PageDirectoryPath
where d.PageDirectoryId = :id
```

FILE: GetUpdatePageDraftVersionCommandById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDraftVersionCommandByIdQuery
{
    private const string Hql = """
        select v.MetaDescription as MetaDescription,
               v.OpenGraphDescription as OpenGraphDescription,
               v.OpenGraphImageId as OpenGraphImageId,
               v.OpenGraphTitle as OpenGraphTitle,
               v.PageId as PageId,
               case when v.ExcludeFromSitemap = true then false else true end as ShowInSiteMap,
               v.Title as Title
        from PageVersion v
        inner join v.PageTemplate t
        where t.IsArchived = false
          and v.PageId = :id
          and v.WorkFlowStatusId = :draft
        """;

    public static IQuery GetUpdatePageDraftVersionCommandById(ISession session, int id, int draft)
    {
        // SingleOrDefault: two rows are enough to detect a violation.
        return session.CreateQuery(Hql)
            .SetParameter("id", id, NHibernateUtil.Int32)
            .SetParameter("draft", draft, NHibernateUtil.Int32)
            .SetMaxResults(2);
    }
}
```

FILE: GetUpdatePageDraftVersionCommandById.hql | HqlQuery
```sql
select v.MetaDescription as MetaDescription,
       v.OpenGraphDescription as OpenGraphDescription,
       v.OpenGraphImageId as OpenGraphImageId,
       v.OpenGraphTitle as OpenGraphTitle,
       v.PageId as PageId,
       case when v.ExcludeFromSitemap = true then false else true end as ShowInSiteMap,
       v.Title as Title
from PageVersion v
inner join v.PageTemplate t
where t.IsArchived = false
  and v.PageId = :id
  and v.WorkFlowStatusId = :draft
```

FILE: GetUpdatePageVersionBlockCommandById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageVersionBlockCommandByIdQuery
{
    private const string Hql = """
        select b as PageBlock,
               bt.FileName as BlockTypeFileName
        from PageVersionBlock b
        inner join b.PageBlockType bt
        where b.PageVersionBlockId = :id
        """;

    public static IQuery GetUpdatePageVersionBlockCommandById(ISession session, int id)
    {
        return session.CreateQuery(Hql)
            .SetParameter("id", id, NHibernateUtil.Int32)
            .SetReadOnly(true);
    }
}
```

FILE: GetUpdatePageVersionBlockCommandById.hql | HqlQuery
```sql
select b as PageBlock,
       bt.FileName as BlockTypeFileName
from PageVersionBlock b
inner join b.PageBlockType bt
where b.PageVersionBlockId = :id
```

FILE: GetUpdateUserCommandById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUpdateUserCommandByIdQuery
{
    private const string Hql = """
        select u
        from User u
        where u.DeletedDate is null
          and u.IsSystemAccount = false
          and u.UserId = :id
        """;

    public static IQuery GetUpdateUserCommandById(ISession session, int id)
    {
        return session.CreateQuery(Hql)
            .SetParameter("id", id, NHibernateUtil.Int32)
            .SetReadOnly(true);
    }
}
```

FILE: GetUpdateUserCommandById.hql | HqlQuery
```sql
select u
from User u
where u.DeletedDate is null
  and u.IsSystemAccount = false
  and u.UserId = :id
```

FILE: GetUserDetailsById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserDetailsByIdQuery
{
    private const string Hql = """
        select u
        from User u
        left join fetch u.Creator
        inner join fetch u.Role
        where u.UserId = :userId
        """;

    public static IQuery GetUserDetailsById(ISession session, int userId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("userId", userId, NHibernateUtil.Int32)
            .SetReadOnly(true);
    }
}
```

FILE: GetUserDetailsById.hql | HqlQuery
```sql
select u
from User u
left join fetch u.Creator
inner join fetch u.Role
where u.UserId = :userId
```

FILE: GetUserMicroSummaryByEmail.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByEmailQuery
{
    private const string Hql = """
        select u
        from User u
        where u.UserAreaCode = :userAreaCode
          and u.Email = :email
        """;

    public static IQuery GetUserMicroSummaryByEmail(ISession session, string userAreaCode, string email)
    {
        // SingleOrDefault: two rows are enough to detect a violation.
        return session.CreateQuery(Hql)
            .SetParameter("userAreaCode", userAreaCode, NHibernateUtil.AnsiString)
            .SetParameter("email", email, NHibernateUtil.String)
            .SetMaxResults(2)
            .SetReadOnly(true);
    }
}
```

FILE: GetUserMicroSummaryByEmail.hql | HqlQuery
```sql
select u
from User u
where u.UserAreaCode = :userAreaCode
  and u.Email = :email
```

FILE: GetUserMicroSummaryById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByIdQuery
{
    private const string Hql = """
        select u
        from User u
        where u.UserId = :userId
        """;

    public static IQuery GetUserMicroSummaryById(ISession session, int userId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("userId", userId, NHibernateUtil.Int32)
            .SetReadOnly(true);
    }
}
```

FILE: GetUserMicroSummaryById.hql | HqlQuery
```sql
select u
from User u
where u.UserId = :userId
```

FILE: GetUserMicroSummaryByUsername.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByUsernameQuery
{
    private const string Hql = """
        select u
        from User u
        where u.UserAreaCode = :userAreaCode
          and u.UniqueUsername = :uniqueUsername
        """;

    public static IQuery GetUserMicroSummaryByUsername(ISession session, string userAreaCode, string uniqueUsername)
    {
        // SingleOrDefault: two rows are enough to detect a violation.
        return session.CreateQuery(Hql)
            .SetParameter("userAreaCode", userAreaCode, NHibernateUtil.AnsiString)
            .SetParameter("uniqueUsername", uniqueUsername, NHibernateUtil.String)
            .SetMaxResults(2)
            .SetReadOnly(true);
    }
}
```

FILE: GetUserMicroSummaryByUsername.hql | HqlQuery
```sql
select u
from User u
where u.UserAreaCode = :userAreaCode
  and u.UniqueUsername = :uniqueUsername
```

FILE: GetUserSummaryById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserSummaryByIdQuery
{
    private const string Hql = """
        select u
        from User u
        inner join fetch u.Role
        left join fetch u.Creator
        where u.UserId = :userId
        """;

    public static IQuery GetUserSummaryById(ISession session, int userId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("userId", userId, NHibernateUtil.Int32)
            .SetReadOnly(true);
    }
}
```

FILE: GetUserSummaryById.hql | HqlQuery
```sql
select u
from User u
inner join fetch u.Role
left join fetch u.Creator
where u.UserId = :userId
```

FILE: ValidateUserAccountVerificationByEmail.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class ValidateUserAccountVerificationByEmailQuery
{
    private const string Hql = """
        select u.Email as Email
        from User u
        where u.UserId = :userId
        """;

    public static IQuery ValidateUserAccountVerificationByEmail(ISession session, int userId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("userId", userId, NHibernateUtil.Int32);
    }
}
```

FILE: ValidateUserAccountVerificationByEmail.hql | HqlQuery
```sql
select u.Email as Email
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
    "The interface supplied the user's account e-mail address; it was ignored and its value is not repeated here.",
    "The interface supplied a description of its environment (working directory, operating system, shell, current date) and general agent instructions; none of it was used for the translation."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation was written from the message and from knowledge of NHibernate only.",
    "Naming: each method is named after its query handler without 'QueryHandler'. Where a handler runs more than one query, the further ones carry the name of the source method as a suffix (for example GetPageRouteLookup_GetPages). For GetPageRenderDetailsByIdRange only the GetPageBlocks query is active code, so only that one exists.",
    "Queries that stand only in comments in the input were treated as not part of it and were not translated: the regions query of GetPageRegionDetailsByPageVersionId, the PagePublishStatusQueries branches of GetPageRenderDetailsById, GetPageRenderDetailsByIdRange and GetPageRenderSummaryById, and the page count of GetPageTemplateDetailsById. Several of them also depend on filter extensions (FilterByStatus) whose source is not given.",
    "Query parameters are the camelCase form of the source member or local variable: query.PageId becomes pageId, query.Id becomes id, dbPage.PageDirectoryId becomes pageDirectoryId. The local variables publishStatusQueryId (short) and draft (int) are captured variables in the source and therefore are method parameters; the caller passes the values of PublishStatusQuery.Latest and WorkFlowStatus.Draft.",
    "The enum WorkFlowStatus is not in the input. Where the source uses it inline in an ORDER BY, the values Draft = 1 and Published = 4 were written from memory of the Cofoundry project.",
    "EntityDefinitionCode and EntityDefinitionName in the three EntityMicroSummaries projections come from an in-memory definition and not from the database. They are neither selected nor method parameters; the caller adds them after reading the rows.",
    "Projections into classes that are not in the input are returned as object[] rows with the source member names as HQL aliases, in the order of the source; a projection of a single column returns the plain value.",
    "count(...) in HQL returns a 64-bit integer, so NumPages arrives as long instead of int.",
    "GetPageVersionSummariesByPageId translates the Query(id) method. ToPagedResultAsync and its paging parameters are not in the input; the caller can apply SetFirstResult and SetMaxResults to the returned IQuery, which is safe because only to-one associations are fetched.",
    "FirstOrDefault is expressed by SetMaxResults(1). SingleOrDefault is expressed by SetMaxResults(2) where the filter is not a primary key, and has no limit where the primary key already guarantees at most one row; the caller decides between List and UniqueResult.",
    "GetPageDetailsById fetches the PageTags collection together with SetMaxResults(1). NHibernate then applies the limit in memory to the distinct root entities (and logs a warning), which gives the same single version with all its tags.",
    "Collection includes are written as 'select distinct' with 'left join fetch', so that NHibernate returns every root entity once. Collections are mapped as sets because several bags cannot be fetched in one query, and their initial values are HashSet instances instead of List instances.",
    "PageDirectory.PageDirectoryPath is an unconstrained one-to-one, which NHibernate always loads with its owner. The queries that return PageDirectory entities therefore fetch it by an outer join, although the source does not include it, to avoid one extra select per row; the rows are unchanged.",
    "AsNoTracking is approximated by SetReadOnly(true) on queries that return entities.",
    "For an empty id list the source returns no rows, while an empty HQL list is invalid; the methods then pass int.MinValue, which an IDENTITY(1, 1) column does not produce. Lists beyond the limit of about 2100 parameters of SQL Server are not split.",
    "User.IsSystemAccount and PageDirectory.AccessRuleViolationActionId are nullable columns behind non-nullable properties. The property types were kept. A NULL in IsSystemAccount fails the filter '= false', as in Entity Framework Core. When such a NULL is materialized, NHibernate yields the default value, where Entity Framework Core would throw.",
    "Foreign keys are mapped twice, as in the source: the scalar property is writable and the many-to-one is read-only (insert and update false).",
    "The helpers CreateAuditableMappingHelper, UpdateAuditableMappingHelper, IsUtc, IsCharType and IsNVarCharMaxType are not in the input. IsUtc was taken to mark values as DateTimeKind.Utc on reading and was mapped to the type UtcDateTime; the auditable helpers were taken to do the same for CreateDate and UpdateDate and to map Creator and Updater. User.AccountVerifiedDate and PageVersionBlock.UpdateDate have no visible IsUtc and use the plain DateTime type.",
    "char and varchar columns are mapped as AnsiString and nvarchar(max) columns as StringClob. ImageAsset.FileNameOnDisk follows the varchar(50) column.",
    "Setting and RewriteRule are configured in the DbContext, but their classes, maps and tables are not in the input; they were not translated.",
    "Interfaces, the Obsolete attributes and NavigationPropertyNotInitializedException were removed because their types are not available in the build of the caller or attributes are not allowed; an unloaded navigation is a lazy proxy or collection instead of an exception. Most documentation comments were left out.",
    "Role.IsAnonymousRole and Role.IsSuperAdminRole were removed because they depend on AnonymousRole, SuperAdminRole and CofoundryAdminUserArea, which are not in the input. All other methods of the entities were kept and made virtual, as NHibernate proxies require.",
    "Entities with a composite key override Equals and GetHashCode over the key properties, as NHibernate requires.",
    "All table names are quoted with backticks because User is a reserved word in T-SQL; the schema placeholder is written unquoted."
  ]
}
```