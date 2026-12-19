FILE: User.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "User", schema = "{{schema}}")
public class User {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int UserId;
    private String FirstName;
    private String LastName;
    private String DisplayName;
    private String Email;
    private String UniqueEmail;
    private String Username;
    private String UniqueUsername;
    private String Password;
    private String SecurityStamp;
    private LocalDateTime CreateDate;
    private LocalDateTime LastPasswordChangeDate;
    private LocalDateTime PreviousSignInDate;
    private LocalDateTime LastSignInDate;
    private LocalDateTime AccountVerifiedDate;
    private LocalDateTime DeletedDate;
    private LocalDateTime DeactivatedDate;
    private boolean RequirePasswordChange;
    private Integer CreatorId;
    private int RoleId;
    private String UserAreaCode;
    private Integer PasswordHashVersion;
    private Boolean IsSystemAccount;
    private Integer EmailDomainId;
    @ManyToOne
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User Creator;
    @ManyToOne
    @JoinColumn(name = "RoleId", referencedColumnName = "RoleId", insertable = false, updatable = false)
    private Role Role;

    public int getUserId() { return UserId; }
    public void setUserId(int UserId) { this.UserId = UserId; }
    public String getFirstName() { return FirstName; }
    public void setFirstName(String FirstName) { this.FirstName = FirstName; }
    public String getLastName() { return LastName; }
    public void setLastName(String LastName) { this.LastName = LastName; }
    public String getDisplayName() { return DisplayName; }
    public void setDisplayName(String DisplayName) { this.DisplayName = DisplayName; }
    public String getEmail() { return Email; }
    public void setEmail(String Email) { this.Email = Email; }
    public String getUniqueEmail() { return UniqueEmail; }
    public void setUniqueEmail(String UniqueEmail) { this.UniqueEmail = UniqueEmail; }
    public String getUsername() { return Username; }
    public void setUsername(String Username) { this.Username = Username; }
    public String getUniqueUsername() { return UniqueUsername; }
    public void setUniqueUsername(String UniqueUsername) { this.UniqueUsername = UniqueUsername; }
    public String getPassword() { return Password; }
    public void setPassword(String Password) { this.Password = Password; }
    public String getSecurityStamp() { return SecurityStamp; }
    public void setSecurityStamp(String SecurityStamp) { this.SecurityStamp = SecurityStamp; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public LocalDateTime getLastPasswordChangeDate() { return LastPasswordChangeDate; }
    public void setLastPasswordChangeDate(LocalDateTime LastPasswordChangeDate) { this.LastPasswordChangeDate = LastPasswordChangeDate; }
    public LocalDateTime getPreviousSignInDate() { return PreviousSignInDate; }
    public void setPreviousSignInDate(LocalDateTime PreviousSignInDate) { this.PreviousSignInDate = PreviousSignInDate; }
    public LocalDateTime getLastSignInDate() { return LastSignInDate; }
    public void setLastSignInDate(LocalDateTime LastSignInDate) { this.LastSignInDate = LastSignInDate; }
    public LocalDateTime getAccountVerifiedDate() { return AccountVerifiedDate; }
    public void setAccountVerifiedDate(LocalDateTime AccountVerifiedDate) { this.AccountVerifiedDate = AccountVerifiedDate; }
    public LocalDateTime getDeletedDate() { return DeletedDate; }
    public void setDeletedDate(LocalDateTime DeletedDate) { this.DeletedDate = DeletedDate; }
    public LocalDateTime getDeactivatedDate() { return DeactivatedDate; }
    public void setDeactivatedDate(LocalDateTime DeactivatedDate) { this.DeactivatedDate = DeactivatedDate; }
    public boolean isRequirePasswordChange() { return RequirePasswordChange; }
    public void setRequirePasswordChange(boolean RequirePasswordChange) { this.RequirePasswordChange = RequirePasswordChange; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer CreatorId) { this.CreatorId = CreatorId; }
    public int getRoleId() { return RoleId; }
    public void setRoleId(int RoleId) { this.RoleId = RoleId; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public Integer getPasswordHashVersion() { return PasswordHashVersion; }
    public void setPasswordHashVersion(Integer PasswordHashVersion) { this.PasswordHashVersion = PasswordHashVersion; }
    public Boolean getIsSystemAccount() { return IsSystemAccount; }
    public void setIsSystemAccount(Boolean IsSystemAccount) { this.IsSystemAccount = IsSystemAccount; }
    public Integer getEmailDomainId() { return EmailDomainId; }
    public void setEmailDomainId(Integer EmailDomainId) { this.EmailDomainId = EmailDomainId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public Role getRole() { return Role; }
    public void setRole(Role Role) { this.Role = Role; }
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
    private String UserAreaCode;
    private String Name;

    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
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
    private int RoleId;
    private String Title;
    private String RoleCode;
    private String UserAreaCode;

    public int getRoleId() { return RoleId; }
    public void setRoleId(int RoleId) { this.RoleId = RoleId; }
    public String getTitle() { return Title; }
    public void setTitle(String Title) { this.Title = Title; }
    public String getRoleCode() { return RoleCode; }
    public void setRoleCode(String RoleCode) { this.RoleCode = RoleCode; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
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
    private int PermissionId;
    private String EntityDefinitionCode;
    private String PermissionCode;

    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int PermissionId) { this.PermissionId = PermissionId; }
    public String getEntityDefinitionCode() { return EntityDefinitionCode; }
    public void setEntityDefinitionCode(String EntityDefinitionCode) { this.EntityDefinitionCode = EntityDefinitionCode; }
    public String getPermissionCode() { return PermissionCode; }
    public void setPermissionCode(String PermissionCode) { this.PermissionCode = PermissionCode; }
}
```

FILE: RolePermission.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;

@Entity
@Table(name = "RolePermission", schema = "{{schema}}")
@IdClass(RolePermission.Key.class)
public class RolePermission {
    @Id
    private int RoleId;
    @Id
    private int PermissionId;

    public int getRoleId() { return RoleId; }
    public void setRoleId(int RoleId) { this.RoleId = RoleId; }
    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int PermissionId) { this.PermissionId = PermissionId; }

    public static class Key implements Serializable {
        public int RoleId;
        public int PermissionId;
        public Key() {}
        @Override public boolean equals(Object o) { return o instanceof Key k && k.RoleId == RoleId && k.PermissionId == PermissionId; }
        @Override public int hashCode() { return 31 * RoleId + PermissionId; }
    }
}
```

FILE: EmailDomain.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "EmailDomain", schema = "{{schema}}")
public class EmailDomain {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int EmailDomainId;
    private String Name;
    private byte[] NameHash;
    private LocalDateTime CreateDate;

    public int getEmailDomainId() { return EmailDomainId; }
    public void setEmailDomainId(int EmailDomainId) { this.EmailDomainId = EmailDomainId; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public byte[] getNameHash() { return NameHash; }
    public void setNameHash(byte[] NameHash) { this.NameHash = NameHash; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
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
    private int LocaleId;
    private Integer ParentLocaleId;
    private String IETFLanguageTag;
    private String LocaleName;
    private boolean IsActive;

    public int getLocaleId() { return LocaleId; }
    public void setLocaleId(int LocaleId) { this.LocaleId = LocaleId; }
    public Integer getParentLocaleId() { return ParentLocaleId; }
    public void setParentLocaleId(Integer ParentLocaleId) { this.ParentLocaleId = ParentLocaleId; }
    public String getIETFLanguageTag() { return IETFLanguageTag; }
    public void setIETFLanguageTag(String IETFLanguageTag) { this.IETFLanguageTag = IETFLanguageTag; }
    public String getLocaleName() { return LocaleName; }
    public void setLocaleName(String LocaleName) { this.LocaleName = LocaleName; }
    public boolean getIsActive() { return IsActive; }
    public void setIsActive(boolean IsActive) { this.IsActive = IsActive; }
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
    private int TagId;
    private String TagText;
    private LocalDateTime CreateDate;

    public int getTagId() { return TagId; }
    public void setTagId(int TagId) { this.TagId = TagId; }
    public String getTagText() { return TagText; }
    public void setTagText(String TagText) { this.TagText = TagText; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
}
```

FILE: ImageAsset.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "ImageAsset", schema = "{{schema}}")
public class ImageAsset {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int ImageAssetId;
    private String FileName;
    private int WidthInPixels;
    private int HeightInPixels;
    private String FileExtension;
    private long FileSizeInBytes;
    private LocalDateTime CreateDate;
    private int CreatorId;
    private LocalDateTime UpdateDate;
    @Column(name = "ImageCropAnchorLocationId")
    private Integer DefaultAnchorLocation;
    private int UpdaterId;
    private String Title;
    private LocalDateTime FileUpdateDate;
    private String FileNameOnDisk;
    private String VerificationToken;
    @ManyToOne
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User Creator;

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public String getFileName() { return FileName; }
    public void setFileName(String FileName) { this.FileName = FileName; }
    public int getWidthInPixels() { return WidthInPixels; }
    public void setWidthInPixels(int WidthInPixels) { this.WidthInPixels = WidthInPixels; }
    public int getHeightInPixels() { return HeightInPixels; }
    public void setHeightInPixels(int HeightInPixels) { this.HeightInPixels = HeightInPixels; }
    public String getFileExtension() { return FileExtension; }
    public void setFileExtension(String FileExtension) { this.FileExtension = FileExtension; }
    public long getFileSizeInBytes() { return FileSizeInBytes; }
    public void setFileSizeInBytes(long FileSizeInBytes) { this.FileSizeInBytes = FileSizeInBytes; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
    public Integer getDefaultAnchorLocation() { return DefaultAnchorLocation; }
    public void setDefaultAnchorLocation(Integer DefaultAnchorLocation) { this.DefaultAnchorLocation = DefaultAnchorLocation; }
    public int getUpdaterId() { return UpdaterId; }
    public void setUpdaterId(int UpdaterId) { this.UpdaterId = UpdaterId; }
    public String getTitle() { return Title; }
    public void setTitle(String Title) { this.Title = Title; }
    public LocalDateTime getFileUpdateDate() { return FileUpdateDate; }
    public void setFileUpdateDate(LocalDateTime FileUpdateDate) { this.FileUpdateDate = FileUpdateDate; }
    public String getFileNameOnDisk() { return FileNameOnDisk; }
    public void setFileNameOnDisk(String FileNameOnDisk) { this.FileNameOnDisk = FileNameOnDisk; }
    public String getVerificationToken() { return VerificationToken; }
    public void setVerificationToken(String VerificationToken) { this.VerificationToken = VerificationToken; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: ImageAssetTag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;
import java.time.LocalDateTime;

@Entity
@Table(name = "ImageAssetTag", schema = "{{schema}}")
@IdClass(ImageAssetTag.Key.class)
public class ImageAssetTag {
    @Id
    private int ImageAssetId;
    @Id
    private int TagId;
    private LocalDateTime CreateDate;
    private int CreatorId;

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public int getTagId() { return TagId; }
    public void setTagId(int TagId) { this.TagId = TagId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }

    public static class Key implements Serializable {
        public int ImageAssetId;
        public int TagId;
        public Key() {}
        @Override public boolean equals(Object o) { return o instanceof Key k && k.ImageAssetId == ImageAssetId && k.TagId == TagId; }
        @Override public int hashCode() { return 31 * ImageAssetId + TagId; }
    }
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
    private int ImageAssetGroupId;
    private String GroupName;
    private Integer ParentImageAssetGroupId;
    private LocalDateTime CreateDate;
    private int CreatorId;

    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int ImageAssetGroupId) { this.ImageAssetGroupId = ImageAssetGroupId; }
    public String getGroupName() { return GroupName; }
    public void setGroupName(String GroupName) { this.GroupName = GroupName; }
    public Integer getParentImageAssetGroupId() { return ParentImageAssetGroupId; }
    public void setParentImageAssetGroupId(Integer ParentImageAssetGroupId) { this.ParentImageAssetGroupId = ParentImageAssetGroupId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
}
```

FILE: ImageAssetGroupItem.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;
import java.time.LocalDateTime;

@Entity
@Table(name = "ImageAssetGroupItem", schema = "{{schema}}")
@IdClass(ImageAssetGroupItem.Key.class)
public class ImageAssetGroupItem {
    @Id
    private int ImageAssetId;
    @Id
    private int ImageAssetGroupId;
    private int CreatorId;
    private LocalDateTime CreateDate;
    private int Ordering;

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int ImageAssetGroupId) { this.ImageAssetGroupId = ImageAssetGroupId; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getOrdering() { return Ordering; }
    public void setOrdering(int Ordering) { this.Ordering = Ordering; }

    public static class Key implements Serializable {
        public int ImageAssetId;
        public int ImageAssetGroupId;
        public Key() {}
        @Override public boolean equals(Object o) { return o instanceof Key k && k.ImageAssetId == ImageAssetId && k.ImageAssetGroupId == ImageAssetGroupId; }
        @Override public int hashCode() { return 31 * ImageAssetId + ImageAssetGroupId; }
    }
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
    private int PageDirectoryId;
    private Integer ParentPageDirectoryId;
    private String Name;
    private String UrlPath;
    private Integer AccessRuleViolationActionId;
    private String UserAreaCodeForSignInRedirect;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User Creator;
    @OneToMany(mappedBy = "PageDirectory")
    private List<PageDirectoryAccessRule> AccessRules = new ArrayList<>();
    @OneToMany(mappedBy = "PageDirectory")
    private List<PageDirectoryLocale> PageDirectoryLocales = new ArrayList<>();
    @OneToMany(mappedBy = "PageDirectory")
    private List<Page> Pages = new ArrayList<>();

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public Integer getParentPageDirectoryId() { return ParentPageDirectoryId; }
    public void setParentPageDirectoryId(Integer ParentPageDirectoryId) { this.ParentPageDirectoryId = ParentPageDirectoryId; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String UrlPath) { this.UrlPath = UrlPath; }
    public Integer getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(Integer AccessRuleViolationActionId) { this.AccessRuleViolationActionId = AccessRuleViolationActionId; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String UserAreaCodeForSignInRedirect) { this.UserAreaCodeForSignInRedirect = UserAreaCodeForSignInRedirect; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public List<PageDirectoryAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(List<PageDirectoryAccessRule> AccessRules) { this.AccessRules = AccessRules; }
    public List<PageDirectoryLocale> getPageDirectoryLocales() { return PageDirectoryLocales; }
    public void setPageDirectoryLocales(List<PageDirectoryLocale> PageDirectoryLocales) { this.PageDirectoryLocales = PageDirectoryLocales; }
    public List<Page> getPages() { return Pages; }
    public void setPages(List<Page> Pages) { this.Pages = Pages; }
}
```

FILE: PageDirectoryClosure.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;

@Entity
@Table(name = "PageDirectoryClosure", schema = "{{schema}}")
@IdClass(PageDirectoryClosure.Key.class)
public class PageDirectoryClosure {
    @Id
    private int AncestorPageDirectoryId;
    @Id
    private int DescendantPageDirectoryId;
    private int Distance;
    @ManyToOne
    @JoinColumn(name = "AncestorPageDirectoryId", referencedColumnName = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory AncestorPageDirectory;

    public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int AncestorPageDirectoryId) { this.AncestorPageDirectoryId = AncestorPageDirectoryId; }
    public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int DescendantPageDirectoryId) { this.DescendantPageDirectoryId = DescendantPageDirectoryId; }
    public int getDistance() { return Distance; }
    public void setDistance(int Distance) { this.Distance = Distance; }
    public PageDirectory getAncestorPageDirectory() { return AncestorPageDirectory; }
    public void setAncestorPageDirectory(PageDirectory AncestorPageDirectory) { this.AncestorPageDirectory = AncestorPageDirectory; }

    public static class Key implements Serializable {
        public int AncestorPageDirectoryId;
        public int DescendantPageDirectoryId;
        public Key() {}
        @Override public boolean equals(Object o) { return o instanceof Key k && k.AncestorPageDirectoryId == AncestorPageDirectoryId && k.DescendantPageDirectoryId == DescendantPageDirectoryId; }
        @Override public int hashCode() { return 31 * AncestorPageDirectoryId + DescendantPageDirectoryId; }
    }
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
    private int PageDirectoryId;
    private String FullUrlPath;
    private int Depth;

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public String getFullUrlPath() { return FullUrlPath; }
    public void setFullUrlPath(String FullUrlPath) { this.FullUrlPath = FullUrlPath; }
    public int getDepth() { return Depth; }
    public void setDepth(int Depth) { this.Depth = Depth; }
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
    private int PageDirectoryLocaleId;
    private int PageDirectoryId;
    private int LocaleId;
    private String UrlPath;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne
    @JoinColumn(name = "PageDirectoryId", referencedColumnName = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    public int getPageDirectoryLocaleId() { return PageDirectoryLocaleId; }
    public void setPageDirectoryLocaleId(int PageDirectoryLocaleId) { this.PageDirectoryLocaleId = PageDirectoryLocaleId; }
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public int getLocaleId() { return LocaleId; }
    public void setLocaleId(int LocaleId) { this.LocaleId = LocaleId; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String UrlPath) { this.UrlPath = UrlPath; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory PageDirectory) { this.PageDirectory = PageDirectory; }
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
    private int PageDirectoryAccessRuleId;
    private int PageDirectoryId;
    private String UserAreaCode;
    private Integer RoleId;
    private int CreatorId;
    private LocalDateTime CreateDate;
    @ManyToOne
    @JoinColumn(name = "PageDirectoryId", referencedColumnName = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    public int getPageDirectoryAccessRuleId() { return PageDirectoryAccessRuleId; }
    public void setPageDirectoryAccessRuleId(int PageDirectoryAccessRuleId) { this.PageDirectoryAccessRuleId = PageDirectoryAccessRuleId; }
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer RoleId) { this.RoleId = RoleId; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory PageDirectory) { this.PageDirectory = PageDirectory; }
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
    private int PageTemplateId;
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
    @OneToMany(mappedBy = "PageTemplate")
    private List<PageTemplateRegion> PageTemplateRegions = new ArrayList<>();

    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int PageTemplateId) { this.PageTemplateId = PageTemplateId; }
    public String getFileName() { return FileName; }
    public void setFileName(String FileName) { this.FileName = FileName; }
    public String getDescription() { return Description; }
    public void setDescription(String Description) { this.Description = Description; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public String getFullPath() { return FullPath; }
    public void setFullPath(String FullPath) { this.FullPath = FullPath; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String CustomEntityDefinitionCode) { this.CustomEntityDefinitionCode = CustomEntityDefinitionCode; }
    public String getCustomEntityModelType() { return CustomEntityModelType; }
    public void setCustomEntityModelType(String CustomEntityModelType) { this.CustomEntityModelType = CustomEntityModelType; }
    public int getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(int PageTypeId) { this.PageTypeId = PageTypeId; }
    public boolean getIsArchived() { return IsArchived; }
    public void setIsArchived(boolean IsArchived) { this.IsArchived = IsArchived; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
    public List<PageTemplateRegion> getPageTemplateRegions() { return PageTemplateRegions; }
    public void setPageTemplateRegions(List<PageTemplateRegion> PageTemplateRegions) { this.PageTemplateRegions = PageTemplateRegions; }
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
    private int PageTemplateRegionId;
    private int PageTemplateId;
    private String Name;
    private boolean IsCustomEntityRegion;
    private LocalDateTime CreateDate;
    private LocalDateTime UpdateDate;
    @ManyToOne
    @JoinColumn(name = "PageTemplateId", referencedColumnName = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate PageTemplate;

    public int getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(int PageTemplateRegionId) { this.PageTemplateRegionId = PageTemplateRegionId; }
    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int PageTemplateId) { this.PageTemplateId = PageTemplateId; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public boolean getIsCustomEntityRegion() { return IsCustomEntityRegion; }
    public void setIsCustomEntityRegion(boolean IsCustomEntityRegion) { this.IsCustomEntityRegion = IsCustomEntityRegion; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
    public PageTemplate getPageTemplate() { return PageTemplate; }
    public void setPageTemplate(PageTemplate PageTemplate) { this.PageTemplate = PageTemplate; }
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
    private int PageBlockTypeId;
    private String Name;
    private String Description;
    private String FileName;
    private boolean IsArchived;
    private LocalDateTime CreateDate;
    private LocalDateTime UpdateDate;
    @OneToMany(mappedBy = "PageBlockType")
    private List<PageBlockTypeTemplate> PageBlockTemplates = new ArrayList<>();

    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int PageBlockTypeId) { this.PageBlockTypeId = PageBlockTypeId; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public String getDescription() { return Description; }
    public void setDescription(String Description) { this.Description = Description; }
    public String getFileName() { return FileName; }
    public void setFileName(String FileName) { this.FileName = FileName; }
    public boolean getIsArchived() { return IsArchived; }
    public void setIsArchived(boolean IsArchived) { this.IsArchived = IsArchived; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
    public List<PageBlockTypeTemplate> getPageBlockTemplates() { return PageBlockTemplates; }
    public void setPageBlockTemplates(List<PageBlockTypeTemplate> PageBlockTemplates) { this.PageBlockTemplates = PageBlockTemplates; }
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
    private int PageBlockTypeTemplateId;
    private int PageBlockTypeId;
    private String Name;
    private String FileName;
    private LocalDateTime CreateDate;
    private String Description;
    @ManyToOne
    @JoinColumn(name = "PageBlockTypeId", referencedColumnName = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType PageBlockType;

    public int getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(int PageBlockTypeTemplateId) { this.PageBlockTypeTemplateId = PageBlockTypeTemplateId; }
    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int PageBlockTypeId) { this.PageBlockTypeId = PageBlockTypeId; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public String getFileName() { return FileName; }
    public void setFileName(String FileName) { this.FileName = FileName; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public String getDescription() { return Description; }
    public void setDescription(String Description) { this.Description = Description; }
    public PageBlockType getPageBlockType() { return PageBlockType; }
    public void setPageBlockType(PageBlockType PageBlockType) { this.PageBlockType = PageBlockType; }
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
    private int PageId;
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
    @ManyToOne
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User Creator;
    @ManyToOne
    @JoinColumn(name = "PageDirectoryId", referencedColumnName = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;
    @OneToMany(mappedBy = "Page")
    private List<PageAccessRule> AccessRules = new ArrayList<>();
    @OneToMany(mappedBy = "Page")
    private List<PageTag> PageTags = new ArrayList<>();

    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public Integer getLocaleId() { return LocaleId; }
    public void setLocaleId(Integer LocaleId) { this.LocaleId = LocaleId; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String UrlPath) { this.UrlPath = UrlPath; }
    public int getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(int PageTypeId) { this.PageTypeId = PageTypeId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String CustomEntityDefinitionCode) { this.CustomEntityDefinitionCode = CustomEntityDefinitionCode; }
    public String getPublishStatusCode() { return PublishStatusCode; }
    public void setPublishStatusCode(String PublishStatusCode) { this.PublishStatusCode = PublishStatusCode; }
    public LocalDateTime getPublishDate() { return PublishDate; }
    public void setPublishDate(LocalDateTime PublishDate) { this.PublishDate = PublishDate; }
    public int getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int AccessRuleViolationActionId) { this.AccessRuleViolationActionId = AccessRuleViolationActionId; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String UserAreaCodeForSignInRedirect) { this.UserAreaCodeForSignInRedirect = UserAreaCodeForSignInRedirect; }
    public LocalDateTime getLastPublishDate() { return LastPublishDate; }
    public void setLastPublishDate(LocalDateTime LastPublishDate) { this.LastPublishDate = LastPublishDate; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory PageDirectory) { this.PageDirectory = PageDirectory; }
    public List<PageAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(List<PageAccessRule> AccessRules) { this.AccessRules = AccessRules; }
    public List<PageTag> getPageTags() { return PageTags; }
    public void setPageTags(List<PageTag> PageTags) { this.PageTags = PageTags; }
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
    private int PageAccessRuleId;
    private int PageId;
    private String UserAreaCode;
    private Integer RoleId;
    private int CreatorId;
    private LocalDateTime CreateDate;
    @ManyToOne
    @JoinColumn(name = "PageId", referencedColumnName = "PageId", insertable = false, updatable = false)
    private Page Page;

    public int getPageAccessRuleId() { return PageAccessRuleId; }
    public void setPageAccessRuleId(int PageAccessRuleId) { this.PageAccessRuleId = PageAccessRuleId; }
    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer RoleId) { this.RoleId = RoleId; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public Page getPage() { return Page; }
    public void setPage(Page Page) { this.Page = Page; }
}
```

FILE: PageTag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageTag", schema = "{{schema}}")
@IdClass(PageTag.Key.class)
public class PageTag {
    @Id
    private int PageId;
    @Id
    private int TagId;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne
    @JoinColumn(name = "PageId", referencedColumnName = "PageId", insertable = false, updatable = false)
    private Page Page;
    @ManyToOne
    @JoinColumn(name = "TagId", referencedColumnName = "TagId", insertable = false, updatable = false)
    private Tag Tag;

    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public int getTagId() { return TagId; }
    public void setTagId(int TagId) { this.TagId = TagId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public Page getPage() { return Page; }
    public void setPage(Page Page) { this.Page = Page; }
    public Tag getTag() { return Tag; }
    public void setTag(Tag Tag) { this.Tag = Tag; }

    public static class Key implements Serializable {
        public int PageId;
        public int TagId;
        public Key() {}
        @Override public boolean equals(Object o) { return o instanceof Key k && k.PageId == PageId && k.TagId == TagId; }
        @Override public int hashCode() { return 31 * PageId + TagId; }
    }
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
    private int PageGroupId;
    private String GroupName;
    @Column(name = "ParentPageGroupId")
    private Integer ParentGroupId;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User Creator;
    @OneToMany(mappedBy = "PageGroup")
    private List<PageGroupItem> PageGroupItems = new ArrayList<>();

    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int PageGroupId) { this.PageGroupId = PageGroupId; }
    public String getGroupName() { return GroupName; }
    public void setGroupName(String GroupName) { this.GroupName = GroupName; }
    public Integer getParentGroupId() { return ParentGroupId; }
    public void setParentGroupId(Integer ParentGroupId) { this.ParentGroupId = ParentGroupId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public List<PageGroupItem> getPageGroupItems() { return PageGroupItems; }
    public void setPageGroupItems(List<PageGroupItem> PageGroupItems) { this.PageGroupItems = PageGroupItems; }
}
```

FILE: PageGroupItem.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageGroupItem", schema = "{{schema}}")
@IdClass(PageGroupItem.Key.class)
public class PageGroupItem {
    @Id
    private int PageId;
    @Id
    private int PageGroupId;
    private int Ordering;
    private int CreatorId;
    private LocalDateTime CreateDate;
    @ManyToOne
    @JoinColumn(name = "PageGroupId", referencedColumnName = "PageGroupId", insertable = false, updatable = false)
    private PageGroup PageGroup;

    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int PageGroupId) { this.PageGroupId = PageGroupId; }
    public int getOrdering() { return Ordering; }
    public void setOrdering(int Ordering) { this.Ordering = Ordering; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public PageGroup getPageGroup() { return PageGroup; }
    public void setPageGroup(PageGroup PageGroup) { this.PageGroup = PageGroup; }

    public static class Key implements Serializable {
        public int PageId;
        public int PageGroupId;
        public Key() {}
        @Override public boolean equals(Object o) { return o instanceof Key k && k.PageId == PageId && k.PageGroupId == PageGroupId; }
        @Override public int hashCode() { return 31 * PageId + PageGroupId; }
    }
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
    private int PageVersionId;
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
    @ManyToOne
    @JoinColumn(name = "PageId", referencedColumnName = "PageId", insertable = false, updatable = false)
    private Page Page;
    @ManyToOne
    @JoinColumn(name = "PageTemplateId", referencedColumnName = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate PageTemplate;
    @ManyToOne
    @JoinColumn(name = "OpenGraphImageId", referencedColumnName = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset OpenGraphImageAsset;
    @ManyToOne
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User Creator;

    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int PageVersionId) { this.PageVersionId = PageVersionId; }
    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int PageTemplateId) { this.PageTemplateId = PageTemplateId; }
    public String getTitle() { return Title; }
    public void setTitle(String Title) { this.Title = Title; }
    public String getMetaDescription() { return MetaDescription; }
    public void setMetaDescription(String MetaDescription) { this.MetaDescription = MetaDescription; }
    public int getWorkFlowStatusId() { return WorkFlowStatusId; }
    public void setWorkFlowStatusId(int WorkFlowStatusId) { this.WorkFlowStatusId = WorkFlowStatusId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public boolean getExcludeFromSitemap() { return ExcludeFromSitemap; }
    public void setExcludeFromSitemap(boolean ExcludeFromSitemap) { this.ExcludeFromSitemap = ExcludeFromSitemap; }
    public String getOpenGraphTitle() { return OpenGraphTitle; }
    public void setOpenGraphTitle(String OpenGraphTitle) { this.OpenGraphTitle = OpenGraphTitle; }
    public String getOpenGraphDescription() { return OpenGraphDescription; }
    public void setOpenGraphDescription(String OpenGraphDescription) { this.OpenGraphDescription = OpenGraphDescription; }
    public Integer getOpenGraphImageId() { return OpenGraphImageId; }
    public void setOpenGraphImageId(Integer OpenGraphImageId) { this.OpenGraphImageId = OpenGraphImageId; }
    public int getDisplayVersion() { return DisplayVersion; }
    public void setDisplayVersion(int DisplayVersion) { this.DisplayVersion = DisplayVersion; }
    public Page getPage() { return Page; }
    public void setPage(Page Page) { this.Page = Page; }
    public PageTemplate getPageTemplate() { return PageTemplate; }
    public void setPageTemplate(PageTemplate PageTemplate) { this.PageTemplate = PageTemplate; }
    public ImageAsset getOpenGraphImageAsset() { return OpenGraphImageAsset; }
    public void setOpenGraphImageAsset(ImageAsset OpenGraphImageAsset) { this.OpenGraphImageAsset = OpenGraphImageAsset; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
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
    private int PageVersionBlockId;
    private int PageVersionId;
    private int PageTemplateRegionId;
    private int PageBlockTypeId;
    private String SerializedData;
    private int Ordering;
    private LocalDateTime CreateDate;
    private int CreatorId;
    private LocalDateTime UpdateDate;
    private Integer PageBlockTypeTemplateId;
    @ManyToOne
    @JoinColumn(name = "PageVersionId", referencedColumnName = "PageVersionId", insertable = false, updatable = false)
    private PageVersion PageVersion;
    @ManyToOne
    @JoinColumn(name = "PageBlockTypeId", referencedColumnName = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType PageBlockType;

    public int getPageVersionBlockId() { return PageVersionBlockId; }
    public void setPageVersionBlockId(int PageVersionBlockId) { this.PageVersionBlockId = PageVersionBlockId; }
    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int PageVersionId) { this.PageVersionId = PageVersionId; }
    public int getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(int PageTemplateRegionId) { this.PageTemplateRegionId = PageTemplateRegionId; }
    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int PageBlockTypeId) { this.PageBlockTypeId = PageBlockTypeId; }
    public String getSerializedData() { return SerializedData; }
    public void setSerializedData(String SerializedData) { this.SerializedData = SerializedData; }
    public int getOrdering() { return Ordering; }
    public void setOrdering(int Ordering) { this.Ordering = Ordering; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
    public Integer getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(Integer PageBlockTypeTemplateId) { this.PageBlockTypeTemplateId = PageBlockTypeTemplateId; }
    public PageVersion getPageVersion() { return PageVersion; }
    public void setPageVersion(PageVersion PageVersion) { this.PageVersion = PageVersion; }
    public PageBlockType getPageBlockType() { return PageBlockType; }
    public void setPageBlockType(PageBlockType PageBlockType) { this.PageBlockType = PageBlockType; }
}
```

FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;

@Entity
@Table(name = "PagePublishStatusQuery", schema = "{{schema}}")
@IdClass(PagePublishStatusQuery.Key.class)
public class PagePublishStatusQuery {
    @Id
    private int PageId;
    @Id
    private short PublishStatusQueryId;
    private int PageVersionId;
    @ManyToOne
    @JoinColumn(name = "PageId", referencedColumnName = "PageId", insertable = false, updatable = false)
    private Page Page;
    @ManyToOne
    @JoinColumn(name = "PageVersionId", referencedColumnName = "PageVersionId", insertable = false, updatable = false)
    private PageVersion PageVersion;

    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public short getPublishStatusQueryId() { return PublishStatusQueryId; }
    public void setPublishStatusQueryId(short PublishStatusQueryId) { this.PublishStatusQueryId = PublishStatusQueryId; }
    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int PageVersionId) { this.PageVersionId = PageVersionId; }
    public Page getPage() { return Page; }
    public void setPage(Page Page) { this.Page = Page; }
    public PageVersion getPageVersion() { return PageVersion; }
    public void setPageVersion(PageVersion PageVersion) { this.PageVersion = PageVersion; }

    public static class Key implements Serializable {
        public int PageId;
        public short PublishStatusQueryId;
        public Key() {}
        @Override public boolean equals(Object o) { return o instanceof Key k && k.PageId == PageId && k.PublishStatusQueryId == PublishStatusQueryId; }
        @Override public int hashCode() { return 31 * PageId + PublishStatusQueryId; }
    }
}
```

FILE: findUserForAuthentication.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UniqueUsername = :uniqueUsername
```

FILE: FindUserForAuthentication.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindUserForAuthentication {
    public static TypedQuery<User> findUserForAuthentication(EntityManager em, String userAreaCode, String uniqueUsername) {
        String jpql = "SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UniqueUsername = :uniqueUsername";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("userAreaCode", userAreaCode);
        query.setParameter("uniqueUsername", uniqueUsername);
        return query;
    }
}
```

FILE: getAllActiveLocales.jpql | JpqlQuery
```
SELECT l FROM Locale l WHERE l.IsActive = true ORDER BY l.LocaleName
```

FILE: GetAllActiveLocales.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllActiveLocales {
    public static TypedQuery<Locale> getAllActiveLocales(EntityManager em) {
        String jpql = "SELECT l FROM Locale l WHERE l.IsActive = true ORDER BY l.LocaleName";
        return em.createQuery(jpql, Locale.class);
    }
}
```

FILE: getAllPageBlockTypeSummaries.jpql | JpqlQuery
```
SELECT DISTINCT p FROM PageBlockType p LEFT JOIN FETCH p.PageBlockTemplates WHERE p.IsArchived = false ORDER BY p.Name
```

FILE: GetAllPageBlockTypeSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageBlockTypeSummaries {
    public static TypedQuery<PageBlockType> getAllPageBlockTypeSummaries(EntityManager em) {
        String jpql = "SELECT DISTINCT p FROM PageBlockType p LEFT JOIN FETCH p.PageBlockTemplates WHERE p.IsArchived = false ORDER BY p.Name";
        return em.createQuery(jpql, PageBlockType.class);
    }
}
```

FILE: getAllPageDirectoryRoutes.jpql | JpqlQuery
```
SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules LEFT JOIN FETCH d.PageDirectoryLocales
```

FILE: GetAllPageDirectoryRoutes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageDirectoryRoutes {
    public static TypedQuery<PageDirectory> getAllPageDirectoryRoutes(EntityManager em) {
        String jpql = "SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules LEFT JOIN FETCH d.PageDirectoryLocales";
        return em.createQuery(jpql, PageDirectory.class);
    }
}
```

FILE: getAllPageGroupMicroSummaries.jpql | JpqlQuery
```
SELECT g.GroupName, g.PageGroupId, g.ParentGroupId FROM PageGroup g ORDER BY g.GroupName
```

FILE: GetAllPageGroupMicroSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupMicroSummaries {
    public static Query getAllPageGroupMicroSummaries(EntityManager em) {
        String jpql = "SELECT g.GroupName, g.PageGroupId, g.ParentGroupId FROM PageGroup g ORDER BY g.GroupName";
        return em.createQuery(jpql);
    }
}
```

FILE: getAllPageGroupSummaries.jpql | JpqlQuery
```
SELECT g, g.Creator, SIZE(g.PageGroupItems) FROM PageGroup g ORDER BY g.GroupName
```

FILE: GetAllPageGroupSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupSummaries {
    public static Query getAllPageGroupSummaries(EntityManager em) {
        String jpql = "SELECT g, g.Creator, SIZE(g.PageGroupItems) FROM PageGroup g ORDER BY g.GroupName";
        return em.createQuery(jpql);
    }
}
```

FILE: getAllPageTemplateMicroSummaries.jpql | JpqlQuery
```
SELECT p FROM PageTemplate p WHERE p.IsArchived = false ORDER BY p.FileName
```

FILE: GetAllPageTemplateMicroSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageTemplateMicroSummaries {
    public static TypedQuery<PageTemplate> getAllPageTemplateMicroSummaries(EntityManager em) {
        String jpql = "SELECT p FROM PageTemplate p WHERE p.IsArchived = false ORDER BY p.FileName";
        return em.createQuery(jpql, PageTemplate.class);
    }
}
```

FILE: getPageAccessRuleSetDetailsByPageId.jpql | JpqlQuery
```
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :pageId
```

FILE: GetPageAccessRuleSetDetailsByPageId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageId {
    public static TypedQuery<Page> getPageAccessRuleSetDetailsByPageId(EntityManager em, int pageId) {
        String jpql = "SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :pageId";
        TypedQuery<Page> query = em.createQuery(jpql, Page.class);
        query.setParameter("pageId", pageId);
        return query;
    }
}
```

FILE: getInheritedRulesForPage.jpql | JpqlQuery
```
SELECT DISTINCT c FROM PageDirectoryClosure c JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules WHERE c.DescendantPageDirectoryId = :pageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC
```

FILE: GetInheritedRulesForPage.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetInheritedRulesForPage {
    public static TypedQuery<PageDirectoryClosure> getInheritedRulesForPage(EntityManager em, int pageDirectoryId) {
        String jpql = "SELECT DISTINCT c FROM PageDirectoryClosure c JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules WHERE c.DescendantPageDirectoryId = :pageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC";
        TypedQuery<PageDirectoryClosure> query = em.createQuery(jpql, PageDirectoryClosure.class);
        query.setParameter("pageDirectoryId", pageDirectoryId);
        return query;
    }
}
```

FILE: getPageDirectoryAccessDetailsByPageDirectoryId.jpql | JpqlQuery
```
SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules WHERE d.PageDirectoryId = :pageDirectoryId
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryId {
    public static TypedQuery<PageDirectory> getPageDirectoryAccessDetailsByPageDirectoryId(EntityManager em, int pageDirectoryId) {
        String jpql = "SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules WHERE d.PageDirectoryId = :pageDirectoryId";
        TypedQuery<PageDirectory> query = em.createQuery(jpql, PageDirectory.class);
        query.setParameter("pageDirectoryId", pageDirectoryId);
        return query;
    }
}
```

FILE: getInheritedRulesForPageDirectory.jpql | JpqlQuery
```
SELECT DISTINCT c FROM PageDirectoryClosure c JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules WHERE c.DescendantPageDirectoryId = :pageDirectoryId AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC
```

FILE: GetInheritedRulesForPageDirectory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetInheritedRulesForPageDirectory {
    public static TypedQuery<PageDirectoryClosure> getInheritedRulesForPageDirectory(EntityManager em, int pageDirectoryId) {
        String jpql = "SELECT DISTINCT c FROM PageDirectoryClosure c JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules WHERE c.DescendantPageDirectoryId = :pageDirectoryId AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC";
        TypedQuery<PageDirectoryClosure> query = em.createQuery(jpql, PageDirectoryClosure.class);
        query.setParameter("pageDirectoryId", pageDirectoryId);
        return query;
    }
}
```

FILE: getPageDirectoryEntityMicroSummariesByIdRange.jpql | JpqlQuery
```
SELECT d.PageDirectoryId, COALESCE(d.Name, d.UrlPath) FROM PageDirectory d WHERE d.PageDirectoryId IN :pageDirectoryIds
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.List;

public class GetPageDirectoryEntityMicroSummariesByIdRange {
    public static Query getPageDirectoryEntityMicroSummariesByIdRange(EntityManager em, List<Integer> pageDirectoryIds) {
        String jpql = "SELECT d.PageDirectoryId, COALESCE(d.Name, d.UrlPath) FROM PageDirectory d WHERE d.PageDirectoryId IN :pageDirectoryIds";
        Query query = em.createQuery(jpql);
        query.setParameter("pageDirectoryIds", pageDirectoryIds);
        return query;
    }
}
```

FILE: getPageDirectoryTree.jpql | JpqlQuery
```
SELECT d, d.Creator, SIZE(d.Pages) FROM PageDirectory d
```

FILE: GetPageDirectoryTree.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageDirectoryTree {
    public static Query getPageDirectoryTree(EntityManager em) {
        String jpql = "SELECT d, d.Creator, SIZE(d.Pages) FROM PageDirectory d";
        return em.createQuery(jpql);
    }
}
```

FILE: getPageVersionBlocksByPageVersionId.jpql | JpqlQuery
```
SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId = :pageVersionId
```

FILE: GetPageVersionBlocksByPageVersionId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionBlocksByPageVersionId {
    public static TypedQuery<PageVersionBlock> getPageVersionBlocksByPageVersionId(EntityManager em, int pageVersionId) {
        String jpql = "SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId = :pageVersionId";
        TypedQuery<PageVersionBlock> query = em.createQuery(jpql, PageVersionBlock.class);
        query.setParameter("pageVersionId", pageVersionId);
        return query;
    }
}
```

FILE: getOrderedPageVersionBlockIds.jpql | JpqlQuery
```
SELECT b.PageVersionBlockId FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId = :pageVersionId AND b.PageTemplateRegionId = :pageTemplateRegionId ORDER BY b.Ordering
```

FILE: GetOrderedPageVersionBlockIds.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrderedPageVersionBlockIds {
    public static TypedQuery<Integer> getOrderedPageVersionBlockIds(EntityManager em, int pageVersionId, int pageTemplateRegionId) {
        String jpql = "SELECT b.PageVersionBlockId FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId = :pageVersionId AND b.PageTemplateRegionId = :pageTemplateRegionId ORDER BY b.Ordering";
        TypedQuery<Integer> query = em.createQuery(jpql, Integer.class);
        query.setParameter("pageVersionId", pageVersionId);
        query.setParameter("pageTemplateRegionId", pageTemplateRegionId);
        return query;
    }
}
```

FILE: getPageVersionBlockRenderDetailsById.jpql | JpqlQuery
```
SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionBlockId = :pageVersionBlockId
```

FILE: GetPageVersionBlockRenderDetailsById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionBlockRenderDetailsById {
    public static TypedQuery<PageVersionBlock> getPageVersionBlockRenderDetailsById(EntityManager em, int pageVersionBlockId) {
        String jpql = "SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionBlockId = :pageVersionBlockId";
        TypedQuery<PageVersionBlock> query = em.createQuery(jpql, PageVersionBlock.class);
        query.setParameter("pageVersionBlockId", pageVersionBlockId);
        return query;
    }
}
```

FILE: getPageVersionBlocksByPageVersionIds.jpql | JpqlQuery
```
SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId IN :pageVersionIds
```

FILE: GetPageVersionBlocksByPageVersionIds.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

public class GetPageVersionBlocksByPageVersionIds {
    public static TypedQuery<PageVersionBlock> getPageVersionBlocksByPageVersionIds(EntityManager em, List<Integer> pageVersionIds) {
        String jpql = "SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId IN :pageVersionIds";
        TypedQuery<PageVersionBlock> query = em.createQuery(jpql, PageVersionBlock.class);
        query.setParameter("pageVersionIds", pageVersionIds);
        return query;
    }
}
```

FILE: getPageVersionForPageDetails.jpql | JpqlQuery
```
SELECT v FROM PageVersion v JOIN FETCH v.Creator JOIN FETCH v.PageTemplate t JOIN FETCH v.Page p JOIN FETCH p.Creator LEFT JOIN FETCH p.PageTags pt LEFT JOIN FETCH pt.Tag LEFT JOIN FETCH v.OpenGraphImageAsset WHERE t.IsArchived = false AND v.PageId = :pageId ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, CASE WHEN v.WorkFlowStatusId = 2 THEN 1 ELSE 0 END DESC, v.CreateDate DESC
```

FILE: GetPageVersionForPageDetails.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionForPageDetails {
    public static TypedQuery<PageVersion> getPageVersionForPageDetails(EntityManager em, int pageId) {
        String jpql = "SELECT v FROM PageVersion v JOIN FETCH v.Creator JOIN FETCH v.PageTemplate t JOIN FETCH v.Page p JOIN FETCH p.Creator LEFT JOIN FETCH p.PageTags pt LEFT JOIN FETCH pt.Tag LEFT JOIN FETCH v.OpenGraphImageAsset WHERE t.IsArchived = false AND v.PageId = :pageId ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, CASE WHEN v.WorkFlowStatusId = 2 THEN 1 ELSE 0 END DESC, v.CreateDate DESC";
        TypedQuery<PageVersion> query = em.createQuery(jpql, PageVersion.class);
        query.setParameter("pageId", pageId);
        return query;
    }
}
```

FILE: getPageRenderDetailsSpecificVersion.jpql | JpqlQuery
```
SELECT DISTINCT v FROM PageVersion v JOIN FETCH v.Page JOIN FETCH v.PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions LEFT JOIN FETCH v.OpenGraphImageAsset WHERE t.IsArchived = false AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsSpecificVersion.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsSpecificVersion {
    public static TypedQuery<PageVersion> getPageRenderDetailsSpecificVersion(EntityManager em, int pageId, int pageVersionId) {
        String jpql = "SELECT DISTINCT v FROM PageVersion v JOIN FETCH v.Page JOIN FETCH v.PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions LEFT JOIN FETCH v.OpenGraphImageAsset WHERE t.IsArchived = false AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId";
        TypedQuery<PageVersion> query = em.createQuery(jpql, PageVersion.class);
        query.setParameter("pageId", pageId);
        query.setParameter("pageVersionId", pageVersionId);
        return query;
    }
}
```

FILE: getPageRenderSummarySpecificVersion.jpql | JpqlQuery
```
SELECT v FROM PageVersion v LEFT JOIN FETCH v.OpenGraphImageAsset WHERE v.PageTemplate.IsArchived = false AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId
```

FILE: GetPageRenderSummarySpecificVersion.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderSummarySpecificVersion {
    public static TypedQuery<PageVersion> getPageRenderSummarySpecificVersion(EntityManager em, int pageId, int pageVersionId) {
        String jpql = "SELECT v FROM PageVersion v LEFT JOIN FETCH v.OpenGraphImageAsset WHERE v.PageTemplate.IsArchived = false AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId";
        TypedQuery<PageVersion> query = em.createQuery(jpql, PageVersion.class);
        query.setParameter("pageId", pageId);
        query.setParameter("pageVersionId", pageVersionId);
        return query;
    }
}
```

FILE: getPageSummariesByIdRange.jpql | JpqlQuery
```
SELECT p FROM PagePublishStatusQuery q JOIN q.Page p JOIN FETCH p.Creator WHERE q.PublishStatusQueryId = 1 AND q.PageVersion.PageTemplate.IsArchived = false AND p.PageId IN :pageIds
```

FILE: GetPageSummariesByIdRange.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

public class GetPageSummariesByIdRange {
    public static TypedQuery<Page> getPageSummariesByIdRange(EntityManager em, List<Integer> pageIds) {
        String jpql = "SELECT p FROM PagePublishStatusQuery q JOIN q.Page p JOIN FETCH p.Creator WHERE q.PublishStatusQueryId = 1 AND q.PageVersion.PageTemplate.IsArchived = false AND p.PageId IN :pageIds";
        TypedQuery<Page> query = em.createQuery(jpql, Page.class);
        query.setParameter("pageIds", pageIds);
        return query;
    }
}
```

FILE: getPageRouteLookupPages.jpql | JpqlQuery
```
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules
```

FILE: GetPageRouteLookupPages.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupPages {
    public static TypedQuery<Page> getPageRouteLookupPages(EntityManager em) {
        String jpql = "SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules";
        return em.createQuery(jpql, Page.class);
    }
}
```

FILE: getPageRouteLookupPageVersions.jpql | JpqlQuery
```
SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId FROM PageVersion v WHERE v.PageTemplate.IsArchived = false
```

FILE: GetPageRouteLookupPageVersions.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupPageVersions {
    public static Query getPageRouteLookupPageVersions(EntityManager em) {
        String jpql = "SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId FROM PageVersion v WHERE v.PageTemplate.IsArchived = false";
        return em.createQuery(jpql);
    }
}
```

FILE: getPageTemplatesForRouteLookup.jpql | JpqlQuery
```
SELECT DISTINCT t FROM PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions WHERE t.IsArchived = false
```

FILE: GetPageTemplatesForRouteLookup.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageTemplatesForRouteLookup {
    public static TypedQuery<PageTemplate> getPageTemplatesForRouteLookup(EntityManager em) {
        String jpql = "SELECT DISTINCT t FROM PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions WHERE t.IsArchived = false";
        return em.createQuery(jpql, PageTemplate.class);
    }
}
```

FILE: getPageAccessRulesInOrder.jpql | JpqlQuery
```
SELECT r FROM PageAccessRule r ORDER BY r.UserAreaCode, r.RoleId
```

FILE: GetPageAccessRulesInOrder.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRulesInOrder {
    public static TypedQuery<PageAccessRule> getPageAccessRulesInOrder(EntityManager em) {
        String jpql = "SELECT r FROM PageAccessRule r ORDER BY r.UserAreaCode, r.RoleId";
        return em.createQuery(jpql, PageAccessRule.class);
    }
}
```

FILE: getPageTemplateDetailsById.jpql | JpqlQuery
```
SELECT DISTINCT t FROM PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions WHERE t.PageTemplateId = :pageTemplateId
```

FILE: GetPageTemplateDetailsById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageTemplateDetailsById {
    public static TypedQuery<PageTemplate> getPageTemplateDetailsById(EntityManager em, int pageTemplateId) {
        String jpql = "SELECT DISTINCT t FROM PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions WHERE t.PageTemplateId = :pageTemplateId";
        TypedQuery<PageTemplate> query = em.createQuery(jpql, PageTemplate.class);
        query.setParameter("pageTemplateId", pageTemplateId);
        return query;
    }
}
```

FILE: getPageVersionEntityMicroSummariesByIdRange.jpql | JpqlQuery
```
SELECT v.PageVersionId, v.PageId, v.Title FROM PageVersion v WHERE v.PageVersionId IN :pageVersionIds
```

FILE: GetPageVersionEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.List;

public class GetPageVersionEntityMicroSummariesByIdRange {
    public static Query getPageVersionEntityMicroSummariesByIdRange(EntityManager em, List<Integer> pageVersionIds) {
        String jpql = "SELECT v.PageVersionId, v.PageId, v.Title FROM PageVersion v WHERE v.PageVersionId IN :pageVersionIds";
        Query query = em.createQuery(jpql);
        query.setParameter("pageVersionIds", pageVersionIds);
        return query;
    }
}
```

FILE: getPageVersionBlockEntityMicroSummariesByIdRange.jpql | JpqlQuery
```
SELECT m.PageVersionBlockId, m.PageVersion.PageId, m.PageVersion.Title FROM PageVersionBlock m WHERE m.PageBlockType.IsArchived = false AND m.PageVersionBlockId IN :pageVersionBlockIds
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.List;

public class GetPageVersionBlockEntityMicroSummariesByIdRange {
    public static Query getPageVersionBlockEntityMicroSummariesByIdRange(EntityManager em, List<Integer> pageVersionBlockIds) {
        String jpql = "SELECT m.PageVersionBlockId, m.PageVersion.PageId, m.PageVersion.Title FROM PageVersionBlock m WHERE m.PageBlockType.IsArchived = false AND m.PageVersionBlockId IN :pageVersionBlockIds";
        Query query = em.createQuery(jpql);
        query.setParameter("pageVersionBlockIds", pageVersionBlockIds);
        return query;
    }
}
```

FILE: getPageVersionSummariesByPageId.jpql | JpqlQuery
```
SELECT v FROM PageVersion v JOIN FETCH v.Creator JOIN FETCH v.PageTemplate t LEFT JOIN FETCH v.OpenGraphImageAsset WHERE t.IsArchived = false AND v.PageId = :pageId ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, v.CreateDate DESC
```

FILE: GetPageVersionSummariesByPageId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionSummariesByPageId {
    public static TypedQuery<PageVersion> getPageVersionSummariesByPageId(EntityManager em, int pageId) {
        String jpql = "SELECT v FROM PageVersion v JOIN FETCH v.Creator JOIN FETCH v.PageTemplate t LEFT JOIN FETCH v.OpenGraphImageAsset WHERE t.IsArchived = false AND v.PageId = :pageId ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, v.CreateDate DESC";
        TypedQuery<PageVersion> query = em.createQuery(jpql, PageVersion.class);
        query.setParameter("pageId", pageId);
        return query;
    }
}
```

FILE: getRolesWithRoleCode.jpql | JpqlQuery
```
SELECT r FROM Role r WHERE r.RoleCode IS NOT NULL
```

FILE: GetRolesWithRoleCode.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetRolesWithRoleCode {
    public static TypedQuery<Role> getRolesWithRoleCode(EntityManager em) {
        String jpql = "SELECT r FROM Role r WHERE r.RoleCode IS NOT NULL";
        return em.createQuery(jpql, Role.class);
    }
}
```

FILE: getUpdateCurrentUserCommandById.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UserId = :userId
```

FILE: GetUpdateCurrentUserCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdateCurrentUserCommandById {
    public static TypedQuery<User> getUpdateCurrentUserCommandById(EntityManager em, int userId) {
        String jpql = "SELECT u FROM User u WHERE u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UserId = :userId";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: getUpdatePageCommandById.jpql | JpqlQuery
```
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.PageTags pt LEFT JOIN FETCH pt.Tag WHERE p.PageId = :pageId
```

FILE: GetUpdatePageCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageCommandById {
    public static TypedQuery<Page> getUpdatePageCommandById(EntityManager em, int pageId) {
        String jpql = "SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.PageTags pt LEFT JOIN FETCH pt.Tag WHERE p.PageId = :pageId";
        TypedQuery<Page> query = em.createQuery(jpql, Page.class);
        query.setParameter("pageId", pageId);
        return query;
    }
}
```

FILE: getUpdatePageDirectoryCommandById.jpql | JpqlQuery
```
SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :pageDirectoryId
```

FILE: GetUpdatePageDirectoryCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryCommandById {
    public static TypedQuery<PageDirectory> getUpdatePageDirectoryCommandById(EntityManager em, int pageDirectoryId) {
        String jpql = "SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :pageDirectoryId";
        TypedQuery<PageDirectory> query = em.createQuery(jpql, PageDirectory.class);
        query.setParameter("pageDirectoryId", pageDirectoryId);
        return query;
    }
}
```

FILE: getUpdatePageDraftVersionCommandById.jpql | JpqlQuery
```
SELECT v FROM PageVersion v JOIN v.PageTemplate t WHERE t.IsArchived = false AND v.PageId = :pageId AND v.WorkFlowStatusId = 1
```

FILE: GetUpdatePageDraftVersionCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDraftVersionCommandById {
    public static TypedQuery<PageVersion> getUpdatePageDraftVersionCommandById(EntityManager em, int pageId) {
        String jpql = "SELECT v FROM PageVersion v JOIN v.PageTemplate t WHERE t.IsArchived = false AND v.PageId = :pageId AND v.WorkFlowStatusId = 1";
        TypedQuery<PageVersion> query = em.createQuery(jpql, PageVersion.class);
        query.setParameter("pageId", pageId);
        return query;
    }
}
```

FILE: getUpdatePageVersionBlockCommandById.jpql | JpqlQuery
```
SELECT b FROM PageVersionBlock b WHERE b.PageVersionBlockId = :pageVersionBlockId
```

FILE: GetUpdatePageVersionBlockCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageVersionBlockCommandById {
    public static TypedQuery<PageVersionBlock> getUpdatePageVersionBlockCommandById(EntityManager em, int pageVersionBlockId) {
        String jpql = "SELECT b FROM PageVersionBlock b WHERE b.PageVersionBlockId = :pageVersionBlockId";
        TypedQuery<PageVersionBlock> query = em.createQuery(jpql, PageVersionBlock.class);
        query.setParameter("pageVersionBlockId", pageVersionBlockId);
        return query;
    }
}
```

FILE: getUpdateUserCommandById.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.DeletedDate IS NULL AND u.IsSystemAccount = false AND u.UserId = :userId
```

FILE: GetUpdateUserCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdateUserCommandById {
    public static TypedQuery<User> getUpdateUserCommandById(EntityManager em, int userId) {
        String jpql = "SELECT u FROM User u WHERE u.DeletedDate IS NULL AND u.IsSystemAccount = false AND u.UserId = :userId";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: getUserSummaryById.jpql | JpqlQuery
```
SELECT u FROM User u LEFT JOIN FETCH u.Creator JOIN FETCH u.Role WHERE u.UserId = :userId
```

FILE: GetUserSummaryById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserSummaryById {
    public static TypedQuery<User> getUserSummaryById(EntityManager em, int userId) {
        String jpql = "SELECT u FROM User u LEFT JOIN FETCH u.Creator JOIN FETCH u.Role WHERE u.UserId = :userId";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: getUserMicroSummaryByEmail.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.Email = :Email
```

FILE: GetUserMicroSummaryByEmail.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByEmail {
    public static TypedQuery<User> getUserMicroSummaryByEmail(EntityManager em, String userAreaCode, String Email) {
        String jpql = "SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.Email = :Email";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("userAreaCode", userAreaCode);
        query.setParameter("Email", Email);
        return query;
    }
}
```

FILE: getUserMicroSummaryById.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserId = :userId
```

FILE: GetUserMicroSummaryById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryById {
    public static TypedQuery<User> getUserMicroSummaryById(EntityManager em, int userId) {
        String jpql = "SELECT u FROM User u WHERE u.UserId = :userId";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: getUserMicroSummaryByUsername.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.UniqueUsername = :Username
```

FILE: GetUserMicroSummaryByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByUsername {
    public static TypedQuery<User> getUserMicroSummaryByUsername(EntityManager em, String userAreaCode, String Username) {
        String jpql = "SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.UniqueUsername = :Username";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("userAreaCode", userAreaCode);
        query.setParameter("Username", Username);
        return query;
    }
}
```

FILE: getUserEmailById.jpql | JpqlQuery
```
SELECT u.Email FROM User u WHERE u.UserId = :userId
```

FILE: GetUserEmailById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserEmailById {
    public static TypedQuery<String> getUserEmailById(EntityManager em, int userId) {
        String jpql = "SELECT u.Email FROM User u WHERE u.UserId = :userId";
        TypedQuery<String> query = em.createQuery(jpql, String.class);
        query.setParameter("userId", userId);
        return query;
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic; exact model version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Not compiled or run; the translation is written from reading the input and the EclipseLink/JPA conventions as I know them.",
    "CofoundryDbContext.cs has no file of its own: EclipseLink has no DbContext. Its DbSets correspond to the 29 entity classes, which the caller must list in its persistence unit (no persistence.xml is produced). The OnModelCreating mappings are replaced by annotations on the entity classes.",
    "The IEntityTypeConfiguration classes (*Map.cs) are not files of their own; their table, column, key, length, relation and trigger settings are expressed as annotations on the entity classes. The IsUtc value conversions and the IsCharType/IsNVarCharMaxType/HasMaxLength settings are not reproduced; string lengths come from the DDL and are not enforced by the mapping.",
    "Property names are kept as in the input (PascalCase fields, getX/setX accessors). Entities use field access, so JPQL refers to the field names.",
    "Tables are named with {{schema}} in every @Table annotation. Columns are named after their fields unless an annotation says otherwise (ImageAsset.DefaultAnchorLocation -> ImageCropAnchorLocationId; PageGroup.ParentGroupId -> ParentPageGroupId, the column named by the excerpt's correction).",
    "Composite keys use @IdClass with a nested public static Key class in the entity file, so no further top-level classes are needed.",
    "Foreign-key navigations are mapped read-only (insertable=false, updatable=false) next to the plain key column only where a translated query or a mappedBy collection needs them. Other navigations of the input (for example Locale.ChildLocales, Role.PageAccessRules, PageTemplate.PageVersions, Page.PageGroupItems, ImageAsset.Updater, PageVersion.PagePublishStatusQueries, Permission.RolePermissions) are not mapped; their columns are mapped.",
    "EmailDomainId in User has no foreign key in the DDL, so no relation is mapped to EmailDomain.",
    "Nullable bit columns are mapped with Boolean (User.IsSystemAccount, its input type being bool). Nullable columns use wrapper types; NOT NULL columns use primitives.",
    "Dates are mapped to java.time.LocalDateTime (datetime2); binary(32) to byte[]; bigint to long; smallint to short; char and nvarchar to String.",
    "Identity columns use GenerationType.IDENTITY; key columns without identity have no generation.",
    "Enum values are not in the input. Assumed: WorkFlowStatus.Draft = 1 and WorkFlowStatus.Published = 2 (used as literals in the ORDER BY and draft filter), and PublishStatusQuery.Latest = 1 (used as a literal in getPageSummariesByIdRange). These must be checked against the project's enums.",
    "Query methods take the source's parameter names. Where the C# handler computes a value before the query (uniquified username, normalized email, the user id from the execution context), the caller must pass the computed value; the parameters are named Username and Email as the source query names them.",
    "FirstOrDefault/SingleOrDefault are not reproduced by setMaxResults(1) or getSingleResult; the caller takes the first row or the single row from the TypedQuery. Paging (ToPagedResultAsync) is not translated; the caller sets first and max results on getPageVersionSummariesByPageId.",
    "Handler-level logic is not translated: dictionary building, the mapping classes, the cache, the permission checks, the EntityNotFound and NotPermitted exceptions, the password verification and rehash, the access rule inheritance mapping, the locale-aware path building, and the CreateFullPath function.",
    "Queries left out, because they depend on C# logic or on a write or a domain call: AuthenticateUserCredentials.ValidateMaxAuthenticationAttempts (a domain query) and RehashPasswordIfNeededAsync (a write); GetPageRegionDetails.GetRegionsAsync (left out by the excerpt itself); GetPageRenderDetails and GetPageRenderSummary non-specific-version paths and GetPageRenderDetailsByIdRange.GetPagesAsync (the filter is chosen at run time by FilterByStatus); GetPageSummariesByIdRange uses Latest only; GetPageDetails' latest-version query is translated, its page route and region calls are not; GetPageTemplateDetails.CountAsync (scalar count, not translated); GetPageVersionBlockRenderDetails' custom template lookup (in memory); GetPageVersionEntityMicroSummaries and GetPageVersionBlockEntityMicroSummaries omit IsPreviousVersion (a count of PagePublishStatusQuery rows, which needs a second query or a CASE expression); GetPageDirectoryEntityMicroSummaries takes EntityDefinitionCode and Name from the repository, not from the database; GetPageRouteLookup's directory list comes from GetAllPageDirectoryRoutes and its locale list from the active locales; GetRoleDetailsByRoleCode fetches the role by id through the repository.",
    "GetUserDetailsById uses the same query as GetUserSummaryById (getUserSummaryById.jpql); GetUpdatePageAccessRuleSetCommandById uses getPageAccessRuleSetDetailsByPageId; GetUpdatePageDirectoryAccessRuleSetCommandById uses getPageDirectoryAccessDetailsByPageDirectoryId; GetPageRegionDetails and GetPageRenderDetailsById use getPageVersionBlocksByPageVersionId; GetPageVersionBlockRenderDetailsById's ordered block id list is getOrderedPageVersionBlockIds.",
    "GetPageRouteLookup's version query returns Object[] rows and the handler builds PageVersionQueryResult objects from them; the handler's private classes are not translated as entities.",
    "GetAllPageGroupMicroSummaries, GetAllPageGroupSummaries and GetPageDirectoryTree return Object[] rows through Query; the projection classes (PageGroupMicroSummary etc.) are not in the input and are not created.",
    "The JPQL relies on EclipseLink accepting these constructs: CASE expressions in ORDER BY (getPageVersionForPageDetails, getPageVersionSummariesByPageId), SIZE(...) in the SELECT list (GetAllPageGroupSummaries, GetPageDirectoryTree), DISTINCT with several LEFT JOIN FETCH collections, an EXISTS subquery in WHERE, and a comparison of a Boolean field with a literal. Not verified against a running EclipseLink.",
    "The JPQL text is written twice, once in the Java method (as a string) and once in the .jpql file; they are identical.",
    "The Java query files are written so that the caller compiles them with the entity classes; they import jakarta.persistence.EntityManager, TypedQuery or Query and java.util.List where a list parameter is used. Entity files import jakarta.persistence.* and the java.time, java.util and java.io types they use.",
    "No native SQL is used, so no SqlQuery file exists.",
    "The schema placeholder {{schema}} is written in every @Table annotation as the input's SQL demands; no schema is written in the JPQL, which uses entity names only."
  ]
}
```