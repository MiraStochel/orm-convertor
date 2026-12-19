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
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "EmailDomainId") private int EmailDomainId;
    @Column(name = "Name") private String Name;
    @Column(name = "NameHash") private byte[] NameHash;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;

    public int getEmailDomainId() { return EmailDomainId; } public void setEmailDomainId(int v) { EmailDomainId = v; }
    public String getName() { return Name; } public void setName(String v) { Name = v; }
    public byte[] getNameHash() { return NameHash; } public void setNameHash(byte[] v) { NameHash = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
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
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "LocaleId") private int LocaleId;
    @Column(name = "ParentLocaleId") private Integer ParentLocaleId;
    @Column(name = "IETFLanguageTag") private String IETFLanguageTag;
    @Column(name = "LocaleName") private String LocaleName;
    @Column(name = "IsActive") private boolean IsActive;

    public int getLocaleId() { return LocaleId; } public void setLocaleId(int v) { LocaleId = v; }
    public Integer getParentLocaleId() { return ParentLocaleId; } public void setParentLocaleId(Integer v) { ParentLocaleId = v; }
    public String getIETFLanguageTag() { return IETFLanguageTag; } public void setIETFLanguageTag(String v) { IETFLanguageTag = v; }
    public String getLocaleName() { return LocaleName; } public void setLocaleName(String v) { LocaleName = v; }
    public boolean getIsActive() { return IsActive; } public void setIsActive(boolean v) { IsActive = v; }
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
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "TagId") private int TagId;
    @Column(name = "TagText") private String TagText;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;

    public int getTagId() { return TagId; } public void setTagId(int v) { TagId = v; }
    public String getTagText() { return TagText; } public void setTagText(String v) { TagText = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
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
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "PermissionId") private int PermissionId;
    @Column(name = "EntityDefinitionCode") private String EntityDefinitionCode;
    @Column(name = "PermissionCode") private String PermissionCode;

    public int getPermissionId() { return PermissionId; } public void setPermissionId(int v) { PermissionId = v; }
    public String getEntityDefinitionCode() { return EntityDefinitionCode; } public void setEntityDefinitionCode(String v) { EntityDefinitionCode = v; }
    public String getPermissionCode() { return PermissionCode; } public void setPermissionCode(String v) { PermissionCode = v; }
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
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "RoleId") private int RoleId;
    @Column(name = "Title") private String Title;
    @Column(name = "RoleCode") private String RoleCode;
    @Column(name = "UserAreaCode") private String UserAreaCode;

    public int getRoleId() { return RoleId; } public void setRoleId(int v) { RoleId = v; }
    public String getTitle() { return Title; } public void setTitle(String v) { Title = v; }
    public String getRoleCode() { return RoleCode; } public void setRoleCode(String v) { RoleCode = v; }
    public String getUserAreaCode() { return UserAreaCode; } public void setUserAreaCode(String v) { UserAreaCode = v; }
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
    @Id @Column(name = "UserAreaCode") private String UserAreaCode;
    @Column(name = "Name") private String Name;

    public String getUserAreaCode() { return UserAreaCode; } public void setUserAreaCode(String v) { UserAreaCode = v; }
    public String getName() { return Name; } public void setName(String v) { Name = v; }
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
@IdClass(RolePermission.Key.class)
public class RolePermission {
    @Id @Column(name = "RoleId") private int RoleId;
    @Id @Column(name = "PermissionId") private int PermissionId;

    public int getRoleId() { return RoleId; } public void setRoleId(int v) { RoleId = v; }
    public int getPermissionId() { return PermissionId; } public void setPermissionId(int v) { PermissionId = v; }

    public static class Key implements Serializable {
        private int RoleId;
        private int PermissionId;
        public Key() { }
        public Key(int RoleId, int PermissionId) { this.RoleId = RoleId; this.PermissionId = PermissionId; }
        public int getRoleId() { return RoleId; } public void setRoleId(int v) { RoleId = v; }
        public int getPermissionId() { return PermissionId; } public void setPermissionId(int v) { PermissionId = v; }
        @Override public boolean equals(Object o) { return o instanceof Key k && k.RoleId == RoleId && k.PermissionId == PermissionId; }
        @Override public int hashCode() { return Objects.hash(RoleId, PermissionId); }
    }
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
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "\"User\"", schema = "{{schema}}")
public class User {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "UserId") private int UserId;
    @Column(name = "FirstName") private String FirstName;
    @Column(name = "LastName") private String LastName;
    @Column(name = "Email") private String Email;
    @Column(name = "Username") private String Username;
    @Column(name = "Password") private String Password;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "LastPasswordChangeDate") private LocalDateTime LastPasswordChangeDate;
    @Column(name = "PreviousSignInDate") private LocalDateTime PreviousSignInDate;
    @Column(name = "LastSignInDate") private LocalDateTime LastSignInDate;
    @Column(name = "RequirePasswordChange") private boolean RequirePasswordChange;
    @Column(name = "CreatorId") private Integer CreatorId;
    @Column(name = "RoleId") private int RoleId;
    @Column(name = "UserAreaCode") private String UserAreaCode;
    @Column(name = "PasswordHashVersion") private Integer PasswordHashVersion;
    @Column(name = "IsSystemAccount") private Boolean IsSystemAccount;
    @Column(name = "EmailDomainId") private Integer EmailDomainId;
    @Column(name = "UniqueEmail") private String UniqueEmail;
    @Column(name = "UniqueUsername") private String UniqueUsername;
    @Column(name = "SecurityStamp") private String SecurityStamp;
    @Column(name = "AccountVerifiedDate") private LocalDateTime AccountVerifiedDate;
    @Column(name = "DeletedDate") private LocalDateTime DeletedDate;
    @Column(name = "DeactivatedDate") private LocalDateTime DeactivatedDate;
    @Column(name = "DisplayName") private String DisplayName;
    @ManyToOne @JoinColumn(name = "RoleId", insertable = false, updatable = false) private Role Role;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;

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
    public boolean getRequirePasswordChange() { return RequirePasswordChange; } public void setRequirePasswordChange(boolean v) { RequirePasswordChange = v; }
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
    public Role getRole() { return Role; } public void setRole(Role v) { Role = v; }
    public User getCreator() { return Creator; } public void setCreator(User v) { Creator = v; }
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
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "ImageAsset", schema = "{{schema}}")
public class ImageAsset {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "ImageAssetId") private int ImageAssetId;
    @Column(name = "FileName") private String FileName;
    @Column(name = "WidthInPixels") private int WidthInPixels;
    @Column(name = "HeightInPixels") private int HeightInPixels;
    @Column(name = "FileExtension") private String FileExtension;
    @Column(name = "FileSizeInBytes") private long FileSizeInBytes;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "CreatorId") private int CreatorId;
    @Column(name = "UpdateDate") private LocalDateTime UpdateDate;
    @Column(name = "ImageCropAnchorLocationId") private Integer DefaultAnchorLocation;
    @Column(name = "UpdaterId") private int UpdaterId;
    @Column(name = "Title") private String Title;
    @Column(name = "FileUpdateDate") private LocalDateTime FileUpdateDate;
    @Column(name = "FileNameOnDisk") private String FileNameOnDisk;
    @Column(name = "VerificationToken") private String VerificationToken;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;
    @ManyToOne @JoinColumn(name = "UpdaterId", insertable = false, updatable = false) private User Updater;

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
    public User getCreator() { return Creator; } public void setCreator(User v) { Creator = v; }
    public User getUpdater() { return Updater; } public void setUpdater(User v) { Updater = v; }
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
@IdClass(ImageAssetTag.Key.class)
public class ImageAssetTag {
    @Id @Column(name = "ImageAssetId") private int ImageAssetId;
    @Id @Column(name = "TagId") private int TagId;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "CreatorId") private int CreatorId;

    public int getImageAssetId() { return ImageAssetId; } public void setImageAssetId(int v) { ImageAssetId = v; }
    public int getTagId() { return TagId; } public void setTagId(int v) { TagId = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }

    public static class Key implements Serializable {
        private int ImageAssetId;
        private int TagId;
        public Key() { }
        public Key(int ImageAssetId, int TagId) { this.ImageAssetId = ImageAssetId; this.TagId = TagId; }
        public int getImageAssetId() { return ImageAssetId; } public void setImageAssetId(int v) { ImageAssetId = v; }
        public int getTagId() { return TagId; } public void setTagId(int v) { TagId = v; }
        @Override public boolean equals(Object o) { return o instanceof Key k && k.ImageAssetId == ImageAssetId && k.TagId == TagId; }
        @Override public int hashCode() { return Objects.hash(ImageAssetId, TagId); }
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
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "ImageAssetGroupId") private int ImageAssetGroupId;
    @Column(name = "GroupName") private String GroupName;
    @Column(name = "ParentImageAssetGroupId") private Integer ParentImageAssetGroupId;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "CreatorId") private int CreatorId;

    public int getImageAssetGroupId() { return ImageAssetGroupId; } public void setImageAssetGroupId(int v) { ImageAssetGroupId = v; }
    public String getGroupName() { return GroupName; } public void setGroupName(String v) { GroupName = v; }
    public Integer getParentImageAssetGroupId() { return ParentImageAssetGroupId; } public void setParentImageAssetGroupId(Integer v) { ParentImageAssetGroupId = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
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
@IdClass(ImageAssetGroupItem.Key.class)
public class ImageAssetGroupItem {
    @Id @Column(name = "ImageAssetId") private int ImageAssetId;
    @Id @Column(name = "ImageAssetGroupId") private int ImageAssetGroupId;
    @Column(name = "CreatorId") private int CreatorId;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "Ordering") private int Ordering;

    public int getImageAssetId() { return ImageAssetId; } public void setImageAssetId(int v) { ImageAssetId = v; }
    public int getImageAssetGroupId() { return ImageAssetGroupId; } public void setImageAssetGroupId(int v) { ImageAssetGroupId = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getOrdering() { return Ordering; } public void setOrdering(int v) { Ordering = v; }

    public static class Key implements Serializable {
        private int ImageAssetId;
        private int ImageAssetGroupId;
        public Key() { }
        public Key(int ImageAssetId, int ImageAssetGroupId) { this.ImageAssetId = ImageAssetId; this.ImageAssetGroupId = ImageAssetGroupId; }
        public int getImageAssetId() { return ImageAssetId; } public void setImageAssetId(int v) { ImageAssetId = v; }
        public int getImageAssetGroupId() { return ImageAssetGroupId; } public void setImageAssetGroupId(int v) { ImageAssetGroupId = v; }
        @Override public boolean equals(Object o) { return o instanceof Key k && k.ImageAssetId == ImageAssetId && k.ImageAssetGroupId == ImageAssetGroupId; }
        @Override public int hashCode() { return Objects.hash(ImageAssetId, ImageAssetGroupId); }
    }
}
```

FILE: PageDirectory.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageDirectory", schema = "{{schema}}")
public class PageDirectory {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "PageDirectoryId") private int PageDirectoryId;
    @Column(name = "ParentPageDirectoryId") private Integer ParentPageDirectoryId;
    @Column(name = "Name") private String Name;
    @Column(name = "UrlPath") private String UrlPath;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "CreatorId") private int CreatorId;
    @Column(name = "AccessRuleViolationActionId") private int AccessRuleViolationActionId;
    @Column(name = "UserAreaCodeForSignInRedirect") private String UserAreaCodeForSignInRedirect;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;
    @OneToMany(mappedBy = "PageDirectory") private List<PageDirectoryAccessRule> AccessRules = new ArrayList<>();
    @OneToMany(mappedBy = "PageDirectory") private List<PageDirectoryLocale> PageDirectoryLocales = new ArrayList<>();
    @OneToMany(mappedBy = "PageDirectory") private List<Page> Pages = new ArrayList<>();
    @OneToOne(mappedBy = "PageDirectory") private PageDirectoryPath PageDirectoryPath;

    public int getPageDirectoryId() { return PageDirectoryId; } public void setPageDirectoryId(int v) { PageDirectoryId = v; }
    public Integer getParentPageDirectoryId() { return ParentPageDirectoryId; } public void setParentPageDirectoryId(Integer v) { ParentPageDirectoryId = v; }
    public String getName() { return Name; } public void setName(String v) { Name = v; }
    public String getUrlPath() { return UrlPath; } public void setUrlPath(String v) { UrlPath = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
    public int getAccessRuleViolationActionId() { return AccessRuleViolationActionId; } public void setAccessRuleViolationActionId(int v) { AccessRuleViolationActionId = v; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; } public void setUserAreaCodeForSignInRedirect(String v) { UserAreaCodeForSignInRedirect = v; }
    public User getCreator() { return Creator; } public void setCreator(User v) { Creator = v; }
    public List<PageDirectoryAccessRule> getAccessRules() { return AccessRules; } public void setAccessRules(List<PageDirectoryAccessRule> v) { AccessRules = v; }
    public List<PageDirectoryLocale> getPageDirectoryLocales() { return PageDirectoryLocales; } public void setPageDirectoryLocales(List<PageDirectoryLocale> v) { PageDirectoryLocales = v; }
    public List<Page> getPages() { return Pages; } public void setPages(List<Page> v) { Pages = v; }
    public PageDirectoryPath getPageDirectoryPath() { return PageDirectoryPath; } public void setPageDirectoryPath(PageDirectoryPath v) { PageDirectoryPath = v; }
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
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageDirectoryAccessRule", schema = "{{schema}}")
public class PageDirectoryAccessRule {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "PageDirectoryAccessRuleId") private int PageDirectoryAccessRuleId;
    @Column(name = "PageDirectoryId") private int PageDirectoryId;
    @Column(name = "UserAreaCode") private String UserAreaCode;
    @Column(name = "RoleId") private Integer RoleId;
    @Column(name = "CreatorId") private int CreatorId;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @ManyToOne @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false) private PageDirectory PageDirectory;

    public int getPageDirectoryAccessRuleId() { return PageDirectoryAccessRuleId; } public void setPageDirectoryAccessRuleId(int v) { PageDirectoryAccessRuleId = v; }
    public int getPageDirectoryId() { return PageDirectoryId; } public void setPageDirectoryId(int v) { PageDirectoryId = v; }
    public String getUserAreaCode() { return UserAreaCode; } public void setUserAreaCode(String v) { UserAreaCode = v; }
    public Integer getRoleId() { return RoleId; } public void setRoleId(Integer v) { RoleId = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public PageDirectory getPageDirectory() { return PageDirectory; } public void setPageDirectory(PageDirectory v) { PageDirectory = v; }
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
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageDirectoryClosure", schema = "{{schema}}")
@IdClass(PageDirectoryClosure.Key.class)
public class PageDirectoryClosure {
    @Id @Column(name = "AncestorPageDirectoryId") private int AncestorPageDirectoryId;
    @Id @Column(name = "DescendantPageDirectoryId") private int DescendantPageDirectoryId;
    @Column(name = "Distance") private int Distance;
    @ManyToOne @JoinColumn(name = "AncestorPageDirectoryId", insertable = false, updatable = false) private PageDirectory AncestorPageDirectory;

    public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; } public void setAncestorPageDirectoryId(int v) { AncestorPageDirectoryId = v; }
    public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; } public void setDescendantPageDirectoryId(int v) { DescendantPageDirectoryId = v; }
    public int getDistance() { return Distance; } public void setDistance(int v) { Distance = v; }
    public PageDirectory getAncestorPageDirectory() { return AncestorPageDirectory; } public void setAncestorPageDirectory(PageDirectory v) { AncestorPageDirectory = v; }

    public static class Key implements Serializable {
        private int AncestorPageDirectoryId;
        private int DescendantPageDirectoryId;
        public Key() { }
        public Key(int AncestorPageDirectoryId, int DescendantPageDirectoryId) { this.AncestorPageDirectoryId = AncestorPageDirectoryId; this.DescendantPageDirectoryId = DescendantPageDirectoryId; }
        public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; } public void setAncestorPageDirectoryId(int v) { AncestorPageDirectoryId = v; }
        public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; } public void setDescendantPageDirectoryId(int v) { DescendantPageDirectoryId = v; }
        @Override public boolean equals(Object o) { return o instanceof Key k && k.AncestorPageDirectoryId == AncestorPageDirectoryId && k.DescendantPageDirectoryId == DescendantPageDirectoryId; }
        @Override public int hashCode() { return Objects.hash(AncestorPageDirectoryId, DescendantPageDirectoryId); }
    }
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
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageDirectoryLocale", schema = "{{schema}}")
public class PageDirectoryLocale {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "PageDirectoryLocaleId") private int PageDirectoryLocaleId;
    @Column(name = "PageDirectoryId") private int PageDirectoryId;
    @Column(name = "LocaleId") private int LocaleId;
    @Column(name = "UrlPath") private String UrlPath;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "CreatorId") private int CreatorId;
    @ManyToOne @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false) private PageDirectory PageDirectory;

    public int getPageDirectoryLocaleId() { return PageDirectoryLocaleId; } public void setPageDirectoryLocaleId(int v) { PageDirectoryLocaleId = v; }
    public int getPageDirectoryId() { return PageDirectoryId; } public void setPageDirectoryId(int v) { PageDirectoryId = v; }
    public int getLocaleId() { return LocaleId; } public void setLocaleId(int v) { LocaleId = v; }
    public String getUrlPath() { return UrlPath; } public void setUrlPath(String v) { UrlPath = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
    public PageDirectory getPageDirectory() { return PageDirectory; } public void setPageDirectory(PageDirectory v) { PageDirectory = v; }
}
```

FILE: PageDirectoryPath.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageDirectoryPath", schema = "{{schema}}")
public class PageDirectoryPath {
    @Id @Column(name = "PageDirectoryId") private int PageDirectoryId;
    @Column(name = "FullUrlPath") private String FullUrlPath;
    @Column(name = "Depth") private int Depth;
    @OneToOne @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false) private PageDirectory PageDirectory;

    public int getPageDirectoryId() { return PageDirectoryId; } public void setPageDirectoryId(int v) { PageDirectoryId = v; }
    public String getFullUrlPath() { return FullUrlPath; } public void setFullUrlPath(String v) { FullUrlPath = v; }
    public int getDepth() { return Depth; } public void setDepth(int v) { Depth = v; }
    public PageDirectory getPageDirectory() { return PageDirectory; } public void setPageDirectory(PageDirectory v) { PageDirectory = v; }
}
```

FILE: PageTemplate.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageTemplate", schema = "{{schema}}")
public class PageTemplate {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "PageTemplateId") private int PageTemplateId;
    @Column(name = "FileName") private String FileName;
    @Column(name = "Description") private String Description;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "FullPath") private String FullPath;
    @Column(name = "Name") private String Name;
    @Column(name = "CustomEntityDefinitionCode") private String CustomEntityDefinitionCode;
    @Column(name = "CustomEntityModelType") private String CustomEntityModelType;
    @Column(name = "PageTypeId") private int PageTypeId;
    @Column(name = "IsArchived") private boolean IsArchived;
    @Column(name = "UpdateDate") private LocalDateTime UpdateDate;
    @OneToMany(mappedBy = "PageTemplate") private List<PageTemplateRegion> PageTemplateRegions = new ArrayList<>();

    public int getPageTemplateId() { return PageTemplateId; } public void setPageTemplateId(int v) { PageTemplateId = v; }
    public String getFileName() { return FileName; } public void setFileName(String v) { FileName = v; }
    public String getDescription() { return Description; } public void setDescription(String v) { Description = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public String getFullPath() { return FullPath; } public void setFullPath(String v) { FullPath = v; }
    public String getName() { return Name; } public void setName(String v) { Name = v; }
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; } public void setCustomEntityDefinitionCode(String v) { CustomEntityDefinitionCode = v; }
    public String getCustomEntityModelType() { return CustomEntityModelType; } public void setCustomEntityModelType(String v) { CustomEntityModelType = v; }
    public int getPageTypeId() { return PageTypeId; } public void setPageTypeId(int v) { PageTypeId = v; }
    public boolean getIsArchived() { return IsArchived; } public void setIsArchived(boolean v) { IsArchived = v; }
    public LocalDateTime getUpdateDate() { return UpdateDate; } public void setUpdateDate(LocalDateTime v) { UpdateDate = v; }
    public List<PageTemplateRegion> getPageTemplateRegions() { return PageTemplateRegions; } public void setPageTemplateRegions(List<PageTemplateRegion> v) { PageTemplateRegions = v; }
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
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageTemplateRegion", schema = "{{schema}}")
public class PageTemplateRegion {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "PageTemplateRegionId") private int PageTemplateRegionId;
    @Column(name = "PageTemplateId") private int PageTemplateId;
    @Column(name = "Name") private String Name;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "IsCustomEntityRegion") private boolean IsCustomEntityRegion;
    @Column(name = "UpdateDate") private LocalDateTime UpdateDate;
    @ManyToOne @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false) private PageTemplate PageTemplate;

    public int getPageTemplateRegionId() { return PageTemplateRegionId; } public void setPageTemplateRegionId(int v) { PageTemplateRegionId = v; }
    public int getPageTemplateId() { return PageTemplateId; } public void setPageTemplateId(int v) { PageTemplateId = v; }
    public String getName() { return Name; } public void setName(String v) { Name = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public boolean getIsCustomEntityRegion() { return IsCustomEntityRegion; } public void setIsCustomEntityRegion(boolean v) { IsCustomEntityRegion = v; }
    public LocalDateTime getUpdateDate() { return UpdateDate; } public void setUpdateDate(LocalDateTime v) { UpdateDate = v; }
    public PageTemplate getPageTemplate() { return PageTemplate; } public void setPageTemplate(PageTemplate v) { PageTemplate = v; }
}
```

FILE: PageBlockType.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageBlockType", schema = "{{schema}}")
public class PageBlockType {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "PageBlockTypeId") private int PageBlockTypeId;
    @Column(name = "Name") private String Name;
    @Column(name = "Description") private String Description;
    @Column(name = "FileName") private String FileName;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "IsArchived") private boolean IsArchived;
    @Column(name = "UpdateDate") private LocalDateTime UpdateDate;
    @OneToMany(mappedBy = "PageBlockType") private List<PageBlockTypeTemplate> PageBlockTemplates = new ArrayList<>();

    public int getPageBlockTypeId() { return PageBlockTypeId; } public void setPageBlockTypeId(int v) { PageBlockTypeId = v; }
    public String getName() { return Name; } public void setName(String v) { Name = v; }
    public String getDescription() { return Description; } public void setDescription(String v) { Description = v; }
    public String getFileName() { return FileName; } public void setFileName(String v) { FileName = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public boolean getIsArchived() { return IsArchived; } public void setIsArchived(boolean v) { IsArchived = v; }
    public LocalDateTime getUpdateDate() { return UpdateDate; } public void setUpdateDate(LocalDateTime v) { UpdateDate = v; }
    public List<PageBlockTypeTemplate> getPageBlockTemplates() { return PageBlockTemplates; } public void setPageBlockTemplates(List<PageBlockTypeTemplate> v) { PageBlockTemplates = v; }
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
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageBlockTypeTemplate", schema = "{{schema}}")
public class PageBlockTypeTemplate {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "PageBlockTypeTemplateId") private int PageBlockTypeTemplateId;
    @Column(name = "PageBlockTypeId") private int PageBlockTypeId;
    @Column(name = "Name") private String Name;
    @Column(name = "FileName") private String FileName;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "Description") private String Description;
    @ManyToOne @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false) private PageBlockType PageBlockType;

    public int getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; } public void setPageBlockTypeTemplateId(int v) { PageBlockTypeTemplateId = v; }
    public int getPageBlockTypeId() { return PageBlockTypeId; } public void setPageBlockTypeId(int v) { PageBlockTypeId = v; }
    public String getName() { return Name; } public void setName(String v) { Name = v; }
    public String getFileName() { return FileName; } public void setFileName(String v) { FileName = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public String getDescription() { return Description; } public void setDescription(String v) { Description = v; }
    public PageBlockType getPageBlockType() { return PageBlockType; } public void setPageBlockType(PageBlockType v) { PageBlockType = v; }
}
```

FILE: Page.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;

@Entity
@Table(name = "Page", schema = "{{schema}}")
public class Page {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "PageId") private int PageId;
    @Column(name = "PageDirectoryId") private int PageDirectoryId;
    @Column(name = "LocaleId") private Integer LocaleId;
    @Column(name = "UrlPath") private String UrlPath;
    @Column(name = "PageTypeId") private int PageTypeId;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "CreatorId") private int CreatorId;
    @Column(name = "CustomEntityDefinitionCode") private String CustomEntityDefinitionCode;
    @Column(name = "PublishStatusCode") private String PublishStatusCode;
    @Column(name = "PublishDate") private LocalDateTime PublishDate;
    @Column(name = "AccessRuleViolationActionId") private int AccessRuleViolationActionId;
    @Column(name = "UserAreaCodeForSignInRedirect") private String UserAreaCodeForSignInRedirect;
    @Column(name = "LastPublishDate") private LocalDateTime LastPublishDate;
    @ManyToOne @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false) private PageDirectory PageDirectory;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;
    @OneToMany(mappedBy = "Page") private List<PageAccessRule> AccessRules = new ArrayList<>();
    @OneToMany(mappedBy = "Page") private List<PageTag> PageTags = new ArrayList<>();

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
    public PageDirectory getPageDirectory() { return PageDirectory; } public void setPageDirectory(PageDirectory v) { PageDirectory = v; }
    public User getCreator() { return Creator; } public void setCreator(User v) { Creator = v; }
    public List<PageAccessRule> getAccessRules() { return AccessRules; } public void setAccessRules(List<PageAccessRule> v) { AccessRules = v; }
    public List<PageTag> getPageTags() { return PageTags; } public void setPageTags(List<PageTag> v) { PageTags = v; }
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
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageTag", schema = "{{schema}}")
@IdClass(PageTag.Key.class)
public class PageTag {
    @Id @Column(name = "PageId") private int PageId;
    @Id @Column(name = "TagId") private int TagId;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "CreatorId") private int CreatorId;
    @ManyToOne @JoinColumn(name = "PageId", insertable = false, updatable = false) private Page Page;
    @ManyToOne @JoinColumn(name = "TagId", insertable = false, updatable = false) private Tag Tag;

    public int getPageId() { return PageId; } public void setPageId(int v) { PageId = v; }
    public int getTagId() { return TagId; } public void setTagId(int v) { TagId = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
    public Page getPage() { return Page; } public void setPage(Page v) { Page = v; }
    public Tag getTag() { return Tag; } public void setTag(Tag v) { Tag = v; }

    public static class Key implements Serializable {
        private int PageId;
        private int TagId;
        public Key() { }
        public Key(int PageId, int TagId) { this.PageId = PageId; this.TagId = TagId; }
        public int getPageId() { return PageId; } public void setPageId(int v) { PageId = v; }
        public int getTagId() { return TagId; } public void setTagId(int v) { TagId = v; }
        @Override public boolean equals(Object o) { return o instanceof Key k && k.PageId == PageId && k.TagId == TagId; }
        @Override public int hashCode() { return Objects.hash(PageId, TagId); }
    }
}
```

FILE: PageGroup.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageGroup", schema = "{{schema}}")
public class PageGroup {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "PageGroupId") private int PageGroupId;
    @Column(name = "GroupName") private String GroupName;
    @Column(name = "ParentPageGroupId") private Integer ParentGroupId;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "CreatorId") private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;
    @OneToMany(mappedBy = "PageGroup") private List<PageGroupItem> PageGroupItems = new ArrayList<>();

    public int getPageGroupId() { return PageGroupId; } public void setPageGroupId(int v) { PageGroupId = v; }
    public String getGroupName() { return GroupName; } public void setGroupName(String v) { GroupName = v; }
    public Integer getParentGroupId() { return ParentGroupId; } public void setParentGroupId(Integer v) { ParentGroupId = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; } public void setCreator(User v) { Creator = v; }
    public List<PageGroupItem> getPageGroupItems() { return PageGroupItems; } public void setPageGroupItems(List<PageGroupItem> v) { PageGroupItems = v; }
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
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageGroupItem", schema = "{{schema}}")
@IdClass(PageGroupItem.Key.class)
public class PageGroupItem {
    @Id @Column(name = "PageId") private int PageId;
    @Id @Column(name = "PageGroupId") private int PageGroupId;
    @Column(name = "Ordering") private int Ordering;
    @Column(name = "CreatorId") private int CreatorId;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @ManyToOne @JoinColumn(name = "PageGroupId", insertable = false, updatable = false) private PageGroup PageGroup;

    public int getPageId() { return PageId; } public void setPageId(int v) { PageId = v; }
    public int getPageGroupId() { return PageGroupId; } public void setPageGroupId(int v) { PageGroupId = v; }
    public int getOrdering() { return Ordering; } public void setOrdering(int v) { Ordering = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public PageGroup getPageGroup() { return PageGroup; } public void setPageGroup(PageGroup v) { PageGroup = v; }

    public static class Key implements Serializable {
        private int PageId;
        private int PageGroupId;
        public Key() { }
        public Key(int PageId, int PageGroupId) { this.PageId = PageId; this.PageGroupId = PageGroupId; }
        public int getPageId() { return PageId; } public void setPageId(int v) { PageId = v; }
        public int getPageGroupId() { return PageGroupId; } public void setPageGroupId(int v) { PageGroupId = v; }
        @Override public boolean equals(Object o) { return o instanceof Key k && k.PageId == PageId && k.PageGroupId == PageGroupId; }
        @Override public int hashCode() { return Objects.hash(PageId, PageGroupId); }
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
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageAccessRule", schema = "{{schema}}")
public class PageAccessRule {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "PageAccessRuleId") private int PageAccessRuleId;
    @Column(name = "PageId") private int PageId;
    @Column(name = "UserAreaCode") private String UserAreaCode;
    @Column(name = "RoleId") private Integer RoleId;
    @Column(name = "CreatorId") private int CreatorId;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @ManyToOne @JoinColumn(name = "PageId", insertable = false, updatable = false) private Page Page;

    public int getPageAccessRuleId() { return PageAccessRuleId; } public void setPageAccessRuleId(int v) { PageAccessRuleId = v; }
    public int getPageId() { return PageId; } public void setPageId(int v) { PageId = v; }
    public String getUserAreaCode() { return UserAreaCode; } public void setUserAreaCode(String v) { UserAreaCode = v; }
    public Integer getRoleId() { return RoleId; } public void setRoleId(Integer v) { RoleId = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public Page getPage() { return Page; } public void setPage(Page v) { Page = v; }
}
```

FILE: PageVersion.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageVersion", schema = "{{schema}}")
public class PageVersion {
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "PageVersionId") private int PageVersionId;
    @Column(name = "PageId") private int PageId;
    @Column(name = "PageTemplateId") private int PageTemplateId;
    @Column(name = "Title") private String Title;
    @Column(name = "MetaDescription") private String MetaDescription;
    @Column(name = "WorkFlowStatusId") private int WorkFlowStatusId;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "CreatorId") private int CreatorId;
    @Column(name = "ExcludeFromSitemap") private boolean ExcludeFromSitemap;
    @Column(name = "OpenGraphTitle") private String OpenGraphTitle;
    @Column(name = "OpenGraphDescription") private String OpenGraphDescription;
    @Column(name = "OpenGraphImageId") private Integer OpenGraphImageId;
    @Column(name = "DisplayVersion") private int DisplayVersion;
    @ManyToOne @JoinColumn(name = "PageId", insertable = false, updatable = false) private Page Page;
    @ManyToOne @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false) private PageTemplate PageTemplate;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;
    @ManyToOne @JoinColumn(name = "OpenGraphImageId", insertable = false, updatable = false) private ImageAsset OpenGraphImageAsset;
    @OneToMany(mappedBy = "PageVersion") private List<PagePublishStatusQuery> PagePublishStatusQueries = new ArrayList<>();

    public int getPageVersionId() { return PageVersionId; } public void setPageVersionId(int v) { PageVersionId = v; }
    public int getPageId() { return PageId; } public void setPageId(int v) { PageId = v; }
    public int getPageTemplateId() { return PageTemplateId; } public void setPageTemplateId(int v) { PageTemplateId = v; }
    public String getTitle() { return Title; } public void setTitle(String v) { Title = v; }
    public String getMetaDescription() { return MetaDescription; } public void setMetaDescription(String v) { MetaDescription = v; }
    public int getWorkFlowStatusId() { return WorkFlowStatusId; } public void setWorkFlowStatusId(int v) { WorkFlowStatusId = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
    public boolean getExcludeFromSitemap() { return ExcludeFromSitemap; } public void setExcludeFromSitemap(boolean v) { ExcludeFromSitemap = v; }
    public String getOpenGraphTitle() { return OpenGraphTitle; } public void setOpenGraphTitle(String v) { OpenGraphTitle = v; }
    public String getOpenGraphDescription() { return OpenGraphDescription; } public void setOpenGraphDescription(String v) { OpenGraphDescription = v; }
    public Integer getOpenGraphImageId() { return OpenGraphImageId; } public void setOpenGraphImageId(Integer v) { OpenGraphImageId = v; }
    public int getDisplayVersion() { return DisplayVersion; } public void setDisplayVersion(int v) { DisplayVersion = v; }
    public Page getPage() { return Page; } public void setPage(Page v) { Page = v; }
    public PageTemplate getPageTemplate() { return PageTemplate; } public void setPageTemplate(PageTemplate v) { PageTemplate = v; }
    public User getCreator() { return Creator; } public void setCreator(User v) { Creator = v; }
    public ImageAsset getOpenGraphImageAsset() { return OpenGraphImageAsset; } public void setOpenGraphImageAsset(ImageAsset v) { OpenGraphImageAsset = v; }
    public List<PagePublishStatusQuery> getPagePublishStatusQueries() { return PagePublishStatusQueries; } public void setPagePublishStatusQueries(List<PagePublishStatusQuery> v) { PagePublishStatusQueries = v; }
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
    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "PageVersionBlockId") private int PageVersionBlockId;
    @Column(name = "PageVersionId") private int PageVersionId;
    @Column(name = "PageTemplateRegionId") private int PageTemplateRegionId;
    @Column(name = "PageBlockTypeId") private int PageBlockTypeId;
    @Column(name = "SerializedData") private String SerializedData;
    @Column(name = "Ordering") private int Ordering;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "CreatorId") private int CreatorId;
    @Column(name = "UpdateDate") private LocalDateTime UpdateDate;
    @Column(name = "PageBlockTypeTemplateId") private Integer PageBlockTypeTemplateId;
    @ManyToOne @JoinColumn(name = "PageVersionId", insertable = false, updatable = false) private PageVersion PageVersion;
    @ManyToOne @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false) private PageBlockType PageBlockType;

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
    public PageVersion getPageVersion() { return PageVersion; } public void setPageVersion(PageVersion v) { PageVersion = v; }
    public PageBlockType getPageBlockType() { return PageBlockType; } public void setPageBlockType(PageBlockType v) { PageBlockType = v; }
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
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "PagePublishStatusQuery", schema = "{{schema}}")
@IdClass(PagePublishStatusQuery.Key.class)
public class PagePublishStatusQuery {
    @Id @Column(name = "PageId") private int PageId;
    @Id @Column(name = "PublishStatusQueryId") private short PublishStatusQueryId;
    @Column(name = "PageVersionId") private int PageVersionId;
    @ManyToOne @JoinColumn(name = "PageId", insertable = false, updatable = false) private Page Page;
    @ManyToOne @JoinColumn(name = "PageVersionId", insertable = false, updatable = false) private PageVersion PageVersion;

    public int getPageId() { return PageId; } public void setPageId(int v) { PageId = v; }
    public short getPublishStatusQueryId() { return PublishStatusQueryId; } public void setPublishStatusQueryId(short v) { PublishStatusQueryId = v; }
    public int getPageVersionId() { return PageVersionId; } public void setPageVersionId(int v) { PageVersionId = v; }
    public Page getPage() { return Page; } public void setPage(Page v) { Page = v; }
    public PageVersion getPageVersion() { return PageVersion; } public void setPageVersion(PageVersion v) { PageVersion = v; }

    public static class Key implements Serializable {
        private int PageId;
        private short PublishStatusQueryId;
        public Key() { }
        public Key(int PageId, short PublishStatusQueryId) { this.PageId = PageId; this.PublishStatusQueryId = PublishStatusQueryId; }
        public int getPageId() { return PageId; } public void setPageId(int v) { PageId = v; }
        public short getPublishStatusQueryId() { return PublishStatusQueryId; } public void setPublishStatusQueryId(short v) { PublishStatusQueryId = v; }
        @Override public boolean equals(Object o) { return o instanceof Key k && k.PageId == PageId && k.PublishStatusQueryId == PublishStatusQueryId; }
        @Override public int hashCode() { return Objects.hash(PageId, PublishStatusQueryId); }
    }
}
```

FILE: getAllActiveLocales.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getAllActiveLocales {
    public static TypedQuery<Locale> getAllActiveLocales(EntityManager em) {
        String jpql = "SELECT l FROM Locale l WHERE l.IsActive = true ORDER BY l.LocaleName";
        return em.createQuery(jpql, Locale.class);
    }
}
```

FILE: getAllActiveLocales.jpql | JpqlQuery
```
SELECT l FROM Locale l WHERE l.IsActive = true ORDER BY l.LocaleName
```

FILE: getUserForAuthentication.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getUserForAuthentication {
    public static TypedQuery<User> getUserForAuthentication(EntityManager em, String userAreaCode, String uniqueUsername) {
        String jpql = "SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UniqueUsername = :uniqueUsername";
        return em.createQuery(jpql, User.class)
                .setParameter("userAreaCode", userAreaCode)
                .setParameter("uniqueUsername", uniqueUsername)
                .setMaxResults(1);
    }
}
```

FILE: getUserForAuthentication.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UniqueUsername = :uniqueUsername
```

FILE: getAllPageBlockTypeSummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getAllPageBlockTypeSummaries {
    public static TypedQuery<PageBlockType> getAllPageBlockTypeSummaries(EntityManager em) {
        String jpql = "SELECT DISTINCT t FROM PageBlockType t LEFT JOIN FETCH t.PageBlockTemplates WHERE t.IsArchived = false ORDER BY t.Name";
        return em.createQuery(jpql, PageBlockType.class);
    }
}
```

FILE: getAllPageBlockTypeSummaries.jpql | JpqlQuery
```
SELECT DISTINCT t FROM PageBlockType t LEFT JOIN FETCH t.PageBlockTemplates WHERE t.IsArchived = false ORDER BY t.Name
```

FILE: getAllPageDirectoryRoutes.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getAllPageDirectoryRoutes {
    public static TypedQuery<PageDirectory> getAllPageDirectoryRoutes(EntityManager em) {
        String jpql = "SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules LEFT JOIN FETCH d.PageDirectoryLocales";
        return em.createQuery(jpql, PageDirectory.class);
    }
}
```

FILE: getAllPageDirectoryRoutes.jpql | JpqlQuery
```
SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules LEFT JOIN FETCH d.PageDirectoryLocales
```

FILE: getAllPageGroupMicroSummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class getAllPageGroupMicroSummaries {
    public static Query getAllPageGroupMicroSummaries(EntityManager em) {
        String jpql = "SELECT g.GroupName, g.PageGroupId, g.ParentGroupId FROM PageGroup g ORDER BY g.GroupName";
        return em.createQuery(jpql);
    }
}
```

FILE: getAllPageGroupMicroSummaries.jpql | JpqlQuery
```
SELECT g.GroupName, g.PageGroupId, g.ParentGroupId FROM PageGroup g ORDER BY g.GroupName
```

FILE: getAllPageGroupSummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class getAllPageGroupSummaries {
    public static Query getAllPageGroupSummaries(EntityManager em) {
        String jpql = "SELECT g, c, COUNT(i) FROM PageGroup g JOIN g.Creator c LEFT JOIN g.PageGroupItems i GROUP BY g, c, g.GroupName ORDER BY g.GroupName";
        return em.createQuery(jpql);
    }
}
```

FILE: getAllPageGroupSummaries.jpql | JpqlQuery
```
SELECT g, c, COUNT(i) FROM PageGroup g JOIN g.Creator c LEFT JOIN g.PageGroupItems i GROUP BY g, c, g.GroupName ORDER BY g.GroupName
```

FILE: getAllPageTemplateMicroSummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getAllPageTemplateMicroSummaries {
    public static TypedQuery<PageTemplate> getAllPageTemplateMicroSummaries(EntityManager em) {
        String jpql = "SELECT t FROM PageTemplate t WHERE t.IsArchived = false ORDER BY t.FileName";
        return em.createQuery(jpql, PageTemplate.class);
    }
}
```

FILE: getAllPageTemplateMicroSummaries.jpql | JpqlQuery
```
SELECT t FROM PageTemplate t WHERE t.IsArchived = false ORDER BY t.FileName
```

FILE: getPageAccessRuleSetDetailsByPageId.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getPageAccessRuleSetDetailsByPageId {
    public static TypedQuery<Page> getPageAccessRuleSetDetailsByPageId(EntityManager em, int PageId) {
        String jpql = "SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :PageId";
        return em.createQuery(jpql, Page.class)
                .setParameter("PageId", PageId);
    }
}
```

FILE: getPageAccessRuleSetDetailsByPageId.jpql | JpqlQuery
```
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :PageId
```

FILE: getInheritedPageAccessRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getInheritedPageAccessRules {
    public static TypedQuery<PageDirectoryClosure> getInheritedPageAccessRules(EntityManager em, int DescendantPageDirectoryId) {
        String jpql = "SELECT DISTINCT c FROM PageDirectoryClosure c JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules LEFT JOIN FETCH a.PageDirectoryPath WHERE c.DescendantPageDirectoryId = :DescendantPageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC";
        return em.createQuery(jpql, PageDirectoryClosure.class)
                .setParameter("DescendantPageDirectoryId", DescendantPageDirectoryId);
    }
}
```

FILE: getInheritedPageAccessRules.jpql | JpqlQuery
```
SELECT DISTINCT c FROM PageDirectoryClosure c JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules LEFT JOIN FETCH a.PageDirectoryPath WHERE c.DescendantPageDirectoryId = :DescendantPageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC
```

FILE: getPageVersionForDetails.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getPageVersionForDetails {
    public static TypedQuery<PageVersion> getPageVersionForDetails(EntityManager em, int id, int draftWorkFlowStatusId, int publishedWorkFlowStatusId) {
        String jpql = "SELECT v FROM PageVersion v JOIN FETCH v.Creator JOIN FETCH v.PageTemplate t JOIN FETCH v.Page p JOIN FETCH p.Creator LEFT JOIN FETCH p.PageTags pt LEFT JOIN FETCH pt.Tag LEFT JOIN FETCH v.OpenGraphImageAsset oga LEFT JOIN FETCH oga.Creator WHERE t.IsArchived = false AND v.PageId = :id ORDER BY CASE WHEN v.WorkFlowStatusId = :draftWorkFlowStatusId THEN 1 ELSE 0 END DESC, CASE WHEN v.WorkFlowStatusId = :publishedWorkFlowStatusId THEN 1 ELSE 0 END DESC, v.CreateDate DESC";
        return em.createQuery(jpql, PageVersion.class)
                .setParameter("id", id)
                .setParameter("draftWorkFlowStatusId", draftWorkFlowStatusId)
                .setParameter("publishedWorkFlowStatusId", publishedWorkFlowStatusId)
                .setMaxResults(1);
    }
}
```

FILE: getPageVersionForDetails.jpql | JpqlQuery
```
SELECT v FROM PageVersion v JOIN FETCH v.Creator JOIN FETCH v.PageTemplate t JOIN FETCH v.Page p JOIN FETCH p.Creator LEFT JOIN FETCH p.PageTags pt LEFT JOIN FETCH pt.Tag LEFT JOIN FETCH v.OpenGraphImageAsset oga LEFT JOIN FETCH oga.Creator WHERE t.IsArchived = false AND v.PageId = :id ORDER BY CASE WHEN v.WorkFlowStatusId = :draftWorkFlowStatusId THEN 1 ELSE 0 END DESC, CASE WHEN v.WorkFlowStatusId = :publishedWorkFlowStatusId THEN 1 ELSE 0 END DESC, v.CreateDate DESC
```

FILE: getPageDirectoryAccessDetailsByPageDirectoryId.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getPageDirectoryAccessDetailsByPageDirectoryId {
    public static TypedQuery<PageDirectory> getPageDirectoryAccessDetailsByPageDirectoryId(EntityManager em, int PageDirectoryId) {
        String jpql = "SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules WHERE d.PageDirectoryId = :PageDirectoryId";
        return em.createQuery(jpql, PageDirectory.class)
                .setParameter("PageDirectoryId", PageDirectoryId);
    }
}
```

FILE: getPageDirectoryAccessDetailsByPageDirectoryId.jpql | JpqlQuery
```
SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules WHERE d.PageDirectoryId = :PageDirectoryId
```

FILE: getInheritedPageDirectoryAccessRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getInheritedPageDirectoryAccessRules {
    public static TypedQuery<PageDirectoryClosure> getInheritedPageDirectoryAccessRules(EntityManager em, int DescendantPageDirectoryId) {
        String jpql = "SELECT DISTINCT c FROM PageDirectoryClosure c JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules LEFT JOIN FETCH a.PageDirectoryPath WHERE c.DescendantPageDirectoryId = :DescendantPageDirectoryId AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC";
        return em.createQuery(jpql, PageDirectoryClosure.class)
                .setParameter("DescendantPageDirectoryId", DescendantPageDirectoryId);
    }
}
```

FILE: getInheritedPageDirectoryAccessRules.jpql | JpqlQuery
```
SELECT DISTINCT c FROM PageDirectoryClosure c JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules LEFT JOIN FETCH a.PageDirectoryPath WHERE c.DescendantPageDirectoryId = :DescendantPageDirectoryId AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC
```

FILE: getPageDirectoryEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.Collection;
import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class getPageDirectoryEntityMicroSummariesByIdRange {
    public static Query getPageDirectoryEntityMicroSummariesByIdRange(EntityManager em, Collection<Integer> PageDirectoryIds) {
        String jpql = "SELECT d.PageDirectoryId, COALESCE(d.Name, d.UrlPath) FROM PageDirectory d WHERE d.PageDirectoryId IN :PageDirectoryIds";
        return em.createQuery(jpql)
                .setParameter("PageDirectoryIds", PageDirectoryIds);
    }
}
```

FILE: getPageDirectoryEntityMicroSummariesByIdRange.jpql | JpqlQuery
```
SELECT d.PageDirectoryId, COALESCE(d.Name, d.UrlPath) FROM PageDirectory d WHERE d.PageDirectoryId IN :PageDirectoryIds
```

FILE: getPageDirectoryTree.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class getPageDirectoryTree {
    public static Query getPageDirectoryTree(EntityManager em) {
        String jpql = "SELECT d, c, COUNT(p) FROM PageDirectory d JOIN d.Creator c LEFT JOIN d.Pages p GROUP BY d, c";
        return em.createQuery(jpql);
    }
}
```

FILE: getPageDirectoryTree.jpql | JpqlQuery
```
SELECT d, c, COUNT(p) FROM PageDirectory d JOIN d.Creator c LEFT JOIN d.Pages p GROUP BY d, c
```

FILE: getActivePageVersionBlocks.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getActivePageVersionBlocks {
    public static TypedQuery<PageVersionBlock> getActivePageVersionBlocks(EntityManager em, int PageVersionId) {
        String jpql = "SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId = :PageVersionId";
        return em.createQuery(jpql, PageVersionBlock.class)
                .setParameter("PageVersionId", PageVersionId);
    }
}
```

FILE: getActivePageVersionBlocks.jpql | JpqlQuery
```
SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId = :PageVersionId
```

FILE: getPageRegionsByPageVersionId.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class getPageRegionsByPageVersionId {
    public static Query getPageRegionsByPageVersionId(EntityManager em, int PageVersionId) {
        String jpql = "SELECT r.PageTemplateRegionId, r.Name FROM PageVersion v JOIN v.PageTemplate t JOIN t.PageTemplateRegions r WHERE t.IsArchived = false AND v.PageVersionId = :PageVersionId AND r.IsCustomEntityRegion = false ORDER BY r.UpdateDate";
        return em.createQuery(jpql)
                .setParameter("PageVersionId", PageVersionId);
    }
}
```

FILE: getPageRegionsByPageVersionId.jpql | JpqlQuery
```
SELECT r.PageTemplateRegionId, r.Name FROM PageVersion v JOIN v.PageTemplate t JOIN t.PageTemplateRegions r WHERE t.IsArchived = false AND v.PageVersionId = :PageVersionId AND r.IsCustomEntityRegion = false ORDER BY r.UpdateDate
```

FILE: getSpecificPageVersionForRender.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getSpecificPageVersionForRender {
    public static TypedQuery<PageVersion> getSpecificPageVersionForRender(EntityManager em, int PageId, int PageVersionId) {
        String jpql = "SELECT DISTINCT v FROM PageVersion v JOIN FETCH v.Page LEFT JOIN FETCH v.OpenGraphImageAsset JOIN FETCH v.PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions WHERE t.IsArchived = false AND v.PageId = :PageId AND v.PageVersionId = :PageVersionId";
        return em.createQuery(jpql, PageVersion.class)
                .setParameter("PageId", PageId)
                .setParameter("PageVersionId", PageVersionId)
                .setMaxResults(1);
    }
}
```

FILE: getSpecificPageVersionForRender.jpql | JpqlQuery
```
SELECT DISTINCT v FROM PageVersion v JOIN FETCH v.Page LEFT JOIN FETCH v.OpenGraphImageAsset JOIN FETCH v.PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions WHERE t.IsArchived = false AND v.PageId = :PageId AND v.PageVersionId = :PageVersionId
```

FILE: getPageRenderBlocks.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getPageRenderBlocks {
    public static TypedQuery<PageVersionBlock> getPageRenderBlocks(EntityManager em, int PageVersionId) {
        String jpql = "SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId = :PageVersionId";
        return em.createQuery(jpql, PageVersionBlock.class)
                .setParameter("PageVersionId", PageVersionId);
    }
}
```

FILE: getPageRenderBlocks.jpql | JpqlQuery
```
SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId = :PageVersionId
```

FILE: getActivePageVersionBlocksForVersions.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.Collection;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getActivePageVersionBlocksForVersions {
    public static TypedQuery<PageVersionBlock> getActivePageVersionBlocksForVersions(EntityManager em, Collection<Integer> PageVersionIds) {
        String jpql = "SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId IN :PageVersionIds";
        return em.createQuery(jpql, PageVersionBlock.class)
                .setParameter("PageVersionIds", PageVersionIds);
    }
}
```

FILE: getActivePageVersionBlocksForVersions.jpql | JpqlQuery
```
SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId IN :PageVersionIds
```

FILE: getSpecificPageVersionForSummary.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getSpecificPageVersionForSummary {
    public static TypedQuery<PageVersion> getSpecificPageVersionForSummary(EntityManager em, int PageId, int PageVersionId) {
        String jpql = "SELECT v FROM PageVersion v LEFT JOIN FETCH v.OpenGraphImageAsset WHERE v.PageTemplate.IsArchived = false AND v.PageId = :PageId AND v.PageVersionId = :PageVersionId";
        return em.createQuery(jpql, PageVersion.class)
                .setParameter("PageId", PageId)
                .setParameter("PageVersionId", PageVersionId)
                .setMaxResults(1);
    }
}
```

FILE: getSpecificPageVersionForSummary.jpql | JpqlQuery
```
SELECT v FROM PageVersion v LEFT JOIN FETCH v.OpenGraphImageAsset WHERE v.PageTemplate.IsArchived = false AND v.PageId = :PageId AND v.PageVersionId = :PageVersionId
```

FILE: getAllPagesWithAccessRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getAllPagesWithAccessRules {
    public static TypedQuery<Page> getAllPagesWithAccessRules(EntityManager em) {
        String jpql = "SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules";
        return em.createQuery(jpql, Page.class);
    }
}
```

FILE: getAllPagesWithAccessRules.jpql | JpqlQuery
```
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules
```

FILE: getPageVersionRouteRows.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class getPageVersionRouteRows {
    public static Query getPageVersionRouteRows(EntityManager em) {
        String jpql = "SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId FROM PageVersion v WHERE v.PageTemplate.IsArchived = false";
        return em.createQuery(jpql);
    }
}
```

FILE: getPageVersionRouteRows.jpql | JpqlQuery
```
SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId FROM PageVersion v WHERE v.PageTemplate.IsArchived = false
```

FILE: getPageTemplateRegionFlags.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class getPageTemplateRegionFlags {
    public static Query getPageTemplateRegionFlags(EntityManager em) {
        String jpql = "SELECT t.PageTemplateId, r.IsCustomEntityRegion FROM PageTemplate t LEFT JOIN t.PageTemplateRegions r WHERE t.IsArchived = false";
        return em.createQuery(jpql);
    }
}
```

FILE: getPageTemplateRegionFlags.jpql | JpqlQuery
```
SELECT t.PageTemplateId, r.IsCustomEntityRegion FROM PageTemplate t LEFT JOIN t.PageTemplateRegions r WHERE t.IsArchived = false
```

FILE: getPageAccessRulesOrdered.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getPageAccessRulesOrdered {
    public static TypedQuery<PageAccessRule> getPageAccessRulesOrdered(EntityManager em) {
        String jpql = "SELECT r FROM PageAccessRule r ORDER BY r.UserAreaCode, r.RoleId";
        return em.createQuery(jpql, PageAccessRule.class);
    }
}
```

FILE: getPageAccessRulesOrdered.jpql | JpqlQuery
```
SELECT r FROM PageAccessRule r ORDER BY r.UserAreaCode, r.RoleId
```

FILE: getLatestPagesByIdRange.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.Collection;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getLatestPagesByIdRange {
    public static TypedQuery<Page> getLatestPagesByIdRange(EntityManager em, short publishStatusQueryId, Collection<Integer> PageIds) {
        String jpql = "SELECT pg FROM PagePublishStatusQuery q JOIN q.Page pg JOIN FETCH pg.Creator WHERE q.PublishStatusQueryId = :publishStatusQueryId AND q.PageVersion.PageTemplate.IsArchived = false AND q.PageId IN :PageIds";
        return em.createQuery(jpql, Page.class)
                .setParameter("publishStatusQueryId", publishStatusQueryId)
                .setParameter("PageIds", PageIds);
    }
}
```

FILE: getLatestPagesByIdRange.jpql | JpqlQuery
```
SELECT pg FROM PagePublishStatusQuery q JOIN q.Page pg JOIN FETCH pg.Creator WHERE q.PublishStatusQueryId = :publishStatusQueryId AND q.PageVersion.PageTemplate.IsArchived = false AND q.PageId IN :PageIds
```

FILE: getPageTemplateDetailsById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getPageTemplateDetailsById {
    public static TypedQuery<PageTemplate> getPageTemplateDetailsById(EntityManager em, int PageTemplateId) {
        String jpql = "SELECT DISTINCT t FROM PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions WHERE t.PageTemplateId = :PageTemplateId";
        return em.createQuery(jpql, PageTemplate.class)
                .setParameter("PageTemplateId", PageTemplateId);
    }
}
```

FILE: getPageTemplateDetailsById.jpql | JpqlQuery
```
SELECT DISTINCT t FROM PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions WHERE t.PageTemplateId = :PageTemplateId
```

FILE: getPageVersionBlockEntityMicroSummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.Collection;
import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class getPageVersionBlockEntityMicroSummaries {
    public static Query getPageVersionBlockEntityMicroSummaries(EntityManager em, Collection<Integer> PageVersionBlockIds) {
        String jpql = "SELECT b.PageVersionBlockId, v.PageId, v.Title, COUNT(q) FROM PageVersionBlock b JOIN b.PageVersion v LEFT JOIN v.PagePublishStatusQueries q WHERE b.PageBlockType.IsArchived = false AND b.PageVersionBlockId IN :PageVersionBlockIds GROUP BY b.PageVersionBlockId, v.PageId, v.Title";
        return em.createQuery(jpql)
                .setParameter("PageVersionBlockIds", PageVersionBlockIds);
    }
}
```

FILE: getPageVersionBlockEntityMicroSummaries.jpql | JpqlQuery
```
SELECT b.PageVersionBlockId, v.PageId, v.Title, COUNT(q) FROM PageVersionBlock b JOIN b.PageVersion v LEFT JOIN v.PagePublishStatusQueries q WHERE b.PageBlockType.IsArchived = false AND b.PageVersionBlockId IN :PageVersionBlockIds GROUP BY b.PageVersionBlockId, v.PageId, v.Title
```

FILE: getPageVersionBlockForRender.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class getPageVersionBlockForRender {
    public static Query getPageVersionBlockForRender(EntityManager em, int PageVersionBlockId) {
        String jpql = "SELECT b, b.PageBlockType.FileName FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionBlockId = :PageVersionBlockId";
        return em.createQuery(jpql)
                .setParameter("PageVersionBlockId", PageVersionBlockId);
    }
}
```

FILE: getPageVersionBlockForRender.jpql | JpqlQuery
```
SELECT b, b.PageBlockType.FileName FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionBlockId = :PageVersionBlockId
```

FILE: getOrderedPageVersionBlockIds.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getOrderedPageVersionBlockIds {
    public static TypedQuery<Integer> getOrderedPageVersionBlockIds(EntityManager em, int PageVersionId, int PageTemplateRegionId) {
        String jpql = "SELECT b.PageVersionBlockId FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId = :PageVersionId AND b.PageTemplateRegionId = :PageTemplateRegionId ORDER BY b.Ordering";
        return em.createQuery(jpql, Integer.class)
                .setParameter("PageVersionId", PageVersionId)
                .setParameter("PageTemplateRegionId", PageTemplateRegionId);
    }
}
```

FILE: getOrderedPageVersionBlockIds.jpql | JpqlQuery
```
SELECT b.PageVersionBlockId FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId = :PageVersionId AND b.PageTemplateRegionId = :PageTemplateRegionId ORDER BY b.Ordering
```

FILE: getPageVersionEntityMicroSummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.Collection;
import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class getPageVersionEntityMicroSummaries {
    public static Query getPageVersionEntityMicroSummaries(EntityManager em, Collection<Integer> PageVersionIds) {
        String jpql = "SELECT v.PageVersionId, v.PageId, v.Title, COUNT(q) FROM PageVersion v LEFT JOIN v.PagePublishStatusQueries q WHERE v.PageVersionId IN :PageVersionIds GROUP BY v.PageVersionId, v.PageId, v.Title";
        return em.createQuery(jpql)
                .setParameter("PageVersionIds", PageVersionIds);
    }
}
```

FILE: getPageVersionEntityMicroSummaries.jpql | JpqlQuery
```
SELECT v.PageVersionId, v.PageId, v.Title, COUNT(q) FROM PageVersion v LEFT JOIN v.PagePublishStatusQueries q WHERE v.PageVersionId IN :PageVersionIds GROUP BY v.PageVersionId, v.PageId, v.Title
```

FILE: getPageVersionSummariesByPageId.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getPageVersionSummariesByPageId {
    public static TypedQuery<PageVersion> getPageVersionSummariesByPageId(EntityManager em, int PageId, int draftWorkFlowStatusId) {
        String jpql = "SELECT v FROM PageVersion v JOIN FETCH v.Creator JOIN FETCH v.PageTemplate t LEFT JOIN FETCH v.OpenGraphImageAsset WHERE t.IsArchived = false AND v.PageId = :PageId ORDER BY CASE WHEN v.WorkFlowStatusId = :draftWorkFlowStatusId THEN 1 ELSE 0 END DESC, v.CreateDate DESC";
        return em.createQuery(jpql, PageVersion.class)
                .setParameter("PageId", PageId)
                .setParameter("draftWorkFlowStatusId", draftWorkFlowStatusId);
    }
}
```

FILE: getPageVersionSummariesByPageId.jpql | JpqlQuery
```
SELECT v FROM PageVersion v JOIN FETCH v.Creator JOIN FETCH v.PageTemplate t LEFT JOIN FETCH v.OpenGraphImageAsset WHERE t.IsArchived = false AND v.PageId = :PageId ORDER BY CASE WHEN v.WorkFlowStatusId = :draftWorkFlowStatusId THEN 1 ELSE 0 END DESC, v.CreateDate DESC
```

FILE: getRoleCodes.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class getRoleCodes {
    public static Query getRoleCodes(EntityManager em) {
        String jpql = "SELECT r.RoleCode, r.RoleId FROM Role r WHERE r.RoleCode IS NOT NULL";
        return em.createQuery(jpql);
    }
}
```

FILE: getRoleCodes.jpql | JpqlQuery
```
SELECT r.RoleCode, r.RoleId FROM Role r WHERE r.RoleCode IS NOT NULL
```

FILE: getUpdateCurrentUserCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class getUpdateCurrentUserCommandById {
    public static Query getUpdateCurrentUserCommandById(EntityManager em, int UserId) {
        String jpql = "SELECT u.Email, u.FirstName, u.LastName FROM User u WHERE u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UserId = :UserId";
        return em.createQuery(jpql)
                .setParameter("UserId", UserId);
    }
}
```

FILE: getUpdateCurrentUserCommandById.jpql | JpqlQuery
```
SELECT u.Email, u.FirstName, u.LastName FROM User u WHERE u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UserId = :UserId
```

FILE: getUpdatePageAccessRuleSetCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getUpdatePageAccessRuleSetCommandById {
    public static TypedQuery<Page> getUpdatePageAccessRuleSetCommandById(EntityManager em, int Id) {
        String jpql = "SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :Id";
        return em.createQuery(jpql, Page.class)
                .setParameter("Id", Id);
    }
}
```

FILE: getUpdatePageAccessRuleSetCommandById.jpql | JpqlQuery
```
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :Id
```

FILE: getUpdatePageCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getUpdatePageCommandById {
    public static TypedQuery<Page> getUpdatePageCommandById(EntityManager em, int Id) {
        String jpql = "SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.PageTags pt LEFT JOIN FETCH pt.Tag WHERE p.PageId = :Id";
        return em.createQuery(jpql, Page.class)
                .setParameter("Id", Id);
    }
}
```

FILE: getUpdatePageCommandById.jpql | JpqlQuery
```
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.PageTags pt LEFT JOIN FETCH pt.Tag WHERE p.PageId = :Id
```

FILE: getUpdatePageDirectoryAccessRuleSetCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getUpdatePageDirectoryAccessRuleSetCommandById {
    public static TypedQuery<PageDirectory> getUpdatePageDirectoryAccessRuleSetCommandById(EntityManager em, int Id) {
        String jpql = "SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules WHERE d.PageDirectoryId = :Id";
        return em.createQuery(jpql, PageDirectory.class)
                .setParameter("Id", Id);
    }
}
```

FILE: getUpdatePageDirectoryAccessRuleSetCommandById.jpql | JpqlQuery
```
SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules WHERE d.PageDirectoryId = :Id
```

FILE: getUpdatePageDirectoryCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getUpdatePageDirectoryCommandById {
    public static TypedQuery<PageDirectory> getUpdatePageDirectoryCommandById(EntityManager em, int Id) {
        String jpql = "SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :Id";
        return em.createQuery(jpql, PageDirectory.class)
                .setParameter("Id", Id);
    }
}
```

FILE: getUpdatePageDirectoryCommandById.jpql | JpqlQuery
```
SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :Id
```

FILE: getUpdatePageDraftVersionCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class getUpdatePageDraftVersionCommandById {
    public static Query getUpdatePageDraftVersionCommandById(EntityManager em, int Id, int draftWorkFlowStatusId) {
        String jpql = "SELECT v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, v.PageId, v.ExcludeFromSitemap, v.Title FROM PageVersion v WHERE v.PageTemplate.IsArchived = false AND v.PageId = :Id AND v.WorkFlowStatusId = :draftWorkFlowStatusId";
        return em.createQuery(jpql)
                .setParameter("Id", Id)
                .setParameter("draftWorkFlowStatusId", draftWorkFlowStatusId);
    }
}
```

FILE: getUpdatePageDraftVersionCommandById.jpql | JpqlQuery
```
SELECT v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, v.PageId, v.ExcludeFromSitemap, v.Title FROM PageVersion v WHERE v.PageTemplate.IsArchived = false AND v.PageId = :Id AND v.WorkFlowStatusId = :draftWorkFlowStatusId
```

FILE: getUpdatePageVersionBlockCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class getUpdatePageVersionBlockCommandById {
    public static Query getUpdatePageVersionBlockCommandById(EntityManager em, int Id) {
        String jpql = "SELECT b, b.PageBlockType.FileName FROM PageVersionBlock b WHERE b.PageVersionBlockId = :Id";
        return em.createQuery(jpql)
                .setParameter("Id", Id);
    }
}
```

FILE: getUpdatePageVersionBlockCommandById.jpql | JpqlQuery
```
SELECT b, b.PageBlockType.FileName FROM PageVersionBlock b WHERE b.PageVersionBlockId = :Id
```

FILE: getUpdateUserCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getUpdateUserCommandById {
    public static TypedQuery<User> getUpdateUserCommandById(EntityManager em, int Id) {
        String jpql = "SELECT u FROM User u WHERE u.DeletedDate IS NULL AND u.IsSystemAccount = false AND u.UserId = :Id";
        return em.createQuery(jpql, User.class)
                .setParameter("Id", Id);
    }
}
```

FILE: getUpdateUserCommandById.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.DeletedDate IS NULL AND u.IsSystemAccount = false AND u.UserId = :Id
```

FILE: getUserDetailsById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getUserDetailsById {
    public static TypedQuery<User> getUserDetailsById(EntityManager em, int UserId) {
        String jpql = "SELECT u FROM User u LEFT JOIN FETCH u.Creator JOIN FETCH u.Role WHERE u.UserId = :UserId";
        return em.createQuery(jpql, User.class)
                .setParameter("UserId", UserId);
    }
}
```

FILE: getUserDetailsById.jpql | JpqlQuery
```
SELECT u FROM User u LEFT JOIN FETCH u.Creator JOIN FETCH u.Role WHERE u.UserId = :UserId
```

FILE: getUserMicroSummaryByEmail.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getUserMicroSummaryByEmail {
    public static TypedQuery<User> getUserMicroSummaryByEmail(EntityManager em, String UserAreaCode, String Email) {
        String jpql = "SELECT u FROM User u WHERE u.UserAreaCode = :UserAreaCode AND u.Email = :Email";
        return em.createQuery(jpql, User.class)
                .setParameter("UserAreaCode", UserAreaCode)
                .setParameter("Email", Email);
    }
}
```

FILE: getUserMicroSummaryByEmail.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserAreaCode = :UserAreaCode AND u.Email = :Email
```

FILE: getUserMicroSummaryById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getUserMicroSummaryById {
    public static TypedQuery<User> getUserMicroSummaryById(EntityManager em, int UserId) {
        String jpql = "SELECT u FROM User u WHERE u.UserId = :UserId";
        return em.createQuery(jpql, User.class)
                .setParameter("UserId", UserId);
    }
}
```

FILE: getUserMicroSummaryById.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserId = :UserId
```

FILE: getUserMicroSummaryByUsername.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getUserMicroSummaryByUsername {
    public static TypedQuery<User> getUserMicroSummaryByUsername(EntityManager em, String UserAreaCode, String UniqueUsername) {
        String jpql = "SELECT u FROM User u WHERE u.UserAreaCode = :UserAreaCode AND u.UniqueUsername = :UniqueUsername";
        return em.createQuery(jpql, User.class)
                .setParameter("UserAreaCode", UserAreaCode)
                .setParameter("UniqueUsername", UniqueUsername);
    }
}
```

FILE: getUserMicroSummaryByUsername.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserAreaCode = :UserAreaCode AND u.UniqueUsername = :UniqueUsername
```

FILE: getUserSummaryById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getUserSummaryById {
    public static TypedQuery<User> getUserSummaryById(EntityManager em, int UserId) {
        String jpql = "SELECT u FROM User u JOIN FETCH u.Role LEFT JOIN FETCH u.Creator WHERE u.UserId = :UserId";
        return em.createQuery(jpql, User.class)
                .setParameter("UserId", UserId);
    }
}
```

FILE: getUserSummaryById.jpql | JpqlQuery
```
SELECT u FROM User u JOIN FETCH u.Role LEFT JOIN FETCH u.Creator WHERE u.UserId = :UserId
```

FILE: getUserEmailForVerification.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class getUserEmailForVerification {
    public static Query getUserEmailForVerification(EntityManager em, int UserId) {
        String jpql = "SELECT u.Email FROM User u WHERE u.UserId = :UserId";
        return em.createQuery(jpql)
                .setParameter("UserId", UserId);
    }
}
```

FILE: getUserEmailForVerification.jpql | JpqlQuery
```
SELECT u.Email FROM User u WHERE u.UserId = :UserId
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package is Cofoundry.Domain.Data for all classes