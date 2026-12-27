FILE: EmailDomain.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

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
using System;
using System.Collections.Generic;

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
using System;
using System.Collections.Generic;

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
using System;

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
            && other.ImageAssetId == ImageAssetId
            && other.ImageAssetGroupId == ImageAssetGroupId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(ImageAssetId, ImageAssetGroupId);
    }
}
```

FILE: ImageAssetTag.cs | CSharpEntity
```csharp
using System;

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
            && other.ImageAssetId == ImageAssetId
            && other.TagId == TagId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(ImageAssetId, TagId);
    }
}
```

FILE: Locale.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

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
using System;
using System.Collections.Generic;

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

    public virtual int GetId()
    {
        return PageId;
    }
}
```

FILE: PageAccessRule.cs | CSharpEntity
```csharp
using System;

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

FILE: PageBlockType.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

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
using System;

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
using System;
using System.Collections.Generic;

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

    public virtual int GetId()
    {
        return PageDirectoryId;
    }
}
```

FILE: PageDirectoryAccessRule.cs | CSharpEntity
```csharp
using System;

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

FILE: PageDirectoryClosure.cs | CSharpEntity
```csharp
using System;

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
            && other.AncestorPageDirectoryId == AncestorPageDirectoryId
            && other.DescendantPageDirectoryId == DescendantPageDirectoryId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(AncestorPageDirectoryId, DescendantPageDirectoryId);
    }
}
```

FILE: PageDirectoryLocale.cs | CSharpEntity
```csharp
using System;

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
using System;
using System.Collections.Generic;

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
using System;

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
            && other.PageId == PageId
            && other.PageGroupId == PageGroupId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(PageId, PageGroupId);
    }
}
```

FILE: PagePublishStatusQuery.cs | CSharpEntity
```csharp
using System;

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
            && other.PageId == PageId
            && other.PublishStatusQueryId == PublishStatusQueryId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(PageId, PublishStatusQueryId);
    }
}
```

FILE: PageTag.cs | CSharpEntity
```csharp
using System;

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
            && other.PageId == PageId
            && other.TagId == TagId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(PageId, TagId);
    }
}
```

FILE: PageTemplate.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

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

    public virtual bool IsCustomEntityTemplate()
    {
        return !string.IsNullOrWhiteSpace(CustomEntityDefinitionCode);
    }
}
```

FILE: PageTemplateRegion.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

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
using System;
using System.Collections.Generic;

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
using System;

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

FILE: Permission.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

namespace Cofoundry.Domain.Data;

public class Permission
{
    public virtual int PermissionId { get; set; }

    public virtual string? EntityDefinitionCode { get; set; }

    public virtual string PermissionCode { get; set; } = string.Empty;

    public virtual ICollection<RolePermission> RolePermissions { get; set; } = new HashSet<RolePermission>();

    public virtual string? GetUniqueCode()
    {
        var code = EntityDefinitionCode + PermissionCode;

        return code.ToUpperInvariant();
    }

    public virtual string GetRequiredUniqueCode()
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
using System;
using System.Collections.Generic;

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
using System;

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
            && other.RoleId == RoleId
            && other.PermissionId == PermissionId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(RoleId, PermissionId);
    }
}
```

FILE: Tag.cs | CSharpEntity
```csharp
using System;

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
using System;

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
using System;
using System.Collections.Generic;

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

FILE: CofoundryDbContext.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Cofoundry.Domain.Data">

  <class name="EmailDomain" table="`EmailDomain`" schema="{{schema}}">
    <id name="EmailDomainId" column="EmailDomainId"><generator class="identity"/></id>
    <property name="Name" column="Name" length="255" not-null="true"/>
    <property name="NameHash" column="NameHash" not-null="true"/>
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true"/>
    <set name="Users" inverse="true"><key column="EmailDomainId"/><one-to-many class="User"/></set>
  </class>

  <class name="ImageAsset" table="`ImageAsset`" schema="{{schema}}">
    <id name="ImageAssetId" column="ImageAssetId"><generator class="identity"/></id>
    <property name="FileName" column="FileName" length="130" not-null="true"/>
    <property name="FileNameOnDisk" column="FileNameOnDisk" length="50" not-null="true"/>
    <property name="FileExtension" column="FileExtension" length="30" not-null="true"/>
    <property name="VerificationToken" column="VerificationToken" type="AnsiString" length="6" not-null="true"/>
    <property name="WidthInPixels" column="WidthInPixels" not-null="true"/>
    <property name="HeightInPixels" column="HeightInPixels" not-null="true"/>
    <property name="DefaultAnchorLocation" column="ImageCropAnchorLocationId"/>
    <property name="Title" column="Title" length="130" not-null="true"/>
    <property name="FileSizeInBytes" column="FileSizeInBytes" not-null="true"/>
    <property name="FileUpdateDate" column="FileUpdateDate" type="UtcDateTime" not-null="true"/>
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true"/>
    <property name="CreatorId" column="CreatorId" not-null="true"/>
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false"/>
    <property name="UpdateDate" column="UpdateDate" type="UtcDateTime" not-null="true"/>
    <property name="UpdaterId" column="UpdaterId" not-null="true"/>
    <many-to-one name="Updater" class="User" column="UpdaterId" insert="false" update="false"/>
    <set name="ImageAssetGroupItems" inverse="true"><key column="ImageAssetId"/><one-to-many class="ImageAssetGroupItem"/></set>
    <set name="ImageAssetTags" inverse="true"><key column="ImageAssetId"/><one-to-many class="ImageAssetTag"/></set>
  </class>

  <class name="ImageAssetGroup" table="`ImageAssetGroup`" schema="{{schema}}">
    <id name="ImageAssetGroupId" column="ImageAssetGroupId"><generator class="identity"/></id>
    <property name="GroupName" column="GroupName" length="64" not-null="true"/>
    <property name="ParentImageAssetGroupId" column="ParentImageAssetGroupId"/>
    <many-to-one name="ParentImageAssetGroup" class="ImageAssetGroup" column="ParentImageAssetGroupId" insert="false" update="false"/>
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true"/>
    <property name="CreatorId" column="CreatorId" not-null="true"/>
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false"/>
    <set name="ImageAssetGroupItems" inverse="true"><key column="ImageAssetGroupId"/><one-to-many class="ImageAssetGroupItem"/></set>
    <set name="ChildImageAssetGroups" inverse="true"><key column="ParentImageAssetGroupId"/><one-to-many class="ImageAssetGroup"/></set>
  </class>

  <class name="ImageAssetGroupItem" table="`ImageAssetGroupItem`" schema="{{schema}}">
    <composite-id>
      <key-property name="ImageAssetId" column="ImageAssetId"/>
      <key-property name="ImageAssetGroupId" column="ImageAssetGroupId"/>
    </composite-id>
    <many-to-one name="ImageAsset" class="ImageAsset" column="ImageAssetId" insert="false" update="false"/>
    <many-to-one name="ImageAssetGroup" class="ImageAssetGroup" column="ImageAssetGroupId" insert="false" update="false"/>
    <property name="Ordering" column="Ordering" not-null="true"/>
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true"/>
    <property name="CreatorId" column="CreatorId" not-null="true"/>
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false"/>
  </class>

  <class name="ImageAssetTag" table="`ImageAssetTag`" schema="{{schema}}">
    <composite-id>
      <key-property name="ImageAssetId" column="ImageAssetId"/>
      <key-property name="TagId" column="TagId"/>
    </composite-id>
    <many-to-one name="ImageAsset" class="ImageAsset" column="ImageAssetId" insert="false" update="false"/>
    <many-to-one name="Tag" class="Tag" column="TagId" insert="false" update="false"/>
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true"/>
    <property name="CreatorId" column="CreatorId" not-null="true"/>
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false"/>
  </class>

  <class name="Locale" table="`Locale`" schema="{{schema}}">
    <id name="LocaleId" column="LocaleId"><generator class="identity"/></id>
    <property name="ParentLocaleId" column="ParentLocaleId"/>
    <many-to-one name="ParentLocale" class="Locale" column="ParentLocaleId" insert="false" update="false"/>
    <property name="IETFLanguageTag" column="IETFLanguageTag" length="16" not-null="true"/>
    <property name="LocaleName" column="LocaleName" length="64" not-null="true"/>
    <property name="IsActive" column="IsActive" not-null="true"/>
    <set name="ChildLocales" inverse="true"><key column="ParentLocaleId"/><one-to-many class="Locale"/></set>
  </class>

  <class name="Page" table="`Page`" schema="{{schema}}">
    <id name="PageId" column="PageId"><generator class="identity"/></id>
    <property name="PageDirectoryId" column="PageDirectoryId" not-null="true"/>
    <many-to-one name="PageDirectory" class="PageDirectory" column="PageDirectoryId" insert="false" update="false"/>
    <property name="LocaleId" column="LocaleId"/>
    <many-to-one name="Locale" class="Locale" column="LocaleId" insert="false" update="false"/>
    <property name="UrlPath" column="UrlPath" length="200" not-null="true"/>
    <property name="PageTypeId" column="PageTypeId" not-null="true"/>
    <property name="CustomEntityDefinitionCode" column="CustomEntityDefinitionCode" type="AnsiString" length="6"/>
    <property name="PublishStatusCode" column="PublishStatusCode" type="AnsiString" length="1" not-null="true"/>
    <property name="PublishDate" column="PublishDate" type="UtcDateTime"/>
    <property name="LastPublishDate" column="LastPublishDate" type="UtcDateTime"/>
    <property name="AccessRuleViolationActionId" column="AccessRuleViolationActionId" not-null="true"/>
    <property name="UserAreaCodeForSignInRedirect" column="UserAreaCodeForSignInRedirect" type="AnsiString" length="3"/>
    <many-to-one name="UserAreaForSignInRedirect" class="UserArea" column="UserAreaCodeForSignInRedirect" insert="false" update="false"/>
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true"/>
    <property name="CreatorId" column="CreatorId" not-null="true"/>
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false"/>
    <set name="PageGroupItems" inverse="true"><key column="PageId"/><one-to-many class="PageGroupItem"/></set>
    <set name="PageTags" inverse="true"><key column="PageId"/><one-to-many class="PageTag"/></set>
    <set name="PageVersions" inverse="true"><key column="PageId"/><one-to-many class="PageVersion"/></set>
    <set name="PagePublishStatusQueries" inverse="true"><key column="PageId"/><one-to-many class="PagePublishStatusQuery"/></set>
    <set name="AccessRules" inverse="true"><key column="PageId"/><one-to-many class="PageAccessRule"/></set>
  </class>

  <class name="PageAccessRule" table="`PageAccessRule`" schema="{{schema}}">
    <id name="PageAccessRuleId" column="PageAccessRuleId"><generator class="identity"/></id>
    <property name="PageId" column="PageId" not-null="true"/>
    <many-to-one name="Page" class="Page" column="PageId" insert="false" update="false"/>
    <property name="UserAreaCode" column="UserAreaCode" type="AnsiString" length="3" not-null="true"/>
    <many-to-one name="UserArea" class="UserArea" column="UserAreaCode" insert="false" update="false"/>
    <property name="RoleId" column="RoleId"/>
    <many-to-one name="Role" class="Role" column="RoleId" insert="false" update="false"/>
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true"/>
    <property name="CreatorId" column="CreatorId" not-null="true"/>
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false"/>
  </class>

  <class name="PageBlockType" table="`PageBlockType`" schema="{{schema}}">
    <id name="PageBlockTypeId" column="PageBlockTypeId"><generator class="identity"/></id>
    <property name="Name" column="Name" length="50" not-null="true"/>
    <property name="Description" column="Description"/>
    <property name="FileName" column="FileName" length="50" not-null="true"/>
    <property name="IsArchived" column="IsArchived" not-null="true"/>
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true"/>
    <property name="UpdateDate" column="UpdateDate" type="UtcDateTime" not-null="true"/>
    <set name="PageBlockTemplates" inverse="true"><key column="PageBlockTypeId"/><one-to-many class="PageBlockTypeTemplate"/></set>
    <set name="PageVersionBlocks" inverse="true"><key column="PageBlockTypeId"/><one-to-many class="PageVersionBlock"/></set>
  </class>

  <class name="PageBlockTypeTemplate" table="`PageBlockTypeTemplate`" schema="{{schema}}">
    <id name="PageBlockTypeTemplateId" column="PageBlockTypeTemplateId"><generator class="identity"/></id>
    <property name="PageBlockTypeId" column="PageBlockTypeId" not-null="true"/>
    <many-to-one name="PageBlockType" class="PageBlockType" column="PageBlockTypeId" insert="false" update="false"/>
    <property name="Name" column="Name" length="50" not-null="true"/>
    <property name="Description" column="Description"/>
    <property name="FileName" column="FileName" length="50" not-null="true"/>
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true"/>
  </class>

  <class name="PageDirectory" table="`PageDirectory`" schema="{{schema}}">
    <id name="PageDirectoryId" column="PageDirectoryId"><generator class="identity"/></id>
    <property name="ParentPageDirectoryId" column="ParentPageDirectoryId"/>
    <many-to-one name="ParentPageDirectory" class="PageDirectory" column="ParentPageDirectoryId" insert="false" update="false"/>
    <property name="Name" column="Name" length="200"/>
    <property name="UrlPath" column="UrlPath" length="200" not-null="true"/>
    <property name="AccessRuleViolationActionId" column="AccessRuleViolationActionId" not-null="true"/>
    <property name="UserAreaCodeForSignInRedirect" column="UserAreaCodeForSignInRedirect" type="AnsiString" length="3"/>
    <many-to-one name="UserAreaForSignInRedirect" class="UserArea" column="UserAreaCodeForSignInRedirect" insert="false" update="false"/>
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true"/>
    <property name="CreatorId" column="CreatorId" not-null="true"/>
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false"/>
    <many-to-one name="PageDirectoryPath" class="PageDirectoryPath" column="PageDirectoryId" insert="false" update="false"/>
    <set name="Pages" inverse="true"><key column="PageDirectoryId"/><one-to-many class="Page"/></set>
    <set name="ChildPageDirectories" inverse="true"><key column="ParentPageDirectoryId"/><one-to-many class="PageDirectory"/></set>
    <set name="PageDirectoryLocales" inverse="true"><key column="PageDirectoryId"/><one-to-many class="PageDirectoryLocale"/></set>
    <set name="AccessRules" inverse="true"><key column="PageDirectoryId"/><one-to-many class="PageDirectoryAccessRule"/></set>
    <set name="AncestorPageDirectories" inverse="true"><key column="DescendantPageDirectoryId"/><one-to-many class="PageDirectoryClosure"/></set>
    <set name="DescendantPageDirectories" inverse="true"><key column="AncestorPageDirectoryId"/><one-to-many class="PageDirectoryClosure"/></set>
  </class>

  <class name="PageDirectoryAccessRule" table="`PageDirectoryAccessRule`" schema="{{schema}}">
    <id name="PageDirectoryAccessRuleId" column="PageDirectoryAccessRuleId"><generator class="identity"/></id>
    <property name="PageDirectoryId" column="PageDirectoryId" not-null="true"/>
    <many-to-one name="PageDirectory" class="PageDirectory" column="PageDirectoryId" insert="false" update="false"/>
    <property name="UserAreaCode" column="UserAreaCode" type="AnsiString" length="3" not-null="true"/>
    <many-to-one name="UserArea" class="UserArea" column="UserAreaCode" insert="false" update="false"/>
    <property name="RoleId" column="RoleId"/>
    <many-to-one name="Role" class="Role" column="RoleId" insert="false" update="false"/>
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true"/>
    <property name="CreatorId" column="CreatorId" not-null="true"/>
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false"/>
  </class>

  <class name="PageDirectoryClosure" table="`PageDirectoryClosure`" schema="{{schema}}">
    <composite-id>
      <key-property name="AncestorPageDirectoryId" column="AncestorPageDirectoryId"/>
      <key-property name="DescendantPageDirectoryId" column="DescendantPageDirectoryId"/>
    </composite-id>
    <many-to-one name="AncestorPageDirectory" class="PageDirectory" column="AncestorPageDirectoryId" insert="false" update="false"/>
    <many-to-one name="DescendantPageDirectory" class="PageDirectory" column="DescendantPageDirectoryId" insert="false" update="false"/>
    <property name="Distance" column="Distance" not-null="true"/>
  </class>

  <class name="PageDirectoryLocale" table="`PageDirectoryLocale`" schema="{{schema}}">
    <id name="PageDirectoryLocaleId" column="PageDirectoryLocaleId"><generator class="identity"/></id>
    <property name="PageDirectoryId" column="PageDirectoryId" not-null="true"/>
    <many-to-one name="PageDirectory" class="PageDirectory" column="PageDirectoryId" insert="false" update="false"/>
    <property name="LocaleId" column="LocaleId" not-null="true"/>
    <many-to-one name="Locale" class="Locale" column="LocaleId" insert="false" update="false"/>
    <property name="UrlPath" column="UrlPath" length="64" not-null="true"/>
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true"/>
    <property name="CreatorId" column="CreatorId" not-null="true"/>
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false"/>
  </class>

  <class name="PageDirectoryPath" table="`PageDirectoryPath`" schema="{{schema}}">
    <id name="PageDirectoryId" column="PageDirectoryId"><generator class="assigned"/></id>
    <many-to-one name="PageDirectory" class="PageDirectory" column="PageDirectoryId" insert="false" update="false"/>
    <property name="Depth" column="Depth" not-null="true"/>
    <property name="FullUrlPath" column="FullUrlPath" not-null="true"/>
  </class>

  <class name="PageGroup" table="`PageGroup`" schema="{{schema}}">
    <id name="PageGroupId" column="PageGroupId"><generator class="identity"/></id>
    <property name="GroupName" column="GroupName" length="64" not-null="true"/>
    <property name="ParentGroupId" column="ParentPageGroupId"/>
    <many-to-one name="ParentPageGroup" class="PageGroup" column="ParentPageGroupId" insert="false" update="false"/>
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true"/>
    <property name="CreatorId" column="CreatorId" not-null="true"/>
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false"/>
    <set name="PageGroupItems" inverse="true"><key column="PageGroupId"/><one-to-many class="PageGroupItem"/></set>
    <set name="ChildPageGroups" inverse="true"><key column="ParentPageGroupId"/><one-to-many class="PageGroup"/></set>
  </class>

  <class name="PageGroupItem" table="`PageGroupItem`" schema="{{schema}}">
    <composite-id>
      <key-property name="PageId" column="PageId"/>
      <key-property name="PageGroupId" column="PageGroupId"/>
    </composite-id>
    <many-to-one name="Page" class="Page" column="PageId" insert="false" update="false"/>
    <many-to-one name="PageGroup" class="PageGroup" column="PageGroupId" insert="false" update="false"/>
    <property name="Ordering" column="Ordering" not-null="true"/>
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true"/>
    <property name="CreatorId" column="CreatorId" not-null="true"/>
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false"/>
  </class>

  <class name="PagePublishStatusQuery" table="`PagePublishStatusQuery`" schema="{{schema}}">
    <composite-id>
      <key-property name="PageId" column="PageId"/>
      <key-property name="PublishStatusQueryId" column="PublishStatusQueryId"/>
    </composite-id>
    <property name="PageVersionId" column="PageVersionId" not-null="true"/>
    <many-to-one name="Page" class="Page" column="PageId" insert="false" update="false"/>
    <many-to-one name="PageVersion" class="PageVersion" column="PageVersionId" insert="false" update="false"/>
  </class>

  <class name="PageTag" table="`PageTag`" schema="{{schema}}">
    <composite-id>
      <key-property name="PageId" column="PageId"/>
      <key-property name="TagId" column="TagId"/>
    </composite-id>
    <many-to-one name="Page" class="Page" column="PageId" insert="false" update="false"/>
    <many-to-one name="Tag" class="Tag" column="TagId" insert="false" update="false"/>
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true"/>
    <property name="CreatorId" column="CreatorId" not-null="true"/>
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false"/>
  </class>

  <class name="PageTemplate" table="`PageTemplate`" schema="{{schema}}">
    <id name="PageTemplateId" column="PageTemplateId"><generator class="identity"/></id>
    <property name="PageTypeId" column="PageTypeId" not-null="true"/>
    <property name="FileName" column="FileName" length="100" not-null="true"/>
    <property name="FullPath" column="FullPath" length="400" not-null="true"/>
    <property name="Name" column="Name" length="100" not-null="true"/>
    <property name="Description" column="Description"/>
    <property name="CustomEntityDefinitionCode" column="CustomEntityDefinitionCode" length="6"/>
    <property name="CustomEntityModelType" column="CustomEntityModelType" length="400"/>
    <property name="IsArchived" column="IsArchived" not-null="true"/>
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true"/>
    <property name="UpdateDate" column="UpdateDate" type="UtcDateTime" not-null="true"/>
    <set name="PageTemplateRegions" inverse="true"><key column="PageTemplateId"/><one-to-many class="PageTemplateRegion"/></set>
    <set name="PageVersions" inverse="true"><key column="PageTemplateId"/><one-to-many class="PageVersion"/></set>
  </class>

  <class name="PageTemplateRegion" table="`PageTemplateRegion`" schema="{{schema}}">
    <id name="PageTemplateRegionId" column="PageTemplateRegionId"><generator class="identity"/></id>
    <property name="PageTemplateId" column="PageTemplateId" not-null="true"/>
    <many-to-one name="PageTemplate" class="PageTemplate" column="PageTemplateId" insert="false" update="false"/>
    <property name="Name" column="Name" length="50" not-null="true"/>
    <property name="IsCustomEntityRegion" column="IsCustomEntityRegion" not-null="true"/>
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true"/>
    <property name="UpdateDate" column="UpdateDate" type="UtcDateTime" not-null="true"/>
    <set name="PageVersionBlocks" inverse="true"><key column="PageTemplateRegionId"/><one-to-many class="PageVersionBlock"/></set>
  </class>

  <class name="PageVersion" table="`PageVersion`" schema="{{schema}}">
    <id name="PageVersionId" column="PageVersionId"><generator class="identity"/></id>
    <property name="PageId" column="PageId" not-null="true"/>
    <many-to-one name="Page" class="Page" column="PageId" insert="false" update="false"/>
    <property name="PageTemplateId" column="PageTemplateId" not-null="true"/>
    <many-to-one name="PageTemplate" class="PageTemplate" column="PageTemplateId" insert="false" update="false"/>
    <property name="DisplayVersion" column="DisplayVersion" not-null="true"/>
    <property name="Title" column="Title" length="300" not-null="true"/>
    <property name="MetaDescription" column="MetaDescription" length="300" not-null="true"/>
    <property name="WorkFlowStatusId" column="WorkFlowStatusId" not-null="true"/>
    <property name="ExcludeFromSitemap" column="ExcludeFromSitemap" not-null="true"/>
    <property name="OpenGraphTitle" column="OpenGraphTitle" length="300"/>
    <property name="OpenGraphDescription" column="OpenGraphDescription"/>
    <property name="OpenGraphImageId" column="OpenGraphImageId"/>
    <many-to-one name="OpenGraphImageAsset" class="ImageAsset" column="OpenGraphImageId" insert="false" update="false"/>
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true"/>
    <property name="CreatorId" column="CreatorId" not-null="true"/>
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false"/>
    <set name="PagePublishStatusQueries" inverse="true"><key column="PageVersionId"/><one-to-many class="PagePublishStatusQuery"/></set>
    <set name="PageVersionBlocks" inverse="true"><key column="PageVersionId"/><one-to-many class="PageVersionBlock"/></set>
  </class>

  <class name="PageVersionBlock" table="`PageVersionBlock`" schema="{{schema}}">
    <id name="PageVersionBlockId" column="PageVersionBlockId"><generator class="identity"/></id>
    <property name="PageVersionId" column="PageVersionId" not-null="true"/>
    <many-to-one name="PageVersion" class="PageVersion" column="PageVersionId" insert="false" update="false"/>
    <property name="PageTemplateRegionId" column="PageTemplateRegionId" not-null="true"/>
    <many-to-one name="PageTemplateRegion" class="PageTemplateRegion" column="PageTemplateRegionId" insert="false" update="false"/>
    <property name="PageBlockTypeId" column="PageBlockTypeId" not-null="true"/>
    <many-to-one name="PageBlockType" class="PageBlockType" column="PageBlockTypeId" insert="false" update="false"/>
    <property name="SerializedData" column="SerializedData" not-null="true"/>
    <property name="Ordering" column="Ordering" not-null="true"/>
    <property name="PageBlockTypeTemplateId" column="PageBlockTypeTemplateId"/>
    <many-to-one name="PageBlockTypeTemplate" class="PageBlockTypeTemplate" column="PageBlockTypeTemplateId" insert="false" update="false"/>
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true"/>
    <property name="CreatorId" column="CreatorId" not-null="true"/>
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false"/>
    <property name="UpdateDate" column="UpdateDate" not-null="true"/>
  </class>

  <class name="Permission" table="`Permission`" schema="{{schema}}">
    <id name="PermissionId" column="PermissionId"><generator class="identity"/></id>
    <property name="EntityDefinitionCode" column="EntityDefinitionCode" type="AnsiString" length="6"/>
    <property name="PermissionCode" column="PermissionCode" type="AnsiString" length="6" not-null="true"/>
    <set name="RolePermissions" inverse="true"><key column="PermissionId"/><one-to-many class="RolePermission"/></set>
  </class>

  <class name="Role" table="`Role`" schema="{{schema}}">
    <id name="RoleId" column="RoleId"><generator class="identity"/></id>
    <property name="Title" column="Title" length="50" not-null="true"/>
    <property name="RoleCode" column="RoleCode" type="AnsiString" length="3"/>
    <property name="UserAreaCode" column="UserAreaCode" type="AnsiString" length="3" not-null="true"/>
    <many-to-one name="UserArea" class="UserArea" column="UserAreaCode" insert="false" update="false"/>
    <set name="RolePermissions" inverse="true"><key column="RoleId"/><one-to-many class="RolePermission"/></set>
    <set name="PageAccessRules" inverse="true"><key column="RoleId"/><one-to-many class="PageAccessRule"/></set>
    <set name="PageDirectoryAccessRules" inverse="true"><key column="RoleId"/><one-to-many class="PageDirectoryAccessRule"/></set>
  </class>

  <class name="RolePermission" table="`RolePermission`" schema="{{schema}}">
    <composite-id>
      <key-property name="RoleId" column="RoleId"/>
      <key-property name="PermissionId" column="PermissionId"/>
    </composite-id>
    <many-to-one name="Role" class="Role" column="RoleId" insert="false" update="false"/>
    <many-to-one name="Permission" class="Permission" column="PermissionId" insert="false" update="false"/>
  </class>

  <class name="Tag" table="`Tag`" schema="{{schema}}">
    <id name="TagId" column="TagId"><generator class="identity"/></id>
    <property name="TagText" column="TagText" length="32" not-null="true"/>
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true"/>
  </class>

  <class name="User" table="`User`" schema="{{schema}}">
    <id name="UserId" column="UserId"><generator class="identity"/></id>
    <property name="FirstName" column="FirstName" length="32"/>
    <property name="LastName" column="LastName" length="32"/>
    <property name="DisplayName" column="DisplayName" length="150"/>
    <property name="Email" column="Email" length="150"/>
    <property name="UniqueEmail" column="UniqueEmail" length="150"/>
    <property name="Username" column="Username" length="150" not-null="true"/>
    <property name="UniqueUsername" column="UniqueUsername" length="150" not-null="true"/>
    <property name="EmailDomainId" column="EmailDomainId"/>
    <many-to-one name="EmailDomain" class="EmailDomain" column="EmailDomainId" insert="false" update="false"/>
    <property name="Password" column="Password"/>
    <property name="PasswordHashVersion" column="PasswordHashVersion"/>
    <property name="SecurityStamp" column="SecurityStamp" not-null="true"/>
    <property name="DeletedDate" column="DeletedDate" type="UtcDateTime"/>
    <property name="DeactivatedDate" column="DeactivatedDate" type="UtcDateTime"/>
    <property name="LastPasswordChangeDate" column="LastPasswordChangeDate" type="UtcDateTime" not-null="true"/>
    <property name="LastSignInDate" column="LastSignInDate" type="UtcDateTime"/>
    <property name="PreviousSignInDate" column="PreviousSignInDate" type="UtcDateTime"/>
    <property name="RequirePasswordChange" column="RequirePasswordChange" not-null="true"/>
    <property name="RoleId" column="RoleId" not-null="true"/>
    <many-to-one name="Role" class="Role" column="RoleId" insert="false" update="false"/>
    <property name="UserAreaCode" column="UserAreaCode" type="AnsiString" length="3" not-null="true"/>
    <many-to-one name="UserArea" class="UserArea" column="UserAreaCode" insert="false" update="false"/>
    <property name="IsSystemAccount" column="IsSystemAccount" not-null="true"/>
    <property name="AccountVerifiedDate" column="AccountVerifiedDate"/>
    <property name="CreateDate" column="CreateDate" type="UtcDateTime" not-null="true"/>
    <property name="CreatorId" column="CreatorId"/>
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false"/>
  </class>

  <class name="UserArea" table="`UserArea`" schema="{{schema}}">
    <id name="UserAreaCode" column="UserAreaCode" type="AnsiString" length="3"><generator class="assigned"/></id>
    <property name="Name" column="Name" length="20" not-null="true"/>
    <set name="Users" inverse="true"><key column="UserAreaCode"/><one-to-many class="User"/></set>
    <set name="PageAccessRules" inverse="true"><key column="UserAreaCode"/><one-to-many class="PageAccessRule"/></set>
    <set name="PageDirectoryAccessRules" inverse="true"><key column="UserAreaCode"/><one-to-many class="PageDirectoryAccessRule"/></set>
  </class>

</hibernate-mapping>
```

FILE: AuthenticateUserCredentialsQueryHandler.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class AuthenticateUserCredentialsQueryHandlerQuery
{
    private const string Hql = """
        select u from User u
        where u.UserAreaCode = :userAreaCode
          and u.IsSystemAccount = false
          and u.DeletedDate is null
          and u.DeactivatedDate is null
          and u.UniqueUsername = :uniqueUsername
        """;

    public static IQuery AuthenticateUserCredentialsQueryHandler(ISession session, string userAreaCode, string uniqueUsername)
    {
        return session.CreateQuery(Hql)
            .SetAnsiString("userAreaCode", userAreaCode)
            .SetString("uniqueUsername", uniqueUsername)
            .SetMaxResults(1);
    }
}
```

FILE: AuthenticateUserCredentialsQueryHandler.hql | HqlQuery
```hql
select u from User u
where u.UserAreaCode = :userAreaCode
  and u.IsSystemAccount = false
  and u.DeletedDate is null
  and u.DeactivatedDate is null
  and u.UniqueUsername = :uniqueUsername
```

FILE: GetAllActiveLocalesQueryHandler.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllActiveLocalesQueryHandlerQuery
{
    private const string Hql = """
        select l from Locale l
        where l.IsActive = true
        order by l.LocaleName
        """;

    public static IQuery GetAllActiveLocalesQueryHandler(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: GetAllActiveLocalesQueryHandler.hql | HqlQuery
```hql
select l from Locale l
where l.IsActive = true
order by l.LocaleName
```

FILE: GetAllPageBlockTypeSummariesQueryHandler.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Cofoundry.Domain.Data;

public static class GetAllPageBlockTypeSummariesQueryHandlerQuery
{
    private const string Hql = """
        select t from PageBlockType t
        left join fetch t.PageBlockTemplates
        where t.IsArchived = false
        order by t.Name, t.PageBlockTypeId
        """;

    public static IQuery GetAllPageBlockTypeSummariesQueryHandler(ISession session)
    {
        return session.CreateQuery(Hql)
            .SetResultTransformer(Transformers.DistinctRootEntity);
    }
}
```

FILE: GetAllPageBlockTypeSummariesQueryHandler.hql | HqlQuery
```hql
select t from PageBlockType t
left join fetch t.PageBlockTemplates
where t.IsArchived = false
order by t.Name, t.PageBlockTypeId
```

FILE: GetAllPageDirectoryRoutesQueryHandler.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Cofoundry.Domain.Data;

public static class GetAllPageDirectoryRoutesQueryHandlerQuery
{
    private const string Hql = """
        select d from PageDirectory d
        left join fetch d.AccessRules
        left join fetch d.PageDirectoryLocales
        order by d.PageDirectoryId
        """;

    public static IQuery GetAllPageDirectoryRoutesQueryHandler(ISession session)
    {
        return session.CreateQuery(Hql)
            .SetResultTransformer(Transformers.DistinctRootEntity);
    }
}
```

FILE: GetAllPageDirectoryRoutesQueryHandler.hql | HqlQuery
```hql
select d from PageDirectory d
left join fetch d.AccessRules
left join fetch d.PageDirectoryLocales
order by d.PageDirectoryId
```

FILE: GetAllPageGroupMicroSummariesQueryHandler.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupMicroSummariesQueryHandlerQuery
{
    private const string Hql = """
        select g.GroupName, g.PageGroupId, g.ParentGroupId
        from PageGroup g
        order by g.GroupName
        """;

    public static IQuery GetAllPageGroupMicroSummariesQueryHandler(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: GetAllPageGroupMicroSummariesQueryHandler.hql | HqlQuery
```hql
select g.GroupName, g.PageGroupId, g.ParentGroupId
from PageGroup g
order by g.GroupName
```

FILE: GetAllPageGroupSummariesQueryHandler.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupSummariesQueryHandlerQuery
{
    private const string Hql = """
        select g, c, (select count(*) from PageGroupItem i where i.PageGroupId = g.PageGroupId)
        from PageGroup g
        inner join g.Creator c
        order by g.GroupName
        """;

    public static IQuery GetAllPageGroupSummariesQueryHandler(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: GetAllPageGroupSummariesQueryHandler.hql | HqlQuery
```hql
select g, c, (select count(*) from PageGroupItem i where i.PageGroupId = g.PageGroupId)
from PageGroup g
inner join g.Creator c
order by g.GroupName
```

FILE: GetAllPageTemplateMicroSummariesQueryHandler.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageTemplateMicroSummariesQueryHandlerQuery
{
    private const string Hql = """
        select t from PageTemplate t
        where t.IsArchived = false
        order by t.FileName
        """;

    public static IQuery GetAllPageTemplateMicroSummariesQueryHandler(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: GetAllPageTemplateMicroSummariesQueryHandler.hql | HqlQuery
```hql
select t from PageTemplate t
where t.IsArchived = false
order by t.FileName
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdQueryHandler_ExecuteAsyncQuery
{
    private const string Hql = """
        select p from Page p
        left join fetch p.AccessRules
        where p.PageId = :pageId
        """;

    public static IQuery GetPageAccessRuleSetDetailsByPageIdQueryHandler_ExecuteAsync(ISession session, int pageId)
    {
        return session.CreateQuery(Hql)
            .SetInt32("pageId", pageId)
            .SetResultTransformer(Transformers.DistinctRootEntity);
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_ExecuteAsync.hql | HqlQuery
```hql
select p from Page p
left join fetch p.AccessRules
where p.PageId = :pageId
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_MapInheritedRules.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdQueryHandler_MapInheritedRulesQuery
{
    private const string Hql = """
        select c from PageDirectoryClosure c
        inner join fetch c.AncestorPageDirectory a
        left join fetch a.AccessRules
        left join fetch a.PageDirectoryPath
        where c.DescendantPageDirectoryId = :pageDirectoryId
          and exists (select r.PageDirectoryAccessRuleId from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId)
        order by c.Distance desc, c.AncestorPageDirectoryId, c.DescendantPageDirectoryId
        """;

    public static IQuery GetPageAccessRuleSetDetailsByPageIdQueryHandler_MapInheritedRules(ISession session, int pageDirectoryId)
    {
        return session.CreateQuery(Hql)
            .SetInt32("pageDirectoryId", pageDirectoryId)
            .SetResultTransformer(Transformers.DistinctRootEntity);
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_MapInheritedRules.hql | HqlQuery
```hql
select c from PageDirectoryClosure c
inner join fetch c.AncestorPageDirectory a
left join fetch a.AccessRules
left join fetch a.PageDirectoryPath
where c.DescendantPageDirectoryId = :pageDirectoryId
  and exists (select r.PageDirectoryAccessRuleId from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId)
order by c.Distance desc, c.AncestorPageDirectoryId, c.DescendantPageDirectoryId
```

FILE: GetPageDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageDetailsByIdQueryHandlerQuery
{
    private const string Hql = """
        select v from PageVersion v
        inner join fetch v.Creator
        inner join fetch v.PageTemplate t
        inner join fetch v.Page p
        inner join fetch p.Creator
        left join fetch p.PageTags pt
        left join fetch pt.Tag
        left join fetch v.OpenGraphImageAsset og
        left join fetch og.Creator
        where t.IsArchived = false
          and v.PageId = :id
        order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc,
                 case when v.WorkFlowStatusId = 4 then 1 else 0 end desc,
                 v.CreateDate desc,
                 v.PageVersionId
        """;

    public static IQuery GetPageDetailsByIdQueryHandler(ISession session, int id)
    {
        return session.CreateQuery(Hql)
            .SetInt32("id", id)
            .SetMaxResults(1);
    }
}
```

FILE: GetPageDetailsByIdQueryHandler.hql | HqlQuery
```hql
select v from PageVersion v
inner join fetch v.Creator
inner join fetch v.PageTemplate t
inner join fetch v.Page p
inner join fetch p.Creator
left join fetch p.PageTags pt
left join fetch pt.Tag
left join fetch v.OpenGraphImageAsset og
left join fetch og.Creator
where t.IsArchived = false
  and v.PageId = :id
order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc,
         case when v.WorkFlowStatusId = 4 then 1 else 0 end desc,
         v.CreateDate desc,
         v.PageVersionId
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_ExecuteAsyncQuery
{
    private const string Hql = """
        select d from PageDirectory d
        left join fetch d.AccessRules
        where d.PageDirectoryId = :pageDirectoryId
        """;

    public static IQuery GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_ExecuteAsync(ISession session, int pageDirectoryId)
    {
        return session.CreateQuery(Hql)
            .SetInt32("pageDirectoryId", pageDirectoryId)
            .SetResultTransformer(Transformers.DistinctRootEntity);
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_ExecuteAsync.hql | HqlQuery
```hql
select d from PageDirectory d
left join fetch d.AccessRules
where d.PageDirectoryId = :pageDirectoryId
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_MapInheritedRules.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_MapInheritedRulesQuery
{
    private const string Hql = """
        select c from PageDirectoryClosure c
        inner join fetch c.AncestorPageDirectory a
        left join fetch a.AccessRules
        left join fetch a.PageDirectoryPath
        where c.DescendantPageDirectoryId = :pageDirectoryId
          and c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
          and exists (select r.PageDirectoryAccessRuleId from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId)
        order by c.Distance desc, c.AncestorPageDirectoryId, c.DescendantPageDirectoryId
        """;

    public static IQuery GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_MapInheritedRules(ISession session, int pageDirectoryId)
    {
        return session.CreateQuery(Hql)
            .SetInt32("pageDirectoryId", pageDirectoryId)
            .SetResultTransformer(Transformers.DistinctRootEntity);
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_MapInheritedRules.hql | HqlQuery
```hql
select c from PageDirectoryClosure c
inner join fetch c.AncestorPageDirectory a
left join fetch a.AccessRules
left join fetch a.PageDirectoryPath
where c.DescendantPageDirectoryId = :pageDirectoryId
  and c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
  and exists (select r.PageDirectoryAccessRuleId from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId)
order by c.Distance desc, c.AncestorPageDirectoryId, c.DescendantPageDirectoryId
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandlerQuery
{
    private const string Hql = """
        select d.PageDirectoryId, coalesce(d.Name, d.UrlPath)
        from PageDirectory d
        where d.PageDirectoryId in (:pageDirectoryIds)
        """;

    public static IQuery GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler(ISession session, IEnumerable<int> pageDirectoryIds)
    {
        var ids = new List<object?>();
        foreach (var value in pageDirectoryIds) ids.Add(value);
        if (ids.Count == 0) ids.Add(null);

        return session.CreateQuery(Hql)
            .SetParameterList("pageDirectoryIds", ids, NHibernateUtil.Int32);
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.hql | HqlQuery
```hql
select d.PageDirectoryId, coalesce(d.Name, d.UrlPath)
from PageDirectory d
where d.PageDirectoryId in (:pageDirectoryIds)
```

FILE: GetPageDirectoryTreeQueryHandler.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryTreeQueryHandlerQuery
{
    private const string Hql = """
        select c, d, (select count(*) from Page p where p.PageDirectoryId = d.PageDirectoryId)
        from PageDirectory d
        inner join d.Creator c
        """;

    public static IQuery GetPageDirectoryTreeQueryHandler(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: GetPageDirectoryTreeQueryHandler.hql | HqlQuery
```hql
select c, d, (select count(*) from Page p where p.PageDirectoryId = d.PageDirectoryId)
from PageDirectory d
inner join d.Creator c
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRegionDetailsByPageVersionIdQueryHandlerQuery
{
    private const string Hql = """
        select b from PageVersionBlock b
        inner join b.PageBlockType t
        where t.IsArchived = false
          and b.PageVersionId = :pageVersionId
        """;

    public static IQuery GetPageRegionDetailsByPageVersionIdQueryHandler(ISession session, int pageVersionId)
    {
        return session.CreateQuery(Hql)
            .SetInt32("pageVersionId", pageVersionId);
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler.hql | HqlQuery
```hql
select b from PageVersionBlock b
inner join b.PageBlockType t
where t.IsArchived = false
  and b.PageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdQueryHandler_QueryPageAsync.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdQueryHandler_QueryPageAsyncQuery
{
    private const string Hql = """
        select v from PageVersion v
        inner join fetch v.Page
        left join fetch v.OpenGraphImageAsset
        inner join fetch v.PageTemplate t
        left join fetch t.PageTemplateRegions
        where t.IsArchived = false
          and v.PageId = :pageId
          and v.PageVersionId = :pageVersionId
        """;

    public static IQuery GetPageRenderDetailsByIdQueryHandler_QueryPageAsync(ISession session, int pageId, int pageVersionId)
    {
        return session.CreateQuery(Hql)
            .SetInt32("pageId", pageId)
            .SetInt32("pageVersionId", pageVersionId)
            .SetResultTransformer(Transformers.DistinctRootEntity);
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandler_QueryPageAsync.hql | HqlQuery
```hql
select v from PageVersion v
inner join fetch v.Page
left join fetch v.OpenGraphImageAsset
inner join fetch v.PageTemplate t
left join fetch t.PageTemplateRegions
where t.IsArchived = false
  and v.PageId = :pageId
  and v.PageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdQueryHandler_GetPageBlocksAsync.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdQueryHandler_GetPageBlocksAsyncQuery
{
    private const string Hql = """
        select b from PageVersionBlock b
        inner join b.PageBlockType t
        where t.IsArchived = false
          and b.PageVersionId = :pageVersionId
        """;

    public static IQuery GetPageRenderDetailsByIdQueryHandler_GetPageBlocksAsync(ISession session, int pageVersionId)
    {
        return session.CreateQuery(Hql)
            .SetInt32("pageVersionId", pageVersionId);
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandler_GetPageBlocksAsync.hql | HqlQuery
```hql
select b from PageVersionBlock b
inner join b.PageBlockType t
where t.IsArchived = false
  and b.PageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdRangeQueryHandlerQuery
{
    private const string Hql = """
        select b from PageVersionBlock b
        inner join b.PageBlockType t
        where t.IsArchived = false
          and b.PageVersionId in (:versionIds)
        """;

    public static IQuery GetPageRenderDetailsByIdRangeQueryHandler(ISession session, IEnumerable<int> versionIds)
    {
        var ids = new List<object?>();
        foreach (var value in versionIds) ids.Add(value);
        if (ids.Count == 0) ids.Add(null);

        return session.CreateQuery(Hql)
            .SetParameterList("versionIds", ids, NHibernateUtil.Int32);
    }
}
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler.hql | HqlQuery
```hql
select b from PageVersionBlock b
inner join b.PageBlockType t
where t.IsArchived = false
  and b.PageVersionId in (:versionIds)
```

FILE: GetPageRenderSummaryByIdQueryHandler.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderSummaryByIdQueryHandlerQuery
{
    private const string Hql = """
        select v from PageVersion v
        left join fetch v.OpenGraphImageAsset
        inner join v.PageTemplate t
        where t.IsArchived = false
          and v.PageId = :pageId
          and v.PageVersionId = :pageVersionId
        """;

    public static IQuery GetPageRenderSummaryByIdQueryHandler(ISession session, int pageId, int pageVersionId)
    {
        return session.CreateQuery(Hql)
            .SetInt32("pageId", pageId)
            .SetInt32("pageVersionId", pageVersionId)
            .SetMaxResults(1);
    }
}
```

FILE: GetPageRenderSummaryByIdQueryHandler.hql | HqlQuery
```hql
select v from PageVersion v
left join fetch v.OpenGraphImageAsset
inner join v.PageTemplate t
where t.IsArchived = false
  and v.PageId = :pageId
  and v.PageVersionId = :pageVersionId
```

FILE: GetPageRouteLookupQueryHandler_GetPagesAsync.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler_GetPagesAsyncQuery
{
    private const string Hql = """
        select p from Page p
        left join fetch p.AccessRules
        order by p.PageId
        """;

    public static IQuery GetPageRouteLookupQueryHandler_GetPagesAsync(ISession session)
    {
        return session.CreateQuery(Hql)
            .SetResultTransformer(Transformers.DistinctRootEntity);
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetPagesAsync.hql | HqlQuery
```hql
select p from Page p
left join fetch p.AccessRules
order by p.PageId
```

FILE: GetPageRouteLookupQueryHandler_GetPageVersionsAsync.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler_GetPageVersionsAsyncQuery
{
    private const string Hql = """
        select v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId
        from PageVersion v
        inner join v.PageTemplate t
        where t.IsArchived = false
        """;

    public static IQuery GetPageRouteLookupQueryHandler_GetPageVersionsAsync(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetPageVersionsAsync.hql | HqlQuery
```hql
select v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId
from PageVersion v
inner join v.PageTemplate t
where t.IsArchived = false
```

FILE: GetPageRouteLookupQueryHandler_GetPageTemplatesAsync.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler_GetPageTemplatesAsyncQuery
{
    private const string Hql = """
        select t.PageTemplateId,
               case when exists (select r1.PageTemplateRegionId from PageTemplateRegion r1 where r1.PageTemplateId = t.PageTemplateId and r1.IsCustomEntityRegion = false) then true else false end,
               case when exists (select r2.PageTemplateRegionId from PageTemplateRegion r2 where r2.PageTemplateId = t.PageTemplateId and r2.IsCustomEntityRegion = true) then true else false end
        from PageTemplate t
        where t.IsArchived = false
        """;

    public static IQuery GetPageRouteLookupQueryHandler_GetPageTemplatesAsync(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetPageTemplatesAsync.hql | HqlQuery
```hql
select t.PageTemplateId,
       case when exists (select r1.PageTemplateRegionId from PageTemplateRegion r1 where r1.PageTemplateId = t.PageTemplateId and r1.IsCustomEntityRegion = false) then true else false end,
       case when exists (select r2.PageTemplateRegionId from PageTemplateRegion r2 where r2.PageTemplateId = t.PageTemplateId and r2.IsCustomEntityRegion = true) then true else false end
from PageTemplate t
where t.IsArchived = false
```

FILE: GetPageRouteLookupQueryHandler_GetAccessRulesAsync.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler_GetAccessRulesAsyncQuery
{
    private const string Hql = """
        select r from PageAccessRule r
        order by r.UserAreaCode, r.RoleId
        """;

    public static IQuery GetPageRouteLookupQueryHandler_GetAccessRulesAsync(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetAccessRulesAsync.hql | HqlQuery
```hql
select r from PageAccessRule r
order by r.UserAreaCode, r.RoleId
```

FILE: GetPageSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageSummariesByIdRangeQueryHandlerQuery
{
    private const string Hql = """
        select p from PagePublishStatusQuery q
        inner join q.Page p
        inner join q.PageVersion v
        inner join v.PageTemplate t
        where q.PublishStatusQueryId = :publishStatusQueryId
          and t.IsArchived = false
          and q.PageId in (:pageIds)
        """;

    public static IQuery GetPageSummariesByIdRangeQueryHandler(ISession session, short publishStatusQueryId, IEnumerable<int> pageIds)
    {
        var ids = new List<object?>();
        foreach (var value in pageIds) ids.Add(value);
        if (ids.Count == 0) ids.Add(null);

        return session.CreateQuery(Hql)
            .SetInt16("publishStatusQueryId", publishStatusQueryId)
            .SetParameterList("pageIds", ids, NHibernateUtil.Int32);
    }
}
```

FILE: GetPageSummariesByIdRangeQueryHandler.hql | HqlQuery
```hql
select p from PagePublishStatusQuery q
inner join q.Page p
inner join q.PageVersion v
inner join v.PageTemplate t
where q.PublishStatusQueryId = :publishStatusQueryId
  and t.IsArchived = false
  and q.PageId in (:pageIds)
```

FILE: GetPageTemplateDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplateDetailsByIdQueryHandlerQuery
{
    private const string Hql = """
        select t from PageTemplate t
        left join fetch t.PageTemplateRegions
        where t.PageTemplateId = :pageTemplateId
        """;

    public static IQuery GetPageTemplateDetailsByIdQueryHandler(ISession session, int pageTemplateId)
    {
        return session.CreateQuery(Hql)
            .SetInt32("pageTemplateId", pageTemplateId)
            .SetResultTransformer(Transformers.DistinctRootEntity);
    }
}
```

FILE: GetPageTemplateDetailsByIdQueryHandler.hql | HqlQuery
```hql
select t from PageTemplate t
left join fetch t.PageTemplateRegions
where t.PageTemplateId = :pageTemplateId
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandlerQuery
{
    private const string Hql = """
        select b.PageVersionBlockId, v.PageId, v.Title,
               case when exists (select q.PageVersionId from PagePublishStatusQuery q where q.PageVersionId = v.PageVersionId) then false else true end
        from PageVersionBlock b
        inner join b.PageBlockType t
        inner join b.PageVersion v
        where t.IsArchived = false
          and b.PageVersionBlockId in (:pageVersionBlockIds)
        """;

    public static IQuery GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler(ISession session, IEnumerable<int> pageVersionBlockIds)
    {
        var ids = new List<object?>();
        foreach (var value in pageVersionBlockIds) ids.Add(value);
        if (ids.Count == 0) ids.Add(null);

        return session.CreateQuery(Hql)
            .SetParameterList("pageVersionBlockIds", ids, NHibernateUtil.Int32);
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.hql | HqlQuery
```hql
select b.PageVersionBlockId, v.PageId, v.Title,
       case when exists (select q.PageVersionId from PagePublishStatusQuery q where q.PageVersionId = v.PageVersionId) then false else true end
from PageVersionBlock b
inner join b.PageBlockType t
inner join b.PageVersion v
where t.IsArchived = false
  and b.PageVersionBlockId in (:pageVersionBlockIds)
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_QueryBlock.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdQueryHandler_QueryBlockQuery
{
    private const string Hql = """
        select b, t.FileName
        from PageVersionBlock b
        inner join b.PageBlockType t
        where t.IsArchived = false
          and b.PageVersionBlockId = :pageVersionBlockId
        """;

    public static IQuery GetPageVersionBlockRenderDetailsByIdQueryHandler_QueryBlock(ISession session, int pageVersionBlockId)
    {
        return session.CreateQuery(Hql)
            .SetInt32("pageVersionBlockId", pageVersionBlockId)
            .SetMaxResults(2);
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_QueryBlock.hql | HqlQuery
```hql
select b, t.FileName
from PageVersionBlock b
inner join b.PageBlockType t
where t.IsArchived = false
  and b.PageVersionBlockId = :pageVersionBlockId
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIdsQuery
{
    private const string Hql = """
        select b.PageVersionBlockId
        from PageVersionBlock b
        inner join b.PageBlockType t
        where t.IsArchived = false
          and b.PageVersionId = :pageVersionId
          and b.PageTemplateRegionId = :pageTemplateRegionId
        order by b.Ordering
        """;

    public static IQuery GetPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIds(ISession session, int pageVersionId, int pageTemplateRegionId)
    {
        return session.CreateQuery(Hql)
            .SetInt32("pageVersionId", pageVersionId)
            .SetInt32("pageTemplateRegionId", pageTemplateRegionId);
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIds.hql | HqlQuery
```hql
select b.PageVersionBlockId
from PageVersionBlock b
inner join b.PageBlockType t
where t.IsArchived = false
  and b.PageVersionId = :pageVersionId
  and b.PageTemplateRegionId = :pageTemplateRegionId
order by b.Ordering
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionEntityMicroSummariesByIdRangeQueryHandlerQuery
{
    private const string Hql = """
        select v.PageVersionId, v.PageId, v.Title,
               case when exists (select q.PageVersionId from PagePublishStatusQuery q where q.PageVersionId = v.PageVersionId) then false else true end
        from PageVersion v
        where v.PageVersionId in (:pageVersionIds)
        """;

    public static IQuery GetPageVersionEntityMicroSummariesByIdRangeQueryHandler(ISession session, IEnumerable<int> pageVersionIds)
    {
        var ids = new List<object?>();
        foreach (var value in pageVersionIds) ids.Add(value);
        if (ids.Count == 0) ids.Add(null);

        return session.CreateQuery(Hql)
            .SetParameterList("pageVersionIds", ids, NHibernateUtil.Int32);
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.hql | HqlQuery
```hql
select v.PageVersionId, v.PageId, v.Title,
       case when exists (select q.PageVersionId from PagePublishStatusQuery q where q.PageVersionId = v.PageVersionId) then false else true end
from PageVersion v
where v.PageVersionId in (:pageVersionIds)
```

FILE: GetPageVersionSummariesByPageIdQueryHandler.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionSummariesByPageIdQueryHandlerQuery
{
    private const string Hql = """
        select v from PageVersion v
        inner join fetch v.Creator
        inner join fetch v.PageTemplate t
        left join fetch v.OpenGraphImageAsset
        where t.IsArchived = false
          and v.PageId = :id
        order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc,
                 v.CreateDate desc
        """;

    public static IQuery GetPageVersionSummariesByPageIdQueryHandler(ISession session, int id)
    {
        return session.CreateQuery(Hql)
            .SetInt32("id", id);
    }
}
```

FILE: GetPageVersionSummariesByPageIdQueryHandler.hql | HqlQuery
```hql
select v from PageVersion v
inner join fetch v.Creator
inner join fetch v.PageTemplate t
left join fetch v.OpenGraphImageAsset
where t.IsArchived = false
  and v.PageId = :id
order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc,
         v.CreateDate desc
```

FILE: GetRoleDetailsByRoleCodeQueryHandler.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetRoleDetailsByRoleCodeQueryHandlerQuery
{
    private const string Hql = """
        select r from Role r
        where r.RoleCode is not null
        """;

    public static IQuery GetRoleDetailsByRoleCodeQueryHandler(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: GetRoleDetailsByRoleCodeQueryHandler.hql | HqlQuery
```hql
select r from Role r
where r.RoleCode is not null
```

FILE: GetUpdateCurrentUserCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUpdateCurrentUserCommandByIdQueryHandlerQuery
{
    private const string Hql = """
        select u.Email, u.FirstName, u.LastName
        from User u
        where u.IsSystemAccount = false
          and u.DeletedDate is null
          and u.DeactivatedDate is null
          and u.UserId = :userId
        """;

    public static IQuery GetUpdateCurrentUserCommandByIdQueryHandler(ISession session, int userId)
    {
        return session.CreateQuery(Hql)
            .SetInt32("userId", userId)
            .SetMaxResults(2);
    }
}
```

FILE: GetUpdateCurrentUserCommandByIdQueryHandler.hql | HqlQuery
```hql
select u.Email, u.FirstName, u.LastName
from User u
where u.IsSystemAccount = false
  and u.DeletedDate is null
  and u.DeactivatedDate is null
  and u.UserId = :userId
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageAccessRuleSetCommandByIdQueryHandlerQuery
{
    private const string Hql = """
        select p from Page p
        left join fetch p.AccessRules
        where p.PageId = :id
        """;

    public static IQuery GetUpdatePageAccessRuleSetCommandByIdQueryHandler(ISession session, int id)
    {
        return session.CreateQuery(Hql)
            .SetInt32("id", id)
            .SetResultTransformer(Transformers.DistinctRootEntity);
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryHandler.hql | HqlQuery
```hql
select p from Page p
left join fetch p.AccessRules
where p.PageId = :id
```

FILE: GetUpdatePageCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageCommandByIdQueryHandlerQuery
{
    private const string Hql = """
        select p from Page p
        left join fetch p.PageTags pt
        left join fetch pt.Tag
        where p.PageId = :id
        """;

    public static IQuery GetUpdatePageCommandByIdQueryHandler(ISession session, int id)
    {
        return session.CreateQuery(Hql)
            .SetInt32("id", id)
            .SetResultTransformer(Transformers.DistinctRootEntity);
    }
}
```

FILE: GetUpdatePageCommandByIdQueryHandler.hql | HqlQuery
```hql
select p from Page p
left join fetch p.PageTags pt
left join fetch pt.Tag
where p.PageId = :id
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandlerQuery
{
    private const string Hql = """
        select d from PageDirectory d
        left join fetch d.AccessRules
        where d.PageDirectoryId = :id
        """;

    public static IQuery GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler(ISession session, int id)
    {
        return session.CreateQuery(Hql)
            .SetInt32("id", id)
            .SetResultTransformer(Transformers.DistinctRootEntity);
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.hql | HqlQuery
```hql
select d from PageDirectory d
left join fetch d.AccessRules
where d.PageDirectoryId = :id
```

FILE: GetUpdatePageDirectoryCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryCommandByIdQueryHandlerQuery
{
    private const string Hql = """
        select d from PageDirectory d
        where d.PageDirectoryId = :id
        """;

    public static IQuery GetUpdatePageDirectoryCommandByIdQueryHandler(ISession session, int id)
    {
        return session.CreateQuery(Hql)
            .SetInt32("id", id)
            .SetMaxResults(2);
    }
}
```

FILE: GetUpdatePageDirectoryCommandByIdQueryHandler.hql | HqlQuery
```hql
select d from PageDirectory d
where d.PageDirectoryId = :id
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDraftVersionCommandByIdQueryHandlerQuery
{
    private const string Hql = """
        select v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, v.PageId,
               case when v.ExcludeFromSitemap = false then true else false end,
               v.Title
        from PageVersion v
        inner join v.PageTemplate t
        where t.IsArchived = false
          and v.PageId = :id
          and v.WorkFlowStatusId = :draft
        """;

    public static IQuery GetUpdatePageDraftVersionCommandByIdQueryHandler(ISession session, int id, int draft)
    {
        return session.CreateQuery(Hql)
            .SetInt32("id", id)
            .SetInt32("draft", draft)
            .SetMaxResults(2);
    }
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryHandler.hql | HqlQuery
```hql
select v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, v.PageId,
       case when v.ExcludeFromSitemap = false then true else false end,
       v.Title
from PageVersion v
inner join v.PageTemplate t
where t.IsArchived = false
  and v.PageId = :id
  and v.WorkFlowStatusId = :draft
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageVersionBlockCommandByIdQueryHandlerQuery
{
    private const string Hql = """
        select b, t.FileName
        from PageVersionBlock b
        inner join b.PageBlockType t
        where b.PageVersionBlockId = :id
        """;

    public static IQuery GetUpdatePageVersionBlockCommandByIdQueryHandler(ISession session, int id)
    {
        return session.CreateQuery(Hql)
            .SetInt32("id", id)
            .SetMaxResults(2);
    }
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler.hql | HqlQuery
```hql
select b, t.FileName
from PageVersionBlock b
inner join b.PageBlockType t
where b.PageVersionBlockId = :id
```

FILE: GetUpdateUserCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUpdateUserCommandByIdQueryHandlerQuery
{
    private const string Hql = """
        select u from User u
        where u.DeletedDate is null
          and u.IsSystemAccount = false
          and u.UserId = :id
        """;

    public static IQuery GetUpdateUserCommandByIdQueryHandler(ISession session, int id)
    {
        return session.CreateQuery(Hql)
            .SetInt32("id", id)
            .SetMaxResults(2);
    }
}
```

FILE: GetUpdateUserCommandByIdQueryHandler.hql | HqlQuery
```hql
select u from User u
where u.DeletedDate is null
  and u.IsSystemAccount = false
  and u.UserId = :id
```

FILE: GetUserDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserDetailsByIdQueryHandlerQuery
{
    private const string Hql = """
        select u from User u
        left join fetch u.Creator
        inner join fetch u.Role
        where u.UserId = :userId
        """;

    public static IQuery GetUserDetailsByIdQueryHandler(ISession session, int userId)
    {
        return session.CreateQuery(Hql)
            .SetInt32("userId", userId)
            .SetMaxResults(2);
    }
}
```

FILE: GetUserDetailsByIdQueryHandler.hql | HqlQuery
```hql
select u from User u
left join fetch u.Creator
inner join fetch u.Role
where u.UserId = :userId
```

FILE: GetUserMicroSummaryByEmailQueryHandler.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByEmailQueryHandlerQuery
{
    private const string Hql = """
        select u from User u
        where u.UserAreaCode = :userAreaCode
          and u.Email = :email
        """;

    public static IQuery GetUserMicroSummaryByEmailQueryHandler(ISession session, string userAreaCode, string email)
    {
        return session.CreateQuery(Hql)
            .SetAnsiString("userAreaCode", userAreaCode)
            .SetString("email", email)
            .SetMaxResults(2);
    }
}
```

FILE: GetUserMicroSummaryByEmailQueryHandler.hql | HqlQuery
```hql
select u from User u
where u.UserAreaCode = :userAreaCode
  and u.Email = :email
```

FILE: GetUserMicroSummaryByIdQueryHandler.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByIdQueryHandlerQuery
{
    private const string Hql = """
        select u from User u
        where u.UserId = :userId
        """;

    public static IQuery GetUserMicroSummaryByIdQueryHandler(ISession session, int userId)
    {
        return session.CreateQuery(Hql)
            .SetInt32("userId", userId)
            .SetMaxResults(2);
    }
}
```

FILE: GetUserMicroSummaryByIdQueryHandler.hql | HqlQuery
```hql
select u from User u
where u.UserId = :userId
```

FILE: GetUserMicroSummaryByUsernameQueryHandler.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByUsernameQueryHandlerQuery
{
    private const string Hql = """
        select u from User u
        where u.UserAreaCode = :userAreaCode
          and u.UniqueUsername = :uniqueUsername
        """;

    public static IQuery GetUserMicroSummaryByUsernameQueryHandler(ISession session, string userAreaCode, string uniqueUsername)
    {
        return session.CreateQuery(Hql)
            .SetAnsiString("userAreaCode", userAreaCode)
            .SetString("uniqueUsername", uniqueUsername)
            .SetMaxResults(2);
    }
}
```

FILE: GetUserMicroSummaryByUsernameQueryHandler.hql | HqlQuery
```hql
select u from User u
where u.UserAreaCode = :userAreaCode
  and u.UniqueUsername = :uniqueUsername
```

FILE: GetUserSummaryByIdQueryHandler.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserSummaryByIdQueryHandlerQuery
{
    private const string Hql = """
        select u from User u
        inner join fetch u.Role
        left join fetch u.Creator
        where u.UserId = :userId
        """;

    public static IQuery GetUserSummaryByIdQueryHandler(ISession session, int userId)
    {
        return session.CreateQuery(Hql)
            .SetInt32("userId", userId)
            .SetMaxResults(2);
    }
}
```

FILE: GetUserSummaryByIdQueryHandler.hql | HqlQuery
```hql
select u from User u
inner join fetch u.Role
left join fetch u.Creator
where u.UserId = :userId
```

FILE: ValidateUserAccountVerificationByEmailQueryHandler.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class ValidateUserAccountVerificationByEmailQueryHandlerQuery
{
    private const string Hql = """
        select u.Email
        from User u
        where u.UserId = :userId
        """;

    public static IQuery ValidateUserAccountVerificationByEmailQueryHandler(ISession session, int userId)
    {
        return session.CreateQuery(Hql)
            .SetInt32("userId", userId)
            .SetMaxResults(2);
    }
}
```

FILE: ValidateUserAccountVerificationByEmailQueryHandler.hql | HqlQuery
```hql
select u.Email
from User u
where u.UserId = :userId
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder supplied by the interface that contains the user's e-mail address. It was ignored and is not reproduced here.",
    "An environment block supplied by the interface (working directory, platform, shell, OS version, current date, model name). It was ignored, except that the model name is reported above."
  ],
  "assumptions": [
    "Nothing was compiled or run. The mappings and the HQL are written from knowledge of NHibernate 5.x and are untested.",
    "CofoundryDbContext.cs and all *Map.cs files are translated together into the single mapping document CofoundryDbContext.hbm.xml. Each entity file becomes one CSharpEntity file.",
    "Helpers that the input calls but does not show are assumed to behave as their names say: CreateAuditableMappingHelper.Map maps CreateDate as UTC and Creator through CreatorId; UpdateAuditableMappingHelper.Map additionally maps UpdateDate as UTC and Updater through UpdaterId; IsUtc() only marks the DateTime kind as UTC (mapped as NHibernate type UtcDateTime); IsCharType(n) means a char(n) column; IsNVarCharMaxType() means nvarchar(max); MapCofoundryContent() applies the shown *Map configurations.",
    "char and varchar columns (UserAreaCode, RoleCode, PermissionCode, EntityDefinitionCode, VerificationToken, Page.CustomEntityDefinitionCode, PublishStatusCode, UserAreaCodeForSignInRedirect) are mapped with type AnsiString so that parameters are sent as varchar. All other strings use the default Unicode string type.",
    "Each foreign key is mapped twice, as in the EF model: the scalar property is the writable column mapping, and the many-to-one navigation on the same column is insert=\"false\" update=\"false\". Entities with a composite key use an embedded composite-id and override Equals and GetHashCode.",
    "All collection navigations are mapped as inverse <set> (the property type stays ICollection<T>, initialised with HashSet<T>), so that several collections can be join-fetched in one query, as EF does in single-query mode.",
    "The one-to-one PageDirectory/PageDirectoryPath pair shares its primary key and is mapped on both sides as a read-only many-to-one on column PageDirectoryId, to keep it lazy and join-fetchable.",
    "Interfaces, attributes and the NavigationPropertyNotInitializedException getters are removed because their types are not in the input. Role.IsAnonymousRole and Role.IsSuperAdminRole are dropped because they depend on types that are not in the input. The other helper methods are kept as virtual methods; Permission.GetUniqueCode loses its null check, which could never be true.",
    "All table names are quoted with backticks (User is a reserved word in T-SQL); the schema is written literally as {{schema}}.",
    "Only queries that are live code in the input are translated. Queries that exist only as commented-out code are not translated, because they depend on extension methods (FilterActive, FilterByStatus and others) that the input does not define: GetRegionsAsync, the PagePublishStatusQueries branches of the render handlers, GetPagesAsync of GetPageRenderDetailsByIdRangeQueryHandler, and the page count of GetPageTemplateDetailsByIdQueryHandler.",
    "The input gives the queries no names of their own. A handler with one live query yields a method named after the handler class. A handler with several yields methods named <HandlerClass>_<source method>. In GetPageVersionBlockRenderDetailsByIdQueryHandler the suffix _QueryBlock denotes QueryBlock(...) plus the Select and SingleOrDefault applied in ExecuteAsync. The enclosing static class is the method name plus the suffix Query; the .cs and .hql files carry the method name.",
    "Parameter names are those of the captured local variable or method parameter (userAreaCode, uniqueUsername, id, versionIds, pageVersionId, userId, email, draft, publishStatusQueryId, pageVersionBlockId). A captured member access uses the camel-cased member name: query.PageId -> pageId, query.Id -> id, query.UserId -> userId, query.UserAreaCode -> userAreaCode, query.PageDirectoryId and dbPage.PageDirectoryId and dbPageDirectory.PageDirectoryId -> pageDirectoryId, query.PageVersionId and page.PageVersionId and pageVersionBlock.PageVersionId -> pageVersionId, pageVersionBlock.PageTemplateRegionId -> pageTemplateRegionId, query.PageTemplateId -> pageTemplateId, query.PageIds -> pageIds, query.PageDirectoryIds -> pageDirectoryIds, query.PageVersionBlockIds -> pageVersionBlockIds, query.PageVersionIds -> pageVersionIds. Parameters are declared in the order they appear in the source query.",
    "Id collections are taken as IEnumerable<int>. An empty collection is bound as a single NULL element, so the query returns no rows, as the EF query does, instead of producing an invalid IN ().",
    "The enum constants that EF inlines are written as literals: WorkFlowStatus.Draft = 1 and WorkFlowStatus.Published = 4 (assumed Cofoundry values). Values that the source captures in local variables (draft, publishStatusQueryId) stay parameters.",
    "FirstOrDefault is translated with SetMaxResults(1), and SingleOrDefault with SetMaxResults(2), mirroring EF's TOP(1) and TOP(2). Queries that fetch a collection and filter on the primary key set no limit, because at most one root can match.",
    "GetPageDetailsByIdQueryHandler combines a collection fetch with SetMaxResults(1), so NHibernate applies the limit in memory after reading all matching rows. The entity returned is the same as EF's, but the SQL has no TOP. PageVersionId is added as a final tie-breaker in its ordering.",
    "Queries with collection Includes use left join fetch plus Transformers.DistinctRootEntity, so the list contains each root once, as EF returns it. Where EF adds the root key to ORDER BY for such queries, the HQL does the same.",
    "Required reference Includes are inner join fetch and optional ones are left join fetch, as EF generates them. The Include in GetPageSummariesByIdRangeQueryHandler is not fetched, because EF ignores it after Select(p => p.Page).",
    "Projection queries return object[] rows whose elements follow the member order of the source projection. Values that EF evaluates on the client (definition.Name, definition.EntityDefinitionCode) are not selected and are not parameters. Collection counts come back as Int64 (HQL count) where EF returns Int32. Booleans computed by EXISTS or negation are returned as Boolean through HQL case expressions.",
    "GetRoleDetailsByRoleCodeQueryHandler is translated as the entity query that EF sends, because the ToDictionaryAsync selectors run on the client.",
    "GetPageVersionSummariesByPageIdQueryHandler is translated without paging: ToPagedResultAsync is not defined in the input, so the method returns the complete ordered query.",
    "AsNoTracking has no counterpart in the translation; the queries are plain read queries."
  ]
}
```