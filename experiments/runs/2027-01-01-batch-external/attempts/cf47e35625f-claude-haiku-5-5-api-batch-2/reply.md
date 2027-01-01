FILE: EmailDomain.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import jakarta.persistence.*;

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
package Shop;

import jakarta.persistence.*;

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

FILE: Role.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;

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
package Shop;

import jakarta.persistence.*;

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

FILE: Tag.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import jakarta.persistence.*;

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

FILE: Locale.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;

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

FILE: ImageAsset.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import jakarta.persistence.*;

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

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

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
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
}
```

FILE: ImageAssetGroup.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import jakarta.persistence.*;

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

FILE: ImageAssetTagKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

public class ImageAssetTagKey implements Serializable {

    private int imageAssetId;
    private int tagId;

    public ImageAssetTagKey() { }
    public ImageAssetTagKey(int imageAssetId, int tagId) { this.imageAssetId = imageAssetId; this.tagId = tagId; }
    public int getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }
    public int getTagId() { return tagId; }
    public void setTagId(int tagId) { this.tagId = tagId; }

    @Override
    public boolean equals(Object o) {
        if (!(o instanceof ImageAssetTagKey k)) return false;
        return imageAssetId == k.imageAssetId && tagId == k.tagId;
    }

    @Override
    public int hashCode() { return 31 * imageAssetId + tagId; }
}
```

FILE: ImageAssetTag.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import jakarta.persistence.*;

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
}
```

FILE: ImageAssetGroupItemKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

public class ImageAssetGroupItemKey implements Serializable {

    private int imageAssetId;
    private int imageAssetGroupId;

    public ImageAssetGroupItemKey() { }
    public ImageAssetGroupItemKey(int imageAssetId, int imageAssetGroupId) { this.imageAssetId = imageAssetId; this.imageAssetGroupId = imageAssetGroupId; }
    public int getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }
    public int getImageAssetGroupId() { return imageAssetGroupId; }
    public void setImageAssetGroupId(int imageAssetGroupId) { this.imageAssetGroupId = imageAssetGroupId; }

    @Override
    public boolean equals(Object o) {
        if (!(o instanceof ImageAssetGroupItemKey k)) return false;
        return imageAssetId == k.imageAssetId && imageAssetGroupId == k.imageAssetGroupId;
    }

    @Override
    public int hashCode() { return 31 * imageAssetId + imageAssetGroupId; }
}
```

FILE: ImageAssetGroupItem.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import jakarta.persistence.*;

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
}
```

FILE: User.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import jakarta.persistence.*;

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

    @Column(name = "RoleId")
    private int roleId;

    @Column(name = "UserAreaCode")
    private String userAreaCode;

    @Column(name = "PasswordHashVersion")
    private Integer passwordHashVersion;

    @Column(name = "IsSystemAccount")
    private Boolean isSystemAccount;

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

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role role;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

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
    public Role getRole() { return role; }
    public void setRole(Role role) { this.role = role; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
}
```

FILE: PageDirectory.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;
import jakarta.persistence.*;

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
    private Integer accessRuleViolationActionId;

    @Column(name = "UserAreaCodeForSignInRedirect")
    private String userAreaCodeForSignInRedirect;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    @OneToMany(mappedBy = "pageDirectory")
    private Set<PageDirectoryAccessRule> accessRules = new HashSet<>();

    @OneToMany(mappedBy = "pageDirectory")
    private Set<PageDirectoryLocale> pageDirectoryLocales = new HashSet<>();

    @OneToOne(mappedBy = "pageDirectory", fetch = FetchType.LAZY)
    private PageDirectoryPath pageDirectoryPath;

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

    @Column(name = "FullUrlPath")
    private String fullUrlPath;

    @Column(name = "Depth")
    private int depth;

    @OneToOne(fetch = FetchType.LAZY)
    @MapsId
    @JoinColumn(name = "PageDirectoryId")
    private PageDirectory pageDirectory;

    public int getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    public String getFullUrlPath() { return fullUrlPath; }
    public void setFullUrlPath(String fullUrlPath) { this.fullUrlPath = fullUrlPath; }
    public int getDepth() { return depth; }
    public void setDepth(int depth) { this.depth = depth; }
    public PageDirectory getPageDirectory() { return pageDirectory; }
    public void setPageDirectory(PageDirectory pageDirectory) { this.pageDirectory = pageDirectory; }
}
```

FILE: PageDirectoryClosureKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

public class PageDirectoryClosureKey implements Serializable {

    private int ancestorPageDirectoryId;
    private int descendantPageDirectoryId;

    public PageDirectoryClosureKey() { }
    public PageDirectoryClosureKey(int ancestorPageDirectoryId, int descendantPageDirectoryId) { this.ancestorPageDirectoryId = ancestorPageDirectoryId; this.descendantPageDirectoryId = descendantPageDirectoryId; }
    public int getAncestorPageDirectoryId() { return ancestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int ancestorPageDirectoryId) { this.ancestorPageDirectoryId = ancestorPageDirectoryId; }
    public int getDescendantPageDirectoryId() { return descendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int descendantPageDirectoryId) { this.descendantPageDirectoryId = descendantPageDirectoryId; }

    @Override
    public boolean equals(Object o) {
        if (!(o instanceof PageDirectoryClosureKey k)) return false;
        return ancestorPageDirectoryId == k.ancestorPageDirectoryId && descendantPageDirectoryId == k.descendantPageDirectoryId;
    }

    @Override
    public int hashCode() { return 31 * ancestorPageDirectoryId + descendantPageDirectoryId; }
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

    @Column(name = "Distance")
    private int distance;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "AncestorPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory ancestorPageDirectory;

    public int getAncestorPageDirectoryId() { return ancestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int ancestorPageDirectoryId) { this.ancestorPageDirectoryId = ancestorPageDirectoryId; }
    public int getDescendantPageDirectoryId() { return descendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int descendantPageDirectoryId) { this.descendantPageDirectoryId = descendantPageDirectoryId; }
    public int getDistance() { return distance; }
    public void setDistance(int distance) { this.distance = distance; }
    public PageDirectory getAncestorPageDirectory() { return ancestorPageDirectory; }
    public void setAncestorPageDirectory(PageDirectory ancestorPageDirectory) { this.ancestorPageDirectory = ancestorPageDirectory; }
}
```

FILE: PageDirectoryAccessRule.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import jakarta.persistence.*;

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

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory pageDirectory;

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
    public PageDirectory getPageDirectory() { return pageDirectory; }
    public void setPageDirectory(PageDirectory pageDirectory) { this.pageDirectory = pageDirectory; }
}
```

FILE: PageDirectoryLocale.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import jakarta.persistence.*;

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

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory pageDirectory;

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
    public PageDirectory getPageDirectory() { return pageDirectory; }
    public void setPageDirectory(PageDirectory pageDirectory) { this.pageDirectory = pageDirectory; }
}
```

FILE: PageTemplate.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;
import jakarta.persistence.*;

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

import java.time.LocalDateTime;
import jakarta.persistence.*;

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

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate pageTemplate;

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
    public PageTemplate getPageTemplate() { return pageTemplate; }
    public void setPageTemplate(PageTemplate pageTemplate) { this.pageTemplate = pageTemplate; }
}
```

FILE: PageBlockType.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;
import jakarta.persistence.*;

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

import java.time.LocalDateTime;
import jakarta.persistence.*;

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

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType pageBlockType;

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
    public PageBlockType getPageBlockType() { return pageBlockType; }
    public void setPageBlockType(PageBlockType pageBlockType) { this.pageBlockType = pageBlockType; }
}
```

FILE: Page.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;
import jakarta.persistence.*;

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

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

    @OneToMany(mappedBy = "page")
    private Set<PageAccessRule> accessRules = new HashSet<>();

    @OneToMany(mappedBy = "page")
    private Set<PageTag> pageTags = new HashSet<>();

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
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
    public Set<PageAccessRule> getAccessRules() { return accessRules; }
    public void setAccessRules(Set<PageAccessRule> accessRules) { this.accessRules = accessRules; }
    public Set<PageTag> getPageTags() { return pageTags; }
    public void setPageTags(Set<PageTag> pageTags) { this.pageTags = pageTags; }
}
```

FILE: PageTagKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

public class PageTagKey implements Serializable {

    private int pageId;
    private int tagId;

    public PageTagKey() { }
    public PageTagKey(int pageId, int tagId) { this.pageId = pageId; this.tagId = tagId; }
    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public int getTagId() { return tagId; }
    public void setTagId(int tagId) { this.tagId = tagId; }

    @Override
    public boolean equals(Object o) {
        if (!(o instanceof PageTagKey k)) return false;
        return pageId == k.pageId && tagId == k.tagId;
    }

    @Override
    public int hashCode() { return 31 * pageId + tagId; }
}
```

FILE: PageTag.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import jakarta.persistence.*;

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

    @Column(name = "CreateDate")
    private LocalDateTime createDate;

    @Column(name = "CreatorId")
    private int creatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page page;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag tag;

    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public int getTagId() { return tagId; }
    public void setTagId(int tagId) { this.tagId = tagId; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    public Page getPage() { return page; }
    public void setPage(Page page) { this.page = page; }
    public Tag getTag() { return tag; }
    public void setTag(Tag tag) { this.tag = tag; }
}
```

FILE: PageGroup.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import jakarta.persistence.*;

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

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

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
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
}
```

FILE: PageGroupItemKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

public class PageGroupItemKey implements Serializable {

    private int pageId;
    private int pageGroupId;

    public PageGroupItemKey() { }
    public PageGroupItemKey(int pageId, int pageGroupId) { this.pageId = pageId; this.pageGroupId = pageGroupId; }
    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public int getPageGroupId() { return pageGroupId; }
    public void setPageGroupId(int pageGroupId) { this.pageGroupId = pageGroupId; }

    @Override
    public boolean equals(Object o) {
        if (!(o instanceof PageGroupItemKey k)) return false;
        return pageId == k.pageId && pageGroupId == k.pageGroupId;
    }

    @Override
    public int hashCode() { return 31 * pageId + pageGroupId; }
}
```

FILE: PageGroupItem.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import jakarta.persistence.*;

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
}
```

FILE: PageAccessRule.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import jakarta.persistence.*;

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

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page page;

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
    public Page getPage() { return page; }
    public void setPage(Page page) { this.page = page; }
}
```

FILE: PageVersion.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import jakarta.persistence.*;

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

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page page;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate pageTemplate;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "OpenGraphImageId", insertable = false, updatable = false)
    private ImageAsset openGraphImageAsset;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User creator;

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
    public Page getPage() { return page; }
    public void setPage(Page page) { this.page = page; }
    public PageTemplate getPageTemplate() { return pageTemplate; }
    public void setPageTemplate(PageTemplate pageTemplate) { this.pageTemplate = pageTemplate; }
    public ImageAsset getOpenGraphImageAsset() { return openGraphImageAsset; }
    public void setOpenGraphImageAsset(ImageAsset openGraphImageAsset) { this.openGraphImageAsset = openGraphImageAsset; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
}
```

FILE: PageVersionBlock.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import jakarta.persistence.*;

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

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion pageVersion;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType pageBlockType;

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
    public PageVersion getPageVersion() { return pageVersion; }
    public void setPageVersion(PageVersion pageVersion) { this.pageVersion = pageVersion; }
    public PageBlockType getPageBlockType() { return pageBlockType; }
    public void setPageBlockType(PageBlockType pageBlockType) { this.pageBlockType = pageBlockType; }
}
```

FILE: PagePublishStatusQueryKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

public class PagePublishStatusQueryKey implements Serializable {

    private int pageId;
    private short publishStatusQueryId;

    public PagePublishStatusQueryKey() { }
    public PagePublishStatusQueryKey(int pageId, short publishStatusQueryId) { this.pageId = pageId; this.publishStatusQueryId = publishStatusQueryId; }
    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public short getPublishStatusQueryId() { return publishStatusQueryId; }
    public void setPublishStatusQueryId(short publishStatusQueryId) { this.publishStatusQueryId = publishStatusQueryId; }

    @Override
    public boolean equals(Object o) {
        if (!(o instanceof PagePublishStatusQueryKey k)) return false;
        return pageId == k.pageId && publishStatusQueryId == k.publishStatusQueryId;
    }

    @Override
    public int hashCode() { return 31 * pageId + publishStatusQueryId; }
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

    @Column(name = "PageVersionId")
    private int pageVersionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page page;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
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

FILE: RolePermissionKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

public class RolePermissionKey implements Serializable {

    private int roleId;
    private int permissionId;

    public RolePermissionKey() { }
    public RolePermissionKey(int roleId, int permissionId) { this.roleId = roleId; this.permissionId = permissionId; }
    public int getRoleId() { return roleId; }
    public void setRoleId(int roleId) { this.roleId = roleId; }
    public int getPermissionId() { return permissionId; }
    public void setPermissionId(int permissionId) { this.permissionId = permissionId; }

    @Override
    public boolean equals(Object o) {
        if (!(o instanceof RolePermissionKey k)) return false;
        return roleId == k.roleId && permissionId == k.permissionId;
    }

    @Override
    public int hashCode() { return 31 * roleId + permissionId; }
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

    public int getRoleId() { return roleId; }
    public void setRoleId(int roleId) { this.roleId = roleId; }
    public int getPermissionId() { return permissionId; }
    public void setPermissionId(int permissionId) { this.permissionId = permissionId; }
}
```

FILE: GetUserAsyncQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserAsyncQuery {

    private static final String JPQL = "select u from User u where u.userAreaCode = :userAreaCode and u.isSystemAccount = false and u.deletedDate is null and u.deactivatedDate is null and u.uniqueUsername = :uniqueUsername";

    public static TypedQuery<User> getUserAsync(EntityManager em, String userAreaCode, String uniqueUsername) {
        return em.createQuery(JPQL, User.class)
                .setParameter("userAreaCode", userAreaCode)
                .setParameter("uniqueUsername", uniqueUsername)
                .setMaxResults(1);
    }
}
```

FILE: getUserAsync.jpql | JpqlQuery
```jpql
select u from User u where u.userAreaCode = :userAreaCode and u.isSystemAccount = false and u.deletedDate is null and u.deactivatedDate is null and u.uniqueUsername = :uniqueUsername
```

FILE: GetAllActiveLocalesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllActiveLocalesQuery {

    private static final String JPQL = "select l from Locale l where l.isActive = true order by l.localeName";

    public static TypedQuery<Locale> getAllActiveLocales(EntityManager em) {
        return em.createQuery(JPQL, Locale.class);
    }
}
```

FILE: getAllActiveLocales.jpql | JpqlQuery
```jpql
select l from Locale l where l.isActive = true order by l.localeName
```

FILE: GetAllPageBlockTypeSummariesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageBlockTypeSummariesQuery {

    private static final String JPQL = "select distinct p from PageBlockType p left join fetch p.pageBlockTemplates where p.isArchived = false order by p.name";

    public static TypedQuery<PageBlockType> getAllPageBlockTypeSummaries(EntityManager em) {
        return em.createQuery(JPQL, PageBlockType.class);
    }
}
```

FILE: getAllPageBlockTypeSummaries.jpql | JpqlQuery
```jpql
select distinct p from PageBlockType p left join fetch p.pageBlockTemplates where p.isArchived = false order by p.name
```

FILE: GetAllPageDirectoryRoutesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageDirectoryRoutesQuery {

    private static final String JPQL = "select distinct d from PageDirectory d left join fetch d.accessRules left join fetch d.pageDirectoryLocales";

    public static TypedQuery<PageDirectory> getAllPageDirectoryRoutes(EntityManager em) {
        return em.createQuery(JPQL, PageDirectory.class);
    }
}
```

FILE: getAllPageDirectoryRoutes.jpql | JpqlQuery
```jpql
select distinct d from PageDirectory d left join fetch d.accessRules left join fetch d.pageDirectoryLocales
```

FILE: GetAllPageGroupMicroSummariesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupMicroSummariesQuery {

    private static final String JPQL = "select g.groupName, g.pageGroupId, g.parentGroupId from PageGroup g order by g.groupName";

    public static Query getAllPageGroupMicroSummaries(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: getAllPageGroupMicroSummaries.jpql | JpqlQuery
```jpql
select g.groupName, g.pageGroupId, g.parentGroupId from PageGroup g order by g.groupName
```

FILE: GetAllPageGroupSummariesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupSummariesQuery {

    private static final String JPQL = "select g, c, (select count(i) from PageGroupItem i where i.pageGroupId = g.pageGroupId) from PageGroup g join g.creator c order by g.groupName";

    public static Query getAllPageGroupSummaries(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: getAllPageGroupSummaries.jpql | JpqlQuery
```jpql
select g, c, (select count(i) from PageGroupItem i where i.pageGroupId = g.pageGroupId) from PageGroup g join g.creator c order by g.groupName
```

FILE: GetAllPageTemplateMicroSummariesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageTemplateMicroSummariesQuery {

    private static final String JPQL = "select t from PageTemplate t where t.isArchived = false order by t.fileName";

    public static TypedQuery<PageTemplate> getAllPageTemplateMicroSummaries(EntityManager em) {
        return em.createQuery(JPQL, PageTemplate.class);
    }
}
```

FILE: getAllPageTemplateMicroSummaries.jpql | JpqlQuery
```jpql
select t from PageTemplate t where t.isArchived = false order by t.fileName
```

FILE: GetPageAccessRuleSetDetailsByPageIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageIdQuery {

    private static final String JPQL = "select distinct p from Page p left join fetch p.accessRules where p.pageId = :pageId";

    public static TypedQuery<Page> getPageAccessRuleSetDetailsByPageId(EntityManager em, int pageId) {
        return em.createQuery(JPQL, Page.class)
                .setParameter("pageId", pageId);
    }
}
```

FILE: getPageAccessRuleSetDetailsByPageId.jpql | JpqlQuery
```jpql
select distinct p from Page p left join fetch p.accessRules where p.pageId = :pageId
```

FILE: GetInheritedAccessRulesForPageQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetInheritedAccessRulesForPageQuery {

    private static final String JPQL = "select distinct c from PageDirectoryClosure c join fetch c.ancestorPageDirectory a left join fetch a.accessRules left join fetch a.pageDirectoryPath where c.descendantPageDirectoryId = :pageDirectoryId and exists (select r from PageDirectoryAccessRule r where r.pageDirectoryId = c.ancestorPageDirectoryId) order by c.distance desc";

    public static TypedQuery<PageDirectoryClosure> getInheritedAccessRulesForPage(EntityManager em, int pageDirectoryId) {
        return em.createQuery(JPQL, PageDirectoryClosure.class)
                .setParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: getInheritedAccessRulesForPage.jpql | JpqlQuery
```jpql
select distinct c from PageDirectoryClosure c join fetch c.ancestorPageDirectory a left join fetch a.accessRules left join fetch a.pageDirectoryPath where c.descendantPageDirectoryId = :pageDirectoryId and exists (select r from PageDirectoryAccessRule r where r.pageDirectoryId = c.ancestorPageDirectoryId) order by c.distance desc
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryIdQuery {

    private static final String JPQL = "select distinct d from PageDirectory d left join fetch d.accessRules where d.pageDirectoryId = :pageDirectoryId";

    public static TypedQuery<PageDirectory> getPageDirectoryAccessDetailsByPageDirectoryId(EntityManager em, int pageDirectoryId) {
        return em.createQuery(JPQL, PageDirectory.class)
                .setParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: getPageDirectoryAccessDetailsByPageDirectoryId.jpql | JpqlQuery
```jpql
select distinct d from PageDirectory d left join fetch d.accessRules where d.pageDirectoryId = :pageDirectoryId
```

FILE: GetInheritedAccessRulesForPageDirectoryQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetInheritedAccessRulesForPageDirectoryQuery {

    private static final String JPQL = "select distinct c from PageDirectoryClosure c join fetch c.ancestorPageDirectory a left join fetch a.accessRules left join fetch a.pageDirectoryPath where c.descendantPageDirectoryId = :pageDirectoryId and c.ancestorPageDirectoryId <> c.descendantPageDirectoryId and exists (select r from PageDirectoryAccessRule r where r.pageDirectoryId = c.ancestorPageDirectoryId) order by c.distance desc";

    public static TypedQuery<PageDirectoryClosure> getInheritedAccessRulesForPageDirectory(EntityManager em, int pageDirectoryId) {
        return em.createQuery(JPQL, PageDirectoryClosure.class)
                .setParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: getInheritedAccessRulesForPageDirectory.jpql | JpqlQuery
```jpql
select distinct c from PageDirectoryClosure c join fetch c.ancestorPageDirectory a left join fetch a.accessRules left join fetch a.pageDirectoryPath where c.descendantPageDirectoryId = :pageDirectoryId and c.ancestorPageDirectoryId <> c.descendantPageDirectoryId and exists (select r from PageDirectoryAccessRule r where r.pageDirectoryId = c.ancestorPageDirectoryId) order by c.distance desc
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQuery.java | JavaQuery
```java
package Shop;

import java.util.Collection;
import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageDirectoryEntityMicroSummariesByIdRangeQuery {

    private static final String JPQL = "select d.pageDirectoryId, coalesce(d.name, d.urlPath) from PageDirectory d where d.pageDirectoryId in :pageDirectoryIds";

    public static Query getPageDirectoryEntityMicroSummariesByIdRange(EntityManager em, Collection<Integer> pageDirectoryIds) {
        return em.createQuery(JPQL)
                .setParameter("pageDirectoryIds", pageDirectoryIds);
    }
}
```

FILE: getPageDirectoryEntityMicroSummariesByIdRange.jpql | JpqlQuery
```jpql
select d.pageDirectoryId, coalesce(d.name, d.urlPath) from PageDirectory d where d.pageDirectoryId in :pageDirectoryIds
```

FILE: GetPageDirectoryTreeQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageDirectoryTreeQuery {

    private static final String JPQL = "select d, c, (select count(p) from Page p where p.pageDirectoryId = d.pageDirectoryId) from PageDirectory d join d.creator c";

    public static Query getPageDirectoryTree(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: getPageDirectoryTree.jpql | JpqlQuery
```jpql
select d, c, (select count(p) from Page p where p.pageDirectoryId = d.pageDirectoryId) from PageDirectory d join d.creator c
```

FILE: GetPageDetailsByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDetailsByIdQuery {

    private static final String JPQL = "select v from PageVersion v join fetch v.creator join fetch v.pageTemplate t left join fetch v.openGraphImageAsset og left join fetch og.creator join fetch v.page p join fetch p.creator left join fetch p.pageTags pt left join fetch pt.tag where t.isArchived = false and v.pageId = :pageId order by case when v.workFlowStatusId = :draftWorkFlowStatusId then 1 else 0 end desc, case when v.workFlowStatusId = :publishedWorkFlowStatusId then 1 else 0 end desc, v.createDate desc";

    public static TypedQuery<PageVersion> getPageDetailsById(EntityManager em, int pageId, int draftWorkFlowStatusId, int publishedWorkFlowStatusId) {
        return em.createQuery(JPQL, PageVersion.class)
                .setParameter("pageId", pageId)
                .setParameter("draftWorkFlowStatusId", draftWorkFlowStatusId)
                .setParameter("publishedWorkFlowStatusId", publishedWorkFlowStatusId)
                .setMaxResults(1);
    }
}
```

FILE: getPageDetailsById.jpql | JpqlQuery
```jpql
select v from PageVersion v join fetch v.creator join fetch v.pageTemplate t left join fetch v.openGraphImageAsset og left join fetch og.creator join fetch v.page p join fetch p.creator left join fetch p.pageTags pt left join fetch pt.tag where t.isArchived = false and v.pageId = :pageId order by case when v.workFlowStatusId = :draftWorkFlowStatusId then 1 else 0 end desc, case when v.workFlowStatusId = :publishedWorkFlowStatusId then 1 else 0 end desc, v.createDate desc
```

FILE: GetPageRegionDetailsByPageVersionIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRegionDetailsByPageVersionIdQuery {

    private static final String JPQL = "select r.pageTemplateRegionId, r.name from PageVersion v join v.pageTemplate t join t.pageTemplateRegions r where v.pageVersionId = :pageVersionId and t.isArchived = false and r.isCustomEntityRegion = false order by r.updateDate";

    public static Query getPageRegionDetailsByPageVersionId(EntityManager em, int pageVersionId) {
        return em.createQuery(JPQL)
                .setParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: getPageRegionDetailsByPageVersionId.jpql | JpqlQuery
```jpql
select r.pageTemplateRegionId, r.name from PageVersion v join v.pageTemplate t join t.pageTemplateRegions r where v.pageVersionId = :pageVersionId and t.isArchived = false and r.isCustomEntityRegion = false order by r.updateDate
```

FILE: GetActivePageVersionBlocksByPageVersionIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetActivePageVersionBlocksByPageVersionIdQuery {

    private static final String JPQL = "select b from PageVersionBlock b join b.pageBlockType bt where bt.isArchived = false and b.pageVersionId = :pageVersionId";

    public static TypedQuery<PageVersionBlock> getActivePageVersionBlocksByPageVersionId(EntityManager em, int pageVersionId) {
        return em.createQuery(JPQL, PageVersionBlock.class)
                .setParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: getActivePageVersionBlocksByPageVersionId.jpql | JpqlQuery
```jpql
select b from PageVersionBlock b join b.pageBlockType bt where bt.isArchived = false and b.pageVersionId = :pageVersionId
```

FILE: GetActivePageVersionBlocksByPageVersionIdsQuery.java | JavaQuery
```java
package Shop;

import java.util.Collection;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetActivePageVersionBlocksByPageVersionIdsQuery {

    private static final String JPQL = "select b from PageVersionBlock b join b.pageBlockType bt where bt.isArchived = false and b.pageVersionId in :pageVersionIds";

    public static TypedQuery<PageVersionBlock> getActivePageVersionBlocksByPageVersionIds(EntityManager em, Collection<Integer> pageVersionIds) {
        return em.createQuery(JPQL, PageVersionBlock.class)
                .setParameter("pageVersionIds", pageVersionIds);
    }
}
```

FILE: getActivePageVersionBlocksByPageVersionIds.jpql | JpqlQuery
```jpql
select b from PageVersionBlock b join b.pageBlockType bt where bt.isArchived = false and b.pageVersionId in :pageVersionIds
```

FILE: GetPageRenderDetailsSpecificVersionQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsSpecificVersionQuery {

    private static final String JPQL = "select v from PageVersion v join fetch v.page join fetch v.pageTemplate t left join fetch v.openGraphImageAsset left join fetch t.pageTemplateRegions where t.isArchived = false and v.pageId = :pageId and v.pageVersionId = :pageVersionId";

    public static TypedQuery<PageVersion> getPageRenderDetailsSpecificVersion(EntityManager em, int pageId, int pageVersionId) {
        return em.createQuery(JPQL, PageVersion.class)
                .setParameter("pageId", pageId)
                .setParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: getPageRenderDetailsSpecificVersion.jpql | JpqlQuery
```jpql
select v from PageVersion v join fetch v.page join fetch v.pageTemplate t left join fetch v.openGraphImageAsset left join fetch t.pageTemplateRegions where t.isArchived = false and v.pageId = :pageId and v.pageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByPublishStatusQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByPublishStatusQuery {

    private static final String JPQL = "select v from PagePublishStatusQuery q join q.pageVersion v join fetch v.page join fetch v.pageTemplate t left join fetch v.openGraphImageAsset left join fetch t.pageTemplateRegions where q.pageId = :pageId and q.publishStatusQueryId = :publishStatusQueryId and t.isArchived = false";

    public static TypedQuery<PageVersion> getPageRenderDetailsByPublishStatus(EntityManager em, int pageId, short publishStatusQueryId) {
        return em.createQuery(JPQL, PageVersion.class)
                .setParameter("pageId", pageId)
                .setParameter("publishStatusQueryId", publishStatusQueryId);
    }
}
```

FILE: getPageRenderDetailsByPublishStatus.jpql | JpqlQuery
```jpql
select v from PagePublishStatusQuery q join q.pageVersion v join fetch v.page join fetch v.pageTemplate t left join fetch v.openGraphImageAsset left join fetch t.pageTemplateRegions where q.pageId = :pageId and q.publishStatusQueryId = :publishStatusQueryId and t.isArchived = false
```

FILE: GetPageRenderDetailsRangeByPublishStatusQuery.java | JavaQuery
```java
package Shop;

import java.util.Collection;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsRangeByPublishStatusQuery {

    private static final String JPQL = "select distinct v from PagePublishStatusQuery q join q.pageVersion v join fetch v.page join fetch v.pageTemplate t left join fetch v.openGraphImageAsset left join fetch t.pageTemplateRegions where q.publishStatusQueryId = :publishStatusQueryId and q.pageId in :pageIds and t.isArchived = false";

    public static TypedQuery<PageVersion> getPageRenderDetailsRangeByPublishStatus(EntityManager em, short publishStatusQueryId, Collection<Integer> pageIds) {
        return em.createQuery(JPQL, PageVersion.class)
                .setParameter("publishStatusQueryId", publishStatusQueryId)
                .setParameter("pageIds", pageIds);
    }
}
```

FILE: getPageRenderDetailsRangeByPublishStatus.jpql | JpqlQuery
```jpql
select distinct v from PagePublishStatusQuery q join q.pageVersion v join fetch v.page join fetch v.pageTemplate t left join fetch v.openGraphImageAsset left join fetch t.pageTemplateRegions where q.publishStatusQueryId = :publishStatusQueryId and q.pageId in :pageIds and t.isArchived = false
```

FILE: GetPageRenderSummarySpecificVersionQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderSummarySpecificVersionQuery {

    private static final String JPQL = "select v from PageVersion v left join fetch v.openGraphImageAsset join v.pageTemplate t where t.isArchived = false and v.pageId = :pageId and v.pageVersionId = :pageVersionId";

    public static TypedQuery<PageVersion> getPageRenderSummarySpecificVersion(EntityManager em, int pageId, int pageVersionId) {
        return em.createQuery(JPQL, PageVersion.class)
                .setParameter("pageId", pageId)
                .setParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: getPageRenderSummarySpecificVersion.jpql | JpqlQuery
```jpql
select v from PageVersion v left join fetch v.openGraphImageAsset join v.pageTemplate t where t.isArchived = false and v.pageId = :pageId and v.pageVersionId = :pageVersionId
```

FILE: GetPageRouteLookupPagesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupPagesQuery {

    private static final String JPQL = "select distinct p from Page p left join fetch p.accessRules";

    public static TypedQuery<Page> getPageRouteLookupPages(EntityManager em) {
        return em.createQuery(JPQL, Page.class);
    }
}
```

FILE: getPageRouteLookupPages.jpql | JpqlQuery
```jpql
select distinct p from Page p left join fetch p.accessRules
```

FILE: GetPageRouteLookupVersionsQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupVersionsQuery {

    private static final String JPQL = "select v.pageId, v.pageVersionId, v.title, v.workFlowStatusId, v.createDate, v.excludeFromSitemap, v.pageTemplateId from PageVersion v join v.pageTemplate t where t.isArchived = false";

    public static Query getPageRouteLookupVersions(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: getPageRouteLookupVersions.jpql | JpqlQuery
```jpql
select v.pageId, v.pageVersionId, v.title, v.workFlowStatusId, v.createDate, v.excludeFromSitemap, v.pageTemplateId from PageVersion v join v.pageTemplate t where t.isArchived = false
```

FILE: GetPageRouteLookupTemplatesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupTemplatesQuery {

    private static final String JPQL = "select t.pageTemplateId, (select count(r) from PageTemplateRegion r where r.pageTemplateId = t.pageTemplateId and r.isCustomEntityRegion = false), (select count(r) from PageTemplateRegion r where r.pageTemplateId = t.pageTemplateId and r.isCustomEntityRegion = true) from PageTemplate t where t.isArchived = false";

    public static Query getPageRouteLookupTemplates(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: getPageRouteLookupTemplates.jpql | JpqlQuery
```jpql
select t.pageTemplateId, (select count(r) from PageTemplateRegion r where r.pageTemplateId = t.pageTemplateId and r.isCustomEntityRegion = false), (select count(r) from PageTemplateRegion r where r.pageTemplateId = t.pageTemplateId and r.isCustomEntityRegion = true) from PageTemplate t where t.isArchived = false
```

FILE: GetPageRouteLookupAccessRulesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupAccessRulesQuery {

    private static final String JPQL = "select r from PageAccessRule r order by r.userAreaCode, r.roleId";

    public static TypedQuery<PageAccessRule> getPageRouteLookupAccessRules(EntityManager em) {
        return em.createQuery(JPQL, PageAccessRule.class);
    }
}
```

FILE: getPageRouteLookupAccessRules.jpql | JpqlQuery
```jpql
select r from PageAccessRule r order by r.userAreaCode, r.roleId
```

FILE: GetPageSummariesByIdRangeQuery.java | JavaQuery
```java
package Shop;

import java.util.Collection;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageSummariesByIdRangeQuery {

    private static final String JPQL = "select p from PagePublishStatusQuery q join q.page p join fetch p.creator join q.pageVersion v join v.pageTemplate t where q.publishStatusQueryId = :publishStatusQueryId and t.isArchived = false and q.pageId in :pageIds";

    public static TypedQuery<Page> getPageSummariesByIdRange(EntityManager em, short publishStatusQueryId, Collection<Integer> pageIds) {
        return em.createQuery(JPQL, Page.class)
                .setParameter("publishStatusQueryId", publishStatusQueryId)
                .setParameter("pageIds", pageIds);
    }
}
```

FILE: getPageSummariesByIdRange.jpql | JpqlQuery
```jpql
select p from PagePublishStatusQuery q join q.page p join fetch p.creator join q.pageVersion v join v.pageTemplate t where q.publishStatusQueryId = :publishStatusQueryId and t.isArchived = false and q.pageId in :pageIds
```

FILE: GetPageTemplateDetailsByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageTemplateDetailsByIdQuery {

    private static final String JPQL = "select distinct t from PageTemplate t left join fetch t.pageTemplateRegions where t.pageTemplateId = :pageTemplateId";

    public static TypedQuery<PageTemplate> getPageTemplateDetailsById(EntityManager em, int pageTemplateId) {
        return em.createQuery(JPQL, PageTemplate.class)
                .setParameter("pageTemplateId", pageTemplateId);
    }
}
```

FILE: getPageTemplateDetailsById.jpql | JpqlQuery
```jpql
select distinct t from PageTemplate t left join fetch t.pageTemplateRegions where t.pageTemplateId = :pageTemplateId
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQuery.java | JavaQuery
```java
package Shop;

import java.util.Collection;
import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockEntityMicroSummariesByIdRangeQuery {

    private static final String JPQL = "select b.pageVersionBlockId, v.pageId, v.title, (select count(q) from PagePublishStatusQuery q where q.pageVersionId = v.pageVersionId) from PageVersionBlock b join b.pageBlockType bt join b.pageVersion v where bt.isArchived = false and b.pageVersionBlockId in :pageVersionBlockIds";

    public static Query getPageVersionBlockEntityMicroSummariesByIdRange(EntityManager em, Collection<Integer> pageVersionBlockIds) {
        return em.createQuery(JPQL)
                .setParameter("pageVersionBlockIds", pageVersionBlockIds);
    }
}
```

FILE: getPageVersionBlockEntityMicroSummariesByIdRange.jpql | JpqlQuery
```jpql
select b.pageVersionBlockId, v.pageId, v.title, (select count(q) from PagePublishStatusQuery q where q.pageVersionId = v.pageVersionId) from PageVersionBlock b join b.pageBlockType bt join b.pageVersion v where bt.isArchived = false and b.pageVersionBlockId in :pageVersionBlockIds
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockRenderDetailsByIdQuery {

    private static final String JPQL = "select b, bt.fileName from PageVersionBlock b join b.pageBlockType bt where bt.isArchived = false and b.pageVersionBlockId = :pageVersionBlockId";

    public static Query getPageVersionBlockRenderDetailsById(EntityManager em, int pageVersionBlockId) {
        return em.createQuery(JPQL)
                .setParameter("pageVersionBlockId", pageVersionBlockId);
    }
}
```

FILE: getPageVersionBlockRenderDetailsById.jpql | JpqlQuery
```jpql
select b, bt.fileName from PageVersionBlock b join b.pageBlockType bt where bt.isArchived = false and b.pageVersionBlockId = :pageVersionBlockId
```

FILE: GetOrderedPageVersionBlockIdsQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetOrderedPageVersionBlockIdsQuery {

    private static final String JPQL = "select b.pageVersionBlockId from PageVersionBlock b join b.pageBlockType bt where bt.isArchived = false and b.pageVersionId = :pageVersionId and b.pageTemplateRegionId = :pageTemplateRegionId order by b.ordering";

    public static Query getOrderedPageVersionBlockIds(EntityManager em, int pageVersionId, int pageTemplateRegionId) {
        return em.createQuery(JPQL)
                .setParameter("pageVersionId", pageVersionId)
                .setParameter("pageTemplateRegionId", pageTemplateRegionId);
    }
}
```

FILE: getOrderedPageVersionBlockIds.jpql | JpqlQuery
```jpql
select b.pageVersionBlockId from PageVersionBlock b join b.pageBlockType bt where bt.isArchived = false and b.pageVersionId = :pageVersionId and b.pageTemplateRegionId = :pageTemplateRegionId order by b.ordering
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQuery.java | JavaQuery
```java
package Shop;

import java.util.Collection;
import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionEntityMicroSummariesByIdRangeQuery {

    private static final String JPQL = "select v.pageVersionId, v.pageId, v.title, (select count(q) from PagePublishStatusQuery q where q.pageVersionId = v.pageVersionId) from PageVersion v where v.pageVersionId in :pageVersionIds";

    public static Query getPageVersionEntityMicroSummariesByIdRange(EntityManager em, Collection<Integer> pageVersionIds) {
        return em.createQuery(JPQL)
                .setParameter("pageVersionIds", pageVersionIds);
    }
}
```

FILE: getPageVersionEntityMicroSummariesByIdRange.jpql | JpqlQuery
```jpql
select v.pageVersionId, v.pageId, v.title, (select count(q) from PagePublishStatusQuery q where q.pageVersionId = v.pageVersionId) from PageVersion v where v.pageVersionId in :pageVersionIds
```

FILE: GetPageVersionSummariesByPageIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionSummariesByPageIdQuery {

    private static final String JPQL = "select v from PageVersion v join fetch v.creator join fetch v.pageTemplate t left join fetch v.openGraphImageAsset where t.isArchived = false and v.pageId = :pageId order by case when v.workFlowStatusId = :draftWorkFlowStatusId then 1 else 0 end desc, v.createDate desc";

    public static TypedQuery<PageVersion> getPageVersionSummariesByPageId(EntityManager em, int pageId, int draftWorkFlowStatusId) {
        return em.createQuery(JPQL, PageVersion.class)
                .setParameter("pageId", pageId)
                .setParameter("draftWorkFlowStatusId", draftWorkFlowStatusId);
    }
}
```

FILE: getPageVersionSummariesByPageId.jpql | JpqlQuery
```jpql
select v from PageVersion v join fetch v.creator join fetch v.pageTemplate t left join fetch v.openGraphImageAsset where t.isArchived = false and v.pageId = :pageId order by case when v.workFlowSt