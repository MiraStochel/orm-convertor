FILE: EmailDomain.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "EmailDomain", schema = "{{schema}}")
public class EmailDomain {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "EmailDomainId")
    private int emailDomainId;

    @Column(name = "Name")
    private String name;

    @Column(name = "NameHash")
    private byte[] nameHash;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    public int getEmailDomainId() { return emailDomainId; }
    public void setEmailDomainId(int emailDomainId) { this.emailDomainId = emailDomainId; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public byte[] getNameHash() { return nameHash; }
    public void setNameHash(byte[] nameHash) { this.nameHash = nameHash; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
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
    private String userAreaCode;

    @Column(name = "Name")
    private String name;

    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
}
```
FILE: User.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "\"User\"", schema = "{{schema}}")
public class User {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "UserId")
    private int userId;

    @Column(name = "FirstName")
    private String firstName;

    @Column(name = "LastName")
    private String lastName;

    @Column(name = "Email")
    private String email;

    @Column(name = "Username")
    private String username;

    @Column(name = "Password")
    private String password;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @Column(name = "LastPasswordChangeDate")
    private LocalDateTime lastPasswordChangeDate;

    @Column(name = "PreviousSignInDate")
    private LocalDateTime previousSignInDate;

    @Column(name = "LastSignInDate")
    private LocalDateTime lastSignInDate;

    @Column(name = "RequirePasswordChange")
    private boolean requirePasswordChange;

    @Column(name = "CreatorId")
    private Integer creatorId;

    @Column(name = "RoleId")
    private int roleId;

    @Column(name = "UserAreaCode")
    private String userAreaCode;

    @Column(name = "PasswordHashVersion")
    private Integer passwordHashVersion;

    @Column(name = "IsSystemAccount")
    private boolean isSystemAccount;

    @Column(name = "EmailDomainId")
    private Integer emailDomainId;

    @Column(name = "UniqueEmail")
    private String uniqueEmail;

    @Column(name = "UniqueUsername")
    private String uniqueUsername;

    @Column(name = "SecurityStamp")
    private String securityStamp;

    @Column(name = "AccountVerifiedDate")
    private LocalDateTime accountVerifiedDate;

    @Column(name = "DeletedDate")
    private LocalDateTime deletedDate;

    @Column(name = "DeactivatedDate")
    private LocalDateTime deactivatedDate;

    @Column(name = "DisplayName")
    private String displayName;

    public int getUserId() { return userId; }
    public void setUserId(int userId) { this.userId = userId; }
    public String getFirstName() { return firstName; }
    public void setFirstName(String firstName) { this.firstName = firstName; }
    public String getLastName() { return lastName; }
    public void setLastName(String lastName) { this.lastName = lastName; }
    public String getEmail() { return email; }
    public void setEmail(String email) { this.email = email; }
    public String getUsername() { return username; }
    public void setUsername(String username) { this.username = username; }
    public String getPassword() { return password; }
    public void setPassword(String password) { this.password = password; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public LocalDateTime getLastPasswordChangeDate() { return lastPasswordChangeDate; }
    public void setLastPasswordChangeDate(LocalDateTime lastPasswordChangeDate) { this.lastPasswordChangeDate = lastPasswordChangeDate; }
    public LocalDateTime getPreviousSignInDate() { return previousSignInDate; }
    public void setPreviousSignInDate(LocalDateTime previousSignInDate) { this.previousSignInDate = previousSignInDate; }
    public LocalDateTime getLastSignInDate() { return lastSignInDate; }
    public void setLastSignInDate(LocalDateTime lastSignInDate) { this.lastSignInDate = lastSignInDate; }
    public boolean isRequirePasswordChange() { return requirePasswordChange; }
    public void setRequirePasswordChange(boolean requirePasswordChange) { this.requirePasswordChange = requirePasswordChange; }
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
    public int getRoleId() { return roleId; }
    public void setRoleId(int roleId) { this.roleId = roleId; }
    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
    public Integer getPasswordHashVersion() { return passwordHashVersion; }
    public void setPasswordHashVersion(Integer passwordHashVersion) { this.passwordHashVersion = passwordHashVersion; }
    public boolean isSystemAccount() { return isSystemAccount; }
    public void setSystemAccount(boolean isSystemAccount) { this.isSystemAccount = isSystemAccount; }
    public Integer getEmailDomainId() { return emailDomainId; }
    public void setEmailDomainId(Integer emailDomainId) { this.emailDomainId = emailDomainId; }
    public String getUniqueEmail() { return uniqueEmail; }
    public void setUniqueEmail(String uniqueEmail) { this.uniqueEmail = uniqueEmail; }
    public String getUniqueUsername() { return uniqueUsername; }
    public void setUniqueUsername(String uniqueUsername) { this.uniqueUsername = uniqueUsername; }
    public String getSecurityStamp() { return securityStamp; }
    public void setSecurityStamp(String securityStamp) { this.securityStamp = securityStamp; }
    public LocalDateTime getAccountVerifiedDate() { return accountVerifiedDate; }
    public void setAccountVerifiedDate(LocalDateTime accountVerifiedDate) { this.accountVerifiedDate = accountVerifiedDate; }
    public LocalDateTime getDeletedDate() { return deletedDate; }
    public void setDeletedDate(LocalDateTime deletedDate) { this.deletedDate = deletedDate; }
    public LocalDateTime getDeactivatedDate() { return deactivatedDate; }
    public void setDeactivatedDate(LocalDateTime deactivatedDate) { this.deactivatedDate = deactivatedDate; }
    public String getDisplayName() { return displayName; }
    public void setDisplayName(String displayName) { this.displayName = displayName; }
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
    private int roleId;

    @Column(name = "Title")
    private String title;

    @Column(name = "RoleCode")
    private String roleCode;

    @Column(name = "UserAreaCode")
    private String userAreaCode;

    public int getRoleId() { return roleId; }
    public void setRoleId(int roleId) { this.roleId = roleId; }
    public String getTitle() { return title; }
    public void setTitle(String title) { this.title = title; }
    public String getRoleCode() { return roleCode; }
    public void setRoleCode(String roleCode) { this.roleCode = roleCode; }
    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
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
    private int permissionId;

    @Column(name = "EntityDefinitionCode")
    private String entityDefinitionCode;

    @Column(name = "PermissionCode")
    private String permissionCode;

    public int getPermissionId() { return permissionId; }
    public void setPermissionId(int permissionId) { this.permissionId = permissionId; }
    public String getEntityDefinitionCode() { return entityDefinitionCode; }
    public void setEntityDefinitionCode(String entityDefinitionCode) { this.entityDefinitionCode = entityDefinitionCode; }
    public String getPermissionCode() { return permissionCode; }
    public void setPermissionCode(String permissionCode) { this.permissionCode = permissionCode; }
}
```
FILE: RolePermission.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.util.Objects;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@Table(name = "RolePermission", schema = "{{schema}}")
@IdClass(RolePermission.RolePermissionId.class)
public class RolePermission {

    @Id
    @Column(name = "RoleId")
    private int roleId;

    @Id
    @Column(name = "PermissionId")
    private int permissionId;

    public int getRoleId() { return roleId; }
    public void setRoleId(int roleId) { this.roleId = roleId; }
    public int getPermissionId() { return permissionId; }
    public void setPermissionId(int permissionId) { this.permissionId = permissionId; }

    public static class RolePermissionId implements Serializable {
        private static final long serialVersionUID = 1L;
        public int roleId;
        public int permissionId;

        public RolePermissionId() { }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof RolePermissionId)) return false;
            RolePermissionId other = (RolePermissionId) o;
            return roleId == other.roleId && permissionId == other.permissionId;
        }

        @Override
        public int hashCode() { return Objects.hash(roleId, permissionId); }
    }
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
    private int localeId;

    @Column(name = "ParentLocaleId")
    private Integer parentLocaleId;

    @Column(name = "IETFLanguageTag")
    private String ietfLanguageTag;

    @Column(name = "LocaleName")
    private String localeName;

    @Column(name = "IsActive")
    private boolean isActive;

    public int getLocaleId() { return localeId; }
    public void setLocaleId(int localeId) { this.localeId = localeId; }
    public Integer getParentLocaleId() { return parentLocaleId; }
    public void setParentLocaleId(Integer parentLocaleId) { this.parentLocaleId = parentLocaleId; }
    public String getIetfLanguageTag() { return ietfLanguageTag; }
    public void setIetfLanguageTag(String ietfLanguageTag) { this.ietfLanguageTag = ietfLanguageTag; }
    public String getLocaleName() { return localeName; }
    public void setLocaleName(String localeName) { this.localeName = localeName; }
    public boolean isActive() { return isActive; }
    public void setActive(boolean isActive) { this.isActive = isActive; }
}
```
FILE: Tag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Tag", schema = "{{schema}}")
public class Tag {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "TagId")
    private int tagId;

    @Column(name = "TagText")
    private String tagText;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    public int getTagId() { return tagId; }
    public void setTagId(int tagId) { this.tagId = tagId; }
    public String getTagText() { return tagText; }
    public void setTagText(String tagText) { this.tagText = tagText; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
}
```
FILE: ImageAsset.java | JavaEntity
```java
package Cofoundry.Domain.Data;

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

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ImageAssetId")
    private int imageAssetId;

    @Column(name = "FileName")
    private String fileName;

    @Column(name = "WidthInPixels")
    private int widthInPixels;

    @Column(name = "HeightInPixels")
    private int heightInPixels;

    @Column(name = "FileExtension")
    private String fileExtension;

    @Column(name = "FileSizeInBytes")
    private long fileSizeInBytes;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @Column(name = "CreatorId")
    private int creatorId;

    @Column(name = "UpdateDate")
    private LocalDateTime updateDate;

    @Column(name = "ImageCropAnchorLocationId")
    private Integer defaultAnchorLocation;

    @Column(name = "UpdaterId")
    private int updaterId;

    @Column(name = "Title")
    private String title;

    @Column(name = "FileUpdateDate")
    private LocalDateTime fileUpdateDate;

    @Column(name = "FileNameOnDisk")
    private String fileNameOnDisk;

    @Column(name = "VerificationToken")
    private String verificationToken;

    public int getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }
    public String getFileName() { return fileName; }
    public void setFileName(String fileName) { this.fileName = fileName; }
    public int getWidthInPixels() { return widthInPixels; }
    public void setWidthInPixels(int widthInPixels) { this.widthInPixels = widthInPixels; }
    public int getHeightInPixels() { return heightInPixels; }
    public void setHeightInPixels(int heightInPixels) { this.heightInPixels = heightInPixels; }
    public String getFileExtension() { return fileExtension; }
    public void setFileExtension(String fileExtension) { this.fileExtension = fileExtension; }
    public long getFileSizeInBytes() { return fileSizeInBytes; }
    public void setFileSizeInBytes(long fileSizeInBytes) { this.fileSizeInBytes = fileSizeInBytes; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    public LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
    public Integer getDefaultAnchorLocation() { return defaultAnchorLocation; }
    public void setDefaultAnchorLocation(Integer defaultAnchorLocation) { this.defaultAnchorLocation = defaultAnchorLocation; }
    public int getUpdaterId() { return updaterId; }
    public void setUpdaterId(int updaterId) { this.updaterId = updaterId; }
    public String getTitle() { return title; }
    public void setTitle(String title) { this.title = title; }
    public LocalDateTime getFileUpdateDate() { return fileUpdateDate; }
    public void setFileUpdateDate(LocalDateTime fileUpdateDate) { this.fileUpdateDate = fileUpdateDate; }
    public String getFileNameOnDisk() { return fileNameOnDisk; }
    public void setFileNameOnDisk(String fileNameOnDisk) { this.fileNameOnDisk = fileNameOnDisk; }
    public String getVerificationToken() { return verificationToken; }
    public void setVerificationToken(String verificationToken) { this.verificationToken = verificationToken; }
}
```
FILE: ImageAssetTag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@Table(name = "ImageAssetTag", schema = "{{schema}}")
@IdClass(ImageAssetTag.ImageAssetTagId.class)
public class ImageAssetTag {

    @Id
    @Column(name = "ImageAssetId")
    private int imageAssetId;

    @Id
    @Column(name = "TagId")
    private int tagId;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @Column(name = "CreatorId")
    private int creatorId;

    public int getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }
    public int getTagId() { return tagId; }
    public void setTagId(int tagId) { this.tagId = tagId; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }

    public static class ImageAssetTagId implements Serializable {
        private static final long serialVersionUID = 1L;
        public int imageAssetId;
        public int tagId;

        public ImageAssetTagId() { }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof ImageAssetTagId)) return false;
            ImageAssetTagId other = (ImageAssetTagId) o;
            return imageAssetId == other.imageAssetId && tagId == other.tagId;
        }

        @Override
        public int hashCode() { return Objects.hash(imageAssetId, tagId); }
    }
}
```
FILE: ImageAssetGroup.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ImageAssetGroup", schema = "{{schema}}")
public class ImageAssetGroup {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ImageAssetGroupId")
    private int imageAssetGroupId;

    @Column(name = "GroupName")
    private String groupName;

    @Column(name = "ParentImageAssetGroupId")
    private Integer parentImageAssetGroupId;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @Column(name = "CreatorId")
    private int creatorId;

    public int getImageAssetGroupId() { return imageAssetGroupId; }
    public void setImageAssetGroupId(int imageAssetGroupId) { this.imageAssetGroupId = imageAssetGroupId; }
    public String getGroupName() { return groupName; }
    public void setGroupName(String groupName) { this.groupName = groupName; }
    public Integer getParentImageAssetGroupId() { return parentImageAssetGroupId; }
    public void setParentImageAssetGroupId(Integer parentImageAssetGroupId) { this.parentImageAssetGroupId = parentImageAssetGroupId; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```
FILE: ImageAssetGroupItem.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@Table(name = "ImageAssetGroupItem", schema = "{{schema}}")
@IdClass(ImageAssetGroupItem.ImageAssetGroupItemId.class)
public class ImageAssetGroupItem {

    @Id
    @Column(name = "ImageAssetId")
    private int imageAssetId;

    @Id
    @Column(name = "ImageAssetGroupId")
    private int imageAssetGroupId;

    @Column(name = "CreatorId")
    private int creatorId;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @Column(name = "Ordering")
    private int ordering;

    public int getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }
    public int getImageAssetGroupId() { return imageAssetGroupId; }
    public void setImageAssetGroupId(int imageAssetGroupId) { this.imageAssetGroupId = imageAssetGroupId; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getOrdering() { return ordering; }
    public void setOrdering(int ordering) { this.ordering = ordering; }

    public static class ImageAssetGroupItemId implements Serializable {
        private static final long serialVersionUID = 1L;
        public int imageAssetId;
        public int imageAssetGroupId;

        public ImageAssetGroupItemId() { }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof ImageAssetGroupItemId)) return false;
            ImageAssetGroupItemId other = (ImageAssetGroupItemId) o;
            return imageAssetId == other.imageAssetId && imageAssetGroupId == other.imageAssetGroupId;
        }

        @Override
        public int hashCode() { return Objects.hash(imageAssetId, imageAssetGroupId); }
    }
}
```
FILE: PageDirectory.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageDirectory", schema = "{{schema}}")
public class PageDirectory {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryId")
    private int pageDirectoryId;

    @Column(name = "ParentPageDirectoryId")
    private Integer parentPageDirectoryId;

    @Column(name = "Name")
    private String name;

    @Column(name = "UrlPath")
    private String urlPath;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @Column(name = "CreatorId")
    private int creatorId;

    @Column(name = "AccessRuleViolationActionId")
    private int accessRuleViolationActionId;

    @Column(name = "UserAreaCodeForSignInRedirect")
    private String userAreaCodeForSignInRedirect;

    public int getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    public Integer getParentPageDirectoryId() { return parentPageDirectoryId; }
    public void setParentPageDirectoryId(Integer parentPageDirectoryId) { this.parentPageDirectoryId = parentPageDirectoryId; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getUrlPath() { return urlPath; }
    public void setUrlPath(String urlPath) { this.urlPath = urlPath; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    public int getAccessRuleViolationActionId() { return accessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int accessRuleViolationActionId) { this.accessRuleViolationActionId = accessRuleViolationActionId; }
    public String getUserAreaCodeForSignInRedirect() { return userAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String userAreaCodeForSignInRedirect) { this.userAreaCodeForSignInRedirect = userAreaCodeForSignInRedirect; }
}
```
FILE: PageDirectoryClosure.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.util.Objects;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageDirectoryClosure", schema = "{{schema}}")
@IdClass(PageDirectoryClosure.PageDirectoryClosureId.class)
public class PageDirectoryClosure {

    @Id
    @Column(name = "AncestorPageDirectoryId")
    private int ancestorPageDirectoryId;

    @Id
    @Column(name = "DescendantPageDirectoryId")
    private int descendantPageDirectoryId;

    @Column(name = "Distance")
    private int distance;

    public int getAncestorPageDirectoryId() { return ancestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int ancestorPageDirectoryId) { this.ancestorPageDirectoryId = ancestorPageDirectoryId; }
    public int getDescendantPageDirectoryId() { return descendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int descendantPageDirectoryId) { this.descendantPageDirectoryId = descendantPageDirectoryId; }
    public int getDistance() { return distance; }
    public void setDistance(int distance) { this.distance = distance; }

    public static class PageDirectoryClosureId implements Serializable {
        private static final long serialVersionUID = 1L;
        public int ancestorPageDirectoryId;
        public int descendantPageDirectoryId;

        public PageDirectoryClosureId() { }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof PageDirectoryClosureId)) return false;
            PageDirectoryClosureId other = (PageDirectoryClosureId) o;
            return ancestorPageDirectoryId == other.ancestorPageDirectoryId && descendantPageDirectoryId == other.descendantPageDirectoryId;
        }

        @Override
        public int hashCode() { return Objects.hash(ancestorPageDirectoryId, descendantPageDirectoryId); }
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
    private int pageDirectoryId;

    @Column(name = "FullUrlPath")
    private String fullUrlPath;

    @Column(name = "Depth")
    private int depth;

    public int getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    public String getFullUrlPath() { return fullUrlPath; }
    public void setFullUrlPath(String fullUrlPath) { this.fullUrlPath = fullUrlPath; }
    public int getDepth() { return depth; }
    public void setDepth(int depth) { this.depth = depth; }
}
```
FILE: PageDirectoryLocale.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageDirectoryLocale", schema = "{{schema}}")
public class PageDirectoryLocale {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryLocaleId")
    private int pageDirectoryLocaleId;

    @Column(name = "PageDirectoryId")
    private int pageDirectoryId;

    @Column(name = "LocaleId")
    private int localeId;

    @Column(name = "UrlPath")
    private String urlPath;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @Column(name = "CreatorId")
    private int creatorId;

    public int getPageDirectoryLocaleId() { return pageDirectoryLocaleId; }
    public void setPageDirectoryLocaleId(int pageDirectoryLocaleId) { this.pageDirectoryLocaleId = pageDirectoryLocaleId; }
    public int getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    public int getLocaleId() { return localeId; }
    public void setLocaleId(int localeId) { this.localeId = localeId; }
    public String getUrlPath() { return urlPath; }
    public void setUrlPath(String urlPath) { this.urlPath = urlPath; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```
FILE: PageDirectoryAccessRule.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageDirectoryAccessRule", schema = "{{schema}}")
public class PageDirectoryAccessRule {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryAccessRuleId")
    private int pageDirectoryAccessRuleId;

    @Column(name = "PageDirectoryId")
    private int pageDirectoryId;

    @Column(name = "UserAreaCode")
    private String userAreaCode;

    @Column(name = "RoleId")
    private Integer roleId;

    @Column(name = "CreatorId")
    private int creatorId;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    public int getPageDirectoryAccessRuleId() { return pageDirectoryAccessRuleId; }
    public void setPageDirectoryAccessRuleId(int pageDirectoryAccessRuleId) { this.pageDirectoryAccessRuleId = pageDirectoryAccessRuleId; }
    public int getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
    public Integer getRoleId() { return roleId; }
    public void setRoleId(Integer roleId) { this.roleId = roleId; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
}
```
FILE: PageTemplate.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageTemplate", schema = "{{schema}}")
public class PageTemplate {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageTemplateId")
    private int pageTemplateId;

    @Column(name = "FileName")
    private String fileName;

    @Column(name = "Description")
    private String description;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @Column(name = "FullPath")
    private String fullPath;

    @Column(name = "Name")
    private String name;

    @Column(name = "CustomEntityDefinitionCode")
    private String customEntityDefinitionCode;

    @Column(name = "CustomEntityModelType")
    private String customEntityModelType;

    @Column(name = "PageTypeId")
    private int pageTypeId;

    @Column(name = "IsArchived")
    private boolean isArchived;

    @Column(name = "UpdateDate")
    private LocalDateTime updateDate;

    public int getPageTemplateId() { return pageTemplateId; }
    public void setPageTemplateId(int pageTemplateId) { this.pageTemplateId = pageTemplateId; }
    public String getFileName() { return fileName; }
    public void setFileName(String fileName) { this.fileName = fileName; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public String getFullPath() { return fullPath; }
    public void setFullPath(String fullPath) { this.fullPath = fullPath; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getCustomEntityDefinitionCode() { return customEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String customEntityDefinitionCode) { this.customEntityDefinitionCode = customEntityDefinitionCode; }
    public String getCustomEntityModelType() { return customEntityModelType; }
    public void setCustomEntityModelType(String customEntityModelType) { this.customEntityModelType = customEntityModelType; }
    public int getPageTypeId() { return pageTypeId; }
    public void setPageTypeId(int pageTypeId) { this.pageTypeId = pageTypeId; }
    public boolean isArchived() { return isArchived; }
    public void setArchived(boolean isArchived) { this.isArchived = isArchived; }
    public LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
}
```
FILE: PageTemplateRegion.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageTemplateRegion", schema = "{{schema}}")
public class PageTemplateRegion {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageTemplateRegionId")
    private int pageTemplateRegionId;

    @Column(name = "PageTemplateId")
    private int pageTemplateId;

    @Column(name = "Name")
    private String name;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @Column(name = "IsCustomEntityRegion")
    private boolean isCustomEntityRegion;

    @Column(name = "UpdateDate")
    private LocalDateTime updateDate;

    public int getPageTemplateRegionId() { return pageTemplateRegionId; }
    public void setPageTemplateRegionId(int pageTemplateRegionId) { this.pageTemplateRegionId = pageTemplateRegionId; }
    public int getPageTemplateId() { return pageTemplateId; }
    public void setPageTemplateId(int pageTemplateId) { this.pageTemplateId = pageTemplateId; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public boolean isCustomEntityRegion() { return isCustomEntityRegion; }
    public void setCustomEntityRegion(boolean isCustomEntityRegion) { this.isCustomEntityRegion = isCustomEntityRegion; }
    public LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
}
```
FILE: PageBlockType.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageBlockType", schema = "{{schema}}")
public class PageBlockType {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageBlockTypeId")
    private int pageBlockTypeId;

    @Column(name = "Name")
    private String name;

    @Column(name = "Description")
    private String description;

    @Column(name = "FileName")
    private String fileName;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @Column(name = "IsArchived")
    private boolean isArchived;

    @Column(name = "UpdateDate")
    private LocalDateTime updateDate;

    public int getPageBlockTypeId() { return pageBlockTypeId; }
    public void setPageBlockTypeId(int pageBlockTypeId) { this.pageBlockTypeId = pageBlockTypeId; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
    public String getFileName() { return fileName; }
    public void setFileName(String fileName) { this.fileName = fileName; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public boolean isArchived() { return isArchived; }
    public void setArchived(boolean isArchived) { this.isArchived = isArchived; }
    public LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
}
```
FILE: PageBlockTypeTemplate.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageBlockTypeTemplate", schema = "{{schema}}")
public class PageBlockTypeTemplate {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageBlockTypeTemplateId")
    private int pageBlockTypeTemplateId;

    @Column(name = "PageBlockTypeId")
    private int pageBlockTypeId;

    @Column(name = "Name")
    private String name;

    @Column(name = "FileName")
    private String fileName;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @Column(name = "Description")
    private String description;

    public int getPageBlockTypeTemplateId() { return pageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(int pageBlockTypeTemplateId) { this.pageBlockTypeTemplateId = pageBlockTypeTemplateId; }
    public int getPageBlockTypeId() { return pageBlockTypeId; }
    public void setPageBlockTypeId(int pageBlockTypeId) { this.pageBlockTypeId = pageBlockTypeId; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getFileName() { return fileName; }
    public void setFileName(String fileName) { this.fileName = fileName; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
}
```
FILE: Page.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Page", schema = "{{schema}}")
public class Page {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageId")
    private int pageId;

    @Column(name = "PageDirectoryId")
    private int pageDirectoryId;

    @Column(name = "LocaleId")
    private Integer localeId;

    @Column(name = "UrlPath")
    private String urlPath;

    @Column(name = "PageTypeId")
    private int pageTypeId;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @Column(name = "CreatorId")
    private int creatorId;

    @Column(name = "CustomEntityDefinitionCode")
    private String customEntityDefinitionCode;

    @Column(name = "PublishStatusCode")
    private String publishStatusCode;

    @Column(name = "PublishDate")
    private LocalDateTime publishDate;

    @Column(name = "AccessRuleViolationActionId")
    private int accessRuleViolationActionId;

    @Column(name = "UserAreaCodeForSignInRedirect")
    private String userAreaCodeForSignInRedirect;

    @Column(name = "LastPublishDate")
    private LocalDateTime lastPublishDate;

    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public int getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    public Integer getLocaleId() { return localeId; }
    public void setLocaleId(Integer localeId) { this.localeId = localeId; }
    public String getUrlPath() { return urlPath; }
    public void setUrlPath(String urlPath) { this.urlPath = urlPath; }
    public int getPageTypeId() { return pageTypeId; }
    public void setPageTypeId(int pageTypeId) { this.pageTypeId = pageTypeId; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    public String getCustomEntityDefinitionCode() { return customEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String customEntityDefinitionCode) { this.customEntityDefinitionCode = customEntityDefinitionCode; }
    public String getPublishStatusCode() { return publishStatusCode; }
    public void setPublishStatusCode(String publishStatusCode) { this.publishStatusCode = publishStatusCode; }
    public LocalDateTime getPublishDate() { return publishDate; }
    public void setPublishDate(LocalDateTime publishDate) { this.publishDate = publishDate; }
    public int getAccessRuleViolationActionId() { return accessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int accessRuleViolationActionId) { this.accessRuleViolationActionId = accessRuleViolationActionId; }
    public String getUserAreaCodeForSignInRedirect() { return userAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String userAreaCodeForSignInRedirect) { this.userAreaCodeForSignInRedirect = userAreaCodeForSignInRedirect; }
    public LocalDateTime getLastPublishDate() { return lastPublishDate; }
    public void setLastPublishDate(LocalDateTime lastPublishDate) { this.lastPublishDate = lastPublishDate; }
}
```
FILE: PageTag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageTag", schema = "{{schema}}")
@IdClass(PageTag.PageTagId.class)
public class PageTag {

    @Id
    @Column(name = "PageId")
    private int pageId;

    @Id
    @Column(name = "TagId")
    private int tagId;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @Column(name = "CreatorId")
    private int creatorId;

    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public int getTagId() { return tagId; }
    public void setTagId(int tagId) { this.tagId = tagId; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }

    public static class PageTagId implements Serializable {
        private static final long serialVersionUID = 1L;
        public int pageId;
        public int tagId;

        public PageTagId() { }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof PageTagId)) return false;
            PageTagId other = (PageTagId) o;
            return pageId == other.pageId && tagId == other.tagId;
        }

        @Override
        public int hashCode() { return Objects.hash(pageId, tagId); }
    }
}
```
FILE: PageGroup.java | JavaEntity
```java
package Cofoundry.Domain.Data;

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

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageGroupId")
    private int pageGroupId;

    @Column(name = "GroupName")
    private String groupName;

    @Column(name = "ParentPageGroupId")
    private Integer parentGroupId;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @Column(name = "CreatorId")
    private int creatorId;

    public int getPageGroupId() { return pageGroupId; }
    public void setPageGroupId(int pageGroupId) { this.pageGroupId = pageGroupId; }
    public String getGroupName() { return groupName; }
    public void setGroupName(String groupName) { this.groupName = groupName; }
    public Integer getParentGroupId() { return parentGroupId; }
    public void setParentGroupId(Integer parentGroupId) { this.parentGroupId = parentGroupId; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```
FILE: PageGroupItem.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageGroupItem", schema = "{{schema}}")
@IdClass(PageGroupItem.PageGroupItemId.class)
public class PageGroupItem {

    @Id
    @Column(name = "PageId")
    private int pageId;

    @Id
    @Column(name = "PageGroupId")
    private int pageGroupId;

    @Column(name = "Ordering")
    private int ordering;

    @Column(name = "CreatorId")
    private int creatorId;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public int getPageGroupId() { return pageGroupId; }
    public void setPageGroupId(int pageGroupId) { this.pageGroupId = pageGroupId; }
    public int getOrdering() { return ordering; }
    public void setOrdering(int ordering) { this.ordering = ordering; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }

    public static class PageGroupItemId implements Serializable {
        private static final long serialVersionUID = 1L;
        public int pageId;
        public int pageGroupId;

        public PageGroupItemId() { }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof PageGroupItemId)) return false;
            PageGroupItemId other = (PageGroupItemId) o;
            return pageId == other.pageId && pageGroupId == other.pageGroupId;
        }

        @Override
        public int hashCode() { return Objects.hash(pageId, pageGroupId); }
    }
}
```
FILE: PageAccessRule.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageAccessRule", schema = "{{schema}}")
public class PageAccessRule {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageAccessRuleId")
    private int pageAccessRuleId;

    @Column(name = "PageId")
    private int pageId;

    @Column(name = "UserAreaCode")
    private String userAreaCode;

    @Column(name = "RoleId")
    private Integer roleId;

    @Column(name = "CreatorId")
    private int creatorId;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    public int getPageAccessRuleId() { return pageAccessRuleId; }
    public void setPageAccessRuleId(int pageAccessRuleId) { this.pageAccessRuleId = pageAccessRuleId; }
    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
    public Integer getRoleId() { return roleId; }
    public void setRoleId(Integer roleId) { this.roleId = roleId; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
}
```
FILE: PageVersion.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageVersion", schema = "{{schema}}")
public class PageVersion {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageVersionId")
    private int pageVersionId;

    @Column(name = "PageId")
    private int pageId;

    @Column(name = "PageTemplateId")
    private int pageTemplateId;

    @ManyToOne
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate pageTemplate;

    @Column(name = "Title")
    private String title;

    @Column(name = "MetaDescription")
    private String metaDescription;

    @Column(name = "WorkFlowStatusId")
    private int workFlowStatusId;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @Column(name = "CreatorId")
    private int creatorId;

    @Column(name = "ExcludeFromSitemap")
    private boolean excludeFromSitemap;

    @Column(name = "OpenGraphTitle")
    private String openGraphTitle;

    @Column(name = "OpenGraphDescription")
    private String openGraphDescription;

    @Column(name = "OpenGraphImageId")
    private Integer openGraphImageId;

    @Column(name = "DisplayVersion")
    private int displayVersion;

    public int getPageVersionId() { return pageVersionId; }
    public void setPageVersionId(int pageVersionId) { this.pageVersionId = pageVersionId; }
    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public int getPageTemplateId() { return pageTemplateId; }
    public void setPageTemplateId(int pageTemplateId) { this.pageTemplateId = pageTemplateId; }
    public PageTemplate getPageTemplate() { return pageTemplate; }
    public void setPageTemplate(PageTemplate pageTemplate) { this.pageTemplate = pageTemplate; }
    public String getTitle() { return title; }
    public void setTitle(String title) { this.title = title; }
    public String getMetaDescription() { return metaDescription; }
    public void setMetaDescription(String metaDescription) { this.metaDescription = metaDescription; }
    public int getWorkFlowStatusId() { return workFlowStatusId; }
    public void setWorkFlowStatusId(int workFlowStatusId) { this.workFlowStatusId = workFlowStatusId; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    public boolean isExcludeFromSitemap() { return excludeFromSitemap; }
    public void setExcludeFromSitemap(boolean excludeFromSitemap) { this.excludeFromSitemap = excludeFromSitemap; }
    public String getOpenGraphTitle() { return openGraphTitle; }
    public void setOpenGraphTitle(String openGraphTitle) { this.openGraphTitle = openGraphTitle; }
    public String getOpenGraphDescription() { return openGraphDescription; }
    public void setOpenGraphDescription(String openGraphDescription) { this.openGraphDescription = openGraphDescription; }
    public Integer getOpenGraphImageId() { return openGraphImageId; }
    public void setOpenGraphImageId(Integer openGraphImageId) { this.openGraphImageId = openGraphImageId; }
    public int getDisplayVersion() { return displayVersion; }
    public void setDisplayVersion(int displayVersion) { this.displayVersion = displayVersion; }
}
```
FILE: PageVersionBlock.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageVersionBlock", schema = "{{schema}}")
public class PageVersionBlock {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageVersionBlockId")
    private int pageVersionBlockId;

    @Column(name = "PageVersionId")
    private int pageVersionId;

    @Column(name = "PageTemplateRegionId")
    private int pageTemplateRegionId;

    @Column(name = "PageBlockTypeId")
    private int pageBlockTypeId;

    @ManyToOne
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType pageBlockType;

    @Column(name = "SerializedData")
    private String serializedData;

    @Column(name = "Ordering")
    private int ordering;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @Column(name = "CreatorId")
    private int creatorId;

    @Column(name = "UpdateDate")
    private LocalDateTime updateDate;

    @Column(name = "PageBlockTypeTemplateId")
    private Integer pageBlockTypeTemplateId;

    public int getPageVersionBlockId() { return pageVersionBlockId; }
    public void setPageVersionBlockId(int pageVersionBlockId) { this.pageVersionBlockId = pageVersionBlockId; }
    public int getPageVersionId() { return pageVersionId; }
    public void setPageVersionId(int pageVersionId) { this.pageVersionId = pageVersionId; }
    public int getPageTemplateRegionId() { return pageTemplateRegionId; }
    public void setPageTemplateRegionId(int pageTemplateRegionId) { this.pageTemplateRegionId = pageTemplateRegionId; }
    public int getPageBlockTypeId() { return pageBlockTypeId; }
    public void setPageBlockTypeId(int pageBlockTypeId) { this.pageBlockTypeId = pageBlockTypeId; }
    public PageBlockType getPageBlockType() { return pageBlockType; }
    public void setPageBlockType(PageBlockType pageBlockType) { this.pageBlockType = pageBlockType; }
    public String getSerializedData() { return serializedData; }
    public void setSerializedData(String serializedData) { this.serializedData = serializedData; }
    public int getOrdering() { return ordering; }
    public void setOrdering(int ordering) { this.ordering = ordering; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    public LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
    public Integer getPageBlockTypeTemplateId() { return pageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(Integer pageBlockTypeTemplateId) { this.pageBlockTypeTemplateId = pageBlockTypeTemplateId; }
}
```
FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.util.Objects;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@Table(name = "PagePublishStatusQuery", schema = "{{schema}}")
@IdClass(PagePublishStatusQuery.PagePublishStatusQueryId.class)
public class PagePublishStatusQuery {

    @Id
    @Column(name = "PageId")
    private int pageId;

    @Id
    @Column(name = "PublishStatusQueryId")
    private short publishStatusQueryId;

    @Column(name = "PageVersionId")
    private int pageVersionId;

    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public short getPublishStatusQueryId() { return publishStatusQueryId; }
    public void setPublishStatusQueryId(short publishStatusQueryId) { this.publishStatusQueryId = publishStatusQueryId; }
    public int getPageVersionId() { return pageVersionId; }
    public void setPageVersionId(int pageVersionId) { this.pageVersionId = pageVersionId; }

    public static class PagePublishStatusQueryId implements Serializable {
        private static final long serialVersionUID = 1L;
        public int pageId;
        public short publishStatusQueryId;

        public PagePublishStatusQueryId() { }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof PagePublishStatusQueryId)) return false;
            PagePublishStatusQueryId other = (PagePublishStatusQueryId) o;
            return pageId == other.pageId && publishStatusQueryId == other.publishStatusQueryId;
        }

        @Override
        public int hashCode() { return Objects.hash(pageId, publishStatusQueryId); }
    }
}
```
FILE: GetAllActiveLocales.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllActiveLocales {

    public static TypedQuery<Locale> getAllActiveLocales(EntityManager em) {
        return em.createQuery("SELECT l FROM Locale l WHERE l.isActive = true ORDER BY l.localeName", Locale.class);
    }
}
```
FILE: getAllActiveLocales.jpql | JpqlQuery
```text
SELECT l FROM Locale l WHERE l.isActive = true ORDER BY l.localeName
```
FILE: GetAllPageTemplateMicroSummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageTemplateMicroSummaries {

    public static TypedQuery<PageTemplate> getAllPageTemplateMicroSummaries(EntityManager em) {
        return em.createQuery("SELECT t FROM PageTemplate t WHERE t.isArchived = false ORDER BY t.fileName", PageTemplate.class);
    }
}
```
FILE: getAllPageTemplateMicroSummaries.jpql | JpqlQuery
```text
SELECT t FROM PageTemplate t WHERE t.isArchived = false ORDER BY t.fileName
```
FILE: GetAllPageBlockTypeSummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageBlockTypeSummaries {

    public static TypedQuery<PageBlockType> getAllPageBlockTypeSummaries(EntityManager em) {
        return em.createQuery("SELECT p FROM PageBlockType p WHERE p.isArchived = false ORDER BY p.name", PageBlockType.class);
    }
}
```
FILE: getAllPageBlockTypeSummaries.jpql | JpqlQuery
```text
SELECT p FROM PageBlockType p WHERE p.isArchived = false ORDER BY p.name
```
FILE: GetUserForSignIn.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserForSignIn {

    public static TypedQuery<User> getUserForSignIn(EntityManager em, String userAreaCode, String uniqueUsername) {
        return em.createQuery("SELECT u FROM User u WHERE u.userAreaCode = :userAreaCode AND u.isSystemAccount = false AND u.deletedDate IS NULL AND u.deactivatedDate IS NULL AND u.uniqueUsername = :uniqueUsername", User.class)
                .setParameter("userAreaCode", userAreaCode)
                .setParameter("uniqueUsername", uniqueUsername);
    }
}
```
FILE: getUserForSignIn.jpql | JpqlQuery
```text
SELECT u FROM User u WHERE u.userAreaCode = :userAreaCode AND u.isSystemAccount = false AND u.deletedDate IS NULL AND u.deactivatedDate IS NULL AND u.uniqueUsername = :uniqueUsername
```
FILE: GetPageVersionBlocksByPageVersionId.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionBlocksByPageVersionId {

    public static TypedQuery<PageVersionBlock> getPageVersionBlocksByPageVersionId(EntityManager em, int pageVersionId) {
        return em.createQuery("SELECT b FROM PageVersionBlock b WHERE b.pageBlockType.isArchived = false AND b.pageVersionId = :pageVersionId", PageVersionBlock.class)
                .setParameter("pageVersionId", pageVersionId);
    }
}
```
FILE: getPageVersionBlocksByPageVersionId.jpql | JpqlQuery
```text
SELECT b FROM PageVersionBlock b WHERE b.pageBlockType.isArchived = false AND b.pageVersionId = :pageVersionId
```
REPORT:
```json
{
  "model": "Claude (Anthropic model; exact version not stated here)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package is the input namespace Cofoundry.Domain.Data.",
    "Every table of the input is mapped to an entity in the schema {{schema}}; the table User is quoted because USER is reserved in T-SQL.",
    "Only the navigations PageVersion.pageTemplate and PageVersionBlock.pageBlockType are mapped; other navigation and collection properties of the input are not mapped, because the translated queries do not use them.",
    "Composite keys use @IdClass with a public static nested key class in the entity file.",
    "Foreign keys are plain columns; the ManyToOne navigations are read-only over the same column.",
    "Non-nullable C# bool properties are mapped to primitive boolean; nullable columns of C# reference or nullable types are mapped to wrapper or String types.",
    "Date columns are mapped to java.time.LocalDateTime; nvarchar(max) columns are plain String without @Lob.",
    "Only the five queries that translate directly to JPQL are given (locales, page templates, page block types, sign-in user lookup, page version blocks by version); the other handlers, the DbContext, the mapping configurations, the Include calls, the triggers, the default values and the computed or cached logic are not translated.",
    "Method names are the lower-camel form of the source handler names; the JPQL file is named after the method.",
    "Query parameters are named as in the source: userAreaCode and uniqueUsername are the arguments of the sign-in lookup, which takes the already uniquified username.",
    "The sign-in lookup is ordered as the source; no ORDER BY is added where the source has none."
  ]
}
```