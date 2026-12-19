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

    public override bool Equals(object? obj) =>
        obj is ImageAssetGroupItem other && ImageAssetId == other.ImageAssetId && ImageAssetGroupId == other.ImageAssetGroupId;

    public override int GetHashCode() => HashCode.Combine(ImageAssetId, ImageAssetGroupId);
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

    public override bool Equals(object? obj) =>
        obj is ImageAssetTag other && ImageAssetId == other.ImageAssetId && TagId == other.TagId;

    public override int GetHashCode() => HashCode.Combine(ImageAssetId, TagId);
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

    public int GetId()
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

    public int GetId()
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

    public virtual ICollection<PageDirectoryClosure> AncestorPageDirectories { get; set; } = new HashSet<PageDirectoryClosure>();

    public virtual ICollection<PageDirectoryClosure> DescendantPageDirectories { get; set; } = new HashSet<PageDirectoryClosure>();

    public virtual PageDirectoryPath PageDirectoryPath { get; set; } = null!;

    public int GetId()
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

    public int GetId()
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

    public override bool Equals(object? obj) =>
        obj is PageDirectoryClosure other
        && AncestorPageDirectoryId == other.AncestorPageDirectoryId
        && DescendantPageDirectoryId == other.DescendantPageDirectoryId;

    public override int GetHashCode() => HashCode.Combine(AncestorPageDirectoryId, DescendantPageDirectoryId);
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

    public override bool Equals(object? obj) =>
        obj is PageGroupItem other && PageId == other.PageId && PageGroupId == other.PageGroupId;

    public override int GetHashCode() => HashCode.Combine(PageId, PageGroupId);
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

    public override bool Equals(object? obj) =>
        obj is PagePublishStatusQuery other
        && PageId == other.PageId
        && PublishStatusQueryId == other.PublishStatusQueryId;

    public override int GetHashCode() => HashCode.Combine(PageId, PublishStatusQueryId);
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

    public override bool Equals(object? obj) =>
        obj is PageTag other && PageId == other.PageId && TagId == other.TagId;

    public override int GetHashCode() => HashCode.Combine(PageId, TagId);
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

    public bool IsCustomEntityTemplate()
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

    public int GetVersionBlockId()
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

    public string? GetUniqueCode()
    {
        var code = EntityDefinitionCode + PermissionCode;
        if (code == null)
        {
            return null;
        }

        return code.ToUpperInvariant();
    }

    public string GetRequiredUniqueCode()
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

    public override bool Equals(object? obj) =>
        obj is RolePermission other && RoleId == other.RoleId && PermissionId == other.PermissionId;

    public override int GetHashCode() => HashCode.Combine(RoleId, PermissionId);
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

    public bool IsEnabled()
    {
        return !DeletedDate.HasValue && !DeactivatedDate.HasValue;
    }

    public bool CanSignIn()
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

FILE: Cofoundry.Domain.Data.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="Cofoundry.Domain.Data.EmailDomain" table="EmailDomain" schema="{{schema}}">
    <id name="EmailDomainId" type="int"><generator class="native" /></id>
    <property name="Name" type="string" length="255" not-null="true" />
    <property name="NameHash" type="binary" length="2147483647" not-null="true" />
    <property name="CreateDate" type="DateTime" not-null="true" />
    <set name="Users" inverse="true" cascade="none">
      <key column="EmailDomainId" />
      <one-to-many class="Cofoundry.Domain.Data.User" />
    </set>
  </class>

  <class name="Cofoundry.Domain.Data.ImageAsset" table="ImageAsset" schema="{{schema}}">
    <id name="ImageAssetId" type="int"><generator class="native" /></id>
    <property name="FileName" type="string" length="130" not-null="true" />
    <property name="FileNameOnDisk" type="string" length="50" not-null="true" />
    <property name="FileExtension" type="string" length="30" not-null="true" />
    <property name="VerificationToken" type="AnsiStringFixedLength" length="6" not-null="true" />
    <property name="WidthInPixels" type="int" not-null="true" />
    <property name="HeightInPixels" type="int" not-null="true" />
    <property name="DefaultAnchorLocation" column="ImageCropAnchorLocationId" type="int" />
    <property name="Title" type="string" length="130" not-null="true" />
    <property name="FileSizeInBytes" type="long" not-null="true" />
    <property name="FileUpdateDate" type="DateTime" not-null="true" />
    <property name="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" type="int" not-null="true" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" />
    <property name="UpdateDate" type="DateTime" not-null="true" />
    <property name="UpdaterId" type="int" not-null="true" />
    <many-to-one name="Updater" column="UpdaterId" insert="false" update="false" />
    <set name="ImageAssetGroupItems" inverse="true" cascade="none">
      <key column="ImageAssetId" />
      <one-to-many class="Cofoundry.Domain.Data.ImageAssetGroupItem" />
    </set>
    <set name="ImageAssetTags" inverse="true" cascade="none">
      <key column="ImageAssetId" />
      <one-to-many class="Cofoundry.Domain.Data.ImageAssetTag" />
    </set>
  </class>

  <class name="Cofoundry.Domain.Data.ImageAssetGroup" table="ImageAssetGroup" schema="{{schema}}">
    <id name="ImageAssetGroupId" type="int"><generator class="native" /></id>
    <property name="GroupName" type="string" length="64" not-null="true" />
    <property name="ParentImageAssetGroupId" type="int" />
    <many-to-one name="ParentImageAssetGroup" column="ParentImageAssetGroupId" insert="false" update="false" />
    <property name="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" type="int" not-null="true" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" />
    <set name="ImageAssetGroupItems" inverse="true" cascade="none">
      <key column="ImageAssetGroupId" />
      <one-to-many class="Cofoundry.Domain.Data.ImageAssetGroupItem" />
    </set>
    <set name="ChildImageAssetGroups" inverse="true" cascade="none">
      <key column="ParentImageAssetGroupId" />
      <one-to-many class="Cofoundry.Domain.Data.ImageAssetGroup" />
    </set>
  </class>

  <class name="Cofoundry.Domain.Data.ImageAssetGroupItem" table="ImageAssetGroupItem" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="ImageAssetId" type="int" />
      <key-property name="ImageAssetGroupId" type="int" />
    </composite-id>
    <property name="Ordering" type="int" not-null="true" />
    <property name="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" type="int" not-null="true" />
    <many-to-one name="ImageAsset" column="ImageAssetId" insert="false" update="false" />
    <many-to-one name="ImageAssetGroup" column="ImageAssetGroupId" insert="false" update="false" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="Cofoundry.Domain.Data.ImageAssetTag" table="ImageAssetTag" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="ImageAssetId" type="int" />
      <key-property name="TagId" type="int" />
    </composite-id>
    <property name="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" type="int" not-null="true" />
    <many-to-one name="ImageAsset" column="ImageAssetId" insert="false" update="false" />
    <many-to-one name="Tag" column="TagId" insert="false" update="false" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="Cofoundry.Domain.Data.Locale" table="Locale" schema="{{schema}}">
    <id name="LocaleId" type="int"><generator class="native" /></id>
    <property name="ParentLocaleId" type="int" />
    <many-to-one name="ParentLocale" column="ParentLocaleId" insert="false" update="false" />
    <property name="IETFLanguageTag" type="string" length="16" not-null="true" />
    <property name="LocaleName" type="string" length="64" not-null="true" />
    <property name="IsActive" type="boolean" not-null="true" />
    <set name="ChildLocales" inverse="true" cascade="none">
      <key column="ParentLocaleId" />
      <one-to-many class="Cofoundry.Domain.Data.Locale" />
    </set>
  </class>

  <class name="Cofoundry.Domain.Data.Page" table="Page" schema="{{schema}}">
    <id name="PageId" type="int"><generator class="native" /></id>
    <property name="PageDirectoryId" type="int" not-null="true" />
    <many-to-one name="PageDirectory" column="PageDirectoryId" insert="false" update="false" />
    <property name="LocaleId" type="int" />
    <many-to-one name="Locale" column="LocaleId" insert="false" update="false" />
    <property name="UrlPath" type="string" length="200" not-null="true" />
    <property name="PageTypeId" type="int" not-null="true" />
    <property name="CustomEntityDefinitionCode" type="AnsiString" length="6" />
    <property name="PublishStatusCode" type="AnsiString" length="1" not-null="true" />
    <property name="PublishDate" type="DateTime" />
    <property name="LastPublishDate" type="DateTime" />
    <property name="AccessRuleViolationActionId" type="int" not-null="true" />
    <property name="UserAreaCodeForSignInRedirect" type="AnsiStringFixedLength" length="3" />
    <many-to-one name="UserAreaForSignInRedirect" column="UserAreaCodeForSignInRedirect" insert="false" update="false" />
    <property name="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" type="int" not-null="true" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" />
    <set name="PageGroupItems" inverse="true" cascade="none">
      <key column="PageId" />
      <one-to-many class="Cofoundry.Domain.Data.PageGroupItem" />
    </set>
    <set name="PageTags" inverse="true" cascade="none">
      <key column="PageId" />
      <one-to-many class="Cofoundry.Domain.Data.PageTag" />
    </set>
    <set name="PageVersions" inverse="true" cascade="none">
      <key column="PageId" />
      <one-to-many class="Cofoundry.Domain.Data.PageVersion" />
    </set>
    <set name="PagePublishStatusQueries" inverse="true" cascade="none">
      <key column="PageId" />
      <one-to-many class="Cofoundry.Domain.Data.PagePublishStatusQuery" />
    </set>
    <set name="AccessRules" inverse="true" cascade="none">
      <key column="PageId" />
      <one-to-many class="Cofoundry.Domain.Data.PageAccessRule" />
    </set>
  </class>

  <class name="Cofoundry.Domain.Data.PageAccessRule" table="PageAccessRule" schema="{{schema}}">
    <id name="PageAccessRuleId" type="int"><generator class="native" /></id>
    <property name="PageId" type="int" not-null="true" />
    <many-to-one name="Page" column="PageId" insert="false" update="false" />
    <property name="UserAreaCode" type="AnsiStringFixedLength" length="3" not-null="true" />
    <many-to-one name="UserArea" column="UserAreaCode" insert="false" update="false" />
    <property name="RoleId" type="int" />
    <many-to-one name="Role" column="RoleId" insert="false" update="false" />
    <property name="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" type="int" not-null="true" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="Cofoundry.Domain.Data.PageBlockType" table="PageBlockType" schema="{{schema}}">
    <id name="PageBlockTypeId" type="int"><generator class="native" /></id>
    <property name="Name" type="string" length="50" not-null="true" />
    <property name="Description" type="string" length="2147483647" />
    <property name="FileName" type="string" length="50" not-null="true" />
    <property name="IsArchived" type="boolean" not-null="true" />
    <property name="CreateDate" type="DateTime" not-null="true" />
    <property name="UpdateDate" type="DateTime" not-null="true" />
    <set name="PageBlockTemplates" inverse="true" cascade="none">
      <key column="PageBlockTypeId" />
      <one-to-many class="Cofoundry.Domain.Data.PageBlockTypeTemplate" />
    </set>
    <set name="PageVersionBlocks" inverse="true" cascade="none">
      <key column="PageBlockTypeId" />
      <one-to-many class="Cofoundry.Domain.Data.PageVersionBlock" />
    </set>
  </class>

  <class name="Cofoundry.Domain.Data.PageBlockTypeTemplate" table="PageBlockTypeTemplate" schema="{{schema}}">
    <id name="PageBlockTypeTemplateId" type="int"><generator class="native" /></id>
    <property name="PageBlockTypeId" type="int" not-null="true" />
    <many-to-one name="PageBlockType" column="PageBlockTypeId" insert="false" update="false" />
    <property name="Name" type="string" length="50" not-null="true" />
    <property name="Description" type="string" length="2147483647" />
    <property name="FileName" type="string" length="50" not-null="true" />
    <property name="CreateDate" type="DateTime" not-null="true" />
  </class>

  <class name="Cofoundry.Domain.Data.PageDirectory" table="PageDirectory" schema="{{schema}}">
    <id name="PageDirectoryId" type="int"><generator class="native" /></id>
    <property name="ParentPageDirectoryId" type="int" />
    <many-to-one name="ParentPageDirectory" column="ParentPageDirectoryId" insert="false" update="false" />
    <property name="Name" type="string" length="200" />
    <property name="UrlPath" type="string" length="200" not-null="true" />
    <property name="AccessRuleViolationActionId" type="int" not-null="true" />
    <property name="UserAreaCodeForSignInRedirect" type="AnsiStringFixedLength" length="3" />
    <many-to-one name="UserAreaForSignInRedirect" column="UserAreaCodeForSignInRedirect" insert="false" update="false" />
    <property name="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" type="int" not-null="true" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" />
    <set name="Pages" inverse="true" cascade="none">
      <key column="PageDirectoryId" />
      <one-to-many class="Cofoundry.Domain.Data.Page" />
    </set>
    <set name="ChildPageDirectories" inverse="true" cascade="none">
      <key column="ParentPageDirectoryId" />
      <one-to-many class="Cofoundry.Domain.Data.PageDirectory" />
    </set>
    <set name="PageDirectoryLocales" inverse="true" cascade="none">
      <key column="PageDirectoryId" />
      <one-to-many class="Cofoundry.Domain.Data.PageDirectoryLocale" />
    </set>
    <set name="AccessRules" inverse="true" cascade="none">
      <key column="PageDirectoryId" />
      <one-to-many class="Cofoundry.Domain.Data.PageDirectoryAccessRule" />
    </set>
    <set name="AncestorPageDirectories" inverse="true" cascade="none">
      <key column="DescendantPageDirectoryId" />
      <one-to-many class="Cofoundry.Domain.Data.PageDirectoryClosure" />
    </set>
    <set name="DescendantPageDirectories" inverse="true" cascade="none">
      <key column="AncestorPageDirectoryId" />
      <one-to-many class="Cofoundry.Domain.Data.PageDirectoryClosure" />
    </set>
    <one-to-one name="PageDirectoryPath" class="Cofoundry.Domain.Data.PageDirectoryPath" cascade="none" />
  </class>

  <class name="Cofoundry.Domain.Data.PageDirectoryAccessRule" table="PageDirectoryAccessRule" schema="{{schema}}">
    <id name="PageDirectoryAccessRuleId" type="int"><generator class="native" /></id>
    <property name="PageDirectoryId" type="int" not-null="true" />
    <many-to-one name="PageDirectory" column="PageDirectoryId" insert="false" update="false" />
    <property name="UserAreaCode" type="AnsiStringFixedLength" length="3" not-null="true" />
    <many-to-one name="UserArea" column="UserAreaCode" insert="false" update="false" />
    <property name="RoleId" type="int" />
    <many-to-one name="Role" column="RoleId" insert="false" update="false" />
    <property name="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" type="int" not-null="true" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="Cofoundry.Domain.Data.PageDirectoryClosure" table="PageDirectoryClosure" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="AncestorPageDirectoryId" type="int" />
      <key-property name="DescendantPageDirectoryId" type="int" />
    </composite-id>
    <property name="Distance" type="int" not-null="true" />
    <many-to-one name="AncestorPageDirectory" column="AncestorPageDirectoryId" insert="false" update="false" />
    <many-to-one name="DescendantPageDirectory" column="DescendantPageDirectoryId" insert="false" update="false" />
  </class>

  <class name="Cofoundry.Domain.Data.PageDirectoryLocale" table="PageDirectoryLocale" schema="{{schema}}">
    <id name="PageDirectoryLocaleId" type="int"><generator class="native" /></id>
    <property name="PageDirectoryId" type="int" not-null="true" />
    <many-to-one name="PageDirectory" column="PageDirectoryId" insert="false" update="false" />
    <property name="LocaleId" type="int" not-null="true" />
    <many-to-one name="Locale" column="LocaleId" insert="false" update="false" />
    <property name="UrlPath" type="string" length="64" not-null="true" />
    <property name="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" type="int" not-null="true" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="Cofoundry.Domain.Data.PageDirectoryPath" table="PageDirectoryPath" schema="{{schema}}">
    <id name="PageDirectoryId" type="int">
      <generator class="foreign"><param name="property">PageDirectory</param></generator>
    </id>
    <property name="Depth" type="int" not-null="true" />
    <property name="FullUrlPath" type="string" length="2147483647" not-null="true" />
    <one-to-one name="PageDirectory" class="Cofoundry.Domain.Data.PageDirectory" constrained="true" />
  </class>

  <class name="Cofoundry.Domain.Data.PageGroup" table="PageGroup" schema="{{schema}}">
    <id name="PageGroupId" type="int"><generator class="native" /></id>
    <property name="GroupName" type="string" length="64" not-null="true" />
    <property name="ParentGroupId" column="ParentPageGroupId" type="int" />
    <many-to-one name="ParentPageGroup" column="ParentPageGroupId" insert="false" update="false" />
    <property name="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" type="int" not-null="true" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" />
    <set name="PageGroupItems" inverse="true" cascade="none">
      <key column="PageGroupId" />
      <one-to-many class="Cofoundry.Domain.Data.PageGroupItem" />
    </set>
    <set name="ChildPageGroups" inverse="true" cascade="none">
      <key column="ParentPageGroupId" />
      <one-to-many class="Cofoundry.Domain.Data.PageGroup" />
    </set>
  </class>

  <class name="Cofoundry.Domain.Data.PageGroupItem" table="PageGroupItem" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="PageId" type="int" />
      <key-property name="PageGroupId" type="int" />
    </composite-id>
    <property name="Ordering" type="int" not-null="true" />
    <property name="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" type="int" not-null="true" />
    <many-to-one name="Page" column="PageId" insert="false" update="false" />
    <many-to-one name="PageGroup" column="PageGroupId" insert="false" update="false" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="Cofoundry.Domain.Data.PagePublishStatusQuery" table="PagePublishStatusQuery" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="PageId" type="int" />
      <key-property name="PublishStatusQueryId" type="short" />
    </composite-id>
    <property name="PageVersionId" type="int" not-null="true" />
    <many-to-one name="Page" column="PageId" insert="false" update="false" />
    <many-to-one name="PageVersion" column="PageVersionId" insert="false" update="false" />
  </class>

  <class name="Cofoundry.Domain.Data.PageTag" table="PageTag" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="PageId" type="int" />
      <key-property name="TagId" type="int" />
    </composite-id>
    <property name="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" type="int" not-null="true" />
    <many-to-one name="Page" column="PageId" insert="false" update="false" />
    <many-to-one name="Tag" column="TagId" insert="false" update="false" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="Cofoundry.Domain.Data.PageTemplate" table="PageTemplate" schema="{{schema}}">
    <id name="PageTemplateId" type="int"><generator class="native" /></id>
    <property name="PageTypeId" type="int" not-null="true" />
    <property name="FileName" type="string" length="100" not-null="true" />
    <property name="FullPath" type="string" length="400" not-null="true" />
    <property name="Name" type="string" length="100" not-null="true" />
    <property name="Description" type="string" length="2147483647" />
    <property name="CustomEntityDefinitionCode" type="string" length="6" />
    <property name="CustomEntityModelType" type="string" length="400" />
    <property name="IsArchived" type="boolean" not-null="true" />
    <property name="CreateDate" type="DateTime" not-null="true" />
    <property name="UpdateDate" type="DateTime" not-null="true" />
    <set name="PageTemplateRegions" inverse="true" cascade="none">
      <key column="PageTemplateId" />
      <one-to-many class="Cofoundry.Domain.Data.PageTemplateRegion" />
    </set>
    <set name="PageVersions" inverse="true" cascade="none">
      <key column="PageTemplateId" />
      <one-to-many class="Cofoundry.Domain.Data.PageVersion" />
    </set>
  </class>

  <class name="Cofoundry.Domain.Data.PageTemplateRegion" table="PageTemplateRegion" schema="{{schema}}">
    <id name="PageTemplateRegionId" type="int"><generator class="native" /></id>
    <property name="PageTemplateId" type="int" not-null="true" />
    <many-to-one name="PageTemplate" column="PageTemplateId" insert="false" update="false" />
    <property name="Name" type="string" length="50" not-null="true" />
    <property name="IsCustomEntityRegion" type="boolean" not-null="true" />
    <property name="CreateDate" type="DateTime" not-null="true" />
    <property name="UpdateDate" type="DateTime" not-null="true" />
    <set name="PageVersionBlocks" inverse="true" cascade="none">
      <key column="PageTemplateRegionId" />
      <one-to-many class="Cofoundry.Domain.Data.PageVersionBlock" />
    </set>
  </class>

  <class name="Cofoundry.Domain.Data.PageVersion" table="PageVersion" schema="{{schema}}">
    <id name="PageVersionId" type="int"><generator class="native" /></id>
    <property name="PageId" type="int" not-null="true" />
    <many-to-one name="Page" column="PageId" insert="false" update="false" />
    <property name="PageTemplateId" type="int" not-null="true" />
    <many-to-one name="PageTemplate" column="PageTemplateId" insert="false" update="false" />
    <property name="DisplayVersion" type="int" not-null="true" />
    <property name="Title" type="string" length="300" not-null="true" />
    <property name="MetaDescription" type="string" length="300" not-null="true" />
    <property name="WorkFlowStatusId" type="int" not-null="true" />
    <property name="ExcludeFromSitemap" type="boolean" not-null="true" />
    <property name="OpenGraphTitle" type="string" length="300" />
    <property name="OpenGraphDescription" type="string" length="2147483647" />
    <property name="OpenGraphImageId" type="int" />
    <many-to-one name="OpenGraphImageAsset" column="OpenGraphImageId" insert="false" update="false" />
    <property name="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" type="int" not-null="true" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" />
    <set name="PagePublishStatusQueries" inverse="true" cascade="none">
      <key column="PageVersionId" />
      <one-to-many class="Cofoundry.Domain.Data.PagePublishStatusQuery" />
    </set>
    <set name="PageVersionBlocks" inverse="true" cascade="none">
      <key column="PageVersionId" />
      <one-to-many class="Cofoundry.Domain.Data.PageVersionBlock" />
    </set>
  </class>

  <class name="Cofoundry.Domain.Data.PageVersionBlock" table="PageVersionBlock" schema="{{schema}}">
    <id name="PageVersionBlockId" type="int"><generator class="native" /></id>
    <property name="PageVersionId" type="int" not-null="true" />
    <many-to-one name="PageVersion" column="PageVersionId" insert="false" update="false" />
    <property name="PageTemplateRegionId" type="int" not-null="true" />
    <many-to-one name="PageTemplateRegion" column="PageTemplateRegionId" insert="false" update="false" />
    <property name="PageBlockTypeId" type="int" not-null="true" />
    <many-to-one name="PageBlockType" column="PageBlockTypeId" insert="false" update="false" />
    <property name="SerializedData" type="string" length="2147483647" not-null="true" />
    <property name="Ordering" type="int" not-null="true" />
    <property name="PageBlockTypeTemplateId" type="int" />
    <many-to-one name="PageBlockTypeTemplate" column="PageBlockTypeTemplateId" insert="false" update="false" />
    <property name="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" type="int" not-null="true" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" />
    <property name="UpdateDate" type="DateTime" not-null="true" />
  </class>

  <class name="Cofoundry.Domain.Data.Permission" table="Permission" schema="{{schema}}">
    <id name="PermissionId" type="int"><generator class="native" /></id>
    <property name="EntityDefinitionCode" type="AnsiStringFixedLength" length="6" />
    <property name="PermissionCode" type="AnsiStringFixedLength" length="6" not-null="true" />
    <set name="RolePermissions" inverse="true" cascade="none">
      <key column="PermissionId" />
      <one-to-many class="Cofoundry.Domain.Data.RolePermission" />
    </set>
  </class>

  <class name="Cofoundry.Domain.Data.Role" table="Role" schema="{{schema}}">
    <id name="RoleId" type="int"><generator class="native" /></id>
    <property name="Title" type="string" length="50" not-null="true" />
    <property name="RoleCode" type="AnsiStringFixedLength" length="3" />
    <property name="UserAreaCode" type="AnsiStringFixedLength" length="3" not-null="true" />
    <many-to-one name="UserArea" column="UserAreaCode" insert="false" update="false" />
    <set name="RolePermissions" inverse="true" cascade="none">
      <key column="RoleId" />
      <one-to-many class="Cofoundry.Domain.Data.RolePermission" />
    </set>
    <set name="PageAccessRules" inverse="true" cascade="none">
      <key column="RoleId" />
      <one-to-many class="Cofoundry.Domain.Data.PageAccessRule" />
    </set>
    <set name="PageDirectoryAccessRules" inverse="true" cascade="none">
      <key column="RoleId" />
      <one-to-many class="Cofoundry.Domain.Data.PageDirectoryAccessRule" />
    </set>
  </class>

  <class name="Cofoundry.Domain.Data.RolePermission" table="RolePermission" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="RoleId" type="int" />
      <key-property name="PermissionId" type="int" />
    </composite-id>
    <many-to-one name="Role" column="RoleId" insert="false" update="false" />
    <many-to-one name="Permission" column="PermissionId" insert="false" update="false" />
  </class>

  <class name="Cofoundry.Domain.Data.Tag" table="Tag" schema="{{schema}}">
    <id name="TagId" type="int"><generator class="native" /></id>
    <property name="TagText" type="string" length="32" not-null="true" />
    <property name="CreateDate" type="DateTime" not-null="true" />
  </class>

  <class name="Cofoundry.Domain.Data.User" table="User" schema="{{schema}}">
    <id name="UserId" type="int"><generator class="native" /></id>
    <property name="FirstName" type="string" length="32" />
    <property name="LastName" type="string" length="32" />
    <property name="DisplayName" type="string" length="150" />
    <property name="Email" type="string" length="150" />
    <property name="UniqueEmail" type="string" length="150" />
    <property name="Username" type="string" length="150" not-null="true" />
    <property name="UniqueUsername" type="string" length="150" not-null="true" />
    <property name="EmailDomainId" type="int" />
    <many-to-one name="EmailDomain" column="EmailDomainId" insert="false" update="false" />
    <property name="Password" type="string" length="2147483647" />
    <property name="PasswordHashVersion" type="int" />
    <property name="SecurityStamp" type="string" length="2147483647" not-null="true" />
    <property name="DeletedDate" type="DateTime" />
    <property name="DeactivatedDate" type="DateTime" />
    <property name="LastPasswordChangeDate" type="DateTime" not-null="true" />
    <property name="LastSignInDate" type="DateTime" />
    <property name="PreviousSignInDate" type="DateTime" />
    <property name="RequirePasswordChange" type="boolean" not-null="true" />
    <property name="RoleId" type="int" not-null="true" />
    <many-to-one name="Role" column="RoleId" insert="false" update="false" />
    <property name="UserAreaCode" type="AnsiStringFixedLength" length="3" not-null="true" />
    <many-to-one name="UserArea" column="UserAreaCode" insert="false" update="false" />
    <property name="IsSystemAccount" type="boolean" not-null="true" />
    <property name="AccountVerifiedDate" type="DateTime" />
    <property name="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" type="int" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="Cofoundry.Domain.Data.UserArea" table="UserArea" schema="{{schema}}">
    <id name="UserAreaCode" type="AnsiStringFixedLength" length="3">
      <generator class="assigned" />
    </id>
    <property name="Name" type="string" length="20" not-null="true" />
    <set name="Users" inverse="true" cascade="none">
      <key column="UserAreaCode" />
      <one-to-many class="Cofoundry.Domain.Data.User" />
    </set>
    <set name="PageAccessRules" inverse="true" cascade="none">
      <key column="UserAreaCode" />
      <one-to-many class="Cofoundry.Domain.Data.PageAccessRule" />
    </set>
    <set name="PageDirectoryAccessRules" inverse="true" cascade="none">
      <key column="UserAreaCode" />
      <one-to-many class="Cofoundry.Domain.Data.PageDirectoryAccessRule" />
    </set>
  </class>

</hibernate-mapping>
```

FILE: GetUserForAuthentication.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetUserForAuthenticationQuery
{
    public static IQueryable<User> GetUserForAuthentication(ISession session, string userAreaCode, string uniqueUsername)
    {
        return session.Query<User>()
            .Where(u => u.UserAreaCode == userAreaCode)
            .Where(u => !u.IsSystemAccount && u.DeletedDate == null && u.DeactivatedDate == null)
            .Where(u => u.UniqueUsername == uniqueUsername);
    }
}
```

FILE: GetAllActiveLocales.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetAllActiveLocalesQuery
{
    public static IQueryable<Locale> GetAllActiveLocales(ISession session)
    {
        return session.Query<Locale>()
            .Where(l => l.IsActive)
            .OrderBy(l => l.LocaleName);
    }
}
```

FILE: GetAllPageBlockTypeSummaries.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetAllPageBlockTypeSummariesQuery
{
    public static IQueryable<PageBlockType> GetAllPageBlockTypeSummaries(ISession session)
    {
        return session.Query<PageBlockType>()
            .Where(p => !p.IsArchived)
            .OrderBy(m => m.Name);
    }
}
```

FILE: GetAllPageDirectoryRoutes.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetAllPageDirectoryRoutesQuery
{
    public static IQueryable<PageDirectory> GetAllPageDirectoryRoutes(ISession session)
    {
        return session.Query<PageDirectory>();
    }
}
```

FILE: GetAllPageGroupMicroSummaries.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupMicroSummariesQuery
{
    public static IQueryable<PageGroup> GetAllPageGroupMicroSummaries(ISession session)
    {
        return session.Query<PageGroup>()
            .OrderBy(m => m.GroupName);
    }
}
```

FILE: GetAllPageTemplateMicroSummaries.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetAllPageTemplateMicroSummariesQuery
{
    public static IQueryable<PageTemplate> GetAllPageTemplateMicroSummaries(ISession session)
    {
        return session.Query<PageTemplate>()
            .Where(p => !p.IsArchived)
            .OrderBy(l => l.FileName);
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdQuery
{
    public static IQueryable<Page> GetPageAccessRuleSetDetailsByPageId(ISession session, int pageId)
    {
        return session.Query<Page>()
            .Where(i => i.PageId == pageId);
    }
}
```

FILE: GetPageInheritedAccessRuleClosures.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageInheritedAccessRuleClosuresQuery
{
    public static IQueryable<PageDirectoryClosure> GetPageInheritedAccessRuleClosures(ISession session, int pageDirectoryId)
    {
        return session.Query<PageDirectoryClosure>()
            .Where(d => d.DescendantPageDirectoryId == pageDirectoryId)
            .Where(d => session.Query<PageDirectoryAccessRule>().Any(r => r.PageDirectoryId == d.AncestorPageDirectoryId))
            .OrderByDescending(d => d.Distance);
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQuery
{
    public static IQueryable<PageDirectory> GetPageDirectoryAccessDetailsByPageDirectoryId(ISession session, int pageDirectoryId)
    {
        return session.Query<PageDirectory>()
            .Where(i => i.PageDirectoryId == pageDirectoryId);
    }
}
```

FILE: GetPageDirectoryInheritedAccessRuleClosures.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryInheritedAccessRuleClosuresQuery
{
    public static IQueryable<PageDirectoryClosure> GetPageDirectoryInheritedAccessRuleClosures(ISession session, int pageDirectoryId)
    {
        return session.Query<PageDirectoryClosure>()
            .Where(i => i.DescendantPageDirectoryId == pageDirectoryId)
            .Where(i => i.AncestorPageDirectoryId != i.DescendantPageDirectoryId)
            .Where(d => session.Query<PageDirectoryAccessRule>().Any(r => r.PageDirectoryId == d.AncestorPageDirectoryId))
            .OrderByDescending(d => d.Distance);
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRange.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryEntityMicroSummariesByIdRangeQuery
{
    public static IQueryable<PageDirectory> GetPageDirectoryEntityMicroSummariesByIdRange(ISession session, IEnumerable<int> pageDirectoryIds)
    {
        return session.Query<PageDirectory>()
            .Where(d => pageDirectoryIds.Contains(d.PageDirectoryId));
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRange.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionEntityMicroSummariesByIdRangeQuery
{
    public static IQueryable<PageVersion> GetPageVersionEntityMicroSummariesByIdRange(ISession session, IEnumerable<int> pageVersionIds)
    {
        return session.Query<PageVersion>()
            .Where(v => pageVersionIds.Contains(v.PageVersionId));
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRange.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockEntityMicroSummariesByIdRangeQuery
{
    public static IQueryable<PageVersionBlock> GetPageVersionBlockEntityMicroSummariesByIdRange(ISession session, IEnumerable<int> pageVersionBlockIds)
    {
        return session.Query<PageVersionBlock>()
            .Where(p => !p.PageBlockType.IsArchived)
            .Where(m => pageVersionBlockIds.Contains(m.PageVersionBlockId));
    }
}
```

FILE: GetLatestPageVersionForDetails.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetLatestPageVersionForDetailsQuery
{
    // Assumed values of WorkFlowStatus.Draft and WorkFlowStatus.Published.
    private const int DraftWorkFlowStatusId = 1;
    private const int PublishedWorkFlowStatusId = 2;

    public static IQueryable<PageVersion> GetLatestPageVersionForDetails(ISession session, int pageId)
    {
        return session.Query<PageVersion>()
            .Where(v => !v.PageTemplate.IsArchived)
            .Where(v => v.PageId == pageId)
            .OrderByDescending(v => v.WorkFlowStatusId == DraftWorkFlowStatusId ? 1 : 0)
            .ThenByDescending(v => v.WorkFlowStatusId == PublishedWorkFlowStatusId ? 1 : 0)
            .ThenByDescending(v => v.CreateDate);
    }
}
```

FILE: GetSpecificPageVersionForRender.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetSpecificPageVersionForRenderQuery
{
    public static IQueryable<PageVersion> GetSpecificPageVersionForRender(ISession session, int pageId, int pageVersionId)
    {
        return session.Query<PageVersion>()
            .Where(v => !v.PageTemplate.IsArchived)
            .Where(v => v.PageId == pageId)
            .Where(v => v.PageVersionId == pageVersionId);
    }
}
```

FILE: GetAllPagesForRouteLookup.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetAllPagesForRouteLookupQuery
{
    public static IQueryable<Page> GetAllPagesForRouteLookup(ISession session)
    {
        return session.Query<Page>();
    }
}
```

FILE: GetPageTemplateDetailsById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplateDetailsByIdQuery
{
    public static IQueryable<PageTemplate> GetPageTemplateDetailsById(ISession session, int pageTemplateId)
    {
        return session.Query<PageTemplate>()
            .Where(l => l.PageTemplateId == pageTemplateId);
    }
}
```

FILE: GetPageVersionSummariesByPageId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionSummariesByPageIdQuery
{
    // Assumed value of WorkFlowStatus.Draft.
    private const int DraftWorkFlowStatusId = 1;

    public static IQueryable<PageVersion> GetPageVersionSummariesByPageId(ISession session, int pageId)
    {
        return session.Query<PageVersion>()
            .Where(v => !v.PageTemplate.IsArchived)
            .Where(v => v.PageId == pageId)
            .OrderByDescending(v => v.WorkFlowStatusId == DraftWorkFlowStatusId ? 1 : 0)
            .ThenByDescending(v => v.CreateDate);
    }
}
```

FILE: GetRolesWithRoleCode.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetRolesWithRoleCodeQuery
{
    public static IQueryable<Role> GetRolesWithRoleCode(ISession session)
    {
        return session.Query<Role>()
            .Where(r => r.RoleCode != null);
    }
}
```

FILE: GetUpdateCurrentUserCommandById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetUpdateCurrentUserCommandByIdQuery
{
    public static IQueryable<User> GetUpdateCurrentUserCommandById(ISession session, int userId)
    {
        return session.Query<User>()
            .Where(u => !u.IsSystemAccount && u.DeletedDate == null && u.DeactivatedDate == null)
            .Where(u => u.UserId == userId);
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageAccessRuleSetCommandByIdQuery
{
    public static IQueryable<Page> GetUpdatePageAccessRuleSetCommandById(ISession session, int id)
    {
        return session.Query<Page>()
            .Where(i => i.PageId == id);
    }
}
```

FILE: GetUpdatePageCommandById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageCommandByIdQuery
{
    public static IQueryable<Page> GetUpdatePageCommandById(ISession session, int id)
    {
        return session.Query<Page>()
            .Where(i => i.PageId == id);
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery
{
    public static IQueryable<PageDirectory> GetUpdatePageDirectoryAccessRuleSetCommandById(ISession session, int id)
    {
        return session.Query<PageDirectory>()
            .Where(i => i.PageDirectoryId == id);
    }
}
```

FILE: GetUpdatePageDirectoryCommandById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryCommandByIdQuery
{
    public static IQueryable<PageDirectory> GetUpdatePageDirectoryCommandById(ISession session, int id)
    {
        return session.Query<PageDirectory>()
            .Where(i => i.PageDirectoryId == id);
    }
}
```

FILE: GetUpdatePageDraftVersionCommandById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDraftVersionCommandByIdQuery
{
    // Assumed value of WorkFlowStatus.Draft.
    private const int DraftWorkFlowStatusId = 1;

    public static IQueryable<PageVersion> GetUpdatePageDraftVersionCommandById(ISession session, int id)
    {
        return session.Query<PageVersion>()
            .Where(v => !v.PageTemplate.IsArchived)
            .Where(v => v.PageId == id)
            .Where(v => v.WorkFlowStatusId == DraftWorkFlowStatusId);
    }
}
```

FILE: GetUpdatePageVersionBlockCommandById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageVersionBlockCommandByIdQuery
{
    public static IQueryable<PageVersionBlock> GetUpdatePageVersionBlockCommandById(ISession session, int id)
    {
        return session.Query<PageVersionBlock>()
            .Where(b => b.PageVersionBlockId == id);
    }
}
```

FILE: GetUpdateUserCommandById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetUpdateUserCommandByIdQuery
{
    public static IQueryable<User> GetUpdateUserCommandById(ISession session, int id)
    {
        return session.Query<User>()
            .Where(u => u.DeletedDate == null)
            .Where(u => !u.IsSystemAccount)
            .Where(u => u.UserId == id);
    }
}
```

FILE: GetUserDetailsById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetUserDetailsByIdQuery
{
    public static IQueryable<User> GetUserDetailsById(ISession session, int userId)
    {
        return session.Query<User>()
            .Where(u => u.UserId == userId);
    }
}
```

FILE: GetUserMicroSummaryByEmail.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByEmailQuery
{
    // The email must already be normalized by the caller.
    public static IQueryable<User> GetUserMicroSummaryByEmail(ISession session, string userAreaCode, string email)
    {
        return session.Query<User>()
            .Where(u => u.UserAreaCode == userAreaCode)
            .Where(u => u.Email == email);
    }
}
```

FILE: GetUserMicroSummaryById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByIdQuery
{
    public static IQueryable<User> GetUserMicroSummaryById(ISession session, int userId)
    {
        return session.Query<User>()
            .Where(u => u.UserId == userId);
    }
}
```

FILE: GetUserMicroSummaryByUsername.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByUsernameQuery
{
    // The username must already be uniquified by the caller.
    public static IQueryable<User> GetUserMicroSummaryByUsername(ISession session, string userAreaCode, string username)
    {
        return session.Query<User>()
            .Where(u => u.UserAreaCode == userAreaCode)
            .Where(u => u.UniqueUsername == username);
    }
}
```

FILE: GetUserSummaryById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetUserSummaryByIdQuery
{
    public static IQueryable<User> GetUserSummaryById(ISession session, int userId)
    {
        return session.Query<User>()
            .Where(u => u.UserId == userId);
    }
}
```

FILE: GetUserForAccountVerification.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetUserForAccountVerificationQuery
{
    public static IQueryable<User> GetUserForAccountVerification(ISession session, int userId)
    {
        return session.Query<User>()
            .Where(u => u.UserId == userId);
    }
}
```

FILE: GetPageVersionBlocksByPageVersionId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlocksByPageVersionIdQuery
{
    public static IQueryable<PageVersionBlock> GetPageVersionBlocksByPageVersionId(ISession session, int pageVersionId)
    {
        return session.Query<PageVersionBlock>()
            .Where(p => !p.PageBlockType.IsArchived)
            .Where(m => m.PageVersionId == pageVersionId);
    }
}
```

FILE: GetPageVersionBlockForRender.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockForRenderQuery
{
    public static IQueryable<PageVersionBlock> GetPageVersionBlockForRender(ISession session, int pageVersionBlockId)
    {
        return session.Query<PageVersionBlock>()
            .Where(p => !p.PageBlockType.IsArchived)
            .Where(m => m.PageVersionBlockId == pageVersionBlockId);
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The DbContext file has no own output: its DbSets correspond to the 28 entity classes, its default schema is written as schema on every class of the mapping, and its configuration calls are carried by the mapping document. The DbContext's constructor, OnConfiguring and the excluded DbSets are not translated.",
    "All 28 entity classes of the excerpt are translated. Interfaces (IUpdateAuditable, ICreateAuditable, IEntityTag, IEntityAccessRestrictable and others), the Obsolete attributes, the navigation properties leading to entities outside the excerpt, and the XML doc comments are left out. Role.IsAnonymousRole and Role.IsSuperAdminRole are dropped because they use constants outside the excerpt.",
    "Each entity class is a plain class; its properties are public virtual; navigations that are not nullable are initialized with null!, collections with HashSet, and the byte array with an empty collection expression.",
    "The mapping is one document Cofoundry.Domain.Data.hbm.xml with every class carrying schema {{schema}}. Triggers named in HasTrigger are not mapped; they stay in the database and fire on the statements NHibernate issues.",
    "Identity keys use the native generator (SQL Server identity). UserArea uses an assigned char(3) key. PageDirectoryPath uses the foreign generator on its one-to-one to PageDirectory, the one-to-one primary key association of the excerpt.",
    "Composite keys (ImageAssetGroupItem, ImageAssetTag, PageDirectoryClosure, PageGroupItem, PagePublishStatusQuery, PageTag, RolePermission) are mapped as mapped composite identifiers. Each of those classes overrides Equals and GetHashCode on its key properties, which NHibernate needs for a mapped composite identifier.",
    "Each foreign key column is mapped twice in the same way: the scalar property (for example CreatorId, PageId, UserAreaCode) is writable, and the many-to-one navigation (for example Creator, Page, UserArea) is read-only with insert and update set to false. Assigning a navigation alone therefore does not change the stored foreign key.",
    "PageGroup.ParentGroupId is mapped to the column ParentPageGroupId, as the excerpt's PageGroupMap note states for the installation script; the many-to-one ParentPageGroup uses the same column.",
    "Column types: IsCharType(n) is AnsiStringFixedLength of length n (char(n)); IsUnicode(false) is AnsiString (varchar); IsNVarCharMaxType is a string of length 2147483647, which NHibernate's SQL Server dialect renders as nvarchar(max). Unconfigured strings in the excerpt get nvarchar(max) as EF Core does by default (OpenGraphDescription, Password-like text columns are configured as stated). EmailDomain.NameHash is a binary of length 2147483647 (varbinary(max)), the EF Core default, because the excerpt configures no length.",
    "Non-nullable CLR types are mapped not-null. PageVersion.MetaDescription is mapped not-null with length 300 because its map calls IsRequired, although its CLR type is nullable.",
    "The auditing columns follow the conventions of CreateAuditableMappingHelper and UpdateAuditableMappingHelper, which are not in the excerpt: CreatorId and CreateDate, plus UpdaterId and UpdateDate for update-auditable entities. The names are assumed.",
    "IsUtc() is not reproduced; DateTime values are stored as NHibernate maps them. Neither AsNoTracking nor its read-only effect is reproduced by the query files; the LINQ queries return tracked entities.",
    "The query files are NHibernate LINQ queries with the role CSharpLinqQuery, one static class per query and one method per class returning IQueryable of the entity. Each query returns the entity rows, not the projections of the source; the caller applies First, Single, Count, the paging and the mapping. No HQL or SQL files were written.",
    "Collection Include calls are not replicated as fetch joins, so the collections load lazily with the session; the root rows are the same. Several handler queries are translated only as their root query, see the list of omitted queries.",
    "The enum value of WorkFlowStatus.Draft is assumed to be 1 and of WorkFlowStatus.Published to be 2; they are written as constants in GetLatestPageVersionForDetails, GetPageVersionSummariesByPageId and GetUpdatePageDraftVersionCommandById. Verify them against the enum.",
    "The parameter types of the Contains queries are IEnumerable of int. NHibernate's LINQ provider must accept Contains over a captured IEnumerable of int.",
    "The inherited access rule queries use a correlated Any over session.Query of PageDirectoryAccessRule inside the Where; the excerpt's count of the ancestor's AccessRules is rewritten to that Any, as the excerpt's own note describes.",
    "The omitted queries, not translated: AuthenticateUserCredentials's rules and logging (other handlers); GetPageRouteLookup's page version, template, access rule, directory and locale queries (only Pages is translated); GetPageRenderDetailsById's non-specific branch and its page block query; GetPageRenderDetailsByIdRange (publish status filter chosen at run time, and its page block query); GetPageRenderSummaryById's non-specific branch; GetPageSummariesByIdRange (uses the enum value PublishStatusQuery.Latest, whose value is not in the excerpt); GetPageTemplateDetailsById's count (a scalar); GetPageRegionDetails's regions query (left out by the excerpt); GetPageVersionBlockRenderDetails's ordered block id query and template lookup; the scalar and projection parts of the summaries and micro summaries; and the in-memory mappings of all handlers, which are not queries.",
    "Queries equivalent to a translated one are not written again: GetAllPageGroupSummaries returns the rows of GetAllPageGroupMicroSummaries; GetPageDirectoryTree returns the rows of GetAllPageDirectoryRoutes; GetPageRenderSummaryById's specific-version branch returns the rows of GetSpecificPageVersionForRender; GetPageRenderDetailsById's page block query is the same as GetPageVersionBlocksByPageVersionId; GetUpdateUserCommandById's and GetUserDetailsById's queries are the same as the translated ones.",
    "Parameters follow the source names where a source query property or handler argument exists: pageId, pageDirectoryId, pageDirectoryIds, pageVersionIds, pageVersionBlockIds, pageTemplateId, userId, userAreaCode, email, username and pageVersionId. The method parameter id stands for the Id of the patchable command queries. GetUserMicroSummaryByUsername and GetUserMicroSummaryByEmail expect the value already uniquified or normalized by the caller, as the excerpt's handlers do before the query.",
    "The GetUserForAuthentication, GetUserForAccountVerification and GetUpdateCurrentUserCommandById queries take the user id or user area code from the execution context, which the caller passes as the parameter of the same name; that context is not part of the query source.",
    "The DbContext's excerpt note says the DbSets of other entities are left out. The translation contains only the entity classes of the excerpt, so no mapping exists for the excluded entities, and no query uses them.",
    "Session factory, configuration, connection string, and the assembly attribute of the mapping are left out as the task requires; the caller supplies the assembly name at build."
  ]
}
```