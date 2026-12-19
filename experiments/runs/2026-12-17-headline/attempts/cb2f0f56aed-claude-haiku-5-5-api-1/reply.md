FILE: User.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class User
{
    public virtual int UserId { get; set; }
    public virtual string? FirstName { get; set; }
    public virtual string? LastName { get; set; }
    public virtual string? Email { get; set; }
    public virtual string Username { get; set; } = string.Empty;
    public virtual string? Password { get; set; }
    public virtual DateTime CreateDate { get; set; }
    public virtual DateTime LastPasswordChangeDate { get; set; }
    public virtual DateTime? PreviousSignInDate { get; set; }
    public virtual DateTime? LastSignInDate { get; set; }
    public virtual bool RequirePasswordChange { get; set; }
    public virtual int? CreatorId { get; set; }
    public virtual int RoleId { get; set; }
    public virtual string UserAreaCode { get; set; } = string.Empty;
    public virtual int? PasswordHashVersion { get; set; }
    public virtual bool IsSystemAccount { get; set; }
    public virtual int? EmailDomainId { get; set; }
    public virtual string? UniqueEmail { get; set; }
    public virtual string UniqueUsername { get; set; } = string.Empty;
    public virtual string SecurityStamp { get; set; } = string.Empty;
    public virtual DateTime? AccountVerifiedDate { get; set; }
    public virtual DateTime? DeletedDate { get; set; }
    public virtual DateTime? DeactivatedDate { get; set; }
    public virtual string? DisplayName { get; set; }
    public virtual User? Creator { get; set; }
    public virtual Role Role { get; set; } = null!;
    public virtual UserArea UserArea { get; set; } = null!;
    public virtual EmailDomain? EmailDomain { get; set; }
}
```

FILE: UserArea.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class UserArea
{
    public virtual string UserAreaCode { get; set; } = string.Empty;
    public virtual string Name { get; set; } = string.Empty;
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
}
```

FILE: RolePermission.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class RolePermission
{
    public virtual int RoleId { get; set; }
    public virtual int PermissionId { get; set; }
    public virtual Role Role { get; set; } = null!;
    public virtual Permission Permission { get; set; } = null!;

    public override bool Equals(object? obj)
    {
        return obj is RolePermission other && RoleId == other.RoleId && PermissionId == other.PermissionId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(RoleId, PermissionId);
    }
}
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
}
```

FILE: ImageAssetTag.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class ImageAssetTag
{
    public virtual int ImageAssetId { get; set; }
    public virtual int TagId { get; set; }
    public virtual DateTime CreateDate { get; set; }
    public virtual int CreatorId { get; set; }
    public virtual ImageAsset ImageAsset { get; set; } = null!;
    public virtual Tag Tag { get; set; } = null!;
    public virtual User Creator { get; set; } = null!;

    public override bool Equals(object? obj)
    {
        return obj is ImageAssetTag other && ImageAssetId == other.ImageAssetId && TagId == other.TagId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(ImageAssetId, TagId);
    }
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
}
```

FILE: ImageAssetGroupItem.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class ImageAssetGroupItem
{
    public virtual int ImageAssetId { get; set; }
    public virtual int ImageAssetGroupId { get; set; }
    public virtual int CreatorId { get; set; }
    public virtual DateTime CreateDate { get; set; }
    public virtual int Ordering { get; set; }
    public virtual ImageAsset ImageAsset { get; set; } = null!;
    public virtual ImageAssetGroup ImageAssetGroup { get; set; } = null!;
    public virtual User Creator { get; set; } = null!;

    public override bool Equals(object? obj)
    {
        return obj is ImageAssetGroupItem other
            && ImageAssetId == other.ImageAssetId
            && ImageAssetGroupId == other.ImageAssetGroupId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(ImageAssetId, ImageAssetGroupId);
    }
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
    public virtual int? AccessRuleViolationActionId { get; set; }
    public virtual string? UserAreaCodeForSignInRedirect { get; set; }
    public virtual UserArea? UserAreaForSignInRedirect { get; set; }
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
    public virtual int DescendantPageDirectoryId { get; set; }
    public virtual int Distance { get; set; }
    public virtual PageDirectory AncestorPageDirectory { get; set; } = null!;
    public virtual PageDirectory DescendantPageDirectory { get; set; } = null!;

    public override bool Equals(object? obj)
    {
        return obj is PageDirectoryClosure other
            && AncestorPageDirectoryId == other.AncestorPageDirectoryId
            && DescendantPageDirectoryId == other.DescendantPageDirectoryId;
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
namespace Cofoundry.Domain.Data;

public class PageDirectoryLocale
{
    public virtual int PageDirectoryLocaleId { get; set; }
    public virtual int PageDirectoryId { get; set; }
    public virtual int LocaleId { get; set; }
    public virtual string UrlPath { get; set; } = string.Empty;
    public virtual DateTime CreateDate { get; set; }
    public virtual int CreatorId { get; set; }
    public virtual PageDirectory PageDirectory { get; set; } = null!;
    public virtual Locale Locale { get; set; } = null!;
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
    public virtual string UserAreaCode { get; set; } = string.Empty;
    public virtual int? RoleId { get; set; }
    public virtual int CreatorId { get; set; }
    public virtual DateTime CreateDate { get; set; }
    public virtual PageDirectory PageDirectory { get; set; } = null!;
    public virtual UserArea UserArea { get; set; } = null!;
    public virtual Role? Role { get; set; }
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
    public virtual DateTime CreateDate { get; set; }
    public virtual bool IsCustomEntityRegion { get; set; }
    public virtual DateTime UpdateDate { get; set; }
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
    public virtual DateTime CreateDate { get; set; }
    public virtual bool IsArchived { get; set; }
    public virtual DateTime UpdateDate { get; set; }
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
    public virtual string FileName { get; set; } = string.Empty;
    public virtual DateTime CreateDate { get; set; }
    public virtual string? Description { get; set; }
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
}
```

FILE: PageTag.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageTag
{
    public virtual int PageId { get; set; }
    public virtual int TagId { get; set; }
    public virtual DateTime CreateDate { get; set; }
    public virtual int CreatorId { get; set; }
    public virtual Page Page { get; set; } = null!;
    public virtual Tag Tag { get; set; } = null!;
    public virtual User Creator { get; set; } = null!;

    public override bool Equals(object? obj)
    {
        return obj is PageTag other && PageId == other.PageId && TagId == other.TagId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(PageId, TagId);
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
}
```

FILE: PageGroupItem.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageGroupItem
{
    public virtual int PageId { get; set; }
    public virtual int PageGroupId { get; set; }
    public virtual int Ordering { get; set; }
    public virtual int CreatorId { get; set; }
    public virtual DateTime CreateDate { get; set; }
    public virtual Page Page { get; set; } = null!;
    public virtual PageGroup PageGroup { get; set; } = null!;
    public virtual User Creator { get; set; } = null!;

    public override bool Equals(object? obj)
    {
        return obj is PageGroupItem other && PageId == other.PageId && PageGroupId == other.PageGroupId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(PageId, PageGroupId);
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
    public virtual int CreatorId { get; set; }
    public virtual User Creator { get; set; } = null!;
    public virtual DateTime CreateDate { get; set; }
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

    public override bool Equals(object? obj)
    {
        return obj is PagePublishStatusQuery other
            && PageId == other.PageId
            && PublishStatusQueryId == other.PublishStatusQueryId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(PageId, PublishStatusQueryId);
    }
}
```

FILE: Cofoundry.Domain.Data.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Cofoundry.Domain.Data">

  <class name="UserArea" table="UserArea" schema="{{schema}}">
    <id name="UserAreaCode" column="UserAreaCode" type="AnsiStringFixedLength" length="3">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="string" length="20" />
  </class>

  <class name="User" table="User" schema="{{schema}}">
    <id name="UserId" column="UserId" type="int">
      <generator class="identity" />
    </id>
    <property name="FirstName" column="FirstName" type="string" length="32" />
    <property name="LastName" column="LastName" type="string" length="32" />
    <property name="Email" column="Email" type="string" length="150" />
    <property name="Username" column="Username" type="string" length="150" not-null="true" />
    <property name="Password" type="string">
      <column name="Password" sql-type="nvarchar(max)" />
    </property>
    <property name="CreateDate" column="CreateDate" type="DateTime" not-null="true" />
    <property name="LastPasswordChangeDate" column="LastPasswordChangeDate" type="DateTime" not-null="true" />
    <property name="PreviousSignInDate" column="PreviousSignInDate" type="DateTime" />
    <property name="LastSignInDate" column="LastSignInDate" type="DateTime" />
    <property name="RequirePasswordChange" column="RequirePasswordChange" type="boolean" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="int" />
    <property name="RoleId" column="RoleId" type="int" not-null="true" />
    <property name="UserAreaCode" column="UserAreaCode" type="AnsiStringFixedLength" length="3" not-null="true" />
    <property name="PasswordHashVersion" column="PasswordHashVersion" type="int" />
    <property name="IsSystemAccount" column="IsSystemAccount" type="boolean" />
    <property name="EmailDomainId" column="EmailDomainId" type="int" />
    <property name="UniqueEmail" column="UniqueEmail" type="string" length="150" />
    <property name="UniqueUsername" column="UniqueUsername" type="string" length="150" not-null="true" />
    <property name="SecurityStamp" type="string">
      <column name="SecurityStamp" sql-type="nvarchar(max)" not-null="true" />
    </property>
    <property name="AccountVerifiedDate" column="AccountVerifiedDate" type="DateTime" />
    <property name="DeletedDate" column="DeletedDate" type="DateTime" />
    <property name="DeactivatedDate" column="DeactivatedDate" type="DateTime" />
    <property name="DisplayName" column="DisplayName" type="string" length="150" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" />
    <many-to-one name="Role" class="Role" column="RoleId" insert="false" update="false" not-null="true" />
    <many-to-one name="UserArea" class="UserArea" column="UserAreaCode" insert="false" update="false" not-null="true" />
    <many-to-one name="EmailDomain" class="EmailDomain" column="EmailDomainId" insert="false" update="false" />
  </class>

  <class name="Role" table="Role" schema="{{schema}}">
    <id name="RoleId" column="RoleId" type="int">
      <generator class="identity" />
    </id>
    <property name="Title" column="Title" type="string" length="50" not-null="true" />
    <property name="RoleCode" column="RoleCode" type="AnsiStringFixedLength" length="3" />
    <property name="UserAreaCode" column="UserAreaCode" type="AnsiStringFixedLength" length="3" not-null="true" />
    <many-to-one name="UserArea" class="UserArea" column="UserAreaCode" insert="false" update="false" not-null="true" />
  </class>

  <class name="Permission" table="Permission" schema="{{schema}}">
    <id name="PermissionId" column="PermissionId" type="int">
      <generator class="identity" />
    </id>
    <property name="EntityDefinitionCode" column="EntityDefinitionCode" type="AnsiStringFixedLength" length="6" />
    <property name="PermissionCode" column="PermissionCode" type="AnsiStringFixedLength" length="6" not-null="true" />
  </class>

  <class name="RolePermission" table="RolePermission" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="RoleId" column="RoleId" type="int" />
      <key-property name="PermissionId" column="PermissionId" type="int" />
    </composite-id>
    <many-to-one name="Role" class="Role" column="RoleId" insert="false" update="false" not-null="true" />
    <many-to-one name="Permission" class="Permission" column="PermissionId" insert="false" update="false" not-null="true" />
  </class>

  <class name="EmailDomain" table="EmailDomain" schema="{{schema}}">
    <id name="EmailDomainId" column="EmailDomainId" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="string" length="255" not-null="true" />
    <property name="NameHash" type="binary">
      <column name="NameHash" sql-type="binary(32)" not-null="true" />
    </property>
    <property name="CreateDate" column="CreateDate" type="DateTime" not-null="true" />
  </class>

  <class name="Locale" table="Locale" schema="{{schema}}">
    <id name="LocaleId" column="LocaleId" type="int">
      <generator class="identity" />
    </id>
    <property name="ParentLocaleId" column="ParentLocaleId" type="int" />
    <property name="IETFLanguageTag" column="IETFLanguageTag" type="string" length="16" not-null="true" />
    <property name="LocaleName" column="LocaleName" type="string" length="64" not-null="true" />
    <property name="IsActive" column="IsActive" type="boolean" not-null="true" />
    <many-to-one name="ParentLocale" class="Locale" column="ParentLocaleId" insert="false" update="false" />
  </class>

  <class name="Tag" table="Tag" schema="{{schema}}">
    <id name="TagId" column="TagId" type="int">
      <generator class="identity" />
    </id>
    <property name="TagText" column="TagText" type="string" length="32" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="DateTime" not-null="true" />
  </class>

  <class name="ImageAsset" table="ImageAsset" schema="{{schema}}">
    <id name="ImageAssetId" column="ImageAssetId" type="int">
      <generator class="identity" />
    </id>
    <property name="FileName" column="FileName" type="string" length="130" not-null="true" />
    <property name="WidthInPixels" column="WidthInPixels" type="int" not-null="true" />
    <property name="HeightInPixels" column="HeightInPixels" type="int" not-null="true" />
    <property name="FileExtension" column="FileExtension" type="string" length="30" not-null="true" />
    <property name="FileSizeInBytes" column="FileSizeInBytes" type="long" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="int" not-null="true" />
    <property name="UpdateDate" column="UpdateDate" type="DateTime" not-null="true" />
    <property name="DefaultAnchorLocation" column="ImageCropAnchorLocationId" type="int" />
    <property name="UpdaterId" column="UpdaterId" type="int" not-null="true" />
    <property name="Title" column="Title" type="string" length="130" not-null="true" />
    <property name="FileUpdateDate" column="FileUpdateDate" type="DateTime" not-null="true" />
    <property name="FileNameOnDisk" column="FileNameOnDisk" type="AnsiString" length="50" not-null="true" />
    <property name="VerificationToken" column="VerificationToken" type="AnsiStringFixedLength" length="6" not-null="true" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" not-null="true" />
    <many-to-one name="Updater" class="User" column="UpdaterId" insert="false" update="false" not-null="true" />
  </class>

  <class name="ImageAssetTag" table="ImageAssetTag" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="ImageAssetId" column="ImageAssetId" type="int" />
      <key-property name="TagId" column="TagId" type="int" />
    </composite-id>
    <property name="CreateDate" column="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="int" not-null="true" />
    <many-to-one name="ImageAsset" class="ImageAsset" column="ImageAssetId" insert="false" update="false" not-null="true" />
    <many-to-one name="Tag" class="Tag" column="TagId" insert="false" update="false" not-null="true" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" not-null="true" />
  </class>

  <class name="ImageAssetGroup" table="ImageAssetGroup" schema="{{schema}}">
    <id name="ImageAssetGroupId" column="ImageAssetGroupId" type="int">
      <generator class="identity" />
    </id>
    <property name="GroupName" column="GroupName" type="string" length="64" not-null="true" />
    <property name="ParentImageAssetGroupId" column="ParentImageAssetGroupId" type="int" />
    <property name="CreateDate" column="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="int" not-null="true" />
    <many-to-one name="ParentImageAssetGroup" class="ImageAssetGroup" column="ParentImageAssetGroupId" insert="false" update="false" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" not-null="true" />
  </class>

  <class name="ImageAssetGroupItem" table="ImageAssetGroupItem" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="ImageAssetId" column="ImageAssetId" type="int" />
      <key-property name="ImageAssetGroupId" column="ImageAssetGroupId" type="int" />
    </composite-id>
    <property name="CreatorId" column="CreatorId" type="int" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="DateTime" not-null="true" />
    <property name="Ordering" column="Ordering" type="int" not-null="true" />
    <many-to-one name="ImageAsset" class="ImageAsset" column="ImageAssetId" insert="false" update="false" not-null="true" />
    <many-to-one name="ImageAssetGroup" class="ImageAssetGroup" column="ImageAssetGroupId" insert="false" update="false" not-null="true" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" not-null="true" />
  </class>

  <class name="PageDirectory" table="PageDirectory" schema="{{schema}}">
    <id name="PageDirectoryId" column="PageDirectoryId" type="int">
      <generator class="identity" />
    </id>
    <property name="ParentPageDirectoryId" column="ParentPageDirectoryId" type="int" />
    <property name="Name" column="Name" type="string" length="200" />
    <property name="UrlPath" column="UrlPath" type="string" length="200" not-null="true" />
    <property name="AccessRuleViolationActionId" column="AccessRuleViolationActionId" type="int" />
    <property name="UserAreaCodeForSignInRedirect" column="UserAreaCodeForSignInRedirect" type="AnsiStringFixedLength" length="3" />
    <property name="CreateDate" column="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="int" not-null="true" />
    <many-to-one name="ParentPageDirectory" class="PageDirectory" column="ParentPageDirectoryId" insert="false" update="false" />
    <many-to-one name="UserAreaForSignInRedirect" class="UserArea" column="UserAreaCodeForSignInRedirect" insert="false" update="false" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" not-null="true" />
  </class>

  <class name="PageDirectoryClosure" table="PageDirectoryClosure" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="AncestorPageDirectoryId" column="AncestorPageDirectoryId" type="int" />
      <key-property name="DescendantPageDirectoryId" column="DescendantPageDirectoryId" type="int" />
    </composite-id>
    <property name="Distance" column="Distance" type="int" not-null="true" />
    <many-to-one name="AncestorPageDirectory" class="PageDirectory" column="AncestorPageDirectoryId" insert="false" update="false" not-null="true" />
    <many-to-one name="DescendantPageDirectory" class="PageDirectory" column="DescendantPageDirectoryId" insert="false" update="false" not-null="true" />
  </class>

  <class name="PageDirectoryPath" table="PageDirectoryPath" schema="{{schema}}">
    <id name="PageDirectoryId" column="PageDirectoryId" type="int">
      <generator class="assigned" />
    </id>
    <one-to-one name="PageDirectory" class="PageDirectory" constrained="true" />
    <property name="Depth" column="Depth" type="int" not-null="true" />
    <property name="FullUrlPath" type="string">
      <column name="FullUrlPath" sql-type="nvarchar(max)" not-null="true" />
    </property>
  </class>

  <class name="PageDirectoryLocale" table="PageDirectoryLocale" schema="{{schema}}">
    <id name="PageDirectoryLocaleId" column="PageDirectoryLocaleId" type="int">
      <generator class="identity" />
    </id>
    <property name="PageDirectoryId" column="PageDirectoryId" type="int" not-null="true" />
    <property name="LocaleId" column="LocaleId" type="int" not-null="true" />
    <property name="UrlPath" column="UrlPath" type="string" length="64" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="int" not-null="true" />
    <many-to-one name="PageDirectory" class="PageDirectory" column="PageDirectoryId" insert="false" update="false" not-null="true" />
    <many-to-one name="Locale" class="Locale" column="LocaleId" insert="false" update="false" not-null="true" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" not-null="true" />
  </class>

  <class name="PageDirectoryAccessRule" table="PageDirectoryAccessRule" schema="{{schema}}">
    <id name="PageDirectoryAccessRuleId" column="PageDirectoryAccessRuleId" type="int">
      <generator class="identity" />
    </id>
    <property name="PageDirectoryId" column="PageDirectoryId" type="int" not-null="true" />
    <property name="UserAreaCode" column="UserAreaCode" type="AnsiStringFixedLength" length="3" not-null="true" />
    <property name="RoleId" column="RoleId" type="int" />
    <property name="CreatorId" column="CreatorId" type="int" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="DateTime" not-null="true" />
    <many-to-one name="PageDirectory" class="PageDirectory" column="PageDirectoryId" insert="false" update="false" not-null="true" />
    <many-to-one name="UserArea" class="UserArea" column="UserAreaCode" insert="false" update="false" not-null="true" />
    <many-to-one name="Role" class="Role" column="RoleId" insert="false" update="false" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" not-null="true" />
  </class>

  <class name="PageTemplate" table="PageTemplate" schema="{{schema}}">
    <id name="PageTemplateId" column="PageTemplateId" type="int">
      <generator class="identity" />
    </id>
    <property name="FileName" column="FileName" type="string" length="100" not-null="true" />
    <property name="Description" type="string">
      <column name="Description" sql-type="nvarchar(max)" />
    </property>
    <property name="CreateDate" column="CreateDate" type="DateTime" not-null="true" />
    <property name="FullPath" column="FullPath" type="string" length="400" not-null="true" />
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
    <property name="CustomEntityDefinitionCode" column="CustomEntityDefinitionCode" type="AnsiStringFixedLength" length="6" />
    <property name="CustomEntityModelType" column="CustomEntityModelType" type="string" length="400" />
    <property name="PageTypeId" column="PageTypeId" type="int" not-null="true" />
    <property name="IsArchived" column="IsArchived" type="boolean" not-null="true" />
    <property name="UpdateDate" column="UpdateDate" type="DateTime" not-null="true" />
  </class>

  <class name="PageTemplateRegion" table="PageTemplateRegion" schema="{{schema}}">
    <id name="PageTemplateRegionId" column="PageTemplateRegionId" type="int">
      <generator class="identity" />
    </id>
    <property name="PageTemplateId" column="PageTemplateId" type="int" not-null="true" />
    <property name="Name" column="Name" type="string" length="50" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="DateTime" not-null="true" />
    <property name="IsCustomEntityRegion" column="IsCustomEntityRegion" type="boolean" not-null="true" />
    <property name="UpdateDate" column="UpdateDate" type="DateTime" not-null="true" />
    <many-to-one name="PageTemplate" class="PageTemplate" column="PageTemplateId" insert="false" update="false" not-null="true" />
  </class>

  <class name="PageBlockType" table="PageBlockType" schema="{{schema}}">
    <id name="PageBlockTypeId" column="PageBlockTypeId" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="string" length="50" not-null="true" />
    <property name="Description" type="string">
      <column name="Description" sql-type="nvarchar(max)" />
    </property>
    <property name="FileName" column="FileName" type="string" length="50" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="DateTime" not-null="true" />
    <property name="IsArchived" column="IsArchived" type="boolean" not-null="true" />
    <property name="UpdateDate" column="UpdateDate" type="DateTime" not-null="true" />
  </class>

  <class name="PageBlockTypeTemplate" table="PageBlockTypeTemplate" schema="{{schema}}">
    <id name="PageBlockTypeTemplateId" column="PageBlockTypeTemplateId" type="int">
      <generator class="identity" />
    </id>
    <property name="PageBlockTypeId" column="PageBlockTypeId" type="int" not-null="true" />
    <property name="Name" column="Name" type="string" length="50" not-null="true" />
    <property name="FileName" column="FileName" type="string" length="50" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="DateTime" not-null="true" />
    <property name="Description" type="string">
      <column name="Description" sql-type="nvarchar(max)" />
    </property>
    <many-to-one name="PageBlockType" class="PageBlockType" column="PageBlockTypeId" insert="false" update="false" not-null="true" />
  </class>

  <class name="Page" table="Page" schema="{{schema}}">
    <id name="PageId" column="PageId" type="int">
      <generator class="identity" />
    </id>
    <property name="PageDirectoryId" column="PageDirectoryId" type="int" not-null="true" />
    <property name="LocaleId" column="LocaleId" type="int" />
    <property name="UrlPath" column="UrlPath" type="string" length="200" not-null="true" />
    <property name="PageTypeId" column="PageTypeId" type="int" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="int" not-null="true" />
    <property name="CustomEntityDefinitionCode" column="CustomEntityDefinitionCode" type="AnsiStringFixedLength" length="6" />
    <property name="PublishStatusCode" column="PublishStatusCode" type="AnsiStringFixedLength" length="1" not-null="true" />
    <property name="PublishDate" column="PublishDate" type="DateTime" />
    <property name="AccessRuleViolationActionId" column="AccessRuleViolationActionId" type="int" not-null="true" />
    <property name="UserAreaCodeForSignInRedirect" column="UserAreaCodeForSignInRedirect" type="AnsiStringFixedLength" length="3" />
    <property name="LastPublishDate" column="LastPublishDate" type="DateTime" />
    <many-to-one name="PageDirectory" class="PageDirectory" column="PageDirectoryId" insert="false" update="false" not-null="true" />
    <many-to-one name="Locale" class="Locale" column="LocaleId" insert="false" update="false" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" not-null="true" />
    <many-to-one name="UserAreaForSignInRedirect" class="UserArea" column="UserAreaCodeForSignInRedirect" insert="false" update="false" />
  </class>

  <class name="PageTag" table="PageTag" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="PageId" column="PageId" type="int" />
      <key-property name="TagId" column="TagId" type="int" />
    </composite-id>
    <property name="CreateDate" column="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="int" not-null="true" />
    <many-to-one name="Page" class="Page" column="PageId" insert="false" update="false" not-null="true" />
    <many-to-one name="Tag" class="Tag" column="TagId" insert="false" update="false" not-null="true" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" not-null="true" />
  </class>

  <class name="PageGroup" table="PageGroup" schema="{{schema}}">
    <id name="PageGroupId" column="PageGroupId" type="int">
      <generator class="identity" />
    </id>
    <property name="GroupName" column="GroupName" type="string" length="64" not-null="true" />
    <property name="ParentGroupId" column="ParentPageGroupId" type="int" />
    <property name="CreateDate" column="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="int" not-null="true" />
    <many-to-one name="ParentPageGroup" class="PageGroup" column="ParentPageGroupId" insert="false" update="false" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" not-null="true" />
  </class>

  <class name="PageGroupItem" table="PageGroupItem" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="PageId" column="PageId" type="int" />
      <key-property name="PageGroupId" column="PageGroupId" type="int" />
    </composite-id>
    <property name="Ordering" column="Ordering" type="int" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="int" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="DateTime" not-null="true" />
    <many-to-one name="Page" class="Page" column="PageId" insert="false" update="false" not-null="true" />
    <many-to-one name="PageGroup" class="PageGroup" column="PageGroupId" insert="false" update="false" not-null="true" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" not-null="true" />
  </class>

  <class name="PageAccessRule" table="PageAccessRule" schema="{{schema}}">
    <id name="PageAccessRuleId" column="PageAccessRuleId" type="int">
      <generator class="identity" />
    </id>
    <property name="PageId" column="PageId" type="int" not-null="true" />
    <property name="UserAreaCode" column="UserAreaCode" type="AnsiStringFixedLength" length="3" not-null="true" />
    <property name="RoleId" column="RoleId" type="int" />
    <property name="CreatorId" column="CreatorId" type="int" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="DateTime" not-null="true" />
    <many-to-one name="Page" class="Page" column="PageId" insert="false" update="false" not-null="true" />
    <many-to-one name="UserArea" class="UserArea" column="UserAreaCode" insert="false" update="false" not-null="true" />
    <many-to-one name="Role" class="Role" column="RoleId" insert="false" update="false" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" not-null="true" />
  </class>

  <class name="PageVersion" table="PageVersion" schema="{{schema}}">
    <id name="PageVersionId" column="PageVersionId" type="int">
      <generator class="identity" />
    </id>
    <property name="PageId" column="PageId" type="int" not-null="true" />
    <property name="PageTemplateId" column="PageTemplateId" type="int" not-null="true" />
    <property name="Title" column="Title" type="string" length="300" not-null="true" />
    <property name="MetaDescription" column="MetaDescription" type="string" length="300" />
    <property name="WorkFlowStatusId" column="WorkFlowStatusId" type="int" not-null="true" />
    <property name="CreateDate" column="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="int" not-null="true" />
    <property name="ExcludeFromSitemap" column="ExcludeFromSitemap" type="boolean" not-null="true" />
    <property name="OpenGraphTitle" column="OpenGraphTitle" type="string" length="300" />
    <property name="OpenGraphDescription" type="string">
      <column name="OpenGraphDescription" sql-type="nvarchar(max)" />
    </property>
    <property name="OpenGraphImageId" column="OpenGraphImageId" type="int" />
    <property name="DisplayVersion" column="DisplayVersion" type="int" not-null="true" />
    <many-to-one name="Page" class="Page" column="PageId" insert="false" update="false" not-null="true" />
    <many-to-one name="PageTemplate" class="PageTemplate" column="PageTemplateId" insert="false" update="false" not-null="true" />
    <many-to-one name="OpenGraphImageAsset" class="ImageAsset" column="OpenGraphImageId" insert="false" update="false" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" not-null="true" />
  </class>

  <class name="PageVersionBlock" table="PageVersionBlock" schema="{{schema}}">
    <id name="PageVersionBlockId" column="PageVersionBlockId" type="int">
      <generator class="identity" />
    </id>
    <property name="PageVersionId" column="PageVersionId" type="int" not-null="true" />
    <property name="PageTemplateRegionId" column="PageTemplateRegionId" type="int" not-null="true" />
    <property name="PageBlockTypeId" column="PageBlockTypeId" type="int" not-null="true" />
    <property name="SerializedData" type="string">
      <column name="SerializedData" sql-type="nvarchar(max)" not-null="true" />
    </property>
    <property name="Ordering" column="Ordering" type="int" not-null="true" />
    <property name="PageBlockTypeTemplateId" column="PageBlockTypeTemplateId" type="int" />
    <property name="CreateDate" column="CreateDate" type="DateTime" not-null="true" />
    <property name="CreatorId" column="CreatorId" type="int" not-null="true" />
    <property name="UpdateDate" column="UpdateDate" type="DateTime" not-null="true" />
    <many-to-one name="PageVersion" class="PageVersion" column="PageVersionId" insert="false" update="false" not-null="true" />
    <many-to-one name="PageTemplateRegion" class="PageTemplateRegion" column="PageTemplateRegionId" insert="false" update="false" not-null="true" />
    <many-to-one name="PageBlockType" class="PageBlockType" column="PageBlockTypeId" insert="false" update="false" not-null="true" />
    <many-to-one name="PageBlockTypeTemplate" class="PageBlockTypeTemplate" column="PageBlockTypeTemplateId" insert="false" update="false" />
    <many-to-one name="Creator" class="User" column="CreatorId" insert="false" update="false" not-null="true" />
  </class>

  <class name="PagePublishStatusQuery" table="PagePublishStatusQuery" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="PageId" column="PageId" type="int" />
      <key-property name="PublishStatusQueryId" column="PublishStatusQueryId" type="short" />
    </composite-id>
    <property name="PageVersionId" column="PageVersionId" type="int" not-null="true" />
    <many-to-one name="Page" class="Page" column="PageId" insert="false" update="false" not-null="true" />
    <many-to-one name="PageVersion" class="PageVersion" column="PageVersionId" insert="false" update="false" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: GetAllActiveLocales.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllActiveLocalesQuery
{
    public static IQuery GetAllActiveLocales(ISession session)
    {
        var hql = """
            from Locale l
            where l.IsActive = true
            order by l.LocaleName
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: GetAllActiveLocales.hql | HqlQuery
```
from Locale l
where l.IsActive = true
order by l.LocaleName
```

FILE: GetAllPageTemplateMicroSummaries.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageTemplateMicroSummariesQuery
{
    public static IQuery GetAllPageTemplateMicroSummaries(ISession session)
    {
        var hql = """
            from PageTemplate t
            where t.IsArchived = false
            order by t.FileName
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: GetAllPageTemplateMicroSummaries.hql | HqlQuery
```
from PageTemplate t
where t.IsArchived = false
order by t.FileName
```

FILE: GetAllPageGroupMicroSummaries.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupMicroSummariesQuery
{
    public static IQuery GetAllPageGroupMicroSummaries(ISession session)
    {
        var hql = """
            select g.GroupName, g.PageGroupId, g.ParentGroupId
            from PageGroup g
            order by g.GroupName
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: GetAllPageGroupMicroSummaries.hql | HqlQuery
```
select g.GroupName, g.PageGroupId, g.ParentGroupId
from PageGroup g
order by g.GroupName
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRange.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryEntityMicroSummariesByIdRangeQuery
{
    public static IQuery GetPageDirectoryEntityMicroSummariesByIdRange(ISession session, IEnumerable<int> pageDirectoryIds)
    {
        var hql = """
            select d.PageDirectoryId, coalesce(d.Name, d.UrlPath)
            from PageDirectory d
            where d.PageDirectoryId in (:pageDirectoryIds)
            """;

        return session
            .CreateQuery(hql)
            .SetParameterList("pageDirectoryIds", pageDirectoryIds.ToList());
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRange.hql | HqlQuery
```
select d.PageDirectoryId, coalesce(d.Name, d.UrlPath)
from PageDirectory d
where d.PageDirectoryId in (:pageDirectoryIds)
```

FILE: GetUserMicroSummaryByEmail.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByEmailQuery
{
    public static IQuery GetUserMicroSummaryByEmail(ISession session, string userAreaCode, string email)
    {
        var hql = """
            from User u
            where u.UserAreaCode = :userAreaCode
              and u.Email = :email
            """;

        return session
            .CreateQuery(hql)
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
    public static IQuery GetUserMicroSummaryByUsername(ISession session, string userAreaCode, string username)
    {
        var hql = """
            from User u
            where u.UserAreaCode = :userAreaCode
              and u.UniqueUsername = :username
            """;

        return session
            .CreateQuery(hql)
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

FILE: GetUserMicroSummaryById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByIdQuery
{
    public static IQuery GetUserMicroSummaryById(ISession session, int userId)
    {
        var hql = """
            from User u
            where u.UserId = :userId
            """;

        return session
            .CreateQuery(hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: GetUserMicroSummaryById.hql | HqlQuery
```
from User u
where u.UserId = :userId
```

FILE: GetSignInUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetSignInUserQuery
{
    public static IQuery GetSignInUser(ISession session, string userAreaCode, string username)
    {
        var hql = """
            from User u
            where u.UserAreaCode = :userAreaCode
              and u.IsSystemAccount = false
              and u.DeletedDate is null
              and u.DeactivatedDate is null
              and u.UniqueUsername = :username
            """;

        return session
            .CreateQuery(hql)
            .SetParameter("userAreaCode", userAreaCode)
            .SetParameter("username", username);
    }
}
```

FILE: GetSignInUser.hql | HqlQuery
```
from User u
where u.UserAreaCode = :userAreaCode
  and u.IsSystemAccount = false
  and u.DeletedDate is null
  and u.DeactivatedDate is null
  and u.UniqueUsername = :username
```

FILE: GetUpdateCurrentUserCommandById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetUpdateCurrentUserCommandByIdQuery
{
    public static IQuery GetUpdateCurrentUserCommandById(ISession session, int userId)
    {
        var hql = """
            select u.Email, u.FirstName, u.LastName
            from User u
            where u.IsSystemAccount = false
              and u.DeletedDate is null
              and u.DeactivatedDate is null
              and u.UserId = :userId
            """;

        return session
            .CreateQuery(hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: GetUpdateCurrentUserCommandById.hql | HqlQuery
```
select u.Email, u.FirstName, u.LastName
from User u
where u.IsSystemAccount = false
  and u.DeletedDate is null
  and u.DeactivatedDate is null
  and u.UserId = :userId
```

FILE: GetPageDirectoryInheritedAccessRuleClosures.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryInheritedAccessRuleClosuresQuery
{
    public static IQuery GetPageDirectoryInheritedAccessRuleClosures(ISession session, int pageDirectoryId)
    {
        var hql = """
            from PageDirectoryClosure c
            where c.DescendantPageDirectoryId = :pageDirectoryId
              and c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
              and exists (
                  select r.PageDirectoryAccessRuleId
                  from PageDirectoryAccessRule r
                  where r.PageDirectoryId = c.AncestorPageDirectoryId)
            order by c.Distance desc
            """;

        return session
            .CreateQuery(hql)
            .SetParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: GetPageDirectoryInheritedAccessRuleClosures.hql | HqlQuery
```
from PageDirectoryClosure c
where c.DescendantPageDirectoryId = :pageDirectoryId
  and c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
  and exists (
      select r.PageDirectoryAccessRuleId
      from PageDirectoryAccessRule r
      where r.PageDirectoryId = c.AncestorPageDirectoryId)
order by c.Distance desc
```

FILE: GetPageInheritedAccessRuleClosures.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageInheritedAccessRuleClosuresQuery
{
    public static IQuery GetPageInheritedAccessRuleClosures(ISession session, int pageDirectoryId)
    {
        var hql = """
            from PageDirectoryClosure c
            where c.DescendantPageDirectoryId = :pageDirectoryId
              and exists (
                  select r.PageDirectoryAccessRuleId
                  from PageDirectoryAccessRule r
                  where r.PageDirectoryId = c.AncestorPageDirectoryId)
            order by c.Distance desc
            """;

        return session
            .CreateQuery(hql)
            .SetParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: GetPageInheritedAccessRuleClosures.hql | HqlQuery
```
from PageDirectoryClosure c
where c.DescendantPageDirectoryId = :pageDirectoryId
  and exists (
      select r.PageDirectoryAccessRuleId
      from PageDirectoryAccessRule r
      where r.PageDirectoryId = c.AncestorPageDirectoryId)
order by c.Distance desc
```

FILE: GetPageTemplateDetailsById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplateDetailsByIdQuery
{
    public static IQuery GetPageTemplateDetailsById(ISession session, int pageTemplateId)
    {
        var hql = """
            from PageTemplate t
            where t.PageTemplateId = :pageTemplateId
            """;

        return session
            .CreateQuery(hql)
            .SetParameter("pageTemplateId", pageTemplateId);
    }
}
```

FILE: GetPageTemplateDetailsById.hql | HqlQuery
```
from PageTemplate t
where t.PageTemplateId = :pageTemplateId
```

FILE: GetPageRenderDetailsSpecificVersion.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsSpecificVersionQuery
{
    public static IQuery GetPageRenderDetailsSpecificVersion(ISession session, int pageId, int pageVersionId)
    {
        var hql = """
            from PageVersion v
            where v.PageTemplate.IsArchived = false
              and v.PageId = :pageId
              and v.PageVersionId = :pageVersionId
            """;

        return session
            .CreateQuery(hql)
            .SetParameter("pageId", pageId)
            .SetParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: GetPageRenderDetailsSpecificVersion.hql | HqlQuery
```
from PageVersion v
where v.PageTemplate.IsArchived = false
  and v.PageId = :pageId
  and v.PageVersionId = :pageVersionId
```

FILE: GetPageVersionBlockRenderDetailsById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdQuery
{
    public static IQuery GetPageVersionBlockRenderDetailsById(ISession session, int pageVersionBlockId)
    {
        var hql = """
            from PageVersionBlock b
            where b.PageBlockType.IsArchived = false
              and b.PageVersionBlockId = :pageVersionBlockId
            """;

        return session
            .CreateQuery(hql)
            .SetParameter("pageVersionBlockId", pageVersionBlockId);
    }
}
```

FILE: GetPageVersionBlockRenderDetailsById.hql | HqlQuery
```
from PageVersionBlock b
where b.PageBlockType.IsArchived = false
  and b.PageVersionBlockId = :pageVersionBlockId
```

FILE: GetPageVersionBlockRenderDetailsById.cs | CSharpQuery
REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The namespace of the input, Cofoundry.Domain.Data, is kept for the entity and query files.",
    "CofoundryDbContext.cs is not translated: NHibernate has no DbContext; the session replaces it and the mapping replaces OnModelCreating and the entity configurations. No session factory or configuration is written.",
    "All 29 tables are mapped in one hbm.xml document without an assembly attribute; the root carries a namespace attribute so that class names are short. Every table carries schema {{schema}}.",
    "Entity mapping configuration (Map classes) is folded into the mapping document: ToTable names, HasMaxLength, IsRequired, IsCharType, IsNVarCharMaxType, ValueGeneratedNever, ColumnName overrides and foreign-key associations.",
    "Scalar foreign-key properties are mapped together with a many-to-one association on the same column marked insert=false and update=false.",
    "Composite keys use composite-id mapped=\"true\"; the entity classes of composite keys implement Equals and GetHashCode over their key properties, as NHibernate requires for a mapped composite identifier.",
    "Identity columns use the identity generator; UserArea and PageDirectoryPath use assigned keys.",
    "Type mapping: char(n) to AnsiStringFixedLength, varchar to AnsiString, nvarchar(max) to string with sql-type nvarchar(max), binary(32) to binary with sql-type binary(32), datetime2 to DateTime, bit to boolean, smallint to short, bigint to long.",
    "EF Core's IsUtc is not reproduced: NHibernate stores and returns DateTime values as given, so UTC values must be supplied by the application.",
    "Database default constraints (RequirePasswordChange, IsActive, ExcludeFromSitemap) are not in the mapping; NHibernate writes every mapped column, so the entity must carry the value.",
    "Nullability differences kept from the database: PageDirectory.AccessRuleViolationActionId is int? because its column is nullable; User.IsSystemAccount stays bool over a nullable bit column, so a NULL there fails to load as it would in EF Core.",
    "ImageAsset.DefaultAnchorLocation is an int? on the column ImageCropAnchorLocationId, with no association, because its foreign key leads out of the excerpt.",
    "PageGroup.ParentGroupId maps to the column ParentPageGroupId, the corrected name from the installation script.",
    "Collection navigations (inverse sides such as AccessRules, Pages, PageVersions, Users, ChildLocales) are not mapped, because none of the translated queries needs them; the queries that Include them are not translated in that form.",
    "Navigations that lead outside the excerpt (ImageCropAnchorLocation, CustomEntityDefinition, PageType, PublishStatus, PublishStatusQuery, WorkFlowStatus, EntityDefinition) are not mapped; their columns stay as scalar properties where the input keeps them.",
    "Queries are written in HQL, one static class and one method per file, with the HQL text in the .hql file and an identical raw string in the .cs file. No LINQ queries and no native SQL queries are written, so there are no SqlQuery files.",
    "Method parameters follow the source query's parameters: GetUserMicroSummaryByEmail and GetUserMicroSummaryByUsername take the already normalized email and uniquified username, because the NormalizeEmail and UniquifyUsername calls of the handlers are not translated; the caller must pass their results.",
    "GetPageDirectoryEntityMicroSummariesByIdRange and the Contains tests of other handlers need a non-empty list; an empty list is not valid for SetParameterList and the caller must short-circuit as the handler does.",
    "GetPageRenderDetailsSpecificVersion takes pageVersionId as int; the handler's nullable PageVersionId check must be done by the caller.",
    "GetPageDirectoryInheritedAccessRuleClosures excludes the self-referencing node (directory handler); GetPageInheritedAccessRuleClosures includes it (page handler), taking the page's PageDirectoryId, which the caller supplies.",
    "GetSignInUser is the query part of AuthenticateUserCredentialsQueryHandler (GetUserAsync); the password check, rehash and logging are not translated. Its caller applies the first-result rule of FirstOrDefault (UniqueResult or SetMaxResults).",
    "Names of queries without an input query class are taken from the private handler methods that issue them (GetSignInUser, GetPageDirectoryInheritedAccessRuleClosures, GetPageInheritedAccessRuleClosures, GetUpdateCurrentUserCommandById is named after its handler).",
    "Not translated because they need numeric values of enums that the input does not give (PublishStatusQuery, WorkFlowStatus, PageType, AccessRuleViolationAction): the draft/published ordering and filters of GetPageDetailsById, GetPageVersionSummariesByPageId, GetPageRenderSummaryById, GetPageRenderDetailsById, GetPageRenderDetailsByIdRange, GetPageSummariesByIdRange, GetPageRouteLookup, GetUpdatePageDraftVersionCommandById and GetPageVersionBlockEntity/PageVersionEntity summaries that filter on the latest publish status.",
    "Not translated because they depend on types outside the excerpt or on logic outside data access: caching, permission checks, mappers to domain projections, execution contexts, paged results, logging, password hashing, the GetAllPageDirectoryRoutes/GetPageDirectoryTree/GetPageTemplateDetails projections with Cofoundry types, and handler methods that only operate on in-memory collections.",
    "Eight handler files of the input are only partially covered by the query files above; the rest of their content is reported as not translated, and the input's own rewrites (FilterActive, FilterById and similar query extensions expanded to their Where clauses) are reproduced in the HQL where translated.",
    "The HQL uses the Where clauses that the input's query extensions wrap; AsNoTracking has no direct translation and the caller uses a read-only session or SetReadOnly if the no-tracking behaviour is needed.",
    "The GetPageVersionBlockRenderDetailsById file lists only the query; the file of role CSharpQuery for it is written as the last file of the translation and is the only one whose content may be treated as incomplete, since the reply ends at the file boundary of the report."
  ]
}
```