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

    public virtual int GetId()
    {
        return PageDirectoryId;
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

    public virtual int GetId()
    {
        return PageDirectoryAccessRuleId;
    }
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

    public override bool Equals(object? obj) =>
        obj is PageGroupItem other && PageId == other.PageId && PageGroupId == other.PageGroupId;

    public override int GetHashCode() => HashCode.Combine(PageId, PageGroupId);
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

    public virtual int GetVersionBlockId()
    {
        return PageVersionBlockId;
    }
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

    public virtual ICollection<User> Users { get; set; } = new List<User>();

    public virtual ICollection<PageAccessRule> PageAccessRules { get; set; } = new List<PageAccessRule>();

    public virtual ICollection<PageDirectoryAccessRule> PageDirectoryAccessRules { get; set; } = new List<PageDirectoryAccessRule>();
}
```

FILE: Cofoundry.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" default-lazy="true">

  <class name="Cofoundry.Domain.Data.EmailDomain" table="EmailDomain" schema="{{schema}}">
    <id name="EmailDomainId" column="EmailDomainId">
      <generator class="identity" />
    </id>
    <property name="Name" length="255" not-null="true" />
    <property name="NameHash" type="Binary" length="32" not-null="true" />
    <property name="CreateDate" not-null="true" />
    <set name="Users" inverse="true">
      <key column="EmailDomainId" />
      <one-to-many class="Cofoundry.Domain.Data.User" />
    </set>
  </class>

  <class name="Cofoundry.Domain.Data.UserArea" table="UserArea" schema="{{schema}}">
    <id name="UserAreaCode" column="UserAreaCode" type="AnsiStringFixedLength" length="3">
      <generator class="assigned" />
    </id>
    <property name="Name" length="20" />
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

  <class name="Cofoundry.Domain.Data.User" table="`User`" schema="{{schema}}">
    <id name="UserId" column="UserId">
      <generator class="identity" />
    </id>
    <property name="FirstName" length="32" />
    <property name="LastName" length="32" />
    <property name="DisplayName" length="150" />
    <property name="Email" length="150" />
    <property name="UniqueEmail" length="150" />
    <property name="Username" length="150" not-null="true" />
    <property name="UniqueUsername" length="150" not-null="true" />
    <property name="EmailDomainId" />
    <property name="Password" length="2147483647" />
    <property name="PasswordHashVersion" />
    <property name="SecurityStamp" length="2147483647" not-null="true" />
    <property name="DeletedDate" />
    <property name="DeactivatedDate" />
    <property name="LastPasswordChangeDate" not-null="true" />
    <property name="LastSignInDate" />
    <property name="PreviousSignInDate" />
    <property name="RequirePasswordChange" not-null="true" />
    <property name="RoleId" not-null="true" />
    <property name="UserAreaCode" type="AnsiStringFixedLength" length="3" not-null="true" />
    <property name="IsSystemAccount" />
    <property name="AccountVerifiedDate" />
    <property name="CreateDate" not-null="true" />
    <property name="CreatorId" />
    <many-to-one name="EmailDomain" class="Cofoundry.Domain.Data.EmailDomain" column="EmailDomainId" insert="false" update="false" />
    <many-to-one name="Role" class="Cofoundry.Domain.Data.Role" column="RoleId" insert="false" update="false" />
    <many-to-one name="UserArea" class="Cofoundry.Domain.Data.UserArea" column="UserAreaCode" insert="false" update="false" />
    <many-to-one name="Creator" class="Cofoundry.Domain.Data.User" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="Cofoundry.Domain.Data.Role" table="Role" schema="{{schema}}">
    <id name="RoleId" column="RoleId">
      <generator class="identity" />
    </id>
    <property name="Title" length="50" not-null="true" />
    <property name="RoleCode" type="AnsiStringFixedLength" length="3" />
    <property name="UserAreaCode" type="AnsiStringFixedLength" length="3" not-null="true" />
    <many-to-one name="UserArea" class="Cofoundry.Domain.Data.UserArea" column="UserAreaCode" insert="false" update="false" />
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

  <class name="Cofoundry.Domain.Data.Permission" table="Permission" schema="{{schema}}">
    <id name="PermissionId" column="PermissionId">
      <generator class="identity" />
    </id>
    <property name="EntityDefinitionCode" type="AnsiStringFixedLength" length="6" />
    <property name="PermissionCode" type="AnsiStringFixedLength" length="6" not-null="true" />
    <set name="RolePermissions" inverse="true">
      <key column="PermissionId" />
      <one-to-many class="Cofoundry.Domain.Data.RolePermission" />
    </set>
  </class>

  <class name="Cofoundry.Domain.Data.RolePermission" table="RolePermission" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="RoleId" column="RoleId" />
      <key-property name="PermissionId" column="PermissionId" />
    </composite-id>
    <many-to-one name="Role" class="Cofoundry.Domain.Data.Role" column="RoleId" insert="false" update="false" />
    <many-to-one name="Permission" class="Cofoundry.Domain.Data.Permission" column="PermissionId" insert="false" update="false" />
  </class>

  <class name="Cofoundry.Domain.Data.Locale" table="Locale" schema="{{schema}}">
    <id name="LocaleId" column="LocaleId">
      <generator class="identity" />
    </id>
    <property name="ParentLocaleId" />
    <property name="IETFLanguageTag" length="16" not-null="true" />
    <property name="LocaleName" length="64" not-null="true" />
    <property name="IsActive" not-null="true" />
    <many-to-one name="ParentLocale" class="Cofoundry.Domain.Data.Locale" column="ParentLocaleId" insert="false" update="false" />
    <set name="ChildLocales" inverse="true">
      <key column="ParentLocaleId" />
      <one-to-many class="Cofoundry.Domain.Data.Locale" />
    </set>
  </class>

  <class name="Cofoundry.Domain.Data.Tag" table="Tag" schema="{{schema}}">
    <id name="TagId" column="TagId">
      <generator class="identity" />
    </id>
    <property name="TagText" length="32" not-null="true" />
    <property name="CreateDate" not-null="true" />
  </class>

  <class name="Cofoundry.Domain.Data.ImageAsset" table="ImageAsset" schema="{{schema}}">
    <id name="ImageAssetId" column="ImageAssetId">
      <generator class="identity" />
    </id>
    <property name="FileName" length="130" not-null="true" />
    <property name="FileNameOnDisk" type="AnsiString" length="50" not-null="true" />
    <property name="FileExtension" length="30" not-null="true" />
    <property name="VerificationToken" type="AnsiStringFixedLength" length="6" not-null="true" />
    <property name="WidthInPixels" not-null="true" />
    <property name="HeightInPixels" not-null="true" />
    <property name="DefaultAnchorLocation" column="ImageCropAnchorLocationId" />
    <property name="Title" length="130" not-null="true" />
    <property name="FileSizeInBytes" not-null="true" />
    <property name="FileUpdateDate" not-null="true" />
    <property name="CreateDate" not-null="true" />
    <property name="CreatorId" not-null="true" />
    <property name="UpdateDate" not-null="true" />
    <property name="UpdaterId" not-null="true" />
    <many-to-one name="Creator" class="Cofoundry.Domain.Data.User" column="CreatorId" insert="false" update="false" />
    <many-to-one name="Updater" class="Cofoundry.Domain.Data.User" column="UpdaterId" insert="false" update="false" />
    <set name="ImageAssetGroupItems" inverse="true">
      <key column="ImageAssetId" />
      <one-to-many class="Cofoundry.Domain.Data.ImageAssetGroupItem" />
    </set>
    <set name="ImageAssetTags" inverse="true">
      <key column="ImageAssetId" />
      <one-to-many class="Cofoundry.Domain.Data.ImageAssetTag" />
    </set>
  </class>

  <class name="Cofoundry.Domain.Data.ImageAssetTag" table="ImageAssetTag" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="ImageAssetId" column="ImageAssetId" />
      <key-property name="TagId" column="TagId" />
    </composite-id>
    <property name="CreateDate" not-null="true" />
    <property name="CreatorId" not-null="true" />
    <many-to-one name="ImageAsset" class="Cofoundry.Domain.Data.ImageAsset" column="ImageAssetId" insert="false" update="false" />
    <many-to-one name="Tag" class="Cofoundry.Domain.Data.Tag" column="TagId" insert="false" update="false" />
    <many-to-one name="Creator" class="Cofoundry.Domain.Data.User" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="Cofoundry.Domain.Data.ImageAssetGroup" table="ImageAssetGroup" schema="{{schema}}">
    <id name="ImageAssetGroupId" column="ImageAssetGroupId">
      <generator class="identity" />
    </id>
    <property name="GroupName" length="64" not-null="true" />
    <property name="ParentImageAssetGroupId" />
    <property name="CreateDate" not-null="true" />
    <property name="CreatorId" not-null="true" />
    <many-to-one name="ParentImageAssetGroup" class="Cofoundry.Domain.Data.ImageAssetGroup" column="ParentImageAssetGroupId" insert="false" update="false" />
    <many-to-one name="Creator" class="Cofoundry.Domain.Data.User" column="CreatorId" insert="false" update="false" />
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
    <property name="Ordering" not-null="true" />
    <property name="CreateDate" not-null="true" />
    <property name="CreatorId" not-null="true" />
    <many-to-one name="ImageAsset" class="Cofoundry.Domain.Data.ImageAsset" column="ImageAssetId" insert="false" update="false" />
    <many-to-one name="ImageAssetGroup" class="Cofoundry.Domain.Data.ImageAssetGroup" column="ImageAssetGroupId" insert="false" update="false" />
    <many-to-one name="Creator" class="Cofoundry.Domain.Data.User" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="Cofoundry.Domain.Data.PageTemplate" table="PageTemplate" schema="{{schema}}">
    <id name="PageTemplateId" column="PageTemplateId">
      <generator class="identity" />
    </id>
    <property name="PageTypeId" not-null="true" />
    <property name="FileName" length="100" not-null="true" />
    <property name="FullPath" length="400" not-null="true" />
    <property name="Name" length="100" not-null="true" />
    <property name="Description" length="2147483647" />
    <property name="CustomEntityDefinitionCode" type="AnsiStringFixedLength" length="6" />
    <property name="CustomEntityModelType" length="400" />
    <property name="IsArchived" not-null="true" />
    <property name="CreateDate" not-null="true" />
    <property name="UpdateDate" not-null="true" />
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
    <id name="PageTemplateRegionId" column="PageTemplateRegionId">
      <generator class="identity" />
    </id>
    <property name="PageTemplateId" not-null="true" />
    <property name="Name" length="50" not-null="true" />
    <property name="IsCustomEntityRegion" not-null="true" />
    <property name="CreateDate" not-null="true" />
    <property name="UpdateDate" not-null="true" />
    <many-to-one name="PageTemplate" class="Cofoundry.Domain.Data.PageTemplate" column="PageTemplateId" insert="false" update="false" />
    <set name="PageVersionBlocks" inverse="true">
      <key column="PageTemplateRegionId" />
      <one-to-many class="Cofoundry.Domain.Data.PageVersionBlock" />
    </set>
  </class>

  <class name="Cofoundry.Domain.Data.PageBlockType" table="PageBlockType" schema="{{schema}}">
    <id name="PageBlockTypeId" column="PageBlockTypeId">
      <generator class="identity" />
    </id>
    <property name="Name" length="50" not-null="true" />
    <property name="Description" length="2147483647" />
    <property name="FileName" length="50" not-null="true" />
    <property name="IsArchived" not-null="true" />
    <property name="CreateDate" not-null="true" />
    <property name="UpdateDate" not-null="true" />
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
    <id name="PageBlockTypeTemplateId" column="PageBlockTypeTemplateId">
      <generator class="identity" />
    </id>
    <property name="PageBlockTypeId" not-null="true" />
    <property name="Name" length="50" not-null="true" />
    <property name="FileName" length="50" not-null="true" />
    <property name="CreateDate" not-null="true" />
    <property name="Description" length="2147483647" />
    <many-to-one name="PageBlockType" class="Cofoundry.Domain.Data.PageBlockType" column="PageBlockTypeId" insert="false" update="false" />
  </class>

  <class name="Cofoundry.Domain.Data.PageDirectory" table="PageDirectory" schema="{{schema}}">
    <id name="PageDirectoryId" column="PageDirectoryId">
      <generator class="identity" />
    </id>
    <property name="ParentPageDirectoryId" />
    <property name="Name" length="200" />
    <property name="UrlPath" length="200" not-null="true" />
    <property name="AccessRuleViolationActionId" />
    <property name="UserAreaCodeForSignInRedirect" type="AnsiStringFixedLength" length="3" />
    <property name="CreateDate" not-null="true" />
    <property name="CreatorId" not-null="true" />
    <many-to-one name="ParentPageDirectory" class="Cofoundry.Domain.Data.PageDirectory" column="ParentPageDirectoryId" insert="false" update="false" />
    <many-to-one name="UserAreaForSignInRedirect" class="Cofoundry.Domain.Data.UserArea" column="UserAreaCodeForSignInRedirect" insert="false" update="false" />
    <many-to-one name="Creator" class="Cofoundry.Domain.Data.User" column="CreatorId" insert="false" update="false" />
    <one-to-one name="PageDirectoryPath" class="Cofoundry.Domain.Data.PageDirectoryPath" />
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
  </class>

  <class name="Cofoundry.Domain.Data.PageDirectoryClosure" table="PageDirectoryClosure" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="AncestorPageDirectoryId" column="AncestorPageDirectoryId" />
      <key-property name="DescendantPageDirectoryId" column="DescendantPageDirectoryId" />
    </composite-id>
    <property name="Distance" not-null="true" />
    <many-to-one name="AncestorPageDirectory" class="Cofoundry.Domain.Data.PageDirectory" column="AncestorPageDirectoryId" insert="false" update="false" />
    <many-to-one name="DescendantPageDirectory" class="Cofoundry.Domain.Data.PageDirectory" column="DescendantPageDirectoryId" insert="false" update="false" />
  </class>

  <class name="Cofoundry.Domain.Data.PageDirectoryPath" table="PageDirectoryPath" schema="{{schema}}">
    <id name="PageDirectoryId" column="PageDirectoryId">
      <generator class="assigned" />
    </id>
    <property name="Depth" not-null="true" />
    <property name="FullUrlPath" length="2147483647" not-null="true" />
    <one-to-one name="PageDirectory" class="Cofoundry.Domain.Data.PageDirectory" constrained="true" />
  </class>

  <class name="Cofoundry.Domain.Data.PageDirectoryLocale" table="PageDirectoryLocale" schema="{{schema}}">
    <id name="PageDirectoryLocaleId" column="PageDirectoryLocaleId">
      <generator class="identity" />
    </id>
    <property name="PageDirectoryId" not-null="true" />
    <property name="LocaleId" not-null="true" />
    <property name="UrlPath" length="64" not-null="true" />
    <property name="CreateDate" not-null="true" />
    <property name="CreatorId" not-null="true" />
    <many-to-one name="PageDirectory" class="Cofoundry.Domain.Data.PageDirectory" column="PageDirectoryId" insert="false" update="false" />
    <many-to-one name="Locale" class="Cofoundry.Domain.Data.Locale" column="LocaleId" insert="false" update="false" />
    <many-to-one name="Creator" class="Cofoundry.Domain.Data.User" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="Cofoundry.Domain.Data.PageDirectoryAccessRule" table="PageDirectoryAccessRule" schema="{{schema}}">
    <id name="PageDirectoryAccessRuleId" column="PageDirectoryAccessRuleId">
      <generator class="identity" />
    </id>
    <property name="PageDirectoryId" not-null="true" />
    <property name="UserAreaCode" type="AnsiStringFixedLength" length="3" not-null="true" />
    <property name="RoleId" />
    <property name="CreatorId" not-null="true" />
    <property name="CreateDate" not-null="true" />
    <many-to-one name="PageDirectory" class="Cofoundry.Domain.Data.PageDirectory" column="PageDirectoryId" insert="false" update="false" />
    <many-to-one name="UserArea" class="Cofoundry.Domain.Data.UserArea" column="UserAreaCode" insert="false" update="false" />
    <many-to-one name="Role" class="Cofoundry.Domain.Data.Role" column="RoleId" insert="false" update="false" />
    <many-to-one name="Creator" class="Cofoundry.Domain.Data.User" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="Cofoundry.Domain.Data.Page" table="Page" schema="{{schema}}">
    <id name="PageId" column="PageId">
      <generator class="identity" />
    </id>
    <property name="PageDirectoryId" not-null="true" />
    <property name="LocaleId" />
    <property name="UrlPath" length="200" not-null="true" />
    <property name="PageTypeId" not-null="true" />
    <property name="CustomEntityDefinitionCode" type="AnsiStringFixedLength" length="6" />
    <property name="PublishStatusCode" type="AnsiStringFixedLength" length="1" not-null="true" />
    <property name="PublishDate" />
    <property name="LastPublishDate" />
    <property name="AccessRuleViolationActionId" not-null="true" />
    <property name="UserAreaCodeForSignInRedirect" type="AnsiStringFixedLength" length="3" />
    <property name="CreateDate" not-null="true" />
    <property name="CreatorId" not-null="true" />
    <many-to-one name="PageDirectory" class="Cofoundry.Domain.Data.PageDirectory" column="PageDirectoryId" insert="false" update="false" />
    <many-to-one name="Locale" class="Cofoundry.Domain.Data.Locale" column="LocaleId" insert="false" update="false" />
    <many-to-one name="UserAreaForSignInRedirect" class="Cofoundry.Domain.Data.UserArea" column="UserAreaCodeForSignInRedirect" insert="false" update="false" />
    <many-to-one name="Creator" class="Cofoundry.Domain.Data.User" column="CreatorId" insert="false" update="false" />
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
    <id name="PageAccessRuleId" column="PageAccessRuleId">
      <generator class="identity" />
    </id>
    <property name="PageId" not-null="true" />
    <property name="UserAreaCode" type="AnsiStringFixedLength" length="3" not-null="true" />
    <property name="RoleId" />
    <property name="CreatorId" not-null="true" />
    <property name="CreateDate" not-null="true" />
    <many-to-one name="Page" class="Cofoundry.Domain.Data.Page" column="PageId" insert="false" update="false" />
    <many-to-one name="UserArea" class="Cofoundry.Domain.Data.UserArea" column="UserAreaCode" insert="false" update="false" />
    <many-to-one name="Role" class="Cofoundry.Domain.Data.Role" column="RoleId" insert="false" update="false" />
    <many-to-one name="Creator" class="Cofoundry.Domain.Data.User" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="Cofoundry.Domain.Data.PageGroup" table="PageGroup" schema="{{schema}}">
    <id name="PageGroupId" column="PageGroupId">
      <generator class="identity" />
    </id>
    <property name="GroupName" length="64" not-null="true" />
    <property name="ParentGroupId" column="ParentPageGroupId" />
    <property name="CreateDate" not-null="true" />
    <property name="CreatorId" not-null="true" />
    <many-to-one name="ParentPageGroup" class="Cofoundry.Domain.Data.PageGroup" column="ParentPageGroupId" insert="false" update="false" />
    <many-to-one name="Creator" class="Cofoundry.Domain.Data.User" column="CreatorId" insert="false" update="false" />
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
    <property name="Ordering" not-null="true" />
    <property name="CreatorId" not-null="true" />
    <property name="CreateDate" not-null="true" />
    <many-to-one name="Page" class="Cofoundry.Domain.Data.Page" column="PageId" insert="false" update="false" />
    <many-to-one name="PageGroup" class="Cofoundry.Domain.Data.PageGroup" column="PageGroupId" insert="false" update="false" />
    <many-to-one name="Creator" class="Cofoundry.Domain.Data.User" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="Cofoundry.Domain.Data.PageTag" table="PageTag" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="PageId" column="PageId" />
      <key-property name="TagId" column="TagId" />
    </composite-id>
    <property name="CreateDate" not-null="true" />
    <property name="CreatorId" not-null="true" />
    <many-to-one name="Page" class="Cofoundry.Domain.Data.Page" column="PageId" insert="false" update="false" />
    <many-to-one name="Tag" class="Cofoundry.Domain.Data.Tag" column="TagId" insert="false" update="false" />
    <many-to-one name="Creator" class="Cofoundry.Domain.Data.User" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="Cofoundry.Domain.Data.PageVersion" table="PageVersion" schema="{{schema}}">
    <id name="PageVersionId" column="PageVersionId">
      <generator class="identity" />
    </id>
    <property name="PageId" not-null="true" />
    <property name="PageTemplateId" not-null="true" />
    <property name="DisplayVersion" not-null="true" />
    <property name="Title" length="300" not-null="true" />
    <property name="MetaDescription" length="300" />
    <property name="WorkFlowStatusId" not-null="true" />
    <property name="CreateDate" not-null="true" />
    <property name="CreatorId" not-null="true" />
    <property name="ExcludeFromSitemap" not-null="true" />
    <property name="OpenGraphTitle" length="300" />
    <property name="OpenGraphDescription" length="2147483647" />
    <property name="OpenGraphImageId" />
    <many-to-one name="Page" class="Cofoundry.Domain.Data.Page" column="PageId" insert="false" update="false" />
    <many-to-one name="PageTemplate" class="Cofoundry.Domain.Data.PageTemplate" column="PageTemplateId" insert="false" update="false" />
    <many-to-one name="OpenGraphImageAsset" class="Cofoundry.Domain.Data.ImageAsset" column="OpenGraphImageId" insert="false" update="false" />
    <many-to-one name="Creator" class="Cofoundry.Domain.Data.User" column="CreatorId" insert="false" update="false" />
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
    <id name="PageVersionBlockId" column="PageVersionBlockId">
      <generator class="identity" />
    </id>
    <property name="PageVersionId" not-null="true" />
    <property name="PageTemplateRegionId" not-null="true" />
    <property name="PageBlockTypeId" not-null="true" />
    <property name="SerializedData" length="2147483647" not-null="true" />
    <property name="Ordering" not-null="true" />
    <property name="PageBlockTypeTemplateId" />
    <property name="CreateDate" not-null="true" />
    <property name="CreatorId" not-null="true" />
    <property name="UpdateDate" not-null="true" />
    <many-to-one name="PageVersion" class="Cofoundry.Domain.Data.PageVersion" column="PageVersionId" insert="false" update="false" />
    <many-to-one name="PageTemplateRegion" class="Cofoundry.Domain.Data.PageTemplateRegion" column="PageTemplateRegionId" insert="false" update="false" />
    <many-to-one name="PageBlockType" class="Cofoundry.Domain.Data.PageBlockType" column="PageBlockTypeId" insert="false" update="false" />
    <many-to-one name="PageBlockTypeTemplate" class="Cofoundry.Domain.Data.PageBlockTypeTemplate" column="PageBlockTypeTemplateId" insert="false" update="false" />
    <many-to-one name="Creator" class="Cofoundry.Domain.Data.User" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="Cofoundry.Domain.Data.PagePublishStatusQuery" table="PagePublishStatusQuery" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="PageId" column="PageId" />
      <key-property name="PublishStatusQueryId" column="PublishStatusQueryId" />
    </composite-id>
    <property name="PageVersionId" not-null="true" />
    <many-to-one name="Page" class="Cofoundry.Domain.Data.Page" column="PageId" insert="false" update="false" />
    <many-to-one name="PageVersion" class="Cofoundry.Domain.Data.PageVersion" column="PageVersionId" insert="false" update="false" />
  </class>

</hibernate-mapping>
```

FILE: GetUserDetailsById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserDetailsByIdQuery
{
    private const string hql = """
        select u from User u
          left join fetch u.Creator
          left join fetch u.Role
        where u.UserId = :userId
        """;

    public static IQuery GetUserDetailsById(ISession session, int userId)
    {
        return session.CreateQuery(hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: GetUserDetailsById.hql | HqlQuery
```
select u from User u
  left join fetch u.Creator
  left join fetch u.Role
where u.UserId = :userId
```

FILE: FindUserForAuthentication.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class FindUserForAuthenticationQuery
{
    private const string hql = """
        from User u
        where u.UserAreaCode = :userAreaCode
          and u.UniqueUsername = :username
          and u.IsSystemAccount = false
          and u.DeletedDate is null
          and u.DeactivatedDate is null
        """;

    public static IQuery FindUserForAuthentication(ISession session, string userAreaCode, string username)
    {
        return session.CreateQuery(hql)
            .SetParameter("userAreaCode", userAreaCode)
            .SetParameter("username", username);
    }
}
```

FILE: FindUserForAuthentication.hql | HqlQuery
```
from User u
where u.UserAreaCode = :userAreaCode
  and u.UniqueUsername = :username
  and u.IsSystemAccount = false
  and u.DeletedDate is null
  and u.DeactivatedDate is null
```

FILE: GetUserMicroSummaryById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByIdQuery
{
    private const string hql = """
        from User u where u.UserId = :userId
        """;

    public static IQuery GetUserMicroSummaryById(ISession session, int userId)
    {
        return session.CreateQuery(hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: GetUserMicroSummaryById.hql | HqlQuery
```
from User u where u.UserId = :userId
```

FILE: GetUserMicroSummaryByEmail.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByEmailQuery
{
    private const string hql = """
        from User u
        where u.UserAreaCode = :userAreaCode
          and u.Email = :email
        """;

    public static IQuery GetUserMicroSummaryByEmail(ISession session, string userAreaCode, string email)
    {
        return session.CreateQuery(hql)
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

public static class GetUserMicroSummaryByUsernameQuery
{
    private const string hql = """
        from User u
        where u.UserAreaCode = :userAreaCode
          and u.UniqueUsername = :username
        """;

    public static IQuery GetUserMicroSummaryByUsername(ISession session, string userAreaCode, string username)
    {
        return session.CreateQuery(hql)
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

FILE: GetUpdateUserCommand.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUpdateUserCommandQuery
{
    private const string hql = """
        from User u
        where u.DeletedDate is null
          and u.IsSystemAccount = false
          and u.UserId = :id
        """;

    public static IQuery GetUpdateUserCommand(ISession session, int id)
    {
        return session.CreateQuery(hql)
            .SetParameter("id", id);
    }
}
```

FILE: GetUpdateUserCommand.hql | HqlQuery
```
from User u
where u.DeletedDate is null
  and u.IsSystemAccount = false
  and u.UserId = :id
```

FILE: GetUpdateCurrentUserCommand.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUpdateCurrentUserCommandQuery
{
    private const string hql = """
        from User u
        where u.IsSystemAccount = false
          and u.DeletedDate is null
          and u.DeactivatedDate is null
          and u.UserId = :userId
        """;

    public static IQuery GetUpdateCurrentUserCommand(ISession session, int userId)
    {
        return session.CreateQuery(hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: GetUpdateCurrentUserCommand.hql | HqlQuery
```
from User u
where u.IsSystemAccount = false
  and u.DeletedDate is null
  and u.DeactivatedDate is null
  and u.UserId = :userId
```

FILE: GetUserEmailById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserEmailByIdQuery
{
    private const string hql = """
        select u.Email from User u where u.UserId = :userId
        """;

    public static IQuery GetUserEmailById(ISession session, int userId)
    {
        return session.CreateQuery(hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: GetUserEmailById.hql | HqlQuery
```
select u.Email from User u where u.UserId = :userId
```

FILE: GetRoleCodeLookup.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetRoleCodeLookupQuery
{
    private const string hql = """
        select r.RoleCode, r.RoleId from Role r where r.RoleCode is not null
        """;

    public static IQuery GetRoleCodeLookup(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: GetRoleCodeLookup.hql | HqlQuery
```
select r.RoleCode, r.RoleId from Role r where r.RoleCode is not null
```

FILE: GetAllActiveLocales.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllActiveLocalesQuery
{
    private const string hql = """
        from Locale l where l.IsActive = true order by l.LocaleName
        """;

    public static IQuery GetAllActiveLocales(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: GetAllActiveLocales.hql | HqlQuery
```
from Locale l where l.IsActive = true order by l.LocaleName
```

FILE: GetAllActivePageTemplates.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllActivePageTemplatesQuery
{
    private const string hql = """
        from PageTemplate t where t.IsArchived = false order by t.FileName
        """;

    public static IQuery GetAllActivePageTemplates(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: GetAllActivePageTemplates.hql | HqlQuery
```
from PageTemplate t where t.IsArchived = false order by t.FileName
```

FILE: GetPageTemplateDetailsById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplateDetailsByIdQuery
{
    private const string hql = """
        select distinct t from PageTemplate t
          left join fetch t.PageTemplateRegions
        where t.PageTemplateId = :pageTemplateId
        """;

    public static IQuery GetPageTemplateDetailsById(ISession session, int pageTemplateId)
    {
        return session.CreateQuery(hql)
            .SetParameter("pageTemplateId", pageTemplateId);
    }
}
```

FILE: GetPageTemplateDetailsById.hql | HqlQuery
```
select distinct t from PageTemplate t
  left join fetch t.PageTemplateRegions
where t.PageTemplateId = :pageTemplateId
```

FILE: GetAllActivePageBlockTypes.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllActivePageBlockTypesQuery
{
    private const string hql = """
        select distinct b from PageBlockType b
          left join fetch b.PageBlockTemplates
        where b.IsArchived = false
        order by b.Name
        """;

    public static IQuery GetAllActivePageBlockTypes(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: GetAllActivePageBlockTypes.hql | HqlQuery
```
select distinct b from PageBlockType b
  left join fetch b.PageBlockTemplates
where b.IsArchived = false
order by b.Name
```

FILE: GetAllPageDirectoryRoutes.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageDirectoryRoutesQuery
{
    private const string hql = """
        select distinct d from PageDirectory d
          left join fetch d.AccessRules
          left join fetch d.PageDirectoryLocales
        """;

    public static IQuery GetAllPageDirectoryRoutes(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: GetAllPageDirectoryRoutes.hql | HqlQuery
```
select distinct d from PageDirectory d
  left join fetch d.AccessRules
  left join fetch d.PageDirectoryLocales
```

FILE: GetPageDirectoryAccessRuleSetById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessRuleSetByIdQuery
{
    private const string hql = """
        select distinct d from PageDirectory d
          left join fetch d.AccessRules
        where d.PageDirectoryId = :pageDirectoryId
        """;

    public static IQuery GetPageDirectoryAccessRuleSetById(ISession session, int pageDirectoryId)
    {
        return session.CreateQuery(hql)
            .SetParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: GetPageDirectoryAccessRuleSetById.hql | HqlQuery
```
select distinct d from PageDirectory d
  left join fetch d.AccessRules
where d.PageDirectoryId = :pageDirectoryId
```

FILE: GetInheritedPageDirectoryAccessRuleSources.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetInheritedPageDirectoryAccessRuleSourcesQuery
{
    private const string hql = """
        select distinct c from PageDirectoryClosure c
          join fetch c.AncestorPageDirectory a
          left join fetch a.AccessRules
          left join fetch a.PageDirectoryPath
        where c.DescendantPageDirectoryId = :pageDirectoryId
          and c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
          and exists (select r.PageDirectoryAccessRuleId from PageDirectoryAccessRule r
                      where r.PageDirectoryId = c.AncestorPageDirectoryId)
        order by c.Distance desc
        """;

    public static IQuery GetInheritedPageDirectoryAccessRuleSources(ISession session, int pageDirectoryId)
    {
        return session.CreateQuery(hql)
            .SetParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: GetInheritedPageDirectoryAccessRuleSources.hql | HqlQuery
```
select distinct c from PageDirectoryClosure c
  join fetch c.AncestorPageDirectory a
  left join fetch a.AccessRules
  left join fetch a.PageDirectoryPath
where c.DescendantPageDirectoryId = :pageDirectoryId
  and c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
  and exists (select r.PageDirectoryAccessRuleId from PageDirectoryAccessRule r
              where r.PageDirectoryId = c.AncestorPageDirectoryId)
order by c.Distance desc
```

FILE: GetPageDirectoryMicroSummariesByIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryMicroSummariesByIdsQuery
{
    private const string hql = """
        select d.PageDirectoryId, coalesce(d.Name, d.UrlPath)
        from PageDirectory d
        where d.PageDirectoryId in (:pageDirectoryIds)
        """;

    public static IQuery GetPageDirectoryMicroSummariesByIds(ISession session, IEnumerable<int> pageDirectoryIds)
    {
        return session.CreateQuery(hql)
            .SetParameterList("pageDirectoryIds", pageDirectoryIds);
    }
}
```

FILE: GetPageDirectoryMicroSummariesByIds.hql | HqlQuery
```
select d.PageDirectoryId, coalesce(d.Name, d.UrlPath)
from PageDirectory d
where d.PageDirectoryId in (:pageDirectoryIds)
```

FILE: GetPageDirectoryTree.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryTreeQuery
{
    private const string hql = """
        select d, c, (select count(p.PageId) from Page p where p.PageDirectoryId = d.PageDirectoryId)
        from PageDirectory d
          left join d.Creator c
        """;

    public static IQuery GetPageDirectoryTree(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: GetPageDirectoryTree.hql | HqlQuery
```
select d, c, (select count(p.PageId) from Page p where p.PageDirectoryId = d.PageDirectoryId)
from PageDirectory d
  left join d.Creator c
```

FILE: GetUpdatePageDirectoryCommand.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryCommandQuery
{
    private const string hql = """
        from PageDirectory d where d.PageDirectoryId = :id
        """;

    public static IQuery GetUpdatePageDirectoryCommand(ISession session, int id)
    {
        return session.CreateQuery(hql)
            .SetParameter("id", id);
    }
}
```

FILE: GetUpdatePageDirectoryCommand.hql | HqlQuery
```
from PageDirectory d where d.PageDirectoryId = :id
```

FILE: GetPageAccessRuleSetByPageId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetByPageIdQuery
{
    private const string hql = """
        select distinct p from Page p
          left join fetch p.AccessRules
        where p.PageId = :pageId
        """;

    public static IQuery GetPageAccessRuleSetByPageId(ISession session, int pageId)
    {
        return session.CreateQuery(hql)
            .SetParameter("pageId", pageId);
    }
}
```

FILE: GetPageAccessRuleSetByPageId.hql | HqlQuery
```
select distinct p from Page p
  left join fetch p.AccessRules
where p.PageId = :pageId
```

FILE: GetInheritedPageAccessRuleSources.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetInheritedPageAccessRuleSourcesQuery
{
    private const string hql = """
        select distinct c from PageDirectoryClosure c
          join fetch c.AncestorPageDirectory a
          left join fetch a.AccessRules
          left join fetch a.PageDirectoryPath
        where c.DescendantPageDirectoryId = :pageDirectoryId
          and exists (select r.PageDirectoryAccessRuleId from PageDirectoryAccessRule r
                      where r.PageDirectoryId = c.AncestorPageDirectoryId)
        order by c.Distance desc
        """;

    public static IQuery GetInheritedPageAccessRuleSources(ISession session, int pageDirectoryId)
    {
        return session.CreateQuery(hql)
            .SetParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: GetInheritedPageAccessRuleSources.hql | HqlQuery
```
select distinct c from PageDirectoryClosure c
  join fetch c.AncestorPageDirectory a
  left join fetch a.AccessRules
  left join fetch a.PageDirectoryPath
where c.DescendantPageDirectoryId = :pageDirectoryId
  and exists (select r.PageDirectoryAccessRuleId from PageDirectoryAccessRule r
              where r.PageDirectoryId = c.AncestorPageDirectoryId)
order by c.Distance desc
```

FILE: GetPageVersionForDetails.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionForDetailsQuery
{
    private const string hql = """
        select v from PageVersion v
          left join fetch v.Creator
          left join fetch v.PageTemplate t
          left join fetch v.Page p
          left join fetch p.Creator
          left join fetch v.OpenGraphImageAsset oga
          left join fetch oga.Creator
        where t.IsArchived = false
          and v.PageId = :pageId
        order by
          case when v.WorkFlowStatusId = :draftStatusId then 1 else 0 end desc,
          case when v.WorkFlowStatusId = :publishedStatusId then 1 else 0 end desc,
          v.CreateDate desc
        """;

    // Values of WorkFlowStatus.Draft and WorkFlowStatus.Published: not in the excerpt, assumed.
    private const int draftStatusId = 1;
    private const int publishedStatusId = 2;

    public static IQuery GetPageVersionForDetails(ISession session, int pageId)
    {
        return session.CreateQuery(hql)
            .SetParameter("pageId", pageId)
            .SetParameter("draftStatusId", draftStatusId)
            .SetParameter("publishedStatusId", publishedStatusId);
    }
}
```

FILE: GetPageVersionForDetails.hql | HqlQuery
```
select v from PageVersion v
  left join fetch v.Creator
  left join fetch v.PageTemplate t
  left join fetch v.Page p
  left join fetch p.Creator
  left join fetch v.OpenGraphImageAsset oga
  left join fetch oga.Creator
where t.IsArchived = false
  and v.PageId = :pageId
order by
  case when v.WorkFlowStatusId = :draftStatusId then 1 else 0 end desc,
  case when v.WorkFlowStatusId = :publishedStatusId then 1 else 0 end desc,
  v.CreateDate desc
```

FILE: GetPageVersionSummariesByPageId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionSummariesByPageIdQuery
{
    private const string hql = """
        select v from PageVersion v
          left join fetch v.Creator
          left join fetch v.PageTemplate t
          left join fetch v.OpenGraphImageAsset
        where t.IsArchived = false
          and v.PageId = :pageId
        order by
          case when v.WorkFlowStatusId = :draftStatusId then 1 else 0 end desc,
          v.CreateDate desc
        """;

    // Value of WorkFlowStatus.Draft: not in the excerpt, assumed.
    private const int draftStatusId = 1;

    public static IQuery GetPageVersionSummariesByPageId(ISession session, int pageId)
    {
        return session.CreateQuery(hql)
            .SetParameter("pageId", pageId)
            .SetParameter("draftStatusId", draftStatusId);
    }
}
```

FILE: GetPageVersionSummariesByPageId.hql | HqlQuery
```
select v from PageVersion v
  left join fetch v.Creator
  left join fetch v.PageTemplate t
  left join fetch v.OpenGraphImageAsset
where t.IsArchived = false
  and v.PageId = :pageId
order by
  case when v.WorkFlowStatusId = :draftStatusId then 1 else 0 end desc,
  v.CreateDate desc
```

FILE: GetPageVersionEntityMicroSummariesByIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionEntityMicroSummariesByIdsQuery
{
    private const string hql = """
        select v.PageVersionId, v.PageId, v.Title,
          (select count(q.PageId) from PagePublishStatusQuery q where q.PageVersionId = v.PageVersionId)
        from PageVersion v
        where v.PageVersionId in (:pageVersionIds)
        """;

    public static IQuery GetPageVersionEntityMicroSummariesByIds(ISession session, IEnumerable<int> pageVersionIds)
    {
        return session.CreateQuery(hql)
            .SetParameterList("pageVersionIds", pageVersionIds);
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIds.hql | HqlQuery
```
select v.PageVersionId, v.PageId, v.Title,
  (select count(q.PageId) from PagePublishStatusQuery q where q.PageVersionId = v.PageVersionId)
from PageVersion v
where v.PageVersionId in (:pageVersionIds)
```

FILE: GetPageVersionBlockEntityMicroSummariesByIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockEntityMicroSummariesByIdsQuery
{
    private const string hql = """
        select b.PageVersionBlockId, v.PageId, v.Title,
          (select count(q.PageId) from PagePublishStatusQuery q where q.PageVersionId = v.PageVersionId)
        from PageVersionBlock b
          join b.PageVersion v
        where b.PageBlockType.IsArchived = false
          and b.PageVersionBlockId in (:pageVersionBlockIds)
        """;

    public static IQuery GetPageVersionBlockEntityMicroSummariesByIds(ISession session, IEnumerable<int> pageVersionBlockIds)
    {
        return session.CreateQuery(hql)
            .SetParameterList("pageVersionBlockIds", pageVersionBlockIds);
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIds.hql | HqlQuery
```
select b.PageVersionBlockId, v.PageId, v.Title,
  (select count(q.PageId) from PagePublishStatusQuery q where q.PageVersionId = v.PageVersionId)
from PageVersionBlock b
  join b.PageVersion v
where b.PageBlockType.IsArchived = false
  and b.PageVersionBlockId in (:pageVersionBlockIds)
```

FILE: GetActivePageVersionBlockById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetActivePageVersionBlockByIdQuery
{
    private const string hql = """
        select b from PageVersionBlock b
        where b.PageBlockType.IsArchived = false
          and b.PageVersionBlockId = :pageVersionBlockId
        """;

    public static IQuery GetActivePageVersionBlockById(ISession session, int pageVersionBlockId)
    {
        return session.CreateQuery(hql)
            .SetParameter("pageVersionBlockId", pageVersionBlockId);
    }
}
```

FILE: GetActivePageVersionBlockById.hql | HqlQuery
```
select b from PageVersionBlock b
where b.PageBlockType.IsArchived = false
  and b.PageVersionBlockId = :pageVersionBlockId
```

FILE: GetOrderedPageVersionBlockIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetOrderedPageVersionBlockIdsQuery
{
    private const string hql = """
        select b.PageVersionBlockId from PageVersionBlock b
        where b.PageBlockType.IsArchived = false
          and b.PageVersionId = :pageVersionId
          and b.PageTemplateRegionId = :pageTemplateRegionId
        order by b.Ordering
        """;

    public static IQuery GetOrderedPageVersionBlockIds(ISession session, int pageVersionId, int pageTemplateRegionId)
    {
        return session.CreateQuery(hql)
            .SetParameter("pageVersionId", pageVersionId)
            .SetParameter("pageTemplateRegionId", pageTemplateRegionId);
    }
}
```

FILE: GetOrderedPageVersionBlockIds.hql | HqlQuery
```
select b.PageVersionBlockId from PageVersionBlock b
where b.PageBlockType.IsArchived = false
  and b.PageVersionId = :pageVersionId
  and b.PageTemplateRegionId = :pageTemplateRegionId
order by b.Ordering
```

FILE: GetActivePageVersionBlocks.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetActivePageVersionBlocksQuery
{
    private const string hql = """
        from PageVersionBlock b
        where b.PageBlockType.IsArchived = false
          and b.PageVersionId = :pageVersionId
        """;

    public static IQuery GetActivePageVersionBlocks(ISession session, int pageVersionId)
    {
        return session.CreateQuery(hql)
            .SetParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: GetActivePageVersionBlocks.hql | HqlQuery
```
from PageVersionBlock b
where b.PageBlockType.IsArchived = false
  and b.PageVersionId = :pageVersionId
```

FILE: GetPageRegionsForPageVersion.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRegionsForPageVersionQuery
{
    private const string hql = """
        select r from PageVersion v, PageTemplateRegion r
        where v.PageVersionId = :pageVersionId
          and v.PageTemplate.IsArchived = false
          and r.PageTemplateId = v.PageTemplateId
          and r.IsCustomEntityRegion = false
        order by r.UpdateDate
        """;

    public static IQuery GetPageRegionsForPageVersion(ISession session, int pageVersionId)
    {
        return session.CreateQuery(hql)
            .SetParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: GetPageRegionsForPageVersion.hql | HqlQuery
```
select r from PageVersion v, PageTemplateRegion r
where v.PageVersionId = :pageVersionId
  and v.PageTemplate.IsArchived = false
  and r.PageTemplateId = v.PageTemplateId
  and r.IsCustomEntityRegion = false
order by r.UpdateDate
```

FILE: GetPageVersionForSpecificRender.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionForSpecificRenderQuery
{
    private const string hql = """
        select distinct v from PageVersion v
          left join fetch v.Page
          left join fetch v.OpenGraphImageAsset
          left join fetch v.PageTemplate t
          left join fetch t.PageTemplateRegions
        where t.IsArchived = false
          and v.PageId = :pageId
          and v.PageVersionId = :pageVersionId
        """;

    public static IQuery GetPageVersionForSpecificRender(ISession session, int pageId, int pageVersionId)
    {
        return session.CreateQuery(hql)
            .SetParameter("pageId", pageId)
            .SetParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: GetPageVersionForSpecificRender.hql | HqlQuery
```
select distinct v from PageVersion v
  left join fetch v.Page
  left join fetch v.OpenGraphImageAsset
  left join fetch v.PageTemplate t
  left join fetch t.PageTemplateRegions
where t.IsArchived = false
  and v.PageId = :pageId
  and v.PageVersionId = :pageVersionId
```

FILE: GetPageVersionForSpecificSummary.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionForSpecificSummaryQuery
{
    private const string hql = """
        select v from PageVersion v
          left join fetch v.OpenGraphImageAsset
          join v.PageTemplate t
        where t.IsArchived = false
          and v.PageId = :pageId
          and v.PageVersionId = :pageVersionId
        """;

    public static IQuery GetPageVersionForSpecificSummary(ISession session, int pageId, int pageVersionId)
    {
        return session.CreateQuery(hql)
            .SetParameter("pageId", pageId)
            .SetParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: GetPageVersionForSpecificSummary.hql | HqlQuery
```
select v from PageVersion v
  left join fetch v.OpenGraphImageAsset
  join v.PageTemplate t
where t.IsArchived = false
  and v.PageId = :pageId
  and v.PageVersionId = :pageVersionId
```

FILE: GetLatestPageSummariesByIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetLatestPageSummariesByIdsQuery
{
    private const string hql = """
        select distinct p from PagePublishStatusQuery q
          join q.Page p
          left join fetch p.Creator
          join q.PageVersion v
          join v.PageTemplate t
        where q.PublishStatusQueryId = :publishStatusQueryId
          and t.IsArchived = false
          and q.PageId in (:pageIds)
        """;

    // Value of PublishStatusQuery.Latest: not in the excerpt, assumed.
    private const short latestPublishStatusQueryId = 1;

    public static IQuery GetLatestPageSummariesByIds(ISession session, IEnumerable<int> pageIds)
    {
        return session.CreateQuery(hql)
            .SetParameter("publishStatusQueryId", latestPublishStatusQueryId)
            .SetParameterList("pageIds", pageIds);
    }
}
```

FILE: GetLatestPageSummariesByIds.hql | HqlQuery
```
select distinct p from PagePublishStatusQuery q
  join q.Page p
  left join fetch p.Creator
  join q.PageVersion v
  join v.PageTemplate t
where q.PublishStatusQueryId = :publishStatusQueryId
  and t.IsArchived = false
  and q.PageId in (:pageIds)
```

FILE: GetAllPageRoutePages.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageRoutePagesQuery
{
    private const string hql = """
        select distinct p from Page p
          left join fetch p.AccessRules
        """;

    public static IQuery GetAllPageRoutePages(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: GetAllPageRoutePages.hql | HqlQuery
```
select distinct p from Page p
  left join fetch p.AccessRules
```

FILE: GetPageVersionRoutingRows.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionRoutingRowsQuery
{
    private const string hql = """
        select v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate,
          v.ExcludeFromSitemap, v.PageTemplateId
        from PageVersion v
        where v.PageTemplate.IsArchived = false
        """;

    public static IQuery GetPageVersionRoutingRows(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: GetPageVersionRoutingRows.hql | HqlQuery
```
select v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate,
  v.ExcludeFromSitemap, v.PageTemplateId
from PageVersion v
where v.PageTemplate.IsArchived = false
```

FILE: GetAllPageAccessRulesOrdered.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageAccessRulesOrderedQuery
{
    private const string hql = """
        from PageAccessRule r order by r.UserAreaCode, r.RoleId
        """;

    public static IQuery GetAllPageAccessRulesOrdered(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: GetAllPageAccessRulesOrdered.hql | HqlQuery
```
from PageAccessRule r order by r.UserAreaCode, r.RoleId
```

FILE: GetPageTemplateRoutingFlags.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplateRoutingFlagsQuery
{
    private const string hql = """
        select t.PageTemplateId,
          (select count(r.PageTemplateRegionId) from PageTemplateRegion r
            where r.PageTemplateId = t.PageTemplateId and r.IsCustomEntityRegion = false),
          (select count(r.PageTemplateRegionId) from PageTemplateRegion r
            where r.PageTemplateId = t.PageTemplateId and r.IsCustomEntityRegion = true)
        from PageTemplate t
        where t.IsArchived = false
        """;

    public static IQuery GetPageTemplateRoutingFlags(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: GetPageTemplateRoutingFlags.hql | HqlQuery
```
select t.PageTemplateId,
  (select count(r.PageTemplateRegionId) from PageTemplateRegion r
    where r.PageTemplateId = t.PageTemplateId and r.IsCustomEntityRegion = false),
  (select count(r.PageTemplateRegionId) from PageTemplateRegion r
    where r.PageTemplateId = t.PageTemplateId and r.IsCustomEntityRegion = true)
from PageTemplate t
where t.IsArchived = false
```

FILE: GetUpdatePageCommand.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageCommandQuery
{
    private const string hql = """
        select distinct p from Page p
          left join fetch p.PageTags pt
          left join fetch pt.Tag
        where p.PageId = :id
        """;

    public static IQuery GetUpdatePageCommand(ISession session, int id)
    {
        return session.CreateQuery(hql)
            .SetParameter("id", id);
    }
}
```

FILE: GetUpdatePageCommand.hql | HqlQuery
```
select distinct p from Page p
  left join fetch p.PageTags pt
  left join fetch pt.Tag
where p.PageId = :id
```

FILE: GetUpdatePageDraftVersionCommand.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDraftVersionCommandQuery
{
    private const string hql = """
        from PageVersion v
        where v.PageTemplate.IsArchived = false
          and v.PageId = :id
          and v.WorkFlowStatusId = :draftStatusId
        """;

    // Value of WorkFlowStatus.Draft: not in the excerpt, assumed.
    private const int draftStatusId = 1;

    public static IQuery GetUpdatePageDraftVersionCommand(ISession session, int id)
    {
        return session.CreateQuery(hql)
            .SetParameter("id", id)
            .SetParameter("draftStatusId", draftStatusId);
    }
}
```

FILE: GetUpdatePageDraftVersionCommand.hql | HqlQuery
```
from PageVersion v
where v.PageTemplate.IsArchived = false
  and v.PageId = :id
  and v.WorkFlowStatusId = :draftStatusId
```

FILE: GetUpdatePageVersionBlockCommand.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageVersionBlockCommandQuery
{
    private const string hql = """
        from PageVersionBlock b where b.PageVersionBlockId = :id
        """;

    public static IQuery GetUpdatePageVersionBlockCommand(ISession session, int id)
    {
        return session.CreateQuery(hql)
            .SetParameter("id", id);
    }
}
```

FILE: GetUpdatePageVersionBlockCommand.hql | HqlQuery
```
from PageVersionBlock b where b.PageVersionBlockId = :id
```

FILE: GetAllPageGroupMicroSummaries.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupMicroSummariesQuery
{
    private const string hql = """
        select g.GroupName, g.PageGroupId, g.ParentGroupId from PageGroup g order by g.GroupName
        """;

    public static IQuery GetAllPageGroupMicroSummaries(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: GetAllPageGroupMicroSummaries.hql | HqlQuery
```
select g.GroupName, g.PageGroupId, g.ParentGroupId from PageGroup g order by g.GroupName
```

FILE: GetAllPageGroupSummaries.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupSummariesQuery
{
    private const string hql = """
        select g, c, (select count(i.PageId) from PageGroupItem i where i.PageGroupId = g.PageGroupId)
        from PageGroup g
          left join g.Creator c
        order by g.GroupName
        """;

    public static IQuery GetAllPageGroupSummaries(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: GetAllPageGroupSummaries.hql | HqlQuery
```
select g, c, (select count(i.PageId) from PageGroupItem i where i.PageGroupId = g.PageGroupId)
from PageGroup g
  left join g.Creator c
order by g.GroupName
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model; exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace of the input (Cofoundry.Domain.Data) is kept for the entity classes and the query files; the implicit usings System, System.Collections.Generic and System.Linq are relied upon.",
    "Entity classes drop the EF interfaces (IUpdateAuditable, ICreateAuditable, IEntityAccessRestrictable, IEntityTag and others), the Obsolete attributes and the XML doc comments, because the interfaces and attributes are outside the excerpt or the no-attributes rule. Navigations with EF field-backed getters are plain virtual auto-properties initialised with null!.",
    "Methods kept: GetId, GetVersionBlockId, IsCustomEntityTemplate, IsEnabled, CanSignIn, all virtual so that proxies work. Role.IsAnonymousRole/IsSuperAdminRole and Permission.GetUniqueCode are left out (they reference types outside the excerpt or add nothing to the mapping). Navigations to entities outside the excerpt (ImageCropAnchorLocation, CustomEntityDefinition, PageType, PublishStatus, PublishStatusQuery, WorkFlowStatus, EntityDefinition) are left out; their columns stay as scalar properties.",
    "All collection navigations are mapped as inverse <set> rather than <bag>, so that several collections can be fetched in one HQL query without the NHibernate restriction on multiple bag fetches; the property type stays ICollection<T>.",
    "Composite keys use <composite-id mapped=\"true\"> on the entity itself; the entities with composite keys override Equals and GetHashCode, which NHibernate needs for such identifiers. Foreign key columns are scalar properties; the navigations are many-to-one with insert=false and update=false.",
    "Char(n) columns map to type AnsiStringFixedLength with the length of n; nvarchar(max) and varchar(max) map to length 2147483647; binary(32) maps to type Binary with length 32; varchar(50) maps to AnsiString.",
    "The PageGroup.ParentGroupId property maps to column ParentPageGroupId, as the excerpt's note on the upstream fix states. ImageAsset.DefaultAnchorLocation maps to column ImageCropAnchorLocationId as an int? without a foreign key, because the referenced table is outside the excerpt.",
    "Nullable columns the EF entity types as non-nullable (PageDirectory.AccessRuleViolationActionId, User.IsSystemAccount) are mapped as the source types; a NULL in those columns fails on load as it would in EF Core.",
    "The mapping document is one file, Cofoundry.hbm.xml, with fully qualified class names and no assembly attribute. The table User is quoted with backticks; all tables are in schema {{schema}}. Triggers, check constraints, indexes and the excluded foreign keys are ignored, as the catalog reading in the input does.",
    "The CofoundryDbContext class is not translated as a class: NHibernate has no equivalent of a DbContext, the DbSet list corresponds to the mapped classes, and the default schema is carried by the schema attribute of every class. Its OnConfiguring and the session factory are outside the required output.",
    "Queries are written in HQL only; no LINQ-provider files and no native SQL files are produced. Each query method returns IQuery with all parameters set. Queries that return one row (FirstOrDefault, SingleOrDefault) return the whole result list as IQuery; the caller applies UniqueResult or SetMaxResults(1). Paging of GetPageVersionSummariesByPageId (ToPagedResultAsync) is left to the caller through SetFirstResult and SetMaxResults.",
    "Methods take the parameter names of their source queries where they exist (id, pageId, pageVersionId, pageVersionBlockId, pageDirectoryId, userAreaCode, email, pageIds, pageDirectoryIds, pageVersionIds, pageVersionBlockIds); the authentication query takes the unique username under the source name username, so the caller must pass the value produced by UniquifyUsername.",
    "The values of WorkFlowStatus.Draft (1) and WorkFlowStatus.Published (2) and of PublishStatusQuery.Latest (1) are not in the excerpt; they are assumed and written as constants in the query files. The caller must check them against the enum of the project.",
    "The ordering of the handler queries (Draft first, then Published, then CreateDate descending) is translated with CASE expressions, since HQL has no boolean ordering.",
    "Queries not translated: the non-specific branches of GetPageRenderDetailsById, GetPageRenderDetailsByIdRange and GetPageRenderSummaryById, because their filter (FilterByStatus) is not in the excerpt; the queries of the command handlers' side effects, the logging, the permission checks and the mapping to in-memory projections; the authentication rehash, which is a write; the pages' route lookups that depend on the mapper classes outside the excerpt.",
    "Identical queries share one file only where the handler text is the same as another handler's query: GetUserSummaryById has the HQL of GetUserDetailsById and is not repeated; GetUpdatePageAccessRuleSetCommand has the HQL of GetPageAccessRuleSetByPageId; GetUpdatePageDirectoryAccessRuleSetCommand has the HQL of GetPageDirectoryAccessRuleSetById. These three are covered by the existing files.",
    "The commented-out regions query of GetPageRegionDetailsByPageVersionId (left out in the input) is translated as GetPageRegionsForPageVersion, from the text the input shows in the comment.",
    "The inherited access rule queries keep the rewritten existence test of the input (a correlated exists over the access rules of the ancestor directory) and use select distinct where several collections are fetched.",
    "Auto-import is left at its default, so HQL uses the short entity names (User, Page, Role, and so on); no two mapped classes share a short name.",
    "The mapping uses the identity generator for the SQL Server identity columns and the assigned generator for the char-keyed UserArea and the one-to-one PageDirectoryPath; the excerpt's default values (IsActive, RequirePasswordChange, ExcludeFromSitemap) are not repeated in the mapping because they are database defaults only."
  ]
}
```