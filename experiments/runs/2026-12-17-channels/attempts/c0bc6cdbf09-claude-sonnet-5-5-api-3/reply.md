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
    @Column(name = "EmailDomainId")
    private int EmailDomainId;

    @Column(name = "Name")
    private String Name;

    @Column(name = "NameHash")
    private byte[] NameHash;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @OneToMany(mappedBy = "EmailDomain")
    private List<User> Users = new ArrayList<>();

    public int getEmailDomainId() { return EmailDomainId; }
    public void setEmailDomainId(int value) { this.EmailDomainId = value; }
    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }
    public byte[] getNameHash() { return NameHash; }
    public void setNameHash(byte[] value) { this.NameHash = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }
    public List<User> getUsers() { return Users; }
    public void setUsers(List<User> value) { this.Users = value; }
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

    @Column(name = "FirstName")
    private String FirstName;

    @Column(name = "LastName")
    private String LastName;

    @Column(name = "DisplayName")
    private String DisplayName;

    @Column(name = "Email")
    private String Email;

    @Column(name = "UniqueEmail")
    private String UniqueEmail;

    @Column(name = "Username")
    private String Username;

    @Column(name = "UniqueUsername")
    private String UniqueUsername;

    @Column(name = "EmailDomainId")
    private Integer EmailDomainId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "EmailDomainId", insertable = false, updatable = false)
    private EmailDomain EmailDomain;

    @Column(name = "Password")
    private String Password;

    @Column(name = "PasswordHashVersion")
    private Integer PasswordHashVersion;

    @Column(name = "SecurityStamp")
    private String SecurityStamp;

    @Column(name = "DeletedDate")
    private LocalDateTime DeletedDate;

    @Column(name = "DeactivatedDate")
    private LocalDateTime DeactivatedDate;

    @Column(name = "LastPasswordChangeDate")
    private LocalDateTime LastPasswordChangeDate;

    @Column(name = "LastSignInDate")
    private LocalDateTime LastSignInDate;

    @Column(name = "PreviousSignInDate")
    private LocalDateTime PreviousSignInDate;

    @Column(name = "RequirePasswordChange")
    private boolean RequirePasswordChange;

    @Column(name = "RoleId")
    private int RoleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;

    @Column(name = "UserAreaCode")
    private String UserAreaCode;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;

    @Column(name = "IsSystemAccount")
    private Boolean IsSystemAccount;

    @Column(name = "AccountVerifiedDate")
    private LocalDateTime AccountVerifiedDate;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getUserId() { return UserId; }
    public void setUserId(int value) { this.UserId = value; }
    public String getFirstName() { return FirstName; }
    public void setFirstName(String value) { this.FirstName = value; }
    public String getLastName() { return LastName; }
    public void setLastName(String value) { this.LastName = value; }
    public String getDisplayName() { return DisplayName; }
    public void setDisplayName(String value) { this.DisplayName = value; }
    public String getEmail() { return Email; }
    public void setEmail(String value) { this.Email = value; }
    public String getUniqueEmail() { return UniqueEmail; }
    public void setUniqueEmail(String value) { this.UniqueEmail = value; }
    public String getUsername() { return Username; }
    public void setUsername(String value) { this.Username = value; }
    public String getUniqueUsername() { return UniqueUsername; }
    public void setUniqueUsername(String value) { this.UniqueUsername = value; }
    public Integer getEmailDomainId() { return EmailDomainId; }
    public void setEmailDomainId(Integer value) { this.EmailDomainId = value; }
    public EmailDomain getEmailDomain() { return EmailDomain; }
    public void setEmailDomain(EmailDomain value) { this.EmailDomain = value; }
    public String getPassword() { return Password; }
    public void setPassword(String value) { this.Password = value; }
    public Integer getPasswordHashVersion() { return PasswordHashVersion; }
    public void setPasswordHashVersion(Integer value) { this.PasswordHashVersion = value; }
    public String getSecurityStamp() { return SecurityStamp; }
    public void setSecurityStamp(String value) { this.SecurityStamp = value; }
    public LocalDateTime getDeletedDate() { return DeletedDate; }
    public void setDeletedDate(LocalDateTime value) { this.DeletedDate = value; }
    public LocalDateTime getDeactivatedDate() { return DeactivatedDate; }
    public void setDeactivatedDate(LocalDateTime value) { this.DeactivatedDate = value; }
    public LocalDateTime getLastPasswordChangeDate() { return LastPasswordChangeDate; }
    public void setLastPasswordChangeDate(LocalDateTime value) { this.LastPasswordChangeDate = value; }
    public LocalDateTime getLastSignInDate() { return LastSignInDate; }
    public void setLastSignInDate(LocalDateTime value) { this.LastSignInDate = value; }
    public LocalDateTime getPreviousSignInDate() { return PreviousSignInDate; }
    public void setPreviousSignInDate(LocalDateTime value) { this.PreviousSignInDate = value; }
    public boolean getRequirePasswordChange() { return RequirePasswordChange; }
    public void setRequirePasswordChange(boolean value) { this.RequirePasswordChange = value; }
    public int getRoleId() { return RoleId; }
    public void setRoleId(int value) { this.RoleId = value; }
    public Role getRole() { return Role; }
    public void setRole(Role value) { this.Role = value; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { this.UserAreaCode = value; }
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea value) { this.UserArea = value; }
    public Boolean getIsSystemAccount() { return IsSystemAccount; }
    public void setIsSystemAccount(Boolean value) { this.IsSystemAccount = value; }
    public LocalDateTime getAccountVerifiedDate() { return AccountVerifiedDate; }
    public void setAccountVerifiedDate(LocalDateTime value) { this.AccountVerifiedDate = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer value) { this.CreatorId = value; }
    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }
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
    @Column(name = "UserAreaCode")
    private String UserAreaCode;

    @Column(name = "Name")
    private String Name;

    @OneToMany(mappedBy = "UserArea")
    private List<User> Users = new ArrayList<>();

    @OneToMany(mappedBy = "UserArea")
    private List<PageAccessRule> PageAccessRules = new ArrayList<>();

    @OneToMany(mappedBy = "UserArea")
    private List<PageDirectoryAccessRule> PageDirectoryAccessRules = new ArrayList<>();

    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { this.UserAreaCode = value; }
    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }
    public List<User> getUsers() { return Users; }
    public void setUsers(List<User> value) { this.Users = value; }
    public List<PageAccessRule> getPageAccessRules() { return PageAccessRules; }
    public void setPageAccessRules(List<PageAccessRule> value) { this.PageAccessRules = value; }
    public List<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return PageDirectoryAccessRules; }
    public void setPageDirectoryAccessRules(List<PageDirectoryAccessRule> value) { this.PageDirectoryAccessRules = value; }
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
    @Column(name = "RoleId")
    private int RoleId;

    @Column(name = "Title")
    private String Title;

    @Column(name = "RoleCode")
    private String RoleCode;

    @Column(name = "UserAreaCode")
    private String UserAreaCode;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;

    @OneToMany(mappedBy = "Role")
    private List<RolePermission> RolePermissions = new ArrayList<>();

    @OneToMany(mappedBy = "Role")
    private List<PageAccessRule> PageAccessRules = new ArrayList<>();

    @OneToMany(mappedBy = "Role")
    private List<PageDirectoryAccessRule> PageDirectoryAccessRules = new ArrayList<>();

    public int getRoleId() { return RoleId; }
    public void setRoleId(int value) { this.RoleId = value; }
    public String getTitle() { return Title; }
    public void setTitle(String value) { this.Title = value; }
    public String getRoleCode() { return RoleCode; }
    public void setRoleCode(String value) { this.RoleCode = value; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { this.UserAreaCode = value; }
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea value) { this.UserArea = value; }
    public List<RolePermission> getRolePermissions() { return RolePermissions; }
    public void setRolePermissions(List<RolePermission> value) { this.RolePermissions = value; }
    public List<PageAccessRule> getPageAccessRules() { return PageAccessRules; }
    public void setPageAccessRules(List<PageAccessRule> value) { this.PageAccessRules = value; }
    public List<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return PageDirectoryAccessRules; }
    public void setPageDirectoryAccessRules(List<PageDirectoryAccessRule> value) { this.PageDirectoryAccessRules = value; }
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
    @Column(name = "PermissionId")
    private int PermissionId;

    @Column(name = "EntityDefinitionCode")
    private String EntityDefinitionCode;

    @Column(name = "PermissionCode")
    private String PermissionCode;

    @OneToMany(mappedBy = "Permission")
    private List<RolePermission> RolePermissions = new ArrayList<>();

    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int value) { this.PermissionId = value; }
    public String getEntityDefinitionCode() { return EntityDefinitionCode; }
    public void setEntityDefinitionCode(String value) { this.EntityDefinitionCode = value; }
    public String getPermissionCode() { return PermissionCode; }
    public void setPermissionCode(String value) { this.PermissionCode = value; }
    public List<RolePermission> getRolePermissions() { return RolePermissions; }
    public void setRolePermissions(List<RolePermission> value) { this.RolePermissions = value; }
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

    public RolePermissionId() {
    }

    public RolePermissionId(int roleId, int permissionId) {
        this.RoleId = roleId;
        this.PermissionId = permissionId;
    }

    public int getRoleId() { return RoleId; }
    public void setRoleId(int value) { this.RoleId = value; }
    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int value) { this.PermissionId = value; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof RolePermissionId)) return false;
        RolePermissionId other = (RolePermissionId) o;
        return RoleId == other.RoleId && PermissionId == other.PermissionId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(RoleId, PermissionId);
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
    @Column(name = "RoleId")
    private int RoleId;

    @Id
    @Column(name = "PermissionId")
    private int PermissionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PermissionId", insertable = false, updatable = false)
    private Permission Permission;

    public int getRoleId() { return RoleId; }
    public void setRoleId(int value) { this.RoleId = value; }
    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int value) { this.PermissionId = value; }
    public Role getRole() { return Role; }
    public void setRole(Role value) { this.Role = value; }
    public Permission getPermission() { return Permission; }
    public void setPermission(Permission value) { this.Permission = value; }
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
    @Column(name = "LocaleId")
    private int LocaleId;

    @Column(name = "ParentLocaleId")
    private Integer ParentLocaleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentLocaleId", insertable = false, updatable = false)
    private Locale ParentLocale;

    @Column(name = "IETFLanguageTag")
    private String IETFLanguageTag;

    @Column(name = "LocaleName")
    private String LocaleName;

    @Column(name = "IsActive")
    private boolean IsActive;

    @OneToMany(mappedBy = "ParentLocale")
    private List<Locale> ChildLocales = new ArrayList<>();

    public int getLocaleId() { return LocaleId; }
    public void setLocaleId(int value) { this.LocaleId = value; }
    public Integer getParentLocaleId() { return ParentLocaleId; }
    public void setParentLocaleId(Integer value) { this.ParentLocaleId = value; }
    public Locale getParentLocale() { return ParentLocale; }
    public void setParentLocale(Locale value) { this.ParentLocale = value; }
    public String getIETFLanguageTag() { return IETFLanguageTag; }
    public void setIETFLanguageTag(String value) { this.IETFLanguageTag = value; }
    public String getLocaleName() { return LocaleName; }
    public void setLocaleName(String value) { this.LocaleName = value; }
    public boolean getIsActive() { return IsActive; }
    public void setIsActive(boolean value) { this.IsActive = value; }
    public List<Locale> getChildLocales() { return ChildLocales; }
    public void setChildLocales(List<Locale> value) { this.ChildLocales = value; }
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

    @Column(name = "TagText")
    private String TagText;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    public int getTagId() { return TagId; }
    public void setTagId(int value) { this.TagId = value; }
    public String getTagText() { return TagText; }
    public void setTagText(String value) { this.TagText = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }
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
    @Column(name = "ImageAssetId")
    private int ImageAssetId;

    @Column(name = "FileName")
    private String FileName;

    @Column(name = "FileNameOnDisk")
    private String FileNameOnDisk;

    @Column(name = "FileExtension")
    private String FileExtension;

    @Column(name = "VerificationToken")
    private String VerificationToken;

    @Column(name = "WidthInPixels")
    private int WidthInPixels;

    @Column(name = "HeightInPixels")
    private int HeightInPixels;

    @Column(name = "ImageCropAnchorLocationId")
    private Integer DefaultAnchorLocation;

    @Column(name = "Title")
    private String Title;

    @Column(name = "FileSizeInBytes")
    private long FileSizeInBytes;

    @Column(name = "FileUpdateDate")
    private LocalDateTime FileUpdateDate;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @Column(name = "UpdateDate")
    private LocalDateTime UpdateDate;

    @Column(name = "UpdaterId")
    private int UpdaterId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UpdaterId", insertable = false, updatable = false)
    private User Updater;

    @OneToMany(mappedBy = "ImageAsset")
    private List<ImageAssetGroupItem> ImageAssetGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "ImageAsset")
    private List<ImageAssetTag> ImageAssetTags = new ArrayList<>();

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int value) { this.ImageAssetId = value; }
    public String getFileName() { return FileName; }
    public void setFileName(String value) { this.FileName = value; }
    public String getFileNameOnDisk() { return FileNameOnDisk; }
    public void setFileNameOnDisk(String value) { this.FileNameOnDisk = value; }
    public String getFileExtension() { return FileExtension; }
    public void setFileExtension(String value) { this.FileExtension = value; }
    public String getVerificationToken() { return VerificationToken; }
    public void setVerificationToken(String value) { this.VerificationToken = value; }
    public int getWidthInPixels() { return WidthInPixels; }
    public void setWidthInPixels(int value) { this.WidthInPixels = value; }
    public int getHeightInPixels() { return HeightInPixels; }
    public void setHeightInPixels(int value) { this.HeightInPixels = value; }
    public Integer getDefaultAnchorLocation() { return DefaultAnchorLocation; }
    public void setDefaultAnchorLocation(Integer value) { this.DefaultAnchorLocation = value; }
    public String getTitle() { return Title; }
    public void setTitle(String value) { this.Title = value; }
    public long getFileSizeInBytes() { return FileSizeInBytes; }
    public void setFileSizeInBytes(long value) { this.FileSizeInBytes = value; }
    public LocalDateTime getFileUpdateDate() { return FileUpdateDate; }
    public void setFileUpdateDate(LocalDateTime value) { this.FileUpdateDate = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }
    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { this.UpdateDate = value; }
    public int getUpdaterId() { return UpdaterId; }
    public void setUpdaterId(int value) { this.UpdaterId = value; }
    public User getUpdater() { return Updater; }
    public void setUpdater(User value) { this.Updater = value; }
    public List<ImageAssetGroupItem> getImageAssetGroupItems() { return ImageAssetGroupItems; }
    public void setImageAssetGroupItems(List<ImageAssetGroupItem> value) { this.ImageAssetGroupItems = value; }
    public List<ImageAssetTag> getImageAssetTags() { return ImageAssetTags; }
    public void setImageAssetTags(List<ImageAssetTag> value) { this.ImageAssetTags = value; }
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
    @Column(name = "ImageAssetGroupId")
    private int ImageAssetGroupId;

    @Column(name = "GroupName")
    private String GroupName;

    @Column(name = "ParentImageAssetGroupId")
    private Integer ParentImageAssetGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup ParentImageAssetGroup;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "ImageAssetGroup")
    private List<ImageAssetGroupItem> ImageAssetGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "ParentImageAssetGroup")
    private List<ImageAssetGroup> ChildImageAssetGroups = new ArrayList<>();

    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int value) { this.ImageAssetGroupId = value; }
    public String getGroupName() { return GroupName; }
    public void setGroupName(String value) { this.GroupName = value; }
    public Integer getParentImageAssetGroupId() { return ParentImageAssetGroupId; }
    public void setParentImageAssetGroupId(Integer value) { this.ParentImageAssetGroupId = value; }
    public ImageAssetGroup getParentImageAssetGroup() { return ParentImageAssetGroup; }
    public void setParentImageAssetGroup(ImageAssetGroup value) { this.ParentImageAssetGroup = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }
    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }
    public List<ImageAssetGroupItem> getImageAssetGroupItems() { return ImageAssetGroupItems; }
    public void setImageAssetGroupItems(List<ImageAssetGroupItem> value) { this.ImageAssetGroupItems = value; }
    public List<ImageAssetGroup> getChildImageAssetGroups() { return ChildImageAssetGroups; }
    public void setChildImageAssetGroups(List<ImageAssetGroup> value) { this.ChildImageAssetGroups = value; }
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

    public ImageAssetGroupItemId() {
    }

    public ImageAssetGroupItemId(int imageAssetId, int imageAssetGroupId) {
        this.ImageAssetId = imageAssetId;
        this.ImageAssetGroupId = imageAssetGroupId;
    }

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int value) { this.ImageAssetId = value; }
    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int value) { this.ImageAssetGroupId = value; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ImageAssetGroupItemId)) return false;
        ImageAssetGroupItemId other = (ImageAssetGroupItemId) o;
        return ImageAssetId == other.ImageAssetId && ImageAssetGroupId == other.ImageAssetGroupId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(ImageAssetId, ImageAssetGroupId);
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
    @Column(name = "ImageAssetId")
    private int ImageAssetId;

    @Id
    @Column(name = "ImageAssetGroupId")
    private int ImageAssetGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset ImageAsset;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup ImageAssetGroup;

    @Column(name = "Ordering")
    private int Ordering;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int value) { this.ImageAssetId = value; }
    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int value) { this.ImageAssetGroupId = value; }
    public ImageAsset getImageAsset() { return ImageAsset; }
    public void setImageAsset(ImageAsset value) { this.ImageAsset = value; }
    public ImageAssetGroup getImageAssetGroup() { return ImageAssetGroup; }
    public void setImageAssetGroup(ImageAssetGroup value) { this.ImageAssetGroup = value; }
    public int getOrdering() { return Ordering; }
    public void setOrdering(int value) { this.Ordering = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }
    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }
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

    public ImageAssetTagId() {
    }

    public ImageAssetTagId(int imageAssetId, int tagId) {
        this.ImageAssetId = imageAssetId;
        this.TagId = tagId;
    }

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int value) { this.ImageAssetId = value; }
    public int getTagId() { return TagId; }
    public void setTagId(int value) { this.TagId = value; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ImageAssetTagId)) return false;
        ImageAssetTagId other = (ImageAssetTagId) o;
        return ImageAssetId == other.ImageAssetId && TagId == other.TagId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(ImageAssetId, TagId);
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
    @Column(name = "ImageAssetId")
    private int ImageAssetId;

    @Id
    @Column(name = "TagId")
    private int TagId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset ImageAsset;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag Tag;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int value) { this.ImageAssetId = value; }
    public int getTagId() { return TagId; }
    public void setTagId(int value) { this.TagId = value; }
    public ImageAsset getImageAsset() { return ImageAsset; }
    public void setImageAsset(ImageAsset value) { this.ImageAsset = value; }
    public Tag getTag() { return Tag; }
    public void setTag(Tag value) { this.Tag = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }
    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }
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
    @Column(name = "PageId")
    private int PageId;

    @Column(name = "PageDirectoryId")
    private int PageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @Column(name = "LocaleId")
    private Integer LocaleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale Locale;

    @Column(name = "UrlPath")
    private String UrlPath;

    @Column(name = "PageTypeId")
    private int PageTypeId;

    @Column(name = "CustomEntityDefinitionCode")
    private String CustomEntityDefinitionCode;

    @Column(name = "PublishStatusCode")
    private String PublishStatusCode;

    @Column(name = "PublishDate")
    private LocalDateTime PublishDate;

    @Column(name = "LastPublishDate")
    private LocalDateTime LastPublishDate;

    @Column(name = "AccessRuleViolationActionId")
    private int AccessRuleViolationActionId;

    @Column(name = "UserAreaCodeForSignInRedirect")
    private String UserAreaCodeForSignInRedirect;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea UserAreaForSignInRedirect;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "Page")
    private List<PageGroupItem> PageGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "Page")
    private List<PageTag> PageTags = new ArrayList<>();

    @OneToMany(mappedBy = "Page")
    private List<PageVersion> PageVersions = new ArrayList<>();

    @OneToMany(mappedBy = "Page")
    private List<PagePublishStatusQuery> PagePublishStatusQueries = new ArrayList<>();

    @OneToMany(mappedBy = "Page")
    private List<PageAccessRule> AccessRules = new ArrayList<>();

    public int getPageId() { return PageId; }
    public void setPageId(int value) { this.PageId = value; }
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int value) { this.PageDirectoryId = value; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory value) { this.PageDirectory = value; }
    public Integer getLocaleId() { return LocaleId; }
    public void setLocaleId(Integer value) { this.LocaleId = value; }
    public Locale getLocale() { return Locale; }
    public void setLocale(Locale value) { this.Locale = value; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String value) { this.UrlPath = value; }
    public int getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(int value) { this.PageTypeId = value; }
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String value) { this.CustomEntityDefinitionCode = value; }
    public String getPublishStatusCode() { return PublishStatusCode; }
    public void setPublishStatusCode(String value) { this.PublishStatusCode = value; }
    public LocalDateTime getPublishDate() { return PublishDate; }
    public void setPublishDate(LocalDateTime value) { this.PublishDate = value; }
    public LocalDateTime getLastPublishDate() { return LastPublishDate; }
    public void setLastPublishDate(LocalDateTime value) { this.LastPublishDate = value; }
    public int getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int value) { this.AccessRuleViolationActionId = value; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String value) { this.UserAreaCodeForSignInRedirect = value; }
    public UserArea getUserAreaForSignInRedirect() { return UserAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea value) { this.UserAreaForSignInRedirect = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }
    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }
    public List<PageGroupItem> getPageGroupItems() { return PageGroupItems; }
    public void setPageGroupItems(List<PageGroupItem> value) { this.PageGroupItems = value; }
    public List<PageTag> getPageTags() { return PageTags; }
    public void setPageTags(List<PageTag> value) { this.PageTags = value; }
    public List<PageVersion> getPageVersions() { return PageVersions; }
    public void setPageVersions(List<PageVersion> value) { this.PageVersions = value; }
    public List<PagePublishStatusQuery> getPagePublishStatusQueries() { return PagePublishStatusQueries; }
    public void setPagePublishStatusQueries(List<PagePublishStatusQuery> value) { this.PagePublishStatusQueries = value; }
    public List<PageAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(List<PageAccessRule> value) { this.AccessRules = value; }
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

    @Column(name = "PageId")
    private int PageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @Column(name = "UserAreaCode")
    private String UserAreaCode;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;

    @Column(name = "RoleId")
    private Integer RoleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageAccessRuleId() { return PageAccessRuleId; }
    public void setPageAccessRuleId(int value) { this.PageAccessRuleId = value; }
    public int getPageId() { return PageId; }
    public void setPageId(int value) { this.PageId = value; }
    public Page getPage() { return Page; }
    public void setPage(Page value) { this.Page = value; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { this.UserAreaCode = value; }
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea value) { this.UserArea = value; }
    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer value) { this.RoleId = value; }
    public Role getRole() { return Role; }
    public void setRole(Role value) { this.Role = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }
    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }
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
    @Column(name = "PageBlockTypeId")
    private int PageBlockTypeId;

    @Column(name = "Name")
    private String Name;

    @Column(name = "Description")
    private String Description;

    @Column(name = "FileName")
    private String FileName;

    @Column(name = "IsArchived")
    private boolean IsArchived;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "UpdateDate")
    private LocalDateTime UpdateDate;

    @OneToMany(mappedBy = "PageBlockType")
    private List<PageBlockTypeTemplate> PageBlockTemplates = new ArrayList<>();

    @OneToMany(mappedBy = "PageBlockType")
    private List<PageVersionBlock> PageVersionBlocks = new ArrayList<>();

    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int value) { this.PageBlockTypeId = value; }
    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }
    public String getDescription() { return Description; }
    public void setDescription(String value) { this.Description = value; }
    public String getFileName() { return FileName; }
    public void setFileName(String value) { this.FileName = value; }
    public boolean getIsArchived() { return IsArchived; }
    public void setIsArchived(boolean value) { this.IsArchived = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { this.UpdateDate = value; }
    public List<PageBlockTypeTemplate> getPageBlockTemplates() { return PageBlockTemplates; }
    public void setPageBlockTemplates(List<PageBlockTypeTemplate> value) { this.PageBlockTemplates = value; }
    public List<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(List<PageVersionBlock> value) { this.PageVersionBlocks = value; }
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

    @Column(name = "PageBlockTypeId")
    private int PageBlockTypeId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType PageBlockType;

    @Column(name = "Name")
    private String Name;

    @Column(name = "Description")
    private String Description;

    @Column(name = "FileName")
    private String FileName;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    public int getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(int value) { this.PageBlockTypeTemplateId = value; }
    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int value) { this.PageBlockTypeId = value; }
    public PageBlockType getPageBlockType() { return PageBlockType; }
    public void setPageBlockType(PageBlockType value) { this.PageBlockType = value; }
    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }
    public String getDescription() { return Description; }
    public void setDescription(String value) { this.Description = value; }
    public String getFileName() { return FileName; }
    public void setFileName(String value) { this.FileName = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }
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
    @Column(name = "PageDirectoryId")
    private int PageDirectoryId;

    @Column(name = "ParentPageDirectoryId")
    private Integer ParentPageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory ParentPageDirectory;

    @Column(name = "Name")
    private String Name;

    @Column(name = "UrlPath")
    private String UrlPath;

    @Column(name = "AccessRuleViolationActionId")
    private Integer AccessRuleViolationActionId;

    @Column(name = "UserAreaCodeForSignInRedirect")
    private String UserAreaCodeForSignInRedirect;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea UserAreaForSignInRedirect;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "PageDirectory")
    private List<Page> Pages = new ArrayList<>();

    @OneToMany(mappedBy = "ParentPageDirectory")
    private List<PageDirectory> ChildPageDirectories = new ArrayList<>();

    @OneToMany(mappedBy = "PageDirectory")
    private List<PageDirectoryLocale> PageDirectoryLocales = new ArrayList<>();

    @OneToMany(mappedBy = "PageDirectory")
    private List<PageDirectoryAccessRule> AccessRules = new ArrayList<>();

    @OneToMany(mappedBy = "DescendantPageDirectory")
    private List<PageDirectoryClosure> AncestorPageDirectories = new ArrayList<>();

    @OneToMany(mappedBy = "AncestorPageDirectory")
    private List<PageDirectoryClosure> DescendantPageDirectories = new ArrayList<>();

    @OneToOne(mappedBy = "PageDirectory", fetch = FetchType.LAZY)
    private PageDirectoryPath PageDirectoryPath;

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int value) { this.PageDirectoryId = value; }
    public Integer getParentPageDirectoryId() { return ParentPageDirectoryId; }
    public void setParentPageDirectoryId(Integer value) { this.ParentPageDirectoryId = value; }
    public PageDirectory getParentPageDirectory() { return ParentPageDirectory; }
    public void setParentPageDirectory(PageDirectory value) { this.ParentPageDirectory = value; }
    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String value) { this.UrlPath = value; }
    public Integer getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(Integer value) { this.AccessRuleViolationActionId = value; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String value) { this.UserAreaCodeForSignInRedirect = value; }
    public UserArea getUserAreaForSignInRedirect() { return UserAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea value) { this.UserAreaForSignInRedirect = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }
    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }
    public List<Page> getPages() { return Pages; }
    public void setPages(List<Page> value) { this.Pages = value; }
    public List<PageDirectory> getChildPageDirectories() { return ChildPageDirectories; }
    public void setChildPageDirectories(List<PageDirectory> value) { this.ChildPageDirectories = value; }
    public List<PageDirectoryLocale> getPageDirectoryLocales() { return PageDirectoryLocales; }
    public void setPageDirectoryLocales(List<PageDirectoryLocale> value) { this.PageDirectoryLocales = value; }
    public List<PageDirectoryAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(List<PageDirectoryAccessRule> value) { this.AccessRules = value; }
    public List<PageDirectoryClosure> getAncestorPageDirectories() { return AncestorPageDirectories; }
    public void setAncestorPageDirectories(List<PageDirectoryClosure> value) { this.AncestorPageDirectories = value; }
    public List<PageDirectoryClosure> getDescendantPageDirectories() { return DescendantPageDirectories; }
    public void setDescendantPageDirectories(List<PageDirectoryClosure> value) { this.DescendantPageDirectories = value; }
    public PageDirectoryPath getPageDirectoryPath() { return PageDirectoryPath; }
    public void setPageDirectoryPath(PageDirectoryPath value) { this.PageDirectoryPath = value; }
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

    @Column(name = "PageDirectoryId")
    private int PageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @Column(name = "UserAreaCode")
    private String UserAreaCode;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;

    @Column(name = "RoleId")
    private Integer RoleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageDirectoryAccessRuleId() { return PageDirectoryAccessRuleId; }
    public void setPageDirectoryAccessRuleId(int value) { this.PageDirectoryAccessRuleId = value; }
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int value) { this.PageDirectoryId = value; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory value) { this.PageDirectory = value; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { this.UserAreaCode = value; }
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea value) { this.UserArea = value; }
    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer value) { this.RoleId = value; }
    public Role getRole() { return Role; }
    public void setRole(Role value) { this.Role = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }
    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }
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

    public PageDirectoryClosureId() {
    }

    public PageDirectoryClosureId(int ancestorPageDirectoryId, int descendantPageDirectoryId) {
        this.AncestorPageDirectoryId = ancestorPageDirectoryId;
        this.DescendantPageDirectoryId = descendantPageDirectoryId;
    }

    public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int value) { this.AncestorPageDirectoryId = value; }
    public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int value) { this.DescendantPageDirectoryId = value; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof PageDirectoryClosureId)) return false;
        PageDirectoryClosureId other = (PageDirectoryClosureId) o;
        return AncestorPageDirectoryId == other.AncestorPageDirectoryId
                && DescendantPageDirectoryId == other.DescendantPageDirectoryId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(AncestorPageDirectoryId, DescendantPageDirectoryId);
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
    @Column(name = "AncestorPageDirectoryId")
    private int AncestorPageDirectoryId;

    @Id
    @Column(name = "DescendantPageDirectoryId")
    private int DescendantPageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "AncestorPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory AncestorPageDirectory;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "DescendantPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory DescendantPageDirectory;

    @Column(name = "Distance")
    private int Distance;

    public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int value) { this.AncestorPageDirectoryId = value; }
    public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int value) { this.DescendantPageDirectoryId = value; }
    public PageDirectory getAncestorPageDirectory() { return AncestorPageDirectory; }
    public void setAncestorPageDirectory(PageDirectory value) { this.AncestorPageDirectory = value; }
    public PageDirectory getDescendantPageDirectory() { return DescendantPageDirectory; }
    public void setDescendantPageDirectory(PageDirectory value) { this.DescendantPageDirectory = value; }
    public int getDistance() { return Distance; }
    public void setDistance(int value) { this.Distance = value; }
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

    @Column(name = "PageDirectoryId")
    private int PageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @Column(name = "LocaleId")
    private int LocaleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale Locale;

    @Column(name = "UrlPath")
    private String UrlPath;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageDirectoryLocaleId() { return PageDirectoryLocaleId; }
    public void setPageDirectoryLocaleId(int value) { this.PageDirectoryLocaleId = value; }
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int value) { this.PageDirectoryId = value; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory value) { this.PageDirectory = value; }
    public int getLocaleId() { return LocaleId; }
    public void setLocaleId(int value) { this.LocaleId = value; }
    public Locale getLocale() { return Locale; }
    public void setLocale(Locale value) { this.Locale = value; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String value) { this.UrlPath = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }
    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }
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
    private int PageDirectoryId;

    @OneToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @Column(name = "Depth")
    private int Depth;

    @Column(name = "FullUrlPath")
    private String FullUrlPath;

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int value) { this.PageDirectoryId = value; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory value) { this.PageDirectory = value; }
    public int getDepth() { return Depth; }
    public void setDepth(int value) { this.Depth = value; }
    public String getFullUrlPath() { return FullUrlPath; }
    public void setFullUrlPath(String value) { this.FullUrlPath = value; }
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
    @Column(name = "PageGroupId")
    private int PageGroupId;

    @Column(name = "GroupName")
    private String GroupName;

    @Column(name = "ParentPageGroupId")
    private Integer ParentGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentPageGroupId", insertable = false, updatable = false)
    private PageGroup ParentPageGroup;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "PageGroup")
    private List<PageGroupItem> PageGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "ParentPageGroup")
    private List<PageGroup> ChildPageGroups = new ArrayList<>();

    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int value) { this.PageGroupId = value; }
    public String getGroupName() { return GroupName; }
    public void setGroupName(String value) { this.GroupName = value; }
    public Integer getParentGroupId() { return ParentGroupId; }
    public void setParentGroupId(Integer value) { this.ParentGroupId = value; }
    public PageGroup getParentPageGroup() { return ParentPageGroup; }
    public void setParentPageGroup(PageGroup value) { this.ParentPageGroup = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }
    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }
    public List<PageGroupItem> getPageGroupItems() { return PageGroupItems; }
    public void setPageGroupItems(List<PageGroupItem> value) { this.PageGroupItems = value; }
    public List<PageGroup> getChildPageGroups() { return ChildPageGroups; }
    public void setChildPageGroups(List<PageGroup> value) { this.ChildPageGroups = value; }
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

    public PageGroupItemId() {
    }

    public PageGroupItemId(int pageId, int pageGroupId) {
        this.PageId = pageId;
        this.PageGroupId = pageGroupId;
    }

    public int getPageId() { return PageId; }
    public void setPageId(int value) { this.PageId = value; }
    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int value) { this.PageGroupId = value; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof PageGroupItemId)) return false;
        PageGroupItemId other = (PageGroupItemId) o;
        return PageId == other.PageId && PageGroupId == other.PageGroupId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(PageId, PageGroupId);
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
    @Column(name = "PageId")
    private int PageId;

    @Id
    @Column(name = "PageGroupId")
    private int PageGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageGroupId", insertable = false, updatable = false)
    private PageGroup PageGroup;

    @Column(name = "Ordering")
    private int Ordering;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageId() { return PageId; }
    public void setPageId(int value) { this.PageId = value; }
    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int value) { this.PageGroupId = value; }
    public Page getPage() { return Page; }
    public void setPage(Page value) { this.Page = value; }
    public PageGroup getPageGroup() { return PageGroup; }
    public void setPageGroup(PageGroup value) { this.PageGroup = value; }
    public int getOrdering() { return Ordering; }
    public void setOrdering(int value) { this.Ordering = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }
    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }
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

    public PagePublishStatusQueryId() {
    }

    public PagePublishStatusQueryId(int pageId, short publishStatusQueryId) {
        this.PageId = pageId;
        this.PublishStatusQueryId = publishStatusQueryId;
    }

    public int getPageId() { return PageId; }
    public void setPageId(int value) { this.PageId = value; }
    public short getPublishStatusQueryId() { return PublishStatusQueryId; }
    public void setPublishStatusQueryId(short value) { this.PublishStatusQueryId = value; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof PagePublishStatusQueryId)) return false;
        PagePublishStatusQueryId other = (PagePublishStatusQueryId) o;
        return PageId == other.PageId && PublishStatusQueryId == other.PublishStatusQueryId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(PageId, PublishStatusQueryId);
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
    @Column(name = "PageId")
    private int PageId;

    @Id
    @Column(name = "PublishStatusQueryId")
    private short PublishStatusQueryId;

    @Column(name = "PageVersionId")
    private int PageVersionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion PageVersion;

    public int getPageId() { return PageId; }
    public void setPageId(int value) { this.PageId = value; }
    public short getPublishStatusQueryId() { return PublishStatusQueryId; }
    public void setPublishStatusQueryId(short value) { this.PublishStatusQueryId = value; }
    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int value) { this.PageVersionId = value; }
    public Page getPage() { return Page; }
    public void setPage(Page value) { this.Page = value; }
    public PageVersion getPageVersion() { return PageVersion; }
    public void setPageVersion(PageVersion value) { this.PageVersion = value; }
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

    public PageTagId() {
    }

    public PageTagId(int pageId, int tagId) {
        this.PageId = pageId;
        this.TagId = tagId;
    }

    public int getPageId() { return PageId; }
    public void setPageId(int value) { this.PageId = value; }
    public int getTagId() { return TagId; }
    public void setTagId(int value) { this.TagId = value; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof PageTagId)) return false;
        PageTagId other = (PageTagId) o;
        return PageId == other.PageId && TagId == other.TagId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(PageId, TagId);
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
    @Column(name = "PageId")
    private int PageId;

    @Id
    @Column(name = "TagId")
    private int TagId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag Tag;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageId() { return PageId; }
    public void setPageId(int value) { this.PageId = value; }
    public int getTagId() { return TagId; }
    public void setTagId(int value) { this.TagId = value; }
    public Page getPage() { return Page; }
    public void setPage(Page value) { this.Page = value; }
    public Tag getTag() { return Tag; }
    public void setTag(Tag value) { this.Tag = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }
    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }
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
    @Column(name = "PageTemplateId")
    private int PageTemplateId;

    @Column(name = "PageTypeId")
    private int PageTypeId;

    @Column(name = "FileName")
    private String FileName;

    @Column(name = "FullPath")
    private String FullPath;

    @Column(name = "Name")
    private String Name;

    @Column(name = "Description")
    private String Description;

    @Column(name = "CustomEntityDefinitionCode")
    private String CustomEntityDefinitionCode;

    @Column(name = "CustomEntityModelType")
    private String CustomEntityModelType;

    @Column(name = "IsArchived")
    private boolean IsArchived;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "UpdateDate")
    private LocalDateTime UpdateDate;

    @OneToMany(mappedBy = "PageTemplate")
    private List<PageTemplateRegion> PageTemplateRegions = new ArrayList<>();

    @OneToMany(mappedBy = "PageTemplate")
    private List<PageVersion> PageVersions = new ArrayList<>();

    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int value) { this.PageTemplateId = value; }
    public int getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(int value) { this.PageTypeId = value; }
    public String getFileName() { return FileName; }
    public void setFileName(String value) { this.FileName = value; }
    public String getFullPath() { return FullPath; }
    public void setFullPath(String value) { this.FullPath = value; }
    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }
    public String getDescription() { return Description; }
    public void setDescription(String value) { this.Description = value; }
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String value) { this.CustomEntityDefinitionCode = value; }
    public String getCustomEntityModelType() { return CustomEntityModelType; }
    public void setCustomEntityModelType(String value) { this.CustomEntityModelType = value; }
    public boolean getIsArchived() { return IsArchived; }
    public void setIsArchived(boolean value) { this.IsArchived = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { this.UpdateDate = value; }
    public List<PageTemplateRegion> getPageTemplateRegions() { return PageTemplateRegions; }
    public void setPageTemplateRegions(List<PageTemplateRegion> value) { this.PageTemplateRegions = value; }
    public List<PageVersion> getPageVersions() { return PageVersions; }
    public void setPageVersions(List<PageVersion> value) { this.PageVersions = value; }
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
    @Column(name = "PageTemplateRegionId")
    private int PageTemplateRegionId;

    @Column(name = "PageTemplateId")
    private int PageTemplateId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate PageTemplate;

    @Column(name = "Name")
    private String Name;

    @Column(name = "IsCustomEntityRegion")
    private boolean IsCustomEntityRegion;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "UpdateDate")
    private LocalDateTime UpdateDate;

    @OneToMany(mappedBy = "PageTemplateRegion")
    private List<PageVersionBlock> PageVersionBlocks = new ArrayList<>();

    public int getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(int value) { this.PageTemplateRegionId = value; }
    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int value) { this.PageTemplateId = value; }
    public PageTemplate getPageTemplate() { return PageTemplate; }
    public void setPageTemplate(PageTemplate value) { this.PageTemplate = value; }
    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }
    public boolean getIsCustomEntityRegion() { return IsCustomEntityRegion; }
    public void setIsCustomEntityRegion(boolean value) { this.IsCustomEntityRegion = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { this.UpdateDate = value; }
    public List<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(List<PageVersionBlock> value) { this.PageVersionBlocks = value; }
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
    @Column(name = "PageVersionId")
    private int PageVersionId;

    @Column(name = "PageId")
    private int PageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @Column(name = "PageTemplateId")
    private int PageTemplateId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate PageTemplate;

    @Column(name = "DisplayVersion")
    private int DisplayVersion;

    @Column(name = "Title")
    private String Title;

    @Column(name = "MetaDescription")
    private String MetaDescription;

    @Column(name = "WorkFlowStatusId")
    private int WorkFlowStatusId;

    @Column(name = "ExcludeFromSitemap")
    private boolean ExcludeFromSitemap;

    @Column(name = "OpenGraphTitle")
    private String OpenGraphTitle;

    @Column(name = "OpenGraphDescription")
    private String OpenGraphDescription;

    @Column(name = "OpenGraphImageId")
    private Integer OpenGraphImageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "OpenGraphImageId", insertable = false, updatable = false)
    private ImageAsset OpenGraphImageAsset;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "PageVersion")
    private List<PagePublishStatusQuery> PagePublishStatusQueries = new ArrayList<>();

    @OneToMany(mappedBy = "PageVersion")
    private List<PageVersionBlock> PageVersionBlocks = new ArrayList<>();

    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int value) { this.PageVersionId = value; }
    public int getPageId() { return PageId; }
    public void setPageId(int value) { this.PageId = value; }
    public Page getPage() { return Page; }
    public void setPage(Page value) { this.Page = value; }
    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int value) { this.PageTemplateId = value; }
    public PageTemplate getPageTemplate() { return PageTemplate; }
    public void setPageTemplate(PageTemplate value) { this.PageTemplate = value; }
    public int getDisplayVersion() { return DisplayVersion; }
    public void setDisplayVersion(int value) { this.DisplayVersion = value; }
    public String getTitle() { return Title; }
    public void setTitle(String value) { this.Title = value; }
    public String getMetaDescription() { return MetaDescription; }
    public void setMetaDescription(String value) { this.MetaDescription = value; }
    public int getWorkFlowStatusId() { return WorkFlowStatusId; }
    public void setWorkFlowStatusId(int value) { this.WorkFlowStatusId = value; }
    public boolean getExcludeFromSitemap() { return ExcludeFromSitemap; }
    public void setExcludeFromSitemap(boolean value) { this.ExcludeFromSitemap = value; }
    public String getOpenGraphTitle() { return OpenGraphTitle; }
    public void setOpenGraphTitle(String value) { this.OpenGraphTitle = value; }
    public String getOpenGraphDescription() { return OpenGraphDescription; }
    public void setOpenGraphDescription(String value) { this.OpenGraphDescription = value; }
    public Integer getOpenGraphImageId() { return OpenGraphImageId; }
    public void setOpenGraphImageId(Integer value) { this.OpenGraphImageId = value; }
    public ImageAsset getOpenGraphImageAsset() { return OpenGraphImageAsset; }
    public void setOpenGraphImageAsset(ImageAsset value) { this.OpenGraphImageAsset = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }
    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }
    public List<PagePublishStatusQuery> getPagePublishStatusQueries() { return PagePublishStatusQueries; }
    public void setPagePublishStatusQueries(List<PagePublishStatusQuery> value) { this.PagePublishStatusQueries = value; }
    public List<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(List<PageVersionBlock> value) { this.PageVersionBlocks = value; }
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

    @Column(name = "PageVersionId")
    private int PageVersionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion PageVersion;

    @Column(name = "PageTemplateRegionId")
    private int PageTemplateRegionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageTemplateRegionId", insertable = false, updatable = false)
    private PageTemplateRegion PageTemplateRegion;

    @Column(name = "PageBlockTypeId")
    private int PageBlockTypeId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType PageBlockType;

    @Column(name = "SerializedData")
    private String SerializedData;

    @Column(name = "Ordering")
    private int Ordering;

    @Column(name = "PageBlockTypeTemplateId")
    private Integer PageBlockTypeTemplateId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeTemplateId", insertable = false, updatable = false)
    private PageBlockTypeTemplate PageBlockTypeTemplate;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @Column(name = "UpdateDate")
    private LocalDateTime UpdateDate;

    public int getPageVersionBlockId() { return PageVersionBlockId; }
    public void setPageVersionBlockId(int value) { this.PageVersionBlockId = value; }
    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int value) { this.PageVersionId = value; }
    public PageVersion getPageVersion() { return PageVersion; }
    public void setPageVersion(PageVersion value) { this.PageVersion = value; }
    public int getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(int value) { this.PageTemplateRegionId = value; }
    public PageTemplateRegion getPageTemplateRegion() { return PageTemplateRegion; }
    public void setPageTemplateRegion(PageTemplateRegion value) { this.PageTemplateRegion = value; }
    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int value) { this.PageBlockTypeId = value; }
    public PageBlockType getPageBlockType() { return PageBlockType; }
    public void setPageBlockType(PageBlockType value) { this.PageBlockType = value; }
    public String getSerializedData() { return SerializedData; }
    public void setSerializedData(String value) { this.SerializedData = value; }
    public int getOrdering() { return Ordering; }
    public void setOrdering(int value) { this.Ordering = value; }
    public Integer getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(Integer value) { this.PageBlockTypeTemplateId = value; }
    public PageBlockTypeTemplate getPageBlockTypeTemplate() { return PageBlockTypeTemplate; }
    public void setPageBlockTypeTemplate(PageBlockTypeTemplate value) { this.PageBlockTypeTemplate = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }
    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { this.UpdateDate = value; }
}
```

FILE: AuthenticateUserCredentialsGetUser.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AuthenticateUserCredentialsGetUser {

    private static final String JPQL = "SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UniqueUsername = :uniqueUsername";

    public static TypedQuery<User> authenticateUserCredentialsGetUser(EntityManager em, String userAreaCode, String uniqueUsername) {
        TypedQuery<User> query = em.createQuery(JPQL, User.class);
        query.setParameter("userAreaCode", userAreaCode);
        query.setParameter("uniqueUsername", uniqueUsername);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: AuthenticateUserCredentialsGetUser.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UniqueUsername = :uniqueUsername
```

FILE: GetAllActiveLocales.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllActiveLocales {

    private static final String JPQL = "SELECT l FROM Locale l WHERE l.IsActive = true ORDER BY l.LocaleName";

    public static TypedQuery<Locale> getAllActiveLocales(EntityManager em) {
        return em.createQuery(JPQL, Locale.class);
    }
}
```

FILE: GetAllActiveLocales.jpql | JpqlQuery
```
SELECT l FROM Locale l WHERE l.IsActive = true ORDER BY l.LocaleName
```

FILE: GetAllPageBlockTypeSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageBlockTypeSummaries {

    private static final String JPQL = "SELECT DISTINCT p FROM PageBlockType p LEFT JOIN FETCH p.PageBlockTemplates WHERE p.IsArchived = false ORDER BY p.Name";

    public static TypedQuery<PageBlockType> getAllPageBlockTypeSummaries(EntityManager em) {
        return em.createQuery(JPQL, PageBlockType.class);
    }
}
```

FILE: GetAllPageBlockTypeSummaries.jpql | JpqlQuery
```
SELECT DISTINCT p FROM PageBlockType p LEFT JOIN FETCH p.PageBlockTemplates WHERE p.IsArchived = false ORDER BY p.Name
```

FILE: GetAllPageDirectoryRoutes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageDirectoryRoutes {

    private static final String JPQL = "SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules LEFT JOIN FETCH d.PageDirectoryLocales";

    public static TypedQuery<PageDirectory> getAllPageDirectoryRoutes(EntityManager em) {
        return em.createQuery(JPQL, PageDirectory.class);
    }
}
```

FILE: GetAllPageDirectoryRoutes.jpql | JpqlQuery
```
SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules LEFT JOIN FETCH d.PageDirectoryLocales
```

FILE: GetAllPageGroupMicroSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupMicroSummaries {

    private static final String JPQL = "SELECT g.GroupName, g.PageGroupId, g.ParentGroupId FROM PageGroup g ORDER BY g.GroupName";

    public static Query getAllPageGroupMicroSummaries(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: GetAllPageGroupMicroSummaries.jpql | JpqlQuery
```
SELECT g.GroupName, g.PageGroupId, g.ParentGroupId FROM PageGroup g ORDER BY g.GroupName
```

FILE: GetAllPageGroupSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupSummaries {

    private static final String JPQL = "SELECT g, c, SIZE(g.PageGroupItems) FROM PageGroup g JOIN g.Creator c ORDER BY g.GroupName";

    public static Query getAllPageGroupSummaries(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: GetAllPageGroupSummaries.jpql | JpqlQuery
```
SELECT g, c, SIZE(g.PageGroupItems) FROM PageGroup g JOIN g.Creator c ORDER BY g.GroupName
```

FILE: GetAllPageTemplateMicroSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageTemplateMicroSummaries {

    private static final String JPQL = "SELECT t FROM PageTemplate t WHERE t.IsArchived = false ORDER BY t.FileName";

    public static TypedQuery<PageTemplate> getAllPageTemplateMicroSummaries(EntityManager em) {
        return em.createQuery(JPQL, PageTemplate.class);
    }
}
```

FILE: GetAllPageTemplateMicroSummaries.jpql | JpqlQuery
```
SELECT t FROM PageTemplate t WHERE t.IsArchived = false ORDER BY t.FileName
```

FILE: GetPageAccessRuleSetDetailsByPageId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageId {

    private static final String JPQL = "SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :pageId";

    public static TypedQuery<Page> getPageAccessRuleSetDetailsByPageId(EntityManager em, int pageId) {
        TypedQuery<Page> query = em.createQuery(JPQL, Page.class);
        query.setParameter("pageId", pageId);
        return query;
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageId.jpql | JpqlQuery
```
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :pageId
```

FILE: GetPageAccessRuleSetDetailsByPageIdInheritedRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageIdInheritedRules {

    private static final String JPQL = "SELECT DISTINCT c FROM PageDirectoryClosure c JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules LEFT JOIN FETCH a.PageDirectoryPath WHERE c.DescendantPageDirectoryId = :pageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC";

    public static TypedQuery<PageDirectoryClosure> getPageAccessRuleSetDetailsByPageIdInheritedRules(EntityManager em, int pageDirectoryId) {
        TypedQuery<PageDirectoryClosure> query = em.createQuery(JPQL, PageDirectoryClosure.class);
        query.setParameter("pageDirectoryId", pageDirectoryId);
        return query;
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdInheritedRules.jpql | JpqlQuery
```
SELECT DISTINCT c FROM PageDirectoryClosure c JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules LEFT JOIN FETCH a.PageDirectoryPath WHERE c.DescendantPageDirectoryId = :pageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC
```

FILE: GetPageDetailsById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDetailsById {

    private static final String JPQL = "SELECT v FROM PageVersion v JOIN FETCH v.Creator JOIN FETCH v.PageTemplate t JOIN FETCH v.Page p JOIN FETCH p.Creator LEFT JOIN FETCH v.OpenGraphImageAsset g LEFT JOIN FETCH g.Creator WHERE t.IsArchived = false AND v.PageId = :id ORDER BY CASE WHEN v.WorkFlowStatusId = 0 THEN 0 WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 2 END, v.CreateDate DESC";

    public static TypedQuery<PageVersion> getPageDetailsById(EntityManager em, int id) {
        TypedQuery<PageVersion> query = em.createQuery(JPQL, PageVersion.class);
        query.setParameter("id", id);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: GetPageDetailsById.jpql | JpqlQuery
```
SELECT v FROM PageVersion v JOIN FETCH v.Creator JOIN FETCH v.PageTemplate t JOIN FETCH v.Page p JOIN FETCH p.Creator LEFT JOIN FETCH v.OpenGraphImageAsset g LEFT JOIN FETCH g.Creator WHERE t.IsArchived = false AND v.PageId = :id ORDER BY CASE WHEN v.WorkFlowStatusId = 0 THEN 0 WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 2 END, v.CreateDate DESC
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryId {

    private static final String JPQL = "SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules WHERE d.PageDirectoryId = :pageDirectoryId";

    public static TypedQuery<PageDirectory> getPageDirectoryAccessDetailsByPageDirectoryId(EntityManager em, int pageDirectoryId) {
        TypedQuery<PageDirectory> query = em.createQuery(JPQL, PageDirectory.class);
        query.setParameter("pageDirectoryId", pageDirectoryId);
        return query;
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId.jpql | JpqlQuery
```
SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules WHERE d.PageDirectoryId = :pageDirectoryId
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdInheritedRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryIdInheritedRules {

    private static final String JPQL = "SELECT DISTINCT c FROM PageDirectoryClosure c JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules LEFT JOIN FETCH a.PageDirectoryPath WHERE c.DescendantPageDirectoryId = :pageDirectoryId AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC";

    public static TypedQuery<PageDirectoryClosure> getPageDirectoryAccessDetailsByPageDirectoryIdInheritedRules(EntityManager em, int pageDirectoryId) {
        TypedQuery<PageDirectoryClosure> query = em.createQuery(JPQL, PageDirectoryClosure.class);
        query.setParameter("pageDirectoryId", pageDirectoryId);
        return query;
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdInheritedRules.jpql | JpqlQuery
```
SELECT DISTINCT c FROM PageDirectoryClosure c JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules LEFT JOIN FETCH a.PageDirectoryPath WHERE c.DescendantPageDirectoryId = :pageDirectoryId AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageDirectoryEntityMicroSummariesByIdRange {

    private static final String JPQL = "SELECT d.PageDirectoryId, COALESCE(d.Name, d.UrlPath) FROM PageDirectory d WHERE d.PageDirectoryId IN :pageDirectoryIds";

    public static Query getPageDirectoryEntityMicroSummariesByIdRange(EntityManager em, Collection<Integer> pageDirectoryIds) {
        Query query = em.createQuery(JPQL);
        query.setParameter("pageDirectoryIds", pageDirectoryIds);
        return query;
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRange.jpql | JpqlQuery
```
SELECT d.PageDirectoryId, COALESCE(d.Name, d.UrlPath) FROM PageDirectory d WHERE d.PageDirectoryId IN :pageDirectoryIds
```

FILE: GetPageDirectoryTree.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageDirectoryTree {

    private static final String JPQL = "SELECT c, d, SIZE(d.Pages) FROM PageDirectory d JOIN d.Creator c";

    public static Query getPageDirectoryTree(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: GetPageDirectoryTree.jpql | JpqlQuery
```
SELECT c, d, SIZE(d.Pages) FROM PageDirectory d JOIN d.Creator c
```

FILE: GetPageRegionDetailsByPageVersionId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRegionDetailsByPageVersionId {

    private static final String JPQL = "SELECT b FROM PageVersionBlock b JOIN b.PageBlockType t WHERE t.IsArchived = false AND b.PageVersionId = :pageVersionId";

    public static TypedQuery<PageVersionBlock> getPageRegionDetailsByPageVersionId(EntityManager em, int pageVersionId) {
        TypedQuery<PageVersionBlock> query = em.createQuery(JPQL, PageVersionBlock.class);
        query.setParameter("pageVersionId", pageVersionId);
        return query;
    }
}
```

FILE: GetPageRegionDetailsByPageVersionId.jpql | JpqlQuery
```
SELECT b FROM PageVersionBlock b JOIN b.PageBlockType t WHERE t.IsArchived = false AND b.PageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdSpecificVersion.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByIdSpecificVersion {

    private static final String JPQL = "SELECT v FROM PageVersion v JOIN FETCH v.Page JOIN FETCH v.PageTemplate t LEFT JOIN FETCH v.OpenGraphImageAsset WHERE t.IsArchived = false AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId";

    public static TypedQuery<PageVersion> getPageRenderDetailsByIdSpecificVersion(EntityManager em, int pageId, int pageVersionId) {
        TypedQuery<PageVersion> query = em.createQuery(JPQL, PageVersion.class);
        query.setParameter("pageId", pageId);
        query.setParameter("pageVersionId", pageVersionId);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: GetPageRenderDetailsByIdSpecificVersion.jpql | JpqlQuery
```
SELECT v FROM PageVersion v JOIN FETCH v.Page JOIN FETCH v.PageTemplate t LEFT JOIN FETCH v.OpenGraphImageAsset WHERE t.IsArchived = false AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdPageBlocks.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByIdPageBlocks {

    private static final String JPQL = "SELECT b FROM PageVersionBlock b JOIN b.PageBlockType t WHERE t.IsArchived = false AND b.PageVersionId = :pageVersionId";

    public static TypedQuery<PageVersionBlock> getPageRenderDetailsByIdPageBlocks(EntityManager em, int pageVersionId) {
        TypedQuery<PageVersionBlock> query = em.createQuery(JPQL, PageVersionBlock.class);
        query.setParameter("pageVersionId", pageVersionId);
        return query;
    }
}
```

FILE: GetPageRenderDetailsByIdPageBlocks.jpql | JpqlQuery
```
SELECT b FROM PageVersionBlock b JOIN b.PageBlockType t WHERE t.IsArchived = false AND b.PageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdRange.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetPageRenderDetailsByIdRange {

    private static final String JPQL = "SELECT b FROM PageVersionBlock b JOIN b.PageBlockType t WHERE t.IsArchived = false AND b.PageVersionId IN :versionIds";

    public static TypedQuery<PageVersionBlock> getPageRenderDetailsByIdRange(EntityManager em, Collection<Integer> versionIds) {
        TypedQuery<PageVersionBlock> query = em.createQuery(JPQL, PageVersionBlock.class);
        query.setParameter("versionIds", versionIds);
        return query;
    }
}
```

FILE: GetPageRenderDetailsByIdRange.jpql | JpqlQuery
```
SELECT b FROM PageVersionBlock b JOIN b.PageBlockType t WHERE t.IsArchived = false AND b.PageVersionId IN :versionIds
```

FILE: GetPageRenderSummaryById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderSummaryById {

    private static final String JPQL = "SELECT v FROM PageVersion v LEFT JOIN FETCH v.OpenGraphImageAsset JOIN v.PageTemplate t WHERE t.IsArchived = false AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId";

    public static TypedQuery<PageVersion> getPageRenderSummaryById(EntityManager em, int pageId, int pageVersionId) {
        TypedQuery<PageVersion> query = em.createQuery(JPQL, PageVersion.class);
        query.setParameter("pageId", pageId);
        query.setParameter("pageVersionId", pageVersionId);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: GetPageRenderSummaryById.jpql | JpqlQuery
```
SELECT v FROM PageVersion v LEFT JOIN FETCH v.OpenGraphImageAsset JOIN v.PageTemplate t WHERE t.IsArchived = false AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId
```

FILE: GetPageRouteLookupPages.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupPages {

    private static final String JPQL = "SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules";

    public static TypedQuery<Page> getPageRouteLookupPages(EntityManager em) {
        return em.createQuery(JPQL, Page.class);
    }
}
```

FILE: GetPageRouteLookupPages.jpql | JpqlQuery
```
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules
```

FILE: GetPageRouteLookupPageVersions.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupPageVersions {

    private static final String JPQL = "SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId FROM PageVersion v JOIN v.PageTemplate t WHERE t.IsArchived = false";

    public static Query getPageRouteLookupPageVersions(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: GetPageRouteLookupPageVersions.jpql | JpqlQuery
```
SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId FROM PageVersion v JOIN v.PageTemplate t WHERE t.IsArchived = false
```

FILE: GetPageRouteLookupPageTemplates.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupPageTemplates {

    private static final String JPQL = "SELECT t.PageTemplateId, CASE WHEN EXISTS (SELECT r FROM PageTemplateRegion r WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = false) THEN true ELSE false END, CASE WHEN EXISTS (SELECT r2 FROM PageTemplateRegion r2 WHERE r2.PageTemplateId = t.PageTemplateId AND r2.IsCustomEntityRegion = true) THEN true ELSE false END FROM PageTemplate t WHERE t.IsArchived = false";

    public static Query getPageRouteLookupPageTemplates(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: GetPageRouteLookupPageTemplates.jpql | JpqlQuery
```
SELECT t.PageTemplateId, CASE WHEN EXISTS (SELECT r FROM PageTemplateRegion r WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = false) THEN true ELSE false END, CASE WHEN EXISTS (SELECT r2 FROM PageTemplateRegion r2 WHERE r2.PageTemplateId = t.PageTemplateId AND r2.IsCustomEntityRegion = true) THEN true ELSE false END FROM PageTemplate t WHERE t.IsArchived = false
```

FILE: GetPageRouteLookupAccessRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupAccessRules {

    private static final String JPQL = "SELECT r FROM PageAccessRule r ORDER BY r.UserAreaCode, r.RoleId";

    public static TypedQuery<PageAccessRule> getPageRouteLookupAccessRules(EntityManager em) {
        return em.createQuery(JPQL, PageAccessRule.class);
    }
}
```

FILE: GetPageRouteLookupAccessRules.jpql | JpqlQuery
```
SELECT r FROM PageAccessRule r ORDER BY r.UserAreaCode, r.RoleId
```

FILE: GetPageSummariesByIdRange.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetPageSummariesByIdRange {

    private static final String JPQL = "SELECT pg FROM PagePublishStatusQuery q JOIN q.Page pg JOIN q.PageVersion v JOIN v.PageTemplate t WHERE q.PublishStatusQueryId = :publishStatusQueryId AND t.IsArchived = false AND q.PageId IN :pageIds";

    public static TypedQuery<Page> getPageSummariesByIdRange(EntityManager em, short publishStatusQueryId, Collection<Integer> pageIds) {
        TypedQuery<Page> query = em.createQuery(JPQL, Page.class);
        query.setParameter("publishStatusQueryId", publishStatusQueryId);
        query.setParameter("pageIds", pageIds);
        return query;
    }
}
```

FILE: GetPageSummariesByIdRange.jpql | JpqlQuery
```
SELECT pg FROM PagePublishStatusQuery q JOIN q.Page pg JOIN q.PageVersion v JOIN v.PageTemplate t WHERE q.PublishStatusQueryId = :publishStatusQueryId AND t.IsArchived = false AND q.PageId IN :pageIds
```

FILE: GetPageTemplateDetailsById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageTemplateDetailsById {

    private static final String JPQL = "SELECT DISTINCT t FROM PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions WHERE t.PageTemplateId = :pageTemplateId";

    public static TypedQuery<PageTemplate> getPageTemplateDetailsById(EntityManager em, int pageTemplateId) {
        TypedQuery<PageTemplate> query = em.createQuery(JPQL, PageTemplate.class);
        query.setParameter("pageTemplateId", pageTemplateId);
        return query;
    }
}
```

FILE: GetPageTemplateDetailsById.jpql | JpqlQuery
```
SELECT DISTINCT t FROM PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions WHERE t.PageTemplateId = :pageTemplateId
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageVersionBlockEntityMicroSummariesByIdRange {

    private static final String JPQL = "SELECT b.PageVersionBlockId, v.PageId, v.Title, CASE WHEN v.PagePublishStatusQueries IS EMPTY THEN true ELSE false END FROM PageVersionBlock b JOIN b.PageBlockType t JOIN b.PageVersion v WHERE t.IsArchived = false AND b.PageVersionBlockId IN :pageVersionBlockIds";

    public static Query getPageVersionBlockEntityMicroSummariesByIdRange(EntityManager em, Collection<Integer> pageVersionBlockIds) {
        Query query = em.createQuery(JPQL);
        query.setParameter("pageVersionBlockIds", pageVersionBlockIds);
        return query;
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRange.jpql | JpqlQuery
```
SELECT b.PageVersionBlockId, v.PageId, v.Title, CASE WHEN v.PagePublishStatusQueries IS EMPTY THEN true ELSE false END FROM PageVersionBlock b JOIN b.PageBlockType t JOIN b.PageVersion v WHERE t.IsArchived = false AND b.PageVersionBlockId IN :pageVersionBlockIds
```

FILE: GetPageVersionBlockRenderDetailsByIdBlock.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockRenderDetailsByIdBlock {

    private static final String JPQL = "SELECT b, t.FileName FROM PageVersionBlock b JOIN b.PageBlockType t WHERE t.IsArchived = false AND b.PageVersionBlockId = :pageVersionBlockId";

    public static Query getPageVersionBlockRenderDetailsByIdBlock(EntityManager em, int pageVersionBlockId) {
        Query query = em.createQuery(JPQL);
        query.setParameter("pageVersionBlockId", pageVersionBlockId);
        query.setMaxResults(2);
        return query;
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdBlock.jpql | JpqlQuery
```
SELECT b, t.FileName FROM PageVersionBlock b JOIN b.PageBlockType t WHERE t.IsArchived = false AND b.PageVersionBlockId = :pageVersionBlockId
```

FILE: GetPageVersionBlockRenderDetailsByIdOrderedBlockIds.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockRenderDetailsByIdOrderedBlockIds {

    private static final String JPQL = "SELECT b.PageVersionBlockId FROM PageVersionBlock b JOIN b.PageBlockType t WHERE t.IsArchived = false AND b.PageVersionId = :pageVersionId AND b.PageTemplateRegionId = :pageTemplateRegionId ORDER BY b.Ordering";

    public static Query getPageVersionBlockRenderDetailsByIdOrderedBlockIds(EntityManager em, int pageVersionId, int pageTemplateRegionId) {
        Query query = em.createQuery(JPQL);
        query.setParameter("pageVersionId", pageVersionId);
        query.setParameter("pageTemplateRegionId", pageTemplateRegionId);
        return query;
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdOrderedBlockIds.jpql | JpqlQuery
```
SELECT b.PageVersionBlockId FROM PageVersionBlock b JOIN b.PageBlockType t WHERE t.IsArchived = false AND b.PageVersionId = :pageVersionId AND b.PageTemplateRegionId = :pageTemplateRegionId ORDER BY b.Ordering
```

FILE: GetPageVersionEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageVersionEntityMicroSummariesByIdRange {

    private static final String JPQL = "SELECT v.PageVersionId, v.PageId, v.Title, CASE WHEN v.PagePublishStatusQueries IS EMPTY THEN true ELSE false END FROM PageVersion v WHERE v.PageVersionId IN :pageVersionIds";

    public static Query getPageVersionEntityMicroSummariesByIdRange(EntityManager em, Collection<Integer> pageVersionIds) {
        Query query = em.createQuery(JPQL);
        query.setParameter("pageVersionIds", pageVersionIds);
        return query;
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRange.jpql | JpqlQuery
```
SELECT v.PageVersionId, v.PageId, v.Title, CASE WHEN v.PagePublishStatusQueries IS EMPTY THEN true ELSE false END FROM PageVersion v WHERE v.PageVersionId IN :pageVersionIds
```

FILE: GetPageVersionSummariesByPageId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionSummariesByPageId {

    private static final String JPQL = "SELECT v FROM PageVersion v JOIN FETCH v.Creator JOIN FETCH v.PageTemplate t LEFT JOIN FETCH v.OpenGraphImageAsset WHERE t.IsArchived = false AND v.PageId = :id ORDER BY CASE WHEN v.WorkFlowStatusId = 0 THEN 0 ELSE 1 END, v.CreateDate DESC";

    public static TypedQuery<PageVersion> getPageVersionSummariesByPageId(EntityManager em, int id) {
        TypedQuery<PageVersion> query = em.createQuery(JPQL, PageVersion.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetPageVersionSummariesByPageId.jpql | JpqlQuery
```
SELECT v FROM PageVersion v JOIN FETCH v.Creator JOIN FETCH v.PageTemplate t LEFT JOIN FETCH v.OpenGraphImageAsset WHERE t.IsArchived = false AND v.PageId = :id ORDER BY CASE WHEN v.WorkFlowStatusId = 0 THEN 0 ELSE 1 END, v.CreateDate DESC
```

FILE: GetRoleDetailsByRoleCode.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetRoleDetailsByRoleCode {

    private static final String JPQL = "SELECT r FROM Role r WHERE r.RoleCode IS NOT NULL";

    public static TypedQuery<Role> getRoleDetailsByRoleCode(EntityManager em) {
        return em.createQuery(JPQL, Role.class);
    }
}
```

FILE: GetRoleDetailsByRoleCode.jpql | JpqlQuery
```
SELECT r FROM Role r WHERE r.RoleCode IS NOT NULL
```

FILE: GetUpdateCurrentUserCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdateCurrentUserCommandById {

    private static final String JPQL = "SELECT u.Email, u.FirstName, u.LastName FROM User u WHERE u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UserId = :userId";

    public static Query getUpdateCurrentUserCommandById(EntityManager em, int userId) {
        Query query = em.createQuery(JPQL);
        query.setParameter("userId", userId);
        query.setMaxResults(2);
        return query;
    }
}
```

FILE: GetUpdateCurrentUserCommandById.jpql | JpqlQuery
```
SELECT u.Email, u.FirstName, u.LastName FROM User u WHERE u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UserId = :userId
```

FILE: GetUpdatePageAccessRuleSetCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageAccessRuleSetCommandById {

    private static final String JPQL = "SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :id";

    public static TypedQuery<Page> getUpdatePageAccessRuleSetCommandById(EntityManager em, int id) {
        TypedQuery<Page> query = em.createQuery(JPQL, Page.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandById.jpql | JpqlQuery
```
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :id
```

FILE: GetUpdatePageCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageCommandById {

    private static final String JPQL = "SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.PageTags pt LEFT JOIN FETCH pt.Tag WHERE p.PageId = :id";

    public static TypedQuery<Page> getUpdatePageCommandById(EntityManager em, int id) {
        TypedQuery<Page> query = em.createQuery(JPQL, Page.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetUpdatePageCommandById.jpql | JpqlQuery
```
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.PageTags pt LEFT JOIN FETCH pt.Tag WHERE p.PageId = :id
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryAccessRuleSetCommandById {

    private static final String JPQL = "SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules WHERE d.PageDirectoryId = :id";

    public static TypedQuery<PageDirectory> getUpdatePageDirectoryAccessRuleSetCommandById(EntityManager em, int id) {
        TypedQuery<PageDirectory> query = em.createQuery(JPQL, PageDirectory.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandById.jpql | JpqlQuery
```
SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules WHERE d.PageDirectoryId = :id
```

FILE: GetUpdatePageDirectoryCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryCommandById {

    private static final String JPQL = "SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :id";

    public static TypedQuery<PageDirectory> getUpdatePageDirectoryCommandById(EntityManager em, int id) {
        TypedQuery<PageDirectory> query = em.createQuery(JPQL, PageDirectory.class);
        query.setParameter("id", id);
        query.setMaxResults(2);
        return query;
    }
}
```

FILE: GetUpdatePageDirectoryCommandById.jpql | JpqlQuery
```
SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :id
```

FILE: GetUpdatePageDraftVersionCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageDraftVersionCommandById {

    private static final String JPQL = "SELECT v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, v.PageId, CASE WHEN v.ExcludeFromSitemap = false THEN true ELSE false END, v.Title FROM PageVersion v JOIN v.PageTemplate t WHERE t.IsArchived = false AND v.PageId = :id AND v.WorkFlowStatusId = :draft";

    public static Query getUpdatePageDraftVersionCommandById(EntityManager em, int id, int draft) {
        Query query = em.createQuery(JPQL);
        query.setParameter("id", id);
        query.setParameter("draft", draft);
        query.setMaxResults(2);
        return query;
    }
}
```

FILE: GetUpdatePageDraftVersionCommandById.jpql | JpqlQuery
```
SELECT v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, v.PageId, CASE WHEN v.ExcludeFromSitemap = false THEN true ELSE false END, v.Title FROM PageVersion v JOIN v.PageTemplate t WHERE t.IsArchived = false AND v.PageId = :id AND v.WorkFlowStatusId = :draft
```

FILE: GetUpdatePageVersionBlockCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageVersionBlockCommandById {

    private static final String JPQL = "SELECT b, t.FileName FROM PageVersionBlock b JOIN b.PageBlockType t WHERE b.PageVersionBlockId = :id";

    public static Query getUpdatePageVersionBlockCommandById(EntityManager em, int id) {
        Query query = em.createQuery(JPQL);
        query.setParameter("id", id);
        query.setMaxResults(2);
        return query;
    }
}
```

FILE: GetUpdatePageVersionBlockCommandById.jpql | JpqlQuery
```
SELECT b, t.FileName FROM PageVersionBlock b JOIN b.PageBlockType t WHERE b.PageVersionBlockId = :id
```

FILE: GetUpdateUserCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdateUserCommandById {

    private static final String JPQL = "SELECT u FROM User u WHERE u.DeletedDate IS NULL AND u.IsSystemAccount = false AND u.UserId = :id";

    public static TypedQuery<User> getUpdateUserCommandById(EntityManager em, int id) {
        TypedQuery<User> query = em.createQuery(JPQL, User.class);
        query.setParameter("id", id);
        query.setMaxResults(2);
        return query;
    }
}
```

FILE: GetUpdateUserCommandById.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.DeletedDate IS NULL AND u.IsSystemAccount = false AND u.UserId = :id
```

FILE: GetUserDetailsById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserDetailsById {

    private static final String JPQL = "SELECT u FROM User u LEFT JOIN FETCH u.Creator JOIN FETCH u.Role WHERE u.UserId = :userId";

    public static TypedQuery<User> getUserDetailsById(EntityManager em, int userId) {
        TypedQuery<User> query = em.createQuery(JPQL, User.class);
        query.setParameter("userId", userId);
        query.setMaxResults(2);
        return query;
    }
}
```

FILE: GetUserDetailsById.jpql | JpqlQuery
```
SELECT u FROM User u LEFT JOIN FETCH u.Creator JOIN FETCH u.Role WHERE u.UserId = :userId
```

FILE: GetUserMicroSummaryByEmail.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByEmail {

    private static final String JPQL = "SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.Email = :email";

    public static TypedQuery<User> getUserMicroSummaryByEmail(EntityManager em, String userAreaCode, String email) {
        TypedQuery<User> query = em.createQuery(JPQL, User.class);
        query.setParameter("userAreaCode", userAreaCode);
        query.setParameter("email", email);
        query.setMaxResults(2);
        return query;
    }
}
```

FILE: GetUserMicroSummaryByEmail.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.Email = :email
```

FILE: GetUserMicroSummaryById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryById {

    private static final String JPQL = "SELECT u FROM User u WHERE u.UserId = :userId";

    public static TypedQuery<User> getUserMicroSummaryById(EntityManager em, int userId) {
        TypedQuery<User> query = em.createQuery(JPQL, User.class);
        query.setParameter("userId", userId);
        query.setMaxResults(2);
        return query;
    }
}
```

FILE: GetUserMicroSummaryById.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserId = :userId
```

FILE: GetUserMicroSummaryByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByUsername {

    private static final String JPQL = "SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.UniqueUsername = :uniqueUsername";

    public static TypedQuery<User> getUserMicroSummaryByUsername(EntityManager em, String userAreaCode, String uniqueUsername) {
        TypedQuery<User> query = em.createQuery(JPQL, User.class);
        query.setParameter("userAreaCode", userAreaCode);
        query.setParameter("uniqueUsername", uniqueUsername);
        query.setMaxResults(2);
        return query;
    }
}
```

FILE: GetUserMicroSummaryByUsername.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.UniqueUsername = :uniqueUsername
```

FILE: GetUserSummaryById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserSummaryById {

    private static final String JPQL = "SELECT u FROM User u JOIN FETCH u.Role LEFT JOIN FETCH u.Creator WHERE u.UserId = :userId";

    public static TypedQuery<User> getUserSummaryById(EntityManager em, int userId) {
        TypedQuery<User> query = em.createQuery(JPQL, User.class);
        query.setParameter("userId", userId);
        query.setMaxResults(2);
        return query;
    }
}
```

FILE: GetUserSummaryById.jpql | JpqlQuery
```
SELECT u FROM User u JOIN FETCH u.Role LEFT JOIN FETCH u.Creator WHERE u.UserId = :userId
```

FILE: ValidateUserAccountVerificationByEmail.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class ValidateUserAccountVerificationByEmail {

    private static final String JPQL = "SELECT u.Email FROM User u WHERE u.UserId = :userId";

    public static Query validateUserAccountVerificationByEmail(EntityManager em, int userId) {
        Query query = em.createQuery(JPQL);
        query.setParameter("userId", userId);
        query.setMaxResults(2);
        return query;
    }
}
```

FILE: ValidateUserAccountVerificationByEmail.jpql | JpqlQuery
```
SELECT u.Email FROM User u WHERE u.UserId = :userId
```

REPORT:
```json
{
  "model": "Claude (Anthropic); I do not know the exact version",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entities: the 29 tables of the excerpt are mapped. Each of the seven composite-key tables has a separate public id class (RolePermissionId, ImageAssetGroupItemId, ImageAssetTagId, PageDirectoryClosureId, PageGroupItemId, PagePublishStatusQueryId, PageTagId), written as role JavaEntity.",
    "Entities use field access. Field names keep the PascalCase of the C# properties, so JPQL paths read like u.UserId. Getters and setters are named getX/setX, and boolean fields are getIsActive/setIsActive.",
    "Every column and join column is named explicitly. Navigation properties are read-only ManyToOne/OneToOne mappings next to the foreign-key basic field, so the mapping does not write twice to a column.",
    "The table User is a reserved word in T-SQL and is written as a delimited name (\"\\\"User\\\"\"), which EclipseLink turns into the platform's delimiters. Every other table has the schema {{schema}} and its plain name.",
    "DateTime maps to java.time.LocalDateTime (datetime2, the IsUtc conversion is ignored). The column ImageCropAnchorLocationId maps to Integer DefaultAnchorLocation, as in the input. PageGroup.ParentGroupId maps to the column ParentPageGroupId, as in the corrected input. Columns that are NULL in the database but non-null in C# (User.IsSystemAccount, PageDirectory.AccessRuleViolationActionId) are Boolean/Integer. The Where tests on IsSystemAccount use = false, so NULL rows drop out as they do under EF's bit comparison.",
    "The C# members that are not mapped (the throwing navigation getters, IsEnabled, CanSignIn, GetUniqueCode, IsAnonymousRole, IsCustomEntityTemplate, GetId and the like) are left out. The DbContext, the IEntityTypeConfiguration classes and the triggers have no counterpart beyond the annotations.",
    "Queries: one query file per EF query found in the active code of a handler. A handler with one query gives the class the handler's name without 'Handler' (for example GetUserDetailsByIdQuery becomes GetUserDetailsById). A handler with several queries gets a suffix (GetPageRouteLookupPages, GetPageRouteLookupPageVersions, ...). The method name is the class name in lower camel case.",
    "Queries that exist only inside comments marked 'left out' (GetRegions, FilterByStatus branches, the CountAsync, the in-memory LINQ) are not translated, because the source marks them as not part of the code. Handlers without an EF query (none of that kind) would have no file.",
    "Parameters are named from the source: method parameters and captured locals under their own names (userAreaCode, uniqueUsername, id, draft, pageVersionId, publishStatusQueryId, versionIds), members of the query object by their property name in lower camel case (pageId, userId, pageIds, ...). The captured local 'draft' (the input evaluates (int)WorkFlowStatus.Draft into it) is a parameter of GetUpdatePageDraftVersionCommandById. Lists are Collection<Integer>; PublishStatusQueryId is short.",
    "The enum WorkFlowStatus is not in the excerpt. I assumed Draft = 0 and Published = 1 where its values are written inline in an ORDER BY (GetPageDetailsById, GetPageVersionSummariesByPageId).",
    "ORDER BY (WorkFlowStatusId == Draft) DESC, (== Published) DESC is written as a single ORDER BY CASE expression (draft, then published, then rest) and then CreateDate DESC, which gives the same order; EclipseLink must accept an expression in ORDER BY.",
    "Include of a required navigation is JOIN FETCH, of an optional one LEFT JOIN FETCH. A collection Include in a query that returns many roots is LEFT JOIN FETCH with SELECT DISTINCT, so each root is one row, as in EF. In queries ending in FirstOrDefault (GetPageDetailsById, GetPageRenderDetailsByIdSpecificVersion) the collection Includes (PageTags, PageTemplateRegions) are left out of the JPQL, because setMaxResults(1) with a fetched collection would cut the children; the collections stay lazy and fill when touched. Includes on projections are dropped.",
    "FirstOrDefault is setMaxResults(1) and SingleOrDefault setMaxResults(2) (EF's TOP(1)/TOP(2)), except where a collection is fetched (no limit, one row per root).",
    "Projections are Query returning Object[] columns in the order of the EF projection. Expressions: ?? becomes COALESCE, !x becomes CASE WHEN x = false THEN true ELSE false END, Any/Count == 0 become CASE WHEN EXISTS(...) / IS EMPTY, Count() in a projection becomes SIZE. The projection of PageDirectoryEntityMicroSummaries keeps only the database columns (the definition values are client-side constants). GetAllPageGroupSummaries returns [PageGroup, User, count].",
    "Paging that GetPageVersionSummariesByPageId applies through ToPagedResultAsync is not part of the visible source; the query is returned without it, so the caller can set first/max results. GetRoleDetailsByRoleCode returns Role entities, as the EF query loads them before ToDictionary.",
    "FilterActive on versions, blocks and templates was already rewritten in the input as Where(!x.IsArchived); I used an explicit join to the archived table for navigations. AsNoTracking has no counterpart; no query hints are set.",
    "Relationships are LAZY where the provider can honor it; without weaving EclipseLink loads them eagerly, which changes loading only, not the rows."
  ]
}
```