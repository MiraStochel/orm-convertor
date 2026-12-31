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
    public virtual ICollection<ImageAssetGroupItem> ImageAssetGroupItems { get; set; } = new List<ImageAssetGroupItem>();
    public virtual ICollection<ImageAssetTag> ImageAssetTags { get; set; } = new List<ImageAssetTag>();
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

FILE: Cofoundry.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2"
                   namespace="Cofoundry.Domain.Data"
                   default-lazy="true">

  <class name="EmailDomain" table="[{{schema}}].[EmailDomain]">
    <id name="EmailDomainId" type="Int32">
      <column name="EmailDomainId" />
      <generator class="identity" />
    </id>
    <property name="Name" type="String" length="255" not-null="true" />
    <property name="NameHash" type="Binary" length="32" not-null="true" />
    <property name="CreateDate" type="DateTime" not-null="true" />
    <bag name="Users" inverse="true" lazy="true">
      <key column="EmailDomainId" />
      <one-to-many class="User" />
    </bag>
  </class>

  <class name="User" table="[{{schema}}].[User]">
    <id name="UserId" type="Int32">
      <column name="UserId" />
      <generator class="identity" />
    </id>
    <property name="FirstName" type="String" length="32" />
    <property name="LastName" type="String" length="32" />
    <property name="DisplayName" type="String" length="150" />
    <property name="Email" type="String" length="150" />
    <property name="UniqueEmail" type="String" length="150" />
    <property name="Username" type="String" length="150" not-null="true" />
    <property name="UniqueUsername" type="String" length="150" not-null="true" />
    <property name="EmailDomainId" type="Int32" />
    <property name="Password" type="String" />
    <property name="PasswordHashVersion" type="Int32" />
    <property name="SecurityStamp" type="String" not-null="true" />
    <property name="DeletedDate" type="DateTime" />
    <property name="DeactivatedDate" type="DateTime" />
    <property name="LastPasswordChangeDate" type="DateTime" not-null="true" />
    <property name="LastSignInDate" type="DateTime" />
    <property name="PreviousSignInDate" type="DateTime" />
    <property name="RequirePasswordChange" type="Boolean" not-null="true" />
    <property name="RoleId" type="Int32" not-null="true" />
    <property name="UserAreaCode" type="AnsiString" length="3" not-null="true" />
    <property name="IsSystemAccount" type="Boolean" />
    <property name="AccountVerifiedDate" type="DateTime" />
    <property name="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" type="Int32" />
    <many-to-one name="EmailDomain" class="EmailDomain" column="EmailDomainId" insert="false" update="false" />
    <many-to-one name="Role" class="Role" column="RoleId" insert="false" update="false" />
    <many-to-one name="UserArea" class="UserArea" column="UserAreaCode" insert="false" update="false" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="UserArea" table="[{{schema}}].[UserArea]">
    <id name="UserAreaCode" type="AnsiString" length="3">
      <column name="UserAreaCode" />
      <generator class="assigned" />
    </id>
    <property name="Name" type="String" length="20" />
    <bag name="Users" inverse="true" lazy="true">
      <key column="UserAreaCode" />
      <one-to-many class="User" />
    </bag>
    <bag name="PageAccessRules" inverse="true" lazy="true">
      <key column="UserAreaCode" />
      <one-to-many class="PageAccessRule" />
    </bag>
    <bag name="PageDirectoryAccessRules" inverse="true" lazy="true">
      <key column="UserAreaCode" />
      <one-to-many class="PageDirectoryAccessRule" />
    </bag>
  </class>

  <class name="Role" table="[{{schema}}].[Role]">
    <id name="RoleId" type="Int32">
      <column name="RoleId" />
      <generator class="identity" />
    </id>
    <property name="Title" type="String" length="50" not-null="true" />
    <property name="RoleCode" type="AnsiString" length="3" />
    <property name="UserAreaCode" type="AnsiString" length="3" not-null="true" />
    <many-to-one name="UserArea" class="UserArea" column="UserAreaCode" insert="false" update="false" />
    <bag name="RolePermissions" inverse="true" lazy="true">
      <key column="RoleId" />
      <one-to-many class="RolePermission" />
    </bag>
    <bag name="PageAccessRules" inverse="true" lazy="true">
      <key column="RoleId" />
      <one-to-many class="PageAccessRule" />
    </bag>
    <bag name="PageDirectoryAccessRules" inverse="true" lazy="true">
      <key column="RoleId" />
      <one-to-many class="PageDirectoryAccessRule" />
    </bag>
  </class>

  <class name="Permission" table="[{{schema}}].[Permission]">
    <id name="PermissionId" type="Int32">
      <column name="PermissionId" />
      <generator class="identity" />
    </id>
    <property name="EntityDefinitionCode" type="AnsiString" length="6" />
    <property name="PermissionCode" type="AnsiString" length="6" not-null="true" />
    <bag name="RolePermissions" inverse="true" lazy="true">
      <key column="PermissionId" />
      <one-to-many class="RolePermission" />
    </bag>
  </class>

  <class name="RolePermission" table="[{{schema}}].[RolePermission]">
    <composite-id>
      <key-property name="RoleId" type="Int32" column="RoleId" />
      <key-property name="PermissionId" type="Int32" column="PermissionId" />
    </composite-id>
    <many-to-one name="Role" class="Role" column="RoleId" insert="false" update="false" />
    <many-to-one name="Permission" class="Permission" column="PermissionId" insert="false" update="false" />
  </class>

  <class name="Locale" table="[{{schema}}].[Locale]">
    <id name="LocaleId" type="Int32">
      <column name="LocaleId" />
      <generator class="identity" />
    </id>
    <property name="ParentLocaleId" type="Int32" />
    <property name="IETFLanguageTag" type="String" length="16" not-null="true" />
    <property name="LocaleName" type="String" length="64" not-null="true" />
    <property name="IsActive" type="Boolean" not-null="true" />
    <many-to-one name="ParentLocale" class="Locale" column="ParentLocaleId" insert="false" update="false" />
    <bag name="ChildLocales" inverse="true" lazy="true">
      <key column="ParentLocaleId" />
      <one-to-many class="Locale" />
    </bag>
  </class>

  <class name="Tag" table="[{{schema}}].[Tag]">
    <id name="TagId" type="Int32">
      <column name="TagId" />
      <generator class="identity" />
    </id>
    <property name="TagText" type="String" length="32" not-null="true" />
    <property name="CreateDate" type="DateTime" not-null="true" />
  </class>

  <class name="ImageAsset" table="[{{schema}}].[ImageAsset]">
    <id name="ImageAssetId" type="Int32">
      <column name="ImageAssetId" />
      <generator class="identity" />
    </id>
    <property name="FileName" type="String" length="130" not-null="true" />
    <property name="WidthInPixels" type="Int32" not-null="true" />
    <property name="HeightInPixels" type="Int32" not-null="true" />
    <property name="FileExtension" type="String" length="30" not-null="true" />
    <property name="FileSizeInBytes" type="Int64" not-null="true" />
    <property name="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" type="Int32" not-null="true" />
    <property name="UpdateDate" type="DateTime" not-null="true" />
    <property name="DefaultAnchorLocation" type="Int32" column="ImageCropAnchorLocationId" />
    <property name="UpdaterId" type="Int32" not-null="true" />
    <property name="Title" type="String" length="130" not-null="true" />
    <property name="FileUpdateDate" type="DateTime" not-null="true" />
    <property name="FileNameOnDisk" type="AnsiString" length="50" not-null="true" />
    <property name="VerificationToken" type="AnsiString" length="6" not-null="true" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
    <many-to-one name="Updater" class="User" column="UpdaterId" insert="false" update="false" />
    <bag name="ImageAssetGroupItems" inverse="true" lazy="true">
      <key column="ImageAssetId" />
      <one-to-many class="ImageAssetGroupItem" />
    </bag>
    <bag name="ImageAssetTags" inverse="true" lazy="true">
      <key column="ImageAssetId" />
      <one-to-many class="ImageAssetTag" />
    </bag>
  </class>

  <class name="ImageAssetTag" table="[{{schema}}].[ImageAssetTag]">
    <composite-id>
      <key-property name="ImageAssetId" type="Int32" column="ImageAssetId" />
      <key-property name="TagId" type="Int32" column="TagId" />
    </composite-id>
    <many-to-one name="ImageAsset" class="ImageAsset" column="ImageAssetId" insert="false" update="false" />
    <many-to-one name="Tag" class="Tag" column="TagId" insert="false" update="false" />
    <property name="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" type="Int32" not-null="true" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="ImageAssetGroup" table="[{{schema}}].[ImageAssetGroup]">
    <id name="ImageAssetGroupId" type="Int32">
      <column name="ImageAssetGroupId" />
      <generator class="identity" />
    </id>
    <property name="GroupName" type="String" length="64" not-null="true" />
    <property name="ParentImageAssetGroupId" type="Int32" />
    <property name="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" type="Int32" not-null="true" />
    <many-to-one name="ParentImageAssetGroup" class="ImageAssetGroup" column="ParentImageAssetGroupId" insert="false" update="false" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
    <bag name="ImageAssetGroupItems" inverse="true" lazy="true">
      <key column="ImageAssetGroupId" />
      <one-to-many class="ImageAssetGroupItem" />
    </bag>
    <bag name="ChildImageAssetGroups" inverse="true" lazy="true">
      <key column="ParentImageAssetGroupId" />
      <one-to-many class="ImageAssetGroup" />
    </bag>
  </class>

  <class name="ImageAssetGroupItem" table="[{{schema}}].[ImageAssetGroupItem]">
    <composite-id>
      <key-property name="ImageAssetId" type="Int32" column="ImageAssetId" />
      <key-property name="ImageAssetGroupId" type="Int32" column="ImageAssetGroupId" />
    </composite-id>
    <many-to-one name="ImageAsset" class="ImageAsset" column="ImageAssetId" insert="false" update="false" />
    <many-to-one name="ImageAssetGroup" class="ImageAssetGroup" column="ImageAssetGroupId" insert="false" update="false" />
    <property name="Ordering" type="Int32" not-null="true" />
    <property name="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" type="Int32" not-null="true" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="PageDirectory" table="[{{schema}}].[PageDirectory]">
    <id name="PageDirectoryId" type="Int32">
      <column name="PageDirectoryId" />
      <generator class="identity" />
    </id>
    <property name="ParentPageDirectoryId" type="Int32" />
    <property name="Name" type="String" length="200" />
    <property name="UrlPath" type="String" length="200" not-null="true" />
    <property name="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" type="Int32" not-null="true" />
    <property name="AccessRuleViolationActionId" type="Int32" />
    <property name="UserAreaCodeForSignInRedirect" type="AnsiString" length="3" />
    <many-to-one name="ParentPageDirectory" class="PageDirectory" column="ParentPageDirectoryId" insert="false" update="false" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
    <many-to-one name="UserAreaForSignInRedirect" class="UserArea" column="UserAreaCodeForSignInRedirect" insert="false" update="false" />
    <one-to-one name="PageDirectoryPath" class="PageDirectoryPath" />
    <bag name="Pages" inverse="true" lazy="true">
      <key column="PageDirectoryId" />
      <one-to-many class="Page" />
    </bag>
    <bag name="ChildPageDirectories" inverse="true" lazy="true">
      <key column="ParentPageDirectoryId" />
      <one-to-many class="PageDirectory" />
    </bag>
    <bag name="PageDirectoryLocales" inverse="true" lazy="true">
      <key column="PageDirectoryId" />
      <one-to-many class="PageDirectoryLocale" />
    </bag>
    <bag name="AccessRules" inverse="true" lazy="true">
      <key column="PageDirectoryId" />
      <one-to-many class="PageDirectoryAccessRule" />
    </bag>
    <bag name="AncestorPageDirectories" inverse="true" lazy="true">
      <key column="DescendantPageDirectoryId" />
      <one-to-many class="PageDirectoryClosure" />
    </bag>
    <bag name="DescendantPageDirectories" inverse="true" lazy="true">
      <key column="AncestorPageDirectoryId" />
      <one-to-many class="PageDirectoryClosure" />
    </bag>
  </class>

  <class name="PageDirectoryPath" table="[{{schema}}].[PageDirectoryPath]">
    <id name="PageDirectoryId" type="Int32">
      <column name="PageDirectoryId" />
      <generator class="assigned" />
    </id>
    <property name="Depth" type="Int32" not-null="true" />
    <property name="FullUrlPath" type="String" not-null="true" />
    <many-to-one name="PageDirectory" class="PageDirectory" column="PageDirectoryId" insert="false" update="false" />
  </class>

  <class name="PageDirectoryClosure" table="[{{schema}}].[PageDirectoryClosure]">
    <composite-id>
      <key-property name="AncestorPageDirectoryId" type="Int32" column="AncestorPageDirectoryId" />
      <key-property name="DescendantPageDirectoryId" type="Int32" column="DescendantPageDirectoryId" />
    </composite-id>
    <many-to-one name="AncestorPageDirectory" class="PageDirectory" column="AncestorPageDirectoryId" insert="false" update="false" />
    <many-to-one name="DescendantPageDirectory" class="PageDirectory" column="DescendantPageDirectoryId" insert="false" update="false" />
    <property name="Distance" type="Int32" not-null="true" />
  </class>

  <class name="PageDirectoryLocale" table="[{{schema}}].[PageDirectoryLocale]">
    <id name="PageDirectoryLocaleId" type="Int32">
      <column name="PageDirectoryLocaleId" />
      <generator class="identity" />
    </id>
    <property name="PageDirectoryId" type="Int32" not-null="true" />
    <property name="LocaleId" type="Int32" not-null="true" />
    <property name="UrlPath" type="String" length="64" not-null="true" />
    <property name="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" type="Int32" not-null="true" />
    <many-to-one name="PageDirectory" class="PageDirectory" column="PageDirectoryId" insert="false" update="false" />
    <many-to-one name="Locale" class="Locale" column="LocaleId" insert="false" update="false" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="PageDirectoryAccessRule" table="[{{schema}}].[PageDirectoryAccessRule]">
    <id name="PageDirectoryAccessRuleId" type="Int32">
      <column name="PageDirectoryAccessRuleId" />
      <generator class="identity" />
    </id>
    <property name="PageDirectoryId" type="Int32" not-null="true" />
    <property name="UserAreaCode" type="AnsiString" length="3" not-null="true" />
    <property name="RoleId" type="Int32" />
    <property name="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" type="Int32" not-null="true" />
    <many-to-one name="PageDirectory" class="PageDirectory" column="PageDirectoryId" insert="false" update="false" />
    <many-to-one name="UserArea" class="UserArea" column="UserAreaCode" insert="false" update="false" />
    <many-to-one name="Role" class="Role" column="RoleId" insert="false" update="false" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="PageTemplate" table="[{{schema}}].[PageTemplate]">
    <id name="PageTemplateId" type="Int32">
      <column name="PageTemplateId" />
      <generator class="identity" />
    </id>
    <property name="FileName" type="String" length="100" not-null="true" />
    <property name="Description" type="String" />
    <property name="CreateDate" type="DateTime" not-null="true" />
    <property name="FullPath" type="String" length="400" not-null="true" />
    <property name="Name" type="String" length="100" not-null="true" />
    <property name="CustomEntityDefinitionCode" type="AnsiString" length="6" />
    <property name="CustomEntityModelType" type="String" length="400" />
    <property name="PageTypeId" type="Int32" not-null="true" />
    <property name="IsArchived" type="Boolean" not-null="true" />
    <property name="UpdateDate" type="DateTime" not-null="true" />
    <bag name="PageTemplateRegions" inverse="true" lazy="true">
      <key column="PageTemplateId" />
      <one-to-many class="PageTemplateRegion" />
    </bag>
    <bag name="PageVersions" inverse="true" lazy="true">
      <key column="PageTemplateId" />
      <one-to-many class="PageVersion" />
    </bag>
  </class>

  <class name="PageTemplateRegion" table="[{{schema}}].[PageTemplateRegion]">
    <id name="PageTemplateRegionId" type="Int32">
      <column name="PageTemplateRegionId" />
      <generator class="identity" />
    </id>
    <property name="PageTemplateId" type="Int32" not-null="true" />
    <property name="Name" type="String" length="50" not-null="true" />
    <property name="CreateDate" type="DateTime" not-null="true" />
    <property name="IsCustomEntityRegion" type="Boolean" not-null="true" />
    <property name="UpdateDate" type="DateTime" not-null="true" />
    <many-to-one name="PageTemplate" class="PageTemplate" column="PageTemplateId" insert="false" update="false" />
    <bag name="PageVersionBlocks" inverse="true" lazy="true">
      <key column="PageTemplateRegionId" />
      <one-to-many class="PageVersionBlock" />
    </bag>
  </class>

  <class name="PageBlockType" table="[{{schema}}].[PageBlockType]">
    <id name="PageBlockTypeId" type="Int32">
      <column name="PageBlockTypeId" />
      <generator class="identity" />
    </id>
    <property name="Name" type="String" length="50" not-null="true" />
    <property name="Description" type="String" />
    <property name="FileName" type="String" length="50" not-null="true" />
    <property name="CreateDate" type="DateTime" not-null="true" />
    <property name="IsArchived" type="Boolean" not-null="true" />
    <property name="UpdateDate" type="DateTime" not-null="true" />
    <bag name="PageBlockTemplates" inverse="true" lazy="true">
      <key column="PageBlockTypeId" />
      <one-to-many class="PageBlockTypeTemplate" />
    </bag>
    <bag name="PageVersionBlocks" inverse="true" lazy="true">
      <key column="PageBlockTypeId" />
      <one-to-many class="PageVersionBlock" />
    </bag>
  </class>

  <class name="PageBlockTypeTemplate" table="[{{schema}}].[PageBlockTypeTemplate]">
    <id name="PageBlockTypeTemplateId" type="Int32">
      <column name="PageBlockTypeTemplateId" />
      <generator class="identity" />
    </id>
    <property name="PageBlockTypeId" type="Int32" not-null="true" />
    <property name="Name" type="String" length="50" not-null="true" />
    <property name="FileName" type="String" length="50" not-null="true" />
    <property name="CreateDate" type="DateTime" not-null="true" />
    <property name="Description" type="String" />
    <many-to-one name="PageBlockType" class="PageBlockType" column="PageBlockTypeId" insert="false" update="false" />
  </class>

  <class name="Page" table="[{{schema}}].[Page]">
    <id name="PageId" type="Int32">
      <column name="PageId" />
      <generator class="identity" />
    </id>
    <property name="PageDirectoryId" type="Int32" not-null="true" />
    <property name="LocaleId" type="Int32" />
    <property name="UrlPath" type="String" length="200" not-null="true" />
    <property name="PageTypeId" type="Int32" not-null="true" />
    <property name="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" type="Int32" not-null="true" />
    <property name="CustomEntityDefinitionCode" type="AnsiString" length="6" />
    <property name="PublishStatusCode" type="AnsiString" length="1" not-null="true" />
    <property name="PublishDate" type="DateTime" />
    <property name="AccessRuleViolationActionId" type="Int32" not-null="true" />
    <property name="UserAreaCodeForSignInRedirect" type="AnsiString" length="3" />
    <property name="LastPublishDate" type="DateTime" />
    <many-to-one name="PageDirectory" class="PageDirectory" column="PageDirectoryId" insert="false" update="false" />
    <many-to-one name="Locale" class="Locale" column="LocaleId" insert="false" update="false" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
    <many-to-one name="UserAreaForSignInRedirect" class="UserArea" column="UserAreaCodeForSignInRedirect" insert="false" update="false" />
    <bag name="PageGroupItems" inverse="true" lazy="true">
      <key column="PageId" />
      <one-to-many class="PageGroupItem" />
    </bag>
    <bag name="PageTags" inverse="true" lazy="true">
      <key column="PageId" />
      <one-to-many class="PageTag" />
    </bag>
    <bag name="PageVersions" inverse="true" lazy="true">
      <key column="PageId" />
      <one-to-many class="PageVersion" />
    </bag>
    <bag name="PagePublishStatusQueries" inverse="true" lazy="true">
      <key column="PageId" />
      <one-to-many class="PagePublishStatusQuery" />
    </bag>
    <bag name="AccessRules" inverse="true" lazy="true">
      <key column="PageId" />
      <one-to-many class="PageAccessRule" />
    </bag>
  </class>

  <class name="PageTag" table="[{{schema}}].[PageTag]">
    <composite-id>
      <key-property name="PageId" type="Int32" column="PageId" />
      <key-property name="TagId" type="Int32" column="TagId" />
    </composite-id>
    <many-to-one name="Page" class="Page" column="PageId" insert="false" update="false" />
    <many-to-one name="Tag" class="Tag" column="TagId" insert="false" update="false" />
    <property name="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" type="Int32" not-null="true" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="PageGroup" table="[{{schema}}].[PageGroup]">
    <id name="PageGroupId" type="Int32">
      <column name="PageGroupId" />
      <generator class="identity" />
    </id>
    <property name="GroupName" type="String" length="64" not-null="true" />
    <property name="ParentGroupId" type="Int32" column="ParentPageGroupId" />
    <property name="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" type="Int32" not-null="true" />
    <many-to-one name="ParentPageGroup" class="PageGroup" column="ParentPageGroupId" insert="false" update="false" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
    <bag name="PageGroupItems" inverse="true" lazy="true">
      <key column="PageGroupId" />
      <one-to-many class="PageGroupItem" />
    </bag>
    <bag name="ChildPageGroups" inverse="true" lazy="true">
      <key column="ParentPageGroupId" />
      <one-to-many class="PageGroup" />
    </bag>
  </class>

  <class name="PageGroupItem" table="[{{schema}}].[PageGroupItem]">
    <composite-id>
      <key-property name="PageId" type="Int32" column="PageId" />
      <key-property name="PageGroupId" type="Int32" column="PageGroupId" />
    </composite-id>
    <many-to-one name="Page" class="Page" column="PageId" insert="false" update="false" />
    <many-to-one name="PageGroup" class="PageGroup" column="PageGroupId" insert="false" update="false" />
    <property name="Ordering" type="Int32" not-null="true" />
    <property name="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" type="Int32" not-null="true" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="PageAccessRule" table="[{{schema}}].[PageAccessRule]">
    <id name="PageAccessRuleId" type="Int32">
      <column name="PageAccessRuleId" />
      <generator class="identity" />
    </id>
    <property name="PageId" type="Int32" not-null="true" />
    <property name="UserAreaCode" type="AnsiString" length="3" not-null="true" />
    <property name="RoleId" type="Int32" />
    <property name="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" type="Int32" not-null="true" />
    <many-to-one name="Page" class="Page" column="PageId" insert="false" update="false" />
    <many-to-one name="UserArea" class="UserArea" column="UserAreaCode" insert="false" update="false" />
    <many-to-one name="Role" class="Role" column="RoleId" insert="false" update="false" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="PageVersion" table="[{{schema}}].[PageVersion]">
    <id name="PageVersionId" type="Int32">
      <column name="PageVersionId" />
      <generator class="identity" />
    </id>
    <property name="PageId" type="Int32" not-null="true" />
    <property name="PageTemplateId" type="Int32" not-null="true" />
    <property name="Title" type="String" length="300" not-null="true" />
    <property name="MetaDescription" type="String" length="300" />
    <property name="WorkFlowStatusId" type="Int32" not-null="true" />
    <property name="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" type="Int32" not-null="true" />
    <property name="ExcludeFromSitemap" type="Boolean" not-null="true" />
    <property name="OpenGraphTitle" type="String" length="300" />
    <property name="OpenGraphDescription" type="String" />
    <property name="OpenGraphImageId" type="Int32" />
    <property name="DisplayVersion" type="Int32" not-null="true" />
    <many-to-one name="Page" class="Page" column="PageId" insert="false" update="false" />
    <many-to-one name="PageTemplate" class="PageTemplate" column="PageTemplateId" insert="false" update="false" />
    <many-to-one name="OpenGraphImageAsset" class="ImageAsset" column="OpenGraphImageId" insert="false" update="false" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
    <bag name="PagePublishStatusQueries" inverse="true" lazy="true">
      <key column="PageVersionId" />
      <one-to-many class="PagePublishStatusQuery" />
    </bag>
    <bag name="PageVersionBlocks" inverse="true" lazy="true">
      <key column="PageVersionId" />
      <one-to-many class="PageVersionBlock" />
    </bag>
  </class>

  <class name="PageVersionBlock" table="[{{schema}}].[PageVersionBlock]">
    <id name="PageVersionBlockId" type="Int32">
      <column name="PageVersionBlockId" />
      <generator class="identity" />
    </id>
    <property name="PageVersionId" type="Int32" not-null="true" />
    <property name="PageTemplateRegionId" type="Int32" not-null="true" />
    <property name="PageBlockTypeId" type="Int32" not-null="true" />
    <property name="SerializedData" type="String" not-null="true" />
    <property name="Ordering" type="Int32" not-null="true" />
    <property name="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" type="Int32" not-null="true" />
    <property name="UpdateDate" type="DateTime" not-null="true" />
    <property name="PageBlockTypeTemplateId" type="Int32" />
    <many-to-one name="PageVersion" class="PageVersion" column="PageVersionId" insert="false" update="false" />
    <many-to-one name="PageTemplateRegion" class="PageTemplateRegion" column="PageTemplateRegionId" insert="false" update="false" />
    <many-to-one name="PageBlockType" class="PageBlockType" column="PageBlockTypeId" insert="false" update="false" />
    <many-to-one name="PageBlockTypeTemplate" class="PageBlockTypeTemplate" column="PageBlockTypeTemplateId" insert="false" update="false" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="PagePublishStatusQuery" table="[{{schema}}].[PagePublishStatusQuery]">
    <composite-id>
      <key-property name="PageId" type="Int32" column="PageId" />
      <key-property name="PublishStatusQueryId" type="Int16" column="PublishStatusQueryId" />
    </composite-id>
    <property name="PageVersionId" type="Int32" not-null="true" />
    <many-to-one name="Page" class="Page" column="PageId" insert="false" update="false" />
    <many-to-one name="PageVersion" class="PageVersion" column="PageVersionId" insert="false" update="false" />
  </class>

</hibernate-mapping>
```

FILE: AuthenticateUserCredentials_GetUserAsync.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class AuthenticateUserCredentials_GetUserAsyncQueryClass
{
    public static IQuery GetUserAsync(ISession session, string userAreaCode, string uniqueUsername)
    {
        const string hql = """
            from Cofoundry.Domain.Data.User u
            where u.UserAreaCode = :userAreaCode
              and not u.IsSystemAccount
              and u.DeletedDate is null
              and u.DeactivatedDate is null
              and u.UniqueUsername = :uniqueUsername
            """;

        return session.CreateQuery(hql)
            .SetParameter("userAreaCode", userAreaCode)
            .SetParameter("uniqueUsername", uniqueUsername)
            .SetMaxResults(1);
    }
}
```

FILE: AuthenticateUserCredentials_GetUserAsync.hql | HqlQuery
```hql
from Cofoundry.Domain.Data.User u
where u.UserAreaCode = :userAreaCode
  and not u.IsSystemAccount
  and u.DeletedDate is null
  and u.DeactivatedDate is null
  and u.UniqueUsername = :uniqueUsername
```

FILE: GetAllActiveLocales_GetAllLocales.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllActiveLocales_GetAllLocalesQueryClass
{
    public static IQuery GetAllLocales(ISession session)
    {
        const string hql = """
            from Cofoundry.Domain.Data.Locale l
            where l.IsActive = true
            order by l.LocaleName
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: GetAllActiveLocales_GetAllLocales.hql | HqlQuery
```hql
from Cofoundry.Domain.Data.Locale l
where l.IsActive = true
order by l.LocaleName
```

FILE: GetAllPageBlockTypeSummaries_Query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageBlockTypeSummaries_QueryClass
{
    public static IQuery Query(ISession session)
    {
        const string hql = """
            from Cofoundry.Domain.Data.PageBlockType p
            where not p.IsArchived
            order by p.Name
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: GetAllPageBlockTypeSummaries_Query.hql | HqlQuery
```hql
from Cofoundry.Domain.Data.PageBlockType p
where not p.IsArchived
order by p.Name
```

FILE: GetAllPageDirectoryRoutes_Query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageDirectoryRoutes_QueryClass
{
    public static IQuery GetAllPageDirectoryRoutesQuery(ISession session)
    {
        const string hql = """
            from Cofoundry.Domain.Data.PageDirectory d
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: GetAllPageDirectoryRoutes_Query.hql | HqlQuery
```hql
from Cofoundry.Domain.Data.PageDirectory d
```

FILE: GetAllPageGroupMicroSummaries_Query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupMicroSummaries_QueryClass
{
    public static IQuery GetAllPageGroupMicroSummariesQuery(ISession session)
    {
        const string hql = """
            select g.GroupName, g.PageGroupId, g.ParentGroupId
            from Cofoundry.Domain.Data.PageGroup g
            order by g.GroupName
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: GetAllPageGroupMicroSummaries_Query.hql | HqlQuery
```hql
select g.GroupName, g.PageGroupId, g.ParentGroupId
from Cofoundry.Domain.Data.PageGroup g
order by g.GroupName
```

FILE: GetAllPageGroupSummaries_Query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupSummaries_QueryClass
{
    public static IQuery GetAllPageGroupSummariesQuery(ISession session)
    {
        const string hql = """
            select g,
                   g.Creator,
                   (select count(i.PageId)
                    from Cofoundry.Domain.Data.PageGroupItem i
                    where i.PageGroupId = g.PageGroupId)
            from Cofoundry.Domain.Data.PageGroup g
            order by g.GroupName
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: GetAllPageGroupSummaries_Query.hql | HqlQuery
```hql
select g,
       g.Creator,
       (select count(i.PageId)
        from Cofoundry.Domain.Data.PageGroupItem i
        where i.PageGroupId = g.PageGroupId)
from Cofoundry.Domain.Data.PageGroup g
order by g.GroupName
```

FILE: GetAllPageTemplateMicroSummaries_Query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageTemplateMicroSummaries_QueryClass
{
    public static IQuery GetAllPageTemplateMicroSummariesQuery(ISession session)
    {
        const string hql = """
            from Cofoundry.Domain.Data.PageTemplate p
            where not p.IsArchived
            order by p.FileName
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: GetAllPageTemplateMicroSummaries_Query.hql | HqlQuery
```hql
from Cofoundry.Domain.Data.PageTemplate p
where not p.IsArchived
order by p.FileName
```

FILE: GetPageAccessRuleSet_GetPage.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSet_GetPageQueryClass
{
    public static IQuery GetPage(ISession session, int pageId)
    {
        const string hql = """
            from Cofoundry.Domain.Data.Page p
            where p.PageId = :pageId
            """;

        return session.CreateQuery(hql)
            .SetParameter("pageId", pageId)
            .SetMaxResults(1);
    }
}
```

FILE: GetPageAccessRuleSet_GetPage.hql | HqlQuery
```hql
from Cofoundry.Domain.Data.Page p
where p.PageId = :pageId
```

FILE: GetPageAccessRuleSet_GetInheritedClosures.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSet_GetInheritedClosuresQueryClass
{
    public static IQuery GetInheritedClosures(ISession session, int descendantPageDirectoryId)
    {
        const string hql = """
            select c
            from Cofoundry.Domain.Data.PageDirectoryClosure c
            where c.DescendantPageDirectoryId = :descendantPageDirectoryId
              and exists (
                  select r.PageDirectoryAccessRuleId
                  from Cofoundry.Domain.Data.PageDirectoryAccessRule r
                  where r.PageDirectoryId = c.AncestorPageDirectoryId
              )
            order by c.Distance desc
            """;

        return session.CreateQuery(hql)
            .SetParameter("descendantPageDirectoryId", descendantPageDirectoryId);
    }
}
```

FILE: GetPageAccessRuleSet_GetInheritedClosures.hql | HqlQuery
```hql
select c
from Cofoundry.Domain.Data.PageDirectoryClosure c
where c.DescendantPageDirectoryId = :descendantPageDirectoryId
  and exists (
      select r.PageDirectoryAccessRuleId
      from Cofoundry.Domain.Data.PageDirectoryAccessRule r
      where r.PageDirectoryId = c.AncestorPageDirectoryId
  )
order by c.Distance desc
```

FILE: GetPageDetails_GetPageVersionById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageDetails_GetPageVersionByIdQueryClass
{
    public static IQuery GetPageVersionById(ISession session, int id)
    {
        const string hql = """
            from Cofoundry.Domain.Data.PageVersion v
            where not v.PageTemplate.IsArchived
              and v.PageId = :id
            order by case when v.WorkFlowStatusId = 1 then 0 else 1 end asc,
                     case when v.WorkFlowStatusId = 2 then 0 else 1 end asc,
                     v.CreateDate desc
            """;

        return session.CreateQuery(hql)
            .SetParameter("id", id)
            .SetMaxResults(1);
    }
}
```

FILE: GetPageDetails_GetPageVersionById.hql | HqlQuery
```hql
from Cofoundry.Domain.Data.PageVersion v
where not v.PageTemplate.IsArchived
  and v.PageId = :id
order by case when v.WorkFlowStatusId = 1 then 0 else 1 end asc,
         case when v.WorkFlowStatusId = 2 then 0 else 1 end asc,
         v.CreateDate desc
```

FILE: GetPageDirectoryAccessDetails_GetDirectory.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetails_GetDirectoryQueryClass
{
    public static IQuery GetDirectory(ISession session, int pageDirectoryId)
    {
        const string hql = """
            from Cofoundry.Domain.Data.PageDirectory d
            where d.PageDirectoryId = :pageDirectoryId
            """;

        return session.CreateQuery(hql)
            .SetParameter("pageDirectoryId", pageDirectoryId)
            .SetMaxResults(1);
    }
}
```

FILE: GetPageDirectoryAccessDetails_GetDirectory.hql | HqlQuery
```hql
from Cofoundry.Domain.Data.PageDirectory d
where d.PageDirectoryId = :pageDirectoryId
```

FILE: GetPageDirectoryAccessDetails_GetInheritedClosures.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetails_GetInheritedClosuresQueryClass
{
    public static IQuery GetInheritedClosures(ISession session, int descendantPageDirectoryId)
    {
        const string hql = """
            select c
            from Cofoundry.Domain.Data.PageDirectoryClosure c
            where c.DescendantPageDirectoryId = :descendantPageDirectoryId
              and c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
              and exists (
                  select r.PageDirectoryAccessRuleId
                  from Cofoundry.Domain.Data.PageDirectoryAccessRule r
                  where r.PageDirectoryId = c.AncestorPageDirectoryId
              )
            order by c.Distance desc
            """;

        return session.CreateQuery(hql)
            .SetParameter("descendantPageDirectoryId", descendantPageDirectoryId);
    }
}
```

FILE: GetPageDirectoryAccessDetails_GetInheritedClosures.hql | HqlQuery
```hql
select c
from Cofoundry.Domain.Data.PageDirectoryClosure c
where c.DescendantPageDirectoryId = :descendantPageDirectoryId
  and c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
  and exists (
      select r.PageDirectoryAccessRuleId
      from Cofoundry.Domain.Data.PageDirectoryAccessRule r
      where r.PageDirectoryId = c.AncestorPageDirectoryId
  )
order by c.Distance desc
```

FILE: GetPageDirectoryEntityMicroSummaries_Query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryEntityMicroSummaries_QueryClass
{
    public static IQuery Query(ISession session, IEnumerable<int> pageDirectoryIds)
    {
        const string hql = """
            select d.PageDirectoryId, coalesce(d.Name, d.UrlPath)
            from Cofoundry.Domain.Data.PageDirectory d
            where d.PageDirectoryId in (:pageDirectoryIds)
            """;

        return session.CreateQuery(hql)
            .SetParameterList("pageDirectoryIds", pageDirectoryIds);
    }
}
```

FILE: GetPageDirectoryEntityMicroSummaries_Query.hql | HqlQuery
```hql
select d.PageDirectoryId, coalesce(d.Name, d.UrlPath)
from Cofoundry.Domain.Data.PageDirectory d
where d.PageDirectoryId in (:pageDirectoryIds)
```

FILE: GetPageDirectoryTree_Query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryTree_QueryClass
{
    public static IQuery Query(ISession session)
    {
        const string hql = """
            select d,
                   d.Creator,
                   (select count(p.PageId)
                    from Cofoundry.Domain.Data.Page p
                    where p.PageDirectoryId = d.PageDirectoryId)
            from Cofoundry.Domain.Data.PageDirectory d
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: GetPageDirectoryTree_Query.hql | HqlQuery
```hql
select d,
       d.Creator,
       (select count(p.PageId)
        from Cofoundry.Domain.Data.Page p
        where p.PageDirectoryId = d.PageDirectoryId)
from Cofoundry.Domain.Data.PageDirectory d
```

FILE: GetPageRegionDetails_GetPageVersionBlocks.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRegionDetails_GetPageVersionBlocksQueryClass
{
    public static IQuery GetPageVersionBlocks(ISession session, int pageVersionId)
    {
        const string hql = """
            from Cofoundry.Domain.Data.PageVersionBlock b
            where not b.PageBlockType.IsArchived
              and b.PageVersionId = :pageVersionId
            """;

        return session.CreateQuery(hql)
            .SetParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: GetPageRegionDetails_GetPageVersionBlocks.hql | HqlQuery
```hql
from Cofoundry.Domain.Data.PageVersionBlock b
where not b.PageBlockType.IsArchived
  and b.PageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsById_QueryPageSpecificVersion.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsById_QueryPageSpecificVersionQueryClass
{
    public static IQuery QueryPageSpecificVersion(ISession session, int pageId, int pageVersionId)
    {
        const string hql = """
            from Cofoundry.Domain.Data.PageVersion v
            where not v.PageTemplate.IsArchived
              and v.PageId = :pageId
              and v.PageVersionId = :pageVersionId
            """;

        return session.CreateQuery(hql)
            .SetParameter("pageId", pageId)
            .SetParameter("pageVersionId", pageVersionId)
            .SetMaxResults(1);
    }
}
```

FILE: GetPageRenderDetailsById_QueryPageSpecificVersion.hql | HqlQuery
```hql
from Cofoundry.Domain.Data.PageVersion v
where not v.PageTemplate.IsArchived
  and v.PageId = :pageId
  and v.PageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsById_GetPageBlocks.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsById_GetPageBlocksQueryClass
{
    public static IQuery GetPageBlocks(ISession session, int pageVersionId)
    {
        const string hql = """
            from Cofoundry.Domain.Data.PageVersionBlock b
            where not b.PageBlockType.IsArchived
              and b.PageVersionId = :pageVersionId
            """;

        return session.CreateQuery(hql)
            .SetParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: GetPageRenderDetailsById_GetPageBlocks.hql | HqlQuery
```hql
from Cofoundry.Domain.Data.PageVersionBlock b
where not b.PageBlockType.IsArchived
  and b.PageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdRange_GetPageBlocks.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdRange_GetPageBlocksQueryClass
{
    public static IQuery GetPageBlocks(ISession session, IEnumerable<int> versionIds)
    {
        const string hql = """
            from Cofoundry.Domain.Data.PageVersionBlock b
            where not b.PageBlockType.IsArchived
              and b.PageVersionId in (:versionIds)
            """;

        return session.CreateQuery(hql)
            .SetParameterList("versionIds", versionIds);
    }
}
```

FILE: GetPageRenderDetailsByIdRange_GetPageBlocks.hql | HqlQuery
```hql
from Cofoundry.Domain.Data.PageVersionBlock b
where not b.PageBlockType.IsArchived
  and b.PageVersionId in (:versionIds)
```

FILE: GetPageRenderSummaryById_QueryPageSpecificVersion.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderSummaryById_QueryPageSpecificVersionQueryClass
{
    public static IQuery QueryPageSpecificVersion(ISession session, int pageId, int pageVersionId)
    {
        const string hql = """
            from Cofoundry.Domain.Data.PageVersion v
            where not v.PageTemplate.IsArchived
              and v.PageId = :pageId
              and v.PageVersionId = :pageVersionId
            """;

        return session.CreateQuery(hql)
            .SetParameter("pageId", pageId)
            .SetParameter("pageVersionId", pageVersionId)
            .SetMaxResults(1);
    }
}
```

FILE: GetPageRenderSummaryById_QueryPageSpecificVersion.hql | HqlQuery
```hql
from Cofoundry.Domain.Data.PageVersion v
where not v.PageTemplate.IsArchived
  and v.PageId = :pageId
  and v.PageVersionId = :pageVersionId
```

FILE: GetPageRouteLookup_GetPages.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookup_GetPagesQueryClass
{
    public static IQuery GetPages(ISession session)
    {
        const string hql = """
            from Cofoundry.Domain.Data.Page p
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: GetPageRouteLookup_GetPages.hql | HqlQuery
```hql
from Cofoundry.Domain.Data.Page p
```

FILE: GetPageRouteLookup_GetPageVersions.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookup_GetPageVersionsQueryClass
{
    public static IQuery GetPageVersions(ISession session)
    {
        const string hql = """
            select v.PageId,
                   v.PageVersionId,
                   v.Title,
                   v.WorkFlowStatusId,
                   v.CreateDate,
                   v.ExcludeFromSitemap,
                   v.PageTemplateId
            from Cofoundry.Domain.Data.PageVersion v
            where not v.PageTemplate.IsArchived
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: GetPageRouteLookup_GetPageVersions.hql | HqlQuery
```hql
select v.PageId,
       v.PageVersionId,
       v.Title,
       v.WorkFlowStatusId,
       v.CreateDate,
       v.ExcludeFromSitemap,
       v.PageTemplateId
from Cofoundry.Domain.Data.PageVersion v
where not v.PageTemplate.IsArchived
```

FILE: GetPageRouteLookup_GetPageTemplates.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookup_GetPageTemplatesQueryClass
{
    public static IQuery GetPageTemplates(ISession session)
    {
        const string hql = """
            select t.PageTemplateId,
                   (select count(r.PageTemplateRegionId)
                    from Cofoundry.Domain.Data.PageTemplateRegion r
                    where r.PageTemplateId = t.PageTemplateId
                      and not r.IsCustomEntityRegion),
                   (select count(r.PageTemplateRegionId)
                    from Cofoundry.Domain.Data.PageTemplateRegion r
                    where r.PageTemplateId = t.PageTemplateId
                      and r.IsCustomEntityRegion)
            from Cofoundry.Domain.Data.PageTemplate t
            where not t.IsArchived
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: GetPageRouteLookup_GetPageTemplates.hql | HqlQuery
```hql
select t.PageTemplateId,
       (select count(r.PageTemplateRegionId)
        from Cofoundry.Domain.Data.PageTemplateRegion r
        where r.PageTemplateId = t.PageTemplateId
          and not r.IsCustomEntityRegion),
       (select count(r.PageTemplateRegionId)
        from Cofoundry.Domain.Data.PageTemplateRegion r
        where r.PageTemplateId = t.PageTemplateId
          and r.IsCustomEntityRegion)
from Cofoundry.Domain.Data.PageTemplate t
where not t.IsArchived
```

FILE: GetPageRouteLookup_GetAccessRules.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookup_GetAccessRulesQueryClass
{
    public static IQuery GetAccessRules(ISession session)
    {
        const string hql = """
            from Cofoundry.Domain.Data.PageAccessRule r
            order by r.UserAreaCode asc, r.RoleId asc
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: GetPageRouteLookup_GetAccessRules.hql | HqlQuery
```hql
from Cofoundry.Domain.Data.PageAccessRule r
order by r.UserAreaCode asc, r.RoleId asc
```

FILE: GetPageSummariesByIdRange_QueryPages.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageSummariesByIdRange_QueryPagesQueryClass
{
    public static IQuery QueryPages(ISession session, IEnumerable<int> pageIds)
    {
        const string hql = """
            select p.Page
            from Cofoundry.Domain.Data.PagePublishStatusQuery p
            where p.PublishStatusQueryId = 1
              and not p.PageVersion.PageTemplate.IsArchived
              and p.PageId in (:pageIds)
            """;

        return session.CreateQuery(hql)
            .SetParameterList("pageIds", pageIds);
    }
}
```

FILE: GetPageSummariesByIdRange_QueryPages.hql | HqlQuery
```hql
select p.Page
from Cofoundry.Domain.Data.PagePublishStatusQuery p
where p.PublishStatusQueryId = 1
  and not p.PageVersion.PageTemplate.IsArchived
  and p.PageId in (:pageIds)
```

FILE: GetPageTemplateDetails_GetTemplate.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplateDetails_GetTemplateQueryClass
{
    public static IQuery GetTemplate(ISession session, int pageTemplateId)
    {
        const string hql = """
            from Cofoundry.Domain.Data.PageTemplate t
            where t.PageTemplateId = :pageTemplateId
            """;

        return session.CreateQuery(hql)
            .SetParameter("pageTemplateId", pageTemplateId)
            .SetMaxResults(1);
    }
}
```

FILE: GetPageTemplateDetails_GetTemplate.hql | HqlQuery
```hql
from Cofoundry.Domain.Data.PageTemplate t
where t.PageTemplateId = :pageTemplateId
```

FILE: GetPageVersionBlockEntityMicroSummaries_Query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockEntityMicroSummaries_QueryClass
{
    public static IQuery Query(ISession session, IEnumerable<int> pageVersionBlockIds)
    {
        const string hql = """
            select b.PageVersionBlockId,
                   b.PageVersion.PageId,
                   b.PageVersion.Title,
                   case when (select count(q.PageId)
                              from Cofoundry.Domain.Data.PagePublishStatusQuery q
                              where q.PageVersionId = b.PageVersionId) = 0
                        then true else false end
            from Cofoundry.Domain.Data.PageVersionBlock b
            where not b.PageBlockType.IsArchived
              and b.PageVersionBlockId in (:pageVersionBlockIds)
            """;

        return session.CreateQuery(hql)
            .SetParameterList("pageVersionBlockIds", pageVersionBlockIds);
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummaries_Query.hql | HqlQuery
```hql
select b.PageVersionBlockId,
       b.PageVersion.PageId,
       b.PageVersion.Title,
       case when (select count(q.PageId)
                  from Cofoundry.Domain.Data.PagePublishStatusQuery q
                  where q.PageVersionId = b.PageVersionId) = 0
            then true else false end
from Cofoundry.Domain.Data.PageVersionBlock b
where not b.PageBlockType.IsArchived
  and b.PageVersionBlockId in (:pageVersionBlockIds)
```

FILE: GetPageVersionBlockRenderDetails_QueryBlock.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetails_QueryBlockQueryClass
{
    public static IQuery QueryBlock(ISession session, int pageVersionBlockId)
    {
        const string hql = """
            select b, b.PageBlockType.FileName
            from Cofoundry.Domain.Data.PageVersionBlock b
            where not b.PageBlockType.IsArchived
              and b.PageVersionBlockId = :pageVersionBlockId
            """;

        return session.CreateQuery(hql)
            .SetParameter("pageVersionBlockId", pageVersionBlockId)
            .SetMaxResults(1);
    }
}
```

FILE: GetPageVersionBlockRenderDetails_QueryBlock.hql | HqlQuery
```hql
select b, b.PageBlockType.FileName
from Cofoundry.Domain.Data.PageVersionBlock b
where not b.PageBlockType.IsArchived
  and b.PageVersionBlockId = :pageVersionBlockId
```

FILE: GetPageVersionBlockRenderDetails_GetOrderedBlockIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetails_GetOrderedBlockIdsQueryClass
{
    public static IQuery GetOrderedBlockIds(ISession session, int pageVersionId, int pageTemplateRegionId)
    {
        const string hql = """
            select b.PageVersionBlockId
            from Cofoundry.Domain.Data.PageVersionBlock b
            where not b.PageBlockType.IsArchived
              and b.PageVersionId = :pageVersionId
              and b.PageTemplateRegionId = :pageTemplateRegionId
            order by b.Ordering
            """;

        return session.CreateQuery(hql)
            .SetParameter("pageVersionId", pageVersionId)
            .SetParameter("pageTemplateRegionId", pageTemplateRegionId);
    }
}
```

FILE: GetPageVersionBlockRenderDetails_GetOrderedBlockIds.hql | HqlQuery
```hql
select b.PageVersionBlockId
from Cofoundry.Domain.Data.PageVersionBlock b
where not b.PageBlockType.IsArchived
  and b.PageVersionId = :pageVersionId
  and b.PageTemplateRegionId = :pageTemplateRegionId
order by b.Ordering
```

FILE: GetPageVersionEntityMicroSummaries_Query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionEntityMicroSummaries_QueryClass
{
    public static IQuery Query(ISession session, IEnumerable<int> pageVersionIds)
    {
        const string hql = """
            select v.PageVersionId,
                   v.PageId,
                   v.Title,
                   case when (select count(q.PageId)
                              from Cofoundry.Domain.Data.PagePublishStatusQuery q
                              where q.PageVersionId = v.PageVersionId) = 0
                        then true else false end
            from Cofoundry.Domain.Data.PageVersion v
            where v.PageVersionId in (:pageVersionIds)
            """;

        return session.CreateQuery(hql)
            .SetParameterList("pageVersionIds", pageVersionIds);
    }
}
```

FILE: GetPageVersionEntityMicroSummaries_Query.hql | HqlQuery
```hql
select v.PageVersionId,
       v.PageId,
       v.Title,
       case when (select count(q.PageId)
                  from Cofoundry.Domain.Data.PagePublishStatusQuery q
                  where q.PageVersionId = v.PageVersionId) = 0
            then true else false end
from Cofoundry.Domain.Data.PageVersion v
where v.PageVersionId in (:pageVersionIds)
```

FILE: GetPageVersionSummariesByPageId_Query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionSummariesByPageId_QueryClass
{
    public static IQuery Query(ISession session, int id)
    {
        const string hql = """
            from Cofoundry.Domain.Data.PageVersion v
            where not v.PageTemplate.IsArchived
              and v.PageId = :id
            order by case when v.WorkFlowStatusId = 1 then 0 else 1 end asc,
                     v.CreateDate desc
            """;

        return session.CreateQuery(hql)
            .SetParameter("id", id);
    }
}
```

FILE: GetPageVersionSummariesByPageId_Query.hql | HqlQuery
```hql
from Cofoundry.Domain.Data.PageVersion v
where not v.PageTemplate.IsArchived
  and v.PageId = :id
order by case when v.WorkFlowStatusId = 1 then 0 else 1 end asc,
         v.CreateDate desc
```

FILE: GetRoleDetailsByRoleCode_GetRoleCodes.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetRoleDetailsByRoleCode_GetRoleCodesQueryClass
{
    public static IQuery GetRoleCodes(ISession session)
    {
        const string hql = """
            select r.RoleCode, r.RoleId
            from Cofoundry.Domain.Data.Role r
            where r.RoleCode is not null
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: GetRoleDetailsByRoleCode_GetRoleCodes.hql | HqlQuery
```hql
select r.RoleCode, r.RoleId
from Cofoundry.Domain.Data.Role r
where r.RoleCode is not null
```

FILE: GetUpdateCurrentUser_GetUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUpdateCurrentUser_GetUserQueryClass
{
    public static IQuery GetUser(ISession session, int userId)
    {
        const string hql = """
            select u.Email, u.FirstName, u.LastName
            from Cofoundry.Domain.Data.User u
            where not u.IsSystemAccount
              and u.DeletedDate is null
              and u.DeactivatedDate is null
              and u.UserId = :userId
            """;

        return session.CreateQuery(hql)
            .SetParameter("userId", userId)
            .SetMaxResults(1);
    }
}
```

FILE: GetUpdateCurrentUser_GetUser.hql | HqlQuery
```hql
select u.Email, u.FirstName, u.LastName
from Cofoundry.Domain.Data.User u
where not u.IsSystemAccount
  and u.DeletedDate is null
  and u.DeactivatedDate is null
  and u.UserId = :userId
```

FILE: GetUpdatePageAccessRuleSet_GetPage.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageAccessRuleSet_GetPageQueryClass
{
    public static IQuery GetPage(ISession session, int id)
    {
        const string hql = """
            from Cofoundry.Domain.Data.Page p
            where p.PageId = :id
            """;

        return session.CreateQuery(hql)
            .SetParameter("id", id)
            .SetMaxResults(1);
    }
}
```

FILE: GetUpdatePageAccessRuleSet_GetPage.hql | HqlQuery
```hql
from Cofoundry.Domain.Data.Page p
where p.PageId = :id
```

FILE: GetUpdatePage_GetPage.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePage_GetPageQueryClass
{
    public static IQuery GetPage(ISession session, int id)
    {
        const string hql = """
            from Cofoundry.Domain.Data.Page p
            where p.PageId = :id
            """;

        return session.CreateQuery(hql)
            .SetParameter("id", id)
            .SetMaxResults(1);
    }
}
```

FILE: GetUpdatePage_GetPage.hql | HqlQuery
```hql
from Cofoundry.Domain.Data.Page p
where p.PageId = :id
```

FILE: GetUpdatePageDirectoryAccessRuleSet_GetDirectory.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryAccessRuleSet_GetDirectoryQueryClass
{
    public static IQuery GetDirectory(ISession session, int id)
    {
        const string hql = """
            from Cofoundry.Domain.Data.PageDirectory d
            where d.PageDirectoryId = :id
            """;

        return session.CreateQuery(hql)
            .SetParameter("id", id)
            .SetMaxResults(1);
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSet_GetDirectory.hql | HqlQuery
```hql
from Cofoundry.Domain.Data.PageDirectory d
where d.PageDirectoryId = :id
```

FILE: GetUpdatePageDirectory_GetDirectory.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectory_GetDirectoryQueryClass
{
    public static IQuery GetDirectory(ISession session, int id)
    {
        const string hql = """
            from Cofoundry.Domain.Data.PageDirectory d
            where d.PageDirectoryId = :id
            """;

        return session.CreateQuery(hql)
            .SetParameter("id", id)
            .SetMaxResults(1);
    }
}
```

FILE: GetUpdatePageDirectory_GetDirectory.hql | HqlQuery
```hql
from Cofoundry.Domain.Data.PageDirectory d
where d.PageDirectoryId = :id
```

FILE: GetUpdatePageDraftVersion_GetDraft.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDraftVersion_GetDraftQueryClass
{
    public static IQuery GetDraft(ISession session, int id)
    {
        const string hql = """
            select v.MetaDescription,
                   v.OpenGraphDescription,
                   v.OpenGraphImageId,
                   v.OpenGraphTitle,
                   v.PageId,
                   case when v.ExcludeFromSitemap = true then false else true end,
                   v.Title
            from Cofoundry.Domain.Data.PageVersion v
            where not v.PageTemplate.IsArchived
              and v.PageId = :id
              and v.WorkFlowStatusId = 1
            """;

        return session.CreateQuery(hql)
            .SetParameter("id", id)
            .SetMaxResults(1);
    }
}
```

FILE: GetUpdatePageDraftVersion_GetDraft.hql | HqlQuery
```hql
select v.MetaDescription,
       v.OpenGraphDescription,
       v.OpenGraphImageId,
       v.OpenGraphTitle,
       v.PageId,
       case when v.ExcludeFromSitemap = true then false else true end,
       v.Title
from Cofoundry.Domain.Data.PageVersion v
where not v.PageTemplate.IsArchived
  and v.PageId = :id
  and v.WorkFlowStatusId = 1
```

FILE: GetUpdatePageVersionBlock_GetBlock.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageVersionBlock_GetBlockQueryClass
{
    public static IQuery GetBlock(ISession session, int id)
    {
        const string hql = """
            select b, b.PageBlockType.FileName
            from Cofoundry.Domain.Data.PageVersionBlock b
            where b.PageVersionBlockId = :id
            """;

        return session.CreateQuery(hql)
            .SetParameter("id", id)
            .SetMaxResults(1);
    }
}
```

FILE: GetUpdatePageVersionBlock_GetBlock.hql | HqlQuery
```hql
select b, b.PageBlockType.FileName
from Cofoundry.Domain.Data.PageVersionBlock b
where b.PageVersionBlockId = :id
```

FILE: GetUpdateUser_GetUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUpdateUser_GetUserQueryClass
{
    public static IQuery GetUser(ISession session, int id)
    {
        const string hql = """
            from Cofoundry.Domain.Data.User u
            where u.DeletedDate is null
              and not u.IsSystemAccount
              and u.UserId = :id
            """;

        return session.CreateQuery(hql)
            .SetParameter("id", id)
            .SetMaxResults(1);
    }
}
```

FILE: GetUpdateUser_GetUser.hql | HqlQuery
```hql
from Cofoundry.Domain.Data.User u
where u.DeletedDate is null
  and not u.IsSystemAccount
  and u.UserId = :id
```

FILE: GetUserDetailsById_GetUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserDetailsById_GetUserQueryClass
{
    public static IQuery GetUser(ISession session, int userId)
    {
        const string hql = """
            from Cofoundry.Domain.Data.User u
            where u.UserId = :userId
            """;

        return session.CreateQuery(hql)
            .SetParameter("userId", userId)
            .SetMaxResults(1);
    }
}
```

FILE: GetUserDetailsById_GetUser.hql | HqlQuery
```hql
from Cofoundry.Domain.Data.User u
where u.UserId = :userId
```

FILE: GetUserMicroSummaryByEmail_GetUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByEmail_GetUserQueryClass
{
    public static IQuery GetUser(ISession session, string userAreaCode, string email)
    {
        const string hql = """
            from Cofoundry.Domain.Data.User u
            where u.UserAreaCode = :userAreaCode
              and u.Email = :email
            """;

        return session.CreateQuery(hql)
            .SetParameter("userAreaCode", userAreaCode)
            .SetParameter("email", email)
            .SetMaxResults(1);
    }
}
```

FILE: GetUserMicroSummaryByEmail_GetUser.hql | HqlQuery
```hql
from Cofoundry.Domain.Data.User u
where u.UserAreaCode = :userAreaCode
  and u.Email = :email
```

FILE: GetUserMicroSummaryById_Query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryById_QueryClass
{
    public static IQuery Query(ISession session, int userId)
    {
        const string hql = """
            from Cofoundry.Domain.Data.User u
            where u.UserId = :userId
            """;

        return session.CreateQuery(hql)
            .SetParameter("userId", userId)
            .SetMaxResults(1);
    }
}
```

FILE: GetUserMicroSummaryById_Query.hql | HqlQuery
```hql
from Cofoundry.Domain.Data.User u
where u.UserId = :userId
```

FILE: GetUserMicroSummaryByUsername_GetUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByUsername_GetUserQueryClass
{
    public static IQuery GetUser(ISession session, string userAreaCode, string uniqueUsername)
    {
        const string hql = """
            from Cofoundry.Domain.Data.User u
            where u.UserAreaCode = :userAreaCode
              and u.UniqueUsername = :uniqueUsername
            """;

        return session.CreateQuery(hql)
            .SetParameter("userAreaCode", userAreaCode)
            .SetParameter("uniqueUsername", uniqueUsername)
            .SetMaxResults(1);
    }
}
```

FILE: GetUserMicroSummaryByUsername_GetUser.hql | HqlQuery
```hql
from Cofoundry.Domain.Data.User u
where u.UserAreaCode = :userAreaCode
  and u.UniqueUsername = :uniqueUsername
```

FILE: GetUserSummaryById_GetUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserSummaryById_GetUserQueryClass
{
    public static IQuery GetUser(ISession session, int userId)
    {
        const string hql = """
            from Cofoundry.Domain.Data.User u
            where u.UserId = :userId
            """;

        return session.CreateQuery(hql)
            .SetParameter("userId", userId)
            .SetMaxResults(1);
    }
}
```

FILE: GetUserSummaryById_GetUser.hql | HqlQuery
```hql
from Cofoundry.Domain.Data.User u
where u.UserId = :userId
```

FILE: ValidateUserAccountVerificationByEmail_GetEmail.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class ValidateUserAccountVerificationByEmail_GetEmailQueryClass
{
    public static IQuery GetEmail(ISession session, int userId)
    {
        const string hql = """
            select u.Email
            from Cofoundry.Domain.Data.User u
            where u.UserId = :userId
            """;

        return session.CreateQuery(hql)
            .SetParameter("userId", userId)
            .SetMaxResults(1);
    }
}
```

FILE: ValidateUserAccountVerificationByEmail_GetEmail.hql | HqlQuery
```hql
select u.Email
from Cofoundry.Domain.Data.User u
where u.UserId = :userId
```

REPORT:
```json
{
  "model": "OpenAI ChatGPT (GPT-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The enum values not supplied in the input were taken as PublishStatusQuery.Latest = 1, WorkFlowStatus.Draft = 1, and WorkFlowStatus.Published = 2; these appear as literals in the translated queries.",
    "EF Core Include/ThenInclude calls do not alter the set of rows, so entity-returning HQL queries select the root entities without fetch joins; associations remain available through the mappings and lazy loading.",
    "FirstOrDefaultAsync and SingleOrDefaultAsync queries were limited with SetMaxResults(1) while remaining IQuery values that are not enumerated by the query method.",
    "Projection queries return the available selected scalar/entity columns through HQL select lists; constant definition metadata supplied by repositories outside the input and DTO wrapper types not present in the input were not fabricated.",
    "For queries whose source methods accepted domain query objects or unavailable DTOs, the primitive values used by the query expression were exposed as method parameters with lower-camel names.",
    "The paging applied later by ToPagedResultAsync in GetPageVersionSummariesByPageIdQueryHandler was not included because the paging request and extension are outside the supplied data-access expression.",
    "Commented-out query fragments and code that referenced undefined local variables in the supplied snippets were treated as non-executable and were not translated.",
    "The schema token was written literally as {{schema}} in every mapped table name as required.",
    "Entity helper methods and interfaces from types not supplied by the caller were omitted so that the entity files compile with only NHibernate and the stated implicit usings."
  ]
}
```