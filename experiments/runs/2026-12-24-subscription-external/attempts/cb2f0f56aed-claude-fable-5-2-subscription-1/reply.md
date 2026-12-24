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

FILE: Role.cs | CSharpEntity
```csharp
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
        if (code == null)
        {
            return null;
        }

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
        return obj is RolePermission other && other.RoleId == RoleId && other.PermissionId == PermissionId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(RoleId, PermissionId);
    }
}
```

FILE: EmailDomain.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

namespace Cofoundry.Domain.Data;

public class EmailDomain
{
    public virtual int EmailDomainId { get; set; }
    public virtual string Name { get; set; } = string.Empty;
    public virtual byte[] NameHash { get; set; } = Array.Empty<byte>();
    public virtual DateTime CreateDate { get; set; }
    public virtual ICollection<User> Users { get; set; } = new HashSet<User>();
}
```

FILE: Locale.cs | CSharpEntity
```csharp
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
        return obj is ImageAssetTag other && other.ImageAssetId == ImageAssetId && other.TagId == TagId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(ImageAssetId, TagId);
    }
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
        return obj is ImageAssetGroupItem other && other.ImageAssetId == ImageAssetId && other.ImageAssetGroupId == ImageAssetGroupId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(ImageAssetId, ImageAssetGroupId);
    }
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
        return obj is PageDirectoryClosure other && other.AncestorPageDirectoryId == AncestorPageDirectoryId && other.DescendantPageDirectoryId == DescendantPageDirectoryId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(AncestorPageDirectoryId, DescendantPageDirectoryId);
    }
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
        return obj is PageTag other && other.PageId == PageId && other.TagId == TagId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(PageId, TagId);
    }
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
        return obj is PageGroupItem other && other.PageId == PageId && other.PageGroupId == PageGroupId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(PageId, PageGroupId);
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
        return obj is PagePublishStatusQuery other && other.PageId == PageId && other.PublishStatusQueryId == PublishStatusQueryId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(PageId, PublishStatusQueryId);
    }
}
```

FILE: Cofoundry.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Cofoundry.Domain.Data" schema="`{{schema}}`">

  <class name="User" table="`User`">
    <id name="UserId" column="UserId"><generator class="identity"/></id>
    <property name="FirstName"/>
    <property name="LastName"/>
    <property name="DisplayName"/>
    <property name="Email"/>
    <property name="UniqueEmail"/>
    <property name="Username"/>
    <property name="UniqueUsername"/>
    <property name="EmailDomainId"/>
    <many-to-one name="EmailDomain" column="EmailDomainId" insert="false" update="false"/>
    <property name="Password" type="StringClob"/>
    <property name="PasswordHashVersion"/>
    <property name="SecurityStamp" type="StringClob"/>
    <property name="DeletedDate" type="UtcDateTime"/>
    <property name="DeactivatedDate" type="UtcDateTime"/>
    <property name="LastPasswordChangeDate" type="UtcDateTime"/>
    <property name="LastSignInDate" type="UtcDateTime"/>
    <property name="PreviousSignInDate" type="UtcDateTime"/>
    <property name="RequirePasswordChange"/>
    <property name="RoleId"/>
    <many-to-one name="Role" column="RoleId" insert="false" update="false"/>
    <property name="UserAreaCode" type="AnsiString"/>
    <many-to-one name="UserArea" column="UserAreaCode" insert="false" update="false"/>
    <property name="IsSystemAccount"/>
    <property name="AccountVerifiedDate"/>
    <property name="CreateDate" type="UtcDateTime"/>
    <property name="CreatorId"/>
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false"/>
  </class>

  <class name="UserArea" table="`UserArea`">
    <id name="UserAreaCode" column="UserAreaCode" type="AnsiString"><generator class="assigned"/></id>
    <property name="Name"/>
    <set name="Users" inverse="true"><key column="UserAreaCode"/><one-to-many class="User"/></set>
    <set name="PageAccessRules" inverse="true"><key column="UserAreaCode"/><one-to-many class="PageAccessRule"/></set>
    <set name="PageDirectoryAccessRules" inverse="true"><key column="UserAreaCode"/><one-to-many class="PageDirectoryAccessRule"/></set>
  </class>

  <class name="Role" table="`Role`">
    <id name="RoleId" column="RoleId"><generator class="identity"/></id>
    <property name="Title"/>
    <property name="RoleCode" type="AnsiString"/>
    <property name="UserAreaCode" type="AnsiString"/>
    <many-to-one name="UserArea" column="UserAreaCode" insert="false" update="false"/>
    <set name="RolePermissions" inverse="true"><key column="RoleId"/><one-to-many class="RolePermission"/></set>
    <set name="PageAccessRules" inverse="true"><key column="RoleId"/><one-to-many class="PageAccessRule"/></set>
    <set name="PageDirectoryAccessRules" inverse="true"><key column="RoleId"/><one-to-many class="PageDirectoryAccessRule"/></set>
  </class>

  <class name="Permission" table="`Permission`">
    <id name="PermissionId" column="PermissionId"><generator class="identity"/></id>
    <property name="EntityDefinitionCode" type="AnsiString"/>
    <property name="PermissionCode" type="AnsiString"/>
    <set name="RolePermissions" inverse="true"><key column="PermissionId"/><one-to-many class="RolePermission"/></set>
  </class>

  <class name="RolePermission" table="`RolePermission`">
    <composite-id>
      <key-property name="RoleId" column="RoleId"/>
      <key-property name="PermissionId" column="PermissionId"/>
    </composite-id>
    <many-to-one name="Role" column="RoleId" insert="false" update="false"/>
    <many-to-one name="Permission" column="PermissionId" insert="false" update="false"/>
  </class>

  <class name="EmailDomain" table="`EmailDomain`">
    <id name="EmailDomainId" column="EmailDomainId"><generator class="identity"/></id>
    <property name="Name"/>
    <property name="NameHash"/>
    <property name="CreateDate" type="UtcDateTime"/>
    <set name="Users" inverse="true"><key column="EmailDomainId"/><one-to-many class="User"/></set>
  </class>

  <class name="Locale" table="`Locale`">
    <id name="LocaleId" column="LocaleId"><generator class="identity"/></id>
    <property name="ParentLocaleId"/>
    <many-to-one name="ParentLocale" column="ParentLocaleId" insert="false" update="false"/>
    <property name="IETFLanguageTag"/>
    <property name="LocaleName"/>
    <property name="IsActive"/>
    <set name="ChildLocales" inverse="true"><key column="ParentLocaleId"/><one-to-many class="Locale"/></set>
  </class>

  <class name="Tag" table="`Tag`">
    <id name="TagId" column="TagId"><generator class="identity"/></id>
    <property name="TagText"/>
    <property name="CreateDate" type="UtcDateTime"/>
  </class>

  <class name="ImageAsset" table="`ImageAsset`">
    <id name="ImageAssetId" column="ImageAssetId"><generator class="identity"/></id>
    <property name="FileName"/>
    <property name="FileNameOnDisk" type="AnsiString"/>
    <property name="FileExtension"/>
    <property name="VerificationToken" type="AnsiString"/>
    <property name="WidthInPixels"/>
    <property name="HeightInPixels"/>
    <property name="DefaultAnchorLocation" column="ImageCropAnchorLocationId"/>
    <property name="Title"/>
    <property name="FileSizeInBytes"/>
    <property name="FileUpdateDate" type="UtcDateTime"/>
    <property name="CreateDate" type="UtcDateTime"/>
    <property name="CreatorId"/>
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false"/>
    <property name="UpdateDate" type="UtcDateTime"/>
    <property name="UpdaterId"/>
    <many-to-one name="Updater" column="UpdaterId" insert="false" update="false"/>
    <set name="ImageAssetGroupItems" inverse="true"><key column="ImageAssetId"/><one-to-many class="ImageAssetGroupItem"/></set>
    <set name="ImageAssetTags" inverse="true"><key column="ImageAssetId"/><one-to-many class="ImageAssetTag"/></set>
  </class>

  <class name="ImageAssetTag" table="`ImageAssetTag`">
    <composite-id>
      <key-property name="ImageAssetId" column="ImageAssetId"/>
      <key-property name="TagId" column="TagId"/>
    </composite-id>
    <many-to-one name="ImageAsset" column="ImageAssetId" insert="false" update="false"/>
    <many-to-one name="Tag" column="TagId" insert="false" update="false"/>
    <property name="CreateDate" type="UtcDateTime"/>
    <property name="CreatorId"/>
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false"/>
  </class>

  <class name="ImageAssetGroup" table="`ImageAssetGroup`">
    <id name="ImageAssetGroupId" column="ImageAssetGroupId"><generator class="identity"/></id>
    <property name="GroupName"/>
    <property name="ParentImageAssetGroupId"/>
    <many-to-one name="ParentImageAssetGroup" column="ParentImageAssetGroupId" insert="false" update="false"/>
    <property name="CreateDate" type="UtcDateTime"/>
    <property name="CreatorId"/>
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false"/>
    <set name="ImageAssetGroupItems" inverse="true"><key column="ImageAssetGroupId"/><one-to-many class="ImageAssetGroupItem"/></set>
    <set name="ChildImageAssetGroups" inverse="true"><key column="ParentImageAssetGroupId"/><one-to-many class="ImageAssetGroup"/></set>
  </class>

  <class name="ImageAssetGroupItem" table="`ImageAssetGroupItem`">
    <composite-id>
      <key-property name="ImageAssetId" column="ImageAssetId"/>
      <key-property name="ImageAssetGroupId" column="ImageAssetGroupId"/>
    </composite-id>
    <many-to-one name="ImageAsset" column="ImageAssetId" insert="false" update="false"/>
    <many-to-one name="ImageAssetGroup" column="ImageAssetGroupId" insert="false" update="false"/>
    <property name="Ordering"/>
    <property name="CreateDate" type="UtcDateTime"/>
    <property name="CreatorId"/>
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false"/>
  </class>

  <class name="PageDirectory" table="`PageDirectory`">
    <id name="PageDirectoryId" column="PageDirectoryId"><generator class="identity"/></id>
    <property name="ParentPageDirectoryId"/>
    <many-to-one name="ParentPageDirectory" column="ParentPageDirectoryId" insert="false" update="false"/>
    <property name="Name"/>
    <property name="UrlPath"/>
    <property name="AccessRuleViolationActionId"/>
    <property name="UserAreaCodeForSignInRedirect" type="AnsiString"/>
    <many-to-one name="UserAreaForSignInRedirect" column="UserAreaCodeForSignInRedirect" insert="false" update="false"/>
    <property name="CreateDate" type="UtcDateTime"/>
    <property name="CreatorId"/>
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false"/>
    <one-to-one name="PageDirectoryPath" class="PageDirectoryPath"/>
    <set name="Pages" inverse="true"><key column="PageDirectoryId"/><one-to-many class="Page"/></set>
    <set name="ChildPageDirectories" inverse="true"><key column="ParentPageDirectoryId"/><one-to-many class="PageDirectory"/></set>
    <set name="PageDirectoryLocales" inverse="true"><key column="PageDirectoryId"/><one-to-many class="PageDirectoryLocale"/></set>
    <set name="AccessRules" inverse="true"><key column="PageDirectoryId"/><one-to-many class="PageDirectoryAccessRule"/></set>
    <set name="AncestorPageDirectories" inverse="true"><key column="DescendantPageDirectoryId"/><one-to-many class="PageDirectoryClosure"/></set>
    <set name="DescendantPageDirectories" inverse="true"><key column="AncestorPageDirectoryId"/><one-to-many class="PageDirectoryClosure"/></set>
  </class>

  <class name="PageDirectoryClosure" table="`PageDirectoryClosure`">
    <composite-id>
      <key-property name="AncestorPageDirectoryId" column="AncestorPageDirectoryId"/>
      <key-property name="DescendantPageDirectoryId" column="DescendantPageDirectoryId"/>
    </composite-id>
    <many-to-one name="AncestorPageDirectory" column="AncestorPageDirectoryId" insert="false" update="false"/>
    <many-to-one name="DescendantPageDirectory" column="DescendantPageDirectoryId" insert="false" update="false"/>
    <property name="Distance"/>
  </class>

  <class name="PageDirectoryPath" table="`PageDirectoryPath`">
    <id name="PageDirectoryId" column="PageDirectoryId"><generator class="assigned"/></id>
    <many-to-one name="PageDirectory" column="PageDirectoryId" insert="false" update="false"/>
    <property name="Depth"/>
    <property name="FullUrlPath" type="StringClob"/>
  </class>

  <class name="PageDirectoryLocale" table="`PageDirectoryLocale`">
    <id name="PageDirectoryLocaleId" column="PageDirectoryLocaleId"><generator class="identity"/></id>
    <property name="PageDirectoryId"/>
    <many-to-one name="PageDirectory" column="PageDirectoryId" insert="false" update="false"/>
    <property name="LocaleId"/>
    <many-to-one name="Locale" column="LocaleId" insert="false" update="false"/>
    <property name="UrlPath"/>
    <property name="CreateDate" type="UtcDateTime"/>
    <property name="CreatorId"/>
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false"/>
  </class>

  <class name="PageDirectoryAccessRule" table="`PageDirectoryAccessRule`">
    <id name="PageDirectoryAccessRuleId" column="PageDirectoryAccessRuleId"><generator class="identity"/></id>
    <property name="PageDirectoryId"/>
    <many-to-one name="PageDirectory" column="PageDirectoryId" insert="false" update="false"/>
    <property name="UserAreaCode" type="AnsiString"/>
    <many-to-one name="UserArea" column="UserAreaCode" insert="false" update="false"/>
    <property name="RoleId"/>
    <many-to-one name="Role" column="RoleId" insert="false" update="false"/>
    <property name="CreateDate" type="UtcDateTime"/>
    <property name="CreatorId"/>
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false"/>
  </class>

  <class name="PageTemplate" table="`PageTemplate`">
    <id name="PageTemplateId" column="PageTemplateId"><generator class="identity"/></id>
    <property name="PageTypeId"/>
    <property name="FileName"/>
    <property name="FullPath"/>
    <property name="Name"/>
    <property name="Description" type="StringClob"/>
    <property name="CustomEntityDefinitionCode" type="AnsiString"/>
    <property name="CustomEntityModelType"/>
    <property name="IsArchived"/>
    <property name="CreateDate" type="UtcDateTime"/>
    <property name="UpdateDate" type="UtcDateTime"/>
    <set name="PageTemplateRegions" inverse="true"><key column="PageTemplateId"/><one-to-many class="PageTemplateRegion"/></set>
    <set name="PageVersions" inverse="true"><key column="PageTemplateId"/><one-to-many class="PageVersion"/></set>
  </class>

  <class name="PageTemplateRegion" table="`PageTemplateRegion`">
    <id name="PageTemplateRegionId" column="PageTemplateRegionId"><generator class="identity"/></id>
    <property name="PageTemplateId"/>
    <many-to-one name="PageTemplate" column="PageTemplateId" insert="false" update="false"/>
    <property name="Name"/>
    <property name="IsCustomEntityRegion"/>
    <property name="CreateDate" type="UtcDateTime"/>
    <property name="UpdateDate" type="UtcDateTime"/>
    <set name="PageVersionBlocks" inverse="true"><key column="PageTemplateRegionId"/><one-to-many class="PageVersionBlock"/></set>
  </class>

  <class name="PageBlockType" table="`PageBlockType`">
    <id name="PageBlockTypeId" column="PageBlockTypeId"><generator class="identity"/></id>
    <property name="Name"/>
    <property name="Description" type="StringClob"/>
    <property name="FileName"/>
    <property name="IsArchived"/>
    <property name="CreateDate" type="UtcDateTime"/>
    <property name="UpdateDate" type="UtcDateTime"/>
    <set name="PageBlockTemplates" inverse="true"><key column="PageBlockTypeId"/><one-to-many class="PageBlockTypeTemplate"/></set>
    <set name="PageVersionBlocks" inverse="true"><key column="PageBlockTypeId"/><one-to-many class="PageVersionBlock"/></set>
  </class>

  <class name="PageBlockTypeTemplate" table="`PageBlockTypeTemplate`">
    <id name="PageBlockTypeTemplateId" column="PageBlockTypeTemplateId"><generator class="identity"/></id>
    <property name="PageBlockTypeId"/>
    <many-to-one name="PageBlockType" column="PageBlockTypeId" insert="false" update="false"/>
    <property name="Name"/>
    <property name="Description" type="StringClob"/>
    <property name="FileName"/>
    <property name="CreateDate" type="UtcDateTime"/>
  </class>

  <class name="Page" table="`Page`">
    <id name="PageId" column="PageId"><generator class="identity"/></id>
    <property name="PageDirectoryId"/>
    <many-to-one name="PageDirectory" column="PageDirectoryId" insert="false" update="false"/>
    <property name="LocaleId"/>
    <many-to-one name="Locale" column="LocaleId" insert="false" update="false"/>
    <property name="UrlPath"/>
    <property name="PageTypeId"/>
    <property name="CustomEntityDefinitionCode" type="AnsiString"/>
    <property name="PublishStatusCode" type="AnsiString"/>
    <property name="PublishDate" type="UtcDateTime"/>
    <property name="LastPublishDate" type="UtcDateTime"/>
    <property name="AccessRuleViolationActionId"/>
    <property name="UserAreaCodeForSignInRedirect" type="AnsiString"/>
    <many-to-one name="UserAreaForSignInRedirect" column="UserAreaCodeForSignInRedirect" insert="false" update="false"/>
    <property name="CreateDate" type="UtcDateTime"/>
    <property name="CreatorId"/>
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false"/>
    <set name="PageGroupItems" inverse="true"><key column="PageId"/><one-to-many class="PageGroupItem"/></set>
    <set name="PageTags" inverse="true"><key column="PageId"/><one-to-many class="PageTag"/></set>
    <set name="PageVersions" inverse="true"><key column="PageId"/><one-to-many class="PageVersion"/></set>
    <set name="PagePublishStatusQueries" inverse="true"><key column="PageId"/><one-to-many class="PagePublishStatusQuery"/></set>
    <set name="AccessRules" inverse="true"><key column="PageId"/><one-to-many class="PageAccessRule"/></set>
  </class>

  <class name="PageTag" table="`PageTag`">
    <composite-id>
      <key-property name="PageId" column="PageId"/>
      <key-property name="TagId" column="TagId"/>
    </composite-id>
    <many-to-one name="Page" column="PageId" insert="false" update="false"/>
    <many-to-one name="Tag" column="TagId" insert="false" update="false"/>
    <property name="CreateDate" type="UtcDateTime"/>
    <property name="CreatorId"/>
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false"/>
  </class>

  <class name="PageGroup" table="`PageGroup`">
    <id name="PageGroupId" column="PageGroupId"><generator class="identity"/></id>
    <property name="GroupName"/>
    <property name="ParentGroupId" column="ParentPageGroupId"/>
    <many-to-one name="ParentPageGroup" column="ParentPageGroupId" insert="false" update="false"/>
    <property name="CreateDate" type="UtcDateTime"/>
    <property name="CreatorId"/>
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false"/>
    <set name="PageGroupItems" inverse="true"><key column="PageGroupId"/><one-to-many class="PageGroupItem"/></set>
    <set name="ChildPageGroups" inverse="true"><key column="ParentPageGroupId"/><one-to-many class="PageGroup"/></set>
  </class>

  <class name="PageGroupItem" table="`PageGroupItem`">
    <composite-id>
      <key-property name="PageId" column="PageId"/>
      <key-property name="PageGroupId" column="PageGroupId"/>
    </composite-id>
    <many-to-one name="Page" column="PageId" insert="false" update="false"/>
    <many-to-one name="PageGroup" column="PageGroupId" insert="false" update="false"/>
    <property name="Ordering"/>
    <property name="CreateDate" type="UtcDateTime"/>
    <property name="CreatorId"/>
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false"/>
  </class>

  <class name="PageAccessRule" table="`PageAccessRule`">
    <id name="PageAccessRuleId" column="PageAccessRuleId"><generator class="identity"/></id>
    <property name="PageId"/>
    <many-to-one name="Page" column="PageId" insert="false" update="false"/>
    <property name="UserAreaCode" type="AnsiString"/>
    <many-to-one name="UserArea" column="UserAreaCode" insert="false" update="false"/>
    <property name="RoleId"/>
    <many-to-one name="Role" column="RoleId" insert="false" update="false"/>
    <property name="CreateDate" type="UtcDateTime"/>
    <property name="CreatorId"/>
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false"/>
  </class>

  <class name="PageVersion" table="`PageVersion`">
    <id name="PageVersionId" column="PageVersionId"><generator class="identity"/></id>
    <property name="PageId"/>
    <many-to-one name="Page" column="PageId" insert="false" update="false"/>
    <property name="PageTemplateId"/>
    <many-to-one name="PageTemplate" column="PageTemplateId" insert="false" update="false"/>
    <property name="DisplayVersion"/>
    <property name="Title"/>
    <property name="MetaDescription"/>
    <property name="WorkFlowStatusId"/>
    <property name="ExcludeFromSitemap"/>
    <property name="OpenGraphTitle"/>
    <property name="OpenGraphDescription" type="StringClob"/>
    <property name="OpenGraphImageId"/>
    <many-to-one name="OpenGraphImageAsset" column="OpenGraphImageId" insert="false" update="false"/>
    <property name="CreateDate" type="UtcDateTime"/>
    <property name="CreatorId"/>
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false"/>
    <set name="PagePublishStatusQueries" inverse="true"><key column="PageVersionId"/><one-to-many class="PagePublishStatusQuery"/></set>
    <set name="PageVersionBlocks" inverse="true"><key column="PageVersionId"/><one-to-many class="PageVersionBlock"/></set>
  </class>

  <class name="PageVersionBlock" table="`PageVersionBlock`">
    <id name="PageVersionBlockId" column="PageVersionBlockId"><generator class="identity"/></id>
    <property name="PageVersionId"/>
    <many-to-one name="PageVersion" column="PageVersionId" insert="false" update="false"/>
    <property name="PageTemplateRegionId"/>
    <many-to-one name="PageTemplateRegion" column="PageTemplateRegionId" insert="false" update="false"/>
    <property name="PageBlockTypeId"/>
    <many-to-one name="PageBlockType" column="PageBlockTypeId" insert="false" update="false"/>
    <property name="SerializedData" type="StringClob"/>
    <property name="Ordering"/>
    <property name="PageBlockTypeTemplateId"/>
    <many-to-one name="PageBlockTypeTemplate" column="PageBlockTypeTemplateId" insert="false" update="false"/>
    <property name="CreateDate" type="UtcDateTime"/>
    <property name="CreatorId"/>
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false"/>
    <property name="UpdateDate"/>
  </class>

  <class name="PagePublishStatusQuery" table="`PagePublishStatusQuery`">
    <composite-id>
      <key-property name="PageId" column="PageId"/>
      <key-property name="PublishStatusQueryId" column="PublishStatusQueryId"/>
    </composite-id>
    <property name="PageVersionId"/>
    <many-to-one name="Page" column="PageId" insert="false" update="false"/>
    <many-to-one name="PageVersion" column="PageVersionId" insert="false" update="false"/>
  </class>

</hibernate-mapping>
```

FILE: AuthenticateUserCredentials.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class AuthenticateUserCredentialsQuery
{
    public static IQuery AuthenticateUserCredentials(ISession session, string userAreaCode, string uniqueUsername)
    {
        const string hql = "select u from User u where u.UserAreaCode = :userAreaCode and u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null and u.UniqueUsername = :uniqueUsername";
        return session.CreateQuery(hql)
            .SetAnsiString("userAreaCode", userAreaCode)
            .SetString("uniqueUsername", uniqueUsername)
            .SetMaxResults(1);
    }
}
```

FILE: AuthenticateUserCredentials.hql | HqlQuery
```hql
select u from User u where u.UserAreaCode = :userAreaCode and u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null and u.UniqueUsername = :uniqueUsername
```

FILE: GetAllActiveLocales.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllActiveLocalesQuery
{
    public static IQuery GetAllActiveLocales(ISession session)
    {
        const string hql = "select l from Locale l where l.IsActive = true order by l.LocaleName";
        return session.CreateQuery(hql)
            .SetReadOnly(true);
    }
}
```

FILE: GetAllActiveLocales.hql | HqlQuery
```hql
select l from Locale l where l.IsActive = true order by l.LocaleName
```

FILE: GetAllPageBlockTypeSummaries.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Cofoundry.Domain.Data;

public static class GetAllPageBlockTypeSummariesQuery
{
    public static IQuery GetAllPageBlockTypeSummaries(ISession session)
    {
        const string hql = "select t from PageBlockType t left join fetch t.PageBlockTemplates where t.IsArchived = false order by t.Name, t.PageBlockTypeId";
        return session.CreateQuery(hql)
            .SetReadOnly(true)
            .SetResultTransformer(Transformers.DistinctRootEntity);
    }
}
```

FILE: GetAllPageBlockTypeSummaries.hql | HqlQuery
```hql
select t from PageBlockType t left join fetch t.PageBlockTemplates where t.IsArchived = false order by t.Name, t.PageBlockTypeId
```

FILE: GetAllPageDirectoryRoutes.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Cofoundry.Domain.Data;

public static class GetAllPageDirectoryRoutesQuery
{
    public static IQuery GetAllPageDirectoryRoutes(ISession session)
    {
        const string hql = "select d from PageDirectory d left join fetch d.AccessRules left join fetch d.PageDirectoryLocales left join fetch d.PageDirectoryPath order by d.PageDirectoryId";
        return session.CreateQuery(hql)
            .SetReadOnly(true)
            .SetResultTransformer(Transformers.DistinctRootEntity);
    }
}
```

FILE: GetAllPageDirectoryRoutes.hql | HqlQuery
```hql
select d from PageDirectory d left join fetch d.AccessRules left join fetch d.PageDirectoryLocales left join fetch d.PageDirectoryPath order by d.PageDirectoryId
```

FILE: GetAllPageGroupMicroSummaries.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupMicroSummariesQuery
{
    public static IQuery GetAllPageGroupMicroSummaries(ISession session)
    {
        const string hql = "select g.GroupName as Name, g.PageGroupId as PageGroupId, g.ParentGroupId as ParentGroupId from PageGroup g order by g.GroupName";
        return session.CreateQuery(hql);
    }
}
```

FILE: GetAllPageGroupMicroSummaries.hql | HqlQuery
```hql
select g.GroupName as Name, g.PageGroupId as PageGroupId, g.ParentGroupId as ParentGroupId from PageGroup g order by g.GroupName
```

FILE: GetAllPageGroupSummaries.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupSummariesQuery
{
    public static IQuery GetAllPageGroupSummaries(ISession session)
    {
        const string hql = "select g, c, (select cast(count(*) as int) from PageGroupItem i where i.PageGroupId = g.PageGroupId) from PageGroup g inner join g.Creator c order by g.GroupName";
        return session.CreateQuery(hql)
            .SetReadOnly(true);
    }
}
```

FILE: GetAllPageGroupSummaries.hql | HqlQuery
```hql
select g, c, (select cast(count(*) as int) from PageGroupItem i where i.PageGroupId = g.PageGroupId) from PageGroup g inner join g.Creator c order by g.GroupName
```

FILE: GetAllPageTemplateMicroSummaries.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageTemplateMicroSummariesQuery
{
    public static IQuery GetAllPageTemplateMicroSummaries(ISession session)
    {
        const string hql = "select t from PageTemplate t where t.IsArchived = false order by t.FileName";
        return session.CreateQuery(hql)
            .SetReadOnly(true);
    }
}
```

FILE: GetAllPageTemplateMicroSummaries.hql | HqlQuery
```hql
select t from PageTemplate t where t.IsArchived = false order by t.FileName
```

FILE: GetPageAccessRuleSetDetailsByPageId_Execute.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageId_ExecuteQuery
{
    public static IQuery GetPageAccessRuleSetDetailsByPageId_Execute(ISession session, int PageId)
    {
        const string hql = "select p from Page p left join fetch p.AccessRules where p.PageId = :PageId";
        return session.CreateQuery(hql)
            .SetInt32("PageId", PageId)
            .SetReadOnly(true)
            .SetResultTransformer(Transformers.DistinctRootEntity);
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageId_Execute.hql | HqlQuery
```hql
select p from Page p left join fetch p.AccessRules where p.PageId = :PageId
```

FILE: GetPageAccessRuleSetDetailsByPageId_MapInheritedRules.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageId_MapInheritedRulesQuery
{
    public static IQuery GetPageAccessRuleSetDetailsByPageId_MapInheritedRules(ISession session, int PageDirectoryId)
    {
        const string hql = "select c from PageDirectoryClosure c inner join fetch c.AncestorPageDirectory a left join fetch a.AccessRules left join fetch a.PageDirectoryPath where c.DescendantPageDirectoryId = :PageDirectoryId and exists (select r.PageDirectoryAccessRuleId from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId) order by c.Distance desc, c.AncestorPageDirectoryId, c.DescendantPageDirectoryId";
        return session.CreateQuery(hql)
            .SetInt32("PageDirectoryId", PageDirectoryId)
            .SetReadOnly(true)
            .SetResultTransformer(Transformers.DistinctRootEntity);
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageId_MapInheritedRules.hql | HqlQuery
```hql
select c from PageDirectoryClosure c inner join fetch c.AncestorPageDirectory a left join fetch a.AccessRules left join fetch a.PageDirectoryPath where c.DescendantPageDirectoryId = :PageDirectoryId and exists (select r.PageDirectoryAccessRuleId from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId) order by c.Distance desc, c.AncestorPageDirectoryId, c.DescendantPageDirectoryId
```

FILE: GetPageDetailsById.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Cofoundry.Domain.Data;

public static class GetPageDetailsByIdQuery
{
    public static IQuery GetPageDetailsById(ISession session, int id)
    {
        const string hql = "select v from PageVersion v inner join fetch v.Creator inner join fetch v.PageTemplate t inner join fetch v.Page p inner join fetch p.Creator left join fetch p.PageTags pt left join fetch pt.Tag left join fetch v.OpenGraphImageAsset i left join fetch i.Creator where t.IsArchived = false and v.PageId = :id order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc, case when v.WorkFlowStatusId = 4 then 1 else 0 end desc, v.CreateDate desc";
        return session.CreateQuery(hql)
            .SetInt32("id", id)
            .SetReadOnly(true)
            .SetResultTransformer(Transformers.DistinctRootEntity)
            .SetMaxResults(1);
    }
}
```

FILE: GetPageDetailsById.hql | HqlQuery
```hql
select v from PageVersion v inner join fetch v.Creator inner join fetch v.PageTemplate t inner join fetch v.Page p inner join fetch p.Creator left join fetch p.PageTags pt left join fetch pt.Tag left join fetch v.OpenGraphImageAsset i left join fetch i.Creator where t.IsArchived = false and v.PageId = :id order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc, case when v.WorkFlowStatusId = 4 then 1 else 0 end desc, v.CreateDate desc
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId_Execute.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryId_ExecuteQuery
{
    public static IQuery GetPageDirectoryAccessDetailsByPageDirectoryId_Execute(ISession session, int PageDirectoryId)
    {
        const string hql = "select d from PageDirectory d left join fetch d.AccessRules left join fetch d.PageDirectoryPath where d.PageDirectoryId = :PageDirectoryId";
        return session.CreateQuery(hql)
            .SetInt32("PageDirectoryId", PageDirectoryId)
            .SetReadOnly(true)
            .SetResultTransformer(Transformers.DistinctRootEntity);
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId_Execute.hql | HqlQuery
```hql
select d from PageDirectory d left join fetch d.AccessRules left join fetch d.PageDirectoryPath where d.PageDirectoryId = :PageDirectoryId
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId_MapInheritedRules.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryId_MapInheritedRulesQuery
{
    public static IQuery GetPageDirectoryAccessDetailsByPageDirectoryId_MapInheritedRules(ISession session, int PageDirectoryId)
    {
        const string hql = "select c from PageDirectoryClosure c inner join fetch c.AncestorPageDirectory a left join fetch a.AccessRules left join fetch a.PageDirectoryPath where c.DescendantPageDirectoryId = :PageDirectoryId and c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId and exists (select r.PageDirectoryAccessRuleId from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId) order by c.Distance desc, c.AncestorPageDirectoryId, c.DescendantPageDirectoryId";
        return session.CreateQuery(hql)
            .SetInt32("PageDirectoryId", PageDirectoryId)
            .SetReadOnly(true)
            .SetResultTransformer(Transformers.DistinctRootEntity);
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId_MapInheritedRules.hql | HqlQuery
```hql
select c from PageDirectoryClosure c inner join fetch c.AncestorPageDirectory a left join fetch a.AccessRules left join fetch a.PageDirectoryPath where c.DescendantPageDirectoryId = :PageDirectoryId and c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId and exists (select r.PageDirectoryAccessRuleId from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId) order by c.Distance desc, c.AncestorPageDirectoryId, c.DescendantPageDirectoryId
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRange.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryEntityMicroSummariesByIdRangeQuery
{
    public static IQuery GetPageDirectoryEntityMicroSummariesByIdRange(ISession session, IEnumerable<int> PageDirectoryIds)
    {
        const string hql = "select d.PageDirectoryId as RootEntityId, coalesce(d.Name, d.UrlPath) as RootEntityTitle from PageDirectory d where :hasIds = 1 and d.PageDirectoryId in (:PageDirectoryIds)";
        var ids = PageDirectoryIds.Distinct().ToArray();
        var hasIds = ids.Length > 0;
        return session.CreateQuery(hql)
            .SetInt32("hasIds", hasIds ? 1 : 0)
            .SetParameterList("PageDirectoryIds", hasIds ? ids : new[] { 0 }, NHibernateUtil.Int32);
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRange.hql | HqlQuery
```hql
select d.PageDirectoryId as RootEntityId, coalesce(d.Name, d.UrlPath) as RootEntityTitle from PageDirectory d where :hasIds = 1 and d.PageDirectoryId in (:PageDirectoryIds)
```

FILE: GetPageDirectoryTree.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryTreeQuery
{
    public static IQuery GetPageDirectoryTree(ISession session)
    {
        const string hql = "select c, d, (select cast(count(*) as int) from Page p where p.PageDirectoryId = d.PageDirectoryId) from PageDirectory d inner join d.Creator c";
        return session.CreateQuery(hql)
            .SetReadOnly(true);
    }
}
```

FILE: GetPageDirectoryTree.hql | HqlQuery
```hql
select c, d, (select cast(count(*) as int) from Page p where p.PageDirectoryId = d.PageDirectoryId) from PageDirectory d inner join d.Creator c
```

FILE: GetPageRegionDetailsByPageVersionId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRegionDetailsByPageVersionIdQuery
{
    public static IQuery GetPageRegionDetailsByPageVersionId(ISession session, int PageVersionId)
    {
        const string hql = "select b from PageVersionBlock b inner join b.PageBlockType t where t.IsArchived = false and b.PageVersionId = :PageVersionId";
        return session.CreateQuery(hql)
            .SetInt32("PageVersionId", PageVersionId)
            .SetReadOnly(true);
    }
}
```

FILE: GetPageRegionDetailsByPageVersionId.hql | HqlQuery
```hql
select b from PageVersionBlock b inner join b.PageBlockType t where t.IsArchived = false and b.PageVersionId = :PageVersionId
```

FILE: GetPageRenderDetailsById_QueryPage.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsById_QueryPageQuery
{
    public static IQuery GetPageRenderDetailsById_QueryPage(ISession session, int PageId, int pageVersionId)
    {
        const string hql = "select v from PageVersion v inner join fetch v.Page left join fetch v.OpenGraphImageAsset inner join fetch v.PageTemplate t left join fetch t.PageTemplateRegions where t.IsArchived = false and v.PageId = :PageId and v.PageVersionId = :pageVersionId";
        return session.CreateQuery(hql)
            .SetInt32("PageId", PageId)
            .SetInt32("pageVersionId", pageVersionId)
            .SetReadOnly(true)
            .SetResultTransformer(Transformers.DistinctRootEntity)
            .SetMaxResults(1);
    }
}
```

FILE: GetPageRenderDetailsById_QueryPage.hql | HqlQuery
```hql
select v from PageVersion v inner join fetch v.Page left join fetch v.OpenGraphImageAsset inner join fetch v.PageTemplate t left join fetch t.PageTemplateRegions where t.IsArchived = false and v.PageId = :PageId and v.PageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsById_GetPageBlocks.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsById_GetPageBlocksQuery
{
    public static IQuery GetPageRenderDetailsById_GetPageBlocks(ISession session, int PageVersionId)
    {
        const string hql = "select b from PageVersionBlock b inner join b.PageBlockType t where t.IsArchived = false and b.PageVersionId = :PageVersionId";
        return session.CreateQuery(hql)
            .SetInt32("PageVersionId", PageVersionId)
            .SetReadOnly(true);
    }
}
```

FILE: GetPageRenderDetailsById_GetPageBlocks.hql | HqlQuery
```hql
select b from PageVersionBlock b inner join b.PageBlockType t where t.IsArchived = false and b.PageVersionId = :PageVersionId
```

FILE: GetPageRenderDetailsByIdRange.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdRangeQuery
{
    public static IQuery GetPageRenderDetailsByIdRange(ISession session, IEnumerable<int> versionIds)
    {
        const string hql = "select b from PageVersionBlock b inner join b.PageBlockType t where t.IsArchived = false and :hasIds = 1 and b.PageVersionId in (:versionIds)";
        var ids = versionIds.Distinct().ToArray();
        var hasIds = ids.Length > 0;
        return session.CreateQuery(hql)
            .SetInt32("hasIds", hasIds ? 1 : 0)
            .SetParameterList("versionIds", hasIds ? ids : new[] { 0 }, NHibernateUtil.Int32)
            .SetReadOnly(true);
    }
}
```

FILE: GetPageRenderDetailsByIdRange.hql | HqlQuery
```hql
select b from PageVersionBlock b inner join b.PageBlockType t where t.IsArchived = false and :hasIds = 1 and b.PageVersionId in (:versionIds)
```

FILE: GetPageRenderSummaryById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderSummaryByIdQuery
{
    public static IQuery GetPageRenderSummaryById(ISession session, int PageId, int pageVersionId)
    {
        const string hql = "select v from PageVersion v left join fetch v.OpenGraphImageAsset inner join v.PageTemplate t where t.IsArchived = false and v.PageId = :PageId and v.PageVersionId = :pageVersionId";
        return session.CreateQuery(hql)
            .SetInt32("PageId", PageId)
            .SetInt32("pageVersionId", pageVersionId)
            .SetReadOnly(true)
            .SetMaxResults(1);
    }
}
```

FILE: GetPageRenderSummaryById.hql | HqlQuery
```hql
select v from PageVersion v left join fetch v.OpenGraphImageAsset inner join v.PageTemplate t where t.IsArchived = false and v.PageId = :PageId and v.PageVersionId = :pageVersionId
```

FILE: GetPageRouteLookup_GetPages.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookup_GetPagesQuery
{
    public static IQuery GetPageRouteLookup_GetPages(ISession session)
    {
        const string hql = "select p from Page p left join fetch p.AccessRules order by p.PageId";
        return session.CreateQuery(hql)
            .SetReadOnly(true)
            .SetResultTransformer(Transformers.DistinctRootEntity);
    }
}
```

FILE: GetPageRouteLookup_GetPages.hql | HqlQuery
```hql
select p from Page p left join fetch p.AccessRules order by p.PageId
```

FILE: GetPageRouteLookup_GetPageVersions.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookup_GetPageVersionsQuery
{
    public static IQuery GetPageRouteLookup_GetPageVersions(ISession session)
    {
        const string hql = "select v.PageId as PageId, v.PageVersionId as PageVersionId, v.Title as Title, v.WorkFlowStatusId as WorkFlowStatusId, v.CreateDate as CreateDate, v.ExcludeFromSitemap as ExcludeFromSitemap, v.PageTemplateId as PageTemplateId from PageVersion v inner join v.PageTemplate t where t.IsArchived = false";
        return session.CreateQuery(hql);
    }
}
```

FILE: GetPageRouteLookup_GetPageVersions.hql | HqlQuery
```hql
select v.PageId as PageId, v.PageVersionId as PageVersionId, v.Title as Title, v.WorkFlowStatusId as WorkFlowStatusId, v.CreateDate as CreateDate, v.ExcludeFromSitemap as ExcludeFromSitemap, v.PageTemplateId as PageTemplateId from PageVersion v inner join v.PageTemplate t where t.IsArchived = false
```

FILE: GetPageRouteLookup_GetPageTemplates.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookup_GetPageTemplatesQuery
{
    public static IQuery GetPageRouteLookup_GetPageTemplates(ISession session)
    {
        const string hql = "select t.PageTemplateId as PageTemplateId, case when exists (select r.PageTemplateRegionId from PageTemplateRegion r where r.PageTemplateId = t.PageTemplateId and r.IsCustomEntityRegion = false) then true else false end as HasPageRegions, case when exists (select r2.PageTemplateRegionId from PageTemplateRegion r2 where r2.PageTemplateId = t.PageTemplateId and r2.IsCustomEntityRegion = true) then true else false end as HasCustomEntityRegions from PageTemplate t where t.IsArchived = false";
        return session.CreateQuery(hql);
    }
}
```

FILE: GetPageRouteLookup_GetPageTemplates.hql | HqlQuery
```hql
select t.PageTemplateId as PageTemplateId, case when exists (select r.PageTemplateRegionId from PageTemplateRegion r where r.PageTemplateId = t.PageTemplateId and r.IsCustomEntityRegion = false) then true else false end as HasPageRegions, case when exists (select r2.PageTemplateRegionId from PageTemplateRegion r2 where r2.PageTemplateId = t.PageTemplateId and r2.IsCustomEntityRegion = true) then true else false end as HasCustomEntityRegions from PageTemplate t where t.IsArchived = false
```

FILE: GetPageRouteLookup_GetAccessRules.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookup_GetAccessRulesQuery
{
    public static IQuery GetPageRouteLookup_GetAccessRules(ISession session)
    {
        const string hql = "select r from PageAccessRule r order by r.UserAreaCode, r.RoleId";
        return session.CreateQuery(hql)
            .SetReadOnly(true);
    }
}
```

FILE: GetPageRouteLookup_GetAccessRules.hql | HqlQuery
```hql
select r from PageAccessRule r order by r.UserAreaCode, r.RoleId
```

FILE: GetPageSummariesByIdRange.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageSummariesByIdRangeQuery
{
    public static IQuery GetPageSummariesByIdRange(ISession session, short publishStatusQueryId, IEnumerable<int> PageIds)
    {
        const string hql = "select p from PagePublishStatusQuery q inner join q.Page p inner join q.PageVersion v inner join v.PageTemplate t where q.PublishStatusQueryId = :publishStatusQueryId and t.IsArchived = false and :hasIds = 1 and q.PageId in (:PageIds)";
        var ids = PageIds.Distinct().ToArray();
        var hasIds = ids.Length > 0;
        return session.CreateQuery(hql)
            .SetInt16("publishStatusQueryId", publishStatusQueryId)
            .SetInt32("hasIds", hasIds ? 1 : 0)
            .SetParameterList("PageIds", hasIds ? ids : new[] { 0 }, NHibernateUtil.Int32)
            .SetReadOnly(true);
    }
}
```

FILE: GetPageSummariesByIdRange.hql | HqlQuery
```hql
select p from PagePublishStatusQuery q inner join q.Page p inner join q.PageVersion v inner join v.PageTemplate t where q.PublishStatusQueryId = :publishStatusQueryId and t.IsArchived = false and :hasIds = 1 and q.PageId in (:PageIds)
```

FILE: GetPageTemplateDetailsById.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplateDetailsByIdQuery
{
    public static IQuery GetPageTemplateDetailsById(ISession session, int PageTemplateId)
    {
        const string hql = "select t from PageTemplate t left join fetch t.PageTemplateRegions where t.PageTemplateId = :PageTemplateId";
        return session.CreateQuery(hql)
            .SetInt32("PageTemplateId", PageTemplateId)
            .SetReadOnly(true)
            .SetResultTransformer(Transformers.DistinctRootEntity);
    }
}
```

FILE: GetPageTemplateDetailsById.hql | HqlQuery
```hql
select t from PageTemplate t left join fetch t.PageTemplateRegions where t.PageTemplateId = :PageTemplateId
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRange.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockEntityMicroSummariesByIdRangeQuery
{
    public static IQuery GetPageVersionBlockEntityMicroSummariesByIdRange(ISession session, IEnumerable<int> PageVersionBlockIds)
    {
        const string hql = "select b.PageVersionBlockId as ChildEntityId, v.PageId as RootEntityId, v.Title as RootEntityTitle, case when exists (select q.PageId from PagePublishStatusQuery q where q.PageVersionId = v.PageVersionId) then false else true end as IsPreviousVersion from PageVersionBlock b inner join b.PageBlockType t inner join b.PageVersion v where t.IsArchived = false and :hasIds = 1 and b.PageVersionBlockId in (:PageVersionBlockIds)";
        var ids = PageVersionBlockIds.Distinct().ToArray();
        var hasIds = ids.Length > 0;
        return session.CreateQuery(hql)
            .SetInt32("hasIds", hasIds ? 1 : 0)
            .SetParameterList("PageVersionBlockIds", hasIds ? ids : new[] { 0 }, NHibernateUtil.Int32);
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRange.hql | HqlQuery
```hql
select b.PageVersionBlockId as ChildEntityId, v.PageId as RootEntityId, v.Title as RootEntityTitle, case when exists (select q.PageId from PagePublishStatusQuery q where q.PageVersionId = v.PageVersionId) then false else true end as IsPreviousVersion from PageVersionBlock b inner join b.PageBlockType t inner join b.PageVersion v where t.IsArchived = false and :hasIds = 1 and b.PageVersionBlockId in (:PageVersionBlockIds)
```

FILE: GetPageVersionBlockRenderDetailsById_Execute.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsById_ExecuteQuery
{
    public static IQuery GetPageVersionBlockRenderDetailsById_Execute(ISession session, int pageVersionBlockId)
    {
        const string hql = "select b, t.FileName from PageVersionBlock b inner join b.PageBlockType t where t.IsArchived = false and b.PageVersionBlockId = :pageVersionBlockId";
        return session.CreateQuery(hql)
            .SetInt32("pageVersionBlockId", pageVersionBlockId)
            .SetReadOnly(true);
    }
}
```

FILE: GetPageVersionBlockRenderDetailsById_Execute.hql | HqlQuery
```hql
select b, t.FileName from PageVersionBlock b inner join b.PageBlockType t where t.IsArchived = false and b.PageVersionBlockId = :pageVersionBlockId
```

FILE: GetPageVersionBlockRenderDetailsById_GetOrderedBlockIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsById_GetOrderedBlockIdsQuery
{
    public static IQuery GetPageVersionBlockRenderDetailsById_GetOrderedBlockIds(ISession session, int PageVersionId, int PageTemplateRegionId)
    {
        const string hql = "select b.PageVersionBlockId from PageVersionBlock b inner join b.PageBlockType t where t.IsArchived = false and b.PageVersionId = :PageVersionId and b.PageTemplateRegionId = :PageTemplateRegionId order by b.Ordering";
        return session.CreateQuery(hql)
            .SetInt32("PageVersionId", PageVersionId)
            .SetInt32("PageTemplateRegionId", PageTemplateRegionId);
    }
}
```

FILE: GetPageVersionBlockRenderDetailsById_GetOrderedBlockIds.hql | HqlQuery
```hql
select b.PageVersionBlockId from PageVersionBlock b inner join b.PageBlockType t where t.IsArchived = false and b.PageVersionId = :PageVersionId and b.PageTemplateRegionId = :PageTemplateRegionId order by b.Ordering
```

FILE: GetPageVersionEntityMicroSummariesByIdRange.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionEntityMicroSummariesByIdRangeQuery
{
    public static IQuery GetPageVersionEntityMicroSummariesByIdRange(ISession session, IEnumerable<int> PageVersionIds)
    {
        const string hql = "select v.PageVersionId as ChildEntityId, v.PageId as RootEntityId, v.Title as RootEntityTitle, case when exists (select q.PageId from PagePublishStatusQuery q where q.PageVersionId = v.PageVersionId) then false else true end as IsPreviousVersion from PageVersion v where :hasIds = 1 and v.PageVersionId in (:PageVersionIds)";
        var ids = PageVersionIds.Distinct().ToArray();
        var hasIds = ids.Length > 0;
        return session.CreateQuery(hql)
            .SetInt32("hasIds", hasIds ? 1 : 0)
            .SetParameterList("PageVersionIds", hasIds ? ids : new[] { 0 }, NHibernateUtil.Int32);
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRange.hql | HqlQuery
```hql
select v.PageVersionId as ChildEntityId, v.PageId as RootEntityId, v.Title as RootEntityTitle, case when exists (select q.PageId from PagePublishStatusQuery q where q.PageVersionId = v.PageVersionId) then false else true end as IsPreviousVersion from PageVersion v where :hasIds = 1 and v.PageVersionId in (:PageVersionIds)
```

FILE: GetPageVersionSummariesByPageId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionSummariesByPageIdQuery
{
    public static IQuery GetPageVersionSummariesByPageId(ISession session, int id)
    {
        const string hql = "select v from PageVersion v inner join fetch v.Creator inner join fetch v.PageTemplate t left join fetch v.OpenGraphImageAsset where t.IsArchived = false and v.PageId = :id order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc, v.CreateDate desc";
        return session.CreateQuery(hql)
            .SetInt32("id", id)
            .SetReadOnly(true);
    }
}
```

FILE: GetPageVersionSummariesByPageId.hql | HqlQuery
```hql
select v from PageVersion v inner join fetch v.Creator inner join fetch v.PageTemplate t left join fetch v.OpenGraphImageAsset where t.IsArchived = false and v.PageId = :id order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc, v.CreateDate desc
```

FILE: GetRoleDetailsByRoleCode.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetRoleDetailsByRoleCodeQuery
{
    public static IQuery GetRoleDetailsByRoleCode(ISession session)
    {
        const string hql = "select r from Role r where r.RoleCode is not null";
        return session.CreateQuery(hql)
            .SetReadOnly(true);
    }
}
```

FILE: GetRoleDetailsByRoleCode.hql | HqlQuery
```hql
select r from Role r where r.RoleCode is not null
```

FILE: GetUpdateCurrentUserCommandById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUpdateCurrentUserCommandByIdQuery
{
    public static IQuery GetUpdateCurrentUserCommandById(ISession session, int userId)
    {
        const string hql = "select u.Email as Email, u.FirstName as FirstName, u.LastName as LastName from User u where u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null and u.UserId = :userId";
        return session.CreateQuery(hql)
            .SetInt32("userId", userId);
    }
}
```

FILE: GetUpdateCurrentUserCommandById.hql | HqlQuery
```hql
select u.Email as Email, u.FirstName as FirstName, u.LastName as LastName from User u where u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null and u.UserId = :userId
```

FILE: GetUpdatePageAccessRuleSetCommandById.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageAccessRuleSetCommandByIdQuery
{
    public static IQuery GetUpdatePageAccessRuleSetCommandById(ISession session, int Id)
    {
        const string hql = "select p from Page p left join fetch p.AccessRules where p.PageId = :Id";
        return session.CreateQuery(hql)
            .SetInt32("Id", Id)
            .SetReadOnly(true)
            .SetResultTransformer(Transformers.DistinctRootEntity);
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandById.hql | HqlQuery
```hql
select p from Page p left join fetch p.AccessRules where p.PageId = :Id
```

FILE: GetUpdatePageCommandById.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageCommandByIdQuery
{
    public static IQuery GetUpdatePageCommandById(ISession session, int Id)
    {
        const string hql = "select p from Page p left join fetch p.PageTags t left join fetch t.Tag where p.PageId = :Id";
        return session.CreateQuery(hql)
            .SetInt32("Id", Id)
            .SetReadOnly(true)
            .SetResultTransformer(Transformers.DistinctRootEntity);
    }
}
```

FILE: GetUpdatePageCommandById.hql | HqlQuery
```hql
select p from Page p left join fetch p.PageTags t left join fetch t.Tag where p.PageId = :Id
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandById.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery
{
    public static IQuery GetUpdatePageDirectoryAccessRuleSetCommandById(ISession session, int Id)
    {
        const string hql = "select d from PageDirectory d left join fetch d.AccessRules left join fetch d.PageDirectoryPath where d.PageDirectoryId = :Id";
        return session.CreateQuery(hql)
            .SetInt32("Id", Id)
            .SetReadOnly(true)
            .SetResultTransformer(Transformers.DistinctRootEntity);
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandById.hql | HqlQuery
```hql
select d from PageDirectory d left join fetch d.AccessRules left join fetch d.PageDirectoryPath where d.PageDirectoryId = :Id
```

FILE: GetUpdatePageDirectoryCommandById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryCommandByIdQuery
{
    public static IQuery GetUpdatePageDirectoryCommandById(ISession session, int Id)
    {
        const string hql = "select d from PageDirectory d left join fetch d.PageDirectoryPath where d.PageDirectoryId = :Id";
        return session.CreateQuery(hql)
            .SetInt32("Id", Id)
            .SetReadOnly(true);
    }
}
```

FILE: GetUpdatePageDirectoryCommandById.hql | HqlQuery
```hql
select d from PageDirectory d left join fetch d.PageDirectoryPath where d.PageDirectoryId = :Id
```

FILE: GetUpdatePageDraftVersionCommandById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDraftVersionCommandByIdQuery
{
    public static IQuery GetUpdatePageDraftVersionCommandById(ISession session, int Id, int draft)
    {
        const string hql = "select v.MetaDescription as MetaDescription, v.OpenGraphDescription as OpenGraphDescription, v.OpenGraphImageId as OpenGraphImageId, v.OpenGraphTitle as OpenGraphTitle, v.PageId as PageId, case when v.ExcludeFromSitemap = false then true else false end as ShowInSiteMap, v.Title as Title from PageVersion v inner join v.PageTemplate t where t.IsArchived = false and v.PageId = :Id and v.WorkFlowStatusId = :draft";
        return session.CreateQuery(hql)
            .SetInt32("Id", Id)
            .SetInt32("draft", draft);
    }
}
```

FILE: GetUpdatePageDraftVersionCommandById.hql | HqlQuery
```hql
select v.MetaDescription as MetaDescription, v.OpenGraphDescription as OpenGraphDescription, v.OpenGraphImageId as OpenGraphImageId, v.OpenGraphTitle as OpenGraphTitle, v.PageId as PageId, case when v.ExcludeFromSitemap = false then true else false end as ShowInSiteMap, v.Title as Title from PageVersion v inner join v.PageTemplate t where t.IsArchived = false and v.PageId = :Id and v.WorkFlowStatusId = :draft
```

FILE: GetUpdatePageVersionBlockCommandById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageVersionBlockCommandByIdQuery
{
    public static IQuery GetUpdatePageVersionBlockCommandById(ISession session, int Id)
    {
        const string hql = "select b, t.FileName from PageVersionBlock b inner join b.PageBlockType t where b.PageVersionBlockId = :Id";
        return session.CreateQuery(hql)
            .SetInt32("Id", Id)
            .SetReadOnly(true);
    }
}
```

FILE: GetUpdatePageVersionBlockCommandById.hql | HqlQuery
```hql
select b, t.FileName from PageVersionBlock b inner join b.PageBlockType t where b.PageVersionBlockId = :Id
```

FILE: GetUpdateUserCommandById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUpdateUserCommandByIdQuery
{
    public static IQuery GetUpdateUserCommandById(ISession session, int Id)
    {
        const string hql = "select u from User u where u.DeletedDate is null and u.IsSystemAccount = false and u.UserId = :Id";
        return session.CreateQuery(hql)
            .SetInt32("Id", Id)
            .SetReadOnly(true);
    }
}
```

FILE: GetUpdateUserCommandById.hql | HqlQuery
```hql
select u from User u where u.DeletedDate is null and u.IsSystemAccount = false and u.UserId = :Id
```

FILE: GetUserDetailsById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserDetailsByIdQuery
{
    public static IQuery GetUserDetailsById(ISession session, int UserId)
    {
        const string hql = "select u from User u left join fetch u.Creator inner join fetch u.Role where u.UserId = :UserId";
        return session.CreateQuery(hql)
            .SetInt32("UserId", UserId)
            .SetReadOnly(true);
    }
}
```

FILE: GetUserDetailsById.hql | HqlQuery
```hql
select u from User u left join fetch u.Creator inner join fetch u.Role where u.UserId = :UserId
```

FILE: GetUserMicroSummaryByEmail.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByEmailQuery
{
    public static IQuery GetUserMicroSummaryByEmail(ISession session, string UserAreaCode, string email)
    {
        const string hql = "select u from User u where u.UserAreaCode = :UserAreaCode and u.Email = :email";
        return session.CreateQuery(hql)
            .SetAnsiString("UserAreaCode", UserAreaCode)
            .SetString("email", email)
            .SetReadOnly(true);
    }
}
```

FILE: GetUserMicroSummaryByEmail.hql | HqlQuery
```hql
select u from User u where u.UserAreaCode = :UserAreaCode and u.Email = :email
```

FILE: GetUserMicroSummaryById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByIdQuery
{
    public static IQuery GetUserMicroSummaryById(ISession session, int UserId)
    {
        const string hql = "select u from User u where u.UserId = :UserId";
        return session.CreateQuery(hql)
            .SetInt32("UserId", UserId)
            .SetReadOnly(true);
    }
}
```

FILE: GetUserMicroSummaryById.hql | HqlQuery
```hql
select u from User u where u.UserId = :UserId
```

FILE: GetUserMicroSummaryByUsername.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByUsernameQuery
{
    public static IQuery GetUserMicroSummaryByUsername(ISession session, string UserAreaCode, string uniqueUsername)
    {
        const string hql = "select u from User u where u.UserAreaCode = :UserAreaCode and u.UniqueUsername = :uniqueUsername";
        return session.CreateQuery(hql)
            .SetAnsiString("UserAreaCode", UserAreaCode)
            .SetString("uniqueUsername", uniqueUsername)
            .SetReadOnly(true);
    }
}
```

FILE: GetUserMicroSummaryByUsername.hql | HqlQuery
```hql
select u from User u where u.UserAreaCode = :UserAreaCode and u.UniqueUsername = :uniqueUsername
```

FILE: GetUserSummaryById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserSummaryByIdQuery
{
    public static IQuery GetUserSummaryById(ISession session, int UserId)
    {
        const string hql = "select u from User u inner join fetch u.Role left join fetch u.Creator where u.UserId = :UserId";
        return session.CreateQuery(hql)
            .SetInt32("UserId", UserId)
            .SetReadOnly(true);
    }
}
```

FILE: GetUserSummaryById.hql | HqlQuery
```hql
select u from User u inner join fetch u.Role left join fetch u.Creator where u.UserId = :UserId
```

FILE: ValidateUserAccountVerificationByEmail.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class ValidateUserAccountVerificationByEmailQuery
{
    public static IQuery ValidateUserAccountVerificationByEmail(ISession session, int userId)
    {
        const string hql = "select u.Email from User u where u.UserId = :userId";
        return session.CreateQuery(hql)
            .SetInt32("userId", userId);
    }
}
```

FILE: ValidateUserAccountVerificationByEmail.hql | HqlQuery
```hql
select u.Email from User u where u.UserId = :userId
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached by the interface that carries the user's e-mail address; it was ignored and is not repeated here.",
    "An environment block in the system prompt (working directory, platform, shell, OS version, current date, model name); ignored except for the model name reported above."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of NHibernate 5.7 and is untested.",
    "Query names: the input does not name its queries. Each query method is named after its handler class without the 'QueryHandler' suffix; where a handler holds several active queries, the source method name (without 'Async') is appended after an underscore, e.g. GetPageRouteLookup_GetPages. The static class is the method name plus 'Query', and the files are <MethodName>.cs and <MethodName>.hql.",
    "Parameter names: a captured local or method parameter keeps its name (userAreaCode, uniqueUsername, id, pageVersionId, userId, draft, publishStatusQueryId, email, versionIds, pageVersionBlockId); a captured member access such as query.PageId or dbPage.PageDirectoryId uses the member name exactly as written (PageId, PageDirectoryId, Id, UserId, PageIds, ...). Parameters are in order of first appearance in the query.",
    "Queries that are commented out in the input (those built on FilterActive / FilterByStatus and similar unavailable extension methods, and the page-count query of GetPageTemplateDetailsById) are not translated. Handlers without any direct query have no query file.",
    "FirstOrDefault is translated with SetMaxResults(1). SingleOrDefault is left unlimited, on the assumption that the source data yields at most one row. The paging of ToPagedResultAsync is not applied, so GetPageVersionSummariesByPageId returns the whole ordered set.",
    "Include / ThenInclude become HQL join fetch. Collections are mapped as inverse sets (ICollection<T> properties initialised with HashSet<T>) so that several collections can be fetched in one query. Queries that fetch a collection use Transformers.DistinctRootEntity to return each root once, and add the root key as a last ORDER BY column, as EF Core does. Where such a query is also limited to one row, NHibernate applies the limit in memory.",
    "Projections into DTOs or anonymous types return object[] rows (or a single scalar) in the order of the source initialiser, with HQL aliases named after the target members. Count() is returned as Int32 through cast(count(*) as int). Any() and negated booleans are returned as Boolean through case expressions.",
    "definition.Name and definition.EntityDefinitionCode in the three *EntityMicroSummariesByIdRange projections are client-side constants that never reach SQL. They are neither method parameters nor returned columns, so those rows have fewer columns than the EF objects have fields.",
    "WorkFlowStatus.Draft = 1 and WorkFlowStatus.Published = 4 are assumed from knowledge of Cofoundry (the enum is not in the input) and are inlined as literals where the source inlines the enum constant.",
    "ToDictionaryAsync is client-side: GetRoleDetailsByRoleCode returns the Role entities whose RoleCode is not null.",
    "In GetPageSummariesByIdRange the Include(Page).ThenInclude(Creator) is ignored by EF Core because the query projects p.Page, so Creator is not fetched (it stays a lazy proxy).",
    "Id-list parameters are IEnumerable<int>. An empty list would make NHibernate emit invalid SQL, so those queries carry an internal HQL parameter :hasIds (not a method parameter) and a dummy list element, and return no rows for an empty list, as EF does.",
    "CreateAuditableMappingHelper and UpdateAuditableMappingHelper are not in the input. They are assumed to map the Creator/Updater foreign keys and to mark CreateDate/UpdateDate as UTC. Properties with IsUtc() (explicit or via these helpers) use the UtcDateTime type; User.AccountVerifiedDate and PageVersionBlock.UpdateDate use plain DateTime.",
    "char/varchar columns are mapped as AnsiString and nvarchar(max) columns as StringClob. UserAreaCode parameters are bound with SetAnsiString and other strings with SetString, without lengths, so that values are not truncated.",
    "Each foreign key is mapped twice, as in the EF model: the scalar property is the column owner and the many-to-one navigation is insert=\"false\" update=\"false\". The composite-key tables use an embedded composite-id of key-properties, and those classes override Equals and GetHashCode.",
    "PageDirectory.PageDirectoryPath is a shared-primary-key one-to-one that may be absent, so NHibernate cannot load it lazily. Queries whose root is PageDirectory fetch it as well to avoid one extra select per directory; GetPageDirectoryTree does not, and incurs those extra selects.",
    "Interfaces (ICreateAuditable, IEntityAccessRule, ...), [Obsolete] attributes and the throwing navigation getters are dropped; navigations are plain virtual auto-properties. Self-contained helper methods are kept as virtual. Role.IsAnonymousRole and Role.IsSuperAdminRole are dropped because they depend on types outside the input.",
    "Non-nullable CLR properties over nullable columns (User.IsSystemAccount, PageDirectory.AccessRuleViolationActionId) are kept as in the input; like EF, the mapping assumes those columns hold no NULL in the rows read.",
    "SettingMap, RewriteRuleMap and MapCofoundryContent referenced by CofoundryDbContext are not in the input and are not mapped. HasTrigger declarations have no NHibernate counterpart for read-only use and are omitted.",
    "The schema is written as schema=\"`{{schema}}`\" on the mapping root (backticks so that NHibernate quotes it), and every table name is quoted the same way, which covers the reserved word User. Column names are unquoted because none is a T-SQL reserved word.",
    "AsNoTracking is mirrored with SetReadOnly(true) on entity-returning queries. The one tracked query (AuthenticateUserCredentials) is left read-write."
  ]
}
```