FILE: User.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "\"User\"", schema = "{{schema}}")
public class User {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "UserId", nullable = false)
    private int userId;

    @Column(name = "FirstName", length = 32)
    private String firstName;

    @Column(name = "LastName", length = 32)
    private String lastName;

    @Column(name = "DisplayName", length = 150)
    private String displayName;

    @Column(name = "Email", length = 150)
    private String email;

    @Column(name = "UniqueEmail", length = 150)
    private String uniqueEmail;

    @Column(name = "Username", nullable = false, length = 150)
    private String username = "";

    @Column(name = "UniqueUsername", nullable = false, length = 150)
    private String uniqueUsername = "";

    @Column(name = "EmailDomainId")
    private Integer emailDomainId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "EmailDomainId", referencedColumnName = "EmailDomainId", insertable = false, updatable = false)
    private EmailDomain emailDomain;

    @Column(name = "Password")
    private String password;

    @Column(name = "PasswordHashVersion")
    private Integer passwordHashVersion;

    @Column(name = "SecurityStamp", nullable = false)
    private String securityStamp = "";

    @Column(name = "DeletedDate")
    private LocalDateTime deletedDate;

    @Column(name = "DeactivatedDate")
    private LocalDateTime deactivatedDate;

    @Column(name = "LastPasswordChangeDate", nullable = false)
    private LocalDateTime lastPasswordChangeDate;

    @Column(name = "LastSignInDate")
    private LocalDateTime lastSignInDate;

    @Column(name = "PreviousSignInDate")
    private LocalDateTime previousSignInDate;

    @Column(name = "RequirePasswordChange", nullable = false)
    private boolean requirePasswordChange;

    @Column(name = "RoleId", nullable = false)
    private int roleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", referencedColumnName = "RoleId", insertable = false, updatable = false)
    private Role role;

    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String userAreaCode = "";

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode", referencedColumnName = "UserAreaCode", insertable = false, updatable = false)
    private UserArea userArea;

    @Column(name = "IsSystemAccount")
    private Boolean isSystemAccount;

    @Column(name = "AccountVerifiedDate")
    private LocalDateTime accountVerifiedDate;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId")
    private Integer creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User creator;

    public int getUserId() { return userId; }
    public void setUserId(int userId) { this.userId = userId; }
    public String getFirstName() { return firstName; }
    public void setFirstName(String firstName) { this.firstName = firstName; }
    public String getLastName() { return lastName; }
    public void setLastName(String lastName) { this.lastName = lastName; }
    public String getDisplayName() { return displayName; }
    public void setDisplayName(String displayName) { this.displayName = displayName; }
    public String getEmail() { return email; }
    public void setEmail(String email) { this.email = email; }
    public String getUniqueEmail() { return uniqueEmail; }
    public void setUniqueEmail(String uniqueEmail) { this.uniqueEmail = uniqueEmail; }
    public String getUsername() { return username; }
    public void setUsername(String username) { this.username = username; }
    public String getUniqueUsername() { return uniqueUsername; }
    public void setUniqueUsername(String uniqueUsername) { this.uniqueUsername = uniqueUsername; }
    public Integer getEmailDomainId() { return emailDomainId; }
    public void setEmailDomainId(Integer emailDomainId) { this.emailDomainId = emailDomainId; }
    public EmailDomain getEmailDomain() { return emailDomain; }
    public void setEmailDomain(EmailDomain emailDomain) { this.emailDomain = emailDomain; }
    public String getPassword() { return password; }
    public void setPassword(String password) { this.password = password; }
    public Integer getPasswordHashVersion() { return passwordHashVersion; }
    public void setPasswordHashVersion(Integer passwordHashVersion) { this.passwordHashVersion = passwordHashVersion; }
    public String getSecurityStamp() { return securityStamp; }
    public void setSecurityStamp(String securityStamp) { this.securityStamp = securityStamp; }
    public LocalDateTime getDeletedDate() { return deletedDate; }
    public void setDeletedDate(LocalDateTime deletedDate) { this.deletedDate = deletedDate; }
    public LocalDateTime getDeactivatedDate() { return deactivatedDate; }
    public void setDeactivatedDate(LocalDateTime deactivatedDate) { this.deactivatedDate = deactivatedDate; }
    public LocalDateTime getLastPasswordChangeDate() { return lastPasswordChangeDate; }
    public void setLastPasswordChangeDate(LocalDateTime lastPasswordChangeDate) { this.lastPasswordChangeDate = lastPasswordChangeDate; }
    public LocalDateTime getLastSignInDate() { return lastSignInDate; }
    public void setLastSignInDate(LocalDateTime lastSignInDate) { this.lastSignInDate = lastSignInDate; }
    public LocalDateTime getPreviousSignInDate() { return previousSignInDate; }
    public void setPreviousSignInDate(LocalDateTime previousSignInDate) { this.previousSignInDate = previousSignInDate; }
    public boolean getRequirePasswordChange() { return requirePasswordChange; }
    public void setRequirePasswordChange(boolean requirePasswordChange) { this.requirePasswordChange = requirePasswordChange; }
    public int getRoleId() { return roleId; }
    public void setRoleId(int roleId) { this.roleId = roleId; }
    public Role getRole() { return role; }
    public void setRole(Role role) { this.role = role; }
    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
    public UserArea getUserArea() { return userArea; }
    public void setUserArea(UserArea userArea) { this.userArea = userArea; }
    public Boolean getIsSystemAccount() { return isSystemAccount; }
    public void setIsSystemAccount(Boolean isSystemAccount) { this.isSystemAccount = isSystemAccount; }
    public LocalDateTime getAccountVerifiedDate() { return accountVerifiedDate; }
    public void setAccountVerifiedDate(LocalDateTime accountVerifiedDate) { this.accountVerifiedDate = accountVerifiedDate; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }

    public boolean isEnabled() {
        return deletedDate == null && deactivatedDate == null;
    }

    public boolean canSignIn() {
        return !Boolean.TRUE.equals(isSystemAccount) && deletedDate == null && deactivatedDate == null;
    }
}
```

FILE: UserArea.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "UserArea", schema = "{{schema}}")
public class UserArea {

    @Id
    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String userAreaCode = "";

    @Column(name = "Name", length = 20)
    private String name = "";

    @OneToMany(mappedBy = "userArea")
    private List<User> users = new ArrayList<>();

    @OneToMany(mappedBy = "userArea")
    private List<PageAccessRule> pageAccessRules = new ArrayList<>();

    @OneToMany(mappedBy = "userArea")
    private List<PageDirectoryAccessRule> pageDirectoryAccessRules = new ArrayList<>();

    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public List<User> getUsers() { return users; }
    public void setUsers(List<User> users) { this.users = users; }
    public List<PageAccessRule> getPageAccessRules() { return pageAccessRules; }
    public void setPageAccessRules(List<PageAccessRule> pageAccessRules) { this.pageAccessRules = pageAccessRules; }
    public List<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return pageDirectoryAccessRules; }
    public void setPageDirectoryAccessRules(List<PageDirectoryAccessRule> pageDirectoryAccessRules) { this.pageDirectoryAccessRules = pageDirectoryAccessRules; }
}
```

FILE: Role.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Role", schema = "{{schema}}")
public class Role {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "RoleId", nullable = false)
    private int roleId;

    @Column(name = "Title", nullable = false, length = 50)
    private String title = "";

    @Column(name = "RoleCode", length = 3)
    private String roleCode;

    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String userAreaCode = "";

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode", referencedColumnName = "UserAreaCode", insertable = false, updatable = false)
    private UserArea userArea;

    @OneToMany(mappedBy = "role")
    private List<RolePermission> rolePermissions = new ArrayList<>();

    @OneToMany(mappedBy = "role")
    private List<PageAccessRule> pageAccessRules = new ArrayList<>();

    @OneToMany(mappedBy = "role")
    private List<PageDirectoryAccessRule> pageDirectoryAccessRules = new ArrayList<>();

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
    public List<RolePermission> getRolePermissions() { return rolePermissions; }
    public void setRolePermissions(List<RolePermission> rolePermissions) { this.rolePermissions = rolePermissions; }
    public List<PageAccessRule> getPageAccessRules() { return pageAccessRules; }
    public void setPageAccessRules(List<PageAccessRule> pageAccessRules) { this.pageAccessRules = pageAccessRules; }
    public List<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return pageDirectoryAccessRules; }
    public void setPageDirectoryAccessRules(List<PageDirectoryAccessRule> pageDirectoryAccessRules) { this.pageDirectoryAccessRules = pageDirectoryAccessRules; }
}
```

FILE: Permission.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Permission", schema = "{{schema}}")
public class Permission {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PermissionId", nullable = false)
    private int permissionId;

    @Column(name = "EntityDefinitionCode", length = 6)
    private String entityDefinitionCode;

    @Column(name = "PermissionCode", nullable = false, length = 6)
    private String permissionCode = "";

    @OneToMany(mappedBy = "permission")
    private List<RolePermission> rolePermissions = new ArrayList<>();

    public int getPermissionId() { return permissionId; }
    public void setPermissionId(int permissionId) { this.permissionId = permissionId; }
    public String getEntityDefinitionCode() { return entityDefinitionCode; }
    public void setEntityDefinitionCode(String entityDefinitionCode) { this.entityDefinitionCode = entityDefinitionCode; }
    public String getPermissionCode() { return permissionCode; }
    public void setPermissionCode(String permissionCode) { this.permissionCode = permissionCode; }
    public List<RolePermission> getRolePermissions() { return rolePermissions; }
    public void setRolePermissions(List<RolePermission> rolePermissions) { this.rolePermissions = rolePermissions; }

    public String getUniqueCode() {
        String code = (entityDefinitionCode == null ? "" : entityDefinitionCode)
                + (permissionCode == null ? "" : permissionCode);
        return code.toUpperCase(java.util.Locale.ROOT);
    }

    public String getRequiredUniqueCode() {
        String code = getUniqueCode();
        if (code == null || code.isEmpty()) {
            throw new IllegalStateException("Unique code for permission with id " + permissionId + " is expected to have a value");
        }
        return code;
    }
}
```

FILE: RolePermissionId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class RolePermissionId implements Serializable {

    private static final long serialVersionUID = 1L;

    private int roleId;
    private int permissionId;

    public RolePermissionId() {
    }

    public RolePermissionId(int roleId, int permissionId) {
        this.roleId = roleId;
        this.permissionId = permissionId;
    }

    public int getRoleId() { return roleId; }
    public void setRoleId(int roleId) { this.roleId = roleId; }
    public int getPermissionId() { return permissionId; }
    public void setPermissionId(int permissionId) { this.permissionId = permissionId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof RolePermissionId other)) return false;
        return roleId == other.roleId && permissionId == other.permissionId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(roleId, permissionId);
    }
}
```

FILE: RolePermission.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;

@Entity
@Table(name = "RolePermission", schema = "{{schema}}")
@IdClass(RolePermissionId.class)
public class RolePermission {

    @Id
    @Column(name = "RoleId", nullable = false)
    private int roleId;

    @Id
    @Column(name = "PermissionId", nullable = false)
    private int permissionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", referencedColumnName = "RoleId", insertable = false, updatable = false)
    private Role role;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PermissionId", referencedColumnName = "PermissionId", insertable = false, updatable = false)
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

FILE: EmailDomain.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "EmailDomain", schema = "{{schema}}")
public class EmailDomain {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "EmailDomainId", nullable = false)
    private int emailDomainId;

    @Column(name = "Name", nullable = false, length = 255)
    private String name = "";

    @Column(name = "NameHash", nullable = false, length = 32)
    private byte[] nameHash = new byte[0];

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @OneToMany(mappedBy = "emailDomain")
    private List<User> users = new ArrayList<>();

    public int getEmailDomainId() { return emailDomainId; }
    public void setEmailDomainId(int emailDomainId) { this.emailDomainId = emailDomainId; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public byte[] getNameHash() { return nameHash; }
    public void setNameHash(byte[] nameHash) { this.nameHash = nameHash; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public List<User> getUsers() { return users; }
    public void setUsers(List<User> users) { this.users = users; }
}
```

FILE: Locale.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Locale", schema = "{{schema}}")
public class Locale {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "LocaleId", nullable = false)
    private int localeId;

    @Column(name = "ParentLocaleId")
    private Integer parentLocaleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentLocaleId", referencedColumnName = "LocaleId", insertable = false, updatable = false)
    private Locale parentLocale;

    @Column(name = "IETFLanguageTag", nullable = false, length = 16)
    private String ietfLanguageTag = "";

    @Column(name = "LocaleName", nullable = false, length = 64)
    private String localeName = "";

    @Column(name = "IsActive", nullable = false)
    private boolean isActive;

    @OneToMany(mappedBy = "parentLocale")
    private List<Locale> childLocales = new ArrayList<>();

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
    public boolean getIsActive() { return isActive; }
    public void setIsActive(boolean isActive) { this.isActive = isActive; }
    public List<Locale> getChildLocales() { return childLocales; }
    public void setChildLocales(List<Locale> childLocales) { this.childLocales = childLocales; }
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
    @Column(name = "TagId", nullable = false)
    private int tagId;

    @Column(name = "TagText", nullable = false, length = 32)
    private String tagText = "";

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

FILE: ImageAsset.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "ImageAsset", schema = "{{schema}}")
public class ImageAsset {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ImageAssetId", nullable = false)
    private int imageAssetId;

    @Column(name = "FileName", nullable = false, length = 130)
    private String fileName = "";

    @Column(name = "FileNameOnDisk", nullable = false, length = 50)
    private String fileNameOnDisk = "";

    @Column(name = "FileExtension", nullable = false, length = 30)
    private String fileExtension = "";

    @Column(name = "VerificationToken", nullable = false, length = 6)
    private String verificationToken = "";

    @Column(name = "WidthInPixels", nullable = false)
    private int widthInPixels;

    @Column(name = "HeightInPixels", nullable = false)
    private int heightInPixels;

    @Column(name = "ImageCropAnchorLocationId")
    private Integer defaultAnchorLocation;

    @Column(name = "Title", nullable = false, length = 130)
    private String title = "";

    @Column(name = "FileSizeInBytes", nullable = false)
    private long fileSizeInBytes;

    @Column(name = "FileUpdateDate", nullable = false)
    private LocalDateTime fileUpdateDate;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User creator;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime updateDate;

    @Column(name = "UpdaterId", nullable = false)
    private int updaterId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UpdaterId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User updater;

    @OneToMany(mappedBy = "imageAsset")
    private List<ImageAssetGroupItem> imageAssetGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "imageAsset")
    private List<ImageAssetTag> imageAssetTags = new ArrayList<>();

    public int getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }
    public String getFileName() { return fileName; }
    public void setFileName(String fileName) { this.fileName = fileName; }
    public String getFileNameOnDisk() { return fileNameOnDisk; }
    public void setFileNameOnDisk(String fileNameOnDisk) { this.fileNameOnDisk = fileNameOnDisk; }
    public String getFileExtension() { return fileExtension; }
    public void setFileExtension(String fileExtension) { this.fileExtension = fileExtension; }
    public String getVerificationToken() { return verificationToken; }
    public void setVerificationToken(String verificationToken) { this.verificationToken = verificationToken; }
    public int getWidthInPixels() { return widthInPixels; }
    public void setWidthInPixels(int widthInPixels) { this.widthInPixels = widthInPixels; }
    public int getHeightInPixels() { return heightInPixels; }
    public void setHeightInPixels(int heightInPixels) { this.heightInPixels = heightInPixels; }
    public Integer getDefaultAnchorLocation() { return defaultAnchorLocation; }
    public void setDefaultAnchorLocation(Integer defaultAnchorLocation) { this.defaultAnchorLocation = defaultAnchorLocation; }
    public String getTitle() { return title; }
    public void setTitle(String title) { this.title = title; }
    public long getFileSizeInBytes() { return fileSizeInBytes; }
    public void setFileSizeInBytes(long fileSizeInBytes) { this.fileSizeInBytes = fileSizeInBytes; }
    public LocalDateTime getFileUpdateDate() { return fileUpdateDate; }
    public void setFileUpdateDate(LocalDateTime fileUpdateDate) { this.fileUpdateDate = fileUpdateDate; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
    public LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
    public int getUpdaterId() { return updaterId; }
    public void setUpdaterId(int updaterId) { this.updaterId = updaterId; }
    public User getUpdater() { return updater; }
    public void setUpdater(User updater) { this.updater = updater; }
    public List<ImageAssetGroupItem> getImageAssetGroupItems() { return imageAssetGroupItems; }
    public void setImageAssetGroupItems(List<ImageAssetGroupItem> imageAssetGroupItems) { this.imageAssetGroupItems = imageAssetGroupItems; }
    public List<ImageAssetTag> getImageAssetTags() { return imageAssetTags; }
    public void setImageAssetTags(List<ImageAssetTag> imageAssetTags) { this.imageAssetTags = imageAssetTags; }
}
```

FILE: ImageAssetTagId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ImageAssetTagId implements Serializable {

    private static final long serialVersionUID = 1L;

    private int imageAssetId;
    private int tagId;

    public ImageAssetTagId() {
    }

    public ImageAssetTagId(int imageAssetId, int tagId) {
        this.imageAssetId = imageAssetId;
        this.tagId = tagId;
    }

    public int getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }
    public int getTagId() { return tagId; }
    public void setTagId(int tagId) { this.tagId = tagId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ImageAssetTagId other)) return false;
        return imageAssetId == other.imageAssetId && tagId == other.tagId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(imageAssetId, tagId);
    }
}
```

FILE: ImageAssetTag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "ImageAssetTag", schema = "{{schema}}")
@IdClass(ImageAssetTagId.class)
public class ImageAssetTag {

    @Id
    @Column(name = "ImageAssetId", nullable = false)
    private int imageAssetId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ImageAssetId", referencedColumnName = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset imageAsset;

    @Id
    @Column(name = "TagId", nullable = false)
    private int tagId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "TagId", referencedColumnName = "TagId", insertable = false, updatable = false)
    private Tag tag;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User creator;

    public int getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }
    public ImageAsset getImageAsset() { return imageAsset; }
    public void setImageAsset(ImageAsset imageAsset) { this.imageAsset = imageAsset; }
    public int getTagId() { return tagId; }
    public void setTagId(int tagId) { this.tagId = tagId; }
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

FILE: ImageAssetGroup.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "ImageAssetGroup", schema = "{{schema}}")
public class ImageAssetGroup {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ImageAssetGroupId", nullable = false)
    private int imageAssetGroupId;

    @Column(name = "GroupName", nullable = false, length = 64)
    private String groupName = "";

    @Column(name = "ParentImageAssetGroupId")
    private Integer parentImageAssetGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentImageAssetGroupId", referencedColumnName = "ImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup parentImageAssetGroup;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User creator;

    @OneToMany(mappedBy = "imageAssetGroup")
    private List<ImageAssetGroupItem> imageAssetGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "parentImageAssetGroup")
    private List<ImageAssetGroup> childImageAssetGroups = new ArrayList<>();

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
    public List<ImageAssetGroupItem> getImageAssetGroupItems() { return imageAssetGroupItems; }
    public void setImageAssetGroupItems(List<ImageAssetGroupItem> imageAssetGroupItems) { this.imageAssetGroupItems = imageAssetGroupItems; }
    public List<ImageAssetGroup> getChildImageAssetGroups() { return childImageAssetGroups; }
    public void setChildImageAssetGroups(List<ImageAssetGroup> childImageAssetGroups) { this.childImageAssetGroups = childImageAssetGroups; }
}
```

FILE: ImageAssetGroupItemId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ImageAssetGroupItemId implements Serializable {

    private static final long serialVersionUID = 1L;

    private int imageAssetId;
    private int imageAssetGroupId;

    public ImageAssetGroupItemId() {
    }

    public ImageAssetGroupItemId(int imageAssetId, int imageAssetGroupId) {
        this.imageAssetId = imageAssetId;
        this.imageAssetGroupId = imageAssetGroupId;
    }

    public int getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }
    public int getImageAssetGroupId() { return imageAssetGroupId; }
    public void setImageAssetGroupId(int imageAssetGroupId) { this.imageAssetGroupId = imageAssetGroupId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ImageAssetGroupItemId other)) return false;
        return imageAssetId == other.imageAssetId && imageAssetGroupId == other.imageAssetGroupId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(imageAssetId, imageAssetGroupId);
    }
}
```

FILE: ImageAssetGroupItem.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "ImageAssetGroupItem", schema = "{{schema}}")
@IdClass(ImageAssetGroupItemId.class)
public class ImageAssetGroupItem {

    @Id
    @Column(name = "ImageAssetId", nullable = false)
    private int imageAssetId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ImageAssetId", referencedColumnName = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset imageAsset;

    @Id
    @Column(name = "ImageAssetGroupId", nullable = false)
    private int imageAssetGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ImageAssetGroupId", referencedColumnName = "ImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup imageAssetGroup;

    @Column(name = "Ordering", nullable = false)
    private int ordering;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User creator;

    public int getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }
    public ImageAsset getImageAsset() { return imageAsset; }
    public void setImageAsset(ImageAsset imageAsset) { this.imageAsset = imageAsset; }
    public int getImageAssetGroupId() { return imageAssetGroupId; }
    public void setImageAssetGroupId(int imageAssetGroupId) { this.imageAssetGroupId = imageAssetGroupId; }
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

FILE: PageDirectory.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageDirectory", schema = "{{schema}}")
public class PageDirectory {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryId", nullable = false)
    private int pageDirectoryId;

    @Column(name = "ParentPageDirectoryId")
    private Integer parentPageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentPageDirectoryId", referencedColumnName = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory parentPageDirectory;

    @Column(name = "Name", length = 200)
    private String name;

    @Column(name = "UrlPath", nullable = false, length = 200)
    private String urlPath = "";

    @Column(name = "AccessRuleViolationActionId")
    private Integer accessRuleViolationActionId;

    @Column(name = "UserAreaCodeForSignInRedirect", length = 3)
    private String userAreaCodeForSignInRedirect;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", referencedColumnName = "UserAreaCode", insertable = false, updatable = false)
    private UserArea userAreaForSignInRedirect;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User creator;

    @OneToMany(mappedBy = "pageDirectory")
    private List<Page> pages = new ArrayList<>();

    @OneToMany(mappedBy = "parentPageDirectory")
    private List<PageDirectory> childPageDirectories = new ArrayList<>();

    @OneToMany(mappedBy = "pageDirectory")
    private List<PageDirectoryLocale> pageDirectoryLocales = new ArrayList<>();

    @OneToMany(mappedBy = "pageDirectory")
    private List<PageDirectoryAccessRule> accessRules = new ArrayList<>();

    @OneToMany(mappedBy = "descendantPageDirectory")
    private List<PageDirectoryClosure> ancestorPageDirectories = new ArrayList<>();

    @OneToMany(mappedBy = "ancestorPageDirectory")
    private List<PageDirectoryClosure> descendantPageDirectories = new ArrayList<>();

    @OneToOne(mappedBy = "pageDirectory", fetch = FetchType.LAZY)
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
    public Integer getAccessRuleViolationActionId() { return accessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(Integer accessRuleViolationActionId) { this.accessRuleViolationActionId = accessRuleViolationActionId; }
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
    public List<Page> getPages() { return pages; }
    public void setPages(List<Page> pages) { this.pages = pages; }
    public List<PageDirectory> getChildPageDirectories() { return childPageDirectories; }
    public void setChildPageDirectories(List<PageDirectory> childPageDirectories) { this.childPageDirectories = childPageDirectories; }
    public List<PageDirectoryLocale> getPageDirectoryLocales() { return pageDirectoryLocales; }
    public void setPageDirectoryLocales(List<PageDirectoryLocale> pageDirectoryLocales) { this.pageDirectoryLocales = pageDirectoryLocales; }
    public List<PageDirectoryAccessRule> getAccessRules() { return accessRules; }
    public void setAccessRules(List<PageDirectoryAccessRule> accessRules) { this.accessRules = accessRules; }
    public List<PageDirectoryClosure> getAncestorPageDirectories() { return ancestorPageDirectories; }
    public void setAncestorPageDirectories(List<PageDirectoryClosure> ancestorPageDirectories) { this.ancestorPageDirectories = ancestorPageDirectories; }
    public List<PageDirectoryClosure> getDescendantPageDirectories() { return descendantPageDirectories; }
    public void setDescendantPageDirectories(List<PageDirectoryClosure> descendantPageDirectories) { this.descendantPageDirectories = descendantPageDirectories; }
    public PageDirectoryPath getPageDirectoryPath() { return pageDirectoryPath; }
    public void setPageDirectoryPath(PageDirectoryPath pageDirectoryPath) { this.pageDirectoryPath = pageDirectoryPath; }

    public int getId() {
        return pageDirectoryId;
    }
}
```

FILE: PageDirectoryClosureId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class PageDirectoryClosureId implements Serializable {

    private static final long serialVersionUID = 1L;

    private int ancestorPageDirectoryId;
    private int descendantPageDirectoryId;

    public PageDirectoryClosureId() {
    }

    public PageDirectoryClosureId(int ancestorPageDirectoryId, int descendantPageDirectoryId) {
        this.ancestorPageDirectoryId = ancestorPageDirectoryId;
        this.descendantPageDirectoryId = descendantPageDirectoryId;
    }

    public int getAncestorPageDirectoryId() { return ancestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int ancestorPageDirectoryId) { this.ancestorPageDirectoryId = ancestorPageDirectoryId; }
    public int getDescendantPageDirectoryId() { return descendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int descendantPageDirectoryId) { this.descendantPageDirectoryId = descendantPageDirectoryId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof PageDirectoryClosureId other)) return false;
        return ancestorPageDirectoryId == other.ancestorPageDirectoryId && descendantPageDirectoryId == other.descendantPageDirectoryId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(ancestorPageDirectoryId, descendantPageDirectoryId);
    }
}
```

FILE: PageDirectoryClosure.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;

@Entity
@Table(name = "PageDirectoryClosure", schema = "{{schema}}")
@IdClass(PageDirectoryClosureId.class)
public class PageDirectoryClosure {

    @Id
    @Column(name = "AncestorPageDirectoryId", nullable = false)
    private int ancestorPageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "AncestorPageDirectoryId", referencedColumnName = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory ancestorPageDirectory;

    @Id
    @Column(name = "DescendantPageDirectoryId", nullable = false)
    private int descendantPageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "DescendantPageDirectoryId", referencedColumnName = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory descendantPageDirectory;

    @Column(name = "Distance", nullable = false)
    private int distance;

    public int getAncestorPageDirectoryId() { return ancestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int ancestorPageDirectoryId) { this.ancestorPageDirectoryId = ancestorPageDirectoryId; }
    public PageDirectory getAncestorPageDirectory() { return ancestorPageDirectory; }
    public void setAncestorPageDirectory(PageDirectory ancestorPageDirectory) { this.ancestorPageDirectory = ancestorPageDirectory; }
    public int getDescendantPageDirectoryId() { return descendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int descendantPageDirectoryId) { this.descendantPageDirectoryId = descendantPageDirectoryId; }
    public PageDirectory getDescendantPageDirectory() { return descendantPageDirectory; }
    public void setDescendantPageDirectory(PageDirectory descendantPageDirectory) { this.descendantPageDirectory = descendantPageDirectory; }
    public int getDistance() { return distance; }
    public void setDistance(int distance) { this.distance = distance; }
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
    @Column(name = "PageDirectoryId", nullable = false)
    private int pageDirectoryId;

    @OneToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", referencedColumnName = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory pageDirectory;

    @Column(name = "Depth", nullable = false)
    private int depth;

    @Column(name = "FullUrlPath", nullable = false)
    private String fullUrlPath = "";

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
    @Column(name = "PageDirectoryLocaleId", nullable = false)
    private int pageDirectoryLocaleId;

    @Column(name = "PageDirectoryId", nullable = false)
    private int pageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", referencedColumnName = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory pageDirectory;

    @Column(name = "LocaleId", nullable = false)
    private int localeId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "LocaleId", referencedColumnName = "LocaleId", insertable = false, updatable = false)
    private Locale locale;

    @Column(name = "UrlPath", nullable = false, length = 64)
    private String urlPath = "";

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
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
import java.time.LocalDateTime;

@Entity
@Table(name = "PageDirectoryAccessRule", schema = "{{schema}}")
public class PageDirectoryAccessRule {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryAccessRuleId", nullable = false)
    private int pageDirectoryAccessRuleId;

    @Column(name = "PageDirectoryId", nullable = false)
    private int pageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", referencedColumnName = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory pageDirectory;

    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String userAreaCode = "";

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode", referencedColumnName = "UserAreaCode", insertable = false, updatable = false)
    private UserArea userArea;

    @Column(name = "RoleId")
    private Integer roleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", referencedColumnName = "RoleId", insertable = false, updatable = false)
    private Role role;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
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

    public int getId() {
        return pageDirectoryAccessRuleId;
    }
}
```

FILE: PageTemplate.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageTemplate", schema = "{{schema}}")
public class PageTemplate {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageTemplateId", nullable = false)
    private int pageTemplateId;

    @Column(name = "PageTypeId", nullable = false)
    private int pageTypeId;

    @Column(name = "FileName", nullable = false, length = 100)
    private String fileName = "";

    @Column(name = "FullPath", nullable = false, length = 400)
    private String fullPath = "";

    @Column(name = "Name", nullable = false, length = 100)
    private String name = "";

    @Column(name = "Description")
    private String description;

    @Column(name = "CustomEntityDefinitionCode", length = 6)
    private String customEntityDefinitionCode;

    @Column(name = "CustomEntityModelType", length = 400)
    private String customEntityModelType;

    @Column(name = "IsArchived", nullable = false)
    private boolean isArchived;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime updateDate;

    @OneToMany(mappedBy = "pageTemplate")
    private List<PageTemplateRegion> pageTemplateRegions = new ArrayList<>();

    @OneToMany(mappedBy = "pageTemplate")
    private List<PageVersion> pageVersions = new ArrayList<>();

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
    public boolean getIsArchived() { return isArchived; }
    public void setIsArchived(boolean isArchived) { this.isArchived = isArchived; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
    public List<PageTemplateRegion> getPageTemplateRegions() { return pageTemplateRegions; }
    public void setPageTemplateRegions(List<PageTemplateRegion> pageTemplateRegions) { this.pageTemplateRegions = pageTemplateRegions; }
    public List<PageVersion> getPageVersions() { return pageVersions; }
    public void setPageVersions(List<PageVersion> pageVersions) { this.pageVersions = pageVersions; }

    public boolean isCustomEntityTemplate() {
        return customEntityDefinitionCode != null && !customEntityDefinitionCode.isBlank();
    }
}
```

FILE: PageTemplateRegion.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageTemplateRegion", schema = "{{schema}}")
public class PageTemplateRegion {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageTemplateRegionId", nullable = false)
    private int pageTemplateRegionId;

    @Column(name = "PageTemplateId", nullable = false)
    private int pageTemplateId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageTemplateId", referencedColumnName = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate pageTemplate;

    @Column(name = "Name", nullable = false, length = 50)
    private String name = "";

    @Column(name = "IsCustomEntityRegion", nullable = false)
    private boolean isCustomEntityRegion;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime updateDate;

    @OneToMany(mappedBy = "pageTemplateRegion")
    private List<PageVersionBlock> pageVersionBlocks = new ArrayList<>();

    public int getPageTemplateRegionId() { return pageTemplateRegionId; }
    public void setPageTemplateRegionId(int pageTemplateRegionId) { this.pageTemplateRegionId = pageTemplateRegionId; }
    public int getPageTemplateId() { return pageTemplateId; }
    public void setPageTemplateId(int pageTemplateId) { this.pageTemplateId = pageTemplateId; }
    public PageTemplate getPageTemplate() { return pageTemplate; }
    public void setPageTemplate(PageTemplate pageTemplate) { this.pageTemplate = pageTemplate; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public boolean getIsCustomEntityRegion() { return isCustomEntityRegion; }
    public void setIsCustomEntityRegion(boolean isCustomEntityRegion) { this.isCustomEntityRegion = isCustomEntityRegion; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
    public List<PageVersionBlock> getPageVersionBlocks() { return pageVersionBlocks; }
    public void setPageVersionBlocks(List<PageVersionBlock> pageVersionBlocks) { this.pageVersionBlocks = pageVersionBlocks; }
}
```

FILE: PageBlockType.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageBlockType", schema = "{{schema}}")
public class PageBlockType {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageBlockTypeId", nullable = false)
    private int pageBlockTypeId;

    @Column(name = "Name", nullable = false, length = 50)
    private String name = "";

    @Column(name = "Description")
    private String description;

    @Column(name = "FileName", nullable = false, length = 50)
    private String fileName = "";

    @Column(name = "IsArchived", nullable = false)
    private boolean isArchived;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime updateDate;

    @OneToMany(mappedBy = "pageBlockType")
    private List<PageBlockTypeTemplate> pageBlockTemplates = new ArrayList<>();

    @OneToMany(mappedBy = "pageBlockType")
    private List<PageVersionBlock> pageVersionBlocks = new ArrayList<>();

    public int getPageBlockTypeId() { return pageBlockTypeId; }
    public void setPageBlockTypeId(int pageBlockTypeId) { this.pageBlockTypeId = pageBlockTypeId; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
    public String getFileName() { return fileName; }
    public void setFileName(String fileName) { this.fileName = fileName; }
    public boolean getIsArchived() { return isArchived; }
    public void setIsArchived(boolean isArchived) { this.isArchived = isArchived; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
    public List<PageBlockTypeTemplate> getPageBlockTemplates() { return pageBlockTemplates; }
    public void setPageBlockTemplates(List<PageBlockTypeTemplate> pageBlockTemplates) { this.pageBlockTemplates = pageBlockTemplates; }
    public List<PageVersionBlock> getPageVersionBlocks() { return pageVersionBlocks; }
    public void setPageVersionBlocks(List<PageVersionBlock> pageVersionBlocks) { this.pageVersionBlocks = pageVersionBlocks; }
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
    @Column(name = "PageBlockTypeTemplateId", nullable = false)
    private int pageBlockTypeTemplateId;

    @Column(name = "PageBlockTypeId", nullable = false)
    private int pageBlockTypeId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeId", referencedColumnName = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType pageBlockType;

    @Column(name = "Name", nullable = false, length = 50)
    private String name = "";

    @Column(name = "Description")
    private String description;

    @Column(name = "FileName", nullable = false, length = 50)
    private String fileName = "";

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    public int getPageBlockTypeTemplateId() { return pageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(int pageBlockTypeTemplateId) { this.pageBlockTypeTemplateId = pageBlockTypeTemplateId; }
    public int getPageBlockTypeId() { return pageBlockTypeId; }
    public void setPageBlockTypeId(int pageBlockTypeId) { this.pageBlockTypeId = pageBlockTypeId; }
    public PageBlockType getPageBlockType() { return pageBlockType; }
    public void setPageBlockType(PageBlockType pageBlockType) { this.pageBlockType = pageBlockType; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
    public String getFileName() { return fileName; }
    public void setFileName(String fileName) { this.fileName = fileName; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
}
```

FILE: Page.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Page", schema = "{{schema}}")
public class Page {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageId", nullable = false)
    private int pageId;

    @Column(name = "PageDirectoryId", nullable = false)
    private int pageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", referencedColumnName = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory pageDirectory;

    @Column(name = "LocaleId")
    private Integer localeId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "LocaleId", referencedColumnName = "LocaleId", insertable = false, updatable = false)
    private Locale locale;

    @Column(name = "UrlPath", nullable = false, length = 200)
    private String urlPath = "";

    @Column(name = "PageTypeId", nullable = false)
    private int pageTypeId;

    @Column(name = "CustomEntityDefinitionCode", length = 6)
    private String customEntityDefinitionCode;

    @Column(name = "PublishStatusCode", nullable = false, length = 1)
    private String publishStatusCode = "";

    @Column(name = "PublishDate")
    private LocalDateTime publishDate;

    @Column(name = "LastPublishDate")
    private LocalDateTime lastPublishDate;

    @Column(name = "AccessRuleViolationActionId", nullable = false)
    private int accessRuleViolationActionId;

    @Column(name = "UserAreaCodeForSignInRedirect", length = 3)
    private String userAreaCodeForSignInRedirect;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", referencedColumnName = "UserAreaCode", insertable = false, updatable = false)
    private UserArea userAreaForSignInRedirect;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User creator;

    @OneToMany(mappedBy = "page")
    private List<PageGroupItem> pageGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "page")
    private List<PageTag> pageTags = new ArrayList<>();

    @OneToMany(mappedBy = "page")
    private List<PageVersion> pageVersions = new ArrayList<>();

    @OneToMany(mappedBy = "page")
    private List<PagePublishStatusQuery> pagePublishStatusQueries = new ArrayList<>();

    @OneToMany(mappedBy = "page")
    private List<PageAccessRule> accessRules = new ArrayList<>();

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
    public String getCustomEntityDefinitionCode() { return customEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String customEntityDefinitionCode) { this.customEntityDefinitionCode = customEntityDefinitionCode; }
    public String getPublishStatusCode() { return publishStatusCode; }
    public void setPublishStatusCode(String publishStatusCode) { this.publishStatusCode = publishStatusCode; }
    public LocalDateTime getPublishDate() { return publishDate; }
    public void setPublishDate(LocalDateTime publishDate) { this.publishDate = publishDate; }
    public LocalDateTime getLastPublishDate() { return lastPublishDate; }
    public void setLastPublishDate(LocalDateTime lastPublishDate) { this.lastPublishDate = lastPublishDate; }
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
    public List<PageGroupItem> getPageGroupItems() { return pageGroupItems; }
    public void setPageGroupItems(List<PageGroupItem> pageGroupItems) { this.pageGroupItems = pageGroupItems; }
    public List<PageTag> getPageTags() { return pageTags; }
    public void setPageTags(List<PageTag> pageTags) { this.pageTags = pageTags; }
    public List<PageVersion> getPageVersions() { return pageVersions; }
    public void setPageVersions(List<PageVersion> pageVersions) { this.pageVersions = pageVersions; }
    public List<PagePublishStatusQuery> getPagePublishStatusQueries() { return pagePublishStatusQueries; }
    public void setPagePublishStatusQueries(List<PagePublishStatusQuery> pagePublishStatusQueries) { this.pagePublishStatusQueries = pagePublishStatusQueries; }
    public List<PageAccessRule> getAccessRules() { return accessRules; }
    public void setAccessRules(List<PageAccessRule> accessRules) { this.accessRules = accessRules; }

    public int getId() {
        return pageId;
    }
}
```

FILE: PageAccessRule.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageAccessRule", schema = "{{schema}}")
public class PageAccessRule {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageAccessRuleId", nullable = false)
    private int pageAccessRuleId;

    @Column(name = "PageId", nullable = false)
    private int pageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", referencedColumnName = "PageId", insertable = false, updatable = false)
    private Page page;

    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String userAreaCode = "";

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode", referencedColumnName = "UserAreaCode", insertable = false, updatable = false)
    private UserArea userArea;

    @Column(name = "RoleId")
    private Integer roleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", referencedColumnName = "RoleId", insertable = false, updatable = false)
    private Role role;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User creator;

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
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }

    public int getId() {
        return pageAccessRuleId;
    }
}
```

FILE: PageTagId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class PageTagId implements Serializable {

    private static final long serialVersionUID = 1L;

    private int pageId;
    private int tagId;

    public PageTagId() {
    }

    public PageTagId(int pageId, int tagId) {
        this.pageId = pageId;
        this.tagId = tagId;
    }

    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public int getTagId() { return tagId; }
    public void setTagId(int tagId) { this.tagId = tagId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof PageTagId other)) return false;
        return pageId == other.pageId && tagId == other.tagId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(pageId, tagId);
    }
}
```

FILE: PageTag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageTag", schema = "{{schema}}")
@IdClass(PageTagId.class)
public class PageTag {

    @Id
    @Column(name = "PageId", nullable = false)
    private int pageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", referencedColumnName = "PageId", insertable = false, updatable = false)
    private Page page;

    @Id
    @Column(name = "TagId", nullable = false)
    private int tagId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "TagId", referencedColumnName = "TagId", insertable = false, updatable = false)
    private Tag tag;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User creator;

    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public Page getPage() { return page; }
    public void setPage(Page page) { this.page = page; }
    public int getTagId() { return tagId; }
    public void setTagId(int tagId) { this.tagId = tagId; }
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

FILE: PageGroup.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageGroup", schema = "{{schema}}")
public class PageGroup {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageGroupId", nullable = false)
    private int pageGroupId;

    @Column(name = "GroupName", nullable = false, length = 64)
    private String groupName = "";

    @Column(name = "ParentPageGroupId")
    private Integer parentGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentPageGroupId", referencedColumnName = "PageGroupId", insertable = false, updatable = false)
    private PageGroup parentPageGroup;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User creator;

    @OneToMany(mappedBy = "pageGroup")
    private List<PageGroupItem> pageGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "parentPageGroup")
    private List<PageGroup> childPageGroups = new ArrayList<>();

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
    public List<PageGroupItem> getPageGroupItems() { return pageGroupItems; }
    public void setPageGroupItems(List<PageGroupItem> pageGroupItems) { this.pageGroupItems = pageGroupItems; }
    public List<PageGroup> getChildPageGroups() { return childPageGroups; }
    public void setChildPageGroups(List<PageGroup> childPageGroups) { this.childPageGroups = childPageGroups; }
}
```

FILE: PageGroupItemId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class PageGroupItemId implements Serializable {

    private static final long serialVersionUID = 1L;

    private int pageId;
    private int pageGroupId;

    public PageGroupItemId() {
    }

    public PageGroupItemId(int pageId, int pageGroupId) {
        this.pageId = pageId;
        this.pageGroupId = pageGroupId;
    }

    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public int getPageGroupId() { return pageGroupId; }
    public void setPageGroupId(int pageGroupId) { this.pageGroupId = pageGroupId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof PageGroupItemId other)) return false;
        return pageId == other.pageId && pageGroupId == other.pageGroupId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(pageId, pageGroupId);
    }
}
```

FILE: PageGroupItem.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageGroupItem", schema = "{{schema}}")
@IdClass(PageGroupItemId.class)
public class PageGroupItem {

    @Id
    @Column(name = "PageId", nullable = false)
    private int pageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", referencedColumnName = "PageId", insertable = false, updatable = false)
    private Page page;

    @Id
    @Column(name = "PageGroupId", nullable = false)
    private int pageGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageGroupId", referencedColumnName = "PageGroupId", insertable = false, updatable = false)
    private PageGroup pageGroup;

    @Column(name = "Ordering", nullable = false)
    private int ordering;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User creator;

    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public Page getPage() { return page; }
    public void setPage(Page page) { this.page = page; }
    public int getPageGroupId() { return pageGroupId; }
    public void setPageGroupId(int pageGroupId) { this.pageGroupId = pageGroupId; }
    public PageGroup getPageGroup() { return pageGroup; }
    public void setPageGroup(PageGroup pageGroup) { this.pageGroup = pageGroup; }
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

FILE: PageVersion.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageVersion", schema = "{{schema}}")
public class PageVersion {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageVersionId", nullable = false)
    private int pageVersionId;

    @Column(name = "PageId", nullable = false)
    private int pageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", referencedColumnName = "PageId", insertable = false, updatable = false)
    private Page page;

    @Column(name = "PageTemplateId", nullable = false)
    private int pageTemplateId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageTemplateId", referencedColumnName = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate pageTemplate;

    @Column(name = "DisplayVersion", nullable = false)
    private int displayVersion;

    @Column(name = "Title", nullable = false, length = 300)
    private String title = "";

    @Column(name = "MetaDescription", length = 300)
    private String metaDescription;

    @Column(name = "WorkFlowStatusId", nullable = false)
    private int workFlowStatusId;

    @Column(name = "ExcludeFromSitemap", nullable = false)
    private boolean excludeFromSitemap;

    @Column(name = "OpenGraphTitle", length = 300)
    private String openGraphTitle;

    @Column(name = "OpenGraphDescription")
    private String openGraphDescription;

    @Column(name = "OpenGraphImageId")
    private Integer openGraphImageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "OpenGraphImageId", referencedColumnName = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset openGraphImageAsset;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User creator;

    @OneToMany(mappedBy = "pageVersion")
    private List<PagePublishStatusQuery> pagePublishStatusQueries = new ArrayList<>();

    @OneToMany(mappedBy = "pageVersion")
    private List<PageVersionBlock> pageVersionBlocks = new ArrayList<>();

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
    public boolean getExcludeFromSitemap() { return excludeFromSitemap; }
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
    public List<PagePublishStatusQuery> getPagePublishStatusQueries() { return pagePublishStatusQueries; }
    public void setPagePublishStatusQueries(List<PagePublishStatusQuery> pagePublishStatusQueries) { this.pagePublishStatusQueries = pagePublishStatusQueries; }
    public List<PageVersionBlock> getPageVersionBlocks() { return pageVersionBlocks; }
    public void setPageVersionBlocks(List<PageVersionBlock> pageVersionBlocks) { this.pageVersionBlocks = pageVersionBlocks; }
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
    @Column(name = "PageVersionBlockId", nullable = false)
    private int pageVersionBlockId;

    @Column(name = "PageVersionId", nullable = false)
    private int pageVersionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageVersionId", referencedColumnName = "PageVersionId", insertable = false, updatable = false)
    private PageVersion pageVersion;

    @Column(name = "PageTemplateRegionId", nullable = false)
    private int pageTemplateRegionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageTemplateRegionId", referencedColumnName = "PageTemplateRegionId", insertable = false, updatable = false)
    private PageTemplateRegion pageTemplateRegion;

    @Column(name = "PageBlockTypeId", nullable = false)
    private int pageBlockTypeId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeId", referencedColumnName = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType pageBlockType;

    @Column(name = "SerializedData", nullable = false)
    private String serializedData = "";

    @Column(name = "Ordering", nullable = false)
    private int ordering;

    @Column(name = "PageBlockTypeTemplateId")
    private Integer pageBlockTypeTemplateId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeTemplateId", referencedColumnName = "PageBlockTypeTemplateId", insertable = false, updatable = false)
    private PageBlockTypeTemplate pageBlockTypeTemplate;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime createDate;

    @Column(name = "CreatorId", nullable = false)
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User creator;

    @Column(name = "UpdateDate", nullable = false)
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

    public int getVersionBlockId() {
        return pageVersionBlockId;
    }
}
```

FILE: PagePublishStatusQueryId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class PagePublishStatusQueryId implements Serializable {

    private static final long serialVersionUID = 1L;

    private int pageId;
    private short publishStatusQueryId;

    public PagePublishStatusQueryId() {
    }

    public PagePublishStatusQueryId(int pageId, short publishStatusQueryId) {
        this.pageId = pageId;
        this.publishStatusQueryId = publishStatusQueryId;
    }

    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public short getPublishStatusQueryId() { return publishStatusQueryId; }
    public void setPublishStatusQueryId(short publishStatusQueryId) { this.publishStatusQueryId = publishStatusQueryId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof PagePublishStatusQueryId other)) return false;
        return pageId == other.pageId && publishStatusQueryId == other.publishStatusQueryId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(pageId, publishStatusQueryId);
    }
}
```

FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;

@Entity
@Table(name = "PagePublishStatusQuery", schema = "{{schema}}")
@IdClass(PagePublishStatusQueryId.class)
public class PagePublishStatusQuery {

    @Id
    @Column(name = "PageId", nullable = false)
    private int pageId;

    @Id
    @Column(name = "PublishStatusQueryId", nullable = false)
    private short publishStatusQueryId;

    @Column(name = "PageVersionId", nullable = false)
    private int pageVersionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", referencedColumnName = "PageId", insertable = false, updatable = false)
    private Page page;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageVersionId", referencedColumnName = "PageVersionId", insertable = false, updatable = false)
    private PageVersion pageVersion;

    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public short getPublishStatusQueryId() { return publishStatusQueryId; }
    public void setPublishStatusQueryId(short publishStatusQueryId) { this.publishStatusQueryId = publishStatusQueryId; }
    public int getPageVersionId() { return pageVersionId; }
    public void setPageVersionId(int pageVersionId) { this.pageVersionId = pageVersionId; }
    public Page getPage() { return page; }
    public void setPage(Page page) { this.page = page; }
    public PageVersion getPageVersion() { return pageVersion; }
    public void setPageVersion(PageVersion pageVersion) { this.pageVersion = pageVersion; }
}
```

FILE: AuthenticateUserCredentialsGetUser.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AuthenticateUserCredentialsGetUser {

    public static TypedQuery<User> authenticateUserCredentialsGetUser(EntityManager em, String userAreaCode, String uniqueUsername) {
        String jpql = "SELECT u FROM User u WHERE u.userAreaCode = :userAreaCode AND u.isSystemAccount = false AND u.deletedDate IS NULL AND u.deactivatedDate IS NULL AND u.uniqueUsername = :uniqueUsername";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("userAreaCode", userAreaCode);
        query.setParameter("uniqueUsername", uniqueUsername);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: AuthenticateUserCredentialsGetUser.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.userAreaCode = :userAreaCode AND u.isSystemAccount = false AND u.deletedDate IS NULL AND u.deactivatedDate IS NULL AND u.uniqueUsername = :uniqueUsername
```

FILE: GetAllActiveLocalesGetAllLocales.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllActiveLocalesGetAllLocales {

    public static TypedQuery<Locale> getAllActiveLocalesGetAllLocales(EntityManager em) {
        String jpql = "SELECT l FROM Locale l WHERE l.isActive = true ORDER BY l.localeName";
        TypedQuery<Locale> query = em.createQuery(jpql, Locale.class);
        return query;
    }
}
```

FILE: GetAllActiveLocalesGetAllLocales.jpql | JpqlQuery
```
SELECT l FROM Locale l WHERE l.isActive = true ORDER BY l.localeName
```

FILE: GetAllPageBlockTypeSummariesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import org.eclipse.persistence.config.QueryHints;

public class GetAllPageBlockTypeSummariesQuery {

    public static TypedQuery<PageBlockType> getAllPageBlockTypeSummariesQuery(EntityManager em) {
        String jpql = "SELECT t FROM PageBlockType t WHERE t.isArchived = false ORDER BY t.name, t.pageBlockTypeId";
        TypedQuery<PageBlockType> query = em.createQuery(jpql, PageBlockType.class);
        query.setHint(QueryHints.BATCH_TYPE, "IN");
        query.setHint(QueryHints.BATCH, "t.pageBlockTemplates");
        return query;
    }
}
```

FILE: GetAllPageBlockTypeSummariesQuery.jpql | JpqlQuery
```
SELECT t FROM PageBlockType t WHERE t.isArchived = false ORDER BY t.name, t.pageBlockTypeId
```

FILE: GetAllPageDirectoryRoutes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import org.eclipse.persistence.config.QueryHints;

public class GetAllPageDirectoryRoutes {

    public static TypedQuery<PageDirectory> getAllPageDirectoryRoutes(EntityManager em) {
        String jpql = "SELECT d FROM PageDirectory d ORDER BY d.pageDirectoryId";
        TypedQuery<PageDirectory> query = em.createQuery(jpql, PageDirectory.class);
        query.setHint(QueryHints.BATCH_TYPE, "IN");
        query.setHint(QueryHints.BATCH, "d.accessRules");
        query.setHint(QueryHints.BATCH, "d.pageDirectoryLocales");
        return query;
    }
}
```

FILE: GetAllPageDirectoryRoutes.jpql | JpqlQuery
```
SELECT d FROM PageDirectory d ORDER BY d.pageDirectoryId
```

FILE: GetAllPageGroupMicroSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupMicroSummaries {

    public static Query getAllPageGroupMicroSummaries(EntityManager em) {
        String jpql = "SELECT g.groupName, g.pageGroupId, g.parentGroupId FROM PageGroup g ORDER BY g.groupName";
        Query query = em.createQuery(jpql);
        return query;
    }
}
```

FILE: GetAllPageGroupMicroSummaries.jpql | JpqlQuery
```
SELECT g.groupName, g.pageGroupId, g.parentGroupId FROM PageGroup g ORDER BY g.groupName
```

FILE: GetAllPageGroupSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupSummaries {

    public static Query getAllPageGroupSummaries(EntityManager em) {
        String jpql = "SELECT g, c, SIZE(g.pageGroupItems) FROM PageGroup g JOIN g.creator c ORDER BY g.groupName";
        Query query = em.createQuery(jpql);
        return query;
    }
}
```

FILE: GetAllPageGroupSummaries.jpql | JpqlQuery
```
SELECT g, c, SIZE(g.pageGroupItems) FROM PageGroup g JOIN g.creator c ORDER BY g.groupName
```

FILE: GetAllPageTemplateMicroSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageTemplateMicroSummaries {

    public static TypedQuery<PageTemplate> getAllPageTemplateMicroSummaries(EntityManager em) {
        String jpql = "SELECT t FROM PageTemplate t WHERE t.isArchived = false ORDER BY t.fileName";
        TypedQuery<PageTemplate> query = em.createQuery(jpql, PageTemplate.class);
        return query;
    }
}
```

FILE: GetAllPageTemplateMicroSummaries.jpql | JpqlQuery
```
SELECT t FROM PageTemplate t WHERE t.isArchived = false ORDER BY t.fileName
```

FILE: GetPageAccessRuleSetDetailsByPageId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import org.eclipse.persistence.config.QueryHints;

public class GetPageAccessRuleSetDetailsByPageId {

    public static TypedQuery<Page> getPageAccessRuleSetDetailsByPageId(EntityManager em, int pageId) {
        String jpql = "SELECT p FROM Page p WHERE p.pageId = :pageId";
        TypedQuery<Page> query = em.createQuery(jpql, Page.class);
        query.setParameter("pageId", pageId);
        query.setHint(QueryHints.BATCH_TYPE, "IN");
        query.setHint(QueryHints.BATCH, "p.accessRules");
        return query;
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageId.jpql | JpqlQuery
```
SELECT p FROM Page p WHERE p.pageId = :pageId
```

FILE: GetPageAccessRuleSetDetailsByPageIdMapInheritedRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import org.eclipse.persistence.config.QueryHints;

public class GetPageAccessRuleSetDetailsByPageIdMapInheritedRules {

    public static TypedQuery<PageDirectoryClosure> getPageAccessRuleSetDetailsByPageIdMapInheritedRules(EntityManager em, int pageDirectoryId) {
        String jpql = "SELECT d FROM PageDirectoryClosure d WHERE d.descendantPageDirectoryId = :pageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.pageDirectoryId = d.ancestorPageDirectoryId) ORDER BY d.distance DESC, d.ancestorPageDirectoryId, d.descendantPageDirectoryId";
        TypedQuery<PageDirectoryClosure> query = em.createQuery(jpql, PageDirectoryClosure.class);
        query.setParameter("pageDirectoryId", pageDirectoryId);
        query.setHint(QueryHints.BATCH_TYPE, "IN");
        query.setHint(QueryHints.BATCH, "d.ancestorPageDirectory");
        query.setHint(QueryHints.BATCH, "d.ancestorPageDirectory.accessRules");
        query.setHint(QueryHints.BATCH, "d.ancestorPageDirectory.pageDirectoryPath");
        return query;
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdMapInheritedRules.jpql | JpqlQuery
```
SELECT d FROM PageDirectoryClosure d WHERE d.descendantPageDirectoryId = :pageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.pageDirectoryId = d.ancestorPageDirectoryId) ORDER BY d.distance DESC, d.ancestorPageDirectoryId, d.descendantPageDirectoryId
```

FILE: GetPageDetailsByIdGetPageVersionById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import org.eclipse.persistence.config.QueryHints;

public class GetPageDetailsByIdGetPageVersionById {

    public static TypedQuery<PageVersion> getPageDetailsByIdGetPageVersionById(EntityManager em, int id) {
        String jpql = "SELECT v FROM PageVersion v WHERE v.pageTemplate.isArchived = false AND v.pageId = :id ORDER BY CASE WHEN v.workFlowStatusId = 1 THEN 1 ELSE 0 END DESC, CASE WHEN v.workFlowStatusId = 4 THEN 1 ELSE 0 END DESC, v.createDate DESC";
        TypedQuery<PageVersion> query = em.createQuery(jpql, PageVersion.class);
        query.setParameter("id", id);
        query.setMaxResults(1);
        query.setHint(QueryHints.BATCH_TYPE, "IN");
        query.setHint(QueryHints.BATCH, "v.creator");
        query.setHint(QueryHints.BATCH, "v.pageTemplate");
        query.setHint(QueryHints.BATCH, "v.page");
        query.setHint(QueryHints.BATCH, "v.page.creator");
        query.setHint(QueryHints.BATCH, "v.page.pageTags");
        query.setHint(QueryHints.BATCH, "v.page.pageTags.tag");
        query.setHint(QueryHints.BATCH, "v.openGraphImageAsset");
        query.setHint(QueryHints.BATCH, "v.openGraphImageAsset.creator");
        return query;
    }
}
```

FILE: GetPageDetailsByIdGetPageVersionById.jpql | JpqlQuery
```
SELECT v FROM PageVersion v WHERE v.pageTemplate.isArchived = false AND v.pageId = :id ORDER BY CASE WHEN v.workFlowStatusId = 1 THEN 1 ELSE 0 END DESC, CASE WHEN v.workFlowStatusId = 4 THEN 1 ELSE 0 END DESC, v.createDate DESC
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import org.eclipse.persistence.config.QueryHints;

public class GetPageDirectoryAccessDetailsByPageDirectoryId {

    public static TypedQuery<PageDirectory> getPageDirectoryAccessDetailsByPageDirectoryId(EntityManager em, int pageDirectoryId) {
        String jpql = "SELECT d FROM PageDirectory d WHERE d.pageDirectoryId = :pageDirectoryId";
        TypedQuery<PageDirectory> query = em.createQuery(jpql, PageDirectory.class);
        query.setParameter("pageDirectoryId", pageDirectoryId);
        query.setHint(QueryHints.BATCH_TYPE, "IN");
        query.setHint(QueryHints.BATCH, "d.accessRules");
        return query;
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId.jpql | JpqlQuery
```
SELECT d FROM PageDirectory d WHERE d.pageDirectoryId = :pageDirectoryId
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdMapInheritedRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import org.eclipse.persistence.config.QueryHints;

public class GetPageDirectoryAccessDetailsByPageDirectoryIdMapInheritedRules {

    public static TypedQuery<PageDirectoryClosure> getPageDirectoryAccessDetailsByPageDirectoryIdMapInheritedRules(EntityManager em, int pageDirectoryId) {
        String jpql = "SELECT d FROM PageDirectoryClosure d WHERE d.descendantPageDirectoryId = :pageDirectoryId AND d.ancestorPageDirectoryId <> d.descendantPageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.pageDirectoryId = d.ancestorPageDirectoryId) ORDER BY d.distance DESC, d.ancestorPageDirectoryId, d.descendantPageDirectoryId";
        TypedQuery<PageDirectoryClosure> query = em.createQuery(jpql, PageDirectoryClosure.class);
        query.setParameter("pageDirectoryId", pageDirectoryId);
        query.setHint(QueryHints.BATCH_TYPE, "IN");
        query.setHint(QueryHints.BATCH, "d.ancestorPageDirectory");
        query.setHint(QueryHints.BATCH, "d.ancestorPageDirectory.accessRules");
        query.setHint(QueryHints.BATCH, "d.ancestorPageDirectory.pageDirectoryPath");
        return query;
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdMapInheritedRules.jpql | JpqlQuery
```
SELECT d FROM PageDirectoryClosure d WHERE d.descendantPageDirectoryId = :pageDirectoryId AND d.ancestorPageDirectoryId <> d.descendantPageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.pageDirectoryId = d.ancestorPageDirectoryId) ORDER BY d.distance DESC, d.ancestorPageDirectoryId, d.descendantPageDirectoryId
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageDirectoryEntityMicroSummariesByIdRange {

    public static Query getPageDirectoryEntityMicroSummariesByIdRange(EntityManager em, Collection<Integer> pageDirectoryIds) {
        String jpql = "SELECT d.pageDirectoryId, COALESCE(d.name, d.urlPath) FROM PageDirectory d WHERE d.pageDirectoryId IN :pageDirectoryIds";
        Query query = em.createQuery(jpql);
        query.setParameter("pageDirectoryIds", pageDirectoryIds);
        return query;
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRange.jpql | JpqlQuery
```
SELECT d.pageDirectoryId, COALESCE(d.name, d.urlPath) FROM PageDirectory d WHERE d.pageDirectoryId IN :pageDirectoryIds
```

FILE: GetPageDirectoryTree.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageDirectoryTree {

    public static Query getPageDirectoryTree(EntityManager em) {
        String jpql = "SELECT c, d, SIZE(d.pages) FROM PageDirectory d JOIN d.creator c";
        Query query = em.createQuery(jpql);
        return query;
    }
}
```

FILE: GetPageDirectoryTree.jpql | JpqlQuery
```
SELECT c, d, SIZE(d.pages) FROM PageDirectory d JOIN d.creator c
```

FILE: GetPageRegionDetailsByPageVersionIdGetPageVersionBlocks.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRegionDetailsByPageVersionIdGetPageVersionBlocks {

    public static TypedQuery<PageVersionBlock> getPageRegionDetailsByPageVersionIdGetPageVersionBlocks(EntityManager em, int pageVersionId) {
        String jpql = "SELECT m FROM PageVersionBlock m WHERE m.pageBlockType.isArchived = false AND m.pageVersionId = :pageVersionId";
        TypedQuery<PageVersionBlock> query = em.createQuery(jpql, PageVersionBlock.class);
        query.setParameter("pageVersionId", pageVersionId);
        return query;
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdGetPageVersionBlocks.jpql | JpqlQuery
```
SELECT m FROM PageVersionBlock m WHERE m.pageBlockType.isArchived = false AND m.pageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdQueryPage.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import org.eclipse.persistence.config.QueryHints;

public class GetPageRenderDetailsByIdQueryPage {

    public static TypedQuery<PageVersion> getPageRenderDetailsByIdQueryPage(EntityManager em, int pageId, int pageVersionId) {
        String jpql = "SELECT v FROM PageVersion v WHERE v.pageTemplate.isArchived = false AND v.pageId = :pageId AND v.pageVersionId = :pageVersionId";
        TypedQuery<PageVersion> query = em.createQuery(jpql, PageVersion.class);
        query.setParameter("pageId", pageId);
        query.setParameter("pageVersionId", pageVersionId);
        query.setMaxResults(1);
        query.setHint(QueryHints.BATCH_TYPE, "IN");
        query.setHint(QueryHints.BATCH, "v.page");
        query.setHint(QueryHints.BATCH, "v.openGraphImageAsset");
        query.setHint(QueryHints.BATCH, "v.pageTemplate");
        query.setHint(QueryHints.BATCH, "v.pageTemplate.pageTemplateRegions");
        return query;
    }
}
```

FILE: GetPageRenderDetailsByIdQueryPage.jpql | JpqlQuery
```
SELECT v FROM PageVersion v WHERE v.pageTemplate.isArchived = false AND v.pageId = :pageId AND v.pageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdGetPageBlocks.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByIdGetPageBlocks {

    public static TypedQuery<PageVersionBlock> getPageRenderDetailsByIdGetPageBlocks(EntityManager em, int pageVersionId) {
        String jpql = "SELECT m FROM PageVersionBlock m WHERE m.pageBlockType.isArchived = false AND m.pageVersionId = :pageVersionId";
        TypedQuery<PageVersionBlock> query = em.createQuery(jpql, PageVersionBlock.class);
        query.setParameter("pageVersionId", pageVersionId);
        return query;
    }
}
```

FILE: GetPageRenderDetailsByIdGetPageBlocks.jpql | JpqlQuery
```
SELECT m FROM PageVersionBlock m WHERE m.pageBlockType.isArchived = false AND m.pageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdRangeGetPageBlocks.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetPageRenderDetailsByIdRangeGetPageBlocks {

    public static TypedQuery<PageVersionBlock> getPageRenderDetailsByIdRangeGetPageBlocks(EntityManager em, Collection<Integer> versionIds) {
        String jpql = "SELECT m FROM PageVersionBlock m WHERE m.pageBlockType.isArchived = false AND m.pageVersionId IN :versionIds";
        TypedQuery<PageVersionBlock> query = em.createQuery(jpql, PageVersionBlock.class);
        query.setParameter("versionIds", versionIds);
        return query;
    }
}
```

FILE: GetPageRenderDetailsByIdRangeGetPageBlocks.jpql | JpqlQuery
```
SELECT m FROM PageVersionBlock m WHERE m.pageBlockType.isArchived = false AND m.pageVersionId IN :versionIds
```

FILE: GetPageRenderSummaryByIdQueryPage.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import org.eclipse.persistence.config.QueryHints;

public class GetPageRenderSummaryByIdQueryPage {

    public static TypedQuery<PageVersion> getPageRenderSummaryByIdQueryPage(EntityManager em, int pageId, int pageVersionId) {
        String jpql = "SELECT v FROM PageVersion v WHERE v.pageTemplate.isArchived = false AND v.pageId = :pageId AND v.pageVersionId = :pageVersionId";
        TypedQuery<PageVersion> query = em.createQuery(jpql, PageVersion.class);
        query.setParameter("pageId", pageId);
        query.setParameter("pageVersionId", pageVersionId);
        query.setMaxResults(1);
        query.setHint(QueryHints.BATCH_TYPE, "IN");
        query.setHint(QueryHints.BATCH, "v.openGraphImageAsset");
        return query;
    }
}
```

FILE: GetPageRenderSummaryByIdQueryPage.jpql | JpqlQuery
```
SELECT v FROM PageVersion v WHERE v.pageTemplate.isArchived = false AND v.pageId = :pageId AND v.pageVersionId = :pageVersionId
```

FILE: GetPageRouteLookupGetPages.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import org.eclipse.persistence.config.QueryHints;

public class GetPageRouteLookupGetPages {

    public static TypedQuery<Page> getPageRouteLookupGetPages(EntityManager em) {
        String jpql = "SELECT p FROM Page p ORDER BY p.pageId";
        TypedQuery<Page> query = em.createQuery(jpql, Page.class);
        query.setHint(QueryHints.BATCH_TYPE, "IN");
        query.setHint(QueryHints.BATCH, "p.accessRules");
        return query;
    }
}
```

FILE: GetPageRouteLookupGetPages.jpql | JpqlQuery
```
SELECT p FROM Page p ORDER BY p.pageId
```

FILE: GetPageRouteLookupGetPageVersions.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupGetPageVersions {

    public static Query getPageRouteLookupGetPageVersions(EntityManager em) {
        String jpql = "SELECT v.pageId, v.pageVersionId, v.title, v.workFlowStatusId, v.createDate, v.excludeFromSitemap, v.pageTemplateId FROM PageVersion v WHERE v.pageTemplate.isArchived = false";
        Query query = em.createQuery(jpql);
        return query;
    }
}
```

FILE: GetPageRouteLookupGetPageVersions.jpql | JpqlQuery
```
SELECT v.pageId, v.pageVersionId, v.title, v.workFlowStatusId, v.createDate, v.excludeFromSitemap, v.pageTemplateId FROM PageVersion v WHERE v.pageTemplate.isArchived = false
```

FILE: GetPageRouteLookupGetPageTemplates.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupGetPageTemplates {

    public static Query getPageRouteLookupGetPageTemplates(EntityManager em) {
        String jpql = "SELECT t.pageTemplateId, CASE WHEN EXISTS (SELECT s FROM PageTemplateRegion s WHERE s.pageTemplateId = t.pageTemplateId AND s.isCustomEntityRegion = false) THEN TRUE ELSE FALSE END, CASE WHEN EXISTS (SELECT s2 FROM PageTemplateRegion s2 WHERE s2.pageTemplateId = t.pageTemplateId AND s2.isCustomEntityRegion = true) THEN TRUE ELSE FALSE END FROM PageTemplate t WHERE t.isArchived = false";
        Query query = em.createQuery(jpql);
        return query;
    }
}
```

FILE: GetPageRouteLookupGetPageTemplates.jpql | JpqlQuery
```
SELECT t.pageTemplateId, CASE WHEN EXISTS (SELECT s FROM PageTemplateRegion s WHERE s.pageTemplateId = t.pageTemplateId AND s.isCustomEntityRegion = false) THEN TRUE ELSE FALSE END, CASE WHEN EXISTS (SELECT s2 FROM PageTemplateRegion s2 WHERE s2.pageTemplateId = t.pageTemplateId AND s2.isCustomEntityRegion = true) THEN TRUE ELSE FALSE END FROM PageTemplate t WHERE t.isArchived = false
```

FILE: GetPageRouteLookupGetAccessRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupGetAccessRules {

    public static TypedQuery<PageAccessRule> getPageRouteLookupGetAccessRules(EntityManager em) {
        String jpql = "SELECT r FROM PageAccessRule r ORDER BY r.userAreaCode, r.roleId";
        TypedQuery<PageAccessRule> query = em.createQuery(jpql, PageAccessRule.class);
        return query;
    }
}
```

FILE: GetPageRouteLookupGetAccessRules.jpql | JpqlQuery
```
SELECT r FROM PageAccessRule r ORDER BY r.userAreaCode, r.roleId
```

FILE: GetPageSummariesByIdRangeQueryPages.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetPageSummariesByIdRangeQueryPages {

    public static TypedQuery<Page> getPageSummariesByIdRangeQueryPages(EntityManager em, short publishStatusQueryId, Collection<Integer> pageIds) {
        String jpql = "SELECT p.page FROM PagePublishStatusQuery p WHERE p.publishStatusQueryId = :publishStatusQueryId AND p.pageVersion.pageTemplate.isArchived = false AND p.pageId IN :pageIds";
        TypedQuery<Page> query = em.createQuery(jpql, Page.class);
        query.setParameter("publishStatusQueryId", publishStatusQueryId);
        query.setParameter("pageIds", pageIds);
        return query;
    }
}
```

FILE: GetPageSummariesByIdRangeQueryPages.jpql | JpqlQuery
```
SELECT p.page FROM PagePublishStatusQuery p WHERE p.publishStatusQueryId = :publishStatusQueryId AND p.pageVersion.pageTemplate.isArchived = false AND p.pageId IN :pageIds
```

FILE: GetPageTemplateDetailsById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import org.eclipse.persistence.config.QueryHints;

public class GetPageTemplateDetailsById {

    public static TypedQuery<PageTemplate> getPageTemplateDetailsById(EntityManager em, int pageTemplateId) {
        String jpql = "SELECT t FROM PageTemplate t WHERE t.pageTemplateId = :pageTemplateId";
        TypedQuery<PageTemplate> query = em.createQuery(jpql, PageTemplate.class);
        query.setParameter("pageTemplateId", pageTemplateId);
        query.setHint(QueryHints.BATCH_TYPE, "IN");
        query.setHint(QueryHints.BATCH, "t.pageTemplateRegions");
        return query;
    }
}
```

FILE: GetPageTemplateDetailsById.jpql | JpqlQuery
```
SELECT t FROM PageTemplate t WHERE t.pageTemplateId = :pageTemplateId
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageVersionBlockEntityMicroSummariesByIdRange {

    public static Query getPageVersionBlockEntityMicroSummariesByIdRange(EntityManager em, Collection<Integer> pageVersionBlockIds) {
        String jpql = "SELECT m.pageVersionBlockId, v.pageId, v.title, CASE WHEN NOT EXISTS (SELECT q FROM PagePublishStatusQuery q WHERE q.pageVersionId = v.pageVersionId) THEN TRUE ELSE FALSE END FROM PageVersionBlock m JOIN m.pageVersion v JOIN m.pageBlockType t WHERE t.isArchived = false AND m.pageVersionBlockId IN :pageVersionBlockIds";
        Query query = em.createQuery(jpql);
        query.setParameter("pageVersionBlockIds", pageVersionBlockIds);
        return query;
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRange.jpql | JpqlQuery
```
SELECT m.pageVersionBlockId, v.pageId, v.title, CASE WHEN NOT EXISTS (SELECT q FROM PagePublishStatusQuery q WHERE q.pageVersionId = v.pageVersionId) THEN TRUE ELSE FALSE END FROM PageVersionBlock m JOIN m.pageVersion v JOIN m.pageBlockType t WHERE t.isArchived = false AND m.pageVersionBlockId IN :pageVersionBlockIds
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryBlock.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockRenderDetailsByIdQueryBlock {

    public static Query getPageVersionBlockRenderDetailsByIdQueryBlock(EntityManager em, int pageVersionBlockId) {
        String jpql = "SELECT b, t.fileName FROM PageVersionBlock b JOIN b.pageBlockType t WHERE t.isArchived = false AND b.pageVersionBlockId = :pageVersionBlockId";
        Query query = em.createQuery(jpql);
        query.setParameter("pageVersionBlockId", pageVersionBlockId);
        return query;
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryBlock.jpql | JpqlQuery
```
SELECT b, t.fileName FROM PageVersionBlock b JOIN b.pageBlockType t WHERE t.isArchived = false AND b.pageVersionBlockId = :pageVersionBlockId
```

FILE: GetPageVersionBlockRenderDetailsByIdGetOrderedBlockIds.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockRenderDetailsByIdGetOrderedBlockIds {

    public static Query getPageVersionBlockRenderDetailsByIdGetOrderedBlockIds(EntityManager em, int pageVersionId, int pageTemplateRegionId) {
        String jpql = "SELECT m.pageVersionBlockId FROM PageVersionBlock m WHERE m.pageBlockType.isArchived = false AND m.pageVersionId = :pageVersionId AND m.pageTemplateRegionId = :pageTemplateRegionId ORDER BY m.ordering";
        Query query = em.createQuery(jpql);
        query.setParameter("pageVersionId", pageVersionId);
        query.setParameter("pageTemplateRegionId", pageTemplateRegionId);
        return query;
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdGetOrderedBlockIds.jpql | JpqlQuery
```
SELECT m.pageVersionBlockId FROM PageVersionBlock m WHERE m.pageBlockType.isArchived = false AND m.pageVersionId = :pageVersionId AND m.pageTemplateRegionId = :pageTemplateRegionId ORDER BY m.ordering
```

FILE: GetPageVersionEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageVersionEntityMicroSummariesByIdRange {

    public static Query getPageVersionEntityMicroSummariesByIdRange(EntityManager em, Collection<Integer> pageVersionIds) {
        String jpql = "SELECT v.pageVersionId, v.pageId, v.title, CASE WHEN NOT EXISTS (SELECT q FROM PagePublishStatusQuery q WHERE q.pageVersionId = v.pageVersionId) THEN TRUE ELSE FALSE END FROM PageVersion v WHERE v.pageVersionId IN :pageVersionIds";
        Query query = em.createQuery(jpql);
        query.setParameter("pageVersionIds", pageVersionIds);
        return query;
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRange.jpql | JpqlQuery
```
SELECT v.pageVersionId, v.pageId, v.title, CASE WHEN NOT EXISTS (SELECT q FROM PagePublishStatusQuery q WHERE q.pageVersionId = v.pageVersionId) THEN TRUE ELSE FALSE END FROM PageVersion v WHERE v.pageVersionId IN :pageVersionIds
```

FILE: GetPageVersionSummariesByPageIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import org.eclipse.persistence.config.QueryHints;

public class GetPageVersionSummariesByPageIdQuery {

    public static TypedQuery<PageVersion> getPageVersionSummariesByPageIdQuery(EntityManager em, int id) {
        String jpql = "SELECT v FROM PageVersion v WHERE v.pageTemplate.isArchived = false AND v.pageId = :id ORDER BY CASE WHEN v.workFlowStatusId = 1 THEN 1 ELSE 0 END DESC, v.createDate DESC";
        TypedQuery<PageVersion> query = em.createQuery(jpql, PageVersion.class);
        query.setParameter("id", id);
        query.setHint(QueryHints.BATCH_TYPE, "IN");
        query.setHint(QueryHints.BATCH, "v.creator");
        query.setHint(QueryHints.BATCH, "v.pageTemplate");
        query.setHint(QueryHints.BATCH, "v.openGraphImageAsset");
        return query;
    }
}
```

FILE: GetPageVersionSummariesByPageIdQuery.jpql | JpqlQuery
```
SELECT v FROM PageVersion v WHERE v.pageTemplate.isArchived = false AND v.pageId = :id ORDER BY CASE WHEN v.workFlowStatusId = 1 THEN 1 ELSE 0 END DESC, v.createDate DESC
```

FILE: GetRoleDetailsByRoleCodeGetRoleCodes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetRoleDetailsByRoleCodeGetRoleCodes {

    public static TypedQuery<Role> getRoleDetailsByRoleCodeGetRoleCodes(EntityManager em) {
        String jpql = "SELECT r FROM Role r WHERE r.roleCode IS NOT NULL";
        TypedQuery<Role> query = em.createQuery(jpql, Role.class);
        return query;
    }
}
```

FILE: GetRoleDetailsByRoleCodeGetRoleCodes.jpql | JpqlQuery
```
SELECT r FROM Role r WHERE r.roleCode IS NOT NULL
```

FILE: GetUpdateCurrentUserCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdateCurrentUserCommandById {

    public static Query getUpdateCurrentUserCommandById(EntityManager em, int userId) {
        String jpql = "SELECT u.email, u.firstName, u.lastName FROM User u WHERE u.isSystemAccount = false AND u.deletedDate IS NULL AND u.deactivatedDate IS NULL AND u.userId = :userId";
        Query query = em.createQuery(jpql);
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: GetUpdateCurrentUserCommandById.jpql | JpqlQuery
```
SELECT u.email, u.firstName, u.lastName FROM User u WHERE u.isSystemAccount = false AND u.deletedDate IS NULL AND u.deactivatedDate IS NULL AND u.userId = :userId
```

FILE: GetUpdatePageAccessRuleSetCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import org.eclipse.persistence.config.QueryHints;

public class GetUpdatePageAccessRuleSetCommandById {

    public static TypedQuery<Page> getUpdatePageAccessRuleSetCommandById(EntityManager em, int id) {
        String jpql = "SELECT p FROM Page p WHERE p.pageId = :id";
        TypedQuery<Page> query = em.createQuery(jpql, Page.class);
        query.setParameter("id", id);
        query.setHint(QueryHints.BATCH_TYPE, "IN");
        query.setHint(QueryHints.BATCH, "p.accessRules");
        return query;
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandById.jpql | JpqlQuery
```
SELECT p FROM Page p WHERE p.pageId = :id
```

FILE: GetUpdatePageCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import org.eclipse.persistence.config.QueryHints;

public class GetUpdatePageCommandById {

    public static TypedQuery<Page> getUpdatePageCommandById(EntityManager em, int id) {
        String jpql = "SELECT p FROM Page p WHERE p.pageId = :id";
        TypedQuery<Page> query = em.createQuery(jpql, Page.class);
        query.setParameter("id", id);
        query.setHint(QueryHints.BATCH_TYPE, "IN");
        query.setHint(QueryHints.BATCH, "p.pageTags");
        query.setHint(QueryHints.BATCH, "p.pageTags.tag");
        return query;
    }
}
```

FILE: GetUpdatePageCommandById.jpql | JpqlQuery
```
SELECT p FROM Page p WHERE p.pageId = :id
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import org.eclipse.persistence.config.QueryHints;

public class GetUpdatePageDirectoryAccessRuleSetCommandById {

    public static TypedQuery<PageDirectory> getUpdatePageDirectoryAccessRuleSetCommandById(EntityManager em, int id) {
        String jpql = "SELECT d FROM PageDirectory d WHERE d.pageDirectoryId = :id";
        TypedQuery<PageDirectory> query = em.createQuery(jpql, PageDirectory.class);
        query.setParameter("id", id);
        query.setHint(QueryHints.BATCH_TYPE, "IN");
        query.setHint(QueryHints.BATCH, "d.accessRules");
        return query;
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandById.jpql | JpqlQuery
```
SELECT d FROM PageDirectory d WHERE d.pageDirectoryId = :id
```

FILE: GetUpdatePageDirectoryCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryCommandById {

    public static TypedQuery<PageDirectory> getUpdatePageDirectoryCommandById(EntityManager em, int id) {
        String jpql = "SELECT d FROM PageDirectory d WHERE d.pageDirectoryId = :id";
        TypedQuery<PageDirectory> query = em.createQuery(jpql, PageDirectory.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetUpdatePageDirectoryCommandById.jpql | JpqlQuery
```
SELECT d FROM PageDirectory d WHERE d.pageDirectoryId = :id
```

FILE: GetUpdatePageDraftVersionCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageDraftVersionCommandById {

    public static Query getUpdatePageDraftVersionCommandById(EntityManager em, int id, int draft) {
        String jpql = "SELECT v.metaDescription, v.openGraphDescription, v.openGraphImageId, v.openGraphTitle, v.pageId, CASE WHEN v.excludeFromSitemap = false THEN TRUE ELSE FALSE END, v.title FROM PageVersion v WHERE v.pageTemplate.isArchived = false AND v.pageId = :id AND v.workFlowStatusId = :draft";
        Query query = em.createQuery(jpql);
        query.setParameter("id", id);
        query.setParameter("draft", draft);
        return query;
    }
}
```

FILE: GetUpdatePageDraftVersionCommandById.jpql | JpqlQuery
```
SELECT v.metaDescription, v.openGraphDescription, v.openGraphImageId, v.openGraphTitle, v.pageId, CASE WHEN v.excludeFromSitemap = false THEN TRUE ELSE FALSE END, v.title FROM PageVersion v WHERE v.pageTemplate.isArchived = false AND v.pageId = :id AND v.workFlowStatusId = :draft
```

FILE: GetUpdatePageVersionBlockCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageVersionBlockCommandById {

    public static Query getUpdatePageVersionBlockCommandById(EntityManager em, int id) {
        String jpql = "SELECT b, t.fileName FROM PageVersionBlock b JOIN b.pageBlockType t WHERE b.pageVersionBlockId = :id";
        Query query = em.createQuery(jpql);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetUpdatePageVersionBlockCommandById.jpql | JpqlQuery
```
SELECT b, t.fileName FROM PageVersionBlock b JOIN b.pageBlockType t WHERE b.pageVersionBlockId = :id
```

FILE: GetUpdateUserCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdateUserCommandById {

    public static TypedQuery<User> getUpdateUserCommandById(EntityManager em, int id) {
        String jpql = "SELECT u FROM User u WHERE u.deletedDate IS NULL AND u.isSystemAccount = false AND u.userId = :id";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetUpdateUserCommandById.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.deletedDate IS NULL AND u.isSystemAccount = false AND u.userId = :id
```

FILE: GetUserDetailsById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import org.eclipse.persistence.config.QueryHints;

public class GetUserDetailsById {

    public static TypedQuery<User> getUserDetailsById(EntityManager em, int userId) {
        String jpql = "SELECT u FROM User u WHERE u.userId = :userId";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("userId", userId);
        query.setHint(QueryHints.BATCH_TYPE, "IN");
        query.setHint(QueryHints.BATCH, "u.creator");
        query.setHint(QueryHints.BATCH, "u.role");
        return query;
    }
}
```

FILE: GetUserDetailsById.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.userId = :userId
```

FILE: GetUserMicroSummaryByEmail.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByEmail {

    public static TypedQuery<User> getUserMicroSummaryByEmail(EntityManager em, String userAreaCode, String email) {
        String jpql = "SELECT u FROM User u WHERE u.userAreaCode = :userAreaCode AND u.email = :email";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("userAreaCode", userAreaCode);
        query.setParameter("email", email);
        return query;
    }
}
```

FILE: GetUserMicroSummaryByEmail.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.userAreaCode = :userAreaCode AND u.email = :email
```

FILE: GetUserMicroSummaryByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByIdQuery {

    public static TypedQuery<User> getUserMicroSummaryByIdQuery(EntityManager em, int userId) {
        String jpql = "SELECT u FROM User u WHERE u.userId = :userId";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: GetUserMicroSummaryByIdQuery.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.userId = :userId
```

FILE: GetUserMicroSummaryByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByUsername {

    public static TypedQuery<User> getUserMicroSummaryByUsername(EntityManager em, String userAreaCode, String uniqueUsername) {
        String jpql = "SELECT u FROM User u WHERE u.userAreaCode = :userAreaCode AND u.uniqueUsername = :uniqueUsername";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("userAreaCode", userAreaCode);
        query.setParameter("uniqueUsername", uniqueUsername);
        return query;
    }
}
```

FILE: GetUserMicroSummaryByUsername.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.userAreaCode = :userAreaCode AND u.uniqueUsername = :uniqueUsername
```

FILE: GetUserSummaryById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import org.eclipse.persistence.config.QueryHints;

public class GetUserSummaryById {

    public static TypedQuery<User> getUserSummaryById(EntityManager em, int userId) {
        String jpql = "SELECT u FROM User u WHERE u.userId = :userId";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("userId", userId);
        query.setHint(QueryHints.BATCH_TYPE, "IN");
        query.setHint(QueryHints.BATCH, "u.role");
        query.setHint(QueryHints.BATCH, "u.creator");
        return query;
    }
}
```

FILE: GetUserSummaryById.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.userId = :userId
```

FILE: ValidateUserAccountVerificationByEmailRunAdditionalValidation.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class ValidateUserAccountVerificationByEmailRunAdditionalValidation {

    public static Query validateUserAccountVerificationByEmailRunAdditionalValidation(EntityManager em, int userId) {
        String jpql = "SELECT u.email FROM User u WHERE u.userId = :userId";
        Query query = em.createQuery(jpql);
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: ValidateUserAccountVerificationByEmailRunAdditionalValidation.jpql | JpqlQuery
```
SELECT u.email FROM User u WHERE u.userId = :userId
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder with the user's account email address. It was not used for the translation and is not repeated here.",
    "The interface supplied environment details: working directory, platform, OS, shell, current date and the model name. Only the model name was used, to fill the 'model' field of this report."
  ],
  "assumptions": [
    "All classes are in package Shop, as the answer form states twice. The C# namespace Cofoundry.Domain.Data was not used as the package.",
    "Java fields and properties carry the C# property names with the first letter lowercased (JavaBeans convention), e.g. UserId -> userId with getUserId/setUserId. IETFLanguageTag became ietfLanguageTag. Boolean getters keep the get prefix (getIsArchived). JPQL refers to these field names; access type is FIELD.",
    "The table User is mapped with a delimited name (\"\\\"User\\\"\") because USER is a reserved word in T-SQL. Every table carries schema \"{{schema}}\".",
    "Each foreign key column is mapped twice: once as a basic field (e.g. creatorId), once as a read-only @ManyToOne/@OneToOne navigation (insertable=false, updatable=false) on the same column. This mirrors the EF scalar-plus-navigation pairs. Collections are @OneToMany(mappedBy=...).",
    "Composite keys use @IdClass with separate id classes (RolePermissionId, ImageAssetTagId, ImageAssetGroupItemId, PageDirectoryClosureId, PageTagId, PageGroupItemId, PagePublishStatusQueryId). They are delivered with role JavaEntity.",
    "Type mapping: datetime2 -> java.time.LocalDateTime, binary(32) -> byte[], bigint -> long, smallint -> short, bit -> boolean. User.IsSystemAccount (nullable bit column) -> Boolean and PageDirectory.AccessRuleViolationActionId (nullable int column) -> Integer, so NULLs can be read. Filters such as u.isSystemAccount = false exclude NULL rows, exactly as EF's '= CAST(0 AS bit)' does.",
    "All to-one navigations are declared LAZY. Without weaving EclipseLink loads them eagerly in extra statements; this changes no rows of the main query.",
    "EF Include/ThenInclude is translated as EclipseLink batch-fetch hints (eclipselink.batch with batch type IN), not JOIN FETCH. This avoids duplicate roots and avoids losing rows for optional navigations. Where EF adds key ordering for a collection include, the primary key is appended to the ORDER BY as a tie-break.",
    "AsNoTracking has no translation. FirstOrDefault becomes setMaxResults(1). SingleOrDefault/ToDictionary/ToArray are left to the caller, so those queries return every matching row and no limit is set. Paging in ToPagedResultAsync is left to the caller.",
    "Query class names are the handler name without 'QueryHandler', followed by the name of the private method that holds the query ('Async' dropped). Nothing is appended when the query sits in ExecuteAsync. The static method name is the class name with a lowercase first letter.",
    "Method parameters are named after the source values without their owner object: query.PageId -> pageId, query.Id -> id, query.UserId -> userId, page.PageVersionId -> pageVersionId, pageVersionBlock.PageVersionId / PageTemplateRegionId -> pageVersionId / pageTemplateRegionId. Locals the excerpt evaluates before the query (pageVersionId, userId, publishStatusQueryId, draft) are method parameters as well.",
    "Inline enum constants are written as literals, taking Cofoundry's WorkFlowStatus values to be Draft = 1 and Published = 4. They are used in the ORDER BY of GetPageDetailsByIdGetPageVersionById and GetPageVersionSummariesByPageIdQuery.",
    "Projections into DTOs or anonymous types return jakarta.persistence.Query (Object[] rows, columns in the order of the C# initializer). Boolean expressions in a projection (!ExcludeFromSitemap, Any(...), Count == 0) are written as CASE WHEN ... THEN TRUE ELSE FALSE END. Count() over a navigation is written as SIZE(...). Required navigations in a projection are written as inner JOINs, as EF does for required foreign keys.",
    "Client-side constants (definition.Name, definition.EntityDefinitionCode) are not added to the SQL projections of the micro-summary queries. Only the database columns are selected and the collection of ids is the only parameter.",
    "Collection parameters are java.util.Collection<Integer>. An empty collection is passed through to EclipseLink as is. EF would return no rows for an empty list.",
    "Queries the excerpt leaves out or comments out were not translated. These are GetPageRegionDetailsByPageVersionId.GetRegionsAsync, the non-SpecificVersion branches of the PageRenderDetails/PageRenderSummary handlers, GetPageRenderDetailsByIdRange.GetPagesAsync, the NumPages CountAsync in GetPageTemplateDetailsById, and the in-memory LINQ.",
    "No native SQL was needed, so there are no SqlQuery files.",
    "Self-contained entity helper methods (User.isEnabled/canSignIn, getId, getVersionBlockId, PageTemplate.isCustomEntityTemplate, Permission.getUniqueCode/getRequiredUniqueCode) are kept as plain Java methods. Methods that depend on types outside the excerpt (Role.IsAnonymousRole/IsSuperAdminRole) are left out."
  ]
}
```