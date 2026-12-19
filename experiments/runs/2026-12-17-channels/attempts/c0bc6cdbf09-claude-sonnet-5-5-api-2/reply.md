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

    @Column(name = "Name", nullable = false, length = 255)
    private String Name = "";

    @Column(name = "NameHash", nullable = false, length = 32)
    private byte[] NameHash = new byte[0];

    @Column(name = "CreateDate", nullable = false)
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
    private String Username = "";

    @Column(name = "UniqueUsername", nullable = false, length = 150)
    private String UniqueUsername = "";

    @Column(name = "EmailDomainId")
    private Integer EmailDomainId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "EmailDomainId", insertable = false, updatable = false)
    private EmailDomain EmailDomain;

    @Column(name = "Password")
    private String Password;

    @Column(name = "PasswordHashVersion")
    private Integer PasswordHashVersion;

    @Column(name = "SecurityStamp", nullable = false)
    private String SecurityStamp = "";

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

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;

    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String UserAreaCode = "";

    @ManyToOne(fetch = FetchType.LAZY)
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
    @Column(name = "UserAreaCode", length = 3)
    private String UserAreaCode = "";

    @Column(name = "Name", length = 20)
    private String Name = "";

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

    @Column(name = "Title", nullable = false, length = 50)
    private String Title = "";

    @Column(name = "RoleCode", length = 3)
    private String RoleCode;

    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String UserAreaCode = "";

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

    @Column(name = "EntityDefinitionCode", length = 6)
    private String EntityDefinitionCode;

    @Column(name = "PermissionCode", nullable = false, length = 6)
    private String PermissionCode = "";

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

    public RolePermissionId(int RoleId, int PermissionId) {
        this.RoleId = RoleId;
        this.PermissionId = PermissionId;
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

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;

    @Id
    @Column(name = "PermissionId")
    private int PermissionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PermissionId", insertable = false, updatable = false)
    private Permission Permission;

    public int getRoleId() { return RoleId; }
    public void setRoleId(int value) { this.RoleId = value; }
    public Role getRole() { return Role; }
    public void setRole(Role value) { this.Role = value; }
    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int value) { this.PermissionId = value; }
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

    @Column(name = "IETFLanguageTag", nullable = false, length = 16)
    private String IETFLanguageTag = "";

    @Column(name = "LocaleName", nullable = false, length = 64)
    private String LocaleName = "";

    @Column(name = "IsActive", nullable = false)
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

    @Column(name = "TagText", nullable = false, length = 32)
    private String TagText = "";

    @Column(name = "CreateDate", nullable = false)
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

    @Column(name = "FileName", nullable = false, length = 130)
    private String FileName = "";

    @Column(name = "FileNameOnDisk", nullable = false, length = 50)
    private String FileNameOnDisk = "";

    @Column(name = "FileExtension", nullable = false, length = 30)
    private String FileExtension = "";

    @Column(name = "VerificationToken", nullable = false, length = 6)
    private String VerificationToken = "";

    @Column(name = "WidthInPixels", nullable = false)
    private int WidthInPixels;

    @Column(name = "HeightInPixels", nullable = false)
    private int HeightInPixels;

    @Column(name = "ImageCropAnchorLocationId")
    private Integer DefaultAnchorLocation;

    @Column(name = "Title", nullable = false, length = 130)
    private String Title = "";

    @Column(name = "FileSizeInBytes", nullable = false)
    private long FileSizeInBytes;

    @Column(name = "FileUpdateDate", nullable = false)
    private LocalDateTime FileUpdateDate;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

    @Column(name = "UpdaterId", nullable = false)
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

    public ImageAssetTagId(int ImageAssetId, int TagId) {
        this.ImageAssetId = ImageAssetId;
        this.TagId = TagId;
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

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset ImageAsset;

    @Id
    @Column(name = "TagId")
    private int TagId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag Tag;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int value) { this.ImageAssetId = value; }
    public ImageAsset getImageAsset() { return ImageAsset; }
    public void setImageAsset(ImageAsset value) { this.ImageAsset = value; }
    public int getTagId() { return TagId; }
    public void setTagId(int value) { this.TagId = value; }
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

    @Column(name = "GroupName", nullable = false, length = 64)
    private String GroupName = "";

    @Column(name = "ParentImageAssetGroupId")
    private Integer ParentImageAssetGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup ParentImageAssetGroup;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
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

    public ImageAssetGroupItemId(int ImageAssetId, int ImageAssetGroupId) {
        this.ImageAssetId = ImageAssetId;
        this.ImageAssetGroupId = ImageAssetGroupId;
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

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset ImageAsset;

    @Id
    @Column(name = "ImageAssetGroupId")
    private int ImageAssetGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup ImageAssetGroup;

    @Column(name = "Ordering", nullable = false)
    private int Ordering;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int value) { this.ImageAssetId = value; }
    public ImageAsset getImageAsset() { return ImageAsset; }
    public void setImageAsset(ImageAsset value) { this.ImageAsset = value; }
    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int value) { this.ImageAssetGroupId = value; }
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

    @Column(name = "Name", length = 200)
    private String Name;

    @Column(name = "UrlPath", nullable = false, length = 200)
    private String UrlPath = "";

    @Column(name = "AccessRuleViolationActionId")
    private Integer AccessRuleViolationActionId;

    @Column(name = "UserAreaCodeForSignInRedirect", length = 3)
    private String UserAreaCodeForSignInRedirect;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea UserAreaForSignInRedirect;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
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

    public PageDirectoryClosureId(int AncestorPageDirectoryId, int DescendantPageDirectoryId) {
        this.AncestorPageDirectoryId = AncestorPageDirectoryId;
        this.DescendantPageDirectoryId = DescendantPageDirectoryId;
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

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "AncestorPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory AncestorPageDirectory;

    @Id
    @Column(name = "DescendantPageDirectoryId")
    private int DescendantPageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "DescendantPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory DescendantPageDirectory;

    @Column(name = "Distance", nullable = false)
    private int Distance;

    public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int value) { this.AncestorPageDirectoryId = value; }
    public PageDirectory getAncestorPageDirectory() { return AncestorPageDirectory; }
    public void setAncestorPageDirectory(PageDirectory value) { this.AncestorPageDirectory = value; }
    public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int value) { this.DescendantPageDirectoryId = value; }
    public PageDirectory getDescendantPageDirectory() { return DescendantPageDirectory; }
    public void setDescendantPageDirectory(PageDirectory value) { this.DescendantPageDirectory = value; }
    public int getDistance() { return Distance; }
    public void setDistance(int value) { this.Distance = value; }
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

    @Column(name = "Depth", nullable = false)
    private int Depth;

    @Column(name = "FullUrlPath", nullable = false)
    private String FullUrlPath = "";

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

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @Column(name = "LocaleId", nullable = false)
    private int LocaleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale Locale;

    @Column(name = "UrlPath", nullable = false, length = 64)
    private String UrlPath = "";

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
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

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String UserAreaCode = "";

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;

    @Column(name = "RoleId")
    private Integer RoleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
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

    @Column(name = "PageTypeId", nullable = false)
    private int PageTypeId;

    @Column(name = "FileName", nullable = false, length = 100)
    private String FileName = "";

    @Column(name = "FullPath", nullable = false, length = 400)
    private String FullPath = "";

    @Column(name = "Name", nullable = false, length = 100)
    private String Name = "";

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

    @Column(name = "PageTemplateId", nullable = false)
    private int PageTemplateId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate PageTemplate;

    @Column(name = "Name", nullable = false, length = 50)
    private String Name = "";

    @Column(name = "IsCustomEntityRegion", nullable = false)
    private boolean IsCustomEntityRegion;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "UpdateDate", nullable = false)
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

    @Column(name = "Name", nullable = false, length = 50)
    private String Name = "";

    @Column(name = "Description")
    private String Description;

    @Column(name = "FileName", nullable = false, length = 50)
    private String FileName = "";

    @Column(name = "IsArchived", nullable = false)
    private boolean IsArchived;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "UpdateDate", nullable = false)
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

    @Column(name = "PageBlockTypeId", nullable = false)
    private int PageBlockTypeId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType PageBlockType;

    @Column(name = "Name", nullable = false, length = 50)
    private String Name = "";

    @Column(name = "Description")
    private String Description;

    @Column(name = "FileName", nullable = false, length = 50)
    private String FileName = "";

    @Column(name = "CreateDate", nullable = false)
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

    @Column(name = "PageDirectoryId", nullable = false)
    private int PageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @Column(name = "LocaleId")
    private Integer LocaleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale Locale;

    @Column(name = "UrlPath", nullable = false, length = 200)
    private String UrlPath = "";

    @Column(name = "PageTypeId", nullable = false)
    private int PageTypeId;

    @Column(name = "CustomEntityDefinitionCode", length = 6)
    private String CustomEntityDefinitionCode;

    @Column(name = "PublishStatusCode", nullable = false, length = 1)
    private String PublishStatusCode = "";

    @Column(name = "PublishDate")
    private LocalDateTime PublishDate;

    @Column(name = "LastPublishDate")
    private LocalDateTime LastPublishDate;

    @Column(name = "AccessRuleViolationActionId", nullable = false)
    private int AccessRuleViolationActionId;

    @Column(name = "UserAreaCodeForSignInRedirect", length = 3)
    private String UserAreaCodeForSignInRedirect;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea UserAreaForSignInRedirect;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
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

    @Column(name = "PageId", nullable = false)
    private int PageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String UserAreaCode = "";

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;

    @Column(name = "RoleId")
    private Integer RoleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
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

    public PageTagId(int PageId, int TagId) {
        this.PageId = PageId;
        this.TagId = TagId;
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

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @Id
    @Column(name = "TagId")
    private int TagId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag Tag;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageId() { return PageId; }
    public void setPageId(int value) { this.PageId = value; }
    public Page getPage() { return Page; }
    public void setPage(Page value) { this.Page = value; }
    public int getTagId() { return TagId; }
    public void setTagId(int value) { this.TagId = value; }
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

    @Column(name = "GroupName", nullable = false, length = 64)
    private String GroupName = "";

    @Column(name = "ParentPageGroupId")
    private Integer ParentGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentPageGroupId", insertable = false, updatable = false)
    private PageGroup ParentPageGroup;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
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

    public PageGroupItemId(int PageId, int PageGroupId) {
        this.PageId = PageId;
        this.PageGroupId = PageGroupId;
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

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @Id
    @Column(name = "PageGroupId")
    private int PageGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageGroupId", insertable = false, updatable = false)
    private PageGroup PageGroup;

    @Column(name = "Ordering", nullable = false)
    private int Ordering;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageId() { return PageId; }
    public void setPageId(int value) { this.PageId = value; }
    public Page getPage() { return Page; }
    public void setPage(Page value) { this.Page = value; }
    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int value) { this.PageGroupId = value; }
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

    @Column(name = "PageId", nullable = false)
    private int PageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @Column(name = "PageTemplateId", nullable = false)
    private int PageTemplateId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate PageTemplate;

    @Column(name = "DisplayVersion", nullable = false)
    private int DisplayVersion;

    @Column(name = "Title", nullable = false, length = 300)
    private String Title = "";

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

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "OpenGraphImageId", insertable = false, updatable = false)
    private ImageAsset OpenGraphImageAsset;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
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

    @Column(name = "PageVersionId", nullable = false)
    private int PageVersionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion PageVersion;

    @Column(name = "PageTemplateRegionId", nullable = false)
    private int PageTemplateRegionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageTemplateRegionId", insertable = false, updatable = false)
    private PageTemplateRegion PageTemplateRegion;

    @Column(name = "PageBlockTypeId", nullable = false)
    private int PageBlockTypeId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType PageBlockType;

    @Column(name = "SerializedData", nullable = false)
    private String SerializedData = "";

    @Column(name = "Ordering", nullable = false)
    private int Ordering;

    @Column(name = "PageBlockTypeTemplateId")
    private Integer PageBlockTypeTemplateId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeTemplateId", insertable = false, updatable = false)
    private PageBlockTypeTemplate PageBlockTypeTemplate;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @Column(name = "UpdateDate", nullable = false)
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

    public PagePublishStatusQueryId(int PageId, short PublishStatusQueryId) {
        this.PageId = PageId;
        this.PublishStatusQueryId = PublishStatusQueryId;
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

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @Id
    @Column(name = "PublishStatusQueryId")
    private short PublishStatusQueryId;

    @Column(name = "PageVersionId", nullable = false)
    private int PageVersionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion PageVersion;

    public int getPageId() { return PageId; }
    public void setPageId(int value) { this.PageId = value; }
    public Page getPage() { return Page; }
    public void setPage(Page value) { this.Page = value; }
    public short getPublishStatusQueryId() { return PublishStatusQueryId; }
    public void setPublishStatusQueryId(short value) { this.PublishStatusQueryId = value; }
    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int value) { this.PageVersionId = value; }
    public PageVersion getPageVersion() { return PageVersion; }
    public void setPageVersion(PageVersion value) { this.PageVersion = value; }
}
```

FILE: AuthenticateUserCredentialsQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AuthenticateUserCredentialsQuery {
    public static TypedQuery<User> authenticateUserCredentialsQuery(EntityManager em, String userAreaCode, String uniqueUsername) {
        String jpql = "SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UniqueUsername = :uniqueUsername";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("userAreaCode", userAreaCode);
        query.setParameter("uniqueUsername", uniqueUsername);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: AuthenticateUserCredentialsQuery.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UniqueUsername = :uniqueUsername
```

FILE: GetAllActiveLocalesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllActiveLocalesQuery {
    public static TypedQuery<Locale> getAllActiveLocalesQuery(EntityManager em) {
        String jpql = "SELECT l FROM Locale l WHERE l.IsActive = true ORDER BY l.LocaleName";
        return em.createQuery(jpql, Locale.class);
    }
}
```

FILE: GetAllActiveLocalesQuery.jpql | JpqlQuery
```
SELECT l FROM Locale l WHERE l.IsActive = true ORDER BY l.LocaleName
```

FILE: GetAllPageBlockTypeSummariesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageBlockTypeSummariesQuery {
    public static TypedQuery<PageBlockType> getAllPageBlockTypeSummariesQuery(EntityManager em) {
        String jpql = "SELECT DISTINCT p FROM PageBlockType p LEFT JOIN FETCH p.PageBlockTemplates WHERE p.IsArchived = false ORDER BY p.Name";
        return em.createQuery(jpql, PageBlockType.class);
    }
}
```

FILE: GetAllPageBlockTypeSummariesQuery.jpql | JpqlQuery
```
SELECT DISTINCT p FROM PageBlockType p LEFT JOIN FETCH p.PageBlockTemplates WHERE p.IsArchived = false ORDER BY p.Name
```

FILE: GetAllPageDirectoryRoutesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageDirectoryRoutesQuery {
    public static TypedQuery<PageDirectory> getAllPageDirectoryRoutesQuery(EntityManager em) {
        String jpql = "SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules LEFT JOIN FETCH d.PageDirectoryLocales";
        return em.createQuery(jpql, PageDirectory.class);
    }
}
```

FILE: GetAllPageDirectoryRoutesQuery.jpql | JpqlQuery
```
SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules LEFT JOIN FETCH d.PageDirectoryLocales
```

FILE: GetAllPageGroupMicroSummariesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupMicroSummariesQuery {
    public static Query getAllPageGroupMicroSummariesQuery(EntityManager em) {
        String jpql = "SELECT g.GroupName, g.PageGroupId, g.ParentGroupId FROM PageGroup g ORDER BY g.GroupName";
        return em.createQuery(jpql);
    }
}
```

FILE: GetAllPageGroupMicroSummariesQuery.jpql | JpqlQuery
```
SELECT g.GroupName, g.PageGroupId, g.ParentGroupId FROM PageGroup g ORDER BY g.GroupName
```

FILE: GetAllPageGroupSummariesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupSummariesQuery {
    public static Query getAllPageGroupSummariesQuery(EntityManager em) {
        String jpql = "SELECT g, c, SIZE(g.PageGroupItems) FROM PageGroup g JOIN g.Creator c ORDER BY g.GroupName";
        return em.createQuery(jpql);
    }
}
```

FILE: GetAllPageGroupSummariesQuery.jpql | JpqlQuery
```
SELECT g, c, SIZE(g.PageGroupItems) FROM PageGroup g JOIN g.Creator c ORDER BY g.GroupName
```

FILE: GetAllPageTemplateMicroSummariesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageTemplateMicroSummariesQuery {
    public static TypedQuery<PageTemplate> getAllPageTemplateMicroSummariesQuery(EntityManager em) {
        String jpql = "SELECT t FROM PageTemplate t WHERE t.IsArchived = false ORDER BY t.FileName";
        return em.createQuery(jpql, PageTemplate.class);
    }
}
```

FILE: GetAllPageTemplateMicroSummariesQuery.jpql | JpqlQuery
```
SELECT t FROM PageTemplate t WHERE t.IsArchived = false ORDER BY t.FileName
```

FILE: GetPageAccessRuleSetDetailsByPageIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageIdQuery {
    public static TypedQuery<Page> getPageAccessRuleSetDetailsByPageIdQuery(EntityManager em, int pageId) {
        String jpql = "SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :pageId";
        TypedQuery<Page> query = em.createQuery(jpql, Page.class);
        query.setParameter("pageId", pageId);
        return query;
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQuery.jpql | JpqlQuery
```
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :pageId
```

FILE: GetPageAccessRuleSetDetailsByPageIdInheritedRulesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageIdInheritedRulesQuery {
    public static TypedQuery<PageDirectoryClosure> getPageAccessRuleSetDetailsByPageIdInheritedRulesQuery(EntityManager em, int pageDirectoryId) {
        String jpql = "SELECT DISTINCT c FROM PageDirectoryClosure c JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules LEFT JOIN FETCH a.PageDirectoryPath WHERE c.DescendantPageDirectoryId = :pageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC";
        TypedQuery<PageDirectoryClosure> query = em.createQuery(jpql, PageDirectoryClosure.class);
        query.setParameter("pageDirectoryId", pageDirectoryId);
        return query;
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdInheritedRulesQuery.jpql | JpqlQuery
```
SELECT DISTINCT c FROM PageDirectoryClosure c JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules LEFT JOIN FETCH a.PageDirectoryPath WHERE c.DescendantPageDirectoryId = :pageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC
```

FILE: GetPageDetailsByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDetailsByIdQuery {
    public static TypedQuery<PageVersion> getPageDetailsByIdQuery(EntityManager em, int pageId) {
        String jpql = "SELECT v FROM PageVersion v JOIN FETCH v.Creator JOIN FETCH v.PageTemplate t JOIN FETCH v.Page p JOIN FETCH p.Creator LEFT JOIN FETCH p.PageTags pt LEFT JOIN FETCH pt.Tag LEFT JOIN FETCH v.OpenGraphImageAsset o LEFT JOIN FETCH o.Creator WHERE t.IsArchived = false AND v.PageId = :pageId ORDER BY CASE WHEN v.WorkFlowStatusId = 0 THEN 1 ELSE 0 END DESC, CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, v.CreateDate DESC";
        TypedQuery<PageVersion> query = em.createQuery(jpql, PageVersion.class);
        query.setParameter("pageId", pageId);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: GetPageDetailsByIdQuery.jpql | JpqlQuery
```
SELECT v FROM PageVersion v JOIN FETCH v.Creator JOIN FETCH v.PageTemplate t JOIN FETCH v.Page p JOIN FETCH p.Creator LEFT JOIN FETCH p.PageTags pt LEFT JOIN FETCH pt.Tag LEFT JOIN FETCH v.OpenGraphImageAsset o LEFT JOIN FETCH o.Creator WHERE t.IsArchived = false AND v.PageId = :pageId ORDER BY CASE WHEN v.WorkFlowStatusId = 0 THEN 1 ELSE 0 END DESC, CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, v.CreateDate DESC
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryIdQuery {
    public static TypedQuery<PageDirectory> getPageDirectoryAccessDetailsByPageDirectoryIdQuery(EntityManager em, int pageDirectoryId) {
        String jpql = "SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules WHERE d.PageDirectoryId = :pageDirectoryId";
        TypedQuery<PageDirectory> query = em.createQuery(jpql, PageDirectory.class);
        query.setParameter("pageDirectoryId", pageDirectoryId);
        return query;
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery.jpql | JpqlQuery
```
SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules WHERE d.PageDirectoryId = :pageDirectoryId
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdInheritedRulesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryIdInheritedRulesQuery {
    public static TypedQuery<PageDirectoryClosure> getPageDirectoryAccessDetailsByPageDirectoryIdInheritedRulesQuery(EntityManager em, int pageDirectoryId) {
        String jpql = "SELECT DISTINCT c FROM PageDirectoryClosure c JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules LEFT JOIN FETCH a.PageDirectoryPath WHERE c.DescendantPageDirectoryId = :pageDirectoryId AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC";
        TypedQuery<PageDirectoryClosure> query = em.createQuery(jpql, PageDirectoryClosure.class);
        query.setParameter("pageDirectoryId", pageDirectoryId);
        return query;
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdInheritedRulesQuery.jpql | JpqlQuery
```
SELECT DISTINCT c FROM PageDirectoryClosure c JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules LEFT JOIN FETCH a.PageDirectoryPath WHERE c.DescendantPageDirectoryId = :pageDirectoryId AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageDirectoryEntityMicroSummariesByIdRangeQuery {
    public static Query getPageDirectoryEntityMicroSummariesByIdRangeQuery(EntityManager em, Collection<Integer> pageDirectoryIds) {
        String jpql = "SELECT d.PageDirectoryId, COALESCE(d.Name, d.UrlPath) FROM PageDirectory d WHERE d.PageDirectoryId IN :pageDirectoryIds";
        Query query = em.createQuery(jpql);
        query.setParameter("pageDirectoryIds", pageDirectoryIds);
        return query;
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQuery.jpql | JpqlQuery
```
SELECT d.PageDirectoryId, COALESCE(d.Name, d.UrlPath) FROM PageDirectory d WHERE d.PageDirectoryId IN :pageDirectoryIds
```

FILE: GetPageDirectoryTreeQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageDirectoryTreeQuery {
    public static Query getPageDirectoryTreeQuery(EntityManager em) {
        String jpql = "SELECT c, d, SIZE(d.Pages) FROM PageDirectory d JOIN d.Creator c";
        return em.createQuery(jpql);
    }
}
```

FILE: GetPageDirectoryTreeQuery.jpql | JpqlQuery
```
SELECT c, d, SIZE(d.Pages) FROM PageDirectory d JOIN d.Creator c
```

FILE: GetPageRegionDetailsByPageVersionIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRegionDetailsByPageVersionIdQuery {
    public static TypedQuery<PageVersionBlock> getPageRegionDetailsByPageVersionIdQuery(EntityManager em, int pageVersionId) {
        String jpql = "SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId = :pageVersionId";
        TypedQuery<PageVersionBlock> query = em.createQuery(jpql, PageVersionBlock.class);
        query.setParameter("pageVersionId", pageVersionId);
        return query;
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdQuery.jpql | JpqlQuery
```
SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByIdQuery {
    public static TypedQuery<PageVersion> getPageRenderDetailsByIdQuery(EntityManager em, int pageId, int pageVersionId) {
        String jpql = "SELECT DISTINCT v FROM PageVersion v JOIN FETCH v.Page LEFT JOIN FETCH v.OpenGraphImageAsset JOIN FETCH v.PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions WHERE t.IsArchived = false AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId";
        TypedQuery<PageVersion> query = em.createQuery(jpql, PageVersion.class);
        query.setParameter("pageId", pageId);
        query.setParameter("pageVersionId", pageVersionId);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: GetPageRenderDetailsByIdQuery.jpql | JpqlQuery
```
SELECT DISTINCT v FROM PageVersion v JOIN FETCH v.Page LEFT JOIN FETCH v.OpenGraphImageAsset JOIN FETCH v.PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions WHERE t.IsArchived = false AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdPageBlocksQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByIdPageBlocksQuery {
    public static TypedQuery<PageVersionBlock> getPageRenderDetailsByIdPageBlocksQuery(EntityManager em, int pageVersionId) {
        String jpql = "SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId = :pageVersionId";
        TypedQuery<PageVersionBlock> query = em.createQuery(jpql, PageVersionBlock.class);
        query.setParameter("pageVersionId", pageVersionId);
        return query;
    }
}
```

FILE: GetPageRenderDetailsByIdPageBlocksQuery.jpql | JpqlQuery
```
SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdRangeQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetPageRenderDetailsByIdRangeQuery {
    public static TypedQuery<PageVersionBlock> getPageRenderDetailsByIdRangeQuery(EntityManager em, Collection<Integer> versionIds) {
        String jpql = "SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId IN :versionIds";
        TypedQuery<PageVersionBlock> query = em.createQuery(jpql, PageVersionBlock.class);
        query.setParameter("versionIds", versionIds);
        return query;
    }
}
```

FILE: GetPageRenderDetailsByIdRangeQuery.jpql | JpqlQuery
```
SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId IN :versionIds
```

FILE: GetPageRenderSummaryByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderSummaryByIdQuery {
    public static TypedQuery<PageVersion> getPageRenderSummaryByIdQuery(EntityManager em, int pageId, int pageVersionId) {
        String jpql = "SELECT v FROM PageVersion v LEFT JOIN FETCH v.OpenGraphImageAsset WHERE v.PageTemplate.IsArchived = false AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId";
        TypedQuery<PageVersion> query = em.createQuery(jpql, PageVersion.class);
        query.setParameter("pageId", pageId);
        query.setParameter("pageVersionId", pageVersionId);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: GetPageRenderSummaryByIdQuery.jpql | JpqlQuery
```
SELECT v FROM PageVersion v LEFT JOIN FETCH v.OpenGraphImageAsset WHERE v.PageTemplate.IsArchived = false AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId
```

FILE: GetPageRouteLookupPagesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupPagesQuery {
    public static TypedQuery<Page> getPageRouteLookupPagesQuery(EntityManager em) {
        String jpql = "SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules";
        return em.createQuery(jpql, Page.class);
    }
}
```

FILE: GetPageRouteLookupPagesQuery.jpql | JpqlQuery
```
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules
```

FILE: GetPageRouteLookupPageVersionsQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupPageVersionsQuery {
    public static Query getPageRouteLookupPageVersionsQuery(EntityManager em) {
        String jpql = "SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId FROM PageVersion v WHERE v.PageTemplate.IsArchived = false";
        return em.createQuery(jpql);
    }
}
```

FILE: GetPageRouteLookupPageVersionsQuery.jpql | JpqlQuery
```
SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId FROM PageVersion v WHERE v.PageTemplate.IsArchived = false
```

FILE: GetPageRouteLookupPageTemplatesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupPageTemplatesQuery {
    public static Query getPageRouteLookupPageTemplatesQuery(EntityManager em) {
        String jpql = "SELECT t.PageTemplateId, CASE WHEN EXISTS (SELECT r FROM PageTemplateRegion r WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = false) THEN true ELSE false END, CASE WHEN EXISTS (SELECT r2 FROM PageTemplateRegion r2 WHERE r2.PageTemplateId = t.PageTemplateId AND r2.IsCustomEntityRegion = true) THEN true ELSE false END FROM PageTemplate t WHERE t.IsArchived = false";
        return em.createQuery(jpql);
    }
}
```

FILE: GetPageRouteLookupPageTemplatesQuery.jpql | JpqlQuery
```
SELECT t.PageTemplateId, CASE WHEN EXISTS (SELECT r FROM PageTemplateRegion r WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = false) THEN true ELSE false END, CASE WHEN EXISTS (SELECT r2 FROM PageTemplateRegion r2 WHERE r2.PageTemplateId = t.PageTemplateId AND r2.IsCustomEntityRegion = true) THEN true ELSE false END FROM PageTemplate t WHERE t.IsArchived = false
```

FILE: GetPageRouteLookupAccessRulesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupAccessRulesQuery {
    public static TypedQuery<PageAccessRule> getPageRouteLookupAccessRulesQuery(EntityManager em) {
        String jpql = "SELECT r FROM PageAccessRule r ORDER BY r.UserAreaCode, r.RoleId";
        return em.createQuery(jpql, PageAccessRule.class);
    }
}
```

FILE: GetPageRouteLookupAccessRulesQuery.jpql | JpqlQuery
```
SELECT r FROM PageAccessRule r ORDER BY r.UserAreaCode, r.RoleId
```

FILE: GetPageSummariesByIdRangeQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetPageSummariesByIdRangeQuery {
    public static TypedQuery<Page> getPageSummariesByIdRangeQuery(EntityManager em, Collection<Integer> pageIds) {
        String jpql = "SELECT p.Page FROM PagePublishStatusQuery p WHERE p.PublishStatusQueryId = 0 AND p.PageVersion.PageTemplate.IsArchived = false AND p.PageId IN :pageIds";
        TypedQuery<Page> query = em.createQuery(jpql, Page.class);
        query.setParameter("pageIds", pageIds);
        return query;
    }
}
```

FILE: GetPageSummariesByIdRangeQuery.jpql | JpqlQuery
```
SELECT p.Page FROM PagePublishStatusQuery p WHERE p.PublishStatusQueryId = 0 AND p.PageVersion.PageTemplate.IsArchived = false AND p.PageId IN :pageIds
```

FILE: GetPageTemplateDetailsByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageTemplateDetailsByIdQuery {
    public static TypedQuery<PageTemplate> getPageTemplateDetailsByIdQuery(EntityManager em, int pageTemplateId) {
        String jpql = "SELECT DISTINCT t FROM PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions WHERE t.PageTemplateId = :pageTemplateId";
        TypedQuery<PageTemplate> query = em.createQuery(jpql, PageTemplate.class);
        query.setParameter("pageTemplateId", pageTemplateId);
        return query;
    }
}
```

FILE: GetPageTemplateDetailsByIdQuery.jpql | JpqlQuery
```
SELECT DISTINCT t FROM PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions WHERE t.PageTemplateId = :pageTemplateId
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageVersionBlockEntityMicroSummariesByIdRangeQuery {
    public static Query getPageVersionBlockEntityMicroSummariesByIdRangeQuery(EntityManager em, Collection<Integer> pageVersionBlockIds) {
        String jpql = "SELECT m.PageVersionBlockId, v.PageId, v.Title, CASE WHEN v.PagePublishStatusQueries IS EMPTY THEN true ELSE false END FROM PageVersionBlock m JOIN m.PageVersion v JOIN m.PageBlockType t WHERE t.IsArchived = false AND m.PageVersionBlockId IN :pageVersionBlockIds";
        Query query = em.createQuery(jpql);
        query.setParameter("pageVersionBlockIds", pageVersionBlockIds);
        return query;
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQuery.jpql | JpqlQuery
```
SELECT m.PageVersionBlockId, v.PageId, v.Title, CASE WHEN v.PagePublishStatusQueries IS EMPTY THEN true ELSE false END FROM PageVersionBlock m JOIN m.PageVersion v JOIN m.PageBlockType t WHERE t.IsArchived = false AND m.PageVersionBlockId IN :pageVersionBlockIds
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockRenderDetailsByIdQuery {
    public static Query getPageVersionBlockRenderDetailsByIdQuery(EntityManager em, int pageVersionBlockId) {
        String jpql = "SELECT b, t.FileName FROM PageVersionBlock b JOIN b.PageBlockType t WHERE t.IsArchived = false AND b.PageVersionBlockId = :pageVersionBlockId";
        Query query = em.createQuery(jpql);
        query.setParameter("pageVersionBlockId", pageVersionBlockId);
        return query;
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery.jpql | JpqlQuery
```
SELECT b, t.FileName FROM PageVersionBlock b JOIN b.PageBlockType t WHERE t.IsArchived = false AND b.PageVersionBlockId = :pageVersionBlockId
```

FILE: GetPageVersionBlockRenderDetailsByIdOrderedBlockIdsQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockRenderDetailsByIdOrderedBlockIdsQuery {
    public static Query getPageVersionBlockRenderDetailsByIdOrderedBlockIdsQuery(EntityManager em, int pageVersionId, int pageTemplateRegionId) {
        String jpql = "SELECT m.PageVersionBlockId FROM PageVersionBlock m WHERE m.PageBlockType.IsArchived = false AND m.PageVersionId = :pageVersionId AND m.PageTemplateRegionId = :pageTemplateRegionId ORDER BY m.Ordering";
        Query query = em.createQuery(jpql);
        query.setParameter("pageVersionId", pageVersionId);
        query.setParameter("pageTemplateRegionId", pageTemplateRegionId);
        return query;
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdOrderedBlockIdsQuery.jpql | JpqlQuery
```
SELECT m.PageVersionBlockId FROM PageVersionBlock m WHERE m.PageBlockType.IsArchived = false AND m.PageVersionId = :pageVersionId AND m.PageTemplateRegionId = :pageTemplateRegionId ORDER BY m.Ordering
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageVersionEntityMicroSummariesByIdRangeQuery {
    public static Query getPageVersionEntityMicroSummariesByIdRangeQuery(EntityManager em, Collection<Integer> pageVersionIds) {
        String jpql = "SELECT v.PageVersionId, v.PageId, v.Title, CASE WHEN v.PagePublishStatusQueries IS EMPTY THEN true ELSE false END FROM PageVersion v WHERE v.PageVersionId IN :pageVersionIds";
        Query query = em.createQuery(jpql);
        query.setParameter("pageVersionIds", pageVersionIds);
        return query;
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQuery.jpql | JpqlQuery
```
SELECT v.PageVersionId, v.PageId, v.Title, CASE WHEN v.PagePublishStatusQueries IS EMPTY THEN true ELSE false END FROM PageVersion v WHERE v.PageVersionId IN :pageVersionIds
```

FILE: GetPageVersionSummariesByPageIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionSummariesByPageIdQuery {
    public static TypedQuery<PageVersion> getPageVersionSummariesByPageIdQuery(EntityManager em, int id) {
        String jpql = "SELECT v FROM PageVersion v JOIN FETCH v.Creator JOIN FETCH v.PageTemplate t LEFT JOIN FETCH v.OpenGraphImageAsset WHERE t.IsArchived = false AND v.PageId = :id ORDER BY CASE WHEN v.WorkFlowStatusId = 0 THEN 1 ELSE 0 END DESC, v.CreateDate DESC";
        TypedQuery<PageVersion> query = em.createQuery(jpql, PageVersion.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetPageVersionSummariesByPageIdQuery.jpql | JpqlQuery
```
SELECT v FROM PageVersion v JOIN FETCH v.Creator JOIN FETCH v.PageTemplate t LEFT JOIN FETCH v.OpenGraphImageAsset WHERE t.IsArchived = false AND v.PageId = :id ORDER BY CASE WHEN v.WorkFlowStatusId = 0 THEN 1 ELSE 0 END DESC, v.CreateDate DESC
```

FILE: GetRoleDetailsByRoleCodeQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetRoleDetailsByRoleCodeQuery {
    public static TypedQuery<Role> getRoleDetailsByRoleCodeQuery(EntityManager em) {
        String jpql = "SELECT r FROM Role r WHERE r.RoleCode IS NOT NULL";
        return em.createQuery(jpql, Role.class);
    }
}
```

FILE: GetRoleDetailsByRoleCodeQuery.jpql | JpqlQuery
```
SELECT r FROM Role r WHERE r.RoleCode IS NOT NULL
```

FILE: GetUpdateCurrentUserCommandByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdateCurrentUserCommandByIdQuery {
    public static Query getUpdateCurrentUserCommandByIdQuery(EntityManager em, int userId) {
        String jpql = "SELECT u.Email, u.FirstName, u.LastName FROM User u WHERE u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UserId = :userId";
        Query query = em.createQuery(jpql);
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: GetUpdateCurrentUserCommandByIdQuery.jpql | JpqlQuery
```
SELECT u.Email, u.FirstName, u.LastName FROM User u WHERE u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UserId = :userId
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageAccessRuleSetCommandByIdQuery {
    public static TypedQuery<Page> getUpdatePageAccessRuleSetCommandByIdQuery(EntityManager em, int id) {
        String jpql = "SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :id";
        TypedQuery<Page> query = em.createQuery(jpql, Page.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQuery.jpql | JpqlQuery
```
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :id
```

FILE: GetUpdatePageCommandByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageCommandByIdQuery {
    public static TypedQuery<Page> getUpdatePageCommandByIdQuery(EntityManager em, int id) {
        String jpql = "SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.PageTags pt LEFT JOIN FETCH pt.Tag WHERE p.PageId = :id";
        TypedQuery<Page> query = em.createQuery(jpql, Page.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetUpdatePageCommandByIdQuery.jpql | JpqlQuery
```
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.PageTags pt LEFT JOIN FETCH pt.Tag WHERE p.PageId = :id
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery {
    public static TypedQuery<PageDirectory> getUpdatePageDirectoryAccessRuleSetCommandByIdQuery(EntityManager em, int id) {
        String jpql = "SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules WHERE d.PageDirectoryId = :id";
        TypedQuery<PageDirectory> query = em.createQuery(jpql, PageDirectory.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery.jpql | JpqlQuery
```
SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules WHERE d.PageDirectoryId = :id
```

FILE: GetUpdatePageDirectoryCommandByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryCommandByIdQuery {
    public static TypedQuery<PageDirectory> getUpdatePageDirectoryCommandByIdQuery(EntityManager em, int id) {
        String jpql = "SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :id";
        TypedQuery<PageDirectory> query = em.createQuery(jpql, PageDirectory.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetUpdatePageDirectoryCommandByIdQuery.jpql | JpqlQuery
```
SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :id
```

FILE: GetUpdatePageDraftVersionCommandByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageDraftVersionCommandByIdQuery {
    public static Query getUpdatePageDraftVersionCommandByIdQuery(EntityManager em, int id) {
        String jpql = "SELECT v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, v.PageId, CASE WHEN v.ExcludeFromSitemap = false THEN true ELSE false END, v.Title FROM PageVersion v WHERE v.PageTemplate.IsArchived = false AND v.PageId = :id AND v.WorkFlowStatusId = 0";
        Query query = em.createQuery(jpql);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQuery.jpql | JpqlQuery
```
SELECT v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, v.PageId, CASE WHEN v.ExcludeFromSitemap = false THEN true ELSE false END, v.Title FROM PageVersion v WHERE v.PageTemplate.IsArchived = false AND v.PageId = :id AND v.WorkFlowStatusId = 0
```

FILE: GetUpdatePageVersionBlockCommandByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageVersionBlockCommandByIdQuery {
    public static Query getUpdatePageVersionBlockCommandByIdQuery(EntityManager em, int id) {
        String jpql = "SELECT b, t.FileName FROM PageVersionBlock b JOIN b.PageBlockType t WHERE b.PageVersionBlockId = :id";
        Query query = em.createQuery(jpql);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQuery.jpql | JpqlQuery
```
SELECT b, t.FileName FROM PageVersionBlock b JOIN b.PageBlockType t WHERE b.PageVersionBlockId = :id
```

FILE: GetUpdateUserCommandByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdateUserCommandByIdQuery {
    public static TypedQuery<User> getUpdateUserCommandByIdQuery(EntityManager em, int id) {
        String jpql = "SELECT u FROM User u WHERE u.DeletedDate IS NULL AND u.IsSystemAccount = false AND u.UserId = :id";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetUpdateUserCommandByIdQuery.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.DeletedDate IS NULL AND u.IsSystemAccount = false AND u.UserId = :id
```

FILE: GetUserDetailsByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserDetailsByIdQuery {
    public static TypedQuery<User> getUserDetailsByIdQuery(EntityManager em, int userId) {
        String jpql = "SELECT u FROM User u LEFT JOIN FETCH u.Creator JOIN FETCH u.Role WHERE u.UserId = :userId";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: GetUserDetailsByIdQuery.jpql | JpqlQuery
```
SELECT u FROM User u LEFT JOIN FETCH u.Creator JOIN FETCH u.Role WHERE u.UserId = :userId
```

FILE: GetUserMicroSummaryByEmailQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByEmailQuery {
    public static TypedQuery<User> getUserMicroSummaryByEmailQuery(EntityManager em, String userAreaCode, String email) {
        String jpql = "SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.Email = :email";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("userAreaCode", userAreaCode);
        query.setParameter("email", email);
        return query;
    }
}
```

FILE: GetUserMicroSummaryByEmailQuery.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.Email = :email
```

FILE: GetUserMicroSummaryByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByIdQuery {
    public static TypedQuery<User> getUserMicroSummaryByIdQuery(EntityManager em, int userId) {
        String jpql = "SELECT u FROM User u WHERE u.UserId = :userId";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: GetUserMicroSummaryByIdQuery.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserId = :userId
```

FILE: GetUserMicroSummaryByUsernameQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByUsernameQuery {
    public static TypedQuery<User> getUserMicroSummaryByUsernameQuery(EntityManager em, String userAreaCode, String uniqueUsername) {
        String jpql = "SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.UniqueUsername = :uniqueUsername";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("userAreaCode", userAreaCode);
        query.setParameter("uniqueUsername", uniqueUsername);
        return query;
    }
}
```

FILE: GetUserMicroSummaryByUsernameQuery.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.UniqueUsername = :uniqueUsername
```

FILE: GetUserSummaryByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserSummaryByIdQuery {
    public static TypedQuery<User> getUserSummaryByIdQuery(EntityManager em, int userId) {
        String jpql = "SELECT u FROM User u JOIN FETCH u.Role LEFT JOIN FETCH u.Creator WHERE u.UserId = :userId";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: GetUserSummaryByIdQuery.jpql | JpqlQuery
```
SELECT u FROM User u JOIN FETCH u.Role LEFT JOIN FETCH u.Creator WHERE u.UserId = :userId
```

FILE: ValidateUserAccountVerificationByEmailQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class ValidateUserAccountVerificationByEmailQuery {
    public static Query validateUserAccountVerificationByEmailQuery(EntityManager em, int userId) {
        String jpql = "SELECT u.Email FROM User u WHERE u.UserId = :userId";
        Query query = em.createQuery(jpql);
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: ValidateUserAccountVerificationByEmailQuery.jpql | JpqlQuery
```
SELECT u.Email FROM User u WHERE u.UserId = :userId
```

REPORT:
```json
{
  "model": "Claude (Anthropic), model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity fields keep the PascalCase names of the C# properties (e.g. UserAreaCode) and have getXxx/setXxx accessors. Mapping uses field access; JPQL paths use the same PascalCase names. Boolean getters are named getIsXxx / getRequirePasswordChange.",
    "Every EF navigation to an entity inside the excerpt is mapped as a lazy @ManyToOne with insertable=false/updatable=false on the join column, next to the scalar FK field. Collections are @OneToMany(mappedBy). PageDirectory.PageDirectoryPath is a @OneToOne on the shared primary key. Navigations to entities outside the excerpt are omitted, and their code columns (CustomEntityDefinitionCode, EntityDefinitionCode) are plain String fields.",
    "Composite keys use @IdClass with a separate public class per key (RolePermissionId, ImageAssetTagId, ImageAssetGroupItemId, PageDirectoryClosureId, PageGroupItemId, PageTagId, PagePublishStatusQueryId), delivered as JavaEntity files.",
    "Table User is mapped with a delimited name (\"\\\"User\\\"\") because USER is a reserved word in T-SQL; EclipseLink renders it with [ ]. Other tables are mapped as written, with schema {{schema}}.",
    "datetime2 columns are LocalDateTime (EF DateTime treated as UTC; no conversion). bit is boolean, except the nullable column User.IsSystemAccount, which is Boolean (EF type bool). Nullable columns that EF types as non-nullable (PageDirectory.AccessRuleViolationActionId) are Integer, so null rows load. ImageAsset.DefaultAnchorLocation is Integer on column ImageCropAnchorLocationId, as in the input. PageGroup.ParentGroupId is mapped to column ParentPageGroupId.",
    "Methods and interface members of the C# entities (GetId, GetUniqueCode, IsEnabled etc.) are not translated; only mapped state is.",
    "No source query had an explicit name. Each query class is named after its handler without the 'Handler' suffix (e.g. GetUserDetailsByIdQuery); where a handler runs several translatable EF queries, the extra ones get a descriptive suffix (...InheritedRulesQuery, ...PageBlocksQuery, GetPageRouteLookup...Query, ...OrderedBlockIdsQuery). The Java method is the lower-camel form of the class name; the .jpql file has the class name.",
    "Method parameters are the lower-camel names of what the source query reads (query.PageId -> pageId, query.Id -> id, locals keep their names). Collection parameters are java.util.Collection<Integer>. Values the source takes from non-database objects (the entity definition's Name/Code in the *EntityMicroSummaries* queries) are not parameters and not part of the projection.",
    "Enum constants outside the excerpt: WorkFlowStatus.Draft = 0 and Published = 1; PublishStatusQuery.Latest = 0. They appear as literals in the JPQL of GetPageDetailsByIdQuery, GetPageVersionSummariesByPageIdQuery, GetUpdatePageDraftVersionCommandByIdQuery and GetPageSummariesByIdRangeQuery. These values are from memory of the Cofoundry source.",
    "Projections into classes outside the excerpt (PageGroupMicroSummary, RootEntityMicroSummary, PageVersionQueryResult and so on) become scalar/entity selects returned as Query, in the order of the C# initializers. Anonymous projections (entity plus FileName) are the same. Collection counts use SIZE(); Any() uses EXISTS; !HasValue uses IS NULL; ?? uses COALESCE; boolean negation in projections uses CASE.",
    "FirstOrDefault queries (AuthenticateUserCredentialsQuery, GetPageDetailsByIdQuery, GetPageRenderDetailsByIdQuery, GetPageRenderSummaryByIdQuery) call setMaxResults(1). SingleOrDefault queries are not limited. EF Include becomes JOIN FETCH (LEFT JOIN FETCH for optional or collection navigations, DISTINCT where a collection is fetched and there is no CASE ordering). AsNoTracking has no counterpart and is dropped. With collection fetch plus setMaxResults(1) (GetPageDetailsByIdQuery, GetPageRenderDetailsByIdQuery) EclipseLink may limit joined rows, so fetched collections can be incomplete.",
    "Queries the input itself leaves out or marks as unread are not translated: the page-region query of GetPageRegionDetailsByPageVersionIdQueryHandler (SelectMany over two associations), the FilterByStatus branches of the render-details/render-summary handlers (run-time chosen), the NumPages CountAsync of GetPageTemplateDetailsByIdQueryHandler, LINQ over in-memory objects, the password rehash write, and the paging in ToPagedResultAsync. The Include of Creator under Select(p => p.Page) in GetPageSummariesByIdRangeQuery is ignored by EF and is not reproduced.",
    "Boolean literals true/false in JPQL are expected to be rendered by EclipseLink as 1/0 for SQL Server. ORDER BY with CASE expressions relies on scalar expressions in ORDER BY (Jakarta Persistence 3.1+).",
    "No tool, web access, file, memory, saved context or custom instruction was used or supplied."
  ]
}
```