FILE: User.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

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
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;
    @ManyToOne @JoinColumn(name = "RoleId", insertable = false, updatable = false) private Role Role;
    @ManyToOne @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false) private UserArea UserArea;
    @ManyToOne @JoinColumn(name = "EmailDomainId", insertable = false, updatable = false) private EmailDomain EmailDomain;

    public int getUserId() { return UserId; } public void setUserId(int value) { UserId = value; }
    public String getFirstName() { return FirstName; } public void setFirstName(String value) { FirstName = value; }
    public String getLastName() { return LastName; } public void setLastName(String value) { LastName = value; }
    public String getEmail() { return Email; } public void setEmail(String value) { Email = value; }
    public String getUsername() { return Username; } public void setUsername(String value) { Username = value; }
    public String getPassword() { return Password; } public void setPassword(String value) { Password = value; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public LocalDateTime getLastPasswordChangeDate() { return LastPasswordChangeDate; } public void setLastPasswordChangeDate(LocalDateTime value) { LastPasswordChangeDate = value; }
    public LocalDateTime getPreviousSignInDate() { return PreviousSignInDate; } public void setPreviousSignInDate(LocalDateTime value) { PreviousSignInDate = value; }
    public LocalDateTime getLastSignInDate() { return LastSignInDate; } public void setLastSignInDate(LocalDateTime value) { LastSignInDate = value; }
    public boolean getRequirePasswordChange() { return RequirePasswordChange; } public void setRequirePasswordChange(boolean value) { RequirePasswordChange = value; }
    public Integer getCreatorId() { return CreatorId; } public void setCreatorId(Integer value) { CreatorId = value; }
    public int getRoleId() { return RoleId; } public void setRoleId(int value) { RoleId = value; }
    public String getUserAreaCode() { return UserAreaCode; } public void setUserAreaCode(String value) { UserAreaCode = value; }
    public Integer getPasswordHashVersion() { return PasswordHashVersion; } public void setPasswordHashVersion(Integer value) { PasswordHashVersion = value; }
    public Boolean getIsSystemAccount() { return IsSystemAccount; } public void setIsSystemAccount(Boolean value) { IsSystemAccount = value; }
    public Integer getEmailDomainId() { return EmailDomainId; } public void setEmailDomainId(Integer value) { EmailDomainId = value; }
    public String getUniqueEmail() { return UniqueEmail; } public void setUniqueEmail(String value) { UniqueEmail = value; }
    public String getUniqueUsername() { return UniqueUsername; } public void setUniqueUsername(String value) { UniqueUsername = value; }
    public String getSecurityStamp() { return SecurityStamp; } public void setSecurityStamp(String value) { SecurityStamp = value; }
    public LocalDateTime getAccountVerifiedDate() { return AccountVerifiedDate; } public void setAccountVerifiedDate(LocalDateTime value) { AccountVerifiedDate = value; }
    public LocalDateTime getDeletedDate() { return DeletedDate; } public void setDeletedDate(LocalDateTime value) { DeletedDate = value; }
    public LocalDateTime getDeactivatedDate() { return DeactivatedDate; } public void setDeactivatedDate(LocalDateTime value) { DeactivatedDate = value; }
    public String getDisplayName() { return DisplayName; } public void setDisplayName(String value) { DisplayName = value; }
    public User getCreator() { return Creator; } public void setCreator(User value) { Creator = value; }
    public Role getRole() { return Role; } public void setRole(Role value) { Role = value; }
    public UserArea getUserArea() { return UserArea; } public void setUserArea(UserArea value) { UserArea = value; }
    public EmailDomain getEmailDomain() { return EmailDomain; } public void setEmailDomain(EmailDomain value) { EmailDomain = value; }

    public boolean isEnabled() { return DeletedDate == null && DeactivatedDate == null; }
    public boolean canSignIn() { return !Boolean.TRUE.equals(IsSystemAccount) && DeletedDate == null && DeactivatedDate == null; }
}
```

FILE: UserArea.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;

@Entity
@Table(name = "UserArea", schema = "{{schema}}")
public class UserArea {
    @Id private String UserAreaCode;
    private String Name;

    public String getUserAreaCode() { return UserAreaCode; } public void setUserAreaCode(String value) { UserAreaCode = value; }
    public String getName() { return Name; } public void setName(String value) { Name = value; }
}
```

FILE: Role.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;

@Entity
@Table(name = "Role", schema = "{{schema}}")
public class Role {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int RoleId;
    private String Title;
    private String RoleCode;
    private String UserAreaCode;
    @ManyToOne @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false) private UserArea UserArea;

    public int getRoleId() { return RoleId; } public void setRoleId(int value) { RoleId = value; }
    public String getTitle() { return Title; } public void setTitle(String value) { Title = value; }
    public String getRoleCode() { return RoleCode; } public void setRoleCode(String value) { RoleCode = value; }
    public String getUserAreaCode() { return UserAreaCode; } public void setUserAreaCode(String value) { UserAreaCode = value; }
    public UserArea getUserArea() { return UserArea; } public void setUserArea(UserArea value) { UserArea = value; }
}
```

FILE: Permission.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;

@Entity
@Table(name = "Permission", schema = "{{schema}}")
public class Permission {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PermissionId;
    private String EntityDefinitionCode;
    private String PermissionCode;

    public int getPermissionId() { return PermissionId; } public void setPermissionId(int value) { PermissionId = value; }
    public String getEntityDefinitionCode() { return EntityDefinitionCode; } public void setEntityDefinitionCode(String value) { EntityDefinitionCode = value; }
    public String getPermissionCode() { return PermissionCode; } public void setPermissionCode(String value) { PermissionCode = value; }

    public String getUniqueCode() {
        String code = java.util.Objects.toString(EntityDefinitionCode, "") + PermissionCode;
        return code.toUpperCase(java.util.Locale.ROOT);
    }

    public String getRequiredUniqueCode() {
        String code = getUniqueCode();
        if (code == null || code.isEmpty()) {
            throw new IllegalStateException("Unique code for permission with id " + PermissionId + " is expected to have a value");
        }
        return code;
    }
}
```

FILE: RolePermission.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.io.Serializable;

@Entity
@Table(name = "RolePermission", schema = "{{schema}}")
@IdClass(RolePermission.Key.class)
public class RolePermission {
    @Id private int RoleId;
    @Id private int PermissionId;
    @ManyToOne @JoinColumn(name = "RoleId", insertable = false, updatable = false) private Role Role;
    @ManyToOne @JoinColumn(name = "PermissionId", insertable = false, updatable = false) private Permission Permission;

    public static class Key implements Serializable {
        public int RoleId;
        public int PermissionId;
        @Override public boolean equals(Object o) { return o instanceof Key k && k.RoleId == RoleId && k.PermissionId == PermissionId; }
        @Override public int hashCode() { return 31 * RoleId + PermissionId; }
    }

    public int getRoleId() { return RoleId; } public void setRoleId(int value) { RoleId = value; }
    public int getPermissionId() { return PermissionId; } public void setPermissionId(int value) { PermissionId = value; }
    public Role getRole() { return Role; } public void setRole(Role value) { Role = value; }
    public Permission getPermission() { return Permission; } public void setPermission(Permission value) { Permission = value; }
}
```

FILE: EmailDomain.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "EmailDomain", schema = "{{schema}}")
public class EmailDomain {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int EmailDomainId;
    private String Name;
    private byte[] NameHash;
    private LocalDateTime CreateDate;

    public int getEmailDomainId() { return EmailDomainId; } public void setEmailDomainId(int value) { EmailDomainId = value; }
    public String getName() { return Name; } public void setName(String value) { Name = value; }
    public byte[] getNameHash() { return NameHash; } public void setNameHash(byte[] value) { NameHash = value; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime value) { CreateDate = value; }
}
```

FILE: Locale.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;

@Entity
@Table(name = "Locale", schema = "{{schema}}")
public class Locale {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int LocaleId;
    private Integer ParentLocaleId;
    private String IETFLanguageTag;
    private String LocaleName;
    private boolean IsActive;
    @ManyToOne @JoinColumn(name = "ParentLocaleId", insertable = false, updatable = false) private Locale ParentLocale;

    public int getLocaleId() { return LocaleId; } public void setLocaleId(int value) { LocaleId = value; }
    public Integer getParentLocaleId() { return ParentLocaleId; } public void setParentLocaleId(Integer value) { ParentLocaleId = value; }
    public String getIETFLanguageTag() { return IETFLanguageTag; } public void setIETFLanguageTag(String value) { IETFLanguageTag = value; }
    public String getLocaleName() { return LocaleName; } public void setLocaleName(String value) { LocaleName = value; }
    public boolean getIsActive() { return IsActive; } public void setIsActive(boolean value) { IsActive = value; }
    public Locale getParentLocale() { return ParentLocale; } public void setParentLocale(Locale value) { ParentLocale = value; }
}
```

FILE: Tag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "Tag", schema = "{{schema}}")
public class Tag {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int TagId;
    private String TagText;
    private LocalDateTime CreateDate;

    public int getTagId() { return TagId; } public void setTagId(int value) { TagId = value; }
    public String getTagText() { return TagText; } public void setTagText(String value) { TagText = value; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime value) { CreateDate = value; }
}
```

FILE: ImageAsset.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "ImageAsset", schema = "{{schema}}")
public class ImageAsset {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int ImageAssetId;
    private String FileName;
    private String FileNameOnDisk;
    private String FileExtension;
    private String VerificationToken;
    private int WidthInPixels;
    private int HeightInPixels;
    @Column(name = "ImageCropAnchorLocationId") private Integer DefaultAnchorLocation;
    private String Title;
    private long FileSizeInBytes;
    private LocalDateTime FileUpdateDate;
    private LocalDateTime CreateDate;
    private int CreatorId;
    private LocalDateTime UpdateDate;
    private int UpdaterId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;
    @ManyToOne @JoinColumn(name = "UpdaterId", insertable = false, updatable = false) private User Updater;

    public int getImageAssetId() { return ImageAssetId; } public void setImageAssetId(int value) { ImageAssetId = value; }
    public String getFileName() { return FileName; } public void setFileName(String value) { FileName = value; }
    public String getFileNameOnDisk() { return FileNameOnDisk; } public void setFileNameOnDisk(String value) { FileNameOnDisk = value; }
    public String getFileExtension() { return FileExtension; } public void setFileExtension(String value) { FileExtension = value; }
    public String getVerificationToken() { return VerificationToken; } public void setVerificationToken(String value) { VerificationToken = value; }
    public int getWidthInPixels() { return WidthInPixels; } public void setWidthInPixels(int value) { WidthInPixels = value; }
    public int getHeightInPixels() { return HeightInPixels; } public void setHeightInPixels(int value) { HeightInPixels = value; }
    public Integer getDefaultAnchorLocation() { return DefaultAnchorLocation; } public void setDefaultAnchorLocation(Integer value) { DefaultAnchorLocation = value; }
    public String getTitle() { return Title; } public void setTitle(String value) { Title = value; }
    public long getFileSizeInBytes() { return FileSizeInBytes; } public void setFileSizeInBytes(long value) { FileSizeInBytes = value; }
    public LocalDateTime getFileUpdateDate() { return FileUpdateDate; } public void setFileUpdateDate(LocalDateTime value) { FileUpdateDate = value; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int value) { CreatorId = value; }
    public User getCreator() { return Creator; } public void setCreator(User value) { Creator = value; }
    public LocalDateTime getUpdateDate() { return UpdateDate; } public void setUpdateDate(LocalDateTime value) { UpdateDate = value; }
    public int getUpdaterId() { return UpdaterId; } public void setUpdaterId(int value) { UpdaterId = value; }
    public User getUpdater() { return Updater; } public void setUpdater(User value) { Updater = value; }
}
```

FILE: ImageAssetTag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.io.Serializable;
import java.time.LocalDateTime;

@Entity
@Table(name = "ImageAssetTag", schema = "{{schema}}")
@IdClass(ImageAssetTag.Key.class)
public class ImageAssetTag {
    @Id private int ImageAssetId;
    @Id private int TagId;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false) private ImageAsset ImageAsset;
    @ManyToOne @JoinColumn(name = "TagId", insertable = false, updatable = false) private Tag Tag;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;

    public static class Key implements Serializable {
        public int ImageAssetId;
        public int TagId;
        @Override public boolean equals(Object o) { return o instanceof Key k && k.ImageAssetId == ImageAssetId && k.TagId == TagId; }
        @Override public int hashCode() { return 31 * ImageAssetId + TagId; }
    }

    public int getImageAssetId() { return ImageAssetId; } public void setImageAssetId(int value) { ImageAssetId = value; }
    public int getTagId() { return TagId; } public void setTagId(int value) { TagId = value; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int value) { CreatorId = value; }
    public ImageAsset getImageAsset() { return ImageAsset; } public void setImageAsset(ImageAsset value) { ImageAsset = value; }
    public Tag getTag() { return Tag; } public void setTag(Tag value) { Tag = value; }
    public User getCreator() { return Creator; } public void setCreator(User value) { Creator = value; }
}
```

FILE: ImageAssetGroup.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "ImageAssetGroup", schema = "{{schema}}")
public class ImageAssetGroup {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int ImageAssetGroupId;
    private String GroupName;
    private Integer ParentImageAssetGroupId;
    @ManyToOne @JoinColumn(name = "ParentImageAssetGroupId", insertable = false, updatable = false) private ImageAssetGroup ParentImageAssetGroup;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;

    public int getImageAssetGroupId() { return ImageAssetGroupId; } public void setImageAssetGroupId(int value) { ImageAssetGroupId = value; }
    public String getGroupName() { return GroupName; } public void setGroupName(String value) { GroupName = value; }
    public Integer getParentImageAssetGroupId() { return ParentImageAssetGroupId; } public void setParentImageAssetGroupId(Integer value) { ParentImageAssetGroupId = value; }
    public ImageAssetGroup getParentImageAssetGroup() { return ParentImageAssetGroup; } public void setParentImageAssetGroup(ImageAssetGroup value) { ParentImageAssetGroup = value; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int value) { CreatorId = value; }
    public User getCreator() { return Creator; } public void setCreator(User value) { Creator = value; }
}
```

FILE: ImageAssetGroupItem.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.io.Serializable;
import java.time.LocalDateTime;

@Entity
@Table(name = "ImageAssetGroupItem", schema = "{{schema}}")
@IdClass(ImageAssetGroupItem.Key.class)
public class ImageAssetGroupItem {
    @Id private int ImageAssetId;
    @Id private int ImageAssetGroupId;
    private int CreatorId;
    private LocalDateTime CreateDate;
    private int Ordering;
    @ManyToOne @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false) private ImageAsset ImageAsset;
    @ManyToOne @JoinColumn(name = "ImageAssetGroupId", insertable = false, updatable = false) private ImageAssetGroup ImageAssetGroup;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;

    public static class Key implements Serializable {
        public int ImageAssetId;
        public int ImageAssetGroupId;
        @Override public boolean equals(Object o) { return o instanceof Key k && k.ImageAssetId == ImageAssetId && k.ImageAssetGroupId == ImageAssetGroupId; }
        @Override public int hashCode() { return 31 * ImageAssetId + ImageAssetGroupId; }
    }

    public int getImageAssetId() { return ImageAssetId; } public void setImageAssetId(int value) { ImageAssetId = value; }
    public int getImageAssetGroupId() { return ImageAssetGroupId; } public void setImageAssetGroupId(int value) { ImageAssetGroupId = value; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int value) { CreatorId = value; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public int getOrdering() { return Ordering; } public void setOrdering(int value) { Ordering = value; }
    public ImageAsset getImageAsset() { return ImageAsset; } public void setImageAsset(ImageAsset value) { ImageAsset = value; }
    public ImageAssetGroup getImageAssetGroup() { return ImageAssetGroup; } public void setImageAssetGroup(ImageAssetGroup value) { ImageAssetGroup = value; }
    public User getCreator() { return Creator; } public void setCreator(User value) { Creator = value; }
}
```

FILE: Page.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Page", schema = "{{schema}}")
public class Page {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PageId;
    private int PageDirectoryId;
    private Integer LocaleId;
    private String UrlPath;
    private int PageTypeId;
    private String CustomEntityDefinitionCode;
    private String PublishStatusCode;
    private LocalDateTime PublishDate;
    private LocalDateTime LastPublishDate;
    private int AccessRuleViolationActionId;
    private String UserAreaCodeForSignInRedirect;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false) private PageDirectory PageDirectory;
    @ManyToOne @JoinColumn(name = "LocaleId", insertable = false, updatable = false) private Locale Locale;
    @ManyToOne @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false) private UserArea UserAreaForSignInRedirect;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;
    @OneToMany(mappedBy = "Page") private List<PageTag> PageTags = new ArrayList<>();
    @OneToMany(mappedBy = "Page") private List<PageAccessRule> AccessRules = new ArrayList<>();

    public int getPageId() { return PageId; } public void setPageId(int value) { PageId = value; }
    public int getPageDirectoryId() { return PageDirectoryId; } public void setPageDirectoryId(int value) { PageDirectoryId = value; }
    public PageDirectory getPageDirectory() { return PageDirectory; } public void setPageDirectory(PageDirectory value) { PageDirectory = value; }
    public Integer getLocaleId() { return LocaleId; } public void setLocaleId(Integer value) { LocaleId = value; }
    public Locale getLocale() { return Locale; } public void setLocale(Locale value) { Locale = value; }
    public String getUrlPath() { return UrlPath; } public void setUrlPath(String value) { UrlPath = value; }
    public int getPageTypeId() { return PageTypeId; } public void setPageTypeId(int value) { PageTypeId = value; }
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; } public void setCustomEntityDefinitionCode(String value) { CustomEntityDefinitionCode = value; }
    public String getPublishStatusCode() { return PublishStatusCode; } public void setPublishStatusCode(String value) { PublishStatusCode = value; }
    public LocalDateTime getPublishDate() { return PublishDate; } public void setPublishDate(LocalDateTime value) { PublishDate = value; }
    public LocalDateTime getLastPublishDate() { return LastPublishDate; } public void setLastPublishDate(LocalDateTime value) { LastPublishDate = value; }
    public int getAccessRuleViolationActionId() { return AccessRuleViolationActionId; } public void setAccessRuleViolationActionId(int value) { AccessRuleViolationActionId = value; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; } public void setUserAreaCodeForSignInRedirect(String value) { UserAreaCodeForSignInRedirect = value; }
    public UserArea getUserAreaForSignInRedirect() { return UserAreaForSignInRedirect; } public void setUserAreaForSignInRedirect(UserArea value) { UserAreaForSignInRedirect = value; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int value) { CreatorId = value; }
    public User getCreator() { return Creator; } public void setCreator(User value) { Creator = value; }
    public List<PageTag> getPageTags() { return PageTags; } public void setPageTags(List<PageTag> value) { PageTags = value; }
    public List<PageAccessRule> getAccessRules() { return AccessRules; } public void setAccessRules(List<PageAccessRule> value) { AccessRules = value; }
}
```

FILE: PageAccessRule.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageAccessRule", schema = "{{schema}}")
public class PageAccessRule {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PageAccessRuleId;
    private int PageId;
    private String UserAreaCode;
    private Integer RoleId;
    private int CreatorId;
    private LocalDateTime CreateDate;
    @ManyToOne @JoinColumn(name = "PageId", insertable = false, updatable = false) private Page Page;
    @ManyToOne @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false) private UserArea UserArea;
    @ManyToOne @JoinColumn(name = "RoleId", insertable = false, updatable = false) private Role Role;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;

    public int getPageAccessRuleId() { return PageAccessRuleId; } public void setPageAccessRuleId(int value) { PageAccessRuleId = value; }
    public int getPageId() { return PageId; } public void setPageId(int value) { PageId = value; }
    public Page getPage() { return Page; } public void setPage(Page value) { Page = value; }
    public String getUserAreaCode() { return UserAreaCode; } public void setUserAreaCode(String value) { UserAreaCode = value; }
    public UserArea getUserArea() { return UserArea; } public void setUserArea(UserArea value) { UserArea = value; }
    public Integer getRoleId() { return RoleId; } public void setRoleId(Integer value) { RoleId = value; }
    public Role getRole() { return Role; } public void setRole(Role value) { Role = value; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int value) { CreatorId = value; }
    public User getCreator() { return Creator; } public void setCreator(User value) { Creator = value; }
}
```

FILE: PageBlockType.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageBlockType", schema = "{{schema}}")
public class PageBlockType {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PageBlockTypeId;
    private String Name;
    private String Description;
    private String FileName;
    private boolean IsArchived;
    private LocalDateTime CreateDate;
    private LocalDateTime UpdateDate;
    @OneToMany(mappedBy = "PageBlockType") private List<PageBlockTypeTemplate> PageBlockTemplates = new ArrayList<>();

    public int getPageBlockTypeId() { return PageBlockTypeId; } public void setPageBlockTypeId(int value) { PageBlockTypeId = value; }
    public String getName() { return Name; } public void setName(String value) { Name = value; }
    public String getDescription() { return Description; } public void setDescription(String value) { Description = value; }
    public String getFileName() { return FileName; } public void setFileName(String value) { FileName = value; }
    public boolean getIsArchived() { return IsArchived; } public void setIsArchived(boolean value) { IsArchived = value; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public LocalDateTime getUpdateDate() { return UpdateDate; } public void setUpdateDate(LocalDateTime value) { UpdateDate = value; }
    public List<PageBlockTypeTemplate> getPageBlockTemplates() { return PageBlockTemplates; } public void setPageBlockTemplates(List<PageBlockTypeTemplate> value) { PageBlockTemplates = value; }
}
```

FILE: PageBlockTypeTemplate.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageBlockTypeTemplate", schema = "{{schema}}")
public class PageBlockTypeTemplate {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PageBlockTypeTemplateId;
    private int PageBlockTypeId;
    private String Name;
    private String FileName;
    private LocalDateTime CreateDate;
    private String Description;
    @ManyToOne @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false) private PageBlockType PageBlockType;

    public int getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; } public void setPageBlockTypeTemplateId(int value) { PageBlockTypeTemplateId = value; }
    public int getPageBlockTypeId() { return PageBlockTypeId; } public void setPageBlockTypeId(int value) { PageBlockTypeId = value; }
    public PageBlockType getPageBlockType() { return PageBlockType; } public void setPageBlockType(PageBlockType value) { PageBlockType = value; }
    public String getName() { return Name; } public void setName(String value) { Name = value; }
    public String getFileName() { return FileName; } public void setFileName(String value) { FileName = value; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public String getDescription() { return Description; } public void setDescription(String value) { Description = value; }
}
```

FILE: PageDirectory.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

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
    @ManyToOne @JoinColumn(name = "ParentPageDirectoryId", insertable = false, updatable = false) private PageDirectory ParentPageDirectory;
    @ManyToOne @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false) private UserArea UserAreaForSignInRedirect;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;
    @OneToMany(mappedBy = "PageDirectory") private List<PageDirectoryAccessRule> AccessRules = new ArrayList<>();
    @OneToMany(mappedBy = "PageDirectory") private List<PageDirectoryLocale> PageDirectoryLocales = new ArrayList<>();
    @OneToMany(mappedBy = "PageDirectory") private List<Page> Pages = new ArrayList<>();
    @OneToOne(mappedBy = "PageDirectory") private PageDirectoryPath PageDirectoryPath;

    public int getPageDirectoryId() { return PageDirectoryId; } public void setPageDirectoryId(int value) { PageDirectoryId = value; }
    public Integer getParentPageDirectoryId() { return ParentPageDirectoryId; } public void setParentPageDirectoryId(Integer value) { ParentPageDirectoryId = value; }
    public PageDirectory getParentPageDirectory() { return ParentPageDirectory; } public void setParentPageDirectory(PageDirectory value) { ParentPageDirectory = value; }
    public String getName() { return Name; } public void setName(String value) { Name = value; }
    public String getUrlPath() { return UrlPath; } public void setUrlPath(String value) { UrlPath = value; }
    public int getAccessRuleViolationActionId() { return AccessRuleViolationActionId; } public void setAccessRuleViolationActionId(int value) { AccessRuleViolationActionId = value; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; } public void setUserAreaCodeForSignInRedirect(String value) { UserAreaCodeForSignInRedirect = value; }
    public UserArea getUserAreaForSignInRedirect() { return UserAreaForSignInRedirect; } public void setUserAreaForSignInRedirect(UserArea value) { UserAreaForSignInRedirect = value; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int value) { CreatorId = value; }
    public User getCreator() { return Creator; } public void setCreator(User value) { Creator = value; }
    public List<PageDirectoryAccessRule> getAccessRules() { return AccessRules; } public void setAccessRules(List<PageDirectoryAccessRule> value) { AccessRules = value; }
    public List<PageDirectoryLocale> getPageDirectoryLocales() { return PageDirectoryLocales; } public void setPageDirectoryLocales(List<PageDirectoryLocale> value) { PageDirectoryLocales = value; }
    public List<Page> getPages() { return Pages; } public void setPages(List<Page> value) { Pages = value; }
    public PageDirectoryPath getPageDirectoryPath() { return PageDirectoryPath; } public void setPageDirectoryPath(PageDirectoryPath value) { PageDirectoryPath = value; }
}
```

FILE: PageDirectoryAccessRule.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageDirectoryAccessRule", schema = "{{schema}}")
public class PageDirectoryAccessRule {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PageDirectoryAccessRuleId;
    private int PageDirectoryId;
    private String UserAreaCode;
    private Integer RoleId;
    private int CreatorId;
    private LocalDateTime CreateDate;
    @ManyToOne @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false) private PageDirectory PageDirectory;
    @ManyToOne @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false) private UserArea UserArea;
    @ManyToOne @JoinColumn(name = "RoleId", insertable = false, updatable = false) private Role Role;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;

    public int getPageDirectoryAccessRuleId() { return PageDirectoryAccessRuleId; } public void setPageDirectoryAccessRuleId(int value) { PageDirectoryAccessRuleId = value; }
    public int getPageDirectoryId() { return PageDirectoryId; } public void setPageDirectoryId(int value) { PageDirectoryId = value; }
    public PageDirectory getPageDirectory() { return PageDirectory; } public void setPageDirectory(PageDirectory value) { PageDirectory = value; }
    public String getUserAreaCode() { return UserAreaCode; } public void setUserAreaCode(String value) { UserAreaCode = value; }
    public UserArea getUserArea() { return UserArea; } public void setUserArea(UserArea value) { UserArea = value; }
    public Integer getRoleId() { return RoleId; } public void setRoleId(Integer value) { RoleId = value; }
    public Role getRole() { return Role; } public void setRole(Role value) { Role = value; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int value) { CreatorId = value; }
    public User getCreator() { return Creator; } public void setCreator(User value) { Creator = value; }
}
```

FILE: PageDirectoryClosure.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.io.Serializable;

@Entity
@Table(name = "PageDirectoryClosure", schema = "{{schema}}")
@IdClass(PageDirectoryClosure.Key.class)
public class PageDirectoryClosure {
    @Id private int AncestorPageDirectoryId;
    @Id private int DescendantPageDirectoryId;
    private int Distance;
    @ManyToOne @JoinColumn(name = "AncestorPageDirectoryId", insertable = false, updatable = false) private PageDirectory AncestorPageDirectory;
    @ManyToOne @JoinColumn(name = "DescendantPageDirectoryId", insertable = false, updatable = false) private PageDirectory DescendantPageDirectory;

    public static class Key implements Serializable {
        public int AncestorPageDirectoryId;
        public int DescendantPageDirectoryId;
        @Override public boolean equals(Object o) { return o instanceof Key k && k.AncestorPageDirectoryId == AncestorPageDirectoryId && k.DescendantPageDirectoryId == DescendantPageDirectoryId; }
        @Override public int hashCode() { return 31 * AncestorPageDirectoryId + DescendantPageDirectoryId; }
    }

    public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; } public void setAncestorPageDirectoryId(int value) { AncestorPageDirectoryId = value; }
    public PageDirectory getAncestorPageDirectory() { return AncestorPageDirectory; } public void setAncestorPageDirectory(PageDirectory value) { AncestorPageDirectory = value; }
    public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; } public void setDescendantPageDirectoryId(int value) { DescendantPageDirectoryId = value; }
    public PageDirectory getDescendantPageDirectory() { return DescendantPageDirectory; } public void setDescendantPageDirectory(PageDirectory value) { DescendantPageDirectory = value; }
    public int getDistance() { return Distance; } public void setDistance(int value) { Distance = value; }
}
```

FILE: PageDirectoryLocale.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageDirectoryLocale", schema = "{{schema}}")
public class PageDirectoryLocale {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PageDirectoryLocaleId;
    private int PageDirectoryId;
    private int LocaleId;
    private String UrlPath;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false) private PageDirectory PageDirectory;
    @ManyToOne @JoinColumn(name = "LocaleId", insertable = false, updatable = false) private Locale Locale;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;

    public int getPageDirectoryLocaleId() { return PageDirectoryLocaleId; } public void setPageDirectoryLocaleId(int value) { PageDirectoryLocaleId = value; }
    public int getPageDirectoryId() { return PageDirectoryId; } public void setPageDirectoryId(int value) { PageDirectoryId = value; }
    public PageDirectory getPageDirectory() { return PageDirectory; } public void setPageDirectory(PageDirectory value) { PageDirectory = value; }
    public int getLocaleId() { return LocaleId; } public void setLocaleId(int value) { LocaleId = value; }
    public Locale getLocale() { return Locale; } public void setLocale(Locale value) { Locale = value; }
    public String getUrlPath() { return UrlPath; } public void setUrlPath(String value) { UrlPath = value; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int value) { CreatorId = value; }
    public User getCreator() { return Creator; } public void setCreator(User value) { Creator = value; }
}
```

FILE: PageDirectoryPath.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;

@Entity
@Table(name = "PageDirectoryPath", schema = "{{schema}}")
public class PageDirectoryPath {
    @Id private int PageDirectoryId;
    private String FullUrlPath;
    private int Depth;
    @OneToOne @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false) private PageDirectory PageDirectory;

    public int getPageDirectoryId() { return PageDirectoryId; } public void setPageDirectoryId(int value) { PageDirectoryId = value; }
    public PageDirectory getPageDirectory() { return PageDirectory; } public void setPageDirectory(PageDirectory value) { PageDirectory = value; }
    public String getFullUrlPath() { return FullUrlPath; } public void setFullUrlPath(String value) { FullUrlPath = value; }
    public int getDepth() { return Depth; } public void setDepth(int value) { Depth = value; }
}
```

FILE: PageGroup.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageGroup", schema = "{{schema}}")
public class PageGroup {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PageGroupId;
    private String GroupName;
    @Column(name = "ParentPageGroupId") private Integer ParentGroupId;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne @JoinColumn(name = "ParentPageGroupId", insertable = false, updatable = false) private PageGroup ParentPageGroup;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;
    @OneToMany(mappedBy = "PageGroup") private List<PageGroupItem> PageGroupItems = new ArrayList<>();

    public int getPageGroupId() { return PageGroupId; } public void setPageGroupId(int value) { PageGroupId = value; }
    public String getGroupName() { return GroupName; } public void setGroupName(String value) { GroupName = value; }
    public Integer getParentGroupId() { return ParentGroupId; } public void setParentGroupId(Integer value) { ParentGroupId = value; }
    public PageGroup getParentPageGroup() { return ParentPageGroup; } public void setParentPageGroup(PageGroup value) { ParentPageGroup = value; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int value) { CreatorId = value; }
    public User getCreator() { return Creator; } public void setCreator(User value) { Creator = value; }
    public List<PageGroupItem> getPageGroupItems() { return PageGroupItems; } public void setPageGroupItems(List<PageGroupItem> value) { PageGroupItems = value; }
}
```

FILE: PageGroupItem.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.io.Serializable;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageGroupItem", schema = "{{schema}}")
@IdClass(PageGroupItem.Key.class)
public class PageGroupItem {
    @Id private int PageId;
    @Id private int PageGroupId;
    private int Ordering;
    private int CreatorId;
    private LocalDateTime CreateDate;
    @ManyToOne @JoinColumn(name = "PageId", insertable = false, updatable = false) private Page Page;
    @ManyToOne @JoinColumn(name = "PageGroupId", insertable = false, updatable = false) private PageGroup PageGroup;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;

    public static class Key implements Serializable {
        public int PageId;
        public int PageGroupId;
        @Override public boolean equals(Object o) { return o instanceof Key k && k.PageId == PageId && k.PageGroupId == PageGroupId; }
        @Override public int hashCode() { return 31 * PageId + PageGroupId; }
    }

    public int getPageId() { return PageId; } public void setPageId(int value) { PageId = value; }
    public int getPageGroupId() { return PageGroupId; } public void setPageGroupId(int value) { PageGroupId = value; }
    public int getOrdering() { return Ordering; } public void setOrdering(int value) { Ordering = value; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int value) { CreatorId = value; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public Page getPage() { return Page; } public void setPage(Page value) { Page = value; }
    public PageGroup getPageGroup() { return PageGroup; } public void setPageGroup(PageGroup value) { PageGroup = value; }
    public User getCreator() { return Creator; } public void setCreator(User value) { Creator = value; }
}
```

FILE: PageTag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.io.Serializable;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageTag", schema = "{{schema}}")
@IdClass(PageTag.Key.class)
public class PageTag {
    @Id private int PageId;
    @Id private int TagId;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne @JoinColumn(name = "PageId", insertable = false, updatable = false) private Page Page;
    @ManyToOne @JoinColumn(name = "TagId", insertable = false, updatable = false) private Tag Tag;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;

    public static class Key implements Serializable {
        public int PageId;
        public int TagId;
        @Override public boolean equals(Object o) { return o instanceof Key k && k.PageId == PageId && k.TagId == TagId; }
        @Override public int hashCode() { return 31 * PageId + TagId; }
    }

    public int getPageId() { return PageId; } public void setPageId(int value) { PageId = value; }
    public int getTagId() { return TagId; } public void setTagId(int value) { TagId = value; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int value) { CreatorId = value; }
    public Page getPage() { return Page; } public void setPage(Page value) { Page = value; }
    public Tag getTag() { return Tag; } public void setTag(Tag value) { Tag = value; }
    public User getCreator() { return Creator; } public void setCreator(User value) { Creator = value; }
}
```

FILE: PageTemplate.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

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
    @OneToMany(mappedBy = "PageTemplate") private List<PageTemplateRegion> PageTemplateRegions = new ArrayList<>();

    public int getPageTemplateId() { return PageTemplateId; } public void setPageTemplateId(int value) { PageTemplateId = value; }
    public String getFileName() { return FileName; } public void setFileName(String value) { FileName = value; }
    public String getDescription() { return Description; } public void setDescription(String value) { Description = value; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public String getFullPath() { return FullPath; } public void setFullPath(String value) { FullPath = value; }
    public String getName() { return Name; } public void setName(String value) { Name = value; }
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; } public void setCustomEntityDefinitionCode(String value) { CustomEntityDefinitionCode = value; }
    public String getCustomEntityModelType() { return CustomEntityModelType; } public void setCustomEntityModelType(String value) { CustomEntityModelType = value; }
    public int getPageTypeId() { return PageTypeId; } public void setPageTypeId(int value) { PageTypeId = value; }
    public boolean getIsArchived() { return IsArchived; } public void setIsArchived(boolean value) { IsArchived = value; }
    public LocalDateTime getUpdateDate() { return UpdateDate; } public void setUpdateDate(LocalDateTime value) { UpdateDate = value; }
    public List<PageTemplateRegion> getPageTemplateRegions() { return PageTemplateRegions; } public void setPageTemplateRegions(List<PageTemplateRegion> value) { PageTemplateRegions = value; }

    public boolean isCustomEntityTemplate() {
        return CustomEntityDefinitionCode != null && !CustomEntityDefinitionCode.isBlank();
    }
}
```

FILE: PageTemplateRegion.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageTemplateRegion", schema = "{{schema}}")
public class PageTemplateRegion {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PageTemplateRegionId;
    private int PageTemplateId;
    private String Name;
    private boolean IsCustomEntityRegion;
    private LocalDateTime CreateDate;
    private LocalDateTime UpdateDate;
    @ManyToOne @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false) private PageTemplate PageTemplate;

    public int getPageTemplateRegionId() { return PageTemplateRegionId; } public void setPageTemplateRegionId(int value) { PageTemplateRegionId = value; }
    public int getPageTemplateId() { return PageTemplateId; } public void setPageTemplateId(int value) { PageTemplateId = value; }
    public PageTemplate getPageTemplate() { return PageTemplate; } public void setPageTemplate(PageTemplate value) { PageTemplate = value; }
    public String getName() { return Name; } public void setName(String value) { Name = value; }
    public boolean getIsCustomEntityRegion() { return IsCustomEntityRegion; } public void setIsCustomEntityRegion(boolean value) { IsCustomEntityRegion = value; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public LocalDateTime getUpdateDate() { return UpdateDate; } public void setUpdateDate(LocalDateTime value) { UpdateDate = value; }
}
```

FILE: PageVersion.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageVersion", schema = "{{schema}}")
public class PageVersion {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) private int PageVersionId;
    private int PageId;
    private int PageTemplateId;
    private String Title;
    private String MetaDescription;
    private int WorkFlowStatusId;
    private LocalDateTime CreateDate;
    private int CreatorId;
    private boolean ExcludeFromSitemap;
    private String OpenGraphTitle;
    private String OpenGraphDescription;
    private Integer OpenGraphImageId;
    private int DisplayVersion;
    @ManyToOne @JoinColumn(name = "PageId", insertable = false, updatable = false) private Page Page;
    @ManyToOne @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false) private PageTemplate PageTemplate;
    @ManyToOne @JoinColumn(name = "OpenGraphImageId", insertable = false, updatable = false) private ImageAsset OpenGraphImageAsset;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;
    @OneToMany(mappedBy = "PageVersion") private List<PagePublishStatusQuery> PagePublishStatusQueries = new ArrayList<>();

    public int getPageVersionId() { return PageVersionId; } public void setPageVersionId(int value) { PageVersionId = value; }
    public int getPageId() { return PageId; } public void setPageId(int value) { PageId = value; }
    public Page getPage() { return Page; } public void setPage(Page value) { Page = value; }
    public int getPageTemplateId() { return PageTemplateId; } public void setPageTemplateId(int value) { PageTemplateId = value; }
    public PageTemplate getPageTemplate() { return PageTemplate; } public void setPageTemplate(PageTemplate value) { PageTemplate = value; }
    public int getDisplayVersion() { return DisplayVersion; } public void setDisplayVersion(int value) { DisplayVersion = value; }
    public String getTitle() { return Title; } public void setTitle(String value) { Title = value; }
    public String getMetaDescription() { return MetaDescription; } public void setMetaDescription(String value) { MetaDescription = value; }
    public int getWorkFlowStatusId() { return WorkFlowStatusId; } public void setWorkFlowStatusId(int value) { WorkFlowStatusId = value; }
    public boolean getExcludeFromSitemap() { return ExcludeFromSitemap; } public void setExcludeFromSitemap(boolean value) { ExcludeFromSitemap = value; }
    public String getOpenGraphTitle() { return OpenGraphTitle; } public void setOpenGraphTitle(String value) { OpenGraphTitle = value; }
    public String getOpenGraphDescription() { return OpenGraphDescription; } public void setOpenGraphDescription(String value) { OpenGraphDescription = value; }
    public Integer getOpenGraphImageId() { return OpenGraphImageId; } public void setOpenGraphImageId(Integer value) { OpenGraphImageId = value; }
    public ImageAsset getOpenGraphImageAsset() { return OpenGraphImageAsset; } public void setOpenGraphImageAsset(ImageAsset value) { OpenGraphImageAsset = value; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int value) { CreatorId = value; }
    public User getCreator() { return Creator; } public void setCreator(User value) { Creator = value; }
    public List<PagePublishStatusQuery> getPagePublishStatusQueries() { return PagePublishStatusQueries; } public void setPagePublishStatusQueries(List<PagePublishStatusQuery> value) { PagePublishStatusQueries = value; }
}
```

FILE: PageVersionBlock.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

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
    @ManyToOne @JoinColumn(name = "PageVersionId", insertable = false, updatable = false) private PageVersion PageVersion;
    @ManyToOne @JoinColumn(name = "PageTemplateRegionId", insertable = false, updatable = false) private PageTemplateRegion PageTemplateRegion;
    @ManyToOne @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false) private PageBlockType PageBlockType;
    @ManyToOne @JoinColumn(name = "PageBlockTypeTemplateId", insertable = false, updatable = false) private PageBlockTypeTemplate PageBlockTypeTemplate;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;

    public int getPageVersionBlockId() { return PageVersionBlockId; } public void setPageVersionBlockId(int value) { PageVersionBlockId = value; }
    public int getPageVersionId() { return PageVersionId; } public void setPageVersionId(int value) { PageVersionId = value; }
    public PageVersion getPageVersion() { return PageVersion; } public void setPageVersion(PageVersion value) { PageVersion = value; }
    public int getPageTemplateRegionId() { return PageTemplateRegionId; } public void setPageTemplateRegionId(int value) { PageTemplateRegionId = value; }
    public PageTemplateRegion getPageTemplateRegion() { return PageTemplateRegion; } public void setPageTemplateRegion(PageTemplateRegion value) { PageTemplateRegion = value; }
    public int getPageBlockTypeId() { return PageBlockTypeId; } public void setPageBlockTypeId(int value) { PageBlockTypeId = value; }
    public PageBlockType getPageBlockType() { return PageBlockType; } public void setPageBlockType(PageBlockType value) { PageBlockType = value; }
    public String getSerializedData() { return SerializedData; } public void setSerializedData(String value) { SerializedData = value; }
    public int getOrdering() { return Ordering; } public void setOrdering(int value) { Ordering = value; }
    public Integer getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; } public void setPageBlockTypeTemplateId(Integer value) { PageBlockTypeTemplateId = value; }
    public PageBlockTypeTemplate getPageBlockTypeTemplate() { return PageBlockTypeTemplate; } public void setPageBlockTypeTemplate(PageBlockTypeTemplate value) { PageBlockTypeTemplate = value; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime value) { CreateDate = value; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int value) { CreatorId = value; }
    public User getCreator() { return Creator; } public void setCreator(User value) { Creator = value; }
    public LocalDateTime getUpdateDate() { return UpdateDate; } public void setUpdateDate(LocalDateTime value) { UpdateDate = value; }
}
```

FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.io.Serializable;

@Entity
@Table(name = "PagePublishStatusQuery", schema = "{{schema}}")
@IdClass(PagePublishStatusQuery.Key.class)
public class PagePublishStatusQuery {
    @Id private int PageId;
    @Id private short PublishStatusQueryId;
    private int PageVersionId;
    @ManyToOne @JoinColumn(name = "PageId", insertable = false, updatable = false) private Page Page;
    @ManyToOne @JoinColumn(name = "PageVersionId", insertable = false, updatable = false) private PageVersion PageVersion;

    public static class Key implements Serializable {
        public int PageId;
        public short PublishStatusQueryId;
        @Override public boolean equals(Object o) { return o instanceof Key k && k.PageId == PageId && k.PublishStatusQueryId == PublishStatusQueryId; }
        @Override public int hashCode() { return 31 * PageId + PublishStatusQueryId; }
    }

    public int getPageId() { return PageId; } public void setPageId(int value) { PageId = value; }
    public short getPublishStatusQueryId() { return PublishStatusQueryId; } public void setPublishStatusQueryId(short value) { PublishStatusQueryId = value; }
    public int getPageVersionId() { return PageVersionId; } public void setPageVersionId(int value) { PageVersionId = value; }
    public Page getPage() { return Page; } public void setPage(Page value) { Page = value; }
    public PageVersion getPageVersion() { return PageVersion; } public void setPageVersion(PageVersion value) { PageVersion = value; }
}
```

FILE: AuthenticateUserCredentialsQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AuthenticateUserCredentialsQueryHandler {
    public static TypedQuery<User> authenticateUserCredentials(EntityManager em, String userAreaCode, String uniqueUsername) {
        String jpql = "SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UniqueUsername = :uniqueUsername";
        return em.createQuery(jpql, User.class)
                .setParameter("userAreaCode", userAreaCode)
                .setParameter("uniqueUsername", uniqueUsername);
    }
}
```

FILE: authenticateUserCredentials.jpql | JpqlQuery
```text
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UniqueUsername = :uniqueUsername
```

FILE: GetAllActiveLocalesQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllActiveLocalesQueryHandler {
    public static TypedQuery<Locale> getAllActiveLocales(EntityManager em) {
        String jpql = "SELECT l FROM Locale l WHERE l.IsActive = true ORDER BY l.LocaleName";
        return em.createQuery(jpql, Locale.class);
    }
}
```

FILE: getAllActiveLocales.jpql | JpqlQuery
```text
SELECT l FROM Locale l WHERE l.IsActive = true ORDER BY l.LocaleName
```

FILE: GetAllPageBlockTypeSummariesQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageBlockTypeSummariesQueryHandler {
    public static TypedQuery<PageBlockType> getAllPageBlockTypeSummaries(EntityManager em) {
        String jpql = "SELECT DISTINCT t FROM PageBlockType t LEFT JOIN FETCH t.PageBlockTemplates WHERE t.IsArchived = false ORDER BY t.Name";
        return em.createQuery(jpql, PageBlockType.class);
    }
}
```

FILE: getAllPageBlockTypeSummaries.jpql | JpqlQuery
```text
SELECT DISTINCT t FROM PageBlockType t LEFT JOIN FETCH t.PageBlockTemplates WHERE t.IsArchived = false ORDER BY t.Name
```

FILE: GetAllPageDirectoryRoutesQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageDirectoryRoutesQueryHandler {
    public static TypedQuery<PageDirectory> getAllPageDirectoryRoutes(EntityManager em) {
        String jpql = "SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules LEFT JOIN FETCH d.PageDirectoryLocales";
        return em.createQuery(jpql, PageDirectory.class);
    }
}
```

FILE: getAllPageDirectoryRoutes.jpql | JpqlQuery
```text
SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules LEFT JOIN FETCH d.PageDirectoryLocales
```

FILE: GetAllPageGroupMicroSummariesQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupMicroSummariesQueryHandler {
    public static Query getAllPageGroupMicroSummaries(EntityManager em) {
        String jpql = "SELECT g.GroupName, g.PageGroupId, g.ParentGroupId FROM PageGroup g ORDER BY g.GroupName";
        return em.createQuery(jpql);
    }
}
```

FILE: getAllPageGroupMicroSummaries.jpql | JpqlQuery
```text
SELECT g.GroupName, g.PageGroupId, g.ParentGroupId FROM PageGroup g ORDER BY g.GroupName
```

FILE: GetAllPageGroupSummariesQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupSummariesQueryHandler {
    public static Query getAllPageGroupSummaries(EntityManager em) {
        String jpql = "SELECT g, c, COUNT(i) FROM PageGroup g JOIN g.Creator c LEFT JOIN g.PageGroupItems i GROUP BY g, c ORDER BY g.GroupName";
        return em.createQuery(jpql);
    }
}
```

FILE: getAllPageGroupSummaries.jpql | JpqlQuery
```text
SELECT g, c, COUNT(i) FROM PageGroup g JOIN g.Creator c LEFT JOIN g.PageGroupItems i GROUP BY g, c ORDER BY g.GroupName
```

FILE: GetAllPageTemplateMicroSummariesQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageTemplateMicroSummariesQueryHandler {
    public static TypedQuery<PageTemplate> getAllPageTemplateMicroSummaries(EntityManager em) {
        String jpql = "SELECT t FROM PageTemplate t WHERE t.IsArchived = false ORDER BY t.FileName";
        return em.createQuery(jpql, PageTemplate.class);
    }
}
```

FILE: getAllPageTemplateMicroSummaries.jpql | JpqlQuery
```text
SELECT t FROM PageTemplate t WHERE t.IsArchived = false ORDER BY t.FileName
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageIdQueryHandler {
    public static TypedQuery<Page> getPageAccessRuleSetDetailsByPageId(EntityManager em, int pageId) {
        String jpql = "SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :pageId";
        return em.createQuery(jpql, Page.class)
                .setParameter("pageId", pageId);
    }
}
```

FILE: getPageAccessRuleSetDetailsByPageId.jpql | JpqlQuery
```text
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :pageId
```

FILE: PageAccessRuleSetInheritedRulesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PageAccessRuleSetInheritedRulesQuery {
    public static TypedQuery<PageDirectoryClosure> getPageAccessRuleSetInheritedRules(EntityManager em, int pageDirectoryId) {
        String jpql = "SELECT c FROM PageDirectoryClosure c JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules LEFT JOIN FETCH a.PageDirectoryPath WHERE c.DescendantPageDirectoryId = :pageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC";
        return em.createQuery(jpql, PageDirectoryClosure.class)
                .setParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: getPageAccessRuleSetInheritedRules.jpql | JpqlQuery
```text
SELECT c FROM PageDirectoryClosure c JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules LEFT JOIN FETCH a.PageDirectoryPath WHERE c.DescendantPageDirectoryId = :pageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC
```

FILE: GetPageDetailsByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDetailsByIdQueryHandler {
    public static TypedQuery<PageVersion> getPageDetailsById(EntityManager em, int pageId) {
        String jpql = "SELECT v FROM PageVersion v JOIN FETCH v.Creator JOIN FETCH v.PageTemplate t JOIN FETCH v.Page p JOIN FETCH p.Creator LEFT JOIN FETCH p.PageTags pt LEFT JOIN FETCH pt.Tag LEFT JOIN FETCH v.OpenGraphImageAsset oi LEFT JOIN FETCH oi.Creator WHERE t.IsArchived = false AND v.PageId = :pageId ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 0 ELSE 1 END, CASE WHEN v.WorkFlowStatusId = 2 THEN 0 ELSE 1 END, v.CreateDate DESC";
        return em.createQuery(jpql, PageVersion.class)
                .setParameter("pageId", pageId);
    }
}
```

FILE: getPageDetailsById.jpql | JpqlQuery
```text
SELECT v FROM PageVersion v JOIN FETCH v.Creator JOIN FETCH v.PageTemplate t JOIN FETCH v.Page p JOIN FETCH p.Creator LEFT JOIN FETCH p.PageTags pt LEFT JOIN FETCH pt.Tag LEFT JOIN FETCH v.OpenGraphImageAsset oi LEFT JOIN FETCH oi.Creator WHERE t.IsArchived = false AND v.PageId = :pageId ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 0 ELSE 1 END, CASE WHEN v.WorkFlowStatusId = 2 THEN 0 ELSE 1 END, v.CreateDate DESC
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler {
    public static TypedQuery<PageDirectory> getPageDirectoryAccessDetailsByPageDirectoryId(EntityManager em, int pageDirectoryId) {
        String jpql = "SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules WHERE d.PageDirectoryId = :pageDirectoryId";
        return em.createQuery(jpql, PageDirectory.class)
                .setParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: getPageDirectoryAccessDetailsByPageDirectoryId.jpql | JpqlQuery
```text
SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules WHERE d.PageDirectoryId = :pageDirectoryId
```

FILE: PageDirectoryAccessRuleSetInheritedRulesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PageDirectoryAccessRuleSetInheritedRulesQuery {
    public static TypedQuery<PageDirectoryClosure> getPageDirectoryAccessRuleSetInheritedRules(EntityManager em, int pageDirectoryId) {
        String jpql = "SELECT c FROM PageDirectoryClosure c JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules LEFT JOIN FETCH a.PageDirectoryPath WHERE c.DescendantPageDirectoryId = :pageDirectoryId AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC";
        return em.createQuery(jpql, PageDirectoryClosure.class)
                .setParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: getPageDirectoryAccessRuleSetInheritedRules.jpql | JpqlQuery
```text
SELECT c FROM PageDirectoryClosure c JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules LEFT JOIN FETCH a.PageDirectoryPath WHERE c.DescendantPageDirectoryId = :pageDirectoryId AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.List;

public class GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler {
    public static Query getPageDirectoryEntityMicroSummariesByIdRange(EntityManager em, List<Integer> pageDirectoryIds) {
        String jpql = "SELECT d.PageDirectoryId, COALESCE(d.Name, d.UrlPath) FROM PageDirectory d WHERE d.PageDirectoryId IN :pageDirectoryIds";
        return em.createQuery(jpql)
                .setParameter("pageDirectoryIds", pageDirectoryIds);
    }
}
```

FILE: getPageDirectoryEntityMicroSummariesByIdRange.jpql | JpqlQuery
```text
SELECT d.PageDirectoryId, COALESCE(d.Name, d.UrlPath) FROM PageDirectory d WHERE d.PageDirectoryId IN :pageDirectoryIds
```

FILE: GetPageDirectoryTreeQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageDirectoryTreeQueryHandler {
    public static Query getPageDirectoryTree(EntityManager em) {
        String jpql = "SELECT d, c, COUNT(p) FROM PageDirectory d JOIN d.Creator c LEFT JOIN d.Pages p GROUP BY d, c";
        return em.createQuery(jpql);
    }
}
```

FILE: getPageDirectoryTree.jpql | JpqlQuery
```text
SELECT d, c, COUNT(p) FROM PageDirectory d JOIN d.Creator c LEFT JOIN d.Pages p GROUP BY d, c
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRegionDetailsByPageVersionIdQueryHandler {
    public static TypedQuery<PageVersionBlock> getPageVersionBlocks(EntityManager em, int pageVersionId) {
        String jpql = "SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId = :pageVersionId";
        return em.createQuery(jpql, PageVersionBlock.class)
                .setParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: getPageVersionBlocks.jpql | JpqlQuery
```text
SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByIdQueryHandler {
    public static TypedQuery<PageVersion> getPageRenderDetailsById(EntityManager em, int pageId, int pageVersionId) {
        String jpql = "SELECT v FROM PageVersion v JOIN FETCH v.Page JOIN FETCH v.PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions LEFT JOIN FETCH v.OpenGraphImageAsset WHERE t.IsArchived = false AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId";
        return em.createQuery(jpql, PageVersion.class)
                .setParameter("pageId", pageId)
                .setParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: getPageRenderDetailsById.jpql | JpqlQuery
```text
SELECT v FROM PageVersion v JOIN FETCH v.Page JOIN FETCH v.PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions LEFT JOIN FETCH v.OpenGraphImageAsset WHERE t.IsArchived = false AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdBlocksQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByIdBlocksQuery {
    public static TypedQuery<PageVersionBlock> getPageRenderDetailsByIdBlocks(EntityManager em, int pageVersionId) {
        String jpql = "SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId = :pageVersionId";
        return em.createQuery(jpql, PageVersionBlock.class)
                .setParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: getPageRenderDetailsByIdBlocks.jpql | JpqlQuery
```text
SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

public class GetPageRenderDetailsByIdRangeQueryHandler {
    public static TypedQuery<PageVersionBlock> getPageRenderDetailsByIdRangeBlocks(EntityManager em, List<Integer> pageVersionIds) {
        String jpql = "SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId IN :pageVersionIds";
        return em.createQuery(jpql, PageVersionBlock.class)
                .setParameter("pageVersionIds", pageVersionIds);
    }
}
```

FILE: getPageRenderDetailsByIdRangeBlocks.jpql | JpqlQuery
```text
SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId IN :pageVersionIds
```

FILE: GetPageRenderSummaryByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderSummaryByIdQueryHandler {
    public static TypedQuery<PageVersion> getPageRenderSummarySpecificVersion(EntityManager em, int pageId, int pageVersionId) {
        String jpql = "SELECT v FROM PageVersion v LEFT JOIN FETCH v.OpenGraphImageAsset JOIN v.PageTemplate t WHERE t.IsArchived = false AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId";
        return em.createQuery(jpql, PageVersion.class)
                .setParameter("pageId", pageId)
                .setParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: getPageRenderSummarySpecificVersion.jpql | JpqlQuery
```text
SELECT v FROM PageVersion v LEFT JOIN FETCH v.OpenGraphImageAsset JOIN v.PageTemplate t WHERE t.IsArchived = false AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId
```

FILE: GetPageRouteLookupQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupQueryHandler {
    public static TypedQuery<Page> getPageRouteLookupPages(EntityManager em) {
        String jpql = "SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules";
        return em.createQuery(jpql, Page.class);
    }
}
```

FILE: getPageRouteLookupPages.jpql | JpqlQuery
```text
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules
```

FILE: PageRouteLookupVersionsQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class PageRouteLookupVersionsQuery {
    public static Query getPageRouteLookupVersions(EntityManager em) {
        String jpql = "SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId FROM PageVersion v JOIN v.PageTemplate t WHERE t.IsArchived = false ORDER BY v.PageId, CASE WHEN v.WorkFlowStatusId = 1 THEN 0 ELSE 1 END, CASE WHEN v.WorkFlowStatusId = 2 THEN 0 ELSE 1 END, v.CreateDate DESC";
        return em.createQuery(jpql);
    }
}
```

FILE: getPageRouteLookupVersions.jpql | JpqlQuery
```text
SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId FROM PageVersion v JOIN v.PageTemplate t WHERE t.IsArchived = false ORDER BY v.PageId, CASE WHEN v.WorkFlowStatusId = 1 THEN 0 ELSE 1 END, CASE WHEN v.WorkFlowStatusId = 2 THEN 0 ELSE 1 END, v.CreateDate DESC
```

FILE: PageRouteLookupTemplatesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class PageRouteLookupTemplatesQuery {
    public static Query getPageRouteLookupTemplates(EntityManager em) {
        String jpql = "SELECT t.PageTemplateId, r.IsCustomEntityRegion, COUNT(r) FROM PageTemplate t LEFT JOIN t.PageTemplateRegions r WHERE t.IsArchived = false GROUP BY t.PageTemplateId, r.IsCustomEntityRegion";
        return em.createQuery(jpql);
    }
}
```

FILE: getPageRouteLookupTemplates.jpql | JpqlQuery
```text
SELECT t.PageTemplateId, r.IsCustomEntityRegion, COUNT(r) FROM PageTemplate t LEFT JOIN t.PageTemplateRegions r WHERE t.IsArchived = false GROUP BY t.PageTemplateId, r.IsCustomEntityRegion
```

FILE: PageRouteLookupAccessRulesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PageRouteLookupAccessRulesQuery {
    public static TypedQuery<PageAccessRule> getPageRouteLookupAccessRules(EntityManager em) {
        String jpql = "SELECT r FROM PageAccessRule r ORDER BY r.UserAreaCode, r.RoleId";
        return em.createQuery(jpql, PageAccessRule.class);
    }
}
```

FILE: getPageRouteLookupAccessRules.jpql | JpqlQuery
```text
SELECT r FROM PageAccessRule r ORDER BY r.UserAreaCode, r.RoleId
```

FILE: GetPageSummariesByIdRangeQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

public class GetPageSummariesByIdRangeQueryHandler {
    public static TypedQuery<Page> getPageSummariesByIdRange(EntityManager em, short publishStatusQueryId, List<Integer> pageIds) {
        String jpql = "SELECT p FROM PagePublishStatusQuery q JOIN q.Page p JOIN FETCH p.Creator WHERE q.PublishStatusQueryId = :publishStatusQueryId AND q.PageVersion.PageTemplate.IsArchived = false AND q.PageId IN :pageIds";
        return em.createQuery(jpql, Page.class)
                .setParameter("publishStatusQueryId", publishStatusQueryId)
                .setParameter("pageIds", pageIds);
    }
}
```

FILE: getPageSummariesByIdRange.jpql | JpqlQuery
```text
SELECT p FROM PagePublishStatusQuery q JOIN q.Page p JOIN FETCH p.Creator WHERE q.PublishStatusQueryId = :publishStatusQueryId AND q.PageVersion.PageTemplate.IsArchived = false AND q.PageId IN :pageIds
```

FILE: GetPageTemplateDetailsByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageTemplateDetailsByIdQueryHandler {
    public static TypedQuery<PageTemplate> getPageTemplateDetailsById(EntityManager em, int pageTemplateId) {
        String jpql = "SELECT DISTINCT t FROM PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions WHERE t.PageTemplateId = :pageTemplateId";
        return em.createQuery(jpql, PageTemplate.class)
                .setParameter("pageTemplateId", pageTemplateId);
    }
}
```

FILE: getPageTemplateDetailsById.jpql | JpqlQuery
```text
SELECT DISTINCT t FROM PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions WHERE t.PageTemplateId = :pageTemplateId
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.List;

public class GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler {
    public static Query getPageVersionBlockEntityMicroSummariesByIdRange(EntityManager em, List<Integer> pageVersionBlockIds) {
        String jpql = "SELECT b.PageVersionBlockId, v.PageId, v.Title, COUNT(q) FROM PageVersionBlock b JOIN b.PageVersion v LEFT JOIN v.PagePublishStatusQueries q WHERE b.PageBlockType.IsArchived = false AND b.PageVersionBlockId IN :pageVersionBlockIds GROUP BY b.PageVersionBlockId, v.PageId, v.Title";
        return em.createQuery(jpql)
                .setParameter("pageVersionBlockIds", pageVersionBlockIds);
    }
}
```

FILE: getPageVersionBlockEntityMicroSummariesByIdRange.jpql | JpqlQuery
```text
SELECT b.PageVersionBlockId, v.PageId, v.Title, COUNT(q) FROM PageVersionBlock b JOIN b.PageVersion v LEFT JOIN v.PagePublishStatusQueries q WHERE b.PageBlockType.IsArchived = false AND b.PageVersionBlockId IN :pageVersionBlockIds GROUP BY b.PageVersionBlockId, v.PageId, v.Title
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockRenderDetailsByIdQueryHandler {
    public static Query getPageVersionBlockRenderDetailsById(EntityManager em, int pageVersionBlockId) {
        String jpql = "SELECT b, t.FileName FROM PageVersionBlock b JOIN b.PageBlockType t WHERE t.IsArchived = false AND b.PageVersionBlockId = :pageVersionBlockId";
        return em.createQuery(jpql)
                .setParameter("pageVersionBlockId", pageVersionBlockId);
    }
}
```

FILE: getPageVersionBlockRenderDetailsById.jpql | JpqlQuery
```text
SELECT b, t.FileName FROM PageVersionBlock b JOIN b.PageBlockType t WHERE t.IsArchived = false AND b.PageVersionBlockId = :pageVersionBlockId
```

FILE: PageVersionBlockOrderedIdsQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PageVersionBlockOrderedIdsQuery {
    public static TypedQuery<Integer> getPageVersionBlockOrderedIds(EntityManager em, int pageVersionId, int pageTemplateRegionId) {
        String jpql = "SELECT b.PageVersionBlockId FROM PageVersionBlock b JOIN b.PageBlockType t WHERE t.IsArchived = false AND b.PageVersionId = :pageVersionId AND b.PageTemplateRegionId = :pageTemplateRegionId ORDER BY b.Ordering";
        return em.createQuery(jpql, Integer.class)
                .setParameter("pageVersionId", pageVersionId)
                .setParameter("pageTemplateRegionId", pageTemplateRegionId);
    }
}
```

FILE: getPageVersionBlockOrderedIds.jpql | JpqlQuery
```text
SELECT b.PageVersionBlockId FROM PageVersionBlock b JOIN b.PageBlockType t WHERE t.IsArchived = false AND b.PageVersionId = :pageVersionId AND b.PageTemplateRegionId = :pageTemplateRegionId ORDER BY b.Ordering
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.List;

public class GetPageVersionEntityMicroSummariesByIdRangeQueryHandler {
    public static Query getPageVersionEntityMicroSummariesByIdRange(EntityManager em, List<Integer> pageVersionIds) {
        String jpql = "SELECT v.PageVersionId, v.PageId, v.Title, COUNT(q) FROM PageVersion v LEFT JOIN v.PagePublishStatusQueries q WHERE v.PageVersionId IN :pageVersionIds GROUP BY v.PageVersionId, v.PageId, v.Title";
        return em.createQuery(jpql)
                .setParameter("pageVersionIds", pageVersionIds);
    }
}
```

FILE: getPageVersionEntityMicroSummariesByIdRange.jpql | JpqlQuery
```text
SELECT v.PageVersionId, v.PageId, v.Title, COUNT(q) FROM PageVersion v LEFT JOIN v.PagePublishStatusQueries q WHERE v.PageVersionId IN :pageVersionIds GROUP BY v.PageVersionId, v.PageId, v.Title
```

FILE: GetPageVersionSummariesByPageIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionSummariesByPageIdQueryHandler {
    public static TypedQuery<PageVersion> getPageVersionSummariesByPageId(EntityManager em, int pageId) {
        String jpql = "SELECT v FROM PageVersion v JOIN FETCH v.Creator JOIN FETCH v.PageTemplate t LEFT JOIN FETCH v.OpenGraphImageAsset WHERE t.IsArchived = false AND v.PageId = :pageId ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 0 ELSE 1 END, v.CreateDate DESC";
        return em.createQuery(jpql, PageVersion.class)
                .setParameter("pageId", pageId);
    }
}
```

FILE: getPageVersionSummariesByPageId.jpql | JpqlQuery
```text
SELECT v FROM PageVersion v JOIN FETCH v.Creator JOIN FETCH v.PageTemplate t LEFT JOIN FETCH v.OpenGraphImageAsset WHERE t.IsArchived = false AND v.PageId = :pageId ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 0 ELSE 1 END, v.CreateDate DESC
```

FILE: GetRoleDetailsByRoleCodeQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetRoleDetailsByRoleCodeQueryHandler {
    public static Query getRoleCodes(EntityManager em) {
        String jpql = "SELECT r.RoleCode, r.RoleId FROM Role r WHERE r.RoleCode IS NOT NULL";
        return em.createQuery(jpql);
    }
}
```

FILE: getRoleCodes.jpql | JpqlQuery
```text
SELECT r.RoleCode, r.RoleId FROM Role r WHERE r.RoleCode IS NOT NULL
```

FILE: GetUpdateCurrentUserCommandByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdateCurrentUserCommandByIdQueryHandler {
    public static Query getUpdateCurrentUserCommandById(EntityManager em, int userId) {
        String jpql = "SELECT u.Email, u.FirstName, u.LastName FROM User u WHERE u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UserId = :userId";
        return em.createQuery(jpql)
                .setParameter("userId", userId);
    }
}
```

FILE: getUpdateCurrentUserCommandById.jpql | JpqlQuery
```text
SELECT u.Email, u.FirstName, u.LastName FROM User u WHERE u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UserId = :userId
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageAccessRuleSetCommandByIdQueryHandler {
    public static TypedQuery<Page> getUpdatePageAccessRuleSetCommandById(EntityManager em, int id) {
        String jpql = "SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :id";
        return em.createQuery(jpql, Page.class)
                .setParameter("id", id);
    }
}
```

FILE: getUpdatePageAccessRuleSetCommandById.jpql | JpqlQuery
```text
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :id
```

FILE: GetUpdatePageCommandByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageCommandByIdQueryHandler {
    public static TypedQuery<Page> getUpdatePageCommandById(EntityManager em, int id) {
        String jpql = "SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.PageTags pt LEFT JOIN FETCH pt.Tag WHERE p.PageId = :id";
        return em.createQuery(jpql, Page.class)
                .setParameter("id", id);
    }
}
```

FILE: getUpdatePageCommandById.jpql | JpqlQuery
```text
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.PageTags pt LEFT JOIN FETCH pt.Tag WHERE p.PageId = :id
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler {
    public static TypedQuery<PageDirectory> getUpdatePageDirectoryAccessRuleSetCommandById(EntityManager em, int id) {
        String jpql = "SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules WHERE d.PageDirectoryId = :id";
        return em.createQuery(jpql, PageDirectory.class)
                .setParameter("id", id);
    }
}
```

FILE: getUpdatePageDirectoryAccessRuleSetCommandById.jpql | JpqlQuery
```text
SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules WHERE d.PageDirectoryId = :id
```

FILE: GetUpdatePageDirectoryCommandByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryCommandByIdQueryHandler {
    public static TypedQuery<PageDirectory> getUpdatePageDirectoryCommandById(EntityManager em, int id) {
        String jpql = "SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :id";
        return em.createQuery(jpql, PageDirectory.class)
                .setParameter("id", id);
    }
}
```

FILE: getUpdatePageDirectoryCommandById.jpql | JpqlQuery
```text
SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :id
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageDraftVersionCommandByIdQueryHandler {
    public static Query getUpdatePageDraftVersionCommandById(EntityManager em, int id) {
        String jpql = "SELECT v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, v.PageId, v.ExcludeFromSitemap, v.Title FROM PageVersion v JOIN v.PageTemplate t WHERE t.IsArchived = false AND v.PageId = :id AND v.WorkFlowStatusId = 1";
        return em.createQuery(jpql)
                .setParameter("id", id);
    }
}
```

FILE: getUpdatePageDraftVersionCommandById.jpql | JpqlQuery
```text
SELECT v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, v.PageId, v.ExcludeFromSitemap, v.Title FROM PageVersion v JOIN v.PageTemplate t WHERE t.IsArchived = false AND v.PageId = :id AND v.WorkFlowStatusId = 1
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageVersionBlockCommandByIdQueryHandler {
    public static Query getUpdatePageVersionBlockCommandById(EntityManager em, int id) {
        String jpql = "SELECT b, t.FileName FROM PageVersionBlock b JOIN b.PageBlockType t WHERE b.PageVersionBlockId = :id";
        return em.createQuery(jpql)
                .setParameter("id", id);
    }
}
```

FILE: getUpdatePageVersionBlockCommandById.jpql | JpqlQuery
```text
SELECT b, t.FileName FROM PageVersionBlock b JOIN b.PageBlockType t WHERE b.PageVersionBlockId = :id
```

FILE: GetUpdateUserCommandByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdateUserCommandByIdQueryHandler {
    public static TypedQuery<User> getUpdateUserCommandById(EntityManager em, int id) {
        String jpql = "SELECT u FROM User u WHERE u.DeletedDate IS NULL AND u.IsSystemAccount = false AND u.UserId = :id";
        return em.createQuery(jpql, User.class)
                .setParameter("id", id);
    }
}
```

FILE: getUpdateUserCommandById.jpql | JpqlQuery
```text
SELECT u FROM User u WHERE u.DeletedDate IS NULL AND u.IsSystemAccount = false AND u.UserId = :id
```

FILE: GetUserDetailsByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserDetailsByIdQueryHandler {
    public static TypedQuery<User> getUserDetailsById(EntityManager em, int userId) {
        String jpql = "SELECT u FROM User u LEFT JOIN FETCH u.Creator LEFT JOIN FETCH u.Role WHERE u.UserId = :userId";
        return em.createQuery(jpql, User.class)
                .setParameter("userId", userId);
    }
}
```

FILE: getUserDetailsById.jpql | JpqlQuery
```text
SELECT u FROM User u LEFT JOIN FETCH u.Creator LEFT JOIN FETCH u.Role WHERE u.UserId = :userId
```

FILE: GetUserMicroSummaryByEmailQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByEmailQueryHandler {
    public static TypedQuery<User> getUserMicroSummaryByEmail(EntityManager em, String userAreaCode, String email) {
        String jpql = "SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.Email = :email";
        return em.createQuery(jpql, User.class)
                .setParameter("userAreaCode", userAreaCode)
                .setParameter("email", email);
    }
}
```

FILE: getUserMicroSummaryByEmail.jpql | JpqlQuery
```text
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.Email = :email
```

FILE: GetUserMicroSummaryByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByIdQueryHandler {
    public static TypedQuery<User> getUserMicroSummaryById(EntityManager em, int userId) {
        String jpql = "SELECT u FROM User u WHERE u.UserId = :userId";
        return em.createQuery(jpql, User.class)
                .setParameter("userId", userId);
    }
}
```

FILE: getUserMicroSummaryById.jpql | JpqlQuery
```text
SELECT u FROM User u WHERE u.UserId = :userId
```

FILE: GetUserMicroSummaryByUsernameQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByUsernameQueryHandler {
    public static TypedQuery<User> getUserMicroSummaryByUsername(EntityManager em, String userAreaCode, String uniqueUsername) {
        String jpql = "SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.UniqueUsername = :uniqueUsername";
        return em.createQuery(jpql, User.class)
                .setParameter("userAreaCode", userAreaCode)
                .setParameter("uniqueUsername", uniqueUsername);
    }
}
```

FILE: getUserMicroSummaryByUsername.jpql | JpqlQuery
```text
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.UniqueUsername = :uniqueUsername
```

FILE: GetUserSummaryByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserSummaryByIdQueryHandler {
    public static TypedQuery<User> getUserSummaryById(EntityManager em, int userId) {
        String jpql = "SELECT u FROM User u LEFT JOIN FETCH u.Role LEFT JOIN FETCH u.Creator WHERE u.UserId = :userId";
        return em.createQuery(jpql, User.class)
                .setParameter("userId", userId);
    }
}
```

FILE: getUserSummaryById.jpql | JpqlQuery
```text
SELECT u FROM User u LEFT JOIN FETCH u.Role LEFT JOIN FETCH u.Creator WHERE u.UserId = :userId
```

FILE: ValidateUserAccountVerificationByEmailQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class ValidateUserAccountVerificationByEmailQueryHandler {
    public static Query validateUserAccountVerificationByEmail(EntityManager em, int userId) {
        String jpql = "SELECT u.Email FROM User u WHERE u.UserId = :userId";
        return em.createQuery(jpql)
                .setParameter("userId", userId);
    }
}
```

FILE: validateUserAccountVerificationByEmail.jpql | JpqlQuery
```text
SELECT u.Email FROM User u WHERE u.UserId = :userId
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact model version is not visible to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All classes are in package Cofoundry.Domain.Data, the namespace of the input's entity classes, so that every class of the translation shares one package.",
    "The entity classes map the 29 tables of {{schema}}; every @Table uses schema = \"{{schema}}\". The table User is written as \"\\\"User\\\"\" because USER is a reserved word in T-SQL; EclipseLink is assumed to turn the quotes into the platform's delimiters.",
    "Field names keep the input's PascalCase property names; getters and setters follow them (getUserId, setIsActive). Access is by field annotations.",
    "Identity columns use GenerationType.IDENTITY; the other primary keys are assigned by the application.",
    "Composite keys use a public static nested class Key inside the entity file (@IdClass), so each file keeps one top-level public class. Key classes carry equals and hashCode.",
    "Each foreign key column is mapped twice: as a writable scalar and as a read-only @ManyToOne with insertable=false and updatable=false on the same column.",
    "Nullable bit columns map to Boolean, nullable int columns to Integer, datetime2 to LocalDateTime, char and varchar and nvarchar to String, binary(32) to byte[], bigint to long, smallint to short.",
    "Inverse collections (@OneToMany, @OneToOne mappedBy) are mapped only where a translated query navigates them (Page.PageTags, Page.AccessRules, PageDirectory.AccessRules, PageDirectory.PageDirectoryLocales, PageDirectory.Pages, PageDirectory.PageDirectoryPath, PageBlockType.PageBlockTemplates, PageGroup.PageGroupItems, PageTemplate.PageTemplateRegions, PageVersion.PagePublishStatusQueries). Other inverse collections of the excerpt are left out; the owning side maps every table column.",
    "PageGroup.ParentGroupId maps to the column ParentPageGroupId, as the input's PageGroupMap corrects it. ImageAsset.DefaultAnchorLocation maps to the column ImageCropAnchorLocationId as the input does; the referenced table is outside the excerpt and is not mapped.",
    "The Map files (EmailDomainMap, ImageAssetMap, ...) have no output role of their own. Their table names, keys, lengths, trigger names and column mappings are carried by the annotations of the entity files; the trigger annotations (HasTrigger) and the IsUtc, IsCharType and IsNVarCharMaxType conventions have no EclipseLink annotation and are not carried, since no DDL or trigger is created by the translation.",
    "CofoundryDbContext has no output role: its DbSet list becomes the set of entity classes, and the persistence unit (persistence.xml) is forbidden by the rules, so it is not produced.",
    "Methods of the entity classes that call types outside the excerpt (Role.IsAnonymousRole, IsSuperAdminRole, the IEntity GetId methods, PageDirectory and PageVersionBlock helper methods) are not carried. User.isEnabled and canSignIn, Permission.getUniqueCode and getRequiredUniqueCode, and PageTemplate.isCustomEntityTemplate are carried.",
    "Query files: one class per query, named after the handler or, for second reads of a handler, after the read (PageAccessRuleSetInheritedRulesQuery and the like). The method is the handler name without the suffix, in lowerCamel case, and its JPQL file has the same name. The JPQL is also embedded as a string in the method.",
    "Query parameters keep the input's names where the input names them (pageId, pageVersionId, pageVersionBlockId, userAreaCode, email, pageIds, pageDirectoryIds, pageVersionIds). Where a handler uses query.Id the parameter is id. The user id of the current user is passed as userId.",
    "Email normalisation (NormalizeEmail) and username uniquification (UniquifyUsername) are not in the excerpt; the caller passes the already normalised email or uniqueUsername. The publish-status query value Latest is passed as the short parameter publishStatusQueryId; its numeric value is not in the excerpt.",
    "WorkFlowStatus values are assumed to be Draft = 1 and Published = 2 (literal in the JPQL). The ordering of draft first, then published, then CreateDate descending is written with CASE expressions in ORDER BY; the translation assumes EclipseLink accepts a CASE expression in ORDER BY.",
    "OrderByLatest, which the excerpt does not show, is assumed to order drafts first, then published, then by create date descending, as the ORDER BY of the page-version queries does.",
    "Projections whose C# result is built in memory (ActiveLocale mapping, PageRoute mapping, dictionaries by id, IsPreviousVersion, HasPageRegions, HasCustomEntityRegions, ShowInSiteMap, NumPages, PageDirectoryTree node mapping) return the rows and counts that the query needs; the caller derives the C# values from them, as the C# does after the query.",
    "Paging (ToPagedResultAsync) of GetPageVersionSummariesByPageId and the FirstOrDefault or SingleOrDefault calls are left to the caller: the JPQL returns the rows in the same order, and the caller takes the first or the single row, or the page.",
    "AsNoTracking has no JPQL counterpart; the translation does not add a read-only hint.",
    "Not translated because the input leaves them out or commented them out: the regions read in GetPageRegionDetailsByPageVersionIdQueryHandler; the pages read in GetPageRenderDetailsByIdRangeQueryHandler; the publish-status branch in GetPageRenderDetailsByIdQueryHandler, in GetPageRenderSummaryByIdQueryHandler and in GetPageDetailsById's other branch (the input's else-branches use a query chosen at run time); the page count in GetPageTemplateDetailsByIdQueryHandler; the template lookup of GetPageVersionBlockRenderDetailsByIdQueryHandler (an in-memory search); the HasDraftVersion and HasPublishedVersion computations (in memory); and the password rehash write in AuthenticateUserCredentialsQueryHandler (a write, outside the query).",
    "Not translated because they belong to other handlers or are commands: the calls to other queries and commands (HasExceededMaxAuthenticationAttemptsQuery, GetPageRouteByIdQuery, GetAllPageBlockTypeSummariesQuery, LogSuccessfulAuthenticationCommand and the like); the permission and mapping helpers; and the SQL-free C# logic around each query.",
    "The pages of the excerpt that the translation reads are mapped with their own @Entity classes; Obsolete attributes of the grouping entities (PageGroup, PageGroupItem, ImageAssetGroup, ImageAssetGroupItem and their handlers) are not carried; the grouping entities are translated and mapped as the input maps them.",
    "No native SQL is used, so no SqlQuery file is produced. No persistence.xml, configuration or connection string is produced.",
    "The tools used: none. No web, repository, file or other tool was used, and no memory, saved fact, custom instruction, project or uploaded file was supplied by the interface."
  ]
}
```