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

FILE: Permission.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class Permission
{
    public virtual int PermissionId { get; set; }

    public virtual string? EntityDefinitionCode { get; set; }

    public virtual string PermissionCode { get; set; } = string.Empty;

    public virtual ICollection<RolePermission> RolePermissions { get; set; } = new HashSet<RolePermission>();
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

FILE: PagePublishStatusQuery.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PagePublishStatusQuery
{
    public virtual int PageId { get; set; }

    public virtual Page Page { get; set; } = null!;

    public virtual short PublishStatusQueryId { get; set; }

    public virtual int PageVersionId { get; set; }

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
        obj is ImageAssetGroupItem other
        && ImageAssetId == other.ImageAssetId
        && ImageAssetGroupId == other.ImageAssetGroupId;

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

FILE: Cofoundry.Domain.Data.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Cofoundry.Domain.Data">

  <class name="EmailDomain" table="EmailDomain" schema="{{schema}}">
    <id name="EmailDomainId" column="EmailDomainId" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="string" length="255" not-null="true" />
    <property name="NameHash" column="NameHash" type="binary" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <set name="Users" inverse="true">
      <key column="EmailDomainId" />
      <one-to-many class="User" />
    </set>
  </class>

  <class name="User" table="User" schema="{{schema}}">
    <id name="UserId" column="UserId" type="int">
      <generator class="identity" />
    </id>
    <property name="FirstName" column="FirstName" type="string" length="32" />
    <property name="LastName" column="LastName" type="string" length="32" />
    <property name="DisplayName" column="DisplayName" type="string" length="150" />
    <property name="Email" column="Email" type="string" length="150" />
    <property name="UniqueEmail" column="UniqueEmail" type="string" length="150" />
    <property name="Username" column="Username" type="string" length="150" not-null="true" />
    <property name="UniqueUsername" column="UniqueUsername" type="string" length="150" not-null="true" />
    <property name="EmailDomainId" column="EmailDomainId" type="int" insert="false" update="false" />
    <many-to-one name="EmailDomain" column="EmailDomainId" class="EmailDomain" />
    <property name="Password" column="Password" type="string" />
    <property name="PasswordHashVersion" column="PasswordHashVersion" type="int" />
    <property name="SecurityStamp" column="SecurityStamp" type="string" not-null="true" />
    <property name="DeletedDate" column="DeletedDate" type="UtcDateTime" />
    <property name="DeactivatedDate" column="DeactivatedDate" type="UtcDateTime" />
    <property name="LastPasswordChangeDate" column="LastPasswordChangeDate" type="UtcDateTime" not-null="true" />
    <property name="LastSignInDate" column="LastSignInDate" type="UtcDateTime" />
    <property name="PreviousSignInDate" column="PreviousSignInDate" type="UtcDateTime" />
    <property name="RequirePasswordChange" column="RequirePasswordChange" type="boolean" not-null="true" />
    <property name="RoleId" column="RoleId" type="int" insert="false" update="false" not-null="true" />
    <many-to-one name="Role" column="RoleId" class="Role" not-null="true" />
    <property name="UserAreaCode" column="UserAreaCode" type="AnsiStringFixedLength" length="3" insert="false" update="false" not-null="true" />
    <many-to-one name="UserArea" column="UserAreaCode" class="UserArea" not-null="true" />
    <property name="IsSystemAccount" column="IsSystemAccount" type="boolean" not-null="true" />
    <property name="AccountVerifiedDate" column="AccountVerifiedDate" type="DateTime" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="int" insert="false" update="false" />
    <many-to-one name="Creator" column="CreatorId" class="User" />
  </class>

  <class name="Role" table="Role" schema="{{schema}}">
    <id name="RoleId" column="RoleId" type="int">
      <generator class="identity" />
    </id>
    <property name="Title" column="Title" type="string" length="50" not-null="true" />
    <property name="RoleCode" column="RoleCode" type="AnsiStringFixedLength" length="3" />
    <property name="UserAreaCode" column="UserAreaCode" type="AnsiStringFixedLength" length="3" insert="false" update="false" not-null="true" />
    <many-to-one name="UserArea" column="UserAreaCode" class="UserArea" not-null="true" />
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

  <class name="UserArea" table="UserArea" schema="{{schema}}">
    <id name="UserAreaCode" column="UserAreaCode" type="AnsiStringFixedLength" length="3">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="string" length="20" not-null="true" />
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

  <class name="Permission" table="Permission" schema="{{schema}}">
    <id name="PermissionId" column="PermissionId" type="int">
      <generator class="identity" />
    </id>
    <property name="EntityDefinitionCode" column="EntityDefinitionCode" type="AnsiStringFixedLength" length="6" />
    <property name="PermissionCode" column="PermissionCode" type="AnsiStringFixedLength" length="6" not-null="true" />
    <set name="RolePermissions" inverse="true">
      <key column="PermissionId" />
      <one-to-many class="RolePermission" />
    </set>
  </class>

  <class name="RolePermission" table="RolePermission" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="RoleId" column="RoleId" type="int" />
      <key-property name="PermissionId" column="PermissionId" type="int" />
    </composite-id>
    <many-to-one name="Role" column="RoleId" class="Role" insert="false" update="false" not-null="true" />
    <many-to-one name="Permission" column="PermissionId" class="Permission" insert="false" update="false" not-null="true" />
  </class>

  <class name="Tag" table="Tag" schema="{{schema}}">
    <id name="TagId" column="TagId" type="int">
      <generator class="identity" />
    </id>
    <property name="TagText" column="TagText" type="string" length="32" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
  </class>

  <class name="Locale" table="Locale" schema="{{schema}}">
    <id name="LocaleId" column="LocaleId" type="int">
      <generator class="identity" />
    </id>
    <property name="ParentLocaleId" column="ParentLocaleId" type="int" insert="false" update="false" />
    <many-to-one name="ParentLocale" column="ParentLocaleId" class="Locale" />
    <property name="IETFLanguageTag" column="IETFLanguageTag" type="string" length="16" not-null="true" />
    <property name="LocaleName" column="LocaleName" type="string" length="64" not-null="true" />
    <property name="IsActive" column="IsActive" type="boolean" not-null="true" />
    <set name="ChildLocales" inverse="true">
      <key column="ParentLocaleId" />
      <one-to-many class="Locale" />
    </set>
  </class>

  <class name="PageDirectory" table="PageDirectory" schema="{{schema}}">
    <id name="PageDirectoryId" column="PageDirectoryId" type="int">
      <generator class="identity" />
    </id>
    <property name="ParentPageDirectoryId" column="ParentPageDirectoryId" type="int" insert="false" update="false" />
    <many-to-one name="ParentPageDirectory" column="ParentPageDirectoryId" class="PageDirectory" />
    <property name="Name" column="Name" type="string" length="200" />
    <property name="UrlPath" column="UrlPath" type="string" length="200" not-null="true" />
    <property name="AccessRuleViolationActionId" column="AccessRuleViolationActionId" type="int" not-null="true" />
    <property name="UserAreaCodeForSignInRedirect" column="UserAreaCodeForSignInRedirect" type="string" insert="false" update="false" />
    <many-to-one name="UserAreaForSignInRedirect" column="UserAreaCodeForSignInRedirect" class="UserArea" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="int" insert="false" update="false" />
    <many-to-one name="Creator" column="CreatorId" class="User" not-null="true" />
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
    <one-to-one name="PageDirectoryPath" class="PageDirectoryPath" />
  </class>

  <class name="PageDirectoryPath" table="PageDirectoryPath" schema="{{schema}}">
    <id name="PageDirectoryId" column="PageDirectoryId" type="int">
      <generator class="assigned" />
    </id>
    <one-to-one name="PageDirectory" class="PageDirectory" constrained="true" />
    <property name="Depth" column="Depth" type="int" not-null="true" />
    <property name="FullUrlPath" column="FullUrlPath" type="string" not-null="true" />
  </class>

  <class name="PageDirectoryAccessRule" table="PageDirectoryAccessRule" schema="{{schema}}">
    <id name="PageDirectoryAccessRuleId" column="PageDirectoryAccessRuleId" type="int">
      <generator class="identity" />
    </id>
    <property name="PageDirectoryId" column="PageDirectoryId" type="int" insert="false" update="false" not-null="true" />
    <many-to-one name="PageDirectory" column="PageDirectoryId" class="PageDirectory" not-null="true" />
    <property name="UserAreaCode" column="UserAreaCode" type="AnsiStringFixedLength" length="3" insert="false" update="false" not-null="true" />
    <many-to-one name="UserArea" column="UserAreaCode" class="UserArea" not-null="true" />
    <property name="RoleId" column="RoleId" type="int" insert="false" update="false" />
    <many-to-one name="Role" column="RoleId" class="Role" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="int" insert="false" update="false" />
    <many-to-one name="Creator" column="CreatorId" class="User" not-null="true" />
  </class>

  <class name="PageDirectoryClosure" table="PageDirectoryClosure" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="AncestorPageDirectoryId" column="AncestorPageDirectoryId" type="int" />
      <key-property name="DescendantPageDirectoryId" column="DescendantPageDirectoryId" type="int" />
    </composite-id>
    <many-to-one name="AncestorPageDirectory" column="AncestorPageDirectoryId" class="PageDirectory" insert="false" update="false" not-null="true" />
    <many-to-one name="DescendantPageDirectory" column="DescendantPageDirectoryId" class="PageDirectory" insert="false" update="false" not-null="true" />
    <property name="Distance" column="Distance" type="int" not-null="true" />
  </class>

  <class name="PageDirectoryLocale" table="PageDirectoryLocale" schema="{{schema}}">
    <id name="PageDirectoryLocaleId" column="PageDirectoryLocaleId" type="int">
      <generator class="identity" />
    </id>
    <property name="PageDirectoryId" column="PageDirectoryId" type="int" insert="false" update="false" not-null="true" />
    <many-to-one name="PageDirectory" column="PageDirectoryId" class="PageDirectory" not-null="true" />
    <property name="LocaleId" column="LocaleId" type="int" insert="false" update="false" not-null="true" />
    <many-to-one name="Locale" column="LocaleId" class="Locale" not-null="true" />
    <property name="UrlPath" column="UrlPath" type="string" length="64" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="int" insert="false" update="false" />
    <many-to-one name="Creator" column="CreatorId" class="User" not-null="true" />
  </class>

  <class name="PageAccessRule" table="PageAccessRule" schema="{{schema}}">
    <id name="PageAccessRuleId" column="PageAccessRuleId" type="int">
      <generator class="identity" />
    </id>
    <property name="PageId" column="PageId" type="int" insert="false" update="false" not-null="true" />
    <many-to-one name="Page" column="PageId" class="Page" not-null="true" />
    <property name="UserAreaCode" column="UserAreaCode" type="AnsiStringFixedLength" length="3" insert="false" update="false" not-null="true" />
    <many-to-one name="UserArea" column="UserAreaCode" class="UserArea" not-null="true" />
    <property name="RoleId" column="RoleId" type="int" insert="false" update="false" />
    <many-to-one name="Role" column="RoleId" class="Role" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="int" insert="false" update="false" />
    <many-to-one name="Creator" column="CreatorId" class="User" not-null="true" />
  </class>

  <class name="Page" table="Page" schema="{{schema}}">
    <id name="PageId" column="PageId" type="int">
      <generator class="identity" />
    </id>
    <property name="PageDirectoryId" column="PageDirectoryId" type="int" insert="false" update="false" not-null="true" />
    <many-to-one name="PageDirectory" column="PageDirectoryId" class="PageDirectory" not-null="true" />
    <property name="LocaleId" column="LocaleId" type="int" insert="false" update="false" />
    <many-to-one name="Locale" column="LocaleId" class="Locale" />
    <property name="UrlPath" column="UrlPath" type="string" length="200" not-null="true" />
    <property name="PageTypeId" column="PageTypeId" type="int" not-null="true" />
    <property name="CustomEntityDefinitionCode" column="CustomEntityDefinitionCode" type="AnsiString" length="6" />
    <property name="PublishStatusCode" column="PublishStatusCode" type="AnsiString" length="1" not-null="true" />
    <property name="PublishDate" column="PublishDate" type="UtcDateTime" />
    <property name="LastPublishDate" column="LastPublishDate" type="UtcDateTime" />
    <property name="AccessRuleViolationActionId" column="AccessRuleViolationActionId" type="int" not-null="true" />
    <property name="UserAreaCodeForSignInRedirect" column="UserAreaCodeForSignInRedirect" type="string" insert="false" update="false" />
    <many-to-one name="UserAreaForSignInRedirect" column="UserAreaCodeForSignInRedirect" class="UserArea" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="int" insert="false" update="false" />
    <many-to-one name="Creator" column="CreatorId" class="User" not-null="true" />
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

  <class name="PageGroup" table="PageGroup" schema="{{schema}}">
    <id name="PageGroupId" column="PageGroupId" type="int">
      <generator class="identity" />
    </id>
    <property name="GroupName" column="GroupName" type="string" length="64" not-null="true" />
    <property name="ParentGroupId" column="ParentPageGroupId" type="int" insert="false" update="false" />
    <many-to-one name="ParentPageGroup" column="ParentPageGroupId" class="PageGroup" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="int" insert="false" update="false" />
    <many-to-one name="Creator" column="CreatorId" class="User" not-null="true" />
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
    <composite-id mapped="true">
      <key-property name="PageId" column="PageId" type="int" />
      <key-property name="PageGroupId" column="PageGroupId" type="int" />
    </composite-id>
    <many-to-one name="Page" column="PageId" class="Page" insert="false" update="false" not-null="true" />
    <many-to-one name="PageGroup" column="PageGroupId" class="PageGroup" insert="false" update="false" not-null="true" />
    <property name="Ordering" column="Ordering" type="int" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="int" insert="false" update="false" />
    <many-to-one name="Creator" column="CreatorId" class="User" not-null="true" />
  </class>

  <class name="PageBlockType" table="PageBlockType" schema="{{schema}}">
    <id name="PageBlockTypeId" column="PageBlockTypeId" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="string" length="50" not-null="true" />
    <property name="Description" column="Description" type="string" />
    <property name="FileName" column="FileName" type="string" length="50" not-null="true" />
    <property name="IsArchived" column="IsArchived" type="boolean" not-null="true" />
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

  <class name="PageBlockTypeTemplate" table="PageBlockTypeTemplate" schema="{{schema}}">
    <id name="PageBlockTypeTemplateId" column="PageBlockTypeTemplateId" type="int">
      <generator class="identity" />
    </id>
    <property name="PageBlockTypeId" column="PageBlockTypeId" type="int" insert="false" update="false" not-null="true" />
    <many-to-one name="PageBlockType" column="PageBlockTypeId" class="PageBlockType" not-null="true" />
    <property name="Name" column="Name" type="string" length="50" not-null="true" />
    <property name="Description" column="Description" type="string" />
    <property name="FileName" column="FileName" type="string" length="50" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
  </class>

  <class name="PageVersionBlock" table="PageVersionBlock" schema="{{schema}}">
    <id name="PageVersionBlockId" column="PageVersionBlockId" type="int">
      <generator class="identity" />
    </id>
    <property name="PageVersionId" column="PageVersionId" type="int" insert="false" update="false" not-null="true" />
    <many-to-one name="PageVersion" column="PageVersionId" class="PageVersion" not-null="true" />
    <property name="PageTemplateRegionId" column="PageTemplateRegionId" type="int" insert="false" update="false" not-null="true" />
    <many-to-one name="PageTemplateRegion" column="PageTemplateRegionId" class="PageTemplateRegion" not-null="true" />
    <property name="PageBlockTypeId" column="PageBlockTypeId" type="int" insert="false" update="false" not-null="true" />
    <many-to-one name="PageBlockType" column="PageBlockTypeId" class="PageBlockType" not-null="true" />
    <property name="SerializedData" column="SerializedData" type="string" not-null="true" />
    <property name="Ordering" column="Ordering" type="int" not-null="true" />
    <property name="PageBlockTypeTemplateId" column="PageBlockTypeTemplateId" type="int" insert="false" update="false" />
    <many-to-one name="PageBlockTypeTemplate" column="PageBlockTypeTemplateId" class="PageBlockTypeTemplate" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="int" insert="false" update="false" />
    <many-to-one name="Creator" column="CreatorId" class="User" not-null="true" />
    <property name="UpdateDate" column="UpdateDate" type="DateTime" not-null="true" />
  </class>

  <class name="PageVersion" table="PageVersion" schema="{{schema}}">
    <id name="PageVersionId" column="PageVersionId" type="int">
      <generator class="identity" />
    </id>
    <property name="PageId" column="PageId" type="int" insert="false" update="false" not-null="true" />
    <many-to-one name="Page" column="PageId" class="Page" not-null="true" />
    <property name="PageTemplateId" column="PageTemplateId" type="int" insert="false" update="false" not-null="true" />
    <many-to-one name="PageTemplate" column="PageTemplateId" class="PageTemplate" not-null="true" />
    <property name="DisplayVersion" column="DisplayVersion" type="int" not-null="true" />
    <property name="Title" column="Title" type="string" length="300" not-null="true" />
    <property name="MetaDescription" column="MetaDescription" type="string" length="300" not-null="true" />
    <property name="WorkFlowStatusId" column="WorkFlowStatusId" type="int" not-null="true" />
    <property name="ExcludeFromSitemap" column="ExcludeFromSitemap" type="boolean" not-null="true" />
    <property name="OpenGraphTitle" column="OpenGraphTitle" type="string" length="300" />
    <property name="OpenGraphDescription" column="OpenGraphDescription" type="string" />
    <property name="OpenGraphImageId" column="OpenGraphImageId" type="int" insert="false" update="false" />
    <many-to-one name="OpenGraphImageAsset" column="OpenGraphImageId" class="ImageAsset" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="int" insert="false" update="false" />
    <many-to-one name="Creator" column="CreatorId" class="User" not-null="true" />
    <set name="PagePublishStatusQueries" inverse="true">
      <key column="PageVersionId" />
      <one-to-many class="PagePublishStatusQuery" />
    </set>
    <set name="PageVersionBlocks" inverse="true">
      <key column="PageVersionId" />
      <one-to-many class="PageVersionBlock" />
    </set>
  </class>

  <class name="PagePublishStatusQuery" table="PagePublishStatusQuery" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="PageId" column="PageId" type="int" />
      <key-property name="PublishStatusQueryId" column="PublishStatusQueryId" type="short" />
    </composite-id>
    <many-to-one name="Page" column="PageId" class="Page" insert="false" update="false" not-null="true" />
    <property name="PageVersionId" column="PageVersionId" type="int" insert="false" update="false" not-null="true" />
    <many-to-one name="PageVersion" column="PageVersionId" class="PageVersion" not-null="true" />
  </class>

  <class name="PageTag" table="PageTag" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="PageId" column="PageId" type="int" />
      <key-property name="TagId" column="TagId" type="int" />
    </composite-id>
    <many-to-one name="Page" column="PageId" class="Page" insert="false" update="false" not-null="true" />
    <many-to-one name="Tag" column="TagId" class="Tag" insert="false" update="false" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="int" insert="false" update="false" />
    <many-to-one name="Creator" column="CreatorId" class="User" not-null="true" />
  </class>

  <class name="PageTemplate" table="PageTemplate" schema="{{schema}}">
    <id name="PageTemplateId" column="PageTemplateId" type="int">
      <generator class="identity" />
    </id>
    <property name="PageTypeId" column="PageTypeId" type="int" not-null="true" />
    <property name="FileName" column="FileName" type="string" length="100" not-null="true" />
    <property name="FullPath" column="FullPath" type="string" length="400" not-null="true" />
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
    <property name="Description" column="Description" type="string" />
    <property name="CustomEntityDefinitionCode" column="CustomEntityDefinitionCode" type="string" length="6" />
    <property name="CustomEntityModelType" column="CustomEntityModelType" type="string" length="400" />
    <property name="IsArchived" column="IsArchived" type="boolean" not-null="true" />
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

  <class name="PageTemplateRegion" table="PageTemplateRegion" schema="{{schema}}">
    <id name="PageTemplateRegionId" column="PageTemplateRegionId" type="int">
      <generator class="identity" />
    </id>
    <property name="PageTemplateId" column="PageTemplateId" type="int" insert="false" update="false" not-null="true" />
    <many-to-one name="PageTemplate" column="PageTemplateId" class="PageTemplate" not-null="true" />
    <property name="Name" column="Name" type="string" length="50" not-null="true" />
    <property name="IsCustomEntityRegion" column="IsCustomEntityRegion" type="boolean" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="UpdateDate" column="UpdateDate" type="UtcDateTime" not-null="true" />
    <set name="PageVersionBlocks" inverse="true">
      <key column="PageTemplateRegionId" />
      <one-to-many class="PageVersionBlock" />
    </set>
  </class>

  <class name="ImageAsset" table="ImageAsset" schema="{{schema}}">
    <id name="ImageAssetId" column="ImageAssetId" type="int">
      <generator class="identity" />
    </id>
    <property name="FileName" column="FileName" type="string" length="130" not-null="true" />
    <property name="FileNameOnDisk" column="FileNameOnDisk" type="string" length="50" not-null="true" />
    <property name="FileExtension" column="FileExtension" type="string" length="30" not-null="true" />
    <property name="VerificationToken" column="VerificationToken" type="AnsiStringFixedLength" length="6" not-null="true" />
    <property name="WidthInPixels" column="WidthInPixels" type="int" not-null="true" />
    <property name="HeightInPixels" column="HeightInPixels" type="int" not-null="true" />
    <property name="DefaultAnchorLocation" column="ImageCropAnchorLocationId" type="int" />
    <property name="Title" column="Title" type="string" length="130" not-null="true" />
    <property name="FileSizeInBytes" column="FileSizeInBytes" type="long" not-null="true" />
    <property name="FileUpdateDate" column="FileUpdateDate" type="UtcDateTime" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="int" insert="false" update="false" not-null="true" />
    <many-to-one name="Creator" column="CreatorId" class="User" not-null="true" />
    <property name="UpdateDate" column="UpdateDate" type="UtcDateTime" not-null="true" />
    <property name="UpdaterId" column="UpdaterId" type="int" insert="false" update="false" not-null="true" />
    <many-to-one name="Updater" column="UpdaterId" class="User" not-null="true" />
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
    <id name="ImageAssetGroupId" column="ImageAssetGroupId" type="int">
      <generator class="identity" />
    </id>
    <property name="GroupName" column="GroupName" type="string" length="64" not-null="true" />
    <property name="ParentImageAssetGroupId" column="ParentImageAssetGroupId" type="int" insert="false" update="false" />
    <many-to-one name="ParentImageAssetGroup" column="ParentImageAssetGroupId" class="ImageAssetGroup" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="int" insert="false" update="false" />
    <many-to-one name="Creator" column="CreatorId" class="User" not-null="true" />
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
    <composite-id mapped="true">
      <key-property name="ImageAssetId" column="ImageAssetId" type="int" />
      <key-property name="ImageAssetGroupId" column="ImageAssetGroupId" type="int" />
    </composite-id>
    <many-to-one name="ImageAsset" column="ImageAssetId" class="ImageAsset" insert="false" update="false" not-null="true" />
    <many-to-one name="ImageAssetGroup" column="ImageAssetGroupId" class="ImageAssetGroup" insert="false" update="false" not-null="true" />
    <property name="Ordering" column="Ordering" type="int" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="int" insert="false" update="false" />
    <many-to-one name="Creator" column="CreatorId" class="User" not-null="true" />
  </class>

  <class name="ImageAssetTag" table="ImageAssetTag" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="ImageAssetId" column="ImageAssetId" type="int" />
      <key-property name="TagId" column="TagId" type="int" />
    </composite-id>
    <many-to-one name="ImageAsset" column="ImageAssetId" class="ImageAsset" insert="false" update="false" not-null="true" />
    <many-to-one name="Tag" column="TagId" class="Tag" insert="false" update="false" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="int" insert="false" update="false" />
    <many-to-one name="Creator" column="CreatorId" class="User" not-null="true" />
  </class>

</hibernate-mapping>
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
            .FetchMany(t => t.PageBlockTemplates)
            .Where(t => !t.IsArchived)
            .OrderBy(t => t.Name)
            .Distinct();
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
            .OrderBy(p => p.FileName);
    }
}
```

FILE: GetUserByUniqueUsername.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetUserByUniqueUsernameQuery
{
    public static IQueryable<User> GetUserByUniqueUsername(ISession session, string userAreaCode, string uniqueUsername)
    {
        return session.Query<User>()
            .Where(u => u.UserAreaCode == userAreaCode)
            .Where(u => !u.IsSystemAccount && u.DeletedDate == null && u.DeactivatedDate == null)
            .Where(u => u.UniqueUsername == uniqueUsername);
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
    public static IQueryable<User> GetUserMicroSummaryByEmail(ISession session, string userAreaCode, string email)
    {
        return session.Query<User>()
            .Where(u => u.UserAreaCode == userAreaCode)
            .Where(u => u.Email == email);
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
    public static IQueryable<User> GetUserMicroSummaryByUsername(ISession session, string userAreaCode, string uniqueUsername)
    {
        return session.Query<User>()
            .Where(u => u.UserAreaCode == userAreaCode)
            .Where(u => u.UniqueUsername == uniqueUsername);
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
            .Fetch(u => u.Creator)
            .Fetch(u => u.Role)
            .Where(u => u.UserId == userId);
    }
}
```

FILE: GetCanSignInUserById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetCanSignInUserByIdQuery
{
    public static IQueryable<User> GetCanSignInUserById(ISession session, int userId)
    {
        return session.Query<User>()
            .Where(u => !u.IsSystemAccount && u.DeletedDate == null && u.DeactivatedDate == null)
            .Where(u => u.UserId == userId);
    }
}
```

FILE: GetAllPagesWithAccessRules.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetAllPagesWithAccessRulesQuery
{
    public static IQueryable<Page> GetAllPagesWithAccessRules(ISession session)
    {
        return session.Query<Page>()
            .FetchMany(p => p.AccessRules)
            .Distinct();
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
            .FetchMany(p => p.AccessRules)
            .Where(p => p.PageId == pageId)
            .Distinct();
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
            .FetchMany(d => d.AccessRules)
            .Where(d => d.PageDirectoryId == pageDirectoryId)
            .Distinct();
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
        return session.Query<PageDirectory>()
            .FetchMany(d => d.AccessRules)
            .FetchMany(d => d.PageDirectoryLocales)
            .Distinct();
    }
}
```

FILE: GetPageVersionByPageIdAndPageVersionId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionByPageIdAndPageVersionIdQuery
{
    public static IQueryable<PageVersion> GetPageVersionByPageIdAndPageVersionId(ISession session, int pageId, int pageVersionId)
    {
        return session.Query<PageVersion>()
            .Where(v => !v.PageTemplate.IsArchived)
            .Where(v => v.PageId == pageId)
            .Where(v => v.PageVersionId == pageVersionId);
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

FILE: GetPageWithTagsById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageWithTagsByIdQuery
{
    public static IQueryable<Page> GetPageWithTagsById(ISession session, int pageId)
    {
        return session.Query<Page>()
            .FetchMany(p => p.PageTags)
            .ThenFetch(t => t.Tag)
            .Where(p => p.PageId == pageId)
            .Distinct();
    }
}
```

FILE: GetPageDirectoryInheritedAccessRules.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryInheritedAccessRulesQuery
{
    public static IQuery GetPageDirectoryInheritedAccessRules(ISession session, int pageDirectoryId)
    {
        return session.CreateQuery("""
            select distinct c
            from PageDirectoryClosure c
                join fetch c.AncestorPageDirectory a
                left join fetch a.AccessRules
                join fetch a.PageDirectoryPath
            where c.DescendantPageDirectoryId = :pageDirectoryId
                and c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
                and exists (
                    select r.PageDirectoryAccessRuleId
                    from PageDirectoryAccessRule r
                    where r.PageDirectory.PageDirectoryId = c.AncestorPageDirectoryId)
            order by c.Distance desc
            """)
            .SetParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: GetPageDirectoryInheritedAccessRules.hql | HqlQuery
```hql
select distinct c
from PageDirectoryClosure c
    join fetch c.AncestorPageDirectory a
    left join fetch a.AccessRules
    join fetch a.PageDirectoryPath
where c.DescendantPageDirectoryId = :pageDirectoryId
    and c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
    and exists (
        select r.PageDirectoryAccessRuleId
        from PageDirectoryAccessRule r
        where r.PageDirectory.PageDirectoryId = c.AncestorPageDirectoryId)
order by c.Distance desc
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not reported to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace kept as Cofoundry.Domain.Data, the namespace of the input entity classes. Entity classes carry no attributes, no interfaces and no domain methods; the [Obsolete] markers and the IUpdateAuditable, ICreateAuditable, IEntityTag and similar interfaces of the input were dropped because their types are outside the excerpt.",
    "The DbContext (CofoundryDbContext) has no translation of its own: NHibernate has no DbContext, the session factory and configuration are out of scope, and each DbSet is represented by its entity class and mapping. The initializer, OnConfiguring and the DbSets of entities outside the excerpt are not carried over.",
    "The Map classes are translated into the single mapping document Cofoundry.Domain.Data.hbm.xml. The helper mappings CreateAuditableMappingHelper and UpdateAuditableMappingHelper are not in the input; assumed: CreateAuditable maps CreateDate (UTC), CreatorId and Creator to User; UpdateAuditable maps UpdateDate (UTC), UpdaterId and Updater to User.",
    "Navigations that lead to entities outside the excerpt were left out with their columns kept as scalar properties: Page.CustomEntityDefinition, PageTemplate.CustomEntityDefinition, Permission.EntityDefinition, PageBlockType.CustomEntityVersionPageBlocks. The collections of excluded entities were left out.",
    "PageGroupMap: the ParentGroupId column is mapped to ParentPageGroupId as the excerpt corrected it, both for the many-to-one and for the child collection of PageGroup.",
    "Trigger declarations (HasTrigger) are not translated: NHibernate does not manage triggers, and the database keeps them as they are. Assumed that inserts with SCOPE_IDENTITY, which NHibernate uses for identity, run without conflict with the triggers.",
    "Column types: IsUtc maps to the type UtcDateTime; other date properties to DateTime; IsCharType(n) maps to AnsiStringFixedLength with length n; IsUnicode(false) maps to AnsiString; IsNVarCharMaxType and unconfigured strings map to string without a length. No sql-type or DDL is declared, since the tables already exist.",
    "Foreign key columns: each foreign key is mapped by a many-to-one that writes the column, and its scalar foreign key property (for example EmailDomainId, CreatorId, RoleId) is mapped read-only with insert and update set to false. For composite keys the key properties write the columns and the many-to-one navigations are read-only.",
    "Composite primary keys use composite-id with mapped set to true, so the entity class is its own identifier; the seven composite-key entities (PageDirectoryClosure, PageGroupItem, PagePublishStatusQuery, PageTag, RolePermission, ImageAssetGroupItem, ImageAssetTag) override Equals and GetHashCode for this reason.",
    "Collections are declared as ICollection with HashSet and mapped as set with inverse set to true, so that several fetched collections in one query do not raise MultipleBagFetchException.",
    "PageDirectoryPath shares its key with PageDirectory: its id is assigned, and the one-to-one mappings are constrained from the PageDirectoryPath side. The one-to-one is taken as the shared primary key.",
    "Entity properties that are not nullable in C# but whose navigation is loaded later are initialized with null! to satisfy nullable reference types; PageVersion.MetaDescription keeps its C# type string? although the mapping declares it not-null, as the input map does through IsRequired.",
    "Query files: only queries that touch the database through the DbContext and return entities were translated; the query methods are written with NHibernate's LINQ provider (CSharpLinqQuery) except GetPageDirectoryInheritedAccessRules, which is written in HQL (CSharpQuery with the HqlQuery file). The HQL text is repeated as a literal in the C# method, since the caller compiles the file alone.",
    "Method names and class names of the queries are chosen by this translation, because the input names no queries. The method names are taken from the handler or the query it belongs to; the parameter names follow the handler's values, for example userAreaCode, uniqueUsername, userId, pageId, pageVersionId and pageDirectoryId.",
    "GetUserMicroSummaryByUsername and GetUserByUniqueUsername take the unique username: the input formats the username in C# before the query (UniquifyUsername), so the caller must pass the uniquified value under the parameter name uniqueUsername.",
    "Fetch joins: EF Include translates to NHibernate Fetch (many-to-one) or FetchMany (collections); a Distinct is added after FetchMany to remove the duplicate roots that the fetch join produces, which EF's Include does not return.",
    "Ordering: EF's OrderByLatest and OrderByDefault extensions are not in the excerpt, so the translated ordering of PageVersion (draft first, then latest) is not reproduced; the queries use the orderings that the handlers state directly.",
    "Not translated because they need parts outside the excerpt or values the input does not state: GetPageDetailsById, GetPageRenderDetailsById, GetPageRenderDetailsByIdRange, GetPageRenderSummaryById (publish-status branch), GetPageRouteLookup, GetPageSummariesByIdRange and GetPageVersionSummariesByPageId (their draft and latest ordering and their WorkFlowStatus and PublishStatusQuery constants have no values in the input), GetPageDirectoryTree, GetPageVersionEntityMicroSummariesByIdRange, GetPageVersionBlockEntityMicroSummariesByIdRange, GetPageVersionBlockRenderDetailsById, GetPageRegionDetailsByPageVersionId and GetPageTemplateDetailsById (scalar COUNT, the CountAsync), GetAllPageGroupMicroSummaries and GetAllPageGroupSummaries (projections to domain types outside the excerpt, page groups are obsolete), GetRoleDetailsByRoleCode and GetUpdatePageDraftVersionCommandById (WorkFlowStatus constant), the AuthenticateUserCredentials handler (its write path RehashPasswordIfNeededAsync and the log commands are writes outside the query translation), ValidateUserAccountVerificationByEmail, GetUserSummaryById and GetUserDetailsById projections to domain classes (only the entity query of GetUserDetailsById was translated).",
    "The AsNoTracking calls of the handlers are not translated: NHibernate tracks entities in the session; the caller may use a read-only session or a stateless session where the read-only behaviour matters.",
    "Entity classes of the input whose names clash with NHibernate's mapping names (User, Role, Tag, Locale, Page, Permission) keep their names; NHibernate resolves them through the mapping namespace attribute, so no assembly attribute is written.",
    "Schema: every table is written in schema {{schema}} in the class mapping attribute, as required; no SQL text of the input exists to translate, so no SqlQuery file was written.",
    "The domain methods of the entities (IsEnabled, CanSignIn, IsCustomEntityTemplate, GetUniqueCode, GetRequiredUniqueCode, IsAnonymousRole, IsSuperAdminRole) and the private helper classes were left out, because they are not mapped properties and depend on types outside the excerpt.",
    "No attributes, interfaces or extra types were added to the entity files except the Equals and GetHashCode overrides required by the composite identifiers."
  ]
}
```