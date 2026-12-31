FILE: EmailDomain.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class EmailDomain
{
    public virtual int EmailDomainId { get; set; }

    public virtual string Name { get; set; } = string.Empty;

    public virtual byte[] NameHash { get; set; } = [];

    public virtual DateTime CreateDate { get; set; }

    public virtual IList<User> Users { get; set; } = new List<User>();

}
```

FILE: EmailDomain.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Cofoundry.Domain.Data">
    <class name="EmailDomain" table="EmailDomain" schema="{{schema}}">
        <id name="EmailDomainId" column="EmailDomainId" type="Int32">
            <generator class="native" />
        </id>
        <property name="Name" not-null="true" type="String" length="255" />
        <property name="NameHash" not-null="true" type="binary" length="32" />
        <property name="CreateDate" not-null="true" type="DateTime" precision="7" />
        <bag name="Users" inverse="true">
            <key column="EmailDomainId" />
            <one-to-many class="User" />
        </bag>
    </class>
</hibernate-mapping>
```

FILE: ImageAssetGroupItem.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

[Serializable]
public class ImageAssetGroupItem
{
    public virtual int ImageAssetId { get; set; }

    public virtual int ImageAssetGroupId { get; set; }

    public virtual int Ordering { get; set; }

    public virtual DateTime CreateDate { get; set; }

    public virtual int CreatorId { get; set; }

    public virtual ImageAsset ImageAsset { get; set; }

    public virtual ImageAssetGroup ImageAssetGroup { get; set; }

    public virtual User Creator { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not ImageAssetGroupItem other)
        {
            return false;
        }

        return Equals(ImageAssetId, other.ImageAssetId)
            && Equals(ImageAssetGroupId, other.ImageAssetGroupId);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(ImageAssetId, ImageAssetGroupId);
    }

}
```

FILE: ImageAssetGroupItem.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Cofoundry.Domain.Data">
    <class name="ImageAssetGroupItem" table="ImageAssetGroupItem" schema="{{schema}}">
        <composite-id>
            <key-property name="ImageAssetId" column="ImageAssetId" type="Int32" />
            <key-property name="ImageAssetGroupId" column="ImageAssetGroupId" type="Int32" />
        </composite-id>
        <property name="Ordering" not-null="true" type="Int32" />
        <property name="CreateDate" not-null="true" type="DateTime" precision="7" />
        <property name="CreatorId" insert="false" update="false" not-null="true" type="Int32" />
        <many-to-one name="ImageAsset" class="ImageAsset" column="ImageAssetId" insert="false" update="false" />
        <many-to-one name="ImageAssetGroup" class="ImageAssetGroup" column="ImageAssetGroupId" insert="false" update="false" />
        <many-to-one name="Creator" class="User" column="CreatorId" />
    </class>
</hibernate-mapping>
```

FILE: ImageAssetGroup.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class ImageAssetGroup
{
    public virtual int ImageAssetGroupId { get; set; }

    public virtual string GroupName { get; set; } = string.Empty;

    public virtual int? ParentImageAssetGroupId { get; set; }

    public virtual DateTime CreateDate { get; set; }

    public virtual int CreatorId { get; set; }

    public virtual ImageAssetGroup? ParentImageAssetGroup { get; set; }

    public virtual User Creator { get; set; }

    public virtual IList<ImageAssetGroupItem> ImageAssetGroupItems { get; set; } = new List<ImageAssetGroupItem>();

    public virtual IList<ImageAssetGroup> ChildImageAssetGroups { get; set; } = new List<ImageAssetGroup>();

}
```

FILE: ImageAssetGroup.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Cofoundry.Domain.Data">
    <class name="ImageAssetGroup" table="ImageAssetGroup" schema="{{schema}}">
        <id name="ImageAssetGroupId" column="ImageAssetGroupId" type="Int32">
            <generator class="native" />
        </id>
        <property name="GroupName" not-null="true" type="String" length="64" />
        <property name="ParentImageAssetGroupId" insert="false" update="false" not-null="false" type="Int32" />
        <property name="CreateDate" not-null="true" type="DateTime" precision="7" />
        <property name="CreatorId" insert="false" update="false" not-null="true" type="Int32" />
        <many-to-one name="ParentImageAssetGroup" class="ImageAssetGroup" column="ParentImageAssetGroupId" />
        <many-to-one name="Creator" class="User" column="CreatorId" />
        <bag name="ImageAssetGroupItems" inverse="true">
            <key column="ImageAssetGroupId" />
            <one-to-many class="ImageAssetGroupItem" />
        </bag>
        <bag name="ChildImageAssetGroups" inverse="true">
            <key column="ParentImageAssetGroupId" />
            <one-to-many class="ImageAssetGroup" />
        </bag>
    </class>
</hibernate-mapping>
```

FILE: ImageAsset.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class ImageAsset
{
    public virtual int ImageAssetId { get; set; }

    public virtual string FileName { get; set; } = string.Empty;

    public virtual string FileNameOnDisk { get; set; } = string.Empty;

    public virtual string Title { get; set; } = string.Empty;

    public virtual string FileExtension { get; set; } = string.Empty;

    public virtual string VerificationToken { get; set; } = string.Empty;

    public virtual int? DefaultAnchorLocation { get; set; }

    public virtual int WidthInPixels { get; set; }

    public virtual int HeightInPixels { get; set; }

    public virtual long FileSizeInBytes { get; set; }

    public virtual DateTime FileUpdateDate { get; set; }

    public virtual DateTime CreateDate { get; set; }

    public virtual int CreatorId { get; set; }

    public virtual DateTime UpdateDate { get; set; }

    public virtual int UpdaterId { get; set; }

    public virtual User Creator { get; set; }

    public virtual User Updater { get; set; }

    public virtual IList<ImageAssetGroupItem> ImageAssetGroupItems { get; set; } = new List<ImageAssetGroupItem>();

    public virtual IList<ImageAssetTag> ImageAssetTags { get; set; } = new List<ImageAssetTag>();

}
```

FILE: ImageAsset.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Cofoundry.Domain.Data">
    <class name="ImageAsset" table="ImageAsset" schema="{{schema}}">
        <id name="ImageAssetId" column="ImageAssetId" type="Int32">
            <generator class="native" />
        </id>
        <property name="FileName" not-null="true" type="String" length="130" />
        <property name="FileNameOnDisk" not-null="true" type="AnsiString" length="50" />
        <property name="Title" not-null="true" type="String" length="130" />
        <property name="FileExtension" not-null="true" type="String" length="30" />
        <property name="VerificationToken" type="AnsiString">
            <column name="VerificationToken" not-null="true" length="6" sql-type="char(6)" />
        </property>
        <property name="DefaultAnchorLocation" column="ImageCropAnchorLocationId" not-null="false" type="Int32" />
        <property name="WidthInPixels" not-null="true" type="Int32" />
        <property name="HeightInPixels" not-null="true" type="Int32" />
        <property name="FileSizeInBytes" not-null="true" type="Int64" />
        <property name="FileUpdateDate" not-null="true" type="DateTime" precision="7" />
        <property name="CreateDate" not-null="true" type="DateTime" precision="7" />
        <property name="CreatorId" insert="false" update="false" not-null="true" type="Int32" />
        <property name="UpdateDate" not-null="true" type="DateTime" precision="7" />
        <property name="UpdaterId" insert="false" update="false" not-null="true" type="Int32" />
        <many-to-one name="Creator" class="User" column="CreatorId" />
        <many-to-one name="Updater" class="User" column="UpdaterId" />
        <bag name="ImageAssetGroupItems">
            <key column="ImageAssetGroupId" />
            <one-to-many class="ImageAssetGroupItem" />
        </bag>
        <bag name="ImageAssetTags" inverse="true">
            <key column="ImageAssetId" />
            <one-to-many class="ImageAssetTag" />
        </bag>
    </class>
</hibernate-mapping>
```

FILE: ImageAssetTag.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

[Serializable]
public class ImageAssetTag
{
    public virtual int ImageAssetId { get; set; }

    public virtual int TagId { get; set; }

    public virtual DateTime CreateDate { get; set; }

    public virtual int CreatorId { get; set; }

    public virtual ImageAsset ImageAsset { get; set; }

    public virtual Tag Tag { get; set; }

    public virtual User Creator { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not ImageAssetTag other)
        {
            return false;
        }

        return Equals(ImageAssetId, other.ImageAssetId)
            && Equals(TagId, other.TagId);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(ImageAssetId, TagId);
    }

}
```

FILE: ImageAssetTag.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Cofoundry.Domain.Data">
    <class name="ImageAssetTag" table="ImageAssetTag" schema="{{schema}}">
        <composite-id>
            <key-property name="ImageAssetId" column="ImageAssetId" type="Int32" />
            <key-property name="TagId" column="TagId" type="Int32" />
        </composite-id>
        <property name="CreateDate" not-null="true" type="DateTime" precision="7" />
        <property name="CreatorId" insert="false" update="false" not-null="true" type="Int32" />
        <many-to-one name="ImageAsset" class="ImageAsset" column="ImageAssetId" insert="false" update="false" />
        <many-to-one name="Tag" class="Tag" column="TagId" insert="false" update="false" />
        <many-to-one name="Creator" class="User" column="CreatorId" />
    </class>
</hibernate-mapping>
```

FILE: PageTemplate.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageTemplate
{
    public virtual int PageTemplateId { get; set; }

    public virtual string FileName { get; set; } = string.Empty;

    public virtual string Name { get; set; } = string.Empty;

    public virtual string FullPath { get; set; } = string.Empty;

    public virtual string? CustomEntityDefinitionCode { get; set; }

    public virtual string? CustomEntityModelType { get; set; }

    public virtual int PageTypeId { get; set; }

    public virtual string? Description { get; set; }

    public virtual bool IsArchived { get; set; }

    public virtual DateTime CreateDate { get; set; }

    public virtual DateTime UpdateDate { get; set; }

    public virtual IList<PageTemplateRegion> PageTemplateRegions { get; set; } = new List<PageTemplateRegion>();

    public virtual IList<PageVersion> PageVersions { get; set; } = new List<PageVersion>();

}
```

FILE: PageTemplate.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Cofoundry.Domain.Data">
    <class name="PageTemplate" table="PageTemplate" schema="{{schema}}">
        <id name="PageTemplateId" column="PageTemplateId" type="Int32">
            <generator class="native" />
        </id>
        <property name="FileName" not-null="true" type="String" length="100" />
        <property name="Name" not-null="true" type="String" length="100" />
        <property name="FullPath" not-null="true" type="String" length="400" />
        <property name="CustomEntityDefinitionCode" type="AnsiString">
            <column name="CustomEntityDefinitionCode" not-null="false" length="6" sql-type="char(6)" />
        </property>
        <property name="CustomEntityModelType" not-null="false" type="String" length="400" />
        <property name="PageTypeId" not-null="true" type="Int32" />
        <property name="Description" not-null="false" type="String" />
        <property name="IsArchived" not-null="true" type="Boolean" />
        <property name="CreateDate" not-null="true" type="DateTime" precision="7" />
        <property name="UpdateDate" not-null="true" type="DateTime" precision="7" />
        <bag name="PageTemplateRegions" inverse="true">
            <key column="PageTemplateId" />
            <one-to-many class="PageTemplateRegion" />
        </bag>
        <bag name="PageVersions" inverse="true">
            <key column="PageTemplateId" />
            <one-to-many class="PageVersion" />
        </bag>
    </class>
</hibernate-mapping>
```

FILE: PageTemplateRegion.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageTemplateRegion
{
    public virtual int PageTemplateRegionId { get; set; }

    public virtual string Name { get; set; } = string.Empty;

    public virtual int PageTemplateId { get; set; }

    public virtual bool IsCustomEntityRegion { get; set; }

    public virtual DateTime CreateDate { get; set; }

    public virtual DateTime UpdateDate { get; set; }

    public virtual PageTemplate PageTemplate { get; set; }

    public virtual IList<PageVersionBlock> PageVersionBlocks { get; set; } = new List<PageVersionBlock>();

}
```

FILE: PageTemplateRegion.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Cofoundry.Domain.Data">
    <class name="PageTemplateRegion" table="PageTemplateRegion" schema="{{schema}}">
        <id name="PageTemplateRegionId" column="PageTemplateRegionId" type="Int32">
            <generator class="native" />
        </id>
        <property name="Name" not-null="true" type="String" length="50" />
        <property name="PageTemplateId" insert="false" update="false" not-null="true" type="Int32" />
        <property name="IsCustomEntityRegion" not-null="true" type="Boolean" />
        <property name="CreateDate" not-null="true" type="DateTime" precision="7" />
        <property name="UpdateDate" not-null="true" type="DateTime" precision="7" />
        <many-to-one name="PageTemplate" class="PageTemplate" column="PageTemplateId" />
        <bag name="PageVersionBlocks" inverse="true">
            <key column="PageTemplateRegionId" />
            <one-to-many class="PageVersionBlock" />
        </bag>
    </class>
</hibernate-mapping>
```

FILE: Locale.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class Locale
{
    public virtual int LocaleId { get; set; }

    public virtual string IETFLanguageTag { get; set; } = string.Empty;

    public virtual string LocaleName { get; set; } = string.Empty;

    public virtual int? ParentLocaleId { get; set; }

    public virtual bool IsActive { get; set; }

    public virtual Locale? ParentLocale { get; set; }

    public virtual IList<Locale> ChildLocales { get; set; } = new List<Locale>();

}
```

FILE: Locale.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Cofoundry.Domain.Data">
    <class name="Locale" table="Locale" schema="{{schema}}">
        <id name="LocaleId" column="LocaleId" type="Int32">
            <generator class="native" />
        </id>
        <property name="IETFLanguageTag" not-null="true" type="String" length="16" />
        <property name="LocaleName" not-null="true" type="String" length="64" />
        <property name="ParentLocaleId" insert="false" update="false" not-null="false" type="Int32" />
        <property name="IsActive" not-null="true" type="Boolean" />
        <many-to-one name="ParentLocale" class="Locale" column="ParentLocaleId" />
        <bag name="ChildLocales" inverse="true">
            <key column="ParentLocaleId" />
            <one-to-many class="Locale" />
        </bag>
    </class>
</hibernate-mapping>
```

FILE: Page.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class Page
{
    public virtual int PageId { get; set; }

    public virtual string UrlPath { get; set; } = string.Empty;

    public virtual string? CustomEntityDefinitionCode { get; set; }

    public virtual string PublishStatusCode { get; set; } = string.Empty;

    public virtual int PageDirectoryId { get; set; }

    public virtual int? LocaleId { get; set; }

    public virtual int PageTypeId { get; set; }

    public virtual DateTime? PublishDate { get; set; }

    public virtual DateTime? LastPublishDate { get; set; }

    public virtual int AccessRuleViolationActionId { get; set; }

    public virtual string? UserAreaCodeForSignInRedirect { get; set; }

    public virtual DateTime CreateDate { get; set; }

    public virtual int CreatorId { get; set; }

    public virtual PageDirectory PageDirectory { get; set; }

    public virtual Locale? Locale { get; set; }

    public virtual UserArea? UserAreaForSignInRedirect { get; set; }

    public virtual User Creator { get; set; }

    public virtual IList<PageGroupItem> PageGroupItems { get; set; } = new List<PageGroupItem>();

    public virtual IList<PageTag> PageTags { get; set; } = new List<PageTag>();

    public virtual IList<PageVersion> PageVersions { get; set; } = new List<PageVersion>();

    public virtual IList<PagePublishStatusQuery> PagePublishStatusQueries { get; set; } = new List<PagePublishStatusQuery>();

    public virtual IList<PageAccessRule> AccessRules { get; set; } = new List<PageAccessRule>();

}
```

FILE: Page.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Cofoundry.Domain.Data">
    <class name="Page" table="Page" schema="{{schema}}">
        <id name="PageId" column="PageId" type="Int32">
            <generator class="native" />
        </id>
        <property name="UrlPath" not-null="true" type="String" length="200" />
        <property name="CustomEntityDefinitionCode" type="AnsiString">
            <column name="CustomEntityDefinitionCode" not-null="false" length="6" sql-type="char(6)" />
        </property>
        <property name="PublishStatusCode" not-null="true" type="AnsiChar" length="1" />
        <property name="PageDirectoryId" insert="false" update="false" not-null="true" type="Int32" />
        <property name="LocaleId" insert="false" update="false" not-null="false" type="Int32" />
        <property name="PageTypeId" not-null="true" type="Int32" />
        <property name="PublishDate" not-null="false" type="DateTime" precision="7" />
        <property name="LastPublishDate" not-null="false" type="DateTime" precision="7" />
        <property name="AccessRuleViolationActionId" not-null="true" type="Int32" />
        <property name="UserAreaCodeForSignInRedirect" insert="false" update="false" type="AnsiString">
            <column name="UserAreaCodeForSignInRedirect" not-null="false" length="3" sql-type="char(3)" />
        </property>
        <property name="CreateDate" not-null="true" type="DateTime" precision="7" />
        <property name="CreatorId" insert="false" update="false" not-null="true" type="Int32" />
        <many-to-one name="PageDirectory" class="PageDirectory" column="PageDirectoryId" />
        <many-to-one name="Locale" class="Locale" column="LocaleId" />
        <many-to-one name="UserAreaForSignInRedirect" class="UserArea" column="UserAreaCodeForSignInRedirect" />
        <many-to-one name="Creator" class="User" column="CreatorId" />
        <bag name="PageGroupItems">
            <key column="PageGroupId" />
            <one-to-many class="PageGroupItem" />
        </bag>
        <bag name="PageTags" inverse="true">
            <key column="PageId" />
            <one-to-many class="PageTag" />
        </bag>
        <bag name="PageVersions">
            <key column="PageTemplateId" />
            <one-to-many class="PageVersion" />
        </bag>
        <bag name="PagePublishStatusQueries" inverse="true">
            <key column="PageId" />
            <one-to-many class="PagePublishStatusQuery" />
        </bag>
        <bag name="AccessRules" inverse="true">
            <key column="PageId" />
            <one-to-many class="PageAccessRule" />
        </bag>
    </class>
</hibernate-mapping>
```

FILE: PageAccessRule.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageAccessRule
{
    public virtual int PageAccessRuleId { get; set; }

    public virtual string UserAreaCode { get; set; } = string.Empty;

    public virtual int PageId { get; set; }

    public virtual int? RoleId { get; set; }

    public virtual DateTime CreateDate { get; set; }

    public virtual int CreatorId { get; set; }

    public virtual Page Page { get; set; }

    public virtual UserArea UserArea { get; set; }

    public virtual Role? Role { get; set; }

    public virtual User Creator { get; set; }

}
```

FILE: PageAccessRule.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Cofoundry.Domain.Data">
    <class name="PageAccessRule" table="PageAccessRule" schema="{{schema}}">
        <id name="PageAccessRuleId" column="PageAccessRuleId" type="Int32">
            <generator class="native" />
        </id>
        <property name="UserAreaCode" insert="false" update="false" type="AnsiString">
            <column name="UserAreaCode" not-null="true" length="3" sql-type="char(3)" />
        </property>
        <property name="PageId" insert="false" update="false" not-null="true" type="Int32" />
        <property name="RoleId" insert="false" update="false" not-null="false" type="Int32" />
        <property name="CreateDate" not-null="true" type="DateTime" precision="7" />
        <property name="CreatorId" insert="false" update="false" not-null="true" type="Int32" />
        <many-to-one name="Page" class="Page" column="PageId" />
        <many-to-one name="UserArea" class="UserArea" column="UserAreaCode" />
        <many-to-one name="Role" class="Role" column="RoleId" />
        <many-to-one name="Creator" class="User" column="CreatorId" />
    </class>
</hibernate-mapping>
```

FILE: PageDirectory.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageDirectory
{
    public virtual int PageDirectoryId { get; set; }

    public virtual string? Name { get; set; }

    public virtual string UrlPath { get; set; } = string.Empty;

    public virtual int? ParentPageDirectoryId { get; set; }

    public virtual int AccessRuleViolationActionId { get; set; }

    public virtual string? UserAreaCodeForSignInRedirect { get; set; }

    public virtual DateTime CreateDate { get; set; }

    public virtual int CreatorId { get; set; }

    public virtual PageDirectory? ParentPageDirectory { get; set; }

    public virtual UserArea? UserAreaForSignInRedirect { get; set; }

    public virtual PageDirectoryPath PageDirectoryPath { get; set; }

    public virtual User Creator { get; set; }

    public virtual IList<Page> Pages { get; set; } = new List<Page>();

    public virtual IList<PageDirectory> ChildPageDirectories { get; set; } = new List<PageDirectory>();

    public virtual IList<PageDirectoryLocale> PageDirectoryLocales { get; set; } = new List<PageDirectoryLocale>();

    public virtual IList<PageDirectoryAccessRule> AccessRules { get; set; } = new List<PageDirectoryAccessRule>();

    public virtual IList<PageDirectoryClosure> AncestorPageDirectories { get; set; } = new List<PageDirectoryClosure>();

    public virtual IList<PageDirectoryClosure> DescendantPageDirectories { get; set; } = new List<PageDirectoryClosure>();

}
```

FILE: PageDirectory.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Cofoundry.Domain.Data">
    <class name="PageDirectory" table="PageDirectory" schema="{{schema}}">
        <id name="PageDirectoryId" column="PageDirectoryId" type="Int32">
            <generator class="native" />
        </id>
        <property name="Name" not-null="false" type="String" length="200" />
        <property name="UrlPath" not-null="true" type="String" length="200" />
        <property name="ParentPageDirectoryId" insert="false" update="false" not-null="false" type="Int32" />
        <property name="AccessRuleViolationActionId" not-null="true" type="Int32" />
        <property name="UserAreaCodeForSignInRedirect" insert="false" update="false" type="AnsiString">
            <column name="UserAreaCodeForSignInRedirect" not-null="false" length="3" sql-type="char(3)" />
        </property>
        <property name="CreateDate" not-null="true" type="DateTime" precision="7" />
        <property name="CreatorId" insert="false" update="false" not-null="true" type="Int32" />
        <many-to-one name="ParentPageDirectory" class="PageDirectory" column="ParentPageDirectoryId" />
        <many-to-one name="UserAreaForSignInRedirect" class="UserArea" column="UserAreaCodeForSignInRedirect" />
        <one-to-one name="PageDirectoryPath" class="PageDirectoryPath" property-ref="PageDirectory" />
        <many-to-one name="Creator" class="User" column="CreatorId" />
        <bag name="Pages" inverse="true">
            <key column="PageDirectoryId" />
            <one-to-many class="Page" />
        </bag>
        <bag name="ChildPageDirectories" inverse="true">
            <key column="ParentPageDirectoryId" />
            <one-to-many class="PageDirectory" />
        </bag>
        <bag name="PageDirectoryLocales" inverse="true">
            <key column="PageDirectoryId" />
            <one-to-many class="PageDirectoryLocale" />
        </bag>
        <bag name="AccessRules" inverse="true">
            <key column="PageDirectoryId" />
            <one-to-many class="PageDirectoryAccessRule" />
        </bag>
        <bag name="AncestorPageDirectories" inverse="true">
            <key column="DescendantPageDirectoryId" />
            <one-to-many class="PageDirectoryClosure" />
        </bag>
        <bag name="DescendantPageDirectories" inverse="true">
            <key column="AncestorPageDirectoryId" />
            <one-to-many class="PageDirectoryClosure" />
        </bag>
    </class>
</hibernate-mapping>
```

FILE: PageDirectoryPath.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageDirectoryPath
{
    public virtual int PageDirectoryId { get; set; }

    public virtual string FullUrlPath { get; set; } = string.Empty;

    public virtual int Depth { get; set; }

    public virtual PageDirectory PageDirectory { get; set; }

}
```

FILE: PageDirectoryPath.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Cofoundry.Domain.Data">
    <class name="PageDirectoryPath" table="PageDirectoryPath" schema="{{schema}}">
        <id name="PageDirectoryId" column="PageDirectoryId" type="Int32">
            <generator class="assigned" />
        </id>
        <property name="FullUrlPath" not-null="true" type="String" />
        <property name="Depth" not-null="true" type="Int32" />
        <many-to-one name="PageDirectory" class="PageDirectory" column="PageDirectoryId" unique="true" insert="false" update="false" />
    </class>
</hibernate-mapping>
```

FILE: PageDirectoryClosure.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

[Serializable]
public class PageDirectoryClosure
{
    public virtual int AncestorPageDirectoryId { get; set; }

    public virtual int DescendantPageDirectoryId { get; set; }

    public virtual int Distance { get; set; }

    public virtual PageDirectory AncestorPageDirectory { get; set; }

    public virtual PageDirectory DescendantPageDirectory { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not PageDirectoryClosure other)
        {
            return false;
        }

        return Equals(AncestorPageDirectoryId, other.AncestorPageDirectoryId)
            && Equals(DescendantPageDirectoryId, other.DescendantPageDirectoryId);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(AncestorPageDirectoryId, DescendantPageDirectoryId);
    }

}
```

FILE: PageDirectoryClosure.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Cofoundry.Domain.Data">
    <class name="PageDirectoryClosure" table="PageDirectoryClosure" schema="{{schema}}">
        <composite-id>
            <key-property name="AncestorPageDirectoryId" column="AncestorPageDirectoryId" type="Int32" />
            <key-property name="DescendantPageDirectoryId" column="DescendantPageDirectoryId" type="Int32" />
        </composite-id>
        <property name="Distance" not-null="true" type="Int32" />
        <many-to-one name="AncestorPageDirectory" class="PageDirectory" column="AncestorPageDirectoryId" insert="false" update="false" />
        <many-to-one name="DescendantPageDirectory" class="PageDirectory" column="DescendantPageDirectoryId" insert="false" update="false" />
    </class>
</hibernate-mapping>
```

FILE: PageDirectoryAccessRule.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageDirectoryAccessRule
{
    public virtual int PageDirectoryAccessRuleId { get; set; }

    public virtual string UserAreaCode { get; set; } = string.Empty;

    public virtual int PageDirectoryId { get; set; }

    public virtual int? RoleId { get; set; }

    public virtual DateTime CreateDate { get; set; }

    public virtual int CreatorId { get; set; }

    public virtual PageDirectory PageDirectory { get; set; }

    public virtual UserArea UserArea { get; set; }

    public virtual Role? Role { get; set; }

    public virtual User Creator { get; set; }

}
```

FILE: PageDirectoryAccessRule.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Cofoundry.Domain.Data">
    <class name="PageDirectoryAccessRule" table="PageDirectoryAccessRule" schema="{{schema}}">
        <id name="PageDirectoryAccessRuleId" column="PageDirectoryAccessRuleId" type="Int32">
            <generator class="native" />
        </id>
        <property name="UserAreaCode" insert="false" update="false" type="AnsiString">
            <column name="UserAreaCode" not-null="true" length="3" sql-type="char(3)" />
        </property>
        <property name="PageDirectoryId" insert="false" update="false" not-null="true" type="Int32" />
        <property name="RoleId" insert="false" update="false" not-null="false" type="Int32" />
        <property name="CreateDate" not-null="true" type="DateTime" precision="7" />
        <property name="CreatorId" insert="false" update="false" not-null="true" type="Int32" />
        <many-to-one name="PageDirectory" class="PageDirectory" column="PageDirectoryId" />
        <many-to-one name="UserArea" class="UserArea" column="UserAreaCode" />
        <many-to-one name="Role" class="Role" column="RoleId" />
        <many-to-one name="Creator" class="User" column="CreatorId" />
    </class>
</hibernate-mapping>
```

FILE: PageDirectoryLocale.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageDirectoryLocale
{
    public virtual int PageDirectoryLocaleId { get; set; }

    public virtual string UrlPath { get; set; } = string.Empty;

    public virtual int PageDirectoryId { get; set; }

    public virtual int LocaleId { get; set; }

    public virtual DateTime CreateDate { get; set; }

    public virtual int CreatorId { get; set; }

    public virtual PageDirectory PageDirectory { get; set; }

    public virtual Locale Locale { get; set; }

    public virtual User Creator { get; set; }

}
```

FILE: PageDirectoryLocale.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Cofoundry.Domain.Data">
    <class name="PageDirectoryLocale" table="PageDirectoryLocale" schema="{{schema}}">
        <id name="PageDirectoryLocaleId" column="PageDirectoryLocaleId" type="Int32">
            <generator class="native" />
        </id>
        <property name="UrlPath" not-null="true" type="String" length="64" />
        <property name="PageDirectoryId" insert="false" update="false" not-null="true" type="Int32" />
        <property name="LocaleId" insert="false" update="false" not-null="true" type="Int32" />
        <property name="CreateDate" not-null="true" type="DateTime" precision="7" />
        <property name="CreatorId" insert="false" update="false" not-null="true" type="Int32" />
        <many-to-one name="PageDirectory" class="PageDirectory" column="PageDirectoryId" />
        <many-to-one name="Locale" class="Locale" column="LocaleId" />
        <many-to-one name="Creator" class="User" column="CreatorId" />
    </class>
</hibernate-mapping>
```

FILE: PageBlockTypeTemplate.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageBlockTypeTemplate
{
    public virtual int PageBlockTypeTemplateId { get; set; }

    public virtual string Name { get; set; } = string.Empty;

    public virtual string FileName { get; set; } = string.Empty;

    public virtual int PageBlockTypeId { get; set; }

    public virtual string? Description { get; set; }

    public virtual DateTime CreateDate { get; set; }

    public virtual PageBlockType PageBlockType { get; set; }

}
```

FILE: PageBlockTypeTemplate.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Cofoundry.Domain.Data">
    <class name="PageBlockTypeTemplate" table="PageBlockTypeTemplate" schema="{{schema}}">
        <id name="PageBlockTypeTemplateId" column="PageBlockTypeTemplateId" type="Int32">
            <generator class="native" />
        </id>
        <property name="Name" not-null="true" type="String" length="50" />
        <property name="FileName" not-null="true" type="String" length="50" />
        <property name="PageBlockTypeId" insert="false" update="false" not-null="true" type="Int32" />
        <property name="Description" not-null="false" type="String" />
        <property name="CreateDate" not-null="true" type="DateTime" precision="7" />
        <many-to-one name="PageBlockType" class="PageBlockType" column="PageBlockTypeId" />
    </class>
</hibernate-mapping>
```

FILE: PageBlockType.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageBlockType
{
    public virtual int PageBlockTypeId { get; set; }

    public virtual string Name { get; set; } = string.Empty;

    public virtual string FileName { get; set; } = string.Empty;

    public virtual string? Description { get; set; }

    public virtual bool IsArchived { get; set; }

    public virtual DateTime CreateDate { get; set; }

    public virtual DateTime UpdateDate { get; set; }

    public virtual IList<PageBlockTypeTemplate> PageBlockTemplates { get; set; } = new List<PageBlockTypeTemplate>();

    public virtual IList<PageVersionBlock> PageVersionBlocks { get; set; } = new List<PageVersionBlock>();

}
```

FILE: PageBlockType.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Cofoundry.Domain.Data">
    <class name="PageBlockType" table="PageBlockType" schema="{{schema}}">
        <id name="PageBlockTypeId" column="PageBlockTypeId" type="Int32">
            <generator class="native" />
        </id>
        <property name="Name" not-null="true" type="String" length="50" />
        <property name="FileName" not-null="true" type="String" length="50" />
        <property name="Description" not-null="false" type="String" />
        <property name="IsArchived" not-null="true" type="Boolean" />
        <property name="CreateDate" not-null="true" type="DateTime" precision="7" />
        <property name="UpdateDate" not-null="true" type="DateTime" precision="7" />
        <bag name="PageBlockTemplates" inverse="true">
            <key column="PageBlockTypeId" />
            <one-to-many class="PageBlockTypeTemplate" />
        </bag>
        <bag name="PageVersionBlocks">
            <key column="PageTemplateRegionId" />
            <one-to-many class="PageVersionBlock" />
        </bag>
    </class>
</hibernate-mapping>
```

FILE: PageGroupItem.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

[Serializable]
public class PageGroupItem
{
    public virtual int PageId { get; set; }

    public virtual int PageGroupId { get; set; }

    public virtual int Ordering { get; set; }

    public virtual DateTime CreateDate { get; set; }

    public virtual int CreatorId { get; set; }

    public virtual Page Page { get; set; }

    public virtual PageGroup PageGroup { get; set; }

    public virtual User Creator { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not PageGroupItem other)
        {
            return false;
        }

        return Equals(PageId, other.PageId)
            && Equals(PageGroupId, other.PageGroupId);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(PageId, PageGroupId);
    }

}
```

FILE: PageGroupItem.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Cofoundry.Domain.Data">
    <class name="PageGroupItem" table="PageGroupItem" schema="{{schema}}">
        <composite-id>
            <key-property name="PageId" column="PageId" type="Int32" />
            <key-property name="PageGroupId" column="PageGroupId" type="Int32" />
        </composite-id>
        <property name="Ordering" not-null="true" type="Int32" />
        <property name="CreateDate" not-null="true" type="DateTime" precision="7" />
        <property name="CreatorId" insert="false" update="false" not-null="true" type="Int32" />
        <many-to-one name="Page" class="Page" column="PageId" insert="false" update="false" />
        <many-to-one name="PageGroup" class="PageGroup" column="PageGroupId" insert="false" update="false" />
        <many-to-one name="Creator" class="User" column="CreatorId" />
    </class>
</hibernate-mapping>
```

FILE: PageGroup.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageGroup
{
    public virtual int PageGroupId { get; set; }

    public virtual string GroupName { get; set; } = string.Empty;

    public virtual int? ParentGroupId { get; set; }

    public virtual DateTime CreateDate { get; set; }

    public virtual int CreatorId { get; set; }

    public virtual PageGroup? ParentPageGroup { get; set; }

    public virtual User Creator { get; set; }

    public virtual IList<PageGroupItem> PageGroupItems { get; set; } = new List<PageGroupItem>();

    public virtual IList<PageGroup> ChildPageGroups { get; set; } = new List<PageGroup>();

}
```

FILE: PageGroup.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Cofoundry.Domain.Data">
    <class name="PageGroup" table="PageGroup" schema="{{schema}}">
        <id name="PageGroupId" column="PageGroupId" type="Int32">
            <generator class="native" />
        </id>
        <property name="GroupName" not-null="true" type="String" length="64" />
        <property name="ParentGroupId" insert="false" update="false" column="ParentPageGroupId" not-null="false" type="Int32" />
        <property name="CreateDate" not-null="true" type="DateTime" precision="7" />
        <property name="CreatorId" insert="false" update="false" not-null="true" type="Int32" />
        <many-to-one name="ParentPageGroup" class="PageGroup" column="ParentPageGroupId" />
        <many-to-one name="Creator" class="User" column="CreatorId" />
        <bag name="PageGroupItems" inverse="true">
            <key column="PageGroupId" />
            <one-to-many class="PageGroupItem" />
        </bag>
        <bag name="ChildPageGroups" inverse="true">
            <key column="ParentPageGroupId" />
            <one-to-many class="PageGroup" />
        </bag>
    </class>
</hibernate-mapping>
```

FILE: PageTag.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

[Serializable]
public class PageTag
{
    public virtual int PageId { get; set; }

    public virtual int TagId { get; set; }

    public virtual DateTime CreateDate { get; set; }

    public virtual int CreatorId { get; set; }

    public virtual Page Page { get; set; }

    public virtual Tag Tag { get; set; }

    public virtual User Creator { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not PageTag other)
        {
            return false;
        }

        return Equals(PageId, other.PageId)
            && Equals(TagId, other.TagId);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(PageId, TagId);
    }

}
```

FILE: PageTag.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Cofoundry.Domain.Data">
    <class name="PageTag" table="PageTag" schema="{{schema}}">
        <composite-id>
            <key-property name="PageId" column="PageId" type="Int32" />
            <key-property name="TagId" column="TagId" type="Int32" />
        </composite-id>
        <property name="CreateDate" not-null="true" type="DateTime" precision="7" />
        <property name="CreatorId" insert="false" update="false" not-null="true" type="Int32" />
        <many-to-one name="Page" class="Page" column="PageId" insert="false" update="false" />
        <many-to-one name="Tag" class="Tag" column="TagId" insert="false" update="false" />
        <many-to-one name="Creator" class="User" column="CreatorId" />
    </class>
</hibernate-mapping>
```

FILE: PageVersion.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageVersion
{
    public virtual int PageVersionId { get; set; }

    public virtual string Title { get; set; } = string.Empty;

    public virtual string? MetaDescription { get; set; }

    public virtual string? OpenGraphTitle { get; set; }

    public virtual int PageId { get; set; }

    public virtual int PageTemplateId { get; set; }

    public virtual int DisplayVersion { get; set; }

    public virtual int WorkFlowStatusId { get; set; }

    public virtual bool ExcludeFromSitemap { get; set; }

    public virtual string? OpenGraphDescription { get; set; }

    public virtual int? OpenGraphImageId { get; set; }

    public virtual DateTime CreateDate { get; set; }

    public virtual int CreatorId { get; set; }

    public virtual Page Page { get; set; }

    public virtual PageTemplate PageTemplate { get; set; }

    public virtual ImageAsset? OpenGraphImageAsset { get; set; }

    public virtual User Creator { get; set; }

    public virtual IList<PagePublishStatusQuery> PagePublishStatusQueries { get; set; } = new List<PagePublishStatusQuery>();

    public virtual IList<PageVersionBlock> PageVersionBlocks { get; set; } = new List<PageVersionBlock>();

}
```

FILE: PageVersion.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Cofoundry.Domain.Data">
    <class name="PageVersion" table="PageVersion" schema="{{schema}}">
        <id name="PageVersionId" column="PageVersionId" type="Int32">
            <generator class="native" />
        </id>
        <property name="Title" not-null="true" type="String" length="300" />
        <property name="MetaDescription" not-null="true" type="String" length="300" />
        <property name="OpenGraphTitle" not-null="false" type="String" length="300" />
        <property name="PageId" insert="false" update="false" not-null="true" type="Int32" />
        <property name="PageTemplateId" insert="false" update="false" not-null="true" type="Int32" />
        <property name="DisplayVersion" not-null="true" type="Int32" />
        <property name="WorkFlowStatusId" not-null="true" type="Int32" />
        <property name="ExcludeFromSitemap" not-null="true" type="Boolean" />
        <property name="OpenGraphDescription" not-null="false" type="String" />
        <property name="OpenGraphImageId" insert="false" update="false" not-null="false" type="Int32" />
        <property name="CreateDate" not-null="true" type="DateTime" precision="7" />
        <property name="CreatorId" insert="false" update="false" not-null="true" type="Int32" />
        <many-to-one name="Page" class="Page" column="PageId" />
        <many-to-one name="PageTemplate" class="PageTemplate" column="PageTemplateId" />
        <many-to-one name="OpenGraphImageAsset" class="ImageAsset" column="OpenGraphImageId" />
        <many-to-one name="Creator" class="User" column="CreatorId" />
        <bag name="PagePublishStatusQueries">
            <key column="PageId" />
            <one-to-many class="PagePublishStatusQuery" />
        </bag>
        <bag name="PageVersionBlocks">
            <key column="PageTemplateRegionId" />
            <one-to-many class="PageVersionBlock" />
        </bag>
    </class>
</hibernate-mapping>
```

FILE: PageVersionBlock.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageVersionBlock
{
    public virtual int PageVersionBlockId { get; set; }

    public virtual string SerializedData { get; set; } = string.Empty;

    public virtual int PageVersionId { get; set; }

    public virtual int PageTemplateRegionId { get; set; }

    public virtual int PageBlockTypeId { get; set; }

    public virtual int Ordering { get; set; }

    public virtual int? PageBlockTypeTemplateId { get; set; }

    public virtual DateTime CreateDate { get; set; }

    public virtual int CreatorId { get; set; }

    public virtual DateTime UpdateDate { get; set; }

    public virtual PageVersion PageVersion { get; set; }

    public virtual PageTemplateRegion PageTemplateRegion { get; set; }

    public virtual PageBlockType PageBlockType { get; set; }

    public virtual PageBlockTypeTemplate? PageBlockTypeTemplate { get; set; }

    public virtual User Creator { get; set; }

}
```

FILE: PageVersionBlock.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Cofoundry.Domain.Data">
    <class name="PageVersionBlock" table="PageVersionBlock" schema="{{schema}}">
        <id name="PageVersionBlockId" column="PageVersionBlockId" type="Int32">
            <generator class="native" />
        </id>
        <property name="SerializedData" not-null="true" type="String" />
        <property name="PageVersionId" insert="false" update="false" not-null="true" type="Int32" />
        <property name="PageTemplateRegionId" insert="false" update="false" not-null="true" type="Int32" />
        <property name="PageBlockTypeId" insert="false" update="false" not-null="true" type="Int32" />
        <property name="Ordering" not-null="true" type="Int32" />
        <property name="PageBlockTypeTemplateId" insert="false" update="false" not-null="false" type="Int32" />
        <property name="CreateDate" not-null="true" type="DateTime" precision="7" />
        <property name="CreatorId" insert="false" update="false" not-null="true" type="Int32" />
        <property name="UpdateDate" not-null="true" type="DateTime" precision="7" />
        <many-to-one name="PageVersion" class="PageVersion" column="PageVersionId" />
        <many-to-one name="PageTemplateRegion" class="PageTemplateRegion" column="PageTemplateRegionId" />
        <many-to-one name="PageBlockType" class="PageBlockType" column="PageBlockTypeId" />
        <many-to-one name="PageBlockTypeTemplate" class="PageBlockTypeTemplate" column="PageBlockTypeTemplateId" />
        <many-to-one name="Creator" class="User" column="CreatorId" />
    </class>
</hibernate-mapping>
```

FILE: PagePublishStatusQuery.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

[Serializable]
public class PagePublishStatusQuery
{
    public virtual int PageId { get; set; }

    public virtual short PublishStatusQueryId { get; set; }

    public virtual int PageVersionId { get; set; }

    public virtual Page Page { get; set; }

    public virtual PageVersion PageVersion { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not PagePublishStatusQuery other)
        {
            return false;
        }

        return Equals(PageId, other.PageId)
            && Equals(PublishStatusQueryId, other.PublishStatusQueryId);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(PageId, PublishStatusQueryId);
    }

}
```

FILE: PagePublishStatusQuery.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Cofoundry.Domain.Data">
    <class name="PagePublishStatusQuery" table="PagePublishStatusQuery" schema="{{schema}}">
        <composite-id>
            <key-property name="PageId" column="PageId" type="Int32" />
            <key-property name="PublishStatusQueryId" column="PublishStatusQueryId" type="Int16" />
        </composite-id>
        <property name="PageVersionId" insert="false" update="false" not-null="true" type="Int32" />
        <many-to-one name="Page" class="Page" column="PageId" insert="false" update="false" />
        <many-to-one name="PageVersion" class="PageVersion" column="PageVersionId" />
    </class>
</hibernate-mapping>
```

FILE: Permission.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class Permission
{
    public virtual int PermissionId { get; set; }

    public virtual string PermissionCode { get; set; } = string.Empty;

    public virtual string? EntityDefinitionCode { get; set; }

    public virtual IList<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();

}
```

FILE: Permission.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Cofoundry.Domain.Data">
    <class name="Permission" table="Permission" schema="{{schema}}">
        <id name="PermissionId" column="PermissionId" type="Int32">
            <generator class="native" />
        </id>
        <property name="PermissionCode" type="AnsiString">
            <column name="PermissionCode" not-null="true" length="6" sql-type="char(6)" />
        </property>
        <property name="EntityDefinitionCode" type="AnsiString">
            <column name="EntityDefinitionCode" not-null="false" length="6" sql-type="char(6)" />
        </property>
        <bag name="RolePermissions">
            <key column="RoleId" />
            <one-to-many class="RolePermission" />
        </bag>
    </class>
</hibernate-mapping>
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

    public virtual UserArea UserArea { get; set; }

    public virtual IList<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();

    public virtual IList<PageAccessRule> PageAccessRules { get; set; } = new List<PageAccessRule>();

    public virtual IList<PageDirectoryAccessRule> PageDirectoryAccessRules { get; set; } = new List<PageDirectoryAccessRule>();

}
```

FILE: Role.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Cofoundry.Domain.Data">
    <class name="Role" table="Role" schema="{{schema}}">
        <id name="RoleId" column="RoleId" type="Int32">
            <generator class="native" />
        </id>
        <property name="Title" not-null="true" type="String" length="50" />
        <property name="RoleCode" type="AnsiString">
            <column name="RoleCode" not-null="false" length="3" sql-type="char(3)" />
        </property>
        <property name="UserAreaCode" insert="false" update="false" type="AnsiString">
            <column name="UserAreaCode" not-null="true" length="3" sql-type="char(3)" />
        </property>
        <many-to-one name="UserArea" class="UserArea" column="UserAreaCode" />
        <bag name="RolePermissions" inverse="true">
            <key column="RoleId" />
            <one-to-many class="RolePermission" />
        </bag>
        <bag name="PageAccessRules" inverse="true">
            <key column="RoleId" />
            <one-to-many class="PageAccessRule" />
        </bag>
        <bag name="PageDirectoryAccessRules" inverse="true">
            <key column="RoleId" />
            <one-to-many class="PageDirectoryAccessRule" />
        </bag>
    </class>
</hibernate-mapping>
```

FILE: RolePermission.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

[Serializable]
public class RolePermission
{
    public virtual int RoleId { get; set; }

    public virtual int PermissionId { get; set; }

    public virtual Role Role { get; set; }

    public virtual Permission Permission { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not RolePermission other)
        {
            return false;
        }

        return Equals(RoleId, other.RoleId)
            && Equals(PermissionId, other.PermissionId);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(RoleId, PermissionId);
    }

}
```

FILE: RolePermission.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Cofoundry.Domain.Data">
    <class name="RolePermission" table="RolePermission" schema="{{schema}}">
        <composite-id>
            <key-property name="RoleId" column="RoleId" type="Int32" />
            <key-property name="PermissionId" column="PermissionId" type="Int32" />
        </composite-id>
        <many-to-one name="Role" class="Role" column="RoleId" insert="false" update="false" />
        <many-to-one name="Permission" class="Permission" column="PermissionId" insert="false" update="false" />
    </class>
</hibernate-mapping>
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

FILE: Tag.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Cofoundry.Domain.Data">
    <class name="Tag" table="Tag" schema="{{schema}}">
        <id name="TagId" column="TagId" type="Int32">
            <generator class="native" />
        </id>
        <property name="TagText" not-null="true" type="String" length="32" />
        <property name="CreateDate" not-null="true" type="DateTime" precision="7" />
    </class>
</hibernate-mapping>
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

    public virtual string UserAreaCode { get; set; } = string.Empty;

    public virtual string SecurityStamp { get; set; } = string.Empty;

    public virtual int? EmailDomainId { get; set; }

    public virtual string? Password { get; set; }

    public virtual int? PasswordHashVersion { get; set; }

    public virtual DateTime? DeletedDate { get; set; }

    public virtual DateTime? DeactivatedDate { get; set; }

    public virtual DateTime LastPasswordChangeDate { get; set; }

    public virtual DateTime? LastSignInDate { get; set; }

    public virtual DateTime? PreviousSignInDate { get; set; }

    public virtual bool RequirePasswordChange { get; set; }

    public virtual int RoleId { get; set; }

    public virtual bool IsSystemAccount { get; set; }

    public virtual DateTime? AccountVerifiedDate { get; set; }

    public virtual DateTime CreateDate { get; set; }

    public virtual int? CreatorId { get; set; }

    public virtual EmailDomain? EmailDomain { get; set; }

    public virtual Role Role { get; set; }

    public virtual UserArea UserArea { get; set; }

    public virtual User? Creator { get; set; }

}
```

FILE: User.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Cofoundry.Domain.Data">
    <class name="User" table="`User`" schema="{{schema}}">
        <id name="UserId" column="UserId" type="Int32">
            <generator class="native" />
        </id>
        <property name="FirstName" not-null="false" type="String" length="32" />
        <property name="LastName" not-null="false" type="String" length="32" />
        <property name="DisplayName" not-null="false" type="String" length="150" />
        <property name="Email" not-null="false" type="String" length="150" />
        <property name="UniqueEmail" not-null="false" type="String" length="150" />
        <property name="Username" not-null="true" type="String" length="150" />
        <property name="UniqueUsername" not-null="true" type="String" length="150" />
        <property name="UserAreaCode" insert="false" update="false" type="AnsiString">
            <column name="UserAreaCode" not-null="true" length="3" sql-type="char(3)" />
        </property>
        <property name="SecurityStamp" not-null="true" type="String" />
        <property name="EmailDomainId" insert="false" update="false" not-null="false" type="Int32" />
        <property name="Password" not-null="false" type="String" />
        <property name="PasswordHashVersion" not-null="false" type="Int32" />
        <property name="DeletedDate" not-null="false" type="DateTime" precision="7" />
        <property name="DeactivatedDate" not-null="false" type="DateTime" precision="7" />
        <property name="LastPasswordChangeDate" not-null="true" type="DateTime" precision="7" />
        <property name="LastSignInDate" not-null="false" type="DateTime" precision="7" />
        <property name="PreviousSignInDate" not-null="false" type="DateTime" precision="7" />
        <property name="RequirePasswordChange" not-null="true" type="Boolean" />
        <property name="RoleId" insert="false" update="false" not-null="true" type="Int32" />
        <property name="IsSystemAccount" not-null="true" type="Boolean" />
        <property name="AccountVerifiedDate" not-null="false" type="DateTime" precision="7" />
        <property name="CreateDate" not-null="true" type="DateTime" precision="7" />
        <property name="CreatorId" insert="false" update="false" not-null="false" type="Int32" />
        <many-to-one name="EmailDomain" class="EmailDomain" column="EmailDomainId" />
        <many-to-one name="Role" class="Role" column="RoleId" />
        <many-to-one name="UserArea" class="UserArea" column="UserAreaCode" />
        <many-to-one name="Creator" class="User" column="CreatorId" />
    </class>
</hibernate-mapping>
```

FILE: UserArea.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class UserArea
{
    public virtual string UserAreaCode { get; set; } = string.Empty;

    public virtual string Name { get; set; } = string.Empty;

    public virtual IList<User> Users { get; set; } = new List<User>();

    public virtual IList<PageAccessRule> PageAccessRules { get; set; } = new List<PageAccessRule>();

    public virtual IList<PageDirectoryAccessRule> PageDirectoryAccessRules { get; set; } = new List<PageDirectoryAccessRule>();

}
```

FILE: UserArea.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Cofoundry.Domain.Data">
    <class name="UserArea" table="UserArea" schema="{{schema}}">
        <id name="UserAreaCode" type="AnsiString">
            <column name="UserAreaCode" length="3" sql-type="char(3)" />
            <generator class="assigned" />
        </id>
        <property name="Name" not-null="true" type="String" length="20" />
        <bag name="Users">
            <key column="EmailDomainId" />
            <one-to-many class="User" />
        </bag>
        <bag name="PageAccessRules">
            <key column="RoleId" />
            <one-to-many class="PageAccessRule" />
        </bag>
        <bag name="PageDirectoryAccessRules">
            <key column="RoleId" />
            <one-to-many class="PageDirectoryAccessRule" />
        </bag>
    </class>
</hibernate-mapping>
```

FILE: GetUserAsyncQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetUserAsyncQuery
{
public static IQuery GetUserAsync(ISession session, string userAreaCode, string uniqueUsername)
{
    return session.CreateQuery(
        """
        from User u
        where u.UserAreaCode = :userAreaCode and (u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null) and u.UniqueUsername = :uniqueUsername
        """)
        .SetParameter("userAreaCode", userAreaCode)
        .SetParameter("uniqueUsername", uniqueUsername)
        .SetMaxResults(1);
}
}
```

FILE: HqlQuery.hql | HqlQuery
```hql
from User u
where u.UserAreaCode = :userAreaCode and (u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null) and u.UniqueUsername = :uniqueUsername
```

FILE: GetUserAsyncLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetUserAsyncLinqQuery
{
public static IQueryable<User> GetUserAsync(ISession session, string userAreaCode, string uniqueUsername)
{
    return session.Query<User>()
        .Where(u => u.UserAreaCode == userAreaCode && (u.IsSystemAccount == false && u.DeletedDate == null && u.DeactivatedDate == null) && u.UniqueUsername == uniqueUsername)
        .Take(1);
}
}
```

FILE: GetAllLocalesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetAllLocalesQuery
{
public static IQuery GetAllLocales(ISession session)
{
    return session.CreateQuery(
        """
        from Locale l
        where l.IsActive = true
        order by l.LocaleName asc
        """);
}
}
```

FILE: HqlQuery2.hql | HqlQuery
```hql
from Locale l
where l.IsActive = true
order by l.LocaleName asc
```

FILE: GetAllLocalesLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetAllLocalesLinqQuery
{
public static IQueryable<Locale> GetAllLocales(ISession session)
{
    return session.Query<Locale>()
        .Where(l => l.IsActive == true)
        .OrderBy(l => l.LocaleName);
}
}
```

FILE: QueryQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class QueryQuery
{
public static IQuery Query(ISession session)
{
    return session.CreateQuery(
        """
        from PageBlockType p
        where p.IsArchived = false
        order by p.Name asc
        """);
}
}
```

FILE: HqlQuery3.hql | HqlQuery
```hql
from PageBlockType p
where p.IsArchived = false
order by p.Name asc
```

FILE: QueryLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class QueryLinqQuery
{
public static IQueryable<PageBlockType> Query(ISession session)
{
    return session.Query<PageBlockType>()
        .Where(p => p.IsArchived == false)
        .OrderBy(p => p.Name);
}
}
```

FILE: ExecuteAsyncQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsyncQuery
{
public static IQuery ExecuteAsync(ISession session)
{
    return session.CreateQuery(
        """
        from PageDirectory p
        """);
}
}
```

FILE: HqlQuery4.hql | HqlQuery
```hql
from PageDirectory p
```

FILE: ExecuteAsyncLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsyncLinqQuery
{
public static IQueryable<PageDirectory> ExecuteAsync(ISession session)
{
    return session.Query<PageDirectory>();
}
}
```

FILE: ExecuteAsync02Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync02Query
{
public static IQuery ExecuteAsync02(ISession session)
{
    return session.CreateQuery(
        """
        from PageGroup p
        order by p.GroupName asc
        """);
}
}
```

FILE: HqlQuery5.hql | HqlQuery
```hql
from PageGroup p
order by p.GroupName asc
```

FILE: ExecuteAsync02LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync02LinqQuery
{
public static IQueryable<PageGroup> ExecuteAsync02(ISession session)
{
    return session.Query<PageGroup>()
        .OrderBy(p => p.GroupName);
}
}
```

FILE: ExecuteAsync03Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync03Query
{
public static IQuery ExecuteAsync03(ISession session)
{
    return session.CreateQuery(
        """
        from PageGroup p
        order by p.GroupName asc
        """);
}
}
```

FILE: HqlQuery6.hql | HqlQuery
```hql
from PageGroup p
order by p.GroupName asc
```

FILE: ExecuteAsync03LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync03LinqQuery
{
public static IQueryable<PageGroup> ExecuteAsync03(ISession session)
{
    return session.Query<PageGroup>()
        .OrderBy(p => p.GroupName);
}
}
```

FILE: ExecuteAsync04Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync04Query
{
public static IQuery ExecuteAsync04(ISession session)
{
    return session.CreateQuery(
        """
        from PageTemplate p
        where p.IsArchived = false
        order by p.FileName asc
        """);
}
}
```

FILE: HqlQuery7.hql | HqlQuery
```hql
from PageTemplate p
where p.IsArchived = false
order by p.FileName asc
```

FILE: ExecuteAsync04LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync04LinqQuery
{
public static IQueryable<PageTemplate> ExecuteAsync04(ISession session)
{
    return session.Query<PageTemplate>()
        .Where(p => p.IsArchived == false)
        .OrderBy(p => p.FileName);
}
}
```

FILE: ExecuteAsync05Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync05Query
{
public static IQuery ExecuteAsync05(ISession session, int query_PageId)
{
    return session.CreateQuery(
        """
        from Page p
        where p.PageId = :query_PageId
        """)
        .SetParameter("query_PageId", query_PageId)
        .SetMaxResults(1);
}
}
```

FILE: HqlQuery8.hql | HqlQuery
```hql
from Page p
where p.PageId = :query_PageId
```

FILE: ExecuteAsync05LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync05LinqQuery
{
public static IQueryable<Page> ExecuteAsync05(ISession session, int query_PageId)
{
    return session.Query<Page>()
        .Where(p => p.PageId == query_PageId)
        .Take(1);
}
}
```

FILE: MapInheritedRulesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class MapInheritedRulesQuery
{
public static IQuery MapInheritedRules(ISession session, int dbPage_PageDirectoryId)
{
    return session.CreateQuery(
        """
        from PageDirectoryClosure p
        where p.DescendantPageDirectoryId = :dbPage_PageDirectoryId and (p.DescendantPageDirectoryId = :dbPage_PageDirectoryId and exists (from PageDirectoryAccessRule r where r.PageDirectoryId = p.AncestorPageDirectoryId))
        order by p.Distance desc
        """)
        .SetParameter("dbPage_PageDirectoryId", dbPage_PageDirectoryId);
}
}
```

FILE: HqlQuery9.hql | HqlQuery
```hql
from PageDirectoryClosure p
where p.DescendantPageDirectoryId = :dbPage_PageDirectoryId and (p.DescendantPageDirectoryId = :dbPage_PageDirectoryId and exists (from PageDirectoryAccessRule r where r.PageDirectoryId = p.AncestorPageDirectoryId))
order by p.Distance desc
```

FILE: MapInheritedRulesLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class MapInheritedRulesLinqQuery
{
public static IQueryable<PageDirectoryClosure> MapInheritedRules(ISession session, int dbPage_PageDirectoryId)
{
    return session.Query<PageDirectoryClosure>()
        .Where(p => p.DescendantPageDirectoryId == dbPage_PageDirectoryId && (p.DescendantPageDirectoryId == dbPage_PageDirectoryId && session.Query<PageDirectoryAccessRule>().Where(r => r.PageDirectoryId == p.AncestorPageDirectoryId).Any()))
        .OrderByDescending(p => p.Distance);
}
}
```

FILE: GetPageVersionByIdAsyncQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionByIdAsyncQuery
{
public static IQuery GetPageVersionByIdAsync(ISession session, int id)
{
    return session.CreateQuery(
        """
        select p
        from PageVersion p
            inner join PageTemplate p_PageTemplate with p.PageTemplateId = p_PageTemplate.PageTemplateId
        where p_PageTemplate.IsArchived = false and p.PageId = :id
        order by p.CreateDate desc
        """)
        .SetParameter("id", id)
        .SetMaxResults(1);
}
}
```

FILE: HqlQuery10.hql | HqlQuery
```hql
select p
from PageVersion p
    inner join PageTemplate p_PageTemplate with p.PageTemplateId = p_PageTemplate.PageTemplateId
where p_PageTemplate.IsArchived = false and p.PageId = :id
order by p.CreateDate desc
```

FILE: GetPageVersionByIdAsyncLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionByIdAsyncLinqQuery
{
public static IQueryable<PageVersion> GetPageVersionByIdAsync(ISession session, int id)
{
    return session.Query<PageVersion>()
        .Join(session.Query<PageTemplate>(), p => p.PageTemplateId, p_PageTemplate => p_PageTemplate.PageTemplateId, (p, p_PageTemplate) => new { p, p_PageTemplate })
        .Where(t => t.p_PageTemplate.IsArchived == false && t.p.PageId == id)
        .OrderByDescending(t => t.p.CreateDate)
        .Select(t => t.p)
        .Take(1);
}
}
```

FILE: ExecuteAsync06Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync06Query
{
public static IQuery ExecuteAsync06(ISession session, int query_PageDirectoryId)
{
    return session.CreateQuery(
        """
        from PageDirectory p
        where p.PageDirectoryId = :query_PageDirectoryId
        """)
        .SetParameter("query_PageDirectoryId", query_PageDirectoryId)
        .SetMaxResults(1);
}
}
```

FILE: HqlQuery11.hql | HqlQuery
```hql
from PageDirectory p
where p.PageDirectoryId = :query_PageDirectoryId
```

FILE: ExecuteAsync06LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync06LinqQuery
{
public static IQueryable<PageDirectory> ExecuteAsync06(ISession session, int query_PageDirectoryId)
{
    return session.Query<PageDirectory>()
        .Where(p => p.PageDirectoryId == query_PageDirectoryId)
        .Take(1);
}
}
```

FILE: MapInheritedRules02Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class MapInheritedRules02Query
{
public static IQuery MapInheritedRules02(ISession session, int dbPageDirectory_PageDirectoryId)
{
    return session.CreateQuery(
        """
        from PageDirectoryClosure p
        where p.DescendantPageDirectoryId = :dbPageDirectory_PageDirectoryId and p.AncestorPageDirectoryId <> p.DescendantPageDirectoryId and (p.DescendantPageDirectoryId = :dbPageDirectory_PageDirectoryId and exists (from PageDirectoryAccessRule r where r.PageDirectoryId = p.AncestorPageDirectoryId))
        order by p.Distance desc
        """)
        .SetParameter("dbPageDirectory_PageDirectoryId", dbPageDirectory_PageDirectoryId);
}
}
```

FILE: HqlQuery12.hql | HqlQuery
```hql
from PageDirectoryClosure p
where p.DescendantPageDirectoryId = :dbPageDirectory_PageDirectoryId and p.AncestorPageDirectoryId <> p.DescendantPageDirectoryId and (p.DescendantPageDirectoryId = :dbPageDirectory_PageDirectoryId and exists (from PageDirectoryAccessRule r where r.PageDirectoryId = p.AncestorPageDirectoryId))
order by p.Distance desc
```

FILE: MapInheritedRules02LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class MapInheritedRules02LinqQuery
{
public static IQueryable<PageDirectoryClosure> MapInheritedRules02(ISession session, int dbPageDirectory_PageDirectoryId)
{
    return session.Query<PageDirectoryClosure>()
        .Where(p => p.DescendantPageDirectoryId == dbPageDirectory_PageDirectoryId && p.AncestorPageDirectoryId != p.DescendantPageDirectoryId && (p.DescendantPageDirectoryId == dbPageDirectory_PageDirectoryId && session.Query<PageDirectoryAccessRule>().Where(r => r.PageDirectoryId == p.AncestorPageDirectoryId).Any()))
        .OrderByDescending(p => p.Distance);
}
}
```

FILE: ExecuteAsync07Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync07Query
{
public static IQuery ExecuteAsync07(ISession session, IEnumerable<int> query_PageDirectoryIds)
{
    return session.CreateQuery(
        """
        from PageDirectory p
        where p.PageDirectoryId in (:query_PageDirectoryIds)
        """)
        .SetParameterList("query_PageDirectoryIds", query_PageDirectoryIds);
}
}
```

FILE: HqlQuery13.hql | HqlQuery
```hql
from PageDirectory p
where p.PageDirectoryId in (:query_PageDirectoryIds)
```

FILE: ExecuteAsync07LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync07LinqQuery
{
public static IQueryable<PageDirectory> ExecuteAsync07(ISession session, IEnumerable<int> query_PageDirectoryIds)
{
    return session.Query<PageDirectory>()
        .Where(p => query_PageDirectoryIds.Contains(p.PageDirectoryId));
}
}
```

FILE: ExecuteAsync08Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync08Query
{
public static IQuery ExecuteAsync08(ISession session)
{
    return session.CreateQuery(
        """
        from PageDirectory p
        """);
}
}
```

FILE: HqlQuery14.hql | HqlQuery
```hql
from PageDirectory p
```

FILE: ExecuteAsync08LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync08LinqQuery
{
public static IQueryable<PageDirectory> ExecuteAsync08(ISession session)
{
    return session.Query<PageDirectory>();
}
}
```

FILE: GetPageVersionBlocksAsyncQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlocksAsyncQuery
{
public static IQuery GetPageVersionBlocksAsync(ISession session, int query_PageVersionId)
{
    return session.CreateQuery(
        """
        select p
        from PageVersionBlock p
            inner join PageBlockType p_PageBlockType with p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
        where p_PageBlockType.IsArchived = false and p.PageVersionId = :query_PageVersionId
        """)
        .SetParameter("query_PageVersionId", query_PageVersionId);
}
}
```

FILE: HqlQuery15.hql | HqlQuery
```hql
select p
from PageVersionBlock p
    inner join PageBlockType p_PageBlockType with p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
where p_PageBlockType.IsArchived = false and p.PageVersionId = :query_PageVersionId
```

FILE: GetPageVersionBlocksAsyncLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlocksAsyncLinqQuery
{
public static IQueryable<PageVersionBlock> GetPageVersionBlocksAsync(ISession session, int query_PageVersionId)
{
    return session.Query<PageVersionBlock>()
        .Join(session.Query<PageBlockType>(), p => p.PageBlockTypeId, p_PageBlockType => p_PageBlockType.PageBlockTypeId, (p, p_PageBlockType) => new { p, p_PageBlockType })
        .Where(t => t.p_PageBlockType.IsArchived == false && t.p.PageVersionId == query_PageVersionId)
        .Select(t => t.p);
}
}
```

FILE: QueryPageAsyncQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class QueryPageAsyncQuery
{
public static IQuery QueryPageAsync(ISession session, int query_PageId, int pageVersionId)
{
    return session.CreateQuery(
        """
        select p
        from PageVersion p
            inner join PageTemplate p_PageTemplate with p.PageTemplateId = p_PageTemplate.PageTemplateId
        where p_PageTemplate.IsArchived = false and p.PageId = :query_PageId and p.PageVersionId = :pageVersionId
        """)
        .SetParameter("query_PageId", query_PageId)
        .SetParameter("pageVersionId", pageVersionId)
        .SetMaxResults(1);
}
}
```

FILE: HqlQuery16.hql | HqlQuery
```hql
select p
from PageVersion p
    inner join PageTemplate p_PageTemplate with p.PageTemplateId = p_PageTemplate.PageTemplateId
where p_PageTemplate.IsArchived = false and p.PageId = :query_PageId and p.PageVersionId = :pageVersionId
```

FILE: QueryPageAsyncLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class QueryPageAsyncLinqQuery
{
public static IQueryable<PageVersion> QueryPageAsync(ISession session, int query_PageId, int pageVersionId)
{
    return session.Query<PageVersion>()
        .Join(session.Query<PageTemplate>(), p => p.PageTemplateId, p_PageTemplate => p_PageTemplate.PageTemplateId, (p, p_PageTemplate) => new { p, p_PageTemplate })
        .Where(t => t.p_PageTemplate.IsArchived == false && t.p.PageId == query_PageId && t.p.PageVersionId == pageVersionId)
        .Select(t => t.p)
        .Take(1);
}
}
```

FILE: GetPageBlocksAsyncQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageBlocksAsyncQuery
{
public static IQuery GetPageBlocksAsync(ISession session, int page_PageVersionId)
{
    return session.CreateQuery(
        """
        select p
        from PageVersionBlock p
            inner join PageBlockType p_PageBlockType with p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
        where p_PageBlockType.IsArchived = false and p.PageVersionId = :page_PageVersionId
        """)
        .SetParameter("page_PageVersionId", page_PageVersionId);
}
}
```

FILE: HqlQuery17.hql | HqlQuery
```hql
select p
from PageVersionBlock p
    inner join PageBlockType p_PageBlockType with p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
where p_PageBlockType.IsArchived = false and p.PageVersionId = :page_PageVersionId
```

FILE: GetPageBlocksAsyncLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageBlocksAsyncLinqQuery
{
public static IQueryable<PageVersionBlock> GetPageBlocksAsync(ISession session, int page_PageVersionId)
{
    return session.Query<PageVersionBlock>()
        .Join(session.Query<PageBlockType>(), p => p.PageBlockTypeId, p_PageBlockType => p_PageBlockType.PageBlockTypeId, (p, p_PageBlockType) => new { p, p_PageBlockType })
        .Where(t => t.p_PageBlockType.IsArchived == false && t.p.PageVersionId == page_PageVersionId)
        .Select(t => t.p);
}
}
```

FILE: GetPageBlocksAsync02Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageBlocksAsync02Query
{
public static IQuery GetPageBlocksAsync02(ISession session, IEnumerable<int> versionIds)
{
    return session.CreateQuery(
        """
        select p
        from PageVersionBlock p
            inner join PageBlockType p_PageBlockType with p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
        where p_PageBlockType.IsArchived = false and p.PageVersionId in (:versionIds)
        """)
        .SetParameterList("versionIds", versionIds);
}
}
```

FILE: HqlQuery18.hql | HqlQuery
```hql
select p
from PageVersionBlock p
    inner join PageBlockType p_PageBlockType with p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
where p_PageBlockType.IsArchived = false and p.PageVersionId in (:versionIds)
```

FILE: GetPageBlocksAsync02LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageBlocksAsync02LinqQuery
{
public static IQueryable<PageVersionBlock> GetPageBlocksAsync02(ISession session, IEnumerable<int> versionIds)
{
    return session.Query<PageVersionBlock>()
        .Join(session.Query<PageBlockType>(), p => p.PageBlockTypeId, p_PageBlockType => p_PageBlockType.PageBlockTypeId, (p, p_PageBlockType) => new { p, p_PageBlockType })
        .Where(t => t.p_PageBlockType.IsArchived == false && versionIds.Contains(t.p.PageVersionId))
        .Select(t => t.p);
}
}
```

FILE: QueryPageAsync02Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class QueryPageAsync02Query
{
public static IQuery QueryPageAsync02(ISession session, int query_PageId, int pageVersionId)
{
    return session.CreateQuery(
        """
        select p
        from PageVersion p
            inner join PageTemplate p_PageTemplate with p.PageTemplateId = p_PageTemplate.PageTemplateId
        where p_PageTemplate.IsArchived = false and p.PageId = :query_PageId and p.PageVersionId = :pageVersionId
        """)
        .SetParameter("query_PageId", query_PageId)
        .SetParameter("pageVersionId", pageVersionId)
        .SetMaxResults(1);
}
}
```

FILE: HqlQuery19.hql | HqlQuery
```hql
select p
from PageVersion p
    inner join PageTemplate p_PageTemplate with p.PageTemplateId = p_PageTemplate.PageTemplateId
where p_PageTemplate.IsArchived = false and p.PageId = :query_PageId and p.PageVersionId = :pageVersionId
```

FILE: QueryPageAsync02LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class QueryPageAsync02LinqQuery
{
public static IQueryable<PageVersion> QueryPageAsync02(ISession session, int query_PageId, int pageVersionId)
{
    return session.Query<PageVersion>()
        .Join(session.Query<PageTemplate>(), p => p.PageTemplateId, p_PageTemplate => p_PageTemplate.PageTemplateId, (p, p_PageTemplate) => new { p, p_PageTemplate })
        .Where(t => t.p_PageTemplate.IsArchived == false && t.p.PageId == query_PageId && t.p.PageVersionId == pageVersionId)
        .Select(t => t.p)
        .Take(1);
}
}
```

FILE: GetPagesAsyncQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPagesAsyncQuery
{
public static IQuery GetPagesAsync(ISession session)
{
    return session.CreateQuery(
        """
        from Page p
        """);
}
}
```

FILE: HqlQuery20.hql | HqlQuery
```hql
from Page p
```

FILE: GetPagesAsyncLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPagesAsyncLinqQuery
{
public static IQueryable<Page> GetPagesAsync(ISession session)
{
    return session.Query<Page>();
}
}
```

FILE: GetPageVersionsAsyncQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionsAsyncQuery
{
public static IQuery GetPageVersionsAsync(ISession session)
{
    return session.CreateQuery(
        """
        select p
        from PageVersion p
            inner join PageTemplate p_PageTemplate with p.PageTemplateId = p_PageTemplate.PageTemplateId
        where p_PageTemplate.IsArchived = false
        """);
}
}
```

FILE: HqlQuery21.hql | HqlQuery
```hql
select p
from PageVersion p
    inner join PageTemplate p_PageTemplate with p.PageTemplateId = p_PageTemplate.PageTemplateId
where p_PageTemplate.IsArchived = false
```

FILE: GetPageVersionsAsyncLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionsAsyncLinqQuery
{
public static IQueryable<PageVersion> GetPageVersionsAsync(ISession session)
{
    return session.Query<PageVersion>()
        .Join(session.Query<PageTemplate>(), p => p.PageTemplateId, p_PageTemplate => p_PageTemplate.PageTemplateId, (p, p_PageTemplate) => new { p, p_PageTemplate })
        .Where(t => t.p_PageTemplate.IsArchived == false)
        .Select(t => t.p);
}
}
```

FILE: GetPageTemplatesAsyncQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplatesAsyncQuery
{
public static IQuery GetPageTemplatesAsync(ISession session)
{
    return session.CreateQuery(
        """
        from PageTemplate p
        where p.IsArchived = false
        """);
}
}
```

FILE: HqlQuery22.hql | HqlQuery
```hql
from PageTemplate p
where p.IsArchived = false
```

FILE: GetPageTemplatesAsyncLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplatesAsyncLinqQuery
{
public static IQueryable<PageTemplate> GetPageTemplatesAsync(ISession session)
{
    return session.Query<PageTemplate>()
        .Where(p => p.IsArchived == false);
}
}
```

FILE: GetAccessRulesAsyncQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetAccessRulesAsyncQuery
{
public static IQuery GetAccessRulesAsync(ISession session)
{
    return session.CreateQuery(
        """
        from PageAccessRule p
        order by p.UserAreaCode asc, p.RoleId asc
        """);
}
}
```

FILE: HqlQuery23.hql | HqlQuery
```hql
from PageAccessRule p
order by p.UserAreaCode asc, p.RoleId asc
```

FILE: GetAccessRulesAsyncLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetAccessRulesAsyncLinqQuery
{
public static IQueryable<PageAccessRule> GetAccessRulesAsync(ISession session)
{
    return session.Query<PageAccessRule>()
        .OrderBy(p => p.UserAreaCode)
        .ThenBy(p => p.RoleId);
}
}
```

FILE: QueryPagesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class QueryPagesQuery
{
public static IQuery QueryPages(ISession session, short publishStatusQueryId, IEnumerable<int> query_PageIds)
{
    return session.CreateQuery(
        """
        from PagePublishStatusQuery p
            inner join PageVersion p_PageVersion with p.PageVersionId = p_PageVersion.PageVersionId
            inner join PageTemplate p_PageVersion_PageTemplate with p_PageVersion.PageTemplateId = p_PageVersion_PageTemplate.PageTemplateId
        where p.PublishStatusQueryId = :publishStatusQueryId and p_PageVersion_PageTemplate.IsArchived = false and p.PageId in (:query_PageIds)
        """)
        .SetParameter("publishStatusQueryId", publishStatusQueryId)
        .SetParameterList("query_PageIds", query_PageIds);
}
}
```

FILE: HqlQuery24.hql | HqlQuery
```hql
from PagePublishStatusQuery p
    inner join PageVersion p_PageVersion with p.PageVersionId = p_PageVersion.PageVersionId
    inner join PageTemplate p_PageVersion_PageTemplate with p_PageVersion.PageTemplateId = p_PageVersion_PageTemplate.PageTemplateId
where p.PublishStatusQueryId = :publishStatusQueryId and p_PageVersion_PageTemplate.IsArchived = false and p.PageId in (:query_PageIds)
```

FILE: QueryPagesLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class QueryPagesLinqQuery
{
public static IQueryable QueryPages(ISession session, short publishStatusQueryId, IEnumerable<int> query_PageIds)
{
    return session.Query<PagePublishStatusQuery>()
        .Join(session.Query<PageVersion>(), p => p.PageVersionId, p_PageVersion => p_PageVersion.PageVersionId, (p, p_PageVersion) => new { p, p_PageVersion })
        .Join(session.Query<PageTemplate>(), t => t.p_PageVersion.PageTemplateId, p_PageVersion_PageTemplate => p_PageVersion_PageTemplate.PageTemplateId, (t, p_PageVersion_PageTemplate) => new { t.p, t.p_PageVersion, p_PageVersion_PageTemplate })
        .Where(t => t.p.PublishStatusQueryId == publishStatusQueryId && t.p_PageVersion_PageTemplate.IsArchived == false && query_PageIds.Contains(t.p.PageId));
}
}
```

FILE: ExecuteAsync09Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync09Query
{
public static IQuery ExecuteAsync09(ISession session, int query_PageTemplateId)
{
    return session.CreateQuery(
        """
        from PageTemplate p
        where p.PageTemplateId = :query_PageTemplateId
        """)
        .SetParameter("query_PageTemplateId", query_PageTemplateId)
        .SetMaxResults(1);
}
}
```

FILE: HqlQuery25.hql | HqlQuery
```hql
from PageTemplate p
where p.PageTemplateId = :query_PageTemplateId
```

FILE: ExecuteAsync09LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync09LinqQuery
{
public static IQueryable<PageTemplate> ExecuteAsync09(ISession session, int query_PageTemplateId)
{
    return session.Query<PageTemplate>()
        .Where(p => p.PageTemplateId == query_PageTemplateId)
        .Take(1);
}
}
```

FILE: ExecuteAsync10Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync10Query
{
public static IQuery ExecuteAsync10(ISession session, IEnumerable<int> query_PageVersionBlockIds)
{
    return session.CreateQuery(
        """
        select p
        from PageVersionBlock p
            inner join PageBlockType p_PageBlockType with p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
        where p_PageBlockType.IsArchived = false and p.PageVersionBlockId in (:query_PageVersionBlockIds)
        """)
        .SetParameterList("query_PageVersionBlockIds", query_PageVersionBlockIds);
}
}
```

FILE: HqlQuery26.hql | HqlQuery
```hql
select p
from PageVersionBlock p
    inner join PageBlockType p_PageBlockType with p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
where p_PageBlockType.IsArchived = false and p.PageVersionBlockId in (:query_PageVersionBlockIds)
```

FILE: ExecuteAsync10LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync10LinqQuery
{
public static IQueryable<PageVersionBlock> ExecuteAsync10(ISession session, IEnumerable<int> query_PageVersionBlockIds)
{
    return session.Query<PageVersionBlock>()
        .Join(session.Query<PageBlockType>(), p => p.PageBlockTypeId, p_PageBlockType => p_PageBlockType.PageBlockTypeId, (p, p_PageBlockType) => new { p, p_PageBlockType })
        .Where(t => t.p_PageBlockType.IsArchived == false && query_PageVersionBlockIds.Contains(t.p.PageVersionBlockId))
        .Select(t => t.p);
}
}
```

FILE: GetOrderedBlockIdsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetOrderedBlockIdsQuery
{
public static IQuery GetOrderedBlockIds(ISession session, int pageVersionBlock_PageVersionId, int pageVersionBlock_PageTemplateRegionId)
{
    return session.CreateQuery(
        """
        select p.PageVersionBlockId as PageVersionBlockId
        from PageVersionBlock p
            inner join PageBlockType p_PageBlockType with p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
        where p_PageBlockType.IsArchived = false and (p.PageVersionId = :pageVersionBlock_PageVersionId and p.PageTemplateRegionId = :pageVersionBlock_PageTemplateRegionId)
        order by p.Ordering asc
        """)
        .SetParameter("pageVersionBlock_PageVersionId", pageVersionBlock_PageVersionId)
        .SetParameter("pageVersionBlock_PageTemplateRegionId", pageVersionBlock_PageTemplateRegionId);
}
}
```

FILE: HqlQuery27.hql | HqlQuery
```hql
select p.PageVersionBlockId as PageVersionBlockId
from PageVersionBlock p
    inner join PageBlockType p_PageBlockType with p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
where p_PageBlockType.IsArchived = false and (p.PageVersionId = :pageVersionBlock_PageVersionId and p.PageTemplateRegionId = :pageVersionBlock_PageTemplateRegionId)
order by p.Ordering asc
```

FILE: GetOrderedBlockIdsLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetOrderedBlockIdsLinqQuery
{
public static IQueryable GetOrderedBlockIds(ISession session, int pageVersionBlock_PageVersionId, int pageVersionBlock_PageTemplateRegionId)
{
    return session.Query<PageVersionBlock>()
        .Join(session.Query<PageBlockType>(), p => p.PageBlockTypeId, p_PageBlockType => p_PageBlockType.PageBlockTypeId, (p, p_PageBlockType) => new { p, p_PageBlockType })
        .Where(t => t.p_PageBlockType.IsArchived == false && (t.p.PageVersionId == pageVersionBlock_PageVersionId && t.p.PageTemplateRegionId == pageVersionBlock_PageTemplateRegionId))
        .OrderBy(t => t.p.Ordering)
        .Select(t => new { PageVersionBlockId = t.p.PageVersionBlockId });
}
}
```

FILE: QueryBlockQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class QueryBlockQuery
{
public static IQuery QueryBlock(ISession session, int pageVersionBlockId)
{
    return session.CreateQuery(
        """
        select p
        from PageVersionBlock p
            inner join PageBlockType p_PageBlockType with p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
        where p_PageBlockType.IsArchived = false and p.PageVersionBlockId = :pageVersionBlockId
        """)
        .SetParameter("pageVersionBlockId", pageVersionBlockId);
}
}
```

FILE: HqlQuery28.hql | HqlQuery
```hql
select p
from PageVersionBlock p
    inner join PageBlockType p_PageBlockType with p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
where p_PageBlockType.IsArchived = false and p.PageVersionBlockId = :pageVersionBlockId
```

FILE: QueryBlockLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class QueryBlockLinqQuery
{
public static IQueryable<PageVersionBlock> QueryBlock(ISession session, int pageVersionBlockId)
{
    return session.Query<PageVersionBlock>()
        .Join(session.Query<PageBlockType>(), p => p.PageBlockTypeId, p_PageBlockType => p_PageBlockType.PageBlockTypeId, (p, p_PageBlockType) => new { p, p_PageBlockType })
        .Where(t => t.p_PageBlockType.IsArchived == false && t.p.PageVersionBlockId == pageVersionBlockId)
        .Select(t => t.p);
}
}
```

FILE: ExecuteAsync11Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync11Query
{
public static IQuery ExecuteAsync11(ISession session, IEnumerable<int> query_PageVersionIds)
{
    return session.CreateQuery(
        """
        from PageVersion p
        where p.PageVersionId in (:query_PageVersionIds)
        """)
        .SetParameterList("query_PageVersionIds", query_PageVersionIds);
}
}
```

FILE: HqlQuery29.hql | HqlQuery
```hql
from PageVersion p
where p.PageVersionId in (:query_PageVersionIds)
```

FILE: ExecuteAsync11LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync11LinqQuery
{
public static IQueryable<PageVersion> ExecuteAsync11(ISession session, IEnumerable<int> query_PageVersionIds)
{
    return session.Query<PageVersion>()
        .Where(p => query_PageVersionIds.Contains(p.PageVersionId));
}
}
```

FILE: Query02Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class Query02Query
{
public static IQuery Query02(ISession session, int id)
{
    return session.CreateQuery(
        """
        select p
        from PageVersion p
            inner join PageTemplate p_PageTemplate with p.PageTemplateId = p_PageTemplate.PageTemplateId
        where p_PageTemplate.IsArchived = false and p.PageId = :id
        order by p.CreateDate desc
        """)
        .SetParameter("id", id);
}
}
```

FILE: HqlQuery30.hql | HqlQuery
```hql
select p
from PageVersion p
    inner join PageTemplate p_PageTemplate with p.PageTemplateId = p_PageTemplate.PageTemplateId
where p_PageTemplate.IsArchived = false and p.PageId = :id
order by p.CreateDate desc
```

FILE: Query02LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class Query02LinqQuery
{
public static IQueryable<PageVersion> Query02(ISession session, int id)
{
    return session.Query<PageVersion>()
        .Join(session.Query<PageTemplate>(), p => p.PageTemplateId, p_PageTemplate => p_PageTemplate.PageTemplateId, (p, p_PageTemplate) => new { p, p_PageTemplate })
        .Where(t => t.p_PageTemplate.IsArchived == false && t.p.PageId == id)
        .OrderByDescending(t => t.p.CreateDate)
        .Select(t => t.p);
}
}
```

FILE: GetRoleCodesAsyncQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetRoleCodesAsyncQuery
{
public static IQuery GetRoleCodesAsync(ISession session)
{
    return session.CreateQuery(
        """
        from Role r
        where r.RoleCode is not null
        """);
}
}
```

FILE: HqlQuery31.hql | HqlQuery
```hql
from Role r
where r.RoleCode is not null
```

FILE: GetRoleCodesAsyncLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetRoleCodesAsyncLinqQuery
{
public static IQueryable<Role> GetRoleCodesAsync(ISession session)
{
    return session.Query<Role>()
        .Where(r => r.RoleCode != null);
}
}
```

FILE: ExecuteAsync12Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync12Query
{
public static IQuery ExecuteAsync12(ISession session, int userId)
{
    return session.CreateQuery(
        """
        from User u
        where (u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null) and u.UserId = :userId
        """)
        .SetParameter("userId", userId)
        .SetMaxResults(1);
}
}
```

FILE: HqlQuery32.hql | HqlQuery
```hql
from User u
where (u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null) and u.UserId = :userId
```

FILE: ExecuteAsync12LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync12LinqQuery
{
public static IQueryable<User> ExecuteAsync12(ISession session, int userId)
{
    return session.Query<User>()
        .Where(u => (u.IsSystemAccount == false && u.DeletedDate == null && u.DeactivatedDate == null) && u.UserId == userId)
        .Take(1);
}
}
```

FILE: ExecuteAsync13Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync13Query
{
public static IQuery ExecuteAsync13(ISession session, int query_Id)
{
    return session.CreateQuery(
        """
        from Page p
        where p.PageId = :query_Id
        """)
        .SetParameter("query_Id", query_Id)
        .SetMaxResults(1);
}
}
```

FILE: HqlQuery33.hql | HqlQuery
```hql
from Page p
where p.PageId = :query_Id
```

FILE: ExecuteAsync13LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync13LinqQuery
{
public static IQueryable<Page> ExecuteAsync13(ISession session, int query_Id)
{
    return session.Query<Page>()
        .Where(p => p.PageId == query_Id)
        .Take(1);
}
}
```

FILE: ExecuteAsync14Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync14Query
{
public static IQuery ExecuteAsync14(ISession session, int query_Id)
{
    return session.CreateQuery(
        """
        from Page p
        where p.PageId = :query_Id
        """)
        .SetParameter("query_Id", query_Id)
        .SetMaxResults(1);
}
}
```

FILE: HqlQuery34.hql | HqlQuery
```hql
from Page p
where p.PageId = :query_Id
```

FILE: ExecuteAsync14LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync14LinqQuery
{
public static IQueryable<Page> ExecuteAsync14(ISession session, int query_Id)
{
    return session.Query<Page>()
        .Where(p => p.PageId == query_Id)
        .Take(1);
}
}
```

FILE: ExecuteAsync15Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync15Query
{
public static IQuery ExecuteAsync15(ISession session, int query_Id)
{
    return session.CreateQuery(
        """
        from PageDirectory p
        where p.PageDirectoryId = :query_Id
        """)
        .SetParameter("query_Id", query_Id)
        .SetMaxResults(1);
}
}
```

FILE: HqlQuery35.hql | HqlQuery
```hql
from PageDirectory p
where p.PageDirectoryId = :query_Id
```

FILE: ExecuteAsync15LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync15LinqQuery
{
public static IQueryable<PageDirectory> ExecuteAsync15(ISession session, int query_Id)
{
    return session.Query<PageDirectory>()
        .Where(p => p.PageDirectoryId == query_Id)
        .Take(1);
}
}
```

FILE: ExecuteAsync16Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync16Query
{
public static IQuery ExecuteAsync16(ISession session, int query_Id)
{
    return session.CreateQuery(
        """
        from PageDirectory p
        where p.PageDirectoryId = :query_Id
        """)
        .SetParameter("query_Id", query_Id)
        .SetMaxResults(1);
}
}
```

FILE: HqlQuery36.hql | HqlQuery
```hql
from PageDirectory p
where p.PageDirectoryId = :query_Id
```

FILE: ExecuteAsync16LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync16LinqQuery
{
public static IQueryable<PageDirectory> ExecuteAsync16(ISession session, int query_Id)
{
    return session.Query<PageDirectory>()
        .Where(p => p.PageDirectoryId == query_Id)
        .Take(1);
}
}
```

FILE: ExecuteAsync17Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync17Query
{
public static IQuery ExecuteAsync17(ISession session, int query_Id, int draft)
{
    return session.CreateQuery(
        """
        select p
        from PageVersion p
            inner join PageTemplate p_PageTemplate with p.PageTemplateId = p_PageTemplate.PageTemplateId
        where p_PageTemplate.IsArchived = false and p.PageId = :query_Id and p.WorkFlowStatusId = :draft
        """)
        .SetParameter("query_Id", query_Id)
        .SetParameter("draft", draft)
        .SetMaxResults(1);
}
}
```

FILE: HqlQuery37.hql | HqlQuery
```hql
select p
from PageVersion p
    inner join PageTemplate p_PageTemplate with p.PageTemplateId = p_PageTemplate.PageTemplateId
where p_PageTemplate.IsArchived = false and p.PageId = :query_Id and p.WorkFlowStatusId = :draft
```

FILE: ExecuteAsync17LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync17LinqQuery
{
public static IQueryable<PageVersion> ExecuteAsync17(ISession session, int query_Id, int draft)
{
    return session.Query<PageVersion>()
        .Join(session.Query<PageTemplate>(), p => p.PageTemplateId, p_PageTemplate => p_PageTemplate.PageTemplateId, (p, p_PageTemplate) => new { p, p_PageTemplate })
        .Where(t => t.p_PageTemplate.IsArchived == false && t.p.PageId == query_Id && t.p.WorkFlowStatusId == draft)
        .Select(t => t.p)
        .Take(1);
}
}
```

FILE: ExecuteAsync18Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync18Query
{
public static IQuery ExecuteAsync18(ISession session, int query_Id)
{
    return session.CreateQuery(
        """
        select p_PageBlockType.FileName as BlockTypeFileName
        from PageVersionBlock p
            inner join PageBlockType p_PageBlockType with p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
        where p.PageVersionBlockId = :query_Id
        """)
        .SetParameter("query_Id", query_Id)
        .SetMaxResults(1);
}
}
```

FILE: HqlQuery38.hql | HqlQuery
```hql
select p_PageBlockType.FileName as BlockTypeFileName
from PageVersionBlock p
    inner join PageBlockType p_PageBlockType with p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
where p.PageVersionBlockId = :query_Id
```

FILE: ExecuteAsync18LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync18LinqQuery
{
public static IQueryable ExecuteAsync18(ISession session, int query_Id)
{
    return session.Query<PageVersionBlock>()
        .Join(session.Query<PageBlockType>(), p => p.PageBlockTypeId, p_PageBlockType => p_PageBlockType.PageBlockTypeId, (p, p_PageBlockType) => new { p, p_PageBlockType })
        .Where(t => t.p.PageVersionBlockId == query_Id)
        .Select(t => new { BlockTypeFileName = t.p_PageBlockType.FileName })
        .Take(1);
}
}
```

FILE: ExecuteAsync19Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync19Query
{
public static IQuery ExecuteAsync19(ISession session, int query_Id)
{
    return session.CreateQuery(
        """
        from User u
        where u.DeletedDate is null and u.IsSystemAccount = false and u.UserId = :query_Id
        """)
        .SetParameter("query_Id", query_Id)
        .SetMaxResults(1);
}
}
```

FILE: HqlQuery39.hql | HqlQuery
```hql
from User u
where u.DeletedDate is null and u.IsSystemAccount = false and u.UserId = :query_Id
```

FILE: ExecuteAsync19LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync19LinqQuery
{
public static IQueryable<User> ExecuteAsync19(ISession session, int query_Id)
{
    return session.Query<User>()
        .Where(u => u.DeletedDate == null && u.IsSystemAccount == false && u.UserId == query_Id)
        .Take(1);
}
}
```

FILE: ExecuteAsync20Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync20Query
{
public static IQuery ExecuteAsync20(ISession session, int query_UserId)
{
    return session.CreateQuery(
        """
        from User u
        where u.UserId = :query_UserId
        """)
        .SetParameter("query_UserId", query_UserId)
        .SetMaxResults(1);
}
}
```

FILE: HqlQuery40.hql | HqlQuery
```hql
from User u
where u.UserId = :query_UserId
```

FILE: ExecuteAsync20LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync20LinqQuery
{
public static IQueryable<User> ExecuteAsync20(ISession session, int query_UserId)
{
    return session.Query<User>()
        .Where(u => u.UserId == query_UserId)
        .Take(1);
}
}
```

FILE: ExecuteAsync21Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync21Query
{
public static IQuery ExecuteAsync21(ISession session, string query_UserAreaCode, string email)
{
    return session.CreateQuery(
        """
        from User u
        where u.UserAreaCode = :query_UserAreaCode and u.Email = :email
        """)
        .SetParameter("query_UserAreaCode", query_UserAreaCode)
        .SetParameter("email", email)
        .SetMaxResults(1);
}
}
```

FILE: HqlQuery41.hql | HqlQuery
```hql
from User u
where u.UserAreaCode = :query_UserAreaCode and u.Email = :email
```

FILE: ExecuteAsync21LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync21LinqQuery
{
public static IQueryable<User> ExecuteAsync21(ISession session, string query_UserAreaCode, string email)
{
    return session.Query<User>()
        .Where(u => u.UserAreaCode == query_UserAreaCode && u.Email == email)
        .Take(1);
}
}
```

FILE: Query03Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class Query03Query
{
public static IQuery Query03(ISession session, int query_UserId)
{
    return session.CreateQuery(
        """
        from User u
        where u.UserId = :query_UserId
        """)
        .SetParameter("query_UserId", query_UserId);
}
}
```

FILE: HqlQuery42.hql | HqlQuery
```hql
from User u
where u.UserId = :query_UserId
```

FILE: Query03LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class Query03LinqQuery
{
public static IQueryable<User> Query03(ISession session, int query_UserId)
{
    return session.Query<User>()
        .Where(u => u.UserId == query_UserId);
}
}
```

FILE: ExecuteAsync22Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync22Query
{
public static IQuery ExecuteAsync22(ISession session, string query_UserAreaCode, string uniqueUsername)
{
    return session.CreateQuery(
        """
        from User u
        where u.UserAreaCode = :query_UserAreaCode and u.UniqueUsername = :uniqueUsername
        """)
        .SetParameter("query_UserAreaCode", query_UserAreaCode)
        .SetParameter("uniqueUsername", uniqueUsername)
        .SetMaxResults(1);
}
}
```

FILE: HqlQuery43.hql | HqlQuery
```hql
from User u
where u.UserAreaCode = :query_UserAreaCode and u.UniqueUsername = :uniqueUsername
```

FILE: ExecuteAsync22LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync22LinqQuery
{
public static IQueryable<User> ExecuteAsync22(ISession session, string query_UserAreaCode, string uniqueUsername)
{
    return session.Query<User>()
        .Where(u => u.UserAreaCode == query_UserAreaCode && u.UniqueUsername == uniqueUsername)
        .Take(1);
}
}
```

FILE: ExecuteAsync23Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync23Query
{
public static IQuery ExecuteAsync23(ISession session, int query_UserId)
{
    return session.CreateQuery(
        """
        from User u
        where u.UserId = :query_UserId
        """)
        .SetParameter("query_UserId", query_UserId)
        .SetMaxResults(1);
}
}
```

FILE: HqlQuery44.hql | HqlQuery
```hql
from User u
where u.UserId = :query_UserId
```

FILE: ExecuteAsync23LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class ExecuteAsync23LinqQuery
{
public static IQueryable<User> ExecuteAsync23(ISession session, int query_UserId)
{
    return session.Query<User>()
        .Where(u => u.UserId == query_UserId)
        .Take(1);
}
}
```

FILE: RunAdditionalValidationAsyncQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class RunAdditionalValidationAsyncQuery
{
public static IQuery RunAdditionalValidationAsync(ISession session, int userId)
{
    return session.CreateQuery(
        """
        select u.Email as Email
        from User u
        where u.UserId = :userId
        """)
        .SetParameter("userId", userId)
        .SetMaxResults(1);
}
}
```

FILE: HqlQuery45.hql | HqlQuery
```hql
select u.Email as Email
from User u
where u.UserId = :userId
```

FILE: RunAdditionalValidationAsyncLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class RunAdditionalValidationAsyncLinqQuery
{
public static IQueryable RunAdditionalValidationAsync(ISession session, int userId)
{
    return session.Query<User>()
        .Where(u => u.UserId == userId)
        .Select(u => new { Email = u.Email })
        .Take(1);
}
}
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Reached"
  ],
  "assumptions": [
    "Loss (unit CofoundryDbContext.cs, artifact CSharp): The call HasDefaultSchema(…) has an argument that is neither a literal, nameof nor a lambda naming a member, so what it states is not read and was dropped (decision 132).",
    "Loss (unit CofoundryDbContext.cs, artifact CSharp): The call MapCofoundryContent() is outside the fluent configuration the tool reads; it and the rest of its chain (ApplyConfiguration(…), ApplyConfiguration(…)) were dropped (decision 132).",
    "Loss (EmailDomain, unit EmailDomainMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (EmailDomain.CreateDate, unit EmailDomainMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (ImageAssetGroupItem, unit ImageAssetGroupItemMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (unit ImageAssetGroupItemMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'ImageAssetGroupItemMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (ImageAssetGroup, unit ImageAssetGroupMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (unit ImageAssetGroupMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'ImageAssetGroupMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (ImageAsset, unit ImageAssetMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (ImageAsset.VerificationToken, unit ImageAssetMap.cs, artifact CSharp): The call IsCharType(…) is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (ImageAsset.FileUpdateDate, unit ImageAssetMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (unit ImageAssetMap.cs, artifact CSharp): The statement 'UpdateAuditableMappingHelper.Map(builder);' in Configure of 'ImageAssetMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (ImageAssetTag, unit ImageAssetTagMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (unit ImageAssetTagMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'ImageAssetTagMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (Locale, unit LocaleMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (PageAccessRule, unit PageAccessRuleMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (PageAccessRule.UserAreaCode, unit PageAccessRuleMap.cs, artifact CSharp): The call IsCharType(…) is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (unit PageAccessRuleMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'PageAccessRuleMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (PageBlockType, unit PageBlockTypeMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (PageBlockType.Description, unit PageBlockTypeMap.cs, artifact CSharp): The call IsNVarCharMaxType() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (PageBlockType.CreateDate, unit PageBlockTypeMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (PageBlockType.UpdateDate, unit PageBlockTypeMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (PageBlockTypeTemplate, unit PageBlockTypeTemplateMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (PageBlockTypeTemplate.Description, unit PageBlockTypeTemplateMap.cs, artifact CSharp): The call IsNVarCharMaxType() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (PageBlockTypeTemplate.CreateDate, unit PageBlockTypeTemplateMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (PageDirectoryAccessRule, unit PageDirectoryAccessRuleMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (PageDirectoryAccessRule.UserAreaCode, unit PageDirectoryAccessRuleMap.cs, artifact CSharp): The call IsCharType(…) is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (unit PageDirectoryAccessRuleMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'PageDirectoryAccessRuleMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (PageDirectoryClosure, unit PageDirectoryClosureMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (PageDirectoryLocale, unit PageDirectoryLocaleMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (unit PageDirectoryLocaleMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'PageDirectoryLocaleMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (PageDirectory, unit PageDirectoryMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (unit PageDirectoryMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'PageDirectoryMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (PageDirectoryPath, unit PageDirectoryPathMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (PageDirectoryPath.FullUrlPath, unit PageDirectoryPathMap.cs, artifact CSharp): The call IsNVarCharMaxType() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (PageGroupItem, unit PageGroupItemMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (unit PageGroupItemMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'PageGroupItemMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (PageGroup, unit PageGroupMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (unit PageGroupMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'PageGroupMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (Page, unit PageMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (Page.PublishDate, unit PageMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (Page.LastPublishDate, unit PageMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (unit PageMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'PageMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (PagePublishStatusQuery, unit PagePublishStatusQueryMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (PageTag, unit PageTagMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (unit PageTagMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'PageTagMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (PageTemplate, unit PageTemplateMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (PageTemplate.Description, unit PageTemplateMap.cs, artifact CSharp): The call IsNVarCharMaxType() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (PageTemplate.CreateDate, unit PageTemplateMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (PageTemplate.UpdateDate, unit PageTemplateMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (PageTemplateRegion, unit PageTemplateRegionMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (PageTemplateRegion.CreateDate, unit PageTemplateRegionMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (PageTemplateRegion.UpdateDate, unit PageTemplateRegionMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (PageVersionBlock, unit PageVersionBlockMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (PageVersionBlock.SerializedData, unit PageVersionBlockMap.cs, artifact CSharp): The call IsNVarCharMaxType() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (unit PageVersionBlockMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'PageVersionBlockMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (PageVersion, unit PageVersionMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (unit PageVersionMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'PageVersionMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (Permission, unit PermissionMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (Permission.PermissionCode, unit PermissionMap.cs, artifact CSharp): The call IsCharType(…) is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (Permission.EntityDefinitionCode, unit PermissionMap.cs, artifact CSharp): The call IsCharType(…) is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (Role, unit RoleMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (Role.RoleCode, unit RoleMap.cs, artifact CSharp): The call IsCharType(…) is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (Role.UserAreaCode, unit RoleMap.cs, artifact CSharp): The call IsCharType(…) is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (RolePermission, unit RolePermissionMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (Tag, unit TagMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (Tag.CreateDate, unit TagMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (UserArea, unit UserAreaMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (UserArea.UserAreaCode, unit UserAreaMap.cs, artifact CSharp): The call IsCharType(…) is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (User, unit UserMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (User.Password, unit UserMap.cs, artifact CSharp): The call IsNVarCharMaxType() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (User.UserAreaCode, unit UserMap.cs, artifact CSharp): The call IsCharType(…) is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (User.SecurityStamp, unit UserMap.cs, artifact CSharp): The call IsNVarCharMaxType() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (User.LastSignInDate, unit UserMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (User.LastPasswordChangeDate, unit UserMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (User.PreviousSignInDate, unit UserMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (User.CreateDate, unit UserMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (User.DeactivatedDate, unit UserMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (User.DeletedDate, unit UserMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (unit CofoundryDbContext.cs, artifact CSharp): The class 'CofoundryDbContext' is the EF Core context, not an entity; its DbSet properties and OnModelCreating are read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit EmailDomainMap.cs, artifact CSharp): The class 'EmailDomainMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (ImageAsset.ImageAssetGroupItems, unit ImageAsset.cs, artifact CSharpEntity): The annotation [Obsolete] has no counterpart in the intermediate representation and was dropped.",
    "Loss (ImageAssetGroup, unit ImageAssetGroup.cs, artifact CSharpEntity): The class annotation [Obsolete] has no counterpart in the intermediate representation and was dropped.",
    "Loss (ImageAssetGroupItem, unit ImageAssetGroupItem.cs, artifact CSharpEntity): The class annotation [Obsolete] has no counterpart in the intermediate representation and was dropped.",
    "Loss (unit ImageAssetGroupItemMap.cs, artifact CSharp): The class 'ImageAssetGroupItemMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit ImageAssetGroupMap.cs, artifact CSharp): The class 'ImageAssetGroupMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit ImageAssetMap.cs, artifact CSharp): The class 'ImageAssetMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit ImageAssetTagMap.cs, artifact CSharp): The class 'ImageAssetTagMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit LocaleMap.cs, artifact CSharp): The class 'LocaleMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (Page.PageGroupItems, unit Page.cs, artifact CSharpEntity): The annotation [Obsolete] has no counterpart in the intermediate representation and was dropped.",
    "Loss (unit PageAccessRuleMap.cs, artifact CSharp): The class 'PageAccessRuleMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageBlockTypeMap.cs, artifact CSharp): The class 'PageBlockTypeMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageBlockTypeTemplateMap.cs, artifact CSharp): The class 'PageBlockTypeTemplateMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageDirectoryAccessRuleMap.cs, artifact CSharp): The class 'PageDirectoryAccessRuleMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageDirectoryClosureMap.cs, artifact CSharp): The class 'PageDirectoryClosureMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageDirectoryLocaleMap.cs, artifact CSharp): The class 'PageDirectoryLocaleMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageDirectoryMap.cs, artifact CSharp): The class 'PageDirectoryMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageDirectoryPathMap.cs, artifact CSharp): The class 'PageDirectoryPathMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (PageGroup, unit PageGroup.cs, artifact CSharpEntity): The class annotation [Obsolete] has no counterpart in the intermediate representation and was dropped.",
    "Loss (PageGroupItem, unit PageGroupItem.cs, artifact CSharpEntity): The class annotation [Obsolete] has no counterpart in the intermediate representation and was dropped.",
    "Loss (unit PageGroupItemMap.cs, artifact CSharp): The class 'PageGroupItemMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageGroupMap.cs, artifact CSharp): The class 'PageGroupMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageMap.cs, artifact CSharp): The class 'PageMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PagePublishStatusQueryMap.cs, artifact CSharp): The class 'PagePublishStatusQueryMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageTagMap.cs, artifact CSharp): The class 'PageTagMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageTemplateMap.cs, artifact CSharp): The class 'PageTemplateMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageTemplateRegionMap.cs, artifact CSharp): The class 'PageTemplateRegionMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageVersionBlockMap.cs, artifact CSharp): The class 'PageVersionBlockMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageVersionMap.cs, artifact CSharp): The class 'PageVersionMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PermissionMap.cs, artifact CSharp): The class 'PermissionMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit RoleMap.cs, artifact CSharp): The class 'RoleMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit RolePermissionMap.cs, artifact CSharp): The class 'RolePermissionMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit TagMap.cs, artifact CSharp): The class 'TagMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit UserAreaMap.cs, artifact CSharp): The class 'UserAreaMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit UserMap.cs, artifact CSharp): The class 'UserMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Convention (unit AuthenticateUserCredentialsQueryHandler.cs, artifact CSharp): The class 'AuthenticateUserCredentialsQueryHandler' hands a query over to the framework in its member 'GetUserAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetAllActiveLocalesQueryHandler.cs, artifact CSharp): The class 'GetAllActiveLocalesQueryHandler' hands a query over to the framework in its member 'GetAllLocales', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetAllPageBlockTypeSummariesQueryHandler.cs, artifact CSharp): The class 'GetAllPageBlockTypeSummariesQueryHandler' hands a query over to the framework in its member 'Query', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetAllPageDirectoryRoutesQueryHandler.cs, artifact CSharp): The class 'GetAllPageDirectoryRoutesQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetAllPageGroupMicroSummariesQueryHandler.cs, artifact CSharp): The class 'GetAllPageGroupMicroSummariesQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetAllPageGroupSummariesQueryHandler.cs, artifact CSharp): The class 'GetAllPageGroupSummariesQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetAllPageTemplateMicroSummariesQueryHandler.cs, artifact CSharp): The class 'GetAllPageTemplateMicroSummariesQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageAccessRuleSetDetailsByPageIdQueryHandler.cs, artifact CSharp): The class 'GetPageAccessRuleSetDetailsByPageIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageDetailsByIdQueryHandler.cs, artifact CSharp): The class 'GetPageDetailsByIdQueryHandler' hands a query over to the framework in its member 'GetPageVersionByIdAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.cs, artifact CSharp): The class 'GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.cs, artifact CSharp): The class 'GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageDirectoryTreeQueryHandler.cs, artifact CSharp): The class 'GetPageDirectoryTreeQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageRegionDetailsByPageVersionIdQueryHandler.cs, artifact CSharp): The class 'GetPageRegionDetailsByPageVersionIdQueryHandler' hands a query over to the framework in its member 'GetPageVersionBlocksAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageRenderDetailsByIdQueryHandler.cs, artifact CSharp): The class 'GetPageRenderDetailsByIdQueryHandler' hands a query over to the framework in its member 'QueryPageAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageRenderDetailsByIdRangeQueryHandler.cs, artifact CSharp): The class 'GetPageRenderDetailsByIdRangeQueryHandler' hands a query over to the framework in its member 'GetPageBlocksAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageRenderSummaryByIdQueryHandler.cs, artifact CSharp): The class 'GetPageRenderSummaryByIdQueryHandler' hands a query over to the framework in its member 'QueryPageAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageRouteLookupQueryHandler.cs, artifact CSharp): The class 'GetPageRouteLookupQueryHandler' hands a query over to the framework in its member 'GetPagesAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageSummariesByIdRangeQueryHandler.cs, artifact CSharp): The class 'GetPageSummariesByIdRangeQueryHandler' hands a query over to the framework in its member 'QueryPages', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageTemplateDetailsByIdQueryHandler.cs, artifact CSharp): The class 'GetPageTemplateDetailsByIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.cs, artifact CSharp): The class 'GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageVersionBlockRenderDetailsByIdQueryHandler.cs, artifact CSharp): The class 'GetPageVersionBlockRenderDetailsByIdQueryHandler' hands a query over to the framework in its member 'GetOrderedBlockIds', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.cs, artifact CSharp): The class 'GetPageVersionEntityMicroSummariesByIdRangeQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageVersionSummariesByPageIdQueryHandler.cs, artifact CSharp): The class 'GetPageVersionSummariesByPageIdQueryHandler' hands a query over to the framework in its member 'Query', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetRoleDetailsByRoleCodeQueryHandler.cs, artifact CSharp): The class 'GetRoleDetailsByRoleCodeQueryHandler' hands a query over to the framework in its member 'GetRoleCodesAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUpdateCurrentUserCommandByIdQueryHandler.cs, artifact CSharp): The class 'GetUpdateCurrentUserCommandByIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUpdatePageAccessRuleSetCommandByIdQueryHandler.cs, artifact CSharp): The class 'GetUpdatePageAccessRuleSetCommandByIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUpdatePageCommandByIdQueryHandler.cs, artifact CSharp): The class 'GetUpdatePageCommandByIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.cs, artifact CSharp): The class 'GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUpdatePageDirectoryCommandByIdQueryHandler.cs, artifact CSharp): The class 'GetUpdatePageDirectoryCommandByIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUpdatePageDraftVersionCommandByIdQueryHandler.cs, artifact CSharp): The class 'GetUpdatePageDraftVersionCommandByIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUpdatePageVersionBlockCommandByIdQueryHandler.cs, artifact CSharp): The class 'GetUpdatePageVersionBlockCommandByIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUpdateUserCommandByIdQueryHandler.cs, artifact CSharp): The class 'GetUpdateUserCommandByIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUserDetailsByIdQueryHandler.cs, artifact CSharp): The class 'GetUserDetailsByIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUserMicroSummaryByEmailQueryHandler.cs, artifact CSharp): The class 'GetUserMicroSummaryByEmailQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUserMicroSummaryByIdQueryHandler.cs, artifact CSharp): The class 'GetUserMicroSummaryByIdQueryHandler' hands a query over to the framework in its member 'Query', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUserMicroSummaryByUsernameQueryHandler.cs, artifact CSharp): The class 'GetUserMicroSummaryByUsernameQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUserSummaryByIdQueryHandler.cs, artifact CSharp): The class 'GetUserSummaryByIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit ValidateUserAccountVerificationByEmailQueryHandler.cs, artifact CSharp): The class 'ValidateUserAccountVerificationByEmailQueryHandler' hands a query over to the framework in its member 'RunAdditionalValidationAsync', so it is read as the code around its queries and not as an entity.",
    "Supplied (EmailDomain): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (EmailDomain.Name): Database type VarChar supplied by the database catalog from '{{schema}}.EmailDomain'.",
    "Supplied (EmailDomain.EmailDomainId): Database type Integer supplied by the database catalog from '{{schema}}.EmailDomain'.",
    "Supplied (EmailDomain.NameHash): Database type Binary supplied by the database catalog from '{{schema}}.EmailDomain'.",
    "Supplied (EmailDomain.NameHash): Length 32 supplied by the database catalog from '{{schema}}.EmailDomain'.",
    "Supplied (EmailDomain.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.EmailDomain'.",
    "Supplied (EmailDomain.CreateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.EmailDomain'.",
    "Supplied (ImageAssetGroupItem): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ImageAssetGroupItem.ImageAssetId): Database type Integer supplied by the database catalog from '{{schema}}.ImageAssetGroupItem'.",
    "Supplied (ImageAssetGroupItem.ImageAssetGroupId): Database type Integer supplied by the database catalog from '{{schema}}.ImageAssetGroupItem'.",
    "Supplied (ImageAssetGroupItem.Ordering): Database type Integer supplied by the database catalog from '{{schema}}.ImageAssetGroupItem'.",
    "Supplied (ImageAssetGroupItem.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.ImageAssetGroupItem'.",
    "Supplied (ImageAssetGroupItem.CreateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.ImageAssetGroupItem'.",
    "Supplied (ImageAssetGroupItem.CreatorId): Database type Integer supplied by the database catalog from '{{schema}}.ImageAssetGroupItem'.",
    "Supplied (ImageAssetGroup): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ImageAssetGroup.ImageAssetGroupId): Database type Integer supplied by the database catalog from '{{schema}}.ImageAssetGroup'.",
    "Supplied (ImageAssetGroup.GroupName): Database type VarChar supplied by the database catalog from '{{schema}}.ImageAssetGroup'.",
    "Supplied (ImageAssetGroup.ParentImageAssetGroupId): Database type Integer supplied by the database catalog from '{{schema}}.ImageAssetGroup'.",
    "Supplied (ImageAssetGroup.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.ImageAssetGroup'.",
    "Supplied (ImageAssetGroup.CreateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.ImageAssetGroup'.",
    "Supplied (ImageAssetGroup.CreatorId): Database type Integer supplied by the database catalog from '{{schema}}.ImageAssetGroup'.",
    "Supplied (ImageAsset): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ImageAsset.FileName): Database type VarChar supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.FileNameOnDisk): Database type VarChar supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.Title): Database type VarChar supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.FileExtension): Database type VarChar supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.VerificationToken): Database type Char supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.VerificationToken): Length 6 supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.DefaultAnchorLocation): Database type Integer supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.ImageAssetId): Database type Integer supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.WidthInPixels): Database type Integer supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.HeightInPixels): Database type Integer supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.FileSizeInBytes): Database type BigInt supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.FileUpdateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.FileUpdateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.CreateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.CreatorId): Database type Integer supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.UpdateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.UpdateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.UpdaterId): Database type Integer supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAssetTag): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ImageAssetTag.ImageAssetId): Database type Integer supplied by the database catalog from '{{schema}}.ImageAssetTag'.",
    "Supplied (ImageAssetTag.TagId): Database type Integer supplied by the database catalog from '{{schema}}.ImageAssetTag'.",
    "Supplied (ImageAssetTag.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.ImageAssetTag'.",
    "Supplied (ImageAssetTag.CreateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.ImageAssetTag'.",
    "Supplied (ImageAssetTag.CreatorId): Database type Integer supplied by the database catalog from '{{schema}}.ImageAssetTag'.",
    "Supplied (PageTemplate): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (PageTemplate.FileName): Database type VarChar supplied by the database catalog from '{{schema}}.PageTemplate'.",
    "Supplied (PageTemplate.Name): Database type VarChar supplied by the database catalog from '{{schema}}.PageTemplate'.",
    "Supplied (PageTemplate.FullPath): Database type VarChar supplied by the database catalog from '{{schema}}.PageTemplate'.",
    "Supplied (PageTemplate.CustomEntityDefinitionCode): Database type Char supplied by the database catalog from '{{schema}}.PageTemplate'.",
    "Supplied (PageTemplate.CustomEntityModelType): Database type VarChar supplied by the database catalog from '{{schema}}.PageTemplate'.",
    "Supplied (PageTemplate.PageTemplateId): Database type Integer supplied by the database catalog from '{{schema}}.PageTemplate'.",
    "Supplied (PageTemplate.PageTypeId): Database type Integer supplied by the database catalog from '{{schema}}.PageTemplate'.",
    "Supplied (PageTemplate.Description): Database type VarChar supplied by the database catalog from '{{schema}}.PageTemplate'.",
    "Supplied (PageTemplate.IsArchived): Database type Boolean supplied by the database catalog from '{{schema}}.PageTemplate'.",
    "Supplied (PageTemplate.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageTemplate'.",
    "Supplied (PageTemplate.CreateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.PageTemplate'.",
    "Supplied (PageTemplate.UpdateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageTemplate'.",
    "Supplied (PageTemplate.UpdateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.PageTemplate'.",
    "Supplied (PageTemplateRegion): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (PageTemplateRegion.Name): Database type VarChar supplied by the database catalog from '{{schema}}.PageTemplateRegion'.",
    "Supplied (PageTemplateRegion.PageTemplateRegionId): Database type Integer supplied by the database catalog from '{{schema}}.PageTemplateRegion'.",
    "Supplied (PageTemplateRegion.PageTemplateId): Database type Integer supplied by the database catalog from '{{schema}}.PageTemplateRegion'.",
    "Supplied (PageTemplateRegion.IsCustomEntityRegion): Database type Boolean supplied by the database catalog from '{{schema}}.PageTemplateRegion'.",
    "Supplied (PageTemplateRegion.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageTemplateRegion'.",
    "Supplied (PageTemplateRegion.CreateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.PageTemplateRegion'.",
    "Supplied (PageTemplateRegion.UpdateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageTemplateRegion'.",
    "Supplied (PageTemplateRegion.UpdateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.PageTemplateRegion'.",
    "Supplied (Locale): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Locale.LocaleId): Database type Integer supplied by the database catalog from '{{schema}}.Locale'.",
    "Supplied (Locale.IETFLanguageTag): Database type VarChar supplied by the database catalog from '{{schema}}.Locale'.",
    "Supplied (Locale.LocaleName): Database type VarChar supplied by the database catalog from '{{schema}}.Locale'.",
    "Supplied (Locale.ParentLocaleId): Database type Integer supplied by the database catalog from '{{schema}}.Locale'.",
    "Supplied (Locale.IsActive): Database type Boolean supplied by the database catalog from '{{schema}}.Locale'.",
    "Supplied (Page): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Page.UrlPath): Database type VarChar supplied by the database catalog from '{{schema}}.Page'.",
    "Supplied (Page.CustomEntityDefinitionCode): Database type Char supplied by the database catalog from '{{schema}}.Page'.",
    "Supplied (Page.PublishStatusCode): Database type Char supplied by the database catalog from '{{schema}}.Page'.",
    "Supplied (Page.PageId): Database type Integer supplied by the database catalog from '{{schema}}.Page'.",
    "Supplied (Page.PageDirectoryId): Database type Integer supplied by the database catalog from '{{schema}}.Page'.",
    "Supplied (Page.LocaleId): Database type Integer supplied by the database catalog from '{{schema}}.Page'.",
    "Supplied (Page.PageTypeId): Database type Integer supplied by the database catalog from '{{schema}}.Page'.",
    "Supplied (Page.PublishDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Page'.",
    "Supplied (Page.PublishDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.Page'.",
    "Supplied (Page.LastPublishDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Page'.",
    "Supplied (Page.LastPublishDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.Page'.",
    "Supplied (Page.AccessRuleViolationActionId): Database type Integer supplied by the database catalog from '{{schema}}.Page'.",
    "Supplied (Page.UserAreaCodeForSignInRedirect): Database type Char supplied by the database catalog from '{{schema}}.Page'.",
    "Supplied (Page.UserAreaCodeForSignInRedirect): Length 3 supplied by the database catalog from '{{schema}}.Page'.",
    "Supplied (Page.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Page'.",
    "Supplied (Page.CreateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.Page'.",
    "Supplied (Page.CreatorId): Database type Integer supplied by the database catalog from '{{schema}}.Page'.",
    "Supplied (PageAccessRule): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (PageAccessRule.UserAreaCode): Database type Char supplied by the database catalog from '{{schema}}.PageAccessRule'.",
    "Supplied (PageAccessRule.UserAreaCode): Length 3 supplied by the database catalog from '{{schema}}.PageAccessRule'.",
    "Supplied (PageAccessRule.PageAccessRuleId): Database type Integer supplied by the database catalog from '{{schema}}.PageAccessRule'.",
    "Supplied (PageAccessRule.PageId): Database type Integer supplied by the database catalog from '{{schema}}.PageAccessRule'.",
    "Supplied (PageAccessRule.RoleId): Database type Integer supplied by the database catalog from '{{schema}}.PageAccessRule'.",
    "Supplied (PageAccessRule.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageAccessRule'.",
    "Supplied (PageAccessRule.CreateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.PageAccessRule'.",
    "Supplied (PageAccessRule.CreatorId): Database type Integer supplied by the database catalog from '{{schema}}.PageAccessRule'.",
    "Supplied (PageDirectory): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (PageDirectory.PageDirectoryId): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectory'.",
    "Supplied (PageDirectory.Name): Database type VarChar supplied by the database catalog from '{{schema}}.PageDirectory'.",
    "Supplied (PageDirectory.UrlPath): Database type VarChar supplied by the database catalog from '{{schema}}.PageDirectory'.",
    "Supplied (PageDirectory.ParentPageDirectoryId): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectory'.",
    "Supplied (PageDirectory.AccessRuleViolationActionId): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectory'.",
    "Conflict (PageDirectory.AccessRuleViolationActionId): The source states the property is not nullable, the catalog column 'AccessRuleViolationActionId' is NULL. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (PageDirectory.UserAreaCodeForSignInRedirect): Database type Char supplied by the database catalog from '{{schema}}.PageDirectory'.",
    "Supplied (PageDirectory.UserAreaCodeForSignInRedirect): Length 3 supplied by the database catalog from '{{schema}}.PageDirectory'.",
    "Supplied (PageDirectory.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageDirectory'.",
    "Supplied (PageDirectory.CreateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.PageDirectory'.",
    "Supplied (PageDirectory.CreatorId): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectory'.",
    "Supplied (PageDirectoryPath): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (PageDirectoryPath.PageDirectoryId): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectoryPath'.",
    "Supplied (PageDirectoryPath.FullUrlPath): Database type VarChar supplied by the database catalog from '{{schema}}.PageDirectoryPath'.",
    "Supplied (PageDirectoryPath.Depth): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectoryPath'.",
    "Supplied (PageDirectoryClosure): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (PageDirectoryClosure.AncestorPageDirectoryId): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectoryClosure'.",
    "Supplied (PageDirectoryClosure.DescendantPageDirectoryId): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectoryClosure'.",
    "Supplied (PageDirectoryClosure.Distance): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectoryClosure'.",
    "Supplied (PageDirectoryAccessRule): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (PageDirectoryAccessRule.UserAreaCode): Database type Char supplied by the database catalog from '{{schema}}.PageDirectoryAccessRule'.",
    "Supplied (PageDirectoryAccessRule.UserAreaCode): Length 3 supplied by the database catalog from '{{schema}}.PageDirectoryAccessRule'.",
    "Supplied (PageDirectoryAccessRule.PageDirectoryAccessRuleId): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectoryAccessRule'.",
    "Supplied (PageDirectoryAccessRule.PageDirectoryId): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectoryAccessRule'.",
    "Supplied (PageDirectoryAccessRule.RoleId): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectoryAccessRule'.",
    "Supplied (PageDirectoryAccessRule.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageDirectoryAccessRule'.",
    "Supplied (PageDirectoryAccessRule.CreateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.PageDirectoryAccessRule'.",
    "Supplied (PageDirectoryAccessRule.CreatorId): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectoryAccessRule'.",
    "Supplied (PageDirectoryLocale): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (PageDirectoryLocale.PageDirectoryLocaleId): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectoryLocale'.",
    "Supplied (PageDirectoryLocale.UrlPath): Database type VarChar supplied by the database catalog from '{{schema}}.PageDirectoryLocale'.",
    "Supplied (PageDirectoryLocale.PageDirectoryId): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectoryLocale'.",
    "Supplied (PageDirectoryLocale.LocaleId): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectoryLocale'.",
    "Supplied (PageDirectoryLocale.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageDirectoryLocale'.",
    "Supplied (PageDirectoryLocale.CreateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.PageDirectoryLocale'.",
    "Supplied (PageDirectoryLocale.CreatorId): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectoryLocale'.",
    "Supplied (PageBlockTypeTemplate): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (PageBlockTypeTemplate.Name): Database type VarChar supplied by the database catalog from '{{schema}}.PageBlockTypeTemplate'.",
    "Supplied (PageBlockTypeTemplate.FileName): Database type VarChar supplied by the database catalog from '{{schema}}.PageBlockTypeTemplate'.",
    "Supplied (PageBlockTypeTemplate.PageBlockTypeTemplateId): Database type Integer supplied by the database catalog from '{{schema}}.PageBlockTypeTemplate'.",
    "Supplied (PageBlockTypeTemplate.PageBlockTypeId): Database type Integer supplied by the database catalog from '{{schema}}.PageBlockTypeTemplate'.",
    "Supplied (PageBlockTypeTemplate.Description): Database type VarChar supplied by the database catalog from '{{schema}}.PageBlockTypeTemplate'.",
    "Supplied (PageBlockTypeTemplate.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageBlockTypeTemplate'.",
    "Supplied (PageBlockTypeTemplate.CreateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.PageBlockTypeTemplate'.",
    "Supplied (PageBlockType): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (PageBlockType.Name): Database type VarChar supplied by the database catalog from '{{schema}}.PageBlockType'.",
    "Supplied (PageBlockType.FileName): Database type VarChar supplied by the database catalog from '{{schema}}.PageBlockType'.",
    "Supplied (PageBlockType.PageBlockTypeId): Database type Integer supplied by the database catalog from '{{schema}}.PageBlockType'.",
    "Supplied (PageBlockType.Description): Database type VarChar supplied by the database catalog from '{{schema}}.PageBlockType'.",
    "Supplied (PageBlockType.IsArchived): Database type Boolean supplied by the database catalog from '{{schema}}.PageBlockType'.",
    "Supplied (PageBlockType.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageBlockType'.",
    "Supplied (PageBlockType.CreateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.PageBlockType'.",
    "Supplied (PageBlockType.UpdateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageBlockType'.",
    "Supplied (PageBlockType.UpdateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.PageBlockType'.",
    "Supplied (PageGroupItem): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (PageGroupItem.PageId): Database type Integer supplied by the database catalog from '{{schema}}.PageGroupItem'.",
    "Supplied (PageGroupItem.PageGroupId): Database type Integer supplied by the database catalog from '{{schema}}.PageGroupItem'.",
    "Supplied (PageGroupItem.Ordering): Database type Integer supplied by the database catalog from '{{schema}}.PageGroupItem'.",
    "Supplied (PageGroupItem.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageGroupItem'.",
    "Supplied (PageGroupItem.CreateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.PageGroupItem'.",
    "Supplied (PageGroupItem.CreatorId): Database type Integer supplied by the database catalog from '{{schema}}.PageGroupItem'.",
    "Supplied (PageGroup): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (PageGroup.GroupName): Database type VarChar supplied by the database catalog from '{{schema}}.PageGroup'.",
    "Supplied (PageGroup.ParentGroupId): Database type Integer supplied by the database catalog from '{{schema}}.PageGroup'.",
    "Supplied (PageGroup.PageGroupId): Database type Integer supplied by the database catalog from '{{schema}}.PageGroup'.",
    "Supplied (PageGroup.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageGroup'.",
    "Supplied (PageGroup.CreateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.PageGroup'.",
    "Supplied (PageGroup.CreatorId): Database type Integer supplied by the database catalog from '{{schema}}.PageGroup'.",
    "Supplied (PageTag): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (PageTag.PageId): Database type Integer supplied by the database catalog from '{{schema}}.PageTag'.",
    "Supplied (PageTag.TagId): Database type Integer supplied by the database catalog from '{{schema}}.PageTag'.",
    "Supplied (PageTag.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageTag'.",
    "Supplied (PageTag.CreateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.PageTag'.",
    "Supplied (PageTag.CreatorId): Database type Integer supplied by the database catalog from '{{schema}}.PageTag'.",
    "Supplied (PageVersion): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (PageVersion.Title): Database type VarChar supplied by the database catalog from '{{schema}}.PageVersion'.",
    "Supplied (PageVersion.MetaDescription): Database type VarChar supplied by the database catalog from '{{schema}}.PageVersion'.",
    "Conflict (PageVersion.MetaDescription): The source states the property is not nullable, the catalog column 'MetaDescription' is NULL. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (PageVersion.OpenGraphTitle): Database type VarChar supplied by the database catalog from '{{schema}}.PageVersion'.",
    "Supplied (PageVersion.PageVersionId): Database type Integer supplied by the database catalog from '{{schema}}.PageVersion'.",
    "Supplied (PageVersion.PageId): Database type Integer supplied by the database catalog from '{{schema}}.PageVersion'.",
    "Supplied (PageVersion.PageTemplateId): Database type Integer supplied by the database catalog from '{{schema}}.PageVersion'.",
    "Supplied (PageVersion.DisplayVersion): Database type Integer supplied by the database catalog from '{{schema}}.PageVersion'.",
    "Supplied (PageVersion.WorkFlowStatusId): Database type Integer supplied by the database catalog from '{{schema}}.PageVersion'.",
    "Supplied (PageVersion.ExcludeFromSitemap): Database type Boolean supplied by the database catalog from '{{schema}}.PageVersion'.",
    "Supplied (PageVersion.OpenGraphDescription): Database type VarChar supplied by the database catalog from '{{schema}}.PageVersion'.",
    "Supplied (PageVersion.OpenGraphImageId): Database type Integer supplied by the database catalog from '{{schema}}.PageVersion'.",
    "Supplied (PageVersion.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageVersion'.",
    "Supplied (PageVersion.CreateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.PageVersion'.",
    "Supplied (PageVersion.CreatorId): Database type Integer supplied by the database catalog from '{{schema}}.PageVersion'.",
    "Supplied (PageVersionBlock): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (PageVersionBlock.SerializedData): Database type VarChar supplied by the database catalog from '{{schema}}.PageVersionBlock'.",
    "Supplied (PageVersionBlock.PageVersionBlockId): Database type Integer supplied by the database catalog from '{{schema}}.PageVersionBlock'.",
    "Supplied (PageVersionBlock.PageVersionId): Database type Integer supplied by the database catalog from '{{schema}}.PageVersionBlock'.",
    "Supplied (PageVersionBlock.PageTemplateRegionId): Database type Integer supplied by the database catalog from '{{schema}}.PageVersionBlock'.",
    "Supplied (PageVersionBlock.PageBlockTypeId): Database type Integer supplied by the database catalog from '{{schema}}.PageVersionBlock'.",
    "Supplied (PageVersionBlock.Ordering): Database type Integer supplied by the database catalog from '{{schema}}.PageVersionBlock'.",
    "Supplied (PageVersionBlock.PageBlockTypeTemplateId): Database type Integer supplied by the database catalog from '{{schema}}.PageVersionBlock'.",
    "Supplied (PageVersionBlock.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageVersionBlock'.",
    "Supplied (PageVersionBlock.CreateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.PageVersionBlock'.",
    "Supplied (PageVersionBlock.CreatorId): Database type Integer supplied by the database catalog from '{{schema}}.PageVersionBlock'.",
    "Supplied (PageVersionBlock.UpdateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageVersionBlock'.",
    "Supplied (PageVersionBlock.UpdateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.PageVersionBlock'.",
    "Supplied (PagePublishStatusQuery): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (PagePublishStatusQuery.PageId): Database type Integer supplied by the database catalog from '{{schema}}.PagePublishStatusQuery'.",
    "Supplied (PagePublishStatusQuery.PublishStatusQueryId): Database type SmallInt supplied by the database catalog from '{{schema}}.PagePublishStatusQuery'.",
    "Supplied (PagePublishStatusQuery.PageVersionId): Database type Integer supplied by the database catalog from '{{schema}}.PagePublishStatusQuery'.",
    "Supplied (Permission): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Permission.PermissionCode): Database type Char supplied by the database catalog from '{{schema}}.Permission'.",
    "Supplied (Permission.PermissionCode): Length 6 supplied by the database catalog from '{{schema}}.Permission'.",
    "Supplied (Permission.PermissionId): Database type Integer supplied by the database catalog from '{{schema}}.Permission'.",
    "Supplied (Permission.EntityDefinitionCode): Database type Char supplied by the database catalog from '{{schema}}.Permission'.",
    "Supplied (Permission.EntityDefinitionCode): Length 6 supplied by the database catalog from '{{schema}}.Permission'.",
    "Supplied (Role): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Role.Title): Database type VarChar supplied by the database catalog from '{{schema}}.Role'.",
    "Supplied (Role.RoleId): Database type Integer supplied by the database catalog from '{{schema}}.Role'.",
    "Supplied (Role.RoleCode): Database type Char supplied by the database catalog from '{{schema}}.Role'.",
    "Supplied (Role.RoleCode): Length 3 supplied by the database catalog from '{{schema}}.Role'.",
    "Supplied (Role.UserAreaCode): Database type Char supplied by the database catalog from '{{schema}}.Role'.",
    "Supplied (Role.UserAreaCode): Length 3 supplied by the database catalog from '{{schema}}.Role'.",
    "Supplied (RolePermission): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (RolePermission.RoleId): Database type Integer supplied by the database catalog from '{{schema}}.RolePermission'.",
    "Supplied (RolePermission.PermissionId): Database type Integer supplied by the database catalog from '{{schema}}.RolePermission'.",
    "Supplied (Tag): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Tag.TagText): Database type VarChar supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag.TagId): Database type Integer supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag.CreateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (User): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (User.FirstName): Database type VarChar supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.LastName): Database type VarChar supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.DisplayName): Database type VarChar supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.Email): Database type VarChar supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.UniqueEmail): Database type VarChar supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.Username): Database type VarChar supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.UniqueUsername): Database type VarChar supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.UserAreaCode): Database type Char supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.UserAreaCode): Length 3 supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.SecurityStamp): Database type VarChar supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.UserId): Database type Integer supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.EmailDomainId): Database type Integer supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.Password): Database type VarChar supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.PasswordHashVersion): Database type Integer supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.DeletedDate): Database type Timestamp supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.DeletedDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.DeactivatedDate): Database type Timestamp supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.DeactivatedDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.LastPasswordChangeDate): Database type Timestamp supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.LastPasswordChangeDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.LastSignInDate): Database type Timestamp supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.LastSignInDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.PreviousSignInDate): Database type Timestamp supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.PreviousSignInDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.RequirePasswordChange): Database type Boolean supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.RoleId): Database type Integer supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.IsSystemAccount): Database type Boolean supplied by the database catalog from '{{schema}}.User'.",
    "Conflict (User.IsSystemAccount): The source states the property is not nullable, the catalog column 'IsSystemAccount' is NULL. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (User.AccountVerifiedDate): Database type Timestamp supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.AccountVerifiedDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.CreateDate): Precision and scale (7, ) supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.CreatorId): Database type Integer supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (UserArea): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (UserArea.UserAreaCode): Database type Char supplied by the database catalog from '{{schema}}.UserArea'.",
    "Supplied (UserArea.UserAreaCode): Length 3 supplied by the database catalog from '{{schema}}.UserArea'.",
    "Supplied (UserArea.Name): Database type VarChar supplied by the database catalog from '{{schema}}.UserArea'.",
    "Conflict (UserArea.Name): The source states the property is not nullable, the catalog column 'Name' is NULL. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (ImageAssetGroupItem): The whole primary key of '{{schema}}.ImageAssetGroupItem' consists of two foreign keys, so the entity is marked as a junction table (decisions 005 and 015).",
    "Supplied (ImageAssetTag): The whole primary key of '{{schema}}.ImageAssetTag' consists of two foreign keys, so the entity is marked as a junction table (decisions 005 and 015).",
    "Supplied (PageDirectoryClosure): The whole primary key of '{{schema}}.PageDirectoryClosure' consists of two foreign keys, so the entity is marked as a junction table (decisions 005 and 015).",
    "Supplied (PageGroupItem): The whole primary key of '{{schema}}.PageGroupItem' consists of two foreign keys, so the entity is marked as a junction table (decisions 005 and 015).",
    "Supplied (PageTag): The whole primary key of '{{schema}}.PageTag' consists of two foreign keys, so the entity is marked as a junction table (decisions 005 and 015).",
    "Supplied (RolePermission): The whole primary key of '{{schema}}.RolePermission' consists of two foreign keys, so the entity is marked as a junction table (decisions 005 and 015).",
    "Conflict (ImageAsset.ImageAssetGroupItems): The source states key columns for the collection towards 'ImageAssetGroupItem' that do not match the catalog's FK_ImageAssetGroupItem_ImageAsset (ImageAssetId). The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Conflict (UserArea.PageAccessRules): The source states key columns for the collection towards 'PageAccessRule' that do not match the catalog's FK_PageAccessRule_UserArea (UserAreaCode). The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Conflict (UserArea.PageDirectoryAccessRules): The source states key columns for the collection towards 'PageDirectoryAccessRule' that do not match the catalog's FK_PageDirectoryAccessRule_UserArea (UserAreaCode). The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Conflict (Page.PageGroupItems): The source states key columns for the collection towards 'PageGroupItem' that do not match the catalog's FK_PageGroupItem_Page (PageId). The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Conflict (Page.PageVersions): The source states key columns for the collection towards 'PageVersion' that do not match the catalog's FK_PageVersion_Page (PageId). The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Conflict (PageBlockType.PageVersionBlocks): The source states key columns for the collection towards 'PageVersionBlock' that do not match the catalog's FK_PageVersionBlock_PageBlockType (PageBlockTypeId). The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Conflict (PageVersion.PageVersionBlocks): The source states key columns for the collection towards 'PageVersionBlock' that do not match the catalog's FK_PageVersionBlock_PageVersion (PageVersionId). The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Conflict (PageVersion.PagePublishStatusQueries): The source states key columns for the collection towards 'PagePublishStatusQuery' that do not match the catalog's FK_PagePublishStatusQuery_PageVersion (PageVersionId). The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Conflict (Permission.RolePermissions): The source states key columns for the collection towards 'RolePermission' that do not match the catalog's FK_RolePermission_Permission (PermissionId). The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Conflict (UserArea.Users): The source states key columns for the collection towards 'User' that do not match the catalog's FK_User_UserArea (UserAreaCode). The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Loss (ImageAsset): The class ImageAsset lists IUpdateAuditable first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what ImageAsset inherits from it - properties, possibly the key - the conversion does not see, and ImageAsset is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (ImageAssetGroup): The class ImageAssetGroup lists ICreateAuditable first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what ImageAssetGroup inherits from it - properties, possibly the key - the conversion does not see, and ImageAssetGroup is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (ImageAssetGroupItem): The class ImageAssetGroupItem lists ICreateAuditable first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what ImageAssetGroupItem inherits from it - properties, possibly the key - the conversion does not see, and ImageAssetGroupItem is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (ImageAssetTag): The class ImageAssetTag lists IEntityTag first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what ImageAssetTag inherits from it - properties, possibly the key - the conversion does not see, and ImageAssetTag is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (Page): The class Page lists IEntityAccessRestrictable<PageAccessRule> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Page inherits from it - properties, possibly the key - the conversion does not see, and Page is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (PageAccessRule): The class PageAccessRule lists IEntityAccessRule first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what PageAccessRule inherits from it - properties, possibly the key - the conversion does not see, and PageAccessRule is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (PageDirectory): The class PageDirectory lists IEntityAccessRestrictable<PageDirectoryAccessRule> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what PageDirectory inherits from it - properties, possibly the key - the conversion does not see, and PageDirectory is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (PageDirectoryAccessRule): The class PageDirectoryAccessRule lists IEntityAccessRule first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what PageDirectoryAccessRule inherits from it - properties, possibly the key - the conversion does not see, and PageDirectoryAccessRule is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (PageDirectoryLocale): The class PageDirectoryLocale lists ICreateAuditable first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what PageDirectoryLocale inherits from it - properties, possibly the key - the conversion does not see, and PageDirectoryLocale is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (PageGroup): The class PageGroup lists ICreateAuditable first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what PageGroup inherits from it - properties, possibly the key - the conversion does not see, and PageGroup is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (PageGroupItem): The class PageGroupItem lists ICreateAuditable first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what PageGroupItem inherits from it - properties, possibly the key - the conversion does not see, and PageGroupItem is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (PageTag): The class PageTag lists IEntityTag first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what PageTag inherits from it - properties, possibly the key - the conversion does not see, and PageTag is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (PageVersion): The class PageVersion lists ICreateAuditable first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what PageVersion inherits from it - properties, possibly the key - the conversion does not see, and PageVersion is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (PageVersionBlock): The class PageVersionBlock lists ICreateAuditable first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what PageVersionBlock inherits from it - properties, possibly the key - the conversion does not see, and PageVersionBlock is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Convention (ImageAsset.VerificationToken, artifact XML): NHibernate 5.7.0 registers no fixed-length string type ('AnsiStringFixedLength' is not in TypeFactory), so 'AnsiString' is written and the claim changes from fixed-length to variable-length character data (decision 019). The column carries the claim instead, as sql-type=\"char(6)\" - the spelling of SqlServer2022, which the artifact thereby names and the source did not (decision 086).",
    "Convention (PageTemplate.CustomEntityDefinitionCode, artifact XML): NHibernate 5.7.0 registers no fixed-length string type ('AnsiStringFixedLength' is not in TypeFactory), so 'AnsiString' is written and the claim changes from fixed-length to variable-length character data (decision 019). The column carries the claim instead, as sql-type=\"char(6)\" - the spelling of SqlServer2022, which the artifact thereby names and the source did not (decision 086).",
    "Convention (Page.CustomEntityDefinitionCode, artifact XML): NHibernate 5.7.0 registers no fixed-length string type ('AnsiStringFixedLength' is not in TypeFactory), so 'AnsiString' is written and the claim changes from fixed-length to variable-length character data (decision 019). The column carries the claim instead, as sql-type=\"char(6)\" - the spelling of SqlServer2022, which the artifact thereby names and the source did not (decision 086).",
    "Convention (Page.UserAreaCodeForSignInRedirect, artifact XML): NHibernate 5.7.0 registers no fixed-length string type ('AnsiStringFixedLength' is not in TypeFactory), so 'AnsiString' is written and the claim changes from fixed-length to variable-length character data (decision 019). The column carries the claim instead, as sql-type=\"char(3)\" - the spelling of SqlServer2022, which the artifact thereby names and the source did not (decision 086).",
    "Convention (PageAccessRule.UserAreaCode, artifact XML): NHibernate 5.7.0 registers no fixed-length string type ('AnsiStringFixedLength' is not in TypeFactory), so 'AnsiString' is written and the claim changes from fixed-length to variable-length character data (decision 019). The column carries the claim instead, as sql-type=\"char(3)\" - the spelling of SqlServer2022, which the artifact thereby names and the source did not (decision 086).",
    "Convention (PageDirectory.UserAreaCodeForSignInRedirect, artifact XML): NHibernate 5.7.0 registers no fixed-length string type ('AnsiStringFixedLength' is not in TypeFactory), so 'AnsiString' is written and the claim changes from fixed-length to variable-length character data (decision 019). The column carries the claim instead, as sql-type=\"char(3)\" - the spelling of SqlServer2022, which the artifact thereby names and the source did not (decision 086).",
    "Convention (PageDirectoryAccessRule.UserAreaCode, artifact XML): NHibernate 5.7.0 registers no fixed-length string type ('AnsiStringFixedLength' is not in TypeFactory), so 'AnsiString' is written and the claim changes from fixed-length to variable-length character data (decision 019). The column carries the claim instead, as sql-type=\"char(3)\" - the spelling of SqlServer2022, which the artifact thereby names and the source did not (decision 086).",
    "Convention (Permission.PermissionCode, artifact XML): NHibernate 5.7.0 registers no fixed-length string type ('AnsiStringFixedLength' is not in TypeFactory), so 'AnsiString' is written and the claim changes from fixed-length to variable-length character data (decision 019). The column carries the claim instead, as sql-type=\"char(6)\" - the spelling of SqlServer2022, which the artifact thereby names and the source did not (decision 086).",
    "Convention (Permission.EntityDefinitionCode, artifact XML): NHibernate 5.7.0 registers no fixed-length string type ('AnsiStringFixedLength' is not in TypeFactory), so 'AnsiString' is written and the claim changes from fixed-length to variable-length character data (decision 019). The column carries the claim instead, as sql-type=\"char(6)\" - the spelling of SqlServer2022, which the artifact thereby names and the source did not (decision 086).",
    "Convention (Role.RoleCode, artifact XML): NHibernate 5.7.0 registers no fixed-length string type ('AnsiStringFixedLength' is not in TypeFactory), so 'AnsiString' is written and the claim changes from fixed-length to variable-length character data (decision 019). The column carries the claim instead, as sql-type=\"char(3)\" - the spelling of SqlServer2022, which the artifact thereby names and the source did not (decision 086).",
    "Convention (Role.UserAreaCode, artifact XML): NHibernate 5.7.0 registers no fixed-length string type ('AnsiStringFixedLength' is not in TypeFactory), so 'AnsiString' is written and the claim changes from fixed-length to variable-length character data (decision 019). The column carries the claim instead, as sql-type=\"char(3)\" - the spelling of SqlServer2022, which the artifact thereby names and the source did not (decision 086).",
    "Convention (User.UserAreaCode, artifact XML): NHibernate 5.7.0 registers no fixed-length string type ('AnsiStringFixedLength' is not in TypeFactory), so 'AnsiString' is written and the claim changes from fixed-length to variable-length character data (decision 019). The column carries the claim instead, as sql-type=\"char(3)\" - the spelling of SqlServer2022, which the artifact thereby names and the source did not (decision 086).",
    "Convention (UserArea.UserAreaCode, artifact XML): NHibernate 5.7.0 registers no fixed-length string type ('AnsiStringFixedLength' is not in TypeFactory), so 'AnsiString' is written and the claim changes from fixed-length to variable-length character data (decision 019). The column carries the claim instead, as sql-type=\"char(3)\" - the spelling of SqlServer2022, which the artifact thereby names and the source did not (decision 086).",
    "Convention (query GetUserAsync, unit AuthenticateUserCredentialsQueryHandler.cs, artifact CSharpQuery): FirstOrDefaultAsync() is carried as Take(1), which selects the same row; that the caller receives it as a single value rather than as a list of one is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query Query, unit GetAllPageBlockTypeSummariesQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query ExecuteAsync, unit GetAllPageDirectoryRoutesQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query ExecuteAsync, unit GetAllPageDirectoryRoutesQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query ExecuteAsync02, unit GetAllPageGroupMicroSummariesQueryHandler.cs, artifact CSharpQuery): The projection 'new PageGroupMicroSummary()\n            {\n                Name = g.GroupName,\n                PageGroupId = g.PageGroupId,\n                ParentGroupId = g.ParentGroupId\n            }' is not a shape the query representation carries; the whole entity is materialized instead.",
    "Loss (query ExecuteAsync03, unit GetAllPageGroupSummariesQueryHandler.cs, artifact CSharpQuery): The projection 'new PageGroupSummaryQueryModel()\n            {\n                PageGroup = g,\n                Creator = g.Creator,\n                NumPages = g\n                    .PageGroupItems\n                    .Count()\n            }' is not a shape the query representation carries; the whole entity is materialized instead.",
    "Loss (query ExecuteAsync05, unit GetPageAccessRuleSetDetailsByPageIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Convention (query ExecuteAsync05, unit GetPageAccessRuleSetDetailsByPageIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query MapInheritedRules, unit GetPageAccessRuleSetDetailsByPageIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query MapInheritedRules, unit GetPageAccessRuleSetDetailsByPageIdQueryHandler.cs, artifact CSharpQuery): The query calls ThenInclude(), which the query representation does not carry; the call was left out.",
    "Loss (query MapInheritedRules, unit GetPageAccessRuleSetDetailsByPageIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query MapInheritedRules, unit GetPageAccessRuleSetDetailsByPageIdQueryHandler.cs, artifact CSharpQuery): The query calls ThenInclude(), which the query representation does not carry; the call was left out.",
    "Loss (query GetPageVersionByIdAsync, unit GetPageDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query GetPageVersionByIdAsync, unit GetPageDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query GetPageVersionByIdAsync, unit GetPageDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query GetPageVersionByIdAsync, unit GetPageDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls ThenInclude(), which the query representation does not carry; the call was left out.",
    "Loss (query GetPageVersionByIdAsync, unit GetPageDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query GetPageVersionByIdAsync, unit GetPageDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls ThenInclude(), which the query representation does not carry; the call was left out.",
    "Loss (query GetPageVersionByIdAsync, unit GetPageDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls ThenInclude(), which the query representation does not carry; the call was left out.",
    "Loss (query GetPageVersionByIdAsync, unit GetPageDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query GetPageVersionByIdAsync, unit GetPageDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls ThenInclude(), which the query representation does not carry; the call was left out.",
    "Loss (query GetPageVersionByIdAsync, unit GetPageDetailsByIdQueryHandler.cs, artifact CSharpQuery): The ordering key 'g.WorkFlowStatusId == (int)WorkFlowStatus.Draft' is not a column, an aggregate or an expression the query representation carries, and was dropped.",
    "Loss (query GetPageVersionByIdAsync, unit GetPageDetailsByIdQueryHandler.cs, artifact CSharpQuery): The ordering key 'g.WorkFlowStatusId == (int)WorkFlowStatus.Published' is not a column, an aggregate or an expression the query representation carries, and was dropped.",
    "Convention (query GetPageVersionByIdAsync, unit GetPageDetailsByIdQueryHandler.cs, artifact CSharpQuery): FirstOrDefaultAsync() is carried as Take(1), which selects the same row; that the caller receives it as a single value rather than as a list of one is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query ExecuteAsync06, unit GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Convention (query ExecuteAsync06, unit GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query MapInheritedRules02, unit GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query MapInheritedRules02, unit GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.cs, artifact CSharpQuery): The query calls ThenInclude(), which the query representation does not carry; the call was left out.",
    "Loss (query MapInheritedRules02, unit GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query MapInheritedRules02, unit GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.cs, artifact CSharpQuery): The query calls ThenInclude(), which the query representation does not carry; the call was left out.",
    "Loss (query ExecuteAsync07, unit GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.cs, artifact CSharpQuery): The projection 'new RootEntityMicroSummary()\n            {\n                RootEntityId = d.PageDirectoryId,\n                RootEntityTitle = d.Name ?? d.UrlPath,\n                EntityDefinitionName = definition.Name,\n                EntityDefinitionCode = definition.EntityDefinitionCode\n            }' is not a shape the query representation carries; the whole entity is materialized instead.",
    "Loss (query ExecuteAsync07, unit GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.cs, artifact CSharpQuery): The query calls ToDictionaryAsync(), which the query representation does not carry; the call was left out.",
    "Loss (query ExecuteAsync08, unit GetPageDirectoryTreeQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query ExecuteAsync08, unit GetPageDirectoryTreeQueryHandler.cs, artifact CSharpQuery): The projection 'new PageDirectoryTreeNodeQueryModel()\n               {\n                   Creator = d.Creator,\n                   PageDirectory = d,\n                   NumPages = d.Pages.Count()\n               }' is not a shape the query representation carries; the whole entity is materialized instead.",
    "Loss (query QueryPageAsync, unit GetPageRenderDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query QueryPageAsync, unit GetPageRenderDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query QueryPageAsync, unit GetPageRenderDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query QueryPageAsync, unit GetPageRenderDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls ThenInclude(), which the query representation does not carry; the call was left out.",
    "Convention (query QueryPageAsync, unit GetPageRenderDetailsByIdQueryHandler.cs, artifact CSharpQuery): FirstOrDefaultAsync() is carried as Take(1), which selects the same row; that the caller receives it as a single value rather than as a list of one is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query QueryPageAsync, unit GetPageRenderDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query reads 'pageVersionId', a local the member computes before the query as 'query.PageVersionId.Value'; the generated method takes it as a parameter, so its caller computes the value.",
    "Loss (query QueryPageAsync, unit GetPageRenderDetailsByIdQueryHandler.cs, artifact CSharpQuery): The member runs 'if (!query.PageVersionId.HasValue) { throw new Exception(\"A PageVersionId mus...' before the query, which may return or throw without running it; the generated method holds the query alone, so its caller keeps that condition.",
    "Loss (query QueryPageAsync, unit GetPageRenderDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query stands under 'if (query.PublishStatus == PublishStatusQuery.SpecificVersion)', which the generated method does not hold; its caller decides whether the query runs.",
    "Loss (query QueryPageAsync02, unit GetPageRenderSummaryByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Convention (query QueryPageAsync02, unit GetPageRenderSummaryByIdQueryHandler.cs, artifact CSharpQuery): FirstOrDefaultAsync() is carried as Take(1), which selects the same row; that the caller receives it as a single value rather than as a list of one is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query QueryPageAsync02, unit GetPageRenderSummaryByIdQueryHandler.cs, artifact CSharpQuery): The query reads 'pageVersionId', a local the member computes before the query as 'query.PageVersionId.Value'; the generated method takes it as a parameter, so its caller computes the value.",
    "Loss (query QueryPageAsync02, unit GetPageRenderSummaryByIdQueryHandler.cs, artifact CSharpQuery): The member runs 'if (!query.PageVersionId.HasValue) { throw new Exception(\"A PageVersionId mus...' before the query, which may return or throw without running it; the generated method holds the query alone, so its caller keeps that condition.",
    "Loss (query QueryPageAsync02, unit GetPageRenderSummaryByIdQueryHandler.cs, artifact CSharpQuery): The query stands under 'if (query.PublishStatus == PublishStatusQuery.SpecificVersion)', which the generated method does not hold; its caller decides whether the query runs.",
    "Loss (query GetPagesAsync, unit GetPageRouteLookupQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query GetPageVersionsAsync, unit GetPageRouteLookupQueryHandler.cs, artifact CSharpQuery): The projection 'new PageVersionQueryResult()\n            {\n                PageId = v.PageId,\n                PageVersionId = v.PageVersionId,\n                Title = v.Title,\n                WorkFlowStatusId = v.WorkFlowStatusId,\n                CreateDate = v.CreateDate,\n                ExcludeFromSitemap = v.ExcludeFromSitemap,\n                PageTemplateId = v.PageTemplateId,\n            }' is not a shape the query representation carries; the whole entity is materialized instead.",
    "Loss (query GetPageTemplatesAsync, unit GetPageRouteLookupQueryHandler.cs, artifact CSharpQuery): The projection 'new PageTemplateQueryResult()\n            {\n                PageTemplateId = t.PageTemplateId,\n                HasPageRegions = t.PageTemplateRegions.Any(s => !s.IsCustomEntityRegion),\n                HasCustomEntityRegions = t.PageTemplateRegions.Any(s => s.IsCustomEntityRegion)\n            }' is not a shape the query representation carries; the whole entity is materialized instead.",
    "Loss (query GetPageTemplatesAsync, unit GetPageRouteLookupQueryHandler.cs, artifact CSharpQuery): The query calls ToDictionaryAsync(), which the query representation does not carry; the call was left out.",
    "Loss (query QueryPages, unit GetPageSummariesByIdRangeQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query QueryPages, unit GetPageSummariesByIdRangeQueryHandler.cs, artifact CSharpQuery): The query calls ThenInclude(), which the query representation does not carry; the call was left out.",
    "Loss (query QueryPages, unit GetPageSummariesByIdRangeQueryHandler.cs, artifact CSharpQuery): The projected expression 'p.Page' uses 'p.Page', a navigation of the entity rather than a column, which no operand of the query representation stands for, and was dropped.",
    "Loss (query QueryPages, unit GetPageSummariesByIdRangeQueryHandler.cs, artifact CSharpQuery): The query reads 'publishStatusQueryId', a local the member computes before the query as '(short)PublishStatusQuery.Latest'; the generated method takes it as a parameter, so its caller computes the value.",
    "Loss (query ExecuteAsync09, unit GetPageTemplateDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Convention (query ExecuteAsync09, unit GetPageTemplateDetailsByIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query ExecuteAsync10, unit GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.cs, artifact CSharpQuery): The projection 'new ChildEntityMicroSummary()\n            {\n                ChildEntityId = m.PageVersionBlockId,\n                RootEntityId = m.PageVersion.PageId,\n                RootEntityTitle = m.PageVersion.Title,\n                EntityDefinitionCode = definition.EntityDefinitionCode,\n                EntityDefinitionName = definition.Name,\n                IsPreviousVersion = m.PageVersion.PagePublishStatusQueries.Count == 0\n            }' is not a shape the query representation carries; the whole entity is materialized instead.",
    "Loss (query ExecuteAsync10, unit GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.cs, artifact CSharpQuery): The query calls ToDictionaryAsync(), which the query representation does not carry; the call was left out.",
    "Loss (query ExecuteAsync11, unit GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.cs, artifact CSharpQuery): The projection 'new ChildEntityMicroSummary()\n            {\n                ChildEntityId = v.PageVersionId,\n                RootEntityId = v.PageId,\n                RootEntityTitle = v.Title,\n                EntityDefinitionCode = definition.EntityDefinitionCode,\n                EntityDefinitionName = definition.Name,\n                IsPreviousVersion = v.PagePublishStatusQueries.Count == 0 // not draft or latest published version\n            }' is not a shape the query representation carries; the whole entity is materialized instead.",
    "Loss (query ExecuteAsync11, unit GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.cs, artifact CSharpQuery): The query calls ToDictionaryAsync(), which the query representation does not carry; the call was left out.",
    "Loss (query Query02, unit GetPageVersionSummariesByPageIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query Query02, unit GetPageVersionSummariesByPageIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query Query02, unit GetPageVersionSummariesByPageIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query Query02, unit GetPageVersionSummariesByPageIdQueryHandler.cs, artifact CSharpQuery): The ordering key 'v.WorkFlowStatusId == (int)WorkFlowStatus.Draft' is not a column, an aggregate or an expression the query representation carries, and was dropped.",
    "Loss (query GetRoleCodesAsync, unit GetRoleDetailsByRoleCodeQueryHandler.cs, artifact CSharpQuery): The query calls ToDictionaryAsync(), which the query representation does not carry; the call was left out.",
    "Loss (query ExecuteAsync12, unit GetUpdateCurrentUserCommandByIdQueryHandler.cs, artifact CSharpQuery): The projection 'new UpdateCurrentUserCommand()\n            {\n                Email = u.Email,\n                FirstName = u.FirstName,\n                LastName = u.LastName\n            }' is not a shape the query representation carries; the whole entity is materialized instead.",
    "Convention (query ExecuteAsync12, unit GetUpdateCurrentUserCommandByIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query ExecuteAsync12, unit GetUpdateCurrentUserCommandByIdQueryHandler.cs, artifact CSharpQuery): The query reads 'userId', a local the member computes before the query as 'executionContext.UserContext.UserId.Value'; the generated method takes it as a parameter, so its caller computes the value.",
    "Loss (query ExecuteAsync12, unit GetUpdateCurrentUserCommandByIdQueryHandler.cs, artifact CSharpQuery): The member runs 'if (!executionContext.UserContext.UserId.HasValue) { return null; }' before the query, which may return or throw without running it; the generated method holds the query alone, so its caller keeps that condition.",
    "Loss (query ExecuteAsync13, unit GetUpdatePageAccessRuleSetCommandByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Convention (query ExecuteAsync13, unit GetUpdatePageAccessRuleSetCommandByIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query ExecuteAsync14, unit GetUpdatePageCommandByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query ExecuteAsync14, unit GetUpdatePageCommandByIdQueryHandler.cs, artifact CSharpQuery): The query calls ThenInclude(), which the query representation does not carry; the call was left out.",
    "Convention (query ExecuteAsync14, unit GetUpdatePageCommandByIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query ExecuteAsync15, unit GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Convention (query ExecuteAsync15, unit GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Convention (query ExecuteAsync16, unit GetUpdatePageDirectoryCommandByIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query ExecuteAsync17, unit GetUpdatePageDraftVersionCommandByIdQueryHandler.cs, artifact CSharpQuery): The projection 'new UpdatePageDraftVersionCommand\n            {\n                MetaDescription = v.MetaDescription,\n                OpenGraphDescription = v.OpenGraphDescription,\n                OpenGraphImageId = v.OpenGraphImageId,\n                OpenGraphTitle = v.OpenGraphTitle,\n                PageId = v.PageId,\n                ShowInSiteMap = !v.ExcludeFromSitemap,\n                Title = v.Title\n            }' is not a shape the query representation carries; the whole entity is materialized instead.",
    "Convention (query ExecuteAsync17, unit GetUpdatePageDraftVersionCommandByIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query ExecuteAsync17, unit GetUpdatePageDraftVersionCommandByIdQueryHandler.cs, artifact CSharpQuery): The query reads 'draft', a local the member computes before the query as '(int)WorkFlowStatus.Draft'; the generated method takes it as a parameter, so its caller computes the value.",
    "Loss (query ExecuteAsync18, unit GetUpdatePageVersionBlockCommandByIdQueryHandler.cs, artifact CSharpQuery): The projected expression 'b' is not a column, an aggregate or an expression the query representation carries, and was dropped.",
    "Convention (query ExecuteAsync18, unit GetUpdatePageVersionBlockCommandByIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Convention (query ExecuteAsync19, unit GetUpdateUserCommandByIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query ExecuteAsync20, unit GetUserDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query ExecuteAsync20, unit GetUserDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Convention (query ExecuteAsync20, unit GetUserDetailsByIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Convention (query ExecuteAsync21, unit GetUserMicroSummaryByEmailQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query ExecuteAsync21, unit GetUserMicroSummaryByEmailQueryHandler.cs, artifact CSharpQuery): The query reads 'email', a local the member computes before the query as '_userDataFormatter.NormalizeEmail(query.UserAreaCode, query.Email)'; the generated method takes it as a parameter, so its caller computes the value.",
    "Loss (query ExecuteAsync21, unit GetUserMicroSummaryByEmailQueryHandler.cs, artifact CSharpQuery): The member runs 'if (string.IsNullOrWhiteSpace(query.Email)) { return null; }' before the query, which may return or throw without running it; the generated method holds the query alone, so its caller keeps that condition.",
    "Loss (query ExecuteAsync21, unit GetUserMicroSummaryByEmailQueryHandler.cs, artifact CSharpQuery): The member runs 'if (email == null) { return null; }' before the query, which may return or throw without running it; the generated method holds the query alone, so its caller keeps that condition.",
    "Convention (query ExecuteAsync22, unit GetUserMicroSummaryByUsernameQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query ExecuteAsync22, unit GetUserMicroSummaryByUsernameQueryHandler.cs, artifact CSharpQuery): The query reads 'uniqueUsername', a local the member computes before the query as '_userDataFormatter.UniquifyUsername(query.UserAreaCode, query.Username)'; the generated method takes it as a parameter, so its caller computes the value.",
    "Loss (query ExecuteAsync22, unit GetUserMicroSummaryByUsernameQueryHandler.cs, artifact CSharpQuery): The member runs 'if (string.IsNullOrWhiteSpace(query.Username)) { return null; }' before the query, which may return or throw without running it; the generated method holds the query alone, so its caller keeps that condition.",
    "Loss (query ExecuteAsync22, unit GetUserMicroSummaryByUsernameQueryHandler.cs, artifact CSharpQuery): The member runs 'if (uniqueUsername == null) { return null; }' before the query, which may return or throw without running it; the generated method holds the query alone, so its caller keeps that condition.",
    "Loss (query ExecuteAsync23, unit GetUserSummaryByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query ExecuteAsync23, unit GetUserSummaryByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Convention (query ExecuteAsync23, unit GetUserSummaryByIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Convention (query RunAdditionalValidationAsync, unit ValidateUserAccountVerificationByEmailQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query RunAdditionalValidationAsync, unit ValidateUserAccountVerificationByEmailQueryHandler.cs, artifact CSharpQuery): The query reads 'userId', a local the member computes before the query as 'tokenResult.Data.UserId'; the generated method takes it as a parameter, so its caller computes the value.",
    "Loss (query RunAdditionalValidationAsync, unit ValidateUserAccountVerificationByEmailQueryHandler.cs, artifact CSharpQuery): The member runs 'if (tokenResult == null) { throw new InvalidUserAccountVerificationRequestExc...' before the query, which may return or throw without running it; the generated method holds the query alone, so its caller keeps that condition.",
    "Loss (query RunAdditionalValidationAsync, unit ValidateUserAccountVerificationByEmailQueryHandler.cs, artifact CSharpQuery): The member runs 'if (!tokenResult.IsSuccess) { return; }' before the query, which may return or throw without running it; the generated method holds the query alone, so its caller keeps that condition.",
    "Loss (query RunAdditionalValidationAsync, unit ValidateUserAccountVerificationByEmailQueryHandler.cs, artifact CSharpQuery): The member runs 'if (tokenResult.Data.UserAreaCode != query.UserAreaCode) { throw new InvalidU...' before the query, which may return or throw without running it; the generated method holds the query alone, so its caller keeps that condition."
  ]
}
```
