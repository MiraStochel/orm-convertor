FILE: EmailDomain.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;
import java.time.LocalDateTime;

@Entity
@Table(name = "EmailDomain", schema = "{{schema}}")
public class EmailDomain {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "EmailDomainId")
    private int emailDomainId;

    @Column(name = "Name")
    private String name;

    @JdbcTypeCode(SqlTypes.BINARY)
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
package Shop;

import jakarta.persistence.*;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "UserArea", schema = "{{schema}}")
public class UserArea {
    @Id
    @JdbcTypeCode(SqlTypes.CHAR)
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

FILE: Role.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "Role", schema = "{{schema}}")
public class Role {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "RoleId")
    private int roleId;

    @Column(name = "Title")
    private String title;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "RoleCode")
    private String roleCode;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "UserAreaCode")
    private String userAreaCode;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea userArea;

    public int getRoleId() { return roleId; }
    public void setRoleId(int roleId) { this.roleId = roleId; }
    public String getTitle() { return title; }
    public void setTitle(String title) { this.title = title; }
    public String getRoleCode() { return roleCode; }
    public void setRoleCode(String roleCode) { this.roleCode = roleCode; }
    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
    public UserArea getUserArea() { return userArea; }
    public void setUserArea(UserArea userArea) { this.userArea = userArea; }
}
```

FILE: Permission.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "Permission", schema = "{{schema}}")
public class Permission {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PermissionId")
    private int permissionId;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "EntityDefinitionCode")
    private String entityDefinitionCode;

    @JdbcTypeCode(SqlTypes.CHAR)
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
package Shop;

import jakarta.persistence.*;

@Entity
@IdClass(RolePermissionKey.class)
@Table(name = "RolePermission", schema = "{{schema}}")
public class RolePermission {
    @Id
    @Column(name = "RoleId")
    private int roleId;

    @Id
    @Column(name = "PermissionId")
    private int permissionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role role;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PermissionId", insertable = false, updatable = false)
    private Permission permission;

    public int getRoleId() { return roleId; }
    public void setRoleId(int roleId) { this.roleId = roleId; }
    public int getPermissionId() { return permissionId; }
    public void setPermissionId(int permissionId) { this.permissionId = permissionId; }
    public Role getRole() { return role; }
    public void setRole(Role role) { this.role = role; }
    public Permission getPermission() { return permission; }
    public void setPermission(Permission permission) { this.permission = permission; }
}
```

FILE: RolePermissionKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class RolePermissionKey implements Serializable {
    private int roleId;
    private int permissionId;

    public RolePermissionKey() { }

    public RolePermissionKey(int roleId, int permissionId) {
        this.roleId = roleId;
        this.permissionId = permissionId;
    }

    public int getRoleId() { return roleId; }
    public void setRoleId(int roleId) { this.roleId = roleId; }
    public int getPermissionId() { return permissionId; }
    public void setPermissionId(int permissionId) { this.permissionId = permissionId; }

    @Override
    public boolean equals(Object o) {
        return o instanceof RolePermissionKey k && roleId == k.roleId && permissionId == k.permissionId;
    }

    @Override
    public int hashCode() { return Objects.hash(roleId, permissionId); }
}
```

FILE: Locale.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "Locale", schema = "{{schema}}")
public class Locale {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "LocaleId")
    private int localeId;

    @Column(name = "ParentLocaleId")
    private Integer parentLocaleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentLocaleId", insertable = false, updatable = false)
    private Locale parentLocale;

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
    public Locale getParentLocale() { return parentLocale; }
    public void setParentLocale(Locale parentLocale) { this.parentLocale = parentLocale; }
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
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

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

FILE: User.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;
import java.time.LocalDateTime;

@Entity
@Table(name = "User", schema = "{{schema}}")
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

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    @Column(name = "RoleId")
    private int roleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role role;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "UserAreaCode")
    private String userAreaCode;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea userArea;

    @Column(name = "PasswordHashVersion")
    private Integer passwordHashVersion;

    @Column(name = "IsSystemAccount")
    private boolean isSystemAccount;

    @Column(name = "EmailDomainId")
    private Integer emailDomainId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "EmailDomainId", insertable = false, updatable = false)
    private EmailDomain emailDomain;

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
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
    public int getRoleId() { return roleId; }
    public void setRoleId(int roleId) { this.roleId = roleId; }
    public Role getRole() { return role; }
    public void setRole(Role role) { this.role = role; }
    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
    public UserArea getUserArea() { return userArea; }
    public void setUserArea(UserArea userArea) { this.userArea = userArea; }
    public Integer getPasswordHashVersion() { return passwordHashVersion; }
    public void setPasswordHashVersion(Integer passwordHashVersion) { this.passwordHashVersion = passwordHashVersion; }
    public boolean isSystemAccount() { return isSystemAccount; }
    public void setSystemAccount(boolean isSystemAccount) { this.isSystemAccount = isSystemAccount; }
    public Integer getEmailDomainId() { return emailDomainId; }
    public void setEmailDomainId(Integer emailDomainId) { this.emailDomainId = emailDomainId; }
    public EmailDomain getEmailDomain() { return emailDomain; }
    public void setEmailDomain(EmailDomain emailDomain) { this.emailDomain = emailDomain; }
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

import jakarta.persistence.*;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;
import java.time.LocalDateTime;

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

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    @Column(name = "UpdateDate")
    private LocalDateTime updateDate;

    @Column(name = "ImageCropAnchorLocationId")
    private Integer defaultAnchorLocation;

    @Column(name = "UpdaterId")
    private int updaterId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UpdaterId", insertable = false, updatable = false)
    private User updater;

    @Column(name = "Title")
    private String title;

    @Column(name = "FileUpdateDate")
    private LocalDateTime fileUpdateDate;

    @JdbcTypeCode(SqlTypes.VARCHAR)
    @Column(name = "FileNameOnDisk")
    private String fileNameOnDisk;

    @JdbcTypeCode(SqlTypes.CHAR)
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
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
    public LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
    public Integer getDefaultAnchorLocation() { return defaultAnchorLocation; }
    public void setDefaultAnchorLocation(Integer defaultAnchorLocation) { this.defaultAnchorLocation = defaultAnchorLocation; }
    public int getUpdaterId() { return updaterId; }
    public void setUpdaterId(int updaterId) { this.updaterId = updaterId; }
    public User getUpdater() { return updater; }
    public void setUpdater(User updater) { this.updater = updater; }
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

FILE: ImageAssetGroup.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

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

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup parentImageAssetGroup;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @Column(name = "CreatorId")
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    public int getImageAssetGroupId() { return imageAssetGroupId; }
    public void setImageAssetGroupId(int imageAssetGroupId) { this.imageAssetGroupId = imageAssetGroupId; }
    public String getGroupName() { return groupName; }
    public void setGroupName(String groupName) { this.groupName = groupName; }
    public Integer getParentImageAssetGroupId() { return parentImageAssetGroupId; }
    public void setParentImageAssetGroupId(Integer parentImageAssetGroupId) { this.parentImageAssetGroupId = parentImageAssetGroupId; }
    public ImageAssetGroup getParentImageAssetGroup() { return parentImageAssetGroup; }
    public void setParentImageAssetGroup(ImageAssetGroup parentImageAssetGroup) { this.parentImageAssetGroup = parentImageAssetGroup; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
}
```

FILE: ImageAssetGroupItem.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@IdClass(ImageAssetGroupItemKey.class)
@Table(name = "ImageAssetGroupItem", schema = "{{schema}}")
public class ImageAssetGroupItem {
    @Id
    @Column(name = "ImageAssetId")
    private int imageAssetId;

    @Id
    @Column(name = "ImageAssetGroupId")
    private int imageAssetGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset imageAsset;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup imageAssetGroup;

    @Column(name = "Ordering")
    private int ordering;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @Column(name = "CreatorId")
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    public int getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }
    public int getImageAssetGroupId() { return imageAssetGroupId; }
    public void setImageAssetGroupId(int imageAssetGroupId) { this.imageAssetGroupId = imageAssetGroupId; }
    public ImageAsset getImageAsset() { return imageAsset; }
    public void setImageAsset(ImageAsset imageAsset) { this.imageAsset = imageAsset; }
    public ImageAssetGroup getImageAssetGroup() { return imageAssetGroup; }
    public void setImageAssetGroup(ImageAssetGroup imageAssetGroup) { this.imageAssetGroup = imageAssetGroup; }
    public int getOrdering() { return ordering; }
    public void setOrdering(int ordering) { this.ordering = ordering; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
}
```

FILE: ImageAssetGroupItemKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ImageAssetGroupItemKey implements Serializable {
    private int imageAssetId;
    private int imageAssetGroupId;

    public ImageAssetGroupItemKey() { }

    public ImageAssetGroupItemKey(int imageAssetId, int imageAssetGroupId) {
        this.imageAssetId = imageAssetId;
        this.imageAssetGroupId = imageAssetGroupId;
    }

    public int getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }
    public int getImageAssetGroupId() { return imageAssetGroupId; }
    public void setImageAssetGroupId(int imageAssetGroupId) { this.imageAssetGroupId = imageAssetGroupId; }

    @Override
    public boolean equals(Object o) {
        return o instanceof ImageAssetGroupItemKey k && imageAssetId == k.imageAssetId && imageAssetGroupId == k.imageAssetGroupId;
    }

    @Override
    public int hashCode() { return Objects.hash(imageAssetId, imageAssetGroupId); }
}
```

FILE: ImageAssetTag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@IdClass(ImageAssetTagKey.class)
@Table(name = "ImageAssetTag", schema = "{{schema}}")
public class ImageAssetTag {
    @Id
    @Column(name = "ImageAssetId")
    private int imageAssetId;

    @Id
    @Column(name = "TagId")
    private int tagId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset imageAsset;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag tag;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @Column(name = "CreatorId")
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    public int getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }
    public int getTagId() { return tagId; }
    public void setTagId(int tagId) { this.tagId = tagId; }
    public ImageAsset getImageAsset() { return imageAsset; }
    public void setImageAsset(ImageAsset imageAsset) { this.imageAsset = imageAsset; }
    public Tag getTag() { return tag; }
    public void setTag(Tag tag) { this.tag = tag; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
}
```

FILE: ImageAssetTagKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ImageAssetTagKey implements Serializable {
    private int imageAssetId;
    private int tagId;

    public ImageAssetTagKey() { }

    public ImageAssetTagKey(int imageAssetId, int tagId) {
        this.imageAssetId = imageAssetId;
        this.tagId = tagId;
    }

    public int getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }
    public int getTagId() { return tagId; }
    public void setTagId(int tagId) { this.tagId = tagId; }

    @Override
    public boolean equals(Object o) {
        return o instanceof ImageAssetTagKey k && imageAssetId == k.imageAssetId && tagId == k.tagId;
    }

    @Override
    public int hashCode() { return Objects.hash(imageAssetId, tagId); }
}
```

FILE: PageTemplate.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "PageTemplate", schema = "{{schema}}")
public class PageTemplate {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageTemplateId")
    private int pageTemplateId;

    @Column(name = "PageTypeId")
    private int pageTypeId;

    @Column(name = "FileName")
    private String fileName;

    @Column(name = "FullPath")
    private String fullPath;

    @Column(name = "Name")
    private String name;

    @Column(name = "Description")
    private String description;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "CustomEntityDefinitionCode")
    private String customEntityDefinitionCode;

    @Column(name = "CustomEntityModelType")
    private String customEntityModelType;

    @Column(name = "IsArchived")
    private boolean isArchived;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @Column(name = "UpdateDate")
    private LocalDateTime updateDate;

    @OneToMany(mappedBy = "pageTemplate")
    private Set<PageTemplateRegion> pageTemplateRegions = new HashSet<>();

    public int getPageTemplateId() { return pageTemplateId; }
    public void setPageTemplateId(int pageTemplateId) { this.pageTemplateId = pageTemplateId; }
    public int getPageTypeId() { return pageTypeId; }
    public void setPageTypeId(int pageTypeId) { this.pageTypeId = pageTypeId; }
    public String getFileName() { return fileName; }
    public void setFileName(String fileName) { this.fileName = fileName; }
    public String getFullPath() { return fullPath; }
    public void setFullPath(String fullPath) { this.fullPath = fullPath; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
    public String getCustomEntityDefinitionCode() { return customEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String customEntityDefinitionCode) { this.customEntityDefinitionCode = customEntityDefinitionCode; }
    public String getCustomEntityModelType() { return customEntityModelType; }
    public void setCustomEntityModelType(String customEntityModelType) { this.customEntityModelType = customEntityModelType; }
    public boolean isArchived() { return isArchived; }
    public void setArchived(boolean isArchived) { this.isArchived = isArchived; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
    public Set<PageTemplateRegion> getPageTemplateRegions() { return pageTemplateRegions; }
    public void setPageTemplateRegions(Set<PageTemplateRegion> pageTemplateRegions) { this.pageTemplateRegions = pageTemplateRegions; }
}
```

FILE: PageTemplateRegion.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageTemplateRegion", schema = "{{schema}}")
public class PageTemplateRegion {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageTemplateRegionId")
    private int pageTemplateRegionId;

    @Column(name = "PageTemplateId")
    private int pageTemplateId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate pageTemplate;

    @Column(name = "Name")
    private String name;

    @Column(name = "IsCustomEntityRegion")
    private boolean isCustomEntityRegion;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @Column(name = "UpdateDate")
    private LocalDateTime updateDate;

    public int getPageTemplateRegionId() { return pageTemplateRegionId; }
    public void setPageTemplateRegionId(int pageTemplateRegionId) { this.pageTemplateRegionId = pageTemplateRegionId; }
    public int getPageTemplateId() { return pageTemplateId; }
    public void setPageTemplateId(int pageTemplateId) { this.pageTemplateId = pageTemplateId; }
    public PageTemplate getPageTemplate() { return pageTemplate; }
    public void setPageTemplate(PageTemplate pageTemplate) { this.pageTemplate = pageTemplate; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public boolean isCustomEntityRegion() { return isCustomEntityRegion; }
    public void setCustomEntityRegion(boolean isCustomEntityRegion) { this.isCustomEntityRegion = isCustomEntityRegion; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
}
```

FILE: PageBlockType.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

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

    @OneToMany(mappedBy = "pageBlockType")
    private Set<PageBlockTypeTemplate> pageBlockTemplates = new HashSet<>();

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
    public Set<PageBlockTypeTemplate> getPageBlockTemplates() { return pageBlockTemplates; }
    public void setPageBlockTemplates(Set<PageBlockTypeTemplate> pageBlockTemplates) { this.pageBlockTemplates = pageBlockTemplates; }
}
```

FILE: PageBlockTypeTemplate.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageBlockTypeTemplate", schema = "{{schema}}")
public class PageBlockTypeTemplate {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageBlockTypeTemplateId")
    private int pageBlockTypeTemplateId;

    @Column(name = "PageBlockTypeId")
    private int pageBlockTypeId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType pageBlockType;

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
    public PageBlockType getPageBlockType() { return pageBlockType; }
    public void setPageBlockType(PageBlockType pageBlockType) { this.pageBlockType = pageBlockType; }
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

FILE: PageDirectory.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "PageDirectory", schema = "{{schema}}")
public class PageDirectory {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryId")
    private int pageDirectoryId;

    @Column(name = "ParentPageDirectoryId")
    private Integer parentPageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory parentPageDirectory;

    @Column(name = "Name")
    private String name;

    @Column(name = "UrlPath")
    private String urlPath;

    @Column(name = "AccessRuleViolationActionId")
    private int accessRuleViolationActionId;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "UserAreaCodeForSignInRedirect")
    private String userAreaCodeForSignInRedirect;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea userAreaForSignInRedirect;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @Column(name = "CreatorId")
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    @OneToMany(mappedBy = "pageDirectory")
    private Set<PageDirectoryAccessRule> accessRules = new HashSet<>();

    @OneToMany(mappedBy = "pageDirectory")
    private Set<PageDirectoryLocale> pageDirectoryLocales = new HashSet<>();

    @OneToOne(mappedBy = "pageDirectory")
    private PageDirectoryPath pageDirectoryPath;

    public int getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    public Integer getParentPageDirectoryId() { return parentPageDirectoryId; }
    public void setParentPageDirectoryId(Integer parentPageDirectoryId) { this.parentPageDirectoryId = parentPageDirectoryId; }
    public PageDirectory getParentPageDirectory() { return parentPageDirectory; }
    public void setParentPageDirectory(PageDirectory parentPageDirectory) { this.parentPageDirectory = parentPageDirectory; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getUrlPath() { return urlPath; }
    public void setUrlPath(String urlPath) { this.urlPath = urlPath; }
    public int getAccessRuleViolationActionId() { return accessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int accessRuleViolationActionId) { this.accessRuleViolationActionId = accessRuleViolationActionId; }
    public String getUserAreaCodeForSignInRedirect() { return userAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String userAreaCodeForSignInRedirect) { this.userAreaCodeForSignInRedirect = userAreaCodeForSignInRedirect; }
    public UserArea getUserAreaForSignInRedirect() { return userAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea userAreaForSignInRedirect) { this.userAreaForSignInRedirect = userAreaForSignInRedirect; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
    public Set<PageDirectoryAccessRule> getAccessRules() { return accessRules; }
    public void setAccessRules(Set<PageDirectoryAccessRule> accessRules) { this.accessRules = accessRules; }
    public Set<PageDirectoryLocale> getPageDirectoryLocales() { return pageDirectoryLocales; }
    public void setPageDirectoryLocales(Set<PageDirectoryLocale> pageDirectoryLocales) { this.pageDirectoryLocales = pageDirectoryLocales; }
    public PageDirectoryPath getPageDirectoryPath() { return pageDirectoryPath; }
    public void setPageDirectoryPath(PageDirectoryPath pageDirectoryPath) { this.pageDirectoryPath = pageDirectoryPath; }
}
```

FILE: PageDirectoryPath.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;

@Entity
@Table(name = "PageDirectoryPath", schema = "{{schema}}")
public class PageDirectoryPath {
    @Id
    @Column(name = "PageDirectoryId")
    private int pageDirectoryId;

    @OneToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory pageDirectory;

    @Column(name = "Depth")
    private int depth;

    @Column(name = "FullUrlPath")
    private String fullUrlPath;

    public int getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    public PageDirectory getPageDirectory() { return pageDirectory; }
    public void setPageDirectory(PageDirectory pageDirectory) { this.pageDirectory = pageDirectory; }
    public int getDepth() { return depth; }
    public void setDepth(int depth) { this.depth = depth; }
    public String getFullUrlPath() { return fullUrlPath; }
    public void setFullUrlPath(String fullUrlPath) { this.fullUrlPath = fullUrlPath; }
}
```

FILE: PageDirectoryClosure.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;

@Entity
@IdClass(PageDirectoryClosureKey.class)
@Table(name = "PageDirectoryClosure", schema = "{{schema}}")
public class PageDirectoryClosure {
    @Id
    @Column(name = "AncestorPageDirectoryId")
    private int ancestorPageDirectoryId;

    @Id
    @Column(name = "DescendantPageDirectoryId")
    private int descendantPageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "AncestorPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory ancestorPageDirectory;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "DescendantPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory descendantPageDirectory;

    @Column(name = "Distance")
    private int distance;

    public int getAncestorPageDirectoryId() { return ancestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int ancestorPageDirectoryId) { this.ancestorPageDirectoryId = ancestorPageDirectoryId; }
    public int getDescendantPageDirectoryId() { return descendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int descendantPageDirectoryId) { this.descendantPageDirectoryId = descendantPageDirectoryId; }
    public PageDirectory getAncestorPageDirectory() { return ancestorPageDirectory; }
    public void setAncestorPageDirectory(PageDirectory ancestorPageDirectory) { this.ancestorPageDirectory = ancestorPageDirectory; }
    public PageDirectory getDescendantPageDirectory() { return descendantPageDirectory; }
    public void setDescendantPageDirectory(PageDirectory descendantPageDirectory) { this.descendantPageDirectory = descendantPageDirectory; }
    public int getDistance() { return distance; }
    public void setDistance(int distance) { this.distance = distance; }
}
```

FILE: PageDirectoryClosureKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class PageDirectoryClosureKey implements Serializable {
    private int ancestorPageDirectoryId;
    private int descendantPageDirectoryId;

    public PageDirectoryClosureKey() { }

    public PageDirectoryClosureKey(int ancestorPageDirectoryId, int descendantPageDirectoryId) {
        this.ancestorPageDirectoryId = ancestorPageDirectoryId;
        this.descendantPageDirectoryId = descendantPageDirectoryId;
    }

    public int getAncestorPageDirectoryId() { return ancestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int ancestorPageDirectoryId) { this.ancestorPageDirectoryId = ancestorPageDirectoryId; }
    public int getDescendantPageDirectoryId() { return descendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int descendantPageDirectoryId) { this.descendantPageDirectoryId = descendantPageDirectoryId; }

    @Override
    public boolean equals(Object o) {
        return o instanceof PageDirectoryClosureKey k && ancestorPageDirectoryId == k.ancestorPageDirectoryId && descendantPageDirectoryId == k.descendantPageDirectoryId;
    }

    @Override
    public int hashCode() { return Objects.hash(ancestorPageDirectoryId, descendantPageDirectoryId); }
}
```

FILE: PageDirectoryLocale.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageDirectoryLocale", schema = "{{schema}}")
public class PageDirectoryLocale {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryLocaleId")
    private int pageDirectoryLocaleId;

    @Column(name = "PageDirectoryId")
    private int pageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory pageDirectory;

    @Column(name = "LocaleId")
    private int localeId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale locale;

    @Column(name = "UrlPath")
    private String urlPath;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @Column(name = "CreatorId")
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    public int getPageDirectoryLocaleId() { return pageDirectoryLocaleId; }
    public void setPageDirectoryLocaleId(int pageDirectoryLocaleId) { this.pageDirectoryLocaleId = pageDirectoryLocaleId; }
    public int getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    public PageDirectory getPageDirectory() { return pageDirectory; }
    public void setPageDirectory(PageDirectory pageDirectory) { this.pageDirectory = pageDirectory; }
    public int getLocaleId() { return localeId; }
    public void setLocaleId(int localeId) { this.localeId = localeId; }
    public Locale getLocale() { return locale; }
    public void setLocale(Locale locale) { this.locale = locale; }
    public String getUrlPath() { return urlPath; }
    public void setUrlPath(String urlPath) { this.urlPath = urlPath; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
}
```

FILE: PageDirectoryAccessRule.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageDirectoryAccessRule", schema = "{{schema}}")
public class PageDirectoryAccessRule {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryAccessRuleId")
    private int pageDirectoryAccessRuleId;

    @Column(name = "PageDirectoryId")
    private int pageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory pageDirectory;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "UserAreaCode")
    private String userAreaCode;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea userArea;

    @Column(name = "RoleId")
    private Integer roleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role role;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @Column(name = "CreatorId")
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    public int getPageDirectoryAccessRuleId() { return pageDirectoryAccessRuleId; }
    public void setPageDirectoryAccessRuleId(int pageDirectoryAccessRuleId) { this.pageDirectoryAccessRuleId = pageDirectoryAccessRuleId; }
    public int getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    public PageDirectory getPageDirectory() { return pageDirectory; }
    public void setPageDirectory(PageDirectory pageDirectory) { this.pageDirectory = pageDirectory; }
    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
    public UserArea getUserArea() { return userArea; }
    public void setUserArea(UserArea userArea) { this.userArea = userArea; }
    public Integer getRoleId() { return roleId; }
    public void setRoleId(Integer roleId) { this.roleId = roleId; }
    public Role getRole() { return role; }
    public void setRole(Role role) { this.role = role; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
}
```

FILE: Page.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Page", schema = "{{schema}}")
public class Page {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageId")
    private int pageId;

    @Column(name = "PageDirectoryId")
    private int pageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory pageDirectory;

    @Column(name = "LocaleId")
    private Integer localeId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale locale;

    @Column(name = "UrlPath")
    private String urlPath;

    @Column(name = "PageTypeId")
    private int pageTypeId;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @Column(name = "CreatorId")
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "CustomEntityDefinitionCode")
    private String customEntityDefinitionCode;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "PublishStatusCode")
    private String publishStatusCode;

    @Column(name = "PublishDate")
    private LocalDateTime publishDate;

    @Column(name = "AccessRuleViolationActionId")
    private int accessRuleViolationActionId;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "UserAreaCodeForSignInRedirect")
    private String userAreaCodeForSignInRedirect;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea userAreaForSignInRedirect;

    @Column(name = "LastPublishDate")
    private LocalDateTime lastPublishDate;

    @OneToMany(mappedBy = "page")
    private Set<PageAccessRule> accessRules = new HashSet<>();

    @OneToMany(mappedBy = "page")
    private Set<PageTag> pageTags = new HashSet<>();

    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public int getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    public PageDirectory getPageDirectory() { return pageDirectory; }
    public void setPageDirectory(PageDirectory pageDirectory) { this.pageDirectory = pageDirectory; }
    public Integer getLocaleId() { return localeId; }
    public void setLocaleId(Integer localeId) { this.localeId = localeId; }
    public Locale getLocale() { return locale; }
    public void setLocale(Locale locale) { this.locale = locale; }
    public String getUrlPath() { return urlPath; }
    public void setUrlPath(String urlPath) { this.urlPath = urlPath; }
    public int getPageTypeId() { return pageTypeId; }
    public void setPageTypeId(int pageTypeId) { this.pageTypeId = pageTypeId; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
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
    public UserArea getUserAreaForSignInRedirect() { return userAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea userAreaForSignInRedirect) { this.userAreaForSignInRedirect = userAreaForSignInRedirect; }
    public LocalDateTime getLastPublishDate() { return lastPublishDate; }
    public void setLastPublishDate(LocalDateTime lastPublishDate) { this.lastPublishDate = lastPublishDate; }
    public Set<PageAccessRule> getAccessRules() { return accessRules; }
    public void setAccessRules(Set<PageAccessRule> accessRules) { this.accessRules = accessRules; }
    public Set<PageTag> getPageTags() { return pageTags; }
    public void setPageTags(Set<PageTag> pageTags) { this.pageTags = pageTags; }
}
```

FILE: PageAccessRule.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageAccessRule", schema = "{{schema}}")
public class PageAccessRule {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageAccessRuleId")
    private int pageAccessRuleId;

    @Column(name = "PageId")
    private int pageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page page;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "UserAreaCode")
    private String userAreaCode;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea userArea;

    @Column(name = "RoleId")
    private Integer roleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role role;

    @Column(name = "CreatorId")
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    public int getPageAccessRuleId() { return pageAccessRuleId; }
    public void setPageAccessRuleId(int pageAccessRuleId) { this.pageAccessRuleId = pageAccessRuleId; }
    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public Page getPage() { return page; }
    public void setPage(Page page) { this.page = page; }
    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
    public UserArea getUserArea() { return userArea; }
    public void setUserArea(UserArea userArea) { this.userArea = userArea; }
    public Integer getRoleId() { return roleId; }
    public void setRoleId(Integer roleId) { this.roleId = roleId; }
    public Role getRole() { return role; }
    public void setRole(Role role) { this.role = role; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
}
```

FILE: PageTag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@IdClass(PageTagKey.class)
@Table(name = "PageTag", schema = "{{schema}}")
public class PageTag {
    @Id
    @Column(name = "PageId")
    private int pageId;

    @Id
    @Column(name = "TagId")
    private int tagId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page page;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag tag;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @Column(name = "CreatorId")
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public int getTagId() { return tagId; }
    public void setTagId(int tagId) { this.tagId = tagId; }
    public Page getPage() { return page; }
    public void setPage(Page page) { this.page = page; }
    public Tag getTag() { return tag; }
    public void setTag(Tag tag) { this.tag = tag; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
}
```

FILE: PageTagKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class PageTagKey implements Serializable {
    private int pageId;
    private int tagId;

    public PageTagKey() { }

    public PageTagKey(int pageId, int tagId) {
        this.pageId = pageId;
        this.tagId = tagId;
    }

    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public int getTagId() { return tagId; }
    public void setTagId(int tagId) { this.tagId = tagId; }

    @Override
    public boolean equals(Object o) {
        return o instanceof PageTagKey k && pageId == k.pageId && tagId == k.tagId;
    }

    @Override
    public int hashCode() { return Objects.hash(pageId, tagId); }
}
```

FILE: PageGroup.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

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

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentPageGroupId", insertable = false, updatable = false)
    private PageGroup parentPageGroup;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @Column(name = "CreatorId")
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    public int getPageGroupId() { return pageGroupId; }
    public void setPageGroupId(int pageGroupId) { this.pageGroupId = pageGroupId; }
    public String getGroupName() { return groupName; }
    public void setGroupName(String groupName) { this.groupName = groupName; }
    public Integer getParentGroupId() { return parentGroupId; }
    public void setParentGroupId(Integer parentGroupId) { this.parentGroupId = parentGroupId; }
    public PageGroup getParentPageGroup() { return parentPageGroup; }
    public void setParentPageGroup(PageGroup parentPageGroup) { this.parentPageGroup = parentPageGroup; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
}
```

FILE: PageGroupItem.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@IdClass(PageGroupItemKey.class)
@Table(name = "PageGroupItem", schema = "{{schema}}")
public class PageGroupItem {
    @Id
    @Column(name = "PageId")
    private int pageId;

    @Id
    @Column(name = "PageGroupId")
    private int pageGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page page;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageGroupId", insertable = false, updatable = false)
    private PageGroup pageGroup;

    @Column(name = "Ordering")
    private int ordering;

    @Column(name = "CreatorId")
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public int getPageGroupId() { return pageGroupId; }
    public void setPageGroupId(int pageGroupId) { this.pageGroupId = pageGroupId; }
    public Page getPage() { return page; }
    public void setPage(Page page) { this.page = page; }
    public PageGroup getPageGroup() { return pageGroup; }
    public void setPageGroup(PageGroup pageGroup) { this.pageGroup = pageGroup; }
    public int getOrdering() { return ordering; }
    public void setOrdering(int ordering) { this.ordering = ordering; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
}
```

FILE: PageGroupItemKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class PageGroupItemKey implements Serializable {
    private int pageId;
    private int pageGroupId;

    public PageGroupItemKey() { }

    public PageGroupItemKey(int pageId, int pageGroupId) {
        this.pageId = pageId;
        this.pageGroupId = pageGroupId;
    }

    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public int getPageGroupId() { return pageGroupId; }
    public void setPageGroupId(int pageGroupId) { this.pageGroupId = pageGroupId; }

    @Override
    public boolean equals(Object o) {
        return o instanceof PageGroupItemKey k && pageId == k.pageId && pageGroupId == k.pageGroupId;
    }

    @Override
    public int hashCode() { return Objects.hash(pageId, pageGroupId); }
}
```

FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;

@Entity
@IdClass(PagePublishStatusQueryKey.class)
@Table(name = "PagePublishStatusQuery", schema = "{{schema}}")
public class PagePublishStatusQuery {
    @Id
    @Column(name = "PageId")
    private int pageId;

    @Id
    @Column(name = "PublishStatusQueryId")
    private short publishStatusQueryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page page;

    @Column(name = "PageVersionId")
    private int pageVersionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion pageVersion;

    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public short getPublishStatusQueryId() { return publishStatusQueryId; }
    public void setPublishStatusQueryId(short publishStatusQueryId) { this.publishStatusQueryId = publishStatusQueryId; }
    public Page getPage() { return page; }
    public void setPage(Page page) { this.page = page; }
    public int getPageVersionId() { return pageVersionId; }
    public void setPageVersionId(int pageVersionId) { this.pageVersionId = pageVersionId; }
    public PageVersion getPageVersion() { return pageVersion; }
    public void setPageVersion(PageVersion pageVersion) { this.pageVersion = pageVersion; }
}
```

FILE: PagePublishStatusQueryKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class PagePublishStatusQueryKey implements Serializable {
    private int pageId;
    private short publishStatusQueryId;

    public PagePublishStatusQueryKey() { }

    public PagePublishStatusQueryKey(int pageId, short publishStatusQueryId) {
        this.pageId = pageId;
        this.publishStatusQueryId = publishStatusQueryId;
    }

    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public short getPublishStatusQueryId() { return publishStatusQueryId; }
    public void setPublishStatusQueryId(short publishStatusQueryId) { this.publishStatusQueryId = publishStatusQueryId; }

    @Override
    public boolean equals(Object o) {
        return o instanceof PagePublishStatusQueryKey k && pageId == k.pageId && publishStatusQueryId == k.publishStatusQueryId;
    }

    @Override
    public int hashCode() { return Objects.hash(pageId, publishStatusQueryId); }
}
```

FILE: PageVersion.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageVersion", schema = "{{schema}}")
public class PageVersion {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageVersionId")
    private int pageVersionId;

    @Column(name = "PageId")
    private int pageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page page;

    @Column(name = "PageTemplateId")
    private int pageTemplateId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate pageTemplate;

    @Column(name = "DisplayVersion")
    private int displayVersion;

    @Column(name = "Title")
    private String title;

    @Column(name = "MetaDescription")
    private String metaDescription;

    @Column(name = "WorkFlowStatusId")
    private int workFlowStatusId;

    @Column(name = "ExcludeFromSitemap")
    private boolean excludeFromSitemap;

    @Column(name = "OpenGraphTitle")
    private String openGraphTitle;

    @Column(name = "OpenGraphDescription")
    private String openGraphDescription;

    @Column(name = "OpenGraphImageId")
    private Integer openGraphImageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "OpenGraphImageId", insertable = false, updatable = false)
    private ImageAsset openGraphImageAsset;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @Column(name = "CreatorId")
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    public int getPageVersionId() { return pageVersionId; }
    public void setPageVersionId(int pageVersionId) { this.pageVersionId = pageVersionId; }
    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public Page getPage() { return page; }
    public void setPage(Page page) { this.page = page; }
    public int getPageTemplateId() { return pageTemplateId; }
    public void setPageTemplateId(int pageTemplateId) { this.pageTemplateId = pageTemplateId; }
    public PageTemplate getPageTemplate() { return pageTemplate; }
    public void setPageTemplate(PageTemplate pageTemplate) { this.pageTemplate = pageTemplate; }
    public int getDisplayVersion() { return displayVersion; }
    public void setDisplayVersion(int displayVersion) { this.displayVersion = displayVersion; }
    public String getTitle() { return title; }
    public void setTitle(String title) { this.title = title; }
    public String getMetaDescription() { return metaDescription; }
    public void setMetaDescription(String metaDescription) { this.metaDescription = metaDescription; }
    public int getWorkFlowStatusId() { return workFlowStatusId; }
    public void setWorkFlowStatusId(int workFlowStatusId) { this.workFlowStatusId = workFlowStatusId; }
    public boolean isExcludeFromSitemap() { return excludeFromSitemap; }
    public void setExcludeFromSitemap(boolean excludeFromSitemap) { this.excludeFromSitemap = excludeFromSitemap; }
    public String getOpenGraphTitle() { return openGraphTitle; }
    public void setOpenGraphTitle(String openGraphTitle) { this.openGraphTitle = openGraphTitle; }
    public String getOpenGraphDescription() { return openGraphDescription; }
    public void setOpenGraphDescription(String openGraphDescription) { this.openGraphDescription = openGraphDescription; }
    public Integer getOpenGraphImageId() { return openGraphImageId; }
    public void setOpenGraphImageId(Integer openGraphImageId) { this.openGraphImageId = openGraphImageId; }
    public ImageAsset getOpenGraphImageAsset() { return openGraphImageAsset; }
    public void setOpenGraphImageAsset(ImageAsset openGraphImageAsset) { this.openGraphImageAsset = openGraphImageAsset; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
}
```

FILE: PageVersionBlock.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageVersionBlock", schema = "{{schema}}")
public class PageVersionBlock {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageVersionBlockId")
    private int pageVersionBlockId;

    @Column(name = "PageVersionId")
    private int pageVersionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion pageVersion;

    @Column(name = "PageTemplateRegionId")
    private int pageTemplateRegionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageTemplateRegionId", insertable = false, updatable = false)
    private PageTemplateRegion pageTemplateRegion;

    @Column(name = "PageBlockTypeId")
    private int pageBlockTypeId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType pageBlockType;

    @Column(name = "SerializedData")
    private String serializedData;

    @Column(name = "Ordering")
    private int ordering;

    @Column(name = "PageBlockTypeTemplateId")
    private Integer pageBlockTypeTemplateId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeTemplateId", insertable = false, updatable = false)
    private PageBlockTypeTemplate pageBlockTypeTemplate;

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @Column(name = "CreatorId")
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    @Column(name = "UpdateDate")
    private LocalDateTime updateDate;

    public int getPageVersionBlockId() { return pageVersionBlockId; }
    public void setPageVersionBlockId(int pageVersionBlockId) { this.pageVersionBlockId = pageVersionBlockId; }
    public int getPageVersionId() { return pageVersionId; }
    public void setPageVersionId(int pageVersionId) { this.pageVersionId = pageVersionId; }
    public PageVersion getPageVersion() { return pageVersion; }
    public void setPageVersion(PageVersion pageVersion) { this.pageVersion = pageVersion; }
    public int getPageTemplateRegionId() { return pageTemplateRegionId; }
    public void setPageTemplateRegionId(int pageTemplateRegionId) { this.pageTemplateRegionId = pageTemplateRegionId; }
    public PageTemplateRegion getPageTemplateRegion() { return pageTemplateRegion; }
    public void setPageTemplateRegion(PageTemplateRegion pageTemplateRegion) { this.pageTemplateRegion = pageTemplateRegion; }
    public int getPageBlockTypeId() { return pageBlockTypeId; }
    public void setPageBlockTypeId(int pageBlockTypeId) { this.pageBlockTypeId = pageBlockTypeId; }
    public PageBlockType getPageBlockType() { return pageBlockType; }
    public void setPageBlockType(PageBlockType pageBlockType) { this.pageBlockType = pageBlockType; }
    public String getSerializedData() { return serializedData; }
    public void setSerializedData(String serializedData) { this.serializedData = serializedData; }
    public int getOrdering() { return ordering; }
    public void setOrdering(int ordering) { this.ordering = ordering; }
    public Integer getPageBlockTypeTemplateId() { return pageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(Integer pageBlockTypeTemplateId) { this.pageBlockTypeTemplateId = pageBlockTypeTemplateId; }
    public PageBlockTypeTemplate getPageBlockTypeTemplate() { return pageBlockTypeTemplate; }
    public void setPageBlockTypeTemplate(PageBlockTypeTemplate pageBlockTypeTemplate) { this.pageBlockTypeTemplate = pageBlockTypeTemplate; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
    public LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
}
```

FILE: GetUserByUserAreaAndUniqueUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserByUserAreaAndUniqueUsername {
    public static TypedQuery<User> GetUserByUserAreaAndUniqueUsername(EntityManager em, String userAreaCode, String uniqueUsername) {
        String jpql = "select u from User u where u.userAreaCode = :userAreaCode and u.isSystemAccount = false and u.deletedDate is null and u.deactivatedDate is null and u.uniqueUsername = :uniqueUsername";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("userAreaCode", userAreaCode);
        query.setParameter("uniqueUsername", uniqueUsername);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: GetUserByUserAreaAndUniqueUsername.jpql | JpqlQuery
```text
select u from User u where u.userAreaCode = :userAreaCode and u.isSystemAccount = false and u.deletedDate is null and u.deactivatedDate is null and u.uniqueUsername = :uniqueUsername
```

FILE: GetAllActiveLocales.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllActiveLocales {
    public static TypedQuery<Locale> GetAllActiveLocales(EntityManager em) {
        String jpql = "select l from Locale l where l.isActive = true order by l.localeName";
        return em.createQuery(jpql, Locale.class);
    }
}
```

FILE: GetAllActiveLocales.jpql | JpqlQuery
```text
select l from Locale l where l.isActive = true order by l.localeName
```

FILE: GetAllPageBlockTypeSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageBlockTypeSummaries {
    public static TypedQuery<PageBlockType> GetAllPageBlockTypeSummaries(EntityManager em) {
        String jpql = "select t from PageBlockType t left join fetch t.pageBlockTemplates where t.isArchived = false order by t.name";
        return em.createQuery(jpql, PageBlockType.class);
    }
}
```

FILE: GetAllPageBlockTypeSummaries.jpql | JpqlQuery
```text
select t from PageBlockType t left join fetch t.pageBlockTemplates where t.isArchived = false order by t.name
```

FILE: GetAllPageDirectoryRoutes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageDirectoryRoutes {
    public static TypedQuery<PageDirectory> GetAllPageDirectoryRoutes(EntityManager em) {
        String jpql = "select d from PageDirectory d left join fetch d.accessRules left join fetch d.pageDirectoryLocales";
        return em.createQuery(jpql, PageDirectory.class);
    }
}
```

FILE: GetAllPageDirectoryRoutes.jpql | JpqlQuery
```text
select d from PageDirectory d left join fetch d.accessRules left join fetch d.pageDirectoryLocales
```

FILE: GetAllPageGroupMicroSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupMicroSummaries {
    public static Query GetAllPageGroupMicroSummaries(EntityManager em) {
        String jpql = "select g.groupName, g.pageGroupId, g.parentGroupId from PageGroup g order by g.groupName";
        return em.createQuery(jpql);
    }
}
```

FILE: GetAllPageGroupMicroSummaries.jpql | JpqlQuery
```text
select g.groupName, g.pageGroupId, g.parentGroupId from PageGroup g order by g.groupName
```

FILE: GetAllPageGroupSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupSummaries {
    public static Query GetAllPageGroupSummaries(EntityManager em) {
        String jpql = "select g, g.creator, (select count(i) from PageGroupItem i where i.pageGroup = g) from PageGroup g order by g.groupName";
        return em.createQuery(jpql);
    }
}
```

FILE: GetAllPageGroupSummaries.jpql | JpqlQuery
```text
select g, g.creator, (select count(i) from PageGroupItem i where i.pageGroup = g) from PageGroup g order by g.groupName
```

FILE: GetAllPageTemplateMicroSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageTemplateMicroSummaries {
    public static TypedQuery<PageTemplate> GetAllPageTemplateMicroSummaries(EntityManager em) {
        String jpql = "select t from PageTemplate t where t.isArchived = false order by t.fileName";
        return em.createQuery(jpql, PageTemplate.class);
    }
}
```

FILE: GetAllPageTemplateMicroSummaries.jpql | JpqlQuery
```text
select t from PageTemplate t where t.isArchived = false order by t.fileName
```

FILE: GetPageAccessRuleSetDetailsByPageId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageId {
    public static TypedQuery<Page> GetPageAccessRuleSetDetailsByPageId(EntityManager em, int pageId) {
        String jpql = "select p from Page p left join fetch p.accessRules where p.pageId = :pageId";
        TypedQuery<Page> query = em.createQuery(jpql, Page.class);
        query.setParameter("pageId", pageId);
        return query;
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageId.jpql | JpqlQuery
```text
select p from Page p left join fetch p.accessRules where p.pageId = :pageId
```

FILE: GetInheritedPageAccessRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetInheritedPageAccessRules {
    public static TypedQuery<PageDirectoryClosure> GetInheritedPageAccessRules(EntityManager em, int pageDirectoryId) {
        String jpql = "select c from PageDirectoryClosure c join fetch c.ancestorPageDirectory a left join fetch a.accessRules left join fetch a.pageDirectoryPath where c.descendantPageDirectoryId = :pageDirectoryId and exists (select r.pageDirectoryAccessRuleId from PageDirectoryAccessRule r where r.pageDirectoryId = c.ancestorPageDirectoryId) order by c.distance desc";
        TypedQuery<PageDirectoryClosure> query = em.createQuery(jpql, PageDirectoryClosure.class);
        query.setParameter("pageDirectoryId", pageDirectoryId);
        return query;
    }
}
```

FILE: GetInheritedPageAccessRules.jpql | JpqlQuery
```text
select c from PageDirectoryClosure c join fetch c.ancestorPageDirectory a left join fetch a.accessRules left join fetch a.pageDirectoryPath where c.descendantPageDirectoryId = :pageDirectoryId and exists (select r.pageDirectoryAccessRuleId from PageDirectoryAccessRule r where r.pageDirectoryId = c.ancestorPageDirectoryId) order by c.distance desc
```

FILE: GetPageVersionDetailsByPageId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionDetailsByPageId {
    public static TypedQuery<PageVersion> GetPageVersionDetailsByPageId(EntityManager em, int id) {
        String jpql = "select v from PageVersion v join fetch v.creator join fetch v.pageTemplate t join fetch v.page p join fetch p.creator left join fetch p.pageTags pt left join fetch pt.tag left join fetch v.openGraphImageAsset og left join fetch og.creator where t.isArchived = false and v.pageId = :id order by case when v.workFlowStatusId = 1 then 1 else 0 end desc, case when v.workFlowStatusId = 2 then 1 else 0 end desc, v.createDate desc";
        TypedQuery<PageVersion> query = em.createQuery(jpql, PageVersion.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetPageVersionDetailsByPageId.jpql | JpqlQuery
```text
select v from PageVersion v join fetch v.creator join fetch v.pageTemplate t join fetch v.page p join fetch p.creator left join fetch p.pageTags pt left join fetch pt.tag left join fetch v.openGraphImageAsset og left join fetch og.creator where t.isArchived = false and v.pageId = :id order by case when v.workFlowStatusId = 1 then 1 else 0 end desc, case when v.workFlowStatusId = 2 then 1 else 0 end desc, v.createDate desc
```

FILE: GetPageRegionsByPageVersionId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRegionsByPageVersionId {
    public static Query GetPageRegionsByPageVersionId(EntityManager em, int pageVersionId) {
        String jpql = "select r.pageTemplateRegionId, r.name from PageVersion v join v.pageTemplate t join t.pageTemplateRegions r where t.isArchived = false and v.pageVersionId = :pageVersionId and r.isCustomEntityRegion = false order by r.updateDate";
        Query query = em.createQuery(jpql);
        query.setParameter("pageVersionId", pageVersionId);
        return query;
    }
}
```

FILE: GetPageRegionsByPageVersionId.jpql | JpqlQuery
```text
select r.pageTemplateRegionId, r.name from PageVersion v join v.pageTemplate t join t.pageTemplateRegions r where t.isArchived = false and v.pageVersionId = :pageVersionId and r.isCustomEntityRegion = false order by r.updateDate
```

FILE: GetPageVersionBlocksByPageVersionId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionBlocksByPageVersionId {
    public static TypedQuery<PageVersionBlock> GetPageVersionBlocksByPageVersionId(EntityManager em, int pageVersionId) {
        String jpql = "select b from PageVersionBlock b where b.pageBlockType.isArchived = false and b.pageVersionId = :pageVersionId";
        TypedQuery<PageVersionBlock> query = em.createQuery(jpql, PageVersionBlock.class);
        query.setParameter("pageVersionId", pageVersionId);
        return query;
    }
}
```

FILE: GetPageVersionBlocksByPageVersionId.jpql | JpqlQuery
```text
select b from PageVersionBlock b where b.pageBlockType.isArchived = false and b.pageVersionId = :pageVersionId
```

FILE: GetPageVersionForRender.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionForRender {
    public static TypedQuery<PageVersion> GetPageVersionForRender(EntityManager em, int pageId, int pageVersionId) {
        String jpql = "select v from PageVersion v join fetch v.page left join fetch v.openGraphImageAsset join fetch v.pageTemplate t left join fetch t.pageTemplateRegions where t.isArchived = false and v.pageId = :pageId and v.pageVersionId = :pageVersionId";
        TypedQuery<PageVersion> query = em.createQuery(jpql, PageVersion.class);
        query.setParameter("pageId", pageId);
        query.setParameter("pageVersionId", pageVersionId);
        return query;
    }
}
```

FILE: GetPageVersionForRender.jpql | JpqlQuery
```text
select v from PageVersion v join fetch v.page left join fetch v.openGraphImageAsset join fetch v.pageTemplate t left join fetch t.pageTemplateRegions where t.isArchived = false and v.pageId = :pageId and v.pageVersionId = :pageVersionId
```

FILE: GetPageVersionForRenderSummary.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionForRenderSummary {
    public static TypedQuery<PageVersion> GetPageVersionForRenderSummary(EntityManager em, int pageId, int pageVersionId) {
        String jpql = "select v from PageVersion v left join fetch v.openGraphImageAsset join v.pageTemplate t where t.isArchived = false and v.pageId = :pageId and v.pageVersionId = :pageVersionId";
        TypedQuery<PageVersion> query = em.createQuery(jpql, PageVersion.class);
        query.setParameter("pageId", pageId);
        query.setParameter("pageVersionId", pageVersionId);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: GetPageVersionForRenderSummary.jpql | JpqlQuery
```text
select v from PageVersion v left join fetch v.openGraphImageAsset join v.pageTemplate t where t.isArchived = false and v.pageId = :pageId and v.pageVersionId = :pageVersionId
```

FILE: GetPagesWithAccessRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPagesWithAccessRules {
    public static TypedQuery<Page> GetPagesWithAccessRules(EntityManager em) {
        String jpql = "select p from Page p left join fetch p.accessRules";
        return em.createQuery(jpql, Page.class);
    }
}
```

FILE: GetPagesWithAccessRules.jpql | JpqlQuery
```text
select p from Page p left join fetch p.accessRules
```

FILE: GetActivePageVersionRows.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetActivePageVersionRows {
    public static Query GetActivePageVersionRows(EntityManager em) {
        String jpql = "select v.pageId, v.pageVersionId, v.title, v.workFlowStatusId, v.createDate, v.excludeFromSitemap, v.pageTemplateId from PageVersion v join v.pageTemplate t where t.isArchived = false";
        return em.createQuery(jpql);
    }
}
```

FILE: GetActivePageVersionRows.jpql | JpqlQuery
```text
select v.pageId, v.pageVersionId, v.title, v.workFlowStatusId, v.createDate, v.excludeFromSitemap, v.pageTemplateId from PageVersion v join v.pageTemplate t where t.isArchived = false
```

FILE: GetActivePageTemplateRegionFlags.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetActivePageTemplateRegionFlags {
    public static Query GetActivePageTemplateRegionFlags(EntityManager em) {
        String jpql = "select t.pageTemplateId, case when exists (select r.pageTemplateRegionId from PageTemplateRegion r where r.pageTemplateId = t.pageTemplateId and r.isCustomEntityRegion = false) then true else false end, case when exists (select r.pageTemplateRegionId from PageTemplateRegion r where r.pageTemplateId = t.pageTemplateId and r.isCustomEntityRegion = true) then true else false end from PageTemplate t where t.isArchived = false";
        return em.createQuery(jpql);
    }
}
```

FILE: GetActivePageTemplateRegionFlags.jpql | JpqlQuery
```text
select t.pageTemplateId, case when exists (select r.pageTemplateRegionId from PageTemplateRegion r where r.pageTemplateId = t.pageTemplateId and r.isCustomEntityRegion = false) then true else false end, case when exists (select r.pageTemplateRegionId from PageTemplateRegion r where r.pageTemplateId = t.pageTemplateId and r.isCustomEntityRegion = true) then true else false end from PageTemplate t where t.isArchived = false
```

FILE: GetAllPageAccessRulesOrdered.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageAccessRulesOrdered {
    public static TypedQuery<PageAccessRule> GetAllPageAccessRulesOrdered(EntityManager em) {
        String jpql = "select r from PageAccessRule r order by r.userAreaCode, r.roleId";
        return em.createQuery(jpql, PageAccessRule.class);
    }
}
```

FILE: GetAllPageAccessRulesOrdered.jpql | JpqlQuery
```text
select r from PageAccessRule r order by r.userAreaCode, r.roleId
```

FILE: GetLatestPagesByIdRange.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetLatestPagesByIdRange {
    public static TypedQuery<Page> GetLatestPagesByIdRange(EntityManager em, Collection<Integer> pageIds) {
        String jpql = "select pg from PagePublishStatusQuery q join q.page pg join fetch pg.creator join q.pageVersion v join v.pageTemplate t where q.publishStatusQueryId = 1 and t.isArchived = false and pg.pageId in :pageIds";
        TypedQuery<Page> query = em.createQuery(jpql, Page.class);
        query.setParameter("pageIds", pageIds);
        return query;
    }
}
```

FILE: GetLatestPagesByIdRange.jpql | JpqlQuery
```text
select pg from PagePublishStatusQuery q join q.page pg join fetch pg.creator join q.pageVersion v join v.pageTemplate t where q.publishStatusQueryId = 1 and t.isArchived = false and pg.pageId in :pageIds
```

FILE: GetPageTemplateWithRegionsById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageTemplateWithRegionsById {
    public static TypedQuery<PageTemplate> GetPageTemplateWithRegionsById(EntityManager em, int pageTemplateId) {
        String jpql = "select t from PageTemplate t left join fetch t.pageTemplateRegions where t.pageTemplateId = :pageTemplateId";
        TypedQuery<PageTemplate> query = em.createQuery(jpql, PageTemplate.class);
        query.setParameter("pageTemplateId", pageTemplateId);
        return query;
    }
}
```

FILE: GetPageTemplateWithRegionsById.jpql | JpqlQuery
```text
select t from PageTemplate t left join fetch t.pageTemplateRegions where t.pageTemplateId = :pageTemplateId
```

FILE: CountPagesByTemplateId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CountPagesByTemplateId {
    public static TypedQuery<Long> CountPagesByTemplateId(EntityManager em, int pageTemplateId) {
        String jpql = "select count(distinct v.pageId) from PageVersion v where v.pageTemplateId = :pageTemplateId";
        TypedQuery<Long> query = em.createQuery(jpql, Long.class);
        query.setParameter("pageTemplateId", pageTemplateId);
        return query;
    }
}
```

FILE: CountPagesByTemplateId.jpql | JpqlQuery
```text
select count(distinct v.pageId) from PageVersion v where v.pageTemplateId = :pageTemplateId
```

FILE: GetPageVersionBlockWithBlockTypeFileName.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockWithBlockTypeFileName {
    public static Query GetPageVersionBlockWithBlockTypeFileName(EntityManager em, int pageVersionBlockId) {
        String jpql = "select b, b.pageBlockType.fileName from PageVersionBlock b where b.pageBlockType.isArchived = false and b.pageVersionBlockId = :pageVersionBlockId";
        Query query = em.createQuery(jpql);
        query.setParameter("pageVersionBlockId", pageVersionBlockId);
        return query;
    }
}
```

FILE: GetPageVersionBlockWithBlockTypeFileName.jpql | JpqlQuery
```text
select b, b.pageBlockType.fileName from PageVersionBlock b where b.pageBlockType.isArchived = false and b.pageVersionBlockId = :pageVersionBlockId
```

FILE: GetOrderedPageVersionBlockIds.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrderedPageVersionBlockIds {
    public static TypedQuery<Integer> GetOrderedPageVersionBlockIds(EntityManager em, int pageVersionId, int pageTemplateRegionId) {
        String jpql = "select b.pageVersionBlockId from PageVersionBlock b where b.pageBlockType.isArchived = false and b.pageVersionId = :pageVersionId and b.pageTemplateRegionId = :pageTemplateRegionId order by b.ordering";
        TypedQuery<Integer> query = em.createQuery(jpql, Integer.class);
        query.setParameter("pageVersionId", pageVersionId);
        query.setParameter("pageTemplateRegionId", pageTemplateRegionId);
        return query;
    }
}
```

FILE: GetOrderedPageVersionBlockIds.jpql | JpqlQuery
```text
select b.pageVersionBlockId from PageVersionBlock b where b.pageBlockType.isArchived = false and b.pageVersionId = :pageVersionId and b.pageTemplateRegionId = :pageTemplateRegionId order by b.ordering
```

FILE: GetPageVersionBlockEntityMicroSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageVersionBlockEntityMicroSummaries {
    public static Query GetPageVersionBlockEntityMicroSummaries(EntityManager em, Collection<Integer> pageVersionBlockIds) {
        String jpql = "select b.pageVersionBlockId, b.pageVersion.pageId, b.pageVersion.title, case when not exists (select q.pageId from PagePublishStatusQuery q where q.pageVersionId = b.pageVersionId) then true else false end from PageVersionBlock b where b.pageBlockType.isArchived = false and b.pageVersionBlockId in :pageVersionBlockIds";
        Query query = em.createQuery(jpql);
        query.setParameter("pageVersionBlockIds", pageVersionBlockIds);
        return query;
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummaries.jpql | JpqlQuery
```text
select b.pageVersionBlockId, b.pageVersion.pageId, b.pageVersion.title, case when not exists (select q.pageId from PagePublishStatusQuery q where q.pageVersionId = b.pageVersionId) then true else false end from PageVersionBlock b where b.pageBlockType.isArchived = false and b.pageVersionBlockId in :pageVersionBlockIds
```

FILE: GetPageVersionEntityMicroSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageVersionEntityMicroSummaries {
    public static Query GetPageVersionEntityMicroSummaries(EntityManager em, Collection<Integer> pageVersionIds) {
        String jpql = "select v.pageVersionId, v.pageId, v.title, case when not exists (select q.pageId from PagePublishStatusQuery q where q.pageVersionId = v.pageVersionId) then true else false end from PageVersion v where v.pageVersionId in :pageVersionIds";
        Query query = em.createQuery(jpql);
        query.setParameter("pageVersionIds", pageVersionIds);
        return query;
    }
}
```

FILE: GetPageVersionEntityMicroSummaries.jpql | JpqlQuery
```text
select v.pageVersionId, v.pageId, v.title, case when not exists (select q.pageId from PagePublishStatusQuery q where q.pageVersionId = v.pageVersionId) then true else false end from PageVersion v where v.pageVersionId in :pageVersionIds
```

FILE: GetPageVersionSummariesByPageId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionSummariesByPageId {
    public static TypedQuery<PageVersion> GetPageVersionSummariesByPageId(EntityManager em, int pageId) {
        String jpql = "select v from PageVersion v join fetch v.creator join fetch v.pageTemplate t left join fetch v.openGraphImageAsset where t.isArchived = false and v.pageId = :pageId order by case when v.workFlowStatusId = 1 then 1 else 0 end desc, v.createDate desc";
        TypedQuery<PageVersion> query = em.createQuery(jpql, PageVersion.class);
        query.setParameter("pageId", pageId);
        return query;
    }
}
```

FILE: GetPageVersionSummariesByPageId.jpql | JpqlQuery
```text
select v from PageVersion v join fetch v.creator join fetch v.pageTemplate t left join fetch v.openGraphImageAsset where t.isArchived = false and v.pageId = :pageId order by case when v.workFlowStatusId = 1 then 1 else 0 end desc, v.createDate desc
```

FILE: GetRoleCodeIds.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetRoleCodeIds {
    public static Query GetRoleCodeIds(EntityManager em) {
        String jpql = "select r.roleCode, r.roleId from Role r where r.roleCode is not null";
        return em.createQuery(jpql);
    }
}
```

FILE: GetRoleCodeIds.jpql | JpqlQuery
```text
select r.roleCode, r.roleId from Role r where r.roleCode is not null
```

FILE: GetUpdateCurrentUserCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdateCurrentUserCommandById {
    public static Query GetUpdateCurrentUserCommandById(EntityManager em, int userId) {
        String jpql = "select u.email, u.firstName, u.lastName from User u where u.isSystemAccount = false and u.deletedDate is null and u.deactivatedDate is null and u.userId = :userId";
        Query query = em.createQuery(jpql);
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: GetUpdateCurrentUserCommandById.jpql | JpqlQuery
```text
select u.email, u.firstName, u.lastName from User u where u.isSystemAccount = false and u.deletedDate is null and u.deactivatedDate is null and u.userId = :userId
```

FILE: GetUpdatePageAccessRuleSetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageAccessRuleSetById {
    public static TypedQuery<Page> GetUpdatePageAccessRuleSetById(EntityManager em, int id) {
        String jpql = "select p from Page p left join fetch p.accessRules where p.pageId = :id";
        TypedQuery<Page> query = em.createQuery(jpql, Page.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetUpdatePageAccessRuleSetById.jpql | JpqlQuery
```text
select p from Page p left join fetch p.accessRules where p.pageId = :id
```

FILE: GetUpdatePageCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageCommandById {
    public static TypedQuery<Page> GetUpdatePageCommandById(EntityManager em, int id) {
        String jpql = "select p from Page p left join fetch p.pageTags pt left join fetch pt.tag where p.pageId = :id";
        TypedQuery<Page> query = em.createQuery(jpql, Page.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetUpdatePageCommandById.jpql | JpqlQuery
```text
select p from Page p left join fetch p.pageTags pt left join fetch pt.tag where p.pageId = :id
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryId {
    public static TypedQuery<PageDirectory> GetPageDirectoryAccessDetailsByPageDirectoryId(EntityManager em, int pageDirectoryId) {
        String jpql = "select d from PageDirectory d left join fetch d.accessRules where d.pageDirectoryId = :pageDirectoryId";
        TypedQuery<PageDirectory> query = em.createQuery(jpql, PageDirectory.class);
        query.setParameter("pageDirectoryId", pageDirectoryId);
        return query;
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId.jpql | JpqlQuery
```text
select d from PageDirectory d left join fetch d.accessRules where d.pageDirectoryId = :pageDirectoryId
```

FILE: GetUpdatePageDirectoryAccessRuleSetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryAccessRuleSetById {
    public static TypedQuery<PageDirectory> GetUpdatePageDirectoryAccessRuleSetById(EntityManager em, int id) {
        String jpql = "select d from PageDirectory d left join fetch d.accessRules where d.pageDirectoryId = :id";
        TypedQuery<PageDirectory> query = em.createQuery(jpql, PageDirectory.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetById.jpql | JpqlQuery
```text
select d from PageDirectory d left join fetch d.accessRules where d.pageDirectoryId = :id
```

FILE: GetUpdatePageDirectoryById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryById {
    public static TypedQuery<PageDirectory> GetUpdatePageDirectoryById(EntityManager em, int id) {
        String jpql = "select d from PageDirectory d where d.pageDirectoryId = :id";
        TypedQuery<PageDirectory> query = em.createQuery(jpql, PageDirectory.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetUpdatePageDirectoryById.jpql | JpqlQuery
```text
select d from PageDirectory d where d.pageDirectoryId = :id
```

FILE: GetInheritedPageDirectoryAccessRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetInheritedPageDirectoryAccessRules {
    public static TypedQuery<PageDirectoryClosure> GetInheritedPageDirectoryAccessRules(EntityManager em, int pageDirectoryId) {
        String jpql = "select c from PageDirectoryClosure c join fetch c.ancestorPageDirectory a left join fetch a.accessRules left join fetch a.pageDirectoryPath where c.descendantPageDirectoryId = :pageDirectoryId and c.ancestorPageDirectoryId <> c.descendantPageDirectoryId and exists (select r.pageDirectoryAccessRuleId from PageDirectoryAccessRule r where r.pageDirectoryId = c.ancestorPageDirectoryId) order by c.distance desc";
        TypedQuery<PageDirectoryClosure> query = em.createQuery(jpql, PageDirectoryClosure.class);
        query.setParameter("pageDirectoryId", pageDirectoryId);
        return query;
    }
}
```

FILE: GetInheritedPageDirectoryAccessRules.jpql | JpqlQuery
```text
select c from PageDirectoryClosure c join fetch c.ancestorPageDirectory a left join fetch a.accessRules left join fetch a.pageDirectoryPath where c.descendantPageDirectoryId = :pageDirectoryId and c.ancestorPageDirectoryId <> c.descendantPageDirectoryId and exists (select r.pageDirectoryAccessRuleId from PageDirectoryAccessRule r where r.pageDirectoryId = c.ancestorPageDirectoryId) order by c.distance desc
```

FILE: GetPageDirectoryEntityMicroSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageDirectoryEntityMicroSummaries {
    public static Query GetPageDirectoryEntityMicroSummaries(EntityManager em, Collection<Integer> pageDirectoryIds) {
        String jpql = "select d.pageDirectoryId, coalesce(d.name, d.urlPath) from PageDirectory d where d.pageDirectoryId in :pageDirectoryIds";
        Query query = em.createQuery(jpql);
        query.setParameter("pageDirectoryIds", pageDirectoryIds);
        return query;
    }
}
```

FILE: GetPageDirectoryEntityMicroSummaries.jpql | JpqlQuery
```text
select d.pageDirectoryId, coalesce(d.name, d.urlPath) from PageDirectory d where d.pageDirectoryId in :pageDirectoryIds
```

FILE: GetPageDirectoryTree.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageDirectoryTree {
    public static Query GetPageDirectoryTree(EntityManager em) {
        String jpql = "select d, (select count(p) from Page p where p.pageDirectoryId = d.pageDirectoryId) from PageDirectory d join fetch d.creator";
        return em.createQuery(jpql);
    }
}
```

FILE: GetPageDirectoryTree.jpql | JpqlQuery
```text
select d, (select count(p) from Page p where p.pageDirectoryId = d.pageDirectoryId) from PageDirectory d join fetch d.creator
```

FILE: GetUpdatePageDraftVersionById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageDraftVersionById {
    public static Query GetUpdatePageDraftVersionById(EntityManager em, int id) {
        String jpql = "select v.metaDescription, v.openGraphDescription, v.openGraphImageId, v.openGraphTitle, v.pageId, v.excludeFromSitemap, v.title from PageVersion v join v.pageTemplate t where t.isArchived = false and v.pageId = :id and v.workFlowStatusId = 1";
        Query query = em.createQuery(jpql);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetUpdatePageDraftVersionById.jpql | JpqlQuery
```text
select v.metaDescription, v.openGraphDescription, v.openGraphImageId, v.openGraphTitle, v.pageId, v.excludeFromSitemap, v.title from PageVersion v join v.pageTemplate t where t.isArchived = false and v.pageId = :id and v.workFlowStatusId = 1
```

FILE: GetUpdatePageVersionBlockById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageVersionBlockById {
    public static Query GetUpdatePageVersionBlockById(EntityManager em, int id) {
        String jpql = "select b, b.pageBlockType.fileName from PageVersionBlock b where b.pageVersionBlockId = :id";
        Query query = em.createQuery(jpql);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetUpdatePageVersionBlockById.jpql | JpqlQuery
```text
select b, b.pageBlockType.fileName from PageVersionBlock b where b.pageVersionBlockId = :id
```

FILE: GetPageVersionBlocksByPageVersionIds.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetPageVersionBlocksByPageVersionIds {
    public static TypedQuery<PageVersionBlock> GetPageVersionBlocksByPageVersionIds(EntityManager em, Collection<Integer> versionIds) {
        String jpql = "select b from PageVersionBlock b where b.pageBlockType.isArchived = false and b.pageVersionId in :versionIds";
        TypedQuery<PageVersionBlock> query = em.createQuery(jpql, PageVersionBlock.class);
        query.setParameter("versionIds", versionIds);
        return query;
    }
}
```

FILE: GetPageVersionBlocksByPageVersionIds.jpql | JpqlQuery
```text
select b from PageVersionBlock b where b.pageBlockType.isArchived = false and b.pageVersionId in :versionIds
```

FILE: GetUserDetailsById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserDetailsById {
    public static TypedQuery<User> GetUserDetailsById(EntityManager em, int userId) {
        String jpql = "select u from User u left join fetch u.creator left join fetch u.role where u.userId = :userId";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: GetUserDetailsById.jpql | JpqlQuery
```text
select u from User u left join fetch u.creator left join fetch u.role where u.userId = :userId
```

FILE: GetUserMicroSummaryByEmail.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByEmail {
    public static TypedQuery<User> GetUserMicroSummaryByEmail(EntityManager em, String userAreaCode, String email) {
        String jpql = "select u from User u where u.userAreaCode = :userAreaCode and u.email = :email";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("userAreaCode", userAreaCode);
        query.setParameter("email", email);
        return query;
    }
}
```

FILE: GetUserMicroSummaryByEmail.jpql | JpqlQuery
```text
select u from User u where u.userAreaCode = :userAreaCode and u.email = :email
```

FILE: GetUserMicroSummaryById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryById {
    public static TypedQuery<User> GetUserMicroSummaryById(EntityManager em, int userId) {
        String jpql = "select u from User u where u.userId = :userId";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: GetUserMicroSummaryById.jpql | JpqlQuery
```text
select u from User u where u.userId = :userId
```

FILE: GetUserMicroSummaryByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByUsername {
    public static TypedQuery<User> GetUserMicroSummaryByUsername(EntityManager em, String userAreaCode, String uniqueUsername) {
        String jpql = "select u from User u where u.userAreaCode = :userAreaCode and u.uniqueUsername = :uniqueUsername";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("userAreaCode", userAreaCode);
        query.setParameter("uniqueUsername", uniqueUsername);
        return query;
    }
}
```

FILE: GetUserMicroSummaryByUsername.jpql | JpqlQuery
```text
select u from User u where u.userAreaCode = :userAreaCode and u.uniqueUsername = :uniqueUsername
```

FILE: GetUserSummaryById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserSummaryById {
    public static TypedQuery<User> GetUserSummaryById(EntityManager em, int userId) {
        String jpql = "select u from User u left join fetch u.role left join fetch u.creator where u.userId = :userId";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: GetUserSummaryById.jpql | JpqlQuery
```text
select u from User u left join fetch u.role left join fetch u.creator where u.userId = :userId
```

FILE: GetUpdateUserCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdateUserCommandById {
    public static TypedQuery<User> GetUpdateUserCommandById(EntityManager em, int id) {
        String jpql = "select u from User u where u.deletedDate is null and u.isSystemAccount = false and u.userId = :id";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetUpdateUserCommandById.jpql | JpqlQuery
```text
select u from User u where u.deletedDate is null and u.isSystemAccount = false and u.userId = :id
```

FILE: GetUserEmailById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserEmailById {
    public static TypedQuery<String> GetUserEmailById(EntityManager em, int userId) {
        String jpql = "select u.email from User u where u.userId = :userId";
        TypedQuery<String> query = em.createQuery(jpql, String.class);
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: GetUserEmailById.jpql | JpqlQuery
```text
select u.email from User u where u.userId = :userId
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not stated anywhere in this conversation and I cannot verify it",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every table of the excerpt is mapped by one entity class in package Shop, with @Table(schema = \"{{schema}}\"); 29 entities and 7 @IdClass key classes (RolePermissionKey, ImageAssetGroupItemKey, ImageAssetTagKey, PageDirectoryClosureKey, PageGroupItemKey, PageTagKey, PagePublishStatusQueryKey).",
    "The EF configuration classes (*Map.cs) and CofoundryDbContext.cs are not translated as files of their own; their column, key, relation and trigger-free table settings are carried by annotations on the entities, and the default schema by the schema attribute of @Table. Trigger declarations (HasTrigger) have no JPA counterpart and are not mapped; the triggers remain in the database.",
    "No persistence.xml, configuration or connection string is produced, as required.",
    "EF DateTime properties mapped to datetime2 columns are translated as java.time.LocalDateTime, not Instant or OffsetDateTime, because the values are stored as datetime2 and the UTC conversion of IsUtc() is not reproduced by the mapping.",
    "char(n) columns are mapped with @JdbcTypeCode(SqlTypes.CHAR) and the varchar(50) column FileNameOnDisk with SqlTypes.VARCHAR, so parameters bind with the column type; binary(32) NameHash is mapped with SqlTypes.BINARY.",
    "Foreign-key columns appear twice: as a writable scalar field (the EF FK property) and as a read-only LAZY @ManyToOne with insertable=false and updatable=false (the EF navigation). Inverse collections are mapped only where a translated query uses them (PageBlockType.pageBlockTemplates, PageDirectory.accessRules, PageDirectory.pageDirectoryLocales, PageDirectory.pageDirectoryPath, PageTemplate.pageTemplateRegions, Page.accessRules, Page.pageTags); the other EF collections and the navigations to entities outside the excerpt are omitted.",
    "The navigations to entities outside the excerpt (CustomEntityDefinition, EntityDefinition, PageType, PublishStatus, PublishStatusQuery, WorkFlowStatus, ImageCropAnchorLocation) are not mapped; their columns stay as scalar fields.",
    "ImageAsset.Updater in the input reads nameof(Creator) in its exception text; this is an input typo and is not carried over. The field DefaultAnchorLocation (typed int? in the excerpt) is mapped to the column ImageCropAnchorLocationId.",
    "PageGroup.parentGroupId is mapped to the column ParentPageGroupId, as the input's PageGroupMap states.",
    "Boolean columns that are declared bit NULL (User.IsSystemAccount) are mapped to primitive boolean, as the EF property is; a NULL value would fail to load in both stacks.",
    "Domain methods of the entity classes (for example Permission.GetUniqueCode, Page.GetId, PageTemplate.IsCustomEntityTemplate, User.CanSignIn) are not translated; they are not mapped fields and are outside the data-access translation.",
    "Java field and entity names follow the EF property names; Hibernate uses field access. The entity name of the User class is 'User' and no HQL keyword clash was assumed.",
    "Each query is one public static method named after the source query (without the Query suffix) in a class of the same name; the method takes EntityManager first, then the parameters named after the source's values (pageId, id, userAreaCode, and so on), and returns the TypedQuery or Query with parameters set and not executed.",
    "Collection parameters of the source (lists of ids) are typed Collection<Integer>; the source's element types were not visible, so int is assumed.",
    "WorkFlowStatus.Draft is assumed to be 1 and WorkFlowStatus.Published to be 2; the input does not give the enum values. These literals are embedded in the JPQL of GetPageVersionDetailsByPageId, GetPageVersionSummariesByPageId, GetUpdatePageDraftVersionById.",
    "PublishStatusQuery.Latest is assumed to be 1 (used in GetLatestPagesByIdRange); the enum values are not in the input.",
    "The projections that the EF code maps into DTOs (PageVersionQueryResult, PageTemplateQueryResult, PageGroupMicroSummary, PageGroupSummaryQueryModel, UpdateCurrentUserCommand and similar) are not in the input; their queries return Query with Object[] rows, and the caller maps the columns. The EntityDefinitionCode and EntityDefinitionName values that the EF handlers take from the in-memory entity-definition repository are not in the query result.",
    "The EF FirstOrDefault/SingleOrDefault calls: setMaxResults(1) is set where the query fetches no collection (GetUserByUserAreaAndUniqueUsername, GetPageVersionForRenderSummary); queries that fetch a collection (GetPageVersionForRender, GetPageVersionDetailsByPageId) are not limited, so the caller takes the first row. Hibernate 6 and later drop duplicate root entities of fetch joins in memory, so DISTINCT is not written.",
    "Ordering of GetPageVersionDetailsByPageId and GetPageVersionSummariesByPageId: EF's OrderByDescending on a boolean becomes a CASE expression ordered descending; the draft-first, published-second ordering in GetPageVersionDetailsByPageId follows the input.",
    "GetPageVersionSummariesByPageId: the input's paging (ToPagedResultAsync over the source query's page number and size) is not in the signature because the source query class is not in the input; the caller applies setFirstResult and setMaxResults to the returned TypedQuery.",
    "GetPageVersionBlockRenderDetailsById: the ordered block id query takes the page version id and the region id, the two values the source's entity parameter provides; GetCustomTemplate (an in-memory search over the block type's templates) is not translated.",
    "Queries left out, because the input does not translate them or they need run-time branching: the status branches of GetPageRenderDetailsById, GetPageRenderSummaryById and GetPageRenderDetailsByIdRange (FilterByStatus), the GetPagesAsync query of GetPageRenderDetailsByIdRange, HasExceededMaxAuthenticationAttempts and the rehash/log writes of AuthenticateUserCredentials (writes are not translated). Translated queries are read-only.",
    "GetPageTemplateDetailsById's count of distinct pages is translated as CountPagesByTemplateId returning TypedQuery<Long>, using the distinct PageVersion.pageId count that the input's Select(v => v.Page).Distinct().CountAsync() yields.",
    "Two queries of the same shape keep separate files because their source names differ (for example GetPageAccessRuleSetDetailsByPageId and GetUpdatePageAccessRuleSetById); the duplicate JPQL text is intentional.",
    "No native SQL is used, so no SqlQuery file is produced; the schema placeholder appears only in the @Table annotations, as the rules require for mapping attributes.",
    "The classes Shop.Locale and Shop.Tag, and the other entity names, share their simple names with no java.lang or java.util type that the files import, so no name clashes arise in the package."
  ]
}
```