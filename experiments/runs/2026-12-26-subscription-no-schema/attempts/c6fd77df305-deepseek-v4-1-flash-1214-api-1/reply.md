FILE: EmailDomain.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class EmailDomain
{
    public virtual int EmailDomainId { get; set; }
    public virtual string Name { get; set; } = string.Empty;
    public virtual byte[] NameHash { get; set; } = [];
    public virtual DateTime CreateDate { get; set; }
    public virtual ICollection<User> Users { get; set; } = new List<User>();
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
    public virtual ICollection<ImageAssetGroupItem> ImageAssetGroupItems { get; set; } = new List<ImageAssetGroupItem>();
    public virtual ICollection<ImageAssetTag> ImageAssetTags { get; set; } = new List<ImageAssetTag>();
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
    public virtual ICollection<ImageAssetGroupItem> ImageAssetGroupItems { get; set; } = new List<ImageAssetGroupItem>();
    public virtual ICollection<ImageAssetGroup> ChildImageAssetGroups { get; set; } = new List<ImageAssetGroup>();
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
    public virtual ICollection<Locale> ChildLocales { get; set; } = new List<Locale>();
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
    public virtual ICollection<PageGroupItem> PageGroupItems { get; set; } = new List<PageGroupItem>();
    public virtual ICollection<PageTag> PageTags { get; set; } = new List<PageTag>();
    public virtual ICollection<PageVersion> PageVersions { get; set; } = new List<PageVersion>();
    public virtual ICollection<PagePublishStatusQuery> PagePublishStatusQueries { get; set; } = new List<PagePublishStatusQuery>();
    public virtual ICollection<PageAccessRule> AccessRules { get; set; } = new List<PageAccessRule>();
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
    public virtual ICollection<PageBlockTypeTemplate> PageBlockTemplates { get; set; } = new List<PageBlockTypeTemplate>();
    public virtual ICollection<PageVersionBlock> PageVersionBlocks { get; set; } = new List<PageVersionBlock>();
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
    public virtual ICollection<Page> Pages { get; set; } = new List<Page>();
    public virtual ICollection<PageDirectory> ChildPageDirectories { get; set; } = new List<PageDirectory>();
    public virtual ICollection<PageDirectoryLocale> PageDirectoryLocales { get; set; } = new List<PageDirectoryLocale>();
    public virtual ICollection<PageDirectoryAccessRule> AccessRules { get; set; } = new List<PageDirectoryAccessRule>();
    public virtual ICollection<PageDirectoryClosure> AncestorPageDirectories { get; set; } = new List<PageDirectoryClosure>();
    public virtual ICollection<PageDirectoryClosure> DescendantPageDirectories { get; set; } = new List<PageDirectoryClosure>();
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
    public virtual ICollection<PageGroupItem> PageGroupItems { get; set; } = new List<PageGroupItem>();
    public virtual ICollection<PageGroup> ChildPageGroups { get; set; } = new List<PageGroup>();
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
    public virtual ICollection<PageTemplateRegion> PageTemplateRegions { get; set; } = new List<PageTemplateRegion>();
    public virtual ICollection<PageVersion> PageVersions { get; set; } = new List<PageVersion>();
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
    public virtual ICollection<PageVersionBlock> PageVersionBlocks { get; set; } = new List<PageVersionBlock>();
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
    public virtual ICollection<PagePublishStatusQuery> PagePublishStatusQueries { get; set; } = new List<PagePublishStatusQuery>();
    public virtual ICollection<PageVersionBlock> PageVersionBlocks { get; set; } = new List<PageVersionBlock>();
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
    public virtual ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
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
    public virtual ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
    public virtual ICollection<PageAccessRule> PageAccessRules { get; set; } = new List<PageAccessRule>();
    public virtual ICollection<PageDirectoryAccessRule> PageDirectoryAccessRules { get; set; } = new List<PageDirectoryAccessRule>();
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
}
```

FILE: UserArea.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class UserArea
{
    public virtual string UserAreaCode { get; set; } = string.Empty;
    public virtual string Name { get; set; } = string.Empty;
    public virtual ICollection<User> Users { get; set; } = new List<User>();
    public virtual ICollection<PageAccessRule> PageAccessRules { get; set; } = new List<PageAccessRule>();
    public virtual ICollection<PageDirectoryAccessRule> PageDirectoryAccessRules { get; set; } = new List<PageDirectoryAccessRule>();
}
```

FILE: CofoundryMappings.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:hibernate-mapping-2.2"
                   auto-import="true"
                   default-lazy="true">

  <class name="Cofoundry.Domain.Data.EmailDomain" table="EmailDomain" schema="{{schema}}">
    <id name="EmailDomainId" column="EmailDomainId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="String" length="255" not-null="true" />
    <property name="NameHash" column="NameHash" type="BinaryBlob" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="DateTime" not-null="true" />
    <bag name="Users" inverse="true" lazy="true" cascade="none">
      <key column="EmailDomainId" />
      <one-to-many class="Cofoundry.Domain.Data.User" />
    </bag>
  </class>

  <class name="Cofoundry.Domain.Data.ImageAssetGroup" table="ImageAssetGroup" schema="{{schema}}">
    <id name="ImageAssetGroupId" column="ImageAssetGroupId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="GroupName" column="GroupName" type="String" length="64" not-null="true" />
    <property name="ParentImageAssetGroupId" column="ParentImageAssetGroupId" type="Int32" />
    <many-to-one name="ParentImageAssetGroup" column="ParentImageAssetGroupId" class="Cofoundry.Domain.Data.ImageAssetGroup" insert="false" update="false" lazy="proxy" />
    <property name="CreateDate" column="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="Int32" not-null="true" />
    <many-to-one name="Creator" column="CreatorId" class="Cofoundry.Domain.Data.User" insert="false" update="false" not-null="true" lazy="proxy" />
    <bag name="ImageAssetGroupItems" inverse="true" lazy="true" cascade="none">
      <key column="ImageAssetGroupId" />
      <one-to-many class="Cofoundry.Domain.Data.ImageAssetGroupItem" />
    </bag>
    <bag name="ChildImageAssetGroups" inverse="true" lazy="true" cascade="none">
      <key column="ParentImageAssetGroupId" />
      <one-to-many class="Cofoundry.Domain.Data.ImageAssetGroup" />
    </bag>
  </class>

  <class name="Cofoundry.Domain.Data.ImageAsset" table="ImageAsset" schema="{{schema}}">
    <id name="ImageAssetId" column="ImageAssetId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="FileName" column="FileName" type="String" length="130" not-null="true" />
    <property name="FileNameOnDisk" column="FileNameOnDisk" type="String" length="50" not-null="true" />
    <property name="FileExtension" column="FileExtension" type="String" length="30" not-null="true" />
    <property name="VerificationToken" type="AnsiString">
      <column name="VerificationToken" length="6" sql-type="char(6)" not-null="true" />
    </property>
    <property name="WidthInPixels" column="WidthInPixels" type="Int32" not-null="true" />
    <property name="HeightInPixels" column="HeightInPixels" type="Int32" not-null="true" />
    <property name="DefaultAnchorLocation" column="ImageCropAnchorLocationId" type="Int32" />
    <property name="Title" column="Title" type="String" length="130" not-null="true" />
    <property name="FileSizeInBytes" column="FileSizeInBytes" type="Int64" not-null="true" />
    <property name="FileUpdateDate" column="FileUpdateDate" type="DateTime" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="Int32" not-null="true" />
    <many-to-one name="Creator" column="CreatorId" class="Cofoundry.Domain.Data.User" insert="false" update="false" not-null="true" lazy="proxy" />
    <property name="UpdateDate" column="UpdateDate" type="DateTime" not-null="true" />
    <property name="UpdaterId" column="UpdaterId" type="Int32" not-null="true" />
    <many-to-one name="Updater" column="UpdaterId" class="Cofoundry.Domain.Data.User" insert="false" update="false" not-null="true" lazy="proxy" />
    <bag name="ImageAssetGroupItems" inverse="true" lazy="true" cascade="none">
      <key column="ImageAssetId" />
      <one-to-many class="Cofoundry.Domain.Data.ImageAssetGroupItem" />
    </bag>
    <bag name="ImageAssetTags" inverse="true" lazy="true" cascade="none">
      <key column="ImageAssetId" />
      <one-to-many class="Cofoundry.Domain.Data.ImageAssetTag" />
    </bag>
  </class>

  <class name="Cofoundry.Domain.Data.ImageAssetGroupItem" table="ImageAssetGroupItem" schema="{{schema}}">
    <composite-id>
      <key-property name="ImageAssetId" column="ImageAssetId" type="Int32" />
      <key-property name="ImageAssetGroupId" column="ImageAssetGroupId" type="Int32" />
    </composite-id>
    <property name="Ordering" column="Ordering" type="Int32" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="Int32" not-null="true" />
    <many-to-one name="ImageAsset" column="ImageAssetId" class="Cofoundry.Domain.Data.ImageAsset" insert="false" update="false" not-null="true" lazy="proxy" />
    <many-to-one name="ImageAssetGroup" column="ImageAssetGroupId" class="Cofoundry.Domain.Data.ImageAssetGroup" insert="false" update="false" not-null="true" lazy="proxy" />
    <many-to-one name="Creator" column="CreatorId" class="Cofoundry.Domain.Data.User" insert="false" update="false" not-null="true" lazy="proxy" />
  </class>

  <class name="Cofoundry.Domain.Data.ImageAssetTag" table="ImageAssetTag" schema="{{schema}}">
    <composite-id>
      <key-property name="ImageAssetId" column="ImageAssetId" type="Int32" />
      <key-property name="TagId" column="TagId" type="Int32" />
    </composite-id>
    <property name="CreateDate" column="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="Int32" not-null="true" />
    <many-to-one name="ImageAsset" column="ImageAssetId" class="Cofoundry.Domain.Data.ImageAsset" insert="false" update="false" not-null="true" lazy="proxy" />
    <many-to-one name="Tag" column="TagId" class="Cofoundry.Domain.Data.Tag" insert="false" update="false" not-null="true" lazy="proxy" />
    <many-to-one name="Creator" column="CreatorId" class="Cofoundry.Domain.Data.User" insert="false" update="false" not-null="true" lazy="proxy" />
  </class>

  <class name="Cofoundry.Domain.Data.Locale" table="Locale" schema="{{schema}}">
    <id name="LocaleId" column="LocaleId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="ParentLocaleId" column="ParentLocaleId" type="Int32" />
    <many-to-one name="ParentLocale" column="ParentLocaleId" class="Cofoundry.Domain.Data.Locale" insert="false" update="false" lazy="proxy" />
    <property name="IETFLanguageTag" column="IETFLanguageTag" type="String" length="16" not-null="true" />
    <property name="LocaleName" column="LocaleName" type="String" length="64" not-null="true" />
    <property name="IsActive" column="IsActive" type="Boolean" not-null="true" />
    <bag name="ChildLocales" inverse="true" lazy="true" cascade="none">
      <key column="ParentLocaleId" />
      <one-to-many class="Cofoundry.Domain.Data.Locale" />
    </bag>
  </class>

  <class name="Cofoundry.Domain.Data.PageDirectory" table="PageDirectory" schema="{{schema}}">
    <id name="PageDirectoryId" column="PageDirectoryId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="ParentPageDirectoryId" column="ParentPageDirectoryId" type="Int32" />
    <many-to-one name="ParentPageDirectory" column="ParentPageDirectoryId" class="Cofoundry.Domain.Data.PageDirectory" insert="false" update="false" lazy="proxy" />
    <property name="Name" column="Name" type="String" length="200" />
    <property name="UrlPath" column="UrlPath" type="String" length="200" not-null="true" />
    <property name="AccessRuleViolationActionId" column="AccessRuleViolationActionId" type="Int32" not-null="true" />
    <property name="UserAreaCodeForSignInRedirect" type="AnsiString">
      <column name="UserAreaCodeForSignInRedirect" length="3" sql-type="char(3)" />
    </property>
    <many-to-one name="UserAreaForSignInRedirect" column="UserAreaCodeForSignInRedirect" class="Cofoundry.Domain.Data.UserArea" insert="false" update="false" lazy="proxy" />
    <property name="CreateDate" column="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="Int32" not-null="true" />
    <many-to-one name="Creator" column="CreatorId" class="Cofoundry.Domain.Data.User" insert="false" update="false" not-null="true" lazy="proxy" />
    <bag name="Pages" inverse="true" lazy="true" cascade="none">
      <key column="PageDirectoryId" />
      <one-to-many class="Cofoundry.Domain.Data.Page" />
    </bag>
    <bag name="ChildPageDirectories" inverse="true" lazy="true" cascade="none">
      <key column="ParentPageDirectoryId" />
      <one-to-many class="Cofoundry.Domain.Data.PageDirectory" />
    </bag>
    <bag name="PageDirectoryLocales" inverse="true" lazy="true" cascade="none">
      <key column="PageDirectoryId" />
      <one-to-many class="Cofoundry.Domain.Data.PageDirectoryLocale" />
    </bag>
    <bag name="AccessRules" inverse="true" lazy="true" cascade="none">
      <key column="PageDirectoryId" />
      <one-to-many class="Cofoundry.Domain.Data.PageDirectoryAccessRule" />
    </bag>
    <bag name="AncestorPageDirectories" inverse="true" lazy="true" cascade="none">
      <key column="DescendantPageDirectoryId" />
      <one-to-many class="Cofoundry.Domain.Data.PageDirectoryClosure" />
    </bag>
    <bag name="DescendantPageDirectories" inverse="true" lazy="true" cascade="none">
      <key column="AncestorPageDirectoryId" />
      <one-to-many class="Cofoundry.Domain.Data.PageDirectoryClosure" />
    </bag>
    <one-to-one name="PageDirectoryPath" class="Cofoundry.Domain.Data.PageDirectoryPath" lazy="proxy" />
  </class>

  <class name="Cofoundry.Domain.Data.PageDirectoryPath" table="PageDirectoryPath" schema="{{schema}}">
    <id name="PageDirectoryId" column="PageDirectoryId" type="Int32">
      <generator class="assigned" />
    </id>
    <one-to-one name="PageDirectory" class="Cofoundry.Domain.Data.PageDirectory" constrained="true" />
    <property name="Depth" column="Depth" type="Int32" not-null="true" />
    <property name="FullUrlPath" column="FullUrlPath" type="StringClob" not-null="true" />
  </class>

  <class name="Cofoundry.Domain.Data.PageAccessRule" table="PageAccessRule" schema="{{schema}}">
    <id name="PageAccessRuleId" column="PageAccessRuleId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="PageId" column="PageId" type="Int32" not-null="true" />
    <many-to-one name="Page" column="PageId" class="Cofoundry.Domain.Data.Page" insert="false" update="false" not-null="true" lazy="proxy" />
    <property name="UserAreaCode" type="AnsiString">
      <column name="UserAreaCode" length="3" sql-type="char(3)" not-null="true" />
    </property>
    <many-to-one name="UserArea" column="UserAreaCode" class="Cofoundry.Domain.Data.UserArea" insert="false" update="false" not-null="true" lazy="proxy" />
    <property name="RoleId" column="RoleId" type="Int32" />
    <many-to-one name="Role" column="RoleId" class="Cofoundry.Domain.Data.Role" insert="false" update="false" lazy="proxy" />
    <property name="CreateDate" column="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="Int32" not-null="true" />
    <many-to-one name="Creator" column="CreatorId" class="Cofoundry.Domain.Data.User" insert="false" update="false" not-null="true" lazy="proxy" />
  </class>

  <class name="Cofoundry.Domain.Data.PageBlockType" table="PageBlockType" schema="{{schema}}">
    <id name="PageBlockTypeId" column="PageBlockTypeId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="String" length="50" not-null="true" />
    <property name="Description" column="Description" type="StringClob" />
    <property name="FileName" column="FileName" type="String" length="50" not-null="true" />
    <property name="IsArchived" column="IsArchived" type="Boolean" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="DateTime" not-null="true" />
    <property name="UpdateDate" column="UpdateDate" type="DateTime" not-null="true" />
    <bag name="PageBlockTemplates" inverse="true" lazy="true" cascade="none">
      <key column="PageBlockTypeId" />
      <one-to-many class="Cofoundry.Domain.Data.PageBlockTypeTemplate" />
    </bag>
    <bag name="PageVersionBlocks" inverse="true" lazy="true" cascade="none">
      <key column="PageBlockTypeId" />
      <one-to-many class="Cofoundry.Domain.Data.PageVersionBlock" />
    </bag>
  </class>

  <class name="Cofoundry.Domain.Data.PageBlockTypeTemplate" table="PageBlockTypeTemplate" schema="{{schema}}">
    <id name="PageBlockTypeTemplateId" column="PageBlockTypeTemplateId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="PageBlockTypeId" column="PageBlockTypeId" type="Int32" not-null="true" />
    <many-to-one name="PageBlockType" column="PageBlockTypeId" class="Cofoundry.Domain.Data.PageBlockType" insert="false" update="false" not-null="true" lazy="proxy" />
    <property name="Name" column="Name" type="String" length="50" not-null="true" />
    <property name="Description" column="Description" type="StringClob" />
    <property name="FileName" column="FileName" type="String" length="50" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="DateTime" not-null="true" />
  </class>

  <class name="Cofoundry.Domain.Data.PageDirectoryAccessRule" table="PageDirectoryAccessRule" schema="{{schema}}">
    <id name="PageDirectoryAccessRuleId" column="PageDirectoryAccessRuleId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="PageDirectoryId" column="PageDirectoryId" type="Int32" not-null="true" />
    <many-to-one name="PageDirectory" column="PageDirectoryId" class="Cofoundry.Domain.Data.PageDirectory" insert="false" update="false" not-null="true" lazy="proxy" />
    <property name="UserAreaCode" type="AnsiString">
      <column name="UserAreaCode" length="3" sql-type="char(3)" not-null="true" />
    </property>
    <many-to-one name="UserArea" column="UserAreaCode" class="Cofoundry.Domain.Data.UserArea" insert="false" update="false" not-null="true" lazy="proxy" />
    <property name="RoleId" column="RoleId" type="Int32" />
    <many-to-one name="Role" column="RoleId" class="Cofoundry.Domain.Data.Role" insert="false" update="false" lazy="proxy" />
    <property name="CreateDate" column="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="Int32" not-null="true" />
    <many-to-one name="Creator" column="CreatorId" class="Cofoundry.Domain.Data.User" insert="false" update="false" not-null="true" lazy="proxy" />
  </class>

  <class name="Cofoundry.Domain.Data.PageDirectoryClosure" table="PageDirectoryClosure" schema="{{schema}}">
    <composite-id>
      <key-property name="AncestorPageDirectoryId" column="AncestorPageDirectoryId" type="Int32" />
      <key-property name="DescendantPageDirectoryId" column="DescendantPageDirectoryId" type="Int32" />
    </composite-id>
    <property name="Distance" column="Distance" type="Int32" not-null="true" />
    <many-to-one name="AncestorPageDirectory" column="AncestorPageDirectoryId" class="Cofoundry.Domain.Data.PageDirectory" insert="false" update="false" not-null="true" lazy="proxy" />
    <many-to-one name="DescendantPageDirectory" column="DescendantPageDirectoryId" class="Cofoundry.Domain.Data.PageDirectory" insert="false" update="false" not-null="true" lazy="proxy" />
  </class>

  <class name="Cofoundry.Domain.Data.PageDirectoryLocale" table="PageDirectoryLocale" schema="{{schema}}">
    <id name="PageDirectoryLocaleId" column="PageDirectoryLocaleId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="PageDirectoryId" column="PageDirectoryId" type="Int32" not-null="true" />
    <many-to-one name="PageDirectory" column="PageDirectoryId" class="Cofoundry.Domain.Data.PageDirectory" insert="false" update="false" not-null="true" lazy="proxy" />
    <property name="LocaleId" column="LocaleId" type="Int32" not-null="true" />
    <many-to-one name="Locale" column="LocaleId" class="Cofoundry.Domain.Data.Locale" insert="false" update="false" not-null="true" lazy="proxy" />
    <property name="UrlPath" column="UrlPath" type="String" length="64" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="Int32" not-null="true" />
    <many-to-one name="Creator" column="CreatorId" class="Cofoundry.Domain.Data.User" insert="false" update="false" not-null="true" lazy="proxy" />
  </class>

  <class name="Cofoundry.Domain.Data.PageGroup" table="PageGroup" schema="{{schema}}">
    <id name="PageGroupId" column="PageGroupId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="GroupName" column="GroupName" type="String" length="64" not-null="true" />
    <property name="ParentGroupId" column="ParentPageGroupId" type="Int32" />
    <many-to-one name="ParentPageGroup" column="ParentPageGroupId" class="Cofoundry.Domain.Data.PageGroup" insert="false" update="false" lazy="proxy" />
    <property name="CreateDate" column="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="Int32" not-null="true" />
    <many-to-one name="Creator" column="CreatorId" class="Cofoundry.Domain.Data.User" insert="false" update="false" not-null="true" lazy="proxy" />
    <bag name="PageGroupItems" inverse="true" lazy="true" cascade="none">
      <key column="PageGroupId" />
      <one-to-many class="Cofoundry.Domain.Data.PageGroupItem" />
    </bag>
    <bag name="ChildPageGroups" inverse="true" lazy="true" cascade="none">
      <key column="ParentPageGroupId" />
      <one-to-many class="Cofoundry.Domain.Data.PageGroup" />
    </bag>
  </class>

  <class name="Cofoundry.Domain.Data.PageGroupItem" table="PageGroupItem" schema="{{schema}}">
    <composite-id>
      <key-property name="PageId" column="PageId" type="Int32" />
      <key-property name="PageGroupId" column="PageGroupId" type="Int32" />
    </composite-id>
    <property name="Ordering" column="Ordering" type="Int32" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="Int32" not-null="true" />
    <many-to-one name="Page" column="PageId" class="Cofoundry.Domain.Data.Page" insert="false" update="false" not-null="true" lazy="proxy" />
    <many-to-one name="PageGroup" column="PageGroupId" class="Cofoundry.Domain.Data.PageGroup" insert="false" update="false" not-null="true" lazy="proxy" />
    <many-to-one name="Creator" column="CreatorId" class="Cofoundry.Domain.Data.User" insert="false" update="false" not-null="true" lazy="proxy" />
  </class>

  <class name="Cofoundry.Domain.Data.PagePublishStatusQuery" table="PagePublishStatusQuery" schema="{{schema}}">
    <composite-id>
      <key-property name="PageId" column="PageId" type="Int32" />
      <key-property name="PublishStatusQueryId" column="PublishStatusQueryId" type="Int16" />
    </composite-id>
    <property name="PageVersionId" column="PageVersionId" type="Int32" not-null="true" />
    <many-to-one name="Page" column="PageId" class="Cofoundry.Domain.Data.Page" insert="false" update="false" not-null="true" lazy="proxy" />
    <many-to-one name="PageVersion" column="PageVersionId" class="Cofoundry.Domain.Data.PageVersion" insert="false" update="false" not-null="true" lazy="proxy" />
  </class>

  <class name="Cofoundry.Domain.Data.PageTag" table="PageTag" schema="{{schema}}">
    <composite-id>
      <key-property name="PageId" column="PageId" type="Int32" />
      <key-property name="TagId" column="TagId" type="Int32" />
    </composite-id>
    <property name="CreateDate" column="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="Int32" not-null="true" />
    <many-to-one name="Page" column="PageId" class="Cofoundry.Domain.Data.Page" insert="false" update="false" not-null="true" lazy="proxy" />
    <many-to-one name="Tag" column="TagId" class="Cofoundry.Domain.Data.Tag" insert="false" update="false" not-null="true" lazy="proxy" />
    <many-to-one name="Creator" column="CreatorId" class="Cofoundry.Domain.Data.User" insert="false" update="false" not-null="true" lazy="proxy" />
  </class>

  <class name="Cofoundry.Domain.Data.PageTemplate" table="PageTemplate" schema="{{schema}}">
    <id name="PageTemplateId" column="PageTemplateId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="PageTypeId" column="PageTypeId" type="Int32" not-null="true" />
    <property name="FileName" column="FileName" type="String" length="100" not-null="true" />
    <property name="FullPath" column="FullPath" type="String" length="400" not-null="true" />
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
    <property name="Description" column="Description" type="StringClob" />
    <property name="CustomEntityDefinitionCode" column="CustomEntityDefinitionCode" type="String" length="6" />
    <property name="CustomEntityModelType" column="CustomEntityModelType" type="String" length="400" />
    <property name="IsArchived" column="IsArchived" type="Boolean" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="DateTime" not-null="true" />
    <property name="UpdateDate" column="UpdateDate" type="DateTime" not-null="true" />
    <bag name="PageTemplateRegions" inverse="true" lazy="true" cascade="none">
      <key column="PageTemplateId" />
      <one-to-many class="Cofoundry.Domain.Data.PageTemplateRegion" />
    </bag>
    <bag name="PageVersions" inverse="true" lazy="true" cascade="none">
      <key column="PageTemplateId" />
      <one-to-many class="Cofoundry.Domain.Data.PageVersion" />
    </bag>
  </class>

  <class name="Cofoundry.Domain.Data.PageTemplateRegion" table="PageTemplateRegion" schema="{{schema}}">
    <id name="PageTemplateRegionId" column="PageTemplateRegionId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="PageTemplateId" column="PageTemplateId" type="Int32" not-null="true" />
    <many-to-one name="PageTemplate" column="PageTemplateId" class="Cofoundry.Domain.Data.PageTemplate" insert="false" update="false" not-null="true" lazy="proxy" />
    <property name="Name" column="Name" type="String" length="50" not-null="true" />
    <property name="IsCustomEntityRegion" column="IsCustomEntityRegion" type="Boolean" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="DateTime" not-null="true" />
    <property name="UpdateDate" column="UpdateDate" type="DateTime" not-null="true" />
    <bag name="PageVersionBlocks" inverse="true" lazy="true" cascade="none">
      <key column="PageTemplateRegionId" />
      <one-to-many class="Cofoundry.Domain.Data.PageVersionBlock" />
    </bag>
  </class>

  <class name="Cofoundry.Domain.Data.PageVersion" table="PageVersion" schema="{{schema}}">
    <id name="PageVersionId" column="PageVersionId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="PageId" column="PageId" type="Int32" not-null="true" />
    <many-to-one name="Page" column="PageId" class="Cofoundry.Domain.Data.Page" insert="false" update="false" not-null="true" lazy="proxy" />
    <property name="PageTemplateId" column="PageTemplateId" type="Int32" not-null="true" />
    <many-to-one name="PageTemplate" column="PageTemplateId" class="Cofoundry.Domain.Data.PageTemplate" insert="false" update="false" not-null="true" lazy="proxy" />
    <property name="DisplayVersion" column="DisplayVersion" type="Int32" not-null="true" />
    <property name="Title" column="Title" type="String" length="300" not-null="true" />
    <property name="MetaDescription" column="MetaDescription" type="String" length="300" not-null="true" />
    <property name="WorkFlowStatusId" column="WorkFlowStatusId" type="Int32" not-null="true" />
    <property name="ExcludeFromSitemap" column="ExcludeFromSitemap" type="Boolean" not-null="true" />
    <property name="OpenGraphTitle" column="OpenGraphTitle" type="String" length="300" />
    <property name="OpenGraphDescription" column="OpenGraphDescription" type="StringClob" />
    <property name="OpenGraphImageId" column="OpenGraphImageId" type="Int32" />
    <many-to-one name="OpenGraphImageAsset" column="OpenGraphImageId" class="Cofoundry.Domain.Data.ImageAsset" insert="false" update="false" lazy="proxy" />
    <property name="CreateDate" column="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="Int32" not-null="true" />
    <many-to-one name="Creator" column="CreatorId" class="Cofoundry.Domain.Data.User" insert="false" update="false" not-null="true" lazy="proxy" />
    <bag name="PagePublishStatusQueries" inverse="true" lazy="true" cascade="none">
      <key column="PageVersionId" />
      <one-to-many class="Cofoundry.Domain.Data.PagePublishStatusQuery" />
    </bag>
    <bag name="PageVersionBlocks" inverse="true" lazy="true" cascade="none">
      <key column="PageVersionId" />
      <one-to-many class="Cofoundry.Domain.Data.PageVersionBlock" />
    </bag>
  </class>

  <class name="Cofoundry.Domain.Data.PageVersionBlock" table="PageVersionBlock" schema="{{schema}}">
    <id name="PageVersionBlockId" column="PageVersionBlockId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="PageVersionId" column="PageVersionId" type="Int32" not-null="true" />
    <many-to-one name="PageVersion" column="PageVersionId" class="Cofoundry.Domain.Data.PageVersion" insert="false" update="false" not-null="true" lazy="proxy" />
    <property name="PageTemplateRegionId" column="PageTemplateRegionId" type="Int32" not-null="true" />
    <many-to-one name="PageTemplateRegion" column="PageTemplateRegionId" class="Cofoundry.Domain.Data.PageTemplateRegion" insert="false" update="false" not-null="true" lazy="proxy" />
    <property name="PageBlockTypeId" column="PageBlockTypeId" type="Int32" not-null="true" />
    <many-to-one name="PageBlockType" column="PageBlockTypeId" class="Cofoundry.Domain.Data.PageBlockType" insert="false" update="false" not-null="true" lazy="proxy" />
    <property name="SerializedData" column="SerializedData" type="StringClob" not-null="true" />
    <property name="Ordering" column="Ordering" type="Int32" not-null="true" />
    <property name="PageBlockTypeTemplateId" column="PageBlockTypeTemplateId" type="Int32" />
    <many-to-one name="PageBlockTypeTemplate" column="PageBlockTypeTemplateId" class="Cofoundry.Domain.Data.PageBlockTypeTemplate" insert="false" update="false" lazy="proxy" />
    <property name="CreateDate" column="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="Int32" not-null="true" />
    <many-to-one name="Creator" column="CreatorId" class="Cofoundry.Domain.Data.User" insert="false" update="false" not-null="true" lazy="proxy" />
    <property name="UpdateDate" column="UpdateDate" type="DateTime" not-null="true" />
  </class>

  <class name="Cofoundry.Domain.Data.Page" table="Page" schema="{{schema}}">
    <id name="PageId" column="PageId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="PageDirectoryId" column="PageDirectoryId" type="Int32" not-null="true" />
    <many-to-one name="PageDirectory" column="PageDirectoryId" class="Cofoundry.Domain.Data.PageDirectory" insert="false" update="false" not-null="true" lazy="proxy" />
    <property name="LocaleId" column="LocaleId" type="Int32" />
    <many-to-one name="Locale" column="LocaleId" class="Cofoundry.Domain.Data.Locale" insert="false" update="false" lazy="proxy" />
    <property name="UrlPath" column="UrlPath" type="String" length="200" not-null="true" />
    <property name="PageTypeId" column="PageTypeId" type="Int32" not-null="true" />
    <property name="CustomEntityDefinitionCode" column="CustomEntityDefinitionCode" type="AnsiString" length="6" />
    <property name="PublishStatusCode" column="PublishStatusCode" type="AnsiString" length="1" not-null="true" />
    <property name="PublishDate" column="PublishDate" type="DateTime" />
    <property name="LastPublishDate" column="LastPublishDate" type="DateTime" />
    <property name="AccessRuleViolationActionId" column="AccessRuleViolationActionId" type="Int32" not-null="true" />
    <property name="UserAreaCodeForSignInRedirect" type="AnsiString">
      <column name="UserAreaCodeForSignInRedirect" length="3" sql-type="char(3)" />
    </property>
    <many-to-one name="UserAreaForSignInRedirect" column="UserAreaCodeForSignInRedirect" class="Cofoundry.Domain.Data.UserArea" insert="false" update="false" lazy="proxy" />
    <property name="CreateDate" column="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="Int32" not-null="true" />
    <many-to-one name="Creator" column="CreatorId" class="Cofoundry.Domain.Data.User" insert="false" update="false" not-null="true" lazy="proxy" />
    <bag name="PageGroupItems" inverse="true" lazy="true" cascade="none">
      <key column="PageId" />
      <one-to-many class="Cofoundry.Domain.Data.PageGroupItem" />
    </bag>
    <bag name="PageTags" inverse="true" lazy="true" cascade="none">
      <key column="PageId" />
      <one-to-many class="Cofoundry.Domain.Data.PageTag" />
    </bag>
    <bag name="PageVersions" inverse="true" lazy="true" cascade="none">
      <key column="PageId" />
      <one-to-many class="Cofoundry.Domain.Data.PageVersion" />
    </bag>
    <bag name="PagePublishStatusQueries" inverse="true" lazy="true" cascade="none">
      <key column="PageId" />
      <one-to-many class="Cofoundry.Domain.Data.PagePublishStatusQuery" />
    </bag>
    <bag name="AccessRules" inverse="true" lazy="true" cascade="none">
      <key column="PageId" />
      <one-to-many class="Cofoundry.Domain.Data.PageAccessRule" />
    </bag>
  </class>

  <class name="Cofoundry.Domain.Data.Permission" table="Permission" schema="{{schema}}">
    <id name="PermissionId" column="PermissionId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="EntityDefinitionCode" type="AnsiString">
      <column name="EntityDefinitionCode" length="6" sql-type="char(6)" />
    </property>
    <property name="PermissionCode" type="AnsiString">
      <column name="PermissionCode" length="6" sql-type="char(6)" not-null="true" />
    </property>
    <bag name="RolePermissions" inverse="true" lazy="true" cascade="none">
      <key column="PermissionId" />
      <one-to-many class="Cofoundry.Domain.Data.RolePermission" />
    </bag>
  </class>

  <class name="Cofoundry.Domain.Data.Role" table="Role" schema="{{schema}}">
    <id name="RoleId" column="RoleId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Title" column="Title" type="String" length="50" not-null="true" />
    <property name="RoleCode" type="AnsiString">
      <column name="RoleCode" length="3" sql-type="char(3)" />
    </property>
    <property name="UserAreaCode" type="AnsiString">
      <column name="UserAreaCode" length="3" sql-type="char(3)" not-null="true" />
    </property>
    <many-to-one name="UserArea" column="UserAreaCode" class="Cofoundry.Domain.Data.UserArea" insert="false" update="false" not-null="true" lazy="proxy" />
    <bag name="RolePermissions" inverse="true" lazy="true" cascade="none">
      <key column="RoleId" />
      <one-to-many class="Cofoundry.Domain.Data.RolePermission" />
    </bag>
    <bag name="PageAccessRules" inverse="true" lazy="true" cascade="none">
      <key column="RoleId" />
      <one-to-many class="Cofoundry.Domain.Data.PageAccessRule" />
    </bag>
    <bag name="PageDirectoryAccessRules" inverse="true" lazy="true" cascade="none">
      <key column="RoleId" />
      <one-to-many class="Cofoundry.Domain.Data.PageDirectoryAccessRule" />
    </bag>
  </class>

  <class name="Cofoundry.Domain.Data.RolePermission" table="RolePermission" schema="{{schema}}">
    <composite-id>
      <key-property name="RoleId" column="RoleId" type="Int32" />
      <key-property name="PermissionId" column="PermissionId" type="Int32" />
    </composite-id>
    <many-to-one name="Role" column="RoleId" class="Cofoundry.Domain.Data.Role" insert="false" update="false" not-null="true" lazy="proxy" />
    <many-to-one name="Permission" column="PermissionId" class="Cofoundry.Domain.Data.Permission" insert="false" update="false" not-null="true" lazy="proxy" />
  </class>

  <class name="Cofoundry.Domain.Data.Tag" table="Tag" schema="{{schema}}">
    <id name="TagId" column="TagId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="TagText" column="TagText" type="String" length="32" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="DateTime" not-null="true" />
  </class>

  <class name="Cofoundry.Domain.Data.User" table="`User`" schema="{{schema}}">
    <id name="UserId" column="UserId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="FirstName" column="FirstName" type="String" length="32" />
    <property name="LastName" column="LastName" type="String" length="32" />
    <property name="DisplayName" column="DisplayName" type="String" length="150" />
    <property name="Email" column="Email" type="String" length="150" />
    <property name="UniqueEmail" column="UniqueEmail" type="String" length="150" />
    <property name="Username" column="Username" type="String" length="150" not-null="true" />
    <property name="UniqueUsername" column="UniqueUsername" type="String" length="150" not-null="true" />
    <property name="EmailDomainId" column="EmailDomainId" type="Int32" />
    <many-to-one name="EmailDomain" column="EmailDomainId" class="Cofoundry.Domain.Data.EmailDomain" insert="false" update="false" lazy="proxy" />
    <property name="Password" column="Password" type="StringClob" />
    <property name="PasswordHashVersion" column="PasswordHashVersion" type="Int32" />
    <property name="SecurityStamp" column="SecurityStamp" type="StringClob" not-null="true" />
    <property name="DeletedDate" column="DeletedDate" type="DateTime" />
    <property name="DeactivatedDate" column="DeactivatedDate" type="DateTime" />
    <property name="LastPasswordChangeDate" column="LastPasswordChangeDate" type="DateTime" not-null="true" />
    <property name="LastSignInDate" column="LastSignInDate" type="DateTime" />
    <property name="PreviousSignInDate" column="PreviousSignInDate" type="DateTime" />
    <property name="RequirePasswordChange" column="RequirePasswordChange" type="Boolean" not-null="true" />
    <property name="RoleId" column="RoleId" type="Int32" not-null="true" />
    <many-to-one name="Role" column="RoleId" class="Cofoundry.Domain.Data.Role" insert="false" update="false" not-null="true" lazy="proxy" />
    <property name="UserAreaCode" type="AnsiString">
      <column name="UserAreaCode" length="3" sql-type="char(3)" not-null="true" />
    </property>
    <many-to-one name="UserArea" column="UserAreaCode" class="Cofoundry.Domain.Data.UserArea" insert="false" update="false" not-null="true" lazy="proxy" />
    <property name="IsSystemAccount" column="IsSystemAccount" type="Boolean" not-null="true" />
    <property name="AccountVerifiedDate" column="AccountVerifiedDate" type="DateTime" />
    <property name="CreateDate" column="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="Int32" />
    <many-to-one name="Creator" column="CreatorId" class="Cofoundry.Domain.Data.User" insert="false" update="false" lazy="proxy" />
  </class>

  <class name="Cofoundry.Domain.Data.UserArea" table="UserArea" schema="{{schema}}">
    <id name="UserAreaCode" type="AnsiString">
      <column name="UserAreaCode" length="3" sql-type="char(3)" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="20" not-null="true" />
    <bag name="Users" inverse="true" lazy="true" cascade="none">
      <key column="UserAreaCode" />
      <one-to-many class="Cofoundry.Domain.Data.User" />
    </bag>
    <bag name="PageAccessRules" inverse="true" lazy="true" cascade="none">
      <key column="UserAreaCode" />
      <one-to-many class="Cofoundry.Domain.Data.PageAccessRule" />
    </bag>
    <bag name="PageDirectoryAccessRules" inverse="true" lazy="true" cascade="none">
      <key column="UserAreaCode" />
      <one-to-many class="Cofoundry.Domain.Data.PageDirectoryAccessRule" />
    </bag>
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
        return session.CreateQuery(@"from User u
where u.UserAreaCode = :userAreaCode
  and u.IsSystemAccount = false
  and u.DeletedDate is null
  and u.DeactivatedDate is null
  and u.UniqueUsername = :uniqueUsername")
            .SetParameter("userAreaCode", userAreaCode)
            .SetParameter("uniqueUsername", uniqueUsername)
            .SetMaxResults(1);
    }
}
```

FILE: AuthenticateUserCredentialsQuery.hql | HqlQuery
```hql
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
        return session.CreateQuery(@"from Locale l
where l.IsActive = true
order by l.LocaleName");
    }
}
```

FILE: GetAllActiveLocalesQuery.hql | HqlQuery
```hql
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
        return session.CreateQuery(@"select distinct p
from PageBlockType p
left join fetch p.PageBlockTemplates
where p.IsArchived = false
order by p.Name");
    }
}
```

FILE: GetAllPageBlockTypeSummariesQuery.hql | HqlQuery
```hql
select distinct p
from PageBlockType p
left join fetch p.PageBlockTemplates
where p.IsArchived = false
order by p.Name
```

FILE: GetAllPageDirectoryRoutesQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageDirectoryRoutesQueryHandler
{
    public static IQuery GetAllPageDirectoryRoutesQuery(ISession session)
    {
        return session.CreateQuery(@"select distinct d
from PageDirectory d
left join fetch d.AccessRules");
    }
}
```

FILE: GetAllPageDirectoryRoutesQuery.hql | HqlQuery
```hql
select distinct d
from PageDirectory d
left join fetch d.AccessRules
```

FILE: GetAllPageGroupMicroSummariesQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupMicroSummariesQueryHandler
{
    public static IQuery GetAllPageGroupMicroSummariesQuery(ISession session)
    {
        return session.CreateQuery(@"select g.GroupName, g.PageGroupId, g.ParentGroupId
from PageGroup g
order by g.GroupName");
    }
}
```

FILE: GetAllPageGroupMicroSummariesQuery.hql | HqlQuery
```hql
select g.GroupName, g.PageGroupId, g.ParentGroupId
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
        return session.CreateQuery(@"select g, c, count(gi)
from PageGroup g
left join g.Creator c
left join g.PageGroupItems gi
group by g, c
order by g.GroupName");
    }
}
```

FILE: GetAllPageGroupSummariesQuery.hql | HqlQuery
```hql
select g, c, count(gi)
from PageGroup g
left join g.Creator c
left join g.PageGroupItems gi
group by g, c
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
        return session.CreateQuery(@"from PageTemplate p
where p.IsArchived = false
order by p.FileName");
    }
}
```

FILE: GetAllPageTemplateMicroSummariesQuery.hql | HqlQuery
```hql
from PageTemplate p
where p.IsArchived = false
order by p.FileName
```

FILE: GetPageAccessRuleSetDetailsByPageIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdQueryHandler
{
    public static IQuery GetPageAccessRuleSetDetailsByPageIdQuery(ISession session, int PageId)
    {
        return session.CreateQuery(@"select distinct p
from Page p
left join fetch p.AccessRules
where p.PageId = :PageId")
            .SetParameter("PageId", PageId);
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQuery.hql | HqlQuery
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
    public static IQuery GetPageAccessRuleSetDetailsByPageIdQuery_MapInheritedRules(ISession session, int pageDirectoryId)
    {
        return session.CreateQuery(@"select distinct c
from PageDirectoryClosure c
left join fetch c.AncestorPageDirectory a
left join fetch a.AccessRules
left join fetch a.PageDirectoryPath
where c.DescendantPageDirectoryId = :pageDirectoryId
  and exists (select r.PageDirectoryAccessRuleId from PageDirectoryAccessRule r where r.PageDirectoryId = a.PageDirectoryId)
order by c.Distance desc")
            .SetParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQuery_MapInheritedRules.hql | HqlQuery
```hql
select distinct c
from PageDirectoryClosure c
left join fetch c.AncestorPageDirectory a
left join fetch a.AccessRules
left join fetch a.PageDirectoryPath
where c.DescendantPageDirectoryId = :pageDirectoryId
  and exists (select r.PageDirectoryAccessRuleId from PageDirectoryAccessRule r where r.PageDirectoryId = a.PageDirectoryId)
order by c.Distance desc
```

FILE: GetPageDetailsByIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageDetailsByIdQueryHandler
{
    public static IQuery GetPageDetailsByIdQuery(ISession session, int PageId)
    {
        return session.CreateQuery(@"select distinct v
from PageVersion v
left join fetch v.Creator
left join fetch v.PageTemplate t
left join fetch v.Page p
left join fetch p.Creator
left join fetch v.OpenGraphImageAsset og
left join fetch og.Creator
where t.IsArchived = false
  and v.PageId = :PageId
order by v.WorkFlowStatusId asc, v.CreateDate desc")
            .SetParameter("PageId", PageId)
            .SetMaxResults(1);
    }
}
```

FILE: GetPageDetailsByIdQuery.hql | HqlQuery
```hql
select distinct v
from PageVersion v
left join fetch v.Creator
left join fetch v.PageTemplate t
left join fetch v.Page p
left join fetch p.Creator
left join fetch v.OpenGraphImageAsset og
left join fetch og.Creator
where t.IsArchived = false
  and v.PageId = :PageId
order by v.WorkFlowStatusId asc, v.CreateDate desc
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler
{
    public static IQuery GetPageDirectoryAccessDetailsByPageDirectoryIdQuery(ISession session, int PageDirectoryId)
    {
        return session.CreateQuery(@"select distinct d
from PageDirectory d
left join fetch d.AccessRules
where d.PageDirectoryId = :PageDirectoryId")
            .SetParameter("PageDirectoryId", PageDirectoryId);
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery.hql | HqlQuery
```hql
select distinct d
from PageDirectory d
left join fetch d.AccessRules
where d.PageDirectoryId = :PageDirectoryId
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery_MapInheritedRules.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_MapInheritedRules
{
    public static IQuery GetPageDirectoryAccessDetailsByPageDirectoryIdQuery_MapInheritedRules(ISession session, int pageDirectoryId)
    {
        return session.CreateQuery(@"select distinct c
from PageDirectoryClosure c
left join fetch c.AncestorPageDirectory a
left join fetch a.AccessRules
left join fetch a.PageDirectoryPath
where c.DescendantPageDirectoryId = :pageDirectoryId
  and c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
  and exists (select r.PageDirectoryAccessRuleId from PageDirectoryAccessRule r where r.PageDirectoryId = a.PageDirectoryId)
order by c.Distance desc")
            .SetParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery_MapInheritedRules.hql | HqlQuery
```hql
select distinct c
from PageDirectoryClosure c
left join fetch c.AncestorPageDirectory a
left join fetch a.AccessRules
left join fetch a.PageDirectoryPath
where c.DescendantPageDirectoryId = :pageDirectoryId
  and c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
  and exists (select r.PageDirectoryAccessRuleId from PageDirectoryAccessRule r where r.PageDirectoryId = a.PageDirectoryId)
order by c.Distance desc
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler
{
    public static IQuery GetPageDirectoryEntityMicroSummariesByIdRangeQuery(ISession session, IEnumerable<int> PageDirectoryIds)
    {
        return session.CreateQuery(@"select d.PageDirectoryId, coalesce(d.Name, d.UrlPath)
from PageDirectory d
where d.PageDirectoryId in (:PageDirectoryIds)")
            .SetParameterList("PageDirectoryIds", PageDirectoryIds);
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQuery.hql | HqlQuery
```hql
select d.PageDirectoryId, coalesce(d.Name, d.UrlPath)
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
        return session.CreateQuery(@"select d, c, count(p)
from PageDirectory d
left join d.Creator c
left join d.Pages p
group by d, c");
    }
}
```

FILE: GetPageDirectoryTreeQuery.hql | HqlQuery
```hql
select d, c, count(p)
from PageDirectory d
left join d.Creator c
left join d.Pages p
group by d, c
```

FILE: GetPageRegionDetailsByPageVersionIdQuery_GetPageVersionBlocksAsync.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRegionDetailsByPageVersionIdQueryHandler_GetPageVersionBlocksAsync
{
    public static IQuery GetPageRegionDetailsByPageVersionIdQuery_GetPageVersionBlocksAsync(ISession session, int PageVersionId)
    {
        return session.CreateQuery(@"from PageVersionBlock b
where b.PageBlockType.IsArchived = false
  and b.PageVersionId = :PageVersionId")
            .SetParameter("PageVersionId", PageVersionId);
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdQuery_GetPageVersionBlocksAsync.hql | HqlQuery
```hql
from PageVersionBlock b
where b.PageBlockType.IsArchived = false
  and b.PageVersionId = :PageVersionId
```

FILE: GetPageRenderDetailsByIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdQueryHandler
{
    public static IQuery GetPageRenderDetailsByIdQuery(ISession session, int PageId, int? PageVersionId)
    {
        return session.CreateQuery(@"select distinct v
from PageVersion v
left join fetch v.Page p
left join fetch v.OpenGraphImageAsset
left join fetch v.PageTemplate t
left join fetch t.PageTemplateRegions
where t.IsArchived = false
  and v.PageId = :PageId
  and v.PageVersionId = :PageVersionId")
            .SetParameter("PageId", PageId)
            .SetParameter("PageVersionId", PageVersionId!.Value);
    }
}
```

FILE: GetPageRenderDetailsByIdQuery.hql | HqlQuery
```hql
select distinct v
from PageVersion v
left join fetch v.Page p
left join fetch v.OpenGraphImageAsset
left join fetch v.PageTemplate t
left join fetch t.PageTemplateRegions
where t.IsArchived = false
  and v.PageId = :PageId
  and v.PageVersionId = :PageVersionId
```

FILE: GetPageRenderDetailsByIdQuery_GetPageBlocksAsync.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdQueryHandler_GetPageBlocksAsync
{
    public static IQuery GetPageRenderDetailsByIdQuery_GetPageBlocksAsync(ISession session, int pageVersionId)
    {
        return session.CreateQuery(@"from PageVersionBlock b
where b.PageBlockType.IsArchived = false
  and b.PageVersionId = :pageVersionId")
            .SetParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: GetPageRenderDetailsByIdQuery_GetPageBlocksAsync.hql | HqlQuery
```hql
from PageVersionBlock b
where b.PageBlockType.IsArchived = false
  and b.PageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdRangeQuery_GetPageBlocksAsync.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdRangeQueryHandler_GetPageBlocksAsync
{
    public static IQuery GetPageRenderDetailsByIdRangeQuery_GetPageBlocksAsync(ISession session, IEnumerable<int> versionIds)
    {
        return session.CreateQuery(@"from PageVersionBlock b
where b.PageBlockType.IsArchived = false
  and b.PageVersionId in (:versionIds)")
            .SetParameterList("versionIds", versionIds);
    }
}
```

FILE: GetPageRenderDetailsByIdRangeQuery_GetPageBlocksAsync.hql | HqlQuery
```hql
from PageVersionBlock b
where b.PageBlockType.IsArchived = false
  and b.PageVersionId in (:versionIds)
```

FILE: GetPageRenderSummaryByIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderSummaryByIdQueryHandler
{
    public static IQuery GetPageRenderSummaryByIdQuery(ISession session, int PageId, int? PageVersionId)
    {
        return session.CreateQuery(@"select distinct v
from PageVersion v
left join fetch v.OpenGraphImageAsset
where v.PageTemplate.IsArchived = false
  and v.PageId = :PageId
  and v.PageVersionId = :PageVersionId")
            .SetParameter("PageId", PageId)
            .SetParameter("PageVersionId", PageVersionId!.Value)
            .SetMaxResults(1);
    }
}
```

FILE: GetPageRenderSummaryByIdQuery.hql | HqlQuery
```hql
select distinct v
from PageVersion v
left join fetch v.OpenGraphImageAsset
where v.PageTemplate.IsArchived = false
  and v.PageId = :PageId
  and v.PageVersionId = :PageVersionId
```

FILE: GetPageRouteLookupQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler
{
    public static IQuery GetPageRouteLookupQuery(ISession session)
    {
        return session.CreateQuery(@"select distinct p
from Page p
left join fetch p.AccessRules");
    }
}
```

FILE: GetPageRouteLookupQuery.hql | HqlQuery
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
        return session.CreateQuery(@"select v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId
from PageVersion v
where v.PageTemplate.IsArchived = false");
    }
}
```

FILE: GetPageRouteLookupQuery_GetPageVersionsAsync.hql | HqlQuery
```hql
select v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId
from PageVersion v
where v.PageTemplate.IsArchived = false
```

FILE: GetPageRouteLookupQuery_GetPageTemplatesAsync.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler_GetPageTemplatesAsync
{
    public static IQuery GetPageRouteLookupQuery_GetPageTemplatesAsync(ISession session)
    {
        return session.CreateQuery(@"select t.PageTemplateId,
       max(case when r.IsCustomEntityRegion = false then 1 else 0 end),
       max(case when r.IsCustomEntityRegion = true then 1 else 0 end)
from PageTemplate t
left join t.PageTemplateRegions r
where t.IsArchived = false
group by t.PageTemplateId");
    }
}
```

FILE: GetPageRouteLookupQuery_GetPageTemplatesAsync.hql | HqlQuery
```hql
select t.PageTemplateId,
       max(case when r.IsCustomEntityRegion = false then 1 else 0 end),
       max(case when r.IsCustomEntityRegion = true then 1 else 0 end)
from PageTemplate t
left join t.PageTemplateRegions r
where t.IsArchived = false
group by t.PageTemplateId
```

FILE: GetPageRouteLookupQuery_GetAccessRulesAsync.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler_GetAccessRulesAsync
{
    public static IQuery GetPageRouteLookupQuery_GetAccessRulesAsync(ISession session)
    {
        return session.CreateQuery(@"from PageAccessRule r
order by r.UserAreaCode, r.RoleId");
    }
}
```

FILE: GetPageRouteLookupQuery_GetAccessRulesAsync.hql | HqlQuery
```hql
from PageAccessRule r
order by r.UserAreaCode, r.RoleId
```

FILE: GetPageSummariesByIdRangeQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageSummariesByIdRangeQueryHandler
{
    public static IQuery GetPageSummariesByIdRangeQuery(ISession session, IEnumerable<int> PageIds)
    {
        return session.CreateQuery(@"select distinct p
from PagePublishStatusQuery q
join q.Page p
left join fetch p.Creator
where q.PublishStatusQueryId = 1
  and q.PageVersion.PageTemplate.IsArchived = false
  and q.PageId in (:PageIds)")
            .SetParameterList("PageIds", PageIds);
    }
}
```

FILE: GetPageSummariesByIdRangeQuery.hql | HqlQuery
```hql
select distinct p
from PagePublishStatusQuery q
join q.Page p
left join fetch p.Creator
where q.PublishStatusQueryId = 1
  and q.PageVersion.PageTemplate.IsArchived = false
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
        return session.CreateQuery(@"select distinct t
from PageTemplate t
left join fetch t.PageTemplateRegions
where t.PageTemplateId = :PageTemplateId")
            .SetParameter("PageTemplateId", PageTemplateId);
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
    public static IQuery GetPageVersionBlockEntityMicroSummariesByIdRangeQuery(ISession session, IEnumerable<int> PageVersionBlockIds)
    {
        return session.CreateQuery(@"select b.PageVersionBlockId,
       pv.PageId,
       pv.Title,
       case when size(pv.PagePublishStatusQueries) = 0 then 1 else 0 end
from PageVersionBlock b
join b.PageVersion pv
where b.PageBlockType.IsArchived = false
  and b.PageVersionBlockId in (:PageVersionBlockIds)")
            .SetParameterList("PageVersionBlockIds", PageVersionBlockIds);
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQuery.hql | HqlQuery
```hql
select b.PageVersionBlockId,
       pv.PageId,
       pv.Title,
       case when size(pv.PagePublishStatusQueries) = 0 then 1 else 0 end
from PageVersionBlock b
join b.PageVersion pv
where b.PageBlockType.IsArchived = false
  and b.PageVersionBlockId in (:PageVersionBlockIds)
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdQueryHandler
{
    public static IQuery GetPageVersionBlockRenderDetailsByIdQuery(ISession session, int PageVersionBlockId)
    {
        return session.CreateQuery(@"select b, b.PageBlockType.FileName
from PageVersionBlock b
where b.PageBlockType.IsArchived = false
  and b.PageVersionBlockId = :PageVersionBlockId")
            .SetParameter("PageVersionBlockId", PageVersionBlockId)
            .SetMaxResults(1);
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery.hql | HqlQuery
```hql
select b, b.PageBlockType.FileName
from PageVersionBlock b
where b.PageBlockType.IsArchived = false
  and b.PageVersionBlockId = :PageVersionBlockId
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery_GetOrderedBlockIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIds
{
    public static IQuery GetPageVersionBlockRenderDetailsByIdQuery_GetOrderedBlockIds(ISession session, PageVersionBlock pageVersionBlock)
    {
        return session.CreateQuery(@"select b.PageVersionBlockId
from PageVersionBlock b
where b.PageBlockType.IsArchived = false
  and b.PageVersionId = :PageVersionId
  and b.PageTemplateRegionId = :PageTemplateRegionId
order by b.Ordering")
            .SetParameter("PageVersionId", pageVersionBlock.PageVersionId)
            .SetParameter("PageTemplateRegionId", pageVersionBlock.PageTemplateRegionId);
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery_GetOrderedBlockIds.hql | HqlQuery
```hql
select b.PageVersionBlockId
from PageVersionBlock b
where b.PageBlockType.IsArchived = false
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
    public static IQuery GetPageVersionEntityMicroSummariesByIdRangeQuery(ISession session, IEnumerable<int> PageVersionIds)
    {
        return session.CreateQuery(@"select v.PageVersionId,
       v.PageId,
       v.Title,
       case when size(v.PagePublishStatusQueries) = 0 then 1 else 0 end
from PageVersion v
where v.PageVersionId in (:PageVersionIds)")
            .SetParameterList("PageVersionIds", PageVersionIds);
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQuery.hql | HqlQuery
```hql
select v.PageVersionId,
       v.PageId,
       v.Title,
       case when size(v.PagePublishStatusQueries) = 0 then 1 else 0 end
from PageVersion v
where v.PageVersionId in (:PageVersionIds)
```

FILE: GetPageVersionSummariesByPageIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionSummariesByPageIdQueryHandler
{
    public static IQuery GetPageVersionSummariesByPageIdQuery(ISession session, int PageId)
    {
        return session.CreateQuery(@"from PageVersion v
left join fetch v.Creator
left join fetch v.PageTemplate t
left join fetch v.OpenGraphImageAsset
where t.IsArchived = false
  and v.PageId = :PageId
order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc, v.CreateDate desc")
            .SetParameter("PageId", PageId);
    }
}
```

FILE: GetPageVersionSummariesByPageIdQuery.hql | HqlQuery
```hql
from PageVersion v
left join fetch v.Creator
left join fetch v.PageTemplate t
left join fetch v.OpenGraphImageAsset
where t.IsArchived = false
  and v.PageId = :PageId
order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc, v.CreateDate desc
```

FILE: GetRoleDetailsByRoleCodeQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetRoleDetailsByRoleCodeQueryHandler
{
    public static IQuery GetRoleDetailsByRoleCodeQuery(ISession session)
    {
        return session.CreateQuery(@"select r.RoleCode, r.RoleId
from Role r
where r.RoleCode is not null");
    }
}
```

FILE: GetRoleDetailsByRoleCodeQuery.hql | HqlQuery
```hql
select r.RoleCode, r.RoleId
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
        return session.CreateQuery(@"select u.Email, u.FirstName, u.LastName
from User u
where u.IsSystemAccount = false
  and u.DeletedDate is null
  and u.DeactivatedDate is null
  and u.UserId = :userId")
            .SetParameter("userId", userId)
            .SetMaxResults(1);
    }
}
```

FILE: GetUpdateCurrentUserCommandByIdQuery.hql | HqlQuery
```hql
select u.Email, u.FirstName, u.LastName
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
        return session.CreateQuery(@"select distinct p
from Page p
left join fetch p.AccessRules
where p.PageId = :Id")
            .SetParameter("Id", Id);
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
        return session.CreateQuery(@"select distinct p
from Page p
left join fetch p.PageTags pt
left join fetch pt.Tag
where p.PageId = :Id")
            .SetParameter("Id", Id);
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
        return session.CreateQuery(@"select distinct d
from PageDirectory d
left join fetch d.AccessRules
where d.PageDirectoryId = :Id")
            .SetParameter("Id", Id);
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery.hql | HqlQuery
```hql
select distinct d
from PageDirectory d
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
        return session.CreateQuery(@"from PageDirectory d
where d.PageDirectoryId = :Id")
            .SetParameter("Id", Id)
            .SetMaxResults(1);
    }
}
```

FILE: GetUpdatePageDirectoryCommandByIdQuery.hql | HqlQuery
```hql
from PageDirectory d
where d.PageDirectoryId = :Id
```

FILE: GetUpdatePageDraftVersionCommandByIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDraftVersionCommandByIdQueryHandler
{
    public static IQuery GetUpdatePageDraftVersionCommandByIdQuery(ISession session, int Id)
    {
        return session.CreateQuery(@"select v.MetaDescription,
       v.OpenGraphDescription,
       v.OpenGraphImageId,
       v.OpenGraphTitle,
       v.PageId,
       case when v.ExcludeFromSitemap = false then true else false end,
       v.Title
from PageVersion v
where v.PageTemplate.IsArchived = false
  and v.PageId = :Id
  and v.WorkFlowStatusId = 1")
            .SetParameter("Id", Id)
            .SetMaxResults(1);
    }
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQuery.hql | HqlQuery
```hql
select v.MetaDescription,
       v.OpenGraphDescription,
       v.OpenGraphImageId,
       v.OpenGraphTitle,
       v.PageId,
       case when v.ExcludeFromSitemap = false then true else false end,
       v.Title
from PageVersion v
where v.PageTemplate.IsArchived = false
  and v.PageId = :Id
  and v.WorkFlowStatusId = 1
```

FILE: GetUpdatePageVersionBlockCommandByIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageVersionBlockCommandByIdQueryHandler
{
    public static IQuery GetUpdatePageVersionBlockCommandByIdQuery(ISession session, int Id)
    {
        return session.CreateQuery(@"select b, b.PageBlockType.FileName
from PageVersionBlock b
where b.PageVersionBlockId = :Id")
            .SetParameter("Id", Id)
            .SetMaxResults(1);
    }
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQuery.hql | HqlQuery
```hql
select b, b.PageBlockType.FileName
from PageVersionBlock b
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
        return session.CreateQuery(@"from User u
where u.DeletedDate is null
  and u.IsSystemAccount = false
  and u.UserId = :Id")
            .SetParameter("Id", Id)
            .SetMaxResults(1);
    }
}
```

FILE: GetUpdateUserCommandByIdQuery.hql | HqlQuery
```hql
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
        return session.CreateQuery(@"select distinct u
from User u
left join fetch u.Creator
left join fetch u.Role
where u.UserId = :UserId")
            .SetParameter("UserId", UserId)
            .SetMaxResults(1);
    }
}
```

FILE: GetUserDetailsByIdQuery.hql | HqlQuery
```hql
select distinct u
from User u
left join fetch u.Creator
left join fetch u.Role
where u.UserId = :UserId
```

FILE: GetUserMicroSummaryByEmailQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByEmailQueryHandler
{
    public static IQuery GetUserMicroSummaryByEmailQuery(ISession session, string userAreaCode, string email)
    {
        return session.CreateQuery(@"from User u
where u.UserAreaCode = :userAreaCode
  and u.Email = :email")
            .SetParameter("userAreaCode", userAreaCode)
            .SetParameter("email", email)
            .SetMaxResults(1);
    }
}
```

FILE: GetUserMicroSummaryByEmailQuery.hql | HqlQuery
```hql
from User u
where u.UserAreaCode = :userAreaCode
  and u.Email = :email
```

FILE: GetUserMicroSummaryByUsernameQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByUsernameQueryHandler
{
    public static IQuery GetUserMicroSummaryByUsernameQuery(ISession session, string userAreaCode, string uniqueUsername)
    {
        return session.CreateQuery(@"from User u
where u.UserAreaCode = :userAreaCode
  and u.UniqueUsername = :uniqueUsername")
            .SetParameter("userAreaCode", userAreaCode)
            .SetParameter("uniqueUsername", uniqueUsername)
            .SetMaxResults(1);
    }
}
```

FILE: GetUserMicroSummaryByUsernameQuery.hql | HqlQuery
```hql
from User u
where u.UserAreaCode = :userAreaCode
  and u.UniqueUsername = :uniqueUsername
```

FILE: GetUserMicroSummaryByIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByIdQueryHandler
{
    public static IQuery GetUserMicroSummaryByIdQuery(ISession session, int UserId)
    {
        return session.CreateQuery(@"from User u
where u.UserId = :UserId")
            .SetParameter("UserId", UserId)
            .SetMaxResults(1);
    }
}
```

FILE: GetUserMicroSummaryByIdQuery.hql | HqlQuery
```hql
from User u
where u.UserId = :UserId
```

FILE: GetUserSummaryByIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserSummaryByIdQueryHandler
{
    public static IQuery GetUserSummaryByIdQuery(ISession session, int UserId)
    {
        return session.CreateQuery(@"select distinct u
from User u
left join fetch u.Role
left join fetch u.Creator
where u.UserId = :UserId")
            .SetParameter("UserId", UserId)
            .SetMaxResults(1);
    }
}
```

FILE: GetUserSummaryByIdQuery.hql | HqlQuery
```hql
select distinct u
from User u
left join fetch u.Role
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
        return session.CreateQuery(@"select u.Email
from User u
where u.UserId = :userId")
            .SetParameter("userId", userId)
            .SetMaxResults(1);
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
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input contains several intentionally omitted or commented-out EF query bodies (for example GetRegionsAsync in GetPageRegionDetailsByPageVersionIdQueryHandler, the non-specific-version branch in GetPageRenderDetailsByIdQueryHandler and GetPageRenderSummaryByIdQueryHandler, GetPagesAsync in GetPageRenderDetailsByIdRangeQueryHandler, and the page count in GetPageTemplateDetailsByIdQueryHandler). No query file was produced for a query whose body is absent.",
    "WorkFlowStatus values were taken as Draft = 1 and Published = 2, and PublishStatusQuery.Latest was taken as 1, because the enum definitions are not part of the input.",
    "Where the EF code normalized or uniquified email addresses or usernames before querying, the NHibernate query takes the already-normalized/uniquified value as its parameter, because those domain services are outside the supplied data-access code.",
    "Queries that EF executed with SingleOrDefault, FirstOrDefault, or Single used SetMaxResults(1) where appropriate; collection fetches were not combined with SetMaxResults so that all collection rows remain loadable, and omitted collection fetches are loaded lazily by the mapped collection.",
    "For projections whose destination types are not part of the input, the HQL selects the corresponding scalar columns; constant values supplied from repositories outside the database were not included.",
    "Where a handler had more than one executable EF query, unique method and file names were formed by appending the original private query method name to the source query name.",
    "The mapping uses one HBM document for all entity classes, quotes the reserved table name User, maps foreign-key scalar properties alongside read-only many-to-one associations, and uses assigned generators for composite and shared primary keys."
  ]
}
```