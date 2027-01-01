FILE: Cofoundry.Domain.Data.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" default-lazy="true">

  <class name="Cofoundry.Domain.Data.EmailDomain" table="EmailDomain" schema="{{schema}}">
    <id name="EmailDomainId" column="EmailDomainId" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="string" length="255" not-null="true" />
    <property name="NameHash" column="NameHash" type="BinaryType" length="32" not-null="true" />
    <property name="CreateDate" column="CreateDate" not-null="true" />
    <set name="Users" inverse="true">
      <key column="EmailDomainId" />
      <one-to-many class="Cofoundry.Domain.Data.User" />
    </set>
  </class>

  <class name="Cofoundry.Domain.Data.ImageAsset" table="ImageAsset" schema="{{schema}}">
    <id name="ImageAssetId" column="ImageAssetId" type="int">
      <generator class="identity" />
    </id>
    <property name="FileName" column="FileName" type="string" length="130" not-null="true" />
    <property name="FileNameOnDisk" column="FileNameOnDisk" type="AnsiString" length="50" not-null="true" />
    <property name="FileExtension" column="FileExtension" type="string" length="30" not-null="true" />
    <property name="VerificationToken" column="VerificationToken" type="string" length="6" not-null="true" />
    <property name="WidthInPixels" column="WidthInPixels" type="int" not-null="true" />
    <property name="HeightInPixels" column="HeightInPixels" type="int" not-null="true" />
    <property name="DefaultAnchorLocation" column="ImageCropAnchorLocationId" type="int" />
    <property name="Title" column="Title" type="string" length="130" not-null="true" />
    <property name="FileSizeInBytes" column="FileSizeInBytes" type="long" not-null="true" />
    <property name="FileUpdateDate" column="FileUpdateDate" not-null="true" />
    <property name="CreateDate" column="CreateDate" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="int" not-null="true" />
    <property name="UpdateDate" column="UpdateDate" not-null="true" />
    <property name="UpdaterId" column="UpdaterId" type="int" not-null="true" />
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

  <class name="Cofoundry.Domain.Data.ImageAssetGroup" table="ImageAssetGroup" schema="{{schema}}">
    <id name="ImageAssetGroupId" column="ImageAssetGroupId" type="int">
      <generator class="identity" />
    </id>
    <property name="GroupName" column="GroupName" type="string" length="64" not-null="true" />
    <property name="ParentImageAssetGroupId" column="ParentImageAssetGroupId" type="int" />
    <property name="CreateDate" column="CreateDate" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="int" not-null="true" />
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
      <key-property name="ImageAssetId" column="ImageAssetId" type="int" />
      <key-property name="ImageAssetGroupId" column="ImageAssetGroupId" type="int" />
    </composite-id>
    <property name="Ordering" column="Ordering" type="int" not-null="true" />
    <property name="CreateDate" column="CreateDate" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="int" not-null="true" />
    <many-to-one name="ImageAsset" class="Cofoundry.Domain.Data.ImageAsset" column="ImageAssetId" insert="false" update="false" />
    <many-to-one name="ImageAssetGroup" class="Cofoundry.Domain.Data.ImageAssetGroup" column="ImageAssetGroupId" insert="false" update="false" />
    <many-to-one name="Creator" class="Cofoundry.Domain.Data.User" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="Cofoundry.Domain.Data.ImageAssetTag" table="ImageAssetTag" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="ImageAssetId" column="ImageAssetId" type="int" />
      <key-property name="TagId" column="TagId" type="int" />
    </composite-id>
    <property name="CreateDate" column="CreateDate" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="int" not-null="true" />
    <many-to-one name="ImageAsset" class="Cofoundry.Domain.Data.ImageAsset" column="ImageAssetId" insert="false" update="false" />
    <many-to-one name="Tag" class="Cofoundry.Domain.Data.Tag" column="TagId" insert="false" update="false" />
    <many-to-one name="Creator" class="Cofoundry.Domain.Data.User" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="Cofoundry.Domain.Data.Locale" table="Locale" schema="{{schema}}">
    <id name="LocaleId" column="LocaleId" type="int">
      <generator class="identity" />
    </id>
    <property name="ParentLocaleId" column="ParentLocaleId" type="int" />
    <property name="IETFLanguageTag" column="IETFLanguageTag" type="string" length="16" not-null="true" />
    <property name="LocaleName" column="LocaleName" type="string" length="64" not-null="true" />
    <property name="IsActive" column="IsActive" not-null="true" />
    <many-to-one name="ParentLocale" class="Cofoundry.Domain.Data.Locale" column="ParentLocaleId" insert="false" update="false" />
    <set name="ChildLocales" inverse="true">
      <key column="ParentLocaleId" />
      <one-to-many class="Cofoundry.Domain.Data.Locale" />
    </set>
  </class>

  <class name="Cofoundry.Domain.Data.Tag" table="Tag" schema="{{schema}}">
    <id name="TagId" column="TagId" type="int">
      <generator class="identity" />
    </id>
    <property name="TagText" column="TagText" type="string" length="32" not-null="true" />
    <property name="CreateDate" column="CreateDate" not-null="true" />
  </class>

  <class name="Cofoundry.Domain.Data.Permission" table="Permission" schema="{{schema}}">
    <id name="PermissionId" column="PermissionId" type="int">
      <generator class="identity" />
    </id>
    <property name="EntityDefinitionCode" column="EntityDefinitionCode" type="string" length="6" />
    <property name="PermissionCode" column="PermissionCode" type="string" length="6" not-null="true" />
    <set name="RolePermissions" inverse="true">
      <key column="PermissionId" />
      <one-to-many class="Cofoundry.Domain.Data.RolePermission" />
    </set>
  </class>

  <class name="Cofoundry.Domain.Data.Role" table="Role" schema="{{schema}}">
    <id name="RoleId" column="RoleId" type="int">
      <generator class="identity" />
    </id>
    <property name="Title" column="Title" type="string" length="50" not-null="true" />
    <property name="RoleCode" column="RoleCode" type="string" length="3" />
    <property name="UserAreaCode" column="UserAreaCode" type="string" length="3" not-null="true" />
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

  <class name="Cofoundry.Domain.Data.RolePermission" table="RolePermission" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="RoleId" column="RoleId" type="int" />
      <key-property name="PermissionId" column="PermissionId" type="int" />
    </composite-id>
    <many-to-one name="Role" class="Cofoundry.Domain.Data.Role" column="RoleId" insert="false" update="false" />
    <many-to-one name="Permission" class="Cofoundry.Domain.Data.Permission" column="PermissionId" insert="false" update="false" />
  </class>

  <class name="Cofoundry.Domain.Data.UserArea" table="UserArea" schema="{{schema}}">
    <id name="UserAreaCode" column="UserAreaCode" type="string" length="3">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="string" length="20" not-null="true" />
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
    <id name="UserId" column="UserId" type="int">
      <generator class="identity" />
    </id>
    <property name="FirstName" column="FirstName" type="string" length="32" />
    <property name="LastName" column="LastName" type="string" length="32" />
    <property name="DisplayName" column="DisplayName" type="string" length="150" />
    <property name="Email" column="Email" type="string" length="150" />
    <property name="UniqueEmail" column="UniqueEmail" type="string" length="150" />
    <property name="Username" column="Username" type="string" length="150" not-null="true" />
    <property name="UniqueUsername" column="UniqueUsername" type="string" length="150" not-null="true" />
    <property name="EmailDomainId" column="EmailDomainId" type="int" />
    <property name="Password" column="Password" type="string" length="2147483647" />
    <property name="PasswordHashVersion" column="PasswordHashVersion" type="int" />
    <property name="SecurityStamp" column="SecurityStamp" type="string" length="2147483647" not-null="true" />
    <property name="DeletedDate" column="DeletedDate" />
    <property name="DeactivatedDate" column="DeactivatedDate" />
    <property name="LastPasswordChangeDate" column="LastPasswordChangeDate" not-null="true" />
    <property name="LastSignInDate" column="LastSignInDate" />
    <property name="PreviousSignInDate" column="PreviousSignInDate" />
    <property name="RequirePasswordChange" column="RequirePasswordChange" not-null="true" />
    <property name="RoleId" column="RoleId" type="int" not-null="true" />
    <property name="UserAreaCode" column="UserAreaCode" type="string" length="3" not-null="true" />
    <property name="IsSystemAccount" column="IsSystemAccount" />
    <property name="AccountVerifiedDate" column="AccountVerifiedDate" />
    <property name="CreateDate" column="CreateDate" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="int" />
    <many-to-one name="EmailDomain" class="Cofoundry.Domain.Data.EmailDomain" column="EmailDomainId" insert="false" update="false" />
    <many-to-one name="Role" class="Cofoundry.Domain.Data.Role" column="RoleId" insert="false" update="false" />
    <many-to-one name="UserArea" class="Cofoundry.Domain.Data.UserArea" column="UserAreaCode" insert="false" update="false" />
    <many-to-one name="Creator" class="Cofoundry.Domain.Data.User" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="Cofoundry.Domain.Data.PageBlockType" table="PageBlockType" schema="{{schema}}">
    <id name="PageBlockTypeId" column="PageBlockTypeId" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="string" length="50" not-null="true" />
    <property name="Description" column="Description" type="string" length="2147483647" />
    <property name="FileName" column="FileName" type="string" length="50" not-null="true" />
    <property name="CreateDate" column="CreateDate" not-null="true" />
    <property name="IsArchived" column="IsArchived" not-null="true" />
    <property name="UpdateDate" column="UpdateDate" not-null="true" />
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
    <id name="PageBlockTypeTemplateId" column="PageBlockTypeTemplateId" type="int">
      <generator class="identity" />
    </id>
    <property name="PageBlockTypeId" column="PageBlockTypeId" type="int" not-null="true" />
    <property name="Name" column="Name" type="string" length="50" not-null="true" />
    <property name="FileName" column="FileName" type="string" length="50" not-null="true" />
    <property name="CreateDate" column="CreateDate" not-null="true" />
    <property name="Description" column="Description" type="string" length="2147483647" />
    <many-to-one name="PageBlockType" class="Cofoundry.Domain.Data.PageBlockType" column="PageBlockTypeId" insert="false" update="false" />
  </class>

  <class name="Cofoundry.Domain.Data.PageTemplate" table="PageTemplate" schema="{{schema}}">
    <id name="PageTemplateId" column="PageTemplateId" type="int">
      <generator class="identity" />
    </id>
    <property name="PageTypeId" column="PageTypeId" type="int" not-null="true" />
    <property name="FileName" column="FileName" type="string" length="100" not-null="true" />
    <property name="Description" column="Description" type="string" length="2147483647" />
    <property name="CreateDate" column="CreateDate" not-null="true" />
    <property name="FullPath" column="FullPath" type="string" length="400" not-null="true" />
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
    <property name="CustomEntityDefinitionCode" column="CustomEntityDefinitionCode" type="string" length="6" />
    <property name="CustomEntityModelType" column="CustomEntityModelType" type="string" length="400" />
    <property name="IsArchived" column="IsArchived" not-null="true" />
    <property name="UpdateDate" column="UpdateDate" not-null="true" />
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
    <id name="PageTemplateRegionId" column="PageTemplateRegionId" type="int">
      <generator class="identity" />
    </id>
    <property name="PageTemplateId" column="PageTemplateId" type="int" not-null="true" />
    <property name="Name" column="Name" type="string" length="50" not-null="true" />
    <property name="CreateDate" column="CreateDate" not-null="true" />
    <property name="IsCustomEntityRegion" column="IsCustomEntityRegion" not-null="true" />
    <property name="UpdateDate" column="UpdateDate" not-null="true" />
    <many-to-one name="PageTemplate" class="Cofoundry.Domain.Data.PageTemplate" column="PageTemplateId" insert="false" update="false" />
    <set name="PageVersionBlocks" inverse="true">
      <key column="PageTemplateRegionId" />
      <one-to-many class="Cofoundry.Domain.Data.PageVersionBlock" />
    </set>
  </class>

  <class name="Cofoundry.Domain.Data.Page" table="Page" schema="{{schema}}">
    <id name="PageId" column="PageId" type="int">
      <generator class="identity" />
    </id>
    <property name="PageDirectoryId" column="PageDirectoryId" type="int" not-null="true" />
    <property name="LocaleId" column="LocaleId" type="int" />
    <property name="UrlPath" column="UrlPath" type="string" length="200" not-null="true" />
    <property name="PageTypeId" column="PageTypeId" type="int" not-null="true" />
    <property name="CreateDate" column="CreateDate" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="int" not-null="true" />
    <property name="CustomEntityDefinitionCode" column="CustomEntityDefinitionCode" type="string" length="6" />
    <property name="PublishStatusCode" column="PublishStatusCode" type="string" length="1" not-null="true" />
    <property name="PublishDate" column="PublishDate" />
    <property name="AccessRuleViolationActionId" column="AccessRuleViolationActionId" type="int" not-null="true" />
    <property name="UserAreaCodeForSignInRedirect" column="UserAreaCodeForSignInRedirect" type="string" length="3" />
    <property name="LastPublishDate" column="LastPublishDate" />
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
    <id name="PageAccessRuleId" column="PageAccessRuleId" type="int">
      <generator class="identity" />
    </id>
    <property name="PageId" column="PageId" type="int" not-null="true" />
    <property name="UserAreaCode" column="UserAreaCode" type="string" length="3" not-null="true" />
    <property name="RoleId" column="RoleId" type="int" />
    <property name="CreatorId" column="CreatorId" type="int" not-null="true" />
    <property name="CreateDate" column="CreateDate" not-null="true" />
    <many-to-one name="Page" class="Cofoundry.Domain.Data.Page" column="PageId" insert="false" update="false" />
    <many-to-one name="UserArea" class="Cofoundry.Domain.Data.UserArea" column="UserAreaCode" insert="false" update="false" />
    <many-to-one name="Role" class="Cofoundry.Domain.Data.Role" column="RoleId" insert="false" update="false" />
    <many-to-one name="Creator" class="Cofoundry.Domain.Data.User" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="Cofoundry.Domain.Data.PageDirectory" table="PageDirectory" schema="{{schema}}">
    <id name="PageDirectoryId" column="PageDirectoryId" type="int">
      <generator class="identity" />
    </id>
    <property name="ParentPageDirectoryId" column="ParentPageDirectoryId" type="int" />
    <property name="Name" column="Name" type="string" length="200" />
    <property name="UrlPath" column="UrlPath" type="string" length="200" not-null="true" />
    <property name="AccessRuleViolationActionId" column="AccessRuleViolationActionId" type="int" not-null="true" />
    <property name="UserAreaCodeForSignInRedirect" column="UserAreaCodeForSignInRedirect" type="string" length="3" />
    <property name="CreateDate" column="CreateDate" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="int" not-null="true" />
    <many-to-one name="ParentPageDirectory" class="Cofoundry.Domain.Data.PageDirectory" column="ParentPageDirectoryId" insert="false" update="false" />
    <many-to-one name="UserAreaForSignInRedirect" class="Cofoundry.Domain.Data.UserArea" column="UserAreaCodeForSignInRedirect" insert="false" update="false" />
    <many-to-one name="Creator" class="Cofoundry.Domain.Data.User" column="CreatorId" insert="false" update="false" />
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
    <one-to-one name="PageDirectoryPath" class="Cofoundry.Domain.Data.PageDirectoryPath" />
  </class>

  <class name="Cofoundry.Domain.Data.PageDirectoryPath" table="PageDirectoryPath" schema="{{schema}}">
    <id name="PageDirectoryId" column="PageDirectoryId" type="int">
      <generator class="assigned" />
    </id>
    <property name="Depth" column="Depth" type="int" not-null="true" />
    <property name="FullUrlPath" column="FullUrlPath" type="string" length="2147483647" not-null="true" />
    <one-to-one name="PageDirectory" class="Cofoundry.Domain.Data.PageDirectory" constrained="true" />
  </class>

  <class name="Cofoundry.Domain.Data.PageDirectoryClosure" table="PageDirectoryClosure" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="AncestorPageDirectoryId" column="AncestorPageDirectoryId" type="int" />
      <key-property name="DescendantPageDirectoryId" column="DescendantPageDirectoryId" type="int" />
    </composite-id>
    <property name="Distance" column="Distance" type="int" not-null="true" />
    <many-to-one name="AncestorPageDirectory" class="Cofoundry.Domain.Data.PageDirectory" column="AncestorPageDirectoryId" insert="false" update="false" />
    <many-to-one name="DescendantPageDirectory" class="Cofoundry.Domain.Data.PageDirectory" column="DescendantPageDirectoryId" insert="false" update="false" />
  </class>

  <class name="Cofoundry.Domain.Data.PageDirectoryLocale" table="PageDirectoryLocale" schema="{{schema}}">
    <id name="PageDirectoryLocaleId" column="PageDirectoryLocaleId" type="int">
      <generator class="identity" />
    </id>
    <property name="PageDirectoryId" column="PageDirectoryId" type="int" not-null="true" />
    <property name="LocaleId" column="LocaleId" type="int" not-null="true" />
    <property name="UrlPath" column="UrlPath" type="string" length="64" not-null="true" />
    <property name="CreateDate" column="CreateDate" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="int" not-null="true" />
    <many-to-one name="PageDirectory" class="Cofoundry.Domain.Data.PageDirectory" column="PageDirectoryId" insert="false" update="false" />
    <many-to-one name="Locale" class="Cofoundry.Domain.Data.Locale" column="LocaleId" insert="false" update="false" />
    <many-to-one name="Creator" class="Cofoundry.Domain.Data.User" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="Cofoundry.Domain.Data.PageDirectoryAccessRule" table="PageDirectoryAccessRule" schema="{{schema}}">
    <id name="PageDirectoryAccessRuleId" column="PageDirectoryAccessRuleId" type="int">
      <generator class="identity" />
    </id>
    <property name="PageDirectoryId" column="PageDirectoryId" type="int" not-null="true" />
    <property name="UserAreaCode" column="UserAreaCode" type="string" length="3" not-null="true" />
    <property name="RoleId" column="RoleId" type="int" />
    <property name="CreatorId" column="CreatorId" type="int" not-null="true" />
    <property name="CreateDate" column="CreateDate" not-null="true" />
    <many-to-one name="PageDirectory" class="Cofoundry.Domain.Data.PageDirectory" column="PageDirectoryId" insert="false" update="false" />
    <many-to-one name="UserArea" class="Cofoundry.Domain.Data.UserArea" column="UserAreaCode" insert="false" update="false" />
    <many-to-one name="Role" class="Cofoundry.Domain.Data.Role" column="RoleId" insert="false" update="false" />
    <many-to-one name="Creator" class="Cofoundry.Domain.Data.User" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="Cofoundry.Domain.Data.PageGroup" table="PageGroup" schema="{{schema}}">
    <id name="PageGroupId" column="PageGroupId" type="int">
      <generator class="identity" />
    </id>
    <property name="GroupName" column="GroupName" type="string" length="64" not-null="true" />
    <property name="ParentGroupId" column="ParentPageGroupId" type="int" />
    <property name="CreateDate" column="CreateDate" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="int" not-null="true" />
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
      <key-property name="PageId" column="PageId" type="int" />
      <key-property name="PageGroupId" column="PageGroupId" type="int" />
    </composite-id>
    <property name="Ordering" column="Ordering" type="int" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="int" not-null="true" />
    <property name="CreateDate" column="CreateDate" not-null="true" />
    <many-to-one name="Page" class="Cofoundry.Domain.Data.Page" column="PageId" insert="false" update="false" />
    <many-to-one name="PageGroup" class="Cofoundry.Domain.Data.PageGroup" column="PageGroupId" insert="false" update="false" />
    <many-to-one name="Creator" class="Cofoundry.Domain.Data.User" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="Cofoundry.Domain.Data.PageTag" table="PageTag" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="PageId" column="PageId" type="int" />
      <key-property name="TagId" column="TagId" type="int" />
    </composite-id>
    <property name="CreateDate" column="CreateDate" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="int" not-null="true" />
    <many-to-one name="Page" class="Cofoundry.Domain.Data.Page" column="PageId" insert="false" update="false" />
    <many-to-one name="Tag" class="Cofoundry.Domain.Data.Tag" column="TagId" insert="false" update="false" />
    <many-to-one name="Creator" class="Cofoundry.Domain.Data.User" column="CreatorId" insert="false" update="false" />
  </class>

  <class name="Cofoundry.Domain.Data.PagePublishStatusQuery" table="PagePublishStatusQuery" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="PageId" column="PageId" type="int" />
      <key-property name="PublishStatusQueryId" column="PublishStatusQueryId" type="short" />
    </composite-id>
    <property name="PageVersionId" column="PageVersionId" type="int" not-null="true" />
    <many-to-one name="Page" class="Cofoundry.Domain.Data.Page" column="PageId" insert="false" update="false" />
    <many-to-one name="PageVersion" class="Cofoundry.Domain.Data.PageVersion" column="PageVersionId" insert="false" update="false" />
  </class>

  <class name="Cofoundry.Domain.Data.PageVersion" table="PageVersion" schema="{{schema}}">
    <id name="PageVersionId" column="PageVersionId" type="int">
      <generator class="identity" />
    </id>
    <property name="PageId" column="PageId" type="int" not-null="true" />
    <property name="PageTemplateId" column="PageTemplateId" type="int" not-null="true" />
    <property name="DisplayVersion" column="DisplayVersion" type="int" not-null="true" />
    <property name="Title" column="Title" type="string" length="300" not-null="true" />
    <property name="MetaDescription" column="MetaDescription" type="string" length="300" />
    <property name="WorkFlowStatusId" column="WorkFlowStatusId" type="int" not-null="true" />
    <property name="CreateDate" column="CreateDate" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="int" not-null="true" />
    <property name="ExcludeFromSitemap" column="ExcludeFromSitemap" not-null="true" />
    <property name="OpenGraphTitle" column="OpenGraphTitle" type="string" length="300" />
    <property name="OpenGraphDescription" column="OpenGraphDescription" type="string" length="2147483647" />
    <property name="OpenGraphImageId" column="OpenGraphImageId" type="int" />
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
    <id name="PageVersionBlockId" column="PageVersionBlockId" type="int">
      <generator class="identity" />
    </id>
    <property name="PageVersionId" column="PageVersionId" type="int" not-null="true" />
    <property name="PageTemplateRegionId" column="PageTemplateRegionId" type="int" not-null="true" />
    <property name="PageBlockTypeId" column="PageBlockTypeId" type="int" not-null="true" />
    <property name="SerializedData" column="SerializedData" type="string" length="2147483647" not-null="true" />
    <property name="Ordering" column="Ordering" type="int" not-null="true" />
    <property name="PageBlockTypeTemplateId" column="PageBlockTypeTemplateId" type="int" />
    <property name="CreateDate" column="CreateDate" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="int" not-null="true" />
    <property name="UpdateDate" column="UpdateDate" not-null="true" />
    <many-to-one name="PageVersion" class="Cofoundry.Domain.Data.PageVersion" column="PageVersionId" insert="false" update="false" />
    <many-to-one name="PageTemplateRegion" class="Cofoundry.Domain.Data.PageTemplateRegion" column="PageTemplateRegionId" insert="false" update="false" />
    <many-to-one name="PageBlockType" class="Cofoundry.Domain.Data.PageBlockType" column="PageBlockTypeId" insert="false" update="false" />
    <many-to-one name="PageBlockTypeTemplate" class="Cofoundry.Domain.Data.PageBlockTypeTemplate" column="PageBlockTypeTemplateId" insert="false" update="false" />
    <many-to-one name="Creator" class="Cofoundry.Domain.Data.User" column="CreatorId" insert="false" update="false" />
  </class>

</hibernate-mapping>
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
using System.Collections.Generic;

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
using System.Collections.Generic;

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

FILE: Tag.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

namespace Cofoundry.Domain.Data;

public class Tag
{
    public virtual int TagId { get; set; }

    public virtual string TagText { get; set; } = string.Empty;

    public virtual DateTime CreateDate { get; set; }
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
using System.Collections.Generic;

namespace Cofoundry.Domain.Data;

public class RolePermission
{
    public virtual int RoleId { get; set; }

    public virtual Role Role { get; set; } = null!;

    public virtual int PermissionId { get; set; }

    public virtual Permission Permission { get; set; } = null!;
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
using System.Collections.Generic;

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

    public virtual ICollection<PageVersionBlock> PageVersionBlocks { get; set; } = new HashSet<PageVersionBlock>();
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

    public int GetId()
    {
        return PageId;
    }
}
```

FILE: PageAccessRule.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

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

    public int GetId()
    {
        return PageDirectoryId;
    }
}
```

FILE: PageDirectoryAccessRule.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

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
using System;
using System.Collections.Generic;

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
using System.Collections.Generic;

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
using System;
using System.Collections.Generic;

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
using System.Collections.Generic;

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

FILE: PageTag.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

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

FILE: PagePublishStatusQuery.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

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
using System.Collections.Generic;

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

FILE: GetUserForAuthentication.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserForAuthenticationQuery
{
    private const string hql = """
        from User u
        where u.UserAreaCode = :userAreaCode
        and u.IsSystemAccount = false
        and u.DeletedDate is null
        and u.DeactivatedDate is null
        and u.UniqueUsername = :uniqueUsername
        """;

    public static IQuery GetUserForAuthentication(ISession session, string userAreaCode, string uniqueUsername)
    {
        return session.CreateQuery(hql)
            .SetParameter("userAreaCode", userAreaCode)
            .SetParameter("uniqueUsername", uniqueUsername);
    }
}
```

FILE: GetUserForAuthentication.hql | HqlQuery
```hql
from User u
where u.UserAreaCode = :userAreaCode
and u.IsSystemAccount = false
and u.DeletedDate is null
and u.DeactivatedDate is null
and u.UniqueUsername = :uniqueUsername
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
```hql
from Locale l where l.IsActive = true order by l.LocaleName
```

FILE: GetAllPageBlockTypeSummaries.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageBlockTypeSummariesQuery
{
    private const string hql = """
        select distinct t from PageBlockType t
        left join fetch t.PageBlockTemplates
        where t.IsArchived = false
        order by t.Name
        """;

    public static IQuery GetAllPageBlockTypeSummaries(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: GetAllPageBlockTypeSummaries.hql | HqlQuery
```hql
select distinct t from PageBlockType t
left join fetch t.PageBlockTemplates
where t.IsArchived = false
order by t.Name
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
```hql
select distinct d from PageDirectory d
left join fetch d.AccessRules
left join fetch d.PageDirectoryLocales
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
```hql
select g.GroupName, g.PageGroupId, g.ParentGroupId from PageGroup g order by g.GroupName
```

FILE: GetAllPageGroupSummaries.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupSummariesQuery
{
    private const string hql = """
        select g, g.Creator,
        (select count(i) from PageGroupItem i where i.PageGroupId = g.PageGroupId)
        from PageGroup g
        order by g.GroupName
        """;

    public static IQuery GetAllPageGroupSummaries(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: GetAllPageGroupSummaries.hql | HqlQuery
```hql
select g, g.Creator,
(select count(i) from PageGroupItem i where i.PageGroupId = g.PageGroupId)
from PageGroup g
order by g.GroupName
```

FILE: GetAllPageTemplateMicroSummaries.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageTemplateMicroSummariesQuery
{
    private const string hql = """
        from PageTemplate t where t.IsArchived = false order by t.FileName
        """;

    public static IQuery GetAllPageTemplateMicroSummaries(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: GetAllPageTemplateMicroSummaries.hql | HqlQuery
```hql
from PageTemplate t where t.IsArchived = false order by t.FileName
```

FILE: GetPageWithAccessRulesById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageWithAccessRulesByIdQuery
{
    private const string hql = """
        select distinct p from Page p
        left join fetch p.AccessRules
        where p.PageId = :pageId
        """;

    public static IQuery GetPageWithAccessRulesById(ISession session, int pageId)
    {
        return session.CreateQuery(hql)
            .SetParameter("pageId", pageId);
    }
}
```

FILE: GetPageWithAccessRulesById.hql | HqlQuery
```hql
select distinct p from Page p
left join fetch p.AccessRules
where p.PageId = :pageId
```

FILE: GetPageInheritedAccessRules.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageInheritedAccessRulesQuery
{
    private const string hql = """
        select distinct c from PageDirectoryClosure c
        join fetch c.AncestorPageDirectory a
        left join fetch a.AccessRules
        left join fetch a.PageDirectoryPath
        where c.DescendantPageDirectoryId = :pageDirectoryId
        and exists (select r.PageDirectoryAccessRuleId from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId)
        order by c.Distance desc
        """;

    public static IQuery GetPageInheritedAccessRules(ISession session, int pageDirectoryId)
    {
        return session.CreateQuery(hql)
            .SetParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: GetPageInheritedAccessRules.hql | HqlQuery
```hql
select distinct c from PageDirectoryClosure c
join fetch c.AncestorPageDirectory a
left join fetch a.AccessRules
left join fetch a.PageDirectoryPath
where c.DescendantPageDirectoryId = :pageDirectoryId
and exists (select r.PageDirectoryAccessRuleId from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId)
order by c.Distance desc
```

FILE: GetPageDirectoryInheritedAccessRules.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryInheritedAccessRulesQuery
{
    private const string hql = """
        select distinct c from PageDirectoryClosure c
        join fetch c.AncestorPageDirectory a
        left join fetch a.AccessRules
        left join fetch a.PageDirectoryPath
        where c.DescendantPageDirectoryId = :pageDirectoryId
        and c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
        and exists (select r.PageDirectoryAccessRuleId from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId)
        order by c.Distance desc
        """;

    public static IQuery GetPageDirectoryInheritedAccessRules(ISession session, int pageDirectoryId)
    {
        return session.CreateQuery(hql)
            .SetParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: GetPageDirectoryInheritedAccessRules.hql | HqlQuery
```hql
select distinct c from PageDirectoryClosure c
join fetch c.AncestorPageDirectory a
left join fetch a.AccessRules
left join fetch a.PageDirectoryPath
where c.DescendantPageDirectoryId = :pageDirectoryId
and c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
and exists (select r.PageDirectoryAccessRuleId from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId)
order by c.Distance desc
```

FILE: GetPageDirectoryWithAccessRulesById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryWithAccessRulesByIdQuery
{
    private const string hql = """
        select distinct d from PageDirectory d
        left join fetch d.AccessRules
        where d.PageDirectoryId = :pageDirectoryId
        """;

    public static IQuery GetPageDirectoryWithAccessRulesById(ISession session, int pageDirectoryId)
    {
        return session.CreateQuery(hql)
            .SetParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: GetPageDirectoryWithAccessRulesById.hql | HqlQuery
```hql
select distinct d from PageDirectory d
left join fetch d.AccessRules
where d.PageDirectoryId = :pageDirectoryId
```

FILE: GetLatestPageVersionByPageId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetLatestPageVersionByPageIdQuery
{
    private const string hql = """
        select v from PageVersion v
        where v.PageTemplate.IsArchived = false
        and v.PageId = :pageId
        order by case when v.WorkFlowStatusId = :draftWorkFlowStatusId then 1 else 0 end desc,
        case when v.WorkFlowStatusId = :publishedWorkFlowStatusId then 1 else 0 end desc,
        v.CreateDate desc
        """;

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
```hql
select v from PageVersion v
where v.PageTemplate.IsArchived = false
and v.PageId = :pageId
order by case when v.WorkFlowStatusId = :draftWorkFlowStatusId then 1 else 0 end desc,
case when v.WorkFlowStatusId = :publishedWorkFlowStatusId then 1 else 0 end desc,
v.CreateDate desc
```

FILE: GetPageDirectoryMicroSummariesByIdRange.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryMicroSummariesByIdRangeQuery
{
    private const string hql = """
        select d.PageDirectoryId, coalesce(d.Name, d.UrlPath)
        from PageDirectory d
        where d.PageDirectoryId in (:pageDirectoryIds)
        """;

    public static IQuery GetPageDirectoryMicroSummariesByIdRange(ISession session, IEnumerable<int> pageDirectoryIds)
    {
        return session.CreateQuery(hql)
            .SetParameterList("pageDirectoryIds", pageDirectoryIds.ToList());
    }
}
```

FILE: GetPageDirectoryMicroSummariesByIdRange.hql | HqlQuery
```hql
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
        select d, d.Creator,
        (select count(p) from Page p where p.PageDirectoryId = d.PageDirectoryId)
        from PageDirectory d
        """;

    public static IQuery GetPageDirectoryTree(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: GetPageDirectoryTree.hql | HqlQuery
```hql
select d, d.Creator,
(select count(p) from Page p where p.PageDirectoryId = d.PageDirectoryId)
from PageDirectory d
```

FILE: GetPageVersionBySpecificVersion.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBySpecificVersionQuery
{
    private const string hql = """
        from PageVersion v
        where v.PageTemplate.IsArchived = false
        and v.PageId = :pageId
        and v.PageVersionId = :pageVersionId
        """;

    public static IQuery GetPageVersionBySpecificVersion(ISession session, int pageId, int pageVersionId)
    {
        return session.CreateQuery(hql)
            .SetParameter("pageId", pageId)
            .SetParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: GetPageVersionBySpecificVersion.hql | HqlQuery
```hql
from PageVersion v
where v.PageTemplate.IsArchived = false
and v.PageId = :pageId
and v.PageVersionId = :pageVersionId
```

FILE: GetPageVersionBlocksByPageVersionId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlocksByPageVersionIdQuery
{
    private const string hql = """
        from PageVersionBlock b
        where b.PageBlockType.IsArchived = false
        and b.PageVersionId = :pageVersionId
        """;

    public static IQuery GetPageVersionBlocksByPageVersionId(ISession session, int pageVersionId)
    {
        return session.CreateQuery(hql)
            .SetParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: GetPageVersionBlocksByPageVersionId.hql | HqlQuery
```hql
from PageVersionBlock b
where b.PageBlockType.IsArchived = false
and b.PageVersionId = :pageVersionId
```

FILE: GetPageVersionBlocksByPageVersionIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlocksByPageVersionIdsQuery
{
    private const string hql = """
        from PageVersionBlock b
        where b.PageBlockType.IsArchived = false
        and b.PageVersionId in (:pageVersionIds)
        """;

    public static IQuery GetPageVersionBlocksByPageVersionIds(ISession session, IEnumerable<int> pageVersionIds)
    {
        return session.CreateQuery(hql)
            .SetParameterList("pageVersionIds", pageVersionIds.ToList());
    }
}
```

FILE: GetPageVersionBlocksByPageVersionIds.hql | HqlQuery
```hql
from PageVersionBlock b
where b.PageBlockType.IsArchived = false
and b.PageVersionId in (:pageVersionIds)
```

FILE: GetPageRegionsByPageVersionId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRegionsByPageVersionIdQuery
{
    private const string hql = """
        select r from PageTemplateRegion r
        where r.PageTemplateId = (select v.PageTemplateId from PageVersion v where v.PageVersionId = :pageVersionId)
        and r.IsCustomEntityRegion = false
        order by r.UpdateDate
        """;

    public static IQuery GetPageRegionsByPageVersionId(ISession session, int pageVersionId)
    {
        return session.CreateQuery(hql)
            .SetParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: GetPageRegionsByPageVersionId.hql | HqlQuery
```hql
select r from PageTemplateRegion r
where r.PageTemplateId = (select v.PageTemplateId from PageVersion v where v.PageVersionId = :pageVersionId)
and r.IsCustomEntityRegion = false
order by r.UpdateDate
```

FILE: GetAllPagesWithAccessRules.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPagesWithAccessRulesQuery
{
    private const string hql = """
        select distinct p from Page p
        left join fetch p.AccessRules
        """;

    public static IQuery GetAllPagesWithAccessRules(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: GetAllPagesWithAccessRules.hql | HqlQuery
```hql
select distinct p from Page p
left join fetch p.AccessRules
```

FILE: GetAllPageVersionsForRouting.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageVersionsForRoutingQuery
{
    private const string hql = """
        select v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId
        from PageVersion v
        where v.PageTemplate.IsArchived = false
        """;

    public static IQuery GetAllPageVersionsForRouting(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: GetAllPageVersionsForRouting.hql | HqlQuery
```hql
select v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId
from PageVersion v
where v.PageTemplate.IsArchived = false
```

FILE: GetAllPageTemplatesForRouting.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageTemplatesForRoutingQuery
{
    private const string hql = """
        select t.PageTemplateId,
        (select count(r) from PageTemplateRegion r where r.PageTemplateId = t.PageTemplateId and r.IsCustomEntityRegion = false),
        (select count(r) from PageTemplateRegion r where r.PageTemplateId = t.PageTemplateId and r.IsCustomEntityRegion = true)
        from PageTemplate t
        where t.IsArchived = false
        """;

    public static IQuery GetAllPageTemplatesForRouting(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: GetAllPageTemplatesForRouting.hql | HqlQuery
```hql
select t.PageTemplateId,
(select count(r) from PageTemplateRegion r where r.PageTemplateId = t.PageTemplateId and r.IsCustomEntityRegion = false),
(select count(r) from PageTemplateRegion r where r.PageTemplateId = t.PageTemplateId and r.IsCustomEntityRegion = true)
from PageTemplate t
where t.IsArchived = false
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
```hql
from PageAccessRule r order by r.UserAreaCode, r.RoleId
```

FILE: GetLatestPagesByIdRange.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetLatestPagesByIdRangeQuery
{
    private const string hql = """
        select q.Page from PagePublishStatusQuery q
        where q.PublishStatusQueryId = :latestPublishStatusQueryId
        and q.PageVersion.PageTemplate.IsArchived = false
        and q.PageId in (:pageIds)
        """;

    public static IQuery GetLatestPagesByIdRange(ISession session, IEnumerable<int> pageIds, short latestPublishStatusQueryId)
    {
        return session.CreateQuery(hql)
            .SetParameter("latestPublishStatusQueryId", latestPublishStatusQueryId)
            .SetParameterList("pageIds", pageIds.ToList());
    }
}
```

FILE: GetLatestPagesByIdRange.hql | HqlQuery
```hql
select q.Page from PagePublishStatusQuery q
where q.PublishStatusQueryId = :latestPublishStatusQueryId
and q.PageVersion.PageTemplate.IsArchived = false
and q.PageId in (:pageIds)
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
```hql
select distinct t from PageTemplate t
left join fetch t.PageTemplateRegions
where t.PageTemplateId = :pageTemplateId
```

FILE: GetPageVersionBlockMicroSummariesByIdRange.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockMicroSummariesByIdRangeQuery
{
    private const string hql = """
        select b.PageVersionBlockId, v.PageId, v.Title,
        (select count(q) from PagePublishStatusQuery q where q.PageVersionId = v.PageVersionId)
        from PageVersionBlock b
        join b.PageVersion v
        where b.PageBlockType.IsArchived = false
        and b.PageVersionBlockId in (:pageVersionBlockIds)
        """;

    public static IQuery GetPageVersionBlockMicroSummariesByIdRange(ISession session, IEnumerable<int> pageVersionBlockIds)
    {
        return session.CreateQuery(hql)
            .SetParameterList("pageVersionBlockIds", pageVersionBlockIds.ToList());
    }
}
```

FILE: GetPageVersionBlockMicroSummariesByIdRange.hql | HqlQuery
```hql
select b.PageVersionBlockId, v.PageId, v.Title,
(select count(q) from PagePublishStatusQuery q where q.PageVersionId = v.PageVersionId)
from PageVersionBlock b
join b.PageVersion v
where b.PageBlockType.IsArchived = false
and b.PageVersionBlockId in (:pageVersionBlockIds)
```

FILE: GetPageVersionMicroSummariesByIdRange.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionMicroSummariesByIdRangeQuery
{
    private const string hql = """
        select v.PageVersionId, v.PageId, v.Title,
        (select count(q) from PagePublishStatusQuery q where q.PageVersionId = v.PageVersionId)
        from PageVersion v
        where v.PageVersionId in (:pageVersionIds)
        """;

    public static IQuery GetPageVersionMicroSummariesByIdRange(ISession session, IEnumerable<int> pageVersionIds)
    {
        return session.CreateQuery(hql)
            .SetParameterList("pageVersionIds", pageVersionIds.ToList());
    }
}
```

FILE: GetPageVersionMicroSummariesByIdRange.hql | HqlQuery
```hql
select v.PageVersionId, v.PageId, v.Title,
(select count(q) from PagePublishStatusQuery q where q.PageVersionId = v.PageVersionId)
from PageVersion v
where v.PageVersionId in (:pageVersionIds)
```

FILE: GetPageVersionsByPageId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionsByPageIdQuery
{
    private const string hql = """
        select v from PageVersion v
        where v.PageTemplate.IsArchived = false
        and v.PageId = :pageId
        order by case when v.WorkFlowStatusId = :draftWorkFlowStatusId then 1 else 0 end desc, v.CreateDate desc
        """;

    public static IQuery GetPageVersionsByPageId(ISession session, int pageId, int draftWorkFlowStatusId)
    {
        return session.CreateQuery(hql)
            .SetParameter("pageId", pageId)
            .SetParameter("draftWorkFlowStatusId", draftWorkFlowStatusId);
    }
}
```

FILE: GetPageVersionsByPageId.hql | HqlQuery
```hql
select v from PageVersion v
where v.PageTemplate.IsArchived = false
and v.PageId = :pageId
order by case when v.WorkFlowStatusId = :draftWorkFlowStatusId then 1 else 0 end desc, v.CreateDate desc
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
```hql
select r.RoleCode, r.RoleId from Role r where r.RoleCode is not null
```

FILE: GetCurrentUserForUpdate.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetCurrentUserForUpdateQuery
{
    private const string hql = """
        select u.Email, u.FirstName, u.LastName from User u
        where u.IsSystemAccount = false
        and u.DeletedDate is null
        and u.DeactivatedDate is null
        and u.UserId = :userId
        """;

    public static IQuery GetCurrentUserForUpdate(ISession session, int userId)
    {
        return session.CreateQuery(hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: GetCurrentUserForUpdate.hql | HqlQuery
```hql
select u.Email, u.FirstName, u.LastName from User u
where u.IsSystemAccount = false
and u.DeletedDate is null
and u.DeactivatedDate is null
and u.UserId = :userId
```

FILE: GetPageWithTagsById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageWithTagsByIdQuery
{
    private const string hql = """
        select distinct p from Page p
        left join fetch p.PageTags pt
        left join fetch pt.Tag
        where p.PageId = :id
        """;

    public static IQuery GetPageWithTagsById(ISession session, int id)
    {
        return session.CreateQuery(hql)
            .SetParameter("id", id);
    }
}
```

FILE: GetPageWithTagsById.hql | HqlQuery
```hql
select distinct p from Page p
left join fetch p.PageTags pt
left join fetch pt.Tag
where p.PageId = :id
```

FILE: GetPageDirectoryById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryByIdQuery
{
    private const string hql = """
        from PageDirectory d where d.PageDirectoryId = :id
        """;

    public static IQuery GetPageDirectoryById(ISession session, int id)
    {
        return session.CreateQuery(hql)
            .SetParameter("id", id);
    }
}
```

FILE: GetPageDirectoryById.hql | HqlQuery
```hql
from PageDirectory d where d.PageDirectoryId = :id
```

FILE: GetDraftPageVersionByPageId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetDraftPageVersionByPageIdQuery
{
    private const string hql = """
        from PageVersion v
        where v.PageTemplate.IsArchived = false
        and v.PageId = :id
        and v.WorkFlowStatusId = :draftWorkFlowStatusId
        """;

    public static IQuery GetDraftPageVersionByPageId(ISession session, int id, int draftWorkFlowStatusId)
    {
        return session.CreateQuery(hql)
            .SetParameter("id", id)
            .SetParameter("draftWorkFlowStatusId", draftWorkFlowStatusId);
    }
}
```

FILE: GetDraftPageVersionByPageId.hql | HqlQuery
```hql
from PageVersion v
where v.PageTemplate.IsArchived = false
and v.PageId = :id
and v.WorkFlowStatusId = :draftWorkFlowStatusId
```

FILE: GetPageVersionBlockForUpdateById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockForUpdateByIdQuery
{
    private const string hql = """
        select b, b.PageBlockType.FileName from PageVersionBlock b
        where b.PageVersionBlockId = :id
        """;

    public static IQuery GetPageVersionBlockForUpdateById(ISession session, int id)
    {
        return session.CreateQuery(hql)
            .SetParameter("id", id);
    }
}
```

FILE: GetPageVersionBlockForUpdateById.hql | HqlQuery
```hql
select b, b.PageBlockType.FileName from PageVersionBlock b
where b.PageVersionBlockId = :id
```

FILE: GetUserForUpdateById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserForUpdateByIdQuery
{
    private const string hql = """
        from User u
        where u.DeletedDate is null
        and u.IsSystemAccount = false
        and u.UserId = :id
        """;

    public static IQuery GetUserForUpdateById(ISession session, int id)
    {
        return session.CreateQuery(hql)
            .SetParameter("id", id);
    }
}
```

FILE: GetUserForUpdateById.hql | HqlQuery
```hql
from User u
where u.DeletedDate is null
and u.IsSystemAccount = false
and u.UserId = :id
```

FILE: GetUserWithCreatorAndRoleById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserWithCreatorAndRoleByIdQuery
{
    private const string hql = """
        select u from User u
        left join fetch u.Creator
        left join fetch u.Role
        where u.UserId = :userId
        """;

    public static IQuery GetUserWithCreatorAndRoleById(ISession session, int userId)
    {
        return session.CreateQuery(hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: GetUserWithCreatorAndRoleById.hql | HqlQuery
```hql
select u from User u
left join fetch u.Creator
left join fetch u.Role
where u.UserId = :userId
```

FILE: GetUserMicroSummaryByEmail.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByEmailQuery
{
    private const string hql = """
        from User u where u.UserAreaCode = :userAreaCode and u.Email = :email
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
```hql
from User u where u.UserAreaCode = :userAreaCode and u.Email = :email
```

FILE: GetUserMicroSummaryByUsername.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByUsernameQuery
{
    private const string hql = """
        from User u where u.UserAreaCode = :userAreaCode and u.UniqueUsername = :username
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
```hql
from User u where u.UserAreaCode = :userAreaCode and u.UniqueUsername = :username
```

FILE: GetUserById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserByIdQuery
{
    private const string hql = """
        from User u where u.UserId = :userId
        """;

    public static IQuery GetUserById(ISession session, int userId)
    {
        return session.CreateQuery(hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: GetUserById.hql | HqlQuery
```hql
from User u where u.UserId = :userId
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
```hql
select u.Email from User u where u.UserId = :userId
```

FILE: GetPageVersionBlockRenderDetailsById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdQuery
{
    private const string hql = """
        select b, b.PageBlockType.FileName from PageVersionBlock b
        where b.PageBlockType.IsArchived = false
        and b.PageVersionBlockId = :pageVersionBlockId
        """;

    public static IQuery GetPageVersionBlockRenderDetailsById(ISession session, int pageVersionBlockId)
    {
        return session.CreateQuery(hql)
            .SetParameter("pageVersionBlockId", pageVersionBlockId);
    }
}
```

FILE: GetPageVersionBlockRenderDetailsById.hql | HqlQuery
```hql
select b, b.PageBlockType.FileName from PageVersionBlock b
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
```hql
select b.PageVersionBlockId from PageVersionBlock b
where b.PageBlockType.IsArchived = false
and b.PageVersionId = :pageVersionId
and b.PageTemplateRegionId = :pageTemplateRegionId
order by b.Ordering
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact model version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity classes use the namespace of the input, Cofoundry.Domain.Data, and each file carries its own using System and System.Collections.Generic.",
    "Every mapped property is public virtual. Attributes, the [Obsolete] markers, the IEntity*/ICreateAuditable/IUpdateAuditable interfaces and the interface-based methods were dropped. Role.IsAnonymousRole and Role.IsSuperAdminRole were dropped because they use types outside the input.",
    "The C# 14 field-keyword navigation getters that throw NavigationPropertyNotInitializedException were replaced by plain virtual auto-properties initialised with null!, so NHibernate never hits a throwing getter during dirty checking.",
    "CofoundryDbContext, its OnModelCreating and its DbSet properties were not translated: NHibernate has no context class, and the session factory and its configuration are out of scope. The mappings in the hbm.xml file take the place of the Map classes.",
    "Each Map class became a class element in one hbm.xml document, Cofoundry.Domain.Data.hbm.xml. No assembly attribute is written. Class names are fully qualified.",
    "Schema: every table carries schema=\"{{schema}}\". The table name User is a reserved word in T-SQL, so it is written as `User` with backticks, which NHibernate quotes for SQL Server.",
    "Surrogate keys use the identity generator. UserArea uses the assigned generator for its char(3) key, and PageDirectoryPath uses assigned for its key, which is also a foreign key to PageDirectory through a constrained one-to-one.",
    "Composite keys use composite-id mapped=\"true\", with the key properties on the entity itself, so no extra key classes were needed.",
    "Each foreign key column is mapped twice: a writable scalar property (the int or string FK) and a read-only many-to-one (insert=\"false\" update=\"false\"). Setting a navigation reference alone therefore does not persist; the scalar FK is the writable one.",
    "Collections are mapped as set, not bag, and initialised as HashSet, so that queries fetching several collections do not raise MultipleBagFetchException.",
    "The ParentGroupId property of PageGroup maps to the ParentPageGroupId column, as in the input map.",
    "datetime2(7) columns map to the default DateTime type, which NHibernate writes as datetime, so sub-millisecond precision is not preserved on writes. Reads are unaffected.",
    "char(n) columns are mapped as string with the same length, so the parameter is nvarchar(n). Comparisons ignore trailing spaces, so results are unchanged. varchar(50) (FileNameOnDisk) maps to AnsiString.",
    "nvarchar(max) columns use length=\"2147483647\" so that NHibernate declares the parameter as nvarchar(max) and does not truncate values at 255 characters.",
    "binary(32) maps to BinaryType with length 32.",
    "Nullable bit columns such as User.IsSystemAccount are mapped to non-nullable bool, as in the entity; rows with NULL would fail to load in EF as well. PageDirectory.AccessRuleViolationActionId is nullable in the DB but int in the entity, with the same consequence.",
    "Each query is one file pair. The C# file carries the HQL as a private constant with the same text as the .hql file, so that it compiles on its own; the HQL text is therefore present in both files.",
    "Enum values WorkFlowStatus.Draft, WorkFlowStatus.Published and PublishStatusQuery.Latest are not in the input, so they are passed as parameters (draftWorkFlowStatusId, publishedWorkFlowStatusId, latestPublishStatusQueryId) instead of being hard-coded.",
    "Queries that the input builds from a status filter (FilterByStatus, FilterActive, which are not defined in the input) were not translated: the else branches of GetPageRenderDetailsById, GetPageRenderSummaryById and GetPageRenderDetailsByIdRange, and the page lookup of GetPageSummariesByIdRange by status are left out.",
    "GetPageRegionsByPageVersionId is transcribed from commented-out code in GetPageRegionDetailsByPageVersionIdQueryHandler, and the FilterActive condition is omitted.",
    "Paging (ToPagedResultAsync) is not part of the query: GetPageVersionsByPageId returns an unpaged query, and the caller applies SetFirstResult and SetMaxResults.",
    "Eager fetch joins listed in the input Include calls were kept only where they change the shape of the result (collections and projections). Other Includes were dropped, because lazy loading in the open session returns the same rows.",
    "FirstOrDefault, SingleOrDefault and ToArray semantics are the caller's responsibility: the query methods return the unfiltered IQuery, and the caller chooses UniqueResult, SetMaxResults(1) or List.",
    "Email normalisation (NormalizeEmail) and username uniquification (UniquifyUsername) are domain services that are not in the input; the caller passes already normalised values to GetUserMicroSummaryByEmail and GetUserMicroSummaryByUsername.",
    "An empty list passed to SetParameterList produces invalid SQL (IN ()); the caller must not call these queries with an empty list, while EF handled that case.",
    "The query class names end in Query and differ from the method names, because a class cannot share its name with one of its methods.",
    "Business-logic-only handlers (for example AuthenticateUserCredentialsQueryHandler beyond its user lookup, the mapper-driven handlers, and handlers that only call other query handlers) were not translated as queries, since they hold no data access of their own beyond the queries listed here.",
    "The handler GetPageVersionBlockRenderDetailsByIdQueryHandler.GetCustomTemplate returns null in the input and does not query the database, so no query was written for it.",
    "The handlers GetPageRegionDetailsByPageVersionIdQueryHandler.GetRegionsAsync and GetPageRenderDetailsByIdQueryHandler.QueryPageAsync contain code that does not compile in the input (undefined dbRegions and queryResult); only their compilable data access is translated.",
    "GetPageDetailsById, GetPageRouteLookup and the other handlers that use projections with DTO types not in the input (PageVersionQueryResult, PageTemplateQueryResult, RootEntityMicroSummary, ChildEntityMicroSummary) return the projection as tuples (object[]) instead of DTOs.",
    "Page directory closure queries filter out the self-referencing row where the input does (GetPageDirectoryAccessDetailsByPageDirectoryId), and keep it where the input keeps it (GetPageAccessRuleSetDetailsByPageId)."
  ]
}
```