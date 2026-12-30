FILE: EmailDomain.java | JavaEntity

```java
package Shop;

import jakarta.persistence.*;
import java.util.Date;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "{{schema}}.EmailDomain")
public class EmailDomain {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "EmailDomainId")
    private Integer emailDomainId;

    @Basic
    @Column(name = "Name", nullable = false, length = 255)
    private String name;

    @Basic
    @Column(name = "NameHash", nullable = false)
    private byte[] nameHash;

    @Temporal(TemporalType.TIMESTAMP)
    @Column(name = "CreateDate", nullable = false)
    private Date createDate;

    @OneToMany(mappedBy = "emailDomain")
    private List<User> users = new ArrayList<>();

    public Integer getEmailDomainId() { return emailDomainId; }
    public void setEmailDomainId(Integer emailDomainId) { this.emailDomainId = emailDomainId; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public byte[] getNameHash() { return nameHash; }
    public void setNameHash(byte[] nameHash) { this.nameHash = nameHash; }
    public Date getCreateDate() { return createDate; }
    public void setCreateDate(Date createDate) { this.createDate = createDate; }
    public List<User> getUsers() { return users; }
    public void setUsers(List<User> users) { this.users = users; }
}
```

FILE: User.java | JavaEntity

```java
package Shop;

import jakarta.persistence.*;
import java.util.Date;

@Entity
@Table(name = "{{schema}}.User")
public class User {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "UserId")
    private Integer userId;

    @Basic
    @Column(name = "FirstName", length = 32)
    private String firstName;

    @Basic
    @Column(name = "LastName", length = 32)
    private String lastName;

    @Basic
    @Column(name = "DisplayName", length = 150)
    private String displayName;

    @Basic
    @Column(name = "Email", length = 150)
    private String email;

    @Basic
    @Column(name = "UniqueEmail", length = 150)
    private String uniqueEmail;

    @Basic
    @Column(name = "Username", nullable = false, length = 150)
    private String username;

    @Basic
    @Column(name = "UniqueUsername", nullable = false, length = 150)
    private String uniqueUsername;

    @Basic
    @Column(name = "EmailDomainId")
    private Integer emailDomainId;

    @Basic
    @Column(name = "Password")
    private String password;

    @Basic
    @Column(name = "PasswordHashVersion")
    private Integer passwordHashVersion;

    @Basic
    @Column(name = "SecurityStamp", nullable = false)
    private String securityStamp;

    @Temporal(TemporalType.TIMESTAMP)
    @Column(name = "DeletedDate")
    private Date deletedDate;

    @Temporal(TemporalType.TIMESTAMP)
    @Column(name = "DeactivatedDate")
    private Date deactivatedDate;

    @Temporal(TemporalType.TIMESTAMP)
    @Column(name = "LastPasswordChangeDate", nullable = false)
    private Date lastPasswordChangeDate;

    @Temporal(TemporalType.TIMESTAMP)
    @Column(name = "LastSignInDate")
    private Date lastSignInDate;

    @Temporal(TemporalType.TIMESTAMP)
    @Column(name = "PreviousSignInDate")
    private Date previousSignInDate;

    @Basic
    @Column(name = "RequirePasswordChange", nullable = false)
    private Boolean requirePasswordChange;

    @Basic
    @Column(name = "RoleId", nullable = false)
    private Integer roleId;

    @Basic
    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String userAreaCode;

    @Basic
    @Column(name = "IsSystemAccount")
    private Boolean isSystemAccount;

    @Temporal(TemporalType.TIMESTAMP)
    @Column(name = "AccountVerifiedDate")
    private Date accountVerifiedDate;

    @Temporal(TemporalType.TIMESTAMP)
    @Column(name = "CreateDate", nullable = false)
    private Date createDate;

    @Basic
    @Column(name = "CreatorId")
    private Integer creatorId;

    @ManyToOne
    @JoinColumn(name = "EmailDomainId", insertable = false, updatable = false)
    private EmailDomain emailDomain;

    @ManyToOne
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role role;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    @ManyToOne
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea userArea;

    public Integer getUserId() { return userId; }
    public void setUserId(Integer userId) { this.userId = userId; }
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
    public String getPassword() { return password; }
    public void setPassword(String password) { this.password = password; }
    public Integer getPasswordHashVersion() { return passwordHashVersion; }
    public void setPasswordHashVersion(Integer passwordHashVersion) { this.passwordHashVersion = passwordHashVersion; }
    public String getSecurityStamp() { return securityStamp; }
    public void setSecurityStamp(String securityStamp) { this.securityStamp = securityStamp; }
    public Date getDeletedDate() { return deletedDate; }
    public void setDeletedDate(Date deletedDate) { this.deletedDate = deletedDate; }
    public Date getDeactivatedDate() { return deactivatedDate; }
    public void setDeactivatedDate(Date deactivatedDate) { this.deactivatedDate = deactivatedDate; }
    public Date getLastPasswordChangeDate() { return lastPasswordChangeDate; }
    public void setLastPasswordChangeDate(Date lastPasswordChangeDate) { this.lastPasswordChangeDate = lastPasswordChangeDate; }
    public Date getLastSignInDate() { return lastSignInDate; }
    public void setLastSignInDate(Date lastSignInDate) { this.lastSignInDate = lastSignInDate; }
    public Date getPreviousSignInDate() { return previousSignInDate; }
    public void setPreviousSignInDate(Date previousSignInDate) { this.previousSignInDate = previousSignInDate; }
    public Boolean getRequirePasswordChange() { return requirePasswordChange; }
    public void setRequirePasswordChange(Boolean requirePasswordChange) { this.requirePasswordChange = requirePasswordChange; }
    public Integer getRoleId() { return roleId; }
    public void setRoleId(Integer roleId) { this.roleId = roleId; }
    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
    public Boolean getIsSystemAccount() { return isSystemAccount; }
    public void setIsSystemAccount(Boolean isSystemAccount) { this.isSystemAccount = isSystemAccount; }
    public Date getAccountVerifiedDate() { return accountVerifiedDate; }
    public void setAccountVerifiedDate(Date accountVerifiedDate) { this.accountVerifiedDate = accountVerifiedDate; }
    public Date getCreateDate() { return createDate; }
    public void setCreateDate(Date createDate) { this.createDate = createDate; }
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
    public EmailDomain getEmailDomain() { return emailDomain; }
    public void setEmailDomain(EmailDomain emailDomain) { this.emailDomain = emailDomain; }
    public Role getRole() { return role; }
    public void setRole(Role role) { this.role = role; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
    public UserArea getUserArea() { return userArea; }
    public void setUserArea(UserArea userArea) { this.userArea = userArea; }

    public boolean IsEnabled() {
        return deletedDate == null && deactivatedDate == null;
    }

    public boolean CanSignIn() {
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
@Table(name = "{{schema}}.UserArea")
public class UserArea {

    @Id
    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String userAreaCode;

    @Basic
    @Column(name = "Name", nullable = false, length = 20)
    private String name;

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
@Table(name = "{{schema}}.Role")
public class Role {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "RoleId")
    private Integer roleId;

    @Basic
    @Column(name = "Title", nullable = false, length = 50)
    private String title;

    @Basic
    @Column(name = "RoleCode", length = 3)
    private String roleCode;

    @Basic
    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String userAreaCode;

    @ManyToOne
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea userArea;

    @OneToMany(mappedBy = "role")
    private List<RolePermission> rolePermissions = new ArrayList<>();

    @OneToMany(mappedBy = "role")
    private List<PageAccessRule> pageAccessRules = new ArrayList<>();

    @OneToMany(mappedBy = "role")
    private List<PageDirectoryAccessRule> pageDirectoryAccessRules = new ArrayList<>();

    public Integer getRoleId() { return roleId; }
    public void setRoleId(Integer roleId) { this.roleId = roleId; }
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
import java.util.Locale;

@Entity
@Table(name = "{{schema}}.Permission")
public class Permission {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PermissionId")
    private Integer permissionId;

    @Basic
    @Column(name = "EntityDefinitionCode", length = 6)
    private String entityDefinitionCode;

    @Basic
    @Column(name = "PermissionCode", nullable = false, length = 6)
    private String permissionCode;

    @OneToMany(mappedBy = "permission")
    private List<RolePermission> rolePermissions = new ArrayList<>();

    public Integer getPermissionId() { return permissionId; }
    public void setPermissionId(Integer permissionId) { this.permissionId = permissionId; }
    public String getEntityDefinitionCode() { return entityDefinitionCode; }
    public void setEntityDefinitionCode(String entityDefinitionCode) { this.entityDefinitionCode = entityDefinitionCode; }
    public String getPermissionCode() { return permissionCode; }
    public void setPermissionCode(String permissionCode) { this.permissionCode = permissionCode; }
    public List<RolePermission> getRolePermissions() { return rolePermissions; }
    public void setRolePermissions(List<RolePermission> rolePermissions) { this.rolePermissions = rolePermissions; }

    public String GetUniqueCode() {
        String code = entityDefinitionCode + permissionCode;
        if (code == null) {
            return null;
        }
        return code.toUpperCase(Locale.ROOT);
    }

    public String GetRequiredUniqueCode() {
        String code = GetUniqueCode();
        if (code == null || code.isEmpty()) {
            throw new IllegalStateException("Unique code for permission with id " + permissionId + " is expected to have a value");
        }
        return code;
    }
}
```

FILE: RolePermission.java | JavaEntity

```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "{{schema}}.RolePermission")
@IdClass(RolePermission.RolePermissionId.class)
public class RolePermission {

    @Id
    @Column(name = "RoleId", nullable = false)
    private Integer roleId;

    @Id
    @Column(name = "PermissionId", nullable = false)
    private Integer permissionId;

    @ManyToOne
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role role;

    @ManyToOne
    @JoinColumn(name = "PermissionId", insertable = false, updatable = false)
    private Permission permission;

    public Integer getRoleId() { return roleId; }
    public void setRoleId(Integer roleId) { this.roleId = roleId; }
    public Integer getPermissionId() { return permissionId; }
    public void setPermissionId(Integer permissionId) { this.permissionId = permissionId; }
    public Role getRole() { return role; }
    public void setRole(Role role) { this.role = role; }
    public Permission getPermission() { return permission; }
    public void setPermission(Permission permission) { this.permission = permission; }

    public static class RolePermissionId implements Serializable {
        private Integer roleId;
        private Integer permissionId;

        public RolePermissionId() { }

        public Integer getRoleId() { return roleId; }
        public void setRoleId(Integer roleId) { this.roleId = roleId; }
        public Integer getPermissionId() { return permissionId; }
        public void setPermissionId(Integer permissionId) { this.permissionId = permissionId; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof RolePermissionId other)) return false;
            return Objects.equals(roleId, other.roleId) && Objects.equals(permissionId, other.permissionId);
        }

        @Override
        public int hashCode() { return Objects.hash(roleId, permissionId); }
    }
}
```

FILE: Locale.java | JavaEntity

```java
package Shop;

import jakarta.persistence.*;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "{{schema}}.Locale")
public class Locale {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "LocaleId")
    private Integer localeId;

    @Basic
    @Column(name = "ParentLocaleId")
    private Integer parentLocaleId;

    @Basic
    @Column(name = "IETFLanguageTag", nullable = false, length = 16)
    private String ietfLanguageTag;

    @Basic
    @Column(name = "LocaleName", nullable = false, length = 64)
    private String localeName;

    @Basic
    @Column(name = "IsActive", nullable = false)
    private Boolean isActive;

    @ManyToOne
    @JoinColumn(name = "ParentLocaleId", insertable = false, updatable = false)
    private Locale parentLocale;

    @OneToMany(mappedBy = "parentLocale")
    private List<Locale> childLocales = new ArrayList<>();

    public Integer getLocaleId() { return localeId; }
    public void setLocaleId(Integer localeId) { this.localeId = localeId; }
    public Integer getParentLocaleId() { return parentLocaleId; }
    public void setParentLocaleId(Integer parentLocaleId) { this.parentLocaleId = parentLocaleId; }
    public String getIetfLanguageTag() { return ietfLanguageTag; }
    public void setIetfLanguageTag(String ietfLanguageTag) { this.ietfLanguageTag = ietfLanguageTag; }
    public String getLocaleName() { return localeName; }
    public void setLocaleName(String localeName) { this.localeName = localeName; }
    public Boolean getIsActive() { return isActive; }
    public void setIsActive(Boolean isActive) { this.isActive = isActive; }
    public Locale getParentLocale() { return parentLocale; }
    public void setParentLocale(Locale parentLocale) { this.parentLocale = parentLocale; }
    public List<Locale> getChildLocales() { return childLocales; }
    public void setChildLocales(List<Locale> childLocales) { this.childLocales = childLocales; }
}
```

FILE: Tag.java | JavaEntity

```java
package Shop;

import jakarta.persistence.*;
import java.util.Date;

@Entity
@Table(name = "{{schema}}.Tag")
public class Tag {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "TagId")
    private Integer tagId;

    @Basic
    @Column(name = "TagText", nullable = false, length = 32)
    private String tagText;

    @Temporal(TemporalType.TIMESTAMP)
    @Column(name = "CreateDate", nullable = false)
    private Date createDate;

    public Integer getTagId() { return tagId; }
    public void setTagId(Integer tagId) { this.tagId = tagId; }
    public String getTagText() { return tagText; }
    public void setTagText(String tagText) { this.tagText = tagText; }
    public Date getCreateDate() { return createDate; }
    public void setCreateDate(Date createDate) { this.createDate = createDate; }
}
```

FILE: ImageAsset.java | JavaEntity

```java
package Shop;

import jakarta.persistence.*;
import java.util.Date;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "{{schema}}.ImageAsset")
public class ImageAsset {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ImageAssetId")
    private Integer imageAssetId;

    @Basic
    @Column(name = "FileName", nullable = false, length = 130)
    private String fileName;

    @Basic
    @Column(name = "FileNameOnDisk", nullable = false, length = 50)
    private String fileNameOnDisk;

    @Basic
    @Column(name = "FileExtension", nullable = false, length = 30)
    private String fileExtension;

    @Basic
    @Column(name = "VerificationToken", nullable = false, length = 6)
    private String verificationToken;

    @Basic
    @Column(name = "WidthInPixels", nullable = false)
    private Integer widthInPixels;

    @Basic
    @Column(name = "HeightInPixels", nullable = false)
    private Integer heightInPixels;

    @Basic
    @Column(name = "ImageCropAnchorLocationId")
    private Integer defaultAnchorLocation;

    @Basic
    @Column(name = "Title", nullable = false, length = 130)
    private String title;

    @Basic
    @Column(name = "FileSizeInBytes", nullable = false)
    private Long fileSizeInBytes;

    @Temporal(TemporalType.TIMESTAMP)
    @Column(name = "FileUpdateDate", nullable = false)
    private Date fileUpdateDate;

    @Temporal(TemporalType.TIMESTAMP)
    @Column(name = "CreateDate", nullable = false)
    private Date createDate;

    @Basic
    @Column(name = "CreatorId", nullable = false)
    private Integer creatorId;

    @Temporal(TemporalType.TIMESTAMP)
    @Column(name = "UpdateDate", nullable = false)
    private Date updateDate;

    @Basic
    @Column(name = "UpdaterId", nullable = false)
    private Integer updaterId;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    @ManyToOne
    @JoinColumn(name = "UpdaterId", insertable = false, updatable = false)
    private User updater;

    @OneToMany(mappedBy = "imageAsset")
    private List<ImageAssetGroupItem> imageAssetGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "imageAsset")
    private List<ImageAssetTag> imageAssetTags = new ArrayList<>();

    public Integer getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(Integer imageAssetId) { this.imageAssetId = imageAssetId; }
    public String getFileName() { return fileName; }
    public void setFileName(String fileName) { this.fileName = fileName; }
    public String getFileNameOnDisk() { return fileNameOnDisk; }
    public void setFileNameOnDisk(String fileNameOnDisk) { this.fileNameOnDisk = fileNameOnDisk; }
    public String getFileExtension() { return fileExtension; }
    public void setFileExtension(String fileExtension) { this.fileExtension = fileExtension; }
    public String getVerificationToken() { return verificationToken; }
    public void setVerificationToken(String verificationToken) { this.verificationToken = verificationToken; }
    public Integer getWidthInPixels() { return widthInPixels; }
    public void setWidthInPixels(Integer widthInPixels) { this.widthInPixels = widthInPixels; }
    public Integer getHeightInPixels() { return heightInPixels; }
    public void setHeightInPixels(Integer heightInPixels) { this.heightInPixels = heightInPixels; }
    public Integer getDefaultAnchorLocation() { return defaultAnchorLocation; }
    public void setDefaultAnchorLocation(Integer defaultAnchorLocation) { this.defaultAnchorLocation = defaultAnchorLocation; }
    public String getTitle() { return title; }
    public void setTitle(String title) { this.title = title; }
    public Long getFileSizeInBytes() { return fileSizeInBytes; }
    public void setFileSizeInBytes(Long fileSizeInBytes) { this.fileSizeInBytes = fileSizeInBytes; }
    public Date getFileUpdateDate() { return fileUpdateDate; }
    public void setFileUpdateDate(Date fileUpdateDate) { this.fileUpdateDate = fileUpdateDate; }
    public Date getCreateDate() { return createDate; }
    public void setCreateDate(Date createDate) { this.createDate = createDate; }
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
    public Date getUpdateDate() { return updateDate; }
    public void setUpdateDate(Date updateDate) { this.updateDate = updateDate; }
    public Integer getUpdaterId() { return updaterId; }
    public void setUpdaterId(Integer updaterId) { this.updaterId = updaterId; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
    public User getUpdater() { return updater; }
    public void setUpdater(User updater) { this.updater = updater; }
    public List<ImageAssetGroupItem> getImageAssetGroupItems() { return imageAssetGroupItems; }
    public void setImageAssetGroupItems(List<ImageAssetGroupItem> imageAssetGroupItems) { this.imageAssetGroupItems = imageAssetGroupItems; }
    public List<ImageAssetTag> getImageAssetTags() { return imageAssetTags; }
    public void setImageAssetTags(List<ImageAssetTag> imageAssetTags) { this.imageAssetTags = imageAssetTags; }
}
```

FILE: ImageAssetTag.java | JavaEntity

```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;
import java.util.Date;
import java.util.Objects;

@Entity
@Table(name = "{{schema}}.ImageAssetTag")
@IdClass(ImageAssetTag.ImageAssetTagId.class)
public class ImageAssetTag {

    @Id
    @Column(name = "ImageAssetId", nullable = false)
    private Integer imageAssetId;

    @Id
    @Column(name = "TagId", nullable = false)
    private Integer tagId;

    @Temporal(TemporalType.TIMESTAMP)
    @Column(name = "CreateDate", nullable = false)
    private Date createDate;

    @Basic
    @Column(name = "CreatorId", nullable = false)
    private Integer creatorId;

    @ManyToOne
    @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset imageAsset;

    @ManyToOne
    @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag tag;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    public Integer getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(Integer imageAssetId) { this.imageAssetId = imageAssetId; }
    public Integer getTagId() { return tagId; }
    public void setTagId(Integer tagId) { this.tagId = tagId; }
    public Date getCreateDate() { return createDate; }
    public void setCreateDate(Date createDate) { this.createDate = createDate; }
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
    public ImageAsset getImageAsset() { return imageAsset; }
    public void setImageAsset(ImageAsset imageAsset) { this.imageAsset = imageAsset; }
    public Tag getTag() { return tag; }
    public void setTag(Tag tag) { this.tag = tag; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }

    public static class ImageAssetTagId implements Serializable {
        private Integer imageAssetId;
        private Integer tagId;

        public ImageAssetTagId() { }

        public Integer getImageAssetId() { return imageAssetId; }
        public void setImageAssetId(Integer imageAssetId) { this.imageAssetId = imageAssetId; }
        public Integer getTagId() { return tagId; }
        public void setTagId(Integer tagId) { this.tagId = tagId; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof ImageAssetTagId other)) return false;
            return Objects.equals(imageAssetId, other.imageAssetId) && Objects.equals(tagId, other.tagId);
        }

        @Override
        public int hashCode() { return Objects.hash(imageAssetId, tagId); }
    }
}
```

FILE: ImageAssetGroup.java | JavaEntity

```java
package Shop;

import jakarta.persistence.*;
import java.util.Date;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "{{schema}}.ImageAssetGroup")
public class ImageAssetGroup {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ImageAssetGroupId")
    private Integer imageAssetGroupId;

    @Basic
    @Column(name = "GroupName", nullable = false, length = 64)
    private String groupName;

    @Basic
    @Column(name = "ParentImageAssetGroupId")
    private Integer parentImageAssetGroupId;

    @Temporal(TemporalType.TIMESTAMP)
    @Column(name = "CreateDate", nullable = false)
    private Date createDate;

    @Basic
    @Column(name = "CreatorId", nullable = false)
    private Integer creatorId;

    @ManyToOne
    @JoinColumn(name = "ParentImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup parentImageAssetGroup;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    @OneToMany(mappedBy = "imageAssetGroup")
    private List<ImageAssetGroupItem> imageAssetGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "parentImageAssetGroup")
    private List<ImageAssetGroup> childImageAssetGroups = new ArrayList<>();

    public Integer getImageAssetGroupId() { return imageAssetGroupId; }
    public void setImageAssetGroupId(Integer imageAssetGroupId) { this.imageAssetGroupId = imageAssetGroupId; }
    public String getGroupName() { return groupName; }
    public void setGroupName(String groupName) { this.groupName = groupName; }
    public Integer getParentImageAssetGroupId() { return parentImageAssetGroupId; }
    public void setParentImageAssetGroupId(Integer parentImageAssetGroupId) { this.parentImageAssetGroupId = parentImageAssetGroupId; }
    public Date getCreateDate() { return createDate; }
    public void setCreateDate(Date createDate) { this.createDate = createDate; }
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
    public ImageAssetGroup getParentImageAssetGroup() { return parentImageAssetGroup; }
    public void setParentImageAssetGroup(ImageAssetGroup parentImageAssetGroup) { this.parentImageAssetGroup = parentImageAssetGroup; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
    public List<ImageAssetGroupItem> getImageAssetGroupItems() { return imageAssetGroupItems; }
    public void setImageAssetGroupItems(List<ImageAssetGroupItem> imageAssetGroupItems) { this.imageAssetGroupItems = imageAssetGroupItems; }
    public List<ImageAssetGroup> getChildImageAssetGroups() { return childImageAssetGroups; }
    public void setChildImageAssetGroups(List<ImageAssetGroup> childImageAssetGroups) { this.childImageAssetGroups = childImageAssetGroups; }
}
```

FILE: ImageAssetGroupItem.java | JavaEntity

```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;
import java.util.Date;
import java.util.Objects;

@Entity
@Table(name = "{{schema}}.ImageAssetGroupItem")
@IdClass(ImageAssetGroupItem.ImageAssetGroupItemId.class)
public class ImageAssetGroupItem {

    @Id
    @Column(name = "ImageAssetId", nullable = false)
    private Integer imageAssetId;

    @Id
    @Column(name = "ImageAssetGroupId", nullable = false)
    private Integer imageAssetGroupId;

    @Basic
    @Column(name = "Ordering", nullable = false)
    private Integer ordering;

    @Temporal(TemporalType.TIMESTAMP)
    @Column(name = "CreateDate", nullable = false)
    private Date createDate;

    @Basic
    @Column(name = "CreatorId", nullable = false)
    private Integer creatorId;

    @ManyToOne
    @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset imageAsset;

    @ManyToOne
    @JoinColumn(name = "ImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup imageAssetGroup;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    public Integer getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(Integer imageAssetId) { this.imageAssetId = imageAssetId; }
    public Integer getImageAssetGroupId() { return imageAssetGroupId; }
    public void setImageAssetGroupId(Integer imageAssetGroupId) { this.imageAssetGroupId = imageAssetGroupId; }
    public Integer getOrdering() { return ordering; }
    public void setOrdering(Integer ordering) { this.ordering = ordering; }
    public Date getCreateDate() { return createDate; }
    public void setCreateDate(Date createDate) { this.createDate = createDate; }
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
    public ImageAsset getImageAsset() { return imageAsset; }
    public void setImageAsset(ImageAsset imageAsset) { this.imageAsset = imageAsset; }
    public ImageAssetGroup getImageAssetGroup() { return imageAssetGroup; }
    public void setImageAssetGroup(ImageAssetGroup imageAssetGroup) { this.imageAssetGroup = imageAssetGroup; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }

    public static class ImageAssetGroupItemId implements Serializable {
        private Integer imageAssetId;
        private Integer imageAssetGroupId;

        public ImageAssetGroupItemId() { }

        public Integer getImageAssetId() { return imageAssetId; }
        public void setImageAssetId(Integer imageAssetId) { this.imageAssetId = imageAssetId; }
        public Integer getImageAssetGroupId() { return imageAssetGroupId; }
        public void setImageAssetGroupId(Integer imageAssetGroupId) { this.imageAssetGroupId = imageAssetGroupId; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof ImageAssetGroupItemId other)) return false;
            return Objects.equals(imageAssetId, other.imageAssetId) && Objects.equals(imageAssetGroupId, other.imageAssetGroupId);
        }

        @Override
        public int hashCode() { return Objects.hash(imageAssetId, imageAssetGroupId); }
    }
}
```

FILE: PageDirectory.java | JavaEntity

```java
package Shop;

import jakarta.persistence.*;
import java.util.Date;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "{{schema}}.PageDirectory")
public class PageDirectory {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryId")
    private Integer pageDirectoryId;

    @Basic
    @Column(name = "ParentPageDirectoryId")
    private Integer parentPageDirectoryId;

    @Basic
    @Column(name = "Name", length = 200)
    private String name;

    @Basic
    @Column(name = "UrlPath", nullable = false, length = 200)
    private String urlPath;

    @Basic
    @Column(name = "AccessRuleViolationActionId", nullable = false)
    private Integer accessRuleViolationActionId;

    @Basic
    @Column(name = "UserAreaCodeForSignInRedirect", length = 3)
    private String userAreaCodeForSignInRedirect;

    @Temporal(TemporalType.TIMESTAMP)
    @Column(name = "CreateDate", nullable = false)
    private Date createDate;

    @Basic
    @Column(name = "CreatorId", nullable = false)
    private Integer creatorId;

    @ManyToOne
    @JoinColumn(name = "ParentPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory parentPageDirectory;

    @ManyToOne
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea userAreaForSignInRedirect;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    @OneToOne(mappedBy = "pageDirectory")
    private PageDirectoryPath pageDirectoryPath;

    @OneToMany(mappedBy = "pageDirectory")
    private List<Page> pages = new ArrayList<>();

    @OneToMany(mappedBy = "parentPageDirectory")
    private List<PageDirectory> childPageDirectories = new ArrayList<>();

    @OneToMany(mappedBy = "pageDirectory")
    private List<PageDirectoryLocale> pageDirectoryLocales = new ArrayList<>();

    @OneToMany(mappedBy = "pageDirectory")
    private List<PageDirectoryAccessRule> accessRules = new ArrayList<>();

    @OneToMany(mappedBy = "ancestorPageDirectory")
    private List<PageDirectoryClosure> ancestorPageDirectories = new ArrayList<>();

    @OneToMany(mappedBy = "descendantPageDirectory")
    private List<PageDirectoryClosure> descendantPageDirectories = new ArrayList<>();

    public Integer getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(Integer pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    public Integer getParentPageDirectoryId() { return parentPageDirectoryId; }
    public void setParentPageDirectoryId(Integer parentPageDirectoryId) { this.parentPageDirectoryId = parentPageDirectoryId; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getUrlPath() { return urlPath; }
    public void setUrlPath(String urlPath) { this.urlPath = urlPath; }
    public Integer getAccessRuleViolationActionId() { return accessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(Integer accessRuleViolationActionId) { this.accessRuleViolationActionId = accessRuleViolationActionId; }
    public String getUserAreaCodeForSignInRedirect() { return userAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String userAreaCodeForSignInRedirect) { this.userAreaCodeForSignInRedirect = userAreaCodeForSignInRedirect; }
    public Date getCreateDate() { return createDate; }
    public void setCreateDate(Date createDate) { this.createDate = createDate; }
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
    public PageDirectory getParentPageDirectory() { return parentPageDirectory; }
    public void setParentPageDirectory(PageDirectory parentPageDirectory) { this.parentPageDirectory = parentPageDirectory; }
    public UserArea getUserAreaForSignInRedirect() { return userAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea userAreaForSignInRedirect) { this.userAreaForSignInRedirect = userAreaForSignInRedirect; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
    public PageDirectoryPath getPageDirectoryPath() { return pageDirectoryPath; }
    public void setPageDirectoryPath(PageDirectoryPath pageDirectoryPath) { this.pageDirectoryPath = pageDirectoryPath; }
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

    public int GetId() {
        return pageDirectoryId;
    }
}
```

FILE: PageDirectoryPath.java | JavaEntity

```java
package Shop;

import jakarta.persistence.*;

@Entity
@Table(name = "{{schema}}.PageDirectoryPath")
public class PageDirectoryPath {

    @Id
    @Basic
    @Column(name = "PageDirectoryId", nullable = false)
    private Integer pageDirectoryId;

    @Basic
    @Column(name = "Depth", nullable = false)
    private Integer depth;

    @Basic
    @Column(name = "FullUrlPath", nullable = false)
    private String fullUrlPath;

    @OneToOne
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory pageDirectory;

    public Integer getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(Integer pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    public Integer getDepth() { return depth; }
    public void setDepth(Integer depth) { this.depth = depth; }
    public String getFullUrlPath() { return fullUrlPath; }
    public void setFullUrlPath(String fullUrlPath) { this.fullUrlPath = fullUrlPath; }
    public PageDirectory getPageDirectory() { return pageDirectory; }
    public void setPageDirectory(PageDirectory pageDirectory) { this.pageDirectory = pageDirectory; }
}
```

FILE: PageDirectoryClosure.java | JavaEntity

```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "{{schema}}.PageDirectoryClosure")
@IdClass(PageDirectoryClosure.PageDirectoryClosureId.class)
public class PageDirectoryClosure {

    @Id
    @Column(name = "AncestorPageDirectoryId", nullable = false)
    private Integer ancestorPageDirectoryId;

    @Id
    @Column(name = "DescendantPageDirectoryId", nullable = false)
    private Integer descendantPageDirectoryId;

    @Basic
    @Column(name = "Distance", nullable = false)
    private Integer distance;

    @ManyToOne
    @JoinColumn(name = "AncestorPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory ancestorPageDirectory;

    @ManyToOne
    @JoinColumn(name = "DescendantPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory descendantPageDirectory;

    public Integer getAncestorPageDirectoryId() { return ancestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(Integer ancestorPageDirectoryId) { this.ancestorPageDirectoryId = ancestorPageDirectoryId; }
    public Integer getDescendantPageDirectoryId() { return descendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(Integer descendantPageDirectoryId) { this.descendantPageDirectoryId = descendantPageDirectoryId; }
    public Integer getDistance() { return distance; }
    public void setDistance(Integer distance) { this.distance = distance; }
    public PageDirectory getAncestorPageDirectory() { return ancestorPageDirectory; }
    public void setAncestorPageDirectory(PageDirectory ancestorPageDirectory) { this.ancestorPageDirectory = ancestorPageDirectory; }
    public PageDirectory getDescendantPageDirectory() { return descendantPageDirectory; }
    public void setDescendantPageDirectory(PageDirectory descendantPageDirectory) { this.descendantPageDirectory = descendantPageDirectory; }

    public static class PageDirectoryClosureId implements Serializable {
        private Integer ancestorPageDirectoryId;
        private Integer descendantPageDirectoryId;

        public PageDirectoryClosureId() { }

        public Integer getAncestorPageDirectoryId() { return ancestorPageDirectoryId; }
        public void setAncestorPageDirectoryId(Integer ancestorPageDirectoryId) { this.ancestorPageDirectoryId = ancestorPageDirectoryId; }
        public Integer getDescendantPageDirectoryId() { return descendantPageDirectoryId; }
        public void setDescendantPageDirectoryId(Integer descendantPageDirectoryId) { this.descendantPageDirectoryId = descendantPageDirectoryId; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof PageDirectoryClosureId other)) return false;
            return Objects.equals(ancestorPageDirectoryId, other.ancestorPageDirectoryId) && Objects.equals(descendantPageDirectoryId, other.descendantPageDirectoryId);
        }

        @Override
        public int hashCode() { return Objects.hash(ancestorPageDirectoryId, descendantPageDirectoryId); }
    }
}
```

FILE: PageDirectoryLocale.java | JavaEntity

```java
package Shop;

import jakarta.persistence.*;
import java.util.Date;

@Entity
@Table(name = "{{schema}}.PageDirectoryLocale")
public class PageDirectoryLocale {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryLocaleId")
    private Integer pageDirectoryLocaleId;

    @Basic
    @Column(name = "PageDirectoryId", nullable = false)
    private Integer pageDirectoryId;

    @Basic
    @Column(name = "LocaleId", nullable = false)
    private Integer localeId;

    @Basic
    @Column(name = "UrlPath", nullable = false, length = 64)
    private String urlPath;

    @Temporal(TemporalType.TIMESTAMP)
    @Column(name = "CreateDate", nullable = false)
    private Date createDate;

    @Basic
    @Column(name = "CreatorId", nullable = false)
    private Integer creatorId;

    @ManyToOne
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory pageDirectory;

    @ManyToOne
    @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale locale;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    public Integer getPageDirectoryLocaleId() { return pageDirectoryLocaleId; }
    public void setPageDirectoryLocaleId(Integer pageDirectoryLocaleId) { this.pageDirectoryLocaleId = pageDirectoryLocaleId; }
    public Integer getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(Integer pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    public Integer getLocaleId() { return localeId; }
    public void setLocaleId(Integer localeId) { this.localeId = localeId; }
    public String getUrlPath() { return urlPath; }
    public void setUrlPath(String urlPath) { this.urlPath = urlPath; }
    public Date getCreateDate() { return createDate; }
    public void setCreateDate(Date createDate) { this.createDate = createDate; }
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
    public PageDirectory getPageDirectory() { return pageDirectory; }
    public void setPageDirectory(PageDirectory pageDirectory) { this.pageDirectory = pageDirectory; }
    public Locale getLocale() { return locale; }
    public void setLocale(Locale locale) { this.locale = locale; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
}
```

FILE: PageDirectoryAccessRule.java | JavaEntity

```java
package Shop;

import jakarta.persistence.*;
import java.util.Date;

@Entity
@Table(name = "{{schema}}.PageDirectoryAccessRule")
public class PageDirectoryAccessRule {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryAccessRuleId")
    private Integer pageDirectoryAccessRuleId;

    @Basic
    @Column(name = "PageDirectoryId", nullable = false)
    private Integer pageDirectoryId;

    @Basic
    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String userAreaCode;

    @Basic
    @Column(name = "RoleId")
    private Integer roleId;

    @Temporal(TemporalType.TIMESTAMP)
    @Column(name = "CreateDate", nullable = false)
    private Date createDate;

    @Basic
    @Column(name = "CreatorId", nullable = false)
    private Integer creatorId;

    @ManyToOne
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory pageDirectory;

    @ManyToOne
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea userArea;

    @ManyToOne
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role role;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    public Integer getPageDirectoryAccessRuleId() { return pageDirectoryAccessRuleId; }
    public void setPageDirectoryAccessRuleId(Integer pageDirectoryAccessRuleId) { this.pageDirectoryAccessRuleId = pageDirectoryAccessRuleId; }
    public Integer getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(Integer pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
    public Integer getRoleId() { return roleId; }
    public void setRoleId(Integer roleId) { this.roleId = roleId; }
    public Date getCreateDate() { return createDate; }
    public void setCreateDate(Date createDate) { this.createDate = createDate; }
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
    public PageDirectory getPageDirectory() { return pageDirectory; }
    public void setPageDirectory(PageDirectory pageDirectory) { this.pageDirectory = pageDirectory; }
    public UserArea getUserArea() { return userArea; }
    public void setUserArea(UserArea userArea) { this.userArea = userArea; }
    public Role getRole() { return role; }
    public void setRole(Role role) { this.role = role; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }

    public int GetId() {
        return pageDirectoryAccessRuleId;
    }
}
```

FILE: PageTemplate.java | JavaEntity

```java
package Shop;

import jakarta.persistence.*;
import java.util.Date;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "{{schema}}.PageTemplate")
public class PageTemplate {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageTemplateId")
    private Integer pageTemplateId;

    @Basic
    @Column(name = "PageTypeId", nullable = false)
    private Integer pageTypeId;

    @Basic
    @Column(name = "FileName", nullable = false, length = 100)
    private String fileName;

    @Basic
    @Column(name = "FullPath", nullable = false, length = 400)
    private String fullPath;

    @Basic
    @Column(name = "Name", nullable = false, length = 100)
    private String name;

    @Basic
    @Column(name = "Description")
    private String description;

    @Basic
    @Column(name = "CustomEntityDefinitionCode", length = 6)
    private String customEntityDefinitionCode;

    @Basic
    @Column(name = "CustomEntityModelType", length = 400)
    private String customEntityModelType;

    @Basic
    @Column(name = "IsArchived", nullable = false)
    private Boolean isArchived;

    @Temporal(TemporalType.TIMESTAMP)
    @Column(name = "CreateDate", nullable = false)
    private Date createDate;

    @Temporal(TemporalType.TIMESTAMP)
    @Column(name = "UpdateDate", nullable = false)
    private Date updateDate;

    @OneToMany(mappedBy = "pageTemplate")
    private List<PageTemplateRegion> pageTemplateRegions = new ArrayList<>();

    @OneToMany(mappedBy = "pageTemplate")
    private List<PageVersion> pageVersions = new ArrayList<>();

    public Integer getPageTemplateId() { return pageTemplateId; }
    public void setPageTemplateId(Integer pageTemplateId) { this.pageTemplateId = pageTemplateId; }
    public Integer getPageTypeId() { return pageTypeId; }
    public void setPageTypeId(Integer pageTypeId) { this.pageTypeId = pageTypeId; }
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
    public Boolean getIsArchived() { return isArchived; }
    public void setIsArchived(Boolean isArchived) { this.isArchived = isArchived; }
    public Date getCreateDate() { return createDate; }
    public void setCreateDate(Date createDate) { this.createDate = createDate; }
    public Date getUpdateDate() { return updateDate; }
    public void setUpdateDate(Date updateDate) { this.updateDate = updateDate; }
    public List<PageTemplateRegion> getPageTemplateRegions() { return pageTemplateRegions; }
    public void setPageTemplateRegions(List<PageTemplateRegion> pageTemplateRegions) { this.pageTemplateRegions = pageTemplateRegions; }
    public List<PageVersion> getPageVersions() { return pageVersions; }
    public void setPageVersions(List<PageVersion> pageVersions) { this.pageVersions = pageVersions; }

    public boolean IsCustomEntityTemplate() {
        return customEntityDefinitionCode != null && !customEntityDefinitionCode.isBlank();
    }
}
```

FILE: PageTemplateRegion.java | JavaEntity

```java
package Shop;

import jakarta.persistence.*;
import java.util.Date;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "{{schema}}.PageTemplateRegion")
public class PageTemplateRegion {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageTemplateRegionId")
    private Integer pageTemplateRegionId;

    @Basic
    @Column(name = "PageTemplateId", nullable = false)
    private Integer pageTemplateId;

    @Basic
    @Column(name = "Name", nullable = false, length = 50)
    private String name;

    @Basic
    @Column(name = "IsCustomEntityRegion", nullable = false)
    private Boolean isCustomEntityRegion;

    @Temporal(TemporalType.TIMESTAMP)
    @Column(name = "CreateDate", nullable = false)
    private Date createDate;

    @Temporal(TemporalType.TIMESTAMP)
    @Column(name = "UpdateDate", nullable = false)
    private Date updateDate;

    @ManyToOne
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate pageTemplate;

    @OneToMany(mappedBy = "pageTemplateRegion")
    private List<PageVersionBlock> pageVersionBlocks = new ArrayList<>();

    public Integer getPageTemplateRegionId() { return pageTemplateRegionId; }
    public void setPageTemplateRegionId(Integer pageTemplateRegionId) { this.pageTemplateRegionId = pageTemplateRegionId; }
    public Integer getPageTemplateId() { return pageTemplateId; }
    public void setPageTemplateId(Integer pageTemplateId) { this.pageTemplateId = pageTemplateId; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public Boolean getIsCustomEntityRegion() { return isCustomEntityRegion; }
    public void setIsCustomEntityRegion(Boolean isCustomEntityRegion) { this.isCustomEntityRegion = isCustomEntityRegion; }
    public Date getCreateDate() { return createDate; }
    public void setCreateDate(Date createDate) { this.createDate = createDate; }
    public Date getUpdateDate() { return updateDate; }
    public void setUpdateDate(Date updateDate) { this.updateDate = updateDate; }
    public PageTemplate getPageTemplate() { return pageTemplate; }
    public void setPageTemplate(PageTemplate pageTemplate) { this.pageTemplate = pageTemplate; }
    public List<PageVersionBlock> getPageVersionBlocks() { return pageVersionBlocks; }
    public void setPageVersionBlocks(List<PageVersionBlock> pageVersionBlocks) { this.pageVersionBlocks = pageVersionBlocks; }
}
```

FILE: PageBlockType.java | JavaEntity

```java
package Shop;

import jakarta.persistence.*;
import java.util.Date;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "{{schema}}.PageBlockType")
public class PageBlockType {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageBlockTypeId")
    private Integer pageBlockTypeId;

    @Basic
    @Column(name = "Name", nullable = false, length = 50)
    private String name;

    @Basic
    @Column(name = "Description")
    private String description;

    @Basic
    @Column(name = "FileName", nullable = false, length = 50)
    private String fileName;

    @Basic
    @Column(name = "IsArchived", nullable = false)
    private Boolean isArchived;

    @Temporal(TemporalType.TIMESTAMP)
    @Column(name = "CreateDate", nullable = false)
    private Date createDate;

    @Temporal(TemporalType.TIMESTAMP)
    @Column(name = "UpdateDate", nullable = false)
    private Date updateDate;

    @OneToMany(mappedBy = "pageBlockType")
    private List<PageBlockTypeTemplate> pageBlockTemplates = new ArrayList<>();

    @OneToMany(mappedBy = "pageBlockType")
    private List<PageVersionBlock> pageVersionBlocks = new ArrayList<>();

    public Integer getPageBlockTypeId() { return pageBlockTypeId; }
    public void setPageBlockTypeId(Integer pageBlockTypeId) { this.pageBlockTypeId = pageBlockTypeId; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
    public String getFileName() { return fileName; }
    public void setFileName(String fileName) { this.fileName = fileName; }
    public Boolean getIsArchived() { return isArchived; }
    public void setIsArchived(Boolean isArchived) { this.isArchived = isArchived; }
    public Date getCreateDate() { return createDate; }
    public void setCreateDate(Date createDate) { this.createDate = createDate; }
    public Date getUpdateDate() { return updateDate; }
    public void setUpdateDate(Date updateDate) { this.updateDate = updateDate; }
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
import java.util.Date;

@Entity
@Table(name = "{{schema}}.PageBlockTypeTemplate")
public class PageBlockTypeTemplate {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageBlockTypeTemplateId")
    private Integer pageBlockTypeTemplateId;

    @Basic
    @Column(name = "PageBlockTypeId", nullable = false)
    private Integer pageBlockTypeId;

    @Basic
    @Column(name = "Name", nullable = false, length = 50)
    private String name;

    @Basic
    @Column(name = "FileName", nullable = false, length = 50)
    private String fileName;

    @Temporal(TemporalType.TIMESTAMP)
    @Column(name = "CreateDate", nullable = false)
    private Date createDate;

    @Basic
    @Column(name = "Description")
    private String description;

    @ManyToOne
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType pageBlockType;

    public Integer getPageBlockTypeTemplateId() { return pageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(Integer pageBlockTypeTemplateId) { this.pageBlockTypeTemplateId = pageBlockTypeTemplateId; }
    public Integer getPageBlockTypeId() { return pageBlockTypeId; }
    public void setPageBlockTypeId(Integer pageBlockTypeId) { this.pageBlockTypeId = pageBlockTypeId; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getFileName() { return fileName; }
    public void setFileName(String fileName) { this.fileName = fileName; }
    public Date getCreateDate() { return createDate; }
    public void setCreateDate(Date createDate) { this.createDate = createDate; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
    public PageBlockType getPageBlockType() { return pageBlockType; }
    public void setPageBlockType(PageBlockType pageBlockType) { this.pageBlockType = pageBlockType; }
}
```

FILE: Page.java | JavaEntity

```java
package Shop;

import jakarta.persistence.*;
import java.util.Date;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "{{schema}}.Page")
public class Page {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageId")
    private Integer pageId;

    @Basic
    @Column(name = "PageDirectoryId", nullable = false)
    private Integer pageDirectoryId;

    @Basic
    @Column(name = "LocaleId")
    private Integer localeId;

    @Basic
    @Column(name = "UrlPath", nullable = false, length = 200)
    private String urlPath;

    @Basic
    @Column(name = "PageTypeId", nullable = false)
    private Integer pageTypeId;

    @Basic
    @Column(name = "CustomEntityDefinitionCode", length = 6)
    private String customEntityDefinitionCode;

    @Basic
    @Column(name = "PublishStatusCode", nullable = false, length = 1)
    private String publishStatusCode;

    @Temporal(TemporalType.TIMESTAMP)
    @Column(name = "PublishDate")
    private Date publishDate;

    @Basic
    @Column(name = "AccessRuleViolationActionId", nullable = false)
    private Integer accessRuleViolationActionId;

    @Basic
    @Column(name = "UserAreaCodeForSignInRedirect", length = 3)
    private String userAreaCodeForSignInRedirect;

    @Temporal(TemporalType.TIMESTAMP)
    @Column(name = "LastPublishDate")
    private Date lastPublishDate;

    @Temporal(TemporalType.TIMESTAMP)
    @Column(name = "CreateDate", nullable = false)
    private Date createDate;

    @Basic
    @Column(name = "CreatorId", nullable = false)
    private Integer creatorId;

    @ManyToOne
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory pageDirectory;

    @ManyToOne
    @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale locale;

    @ManyToOne
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea userAreaForSignInRedirect;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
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

    public Integer getPageId() { return pageId; }
    public void setPageId(Integer pageId) { this.pageId = pageId; }
    public Integer getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(Integer pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    public Integer getLocaleId() { return localeId; }
    public void setLocaleId(Integer localeId) { this.localeId = localeId; }
    public String getUrlPath() { return urlPath; }
    public void setUrlPath(String urlPath) { this.urlPath = urlPath; }
    public Integer getPageTypeId() { return pageTypeId; }
    public void setPageTypeId(Integer pageTypeId) { this.pageTypeId = pageTypeId; }
    public String getCustomEntityDefinitionCode() { return customEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String customEntityDefinitionCode) { this.customEntityDefinitionCode = customEntityDefinitionCode; }
    public String getPublishStatusCode() { return publishStatusCode; }
    public void setPublishStatusCode(String publishStatusCode) { this.publishStatusCode = publishStatusCode; }
    public Date getPublishDate() { return publishDate; }
    public void setPublishDate(Date publishDate) { this.publishDate = publishDate; }
    public Integer getAccessRuleViolationActionId() { return accessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(Integer accessRuleViolationActionId) { this.accessRuleViolationActionId = accessRuleViolationActionId; }
    public String getUserAreaCodeForSignInRedirect() { return userAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String userAreaCodeForSignInRedirect) { this.userAreaCodeForSignInRedirect = userAreaCodeForSignInRedirect; }
    public Date getLastPublishDate() { return lastPublishDate; }
    public void setLastPublishDate(Date lastPublishDate) { this.lastPublishDate = lastPublishDate; }
    public Date getCreateDate() { return createDate; }
    public void setCreateDate(Date createDate) { this.createDate = createDate; }
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
    public PageDirectory getPageDirectory() { return pageDirectory; }
    public void setPageDirectory(PageDirectory pageDirectory) { this.pageDirectory = pageDirectory; }
    public Locale getLocale() { return locale; }
    public void setLocale(Locale locale) { this.locale = locale; }
    public UserArea getUserAreaForSignInRedirect() { return userAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea userAreaForSignInRedirect) { this.userAreaForSignInRedirect = userAreaForSignInRedirect; }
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

    public int GetId() {
        return pageId;
    }
}
```

FILE: PageTag.java | JavaEntity

```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;
import java.util.Date;
import java.util.Objects;

@Entity
@Table(name = "{{schema}}.PageTag")
@IdClass(PageTag.PageTagId.class)
public class PageTag {

    @Id
    @Column(name = "PageId", nullable = false)
    private Integer pageId;

    @Id
    @Column(name = "TagId", nullable = false)
    private Integer tagId;

    @Temporal(TemporalType.TIMESTAMP)
    @Column(name = "CreateDate", nullable = false)
    private Date createDate;

    @Basic
    @Column(name = "CreatorId", nullable = false)
    private Integer creatorId;

    @ManyToOne
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page page;

    @ManyToOne
    @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag tag;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    public Integer getPageId() { return pageId; }
    public void setPageId(Integer pageId) { this.pageId = pageId; }
    public Integer getTagId() { return tagId; }
    public void setTagId(Integer tagId) { this.tagId = tagId; }
    public Date getCreateDate() { return createDate; }
    public void setCreateDate(Date createDate) { this.createDate = createDate; }
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
    public Page getPage() { return page; }
    public void setPage(Page page) { this.page = page; }
    public Tag getTag() { return tag; }
    public void setTag(Tag tag) { this.tag = tag; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }

    public static class PageTagId implements Serializable {
        private Integer pageId;
        private Integer tagId;

        public PageTagId() { }

        public Integer getPageId() { return pageId; }
        public void setPageId(Integer pageId) { this.pageId = pageId; }
        public Integer getTagId() { return tagId; }
        public void setTagId(Integer tagId) { this.tagId = tagId; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof PageTagId other)) return false;
            return Objects.equals(pageId, other.pageId) && Objects.equals(tagId, other.tagId);
        }

        @Override
        public int hashCode() { return Objects.hash(pageId, tagId); }
    }
}
```

FILE: PageGroup.java | JavaEntity

```java
package Shop;

import jakarta.persistence.*;
import java.util.Date;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "{{schema}}.PageGroup")
public class PageGroup {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageGroupId")
    private Integer pageGroupId;

    @Basic
    @Column(name = "GroupName", nullable = false, length = 64)
    private String groupName;

    @Basic
    @Column(name = "ParentPageGroupId")
    private Integer parentGroupId;

    @Temporal(TemporalType.TIMESTAMP)
    @Column(name = "CreateDate", nullable = false)
    private Date createDate;

    @Basic
    @Column(name = "CreatorId", nullable = false)
    private Integer creatorId;

    @ManyToOne
    @JoinColumn(name = "ParentPageGroupId", insertable = false, updatable = false)
    private PageGroup parentPageGroup;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    @OneToMany(mappedBy = "pageGroup")
    private List<PageGroupItem> pageGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "parentPageGroup")
    private List<PageGroup> childPageGroups = new ArrayList<>();

    public Integer getPageGroupId() { return pageGroupId; }
    public void setPageGroupId(Integer pageGroupId) { this.pageGroupId = pageGroupId; }
    public String getGroupName() { return groupName; }
    public void setGroupName(String groupName) { this.groupName = groupName; }
    public Integer getParentGroupId() { return parentGroupId; }
    public void setParentGroupId(Integer parentGroupId) { this.parentGroupId = parentGroupId; }
    public Date getCreateDate() { return createDate; }
    public void setCreateDate(Date createDate) { this.createDate = createDate; }
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
    public PageGroup getParentPageGroup() { return parentPageGroup; }
    public void setParentPageGroup(PageGroup parentPageGroup) { this.parentPageGroup = parentPageGroup; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
    public List<PageGroupItem> getPageGroupItems() { return pageGroupItems; }
    public void setPageGroupItems(List<PageGroupItem> pageGroupItems) { this.pageGroupItems = pageGroupItems; }
    public List<PageGroup> getChildPageGroups() { return childPageGroups; }
    public void setChildPageGroups(List<PageGroup> childPageGroups) { this.childPageGroups = childPageGroups; }
}
```

FILE: PageGroupItem.java | JavaEntity

```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;
import java.util.Date;
import java.util.Objects;

@Entity
@Table(name = "{{schema}}.PageGroupItem")
@IdClass(PageGroupItem.PageGroupItemId.class)
public class PageGroupItem {

    @Id
    @Column(name = "PageId", nullable = false)
    private Integer pageId;

    @Id
    @Column(name = "PageGroupId", nullable = false)
    private Integer pageGroupId;

    @Basic
    @Column(name = "Ordering", nullable = false)
    private Integer ordering;

    @Temporal(TemporalType.TIMESTAMP)
    @Column(name = "CreateDate", nullable = false)
    private Date createDate;

    @Basic
    @Column(name = "CreatorId", nullable = false)
    private Integer creatorId;

    @ManyToOne
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page page;

    @ManyToOne
    @JoinColumn(name = "PageGroupId", insertable = false, updatable = false)
    private PageGroup pageGroup;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    public Integer getPageId() { return pageId; }
    public void setPageId(Integer pageId) { this.pageId = pageId; }
    public Integer getPageGroupId() { return pageGroupId; }
    public void setPageGroupId(Integer pageGroupId) { this.pageGroupId = pageGroupId; }
    public Integer getOrdering() { return ordering; }
    public void setOrdering(Integer ordering) { this.ordering = ordering; }
    public Date getCreateDate() { return createDate; }
    public void setCreateDate(Date createDate) { this.createDate = createDate; }
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
    public Page getPage() { return page; }
    public void setPage(Page page) { this.page = page; }
    public PageGroup getPageGroup() { return pageGroup; }
    public void setPageGroup(PageGroup pageGroup) { this.pageGroup = pageGroup; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }

    public static class PageGroupItemId implements Serializable {
        private Integer pageId;
        private Integer pageGroupId;

        public PageGroupItemId() { }

        public Integer getPageId() { return pageId; }
        public void setPageId(Integer pageId) { this.pageId = pageId; }
        public Integer getPageGroupId() { return pageGroupId; }
        public void setPageGroupId(Integer pageGroupId) { this.pageGroupId = pageGroupId; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof PageGroupItemId other)) return false;
            return Objects.equals(pageId, other.pageId) && Objects.equals(pageGroupId, other.pageGroupId);
        }

        @Override
        public int hashCode() { return Objects.hash(pageId, pageGroupId); }
    }
}
```

FILE: PageAccessRule.java | JavaEntity

```java
package Shop;

import jakarta.persistence.*;
import java.util.Date;

@Entity
@Table(name = "{{schema}}.PageAccessRule")
public class PageAccessRule {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageAccessRuleId")
    private Integer pageAccessRuleId;

    @Basic
    @Column(name = "PageId", nullable = false)
    private Integer pageId;

    @Basic
    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String userAreaCode;

    @Basic
    @Column(name = "RoleId")
    private Integer roleId;

    @Temporal(TemporalType.TIMESTAMP)
    @Column(name = "CreateDate", nullable = false)
    private Date createDate;

    @Basic
    @Column(name = "CreatorId", nullable = false)
    private Integer creatorId;

    @ManyToOne
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page page;

    @ManyToOne
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea userArea;

    @ManyToOne
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role role;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    public Integer getPageAccessRuleId() { return pageAccessRuleId; }
    public void setPageAccessRuleId(Integer pageAccessRuleId) { this.pageAccessRuleId = pageAccessRuleId; }
    public Integer getPageId() { return pageId; }
    public void setPageId(Integer pageId) { this.pageId = pageId; }
    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
    public Integer getRoleId() { return roleId; }
    public void setRoleId(Integer roleId) { this.roleId = roleId; }
    public Date getCreateDate() { return createDate; }
    public void setCreateDate(Date createDate) { this.createDate = createDate; }
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
    public Page getPage() { return page; }
    public void setPage(Page page) { this.page = page; }
    public UserArea getUserArea() { return userArea; }
    public void setUserArea(UserArea userArea) { this.userArea = userArea; }
    public Role getRole() { return role; }
    public void setRole(Role role) { this.role = role; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }

    public int GetId() {
        return pageAccessRuleId;
    }
}
```

FILE: PageVersion.java | JavaEntity

```java
package Shop;

import jakarta.persistence.*;
import java.util.Date;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "{{schema}}.PageVersion")
public class PageVersion {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageVersionId")
    private Integer pageVersionId;

    @Basic
    @Column(name = "PageId", nullable = false)
    private Integer pageId;

    @Basic
    @Column(name = "PageTemplateId", nullable = false)
    private Integer pageTemplateId;

    @Basic
    @Column(name = "DisplayVersion", nullable = false)
    private Integer displayVersion;

    @Basic
    @Column(name = "Title", nullable = false, length = 300)
    private String title;

    @Basic
    @Column(name = "MetaDescription", length = 300)
    private String metaDescription;

    @Basic
    @Column(name = "WorkFlowStatusId", nullable = false)
    private Integer workFlowStatusId;

    @Basic
    @Column(name = "ExcludeFromSitemap", nullable = false)
    private Boolean excludeFromSitemap;

    @Basic
    @Column(name = "OpenGraphTitle", length = 300)
    private String openGraphTitle;

    @Basic
    @Column(name = "OpenGraphDescription")
    private String openGraphDescription;

    @Basic
    @Column(name = "OpenGraphImageId")
    private Integer openGraphImageId;

    @Temporal(TemporalType.TIMESTAMP)
    @Column(name = "CreateDate", nullable = false)
    private Date createDate;

    @Basic
    @Column(name = "CreatorId", nullable = false)
    private Integer creatorId;

    @ManyToOne
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page page;

    @ManyToOne
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate pageTemplate;

    @ManyToOne
    @JoinColumn(name = "OpenGraphImageId", insertable = false, updatable = false)
    private ImageAsset openGraphImageAsset;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    @OneToMany(mappedBy = "pageVersion")
    private List<PagePublishStatusQuery> pagePublishStatusQueries = new ArrayList<>();

    @OneToMany(mappedBy = "pageVersion")
    private List<PageVersionBlock> pageVersionBlocks = new ArrayList<>();

    public Integer getPageVersionId() { return pageVersionId; }
    public void setPageVersionId(Integer pageVersionId) { this.pageVersionId = pageVersionId; }
    public Integer getPageId() { return pageId; }
    public void setPageId(Integer pageId) { this.pageId = pageId; }
    public Integer getPageTemplateId() { return pageTemplateId; }
    public void setPageTemplateId(Integer pageTemplateId) { this.pageTemplateId = pageTemplateId; }
    public Integer getDisplayVersion() { return displayVersion; }
    public void setDisplayVersion(Integer displayVersion) { this.displayVersion = displayVersion; }
    public String getTitle() { return title; }
    public void setTitle(String title) { this.title = title; }
    public String getMetaDescription() { return metaDescription; }
    public void setMetaDescription(String metaDescription) { this.metaDescription = metaDescription; }
    public Integer getWorkFlowStatusId() { return workFlowStatusId; }
    public void setWorkFlowStatusId(Integer workFlowStatusId) { this.workFlowStatusId = workFlowStatusId; }
    public Boolean getExcludeFromSitemap() { return excludeFromSitemap; }
    public void setExcludeFromSitemap(Boolean excludeFromSitemap) { this.excludeFromSitemap = excludeFromSitemap; }
    public String getOpenGraphTitle() { return openGraphTitle; }
    public void setOpenGraphTitle(String openGraphTitle) { this.openGraphTitle = openGraphTitle; }
    public String getOpenGraphDescription() { return openGraphDescription; }
    public void setOpenGraphDescription(String openGraphDescription) { this.openGraphDescription = openGraphDescription; }
    public Integer getOpenGraphImageId() { return openGraphImageId; }
    public void setOpenGraphImageId(Integer openGraphImageId) { this.openGraphImageId = openGraphImageId; }
    public Date getCreateDate() { return createDate; }
    public void setCreateDate(Date createDate) { this.createDate = createDate; }
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
    public Page getPage() { return page; }
    public void setPage(Page page) { this.page = page; }
    public PageTemplate getPageTemplate() { return pageTemplate; }
    public void setPageTemplate(PageTemplate pageTemplate) { this.pageTemplate = pageTemplate; }
    public ImageAsset getOpenGraphImageAsset() { return openGraphImageAsset; }
    public void setOpenGraphImageAsset(ImageAsset openGraphImageAsset) { this.openGraphImageAsset = openGraphImageAsset; }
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
import java.util.Date;

@Entity
@Table(name = "{{schema}}.PageVersionBlock")
public class PageVersionBlock {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageVersionBlockId")
    private Integer pageVersionBlockId;

    @Basic
    @Column(name = "PageVersionId", nullable = false)
    private Integer pageVersionId;

    @Basic
    @Column(name = "PageTemplateRegionId", nullable = false)
    private Integer pageTemplateRegionId;

    @Basic
    @Column(name = "PageBlockTypeId", nullable = false)
    private Integer pageBlockTypeId;

    @Basic
    @Column(name = "SerializedData", nullable = false)
    private String serializedData;

    @Basic
    @Column(name = "Ordering", nullable = false)
    private Integer ordering;

    @Temporal(TemporalType.TIMESTAMP)
    @Column(name = "CreateDate", nullable = false)
    private Date createDate;

    @Basic
    @Column(name = "CreatorId", nullable = false)
    private Integer creatorId;

    @Temporal(TemporalType.TIMESTAMP)
    @Column(name = "UpdateDate", nullable = false)
    private Date updateDate;

    @Basic
    @Column(name = "PageBlockTypeTemplateId")
    private Integer pageBlockTypeTemplateId;

    @ManyToOne
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion pageVersion;

    @ManyToOne
    @JoinColumn(name = "PageTemplateRegionId", insertable = false, updatable = false)
    private PageTemplateRegion pageTemplateRegion;

    @ManyToOne
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType pageBlockType;

    @ManyToOne
    @JoinColumn(name = "PageBlockTypeTemplateId", insertable = false, updatable = false)
    private PageBlockTypeTemplate pageBlockTypeTemplate;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    public Integer getPageVersionBlockId() { return pageVersionBlockId; }
    public void setPageVersionBlockId(Integer pageVersionBlockId) { this.pageVersionBlockId = pageVersionBlockId; }
    public Integer getPageVersionId() { return pageVersionId; }
    public void setPageVersionId(Integer pageVersionId) { this.pageVersionId = pageVersionId; }
    public Integer getPageTemplateRegionId() { return pageTemplateRegionId; }
    public void setPageTemplateRegionId(Integer pageTemplateRegionId) { this.pageTemplateRegionId = pageTemplateRegionId; }
    public Integer getPageBlockTypeId() { return pageBlockTypeId; }
    public void setPageBlockTypeId(Integer pageBlockTypeId) { this.pageBlockTypeId = pageBlockTypeId; }
    public String getSerializedData() { return serializedData; }
    public void setSerializedData(String serializedData) { this.serializedData = serializedData; }
    public Integer getOrdering() { return ordering; }
    public void setOrdering(Integer ordering) { this.ordering = ordering; }
    public Date getCreateDate() { return createDate; }
    public void setCreateDate(Date createDate) { this.createDate = createDate; }
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
    public Date getUpdateDate() { return updateDate; }
    public void setUpdateDate(Date updateDate) { this.updateDate = updateDate; }
    public Integer getPageBlockTypeTemplateId() { return pageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(Integer pageBlockTypeTemplateId) { this.pageBlockTypeTemplateId = pageBlockTypeTemplateId; }
    public PageVersion getPageVersion() { return pageVersion; }
    public void setPageVersion(PageVersion pageVersion) { this.pageVersion = pageVersion; }
    public PageTemplateRegion getPageTemplateRegion() { return pageTemplateRegion; }
    public void setPageTemplateRegion(PageTemplateRegion pageTemplateRegion) { this.pageTemplateRegion = pageTemplateRegion; }
    public PageBlockType getPageBlockType() { return pageBlockType; }
    public void setPageBlockType(PageBlockType pageBlockType) { this.pageBlockType = pageBlockType; }
    public PageBlockTypeTemplate getPageBlockTypeTemplate() { return pageBlockTypeTemplate; }
    public void setPageBlockTypeTemplate(PageBlockTypeTemplate pageBlockTypeTemplate) { this.pageBlockTypeTemplate = pageBlockTypeTemplate; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }

    public int GetVersionBlockId() {
        return pageVersionBlockId;
    }
}
```

FILE: PagePublishStatusQuery.java | JavaEntity

```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "{{schema}}.PagePublishStatusQuery")
@IdClass(PagePublishStatusQuery.PagePublishStatusQueryId.class)
public class PagePublishStatusQuery {

    @Id
    @Column(name = "PageId", nullable = false)
    private Integer pageId;

    @Id
    @Column(name = "PublishStatusQueryId", nullable = false)
    private Short publishStatusQueryId;

    @Basic
    @Column(name = "PageVersionId", nullable = false)
    private Integer pageVersionId;

    @ManyToOne
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page page;

    @ManyToOne
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion pageVersion;

    public Integer getPageId() { return pageId; }
    public void setPageId(Integer pageId) { this.pageId = pageId; }
    public Short getPublishStatusQueryId() { return publishStatusQueryId; }
    public void setPublishStatusQueryId(Short publishStatusQueryId) { this.publishStatusQueryId = publishStatusQueryId; }
    public Integer getPageVersionId() { return pageVersionId; }
    public void setPageVersionId(Integer pageVersionId) { this.pageVersionId = pageVersionId; }
    public Page getPage() { return page; }
    public void setPage(Page page) { this.page = page; }
    public PageVersion getPageVersion() { return pageVersion; }
    public void setPageVersion(PageVersion pageVersion) { this.pageVersion = pageVersion; }

    public static class PagePublishStatusQueryId implements Serializable {
        private Integer pageId;
        private Short publishStatusQueryId;

        public PagePublishStatusQueryId() { }

        public Integer getPageId() { return pageId; }
        public void setPageId(Integer pageId) { this.pageId = pageId; }
        public Short getPublishStatusQueryId() { return publishStatusQueryId; }
        public void setPublishStatusQueryId(Short publishStatusQueryId) { this.publishStatusQueryId = publishStatusQueryId; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof PagePublishStatusQueryId other)) return false;
            return Objects.equals(pageId, other.pageId) && Objects.equals(publishStatusQueryId, other.publishStatusQueryId);
        }

        @Override
        public int hashCode() { return Objects.hash(pageId, publishStatusQueryId); }
    }
}
```

FILE: AuthenticateUserCredentialsQuery.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AuthenticateUserCredentialsQuery {

    public static TypedQuery<User> AuthenticateUserCredentialsQuery(EntityManager em, String userAreaCode, String uniqueUsername) {
        TypedQuery<User> query = em.createQuery(
            "SELECT u FROM User u WHERE u.userAreaCode = :userAreaCode AND u.isSystemAccount = FALSE AND u.deletedDate IS NULL AND u.deactivatedDate IS NULL AND u.uniqueUsername = :uniqueUsername",
            User.class);
        query.setParameter("userAreaCode", userAreaCode);
        query.setParameter("uniqueUsername", uniqueUsername);
        return query;
    }
}
```

FILE: AuthenticateUserCredentialsQuery.jpql | JpqlQuery

```
SELECT u FROM User u WHERE u.userAreaCode = :userAreaCode AND u.isSystemAccount = FALSE AND u.deletedDate IS NULL AND u.deactivatedDate IS NULL AND u.uniqueUsername = :uniqueUsername
```

FILE: GetAllActiveLocalesQuery.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllActiveLocalesQuery {

    public static TypedQuery<Locale> GetAllActiveLocalesQuery(EntityManager em) {
        return em.createQuery(
            "SELECT l FROM Locale l WHERE l.isActive = TRUE ORDER BY l.localeName",
            Locale.class);
    }
}
```

FILE: GetAllActiveLocalesQuery.jpql | JpqlQuery

```
SELECT l FROM Locale l WHERE l.isActive = TRUE ORDER BY l.localeName
```

FILE: GetAllPageBlockTypeSummariesQuery.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageBlockTypeSummariesQuery {

    public static TypedQuery<PageBlockType> GetAllPageBlockTypeSummariesQuery(EntityManager em) {
        return em.createQuery(
            "SELECT DISTINCT p FROM PageBlockType p LEFT JOIN FETCH p.pageBlockTemplates WHERE p.isArchived = FALSE ORDER BY p.name",
            PageBlockType.class);
    }
}
```

FILE: GetAllPageBlockTypeSummariesQuery.jpql | JpqlQuery

```
SELECT DISTINCT p FROM PageBlockType p LEFT JOIN FETCH p.pageBlockTemplates WHERE p.isArchived = FALSE ORDER BY p.name
```

FILE: GetAllPageDirectoryRoutesQuery.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageDirectoryRoutesQuery {

    public static TypedQuery<PageDirectory> GetAllPageDirectoryRoutesQuery(EntityManager em) {
        return em.createQuery(
            "SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.accessRules LEFT JOIN FETCH d.pageDirectoryLocales",
            PageDirectory.class);
    }
}
```

FILE: GetAllPageDirectoryRoutesQuery.jpql | JpqlQuery

```
SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.accessRules LEFT JOIN FETCH d.pageDirectoryLocales
```

FILE: GetAllPageGroupMicroSummariesQuery.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupMicroSummariesQuery {

    public static Query GetAllPageGroupMicroSummariesQuery(EntityManager em) {
        return em.createQuery(
            "SELECT g.groupName, g.pageGroupId, g.parentGroupId FROM PageGroup g ORDER BY g.groupName");
    }
}
```

FILE: GetAllPageGroupMicroSummariesQuery.jpql | JpqlQuery

```
SELECT g.groupName, g.pageGroupId, g.parentGroupId FROM PageGroup g ORDER BY g.groupName
```

FILE: GetAllPageGroupSummariesQuery.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupSummariesQuery {

    public static Query GetAllPageGroupSummariesQuery(EntityManager em) {
        return em.createQuery(
            "SELECT g, g.creator, SIZE(g.pageGroupItems) FROM PageGroup g ORDER BY g.groupName");
    }
}
```

FILE: GetAllPageGroupSummariesQuery.jpql | JpqlQuery

```
SELECT g, g.creator, SIZE(g.pageGroupItems) FROM PageGroup g ORDER BY g.groupName
```

FILE: GetAllPageTemplateMicroSummariesQuery.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageTemplateMicroSummariesQuery {

    public static TypedQuery<PageTemplate> GetAllPageTemplateMicroSummariesQuery(EntityManager em) {
        return em.createQuery(
            "SELECT t FROM PageTemplate t WHERE t.isArchived = FALSE ORDER BY t.fileName",
            PageTemplate.class);
    }
}
```

FILE: GetAllPageTemplateMicroSummariesQuery.jpql | JpqlQuery

```
SELECT t FROM PageTemplate t WHERE t.isArchived = FALSE ORDER BY t.fileName
```

FILE: GetPageAccessRuleSetDetailsByPageIdQuery.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageIdQuery {

    public static TypedQuery<Page> GetPageAccessRuleSetDetailsByPageIdQuery(EntityManager em, Integer pageId) {
        TypedQuery<Page> query = em.createQuery(
            "SELECT p FROM Page p LEFT JOIN FETCH p.accessRules WHERE p.pageId = :pageId",
            Page.class);
        query.setParameter("pageId", pageId);
        return query;
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQuery.jpql | JpqlQuery

```
SELECT p FROM Page p LEFT JOIN FETCH p.accessRules WHERE p.pageId = :pageId
```

FILE: GetPageAccessRuleSetDetailsByPageIdInheritedRulesQuery.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageIdInheritedRulesQuery {

    public static TypedQuery<PageDirectoryClosure> GetPageAccessRuleSetDetailsByPageIdInheritedRulesQuery(EntityManager em, Integer pageDirectoryId) {
        TypedQuery<PageDirectoryClosure> query = em.createQuery(
            "SELECT DISTINCT c FROM PageDirectoryClosure c JOIN FETCH c.ancestorPageDirectory a LEFT JOIN FETCH a.accessRules LEFT JOIN FETCH a.pageDirectoryPath WHERE c.descendantPageDirectoryId = :pageDirectoryId AND EXISTS (SELECT 1 FROM PageDirectoryAccessRule r WHERE r.pageDirectoryId = c.ancestorPageDirectoryId) ORDER BY c.distance DESC",
            PageDirectoryClosure.class);
        query.setParameter("pageDirectoryId", pageDirectoryId);
        return query;
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdInheritedRulesQuery.jpql | JpqlQuery

```
SELECT DISTINCT c FROM PageDirectoryClosure c JOIN FETCH c.ancestorPageDirectory a LEFT JOIN FETCH a.accessRules LEFT JOIN FETCH a.pageDirectoryPath WHERE c.descendantPageDirectoryId = :pageDirectoryId AND EXISTS (SELECT 1 FROM PageDirectoryAccessRule r WHERE r.pageDirectoryId = c.ancestorPageDirectoryId) ORDER BY c.distance DESC
```

FILE: GetPageDetailsByIdQuery.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDetailsByIdQuery {

    public static TypedQuery<PageVersion> GetPageDetailsByIdQuery(EntityManager em, Integer id) {
        TypedQuery<PageVersion> query = em.createQuery(
            "SELECT DISTINCT v FROM PageVersion v JOIN FETCH v.creator JOIN FETCH v.pageTemplate JOIN FETCH v.page p LEFT JOIN FETCH p.creator LEFT JOIN FETCH p.pageTags pt LEFT JOIN FETCH pt.tag LEFT JOIN FETCH v.openGraphImageAsset LEFT JOIN FETCH v.openGraphImageAsset.creator WHERE v.pageTemplate.isArchived = FALSE AND v.pageId = :id ORDER BY CASE WHEN v.workFlowStatusId = 1 THEN 1 ELSE 0 END DESC, CASE WHEN v.workFlowStatusId = 2 THEN 1 ELSE 0 END DESC, v.createDate DESC",
            PageVersion.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetPageDetailsByIdQuery.jpql | JpqlQuery

```
SELECT DISTINCT v FROM PageVersion v JOIN FETCH v.creator JOIN FETCH v.pageTemplate JOIN FETCH v.page p LEFT JOIN FETCH p.creator LEFT JOIN FETCH p.pageTags pt LEFT JOIN FETCH pt.tag LEFT JOIN FETCH v.openGraphImageAsset LEFT JOIN FETCH v.openGraphImageAsset.creator WHERE v.pageTemplate.isArchived = FALSE AND v.pageId = :id ORDER BY CASE WHEN v.workFlowStatusId = 1 THEN 1 ELSE 0 END DESC, CASE WHEN v.workFlowStatusId = 2 THEN 1 ELSE 0 END DESC, v.createDate DESC
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryIdQuery {

    public static TypedQuery<PageDirectory> GetPageDirectoryAccessDetailsByPageDirectoryIdQuery(EntityManager em, Integer pageDirectoryId) {
        TypedQuery<PageDirectory> query = em.createQuery(
            "SELECT d FROM PageDirectory d LEFT JOIN FETCH d.accessRules WHERE d.pageDirectoryId = :pageDirectoryId",
            PageDirectory.class);
        query.setParameter("pageDirectoryId", pageDirectoryId);
        return query;
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery.jpql | JpqlQuery

```
SELECT d FROM PageDirectory d LEFT JOIN FETCH d.accessRules WHERE d.pageDirectoryId = :pageDirectoryId
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdInheritedRulesQuery.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryIdInheritedRulesQuery {

    public static TypedQuery<PageDirectoryClosure> GetPageDirectoryAccessDetailsByPageDirectoryIdInheritedRulesQuery(EntityManager em, Integer pageDirectoryId) {
        TypedQuery<PageDirectoryClosure> query = em.createQuery(
            "SELECT DISTINCT c FROM PageDirectoryClosure c JOIN FETCH c.ancestorPageDirectory a LEFT JOIN FETCH a.accessRules LEFT JOIN FETCH a.pageDirectoryPath WHERE c.descendantPageDirectoryId = :pageDirectoryId AND c.ancestorPageDirectoryId <> c.descendantPageDirectoryId AND EXISTS (SELECT 1 FROM PageDirectoryAccessRule r WHERE r.pageDirectoryId = c.ancestorPageDirectoryId) ORDER BY c.distance DESC",
            PageDirectoryClosure.class);
        query.setParameter("pageDirectoryId", pageDirectoryId);
        return query;
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdInheritedRulesQuery.jpql | JpqlQuery

```
SELECT DISTINCT c FROM PageDirectoryClosure c JOIN FETCH c.ancestorPageDirectory a LEFT JOIN FETCH a.accessRules LEFT JOIN FETCH a.pageDirectoryPath WHERE c.descendantPageDirectoryId = :pageDirectoryId AND c.ancestorPageDirectoryId <> c.descendantPageDirectoryId AND EXISTS (SELECT 1 FROM PageDirectoryAccessRule r WHERE r.pageDirectoryId = c.ancestorPageDirectoryId) ORDER BY c.distance DESC
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQuery.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageDirectoryEntityMicroSummariesByIdRangeQuery {

    public static Query GetPageDirectoryEntityMicroSummariesByIdRangeQuery(EntityManager em, Collection<Integer> pageDirectoryIds) {
        Query query = em.createQuery(
            "SELECT d.pageDirectoryId, COALESCE(d.name, d.urlPath) FROM PageDirectory d WHERE d.pageDirectoryId IN :pageDirectoryIds");
        query.setParameter("pageDirectoryIds", pageDirectoryIds);
        return query;
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQuery.jpql | JpqlQuery

```
SELECT d.pageDirectoryId, COALESCE(d.name, d.urlPath) FROM PageDirectory d WHERE d.pageDirectoryId IN :pageDirectoryIds
```

FILE: GetPageDirectoryTreeQuery.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageDirectoryTreeQuery {

    public static Query GetPageDirectoryTreeQuery(EntityManager em) {
        return em.createQuery(
            "SELECT d, d.creator, (SELECT COUNT(p2.pageId) FROM Page p2 WHERE p2.pageDirectory = d) FROM PageDirectory d LEFT JOIN FETCH d.creator");
    }
}
```

FILE: GetPageDirectoryTreeQuery.jpql | JpqlQuery

```
SELECT d, d.creator, (SELECT COUNT(p2.pageId) FROM Page p2 WHERE p2.pageDirectory = d) FROM PageDirectory d LEFT JOIN FETCH d.creator
```

FILE: GetPageRegionDetailsByPageVersionIdQuery.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRegionDetailsByPageVersionIdQuery {

    public static TypedQuery<PageVersionBlock> GetPageRegionDetailsByPageVersionIdQuery(EntityManager em, Integer pageVersionId) {
        TypedQuery<PageVersionBlock> query = em.createQuery(
            "SELECT b FROM PageVersionBlock b JOIN FETCH b.pageBlockType WHERE b.pageBlockType.isArchived = FALSE AND b.pageVersionId = :pageVersionId",
            PageVersionBlock.class);
        query.setParameter("pageVersionId", pageVersionId);
        return query;
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdQuery.jpql | JpqlQuery

```
SELECT b FROM PageVersionBlock b JOIN FETCH b.pageBlockType WHERE b.pageBlockType.isArchived = FALSE AND b.pageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdQuery.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByIdQuery {

    public static TypedQuery<PageVersion> GetPageRenderDetailsByIdQuery(EntityManager em, Integer pageId, Integer pageVersionId) {
        TypedQuery<PageVersion> query = em.createQuery(
            "SELECT v FROM PageVersion v JOIN FETCH v.page LEFT JOIN FETCH v.openGraphImageAsset JOIN FETCH v.pageTemplate pt LEFT JOIN FETCH pt.pageTemplateRegions WHERE v.pageTemplate.isArchived = FALSE AND v.pageId = :pageId AND v.pageVersionId = :pageVersionId",
            PageVersion.class);
        query.setParameter("pageId", pageId);
        query.setParameter("pageVersionId", pageVersionId);
        return query;
    }
}
```

FILE: GetPageRenderDetailsByIdQuery.jpql | JpqlQuery

```
SELECT v FROM PageVersion v JOIN FETCH v.page LEFT JOIN FETCH v.openGraphImageAsset JOIN FETCH v.pageTemplate pt LEFT JOIN FETCH pt.pageTemplateRegions WHERE v.pageTemplate.isArchived = FALSE AND v.pageId = :pageId AND v.pageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdPageVersionBlocksQuery.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByIdPageVersionBlocksQuery {

    public static TypedQuery<PageVersionBlock> GetPageRenderDetailsByIdPageVersionBlocksQuery(EntityManager em, Integer pageVersionId) {
        TypedQuery<PageVersionBlock> query = em.createQuery(
            "SELECT b FROM PageVersionBlock b JOIN FETCH b.pageBlockType WHERE b.pageBlockType.isArchived = FALSE AND b.pageVersionId = :pageVersionId",
            PageVersionBlock.class);
        query.setParameter("pageVersionId", pageVersionId);
        return query;
    }
}
```

FILE: GetPageRenderDetailsByIdPageVersionBlocksQuery.jpql | JpqlQuery

```
SELECT b FROM PageVersionBlock b JOIN FETCH b.pageBlockType WHERE b.pageBlockType.isArchived = FALSE AND b.pageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdRangePageVersionBlocksQuery.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetPageRenderDetailsByIdRangePageVersionBlocksQuery {

    public static TypedQuery<PageVersionBlock> GetPageRenderDetailsByIdRangePageVersionBlocksQuery(EntityManager em, Collection<Integer> versionIds) {
        TypedQuery<PageVersionBlock> query = em.createQuery(
            "SELECT b FROM PageVersionBlock b JOIN FETCH b.pageBlockType WHERE b.pageBlockType.isArchived = FALSE AND b.pageVersionId IN :versionIds",
            PageVersionBlock.class);
        query.setParameter("versionIds", versionIds);
        return query;
    }
}
```

FILE: GetPageRenderDetailsByIdRangePageVersionBlocksQuery.jpql | JpqlQuery

```
SELECT b FROM PageVersionBlock b JOIN FETCH b.pageBlockType WHERE b.pageBlockType.isArchived = FALSE AND b.pageVersionId IN :versionIds
```

FILE: GetPageRenderSummaryByIdQuery.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderSummaryByIdQuery {

    public static TypedQuery<PageVersion> GetPageRenderSummaryByIdQuery(EntityManager em, Integer pageId, Integer pageVersionId) {
        TypedQuery<PageVersion> query = em.createQuery(
            "SELECT v FROM PageVersion v LEFT JOIN FETCH v.openGraphImageAsset WHERE v.pageTemplate.isArchived = FALSE AND v.pageId = :pageId AND v.pageVersionId = :pageVersionId",
            PageVersion.class);
        query.setParameter("pageId", pageId);
        query.setParameter("pageVersionId", pageVersionId);
        return query;
    }
}
```

FILE: GetPageRenderSummaryByIdQuery.jpql | JpqlQuery

```
SELECT v FROM PageVersion v LEFT JOIN FETCH v.openGraphImageAsset WHERE v.pageTemplate.isArchived = FALSE AND v.pageId = :pageId AND v.pageVersionId = :pageVersionId
```

FILE: GetPageRouteLookupQueryPagesQuery.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupQueryPagesQuery {

    public static TypedQuery<Page> GetPageRouteLookupQueryPagesQuery(EntityManager em) {
        return em.createQuery(
            "SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.accessRules",
            Page.class);
    }
}
```

FILE: GetPageRouteLookupQueryPagesQuery.jpql | JpqlQuery

```
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.accessRules
```

FILE: GetPageRouteLookupQueryPageVersionsQuery.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupQueryPageVersionsQuery {

    public static Query GetPageRouteLookupQueryPageVersionsQuery(EntityManager em) {
        return em.createQuery(
            "SELECT v.pageId, v.pageVersionId, v.title, v.workFlowStatusId, v.createDate, v.excludeFromSitemap, v.pageTemplateId FROM PageVersion v WHERE v.pageTemplate.isArchived = FALSE");
    }
}
```

FILE: GetPageRouteLookupQueryPageVersionsQuery.jpql | JpqlQuery

```
SELECT v.pageId, v.pageVersionId, v.title, v.workFlowStatusId, v.createDate, v.excludeFromSitemap, v.pageTemplateId FROM PageVersion v WHERE v.pageTemplate.isArchived = FALSE
```

FILE: GetPageRouteLookupQueryPageTemplatesQuery.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupQueryPageTemplatesQuery {

    public static Query GetPageRouteLookupQueryPageTemplatesQuery(EntityManager em) {
        return em.createQuery(
            "SELECT t.pageTemplateId, (SELECT COUNT(r.pageTemplateRegionId) FROM PageTemplateRegion r WHERE r.pageTemplate = t AND r.isCustomEntityRegion = FALSE), (SELECT COUNT(r.pageTemplateRegionId) FROM PageTemplateRegion r WHERE r.pageTemplate = t AND r.isCustomEntityRegion = TRUE) FROM PageTemplate t WHERE t.isArchived = FALSE");
    }
}
```

FILE: GetPageRouteLookupQueryPageTemplatesQuery.jpql | JpqlQuery

```
SELECT t.pageTemplateId, (SELECT COUNT(r.pageTemplateRegionId) FROM PageTemplateRegion r WHERE r.pageTemplate = t AND r.isCustomEntityRegion = FALSE), (SELECT COUNT(r.pageTemplateRegionId) FROM PageTemplateRegion r WHERE r.pageTemplate = t AND r.isCustomEntityRegion = TRUE) FROM PageTemplate t WHERE t.isArchived = FALSE
```

FILE: GetPageRouteLookupQueryAccessRulesQuery.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupQueryAccessRulesQuery {

    public static TypedQuery<PageAccessRule> GetPageRouteLookupQueryAccessRulesQuery(EntityManager em) {
        return em.createQuery(
            "SELECT r FROM PageAccessRule r ORDER BY r.userAreaCode, r.roleId",
            PageAccessRule.class);
    }
}
```

FILE: GetPageRouteLookupQueryAccessRulesQuery.jpql | JpqlQuery

```
SELECT r FROM PageAccessRule r ORDER BY r.userAreaCode, r.roleId
```

FILE: GetPageSummariesByIdRangeQuery.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetPageSummariesByIdRangeQuery {

    public static TypedQuery<Page> GetPageSummariesByIdRangeQuery(EntityManager em, Collection<Integer> pageIds) {
        TypedQuery<Page> query = em.createQuery(
            "SELECT DISTINCT p.page FROM PagePublishStatusQuery p JOIN FETCH p.page JOIN FETCH p.page.creator WHERE p.publishStatusQueryId = 0 AND p.pageVersion.pageTemplate.isArchived = FALSE AND p.page.pageId IN :pageIds",
            Page.class);
        query.setParameter("pageIds", pageIds);
        return query;
    }
}
```

FILE: GetPageSummariesByIdRangeQuery.jpql | JpqlQuery

```
SELECT DISTINCT p.page FROM PagePublishStatusQuery p JOIN FETCH p.page JOIN FETCH p.page.creator WHERE p.publishStatusQueryId = 0 AND p.pageVersion.pageTemplate.isArchived = FALSE AND p.page.pageId IN :pageIds
```

FILE: GetPageTemplateDetailsByIdQuery.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageTemplateDetailsByIdQuery {

    public static TypedQuery<PageTemplate> GetPageTemplateDetailsByIdQuery(EntityManager em, Integer pageTemplateId) {
        TypedQuery<PageTemplate> query = em.createQuery(
            "SELECT t FROM PageTemplate t LEFT JOIN FETCH t.pageTemplateRegions WHERE t.pageTemplateId = :pageTemplateId",
            PageTemplate.class);
        query.setParameter("pageTemplateId", pageTemplateId);
        return query;
    }
}
```

FILE: GetPageTemplateDetailsByIdQuery.jpql | JpqlQuery

```
SELECT t FROM PageTemplate t LEFT JOIN FETCH t.pageTemplateRegions WHERE t.pageTemplateId = :pageTemplateId
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQuery.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageVersionBlockEntityMicroSummariesByIdRangeQuery {

    public static Query GetPageVersionBlockEntityMicroSummariesByIdRangeQuery(EntityManager em, Collection<Integer> pageVersionBlockIds) {
        Query query = em.createQuery(
            "SELECT b.pageVersionBlockId, b.pageVersion.pageId, b.pageVersion.title, (SELECT COUNT(q) FROM PagePublishStatusQuery q WHERE q.pageVersion = b.pageVersion) FROM PageVersionBlock b WHERE b.pageBlockType.isArchived = FALSE AND b.pageVersionBlockId IN :pageVersionBlockIds");
        query.setParameter("pageVersionBlockIds", pageVersionBlockIds);
        return query;
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQuery.jpql | JpqlQuery

```
SELECT b.pageVersionBlockId, b.pageVersion.pageId, b.pageVersion.title, (SELECT COUNT(q) FROM PagePublishStatusQuery q WHERE q.pageVersion = b.pageVersion) FROM PageVersionBlock b WHERE b.pageBlockType.isArchived = FALSE AND b.pageVersionBlockId IN :pageVersionBlockIds
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionBlockRenderDetailsByIdQuery {

    public static TypedQuery<PageVersionBlock> GetPageVersionBlockRenderDetailsByIdQuery(EntityManager em, Integer pageVersionBlockId) {
        TypedQuery<PageVersionBlock> query = em.createQuery(
            "SELECT b FROM PageVersionBlock b JOIN FETCH b.pageBlockType WHERE b.pageBlockType.isArchived = FALSE AND b.pageVersionBlockId = :pageVersionBlockId",
            PageVersionBlock.class);
        query.setParameter("pageVersionBlockId", pageVersionBlockId);
        return query;
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery.jpql | JpqlQuery

```
SELECT b FROM PageVersionBlock b JOIN FETCH b.pageBlockType WHERE b.pageBlockType.isArchived = FALSE AND b.pageVersionBlockId = :pageVersionBlockId
```

FILE: GetPageVersionBlockRenderDetailsOrderedBlockIdsQuery.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionBlockRenderDetailsOrderedBlockIdsQuery {

    public static TypedQuery<Integer> GetPageVersionBlockRenderDetailsOrderedBlockIdsQuery(EntityManager em, Integer pageVersionId, Integer pageTemplateRegionId) {
        TypedQuery<Integer> query = em.createQuery(
            "SELECT b.pageVersionBlockId FROM PageVersionBlock b JOIN b.pageBlockType bt WHERE b.pageBlockType.isArchived = FALSE AND b.pageVersionId = :pageVersionId AND b.pageTemplateRegionId = :pageTemplateRegionId ORDER BY b.ordering",
            Integer.class);
        query.setParameter("pageVersionId", pageVersionId);
        query.setParameter("pageTemplateRegionId", pageTemplateRegionId);
        return query;
    }
}
```

FILE: GetPageVersionBlockRenderDetailsOrderedBlockIdsQuery.jpql | JpqlQuery

```
SELECT b.pageVersionBlockId FROM PageVersionBlock b JOIN b.pageBlockType bt WHERE b.pageBlockType.isArchived = FALSE AND b.pageVersionId = :pageVersionId AND b.pageTemplateRegionId = :pageTemplateRegionId ORDER BY b.ordering
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQuery.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageVersionEntityMicroSummariesByIdRangeQuery {

    public static Query GetPageVersionEntityMicroSummariesByIdRangeQuery(EntityManager em, Collection<Integer> pageVersionIds) {
        Query query = em.createQuery(
            "SELECT v.pageVersionId, v.pageId, v.title, (SELECT COUNT(q) FROM PagePublishStatusQuery q WHERE q.pageVersion = v) FROM PageVersion v WHERE v.pageVersionId IN :pageVersionIds");
        query.setParameter("pageVersionIds", pageVersionIds);
        return query;
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQuery.jpql | JpqlQuery

```
SELECT v.pageVersionId, v.pageId, v.title, (SELECT COUNT(q) FROM PagePublishStatusQuery q WHERE q.pageVersion = v) FROM PageVersion v WHERE v.pageVersionId IN :pageVersionIds
```

FILE: GetPageVersionSummariesByPageIdQuery.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionSummariesByPageIdQuery {

    public static TypedQuery<PageVersion> GetPageVersionSummariesByPageIdQuery(EntityManager em, Integer id) {
        TypedQuery<PageVersion> query = em.createQuery(
            "SELECT DISTINCT v FROM PageVersion v JOIN FETCH v.creator JOIN FETCH v.pageTemplate LEFT JOIN FETCH v.openGraphImageAsset WHERE v.pageTemplate.isArchived = FALSE AND v.pageId = :id ORDER BY CASE WHEN v.workFlowStatusId = 1 THEN 1 ELSE 0 END DESC, v.createDate DESC",
            PageVersion.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetPageVersionSummariesByPageIdQuery.jpql | JpqlQuery

```
SELECT DISTINCT v FROM PageVersion v JOIN FETCH v.creator JOIN FETCH v.pageTemplate LEFT JOIN FETCH v.openGraphImageAsset WHERE v.pageTemplate.isArchived = FALSE AND v.pageId = :id ORDER BY CASE WHEN v.workFlowStatusId = 1 THEN 1 ELSE 0 END DESC, v.createDate DESC
```

FILE: GetRoleDetailsByRoleCodeQuery.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetRoleDetailsByRoleCodeQuery {

    public static Query GetRoleDetailsByRoleCodeQuery(EntityManager em) {
        return em.createQuery(
            "SELECT r.roleCode, r.roleId FROM Role r WHERE r.roleCode IS NOT NULL");
    }
}
```

FILE: GetRoleDetailsByRoleCodeQuery.jpql | JpqlQuery

```
SELECT r.roleCode, r.roleId FROM Role r WHERE r.roleCode IS NOT NULL
```

FILE: GetUpdateCurrentUserCommandByIdQuery.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdateCurrentUserCommandByIdQuery {

    public static Query GetUpdateCurrentUserCommandByIdQuery(EntityManager em, Integer userId) {
        Query query = em.createQuery(
            "SELECT u.email, u.firstName, u.lastName FROM User u WHERE u.isSystemAccount = FALSE AND u.deletedDate IS NULL AND u.deactivatedDate IS NULL AND u.userId = :userId");
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: GetUpdateCurrentUserCommandByIdQuery.jpql | JpqlQuery

```
SELECT u.email, u.firstName, u.lastName FROM User u WHERE u.isSystemAccount = FALSE AND u.deletedDate IS NULL AND u.deactivatedDate IS NULL AND u.userId = :userId
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQuery.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageAccessRuleSetCommandByIdQuery {

    public static TypedQuery<Page> GetUpdatePageAccessRuleSetCommandByIdQuery(EntityManager em, Integer id) {
        TypedQuery<Page> query = em.createQuery(
            "SELECT p FROM Page p LEFT JOIN FETCH p.accessRules WHERE p.pageId = :id",
            Page.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQuery.jpql | JpqlQuery

```
SELECT p FROM Page p LEFT JOIN FETCH p.accessRules WHERE p.pageId = :id
```

FILE: GetUpdatePageCommandByIdQuery.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageCommandByIdQuery {

    public static TypedQuery<Page> GetUpdatePageCommandByIdQuery(EntityManager em, Integer id) {
        TypedQuery<Page> query = em.createQuery(
            "SELECT p FROM Page p LEFT JOIN FETCH p.pageTags pt LEFT JOIN FETCH pt.tag WHERE p.pageId = :id",
            Page.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetUpdatePageCommandByIdQuery.jpql | JpqlQuery

```
SELECT p FROM Page p LEFT JOIN FETCH p.pageTags pt LEFT JOIN FETCH pt.tag WHERE p.pageId = :id
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery {

    public static TypedQuery<PageDirectory> GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery(EntityManager em, Integer id) {
        TypedQuery<PageDirectory> query = em.createQuery(
            "SELECT d FROM PageDirectory d LEFT JOIN FETCH d.accessRules WHERE d.pageDirectoryId = :id",
            PageDirectory.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery.jpql | JpqlQuery

```
SELECT d FROM PageDirectory d LEFT JOIN FETCH d.accessRules WHERE d.pageDirectoryId = :id
```

FILE: GetUpdatePageDirectoryCommandByIdQuery.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryCommandByIdQuery {

    public static TypedQuery<PageDirectory> GetUpdatePageDirectoryCommandByIdQuery(EntityManager em, Integer id) {
        TypedQuery<PageDirectory> query = em.createQuery(
            "SELECT d FROM PageDirectory d WHERE d.pageDirectoryId = :id",
            PageDirectory.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetUpdatePageDirectoryCommandByIdQuery.jpql | JpqlQuery

```
SELECT d FROM PageDirectory d WHERE d.pageDirectoryId = :id
```

FILE: GetUpdatePageDraftVersionCommandByIdQuery.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageDraftVersionCommandByIdQuery {

    public static Query GetUpdatePageDraftVersionCommandByIdQuery(EntityManager em, Integer id) {
        Query query = em.createQuery(
            "SELECT v.metaDescription, v.openGraphDescription, v.openGraphImageId, v.openGraphTitle, v.pageId, CASE WHEN v.excludeFromSitemap = TRUE THEN FALSE ELSE TRUE END, v.title FROM PageVersion v JOIN v.pageTemplate pt WHERE v.pageTemplate.isArchived = FALSE AND v.pageId = :id AND v.workFlowStatusId = 1");
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQuery.jpql | JpqlQuery

```
SELECT v.metaDescription, v.openGraphDescription, v.openGraphImageId, v.openGraphTitle, v.pageId, CASE WHEN v.excludeFromSitemap = TRUE THEN FALSE ELSE TRUE END, v.title FROM PageVersion v JOIN v.pageTemplate pt WHERE v.pageTemplate.isArchived = FALSE AND v.pageId = :id AND v.workFlowStatusId = 1
```

FILE: GetUpdatePageVersionBlockCommandByIdQuery.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageVersionBlockCommandByIdQuery {

    public static Query GetUpdatePageVersionBlockCommandByIdQuery(EntityManager em, Integer id) {
        Query query = em.createQuery(
            "SELECT b, b.pageBlockType.fileName FROM PageVersionBlock b WHERE b.pageVersionBlockId = :id");
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQuery.jpql | JpqlQuery

```
SELECT b, b.pageBlockType.fileName FROM PageVersionBlock b WHERE b.pageVersionBlockId = :id
```

FILE: GetUpdateUserCommandByIdQuery.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdateUserCommandByIdQuery {

    public static TypedQuery<User> GetUpdateUserCommandByIdQuery(EntityManager em, Integer id) {
        TypedQuery<User> query = em.createQuery(
            "SELECT u FROM User u WHERE u.deletedDate IS NULL AND u.isSystemAccount = FALSE AND u.userId = :id",
            User.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetUpdateUserCommandByIdQuery.jpql | JpqlQuery

```
SELECT u FROM User u WHERE u.deletedDate IS NULL AND u.isSystemAccount = FALSE AND u.userId = :id
```

FILE: GetUserDetailsByIdQuery.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserDetailsByIdQuery {

    public static TypedQuery<User> GetUserDetailsByIdQuery(EntityManager em, Integer userId) {
        TypedQuery<User> query = em.createQuery(
            "SELECT u FROM User u JOIN FETCH u.role LEFT JOIN FETCH u.creator WHERE u.userId = :userId",
            User.class);
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: GetUserDetailsByIdQuery.jpql | JpqlQuery

```
SELECT u FROM User u JOIN FETCH u.role LEFT JOIN FETCH u.creator WHERE u.userId = :userId
```

FILE: GetUserMicroSummaryByEmailQuery.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByEmailQuery {

    public static TypedQuery<User> GetUserMicroSummaryByEmailQuery(EntityManager em, String userAreaCode, String email) {
        TypedQuery<User> query = em.createQuery(
            "SELECT u FROM User u WHERE u.userAreaCode = :userAreaCode AND u.email = :email",
            User.class);
        query.setParameter("userAreaCode", userAreaCode);
        query.setParameter("email", email);
        return query;
    }
}
```

FILE: GetUserMicroSummaryByEmailQuery.jpql | JpqlQuery

```
SELECT u FROM User u WHERE u.userAreaCode = :userAreaCode AND u.email = :email
```

FILE: GetUserMicroSummaryByIdQuery.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByIdQuery {

    public static TypedQuery<User> GetUserMicroSummaryByIdQuery(EntityManager em, Integer userId) {
        TypedQuery<User> query = em.createQuery(
            "SELECT u FROM User u WHERE u.userId = :userId",
            User.class);
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: GetUserMicroSummaryByIdQuery.jpql | JpqlQuery

```
SELECT u FROM User u WHERE u.userId = :userId
```

FILE: GetUserMicroSummaryByUsernameQuery.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByUsernameQuery {

    public static TypedQuery<User> GetUserMicroSummaryByUsernameQuery(EntityManager em, String userAreaCode, String uniqueUsername) {
        TypedQuery<User> query = em.createQuery(
            "SELECT u FROM User u WHERE u.userAreaCode = :userAreaCode AND u.uniqueUsername = :uniqueUsername",
            User.class);
        query.setParameter("userAreaCode", userAreaCode);
        query.setParameter("uniqueUsername", uniqueUsername);
        return query;
    }
}
```

FILE: GetUserMicroSummaryByUsernameQuery.jpql | JpqlQuery

```
SELECT u FROM User u WHERE u.userAreaCode = :userAreaCode AND u.uniqueUsername = :uniqueUsername
```

FILE: GetUserSummaryByIdQuery.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserSummaryByIdQuery {

    public static TypedQuery<User> GetUserSummaryByIdQuery(EntityManager em, Integer userId) {
        TypedQuery<User> query = em.createQuery(
            "SELECT u FROM User u JOIN FETCH u.role LEFT JOIN FETCH u.creator WHERE u.userId = :userId",
            User.class);
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: GetUserSummaryByIdQuery.jpql | JpqlQuery

```
SELECT u FROM User u JOIN FETCH u.role LEFT JOIN FETCH u.creator WHERE u.userId = :userId
```

FILE: ValidateUserAccountVerificationByEmailQuery.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class ValidateUserAccountVerificationByEmailQuery {

    public static Query ValidateUserAccountVerificationByEmailQuery(EntityManager em, Integer userId) {
        Query query = em.createQuery(
            "SELECT u.email FROM User u WHERE u.userId = :userId");
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: ValidateUserAccountVerificationByEmailQuery.jpql | JpqlQuery

```
SELECT u.email FROM User u WHERE u.userId = :userId
```

REPORT:

```json
{
  "model": "Claude Opus 5 (claude-opus-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Page.AccessRuleViolationActionId and PageDirectory.AccessRuleViolationActionId are plain int columns and are mapped as Integer with @Basic only; no @Temporal is applied to them, since only the datetime2 columns are temporal.",
    "The CofoundryDbContext file has no JPA counterpart; its role is covered by the entity classes and the caller's programmatic persistence unit, so no file was emitted for it.",
    "The *Map.cs EF Core configuration files were folded into the annotations of the corresponding entity classes; no separate files exist for them because the allowed roles are JavaEntity, JavaQuery, JpqlQuery and SqlQuery.",
    "All 29 entity tables are mapped with @Table(name = \"{{schema}}.<Table>\") and every column is explicitly named with @Column because eclipselink.jpa.uppercase-column-names is not set.",
    "datetime2(7) columns are mapped as java.util.Date with @Temporal(TemporalType.TIMESTAMP); no java.time types were used to avoid EclipseLink temporal-conversion ambiguity.",
    "nvarchar(max) columns (Password, SecurityStamp, SerializedData, Description, FullUrlPath, OpenGraphDescription) are mapped as plain String without @Lob; EclipseLink reads them with getString, which the SQL Server JDBC driver supports for nvarchar(max), and length metadata does not affect reads.",
    "Where the input keeps both a scalar FK property and a navigation property for the same column (for example User.RoleId and User.Role), the scalar is mapped as the writable column and the association as @JoinColumn(insertable = false, updatable = false); reads are unaffected.",
    "PageDirectoryPath maps PageDirectoryId as its own scalar @Id and holds the PageDirectory association as a read-only @OneToOne on the same column (no @MapsId), so that the column is owned by exactly one writable attribute; the inverse side on PageDirectory is mappedBy = \"pageDirectory\".",
    "Composite keys use nested static @IdClass classes because only one public top-level class per file is allowed.",
    "WorkFlowStatus.Draft is assumed to be 1 and WorkFlowStatus.Published 2 (Cofoundry enum values with explicit numbering); these literals appear in the ORDER BY / WHERE of GetPageDetailsByIdQuery, GetPageVersionSummariesByPageIdQuery and GetUpdatePageDraftVersionCommandByIdQuery.",
    "PublishStatusQuery.Latest is assumed to be 0; this literal appears in GetPageSummariesByIdRangeQuery.",
    "Query methods and files are named after the query class referenced in the input (e.g. GetUserDetailsByIdQuery). Where one handler contains several distinct queries, descriptive suffixes were added to keep names unique (e.g. GetPageRouteLookupQueryPagesQuery, GetPageRenderDetailsByIdPageVersionBlocksQuery).",
    "LINQ Include(...) was translated to LEFT JOIN FETCH / JOIN FETCH as appropriate, with DISTINCT where multiple collection fetches occur, matching EF Core eager-loading semantics for the returned rows.",
    "Code commented out in the input (the FilterByStatus branches in GetPageRenderDetailsByIdQueryHandler, GetPageRenderSummaryByIdQueryHandler, GetPageRenderDetailsByIdRangeQueryHandler, the region query in GetPageRegionDetailsByPageVersionIdQueryHandler and the usage count in GetPageTemplateDetailsByIdQueryHandler) could not be compiled in the input either, so those queries were not translated.",
    "Boolean filtering such as !u.IsSystemAccount was translated to u.isSystemAccount = FALSE; on SQL Server this excludes NULL rows exactly as the EF Core negation of a nullable bit does.",
    "Helper methods referencing external Cofoundry types that are outside this task (Role.IsAnonymousRole, Role.IsSuperAdminRole, NavigationPropertyNotInitializedException) were dropped; pure-string helpers (Permission.GetUniqueCode, PageTemplate.IsCustomEntityTemplate, Page.GetId, PageAccessRule.GetId, PageDirectoryAccessRule.GetId, PageDirectory.GetId, PageVersionBlock.GetVersionBlockId, User.IsEnabled, User.CanSignIn) were kept with their original names.",
    "Projection queries return an untyped Query whose rows are Object[] with columns in the same order as the source projection; boolean values derived in C# (ShowInSiteMap, IsPreviousVersion, HasPageRegions, HasCustomEntityRegions) are returned as their negating source value or count so the caller can apply the same negation.",
    "Every query runs read-only without a transaction; no native SQL queries were needed, so no SqlQuery files were emitted."
  ]
}
```