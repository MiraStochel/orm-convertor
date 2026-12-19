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
}
```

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
    public virtual string? Description { get; set; }
    public virtual DateTime CreateDate { get; set; }
    public virtual string FullPath { get; set; } = string.Empty;
    public virtual string Name { get; set; } = string.Empty;
    public virtual string? CustomEntityDefinitionCode { get; set; }
    public virtual string? CustomEntityModelType { get; set; }
    public virtual bool IsArchived { get; set; }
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
    public virtual DateTime CreateDate { get; set; }
    public virtual int CreatorId { get; set; }
    public virtual User Creator { get; set; } = null!;
    public virtual bool ExcludeFromSitemap { get; set; }
    public virtual string? OpenGraphTitle { get; set; }
    public virtual string? OpenGraphDescription { get; set; }
    public virtual int? OpenGraphImageId { get; set; }
    public virtual ImageAsset? OpenGraphImageAsset { get; set; }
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

FILE: Cofoundry.Domain.Data.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Cofoundry.Domain.Data">

  <class name="UserArea" table="UserArea" schema="{{schema}}">
    <id name="UserAreaCode" type="AnsiStringFixedLength" length="3"><generator class="assigned" /></id>
    <property name="Name" />
    <set name="Users" inverse="true"><key column="UserAreaCode" /><one-to-many class="User" /></set>
    <set name="PageAccessRules" inverse="true"><key column="UserAreaCode" /><one-to-many class="PageAccessRule" /></set>
    <set name="PageDirectoryAccessRules" inverse="true"><key column="UserAreaCode" /><one-to-many class="PageDirectoryAccessRule" /></set>
  </class>

  <class name="Role" table="Role" schema="{{schema}}">
    <id name="RoleId"><generator class="identity" /></id>
    <property name="Title" />
    <property name="RoleCode" type="AnsiStringFixedLength" length="3" />
    <property name="UserAreaCode" type="AnsiStringFixedLength" length="3" insert="false" update="false" />
    <many-to-one name="UserArea" class="UserArea" column="UserAreaCode" />
    <set name="RolePermissions" inverse="true"><key column="RoleId" /><one-to-many class="RolePermission" /></set>
    <set name="PageAccessRules" inverse="true"><key column="RoleId" /><one-to-many class="PageAccessRule" /></set>
    <set name="PageDirectoryAccessRules" inverse="true"><key column="RoleId" /><one-to-many class="PageDirectoryAccessRule" /></set>
  </class>

  <class name="Permission" table="Permission" schema="{{schema}}">
    <id name="PermissionId"><generator class="identity" /></id>
    <property name="EntityDefinitionCode" type="AnsiStringFixedLength" length="6" />
    <property name="PermissionCode" type="AnsiStringFixedLength" length="6" />
    <set name="RolePermissions" inverse="true"><key column="PermissionId" /><one-to-many class="RolePermission" /></set>
  </class>

  <class name="RolePermission" table="RolePermission" schema="{{schema}}">
    <composite-id>
      <key-property name="RoleId" />
      <key-property name="PermissionId" />
    </composite-id>
    <many-to-one name="Role" class="Role" column="RoleId" insert="false" update="false" />
    <many-to-one name="Permission" class="Permission" column="PermissionId" insert="false" update="false" />
  </class>

  <class name="EmailDomain" table="EmailDomain" schema="{{schema}}">
    <id name="EmailDomainId"><generator class="identity" /></id>
    <property name="Name" />
    <property name="NameHash" />
    <property name="CreateDate" />
    <set name="Users" inverse="true"><key column="EmailDomainId" /><one-to-many class="User" /></set>
  </class>

  <class name="Locale" table="Locale" schema="{{schema}}">
    <id name="LocaleId"><generator class="identity" /></id>
    <property name="ParentLocaleId" insert="false" update="false" />
    <many-to-one name="ParentLocale" class="Locale" column="ParentLocaleId" />
    <property name="IETFLanguageTag" />
    <property name="LocaleName" />
    <property name="IsActive" />
    <set name="ChildLocales" inverse="true"><key column="ParentLocaleId" /><one-to-many class="Locale" /></set>
  </class>

  <class name="Tag" table="Tag" schema="{{schema}}">
    <id name="TagId"><generator class="identity" /></id>
    <property name="TagText" />
    <property name="CreateDate" />
  </class>

  <class name="ImageAsset" table="ImageAsset" schema="{{schema}}">
    <id name="ImageAssetId"><generator class="identity" /></id>
    <property name="FileName" />
    <property name="FileNameOnDisk" type="AnsiString" length="50" />
    <property name="FileExtension" />
    <property name="VerificationToken" type="AnsiStringFixedLength" length="6" />
    <property name="WidthInPixels" />
    <property name="HeightInPixels" />
    <property name="DefaultAnchorLocation" column="ImageCropAnchorLocationId" />
    <property name="Title" />
    <property name="FileSizeInBytes" />
    <property name="FileUpdateDate" />
    <property name="CreateDate" />
    <property name="CreatorId" insert="false" update="false" />
    <many-to-one name="Creator" class="User" column="CreatorId" />
    <property name="UpdateDate" />
    <property name="UpdaterId" insert="false" update="false" />
    <many-to-one name="Updater" class="User" column="UpdaterId" />
    <set name="ImageAssetGroupItems" inverse="true"><key column="ImageAssetId" /><one-to-many class="ImageAssetGroupItem" /></set>
    <set name="ImageAssetTags" inverse="true"><key column="ImageAssetId" /><one-to-many class="ImageAssetTag" /></set>
  </class>

  <class name="ImageAssetTag" table="ImageAssetTag" schema="{{schema}}">
    <composite-id>
      <key-property name="ImageAssetId" />
      <key-property name="TagId" />
    </composite-id>
    <property name="CreateDate" />
    <property name="CreatorId" insert="false" update="false" />
    <many-to-one name="Creator" class="User" column="CreatorId" />
    <many-to-one name="ImageAsset" class="ImageAsset" column="ImageAssetId" insert="false" update="false" />
    <many-to-one name="Tag" class="Tag" column="TagId" insert="false" update="false" />
  </class>

  <class name="ImageAssetGroup" table="ImageAssetGroup" schema="{{schema}}">
    <id name="ImageAssetGroupId"><generator class="identity" /></id>
    <property name="GroupName" />
    <property name="ParentImageAssetGroupId" insert="false" update="false" />
    <many-to-one name="ParentImageAssetGroup" class="ImageAssetGroup" column="ParentImageAssetGroupId" />
    <property name="CreateDate" />
    <property name="CreatorId" insert="false" update="false" />
    <many-to-one name="Creator" class="User" column="CreatorId" />
    <set name="ImageAssetGroupItems" inverse="true"><key column="ImageAssetGroupId" /><one-to-many class="ImageAssetGroupItem" /></set>
    <set name="ChildImageAssetGroups" inverse="true"><key column="ParentImageAssetGroupId" /><one-to-many class="ImageAssetGroup" /></set>
  </class>

  <class name="ImageAssetGroupItem" table="ImageAssetGroupItem" schema="{{schema}}">
    <composite-id>
      <key-property name="ImageAssetId" />
      <key-property name="ImageAssetGroupId" />
    </composite-id>
    <property name="Ordering" />
    <property name="CreateDate" />
    <property name="CreatorId" insert="false" update="false" />
    <many-to-one name="Creator" class="User" column="CreatorId" />
    <many-to-one name="ImageAsset" class="ImageAsset" column="ImageAssetId" insert="false" update="false" />
    <many-to-one name="ImageAssetGroup" class="ImageAssetGroup" column="ImageAssetGroupId" insert="false" update="false" />
  </class>

  <class name="PageTemplate" table="PageTemplate" schema="{{schema}}">
    <id name="PageTemplateId"><generator class="identity" /></id>
    <property name="PageTypeId" />
    <property name="FileName" />
    <property name="Description" />
    <property name="CreateDate" />
    <property name="FullPath" />
    <property name="Name" />
    <property name="CustomEntityDefinitionCode" type="AnsiStringFixedLength" length="6" />
    <property name="CustomEntityModelType" />
    <property name="IsArchived" />
    <property name="UpdateDate" />
    <set name="PageTemplateRegions" inverse="true"><key column="PageTemplateId" /><one-to-many class="PageTemplateRegion" /></set>
    <set name="PageVersions" inverse="true"><key column="PageTemplateId" /><one-to-many class="PageVersion" /></set>
  </class>

  <class name="PageTemplateRegion" table="PageTemplateRegion" schema="{{schema}}">
    <id name="PageTemplateRegionId"><generator class="identity" /></id>
    <property name="PageTemplateId" insert="false" update="false" />
    <many-to-one name="PageTemplate" class="PageTemplate" column="PageTemplateId" />
    <property name="Name" />
    <property name="CreateDate" />
    <property name="IsCustomEntityRegion" />
    <property name="UpdateDate" />
    <set name="PageVersionBlocks" inverse="true"><key column="PageTemplateRegionId" /><one-to-many class="PageVersionBlock" /></set>
  </class>

  <class name="PageBlockType" table="PageBlockType" schema="{{schema}}">
    <id name="PageBlockTypeId"><generator class="identity" /></id>
    <property name="Name" />
    <property name="Description" />
    <property name="FileName" />
    <property name="IsArchived" />
    <property name="CreateDate" />
    <property name="UpdateDate" />
    <set name="PageBlockTemplates" inverse="true"><key column="PageBlockTypeId" /><one-to-many class="PageBlockTypeTemplate" /></set>
    <set name="PageVersionBlocks" inverse="true"><key column="PageBlockTypeId" /><one-to-many class="PageVersionBlock" /></set>
  </class>

  <class name="PageBlockTypeTemplate" table="PageBlockTypeTemplate" schema="{{schema}}">
    <id name="PageBlockTypeTemplateId"><generator class="identity" /></id>
    <property name="PageBlockTypeId" insert="false" update="false" />
    <many-to-one name="PageBlockType" class="PageBlockType" column="PageBlockTypeId" />
    <property name="Name" />
    <property name="FileName" />
    <property name="CreateDate" />
    <property name="Description" />
  </class>

  <class name="PageDirectory" table="PageDirectory" schema="{{schema}}">
    <id name="PageDirectoryId"><generator class="identity" /></id>
    <property name="ParentPageDirectoryId" insert="false" update="false" />
    <many-to-one name="ParentPageDirectory" class="PageDirectory" column="ParentPageDirectoryId" />
    <property name="Name" />
    <property name="UrlPath" />
    <property name="AccessRuleViolationActionId" />
    <property name="UserAreaCodeForSignInRedirect" type="AnsiStringFixedLength" length="3" insert="false" update="false" />
    <many-to-one name="UserAreaForSignInRedirect" class="UserArea" column="UserAreaCodeForSignInRedirect" />
    <property name="CreateDate" />
    <property name="CreatorId" insert="false" update="false" />
    <many-to-one name="Creator" class="User" column="CreatorId" />
    <set name="Pages" inverse="true"><key column="PageDirectoryId" /><one-to-many class="Page" /></set>
    <set name="ChildPageDirectories" inverse="true"><key column="ParentPageDirectoryId" /><one-to-many class="PageDirectory" /></set>
    <set name="PageDirectoryLocales" inverse="true"><key column="PageDirectoryId" /><one-to-many class="PageDirectoryLocale" /></set>
    <set name="AccessRules" inverse="true"><key column="PageDirectoryId" /><one-to-many class="PageDirectoryAccessRule" /></set>
    <set name="AncestorPageDirectories" inverse="true"><key column="DescendantPageDirectoryId" /><one-to-many class="PageDirectoryClosure" /></set>
    <set name="DescendantPageDirectories" inverse="true"><key column="AncestorPageDirectoryId" /><one-to-many class="PageDirectoryClosure" /></set>
    <one-to-one name="PageDirectoryPath" class="PageDirectoryPath" />
  </class>

  <class name="PageDirectoryClosure" table="PageDirectoryClosure" schema="{{schema}}">
    <composite-id>
      <key-property name="AncestorPageDirectoryId" />
      <key-property name="DescendantPageDirectoryId" />
    </composite-id>
    <many-to-one name="AncestorPageDirectory" class="PageDirectory" column="AncestorPageDirectoryId" insert="false" update="false" />
    <many-to-one name="DescendantPageDirectory" class="PageDirectory" column="DescendantPageDirectoryId" insert="false" update="false" />
    <property name="Distance" />
  </class>

  <class name="PageDirectoryPath" table="PageDirectoryPath" schema="{{schema}}">
    <id name="PageDirectoryId"><generator class="assigned" /></id>
    <one-to-one name="PageDirectory" class="PageDirectory" constrained="true" />
    <property name="Depth" />
    <property name="FullUrlPath" />
  </class>

  <class name="PageDirectoryLocale" table="PageDirectoryLocale" schema="{{schema}}">
    <id name="PageDirectoryLocaleId"><generator class="identity" /></id>
    <property name="PageDirectoryId" insert="false" update="false" />
    <many-to-one name="PageDirectory" class="PageDirectory" column="PageDirectoryId" />
    <property name="LocaleId" insert="false" update="false" />
    <many-to-one name="Locale" class="Locale" column="LocaleId" />
    <property name="UrlPath" />
    <property name="CreateDate" />
    <property name="CreatorId" insert="false" update="false" />
    <many-to-one name="Creator" class="User" column="CreatorId" />
  </class>

  <class name="PageDirectoryAccessRule" table="PageDirectoryAccessRule" schema="{{schema}}">
    <id name="PageDirectoryAccessRuleId"><generator class="identity" /></id>
    <property name="PageDirectoryId" insert="false" update="false" />
    <many-to-one name="PageDirectory" class="PageDirectory" column="PageDirectoryId" />
    <property name="UserAreaCode" type="AnsiStringFixedLength" length="3" insert="false" update="false" />
    <many-to-one name="UserArea" class="UserArea" column="UserAreaCode" />
    <property name="RoleId" insert="false" update="false" />
    <many-to-one name="Role" class="Role" column="RoleId" />
    <property name="CreateDate" />
    <property name="CreatorId" insert="false" update="false" />
    <many-to-one name="Creator" class="User" column="CreatorId" />
  </class>

  <class name="Page" table="Page" schema="{{schema}}">
    <id name="PageId"><generator class="identity" /></id>
    <property name="PageDirectoryId" insert="false" update="false" />
    <many-to-one name="PageDirectory" class="PageDirectory" column="PageDirectoryId" />
    <property name="LocaleId" insert="false" update="false" />
    <many-to-one name="Locale" class="Locale" column="LocaleId" />
    <property name="UrlPath" />
    <property name="PageTypeId" />
    <property name="CreateDate" />
    <property name="CreatorId" insert="false" update="false" />
    <many-to-one name="Creator" class="User" column="CreatorId" />
    <property name="CustomEntityDefinitionCode" type="AnsiStringFixedLength" length="6" />
    <property name="PublishStatusCode" type="AnsiStringFixedLength" length="1" />
    <property name="PublishDate" />
    <property name="AccessRuleViolationActionId" />
    <property name="UserAreaCodeForSignInRedirect" type="AnsiStringFixedLength" length="3" insert="false" update="false" />
    <many-to-one name="UserAreaForSignInRedirect" class="UserArea" column="UserAreaCodeForSignInRedirect" />
    <property name="LastPublishDate" />
    <set name="PageGroupItems" inverse="true"><key column="PageId" /><one-to-many class="PageGroupItem" /></set>
    <set name="PageTags" inverse="true"><key column="PageId" /><one-to-many class="PageTag" /></set>
    <set name="PageVersions" inverse="true"><key column="PageId" /><one-to-many class="PageVersion" /></set>
    <set name="PagePublishStatusQueries" inverse="true"><key column="PageId" /><one-to-many class="PagePublishStatusQuery" /></set>
    <set name="AccessRules" inverse="true"><key column="PageId" /><one-to-many class="PageAccessRule" /></set>
  </class>

  <class name="PageAccessRule" table="PageAccessRule" schema="{{schema}}">
    <id name="PageAccessRuleId"><generator class="identity" /></id>
    <property name="PageId" insert="false" update="false" />
    <many-to-one name="Page" class="Page" column="PageId" />
    <property name="UserAreaCode" type="AnsiStringFixedLength" length="3" insert="false" update="false" />
    <many-to-one name="UserArea" class="UserArea" column="UserAreaCode" />
    <property name="RoleId" insert="false" update="false" />
    <many-to-one name="Role" class="Role" column="RoleId" />
    <property name="CreateDate" />
    <property name="CreatorId" insert="false" update="false" />
    <many-to-one name="Creator" class="User" column="CreatorId" />
  </class>

  <class name="PageTag" table="PageTag" schema="{{schema}}">
    <composite-id>
      <key-property name="PageId" />
      <key-property name="TagId" />
    </composite-id>
    <property name="CreateDate" />
    <property name="CreatorId" insert="false" update="false" />
    <many-to-one name="Creator" class="User" column="CreatorId" />
    <many-to-one name="Page" class="Page" column="PageId" insert="false" update="false" />
    <many-to-one name="Tag" class="Tag" column="TagId" insert="false" update="false" />
  </class>

  <class name="PageGroup" table="PageGroup" schema="{{schema}}">
    <id name="PageGroupId"><generator class="identity" /></id>
    <property name="GroupName" />
    <property name="ParentGroupId" column="ParentPageGroupId" insert="false" update="false" />
    <many-to-one name="ParentPageGroup" class="PageGroup" column="ParentPageGroupId" />
    <property name="CreateDate" />
    <property name="CreatorId" insert="false" update="false" />
    <many-to-one name="Creator" class="User" column="CreatorId" />
    <set name="PageGroupItems" inverse="true"><key column="PageGroupId" /><one-to-many class="PageGroupItem" /></set>
    <set name="ChildPageGroups" inverse="true"><key column="ParentPageGroupId" /><one-to-many class="PageGroup" /></set>
  </class>

  <class name="PageGroupItem" table="PageGroupItem" schema="{{schema}}">
    <composite-id>
      <key-property name="PageId" />
      <key-property name="PageGroupId" />
    </composite-id>
    <property name="Ordering" />
    <property name="CreateDate" />
    <property name="CreatorId" insert="false" update="false" />
    <many-to-one name="Creator" class="User" column="CreatorId" />
    <many-to-one name="Page" class="Page" column="PageId" insert="false" update="false" />
    <many-to-one name="PageGroup" class="PageGroup" column="PageGroupId" insert="false" update="false" />
  </class>

  <class name="PageVersion" table="PageVersion" schema="{{schema}}">
    <id name="PageVersionId"><generator class="identity" /></id>
    <property name="PageId" insert="false" update="false" />
    <many-to-one name="Page" class="Page" column="PageId" />
    <property name="PageTemplateId" insert="false" update="false" />
    <many-to-one name="PageTemplate" class="PageTemplate" column="PageTemplateId" />
    <property name="DisplayVersion" />
    <property name="Title" />
    <property name="MetaDescription" />
    <property name="WorkFlowStatusId" />
    <property name="CreateDate" />
    <property name="CreatorId" insert="false" update="false" />
    <many-to-one name="Creator" class="User" column="CreatorId" />
    <property name="ExcludeFromSitemap" />
    <property name="OpenGraphTitle" />
    <property name="OpenGraphDescription" />
    <property name="OpenGraphImageId" insert="false" update="false" />
    <many-to-one name="OpenGraphImageAsset" class="ImageAsset" column="OpenGraphImageId" />
    <set name="PagePublishStatusQueries" inverse="true"><key column="PageVersionId" /><one-to-many class="PagePublishStatusQuery" /></set>
    <set name="PageVersionBlocks" inverse="true"><key column="PageVersionId" /><one-to-many class="PageVersionBlock" /></set>
  </class>

  <class name="PageVersionBlock" table="PageVersionBlock" schema="{{schema}}">
    <id name="PageVersionBlockId"><generator class="identity" /></id>
    <property name="PageVersionId" insert="false" update="false" />
    <many-to-one name="PageVersion" class="PageVersion" column="PageVersionId" />
    <property name="PageTemplateRegionId" insert="false" update="false" />
    <many-to-one name="PageTemplateRegion" class="PageTemplateRegion" column="PageTemplateRegionId" />
    <property name="PageBlockTypeId" insert="false" update="false" />
    <many-to-one name="PageBlockType" class="PageBlockType" column="PageBlockTypeId" />
    <property name="SerializedData" />
    <property name="Ordering" />
    <property name="PageBlockTypeTemplateId" insert="false" update="false" />
    <many-to-one name="PageBlockTypeTemplate" class="PageBlockTypeTemplate" column="PageBlockTypeTemplateId" />
    <property name="CreateDate" />
    <property name="CreatorId" insert="false" update="false" />
    <many-to-one name="Creator" class="User" column="CreatorId" />
    <property name="UpdateDate" />
  </class>

  <class name="PagePublishStatusQuery" table="PagePublishStatusQuery" schema="{{schema}}">
    <composite-id>
      <key-property name="PageId" />
      <key-property name="PublishStatusQueryId" />
    </composite-id>
    <property name="PageVersionId" insert="false" update="false" />
    <many-to-one name="PageVersion" class="PageVersion" column="PageVersionId" />
    <many-to-one name="Page" class="Page" column="PageId" insert="false" update="false" />
  </class>

  <class name="User" table="`User`" schema="{{schema}}">
    <id name="UserId"><generator class="identity" /></id>
    <property name="FirstName" />
    <property name="LastName" />
    <property name="DisplayName" />
    <property name="Email" />
    <property name="UniqueEmail" />
    <property name="Username" />
    <property name="UniqueUsername" />
    <property name="EmailDomainId" insert="false" update="false" />
    <many-to-one name="EmailDomain" class="EmailDomain" column="EmailDomainId" />
    <property name="Password" />
    <property name="PasswordHashVersion" />
    <property name="SecurityStamp" />
    <property name="DeletedDate" />
    <property name="DeactivatedDate" />
    <property name="LastPasswordChangeDate" />
    <property name="LastSignInDate" />
    <property name="PreviousSignInDate" />
    <property name="RequirePasswordChange" />
    <property name="RoleId" insert="false" update="false" />
    <many-to-one name="Role" class="Role" column="RoleId" />
    <property name="UserAreaCode" type="AnsiStringFixedLength" length="3" insert="false" update="false" />
    <many-to-one name="UserArea" class="UserArea" column="UserAreaCode" />
    <property name="IsSystemAccount" />
    <property name="AccountVerifiedDate" />
    <property name="CreateDate" />
    <property name="CreatorId" insert="false" update="false" />
    <many-to-one name="Creator" class="User" column="CreatorId" />
  </class>

</hibernate-mapping>
```

FILE: GetUserForAuthentication.cs | CSharpLinqQuery
```csharp
// Translates GetUserAsync of AuthenticateUserCredentialsQueryHandler; the caller takes the first row.
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetUserForAuthenticationQuery
{
    public static IQueryable<User> GetUserForAuthentication(ISession session, string userAreaCode, string uniqueUsername) =>
        session.Query<User>()
            .Where(u => u.UserAreaCode == userAreaCode)
            .Where(u => !u.IsSystemAccount && u.DeletedDate == null && u.DeactivatedDate == null)
            .Where(u => u.UniqueUsername == uniqueUsername);
}
```

FILE: GetAllActiveLocales.cs | CSharpLinqQuery
```csharp
// Translates GetAllLocales of GetAllActiveLocalesQueryHandler.
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetAllActiveLocalesQuery
{
    public static IQueryable<Locale> GetAllActiveLocales(ISession session) =>
        session.Query<Locale>()
            .Where(l => l.IsActive)
            .OrderBy(l => l.LocaleName);
}
```

FILE: GetActivePageBlockTypes.cs | CSharpLinqQuery
```csharp
// Translates Query of GetAllPageBlockTypeSummariesQueryHandler.
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetActivePageBlockTypesQuery
{
    public static IQueryable<PageBlockType> GetActivePageBlockTypes(ISession session) =>
        session.Query<PageBlockType>()
            .FetchMany(t => t.PageBlockTemplates)
            .Where(t => !t.IsArchived)
            .OrderBy(t => t.Name)
            .Distinct();
}
```

FILE: GetAllPageDirectoriesForRoutes.cs | CSharpLinqQuery
```csharp
// Translates the query of GetAllPageDirectoryRoutesQueryHandler.
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetAllPageDirectoriesForRoutesQuery
{
    public static IQueryable<PageDirectory> GetAllPageDirectoriesForRoutes(ISession session) =>
        session.Query<PageDirectory>()
            .FetchMany(d => d.AccessRules)
            .FetchMany(d => d.PageDirectoryLocales)
            .Distinct();
}
```

FILE: GetAllPageGroups.cs | CSharpLinqQuery
```csharp
// Translates the query of GetAllPageGroupMicroSummariesQueryHandler.
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupsQuery
{
    public static IQueryable<PageGroup> GetAllPageGroups(ISession session) =>
        session.Query<PageGroup>()
            .OrderBy(g => g.GroupName);
}
```

FILE: GetAllPageGroupsWithCreator.cs | CSharpLinqQuery
```csharp
// Translates the query of GetAllPageGroupSummariesQueryHandler; NumPages is counted by the caller from PageGroupItems.
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupsWithCreatorQuery
{
    public static IQueryable<PageGroup> GetAllPageGroupsWithCreator(ISession session) =>
        session.Query<PageGroup>()
            .Fetch(g => g.Creator)
            .OrderBy(g => g.GroupName);
}
```

FILE: GetActivePageTemplates.cs | CSharpLinqQuery
```csharp
// Translates the query of GetAllPageTemplateMicroSummariesQueryHandler; also used for the template lookup of GetPageRouteLookupQueryHandler.
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetActivePageTemplatesQuery
{
    public static IQueryable<PageTemplate> GetActivePageTemplates(ISession session) =>
        session.Query<PageTemplate>()
            .Where(p => !p.IsArchived)
            .OrderBy(p => p.FileName);
}
```

FILE: GetPageWithAccessRulesById.cs | CSharpLinqQuery
```csharp
// Translates the query of GetPageAccessRuleSetDetailsByPageIdQueryHandler and GetUpdatePageAccessRuleSetCommandByIdQueryHandler; the caller takes the single row.
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageWithAccessRulesByIdQuery
{
    public static IQueryable<Page> GetPageWithAccessRulesById(ISession session, int pageId) =>
        session.Query<Page>()
            .FetchMany(p => p.AccessRules)
            .Where(p => p.PageId == pageId)
            .Distinct();
}
```

FILE: GetInheritedPageAccessRuleClosures.cs | CSharpLinqQuery
```csharp
// Translates the inherited-rules query of GetPageAccessRuleSetDetailsByPageIdQueryHandler (MapInheritedRules).
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetInheritedPageAccessRuleClosuresQuery
{
    public static IQueryable<PageDirectoryClosure> GetInheritedPageAccessRuleClosures(ISession session, int descendantPageDirectoryId) =>
        session.Query<PageDirectoryClosure>()
            .Fetch(c => c.AncestorPageDirectory).ThenFetchMany(d => d.AccessRules)
            .Fetch(c => c.AncestorPageDirectory).ThenFetch(d => d.PageDirectoryPath)
            .Where(c => c.DescendantPageDirectoryId == descendantPageDirectoryId)
            .Where(c => c.AncestorPageDirectory.AccessRules.Any())
            .OrderByDescending(c => c.Distance)
            .Distinct();
}
```

FILE: GetInheritedPageDirectoryAccessRuleClosures.cs | CSharpLinqQuery
```csharp
// Translates the inherited-rules query of GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler (MapInheritedRules).
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetInheritedPageDirectoryAccessRuleClosuresQuery
{
    public static IQueryable<PageDirectoryClosure> GetInheritedPageDirectoryAccessRuleClosures(ISession session, int descendantPageDirectoryId) =>
        session.Query<PageDirectoryClosure>()
            .Fetch(c => c.AncestorPageDirectory).ThenFetchMany(d => d.AccessRules)
            .Fetch(c => c.AncestorPageDirectory).ThenFetch(d => d.PageDirectoryPath)
            .Where(c => c.DescendantPageDirectoryId == descendantPageDirectoryId)
            .Where(c => c.AncestorPageDirectoryId != c.DescendantPageDirectoryId)
            .Where(c => c.AncestorPageDirectory.AccessRules.Any())
            .OrderByDescending(c => c.Distance)
            .Distinct();
}
```

FILE: GetPageDirectoryWithAccessRulesById.cs | CSharpLinqQuery
```csharp
// Translates the queries of GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler and GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryWithAccessRulesByIdQuery
{
    public static IQueryable<PageDirectory> GetPageDirectoryWithAccessRulesById(ISession session, int pageDirectoryId) =>
        session.Query<PageDirectory>()
            .FetchMany(d => d.AccessRules)
            .Where(d => d.PageDirectoryId == pageDirectoryId)
            .Distinct();
}
```

FILE: GetPageDirectoriesByIds.cs | CSharpLinqQuery
```csharp
// Translates the query of GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler; also used with one id by GetUpdatePageDirectoryCommandByIdQueryHandler.
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoriesByIdsQuery
{
    public static IQueryable<PageDirectory> GetPageDirectoriesByIds(ISession session, IEnumerable<int> pageDirectoryIds) =>
        session.Query<PageDirectory>()
            .Where(d => pageDirectoryIds.Contains(d.PageDirectoryId));
}
```

FILE: GetPageDirectoryTree.cs | CSharpLinqQuery
```csharp
// Translates the query of GetPageDirectoryTreeQueryHandler; NumPages is counted by the caller from Pages.
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryTreeQuery
{
    public static IQueryable<PageDirectory> GetPageDirectoryTree(ISession session) =>
        session.Query<PageDirectory>()
            .Fetch(d => d.Creator);
}
```

FILE: GetPageVersionsForDetails.cs | CSharpLinqQuery
```csharp
// Translates the query of GetPageVersionByIdAsync in GetPageDetailsByIdQueryHandler.
// The draft and published WorkFlowStatus values are not in the excerpt; 1 and 2 are assumed.
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionsForDetailsQuery
{
    private const int DraftWorkFlowStatusId = 1;
    private const int PublishedWorkFlowStatusId = 2;

    public static IQueryable<PageVersion> GetPageVersionsForDetails(ISession session, int pageId) =>
        session.Query<PageVersion>()
            .Fetch(v => v.Creator)
            .Fetch(v => v.PageTemplate)
            .Fetch(v => v.Page).ThenFetch(p => p.Creator)
            .Fetch(v => v.Page).ThenFetchMany(p => p.PageTags).ThenFetch(t => t.Tag)
            .Fetch(v => v.OpenGraphImageAsset).ThenFetch(i => i.Creator)
            .Where(v => !v.PageTemplate.IsArchived)
            .Where(v => v.PageId == pageId)
            .OrderBy(v => v.WorkFlowStatusId == DraftWorkFlowStatusId ? 0 : 1)
            .ThenBy(v => v.WorkFlowStatusId == PublishedWorkFlowStatusId ? 0 : 1)
            .ThenByDescending(v => v.CreateDate);
}
```

FILE: GetPageVersionForRender.cs | CSharpLinqQuery
```csharp
// Translates the SpecificVersion branch of QueryPageAsync (GetPageRenderDetailsByIdQueryHandler) and of GetPageRenderSummaryByIdQueryHandler.
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionForRenderQuery
{
    public static IQueryable<PageVersion> GetPageVersionForRender(ISession session, int pageId, int pageVersionId) =>
        session.Query<PageVersion>()
            .Fetch(v => v.Page)
            .Fetch(v => v.OpenGraphImageAsset)
            .Fetch(v => v.PageTemplate).ThenFetchMany(t => t.PageTemplateRegions)
            .Where(v => !v.PageTemplate.IsArchived)
            .Where(v => v.PageId == pageId)
            .Where(v => v.PageVersionId == pageVersionId)
            .Distinct();
}
```

FILE: GetPagePublishStatusQueriesByPageIds.cs | CSharpLinqQuery
```csharp
// Translates the status branch of GetPageRenderDetailsByIdQueryHandler (one page), GetPageRenderDetailsByIdRangeQueryHandler,
// GetPageRenderSummaryByIdQueryHandler (one page) and GetPageSummariesByIdRangeQueryHandler (status Latest, with Page.Creator).
// The extra publish-date condition of FilterByStatus for Published is not in the excerpt and is not applied here.
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPagePublishStatusQueriesByPageIdsQuery
{
    public static IQueryable<PagePublishStatusQuery> GetPagePublishStatusQueriesByPageIds(ISession session, short publishStatusQueryId, IEnumerable<int> pageIds) =>
        session.Query<PagePublishStatusQuery>()
            .Fetch(q => q.PageVersion).ThenFetch(v => v.Page)
            .Fetch(q => q.PageVersion).ThenFetch(v => v.OpenGraphImageAsset)
            .Fetch(q => q.PageVersion).ThenFetch(v => v.PageTemplate).ThenFetchMany(t => t.PageTemplateRegions)
            .Fetch(q => q.Page).ThenFetch(p => p.Creator)
            .Where(q => q.PublishStatusQueryId == publishStatusQueryId)
            .Where(q => !q.PageVersion.PageTemplate.IsArchived)
            .Where(q => pageIds.Contains(q.PageId))
            .Distinct();
}
```

FILE: GetActivePageVersionBlocksByVersionIds.cs | CSharpLinqQuery
```csharp
// Translates the block queries of GetPageRegionDetailsByPageVersionIdQueryHandler, GetPageRenderDetailsByIdQueryHandler and GetPageRenderDetailsByIdRangeQueryHandler.
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetActivePageVersionBlocksByVersionIdsQuery
{
    public static IQueryable<PageVersionBlock> GetActivePageVersionBlocksByVersionIds(ISession session, IEnumerable<int> pageVersionIds) =>
        session.Query<PageVersionBlock>()
            .Where(b => !b.PageBlockType.IsArchived)
            .Where(b => pageVersionIds.Contains(b.PageVersionId));
}
```

FILE: GetActivePageVersionBlocksByIds.cs | CSharpLinqQuery
```csharp
// Translates the queries of GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler, GetPageVersionBlockRenderDetailsByIdQueryHandler (QueryBlock, with one id)
// and GetUpdatePageVersionBlockCommandByIdQueryHandler (with one id; the block type is not filtered there, so use the unfiltered query for it).
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetActivePageVersionBlocksByIdsQuery
{
    public static IQueryable<PageVersionBlock> GetActivePageVersionBlocksByIds(ISession session, IEnumerable<int> pageVersionBlockIds) =>
        session.Query<PageVersionBlock>()
            .Where(b => !b.PageBlockType.IsArchived)
            .Where(b => pageVersionBlockIds.Contains(b.PageVersionBlockId));
}
```

FILE: GetActiveBlocksInRegionOrdered.cs | CSharpLinqQuery
```csharp
// Translates GetOrderedBlockIds of GetPageVersionBlockRenderDetailsByIdQueryHandler; the caller selects the ids.
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetActiveBlocksInRegionOrderedQuery
{
    public static IQueryable<PageVersionBlock> GetActiveBlocksInRegionOrdered(ISession session, int pageVersionId, int pageTemplateRegionId) =>
        session.Query<PageVersionBlock>()
            .Where(b => !b.PageBlockType.IsArchived)
            .Where(b => b.PageVersionId == pageVersionId && b.PageTemplateRegionId == pageTemplateRegionId)
            .OrderBy(b => b.Ordering);
}
```

FILE: GetPageRegionsForPageVersion.cs | CSharpLinqQuery
```csharp
// Translates the commented-out region query of GetPageRegionDetailsByPageVersionIdQueryHandler: the regions of the template of the active version.
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageRegionsForPageVersionQuery
{
    public static IQueryable<PageTemplateRegion> GetPageRegionsForPageVersion(ISession session, int pageVersionId) =>
        session.Query<PageTemplateRegion>()
            .Where(s => !s.IsCustomEntityRegion)
            .Where(s => session.Query<PageVersion>().Any(v =>
                v.PageVersionId == pageVersionId
                && !v.PageTemplate.IsArchived
                && v.PageTemplateId == s.PageTemplateId))
            .OrderBy(s => s.UpdateDate);
}
```

FILE: GetPageTemplateWithRegionsById.cs | CSharpLinqQuery
```csharp
// Translates the query of GetPageTemplateDetailsByIdQueryHandler.
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplateWithRegionsByIdQuery
{
    public static IQueryable<PageTemplate> GetPageTemplateWithRegionsById(ISession session, int pageTemplateId) =>
        session.Query<PageTemplate>()
            .FetchMany(t => t.PageTemplateRegions)
            .Where(t => t.PageTemplateId == pageTemplateId)
            .Distinct();
}
```

FILE: GetPagesUsingPageTemplate.cs | CSharpLinqQuery
```csharp
// Translates the commented-out NumPages query of GetPageTemplateDetailsByIdQueryHandler; the caller counts the rows.
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPagesUsingPageTemplateQuery
{
    public static IQueryable<Page> GetPagesUsingPageTemplate(ISession session, int pageTemplateId) =>
        session.Query<PageVersion>()
            .Where(v => v.PageTemplateId == pageTemplateId)
            .Select(v => v.Page)
            .Distinct();
}
```

FILE: GetPageVersionsByIds.cs | CSharpLinqQuery
```csharp
// Translates the query of GetPageVersionEntityMicroSummariesByIdRangeQueryHandler; the caller builds the summaries.
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionsByIdsQuery
{
    public static IQueryable<PageVersion> GetPageVersionsByIds(ISession session, IEnumerable<int> pageVersionIds) =>
        session.Query<PageVersion>()
            .Where(v => pageVersionIds.Contains(v.PageVersionId));
}
```

FILE: GetPageVersionsForPage.cs | CSharpLinqQuery
```csharp
// Translates Query of GetPageVersionSummariesByPageIdQueryHandler (paging left to the caller) and the draft query of GetUpdatePageDraftVersionCommandByIdQueryHandler (the caller adds WorkFlowStatusId == draft).
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionsForPageQuery
{
    private const int DraftWorkFlowStatusId = 1;

    public static IQueryable<PageVersion> GetPageVersionsForPage(ISession session, int pageId) =>
        session.Query<PageVersion>()
            .Fetch(v => v.Creator)
            .Fetch(v => v.PageTemplate)
            .Fetch(v => v.OpenGraphImageAsset)
            .Where(v => !v.PageTemplate.IsArchived)
            .Where(v => v.PageId == pageId)
            .OrderBy(v => v.WorkFlowStatusId == DraftWorkFlowStatusId ? 0 : 1)
            .ThenByDescending(v => v.CreateDate);
}
```

FILE: GetActivePageVersions.cs | CSharpLinqQuery
```csharp
// Translates the query of GetPageVersionsByPageIdAsync in GetPageRouteLookupQueryHandler; the caller builds the projection.
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetActivePageVersionsQuery
{
    public static IQueryable<PageVersion> GetActivePageVersions(ISession session) =>
        session.Query<PageVersion>()
            .Where(v => !v.PageTemplate.IsArchived);
}
```

FILE: GetAllPageAccessRulesOrdered.cs | CSharpLinqQuery
```csharp
// Translates the query of GetAccessRulesAsync in GetPageRouteLookupQueryHandler.
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetAllPageAccessRulesOrderedQuery
{
    public static IQueryable<PageAccessRule> GetAllPageAccessRulesOrdered(ISession session) =>
        session.Query<PageAccessRule>()
            .OrderBy(r => r.UserAreaCode)
            .ThenBy(r => r.RoleId);
}
```

FILE: GetAllPagesWithAccessRules.cs | CSharpLinqQuery
```csharp
// Translates the query of GetPagesAsync in GetPageRouteLookupQueryHandler.
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetAllPagesWithAccessRulesQuery
{
    public static IQueryable<Page> GetAllPagesWithAccessRules(ISession session) =>
        session.Query<Page>()
            .FetchMany(p => p.AccessRules)
            .Distinct();
}
```

FILE: GetRolesWithRoleCode.cs | CSharpLinqQuery
```csharp
// Translates the query of GetRoleCodesAsync in GetRoleDetailsByRoleCodeQueryHandler.
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetRolesWithRoleCodeQuery
{
    public static IQueryable<Role> GetRolesWithRoleCode(ISession session) =>
        session.Query<Role>()
            .Where(r => r.RoleCode != null);
}
```

FILE: GetSignInableUserById.cs | CSharpLinqQuery
```csharp
// Translates the query of GetUpdateCurrentUserCommandByIdQueryHandler (FilterCanSignIn and FilterById); the caller projects.
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetSignInableUserByIdQuery
{
    public static IQueryable<User> GetSignInableUserById(ISession session, int userId) =>
        session.Query<User>()
            .Where(u => !u.IsSystemAccount && u.DeletedDate == null && u.DeactivatedDate == null)
            .Where(u => u.UserId == userId);
}
```

FILE: GetNotDeletedNonSystemUserById.cs | CSharpLinqQuery
```csharp
// Translates the query of GetUpdateUserCommandByIdQueryHandler.
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetNotDeletedNonSystemUserByIdQuery
{
    public static IQueryable<User> GetNotDeletedNonSystemUserById(ISession session, int userId) =>
        session.Query<User>()
            .Where(u => u.DeletedDate == null)
            .Where(u => !u.IsSystemAccount)
            .Where(u => u.UserId == userId);
}
```

FILE: GetUserWithCreatorAndRoleById.cs | CSharpLinqQuery
```csharp
// Translates the queries of GetUserDetailsByIdQueryHandler and GetUserSummaryByIdQueryHandler.
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetUserWithCreatorAndRoleByIdQuery
{
    public static IQueryable<User> GetUserWithCreatorAndRoleById(ISession session, int userId) =>
        session.Query<User>()
            .Fetch(u => u.Creator)
            .Fetch(u => u.Role)
            .Where(u => u.UserId == userId);
}
```

FILE: GetUsersByEmail.cs | CSharpLinqQuery
```csharp
// Translates the query of GetUserMicroSummaryByEmailQueryHandler; the caller takes the single row.
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetUsersByEmailQuery
{
    public static IQueryable<User> GetUsersByEmail(ISession session, string userAreaCode, string email) =>
        session.Query<User>()
            .Where(u => u.UserAreaCode == userAreaCode)
            .Where(u => u.Email == email);
}
```

FILE: GetUsersByUniqueUsername.cs | CSharpLinqQuery
```csharp
// Translates the query of GetUserMicroSummaryByUsernameQueryHandler; the caller takes the single row.
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetUsersByUniqueUsernameQuery
{
    public static IQueryable<User> GetUsersByUniqueUsername(ISession session, string userAreaCode, string uniqueUsername) =>
        session.Query<User>()
            .Where(u => u.UserAreaCode == userAreaCode)
            .Where(u => u.UniqueUsername == uniqueUsername);
}
```

FILE: GetUserById.cs | CSharpLinqQuery
```csharp
// Translates the queries of GetUserMicroSummaryByIdQueryHandler and ValidateUserAccountVerificationByEmailQueryHandler.
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetUserByIdQuery
{
    public static IQueryable<User> GetUserById(ISession session, int userId) =>
        session.Query<User>()
            .Where(u => u.UserId == userId);
}
```

FILE: GetPageWithTagsById.cs | CSharpLinqQuery
```csharp
// Translates the query of GetUpdatePageCommandByIdQueryHandler.
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageWithTagsByIdQuery
{
    public static IQueryable<Page> GetPageWithTagsById(ISession session, int pageId) =>
        session.Query<Page>()
            .FetchMany(p => p.PageTags).ThenFetch(t => t.Tag)
            .Where(p => p.PageId == pageId)
            .Distinct();
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model); the exact model version is not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes use the input namespace Cofoundry.Domain.Data, not Shop; the query files use the same namespace, as the rule asks for the entity namespace. Entities are one file per class (29 classes, the 29 tables of the schema). They carry no attributes, so the [Obsolete] attributes of the input are dropped; methods of the input classes (IsEnabled, CanSignIn, IsCustomEntityTemplate, GetUniqueCode, GetId and others) are not translated because no query needs them.",
    "Only the 29 tables of the database are mapped. The input's navigation properties that lead to entities outside the excerpt are left out, as the excerpt's own notes say. The scalar foreign-key property stays where the excerpt keeps it.",
    "CofoundryDbContext is not translated into code: it has no entity; its DbSet list is covered by the class mappings, and the rule forbids a session factory or configuration.",
    "The mapping is one hbm.xml document (Cofoundry.Domain.Data.hbm.xml) with namespace=\"Cofoundry.Domain.Data\", no assembly attribute, and schema=\"{{schema}}\" on every class. The table User is written as `User` (backticks), because USER is a reserved word in T-SQL.",
    "For each foreign key the scalar property is mapped read-only (insert=false, update=false) and the navigation many-to-one is writable on the same column. For composite keys, the key properties are key-property elements and the many-to-one navigations are read-only. Composite ids have no separate identifier class and no Equals/GetHashCode override; the entities are not compared by value.",
    "Collections are mapped as sets, not bags, so that several FetchMany calls in one query do not hit NHibernate's multiple-bag restriction. Collection properties are ICollection<T> initialised with HashSet<T>.",
    "Identity columns use the identity generator; PageDirectoryPath (keyed by PageDirectoryId, a one-to-one) and UserArea (keyed by the char(3) code) use assigned. Columns declared char use AnsiStringFixedLength with their lengths; FileNameOnDisk (varchar) uses AnsiString; other strings use the NHibernate default (nvarchar).",
    "PageGroup.ParentGroupId maps to the column ParentPageGroupId, as the excerpt corrects; this is the column of the database.",
    "Data mismatch to verify: User.IsSystemAccount is a non-nullable bool in the input, while the database column is bit NULL; PageDirectory.AccessRuleViolationActionId is a non-nullable int in the input, while the database column is int NULL. Reading a NULL row fails in both EF Core and NHibernate; the translation keeps the input's types and assumes that no NULL rows exist.",
    "Datetime columns are mapped without sql-type; no DDL is produced, so datetime2 versus datetime only matters for the NHibernate type and not for reads.",
    "All 35 queries are written with NHibernate's LINQ provider (CSharpLinqQuery), so no HQL or native SQL files exist and the method signatures are the ones the caller uses. Each query class is named <Method>Query because a class may not carry the name of its own method.",
    "The queries return entity rows only. Projections (the micro summaries, the NumPages counts, the id lists, the dictionaries, the Select of Page), the single-row and first-row choice (FirstOrDefault, SingleOrDefault), ToArray/ToDictionary, the paging of ToPagedResultAsync and the in-memory mapping are left to the caller handler. NumPages of the page group and page directory trees is counted from the collections Pages or PageGroupItems; the NumPages of the page template details is counted by the caller from GetPagesUsingPageTemplate.",
    "Several handlers read the same rows and reuse one query file: GetPageWithAccessRulesById (page and page-directory access rule handlers, update command), GetPageDirectoriesByIds (micro summaries, update directory command), GetUserById (micro summary by id, verification), GetUserWithCreatorAndRoleById (user details and user summary), GetActivePageTemplates (template micro summaries and route lookup), GetAllPageDirectoriesForRoutes (route lookup via the query executor), GetAllActiveLocales (route lookup via the query executor), GetActivePageVersionBlocksByIds (block micro summaries, block render, block update), GetPageVersionsForPage (version summaries and the draft update command, the draft filter added by the caller), GetPagePublishStatusQueriesByPageIds (page render, range render and summary, and page summaries by id range with status Latest), GetPageVersionForRender (page render and summary, specific version), GetActivePageVersionBlocksByVersionIds (region details, page render, range render).",
    "The Include chains of the input become Fetch/ThenFetch/FetchMany/ThenFetchMany chains. Queries with FetchMany end with Distinct() so that the duplicates of the join are removed; Distinct() is not used where the ordering is a computed expression, because SQL Server requires ORDER BY items of DISTINCT queries in the select list.",
    "WorkFlowStatus values are not in the excerpt. GetPageVersionsForDetails and GetPageVersionsForPage assume Draft = 1 and Published = 2 as private constants. These values must be checked against the WorkFlowStatus enum of the project before use.",
    "The status branches (PublishStatus not SpecificVersion) of GetPageDetailsByIdQueryHandler, GetPageRenderDetailsByIdQueryHandler, GetPageRenderSummaryByIdQueryHandler and GetPageRenderDetailsByIdRangeQueryHandler depend on FilterByStatus, whose body is not in the excerpt. GetPagePublishStatusQueriesByPageIds filters on the status id only. For PublishStatusQuery.Published the publish-date condition of FilterByStatus is not translated and must be added by the caller after its body is known. The status id value is a parameter, so no numeric value of the PublishStatusQuery enum is assumed.",
    "The excerpt's rewritten parts are kept: the inherited access rules are translated as an Any over the access rules of the ancestor directory (the rewrite of the Count != 0 test); the FilterNotSelfReferencing rule is kept in the page-directory variant and omitted in the page variant, as in the excerpt. The rewritten region query of GetPageRegionDetailsByPageVersionIdQueryHandler (left out in the excerpt) is translated with a correlated Any over PageVersion, equivalent to the SelectMany over the template regions.",
    "GetPageVersionBlockRenderDetailsByIdQueryHandler.GetCustomTemplate is not translated: it searches the templates of a block type summary held in memory, which is not a database query; the summary class is not in the excerpt.",
    "The AsNoTracking calls of the input are not translated; read-only behaviour, if needed, is the caller's choice (for example a read-only session or a stateless session). Rows returned do not depend on it.",
    "The OrderByDefault of GetPageRouteLookupQueryHandler is taken as the excerpt rewrites it: OrderBy(UserAreaCode).ThenBy(RoleId).",
    "The page-version details query ends with Distinct() only when the ordering uses no computed expression, so duplicate rows from the PageTags join are collapsed by the caller's FirstOrDefault.",
    "No code was compiled or run, and no NHibernate-specific behaviour (for example the NHibernate LINQ translation of the nested session.Query<T>().Any inside Where, or of the conditional ORDER BY expressions) was tested; these are the spots most likely to need adjustment in the caller's build.",
    "No tool, no web search, no repository and no file was used. The input is the only source. No memory, saved fact, custom instruction, project or attached file was used."
  ]
}
```