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

    public virtual ICollection<User> Users { get; set; } = new List<User>();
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

    public virtual ICollection<ImageAssetGroupItem> ImageAssetGroupItems { get; set; } = new List<ImageAssetGroupItem>();

    public virtual ICollection<ImageAssetTag> ImageAssetTags { get; set; } = new List<ImageAssetTag>();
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

    public virtual ICollection<ImageAssetGroupItem> ImageAssetGroupItems { get; set; } = new List<ImageAssetGroupItem>();

    public virtual ICollection<ImageAssetGroup> ChildImageAssetGroups { get; set; } = new List<ImageAssetGroup>();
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

    public virtual ICollection<Locale> ChildLocales { get; set; } = new List<Locale>();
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

    public int GetId()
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

    public virtual ICollection<PageBlockTypeTemplate> PageBlockTemplates { get; set; } = new List<PageBlockTypeTemplate>();

    public virtual ICollection<PageVersionBlock> PageVersionBlocks { get; set; } = new List<PageVersionBlock>();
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

    public virtual ICollection<PageGroupItem> PageGroupItems { get; set; } = new List<PageGroupItem>();

    public virtual ICollection<PageGroup> ChildPageGroups { get; set; } = new List<PageGroup>();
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

    public virtual ICollection<PageVersionBlock> PageVersionBlocks { get; set; } = new List<PageVersionBlock>();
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

    public virtual ICollection<PagePublishStatusQuery> PagePublishStatusQueries { get; set; } = new List<PagePublishStatusQuery>();

    public virtual ICollection<PageVersionBlock> PageVersionBlocks { get; set; } = new List<PageVersionBlock>();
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

    public int GetVersionBlockId()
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

    public virtual ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();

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
using System.Collections.Generic;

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
using System.Collections.Generic;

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
using System.Collections.Generic;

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

FILE: CofoundryDomainData.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Cofoundry.Domain.Data">

  <class name="EmailDomain" table="EmailDomain" schema="{{schema}}">
    <id name="EmailDomainId" column="EmailDomainId">
      <generator class="identity" />
    </id>
    <property name="Name" length="255" not-null="true" />
    <property name="NameHash">
      <column name="NameHash" sql-type="varbinary(max)" not-null="true" />
    </property>
    <property name="CreateDate" not-null="true" />
    <bag name="Users" inverse="true" cascade="none">
      <key column="EmailDomainId" />
      <one-to-many class="User" />
    </bag>
  </class>

  <class name="ImageAsset" table="ImageAsset" schema="{{schema}}">
    <id name="ImageAssetId" column="ImageAssetId">
      <generator class="identity" />
    </id>
    <property name="FileName" length="130" not-null="true" />
    <property name="FileNameOnDisk" length="50" not-null="true" />
    <property name="FileExtension" length="30" not-null="true" />
    <property name="VerificationToken">
      <column name="VerificationToken" sql-type="char(6)" not-null="true" />
    </property>
    <property name="WidthInPixels" not-null="true" />
    <property name="HeightInPixels" not-null="true" />
    <property name="DefaultAnchorLocation">
      <column name="ImageCropAnchorLocationId" />
    </property>
    <property name="Title" length="130" not-null="true" />
    <property name="FileSizeInBytes" not-null="true" />
    <property name="FileUpdateDate" not-null="true" />
    <property name="CreateDate" not-null="true" />
    <property name="CreatorId" not-null="true" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
    <property name="UpdateDate" not-null="true" />
    <property name="UpdaterId" not-null="true" />
    <many-to-one name="Updater" class="User" column="UpdaterId" insert="false" update="false" />
    <bag name="ImageAssetGroupItems" inverse="true" cascade="none">
      <key column="ImageAssetId" />
      <one-to-many class="ImageAssetGroupItem" />
    </bag>
    <bag name="ImageAssetTags" inverse="true" cascade="none">
      <key column="ImageAssetId" />
      <one-to-many class="ImageAssetTag" />
    </bag>
  </class>

  <class name="ImageAssetGroup" table="ImageAssetGroup" schema="{{schema}}">
    <id name="ImageAssetGroupId" column="ImageAssetGroupId">
      <generator class="identity" />
    </id>
    <property name="GroupName" length="64" not-null="true" />
    <property name="ParentImageAssetGroupId" />
    <many-to-one name="ParentImageAssetGroup" class="ImageAssetGroup" column="ParentImageAssetGroupId" insert="false" update="false" />
    <property name="CreateDate" not-null="true" />
    <property name="CreatorId" not-null="true" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
    <bag name="ImageAssetGroupItems" inverse="true" cascade="none">
      <key column="ImageAssetGroupId" />
      <one-to-many class="ImageAssetGroupItem" />
    </bag>
    <bag name="ChildImageAssetGroups" inverse="true" cascade="none">
      <key column="ParentImageAssetGroupId" />
      <one-to-many class="ImageAssetGroup" />
    </bag>
  </class>

  <class name="ImageAssetGroupItem" table="ImageAssetGroupItem" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="ImageAssetId" column="ImageAssetId" />
      <key-property name="ImageAssetGroupId" column="ImageAssetGroupId" />
    </composite-id>
    <many-to-one name="ImageAsset" class="ImageAsset" column="ImageAssetId" insert="false" update="false" />
    <many-to-one name="ImageAssetGroup" class="ImageAssetGroup" column="ImageAssetGroupId" insert="false" update="false" />
    <property name="Ordering" not-null="true" />
    <property name="CreateDate" not-null="true" />
    <property name="CreatorId" not-null="true" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="ImageAssetTag" table="ImageAssetTag" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="ImageAssetId" column="ImageAssetId" />
      <key-property name="TagId" column="TagId" />
    </composite-id>
    <many-to-one name="ImageAsset" class="ImageAsset" column="ImageAssetId" insert="false" update="false" />
    <many-to-one name="Tag" class="Tag" column="TagId" insert="false" update="false" />
    <property name="CreateDate" not-null="true" />
    <property name="CreatorId" not-null="true" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="Locale" table="Locale" schema="{{schema}}">
    <id name="LocaleId" column="LocaleId">
      <generator class="identity" />
    </id>
    <property name="ParentLocaleId" />
    <many-to-one name="ParentLocale" class="Locale" column="ParentLocaleId" insert="false" update="false" />
    <property name="IETFLanguageTag" length="16" not-null="true" />
    <property name="LocaleName" length="64" not-null="true" />
    <property name="IsActive" not-null="true" />
    <bag name="ChildLocales" inverse="true" cascade="none">
      <key column="ParentLocaleId" />
      <one-to-many class="Locale" />
    </bag>
  </class>

  <class name="Page" table="Page" schema="{{schema}}">
    <id name="PageId" column="PageId">
      <generator class="identity" />
    </id>
    <property name="PageDirectoryId" not-null="true" />
    <many-to-one name="PageDirectory" class="PageDirectory" column="PageDirectoryId" insert="false" update="false" />
    <property name="LocaleId" />
    <many-to-one name="Locale" class="Locale" column="LocaleId" insert="false" update="false" />
    <property name="UrlPath" length="200" not-null="true" />
    <property name="PageTypeId" not-null="true" />
    <property name="CustomEntityDefinitionCode">
      <column name="CustomEntityDefinitionCode" sql-type="varchar(6)" />
    </property>
    <property name="PublishStatusCode">
      <column name="PublishStatusCode" sql-type="varchar(1)" not-null="true" />
    </property>
    <property name="PublishDate" />
    <property name="LastPublishDate" />
    <property name="AccessRuleViolationActionId" not-null="true" />
    <property name="UserAreaCodeForSignInRedirect">
      <column name="UserAreaCodeForSignInRedirect" sql-type="char(3)" />
    </property>
    <many-to-one name="UserAreaForSignInRedirect" class="UserArea" column="UserAreaCodeForSignInRedirect" insert="false" update="false" />
    <property name="CreateDate" not-null="true" />
    <property name="CreatorId" not-null="true" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
    <bag name="PageGroupItems" inverse="true" cascade="none">
      <key column="PageId" />
      <one-to-many class="PageGroupItem" />
    </bag>
    <bag name="PageTags" inverse="true" cascade="none">
      <key column="PageId" />
      <one-to-many class="PageTag" />
    </bag>
    <bag name="PageVersions" inverse="true" cascade="none">
      <key column="PageId" />
      <one-to-many class="PageVersion" />
    </bag>
    <bag name="PagePublishStatusQueries" inverse="true" cascade="none">
      <key column="PageId" />
      <one-to-many class="PagePublishStatusQuery" />
    </bag>
    <bag name="AccessRules" inverse="true" cascade="none">
      <key column="PageId" />
      <one-to-many class="PageAccessRule" />
    </bag>
  </class>

  <class name="PageAccessRule" table="PageAccessRule" schema="{{schema}}">
    <id name="PageAccessRuleId" column="PageAccessRuleId">
      <generator class="identity" />
    </id>
    <property name="PageId" not-null="true" />
    <many-to-one name="Page" class="Page" column="PageId" insert="false" update="false" />
    <property name="UserAreaCode">
      <column name="UserAreaCode" sql-type="char(3)" not-null="true" />
    </property>
    <many-to-one name="UserArea" class="UserArea" column="UserAreaCode" insert="false" update="false" />
    <property name="RoleId" />
    <many-to-one name="Role" class="Role" column="RoleId" insert="false" update="false" />
    <property name="CreateDate" not-null="true" />
    <property name="CreatorId" not-null="true" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="PageBlockType" table="PageBlockType" schema="{{schema}}">
    <id name="PageBlockTypeId" column="PageBlockTypeId">
      <generator class="identity" />
    </id>
    <property name="Name" length="50" not-null="true" />
    <property name="Description">
      <column name="Description" sql-type="nvarchar(max)" />
    </property>
    <property name="FileName" length="50" not-null="true" />
    <property name="IsArchived" not-null="true" />
    <property name="CreateDate" not-null="true" />
    <property name="UpdateDate" not-null="true" />
    <bag name="PageBlockTemplates" inverse="true" cascade="none">
      <key column="PageBlockTypeId" />
      <one-to-many class="PageBlockTypeTemplate" />
    </bag>
    <bag name="PageVersionBlocks" inverse="true" cascade="none">
      <key column="PageBlockTypeId" />
      <one-to-many class="PageVersionBlock" />
    </bag>
  </class>

  <class name="PageBlockTypeTemplate" table="PageBlockTypeTemplate" schema="{{schema}}">
    <id name="PageBlockTypeTemplateId" column="PageBlockTypeTemplateId">
      <generator class="identity" />
    </id>
    <property name="PageBlockTypeId" not-null="true" />
    <many-to-one name="PageBlockType" class="PageBlockType" column="PageBlockTypeId" insert="false" update="false" />
    <property name="Name" length="50" not-null="true" />
    <property name="Description">
      <column name="Description" sql-type="nvarchar(max)" />
    </property>
    <property name="FileName" length="50" not-null="true" />
    <property name="CreateDate" not-null="true" />
  </class>

  <class name="PageDirectory" table="PageDirectory" schema="{{schema}}">
    <id name="PageDirectoryId" column="PageDirectoryId">
      <generator class="identity" />
    </id>
    <property name="ParentPageDirectoryId" />
    <many-to-one name="ParentPageDirectory" class="PageDirectory" column="ParentPageDirectoryId" insert="false" update="false" />
    <property name="Name" length="200" />
    <property name="UrlPath" length="200" not-null="true" />
    <property name="AccessRuleViolationActionId" not-null="true" />
    <property name="UserAreaCodeForSignInRedirect">
      <column name="UserAreaCodeForSignInRedirect" sql-type="char(3)" />
    </property>
    <many-to-one name="UserAreaForSignInRedirect" class="UserArea" column="UserAreaCodeForSignInRedirect" insert="false" update="false" />
    <property name="CreateDate" not-null="true" />
    <property name="CreatorId" not-null="true" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
    <bag name="Pages" inverse="true" cascade="none">
      <key column="PageDirectoryId" />
      <one-to-many class="Page" />
    </bag>
    <bag name="ChildPageDirectories" inverse="true" cascade="none">
      <key column="ParentPageDirectoryId" />
      <one-to-many class="PageDirectory" />
    </bag>
    <bag name="PageDirectoryLocales" inverse="true" cascade="none">
      <key column="PageDirectoryId" />
      <one-to-many class="PageDirectoryLocale" />
    </bag>
    <bag name="AccessRules" inverse="true" cascade="none">
      <key column="PageDirectoryId" />
      <one-to-many class="PageDirectoryAccessRule" />
    </bag>
    <bag name="AncestorPageDirectories" inverse="true" cascade="none">
      <key column="DescendantPageDirectoryId" />
      <one-to-many class="PageDirectoryClosure" />
    </bag>
    <bag name="DescendantPageDirectories" inverse="true" cascade="none">
      <key column="AncestorPageDirectoryId" />
      <one-to-many class="PageDirectoryClosure" />
    </bag>
    <one-to-one name="PageDirectoryPath" class="PageDirectoryPath" />
  </class>

  <class name="PageDirectoryAccessRule" table="PageDirectoryAccessRule" schema="{{schema}}">
    <id name="PageDirectoryAccessRuleId" column="PageDirectoryAccessRuleId">
      <generator class="identity" />
    </id>
    <property name="PageDirectoryId" not-null="true" />
    <many-to-one name="PageDirectory" class="PageDirectory" column="PageDirectoryId" insert="false" update="false" />
    <property name="UserAreaCode">
      <column name="UserAreaCode" sql-type="char(3)" not-null="true" />
    </property>
    <many-to-one name="UserArea" class="UserArea" column="UserAreaCode" insert="false" update="false" />
    <property name="RoleId" />
    <many-to-one name="Role" class="Role" column="RoleId" insert="false" update="false" />
    <property name="CreateDate" not-null="true" />
    <property name="CreatorId" not-null="true" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="PageDirectoryClosure" table="PageDirectoryClosure" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="AncestorPageDirectoryId" column="AncestorPageDirectoryId" />
      <key-property name="DescendantPageDirectoryId" column="DescendantPageDirectoryId" />
    </composite-id>
    <many-to-one name="AncestorPageDirectory" class="PageDirectory" column="AncestorPageDirectoryId" insert="false" update="false" />
    <many-to-one name="DescendantPageDirectory" class="PageDirectory" column="DescendantPageDirectoryId" insert="false" update="false" />
    <property name="Distance" not-null="true" />
  </class>

  <class name="PageDirectoryLocale" table="PageDirectoryLocale" schema="{{schema}}">
    <id name="PageDirectoryLocaleId" column="PageDirectoryLocaleId">
      <generator class="identity" />
    </id>
    <property name="PageDirectoryId" not-null="true" />
    <many-to-one name="PageDirectory" class="PageDirectory" column="PageDirectoryId" insert="false" update="false" />
    <property name="LocaleId" not-null="true" />
    <many-to-one name="Locale" class="Locale" column="LocaleId" insert="false" update="false" />
    <property name="UrlPath" length="64" not-null="true" />
    <property name="CreateDate" not-null="true" />
    <property name="CreatorId" not-null="true" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="PageDirectoryPath" table="PageDirectoryPath" schema="{{schema}}">
    <id name="PageDirectoryId" column="PageDirectoryId">
      <generator class="assigned" />
    </id>
    <one-to-one name="PageDirectory" class="PageDirectory" constrained="true" />
    <property name="Depth" not-null="true" />
    <property name="FullUrlPath">
      <column name="FullUrlPath" sql-type="nvarchar(max)" not-null="true" />
    </property>
  </class>

  <class name="PageGroup" table="PageGroup" schema="{{schema}}">
    <id name="PageGroupId" column="PageGroupId">
      <generator class="identity" />
    </id>
    <property name="GroupName" length="64" not-null="true" />
    <property name="ParentGroupId">
      <column name="ParentPageGroupId" />
    </property>
    <many-to-one name="ParentPageGroup" class="PageGroup" column="ParentPageGroupId" insert="false" update="false" />
    <property name="CreateDate" not-null="true" />
    <property name="CreatorId" not-null="true" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
    <bag name="PageGroupItems" inverse="true" cascade="none">
      <key column="PageGroupId" />
      <one-to-many class="PageGroupItem" />
    </bag>
    <bag name="ChildPageGroups" inverse="true" cascade="none">
      <key column="ParentPageGroupId" />
      <one-to-many class="PageGroup" />
    </bag>
  </class>

  <class name="PageGroupItem" table="PageGroupItem" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="PageId" column="PageId" />
      <key-property name="PageGroupId" column="PageGroupId" />
    </composite-id>
    <many-to-one name="Page" class="Page" column="PageId" insert="false" update="false" />
    <many-to-one name="PageGroup" class="PageGroup" column="PageGroupId" insert="false" update="false" />
    <property name="Ordering" not-null="true" />
    <property name="CreateDate" not-null="true" />
    <property name="CreatorId" not-null="true" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="PagePublishStatusQuery" table="PagePublishStatusQuery" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="PageId" column="PageId" />
      <key-property name="PublishStatusQueryId" column="PublishStatusQueryId" />
    </composite-id>
    <property name="PageVersionId" not-null="true" />
    <many-to-one name="Page" class="Page" column="PageId" insert="false" update="false" />
    <many-to-one name="PageVersion" class="PageVersion" column="PageVersionId" insert="false" update="false" />
  </class>

  <class name="PageTag" table="PageTag" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="PageId" column="PageId" />
      <key-property name="TagId" column="TagId" />
    </composite-id>
    <many-to-one name="Page" class="Page" column="PageId" insert="false" update="false" />
    <many-to-one name="Tag" class="Tag" column="TagId" insert="false" update="false" />
    <property name="CreateDate" not-null="true" />
    <property name="CreatorId" not-null="true" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="PageTemplate" table="PageTemplate" schema="{{schema}}">
    <id name="PageTemplateId" column="PageTemplateId">
      <generator class="identity" />
    </id>
    <property name="PageTypeId" not-null="true" />
    <property name="FileName" length="100" not-null="true" />
    <property name="FullPath" length="400" not-null="true" />
    <property name="Name" length="100" not-null="true" />
    <property name="Description">
      <column name="Description" sql-type="nvarchar(max)" />
    </property>
    <property name="CustomEntityDefinitionCode" length="6" />
    <property name="CustomEntityModelType" length="400" />
    <property name="IsArchived" not-null="true" />
    <property name="CreateDate" not-null="true" />
    <property name="UpdateDate" not-null="true" />
    <bag name="PageTemplateRegions" inverse="true" cascade="none">
      <key column="PageTemplateId" />
      <one-to-many class="PageTemplateRegion" />
    </bag>
    <bag name="PageVersions" inverse="true" cascade="none">
      <key column="PageTemplateId" />
      <one-to-many class="PageVersion" />
    </bag>
  </class>

  <class name="PageTemplateRegion" table="PageTemplateRegion" schema="{{schema}}">
    <id name="PageTemplateRegionId" column="PageTemplateRegionId">
      <generator class="identity" />
    </id>
    <property name="PageTemplateId" not-null="true" />
    <many-to-one name="PageTemplate" class="PageTemplate" column="PageTemplateId" insert="false" update="false" />
    <property name="Name" length="50" not-null="true" />
    <property name="IsCustomEntityRegion" not-null="true" />
    <property name="CreateDate" not-null="true" />
    <property name="UpdateDate" not-null="true" />
    <bag name="PageVersionBlocks" inverse="true" cascade="none">
      <key column="PageTemplateRegionId" />
      <one-to-many class="PageVersionBlock" />
    </bag>
  </class>

  <class name="PageVersion" table="PageVersion" schema="{{schema}}">
    <id name="PageVersionId" column="PageVersionId">
      <generator class="identity" />
    </id>
    <property name="PageId" not-null="true" />
    <many-to-one name="Page" class="Page" column="PageId" insert="false" update="false" />
    <property name="PageTemplateId" not-null="true" />
    <many-to-one name="PageTemplate" class="PageTemplate" column="PageTemplateId" insert="false" update="false" />
    <property name="DisplayVersion" not-null="true" />
    <property name="Title" length="300" not-null="true" />
    <property name="MetaDescription" length="300" not-null="true" />
    <property name="WorkFlowStatusId" not-null="true" />
    <property name="ExcludeFromSitemap" not-null="true" />
    <property name="OpenGraphTitle" length="300" />
    <property name="OpenGraphDescription">
      <column name="OpenGraphDescription" sql-type="nvarchar(max)" />
    </property>
    <property name="OpenGraphImageId" />
    <many-to-one name="OpenGraphImageAsset" class="ImageAsset" column="OpenGraphImageId" insert="false" update="false" />
    <property name="CreateDate" not-null="true" />
    <property name="CreatorId" not-null="true" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
    <bag name="PagePublishStatusQueries" inverse="true" cascade="none">
      <key column="PageVersionId" />
      <one-to-many class="PagePublishStatusQuery" />
    </bag>
    <bag name="PageVersionBlocks" inverse="true" cascade="none">
      <key column="PageVersionId" />
      <one-to-many class="PageVersionBlock" />
    </bag>
  </class>

  <class name="PageVersionBlock" table="PageVersionBlock" schema="{{schema}}">
    <id name="PageVersionBlockId" column="PageVersionBlockId">
      <generator class="identity" />
    </id>
    <property name="PageVersionId" not-null="true" />
    <many-to-one name="PageVersion" class="PageVersion" column="PageVersionId" insert="false" update="false" />
    <property name="PageTemplateRegionId" not-null="true" />
    <many-to-one name="PageTemplateRegion" class="PageTemplateRegion" column="PageTemplateRegionId" insert="false" update="false" />
    <property name="PageBlockTypeId" not-null="true" />
    <many-to-one name="PageBlockType" class="PageBlockType" column="PageBlockTypeId" insert="false" update="false" />
    <property name="SerializedData">
      <column name="SerializedData" sql-type="nvarchar(max)" not-null="true" />
    </property>
    <property name="Ordering" not-null="true" />
    <property name="PageBlockTypeTemplateId" />
    <many-to-one name="PageBlockTypeTemplate" class="PageBlockTypeTemplate" column="PageBlockTypeTemplateId" insert="false" update="false" />
    <property name="CreateDate" not-null="true" />
    <property name="CreatorId" not-null="true" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
    <property name="UpdateDate" not-null="true" />
  </class>

  <class name="Permission" table="Permission" schema="{{schema}}">
    <id name="PermissionId" column="PermissionId">
      <generator class="identity" />
    </id>
    <property name="EntityDefinitionCode">
      <column name="EntityDefinitionCode" sql-type="char(6)" />
    </property>
    <property name="PermissionCode">
      <column name="PermissionCode" sql-type="char(6)" not-null="true" />
    </property>
    <bag name="RolePermissions" inverse="true" cascade="none">
      <key column="PermissionId" />
      <one-to-many class="RolePermission" />
    </bag>
  </class>

  <class name="Role" table="Role" schema="{{schema}}">
    <id name="RoleId" column="RoleId">
      <generator class="identity" />
    </id>
    <property name="Title" length="50" not-null="true" />
    <property name="RoleCode">
      <column name="RoleCode" sql-type="char(3)" />
    </property>
    <property name="UserAreaCode">
      <column name="UserAreaCode" sql-type="char(3)" not-null="true" />
    </property>
    <many-to-one name="UserArea" class="UserArea" column="UserAreaCode" insert="false" update="false" />
    <bag name="RolePermissions" inverse="true" cascade="none">
      <key column="RoleId" />
      <one-to-many class="RolePermission" />
    </bag>
    <bag name="PageAccessRules" inverse="true" cascade="none">
      <key column="RoleId" />
      <one-to-many class="PageAccessRule" />
    </bag>
    <bag name="PageDirectoryAccessRules" inverse="true" cascade="none">
      <key column="RoleId" />
      <one-to-many class="PageDirectoryAccessRule" />
    </bag>
  </class>

  <class name="RolePermission" table="RolePermission" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="RoleId" column="RoleId" />
      <key-property name="PermissionId" column="PermissionId" />
    </composite-id>
    <many-to-one name="Role" class="Role" column="RoleId" insert="false" update="false" />
    <many-to-one name="Permission" class="Permission" column="PermissionId" insert="false" update="false" />
  </class>

  <class name="Tag" table="Tag" schema="{{schema}}">
    <id name="TagId" column="TagId">
      <generator class="identity" />
    </id>
    <property name="TagText" length="32" not-null="true" />
    <property name="CreateDate" not-null="true" />
  </class>

  <class name="User" table="[User]" schema="{{schema}}">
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
    <many-to-one name="EmailDomain" class="EmailDomain" column="EmailDomainId" insert="false" update="false" />
    <property name="Password">
      <column name="Password" sql-type="nvarchar(max)" />
    </property>
    <property name="PasswordHashVersion" />
    <property name="SecurityStamp">
      <column name="SecurityStamp" sql-type="nvarchar(max)" not-null="true" />
    </property>
    <property name="DeletedDate" />
    <property name="DeactivatedDate" />
    <property name="LastPasswordChangeDate" not-null="true" />
    <property name="LastSignInDate" />
    <property name="PreviousSignInDate" />
    <property name="RequirePasswordChange" not-null="true" />
    <property name="RoleId" not-null="true" />
    <many-to-one name="Role" class="Role" column="RoleId" insert="false" update="false" />
    <property name="UserAreaCode">
      <column name="UserAreaCode" sql-type="char(3)" not-null="true" />
    </property>
    <many-to-one name="UserArea" class="UserArea" column="UserAreaCode" insert="false" update="false" />
    <property name="IsSystemAccount" not-null="true" />
    <property name="AccountVerifiedDate" />
    <property name="CreateDate" not-null="true" />
    <property name="CreatorId" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="UserArea" table="UserArea" schema="{{schema}}">
    <id name="UserAreaCode" type="string">
      <column name="UserAreaCode" sql-type="char(3)" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="Name" length="20" not-null="true" />
    <bag name="Users" inverse="true" cascade="none">
      <key column="UserAreaCode" />
      <one-to-many class="User" />
    </bag>
    <bag name="PageAccessRules" inverse="true" cascade="none">
      <key column="UserAreaCode" />
      <one-to-many class="PageAccessRule" />
    </bag>
    <bag name="PageDirectoryAccessRules" inverse="true" cascade="none">
      <key column="UserAreaCode" />
      <one-to-many class="PageDirectoryAccessRule" />
    </bag>
  </class>

</hibernate-mapping>
```

FILE: GetUserForSignIn.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserForSignInQuery
{
    private const string Hql = "from User u where u.UserAreaCode = :userAreaCode and u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null and u.UniqueUsername = :uniqueUsername";

    public static IQuery GetUserForSignIn(ISession session, string userAreaCode, string uniqueUsername)
    {
        return session.CreateQuery(Hql)
            .SetParameter("userAreaCode", userAreaCode)
            .SetParameter("uniqueUsername", uniqueUsername)
            .SetMaxResults(1);
    }
}
```

FILE: GetUserForSignIn.hql | HqlQuery
```text
from User u where u.UserAreaCode = :userAreaCode and u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null and u.UniqueUsername = :uniqueUsername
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

FILE: GetAllPageBlockTypeSummaries.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageBlockTypeSummariesQuery
{
    private const string Hql = "select distinct t from PageBlockType t left join fetch t.PageBlockTemplates where t.IsArchived = false order by t.Name";

    public static IQuery GetAllPageBlockTypeSummaries(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: GetAllPageBlockTypeSummaries.hql | HqlQuery
```text
select distinct t from PageBlockType t left join fetch t.PageBlockTemplates where t.IsArchived = false order by t.Name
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

FILE: GetPageWithAccessRulesByPageId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageWithAccessRulesByPageIdQuery
{
    private const string Hql = "select distinct p from Page p left join fetch p.AccessRules where p.PageId = :pageId";

    public static IQuery GetPageWithAccessRulesByPageId(ISession session, int pageId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("pageId", pageId);
    }
}
```

FILE: GetPageWithAccessRulesByPageId.hql | HqlQuery
```text
select distinct p from Page p left join fetch p.AccessRules where p.PageId = :pageId
```

FILE: GetInheritedPageDirectoryAccessRules.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetInheritedPageDirectoryAccessRulesQuery
{
    private const string Hql = "select c from PageDirectoryClosure c join fetch c.AncestorPageDirectory a where c.DescendantPageDirectoryId = :pageDirectoryId and c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId and exists (select r.PageDirectoryAccessRuleId from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId) order by c.Distance desc";

    public static IQuery GetInheritedPageDirectoryAccessRules(ISession session, int pageDirectoryId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: GetInheritedPageDirectoryAccessRules.hql | HqlQuery
```text
select c from PageDirectoryClosure c join fetch c.AncestorPageDirectory a where c.DescendantPageDirectoryId = :pageDirectoryId and c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId and exists (select r.PageDirectoryAccessRuleId from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId) order by c.Distance desc
```

FILE: GetPageDirectoryTitlesByIdRange.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryTitlesByIdRangeQuery
{
    private const string Hql = "select d.PageDirectoryId, coalesce(d.Name, d.UrlPath) from PageDirectory d where d.PageDirectoryId in (:pageDirectoryIds)";

    public static IQuery GetPageDirectoryTitlesByIdRange(ISession session, IEnumerable<int> pageDirectoryIds)
    {
        return session.CreateQuery(Hql)
            .SetParameterList("pageDirectoryIds", pageDirectoryIds);
    }
}
```

FILE: GetPageDirectoryTitlesByIdRange.hql | HqlQuery
```text
select d.PageDirectoryId, coalesce(d.Name, d.UrlPath) from PageDirectory d where d.PageDirectoryId in (:pageDirectoryIds)
```

FILE: GetRoleIdsByRoleCode.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetRoleIdsByRoleCodeQuery
{
    private const string Hql = "select r.RoleCode, r.RoleId from Role r where r.RoleCode is not null";

    public static IQuery GetRoleIdsByRoleCode(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: GetRoleIdsByRoleCode.hql | HqlQuery
```text
select r.RoleCode, r.RoleId from Role r where r.RoleCode is not null
```

FILE: GetUserEmailById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserEmailByIdQuery
{
    private const string Hql = "select u.Email from User u where u.UserId = :userId";

    public static IQuery GetUserEmailById(ISession session, int userId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: GetUserEmailById.hql | HqlQuery
```text
select u.Email from User u where u.UserId = :userId
```

REPORT:
```json
{
  "model": "Claude (Anthropic large language model; exact model version not reliably known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only the translated files are in the reply: the CofoundryDbContext file is not translated (its DbSets are replaced by session queries and its OnModelCreating by the mapping document); the EF map files are all represented by the single mapping document CofoundryDomainData.hbm.xml.",
    "Of the handlers, only these data-access shapes are translated into queries: GetUserAsync (GetUserForSignIn), GetAllActiveLocales, GetAllPageBlockTypeSummaries, GetAllPageTemplateMicroSummaries, the page access-rule lookup by page id (GetPageWithAccessRulesByPageId), the inherited page-directory access rules (GetInheritedPageDirectoryAccessRules), the directory title lookup by id range (GetPageDirectoryTitlesByIdRange), the role-code lookup (GetRoleIdsByRoleCode) and the user email lookup (GetUserEmailById). Not translated, for reasons stated here: GetAllPageGroupMicroSummaries and GetAllPageGroupSummaries (obsolete group system, omitted for length); GetAllPageDirectoryRoutes (two bag fetches, omitted for length); GetPageDetailsById, GetPageRenderDetailsById, GetPageRenderSummaryById, GetPageSummariesByIdRange, GetPageRouteLookup (depend on WorkFlowStatus and PublishStatusQuery enum values not given in the input, or on the cache, or omitted for length); GetPageRegionDetailsByPageVersionId, GetPageRenderDetailsByIdRange, GetPageVersionBlockRenderDetailsById, GetPageTemplateDetailsById (source is truncated or contains stubs with undefined identifiers); the remaining handlers (permission, command and mapping logic that depends on Cofoundry services and types) are outside the data-access translation.",
    "Cofoundry-specific types, interfaces and base classes (IUpdateAuditable, ICreateAuditable, IEntityTag, IEntityAccessRestrictable, IEntityVersion, NavigationPropertyNotInitializedException, DbConstants and others) are not available to the translated code; their members are kept as plain members of the entity classes, the throwing getters are replaced by null-forgiving auto-properties.",
    "Role.IsAnonymousRole and Role.IsSuperAdminRole are omitted because they depend on the external constants AnonymousRole.Code and SuperAdminRole.Code, which are not in the input; CofoundryAdminUserArea.Code is the value 'COF' as documented in the User entity, but it is not used here.",
    "[Obsolete] attributes are not carried over because entity classes carry no attributes; the obsolete entities (ImageAssetGroup, ImageAssetGroupItem, PageGroup, PageGroupItem) are still mapped.",
    "The CreateAuditable and UpdateAuditable mapping helpers are not in the input; it is assumed that they map CreateDate, CreatorId and Creator, and for ImageAsset UpdateDate, UpdaterId and Updater, on the same column names as the properties.",
    "Foreign key properties (for example CreatorId, PageId, UserAreaCode) are the writable mapped members; the navigation references to them are mapped read-only (insert=false, update=false). Callers must set the id, not only the navigation reference.",
    "Composite keys are mapped with composite-id mapped=\"true\", so the entity class itself carries the key properties; no separate key classes are introduced.",
    "Table User is written as [User] in the table attribute because USER is a reserved word in SQL Server and NHibernate does not quote reserved words with hbm2ddl.keywords=none. No other table or column name in the input is a T-SQL reserved word.",
    "All tables are in the schema {{schema}}. Triggers declared with HasTrigger are not mapped; they stay in the database. Identity columns use the identity generator, which retrieves the key with SCOPE_IDENTITY and is compatible with those triggers.",
    "Nullability and NOT NULL follow the EF Core conventions of the input: non-nullable reference and value properties and properties marked IsRequired are mapped not-null; nullable ones are not.",
    "Column types follow the EF configuration: HasMaxLength gives nvarchar(n); IsCharType gives char(n); IsUnicode(false) gives varchar(n); IsNVarCharMaxType and unconfigured strings give nvarchar(max) (EF default); byte[] gives varbinary(max) (EF default); the column ImageCropAnchorLocationId and the column ParentPageGroupId are kept as named by HasColumnName.",
    "IsUtc() is not representable without a user type, which the caller does not register; the date columns are mapped as plain DateTime values, and values are read with DateTimeKind.Unspecified. The process runs in UTC, so the values are the same instants.",
    "The input ImageAsset.Updater and PageDirectoryLocale.PageDirectory getters name the wrong property in their exception text; this is a bug in the input and has no effect on the translation.",
    "Collections are mapped as bags with inverse=\"true\"; the ICollection properties are initialised to lists as in the input. Lazy loading is on by default and needs an open session.",
    "Queries with Include in EF are translated with join fetch on one bag collection only, because NHibernate cannot fetch two bags in one query; the other included collections are loaded lazily with the same resulting rows.",
    "Queries that use fetch joins with collections use select distinct so that NHibernate removes the duplicate root entities produced by the join, as EF does in its Include translation.",
    "FirstOrDefault-style queries set SetMaxResults(1) inside the query method; SingleOrDefault-style queries return the full result and the caller uses UniqueResult.",
    "NHibernate has no AsNoTracking; the entities read by these queries are tracked by the session. The translation neither configures nor changes the session, so this is the only difference in behaviour and it does not change the rows returned.",
    "GetPageDirectoryTitlesByIdRange passes the id list as a parameter list; an empty list produces invalid SQL, so the caller must not pass an empty collection (EF Contains handled that case).",
    "Boolean comparisons in HQL use the literals true and false, which the SQL Server dialect renders as 1 and 0 for bit columns.",
    "The char(n) columns are mapped with the sql-type of the column and the string type; comparisons against char(n) values behave the same as in EF, because SQL Server compares char values with trailing blanks ignored.",
    "Files are written with the file names required by the role: the HQL files carry the same text as the constant in the C# query file, and the class name of each query differs from its method name because C# does not allow them to be equal."
  ]
}
```