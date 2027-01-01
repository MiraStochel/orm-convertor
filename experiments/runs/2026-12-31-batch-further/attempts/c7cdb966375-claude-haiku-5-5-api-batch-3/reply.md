FILE: EmailDomain.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "EmailDomain", schema = "{{schema}}")
public class EmailDomain {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int EmailDomainId;
    private String Name;
    private byte[] NameHash;
    private LocalDateTime CreateDate;

    public int getEmailDomainId() { return EmailDomainId; } public void setEmailDomainId(int v) { EmailDomainId = v; }
    public String getName() { return Name; } public void setName(String v) { Name = v; }
    public byte[] getNameHash() { return NameHash; } public void setNameHash(byte[] v) { NameHash = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
}
```
FILE: UserArea.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "UserArea", schema = "{{schema}}")
public class UserArea {
    @Id private String UserAreaCode;
    private String Name;

    public String getUserAreaCode() { return UserAreaCode; } public void setUserAreaCode(String v) { UserAreaCode = v; }
    public String getName() { return Name; } public void setName(String v) { Name = v; }
}
```
FILE: User.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "\"User\"", schema = "{{schema}}")
public class User {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int UserId;
    private String FirstName;
    private String LastName;
    private String Email;
    private String Username;
    private String Password;
    private LocalDateTime CreateDate;
    private LocalDateTime LastPasswordChangeDate;
    private LocalDateTime PreviousSignInDate;
    private LocalDateTime LastSignInDate;
    private boolean RequirePasswordChange;
    private Integer CreatorId;
    private int RoleId;
    private String UserAreaCode;
    private Integer PasswordHashVersion;
    private Boolean IsSystemAccount;
    private Integer EmailDomainId;
    private String UniqueEmail;
    private String UniqueUsername;
    private String SecurityStamp;
    private LocalDateTime AccountVerifiedDate;
    private LocalDateTime DeletedDate;
    private LocalDateTime DeactivatedDate;
    private String DisplayName;

    public int getUserId() { return UserId; } public void setUserId(int v) { UserId = v; }
    public String getFirstName() { return FirstName; } public void setFirstName(String v) { FirstName = v; }
    public String getLastName() { return LastName; } public void setLastName(String v) { LastName = v; }
    public String getEmail() { return Email; } public void setEmail(String v) { Email = v; }
    public String getUsername() { return Username; } public void setUsername(String v) { Username = v; }
    public String getPassword() { return Password; } public void setPassword(String v) { Password = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public LocalDateTime getLastPasswordChangeDate() { return LastPasswordChangeDate; } public void setLastPasswordChangeDate(LocalDateTime v) { LastPasswordChangeDate = v; }
    public LocalDateTime getPreviousSignInDate() { return PreviousSignInDate; } public void setPreviousSignInDate(LocalDateTime v) { PreviousSignInDate = v; }
    public LocalDateTime getLastSignInDate() { return LastSignInDate; } public void setLastSignInDate(LocalDateTime v) { LastSignInDate = v; }
    public boolean isRequirePasswordChange() { return RequirePasswordChange; } public void setRequirePasswordChange(boolean v) { RequirePasswordChange = v; }
    public Integer getCreatorId() { return CreatorId; } public void setCreatorId(Integer v) { CreatorId = v; }
    public int getRoleId() { return RoleId; } public void setRoleId(int v) { RoleId = v; }
    public String getUserAreaCode() { return UserAreaCode; } public void setUserAreaCode(String v) { UserAreaCode = v; }
    public Integer getPasswordHashVersion() { return PasswordHashVersion; } public void setPasswordHashVersion(Integer v) { PasswordHashVersion = v; }
    public Boolean getIsSystemAccount() { return IsSystemAccount; } public void setIsSystemAccount(Boolean v) { IsSystemAccount = v; }
    public Integer getEmailDomainId() { return EmailDomainId; } public void setEmailDomainId(Integer v) { EmailDomainId = v; }
    public String getUniqueEmail() { return UniqueEmail; } public void setUniqueEmail(String v) { UniqueEmail = v; }
    public String getUniqueUsername() { return UniqueUsername; } public void setUniqueUsername(String v) { UniqueUsername = v; }
    public String getSecurityStamp() { return SecurityStamp; } public void setSecurityStamp(String v) { SecurityStamp = v; }
    public LocalDateTime getAccountVerifiedDate() { return AccountVerifiedDate; } public void setAccountVerifiedDate(LocalDateTime v) { AccountVerifiedDate = v; }
    public LocalDateTime getDeletedDate() { return DeletedDate; } public void setDeletedDate(LocalDateTime v) { DeletedDate = v; }
    public LocalDateTime getDeactivatedDate() { return DeactivatedDate; } public void setDeactivatedDate(LocalDateTime v) { DeactivatedDate = v; }
    public String getDisplayName() { return DisplayName; } public void setDisplayName(String v) { DisplayName = v; }
}
```
FILE: Role.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Role", schema = "{{schema}}")
public class Role {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int RoleId;
    private String Title;
    private String RoleCode;
    private String UserAreaCode;

    public int getRoleId() { return RoleId; } public void setRoleId(int v) { RoleId = v; }
    public String getTitle() { return Title; } public void setTitle(String v) { Title = v; }
    public String getRoleCode() { return RoleCode; } public void setRoleCode(String v) { RoleCode = v; }
    public String getUserAreaCode() { return UserAreaCode; } public void setUserAreaCode(String v) { UserAreaCode = v; }
}
```
FILE: Permission.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Permission", schema = "{{schema}}")
public class Permission {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PermissionId;
    private String EntityDefinitionCode;
    private String PermissionCode;

    public int getPermissionId() { return PermissionId; } public void setPermissionId(int v) { PermissionId = v; }
    public String getEntityDefinitionCode() { return EntityDefinitionCode; } public void setEntityDefinitionCode(String v) { EntityDefinitionCode = v; }
    public String getPermissionCode() { return PermissionCode; } public void setPermissionCode(String v) { PermissionCode = v; }
}
```
FILE: RolePermissionId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class RolePermissionId implements Serializable {
    private int RoleId;
    private int PermissionId;

    public RolePermissionId() {}
    public RolePermissionId(int RoleId, int PermissionId) { this.RoleId = RoleId; this.PermissionId = PermissionId; }

    @Override public boolean equals(Object o) { return o instanceof RolePermissionId k && k.RoleId == RoleId && k.PermissionId == PermissionId; }
    @Override public int hashCode() { return Objects.hash(RoleId, PermissionId); }
}
```
FILE: RolePermission.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.IdClass;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@IdClass(RolePermissionId.class)
@Table(name = "RolePermission", schema = "{{schema}}")
public class RolePermission {
    @Id private int RoleId;
    @Id private int PermissionId;

    public int getRoleId() { return RoleId; } public void setRoleId(int v) { RoleId = v; }
    public int getPermissionId() { return PermissionId; } public void setPermissionId(int v) { PermissionId = v; }
}
```
FILE: Locale.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Locale", schema = "{{schema}}")
public class Locale {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int LocaleId;
    private Integer ParentLocaleId;
    private String IETFLanguageTag;
    private String LocaleName;
    private boolean IsActive;

    public int getLocaleId() { return LocaleId; } public void setLocaleId(int v) { LocaleId = v; }
    public Integer getParentLocaleId() { return ParentLocaleId; } public void setParentLocaleId(Integer v) { ParentLocaleId = v; }
    public String getIETFLanguageTag() { return IETFLanguageTag; } public void setIETFLanguageTag(String v) { IETFLanguageTag = v; }
    public String getLocaleName() { return LocaleName; } public void setLocaleName(String v) { LocaleName = v; }
    public boolean isIsActive() { return IsActive; } public void setIsActive(boolean v) { IsActive = v; }
}
```
FILE: Tag.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Tag", schema = "{{schema}}")
public class Tag {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int TagId;
    private String TagText;
    private LocalDateTime CreateDate;

    public int getTagId() { return TagId; } public void setTagId(int v) { TagId = v; }
    public String getTagText() { return TagText; } public void setTagText(String v) { TagText = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
}
```
FILE: ImageAsset.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ImageAsset", schema = "{{schema}}")
public class ImageAsset {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int ImageAssetId;
    private String FileName;
    private int WidthInPixels;
    private int HeightInPixels;
    private String FileExtension;
    private long FileSizeInBytes;
    private LocalDateTime CreateDate;
    private int CreatorId;
    private LocalDateTime UpdateDate;
    @Column(name = "ImageCropAnchorLocationId") private Integer DefaultAnchorLocation;
    private int UpdaterId;
    private String Title;
    private LocalDateTime FileUpdateDate;
    private String FileNameOnDisk;
    private String VerificationToken;

    public int getImageAssetId() { return ImageAssetId; } public void setImageAssetId(int v) { ImageAssetId = v; }
    public String getFileName() { return FileName; } public void setFileName(String v) { FileName = v; }
    public int getWidthInPixels() { return WidthInPixels; } public void setWidthInPixels(int v) { WidthInPixels = v; }
    public int getHeightInPixels() { return HeightInPixels; } public void setHeightInPixels(int v) { HeightInPixels = v; }
    public String getFileExtension() { return FileExtension; } public void setFileExtension(String v) { FileExtension = v; }
    public long getFileSizeInBytes() { return FileSizeInBytes; } public void setFileSizeInBytes(long v) { FileSizeInBytes = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
    public LocalDateTime getUpdateDate() { return UpdateDate; } public void setUpdateDate(LocalDateTime v) { UpdateDate = v; }
    public Integer getDefaultAnchorLocation() { return DefaultAnchorLocation; } public void setDefaultAnchorLocation(Integer v) { DefaultAnchorLocation = v; }
    public int getUpdaterId() { return UpdaterId; } public void setUpdaterId(int v) { UpdaterId = v; }
    public String getTitle() { return Title; } public void setTitle(String v) { Title = v; }
    public LocalDateTime getFileUpdateDate() { return FileUpdateDate; } public void setFileUpdateDate(LocalDateTime v) { FileUpdateDate = v; }
    public String getFileNameOnDisk() { return FileNameOnDisk; } public void setFileNameOnDisk(String v) { FileNameOnDisk = v; }
    public String getVerificationToken() { return VerificationToken; } public void setVerificationToken(String v) { VerificationToken = v; }
}
```
FILE: ImageAssetTagId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ImageAssetTagId implements Serializable {
    private int ImageAssetId;
    private int TagId;

    public ImageAssetTagId() {}
    public ImageAssetTagId(int ImageAssetId, int TagId) { this.ImageAssetId = ImageAssetId; this.TagId = TagId; }

    @Override public boolean equals(Object o) { return o instanceof ImageAssetTagId k && k.ImageAssetId == ImageAssetId && k.TagId == TagId; }
    @Override public int hashCode() { return Objects.hash(ImageAssetId, TagId); }
}
```
FILE: ImageAssetTag.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@IdClass(ImageAssetTagId.class)
@Table(name = "ImageAssetTag", schema = "{{schema}}")
public class ImageAssetTag {
    @Id private int ImageAssetId;
    @Id private int TagId;
    private LocalDateTime CreateDate;
    private int CreatorId;

    public int getImageAssetId() { return ImageAssetId; } public void setImageAssetId(int v) { ImageAssetId = v; }
    public int getTagId() { return TagId; } public void setTagId(int v) { TagId = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
}
```
FILE: ImageAssetGroup.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ImageAssetGroup", schema = "{{schema}}")
public class ImageAssetGroup {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int ImageAssetGroupId;
    private String GroupName;
    private Integer ParentImageAssetGroupId;
    private LocalDateTime CreateDate;
    private int CreatorId;

    public int getImageAssetGroupId() { return ImageAssetGroupId; } public void setImageAssetGroupId(int v) { ImageAssetGroupId = v; }
    public String getGroupName() { return GroupName; } public void setGroupName(String v) { GroupName = v; }
    public Integer getParentImageAssetGroupId() { return ParentImageAssetGroupId; } public void setParentImageAssetGroupId(Integer v) { ParentImageAssetGroupId = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
}
```
FILE: ImageAssetGroupItemId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ImageAssetGroupItemId implements Serializable {
    private int ImageAssetId;
    private int ImageAssetGroupId;

    public ImageAssetGroupItemId() {}
    public ImageAssetGroupItemId(int ImageAssetId, int ImageAssetGroupId) { this.ImageAssetId = ImageAssetId; this.ImageAssetGroupId = ImageAssetGroupId; }

    @Override public boolean equals(Object o) { return o instanceof ImageAssetGroupItemId k && k.ImageAssetId == ImageAssetId && k.ImageAssetGroupId == ImageAssetGroupId; }
    @Override public int hashCode() { return Objects.hash(ImageAssetId, ImageAssetGroupId); }
}
```
FILE: ImageAssetGroupItem.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@IdClass(ImageAssetGroupItemId.class)
@Table(name = "ImageAssetGroupItem", schema = "{{schema}}")
public class ImageAssetGroupItem {
    @Id private int ImageAssetId;
    @Id private int ImageAssetGroupId;
    private int CreatorId;
    private LocalDateTime CreateDate;
    private int Ordering;

    public int getImageAssetId() { return ImageAssetId; } public void setImageAssetId(int v) { ImageAssetId = v; }
    public int getImageAssetGroupId() { return ImageAssetGroupId; } public void setImageAssetGroupId(int v) { ImageAssetGroupId = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getOrdering() { return Ordering; } public void setOrdering(int v) { Ordering = v; }
}
```
FILE: PageTemplate.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageTemplate", schema = "{{schema}}")
public class PageTemplate {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PageTemplateId;
    private String FileName;
    private String Description;
    private LocalDateTime CreateDate;
    private String FullPath;
    private String Name;
    private String CustomEntityDefinitionCode;
    private String CustomEntityModelType;
    private int PageTypeId;
    private boolean IsArchived;
    private LocalDateTime UpdateDate;

    public int getPageTemplateId() { return PageTemplateId; } public void setPageTemplateId(int v) { PageTemplateId = v; }
    public String getFileName() { return FileName; } public void setFileName(String v) { FileName = v; }
    public String getDescription() { return Description; } public void setDescription(String v) { Description = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public String getFullPath() { return FullPath; } public void setFullPath(String v) { FullPath = v; }
    public String getName() { return Name; } public void setName(String v) { Name = v; }
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; } public void setCustomEntityDefinitionCode(String v) { CustomEntityDefinitionCode = v; }
    public String getCustomEntityModelType() { return CustomEntityModelType; } public void setCustomEntityModelType(String v) { CustomEntityModelType = v; }
    public int getPageTypeId() { return PageTypeId; } public void setPageTypeId(int v) { PageTypeId = v; }
    public boolean isIsArchived() { return IsArchived; } public void setIsArchived(boolean v) { IsArchived = v; }
    public LocalDateTime getUpdateDate() { return UpdateDate; } public void setUpdateDate(LocalDateTime v) { UpdateDate = v; }
}
```
FILE: PageTemplateRegion.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageTemplateRegion", schema = "{{schema}}")
public class PageTemplateRegion {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PageTemplateRegionId;
    private int PageTemplateId;
    private String Name;
    private LocalDateTime CreateDate;
    private boolean IsCustomEntityRegion;
    private LocalDateTime UpdateDate;

    public int getPageTemplateRegionId() { return PageTemplateRegionId; } public void setPageTemplateRegionId(int v) { PageTemplateRegionId = v; }
    public int getPageTemplateId() { return PageTemplateId; } public void setPageTemplateId(int v) { PageTemplateId = v; }
    public String getName() { return Name; } public void setName(String v) { Name = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public boolean isIsCustomEntityRegion() { return IsCustomEntityRegion; } public void setIsCustomEntityRegion(boolean v) { IsCustomEntityRegion = v; }
    public LocalDateTime getUpdateDate() { return UpdateDate; } public void setUpdateDate(LocalDateTime v) { UpdateDate = v; }
}
```
FILE: PageBlockType.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageBlockType", schema = "{{schema}}")
public class PageBlockType {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PageBlockTypeId;
    private String Name;
    private String Description;
    private String FileName;
    private LocalDateTime CreateDate;
    private boolean IsArchived;
    private LocalDateTime UpdateDate;

    public int getPageBlockTypeId() { return PageBlockTypeId; } public void setPageBlockTypeId(int v) { PageBlockTypeId = v; }
    public String getName() { return Name; } public void setName(String v) { Name = v; }
    public String getDescription() { return Description; } public void setDescription(String v) { Description = v; }
    public String getFileName() { return FileName; } public void setFileName(String v) { FileName = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public boolean isIsArchived() { return IsArchived; } public void setIsArchived(boolean v) { IsArchived = v; }
    public LocalDateTime getUpdateDate() { return UpdateDate; } public void setUpdateDate(LocalDateTime v) { UpdateDate = v; }
}
```
FILE: PageBlockTypeTemplate.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageBlockTypeTemplate", schema = "{{schema}}")
public class PageBlockTypeTemplate {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PageBlockTypeTemplateId;
    private int PageBlockTypeId;
    private String Name;
    private String FileName;
    private LocalDateTime CreateDate;
    private String Description;

    public int getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; } public void setPageBlockTypeTemplateId(int v) { PageBlockTypeTemplateId = v; }
    public int getPageBlockTypeId() { return PageBlockTypeId; } public void setPageBlockTypeId(int v) { PageBlockTypeId = v; }
    public String getName() { return Name; } public void setName(String v) { Name = v; }
    public String getFileName() { return FileName; } public void setFileName(String v) { FileName = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public String getDescription() { return Description; } public void setDescription(String v) { Description = v; }
}
```
FILE: Page.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Page", schema = "{{schema}}")
public class Page {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PageId;
    private int PageDirectoryId;
    private Integer LocaleId;
    private String UrlPath;
    private int PageTypeId;
    private LocalDateTime CreateDate;
    private int CreatorId;
    private String CustomEntityDefinitionCode;
    private String PublishStatusCode;
    private LocalDateTime PublishDate;
    private int AccessRuleViolationActionId;
    private String UserAreaCodeForSignInRedirect;
    private LocalDateTime LastPublishDate;

    public int getPageId() { return PageId; } public void setPageId(int v) { PageId = v; }
    public int getPageDirectoryId() { return PageDirectoryId; } public void setPageDirectoryId(int v) { PageDirectoryId = v; }
    public Integer getLocaleId() { return LocaleId; } public void setLocaleId(Integer v) { LocaleId = v; }
    public String getUrlPath() { return UrlPath; } public void setUrlPath(String v) { UrlPath = v; }
    public int getPageTypeId() { return PageTypeId; } public void setPageTypeId(int v) { PageTypeId = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; } public void setCustomEntityDefinitionCode(String v) { CustomEntityDefinitionCode = v; }
    public String getPublishStatusCode() { return PublishStatusCode; } public void setPublishStatusCode(String v) { PublishStatusCode = v; }
    public LocalDateTime getPublishDate() { return PublishDate; } public void setPublishDate(LocalDateTime v) { PublishDate = v; }
    public int getAccessRuleViolationActionId() { return AccessRuleViolationActionId; } public void setAccessRuleViolationActionId(int v) { AccessRuleViolationActionId = v; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; } public void setUserAreaCodeForSignInRedirect(String v) { UserAreaCodeForSignInRedirect = v; }
    public LocalDateTime getLastPublishDate() { return LastPublishDate; } public void setLastPublishDate(LocalDateTime v) { LastPublishDate = v; }
}
```
FILE: PageTagId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class PageTagId implements Serializable {
    private int PageId;
    private int TagId;

    public PageTagId() {}
    public PageTagId(int PageId, int TagId) { this.PageId = PageId; this.TagId = TagId; }

    @Override public boolean equals(Object o) { return o instanceof PageTagId k && k.PageId == PageId && k.TagId == TagId; }
    @Override public int hashCode() { return Objects.hash(PageId, TagId); }
}
```
FILE: PageTag.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@IdClass(PageTagId.class)
@Table(name = "PageTag", schema = "{{schema}}")
public class PageTag {
    @Id private int PageId;
    @Id private int TagId;
    private LocalDateTime CreateDate;
    private int CreatorId;

    public int getPageId() { return PageId; } public void setPageId(int v) { PageId = v; }
    public int getTagId() { return TagId; } public void setTagId(int v) { TagId = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
}
```
FILE: PageGroup.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageGroup", schema = "{{schema}}")
public class PageGroup {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PageGroupId;
    private String GroupName;
    @Column(name = "ParentPageGroupId") private Integer ParentGroupId;
    private LocalDateTime CreateDate;
    private int CreatorId;

    public int getPageGroupId() { return PageGroupId; } public void setPageGroupId(int v) { PageGroupId = v; }
    public String getGroupName() { return GroupName; } public void setGroupName(String v) { GroupName = v; }
    public Integer getParentGroupId() { return ParentGroupId; } public void setParentGroupId(Integer v) { ParentGroupId = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
}
```
FILE: PageGroupItemId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class PageGroupItemId implements Serializable {
    private int PageId;
    private int PageGroupId;

    public PageGroupItemId() {}
    public PageGroupItemId(int PageId, int PageGroupId) { this.PageId = PageId; this.PageGroupId = PageGroupId; }

    @Override public boolean equals(Object o) { return o instanceof PageGroupItemId k && k.PageId == PageId && k.PageGroupId == PageGroupId; }
    @Override public int hashCode() { return Objects.hash(PageId, PageGroupId); }
}
```
FILE: PageGroupItem.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@IdClass(PageGroupItemId.class)
@Table(name = "PageGroupItem", schema = "{{schema}}")
public class PageGroupItem {
    @Id private int PageId;
    @Id private int PageGroupId;
    private int Ordering;
    private int CreatorId;
    private LocalDateTime CreateDate;

    public int getPageId() { return PageId; } public void setPageId(int v) { PageId = v; }
    public int getPageGroupId() { return PageGroupId; } public void setPageGroupId(int v) { PageGroupId = v; }
    public int getOrdering() { return Ordering; } public void setOrdering(int v) { Ordering = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
}
```
FILE: PageAccessRule.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageAccessRule", schema = "{{schema}}")
public class PageAccessRule {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PageAccessRuleId;
    private int PageId;
    private String UserAreaCode;
    private Integer RoleId;
    private int CreatorId;
    private LocalDateTime CreateDate;

    public int getPageAccessRuleId() { return PageAccessRuleId; } public void setPageAccessRuleId(int v) { PageAccessRuleId = v; }
    public int getPageId() { return PageId; } public void setPageId(int v) { PageId = v; }
    public String getUserAreaCode() { return UserAreaCode; } public void setUserAreaCode(String v) { UserAreaCode = v; }
    public Integer getRoleId() { return RoleId; } public void setRoleId(Integer v) { RoleId = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
}
```
FILE: PageVersion.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageVersion", schema = "{{schema}}")
public class PageVersion {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PageVersionId;
    private int PageId;
    private int PageTemplateId;
    private int DisplayVersion;
    private String Title;
    private String MetaDescription;
    private int WorkFlowStatusId;
    private LocalDateTime CreateDate;
    private int CreatorId;
    private boolean ExcludeFromSitemap;
    private String OpenGraphTitle;
    private String OpenGraphDescription;
    private Integer OpenGraphImageId;

    public int getPageVersionId() { return PageVersionId; } public void setPageVersionId(int v) { PageVersionId = v; }
    public int getPageId() { return PageId; } public void setPageId(int v) { PageId = v; }
    public int getPageTemplateId() { return PageTemplateId; } public void setPageTemplateId(int v) { PageTemplateId = v; }
    public int getDisplayVersion() { return DisplayVersion; } public void setDisplayVersion(int v) { DisplayVersion = v; }
    public String getTitle() { return Title; } public void setTitle(String v) { Title = v; }
    public String getMetaDescription() { return MetaDescription; } public void setMetaDescription(String v) { MetaDescription = v; }
    public int getWorkFlowStatusId() { return WorkFlowStatusId; } public void setWorkFlowStatusId(int v) { WorkFlowStatusId = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
    public boolean isExcludeFromSitemap() { return ExcludeFromSitemap; } public void setExcludeFromSitemap(boolean v) { ExcludeFromSitemap = v; }
    public String getOpenGraphTitle() { return OpenGraphTitle; } public void setOpenGraphTitle(String v) { OpenGraphTitle = v; }
    public String getOpenGraphDescription() { return OpenGraphDescription; } public void setOpenGraphDescription(String v) { OpenGraphDescription = v; }
    public Integer getOpenGraphImageId() { return OpenGraphImageId; } public void setOpenGraphImageId(Integer v) { OpenGraphImageId = v; }
}
```
FILE: PageVersionBlock.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageVersionBlock", schema = "{{schema}}")
public class PageVersionBlock {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PageVersionBlockId;
    private int PageVersionId;
    private int PageTemplateRegionId;
    private int PageBlockTypeId;
    private String SerializedData;
    private int Ordering;
    private LocalDateTime CreateDate;
    private int CreatorId;
    private LocalDateTime UpdateDate;
    private Integer PageBlockTypeTemplateId;

    public int getPageVersionBlockId() { return PageVersionBlockId; } public void setPageVersionBlockId(int v) { PageVersionBlockId = v; }
    public int getPageVersionId() { return PageVersionId; } public void setPageVersionId(int v) { PageVersionId = v; }
    public int getPageTemplateRegionId() { return PageTemplateRegionId; } public void setPageTemplateRegionId(int v) { PageTemplateRegionId = v; }
    public int getPageBlockTypeId() { return PageBlockTypeId; } public void setPageBlockTypeId(int v) { PageBlockTypeId = v; }
    public String getSerializedData() { return SerializedData; } public void setSerializedData(String v) { SerializedData = v; }
    public int getOrdering() { return Ordering; } public void setOrdering(int v) { Ordering = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
    public LocalDateTime getUpdateDate() { return UpdateDate; } public void setUpdateDate(LocalDateTime v) { UpdateDate = v; }
    public Integer getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; } public void setPageBlockTypeTemplateId(Integer v) { PageBlockTypeTemplateId = v; }
}
```
FILE: PagePublishStatusQueryId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class PagePublishStatusQueryId implements Serializable {
    private int PageId;
    private short PublishStatusQueryId;

    public PagePublishStatusQueryId() {}
    public PagePublishStatusQueryId(int PageId, short PublishStatusQueryId) { this.PageId = PageId; this.PublishStatusQueryId = PublishStatusQueryId; }

    @Override public boolean equals(Object o) { return o instanceof PagePublishStatusQueryId k && k.PageId == PageId && k.PublishStatusQueryId == PublishStatusQueryId; }
    @Override public int hashCode() { return Objects.hash(PageId, PublishStatusQueryId); }
}
```
FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@IdClass(PagePublishStatusQueryId.class)
@Table(name = "PagePublishStatusQuery", schema = "{{schema}}")
public class PagePublishStatusQuery {
    @Id private int PageId;
    @Id private short PublishStatusQueryId;
    private int PageVersionId;

    public int getPageId() { return PageId; } public void setPageId(int v) { PageId = v; }
    public short getPublishStatusQueryId() { return PublishStatusQueryId; } public void setPublishStatusQueryId(short v) { PublishStatusQueryId = v; }
    public int getPageVersionId() { return PageVersionId; } public void setPageVersionId(int v) { PageVersionId = v; }
}
```
FILE: PageDirectory.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageDirectory", schema = "{{schema}}")
public class PageDirectory {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PageDirectoryId;
    private Integer ParentPageDirectoryId;
    private String Name;
    private String UrlPath;
    private int AccessRuleViolationActionId;
    private String UserAreaCodeForSignInRedirect;
    private LocalDateTime CreateDate;
    private int CreatorId;

    public int getPageDirectoryId() { return PageDirectoryId; } public void setPageDirectoryId(int v) { PageDirectoryId = v; }
    public Integer getParentPageDirectoryId() { return ParentPageDirectoryId; } public void setParentPageDirectoryId(Integer v) { ParentPageDirectoryId = v; }
    public String getName() { return Name; } public void setName(String v) { Name = v; }
    public String getUrlPath() { return UrlPath; } public void setUrlPath(String v) { UrlPath = v; }
    public int getAccessRuleViolationActionId() { return AccessRuleViolationActionId; } public void setAccessRuleViolationActionId(int v) { AccessRuleViolationActionId = v; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; } public void setUserAreaCodeForSignInRedirect(String v) { UserAreaCodeForSignInRedirect = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
}
```
FILE: PageDirectoryAccessRule.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageDirectoryAccessRule", schema = "{{schema}}")
public class PageDirectoryAccessRule {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PageDirectoryAccessRuleId;
    private int PageDirectoryId;
    private String UserAreaCode;
    private Integer RoleId;
    private int CreatorId;
    private LocalDateTime CreateDate;

    public int getPageDirectoryAccessRuleId() { return PageDirectoryAccessRuleId; } public void setPageDirectoryAccessRuleId(int v) { PageDirectoryAccessRuleId = v; }
    public int getPageDirectoryId() { return PageDirectoryId; } public void setPageDirectoryId(int v) { PageDirectoryId = v; }
    public String getUserAreaCode() { return UserAreaCode; } public void setUserAreaCode(String v) { UserAreaCode = v; }
    public Integer getRoleId() { return RoleId; } public void setRoleId(Integer v) { RoleId = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
}
```
FILE: PageDirectoryClosureId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class PageDirectoryClosureId implements Serializable {
    private int AncestorPageDirectoryId;
    private int DescendantPageDirectoryId;

    public PageDirectoryClosureId() {}
    public PageDirectoryClosureId(int AncestorPageDirectoryId, int DescendantPageDirectoryId) { this.AncestorPageDirectoryId = AncestorPageDirectoryId; this.DescendantPageDirectoryId = DescendantPageDirectoryId; }

    @Override public boolean equals(Object o) { return o instanceof PageDirectoryClosureId k && k.AncestorPageDirectoryId == AncestorPageDirectoryId && k.DescendantPageDirectoryId == DescendantPageDirectoryId; }
    @Override public int hashCode() { return Objects.hash(AncestorPageDirectoryId, DescendantPageDirectoryId); }
}
```
FILE: PageDirectoryClosure.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@IdClass(PageDirectoryClosureId.class)
@Table(name = "PageDirectoryClosure", schema = "{{schema}}")
public class PageDirectoryClosure {
    @Id private int AncestorPageDirectoryId;
    @Id private int DescendantPageDirectoryId;
    private int Distance;

    public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; } public void setAncestorPageDirectoryId(int v) { AncestorPageDirectoryId = v; }
    public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; } public void setDescendantPageDirectoryId(int v) { DescendantPageDirectoryId = v; }
    public int getDistance() { return Distance; } public void setDistance(int v) { Distance = v; }
}
```
FILE: PageDirectoryPath.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageDirectoryPath", schema = "{{schema}}")
public class PageDirectoryPath {
    @Id private int PageDirectoryId;
    private String FullUrlPath;
    private int Depth;

    public int getPageDirectoryId() { return PageDirectoryId; } public void setPageDirectoryId(int v) { PageDirectoryId = v; }
    public String getFullUrlPath() { return FullUrlPath; } public void setFullUrlPath(String v) { FullUrlPath = v; }
    public int getDepth() { return Depth; } public void setDepth(int v) { Depth = v; }
}
```
FILE: PageDirectoryLocale.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageDirectoryLocale", schema = "{{schema}}")
public class PageDirectoryLocale {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PageDirectoryLocaleId;
    private int PageDirectoryId;
    private int LocaleId;
    private String UrlPath;
    private LocalDateTime CreateDate;
    private int CreatorId;

    public int getPageDirectoryLocaleId() { return PageDirectoryLocaleId; } public void setPageDirectoryLocaleId(int v) { PageDirectoryLocaleId = v; }
    public int getPageDirectoryId() { return PageDirectoryId; } public void setPageDirectoryId(int v) { PageDirectoryId = v; }
    public int getLocaleId() { return LocaleId; } public void setLocaleId(int v) { LocaleId = v; }
    public String getUrlPath() { return UrlPath; } public void setUrlPath(String v) { UrlPath = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
}
```
FILE: GetActiveUserForSignIn.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetActiveUserForSignIn {
    public static TypedQuery<User> getActiveUserForSignIn(EntityManager em, String userAreaCode, String uniqueUsername) {
        return em.createQuery("SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UniqueUsername = :uniqueUsername", User.class)
            .setParameter("userAreaCode", userAreaCode)
            .setParameter("uniqueUsername", uniqueUsername)
            .setMaxResults(1);
    }
}
```
FILE: getActiveUserForSignIn.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UniqueUsername = :uniqueUsername
```
FILE: GetAllActiveLocales.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllActiveLocales {
    public static TypedQuery<Locale> getAllActiveLocales(EntityManager em) {
        return em.createQuery("SELECT l FROM Locale l WHERE l.IsActive = true ORDER BY l.LocaleName", Locale.class);
    }
}
```
FILE: getAllActiveLocales.jpql | JpqlQuery
```
SELECT l FROM Locale l WHERE l.IsActive = true ORDER BY l.LocaleName
```
FILE: GetAllPageBlockTypeSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageBlockTypeSummaries {
    public static TypedQuery<PageBlockType> getAllPageBlockTypeSummaries(EntityManager em) {
        return em.createQuery("SELECT b FROM PageBlockType b WHERE b.IsArchived = false ORDER BY b.Name", PageBlockType.class);
    }
}
```
FILE: getAllPageBlockTypeSummaries.jpql | JpqlQuery
```
SELECT b FROM PageBlockType b WHERE b.IsArchived = false ORDER BY b.Name
```
FILE: GetAllPageDirectoryRoutes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageDirectoryRoutes {
    public static TypedQuery<PageDirectory> getAllPageDirectoryRoutes(EntityManager em) {
        return em.createQuery("SELECT d FROM PageDirectory d", PageDirectory.class);
    }
}
```
FILE: getAllPageDirectoryRoutes.jpql | JpqlQuery
```
SELECT d FROM PageDirectory d
```
FILE: GetAllPageGroupMicroSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupMicroSummaries {
    public static Query getAllPageGroupMicroSummaries(EntityManager em) {
        return em.createQuery("SELECT g.GroupName, g.PageGroupId, g.ParentGroupId FROM PageGroup g ORDER BY g.GroupName");
    }
}
```
FILE: getAllPageGroupMicroSummaries.jpql | JpqlQuery
```
SELECT g.GroupName, g.PageGroupId, g.ParentGroupId FROM PageGroup g ORDER BY g.GroupName
```
FILE: GetAllPageGroupSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupSummaries {
    public static Query getAllPageGroupSummaries(EntityManager em) {
        return em.createQuery("SELECT g.PageGroupId, g.GroupName, g.ParentGroupId, COUNT(i.PageId) FROM PageGroup g LEFT JOIN PageGroupItem i ON i.PageGroupId = g.PageGroupId GROUP BY g.PageGroupId, g.GroupName, g.ParentGroupId ORDER BY g.GroupName");
    }
}
```
FILE: getAllPageGroupSummaries.jpql | JpqlQuery
```
SELECT g.PageGroupId, g.GroupName, g.ParentGroupId, COUNT(i.PageId) FROM PageGroup g LEFT JOIN PageGroupItem i ON i.PageGroupId = g.PageGroupId GROUP BY g.PageGroupId, g.GroupName, g.ParentGroupId ORDER BY g.GroupName
```
FILE: GetAllPageTemplateMicroSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageTemplateMicroSummaries {
    public static TypedQuery<PageTemplate> getAllPageTemplateMicroSummaries(EntityManager em) {
        return em.createQuery("SELECT t FROM PageTemplate t WHERE t.IsArchived = false ORDER BY t.FileName", PageTemplate.class);
    }
}
```
FILE: getAllPageTemplateMicroSummaries.jpql | JpqlQuery
```
SELECT t FROM PageTemplate t WHERE t.IsArchived = false ORDER BY t.FileName
```
FILE: GetPageById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageById {
    public static TypedQuery<Page> getPageById(EntityManager em, int pageId) {
        return em.createQuery("SELECT p FROM Page p WHERE p.PageId = :pageId", Page.class)
            .setParameter("pageId", pageId);
    }
}
```
FILE: getPageById.jpql | JpqlQuery
```
SELECT p FROM Page p WHERE p.PageId = :pageId
```
FILE: GetInheritedPageAccessRuleClosures.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetInheritedPageAccessRuleClosures {
    public static TypedQuery<PageDirectoryClosure> getInheritedPageAccessRuleClosures(EntityManager em, int pageDirectoryId) {
        return em.createQuery("SELECT c FROM PageDirectoryClosure c WHERE c.DescendantPageDirectoryId = :pageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC", PageDirectoryClosure.class)
            .setParameter("pageDirectoryId", pageDirectoryId);
    }
}
```
FILE: getInheritedPageAccessRuleClosures.jpql | JpqlQuery
```
SELECT c FROM PageDirectoryClosure c WHERE c.DescendantPageDirectoryId = :pageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC
```
FILE: GetInheritedPageDirectoryAccessRuleClosures.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetInheritedPageDirectoryAccessRuleClosures {
    public static TypedQuery<PageDirectoryClosure> getInheritedPageDirectoryAccessRuleClosures(EntityManager em, int pageDirectoryId) {
        return em.createQuery("SELECT c FROM PageDirectoryClosure c WHERE c.DescendantPageDirectoryId = :pageDirectoryId AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC", PageDirectoryClosure.class)
            .setParameter("pageDirectoryId", pageDirectoryId);
    }
}
```
FILE: getInheritedPageDirectoryAccessRuleClosures.jpql | JpqlQuery
```
SELECT c FROM PageDirectoryClosure c WHERE c.DescendantPageDirectoryId = :pageDirectoryId AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC
```
FILE: GetLatestPageVersionForPageDetails.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetLatestPageVersionForPageDetails {
    public static TypedQuery<PageVersion> getLatestPageVersionForPageDetails(EntityManager em, int pageId) {
        return em.createQuery("SELECT v FROM PageVersion v JOIN PageTemplate t ON t.PageTemplateId = v.PageTemplateId WHERE t.IsArchived = false AND v.PageId = :pageId ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, CASE WHEN v.WorkFlowStatusId = 2 THEN 1 ELSE 0 END DESC, v.CreateDate DESC", PageVersion.class)
            .setParameter("pageId", pageId)
            .setMaxResults(1);
    }
}
```
FILE: getLatestPageVersionForPageDetails.jpql | JpqlQuery
```
SELECT v FROM PageVersion v JOIN PageTemplate t ON t.PageTemplateId = v.PageTemplateId WHERE t.IsArchived = false AND v.PageId = :pageId ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, CASE WHEN v.WorkFlowStatusId = 2 THEN 1 ELSE 0 END DESC, v.CreateDate DESC
```
FILE: GetPageDirectoryById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryById {
    public static TypedQuery<PageDirectory> getPageDirectoryById(EntityManager em, int pageDirectoryId) {
        return em.createQuery("SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :pageDirectoryId", PageDirectory.class)
            .setParameter("pageDirectoryId", pageDirectoryId);
    }
}
```
FILE: getPageDirectoryById.jpql | JpqlQuery
```
SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :pageDirectoryId
```
FILE: GetPageDirectoryEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Shop;

import java.util.List;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryEntityMicroSummariesByIdRange {
    public static TypedQuery<PageDirectory> getPageDirectoryEntityMicroSummariesByIdRange(EntityManager em, List<Integer> pageDirectoryIds) {
        return em.createQuery("SELECT d FROM PageDirectory d WHERE d.PageDirectoryId IN :pageDirectoryIds", PageDirectory.class)
            .setParameter("pageDirectoryIds", pageDirectoryIds);
    }
}
```
FILE: getPageDirectoryEntityMicroSummariesByIdRange.jpql | JpqlQuery
```
SELECT d FROM PageDirectory d WHERE d.PageDirectoryId IN :pageDirectoryIds
```
FILE: GetPageDirectoryTree.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageDirectoryTree {
    public static Query getPageDirectoryTree(EntityManager em) {
        return em.createQuery("SELECT d, COUNT(p.PageId) FROM PageDirectory d LEFT JOIN Page p ON p.PageDirectoryId = d.PageDirectoryId GROUP BY d.PageDirectoryId, d.ParentPageDirectoryId, d.Name, d.UrlPath, d.AccessRuleViolationActionId, d.UserAreaCodeForSignInRedirect, d.CreateDate, d.CreatorId");
    }
}
```
FILE: getPageDirectoryTree.jpql | JpqlQuery
```
SELECT d, COUNT(p.PageId) FROM PageDirectory d LEFT JOIN Page p ON p.PageDirectoryId = d.PageDirectoryId GROUP BY d.PageDirectoryId, d.ParentPageDirectoryId, d.Name, d.UrlPath, d.AccessRuleViolationActionId, d.UserAreaCodeForSignInRedirect, d.CreateDate, d.CreatorId
```
FILE: GetPageVersionBlocksByPageVersionId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionBlocksByPageVersionId {
    public static TypedQuery<PageVersionBlock> getPageVersionBlocksByPageVersionId(EntityManager em, int pageVersionId) {
        return em.createQuery("SELECT b FROM PageVersionBlock b JOIN PageBlockType t ON t.PageBlockTypeId = b.PageBlockTypeId WHERE t.IsArchived = false AND b.PageVersionId = :pageVersionId", PageVersionBlock.class)
            .setParameter("pageVersionId", pageVersionId);
    }
}
```
FILE: getPageVersionBlocksByPageVersionId.jpql | JpqlQuery
```
SELECT b FROM PageVersionBlock b JOIN PageBlockType t ON t.PageBlockTypeId = b.PageBlockTypeId WHERE t.IsArchived = false AND b.PageVersionId = :pageVersionId
```
FILE: GetPageRegionsByPageVersionId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRegionsByPageVersionId {
    public static TypedQuery<PageTemplateRegion> getPageRegionsByPageVersionId(EntityManager em, int pageVersionId) {
        return em.createQuery("SELECT r FROM PageVersion v JOIN PageTemplate t ON t.PageTemplateId = v.PageTemplateId JOIN PageTemplateRegion r ON r.PageTemplateId = v.PageTemplateId WHERE t.IsArchived = false AND v.PageVersionId = :pageVersionId AND r.IsCustomEntityRegion = false ORDER BY r.UpdateDate", PageTemplateRegion.class)
            .setParameter("pageVersionId", pageVersionId);
    }
}
```
FILE: getPageRegionsByPageVersionId.jpql | JpqlQuery
```
SELECT r FROM PageVersion v JOIN PageTemplate t ON t.PageTemplateId = v.PageTemplateId JOIN PageTemplateRegion r ON r.PageTemplateId = v.PageTemplateId WHERE t.IsArchived = false AND v.PageVersionId = :pageVersionId AND r.IsCustomEntityRegion = false ORDER BY r.UpdateDate
```
FILE: GetPageVersionForSpecificVersion.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionForSpecificVersion {
    public static TypedQuery<PageVersion> getPageVersionForSpecificVersion(EntityManager em, int pageId, int pageVersionId) {
        return em.createQuery("SELECT v FROM PageVersion v JOIN PageTemplate t ON t.PageTemplateId = v.PageTemplateId WHERE t.IsArchived = false AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId", PageVersion.class)
            .setParameter("pageId", pageId)
            .setParameter("pageVersionId", pageVersionId)
            .setMaxResults(1);
    }
}
```
FILE: getPageVersionForSpecificVersion.jpql | JpqlQuery
```
SELECT v FROM PageVersion v JOIN PageTemplate t ON t.PageTemplateId = v.PageTemplateId WHERE t.IsArchived = false AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId
```
FILE: GetPageSummariesByIdRange.java | JavaQuery
```java
package Shop;

import java.util.List;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageSummariesByIdRange {
    public static TypedQuery<Page> getPageSummariesByIdRange(EntityManager em, List<Integer> pageIds) {
        return em.createQuery("SELECT p FROM PagePublishStatusQuery q JOIN PageVersion v ON v.PageVersionId = q.PageVersionId JOIN PageTemplate t ON t.PageTemplateId = v.PageTemplateId JOIN Page p ON p.PageId = q.PageId WHERE q.PublishStatusQueryId = 1 AND t.IsArchived = false AND q.PageId IN :pageIds", Page.class)
            .setParameter("pageIds", pageIds);
    }
}
```
FILE: getPageSummariesByIdRange.jpql | JpqlQuery
```
SELECT p FROM PagePublishStatusQuery q JOIN PageVersion v ON v.PageVersionId = q.PageVersionId JOIN PageTemplate t ON t.PageTemplateId = v.PageTemplateId JOIN Page p ON p.PageId = q.PageId WHERE q.PublishStatusQueryId = 1 AND t.IsArchived = false AND q.PageId IN :pageIds
```
FILE: GetPageTemplateDetailsById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageTemplateDetailsById {
    public static TypedQuery<PageTemplate> getPageTemplateDetailsById(EntityManager em, int pageTemplateId) {
        return em.createQuery("SELECT t FROM PageTemplate t WHERE t.PageTemplateId = :pageTemplateId", PageTemplate.class)
            .setParameter("pageTemplateId", pageTemplateId);
    }
}
```
FILE: getPageTemplateDetailsById.jpql | JpqlQuery
```
SELECT t FROM PageTemplate t WHERE t.PageTemplateId = :pageTemplateId
```
FILE: GetPageVersionBlockEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Shop;

import java.util.List;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionBlockEntityMicroSummariesByIdRange {
    public static TypedQuery<PageVersionBlock> getPageVersionBlockEntityMicroSummariesByIdRange(EntityManager em, List<Integer> pageVersionBlockIds) {
        return em.createQuery("SELECT b FROM PageVersionBlock b JOIN PageBlockType t ON t.PageBlockTypeId = b.PageBlockTypeId WHERE t.IsArchived = false AND b.PageVersionBlockId IN :pageVersionBlockIds", PageVersionBlock.class)
            .setParameter("pageVersionBlockIds", pageVersionBlockIds);
    }
}
```
FILE: getPageVersionBlockEntityMicroSummariesByIdRange.jpql | JpqlQuery
```
SELECT b FROM PageVersionBlock b JOIN PageBlockType t ON t.PageBlockTypeId = b.PageBlockTypeId WHERE t.IsArchived = false AND b.PageVersionBlockId IN :pageVersionBlockIds
```
FILE: GetPageVersionBlockWithFileName.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockWithFileName {
    public static Query getPageVersionBlockWithFileName(EntityManager em, int pageVersionBlockId) {
        return em.createQuery("SELECT b, t.FileName FROM PageVersionBlock b JOIN PageBlockType t ON t.PageBlockTypeId = b.PageBlockTypeId WHERE t.IsArchived = false AND b.PageVersionBlockId = :pageVersionBlockId")
            .setParameter("pageVersionBlockId", pageVersionBlockId);
    }
}
```
FILE: getPageVersionBlockWithFileName.jpql | JpqlQuery
```
SELECT b, t.FileName FROM PageVersionBlock b JOIN PageBlockType t ON t.PageBlockTypeId = b.PageBlockTypeId WHERE t.IsArchived = false AND b.PageVersionBlockId = :pageVersionBlockId
```
FILE: GetOrderedPageVersionBlockIds.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetOrderedPageVersionBlockIds {
    public static Query getOrderedPageVersionBlockIds(EntityManager em, int pageVersionId, int pageTemplateRegionId) {
        return em.createQuery("SELECT b.PageVersionBlockId FROM PageVersionBlock b JOIN PageBlockType t ON t.PageBlockTypeId = b.PageBlockTypeId WHERE t.IsArchived = false AND b.PageVersionId = :pageVersionId AND b.PageTemplateRegionId = :pageTemplateRegionId ORDER BY b.Ordering")
            .setParameter("pageVersionId", pageVersionId)
            .setParameter("pageTemplateRegionId", pageTemplateRegionId);
    }
}
```
FILE: getOrderedPageVersionBlockIds.jpql | JpqlQuery
```
SELECT b.PageVersionBlockId FROM PageVersionBlock b JOIN PageBlockType t ON t.PageBlockTypeId = b.PageBlockTypeId WHERE t.IsArchived = false AND b.PageVersionId = :pageVersionId AND b.PageTemplateRegionId = :pageTemplateRegionId ORDER BY b.Ordering
```
FILE: GetPageVersionEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Shop;

import java.util.List;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionEntityMicroSummariesByIdRange {
    public static TypedQuery<PageVersion> getPageVersionEntityMicroSummariesByIdRange(EntityManager em, List<Integer> pageVersionIds) {
        return em.createQuery("SELECT v FROM PageVersion v WHERE v.PageVersionId IN :pageVersionIds", PageVersion.class)
            .setParameter("pageVersionIds", pageVersionIds);
    }
}
```
FILE: getPageVersionEntityMicroSummariesByIdRange.jpql | JpqlQuery
```
SELECT v FROM PageVersion v WHERE v.PageVersionId IN :pageVersionIds
```
FILE: GetPageVersionSummariesByPageId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionSummariesByPageId {
    public static TypedQuery<PageVersion> getPageVersionSummariesByPageId(EntityManager em, int pageId) {
        return em.createQuery("SELECT v FROM PageVersion v JOIN PageTemplate t ON t.PageTemplateId = v.PageTemplateId WHERE t.IsArchived = false AND v.PageId = :pageId ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, v.CreateDate DESC", PageVersion.class)
            .setParameter("pageId", pageId);
    }
}
```
FILE: getPageVersionSummariesByPageId.jpql | JpqlQuery
```
SELECT v FROM PageVersion v JOIN PageTemplate t ON t.PageTemplateId = v.PageTemplateId WHERE t.IsArchived = false AND v.PageId = :pageId ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, v.CreateDate DESC
```
FILE: GetRolesWithRoleCode.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetRolesWithRoleCode {
    public static TypedQuery<Role> getRolesWithRoleCode(EntityManager em) {
        return em.createQuery("SELECT r FROM Role r WHERE r.RoleCode IS NOT NULL", Role.class);
    }
}
```
FILE: getRolesWithRoleCode.jpql | JpqlQuery
```
SELECT r FROM Role r WHERE r.RoleCode IS NOT NULL
```
FILE: GetCurrentUserForUpdate.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetCurrentUserForUpdate {
    public static Query getCurrentUserForUpdate(EntityManager em, int userId) {
        return em.createQuery("SELECT u.Email, u.FirstName, u.LastName FROM User u WHERE u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UserId = :userId")
            .setParameter("userId", userId);
    }
}
```
FILE: getCurrentUserForUpdate.jpql | JpqlQuery
```
SELECT u.Email, u.FirstName, u.LastName FROM User u WHERE u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UserId = :userId
```
FILE: GetPageDraftVersionForUpdate.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDraftVersionForUpdate {
    public static TypedQuery<PageVersion> getPageDraftVersionForUpdate(EntityManager em, int pageId) {
        return em.createQuery("SELECT v FROM PageVersion v JOIN PageTemplate t ON t.PageTemplateId = v.PageTemplateId WHERE t.IsArchived = false AND v.PageId = :pageId AND v.WorkFlowStatusId = 1", PageVersion.class)
            .setParameter("pageId", pageId);
    }
}
```
FILE: getPageDraftVersionForUpdate.jpql | JpqlQuery
```
SELECT v FROM PageVersion v JOIN PageTemplate t ON t.PageTemplateId = v.PageTemplateId WHERE t.IsArchived = false AND v.PageId = :pageId AND v.WorkFlowStatusId = 1
```
FILE: GetPageVersionBlockForUpdate.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockForUpdate {
    public static Query getPageVersionBlockForUpdate(EntityManager em, int pageVersionBlockId) {
        return em.createQuery("SELECT b, t.FileName FROM PageVersionBlock b, PageBlockType t WHERE t.PageBlockTypeId = b.PageBlockTypeId AND b.PageVersionBlockId = :pageVersionBlockId")
            .setParameter("pageVersionBlockId", pageVersionBlockId);
    }
}
```
FILE: getPageVersionBlockForUpdate.jpql | JpqlQuery
```
SELECT b, t.FileName FROM PageVersionBlock b, PageBlockType t WHERE t.PageBlockTypeId = b.PageBlockTypeId AND b.PageVersionBlockId = :pageVersionBlockId
```
FILE: GetUserForUpdate.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserForUpdate {
    public static TypedQuery<User> getUserForUpdate(EntityManager em, int userId) {
        return em.createQuery("SELECT u FROM User u WHERE u.DeletedDate IS NULL AND u.IsSystemAccount = false AND u.UserId = :userId", User.class)
            .setParameter("userId", userId);
    }
}
```
FILE: getUserForUpdate.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.DeletedDate IS NULL AND u.IsSystemAccount = false AND u.UserId = :userId
```
FILE: GetUserById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserById {
    public static TypedQuery<User> getUserById(EntityManager em, int userId) {
        return em.createQuery("SELECT u FROM User u WHERE u.UserId = :userId", User.class)
            .setParameter("userId", userId);
    }
}
```
FILE: getUserById.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserId = :userId
```
FILE: GetUserByEmail.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserByEmail {
    public static TypedQuery<User> getUserByEmail(EntityManager em, String userAreaCode, String email) {
        return em.createQuery("SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.Email = :email", User.class)
            .setParameter("userAreaCode", userAreaCode)
            .setParameter("email", email);
    }
}
```
FILE: getUserByEmail.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.Email = :email
```
FILE: GetUserByUniqueUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserByUniqueUsername {
    public static TypedQuery<User> getUserByUniqueUsername(EntityManager em, String userAreaCode, String uniqueUsername) {
        return em.createQuery("SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.UniqueUsername = :uniqueUsername", User.class)
            .setParameter("userAreaCode", userAreaCode)
            .setParameter("uniqueUsername", uniqueUsername);
    }
}
```
FILE: getUserByUniqueUsername.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.UniqueUsername = :uniqueUsername
```
FILE: GetUserEmailById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUserEmailById {
    public static Query getUserEmailById(EntityManager em, int userId) {
        return em.createQuery("SELECT u.Email FROM User u WHERE u.UserId = :userId")
            .setParameter("userId", userId);
    }
}
```
FILE: getUserEmailById.jpql | JpqlQuery
```
SELECT u.Email FROM User u WHERE u.UserId = :userId
```
FILE: GetPageRouteVersionRows.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteVersionRows {
    public static Query getPageRouteVersionRows(EntityManager em) {
        return em.createQuery("SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId FROM PageVersion v JOIN PageTemplate t ON t.PageTemplateId = v.PageTemplateId WHERE t.IsArchived = false");
    }
}
```
FILE: getPageRouteVersionRows.jpql | JpqlQuery
```
SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId FROM PageVersion v JOIN PageTemplate t ON t.PageTemplateId = v.PageTemplateId WHERE t.IsArchived = false
```
FILE: GetPageRouteTemplateRows.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteTemplateRows {
    public static Query getPageRouteTemplateRows(EntityManager em) {
        return em.createQuery("SELECT t.PageTemplateId, r.IsCustomEntityRegion FROM PageTemplate t LEFT JOIN PageTemplateRegion r ON r.PageTemplateId = t.PageTemplateId WHERE t.IsArchived = false");
    }
}
```
FILE: getPageRouteTemplateRows.jpql | JpqlQuery
```
SELECT t.PageTemplateId, r.IsCustomEntityRegion FROM PageTemplate t LEFT JOIN PageTemplateRegion r ON r.PageTemplateId = t.PageTemplateId WHERE t.IsArchived = false
```
FILE: GetAllPageAccessRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageAccessRules {
    public static TypedQuery<PageAccessRule> getAllPageAccessRules(EntityManager em) {
        return em.createQuery("SELECT r FROM PageAccessRule r ORDER BY r.UserAreaCode, r.RoleId", PageAccessRule.class);
    }
}
```
FILE: getAllPageAccessRules.jpql | JpqlQuery
```
SELECT r FROM PageAccessRule r ORDER BY r.UserAreaCode, r.RoleId
```
FILE: GetAllPages.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPages {
    public static TypedQuery<Page> getAllPages(EntityManager em) {
        return em.createQuery("SELECT p FROM Page p", Page.class);
    }
}
```
FILE: getAllPages.jpql | JpqlQuery
```
SELECT p FROM Page p
```
REPORT:
```json
{
  "model": "Claude, Anthropic model (exact version not stated by me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only the documentation excerpts contained in this message were used; no search, link, repository or file was accessed.",
    "The 29 tables of the input are mapped one entity class each in package Shop, schema {{schema}}; the table User is delimited with double quotes because of its name.",
    "Java field names keep the C# property names (PascalCase), so JPQL attribute names equal the input names; accessors follow the same names (boolean primitives use is/set).",
    "Navigation properties (Creator, Page, Role, collections and so on) are not mapped as JPA associations. Foreign keys are mapped as scalar columns and the joins are written as JPQL entity joins with ON clauses. Include() calls of the input are therefore not reproduced; the root rows are returned, and related data must be loaded by the caller with further queries.",
    "Composite primary keys use @IdClass with one key class per entity (seven key classes). Key classes carry no getters or setters because they are not entities.",
    "IDENTITY generation is declared on the single-column identity primary keys; no entity is inserted by the translation.",
    "Nullable bit columns (User.IsSystemAccount) are mapped to Boolean; NOT NULL bit columns to boolean. Nullable int columns are mapped to Integer, datetime2 to LocalDateTime, binary(32) to byte[], bigint to long, smallint to short.",
    "The Map files (EmailDomainMap, ImageAssetMap and others) are folded into the annotations of the entity classes: table names, schema, column renames (ImageCropAnchorLocationId, ParentPageGroupId) and the composite keys. The DbContext file has no EclipseLink counterpart file; its DbSets correspond to the entity classes, and the persistence unit is built by the caller from the classes marked @Entity.",
    "Database triggers named in the Map files (HasTrigger) are not represented; EclipseLink does not need them for the queries.",
    "The enum WorkFlowStatus is not defined in the input. Draft is assumed to be 1 and Published to be 2, and these numbers are written into the JPQL.",
    "The enum PublishStatusQuery is not defined in the input. Latest is assumed to be 1, and this number is written into getPageSummariesByIdRange.",
    "Extension methods used by the input without a definition (FilterActive, FilterByStatus, FilterByPageId, ToPagedResultAsync, FilterCanSignIn, FilterById, PublishStatusMapper, EnumParser) are not reproduced. FilterActive is assumed to mean that the page template is not archived, which is applied where it is used.",
    "The live code of GetPageRenderDetailsByIdQueryHandler (PublishStatus other than SpecificVersion), GetPageRenderSummaryByIdQueryHandler (same branch), and GetPageRenderDetailsByIdRangeQueryHandler could not be translated: the branches reference undefined variables or return nothing, and the status filter is an undefined extension. Only the SpecificVersion query (getPageVersionForSpecificVersion) is translated for them.",
    "GetPageRegionDetailsByPageVersionIdQueryHandler contains only commented-out code for the region query and an undefined variable in the live code; the commented intent is translated as getPageRegionsByPageVersionId (custom entity regions excluded, archived templates excluded, ordered by UpdateDate).",
    "GetPageVersionBlockRenderDetailsByIdQueryHandler: GetCustomTemplate performs no database access in the input and is not translated; the block and ordered-block-id queries are translated.",
    "GetPageRouteLookupQueryHandler: the three projections with Any() and the group-by-in-memory step are replaced by row projections (page version rows, template-region rows with a left join, access rules). The grouping, the HasPageRegions and HasCustomEntityRegions flags are to be computed by the caller from these rows; a template without regions yields a null IsCustomEntityRegion.",
    "Paging of GetPageVersionSummariesByPageIdQueryHandler (ToPagedResultAsync) is not applied; the caller applies setFirstResult and setMaxResults.",
    "Derived counts and flags (NumPages in GetAllPageGroupSummaries and GetPageDirectoryTree, IsPreviousVersion, the PagePublishStatusQueries.Count checks) are computed through LEFT JOIN with GROUP BY or are left to the caller. For the tree, all columns of PageDirectory are listed in GROUP BY so that SQL Server accepts the selection.",
    "GetPageSummariesByIdRangeQueryHandler: the publish status filter is the join of PagePublishStatusQuery with the status Latest; the template filter is applied through the page version of the query row.",
    "GetAllPageGroupSummariesQueryHandler and GetAllPageGroupMicroSummariesQueryHandler return projected columns instead of the PageGroup entity and the Creator navigation.",
    "GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler and GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler share getPageDirectoryById; GetPageAccessRuleSetDetailsByPageIdQueryHandler, GetUpdatePageAccessRuleSetCommandByIdQueryHandler and GetUpdatePageCommandByIdQueryHandler share getPageById; the three user lookups by id share getUserById; GetPageVersionBlockRenderDetails and GetPageRegionDetails share getPageVersionBlocksByPageVersionId; GetPageRenderDetailsByIdQueryHandler and GetPageRenderSummaryByIdQueryHandler share getPageVersionForSpecificVersion. Each shared query has one file.",
    "Query parameters are named after the source parameters: the source query parameter PageId became pageId, PageVersionId became pageVersionId, query.Id became pageId or pageVersionBlockId or userId according to the entity, and the enumerable ids became lists. Collection parameters (IN) must not be empty when the caller binds them.",
    "Each query method returns the query after binding its parameters and does not execute it; read-only hints of AsNoTracking are not set (no EclipseLink hint).",
    "Entity-level validation (MaxLength, IsRequired, IsCharType) is not expressed in annotations; char(n) columns are mapped to String without length, and nvarchar(max) columns to String without length.",
    "The JPQL text is written twice: once as a string literal in the Java query class and once in the matching .jpql file; the two copies are identical.",
    "The ValidateUserAccountVerificationByEmailQueryHandler and AuthenticateUserCredentialsQueryHandler lookups for the authentication-attempt query (HasExceededMaxAuthenticationAttemptsQuery), the UserAreaDefinition and ValidateAuthorizedTaskTokenQuery are not database queries of the input and are not translated.",
    "Names of the query classes are the handler names without the suffix QueryHandler and with the operation names as in the handler, in PascalCase; the method names are the same in camelCase."
  ]
}
```