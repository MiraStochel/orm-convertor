FILE: EmailDomain.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Collection;

@Entity
@Table(name = "EmailDomain", schema = "{{schema}}")
public class EmailDomain {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "EmailDomainId")
    private int EmailDomainId;

    @Column(name = "Name", nullable = false, length = 255)
    private String Name;

    @Column(name = "NameHash", nullable = false)
    private byte[] NameHash;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @OneToMany(mappedBy = "EmailDomain")
    private Collection<User> Users = new ArrayList<>();

    public int getEmailDomainId() { return EmailDomainId; }
    public void setEmailDomainId(int EmailDomainId) { this.EmailDomainId = EmailDomainId; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public byte[] getNameHash() { return NameHash; }
    public void setNameHash(byte[] NameHash) { this.NameHash = NameHash; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public Collection<User> getUsers() { return Users; }
    public void setUsers(Collection<User> Users) { this.Users = Users; }
}
```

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
    @Column(name = "UserId")
    private int UserId;

    @Column(name = "FirstName", length = 32)
    private String FirstName;

    @Column(name = "LastName", length = 32)
    private String LastName;

    @Column(name = "DisplayName", length = 150)
    private String DisplayName;

    @Column(name = "Email", length = 150)
    private String Email;

    @Column(name = "UniqueEmail", length = 150)
    private String UniqueEmail;

    @Column(name = "Username", nullable = false, length = 150)
    private String Username;

    @Column(name = "UniqueUsername", nullable = false, length = 150)
    private String UniqueUsername;

    @Column(name = "EmailDomainId")
    private Integer EmailDomainId;

    @ManyToOne
    @JoinColumn(name = "EmailDomainId", insertable = false, updatable = false)
    private EmailDomain EmailDomain;

    @Column(name = "Password")
    private String Password;

    @Column(name = "PasswordHashVersion")
    private Integer PasswordHashVersion;

    @Column(name = "SecurityStamp", nullable = false)
    private String SecurityStamp;

    @Column(name = "DeletedDate")
    private LocalDateTime DeletedDate;

    @Column(name = "DeactivatedDate")
    private LocalDateTime DeactivatedDate;

    @Column(name = "LastPasswordChangeDate", nullable = false)
    private LocalDateTime LastPasswordChangeDate;

    @Column(name = "LastSignInDate")
    private LocalDateTime LastSignInDate;

    @Column(name = "PreviousSignInDate")
    private LocalDateTime PreviousSignInDate;

    @Column(name = "RequirePasswordChange", nullable = false)
    private boolean RequirePasswordChange;

    @Column(name = "RoleId", nullable = false)
    private int RoleId;

    @ManyToOne
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;

    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String UserAreaCode;

    @ManyToOne
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;

    @Column(name = "IsSystemAccount")
    private Boolean IsSystemAccount;

    @Column(name = "AccountVerifiedDate")
    private LocalDateTime AccountVerifiedDate;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private Integer CreatorId;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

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
    public Integer getEmailDomainId() { return EmailDomainId; }
    public void setEmailDomainId(Integer EmailDomainId) { this.EmailDomainId = EmailDomainId; }
    public EmailDomain getEmailDomain() { return EmailDomain; }
    public void setEmailDomain(EmailDomain EmailDomain) { this.EmailDomain = EmailDomain; }
    public String getPassword() { return Password; }
    public void setPassword(String Password) { this.Password = Password; }
    public Integer getPasswordHashVersion() { return PasswordHashVersion; }
    public void setPasswordHashVersion(Integer PasswordHashVersion) { this.PasswordHashVersion = PasswordHashVersion; }
    public String getSecurityStamp() { return SecurityStamp; }
    public void setSecurityStamp(String SecurityStamp) { this.SecurityStamp = SecurityStamp; }
    public LocalDateTime getDeletedDate() { return DeletedDate; }
    public void setDeletedDate(LocalDateTime DeletedDate) { this.DeletedDate = DeletedDate; }
    public LocalDateTime getDeactivatedDate() { return DeactivatedDate; }
    public void setDeactivatedDate(LocalDateTime DeactivatedDate) { this.DeactivatedDate = DeactivatedDate; }
    public LocalDateTime getLastPasswordChangeDate() { return LastPasswordChangeDate; }
    public void setLastPasswordChangeDate(LocalDateTime LastPasswordChangeDate) { this.LastPasswordChangeDate = LastPasswordChangeDate; }
    public LocalDateTime getLastSignInDate() { return LastSignInDate; }
    public void setLastSignInDate(LocalDateTime LastSignInDate) { this.LastSignInDate = LastSignInDate; }
    public LocalDateTime getPreviousSignInDate() { return PreviousSignInDate; }
    public void setPreviousSignInDate(LocalDateTime PreviousSignInDate) { this.PreviousSignInDate = PreviousSignInDate; }
    public boolean isRequirePasswordChange() { return RequirePasswordChange; }
    public void setRequirePasswordChange(boolean RequirePasswordChange) { this.RequirePasswordChange = RequirePasswordChange; }
    public int getRoleId() { return RoleId; }
    public void setRoleId(int RoleId) { this.RoleId = RoleId; }
    public Role getRole() { return Role; }
    public void setRole(Role Role) { this.Role = Role; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea UserArea) { this.UserArea = UserArea; }
    public Boolean getIsSystemAccount() { return IsSystemAccount; }
    public void setIsSystemAccount(Boolean IsSystemAccount) { this.IsSystemAccount = IsSystemAccount; }
    public LocalDateTime getAccountVerifiedDate() { return AccountVerifiedDate; }
    public void setAccountVerifiedDate(LocalDateTime AccountVerifiedDate) { this.AccountVerifiedDate = AccountVerifiedDate; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: UserArea.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.util.ArrayList;
import java.util.Collection;

@Entity
@Table(name = "UserArea", schema = "{{schema}}")
public class UserArea {
    @Id
    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String UserAreaCode;

    @Column(name = "Name", length = 20)
    private String Name;

    @OneToMany(mappedBy = "UserArea")
    private Collection<User> Users = new ArrayList<>();

    @OneToMany(mappedBy = "UserArea")
    private Collection<PageAccessRule> PageAccessRules = new ArrayList<>();

    @OneToMany(mappedBy = "UserArea")
    private Collection<PageDirectoryAccessRule> PageDirectoryAccessRules = new ArrayList<>();

    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public Collection<User> getUsers() { return Users; }
    public void setUsers(Collection<User> Users) { this.Users = Users; }
    public Collection<PageAccessRule> getPageAccessRules() { return PageAccessRules; }
    public void setPageAccessRules(Collection<PageAccessRule> PageAccessRules) { this.PageAccessRules = PageAccessRules; }
    public Collection<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return PageDirectoryAccessRules; }
    public void setPageDirectoryAccessRules(Collection<PageDirectoryAccessRule> PageDirectoryAccessRules) { this.PageDirectoryAccessRules = PageDirectoryAccessRules; }
}
```

FILE: Role.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.util.ArrayList;
import java.util.Collection;

@Entity
@Table(name = "Role", schema = "{{schema}}")
public class Role {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "RoleId")
    private int RoleId;

    @Column(name = "Title", nullable = false, length = 50)
    private String Title;

    @Column(name = "RoleCode", length = 3)
    private String RoleCode;

    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String UserAreaCode;

    @ManyToOne
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;

    @OneToMany(mappedBy = "Role")
    private Collection<RolePermission> RolePermissions = new ArrayList<>();

    @OneToMany(mappedBy = "Role")
    private Collection<PageAccessRule> PageAccessRules = new ArrayList<>();

    @OneToMany(mappedBy = "Role")
    private Collection<PageDirectoryAccessRule> PageDirectoryAccessRules = new ArrayList<>();

    public int getRoleId() { return RoleId; }
    public void setRoleId(int RoleId) { this.RoleId = RoleId; }
    public String getTitle() { return Title; }
    public void setTitle(String Title) { this.Title = Title; }
    public String getRoleCode() { return RoleCode; }
    public void setRoleCode(String RoleCode) { this.RoleCode = RoleCode; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea UserArea) { this.UserArea = UserArea; }
    public Collection<RolePermission> getRolePermissions() { return RolePermissions; }
    public void setRolePermissions(Collection<RolePermission> RolePermissions) { this.RolePermissions = RolePermissions; }
    public Collection<PageAccessRule> getPageAccessRules() { return PageAccessRules; }
    public void setPageAccessRules(Collection<PageAccessRule> PageAccessRules) { this.PageAccessRules = PageAccessRules; }
    public Collection<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return PageDirectoryAccessRules; }
    public void setPageDirectoryAccessRules(Collection<PageDirectoryAccessRule> PageDirectoryAccessRules) { this.PageDirectoryAccessRules = PageDirectoryAccessRules; }
}
```

FILE: Permission.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.util.ArrayList;
import java.util.Collection;

@Entity
@Table(name = "Permission", schema = "{{schema}}")
public class Permission {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PermissionId")
    private int PermissionId;

    @Column(name = "EntityDefinitionCode", length = 6)
    private String EntityDefinitionCode;

    @Column(name = "PermissionCode", nullable = false, length = 6)
    private String PermissionCode;

    @OneToMany(mappedBy = "Permission")
    private Collection<RolePermission> RolePermissions = new ArrayList<>();

    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int PermissionId) { this.PermissionId = PermissionId; }
    public String getEntityDefinitionCode() { return EntityDefinitionCode; }
    public void setEntityDefinitionCode(String EntityDefinitionCode) { this.EntityDefinitionCode = EntityDefinitionCode; }
    public String getPermissionCode() { return PermissionCode; }
    public void setPermissionCode(String PermissionCode) { this.PermissionCode = PermissionCode; }
    public Collection<RolePermission> getRolePermissions() { return RolePermissions; }
    public void setRolePermissions(Collection<RolePermission> RolePermissions) { this.RolePermissions = RolePermissions; }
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
    private int RoleId;

    @Id
    @Column(name = "PermissionId", nullable = false)
    private int PermissionId;

    @ManyToOne
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;

    @ManyToOne
    @JoinColumn(name = "PermissionId", insertable = false, updatable = false)
    private Permission Permission;

    public int getRoleId() { return RoleId; }
    public void setRoleId(int RoleId) { this.RoleId = RoleId; }
    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int PermissionId) { this.PermissionId = PermissionId; }
    public Role getRole() { return Role; }
    public void setRole(Role Role) { this.Role = Role; }
    public Permission getPermission() { return Permission; }
    public void setPermission(Permission Permission) { this.Permission = Permission; }
}
```

FILE: RolePermissionId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class RolePermissionId implements Serializable {
    private int RoleId;
    private int PermissionId;

    public RolePermissionId() {}

    public int getRoleId() { return RoleId; }
    public void setRoleId(int RoleId) { this.RoleId = RoleId; }
    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int PermissionId) { this.PermissionId = PermissionId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof RolePermissionId other)) return false;
        return RoleId == other.RoleId && PermissionId == other.PermissionId;
    }

    @Override
    public int hashCode() { return Objects.hash(RoleId, PermissionId); }
}
```

FILE: Locale.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.util.ArrayList;
import java.util.Collection;

@Entity
@Table(name = "Locale", schema = "{{schema}}")
public class Locale {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "LocaleId")
    private int LocaleId;

    @Column(name = "ParentLocaleId")
    private Integer ParentLocaleId;

    @ManyToOne
    @JoinColumn(name = "ParentLocaleId", insertable = false, updatable = false)
    private Locale ParentLocale;

    @Column(name = "IETFLanguageTag", nullable = false, length = 16)
    private String IETFLanguageTag;

    @Column(name = "LocaleName", nullable = false, length = 64)
    private String LocaleName;

    @Column(name = "IsActive", nullable = false)
    private boolean IsActive;

    @OneToMany(mappedBy = "ParentLocale")
    private Collection<Locale> ChildLocales = new ArrayList<>();

    public int getLocaleId() { return LocaleId; }
    public void setLocaleId(int LocaleId) { this.LocaleId = LocaleId; }
    public Integer getParentLocaleId() { return ParentLocaleId; }
    public void setParentLocaleId(Integer ParentLocaleId) { this.ParentLocaleId = ParentLocaleId; }
    public Locale getParentLocale() { return ParentLocale; }
    public void setParentLocale(Locale ParentLocale) { this.ParentLocale = ParentLocale; }
    public String getIETFLanguageTag() { return IETFLanguageTag; }
    public void setIETFLanguageTag(String IETFLanguageTag) { this.IETFLanguageTag = IETFLanguageTag; }
    public String getLocaleName() { return LocaleName; }
    public void setLocaleName(String LocaleName) { this.LocaleName = LocaleName; }
    public boolean isIsActive() { return IsActive; }
    public void setIsActive(boolean IsActive) { this.IsActive = IsActive; }
    public Collection<Locale> getChildLocales() { return ChildLocales; }
    public void setChildLocales(Collection<Locale> ChildLocales) { this.ChildLocales = ChildLocales; }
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
    private int TagId;

    @Column(name = "TagText", nullable = false, length = 32)
    private String TagText;

    @Column(name = "CreateDate", nullable = false)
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
import java.util.ArrayList;
import java.util.Collection;

@Entity
@Table(name = "ImageAsset", schema = "{{schema}}")
public class ImageAsset {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ImageAssetId")
    private int ImageAssetId;

    @Column(name = "FileName", nullable = false, length = 130)
    private String FileName;

    @Column(name = "FileNameOnDisk", nullable = false, length = 50)
    private String FileNameOnDisk;

    @Column(name = "FileExtension", nullable = false, length = 30)
    private String FileExtension;

    @Column(name = "VerificationToken", nullable = false, length = 6)
    private String VerificationToken;

    @Column(name = "WidthInPixels", nullable = false)
    private int WidthInPixels;

    @Column(name = "HeightInPixels", nullable = false)
    private int HeightInPixels;

    @Column(name = "ImageCropAnchorLocationId")
    private Integer DefaultAnchorLocation;

    @Column(name = "Title", nullable = false, length = 130)
    private String Title;

    @Column(name = "FileSizeInBytes", nullable = false)
    private long FileSizeInBytes;

    @Column(name = "FileUpdateDate", nullable = false)
    private LocalDateTime FileUpdateDate;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

    @Column(name = "UpdaterId", nullable = false)
    private int UpdaterId;

    @ManyToOne
    @JoinColumn(name = "UpdaterId", insertable = false, updatable = false)
    private User Updater;

    @OneToMany(mappedBy = "ImageAsset")
    private Collection<ImageAssetGroupItem> ImageAssetGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "ImageAsset")
    private Collection<ImageAssetTag> ImageAssetTags = new ArrayList<>();

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public String getFileName() { return FileName; }
    public void setFileName(String FileName) { this.FileName = FileName; }
    public String getFileNameOnDisk() { return FileNameOnDisk; }
    public void setFileNameOnDisk(String FileNameOnDisk) { this.FileNameOnDisk = FileNameOnDisk; }
    public String getFileExtension() { return FileExtension; }
    public void setFileExtension(String FileExtension) { this.FileExtension = FileExtension; }
    public String getVerificationToken() { return VerificationToken; }
    public void setVerificationToken(String VerificationToken) { this.VerificationToken = VerificationToken; }
    public int getWidthInPixels() { return WidthInPixels; }
    public void setWidthInPixels(int WidthInPixels) { this.WidthInPixels = WidthInPixels; }
    public int getHeightInPixels() { return HeightInPixels; }
    public void setHeightInPixels(int HeightInPixels) { this.HeightInPixels = HeightInPixels; }
    public Integer getDefaultAnchorLocation() { return DefaultAnchorLocation; }
    public void setDefaultAnchorLocation(Integer DefaultAnchorLocation) { this.DefaultAnchorLocation = DefaultAnchorLocation; }
    public String getTitle() { return Title; }
    public void setTitle(String Title) { this.Title = Title; }
    public long getFileSizeInBytes() { return FileSizeInBytes; }
    public void setFileSizeInBytes(long FileSizeInBytes) { this.FileSizeInBytes = FileSizeInBytes; }
    public LocalDateTime getFileUpdateDate() { return FileUpdateDate; }
    public void setFileUpdateDate(LocalDateTime FileUpdateDate) { this.FileUpdateDate = FileUpdateDate; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
    public int getUpdaterId() { return UpdaterId; }
    public void setUpdaterId(int UpdaterId) { this.UpdaterId = UpdaterId; }
    public User getUpdater() { return Updater; }
    public void setUpdater(User Updater) { this.Updater = Updater; }
    public Collection<ImageAssetGroupItem> getImageAssetGroupItems() { return ImageAssetGroupItems; }
    public void setImageAssetGroupItems(Collection<ImageAssetGroupItem> ImageAssetGroupItems) { this.ImageAssetGroupItems = ImageAssetGroupItems; }
    public Collection<ImageAssetTag> getImageAssetTags() { return ImageAssetTags; }
    public void setImageAssetTags(Collection<ImageAssetTag> ImageAssetTags) { this.ImageAssetTags = ImageAssetTags; }
}
```

FILE: ImageAssetGroup.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Collection;

@Entity
@Table(name = "ImageAssetGroup", schema = "{{schema}}")
public class ImageAssetGroup {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ImageAssetGroupId")
    private int ImageAssetGroupId;

    @Column(name = "GroupName", nullable = false, length = 64)
    private String GroupName;

    @Column(name = "ParentImageAssetGroupId")
    private Integer ParentImageAssetGroupId;

    @ManyToOne
    @JoinColumn(name = "ParentImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup ParentImageAssetGroup;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "ImageAssetGroup")
    private Collection<ImageAssetGroupItem> ImageAssetGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "ParentImageAssetGroup")
    private Collection<ImageAssetGroup> ChildImageAssetGroups = new ArrayList<>();

    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int ImageAssetGroupId) { this.ImageAssetGroupId = ImageAssetGroupId; }
    public String getGroupName() { return GroupName; }
    public void setGroupName(String GroupName) { this.GroupName = GroupName; }
    public Integer getParentImageAssetGroupId() { return ParentImageAssetGroupId; }
    public void setParentImageAssetGroupId(Integer ParentImageAssetGroupId) { this.ParentImageAssetGroupId = ParentImageAssetGroupId; }
    public ImageAssetGroup getParentImageAssetGroup() { return ParentImageAssetGroup; }
    public void setParentImageAssetGroup(ImageAssetGroup ParentImageAssetGroup) { this.ParentImageAssetGroup = ParentImageAssetGroup; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public Collection<ImageAssetGroupItem> getImageAssetGroupItems() { return ImageAssetGroupItems; }
    public void setImageAssetGroupItems(Collection<ImageAssetGroupItem> ImageAssetGroupItems) { this.ImageAssetGroupItems = ImageAssetGroupItems; }
    public Collection<ImageAssetGroup> getChildImageAssetGroups() { return ChildImageAssetGroups; }
    public void setChildImageAssetGroups(Collection<ImageAssetGroup> ChildImageAssetGroups) { this.ChildImageAssetGroups = ChildImageAssetGroups; }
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
    private int ImageAssetId;

    @Id
    @Column(name = "ImageAssetGroupId", nullable = false)
    private int ImageAssetGroupId;

    @ManyToOne
    @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset ImageAsset;

    @ManyToOne
    @JoinColumn(name = "ImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup ImageAssetGroup;

    @Column(name = "Ordering", nullable = false)
    private int Ordering;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int ImageAssetGroupId) { this.ImageAssetGroupId = ImageAssetGroupId; }
    public ImageAsset getImageAsset() { return ImageAsset; }
    public void setImageAsset(ImageAsset ImageAsset) { this.ImageAsset = ImageAsset; }
    public ImageAssetGroup getImageAssetGroup() { return ImageAssetGroup; }
    public void setImageAssetGroup(ImageAssetGroup ImageAssetGroup) { this.ImageAssetGroup = ImageAssetGroup; }
    public int getOrdering() { return Ordering; }
    public void setOrdering(int Ordering) { this.Ordering = Ordering; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: ImageAssetGroupItemId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ImageAssetGroupItemId implements Serializable {
    private int ImageAssetId;
    private int ImageAssetGroupId;

    public ImageAssetGroupItemId() {}

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int ImageAssetGroupId) { this.ImageAssetGroupId = ImageAssetGroupId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ImageAssetGroupItemId other)) return false;
        return ImageAssetId == other.ImageAssetId && ImageAssetGroupId == other.ImageAssetGroupId;
    }

    @Override
    public int hashCode() { return Objects.hash(ImageAssetId, ImageAssetGroupId); }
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
    private int ImageAssetId;

    @Id
    @Column(name = "TagId", nullable = false)
    private int TagId;

    @ManyToOne
    @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset ImageAsset;

    @ManyToOne
    @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag Tag;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public int getTagId() { return TagId; }
    public void setTagId(int TagId) { this.TagId = TagId; }
    public ImageAsset getImageAsset() { return ImageAsset; }
    public void setImageAsset(ImageAsset ImageAsset) { this.ImageAsset = ImageAsset; }
    public Tag getTag() { return Tag; }
    public void setTag(Tag Tag) { this.Tag = Tag; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: ImageAssetTagId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ImageAssetTagId implements Serializable {
    private int ImageAssetId;
    private int TagId;

    public ImageAssetTagId() {}

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public int getTagId() { return TagId; }
    public void setTagId(int TagId) { this.TagId = TagId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ImageAssetTagId other)) return false;
        return ImageAssetId == other.ImageAssetId && TagId == other.TagId;
    }

    @Override
    public int hashCode() { return Objects.hash(ImageAssetId, TagId); }
}
```

FILE: PageDirectory.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Collection;

@Entity
@Table(name = "PageDirectory", schema = "{{schema}}")
public class PageDirectory {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryId")
    private int PageDirectoryId;

    @Column(name = "ParentPageDirectoryId")
    private Integer ParentPageDirectoryId;

    @ManyToOne
    @JoinColumn(name = "ParentPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory ParentPageDirectory;

    @Column(name = "Name", length = 200)
    private String Name;

    @Column(name = "UrlPath", nullable = false, length = 200)
    private String UrlPath;

    @Column(name = "AccessRuleViolationActionId")
    private Integer AccessRuleViolationActionId;

    @Column(name = "UserAreaCodeForSignInRedirect", length = 3)
    private String UserAreaCodeForSignInRedirect;

    @ManyToOne
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea UserAreaForSignInRedirect;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "PageDirectory")
    private Collection<Page> Pages = new ArrayList<>();

    @OneToMany(mappedBy = "ParentPageDirectory")
    private Collection<PageDirectory> ChildPageDirectories = new ArrayList<>();

    @OneToMany(mappedBy = "PageDirectory")
    private Collection<PageDirectoryLocale> PageDirectoryLocales = new ArrayList<>();

    @OneToMany(mappedBy = "PageDirectory")
    private Collection<PageDirectoryAccessRule> AccessRules = new ArrayList<>();

    @OneToMany(mappedBy = "DescendantPageDirectory")
    private Collection<PageDirectoryClosure> AncestorPageDirectories = new ArrayList<>();

    @OneToMany(mappedBy = "AncestorPageDirectory")
    private Collection<PageDirectoryClosure> DescendantPageDirectories = new ArrayList<>();

    @OneToOne(mappedBy = "PageDirectory")
    private PageDirectoryPath PageDirectoryPath;

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public Integer getParentPageDirectoryId() { return ParentPageDirectoryId; }
    public void setParentPageDirectoryId(Integer ParentPageDirectoryId) { this.ParentPageDirectoryId = ParentPageDirectoryId; }
    public PageDirectory getParentPageDirectory() { return ParentPageDirectory; }
    public void setParentPageDirectory(PageDirectory ParentPageDirectory) { this.ParentPageDirectory = ParentPageDirectory; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String UrlPath) { this.UrlPath = UrlPath; }
    public Integer getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(Integer AccessRuleViolationActionId) { this.AccessRuleViolationActionId = AccessRuleViolationActionId; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String UserAreaCodeForSignInRedirect) { this.UserAreaCodeForSignInRedirect = UserAreaCodeForSignInRedirect; }
    public UserArea getUserAreaForSignInRedirect() { return UserAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea UserAreaForSignInRedirect) { this.UserAreaForSignInRedirect = UserAreaForSignInRedirect; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public Collection<Page> getPages() { return Pages; }
    public void setPages(Collection<Page> Pages) { this.Pages = Pages; }
    public Collection<PageDirectory> getChildPageDirectories() { return ChildPageDirectories; }
    public void setChildPageDirectories(Collection<PageDirectory> ChildPageDirectories) { this.ChildPageDirectories = ChildPageDirectories; }
    public Collection<PageDirectoryLocale> getPageDirectoryLocales() { return PageDirectoryLocales; }
    public void setPageDirectoryLocales(Collection<PageDirectoryLocale> PageDirectoryLocales) { this.PageDirectoryLocales = PageDirectoryLocales; }
    public Collection<PageDirectoryAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(Collection<PageDirectoryAccessRule> AccessRules) { this.AccessRules = AccessRules; }
    public Collection<PageDirectoryClosure> getAncestorPageDirectories() { return AncestorPageDirectories; }
    public void setAncestorPageDirectories(Collection<PageDirectoryClosure> AncestorPageDirectories) { this.AncestorPageDirectories = AncestorPageDirectories; }
    public Collection<PageDirectoryClosure> getDescendantPageDirectories() { return DescendantPageDirectories; }
    public void setDescendantPageDirectories(Collection<PageDirectoryClosure> DescendantPageDirectories) { this.DescendantPageDirectories = DescendantPageDirectories; }
    public PageDirectoryPath getPageDirectoryPath() { return PageDirectoryPath; }
    public void setPageDirectoryPath(PageDirectoryPath PageDirectoryPath) { this.PageDirectoryPath = PageDirectoryPath; }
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
    private int AncestorPageDirectoryId;

    @Id
    @Column(name = "DescendantPageDirectoryId", nullable = false)
    private int DescendantPageDirectoryId;

    @ManyToOne
    @JoinColumn(name = "AncestorPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory AncestorPageDirectory;

    @ManyToOne
    @JoinColumn(name = "DescendantPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory DescendantPageDirectory;

    @Column(name = "Distance", nullable = false)
    private int Distance;

    public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int AncestorPageDirectoryId) { this.AncestorPageDirectoryId = AncestorPageDirectoryId; }
    public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int DescendantPageDirectoryId) { this.DescendantPageDirectoryId = DescendantPageDirectoryId; }
    public PageDirectory getAncestorPageDirectory() { return AncestorPageDirectory; }
    public void setAncestorPageDirectory(PageDirectory AncestorPageDirectory) { this.AncestorPageDirectory = AncestorPageDirectory; }
    public PageDirectory getDescendantPageDirectory() { return DescendantPageDirectory; }
    public void setDescendantPageDirectory(PageDirectory DescendantPageDirectory) { this.DescendantPageDirectory = DescendantPageDirectory; }
    public int getDistance() { return Distance; }
    public void setDistance(int Distance) { this.Distance = Distance; }
}
```

FILE: PageDirectoryClosureId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class PageDirectoryClosureId implements Serializable {
    private int AncestorPageDirectoryId;
    private int DescendantPageDirectoryId;

    public PageDirectoryClosureId() {}

    public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int AncestorPageDirectoryId) { this.AncestorPageDirectoryId = AncestorPageDirectoryId; }
    public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int DescendantPageDirectoryId) { this.DescendantPageDirectoryId = DescendantPageDirectoryId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof PageDirectoryClosureId other)) return false;
        return AncestorPageDirectoryId == other.AncestorPageDirectoryId && DescendantPageDirectoryId == other.DescendantPageDirectoryId;
    }

    @Override
    public int hashCode() { return Objects.hash(AncestorPageDirectoryId, DescendantPageDirectoryId); }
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
    private int PageDirectoryId;

    @OneToOne
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @Column(name = "FullUrlPath", nullable = false)
    private String FullUrlPath;

    @Column(name = "Depth", nullable = false)
    private int Depth;

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory PageDirectory) { this.PageDirectory = PageDirectory; }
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
    @Column(name = "PageDirectoryLocaleId")
    private int PageDirectoryLocaleId;

    @Column(name = "PageDirectoryId", nullable = false)
    private int PageDirectoryId;

    @ManyToOne
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @Column(name = "LocaleId", nullable = false)
    private int LocaleId;

    @ManyToOne
    @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale Locale;

    @Column(name = "UrlPath", nullable = false, length = 64)
    private String UrlPath;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageDirectoryLocaleId() { return PageDirectoryLocaleId; }
    public void setPageDirectoryLocaleId(int PageDirectoryLocaleId) { this.PageDirectoryLocaleId = PageDirectoryLocaleId; }
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory PageDirectory) { this.PageDirectory = PageDirectory; }
    public int getLocaleId() { return LocaleId; }
    public void setLocaleId(int LocaleId) { this.LocaleId = LocaleId; }
    public Locale getLocale() { return Locale; }
    public void setLocale(Locale Locale) { this.Locale = Locale; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String UrlPath) { this.UrlPath = UrlPath; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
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
    @Column(name = "PageDirectoryAccessRuleId")
    private int PageDirectoryAccessRuleId;

    @Column(name = "PageDirectoryId", nullable = false)
    private int PageDirectoryId;

    @ManyToOne
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String UserAreaCode;

    @ManyToOne
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;

    @Column(name = "RoleId")
    private Integer RoleId;

    @ManyToOne
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageDirectoryAccessRuleId() { return PageDirectoryAccessRuleId; }
    public void setPageDirectoryAccessRuleId(int PageDirectoryAccessRuleId) { this.PageDirectoryAccessRuleId = PageDirectoryAccessRuleId; }
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory PageDirectory) { this.PageDirectory = PageDirectory; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea UserArea) { this.UserArea = UserArea; }
    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer RoleId) { this.RoleId = RoleId; }
    public Role getRole() { return Role; }
    public void setRole(Role Role) { this.Role = Role; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: PageTemplate.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Collection;

@Entity
@Table(name = "PageTemplate", schema = "{{schema}}")
public class PageTemplate {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageTemplateId")
    private int PageTemplateId;

    @Column(name = "PageTypeId", nullable = false)
    private int PageTypeId;

    @Column(name = "FileName", nullable = false, length = 100)
    private String FileName;

    @Column(name = "FullPath", nullable = false, length = 400)
    private String FullPath;

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @Column(name = "Description")
    private String Description;

    @Column(name = "CustomEntityDefinitionCode", length = 6)
    private String CustomEntityDefinitionCode;

    @Column(name = "CustomEntityModelType", length = 400)
    private String CustomEntityModelType;

    @Column(name = "IsArchived", nullable = false)
    private boolean IsArchived;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

    @OneToMany(mappedBy = "PageTemplate")
    private Collection<PageTemplateRegion> PageTemplateRegions = new ArrayList<>();

    @OneToMany(mappedBy = "PageTemplate")
    private Collection<PageVersion> PageVersions = new ArrayList<>();

    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int PageTemplateId) { this.PageTemplateId = PageTemplateId; }
    public int getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(int PageTypeId) { this.PageTypeId = PageTypeId; }
    public String getFileName() { return FileName; }
    public void setFileName(String FileName) { this.FileName = FileName; }
    public String getFullPath() { return FullPath; }
    public void setFullPath(String FullPath) { this.FullPath = FullPath; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public String getDescription() { return Description; }
    public void setDescription(String Description) { this.Description = Description; }
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String CustomEntityDefinitionCode) { this.CustomEntityDefinitionCode = CustomEntityDefinitionCode; }
    public String getCustomEntityModelType() { return CustomEntityModelType; }
    public void setCustomEntityModelType(String CustomEntityModelType) { this.CustomEntityModelType = CustomEntityModelType; }
    public boolean isIsArchived() { return IsArchived; }
    public void setIsArchived(boolean IsArchived) { this.IsArchived = IsArchived; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
    public Collection<PageTemplateRegion> getPageTemplateRegions() { return PageTemplateRegions; }
    public void setPageTemplateRegions(Collection<PageTemplateRegion> PageTemplateRegions) { this.PageTemplateRegions = PageTemplateRegions; }
    public Collection<PageVersion> getPageVersions() { return PageVersions; }
    public void setPageVersions(Collection<PageVersion> PageVersions) { this.PageVersions = PageVersions; }
}
```

FILE: PageTemplateRegion.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Collection;

@Entity
@Table(name = "PageTemplateRegion", schema = "{{schema}}")
public class PageTemplateRegion {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageTemplateRegionId")
    private int PageTemplateRegionId;

    @Column(name = "PageTemplateId", nullable = false)
    private int PageTemplateId;

    @ManyToOne
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate PageTemplate;

    @Column(name = "Name", nullable = false, length = 50)
    private String Name;

    @Column(name = "IsCustomEntityRegion", nullable = false)
    private boolean IsCustomEntityRegion;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

    @OneToMany(mappedBy = "PageTemplateRegion")
    private Collection<PageVersionBlock> PageVersionBlocks = new ArrayList<>();

    public int getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(int PageTemplateRegionId) { this.PageTemplateRegionId = PageTemplateRegionId; }
    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int PageTemplateId) { this.PageTemplateId = PageTemplateId; }
    public PageTemplate getPageTemplate() { return PageTemplate; }
    public void setPageTemplate(PageTemplate PageTemplate) { this.PageTemplate = PageTemplate; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public boolean isIsCustomEntityRegion() { return IsCustomEntityRegion; }
    public void setIsCustomEntityRegion(boolean IsCustomEntityRegion) { this.IsCustomEntityRegion = IsCustomEntityRegion; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
    public Collection<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(Collection<PageVersionBlock> PageVersionBlocks) { this.PageVersionBlocks = PageVersionBlocks; }
}
```

FILE: PageBlockType.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Collection;

@Entity
@Table(name = "PageBlockType", schema = "{{schema}}")
public class PageBlockType {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageBlockTypeId")
    private int PageBlockTypeId;

    @Column(name = "Name", nullable = false, length = 50)
    private String Name;

    @Column(name = "Description")
    private String Description;

    @Column(name = "FileName", nullable = false, length = 50)
    private String FileName;

    @Column(name = "IsArchived", nullable = false)
    private boolean IsArchived;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

    @OneToMany(mappedBy = "PageBlockType")
    private Collection<PageBlockTypeTemplate> PageBlockTemplates = new ArrayList<>();

    @OneToMany(mappedBy = "PageBlockType")
    private Collection<PageVersionBlock> PageVersionBlocks = new ArrayList<>();

    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int PageBlockTypeId) { this.PageBlockTypeId = PageBlockTypeId; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public String getDescription() { return Description; }
    public void setDescription(String Description) { this.Description = Description; }
    public String getFileName() { return FileName; }
    public void setFileName(String FileName) { this.FileName = FileName; }
    public boolean isIsArchived() { return IsArchived; }
    public void setIsArchived(boolean IsArchived) { this.IsArchived = IsArchived; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
    public Collection<PageBlockTypeTemplate> getPageBlockTemplates() { return PageBlockTemplates; }
    public void setPageBlockTemplates(Collection<PageBlockTypeTemplate> PageBlockTemplates) { this.PageBlockTemplates = PageBlockTemplates; }
    public Collection<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(Collection<PageVersionBlock> PageVersionBlocks) { this.PageVersionBlocks = PageVersionBlocks; }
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
    private int PageBlockTypeTemplateId;

    @Column(name = "PageBlockTypeId", nullable = false)
    private int PageBlockTypeId;

    @ManyToOne
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType PageBlockType;

    @Column(name = "Name", nullable = false, length = 50)
    private String Name;

    @Column(name = "FileName", nullable = false, length = 50)
    private String FileName;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "Description")
    private String Description;

    public int getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(int PageBlockTypeTemplateId) { this.PageBlockTypeTemplateId = PageBlockTypeTemplateId; }
    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int PageBlockTypeId) { this.PageBlockTypeId = PageBlockTypeId; }
    public PageBlockType getPageBlockType() { return PageBlockType; }
    public void setPageBlockType(PageBlockType PageBlockType) { this.PageBlockType = PageBlockType; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public String getFileName() { return FileName; }
    public void setFileName(String FileName) { this.FileName = FileName; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public String getDescription() { return Description; }
    public void setDescription(String Description) { this.Description = Description; }
}
```

FILE: Page.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Collection;

@Entity
@Table(name = "Page", schema = "{{schema}}")
public class Page {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageId")
    private int PageId;

    @Column(name = "PageDirectoryId", nullable = false)
    private int PageDirectoryId;

    @ManyToOne
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @Column(name = "LocaleId")
    private Integer LocaleId;

    @ManyToOne
    @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale Locale;

    @Column(name = "UrlPath", nullable = false, length = 200)
    private String UrlPath;

    @Column(name = "PageTypeId", nullable = false)
    private int PageTypeId;

    @Column(name = "CustomEntityDefinitionCode", length = 6)
    private String CustomEntityDefinitionCode;

    @Column(name = "PublishStatusCode", nullable = false, length = 1)
    private String PublishStatusCode;

    @Column(name = "PublishDate")
    private LocalDateTime PublishDate;

    @Column(name = "LastPublishDate")
    private LocalDateTime LastPublishDate;

    @Column(name = "AccessRuleViolationActionId", nullable = false)
    private int AccessRuleViolationActionId;

    @Column(name = "UserAreaCodeForSignInRedirect", length = 3)
    private String UserAreaCodeForSignInRedirect;

    @ManyToOne
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea UserAreaForSignInRedirect;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "Page")
    private Collection<PageGroupItem> PageGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "Page")
    private Collection<PageTag> PageTags = new ArrayList<>();

    @OneToMany(mappedBy = "Page")
    private Collection<PageVersion> PageVersions = new ArrayList<>();

    @OneToMany(mappedBy = "Page")
    private Collection<PagePublishStatusQuery> PagePublishStatusQueries = new ArrayList<>();

    @OneToMany(mappedBy = "Page")
    private Collection<PageAccessRule> AccessRules = new ArrayList<>();

    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory PageDirectory) { this.PageDirectory = PageDirectory; }
    public Integer getLocaleId() { return LocaleId; }
    public void setLocaleId(Integer LocaleId) { this.LocaleId = LocaleId; }
    public Locale getLocale() { return Locale; }
    public void setLocale(Locale Locale) { this.Locale = Locale; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String UrlPath) { this.UrlPath = UrlPath; }
    public int getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(int PageTypeId) { this.PageTypeId = PageTypeId; }
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String CustomEntityDefinitionCode) { this.CustomEntityDefinitionCode = CustomEntityDefinitionCode; }
    public String getPublishStatusCode() { return PublishStatusCode; }
    public void setPublishStatusCode(String PublishStatusCode) { this.PublishStatusCode = PublishStatusCode; }
    public LocalDateTime getPublishDate() { return PublishDate; }
    public void setPublishDate(LocalDateTime PublishDate) { this.PublishDate = PublishDate; }
    public LocalDateTime getLastPublishDate() { return LastPublishDate; }
    public void setLastPublishDate(LocalDateTime LastPublishDate) { this.LastPublishDate = LastPublishDate; }
    public int getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int AccessRuleViolationActionId) { this.AccessRuleViolationActionId = AccessRuleViolationActionId; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String UserAreaCodeForSignInRedirect) { this.UserAreaCodeForSignInRedirect = UserAreaCodeForSignInRedirect; }
    public UserArea getUserAreaForSignInRedirect() { return UserAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea UserAreaForSignInRedirect) { this.UserAreaForSignInRedirect = UserAreaForSignInRedirect; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public Collection<PageGroupItem> getPageGroupItems() { return PageGroupItems; }
    public void setPageGroupItems(Collection<PageGroupItem> PageGroupItems) { this.PageGroupItems = PageGroupItems; }
    public Collection<PageTag> getPageTags() { return PageTags; }
    public void setPageTags(Collection<PageTag> PageTags) { this.PageTags = PageTags; }
    public Collection<PageVersion> getPageVersions() { return PageVersions; }
    public void setPageVersions(Collection<PageVersion> PageVersions) { this.PageVersions = PageVersions; }
    public Collection<PagePublishStatusQuery> getPagePublishStatusQueries() { return PagePublishStatusQueries; }
    public void setPagePublishStatusQueries(Collection<PagePublishStatusQuery> PagePublishStatusQueries) { this.PagePublishStatusQueries = PagePublishStatusQueries; }
    public Collection<PageAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(Collection<PageAccessRule> AccessRules) { this.AccessRules = AccessRules; }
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
    private int PageId;

    @Id
    @Column(name = "TagId", nullable = false)
    private int TagId;

    @ManyToOne
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @ManyToOne
    @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag Tag;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public int getTagId() { return TagId; }
    public void setTagId(int TagId) { this.TagId = TagId; }
    public Page getPage() { return Page; }
    public void setPage(Page Page) { this.Page = Page; }
    public Tag getTag() { return Tag; }
    public void setTag(Tag Tag) { this.Tag = Tag; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: PageTagId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class PageTagId implements Serializable {
    private int PageId;
    private int TagId;

    public PageTagId() {}

    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public int getTagId() { return TagId; }
    public void setTagId(int TagId) { this.TagId = TagId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof PageTagId other)) return false;
        return PageId == other.PageId && TagId == other.TagId;
    }

    @Override
    public int hashCode() { return Objects.hash(PageId, TagId); }
}
```

FILE: PageGroup.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Collection;

@Entity
@Table(name = "PageGroup", schema = "{{schema}}")
public class PageGroup {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageGroupId")
    private int PageGroupId;

    @Column(name = "GroupName", nullable = false, length = 64)
    private String GroupName;

    @Column(name = "ParentPageGroupId")
    private Integer ParentGroupId;

    @ManyToOne
    @JoinColumn(name = "ParentPageGroupId", insertable = false, updatable = false)
    private PageGroup ParentPageGroup;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "PageGroup")
    private Collection<PageGroupItem> PageGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "ParentPageGroup")
    private Collection<PageGroup> ChildPageGroups = new ArrayList<>();

    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int PageGroupId) { this.PageGroupId = PageGroupId; }
    public String getGroupName() { return GroupName; }
    public void setGroupName(String GroupName) { this.GroupName = GroupName; }
    public Integer getParentGroupId() { return ParentGroupId; }
    public void setParentGroupId(Integer ParentGroupId) { this.ParentGroupId = ParentGroupId; }
    public PageGroup getParentPageGroup() { return ParentPageGroup; }
    public void setParentPageGroup(PageGroup ParentPageGroup) { this.ParentPageGroup = ParentPageGroup; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public Collection<PageGroupItem> getPageGroupItems() { return PageGroupItems; }
    public void setPageGroupItems(Collection<PageGroupItem> PageGroupItems) { this.PageGroupItems = PageGroupItems; }
    public Collection<PageGroup> getChildPageGroups() { return ChildPageGroups; }
    public void setChildPageGroups(Collection<PageGroup> ChildPageGroups) { this.ChildPageGroups = ChildPageGroups; }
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
    private int PageId;

    @Id
    @Column(name = "PageGroupId", nullable = false)
    private int PageGroupId;

    @ManyToOne
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @ManyToOne
    @JoinColumn(name = "PageGroupId", insertable = false, updatable = false)
    private PageGroup PageGroup;

    @Column(name = "Ordering", nullable = false)
    private int Ordering;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int PageGroupId) { this.PageGroupId = PageGroupId; }
    public Page getPage() { return Page; }
    public void setPage(Page Page) { this.Page = Page; }
    public PageGroup getPageGroup() { return PageGroup; }
    public void setPageGroup(PageGroup PageGroup) { this.PageGroup = PageGroup; }
    public int getOrdering() { return Ordering; }
    public void setOrdering(int Ordering) { this.Ordering = Ordering; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: PageGroupItemId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class PageGroupItemId implements Serializable {
    private int PageId;
    private int PageGroupId;

    public PageGroupItemId() {}

    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int PageGroupId) { this.PageGroupId = PageGroupId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof PageGroupItemId other)) return false;
        return PageId == other.PageId && PageGroupId == other.PageGroupId;
    }

    @Override
    public int hashCode() { return Objects.hash(PageId, PageGroupId); }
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
    @Column(name = "PageAccessRuleId")
    private int PageAccessRuleId;

    @Column(name = "PageId", nullable = false)
    private int PageId;

    @ManyToOne
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String UserAreaCode;

    @ManyToOne
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;

    @Column(name = "RoleId")
    private Integer RoleId;

    @ManyToOne
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageAccessRuleId() { return PageAccessRuleId; }
    public void setPageAccessRuleId(int PageAccessRuleId) { this.PageAccessRuleId = PageAccessRuleId; }
    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public Page getPage() { return Page; }
    public void setPage(Page Page) { this.Page = Page; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea UserArea) { this.UserArea = UserArea; }
    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer RoleId) { this.RoleId = RoleId; }
    public Role getRole() { return Role; }
    public void setRole(Role Role) { this.Role = Role; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: PageVersion.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Collection;

@Entity
@Table(name = "PageVersion", schema = "{{schema}}")
public class PageVersion {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageVersionId")
    private int PageVersionId;

    @Column(name = "PageId", nullable = false)
    private int PageId;

    @ManyToOne
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @Column(name = "PageTemplateId", nullable = false)
    private int PageTemplateId;

    @ManyToOne
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate PageTemplate;

    @Column(name = "DisplayVersion", nullable = false)
    private int DisplayVersion;

    @Column(name = "Title", nullable = false, length = 300)
    private String Title;

    @Column(name = "MetaDescription", length = 300)
    private String MetaDescription;

    @Column(name = "WorkFlowStatusId", nullable = false)
    private int WorkFlowStatusId;

    @Column(name = "ExcludeFromSitemap", nullable = false)
    private boolean ExcludeFromSitemap;

    @Column(name = "OpenGraphTitle", length = 300)
    private String OpenGraphTitle;

    @Column(name = "OpenGraphDescription")
    private String OpenGraphDescription;

    @Column(name = "OpenGraphImageId")
    private Integer OpenGraphImageId;

    @ManyToOne
    @JoinColumn(name = "OpenGraphImageId", insertable = false, updatable = false)
    private ImageAsset OpenGraphImageAsset;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "PageVersion")
    private Collection<PagePublishStatusQuery> PagePublishStatusQueries = new ArrayList<>();

    @OneToMany(mappedBy = "PageVersion")
    private Collection<PageVersionBlock> PageVersionBlocks = new ArrayList<>();

    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int PageVersionId) { this.PageVersionId = PageVersionId; }
    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public Page getPage() { return Page; }
    public void setPage(Page Page) { this.Page = Page; }
    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int PageTemplateId) { this.PageTemplateId = PageTemplateId; }
    public PageTemplate getPageTemplate() { return PageTemplate; }
    public void setPageTemplate(PageTemplate PageTemplate) { this.PageTemplate = PageTemplate; }
    public int getDisplayVersion() { return DisplayVersion; }
    public void setDisplayVersion(int DisplayVersion) { this.DisplayVersion = DisplayVersion; }
    public String getTitle() { return Title; }
    public void setTitle(String Title) { this.Title = Title; }
    public String getMetaDescription() { return MetaDescription; }
    public void setMetaDescription(String MetaDescription) { this.MetaDescription = MetaDescription; }
    public int getWorkFlowStatusId() { return WorkFlowStatusId; }
    public void setWorkFlowStatusId(int WorkFlowStatusId) { this.WorkFlowStatusId = WorkFlowStatusId; }
    public boolean isExcludeFromSitemap() { return ExcludeFromSitemap; }
    public void setExcludeFromSitemap(boolean ExcludeFromSitemap) { this.ExcludeFromSitemap = ExcludeFromSitemap; }
    public String getOpenGraphTitle() { return OpenGraphTitle; }
    public void setOpenGraphTitle(String OpenGraphTitle) { this.OpenGraphTitle = OpenGraphTitle; }
    public String getOpenGraphDescription() { return OpenGraphDescription; }
    public void setOpenGraphDescription(String OpenGraphDescription) { this.OpenGraphDescription = OpenGraphDescription; }
    public Integer getOpenGraphImageId() { return OpenGraphImageId; }
    public void setOpenGraphImageId(Integer OpenGraphImageId) { this.OpenGraphImageId = OpenGraphImageId; }
    public ImageAsset getOpenGraphImageAsset() { return OpenGraphImageAsset; }
    public void setOpenGraphImageAsset(ImageAsset OpenGraphImageAsset) { this.OpenGraphImageAsset = OpenGraphImageAsset; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public Collection<PagePublishStatusQuery> getPagePublishStatusQueries() { return PagePublishStatusQueries; }
    public void setPagePublishStatusQueries(Collection<PagePublishStatusQuery> PagePublishStatusQueries) { this.PagePublishStatusQueries = PagePublishStatusQueries; }
    public Collection<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(Collection<PageVersionBlock> PageVersionBlocks) { this.PageVersionBlocks = PageVersionBlocks; }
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
    private int PageVersionBlockId;

    @Column(name = "PageVersionId", nullable = false)
    private int PageVersionId;

    @ManyToOne
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion PageVersion;

    @Column(name = "PageTemplateRegionId", nullable = false)
    private int PageTemplateRegionId;

    @ManyToOne
    @JoinColumn(name = "PageTemplateRegionId", insertable = false, updatable = false)
    private PageTemplateRegion PageTemplateRegion;

    @Column(name = "PageBlockTypeId", nullable = false)
    private int PageBlockTypeId;

    @ManyToOne
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType PageBlockType;

    @Column(name = "SerializedData", nullable = false)
    private String SerializedData;

    @Column(name = "Ordering", nullable = false)
    private int Ordering;

    @Column(name = "PageBlockTypeTemplateId")
    private Integer PageBlockTypeTemplateId;

    @ManyToOne
    @JoinColumn(name = "PageBlockTypeTemplateId", insertable = false, updatable = false)
    private PageBlockTypeTemplate PageBlockTypeTemplate;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

    public int getPageVersionBlockId() { return PageVersionBlockId; }
    public void setPageVersionBlockId(int PageVersionBlockId) { this.PageVersionBlockId = PageVersionBlockId; }
    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int PageVersionId) { this.PageVersionId = PageVersionId; }
    public PageVersion getPageVersion() { return PageVersion; }
    public void setPageVersion(PageVersion PageVersion) { this.PageVersion = PageVersion; }
    public int getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(int PageTemplateRegionId) { this.PageTemplateRegionId = PageTemplateRegionId; }
    public PageTemplateRegion getPageTemplateRegion() { return PageTemplateRegion; }
    public void setPageTemplateRegion(PageTemplateRegion PageTemplateRegion) { this.PageTemplateRegion = PageTemplateRegion; }
    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int PageBlockTypeId) { this.PageBlockTypeId = PageBlockTypeId; }
    public PageBlockType getPageBlockType() { return PageBlockType; }
    public void setPageBlockType(PageBlockType PageBlockType) { this.PageBlockType = PageBlockType; }
    public String getSerializedData() { return SerializedData; }
    public void setSerializedData(String SerializedData) { this.SerializedData = SerializedData; }
    public int getOrdering() { return Ordering; }
    public void setOrdering(int Ordering) { this.Ordering = Ordering; }
    public Integer getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(Integer PageBlockTypeTemplateId) { this.PageBlockTypeTemplateId = PageBlockTypeTemplateId; }
    public PageBlockTypeTemplate getPageBlockTypeTemplate() { return PageBlockTypeTemplate; }
    public void setPageBlockTypeTemplate(PageBlockTypeTemplate PageBlockTypeTemplate) { this.PageBlockTypeTemplate = PageBlockTypeTemplate; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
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
    private int PageId;

    @Id
    @Column(name = "PublishStatusQueryId", nullable = false)
    private short PublishStatusQueryId;

    @Column(name = "PageVersionId", nullable = false)
    private int PageVersionId;

    @ManyToOne
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @ManyToOne
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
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
}
```

FILE: PagePublishStatusQueryId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class PagePublishStatusQueryId implements Serializable {
    private int PageId;
    private short PublishStatusQueryId;

    public PagePublishStatusQueryId() {}

    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public short getPublishStatusQueryId() { return PublishStatusQueryId; }
    public void setPublishStatusQueryId(short PublishStatusQueryId) { this.PublishStatusQueryId = PublishStatusQueryId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof PagePublishStatusQueryId other)) return false;
        return PageId == other.PageId && PublishStatusQueryId == other.PublishStatusQueryId;
    }

    @Override
    public int hashCode() { return Objects.hash(PageId, PublishStatusQueryId); }
}
```

FILE: GetUser.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUser {
    public static TypedQuery<User> GetUser(EntityManager em, String userAreaCode, String uniqueUsername) {
        return em.createQuery(
            "SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UniqueUsername = :uniqueUsername",
            User.class)
            .setParameter("userAreaCode", userAreaCode)
            .setParameter("uniqueUsername", uniqueUsername)
            .setMaxResults(1);
    }
}
```

FILE: GetUser.jpql | JpqlQuery
```text
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UniqueUsername = :uniqueUsername
```

FILE: GetAllLocales.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllLocales {
    public static TypedQuery<Locale> GetAllLocales(EntityManager em) {
        return em.createQuery(
            "SELECT l FROM Locale l WHERE l.IsActive = true ORDER BY l.LocaleName",
            Locale.class);
    }
}
```

FILE: GetAllLocales.jpql | JpqlQuery
```text
SELECT l FROM Locale l WHERE l.IsActive = true ORDER BY l.LocaleName
```

FILE: GetAllPageBlockTypeSummariesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageBlockTypeSummariesQuery {
    public static TypedQuery<PageBlockType> GetAllPageBlockTypeSummariesQuery(EntityManager em) {
        return em.createQuery(
            "SELECT p FROM PageBlockType p WHERE p.IsArchived = false ORDER BY p.Name",
            PageBlockType.class);
    }
}
```

FILE: GetAllPageBlockTypeSummariesQuery.jpql | JpqlQuery
```text
SELECT p FROM PageBlockType p WHERE p.IsArchived = false ORDER BY p.Name
```

FILE: GetAllPageDirectoryRoutesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageDirectoryRoutesQuery {
    public static TypedQuery<PageDirectory> GetAllPageDirectoryRoutesQuery(EntityManager em) {
        return em.createQuery(
            "SELECT d FROM PageDirectory d",
            PageDirectory.class);
    }
}
```

FILE: GetAllPageDirectoryRoutesQuery.jpql | JpqlQuery
```text
SELECT d FROM PageDirectory d
```

FILE: GetAllPageGroupMicroSummariesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupMicroSummariesQuery {
    public static Query GetAllPageGroupMicroSummariesQuery(EntityManager em) {
        return em.createQuery(
            "SELECT g.GroupName, g.PageGroupId, g.ParentGroupId FROM PageGroup g ORDER BY g.GroupName");
    }
}
```

FILE: GetAllPageGroupMicroSummariesQuery.jpql | JpqlQuery
```text
SELECT g.GroupName, g.PageGroupId, g.ParentGroupId FROM PageGroup g ORDER BY g.GroupName
```

FILE: GetAllPageGroupSummariesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupSummariesQuery {
    public static Query GetAllPageGroupSummariesQuery(EntityManager em) {
        return em.createQuery(
            "SELECT g, g.Creator, SIZE(g.PageGroupItems) FROM PageGroup g ORDER BY g.GroupName");
    }
}
```

FILE: GetAllPageGroupSummariesQuery.jpql | JpqlQuery
```text
SELECT g, g.Creator, SIZE(g.PageGroupItems) FROM PageGroup g ORDER BY g.GroupName
```

FILE: GetAllPageTemplateMicroSummariesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageTemplateMicroSummariesQuery {
    public static TypedQuery<PageTemplate> GetAllPageTemplateMicroSummariesQuery(EntityManager em) {
        return em.createQuery(
            "SELECT p FROM PageTemplate p WHERE p.IsArchived = false ORDER BY p.FileName",
            PageTemplate.class);
    }
}
```

FILE: GetAllPageTemplateMicroSummariesQuery.jpql | JpqlQuery
```text
SELECT p FROM PageTemplate p WHERE p.IsArchived = false ORDER BY p.FileName
```

FILE: GetPageAccessRuleSetDetailsByPageIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageIdQuery {
    public static TypedQuery<Page> GetPageAccessRuleSetDetailsByPageIdQuery(EntityManager em, int PageId) {
        return em.createQuery(
            "SELECT p FROM Page p WHERE p.PageId = :PageId",
            Page.class)
            .setParameter("PageId", PageId)
            .setMaxResults(1);
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQuery.jpql | JpqlQuery
```text
SELECT p FROM Page p WHERE p.PageId = :PageId
```

FILE: GetPageAccessRuleSetDetailsInheritedRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsInheritedRules {
    public static TypedQuery<PageDirectoryClosure> GetPageAccessRuleSetDetailsInheritedRules(EntityManager em, int PageDirectoryId) {
        return em.createQuery(
            "SELECT d FROM PageDirectoryClosure d WHERE d.DescendantPageDirectoryId = :PageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = d.AncestorPageDirectoryId) ORDER BY d.Distance DESC",
            PageDirectoryClosure.class)
            .setParameter("PageDirectoryId", PageDirectoryId);
    }
}
```

FILE: GetPageAccessRuleSetDetailsInheritedRules.jpql | JpqlQuery
```text
SELECT d FROM PageDirectoryClosure d WHERE d.DescendantPageDirectoryId = :PageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = d.AncestorPageDirectoryId) ORDER BY d.Distance DESC
```

FILE: GetPageVersionById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionById {
    public static TypedQuery<PageVersion> GetPageVersionById(EntityManager em, int id) {
        return em.createQuery(
            "SELECT v FROM PageVersion v WHERE v.PageTemplate.IsArchived = false AND v.PageId = :id ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, CASE WHEN v.WorkFlowStatusId = 2 THEN 1 ELSE 0 END DESC, v.CreateDate DESC",
            PageVersion.class)
            .setParameter("id", id)
            .setMaxResults(1);
    }
}
```

FILE: GetPageVersionById.jpql | JpqlQuery
```text
SELECT v FROM PageVersion v WHERE v.PageTemplate.IsArchived = false AND v.PageId = :id ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, CASE WHEN v.WorkFlowStatusId = 2 THEN 1 ELSE 0 END DESC, v.CreateDate DESC
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryIdQuery {
    public static TypedQuery<PageDirectory> GetPageDirectoryAccessDetailsByPageDirectoryIdQuery(EntityManager em, int PageDirectoryId) {
        return em.createQuery(
            "SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :PageDirectoryId",
            PageDirectory.class)
            .setParameter("PageDirectoryId", PageDirectoryId)
            .setMaxResults(1);
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery.jpql | JpqlQuery
```text
SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :PageDirectoryId
```

FILE: GetPageDirectoryAccessDetailsInheritedRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsInheritedRules {
    public static TypedQuery<PageDirectoryClosure> GetPageDirectoryAccessDetailsInheritedRules(EntityManager em, int PageDirectoryId) {
        return em.createQuery(
            "SELECT d FROM PageDirectoryClosure d WHERE d.DescendantPageDirectoryId = :PageDirectoryId AND d.AncestorPageDirectoryId <> d.DescendantPageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = d.AncestorPageDirectoryId) ORDER BY d.Distance DESC",
            PageDirectoryClosure.class)
            .setParameter("PageDirectoryId", PageDirectoryId);
    }
}
```

FILE: GetPageDirectoryAccessDetailsInheritedRules.jpql | JpqlQuery
```text
SELECT d FROM PageDirectoryClosure d WHERE d.DescendantPageDirectoryId = :PageDirectoryId AND d.AncestorPageDirectoryId <> d.DescendantPageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = d.AncestorPageDirectoryId) ORDER BY d.Distance DESC
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageDirectoryEntityMicroSummariesByIdRangeQuery {
    public static Query GetPageDirectoryEntityMicroSummariesByIdRangeQuery(EntityManager em, Collection<Integer> PageDirectoryIds) {
        return em.createQuery(
            "SELECT d.PageDirectoryId, COALESCE(d.Name, d.UrlPath) FROM PageDirectory d WHERE d.PageDirectoryId IN :PageDirectoryIds")
            .setParameter("PageDirectoryIds", PageDirectoryIds);
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQuery.jpql | JpqlQuery
```text
SELECT d.PageDirectoryId, COALESCE(d.Name, d.UrlPath) FROM PageDirectory d WHERE d.PageDirectoryId IN :PageDirectoryIds
```

FILE: GetPageDirectoryTreeQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageDirectoryTreeQuery {
    public static Query GetPageDirectoryTreeQuery(EntityManager em) {
        return em.createQuery(
            "SELECT d.Creator, d, SIZE(d.Pages) FROM PageDirectory d");
    }
}
```

FILE: GetPageDirectoryTreeQuery.jpql | JpqlQuery
```text
SELECT d.Creator, d, SIZE(d.Pages) FROM PageDirectory d
```

FILE: GetPageVersionBlocksByPageVersionId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionBlocksByPageVersionId {
    public static TypedQuery<PageVersionBlock> GetPageVersionBlocksByPageVersionId(EntityManager em, int PageVersionId) {
        return em.createQuery(
            "SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId = :PageVersionId",
            PageVersionBlock.class)
            .setParameter("PageVersionId", PageVersionId);
    }
}
```

FILE: GetPageVersionBlocksByPageVersionId.jpql | JpqlQuery
```text
SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId = :PageVersionId
```

FILE: GetPageRenderDetailsByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByIdQuery {
    public static TypedQuery<PageVersion> GetPageRenderDetailsByIdQuery(EntityManager em, int PageId, Integer PageVersionId) {
        return em.createQuery(
            "SELECT v FROM PageVersion v WHERE v.PageTemplate.IsArchived = false AND v.PageId = :PageId AND v.PageVersionId = :PageVersionId",
            PageVersion.class)
            .setParameter("PageId", PageId)
            .setParameter("PageVersionId", PageVersionId)
            .setMaxResults(1);
    }
}
```

FILE: GetPageRenderDetailsByIdQuery.jpql | JpqlQuery
```text
SELECT v FROM PageVersion v WHERE v.PageTemplate.IsArchived = false AND v.PageId = :PageId AND v.PageVersionId = :PageVersionId
```

FILE: GetPageRenderDetailsByIdBlocks.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByIdBlocks {
    public static TypedQuery<PageVersionBlock> GetPageRenderDetailsByIdBlocks(EntityManager em, int PageVersionId) {
        return em.createQuery(
            "SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId = :PageVersionId",
            PageVersionBlock.class)
            .setParameter("PageVersionId", PageVersionId);
    }
}
```

FILE: GetPageRenderDetailsByIdBlocks.jpql | JpqlQuery
```text
SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId = :PageVersionId
```

FILE: GetPageRenderDetailsByIdRangeBlocks.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetPageRenderDetailsByIdRangeBlocks {
    public static TypedQuery<PageVersionBlock> GetPageRenderDetailsByIdRangeBlocks(EntityManager em, Collection<Integer> PageVersionIds) {
        return em.createQuery(
            "SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId IN :PageVersionIds",
            PageVersionBlock.class)
            .setParameter("PageVersionIds", PageVersionIds);
    }
}
```

FILE: GetPageRenderDetailsByIdRangeBlocks.jpql | JpqlQuery
```text
SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId IN :PageVersionIds
```

FILE: GetPageRenderSummaryByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderSummaryByIdQuery {
    public static TypedQuery<PageVersion> GetPageRenderSummaryByIdQuery(EntityManager em, int PageId, Integer PageVersionId) {
        return em.createQuery(
            "SELECT v FROM PageVersion v WHERE v.PageTemplate.IsArchived = false AND v.PageId = :PageId AND v.PageVersionId = :PageVersionId",
            PageVersion.class)
            .setParameter("PageId", PageId)
            .setParameter("PageVersionId", PageVersionId)
            .setMaxResults(1);
    }
}
```

FILE: GetPageRenderSummaryByIdQuery.jpql | JpqlQuery
```text
SELECT v FROM PageVersion v WHERE v.PageTemplate.IsArchived = false AND v.PageId = :PageId AND v.PageVersionId = :PageVersionId
```

FILE: GetPageRouteLookupPages.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupPages {
    public static TypedQuery<Page> GetPageRouteLookupPages(EntityManager em) {
        return em.createQuery(
            "SELECT p FROM Page p",
            Page.class);
    }
}
```

FILE: GetPageRouteLookupPages.jpql | JpqlQuery
```text
SELECT p FROM Page p
```

FILE: GetPageRouteLookupPageVersions.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupPageVersions {
    public static Query GetPageRouteLookupPageVersions(EntityManager em) {
        return em.createQuery(
            "SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId FROM PageVersion v WHERE v.PageTemplate.IsArchived = false");
    }
}
```

FILE: GetPageRouteLookupPageVersions.jpql | JpqlQuery
```text
SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId FROM PageVersion v WHERE v.PageTemplate.IsArchived = false
```

FILE: GetPageRouteLookupPageTemplates.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupPageTemplates {
    public static Query GetPageRouteLookupPageTemplates(EntityManager em) {
        return em.createQuery(
            "SELECT t.PageTemplateId, CASE WHEN SUM(CASE WHEN r.IsCustomEntityRegion = false THEN 1 ELSE 0 END) > 0 THEN true ELSE false END, CASE WHEN SUM(CASE WHEN r.IsCustomEntityRegion = true THEN 1 ELSE 0 END) > 0 THEN true ELSE false END FROM PageTemplate t LEFT JOIN t.PageTemplateRegions r WHERE t.IsArchived = false GROUP BY t.PageTemplateId");
    }
}
```

FILE: GetPageRouteLookupPageTemplates.jpql | JpqlQuery
```text
SELECT t.PageTemplateId, CASE WHEN SUM(CASE WHEN r.IsCustomEntityRegion = false THEN 1 ELSE 0 END) > 0 THEN true ELSE false END, CASE WHEN SUM(CASE WHEN r.IsCustomEntityRegion = true THEN 1 ELSE 0 END) > 0 THEN true ELSE false END FROM PageTemplate t LEFT JOIN t.PageTemplateRegions r WHERE t.IsArchived = false GROUP BY t.PageTemplateId
```

FILE: GetPageRouteLookupAccessRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupAccessRules {
    public static TypedQuery<PageAccessRule> GetPageRouteLookupAccessRules(EntityManager em) {
        return em.createQuery(
            "SELECT r FROM PageAccessRule r ORDER BY r.UserAreaCode, r.RoleId",
            PageAccessRule.class);
    }
}
```

FILE: GetPageRouteLookupAccessRules.jpql | JpqlQuery
```text
SELECT r FROM PageAccessRule r ORDER BY r.UserAreaCode, r.RoleId
```

FILE: GetPageSummariesByIdRangeQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetPageSummariesByIdRangeQuery {
    public static TypedQuery<Page> GetPageSummariesByIdRangeQuery(EntityManager em, Collection<Integer> PageIds) {
        return em.createQuery(
            "SELECT p.Page FROM PagePublishStatusQuery p WHERE p.PublishStatusQueryId = 1 AND p.PageVersion.PageTemplate.IsArchived = false AND p.PageId IN :PageIds",
            Page.class)
            .setParameter("PageIds", PageIds);
    }
}
```

FILE: GetPageSummariesByIdRangeQuery.jpql | JpqlQuery
```text
SELECT p.Page FROM PagePublishStatusQuery p WHERE p.PublishStatusQueryId = 1 AND p.PageVersion.PageTemplate.IsArchived = false AND p.PageId IN :PageIds
```

FILE: GetPageTemplateDetailsByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageTemplateDetailsByIdQuery {
    public static TypedQuery<PageTemplate> GetPageTemplateDetailsByIdQuery(EntityManager em, int PageTemplateId) {
        return em.createQuery(
            "SELECT t FROM PageTemplate t WHERE t.PageTemplateId = :PageTemplateId",
            PageTemplate.class)
            .setParameter("PageTemplateId", PageTemplateId)
            .setMaxResults(1);
    }
}
```

FILE: GetPageTemplateDetailsByIdQuery.jpql | JpqlQuery
```text
SELECT t FROM PageTemplate t WHERE t.PageTemplateId = :PageTemplateId
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageVersionBlockEntityMicroSummariesByIdRangeQuery {
    public static Query GetPageVersionBlockEntityMicroSummariesByIdRangeQuery(EntityManager em, Collection<Integer> PageVersionBlockIds) {
        return em.createQuery(
            "SELECT m.PageVersionBlockId, m.PageVersion.PageId, m.PageVersion.Title, CASE WHEN SIZE(m.PageVersion.PagePublishStatusQueries) = 0 THEN true ELSE false END FROM PageVersionBlock m WHERE m.PageBlockType.IsArchived = false AND m.PageVersionBlockId IN :PageVersionBlockIds")
            .setParameter("PageVersionBlockIds", PageVersionBlockIds);
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQuery.jpql | JpqlQuery
```text
SELECT m.PageVersionBlockId, m.PageVersion.PageId, m.PageVersion.Title, CASE WHEN SIZE(m.PageVersion.PagePublishStatusQueries) = 0 THEN true ELSE false END FROM PageVersionBlock m WHERE m.PageBlockType.IsArchived = false AND m.PageVersionBlockId IN :PageVersionBlockIds
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockRenderDetailsByIdQuery {
    public static Query GetPageVersionBlockRenderDetailsByIdQuery(EntityManager em, int PageVersionBlockId) {
        return em.createQuery(
            "SELECT b, b.PageBlockType.FileName FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionBlockId = :PageVersionBlockId")
            .setParameter("PageVersionBlockId", PageVersionBlockId)
            .setMaxResults(1);
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery.jpql | JpqlQuery
```text
SELECT b, b.PageBlockType.FileName FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionBlockId = :PageVersionBlockId
```

FILE: GetOrderedPageVersionBlockIds.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetOrderedPageVersionBlockIds {
    public static Query GetOrderedPageVersionBlockIds(EntityManager em, int PageVersionId, int PageTemplateRegionId) {
        return em.createQuery(
            "SELECT m.PageVersionBlockId FROM PageVersionBlock m WHERE m.PageBlockType.IsArchived = false AND m.PageVersionId = :PageVersionId AND m.PageTemplateRegionId = :PageTemplateRegionId ORDER BY m.Ordering")
            .setParameter("PageVersionId", PageVersionId)
            .setParameter("PageTemplateRegionId", PageTemplateRegionId);
    }
}
```

FILE: GetOrderedPageVersionBlockIds.jpql | JpqlQuery
```text
SELECT m.PageVersionBlockId FROM PageVersionBlock m WHERE m.PageBlockType.IsArchived = false AND m.PageVersionId = :PageVersionId AND m.PageTemplateRegionId = :PageTemplateRegionId ORDER BY m.Ordering
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageVersionEntityMicroSummariesByIdRangeQuery {
    public static Query GetPageVersionEntityMicroSummariesByIdRangeQuery(EntityManager em, Collection<Integer> PageVersionIds) {
        return em.createQuery(
            "SELECT v.PageVersionId, v.PageId, v.Title, CASE WHEN SIZE(v.PagePublishStatusQueries) = 0 THEN true ELSE false END FROM PageVersion v WHERE v.PageVersionId IN :PageVersionIds")
            .setParameter("PageVersionIds", PageVersionIds);
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQuery.jpql | JpqlQuery
```text
SELECT v.PageVersionId, v.PageId, v.Title, CASE WHEN SIZE(v.PagePublishStatusQueries) = 0 THEN true ELSE false END FROM PageVersion v WHERE v.PageVersionId IN :PageVersionIds
```

FILE: GetPageVersionSummariesByPageIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionSummariesByPageIdQuery {
    public static TypedQuery<PageVersion> GetPageVersionSummariesByPageIdQuery(EntityManager em, int id) {
        return em.createQuery(
            "SELECT v FROM PageVersion v WHERE v.PageTemplate.IsArchived = false AND v.PageId = :id ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, v.CreateDate DESC",
            PageVersion.class)
            .setParameter("id", id);
    }
}
```

FILE: GetPageVersionSummariesByPageIdQuery.jpql | JpqlQuery
```text
SELECT v FROM PageVersion v WHERE v.PageTemplate.IsArchived = false AND v.PageId = :id ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, v.CreateDate DESC
```

FILE: GetRoleCodes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetRoleCodes {
    public static Query GetRoleCodes(EntityManager em) {
        return em.createQuery(
            "SELECT r.RoleCode, r.RoleId FROM Role r WHERE r.RoleCode IS NOT NULL");
    }
}
```

FILE: GetRoleCodes.jpql | JpqlQuery
```text
SELECT r.RoleCode, r.RoleId FROM Role r WHERE r.RoleCode IS NOT NULL
```

FILE: GetUpdateCurrentUserCommandByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdateCurrentUserCommandByIdQuery {
    public static Query GetUpdateCurrentUserCommandByIdQuery(EntityManager em, int userId) {
        return em.createQuery(
            "SELECT u.Email, u.FirstName, u.LastName FROM User u WHERE u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UserId = :userId")
            .setParameter("userId", userId)
            .setMaxResults(1);
    }
}
```

FILE: GetUpdateCurrentUserCommandByIdQuery.jpql | JpqlQuery
```text
SELECT u.Email, u.FirstName, u.LastName FROM User u WHERE u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UserId = :userId
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageAccessRuleSetCommandByIdQuery {
    public static TypedQuery<Page> GetUpdatePageAccessRuleSetCommandByIdQuery(EntityManager em, int Id) {
        return em.createQuery(
            "SELECT p FROM Page p WHERE p.PageId = :Id",
            Page.class)
            .setParameter("Id", Id)
            .setMaxResults(1);
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQuery.jpql | JpqlQuery
```text
SELECT p FROM Page p WHERE p.PageId = :Id
```

FILE: GetUpdatePageCommandByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageCommandByIdQuery {
    public static TypedQuery<Page> GetUpdatePageCommandByIdQuery(EntityManager em, int Id) {
        return em.createQuery(
            "SELECT p FROM Page p WHERE p.PageId = :Id",
            Page.class)
            .setParameter("Id", Id)
            .setMaxResults(1);
    }
}
```

FILE: GetUpdatePageCommandByIdQuery.jpql | JpqlQuery
```text
SELECT p FROM Page p WHERE p.PageId = :Id
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery {
    public static TypedQuery<PageDirectory> GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery(EntityManager em, int Id) {
        return em.createQuery(
            "SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :Id",
            PageDirectory.class)
            .setParameter("Id", Id)
            .setMaxResults(1);
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery.jpql | JpqlQuery
```text
SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :Id
```

FILE: GetUpdatePageDirectoryCommandByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryCommandByIdQuery {
    public static TypedQuery<PageDirectory> GetUpdatePageDirectoryCommandByIdQuery(EntityManager em, int Id) {
        return em.createQuery(
            "SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :Id",
            PageDirectory.class)
            .setParameter("Id", Id)
            .setMaxResults(1);
    }
}
```

FILE: GetUpdatePageDirectoryCommandByIdQuery.jpql | JpqlQuery
```text
SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :Id
```

FILE: GetUpdatePageDraftVersionCommandByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageDraftVersionCommandByIdQuery {
    public static Query GetUpdatePageDraftVersionCommandByIdQuery(EntityManager em, int Id) {
        return em.createQuery(
            "SELECT v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, v.PageId, CASE WHEN v.ExcludeFromSitemap = false THEN true ELSE false END, v.Title FROM PageVersion v WHERE v.PageTemplate.IsArchived = false AND v.PageId = :Id AND v.WorkFlowStatusId = 1")
            .setParameter("Id", Id)
            .setMaxResults(1);
    }
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQuery.jpql | JpqlQuery
```text
SELECT v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, v.PageId, CASE WHEN v.ExcludeFromSitemap = false THEN true ELSE false END, v.Title FROM PageVersion v WHERE v.PageTemplate.IsArchived = false AND v.PageId = :Id AND v.WorkFlowStatusId = 1
```

FILE: GetUpdatePageVersionBlockCommandByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageVersionBlockCommandByIdQuery {
    public static Query GetUpdatePageVersionBlockCommandByIdQuery(EntityManager em, int Id) {
        return em.createQuery(
            "SELECT b, b.PageBlockType.FileName FROM PageVersionBlock b WHERE b.PageVersionBlockId = :Id")
            .setParameter("Id", Id)
            .setMaxResults(1);
    }
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQuery.jpql | JpqlQuery
```text
SELECT b, b.PageBlockType.FileName FROM PageVersionBlock b WHERE b.PageVersionBlockId = :Id
```

FILE: GetUpdateUserCommandByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdateUserCommandByIdQuery {
    public static TypedQuery<User> GetUpdateUserCommandByIdQuery(EntityManager em, int Id) {
        return em.createQuery(
            "SELECT u FROM User u WHERE u.DeletedDate IS NULL AND u.IsSystemAccount = false AND u.UserId = :Id",
            User.class)
            .setParameter("Id", Id)
            .setMaxResults(1);
    }
}
```

FILE: GetUpdateUserCommandByIdQuery.jpql | JpqlQuery
```text
SELECT u FROM User u WHERE u.DeletedDate IS NULL AND u.IsSystemAccount = false AND u.UserId = :Id
```

FILE: GetUserDetailsByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserDetailsByIdQuery {
    public static TypedQuery<User> GetUserDetailsByIdQuery(EntityManager em, int UserId) {
        return em.createQuery(
            "SELECT u FROM User u WHERE u.UserId = :UserId",
            User.class)
            .setParameter("UserId", UserId)
            .setMaxResults(1);
    }
}
```

FILE: GetUserDetailsByIdQuery.jpql | JpqlQuery
```text
SELECT u FROM User u WHERE u.UserId = :UserId
```

FILE: GetUserMicroSummaryByEmailQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByEmailQuery {
    public static TypedQuery<User> GetUserMicroSummaryByEmailQuery(EntityManager em, String UserAreaCode, String email) {
        return em.createQuery(
            "SELECT u FROM User u WHERE u.UserAreaCode = :UserAreaCode AND u.Email = :email",
            User.class)
            .setParameter("UserAreaCode", UserAreaCode)
            .setParameter("email", email)
            .setMaxResults(1);
    }
}
```

FILE: GetUserMicroSummaryByEmailQuery.jpql | JpqlQuery
```text
SELECT u FROM User u WHERE u.UserAreaCode = :UserAreaCode AND u.Email = :email
```

FILE: GetUserMicroSummaryByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByIdQuery {
    public static TypedQuery<User> GetUserMicroSummaryByIdQuery(EntityManager em, int UserId) {
        return em.createQuery(
            "SELECT u FROM User u WHERE u.UserId = :UserId",
            User.class)
            .setParameter("UserId", UserId)
            .setMaxResults(1);
    }
}
```

FILE: GetUserMicroSummaryByIdQuery.jpql | JpqlQuery
```text
SELECT u FROM User u WHERE u.UserId = :UserId
```

FILE: GetUserMicroSummaryByUsernameQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByUsernameQuery {
    public static TypedQuery<User> GetUserMicroSummaryByUsernameQuery(EntityManager em, String UserAreaCode, String uniqueUsername) {
        return em.createQuery(
            "SELECT u FROM User u WHERE u.UserAreaCode = :UserAreaCode AND u.UniqueUsername = :uniqueUsername",
            User.class)
            .setParameter("UserAreaCode", UserAreaCode)
            .setParameter("uniqueUsername", uniqueUsername)
            .setMaxResults(1);
    }
}
```

FILE: GetUserMicroSummaryByUsernameQuery.jpql | JpqlQuery
```text
SELECT u FROM User u WHERE u.UserAreaCode = :UserAreaCode AND u.UniqueUsername = :uniqueUsername
```

FILE: GetUserSummaryByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserSummaryByIdQuery {
    public static TypedQuery<User> GetUserSummaryByIdQuery(EntityManager em, int UserId) {
        return em.createQuery(
            "SELECT u FROM User u WHERE u.UserId = :UserId",
            User.class)
            .setParameter("UserId", UserId)
            .setMaxResults(1);
    }
}
```

FILE: GetUserSummaryByIdQuery.jpql | JpqlQuery
```text
SELECT u FROM User u WHERE u.UserId = :UserId
```

FILE: ValidateUserAccountVerificationByEmailQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class ValidateUserAccountVerificationByEmailQuery {
    public static Query ValidateUserAccountVerificationByEmailQuery(EntityManager em, int userId) {
        return em.createQuery(
            "SELECT u.Email FROM User u WHERE u.UserId = :userId")
            .setParameter("userId", userId)
            .setMaxResults(1);
    }
}
```

FILE: ValidateUserAccountVerificationByEmailQuery.jpql | JpqlQuery
```text
SELECT u.Email FROM User u WHERE u.UserId = :userId
```

REPORT:
```json
{
  "model": "OpenAI GPT-5.4 Thinking",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All classes were placed in package Shop as required, including auxiliary IdClass types for composite keys.",
    "Commented-out LINQ expressions and code paths that reference undefined locals were not translated; only executable, visible data-access expressions were translated, plus the explicit branches present in the source.",
    "WorkFlowStatus.Draft was assumed to be 1 and WorkFlowStatus.Published was assumed to be 2, and PublishStatusQuery.Latest was assumed to be 1, because the enum definitions are not part of the supplied input.",
    "SingleOrDefault and FirstOrDefault queries were limited with setMaxResults(1).",
    "Captured non-database constant fields such as entity-definition name/code in the micro-summary projections were omitted from JPQL projections because their values are supplied by code outside the input and are not query parameters of the source queries.",
    "Foreign-key scalar properties are writable and their corresponding association join columns are mapped read-only to avoid duplicate writable mappings.",
    "The SQL Server reserved table name User is quoted in its @Table annotation.",
    "The source table and column names were used as given; database schema placeholders were written literally as {{schema}}."
  ]
}
```