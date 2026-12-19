FILE: Tag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Tag", schema = "{{schema}}")
public class Tag {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "TagId", nullable = false)
    private int tagId;

    @Nationalized
    @Column(name = "TagText", length = 32, nullable = false)
    private String tagText;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    public int getTagId() { return tagId; }
    public void setTagId(int tagId) { this.tagId = tagId; }
    public String getTagText() { return tagText; }
    public void setTagText(String tagText) { this.tagText = tagText; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
}
```

FILE: UserArea.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.annotations.Nationalized;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "UserArea", schema = "{{schema}}")
public class UserArea {

    @Id
    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "UserAreaCode", length = 3, nullable = false)
    private String userAreaCode;

    @Nationalized
    @Column(name = "Name", length = 20)
    private String name;

    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
}
```

FILE: Permission.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "Permission", schema = "{{schema}}")
public class Permission {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PermissionId", nullable = false)
    private int permissionId;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "EntityDefinitionCode", length = 6)
    private String entityDefinitionCode;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "PermissionCode", length = 6, nullable = false)
    private String permissionCode;

    public int getPermissionId() { return permissionId; }
    public void setPermissionId(int permissionId) { this.permissionId = permissionId; }
    public String getEntityDefinitionCode() { return entityDefinitionCode; }
    public void setEntityDefinitionCode(String entityDefinitionCode) { this.entityDefinitionCode = entityDefinitionCode; }
    public String getPermissionCode() { return permissionCode; }
    public void setPermissionCode(String permissionCode) { this.permissionCode = permissionCode; }
}
```

FILE: Role.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.annotations.Nationalized;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "Role", schema = "{{schema}}")
public class Role {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "RoleId", nullable = false)
    private int roleId;

    @Nationalized
    @Column(name = "Title", length = 50, nullable = false)
    private String title;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "RoleCode", length = 3)
    private String roleCode;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "UserAreaCode", length = 3, nullable = false)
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

FILE: RolePermission.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "RolePermission", schema = "{{schema}}")
@IdClass(RolePermission.Key.class)
public class RolePermission {

    @Id
    @Column(name = "RoleId", nullable = false)
    private int roleId;

    @Id
    @Column(name = "PermissionId", nullable = false)
    private int permissionId;

    public int getRoleId() { return roleId; }
    public void setRoleId(int roleId) { this.roleId = roleId; }
    public int getPermissionId() { return permissionId; }
    public void setPermissionId(int permissionId) { this.permissionId = permissionId; }

    public static class Key implements Serializable {
        private int roleId;
        private int permissionId;

        public Key() {
        }

        public int getRoleId() { return roleId; }
        public void setRoleId(int roleId) { this.roleId = roleId; }
        public int getPermissionId() { return permissionId; }
        public void setPermissionId(int permissionId) { this.permissionId = permissionId; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof Key)) return false;
            Key k = (Key) o;
            return roleId == k.roleId && permissionId == k.permissionId;
        }

        @Override
        public int hashCode() {
            return Objects.hash(roleId, permissionId);
        }
    }
}
```

FILE: EmailDomain.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.annotations.Nationalized;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "EmailDomain", schema = "{{schema}}")
public class EmailDomain {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "EmailDomainId", nullable = false)
    private int emailDomainId;

    @Nationalized
    @Column(name = "Name", length = 255, nullable = false)
    private String name;

    @JdbcTypeCode(SqlTypes.BINARY)
    @Column(name = "NameHash", length = 32, nullable = false)
    private byte[] nameHash;

    @Column(name = "CreateDate", nullable = false)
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

FILE: Locale.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Locale", schema = "{{schema}}")
public class Locale {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "LocaleId", nullable = false)
    private int localeId;

    @Column(name = "ParentLocaleId")
    private Integer parentLocaleId;

    @Nationalized
    @Column(name = "IETFLanguageTag", length = 16, nullable = false)
    private String ietfLanguageTag;

    @Nationalized
    @Column(name = "LocaleName", length = 64, nullable = false)
    private String localeName;

    @Column(name = "IsActive", nullable = false)
    private boolean isActive;

    public int getLocaleId() { return localeId; }
    public void setLocaleId(int localeId) { this.localeId = localeId; }
    public Integer getParentLocaleId() { return parentLocaleId; }
    public void setParentLocaleId(Integer parentLocaleId) { this.parentLocaleId = parentLocaleId; }
    public String getIetfLanguageTag() { return ietfLanguageTag; }
    public void setIetfLanguageTag(String ietfLanguageTag) { this.ietfLanguageTag = ietfLanguageTag; }
    public String getLocaleName() { return localeName; }
    public void setLocaleName(String localeName) { this.localeName = localeName; }
    public boolean getIsActive() { return isActive; }
    public void setIsActive(boolean isActive) { this.isActive = isActive; }
}
```

FILE: User.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.annotations.Nationalized;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "User", schema = "{{schema}}")
public class User {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "UserId", nullable = false)
    private int userId;

    @Nationalized
    @Column(name = "FirstName", length = 32)
    private String firstName;

    @Nationalized
    @Column(name = "LastName", length = 32)
    private String lastName;

    @Nationalized
    @Column(name = "Email", length = 150)
    private String email;

    @Nationalized
    @Column(name = "Username", length = 150, nullable = false)
    private String username;

    @Nationalized
    @Column(name = "Password")
    private String password;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "LastPasswordChangeDate", nullable = false)
    private LocalDateTime lastPasswordChangeDate;

    @Column(name = "PreviousSignInDate")
    private LocalDateTime previousSignInDate;

    @Column(name = "LastSignInDate")
    private LocalDateTime lastSignInDate;

    @Column(name = "RequirePasswordChange", nullable = false)
    private boolean requirePasswordChange;

    @Column(name = "CreatorId")
    private Integer creatorId;

    @Column(name = "RoleId", nullable = false)
    private int roleId;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "UserAreaCode", length = 3, nullable = false)
    private String userAreaCode;

    @Column(name = "PasswordHashVersion")
    private Integer passwordHashVersion;

    @Column(name = "IsSystemAccount")
    private Boolean isSystemAccount;

    @Column(name = "EmailDomainId")
    private Integer emailDomainId;

    @Nationalized
    @Column(name = "UniqueEmail", length = 150)
    private String uniqueEmail;

    @Nationalized
    @Column(name = "UniqueUsername", length = 150, nullable = false)
    private String uniqueUsername;

    @Nationalized
    @Column(name = "SecurityStamp", nullable = false)
    private String securityStamp;

    @Column(name = "AccountVerifiedDate")
    private LocalDateTime accountVerifiedDate;

    @Column(name = "DeletedDate")
    private LocalDateTime deletedDate;

    @Column(name = "DeactivatedDate")
    private LocalDateTime deactivatedDate;

    @Nationalized
    @Column(name = "DisplayName", length = 150)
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
    public boolean getRequirePasswordChange() { return requirePasswordChange; }
    public void setRequirePasswordChange(boolean requirePasswordChange) { this.requirePasswordChange = requirePasswordChange; }
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
    public int getRoleId() { return roleId; }
    public void setRoleId(int roleId) { this.roleId = roleId; }
    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
    public Integer getPasswordHashVersion() { return passwordHashVersion; }
    public void setPasswordHashVersion(Integer passwordHashVersion) { this.passwordHashVersion = passwordHashVersion; }
    public Boolean getIsSystemAccount() { return isSystemAccount; }
    public void setIsSystemAccount(Boolean isSystemAccount) { this.isSystemAccount = isSystemAccount; }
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

FILE: ImageAsset.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.annotations.Nationalized;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "ImageAsset", schema = "{{schema}}")
public class ImageAsset {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ImageAssetId", nullable = false)
    private int imageAssetId;

    @Nationalized
    @Column(name = "FileName", length = 130, nullable = false)
    private String fileName;

    @Column(name = "WidthInPixels", nullable = false)
    private int widthInPixels;

    @Column(name = "HeightInPixels", nullable = false)
    private int heightInPixels;

    @Nationalized
    @Column(name = "FileExtension", length = 30, nullable = false)
    private String fileExtension;

    @Column(name = "FileSizeInBytes", nullable = false)
    private long fileSizeInBytes;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime updateDate;

    @Column(name = "ImageCropAnchorLocationId")
    private Integer defaultAnchorLocation;

    @Column(name = "UpdaterId", nullable = false)
    private int updaterId;

    @Nationalized
    @Column(name = "Title", length = 130, nullable = false)
    private String title;

    @Column(name = "FileUpdateDate", nullable = false)
    private LocalDateTime fileUpdateDate;

    @Column(name = "FileNameOnDisk", length = 50, nullable = false)
    private String fileNameOnDisk;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "VerificationToken", length = 6, nullable = false)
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
package Shop;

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
@IdClass(ImageAssetTag.Key.class)
public class ImageAssetTag {

    @Id
    @Column(name = "ImageAssetId", nullable = false)
    private int imageAssetId;

    @Id
    @Column(name = "TagId", nullable = false)
    private int tagId;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    public int getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }
    public int getTagId() { return tagId; }
    public void setTagId(int tagId) { this.tagId = tagId; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }

    public static class Key implements Serializable {
        private int imageAssetId;
        private int tagId;

        public Key() {
        }

        public int getImageAssetId() { return imageAssetId; }
        public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }
        public int getTagId() { return tagId; }
        public void setTagId(int tagId) { this.tagId = tagId; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof Key)) return false;
            Key k = (Key) o;
            return imageAssetId == k.imageAssetId && tagId == k.tagId;
        }

        @Override
        public int hashCode() {
            return Objects.hash(imageAssetId, tagId);
        }
    }
}
```

FILE: ImageAssetGroup.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "ImageAssetGroup", schema = "{{schema}}")
public class ImageAssetGroup {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ImageAssetGroupId", nullable = false)
    private int imageAssetGroupId;

    @Nationalized
    @Column(name = "GroupName", length = 64, nullable = false)
    private String groupName;

    @Column(name = "ParentImageAssetGroupId")
    private Integer parentImageAssetGroupId;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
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
package Shop;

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
@IdClass(ImageAssetGroupItem.Key.class)
public class ImageAssetGroupItem {

    @Id
    @Column(name = "ImageAssetId", nullable = false)
    private int imageAssetId;

    @Id
    @Column(name = "ImageAssetGroupId", nullable = false)
    private int imageAssetGroupId;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "Ordering", nullable = false)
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

    public static class Key implements Serializable {
        private int imageAssetId;
        private int imageAssetGroupId;

        public Key() {
        }

        public int getImageAssetId() { return imageAssetId; }
        public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }
        public int getImageAssetGroupId() { return imageAssetGroupId; }
        public void setImageAssetGroupId(int imageAssetGroupId) { this.imageAssetGroupId = imageAssetGroupId; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof Key)) return false;
            Key k = (Key) o;
            return imageAssetId == k.imageAssetId && imageAssetGroupId == k.imageAssetGroupId;
        }

        @Override
        public int hashCode() {
            return Objects.hash(imageAssetId, imageAssetGroupId);
        }
    }
}
```

FILE: PageDirectory.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.annotations.Nationalized;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "PageDirectory", schema = "{{schema}}")
public class PageDirectory {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryId", nullable = false)
    private int pageDirectoryId;

    @Column(name = "ParentPageDirectoryId")
    private Integer parentPageDirectoryId;

    @Nationalized
    @Column(name = "Name", length = 200)
    private String name;

    @Nationalized
    @Column(name = "UrlPath", length = 200, nullable = false)
    private String urlPath;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @Column(name = "AccessRuleViolationActionId")
    private Integer accessRuleViolationActionId;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "UserAreaCodeForSignInRedirect", length = 3)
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
    public Integer getAccessRuleViolationActionId() { return accessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(Integer accessRuleViolationActionId) { this.accessRuleViolationActionId = accessRuleViolationActionId; }
    public String getUserAreaCodeForSignInRedirect() { return userAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String userAreaCodeForSignInRedirect) { this.userAreaCodeForSignInRedirect = userAreaCodeForSignInRedirect; }
}
```

FILE: PageDirectoryClosure.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "PageDirectoryClosure", schema = "{{schema}}")
@IdClass(PageDirectoryClosure.Key.class)
public class PageDirectoryClosure {

    @Id
    @Column(name = "AncestorPageDirectoryId", nullable = false)
    private int ancestorPageDirectoryId;

    @Id
    @Column(name = "DescendantPageDirectoryId", nullable = false)
    private int descendantPageDirectoryId;

    @Column(name = "Distance", nullable = false)
    private int distance;

    public int getAncestorPageDirectoryId() { return ancestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int ancestorPageDirectoryId) { this.ancestorPageDirectoryId = ancestorPageDirectoryId; }
    public int getDescendantPageDirectoryId() { return descendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int descendantPageDirectoryId) { this.descendantPageDirectoryId = descendantPageDirectoryId; }
    public int getDistance() { return distance; }
    public void setDistance(int distance) { this.distance = distance; }

    public static class Key implements Serializable {
        private int ancestorPageDirectoryId;
        private int descendantPageDirectoryId;

        public Key() {
        }

        public int getAncestorPageDirectoryId() { return ancestorPageDirectoryId; }
        public void setAncestorPageDirectoryId(int ancestorPageDirectoryId) { this.ancestorPageDirectoryId = ancestorPageDirectoryId; }
        public int getDescendantPageDirectoryId() { return descendantPageDirectoryId; }
        public void setDescendantPageDirectoryId(int descendantPageDirectoryId) { this.descendantPageDirectoryId = descendantPageDirectoryId; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof Key)) return false;
            Key k = (Key) o;
            return ancestorPageDirectoryId == k.ancestorPageDirectoryId && descendantPageDirectoryId == k.descendantPageDirectoryId;
        }

        @Override
        public int hashCode() {
            return Objects.hash(ancestorPageDirectoryId, descendantPageDirectoryId);
        }
    }
}
```

FILE: PageDirectoryPath.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "PageDirectoryPath", schema = "{{schema}}")
public class PageDirectoryPath {

    @Id
    @Column(name = "PageDirectoryId", nullable = false)
    private int pageDirectoryId;

    @Nationalized
    @Column(name = "FullUrlPath", nullable = false)
    private String fullUrlPath;

    @Column(name = "Depth", nullable = false)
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
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "PageDirectoryLocale", schema = "{{schema}}")
public class PageDirectoryLocale {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryLocaleId", nullable = false)
    private int pageDirectoryLocaleId;

    @Column(name = "PageDirectoryId", nullable = false)
    private int pageDirectoryId;

    @Column(name = "LocaleId", nullable = false)
    private int localeId;

    @Nationalized
    @Column(name = "UrlPath", length = 64, nullable = false)
    private String urlPath;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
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
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "PageDirectoryAccessRule", schema = "{{schema}}")
public class PageDirectoryAccessRule {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryAccessRuleId", nullable = false)
    private int pageDirectoryAccessRuleId;

    @Column(name = "PageDirectoryId", nullable = false)
    private int pageDirectoryId;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "UserAreaCode", length = 3, nullable = false)
    private String userAreaCode;

    @Column(name = "RoleId")
    private Integer roleId;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @Column(name = "CreateDate", nullable = false)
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
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.annotations.Nationalized;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "PageTemplate", schema = "{{schema}}")
public class PageTemplate {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageTemplateId", nullable = false)
    private int pageTemplateId;

    @Nationalized
    @Column(name = "FileName", length = 100, nullable = false)
    private String fileName;

    @Nationalized
    @Column(name = "Description")
    private String description;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Nationalized
    @Column(name = "FullPath", length = 400, nullable = false)
    private String fullPath;

    @Nationalized
    @Column(name = "Name", length = 100, nullable = false)
    private String name;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "CustomEntityDefinitionCode", length = 6)
    private String customEntityDefinitionCode;

    @Nationalized
    @Column(name = "CustomEntityModelType", length = 400)
    private String customEntityModelType;

    @Column(name = "PageTypeId", nullable = false)
    private int pageTypeId;

    @Column(name = "IsArchived", nullable = false)
    private boolean isArchived;

    @Column(name = "UpdateDate", nullable = false)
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
    public boolean getIsArchived() { return isArchived; }
    public void setIsArchived(boolean isArchived) { this.isArchived = isArchived; }
    public LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
}
```

FILE: PageTemplateRegion.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "PageTemplateRegion", schema = "{{schema}}")
public class PageTemplateRegion {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageTemplateRegionId", nullable = false)
    private int pageTemplateRegionId;

    @Column(name = "PageTemplateId", nullable = false)
    private int pageTemplateId;

    @Nationalized
    @Column(name = "Name", length = 50, nullable = false)
    private String name;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "IsCustomEntityRegion", nullable = false)
    private boolean isCustomEntityRegion;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime updateDate;

    public int getPageTemplateRegionId() { return pageTemplateRegionId; }
    public void setPageTemplateRegionId(int pageTemplateRegionId) { this.pageTemplateRegionId = pageTemplateRegionId; }
    public int getPageTemplateId() { return pageTemplateId; }
    public void setPageTemplateId(int pageTemplateId) { this.pageTemplateId = pageTemplateId; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public boolean getIsCustomEntityRegion() { return isCustomEntityRegion; }
    public void setIsCustomEntityRegion(boolean isCustomEntityRegion) { this.isCustomEntityRegion = isCustomEntityRegion; }
    public LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
}
```

FILE: PageBlockType.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "PageBlockType", schema = "{{schema}}")
public class PageBlockType {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageBlockTypeId", nullable = false)
    private int pageBlockTypeId;

    @Nationalized
    @Column(name = "Name", length = 50, nullable = false)
    private String name;

    @Nationalized
    @Column(name = "Description")
    private String description;

    @Nationalized
    @Column(name = "FileName", length = 50, nullable = false)
    private String fileName;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "IsArchived", nullable = false)
    private boolean isArchived;

    @Column(name = "UpdateDate", nullable = false)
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
    public boolean getIsArchived() { return isArchived; }
    public void setIsArchived(boolean isArchived) { this.isArchived = isArchived; }
    public LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
}
```

FILE: PageBlockTypeTemplate.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "PageBlockTypeTemplate", schema = "{{schema}}")
public class PageBlockTypeTemplate {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageBlockTypeTemplateId", nullable = false)
    private int pageBlockTypeTemplateId;

    @Column(name = "PageBlockTypeId", nullable = false)
    private int pageBlockTypeId;

    @Nationalized
    @Column(name = "Name", length = 50, nullable = false)
    private String name;

    @Nationalized
    @Column(name = "FileName", length = 50, nullable = false)
    private String fileName;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Nationalized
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
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.annotations.Nationalized;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "Page", schema = "{{schema}}")
public class Page {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageId", nullable = false)
    private int pageId;

    @Column(name = "PageDirectoryId", nullable = false)
    private int pageDirectoryId;

    @Column(name = "LocaleId")
    private Integer localeId;

    @Nationalized
    @Column(name = "UrlPath", length = 200, nullable = false)
    private String urlPath;

    @Column(name = "PageTypeId", nullable = false)
    private int pageTypeId;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "CustomEntityDefinitionCode", length = 6)
    private String customEntityDefinitionCode;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "PublishStatusCode", length = 1, nullable = false)
    private String publishStatusCode;

    @Column(name = "PublishDate")
    private LocalDateTime publishDate;

    @Column(name = "AccessRuleViolationActionId", nullable = false)
    private int accessRuleViolationActionId;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "UserAreaCodeForSignInRedirect", length = 3)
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
package Shop;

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
@IdClass(PageTag.Key.class)
public class PageTag {

    @Id
    @Column(name = "PageId", nullable = false)
    private int pageId;

    @Id
    @Column(name = "TagId", nullable = false)
    private int tagId;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public int getTagId() { return tagId; }
    public void setTagId(int tagId) { this.tagId = tagId; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }

    public static class Key implements Serializable {
        private int pageId;
        private int tagId;

        public Key() {
        }

        public int getPageId() { return pageId; }
        public void setPageId(int pageId) { this.pageId = pageId; }
        public int getTagId() { return tagId; }
        public void setTagId(int tagId) { this.tagId = tagId; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof Key)) return false;
            Key k = (Key) o;
            return pageId == k.pageId && tagId == k.tagId;
        }

        @Override
        public int hashCode() {
            return Objects.hash(pageId, tagId);
        }
    }
}
```

FILE: PageGroup.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "PageGroup", schema = "{{schema}}")
public class PageGroup {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageGroupId", nullable = false)
    private int pageGroupId;

    @Nationalized
    @Column(name = "GroupName", length = 64, nullable = false)
    private String groupName;

    @Column(name = "ParentPageGroupId")
    private Integer parentGroupId;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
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
package Shop;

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
@IdClass(PageGroupItem.Key.class)
public class PageGroupItem {

    @Id
    @Column(name = "PageId", nullable = false)
    private int pageId;

    @Id
    @Column(name = "PageGroupId", nullable = false)
    private int pageGroupId;

    @Column(name = "Ordering", nullable = false)
    private int ordering;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @Column(name = "CreateDate", nullable = false)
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

    public static class Key implements Serializable {
        private int pageId;
        private int pageGroupId;

        public Key() {
        }

        public int getPageId() { return pageId; }
        public void setPageId(int pageId) { this.pageId = pageId; }
        public int getPageGroupId() { return pageGroupId; }
        public void setPageGroupId(int pageGroupId) { this.pageGroupId = pageGroupId; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof Key)) return false;
            Key k = (Key) o;
            return pageId == k.pageId && pageGroupId == k.pageGroupId;
        }

        @Override
        public int hashCode() {
            return Objects.hash(pageId, pageGroupId);
        }
    }
}
```

FILE: PageAccessRule.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "PageAccessRule", schema = "{{schema}}")
public class PageAccessRule {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageAccessRuleId", nullable = false)
    private int pageAccessRuleId;

    @Column(name = "PageId", nullable = false)
    private int pageId;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "UserAreaCode", length = 3, nullable = false)
    private String userAreaCode;

    @Column(name = "RoleId")
    private Integer roleId;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @Column(name = "CreateDate", nullable = false)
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
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "PageVersion", schema = "{{schema}}")
public class PageVersion {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageVersionId", nullable = false)
    private int pageVersionId;

    @Column(name = "PageId", nullable = false)
    private int pageId;

    @Column(name = "PageTemplateId", nullable = false)
    private int pageTemplateId;

    @Nationalized
    @Column(name = "Title", length = 300, nullable = false)
    private String title;

    @Nationalized
    @Column(name = "MetaDescription", length = 300)
    private String metaDescription;

    @Column(name = "WorkFlowStatusId", nullable = false)
    private int workFlowStatusId;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @Column(name = "ExcludeFromSitemap", nullable = false)
    private boolean excludeFromSitemap;

    @Nationalized
    @Column(name = "OpenGraphTitle", length = 300)
    private String openGraphTitle;

    @Nationalized
    @Column(name = "OpenGraphDescription")
    private String openGraphDescription;

    @Column(name = "OpenGraphImageId")
    private Integer openGraphImageId;

    @Column(name = "DisplayVersion", nullable = false)
    private int displayVersion;

    public int getPageVersionId() { return pageVersionId; }
    public void setPageVersionId(int pageVersionId) { this.pageVersionId = pageVersionId; }
    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public int getPageTemplateId() { return pageTemplateId; }
    public void setPageTemplateId(int pageTemplateId) { this.pageTemplateId = pageTemplateId; }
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
    public boolean getExcludeFromSitemap() { return excludeFromSitemap; }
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
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "PageVersionBlock", schema = "{{schema}}")
public class PageVersionBlock {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageVersionBlockId", nullable = false)
    private int pageVersionBlockId;

    @Column(name = "PageVersionId", nullable = false)
    private int pageVersionId;

    @Column(name = "PageTemplateRegionId", nullable = false)
    private int pageTemplateRegionId;

    @Column(name = "PageBlockTypeId", nullable = false)
    private int pageBlockTypeId;

    @Nationalized
    @Column(name = "SerializedData", nullable = false)
    private String serializedData;

    @Column(name = "Ordering", nullable = false)
    private int ordering;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @Column(name = "UpdateDate", nullable = false)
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
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "PagePublishStatusQuery", schema = "{{schema}}")
@IdClass(PagePublishStatusQuery.Key.class)
public class PagePublishStatusQuery {

    @Id
    @Column(name = "PageId", nullable = false)
    private int pageId;

    @Id
    @Column(name = "PublishStatusQueryId", nullable = false)
    private short publishStatusQueryId;

    @Column(name = "PageVersionId", nullable = false)
    private int pageVersionId;

    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public short getPublishStatusQueryId() { return publishStatusQueryId; }
    public void setPublishStatusQueryId(short publishStatusQueryId) { this.publishStatusQueryId = publishStatusQueryId; }
    public int getPageVersionId() { return pageVersionId; }
    public void setPageVersionId(int pageVersionId) { this.pageVersionId = pageVersionId; }

    public static class Key implements Serializable {
        private int pageId;
        private short publishStatusQueryId;

        public Key() {
        }

        public int getPageId() { return pageId; }
        public void setPageId(int pageId) { this.pageId = pageId; }
        public short getPublishStatusQueryId() { return publishStatusQueryId; }
        public void setPublishStatusQueryId(short publishStatusQueryId) { this.publishStatusQueryId = publishStatusQueryId; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof Key)) return false;
            Key k = (Key) o;
            return pageId == k.pageId && publishStatusQueryId == k.publishStatusQueryId;
        }

        @Override
        public int hashCode() {
            return Objects.hash(pageId, publishStatusQueryId);
        }
    }
}
```

FILE: GetUserByUniqueUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserByUniqueUsername {

    public static TypedQuery<User> getUserByUniqueUsername(EntityManager em, String userAreaCode, String uniqueUsername) {
        String jpql = "select u from User u where u.userAreaCode = :userAreaCode and u.isSystemAccount = false and u.deletedDate is null and u.deactivatedDate is null and u.uniqueUsername = :uniqueUsername";
        return em.createQuery(jpql, User.class)
                .setParameter("userAreaCode", userAreaCode)
                .setParameter("uniqueUsername", uniqueUsername)
                .setMaxResults(1);
    }
}
```

FILE: GetUserByUniqueUsername.jpql | JpqlQuery
```
select u from User u where u.userAreaCode = :userAreaCode and u.isSystemAccount = false and u.deletedDate is null and u.deactivatedDate is null and u.uniqueUsername = :uniqueUsername
```

FILE: GetAllActiveLocales.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllActiveLocales {

    public static TypedQuery<Locale> getAllActiveLocales(EntityManager em) {
        String jpql = "select l from Locale l where l.isActive = true order by l.localeName";
        return em.createQuery(jpql, Locale.class);
    }
}
```

FILE: GetAllActiveLocales.jpql | JpqlQuery
```
select l from Locale l where l.isActive = true order by l.localeName
```

FILE: GetAllPageBlockTypeSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageBlockTypeSummaries {

    public static TypedQuery<PageBlockType> getAllPageBlockTypeSummaries(EntityManager em) {
        String jpql = "select b from PageBlockType b where b.isArchived = false order by b.name";
        return em.createQuery(jpql, PageBlockType.class);
    }
}
```

FILE: GetAllPageBlockTypeSummaries.jpql | JpqlQuery
```
select b from PageBlockType b where b.isArchived = false order by b.name
```

FILE: GetAllPageDirectoryRoutes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageDirectoryRoutes {

    public static TypedQuery<PageDirectory> getAllPageDirectoryRoutes(EntityManager em) {
        String jpql = "select d from PageDirectory d";
        return em.createQuery(jpql, PageDirectory.class);
    }
}
```

FILE: GetAllPageDirectoryRoutes.jpql | JpqlQuery
```
select d from PageDirectory d
```

FILE: GetAllPageTemplateMicroSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageTemplateMicroSummaries {

    public static TypedQuery<PageTemplate> getAllPageTemplateMicroSummaries(EntityManager em) {
        String jpql = "select t from PageTemplate t where t.isArchived = false order by t.fileName";
        return em.createQuery(jpql, PageTemplate.class);
    }
}
```

FILE: GetAllPageTemplateMicroSummaries.jpql | JpqlQuery
```
select t from PageTemplate t where t.isArchived = false order by t.fileName
```

FILE: GetPageAccessRuleSetDetailsByPageId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageId {

    public static TypedQuery<Page> getPageAccessRuleSetDetailsByPageId(EntityManager em, int pageId) {
        String jpql = "select p from Page p where p.pageId = :pageId";
        return em.createQuery(jpql, Page.class)
                .setParameter("pageId", pageId);
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageId.jpql | JpqlQuery
```
select p from Page p where p.pageId = :pageId
```

FILE: GetInheritedPageAccessRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetInheritedPageAccessRules {

    public static TypedQuery<PageDirectoryClosure> getInheritedPageAccessRules(EntityManager em, int pageDirectoryId) {
        String jpql = "select c from PageDirectoryClosure c where c.descendantPageDirectoryId = :pageDirectoryId and exists (select r.pageDirectoryAccessRuleId from PageDirectoryAccessRule r where r.pageDirectoryId = c.ancestorPageDirectoryId) order by c.distance desc";
        return em.createQuery(jpql, PageDirectoryClosure.class)
                .setParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: GetInheritedPageAccessRules.jpql | JpqlQuery
```
select c from PageDirectoryClosure c where c.descendantPageDirectoryId = :pageDirectoryId and exists (select r.pageDirectoryAccessRuleId from PageDirectoryAccessRule r where r.pageDirectoryId = c.ancestorPageDirectoryId) order by c.distance desc
```

FILE: GetInheritedPageDirectoryAccessRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetInheritedPageDirectoryAccessRules {

    public static TypedQuery<PageDirectoryClosure> getInheritedPageDirectoryAccessRules(EntityManager em, int pageDirectoryId) {
        String jpql = "select c from PageDirectoryClosure c where c.descendantPageDirectoryId = :pageDirectoryId and c.ancestorPageDirectoryId <> c.descendantPageDirectoryId and exists (select r.pageDirectoryAccessRuleId from PageDirectoryAccessRule r where r.pageDirectoryId = c.ancestorPageDirectoryId) order by c.distance desc";
        return em.createQuery(jpql, PageDirectoryClosure.class)
                .setParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: GetInheritedPageDirectoryAccessRules.jpql | JpqlQuery
```
select c from PageDirectoryClosure c where c.descendantPageDirectoryId = :pageDirectoryId and c.ancestorPageDirectoryId <> c.descendantPageDirectoryId and exists (select r.pageDirectoryAccessRuleId from PageDirectoryAccessRule r where r.pageDirectoryId = c.ancestorPageDirectoryId) order by c.distance desc
```

FILE: GetPageDirectoryById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryById {

    public static TypedQuery<PageDirectory> getPageDirectoryById(EntityManager em, int pageDirectoryId) {
        String jpql = "select d from PageDirectory d where d.pageDirectoryId = :pageDirectoryId";
        return em.createQuery(jpql, PageDirectory.class)
                .setParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: GetPageDirectoryById.jpql | JpqlQuery
```
select d from PageDirectory d where d.pageDirectoryId = :pageDirectoryId
```

FILE: GetPageVersionById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionById {

    public static TypedQuery<PageVersion> getPageVersionById(EntityManager em, int id) {
        String jpql = "select v from PageVersion v, PageTemplate t where t.pageTemplateId = v.pageTemplateId and t.isArchived = false and v.pageId = :id order by (case when v.workFlowStatusId = :draftStatus then 1 else 0 end) desc, (case when v.workFlowStatusId = :publishedStatus then 1 else 0 end) desc, v.createDate desc";
        return em.createQuery(jpql, PageVersion.class)
                .setParameter("id", id)
                .setParameter("draftStatus", 1)
                .setParameter("publishedStatus", 2)
                .setMaxResults(1);
    }
}
```

FILE: GetPageVersionById.jpql | JpqlQuery
```
select v from PageVersion v, PageTemplate t where t.pageTemplateId = v.pageTemplateId and t.isArchived = false and v.pageId = :id order by (case when v.workFlowStatusId = :draftStatus then 1 else 0 end) desc, (case when v.workFlowStatusId = :publishedStatus then 1 else 0 end) desc, v.createDate desc
```

FILE: GetPageVersionSummariesByPageId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionSummariesByPageId {

    public static TypedQuery<PageVersion> getPageVersionSummariesByPageId(EntityManager em, int pageId) {
        String jpql = "select v from PageVersion v, PageTemplate t where t.pageTemplateId = v.pageTemplateId and t.isArchived = false and v.pageId = :pageId order by (case when v.workFlowStatusId = :draftStatus then 1 else 0 end) desc, v.createDate desc";
        return em.createQuery(jpql, PageVersion.class)
                .setParameter("pageId", pageId)
                .setParameter("draftStatus", 1);
    }
}
```

FILE: GetPageVersionSummariesByPageId.jpql | JpqlQuery
```
select v from PageVersion v, PageTemplate t where t.pageTemplateId = v.pageTemplateId and t.isArchived = false and v.pageId = :pageId order by (case when v.workFlowStatusId = :draftStatus then 1 else 0 end) desc, v.createDate desc
```

FILE: GetPageRenderSpecificVersion.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderSpecificVersion {

    public static TypedQuery<PageVersion> getPageRenderSpecificVersion(EntityManager em, int pageId, int pageVersionId) {
        String jpql = "select v from PageVersion v, PageTemplate t where t.pageTemplateId = v.pageTemplateId and t.isArchived = false and v.pageId = :pageId and v.pageVersionId = :pageVersionId";
        return em.createQuery(jpql, PageVersion.class)
                .setParameter("pageId", pageId)
                .setParameter("pageVersionId", pageVersionId)
                .setMaxResults(1);
    }
}
```

FILE: GetPageRenderSpecificVersion.jpql | JpqlQuery
```
select v from PageVersion v, PageTemplate t where t.pageTemplateId = v.pageTemplateId and t.isArchived = false and v.pageId = :pageId and v.pageVersionId = :pageVersionId
```

FILE: GetPageVersionBlocks.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionBlocks {

    public static TypedQuery<PageVersionBlock> getPageVersionBlocks(EntityManager em, int pageVersionId) {
        String jpql = "select b from PageVersionBlock b, PageBlockType t where t.pageBlockTypeId = b.pageBlockTypeId and t.isArchived = false and b.pageVersionId = :pageVersionId";
        return em.createQuery(jpql, PageVersionBlock.class)
                .setParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: GetPageVersionBlocks.jpql | JpqlQuery
```
select b from PageVersionBlock b, PageBlockType t where t.pageBlockTypeId = b.pageBlockTypeId and t.isArchived = false and b.pageVersionId = :pageVersionId
```

FILE: GetPageVersionBlockRenderDetailsById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockRenderDetailsById {

    public static Query getPageVersionBlockRenderDetailsById(EntityManager em, int pageVersionBlockId) {
        String jpql = "select b, t.fileName from PageVersionBlock b, PageBlockType t where t.pageBlockTypeId = b.pageBlockTypeId and t.isArchived = false and b.pageVersionBlockId = :pageVersionBlockId";
        return em.createQuery(jpql)
                .setParameter("pageVersionBlockId", pageVersionBlockId);
    }
}
```

FILE: GetPageVersionBlockRenderDetailsById.jpql | JpqlQuery
```
select b, t.fileName from PageVersionBlock b, PageBlockType t where t.pageBlockTypeId = b.pageBlockTypeId and t.isArchived = false and b.pageVersionBlockId = :pageVersionBlockId
```

FILE: GetOrderedPageVersionBlockIds.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetOrderedPageVersionBlockIds {

    public static Query getOrderedPageVersionBlockIds(EntityManager em, int pageVersionId, int pageTemplateRegionId) {
        String jpql = "select b.pageVersionBlockId from PageVersionBlock b, PageBlockType t where t.pageBlockTypeId = b.pageBlockTypeId and t.isArchived = false and b.pageVersionId = :pageVersionId and b.pageTemplateRegionId = :pageTemplateRegionId order by b.ordering";
        return em.createQuery(jpql)
                .setParameter("pageVersionId", pageVersionId)
                .setParameter("pageTemplateRegionId", pageTemplateRegionId);
    }
}
```

FILE: GetOrderedPageVersionBlockIds.jpql | JpqlQuery
```
select b.pageVersionBlockId from PageVersionBlock b, PageBlockType t where t.pageBlockTypeId = b.pageBlockTypeId and t.isArchived = false and b.pageVersionId = :pageVersionId and b.pageTemplateRegionId = :pageTemplateRegionId order by b.ordering
```

FILE: GetPageSummariesByIdRange.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetPageSummariesByIdRange {

    public static TypedQuery<Page> getPageSummariesByIdRange(EntityManager em, Collection<Integer> pageIds) {
        String jpql = "select p from PagePublishStatusQuery q, Page p, PageVersion v, PageTemplate t where p.pageId = q.pageId and v.pageVersionId = q.pageVersionId and t.pageTemplateId = v.pageTemplateId and t.isArchived = false and q.publishStatusQueryId = :latestPublishStatusQueryId and q.pageId in :pageIds";
        return em.createQuery(jpql, Page.class)
                .setParameter("latestPublishStatusQueryId", (short) 1)
                .setParameter("pageIds", pageIds);
    }
}
```

FILE: GetPageSummariesByIdRange.jpql | JpqlQuery
```
select p from PagePublishStatusQuery q, Page p, PageVersion v, PageTemplate t where p.pageId = q.pageId and v.pageVersionId = q.pageVersionId and t.pageTemplateId = v.pageTemplateId and t.isArchived = false and q.publishStatusQueryId = :latestPublishStatusQueryId and q.pageId in :pageIds
```

FILE: GetPageTemplateById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageTemplateById {

    public static TypedQuery<PageTemplate> getPageTemplateById(EntityManager em, int pageTemplateId) {
        String jpql = "select t from PageTemplate t where t.pageTemplateId = :pageTemplateId";
        return em.createQuery(jpql, PageTemplate.class)
                .setParameter("pageTemplateId", pageTemplateId);
    }
}
```

FILE: GetPageTemplateById.jpql | JpqlQuery
```
select t from PageTemplate t where t.pageTemplateId = :pageTemplateId
```

FILE: GetRoleCodes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetRoleCodes {

    public static Query getRoleCodes(EntityManager em) {
        String jpql = "select r.roleCode, r.roleId from Role r where r.roleCode is not null";
        return em.createQuery(jpql);
    }
}
```

FILE: GetRoleCodes.jpql | JpqlQuery
```
select r.roleCode, r.roleId from Role r where r.roleCode is not null
```

FILE: GetUpdateCurrentUserCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdateCurrentUserCommandById {

    public static Query getUpdateCurrentUserCommandById(EntityManager em, int userId) {
        String jpql = "select u.email, u.firstName, u.lastName from User u where u.isSystemAccount = false and u.deletedDate is null and u.deactivatedDate is null and u.userId = :userId";
        return em.createQuery(jpql)
                .setParameter("userId", userId);
    }
}
```

FILE: GetUpdateCurrentUserCommandById.jpql | JpqlQuery
```
select u.email, u.firstName, u.lastName from User u where u.isSystemAccount = false and u.deletedDate is null and u.deactivatedDate is null and u.userId = :userId
```

FILE: GetUpdatePageDraftVersionCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageDraftVersionCommandById {

    public static Query getUpdatePageDraftVersionCommandById(EntityManager em, int id) {
        String jpql = "select v.pageId, v.title, v.metaDescription, v.openGraphTitle, v.openGraphDescription, v.openGraphImageId, v.excludeFromSitemap from PageVersion v, PageTemplate t where t.pageTemplateId = v.pageTemplateId and t.isArchived = false and v.pageId = :id and v.workFlowStatusId = :draftStatus";
        return em.createQuery(jpql)
                .setParameter("id", id)
                .setParameter("draftStatus", 1);
    }
}
```

FILE: GetUpdatePageDraftVersionCommandById.jpql | JpqlQuery
```
select v.pageId, v.title, v.metaDescription, v.openGraphTitle, v.openGraphDescription, v.openGraphImageId, v.excludeFromSitemap from PageVersion v, PageTemplate t where t.pageTemplateId = v.pageTemplateId and t.isArchived = false and v.pageId = :id and v.workFlowStatusId = :draftStatus
```

FILE: GetUserById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserById {

    public static TypedQuery<User> getUserById(EntityManager em, int userId) {
        String jpql = "select u from User u where u.userId = :userId";
        return em.createQuery(jpql, User.class)
                .setParameter("userId", userId);
    }
}
```

FILE: GetUserById.jpql | JpqlQuery
```
select u from User u where u.userId = :userId
```

FILE: GetPageVersionEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageVersionEntityMicroSummariesByIdRange {

    public static Query getPageVersionEntityMicroSummariesByIdRange(EntityManager em, Collection<Integer> pageVersionIds) {
        String jpql = "select v.pageVersionId, v.pageId, v.title, case when (select count(q) from PagePublishStatusQuery q where q.pageVersionId = v.pageVersionId) = 0 then true else false end from PageVersion v where v.pageVersionId in :pageVersionIds";
        return em.createQuery(jpql)
                .setParameter("pageVersionIds", pageVersionIds);
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRange.jpql | JpqlQuery
```
select v.pageVersionId, v.pageId, v.title, case when (select count(q) from PagePublishStatusQuery q where q.pageVersionId = v.pageVersionId) = 0 then true else false end from PageVersion v where v.pageVersionId in :pageVersionIds
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageDirectoryEntityMicroSummariesByIdRange {

    public static Query getPageDirectoryEntityMicroSummariesByIdRange(EntityManager em, Collection<Integer> pageDirectoryIds) {
        String jpql = "select d.pageDirectoryId, coalesce(d.name, d.urlPath) from PageDirectory d where d.pageDirectoryId in :pageDirectoryIds";
        return em.createQuery(jpql)
                .setParameter("pageDirectoryIds", pageDirectoryIds);
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRange.jpql | JpqlQuery
```
select d.pageDirectoryId, coalesce(d.name, d.urlPath) from PageDirectory d where d.pageDirectoryId in :pageDirectoryIds
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package Shop is used for every Java file, as the form requires; the Cofoundry namespaces are not carried over. Schema placeholder {{schema}} is written as the schema of every @Table.",
    "Scope is partial: the answer translates all 29 entity classes with their mapping files folded into annotations, and 23 data-access queries. Not translated, and not written in the answer: GetPageRouteLookupQueryHandler, GetPageDirectoryTreeQueryHandler, GetAllPageGroupMicroSummariesQueryHandler, GetAllPageGroupSummariesQueryHandler, the else-branches of GetPageRenderDetailsByIdQueryHandler and GetPageRenderSummaryByIdQueryHandler and GetPageRenderDetailsByIdRangeQueryHandler (FilterByStatus picks its filter at run time, which the input does not give), GetPageRegionDetailsByPageVersionIdQueryHandler's region query (the input leaves it out and its text is incomplete), GetPageTemplateDetailsByIdQueryHandler's count (a scalar), the single-page detail queries that only add Include graphs, GetUserMicroSummaryByEmail/ByUsername, GetUserSummaryById, GetUserDetailsById, GetUpdateUserCommandById, ValidateUserAccountVerificationByEmail, and the write steps of AuthenticateUserCredentialsQueryHandler (rehash, logging). The 23 translated queries are listed by their file names; the others can follow the same pattern.",
    "No associations are mapped. Foreign-key columns are mapped as scalar fields, navigation properties, inverse collections and Include calls are not translated, and joins are written as theta joins in JPQL over the foreign-key columns. This gives the same inner-join rows where EF used required navigations.",
    "Composite keys use @IdClass with a nested public static class named Key inside each of the seven entities that have one (RolePermission, ImageAssetTag, ImageAssetGroupItem, PageDirectoryClosure, PageTag, PageGroupItem, PagePublishStatusQuery). Key fields have getters and setters. Nested classes keep one public top-level class per file.",
    "Column types: nvarchar columns use @Nationalized; char(n) columns use @JdbcTypeCode(SqlTypes.CHAR); binary(32) uses byte[] with SqlTypes.BINARY; varchar(50) is a plain String; datetime2 maps to java.time.LocalDateTime with the stored value unchanged (the EF IsUtc conversions are not reproduced); bit maps to boolean, or Boolean where the column is nullable (User.IsSystemAccount is nullable in the table although the input types it as bool); smallint maps to short; bigint maps to long.",
    "Identity columns use GenerationType.IDENTITY. PageDirectoryPath uses PageDirectoryId without generation, as the table has no identity.",
    "PageGroup keeps the corrected column ParentPageGroupId for its ParentGroupId field, as the input's PageGroupMap does.",
    "The value of WorkFlowStatus.Draft is assumed to be 1 and of WorkFlowStatus.Published to be 2; the input does not give the enum values. These are passed as parameters draftStatus and publishedStatus.",
    "The value of PublishStatusQuery.Latest is assumed to be 1 for GetPageSummariesByIdRange; the input does not give it.",
    "Triggers named in the mapping files, indexes, check constraints and the excluded foreign keys are not mapped. The CofoundryDbContext class and the persistence unit have no Java counterpart in the answer; no persistence.xml or configuration is provided, as the rules require.",
    "Query files: the class and the file name are the PascalCase name of the query, the method is the same name in camelCase, and the JPQL file carries the same statement as the string in the Java method. The JPQL statements are inlined in the Java methods, so the Java files do not read the JPQL files.",
    "Queries that EF returns as FirstOrDefault set setMaxResults(1). Other queries return TypedQuery or Query unexecuted; the caller runs them with getResultList or getSingleResult as the source's single or list call requires. Paged queries leave paging to the caller.",
    "Entities loaded by these queries are managed by the persistence context; the EF AsNoTracking calls have no direct equivalent in the answer and are left to the caller's session setup.",
    "Projections that EF built into DTOs (for example PageGroupMicroSummary, RootEntityMicroSummary, PageVersionRoute) are returned as Query with Object[] rows, because those DTO classes are not in the input. Reading the ShowInSiteMap value from ExcludeFromSitemap is left to the caller.",
    "RootEntityMicroSummary's EntityDefinitionCode and EntityDefinitionName come from an in-memory entity definition repository in the input, which is not translated; the queries return only database columns.",
    "No native SQL is used, so no SqlQuery file is produced."
  ]
}
```