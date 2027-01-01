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
    public virtual ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();

    public string? GetUniqueCode()
    {
        var code = EntityDefinitionCode + PermissionCode;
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
    public virtual ICollection<User> Users { get; set; } = new List<User>();
    public virtual ICollection<PageAccessRule> PageAccessRules { get; set; } = new List<PageAccessRule>();
    public virtual ICollection<PageDirectoryAccessRule> PageDirectoryAccessRules { get; set; } = new List<PageDirectoryAccessRule>();
}
```

FILE: Cofoundry.Domain.Data.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Cofoundry.Domain.Data" default-lazy="true">

  <class name="EmailDomain" table="EmailDomain" schema="{{schema}}">
    <id name="EmailDomainId" column="EmailDomainId"><generator class="native" /></id>
    <property name="Name" column="Name" />
    <property name="NameHash" column="NameHash" />
    <property name="CreateDate" column="CreateDate" />
    <set name="Users" inverse="true">
      <key column="EmailDomainId" />
      <one-to-many class="User" />
    </set>
  </class>

  <class name="ImageAsset" table="ImageAsset" schema="{{schema}}">
    <id name="ImageAssetId" column="ImageAssetId"><generator class="native" /></id>
    <property name="FileName" column="FileName" />
    <property name="FileNameOnDisk" column="FileNameOnDisk" />
    <property name="FileExtension" column="FileExtension" />
    <property name="VerificationToken" column="VerificationToken" />
    <property name="WidthInPixels" column="WidthInPixels" />
    <property name="HeightInPixels" column="HeightInPixels" />
    <property name="DefaultAnchorLocation" column="ImageCropAnchorLocationId" />
    <property name="Title" column="Title" />
    <property name="FileSizeInBytes" column="FileSizeInBytes" />
    <property name="FileUpdateDate" column="FileUpdateDate" />
    <property name="CreateDate" column="CreateDate" />
    <property name="CreatorId" column="CreatorId" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
    <property name="UpdateDate" column="UpdateDate" />
    <property name="UpdaterId" column="UpdaterId" />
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

  <class name="ImageAssetGroup" table="ImageAssetGroup" schema="{{schema}}">
    <id name="ImageAssetGroupId" column="ImageAssetGroupId"><generator class="native" /></id>
    <property name="GroupName" column="GroupName" />
    <property name="ParentImageAssetGroupId" column="ParentImageAssetGroupId" />
    <many-to-one name="ParentImageAssetGroup" class="ImageAssetGroup" column="ParentImageAssetGroupId" insert="false" update="false" />
    <property name="CreateDate" column="CreateDate" />
    <property name="CreatorId" column="CreatorId" />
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

  <class name="ImageAssetGroupItem" table="ImageAssetGroupItem" schema="{{schema}}">
    <composite-id>
      <key-property name="ImageAssetId" column="ImageAssetId" />
      <key-property name="ImageAssetGroupId" column="ImageAssetGroupId" />
    </composite-id>
    <property name="Ordering" column="Ordering" />
    <property name="CreateDate" column="CreateDate" />
    <property name="CreatorId" column="CreatorId" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
    <many-to-one name="ImageAsset" class="ImageAsset" column="ImageAssetId" insert="false" update="false" />
    <many-to-one name="ImageAssetGroup" class="ImageAssetGroup" column="ImageAssetGroupId" insert="false" update="false" />
  </class>

  <class name="ImageAssetTag" table="ImageAssetTag" schema="{{schema}}">
    <composite-id>
      <key-property name="ImageAssetId" column="ImageAssetId" />
      <key-property name="TagId" column="TagId" />
    </composite-id>
    <property name="CreateDate" column="CreateDate" />
    <property name="CreatorId" column="CreatorId" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
    <many-to-one name="ImageAsset" class="ImageAsset" column="ImageAssetId" insert="false" update="false" />
    <many-to-one name="Tag" class="Tag" column="TagId" insert="false" update="false" />
  </class>

  <class name="Locale" table="Locale" schema="{{schema}}">
    <id name="LocaleId" column="LocaleId"><generator class="native" /></id>
    <property name="ParentLocaleId" column="ParentLocaleId" />
    <many-to-one name="ParentLocale" class="Locale" column="ParentLocaleId" insert="false" update="false" />
    <property name="IETFLanguageTag" column="IETFLanguageTag" />
    <property name="LocaleName" column="LocaleName" />
    <property name="IsActive" column="IsActive" />
    <set name="ChildLocales" inverse="true">
      <key column="ParentLocaleId" />
      <one-to-many class="Locale" />
    </set>
  </class>

  <class name="Page" table="Page" schema="{{schema}}">
    <id name="PageId" column="PageId"><generator class="native" /></id>
    <property name="PageDirectoryId" column="PageDirectoryId" />
    <many-to-one name="PageDirectory" class="PageDirectory" column="PageDirectoryId" insert="false" update="false" />
    <property name="LocaleId" column="LocaleId" />
    <many-to-one name="Locale" class="Locale" column="LocaleId" insert="false" update="false" />
    <property name="UrlPath" column="UrlPath" />
    <property name="PageTypeId" column="PageTypeId" />
    <property name="CustomEntityDefinitionCode" column="CustomEntityDefinitionCode" type="AnsiString" />
    <property name="PublishStatusCode" column="PublishStatusCode" type="AnsiString" />
    <property name="PublishDate" column="PublishDate" />
    <property name="LastPublishDate" column="LastPublishDate" />
    <property name="AccessRuleViolationActionId" column="AccessRuleViolationActionId" />
    <property name="UserAreaCodeForSignInRedirect" column="UserAreaCodeForSignInRedirect" />
    <many-to-one name="UserAreaForSignInRedirect" class="UserArea" column="UserAreaCodeForSignInRedirect" insert="false" update="false" />
    <property name="CreateDate" column="CreateDate" />
    <property name="CreatorId" column="CreatorId" />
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

  <class name="PageAccessRule" table="PageAccessRule" schema="{{schema}}">
    <id name="PageAccessRuleId" column="PageAccessRuleId"><generator class="native" /></id>
    <property name="PageId" column="PageId" />
    <many-to-one name="Page" class="Page" column="PageId" insert="false" update="false" />
    <property name="UserAreaCode" column="UserAreaCode" />
    <many-to-one name="UserArea" class="UserArea" column="UserAreaCode" insert="false" update="false" />
    <property name="RoleId" column="RoleId" />
    <many-to-one name="Role" class="Role" column="RoleId" insert="false" update="false" />
    <property name="CreateDate" column="CreateDate" />
    <property name="CreatorId" column="CreatorId" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="PageBlockType" table="PageBlockType" schema="{{schema}}">
    <id name="PageBlockTypeId" column="PageBlockTypeId"><generator class="native" /></id>
    <property name="Name" column="Name" />
    <property name="Description" column="Description" />
    <property name="FileName" column="FileName" />
    <property name="IsArchived" column="IsArchived" />
    <property name="CreateDate" column="CreateDate" />
    <property name="UpdateDate" column="UpdateDate" />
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
    <id name="PageBlockTypeTemplateId" column="PageBlockTypeTemplateId"><generator class="native" /></id>
    <property name="PageBlockTypeId" column="PageBlockTypeId" />
    <many-to-one name="PageBlockType" class="PageBlockType" column="PageBlockTypeId" insert="false" update="false" />
    <property name="Name" column="Name" />
    <property name="Description" column="Description" />
    <property name="FileName" column="FileName" />
    <property name="CreateDate" column="CreateDate" />
  </class>

  <class name="PageDirectory" table="PageDirectory" schema="{{schema}}">
    <id name="PageDirectoryId" column="PageDirectoryId"><generator class="native" /></id>
    <property name="ParentPageDirectoryId" column="ParentPageDirectoryId" />
    <many-to-one name="ParentPageDirectory" class="PageDirectory" column="ParentPageDirectoryId" insert="false" update="false" />
    <property name="Name" column="Name" />
    <property name="UrlPath" column="UrlPath" />
    <property name="AccessRuleViolationActionId" column="AccessRuleViolationActionId" />
    <property name="UserAreaCodeForSignInRedirect" column="UserAreaCodeForSignInRedirect" />
    <many-to-one name="UserAreaForSignInRedirect" class="UserArea" column="UserAreaCodeForSignInRedirect" insert="false" update="false" />
    <property name="CreateDate" column="CreateDate" />
    <property name="CreatorId" column="CreatorId" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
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

  <class name="PageDirectoryAccessRule" table="PageDirectoryAccessRule" schema="{{schema}}">
    <id name="PageDirectoryAccessRuleId" column="PageDirectoryAccessRuleId"><generator class="native" /></id>
    <property name="PageDirectoryId" column="PageDirectoryId" />
    <many-to-one name="PageDirectory" class="PageDirectory" column="PageDirectoryId" insert="false" update="false" />
    <property name="UserAreaCode" column="UserAreaCode" />
    <many-to-one name="UserArea" class="UserArea" column="UserAreaCode" insert="false" update="false" />
    <property name="RoleId" column="RoleId" />
    <many-to-one name="Role" class="Role" column="RoleId" insert="false" update="false" />
    <property name="CreateDate" column="CreateDate" />
    <property name="CreatorId" column="CreatorId" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="PageDirectoryClosure" table="PageDirectoryClosure" schema="{{schema}}">
    <composite-id>
      <key-property name="AncestorPageDirectoryId" column="AncestorPageDirectoryId" />
      <key-property name="DescendantPageDirectoryId" column="DescendantPageDirectoryId" />
    </composite-id>
    <many-to-one name="AncestorPageDirectory" class="PageDirectory" column="AncestorPageDirectoryId" insert="false" update="false" />
    <many-to-one name="DescendantPageDirectory" class="PageDirectory" column="DescendantPageDirectoryId" insert="false" update="false" />
    <property name="Distance" column="Distance" />
  </class>

  <class name="PageDirectoryLocale" table="PageDirectoryLocale" schema="{{schema}}">
    <id name="PageDirectoryLocaleId" column="PageDirectoryLocaleId"><generator class="native" /></id>
    <property name="PageDirectoryId" column="PageDirectoryId" />
    <many-to-one name="PageDirectory" class="PageDirectory" column="PageDirectoryId" insert="false" update="false" />
    <property name="LocaleId" column="LocaleId" />
    <many-to-one name="Locale" class="Locale" column="LocaleId" insert="false" update="false" />
    <property name="UrlPath" column="UrlPath" />
    <property name="CreateDate" column="CreateDate" />
    <property name="CreatorId" column="CreatorId" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="PageDirectoryPath" table="PageDirectoryPath" schema="{{schema}}">
    <id name="PageDirectoryId" column="PageDirectoryId">
      <generator class="foreign"><param name="property">PageDirectory</param></generator>
    </id>
    <one-to-one name="PageDirectory" class="PageDirectory" constrained="true" />
    <property name="Depth" column="Depth" />
    <property name="FullUrlPath" column="FullUrlPath" />
  </class>

  <class name="PageGroup" table="PageGroup" schema="{{schema}}">
    <id name="PageGroupId" column="PageGroupId"><generator class="native" /></id>
    <property name="GroupName" column="GroupName" />
    <property name="ParentGroupId" column="ParentPageGroupId" />
    <many-to-one name="ParentPageGroup" class="PageGroup" column="ParentPageGroupId" insert="false" update="false" />
    <property name="CreateDate" column="CreateDate" />
    <property name="CreatorId" column="CreatorId" />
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

  <class name="PageGroupItem" table="PageGroupItem" schema="{{schema}}">
    <composite-id>
      <key-property name="PageId" column="PageId" />
      <key-property name="PageGroupId" column="PageGroupId" />
    </composite-id>
    <property name="Ordering" column="Ordering" />
    <property name="CreateDate" column="CreateDate" />
    <property name="CreatorId" column="CreatorId" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
    <many-to-one name="Page" class="Page" column="PageId" insert="false" update="false" />
    <many-to-one name="PageGroup" class="PageGroup" column="PageGroupId" insert="false" update="false" />
  </class>

  <class name="PagePublishStatusQuery" table="PagePublishStatusQuery" schema="{{schema}}">
    <composite-id>
      <key-property name="PageId" column="PageId" />
      <key-property name="PublishStatusQueryId" column="PublishStatusQueryId" />
    </composite-id>
    <property name="PageVersionId" column="PageVersionId" />
    <many-to-one name="Page" class="Page" column="PageId" insert="false" update="false" />
    <many-to-one name="PageVersion" class="PageVersion" column="PageVersionId" insert="false" update="false" />
  </class>

  <class name="PageTag" table="PageTag" schema="{{schema}}">
    <composite-id>
      <key-property name="PageId" column="PageId" />
      <key-property name="TagId" column="TagId" />
    </composite-id>
    <property name="CreateDate" column="CreateDate" />
    <property name="CreatorId" column="CreatorId" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
    <many-to-one name="Page" class="Page" column="PageId" insert="false" update="false" />
    <many-to-one name="Tag" class="Tag" column="TagId" insert="false" update="false" />
  </class>

  <class name="PageTemplate" table="PageTemplate" schema="{{schema}}">
    <id name="PageTemplateId" column="PageTemplateId"><generator class="native" /></id>
    <property name="PageTypeId" column="PageTypeId" />
    <property name="FileName" column="FileName" />
    <property name="FullPath" column="FullPath" />
    <property name="Name" column="Name" />
    <property name="Description" column="Description" />
    <property name="CustomEntityDefinitionCode" column="CustomEntityDefinitionCode" />
    <property name="CustomEntityModelType" column="CustomEntityModelType" />
    <property name="IsArchived" column="IsArchived" />
    <property name="CreateDate" column="CreateDate" />
    <property name="UpdateDate" column="UpdateDate" />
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
    <id name="PageTemplateRegionId" column="PageTemplateRegionId"><generator class="native" /></id>
    <property name="PageTemplateId" column="PageTemplateId" />
    <many-to-one name="PageTemplate" class="PageTemplate" column="PageTemplateId" insert="false" update="false" />
    <property name="Name" column="Name" />
    <property name="IsCustomEntityRegion" column="IsCustomEntityRegion" />
    <property name="CreateDate" column="CreateDate" />
    <property name="UpdateDate" column="UpdateDate" />
    <set name="PageVersionBlocks" inverse="true">
      <key column="PageTemplateRegionId" />
      <one-to-many class="PageVersionBlock" />
    </set>
  </class>

  <class name="PageVersion" table="PageVersion" schema="{{schema}}">
    <id name="PageVersionId" column="PageVersionId"><generator class="native" /></id>
    <property name="PageId" column="PageId" />
    <many-to-one name="Page" class="Page" column="PageId" insert="false" update="false" />
    <property name="PageTemplateId" column="PageTemplateId" />
    <many-to-one name="PageTemplate" class="PageTemplate" column="PageTemplateId" insert="false" update="false" />
    <property name="DisplayVersion" column="DisplayVersion" />
    <property name="Title" column="Title" />
    <property name="MetaDescription" column="MetaDescription" />
    <property name="WorkFlowStatusId" column="WorkFlowStatusId" />
    <property name="ExcludeFromSitemap" column="ExcludeFromSitemap" />
    <property name="OpenGraphTitle" column="OpenGraphTitle" />
    <property name="OpenGraphDescription" column="OpenGraphDescription" />
    <property name="OpenGraphImageId" column="OpenGraphImageId" />
    <many-to-one name="OpenGraphImageAsset" class="ImageAsset" column="OpenGraphImageId" insert="false" update="false" />
    <property name="CreateDate" column="CreateDate" />
    <property name="CreatorId" column="CreatorId" />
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

  <class name="PageVersionBlock" table="PageVersionBlock" schema="{{schema}}">
    <id name="PageVersionBlockId" column="PageVersionBlockId"><generator class="native" /></id>
    <property name="PageVersionId" column="PageVersionId" />
    <many-to-one name="PageVersion" class="PageVersion" column="PageVersionId" insert="false" update="false" />
    <property name="PageTemplateRegionId" column="PageTemplateRegionId" />
    <many-to-one name="PageTemplateRegion" class="PageTemplateRegion" column="PageTemplateRegionId" insert="false" update="false" />
    <property name="PageBlockTypeId" column="PageBlockTypeId" />
    <many-to-one name="PageBlockType" class="PageBlockType" column="PageBlockTypeId" insert="false" update="false" />
    <property name="SerializedData" column="SerializedData" />
    <property name="Ordering" column="Ordering" />
    <property name="PageBlockTypeTemplateId" column="PageBlockTypeTemplateId" />
    <many-to-one name="PageBlockTypeTemplate" class="PageBlockTypeTemplate" column="PageBlockTypeTemplateId" insert="false" update="false" />
    <property name="CreateDate" column="CreateDate" />
    <property name="CreatorId" column="CreatorId" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
    <property name="UpdateDate" column="UpdateDate" />
  </class>

  <class name="Permission" table="Permission" schema="{{schema}}">
    <id name="PermissionId" column="PermissionId"><generator class="native" /></id>
    <property name="EntityDefinitionCode" column="EntityDefinitionCode" />
    <property name="PermissionCode" column="PermissionCode" />
    <set name="RolePermissions" inverse="true">
      <key column="PermissionId" />
      <one-to-many class="RolePermission" />
    </set>
  </class>

  <class name="Role" table="Role" schema="{{schema}}">
    <id name="RoleId" column="RoleId"><generator class="native" /></id>
    <property name="Title" column="Title" />
    <property name="RoleCode" column="RoleCode" />
    <property name="UserAreaCode" column="UserAreaCode" />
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

  <class name="RolePermission" table="RolePermission" schema="{{schema}}">
    <composite-id>
      <key-property name="RoleId" column="RoleId" />
      <key-property name="PermissionId" column="PermissionId" />
    </composite-id>
    <many-to-one name="Role" class="Role" column="RoleId" insert="false" update="false" />
    <many-to-one name="Permission" class="Permission" column="PermissionId" insert="false" update="false" />
  </class>

  <class name="Tag" table="Tag" schema="{{schema}}">
    <id name="TagId" column="TagId"><generator class="native" /></id>
    <property name="TagText" column="TagText" />
    <property name="CreateDate" column="CreateDate" />
  </class>

  <class name="User" table="User" schema="{{schema}}">
    <id name="UserId" column="UserId"><generator class="native" /></id>
    <property name="FirstName" column="FirstName" />
    <property name="LastName" column="LastName" />
    <property name="DisplayName" column="DisplayName" />
    <property name="Email" column="Email" />
    <property name="UniqueEmail" column="UniqueEmail" />
    <property name="Username" column="Username" />
    <property name="UniqueUsername" column="UniqueUsername" />
    <property name="EmailDomainId" column="EmailDomainId" />
    <many-to-one name="EmailDomain" class="EmailDomain" column="EmailDomainId" insert="false" update="false" />
    <property name="Password" column="Password" />
    <property name="PasswordHashVersion" column="PasswordHashVersion" />
    <property name="SecurityStamp" column="SecurityStamp" />
    <property name="DeletedDate" column="DeletedDate" />
    <property name="DeactivatedDate" column="DeactivatedDate" />
    <property name="LastPasswordChangeDate" column="LastPasswordChangeDate" />
    <property name="LastSignInDate" column="LastSignInDate" />
    <property name="PreviousSignInDate" column="PreviousSignInDate" />
    <property name="RequirePasswordChange" column="RequirePasswordChange" />
    <property name="RoleId" column="RoleId" />
    <many-to-one name="Role" class="Role" column="RoleId" insert="false" update="false" />
    <property name="UserAreaCode" column="UserAreaCode" />
    <many-to-one name="UserArea" class="UserArea" column="UserAreaCode" insert="false" update="false" />
    <property name="IsSystemAccount" column="IsSystemAccount" />
    <property name="AccountVerifiedDate" column="AccountVerifiedDate" />
    <property name="CreateDate" column="CreateDate" />
    <property name="CreatorId" column="CreatorId" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="UserArea" table="UserArea" schema="{{schema}}">
    <id name="UserAreaCode" column="UserAreaCode"><generator class="assigned" /></id>
    <property name="Name" column="Name" />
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

FILE: GetActiveUserByUniqueUsername.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetActiveUserByUniqueUsernameQuery
{
    public static IQuery GetActiveUserByUniqueUsername(ISession session, string userAreaCode, string uniqueUsername)
    {
        const string hql = "from User u where u.UserAreaCode = :userAreaCode and u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null and u.UniqueUsername = :uniqueUsername";
        return session.CreateQuery(hql)
            .SetParameter("userAreaCode", userAreaCode)
            .SetParameter("uniqueUsername", uniqueUsername);
    }
}
```

FILE: GetActiveUserByUniqueUsername.hql | HqlQuery
```hql
from User u where u.UserAreaCode = :userAreaCode and u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null and u.UniqueUsername = :uniqueUsername
```

FILE: GetAllActiveLocales.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllActiveLocalesQuery
{
    public static IQuery GetAllActiveLocales(ISession session)
    {
        const string hql = "from Locale l where l.IsActive = true order by l.LocaleName";
        return session.CreateQuery(hql);
    }
}
```

FILE: GetAllActiveLocales.hql | HqlQuery
```hql
from Locale l where l.IsActive = true order by l.LocaleName
```

FILE: GetAllPageBlockTypeSummaries.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageBlockTypeSummariesQuery
{
    public static IQuery GetAllPageBlockTypeSummaries(ISession session)
    {
        const string hql = "select distinct t from PageBlockType t left join fetch t.PageBlockTemplates where t.IsArchived = false order by t.Name";
        return session.CreateQuery(hql);
    }
}
```

FILE: GetAllPageBlockTypeSummaries.hql | HqlQuery
```hql
select distinct t from PageBlockType t left join fetch t.PageBlockTemplates where t.IsArchived = false order by t.Name
```

FILE: GetAllPageDirectoryRoutes.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageDirectoryRoutesQuery
{
    public static IQuery GetAllPageDirectoryRoutes(ISession session)
    {
        const string hql = "select distinct d from PageDirectory d left join fetch d.AccessRules left join fetch d.PageDirectoryLocales";
        return session.CreateQuery(hql);
    }
}
```

FILE: GetAllPageDirectoryRoutes.hql | HqlQuery
```hql
select distinct d from PageDirectory d left join fetch d.AccessRules left join fetch d.PageDirectoryLocales
```

FILE: GetAllPageGroupMicroSummaries.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupMicroSummariesQuery
{
    public static IQuery GetAllPageGroupMicroSummaries(ISession session)
    {
        const string hql = "select g.GroupName, g.PageGroupId, g.ParentGroupId from PageGroup g order by g.GroupName";
        return session.CreateQuery(hql);
    }
}
```

FILE: GetAllPageGroupMicroSummaries.hql | HqlQuery
```hql
select g.GroupName, g.PageGroupId, g.ParentGroupId from PageGroup g order by g.GroupName
```

FILE: GetAllPageGroupSummaries.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupSummariesQuery
{
    public static IQuery GetAllPageGroupSummaries(ISession session)
    {
        const string hql = "select g, (select count(i) from PageGroupItem i where i.PageGroup = g) from PageGroup g join fetch g.Creator order by g.GroupName";
        return session.CreateQuery(hql);
    }
}
```

FILE: GetAllPageGroupSummaries.hql | HqlQuery
```hql
select g, (select count(i) from PageGroupItem i where i.PageGroup = g) from PageGroup g join fetch g.Creator order by g.GroupName
```

FILE: GetAllPageTemplateMicroSummaries.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageTemplateMicroSummariesQuery
{
    public static IQuery GetAllPageTemplateMicroSummaries(ISession session)
    {
        const string hql = "from PageTemplate p where p.IsArchived = false order by p.FileName";
        return session.CreateQuery(hql);
    }
}
```

FILE: GetAllPageTemplateMicroSummaries.hql | HqlQuery
```hql
from PageTemplate p where p.IsArchived = false order by p.FileName
```

FILE: GetPageWithAccessRules.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageWithAccessRulesQuery
{
    public static IQuery GetPageWithAccessRules(ISession session, int pageId)
    {
        const string hql = "select distinct p from Page p left join fetch p.AccessRules where p.PageId = :pageId";
        return session.CreateQuery(hql)
            .SetParameter("pageId", pageId);
    }
}
```

FILE: GetPageWithAccessRules.hql | HqlQuery
```hql
select distinct p from Page p left join fetch p.AccessRules where p.PageId = :pageId
```

FILE: GetPageWithAccessRulesById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageWithAccessRulesByIdQuery
{
    public static IQuery GetPageWithAccessRulesById(ISession session, int id)
    {
        const string hql = "select distinct p from Page p left join fetch p.AccessRules where p.PageId = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id);
    }
}
```

FILE: GetPageWithAccessRulesById.hql | HqlQuery
```hql
select distinct p from Page p left join fetch p.AccessRules where p.PageId = :id
```

FILE: GetAllPagesWithAccessRules.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPagesWithAccessRulesQuery
{
    public static IQuery GetAllPagesWithAccessRules(ISession session)
    {
        const string hql = "select distinct p from Page p left join fetch p.AccessRules";
        return session.CreateQuery(hql);
    }
}
```

FILE: GetAllPagesWithAccessRules.hql | HqlQuery
```hql
select distinct p from Page p left join fetch p.AccessRules
```

FILE: GetInheritedAccessRulesForPage.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetInheritedAccessRulesForPageQuery
{
    public static IQuery GetInheritedAccessRulesForPage(ISession session, int pageDirectoryId)
    {
        const string hql = "select distinct c from PageDirectoryClosure c join fetch c.AncestorPageDirectory a left join fetch a.AccessRules left join fetch a.PageDirectoryPath where c.DescendantPageDirectoryId = :pageDirectoryId and exists (select r.PageDirectoryAccessRuleId from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId) order by c.Distance desc";
        return session.CreateQuery(hql)
            .SetParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: GetInheritedAccessRulesForPage.hql | HqlQuery
```hql
select distinct c from PageDirectoryClosure c join fetch c.AncestorPageDirectory a left join fetch a.AccessRules left join fetch a.PageDirectoryPath where c.DescendantPageDirectoryId = :pageDirectoryId and exists (select r.PageDirectoryAccessRuleId from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId) order by c.Distance desc
```

FILE: GetInheritedAccessRulesForPageDirectory.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetInheritedAccessRulesForPageDirectoryQuery
{
    public static IQuery GetInheritedAccessRulesForPageDirectory(ISession session, int pageDirectoryId)
    {
        const string hql = "select distinct c from PageDirectoryClosure c join fetch c.AncestorPageDirectory a left join fetch a.AccessRules left join fetch a.PageDirectoryPath where c.DescendantPageDirectoryId = :pageDirectoryId and c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId and exists (select r.PageDirectoryAccessRuleId from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId) order by c.Distance desc";
        return session.CreateQuery(hql)
            .SetParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: GetInheritedAccessRulesForPageDirectory.hql | HqlQuery
```hql
select distinct c from PageDirectoryClosure c join fetch c.AncestorPageDirectory a left join fetch a.AccessRules left join fetch a.PageDirectoryPath where c.DescendantPageDirectoryId = :pageDirectoryId and c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId and exists (select r.PageDirectoryAccessRuleId from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId) order by c.Distance desc
```

FILE: GetPageDirectoryWithAccessRules.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryWithAccessRulesQuery
{
    public static IQuery GetPageDirectoryWithAccessRules(ISession session, int pageDirectoryId)
    {
        const string hql = "select distinct d from PageDirectory d left join fetch d.AccessRules where d.PageDirectoryId = :pageDirectoryId";
        return session.CreateQuery(hql)
            .SetParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: GetPageDirectoryWithAccessRules.hql | HqlQuery
```hql
select distinct d from PageDirectory d left join fetch d.AccessRules where d.PageDirectoryId = :pageDirectoryId
```

FILE: GetPageDirectoryWithAccessRulesById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryWithAccessRulesByIdQuery
{
    public static IQuery GetPageDirectoryWithAccessRulesById(ISession session, int id)
    {
        const string hql = "select distinct d from PageDirectory d left join fetch d.AccessRules where d.PageDirectoryId = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id);
    }
}
```

FILE: GetPageDirectoryWithAccessRulesById.hql | HqlQuery
```hql
select distinct d from PageDirectory d left join fetch d.AccessRules where d.PageDirectoryId = :id
```

FILE: GetPageDirectoryById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryByIdQuery
{
    public static IQuery GetPageDirectoryById(ISession session, int id)
    {
        const string hql = "from PageDirectory d where d.PageDirectoryId = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id);
    }
}
```

FILE: GetPageDirectoryById.hql | HqlQuery
```hql
from PageDirectory d where d.PageDirectoryId = :id
```

FILE: GetPageDetailsVersions.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageDetailsVersionsQuery
{
    public static IQuery GetPageDetailsVersions(ISession session, int pageId)
    {
        const string hql = "select v from PageVersion v join fetch v.Creator join fetch v.PageTemplate t join fetch v.Page p join fetch p.Creator left join fetch v.OpenGraphImageAsset oga left join fetch oga.Creator where t.IsArchived = false and p.PageId = :pageId order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc, case when v.WorkFlowStatusId = 2 then 1 else 0 end desc, v.CreateDate desc";
        return session.CreateQuery(hql)
            .SetParameter("pageId", pageId);
    }
}
```

FILE: GetPageDetailsVersions.hql | HqlQuery
```hql
select v from PageVersion v join fetch v.Creator join fetch v.PageTemplate t join fetch v.Page p join fetch p.Creator left join fetch v.OpenGraphImageAsset oga left join fetch oga.Creator where t.IsArchived = false and p.PageId = :pageId order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc, case when v.WorkFlowStatusId = 2 then 1 else 0 end desc, v.CreateDate desc
```

FILE: GetPageTemplateRegionsByPageVersionId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplateRegionsByPageVersionIdQuery
{
    public static IQuery GetPageTemplateRegionsByPageVersionId(ISession session, int pageVersionId)
    {
        const string hql = "select r.PageTemplateRegionId, r.Name from PageVersion v join v.PageTemplate t join t.PageTemplateRegions r where v.PageVersionId = :pageVersionId and t.IsArchived = false and r.IsCustomEntityRegion = false order by r.UpdateDate";
        return session.CreateQuery(hql)
            .SetParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: GetPageTemplateRegionsByPageVersionId.hql | HqlQuery
```hql
select r.PageTemplateRegionId, r.Name from PageVersion v join v.PageTemplate t join t.PageTemplateRegions r where v.PageVersionId = :pageVersionId and t.IsArchived = false and r.IsCustomEntityRegion = false order by r.UpdateDate
```

FILE: GetPageVersionBlocksByPageVersionId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlocksByPageVersionIdQuery
{
    public static IQuery GetPageVersionBlocksByPageVersionId(ISession session, int pageVersionId)
    {
        const string hql = "select b from PageVersionBlock b join b.PageBlockType t where t.IsArchived = false and b.PageVersionId = :pageVersionId";
        return session.CreateQuery(hql)
            .SetParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: GetPageVersionBlocksByPageVersionId.hql | HqlQuery
```hql
select b from PageVersionBlock b join b.PageBlockType t where t.IsArchived = false and b.PageVersionId = :pageVersionId
```

FILE: GetPageVersionBlocksByPageVersionIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlocksByPageVersionIdsQuery
{
    public static IQuery GetPageVersionBlocksByPageVersionIds(ISession session, IEnumerable<int> pageVersionIds)
    {
        const string hql = "select b from PageVersionBlock b join b.PageBlockType t where t.IsArchived = false and b.PageVersionId in (:pageVersionIds)";
        return session.CreateQuery(hql)
            .SetParameterList("pageVersionIds", pageVersionIds);
    }
}
```

FILE: GetPageVersionBlocksByPageVersionIds.hql | HqlQuery
```hql
select b from PageVersionBlock b join b.PageBlockType t where t.IsArchived = false and b.PageVersionId in (:pageVersionIds)
```

FILE: GetPageRenderVersionById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderVersionByIdQuery
{
    public static IQuery GetPageRenderVersionById(ISession session, int pageId, int pageVersionId)
    {
        const string hql = "select distinct v from PageVersion v left join fetch v.Page left join fetch v.OpenGraphImageAsset join fetch v.PageTemplate t left join fetch t.PageTemplateRegions where t.IsArchived = false and v.PageId = :pageId and v.PageVersionId = :pageVersionId";
        return session.CreateQuery(hql)
            .SetParameter("pageId", pageId)
            .SetParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: GetPageRenderVersionById.hql | HqlQuery
```hql
select distinct v from PageVersion v left join fetch v.Page left join fetch v.OpenGraphImageAsset join fetch v.PageTemplate t left join fetch t.PageTemplateRegions where t.IsArchived = false and v.PageId = :pageId and v.PageVersionId = :pageVersionId
```

FILE: GetPageRenderVersionByPublishStatus.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderVersionByPublishStatusQuery
{
    public static IQuery GetPageRenderVersionByPublishStatus(ISession session, int pageId, short publishStatus)
    {
        const string hql = "select distinct v from PagePublishStatusQuery q join q.PageVersion v left join fetch v.Page left join fetch v.OpenGraphImageAsset join fetch v.PageTemplate t left join fetch t.PageTemplateRegions where t.IsArchived = false and q.PageId = :pageId and q.PublishStatusQueryId = :publishStatus";
        return session.CreateQuery(hql)
            .SetParameter("pageId", pageId)
            .SetParameter("publishStatus", publishStatus);
    }
}
```

FILE: GetPageRenderVersionByPublishStatus.hql | HqlQuery
```hql
select distinct v from PagePublishStatusQuery q join q.PageVersion v left join fetch v.Page left join fetch v.OpenGraphImageAsset join fetch v.PageTemplate t left join fetch t.PageTemplateRegions where t.IsArchived = false and q.PageId = :pageId and q.PublishStatusQueryId = :publishStatus
```

FILE: GetPageVersionsByPublishStatus.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionsByPublishStatusQuery
{
    public static IQuery GetPageVersionsByPublishStatus(ISession session, IEnumerable<int> pageIds, short publishStatus)
    {
        const string hql = "select distinct v from PagePublishStatusQuery q join q.PageVersion v left join fetch v.Page left join fetch v.OpenGraphImageAsset join fetch v.PageTemplate t left join fetch t.PageTemplateRegions where t.IsArchived = false and q.PageId in (:pageIds) and q.PublishStatusQueryId = :publishStatus";
        return session.CreateQuery(hql)
            .SetParameterList("pageIds", pageIds)
            .SetParameter("publishStatus", publishStatus);
    }
}
```

FILE: GetPageVersionsByPublishStatus.hql | HqlQuery
```hql
select distinct v from PagePublishStatusQuery q join q.PageVersion v left join fetch v.Page left join fetch v.OpenGraphImageAsset join fetch v.PageTemplate t left join fetch t.PageTemplateRegions where t.IsArchived = false and q.PageId in (:pageIds) and q.PublishStatusQueryId = :publishStatus
```

FILE: GetPageSummaryVersionById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageSummaryVersionByIdQuery
{
    public static IQuery GetPageSummaryVersionById(ISession session, int pageId, int pageVersionId)
    {
        const string hql = "select v from PageVersion v left join fetch v.OpenGraphImageAsset join v.PageTemplate t where t.IsArchived = false and v.PageId = :pageId and v.PageVersionId = :pageVersionId";
        return session.CreateQuery(hql)
            .SetParameter("pageId", pageId)
            .SetParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: GetPageSummaryVersionById.hql | HqlQuery
```hql
select v from PageVersion v left join fetch v.OpenGraphImageAsset join v.PageTemplate t where t.IsArchived = false and v.PageId = :pageId and v.PageVersionId = :pageVersionId
```

FILE: GetPageSummaryVersionByPublishStatus.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageSummaryVersionByPublishStatusQuery
{
    public static IQuery GetPageSummaryVersionByPublishStatus(ISession session, int pageId, short publishStatus)
    {
        const string hql = "select v from PagePublishStatusQuery q join q.PageVersion v left join fetch v.OpenGraphImageAsset join fetch v.PageTemplate t where t.IsArchived = false and q.PageId = :pageId and q.PublishStatusQueryId = :publishStatus";
        return session.CreateQuery(hql)
            .SetParameter("pageId", pageId)
            .SetParameter("publishStatus", publishStatus);
    }
}
```

FILE: GetPageSummaryVersionByPublishStatus.hql | HqlQuery
```hql
select v from PagePublishStatusQuery q join q.PageVersion v left join fetch v.OpenGraphImageAsset join fetch v.PageTemplate t where t.IsArchived = false and q.PageId = :pageId and q.PublishStatusQueryId = :publishStatus
```

FILE: GetPageSummariesByIdRange.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageSummariesByIdRangeQuery
{
    public static IQuery GetPageSummariesByIdRange(ISession session, IEnumerable<int> pageIds)
    {
        const string hql = "select p from PagePublishStatusQuery q join q.Page p join fetch p.Creator join q.PageVersion v join v.PageTemplate t where t.IsArchived = false and q.PublishStatusQueryId = 1 and q.PageId in (:pageIds)";
        return session.CreateQuery(hql)
            .SetParameterList("pageIds", pageIds);
    }
}
```

FILE: GetPageSummariesByIdRange.hql | HqlQuery
```hql
select p from PagePublishStatusQuery q join q.Page p join fetch p.Creator join q.PageVersion v join v.PageTemplate t where t.IsArchived = false and q.PublishStatusQueryId = 1 and q.PageId in (:pageIds)
```

FILE: GetPageTemplateWithRegions.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplateWithRegionsQuery
{
    public static IQuery GetPageTemplateWithRegions(ISession session, int pageTemplateId)
    {
        const string hql = "select distinct t from PageTemplate t left join fetch t.PageTemplateRegions where t.PageTemplateId = :pageTemplateId";
        return session.CreateQuery(hql)
            .SetParameter("pageTemplateId", pageTemplateId);
    }
}
```

FILE: GetPageTemplateWithRegions.hql | HqlQuery
```hql
select distinct t from PageTemplate t left join fetch t.PageTemplateRegions where t.PageTemplateId = :pageTemplateId
```

FILE: GetPageVersionBlockEntityMicroSummaries.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockEntityMicroSummariesQuery
{
    public static IQuery GetPageVersionBlockEntityMicroSummaries(ISession session, IEnumerable<int> pageVersionBlockIds)
    {
        const string hql = "select b.PageVersionBlockId, v.PageId, v.Title, (select count(q) from PagePublishStatusQuery q where q.PageVersion = v) from PageVersionBlock b join b.PageVersion v join b.PageBlockType t where t.IsArchived = false and b.PageVersionBlockId in (:pageVersionBlockIds)";
        return session.CreateQuery(hql)
            .SetParameterList("pageVersionBlockIds", pageVersionBlockIds);
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummaries.hql | HqlQuery
```hql
select b.PageVersionBlockId, v.PageId, v.Title, (select count(q) from PagePublishStatusQuery q where q.PageVersion = v) from PageVersionBlock b join b.PageVersion v join b.PageBlockType t where t.IsArchived = false and b.PageVersionBlockId in (:pageVersionBlockIds)
```

FILE: GetPageVersionEntityMicroSummaries.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionEntityMicroSummariesQuery
{
    public static IQuery GetPageVersionEntityMicroSummaries(ISession session, IEnumerable<int> pageVersionIds)
    {
        const string hql = "select v.PageVersionId, v.PageId, v.Title, (select count(q) from PagePublishStatusQuery q where q.PageVersion = v) from PageVersion v where v.PageVersionId in (:pageVersionIds)";
        return session.CreateQuery(hql)
            .SetParameterList("pageVersionIds", pageVersionIds);
    }
}
```

FILE: GetPageVersionEntityMicroSummaries.hql | HqlQuery
```hql
select v.PageVersionId, v.PageId, v.Title, (select count(q) from PagePublishStatusQuery q where q.PageVersion = v) from PageVersion v where v.PageVersionId in (:pageVersionIds)
```

FILE: GetPageVersionBlockWithFileName.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockWithFileNameQuery
{
    public static IQuery GetPageVersionBlockWithFileName(ISession session, int pageVersionBlockId)
    {
        const string hql = "select b, t.FileName from PageVersionBlock b join b.PageBlockType t where t.IsArchived = false and b.PageVersionBlockId = :pageVersionBlockId";
        return session.CreateQuery(hql)
            .SetParameter("pageVersionBlockId", pageVersionBlockId);
    }
}
```

FILE: GetPageVersionBlockWithFileName.hql | HqlQuery
```hql
select b, t.FileName from PageVersionBlock b join b.PageBlockType t where t.IsArchived = false and b.PageVersionBlockId = :pageVersionBlockId
```

FILE: GetOrderedPageVersionBlockIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetOrderedPageVersionBlockIdsQuery
{
    public static IQuery GetOrderedPageVersionBlockIds(ISession session, int pageVersionId, int pageTemplateRegionId)
    {
        const string hql = "select b.PageVersionBlockId from PageVersionBlock b join b.PageBlockType t where t.IsArchived = false and b.PageVersionId = :pageVersionId and b.PageTemplateRegionId = :pageTemplateRegionId order by b.Ordering";
        return session.CreateQuery(hql)
            .SetParameter("pageVersionId", pageVersionId)
            .SetParameter("pageTemplateRegionId", pageTemplateRegionId);
    }
}
```

FILE: GetOrderedPageVersionBlockIds.hql | HqlQuery
```hql
select b.PageVersionBlockId from PageVersionBlock b join b.PageBlockType t where t.IsArchived = false and b.PageVersionId = :pageVersionId and b.PageTemplateRegionId = :pageTemplateRegionId order by b.Ordering
```

FILE: GetPageVersionSummariesByPageId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionSummariesByPageIdQuery
{
    public static IQuery GetPageVersionSummariesByPageId(ISession session, int pageId, int pageNumber, int pageSize)
    {
        const string hql = "select v from PageVersion v join fetch v.Creator join fetch v.PageTemplate t left join fetch v.OpenGraphImageAsset where t.IsArchived = false and v.PageId = :pageId order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc, v.CreateDate desc";
        return session.CreateQuery(hql)
            .SetParameter("pageId", pageId)
            .SetFirstResult((pageNumber - 1) * pageSize)
            .SetMaxResults(pageSize);
    }
}
```

FILE: GetPageVersionSummariesByPageId.hql | HqlQuery
```hql
select v from PageVersion v join fetch v.Creator join fetch v.PageTemplate t left join fetch v.OpenGraphImageAsset where t.IsArchived = false and v.PageId = :pageId order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc, v.CreateDate desc
```

FILE: GetRoleCodeLookup.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetRoleCodeLookupQuery
{
    public static IQuery GetRoleCodeLookup(ISession session)
    {
        const string hql = "select r.RoleCode, r.RoleId from Role r where r.RoleCode is not null";
        return session.CreateQuery(hql);
    }
}
```

FILE: GetRoleCodeLookup.hql | HqlQuery
```hql
select r.RoleCode, r.RoleId from Role r where r.RoleCode is not null
```

FILE: GetUpdateCurrentUserById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUpdateCurrentUserByIdQuery
{
    public static IQuery GetUpdateCurrentUserById(ISession session, int userId)
    {
        const string hql = "select u.Email, u.FirstName, u.LastName from User u where u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null and u.UserId = :userId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: GetUpdateCurrentUserById.hql | HqlQuery
```hql
select u.Email, u.FirstName, u.LastName from User u where u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null and u.UserId = :userId
```

FILE: GetPageWithTagsById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageWithTagsByIdQuery
{
    public static IQuery GetPageWithTagsById(ISession session, int id)
    {
        const string hql = "select distinct p from Page p left join fetch p.PageTags pt left join fetch pt.Tag where p.PageId = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id);
    }
}
```

FILE: GetPageWithTagsById.hql | HqlQuery
```hql
select distinct p from Page p left join fetch p.PageTags pt left join fetch pt.Tag where p.PageId = :id
```

FILE: GetDraftPageVersionByPageId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetDraftPageVersionByPageIdQuery
{
    public static IQuery GetDraftPageVersionByPageId(ISession session, int id)
    {
        const string hql = "select v from PageVersion v join v.PageTemplate t where t.IsArchived = false and v.PageId = :id and v.WorkFlowStatusId = 1";
        return session.CreateQuery(hql)
            .SetParameter("id", id);
    }
}
```

FILE: GetDraftPageVersionByPageId.hql | HqlQuery
```hql
select v from PageVersion v join v.PageTemplate t where t.IsArchived = false and v.PageId = :id and v.WorkFlowStatusId = 1
```

FILE: GetPageVersionBlockForUpdate.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockForUpdateQuery
{
    public static IQuery GetPageVersionBlockForUpdate(ISession session, int id)
    {
        const string hql = "select b, t.FileName from PageVersionBlock b join b.PageBlockType t where b.PageVersionBlockId = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id);
    }
}
```

FILE: GetPageVersionBlockForUpdate.hql | HqlQuery
```hql
select b, t.FileName from PageVersionBlock b join b.PageBlockType t where b.PageVersionBlockId = :id
```

FILE: GetUpdatableUserById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUpdatableUserByIdQuery
{
    public static IQuery GetUpdatableUserById(ISession session, int id)
    {
        const string hql = "from User u where u.DeletedDate is null and u.IsSystemAccount = false and u.UserId = :id";
        return session.CreateQuery(hql)
            .SetParameter("id", id);
    }
}
```

FILE: GetUpdatableUserById.hql | HqlQuery
```hql
from User u where u.DeletedDate is null and u.IsSystemAccount = false and u.UserId = :id
```

FILE: GetUserDetailsById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserDetailsByIdQuery
{
    public static IQuery GetUserDetailsById(ISession session, int userId)
    {
        const string hql = "select u from User u left join fetch u.Creator left join fetch u.Role where u.UserId = :userId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: GetUserDetailsById.hql | HqlQuery
```hql
select u from User u left join fetch u.Creator left join fetch u.Role where u.UserId = :userId
```

FILE: GetUserByEmail.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserByEmailQuery
{
    public static IQuery GetUserByEmail(ISession session, string userAreaCode, string email)
    {
        const string hql = "from User u where u.UserAreaCode = :userAreaCode and u.Email = :email";
        return session.CreateQuery(hql)
            .SetParameter("userAreaCode", userAreaCode)
            .SetParameter("email", email);
    }
}
```

FILE: GetUserByEmail.hql | HqlQuery
```hql
from User u where u.UserAreaCode = :userAreaCode and u.Email = :email
```

FILE: GetUserMicroSummaryById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByIdQuery
{
    public static IQuery GetUserMicroSummaryById(ISession session, int userId)
    {
        const string hql = "from User u where u.UserId = :userId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: GetUserMicroSummaryById.hql | HqlQuery
```hql
from User u where u.UserId = :userId
```

FILE: GetUserByUsername.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserByUsernameQuery
{
    public static IQuery GetUserByUsername(ISession session, string userAreaCode, string username)
    {
        const string hql = "from User u where u.UserAreaCode = :userAreaCode and u.UniqueUsername = :username";
        return session.CreateQuery(hql)
            .SetParameter("userAreaCode", userAreaCode)
            .SetParameter("username", username);
    }
}
```

FILE: GetUserByUsername.hql | HqlQuery
```hql
from User u where u.UserAreaCode = :userAreaCode and u.UniqueUsername = :username
```

FILE: GetUserEmailById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserEmailByIdQuery
{
    public static IQuery GetUserEmailById(ISession session, int userId)
    {
        const string hql = "select u.Email from User u where u.UserId = :userId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: GetUserEmailById.hql | HqlQuery
```hql
select u.Email from User u where u.UserId = :userId
```

FILE: GetPageDirectoryMicroSummariesByIdRange.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryMicroSummariesByIdRangeQuery
{
    public static IQuery GetPageDirectoryMicroSummariesByIdRange(ISession session, IEnumerable<int> pageDirectoryIds)
    {
        const string hql = "select d.PageDirectoryId, case when d.Name is null then d.UrlPath else d.Name end from PageDirectory d where d.PageDirectoryId in (:pageDirectoryIds)";
        return session.CreateQuery(hql)
            .SetParameterList("pageDirectoryIds", pageDirectoryIds);
    }
}
```

FILE: GetPageDirectoryMicroSummariesByIdRange.hql | HqlQuery
```hql
select d.PageDirectoryId, case when d.Name is null then d.UrlPath else d.Name end from PageDirectory d where d.PageDirectoryId in (:pageDirectoryIds)
```

FILE: GetPageDirectoryTree.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryTreeQuery
{
    public static IQuery GetPageDirectoryTree(ISession session)
    {
        const string hql = "select d, (select count(p) from Page p where p.PageDirectory = d) from PageDirectory d join fetch d.Creator";
        return session.CreateQuery(hql);
    }
}
```

FILE: GetPageDirectoryTree.hql | HqlQuery
```hql
select d, (select count(p) from Page p where p.PageDirectory = d) from PageDirectory d join fetch d.Creator
```

FILE: GetAllPageVersionRouteInfo.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageVersionRouteInfoQuery
{
    public static IQuery GetAllPageVersionRouteInfo(ISession session)
    {
        const string hql = "select v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId from PageVersion v join v.PageTemplate t where t.IsArchived = false";
        return session.CreateQuery(hql);
    }
}
```

FILE: GetAllPageVersionRouteInfo.hql | HqlQuery
```hql
select v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId from PageVersion v join v.PageTemplate t where t.IsArchived = false
```

FILE: GetAllPageTemplateRouteInfo.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageTemplateRouteInfoQuery
{
    public static IQuery GetAllPageTemplateRouteInfo(ISession session)
    {
        const string hql = "select t.PageTemplateId, (select count(r) from PageTemplateRegion r where r.PageTemplate = t and r.IsCustomEntityRegion = false), (select count(r) from PageTemplateRegion r where r.PageTemplate = t and r.IsCustomEntityRegion = true) from PageTemplate t where t.IsArchived = false";
        return session.CreateQuery(hql);
    }
}
```

FILE: GetAllPageTemplateRouteInfo.hql | HqlQuery
```hql
select t.PageTemplateId, (select count(r) from PageTemplateRegion r where r.PageTemplate = t and r.IsCustomEntityRegion = false), (select count(r) from PageTemplateRegion r where r.PageTemplate = t and r.IsCustomEntityRegion = true) from PageTemplate t where t.IsArchived = false
```

FILE: GetAllPageAccessRules.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageAccessRulesQuery
{
    public static IQuery GetAllPageAccessRules(ISession session)
    {
        const string hql = "from PageAccessRule r order by r.UserAreaCode, r.RoleId";
        return session.CreateQuery(hql);
    }
}
```

FILE: GetAllPageAccessRules.hql | HqlQuery
```hql
from PageAccessRule r order by r.UserAreaCode, r.RoleId
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model; exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "CofoundryDbContext.cs has no NHibernate file: its DbSet properties are represented by the class mappings in the single hbm.xml document. The Map classes (EmailDomainMap ... UserMap) are translated into that document and are not emitted as C# files.",
    "Entity classes keep the scalar foreign-key properties (for example PageId, PageDirectoryId) and map each reference next to them as many-to-one with insert=false and update=false on the same column.",
    "Interfaces (IUpdateAuditable, ICreateAuditable, IEntityTag, IEntityVersion, IEntityAccessRule and others), the [Obsolete] attributes, the field-keyword property bodies with NavigationPropertyNotInitializedException, and the XML documentation comments are dropped; no attributes remain on the entity classes.",
    "Methods that need types or constants not present in the input (Role.IsAnonymousRole, Role.IsSuperAdminRole) are not translated.",
    "Kept simple methods: Page.GetId, PageAccessRule.GetId, PageDirectoryAccessRule.GetId, PageDirectory.GetId, PageVersionBlock.GetVersionBlockId, PageTemplate.IsCustomEntityTemplate, Permission.GetUniqueCode, Permission.GetRequiredUniqueCode, User.IsEnabled, User.CanSignIn.",
    "Nullable reference properties and non-nullable navigation properties are initialised with null! or string.Empty/new List to satisfy nullable reference types; the NHibernate proxies need the virtual modifier, which every mapped property has.",
    "All collections are mapped as set with inverse=true, which lets several fetch joins combine without the multiple-bag error; distinct is used in queries that fetch collections to remove the duplicated root rows.",
    "Composite keys (ImageAssetGroupItem, ImageAssetTag, PageDirectoryClosure, PageGroupItem, PagePublishStatusQuery, PageTag, RolePermission) are mapped with composite-id. The entity classes do not override Equals or GetHashCode, as the input does not define them.",
    "PageDirectoryPath uses the foreign id generator on its one-to-one association to PageDirectory, because the EF mapping makes the primary key a foreign key.",
    "Identity primary keys use the native generator, which resolves to identity on SQL Server; UserArea uses the assigned generator because its key is the 3-character UserAreaCode.",
    "Column name differences follow the input: ImageAsset.DefaultAnchorLocation maps to ImageCropAnchorLocationId; PageGroup.ParentGroupId maps to ParentPageGroupId.",
    "Page.CustomEntityDefinitionCode and Page.PublishStatusCode are non-Unicode in the input and are mapped with type AnsiString. Other char(n) columns (UserAreaCode, RoleCode, PermissionCode, VerificationToken) are mapped as plain string, which gives the same values for exact-length data.",
    "Database triggers named in the Map classes (for example Cofoundry.Page_CascadeDelete) are database objects and are not represented in the mappings.",
    "The table named PageDirectoryLocale is given explicitly in the input and is mapped so; all other tables take the entity name.",
    "WorkFlowStatus numeric values are assumed: Draft = 1 and Published = 2. These literals appear in the queries that order or filter by WorkFlowStatusId.",
    "PublishStatusQuery.Latest is assumed to be 1 and is written as a literal in GetPageSummariesByIdRange, whose source query has no publish-status parameter. Every other publish-status query takes publishStatus as a short, which the caller sets to the numeric value of the PublishStatusQuery enum.",
    "The date-based part of the Cofoundry FilterByStatus logic and the FilterActive helper are not reproduced; the queries rely only on the PagePublishStatusQuery lookup table and on the PageTemplate.IsArchived filter, which is assumed to be what FilterActive applies to page versions.",
    "Parameters that the source passes through a service before the query (normalised email, unique username) are received already normalised by the caller: GetUserByEmail and GetUserByUsername take the value the handler would have computed.",
    "GetPageVersionSummariesByPageId takes pageNumber and pageSize as the paging parameters, with pageNumber starting at 1, and applies them with SetFirstResult and SetMaxResults. The total count query is not translated.",
    "Queries whose handler returns a projection that needs a class missing from the input (PageGroupMicroSummary, UpdateCurrentUserCommand and similar) return tuples or entities instead; the caller does the final mapping.",
    "Collection fetches that need first-row semantics (for example PageTags in GetPageDetailsByIdQueryHandler) are not fetched; the tags are loaded lazily by the mapper within the session.",
    "Queries translated from commented-out code were written from the comment, where the handler body does not compile: GetPageTemplateRegionsByPageVersionId (GetRegionsAsync), GetPageSummariesByIdRange (QueryPages), GetPageSummaryVersionByPublishStatus, GetPageRenderVersionByPublishStatus and GetPageVersionsByPublishStatus (their else branches), and GetInheritedAccessRulesForPage/ForPageDirectory (MapInheritedRules).",
    "Some query files are shared by more than one handler with the same statement: GetUserDetailsById is also used for GetUserSummaryByIdQueryHandler; GetPageVersionBlocksByPageVersionId is used by GetPageRegionDetailsByPageVersionIdQueryHandler and GetPageRenderDetailsByIdQueryHandler; GetPageDirectoryWithAccessRules, GetPageWithAccessRules and their ById variants serve several handlers with the source parameter names.",
    "Entity-level behaviour is not otherwise translated: the caller's mapper classes, caches, other query executors and commands are outside the data-access code and are not translated.",
    "The HQL text is written both in the C# const string and in the matching .hql file; the two are identical.",
    "Queries use HQL, so no native SQL file (SqlQuery role) is needed; no LINQ query is written.",
    "The input names the schema through DbConstants.CofoundrySchema; every table uses the placeholder {{schema}} as required."
  ]
}
```