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

    public int GetId() => PageId;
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

    public int GetId() => PageAccessRuleId;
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

    public int GetId() => PageDirectoryId;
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

    public int GetId() => PageDirectoryAccessRuleId;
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

FILE: Cofoundry.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Cofoundry.Domain.Data">
  <class name="EmailDomain" schema="{{schema}}" table="EmailDomain">
    <id name="EmailDomainId" column="EmailDomainId"><generator class="identity" /></id>
    <property name="Name" length="255" not-null="true" />
    <property name="NameHash" type="BinaryBlob" not-null="true" />
    <property name="CreateDate" type="UtcDateTime" not-null="true" />
    <set name="Users" inverse="true"><key column="EmailDomainId" /><one-to-many class="User" /></set>
  </class>

  <class name="ImageAsset" schema="{{schema}}" table="ImageAsset">
    <id name="ImageAssetId" column="ImageAssetId"><generator class="identity" /></id>
    <property name="FileName" length="130" not-null="true" />
    <property name="FileNameOnDisk" length="50" not-null="true" />
    <property name="FileExtension" length="30" not-null="true" />
    <property name="VerificationToken" type="AnsiStringFixedLength" length="6" not-null="true" />
    <property name="WidthInPixels" not-null="true" />
    <property name="HeightInPixels" not-null="true" />
    <property name="DefaultAnchorLocation" column="ImageCropAnchorLocationId" />
    <property name="Title" length="130" not-null="true" />
    <property name="FileSizeInBytes" not-null="true" />
    <property name="FileUpdateDate" type="UtcDateTime" not-null="true" />
    <property name="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" not-null="true" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" not-null="true" />
    <property name="UpdateDate" type="UtcDateTime" not-null="true" />
    <property name="UpdaterId" not-null="true" />
    <many-to-one name="Updater" column="UpdaterId" insert="false" update="false" not-null="true" />
    <set name="ImageAssetGroupItems" inverse="true"><key column="ImageAssetId" /><one-to-many class="ImageAssetGroupItem" /></set>
    <set name="ImageAssetTags" inverse="true"><key column="ImageAssetId" /><one-to-many class="ImageAssetTag" /></set>
  </class>

  <class name="ImageAssetGroup" schema="{{schema}}" table="ImageAssetGroup">
    <id name="ImageAssetGroupId" column="ImageAssetGroupId"><generator class="identity" /></id>
    <property name="GroupName" length="64" not-null="true" />
    <property name="ParentImageAssetGroupId" />
    <many-to-one name="ParentImageAssetGroup" column="ParentImageAssetGroupId" insert="false" update="false" />
    <property name="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" not-null="true" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" not-null="true" />
    <set name="ImageAssetGroupItems" inverse="true"><key column="ImageAssetGroupId" /><one-to-many class="ImageAssetGroupItem" /></set>
    <set name="ChildImageAssetGroups" inverse="true"><key column="ParentImageAssetGroupId" /><one-to-many class="ImageAssetGroup" /></set>
  </class>

  <class name="ImageAssetGroupItem" schema="{{schema}}" table="ImageAssetGroupItem">
    <composite-id mapped="true">
      <key-property name="ImageAssetId" column="ImageAssetId" />
      <key-property name="ImageAssetGroupId" column="ImageAssetGroupId" />
    </composite-id>
    <property name="Ordering" not-null="true" />
    <many-to-one name="ImageAsset" column="ImageAssetId" insert="false" update="false" not-null="true" />
    <many-to-one name="ImageAssetGroup" column="ImageAssetGroupId" insert="false" update="false" not-null="true" />
    <property name="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" not-null="true" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" not-null="true" />
  </class>

  <class name="ImageAssetTag" schema="{{schema}}" table="ImageAssetTag">
    <composite-id mapped="true">
      <key-property name="ImageAssetId" column="ImageAssetId" />
      <key-property name="TagId" column="TagId" />
    </composite-id>
    <many-to-one name="ImageAsset" column="ImageAssetId" insert="false" update="false" not-null="true" />
    <many-to-one name="Tag" column="TagId" insert="false" update="false" not-null="true" />
    <property name="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" not-null="true" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" not-null="true" />
  </class>

  <class name="Locale" schema="{{schema}}" table="Locale">
    <id name="LocaleId" column="LocaleId"><generator class="identity" /></id>
    <property name="ParentLocaleId" />
    <many-to-one name="ParentLocale" column="ParentLocaleId" insert="false" update="false" />
    <property name="IETFLanguageTag" length="16" not-null="true" />
    <property name="LocaleName" length="64" not-null="true" />
    <property name="IsActive" not-null="true" />
    <set name="ChildLocales" inverse="true"><key column="ParentLocaleId" /><one-to-many class="Locale" /></set>
  </class>

  <class name="Page" schema="{{schema}}" table="Page">
    <id name="PageId" column="PageId"><generator class="identity" /></id>
    <property name="PageDirectoryId" not-null="true" />
    <many-to-one name="PageDirectory" column="PageDirectoryId" insert="false" update="false" not-null="true" />
    <property name="LocaleId" />
    <many-to-one name="Locale" column="LocaleId" insert="false" update="false" />
    <property name="UrlPath" length="200" not-null="true" />
    <property name="PageTypeId" not-null="true" />
    <property name="CustomEntityDefinitionCode" type="AnsiString" length="6" />
    <property name="PublishStatusCode" type="AnsiString" length="1" not-null="true" />
    <property name="PublishDate" type="UtcDateTime" />
    <property name="LastPublishDate" type="UtcDateTime" />
    <property name="AccessRuleViolationActionId" not-null="true" />
    <property name="UserAreaCodeForSignInRedirect" type="AnsiStringFixedLength" length="3" />
    <many-to-one name="UserAreaForSignInRedirect" column="UserAreaCodeForSignInRedirect" insert="false" update="false" />
    <property name="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" not-null="true" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" not-null="true" />
    <set name="PageGroupItems" inverse="true"><key column="PageId" /><one-to-many class="PageGroupItem" /></set>
    <set name="PageTags" inverse="true"><key column="PageId" /><one-to-many class="PageTag" /></set>
    <set name="PageVersions" inverse="true"><key column="PageId" /><one-to-many class="PageVersion" /></set>
    <set name="PagePublishStatusQueries" inverse="true"><key column="PageId" /><one-to-many class="PagePublishStatusQuery" /></set>
    <set name="AccessRules" inverse="true"><key column="PageId" /><one-to-many class="PageAccessRule" /></set>
  </class>

  <class name="PageAccessRule" schema="{{schema}}" table="PageAccessRule">
    <id name="PageAccessRuleId" column="PageAccessRuleId"><generator class="identity" /></id>
    <property name="PageId" not-null="true" />
    <many-to-one name="Page" column="PageId" insert="false" update="false" not-null="true" />
    <property name="UserAreaCode" type="AnsiStringFixedLength" length="3" not-null="true" />
    <many-to-one name="UserArea" column="UserAreaCode" insert="false" update="false" not-null="true" />
    <property name="RoleId" />
    <many-to-one name="Role" column="RoleId" insert="false" update="false" />
    <property name="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" not-null="true" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" not-null="true" />
  </class>

  <class name="PageBlockType" schema="{{schema}}" table="PageBlockType">
    <id name="PageBlockTypeId" column="PageBlockTypeId"><generator class="identity" /></id>
    <property name="Name" length="50" not-null="true" />
    <property name="Description" type="StringClob" />
    <property name="FileName" length="50" not-null="true" />
    <property name="IsArchived" not-null="true" />
    <property name="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="UpdateDate" type="UtcDateTime" not-null="true" />
    <set name="PageBlockTemplates" inverse="true"><key column="PageBlockTypeId" /><one-to-many class="PageBlockTypeTemplate" /></set>
    <set name="PageVersionBlocks" inverse="true"><key column="PageBlockTypeId" /><one-to-many class="PageVersionBlock" /></set>
  </class>

  <class name="PageBlockTypeTemplate" schema="{{schema}}" table="PageBlockTypeTemplate">
    <id name="PageBlockTypeTemplateId" column="PageBlockTypeTemplateId"><generator class="identity" /></id>
    <property name="PageBlockTypeId" not-null="true" />
    <many-to-one name="PageBlockType" column="PageBlockTypeId" insert="false" update="false" not-null="true" />
    <property name="Name" length="50" not-null="true" />
    <property name="Description" type="StringClob" />
    <property name="FileName" length="50" not-null="true" />
    <property name="CreateDate" type="UtcDateTime" not-null="true" />
  </class>

  <class name="PageDirectory" schema="{{schema}}" table="PageDirectory">
    <id name="PageDirectoryId" column="PageDirectoryId"><generator class="identity" /></id>
    <property name="ParentPageDirectoryId" />
    <many-to-one name="ParentPageDirectory" column="ParentPageDirectoryId" insert="false" update="false" />
    <property name="Name" length="200" />
    <property name="UrlPath" length="200" not-null="true" />
    <property name="AccessRuleViolationActionId" not-null="true" />
    <property name="UserAreaCodeForSignInRedirect" type="AnsiStringFixedLength" length="3" />
    <many-to-one name="UserAreaForSignInRedirect" column="UserAreaCodeForSignInRedirect" insert="false" update="false" />
    <property name="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" not-null="true" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" not-null="true" />
    <set name="Pages" inverse="true"><key column="PageDirectoryId" /><one-to-many class="Page" /></set>
    <set name="ChildPageDirectories" inverse="true"><key column="ParentPageDirectoryId" /><one-to-many class="PageDirectory" /></set>
    <set name="PageDirectoryLocales" inverse="true"><key column="PageDirectoryId" /><one-to-many class="PageDirectoryLocale" /></set>
    <set name="AccessRules" inverse="true"><key column="PageDirectoryId" /><one-to-many class="PageDirectoryAccessRule" /></set>
    <set name="AncestorPageDirectories" inverse="true"><key column="DescendantPageDirectoryId" /><one-to-many class="PageDirectoryClosure" /></set>
    <set name="DescendantPageDirectories" inverse="true"><key column="AncestorPageDirectoryId" /><one-to-many class="PageDirectoryClosure" /></set>
    <one-to-one name="PageDirectoryPath" class="PageDirectoryPath" />
  </class>

  <class name="PageDirectoryAccessRule" schema="{{schema}}" table="PageDirectoryAccessRule">
    <id name="PageDirectoryAccessRuleId" column="PageDirectoryAccessRuleId"><generator class="identity" /></id>
    <property name="PageDirectoryId" not-null="true" />
    <many-to-one name="PageDirectory" column="PageDirectoryId" insert="false" update="false" not-null="true" />
    <property name="UserAreaCode" type="AnsiStringFixedLength" length="3" not-null="true" />
    <many-to-one name="UserArea" column="UserAreaCode" insert="false" update="false" not-null="true" />
    <property name="RoleId" />
    <many-to-one name="Role" column="RoleId" insert="false" update="false" />
    <property name="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" not-null="true" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" not-null="true" />
  </class>

  <class name="PageDirectoryClosure" schema="{{schema}}" table="PageDirectoryClosure">
    <composite-id mapped="true">
      <key-property name="AncestorPageDirectoryId" column="AncestorPageDirectoryId" />
      <key-property name="DescendantPageDirectoryId" column="DescendantPageDirectoryId" />
    </composite-id>
    <many-to-one name="AncestorPageDirectory" column="AncestorPageDirectoryId" insert="false" update="false" not-null="true" />
    <many-to-one name="DescendantPageDirectory" column="DescendantPageDirectoryId" insert="false" update="false" not-null="true" />
    <property name="Distance" not-null="true" />
  </class>

  <class name="PageDirectoryLocale" schema="{{schema}}" table="PageDirectoryLocale">
    <id name="PageDirectoryLocaleId" column="PageDirectoryLocaleId"><generator class="identity" /></id>
    <property name="PageDirectoryId" not-null="true" />
    <many-to-one name="PageDirectory" column="PageDirectoryId" insert="false" update="false" not-null="true" />
    <property name="LocaleId" not-null="true" />
    <many-to-one name="Locale" column="LocaleId" insert="false" update="false" not-null="true" />
    <property name="UrlPath" length="64" not-null="true" />
    <property name="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" not-null="true" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" not-null="true" />
  </class>

  <class name="PageDirectoryPath" schema="{{schema}}" table="PageDirectoryPath">
    <id name="PageDirectoryId" column="PageDirectoryId"><generator class="assigned" /></id>
    <one-to-one name="PageDirectory" class="PageDirectory" constrained="true" />
    <property name="Depth" not-null="true" />
    <property name="FullUrlPath" type="StringClob" not-null="true" />
  </class>

  <class name="PageGroup" schema="{{schema}}" table="PageGroup">
    <id name="PageGroupId" column="PageGroupId"><generator class="identity" /></id>
    <property name="GroupName" length="64" not-null="true" />
    <property name="ParentGroupId" column="ParentPageGroupId" />
    <many-to-one name="ParentPageGroup" column="ParentPageGroupId" insert="false" update="false" />
    <property name="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" not-null="true" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" not-null="true" />
    <set name="PageGroupItems" inverse="true"><key column="PageGroupId" /><one-to-many class="PageGroupItem" /></set>
    <set name="ChildPageGroups" inverse="true"><key column="ParentPageGroupId" /><one-to-many class="PageGroup" /></set>
  </class>

  <class name="PageGroupItem" schema="{{schema}}" table="PageGroupItem">
    <composite-id mapped="true">
      <key-property name="PageId" column="PageId" />
      <key-property name="PageGroupId" column="PageGroupId" />
    </composite-id>
    <property name="Ordering" not-null="true" />
    <many-to-one name="Page" column="PageId" insert="false" update="false" not-null="true" />
    <many-to-one name="PageGroup" column="PageGroupId" insert="false" update="false" not-null="true" />
    <property name="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" not-null="true" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" not-null="true" />
  </class>

  <class name="PagePublishStatusQuery" schema="{{schema}}" table="PagePublishStatusQuery">
    <composite-id mapped="true">
      <key-property name="PageId" column="PageId" />
      <key-property name="PublishStatusQueryId" column="PublishStatusQueryId" />
    </composite-id>
    <property name="PageVersionId" not-null="true" />
    <many-to-one name="Page" column="PageId" insert="false" update="false" not-null="true" />
    <many-to-one name="PageVersion" column="PageVersionId" insert="false" update="false" not-null="true" />
  </class>

  <class name="PageTag" schema="{{schema}}" table="PageTag">
    <composite-id mapped="true">
      <key-property name="PageId" column="PageId" />
      <key-property name="TagId" column="TagId" />
    </composite-id>
    <many-to-one name="Page" column="PageId" insert="false" update="false" not-null="true" />
    <many-to-one name="Tag" column="TagId" insert="false" update="false" not-null="true" />
    <property name="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" not-null="true" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" not-null="true" />
  </class>

  <class name="PageTemplate" schema="{{schema}}" table="PageTemplate">
    <id name="PageTemplateId" column="PageTemplateId"><generator class="identity" /></id>
    <property name="PageTypeId" not-null="true" />
    <property name="FileName" length="100" not-null="true" />
    <property name="FullPath" length="400" not-null="true" />
    <property name="Name" length="100" not-null="true" />
    <property name="Description" type="StringClob" />
    <property name="CustomEntityDefinitionCode" length="6" />
    <property name="CustomEntityModelType" length="400" />
    <property name="IsArchived" not-null="true" />
    <property name="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="UpdateDate" type="UtcDateTime" not-null="true" />
    <set name="PageTemplateRegions" inverse="true"><key column="PageTemplateId" /><one-to-many class="PageTemplateRegion" /></set>
    <set name="PageVersions" inverse="true"><key column="PageTemplateId" /><one-to-many class="PageVersion" /></set>
  </class>

  <class name="PageTemplateRegion" schema="{{schema}}" table="PageTemplateRegion">
    <id name="PageTemplateRegionId" column="PageTemplateRegionId"><generator class="identity" /></id>
    <property name="PageTemplateId" not-null="true" />
    <many-to-one name="PageTemplate" column="PageTemplateId" insert="false" update="false" not-null="true" />
    <property name="Name" length="50" not-null="true" />
    <property name="IsCustomEntityRegion" not-null="true" />
    <property name="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="UpdateDate" type="UtcDateTime" not-null="true" />
    <set name="PageVersionBlocks" inverse="true"><key column="PageTemplateRegionId" /><one-to-many class="PageVersionBlock" /></set>
  </class>

  <class name="PageVersion" schema="{{schema}}" table="PageVersion">
    <id name="PageVersionId" column="PageVersionId"><generator class="identity" /></id>
    <property name="PageId" not-null="true" />
    <many-to-one name="Page" column="PageId" insert="false" update="false" not-null="true" />
    <property name="PageTemplateId" not-null="true" />
    <many-to-one name="PageTemplate" column="PageTemplateId" insert="false" update="false" not-null="true" />
    <property name="DisplayVersion" not-null="true" />
    <property name="Title" length="300" not-null="true" />
    <property name="MetaDescription" length="300" not-null="true" />
    <property name="WorkFlowStatusId" not-null="true" />
    <property name="ExcludeFromSitemap" not-null="true" />
    <property name="OpenGraphTitle" length="300" />
    <property name="OpenGraphDescription" type="StringClob" />
    <property name="OpenGraphImageId" />
    <many-to-one name="OpenGraphImageAsset" column="OpenGraphImageId" insert="false" update="false" />
    <property name="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" not-null="true" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" not-null="true" />
    <set name="PagePublishStatusQueries" inverse="true"><key column="PageVersionId" /><one-to-many class="PagePublishStatusQuery" /></set>
    <set name="PageVersionBlocks" inverse="true"><key column="PageVersionId" /><one-to-many class="PageVersionBlock" /></set>
  </class>

  <class name="PageVersionBlock" schema="{{schema}}" table="PageVersionBlock">
    <id name="PageVersionBlockId" column="PageVersionBlockId"><generator class="identity" /></id>
    <property name="PageVersionId" not-null="true" />
    <many-to-one name="PageVersion" column="PageVersionId" insert="false" update="false" not-null="true" />
    <property name="PageTemplateRegionId" not-null="true" />
    <many-to-one name="PageTemplateRegion" column="PageTemplateRegionId" insert="false" update="false" not-null="true" />
    <property name="PageBlockTypeId" not-null="true" />
    <many-to-one name="PageBlockType" column="PageBlockTypeId" insert="false" update="false" not-null="true" />
    <property name="SerializedData" type="StringClob" not-null="true" />
    <property name="Ordering" not-null="true" />
    <property name="PageBlockTypeTemplateId" />
    <many-to-one name="PageBlockTypeTemplate" column="PageBlockTypeTemplateId" insert="false" update="false" />
    <property name="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" not-null="true" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" not-null="true" />
    <property name="UpdateDate" not-null="true" />
  </class>

  <class name="Permission" schema="{{schema}}" table="Permission">
    <id name="PermissionId" column="PermissionId"><generator class="identity" /></id>
    <property name="EntityDefinitionCode" type="AnsiStringFixedLength" length="6" />
    <property name="PermissionCode" type="AnsiStringFixedLength" length="6" not-null="true" />
    <set name="RolePermissions" inverse="true"><key column="PermissionId" /><one-to-many class="RolePermission" /></set>
  </class>

  <class name="Role" schema="{{schema}}" table="Role">
    <id name="RoleId" column="RoleId"><generator class="identity" /></id>
    <property name="Title" length="50" not-null="true" />
    <property name="RoleCode" type="AnsiStringFixedLength" length="3" />
    <property name="UserAreaCode" type="AnsiStringFixedLength" length="3" not-null="true" />
    <many-to-one name="UserArea" column="UserAreaCode" insert="false" update="false" not-null="true" />
    <set name="RolePermissions" inverse="true"><key column="RoleId" /><one-to-many class="RolePermission" /></set>
    <set name="PageAccessRules" inverse="true"><key column="RoleId" /><one-to-many class="PageAccessRule" /></set>
    <set name="PageDirectoryAccessRules" inverse="true"><key column="RoleId" /><one-to-many class="PageDirectoryAccessRule" /></set>
  </class>

  <class name="RolePermission" schema="{{schema}}" table="RolePermission">
    <composite-id mapped="true">
      <key-property name="RoleId" column="RoleId" />
      <key-property name="PermissionId" column="PermissionId" />
    </composite-id>
    <many-to-one name="Role" column="RoleId" insert="false" update="false" not-null="true" />
    <many-to-one name="Permission" column="PermissionId" insert="false" update="false" not-null="true" />
  </class>

  <class name="Tag" schema="{{schema}}" table="Tag">
    <id name="TagId" column="TagId"><generator class="identity" /></id>
    <property name="TagText" length="32" not-null="true" />
    <property name="CreateDate" type="UtcDateTime" not-null="true" />
  </class>

  <class name="User" schema="{{schema}}" table="`User`">
    <id name="UserId" column="UserId"><generator class="identity" /></id>
    <property name="FirstName" length="32" />
    <property name="LastName" length="32" />
    <property name="DisplayName" length="150" />
    <property name="Email" length="150" />
    <property name="UniqueEmail" length="150" />
    <property name="Username" length="150" not-null="true" />
    <property name="UniqueUsername" length="150" not-null="true" />
    <property name="EmailDomainId" />
    <many-to-one name="EmailDomain" column="EmailDomainId" insert="false" update="false" />
    <property name="Password" type="StringClob" />
    <property name="PasswordHashVersion" />
    <property name="SecurityStamp" type="StringClob" not-null="true" />
    <property name="DeletedDate" type="UtcDateTime" />
    <property name="DeactivatedDate" type="UtcDateTime" />
    <property name="LastPasswordChangeDate" type="UtcDateTime" not-null="true" />
    <property name="LastSignInDate" type="UtcDateTime" />
    <property name="PreviousSignInDate" type="UtcDateTime" />
    <property name="RequirePasswordChange" not-null="true" />
    <property name="RoleId" not-null="true" />
    <many-to-one name="Role" column="RoleId" insert="false" update="false" not-null="true" />
    <property name="UserAreaCode" type="AnsiStringFixedLength" length="3" not-null="true" />
    <many-to-one name="UserArea" column="UserAreaCode" insert="false" update="false" not-null="true" />
    <property name="IsSystemAccount" not-null="true" />
    <property name="AccountVerifiedDate" />
    <property name="CreateDate" type="UtcDateTime" not-null="true" />
    <property name="CreatorId" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="UserArea" schema="{{schema}}" table="UserArea">
    <id name="UserAreaCode" column="UserAreaCode" type="AnsiStringFixedLength" length="3"><generator class="assigned" /></id>
    <property name="Name" length="20" not-null="true" />
    <set name="Users" inverse="true"><key column="UserAreaCode" /><one-to-many class="User" /></set>
    <set name="PageAccessRules" inverse="true"><key column="UserAreaCode" /><one-to-many class="PageAccessRule" /></set>
    <set name="PageDirectoryAccessRules" inverse="true"><key column="UserAreaCode" /><one-to-many class="PageDirectoryAccessRule" /></set>
  </class>
</hibernate-mapping>
```

FILE: GetAllActiveLocales.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetAllActiveLocalesQueries
{
    public static IQueryable<Locale> GetAllActiveLocales(ISession session)
    {
        return session.Query<Locale>()
            .Where(l => l.IsActive)
            .OrderBy(l => l.LocaleName);
    }
}
```

FILE: GetAllPageBlockTypeSummaries.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageBlockTypeSummariesQueries
{
    private const string hql = "select distinct t from PageBlockType t left join fetch t.PageBlockTemplates where t.IsArchived = false order by t.Name";

    public static IQuery GetAllPageBlockTypeSummaries(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: GetAllPageBlockTypeSummaries.hql | HqlQuery
```
select distinct t from PageBlockType t left join fetch t.PageBlockTemplates where t.IsArchived = false order by t.Name
```

FILE: GetAllPageDirectoryRoutes.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageDirectoryRoutesQueries
{
    private const string hql = "select distinct d from PageDirectory d left join fetch d.AccessRules left join fetch d.PageDirectoryLocales";

    public static IQuery GetAllPageDirectoryRoutes(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: GetAllPageDirectoryRoutes.hql | HqlQuery
```
select distinct d from PageDirectory d left join fetch d.AccessRules left join fetch d.PageDirectoryLocales
```

FILE: GetAllPageGroupMicroSummaries.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupMicroSummariesQueries
{
    private const string hql = "select g.GroupName, g.PageGroupId, g.ParentGroupId from PageGroup g order by g.GroupName";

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

public static class GetAllPageGroupSummariesQueries
{
    private const string hql = "select g, c, (select count(i.PageId) from PageGroupItem i where i.PageGroupId = g.PageGroupId) from PageGroup g join g.Creator c order by g.GroupName";

    public static IQuery GetAllPageGroupSummaries(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: GetAllPageGroupSummaries.hql | HqlQuery
```
select g, c, (select count(i.PageId) from PageGroupItem i where i.PageGroupId = g.PageGroupId) from PageGroup g join g.Creator c order by g.GroupName
```

FILE: GetAllPageTemplateMicroSummaries.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetAllPageTemplateMicroSummariesQueries
{
    public static IQueryable<PageTemplate> GetAllPageTemplateMicroSummaries(ISession session)
    {
        return session.Query<PageTemplate>()
            .Where(p => !p.IsArchived)
            .OrderBy(l => l.FileName);
    }
}
```

FILE: GetPageWithAccessRulesByPageId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageWithAccessRulesByPageIdQueries
{
    private const string hql = "select distinct p from Page p left join fetch p.AccessRules where p.PageId = :pageId";

    public static IQuery GetPageWithAccessRulesByPageId(ISession session, int pageId)
    {
        return session.CreateQuery(hql)
            .SetParameter("pageId", pageId);
    }
}
```

FILE: GetPageWithAccessRulesByPageId.hql | HqlQuery
```
select distinct p from Page p left join fetch p.AccessRules where p.PageId = :pageId
```

FILE: GetInheritedPageDirectoryAccessRulesForPage.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetInheritedPageDirectoryAccessRulesForPageQueries
{
    private const string hql = "select distinct c from PageDirectoryClosure c join fetch c.AncestorPageDirectory a left join fetch a.AccessRules left join fetch a.PageDirectoryPath where c.DescendantPageDirectoryId = :pageDirectoryId and exists (select r.PageDirectoryAccessRuleId from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId) order by c.Distance desc";

    public static IQuery GetInheritedPageDirectoryAccessRulesForPage(ISession session, int pageDirectoryId)
    {
        return session.CreateQuery(hql)
            .SetParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: GetInheritedPageDirectoryAccessRulesForPage.hql | HqlQuery
```
select distinct c from PageDirectoryClosure c join fetch c.AncestorPageDirectory a left join fetch a.AccessRules left join fetch a.PageDirectoryPath where c.DescendantPageDirectoryId = :pageDirectoryId and exists (select r.PageDirectoryAccessRuleId from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId) order by c.Distance desc
```

FILE: GetInheritedPageDirectoryAccessRulesForPageDirectory.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetInheritedPageDirectoryAccessRulesForPageDirectoryQueries
{
    private const string hql = "select distinct c from PageDirectoryClosure c join fetch c.AncestorPageDirectory a left join fetch a.AccessRules left join fetch a.PageDirectoryPath where c.DescendantPageDirectoryId = :pageDirectoryId and c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId and exists (select r.PageDirectoryAccessRuleId from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId) order by c.Distance desc";

    public static IQuery GetInheritedPageDirectoryAccessRulesForPageDirectory(ISession session, int pageDirectoryId)
    {
        return session.CreateQuery(hql)
            .SetParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: GetInheritedPageDirectoryAccessRulesForPageDirectory.hql | HqlQuery
```
select distinct c from PageDirectoryClosure c join fetch c.AncestorPageDirectory a left join fetch a.AccessRules left join fetch a.PageDirectoryPath where c.DescendantPageDirectoryId = :pageDirectoryId and c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId and exists (select r.PageDirectoryAccessRuleId from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId) order by c.Distance desc
```

FILE: GetLatestPageVersionByPageId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetLatestPageVersionByPageIdQueries
{
    private const string hql = "select v from PageVersion v left join fetch v.Creator join fetch v.PageTemplate t join fetch v.Page p left join fetch p.Creator left join fetch v.OpenGraphImageAsset oi left join fetch oi.Creator where t.IsArchived = false and v.PageId = :pageId order by case when v.WorkFlowStatusId = :draftWorkFlowStatusId then 1 else 0 end desc, case when v.WorkFlowStatusId = :publishedWorkFlowStatusId then 1 else 0 end desc, v.CreateDate desc";

    public static IQuery GetLatestPageVersionByPageId(ISession session, int pageId, int draftWorkFlowStatusId, int publishedWorkFlowStatusId)
    {
        return session.CreateQuery(hql)
            .SetParameter("pageId", pageId)
            .SetParameter("draftWorkFlowStatusId", draftWorkFlowStatusId)
            .SetParameter("publishedWorkFlowStatusId", publishedWorkFlowStatusId);
    }
}
```

FILE: GetLatestPageVersionByPageId.hql | HqlQuery
```
select v from PageVersion v left join fetch v.Creator join fetch v.PageTemplate t join fetch v.Page p left join fetch p.Creator left join fetch v.OpenGraphImageAsset oi left join fetch oi.Creator where t.IsArchived = false and v.PageId = :pageId order by case when v.WorkFlowStatusId = :draftWorkFlowStatusId then 1 else 0 end desc, case when v.WorkFlowStatusId = :publishedWorkFlowStatusId then 1 else 0 end desc, v.CreateDate desc
```

FILE: GetPageDirectoryWithAccessRules.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryWithAccessRulesQueries
{
    private const string hql = "select distinct d from PageDirectory d left join fetch d.AccessRules where d.PageDirectoryId = :pageDirectoryId";

    public static IQuery GetPageDirectoryWithAccessRules(ISession session, int pageDirectoryId)
    {
        return session.CreateQuery(hql)
            .SetParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: GetPageDirectoryWithAccessRules.hql | HqlQuery
```
select distinct d from PageDirectory d left join fetch d.AccessRules where d.PageDirectoryId = :pageDirectoryId
```

FILE: GetPageDirectoryNamesByIdRange.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryNamesByIdRangeQueries
{
    private const string hql = "select d.PageDirectoryId, coalesce(d.Name, d.UrlPath) from PageDirectory d where d.PageDirectoryId in (:pageDirectoryIds)";

    public static IQuery GetPageDirectoryNamesByIdRange(ISession session, IEnumerable<int> pageDirectoryIds)
    {
        return session.CreateQuery(hql)
            .SetParameterList("pageDirectoryIds", pageDirectoryIds);
    }
}
```

FILE: GetPageDirectoryNamesByIdRange.hql | HqlQuery
```
select d.PageDirectoryId, coalesce(d.Name, d.UrlPath) from PageDirectory d where d.PageDirectoryId in (:pageDirectoryIds)
```

FILE: GetPageDirectoryTree.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryTreeQueries
{
    private const string hql = "select d, c, (select count(p.PageId) from Page p where p.PageDirectoryId = d.PageDirectoryId) from PageDirectory d join d.Creator c";

    public static IQuery GetPageDirectoryTree(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: GetPageDirectoryTree.hql | HqlQuery
```
select d, c, (select count(p.PageId) from Page p where p.PageDirectoryId = d.PageDirectoryId) from PageDirectory d join d.Creator c
```

FILE: GetPageRegionsByPageVersionId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRegionsByPageVersionIdQueries
{
    private const string hql = "select r.PageTemplateRegionId, r.Name from PageVersion v join v.PageTemplate t join t.PageTemplateRegions r where v.PageVersionId = :pageVersionId and t.IsArchived = false and r.IsCustomEntityRegion = false order by r.UpdateDate";

    public static IQuery GetPageRegionsByPageVersionId(ISession session, int pageVersionId)
    {
        return session.CreateQuery(hql)
            .SetParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: GetPageRegionsByPageVersionId.hql | HqlQuery
```
select r.PageTemplateRegionId, r.Name from PageVersion v join v.PageTemplate t join t.PageTemplateRegions r where v.PageVersionId = :pageVersionId and t.IsArchived = false and r.IsCustomEntityRegion = false order by r.UpdateDate
```

FILE: GetPageVersionBlocksByPageVersionIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlocksByPageVersionIdsQueries
{
    private const string hql = "select b from PageVersionBlock b join b.PageBlockType t where t.IsArchived = false and b.PageVersionId in (:pageVersionIds)";

    public static IQuery GetPageVersionBlocksByPageVersionIds(ISession session, IEnumerable<int> pageVersionIds)
    {
        return session.CreateQuery(hql)
            .SetParameterList("pageVersionIds", pageVersionIds);
    }
}
```

FILE: GetPageVersionBlocksByPageVersionIds.hql | HqlQuery
```
select b from PageVersionBlock b join b.PageBlockType t where t.IsArchived = false and b.PageVersionId in (:pageVersionIds)
```

FILE: GetPageVersionByPublishStatus.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionByPublishStatusQueries
{
    private const string hql = "select distinct v from PagePublishStatusQuery q join q.PageVersion v join fetch v.Page join fetch v.PageTemplate t left join fetch t.PageTemplateRegions left join fetch v.OpenGraphImageAsset where q.PageId = :pageId and q.PublishStatusQueryId = :publishStatusQueryId and t.IsArchived = false";

    public static IQuery GetPageVersionByPublishStatus(ISession session, int pageId, short publishStatusQueryId)
    {
        return session.CreateQuery(hql)
            .SetParameter("pageId", pageId)
            .SetParameter("publishStatusQueryId", publishStatusQueryId);
    }
}
```

FILE: GetPageVersionByPublishStatus.hql | HqlQuery
```
select distinct v from PagePublishStatusQuery q join q.PageVersion v join fetch v.Page join fetch v.PageTemplate t left join fetch t.PageTemplateRegions left join fetch v.OpenGraphImageAsset where q.PageId = :pageId and q.PublishStatusQueryId = :publishStatusQueryId and t.IsArchived = false
```

FILE: GetPageVersionBySpecificVersion.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBySpecificVersionQueries
{
    private const string hql = "select distinct v from PageVersion v join fetch v.Page join fetch v.PageTemplate t left join fetch t.PageTemplateRegions left join fetch v.OpenGraphImageAsset where t.IsArchived = false and v.PageId = :pageId and v.PageVersionId = :pageVersionId";

    public static IQuery GetPageVersionBySpecificVersion(ISession session, int pageId, int pageVersionId)
    {
        return session.CreateQuery(hql)
            .SetParameter("pageId", pageId)
            .SetParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: GetPageVersionBySpecificVersion.hql | HqlQuery
```
select distinct v from PageVersion v join fetch v.Page join fetch v.PageTemplate t left join fetch t.PageTemplateRegions left join fetch v.OpenGraphImageAsset where t.IsArchived = false and v.PageId = :pageId and v.PageVersionId = :pageVersionId
```

FILE: GetPageVersionsByPublishStatusForPages.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionsByPublishStatusForPagesQueries
{
    private const string hql = "select distinct v from PagePublishStatusQuery q join q.PageVersion v join fetch v.Page join fetch v.PageTemplate t left join fetch t.PageTemplateRegions left join fetch v.OpenGraphImageAsset where q.PublishStatusQueryId = :publishStatusQueryId and q.PageId in (:pageIds) and t.IsArchived = false";

    public static IQuery GetPageVersionsByPublishStatusForPages(ISession session, IEnumerable<int> pageIds, short publishStatusQueryId)
    {
        return session.CreateQuery(hql)
            .SetParameterList("pageIds", pageIds)
            .SetParameter("publishStatusQueryId", publishStatusQueryId);
    }
}
```

FILE: GetPageVersionsByPublishStatusForPages.hql | HqlQuery
```
select distinct v from PagePublishStatusQuery q join q.PageVersion v join fetch v.Page join fetch v.PageTemplate t left join fetch t.PageTemplateRegions left join fetch v.OpenGraphImageAsset where q.PublishStatusQueryId = :publishStatusQueryId and q.PageId in (:pageIds) and t.IsArchived = false
```

FILE: GetPageRouteLookupPages.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupPagesQueries
{
    private const string hql = "select distinct p from Page p left join fetch p.AccessRules";

    public static IQuery GetPageRouteLookupPages(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: GetPageRouteLookupPages.hql | HqlQuery
```
select distinct p from Page p left join fetch p.AccessRules
```

FILE: GetPageRouteLookupPageVersions.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupPageVersionsQueries
{
    private const string hql = "select v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId from PageVersion v where v.PageTemplate.IsArchived = false";

    public static IQuery GetPageRouteLookupPageVersions(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: GetPageRouteLookupPageVersions.hql | HqlQuery
```
select v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId from PageVersion v where v.PageTemplate.IsArchived = false
```

FILE: GetPageRouteLookupPageTemplates.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupPageTemplatesQueries
{
    private const string hql = "select t.PageTemplateId, (select count(r.PageTemplateRegionId) from PageTemplateRegion r where r.PageTemplateId = t.PageTemplateId and r.IsCustomEntityRegion = false), (select count(r.PageTemplateRegionId) from PageTemplateRegion r where r.PageTemplateId = t.PageTemplateId and r.IsCustomEntityRegion = true) from PageTemplate t where t.IsArchived = false";

    public static IQuery GetPageRouteLookupPageTemplates(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: GetPageRouteLookupPageTemplates.hql | HqlQuery
```
select t.PageTemplateId, (select count(r.PageTemplateRegionId) from PageTemplateRegion r where r.PageTemplateId = t.PageTemplateId and r.IsCustomEntityRegion = false), (select count(r.PageTemplateRegionId) from PageTemplateRegion r where r.PageTemplateId = t.PageTemplateId and r.IsCustomEntityRegion = true) from PageTemplate t where t.IsArchived = false
```

FILE: GetPageRouteLookupAccessRules.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupAccessRulesQueries
{
    public static IQueryable<PageAccessRule> GetPageRouteLookupAccessRules(ISession session)
    {
        return session.Query<PageAccessRule>()
            .OrderBy(r => r.UserAreaCode)
            .ThenBy(r => r.RoleId);
    }
}
```

FILE: GetPageSummariesByIdRange.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageSummariesByIdRangeQueries
{
    private const string hql = "select p from PagePublishStatusQuery q join q.Page p join fetch p.Creator where q.PublishStatusQueryId = :publishStatusQueryId and q.PageVersion.PageTemplate.IsArchived = false and q.PageId in (:pageIds)";

    public static IQuery GetPageSummariesByIdRange(ISession session, IEnumerable<int> pageIds, short publishStatusQueryId)
    {
        return session.CreateQuery(hql)
            .SetParameterList("pageIds", pageIds)
            .SetParameter("publishStatusQueryId", publishStatusQueryId);
    }
}
```

FILE: GetPageSummariesByIdRange.hql | HqlQuery
```
select p from PagePublishStatusQuery q join q.Page p join fetch p.Creator where q.PublishStatusQueryId = :publishStatusQueryId and q.PageVersion.PageTemplate.IsArchived = false and q.PageId in (:pageIds)
```

FILE: GetPageTemplateDetailsById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplateDetailsByIdQueries
{
    private const string hql = "select distinct t from PageTemplate t left join fetch t.PageTemplateRegions where t.PageTemplateId = :pageTemplateId";

    public static IQuery GetPageTemplateDetailsById(ISession session, int pageTemplateId)
    {
        return session.CreateQuery(hql)
            .SetParameter("pageTemplateId", pageTemplateId);
    }
}
```

FILE: GetPageTemplateDetailsById.hql | HqlQuery
```
select distinct t from PageTemplate t left join fetch t.PageTemplateRegions where t.PageTemplateId = :pageTemplateId
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRange.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockEntityMicroSummariesByIdRangeQueries
{
    private const string hql = "select b.PageVersionBlockId, v.PageId, v.Title, (select count(q.PageVersionId) from PagePublishStatusQuery q where q.PageVersionId = v.PageVersionId) from PageVersionBlock b join b.PageVersion v join b.PageBlockType t where t.IsArchived = false and b.PageVersionBlockId in (:pageVersionBlockIds)";

    public static IQuery GetPageVersionBlockEntityMicroSummariesByIdRange(ISession session, IEnumerable<int> pageVersionBlockIds)
    {
        return session.CreateQuery(hql)
            .SetParameterList("pageVersionBlockIds", pageVersionBlockIds);
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRange.hql | HqlQuery
```
select b.PageVersionBlockId, v.PageId, v.Title, (select count(q.PageVersionId) from PagePublishStatusQuery q where q.PageVersionId = v.PageVersionId) from PageVersionBlock b join b.PageVersion v join b.PageBlockType t where t.IsArchived = false and b.PageVersionBlockId in (:pageVersionBlockIds)
```

FILE: GetPageVersionBlockRenderDetailsById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdQueries
{
    private const string hql = "select b, t.FileName from PageVersionBlock b join b.PageBlockType t where t.IsArchived = false and b.PageVersionBlockId = :pageVersionBlockId";

    public static IQuery GetPageVersionBlockRenderDetailsById(ISession session, int pageVersionBlockId)
    {
        return session.CreateQuery(hql)
            .SetParameter("pageVersionBlockId", pageVersionBlockId);
    }
}
```

FILE: GetPageVersionBlockRenderDetailsById.hql | HqlQuery
```
select b, t.FileName from PageVersionBlock b join b.PageBlockType t where t.IsArchived = false and b.PageVersionBlockId = :pageVersionBlockId
```

FILE: GetOrderedPageVersionBlockIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetOrderedPageVersionBlockIdsQueries
{
    private const string hql = "select b.PageVersionBlockId from PageVersionBlock b join b.PageBlockType t where t.IsArchived = false and b.PageVersionId = :pageVersionId and b.PageTemplateRegionId = :pageTemplateRegionId order by b.Ordering";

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
select b.PageVersionBlockId from PageVersionBlock b join b.PageBlockType t where t.IsArchived = false and b.PageVersionId = :pageVersionId and b.PageTemplateRegionId = :pageTemplateRegionId order by b.Ordering
```

FILE: GetPageVersionEntityMicroSummariesByIdRange.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionEntityMicroSummariesByIdRangeQueries
{
    private const string hql = "select v.PageVersionId, v.PageId, v.Title, (select count(q.PageVersionId) from PagePublishStatusQuery q where q.PageVersionId = v.PageVersionId) from PageVersion v where v.PageVersionId in (:pageVersionIds)";

    public static IQuery GetPageVersionEntityMicroSummariesByIdRange(ISession session, IEnumerable<int> pageVersionIds)
    {
        return session.CreateQuery(hql)
            .SetParameterList("pageVersionIds", pageVersionIds);
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRange.hql | HqlQuery
```
select v.PageVersionId, v.PageId, v.Title, (select count(q.PageVersionId) from PagePublishStatusQuery q where q.PageVersionId = v.PageVersionId) from PageVersion v where v.PageVersionId in (:pageVersionIds)
```

FILE: GetPageVersionSummariesByPageId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionSummariesByPageIdQueries
{
    private const string hql = "select v from PageVersion v left join fetch v.Creator join fetch v.PageTemplate t left join fetch v.OpenGraphImageAsset where t.IsArchived = false and v.PageId = :pageId order by case when v.WorkFlowStatusId = :draftWorkFlowStatusId then 1 else 0 end desc, v.CreateDate desc";

    public static IQuery GetPageVersionSummariesByPageId(ISession session, int pageId, int draftWorkFlowStatusId, int pageNumber, int pageSize)
    {
        return session.CreateQuery(hql)
            .SetParameter("pageId", pageId)
            .SetParameter("draftWorkFlowStatusId", draftWorkFlowStatusId)
            .SetFirstResult((pageNumber - 1) * pageSize)
            .SetMaxResults(pageSize);
    }
}
```

FILE: GetPageVersionSummariesByPageId.hql | HqlQuery
```
select v from PageVersion v left join fetch v.Creator join fetch v.PageTemplate t left join fetch v.OpenGraphImageAsset where t.IsArchived = false and v.PageId = :pageId order by case when v.WorkFlowStatusId = :draftWorkFlowStatusId then 1 else 0 end desc, v.CreateDate desc
```

FILE: GetRoleIdsByRoleCode.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetRoleIdsByRoleCodeQueries
{
    private const string hql = "select r.RoleCode, r.RoleId from Role r where r.RoleCode is not null";

    public static IQuery GetRoleIdsByRoleCode(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: GetRoleIdsByRoleCode.hql | HqlQuery
```
select r.RoleCode, r.RoleId from Role r where r.RoleCode is not null
```

FILE: GetUpdateCurrentUserCommandById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUpdateCurrentUserCommandByIdQueries
{
    private const string hql = "select u.Email, u.FirstName, u.LastName from User u where u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null and u.UserId = :userId";

    public static IQuery GetUpdateCurrentUserCommandById(ISession session, int userId)
    {
        return session.CreateQuery(hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: GetUpdateCurrentUserCommandById.hql | HqlQuery
```
select u.Email, u.FirstName, u.LastName from User u where u