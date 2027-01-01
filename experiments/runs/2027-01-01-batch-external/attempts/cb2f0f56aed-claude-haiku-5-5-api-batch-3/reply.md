FILE: Mappings.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Cofoundry.Domain.Data">
  <class name="EmailDomain" table="EmailDomain" schema="{{schema}}">
    <id name="EmailDomainId"><generator class="identity" /></id>
    <property name="Name" length="255" />
    <property name="NameHash" type="binary" length="32" />
    <property name="CreateDate" type="DateTime2" />
    <set name="Users" inverse="true"><key column="EmailDomainId" /><one-to-many class="User" /></set>
  </class>

  <class name="ImageAsset" table="ImageAsset" schema="{{schema}}">
    <id name="ImageAssetId"><generator class="identity" /></id>
    <property name="FileName" length="130" />
    <property name="FileNameOnDisk" type="AnsiString" length="50" />
    <property name="FileExtension" length="30" />
    <property name="VerificationToken" type="AnsiStringFixedLength" length="6" />
    <property name="WidthInPixels" />
    <property name="HeightInPixels" />
    <property name="DefaultAnchorLocation" column="ImageCropAnchorLocationId" />
    <property name="Title" length="130" />
    <property name="FileSizeInBytes" />
    <property name="FileUpdateDate" type="DateTime2" />
    <property name="CreateDate" type="DateTime2" />
    <property name="CreatorId" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" />
    <property name="UpdateDate" type="DateTime2" />
    <property name="UpdaterId" />
    <many-to-one name="Updater" column="UpdaterId" insert="false" update="false" />
    <set name="ImageAssetGroupItems" inverse="true"><key column="ImageAssetId" /><one-to-many class="ImageAssetGroupItem" /></set>
    <set name="ImageAssetTags" inverse="true"><key column="ImageAssetId" /><one-to-many class="ImageAssetTag" /></set>
  </class>

  <class name="ImageAssetGroup" table="ImageAssetGroup" schema="{{schema}}">
    <id name="ImageAssetGroupId"><generator class="identity" /></id>
    <property name="GroupName" length="64" />
    <property name="ParentImageAssetGroupId" />
    <many-to-one name="ParentImageAssetGroup" column="ParentImageAssetGroupId" insert="false" update="false" />
    <property name="CreateDate" type="DateTime2" />
    <property name="CreatorId" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" />
    <set name="ImageAssetGroupItems" inverse="true"><key column="ImageAssetGroupId" /><one-to-many class="ImageAssetGroupItem" /></set>
    <set name="ChildImageAssetGroups" inverse="true"><key column="ParentImageAssetGroupId" /><one-to-many class="ImageAssetGroup" /></set>
  </class>

  <class name="ImageAssetGroupItem" table="ImageAssetGroupItem" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="ImageAssetId" />
      <key-property name="ImageAssetGroupId" />
    </composite-id>
    <many-to-one name="ImageAsset" column="ImageAssetId" insert="false" update="false" />
    <many-to-one name="ImageAssetGroup" column="ImageAssetGroupId" insert="false" update="false" />
    <property name="Ordering" />
    <property name="CreateDate" type="DateTime2" />
    <property name="CreatorId" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="ImageAssetTag" table="ImageAssetTag" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="ImageAssetId" />
      <key-property name="TagId" />
    </composite-id>
    <many-to-one name="ImageAsset" column="ImageAssetId" insert="false" update="false" />
    <many-to-one name="Tag" column="TagId" insert="false" update="false" />
    <property name="CreateDate" type="DateTime2" />
    <property name="CreatorId" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="Locale" table="Locale" schema="{{schema}}">
    <id name="LocaleId"><generator class="identity" /></id>
    <property name="ParentLocaleId" />
    <many-to-one name="ParentLocale" column="ParentLocaleId" insert="false" update="false" />
    <property name="IETFLanguageTag" length="16" />
    <property name="LocaleName" length="64" />
    <property name="IsActive" />
    <set name="ChildLocales" inverse="true"><key column="ParentLocaleId" /><one-to-many class="Locale" /></set>
  </class>

  <class name="Page" table="Page" schema="{{schema}}">
    <id name="PageId"><generator class="identity" /></id>
    <property name="PageDirectoryId" />
    <many-to-one name="PageDirectory" column="PageDirectoryId" insert="false" update="false" />
    <property name="LocaleId" />
    <many-to-one name="Locale" column="LocaleId" insert="false" update="false" />
    <property name="UrlPath" length="200" />
    <property name="PageTypeId" />
    <property name="CustomEntityDefinitionCode" type="AnsiStringFixedLength" length="6" />
    <property name="PublishStatusCode" type="AnsiStringFixedLength" length="1" />
    <property name="PublishDate" type="DateTime2" />
    <property name="LastPublishDate" type="DateTime2" />
    <property name="AccessRuleViolationActionId" />
    <property name="UserAreaCodeForSignInRedirect" type="AnsiStringFixedLength" length="3" />
    <many-to-one name="UserAreaForSignInRedirect" column="UserAreaCodeForSignInRedirect" insert="false" update="false" />
    <property name="CreateDate" type="DateTime2" />
    <property name="CreatorId" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" />
    <set name="PageGroupItems" inverse="true"><key column="PageId" /><one-to-many class="PageGroupItem" /></set>
    <set name="PageTags" inverse="true"><key column="PageId" /><one-to-many class="PageTag" /></set>
    <set name="PageVersions" inverse="true"><key column="PageId" /><one-to-many class="PageVersion" /></set>
    <set name="PagePublishStatusQueries" inverse="true"><key column="PageId" /><one-to-many class="PagePublishStatusQuery" /></set>
    <set name="AccessRules" inverse="true"><key column="PageId" /><one-to-many class="PageAccessRule" /></set>
  </class>

  <class name="PageAccessRule" table="PageAccessRule" schema="{{schema}}">
    <id name="PageAccessRuleId"><generator class="identity" /></id>
    <property name="PageId" />
    <many-to-one name="Page" column="PageId" insert="false" update="false" />
    <property name="UserAreaCode" type="AnsiStringFixedLength" length="3" />
    <many-to-one name="UserArea" column="UserAreaCode" insert="false" update="false" />
    <property name="RoleId" />
    <many-to-one name="Role" column="RoleId" insert="false" update="false" />
    <property name="CreateDate" type="DateTime2" />
    <property name="CreatorId" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="PageBlockType" table="PageBlockType" schema="{{schema}}">
    <id name="PageBlockTypeId"><generator class="identity" /></id>
    <property name="Name" length="50" />
    <property name="Description" type="StringClob" />
    <property name="FileName" length="50" />
    <property name="IsArchived" />
    <property name="CreateDate" type="DateTime2" />
    <property name="UpdateDate" type="DateTime2" />
    <set name="PageBlockTemplates" inverse="true"><key column="PageBlockTypeId" /><one-to-many class="PageBlockTypeTemplate" /></set>
    <set name="PageVersionBlocks" inverse="true"><key column="PageBlockTypeId" /><one-to-many class="PageVersionBlock" /></set>
  </class>

  <class name="PageBlockTypeTemplate" table="PageBlockTypeTemplate" schema="{{schema}}">
    <id name="PageBlockTypeTemplateId"><generator class="identity" /></id>
    <property name="PageBlockTypeId" />
    <many-to-one name="PageBlockType" column="PageBlockTypeId" insert="false" update="false" />
    <property name="Name" length="50" />
    <property name="Description" type="StringClob" />
    <property name="FileName" length="50" />
    <property name="CreateDate" type="DateTime2" />
  </class>

  <class name="PageDirectory" table="PageDirectory" schema="{{schema}}">
    <id name="PageDirectoryId"><generator class="identity" /></id>
    <property name="ParentPageDirectoryId" />
    <many-to-one name="ParentPageDirectory" column="ParentPageDirectoryId" insert="false" update="false" />
    <property name="Name" length="200" />
    <property name="UrlPath" length="200" />
    <property name="AccessRuleViolationActionId" />
    <property name="UserAreaCodeForSignInRedirect" type="AnsiStringFixedLength" length="3" />
    <many-to-one name="UserAreaForSignInRedirect" column="UserAreaCodeForSignInRedirect" insert="false" update="false" />
    <property name="CreateDate" type="DateTime2" />
    <property name="CreatorId" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" />
    <set name="Pages" inverse="true"><key column="PageDirectoryId" /><one-to-many class="Page" /></set>
    <set name="ChildPageDirectories" inverse="true"><key column="ParentPageDirectoryId" /><one-to-many class="PageDirectory" /></set>
    <set name="PageDirectoryLocales" inverse="true"><key column="PageDirectoryId" /><one-to-many class="PageDirectoryLocale" /></set>
    <set name="AccessRules" inverse="true"><key column="PageDirectoryId" /><one-to-many class="PageDirectoryAccessRule" /></set>
    <set name="AncestorPageDirectories" inverse="true"><key column="DescendantPageDirectoryId" /><one-to-many class="PageDirectoryClosure" /></set>
    <set name="DescendantPageDirectories" inverse="true"><key column="AncestorPageDirectoryId" /><one-to-many class="PageDirectoryClosure" /></set>
    <one-to-one name="PageDirectoryPath" class="PageDirectoryPath" />
  </class>

  <class name="PageDirectoryAccessRule" table="PageDirectoryAccessRule" schema="{{schema}}">
    <id name="PageDirectoryAccessRuleId"><generator class="identity" /></id>
    <property name="PageDirectoryId" />
    <many-to-one name="PageDirectory" column="PageDirectoryId" insert="false" update="false" />
    <property name="UserAreaCode" type="AnsiStringFixedLength" length="3" />
    <many-to-one name="UserArea" column="UserAreaCode" insert="false" update="false" />
    <property name="RoleId" />
    <many-to-one name="Role" column="RoleId" insert="false" update="false" />
    <property name="CreateDate" type="DateTime2" />
    <property name="CreatorId" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="PageDirectoryClosure" table="PageDirectoryClosure" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="AncestorPageDirectoryId" />
      <key-property name="DescendantPageDirectoryId" />
    </composite-id>
    <many-to-one name="AncestorPageDirectory" column="AncestorPageDirectoryId" insert="false" update="false" />
    <many-to-one name="DescendantPageDirectory" column="DescendantPageDirectoryId" insert="false" update="false" />
    <property name="Distance" />
  </class>

  <class name="PageDirectoryLocale" table="PageDirectoryLocale" schema="{{schema}}">
    <id name="PageDirectoryLocaleId"><generator class="identity" /></id>
    <property name="PageDirectoryId" />
    <many-to-one name="PageDirectory" column="PageDirectoryId" insert="false" update="false" />
    <property name="LocaleId" />
    <many-to-one name="Locale" column="LocaleId" insert="false" update="false" />
    <property name="UrlPath" length="64" />
    <property name="CreateDate" type="DateTime2" />
    <property name="CreatorId" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="PageDirectoryPath" table="PageDirectoryPath" schema="{{schema}}">
    <id name="PageDirectoryId"><generator class="assigned" /></id>
    <one-to-one name="PageDirectory" class="PageDirectory" constrained="true" />
    <property name="Depth" />
    <property name="FullUrlPath" type="StringClob" />
  </class>

  <class name="PageGroup" table="PageGroup" schema="{{schema}}">
    <id name="PageGroupId"><generator class="identity" /></id>
    <property name="GroupName" length="64" />
    <property name="ParentGroupId" column="ParentPageGroupId" />
    <many-to-one name="ParentPageGroup" column="ParentPageGroupId" insert="false" update="false" />
    <property name="CreateDate" type="DateTime2" />
    <property name="CreatorId" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" />
    <set name="PageGroupItems" inverse="true"><key column="PageGroupId" /><one-to-many class="PageGroupItem" /></set>
    <set name="ChildPageGroups" inverse="true"><key column="ParentPageGroupId" /><one-to-many class="PageGroup" /></set>
  </class>

  <class name="PageGroupItem" table="PageGroupItem" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="PageId" />
      <key-property name="PageGroupId" />
    </composite-id>
    <many-to-one name="Page" column="PageId" insert="false" update="false" />
    <many-to-one name="PageGroup" column="PageGroupId" insert="false" update="false" />
    <property name="Ordering" />
    <property name="CreateDate" type="DateTime2" />
    <property name="CreatorId" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="PageTag" table="PageTag" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="PageId" />
      <key-property name="TagId" />
    </composite-id>
    <many-to-one name="Page" column="PageId" insert="false" update="false" />
    <many-to-one name="Tag" column="TagId" insert="false" update="false" />
    <property name="CreateDate" type="DateTime2" />
    <property name="CreatorId" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="PageTemplate" table="PageTemplate" schema="{{schema}}">
    <id name="PageTemplateId"><generator class="identity" /></id>
    <property name="PageTypeId" />
    <property name="FileName" length="100" />
    <property name="FullPath" length="400" />
    <property name="Name" length="100" />
    <property name="Description" type="StringClob" />
    <property name="CustomEntityDefinitionCode" type="AnsiStringFixedLength" length="6" />
    <property name="CustomEntityModelType" length="400" />
    <property name="IsArchived" />
    <property name="CreateDate" type="DateTime2" />
    <property name="UpdateDate" type="DateTime2" />
    <set name="PageTemplateRegions" inverse="true"><key column="PageTemplateId" /><one-to-many class="PageTemplateRegion" /></set>
    <set name="PageVersions" inverse="true"><key column="PageTemplateId" /><one-to-many class="PageVersion" /></set>
  </class>

  <class name="PageTemplateRegion" table="PageTemplateRegion" schema="{{schema}}">
    <id name="PageTemplateRegionId"><generator class="identity" /></id>
    <property name="PageTemplateId" />
    <many-to-one name="PageTemplate" column="PageTemplateId" insert="false" update="false" />
    <property name="Name" length="50" />
    <property name="IsCustomEntityRegion" />
    <property name="CreateDate" type="DateTime2" />
    <property name="UpdateDate" type="DateTime2" />
    <set name="PageVersionBlocks" inverse="true"><key column="PageTemplateRegionId" /><one-to-many class="PageVersionBlock" /></set>
  </class>

  <class name="PageVersion" table="PageVersion" schema="{{schema}}">
    <id name="PageVersionId"><generator class="identity" /></id>
    <property name="PageId" />
    <many-to-one name="Page" column="PageId" insert="false" update="false" />
    <property name="PageTemplateId" />
    <many-to-one name="PageTemplate" column="PageTemplateId" insert="false" update="false" />
    <property name="DisplayVersion" />
    <property name="Title" length="300" />
    <property name="MetaDescription" length="300" />
    <property name="WorkFlowStatusId" />
    <property name="ExcludeFromSitemap" />
    <property name="OpenGraphTitle" length="300" />
    <property name="OpenGraphDescription" type="StringClob" />
    <property name="OpenGraphImageId" />
    <many-to-one name="OpenGraphImageAsset" column="OpenGraphImageId" insert="false" update="false" />
    <property name="CreateDate" type="DateTime2" />
    <property name="CreatorId" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" />
    <set name="PagePublishStatusQueries" inverse="true"><key column="PageVersionId" /><one-to-many class="PagePublishStatusQuery" /></set>
    <set name="PageVersionBlocks" inverse="true"><key column="PageVersionId" /><one-to-many class="PageVersionBlock" /></set>
  </class>

  <class name="PageVersionBlock" table="PageVersionBlock" schema="{{schema}}">
    <id name="PageVersionBlockId"><generator class="identity" /></id>
    <property name="PageVersionId" />
    <many-to-one name="PageVersion" column="PageVersionId" insert="false" update="false" />
    <property name="PageTemplateRegionId" />
    <many-to-one name="PageTemplateRegion" column="PageTemplateRegionId" insert="false" update="false" />
    <property name="PageBlockTypeId" />
    <many-to-one name="PageBlockType" column="PageBlockTypeId" insert="false" update="false" />
    <property name="SerializedData" type="StringClob" />
    <property name="Ordering" />
    <property name="PageBlockTypeTemplateId" />
    <many-to-one name="PageBlockTypeTemplate" column="PageBlockTypeTemplateId" insert="false" update="false" />
    <property name="CreateDate" type="DateTime2" />
    <property name="CreatorId" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" />
    <property name="UpdateDate" type="DateTime2" />
  </class>

  <class name="PagePublishStatusQuery" table="PagePublishStatusQuery" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="PageId" />
      <key-property name="PublishStatusQueryId" />
    </composite-id>
    <property name="PageVersionId" />
    <many-to-one name="Page" column="PageId" insert="false" update="false" />
    <many-to-one name="PageVersion" column="PageVersionId" insert="false" update="false" />
  </class>

  <class name="Permission" table="Permission" schema="{{schema}}">
    <id name="PermissionId"><generator class="identity" /></id>
    <property name="EntityDefinitionCode" type="AnsiStringFixedLength" length="6" />
    <property name="PermissionCode" type="AnsiStringFixedLength" length="6" />
    <set name="RolePermissions" inverse="true"><key column="PermissionId" /><one-to-many class="RolePermission" /></set>
  </class>

  <class name="Role" table="Role" schema="{{schema}}">
    <id name="RoleId"><generator class="identity" /></id>
    <property name="Title" length="50" />
    <property name="RoleCode" type="AnsiStringFixedLength" length="3" />
    <property name="UserAreaCode" type="AnsiStringFixedLength" length="3" />
    <many-to-one name="UserArea" column="UserAreaCode" insert="false" update="false" />
    <set name="RolePermissions" inverse="true"><key column="RoleId" /><one-to-many class="RolePermission" /></set>
    <set name="PageAccessRules" inverse="true"><key column="RoleId" /><one-to-many class="PageAccessRule" /></set>
    <set name="PageDirectoryAccessRules" inverse="true"><key column="RoleId" /><one-to-many class="PageDirectoryAccessRule" /></set>
  </class>

  <class name="RolePermission" table="RolePermission" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="RoleId" />
      <key-property name="PermissionId" />
    </composite-id>
    <many-to-one name="Role" column="RoleId" insert="false" update="false" />
    <many-to-one name="Permission" column="PermissionId" insert="false" update="false" />
  </class>

  <class name="Tag" table="Tag" schema="{{schema}}">
    <id name="TagId"><generator class="identity" /></id>
    <property name="TagText" length="32" />
    <property name="CreateDate" type="DateTime2" />
  </class>

  <class name="User" table="`User`" schema="{{schema}}">
    <id name="UserId"><generator class="identity" /></id>
    <property name="FirstName" length="32" />
    <property name="LastName" length="32" />
    <property name="DisplayName" length="150" />
    <property name="Email" length="150" />
    <property name="UniqueEmail" length="150" />
    <property name="Username" length="150" />
    <property name="UniqueUsername" length="150" />
    <property name="EmailDomainId" />
    <many-to-one name="EmailDomain" column="EmailDomainId" insert="false" update="false" />
    <property name="Password" type="StringClob" />
    <property name="PasswordHashVersion" />
    <property name="SecurityStamp" type="StringClob" />
    <property name="DeletedDate" type="DateTime2" />
    <property name="DeactivatedDate" type="DateTime2" />
    <property name="LastPasswordChangeDate" type="DateTime2" />
    <property name="LastSignInDate" type="DateTime2" />
    <property name="PreviousSignInDate" type="DateTime2" />
    <property name="RequirePasswordChange" />
    <property name="RoleId" />
    <many-to-one name="Role" column="RoleId" insert="false" update="false" />
    <property name="UserAreaCode" type="AnsiStringFixedLength" length="3" />
    <many-to-one name="UserArea" column="UserAreaCode" insert="false" update="false" />
    <property name="IsSystemAccount" />
    <property name="AccountVerifiedDate" type="DateTime2" />
    <property name="CreateDate" type="DateTime2" />
    <property name="CreatorId" />
    <many-to-one name="Creator" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="UserArea" table="UserArea" schema="{{schema}}">
    <id name="UserAreaCode" type="AnsiStringFixedLength" length="3"><generator class="assigned" /></id>
    <property name="Name" length="20" />
    <set name="Users" inverse="true"><key column="UserAreaCode" /><one-to-many class="User" /></set>
    <set name="PageAccessRules" inverse="true"><key column="UserAreaCode" /><one-to-many class="PageAccessRule" /></set>
    <set name="PageDirectoryAccessRules" inverse="true"><key column="UserAreaCode" /><one-to-many class="PageDirectoryAccessRule" /></set>
  </class>
</hibernate-mapping>
```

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
        obj is ImageAssetGroupItem other && other.ImageAssetId == ImageAssetId && other.ImageAssetGroupId == ImageAssetGroupId;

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
        obj is ImageAssetTag other && other.ImageAssetId == ImageAssetId && other.TagId == TagId;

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

    public override bool Equals(object? obj) =>
        obj is PageDirectoryClosure other && other.AncestorPageDirectoryId == AncestorPageDirectoryId && other.DescendantPageDirectoryId == DescendantPageDirectoryId;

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
        obj is PageGroupItem other && other.PageId == PageId && other.PageGroupId == PageGroupId;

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
        obj is PageTag other && other.PageId == PageId && other.TagId == TagId;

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
        obj is PagePublishStatusQuery other && other.PageId == PageId && other.PublishStatusQueryId == PublishStatusQueryId;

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
    public virtual ICollection<RolePermission> RolePermissions { get; set; } = new HashSet<RolePermission>();

    public string? GetUniqueCode()
    {
        return (EntityDefinitionCode + PermissionCode).ToUpperInvariant();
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
        obj is RolePermission other && other.RoleId == RoleId && other.PermissionId == PermissionId;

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

FILE: GetUserForAuthentication.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetUserForAuthenticationQuery
{
    public static IQueryable<User> GetUserForAuthentication(ISession session, string userAreaCode, string uniqueUsername) =>
        session.Query<User>()
            .Where(u => u.UserAreaCode == userAreaCode)
            .Where(u => !u.IsSystemAccount && u.DeletedDate == null && u.DeactivatedDate == null)
            .Where(u => u.UniqueUsername == uniqueUsername);
}
```

FILE: GetAllActiveLocales.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetAllActiveLocalesQuery
{
    public static IQueryable<Locale> GetAllActiveLocales(ISession session) =>
        session.Query<Locale>()
            .Where(l => l.IsActive)
            .OrderBy(l => l.LocaleName);
}
```

FILE: GetAllPageTemplateMicroSummaries.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetAllPageTemplateMicroSummariesQuery
{
    public static IQueryable<PageTemplate> GetAllPageTemplateMicroSummaries(ISession session) =>
        session.Query<PageTemplate>()
            .Where(p => !p.IsArchived)
            .OrderBy(p => p.FileName);
}
```

FILE: GetAllPageGroupMicroSummaries.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupMicroSummariesQuery
{
    public static IQueryable<PageGroup> GetAllPageGroupMicroSummaries(ISession session) =>
        session.Query<PageGroup>()
            .OrderBy(g => g.GroupName);
}
```

FILE: GetAllPageGroupSummaries.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupSummariesQuery
{
    public static IQueryable<PageGroup> GetAllPageGroupSummaries(ISession session) =>
        session.Query<PageGroup>()
            .Fetch(g => g.Creator)
            .OrderBy(g => g.GroupName);
}
```

FILE: GetPageDirectoriesByIdRange.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoriesByIdRangeQuery
{
    public static IQueryable<PageDirectory> GetPageDirectoriesByIdRange(ISession session, int[] pageDirectoryIds) =>
        session.Query<PageDirectory>()
            .Where(d => pageDirectoryIds.Contains(d.PageDirectoryId));
}
```

FILE: GetPageDirectoryTreeNodes.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryTreeNodesQuery
{
    public static IQueryable<PageDirectory> GetPageDirectoryTreeNodes(ISession session) =>
        session.Query<PageDirectory>()
            .Fetch(d => d.Creator);
}
```

FILE: GetPageVersionBlocksByPageVersionId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlocksByPageVersionIdQuery
{
    public static IQueryable<PageVersionBlock> GetPageVersionBlocksByPageVersionId(ISession session, int pageVersionId) =>
        session.Query<PageVersionBlock>()
            .Where(b => !b.PageBlockType.IsArchived)
            .Where(b => b.PageVersionId == pageVersionId);
}
```

FILE: GetOrderedPageVersionBlocksInRegion.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetOrderedPageVersionBlocksInRegionQuery
{
    public static IQueryable<PageVersionBlock> GetOrderedPageVersionBlocksInRegion(ISession session, int pageVersionId, int pageTemplateRegionId) =>
        session.Query<PageVersionBlock>()
            .Where(b => !b.PageBlockType.IsArchived)
            .Where(b => b.PageVersionId == pageVersionId && b.PageTemplateRegionId == pageTemplateRegionId)
            .OrderBy(b => b.Ordering);
}
```

FILE: GetSpecificPageVersionForRender.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetSpecificPageVersionForRenderQuery
{
    public static IQueryable<PageVersion> GetSpecificPageVersionForRender(ISession session, int pageId, int pageVersionId) =>
        session.Query<PageVersion>()
            .Fetch(v => v.Page)
            .Fetch(v => v.OpenGraphImageAsset)
            .Fetch(v => v.PageTemplate)
            .Where(v => !v.PageTemplate.IsArchived)
            .Where(v => v.PageId == pageId)
            .Where(v => v.PageVersionId == pageVersionId);
}
```

FILE: GetPublishStatusPageVersionForRender.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPublishStatusPageVersionForRenderQuery
{
    public static IQueryable<PagePublishStatusQuery> GetPublishStatusPageVersionForRender(ISession session, int pageId, short publishStatus) =>
        session.Query<PagePublishStatusQuery>()
            .Fetch(q => q.PageVersion)
            .Where(q => q.PageId == pageId)
            .Where(q => q.PublishStatusQueryId == publishStatus)
            .Where(q => !q.PageVersion.PageTemplate.IsArchived);
}
```

FILE: GetPageVersionBlocksByPageVersionIds.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlocksByPageVersionIdsQuery
{
    public static IQueryable<PageVersionBlock> GetPageVersionBlocksByPageVersionIds(ISession session, int[] pageVersionIds) =>
        session.Query<PageVersionBlock>()
            .Where(b => !b.PageBlockType.IsArchived)
            .Where(b => pageVersionIds.Contains(b.PageVersionId));
}
```

FILE: GetPageVersionsByPublishStatusAndIdRange.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionsByPublishStatusAndIdRangeQuery
{
    public static IQueryable<PageVersion> GetPageVersionsByPublishStatusAndIdRange(ISession session, short publishStatus, int[] pageIds) =>
        session.Query<PagePublishStatusQuery>()
            .Where(q => q.PublishStatusQueryId == publishStatus)
            .Where(q => pageIds.Contains(q.PageId))
            .Select(q => q.PageVersion);
}
```

FILE: GetPageSummariesByIdRange.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageSummariesByIdRangeQuery
{
    public static IQueryable<Page> GetPageSummariesByIdRange(ISession session, int[] pageIds) =>
        session.Query<Page>()
            .Fetch(p => p.Creator)
            .Where(p => p.PagePublishStatusQueries.Any(q => q.PublishStatusQueryId == (short)1 && !q.PageVersion.PageTemplate.IsArchived))
            .Where(p => pageIds.Contains(p.PageId));
}
```

FILE: GetAllPageVersionsForRouteLookup.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetAllPageVersionsForRouteLookupQuery
{
    public static IQueryable<PageVersion> GetAllPageVersionsForRouteLookup(ISession session) =>
        session.Query<PageVersion>()
            .Where(v => !v.PageTemplate.IsArchived);
}
```

FILE: GetAllPageAccessRulesOrdered.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetAllPageAccessRulesOrderedQuery
{
    public static IQueryable<PageAccessRule> GetAllPageAccessRulesOrdered(ISession session) =>
        session.Query<PageAccessRule>()
            .OrderBy(r => r.UserAreaCode)
            .ThenBy(r => r.RoleId);
}
```

FILE: GetPageVersionBlocksByIdRange.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlocksByIdRangeQuery
{
    public static IQueryable<PageVersionBlock> GetPageVersionBlocksByIdRange(ISession session, int[] pageVersionBlockIds) =>
        session.Query<PageVersionBlock>()
            .Where(b => !b.PageBlockType.IsAr