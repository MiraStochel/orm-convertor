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

    public virtual string FileName { get; set; } = string.Empty;

    public virtual string? Description { get; set; }

    public virtual DateTime CreateDate { get; set; }

    public virtual string FullPath { get; set; } = string.Empty;

    public virtual string Name { get; set; } = string.Empty;

    public virtual string? CustomEntityDefinitionCode { get; set; }

    public virtual string? CustomEntityModelType { get; set; }

    public virtual int PageTypeId { get; set; }

    public virtual bool IsArchived { get; set; }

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

FILE: Cofoundry.Domain.Data.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="Cofoundry.Domain.Data.UserArea" table="UserArea" schema="{{schema}}">
    <id name="UserAreaCode" type="AnsiStringFixedLength" length="3">
      <generator class="assigned" />
    </id>
    <property name="Name" length="20" />
    <bag name="Users" inverse="true">
      <key column="UserAreaCode" />
      <one-to-many class="Cofoundry.Domain.Data.User" />
    </bag>
    <bag name="PageAccessRules" inverse="true">
      <key column="UserAreaCode" />
      <one-to-many class="Cofoundry.Domain.Data.PageAccessRule" />
    </bag>
    <bag name="PageDirectoryAccessRules" inverse="true">
      <key column="UserAreaCode" />
      <one-to-many class="Cofoundry.Domain.Data.PageDirectoryAccessRule" />
    </bag>
  </class>

  <class name="Cofoundry.Domain.Data.EmailDomain" table="EmailDomain" schema="{{schema}}">
    <id name="EmailDomainId">
      <generator class="native" />
    </id>
    <property name="Name" length="255" />
    <property name="NameHash" type="binary" length="32" />
    <property name="CreateDate" />
    <bag name="Users" inverse="true">
      <key column="EmailDomainId" />
      <one-to-many class="Cofoundry.Domain.Data.User" />
    </bag>
  </class>

  <class name="Cofoundry.Domain.Data.User" table="User" schema="{{schema}}">
    <id name="UserId">
      <generator class="native" />
    </id>
    <property name="FirstName" length="32" />
    <property name="LastName" length="32" />
    <property name="DisplayName" length="150" />
    <property name="Email" length="150" />
    <property name="UniqueEmail" length="150" />
    <property name="Username" length="150" />
    <property name="UniqueUsername" length="150" />
    <property name="EmailDomainId" insert="false" update="false" />
    <many-to-one name="EmailDomain" class="Cofoundry.Domain.Data.EmailDomain" column="EmailDomainId" />
    <property name="Password">
      <column name="Password" sql-type="nvarchar(max)" />
    </property>
    <property name="PasswordHashVersion" />
    <property name="SecurityStamp">
      <column name="SecurityStamp" sql-type="nvarchar(max)" />
    </property>
    <property name="DeletedDate" />
    <property name="DeactivatedDate" />
    <property name="LastPasswordChangeDate" />
    <property name="LastSignInDate" />
    <property name="PreviousSignInDate" />
    <property name="RequirePasswordChange" />
    <property name="RoleId" insert="false" update="false" />
    <many-to-one name="Role" class="Cofoundry.Domain.Data.Role" column="RoleId" />
    <property name="UserAreaCode" type="AnsiStringFixedLength" length="3" insert="false" update="false" />
    <many-to-one name="UserArea" class="Cofoundry.Domain.Data.UserArea" column="UserAreaCode" />
    <property name="IsSystemAccount" />
    <property name="AccountVerifiedDate" />
    <property name="CreateDate" />
    <property name="CreatorId" insert="false" update="false" />
    <many-to-one name="Creator" class="Cofoundry.Domain.Data.User" column="CreatorId" />
  </class>

  <class name="Cofoundry.Domain.Data.Role" table="Role" schema="{{schema}}">
    <id name="RoleId">
      <generator class="native" />
    </id>
    <property name="Title" length="50" />
    <property name="RoleCode" type="AnsiStringFixedLength" length="3" />
    <property name="UserAreaCode" type="AnsiStringFixedLength" length="3" insert="false" update="false" />
    <many-to-one name="UserArea" class="Cofoundry.Domain.Data.UserArea" column="UserAreaCode" />
    <bag name="RolePermissions" inverse="true">
      <key column="RoleId" />
      <one-to-many class="Cofoundry.Domain.Data.RolePermission" />
    </bag>
    <bag name="PageAccessRules" inverse="true">
      <key column="RoleId" />
      <one-to-many class="Cofoundry.Domain.Data.PageAccessRule" />
    </bag>
    <bag name="PageDirectoryAccessRules" inverse="true">
      <key column="RoleId" />
      <one-to-many class="Cofoundry.Domain.Data.PageDirectoryAccessRule" />
    </bag>
  </class>

  <class name="Cofoundry.Domain.Data.Permission" table="Permission" schema="{{schema}}">
    <id name="PermissionId">
      <generator class="native" />
    </id>
    <property name="EntityDefinitionCode" type="AnsiStringFixedLength" length="6" />
    <property name="PermissionCode" type="AnsiStringFixedLength" length="6" />
    <bag name="RolePermissions" inverse="true">
      <key column="PermissionId" />
      <one-to-many class="Cofoundry.Domain.Data.RolePermission" />
    </bag>
  </class>

  <class name="Cofoundry.Domain.Data.RolePermission" table="RolePermission" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="RoleId" />
      <key-property name="PermissionId" />
    </composite-id>
    <many-to-one name="Role" class="Cofoundry.Domain.Data.Role" column="RoleId" insert="false" update="false" />
    <many-to-one name="Permission" class="Cofoundry.Domain.Data.Permission" column="PermissionId" insert="false" update="false" />
  </class>

  <class name="Cofoundry.Domain.Data.Tag" table="Tag" schema="{{schema}}">
    <id name="TagId">
      <generator class="native" />
    </id>
    <property name="TagText" length="32" />
    <property name="CreateDate" />
  </class>

  <class name="Cofoundry.Domain.Data.Locale" table="Locale" schema="{{schema}}">
    <id name="LocaleId">
      <generator class="native" />
    </id>
    <property name="ParentLocaleId" insert="false" update="false" />
    <many-to-one name="ParentLocale" class="Cofoundry.Domain.Data.Locale" column="ParentLocaleId" />
    <property name="IETFLanguageTag" length="16" />
    <property name="LocaleName" length="64" />
    <property name="IsActive" />
    <bag name="ChildLocales" inverse="true">
      <key column="ParentLocaleId" />
      <one-to-many class="Cofoundry.Domain.Data.Locale" />
    </bag>
  </class>

  <class name="Cofoundry.Domain.Data.ImageAsset" table="ImageAsset" schema="{{schema}}">
    <id name="ImageAssetId">
      <generator class="native" />
    </id>
    <property name="FileName" length="130" />
    <property name="FileNameOnDisk" type="AnsiString" length="50" />
    <property name="FileExtension" length="30" />
    <property name="VerificationToken" type="AnsiStringFixedLength" length="6" />
    <property name="WidthInPixels" />
    <property name="HeightInPixels" />
    <property name="DefaultAnchorLocation" column="ImageCropAnchorLocationId" />
    <property name="Title" length="130" />
    <property name="FileSizeInBytes" type="long" />
    <property name="FileUpdateDate" />
    <property name="CreateDate" />
    <property name="CreatorId" insert="false" update="false" />
    <many-to-one name="Creator" class="Cofoundry.Domain.Data.User" column="CreatorId" />
    <property name="UpdateDate" />
    <property name="UpdaterId" insert="false" update="false" />
    <many-to-one name="Updater" class="Cofoundry.Domain.Data.User" column="UpdaterId" />
    <bag name="ImageAssetGroupItems" inverse="true">
      <key column="ImageAssetId" />
      <one-to-many class="Cofoundry.Domain.Data.ImageAssetGroupItem" />
    </bag>
    <bag name="ImageAssetTags" inverse="true">
      <key column="ImageAssetId" />
      <one-to-many class="Cofoundry.Domain.Data.ImageAssetTag" />
    </bag>
  </class>

  <class name="Cofoundry.Domain.Data.ImageAssetTag" table="ImageAssetTag" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="ImageAssetId" />
      <key-property name="TagId" />
    </composite-id>
    <many-to-one name="ImageAsset" class="Cofoundry.Domain.Data.ImageAsset" column="ImageAssetId" insert="false" update="false" />
    <many-to-one name="Tag" class="Cofoundry.Domain.Data.Tag" column="TagId" insert="false" update="false" />
    <property name="CreateDate" />
    <property name="CreatorId" insert="false" update="false" />
    <many-to-one name="Creator" class="Cofoundry.Domain.Data.User" column="CreatorId" />
  </class>

  <class name="Cofoundry.Domain.Data.ImageAssetGroup" table="ImageAssetGroup" schema="{{schema}}">
    <id name="ImageAssetGroupId">
      <generator class="native" />
    </id>
    <property name="GroupName" length="64" />
    <property name="ParentImageAssetGroupId" insert="false" update="false" />
    <many-to-one name="ParentImageAssetGroup" class="Cofoundry.Domain.Data.ImageAssetGroup" column="ParentImageAssetGroupId" />
    <property name="CreateDate" />
    <property name="CreatorId" insert="false" update="false" />
    <many-to-one name="Creator" class="Cofoundry.Domain.Data.User" column="CreatorId" />
    <bag name="ImageAssetGroupItems" inverse="true">
      <key column="ImageAssetGroupId" />
      <one-to-many class="Cofoundry.Domain.Data.ImageAssetGroupItem" />
    </bag>
    <bag name="ChildImageAssetGroups" inverse="true">
      <key column="ParentImageAssetGroupId" />
      <one-to-many class="Cofoundry.Domain.Data.ImageAssetGroup" />
    </bag>
  </class>

  <class name="Cofoundry.Domain.Data.ImageAssetGroupItem" table="ImageAssetGroupItem" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="ImageAssetId" />
      <key-property name="ImageAssetGroupId" />
    </composite-id>
    <many-to-one name="ImageAsset" class="Cofoundry.Domain.Data.ImageAsset" column="ImageAssetId" insert="false" update="false" />
    <many-to-one name="ImageAssetGroup" class="Cofoundry.Domain.Data.ImageAssetGroup" column="ImageAssetGroupId" insert="false" update="false" />
    <property name="Ordering" />
    <property name="CreateDate" />
    <property name="CreatorId" insert="false" update="false" />
    <many-to-one name="Creator" class="Cofoundry.Domain.Data.User" column="CreatorId" />
  </class>

  <class name="Cofoundry.Domain.Data.PageTemplate" table="PageTemplate" schema="{{schema}}">
    <id name="PageTemplateId">
      <generator class="native" />
    </id>
    <property name="FileName" length="100" />
    <property name="Description">
      <column name="Description" sql-type="nvarchar(max)" />
    </property>
    <property name="CreateDate" />
    <property name="FullPath" length="400" />
    <property name="Name" length="100" />
    <property name="CustomEntityDefinitionCode" type="AnsiStringFixedLength" length="6" />
    <property name="CustomEntityModelType" length="400" />
    <property name="PageTypeId" />
    <property name="IsArchived" />
    <property name="UpdateDate" />
    <bag name="PageTemplateRegions" inverse="true">
      <key column="PageTemplateId" />
      <one-to-many class="Cofoundry.Domain.Data.PageTemplateRegion" />
    </bag>
    <bag name="PageVersions" inverse="true">
      <key column="PageTemplateId" />
      <one-to-many class="Cofoundry.Domain.Data.PageVersion" />
    </bag>
  </class>

  <class name="Cofoundry.Domain.Data.PageTemplateRegion" table="PageTemplateRegion" schema="{{schema}}">
    <id name="PageTemplateRegionId">
      <generator class="native" />
    </id>
    <property name="PageTemplateId" insert="false" update="false" />
    <many-to-one name="PageTemplate" class="Cofoundry.Domain.Data.PageTemplate" column="PageTemplateId" />
    <property name="Name" length="50" />
    <property name="IsCustomEntityRegion" />
    <property name="CreateDate" />
    <property name="UpdateDate" />
    <bag name="PageVersionBlocks" inverse="true">
      <key column="PageTemplateRegionId" />
      <one-to-many class="Cofoundry.Domain.Data.PageVersionBlock" />
    </bag>
  </class>

  <class name="Cofoundry.Domain.Data.PageBlockType" table="PageBlockType" schema="{{schema}}">
    <id name="PageBlockTypeId">
      <generator class="native" />
    </id>
    <property name="Name" length="50" />
    <property name="Description">
      <column name="Description" sql-type="nvarchar(max)" />
    </property>
    <property name="FileName" length="50" />
    <property name="IsArchived" />
    <property name="CreateDate" />
    <property name="UpdateDate" />
    <bag name="PageBlockTemplates" inverse="true">
      <key column="PageBlockTypeId" />
      <one-to-many class="Cofoundry.Domain.Data.PageBlockTypeTemplate" />
    </bag>
    <bag name="PageVersionBlocks" inverse="true">
      <key column="PageBlockTypeId" />
      <one-to-many class="Cofoundry.Domain.Data.PageVersionBlock" />
    </bag>
  </class>

  <class name="Cofoundry.Domain.Data.PageBlockTypeTemplate" table="PageBlockTypeTemplate" schema="{{schema}}">
    <id name="PageBlockTypeTemplateId">
      <generator class="native" />
    </id>
    <property name="PageBlockTypeId" insert="false" update="false" />
    <many-to-one name="PageBlockType" class="Cofoundry.Domain.Data.PageBlockType" column="PageBlockTypeId" />
    <property name="Name" length="50" />
    <property name="FileName" length="50" />
    <property name="CreateDate" />
    <property name="Description">
      <column name="Description" sql-type="nvarchar(max)" />
    </property>
  </class>

  <class name="Cofoundry.Domain.Data.PageDirectory" table="PageDirectory" schema="{{schema}}">
    <id name="PageDirectoryId">
      <generator class="native" />
    </id>
    <property name="ParentPageDirectoryId" insert="false" update="false" />
    <many-to-one name="ParentPageDirectory" class="Cofoundry.Domain.Data.PageDirectory" column="ParentPageDirectoryId" />
    <property name="Name" length="200" />
    <property name="UrlPath" length="200" />
    <property name="AccessRuleViolationActionId" />
    <property name="UserAreaCodeForSignInRedirect" type="AnsiStringFixedLength" length="3" insert="false" update="false" />
    <many-to-one name="UserAreaForSignInRedirect" class="Cofoundry.Domain.Data.UserArea" column="UserAreaCodeForSignInRedirect" />
    <property name="CreateDate" />
    <property name="CreatorId" insert="false" update="false" />
    <many-to-one name="Creator" class="Cofoundry.Domain.Data.User" column="CreatorId" />
    <bag name="Pages" inverse="true">
      <key column="PageDirectoryId" />
      <one-to-many class="Cofoundry.Domain.Data.Page" />
    </bag>
    <bag name="ChildPageDirectories" inverse="true">
      <key column="ParentPageDirectoryId" />
      <one-to-many class="Cofoundry.Domain.Data.PageDirectory" />
    </bag>
    <bag name="PageDirectoryLocales" inverse="true">
      <key column="PageDirectoryId" />
      <one-to-many class="Cofoundry.Domain.Data.PageDirectoryLocale" />
    </bag>
    <bag name="AccessRules" inverse="true">
      <key column="PageDirectoryId" />
      <one-to-many class="Cofoundry.Domain.Data.PageDirectoryAccessRule" />
    </bag>
    <bag name="AncestorPageDirectories" inverse="true">
      <key column="DescendantPageDirectoryId" />
      <one-to-many class="Cofoundry.Domain.Data.PageDirectoryClosure" />
    </bag>
    <bag name="DescendantPageDirectories" inverse="true">
      <key column="AncestorPageDirectoryId" />
      <one-to-many class="Cofoundry.Domain.Data.PageDirectoryClosure" />
    </bag>
    <one-to-one name="PageDirectoryPath" class="Cofoundry.Domain.Data.PageDirectoryPath" />
  </class>

  <class name="Cofoundry.Domain.Data.PageDirectoryPath" table="PageDirectoryPath" schema="{{schema}}">
    <id name="PageDirectoryId">
      <generator class="assigned" />
    </id>
    <one-to-one name="PageDirectory" class="Cofoundry.Domain.Data.PageDirectory" constrained="true" />
    <property name="Depth" />
    <property name="FullUrlPath">
      <column name="FullUrlPath" sql-type="nvarchar(max)" />
    </property>
  </class>

  <class name="Cofoundry.Domain.Data.PageDirectoryClosure" table="PageDirectoryClosure" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="AncestorPageDirectoryId" />
      <key-property name="DescendantPageDirectoryId" />
    </composite-id>
    <many-to-one name="AncestorPageDirectory" class="Cofoundry.Domain.Data.PageDirectory" column="AncestorPageDirectoryId" insert="false" update="false" />
    <many-to-one name="DescendantPageDirectory" class="Cofoundry.Domain.Data.PageDirectory" column="DescendantPageDirectoryId" insert="false" update="false" />
    <property name="Distance" />
  </class>

  <class name="Cofoundry.Domain.Data.PageDirectoryAccessRule" table="PageDirectoryAccessRule" schema="{{schema}}">
    <id name="PageDirectoryAccessRuleId">
      <generator class="native" />
    </id>
    <property name="PageDirectoryId" insert="false" update="false" />
    <many-to-one name="PageDirectory" class="Cofoundry.Domain.Data.PageDirectory" column="PageDirectoryId" />
    <property name="UserAreaCode" type="AnsiStringFixedLength" length="3" insert="false" update="false" />
    <many-to-one name="UserArea" class="Cofoundry.Domain.Data.UserArea" column="UserAreaCode" />
    <property name="RoleId" insert="false" update="false" />
    <many-to-one name="Role" class="Cofoundry.Domain.Data.Role" column="RoleId" />
    <property name="CreateDate" />
    <property name="CreatorId" insert="false" update="false" />
    <many-to-one name="Creator" class="Cofoundry.Domain.Data.User" column="CreatorId" />
  </class>

  <class name="Cofoundry.Domain.Data.PageDirectoryLocale" table="PageDirectoryLocale" schema="{{schema}}">
    <id name="PageDirectoryLocaleId">
      <generator class="native" />
    </id>
    <property name="PageDirectoryId" insert="false" update="false" />
    <many-to-one name="PageDirectory" class="Cofoundry.Domain.Data.PageDirectory" column="PageDirectoryId" />
    <property name="LocaleId" insert="false" update="false" />
    <many-to-one name="Locale" class="Cofoundry.Domain.Data.Locale" column="LocaleId" />
    <property name="UrlPath" length="64" />
    <property name="CreateDate" />
    <property name="CreatorId" insert="false" update="false" />
    <many-to-one name="Creator" class="Cofoundry.Domain.Data.User" column="CreatorId" />
  </class>

  <class name="Cofoundry.Domain.Data.PageGroup" table="PageGroup" schema="{{schema}}">
    <id name="PageGroupId">
      <generator class="native" />
    </id>
    <property name="GroupName" length="64" />
    <property name="ParentGroupId" column="ParentPageGroupId" insert="false" update="false" />
    <many-to-one name="ParentPageGroup" class="Cofoundry.Domain.Data.PageGroup" column="ParentPageGroupId" />
    <property name="CreateDate" />
    <property name="CreatorId" insert="false" update="false" />
    <many-to-one name="Creator" class="Cofoundry.Domain.Data.User" column="CreatorId" />
    <bag name="PageGroupItems" inverse="true">
      <key column="PageGroupId" />
      <one-to-many class="Cofoundry.Domain.Data.PageGroupItem" />
    </bag>
    <bag name="ChildPageGroups" inverse="true">
      <key column="ParentPageGroupId" />
      <one-to-many class="Cofoundry.Domain.Data.PageGroup" />
    </bag>
  </class>

  <class name="Cofoundry.Domain.Data.PageGroupItem" table="PageGroupItem" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="PageId" />
      <key-property name="PageGroupId" />
    </composite-id>
    <many-to-one name="Page" class="Cofoundry.Domain.Data.Page" column="PageId" insert="false" update="false" />
    <many-to-one name="PageGroup" class="Cofoundry.Domain.Data.PageGroup" column="PageGroupId" insert="false" update="false" />
    <property name="Ordering" />
    <property name="CreateDate" />
    <property name="CreatorId" insert="false" update="false" />
    <many-to-one name="Creator" class="Cofoundry.Domain.Data.User" column="CreatorId" />
  </class>

  <class name="Cofoundry.Domain.Data.Page" table="Page" schema="{{schema}}">
    <id name="PageId">
      <generator class="native" />
    </id>
    <property name="PageDirectoryId" insert="false" update="false" />
    <many-to-one name="PageDirectory" class="Cofoundry.Domain.Data.PageDirectory" column="PageDirectoryId" />
    <property name="LocaleId" insert="false" update="false" />
    <many-to-one name="Locale" class="Cofoundry.Domain.Data.Locale" column="LocaleId" />
    <property name="UrlPath" length="200" />
    <property name="PageTypeId" />
    <property name="CustomEntityDefinitionCode" type="AnsiStringFixedLength" length="6" />
    <property name="PublishStatusCode" type="AnsiStringFixedLength" length="1" />
    <property name="PublishDate" />
    <property name="LastPublishDate" />
    <property name="AccessRuleViolationActionId" />
    <property name="UserAreaCodeForSignInRedirect" type="AnsiStringFixedLength" length="3" insert="false" update="false" />
    <many-to-one name="UserAreaForSignInRedirect" class="Cofoundry.Domain.Data.UserArea" column="UserAreaCodeForSignInRedirect" />
    <property name="CreateDate" />
    <property name="CreatorId" insert="false" update="false" />
    <many-to-one name="Creator" class="Cofoundry.Domain.Data.User" column="CreatorId" />
    <bag name="PageGroupItems" inverse="true">
      <key column="PageId" />
      <one-to-many class="Cofoundry.Domain.Data.PageGroupItem" />
    </bag>
    <bag name="PageTags" inverse="true">
      <key column="PageId" />
      <one-to-many class="Cofoundry.Domain.Data.PageTag" />
    </bag>
    <bag name="PageVersions" inverse="true">
      <key column="PageId" />
      <one-to-many class="Cofoundry.Domain.Data.PageVersion" />
    </bag>
    <bag name="PagePublishStatusQueries" inverse="true">
      <key column="PageId" />
      <one-to-many class="Cofoundry.Domain.Data.PagePublishStatusQuery" />
    </bag>
    <bag name="AccessRules" inverse="true">
      <key column="PageId" />
      <one-to-many class="Cofoundry.Domain.Data.PageAccessRule" />
    </bag>
  </class>

  <class name="Cofoundry.Domain.Data.PageAccessRule" table="PageAccessRule" schema="{{schema}}">
    <id name="PageAccessRuleId">
      <generator class="native" />
    </id>
    <property name="PageId" insert="false" update="false" />
    <many-to-one name="Page" class="Cofoundry.Domain.Data.Page" column="PageId" />
    <property name="UserAreaCode" type="AnsiStringFixedLength" length="3" insert="false" update="false" />
    <many-to-one name="UserArea" class="Cofoundry.Domain.Data.UserArea" column="UserAreaCode" />
    <property name="RoleId" insert="false" update="false" />
    <many-to-one name="Role" class="Cofoundry.Domain.Data.Role" column="RoleId" />
    <property name="CreateDate" />
    <property name="CreatorId" insert="false" update="false" />
    <many-to-one name="Creator" class="Cofoundry.Domain.Data.User" column="CreatorId" />
  </class>

  <class name="Cofoundry.Domain.Data.PageTag" table="PageTag" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="PageId" />
      <key-property name="TagId" />
    </composite-id>
    <many-to-one name="Page" class="Cofoundry.Domain.Data.Page" column="PageId" insert="false" update="false" />
    <many-to-one name="Tag" class="Cofoundry.Domain.Data.Tag" column="TagId" insert="false" update="false" />
    <property name="CreateDate" />
    <property name="CreatorId" insert="false" update="false" />
    <many-to-one name="Creator" class="Cofoundry.Domain.Data.User" column="CreatorId" />
  </class>

  <class name="Cofoundry.Domain.Data.PageVersion" table="PageVersion" schema="{{schema}}">
    <id name="PageVersionId">
      <generator class="native" />
    </id>
    <property name="PageId" insert="false" update="false" />
    <many-to-one name="Page" class="Cofoundry.Domain.Data.Page" column="PageId" />
    <property name="PageTemplateId" insert="false" update="false" />
    <many-to-one name="PageTemplate" class="Cofoundry.Domain.Data.PageTemplate" column="PageTemplateId" />
    <property name="DisplayVersion" />
    <property name="Title" length="300" />
    <property name="MetaDescription" length="300" />
    <property name="WorkFlowStatusId" />
    <property name="ExcludeFromSitemap" />
    <property name="OpenGraphTitle" length="300" />
    <property name="OpenGraphDescription">
      <column name="OpenGraphDescription" sql-type="nvarchar(max)" />
    </property>
    <property name="OpenGraphImageId" insert="false" update="false" />
    <many-to-one name="OpenGraphImageAsset" class="Cofoundry.Domain.Data.ImageAsset" column="OpenGraphImageId" />
    <property name="CreateDate" />
    <property name="CreatorId" insert="false" update="false" />
    <many-to-one name="Creator" class="Cofoundry.Domain.Data.User" column="CreatorId" />
    <bag name="PagePublishStatusQueries" inverse="true">
      <key column="PageVersionId" />
      <one-to-many class="Cofoundry.Domain.Data.PagePublishStatusQuery" />
    </bag>
    <bag name="PageVersionBlocks" inverse="true">
      <key column="PageVersionId" />
      <one-to-many class="Cofoundry.Domain.Data.PageVersionBlock" />
    </bag>
  </class>

  <class name="Cofoundry.Domain.Data.PageVersionBlock" table="PageVersionBlock" schema="{{schema}}">
    <id name="PageVersionBlockId">
      <generator class="native" />
    </id>
    <property name="PageVersionId" insert="false" update="false" />
    <many-to-one name="PageVersion" class="Cofoundry.Domain.Data.PageVersion" column="PageVersionId" />
    <property name="PageTemplateRegionId" insert="false" update="false" />
    <many-to-one name="PageTemplateRegion" class="Cofoundry.Domain.Data.PageTemplateRegion" column="PageTemplateRegionId" />
    <property name="PageBlockTypeId" insert="false" update="false" />
    <many-to-one name="PageBlockType" class="Cofoundry.Domain.Data.PageBlockType" column="PageBlockTypeId" />
    <property name="SerializedData">
      <column name="SerializedData" sql-type="nvarchar(max)" />
    </property>
    <property name="Ordering" />
    <property name="PageBlockTypeTemplateId" insert="false" update="false" />
    <many-to-one name="PageBlockTypeTemplate" class="Cofoundry.Domain.Data.PageBlockTypeTemplate" column="PageBlockTypeTemplateId" />
    <property name="CreateDate" />
    <property name="CreatorId" insert="false" update="false" />
    <many-to-one name="Creator" class="Cofoundry.Domain.Data.User" column="CreatorId" />
    <property name="UpdateDate" />
  </class>

  <class name="Cofoundry.Domain.Data.PagePublishStatusQuery" table="PagePublishStatusQuery" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="PageId" />
      <key-property name="PublishStatusQueryId" type="short" />
    </composite-id>
    <many-to-one name="Page" class="Cofoundry.Domain.Data.Page" column="PageId" insert="false" update="false" />
    <property name="PageVersionId" insert="false" update="false" />
    <many-to-one name="PageVersion" class="Cofoundry.Domain.Data.PageVersion" column="PageVersionId" />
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

FILE: GetAllPageGroupSummaries.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupSummariesQuery
{
    public static IQueryable<PageGroup> GetAllPageGroupSummaries(ISession session)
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

FILE: GetInheritedPageAccessRules.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetInheritedPageAccessRulesQuery
{
    public static IQueryable<PageDirectoryClosure> GetInheritedPageAccessRules(ISession session, int pageDirectoryId)
    {
        return session.Query<PageDirectoryClosure>()
            .Where(d => d.DescendantPageDirectoryId == pageDirectoryId && d.AncestorPageDirectory.AccessRules.Any())
            .OrderByDescending(d => d.Distance);
    }
}
```

FILE: GetPageDetailsById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageDetailsByIdQuery
{
    public static IQueryable<PageVersion> GetPageDetailsById(ISession session, int pageId, int draftWorkFlowStatusId, int publishedWorkFlowStatusId)
    {
        return session.Query<PageVersion>()
            .Where(v => !v.PageTemplate.IsArchived)
            .Where(v => v.PageId == pageId)
            .OrderByDescending(v => v.WorkFlowStatusId == draftWorkFlowStatusId ? 1 : 0)
            .ThenByDescending(v => v.WorkFlowStatusId == publishedWorkFlowStatusId ? 1 : 0)
            .ThenByDescending(v => v.CreateDate);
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

FILE: GetInheritedPageDirectoryAccessRules.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetInheritedPageDirectoryAccessRulesQuery
{
    public static IQueryable<PageDirectoryClosure> GetInheritedPageDirectoryAccessRules(ISession session, int pageDirectoryId)
    {
        return session.Query<PageDirectoryClosure>()
            .Where(d => d.DescendantPageDirectoryId == pageDirectoryId)
            .Where(d => d.AncestorPageDirectoryId != d.DescendantPageDirectoryId)
            .Where(d => d.AncestorPageDirectory.AccessRules.Any())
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

FILE: GetPageDirectoryTree.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryTreeQuery
{
    public static IQueryable<PageDirectory> GetPageDirectoryTree(ISession session)
    {
        return session.Query<PageDirectory>();
    }
}
```

FILE: GetPageRegionDetailsByPageVersionId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageRegionDetailsByPageVersionIdQuery
{
    public static IQueryable<PageTemplateRegion> GetPageRegionDetailsByPageVersionId(ISession session, int pageVersionId)
    {
        return session.Query<PageTemplateRegion>()
            .Where(s => !s.IsCustomEntityRegion)
            .Where(s => s.PageTemplate.PageVersions.Any(v => v.PageVersionId == pageVersionId))
            .OrderBy(s => s.UpdateDate);
    }
}
```

FILE: GetPageRenderDetailsById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdQuery
{
    public static IQueryable<PageVersion> GetPageRenderDetailsById(ISession session, int pageId, int? pageVersionId, short? publishStatusQueryId)
    {
        if (publishStatusQueryId.HasValue)
        {
            var statusId = publishStatusQueryId.Value;
            return session.Query<PageVersion>()
                .Where(v => v.PageId == pageId)
                .Where(v => v.PagePublishStatusQueries.Any(q => q.PublishStatusQueryId == statusId));
        }

        if (!pageVersionId.HasValue)
        {
            throw new InvalidOperationException("A PageVersionId must be included in the query to use PublishStatusQuery.SpecificVersion");
        }

        var versionId = pageVersionId.Value;
        return session.Query<PageVersion>()
            .Where(v => !v.PageTemplate.IsArchived)
            .Where(v => v.PageId == pageId)
            .Where(v => v.PageVersionId == versionId);
    }
}
```

FILE: GetPageRenderDetailsByIdRange.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdRangeQuery
{
    public static IQueryable<PageVersion> GetPageRenderDetailsByIdRange(ISession session, IEnumerable<int> pageIds, short publishStatusQueryId)
    {
        return session.Query<PageVersion>()
            .Where(v => pageIds.Contains(v.PageId))
            .Where(v => v.PagePublishStatusQueries.Any(q => q.PublishStatusQueryId == publishStatusQueryId));
    }
}
```

FILE: GetPageRenderSummaryById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderSummaryByIdQuery
{
    public static IQueryable<PageVersion> GetPageRenderSummaryById(ISession session, int pageId, int? pageVersionId, short? publishStatusQueryId)
    {
        if (publishStatusQueryId.HasValue)
        {
            var statusId = publishStatusQueryId.Value;
            return session.Query<PageVersion>()
                .Where(v => v.PageId == pageId)
                .Where(v => v.PagePublishStatusQueries.Any(q => q.PublishStatusQueryId == statusId));
        }

        if (!pageVersionId.HasValue)
        {
            throw new InvalidOperationException("A PageVersionId must be included in the query to use PublishStatusQuery.SpecificVersion");
        }

        var versionId = pageVersionId.Value;
        return session.Query<PageVersion>()
            .Where(v => !v.PageTemplate.IsArchived)
            .Where(v => v.PageId == pageId)
            .Where(v => v.PageVersionId == versionId);
    }
}
```

FILE: GetPageRouteLookup.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQuery
{
    public static IQueryable<Page> GetPageRouteLookup(ISession session)
    {
        return session.Query<Page>();
    }
}
```

FILE: GetPageSummariesByIdRange.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageSummariesByIdRangeQuery
{
    public static IQueryable<Page> GetPageSummariesByIdRange(ISession session, IEnumerable<int> pageIds, short latestPublishStatusQueryId)
    {
        return session.Query<Page>()
            .Where(p => pageIds.Contains(p.PageId))
            .Where(p => p.PagePublishStatusQueries.Any(q => q.PublishStatusQueryId == latestPublishStatusQueryId && !q.PageVersion.PageTemplate.IsArchived));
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

FILE: GetPageVersionBlockRenderDetailsById.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdQuery
{
    public static IQueryable<PageVersionBlock> GetPageVersionBlockRenderDetailsById(ISession session, int pageVersionBlockId)
    {
        return session.Query<PageVersionBlock>()
            .Where(p => !p.PageBlockType.IsArchived)
            .Where(m => m.PageVersionBlockId == pageVersionBlockId);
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

FILE: GetPageVersionSummariesByPageId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionSummariesByPageIdQuery
{
    public static IQueryable<PageVersion> GetPageVersionSummariesByPageId(ISession session, int pageId, int draftWorkFlowStatusId)
    {
        return session.Query<PageVersion>()
            .Where(v => !v.PageTemplate.IsArchived)
            .Where(v => v.PageId == pageId)
            .OrderByDescending(v => v.WorkFlowStatusId == draftWorkFlowStatusId ? 1 : 0)
            .ThenByDescending(v => v.CreateDate);
    }
}
```

FILE: GetRoleDetailsByRoleCode.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetRoleDetailsByRoleCodeQuery
{
    public static IQueryable<Role> GetRoleDetailsByRoleCode(ISession session)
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
    public static IQueryable<Page> GetUpdatePageAccessRuleSetCommandById(ISession session, int pageId)
    {
        return session.Query<Page>()
            .Where(i => i.PageId == pageId);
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
    public static IQueryable<Page> GetUpdatePageCommandById(ISession session, int pageId)
    {
        return session.Query<Page>()
            .Where(i => i.PageId == pageId);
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
    public static IQueryable<PageDirectory> GetUpdatePageDirectoryAccessRuleSetCommandById(ISession session, int pageDirectoryId)
    {
        return session.Query<PageDirectory>()
            .Where(i => i.PageDirectoryId == pageDirectoryId);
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
    public static IQueryable<PageDirectory> GetUpdatePageDirectoryCommandById(ISession session, int pageDirectoryId)
    {
        return session.Query<PageDirectory>()
            .Where(i => i.PageDirectoryId == pageDirectoryId);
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
    public static IQueryable<PageVersion> GetUpdatePageDraftVersionCommandById(ISession session, int pageId, int draftWorkFlowStatusId)
    {
        return session.Query<PageVersion>()
            .Where(v => !v.PageTemplate.IsArchived)
            .Where(v => v.PageId == pageId)
            .Where(v => v.WorkFlowStatusId == draftWorkFlowStatusId);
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
    public static IQueryable<PageVersionBlock> GetUpdatePageVersionBlockCommandById(ISession session, int pageVersionBlockId)
    {
        return session.Query<PageVersionBlock>()
            .Where(b => b.PageVersionBlockId == pageVersionBlockId);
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
    public static IQueryable<User> GetUpdateUserCommandById(ISession session, int userId)
    {
        return session.Query<User>()
            .Where(u => u.DeletedDate == null)
            .Where(u => !u.IsSystemAccount)
            .Where(u => u.UserId == userId);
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
    public static IQueryable<User> GetUserMicroSummaryByUsername(ISession session, string userAreaCode, string uniqueUsername)
    {
        return session.Query<User>()
            .Where(u => u.UserAreaCode == userAreaCode)
            .Where(u => u.UniqueUsername == uniqueUsername);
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

FILE: ValidateUserAccountVerificationByEmail.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class ValidateUserAccountVerificationByEmailQuery
{
    public static IQueryable<User> ValidateUserAccountVerificationByEmail(ISession session, int userId)
    {
        return session.Query<User>()
            .Where(u => u.UserId == userId);
    }
}
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact model version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace Cofoundry.Domain.Data is kept for all entity classes and for all query classes; the Cofoundry.Domain.Internal and Cofoundry.Domain handler namespaces are not reproduced.",
    "Entity classes carry only mapped state as public virtual properties with no attributes. Domain methods, interfaces (IUpdateAuditable, IEntityTag, ...), Obsolete attributes, EF field-keyword getters that throw, and the EF navigation guards are dropped; navigations are plain virtual properties initialised with null! or empty collections.",
    "CofoundryDbContext.cs is not translated to a class: its DbSets correspond to session.Query<T>() and its OnModelCreating/Map classes are replaced by the single XML mapping document. HasDefaultSchema is replaced by schema=\"{{schema}}\" on every class.",
    "All Map classes (EmailDomainMap, ImageAssetMap, ... UserMap, UserAreaMap) are translated into Cofoundry.Domain.Data.hbm.xml; one mapping file for all classes; no assembly attribute is written, the build supplies it.",
    "Identity columns use generator class native; non-identity keys (UserArea, PageDirectoryPath) use assigned.",
    "Composite keys (RolePermission, ImageAssetTag, ImageAssetGroupItem, PageDirectoryClosure, PageGroupItem, PageTag, PagePublishStatusQuery) are mapped as composite-id mapped=\"true\" with key-property entries; the navigation many-to-one on the same column is insert=false update=false.",
    "Foreign key int/char properties are mapped read-only (insert=false update=false) and the many-to-one navigation owns the column; the caller writes the navigation.",
    "PageDirectoryPath shares its primary key with PageDirectory: one-to-one constrained on the PageDirectoryPath side, one-to-one without property-ref on the PageDirectory side.",
    "char(n) columns are AnsiStringFixedLength, varchar(50) is AnsiString, nvarchar(max) columns use a column element with sql-type nvarchar(max), binary(32) is binary length 32.",
    "PageGroup.ParentGroupId maps to column ParentPageGroupId, and ImageAsset.DefaultAnchorLocation maps to column ImageCropAnchorLocationId, as the input Map classes state.",
    "Collections are mapped as inverse bags with default lazy loading; the EF Include calls are not replicated, so related collections load on access within the session. Read-only (AsNoTracking) behaviour is not replicated; the rows returned are the same because no query writes.",
    "Each query returns IQueryable<entity> over session.Query<entity>() as required by the LINQ form; the caller applies FirstOrDefault, SingleOrDefault, ToArray, paging or ToDictionary. Projections into micro summaries, query models, commands and DTOs are not translated and are left to the caller.",
    "Query methods take their parameters under the names of the source variables (userAreaCode, uniqueUsername, pageId, userId, pageDirectoryIds, pageVersionBlockIds, ...).",
    "Enum values (WorkFlowStatus, PublishStatusQuery) are passed as int or short parameters because the enum definitions are not in the input; the caller supplies the numeric values.",
    "Ordering by a boolean expression (EF OrderByDescending(x => x.Status == Draft)) is written as OrderByDescending(x => cond ? 1 : 0).",
    "Extension methods FilterActive, FilterByStatus, FilterByPageId, FilterByDescendantId, FilterNotSelfReferencing, FilterCanSignIn and FilterById are not in the input. FilterActive is assumed to add no filter; FilterByStatus is approximated by PublishStatusQueryId equality with the caller-supplied id, without the execution-date check.",
    "GetPageRenderDetailsById and GetPageRenderSummaryById take pageVersionId (SpecificVersion branch) or publishStatusQueryId (the status branch that the input only shows as commented code and an undefined queryResult); the status branch is translated as a PageVersion that has a PagePublishStatusQuery row for the page and status, without the archived-template filter the input's commented code does not have.",
    "The handlers' secondary queries are not translated as separate files: the inherited-rule queries are translated (GetInheritedPageAccessRules, GetInheritedPageDirectoryAccessRules); the page-block list queries in GetPageRegionDetailsByPageVersionId, GetPageRenderDetailsByIdRange and GetPageRenderDetailsById; the PageVersionBlock ordering query in GetPageVersionBlockRenderDetailsById; the tags query in GetUpdatePageCommandById; the latest-status page-version query in GetPageRouteLookup (pages only) and the page-version, template and access-rule lookups in GetPageRouteLookup; the role-code lookup by id in GetRoleDetailsByRoleCode; the email-only projection in ValidateUserAccountVerificationByEmail; the log-attempt and rehash commands in AuthenticateUserCredentials; and the counts in GetPageTemplateDetailsById.",
    "Handler code that does not compile in the input (undefined variables such as dbRegions, queryResult, blockType, template, and commented-out query bodies with their missing return statements) is not reproduced; the translated queries follow the commented EF queries where the live code is missing.",
    "Input entity-name defects are not carried over: the nameof(Creator) in the Updater and PageDirectoryLocale.PageDirectory getters are EF guard messages and have no equivalent.",
    "DB triggers named in HasTrigger (Cofoundry.ImageAsset_CascadeDelete and the others) are not mapped, as NHibernate has no trigger mapping; they keep firing in the database.",
    "The DateTime columns are datetime2 and the EF IsUtc conversions are not replicated; the process is in UTC, so values are read and written as they are.",
    "Composite-id entities are mapped with mapped=\"true\", so the entity class is its own identifier; Equals and GetHashCode are not written.",
    "Nullable reference type annotations follow the column nullability of the input entity classes; non-nullable reference navigations are initialised with null! as the EF navigation guards would require a non-null value."
  ]
}
```