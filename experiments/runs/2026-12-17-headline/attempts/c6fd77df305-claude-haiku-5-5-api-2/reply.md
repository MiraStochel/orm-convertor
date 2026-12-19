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

    public string GetUniqueCode()
    {
        return (EntityDefinitionCode + PermissionCode).ToUpperInvariant();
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
FILE: Cofoundry.Domain.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" default-lazy="true">

  <class name="Cofoundry.Domain.Data.EmailDomain" table="EmailDomain" schema="{{schema}}">
    <id name="EmailDomainId" column="EmailDomainId" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" length="255" not-null="true" />
    <property name="NameHash" column="NameHash" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <set name="Users" inverse="true">
      <key column="EmailDomainId" />
      <one-to-many class="Cofoundry.Domain.Data.User" />
    </set>
  </class>

  <class name="Cofoundry.Domain.Data.ImageAsset" table="ImageAsset" schema="{{schema}}">
    <id name="ImageAssetId" column="ImageAssetId" type="int">
      <generator class="identity" />
    </id>
    <property name="FileName" column="FileName" length="130" not-null="true" />
    <property name="FileNameOnDisk" column="FileNameOnDisk" length="50" not-null="true" />
    <property name="FileExtension" column="FileExtension" length="30" not-null="true" />
    <property name="VerificationToken" column="VerificationToken" length="6" not-null="true" />
    <property name="WidthInPixels" column="WidthInPixels" />
    <property name="HeightInPixels" column="HeightInPixels" />
    <property name="DefaultAnchorLocation" column="ImageCropAnchorLocationId" />
    <property name="Title" column="Title" length="130" not-null="true" />
    <property name="FileSizeInBytes" column="FileSizeInBytes" />
    <property name="FileUpdateDate" column="FileUpdateDate" type="UtcDateTime" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" insert="false" update="false" />
    <many-to-one name="Creator" column="CreatorId" class="Cofoundry.Domain.Data.User" not-null="true" />
    <property name="UpdateDate" column="UpdateDate" type="UtcDateTime" not-null="true" />
    <property name="UpdaterId" column="UpdaterId" insert="false" update="false" />
    <many-to-one name="Updater" column="UpdaterId" class="Cofoundry.Domain.Data.User" not-null="true" />
    <set name="ImageAssetGroupItems" inverse="true">
      <key column="ImageAssetId" />
      <one-to-many class="Cofoundry.Domain.Data.ImageAssetGroupItem" />
    </set>
    <set name="ImageAssetTags" inverse="true">
      <key column="ImageAssetId" />
      <one-to-many class="Cofoundry.Domain.Data.ImageAssetTag" />
    </set>
  </class>

  <class name="Cofoundry.Domain.Data.ImageAssetGroup" table="ImageAssetGroup" schema="{{schema}}">
    <id name="ImageAssetGroupId" column="ImageAssetGroupId" type="int">
      <generator class="identity" />
    </id>
    <property name="GroupName" column="GroupName" length="64" not-null="true" />
    <property name="ParentImageAssetGroupId" column="ParentImageAssetGroupId" insert="false" update="false" />
    <many-to-one name="ParentImageAssetGroup" column="ParentImageAssetGroupId" class="Cofoundry.Domain.Data.ImageAssetGroup" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" insert="false" update="false" />
    <many-to-one name="Creator" column="CreatorId" class="Cofoundry.Domain.Data.User" not-null="true" />
    <set name="ImageAssetGroupItems" inverse="true">
      <key column="ImageAssetGroupId" />
      <one-to-many class="Cofoundry.Domain.Data.ImageAssetGroupItem" />
    </set>
    <set name="ChildImageAssetGroups" inverse="true">
      <key column="ParentImageAssetGroupId" />
      <one-to-many class="Cofoundry.Domain.Data.ImageAssetGroup" />
    </set>
  </class>

  <class name="Cofoundry.Domain.Data.ImageAssetGroupItem" table="ImageAssetGroupItem" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="ImageAssetId" column="ImageAssetId" />
      <key-property name="ImageAssetGroupId" column="ImageAssetGroupId" />
    </composite-id>
    <property name="ImageAssetId" column="ImageAssetId" insert="false" update="false" />
    <many-to-one name="ImageAsset" column="ImageAssetId" class="Cofoundry.Domain.Data.ImageAsset" insert="false" update="false" />
    <property name="ImageAssetGroupId" column="ImageAssetGroupId" insert="false" update="false" />
    <many-to-one name="ImageAssetGroup" column="ImageAssetGroupId" class="Cofoundry.Domain.Data.ImageAssetGroup" insert="false" update="false" />
    <property name="Ordering" column="Ordering" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" insert="false" update="false" />
    <many-to-one name="Creator" column="CreatorId" class="Cofoundry.Domain.Data.User" not-null="true" />
  </class>

  <class name="Cofoundry.Domain.Data.ImageAssetTag" table="ImageAssetTag" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="ImageAssetId" column="ImageAssetId" />
      <key-property name="TagId" column="TagId" />
    </composite-id>
    <many-to-one name="ImageAsset" column="ImageAssetId" class="Cofoundry.Domain.Data.ImageAsset" insert="false" update="false" />
    <many-to-one name="Tag" column="TagId" class="Cofoundry.Domain.Data.Tag" insert="false" update="false" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" insert="false" update="false" />
    <many-to-one name="Creator" column="CreatorId" class="Cofoundry.Domain.Data.User" not-null="true" />
  </class>

  <class name="Cofoundry.Domain.Data.Locale" table="Locale" schema="{{schema}}">
    <id name="LocaleId" column="LocaleId" type="int">
      <generator class="identity" />
    </id>
    <property name="ParentLocaleId" column="ParentLocaleId" insert="false" update="false" />
    <many-to-one name="ParentLocale" column="ParentLocaleId" class="Cofoundry.Domain.Data.Locale" />
    <property name="IETFLanguageTag" column="IETFLanguageTag" length="16" not-null="true" />
    <property name="LocaleName" column="LocaleName" length="64" not-null="true" />
    <property name="IsActive" column="IsActive" not-null="true" />
    <set name="ChildLocales" inverse="true">
      <key column="ParentLocaleId" />
      <one-to-many class="Cofoundry.Domain.Data.Locale" />
    </set>
  </class>

  <class name="Cofoundry.Domain.Data.Page" table="Page" schema="{{schema}}">
    <id name="PageId" column="PageId" type="int">
      <generator class="identity" />
    </id>
    <property name="PageDirectoryId" column="PageDirectoryId" insert="false" update="false" />
    <many-to-one name="PageDirectory" column="PageDirectoryId" class="Cofoundry.Domain.Data.PageDirectory" not-null="true" />
    <property name="LocaleId" column="LocaleId" insert="false" update="false" />
    <many-to-one name="Locale" column="LocaleId" class="Cofoundry.Domain.Data.Locale" />
    <property name="UrlPath" column="UrlPath" length="200" not-null="true" />
    <property name="PageTypeId" column="PageTypeId" />
    <property name="CustomEntityDefinitionCode" column="CustomEntityDefinitionCode" length="6" />
    <property name="PublishStatusCode" column="PublishStatusCode" length="1" not-null="true" />
    <property name="PublishDate" column="PublishDate" type="UtcDateTime" />
    <property name="LastPublishDate" column="LastPublishDate" type="UtcDateTime" />
    <property name="AccessRuleViolationActionId" column="AccessRuleViolationActionId" />
    <property name="UserAreaCodeForSignInRedirect" column="UserAreaCodeForSignInRedirect" insert="false" update="false" />
    <many-to-one name="UserAreaForSignInRedirect" column="UserAreaCodeForSignInRedirect" class="Cofoundry.Domain.Data.UserArea" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" insert="false" update="false" />
    <many-to-one name="Creator" column="CreatorId" class="Cofoundry.Domain.Data.User" not-null="true" />
    <set name="PageGroupItems" inverse="true">
      <key column="PageId" />
      <one-to-many class="Cofoundry.Domain.Data.PageGroupItem" />
    </set>
    <set name="PageTags" inverse="true">
      <key column="PageId" />
      <one-to-many class="Cofoundry.Domain.Data.PageTag" />
    </set>
    <set name="PageVersions" inverse="true">
      <key column="PageId" />
      <one-to-many class="Cofoundry.Domain.Data.PageVersion" />
    </set>
    <set name="PagePublishStatusQueries" inverse="true">
      <key column="PageId" />
      <one-to-many class="Cofoundry.Domain.Data.PagePublishStatusQuery" />
    </set>
    <set name="AccessRules" inverse="true">
      <key column="PageId" />
      <one-to-many class="Cofoundry.Domain.Data.PageAccessRule" />
    </set>
  </class>

  <class name="Cofoundry.Domain.Data.PageAccessRule" table="PageAccessRule" schema="{{schema}}">
    <id name="PageAccessRuleId" column="PageAccessRuleId" type="int">
      <generator class="identity" />
    </id>
    <property name="PageId" column="PageId" insert="false" update="false" />
    <many-to-one name="Page" column="PageId" class="Cofoundry.Domain.Data.Page" not-null="true" />
    <property name="UserAreaCode" column="UserAreaCode" length="3" insert="false" update="false" />
    <many-to-one name="UserArea" column="UserAreaCode" class="Cofoundry.Domain.Data.UserArea" not-null="true" />
    <property name="RoleId" column="RoleId" insert="false" update="false" />
    <many-to-one name="Role" column="RoleId" class="Cofoundry.Domain.Data.Role" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" insert="false" update="false" />
    <many-to-one name="Creator" column="CreatorId" class="Cofoundry.Domain.Data.User" not-null="true" />
  </class>

  <class name="Cofoundry.Domain.Data.PageBlockType" table="PageBlockType" schema="{{schema}}">
    <id name="PageBlockTypeId" column="PageBlockTypeId" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" length="50" not-null="true" />
    <property name="Description" column="Description" />
    <property name="FileName" column="FileName" length="50" not-null="true" />
    <property name="IsArchived" column="IsArchived" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="UpdateDate" column="UpdateDate" type="UtcDateTime" not-null="true" />
    <set name="PageBlockTemplates" inverse="true">
      <key column="PageBlockTypeId" />
      <one-to-many class="Cofoundry.Domain.Data.PageBlockTypeTemplate" />
    </set>
    <set name="PageVersionBlocks" inverse="true">
      <key column="PageBlockTypeId" />
      <one-to-many class="Cofoundry.Domain.Data.PageVersionBlock" />
    </set>
  </class>

  <class name="Cofoundry.Domain.Data.PageBlockTypeTemplate" table="PageBlockTypeTemplate" schema="{{schema}}">
    <id name="PageBlockTypeTemplateId" column="PageBlockTypeTemplateId" type="int">
      <generator class="identity" />
    </id>
    <property name="PageBlockTypeId" column="PageBlockTypeId" insert="false" update="false" />
    <many-to-one name="PageBlockType" column="PageBlockTypeId" class="Cofoundry.Domain.Data.PageBlockType" not-null="true" />
    <property name="Name" column="Name" length="50" not-null="true" />
    <property name="Description" column="Description" />
    <property name="FileName" column="FileName" length="50" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
  </class>

  <class name="Cofoundry.Domain.Data.PageDirectory" table="PageDirectory" schema="{{schema}}">
    <id name="PageDirectoryId" column="PageDirectoryId" type="int">
      <generator class="identity" />
    </id>
    <property name="ParentPageDirectoryId" column="ParentPageDirectoryId" insert="false" update="false" />
    <many-to-one name="ParentPageDirectory" column="ParentPageDirectoryId" class="Cofoundry.Domain.Data.PageDirectory" />
    <property name="Name" column="Name" length="200" />
    <property name="UrlPath" column="UrlPath" length="200" not-null="true" />
    <property name="AccessRuleViolationActionId" column="AccessRuleViolationActionId" />
    <property name="UserAreaCodeForSignInRedirect" column="UserAreaCodeForSignInRedirect" insert="false" update="false" />
    <many-to-one name="UserAreaForSignInRedirect" column="UserAreaCodeForSignInRedirect" class="Cofoundry.Domain.Data.UserArea" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" insert="false" update="false" />
    <many-to-one name="Creator" column="CreatorId" class="Cofoundry.Domain.Data.User" not-null="true" />
    <set name="Pages" inverse="true">
      <key column="PageDirectoryId" />
      <one-to-many class="Cofoundry.Domain.Data.Page" />
    </set>
    <set name="ChildPageDirectories" inverse="true">
      <key column="ParentPageDirectoryId" />
      <one-to-many class="Cofoundry.Domain.Data.PageDirectory" />
    </set>
    <set name="PageDirectoryLocales" inverse="true">
      <key column="PageDirectoryId" />
      <one-to-many class="Cofoundry.Domain.Data.PageDirectoryLocale" />
    </set>
    <set name="AccessRules" inverse="true">
      <key column="PageDirectoryId" />
      <one-to-many class="Cofoundry.Domain.Data.PageDirectoryAccessRule" />
    </set>
    <set name="AncestorPageDirectories" inverse="true">
      <key column="DescendantPageDirectoryId" />
      <one-to-many class="Cofoundry.Domain.Data.PageDirectoryClosure" />
    </set>
    <set name="DescendantPageDirectories" inverse="true">
      <key column="AncestorPageDirectoryId" />
      <one-to-many class="Cofoundry.Domain.Data.PageDirectoryClosure" />
    </set>
    <one-to-one name="PageDirectoryPath" class="Cofoundry.Domain.Data.PageDirectoryPath" />
  </class>

  <class name="Cofoundry.Domain.Data.PageDirectoryAccessRule" table="PageDirectoryAccessRule" schema="{{schema}}">
    <id name="PageDirectoryAccessRuleId" column="PageDirectoryAccessRuleId" type="int">
      <generator class="identity" />
    </id>
    <property name="PageDirectoryId" column="PageDirectoryId" insert="false" update="false" />
    <many-to-one name="PageDirectory" column="PageDirectoryId" class="Cofoundry.Domain.Data.PageDirectory" not-null="true" />
    <property name="UserAreaCode" column="UserAreaCode" length="3" insert="false" update="false" />
    <many-to-one name="UserArea" column="UserAreaCode" class="Cofoundry.Domain.Data.UserArea" not-null="true" />
    <property name="RoleId" column="RoleId" insert="false" update="false" />
    <many-to-one name="Role" column="RoleId" class="Cofoundry.Domain.Data.Role" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" insert="false" update="false" />
    <many-to-one name="Creator" column="CreatorId" class="Cofoundry.Domain.Data.User" not-null="true" />
  </class>

  <class name="Cofoundry.Domain.Data.PageDirectoryClosure" table="PageDirectoryClosure" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="AncestorPageDirectoryId" column="AncestorPageDirectoryId" />
      <key-property name="DescendantPageDirectoryId" column="DescendantPageDirectoryId" />
    </composite-id>
    <many-to-one name="AncestorPageDirectory" column="AncestorPageDirectoryId" class="Cofoundry.Domain.Data.PageDirectory" insert="false" update="false" />
    <many-to-one name="DescendantPageDirectory" column="DescendantPageDirectoryId" class="Cofoundry.Domain.Data.PageDirectory" insert="false" update="false" />
    <property name="Distance" column="Distance" />
  </class>

  <class name="Cofoundry.Domain.Data.PageDirectoryLocale" table="PageDirectoryLocale" schema="{{schema}}">
    <id name="PageDirectoryLocaleId" column="PageDirectoryLocaleId" type="int">
      <generator class="identity" />
    </id>
    <property name="PageDirectoryId" column="PageDirectoryId" insert="false" update="false" />
    <many-to-one name="PageDirectory" column="PageDirectoryId" class="Cofoundry.Domain.Data.PageDirectory" not-null="true" />
    <property name="LocaleId" column="LocaleId" insert="false" update="false" />
    <many-to-one name="Locale" column="LocaleId" class="Cofoundry.Domain.Data.Locale" not-null="true" />
    <property name="UrlPath" column="UrlPath" length="64" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" insert="false" update="false" />
    <many-to-one name="Creator" column="CreatorId" class="Cofoundry.Domain.Data.User" not-null="true" />
  </class>

  <class name="Cofoundry.Domain.Data.PageDirectoryPath" table="PageDirectoryPath" schema="{{schema}}">
    <id name="PageDirectoryId" column="PageDirectoryId" type="int">
      <generator class="assigned" />
    </id>
    <one-to-one name="PageDirectory" class="Cofoundry.Domain.Data.PageDirectory" constrained="true" />
    <property name="Depth" column="Depth" />
    <property name="FullUrlPath" column="FullUrlPath" not-null="true" />
  </class>

  <class name="Cofoundry.Domain.Data.PageGroup" table="PageGroup" schema="{{schema}}">
    <id name="PageGroupId" column="PageGroupId" type="int">
      <generator class="identity" />
    </id>
    <property name="GroupName" column="GroupName" length="64" not-null="true" />
    <property name="ParentGroupId" column="ParentPageGroupId" insert="false" update="false" />
    <many-to-one name="ParentPageGroup" column="ParentPageGroupId" class="Cofoundry.Domain.Data.PageGroup" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" insert="false" update="false" />
    <many-to-one name="Creator" column="CreatorId" class="Cofoundry.Domain.Data.User" not-null="true" />
    <set name="PageGroupItems" inverse="true">
      <key column="PageGroupId" />
      <one-to-many class="Cofoundry.Domain.Data.PageGroupItem" />
    </set>
    <set name="ChildPageGroups" inverse="true">
      <key column="ParentPageGroupId" />
      <one-to-many class="Cofoundry.Domain.Data.PageGroup" />
    </set>
  </class>

  <class name="Cofoundry.Domain.Data.PageGroupItem" table="PageGroupItem" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="PageId" column="PageId" />
      <key-property name="PageGroupId" column="PageGroupId" />
    </composite-id>
    <many-to-one name="Page" column="PageId" class="Cofoundry.Domain.Data.Page" insert="false" update="false" />
    <many-to-one name="PageGroup" column="PageGroupId" class="Cofoundry.Domain.Data.PageGroup" insert="false" update="false" />
    <property name="Ordering" column="Ordering" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" insert="false" update="false" />
    <many-to-one name="Creator" column="CreatorId" class="Cofoundry.Domain.Data.User" not-null="true" />
  </class>

  <class name="Cofoundry.Domain.Data.PagePublishStatusQuery" table="PagePublishStatusQuery" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="PageId" column="PageId" />
      <key-property name="PublishStatusQueryId" column="PublishStatusQueryId" />
    </composite-id>
    <property name="PageVersionId" column="PageVersionId" insert="false" update="false" />
    <many-to-one name="Page" column="PageId" class="Cofoundry.Domain.Data.Page" insert="false" update="false" />
    <many-to-one name="PageVersion" column="PageVersionId" class="Cofoundry.Domain.Data.PageVersion" />
  </class>

  <class name="Cofoundry.Domain.Data.PageTag" table="PageTag" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="PageId" column="PageId" />
      <key-property name="TagId" column="TagId" />
    </composite-id>
    <many-to-one name="Page" column="PageId" class="Cofoundry.Domain.Data.Page" insert="false" update="false" />
    <many-to-one name="Tag" column="TagId" class="Cofoundry.Domain.Data.Tag" insert="false" update="false" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" insert="false" update="false" />
    <many-to-one name="Creator" column="CreatorId" class="Cofoundry.Domain.Data.User" not-null="true" />
  </class>

  <class name="Cofoundry.Domain.Data.PageTemplate" table="PageTemplate" schema="{{schema}}">
    <id name="PageTemplateId" column="PageTemplateId" type="int">
      <generator class="identity" />
    </id>
    <property name="PageTypeId" column="PageTypeId" />
    <property name="FileName" column="FileName" length="100" not-null="true" />
    <property name="FullPath" column="FullPath" length="400" not-null="true" />
    <property name="Name" column="Name" length="100" not-null="true" />
    <property name="Description" column="Description" />
    <property name="CustomEntityDefinitionCode" column="CustomEntityDefinitionCode" length="6" />
    <property name="CustomEntityModelType" column="CustomEntityModelType" length="400" />
    <property name="IsArchived" column="IsArchived" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="UpdateDate" column="UpdateDate" type="UtcDateTime" not-null="true" />
    <set name="PageTemplateRegions" inverse="true">
      <key column="PageTemplateId" />
      <one-to-many class="Cofoundry.Domain.Data.PageTemplateRegion" />
    </set>
    <set name="PageVersions" inverse="true">
      <key column="PageTemplateId" />
      <one-to-many class="Cofoundry.Domain.Data.PageVersion" />
    </set>
  </class>

  <class name="Cofoundry.Domain.Data.PageTemplateRegion" table="PageTemplateRegion" schema="{{schema}}">
    <id name="PageTemplateRegionId" column="PageTemplateRegionId" type="int">
      <generator class="identity" />
    </id>
    <property name="PageTemplateId" column="PageTemplateId" insert="false" update="false" />
    <many-to-one name="PageTemplate" column="PageTemplateId" class="Cofoundry.Domain.Data.PageTemplate" not-null="true" />
    <property name="Name" column="Name" length="50" not-null="true" />
    <property name="IsCustomEntityRegion" column="IsCustomEntityRegion" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="UpdateDate" column="UpdateDate" type="UtcDateTime" not-null="true" />
    <set name="PageVersionBlocks" inverse="true">
      <key column="PageTemplateRegionId" />
      <one-to-many class="Cofoundry.Domain.Data.PageVersionBlock" />
    </set>
  </class>

  <class name="Cofoundry.Domain.Data.PageVersion" table="PageVersion" schema="{{schema}}">
    <id name="PageVersionId" column="PageVersionId" type="int">
      <generator class="identity" />
    </id>
    <property name="PageId" column="PageId" insert="false" update="false" />
    <many-to-one name="Page" column="PageId" class="Cofoundry.Domain.Data.Page" not-null="true" />
    <property name="PageTemplateId" column="PageTemplateId" insert="false" update="false" />
    <many-to-one name="PageTemplate" column="PageTemplateId" class="Cofoundry.Domain.Data.PageTemplate" not-null="true" />
    <property name="DisplayVersion" column="DisplayVersion" />
    <property name="Title" column="Title" length="300" not-null="true" />
    <property name="MetaDescription" column="MetaDescription" length="300" not-null="true" />
    <property name="WorkFlowStatusId" column="WorkFlowStatusId" />
    <property name="ExcludeFromSitemap" column="ExcludeFromSitemap" not-null="true" />
    <property name="OpenGraphTitle" column="OpenGraphTitle" length="300" />
    <property name="OpenGraphDescription" column="OpenGraphDescription" />
    <property name="OpenGraphImageId" column="OpenGraphImageId" insert="false" update="false" />
    <many-to-one name="OpenGraphImageAsset" column="OpenGraphImageId" class="Cofoundry.Domain.Data.ImageAsset" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" insert="false" update="false" />
    <many-to-one name="Creator" column="CreatorId" class="Cofoundry.Domain.Data.User" not-null="true" />
    <set name="PagePublishStatusQueries" inverse="true">
      <key column="PageVersionId" />
      <one-to-many class="Cofoundry.Domain.Data.PagePublishStatusQuery" />
    </set>
    <set name="PageVersionBlocks" inverse="true">
      <key column="PageVersionId" />
      <one-to-many class="Cofoundry.Domain.Data.PageVersionBlock" />
    </set>
  </class>

  <class name="Cofoundry.Domain.Data.PageVersionBlock" table="PageVersionBlock" schema="{{schema}}">
    <id name="PageVersionBlockId" column="PageVersionBlockId" type="int">
      <generator class="identity" />
    </id>
    <property name="PageVersionId" column="PageVersionId" insert="false" update="false" />
    <many-to-one name="PageVersion" column="PageVersionId" class="Cofoundry.Domain.Data.PageVersion" not-null="true" />
    <property name="PageTemplateRegionId" column="PageTemplateRegionId" insert="false" update="false" />
    <many-to-one name="PageTemplateRegion" column="PageTemplateRegionId" class="Cofoundry.Domain.Data.PageTemplateRegion" not-null="true" />
    <property name="PageBlockTypeId" column="PageBlockTypeId" insert="false" update="false" />
    <many-to-one name="PageBlockType" column="PageBlockTypeId" class="Cofoundry.Domain.Data.PageBlockType" not-null="true" />
    <property name="SerializedData" column="SerializedData" not-null="true" />
    <property name="Ordering" column="Ordering" />
    <property name="PageBlockTypeTemplateId" column="PageBlockTypeTemplateId" insert="false" update="false" />
    <many-to-one name="PageBlockTypeTemplate" column="PageBlockTypeTemplateId" class="Cofoundry.Domain.Data.PageBlockTypeTemplate" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" insert="false" update="false" />
    <many-to-one name="Creator" column="CreatorId" class="Cofoundry.Domain.Data.User" not-null="true" />
    <property name="UpdateDate" column="UpdateDate" not-null="true" />
  </class>

  <class name="Cofoundry.Domain.Data.Permission" table="Permission" schema="{{schema}}">
    <id name="PermissionId" column="PermissionId" type="int">
      <generator class="identity" />
    </id>
    <property name="EntityDefinitionCode" column="EntityDefinitionCode" length="6" />
    <property name="PermissionCode" column="PermissionCode" length="6" not-null="true" />
    <set name="RolePermissions" inverse="true">
      <key column="PermissionId" />
      <one-to-many class="Cofoundry.Domain.Data.RolePermission" />
    </set>
  </class>

  <class name="Cofoundry.Domain.Data.Role" table="Role" schema="{{schema}}">
    <id name="RoleId" column="RoleId" type="int">
      <generator class="identity" />
    </id>
    <property name="Title" column="Title" length="50" not-null="true" />
    <property name="RoleCode" column="RoleCode" length="3" />
    <property name="UserAreaCode" column="UserAreaCode" length="3" insert="false" update="false" />
    <many-to-one name="UserArea" column="UserAreaCode" class="Cofoundry.Domain.Data.UserArea" not-null="true" />
    <set name="RolePermissions" inverse="true">
      <key column="RoleId" />
      <one-to-many class="Cofoundry.Domain.Data.RolePermission" />
    </set>
    <set name="PageAccessRules" inverse="true">
      <key column="RoleId" />
      <one-to-many class="Cofoundry.Domain.Data.PageAccessRule" />
    </set>
    <set name="PageDirectoryAccessRules" inverse="true">
      <key column="RoleId" />
      <one-to-many class="Cofoundry.Domain.Data.PageDirectoryAccessRule" />
    </set>
  </class>

  <class name="Cofoundry.Domain.Data.RolePermission" table="RolePermission" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="RoleId" column="RoleId" />
      <key-property name="PermissionId" column="PermissionId" />
    </composite-id>
    <many-to-one name="Role" column="RoleId" class="Cofoundry.Domain.Data.Role" insert="false" update="false" />
    <many-to-one name="Permission" column="PermissionId" class="Cofoundry.Domain.Data.Permission" insert="false" update="false" />
  </class>

  <class name="Cofoundry.Domain.Data.Tag" table="Tag" schema="{{schema}}">
    <id name="TagId" column="TagId" type="int">
      <generator class="identity" />
    </id>
    <property name="TagText" column="TagText" length="32" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
  </class>

  <class name="Cofoundry.Domain.Data.User" table="`User`" schema="{{schema}}">
    <id name="UserId" column="UserId" type="int">
      <generator class="identity" />
    </id>
    <property name="FirstName" column="FirstName" length="32" />
    <property name="LastName" column="LastName" length="32" />
    <property name="DisplayName" column="DisplayName" length="150" />
    <property name="Email" column="Email" length="150" />
    <property name="UniqueEmail" column="UniqueEmail" length="150" />
    <property name="Username" column="Username" length="150" not-null="true" />
    <property name="UniqueUsername" column="UniqueUsername" length="150" not-null="true" />
    <property name="EmailDomainId" column="EmailDomainId" insert="false" update="false" />
    <many-to-one name="EmailDomain" column="EmailDomainId" class="Cofoundry.Domain.Data.EmailDomain" />
    <property name="Password" column="Password" />
    <property name="PasswordHashVersion" column="PasswordHashVersion" />
    <property name="SecurityStamp" column="SecurityStamp" not-null="true" />
    <property name="DeletedDate" column="DeletedDate" type="UtcDateTime" />
    <property name="DeactivatedDate" column="DeactivatedDate" type="UtcDateTime" />
    <property name="LastPasswordChangeDate" column="LastPasswordChangeDate" type="UtcDateTime" not-null="true" />
    <property name="LastSignInDate" column="LastSignInDate" type="UtcDateTime" />
    <property name="PreviousSignInDate" column="PreviousSignInDate" type="UtcDateTime" />
    <property name="RequirePasswordChange" column="RequirePasswordChange" not-null="true" />
    <property name="RoleId" column="RoleId" insert="false" update="false" />
    <many-to-one name="Role" column="RoleId" class="Cofoundry.Domain.Data.Role" not-null="true" />
    <property name="UserAreaCode" column="UserAreaCode" length="3" insert="false" update="false" />
    <many-to-one name="UserArea" column="UserAreaCode" class="Cofoundry.Domain.Data.UserArea" not-null="true" />
    <property name="IsSystemAccount" column="IsSystemAccount" not-null="true" />
    <property name="AccountVerifiedDate" column="AccountVerifiedDate" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" insert="false" update="false" />
    <many-to-one name="Creator" column="CreatorId" class="Cofoundry.Domain.Data.User" />
  </class>

  <class name="Cofoundry.Domain.Data.UserArea" table="UserArea" schema="{{schema}}">
    <id name="UserAreaCode" column="UserAreaCode" length="3" type="string">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" length="20" not-null="true" />
    <set name="Users" inverse="true">
      <key column="UserAreaCode" />
      <one-to-many class="Cofoundry.Domain.Data.User" />
    </set>
    <set name="PageAccessRules" inverse="true">
      <key column="UserAreaCode" />
      <one-to-many class="Cofoundry.Domain.Data.PageAccessRule" />
    </set>
    <set name="PageDirectoryAccessRules" inverse="true">
      <key column="UserAreaCode" />
      <one-to-many class="Cofoundry.Domain.Data.PageDirectoryAccessRule" />
    </set>
  </class>

</hibernate-mapping>
```
FILE: GetAllActiveLocales.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllActiveLocalesQueries
{
    private const string Hql = """
        from Locale l
        where l.IsActive = true
        order by l.LocaleName
        """;

    public static IQuery GetAllActiveLocales(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```
FILE: GetAllActiveLocales.hql | HqlQuery
```
from Locale l
where l.IsActive = true
order by l.LocaleName
```
FILE: GetAllPageBlockTypeSummaries.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageBlockTypeSummariesQueries
{
    private const string Hql = """
        select distinct b
        from PageBlockType b
        left join fetch b.PageBlockTemplates
        where b.IsArchived = false
        order by b.Name
        """;

    public static IQuery GetAllPageBlockTypeSummaries(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```
FILE: GetAllPageBlockTypeSummaries.hql | HqlQuery
```
select distinct b
from PageBlockType b
left join fetch b.PageBlockTemplates
where b.IsArchived = false
order by b.Name
```
FILE: GetAllPageTemplateMicroSummaries.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageTemplateMicroSummariesQueries
{
    private const string Hql = """
        from PageTemplate t
        where t.IsArchived = false
        order by t.FileName
        """;

    public static IQuery GetAllPageTemplateMicroSummaries(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```
FILE: GetAllPageTemplateMicroSummaries.hql | HqlQuery
```
from PageTemplate t
where t.IsArchived = false
order by t.FileName
```
FILE: GetAllPageDirectoryRoutes.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageDirectoryRoutesQueries
{
    private const string Hql = """
        select distinct d
        from PageDirectory d
        left join fetch d.AccessRules
        left join fetch d.PageDirectoryLocales
        """;

    public static IQuery GetAllPageDirectoryRoutes(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```
FILE: GetAllPageDirectoryRoutes.hql | HqlQuery
```
select distinct d
from PageDirectory d
left join fetch d.AccessRules
left join fetch d.PageDirectoryLocales
```
FILE: GetPageVersionForRenderSummary.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionForRenderSummaryQueries
{
    private const string Hql = """
        select v
        from PageVersion v
        left join fetch v.OpenGraphImageAsset
        where v.PageTemplate.IsArchived = false
          and v.PageId = :pageId
          and v.PageVersionId = :pageVersionId
        """;

    public static IQuery GetPageVersionForRenderSummary(ISession session, int pageId, int pageVersionId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("pageId", pageId)
            .SetParameter("pageVersionId", pageVersionId);
    }
}
```
FILE: GetPageVersionForRenderSummary.hql | HqlQuery
```
select v
from PageVersion v
left join fetch v.OpenGraphImageAsset
where v.PageTemplate.IsArchived = false
  and v.PageId = :pageId
  and v.PageVersionId = :pageVersionId
```
FILE: GetPageTemplateDetailsById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplateDetailsByIdQueries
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
            .SetParameter("pageTemplateId", pageTemplateId);
    }
}
```
FILE: GetPageTemplateDetailsById.hql | HqlQuery
```
select distinct t
from PageTemplate t
left join fetch t.PageTemplateRegions
where t.PageTemplateId = :pageTemplateId
```
FILE: GetUserSummaryById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserSummaryByIdQueries
{
    private const string Hql = """
        select u
        from User u
        left join fetch u.Role
        left join fetch u.Creator
        where u.UserId = :userId
        """;

    public static IQuery GetUserSummaryById(ISession session, int userId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("userId", userId);
    }
}
```
FILE: GetUserSummaryById.hql | HqlQuery
```
select u
from User u
left join fetch u.Role
left join fetch u.Creator
where u.UserId = :userId
```
FILE: GetUserMicroSummaryByEmail.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByEmailQueries
{
    private const string Hql = """
        from User u
        where u.UserAreaCode = :userAreaCode
          and u.Email = :email
        """;

    public static IQuery GetUserMicroSummaryByEmail(ISession session, string userAreaCode, string email)
    {
        return session.CreateQuery(Hql)
            .SetParameter("userAreaCode", userAreaCode)
            .SetParameter("email", email);
    }
}
```
FILE: GetUserMicroSummaryByEmail.hql | HqlQuery
```
from User u
where u.UserAreaCode = :userAreaCode
  and u.Email = :email
```
FILE: GetUserMicroSummaryByUsername.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByUsernameQueries
{
    private const string Hql = """
        from User u
        where u.UserAreaCode = :userAreaCode
          and u.UniqueUsername = :username
        """;

    public static IQuery GetUserMicroSummaryByUsername(ISession session, string userAreaCode, string username)
    {
        return session.CreateQuery(Hql)
            .SetParameter("userAreaCode", userAreaCode)
            .SetParameter("username", username);
    }
}
```
FILE: GetUserMicroSummaryByUsername.hql | HqlQuery
```
from User u
where u.UserAreaCode = :userAreaCode
  and u.UniqueUsername = :username
```
FILE: GetUserForCredentialsAuthentication.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserForCredentialsAuthenticationQueries
{
    private const string Hql = """
        from User u
        where u.UserAreaCode = :userAreaCode
          and u.IsSystemAccount = false
          and u.DeletedDate is null
          and u.DeactivatedDate is null
          and u.UniqueUsername = :uniqueUsername
        """;

    public static IQuery GetUserForCredentialsAuthentication(ISession session, string userAreaCode, string uniqueUsername)
    {
        return session.CreateQuery(Hql)
            .SetParameter("userAreaCode", userAreaCode)
            .SetParameter("uniqueUsername", uniqueUsername);
    }
}
```
FILE: GetUserForCredentialsAuthentication.hql | HqlQuery
```
from User u
where u.UserAreaCode = :userAreaCode
  and u.IsSystemAccount = false
  and u.DeletedDate is null
  and u.DeactivatedDate is null
  and u.UniqueUsername = :uniqueUsername
```
FILE: GetPageAccessRuleSetDetailsByPageId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdQueries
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
            .SetParameter("pageId", pageId);
    }
}
```
FILE: GetPageAccessRuleSetDetailsByPageId.hql | HqlQuery
```
select distinct p
from Page p
left join fetch p.AccessRules
where p.PageId = :pageId
```
FILE: GetPageDirectoryAccessRuleSetDetailsByPageDirectoryId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessRuleSetDetailsByPageDirectoryIdQueries
{
    private const string Hql = """
        select distinct d
        from PageDirectory d
        left join fetch d.AccessRules
        where d.PageDirectoryId = :pageDirectoryId
        """;

    public static IQuery GetPageDirectoryAccessRuleSetDetailsByPageDirectoryId(ISession session, int pageDirectoryId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("pageDirectoryId", pageDirectoryId);
    }
}
```
FILE: GetPageDirectoryAccessRuleSetDetailsByPageDirectoryId.hql | HqlQuery
```
select distinct d
from PageDirectory d
left join fetch d.AccessRules
where d.PageDirectoryId = :pageDirectoryId
```
FILE: GetInheritedPageAccessRules.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetInheritedPageAccessRulesQueries
{
    private const string Hql = """
        select distinct c
        from PageDirectoryClosure c
        join fetch c.AncestorPageDirectory a
        left join fetch a.AccessRules
        left join fetch a.PageDirectoryPath
        where c.DescendantPageDirectoryId = :pageDirectoryId
          and exists (
            select r.PageDirectoryAccessRuleId
            from PageDirectoryAccessRule r
            where r.PageDirectoryId = c.AncestorPageDirectoryId
          )
        order by c.Distance desc
        """;

    public static IQuery GetInheritedPageAccessRules(ISession session, int pageDirectoryId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("pageDirectoryId", pageDirectoryId);
    }
}
```
FILE: GetInheritedPageAccessRules.hql | HqlQuery
```
select distinct c
from PageDirectoryClosure c
join fetch c.AncestorPageDirectory a
left join fetch a.AccessRules
left join fetch a.PageDirectoryPath
where c.DescendantPageDirectoryId = :pageDirectoryId
  and exists (
    select r.PageDirectoryAccessRuleId
    from PageDirectoryAccessRule r
    where r.PageDirectoryId = c.AncestorPageDirectoryId
  )
order by c.Distance desc
```
FILE: GetInheritedPageDirectoryAccessRules.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetInheritedPageDirectoryAccessRulesQueries
{
    private const string Hql = """
        select distinct c
        from PageDirectoryClosure c
        join fetch c.AncestorPageDirectory a
        left join fetch a.AccessRules
        left join fetch a.PageDirectoryPath
        where c.DescendantPageDirectoryId = :pageDirectoryId
          and c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
          and exists (
            select r.PageDirectoryAccessRuleId
            from PageDirectoryAccessRule r
            where r.PageDirectoryId = c.AncestorPageDirectoryId
          )
        order by c.Distance desc
        """;

    public static IQuery GetInheritedPageDirectoryAccessRules(ISession session, int pageDirectoryId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("pageDirectoryId", pageDirectoryId);
    }
}
```
FILE: GetInheritedPageDirectoryAccessRules.hql | HqlQuery
```
select distinct c
from PageDirectoryClosure c
join fetch c.AncestorPageDirectory a
left join fetch a.AccessRules
left join fetch a.PageDirectoryPath
where c.DescendantPageDirectoryId = :pageDirectoryId
  and c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
  and exists (
    select r.PageDirectoryAccessRuleId
    from PageDirectoryAccessRule r
    where r.PageDirectoryId = c.AncestorPageDirectoryId
  )
order by c.Distance desc
```
FILE: GetRoleByRoleCode.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetRoleByRoleCodeQueries
{
    private const string Hql = """
        from Role r
        where r.RoleCode = :roleCode
        """;

    public static IQuery GetRoleByRoleCode(ISession session, string roleCode)
    {
        return session.CreateQuery(Hql)
            .SetParameter("roleCode", roleCode);
    }
}
```
FILE: GetRoleByRoleCode.hql | HqlQuery
```
from Role r
where r.RoleCode = :roleCode
```
REPORT:
```json
{
  "model": "Claude, a model by Anthropic; the exact version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Scope: every entity of the excerpt that has a DbSet in CofoundryDbContext is mapped (28 classes, one hbm.xml for all). The CofoundryDbContext class, the Map classes and the handler classes have no translation of their own; their mapping content is in the XML, and the handlers contribute 15 query translations. Not translated, because they depend on classes outside the excerpt, need paging, scalar counts, runtime-chosen queries or projections into classes not in the excerpt: GetPageVersionSummariesByPageId (paging), GetPageDetailsById and GetPageVersionById (ordering needs the WorkFlowStatus values), GetPageRouteLookup, GetPageRenderDetailsById and GetPageRenderDetailsByIdRange (publish-status branches chosen at run time), GetPageRenderSummaryById publish-status branch, GetPageSummariesByIdRange, GetPageRegionDetailsByPageVersionId (rewritten query, original text left out), GetPageTemplateDetailsById count, GetPageDirectoryTree and GetPageDirectoryEntityMicroSummaries (projections), GetPageVersionBlockRenderDetails, GetPageVersionBlockEntityMicroSummaries, GetPageVersionEntityMicroSummaries, GetUpdate* command queries, GetUserDetailsById, GetUserMicroSummaryById, GetUserSummaryById (translated), AuthenticateUserCredentials (only its user lookup is translated; the password rehash write is out of scope), ValidateUserAccountVerificationByEmail (email lookup not translated), GetAllPageGroupSummaries and GetAllPageGroupMicroSummaries (projections of obsolete group classes).",
    "Mapped entities that are not query targets are kept so that the mapping covers all tables of the excerpt. Navigations to entities outside the excerpt are left out: Page.CustomEntityDefinition, PageTemplate.CustomEntityDefinition, Permission.EntityDefinition, PageBlockType.CustomEntityVersionPageBlocks. Their columns remain as scalar properties.",
    "Setting and RewriteRule (SettingMap, RewriteRuleMap, MapCofoundryContent) are outside the excerpt and are not mapped.",
    "The schema of every table is written as {{schema}} in the class element; the table of User is quoted with backticks because USER is a reserved word in SQL Server.",
    "Namespace of entities and queries is Cofoundry.Domain.Data, as the namespace of the entity classes in the excerpt.",
    "Table and column names follow the EF conventions of the excerpt: property name as column name, the explicit column names ImageCropAnchorLocationId (ImageAsset.DefaultAnchorLocation) and ParentPageGroupId (PageGroup.ParentGroupId, as corrected in the excerpt) are used.",
    "Audit helper mappings (CreateAuditableMappingHelper, UpdateAuditableMappingHelper) are not in the excerpt; I assume the columns CreateDate, CreatorId, UpdateDate and UpdaterId named after the properties, with the dates in UTC.",
    "Dates marked IsUtc in the maps are mapped with the type UtcDateTime; other DateTime columns are mapped with the default type. The trigger declarations (HasTrigger) are not mapped; NHibernate does not need them for reads, but inserts into tables with enabled triggers may fail under OUTPUT-based identity retrieval, which is outside this translation.",
    "Nullability of properties follows the C# types of the excerpt; reference navigations that are required in EF are declared non-nullable with null! initialisers and mapped with not-null.",
    "Foreign-key scalar properties are mapped read-only (insert false, update false) beside the many-to-one that owns the column, so that the scalar and the reference read the same column without conflict.",
    "Entities with composite keys use composite-id mapped=true; the seven such classes (ImageAssetGroupItem, ImageAssetTag, PageDirectoryClosure, PageGroupItem, PagePublishStatusQuery, PageTag, RolePermission) carry Equals and GetHashCode over their key properties, the only members added beyond the excerpt properties.",
    "PageDirectoryPath is mapped with the assigned id PageDirectoryId and a one-to-one association to PageDirectory on the shared key, as the EF map HasOne/WithOne with HasForeignKey on PageDirectoryPath states.",
    "Collections are typed ICollection and initialised with HashSet, mapped as sets; no bag is used, so several set fetches in one query are allowed by NHibernate.",
    "Attributes ([Obsolete]), interfaces (IUpdateAuditable, IEntityAccessRule and others), NavigationPropertyNotInitializedException and the methods that depend on classes outside the excerpt are not carried over. Kept methods: PageTemplate.IsCustomEntityTemplate, User.IsEnabled, User.CanSignIn, Permission.GetUniqueCode.",
    "Entity classes have no attributes, and their mapped properties are public virtual; the mapping document carries all mapping information.",
    "The WorkFlowStatus, PublishStatusQuery and PageType enum values are not in the excerpt; no query uses them.",
    "Single-row queries: EF FirstOrDefault or SingleOrDefault becomes an unrestricted HQL query. The caller must apply SetMaxResults(1) where EF used FirstOrDefault (GetPageVersionForRenderSummary, GetUserForCredentialsAuthentication) and UniqueResult where EF used SingleOrDefault. The methods return the query with parameters set and do not add these.",
    "Email and username parameters: GetUserMicroSummaryByEmail takes the normalized email and GetUserMicroSummaryByUsername and GetUserForCredentialsAuthentication take the uniquified username, both computed by the caller with the same IUserDataFormatter rules; the parameter names keep the input's names (username is compared with UniqueUsername).",
    "GetRoleByRoleCode compares the code with the database collation, which is case-insensitive on SQL Server; the input's dictionary lookup is case-sensitive. The input documents role codes as case-insensitive, so I accept the difference.",
    "Collection fetches are combined with select distinct, because NHibernate returns one row per fetched child; the rows of the entities are the same as with EF Include.",
    "Rows without a defined order (EF queries without OrderBy) remain unordered, as in the input.",
    "Each query exists both as a C# file holding the HQL text in a constant and as the .hql file with the same text, because the method returns session.CreateQuery(hql) and the HQL text has to be present in the compiled code.",
    "Models named in the form: the model name is given as far as my interface reports it; no tool, source or context was used beyond this message."
  ]
}
```