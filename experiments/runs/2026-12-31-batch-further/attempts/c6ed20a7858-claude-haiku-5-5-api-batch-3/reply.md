FILE: User.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "\"User\"", schema = "{{schema}}")
public class User {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "UserId")
    private Integer UserId;
    public Integer getUserId() { return UserId; }
    public void setUserId(Integer value) { UserId = value; }

    @Column(name = "FirstName")
    private String FirstName;
    public String getFirstName() { return FirstName; }
    public void setFirstName(String value) { FirstName = value; }

    @Column(name = "LastName")
    private String LastName;
    public String getLastName() { return LastName; }
    public void setLastName(String value) { LastName = value; }

    @Column(name = "Email")
    private String Email;
    public String getEmail() { return Email; }
    public void setEmail(String value) { Email = value; }

    @Column(name = "Username", nullable = false)
    private String Username;
    public String getUsername() { return Username; }
    public void setUsername(String value) { Username = value; }

    @Column(name = "Password")
    private String Password;
    public String getPassword() { return Password; }
    public void setPassword(String value) { Password = value; }

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    @Column(name = "LastPasswordChangeDate", nullable = false)
    private LocalDateTime LastPasswordChangeDate;
    public LocalDateTime getLastPasswordChangeDate() { return LastPasswordChangeDate; }
    public void setLastPasswordChangeDate(LocalDateTime value) { LastPasswordChangeDate = value; }

    @Column(name = "PreviousSignInDate")
    private LocalDateTime PreviousSignInDate;
    public LocalDateTime getPreviousSignInDate() { return PreviousSignInDate; }
    public void setPreviousSignInDate(LocalDateTime value) { PreviousSignInDate = value; }

    @Column(name = "LastSignInDate")
    private LocalDateTime LastSignInDate;
    public LocalDateTime getLastSignInDate() { return LastSignInDate; }
    public void setLastSignInDate(LocalDateTime value) { LastSignInDate = value; }

    @Column(name = "RequirePasswordChange", nullable = false)
    private boolean RequirePasswordChange;
    public boolean isRequirePasswordChange() { return RequirePasswordChange; }
    public void setRequirePasswordChange(boolean value) { RequirePasswordChange = value; }

    @Column(name = "CreatorId")
    private Integer CreatorId;
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer value) { CreatorId = value; }

    @Column(name = "RoleId", nullable = false)
    private int RoleId;
    public int getRoleId() { return RoleId; }
    public void setRoleId(int value) { RoleId = value; }

    @Column(name = "UserAreaCode", nullable = false)
    private String UserAreaCode;
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { UserAreaCode = value; }

    @Column(name = "PasswordHashVersion")
    private Integer PasswordHashVersion;
    public Integer getPasswordHashVersion() { return PasswordHashVersion; }
    public void setPasswordHashVersion(Integer value) { PasswordHashVersion = value; }

    @Column(name = "IsSystemAccount")
    private Boolean IsSystemAccount;
    public Boolean getIsSystemAccount() { return IsSystemAccount; }
    public void setIsSystemAccount(Boolean value) { IsSystemAccount = value; }

    @Column(name = "EmailDomainId")
    private Integer EmailDomainId;
    public Integer getEmailDomainId() { return EmailDomainId; }
    public void setEmailDomainId(Integer value) { EmailDomainId = value; }

    @Column(name = "UniqueEmail")
    private String UniqueEmail;
    public String getUniqueEmail() { return UniqueEmail; }
    public void setUniqueEmail(String value) { UniqueEmail = value; }

    @Column(name = "UniqueUsername", nullable = false)
    private String UniqueUsername;
    public String getUniqueUsername() { return UniqueUsername; }
    public void setUniqueUsername(String value) { UniqueUsername = value; }

    @Column(name = "SecurityStamp", nullable = false)
    private String SecurityStamp;
    public String getSecurityStamp() { return SecurityStamp; }
    public void setSecurityStamp(String value) { SecurityStamp = value; }

    @Column(name = "AccountVerifiedDate")
    private LocalDateTime AccountVerifiedDate;
    public LocalDateTime getAccountVerifiedDate() { return AccountVerifiedDate; }
    public void setAccountVerifiedDate(LocalDateTime value) { AccountVerifiedDate = value; }

    @Column(name = "DeletedDate")
    private LocalDateTime DeletedDate;
    public LocalDateTime getDeletedDate() { return DeletedDate; }
    public void setDeletedDate(LocalDateTime value) { DeletedDate = value; }

    @Column(name = "DeactivatedDate")
    private LocalDateTime DeactivatedDate;
    public LocalDateTime getDeactivatedDate() { return DeactivatedDate; }
    public void setDeactivatedDate(LocalDateTime value) { DeactivatedDate = value; }

    @Column(name = "DisplayName")
    private String DisplayName;
    public String getDisplayName() { return DisplayName; }
    public void setDisplayName(String value) { DisplayName = value; }
}
```

FILE: UserArea.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "UserArea", schema = "{{schema}}")
public class UserArea {

    @Id
    @Column(name = "UserAreaCode")
    private String UserAreaCode;
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { UserAreaCode = value; }

    @Column(name = "Name")
    private String Name;
    public String getName() { return Name; }
    public void setName(String value) { Name = value; }
}
```

FILE: Role.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Role", schema = "{{schema}}")
public class Role {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "RoleId")
    private Integer RoleId;
    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer value) { RoleId = value; }

    @Column(name = "Title", nullable = false)
    private String Title;
    public String getTitle() { return Title; }
    public void setTitle(String value) { Title = value; }

    @Column(name = "RoleCode")
    private String RoleCode;
    public String getRoleCode() { return RoleCode; }
    public void setRoleCode(String value) { RoleCode = value; }

    @Column(name = "UserAreaCode", nullable = false)
    private String UserAreaCode;
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { UserAreaCode = value; }
}
```

FILE: Permission.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Permission", schema = "{{schema}}")
public class Permission {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PermissionId")
    private Integer PermissionId;
    public Integer getPermissionId() { return PermissionId; }
    public void setPermissionId(Integer value) { PermissionId = value; }

    @Column(name = "EntityDefinitionCode")
    private String EntityDefinitionCode;
    public String getEntityDefinitionCode() { return EntityDefinitionCode; }
    public void setEntityDefinitionCode(String value) { EntityDefinitionCode = value; }

    @Column(name = "PermissionCode", nullable = false)
    private String PermissionCode;
    public String getPermissionCode() { return PermissionCode; }
    public void setPermissionCode(String value) { PermissionCode = value; }
}
```

FILE: RolePermission.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "RolePermission", schema = "{{schema}}")
@IdClass(RolePermission.RolePermissionKey.class)
public class RolePermission {

    @Id
    @Column(name = "RoleId")
    private Integer RoleId;
    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer value) { RoleId = value; }

    @Id
    @Column(name = "PermissionId")
    private Integer PermissionId;
    public Integer getPermissionId() { return PermissionId; }
    public void setPermissionId(Integer value) { PermissionId = value; }

    public static class RolePermissionKey implements Serializable {
        private Integer RoleId;
        private Integer PermissionId;
        public RolePermissionKey() { }
        @Override public boolean equals(Object obj) { return obj instanceof RolePermissionKey other && Objects.equals(RoleId, other.RoleId) && Objects.equals(PermissionId, other.PermissionId); }
        @Override public int hashCode() { return Objects.hash(RoleId, PermissionId); }
    }
}
```

FILE: EmailDomain.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "EmailDomain", schema = "{{schema}}")
public class EmailDomain {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "EmailDomainId")
    private Integer EmailDomainId;
    public Integer getEmailDomainId() { return EmailDomainId; }
    public void setEmailDomainId(Integer value) { EmailDomainId = value; }

    @Column(name = "Name", nullable = false)
    private String Name;
    public String getName() { return Name; }
    public void setName(String value) { Name = value; }

    @Column(name = "NameHash", nullable = false)
    private byte[] NameHash;
    public byte[] getNameHash() { return NameHash; }
    public void setNameHash(byte[] value) { NameHash = value; }

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
}
```

FILE: Locale.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Locale", schema = "{{schema}}")
public class Locale {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "LocaleId")
    private Integer LocaleId;
    public Integer getLocaleId() { return LocaleId; }
    public void setLocaleId(Integer value) { LocaleId = value; }

    @Column(name = "ParentLocaleId")
    private Integer ParentLocaleId;
    public Integer getParentLocaleId() { return ParentLocaleId; }
    public void setParentLocaleId(Integer value) { ParentLocaleId = value; }

    @Column(name = "IETFLanguageTag", nullable = false)
    private String IETFLanguageTag;
    public String getIETFLanguageTag() { return IETFLanguageTag; }
    public void setIETFLanguageTag(String value) { IETFLanguageTag = value; }

    @Column(name = "LocaleName", nullable = false)
    private String LocaleName;
    public String getLocaleName() { return LocaleName; }
    public void setLocaleName(String value) { LocaleName = value; }

    @Column(name = "IsActive", nullable = false)
    private boolean IsActive;
    public boolean isIsActive() { return IsActive; }
    public void setIsActive(boolean value) { IsActive = value; }
}
```

FILE: Tag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "Tag", schema = "{{schema}}")
public class Tag {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "TagId")
    private Integer TagId;
    public Integer getTagId() { return TagId; }
    public void setTagId(Integer value) { TagId = value; }

    @Column(name = "TagText", nullable = false)
    private String TagText;
    public String getTagText() { return TagText; }
    public void setTagText(String value) { TagText = value; }

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
}
```

FILE: ImageAsset.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "ImageAsset", schema = "{{schema}}")
public class ImageAsset {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ImageAssetId")
    private Integer ImageAssetId;
    public Integer getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(Integer value) { ImageAssetId = value; }

    @Column(name = "FileName", nullable = false)
    private String FileName;
    public String getFileName() { return FileName; }
    public void setFileName(String value) { FileName = value; }

    @Column(name = "WidthInPixels", nullable = false)
    private int WidthInPixels;
    public int getWidthInPixels() { return WidthInPixels; }
    public void setWidthInPixels(int value) { WidthInPixels = value; }

    @Column(name = "HeightInPixels", nullable = false)
    private int HeightInPixels;
    public int getHeightInPixels() { return HeightInPixels; }
    public void setHeightInPixels(int value) { HeightInPixels = value; }

    @Column(name = "FileExtension", nullable = false)
    private String FileExtension;
    public String getFileExtension() { return FileExtension; }
    public void setFileExtension(String value) { FileExtension = value; }

    @Column(name = "FileSizeInBytes", nullable = false)
    private long FileSizeInBytes;
    public long getFileSizeInBytes() { return FileSizeInBytes; }
    public void setFileSizeInBytes(long value) { FileSizeInBytes = value; }

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { UpdateDate = value; }

    @Column(name = "ImageCropAnchorLocationId")
    private Integer DefaultAnchorLocation;
    public Integer getDefaultAnchorLocation() { return DefaultAnchorLocation; }
    public void setDefaultAnchorLocation(Integer value) { DefaultAnchorLocation = value; }

    @Column(name = "UpdaterId", nullable = false)
    private int UpdaterId;
    public int getUpdaterId() { return UpdaterId; }
    public void setUpdaterId(int value) { UpdaterId = value; }

    @Column(name = "Title", nullable = false)
    private String Title;
    public String getTitle() { return Title; }
    public void setTitle(String value) { Title = value; }

    @Column(name = "FileUpdateDate", nullable = false)
    private LocalDateTime FileUpdateDate;
    public LocalDateTime getFileUpdateDate() { return FileUpdateDate; }
    public void setFileUpdateDate(LocalDateTime value) { FileUpdateDate = value; }

    @Column(name = "FileNameOnDisk", nullable = false)
    private String FileNameOnDisk;
    public String getFileNameOnDisk() { return FileNameOnDisk; }
    public void setFileNameOnDisk(String value) { FileNameOnDisk = value; }

    @Column(name = "VerificationToken", nullable = false)
    private String VerificationToken;
    public String getVerificationToken() { return VerificationToken; }
    public void setVerificationToken(String value) { VerificationToken = value; }
}
```

FILE: ImageAssetTag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name = "ImageAssetTag", schema = "{{schema}}")
@IdClass(ImageAssetTag.ImageAssetTagKey.class)
public class ImageAssetTag {

    @Id
    @Column(name = "ImageAssetId")
    private Integer ImageAssetId;
    public Integer getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(Integer value) { ImageAssetId = value; }

    @Id
    @Column(name = "TagId")
    private Integer TagId;
    public Integer getTagId() { return TagId; }
    public void setTagId(Integer value) { TagId = value; }

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    public static class ImageAssetTagKey implements Serializable {
        private Integer ImageAssetId;
        private Integer TagId;
        public ImageAssetTagKey() { }
        @Override public boolean equals(Object obj) { return obj instanceof ImageAssetTagKey other && Objects.equals(ImageAssetId, other.ImageAssetId) && Objects.equals(TagId, other.TagId); }
        @Override public int hashCode() { return Objects.hash(ImageAssetId, TagId); }
    }
}
```

FILE: ImageAssetGroup.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "ImageAssetGroup", schema = "{{schema}}")
public class ImageAssetGroup {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ImageAssetGroupId")
    private Integer ImageAssetGroupId;
    public Integer getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(Integer value) { ImageAssetGroupId = value; }

    @Column(name = "GroupName", nullable = false)
    private String GroupName;
    public String getGroupName() { return GroupName; }
    public void setGroupName(String value) { GroupName = value; }

    @Column(name = "ParentImageAssetGroupId")
    private Integer ParentImageAssetGroupId;
    public Integer getParentImageAssetGroupId() { return ParentImageAssetGroupId; }
    public void setParentImageAssetGroupId(Integer value) { ParentImageAssetGroupId = value; }

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }
}
```

FILE: ImageAssetGroupItem.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name = "ImageAssetGroupItem", schema = "{{schema}}")
@IdClass(ImageAssetGroupItem.ImageAssetGroupItemKey.class)
public class ImageAssetGroupItem {

    @Id
    @Column(name = "ImageAssetId")
    private Integer ImageAssetId;
    public Integer getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(Integer value) { ImageAssetId = value; }

    @Id
    @Column(name = "ImageAssetGroupId")
    private Integer ImageAssetGroupId;
    public Integer getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(Integer value) { ImageAssetGroupId = value; }

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    @Column(name = "Ordering", nullable = false)
    private int Ordering;
    public int getOrdering() { return Ordering; }
    public void setOrdering(int value) { Ordering = value; }

    public static class ImageAssetGroupItemKey implements Serializable {
        private Integer ImageAssetId;
        private Integer ImageAssetGroupId;
        public ImageAssetGroupItemKey() { }
        @Override public boolean equals(Object obj) { return obj instanceof ImageAssetGroupItemKey other && Objects.equals(ImageAssetId, other.ImageAssetId) && Objects.equals(ImageAssetGroupId, other.ImageAssetGroupId); }
        @Override public int hashCode() { return Objects.hash(ImageAssetId, ImageAssetGroupId); }
    }
}
```

FILE: PageDirectory.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageDirectory", schema = "{{schema}}")
public class PageDirectory {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryId")
    private Integer PageDirectoryId;
    public Integer getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(Integer value) { PageDirectoryId = value; }

    @Column(name = "ParentPageDirectoryId")
    private Integer ParentPageDirectoryId;
    public Integer getParentPageDirectoryId() { return ParentPageDirectoryId; }
    public void setParentPageDirectoryId(Integer value) { ParentPageDirectoryId = value; }

    @Column(name = "Name")
    private String Name;
    public String getName() { return Name; }
    public void setName(String value) { Name = value; }

    @Column(name = "UrlPath", nullable = false)
    private String UrlPath;
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String value) { UrlPath = value; }

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    @Column(name = "AccessRuleViolationActionId")
    private Integer AccessRuleViolationActionId;
    public Integer getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(Integer value) { AccessRuleViolationActionId = value; }

    @Column(name = "UserAreaCodeForSignInRedirect")
    private String UserAreaCodeForSignInRedirect;
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String value) { UserAreaCodeForSignInRedirect = value; }
}
```

FILE: PageDirectoryClosure.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "PageDirectoryClosure", schema = "{{schema}}")
@IdClass(PageDirectoryClosure.PageDirectoryClosureKey.class)
public class PageDirectoryClosure {

    @Id
    @Column(name = "AncestorPageDirectoryId")
    private Integer AncestorPageDirectoryId;
    public Integer getAncestorPageDirectoryId() { return AncestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(Integer value) { AncestorPageDirectoryId = value; }

    @Id
    @Column(name = "DescendantPageDirectoryId")
    private Integer DescendantPageDirectoryId;
    public Integer getDescendantPageDirectoryId() { return DescendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(Integer value) { DescendantPageDirectoryId = value; }

    @Column(name = "Distance", nullable = false)
    private int Distance;
    public int getDistance() { return Distance; }
    public void setDistance(int value) { Distance = value; }

    public static class PageDirectoryClosureKey implements Serializable {
        private Integer AncestorPageDirectoryId;
        private Integer DescendantPageDirectoryId;
        public PageDirectoryClosureKey() { }
        @Override public boolean equals(Object obj) { return obj instanceof PageDirectoryClosureKey other && Objects.equals(AncestorPageDirectoryId, other.AncestorPageDirectoryId) && Objects.equals(DescendantPageDirectoryId, other.DescendantPageDirectoryId); }
        @Override public int hashCode() { return Objects.hash(AncestorPageDirectoryId, DescendantPageDirectoryId); }
    }
}
```

FILE: PageDirectoryPath.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageDirectoryPath", schema = "{{schema}}")
public class PageDirectoryPath {

    @Id
    @Column(name = "PageDirectoryId")
    private Integer PageDirectoryId;
    public Integer getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(Integer value) { PageDirectoryId = value; }

    @Column(name = "FullUrlPath", nullable = false)
    private String FullUrlPath;
    public String getFullUrlPath() { return FullUrlPath; }
    public void setFullUrlPath(String value) { FullUrlPath = value; }

    @Column(name = "Depth", nullable = false)
    private int Depth;
    public int getDepth() { return Depth; }
    public void setDepth(int value) { Depth = value; }
}
```

FILE: PageDirectoryLocale.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageDirectoryLocale", schema = "{{schema}}")
public class PageDirectoryLocale {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryLocaleId")
    private Integer PageDirectoryLocaleId;
    public Integer getPageDirectoryLocaleId() { return PageDirectoryLocaleId; }
    public void setPageDirectoryLocaleId(Integer value) { PageDirectoryLocaleId = value; }

    @Column(name = "PageDirectoryId", nullable = false)
    private int PageDirectoryId;
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int value) { PageDirectoryId = value; }

    @Column(name = "LocaleId", nullable = false)
    private int LocaleId;
    public int getLocaleId() { return LocaleId; }
    public void setLocaleId(int value) { LocaleId = value; }

    @Column(name = "UrlPath", nullable = false)
    private String UrlPath;
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String value) { UrlPath = value; }

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }
}
```

FILE: PageDirectoryAccessRule.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageDirectoryAccessRule", schema = "{{schema}}")
public class PageDirectoryAccessRule {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryAccessRuleId")
    private Integer PageDirectoryAccessRuleId;
    public Integer getPageDirectoryAccessRuleId() { return PageDirectoryAccessRuleId; }
    public void setPageDirectoryAccessRuleId(Integer value) { PageDirectoryAccessRuleId = value; }

    @Column(name = "PageDirectoryId", nullable = false)
    private int PageDirectoryId;
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int value) { PageDirectoryId = value; }

    @Column(name = "UserAreaCode", nullable = false)
    private String UserAreaCode;
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { UserAreaCode = value; }

    @Column(name = "RoleId")
    private Integer RoleId;
    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer value) { RoleId = value; }

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
}
```

FILE: PageTemplate.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageTemplate", schema = "{{schema}}")
public class PageTemplate {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageTemplateId")
    private Integer PageTemplateId;
    public Integer getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(Integer value) { PageTemplateId = value; }

    @Column(name = "FileName", nullable = false)
    private String FileName;
    public String getFileName() { return FileName; }
    public void setFileName(String value) { FileName = value; }

    @Column(name = "Description")
    private String Description;
    public String getDescription() { return Description; }
    public void setDescription(String value) { Description = value; }

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    @Column(name = "FullPath", nullable = false)
    private String FullPath;
    public String getFullPath() { return FullPath; }
    public void setFullPath(String value) { FullPath = value; }

    @Column(name = "Name", nullable = false)
    private String Name;
    public String getName() { return Name; }
    public void setName(String value) { Name = value; }

    @Column(name = "CustomEntityDefinitionCode")
    private String CustomEntityDefinitionCode;
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String value) { CustomEntityDefinitionCode = value; }

    @Column(name = "CustomEntityModelType")
    private String CustomEntityModelType;
    public String getCustomEntityModelType() { return CustomEntityModelType; }
    public void setCustomEntityModelType(String value) { CustomEntityModelType = value; }

    @Column(name = "PageTypeId", nullable = false)
    private int PageTypeId;
    public int getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(int value) { PageTypeId = value; }

    @Column(name = "IsArchived", nullable = false)
    private boolean IsArchived;
    public boolean isIsArchived() { return IsArchived; }
    public void setIsArchived(boolean value) { IsArchived = value; }

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { UpdateDate = value; }
}
```

FILE: PageTemplateRegion.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageTemplateRegion", schema = "{{schema}}")
public class PageTemplateRegion {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageTemplateRegionId")
    private Integer PageTemplateRegionId;
    public Integer getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(Integer value) { PageTemplateRegionId = value; }

    @Column(name = "PageTemplateId", nullable = false)
    private int PageTemplateId;
    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int value) { PageTemplateId = value; }

    @Column(name = "Name", nullable = false)
    private String Name;
    public String getName() { return Name; }
    public void setName(String value) { Name = value; }

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    @Column(name = "IsCustomEntityRegion", nullable = false)
    private boolean IsCustomEntityRegion;
    public boolean isIsCustomEntityRegion() { return IsCustomEntityRegion; }
    public void setIsCustomEntityRegion(boolean value) { IsCustomEntityRegion = value; }

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { UpdateDate = value; }
}
```

FILE: PageBlockType.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageBlockType", schema = "{{schema}}")
public class PageBlockType {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageBlockTypeId")
    private Integer PageBlockTypeId;
    public Integer getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(Integer value) { PageBlockTypeId = value; }

    @Column(name = "Name", nullable = false)
    private String Name;
    public String getName() { return Name; }
    public void setName(String value) { Name = value; }

    @Column(name = "Description")
    private String Description;
    public String getDescription() { return Description; }
    public void setDescription(String value) { Description = value; }

    @Column(name = "FileName", nullable = false)
    private String FileName;
    public String getFileName() { return FileName; }
    public void setFileName(String value) { FileName = value; }

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    @Column(name = "IsArchived", nullable = false)
    private boolean IsArchived;
    public boolean isIsArchived() { return IsArchived; }
    public void setIsArchived(boolean value) { IsArchived = value; }

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { UpdateDate = value; }
}
```

FILE: PageBlockTypeTemplate.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageBlockTypeTemplate", schema = "{{schema}}")
public class PageBlockTypeTemplate {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageBlockTypeTemplateId")
    private Integer PageBlockTypeTemplateId;
    public Integer getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(Integer value) { PageBlockTypeTemplateId = value; }

    @Column(name = "PageBlockTypeId", nullable = false)
    private int PageBlockTypeId;
    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int value) { PageBlockTypeId = value; }

    @Column(name = "Name", nullable = false)
    private String Name;
    public String getName() { return Name; }
    public void setName(String value) { Name = value; }

    @Column(name = "FileName", nullable = false)
    private String FileName;
    public String getFileName() { return FileName; }
    public void setFileName(String value) { FileName = value; }

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    @Column(name = "Description")
    private String Description;
    public String getDescription() { return Description; }
    public void setDescription(String value) { Description = value; }
}
```

FILE: Page.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "Page", schema = "{{schema}}")
public class Page {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageId")
    private Integer PageId;
    public Integer getPageId() { return PageId; }
    public void setPageId(Integer value) { PageId = value; }

    @Column(name = "PageDirectoryId", nullable = false)
    private int PageDirectoryId;
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int value) { PageDirectoryId = value; }

    @Column(name = "LocaleId")
    private Integer LocaleId;
    public Integer getLocaleId() { return LocaleId; }
    public void setLocaleId(Integer value) { LocaleId = value; }

    @Column(name = "UrlPath", nullable = false)
    private String UrlPath;
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String value) { UrlPath = value; }

    @Column(name = "PageTypeId", nullable = false)
    private int PageTypeId;
    public int getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(int value) { PageTypeId = value; }

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    @Column(name = "CustomEntityDefinitionCode")
    private String CustomEntityDefinitionCode;
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String value) { CustomEntityDefinitionCode = value; }

    @Column(name = "PublishStatusCode", nullable = false)
    private String PublishStatusCode;
    public String getPublishStatusCode() { return PublishStatusCode; }
    public void setPublishStatusCode(String value) { PublishStatusCode = value; }

    @Column(name = "PublishDate")
    private LocalDateTime PublishDate;
    public LocalDateTime getPublishDate() { return PublishDate; }
    public void setPublishDate(LocalDateTime value) { PublishDate = value; }

    @Column(name = "AccessRuleViolationActionId", nullable = false)
    private int AccessRuleViolationActionId;
    public int getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int value) { AccessRuleViolationActionId = value; }

    @Column(name = "UserAreaCodeForSignInRedirect")
    private String UserAreaCodeForSignInRedirect;
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String value) { UserAreaCodeForSignInRedirect = value; }

    @Column(name = "LastPublishDate")
    private LocalDateTime LastPublishDate;
    public LocalDateTime getLastPublishDate() { return LastPublishDate; }
    public void setLastPublishDate(LocalDateTime value) { LastPublishDate = value; }
}
```

FILE: PageTag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name = "PageTag", schema = "{{schema}}")
@IdClass(PageTag.PageTagKey.class)
public class PageTag {

    @Id
    @Column(name = "PageId")
    private Integer PageId;
    public Integer getPageId() { return PageId; }
    public void setPageId(Integer value) { PageId = value; }

    @Id
    @Column(name = "TagId")
    private Integer TagId;
    public Integer getTagId() { return TagId; }
    public void setTagId(Integer value) { TagId = value; }

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    public static class PageTagKey implements Serializable {
        private Integer PageId;
        private Integer TagId;
        public PageTagKey() { }
        @Override public boolean equals(Object obj) { return obj instanceof PageTagKey other && Objects.equals(PageId, other.PageId) && Objects.equals(TagId, other.TagId); }
        @Override public int hashCode() { return Objects.hash(PageId, TagId); }
    }
}
```

FILE: PageGroup.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageGroup", schema = "{{schema}}")
public class PageGroup {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageGroupId")
    private Integer PageGroupId;
    public Integer getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(Integer value) { PageGroupId = value; }

    @Column(name = "GroupName", nullable = false)
    private String GroupName;
    public String getGroupName() { return GroupName; }
    public void setGroupName(String value) { GroupName = value; }

    @Column(name = "ParentPageGroupId")
    private Integer ParentGroupId;
    public Integer getParentGroupId() { return ParentGroupId; }
    public void setParentGroupId(Integer value) { ParentGroupId = value; }

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }
}
```

FILE: PageGroupItem.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name = "PageGroupItem", schema = "{{schema}}")
@IdClass(PageGroupItem.PageGroupItemKey.class)
public class PageGroupItem {

    @Id
    @Column(name = "PageId")
    private Integer PageId;
    public Integer getPageId() { return PageId; }
    public void setPageId(Integer value) { PageId = value; }

    @Id
    @Column(name = "PageGroupId")
    private Integer PageGroupId;
    public Integer getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(Integer value) { PageGroupId = value; }

    @Column(name = "Ordering", nullable = false)
    private int Ordering;
    public int getOrdering() { return Ordering; }
    public void setOrdering(int value) { Ordering = value; }

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    public static class PageGroupItemKey implements Serializable {
        private Integer PageId;
        private Integer PageGroupId;
        public PageGroupItemKey() { }
        @Override public boolean equals(Object obj) { return obj instanceof PageGroupItemKey other && Objects.equals(PageId, other.PageId) && Objects.equals(PageGroupId, other.PageGroupId); }
        @Override public int hashCode() { return Objects.hash(PageId, PageGroupId); }
    }
}
```

FILE: PageAccessRule.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageAccessRule", schema = "{{schema}}")
public class PageAccessRule {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageAccessRuleId")
    private Integer PageAccessRuleId;
    public Integer getPageAccessRuleId() { return PageAccessRuleId; }
    public void setPageAccessRuleId(Integer value) { PageAccessRuleId = value; }

    @Column(name = "PageId", nullable = false)
    private int PageId;
    public int getPageId() { return PageId; }
    public void setPageId(int value) { PageId = value; }

    @Column(name = "UserAreaCode", nullable = false)
    private String UserAreaCode;
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { UserAreaCode = value; }

    @Column(name = "RoleId")
    private Integer RoleId;
    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer value) { RoleId = value; }

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
}
```

FILE: PageVersion.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageVersion", schema = "{{schema}}")
public class PageVersion {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageVersionId")
    private Integer PageVersionId;
    public Integer getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(Integer value) { PageVersionId = value; }

    @Column(name = "PageId", nullable = false)
    private int PageId;
    public int getPageId() { return PageId; }
    public void setPageId(int value) { PageId = value; }

    @Column(name = "PageTemplateId", nullable = false)
    private int PageTemplateId;
    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int value) { PageTemplateId = value; }

    @Column(name = "Title", nullable = false)
    private String Title;
    public String getTitle() { return Title; }
    public void setTitle(String value) { Title = value; }

    @Column(name = "MetaDescription")
    private String MetaDescription;
    public String getMetaDescription() { return MetaDescription; }
    public void setMetaDescription(String value) { MetaDescription = value; }

    @Column(name = "WorkFlowStatusId", nullable = false)
    private int WorkFlowStatusId;
    public int getWorkFlowStatusId() { return WorkFlowStatusId; }
    public void setWorkFlowStatusId(int value) { WorkFlowStatusId = value; }

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    @Column(name = "ExcludeFromSitemap", nullable = false)
    private boolean ExcludeFromSitemap;
    public boolean isExcludeFromSitemap() { return ExcludeFromSitemap; }
    public void setExcludeFromSitemap(boolean value) { ExcludeFromSitemap = value; }

    @Column(name = "OpenGraphTitle")
    private String OpenGraphTitle;
    public String getOpenGraphTitle() { return OpenGraphTitle; }
    public void setOpenGraphTitle(String value) { OpenGraphTitle = value; }

    @Column(name = "OpenGraphDescription")
    private String OpenGraphDescription;
    public String getOpenGraphDescription() { return OpenGraphDescription; }
    public void setOpenGraphDescription(String value) { OpenGraphDescription = value; }

    @Column(name = "OpenGraphImageId")
    private Integer OpenGraphImageId;
    public Integer getOpenGraphImageId() { return OpenGraphImageId; }
    public void setOpenGraphImageId(Integer value) { OpenGraphImageId = value; }

    @Column(name = "DisplayVersion", nullable = false)
    private int DisplayVersion;
    public int getDisplayVersion() { return DisplayVersion; }
    public void setDisplayVersion(int value) { DisplayVersion = value; }
}
```

FILE: PageVersionBlock.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageVersionBlock", schema = "{{schema}}")
public class PageVersionBlock {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageVersionBlockId")
    private Integer PageVersionBlockId;
    public Integer getPageVersionBlockId() { return PageVersionBlockId; }
    public void setPageVersionBlockId(Integer value) { PageVersionBlockId = value; }

    @Column(name = "PageVersionId", nullable = false)
    private int PageVersionId;
    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int value) { PageVersionId = value; }

    @Column(name = "PageTemplateRegionId", nullable = false)
    private int PageTemplateRegionId;
    public int getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(int value) { PageTemplateRegionId = value; }

    @Column(name = "PageBlockTypeId", nullable = false)
    private int PageBlockTypeId;
    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int value) { PageBlockTypeId = value; }

    @Column(name = "SerializedData", nullable = false)
    private String SerializedData;
    public String getSerializedData() { return SerializedData; }
    public void setSerializedData(String value) { SerializedData = value; }

    @Column(name = "Ordering", nullable = false)
    private int Ordering;
    public int getOrdering() { return Ordering; }
    public void setOrdering(int value) { Ordering = value; }

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { UpdateDate = value; }

    @Column(name = "PageBlockTypeTemplateId")
    private Integer PageBlockTypeTemplateId;
    public Integer getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(Integer value) { PageBlockTypeTemplateId = value; }
}
```

FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "PagePublishStatusQuery", schema = "{{schema}}")
@IdClass(PagePublishStatusQuery.PagePublishStatusQueryKey.class)
public class PagePublishStatusQuery {

    @Id
    @Column(name = "PageId")
    private Integer PageId;
    public Integer getPageId() { return PageId; }
    public void setPageId(Integer value) { PageId = value; }

    @Id
    @Column(name = "PublishStatusQueryId")
    private Short PublishStatusQueryId;
    public Short getPublishStatusQueryId() { return PublishStatusQueryId; }
    public void setPublishStatusQueryId(Short value) { PublishStatusQueryId = value; }

    @Column(name = "PageVersionId", nullable = false)
    private int PageVersionId;
    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int value) { PageVersionId = value; }

    public static class PagePublishStatusQueryKey implements Serializable {
        private Integer PageId;
        private Short PublishStatusQueryId;
        public PagePublishStatusQueryKey() { }
        @Override public boolean equals(Object obj) { return obj instanceof PagePublishStatusQueryKey other && Objects.equals(PageId, other.PageId) && Objects.equals(PublishStatusQueryId, other.PublishStatusQueryId); }
        @Override public int hashCode() { return Objects.hash(PageId, PublishStatusQueryId); }
    }
}
```

FILE: GetUserForAuthenticationQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUserForAuthenticationQuery {

    public static TypedQuery<User> getUserForAuthentication(EntityManager em, String userAreaCode, String uniqueUsername) {
        TypedQuery<User> q = em.createQuery("select u from User u where u.UserAreaCode = :userAreaCode and u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null and u.UniqueUsername = :uniqueUsername", User.class);
        q.setParameter("userAreaCode", userAreaCode);
        q.setParameter("uniqueUsername", uniqueUsername);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetUserForAuthentication.jpql | JpqlQuery
```jpql
select u from User u where u.UserAreaCode = :userAreaCode and u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null and u.UniqueUsername = :uniqueUsername
```

FILE: GetAllLocalesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAllLocalesQuery {

    public static TypedQuery<Locale> getAllLocales(EntityManager em) {
        return em.createQuery("select l from Locale l where l.IsActive = true order by l.LocaleName", Locale.class);
    }
}
```

FILE: GetAllLocales.jpql | JpqlQuery
```jpql
select l from Locale l where l.IsActive = true order by l.LocaleName
```

FILE: GetAllPageBlockTypesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAllPageBlockTypesQuery {

    public static TypedQuery<PageBlockType> getAllPageBlockTypes(EntityManager em) {
        return em.createQuery("select t from PageBlockType t where t.IsArchived = false order by t.Name", PageBlockType.class);
    }
}
```

FILE: GetAllPageBlockTypes.jpql | JpqlQuery
```jpql
select t from PageBlockType t where t.IsArchived = false order by t.Name
```

FILE: GetAllPageDirectoriesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAllPageDirectoriesQuery {

    public static TypedQuery<PageDirectory> getAllPageDirectories(EntityManager em) {
        return em.createQuery("select d from PageDirectory d", PageDirectory.class);
    }
}
```

FILE: GetAllPageDirectories.jpql | JpqlQuery
```jpql
select d from PageDirectory d
```

FILE: GetAllPageGroupMicroSummariesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetAllPageGroupMicroSummariesQuery {

    public static Query getAllPageGroupMicroSummaries(EntityManager em) {
        return em.createQuery("select g.GroupName, g.PageGroupId, g.ParentGroupId from PageGroup g order by g.GroupName");
    }
}
```

FILE: GetAllPageGroupMicroSummaries.jpql | JpqlQuery
```jpql
select g.GroupName, g.PageGroupId, g.ParentGroupId from PageGroup g order by g.GroupName
```

FILE: GetAllPageGroupSummariesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetAllPageGroupSummariesQuery {

    public static Query getAllPageGroupSummaries(EntityManager em) {
        return em.createQuery("select g.PageGroupId, g.GroupName, g.ParentGroupId, g.CreateDate, g.CreatorId, count(i) from PageGroup g left join PageGroupItem i on i.PageGroupId = g.PageGroupId group by g.PageGroupId, g.GroupName, g.ParentGroupId, g.CreateDate, g.CreatorId order by g.GroupName");
    }
}
```

FILE: GetAllPageGroupSummaries.jpql | JpqlQuery
```jpql
select g.PageGroupId, g.GroupName, g.ParentGroupId, g.CreateDate, g.CreatorId, count(i) from PageGroup g left join PageGroupItem i on i.PageGroupId = g.PageGroupId group by g.PageGroupId, g.GroupName, g.ParentGroupId, g.CreateDate, g.CreatorId order by g.GroupName
```

FILE: GetAllPageTemplateMicroSummariesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAllPageTemplateMicroSummariesQuery {

    public static TypedQuery<PageTemplate> getAllPageTemplateMicroSummaries(EntityManager em) {
        return em.createQuery("select t from PageTemplate t where t.IsArchived = false order by t.FileName", PageTemplate.class);
    }
}
```

FILE: GetAllPageTemplateMicroSummaries.jpql | JpqlQuery
```jpql
select t from PageTemplate t where t.IsArchived = false order by t.FileName
```

FILE: GetPageAccessRuleSetPageQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageAccessRuleSetPageQuery {

    public static TypedQuery<Page> getPageAccessRuleSetPage(EntityManager em, int pageId) {
        TypedQuery<Page> q = em.createQuery("select p from Page p where p.PageId = :pageId", Page.class);
        q.setParameter("pageId", pageId);
        return q;
    }
}
```

FILE: GetPageAccessRuleSetPage.jpql | JpqlQuery
```jpql
select p from Page p where p.PageId = :pageId
```

FILE: GetPageAccessRuleSetInheritedRulesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageAccessRuleSetInheritedRulesQuery {

    public static TypedQuery<PageDirectoryClosure> getPageAccessRuleSetInheritedRules(EntityManager em, int pageDirectoryId) {
        TypedQuery<PageDirectoryClosure> q = em.createQuery("select c from PageDirectoryClosure c where c.DescendantPageDirectoryId = :pageDirectoryId and exists (select r from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId) order by c.Distance desc", PageDirectoryClosure.class);
        q.setParameter("pageDirectoryId", pageDirectoryId);
        return q;
    }
}
```

FILE: GetPageAccessRuleSetInheritedRules.jpql | JpqlQuery
```jpql
select c from PageDirectoryClosure c where c.DescendantPageDirectoryId = :pageDirectoryId and exists (select r from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId) order by c.Distance desc
```

FILE: GetPageVersionByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageVersionByIdQuery {

    public static TypedQuery<PageVersion> getPageVersionById(EntityManager em, int id) {
        TypedQuery<PageVersion> q = em.createQuery("select v from PageVersion v, PageTemplate t where t.PageTemplateId = v.PageTemplateId and t.IsArchived = false and v.PageId = :id order by (case when v.WorkFlowStatusId = 1 then 1 else 0 end) desc, (case when v.WorkFlowStatusId = 2 then 1 else 0 end) desc, v.CreateDate desc", PageVersion.class);
        q.setParameter("id", id);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetPageVersionById.jpql | JpqlQuery
```jpql
select v from PageVersion v, PageTemplate t where t.PageTemplateId = v.PageTemplateId and t.IsArchived = false and v.PageId = :id order by (case when v.WorkFlowStatusId = 1 then 1 else 0 end) desc, (case when v.WorkFlowStatusId = 2 then 1 else 0 end) desc, v.CreateDate desc
```

FILE: GetPageDirectoryAccessDetailsQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageDirectoryAccessDetailsQuery {

    public static TypedQuery<PageDirectory> getPageDirectoryAccessDetails(EntityManager em, int pageDirectoryId) {
        TypedQuery<PageDirectory> q = em.createQuery("select d from PageDirectory d where d.PageDirectoryId = :pageDirectoryId", PageDirectory.class);
        q.setParameter("pageDirectoryId", pageDirectoryId);
        return q;
    }
}
```

FILE: GetPageDirectoryAccessDetails.jpql | JpqlQuery
```jpql
select d from PageDirectory d where d.PageDirectoryId = :pageDirectoryId
```

FILE: GetPageDirectoryInheritedRulesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageDirectoryInheritedRulesQuery {

    public static TypedQuery<PageDirectoryClosure> getPageDirectoryInheritedRules(EntityManager em, int pageDirectoryId) {
        TypedQuery<PageDirectoryClosure> q = em.createQuery("select c from PageDirectoryClosure c where c.DescendantPageDirectoryId = :pageDirectoryId and c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId and exists (select r from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId) order by c.Distance desc", PageDirectoryClosure.class);
        q.setParameter("pageDirectoryId", pageDirectoryId);
        return q;
    }
}
```

FILE: GetPageDirectoryInheritedRules.jpql | JpqlQuery
```jpql
select c from PageDirectoryClosure c where c.DescendantPageDirectoryId = :pageDirectoryId and c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId and exists (select r from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId) order by c.Distance desc
```

FILE: GetPageDirectoryNamesByIdRangeQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public final class GetPageDirectoryNamesByIdRangeQuery {

    public static Query getPageDirectoryNamesByIdRange(EntityManager em, Collection<Integer> pageDirectoryIds) {
        Query q = em.createQuery("select d.PageDirectoryId, coalesce(d.Name, d.UrlPath) from PageDirectory d where d.PageDirectoryId in :pageDirectoryIds");
        q.setParameter("pageDirectoryIds", pageDirectoryIds);
        return q;
    }
}
```

FILE: GetPageDirectoryNamesByIdRange.jpql | JpqlQuery
```jpql
select d.PageDirectoryId, coalesce(d.Name, d.UrlPath) from PageDirectory d where d.PageDirectoryId in :pageDirectoryIds
```

FILE: GetPageDirectoryTreeNodesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetPageDirectoryTreeNodesQuery {

    public static Query getPageDirectoryTreeNodes(EntityManager em) {
        return em.createQuery("select d.PageDirectoryId, d.ParentPageDirectoryId, d.Name, d.UrlPath, d.AccessRuleViolationActionId, d.UserAreaCodeForSignInRedirect, d.CreateDate, d.CreatorId, count(p) from PageDirectory d left join Page p on p.PageDirectoryId = d.PageDirectoryId group by d.PageDirectoryId, d.ParentPageDirectoryId, d.Name, d.UrlPath, d.AccessRuleViolationActionId, d.UserAreaCodeForSignInRedirect, d.CreateDate, d.CreatorId");
    }
}
```

FILE: GetPageDirectoryTreeNodes.jpql | JpqlQuery
```jpql
select d.PageDirectoryId, d.ParentPageDirectoryId, d.Name, d.UrlPath, d.AccessRuleViolationActionId, d.UserAreaCodeForSignInRedirect, d.CreateDate, d.CreatorId, count(p) from PageDirectory d left join Page p on p.PageDirectoryId = d.PageDirectoryId group by d.PageDirectoryId, d.ParentPageDirectoryId, d.Name, d.UrlPath, d.AccessRuleViolationActionId, d.UserAreaCodeForSignInRedirect, d.CreateDate, d.CreatorId
```

FILE: GetPageVersionRegionsQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetPageVersionRegionsQuery {

    public static Query getPageVersionRegions(EntityManager em, int pageVersionId) {
        Query q = em.createQuery("select r.PageTemplateRegionId, r.Name from PageVersion v, PageTemplate t, PageTemplateRegion r where v.PageVersionId = :pageVersionId and t.PageTemplateId = v.PageTemplateId and t.IsArchived = false and r.PageTemplateId = t.PageTemplateId and r.IsCustomEntityRegion = false order by r.UpdateDate");
        q.setParameter("pageVersionId", pageVersionId);
        return q;
    }
}
```

FILE: GetPageVersionRegions.jpql | JpqlQuery
```jpql
select r.PageTemplateRegionId, r.Name from PageVersion v, PageTemplate t, PageTemplateRegion r where v.PageVersionId = :pageVersionId and t.PageTemplateId = v.PageTemplateId and t.IsArchived = false and r.PageTemplateId = t.PageTemplateId and r.IsCustomEntityRegion = false order by r.UpdateDate
```

FILE: GetPageVersionBlocksQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageVersionBlocksQuery {

    public static TypedQuery<PageVersionBlock> getPageVersionBlocks(EntityManager em, int pageVersionId) {
        TypedQuery<PageVersionBlock> q = em.createQuery("select b from PageVersionBlock b, PageBlockType t where t.PageBlockTypeId = b.PageBlockTypeId and t.IsArchived = false and b.PageVersionId = :pageVersionId", PageVersionBlock.class);
        q.setParameter("pageVersionId", pageVersionId);
        return q;
    }
}
```

FILE: GetPageVersionBlocks.jpql | JpqlQuery
```jpql
select b from PageVersionBlock b, PageBlockType t where t.PageBlockTypeId = b.PageBlockTypeId and t.IsArchived = false and b.PageVersionId = :pageVersionId
```

FILE: GetSpecificPageVersionQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetSpecificPageVersionQuery {

    public static TypedQuery<PageVersion> getSpecificPageVersion(EntityManager em, int pageId, int pageVersionId) {
        TypedQuery<PageVersion> q = em.createQuery("select v from PageVersion v, PageTemplate t where t.PageTemplateId = v.PageTemplateId and t.IsArchived = false and v.PageId = :pageId and v.PageVersionId = :pageVersionId", PageVersion.class);
        q.setParameter("pageId", pageId);
        q.setParameter("pageVersionId", pageVersionId);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetSpecificPageVersion.jpql | JpqlQuery
```jpql
select v from PageVersion v, PageTemplate t where t.PageTemplateId = v.PageTemplateId and t.IsArchived = false and v.PageId = :pageId and v.PageVersionId = :pageVersionId
```

FILE: GetPublishedPageVersionQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPublishedPageVersionQuery {

    public static TypedQuery<PageVersion> getPublishedPageVersion(EntityManager em, int pageId, short publishStatus) {
        TypedQuery<PageVersion> q = em.createQuery("select v from PagePublishStatusQuery q, PageVersion v, PageTemplate t where v.PageVersionId = q.PageVersionId and t.PageTemplateId = v.PageTemplateId and t.IsArchived = false and q.PageId = :pageId and q.PublishStatusQueryId = :publishStatus", PageVersion.class);
        q.setParameter("pageId", pageId);
        q.setParameter("publishStatus", publishStatus);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetPublishedPageVersion.jpql | JpqlQuery
```jpql
select v from PagePublishStatusQuery q, PageVersion v, PageTemplate t where v.PageVersionId = q.PageVersionId and t.PageTemplateId = v.PageTemplateId and t.IsArchived = false and q.PageId = :pageId and q.PublishStatusQueryId = :publishStatus
```

FILE: GetPageRenderPagesByIdRangeQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public final class GetPageRenderPagesByIdRangeQuery {

    public static TypedQuery<PageVersion> getPageRenderPagesByIdRange(EntityManager em, short publishStatus, Collection<Integer> pageIds) {
        TypedQuery<PageVersion> q = em.createQuery("select v from PagePublishStatusQuery q, PageVersion v, PageTemplate t where v.PageVersionId = q.PageVersionId and t.PageTemplateId = v.PageTemplateId and t.IsArchived = false and q.PublishStatusQueryId = :publishStatus and q.PageId in :pageIds", PageVersion.class);
        q.setParameter("publishStatus", publishStatus);
        q.setParameter("pageIds", pageIds);
        return q;
    }
}
```

FILE: GetPageRenderPagesByIdRange.jpql | JpqlQuery
```jpql
select v from PagePublishStatusQuery q, PageVersion v, PageTemplate t where v.PageVersionId = q.PageVersionId and t.PageTemplateId = v.PageTemplateId and t.IsArchived = false and q.PublishStatusQueryId = :publishStatus and q.PageId in :pageIds
```

FILE: GetPageRenderBlocksByVersionIdsQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public final class GetPageRenderBlocksByVersionIdsQuery {

    public static TypedQuery<PageVersionBlock> getPageRenderBlocksByVersionIds(EntityManager em, Collection<Integer> pageVersionIds) {
        TypedQuery<PageVersionBlock> q = em.createQuery("select b from PageVersionBlock b, PageBlockType t where t.PageBlockTypeId = b.PageBlockTypeId and t.IsArchived = false and b.PageVersionId in :pageVersionIds", PageVersionBlock.class);
        q.setParameter("pageVersionIds", pageVersionIds);
        return q;
    }
}
```

FILE: GetPageRenderBlocksByVersionIds.jpql | JpqlQuery
```jpql
select b from PageVersionBlock b, PageBlockType t where t.PageBlockTypeId = b.PageBlockTypeId and t.IsArchived = false and b.PageVersionId in :pageVersionIds
```

FILE: GetAllPagesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAllPagesQuery {

    public static TypedQuery<Page> getAllPages(EntityManager em) {
        return em.createQuery("select p from Page p", Page.class);
    }
}
```

FILE: GetAllPages.jpql | JpqlQuery
```jpql
select p from Page p
```

FILE: GetActivePageVersionsQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetActivePageVersionsQuery {

    public static Query getActivePageVersions(EntityManager em) {
        return em.createQuery("select v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId from PageVersion v, PageTemplate t where t.PageTemplateId = v.PageTemplateId and t.IsArchived = false");
    }
}
```

FILE: GetActivePageVersions.jpql | JpqlQuery
```jpql
select v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId from PageVersion v, PageTemplate t where t.PageTemplateId = v.PageTemplateId and t.IsArchived = false
```

FILE: GetActivePageTemplateRegionFlagsQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetActivePageTemplateRegionFlagsQuery {

    // One row per template and region flag (null flag when the template has no regions).
    public static Query getActivePageTemplateRegionFlags(EntityManager em) {
        return em.createQuery("select t.PageTemplateId, r.IsCustomEntityRegion, count(r) from PageTemplate t left join PageTemplateRegion r on r.PageTemplateId = t.PageTemplateId where t.IsArchived = false group by t.PageTemplateId, r.IsCustomEntityRegion");
    }
}
```

FILE: GetActivePageTemplateRegionFlags.jpql | JpqlQuery
```jpql
select t.PageTemplateId, r.IsCustomEntityRegion, count(r) from PageTemplate t left join PageTemplateRegion r on r.PageTemplateId = t.PageTemplateId where t.IsArchived = false group by t.PageTemplateId, r.IsCustomEntityRegion
```

FILE: GetAllPageAccessRulesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAllPageAccessRulesQuery {

    public static TypedQuery<PageAccessRule> getAllPageAccessRules(EntityManager em) {
        return em.createQuery("select r from PageAccessRule r order by r.UserAreaCode, r.RoleId", PageAccessRule.class);
    }
}
```

FILE: GetAllPageAccessRules.jpql | JpqlQuery
```jpql
select r from PageAccessRule r order by r.UserAreaCode, r.RoleId
```

FILE: GetPageSummariesByIdRangeQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public final class GetPageSummariesByIdRangeQuery {

    // PublishStatusQuery.Latest is assumed to be 1.
    public static TypedQuery<Page> getPageSummariesByIdRange(EntityManager em, Collection<Integer> pageIds) {
        TypedQuery<Page> q = em.createQuery("select p from PagePublishStatusQuery q, Page p, PageVersion v, PageTemplate t where p.PageId = q.PageId and v.PageVersionId = q.PageVersionId and t.PageTemplateId = v.PageTemplateId and t.IsArchived = false and q.PublishStatusQueryId = 1 and q.PageId in :pageIds", Page.class);
        q.setParameter("pageIds", pageIds);
        return q;
    }
}
```

FILE: GetPageSummariesByIdRange.jpql | JpqlQuery
```jpql
select p from PagePublishStatusQuery q, Page p, PageVersion v, PageTemplate t where p.PageId = q.PageId and v.PageVersionId = q.PageVersionId and t.PageTemplateId = v.PageTemplateId and t.IsArchived = false and q.PublishStatusQueryId = 1 and q.PageId in :pageIds
```

FILE: GetPageTemplateDetailsQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageTemplateDetailsQuery {

    public static TypedQuery<PageTemplate> getPageTemplateDetails(EntityManager em, int pageTemplateId) {
        TypedQuery<PageTemplate> q = em.createQuery("select t from PageTemplate t where t.PageTemplateId = :pageTemplateId", PageTemplate.class);
        q.setParameter("pageTemplateId", pageTemplateId);
        return q;
    }
}
```

FILE: GetPageTemplateDetails.jpql | JpqlQuery
```jpql
select t from PageTemplate t where t.PageTemplateId = :pageTemplateId
```

FILE: GetPageVersionBlockSummariesByIdRangeQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public final class GetPageVersionBlockSummariesByIdRangeQuery {

    public static Query getPageVersionBlockSummariesByIdRange(EntityManager em, Collection<Integer> pageVersionBlockIds) {
        Query q = em.createQuery("select b.PageVersionBlockId, v.PageId, v.Title, count(q) from PageVersionBlock b join PageVersion v on v.PageVersionId = b.PageVersionId join PageBlockType t on t.PageBlockTypeId = b.PageBlockTypeId left join PagePublishStatusQuery q on q.PageVersionId = v.PageVersionId where t.IsArchived = false and b.PageVersionBlockId in :pageVersionBlockIds group by b.PageVersionBlockId, v.PageId, v.Title");
        q.setParameter("pageVersionBlockIds", pageVersionBlockIds);
        return q;
    }
}
```

FILE: GetPageVersionBlockSummariesByIdRange.jpql | JpqlQuery
```jpql
select b.PageVersionBlockId, v.PageId, v.Title, count(q) from PageVersionBlock b join PageVersion v on v.PageVersionId = b.PageVersionId join PageBlockType t on t.PageBlockTypeId = b.PageBlockTypeId left join PagePublishStatusQuery q on q.PageVersionId = v.PageVersionId where t.IsArchived = false and b.PageVersionBlockId in :pageVersionBlockIds group by b.PageVersionBlockId, v.PageId, v.Title
```

FILE: GetPageVersionBlockWithFileNameQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetPageVersionBlockWithFileNameQuery {

    public static Query getPageVersionBlockWithFileName(EntityManager em, int pageVersionBlockId) {
        Query q = em.createQuery("select b, t.FileName from PageVersionBlock b, PageBlockType t where t.PageBlockTypeId = b.PageBlockTypeId and t.IsArchived = false and b.PageVersionBlockId = :pageVersionBlockId");
        q.setParameter("pageVersionBlockId", pageVersionBlockId);
        return q;
    }
}
```

FILE: GetPageVersionBlockWithFileName.jpql | JpqlQuery
```jpql
select b, t.FileName from PageVersionBlock b, PageBlockType t where t.PageBlockTypeId = b.PageBlockTypeId and t.IsArchived = false and b.PageVersionBlockId = :pageVersionBlockId
```

FILE: GetOrderedPageVersionBlockIdsQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetOrderedPageVersionBlockIdsQuery {

    public static Query getOrderedPageVersionBlockIds(EntityManager em, int pageVersionId, int pageTemplateRegionId) {
        Query q = em.createQuery("select b.PageVersionBlockId from PageVersionBlock b, PageBlockType t where t.PageBlockTypeId = b.PageBlockTypeId and t.IsArchived = false and b.PageVersionId = :pageVersionId and b.PageTemplateRegionId = :pageTemplateRegionId order by b.Ordering");
        q.setParameter("pageVersionId", pageVersionId);
        q.setParameter("pageTemplateRegionId", pageTemplateRegionId);
        return q;
    }
}
```

FILE: GetOrderedPageVersionBlockIds.jpql | JpqlQuery
```jpql
select b.PageVersionBlockId from PageVersionBlock b, PageBlockType t where t.PageBlockTypeId = b.PageBlockTypeId and t.IsArchived = false and b.PageVersionId = :pageVersionId and b.PageTemplateRegionId = :pageTemplateRegionId order by b.Ordering
```

FILE: GetPageVersionSummariesByIdRangeQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public final class GetPageVersionSummariesByIdRangeQuery {

    public static Query getPageVersionSummariesByIdRange(EntityManager em, Collection<Integer> pageVersionIds) {
        Query q = em.createQuery("select v.PageVersionId, v.PageId, v.Title, count(q) from PageVersion v left join PagePublishStatusQuery q on q.PageVersionId = v.PageVersionId where v.PageVersionId in :pageVersionIds group by v.PageVersionId, v.PageId, v.Title");
        q.setParameter("pageVersionIds", pageVersionIds);
        return q;
    }
}
```

FILE: GetPageVersionSummariesByIdRange.jpql | JpqlQuery
```jpql
select v.PageVersionId, v.PageId, v.Title, count(q) from PageVersion v left join PagePublishStatusQuery q on q.PageVersionId = v.PageVersionId where v.PageVersionId in :pageVersionIds group by v.PageVersionId, v.PageId, v.Title
```

FILE: GetPageVersionSummariesByPageIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageVersionSummariesByPageIdQuery {

    // pageNumber is 1-based (assumed); pageSize is the page size of the source paged query.
    public static TypedQuery<PageVersion> getPageVersionSummariesByPageId(EntityManager em, int pageId, int pageNumber, int pageSize) {
        TypedQuery<PageVersion> q = em.createQuery("select v from PageVersion v, PageTemplate t where t.PageTemplateId = v.PageTemplateId and t.IsArchived = false and v.PageId = :pageId order by (case when v.WorkFlowStatusId = 1 then 1 else 0 end) desc, v.CreateDate desc", PageVersion.class);
        q.setParameter("pageId", pageId);
        q.setFirstResult((pageNumber - 1) * pageSize);
        q.setMaxResults(pageSize);
        return q;
    }
}
```

FILE: GetPageVersionSummariesByPageId.jpql | JpqlQuery
```jpql
select v from PageVersion v, PageTemplate t where t.PageTemplateId = v.PageTemplateId and t.IsArchived = false and v.PageId = :pageId order by (case when v.WorkFlowStatusId = 1 then 1 else 0 end) desc, v.CreateDate desc
```

FILE: GetRoleCodeLookupQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetRoleCodeLookupQuery {

    public static Query getRoleCodeLookup(EntityManager em) {
        return em.createQuery("select r.RoleCode, r.RoleId from Role r where r.RoleCode is not null");
    }
}
```

FILE: GetRoleCodeLookup.jpql | JpqlQuery
```jpql
select r.RoleCode, r.RoleId from Role r where r.RoleCode is not null
```

FILE: GetCurrentUserEditableFieldsQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetCurrentUserEditableFieldsQuery {

    public static Query getCurrentUserEditableFields(EntityManager em, int userId) {
        Query q = em.createQuery("select u.Email, u.FirstName, u.LastName from User u where u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null and u.UserId = :userId");
        q.setParameter("userId", userId);
        return q;
    }
}
```

FILE: GetCurrentUserEditableFields.jpql | JpqlQuery
```jpql
select u.Email, u.FirstName, u.LastName from User u where u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null and u.UserId = :userId
```

FILE: GetPageByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageByIdQuery {

    public static TypedQuery<Page> getPageById(EntityManager em, int id) {
        TypedQuery<Page> q = em.createQuery("select p from Page p where p.PageId = :id", Page.class);
        q.setParameter("id", id);
        return q;
    }
}
```

FILE: GetPageById.jpql | JpqlQuery
```jpql
select p from Page p where p.PageId = :id
```

FILE: GetPageDirectoryByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageDirectoryByIdQuery {

    public static TypedQuery<PageDirectory> getPageDirectoryById(EntityManager em, int id) {
        TypedQuery<PageDirectory> q = em.createQuery("select d from PageDirectory d where d.PageDirectoryId = :id", PageDirectory.class);
        q.setParameter("id", id);
        return q;
    }
}
```

FILE: GetPageDirectoryById.jpql | JpqlQuery
```jpql
select d from PageDirectory d where d.PageDirectoryId = :id
```

FILE: GetDraftPageVersionForUpdateCommandQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetDraftPageVersionForUpdateCommandQuery {

    // WorkFlowStatus.Draft is assumed to be 1.
    public static TypedQuery<PageVersion> getDraftPageVersionForUpdateCommand(EntityManager em, int id) {
        TypedQuery<PageVersion> q = em.createQuery("select v from PageVersion v, PageTemplate t where t.PageTemplateId = v.PageTemplateId and t.IsArchived = false and v.PageId = :id and v.WorkFlowStatusId = 1", PageVersion.class);
        q.setParameter("id", id);
        return q;
    }
}
```

FILE: GetDraftPageVersionForUpdateCommand.jpql | JpqlQuery
```jpql
select v from PageVersion v, PageTemplate t where t.PageTemplateId = v.PageTemplateId and t.IsArchived = false and v.PageId = :id and v.WorkFlowStatusId = 1
```

FILE: GetPageVersionBlockForUpdateQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetPageVersionBlockForUpdateQuery {

    public static Query getPageVersionBlockForUpdate(EntityManager em, int id) {
        Query q = em.createQuery("select b, t.FileName from PageVersionBlock b, PageBlockType t where t.PageBlockTypeId = b.PageBlockTypeId and b.PageVersionBlockId = :id");
        q.setParameter("id", id);
        return q;
    }
}
```

FILE: GetPageVersionBlockForUpdate.jpql | JpqlQuery
```jpql
select b, t.FileName from PageVersionBlock b, PageBlockType t where t.PageBlockTypeId = b.PageBlockTypeId and b.PageVersionBlockId = :id
```

FILE: GetUserForUpdateCommandQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUserForUpdateCommandQuery {

    public static TypedQuery<User> getUserForUpdateCommand(EntityManager em, int id) {
        TypedQuery<User> q = em.createQuery("select u from User u where u.DeletedDate is null and u.IsSystemAccount = false and u.UserId = :id", User.class);
        q.setParameter("id", id);
        return q;
    }
}
```

FILE: GetUserForUpdateCommand.jpql | JpqlQuery
```jpql
select u from User u where u.DeletedDate is null and u.IsSystemAccount = false and u.UserId = :id
```

FILE: GetUserByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUserByIdQuery {

    public static TypedQuery<User> getUserById(EntityManager em, int userId) {
        TypedQuery<User> q = em.createQuery("select u from User u where u.UserId = :userId", User.class);
        q.setParameter("userId", userId);
        return q;
    }
}
```

FILE: GetUserById.jpql | JpqlQuery
```jpql
select u from User u where u.UserId = :userId
```

FILE: GetUserByEmailQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUserByEmailQuery {

    public static TypedQuery<User> getUserByEmail(EntityManager em, String userAreaCode, String email) {
        TypedQuery<User> q = em.createQuery("select u from User u where u.UserAreaCode = :userAreaCode and u.Email = :email", User.class);
        q.setParameter("userAreaCode", userAreaCode);
        q.setParameter("email", email);
        return q;
    }
}
```

FILE: GetUserByEmail.jpql | JpqlQuery
```jpql
select u from User u where u.UserAreaCode = :userAreaCode and u.Email = :email
```

FILE: GetUserByUniqueUsernameQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUserByUniqueUsernameQuery {

    public static TypedQuery<User> getUserByUniqueUsername(EntityManager em, String userAreaCode, String uniqueUsername) {
        TypedQuery<User> q = em.createQuery("select u from User u where u.UserAreaCode = :userAreaCode and u.UniqueUsername = :uniqueUsername", User.class);
        q.setParameter("userAreaCode", userAreaCode);
        q.setParameter("uniqueUsername", uniqueUsername);
        return q;
    }
}
```

FILE: GetUserByUniqueUsername.jpql | JpqlQuery
```jpql
select u from User u where u.UserAreaCode = :userAreaCode and u.UniqueUsername = :uniqueUsername
```

FILE: GetUserEmailByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetUserEmailByIdQuery {

    public static Query getUserEmailById(EntityManager em, int userId) {
        Query q = em.createQuery("select u.Email from User u where u.UserId = :userId");
        q.setParameter("userId", userId);
        return q;
    }
}
```

FILE: GetUserEmailById.jpql | JpqlQuery
```jpql
select u.Email from User u where u.UserId = :userId
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All classes are in the single package Cofoundry.Domain.Data, the namespace of the entity classes in the input; the input's handler namespaces are not kept.",
    "Each @Entity maps exactly the columns of its table in the DDL, with the names of the input's properties as Java field names (PascalCase, as in the worked example); the Cofoundry column rename of DefaultAnchorLocation to ImageCropAnchorLocationId and of ParentGroupId to ParentPageGroupId is kept.",
    "Navigation properties and Include/ThenInclude calls are not mapped. Only scalar foreign-key columns are mapped, as in the worked example. Consequently Creator, Role, Page, Tag and similar navigation values, and the child collections of Include calls, are not loaded; the translated queries return the same root rows, but not the included collections.",
    "The table User is written as \"\\\"User\\\"\" (quoted) because USER is a reserved word in T-SQL; the other table names are unquoted.",
    "Java field types: identity and primary-key ints are Integer; NOT NULL int/long/bit columns are int/long/boolean; nullable int/bit columns are Integer/Boolean; datetime2 is LocalDateTime; char, varchar and nvarchar are String; binary(32) is byte[]; smallint is Short.",
    "Composite keys use @IdClass with nested static key classes, as in the worked example. Non-identity keys (UserAreaCode, PageDirectoryPath.PageDirectoryId, and all composite keys) are assigned by the caller, not generated.",
    "IsSystemAccount is nullable in the DDL and is mapped as Boolean. The EF predicate !IsSystemAccount excludes NULL rows; the translation uses = false, which also excludes NULL rows.",
    "The live code of GetRegionsAsync, QueryPageAsync (else branch), GetPagesAsync (range) and the else branch of GetPageRenderSummaryByIdQueryHandler is broken in the input (undefined variables or an unassigned result). The commented-out EF queries are translated as the intended queries.",
    "The commented-out count of pages per template in GetPageTemplateDetailsByIdQueryHandler and the commented-out block list in GetPageVersionBlockRenderDetails are not live code and are not translated; GetCustomTemplate always returns null in the live code and performs no query.",
    "The WorkFlowStatus enum is not in the input. Draft is assumed to be 1 and Published to be 2 (queries GetPageVersionById, GetPageVersionSummariesByPageId, GetDraftPageVersionForUpdateCommand).",
    "The PublishStatusQuery enum is not in the input. Latest is assumed to be 1 (GetPageSummariesByIdRange). The published and range queries take the numeric PublishStatusQuery value as a short parameter named publishStatus.",
    "FilterByStatus(status, ExecutionDate) is not in the input. The translation applies only the equality of PublishStatusQueryId to the status value; any date-based rule of FilterByStatus is not translated.",
    "FilterActive() is not in the input. It is assumed to exclude versions whose PageTemplate is archived, applied as an inner join to PageTemplate.",
    "The source query GetPageVersionSummariesByPageIdQuery is not in the input. Its paging is assumed to be a 1-based pageNumber and a pageSize, passed as parameters; the total count of ToPagedResultAsync is not translated.",
    "Aggregates: the group counts of PageGroupItem, PageDirectory pages, PagePublishStatusQuery and PageTemplateRegion are computed with left joins and GROUP BY, and the boolean Any/Count checks are returned as counts so that the caller derives them (count = 0 means false).",
    "Projections of the EF select lists that include entities (PageGroupSummaryQueryModel, PageDirectoryTreeNodeQueryModel) are returned as the scalar columns of those entities; the Creator navigation is not included.",
    "The ordering of EF OrderByDescending on a boolean is translated as CASE WHEN ... THEN 1 ELSE 0 END DESC, which gives the same order as EF.",
    "Queries that are identical in the input (for example GetUserById in four handlers, GetPageVersionBlocks in two, GetSpecificPageVersion in two, GetPublishedPageVersion in two) are one query file each and are reused by their handlers.",
    "Parameters of the input's queries are named as the input gives them (userId, pageId, pageVersionId, pageDirectoryIds, pageIds and so on); where the input gives no name, the local variable name of the handler is used (uniqueUsername, pageVersionBlockId, id).",
    "Empty collections passed to 'in :param' are not guarded; EF handles an empty Contains, EclipseLink may not, so the caller must not pass empty collections.",
    "AsNoTracking has no counterpart and is not configured; the translation runs in the entity manager the caller supplies, so no tracking option is set.",
    "Single-result queries (SingleOrDefault) carry no setMaxResults, so a non-unique result raises an exception as in EF; FirstOrDefault queries are limited to one row with setMaxResults(1).",
    "Dates are read as LocalDateTime without time-zone conversion, which is correct because the process and server run in UTC.",
    "Character columns (char(3), char(6), char(1)) are read as String with the padding SQL Server returns, as EF does.",
    "The entity classes carry only the annotations of the jakarta.persistence API; no persistence.xml, orm.xml or EclipseLink-specific configuration is written.",
    "Column nullability annotations (nullable = false) reflect the DDL and do not change any query."
  ]
}
```